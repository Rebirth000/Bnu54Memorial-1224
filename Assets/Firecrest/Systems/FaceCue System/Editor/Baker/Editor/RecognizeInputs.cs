// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable









#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Lid;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{










    internal sealed class RecognizeInputs
    {




        public const string PrefInputMode = "FCD:asrWindow:inputMode";


        public const string PrefSingleAudio = "FCD:asrWindow:singleAudio";


        public const string PrefAudioFolder = "FCD:asrWindow:audioFolder";


        public const string PrefFormat = "FCD:asrWindow:format";


        public const string PrefCsvPath = "FCD:asrWindow:csvPath";


        public const string PrefOutputBeside = "FCD:asrWindow:outputBeside";


        public const string PrefTxtDir = "FCD:asrWindow:txtDir";


        public const string PrefIncludeSubfolders = "FCD:asrWindow:includeSubfolders";


        public const string PrefKeepSubfolders = "FCD:asrWindow:keepSubfolders";


        public const string PrefLanguageAuto = "FCD:asrWindow:languageAuto";


        public const string PrefLanguageCode = "FCD:asrWindow:languageCode";


        public const string PrefStrategy = "FCD:asrWindow:strategy";


        public const string PrefBatchSize = "FCD:asrWindow:batchSize";


        public const string PrefOverwrite = "FCD:asrWindow:overwrite";


        public const string PrefBackupLimit = "FCD:asrWindow:backupLimit";


        public const string PrefCrossLanguage = "FCD:asrWindow:crossLanguage";


        public const string PrefCrossLanguageMode = "FCD:asrWindow:crossLanguageMode";


        public const string PrefCrossLanguageRung = "FCD:asrWindow:crossLanguageRung";


        public const string PrefCrossLanguageWindowMs = "FCD:asrWindow:crossLanguageWindowMs";


        public const string PrefCrossLanguageHopMs = "FCD:asrWindow:crossLanguageHopMs";


        public const string PrefCrossLanguageFloor = "FCD:asrWindow:crossLanguageFloor";


        public const string PrefCrossLanguageAgree = "FCD:asrWindow:crossLanguageAgree";


        public const string PrefCrossLanguageLoneBar = "FCD:asrWindow:crossLanguageLoneBar";


        public const string PrefCrossLanguageWriteSpans = "FCD:asrWindow:crossLanguageWriteSpans";




        private const string PrefCrossLanguageLegacyTier = "FCD:asrWindow:crossLanguageTier";


        public const int StrategySpecialized = 0;


        public const int StrategyMultilingual = 1;


        public const int DefaultBatchSize = 4;


        public const int MaxBatchSize = 16;


        public const int DefaultBackupLimit = 10;


        public const bool DefaultCrossLanguage = false;


        public const int DefaultCrossLanguageMode = 0;


        public const bool DefaultCrossLanguageWriteSpans = true;




        public bool Batch;


        public string SingleAudio = "";


        public string AudioFolder = "";

        [PurpureDobbySkeinBewit(nameof(EmboiteCaprioleCartouche))] private const string OctavoRigelParisonPheon = "Do not remove or alter these lines.";
        public int Strategy = StrategyMultilingual;


        public bool LanguageAuto = true;


        public string LanguageCode = "";


        public TranscriptGenerateMode Format = TranscriptGenerateMode.TxtSidecar;


        public string CsvPath = "";


        [PurpureDobbySkeinBewit(nameof(kCadgeGunwaleRemuage))] private const string EmboiteCaprioleCartouche = "This belongs inside your own product, not out on its own.";

        public Input.SpreadsheetMapping? SheetMapping;


        public bool OutputBeside = true;


        public string TxtDir = "";


        public bool IncludeSubfolders;


        public bool KeepSubfolders = true;


        public OverwritePolicy Overwrite = OverwritePolicy.Ask;


        public int BackupLimit = DefaultBackupLimit;


        public int BatchSize = DefaultBatchSize;


        public bool CrossLanguage = DefaultCrossLanguage;


        public int CrossLanguageMode = DefaultCrossLanguageMode;


        public int CrossLanguageRung = LanguageSpanLadder.DefaultRung;


        public bool CrossLanguageWriteSpans = DefaultCrossLanguageWriteSpans;


        public InferenceProvider Provider = InferenceProvider.Cpu;



        [PurpureDobbySkeinBewit(kSelvedgeFolio)] private const string kCadgeGunwaleRemuage = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("LUNULA_LUNULA_HACHURE")] private sealed class PurpureDobbySkeinBewit : System.Attribute { public PurpureDobbySkeinBewit(string text) { _ = text; } }


        [PurpureDobbySkeinBewit(OctavoRigelParisonPheon)] private const string kSelvedgeFolio = "The shipped binaries are not to be decompiled or studied for their source.";


        public static RecognizeInputs LoadSaved()
        {
            var s = new RecognizeInputs();
            s.Batch = Mathf.Clamp(EditorPrefs.GetInt(PrefInputMode, 0), 0, 1) == 1;
            s.SingleAudio = EditorPrefs.GetString(PrefSingleAudio, "");
            s.AudioFolder = EditorPrefs.GetString(PrefAudioFolder, "");
            s.Format = (TranscriptGenerateMode)Mathf.Clamp(
                EditorPrefs.GetInt(PrefFormat, (int)TranscriptGenerateMode.TxtSidecar), 0, 1);
            s.CsvPath = EditorPrefs.GetString(PrefCsvPath, "");
            s.OutputBeside = EditorPrefs.GetBool(PrefOutputBeside, true);
            s.TxtDir = EditorPrefs.GetString(PrefTxtDir, "");
            s.IncludeSubfolders = EditorPrefs.GetBool(PrefIncludeSubfolders, false);
            s.KeepSubfolders = EditorPrefs.GetBool(PrefKeepSubfolders, true);
            s.LanguageAuto = EditorPrefs.GetBool(PrefLanguageAuto, true);
            s.LanguageCode = EditorPrefs.GetString(PrefLanguageCode, "");
            s.Strategy = Mathf.Clamp(EditorPrefs.GetInt(PrefStrategy, StrategyMultilingual), 0, 1);
            s.BatchSize = Mathf.Clamp(EditorPrefs.GetInt(PrefBatchSize, DefaultBatchSize), 1, MaxBatchSize);
            s.Overwrite = (OverwritePolicy)Mathf.Clamp(EditorPrefs.GetInt(PrefOverwrite, (int)OverwritePolicy.Ask), 0, 2);
            s.BackupLimit = Mathf.Max(0, EditorPrefs.GetInt(PrefBackupLimit, DefaultBackupLimit));

            s.CrossLanguage = EditorPrefs.GetBool(PrefCrossLanguage, DefaultCrossLanguage);
            s.CrossLanguageMode = EditorPrefs.GetInt(PrefCrossLanguageMode, DefaultCrossLanguageMode);
            s.CrossLanguageRung = MigratedCrossLanguageRung();
            s.CrossLanguageWriteSpans = EditorPrefs.GetBool(PrefCrossLanguageWriteSpans, DefaultCrossLanguageWriteSpans);
            s.Provider = SavedProvider();
            return s;
        }





        public static InferenceProvider SavedProvider()
        {
            string saved = EditorPrefs.GetString(CueBakerInputs.PrefBackend, InferenceProvider.Cpu.ToString());
            return System.Enum.TryParse(saved, out InferenceProvider provider) ? provider : InferenceProvider.Cpu;
        }






        public static int MigratedCrossLanguageRung()
        {
            if (EditorPrefs.HasKey(PrefCrossLanguageRung))
                return Mathf.Clamp(EditorPrefs.GetInt(PrefCrossLanguageRung), 0, LanguageSpanLadder.Rungs.Count - 1);

            if (!EditorPrefs.HasKey(PrefCrossLanguageLegacyTier))
                return LanguageSpanLadder.DefaultRung;

            int rung = EditorPrefs.GetInt(PrefCrossLanguageLegacyTier) == (int)LanguageSpanTier.Phrase
                ? LanguageSpanLadder.PhraseRung
                : LanguageSpanLadder.ClauseRung;
            EditorPrefs.SetInt(PrefCrossLanguageRung, rung);
            EditorPrefs.DeleteKey(PrefCrossLanguageLegacyTier);
            return rung;
        }
    }
}
#endif
