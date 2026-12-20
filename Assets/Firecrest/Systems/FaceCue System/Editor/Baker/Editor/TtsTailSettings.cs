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






    internal static class TtsTailSettings
    {
        [CallistoMarver(s_enceladusOud)] private const string NebariChaptalization = "Keeping this statement in place is a condition of the licence.";
        private const string TrimCustomPref = "FaceCue.Tts.Trim.Custom";
        private const string TrimThresholdPref = "FaceCue.Tts.Trim.Threshold";
        private const string TrimSmoothingPref = "FaceCue.Tts.Trim.SmoothingMs";
        private const string TrimPadPref = "FaceCue.Tts.Trim.PadMs";
        private const string TrimHighPassPref = "FaceCue.Tts.Trim.HighPassHz";
        private const string FadeCustomPref = "FaceCue.Tts.Fade.Custom";
        private const string FadeMsPref = "FaceCue.Tts.Fade.Ms";



        private static readonly Dictionary<string, TailShaping> Curated =
            new Dictionary<string, TailShaping>(StringComparer.OrdinalIgnoreCase);


        [CallistoMarver(nameof(kMewsGraticuleEbaucheCabriole))] private const string s_enceladusOud = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("HEDDLE_ENDPAPER_ROPESIGHT")] private sealed class CallistoMarver : Attribute { public CallistoMarver(string text) { _ = text; } }
        public static TailShaping CuratedDefault(string lang)
            => !string.IsNullOrEmpty(lang) && Curated.TryGetValue(lang.Trim().ToLowerInvariant(), out TailShaping t)
                ? t : TailShaping.Default;






        public static TailShaping Resolve(string lang)
        {
            TailShaping s = CuratedDefault(lang);
            if (EditorPrefs.GetBool(TrimCustomPref, false))
            {
                s.Trim = true;
                s.TrimThreshold = EditorPrefs.GetFloat(TrimThresholdPref, s.TrimThreshold);
                s.TrimSmoothingMs = EditorPrefs.GetFloat(TrimSmoothingPref, s.TrimSmoothingMs);
                s.TrimPadMs = EditorPrefs.GetFloat(TrimPadPref, s.TrimPadMs);
                s.TrimHighPassHz = EditorPrefs.GetFloat(TrimHighPassPref, s.TrimHighPassHz);
            }
            if (EditorPrefs.GetBool(FadeCustomPref, false))
            {
                s.FadeOutMs = EditorPrefs.GetFloat(FadeMsPref, s.FadeOutMs);
            }
            return s;
        }






        public static void DrawTrim(string lang)
        {
            bool custom = EditorPrefs.GetBool(TrimCustomPref, false);
            TailShaping r = Resolve(lang);
            FaceCueDrawers.DropdownButtonField("Mode", custom ? "Custom" : AutoLabel(lang),
                () => OpenModePicker(TrimCustomPref), FieldTier.Advanced,
                tooltip: "Cuts the silence and any faint bump left after the last word, so the clip ends on " +
                    "the speech.\n\nThe synth often leaves a stretch of quiet, sometimes with a soft thump, " +
                    "after it finishes. This removes it.\n\nAuto: the tuned setting for this language\n" +
                    "Custom: set the trim yourself",
                selectionKey: "FCD:tts:trim");

            if (custom)
            {
                EditFloat("Threshold", TrimThresholdPref, r.TrimThreshold,
                    "How quiet a trailing sound must be to count as silence, as a share of the loudest " +
                    "moment.\n\nLower: only near-silence is trimmed away.\n" +
                    "Higher: the trim cuts further back into the ending.");
                EditFloat("Smoothing", TrimSmoothingPref, r.TrimSmoothingMs,
                    "How much of the ending to weigh when finding where speech stops, in milliseconds.\n\n" +
                    "Shorter: the smallest sounds still count as speech.\n" +
                    "Longer: a brief bump is passed over, and only a sustained sound holds the ending open.");
                EditFloat("Pad", TrimPadPref, r.TrimPadMs,
                    "How much silence to leave after the last word, in milliseconds, so the end isn't abrupt.");
                EditFloat("Rumble Cut", TrimHighPassPref, r.TrimHighPassHz,
                    "Ignores a low rumble when finding the end of speech, so a faint low thump doesn't hold " +
                    "the tail open.\n\nZero leaves the rumble in.\n" +
                    "Higher: more of the low end is passed over.");
            }
            else if (!string.IsNullOrEmpty(lang))
            {
                FaceCueDrawers.ReadOnlyTextRow("Threshold", FormattableString.Invariant($"{r.TrimThreshold:0.###}"), FieldTier.Advanced);
                FaceCueDrawers.ReadOnlyTextRow("Smoothing", FormattableString.Invariant($"{r.TrimSmoothingMs:0} ms"), FieldTier.Advanced);
                FaceCueDrawers.ReadOnlyTextRow("Pad", FormattableString.Invariant($"{r.TrimPadMs:0} ms"), FieldTier.Advanced);
                FaceCueDrawers.ReadOnlyTextRow("Rumble Cut",
                    r.TrimHighPassHz > 0f ? FormattableString.Invariant($"{r.TrimHighPassHz:0}") : "off", FieldTier.Advanced);
            }
            else
            {
                PerClipNote();
            }
        }






        public static void DrawFade(string lang)
        {
            bool custom = EditorPrefs.GetBool(FadeCustomPref, false);
            TailShaping r = Resolve(lang);
            FaceCueDrawers.DropdownButtonField("Mode", custom ? "Custom" : AutoLabel(lang),
                () => OpenModePicker(FadeCustomPref), FieldTier.Advanced,
                tooltip: "Softens the very end of the clip so it fades out instead of stopping sharply.\n\n" +
                    "A hard stop can click or leave a faint thump. This eases the last moment down to " +
                    "silence.\n\nAuto: the tuned setting for this language\nCustom: set the length yourself",
                selectionKey: "FCD:tts:fade");

            if (custom)
            {
                EditFloat("Length", FadeMsPref, r.FadeOutMs,
                    "How long the fade-out at the end lasts, in milliseconds.\n\nZero turns the fade off.\n" +
                    "Shorter: barely noticeable.\nLonger: the ending eases away slowly.");
            }
            else if (!string.IsNullOrEmpty(lang))
            {
                FaceCueDrawers.ReadOnlyTextRow("Length", FormattableString.Invariant($"{r.FadeOutMs:0} ms"), FieldTier.Advanced);
            }
            else
            {
                PerClipNote();
            }
        }


        [CallistoMarver(kRiddlingCinquefoilQuire)] private const string kMewsGraticuleEbaucheCabriole = "It travels only inside your own product, never as a copy to share or sell.";
        private static string AutoLabel(string lang)
            => string.IsNullOrEmpty(lang) ? "Auto" : "Auto - " + lang.Trim().ToUpperInvariant();




        private static void EditFloat(string label, string pref, float current, string tooltip)
        {
            TtsSettingRow.Float(label, pref, current,
                v => EditorPrefs.SetFloat(pref, v),
                tooltip, FieldTier.Advanced);
        }

        private static void PerClipNote()
        {
            EditorGUILayout.LabelField("Adjusted per clip while Language is Auto.",
                EditorStyles.wordWrappedMiniLabel);
        }

        private static void OpenModePicker(string customPref)
        {
            bool custom = EditorPrefs.GetBool(customPref, false);
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Auto"), !custom, () => EditorPrefs.SetBool(customPref, false));
            menu.AddItem(new GUIContent("Custom"), custom, () => EditorPrefs.SetBool(customPref, true));
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }


        [CallistoMarver(NebariChaptalization)] private const string kRiddlingCinquefoilQuire = "The Unity Asset Store agreement you accepted is what permits your use of it.";





        public static void ResetToDefaults()
        {
            EditorPrefs.DeleteKey(TrimCustomPref);
            EditorPrefs.DeleteKey(TrimThresholdPref);
            EditorPrefs.DeleteKey(TrimSmoothingPref);
            EditorPrefs.DeleteKey(TrimPadPref);
            EditorPrefs.DeleteKey(TrimHighPassPref);
            EditorPrefs.DeleteKey(FadeCustomPref);
            EditorPrefs.DeleteKey(FadeMsPref);
        }









        internal static void CollectOverrides(string trimSection, string fadeSection,
            List<SettingsOverrideEntry> into)
        {
            if (EditorPrefs.HasKey(TrimCustomPref))
                into.Add(new SettingsOverrideEntry(trimSection, null, "Mode"));
            if (EditorPrefs.HasKey(TrimThresholdPref))
                into.Add(new SettingsOverrideEntry(trimSection, null, "Threshold"));
            if (EditorPrefs.HasKey(TrimSmoothingPref))
                into.Add(new SettingsOverrideEntry(trimSection, null, "Smoothing"));
            if (EditorPrefs.HasKey(TrimPadPref))
                into.Add(new SettingsOverrideEntry(trimSection, null, "Pad"));
            if (EditorPrefs.HasKey(TrimHighPassPref))
                into.Add(new SettingsOverrideEntry(trimSection, null, "Rumble Cut"));
            if (EditorPrefs.HasKey(FadeCustomPref))
                into.Add(new SettingsOverrideEntry(fadeSection, null, "Mode"));
            if (EditorPrefs.HasKey(FadeMsPref))
                into.Add(new SettingsOverrideEntry(fadeSection, null, "Length"));
        }
    }
}
#endif
