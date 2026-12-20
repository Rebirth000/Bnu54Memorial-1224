using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    // One duplex task per button press. Unity owns Push/Finish/Dispose, the worker owns the socket.
    internal sealed class GuideQwenAsr : IDisposable
    {
        internal const string Model = GuideApiConfiguration.CloudAsrModel;
        const int Rate = 16000;
        readonly ConcurrentQueue<float[]> audio = new ConcurrentQueue<float[]>();
        readonly SemaphoreSlim available = new SemaphoreSlim(0);
        readonly CancellationTokenSource stop = new CancellationTokenSource();
        readonly string id = Guid.NewGuid().ToString("D");
        readonly int inputRate;
        string partial = "";
        bool disposed;
        volatile bool sentAudio;
        public string Partial => Volatile.Read(ref partial);
        public Task<string> Completion { get; }

        internal GuideQwenAsr(Uri endpoint, string key, int sampleRate, string station)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("未配置百炼语音密钥");
            if (sampleRate <= 0) throw new ArgumentOutOfRangeException(nameof(sampleRate));
            inputRate = sampleRate;
            Completion = Task.Run(() => RunAsync(endpoint, key, station));
        }

        public void Push(float[] frame)
        {
            if (disposed || Completion.IsCompleted) return;
            audio.Enqueue(frame);
            available.Release();
        }

        public void Finish() => Push(null); // FIFO end marker, after the last short packet.

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            stop.Cancel();
            _ = Completion.ContinueWith(task =>
            {
                _ = task.Exception;
                while (audio.TryDequeue(out _)) { }
                available.Dispose();
                stop.Dispose();
            }, TaskScheduler.Default);
        }

        JObject StartPayload(string station)
        {
            var vocabulary = new JObject();
            foreach (var term in new[] { "北京师范大学", "北师大", "五四运动", "五四纪念碑", "五四运动纪念碑",
                "一二九", "一二九运动", "一二九纪念碑", "三一八", "三一八惨案", "三一八纪念碑",
                "鲁迅", "鲁迅纪念碑", "刘和珍", "杨德群", "李大钊", "女师大" })
                vocabulary[term] = 3;
            string context = "北京师范大学校园导览，访客询问校园历史或前往纪念碑。";
            if (!string.IsNullOrEmpty(station)) context += "当前展点是" + station + "。";
            return new JObject
            {
                ["task_group"] = "audio", ["task"] = "asr", ["function"] = "recognition", ["model"] = Model,
                ["parameters"] = new JObject
                {
                    ["format"] = "pcm", ["sample_rate"] = Rate, ["language_hints"] = new JArray("zh"),
                    ["intermediate_result_enabled"] = true, ["disfluency_removal_enabled"] = false,
                    ["vad_model"] = "near_meeting_16k", ["vocabulary"] = vocabulary
                },
                ["input"] = new JObject { ["context"] = new JArray(new JObject
                {
                    ["role"] = "user", ["content"] = new JArray(new JObject
                    { ["type"] = "input_text", ["text"] = context })
                }) }
            };
        }

        async Task<string> RunAsync(Uri endpoint, string key, string station)
        {
            using var socket = new ClientWebSocket();
            using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
            var token = lifetime.Token;
            socket.Options.SetRequestHeader("Authorization", "Bearer " + key);
            // A cancellation token alone may leave a TLS handshake pending on Mono.
            using var abort = token.Register(socket.Abort);
            lifetime.CancelAfter(TimeSpan.FromSeconds(5));
            await ConnectAsync(socket, endpoint, token);
            token.ThrowIfCancellationRequested();
            await SendControl(socket, "run-task", StartPayload(station), token);
            var buffer = new byte[8192];
            var start = await ReadEvent(socket, buffer, token);
            if ((string)start["header"]["event"] != "task-started")
                throw new InvalidDataException("ASR 启动失败");
            lifetime.CancelAfter(Timeout.Infinite);
            var sending = SendAudio(socket, token);
            var receiving = ReceiveResults(socket, buffer, token);
            try
            {
                var first = await Task.WhenAny(sending, receiving);
                await first;
                if (first == receiving && !sentAudio)
                    throw new InvalidDataException("ASR 提前结束");
                await sending;
                return await receiving;
            }
            finally
            {
                lifetime.Cancel();
                try { await Task.WhenAll(sending, receiving); }
                catch (Exception) { /* Preserve the first failure while stopping the other direction. */ }
            }
        }

        static async Task ConnectAsync(ClientWebSocket socket, Uri endpoint, CancellationToken token)
        {
            var connecting = socket.ConnectAsync(endpoint, token);
            var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var registration = token.Register(() => cancelled.TrySetResult(true));
            if (await Task.WhenAny(connecting, cancelled.Task) != connecting)
            {
                // Some platform TLS operations finish asynchronously even after socket.Abort().
                // Observe their result without retaining the turn, its queued audio or a sender.
                _ = connecting.ContinueWith(task => { _ = task.Exception; }, TaskScheduler.Default);
                throw new OperationCanceledException(token);
            }
            await connecting;
        }

        Task SendControl(WebSocket socket, string action, JObject payload, CancellationToken token)
        {
            var message = new JObject
            {
                ["header"] = new JObject { ["action"] = action, ["task_id"] = id, ["streaming"] = "duplex" },
                ["payload"] = payload
            };
            var bytes = Encoding.UTF8.GetBytes(message.ToString(Formatting.None));
            return socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, token);
        }

        async Task SendAudio(WebSocket socket, CancellationToken token)
        {
            var pcm = new Pcm16(inputRate);
            while (true)
            {
                await available.WaitAsync(token);
                if (!audio.TryDequeue(out var frame)) throw new InvalidDataException();
                if (frame == null) break;
                var bytes = pcm.Convert(frame);
                if (bytes.Count != 0) await socket.SendAsync(bytes, WebSocketMessageType.Binary, true, token);
            }
            sentAudio = true;
            await SendControl(socket, "finish-task", new JObject { ["input"] = new JObject() }, token);
        }

        // Integrate over each output sample interval, carrying fractional samples across packets.
        // At 16 kHz each input simply maps to one little-endian PCM16 sample.
        internal sealed class Pcm16
        {
            readonly int sourceRate;
            int filled;
            double sum;
            byte[] buffer = Array.Empty<byte>();
            internal Pcm16(int rate) => sourceRate = rate;

            internal ArraySegment<byte> Convert(float[] frame)
            {
                int size = (int)(((long)frame.Length * Rate + filled) / sourceRate) * 2;
                if (buffer.Length < size) buffer = new byte[size];
                int offset = 0;
                foreach (float value in frame)
                {
                    int remaining = Rate;
                    while (remaining > 0)
                    {
                        int take = Math.Min(remaining, sourceRate - filled);
                        sum += value * take;
                        filled += take;
                        remaining -= take;
                        if (filled < sourceRate) continue;
                        int sample = (int)Math.Max(-32768, Math.Min(32767, Math.Round(sum * 32768 / sourceRate)));
                        buffer[offset++] = (byte)sample;
                        buffer[offset++] = (byte)(sample >> 8);
                        sum = 0;
                        filled = 0;
                    }
                }
                return new ArraySegment<byte>(buffer, 0, offset);
            }
        }

        async Task<JObject> ReadEvent(WebSocket socket, byte[] buffer, CancellationToken token)
        {
            using var json = new MemoryStream();
            while (true)
            {
                var packet = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), token);
                if (packet.MessageType != WebSocketMessageType.Text || json.Length + packet.Count > 262144)
                    throw new InvalidDataException("ASR 服务响应异常");
                json.Write(buffer, 0, packet.Count);
                if (packet.EndOfMessage) break;
            }
            var message = JObject.Parse(Encoding.UTF8.GetString(json.ToArray()));
            var header = message["header"];
            if ((string)header?["task_id"] != id) throw new InvalidDataException("ASR 任务不匹配");
            if ((string)header["event"] == "task-failed")
                throw new InvalidDataException("ASR 服务错误 " + (string)header["error_code"]);
            return message;
        }

        async Task<string> ReceiveResults(WebSocket socket, byte[] buffer, CancellationToken token)
        {
            var transcript = new Transcript();
            while (true)
            {
                var message = await ReadEvent(socket, buffer, token);
                switch ((string)message["header"]["event"])
                {
                    case "task-finished": return transcript.Final;
                    case "result-generated":
                        var sentence = message["payload"]?["output"]?["sentence"];
                        if (sentence != null) Volatile.Write(ref partial, transcript.Apply(sentence));
                        break;
                }
            }
        }

        internal sealed class Transcript
        {
            readonly SortedDictionary<int, string> sentences = new SortedDictionary<int, string>();
            readonly HashSet<int> final = new HashSet<int>();
            internal string Final => final.Count == sentences.Count ? string.Concat(sentences.Values).Trim() : "";

            internal string Apply(JToken sentence)
            {
                if ((bool?)sentence["heartbeat"] != true)
                {
                    int index = (int)sentence["sentence_id"];
                    if (!final.Contains(index))
                    {
                        sentences[index] = ((string)sentence["text"] ?? "").Trim();
                        if ((bool?)sentence["sentence_end"] == true) final.Add(index);
                    }
                }
                return string.Concat(sentences.Values);
            }
        }
    }
}
