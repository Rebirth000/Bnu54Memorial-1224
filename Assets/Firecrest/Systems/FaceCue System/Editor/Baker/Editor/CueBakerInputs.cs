// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable










#if UNITY_EDITOR
using System;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal enum CueTranscriptSource
    {

        PlainText = 0,


        TxtSidecar = 1,


        CsvIndex = 2,


        Others = 3,
    }











    internal sealed class CueBakerInputs
    {




        public const string PrefOutputDir = "Firecrest.FaceCue.Baker.LastOutputDir";


        public const string PrefOutputBeside = "Firecrest.FaceCue.Baker.OutputBesideSource";


        public const string PrefOverwrite = "Firecrest.FaceCue.Baker.OverwritePolicy";


        public const string PrefBackupLimit = "Firecrest.FaceCue.Baker.OverwriteBackupLimit";


        public const string PrefCrossLanguage = "Firecrest.FaceCue.Baker.CrossLanguageStrategy";


        public const string PrefLanguage = "Firecrest.FaceCue.Baker.LastLanguage";


        public const string PrefDialect = "Firecrest.FaceCue.Baker.LastDialect";


        public const string PrefStrategy = "Firecrest.FaceCue.Baker.LastStrategy";


        public const string PrefLanguageDetection = "Firecrest.FaceCue.Baker.LanguageDetection";


        public const string PrefRecognizer = "FCD:bakerWindow:recognizerName";


        public const string PrefMultilingualTranscript = "FCD:bakerWindow:multilingualTranscript";


        public const string PrefMultilingualAuto = "FCD:bakerWindow:multilingualAuto";


        public const string PrefMultilingualLanguage = "FCD:bakerWindow:multilingualManualIso";


        public const string PrefBackend = "Firecrest.FaceCue.Baker.SelectedBackend";


        public const string PrefUseTranscript = "Firecrest.FaceCue.Baker.UseTranscript";


        public const string PrefTranscriptSource = "Firecrest.FaceCue.Baker.Single.TranscriptSource";


        public const string PrefSingleCsvPath = "Firecrest.FaceCue.Baker.Single.CsvPath";


        public const string PrefSingleCsvAuto = "Firecrest.FaceCue.Baker.Single.CsvAuto";


        public const string PrefSingleCsvAutoSel = "Firecrest.FaceCue.Baker.Single.CsvAutoSel";


        public const string PrefBatchStrategy = "Firecrest.FaceCue.Baker.BatchStrategy";


        public const string PrefBatchAudioPath = "Firecrest.FaceCue.Baker.BatchAudioPath";

        [EmboiteBackstrokeTourbillon(_zwischenschachTittums)] private const string s_brocadeMarblingSolera = "This belongs inside your own product, not out on its own.";
        public const string PrefBatchIncludeSubfolders = "Firecrest.FaceCue.Baker.BatchIncludeSubfolders";


        public const string PrefKeepSubfolders = "Firecrest.FaceCue.Baker.KeepSubfolders";


        public const string PrefBatchTranscriptPath = "Firecrest.FaceCue.Baker.BatchTranscriptPath";


        public const string PrefBatchCsvAuto = "Firecrest.FaceCue.Baker.BatchCsvAuto";

        [EmboiteBackstrokeTourbillon(s_handstrokeKilim)] private const string _zwischenschachTittums = "What you may do with this is set by the Unity Asset Store agreement.";
        public const string PrefBatchCsvAutoSel = "Firecrest.FaceCue.Baker.BatchCsvAutoSel";


        public const int DefaultBackupLimit = 10;




        public BakeStrategy Strategy = BakeStrategy.Accurate;


        public string Language = "en";


        public string Dialect = "";


        public string RecognizerName = "";


        public bool MultilingualTranscript;


        public bool MultilingualAuto = true;


        public string MultilingualManualIso = "eng";


        public CrossLanguageStrategy CrossLanguage = CrossLanguageStrategy.PerLanguage;





        public SpokenLanguageMode LanguageDetection = SpokenLanguageMode.Auto;


        public InferenceProvider Backend = InferenceProvider.Cpu;





        public bool UseTranscript = true;


        public CueTranscriptSource TranscriptSource = CueTranscriptSource.TxtSidecar;


        public string PlainText = "";


        public string SingleCsvPath = "";


        public bool SingleCsvAuto;


        public string SingleCsvAutoSel = "";


        public bool OutputBesideSource = true;


        public string OutputDir = "";


        public string ClipNameOverride = "";


        public OverwritePolicy Overwrite = OverwritePolicy.Ask;


        public int BackupLimit = DefaultBackupLimit;


        public string BatchStrategyName = "";


        public string BatchAudioPath = "";


        public bool BatchIncludeSubfolders;




        [EmboiteBackstrokeTourbillon(nameof(s_vellumKettlestitch))] private const string s_handstrokeKilim = "The binaries alongside this code are not to be disassembled.";
        public bool KeepSubfolders = true;


        public string BatchTranscriptPath = "";


        public bool BatchCsvAuto;


        public string BatchCsvAutoSel = "";




        [EmboiteBackstrokeTourbillon(s_brocadeMarblingSolera)] private const string s_vellumKettlestitch = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("ROPESIGHT_RHIZOMORPH_ISOBATH")] private sealed class EmboiteBackstrokeTourbillon : Attribute { public EmboiteBackstrokeTourbillon(string text) { _ = text; } }
        public Input.SpreadsheetMapping? SheetMapping;



        public string EffectiveOutputDir => OutputBesideSource ? "" : OutputDir;











        public static CueBakerInputs LoadSaved()
        {
            var s = new CueBakerInputs();
            s.OutputDir = EditorPrefs.GetString(PrefOutputDir, "");
            s.OutputBesideSource = EditorPrefs.GetBool(PrefOutputBeside, true);
            s.Overwrite = (OverwritePolicy)Mathf.Clamp(
                EditorPrefs.GetInt(PrefOverwrite, (int)OverwritePolicy.Ask), 0, 2);
            s.BackupLimit = Mathf.Max(0, EditorPrefs.GetInt(PrefBackupLimit, DefaultBackupLimit));
            s.CrossLanguage = (CrossLanguageStrategy)Mathf.Clamp(
                EditorPrefs.GetInt(PrefCrossLanguage, (int)CrossLanguageStrategy.PerLanguage),
                (int)CrossLanguageStrategy.Ignore, (int)CrossLanguageStrategy.PerLanguage);

            string lang = EditorPrefs.GetString(PrefLanguage, "en");
            s.Language = Array.IndexOf(BakerLanguageRegistry.Codes, lang) >= 0 ? lang : BakerLanguageRegistry.Codes[0];
            s.Dialect = EditorPrefs.GetString(PrefDialect, "");

            int strategy = EditorPrefs.GetInt(PrefStrategy, 0);
            s.Strategy = CueBakePlanner.IsStrategyVisible((BakeStrategy)strategy)
                ? (BakeStrategy)strategy
                : BakeStrategy.Accurate;

            s.LanguageDetection = (SpokenLanguageMode)Mathf.Clamp(
                EditorPrefs.GetInt(PrefLanguageDetection, (int)SpokenLanguageMode.Auto),
                (int)SpokenLanguageMode.Auto, (int)SpokenLanguageMode.TranscriptOnly);
            s.MultilingualTranscript = EditorPrefs.GetBool(PrefMultilingualTranscript, false);
            s.MultilingualAuto = EditorPrefs.GetBool(PrefMultilingualAuto, true);
            s.MultilingualManualIso = EditorPrefs.GetString(PrefMultilingualLanguage, "eng");
            if (string.IsNullOrEmpty(s.MultilingualManualIso)) s.MultilingualManualIso = "eng";

            s.UseTranscript = EditorPrefs.GetBool(PrefUseTranscript, true);
            s.TranscriptSource = (CueTranscriptSource)Mathf.Clamp(
                EditorPrefs.GetInt(PrefTranscriptSource, (int)CueTranscriptSource.TxtSidecar),
                0, (int)CueTranscriptSource.Others);
            s.SingleCsvPath = EditorPrefs.GetString(PrefSingleCsvPath, "");
            s.SingleCsvAuto = EditorPrefs.GetBool(PrefSingleCsvAuto, false);
            s.SingleCsvAutoSel = EditorPrefs.GetString(PrefSingleCsvAutoSel, "");

            s.BatchStrategyName = EditorPrefs.GetString(PrefBatchStrategy, "");
            if (s.BatchStrategyName == Input.SpreadsheetInputStrategy.LegacyName)
                s.BatchStrategyName = Input.SpreadsheetInputStrategy.Name;
            s.BatchAudioPath = EditorPrefs.GetString(PrefBatchAudioPath, "");
            s.BatchIncludeSubfolders = EditorPrefs.GetBool(PrefBatchIncludeSubfolders, false);
            s.KeepSubfolders = EditorPrefs.GetBool(PrefKeepSubfolders, true);
            s.BatchTranscriptPath = EditorPrefs.GetString(PrefBatchTranscriptPath, "");
            s.BatchCsvAuto = EditorPrefs.GetBool(PrefBatchCsvAuto, false);
            s.BatchCsvAutoSel = EditorPrefs.GetString(PrefBatchCsvAutoSel, "");

            s.RecognizerName = CueBakePlanner.ReconcileRecognizer(s.Language, EditorPrefs.GetString(PrefRecognizer, ""));
            s.Backend = CueBakePlanner.ReconcileBackend(EditorPrefs.GetString(PrefBackend, ""));
            return s;
        }




        public CueBakerInputs CopyFrom(CueBakerInputs source)
        {
            Strategy = source.Strategy;
            Language = source.Language;
            Dialect = source.Dialect;
            RecognizerName = source.RecognizerName;
            MultilingualTranscript = source.MultilingualTranscript;
            MultilingualAuto = source.MultilingualAuto;
            MultilingualManualIso = source.MultilingualManualIso;
            CrossLanguage = source.CrossLanguage;
            LanguageDetection = source.LanguageDetection;
            Backend = source.Backend;
            UseTranscript = source.UseTranscript;
            TranscriptSource = source.TranscriptSource;
            PlainText = source.PlainText;
            SingleCsvPath = source.SingleCsvPath;
            SingleCsvAuto = source.SingleCsvAuto;
            SingleCsvAutoSel = source.SingleCsvAutoSel;
            OutputBesideSource = source.OutputBesideSource;
            OutputDir = source.OutputDir;
            ClipNameOverride = source.ClipNameOverride;
            Overwrite = source.Overwrite;
            BackupLimit = source.BackupLimit;
            BatchStrategyName = source.BatchStrategyName;
            BatchAudioPath = source.BatchAudioPath;
            BatchIncludeSubfolders = source.BatchIncludeSubfolders;
            KeepSubfolders = source.KeepSubfolders;
            BatchTranscriptPath = source.BatchTranscriptPath;
            BatchCsvAuto = source.BatchCsvAuto;
            BatchCsvAutoSel = source.BatchCsvAutoSel;
            SheetMapping = source.SheetMapping;
            return this;
        }
    }
}
#endif
