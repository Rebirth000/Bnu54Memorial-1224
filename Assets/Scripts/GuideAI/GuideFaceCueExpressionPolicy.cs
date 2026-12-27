namespace Bnu.GuideAI
{
    internal enum GuideExpression { Neutral, Listen, Think, Welcome, Explain, Solemn, Question, Guide, Reason }

    internal static class GuideFaceCueExpressionPolicy
    {
        // Model and fixed-clip cues take precedence. If metadata is missing,
        // fall back to the conversation state without interpreting the text.
        internal static GuideExpression Select(GuideBubbleState state, string text) => state switch
        {
            GuideBubbleState.Listening => GuideExpression.Listen,
            GuideBubbleState.Thinking => GuideExpression.Think,
            GuideBubbleState.Replying when !string.IsNullOrWhiteSpace(text) => GuideExpression.Explain,
            _ => GuideExpression.Neutral
        };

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
