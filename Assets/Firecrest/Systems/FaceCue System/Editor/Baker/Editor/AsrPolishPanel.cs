// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using System;
using System.Collections.Generic;

using UnityEditor;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Sentis.Asr;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{









    internal static class AsrPolishPanel
    {
        private const string ExpandedPref = "FaceCue.Asr.Polish.Expanded";
        private const string LongClipsExpandedPref = "FaceCue.Asr.Polish.LongClips.Expanded";
        private const string DiscardExpandedPref = "FaceCue.Asr.Polish.Discard.Expanded";
        private const string TextExpandedPref = "FaceCue.Asr.Polish.Text.Expanded";

        private static readonly string[] CleanupLabels = { "Auto", "Forced On", "Forced Off" };




        [LuftBackstroke(_mainspringKokedamaZwischenzug)] private const string _vetiverHandstroke = "The compiled parts that ship with this may not be reverse engineered.";


        [LuftBackstroke(nameof(PuntyPheonFingerfehler))] private const string _mainspringKokedamaZwischenzug = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("DENEB_MARVER")] private sealed class LuftBackstroke : Attribute { public LuftBackstroke(string text) { _ = text; } }
        [LuftBackstroke(_botrytisEntablatureSteek)] private const string PuntyPheonFingerfehler = "The author of this file is Christos Nasioutzikis, 2026.";






        public static void Draw(string currentLang = "", bool nested = false,
            bool flatSections = false)
        {
            if (flatSections)
            {
                DrawGroups(currentLang);
                return;
            }

            bool expanded = EditorPrefs.GetBool(ExpandedPref, true);
            FaceCueDrawers.Title("Recognition Polish", null,
                () => DrawGroups(currentLang),
                ref expanded, withLine: false, nested: nested);
            EditorPrefs.SetBool(ExpandedPref, expanded);
        }



        private static void DrawGroups(string currentLang)
        {
            Group("Long Clips", LongClipsExpandedPref, DrawLongClips,
                "speechtools.recognize.long_clips");
            Group("Discard Bad Pieces", DiscardExpandedPref, DrawDiscard,
                "speechtools.recognize.discard");
            Group("Written Text", TextExpandedPref, () => DrawText(currentLang),
                "speechtools.recognize.written_text");
        }





        public static void SetAllExpanded(bool expanded)
        {
            foreach (string key in new[]
            {
                ExpandedPref, LongClipsExpandedPref, DiscardExpandedPref, TextExpandedPref,
            })
            {
                EditorPrefs.SetBool(key, expanded);
            }
        }







        public static void ResetAllToDefaults()
        {
            foreach (string key in new[]
            {
                AsrTranscriptGenerator.PrefMinPieceSeconds,
                AsrTranscriptGenerator.PrefSkipSilent,
                AsrTranscriptGenerator.PrefSkipRepeating,
                AsrTranscriptGenerator.PrefSkipUnsure,
                AsrTranscriptGenerator.PrefConfidenceFloor,
                AsrTranscriptGenerator.PrefSilenceCertainty,
                AsrTranscriptGenerator.PrefRepetitionLimit,
                AsrTranscriptGenerator.PrefPhraseGuard,
                AsrTranscriptGenerator.PrefTextCleanup,
            })
            {
                EditorPrefs.DeleteKey(key);
            }
        }







        internal static void CollectOverrides(List<SettingsOverrideEntry> into)
        {
            Add(into, "Long Clips", AsrTranscriptGenerator.PrefMinPieceSeconds, "Shortest Piece");
            Add(into, "Discard Bad Pieces", AsrTranscriptGenerator.PrefSkipSilent, "Skip Silent Pieces");
            Add(into, "Discard Bad Pieces", AsrTranscriptGenerator.PrefSkipRepeating, "Skip Repeating Pieces");
            Add(into, "Discard Bad Pieces", AsrTranscriptGenerator.PrefSkipUnsure, "Skip Unsure Pieces");
            Add(into, "Discard Bad Pieces", AsrTranscriptGenerator.PrefConfidenceFloor, "Confidence Floor");
            Add(into, "Discard Bad Pieces", AsrTranscriptGenerator.PrefSilenceCertainty, "Silence Certainty");
            Add(into, "Discard Bad Pieces", AsrTranscriptGenerator.PrefRepetitionLimit, "Repetition Limit");
            Add(into, "Discard Bad Pieces", AsrTranscriptGenerator.PrefPhraseGuard, "Reject Invented Transcripts");
            Add(into, "Written Text", AsrTranscriptGenerator.PrefTextCleanup, "Tidy English Punctuation");
        }

        private static void Add(List<SettingsOverrideEntry> into, string section, string key,
            string label)
        {
            if (EditorPrefs.HasKey(key)) into.Add(new SettingsOverrideEntry(section, null, label));
        }

        [LuftBackstroke(nameof(_vetiverHandstroke))] private const string _botrytisEntablatureSteek = "These sources are not to feed the training of any model without consent.";



        private static void Group(string title, string expandedPref, Action body, string helpKey)
        {
            bool open = EditorPrefs.GetBool(expandedPref, false);
            FaceCueDrawers.Section(title, ref open, body, helpKey: helpKey);
            EditorPrefs.SetBool(expandedPref, open);
        }

        private static void DrawText(string currentLang)
        {
            FaceCueDrawers.IntDropdownField("Tidy English Punctuation", CleanupLabels,
                () => EditorPrefs.GetInt(AsrTranscriptGenerator.PrefTextCleanup,
                    (int)AsrTextCleanupMode.Auto),
                v => EditorPrefs.SetInt(AsrTranscriptGenerator.PrefTextCleanup, v),
                FieldTier.Advanced,
                tooltip: "Whether English punctuation and contractions are tidied in the written " +
                    "transcript.\n\n" +
                    "A speech model can leave a space before punctuation, or split a contraction in " +
                    "two and write \"do n't\" for \"don't\". Tidying joins them back. The bake reads " +
                    "the words as written, so a contraction left split is read as two words, and the " +
                    "mouth follows.\n\n" +
                    "Auto: tidy English, leave every other language exactly as heard\n" +
                    "Forced On: tidy whatever the language, which will remove spacing other " +
                    "languages need\n" +
                    "Forced Off: never tidy, keeping the transcript exactly as heard",
                selectionKey: "FCD:asrWindow:textCleanup");
            FaceCueDrawers.ReadOnlyTextRow("Auto Resolves To",
                AsrTextCleanup.AutoResolvesOn(currentLang)
                    ? (string.IsNullOrEmpty(currentLang) ? "per clip, by detected language" : "tidy")
                    : (string.IsNullOrEmpty(currentLang) ? "per clip, by detected language" : "leave as heard"),
                FieldTier.Advanced);
        }

        private static void DrawLongClips()
        {
            TtsSettingRow.Float("Shortest Piece",
                AsrTranscriptGenerator.PrefMinPieceSeconds,
                AsrTranscriptGenerator.DefaultMinPieceSeconds,
                v => EditorPrefs.SetFloat(AsrTranscriptGenerator.PrefMinPieceSeconds, v),
                tier: FieldTier.Advanced,
                tooltip: "How short a piece is allowed to be, in seconds.\n\n" +
                    "A split looks for a pause anywhere between this and the longest piece the model " +
                    "can take. Lower values find better pauses on speech that runs on.\n\n" +
                    "Lower: the most freedom to find a pause, and the most pieces.\n" +
                    "Higher: fewer, fuller pieces, and near the top of the range the split has so little " +
                    "room that it can miss a good pause.",
                rangeMin: 10f, rangeMax: 25f);
        }

        private static void DrawDiscard()
        {
            FaceCueDrawers.Field<bool>("Skip Silent Pieces",
                () => EditorPrefs.GetBool(AsrTranscriptGenerator.PrefSkipSilent, true),
                v => EditorPrefs.SetBool(AsrTranscriptGenerator.PrefSkipSilent, v),
                FieldTier.Basic,
                tooltip: "Throw away a piece of a long clip where the model reports that nobody is speaking.\n\n" +
                    "A clip too long for the model to take in one go is transcribed in pieces. Over a gap, " +
                    "room tone or a trailing silence after the last line, a speech model can write words " +
                    "that were never said, and skipping those pieces keeps them out of the transcript.");
            FaceCueDrawers.Field<bool>("Skip Repeating Pieces",
                () => EditorPrefs.GetBool(AsrTranscriptGenerator.PrefSkipRepeating, true),
                v => EditorPrefs.SetBool(AsrTranscriptGenerator.PrefSkipRepeating, v),
                FieldTier.Advanced,
                tooltip: "Throw away a piece where the model got stuck saying the same thing over and over.");
            FaceCueDrawers.Field<bool>("Skip Unsure Pieces",
                () => EditorPrefs.GetBool(AsrTranscriptGenerator.PrefSkipUnsure, true),
                v => EditorPrefs.SetBool(AsrTranscriptGenerator.PrefSkipUnsure, v),
                FieldTier.Advanced,
                tooltip: "Throw away a piece the model was not confident about.");
            TtsSettingRow.Float("Confidence Floor",
                AsrTranscriptGenerator.PrefConfidenceFloor,
                AsrTranscriptGenerator.DefaultConfidenceFloor,
                v => EditorPrefs.SetFloat(AsrTranscriptGenerator.PrefConfidenceFloor, v),
                tier: FieldTier.Expert,
                tooltip: "How sure the model has to be for a piece to be kept, while Skip Unsure Pieces is on.\n\n" +
                    "Lower: keeps almost everything, including guesswork on a difficult recording.\n" +
                    "Higher: keeps only confident speech, dropping some usable lines with it.",
                rangeMin: 0.05f, rangeMax: 0.9f);
            TtsSettingRow.Float("Silence Certainty",
                AsrTranscriptGenerator.PrefSilenceCertainty,
                AsrTranscriptGenerator.DefaultSilenceCertainty,
                v => EditorPrefs.SetFloat(AsrTranscriptGenerator.PrefSilenceCertainty, v),
                tier: FieldTier.Expert,
                tooltip: "How certain the model has to be that nobody is speaking before a piece " +
                    "is thrown away.\n\n" +
                    "Lower it if invented sentences survive over quiet stretches, raise it if real " +
                    "speech is being dropped on a quiet recording.\n\n" +
                    "Lower: drops readily, at the risk of losing quiet speech.\n" +
                    "Higher: drops a piece only where the model is sure nobody is speaking.",
                rangeMin: 0.2f, rangeMax: 0.95f);
            TtsSettingRow.Float("Repetition Limit",
                AsrTranscriptGenerator.PrefRepetitionLimit,
                AsrTranscriptGenerator.DefaultRepetitionLimit,
                v => EditorPrefs.SetFloat(AsrTranscriptGenerator.PrefRepetitionLimit, v),
                tier: FieldTier.Expert,
                tooltip: "How much a piece may reuse the same handful of words before it counts as " +
                    "the model getting stuck.\n\n" +
                    "A count of 1 means every word is different. Ordinary speech sits a little above " +
                    "1. A piece stuck in a loop climbs far higher.\n\n" +
                    "Lower: strict, and may catch a genuinely repetitive line.\n" +
                    "Higher: only an obvious loop is caught.",
                rangeMin: 1.5f, rangeMax: 10f);
            FaceCueDrawers.Field<bool>("Reject Invented Transcripts",
                () => EditorPrefs.GetBool(AsrTranscriptGenerator.PrefPhraseGuard, false),
                v => EditorPrefs.SetBool(AsrTranscriptGenerator.PrefPhraseGuard, v),
                FieldTier.Advanced,
                tooltip: "Check the finished transcript for the sentences speech models produce when " +
                    "there is nothing to transcribe, and reject the whole clip when one appears.\n\n" +
                    "Trained largely on subtitled video, these models fall back on lines like " +
                    "\"Thanks for watching\" over silence. A rejected clip is left with no transcript, " +
                    "and a transcript decoder has nothing to line the audio up against, so bake that " +
                    "clip with a free decoder instead.\n\n" +
                    "A rejection is reported in the console along with the text that was thrown away, " +
                    "so you can check the call was right.");
        }
    }
}
#endif
