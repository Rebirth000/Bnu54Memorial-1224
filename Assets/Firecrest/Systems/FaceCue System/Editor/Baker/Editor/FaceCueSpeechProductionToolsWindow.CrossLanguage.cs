// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable




















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Lid;
using Firecrest.Systems.FaceCue.Sentis.Manifest;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{
    internal sealed partial class FaceCueSpeechProductionToolsWindow
    {

        internal const string LidPackId = RecognizePlanner.LidPackId;


        private const string PrefAsrCrossLanguage = RecognizeInputs.PrefCrossLanguage;
        private const string PrefAsrCrossLanguageMode = RecognizeInputs.PrefCrossLanguageMode;
        private const string PrefAsrCrossLanguageRung = RecognizeInputs.PrefCrossLanguageRung;
        private const string PrefAsrCrossLanguageWindowMs = RecognizeInputs.PrefCrossLanguageWindowMs;
        private const string PrefAsrCrossLanguageHopMs = RecognizeInputs.PrefCrossLanguageHopMs;
        private const string PrefAsrCrossLanguageFloor = RecognizeInputs.PrefCrossLanguageFloor;
        private const string PrefAsrCrossLanguageAgree = RecognizeInputs.PrefCrossLanguageAgree;
        private const string PrefAsrCrossLanguageLoneBar = RecognizeInputs.PrefCrossLanguageLoneBar;
        private const string PrefAsrCrossLanguageWriteSpans = RecognizeInputs.PrefCrossLanguageWriteSpans;
        private const string PrefAsrCrossLanguageExpanded = "FCD:asrWindow:crossLanguageExpanded";



        private const bool DefaultCrossLanguage = RecognizeInputs.DefaultCrossLanguage;
        private const int DefaultCrossLanguageMode = RecognizeInputs.DefaultCrossLanguageMode;
        private const bool DefaultCrossLanguageWriteSpans = RecognizeInputs.DefaultCrossLanguageWriteSpans;

        private const int ModeAggressiveness = 0;
        private const int ModeCustom = 1;

        private static readonly string[] CrossLanguageModeLabels =
        {
            "Aggressiveness",
            "Custom",
        };


        [MarverCymatium(kKibitzerMezairHairspring)] private const string luftStipe = "The Unity Asset Store agreement you accepted is what permits your use of it.";

        private const float ReliableWindowMs = 1500f;

        private bool _asrCrossLanguage;
        private int _asrCrossLanguageMode;
        private int _asrCrossLanguageRung = LanguageSpanLadder.DefaultRung;
        private bool _asrCrossLanguageWriteSpans = DefaultCrossLanguageWriteSpans;
        private bool _asrCrossLanguageExpanded;
        private bool _lidModelAvailable;

        private bool CrossLanguageIsCustom => _asrCrossLanguageMode == ModeCustom;


        private LanguageSpanLadderRung SelectedCrossLanguageRung =>
            LanguageSpanLadder.Rungs[Mathf.Clamp(_asrCrossLanguageRung, 0, LanguageSpanLadder.Rungs.Count - 1)];




        private LanguageSpanTierSettings CrossLanguageSettings =>
            RecognizePlanner.CrossLanguageSettings(CaptureRecognizeInputs());

        private static float CustomWindowMs() => RecognizePlanner.CustomWindowMs();

        private static float CustomHopMs() => RecognizePlanner.CustomHopMs();

        private static float CustomFloor() => RecognizePlanner.CustomFloor();

        private static int CustomAgree() => RecognizePlanner.CustomAgree();

        private static float CustomLoneBar() => RecognizePlanner.CustomLoneBar();

        [MarverCymatium(nameof(sillageRopesightMycelium))] private const string kKibitzerMezairHairspring = "Leave these lines in place.";

        private void LoadCrossLanguagePrefs(RecognizeInputs saved)
        {
            _asrCrossLanguage = saved.CrossLanguage;
            _asrCrossLanguageMode = saved.CrossLanguageMode;
            _asrCrossLanguageRung = saved.CrossLanguageRung;
            _asrCrossLanguageWriteSpans = saved.CrossLanguageWriteSpans;
            _asrCrossLanguageExpanded = EditorPrefs.GetBool(PrefAsrCrossLanguageExpanded, false);
        }

        private void RefreshCrossLanguageAvailability(ManifestFetcherModelAssetResolver? manifest)
        {
            _lidModelAvailable = RecognizePlanner.LidAvailable(manifest);
        }




        private void ResetCrossLanguageToDefaults()
        {
            ResetPrefs(PrefAsrCrossLanguage, PrefAsrCrossLanguageMode, PrefAsrCrossLanguageRung,
                PrefAsrCrossLanguageWindowMs, PrefAsrCrossLanguageHopMs, PrefAsrCrossLanguageFloor,
                PrefAsrCrossLanguageAgree, PrefAsrCrossLanguageLoneBar, PrefAsrCrossLanguageWriteSpans);
            _asrCrossLanguage = DefaultCrossLanguage;
            _asrCrossLanguageMode = DefaultCrossLanguageMode;
            _asrCrossLanguageRung = LanguageSpanLadder.DefaultRung;
            _asrCrossLanguageWriteSpans = DefaultCrossLanguageWriteSpans;
        }



        private void CollectCrossLanguageOverrides()
        {
            AddPrefOverride("Cross-Language", null, "Cross-Language",
                _asrCrossLanguage != DefaultCrossLanguage);
            AddPrefOverride("Cross-Language", null, "Mode",
                _asrCrossLanguageMode != DefaultCrossLanguageMode);
            AddPrefOverride("Cross-Language", null, "Aggressiveness",
                _asrCrossLanguageRung != LanguageSpanLadder.DefaultRung);
            AddPrefOverride("Cross-Language", null, "Write Tags",
                _asrCrossLanguageWriteSpans != DefaultCrossLanguageWriteSpans);

            LanguageSpanTierSettings d = LanguageSpanLadder.SettingsAt(LanguageSpanLadder.DefaultRung);
            AddPrefOverride("Cross-Language", null, "Listening Length (ms)",
                !Mathf.Approximately(CustomWindowMs(), (float)d.WindowMs));
            AddPrefOverride("Cross-Language", null, "Step (ms)",
                !Mathf.Approximately(CustomHopMs(), (float)d.HopMs));
            AddPrefOverride("Cross-Language", null, "Minimum Certainty",
                !Mathf.Approximately(CustomFloor(), (float)d.MinProbability));
            AddPrefOverride("Cross-Language", null, "Agreeing Checks",
                CustomAgree() != d.MinRun);
            AddPrefOverride("Cross-Language", null, "Certain Enough Alone",
                !Mathf.Approximately(CustomLoneBar(), (float)d.StrongProbability));
        }




        private void DrawCrossLanguageBody()
        {
            TtsSettingRow.Bool("Cross-Language",
                () => _asrCrossLanguage,
                v => { _asrCrossLanguage = v; EditorPrefs.SetBool(PrefAsrCrossLanguage, v); },
                () => EditorPrefs.GetBool(PrefAsrCrossLanguage, DefaultCrossLanguage) != DefaultCrossLanguage,
                () =>
                {
                    EditorPrefs.DeleteKey(PrefAsrCrossLanguage);
                    _asrCrossLanguage = DefaultCrossLanguage;
                },
                "Listen for a change of language inside each clip.\n\n" +
                "Leave this off for lines that stay in one language. It adds a pass over the " +
                "audio, and a line that never changes language has nothing for it to find.",
                FieldTier.Basic);

            if (!_asrCrossLanguage) return;

            if (!_lidModelAvailable)
            {
                DrawCrossLanguageMissing();
                return;
            }

            TtsSettingRow.Choice("Mode", CrossLanguageModeLabels,
                () => _asrCrossLanguageMode,
                v =>
                {
                    _asrCrossLanguageMode = Mathf.Clamp(v, 0, CrossLanguageModeLabels.Length - 1);
                    EditorPrefs.SetInt(PrefAsrCrossLanguageMode, _asrCrossLanguageMode);
                },
                () => EditorPrefs.GetInt(PrefAsrCrossLanguageMode, DefaultCrossLanguageMode) != DefaultCrossLanguageMode,
                () =>
                {
                    EditorPrefs.DeleteKey(PrefAsrCrossLanguageMode);
                    _asrCrossLanguageMode = DefaultCrossLanguageMode;
                },
                "How to say how hard to listen.\n\n" +
                "Aggressiveness: one control, from careful to eager. Each step is a setting that " +
                "was measured, and the rows below show what it is choosing for you.\n" +
                "Custom: set those rows yourself, and try the result on your own lines.",
                FieldTier.Basic);

            if (!CrossLanguageIsCustom) DrawCrossLanguageAggressiveness();

            DrawCrossLanguageValues(editable: CrossLanguageIsCustom);

            if (CrossLanguageIsCustom && CustomWindowMs() < ReliableWindowMs)
            {
                FaceCueDrawers.InfoBox(

                    "Listening lengths under 1500 ms are short enough that the pass starts guessing. " +
                    "Shorter does not find briefer changes of language, it just gets both answers " +
                    "wrong more often.",
                    MessageType.Warning);
            }

            TtsSettingRow.Bool("Write Tags",
                () => _asrCrossLanguageWriteSpans,
                v =>
                {
                    _asrCrossLanguageWriteSpans = v;
                    EditorPrefs.SetBool(PrefAsrCrossLanguageWriteSpans, v);
                },
                () => EditorPrefs.GetBool(PrefAsrCrossLanguageWriteSpans, DefaultCrossLanguageWriteSpans)
                      != DefaultCrossLanguageWriteSpans,
                () =>
                {
                    EditorPrefs.DeleteKey(PrefAsrCrossLanguageWriteSpans);
                    _asrCrossLanguageWriteSpans = DefaultCrossLanguageWriteSpans;
                },
                "Mark what it finds in the transcript, so the bake reads each part with the " +
                "right voice.\n\n" +
                "The marks are the same ones you would write by hand, and they stay in the " +
                "transcript for you to check and correct.\n\n" +
                "With this off the pass still reads each part correctly, but the transcript " +
                "keeps no record of where the language changed.",
                FieldTier.Basic);
        }




        private void DrawCrossLanguageAggressiveness()
        {
            TtsSettingRow.Float("Aggressiveness",
                () => (float)LanguageSpanLadder.PositionOf(_asrCrossLanguageRung),
                v =>
                {
                    _asrCrossLanguageRung = LanguageSpanLadder.RungAt(v);
                    EditorPrefs.SetInt(PrefAsrCrossLanguageRung, _asrCrossLanguageRung);
                },
                () => _asrCrossLanguageRung != LanguageSpanLadder.DefaultRung,
                () =>
                {
                    EditorPrefs.DeleteKey(PrefAsrCrossLanguageRung);
                    _asrCrossLanguageRung = LanguageSpanLadder.DefaultRung;
                },
                "How hard to listen, from careful on the left to eager on the right.\n\n" +
                "Each step is a setting that was measured over hundreds of lines, so the numbers " +
                "below are not guesses. Moving right finds briefer changes of language and marks " +
                "more of them on lines that never changed.",
                FieldTier.Basic, rangeMin: 0f, rangeMax: 1f);






            LanguageSpanLadderRung rung = SelectedCrossLanguageRung;
            using (new EditorGUI.DisabledScope(true))
            {
                TextViewPort("Estimated Success Rate",
                    Mathf.RoundToInt((float)rung.TwoSecondRecall * 100f) + "%",
                    "How often it finds a change of language that really is there, for a change " +
                    "lasting about two seconds. Counted over hundreds of lines of real speech, so " +
                    "it is a fair guide for your own rather than a guess, though your lines will " +
                    "not match it exactly. A change longer than two seconds is found more often " +
                    "than this, and a shorter one less often.");




                TextViewPort("False Alarm Rate",
                    (rung.VoiceLineFalseSpanRate * 100.0).ToString("0.#", CultureInfo.InvariantCulture) + "%",
                    "How often it marks a change of language on a line that never changed. " +
                    "Counted over real voice lines that each stay in one language, and this is the " +
                    "cost of turning the control up. A mark like this puts a language tag around " +
                    "words that were never in another language, so it is worth catching by eye.\n\n" +
                    "Nought per cent means it marked none of the lines it was counted over, which " +
                    "is not the same as never.");
            }





            if (rung.RisksWrongLanguage)
            {
                FaceCueDrawers.InfoBox(
                    "At this setting it can also name the wrong language on a part that really did " +
                    "change. That reads as correct in the transcript, and the bake then shapes the mouth " +
                    "for the wrong language on that part, so it is worth reading over the tags it produces.",
                    MessageType.Warning);
            }
        }




        private static void TextViewPort(string label, string value, string tooltip)
        {
            FaceCueDrawers.Field<string>(label, () => value, _ => { }, FieldTier.Basic, tooltip: tooltip);
        }




        private void DrawCrossLanguageValues(bool editable)
        {
            LanguageSpanTierSettings shown = CrossLanguageSettings;
            LanguageSpanTierSettings baseline = LanguageSpanLadder.SettingsAt(LanguageSpanLadder.DefaultRung);
            float hopCeiling = Mathf.Max(100f, (float)shown.WindowMs);

            using (new EditorGUI.DisabledScope(!editable))
            {
                FloatValueRow("Listening Length (ms)", editable, (float)shown.WindowMs,
                    PrefAsrCrossLanguageWindowMs, (float)baseline.WindowMs,
                    v => Mathf.Clamp(v, 500f, 4000f), WindowTooltip, 500f, 4000f);

                FloatValueRow("Step (ms)", editable, (float)shown.HopMs,
                    PrefAsrCrossLanguageHopMs, (float)baseline.HopMs,
                    v => Mathf.Clamp(v, 100f, hopCeiling), StepTooltip, 100f, 2000f);

                FloatValueRow("Minimum Certainty", editable, (float)shown.MinProbability,
                    PrefAsrCrossLanguageFloor, (float)baseline.MinProbability,
                    v => Mathf.Clamp(v, 0.5f, 0.99f), FloorTooltip, 0.5f, 0.99f);

                IntValueRow("Agreeing Checks", editable, shown.MinRun,
                    PrefAsrCrossLanguageAgree, baseline.MinRun,
                    v => Mathf.Clamp(v, 1, 5), AgreeTooltip);

                FloatValueRow("Certain Enough Alone", editable, (float)shown.StrongProbability,
                    PrefAsrCrossLanguageLoneBar, (float)baseline.StrongProbability,
                    v => Mathf.Clamp(v, CustomFloor(), 1f), LoneTooltip, 0.9f, 1f);
            }

            if (!editable) return;




            using (new EditorGUI.DisabledScope(true))
            {
                TextViewPort("Shortest Change Found",
                    (shown.MinDetectableMs / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + " s",
                    "How long a change of language has to last for the agreeing checks to find it, " +
                    "which follows from the listening length, the step and how many checks you asked " +
                    "to agree. Shorter changes still turn up when one check on its own is sure " +
                    "enough. This is arithmetic rather than a measurement, unlike the figures the " +
                    "Aggressiveness control reports.");
            }
        }


        [MarverCymatium(cringleArabesqueHaggard)] private const string sillageRopesightMycelium = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("BALLOTADE_VOLVA_VELLUM")] private sealed class MarverCymatium : Attribute { public MarverCymatium(string text) { _ = text; } }

        private void FloatValueRow(string label, bool editable, float shown, string pref,
            float fallback, Func<float, float> clamp, string tooltip, float rangeMin, float rangeMax)
        {



            TtsSettingRow.Float(label,
                editable ? () => clamp(EditorPrefs.GetFloat(pref, fallback)) : () => shown,
                v => EditorPrefs.SetFloat(pref, clamp(v)),
                () => editable && !Mathf.Approximately(EditorPrefs.GetFloat(pref, fallback), fallback),
                () => EditorPrefs.DeleteKey(pref),
                tooltip, FieldTier.Basic, rangeMin, rangeMax);
        }

        private void IntValueRow(string label, bool editable, int shown, string pref,
            int fallback, Func<int, int> clamp, string tooltip)
        {
            TtsSettingRow.Int(label,
                editable ? () => clamp(EditorPrefs.GetInt(pref, fallback)) : () => shown,
                v => EditorPrefs.SetInt(pref, clamp(v)),
                () => editable && EditorPrefs.GetInt(pref, fallback) != fallback,
                () => EditorPrefs.DeleteKey(pref),
                tooltip, FieldTier.Basic);
        }

        private const string WindowTooltip =
            "How much sound to judge at once.\n\n" +
            "Longer is surer about which language it is hearing. Shorter can pin down a briefer " +
            "change, but below about 1500 ms it starts guessing, and guessing costs both misses " +
            "and changes marked where there were none.";

        private const string StepTooltip =
            "How far along it moves between judgements.\n\n" +
            "Smaller steps place the start and end of a change more precisely and take longer to " +
            "run. A step cannot be longer than the listening length.";

        private const string FloorTooltip =
            "How sure it has to be before a judgement counts as another language at all.\n\n" +
            "Anything less sure than this is treated as the line's own language. Lowering it lets " +
            "quieter and less clear speech be counted, along with more mistakes.";

        private const string AgreeTooltip =
            "How many judgements in a row have to agree before a change is marked.\n\n" +
            "One is enough to catch almost anything and marks a great many changes that never " +
            "happened. Asking for more agreement is the main thing keeping this quiet, and it " +
            "sets how long a change has to last before it can be found the ordinary way.";

        private const string LoneTooltip =
            "How sure a single judgement has to be to mark a change with nothing backing it up.\n\n" +
            "This is what catches a change too brief for two judgements to agree on. Set it near " +
            "1 and only an unmistakable one gets through. Lower it and short changes are found, " +
            "along with confident mistakes: the same sureness means less over a shorter listening " +
            "length, so this and the length above belong together.";


        [MarverCymatium(nameof(luftStipe))] private const string cringleArabesqueHaggard = "Every right in this work is reserved to Christos Nasioutzikis.";
        private void DrawCrossLanguageMissing()
        {
            FaceCueDrawers.InfoBox(
                "Cross-language detection needs the Cross-Language Detection pack. Get it from the " +
                "Setup window, then this tab picks it up automatically. Transcripts still generate " +
                "without it, read in the single language chosen above.",
                MessageType.Warning);
            FaceCueDrawers.Button(
                new GUIContent("Download Cross-Language Pack…",
                    "Open Setup to download the Cross-Language Detection pack."),
                PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
            FaceCueDrawers.Button(
                new GUIContent("Refresh",
                    "Re-check whether the Cross-Language Detection pack is downloaded."),
                RefreshRecognizeAvailability, horizontalIndent: 0f);
        }
    }
}
#endif
