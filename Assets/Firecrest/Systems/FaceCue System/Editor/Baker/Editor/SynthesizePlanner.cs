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

using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Audio;
using Firecrest.Systems.FaceCue.Sentis.Configuration;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Manifest;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{



    internal sealed class SynthesizedLine
    {

        public float[] Wav = Array.Empty<float>();


        public int SampleRate = TtsAudioGenerator.OutputSampleRate;


        public bool Restored;


        public string Language = "";

        [RigelMoyogiQuiffTatting(nameof(kPurlBallotadeEnceladus))] private const string kGlissadeEchinus = "Offering these files as a product of their own is outside the licence.";
        public string VoiceName = "";


        public int Seed;

        [RigelMoyogiQuiffTatting(kGlissadeEchinus)] private const string kPurlBallotadeEnceladus = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("HOKIDACHI_ARABESQUE_ESCAPEMENT")] private sealed class RigelMoyogiQuiffTatting : Attribute { public RigelMoyogiQuiffTatting(string text) { _ = text; } }
        public IReadOnlyList<CoachedStretch> Stretches = Array.Empty<CoachedStretch>();


        public float Seconds => Wav.Length / (float)SampleRate;
    }


    internal enum SingleLineProblem
    {

        None = 0,


        NoTxtFile = 1,


        NoCsvFile = 2,


        NoClipId = 3,


        NoCsvRow = 4,


        NoText = 5,
    }





    internal static class SynthesizePlanner
    {











        public static SingleLineProblem ResolveSingleLine(SynthesizeInputs inputs, out string text, out string baseId)
        {
            text = "";
            baseId = "";
            switch (inputs.SingleSource)
            {
                case SynthesizeInputs.SourceTxt:
                {
                    string path = TtsEditorPaths.ToAbsoluteUnderProject(inputs.SingleTxt);
                    if (string.IsNullOrEmpty(inputs.SingleTxt) || !File.Exists(path)) return SingleLineProblem.NoTxtFile;
                    text = File.ReadAllText(path, System.Text.Encoding.UTF8).Trim();
                    baseId = Path.GetFileNameWithoutExtension(path);
                    break;
                }
                case SynthesizeInputs.SourceCsv:
                {
                    string path = TtsEditorPaths.ToAbsoluteUnderProject(inputs.SingleCsv);
                    if (string.IsNullOrEmpty(inputs.SingleCsv) || !File.Exists(path)) return SingleLineProblem.NoCsvFile;
                    if (string.IsNullOrWhiteSpace(inputs.SingleClipId)) return SingleLineProblem.NoClipId;
                    SpreadsheetLines? lines = SpreadsheetCache.Read(path, inputs.SheetMapping, out _);
                    if (lines != null && lines.TryGetLine(inputs.SingleClipId, out SpreadsheetLine line))
                        text = line.Text.Trim();
                    if (string.IsNullOrWhiteSpace(text)) return SingleLineProblem.NoCsvRow;
                    baseId = TtsEditorPaths.SanitizeFileName(inputs.SingleClipId);
                    break;
                }
                default:
                    if (string.IsNullOrWhiteSpace(inputs.Text)) return SingleLineProblem.NoText;
                    text = inputs.Text;
                    baseId = TtsEditorPaths.SlugFromText(inputs.Text);
                    break;
            }


            if (!string.IsNullOrWhiteSpace(inputs.SingleName))
                baseId = TtsEditorPaths.SanitizeFileName(inputs.SingleName);
            return SingleLineProblem.None;
        }









        public static bool BesideAvailable(SynthesizeInputs inputs) =>
            inputs.Batch || inputs.SingleSource != SynthesizeInputs.SourcePlainText;




        public static bool WritesBeside(SynthesizeInputs inputs) => inputs.OutputBeside && BesideAvailable(inputs);




        public static string SourceDir(SynthesizeInputs inputs)
        {
            string path = inputs.Batch
                ? (inputs.BatchFromCsv ? inputs.BatchCsv : inputs.BatchTextFolder)
                : (inputs.SingleSource == SynthesizeInputs.SourceCsv ? inputs.SingleCsv : inputs.SingleTxt);
            if (string.IsNullOrEmpty(path)) return "";


            bool isFolder = inputs.Batch && !inputs.BatchFromCsv;
            return isFolder
                ? TtsEditorPaths.ToAbsoluteUnderProject(path)
                : TtsEditorPaths.ParentFolder(path);
        }







        public static string OutputDir(SynthesizeInputs inputs)
        {
            if (WritesBeside(inputs))
            {
                string dir = SourceDir(inputs);
                if (!string.IsNullOrEmpty(dir)) return dir;
            }
            return TtsEditorPaths.ToAbsoluteUnderProject(inputs.AudioExportFolder);
        }




        public static bool ReadsAndWritesInPlace(SynthesizeInputs inputs) => inputs.BatchFromCsv || WritesBeside(inputs);




        public static bool ReadsSubfolders(SynthesizeInputs inputs) =>
            inputs.Batch && !inputs.BatchFromCsv && inputs.IncludeSubfolders;


        private static string OutputFolderFor(SynthesizeInputs inputs, string txt, string textFolder, string outDir) =>
            FolderListing.OutputFolderFor(txt, textFolder, outDir, ReadsSubfolders(inputs) && inputs.KeepSubfolders);


        private static string WavPathFor(SynthesizeInputs inputs, string txt, string textFolder, string outDir) =>
            Path.Combine(WritesBeside(inputs) ? Path.GetDirectoryName(txt) ?? outDir : OutputFolderFor(inputs, txt, textFolder, outDir),
                Path.GetFileNameWithoutExtension(txt) + ".wav");

        [SteekLehr(VolvaParisonPincurl)] private const string _tourbillonFianchettoMarblingToponym = "Using this to train machine learning is not permitted unless the author agrees.";


        [SteekLehr(nameof(s_chokkanTriglyphLoxodrome))] private const string VolvaParisonPincurl = "This notice is to be left where it is.";
        public static FolderListing ListText(SynthesizeInputs inputs, string textFolder) =>
            FolderListing.List(textFolder, ReadsSubfolders(inputs), FolderListing.TextExtensions, oneFilePerName: false);










        public static ClipConflicts.Result TextFileCheck(SynthesizeInputs inputs, FolderListing listing, string outDir) =>
            ClipConflicts.ByOutput(listing.Files, txt => WavPathFor(inputs, txt, listing.Root, outDir));






        public static ClipConflicts.Result TextFileCheck(SynthesizeInputs inputs, string textFolder, string outDir) =>
            TextFileCheck(inputs, ListText(inputs, textFolder), outDir);




        public static bool WritesAllInOneFolder(SynthesizeInputs inputs) =>
            !WritesBeside(inputs) && ReadsSubfolders(inputs) && !inputs.KeepSubfolders;


        private static IReadOnlyList<string> TextFiles(SynthesizeInputs inputs, string textFolder, string outDir)
        {
            FolderListing listing = ListText(inputs, textFolder);
            return ClipConflicts.KeptFiles(listing.Files, TextFileCheck(inputs, listing, outDir));
        }







        public static int CountCollisions(SynthesizeInputs inputs, string outDir, string? csvPath, string textFolder)
        {
            if (!ReadsAndWritesInPlace(inputs)) return CountTxtFolderCollisions(inputs, textFolder, outDir);
            var mode = inputs.BatchFromCsv ? TranscriptGenerateMode.CsvIndex : TranscriptGenerateMode.TxtSidecar;
            return Directory.Exists(outDir)
                ? TtsAudioGenerator.CountExisting(outDir, mode, csvPath, ReadsSubfolders(inputs), inputs.SheetMapping)
                : 0;
        }






        public static int CountTxtFolderCollisions(SynthesizeInputs inputs, string textFolder, string outDir)
        {
            if (!Directory.Exists(textFolder)) return 0;
            int n = 0;
            foreach (string txt in TextFiles(inputs, textFolder, outDir))
            {
                string wav = Path.Combine(OutputFolderFor(inputs, txt, textFolder, outDir), Path.GetFileNameWithoutExtension(txt) + ".wav");
                if (File.Exists(wav)) n++;
            }
            return n;
        }






        public static string RunLanguage(SynthesizeInputs inputs) => inputs.LanguageAuto ? "" : inputs.LanguageCode;








        public static TtsSynthSession Session(SynthesizeInputs inputs, ManifestFetcherModelAssetResolver manifest) =>
            TtsAudioGenerator.GetSession(manifest, inputs.Provider);














        public static (Conditionals voice, string voiceName, TtsVoiceInfo info) ResolveVoice(
            SynthesizeInputs inputs, TtsSynthSession session, bool throwOnUnreadable)
        {
            List<TtsVoiceCatalog.VoiceEntry> entries = TtsVoiceCatalog.Enumerate(inputs.VoicesFolder);
            string? path = TtsVoiceCatalog.ResolvePath(inputs.VoiceLabel, entries, inputs.CustomVoicePath);
            if (path is not { Length: > 0 }) return (session.Voice, "builtin", TtsVoiceInfo.BuiltIn);
            try
            {
                Conditionals voice = TtsVoiceStore.Load(path, out TtsVoiceInfo info);
                return (voice, Path.GetFileNameWithoutExtension(path), info);
            }
            catch (Exception e)
            {
                if (throwOnUnreadable)
                    throw new InvalidOperationException(
                        $"The voice file at {path} could not be read, so nothing was synthesized. Make the voice again " +
                        "in Create Voice if the file is damaged. The reader reported: " + e.Message, e);
                FaceCueConsole.Warning(
                    "Voice " + FaceCueConsole.Value(Path.GetFileNameWithoutExtension(path)) + " Could Not Be Loaded.",
                    "The voice file could not be read, so the built-in voice is used instead. Pick the voice again, or " +
                    "make it again if the file is damaged. The reader reported: " + FaceCueConsole.Value(e.Message),
                    null);
                return (session.Voice, "builtin", TtsVoiceInfo.BuiltIn);
            }
        }




        [SteekLehr(LuftKokedamaEndpaper)] private const string s_chokkanTriglyphLoxodrome = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("BALLOTADE_HYPERON_QUIRE")] private sealed class SteekLehr : Attribute { public SteekLehr(string text) { _ = text; } }








        public static SynthesizedLine SynthesizeLine(SynthesizeInputs inputs, string text, string label,
            ManifestFetcherModelAssetResolver manifest, bool throwOnUnreadableVoice)
        {
            TtsSynthSession session = Session(inputs, manifest);
            (Conditionals voice, string voiceName, TtsVoiceInfo voiceInfo) = ResolveVoice(inputs, session, throwOnUnreadableVoice);

            PreparedTtsText prepared = TtsAudioGenerator.PrepareText(
                RunLanguage(inputs), text, out string resolvedLang, PipelineSettingsFile.Read());
            var options = new T3Sampler.Options { Seed = inputs.Seed };
            TtsDeliverySettings.Apply(options);
            Conditionals character = TtsDeliverySettings.ResolveVoice(voice);
            CoachedLine line = TtsAudioGenerator.SynthesizeCoached(session, prepared,
                character, options, resolvedLang,
                TtsLanguageCoachSettings.BuildSetup(voiceInfo, manifest, inputs.CoachMode, inputs.CoachLevel),
                TtsAudioGenerator.CoachConverter(manifest, character, inputs.Seed, inputs.Provider),
                label, manifest, inputs.Provider);
            float[] wav = line.Audio;

            int rate = TtsAudioGenerator.OutputSampleRate;
            SpeechRestorer? restorer = TtsAudioGenerator.LineRestorer(manifest, inputs.Provider);
            if (restorer != null)
            {
                wav = restorer.Restore(wav, rate);
                rate = TtsAudioGenerator.RestoredSampleRate;
            }
            wav = TtsSilenceSettings.Apply(wav, rate);

            return new SynthesizedLine
            {
                Wav = wav,
                SampleRate = rate,
                Restored = restorer != null,
                Language = resolvedLang,
                VoiceName = voiceName,
                Seed = inputs.Seed,
                Stretches = line.Stretches,
            };
        }






        public static string WriteLine(SynthesizedLine line, string outDir, string clipId)
        {
            Directory.CreateDirectory(outDir);
            string outPath = Path.Combine(outDir, clipId + ".wav");
            TtsAudioGenerator.SaveWav(outPath, line.Wav, line.Language, line.Seed, line.VoiceName, line.SampleRate,
                line.Stretches, line.Restored);
            return outPath;
        }

        [SteekLehr(_tourbillonFianchettoMarblingToponym)] private const string LuftKokedamaEndpaper = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";












        public static TtsAudioGenerateResult SynthesizeFolder(SynthesizeInputs inputs, string outDir, string? csvPath,
            string textFolder, bool overwrite, ManifestFetcherModelAssetResolver manifest,
            Func<int, int, bool>? onProgress)
        {
            Directory.CreateDirectory(outDir);
            TtsSynthSession session = Session(inputs, manifest);
            (Conditionals voice, string voiceName, TtsVoiceInfo voiceInfo) = ResolveVoice(inputs, session, false);
            string language = RunLanguage(inputs);
            SpeechRestorer? restorer = TtsAudioGenerator.LineRestorer(manifest, inputs.Provider);
            LanguageCoachSetup coaching = TtsLanguageCoachSettings.BuildSetup(
                voiceInfo, manifest, inputs.CoachMode, inputs.CoachLevel);
            Func<float[], float[]> convert = TtsAudioGenerator.CoachConverter(
                manifest, TtsDeliverySettings.ResolveVoice(voice), inputs.Seed, inputs.Provider);

            if (ReadsAndWritesInPlace(inputs))
            {

                var mode = inputs.BatchFromCsv ? TranscriptGenerateMode.CsvIndex : TranscriptGenerateMode.TxtSidecar;
                return TtsAudioGenerator.GenerateMissing(
                    session, outDir, mode, language, csvPath, inputs.Seed, voice, voiceName, onProgress,
                    overwrite, restorer, manifest, inputs.Provider,
                    PipelineSettingsFile.Read(), coaching, convert, ReadsSubfolders(inputs), inputs.SheetMapping);
            }

            return TxtFolderToOutput(inputs, session, textFolder, outDir, language, voice, voiceName,
                overwrite, restorer, manifest, coaching, convert, onProgress);
        }


        private static TtsAudioGenerateResult TxtFolderToOutput(SynthesizeInputs inputs, TtsSynthSession session,
            string textFolder, string outDir, string language, Conditionals voice, string voiceName, bool overwrite,
            SpeechRestorer? restorer, ManifestFetcherModelAssetResolver manifest,
            LanguageCoachSetup coaching, Func<float[], float[]> convertToCharacter, Func<int, int, bool>? onProgress)
        {
            var result = new TtsAudioGenerateResult();
            IReadOnlyList<string> txts = TextFiles(inputs, textFolder, outDir);
            for (int i = 0; i < txts.Count; i++)
            {
                string clipId = Path.GetFileNameWithoutExtension(txts[i]);
                if (!TryReadLine(txts[i], out string text)) continue;
                string lineDir = OutputFolderFor(inputs, txts[i], textFolder, outDir);
                string wavPath = Path.Combine(lineDir, clipId + ".wav");
                if (!overwrite && File.Exists(wavPath)) continue;
                result.Missing++;
                if (onProgress != null && onProgress(i + 1, txts.Count))
                { result.Cancelled = true; break; }
                try
                {
                    Directory.CreateDirectory(lineDir);
                    (_, CoachedLine line) = TtsAudioGenerator.GenerateForClipCoached(session, lineDir, clipId, text,
                        language, inputs.Seed, voice, voiceName, restorer, manifest, inputs.Provider,
                        PipelineSettingsFile.Read(), coaching, convertToCharacter);
                    TtsAudioGenerator.Tally(result.CoachPaths, line);
                    result.WrittenIds.Add(clipId);
                    result.WrittenFiles.Add(wavPath);
                }
                catch (Exception e)
                {
                    result.FailedClips.Add((clipId, wavPath, $"error:{e.GetType().Name}"));
                    FaceCueConsole.Warning(
                        "Line " + FaceCueConsole.Value(clipId) + " Not Synthesized.",
                        "An error stopped the voice on this line, so it has no audio. The batch goes on with the next " +
                        "line. The error said: " + FaceCueConsole.Value(e.Message),
                        null);
                }
            }
            result.Written = result.WrittenIds.Count;
            result.Failed = result.FailedClips.Count;
            return result;
        }









        public static List<string> Lines(SynthesizeInputs inputs, string outDir, string? csvPath, string textFolder)
        {
            List<(string Name, string WavPath)> outputs = LineOutputs(inputs, outDir, csvPath, textFolder);
            var names = new List<string>(outputs.Count);
            foreach ((string name, _) in outputs) names.Add(name);
            return names;
        }










        public static List<(string Name, string WavPath)> LineOutputs(SynthesizeInputs inputs, string outDir, string? csvPath,
            string textFolder)
        {
            var outputs = new List<(string, string)>();
            if (ReadsAndWritesInPlace(inputs))
            {
                if (!Directory.Exists(outDir)) return outputs;
                var mode = inputs.BatchFromCsv ? TranscriptGenerateMode.CsvIndex : TranscriptGenerateMode.TxtSidecar;
                foreach ((string clipId, _, _, string folder) in TtsAudioGenerator.FindMissingIn(outDir, mode, csvPath,
                             overwrite: true, ReadsSubfolders(inputs), inputs.SheetMapping))
                    outputs.Add((clipId, Path.Combine(folder, clipId + ".wav")));
                return outputs;
            }

            if (!Directory.Exists(textFolder)) return outputs;
            foreach (string txt in TextFiles(inputs, textFolder, outDir))
            {
                if (!TryReadLine(txt, out _)) continue;
                string name = Path.GetFileNameWithoutExtension(txt);
                outputs.Add((name, Path.Combine(OutputFolderFor(inputs, txt, textFolder, outDir), name + ".wav")));
            }
            return outputs;
        }


        private static bool TryReadLine(string txtPath, out string text)
        {
            try { text = File.ReadAllText(txtPath, System.Text.Encoding.UTF8).Trim(); }
            catch { text = ""; return false; }
            return !string.IsNullOrWhiteSpace(text);
        }
    }
}
#endif
