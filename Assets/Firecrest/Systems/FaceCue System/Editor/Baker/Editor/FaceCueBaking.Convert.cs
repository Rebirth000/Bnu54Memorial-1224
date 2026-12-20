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

using UnityEngine;

using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor
{
    public static partial class FaceCueBaking
    {
        /// <summary>
        /// Converts a recording into another voice and saves it as a wav, as the Speech Production Tools' Convert
        /// Speech tab does with a single clip. The timing, stress and pauses of the read are kept, and the voice changes.
        /// </summary>
        /// <param name="audioFilePath">The recording (wav, ogg, mp3 or flac), as a path under Assets/ or an absolute path.</param>
        /// <param name="existingFiles">
        /// What to do when the converted clip is already there. <see cref="ExistingFiles.KeepAndIterate"/> keeps it and
        /// saves the new one under a numbered name.
        /// </param>
        /// <param name="options">Settings that override the tab's saved ones for this call. Null converts with the saved settings.</param>
        /// <returns>
        /// The outcome: <see cref="ConvertStatus.Converted"/> with the clip written, or <see cref="ConvertStatus.KeptExisting"/>
        /// with the one already there.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="audioFilePath"/> is blank, or an option is not accepted, such as an empty voice or
        /// file name, an output that is a file, a file name that would replace the recording itself, or
        /// <see cref="ConvertOptions.IncludeSubfolders"/> or a <see cref="SubfolderLayout"/>, which only a folder takes.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the recording is missing, the voice can't be found or read, the suffix is empty
        /// for a clip written beside its recording, or the voice synthesis model is not installed or is an older
        /// release. The message says what to change.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// The converted clip is named after the recording with the tab's suffix added, or <see cref="ConvertOptions.FileName"/>
        /// when it is given, and written beside the recording or into the tab's folder, as <see cref="ConvertOptions.Output"/>
        /// or the tab decides. Conversion keeps the performance and changes the voice, so a flat read converts into a flat
        /// read. A clip converted with Male Sample writes a console warning, since the sample voice is not meant for a
        /// finished game, unless the warning has been turned off in the Speech Production Tools. When the chosen backend
        /// fails on the recording, it is converted on the CPU instead, and <see cref="ConvertResult.Message"/> says so. An
        /// exception from the conversion itself is passed on, and no wav is written.
        /// </remarks>
        /// <example>
        /// <code>
        /// ConvertResult result = FaceCueBaking.Convert(
        ///     "Assets/Audio/Takes/door_01.wav",
        ///     ExistingFiles.Overwrite,
        ///     new ConvertOptions { Voice = "Captain #1" });
        /// Debug.Log(result.AudioPath);
        /// </code>
        /// </example>
        public static ConvertResult Convert(string audioFilePath, ExistingFiles existingFiles, ConvertOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            string source = TtsEditorPaths.ToAbsoluteUnderProject(
                OutputLocation.RequireText(audioFilePath, nameof(audioFilePath), "Name the recording to convert."));
            if (!File.Exists(source))
                throw new InvalidOperationException($"There is no recording at {source}, so nothing was converted.");

            ConvertInputs inputs = ResolveConvertInputs(options, batch: false);
            inputs.SourcePath = source;
            RequireConvertNaming(inputs);

            string sourceName = Path.GetFileNameWithoutExtension(source);
            string outDir = inputs.OutputDir();
            string baseId = inputs.OutputBaseId(sourceName);
            string existing = Path.Combine(outDir, baseId + ".wav");
            if (SamePath(existing, source))
                throw new ArgumentException(
                    $"The converted clip would be written over {source}, the recording it is made from, so nothing was " +
                    "converted. Give ConvertOptions.FileName another name, or write into a folder with OutputLocation.Folder.",
                    nameof(options));

            ManifestFetcherModelAssetResolver manifest = Resolver.Manifest;
            RequireConversionModel(manifest, inputs.Provider);

            string clipId = baseId;
            if (File.Exists(existing))
            {
                if (existingFiles == ExistingFiles.Skip)
                {
                    Debug.Log($"{SpeechLogTag} Skipped {baseId}.wav, it is already in {outDir}.");
                    return new ConvertResult(source, baseId, existing, ConvertStatus.KeptExisting, "");
                }
                if (existingFiles == ExistingFiles.KeepAndIterate) clipId = TtsEditorPaths.UniqueClipId(outDir, baseId);
            }

            WarnIfSampleVoice(inputs.VoiceLabel, inputs.VoicesFolder, inputs.CustomVoicePath,
                "Converting to the Sample Voice.", "ConvertOptions.Voice");
            using var cpu = new ConvertPlanner.ScriptCpuFallback(manifest);
            TtsVcSession session = ConvertPlanner.ScriptSession(manifest, inputs.Provider);
            (Conditionals voice, string voiceName) = ResolveConvertVoice(inputs, session);
            SpeechRestorer? restorer = TtsAudioGenerator.LineRestorer(manifest, inputs.Provider);

            ConvertPlanner.ConvertedClip clip = ConvertPlanner.Convert(inputs, session, cpu.Session, restorer, source, voice);
            Directory.CreateDirectory(outDir);
            string path = Path.Combine(outDir, clipId + ".wav");
            ConvertPlanner.Write(path, clip, sourceName, inputs, voiceName);
            RefreshAssets();
            Debug.Log(FormattableString.Invariant(
                $"{SpeechLogTag} Converted {clip.Seconds:0.0}s into '{voiceName}'{(clip.UsedCpu ? " on the CPU" : "")} to {path}"));
            return new ConvertResult(source, clipId, path, ConvertStatus.Converted, clip.UsedCpu ? CpuNote : "");
        }

        /// <summary>
        /// Converts every recording in a folder into another voice, as the Convert Speech tab's Batch mode does. Each
        /// converted clip is named after its recording with the suffix added.
        /// </summary>
        /// <param name="audioFolder">
        /// The folder of recordings, as a path under Assets/ or an absolute path, with its subfolders when
        /// <see cref="ConvertOptions.IncludeSubfolders"/> says so.
        /// </param>
        /// <param name="existingFiles">
        /// What to do with recordings that already have a converted clip. <see cref="ExistingFiles.KeepAndIterate"/>
        /// reads as <see cref="ExistingFiles.Skip"/>, so a second run converts only what is new.
        /// </param>
        /// <param name="options">
        /// Settings that override the tab's saved ones for this call. Null converts with the saved settings.
        /// <see cref="ConvertOptions.FileName"/> is not accepted.
        /// </param>
        /// <returns>
        /// One result per recording, in file-name order. Empty when the folder holds no recordings. A converted clip left
        /// out because its recording is there too has none.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="audioFolder"/> is blank, or an option is not accepted, such as a file name or an
        /// output that is a file.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the folder is missing, the voice can't be found or read, the suffix is empty for
        /// clips written beside their recordings, or the voice synthesis model is not installed or is an older release.
        /// The message says what to change.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// The voice and the model load once for the whole folder, and not at all when every recording already has its
        /// converted clip and <paramref name="existingFiles"/> keeps them. A recording that fails is reported as
        /// <see cref="ConvertStatus.Failed"/> with the error in <see cref="ConvertResult.Message"/>, and the batch goes on
        /// with the next. A converted clip whose recording is in the same folder is left out, and has no result, so clips
        /// written beside their recordings by an earlier run are not converted again. A converted clip with no recording
        /// beside it is converted like any recording, so a folder of converted clips can be moved into another voice.
        /// </remarks>
        /// <example>
        /// <code>
        /// foreach (ConvertResult result in FaceCueBaking.ConvertBatch(
        ///     "Assets/Audio/Takes", ExistingFiles.Skip,
        ///     new ConvertOptions { Voice = "Captain #1", Output = OutputLocation.Folder("Assets/Audio/Captain") }))
        ///     Debug.Log(result);
        /// </code>
        /// </example>
        public static IReadOnlyList<ConvertResult> ConvertBatch(string audioFolder, ExistingFiles existingFiles,
            ConvertOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            string folder = TtsEditorPaths.ToAbsoluteUnderProject(
                OutputLocation.RequireText(audioFolder, nameof(audioFolder), "Name the folder of recordings."));
            if (!Directory.Exists(folder))
                throw new InvalidOperationException($"There is no folder at {folder}, so nothing was converted.");

            ConvertInputs inputs = ResolveConvertInputs(options, batch: true);
            inputs.SourceFolder = folder;
            RequireConvertNaming(inputs);
            ManifestFetcherModelAssetResolver manifest = Resolver.Manifest;
            RequireConversionModel(manifest, inputs.Provider);

            string[] sources = ConvertPlanner.CollectAudioFiles(inputs, out int leftOut, out FolderListing _,
                out ClipConflicts.Result check);
            SettleConflicts(ConflictWords.Convert, folder, check.Conflicts, options?.LeaveOutConflicts == true);
            var leftOutResults = new List<ConvertResult>(check.ConflictFileCount);
            foreach (ClipConflict conflict in check.Conflicts)
                foreach (string path in conflict.Paths)
                    leftOutResults.Add(new ConvertResult(path, Path.GetFileNameWithoutExtension(path), "", ConvertStatus.LeftOut,
                        ClipConflictText.ResultMessage(ConflictWords.Convert, conflict)));
            if (leftOut > 0)
                Debug.Log($"{SpeechLogTag} Left out {leftOut} converted clip(s) in {folder} whose takes are there too.");
            if (sources.Length == 0)
            {
                Debug.Log($"{SpeechLogTag} No recordings in {folder}, so nothing was converted.");
                return leftOutResults;
            }


            string outDir = inputs.OutputDir();
            var results = new ConvertResult[sources.Length];
            var pending = new List<int>(sources.Length);
            int converted = 0, kept = 0, failed = 0;
            for (int i = 0; i < sources.Length; i++)
            {
                string baseId = inputs.OutputBaseId(Path.GetFileNameWithoutExtension(sources[i]));
                string outPath = Path.Combine(inputs.OutputDirFor(sources[i]), baseId + ".wav");
                if (existingFiles != ExistingFiles.Overwrite && File.Exists(outPath))
                {
                    kept++;
                    results[i] = new ConvertResult(sources[i], baseId, outPath, ConvertStatus.KeptExisting, "");
                }
                else
                {
                    pending.Add(i);
                }
            }

            string voiceName = "";
            if (pending.Count > 0)
            {
                Directory.CreateDirectory(outDir);
                WarnIfSampleVoice(inputs.VoiceLabel, inputs.VoicesFolder, inputs.CustomVoicePath,
                    "Converting to the Sample Voice.", "ConvertOptions.Voice");
                using var cpu = new ConvertPlanner.ScriptCpuFallback(manifest);
                TtsVcSession session = ConvertPlanner.ScriptSession(manifest, inputs.Provider);
                (Conditionals voice, string name) = ResolveConvertVoice(inputs, session);
                voiceName = name;
                SpeechRestorer? restorer = TtsAudioGenerator.LineRestorer(manifest, inputs.Provider);

                foreach (int i in pending)
                {
                    string stem = Path.GetFileNameWithoutExtension(sources[i]);
                    string baseId = inputs.OutputBaseId(stem);
                    string clipDir = inputs.OutputDirFor(sources[i]);
                    string outPath = Path.Combine(clipDir, baseId + ".wav");
                    try
                    {
                        Directory.CreateDirectory(clipDir);
                        ConvertPlanner.ConvertedClip clip = ConvertPlanner.Convert(inputs, session, cpu.Session, restorer,
                            sources[i], voice);
                        ConvertPlanner.Write(outPath, clip, stem, inputs, voiceName);
                        converted++;
                        results[i] = new ConvertResult(sources[i], baseId, outPath, ConvertStatus.Converted,
                            clip.UsedCpu ? CpuNote : "");
                    }
                    catch (Exception e)
                    {
                        failed++;
                        results[i] = new ConvertResult(sources[i], baseId, "", ConvertStatus.Failed, e.Message);
                        FaceCueConsole.Warning(
                            "Clip " + FaceCueConsole.Value(stem) + " Not Converted.",
                            "An error stopped this clip's conversion, so it has no converted audio. The batch goes on " +
                            "with the next clip. The error said: " + FaceCueConsole.Value(e.Message),
                            null);
                    }
                }
            }

            if (converted > 0) RefreshAssets();
            Debug.Log($"{SpeechLogTag} Converted {converted} clip(s){(voiceName.Length > 0 ? $" into '{voiceName}'" : "")} in " +
                $"{outDir}. {kept} kept as already there, {failed} failed.");
            var all = new List<ConvertResult>(results);
            all.AddRange(leftOutResults);
            return all;
        }

        private const string CpuNote = "converted on the CPU, since the chosen backend failed on it";

        [AcroterionBouffantAustringerPompadour(nameof(_mesonLunula))] private const string CadgeFermionMycelium = "It travels only inside your own product, never as a copy to share or sell.";
        internal static ConvertInputs ResolveConvertInputs(ConvertOptions? options, bool batch)
        {
            ConvertInputs inputs = ConvertInputs.LoadSaved();
            inputs.Batch = batch;
            if (!batch && options != null && options.LeaveOutConflicts)
                throw new ArgumentException("ConvertOptions.LeaveOutConflicts settles the recordings of a folder that can't " +
                    "both be converted, so only ConvertBatch accepts it.", nameof(options));

            inputs.NameMode = ConvertInputs.NameSuffix;
            inputs.OutputName = "";
            if (options == null) return inputs;

            if (options.Voice != null)
            {
                (string label, string? file) = ResolveVoiceOption(options.Voice, inputs.VoicesFolder,
                    "ConvertOptions.Voice", "converted");
                inputs.VoiceLabel = label;
                if (file != null) inputs.CustomVoicePath = file;
            }
            if (options.Seed is int seed) inputs.Seed = seed;
            if (options.Backend is BakingBackend backend) inputs.Provider = RequireBackend(backend);
            if (options.Suffix != null) inputs.Suffix = options.Suffix;

            if (options.FileName != null)
            {
                if (batch)
                    throw new ArgumentException("ConvertOptions.FileName names one clip, so ConvertBatch cannot use it. " +
                        "Each clip of a folder is named after its recording and the suffix.", nameof(options));
                if (string.IsNullOrWhiteSpace(options.FileName))
                    throw new ArgumentException("ConvertOptions.FileName is empty. Name the clip, or leave it unset.",
                        nameof(options));
                inputs.NameMode = ConvertInputs.NameExplicit;
                inputs.OutputName = options.FileName.Trim();
            }

            if (options.IncludeSubfolders is bool includeSubfolders)
            {
                if (!batch)
                    throw new ArgumentException("ConvertOptions.IncludeSubfolders reads the folders inside a source " +
                        "folder, so only ConvertBatch accepts it.", nameof(options));
                inputs.IncludeSubfolders = includeSubfolders;
            }

            OutputLocation? output = options.Output;
            if (output == null) return inputs;
            switch (output.Where)
            {
                case OutputLocation.Place.BesideSource:
                    inputs.OutputBeside = true;
                    break;
                case OutputLocation.Place.Folder:
                    inputs.OutputFolder = TtsEditorPaths.ToAbsoluteUnderProject(output.Target);
                    inputs.OutputBeside = false;
                    if (output.Layout is SubfolderLayout layout)
                    {
                        if (!batch) throw LayoutRefused("Convert", "ConvertBatch");
                        inputs.KeepSubfolders = layout == SubfolderLayout.SameAsSource;
                    }
                    break;
                default:
                    throw new ArgumentException("A converted clip is written beside its recording or into a folder, so " +
                        "OutputLocation.File cannot be used. Use OutputLocation.Folder.", nameof(options));
            }
            return inputs;
        }


        private static void RequireConvertNaming(ConvertInputs inputs)
        {
            if (!inputs.NamingProblem(out _)) return;
            throw new InvalidOperationException(
                "The suffix is empty and the converted clip goes beside its recording, so it would replace the recording " +
                "it was made from, and nothing was converted. Give ConvertOptions.Suffix a value, or write into a folder " +
                "with OutputLocation.Folder.");
        }


        private static (Conditionals voice, string voiceName) ResolveConvertVoice(ConvertInputs inputs, TtsVcSession session)
        {
            try
            {
                return ConvertPlanner.ResolveVoice(inputs, session, throwOnUnreadable: true);
            }
            catch (Exception e)
            {
                throw new InvalidOperationException(
                    $"The voice file could not be read, so nothing was converted. Make the voice again if the file is " +
                    $"damaged. The reader reported: {e.Message}", e);
            }
        }


        [AcroterionBouffantAustringerPompadour(nameof(CadgeFermionMycelium))] private const string _mesonLunula = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("LEHR_KILIM")] private sealed class AcroterionBouffantAustringerPompadour : Attribute { public AcroterionBouffantAustringerPompadour(string text) { _ = text; } }
        private static void RequireConversionModel(ManifestFetcherModelAssetResolver manifest, InferenceProvider provider)
        {
            bool available = ModelAvailableForHarness?.Invoke(TtsAudioGenerator.PackId, "")
                             ?? TtsAudioGenerator.IsModelAvailable(manifest);
            if (!available)
                throw new InvalidOperationException(
                    "The voice synthesis model is not installed, so nothing was converted. Open the Cue Baker, click " +
                    $"Setup, and download {FaceCueModelCacheNames.ForSetupCard(TtsAudioGenerator.PackId)}.");

            if (ModelAvailableForHarness == null && TtsAudioGenerator.ModelsOutOfDate(manifest, provider))
                throw new InvalidOperationException(
                    "The installed voice synthesis model is an older release, so nothing was converted. Open the Cue " +
                    $"Baker, click Setup, and update {FaceCueModelCacheNames.ForSetupCard(TtsAudioGenerator.PackId)}.");
        }

        private static bool SamePath(string a, string b) =>
            string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase);
    }
}
#endif
