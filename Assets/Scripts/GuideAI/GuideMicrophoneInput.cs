using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Bnu.GuideAI
{
    // Microphone access and state transitions run on Unity's main thread.
    [RequireComponent(typeof(GuideApiConfiguration))]
    public sealed partial class GuideMicrophoneInput : MonoBehaviour
    {
        const int Rate = 16000, LimitSeconds = 30;
        [SerializeField] Key talkKey = Key.Space;
        InputAction rightTalkAction;
        InputDevice rightTalkDevice;
        bool rightTalkPressed, rightTalkReleased, recordingFromRight;
        [SerializeField, Range(0.0001f, 0.05f)] float silenceRms = 0.003f;
        [SerializeField] bool showDebugOverlay = true;
        public string Status { get; private set; } = "就绪";
        public int AcceptedTurns { get; private set; }
        public bool Recording => clip != null;
        string[] devices = Array.Empty<string>();
        string selected;
        AudioClip clip;
        int read, voiced;
        int captureRate;
        float[] interleavedSamples;
        bool finishing;
        float started;
        double asrReleasedAt;
        GuideQwenAsr asrTurn;
        public string AsrPartialText { get; private set; } = "";
        public string AsrFinalText { get; private set; } = "";
        public event Action<string> AsrPartialChanged;
        public event Action<string> AsrFinalized;
        internal event Action CaptureStarted;
        internal event Action UserInterrupted;
        internal event Action<GuideReply> PlaybackStarted;
        internal event Action<GuideReply> PlaybackCompleted;
        internal event Action<GuideReply> PlaybackFailed;
        internal GuideConversationPanel ConversationPanel { get; set; }
        internal string PresentationStatus => mediaBlock ?? Status;
        internal string SelectedMicrophone => selected ?? "无设备";
        public bool CanChangeDevice => !Recording && !finishing && asrTurn == null;
        internal Key TalkKey => talkKey;
        CancellationTokenSource textRequest;
        bool visitorTextRequest;
        GuideDialogue dialogue;
        GuideApiConfiguration configuration;
        GuideTourNavigation navigation;
        GuideReplyPlayer replyPlayer;
        GuideArrivalNarration arrival;
        string mediaBlock;
        public bool DialogueAllowed => mediaBlock == null;
        internal bool VisitorApproachAllowed => DialogueAllowed && !Recording && !finishing &&
            textRequest == null && approved.Count == 0;
        bool PlaybackAvailable => replyPlayer && replyPlayer.isActiveAndEnabled;
        internal bool CanStartArrival => DialogueAllowed && isActiveAndEnabled && PlaybackAvailable &&
            !Recording && !finishing && textRequest == null && approved.Count == 0;
        public GuideReply ApprovedReply { get; private set; }

        internal GuideBubbleState BubbleState
        {
            get
            {
                if (!isActiveAndEnabled || !DialogueAllowed) return GuideBubbleState.Waiting;
                if (Recording) return GuideBubbleState.Listening;
                var background = navigation?.Protocol.State == GuideState.Moving
                    ? GuideBubbleState.Navigating : GuideBubbleState.Waiting;
                if (replyPlayer && replyPlayer.HasStartedReply)
                    return replyPlayer.ReplyFinished ? background : GuideBubbleState.Replying;
                if (finishing || (visitorTextRequest && textRequest != null && !textRequest.IsCancellationRequested) ||
                    (ApprovedReply != null && !ApprovedReply.ArrivalTicket.HasValue))
                    return GuideBubbleState.Thinking;
                return background;
            }
        }

        readonly System.Collections.Generic.HashSet<GuideReply> approved = new System.Collections.Generic.HashSet<GuideReply>();
        public void AcceptSegment(GuideReply reply)
        {
            if (!DialogueAllowed) return;
            approved.Add(reply); ApprovedReply = reply; ReplyReady?.Invoke(reply);
        }
        public event Action<GuideReply> ReplyReady;
        public event Action PlaybackInterrupted;
        public string PlayingSubtitle { get; internal set; }
        internal void ReportPlaybackStarted(GuideReply reply)
        {
            PlaybackStarted?.Invoke(reply);
        }
        public bool IsCurrent(GuideReply reply) => reply != null && dialogue.IsCurrent(reply) && (approved.Contains(reply) || reply == ApprovedReply);
        internal void DiscardPlayback(GuideReply reply)
        {
            if (reply == null) return;
            approved.Remove(reply);
            if (ApprovedReply == reply) ApprovedReply = null;
        }
        internal bool AwaitingDeparture(GuideReply reply) =>
            IsCurrent(reply) && dialogue.AwaitingDeparture(reply);
        internal Transform ExhibitTarget(GuideReply reply)
        {
            var protocol = navigation.Protocol;
            if (!IsCurrent(reply) || !protocol.HasReachedDestination) return null;
            var station = GetComponent<GuideStationRegistry>().Get(protocol.Destination);
            if (reply.ExhibitStage == ArrivalStage.Platform) return station.platform ? station.platform.transform : null;
            if (reply.ExhibitStage == ArrivalStage.VideoInvitation) return station.HasVideo ? station.videoBoard.transform : null;
            return station.monument;
        }

        public bool ConfirmPlayed(GuideReply reply)
        {
            if (!IsCurrent(reply) || !dialogue.ConfirmPlayed(reply)) return false;
            approved.Remove(reply);
            if (ApprovedReply == reply) ApprovedReply = null;

            if (reply.ArrivalTicket.HasValue)
            {
                var ticket = reply.ArrivalTicket.Value;
                if (navigation.Protocol.ReportPlayback(ticket, reply.Pcm.Length / 2, true))
                    navigation.Protocol.CompleteStage(ticket);
            }
            if (reply.StreamingSpeech) Status = "播报完成";
            PlaybackCompleted?.Invoke(reply);
            return true;
        }
        internal void RecordPartial(GuideReply reply, int samples)
        {
            dialogue?.RecordPartial(reply, samples);
            if (reply?.ArrivalTicket is PlaybackTicket ticket &&
                navigation.Protocol.ReportPlayback(ticket, samples, false))
                arrival?.SaveCheckpoint(reply, samples);
        }
        void Awake()
        {
            configuration = GetComponent<GuideApiConfiguration>();
            var registry = GetComponent<GuideStationRegistry>();
            replyPlayer = GetComponent<GuideReplyPlayer>();
            var driver = replyPlayer != null && replyPlayer.voiceSource != null
                ? replyPlayer.voiceSource.GetComponent<GuideLocomotion>() : null;
            navigation = GetComponent<GuideTourNavigation>();
            if (navigation == null) navigation = gameObject.AddComponent<GuideTourNavigation>();
            navigation.Bind(registry, driver);
            dialogue = new GuideDialogue(registry, navigation.Protocol, navigation);
            if (registry != null)
            {
                var media = GetComponent<GuideMediaCoordinator>();
                if (media == null) media = gameObject.AddComponent<GuideMediaCoordinator>();
                media.Bind(registry, this);
                arrival = GetComponent<GuideArrivalNarration>();
                if (arrival == null) arrival = gameObject.AddComponent<GuideArrivalNarration>();
                arrival.Bind(navigation.Protocol, registry, this);
                dialogue.Arrival = arrival;
            }
        }

        internal void ResumeArrival(PlaybackTicket ticket, GuideReply previous, int startSample)
        {
            if (CanStartArrival && navigation.Protocol.Accept(ticket))
            {
                AcceptSegment(dialogue.RestoreArrival(ticket, previous, startSample));
            }
        }

        internal async Task NarrateArrivalAsync(PlaybackTicket ticket, string prompt, CancellationToken cancellation)
        {
            if (!CanStartArrival || !navigation.Protocol.Accept(ticket)) return;
            var stage = navigation.Protocol.Stage;
            if (stage == ArrivalStage.Platform || stage == ArrivalStage.VideoInvitation)
            {
                try
                {
                    cancellation.ThrowIfCancellationRequested();
                    var name = stage == ArrivalStage.Platform ? "Platform" : "Video";
                    var pcm = Resources.Load<TextAsset>("GuideAI/ArrivalAudio/" + name);
                    var text = Resources.Load<TextAsset>("GuideAI/ArrivalAudio/" + name + "Text");
                    if (!pcm || !text || pcm.bytes.Length == 0 || pcm.bytes.Length % 2 != 0)
                        throw new System.IO.InvalidDataException("固定到站语音资源无效");
                    var station = GetComponent<GuideStationRegistry>().Get(navigation.Protocol.Destination);
                    if (stage == ArrivalStage.Platform && station.platform == null ||
                        stage == ArrivalStage.VideoInvitation && !station.HasVideo)
                        throw new System.IO.InvalidDataException("展点功能与固定说明不符");
                    var fixedReply = new GuideReply("fixed_" + name + "_" + ticket.Task,
                        text.text.Trim(), pcm.bytes) { ExhibitStage = stage };
                    var reply = dialogue.RestoreArrival(ticket, fixedReply, 0);
                    AcceptSegment(reply);
                }
                catch (Exception ex)
                {
                    arrival.HoldIfStarted();
                    Status = "到站讲解暂不可用：" + ex.GetType().Name;
                }
                return;
            }
            await NarrateTextArrivalAsync(ticket, prompt, cancellation);
        }

        internal void SetMediaBlock(string reason)
        {
            if (reason != null && mediaBlock == null)
            {
                mediaBlock = reason;
                StopForInteraction();
                return;
            }
            mediaBlock = reason;
        }

        void OnEnable()
        {
            rightTalkAction = new InputAction("Guide Right B Talk", InputActionType.Button,
                "<XRController>{RightHand}/secondaryButton");
            rightTalkAction.performed += context =>
            {
                rightTalkDevice = context.control.device;
                rightTalkPressed = true;
            };
            rightTalkAction.canceled += context => rightTalkReleased = true;
            rightTalkAction.Enable();
            RefreshDevices();
            StartCoroutine(WarmMicrophone());
        }

        AudioClip warmupClip;
        string warmupDevice;
        bool microphoneWarming;

        System.Collections.IEnumerator WarmMicrophone()
        {
            microphoneWarming = true;
            yield return null;
            if (selected != null && !Recording)
            {
                warmupDevice = selected;
                try { warmupClip = Microphone.Start(warmupDevice, false, 1, Rate); }
                catch (Exception) { /* Normal capture reports device errors and permits retry. */ }
                float deadline = Time.realtimeSinceStartup + 1;
                while (warmupClip && Time.realtimeSinceStartup < deadline)
                {
                    int position;
                    try { position = Microphone.GetPosition(warmupDevice); }
                    catch (Exception) { break; }
                    if (position > 0) break;
                    yield return null;
                }
            }
            EndMicrophoneWarmup();
        }

        void EndMicrophoneWarmup()
        {
            if (warmupClip)
            {
                  try { Microphone.End(warmupDevice); }
                  catch (Exception) { /* Device may have been disconnected during preparation. */ }
                Destroy(warmupClip);
                warmupClip = null;
            }
            microphoneWarming = false;
        }

        public void RefreshDevices()
        {
            if (Recording || finishing) return;
            devices = Microphone.devices;
            if (Array.IndexOf(devices, selected) < 0) selected = devices.Length > 0 ? devices[0] : null;
            Status = selected == null ? "未找到麦克风，请连接后刷新" : "就绪";
        }

        internal void ChangeMicrophone(bool refresh)
        {
            if (!CanChangeDevice) return;
            if (!refresh)
            {
                if (devices.Length > 0) selected = devices[(Array.IndexOf(devices, selected) + 1) % devices.Length];
                return;
            }
            RefreshDevices();
        }
        void Update()
        {
            var keyboard = Keyboard.current;
            bool rightPressed = rightTalkPressed;
            bool rightReleased = rightTalkReleased;
            rightTalkPressed = rightTalkReleased = false;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) { Interrupt(); return; }
            if (!Recording && (rightPressed || keyboard != null && keyboard[talkKey].wasPressedThisFrame))
            {
                Begin();
                recordingFromRight = Recording && rightPressed;
            }
            UpdateAsr();
            if (!Recording) return;
            if (recordingFromRight && (rightTalkDevice == null || !rightTalkDevice.added || !rightTalkDevice.enabled))
            {
                Finish(true);
                Status = "右手柄已断开，录音已取消";
                return;
            }
            try
            {
                int position = Microphone.GetPosition(selected);
                if (position < read || (Time.realtimeSinceStartup - started > 1 && !Microphone.IsRecording(selected)))
                    throw new InvalidOperationException("麦克风已断开，请刷新设备");
                Drain(position, false);
                bool released = recordingFromRight ? rightReleased :
                    keyboard != null && keyboard[talkKey].wasReleasedThisFrame;
                if (released || Time.realtimeSinceStartup - started >= LimitSeconds) Finish(false);
            }
            catch (Exception ex) { ResetSession(); Status = "录音失败，可重试：" + ex.GetType().Name; }
        }
        public void Begin()
        {
            if (microphoneWarming) { Status = "正在准备麦克风，请稍候再按住说话"; return; }
            if (!DialogueAllowed || Recording || !isActiveAndEnabled) return;
            try
            {
                if (selected == null || Array.IndexOf(Microphone.devices, selected) < 0) { RefreshDevices(); Status = "请选择可用麦克风后重试"; return; }
                StopForInteraction();
                Microphone.GetDeviceCaps(selected, out int minimum, out int maximum);
                int requestedRate = maximum > 0 ? Mathf.Clamp(Rate, Mathf.Max(1, minimum), maximum) : Rate;
                clip = Microphone.Start(selected, false, LimitSeconds + 2, requestedRate);
                if (clip == null || clip.frequency <= 0)
                    throw new InvalidOperationException("麦克风采样格式不可用");
                captureRate = clip.frequency;
                read = voiced = 0;
                started = Time.realtimeSinceStartup;
                AsrFinalText = "";
                PublishPartial("");
                string station = null;
                if (navigation.Protocol.HasReachedDestination)
                    station = GetComponent<GuideStationRegistry>()?.Get(navigation.Protocol.Destination).VisitorName;
                asrTurn = new GuideQwenAsr(configuration.ResolveAsrEndpoint(), configuration.ReadAsrApiKey(), captureRate, station);
                Status = "录音中 · 千问识别";
                CaptureStarted?.Invoke();
            }
            catch (Exception ex) { ResetSession(); Status = "无法开始：" + ex.GetType().Name; }
        }
        void Drain(int end, bool flush)
        {
            if (end < read || end > clip.samples) throw new InvalidOperationException("麦克风采样位置无效");
            int packetSize = Mathf.Max(1, captureRate / 25);
            int channels = clip.channels;
            while (end - read >= packetSize || flush && end > read)
            {
                int frames = Math.Min(packetSize, end - read);
                // The decoder owns each mono packet after Push. Only reuse the capture scratch buffer.
                var monoFrames = new float[frames];
                var samples = monoFrames;
                if (channels > 1)
                {
                    int sampleCount = frames * channels;
                    if (interleavedSamples == null || interleavedSamples.Length != sampleCount)
                        interleavedSamples = new float[sampleCount];
                    samples = interleavedSamples;
                }
                if (!clip.GetData(samples, read)) throw new InvalidOperationException("读取录音失败");
                if (channels > 1)
                {
                    for (int frame = 0; frame < frames; frame++)
                    {
                        float sum = 0;
                        for (int channel = 0; channel < channels; channel++) sum += samples[frame * channels + channel];
                        monoFrames[frame] = sum / channels;
                    }
                }
                double energy = 0;
                foreach (float sample in monoFrames) energy += sample * sample;
                read += frames;
                if (Math.Sqrt(energy / frames) >= silenceRms)
                {
                    voiced += frames;
                }
                asrTurn.Push(monoFrames);
            }
        }

        public void Finish(bool cancel)
        {
            if (!Recording || finishing) return;
            FinishAsr(cancel);
        }

        void FinishAsr(bool cancel)
        {
            if (cancel)
            {
                ResetSession();
                Status = "已取消";
                return;
            }
            asrReleasedAt = GuideDialogue.Clock;
            finishing = true;
            try
            {
                Drain(Microphone.GetPosition(selected), true);
                StopCapture();

                if (read < captureRate / 5 || voiced < captureRate / 10)
                {
                    ResetSession();
                    Status = "录音太短或未检测到声音，请重试";
                    return;
                }
                Status = "正在确认识别结果";
                asrTurn.Finish();
            }
            catch (Exception ex)
            {
                ResetSession();
                Status = "结束录音失败，可重试：" + ex.GetType().Name;
            }
        }

        void UpdateAsr()
        {
            var turn = asrTurn;
            if (turn == null) return;
            var completion = turn.Completion;
            bool timedOut = finishing && !completion.IsCompleted && GuideDialogue.Clock - asrReleasedAt >= 3;
            if (completion.IsFaulted || completion.IsCanceled || timedOut)
            {
                ResetSession();
                Status = timedOut ? "千问识别超时，请重试" : "千问识别失败，请重试";
                return;
            }
            if (!finishing || completion.Status != TaskStatus.RanToCompletion)
            {
                PublishPartial(turn.Partial);
                return;
            }

            asrTurn = null;
            var text = completion.Result;
            turn.Dispose();
            finishing = false;
            AsrFinalText = text ?? "";
            PublishPartial("");
            if (string.IsNullOrWhiteSpace(AsrFinalText))
            {
                Status = "未识别到有效文字，请重试";
                return;
            }

            AcceptedTurns++;
            Status = "识别完成";
            timing = new GuideReplyTiming(asrReleasedAt);
            timing.Mark("recognized");
            AsrFinalized?.Invoke(AsrFinalText);
            if (DialogueAllowed && isActiveAndEnabled)
                _ = RespondToFinalTextAsync(AsrFinalText);
        }

        GuideReplyTiming timing;
        internal string LastTiming => timing?.ToString() ?? "";
        internal int LastTextRequestCount { get; private set; }
        internal int LastRewriteCount { get; private set; }
        internal string LastFailureReason { get; private set; }
        internal string LastRejectedReply { get; private set; }

        internal async Task RespondToFinalTextAsync(string text)
        {
            if (!DialogueAllowed || !isActiveAndEnabled || !PlaybackAvailable ||
                textRequest != null || string.IsNullOrWhiteSpace(text)) return;
            var owner = new CancellationTokenSource();
            owner.CancelAfter(TimeSpan.FromSeconds(Math.Max(120, configuration.RequestTimeoutSeconds)));
            textRequest = owner;
            visitorTextRequest = true;
            var panel = ConversationPanel;
            long captionTurn = panel ? panel.CurrentTurn : 0;
            long turn = dialogue.BeginTurn();
            string id = Guid.NewGuid().ToString("N");

            void Display(GuideCaptionEvent kind, string value = null)
            {
                if (panel) panel.TryApplyReply(captionTurn, id, kind, value);
            }
            GuideReply spokenReply = null;
            var trace = timing ??= new GuideReplyTiming(GuideDialogue.Clock);
            if (trace.Started) timing = trace = new GuideReplyTiming(GuideDialogue.Clock);
            trace.Mark("start");
            var preparedSpeech = new GuidePreparedSpeech(configuration, owner.Token) { Timing = trace };
            string control = null;
            bool local = false;
            GuideTextLlmClient client = null;
            LastRejectedReply = null; LastFailureReason = null; LastTextRequestCount = LastRewriteCount = 0;
            Status = "思考中";
            Display(GuideCaptionEvent.Started);
            try
            {
                configuration.ValidateStreamingSettings();
                if (configuration.ReadSpeechApiKey().Length == 0)
                    throw new InvalidOperationException("请配置语音合成 API Key");
                client = new GuideTextLlmClient(configuration) { Timing = trace };
                preparedSpeech.Prepare();
                using var textTimeout = CancellationTokenSource.CreateLinkedTokenSource(owner.Token);
                textTimeout.CancelAfter(TimeSpan.FromSeconds(configuration.RequestTimeoutSeconds));
                await dialogue.RespondTextStreamingAsync(client, turn, text.Trim(), Display, textTimeout.Token, (piece, face, animation) =>
                {
                    owner.Token.ThrowIfCancellationRequested();
                    if (owner != textRequest) throw new OperationCanceledException();
                    trace.Mark("approved");
                    if (spokenReply == null)
                    {
                        spokenReply = dialogue.CreateTextReply(id, turn, configuration);
                        spokenReply.Timing = trace;
                    }
                    spokenReply.AppendText(piece, face, animation);
                    if (control != null && GuideControlVoice.TryLoad(configuration, control, piece, out var cached))
                    {
                        local = true;
                        trace.Mark("local");
                        spokenReply.Append(cached);
                        spokenReply.Captions.Add(new GuideReply.CaptionCue {
                            Text = piece, ModelFace = face, ModelAnimation = animation,
                            Line = 0, EndSample = spokenReply.SampleCount
                        });
                        return;
                    }
                    preparedSpeech.AppendApproved(piece, bytes =>
                    {
                        owner.Token.ThrowIfCancellationRequested();
                        if (owner != textRequest || !DialogueAllowed) throw new OperationCanceledException();
                        spokenReply.Append(bytes);
                        if (spokenReply.ReceivedBytes == bytes.Length)
                        { dialogue.OfferTextReply(spokenReply); AcceptSegment(spokenReply); }
                    }, spokenReply.AddCaption);
                }, preparedSpeech.StartAnswer, key => control = key);
                if (owner != textRequest) return;
                textTimeout.CancelAfter(Timeout.Infinite);
                Status = "文字已生成 · 语音合成中";
                Display(GuideCaptionEvent.TextCompleted);
                if (spokenReply == null) throw new System.IO.InvalidDataException("没有可朗读文本");
                spokenReply.TextComplete = true;
                if (local)
                {
                    if (!DialogueAllowed) throw new OperationCanceledException();
                    dialogue.OfferTextReply(spokenReply);
                    AcceptSegment(spokenReply);
                }
                else await preparedSpeech.CompleteAsync();
                owner.Token.ThrowIfCancellationRequested();
                if (owner != textRequest || !dialogue.IsCurrent(spokenReply)) throw new OperationCanceledException();
                spokenReply.Complete(spokenReply.Transcript);
                Status = "语音播放中";
            }
            catch (Exception error)
            {
                LastFailureReason = error.GetType().Name + ": " + error.Message;
                LastRejectedReply = error.Data["rejectedReply"] as string;
                bool timedOut = owner.IsCancellationRequested;
                owner.Cancel();
                await preparedSpeech.StopAsync();
                if (owner != textRequest) return;
                string failure = timedOut || error is OperationCanceledException ? "语音回复中断或超时"
                    : error is InvalidOperationException && configuration.ReadTextApiKey().Length == 0
                        ? "请配置 AI 回答 API Key"
                    : error is InvalidOperationException && configuration.ReadSpeechApiKey().Length == 0
                        ? "请配置语音合成 API Key" : "语音回复失败，可重试";

                Status = failure;
                Display(GuideCaptionEvent.Failed, failure);
                // Record the real playback position before invalidating its registration.
                PlaybackInterrupted?.Invoke();
                if (spokenReply != null) { spokenReply.Failed = true; spokenReply.Cancelled = error is OperationCanceledException; }
                dialogue.Invalidate();
                approved.Clear(); ApprovedReply = null;
            }
            finally
            {
                await preparedSpeech.StopAsync();
                if (owner == textRequest)
                {
                    LastTextRequestCount = client?.RequestCount ?? 0;
                    LastRewriteCount = dialogue.LastRewriteCount;
                    textRequest = null;
                    visitorTextRequest = false;
                }
                owner.Dispose();
            }
        }

        void PublishPartial(string text)
        {
            if (AsrPartialText == text) return;
            AsrPartialText = text;
            AsrPartialChanged?.Invoke(text);
        }
        void StopCapture()
        {
            if (clip==null) return;
            Microphone.End(selected); Destroy(clip); clip=null;
        }
        void ReportVoiceFailure(string reason)
        {
            if (arrival?.Pending == true) arrival.HoldIfStarted();
            else navigation.ReportFailure(reason);
        }
        internal void ReportPlaybackFailure(string reason)
        {
            PlaybackFailed?.Invoke(ApprovedReply);
            ReportVoiceFailure(reason);
            ResetSession();
            Status = "语音播放异常，可重试";
        }
        internal void ReplyPlayerDisabled()
        {
            if (textRequest != null || approved.Count > 0)
                StopForInteraction();
        }

        public void Interrupt()
        {
            StopForInteraction();
            Status = "已打断";
            UserInterrupted?.Invoke();
        }
        internal void StopForInteraction()
        {
            arrival?.HoldIfStarted();
            if (Recording || finishing || asrTurn != null || textRequest != null)
            {
                ResetSession();
                return;
            }
            if (approved.Count == 0) return;
            // Stop local playback after the request has already finished.

            PlaybackInterrupted?.Invoke();
            dialogue.Invalidate();
            ApprovedReply = null;
            approved.Clear();
        }
        void ResetSession()
        {
            PlaybackInterrupted?.Invoke();
            dialogue?.Invalidate(); ApprovedReply=null; approved.Clear();

            var oldTextRequest = textRequest;
            textRequest = null;
            visitorTextRequest = false;
            oldTextRequest?.Cancel();
            if (asrTurn != null)
            {
                asrTurn.Dispose();
                asrTurn = null;
                PublishPartial("");
            }
            finishing = false;
            StopCapture();
        }
        void OnDisable()
        {
            rightTalkAction?.Dispose();
            rightTalkAction = null;
            rightTalkDevice = null;
            rightTalkPressed = rightTalkReleased = recordingFromRight = false;
            StopAllCoroutines();
            EndMicrophoneWarmup();
            ResetSession();
        }
        void OnApplicationFocus(bool focus)
        {
            if (focus) return;
            if (asrTurn != null || Recording)
            {
                ResetSession();
                Status = "失去焦点，已取消识别";
            }
            else if (textRequest != null || approved.Count > 0)
            {
                StopForInteraction();
                Status = "失去焦点，已打断回复";
                UserInterrupted?.Invoke();
            }
        }
        void OnGUI()
        {
            if (ConversationPanel != null || !showDebugOverlay) return;
            GUILayout.BeginArea(new Rect(12,12,410,300), GUI.skin.box);
            GUILayout.Label("导游麦克风 · "+PresentationStatus);
            GUILayout.Label(selected ?? "无设备");
            GUI.enabled=!Recording && !finishing;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("切换设备")) ChangeMicrophone(false);
            if (GUILayout.Button("刷新设备")) ChangeMicrophone(true);
            GUILayout.EndHorizontal(); GUI.enabled=true;
            GUILayout.Label("按住 "+talkKey+" 说话，松开确认识别，Esc 取消录音");
            if (Recording || finishing) GUILayout.Label("实时识别 · " + AsrPartialText);
            if (AsrFinalText.Length != 0) GUILayout.Label("千问识别 · " + AsrFinalText);
            if (navigation?.WaitingAtDestination == true) GUILayout.Label("导游已在展点停稳，请沿路靠近导游听讲解。");
            if (!string.IsNullOrEmpty(PlayingSubtitle)) GUILayout.Label(PlayingSubtitle);
            GUILayout.EndArea();
        }
    }
}
