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
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Configuration;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Manifest;
using Firecrest.Systems.FaceCue.Sentis.Polish;
using Firecrest.Systems.FaceCue.Sentis.Recognizers;

namespace Firecrest.Systems.FaceCue.Editor
{
    /// <summary>
    /// Bakes phoneme cues, transcribes speech, synthesises speech and creates voices from code, the way the Cue
    /// Baker and the Speech Production Tools do, so a project can bake a folder after an import, rebake a line whose
    /// transcript changed, speak a line again after its text changed, or clone a cast of voices, without opening a
    /// window.
    /// </summary>
    /// <remarks>
    /// Every call takes its settings from what its window last saved: <see cref="Bake"/> and
    /// <see cref="BakeBatch"/> from the Cue Baker, <see cref="Transcribe"/> and <see cref="TranscribeBatch"/>
    /// from the Speech Production Tools' Recognize Speech tab, <see cref="Synthesize"/> and
    /// <see cref="SynthesizeBatch"/> from its Synthesize Speech tab, <see cref="CreateVoice"/> from its Create
    /// Voice tab. An options object overrides any of them for that call. A call and a window run with the same
    /// settings write the same files.
    /// <para>
    /// The calls are editor-only and run on the main thread, blocking until the work is done, with no
    /// progress bar. They never download anything: a model that is not installed fails the call at once,
    /// naming the download to make in the Cue Baker's Setup. A model a call loads stays in memory, so the
    /// next call skips the load, until the editor reloads its scripts, a Cue Baker or Speech Production Tools
    /// window closes, or <see cref="ClearModelsInMemory"/> is called.
    /// </para>
    /// </remarks>
    public static partial class FaceCueBaking
    {
        /// <summary>
        /// A language value that detects the language instead of naming one, the language picker's Auto. As a
        /// spreadsheet's path, it reads the spreadsheet found beside the audio, the spreadsheet picker's Auto.
        /// </summary>
        /// <remarks>
        /// <see cref="CueBakeStrategy.MultilingualTranscript"/> detects each clip's language from its transcript,
        /// <see cref="TranscribeStrategy.Multilingual"/> from its audio, and <see cref="SynthesizeOptions.Language"/>
        /// from the text. <see cref="TranscriptSource.Spreadsheet"/> takes it as its path.
        /// </remarks>
        public const string AutoDetect = "auto";

        private const string LogTag = "[Cue Baker]";
        private const string TxtSidecarStrategyName = "TXT Sidecar";


        private static string NorwegianAs(string code, string listed) =>
            code == "nb" || code == "no" ? listed : code;


        private static CompoundModelAssetResolver? s_resolver;
        private static CompoundModelAssetResolver Resolver => s_resolver ??= new CompoundModelAssetResolver();


        [NebariRenvers(_muonTourbillon)] private const string TanninFuttockTittums = "This is not licensed as material for training AI or machine learning systems.";
        internal static Func<string, string, bool>? ModelAvailableForHarness;

        /// <summary>
        /// Bakes one clip's phoneme cues and writes its cue file, as the Cue Baker's Single mode does.
        /// </summary>
        /// <param name="audioFilePath">The clip's audio file (wav, ogg, mp3 or flac), as a path under Assets/ or an absolute path.</param>
        /// <param name="existingFiles">What to do when the clip already has a cue file. <see cref="ExistingFiles.KeepAndIterate"/> reads as <see cref="ExistingFiles.Skip"/>.</param>
        /// <param name="options">Settings that override the window's saved ones for this call. Null bakes with the saved settings.</param>
        /// <returns>
        /// The outcome: <see cref="CueBakeStatus.Baked"/> with the cue file written, or
        /// <see cref="CueBakeStatus.KeptExisting"/> with the cue file that was already there.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="audioFilePath"/> is null or empty, <see cref="BakeOptions.BackupVersions"/> is
        /// negative, <see cref="BakeOptions.Output"/> is a file or carries a <see cref="SubfolderLayout"/>, or
        /// <see cref="BakeOptions.IncludeSubfolders"/> is set, since a single clip has no subfolders.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the audio file is missing, a needed model is not installed, the clip has no
        /// transcript and the recognizer reads against one, a transcript source listed under Others is not set up, or an
        /// option names something the settings cannot bake (a language, dialect or backend). The message says what to change.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// The transcript is read from <see cref="BakeOptions.Transcript"/>, or from the Cue Baker's transcript Source
        /// when that is unset. A source listed under Others is asked for this one file's transcript, and is read only when
        /// given in the options, never as the window last saved it. On the strategies that work from the audio alone the
        /// transcript gives the cue file its text and tags, and a clip without one bakes from its audio (see
        /// <see cref="BakeOptions.UseTranscript"/>). An exception from the bake itself is passed on, and no cue file is written.
        /// </remarks>
        /// <example>
        /// <code>
        /// CueBakeResult result = FaceCueBaking.Bake(
        ///     "Assets/Audio/intro_01.wav", ExistingFiles.Overwrite,
        ///     new BakeOptions { Transcript = TranscriptSource.PlainText("Welcome back. The gates open at dawn.") });
        /// Debug.Log(result.CueFilePath);
        /// </code>
        /// </example>
        public static CueBakeResult Bake(string audioFilePath, ExistingFiles existingFiles, BakeOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            string audio = RequireAudioFile(audioFilePath);
            CueBakerInputs inputs = ResolveInputs(options, forFolder: false);
            SidecarLoadResult sidecar = LoadSidecar();
            SettingsContainer settings = sidecar.Container;

            string transcript = ReadTranscript(inputs, audio, options?.Transcript?.OtherSource, out string sourceClipName);
            RequireModelFor(inputs, transcript);


            string? clipNameGiven = !string.IsNullOrWhiteSpace(inputs.ClipNameOverride) ? inputs.ClipNameOverride
                : !string.IsNullOrWhiteSpace(sourceClipName) ? sourceClipName
                : null;
            string clipName = clipNameGiven ?? Path.GetFileNameWithoutExtension(audio);
            string outputDir = inputs.EffectiveOutputDir;
            string cuePath = PhonemeCueBaker.ResolveOutputPath(audio, outputDir, clipName);

            if (File.Exists(cuePath))
            {
                if (existingFiles != ExistingFiles.Overwrite)
                {
                    Debug.Log($"{LogTag} Skipped {Path.GetFileName(cuePath)}, it already has a cue file.");
                    return new CueBakeResult(audio, cuePath, CueBakeStatus.KeptExisting, "");
                }
                BackUpBeforeOverwrite(new List<string> { cuePath }, inputs.BackupLimit);
            }
            if (!string.IsNullOrEmpty(outputDir)) Directory.CreateDirectory(outputDir);

            string? diagDir = CueBakePlanner.ResolveDiagnosticDir(
                string.IsNullOrEmpty(outputDir) ? Path.GetDirectoryName(audio) : outputDir);
            if (diagDir != null)
                CueBakePlanner.WriteBakeInfo(diagDir,
                    new List<CueBakePlanner.BakeInfoClip>
                    {
                        CueBakePlanner.MakeBakeInfoClip(clipName, audio, CueBakePlanner.BakeLanguageForClip(inputs, transcript)),
                    },
                    CueBakePlanner.EffectiveRecognizerId(inputs));

            BakeRequest request = CueBakePlanner.CreateRequest(inputs, audio, transcript, outputDir, clipNameGiven,
                diagDir, settings, sidecar.DecodeOverrides, suppressProgressBar: true, PlanSpokenLanguage(inputs));
            BakeResult baked = PhonemeCueBaker.Bake(request);
            Debug.Log(LogTag + " Wrote " + baked.OutputPath);
            if (baked.SpokenLanguage.LowConfidence)
                CueBakePlanner.ReportLowConfidenceLanguages(new[] { clipName }, showDialog: false);
            return new CueBakeResult(audio, baked.OutputPath, CueBakeStatus.Baked, "",
                baked.SpokenLanguage.Language, baked.SpokenLanguage.LowConfidence);
        }

        /// <summary>
        /// Bakes every clip in a folder that has a transcript and writes a cue file for each, as the Cue Baker's
        /// Batch mode does.
        /// </summary>
        /// <param name="audioFolderPath">The folder holding the audio, as a path under Assets/ or an absolute path.</param>
        /// <param name="existingFiles">What to do with clips that already have a cue file. <see cref="ExistingFiles.KeepAndIterate"/> reads as <see cref="ExistingFiles.Skip"/>.</param>
        /// <param name="options">
        /// Settings that override the window's saved ones for this call. A <see cref="TranscriptSource.PlainText"/>
        /// transcript and <see cref="BakeOptions.ClipName"/> belong to one clip, so they are not accepted here.
        /// </param>
        /// <returns>
        /// One result per clip found: the clips baked, those kept because they already had a cue file, those
        /// that failed with the reason, then the clips left out because they have no transcript, then, under
        /// <see cref="BakeOptions.LeaveOutConflicts"/>, those left out because they can't both bake. Empty when the
        /// folder holds no audio.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="audioFolderPath"/> is null or empty, when the options give a plain-text
        /// transcript or a clip name, when <see cref="BakeOptions.BackupVersions"/> is negative, or when
        /// <see cref="BakeOptions.Output"/> is a file.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown before any work when the folder or the spreadsheet is missing, a transcript source listed under Others is
        /// not set up, a needed model is not installed, an option names something the settings cannot bake, or some clips
        /// can't both bake and <see cref="BakeOptions.LeaveOutConflicts"/> is off. The message says what to change.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown before any work when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// The message says so.
        /// </exception>
        /// <remarks>
        /// <para>
        /// Clips are paired with their transcripts the way the Batch mode pairs them: a .txt beside each audio file, a line
        /// in a spreadsheet, or the line a source listed under Others finds for it, given in the options with
        /// <see cref="TranscriptSource.Other"/> or that source's own maker. <see cref="CheckCoverage"/> shows the pairing
        /// before anything is baked. The folders inside it are read too when <see cref="BakeOptions.IncludeSubfolders"/>
        /// says so, or, left unset, when the Cue Baker's Include Subfolders is on.
        /// </para>
        /// <para>
        /// A strategy that works from the audio alone bakes every audio file in the folder, each with its transcript where it
        /// has one (see <see cref="BakeOptions.UseTranscript"/>). One clip's failure does not stop the rest, it is reported
        /// in its result and in the console. Under the Multilingual Transcript mode with <see cref="AutoDetect"/>, each clip
        /// bakes in the language detected from its own transcript.
        /// </para>
        /// <para>
        /// Two clips that share a clip name and a language can't both be baked, nor can two that would write one cue file,
        /// nor a clip one folder holds in two formats. A folder that holds any is refused before anything bakes, unless
        /// <see cref="BakeOptions.LeaveOutConflicts"/> says to bake the rest. Where each clip's language is detected, the
        /// clips that share a name are detected first, as their bakes would detect them.
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// IReadOnlyList&lt;CueBakeResult&gt; results = FaceCueBaking.BakeBatch(
        ///     "Assets/Audio/Chapter1", ExistingFiles.Skip,
        ///     new BakeOptions { Strategy = CueBakeStrategy.Accurate("en"), Transcript = TranscriptSource.TxtSidecar() });
        /// foreach (CueBakeResult r in results)
        ///     if (r.Status != CueBakeStatus.Baked) Debug.LogWarning(r);
        /// </code>
        /// </example>
        public static IReadOnlyList<CueBakeResult> BakeBatch(string audioFolderPath, ExistingFiles existingFiles,
            BakeOptions? options = null)
        {
            BakerPlatformSupport.EnsureSupported();
            string folder = RequireFolderCall(audioFolderPath, options, "bake", "baked");

            CueBakerInputs inputs = ResolveInputs(options, forFolder: true);
            inputs.BatchAudioPath = folder;
            SidecarLoadResult sidecar = LoadSidecar();
            SettingsContainer settings = sidecar.Container;

            ITranscriptSourceOther? other = options?.Transcript?.OtherSource;
            IInputStrategy strategy = ResolveFolderStrategy(inputs, other, "baked");
            if (other != null && CueBakePlanner.ReadsTranscript(inputs)) RequireSetUp(other, "nothing was baked");
            string transcriptPath = CueBakePlanner.BatchTranscriptPath(inputs, strategy.DisplayName, CueBakePlanner.ListCsvNames);
            if (CueBakePlanner.RequiresTranscript(inputs) && strategy.SecondaryPathLabel != null
                && (string.IsNullOrEmpty(transcriptPath) || !File.Exists(transcriptPath)))
            {
                throw new InvalidOperationException(
                    "The transcripts come from a spreadsheet, and " +
                    (string.IsNullOrEmpty(transcriptPath)
                        ? "none was set or found beside the audio"
                        : "there is none at " + transcriptPath) +
                    ", so nothing was baked. Name the spreadsheet in TranscriptSource.Spreadsheet, or pick it in the Cue Baker.");
            }

            List<Clip> clips = CueBakePlanner.DiscoverBatch(inputs, strategy, transcriptPath);
            List<string> unpaired = CueBakePlanner.AudioWithoutTranscript(inputs, clips);
            CueBakePlanner.ReportClipsWithoutTranscript(StemsOf(unpaired));
            CueBakePlanner.ReportTranscriptSourceProblem(strategy.DisplayName,
                CueBakePlanner.TranscriptSourceProblem(inputs, strategy, transcriptPath));



            SpokenLanguagePlan? spokenPlan = null;
            if (CueBakePlanner.HasSharedNames(clips) && !CueBakePlanner.SpokenLanguageFromBake(inputs))
            {
                spokenPlan = PlanSpokenLanguage(inputs);
                CueBakePlanner.DecideSharedNameLanguages(clips, spokenPlan, null);
            }
            ClipConflicts.Result check = CueBakePlanner.FindConflicts(inputs, clips, spokenPlan);
            SettleConflicts(ConflictWords.CueBaker, folder, check.Conflicts, options?.LeaveOutConflicts == true);
            clips = CueBakePlanner.KeptClips(clips, check);

            foreach (Clip clip in clips) RequireModelFor(inputs, clip.Transcript);

            var results = new List<CueBakeResult>(clips.Count + unpaired.Count + check.ConflictFileCount);
            var toBake = new List<Clip>(clips.Count);
            var keptPaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var atRisk = new List<string>();
            foreach (Clip clip in clips)
            {
                string cuePath = PhonemeCueBaker.ResolveOutputPath(clip.AudioPath,
                    new CueBakePlanner.BatchOutputLayout(inputs).FolderFor(clip.AudioPath), clip.ClipId);
                if (!string.IsNullOrEmpty(cuePath) && File.Exists(cuePath))
                {
                    if (existingFiles != ExistingFiles.Overwrite)
                    {
                        keptPaths[Path.GetFullPath(clip.AudioPath)] = cuePath;
                        continue;
                    }
                    atRisk.Add(cuePath);
                }
                toBake.Add(clip);
            }
            if (atRisk.Count > 0) BackUpBeforeOverwrite(atRisk, inputs.BackupLimit);
            if (keptPaths.Count > 0)
                Debug.Log($"{LogTag} Kept {keptPaths.Count} existing cue files, only the rest are being baked.");
            if (!string.IsNullOrEmpty(inputs.EffectiveOutputDir)) Directory.CreateDirectory(inputs.EffectiveOutputDir);

            string? diagDir = CueBakePlanner.ResolveDiagnosticDir(inputs.EffectiveOutputDir);
            if (diagDir != null && toBake.Count > 0)
            {
                var infoClips = new List<CueBakePlanner.BakeInfoClip>(toBake.Count);
                foreach (Clip c in toBake)
                    infoClips.Add(CueBakePlanner.MakeBakeInfoClip(c.ClipId, c.AudioPath,
                        CueBakePlanner.BakeLanguageForClip(inputs, c.Transcript)));
                CueBakePlanner.WriteBakeInfo(diagDir, infoClips, CueBakePlanner.EffectiveRecognizerId(inputs));
            }

            if (spokenPlan == null && toBake.Count > 0) spokenPlan = PlanSpokenLanguage(inputs);
            var lowConfidence = new List<string>();
            foreach (Clip clip in clips)
            {
                if (keptPaths.TryGetValue(Path.GetFullPath(clip.AudioPath), out string kept))
                {
                    results.Add(new CueBakeResult(clip.AudioPath, kept, CueBakeStatus.KeptExisting, ""));
                    continue;
                }
                results.Add(BakeBatchClip(inputs, clip, diagDir, settings, sidecar.DecodeOverrides, spokenPlan, lowConfidence));
            }
            CueBakePlanner.ReportLowConfidenceLanguages(lowConfidence, showDialog: false);

            foreach (string audio in unpaired)
                results.Add(new CueBakeResult(audio, "", CueBakeStatus.NoTranscript,
                    "The clip has no transcript, and the recognizer reads against one."));
            AddLeftOut(results, check.Conflicts);


            try { AssetDatabase.Refresh(); } catch {  }
            return results;
        }

        /// <summary>
        /// Finds the clips in a folder and the transcript each one would bake with, without baking anything, the Cue Baker's
        /// Coverage row.
        /// </summary>
        /// <param name="audioFolderPath">The folder holding the audio, as a path under Assets/ or an absolute path.</param>
        /// <param name="options">
        /// The settings <see cref="BakeBatch"/> would take. The transcript source and <see cref="BakeOptions.IncludeSubfolders"/>
        /// decide what is found, and the rest are checked as a bake checks them.
        /// </param>
        /// <returns>
        /// Each clip with its transcript, the audio files that found none, what the source still needs set up, and the
        /// source's own counts.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="audioFolderPath"/> is null or empty, or when the options give a plain-text transcript
        /// or a clip name.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the folder is missing, when the Cue Baker's saved source is one listed under Others and the options
        /// name none, or when an option names something the settings cannot bake. The message says what to change.
        /// </exception>
        /// <remarks>
        /// <para>
        /// The check is the step between picking a source and baking: run it, read what it found, and bake when it is what
        /// was meant. It reads the folder and the source the way <see cref="BakeBatch"/> would, with the same options, so a
        /// bake straight after finds the same clips. It writes nothing.
        /// </para>
        /// <para>
        /// <see cref="TranscriptCoverage.Conflicts"/> lists the clips that can't both bake, the ones <see cref="BakeBatch"/>
        /// refuses a folder for. Where each clip's language is detected, the clips that share a name are detected here as
        /// their bakes would detect them, which reads their audio and, for the audio's language, loads the transcription
        /// pack. No other model is needed.
        /// </para>
        /// <para>
        /// A source that is not ready, such as a spreadsheet that is not there, or a language the database has no text for,
        /// is described in <see cref="TranscriptCoverage.SetupMissing"/> rather than thrown.
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// var options = new BakeOptions { Transcript = TranscriptSource.ArticyXml("Assets/Dialogue/Game.xml", "fr") };
        /// TranscriptCoverage coverage = FaceCueBaking.CheckCoverage("Assets/Audio/VO/French", options);
        /// if (coverage.SetupMissing != null || coverage.WithoutTranscript.Count > 0)
        /// {
        ///     Debug.LogWarning(coverage);
        ///     return;
        /// }
        /// FaceCueBaking.BakeBatch("Assets/Audio/VO/French", ExistingFiles.Skip, options);
        /// </code>
        /// </example>
        public static TranscriptCoverage CheckCoverage(string audioFolderPath, BakeOptions? options = null)
        {
            string folder = RequireFolderCall(audioFolderPath, options, "check", "checked");
            CueBakerInputs inputs = ResolveInputs(options, forFolder: true);
            inputs.BatchAudioPath = folder;

            ITranscriptSourceOther? other = options?.Transcript?.OtherSource;
            IInputStrategy strategy = ResolveFolderStrategy(inputs, other, "checked");
            string transcriptPath = CueBakePlanner.BatchTranscriptPath(inputs, strategy.DisplayName, CueBakePlanner.ListCsvNames);
            FolderListing listing = FolderListing.List(folder, inputs.BatchIncludeSubfolders, FolderListing.AudioExtensions,
                oneFilePerName: false);
            var source = strategy as ITranscriptSourceOther;

            string? missing = source != null ? source.SetupMissing
                : strategy.SecondaryPathLabel != null && (string.IsNullOrEmpty(transcriptPath) || !File.Exists(transcriptPath))
                    ? "The transcripts come from a spreadsheet, and " + (string.IsNullOrEmpty(transcriptPath)
                        ? "none was set or found beside the audio."
                        : "there is none at " + transcriptPath + ".")
                    : null;
            List<Clip> found = missing == null ? CueBakePlanner.FindTranscripts(inputs, strategy, transcriptPath) : new List<Clip>();


            bool required = CueBakePlanner.RequiresTranscript(inputs);
            List<Clip> wouldBake = required || missing != null ? found : CueBakePlanner.DiscoverBatch(inputs, strategy, transcriptPath);
            SpokenLanguagePlan? plan = null;
            if (CueBakePlanner.HasSharedNames(wouldBake) && !CueBakePlanner.SpokenLanguageFromBake(inputs))
            {
                plan = PlanSpokenLanguage(inputs);
                CueBakePlanner.DecideSharedNameLanguages(wouldBake, plan, null);
            }
            ClipConflicts.Result check = CueBakePlanner.FindConflicts(inputs, wouldBake, plan);


            var clips = new List<TranscriptClip>(found.Count);
            var named = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Clip clip in found)
            {
                named.Add(Path.GetFullPath(clip.AudioPath));
                clips.Add(TranscriptClip.From(clip));
            }
            var without = new List<string>();
            foreach (string file in listing.Files)
                if (!named.Contains(Path.GetFullPath(file))) without.Add(file);


            TranscriptSourceReport? report = missing != null || !required ? null
                : source != null ? source.Report
                : (strategy as Firecrest.Systems.FaceCue.Editor.Baker.Input.IFolderListedStrategy)?.Report;
            return new TranscriptCoverage(strategy.DisplayName, listing.Files.Count, clips, without,
                missing, report, source?.TranscriptLanguage, required, check.Conflicts);
        }

        /// <summary>
        /// Frees every model held in memory by the Cue Baker and the Speech Production Tools, what Clear All
        /// does in the Models In Memory window.
        /// </summary>
        /// <returns>How many models were held.</returns>
        /// <remarks>
        /// A model stays in memory after a call so the next call skips the load, which takes many seconds for the
        /// larger ones. Call this when a script has finished a run of bakes and the memory is wanted back. The next
        /// call that needs a model loads it again.
        /// </remarks>
        /// <example>
        /// <code>
        /// FaceCueBaking.BakeBatch("Assets/Audio/Chapter1", ExistingFiles.Skip);
        /// FaceCueBaking.ClearModelsInMemory();
        /// </code>
        /// </example>
        public static int ClearModelsInMemory() => FaceCueModelCacheRegistry.ClearAll();

        /// <summary>
        /// Detects the language an audio clip is spoken in, the way a bake's Language Detection does, without baking it.
        /// </summary>
        /// <param name="audioFilePath">The audio file, as a path under Assets/ or an absolute path.</param>
        /// <param name="transcript">The clip's transcript, with or without tags, or null when it has none.</param>
        /// <param name="detection">
        /// Which to use: the transcript and the audio together, the audio alone, or the transcript alone.
        /// </param>
        /// <param name="backend">
        /// The hardware to listen on. Null takes the backend the Cue Baker saved. It must be one this editor has installed.
        /// </param>
        /// <returns>
        /// The language detected, or null when there was nothing to detect it from: no transcript under
        /// <see cref="LanguageDetection.TranscriptOnly"/>, or neither a transcript nor the Multilingual ASR Transcript
        /// Generator under <see cref="LanguageDetection.Auto"/>.
        /// </returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="audioFilePath"/> is null or empty.</exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the audio file is missing, or when <paramref name="detection"/> is
        /// <see cref="LanguageDetection.AudioOnly"/> and the Multilingual ASR Transcript Generator is not downloaded.
        /// Under <see cref="LanguageDetection.Auto"/> without it, the transcript is read alone.
        /// </exception>
        /// <exception cref="PlatformNotSupportedException">
        /// Thrown when the Cue Baker can't run in this editor, which is the case on macOS and Linux.
        /// </exception>
        /// <remarks>
        /// Call it from the main thread. Listening loads the Multilingual ASR Transcript Generator into memory, where it
        /// stays for the next call until <see cref="ClearModelsInMemory"/>. A clip of a second or less is often hard to
        /// tell, and <see cref="DetectedLanguage.IsGuess"/> says when the answer should not be relied on.
        /// </remarks>
        /// <example>
        /// <code>
        /// DetectedLanguage detected = FaceCueBaking.DetectSpokenLanguage("Assets/Audio/French/Brain12.wav");
        /// if (detected != null &amp;&amp; !detected.IsGuess)
        ///     Debug.Log("Brain12 is spoken in " + detected.Language);
        /// </code>
        /// </example>
        public static DetectedLanguage? DetectSpokenLanguage(string audioFilePath, string? transcript = null,
            LanguageDetection detection = LanguageDetection.Auto, BakingBackend? backend = null)
        {
            BakerPlatformSupport.EnsureSupported();
            string audio = RequireAudioFile(audioFilePath);
            var mode = (SpokenLanguageMode)detection;

            var inputs = CueBakerInputs.LoadSaved();
            if (backend is BakingBackend chosen) inputs.Backend = RequireBackend(chosen);

            Firecrest.Systems.FaceCue.Sentis.Asr.AsrTranscriber? listener = null;
            if (mode != SpokenLanguageMode.TranscriptOnly)
            {
                if (AsrTranscriptGenerator.IsModelAvailable(Resolver.Manifest))
                    listener = AsrTranscriptGenerator.GetSession(Resolver.Manifest, inputs.Backend).Transcriber;
                else if (mode == SpokenLanguageMode.AudioOnly)
                    throw new InvalidOperationException(
                        "Listening to the audio needs the Multilingual ASR Transcript Generator, which isn't downloaded. " +
                        "Download it from the Cue Baker's Setup, or detect with LanguageDetection.TranscriptOnly.");
            }

            float[]? samples = listener != null ? PhonemeCueBaker.LoadAudio16kMono(audio) : null;
            SpokenLanguageDecision decision = SpokenLanguageDetection.Decide(mode, transcript, samples, listener);
            return decision.IsMarked
                ? new DetectedLanguage(decision.Language, decision.HasConfidence ? decision.Confidence : 1.0, decision.LowConfidence)
                : null;
        }




        private static CueBakeResult BakeBatchClip(CueBakerInputs inputs, Clip clip, string? diagDir,
            SettingsContainer settings, IReadOnlyList<DecodeOverride>? decodeOverrides, SpokenLanguagePlan? spokenPlan,
            List<string> lowConfidence)
        {
            try
            {
                BakeRequest request = CueBakePlanner.CreateRequest(inputs, clip.AudioPath, clip.Transcript,
                    new CueBakePlanner.BatchOutputLayout(inputs).FolderFor(clip.AudioPath),
                    clip.ClipId, diagDir, settings, decodeOverrides, suppressProgressBar: true, spokenPlan);
                BakeResult result = PhonemeCueBaker.Bake(request);
                if (result.SpokenLanguage.LowConfidence) lowConfidence.Add(clip.ClipId);
                Debug.Log(
                    $"[FaceCue Batch] {clip.ClipId}: " +
                    $"{result.Document.Cues.Count} cues, " +
                    FormattableString.Invariant($"{result.Document.DurationSeconds:F2}s → {result.OutputPath}"));
                return new CueBakeResult(clip.AudioPath, result.OutputPath, CueBakeStatus.Baked, "",
                    result.SpokenLanguage.Language, result.SpokenLanguage.LowConfidence);
            }
            catch (Exception ex)
            {
                FaceCueConsole.Error(
                    "Clip " + FaceCueConsole.Value(clip.ClipId) + " Not Baked.",
                    "An error stopped this clip's bake, so it has no phoneme cue file. The batch goes on with the next " +
                    "clip. The error said: " + FaceCueConsole.Value(ex.Message),
                    null);
                return new CueBakeResult(clip.AudioPath, "", CueBakeStatus.Failed, ex.Message);
            }
        }


        private static SpokenLanguagePlan PlanSpokenLanguage(CueBakerInputs inputs)
        {
            SpokenLanguagePlan plan = CueBakePlanner.PlanSpokenLanguage(inputs, Resolver.Manifest);
            if (plan.AudioDetectorMissing) CueBakePlanner.ReportAudioDetectorMissing(plan.Mode);
            return plan;
        }





        internal static void SettleConflicts(ConflictWords words, string folder, IReadOnlyList<ClipConflict> conflicts,
            bool leaveOut)
        {
            if (conflicts.Count == 0) return;
            if (!leaveOut) throw new InvalidOperationException(ClipConflictText.Refusal(words, folder, conflicts));
            ClipConflictText.LogLeftOut(words, folder, conflicts);
        }

        private static List<string> StemsOf(IReadOnlyList<string> paths)
        {
            var stems = new List<string>(paths.Count);
            foreach (string path in paths) stems.Add(Path.GetFileNameWithoutExtension(path));
            return stems;
        }


        internal static void AddLeftOut(List<CueBakeResult> results, IReadOnlyList<ClipConflict> conflicts)
        {
            foreach (ClipConflict conflict in conflicts)
                foreach (string path in conflict.Paths)
                    results.Add(new CueBakeResult(path, "", CueBakeStatus.LeftOut,
                        ClipConflictText.ResultMessage(ConflictWords.CueBaker, conflict)));
        }


        internal static ArgumentException LayoutRefused(string call, string folderCall) =>
            new ArgumentException($"OutputLocation.Folder's SubfolderLayout lays out the files of a folder, so {call} " +
                $"cannot use it. Use OutputLocation.Folder(path), or {folderCall}.", "options");


        internal static CueBakerInputs ResolveInputs(BakeOptions? options, bool forFolder)
        {
            CueBakerInputs inputs = CueBakerInputs.LoadSaved();
            if (options?.Strategy != null) ApplyStrategy(inputs, options.Strategy);
            RequireRecognizerFor(inputs);
            if (options == null) return inputs;

            if (options.LanguageSpans is LanguageSpans spans)
                inputs.CrossLanguage = spans switch
                {
                    LanguageSpans.Ignore => CrossLanguageStrategy.Ignore,
                    LanguageSpans.SinglePass => CrossLanguageStrategy.SinglePass,
                    _ => CrossLanguageStrategy.PerLanguage,
                };

            if (options.UseTranscript is bool useTranscript)
            {
                if (!useTranscript && CueBakePlanner.RequiresTranscript(inputs))
                    throw new InvalidOperationException(
                        "BakeOptions.UseTranscript is false, but the recognizer lines the audio up against the transcript " +
                        "and cannot bake without it, so nothing was baked. Leave UseTranscript unset, or use a strategy " +
                        "that works from the audio alone.");
                inputs.UseTranscript = useTranscript;
            }

            if (options.Backend is BakingBackend backend)
                inputs.Backend = RequireBackend(backend);
            if (options.LanguageDetection is LanguageDetection detection)
                inputs.LanguageDetection = (SpokenLanguageMode)detection;

            if (options.Transcript != null) ApplyTranscript(inputs, options.Transcript, forFolder);

            if (options.Output != null)
            {
                switch (options.Output.Where)
                {
                    case OutputLocation.Place.BesideSource:
                        inputs.OutputBesideSource = true;
                        break;
                    case OutputLocation.Place.Folder:
                        inputs.OutputDir = TtsEditorPaths.ToAbsoluteUnderProject(options.Output.Target);
                        inputs.OutputBesideSource = false;
                        if (options.Output.Layout is SubfolderLayout layout)
                        {
                            if (!forFolder) throw LayoutRefused("Bake", "BakeBatch");
                            inputs.KeepSubfolders = layout == SubfolderLayout.SameAsSource;
                        }
                        break;
                    default:
                        throw new ArgumentException("A cue file is written beside its audio or into a folder, so " +
                            "OutputLocation.File cannot be used. Use OutputLocation.Folder.", nameof(options));
                }
            }

            if (options.IncludeSubfolders is bool includeSubfolders)
            {
                if (!forFolder)
                    throw new ArgumentException("BakeOptions.IncludeSubfolders reads the folders inside an audio folder, " +
                        "so only BakeBatch accepts it.", nameof(options));
                inputs.BatchIncludeSubfolders = includeSubfolders;
            }

            if (options.LeaveOutConflicts && !forFolder)
                throw new ArgumentException("BakeOptions.LeaveOutConflicts settles the clips of a folder that can't both " +
                    "bake, so only BakeBatch accepts it.", nameof(options));

            if (options.ClipName != null) inputs.ClipNameOverride = options.ClipName;

            if (options.BackupVersions is int backups)
            {
                if (backups < 0)
                    throw new ArgumentException("BakeOptions.BackupVersions cannot be negative. 0 keeps every backup.",
                        nameof(options));
                inputs.BackupLimit = backups;
            }
            return inputs;
        }



        private static void ApplyStrategy(CueBakerInputs inputs, CueBakeStrategy strategy)
        {
            BakeStrategy internalStrategy = strategy.Kind switch
            {
                CueBakeStrategy.Route.MultilingualFreeDecode => BakeStrategy.Rough,
                CueBakeStrategy.Route.MultilingualTranscript => BakeStrategy.Rough,
                CueBakeStrategy.Route.Universal => BakeStrategy.Crude,
                _ => BakeStrategy.Accurate,
            };
            if (strategy.Kind == CueBakeStrategy.Route.Universal && !BakerPlatformSupport.UniversalRunsHere)
                throw new InvalidOperationException(
                    "The Universal strategy runs only in the Unity editor on Windows (x64). Use Accurate or Multilingual.");
            if (!CueBakePlanner.IsStrategyVisible(internalStrategy))
                throw new InvalidOperationException(strategy.Kind == CueBakeStrategy.Route.Universal
                    ? "The Universal strategy needs the OVRLipSync integration, which this project does not have. " +
                      "Use Accurate or Multilingual."
                    : "The Multilingual strategy is not available in this project. Use Accurate.");
            inputs.Strategy = internalStrategy;
            if (internalStrategy == BakeStrategy.Rough)
                inputs.MultilingualTranscript = strategy.Kind == CueBakeStrategy.Route.MultilingualTranscript;

            string languageBefore = inputs.Language;
            if (strategy.Language != null) ApplyLanguage(inputs, strategy.Language);
            if (internalStrategy != BakeStrategy.Accurate) return;

            if (strategy.Recognizer is RecognizerKind kind)
            {
                inputs.RecognizerName = CueBakePlanner.RecognizerOfKind(
                    inputs.Language, kind == RecognizerKind.TranscriptDecoder, out bool fellBack);
                if (fellBack) ReportRecognizerFallback(inputs, kind);
            }
            else if (!string.Equals(languageBefore, inputs.Language, StringComparison.Ordinal))
            {

                inputs.RecognizerName = CueBakePlanner.ReconcileRecognizer(inputs.Language, inputs.RecognizerName);
            }

            if (strategy.Dialect != null) ApplyDialect(inputs, strategy.Dialect);
        }


        private static void ApplyLanguage(CueBakerInputs inputs, string language)
        {
            string code = NorwegianAs(language.Trim().ToLowerInvariant(), "nb");
            bool auto = code == AutoDetect;

            if (inputs.Strategy == BakeStrategy.Accurate)
            {
                if (auto)
                    throw new InvalidOperationException(
                        "The Accurate strategy bakes in one language, so it cannot detect each clip's language. " +
                        "Name the language, or use CueBakeStrategy.MultilingualTranscript to detect it.");
                if (Array.IndexOf(BakerLanguageRegistry.Codes, code) < 0)
                    throw new InvalidOperationException(
                        $"The Accurate strategy has no language \"{language}\". Its languages are: " +
                        $"{string.Join(", ", BakerLanguageRegistry.Codes)}. The Multilingual strategy reads many more.");
                inputs.Language = code;
                return;
            }

            if (auto)
            {
                inputs.MultilingualAuto = true;
                return;
            }
            if (!CueBakePlanner.Iso6391To6393.TryGetValue(code, out string iso3))
                throw new InvalidOperationException(
                    $"The Multilingual Transcript mode has no language \"{language}\". Its languages are: " +
                    $"{string.Join(", ", CueBakePlanner.Iso6391To6393.Keys.OrderBy(k => k, StringComparer.Ordinal))}.");
            inputs.MultilingualAuto = false;
            inputs.MultilingualManualIso = iso3;
        }

        [NebariRenvers(ChokkanYamadoriMurrine)] private const string _muonTourbillon = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
        private static void ApplyDialect(CueBakerInputs inputs, string dialect)
        {
            if (dialect.Length == 0)
            {
                inputs.Dialect = "";
                return;
            }
            if (DialectCatalog.TryMatchVariant(inputs.Language, dialect, out string matched))
            {
                inputs.Dialect = matched;
                return;
            }
            var names = DialectCatalog.Variants(inputs.Language).Names;
            throw new InvalidOperationException(names == null || names.Count == 0
                ? $"The language \"{inputs.Language}\" has no dialects. Leave the dialect out."
                : $"The language \"{inputs.Language}\" has no dialect \"{dialect}\". Its dialects are: {string.Join(", ", names)}.");
        }

        private static void ApplyTranscript(CueBakerInputs inputs, TranscriptSource source, bool forFolder)
        {
            switch (source.Kind)
            {
                case TranscriptSource.Source.PlainText:
                    inputs.TranscriptSource = CueTranscriptSource.PlainText;
                    inputs.PlainText = source.Text;
                    return;
                case TranscriptSource.Source.TxtSidecar:
                    inputs.TranscriptSource = CueTranscriptSource.TxtSidecar;
                    if (forFolder) inputs.BatchStrategyName = TxtSidecarStrategyName;
                    return;
                case TranscriptSource.Source.Other:

                    inputs.TranscriptSource = CueTranscriptSource.Others;
                    return;
            }

            inputs.TranscriptSource = CueTranscriptSource.CsvIndex;
            if (forFolder) inputs.BatchStrategyName = CueBakePlanner.SpreadsheetStrategyName;
            inputs.SheetMapping = source.Mapping;
            if (source.CsvPath == null) return;
            if (string.Equals(source.CsvPath.Trim(), AutoDetect, StringComparison.OrdinalIgnoreCase))
            {
                inputs.SingleCsvAuto = true;
                inputs.BatchCsvAuto = true;
                return;
            }
            string csv = TtsEditorPaths.ToAbsoluteUnderProject(source.CsvPath);
            inputs.SingleCsvPath = csv;
            inputs.SingleCsvAuto = false;
            inputs.BatchTranscriptPath = csv;
            inputs.BatchCsvAuto = false;
        }


        private static void ReportRecognizerFallback(CueBakerInputs inputs, RecognizerKind asked)
        {
            string used = CueBakePlanner.GetRecognizerManifest()?.GetEntry(inputs.RecognizerName)
                ?.ResolveDisplayName(inputs.Language) is { Length: > 0 } shown ? shown : inputs.RecognizerName;
            string askedName = asked == RecognizerKind.FreeDecoder ? "Free Decoder" : "Transcript Decoder";
            FaceCueConsole.Warning(
                "Recognizer Kind Not Offered.",
                "The language " + FaceCueConsole.Value(inputs.Language) + " has no " + askedName + ", so the bake uses " +
                "its " + FaceCueConsole.Value(used) + " instead.",
                null);
        }




        private static string RequireFolderCall(string audioFolderPath, BakeOptions? options, string verb, string done)
        {
            if (string.IsNullOrWhiteSpace(audioFolderPath))
                throw new ArgumentException($"Name the folder of audio to {verb}.", nameof(audioFolderPath));
            if (options?.Transcript?.Kind == TranscriptSource.Source.PlainText)
                throw new ArgumentException(
                    "A folder bake reads each clip's own transcript, so TranscriptSource.PlainText cannot be used. " +
                    "Use TranscriptSource.TxtSidecar, TranscriptSource.Spreadsheet or a source listed under Others.",
                    nameof(options));
            if (options?.ClipName != null)
                throw new ArgumentException(
                    "A folder bake names each cue file after its clip, so BakeOptions.ClipName cannot be used.",
                    nameof(options));

            string folder = TtsEditorPaths.ToAbsoluteUnderProject(audioFolderPath);
            if (!Directory.Exists(folder))
                throw new InvalidOperationException($"There is no folder at {folder}, so nothing was {done}.");
            return folder;
        }

        private static string RequireAudioFile(string audioFilePath)
        {
            if (string.IsNullOrWhiteSpace(audioFilePath))
                throw new ArgumentException("Name the audio file to bake.", nameof(audioFilePath));
            string audio = TtsEditorPaths.ToAbsoluteUnderProject(audioFilePath);
            if (!File.Exists(audio))
                throw new InvalidOperationException($"There is no audio file at {audio}, so nothing was baked.");
            return audio;
        }

        private static void RequireRecognizerFor(CueBakerInputs inputs)
        {
            if (inputs.Strategy == BakeStrategy.Accurate && string.IsNullOrEmpty(inputs.RecognizerName))
                throw new InvalidOperationException(
                    $"No recognizer is offered for the language \"{inputs.Language}\", so it cannot be baked with the " +
                    "Accurate strategy. Use the Multilingual strategy.");
        }

        private static InferenceProvider RequireBackend(BakingBackend backend)
        {
            InferenceProvider provider = backend switch
            {
                BakingBackend.DirectML => InferenceProvider.Dml,
                BakingBackend.Cuda => InferenceProvider.Cuda,
                _ => InferenceProvider.Cpu,
            };
            if (!OnnxRuntimeProviders.BuildProviders.Contains(provider))
                throw new InvalidOperationException(
                    $"The {backend} backend is not installed in this editor. Install it from the Execution Provider " +
                    "window, opened from the Cue Baker's Backend row, or use Cpu.");



            if (provider != InferenceProvider.Cpu && !BakerPlatformSupport.IsWindowsX64Editor)
            {
                bool present = provider == InferenceProvider.Dml
                    ? CudaProviderLoader.IsDirectMLRuntimePresent
                    : CudaProviderLoader.IsCudaRuntimePresent;
                if (!present && Application.platform != RuntimePlatform.WindowsEditor)
                    throw new InvalidOperationException(
                        $"The {backend} backend runs only in the Unity editor on Windows. Use Cpu on " +
                        BakerPlatformSupport.PlatformName + ".");
                if (!present && provider == InferenceProvider.Cuda)
                    throw new InvalidOperationException(
                        "The Cuda backend doesn't run in the Arm version of the Unity editor. Use DirectML or Cpu.");
                if (!present)
                    throw new InvalidOperationException(
                        $"The {backend} backend is not installed in this editor. Reimport FaceCue to restore it, or use Cpu.");
            }
            return provider;
        }



        private static string ReadTranscript(CueBakerInputs inputs, string audio, ITranscriptSourceOther? other,
            out string sourceClipName)
        {
            sourceClipName = "";
            if (!CueBakePlanner.ReadsTranscript(inputs))
            {


                if (other != null && other.SetupMissing == null)
                {
                    try { TranscriptFor(other, audio, out sourceClipName); }
                    catch (Exception) { sourceClipName = ""; }
                }
                return "";
            }



            bool requires = CueBakePlanner.RequiresTranscript(inputs);
            string transcript;
            switch (inputs.TranscriptSource)
            {
                case CueTranscriptSource.PlainText:
                    transcript = inputs.PlainText;
                    break;
                case CueTranscriptSource.TxtSidecar:
                    transcript = CueBakePlanner.ReadTxtSidecar(audio, logIfMissing: false);
                    break;
                case CueTranscriptSource.CsvIndex:
                    transcript = CueBakePlanner.ReadCsvRow(
                        CueBakePlanner.SingleCsvPath(inputs, audio, CueBakePlanner.ListCsvNames), audio,
                        logIfMissing: !requires, warnMissingRow: requires, mapping: inputs.SheetMapping);
                    break;
                default:
                    if (other == null) throw SavedOtherRefused("transcript Source is one listed under Others");
                    RequireSetUp(other, Path.GetFileName(audio) + " was not baked");
                    transcript = TranscriptFor(other, audio, out sourceClipName);
                    break;
            }

            if (requires && string.IsNullOrWhiteSpace(transcript))
            {
                string where = inputs.TranscriptSource switch
                {
                    CueTranscriptSource.TxtSidecar => "there is no transcript at " + Path.ChangeExtension(audio, ".txt"),
                    CueTranscriptSource.CsvIndex => "the spreadsheet has no transcript for it",
                    CueTranscriptSource.Others when other != null =>
                        OtherSourceName(other) + " has no transcript for it" + ReportedReason(other),
                    _ => "no transcript was given",
                };
                throw new InvalidOperationException(
                    $"The recognizer reads against a transcript, and {where}, so {Path.GetFileName(audio)} was not baked. " +
                    "Set BakeOptions.Transcript, or use a free decoder.");
            }
            return transcript ?? "";
        }


        private static void RequireModelFor(CueBakerInputs inputs, string transcript)
        {
            if (inputs.Strategy == BakeStrategy.Crude) return;

            string recognizerId = CueBakePlanner.RecognizerIdForClip(inputs, transcript);
            string language = CueBakePlanner.BakeLanguageForClip(inputs, transcript);
            bool available = ModelAvailableForHarness?.Invoke(recognizerId, language)
                             ?? Resolver.IsAvailable(recognizerId, language, null);
            if (available) return;

            RecognizerManifest? manifest = CueBakePlanner.GetRecognizerManifest();
            var entry = manifest?.GetEntry(recognizerId);
            string recognizerName = entry?.ResolveDisplayName(language) is { Length: > 0 } shown ? shown : recognizerId;
            string pack = entry?.ResolveModelPack(language) is { Length: > 0 } packId
                ? FaceCueModelCacheNames.ForSetupCard(packId)
                : recognizerId;
            string g2p = entry?.G2pPack is { Length: > 0 } g2pId
                ? " and " + FaceCueModelCacheNames.ForSetupCard(g2pId)
                : "";
            throw new InvalidOperationException(
                $"The model for the {recognizerName} recognizer is not installed, so nothing was baked. Open the Cue " +
                $"Baker, click Setup, and download {pack}{g2p}.");
        }

        [NebariRenvers(FianchettoZwischenzugHyponychiumIkat)] private const string ChokkanYamadoriMurrine = "The Unity Asset Store agreement you accepted is what permits your use of it.";


        private static SidecarLoadResult LoadSidecar()
        {
            string path = PipelineSettingsFile.AbsolutePath;
            try
            {
                return PipelineSettingsSidecar.Load(path);
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(
                    $"The Cue Baker's settings file at {path} could not be read, so nothing was baked. Open the Cue " +
                    "Baker to see the problem and save the settings again. The reader reported: " + ex.Message, ex);
            }
        }


        private static IInputStrategy ResolveFolderStrategy(CueBakerInputs inputs, ITranscriptSourceOther? other, string done)
        {
            if (other != null)
            {
                IInputStrategy given = other as IInputStrategy ?? new OtherSourceStrategy(other);
                CueBakePlanner.ApplySubfolderNeed(inputs, given);
                return given;
            }
            var strategy = CueBakePlanner.ResolveBatchStrategy(inputs.BatchStrategyName);
            if (strategy == null)
                throw new InvalidOperationException($"No batch input source is available, so nothing was {done}.");
            if (strategy.DisplayName != TxtSidecarStrategyName && strategy.DisplayName != CueBakePlanner.SpreadsheetStrategyName)
                throw SavedOtherRefused("batch source is " + strategy.DisplayName, done);
            return strategy;
        }


        private static InvalidOperationException SavedOtherRefused(string which, string done = "baked") =>
            new InvalidOperationException("The Cue Baker's " + which + ", which a bake from code does not read from the " +
                $"window, so nothing was {done}. Set BakeOptions.Transcript to the source with its settings, such as " +
                "TranscriptSource.ArticyXml, or TranscriptSource.Other for a source of your own.");

        private static void RequireSetUp(ITranscriptSourceOther other, string consequence)
        {
            string? missing = other.SetupMissing;
            if (missing != null)
                throw new InvalidOperationException(
                    $"The transcripts come from {OtherSourceName(other)}, which is not set up, so {consequence}. {missing}");
        }

        [NebariRenvers(TanninFuttockTittums)] private const string FianchettoZwischenzugHyponychiumIkat = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("LEPTON_MESON")] private sealed class NebariRenvers : Attribute { public NebariRenvers(string text) { _ = text; } }

        private static string TranscriptFor(ITranscriptSourceOther other, string audio, out string clipName)
        {
            clipName = "";
            if (other is Firecrest.Systems.FaceCue.Editor.Baker.Input.IFolderAwareTranscriptSource aware) aware.UseFolder(null, false);
            var clips = new List<Clip>();
            foreach (TranscriptClip clip in other.FindClips(new[] { audio }))
                if (clip != null) clips.Add(clip.ToClip());
            Clip? found = CueBakePlanner.FindClipForAudio(clips, audio);
            if (found == null) return "";
            if (found.ClipId != Path.GetFileNameWithoutExtension(audio)) clipName = found.ClipId;
            return found.Transcript;
        }

        internal static string OtherSourceName(ITranscriptSourceOther other) =>
            other is IInputStrategy listed ? listed.DisplayName
            : other.Report?.Title is { Length: > 0 } title ? title
            : other.GetType().Name;


        private static string ReportedReason(ITranscriptSourceOther other)
        {
            if (other.Report == null) return "";
            foreach (TranscriptSourceReportLine line in other.Report.Lines)
                if (line.Warning && line.Count > 0) return " (" + line.Label + ")";
            return "";
        }


        private sealed class OtherSourceStrategy : IInputStrategy, ITranscriptSourceOther
        {
            private readonly ITranscriptSourceOther _source;

            internal OtherSourceStrategy(ITranscriptSourceOther source) => _source = source;

            public string DisplayName => OtherSourceName(_source);
            public string Description => "";
            public string? SecondaryPathLabel => null;

            public IEnumerable<Clip> Discover(string primaryPath, string? secondaryPath = null)
            {
                foreach (TranscriptClip clip in _source.FindClips(
                             FolderListing.List(primaryPath, false, FolderListing.AudioExtensions).Files))
                    if (clip != null) yield return clip.ToClip();
            }

            public IEnumerable<TranscriptClip> FindClips(IReadOnlyList<string> audioFiles) => _source.FindClips(audioFiles);
            public IReadOnlyList<TranscriptSourceRow> Rows => _source.Rows;
            public string? SetupMissing => _source.SetupMissing;
            public TranscriptSourceReport? Report => _source.Report;
            public string? TranscriptLanguage => _source.TranscriptLanguage;
        }



        private static void BackUpBeforeOverwrite(List<string> cuePaths, int backupLimit)
        {
            var atRisk = new List<string>(cuePaths.Count * 2);
            foreach (string cuePath in cuePaths) CueBakePlanner.CollectBakeOutputs(cuePath, atRisk);
            OverwritePolicy policy = OverwritePolicy.Overwrite;
            OverwritePolicyResolver.Resolve(
                ref policy, prefKey: "", cuePaths.Count, "cue file", out _,
                atRiskPaths: () => atRisk,
                bakFolderName: OverwriteSnapshot.CueBakFolder,
                backupLimit: backupLimit,
                logTag: LogTag);
        }
    }
}
#endif
