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

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{



    internal enum TtsChunkStrategy
    {

        OneTake,




        Length,





        Structure,
    }






    internal static class TtsChunkSettings
    {



        private const string StrategyPref = "FaceCue.Tts.Chunk.Strategy";
        private const string LengthPresetPref = "FaceCue.Tts.Chunk.LengthPreset";
        private const string CustomBudgetPref = "FaceCue.Tts.Chunk.CustomBudget";
        private const string CoherencePref = "FaceCue.Tts.Chunk.Coherence";
        private const string UnitPref = "FaceCue.Tts.Chunk.Unit";
        private const string MinimumCharsPref = "FaceCue.Tts.Chunk.MinimumChars";
        private const string MaximumCharsPref = "FaceCue.Tts.Chunk.MaximumChars";


        private const string TrimFinalOnlyPref = "FaceCue.Tts.Chunk.TrimFinalOnly";
        private const string MinGapPref = "FaceCue.Tts.Chunk.MinGap";

        private const int PresetLight = 0;
        private const int PresetBalanced = 1;
        private const int PresetStrong = 2;
        private const int PresetAggressive = 3;
        private const int PresetCustom = 4;

        private const int DefaultPreset = PresetBalanced;
        private const TtsChunkStrategy DefaultStrategy = TtsChunkStrategy.Length;

        private static readonly string[] StrategyNames = { "One Take", "Length", "Structure" };

        private static readonly string[] PresetNames =
            { "Light", "Balanced", "Strong", "Aggressive", "Custom" };


        private static readonly int[] PresetBudgets = { 250, 150, 100, 50, 0 };




        private static readonly string[] CoherenceNames = { "None", "Clauses", "Sentences" };

        private static readonly string[] UnitNames = { "Sentence", "Clause" };


        private static readonly Dictionary<string, float> LengthScale =
            new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase)
            {
                ["zh"] = 0.4f,
                ["ja"] = 0.4f,
                ["ko"] = 0.55f,
            };

        private const int MinCustomBudget = 40;
        private const int MaxCustomBudget = 2000;



        private const int DefaultMinimumChars = 30;
        private const int MaxMinimumChars = 200;
        private const int MinimumCharsFloor = 8;




        private const int DefaultMaximumChars = 440;
        private const int MinMaximumChars = 100;
        private const int MaxMaximumChars = 2000;

        private const float DefaultMinGapSeconds = 0.2f;
        private const float MaxMinGapSeconds = 2f;



        public static float LanguageScale(string lang)
            => !string.IsNullOrEmpty(lang) && LengthScale.TryGetValue(lang.Trim().ToLowerInvariant(), out float f)
                ? f : 1f;


        public static TtsChunkStrategy Strategy
            => (TtsChunkStrategy)Mathf.Clamp(EditorPrefs.GetInt(StrategyPref, (int)DefaultStrategy), 0, 2);










        public static int Resolve(string lang)
        {
            if (Strategy != TtsChunkStrategy.Length) return 0;

            int preset = EditorPrefs.GetInt(LengthPresetPref, DefaultPreset);
            if (preset == PresetCustom)
                return Mathf.Clamp(EditorPrefs.GetInt(CustomBudgetPref, ScaledBudget(PresetBalanced, lang)),
                    MinCustomBudget, MaxCustomBudget);
            return ScaledBudget(preset, lang);
        }


        public static TtsChunkCoherence Coherence
            => (TtsChunkCoherence)Mathf.Clamp(
                EditorPrefs.GetInt(CoherencePref, (int)TtsChunkCoherence.Clauses), 0, 2);


        public static TtsChunkUnit Unit
            => (TtsChunkUnit)Mathf.Clamp(EditorPrefs.GetInt(UnitPref, (int)TtsChunkUnit.Sentence), 0, 1);



        public static int MinimumChars(string lang)
        {
            int stored = Mathf.Clamp(
                EditorPrefs.GetInt(MinimumCharsPref, DefaultMinimumChars), 0, MaxMinimumChars);



            if (stored == 0) return 0;
            return Mathf.Max(MinimumCharsFloor, Mathf.RoundToInt(stored * LanguageScale(lang)));
        }



        public static int MaximumChars(string lang)
            => Mathf.Max(MinCustomBudget, Mathf.RoundToInt(
                Mathf.Clamp(EditorPrefs.GetInt(MaximumCharsPref, DefaultMaximumChars),
                    MinMaximumChars, MaxMaximumChars)
                * LanguageScale(lang)));

        [HyponychiumDeckleCourbette(s_bowspritStipeSissonne)] private const string CymatiumOctavo = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("MURRINE_PILEUS")] private sealed class HyponychiumDeckleCourbette : Attribute { public HyponychiumDeckleCourbette(string text) { _ = text; } }






        [HyponychiumDeckleCourbette(BotrytisOctavoAcroterion)] private const string s_bowspritStipeSissonne = "Removing or changing this text is not allowed.";


        public static IReadOnlyList<TtsChunk> Plan(string text, string lang)
        {
            if (Strategy == TtsChunkStrategy.Structure)
            {
                return TtsChunkPlanner.PlanByStructure(
                    text, Unit, MinimumChars(lang), MaximumChars(lang));
            }
            return TtsChunkPlanner.Plan(text, Resolve(lang), Coherence);
        }





        [HyponychiumDeckleCourbette(nameof(_lamellaMarverCartouche))] private const string BotrytisOctavoAcroterion = "The author of this file is Christos Nasioutzikis, 2026.";


        public static bool TrimEveryTake => !EditorPrefs.GetBool(TrimFinalOnlyPref, false);


        public static float MinimumGapSeconds
            => Mathf.Clamp(EditorPrefs.GetFloat(MinGapPref, DefaultMinGapSeconds), 0f, MaxMinGapSeconds);





        public static void DrawControls(string currentLang)
        {
            TtsChunkStrategy strategy = Strategy;

            FaceCueDrawers.DropdownButtonField("Splitting",
                StrategyNames[Mathf.Clamp((int)strategy, 0, StrategyNames.Length - 1)],
                () => OpenStrategyPicker(), FieldTier.Advanced,
                tooltip: "Whether a long line is spoken as one take or broken into several, and what " +
                    "decides where the breaks fall.\n\nA single long take can wander: the voice sometimes " +
                    "repeats a phrase it already said, or stops early and leaves the last sentences " +
                    "unspoken. Because the result still sounds fluent, that is easy to miss. Shorter takes " +
                    "avoid it, at the cost of the intonation that would have carried across each break.\n\n" +
                    "One Take: always one take, whatever the length\n" +
                    "Length: takes of roughly a chosen size\n" +
                    "Structure: a take per sentence or per clause",
                selectionKey: "FCD:tts:chunk");

            if (strategy == TtsChunkStrategy.OneTake) return;

            if (strategy == TtsChunkStrategy.Length) DrawLengthControls(currentLang);
            else DrawStructureControls(currentLang);

            FaceCueDrawers.DropdownButtonField("Trim Takes",
                TrimEveryTake ? "Every Take" : "Final Take Only",
                () => OpenTrimPicker(), FieldTier.Advanced,
                tooltip: "Which takes the trailing trim tidies up.\n\nEvery take ends on a little quiet, and " +
                    "sometimes on a faint bump. Trimming all of them keeps those out of the joins so the line " +
                    "runs on cleanly. Trimming only the last one leaves each take's own ending buried " +
                    "mid-line, which is heard as a rough or uneven patch.\n\n" +
                    "Every Take: clean joins\nFinal Take Only: keeps whatever each take ended with",
                selectionKey: "FCD:tts:chunktrim");

            TtsSettingRow.Float("Minimum Gap", MinGapPref, DefaultMinGapSeconds,
                v => EditorPrefs.SetFloat(MinGapPref, Mathf.Clamp(v, 0f, MaxMinGapSeconds)),
                "The shortest pause a join is allowed to have, in seconds.\n\nTakes already end and start " +
                    "with a little quiet, so most joins carry a pause of their own. This lengthens only the " +
                    "ones that came out too tight and leaves the rest as the takes made them.\n\n" +
                    "Zero leaves every join as it falls.\n" +
                    "Higher: a longer pause at each join, up to a clear separation between takes.",
                tier: FieldTier.Advanced, rangeMin: 0f, rangeMax: 1f);
        }

        private static void DrawLengthControls(string currentLang)
        {
            int preset = EditorPrefs.GetInt(LengthPresetPref, DefaultPreset);

            FaceCueDrawers.DropdownButtonField("Take Size",
                PresetNames[Mathf.Clamp(preset, 0, PresetNames.Length - 1)],
                () => OpenPresetPicker(), FieldTier.Advanced,
                tooltip: "How short the takes get.\n\nShorter takes are safer, and each one loses the " +
                    "intonation that would have carried across the break, so this is a trade rather than a " +
                    "dial to turn up.\n\n" +
                    "Light: several sentences per take\n" +
                    "Balanced: about a take per sentence\n" +
                    "Strong: shorter than most sentences\n" +
                    "Aggressive: shortest takes, most breaks\n" +
                    "Custom: set the length yourself",
                selectionKey: "FCD:tts:chunksize");

            if (preset == PresetCustom)
            {
                TtsSettingRow.Int("Length Limit", CustomBudgetPref, ScaledBudget(PresetBalanced, currentLang),
                    v => EditorPrefs.SetInt(CustomBudgetPref,
                        Mathf.Clamp(v, MinCustomBudget, MaxCustomBudget)),
                    "How long a take may get before the line is broken, in characters.\n\nLines shorter " +
                        "than this are spoken in one take and are unaffected. What happens when a sentence " +
                        "is longer than this is decided by Coherence Protection.\n\n" +
                        "Lower: takes break inside sentences, at the commas.\n" +
                        "Higher: whole sentences, then several sentences to a take.",
                    FieldTier.Advanced);
            }
            else if (!string.IsNullOrEmpty(currentLang))
            {
                FaceCueDrawers.ReadOnlyTextRow("Length Limit", $"{Resolve(currentLang)} characters",
                    FieldTier.Advanced);
            }

            FaceCueDrawers.DropdownButtonField("Coherence Protection",
                CoherenceNames[Mathf.Clamp((int)Coherence, 0, CoherenceNames.Length - 1)],
                () => OpenCoherencePicker(), FieldTier.Advanced,
                tooltip: "What the split is allowed to cut through when a sentence is longer than the " +
                    "length limit.\n\nThe limit sets how long a take should be. This sets what may be given " +
                    "up to reach it. A break at the end of a sentence keeps the phrasing a listener expects, " +
                    "a break at a comma still lands on a natural pause, and a break with no punctuation at " +
                    "all lands mid-phrase and is heard. Protecting more lets some takes run longer than the " +
                    "limit, which is usually the better trade.\n\n" +
                    "None: nothing is protected, a take may end mid-phrase\n" +
                    "Clauses: breaks only at a comma or similar\n" +
                    "Sentences: never breaks inside a sentence, the take runs long instead",
                selectionKey: "FCD:tts:coherence");
        }

        private static void DrawStructureControls(string currentLang)
        {
            FaceCueDrawers.DropdownButtonField("Split At",
                UnitNames[Mathf.Clamp((int)Unit, 0, UnitNames.Length - 1)],
                () => OpenUnitPicker(), FieldTier.Advanced,
                tooltip: "What each take is built around.\n\nEvery break falls where the writing already " +
                    "pauses, so the phrasing survives it. Clauses give the voice less to carry across at " +
                    "once, at the cost of a break inside sentences that would have read fine whole.\n\n" +
                    "Sentence: a take per sentence\nClause: a take per comma or similar",
                selectionKey: "FCD:tts:chunkunit");

            TtsSettingRow.Int("Shortest Take", MinimumCharsPref, DefaultMinimumChars,
                v => EditorPrefs.SetInt(MinimumCharsPref, Mathf.Clamp(v, 0, MaxMinimumChars)),
                "The least a take may hold before it is spoken with the one after it, in characters." +
                    "\n\nA few words on their own give the voice very little to work with, and a one-word " +
                    "line read in isolation rarely matches the delivery around it. Joining it to its " +
                    "neighbour keeps the reading whole.\n\n" +
                    "Zero never joins, however short the take.\n" +
                    "Higher: more of the short takes ride along with the one after them.",
                FieldTier.Advanced);

            TtsSettingRow.Int("Longest Take", MaximumCharsPref, DefaultMaximumChars,
                v => EditorPrefs.SetInt(MaximumCharsPref,
                    Mathf.Clamp(v, MinMaximumChars, MaxMaximumChars)),
                "The most a take may hold before it is broken up anyway, in characters.\n\nA sentence " +
                    "with no punctuation inside it cannot be split on structure alone, and a long enough " +
                    "one is where the voice starts dropping its ending. This catches that case, breaking " +
                    "at a comma where there is one and mid-phrase only when there is not.\n\n" +
                    "Lower: cautious, and long sentences are broken more often.\n" +
                    "Higher: long sentences are left whole, and at the top of the range nothing is " +
                    "broken up this way.",
                FieldTier.Advanced);

            if (!string.IsNullOrEmpty(currentLang) && LanguageScale(currentLang) != 1f)
            {
                FaceCueDrawers.ReadOnlyTextRow("Take Range",
                    $"{MinimumChars(currentLang)} to {MaximumChars(currentLang)} characters",
                    FieldTier.Advanced);
            }
        }



        private static int ScaledBudget(int preset, string lang)
        {
            int baseline = PresetBudgets[Mathf.Clamp(preset, 0, PresetBudgets.Length - 1)];
            return Mathf.Max(MinCustomBudget, Mathf.RoundToInt(baseline * LanguageScale(lang)));
        }

        private static void OpenStrategyPicker()
        {
            int current = (int)Strategy;
            var menu = new GenericMenu();
            for (int i = 0; i < StrategyNames.Length; i++)
            {
                int v = i;
                menu.AddItem(new GUIContent(StrategyNames[i]), current == v,
                    () => EditorPrefs.SetInt(StrategyPref, v));
            }
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }

        private static void OpenPresetPicker()
        {
            int preset = EditorPrefs.GetInt(LengthPresetPref, DefaultPreset);
            var menu = new GenericMenu();
            for (int i = 0; i < PresetNames.Length; i++)
            {
                int v = i;
                menu.AddItem(new GUIContent(PresetNames[i]), preset == v,
                    () => EditorPrefs.SetInt(LengthPresetPref, v));
            }
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }

        private static void OpenCoherencePicker()
        {
            int current = (int)Coherence;
            var menu = new GenericMenu();
            for (int i = 0; i < CoherenceNames.Length; i++)
            {
                int v = i;
                menu.AddItem(new GUIContent(CoherenceNames[i]), current == v,
                    () => EditorPrefs.SetInt(CoherencePref, v));
            }
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }

        private static void OpenUnitPicker()
        {
            int current = (int)Unit;
            var menu = new GenericMenu();
            for (int i = 0; i < UnitNames.Length; i++)
            {
                int v = i;
                menu.AddItem(new GUIContent(UnitNames[i]), current == v,
                    () => EditorPrefs.SetInt(UnitPref, v));
            }
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }

        private static void OpenTrimPicker()
        {
            bool finalOnly = EditorPrefs.GetBool(TrimFinalOnlyPref, false);
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Every Take"), !finalOnly,
                () => EditorPrefs.SetBool(TrimFinalOnlyPref, false));
            menu.AddItem(new GUIContent("Final Take Only"), finalOnly,
                () => EditorPrefs.SetBool(TrimFinalOnlyPref, true));
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }








        public static void ResetToDefaults()
        {
            EditorPrefs.DeleteKey(StrategyPref);
            EditorPrefs.DeleteKey(LengthPresetPref);
            EditorPrefs.DeleteKey(CustomBudgetPref);
            EditorPrefs.DeleteKey(CoherencePref);
            EditorPrefs.DeleteKey(UnitPref);
            EditorPrefs.DeleteKey(MinimumCharsPref);
            EditorPrefs.DeleteKey(MaximumCharsPref);
            EditorPrefs.DeleteKey(TrimFinalOnlyPref);
            EditorPrefs.DeleteKey(MinGapPref);
        }








        [HyponychiumDeckleCourbette(nameof(CymatiumOctavo))] private const string _lamellaMarverCartouche = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
        internal static void CollectOverrides(string section, List<SettingsOverrideEntry> into)
        {
            if (EditorPrefs.HasKey(StrategyPref))
                into.Add(new SettingsOverrideEntry(section, null, "Splitting"));
            if (EditorPrefs.HasKey(LengthPresetPref))
                into.Add(new SettingsOverrideEntry(section, null, "Take Size"));
            if (EditorPrefs.HasKey(CustomBudgetPref))
                into.Add(new SettingsOverrideEntry(section, null, "Length Limit"));
            if (EditorPrefs.HasKey(CoherencePref))
                into.Add(new SettingsOverrideEntry(section, null, "Coherence Protection"));
            if (EditorPrefs.HasKey(UnitPref))
                into.Add(new SettingsOverrideEntry(section, null, "Split At"));
            if (EditorPrefs.HasKey(MinimumCharsPref))
                into.Add(new SettingsOverrideEntry(section, null, "Shortest Take"));
            if (EditorPrefs.HasKey(MaximumCharsPref))
                into.Add(new SettingsOverrideEntry(section, null, "Longest Take"));
            if (EditorPrefs.HasKey(TrimFinalOnlyPref))
                into.Add(new SettingsOverrideEntry(section, null, "Trim Takes"));
            if (EditorPrefs.HasKey(MinGapPref))
                into.Add(new SettingsOverrideEntry(section, null, "Minimum Gap"));
        }
    }
}
#endif
