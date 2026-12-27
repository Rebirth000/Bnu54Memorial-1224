#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
#define GUIDE_WINDOWS_MIC
#endif

using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Bnu.GuideAI
{
    // Unity input, ASR state transitions and all Unity microphone calls stay on the main thread.
    [RequireComponent(typeof(GuideApiConfiguration))]
    public sealed partial class GuideMicrophoneInput : MonoBehaviour
    {
        const int Rate = 16000, LimitSeconds = 30;
        [SerializeField] bool showDebugOverlay = true;
        public string Status { get; private set; } = "就绪";
        public int AcceptedTurns { get; private set; }
#if GUIDE_WINDOWS_MIC
        GuideWindowsMicrophone windowsMic;
#endif
        public bool Recording { get; private set; }
        string[] devices = Array.Empty<string>();
        string selected;
        bool finishing;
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
        public bool CanChangeDevice => !Recording && !finishing && asrTurn == null && mergeUntil == 0;
        CancellationTokenSource textRequest;
        bool visitorTextRequest;
        GuideDialogue dialogue;
        GuideApiConfiguration configuration;
        GuideTourNavigation navigation;
        GuideReplyPlayer replyPlayer;
        GuideArrivalNarration arrival;
        string mediaBlock;
        public bool DialogueAllowed => mediaBlock == null;
        internal bool IntroducingDisplay => navigation && navigation.Protocol.HasReachedDestination &&
            navigation.Protocol.Stage is ArrivalStage.Platform or ArrivalStage.VideoInvitation;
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
                StopMonitoring();
                StopForInteraction();
                return;
            }
            mediaBlock = reason;
        }

        void OnEnable()
        {
            hasFocus = Application.isFocused;
            RefreshDevices();
#if UNITY_EDITOR
            // Let editor replay tests inject PCM without opening a live microphone.
            if (UnityEditor.SessionState.GetBool("Bnu.GuideAI.Replay", false))
            {
                UnityEditor.SessionState.EraseBool("Bnu.GuideAI.Replay");
                monitorFault = true;
                retryAfter = double.MaxValue;
            }
#endif
        }

        public void RefreshDevices()
        {
            if (Recording || finishing) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!AndroidInputReady(false)) return;
#endif
            devices = Microphone.devices;
            if (Array.IndexOf(devices, selected) < 0) selected = devices.Length > 0 ? devices[0] : null;
            PrepareSelectedDevice();
        }

        void PrepareSelectedDevice()
        {
            StopMonitoring();
            monitorFault = false;
            Status = selected == null ? "未找到麦克风，请连接后刷新" : "就绪";
#if GUIDE_WINDOWS_MIC
            if (windowsMic != null && windowsMic.Device == selected && !windowsMic.Ready && windowsMic.Error == null)
            {
                Status = Preparing;
                return;
            }
            windowsMic?.Dispose();
            windowsMic = null;
            // Keep the existing Unity backend for other inputs and standalone headsets.
            if (isActiveAndEnabled && selected != null &&
                selected.IndexOf("Oculus Virtual Audio Device", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                windowsMic = new GuideWindowsMicrophone(selected, Rate);
                Status = Preparing;
            }
#endif
        }

        internal void ChangeMicrophone(bool refresh)
        {
            if (!CanChangeDevice) return;
            if (!refresh)
            {
                if (devices.Length > 1)
                {
                    selected = devices[(Array.IndexOf(devices, selected) + 1) % devices.Length];
                    PrepareSelectedDevice();
                }
                return;
            }
            RefreshDevices();
        }
        const string Preparing = "正在准备麦克风";

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                Interrupt();
                waitForSilence = true;
                return;
            }
            UpdateMonitoring();
            UpdateAsr();
        }

        void UpdateAsr()
        {
            if (!CollectEarlierWords()) return;
            var turn = asrTurn;
            if (turn == null) return;
            var completion = turn.Completion;
            bool timedOut = finishing && !completion.IsCompleted && GuideDialogue.Clock - asrReleasedAt >= 3;
            if (completion.IsFaulted || completion.IsCanceled || timedOut)
            {
                waitForSilence = true;
                ResetSession();
                Status = timedOut ? "千问识别超时，请重试" : "千问识别失败，请重试";
                return;
            }
            if (!finishing || completion.Status != TaskStatus.RanToCompletion)
            {
                PublishPartial(previousWords + turn.Partial);
                return;
            }

            if (earlierTurns.Count > 0) return;
            asrTurn = null;
            var text = completion.Result;
            turn.Dispose();
            finishing = false;
            // Never execute the old destination if the correction was lost.
            if (string.IsNullOrWhiteSpace(text))
            {
                bool retry = clearSpeech || previousWords.Length > 0;
                previousWords = "";
                PublishPartial("");
                if (retry && DialogueAllowed && isActiveAndEnabled)
                {
                    timing = new GuideReplyTiming(asrReleasedAt);
                    _ = RespondAsync("", true);
                }
                else
                {
                    mergeUntil = 0;
                    ReleaseWarmup();
                    Status = "未识别到有效文字，请重试";
                }
                return;
            }

            previousWords += text;
            PublishPartial(previousWords);
            timing = new GuideReplyTiming(asrReleasedAt);
            timing.Mark("recognized");
            _ = RespondToFinalTextAsync(previousWords);
        }

        GuideReplyTiming timing;
        internal string LastTiming => timing?.ToString() ?? "";
        internal int LastTextRequestCount { get; private set; }
        internal int LastRewriteCount { get; private set; }
        internal string LastFailureReason { get; private set; }
        internal string LastRejectedReply { get; private set; }

        internal Task RespondToFinalTextAsync(string text) => RespondAsync(text, false);

        async Task RespondAsync(string text, bool repeatOnly)
        {
            if (!DialogueAllowed || !isActiveAndEnabled || !PlaybackAvailable ||
                textRequest != null || (!repeatOnly && string.IsNullOrWhiteSpace(text)))
            {
                mergeUntil = 0;
                previousWords = "";
                PublishPartial("");
                ReleaseWarmup();
                return;
            }
            var owner = warmOwner ?? new CancellationTokenSource();
            warmOwner = null;
            owner.CancelAfter(TimeSpan.FromSeconds(Math.Max(120, configuration.RequestTimeoutSeconds)));
            textRequest = owner;
            visitorTextRequest = true;
            var panel = ConversationPanel;
            long captionTurn = panel ? panel.CurrentTurn : 0;
            long turn = dialogue.BeginTurn();
            string id = Guid.NewGuid().ToString("N");

            // Generate from final ASR fragments immediately. Only this request owns
            // its buffered effects; a continuation drops them without touching history.
            bool confirmed = mergeUntil == 0, abandoned = false;
            var protocol = navigation.Protocol;
            long task = protocol.TaskId, generation = protocol.PlaybackGeneration;
            System.Collections.Generic.List<Action> deferred = null;
            void OnConfirmed(Action effect)
            {
                if (confirmed) effect();
                else (deferred ??= new()).Add(effect);
            }
            async Task ConfirmSpeechAsync()
            {
                if (confirmed) return;
                while (textRequest == owner && ContinuationPossible(GuideDialogue.Clock))
                    await Task.Yield();
                if (textRequest != owner || owner.IsCancellationRequested) return;
                if (!DialogueAllowed || protocol.TaskId != task || protocol.PlaybackGeneration != generation)
                {
                    // A changed route cannot inherit a speculative answer or action.
                    ResetSession();
                    return;
                }
                mergeUntil = 0;
                previousWords = "";
                confirmed = true;
                PublishPartial("");
                if (!repeatOnly)
                {
                    AsrFinalText = text;
                    AcceptedTurns++;
                    AsrFinalized?.Invoke(text);
                }
                if (deferred == null) return;
                foreach (var effect in deferred)
                {
                    if (textRequest != owner || owner.IsCancellationRequested) return;
                    effect();
                }
                deferred = null;
            }
            void Display(GuideCaptionEvent kind, string value = null) => OnConfirmed(() =>
            {
                if (panel) panel.TryApplyReply(captionTurn, id, kind, value);
            });

            GuideReply spokenReply = null;
            GuideExpression? openingFace = null;
            string openingAnimation = null;
            var trace = timing ??= new GuideReplyTiming(GuideDialogue.Clock);
            if (trace.Started) timing = trace = new GuideReplyTiming(GuideDialogue.Clock);
            trace.Mark("start");
            var preparedSpeech = warmVoice ?? new GuidePreparedSpeech(configuration, owner.Token);
            warmVoice = null;
            preparedSpeech.Timing = trace;
            string control = null;
            bool local = false;
            GuideTextLlmClient client = null;
            LastRejectedReply = null; LastFailureReason = null; LastTextRequestCount = LastRewriteCount = 0;
            Status = "思考中";
            Task confirmation = ConfirmSpeechAsync();
            Display(GuideCaptionEvent.Started);
            try
            {
                configuration.ValidateStreamingSettings();
                if (configuration.ReadSpeechApiKey().Length == 0)
                    throw new InvalidOperationException("请配置语音合成 API Key");
                using var textTimeout = CancellationTokenSource.CreateLinkedTokenSource(owner.Token);
                textTimeout.CancelAfter(TimeSpan.FromSeconds(configuration.RequestTimeoutSeconds));
                void Speak(string piece, GuideExpression? face, string animation)
                {
                    owner.Token.ThrowIfCancellationRequested();
                    if (owner != textRequest) throw new OperationCanceledException();
                    trace.Mark("approved");
                    if (spokenReply == null)
                    {
                        face ??= openingFace;
                        animation ??= openingAnimation;
                        spokenReply = dialogue.CreateTextReply(id, turn, configuration);
                        spokenReply.Timing = trace;
                    }
                    spokenReply.AppendText(piece, face, animation);
                    if (control != null && TryPrompt(control, piece, out var cached))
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
                        if (abandoned) return;
                        spokenReply.Append(bytes);
                        if (spokenReply.ReceivedBytes == bytes.Length)
                            OnConfirmed(() =>
                            {
                                dialogue.OfferTextReply(spokenReply);
                                AcceptSegment(spokenReply);
                            });
                    }, spokenReply.AddCaption);
                }
                if (repeatOnly)
                {
                    control = "RepeatRequest";
                    var prompt = GuideControlVoice.Text(control);
                    Display(GuideCaptionEvent.TextDelta, prompt);
                    Speak(prompt, GuideExpression.Question, "none");
                    spokenReply.PreserveContext = true;
                }
                else
                {
                    client = new GuideTextLlmClient(configuration) { Timing = trace };
                    preparedSpeech.Prepare();
                    await dialogue.RespondTextStreamingAsync(client, turn, text.Trim(), Display, textTimeout.Token,
                        Speak, preparedSpeech.StartAnswer, key => control = key, () => confirmation,
                        (face, animation) =>
                        {
                            owner.Token.ThrowIfCancellationRequested();
                            openingFace = face;
                            openingAnimation = animation;
                            spokenReply?.ApplyOpening(face, animation);
                            trace.Mark("openingCue");
                        }, OnConfirmed);
                }
                if (owner != textRequest) return;
                textTimeout.CancelAfter(Timeout.Infinite);
                Status = "文字已生成 · 语音合成中";
                Display(GuideCaptionEvent.TextCompleted);
                if (spokenReply == null) throw new System.IO.InvalidDataException("没有可朗读文本");
                spokenReply.TextComplete = true;
                if (!local) await preparedSpeech.CompleteAsync();
                await confirmation;
                owner.Token.ThrowIfCancellationRequested();
                if (local)
                {
                    if (owner != textRequest || !DialogueAllowed) throw new OperationCanceledException();
                    dialogue.OfferTextReply(spokenReply);
                    AcceptSegment(spokenReply);
                }
                if (owner != textRequest || !dialogue.IsCurrent(spokenReply)) throw new OperationCanceledException();
                spokenReply.Complete(spokenReply.Transcript);
                if (!local && (control == "RepeatRequest" || control == "OffTopic"))
                    RememberPrompt(control, spokenReply);
                Status = "语音播放中";
            }
            catch (Exception error)
            {
                if (owner != textRequest) return;
                if (!confirmed)
                {
                    // A failed speculative answer must not interrupt continued speech.
                    abandoned = true;
                    deferred?.Clear();
                    Display(GuideCaptionEvent.Started);
                    await confirmation;
                    if (owner != textRequest) return;
                }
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
                        ? "请配置语音合成 API Key"
                    : error is IncompleteGuideResponseException || error is Newtonsoft.Json.JsonException ||
                        (error is System.IO.InvalidDataException && spokenReply == null)
                        ? "回答格式异常，请重试"
                    : spokenReply == null ? "生成回答失败，请重试" : "语音合成或回复中断，请重试";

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
                if (owner == textRequest) dialogue.WebSearch.CancelLookup();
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
            ResetUtterance();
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
            }
            PublishPartial("");
            finishing = false;
        }
        // An explicit visitor handover is independent of barge-in, loss of
        // focus, cancellation and rerouting. Do not inherit pending commands.
        public void BeginNewVisitor()
        {
            ResetSession();
            ResetDetector();
            dialogue?.ResetVisitorSession();
            if (ConversationPanel) ConversationPanel.ClearVisitorHistory();
            AsrPartialText = AsrFinalText = PlayingSubtitle = "";
            LastFailureReason = LastRejectedReply = null;
            LastTextRequestCount = LastRewriteCount = AcceptedTurns = 0;
            timing = null;
            if (DialogueAllowed && !DeviceUnavailable) Status = "就绪";
        }

        void OnDisable()
        {
            StopMonitoring();
            detector?.Dispose();
            detector = null;
            BeginNewVisitor();
#if GUIDE_WINDOWS_MIC
            windowsMic?.Dispose();
            windowsMic = null;
#endif
        }
        void OnApplicationFocus(bool focus)
        {
            hasFocus = focus;
            if (focus) return;
            StopMonitoring();
#if UNITY_ANDROID && !UNITY_EDITOR
            // The active Android recording device can change while suspended.
            selected = null;
            retryAfter = 0;
#endif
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
            GUILayout.Label(InputHint + " · Esc 打断");
            if (Recording || finishing) GUILayout.Label("实时识别 · " + AsrPartialText);
            if (AsrFinalText.Length != 0) GUILayout.Label("千问识别 · " + AsrFinalText);
            if (navigation?.WaitingAtDestination == true) GUILayout.Label("导游已在展点停稳，请沿路靠近导游听讲解。");
            if (!string.IsNullOrEmpty(PlayingSubtitle)) GUILayout.Label(PlayingSubtitle);
            GUILayout.EndArea();
        }
    }
}
