using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Bnu.GuideAI
{
    public enum GuideTextProvider { Qwen }
    public enum GuideSpeechProvider { CosyVoice }
    public enum GuideSpeechFormat { Pcm16Mono }

    [DisallowMultipleComponent]
    public sealed class GuideApiConfiguration : MonoBehaviour
    {
        [SerializeField] string region = "cn-beijing";
        [SerializeField] string workspaceId = "";

        [SerializeField] string asrApiKey = "";
        [SerializeField] string textApiKey = "";
        [SerializeField] GuideTextProvider textProvider = GuideTextProvider.Qwen;
        [SerializeField] string textModel = "qwen3.7-flash";
        [SerializeField] string textEndpoint = "";
        [SerializeField] string speechApiKey = "";
        [SerializeField] GuideSpeechProvider speechProvider = GuideSpeechProvider.CosyVoice;
        [SerializeField] string speechModel = "cosyvoice-v3-flash";
        [SerializeField] string speechVoice = "longanyang";
        [SerializeField] string speechEndpoint = "";
        [SerializeField] GuideSpeechFormat speechFormat = GuideSpeechFormat.Pcm16Mono;
        [SerializeField, Min(1)] int requestTimeoutSeconds = 30;
        [SerializeField, Min(50)] int startupBufferMilliseconds = 200;
        [SerializeField, Min(50)] int resumeBufferMilliseconds = 350;

        public const int SpeechSampleRate = 24000;
        public const string CloudAsrModel = "qwen-audio-3.1-asr-flash-message";
        internal string ReadAsrApiKey() => string.IsNullOrWhiteSpace(asrApiKey) ? ReadSpeechApiKey() : asrApiKey.Trim();
        internal Uri ResolveAsrEndpoint() => ResolveEndpoint("", "wss", "/api-ws/v1/inference");
        public GuideTextProvider TextProvider => textProvider;
        public string TextModel => textModel.Trim();
        public GuideSpeechProvider SpeechProvider => speechProvider;
        public string SpeechModel => speechModel.Trim();
        public string SpeechVoice => speechVoice.Trim();
        public GuideSpeechFormat SpeechFormat => speechFormat;
        public int RequestTimeoutSeconds => requestTimeoutSeconds;
        public int StartupBufferMilliseconds => startupBufferMilliseconds;
        public int ResumeBufferMilliseconds => resumeBufferMilliseconds;

        public Uri ResolveTextEndpoint() =>
            ResolveEndpoint(textEndpoint, "https", "/compatible-mode/v1/chat/completions");

        public Uri ResolveSpeechEndpoint() =>
            ResolveEndpoint(speechEndpoint, "wss", "/api-ws/v1/inference");

        public string ReadTextApiKey() => textApiKey?.Trim() ?? "";
        public string ReadSpeechApiKey() => speechApiKey?.Trim() ?? "";

#if UNITY_EDITOR
        // Runtime-only overrides for isolating a measured network profile in the Editor.
        internal System.Net.Http.HttpClient EditorProbeTextTransport { get; set; }
        internal System.Net.IWebProxy EditorProbeSpeechProxy { get; set; }
#endif

        public void ValidateStreamingSettings()
        {
            if (string.IsNullOrWhiteSpace(TextModel) ||
                string.IsNullOrWhiteSpace(SpeechModel) || string.IsNullOrWhiteSpace(SpeechVoice))
                throw new InvalidOperationException("请填写文本模型、合成模型和音色。");
            if (!Enum.IsDefined(typeof(GuideTextProvider), textProvider) ||
                !Enum.IsDefined(typeof(GuideSpeechProvider), speechProvider) ||
                !Enum.IsDefined(typeof(GuideSpeechFormat), speechFormat))
                throw new InvalidOperationException("模型提供方或音频格式无效。");
            if (requestTimeoutSeconds < 1 || startupBufferMilliseconds < 50 ||
                resumeBufferMilliseconds < startupBufferMilliseconds ||
                resumeBufferMilliseconds >= requestTimeoutSeconds * 1000L)
                throw new InvalidOperationException("请检查请求超时和播放缓冲。恢复缓冲应至少等于启动缓冲，并短于请求超时。");
            ResolveTextEndpoint();
            ResolveSpeechEndpoint();
        }

        Uri ResolveEndpoint(string custom, string scheme, string path)
        {
            if (!string.IsNullOrWhiteSpace(custom))
            {
                if (!Uri.TryCreate(custom.Trim(), UriKind.Absolute, out var uri) || uri.Scheme != scheme ||
                    string.IsNullOrEmpty(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo) ||
                    !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
                    throw new InvalidOperationException("服务地址必须使用 " + scheme + "，且不带凭据、查询参数或片段。");
                return uri;
            }

            string workspace = workspaceId.Trim();
            string selectedRegion = region.Trim();
            if (!Regex.IsMatch(workspace, @"\A[a-z0-9-]+\z") ||
                (selectedRegion != "cn-beijing" && selectedRegion != "ap-southeast-1"))
                throw new InvalidOperationException("请填写百炼工作空间 ID 和支持的地域，或填写完整服务地址。");
            return new Uri(scheme + "://" + workspace + "." + selectedRegion + ".maas.aliyuncs.com" + path);
        }
    }
}
