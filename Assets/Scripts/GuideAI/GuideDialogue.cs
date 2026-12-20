using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Bnu.GuideAI
{
    // Network reception and playback updates both run on Unity's main thread.
    public sealed class GuideReply
    {
        public string Transcript { get; internal set; }
        public readonly string ResponseId;
        public byte[] Pcm { get; private set; }
        internal const int SampleRate = 24000;
        internal const int MaximumSamples = SampleRate * 120;
        internal GuideReplyTiming Timing;
        internal int ReceivedBytes { get; private set; }
        internal int SampleCount => ReceivedBytes / 2;
        internal bool SynthesisComplete { get; private set; }
        internal bool TextComplete { get; set; }
        internal bool Cancelled;
        internal bool StreamingSpeech;
        internal int StartupMilliseconds = 600, ResumeMilliseconds = 600;
        internal bool Failed;
        internal long Turn, Task;
        internal ArrivalStage? ExhibitStage;
        internal int StartSample;
        internal PlaybackTicket? ArrivalTicket;
        internal sealed class CaptionCue
        {
            internal int Index, StartSample, EndSample;
            internal string Text;
            internal GuideExpression? ModelFace;
            internal string ModelAnimation;
            internal int Line = -1;
            internal List<CaptionCue> Parts;
        }
        internal readonly List<CaptionCue> Captions = new List<CaptionCue>();
        // A TTS sentence can split a model sentence, or join multiple pieces.
        // Match the original text in order within this reply, never by global cue index.
        readonly List<(int end, CaptionCue cue)> ranges = new();
        string spokenKeys = "";
        int matchedKeys;
        static string Keys(string text) => Regex.Replace(text, @"[^\p{L}\p{N}]", "");

        internal void AppendText(string piece, GuideExpression? face, string animation = null)
        {
            Transcript += piece;
            spokenKeys += Keys(piece);
            ranges.Add((spokenKeys.Length, new CaptionCue { Line = ranges.Count, Text = piece,
                ModelFace = face, ModelAnimation = animation }));
        }

        // Keep original TTS captions intact for checkpoints. A split sentence shares one
        // line identity. For a joined caption, apportion its measured duration by text.
        void Match(CaptionCue cue)
        {
            string keys = Keys(cue.Text);
            if (keys.Length == 0) return;
            int start = spokenKeys.IndexOf(keys, matchedKeys, StringComparison.Ordinal);
            if (start < 0)
            {
                // A provider may expand digits or normalise names. Do not invent
                // a gesture for an unaligned, explicitly silent model instruction.
                if (ranges.Count > 0) cue.ModelAnimation = "none";
                return;
            }
            matchedKeys = start + keys.Length;
            int pos = start;
            foreach (var range in ranges)
            {
                if (pos >= range.end) continue;
                var line = range.cue;
                if (pos == start)
                {
                    cue.Line = line.Line;
                    cue.ModelAnimation = line.ModelAnimation;
                    cue.ModelFace = line.ModelFace;
                    if (range.end >= matchedKeys) return;
                    cue.Parts = new List<CaptionCue>();
                }
                int end = Math.Min(range.end, matchedKeys);
                cue.Parts.Add(new CaptionCue { Line = line.Line, Index = cue.Index, Text = line.Text,
                    ModelFace = line.ModelFace, ModelAnimation = line.ModelAnimation,
                    StartSample = pos - start, EndSample = end - start });
                pos = end;
                if (pos == matchedKeys) break;
            }
        }

        internal CaptionCue PerformanceAt(CaptionCue cue, int sample)
        {
            if (cue == null)
            {
                // No timestamps at all: use only the first known line. Never fill a
                // caption gap with another gesture, or guess subsequent sentence times.
                return Captions.Count == 0 && ranges.Count > 0 ? ranges[0].cue : null;
            }
            if (cue.Parts == null || cue.EndSample <= cue.StartSample) return cue;
            foreach (var part in cue.Parts)
                if (sample < part.EndSample) return part;
            return cue;
        }

        internal void RestoreRanges(GuideReply previous) => ranges.AddRange(previous.ranges);

        internal void AddCaption(JObject output, int sample)
        {
            int index = (int?)output["sentence"]?["index"] ?? -1;
            string kind = (string)output["type"];
            string text = (string)output["original_text"];
            if (index < 0) return;
            var cue = Captions.Find(item => item.Index == index);
            if (kind == "sentence-begin" && cue == null && !string.IsNullOrEmpty(text))
            {
                cue = new CaptionCue { Index = index, StartSample = sample, Text = text };
                Match(cue);
                Captions.Add(cue);
            }
            if (kind == "sentence-end" && cue != null && cue.EndSample == 0)
            {
                cue.EndSample = sample;
                if (cue.Parts != null)
                {
                    int length = cue.Parts[cue.Parts.Count - 1].EndSample;
                    int At(int key) => cue.StartSample + (int)((long)(sample - cue.StartSample) * key / length);
                    foreach (var part in cue.Parts)
                    {
                        part.StartSample = At(part.StartSample);
                        part.EndSample = At(part.EndSample);
                    }
                }
                if (!string.IsNullOrEmpty(text)) cue.Text = text;
            }
        }
        internal GuideReply(string id, string transcript, byte[] pcm)
        {
            ResponseId = id; Transcript = transcript; Pcm = pcm;
            ReceivedBytes = pcm.Length; SynthesisComplete = TextComplete = true;
        }
        internal GuideReply(string id) : this(id, "", new byte[MaximumSamples * 2])
        { ReceivedBytes = 0; SynthesisComplete = TextComplete = false; }
        internal void Append(byte[] bytes)
        {
            if (SynthesisComplete || Failed || Cancelled || bytes.Length > Pcm.Length - ReceivedBytes)
                throw new InvalidDataException("回复音频状态或长度无效");
            Buffer.BlockCopy(bytes, 0, Pcm, ReceivedBytes, bytes.Length);
            Timing?.Inspect(bytes, SampleCount);
            ReceivedBytes += bytes.Length;
        }
        internal void Complete(string transcript)
        {
            Transcript = transcript;
            var complete = new byte[ReceivedBytes];
            Buffer.BlockCopy(Pcm, 0, complete, 0, ReceivedBytes);
            Pcm = complete;
            SynthesisComplete = TextComplete = true;
        }
    }

    public sealed partial class GuideDialogue
    {
        readonly GuideStationRegistry registry;
        readonly GuideSessionProtocol protocol;
        readonly GuideTourNavigation navigation;
        readonly Queue<JObject> heard = new Queue<JObject>();
        readonly List<JObject> heardArrival = new List<JObject>();
        JObject partial;
        long currentTurn;
        long departureTurn = -1;
        long departureTask = -1;
        long departureGeneration = -1;
        internal bool AwaitingDeparture(GuideReply reply) => reply != null && !reply.ArrivalTicket.HasValue &&
            departureTurn == reply.Turn && departureTask == reply.Task &&
            protocol.PlaybackGeneration == departureGeneration && protocol.State == GuideState.Paused;
        readonly HashSet<GuideReply> offered = new HashSet<GuideReply>();
        internal static double Clock => (double)System.Diagnostics.Stopwatch.GetTimestamp() / System.Diagnostics.Stopwatch.Frequency;
        public event Action<string,JObject> ToolResult;
        internal GuideArrivalNarration Arrival { get; set; }
        public GuideDialogue(GuideStationRegistry registry, GuideSessionProtocol protocol, GuideTourNavigation navigation = null)
        { this.registry = registry; this.protocol = protocol; this.navigation = navigation; }

        internal GuideReply CreateTextReply(string id, long turn, GuideApiConfiguration settings)
        {
            if (turn != currentTurn) throw new OperationCanceledException();
            return new GuideReply(id) { Turn = turn, Task = protocol.TaskId, StreamingSpeech = true,
                StartupMilliseconds = settings.StartupBufferMilliseconds, ResumeMilliseconds = settings.ResumeBufferMilliseconds };
        }
        internal void OfferTextReply(GuideReply reply)
        {
            if (reply.Turn != currentTurn || reply.Task != protocol.TaskId || reply.SampleCount == 0)
                throw new OperationCanceledException();
            offered.Add(reply);
        }
        public long BeginTurn() { offered.Clear(); return ++currentTurn; }
        internal GuideReply RestoreArrival(PlaybackTicket ticket, GuideReply previous, int sample)
        {
            var reply = new GuideReply(previous.ResponseId, previous.Transcript, previous.Pcm)
            { Turn = BeginTurn(), Task = ticket.Task, ArrivalTicket = ticket, StartSample = sample, ExhibitStage = previous.ExhibitStage, StreamingSpeech = previous.StreamingSpeech,
                StartupMilliseconds = previous.StartupMilliseconds, ResumeMilliseconds = previous.ResumeMilliseconds };
            offered.Add(reply);
            reply.Captions.AddRange(previous.Captions);
            reply.RestoreRanges(previous);
            return reply;
        }
        public bool IsCurrent(GuideReply reply) => reply != null && !reply.Failed && !reply.Cancelled && offered.Contains(reply) && reply.Turn == currentTurn && reply.Task == protocol.TaskId
            && (!reply.ArrivalTicket.HasValue || protocol.Accept(reply.ArrivalTicket.Value));
        public void Invalidate() { ++currentTurn; foreach (var reply in offered) reply.Cancelled = true; offered.Clear(); }
        static bool PromisesMovement(string text)
        {
            foreach (string clause in Regex.Split(text ?? "", @"[，,。！？!?；;：:\n]"))
            {
                if (Regex.IsMatch(clause, @"已经出发|已出发|正在(?:前往|走向|带路)")) return true;
                // A comma can separate the second option of a question from its opening “你想…”.
                // Remove only the offered action so any separate departure claim is still checked.
                string claim = Regex.Replace(clause, @"^\s*还是(?:想|希望)?让(?:我|我们)(?:来)?(?:带|领)[你您]", "");
                // A capability or an invitation asks the visitor to choose a destination.
                if (Regex.IsMatch(clause, @"能否|要不要|想不想|是否|需要|希望|想让|想去|想前往|想先|愿意|哪[个一处里站]|[吗呢么]\s*$|我(?:也|还|都)?(?:可以|能够|能为|能带|负责|会为)|如果|随时")) continue;
                if (Regex.IsMatch(claim, @"(?:我(?:们)?(?:现在|马上|这就|来)?|这就|马上)(?:带|领)[你您]|请[你您]?(?:沿路)?(?:跟(?:紧|上|着)?我|随我)|(?:这就|马上|现在)(?:继续)?出发|(?:我们|咱们)(?:这就|现在|接着|一起)?(?:继续走|继续出发|出发|前往)")) return true;
            }
            return false;
        }
        bool ContradictsNavigation(string transcript, bool movementAccepted)
        {
            if (PromisesMovement(transcript) && (!movementAccepted || (protocol.State != GuideState.Moving && departureTurn != currentTurn))) return true;
            bool arrived = protocol.State == GuideState.Arrived || protocol.State == GuideState.Speaking || protocol.State == GuideState.Media;
            return !arrived && Regex.IsMatch(transcript, @"(?:我们|咱们|我和你)(?:已经|现在)?(?:到达|到了|到站了)|(?:^|[。！])(?:已经|已)到达");
        }
        public void RecordPartial(GuideReply reply, int samples)
        {
            if (reply == null || !offered.Contains(reply) || samples <= 0) return;
            partial = new JObject { ["id"]=reply.ResponseId, ["unfinishedSegment"]=reply.Transcript,
                ["task"]=reply.Task,
                ["playedText"]=string.Concat(reply.Captions.Where(c => c.EndSample > 0 && c.EndSample <= samples).Select(c => c.Text)),
                ["playedSamples"]=Math.Min(samples,reply.SampleCount), ["totalSamples"]=reply.SampleCount,
                ["synthesisComplete"]=reply.SynthesisComplete,
                ["sampleRate"]=24000 };
        }
        public bool ConfirmPlayed(GuideReply reply)
        {
            if (!IsCurrent(reply) || !reply.SynthesisComplete || !reply.TextComplete) return false;
            var played = new JObject { ["id"]=reply.ResponseId, ["task"]=reply.Task, ["text"]=reply.Transcript };
            if (reply.ArrivalTicket.HasValue)
            {
                if (heardArrival.Count > 0 && (long)heardArrival[0]["task"] != reply.Task) heardArrival.Clear();
                heardArrival.Add(played);
            }
            heard.Enqueue(played);
            partial=null;
            if (heard.Count > 6) heard.Dequeue();
            offered.Remove(reply);
            if (AwaitingDeparture(reply))
            {
                departureTurn = -1;
                var departure = navigation.Resume(reply.Task);
                if (!departure.Accepted) navigation.ReportFailure(departure.Reason);
            }
            return true;
        }

        JObject Scene() => new JObject {
            ["playerLocation"]=PlayerLocation(),
            ["stations"] = new JArray(registry.stations.Select(s => new JObject {
                ["id"]=s.id.ToString(), ["name"]=s.VisitorName, ["topic"]=s.topic,
                ["platformAudio"]=s.platform != null, ["video"]=s.HasVideo,
                ["videoPlaying"]=s.videoBoard != null && s.videoBoard.IsPlaying(),
                ["videoPaused"]=s.videoBoard != null && s.videoBoard.IsPaused(),
                ["viewerPresent"]=registry.playerRoot != null && s.ContainsViewer(registry.Position) })),
            ["state"]=protocol.State.ToString(), ["task"]=protocol.TaskId, ["navigation"]=NavigationState(),
            ["navigationConnected"]=navigation?.Available == true, ["videoControl"]="board_buttons",
            ["audioPolicy"]="玩家走上圆台触发讲解音频，离开圆台后停止。圆台占用时仅播放圆台音频，玩家先离开圆台再与导游对话；视频播放时也暂停对话。",
            ["actuallyPlayed"]=new JArray(heard.Where(item => (long)item["task"] == protocol.TaskId)),
            ["completedArrival"]=new JArray(heardArrival.Where(item => (long)item["task"] == protocol.TaskId)),
            ["interruptedArrival"]=Arrival?.Checkpoint,
            ["interruptedSegment"]=(long?)partial?["task"] == protocol.TaskId ? partial.DeepClone() : null
        };
        JObject NavigationState() => new JObject {
            ["state"]=protocol.State.ToString(), ["task"]=protocol.TaskId,
            ["arrivalStage"]=protocol.Stage.ToString(),
            ["waitingAtDestination"]=navigation?.WaitingAtDestination == true,
            ["narrationPending"]=Arrival?.Pending == true, ["narrationHeld"]=Arrival?.Held == true,
            ["videoContinuationPending"]=VideoContinuationPending(),
            ["destination"]=protocol.State == GuideState.Idle || protocol.State == GuideState.Cancelled ? null : protocol.Destination.ToString(),
            ["failure"]=navigation?.Failure
        };

        bool VideoContinuationPending() => registry.stations.Any(station =>
            station.videoBoard != null && station.videoBoard.IsPaused() &&
            (station.id == protocol.Destination && protocol.State != GuideState.Idle && protocol.State != GuideState.Cancelled ||
             registry.playerRoot != null && station.ContainsViewer(registry.Position)));

        string PlayerLocation()
        {
            const string campus = "北京师范大学校园内";
            if (registry.playerRoot == null) return campus;
            var view = registry.ViewPosition;
            var position = new Vector3(view.x, registry.Position.y, view.z);
            GuideStation nearest = null;
            float distance = 6f;
            foreach (var station in registry.stations)
            {
                if (station.ContainsViewer(position)) return station.VisitorName + "附近";
                foreach (var anchor in new[] { station.stop, station.viewingCenter })
                {
                    if (anchor == null || Mathf.Abs(anchor.position.y - position.y) >= 2f) continue;
                    var offset = anchor.position - position;
                    float meters = new Vector2(offset.x, offset.z).magnitude;
                    if (meters >= distance) continue;
                    nearest = station;
                    distance = meters;
                }
            }
            return nearest == null ? campus : nearest.VisitorName + "附近";
        }

        static bool MentionsStationCount(JObject introduction, string transcript)
        {
            int count = (int)introduction["stationCount"];
            string number = count == 4 ? "四|4" : count.ToString();
            return Regex.IsMatch(transcript, $@"(?:{number})\s*(?:处|个|座)");
        }

        static bool MatchesIntroductionDetails(JObject introduction, string transcript, string priorText = "")
        {
            return MentionsStationCount(introduction, priorText + transcript) &&
                transcript.Contains((string)introduction["playerLocation"]) &&
                introduction["stationNames"].Values<string>().All(name => transcript.Contains(name)) &&
                Regex.IsMatch(transcript, @"(?:想|愿意|希望).*(?:哪|哪个).*历史.*(?:还是|或者|或).*(?:参观|看看)");
        }

        JObject IntroductionFacts() => new JObject
        {
            ["ok"]=true, ["action"]="introduce", ["stationCount"]=registry.stations.Length,
            ["stationNames"]=new JArray(registry.stations.Select(station => station.VisitorName)),
            ["playerLocation"]=PlayerLocation()
        };

        public static JArray Tools => BuildTools(false, true);

        internal static bool ValidControl(string name, JObject args)
        {
            if (name == "go_to")
                return args.Count == 1 && args["station"]?.Type == JTokenType.String &&
                    Enum.GetNames(typeof(StationId)).Contains((string)args["station"]);
            return args.Count == 0 && name is ("get_status" or "pause" or "resume" or "cancel" or
                "pause_narration" or "resume_narration" or "simplify_narration");
        }

        public JObject Execute(long turn, long task, string name, string arguments)
        {
            if (turn != currentTurn || task != protocol.TaskId) return Rejected("stale_request");
            if (string.IsNullOrWhiteSpace(arguments)) return Rejected("invalid_arguments");
            try
            {
                var parsed = new GuideStructuredReply((_, _, _) => { }).Finish(name, arguments);
                if (name == "introduce") return IntroductionFacts();
                if (GuideStructuredReply.Spoken(name))
                    return new JObject { ["ok"]=true, ["action"]=name, ["scene"]=Scene() };
                return ExecuteControl(turn, task, name, parsed, false);
            }
            catch (Exception e) when (e is JsonException || e is InvalidDataException)
            { return Rejected("invalid_arguments"); }
        }

        JObject ExecuteControl(long turn, long task, string action, JObject args, bool deferDeparture)
        {
            if (turn != currentTurn || task != protocol.TaskId) return Rejected("stale_request");
            if (!ValidControl(action, args)) return Rejected("invalid_arguments");
            if (action == "get_status") return new JObject { ["ok"]=true, ["action"]="status", ["scene"]=Scene() };
            var id = args["station"];
            bool narrationPending = Arrival?.Pending == true;
            if (action.EndsWith("_narration", StringComparison.Ordinal))
            {
                var narration = Arrival?.Control(action) ?? new OperationResult(false, "no_pending_narration");
                var status = NavigationState();
                status["ok"] = narration.Accepted;
                status["action"] = action;
                status["reason"] = narration.Reason;
                return status;
            }
            if (narrationPending && (action == "resume" || action == "pause"))
                return Rejected("already_at_destination");
            if (navigation == null || (action != "cancel" && !navigation.Available)) return Rejected("navigation_unavailable");

            OperationResult result;
            switch (action)
            {
                case "go_to":
                    result = navigation.GoTo((StationId)Enum.Parse(typeof(StationId), (string)id), task);
                    if (result.Accepted && deferDeparture)
                    {
                        var acceptedTask = protocol.TaskId;
                        if (protocol.State != GuideState.Paused) result = navigation.Pause(acceptedTask);
                        if (result.Accepted)
                        {
                            departureTurn = turn;
                            departureTask = acceptedTask;
                            departureGeneration = protocol.PlaybackGeneration;
                            result = new OperationResult(true, "depart_after_reply_playback");
                        }
                    }
                    break;
                case "pause": departureTurn = -1; result = navigation.Pause(task); break;
                case "resume":
                    result = navigation.Resume(task);
                    if (result.Accepted && deferDeparture && protocol.State == GuideState.Moving)
                    {
                        result = navigation.Pause(protocol.TaskId);
                        if (result.Accepted)
                        { departureTurn = turn; departureTask = protocol.TaskId; departureGeneration = protocol.PlaybackGeneration; result = new OperationResult(true, "depart_after_reply_playback"); }
                    }
                    break;
                case "cancel":
                    navigation.Cancel(task);
                    result = protocol.State == GuideState.Cancelled
                        ? new OperationResult(true, "cancelled") : new OperationResult(false, "no_active_tour");
                    break;
                default: return Rejected("invalid_action");
            }
            var state = NavigationState();
            state["ok"] = result.Accepted;
            state["action"] = action;
            state["reason"] = result.Reason;
            return state;
        }
        static JObject Rejected(string reason) => new JObject{["ok"]=false,["reason"]=reason};

    }
}
