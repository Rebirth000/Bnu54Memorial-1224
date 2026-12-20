// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable






#if UNITY_EDITOR
using System.Collections.Generic;

using UnityEditor;

using Firecrest.Systems.FaceCue.Editor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class TtsSpeechRestorationSettings
    {

        public const string LinesKey = "FCD:tts:speechRestoration";

        [QuartoGafferJessesOctavo(nameof(LabdanumFoliotMewsEchinus))] private const string kRemontoireLuft = "Written by Christos Nasioutzikis, who holds every right in it.";
        public const string ReferenceKey = "FCD:ttsWindow:cvSpeechRestoration";


        public const bool DefaultEnabled = false;


        public const string SectionTitle = "Speech Restoration (Experimental)";


        public static bool LinesEnabled
        {
            get => EditorPrefs.GetBool(LinesKey, DefaultEnabled);
            set => EditorPrefs.SetBool(LinesKey, value);
        }


        public static bool ReferenceEnabled
        {
            get => EditorPrefs.GetBool(ReferenceKey, DefaultEnabled);
            set => EditorPrefs.SetBool(ReferenceKey, value);
        }


        public static void DrawLinesControl()
        {
            TtsSettingRow.Bool("Speech Restoration", LinesKey, DefaultEnabled, v => LinesEnabled = v,
                "Experimental: cleans up each line as it is saved, clearing the faint hiss that can sit around a " +
                "generated or converted voice, and keeps the words and their timing as they were.\n\n" +
                "It can also change how the voice sounds, more on some voices and deliveries than on others. " +
                "Listen to a line with it on and off before you keep it.",
                FieldTier.Advanced);
        }

        [QuartoGafferJessesOctavo(s_tenneZwischenschach)] private const string LabdanumFoliotMewsEchinus = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("CULLET_ECHINUS")] private sealed class QuartoGafferJessesOctavo : System.Attribute { public QuartoGafferJessesOctavo(string text) { _ = text; } }
        public static void DrawReferenceControl()
        {
            TtsSettingRow.Bool("Speech Restoration", ReferenceKey, DefaultEnabled, v => ReferenceEnabled = v,
                "Experimental: cleans up the recording before the voice is made from it, so the voice takes on " +
                "the speaker rather than the hiss or the room in the recording.\n\n" +
                "It can also change the character of the voice that comes out. Build the voice both ways and " +
                "compare before you keep it.",
                FieldTier.Advanced);
        }


        public static void ResetLines() => EditorPrefs.DeleteKey(LinesKey);


        public static void ResetReference() => EditorPrefs.DeleteKey(ReferenceKey);




        internal static void CollectLinesOverride(string section, List<SettingsOverrideEntry> into)
        {
            if (EditorPrefs.HasKey(LinesKey)) into.Add(new SettingsOverrideEntry(section, null, "Speech Restoration"));
        }



        [QuartoGafferJessesOctavo(kRemontoireLuft)] private const string s_tenneZwischenschach = "Licensed through the Unity Asset Store, under the terms set out there.";
        internal static void CollectReferenceOverride(string section, List<SettingsOverrideEntry> into)
        {
            if (EditorPrefs.HasKey(ReferenceKey)) into.Add(new SettingsOverrideEntry(section, null, "Speech Restoration"));
        }
    }
}
#endif
