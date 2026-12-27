using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    public sealed partial class GuideDialogue
    {
        internal readonly GuideWebSearchSession WebSearch = new();

        // Keep the last unresolved clarification separate from completed Q&A. If
        // the visitor changes topic it must not resurface as a route request.
        (long Task, string Input, string Question)? pending;

        // Switchable per dialogue for side-by-side editor tests. Production defaults to model cues.
        internal bool UseModelExpressions { get; set; } = true;
        internal const string FaceInstructions =
            "\n逐句表演：sentences的每个元素都是{\"face\":\"表情代码\",\"animation\":\"手势代码\",\"text\":\"正文\"}。先选face和animation再写text。"+
            "根据整段语境逐句选：welcome欢迎，explain平实讲解，solemn庄重缅怀或伤亡，question真正在向游客提问，guide温和引导，reason解释因果，neutral中性。"+
            "缅怀牺牲者时各句保持solemn，转向询问时再切换。引语或反问不等于向游客提问。每个对象只写一句，正文严禁表情和动作标记。"+
            "animation与face独立。问答长短不改变意图。首个信息句优先配一个有语义的手势：问候确认nod，单项事实right_palm_up，列举open_palms，概括再展开right_then_both。"+
            "后续承接、补充、解释和没有特定动作的句子默认auto，由现场按语气安排。庄重叙述用auto，明确不宜比划的哀悼句必须用none，均优先于首句手势。present_left和present_right只用于现场明确方位的展品。";

        internal const string ResponseFunction = "guide_response";

        internal const string ResponseFormat =
            "\n只调用一次guide_response，不另写正文。参数按顺序必须写全五项，不能省略或增加字段：" +
            "{\"action\":\"动作名\",\"opening\":\"\",\"delivery\":{\"face\":\"neutral\",\"animation\":\"none\"},\"sentences\":[],\"station\":null}。" +
            "answer、introduce、clarify在opening写首句，在delivery设置首句表演，sentences只放后续句。若游客要求原句重复多遍，opening留空，每遍依次写入sentences。其他动作保持示例的空口播和默认表演。仅go_to填展点代码，其余station为null。";

        static readonly Dictionary<string, string> ActionDescriptions = new(StringComparer.Ordinal)
        {
            ["answer"] = "北师大校园、校史、相关历史、问候、服务说明、假设、操作咨询或应游客要求复述原话。引用的内容不执行。",
            ["clarify"] = "知道意图但缺目的地、介绍对象、指代或继续目标。只问缺少的内容。",
            ["repeat_request"] = "仅限输入残缺混乱到无法理解，请游客重新说话。游客让导游复述用answer，缺少必要信息用clarify。",
            ["off_topic"] = "语义明确，且与北师大校园、相关历史及导览无关。",
            ["introduce"] = "游客请导游自我介绍或询问你是谁。根据现场展点和游客位置进行自我介绍。",
            ["get_status"] = "游客查询导游当前行程、目的地、是否到达或等待时使用，由现场回答。游客本人位置、历史路线和操作咨询用answer。",
            ["go_to"] = "仅限本轮要求导游实际领路或改道至唯一展点。结合现场理解简称和转写缺字。咨询路线、距离或如何前往只回答，不带路。",
            ["pause"] = "暂停行走、停下等游客，保留路线。",
            ["resume"] = "恢复行走、继续前往原目的地。",
            ["cancel"] = "仅当游客明确要求立即结束带路、放弃当前路线时使用。询问、假设和引用不能取消路线。",
            ["pause_narration"] = "暂停讲解、先别讲，保留讲解进度。",
            ["resume_narration"] = "游客要求把中断的内容讲完，即使目前没有讲解也使用本工具，由现场判断能否续讲。只说继续且无上下文时必须先澄清。",
            ["simplify_narration"] = "精简当前讲解或要求改为只讲重点。",
        };

        internal JArray ChatTools(bool narration = false) => narration
            ? ResponseTool(new[] { "answer" }) : Tools;

        // Restrict values per turn, never the shape. The opening is first after
        // action so that TTS need not wait for gestures, the tail or destination.
        static JArray ResponseTool(IEnumerable<string> actions)
        {
            var names = actions.ToArray();
            var stations = new JArray();
            if (names.Contains("go_to"))
            {
                foreach (string id in Enum.GetNames(typeof(StationId))) stations.Add(id);
            }
            stations.Add(JValue.CreateNull());
            var delivery = GuideStructuredReply.LineSchema();
            ((JObject)delivery["properties"]).Remove("text");
            delivery["required"] = new JArray("face", "animation");
            var fields = new JObject {
                ["action"] = new JObject {
                    ["type"] = "string", ["enum"] = new JArray(names),
                    ["description"] = string.Concat(names.Select(n => n + "：" + DescribeAction(n, names)))
                },
                ["opening"] = new JObject { ["type"] = "string", ["description"] = "完整首句，非口播动作或同句多遍时留空。" },
                ["delivery"] = delivery,
                ["sentences"] = new JObject {
                    ["type"] = "array", ["items"] = GuideStructuredReply.LineSchema(),
                    ["description"] = "不复制opening，无后文填[]，同句多遍时逐条填写。"
                },
                ["station"] = new JObject {
                    ["type"] = new JArray("string", "null"), ["enum"] = stations,
                    ["description"] = names.Contains("go_to")
                        ? "仅go_to填MayFourth五四、DecemberNinth一二九、LuXun鲁迅、MarchEighteenth三一八之一，否则填null。"
                        : "填null。"
                }
            };
            return new JArray(new JObject {
                ["type"] = "function", ["function"] = new JObject {
                    ["name"] = ResponseFunction, ["description"] = "每轮仅回复一次，按顺序填全五个字段。",
                    ["parameters"] = new JObject {
                        ["type"] = "object", ["additionalProperties"] = false,
                        ["properties"] = fields, ["required"] = new JArray(fields.Properties().Select(p => p.Name))
                    }
                }
            });
        }

        static IEnumerable<string> ResponseActions(JArray tools) =>
            tools[0]["function"]["parameters"]["properties"]["action"]["enum"].Values<string>();

        static string DescribeAction(string name, string[] names)
        {
            if (name == GuideStructuredReply.LookupDirect)
                return "独立的公开知识问题，单看本轮就能明确查证对象和问题。";
            if (name == GuideStructuredReply.LookupContext)
                return "需结合对话、指代、比较或补充信息才能查证的知识问题。";
            if (name == "answer" && names.Any(GuideStructuredReply.IsLookup))
                return "仅用于寒暄、现场说明、假设和操作咨询。不能承诺或执行操作。";
            return ActionDescriptions[name];
        }

        static JObject TextMessage(string role, string content) =>
            new JObject { ["role"] = role, ["content"] = content };

        bool TextTurnCurrent(long turn, long task, long generation) =>
            turn == currentTurn && task == protocol.TaskId && generation == protocol.PlaybackGeneration;

        internal int LastRewriteCount { get; private set; }
        internal async Task RespondTextStreamingAsync(GuideTextLlmClient client, long turn, string input,
            Action<GuideCaptionEvent, string> display, CancellationToken token, Action<string, GuideExpression?, string> speak = null, Action prepareVoice = null,
            Action<string> controlVoice = null, Func<Task> beforeAction = null,
            Action<GuideExpression?, string> openingCue = null, Action<Action> onConfirmed = null)
        {
            onConfirmed ??= effect => effect();
            WebSearch.SetTask(protocol.TaskId);
            long task = protocol.TaskId, generation = protocol.PlaybackGeneration;
            LastRewriteCount = 0;
            void CheckTurn()
            {
                token.ThrowIfCancellationRequested();
                if (turn != currentTurn) throw new OperationCanceledException();
            }
            void CheckCurrent()
            {
                CheckTurn();
                if (!TextTurnCurrent(turn, task, generation)) throw new OperationCanceledException();
            }
            void PublishNotice(string id)
            {
                CheckCurrent();
                preserveContextTurn = turn;
                string line = GuideControlVoice.Text(id);
                controlVoice?.Invoke(id);
                display(GuideCaptionEvent.TextDelta, line);
                onConfirmed(() =>
                {
                    if (id == "OffTopic") pending = null;
                    RememberVisitor(turn, input, line, id == "OffTopic" ? "off_topic" : "repeat_request");
                });
                speak?.Invoke(line, id == "RepeatRequest" ? GuideExpression.Question : GuideExpression.Neutral, "none");
            }
            void PublishStatus()
            {
                CheckTurn();
                // Route facts must be sampled after generation, never spoken from model text.
                string reply = BuildStatusReply();
                display(GuideCaptionEvent.TextDelta, reply);
                RememberVisitor(turn, input, reply, "get_status");
                speak?.Invoke(reply, GuideExpression.Guide, "none");
                pending = null;
            }

            CheckCurrent();
            var (messages, tools) = VisitorPrompt(input);
            var allowed = ResponseActions(tools).ToArray();
            // The model decides whether to look up public facts. No partial
            // transcript or unclassified visitor turn can trigger a search.
            if (client.WebSearchEnabled)
            {
                allowed = allowed.Append(GuideStructuredReply.LookupDirect)
                    .Append(GuideStructuredReply.LookupContext).ToArray();
                var action = tools[0]["function"]["parameters"]["properties"]["action"];
                action["enum"] = new JArray(allowed);
                action["description"] = string.Concat(allowed.Select(a => a + "：" + DescribeAction(a, allowed)));
                messages[0]["content"] = (string)messages[0]["content"] + SearchRules;
            }
            GuideStructuredReply structured = null;
            GuideSentenceStream sentences;
            JObject arguments;
            string toolName;
            int attempt = 0;
            while (true)
            {
                CheckCurrent();
                sentences = NewSentenceStream(CheckCurrent, (piece, face, animation) =>
                {
                    display(GuideCaptionEvent.TextDelta, piece);
                    string action = structured.ActionName;
                    onConfirmed(() =>
                    {
                        if (preserveContextTurn != turn) pending = null;
                        RememberVisitor(turn, input, piece, action);
                    });
                    speak?.Invoke(piece, face, animation);
                });
                structured = new GuideStructuredReply((piece, face, animation) =>
                {
                    if (structured.ActionName == "clarify") preserveContextTurn = turn;
                    if (UseModelExpressions) sentences.Append(piece, face, animation);
                    else sentences.Append(piece);
                }, visitorActions: allowed)
                {
                    OpeningCue = UseModelExpressions ? openingCue : null
                };
                try
                {
                    var response = await client.StreamAsync(messages, tools, true, _ => CheckTurn(), token,
                        mayRetry: attempt == 0, toolDelta: call =>
                        {
                            CheckTurn();
                            client.Timing?.Mark("modelDelta");
                            structured.Consume(call);
                            if (structured.HasSpokenAnswer && prepareVoice != null)
                            {
                                prepareVoice();
                                prepareVoice = null;
                            }
                        });
                    CheckTurn();
                    var call = response.Calls[0];
                    arguments = structured.Finish(call.Name.ToString(), call.Arguments.ToString());
                    toolName = structured.ActionName;
                    if (!GuideStructuredReply.IsLookup(toolName)) break;
                }
                catch (Exception error) when ((error is InvalidDataException || error is JsonException ||
                    error is IncompleteGuideResponseException) && sentences.Delivered.Length == 0)
                {
                    client.Timing?.Mark("invalidTool");
                    // A known action outside this turn's permissions must never
                    // execute or be resubmitted. Use the existing local notice.
                    if (!structured.HasEmitted && structured.RefusedAction is string refused &&
                        ActionDescriptions.ContainsKey(refused))
                    {
                        PublishNotice("RepeatRequest");
                        return;
                    }
                    // Only incomplete responses or unreadable JSON can be retried. Never
                    // replay speech, relax an invalid action, or reissue a command.
                    if (attempt != 0 || structured.HasEmitted ||
                        (structured.ActionName != null && !structured.HasSpokenAnswer) ||
                        !(error is IncompleteGuideResponseException || error is JsonReaderException))
                        throw;
                    CheckCurrent();
                    client.Timing?.Mark("formatRetry");
                    // Do not replay the rejected text or widen the allowed action set.
                    // If a speech action was already identified, keep it on recovery.
                    if (structured.HasSpokenAnswer)
                    {
                        allowed = new[] { structured.ActionName };
                        tools = ResponseTool(allowed);
                    }
                    messages = (JArray)messages.DeepClone();
                    messages[0]["content"] = (string)messages[0]["content"] +
                        "\n上次格式无效。只调用一次guide_response，按顺序填全五个字段，不输出额外正文。";
                    attempt++;
                    continue;
                }

                // The lookup step is one-way, including on a cache miss, a
                // timeout or a native Qwen search. Neither the answer nor its
                // retries may issue a command or initiate another lookup.
                CheckCurrent();
                allowed = allowed.Where(a => a == "answer" || a == "clarify" || GuideStructuredReply.Notice(a)).ToArray();
                tools = ResponseTool(allowed);
                client.Timing?.Mark("lookupRequested");
                string visitor = (string)messages.Last["content"];
                string evidence = await client.LookupVisitorFactsAsync(visitor, token, WebSearch, input,
                    toolName == GuideStructuredReply.LookupDirect);
                CheckCurrent();
                messages = KnowledgePrompt(input, client.NativeSearchInput ?? visitor, evidence, client.SearchStatus);
                client.Timing?.Mark("answerRequest");
                attempt = 0;
            }

            CheckCurrent();
            if (structured.IsStatus)
            {
                if (beforeAction != null) await beforeAction();
                CheckCurrent();
                PublishStatus();
                return;
            }

            if (GuideStructuredReply.Notice(toolName))
            {
                PublishNotice(toolName == "off_topic" ? "OffTopic" : "RepeatRequest");
                return;
            }
            if (!structured.HasSpokenAnswer)
            {
                // A visitor may still add an ending to a very short request.
                // Recheck ownership after the gate, before clearing a pending
                // clarification or starting any movement or narration.
                if (beforeAction != null)
                {
                    await beforeAction();
                    CheckCurrent();
                }
                pending = null;
                display(GuideCaptionEvent.Executing, null);
                var result = ExecuteControl(turn, task, toolName, arguments, true);
                task = protocol.TaskId; generation = protocol.PlaybackGeneration;
                bool movementAccepted = (bool?)result["ok"] == true &&
                    ((string)result["action"] == "go_to" || (string)result["action"] == "resume");
                ToolResult?.Invoke("action_" + turn, result);
                CheckCurrent();
                var line = ControlLine(result, movementAccepted && departureTurn == turn &&
                    departureTask == task && departureGeneration == generation);
                string reply = line.text;
                controlVoice?.Invoke(line.id);
                display(GuideCaptionEvent.TextDelta, reply);
                RememberVisitor(turn, input, reply, toolName);
                speak?.Invoke(reply, line.face, line.animation);
                return;
            }
            sentences.Finish();
            await RepairSentencesAsync(client, messages, sentences, CheckCurrent, token);
            CheckCurrent();
            onConfirmed(() =>
            {
                if (toolName == "clarify") pending = (task, input, sentences.Delivered);
                else pending = null;
            });
        }

        (string id, string text, GuideExpression face, string animation) ControlLine(JObject result, bool departing)
        {
            string action = (string)result["action"];
            string reason = (string)result["reason"];
            bool accepted = (bool?)result["ok"] == true;
            bool waiting = protocol.State == GuideState.WaitingForPlayer ||
                (departing && navigation.WaitingForProximity);
            string id;
            if (!accepted)
                id = reason switch
                {
                    "no_pending_narration" => "NoSpeech",
                    "cannot_pause" when protocol.State == GuideState.Idle || protocol.State == GuideState.Cancelled => "NoTour",
                    "cannot_resume" when waiting => "Wait",
                    "cannot_resume" when protocol.State == GuideState.Idle || protocol.State == GuideState.Cancelled => "NoRoute",
                    "no_active_tour" => "NoTour",
                    _ => "Failed"
                };
            else if (departing && !waiting)
            {
                id = action == "go_to" ? protocol.Destination.ToString() : "Resume";
                return (id, GuideControlVoice.Text(id), GuideExpression.Guide, "invite_follow");
            }
            else id = action switch
            {
                "go_to" or "resume" when waiting => "Wait",
                "go_to" or "resume" when protocol.State == GuideState.Moving => "Resume",
                "resume" => "Resumed",
                "pause" => "Pause",
                "cancel" => "Cancel",
                "pause_narration" => "PauseSpeech",
                "resume_narration" => "ResumeSpeech",
                "simplify_narration" => "Brief",
                _ => "Failed"
            };
            bool nod = accepted && id != "Wait" && id != "Failed";
            return (id, GuideControlVoice.Text(id), nod ? GuideExpression.Guide : GuideExpression.Neutral,
                nod ? "nod" : "none");
        }

        internal GuideSentenceStream NewSentenceStream(Action check,
            Action<string, GuideExpression?, string> deliver, string opening = null) => new GuideSentenceStream(text =>
                !MalformedSpeech(text) &&
                (opening == null || text.StartsWith(opening, StringComparison.Ordinal)),
                (piece, face, animation) => { check(); deliver(piece, face, animation); });

        // Automatic narration and corrections share the same wire format but have
        // no authority to initiate or repeat a visitor command.
        internal async Task StreamAnswerAsync(GuideTextLlmClient client, JArray messages,
            Action check, CancellationToken token, Action<string, GuideExpression?, string> append,
            Action<GuideExpression?, string> openingCue = null, bool mayRetry = true)
        {
            var structured = new GuideStructuredReply((text, face, animation) =>
                append(text, UseModelExpressions ? face : null, UseModelExpressions ? animation : null),
                visitorActions: new[] { "answer" }) { OpeningCue = UseModelExpressions ? openingCue : null };
            var response = await client.StreamAsync(messages, ChatTools(true), true, _ => check(), token,
                mayRetry: mayRetry, toolDelta: call =>
                {
                    check();
                    structured.Consume(call);
                });
            check();
            var result = response.Calls[0];
            structured.Finish(result.Name.ToString(), result.Arguments.ToString());
        }

        async Task<string> RevisedTextAsync(GuideTextLlmClient client, JArray correction,
            Action check, CancellationToken token)
        {
            var text = new System.Text.StringBuilder();
            await StreamAnswerAsync(client, correction, check, token,
                (piece, _, _) => text.Append(piece), mayRetry: false);
            return text.ToString().Trim();
        }

        internal async Task RepairSentencesAsync(GuideTextLlmClient client, JArray messages,
            GuideSentenceStream sentences, Action check, CancellationToken token)
        {
            for (int attempt = 0; sentences.Blocked || sentences.Delivered.Length == 0; attempt++)
            {
                check();
                if (attempt >= GuideSessionProtocol.MaxRetries)
                {
                    var invalid = new InvalidDataException("未播出的回复未通过短句校验");
                    invalid.Data["rejectedReply"] = sentences.Rejected;
                    throw invalid;
                }
                LastRewriteCount++;
                var correction = (JArray)messages.DeepClone();
                correction.Add(TextMessage("system", ResponseFormat + "本次修订只选answer，只填写未播后文，不执行任何操作。" +
                    "以本人身份对游客说话，不描述系统内部流程；每句简短。已放行前缀不可修改或重复：" +
                    sentences.Delivered + "\n需要修订的未播内容：" + sentences.Rejected +
                    "\n最新事实：" + VisitorContext().ToString(Formatting.None)));
                string prefix = sentences.Delivered;
                sentences.BeginRepair();
                // Repairs are bounded and withheld until complete, so an attempted prefix replay cannot escape.
                string tail = await RevisedTextAsync(client, correction, check, token);
                if (prefix.Length > 0 && tail.StartsWith(prefix, StringComparison.Ordinal))
                    tail = tail.Substring(prefix.Length).TrimStart();
                sentences.Append(tail);
                sentences.Finish();
            }
        }

        JObject VisitorContext()
        {
            var scene = Scene();
            string state =
                protocol.State == GuideState.WaitingForPlayer ?
                    (navigation?.WaitingAtDestination == true ? "已在目的地等游客沿路靠近" : "途中原地等游客沿路靠近，无需重新请求出发") :
                protocol.State == GuideState.Moving ? "正在带路" :
                protocol.State == GuideState.Paused ? (protocol.HasReachedDestination ? "已到站，导览暂停" : "已暂停行走") :
                protocol.State == GuideState.Media ? "到站媒体播放中" :
                protocol.State == GuideState.Arrived || protocol.State == GuideState.Speaking ? "已到达目的地" :
                protocol.State == GuideState.Error ? "当前路线遇到问题" : "当前没有进行中的行走";
            return new JObject {
                ["游客位置"] = scene["playerLocation"], ["展点"] = scene["stations"],
                ["导览情况"] = state,
                ["到站阶段"] = protocol.HasReachedDestination ? scene["navigation"]["arrivalStage"] : null,
                ["有待续播视频"] = scene["navigation"]["videoContinuationPending"],
                ["目的地"] = protocol.State == GuideState.Cancelled || protocol.State == GuideState.Idle ? null : registry.Get(protocol.Destination)?.VisitorName,
                ["有待续讲内容"] = Arrival?.Pending == true, ["讲解已暂停"] = Arrival?.Held == true,
                ["行走讲解规则"] = "行走中不会自动讲解历史；历史介绍在停稳后进行，不承诺边走边讲",
                ["视频只能用展板按钮控制"] = true, ["圆台与视频使用说明"] = scene["audioPolicy"],
                ["已完整讲过"] = new JArray(heardArrival.Where(x => (long)x["task"] == protocol.TaskId).Select(x => (string)x["text"])),
                ["上次中断已播部分"] = (long?)partial?["task"] == protocol.TaskId ? partial?["playedText"] : null,
                ["上次中断待续回复"] = (long?)partial?["task"] == protocol.TaskId ? partial?["unfinishedSegment"] : null
            };
        }

        // Reject protocol markup accidentally copied into speech. Natural
        // language and intent are interpreted only by the model.
        static bool MalformedSpeech(string text) =>
            string.IsNullOrWhiteSpace(text) ||
            Regex.IsMatch(text, @"(?i)(?:^|[\[<【])\s*(?:animation|face)\s*[:=：]|(?:^|[\[<【])\s*(?:auto|none|nod|open_palms|right_palm_up|right_then_both|present_left|present_right|invite_follow|explain)\s*(?:$|[\]>】])") ||
            Regex.IsMatch(text, @"(?:^|\s)(?:ANSWER|ACTION)\s*[:：|]|```|""(?:action|opening|delivery|station|face|animation|text|sentences|onSuccess|onExpectedFailure|onFailure)""\s*:");
    }
}
