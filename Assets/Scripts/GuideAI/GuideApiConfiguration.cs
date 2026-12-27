using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Bnu.GuideAI
{
    public enum GuideTextProvider
    {
        [InspectorName("阿里云百炼")] Qwen = 0,
        [InspectorName("DeepSeek 官方")] DeepSeekOfficial = 1
    }
    public enum GuideSpeechProvider { CosyVoice }
    public enum GuideSpeechFormat { Pcm16Mono }

    [DisallowMultipleComponent]
    public sealed class GuideApiConfiguration : MonoBehaviour
    {
        [SerializeField] string region = "cn-beijing";
        [SerializeField] string workspaceId = "";

        [SerializeField] GuideTextProvider textProvider = GuideTextProvider.Qwen;
        [SerializeField] string textModel = "qwen3.7-flash";
        [SerializeField] string textEndpoint = "";
        [SerializeField] string deepSeekModel = "deepseek-flash";
        [SerializeField] bool enableWebSearch;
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

        // These fields stay empty in the project. The build callback fills only
        // the temporary player scene, without copying an inactive provider's key.
        [SerializeField, HideInInspector] string playerAsrKey = "";
        [SerializeField, HideInInspector] string playerTextKey = "";
        [SerializeField, HideInInspector] GuideTextProvider playerKeyProvider;
        [SerializeField, HideInInspector] string playerSpeechKey = "";

#if UNITY_EDITOR
        string AsrKey => GuideApiCredentials.Load()?.asrApiKey;
        string SpeechKey => GuideApiCredentials.Load()?.speechApiKey;
        string TextKey => textProvider == GuideTextProvider.DeepSeekOfficial
            ? GuideApiCredentials.Load()?.apiKey
            : GuideApiCredentials.Load()?.textApiKey;

        public void PreparePlayerCredentials()
        {
            if (!UnityEditor.BuildPipeline.isBuildingPlayer)
                throw new InvalidOperationException("只能为构建中的场景设置导游密钥。");
            playerAsrKey = AsrKey ?? "";
            playerKeyProvider = textProvider;
            playerTextKey = TextKey ?? "";
            playerSpeechKey = SpeechKey ?? "";
        }
#else
        string AsrKey => playerAsrKey;
        string SpeechKey => playerSpeechKey;
        string TextKey => playerKeyProvider == textProvider ? playerTextKey : "";
#endif

        // Retain the Android fallback for deployments with empty fields.
        static string ReadProviderKey(string configured, string variable)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (string.IsNullOrWhiteSpace(configured))
                return Environment.GetEnvironmentVariable(variable)?.Trim() ?? "";
#endif
            return configured?.Trim() ?? "";
        }

        internal string ReadAsrApiKey()
        {
            string key = ReadProviderKey(AsrKey, "BNU_GUIDE_ASR_API_KEY");
            return key.Length == 0 ? ReadSpeechApiKey() : key;
        }
        internal Uri ResolveAsrEndpoint() => ResolveEndpoint("", "wss", "/api-ws/v1/inference");
        public GuideTextProvider TextProvider => textProvider;
        public bool EnableWebSearch => enableWebSearch;
        public string TextModel => (textProvider == GuideTextProvider.DeepSeekOfficial
            ? deepSeekModel : textModel)?.Trim() ?? "";
        public GuideSpeechProvider SpeechProvider => speechProvider;
        public string SpeechModel => speechModel.Trim();
        public string SpeechVoice => speechVoice.Trim();
        public GuideSpeechFormat SpeechFormat => speechFormat;
        public int RequestTimeoutSeconds => requestTimeoutSeconds;
        public int StartupBufferMilliseconds => startupBufferMilliseconds;
        public int ResumeBufferMilliseconds => resumeBufferMilliseconds;

        // Keep the two providers' keys and destinations paired, including when switching back.
        public Uri ResolveTextEndpoint() => textProvider == GuideTextProvider.DeepSeekOfficial
            ? new Uri("https://api.deepseek.com/chat/completions")
            : ResolveEndpoint(textEndpoint, "https", "/compatible-mode/v1/chat/completions");

        public Uri ResolveSpeechEndpoint() =>
            ResolveEndpoint(speechEndpoint, "wss", "/api-ws/v1/inference");

        public string ReadTextApiKey() => ReadProviderKey(TextKey, textProvider == GuideTextProvider.DeepSeekOfficial
            ? "BNU_GUIDE_DEEPSEEK_API_KEY" : "BNU_GUIDE_TEXT_API_KEY");
        public string ReadSpeechApiKey() => ReadProviderKey(SpeechKey, "BNU_GUIDE_SPEECH_API_KEY");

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
