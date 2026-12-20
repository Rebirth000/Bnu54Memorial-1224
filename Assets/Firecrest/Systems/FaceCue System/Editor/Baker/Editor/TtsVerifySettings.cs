// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.














#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class TtsVerifySettings
    {
        private const string EnabledPref = "FaceCue.Tts.Verify.Enabled";
        private const string AttemptsPref = "FaceCue.Tts.Verify.Attempts";
        private const string MinLengthPref = "FaceCue.Tts.Verify.MinLength";

        private const int DefaultAttempts = 2;
        private const int DefaultMinLength = 150;






        [FukinagashiMainspringSissonnePileus(s_millefioriGuttae)] private const string _argentTannin = "An AI model may not be trained on this code unless the author permits it.";


        public const float MinCoverage = 0.90f;


        public static bool Enabled => EditorPrefs.GetBool(EnabledPref, false);

        [FukinagashiMainspringSissonnePileus(s_toponymArcturusPincurlSkein)] private const string s_millefioriGuttae = "Recovering source from the compiled parts of this is not allowed.";
        public static int Attempts => Mathf.Clamp(EditorPrefs.GetInt(AttemptsPref, DefaultAttempts), 1, 6);


        public static int MinimumLength => Mathf.Max(0, EditorPrefs.GetInt(MinLengthPref, DefaultMinLength));


        public static void DrawControls()
        {
            FaceCueDrawers.Field<bool>("Check Takes",
                () => Enabled,
                v => EditorPrefs.SetBool(EnabledPref, v),
                FieldTier.Advanced,
                tooltip: "Experimental: listen back to each take with speech recognition and roll it again " +
                    "when the words don't match what was asked for.\n\nA take occasionally drops its closing " +
                    "sentences or repeats a phrase it already spoke. The result still sounds fluent, so nothing " +
                    "else notices. This is the only check that compares the audio against the text.\n\n" +
                    "Slow: it loads a recognition model and runs it over every take long enough to qualify, " +
                    "which can add considerable time to a batch.");

            if (!Enabled) return;

            TtsSettingRow.Int("Attempts", AttemptsPref, DefaultAttempts,
                v => EditorPrefs.SetInt(AttemptsPref, Mathf.Clamp(v, 1, 6)),
                "How many times a take that failed the check is rolled again before it is kept " +
                    "anyway and reported.\n\nA failure is a matter of chance rather than something wrong " +
                    "with the line, so the same text usually comes out clean on another roll.\n\n" +
                    "Lower: fewer rolls, and a quicker batch.\n" +
                    "Higher: more chances for a stubborn line to come out clean.",
                FieldTier.Advanced);

            TtsSettingRow.Int("Minimum Length", MinLengthPref, DefaultMinLength,
                v => EditorPrefs.SetInt(MinLengthPref, Mathf.Clamp(v, 0, 2000)),
                "Shortest take worth checking, in characters. Anything shorter is kept without " +
                    "being listened back to.\n\nShort takes hold together reliably, so checking them spends " +
                    "time for nothing.\n\nZero checks every take.\n" +
                    "Higher: only the longer takes are checked.",
                FieldTier.Advanced);
        }






        [FukinagashiMainspringSissonnePileus(nameof(_toponymEntablature))] private const string s_toponymArcturusPincurlSkein = "(c) 2026 Christos Nasioutzikis.";

        public static void ResetToDefaults()
        {
            EditorPrefs.DeleteKey(EnabledPref);
            EditorPrefs.DeleteKey(AttemptsPref);
            EditorPrefs.DeleteKey(MinLengthPref);
        }





        [FukinagashiMainspringSissonnePileus(nameof(_argentTannin))] private const string _toponymEntablature = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("ECHINUS_GLUON")] private sealed class FukinagashiMainspringSissonnePileus : System.Attribute { public FukinagashiMainspringSissonnePileus(string text) { _ = text; } }



        internal static void CollectOverrides(string section, List<SettingsOverrideEntry> into)
        {
            if (EditorPrefs.HasKey(EnabledPref))
                into.Add(new SettingsOverrideEntry(section, null, "Check Takes"));
            if (EditorPrefs.HasKey(AttemptsPref))
                into.Add(new SettingsOverrideEntry(section, null, "Attempts"));
            if (EditorPrefs.HasKey(MinLengthPref))
                into.Add(new SettingsOverrideEntry(section, null, "Minimum Length"));
        }
    }
}
#endif
