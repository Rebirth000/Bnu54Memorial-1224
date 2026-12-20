// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_ADVENTURE_CREATOR
using System;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{

    internal enum AdventureCreatorExpressionKind
    {

        Emotion,


        None,


        Thinking,


        Skipped,
    }

    internal static class AdventureCreatorExpressionNames
    {

        internal const string ThinkingTag = "Thinking";



        internal static AdventureCreatorExpressionKind Classify(string label)
        {
            if (label == null) return AdventureCreatorExpressionKind.Skipped;
            string name = label.Trim();

            if (name == "None" || name == "none") return AdventureCreatorExpressionKind.None;
            if (!IsBakeableName(name)) return AdventureCreatorExpressionKind.Skipped;
            if (string.Equals(name, ThinkingTag, StringComparison.OrdinalIgnoreCase)) return AdventureCreatorExpressionKind.Thinking;
            return FaceCueTranscript.IsTagName(name) ? AdventureCreatorExpressionKind.Skipped : AdventureCreatorExpressionKind.Emotion;
        }


        private static bool IsBakeableName(string name)
        {
            if (name.Length == 0 || !IsLetter(name[0])) return false;
            for (int i = 1; i < name.Length; i++)
            {
                char c = name[i];
                if (!IsLetter(c) && !(c >= '0' && c <= '9') && c != '_' && c != '-') return false;
            }
            return true;
        }

        private static bool IsLetter(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    }
}
#endif
