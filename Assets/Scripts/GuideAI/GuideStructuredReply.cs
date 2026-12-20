using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    // Emit only closed JSON objects or legacy strings. Never execute streamed actions.
    internal sealed class GuideStructuredReply
    {
        readonly Action<string, GuideExpression?, string> sentence;
        string chosenAction;
        readonly List<(string text, GuideExpression? face, string animation)> emitted = new();
        readonly bool answerOnly;
        internal GuideStructuredReply(Action<string, GuideExpression?, string> sentence, bool answerOnly = false)
        {
            this.sentence = sentence;
            this.answerOnly = answerOnly;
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

        internal static (string text, GuideExpression? face, string animation) ReadLine(JToken item)
        {
            if (item?.Type == JTokenType.String) return ((string)item, null, null);
            if (item is not JObject line || line["text"]?.Type != JTokenType.String ||
                line.Properties().Any(p => p.Name != "text" && p.Name != "face" && p.Name != "animation"))
                throw new InvalidDataException("无效的逐句回复");
            GuideExpression? face = null;
            if (line["face"]?.Type == JTokenType.String &&
                faces.TryGetValue(((string)line["face"]).Trim(), out var known)) face = known;
            string tag = line["animation"]?.Type == JTokenType.String
                ? ((string)line["animation"]).Trim().ToLowerInvariant() : null;
            return ((string)line["text"], face, Array.IndexOf(animations, tag) >= 0 ? tag : "auto");
        }
        internal static bool Spoken(string name) =>
            name == "answer" || name == "clarify" || name == "introduce";
        internal bool HasSpokenAnswer => Spoken(chosenAction);
        internal bool IsStatus => chosenAction == "get_status";

        // Read line fields without JObject's default last-property-wins behavior.
        // Only complete text sentences with the same cues can be safely joined.
        static JObject ReadSpeechObject(JsonTextReader reader)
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
                if (reader.TokenType != JsonToken.String && reader.TokenType != JsonToken.Null)
                    throw new InvalidDataException("口播字段必须是字符串");
                var value = (string)reader.Value;
                if (line.Property(key) == null)
                {
                    line[key] = value;
                    continue;
                }
                if (key != "text" || string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace((string)line[key]))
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

        // Rebuild only closed lines from the cumulative SSE buffer. On the final
        // pass require the entire envelope, including the last closing brace.
        JArray ParseSpeech(string arguments, bool final)
        {
            var items = new JArray();
            var properties = new HashSet<string>();
            using var reader = new JsonTextReader(new StringReader(arguments)) {
                DateParseHandling = DateParseHandling.None, MaxDepth = 4
            };
            bool complete = false;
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
                    if (!properties.Add(key) || key != "sentences" && (key != "opening" || answerOnly))
                        throw new InvalidDataException("结构化回复包含重复或未知字段");
                    if (!reader.Read()) break;
                    if (key == "opening")
                    {
                        if (reader.TokenType != JsonToken.StartObject) throw new InvalidDataException("首句格式无效");
                        items.AddFirst(ReadSpeechObject(reader));
                    }
                    else if (reader.TokenType == JsonToken.StartArray)
                    {
                        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
                        {
                            if (reader.TokenType == JsonToken.StartObject) items.Add(ReadSpeechObject(reader));
                            else if (reader.TokenType == JsonToken.String) items.Add((string)reader.Value);
                            else throw new InvalidDataException("后续口播项格式无效");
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
            if (final && (!complete || items.Count == 0)) throw new InvalidDataException("缺少完整口播");
            return items;
        }

        internal void Append(string name, string arguments)
        {
            // Tool names and arguments can arrive in separate SSE fragments. In
            // particular pause and resume are prefixes of the narration tools.
            // No control is interpreted or executed before the stream has ended.
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(arguments)) return;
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

        internal JObject Finish(string name, string arguments)
        {
            if (answerOnly && name != "answer" || chosenAction != null && chosenAction != name)
                throw new InvalidDataException("回复工具不符合当前会话");
            if (!Spoken(name))
            {
                var root = JObject.Parse(arguments, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                if (!GuideDialogue.ValidControl(name, root))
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
