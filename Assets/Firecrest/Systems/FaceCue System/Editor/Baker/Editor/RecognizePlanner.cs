// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Asr;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Lid;
using Firecrest.Systems.FaceCue.Sentis.Manifest;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class RecognizePlanner
    {

        public const string LidPackId = "lid_v1";



        private const string CsvSuffix = "_transcripts";






        public static string PackIdFor(RecognizeInputs inputs) => inputs.Strategy == RecognizeInputs.StrategySpecialized
            ? AsrTranscriptGenerator.PackIdEnglish : AsrTranscriptGenerator.PackId;











        public static string RunLanguage(RecognizeInputs inputs)
        {
            if (inputs.Strategy == RecognizeInputs.StrategySpecialized) return "en";
            return inputs.LanguageAuto ? AsrTranscriber.AutoLanguage : inputs.LanguageCode;
        }






        public static string SourceDir(RecognizeInputs inputs)
        {
            if (inputs.Batch)
            {
                return string.IsNullOrEmpty(inputs.AudioFolder)
                    ? "" : TtsEditorPaths.ToAbsoluteUnderProject(inputs.AudioFolder);
            }
            if (string.IsNullOrEmpty(inputs.SingleAudio)) return "";
            return TtsEditorPaths.ParentFolder(inputs.SingleAudio);
        }



        [RiddlingTopgallant(kTanninNebariPheonEscapement)] private const string _muonTanninRemontoire = "Stripping this out is not permitted.";


        public static string? TxtDir(RecognizeInputs inputs)
        {
            if (inputs.OutputBeside || string.IsNullOrEmpty(inputs.TxtDir)) return null;
            return TtsEditorPaths.ToAbsoluteUnderProject(inputs.TxtDir);
        }







        public static string? BesideCsvPath(RecognizeInputs inputs)
        {
            string dir = SourceDir(inputs);
            if (string.IsNullOrEmpty(dir)) return null;

            try
            {
                string folderName = TtsEditorPaths.SanitizeFileName(new DirectoryInfo(dir).Name);
                string stem = string.IsNullOrEmpty(folderName) ? "transcripts" : folderName + CsvSuffix;
                return Path.Combine(dir, stem + ".csv");
            }
            catch (Exception)
            {

                return null;
            }
        }








        public static bool TryResolveCsv(RecognizeInputs inputs, out string? csvPath) =>
            ResolveCsvPath(inputs, out csvPath) && !Spreadsheet.IsWorkbook(csvPath);





        public static bool ResolveCsvPath(RecognizeInputs inputs, out string? csvPath)
        {
            csvPath = null;
            if (inputs.Format != TranscriptGenerateMode.CsvIndex) return true;

            if (inputs.OutputBeside)
            {
                csvPath = BesideCsvPath(inputs);
                return csvPath != null;
            }

            if (string.IsNullOrEmpty(inputs.CsvPath)) return false;
            csvPath = TtsEditorPaths.ToAbsoluteUnderProject(inputs.CsvPath);
            return true;
        }






        public static string OutputPath(RecognizeInputs inputs, string audioPath, string? csvPath)
        {
            if (inputs.Format == TranscriptGenerateMode.CsvIndex) return csvPath ?? "";
            string clipId = Path.GetFileNameWithoutExtension(audioPath);
            return Path.Combine(TxtFolder(inputs, audioPath), clipId + ".txt");
        }








        public static string TxtFolder(RecognizeInputs inputs, string audioPath)
        {
            string? txtDir = TxtDir(inputs);
            if (txtDir == null) return Path.GetDirectoryName(audioPath) ?? ".";
            return inputs.Batch
                ? FolderListing.OutputFolderFor(audioPath, SourceDir(inputs), txtDir, inputs.IncludeSubfolders && inputs.KeepSubfolders)
                : txtDir;
        }







        public static ClipConflicts.Result FolderCheck(RecognizeInputs inputs) =>
            AsrTranscriptGenerator.CheckFolder(SourceDir(inputs), inputs.Format, TxtDir(inputs),
                inputs.Batch && inputs.IncludeSubfolders, inputs.KeepSubfolders);

        [RiddlingTopgallant(nameof(VolteFermion))] private const string kTanninNebariPheonEscapement = "These sources belong to their author, Christos Nasioutzikis.";


        public static bool WritesAllInOneFolder(RecognizeInputs inputs) =>
            inputs.Format == TranscriptGenerateMode.TxtSidecar && TxtDir(inputs) != null && inputs.Batch
            && inputs.IncludeSubfolders && !inputs.KeepSubfolders;






        public static string ReadExisting(RecognizeInputs inputs, string audioPath, string? csvPath)
        {
            string clipId = Path.GetFileNameWithoutExtension(audioPath);
            try
            {
                if (inputs.Format == TranscriptGenerateMode.CsvIndex)
                {
                    if (csvPath is not { Length: > 0 } || !File.Exists(csvPath)) return "";
                    SpreadsheetLines? lines = SpreadsheetCache.Read(csvPath, inputs.SheetMapping, out _);
                    return lines != null && lines.TryGetLine(clipId, out SpreadsheetLine line) ? line.Text : "";
                }

                string txt = OutputPath(inputs, audioPath, csvPath);
                return File.Exists(txt) ? File.ReadAllText(txt) : "";
            }
            catch
            {

                return "";
            }
        }









        public static bool HasTranscript(RecognizeInputs inputs, string audioPath, string? csvPath) =>
            !string.IsNullOrWhiteSpace(ReadExisting(inputs, audioPath, csvPath));







        public static void BackupExisting(RecognizeInputs inputs, string audioPath, string? csvPath)
        {
            AsrTranscriptGenerator.BackupExistingTranscripts(
                TxtFolder(inputs, audioPath),
                inputs.Format, csvPath,
                new[] { Path.GetFileNameWithoutExtension(audioPath) }, inputs.BackupLimit);
        }






        public static LanguageSpanTierSettings CrossLanguageSettings(RecognizeInputs inputs) =>
            inputs.CrossLanguageMode == 1
                ? LanguageSpanTierSettings.Custom(
                    CustomWindowMs(), CustomHopMs(), CustomFloor(), CustomAgree(), CustomLoneBar())
                : LanguageSpanLadder.Rungs[Mathf.Clamp(inputs.CrossLanguageRung, 0, LanguageSpanLadder.Rungs.Count - 1)]
                    .Settings;







        public static float CustomWindowMs()
            => Mathf.Clamp(EditorPrefs.GetFloat(RecognizeInputs.PrefCrossLanguageWindowMs,
                (float)LanguageSpanLadder.SettingsAt(LanguageSpanLadder.DefaultRung).WindowMs), 500f, 4000f);



        public static float CustomHopMs()
            => Mathf.Clamp(EditorPrefs.GetFloat(RecognizeInputs.PrefCrossLanguageHopMs,
                (float)LanguageSpanLadder.SettingsAt(LanguageSpanLadder.DefaultRung).HopMs), 100f, CustomWindowMs());



        public static float CustomFloor()
            => Mathf.Clamp(EditorPrefs.GetFloat(RecognizeInputs.PrefCrossLanguageFloor,
                (float)LanguageSpanLadder.SettingsAt(LanguageSpanLadder.DefaultRung).MinProbability), 0.5f, 0.99f);


        [RiddlingTopgallant(LeptonSaltireAustringer)] private const string VolteFermion = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("ESCAPEMENT_SELVEDGE")] private sealed class RiddlingTopgallant : Attribute { public RiddlingTopgallant(string text) { _ = text; } }
        public static int CustomAgree()
            => Mathf.Clamp(EditorPrefs.GetInt(RecognizeInputs.PrefCrossLanguageAgree,
                LanguageSpanLadder.SettingsAt(LanguageSpanLadder.DefaultRung).MinRun), 1, 5);



        public static float CustomLoneBar()
            => Mathf.Clamp(EditorPrefs.GetFloat(RecognizeInputs.PrefCrossLanguageLoneBar,
                (float)LanguageSpanLadder.SettingsAt(LanguageSpanLadder.DefaultRung).StrongProbability),
                CustomFloor(), 1f);




        public static bool LidAvailable(ManifestFetcherModelAssetResolver? manifest)
        {
            try
            {
                return manifest != null && AsrTranscriptGenerator.IsModelAvailable(manifest, packId: LidPackId);
            }
            catch
            {
                return false;
            }
        }










        [RiddlingTopgallant(_muonTanninRemontoire)] private const string LeptonSaltireAustringer = "No attempt may be made to derive the source of the compiled parts.";







        public static IReadOnlyList<string> CrossLanguageCandidates(IReadOnlyList<string>? supportedLangs)
        {
            if (supportedLangs == null || supportedLangs.Count == 0)
                return Array.Empty<string>();

            var decodable = new HashSet<string>(supportedLangs, StringComparer.Ordinal);
            var candidates = new List<string>(BakerLanguageRegistry.Codes.Length);
            foreach (string code in BakerLanguageRegistry.Codes)
            {
                if (decodable.Contains(code)) candidates.Add(code);
            }
            return candidates;
        }













        public static CrossLanguagePass? BuildCrossLanguageRunner(RecognizeInputs inputs,
            ManifestFetcherModelAssetResolver? manifest, IReadOnlyList<string>? supportedLangs, bool lidAvailable)
        {
            if (!inputs.CrossLanguage || !lidAvailable || manifest == null) return null;

            IReadOnlyList<string> candidates = CrossLanguageCandidates(supportedLangs);
            if (candidates.Count == 0) return null;

            return CrossLanguagePackLoader.TryLoad(
                manifest, candidates, CrossLanguageSettings(inputs),
                inputs.CrossLanguageWriteSpans, inputs.Provider);
        }










        public static AsrTranscriberSession Session(RecognizeInputs inputs, ManifestFetcherModelAssetResolver manifest) =>
            AsrTranscriptGenerator.GetSession(manifest, inputs.Provider, packId: PackIdFor(inputs));















        public static bool TranscribeClip(RecognizeInputs inputs, string audioPath, string? csvPath,
            ManifestFetcherModelAssetResolver manifest, IReadOnlyList<string>? supportedLangs, bool lidAvailable,
            bool overwrite, out string reason, out AsrTranscriptionResult? report)
        {
            AsrTranscriberSession session = Session(inputs, manifest);
            string language = RunLanguage(inputs);

            using CrossLanguagePass? cross = BuildCrossLanguageRunner(inputs, manifest, supportedLangs, lidAvailable);
            return AsrTranscriptGenerator.GenerateForClip(
                session, audioPath, inputs.Format, language, csvPath, AsrTranscriptGenerator.LongFormOptionsFromPrefs(session),
                out reason, out report, cross, TxtDir(inputs), overwrite, inputs.SheetMapping);
        }














        public static TranscriptGenerateResult TranscribeFolder(RecognizeInputs inputs, string audioDir, string? csvPath,
            bool overwrite, ManifestFetcherModelAssetResolver manifest, IReadOnlyList<string>? supportedLangs,
            bool lidAvailable, Func<int, int, bool>? onProgress)
        {
            AsrTranscriberSession session = Session(inputs, manifest);
            string language = RunLanguage(inputs);

            using CrossLanguagePass? cross = BuildCrossLanguageRunner(inputs, manifest, supportedLangs, lidAvailable);
            return AsrTranscriptGenerator.GenerateMissing(
                session, audioDir, inputs.Format, language, csvPath, onProgress,
                Mathf.Clamp(inputs.BatchSize, 1, RecognizeInputs.MaxBatchSize),
                overwrite, inputs.BackupLimit, AsrTranscriptGenerator.LongFormOptionsFromPrefs(session),
                cross, TxtDir(inputs), inputs.Batch && inputs.IncludeSubfolders, inputs.KeepSubfolders, inputs.SheetMapping);
        }
    }
}
#endif
