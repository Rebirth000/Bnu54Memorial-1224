using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    // Distinguish an empty response from an invalid or forbidden command.
    internal sealed class IncompleteGuideResponseException : FormatException
    {
        internal IncompleteGuideResponseException(string message) : base(message) { }
    }

    // Emit only closed JSON objects or legacy strings. Never execute streamed actions.
    internal sealed class GuideStructuredReply
    {
        // Internal request for public facts. It never reaches ExecuteControl.
        internal const string LookupDirect = "lookup_direct";
        internal const string LookupContext = "lookup_context";
        internal static bool IsLookup(string action) => action is LookupDirect or LookupContext;
        readonly Action<string, GuideExpression?, string> sentence;
        string chosenAction;
        internal Action<GuideExpression?, string> OpeningCue;
        (GuideExpression? face, string animation)? delivery;
        readonly List<(string text, GuideExpression? face, string animation)> emitted = new();
        readonly bool answerOnly;
        readonly HashSet<string> visitorActions;
        internal string ActionName => chosenAction;
        internal string RefusedAction { get; private set; }
        internal bool HasEmitted => emitted.Count != 0;
        internal GuideStructuredReply(Action<string, GuideExpression?, string> sentence, bool answerOnly = false,
            IEnumerable<string> visitorActions = null)
        {
            this.sentence = sentence;
            this.answerOnly = answerOnly;
            if (visitorActions != null) this.visitorActions = new HashSet<string>(visitorActions, StringComparer.Ordinal);
        }

        // Read a closed, top-level action string only. SSE may split either
        // the function name or the JSON value. Never match text inside a quote.
        string ResolveAction(string name, string arguments, bool final)
        {
            if (visitorActions == null) return name;
            if (name != GuideDialogue.ResponseFunction)
                throw new InvalidDataException("不是本轮指定的导游函数");
            if (chosenAction != null) return chosenAction;
            using var reader = new JsonTextReader(new StringReader(arguments)) {
                DateParseHandling = DateParseHandling.None, MaxDepth = 4
            };
            try
            {
                if (reader.Read() && reader.TokenType != JsonToken.StartObject)
                    throw new InvalidDataException("导游参数必须是对象");
                while (reader.Read() && reader.TokenType == JsonToken.PropertyName)
                {
                    string key = (string)reader.Value;
                    if (!reader.Read()) break;
                    if (key != "action") { reader.Skip(); continue; }
                    if (reader.TokenType != JsonToken.String)
                        throw new InvalidDataException("导游动作格式无效");
                    if (!visitorActions.Contains((string)reader.Value))
                    {
                        RefusedAction = (string)reader.Value;
                        throw new InvalidDataException("回复不符合本轮允许的动作");
                    }
                    // Remember the category even when a later field is malformed:
                    // a control must never enter the speech recovery path.
                    chosenAction = (string)reader.Value;
                    return chosenAction;
                }
            }
            catch (JsonReaderException) when (!final) { /* incomplete fragment */ }
            if (final) throw new IncompleteGuideResponseException("导游回复缺少动作");
            return null;
        }

        // Only these spoken presets are exposed. No model-provided weights, rig names or actions.
        static readonly Dictionary<string, GuideExpression> faces = new(StringComparer.OrdinalIgnoreCase)
        {
            ["welcome"] = GuideExpression.Welcome, ["explain"] = GuideExpression.Explain,
            ["solemn"] = GuideExpression.Solemn, ["question"] = GuideExpression.Question,
            ["guide"] = GuideExpression.Guide, ["reason"] = GuideExpression.Reason,
            ["neutral"] = GuideExpression.Neutral
        };

        // Whitelist semantic cues only. Unknown and legacy explain default to auto, "none" is a veto.
        static readonly string[] animations = { "auto", "none", "nod", "open_palms", "right_palm_up",
            "right_then_both", "present_left", "present_right" };

        internal static JObject LineSchema() => new JObject {
            ["type"]="object", ["additionalProperties"]=false,
            ["properties"]=new JObject {
                ["face"]=new JObject { ["type"]="string", ["enum"]=new JArray(faces.Keys) },
                ["animation"]=new JObject { ["type"]="string", ["enum"]=new JArray(animations),
                    ["description"]="首个信息句优先按语义选手势，后续默认auto。none仅限明确不宜比划。左右展示须有真实方位。" },
                ["text"]=new JObject { ["type"]="string", ["description"]="一个完整句子，同一对象只能有一个text。下一句另起对象。" }
            }, ["required"]=new JArray("face", "animation", "text")
        };

        static bool CueField(string key) => key is "face" or "animation" or "duration";
        static bool Scalar(JsonToken token) => token is JsonToken.String or JsonToken.Null or
            JsonToken.Boolean or JsonToken.Integer or JsonToken.Float;

        static string LineText(JToken item)
        {
            if (item == null || item.Type == JTokenType.Null) return null;
            if (item.Type == JTokenType.String) return (string)item;
            if (item is not JObject line || line.Properties().Any(p =>
                p.Name == "text" ? p.Value.Type is not (JTokenType.String or JTokenType.Null) :
                !CueField(p.Name) || p.Value is not JValue))
                throw new InvalidDataException("无效的逐句回复");
            return (string)line["text"];
        }

        internal static (string text, GuideExpression? face, string animation) ReadLine(JToken item)
        {
            string text = LineText(item);
            if (item is not JObject line) return (text, null, null);
            GuideExpression? face = null;
            if (line["face"] is JValue { Value: string label } &&
                faces.TryGetValue(label.Trim(), out var known)) face = known;
            string tag = line["animation"] is JValue { Value: string gesture }
                ? gesture.Trim().ToLowerInvariant() : null;
            return (text, face, Array.IndexOf(animations, tag) >= 0 ? tag : "auto");
        }
        internal static bool Spoken(string name) =>
            name == "answer" || name == "clarify" || name == "introduce";
        internal static bool Notice(string name) => name is "repeat_request" or "off_topic";
        internal bool HasSpokenAnswer => Spoken(chosenAction);
        internal bool IsStatus => chosenAction == "get_status";

        // Read line fields without JObject's default last-property-wins behavior.
        // Only complete text sentences with the same cues can be safely joined.
        static JObject ReadSpeechObject(JsonTextReader reader, bool cueOnly = false)
        {
            var line = new JObject();
            HashSet<string> texts = null;
            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.EndObject) return line;
                if (reader.TokenType != JsonToken.PropertyName)
                    throw new InvalidDataException("口播字段无效");
                var key = (string)reader.Value;
                if (!reader.Read()) break;
                // Unexpected scalar cue values fall back to the normal defaults.
                // Never treat an arbitrary nested object as a cue or spoken line.
                if (!Scalar(reader.TokenType) || (key != "text" && !CueField(key)) ||
                    key == "text" && reader.TokenType is not (JsonToken.String or JsonToken.Null))
                    throw new InvalidDataException("口播字段无效");
                string value = reader.Value as string;
                if (line.Property(key) == null)
                {
                    line[key] = value == null ? JValue.CreateNull() : new JValue(value);
                    continue;
                }
                if (cueOnly || key != "text" || string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace((string)line[key]))
                    throw new InvalidDataException("重复或空的口播字段");
                var prior = ((string)line[key]).Trim();
                value = value.Trim();
                texts ??= new HashSet<string>(StringComparer.Ordinal) { prior };
                if (!texts.Add(value)) continue;
                const string stops = "。！？!?；;";
                if (stops.IndexOf(prior[prior.Length - 1]) < 0 || stops.IndexOf(value[value.Length - 1]) < 0)
                    throw new InvalidDataException("重复的口播片段无法安全合并");
                line[key] = prior + value;
            }
            throw new JsonReaderException("口播对象未闭合");
        }

        static bool ValidOpening(string text)
        {
            if (text.IndexOfAny(new[] { '|', '{', '}' }) >= 0) return false;
            if (text.Any(c => c >= '一' && c <= '鿿')) return true;
            // Short numeric answers, acronyms and names have no Han characters.
            // Reject markup, JSON, arbitrary symbols and standalone cue tags.
            if (text.Length > 64) return false;
            string value = text.TrimEnd('。', '.', '！', '!', '？', '?');
            return !faces.ContainsKey(value) && !animations.Contains(value, StringComparer.OrdinalIgnoreCase) &&
                Regex.IsMatch(value, @"\A(?:[+-]?[0-9０-９]{1,12}(?:[.．][0-9０-９]{1,8})?[%％]?|[A-Za-z]{1,24}(?:[ .'-][A-Za-z]{1,24}){0,5})\z");
        }

        // Rebuild only closed lines from the cumulative SSE buffer. On the final
        // pass require the entire envelope, including the last closing brace.
        JArray ParseSpeech(string arguments, bool final)
        {
            var items = new JArray();
            var properties = new HashSet<string>();
            using var reader = new JsonTextReader(new StringReader(arguments)) {
                DateParseHandling = DateParseHandling.None, MaxDepth = 4
            };
            bool complete = false, openingResolved = false;
            JToken first = null;
            try
            {
                if (reader.Read() && reader.TokenType != JsonToken.StartObject)
                    throw new InvalidDataException("口播参数必须是对象");
                while (reader.Read())
                {
                    if (reader.TokenType == JsonToken.EndObject)
                    {
                        complete = true;
                        if (reader.Read()) throw new InvalidDataException("口播参数末尾存在多余内容");
                        break;
                    }
                    if (reader.TokenType != JsonToken.PropertyName) throw new InvalidDataException("口播参数无效");
                    string key = (string)reader.Value;
                    if (!properties.Add(key)) throw new InvalidDataException("结构化回复包含重复字段");
                    if (key == "action" && visitorActions != null)
                    {
                        if (!reader.Read()) break;
                        if (reader.TokenType != JsonToken.String || (string)reader.Value != chosenAction)
                            throw new InvalidDataException("流式回复动作发生变化");
                        continue;
                    }
                    if (key == "station" && visitorActions != null)
                    {
                        // A station on spoken text never grants permission to navigate.
                        if (!reader.Read()) break;
                        if (!Scalar(reader.TokenType))
                            throw new InvalidDataException("展点字段格式无效");
                        continue;
                    }
                    if (key != "sentences" && (answerOnly || key != "opening" && key != "delivery"))
                        throw new InvalidDataException("结构化回复包含未知字段");
                    if (!reader.Read()) break;
                    if (key == "opening")
                    {
                        if (reader.TokenType == JsonToken.StartObject) first = ReadSpeechObject(reader);
                        else if (reader.TokenType == JsonToken.String)
                            first = new JValue(((string)reader.Value).Trim());
                        else if (reader.TokenType != JsonToken.Null) throw new InvalidDataException("首句格式无效");
                        openingResolved = true;
                    }
                    else if (key == "delivery")
                    {
                        if (Scalar(reader.TokenType)) continue;
                        if (reader.TokenType != JsonToken.StartObject) throw new InvalidDataException("首句表演格式无效");
                        var cue = ReadSpeechObject(reader, true);
                        // A stray text field here is never a source of speech.
                        cue["text"] = "";
                        var line = ReadLine(cue);
                        delivery = (line.face, line.animation);
                    }
                    else if (reader.TokenType == JsonToken.StartArray)
                    {
                        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
                        {
                            if (reader.TokenType == JsonToken.StartObject) items.Add(ReadSpeechObject(reader));
                            else if (reader.TokenType == JsonToken.String) items.Add((string)reader.Value);
                            else if (reader.TokenType != JsonToken.Null) throw new InvalidDataException("后续口播项格式无效");
                        }
                    }
                    else if (reader.TokenType == JsonToken.StartObject) items.Add(ReadSpeechObject(reader));
                    else if (reader.TokenType == JsonToken.String)
                    {
                        foreach (var item in SentenceList(new JValue((string)reader.Value))) items.Add(item);
                    }
                    else if (reader.TokenType != JsonToken.Null) throw new InvalidDataException("后续口播无效");
                }
            }
            catch (JsonReaderException) when (!final) { /* wait for a complete SSE fragment */ }
            if (final && visitorActions != null && !properties.Contains("action"))
                throw new InvalidDataException("导游回复缺少动作");
            // The provider can put sentences before opening. Do not let a later
            // opening shift the prefix that has already been sent to speech.
            if (!final && visitorActions != null && !openingResolved) return new JArray();
            for (int i = items.Count - 1; i >= 0; --i)
                if (string.IsNullOrWhiteSpace(LineText(items[i]))) items.RemoveAt(i);
            string opening = LineText(first)?.Trim();
            hasOpening = !string.IsNullOrWhiteSpace(opening);
            if (hasOpening)
            {
                if (!ValidOpening(opening)) throw new InvalidDataException("缺少有效首句");
                // Ignore a copied opening only at the field boundary. Intentional
                // repetition is represented within sentences, where order is preserved.
                if (items.Count > 0 &&
                    string.Equals(opening, LineText(items[0]).Trim(), StringComparison.Ordinal))
                    items.RemoveAt(0);
                items.AddFirst(first);
            }
            if (chosenAction == "clarify" && items.Count > 0)
                items[0] = new JObject { ["face"]="question", ["animation"]="none", ["text"]=LineText(items[0]) };
            if (final && (!complete || items.Count == 0))
            {
                if (visitorActions != null) throw new IncompleteGuideResponseException("导游回复缺少完整口播");
                throw new InvalidDataException("缺少完整口播");
            }
            return items;
        }

        int scanIndex, depth;
        bool inString, escape, valueString, hasOpening;
        char previous;

        // SSE fragments are append-only. Materialize the cumulative JSON only
        // when a value can close, never on each token of a long sentence.
        // This scanner cannot authorize a command. Finish always reparses the
        // whole response, including the final fragment and all control fields.
        internal void Consume(GuideTextLlmClient.ToolCall call)
        {
            if (chosenAction != null && !HasSpokenAnswer) return;
            var data = call.Arguments;
            bool checkpoint = false;
            for (; scanIndex < data.Length; scanIndex++)
            {
                char c = data[scanIndex];
                if (inString)
                {
                    if (escape) escape = false;
                    else if (c == '\\') escape = true;
                    else if (c == '"')
                    {
                        inString = false;
                        checkpoint |= valueString;
                        previous = c;
                    }
                    continue;
                }
                if (char.IsWhiteSpace(c)) continue;
                if (c == '"')
                {
                    inString = true;
                    valueString = depth == 1 && previous == ':' ||
                        depth == 2 && (previous == '[' || previous == ',');
                }
                else if (c == '{' || c == '[') depth++;
                else if (c == '}' || c == ']') { depth--; checkpoint = true; }
                previous = c;
            }
            if (checkpoint) Append(call.Name.ToString(), data.ToString());
        }

        internal void Append(string name, string arguments)
        {
            // Only speech can be emitted while the stream is open. Control
            // arguments must pass duplicate-key and parameter checks in Finish.
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(arguments)) return;
            name = ResolveAction(name, arguments, false);
            if (name == null) return;
            if (chosenAction != null && chosenAction != name)
                throw new InvalidDataException("流式工具名称发生变化");
            if (answerOnly && name != "answer") throw new InvalidDataException("到站讲解只接受回答");
            if (!Spoken(name)) return;
            chosenAction = name;
            Emit(ParseSpeech(arguments, false));
        }

        void Emit(JArray items)
        {
            var values = items.Select(ReadLine).ToList();
            for (int i = 0; i < values.Count; i++)
            {
                if (i < emitted.Count)
                {
                    if (values[i] != emitted[i]) throw new InvalidDataException("已放行句子被修改");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(values[i].text) || values[i].text.Length > 512 || emitted.Count >= 64)
                    throw new InvalidDataException("结构化句子长度无效");
                emitted.Add(values[i]);
                sentence(values[i].text, values[i].face, values[i].animation);
            }
            if (hasOpening && chosenAction != "clarify" && delivery.HasValue && emitted.Count > 0 && OpeningCue != null)
            {
                OpeningCue(delivery.Value.face, delivery.Value.animation);
                OpeningCue = null;
            }
        }

        // A provider may encode a one-line answer with a null/empty tail, a
        // single item or a JSON-encoded array. Never send its JSON to TTS.
        // This conversion is only available to speech, never to control tools.
        static JArray SentenceList(JToken tail)
        {
            if (tail == null || tail.Type == JTokenType.Null) return new JArray();
            if (tail.Type == JTokenType.String)
            {
                var text = ((string)tail).Trim();
                if (text.Length == 0 || text == "null") return new JArray();
                if (text.StartsWith("[") || text.StartsWith("{"))
                    tail = JToken.Parse(text, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
            }
            if (tail is JArray list) return list;
            if (tail is JObject || tail.Type == JTokenType.String) return new JArray(tail);
            throw new InvalidDataException("后续口播格式无效");
        }

        // A control can carry redundant speech. Accept only speech-shaped data,
        // including legacy plain strings, without emitting text or applying cues.
        static bool IsControlSpeechLine(JToken item) =>
            item.Type is JTokenType.String or JTokenType.Null ||
            item is JObject line && line["text"]?.Type is (JTokenType.String or JTokenType.Null) &&
            line.Properties().All(p => (p.Name is "text" or "face" or "animation") &&
                p.Value.Type is JTokenType.String or JTokenType.Null);

        static bool EmptyField(JToken value) => value == null || value.Type == JTokenType.Null ||
            value.Type == JTokenType.String && string.IsNullOrWhiteSpace((string)value);

        static bool DiscardableSpeech(JObject root)
        {
            var opening = root["opening"];
            var delivery = root["delivery"];
            var tail = root["sentences"];
            return (opening == null || opening.Type is JTokenType.String or JTokenType.Null) &&
                (EmptyField(delivery) || delivery is JObject cue && cue.Properties().All(p =>
                    (p.Name is "face" or "animation" or "text") &&
                    (p.Value.Type is JTokenType.String or JTokenType.Null))) &&
                (EmptyField(tail) || tail is JArray lines && lines.All(IsControlSpeechLine));
        }

        internal JObject Finish(string name, string arguments)
        {
            name = ResolveAction(name, arguments, true);
            if (answerOnly && name != "answer" || chosenAction != null && chosenAction != name)
                throw new InvalidDataException("回复工具不符合当前会话");
            if (!Spoken(name))
            {
                var root = JObject.Parse(arguments, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                if (visitorActions != null)
                {
                    if (root["action"]?.Type != JTokenType.String || (string)root["action"] != name)
                        throw new InvalidDataException("流式回复动作发生变化");
                    // Only a complete command envelope can change the Unity scene.
                    // Its spoken confirmation always comes from the local result.
                    bool control = name != "get_status" && !Notice(name) && !IsLookup(name);
                    if ((control && (root.Count != 5 || root.Property("station") == null ||
                        root.Property("opening") == null || root.Property("sentences") == null ||
                        root.Property("delivery") == null)) || !DiscardableSpeech(root))
                        throw new InvalidDataException("控制回复字段缺失或格式无效");
                    // Only the destination of go_to may reach the command handler.
                    // Unity owns notices, route facts and action confirmations.
                    // Never read model prose aloud or execute anything inside it.
                    root.Remove("action");
                    root.Remove("opening");
                    root.Remove("delivery");
                    root.Remove("sentences");
                    if (name != "go_to" && EmptyField(root["station"]))
                        root.Remove("station");
                }
                bool noArguments = Notice(name) || (visitorActions != null && IsLookup(name));
                if (noArguments ? root.Count != 0 : !GuideDialogue.ValidControl(name, root))
                    throw new InvalidDataException("未知工具或控制参数无效");
                chosenAction = name;
                return root;
            }

            chosenAction = name;
            var items = ParseSpeech(arguments, true);
            Emit(items);
            if (items.Count != emitted.Count) throw new InvalidDataException("口播内容已改变");
            return new JObject { ["sentences"] = items };
        }
    }
}
