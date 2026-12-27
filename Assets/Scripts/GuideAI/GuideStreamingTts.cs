using System;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    // The socket reader decodes packets off-thread. Only the Unity thread touches
    // the reply, captions, playback state and timing record.
    internal sealed class GuideStreamingTts
    {
        readonly Queue<string> phrases = new Queue<string>();
        readonly StringBuilder pending = new StringBuilder();
        readonly GuideApiConfiguration configuration;
        readonly Func<CancellationToken, Task<WebSocket>> connect;
        readonly string id = Guid.NewGuid().ToString("N");
        static int activeRuns;
        internal static int ActiveRuns => Volatile.Read(ref activeRuns);
        bool textComplete;
        int characters;
        internal GuideReplyTiming Timing;
        readonly SemaphoreSlim textReady = new SemaphoreSlim(0, 1);
        void Signal() { if (textReady.CurrentCount == 0) textReady.Release(); }
        double pendingSince;
        internal Action<JObject, int> CaptionReceived;
        internal GuideStreamingTts(GuideApiConfiguration configuration,
            Func<CancellationToken, Task<WebSocket>> connect = null)
        { this.configuration = configuration; this.connect = connect; }

        internal void Append(string text)
        {
            if (textComplete) throw new InvalidOperationException("TTS文本已封口");
            // Only grounded natural-language output enters here, never tool JSON.
            text = Regex.Replace(text, @"[\*_`#<>]", "");
            if ((characters += text.Length) > 8000) throw new InvalidDataException("TTS文本过长");
            foreach (char c in text)
            {
                if (pending.Length == 0) { pendingSince = GuideDialogue.Clock; Signal(); }
                pending.Append(c);
                if ("。！？!?；;\n".IndexOf(c) >= 0 ||
                    pending.Length >= 18 && "，,：:".IndexOf(c) >= 0 || pending.Length >= 48) Flush();
            }
        }
        void Flush()
        {
            string text = pending.ToString().Trim();
            pending.Clear();
            if (text.Length > 0) { phrases.Enqueue(text); Signal(); }
        }
        internal void CompleteText() { Flush(); textComplete = true; Signal(); }

        internal async Task RunAsync(Action<byte[]> pcm, CancellationToken token)
        {
            Interlocked.Increment(ref activeRuns);
            try { await RunCoreAsync(pcm, token); }
            finally { Interlocked.Decrement(ref activeRuns); }
        }

        async Task RunCoreAsync(Action<byte[]> pcm, CancellationToken token)
        {
            string key = configuration.ReadSpeechApiKey();
            if (key.Length == 0) throw new InvalidOperationException("请配置语音合成 API Key");
            using var cancel = CancellationTokenSource.CreateLinkedTokenSource(token);
            cancel.CancelAfter(TimeSpan.FromSeconds(configuration.RequestTimeoutSeconds));
            async Task<WebSocket> Connect()
            {
                if (connect != null) return await connect(cancel.Token);
                var client = new ClientWebSocket();
                try
                {
#if UNITY_EDITOR
                    if (configuration.EditorProbeSpeechProxy != null) client.Options.Proxy = configuration.EditorProbeSpeechProxy;
#endif
                    client.Options.SetRequestHeader("Authorization", "Bearer " + key);
                    await client.ConnectAsync(configuration.ResolveSpeechEndpoint(), cancel.Token);
                    return client;
                }
                catch { client.Dispose(); throw; }
            }
            using var socket = await Connect();
            Timing?.Mark("socket");
            var owner = SynchronizationContext.Current;
            var timeout = TimeSpan.FromSeconds(configuration.RequestTimeoutSeconds);
            var lifetime = cancel.Token;
            async Task Send(string action, JObject payload)
            {
                var message = new JObject { ["header"] = new JObject { ["action"] = action,
                    ["task_id"] = id, ["streaming"] = "duplex" }, ["payload"] = payload };
                var bytes = Encoding.UTF8.GetBytes(message.ToString(Formatting.None));
                await socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, cancel.Token);
            }
            await Send("run-task", new JObject { ["task_group"] = "audio", ["task"] = "tts",
                ["function"] = "SpeechSynthesizer", ["model"] = configuration.SpeechModel,
                ["parameters"] = new JObject { ["text_type"] = "PlainText", ["voice"] = configuration.SpeechVoice,
                    ["format"] = "pcm", ["sample_rate"] = GuideReply.SampleRate }, ["input"] = new JObject() });
            var ready = new TaskCompletionSource<bool>();
            int finishSent = 0;
            async Task SendText()
            {
                try
                {
                    await ready.Task;
                    while (true)
                    {
                        cancel.Token.ThrowIfCancellationRequested();
                        if (pending.Length > 0 && GuideDialogue.Clock - pendingSince >= .18) Flush();
                        while (phrases.Count > 0)
                        {
                            string phrase = phrases.Dequeue();
                            Timing?.Mark("ttsText");
                            await Send("continue-task", new JObject { ["input"] = new JObject { ["text"] = phrase } });
                        }
                        if (textComplete) break;
                        // Wake immediately for an approved phrase, retain the partial-text timeout.
                        int wait = pending.Length == 0 ? Timeout.Infinite :
                            Math.Max(1, (int)Math.Ceiling(180 - (GuideDialogue.Clock - pendingSince) * 1000));
                        await textReady.WaitAsync(wait, cancel.Token);
                    }
                    Volatile.Write(ref finishSent, 1);
                    await Send("finish-task", new JObject { ["input"] = new JObject() });
                }
                catch { cancel.Cancel(); socket.Abort(); throw; }
            }
            async Task Receive()
            {
                // Post in wire order without waiting a Unity frame per packet. The
                // completion fence keeps the reply open until all callbacks have run.
                var drained = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                Exception callbackFailure = null;
                void Deliver(Action action)
                {
                    if (owner == null) { action(); return; }
                    owner.Post(_ =>
                    {
                        if (lifetime.IsCancellationRequested) return;
                        try { action(); }
                        catch (Exception error)
                        {
                            callbackFailure = error;
                            cancel.Cancel();
                            socket.Abort();
                        }
                    }, null);
                }
                using var stop = lifetime.Register(() => drained.TrySetCanceled());
                int odd = -1, total = 0, delivered = 0;
                var prefix = new GuidePcmLeadIn();
                var buffer = new byte[16384];
                using var json = new MemoryStream();
                try
                {
                    while (true)
                    {
                        var packet = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), lifetime).ConfigureAwait(false);
                        cancel.CancelAfter(timeout);
                        if (packet.MessageType == WebSocketMessageType.Close)
                            throw new InvalidDataException("TTS在完成前断流");
                        if (packet.MessageType == WebSocketMessageType.Binary)
                        {
                            if (!ready.Task.IsCompleted || json.Length != 0) throw new InvalidDataException("TTS音频顺序无效");
                            int count = packet.Count + (odd >= 0 ? 1 : 0);
                            var joined = new byte[count];
                            int offset = odd >= 0 ? 1 : 0;
                            if (offset != 0) joined[0] = (byte)odd;
                            Buffer.BlockCopy(buffer, 0, joined, offset, packet.Count);
                            odd = count % 2 != 0 ? joined[count - 1] : -1;
                            if (odd >= 0) Array.Resize(ref joined, count - 1);
                            if (joined.Length == 0) continue;
                            if (total == 0 && joined.Length >= 4 && Encoding.ASCII.GetString(joined, 0, 4) == "RIFF")
                                throw new InvalidDataException("TTS返回WAV而非裸PCM");
                            if ((total += joined.Length) > GuideReply.MaximumSamples * 2)
                                throw new InvalidDataException("TTS音频超过120秒");
                            cancel.Token.ThrowIfCancellationRequested();
                            if (total == joined.Length) Deliver(() => Timing?.Mark("rawPcm"));
                            joined = prefix.Process(joined);
                            if (joined.Length == 0) continue;
                            int trimmed = prefix.Removed;
                            delivered += joined.Length / 2;
                            Deliver(() =>
                            {
                                if (Timing != null) Timing.RemovedSamples = trimmed;
                                pcm(joined);
                            });
                            continue;
                        }
                        json.Write(buffer, 0, packet.Count);
                        if (json.Length > 65536) throw new InvalidDataException("TTS控制消息过长");
                        if (!packet.EndOfMessage) continue;
                        var message = JObject.Parse(new UTF8Encoding(false, true).GetString(json.ToArray()));
                        var header = message["header"];
                        json.SetLength(0);
                        if ((string)header?["task_id"] != id) throw new InvalidDataException("TTS任务不匹配");
                        string kind = (string)header["event"];
                        if (kind == "task-started")
                        {
                            Deliver(() => Timing?.Mark("ttsReady"));
                            if (!ready.TrySetResult(true)) throw new InvalidDataException("TTS重复开始");
                        }
                        else if (kind == "result-generated")
                        {
                            // Optional metadata may be empty or describe a different event.
                            // Keep task validation and binary PCM processing independent.
                            if (message["payload"] is JObject payload && payload["output"] is JObject output &&
                                output["type"]?.Type == JTokenType.String &&
                                (string)output["type"] is "sentence-begin" or "sentence-end")
                            {
                                int offset = delivered;
                                Deliver(() => CaptionReceived?.Invoke(output, offset));
                            }
                        }
                        else if (kind == "task-failed") throw new InvalidDataException("TTS服务拒绝任务");
                        else if (kind == "task-finished")
                        {
                            if (Volatile.Read(ref finishSent) == 0 || delivered == 0 || odd >= 0)
                                throw new InvalidDataException("TTS完成状态或PCM无效");
                            Deliver(() => drained.TrySetResult(true));
                            await drained.Task.ConfigureAwait(false);
                            return;
                        }
                    }
                }
                catch
                {
                    cancel.Cancel();
                    ready.TrySetCanceled();
                    socket.Abort();
                    if (callbackFailure != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(callbackFailure).Throw();
                    throw;
                }
            }
            try { await Task.WhenAll(SendText(), owner == null ? Receive() : Task.Run(Receive)); }
            finally { cancel.Cancel(); socket.Abort(); }
        }
    }

    // Retain 8 ms of digital silence and every nonzero sample, even in the
    // first syllable. Only the beginning of the entire stream is eligible.
    internal sealed class GuidePcmLeadIn
    {
        bool started;
        int zeros;
        internal int Removed { get; private set; }

        internal byte[] Process(byte[] packet)
        {
            if (started) return packet;
            int i = 0;
            while (i < packet.Length && packet[i] == 0 && packet[i + 1] == 0) i += 2;
            zeros += i / 2;
            if (i == packet.Length) return Array.Empty<byte>();
            started = true;
            int keep = Math.Min(zeros, GuideReply.SampleRate / 125);
            Removed = zeros - keep;
            if (i == keep * 2) return packet;
            var output = new byte[keep * 2 + packet.Length - i];
            Buffer.BlockCopy(packet, i, output, keep * 2, packet.Length - i);
            return output;
        }
    }
}
