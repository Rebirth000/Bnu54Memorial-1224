using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    // Warm the socket per turn. Once a spoken answer is identified the service
    // handshake may overlap generation, but no unvalidated text is ever sent.
    internal sealed class GuidePreparedSpeech
    {
        readonly GuideApiConfiguration configuration;
        readonly CancellationTokenSource lifetime;
        readonly Func<CancellationToken, Task<WebSocket>> connector;
        Task<WebSocket> warming;
        double connectedAt;
        bool socketTaken, stopped;
        GuideStreamingTts speech;
        internal GuideReplyTiming Timing;
        Action<byte[]> sink;
        Task synthesis;
        internal GuidePreparedSpeech(GuideApiConfiguration configuration, CancellationToken token,
            Func<CancellationToken, Task<WebSocket>> connector = null)
        { this.configuration = configuration; lifetime = CancellationTokenSource.CreateLinkedTokenSource(token); this.connector = connector; }

        async Task<WebSocket> Connect(CancellationToken token)
        {
            if (connector != null) return await connector(token);
            var socket = new ClientWebSocket();
            try
            {
#if UNITY_EDITOR
                if (configuration.EditorProbeSpeechProxy != null) socket.Options.Proxy = configuration.EditorProbeSpeechProxy;
#endif
                socket.Options.SetRequestHeader("Authorization", "Bearer " + configuration.ReadSpeechApiKey());
                using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
                deadline.CancelAfter(TimeSpan.FromSeconds(5));
                await socket.ConnectAsync(configuration.ResolveSpeechEndpoint(), deadline.Token);
                return socket;
            }
            catch { socket.Dispose(); throw; }
        }
        internal void Prepare() { if (warming == null) warming = Warm(); }
        async Task<WebSocket> Warm()
        {
            var socket = await Connect(lifetime.Token);
            connectedAt = GuideDialogue.Clock;
            Timing?.Mark("connected");
            return socket;
        }
        async Task<WebSocket> Take(CancellationToken token)
        {
            Prepare();
            WebSocket socket = null;
            try { socket = await warming; }
            catch { token.ThrowIfCancellationRequested(); }
            token.ThrowIfCancellationRequested();
            // No undocumented indefinite pre-task idle assumption; stale or failed warmups reconnect.
            if (socket == null || socket.State != WebSocketState.Open || GuideDialogue.Clock - connectedAt > 10)
            { socket?.Dispose(); socket = await Connect(token); }
            socketTaken = true;
            return socket;
        }
        internal void StartAnswer()
        {
            lifetime.Token.ThrowIfCancellationRequested();
            if (speech != null) return;
            speech = new GuideStreamingTts(configuration, Take) { Timing = Timing };
            synthesis = speech.RunAsync(bytes =>
            {
                if (sink == null) throw new System.IO.InvalidDataException("收到未经请求的音频");
                sink(bytes);
            }, lifetime.Token);
        }
        internal void AppendApproved(string text, Action<byte[]> pcm, Action<JObject, int> caption)
        {
            sink ??= pcm;
            StartAnswer();
            speech.CaptionReceived = caption;
            if (synthesis.IsFaulted || synthesis.IsCanceled) synthesis.GetAwaiter().GetResult();
            speech.Append(text);
        }
        internal async Task CompleteAsync()
        {
            if (speech == null) throw new System.IO.InvalidDataException("没有可朗读文本");
            speech.CompleteText();
            await synthesis;
        }
        internal async Task StopAsync()
        {
            if (stopped) return;
            stopped = true;
            lifetime.Cancel();
            if (synthesis != null) { try { await synthesis; } catch { } }
            if (warming != null)
            {
                try { var socket = await warming; if (!socketTaken) socket.Dispose(); }
                catch { }
            }
            lifetime.Dispose();
        }
    }
}
