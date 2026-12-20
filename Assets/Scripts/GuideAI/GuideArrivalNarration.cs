using System.Threading;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Bnu.GuideAI
{
    [DisallowMultipleComponent]
    public sealed class GuideArrivalNarration : MonoBehaviour
    {
        GuideSessionProtocol protocol;
        GuideStationRegistry stations;
        GuideMicrophoneInput input;
        long? arrivedTask;
        ArrivalStage? requestedStage;
        PlaybackTicket activeTicket;
        CancellationTokenSource request;
        GuideReply interruptedReply;
        int interruptedSample;
        internal string SpokenPrefix { get; private set; } = "";
        bool held, concise;
        float readySince = -1;
        internal bool Pending => protocol != null && arrivedTask == protocol.TaskId &&
            protocol.Stage != ArrivalStage.Complete;
        internal bool Held => Pending && held;
        internal bool IsConcise => concise;
        internal JObject Checkpoint => Pending && interruptedReply != null ? new JObject
        {
            ["id"] = interruptedReply.ResponseId, ["unfinishedSegment"] = interruptedReply.Transcript,
            ["playedSamples"] = interruptedSample, ["totalSamples"] = interruptedReply.Pcm.Length / 2,
            ["sampleRate"] = 24000
        } : null;

        internal void Bind(GuideSessionProtocol session, GuideStationRegistry registry, GuideMicrophoneInput microphone)
        {
            if (protocol != null) protocol.Changed -= OnGuideEvent;
            protocol = session;
            stations = registry;
            input = microphone;
            if (isActiveAndEnabled) protocol.Changed += OnGuideEvent;
        }

        void OnEnable()
        {
            if (protocol == null) return;
            protocol.Changed -= OnGuideEvent;
            protocol.Changed += OnGuideEvent;
        }

        void OnDisable()
        {
            if (protocol != null) protocol.Changed -= OnGuideEvent;
            request?.Cancel();
        }

        void OnGuideEvent(GuideEvent change)
        {
            if (arrivedTask.HasValue && (arrivedTask != change.Task || change.State == GuideState.Cancelled))
            {
                arrivedTask = null;
                requestedStage = null;
                ClearCheckpoint();
                held = concise = false;
                readySince = -1;
            }
            if (request != null && !protocol.Accept(activeTicket)) request.Cancel();
            if (change.Kind == "stage_completed")
            {
                ClearCheckpoint();
                concise = false;
            }
            if (change.Kind == "arrived" && arrivedTask != change.Task)
            {
                arrivedTask = change.Task;
                requestedStage = null;
            }
        }

        internal void HoldIfStarted()
        {
            if (Pending && requestedStage.HasValue) held = true;
        }

        internal void SaveCheckpoint(GuideReply reply, int samples)
        {
            if (!Pending || !(reply.ArrivalTicket is PlaybackTicket ticket) || !protocol.Accept(ticket)) return;
            if (!reply.SynthesisComplete)
            {
                interruptedReply = null; interruptedSample = 0;
                SpokenPrefix += string.Concat(reply.Captions.Where(c => c.EndSample > 0 && c.EndSample <= samples).Select(c => c.Text));
                held = true;
                return;
            }
            interruptedReply = reply;
            interruptedSample = Mathf.Clamp(samples, reply.StartSample, reply.Pcm.Length / 2 - 1);
            held = true;
        }

        void ClearCheckpoint()
        {
            interruptedReply = null;
            interruptedSample = 0;
            SpokenPrefix = "";
        }

        internal OperationResult Control(string action)
        {
            if (!Pending) return new OperationResult(false, "no_pending_narration");
            if (!input.DialogueAllowed || protocol.State != GuideState.Arrived)
                return new OperationResult(false, "narration_blocked");
            if (action == "pause_narration")
            {
                held = true;
                return new OperationResult(true, "narration_paused");
            }
            if (action == "simplify_narration")
            {
                concise = true;
                ClearCheckpoint();
                protocol.RestartCurrentSentence();
            }
            held = false;
            requestedStage = null;
            return new OperationResult(true, action == "simplify_narration" ? "narration_simplified" : "narration_resuming");
        }

        void Update()
        {
            if (!Pending || held || protocol.State != GuideState.Arrived || requestedStage == protocol.Stage ||
                request != null || !input.CanStartArrival)
            {
                readySince = -1;
                return;
            }
            // Allow trigger occupancy to settle when the player has just entered the viewing zone.
            if (readySince < 0) readySince = Time.unscaledTime;
            if (Time.unscaledTime - readySince < .15f) return;
            readySince = -1;

            // One request per task and stage. Only completed playback unlocks the next stage.
            var stage = protocol.Stage;
            var station = stations.Get(protocol.Destination);
            activeTicket = new PlaybackTicket(protocol.TaskId, protocol.PlaybackGeneration, (int)stage);
            requestedStage = stage;
            if (interruptedReply != null)
            {
                input.ResumeArrival(activeTicket, interruptedReply, interruptedSample);
                return;
            }
            // A cancelled incomplete stream has no reusable full clip. Its replacement
            // starts at sample zero, so do not compare it against the old sample cursor.
            protocol.RestartCurrentSentence();
            request = new CancellationTokenSource();
            string prompt = BuildPrompt(station, stage, concise);
            if (SpokenPrefix.Length > 0)
                prompt += "\n本段是中断后续讲。以下内容已经播完，不要重复，也不要重复到站开头；直接接着讲剩余内容：" + SpokenPrefix;
            RunStage(activeTicket, prompt, request);
        }

        async void RunStage(PlaybackTicket ticket, string prompt, CancellationTokenSource owner)
        {
            try { await input.NarrateArrivalAsync(ticket, prompt, owner.Token); }
            finally
            {
                if (request == owner) request = null;
                owner.Dispose();
            }
        }

        static string BuildPrompt(GuideStation station, ArrivalStage stage, bool concise)
        {
            var facts = new JObject
            {
                ["event"] = "confirmed_arrival",
                ["station"] = station.id.ToString(),
                ["stationName"] = station.VisitorName,
                ["topic"] = station.topic,
                ["stage"] = stage.ToString(),
                ["mode"] = UnityEngine.XR.XRSettings.isDeviceActive ? "XR" : "desktop",
                ["platformAudio"] = station.platform != null,
                ["manualVideo"] = station.id != StationId.MarchEighteenth && station.HasVideo
            };
            if (station.id == StationId.MayFourth && stage == ArrivalStage.History)
                facts["historicalLocation"] = "1919年五四运动发生于北京，当时城市名为北京，不是北平。";
            var pointing = station.ExhibitGesture(stage);
            if (pointing != null) facts["gesture"] = pointing == "GuideExhibit_Left" ? "导游用左手示意目标" : "导游用右手示意目标";
            string instructions;
            switch (stage)
            {
                case ArrivalStage.History:
                    instructions = concise
                        ? "应玩家要求简要重述当前历史段。只讲最重要的事实和意义，约45—70字、两三句。三一八仍应讲清两位校友姓名及校友身份。不介绍圆台或视频。"
                        : "仅讲本站历史背景、事件经过或人物贡献和意义。约125—175个汉字，正常语速口播20—40秒，讲清三个要点。鲁迅按人物讲解，可讲弃医从文、代表作品及影响。三一八历史意义必须符合人物设定中两位校友的要求。本段不介绍圆台或视频。";
                    instructions = "像和身边的游客聊天一样，自然地以「" + station.ArrivalOpening + "」开头，再顺势讲起这段历史。" +
                        "区分眼前的纪念展点与历史事件发生地点；没有明确史实依据时，不能说历史人群曾在这里、此处或这座纪念碑前集会。" + instructions;
                    break;
                case ArrivalStage.Platform:
                    instructions = station.platform != null
                        ? concise
                            ? "把圆台的用法浓缩成一句自然的提醒：上台能听现场音频，下台声音停止，就可以继续交谈。自行组织措辞。"
                            : "仅说明圆台用途。准确说出站上圆台播放现场音频、离开停止、想对话要先走下圆台。把这三个事实融进一两句随口的提醒，承接刚讲的内容，自选句式和切入点。"
                        : "仅说明现场圆台音频功能当前不可用。";
                    break;
                default:
                    instructions = concise
                        ? "一句话自然提醒游客，展板按钮可以手动播放视频，最多18字。"
                        : "用一句自然的邀请，把是否想看视频留给游客，说明用展板按钮手动播放。自行选择措辞，不猜测视频内容。";
                    break;
            }
            return "\nUnity正式确认导游已停稳且玩家已到达本站附近。你刚和这位游客一起走到这里。沿用刚才与这位游客交谈时的音色、音高范围、语速和音量，开头以与上一段相近的正常交谈音量和发声力度自然接上对话。" +
                "继续面对身旁同一个人说话，保持自然交谈的语气，避免报幕、朗诵和突然拔高声调。只说当前阶段的内容，不调用工具、不预告后续阶段、不重复已播内容。" +
                instructions + (pointing == null ? "" : " 可以顺着手势自然地说这边或旁边，不必报出左右方位，更不要把自己的左右当作游客的左右。") + " 可信现场事实：" + facts.ToString(Newtonsoft.Json.Formatting.None);
        }
    }
}
