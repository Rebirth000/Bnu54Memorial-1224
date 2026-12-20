using System;

namespace Bnu.GuideAI
{
    internal enum GuideExpression { Neutral, Listen, Think, Welcome, Explain, Solemn, Question, Guide, Reason }

    internal static class GuideFaceCueExpressionPolicy
    {
        // Applied only when entering a new spoken caption or changing conversation state.
        internal static GuideExpression Select(GuideBubbleState state, string text)
        {
            if (state == GuideBubbleState.Listening) return GuideExpression.Listen;
            if (state == GuideBubbleState.Thinking) return GuideExpression.Think;
            if (state != GuideBubbleState.Replying || string.IsNullOrWhiteSpace(text))
                return GuideExpression.Neutral;

            var line = text.Trim();
            if (Has(line, "惨案", "屠杀", "遇难", "牺牲", "烈士", "悼念", "哀悼", "罹难", "殉难",
                    "逝世", "缅怀", "镇压", "伤亡", "被捕", "杀害", "枪杀", "侵略", "沉痛", "悲痛",
                    "英勇献身", "悲壮", "枪击", "开枪", "死难", "哀思", "遇害", "殉国", "鲜血", "献出生命"))
                return GuideExpression.Solemn;
            if (line.EndsWith("？", StringComparison.Ordinal) || line.EndsWith("?", StringComparison.Ordinal) ||
                Has(line, "您想先", "您是指", "你是指", "要不要我", "需要我为您", "可以吗", "好吗"))
                return GuideExpression.Question;
            if (Has(line, "请跟我", "请随我", "请看", "请往", "请移步", "咱们去", "我们前往",
                    "我们接着看", "带您去", "带你去", "跟着我", "这边请"))
                return GuideExpression.Guide;
            if (line.StartsWith("您好", StringComparison.Ordinal) || line.StartsWith("你好", StringComparison.Ordinal) ||
                Has(line, "欢迎您", "欢迎你", "欢迎大家", "欢迎来到", "大家好", "各位好", "很高兴见到",
                    "很高兴为", "很荣幸为", "感谢您", "谢谢您", "谢谢大家", "不客气"))
                return GuideExpression.Welcome;
            if (Has(line, "之所以", "原因是", "因为", "由于", "导火索", "引发了", "爆发的", "关键在于",
                    "矛盾在于", "问题在于", "值得注意", "需要注意"))
                return GuideExpression.Reason;
            return GuideExpression.Explain;
        }

        static bool Has(string text, params string[] phrases)
        {
            foreach (string phrase in phrases)
                if (text.IndexOf(phrase, StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        // Layered strengths scale the per-recipe weights in GuideCC5_EmotionLibrary.
        // The Solid rig has its own calibration.
        internal static (string name, float strength, float hold) Settings(GuideExpression preset, bool layered)
        {
            switch (preset)
            {
                case GuideExpression.Listen:   return ("Focused", layered ? .44f : .38f, 30f);
                case GuideExpression.Think:    return ("Anticipating", layered ? .54f : .34f, 1.3f);
                case GuideExpression.Welcome:  return ("Tender", layered ? .60f : .38f, 2.0f);
                case GuideExpression.Guide:    return layered ? ("Guiding", .47f, 2.0f) : ("Tender", .38f, 2.0f);
                case GuideExpression.Explain:  return ("Impressed", layered ? .45f : .30f, 2.8f);
                case GuideExpression.Reason:   return layered ? ("ExplainingCause", .48f, 1.35f) : ("Anticipating", .22f, 1.35f);
                case GuideExpression.Solemn:   return ("Determined", layered ? .54f : .44f, 18f);
                case GuideExpression.Question: return ("Curious", layered ? .52f : .32f, 7f);
                default: return (null, 0, 0);
            }
        }
    }
}
