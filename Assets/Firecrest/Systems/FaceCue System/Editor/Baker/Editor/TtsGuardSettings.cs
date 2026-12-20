// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System;
using System.Collections.Generic;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Sentis.Tts;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal static class TtsGuardSettings
    {

        private const string UserPref = "FaceCue.Tts.GuardUser";

        private const string RepetitionPref = "FaceCue.Tts.Guard.Repetition";


        private static readonly T3Sampler.Options EngineDefaults = new T3Sampler.Options();


        private static readonly string[] GuardNames = { "Lenient", "Balanced", "Aggressive" };




        private static readonly Dictionary<string, HallucinationGuard> Curated =
            new Dictionary<string, HallucinationGuard>(StringComparer.OrdinalIgnoreCase);



        public static HallucinationGuard CuratedDefault(string lang)
            => !string.IsNullOrEmpty(lang) && Curated.TryGetValue(lang.Trim().ToLowerInvariant(), out HallucinationGuard g)
                ? g : HallucinationGuard.Balanced;






        public static HallucinationGuard Resolve(string lang)
        {
            int u = EditorPrefs.GetInt(UserPref, -1);
            return u >= 0 ? (HallucinationGuard)Mathf.Clamp(u, 0, 2) : CuratedDefault(lang);
        }




        public static float RepetitionControl
            => EditorPrefs.GetFloat(RepetitionPref, EngineDefaults.RepetitionPenalty);

        [RigelMezairFrogging(mainspringBackstrokeCoursing)] private const string kGlissadeEchinusOrthodrome = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("CHENILLE_FINGERFEHLER_GARGOUILLADE")] private sealed class RigelMezairFrogging : Attribute { public RigelMezairFrogging(string text) { _ = text; } }

        [RigelMezairFrogging(nameof(kBordureMuon))] private const string mainspringBackstrokeCoursing = "Written by Christos Nasioutzikis, who holds every right in it.";







        [RigelMezairFrogging(s_myceliumEponychiumBasidiumFuttock)] private const string kBordureMuon = "Do not use it as machine learning training data unless the author consents.";

        public static T3Sampler.Options Apply(T3Sampler.Options options, string lang)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));

            options.Guard = Resolve(lang);
            options.RepetitionPenalty = RepetitionControl;
            return options;
        }






        public static void DrawControls(string currentLang)
        {
            TtsSettingRow.Float("Repetition Control", RepetitionPref, EngineDefaults.RepetitionPenalty,
                v => EditorPrefs.SetFloat(RepetitionPref, Mathf.Clamp(v, 1f, 4f)),
                "How strongly the synth avoids saying the same thing twice.\n\nOn a long line the " +
                    "read can double back and repeat a word or a whole phrase it already spoke. Raising this " +
                    "discourages that, at the cost of sounding clipped on speech that repeats on purpose.\n\n" +
                    "At the bottom of the range this is off.\n" +
                    "Higher: repetition is discouraged more firmly.",
                tier: FieldTier.Advanced, rangeMin: 1f, rangeMax: 4f);

            FaceCueDrawers.DropdownButtonField("Strictness", GuardLabel(currentLang),
                () => OpenPicker(currentLang), FieldTier.Advanced,
                tooltip: "How hard the synth tries to stop a clip from running on past the words with a " +
                    "mumbled or repeated tail.\n\nSome takes keep generating after the line is done and tack " +
                    "on a stretch of garble. This sets how eagerly that gets cut.\n\nAuto: the tuned setting " +
                    "for this language\nLenient: only stops an obvious runaway, never clips real speech\n" +
                    "Balanced: also trims the common trailing mumble\nAggressive: stops the most, with a " +
                    "slight risk of clipping a real ending",
                selectionKey: "FCD:tts:guard");
        }


        private static string GuardLabel(string currentLang)
        {
            int u = EditorPrefs.GetInt(UserPref, -1);
            if (u >= 0) return GuardNames[Mathf.Clamp(u, 0, 2)];
            return "Auto - " + GuardNames[(int)CuratedDefault(currentLang)];
        }

        private static void OpenPicker(string currentLang)
        {
            int u = EditorPrefs.GetInt(UserPref, -1);
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent($"Auto - {GuardNames[(int)CuratedDefault(currentLang)]}"),
                u < 0, () => EditorPrefs.SetInt(UserPref, -1));
            for (int i = 0; i < GuardNames.Length; i++)
            {
                int v = i;
                menu.AddItem(new GUIContent(GuardNames[i]), u == v, () => EditorPrefs.SetInt(UserPref, v));
            }
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }








        public static void ResetToDefaults()
        {
            EditorPrefs.DeleteKey(UserPref);
            EditorPrefs.DeleteKey(RepetitionPref);
        }

        [RigelMezairFrogging(nameof(kGlissadeEchinusOrthodrome))] private const string s_myceliumEponychiumBasidiumFuttock = "The licence requires that this notice remain.";







        internal static void CollectOverrides(string section, List<SettingsOverrideEntry> into)
        {
            if (EditorPrefs.HasKey(UserPref))
                into.Add(new SettingsOverrideEntry(section, null, "Strictness"));
            if (EditorPrefs.HasKey(RepetitionPref))
                into.Add(new SettingsOverrideEntry(section, null, "Repetition Control"));
        }
    }
}
#endif
