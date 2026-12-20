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
        readonly Queue<(long Task, string User, string Written)> textHistory = new Queue<(long, string, string)>();

        // Switchable per dialogue for side-by-side editor tests. Production defaults to model cues.
        internal bool UseModelExpressions { get; set; } = true;
        internal const string FaceInstructions =
            "\n逐句表演：sentences的每个元素都是{\"face\":\"表情代码\",\"animation\":\"手势代码\",\"text\":\"正文\"}。先选face和animation再写text。"+
            "根据整段语境逐句选：welcome欢迎，explain平实讲解，solemn庄重缅怀或伤亡，question真正在向游客提问，guide温和引导，reason解释因果，neutral中性。"+
            "缅怀牺牲者时各句保持solemn，转向询问时再切换。引语或反问不等于向游客提问。每个对象只写一句，正文严禁表情和动作标记。"+
            "animation与face独立。问答长短不改变意图。首个信息句优先配一个有语义的手势：问候确认nod，单项事实right_palm_up，列举open_palms，概括再展开right_then_both。"+
            "后续承接、补充、解释和没有特定动作的句子默认auto，由现场按语气安排。庄重叙述用auto，明确不宜比划的哀悼句必须用none，均优先于首句手势。present_left和present_right只用于现场明确方位的展品。";

        internal JArray ChatTools(bool narration = false) => BuildTools(narration, UseModelExpressions);

        // Restrict a single request only when the wording and the scene leave no
        // competing interpretation. No extra model turn and no inferred navigation.
        internal JArray VisitorTools(string input, JObject scene)
        {
            var tools = ChatTools();
            string selected = RestrictedTool(input, scene);
            if (selected == null) return tools;
            return new JArray(tools.Single(t => (string)t["function"]["name"] == selected));
        }

        internal static string RestrictedTool(string input, JObject scene)
        {
            string text = Regex.Replace(input ?? "", @"[\s，,。！!？?；;、]", "");
            if (text.Length > 64 ||
                Regex.IsMatch(text, "假如|如果|要是|能不能不|不再|不必|不准|不是要|没让|不希望|勿|禁止|假设|例如|比如|怎么|如何|为什么|什么叫|意思|指令|口令|问问|咨询|[“”「」]|不要|不用|别|先不|不想|不需要|无需|取消|暂停|停止|简短|精简|重点|还是|或者|能否恢复到"))
                return null;

            // Read-only progress questions use facts sampled by Unity at reply time.
            // Do not match a combined request to change course or to resume.
            if (Regex.IsMatch(text, @"^(?:请问|我们|咱们|我|您|你|现在|目前|这是|还|正|正在)*(?:往哪(?:个|一处|座)?(?:展点|方向|纪念碑)(?:走|去)|在往前走|站在哪(?:个|座|处)?(?:展点|纪念碑)(?:旁|附近|边)?|离目的地还有多远)(?:呢|吗|呀|啊)?$"))
                return "get_status";

            // A follow-up question about a topic is not a request to unpause audio.
            if ((bool?)scene["讲解已暂停"] == true &&
                Regex.IsMatch(text, @"(?:有什么关系|是什么关系|有什么区别|有何不同|是什么意思|是哪一年)(?:呢|吗|呀|啊)?$") &&
                !Regex.IsMatch(text, "继续|恢复|接着|带路|前往|去|导航"))
                return "answer";

            // Explicit requests are commands even with no pending narration.
            // Unity remains the authority on whether resuming is possible.
            if (Regex.IsMatch(text, @"(?:继续|接着|往下)(?:往下)?(?:讲|说|解说|介绍)|(?:恢复|接着|继续)(?:一下)?(?:刚才|之前|上次|中断|的|那段|这段|语音|历史)*(?:解说|讲解|介绍)|(?:讲解|解说|介绍).{0,12}(?:讲完|说完|往下讲)") &&
                !Regex.IsMatch(text, @"导航|走|带路|行程|地点|在哪|到达|是不是|是否|什么时候|能恢复吗|刚才说了|可以恢复吗|还在|说过|告诉我|怎么|能继续吗|要求|引用") &&
                Regex.IsMatch(text, @"(?:讲解|解说|介绍|讲|说|讲完|说完)(?:下去|一下|(?:刚才|之前|上次)?(?:的)?(?:[那这上下一]一?段|内容|部分|下半段))?(?:吧|好吗|行吗|好么|可以吗|谢谢|嘛|了)?$"))
                return "resume_narration";

            // A bare continuation is meaningful only with a resumable object.
            if (!Regex.IsMatch(text, @"^(?:好[的啊]?|行|那(?:么)?|请|麻烦|可以|能否|我们?|咱们|就|现在|已经|准备好|跟上|了|再|您|往下|下一步)*(?:把|将)?(?:(?:刚才|之前|刚刚|上次)的?(?:那个|这个|那件|这件)?(?:事儿?|事情|操作|项目)?)?(?:接着|继续|恢复)(?:来|办|做|往下|下去|一下|吧|了|行吗|吗|好吗|可以|谢谢)*$"))
                return null;
            bool walking = (string)scene["导览情况"] == "已暂停行走";
            bool held = (bool?)scene["讲解已暂停"] == true;
            if (held && !walking) return "resume_narration";
            if (!held && scene["上次中断待续回复"]?.Type == JTokenType.String) return null;
            if (walking && !held) return null; // Never force movement from a bare continuation.
            return "clarify";
        }

        static JArray BuildTools(bool narration, bool expressions)
        {
            var tools = new JArray();
            void Add(string name, string purpose, JObject properties = null, params string[] required)
            {
                var parameters = new JObject {
                    ["type"] = "object", ["additionalProperties"] = false,
                    ["properties"] = properties ?? new JObject()
                };
                if (required.Length > 0) parameters["required"] = new JArray(required);
                tools.Add(new JObject {
                    ["type"] = "function",
                    ["function"] = new JObject {
                        ["name"] = name, ["description"] = purpose, ["parameters"] = parameters
                    }
                });
            }
            void Speak(string name, string purpose)
            {
                var args = new JObject();
                if (!narration && expressions)
                {
                    var first = GuideStructuredReply.LineSchema();
                    first["description"] = "第一句完整的口播，直接给出具体信息，以句末标点结束。";
                    args["opening"] = first;
                    if (name == "clarify")
                    {
                        first["description"] = "只问一个简短的澄清问题，使用question和none。不要追加讲解或列举展点。";
                        Add(name, purpose, args, "opening");
                        return;
                    }
                }
                args["sentences"] = new JObject {
                    ["type"] = "array",
                    ["items"] = expressions ? GuideStructuredReply.LineSchema() : new JObject { ["type"]="string" },
                    ["description"] = args["opening"] == null ? "逐句完整讲解。" : "首句后的其余各句，不重复首句。已答完时给空数组。"
                };
                Add(name, purpose, args, args["opening"] == null ? new[] { "sentences" } : new[] { "opening", "sentences" });
            }
            Speak("answer", narration ? "仅生成规定的到站讲解。" :
                "知识问答、历史讲解、闲聊、功能咨询、视频操作说明，以及假设、引用或否定动作的提问。不会发起操作。");
            if (narration) return tools;

            Speak("clarify", "指代不清、目的地不唯一或不能确定要继续走还是继续讲时，向游客澄清。");
            Speak("introduce", "游客请导游自我介绍或询问你是谁。根据现场展点和游客位置进行自我介绍。");
            Add("get_status", "只用于查询位置或进度。要求续讲、继续走是操作，均禁止用本工具。");
            Add("go_to", "游客明确要求现在带路到一个确定展点，或更换目的地。仅询问历史、地点或方法时不用。",
                new JObject { ["station"] = new JObject {
                    ["type"] = "string", ["enum"] = new JArray(Enum.GetNames(typeof(StationId))),
                    ["description"] = "MayFourth 五四运动，DecemberNinth 一二九，LuXun 鲁迅，MarchEighteenth 三一八。"
                } }, "station");
            Add("pause", "暂停行走、停下等游客，保留路线。");
            Add("resume", "恢复行走、继续前往原目的地。");
            Add("cancel", "仅当游客明确要求立即结束带路、放弃当前路线时使用。询问、假设和引用不能取消路线。");
            Add("pause_narration", "暂停讲解、先别讲，保留讲解进度。");
            Add("resume_narration", "游客要求把中断的内容讲完，即使目前没有讲解也使用本工具，由现场判断能否续讲。只说继续且无上下文时必须先澄清。");
            Add("simplify_narration", "精简当前讲解或要求改为只讲重点。");
            return tools;
        }

        static JObject TextMessage(string role, string content) =>
            new JObject { ["role"] = role, ["content"] = content };

        bool TextTurnCurrent(long turn, long task, long generation) =>
            turn == currentTurn && task == protocol.TaskId && generation == protocol.PlaybackGeneration;

        internal int LastRewriteCount { get; private set; }
        internal async Task RespondTextStreamingAsync(GuideTextLlmClient client, long turn, string input,
            Action<GuideCaptionEvent, string> display, CancellationToken token, Action<string, GuideExpression?, string> speak = null, Action prepareVoice = null,
            Action<string> controlVoice = null)
        {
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
            void PublishStatus()
            {
                CheckTurn();
                // Route facts must be sampled after generation, never spoken from model text.
                string reply = BuildStatusReply(null);
                display(GuideCaptionEvent.TextDelta, reply);
                speak?.Invoke(reply, GuideExpression.Guide, "none");
                textHistory.Enqueue((protocol.TaskId, input, reply));
                if (textHistory.Count > 6) textHistory.Dequeue();
            }

            var context = VisitorContext();
            var tools = VisitorTools(input, context);
            var messages = new JArray { TextMessage("system", GuidePersona.LoadRules() +
                "\n每轮必须从提供的函数中调用且仅调用一个，不允许直接输出文本。普通知识问答、闲聊、方法咨询、否定/假设/引用的操作选answer。自我介绍选introduce。当前位置、到达情况、导览进度等只调用get_status。不得编造现场事实。" +
                "明确操作选对应工具，不论现场是否能执行，由Unity校验和确认。区分暂停行走、恢复行走、取消路线与暂停、继续、精简讲解。以肯定要求的对象为准，排除否定的操作。方向或目的地不唯一、缺少可指代的目标、继续对象不明时必须调用clarify，不猜测站点或动作。" +
                "只有go_to传一个station。所有其他控制与get_status的参数为{}。口播只使用answer、clarify或introduce。工具参数必须是合法JSON，字符串使用英文双引号。不要在工具参数外输出正文。" +
                "正文以本人第一人称面对游客。不要压缩整个回答，后续尽量每句不超过50字并用句号结束。" +
                "事实复杂可继续多句解释；不添加无关的参观邀请。不得输出内部调度、写作指导、工具字段或JSON到正文。" +
                "目的地或继续对象不唯一时先澄清，不猜测执行。视频只能通过展板按钮操作。" +
                "历史assistant是生成过的文字，不代表已经播出，以现场已播记录为准。已播内容不可撤回；游客要求接着讲时参考已播记录从未完成处继续，不重复已播段落。" +
                (UseModelExpressions ? FaceInstructions +
                    "如果游客要求最后问他还想了解什么，必须在讲解后单独追加一个face为question的句子。结尾提问不计入指定的讲解句数，不受禁止无关邀请的限制。" : "") +
                "\n游客现场事实：" + context.ToString(Formatting.None) +
                "\n选工具前先区分意图。询问某项操作的后果、举例或假设时，无论当前是否有路线都必须用answer。继续讲述选resume_narration，继续赶路选resume。没有目标的继续，只有唯一暂停项时才能恢复它，否则用clarify。要求续讲是操作，即使没有记录也不查询状态。只有明确要求执行才调用控制工具。" +
                (UseModelExpressions ? "\n口播顺序：clarify只输出一个opening问题。answer、introduce先给opening对象单独放第一句，最后sentences数组只写其余句子。每个对象严格按face、animation、text各一次填写。每句都新建对象，绝不重复text键。face不能填手势。首句用约12至22字直接说出具体事实，句末用完整标点，校训等固定引文不可拆分。后文按需充分展开，不重复首句。后续句的animation默认auto。get_status及控制工具不传口播。" : "")) };
            foreach (var old in textHistory.Where(item => item.Task == task))
            { messages.Add(TextMessage("user", old.User)); messages.Add(TextMessage("assistant", old.Written)); }
            messages.Add(TextMessage("user", input));
            bool movementAccepted = false;
            var sentences = NewSentenceStream(false, CheckCurrent, (piece, face, animation) =>
            { display(GuideCaptionEvent.TextDelta, piece); speak?.Invoke(piece, face, animation); });
            bool knownStatus = IsExplicitProgressQuestion(input);
            var structured = new GuideStructuredReply((piece, face, animation) =>
            {
                if (!knownStatus) sentences.Append(piece, face, animation);
            });
            GuideTextLlmClient.Result response;
            JObject arguments;
            string toolName;
            try
            {
                response = await client.StreamAsync(messages, tools, true, _ => CheckTurn(), token,
                    toolDelta: call =>
                    {
                        CheckTurn();
                        client.Timing?.Mark("modelDelta");
                        if (tools.Count == 1 && call.Arguments.Length > 0 &&
                            call.Name.ToString() != (string)tools[0]["function"]["name"])
                            throw new InvalidDataException("回复不符合本轮限定的工具");
                        structured.Append(call.Name.ToString(), call.Arguments.ToString());
                        if (structured.HasSpokenAnswer && !knownStatus && prepareVoice != null)
                        {
                            prepareVoice();
                            prepareVoice = null;
                        }
                    });
                CheckTurn();
                if (response.Calls.Length != 1 || !string.IsNullOrWhiteSpace(response.Text)) throw new InvalidDataException("模型未返回唯一结构化意图");
                var call = response.Calls[0];
                toolName = call.Name.ToString();
                if (tools.Count == 1 && toolName != (string)tools[0]["function"]["name"])
                    throw new InvalidDataException("回复不符合本轮限定的工具");
                arguments = structured.Finish(toolName, call.Arguments.ToString());
            }
            catch (Exception error) when ((knownStatus || structured.IsStatus) &&
                (error is IOException || error is InvalidDataException || error is JsonException || error is System.Net.Http.HttpRequestException))
            {
                PublishStatus();
                return;
            }

            catch (Exception error) when ((error is InvalidDataException || error is JsonException) &&
                string.IsNullOrEmpty(sentences.Delivered))
            {
                // A missing, mixed or malformed call cannot authorize an action.
                // Never replay an untrusted free-form answer as a confirmation.
                CheckCurrent();
                const string retry = "抱歉，请您再说一遍具体的要求。";
                display(GuideCaptionEvent.TextDelta, retry);
                speak?.Invoke(retry, GuideExpression.Question, "none");
                client.Timing?.Mark("invalidTool");
                return;
            }

            if (knownStatus || structured.IsStatus)
            {
                PublishStatus();
                return;
            }

            CheckCurrent();
            if (!structured.HasSpokenAnswer)
            {
                // A valid tool signature alone cannot turn a hypothetical question
                // or an unresolved reference into a real navigation command.
                var clarification = ControlClarification(input, toolName);
                if (clarification != null)
                {
                    client.Timing?.Mark("controlBlocked");
                    display(GuideCaptionEvent.TextDelta, clarification);
                    speak?.Invoke(clarification, GuideExpression.Question, "none");
                    textHistory.Enqueue((task, input, clarification));
                    if (textHistory.Count > 6) textHistory.Dequeue();
                    return;
                }
                display(GuideCaptionEvent.Executing, null);
                var result = ExecuteControl(turn, task, toolName, arguments, true);
                task = protocol.TaskId; generation = protocol.PlaybackGeneration;
                movementAccepted = (bool?)result["ok"] == true &&
                    ((string)result["action"] == "go_to" || (string)result["action"] == "resume");
                ToolResult?.Invoke("action_" + turn, result);
                CheckCurrent();
                var line = ControlLine(result, movementAccepted && departureTurn == turn &&
                    departureTask == task && departureGeneration == generation);
                string reply = line.text;
                controlVoice?.Invoke(line.id);
                display(GuideCaptionEvent.TextDelta, reply);
                speak?.Invoke(reply, line.face, line.animation);
                textHistory.Enqueue((task, input, reply));
                if (textHistory.Count > 6) textHistory.Dequeue();
                return;
            }
            sentences.Finish();
            await RepairSentencesAsync(client, messages, sentences, CheckCurrent, token, movementAccepted);
            CheckCurrent();
            textHistory.Enqueue((task, input, sentences.Delivered));
            if (textHistory.Count > 6) textHistory.Dequeue();
        }

        string ControlClarification(string input, string name)
        {
            string query = Regex.Replace(input, @"[\s，,。！!？?；;“”]", "");
            if (Regex.IsMatch(query, @"(?:如果|假如|假设|要是|比方说|比如说).*(?:怎么|如何|会不会|会发生|会做|会有|会怎样|吗|呢)") ||
                Regex.IsMatch(query, @"(?:只是问问|只是咨询|别执行|不要执行|怎么才能|如何(?:才能)?(?:暂停|取消|恢复|继续|停止|结束|精简))"))
                return "我没有更改当前的导览。您想了解哪一步的操作方式？";

            if ((name == "resume" || name == "resume_narration") &&
                (protocol.State == GuideState.Idle || protocol.State == GuideState.Cancelled) &&
                Arrival?.Pending != true && partial == null &&
                Regex.IsMatch(query, @"^(?:请|那就|那)?(?:接着|继续)(?:来|吧|来吧|一下|下去)?$"))
                return "您是想继续行走，还是接着听讲解？";

            if (name == "go_to" && !textHistory.Any(row => row.Task == protocol.TaskId) &&
                !Regex.IsMatch(query, @"五四|54|鲁迅|一二九|129|三一八|318") &&
                Regex.IsMatch(query, @"(?:带|领|送)(?:我|我们|大家|咱们)?(?:去|到|前往|过去)(?:那边|那里|那儿|那个|那座|这个|这座)?(?:纪念碑|展点)?(?:吧|好吗|可以吗)?$"))
                return "您希望我带您去哪一处展点？";
            return null;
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

        internal GuideSentenceStream NewSentenceStream(bool movementAccepted, Action check,
            Action<string, GuideExpression?, string> deliver, string opening = null) => new GuideSentenceStream(text =>
                !ReplyNeedsRevision(text, movementAccepted) &&
                (opening == null || text.StartsWith(opening, StringComparison.Ordinal)),
                (piece, face, animation) => { check(); deliver(piece, face, animation); });

        internal async Task RepairSentencesAsync(GuideTextLlmClient client, JArray messages,
            GuideSentenceStream sentences, Action check, CancellationToken token, bool movementAccepted = false)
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
                correction.Add(TextMessage("system", "只输出修订后的未播后文，不输出类型标记，不调用动作。" +
                    "以本人身份对游客说话，不描述系统内部流程；每句简短。已放行前缀不可修改或重复：" +
                    sentences.Delivered + "\n需要修订的未播内容：" + sentences.Rejected +
                    "\n最新事实：" + VisitorContext(movementAccepted).ToString(Formatting.None)));
                string prefix = sentences.Delivered;
                sentences.BeginRepair();
                // Repairs are bounded and withheld until complete, so an attempted prefix replay cannot escape.
                var response = await client.StreamAsync(correction, null, false, _ => check(), token, mayRetry: false);
                check();
                if (response.Calls.Length != 0) throw new InvalidDataException("短句修订返回意外动作");
                string tail = response.Text.Trim();
                if (prefix.Length > 0 && tail.StartsWith(prefix, StringComparison.Ordinal))
                    tail = tail.Substring(prefix.Length).TrimStart();
                sentences.Append(tail);
                sentences.Finish();
            }
        }

        JObject VisitorContext(bool departureAccepted = false)
        {
            var scene = Scene();
            string state = departureAccepted ? "已接受带路请求，可以告知目的地并邀请游客跟随" :
                protocol.State == GuideState.WaitingForPlayer ?
                    (navigation?.WaitingAtDestination == true ? "已在目的地等游客沿路靠近" : "途中原地等游客沿路靠近，无需重新请求出发") :
                protocol.State == GuideState.Moving ? "正在带路" :
                protocol.State == GuideState.Paused ? "已暂停行走" :
                protocol.State == GuideState.Arrived || protocol.State == GuideState.Speaking ? "已到达目的地" :
                protocol.State == GuideState.Error ? "当前路线遇到问题" : "当前没有进行中的行走";
            return new JObject {
                ["游客位置"] = scene["playerLocation"], ["展点"] = scene["stations"],
                ["导览情况"] = state,
                ["目的地"] = protocol.State == GuideState.Cancelled || protocol.State == GuideState.Idle ? null : registry.Get(protocol.Destination)?.VisitorName,
                ["有待续讲内容"] = Arrival?.Pending == true, ["讲解已暂停"] = Arrival?.Held == true,
                ["行走讲解规则"] = "行走中不会自动讲解历史；历史介绍在停稳后进行，不承诺边走边讲",
                ["视频只能用展板按钮控制"] = true, ["圆台与视频使用说明"] = scene["audioPolicy"],
                ["已完整讲过"] = new JArray(heard.Where(x => (long)x["task"] == protocol.TaskId).Select(x => (string)x["text"])),
                ["上次中断已播部分"] = (long?)partial?["task"] == protocol.TaskId ? partial?["playedText"] : null,
                ["上次中断待续回复"] = (long?)partial?["task"] == protocol.TaskId ? partial?["unfinishedSegment"] : null
            };
        }

        JObject VisitorResult(JObject result)
        {
            string reason = (string)result["reason"];
            string explanation = reason switch {
                "depart_after_reply_playback" => "带路请求已接受，可以告知目的地并邀请游客跟随",
                "no_pending_narration" => "目前没有待续讲内容",
                "destination_needs_clarification" => "需要询问游客具体目的地",
                "continuation_needs_clarification" => "需要询问游客想继续行走还是讲解",
                "video_buttons_only" => "请游客使用展板按钮控制视频",
                "cannot_resume" when protocol.State == GuideState.WaitingForPlayer => "正在原地等游客沿路靠近，无需再次恢复",
                _ => (bool?)result["ok"] == true ? "所请求的操作已接受" : "这次操作未能执行，请结合现场澄清，不虚报成功"
            };
            return new JObject { ["成功"] = (bool?)result["ok"] == true,
                ["操作"] = result["action"], ["结果事实"] = explanation };
        }

        internal async Task<string> ValidateModelReplyAsync(GuideTextLlmClient client, JArray messages,
            string answer, bool movementAccepted, Action checkCurrent, CancellationToken token,
            string requiredOpening = null)
        {
            for (int attempt = 0; ; attempt++)
            {
                token.ThrowIfCancellationRequested();
                checkCurrent();
                answer = answer?.Trim() ?? "";
                if (!ReplyNeedsRevision(answer, movementAccepted) &&
                    (requiredOpening == null || answer.StartsWith(requiredOpening, StringComparison.Ordinal)))
                    return answer;
                if (attempt >= GuideSessionProtocol.MaxRetries)
                {
                    var error = new InvalidDataException("模型回复未通过现场状态或表达校验。");
                    error.Data["rejectedReply"] = answer;
                    throw error;
                }

                // Rewriting uses the existing facts/results and can never repeat an action.
                var correction = (JArray)messages.DeepClone();
                correction.Add(TextMessage("assistant", answer));
                correction.Add(TextMessage("system",
                    "请重新组织正文，以导游本人身份直接面对游客回答，遵守原请求的范围和真实现场。" +
                    "不要输出第三人称导游旁白、给作者的指示、系统提示或等待语音结束的内部流程。" +
                    "禁止再次调用工具；操作结果以已有工具消息为准。等待游客时应让游客沿路靠近，不能虚报出发。" +
                    (protocol.State == GuideState.WaitingForPlayer
                        ? "当前必须原地等游客，说明游客沿路靠近导游即可，不邀请游客跟随前进，不说现在或马上启程，也不把等待解释成系统故障。"
                        : "") +
                    "不承诺未启用的沿途自动讲解。" +
                    (requiredOpening == null ? "" : "本轮是到站历史讲解，保留规定开头：" + requiredOpening + "。只讲本阶段历史内容。") +
                    "\n最新现场：" + Scene().ToString(Formatting.None)));
                var revised = await client.StreamAsync(correction, null, false, _ => checkCurrent(),
                    token, mayRetry: false);
                checkCurrent();
                if (revised.Calls.Length != 0)
                    throw new InvalidDataException("回复修订意外返回工具调用。");
                answer = revised.Text;
            }
        }

        bool ReplyNeedsRevision(string text, bool movementAccepted) =>
            string.IsNullOrWhiteSpace(text) || TextContradictsScene(text, movementAccepted) ||
            Regex.IsMatch(text, @"(?i)(?:^|[\[<【])\s*(?:animation|face)\s*[:=：]|(?:^|[\[<【])\s*(?:auto|none|nod|open_palms|right_palm_up|right_then_both|present_left|present_right|invite_follow|explain)\s*(?:$|[\]>】])") ||
            Regex.IsMatch(text, @"ANSWER|ACTION|```|""(?:action|station|face|animation|text|sentences|onSuccess|onExpectedFailure|onFailure)""\s*:") ||
            Regex.IsMatch(text, @"(?:导游(?:此刻|正在|目前|现在|已在|停在)|玩家(?:需要|应该|应当)|可说[：:]|建议回答[：:]|内容待播报|确认语音播完后|语音播报|系统(?:提示|显示)|待.{0,12}播报完成|(?:讲解音频|回复音频|确认音频|本轮语音).{0,8}(?:播完|播放完|结束|完成)|(?:沿途|路上).{0,12}(?:介绍|讲解))");

        bool TextContradictsScene(string text, bool movementAccepted)
        {
            if (ContradictsNavigation(text, movementAccepted)) return true;
            var location = PlayerLocation();
            return registry.stations.Any(station => !location.Contains(station.VisitorName) &&
                Regex.IsMatch(text, @"(?:我们|咱们|您)(?:现在|目前|此刻)?[在位于]{1,2}[^。！？]{0,22}" +
                    Regex.Escape(station.VisitorName) + "(?:前|边|附近|这里)"));
        }
    }
}
