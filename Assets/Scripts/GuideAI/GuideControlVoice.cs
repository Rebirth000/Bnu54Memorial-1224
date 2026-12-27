using UnityEngine;

namespace Bnu.GuideAI
{
    // Fixed, validated outcomes only. An ordinary model sentence can never
    // select an audio asset. On a different voice or missing clip use live TTS.
    internal static class GuideControlVoice
    {
        internal static string Text(string id) => id switch
        {
            "RepeatRequest" => "不好意思，我没听清您的问题，请麻烦再说一遍。",
            "OffTopic" => "你好，我主要负责介绍北京师范大学。请不要询问无关问题。",
            "MayFourth" => "好的，这就带您前往五四运动纪念碑，请随我来并注意脚下。",
            "DecemberNinth" => "好的，这就带您前往一二九纪念碑，请随我来并注意脚下。",
            "LuXun" => "好的，这就带您前往鲁迅纪念碑，请随我来并注意脚下。",
            "MarchEighteenth" => "好的，这就带您前往三一八纪念碑，请随我来并注意脚下。",
            "Wait" => "我在这里等您，请沿路靠近我。",
            "Resume" => "好的，我们继续走，请随我来。",
            "Pause" => "好的，我先停下来等您。",
            "Cancel" => "好的，这次带路就到这里。",
            "PauseSpeech" => "好的，先暂停讲解。",
            "ResumeSpeech" => "好的，我接着讲。",
            "Brief" => "好的，我简要介绍一下。",
            "NoSpeech" => "目前没有待续的讲解。",
            "NoRoute" => "目前没有可以继续的路线。",
            "NoTour" => "目前没有正在进行的导航请求。",
            "Failed" => "抱歉，这次操作没能完成。",
            "Resumed" => "好的，已恢复导览。",
            _ => throw new System.ArgumentOutOfRangeException(nameof(id))
        };

        internal static bool TryLoad(GuideApiConfiguration config, string id, string text, out byte[] bytes)
        {
            bytes = null;
            if (config.SpeechVoice != "longanyang" || config.SpeechModel != "cosyvoice-v3-flash" ||
                text != Text(id)) return false;
            var asset = Resources.Load<TextAsset>("GuideAI/ControlVoice/" + id);
            if (!asset) return false;
            bytes = asset.bytes;
            return bytes.Length >= GuideReply.SampleRate / 2 && bytes.Length % 2 == 0 &&
                bytes.Length <= GuideReply.SampleRate * 24;
        }
    }
}
