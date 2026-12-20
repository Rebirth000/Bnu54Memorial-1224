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
using System.Linq;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Manifest;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor
{
    public static partial class FaceCueBaking
    {
        private const string SpeechLogTag = "[FaceCue Speech Production Tools]";


        internal enum SynthesizeCall
        {
            Text = 0,
            File = 1,
            Batch = 2,
        }



        /// <summary>
        /// Transcribes one clip's speech and writes its transcript, as the Speech Production Tools' Recognize
        /// Speech tab does in Single mode.
        /// </summary>
        /// <param name="audioFilePath">The clip's audio file (wav, ogg, mp3 or flac), as a path under Assets/ or an absolute path.</param>
        /// <param name="existingFiles">What to do when the clip already has a transcript. <see cref="ExistingFiles.KeepAndIterate"/> reads as <see cref="ExistingFiles.Skip"/>.</param>
        /// <param name="options">Settings that override the tab's saved ones for this call. Null transcribes with the saved settings.</param>
        /// <returns>
        /// The outcome: <see cref="TranscribeStatus.Transcribed"/> with the transcript written, or
        /// <see cref="TranscribeStatus.KeptExisting"/> with the one already there. A clip with nothing usable to
        /// hear comes back as <see cref="TranscribeStatus.NoTranscript"/>, and one that could not be read as
        /// <see cref="TranscribeStatus.Failed"/>, each with the reason.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="audioFilePath"/> is null or empty, or an option is out of range or not accepted
        /// for a single clip.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the audio file is missing, the transcription model is not installed, the
        /// language is one the model does not transcribe, or a CSV index is needed and none is named. The message says
        /// what to change.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// The transcript is written where <see cref="TranscribeOptions.Output"/> or the tab says: a .txt beside the
        /// audio or in a folder, or a row in a CSV index. Recognition Polish and Cross-Language take the values the
        /// tab's settings pane has saved.
        /// </remarks>
        /// <example>
        /// <code>
        /// TranscribeResult result = FaceCueBaking.Transcribe(
        ///     "Assets/Audio/intro_01.wav", ExistingFiles.Skip,
        ///     new TranscribeOptions { Strategy = TranscribeStrategy.Multilingual("en") });
        /// Debug.Log(result.Text);
        /// </code>
        /// </example>
        public static TranscribeResult Transcribe(string audioFilePath, ExistingFiles existingFiles,
            TranscribeOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            if (string.IsNullOrWhiteSpace(audioFilePath))
                throw new ArgumentException("Name the audio file to transcribe.", nameof(audioFilePath));
            string audio = TtsEditorPaths.ToAbsoluteUnderProject(audioFilePath);
            if (!File.Exists(audio))
                throw new InvalidOperationException($"There is no audio file at {audio}, so nothing was transcribed.");

            RecognizeInputs inputs = ResolveRecognizeInputs(options, forFolder: false);
            inputs.Batch = false;
            inputs.SingleAudio = audio;
            ManifestFetcherModelAssetResolver manifest = Resolver.Manifest;
            IReadOnlyList<string> languages = RequireTranscriptionModel(inputs, manifest);
            string? csvPath = RequireTranscriptTarget(inputs);

            string transcriptPath = RecognizePlanner.OutputPath(inputs, audio, csvPath);
            bool replacing = false;
            if (RecognizePlanner.HasTranscript(inputs, audio, csvPath))
            {
                if (existingFiles != ExistingFiles.Overwrite)
                {
                    Debug.Log($"{SpeechLogTag} Skipped {Path.GetFileName(audio)}, it already has a transcript.");
                    return new TranscribeResult(audio, transcriptPath,
                        RecognizePlanner.ReadExisting(inputs, audio, csvPath).Trim(), TranscribeStatus.KeptExisting, "");
                }
                RecognizePlanner.BackupExisting(inputs, audio, csvPath);
                replacing = true;
            }

            bool written = RecognizePlanner.TranscribeClip(inputs, audio, csvPath, manifest, languages,
                RecognizePlanner.LidAvailable(manifest), replacing, out string reason, out _);
            RefreshAssets();
            if (!written)
                return new TranscribeResult(audio, transcriptPath, "", TranscribeStatusFor(reason),
                    ReasonMessage(reason, "this clip's transcription"));

            Debug.Log($"{SpeechLogTag} Wrote the transcript for {Path.GetFileName(audio)} to {transcriptPath}");
            return new TranscribeResult(audio, transcriptPath,
                RecognizePlanner.ReadExisting(inputs, audio, csvPath).Trim(), TranscribeStatus.Transcribed, "");
        }

        /// <summary>
        /// Transcribes every clip in a folder and writes the transcripts, as the Recognize Speech tab's Batch mode
        /// does.
        /// </summary>
        /// <param name="audioFolderPath">
        /// The folder holding the audio, as a path under Assets/ or an absolute path, with its subfolders when
        /// <see cref="TranscribeOptions.IncludeSubfolders"/> says so.
        /// </param>
        /// <param name="existingFiles">What to do with clips that already have a transcript. <see cref="ExistingFiles.KeepAndIterate"/> reads as <see cref="ExistingFiles.Skip"/>.</param>
        /// <param name="options">Settings that override the tab's saved ones for this call.</param>
        /// <returns>One result per audio file in the folder. Empty when the folder holds no audio.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="audioFolderPath"/> is null or empty, or an option is out of range.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the folder is missing, the transcription model is not installed, the language is
        /// one the model does not transcribe, or a CSV index is needed and none is named.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// Clips are decoded <see cref="TranscribeOptions.BatchSize"/> at a time, which on a graphics card is faster
        /// than transcribing them one by one. With Cross-Language on, each clip is read on its own. One clip's
        /// failure does not stop the rest, it is reported in its result.
        /// </remarks>
        /// <example>
        /// <code>
        /// foreach (TranscribeResult r in FaceCueBaking.TranscribeBatch("Assets/Audio/Chapter1", ExistingFiles.Skip))
        ///     if (r.Status == TranscribeStatus.NoTranscript) Debug.LogWarning(r);
        /// </code>
        /// </example>
        public static IReadOnlyList<TranscribeResult> TranscribeBatch(string audioFolderPath, ExistingFiles existingFiles,
            TranscribeOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            if (string.IsNullOrWhiteSpace(audioFolderPath))
                throw new ArgumentException("Name the folder of audio to transcribe.", nameof(audioFolderPath));
            string folder = TtsEditorPaths.ToAbsoluteUnderProject(audioFolderPath);
            if (!Directory.Exists(folder))
                throw new InvalidOperationException($"There is no folder at {folder}, so nothing was transcribed.");

            RecognizeInputs inputs = ResolveRecognizeInputs(options, forFolder: true);
            inputs.Batch = true;
            inputs.AudioFolder = folder;
            ClipConflicts.Result check = RecognizePlanner.FolderCheck(inputs);
            SettleConflicts(ConflictWords.Recognize, folder, check.Conflicts, options?.LeaveOutConflicts == true);
            ManifestFetcherModelAssetResolver manifest = Resolver.Manifest;
            IReadOnlyList<string> languages = RequireTranscriptionModel(inputs, manifest);
            string? csvPath = RequireTranscriptTarget(inputs);

            List<(string ClipId, string AudioPath)> clips = AsrTranscriptGenerator.FindMissing(
                folder, inputs.Format, csvPath, overwrite: true, RecognizePlanner.TxtDir(inputs), inputs.IncludeSubfolders,
                inputs.KeepSubfolders);
            var leftOutResults = new List<TranscribeResult>(check.ConflictFileCount);
            foreach (ClipConflict conflict in check.Conflicts)
                foreach (string path in conflict.Paths)
                    leftOutResults.Add(new TranscribeResult(path, "", "", TranscribeStatus.LeftOut,
                        ClipConflictText.ResultMessage(ConflictWords.Recognize, conflict)));
            if (clips.Count == 0) return leftOutResults;

            TranscriptGenerateResult run = RecognizePlanner.TranscribeFolder(inputs, folder, csvPath,
                existingFiles == ExistingFiles.Overwrite, manifest, languages, RecognizePlanner.LidAvailable(manifest),
                onProgress: null);
            RefreshAssets();


            var written = new HashSet<string>(run.WrittenFiles, StringComparer.OrdinalIgnoreCase);
            var leftOut = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach ((string _, string audioPath, string reason) in run.FallbackClips) leftOut[audioPath] = reason;

            var results = new List<TranscribeResult>(clips.Count);
            foreach ((string _, string audio) in clips.OrderBy(c => c.AudioPath, StringComparer.Ordinal))
            {
                string transcriptPath = RecognizePlanner.OutputPath(inputs, audio, csvPath);
                if (leftOut.TryGetValue(audio, out string reason))
                {
                    results.Add(new TranscribeResult(audio, transcriptPath, "", TranscribeStatusFor(reason),
                        ReasonMessage(reason, "this clip's transcription")));
                    continue;
                }
                string text = RecognizePlanner.ReadExisting(inputs, audio, csvPath).Trim();
                results.Add(new TranscribeResult(audio, transcriptPath, text,
                    written.Contains(audio) ? TranscribeStatus.Transcribed : TranscribeStatus.KeptExisting, ""));
            }
            Debug.Log($"{SpeechLogTag} Transcribed {run.Written} of the {clips.Count} clips in {folder}.");
            results.AddRange(leftOutResults);
            return results;
        }



        /// <summary>
        /// Speaks one line and writes it as a wav, as the Speech Production Tools' Synthesize Speech tab does in Single
        /// mode: a line given as text, the line in a .txt file, or the line in one row of a CSV index.
        /// </summary>
        /// <param name="line">The line, built with <see cref="SpeechLine.PlainText"/>, <see cref="SpeechLine.TxtFile"/> or <see cref="SpeechLine.Spreadsheet"/>.</param>
        /// <param name="existingFiles">
        /// What to do when a wav of the same name is already there. <see cref="ExistingFiles.KeepAndIterate"/> keeps it
        /// and writes the new line under a numbered name.
        /// </param>
        /// <param name="options">Settings that override the tab's saved ones for this call. Null synthesises with the saved settings.</param>
        /// <returns>
        /// The outcome: <see cref="SynthesizeStatus.Synthesized"/> with the wav written, or
        /// <see cref="SynthesizeStatus.KeptExisting"/> with the one already there.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="line"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when an option is empty or not accepted for the line, such as an output beside the source for a line
        /// given as text, an output into a file, or an output folder with a <see cref="SubfolderLayout"/>.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the line's file is missing or of the wrong kind, the CSV has no row with text for
        /// the clip id, the synthesis model is not installed or is an older release, Hebrew is asked for without its
        /// add-on, the voice or the language is not one the tab offers, or the voice file cannot be read. The message
        /// says what to change.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// The wav is named after the line's file name, or after its source: the first words of the text, the .txt
        /// file's name, or the clip id. A line read from a file is written beside it or into a folder, as
        /// <see cref="SynthesizeOptions.Output"/> or the tab's Output Beside Source decides, and a line given as text into
        /// the output folder. The tab's settings pane takes its saved values. A line spoken with Male Sample writes a
        /// console warning, since the sample voice is not meant for a finished game, unless the warning has been turned
        /// off in the Speech Production Tools. An exception from the synthesis itself is passed on, and no wav is written.
        /// </remarks>
        /// <example>
        /// <code>
        /// SynthesizeResult result = FaceCueBaking.Synthesize(
        ///     SpeechLine.PlainText("Keep the door closed until I come back.", fileName: "captain_door_01"),
        ///     ExistingFiles.Overwrite,
        ///     new SynthesizeOptions { Voice = "Captain #1" });
        /// Debug.Log(result.AudioPath);
        /// </code>
        /// </example>
        public static SynthesizeResult Synthesize(SpeechLine line, ExistingFiles existingFiles,
            SynthesizeOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            if (line == null) throw new ArgumentNullException(nameof(line));

            SynthesizeInputs inputs = ResolveSynthesizeInputs(options,
                line.Kind == SpeechLine.Source.PlainText ? SynthesizeCall.Text : SynthesizeCall.File);
            switch (line.Kind)
            {
                case SpeechLine.Source.PlainText:
                    inputs.SingleSource = SynthesizeInputs.SourcePlainText;
                    inputs.Text = line.Text;
                    break;
                case SpeechLine.Source.TxtFile:
                    inputs.SingleSource = SynthesizeInputs.SourceTxt;
                    inputs.SingleTxt = RequireLineFile(line.Path, ".txt", ".txt file");
                    break;
                default:
                    inputs.SingleSource = SynthesizeInputs.SourceCsv;
                    inputs.SingleCsv = RequireSpreadsheet(line.Path);
                    inputs.SingleClipId = line.ClipId;
                    inputs.SheetMapping = line.Mapping;
                    break;
            }
            if (line.FileName != null) inputs.SingleName = line.FileName;
            return SpeakSingleLine(inputs, existingFiles);
        }

        [GuillocheEponychiumChoropleth(nameof(EchinusStedmanFingerfehlerRenvers))] private const string _sommelierGanymedeHeddle = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("QUIFF_SCUPPER")] private sealed class GuillocheEponychiumChoropleth : Attribute { public GuillocheEponychiumChoropleth(string text) { _ = text; } }
        private static SynthesizeResult SpeakSingleLine(SynthesizeInputs inputs, ExistingFiles existingFiles)
        {
            inputs.Batch = false;
            ManifestFetcherModelAssetResolver manifest = Resolver.Manifest;
            RequireSynthesisModels(inputs, manifest);

            SingleLineProblem problem = SynthesizePlanner.ResolveSingleLine(inputs, out string text, out string baseId);
            if (problem == SingleLineProblem.NoCsvRow)
                throw new InvalidOperationException($"The spreadsheet has no line \"{inputs.SingleClipId}\" with text, so " +
                    "nothing was synthesised.");
            if (problem != SingleLineProblem.None || string.IsNullOrWhiteSpace(text))
                throw new InvalidOperationException("The source holds no text to speak, so nothing was synthesised.");

            string outDir = SynthesizePlanner.OutputDir(inputs);
            string clipId = baseId;
            string existing = Path.Combine(outDir, baseId + ".wav");
            if (File.Exists(existing))
            {
                if (existingFiles == ExistingFiles.Skip)
                {
                    Debug.Log($"{SpeechLogTag} Skipped {baseId}.wav, it is already in {outDir}.");
                    return new SynthesizeResult(baseId, existing, SynthesizeStatus.KeptExisting, "");
                }
                if (existingFiles == ExistingFiles.KeepAndIterate) clipId = TtsEditorPaths.UniqueClipId(outDir, baseId);
            }

            WarnIfSampleVoice(inputs);
            SynthesizedLine line = SynthesizePlanner.SynthesizeLine(inputs, text, baseId, manifest, throwOnUnreadableVoice: true);
            string path = SynthesizePlanner.WriteLine(line, outDir, clipId);
            RefreshAssets();
            Debug.Log(FormattableString.Invariant($"{SpeechLogTag} Synthesised {line.Seconds:0.0}s with '{line.VoiceName}' to {path}"));
            return new SynthesizeResult(clipId, path, SynthesizeStatus.Synthesized, "");
        }

        [GuillocheEponychiumChoropleth(TychoBewitNuppSissonne)] private const string EchinusStedmanFingerfehlerRenvers = "Licensed through the Unity Asset Store, under the terms set out there.";
        private static string RequireLineFile(string sourcePath, string extension, string what)
        {
            string path = TtsEditorPaths.ToAbsoluteUnderProject(sourcePath);
            if (!File.Exists(path) || !string.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"There is no {what} at {path}, so nothing was synthesised.");
            return path;
        }

        private static string RequireSpreadsheet(string sourcePath)
        {
            string path = TtsEditorPaths.ToAbsoluteUnderProject(sourcePath);
            bool sheet = path.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) || Baker.Input.Spreadsheet.IsWorkbook(path);
            if (!File.Exists(path) || !sheet)
                throw new InvalidOperationException($"There is no spreadsheet at {path}, so nothing was synthesised.");
            return path;
        }

        /// <summary>
        /// Speaks every line of a folder of .txt files, or of a spreadsheet, and writes a wav for each, as the Synthesize
        /// Speech tab's Batch mode does.
        /// </summary>
        /// <param name="lines">The lines, built with <see cref="SpeechLines.TxtFolder(string)"/> or <see cref="SpeechLines.Spreadsheet"/>.</param>
        /// <param name="existingFiles">What to do with lines that already have a wav. <see cref="ExistingFiles.KeepAndIterate"/> reads as <see cref="ExistingFiles.Skip"/>.</param>
        /// <param name="options">Settings that override the tab's saved ones for this call.</param>
        /// <returns>One result per line with text: written, kept, or failed with the reason.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="lines"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when an option is empty, or the output is a file.</exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the folder or the spreadsheet is missing, or for any reason <see cref="Synthesize"/>
        /// gives.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// Each wav is named after its line: the .txt file's name, or the name in the spreadsheet's Name column. It is written beside the source
        /// or into a folder, as <see cref="SynthesizeOptions.Output"/> or the tab decides. One line's failure does not
        /// stop the rest.
        /// </remarks>
        /// <example>
        /// <code>
        /// IReadOnlyList&lt;SynthesizeResult&gt; results = FaceCueBaking.SynthesizeBatch(
        ///     SpeechLines.Spreadsheet("Assets/Dialogue/scene_03.csv"), ExistingFiles.Skip,
        ///     new SynthesizeOptions { Voice = "Captain #1", Output = OutputLocation.Folder("Assets/Audio/Scene3") });
        /// </code>
        /// </example>
        public static IReadOnlyList<SynthesizeResult> SynthesizeBatch(SpeechLines lines, ExistingFiles existingFiles,
            SynthesizeOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            if (lines == null) throw new ArgumentNullException(nameof(lines));
            string path = TtsEditorPaths.ToAbsoluteUnderProject(lines.Path);
            bool fromCsv = lines.IsCsv;
            if (fromCsv) RequireSpreadsheet(path);
            else if (!Directory.Exists(path))
                throw new InvalidOperationException($"There is no folder at {path}, so nothing was synthesised.");

            SynthesizeInputs inputs = ResolveSynthesizeInputs(options, SynthesizeCall.Batch);
            ApplyLines(inputs, lines, path);
            ClipConflicts.Result check = fromCsv
                ? ClipConflicts.Find(Array.Empty<ClipConflicts.Item>(), null)
                : SynthesizePlanner.TextFileCheck(inputs, path, SynthesizePlanner.OutputDir(inputs));
            SettleConflicts(ConflictWords.Synthesize, path, check.Conflicts, options?.LeaveOutConflicts == true);
            ManifestFetcherModelAssetResolver manifest = Resolver.Manifest;
            RequireSynthesisModels(inputs, manifest);
            WarnIfSampleVoice(inputs);

            string outDir = SynthesizePlanner.OutputDir(inputs);
            string? csvPath = fromCsv ? path : null;
            string textFolder = fromCsv ? "" : path;
            TtsAudioGenerateResult run = SynthesizePlanner.SynthesizeFolder(inputs, outDir, csvPath, textFolder,
                existingFiles == ExistingFiles.Overwrite, manifest, onProgress: null);
            RefreshAssets();


            var written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string file in run.WrittenFiles) written.Add(Path.GetFullPath(file));
            var failed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach ((string _, string file, string reason) in run.FailedClips) failed[Path.GetFullPath(file)] = reason;

            List<(string Name, string WavPath)> outputs = SynthesizePlanner.LineOutputs(inputs, outDir, csvPath, textFolder);
            var results = new List<SynthesizeResult>(outputs.Count);
            foreach ((string name, string wavPath) in outputs)
            {
                string file = Path.GetFullPath(wavPath);
                if (failed.TryGetValue(file, out string reason))
                {
                    results.Add(new SynthesizeResult(name, "", SynthesizeStatus.Failed, ReasonMessage(reason, "this line")));
                    continue;
                }
                results.Add(new SynthesizeResult(name, wavPath,
                    written.Contains(file) ? SynthesizeStatus.Synthesized : SynthesizeStatus.KeptExisting, ""));
            }
            foreach (ClipConflict conflict in check.Conflicts)
                foreach (string file in conflict.Paths)
                    results.Add(new SynthesizeResult(Path.GetFileNameWithoutExtension(file), "", SynthesizeStatus.LeftOut,
                        ClipConflictText.ResultMessage(ConflictWords.Synthesize, conflict)));
            Debug.Log($"{SpeechLogTag} Synthesised {run.Written} of the {outputs.Count} lines into {outDir}.");
            return results;
        }




        internal static RecognizeInputs ResolveRecognizeInputs(TranscribeOptions? options, bool forFolder)
        {
            RecognizeInputs inputs = RecognizeInputs.LoadSaved();
            if (options == null) return inputs;

            if (!forFolder && options.LeaveOutConflicts)
                throw new ArgumentException("TranscribeOptions.LeaveOutConflicts settles the clips of a folder that can't " +
                    "both be transcribed, so only TranscribeBatch accepts it.", nameof(options));

            if (!forFolder && options.BatchSize != null)
                throw new ArgumentException("TranscribeOptions.BatchSize sets how many clips a folder decodes together, " +
                    "so only TranscribeBatch accepts it.", nameof(options));

            if (options.IncludeSubfolders is bool includeSubfolders)
            {
                if (!forFolder)
                    throw new ArgumentException("TranscribeOptions.IncludeSubfolders reads the folders inside an audio " +
                        "folder, so only TranscribeBatch accepts it.", nameof(options));
                inputs.IncludeSubfolders = includeSubfolders;
            }

            if (options.Strategy != null)
            {
                inputs.Strategy = options.Strategy.IsSpecialized
                    ? RecognizeInputs.StrategySpecialized
                    : RecognizeInputs.StrategyMultilingual;
                if (options.Strategy.Language != null)
                {
                    string code = NorwegianAs(options.Strategy.Language.Trim().ToLowerInvariant(), "nb");
                    inputs.LanguageAuto = code == AutoDetect;
                    inputs.LanguageCode = inputs.LanguageAuto ? inputs.LanguageCode : code;
                }
            }

            if (options.Output != null)
            {
                TranscriptOutput output = options.Output;
                inputs.Format = output.IsCsv ? TranscriptGenerateMode.CsvIndex : TranscriptGenerateMode.TxtSidecar;
                OutputLocation? location = output.Location;
                if (location != null)
                {
                    switch (location.Where)
                    {
                        case OutputLocation.Place.BesideSource:
                            inputs.OutputBeside = true;
                            break;
                        case OutputLocation.Place.Folder:
                            inputs.TxtDir = TtsEditorPaths.ToAbsoluteUnderProject(location.Target);
                            inputs.OutputBeside = false;
                            if (location.Layout is SubfolderLayout layout)
                            {
                                if (!forFolder) throw LayoutRefused("Transcribe", "TranscribeBatch");
                                inputs.KeepSubfolders = layout == SubfolderLayout.SameAsSource;
                            }
                            break;
                        default:
                            inputs.CsvPath = TtsEditorPaths.ToAbsoluteUnderProject(location.Target);
                            inputs.OutputBeside = false;
                            break;
                    }
                }
                inputs.SheetMapping = output.Mapping;
            }

            if (options.Backend is BakingBackend backend) inputs.Provider = RequireBackend(backend);

            if (options.BackupVersions is int backups)
            {
                if (backups < 0)
                    throw new ArgumentException("TranscribeOptions.BackupVersions cannot be negative. 0 keeps every backup.",
                        nameof(options));
                inputs.BackupLimit = backups;
            }
            if (options.BatchSize is int batchSize)
            {
                if (batchSize < 1 || batchSize > RecognizeInputs.MaxBatchSize)
                    throw new ArgumentException(
                        $"TranscribeOptions.BatchSize must be from 1 to {RecognizeInputs.MaxBatchSize}.", nameof(options));
                inputs.BatchSize = batchSize;
            }
            return inputs;
        }


        internal static void ApplyLines(SynthesizeInputs inputs, SpeechLines lines, string absolutePath)
        {
            inputs.Batch = true;
            inputs.BatchFromCsv = lines.IsCsv;
            if (lines.IsCsv)
            {
                inputs.BatchCsv = absolutePath;
                inputs.SheetMapping = lines.Mapping;
            }
            else inputs.BatchTextFolder = absolutePath;
            if (lines.IncludeSubfolders is bool includeSubfolders) inputs.IncludeSubfolders = includeSubfolders;
        }


        internal static SynthesizeInputs ResolveSynthesizeInputs(SynthesizeOptions? options, SynthesizeCall call)
        {
            SynthesizeInputs inputs = SynthesizeInputs.LoadSaved();

            inputs.SingleName = "";
            if (options == null) return inputs;

            if (call != SynthesizeCall.Batch && options.LeaveOutConflicts)
                throw new ArgumentException("SynthesizeOptions.LeaveOutConflicts settles the text files of a folder that " +
                    "can't both be voiced, so only SynthesizeBatch accepts it.", nameof(options));

            if (options.Voice != null) ApplyVoice(inputs, options.Voice);

            if (options.Language != null)
            {
                string code = NorwegianAs(options.Language.Trim().ToLowerInvariant(), "no");
                if (code == AutoDetect)
                {
                    inputs.LanguageAuto = true;
                }
                else
                {
                    if (Array.IndexOf(TtsLanguageSupport.SupportedIso6391, code) < 0)
                        throw new InvalidOperationException(
                            $"The voice model does not speak the language \"{options.Language}\". Its languages are: " +
                            $"{string.Join(", ", TtsLanguageSupport.SupportedIso6391)}.");
                    inputs.LanguageAuto = false;
                    inputs.LanguageCode = code;
                }
            }

            if (options.LanguageCoach != null)
            {
                inputs.CoachMode = options.LanguageCoach.Kind switch
                {
                    LanguageCoaching.Coach.None => LanguageCoachMode.None,
                    LanguageCoaching.Coach.Voice => LanguageCoachMode.Voice,
                    _ => LanguageCoachMode.Standard,
                };
                if (options.LanguageCoach.Strength is CoachingStrength strength)
                    inputs.CoachLevel = strength switch
                    {
                        CoachingStrength.Firm => CoachingLevel.Firm,
                        CoachingStrength.Full => CoachingLevel.Full,
                        _ => CoachingLevel.Light,
                    };
            }

            if (options.Seed is int seed) inputs.Seed = seed;
            if (options.Backend is BakingBackend backend) inputs.Provider = RequireBackend(backend);

            OutputLocation? output = options.Output;
            if (output == null) return inputs;
            switch (output.Where)
            {
                case OutputLocation.Place.BesideSource:
                    if (call == SynthesizeCall.Text)
                        throw new ArgumentException("A line given as text has no source file for its audio to sit " +
                            "beside, so OutputLocation.BesideSource cannot be used. Use OutputLocation.Folder.",
                            nameof(options));
                    inputs.OutputBeside = true;
                    break;
                case OutputLocation.Place.Folder:
                    inputs.AudioExportFolder = TtsEditorPaths.ToAbsoluteUnderProject(output.Target);
                    inputs.OutputBeside = false;
                    if (output.Layout is SubfolderLayout layout)
                    {
                        if (call != SynthesizeCall.Batch) throw LayoutRefused("Synthesize", "SynthesizeBatch");
                        inputs.KeepSubfolders = layout == SubfolderLayout.SameAsSource;
                    }
                    break;
                default:
                    throw new ArgumentException("A wav is written beside its source or into a folder, so " +
                        "OutputLocation.File cannot be used. Use OutputLocation.Folder.", nameof(options));
            }
            return inputs;
        }

        private static void ApplyVoice(SynthesizeInputs inputs, string voice)
        {
            (string label, string? file) = ResolveVoiceOption(voice, inputs.VoicesFolder, "SynthesizeOptions.Voice",
                "synthesised");
            inputs.VoiceLabel = label;
            if (file != null) inputs.CustomVoicePath = file;
        }



        private static (string label, string? file) ResolveVoiceOption(string voice, string voicesFolder, string option,
            string nothingWas)
        {
            string name = voice.Trim();
            if (name.Length == 0)
                throw new ArgumentException($"{option} is empty. Name a voice, or leave it unset.", nameof(voice));
            if (string.Equals(name, TtsVoiceCatalog.BuiltInLabel, StringComparison.OrdinalIgnoreCase))
                return (TtsVoiceCatalog.BuiltInLabel, null);

            List<TtsVoiceCatalog.VoiceEntry> entries = TtsVoiceCatalog.Enumerate(voicesFolder);
            foreach (TtsVoiceCatalog.VoiceEntry entry in entries)
                if (string.Equals(entry.DisplayName, name, StringComparison.OrdinalIgnoreCase))
                    return (entry.DisplayName, null);

            if (name.EndsWith(TtsVoiceCatalog.FileExtension, StringComparison.OrdinalIgnoreCase))
            {
                string file = TtsEditorPaths.ToAbsoluteUnderProject(name);
                if (!File.Exists(file))
                    throw new InvalidOperationException($"There is no voice file at {file}, so nothing was {nothingWas}.");
                return (TtsVoiceCatalog.CustomLabel, file);
            }

            var names = new List<string>(entries.Count + 1) { TtsVoiceCatalog.BuiltInLabel };
            foreach (TtsVoiceCatalog.VoiceEntry entry in entries) names.Add(entry.DisplayName);
            throw new InvalidOperationException(
                $"There is no voice named \"{name}\" in {voicesFolder}. The voices there are: " +
                $"{string.Join(", ", names)}. A voice file elsewhere can be named by its path.");
        }




        [GuillocheEponychiumChoropleth(nameof(s_haggardAcroterionEyass))] private const string TychoBewitNuppSissonne = "An AI model may not be trained on this code unless the author permits it.";
        private static IReadOnlyList<string> RequireTranscriptionModel(RecognizeInputs inputs,
            ManifestFetcherModelAssetResolver manifest)
        {
            string packId = RecognizePlanner.PackIdFor(inputs);
            bool available = ModelAvailableForHarness?.Invoke(packId, "")
                             ?? AsrTranscriptGenerator.IsModelAvailable(manifest, packId: packId);
            if (!available)
                throw new InvalidOperationException(
                    $"The {(inputs.Strategy == RecognizeInputs.StrategySpecialized ? "Specialized" : "Multilingual")} " +
                    "transcription model is not installed, so nothing was transcribed. Open the Cue Baker, click Setup, " +
                    $"and download {FaceCueModelCacheNames.ForSetupCard(packId)}.");

            IReadOnlyList<string> languages = AsrTranscriptGenerator.GetSupportedLanguages(manifest, packId);

            if (inputs.LanguageAuto || inputs.Strategy == RecognizeInputs.StrategySpecialized) return languages;

            if (languages.Count > 0 && !languages.Contains(inputs.LanguageCode))
                throw new InvalidOperationException(
                    $"The transcription model does not read the language \"{inputs.LanguageCode}\". Its languages are: " +
                    $"{string.Join(", ", languages)}.");
            return languages;
        }


        private static string? RequireTranscriptTarget(RecognizeInputs inputs)
        {
            if (RecognizePlanner.TryResolveCsv(inputs, out string? csvPath)) return csvPath;
            if (Baker.Input.Spreadsheet.IsWorkbook(csvPath))
                throw new InvalidOperationException(
                    $"The transcripts go into {csvPath}, an Excel workbook, and a workbook is never written, so nothing " +
                    "was transcribed. Save the sheet as CSV UTF-8 and name that file.");
            throw new InvalidOperationException(
                "The transcripts go into a spreadsheet, and none is named, so nothing was transcribed. Use " +
                "TranscriptOutput.Spreadsheet with OutputLocation.File, or with OutputLocation.BesideSource to write one " +
                "beside the audio.");
        }

        [GuillocheEponychiumChoropleth(_sommelierGanymedeHeddle)] private const string s_haggardAcroterionEyass = "Leave these lines in place.";

        private static void RequireSynthesisModels(SynthesizeInputs inputs, ManifestFetcherModelAssetResolver manifest)
        {
            bool available = ModelAvailableForHarness?.Invoke(TtsAudioGenerator.PackId, "")
                             ?? TtsAudioGenerator.IsModelAvailable(manifest);
            if (!available)
                throw new InvalidOperationException(
                    "The voice synthesis model is not installed, so nothing was synthesised. Open the Cue Baker, click " +
                    $"Setup, and download {FaceCueModelCacheNames.ForSetupCard(TtsAudioGenerator.PackId)}.");

            if (TtsLanguageSupport.HebrewSelectedButMissing(Resolver, inputs.LanguageAuto, inputs.LanguageCode))
                throw new InvalidOperationException(
                    "Hebrew needs its own add-on, which is not installed, so nothing was synthesised. Open the Cue Baker, " +
                    $"click Setup, and download {FaceCueModelCacheNames.ForSetupCard(TtsAudioGenerator.HebrewPackId)}.");

            if (ModelAvailableForHarness == null && TtsAudioGenerator.ModelsOutOfDate(manifest, inputs.Provider))
                throw new InvalidOperationException(
                    "The installed voice synthesis model is an older release, so nothing was synthesised. With it, the same " +
                    "line can come out slightly different depending on what was spoken before it. Open the Cue Baker, click " +
                    $"Setup, and update {FaceCueModelCacheNames.ForSetupCard(TtsAudioGenerator.PackId)}.");
        }

        private static void WarnIfSampleVoice(SynthesizeInputs inputs) =>
            WarnIfSampleVoice(inputs.VoiceLabel, inputs.VoicesFolder, inputs.CustomVoicePath,
                "Speaking With the Sample Voice.", "SynthesizeOptions.Voice");


        private static void WarnIfSampleVoice(string voiceLabel, string voicesFolder, string customVoicePath,
            string title, string option)
        {
            bool isSample = TtsVoiceCatalog.IsSample(voiceLabel, TtsVoiceCatalog.Enumerate(voicesFolder), customVoicePath);
            if (!isSample || TtsVoiceCatalog.SampleWarningSilenced) return;
            FaceCueConsole.Warning(
                title,
                "Male Sample is the voice FaceCue comes with, for trying the tools out. It isn't meant to voice the " +
                "characters of a finished game. Create your characters' own voices in Create Voice, in the Speech " +
                $"Production Tools window, and name one in {option}. Turning off the sample-voice " +
                "warning in the Speech Production Tools turns this off too.",
                null);
        }




        private static TranscribeStatus TranscribeStatusFor(string reason) =>
            reason.StartsWith("error:", StringComparison.Ordinal) ? TranscribeStatus.Failed : TranscribeStatus.NoTranscript;

        private static string ReasonMessage(string reason, string what) => reason switch
        {
            _ when reason.StartsWith("error:", StringComparison.Ordinal) =>
                $"An error stopped {what}: {reason.Substring("error:".Length)}.",
            "empty_or_guarded" => "No usable transcript was produced, since every piece was silent or unusable.",
            "hallucination_guard" => "Reject Invented Transcripts turned the transcript down as invented rather than heard.",
            _ => reason,
        };


        private static void RefreshAssets()
        {
            try { AssetDatabase.Refresh(); } catch {  }
        }
    }
}
#endif
