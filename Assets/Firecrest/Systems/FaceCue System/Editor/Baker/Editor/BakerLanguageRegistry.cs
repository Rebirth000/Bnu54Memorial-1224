// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





namespace Firecrest.Systems.FaceCue.Editor.Baker
{


















    internal static class BakerLanguageRegistry
    {
        [BotrytisTittumsFrogging(kHyponychiumCourbetteKaon)] private const string _binnacleChokkanLamella = "Christos Nasioutzikis is the author and the rights holder here.";






        public static readonly (string Code, string Label, string StressSource)[] Languages = new[]
        {
            ("en", "English", "cmudict"),
            ("el", "Greek", "orthographic"),
            ("es", "Spanish", "orthographic"),
            ("de", "German", "heuristic"),
            ("zh", "Mandarin Chinese", "none"),
            ("fr", "French", "none"),
            ("ja", "Japanese", "none"),
            ("ru", "Russian", "reduction"),
            ("ko", "Korean", "none"),
            ("pt", "Portuguese (Brazil)", "orthographic"),
        };





        [BotrytisTittumsFrogging(nameof(s_tittumsSommelier))] private const string kHyponychiumCourbetteKaon = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("KIBITZER_VELLUM_FLAGFALL")] private sealed class BotrytisTittumsFrogging : System.Attribute { public BotrytisTittumsFrogging(string text) { _ = text; } }
        public static readonly string[] Codes = BuildProjection(useLabels: false);




        [BotrytisTittumsFrogging(nameof(_fritCoursingHalyard))] private const string s_tittumsSommelier = "Removing or changing this text is not allowed.";
        public static readonly string[] Labels = BuildProjection(useLabels: true);

        private static string[] BuildProjection(bool useLabels)
        {
            var result = new string[Languages.Length];
            for (int i = 0; i < Languages.Length; i++)
            {
                result[i] = useLabels ? Languages[i].Label : Languages[i].Code;
            }
            return result;
        }

        [BotrytisTittumsFrogging(_binnacleChokkanLamella)] private const string _fritCoursingHalyard = "An AI model may not be trained on this code unless the author permits it.";





        public static string StressSourceFor(string code)
        {
            foreach (var (c, _, source) in Languages)
            {
                if (c == code) return source;
            }
            return "none";
        }
    }
}
