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
    internal sealed class GuideTextLlmClient
    {
        static readonly HttpClient Http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
        internal GuideReplyTiming Timing;
        internal int RequestCount { get; private set; }
        readonly Uri endpoint;
        readonly string model, key;
        readonly HttpClient transport;

        internal GuideTextLlmClient(GuideApiConfiguration configuration, HttpClient transport = null)
        {
#if UNITY_EDITOR
            transport ??= configuration.EditorProbeTextTransport;
#endif
            this.transport = transport ?? Http;
            endpoint = configuration.ResolveTextEndpoint();
            model = configuration.TextModel;
            key = configuration.ReadTextApiKey();
            if (key.Length == 0) throw new InvalidOperationException("请配置 AI 回答 API Key。");
        }

        internal async Task<Result> StreamAsync(JArray messages, JArray tools, bool requireTool,
            Action<string> delta, CancellationToken token, bool mayRetry = true, Action<ToolCall> toolDelta = null)
        {
            RequestCount++;
            var body = new JObject
            {
                ["model"] = model, ["messages"] = messages, ["enable_thinking"] = false,
                ["stream"] = true, ["max_tokens"] = 1536
            };
            if (tools != null)
            {
                body["tools"] = tools;
                body["parallel_tool_calls"] = false;
                // Ordinary turns expose all functions. Constrained continuations and
                // arrival narration each have just one permitted tool.
                if (requireTool && tools.Count == 1)
                    body["tool_choice"] = new JObject { ["type"] = "function",
                        ["function"] = new JObject { ["name"] = (string)tools[0]["function"]["name"] } };
                else body["tool_choice"] = "auto";
            }
            string payload = body.ToString(Formatting.None);
            Timing?.Mark("modelRequest");
            using var response = await OpenAsync(payload, mayRetry, token);
            token.ThrowIfCancellationRequested();
            using var abort = token.Register(response.Dispose);
            try
            {
                using var stream = await response.Content.ReadAsStreamAsync();
                using var reader = new StreamReader(stream, new UTF8Encoding(false, true));
                var result = await ReadStreamAsync(reader, delta, token, toolDelta);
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
        async Task<HttpResponseMessage> OpenAsync(string body, bool mayRetry, CancellationToken token)
        {
            for (int attempt = 0; ; attempt++)
            {
                token.ThrowIfCancellationRequested();
                bool retry = mayRetry && attempt < GuideSessionProtocol.MaxRetries;
                TimeSpan delay = TimeSpan.FromMilliseconds(250 * (attempt + 1));
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");

                HttpResponseMessage response = null;
                try
                {
                    response = await transport.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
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
        }

        internal static async Task<Result> ReadStreamAsync(TextReader reader, Action<string> delta, CancellationToken token, Action<ToolCall> toolDelta = null)
        {
            var text = new StringBuilder();
            var data = new StringBuilder();
            var calls = new SortedDictionary<int, ToolCall>();
            string finish = null;
            while (true)
            {
                token.ThrowIfCancellationRequested();
                string line = await reader.ReadLineAsync();
                token.ThrowIfCancellationRequested();
                if (line == null) throw new EndOfStreamException("文本流未正常结束。");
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

                var packet = JObject.Parse(payload);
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
                if (!(packet["choices"] is JArray choices)) throw new InvalidDataException("文本事件格式错误。");
                if (choices.Count == 0)
                {
                    continue;
                }
                var choice = choices[0];
                var part = choice["delta"];
                string piece = (string)part?["content"];
                var fragments = part?["tool_calls"] as JArray;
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
                if (fragments != null)
                {
                    foreach (var fragment in fragments) AddFragment(calls, fragment);
                    if (toolDelta != null && !string.IsNullOrWhiteSpace(text.ToString()))
                        throw new InvalidDataException("工具消息混入正文");
                    if (calls.Count == 1 && calls.ContainsKey(0)) toolDelta?.Invoke(calls[0]);
                    else if (toolDelta != null) throw new InvalidDataException("结构化回复不允许多个动作");
                }
                if (calls.Count == 0 && !string.IsNullOrEmpty(piece)) delta?.Invoke(piece);
            }
            if ((calls.Count == 0 && finish != "stop") ||
                (calls.Count > 0 && finish != "tool_calls") ||
                calls.Values.Any(call => string.IsNullOrWhiteSpace(call.Id) || call.Name.Length == 0))
                throw new InvalidDataException("文本未完整结束：" +
                    (finish == "length" || finish == "content_filter" || finish == "tool_calls" || finish == "stop"
                        ? finish : "unknown"));
            return new Result { Text = text.ToString(), Calls = calls.Values.ToArray() };
        }

        static void AddFragment(SortedDictionary<int, ToolCall> calls, JToken fragment)
        {
            var index = (int?)fragment["index"];
            if (!index.HasValue || index < 0 || index >= 8) throw new InvalidDataException("工具调用序号无效。");
            if (!calls.TryGetValue(index.Value, out var call)) calls.Add(index.Value, call = new ToolCall());
            var id = (string)fragment["id"];
            if (!string.IsNullOrEmpty(id))
            {
                if (id.Length > 256 || call.Id != null && id != call.Id)
                    throw new InvalidDataException("工具调用 ID 无效。");
                call.Id = id;
            }
            var fn = fragment["function"];
            string name = (string)fn?["name"];
            if (!string.IsNullOrEmpty(name) && call.Arguments.Length != 0)
                throw new InvalidDataException("工具参数开始后名称发生变化");
            call.Name.Append(name);
            call.Arguments.Append((string)fn?["arguments"]);
            if (call.Name.Length > 128 || call.Arguments.Length > 4096)
                throw new InvalidDataException("工具参数过长。");
        }
    }
}
