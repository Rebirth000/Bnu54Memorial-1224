using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    internal sealed partial class GuideTextLlmClient
    {
        static readonly HttpClient Http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });

        internal GuideReplyTiming Timing;
        internal int RequestCount { get; private set; }
        readonly Uri endpoint;
        readonly bool deepSeekOfficial;
        readonly string model, key;
        readonly HttpClient transport;

        internal GuideTextLlmClient(GuideApiConfiguration configuration, HttpClient transport = null)
        {
#if UNITY_EDITOR
            transport ??= configuration.EditorProbeTextTransport;
#endif
            this.transport = transport ?? Http;
            deepSeekOfficial = configuration.TextProvider == GuideTextProvider.DeepSeekOfficial;
            endpoint = configuration.ResolveTextEndpoint();
            model = configuration.TextModel;
            webSearch = configuration.EnableWebSearch && (deepSeekOfficial
                ? model == "deepseek-flash"
                : model.StartsWith("qwen", StringComparison.OrdinalIgnoreCase));
            key = configuration.ReadTextApiKey();
            if (key.Length == 0) throw new InvalidOperationException("请配置 AI 回答 API Key。");
        }

        internal async Task<Result> StreamAsync(JArray messages, JArray tools, bool requireTool,
            Action<string> delta, CancellationToken token, bool mayRetry = true, Action<ToolCall> toolDelta = null)
        {
            // Both visitor replies and arrival narration pin one named function.
            if (requireTool && tools?.Count != 1)
                throw new InvalidOperationException("必须为本轮指定唯一函数");
            RequestCount++;
            var body = new JObject
            {
                ["model"] = model, ["messages"] = messages,
                ["stream"] = true, ["max_tokens"] = 1536
            };
            if (deepSeekOfficial)
                body["thinking"] = new JObject { ["type"] = "disabled" };
            else
                body["enable_thinking"] = false;
            if (tools != null)
            {
                body["tools"] = tools;
                body["parallel_tool_calls"] = false;
                if (requireTool)
                    body["tool_choice"] = new JObject { ["type"] = "function",
                        ["function"] = new JObject { ["name"] = (string)tools[0]["function"]["name"] } };
            }
            bool nativeSearch = qwenSearchPending;
            qwenSearchPending = false;
            if (nativeSearch) AddQwenSearch(body);
            string payload = body.ToString(Formatting.None);
            Timing?.Mark("modelRequest");
            Timing?.Mark("replyRequest");
            using var response = await OpenAsync(payload, mayRetry, token);
            token.ThrowIfCancellationRequested();
            using var abort = token.Register(response.Dispose);
            try
            {
                using var stream = await response.Content.ReadAsStreamAsync();
                using var reader = new StreamReader(stream, new UTF8Encoding(false, true));
                var result = await ReadStreamAsync(reader, delta, token, toolDelta);
                RecordUsage(result.Usage, nativeSearch);
                if (requireTool && result.Calls.Length == 0) throw new IncompleteGuideResponseException("文本模型没有返回指定的函数调用");
                if (requireTool && (result.Calls.Length != 1 || !string.IsNullOrWhiteSpace(result.Text)))
                    throw new InvalidDataException("需要唯一工具调用，禁止混入正文");
                return result;
            }
            catch (Exception error) when (token.IsCancellationRequested &&
                (error is IOException || error is ObjectDisposedException || error is HttpRequestException))
            {
                throw new OperationCanceledException(token);
            }
        }

        // Retries cover only opening the first HTTP response, never a read or a tool round.
        async Task<HttpResponseMessage> OpenAsync(string body, bool mayRetry, CancellationToken token, bool streaming = true)
        {
            for (int attempt = 0; ; attempt++)
            {
                token.ThrowIfCancellationRequested();
                bool retry = mayRetry && attempt < GuideSessionProtocol.MaxRetries;
                TimeSpan delay = TimeSpan.FromMilliseconds(250 * (attempt + 1));
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(streaming ? "text/event-stream" : "application/json"));
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");

                HttpResponseMessage response = null;
                try
                {
                    response = await transport.SendAsync(request, streaming ? HttpCompletionOption.ResponseHeadersRead :
                        HttpCompletionOption.ResponseContentRead, token);
                }
                catch (HttpRequestException) when (retry && !token.IsCancellationRequested)
                {
                    // Retry after the bounded delay below.
                }

                if (response != null)
                {
                    if (response.IsSuccessStatusCode) return response;
                    using (response)
                    {
                        int status = (int)response.StatusCode;

                        if (!retry || !(status == 429 || status == 502 || status == 503 || status == 504))
                            response.EnsureSuccessStatusCode();
                        var retryAfter = response.Headers.RetryAfter;
                        var requestedDelay = retryAfter?.Delta ?? retryAfter?.Date - DateTimeOffset.UtcNow;
                        if (requestedDelay.HasValue && requestedDelay.Value > delay) delay = requestedDelay.Value;
                    }
                }
                await Task.Delay(delay, token);
            }
        }

        internal sealed class ToolCall
        {
            internal string Id;
            internal readonly StringBuilder Name = new StringBuilder();
            internal readonly StringBuilder Arguments = new StringBuilder();

            internal JObject ToMessage() => new JObject
            {
                ["id"] = Id, ["type"] = "function",
                ["function"] = new JObject { ["name"] = Name.ToString(), ["arguments"] = Arguments.ToString() }
            };
        }

        internal sealed class Result
        {
            internal string Text;
            internal ToolCall[] Calls;
            internal JObject Usage;
        }

        internal static async Task<Result> ReadStreamAsync(TextReader reader, Action<string> delta, CancellationToken token, Action<ToolCall> toolDelta = null)
        {
            var text = new StringBuilder();
            var data = new StringBuilder();
            var calls = new SortedDictionary<int, ToolCall>();
            JObject usage = null;
            string finish = null;
            while (true)
            {
                token.ThrowIfCancellationRequested();
                string line = await reader.ReadLineAsync();
                token.ThrowIfCancellationRequested();
                if (line == null)
                {
                    // A final [DONE] may have no trailing blank line. EOF by
                    // itself is never a finish signal, even after tool_calls.
                    if (data.ToString().Trim() == "[DONE]") break;
                    throw new EndOfStreamException("文本流未正常结束。");
                }
                if (line.StartsWith("data:", StringComparison.Ordinal))
                {
                    int start = line.Length > 5 && line[5] == ' ' ? 6 : 5;
                    if (data.Length > 0) data.Append('\n');
                    data.Append(line, start, line.Length - start);
                    if (data.Length > 65536) throw new InvalidDataException("文本事件过长。");
                    continue;
                }
                if (line.Length != 0 || data.Length == 0) continue;
                string payload = data.ToString();
                data.Clear();
                if (payload.Trim() == "[DONE]") break;

                // An event must have one unambiguous header. Repeated headers
                // on separate events are checked against the active call below.
                var packet = JObject.Parse(payload, new JsonLoadSettings {
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                });
                var serviceError = packet["error"];
                if (serviceError != null && serviceError.Type != JTokenType.Null)
                {
                    string code = serviceError is JObject details ? (string)details["code"] : null;
                    // Keep diagnostics free of provider messages, which may echo request content.
                    code = !string.IsNullOrEmpty(code) && code.Length <= 100 &&
                        code.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.')
                        ? code : "unknown";
                    throw new InvalidDataException("文本模型返回错误（" + code + "）。");
                }
                if (packet["usage"] is JObject tally) usage = tally;
                if (packet["delta"] != null || packet["content"] != null || packet["tool_calls"] != null ||
                    packet["finish_reason"] != null)
                    throw new InvalidDataException("文本事件的回复内容必须位于候选项内。");
                if (packet["choices"] is not JArray choices)
                {
                    // Providers may send usage alone, without an empty choices array.
                    if (packet["usage"] != null && (packet["choices"] == null || packet["choices"].Type == JTokenType.Null))
                        continue;
                    throw new InvalidDataException("文本事件格式错误。");
                }
                if (choices.Count == 0) continue;
                if (choices.Count != 1) throw new InvalidDataException("结构化回复不允许多个候选。");
                if (choices[0] is not JObject choice)
                    throw new InvalidDataException("文本事件格式错误。");
                var candidate = choice["index"];
                if (candidate != null && (candidate.Type != JTokenType.Integer || candidate.ToString() != "0"))
                    throw new InvalidDataException("文本候选序号无效。");
                var part = choice["delta"] as JObject;
                if (part == null && choice["delta"] != null && choice["delta"].Type != JTokenType.Null)
                    throw new InvalidDataException("文本增量格式错误。");
                string piece = (string)part?["content"];
                var tools = part?["tool_calls"];
                if (tools != null && tools.Type != JTokenType.Null && tools is not JArray)
                    throw new InvalidDataException("工具调用列表无效。");
                var fragments = tools as JArray;
                string end = (string)choice["finish_reason"];
                if (finish != null)
                {
                    if (!string.IsNullOrEmpty(piece) || fragments?.Count > 0 || (end != null && end != finish))
                        throw new InvalidDataException("完成后收到冲突的回复事件。");
                    continue;
                }
                finish = end;
                if (!string.IsNullOrEmpty(piece))
                {
                    text.Append(piece);
                    if (text.Length > 8192) throw new InvalidDataException("回复过长。");
                }
                if (fragments?.Count > 0)
                {
                    foreach (var fragment in fragments) AddFragment(calls, fragment);
                    if (calls.Count != 1 || !calls.ContainsKey(0))
                        throw new InvalidDataException("结构化回复不允许多个动作");
                }
                if (calls.Count > 0 && text.Length > 0 && !string.IsNullOrWhiteSpace(text.ToString()))
                    throw new InvalidDataException("工具消息混入正文");
                if (fragments?.Count > 0) toolDelta?.Invoke(calls[0]);
                if (calls.Count == 0 && !string.IsNullOrEmpty(piece)) delta?.Invoke(piece);
            }
            if ((calls.Count == 0 && finish != "stop") ||
                (calls.Count > 0 && finish != "tool_calls") ||
                calls.Values.Any(call => string.IsNullOrWhiteSpace(call.Id) || call.Name.Length == 0))
                throw new InvalidDataException("文本未完整结束：" +
                    (finish == "length" || finish == "content_filter" || finish == "tool_calls" || finish == "stop"
                        ? finish : "unknown"));
            return new Result { Text = text.ToString(), Calls = calls.Values.ToArray(), Usage = usage };
        }

        static void AddFragment(SortedDictionary<int, ToolCall> calls, JToken fragment)
        {
            if (fragment is not JObject || fragment["index"]?.Type != JTokenType.Integer ||
                !int.TryParse(fragment["index"].ToString(), out int index) || index < 0 || index >= 8)
                throw new InvalidDataException("工具调用序号无效。");
            if (!calls.TryGetValue(index, out var call)) calls.Add(index, call = new ToolCall());
            if (fragment["id"] != null && fragment["id"].Type is not (JTokenType.String or JTokenType.Null))
                throw new InvalidDataException("工具调用 ID 无效。");
            var id = (string)fragment["id"];
            bool sameId = !string.IsNullOrWhiteSpace(id) && id == call.Id;
            if (!string.IsNullOrEmpty(id))
            {
                if (id.Length > 256 || call.Id != null && id != call.Id)
                    throw new InvalidDataException("工具调用 ID 无效。");
                call.Id = id;
            }
            var fn = fragment["function"];
            string name = (string)fn?["name"];
            if (!string.IsNullOrEmpty(name))
            {
                // A few providers repeat the full header on every argument
                // fragment. Keep split names append-only until fully received.
                bool complete = call.Name.ToString() == GuideDialogue.ResponseFunction;
                if (complete || call.Arguments.Length != 0)
                {
                    if (!sameId || !complete || name != GuideDialogue.ResponseFunction)
                        throw new InvalidDataException("工具调用名称或标识发生变化");
                }
                else call.Name.Append(name);
            }
            call.Arguments.Append((string)fn?["arguments"]);
            if (call.Name.Length > 128 || call.Arguments.Length > 4096)
                throw new InvalidDataException("工具参数过长。");
        }
    }
}
