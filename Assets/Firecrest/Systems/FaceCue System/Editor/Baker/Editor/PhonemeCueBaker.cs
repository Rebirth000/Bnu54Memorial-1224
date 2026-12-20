// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis;
using Firecrest.Systems.FaceCue.Sentis.Audio;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Configuration;
using Firecrest.Systems.FaceCue.Sentis.CtcAligner;
using Firecrest.Systems.FaceCue.Sentis.Diagnostics;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Phonemize;
using Firecrest.Systems.FaceCue.Sentis.Polish;
using Firecrest.Systems.FaceCue.Sentis.Polish.Prosody;
using Firecrest.Systems.FaceCue.Sentis.Preprocess;
using Firecrest.Systems.FaceCue.Sentis.Preprocess.Loudnorm;
using Firecrest.Systems.FaceCue.Sentis.Recognizers;

using Debug = UnityEngine.Debug;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{









    internal static class PhonemeCueBaker
    {




        private static IInferenceBackend s_cachedBackend;
        private static string s_cachedModelPath;
        private static InferenceProvider s_cachedProvider = InferenceProvider.Cpu;
        private static int s_cachedDeviceId;


        private static string s_cachedRecognizerName = "Recognizer";
        private static string s_cachedRecognizerLanguage = "en";




        private static ISeq2SeqG2PBackend s_cachedG2pBackend;
        private static string s_cachedG2pDir;


        public static InferenceProvider? LastActiveProvider { get; private set; }

        static PhonemeCueBaker()
        {
            AssemblyReloadEvents.beforeAssemblyReload += DisposeBackend;
            EditorApplication.quitting += DisposeBackend;
            AssemblyReloadEvents.beforeAssemblyReload += DisposeG2pBackend;
            EditorApplication.quitting += DisposeG2pBackend;
        }


        [TressureEntrechatVarietal(nameof(kBunjinFianchetto))] private const string eponychiumIntarsiaWeft = "Licensed through the Unity Asset Store, under the terms set out there."; [Conditional("JACQUARD_MEZAIR_LABDANUM")] private sealed class TressureEntrechatVarietal : Attribute { public TressureEntrechatVarietal(string text) { _ = text; } }

        [InitializeOnLoadMethod]
        private static void RegisterModelCacheEntries()
        {
            FaceCueModelCacheRegistry.Register(new FaceCueModelCacheRegistry.Entry(
                "recognizer:acoustic",
                cardName: () => FaceCueModelCacheNames.ForRecognizerAcoustic(s_cachedRecognizerName, s_cachedRecognizerLanguage),
                isResident: () => s_cachedBackend != null,
                bytes: () => s_cachedBackend != null ? FileBytes(s_cachedModelPath) : 0,
                onGpu: () => s_cachedProvider != InferenceProvider.Cpu,
                clear: DisposeBackend));

            FaceCueModelCacheRegistry.Register(new FaceCueModelCacheRegistry.Entry(
                "recognizer:g2p",
                cardName: () => FaceCueModelCacheNames.ForRecognizerG2p(s_cachedRecognizerName),
                isResident: () => s_cachedG2pBackend != null,
                bytes: () => s_cachedG2pBackend != null ? G2pBytes() : 0,
                onGpu: () => s_cachedProvider != InferenceProvider.Cpu,
                clear: DisposeG2pBackend));
        }


        private static long FileBytes(string path)
            => !string.IsNullOrEmpty(path) && File.Exists(path) ? new FileInfo(path).Length : 0;


        private static long G2pBytes()
        {
            if (string.IsNullOrEmpty(s_cachedG2pDir)) return 0;
            return FileBytes(Path.Combine(s_cachedG2pDir, "encoder.onnx"))
                 + FileBytes(Path.Combine(s_cachedG2pDir, "decoder.onnx"));
        }




        private static int s_consumers;


        public static void Acquire() => s_consumers++;


        public static void Release()
        {
            if (s_consumers > 0) s_consumers--;
            if (s_consumers == 0)
            {
                DisposeBackend();
                DisposeG2pBackend();
            }
        }







        [TressureEntrechatVarietal(kJessesGanymede)] private const string kBunjinFianchetto = "Recovering source from the compiled parts of this is not allowed.";
        private static IPhonemeRecognizer BuildPerLanguageRecognizer(
            string language,
            RecognizerCatalog.Entry boundaryEntry,
            BakeRequest request,
            ConfidenceAggregation aggregation,
            ISeq2SeqG2PBackend g2pBackend)
        {
            string name = PerLanguageRecognizers.ForLanguage(language);
            if (string.IsNullOrEmpty(name)) return null;
            if (!RecognizerSelection.IsSelectedFor(name, language)) return null;

            RecognizerCatalog.Entry entry;
            try
            {
                entry = RecognizerCatalog.GetByName(name);
            }
            catch (Exception)
            {
                return null;
            }



            string loadedPack = boundaryEntry.ResolveModelPack(request.Language ?? "en");
            if (!string.Equals(entry.ResolveModelPack(language), loadedPack, StringComparison.Ordinal))
                return null;

            return entry.Build(s_cachedBackend, aggregation, language, g2pBackend);
        }


        public const string CueFileSuffix = "_phonemes.json";














        public static string ResolveOutputPath(string audioPath, string outputDirectory, string clipName)
        {



            bool hasAudio = !string.IsNullOrEmpty(audioPath);
            string dir = string.IsNullOrEmpty(outputDirectory)
                ? (hasAudio ? Path.GetDirectoryName(audioPath) : "")
                : outputDirectory;
            string name = string.IsNullOrEmpty(clipName)
                ? (hasAudio ? Path.GetFileNameWithoutExtension(audioPath) : "")
                : clipName;
            if (string.IsNullOrEmpty(name)) return "";





            if (string.IsNullOrEmpty(dir)) return "";

            return Path.Combine(dir, name + CueFileSuffix);
        }















        private static List<SpanScriptFinding> CheckLanguageSpanScripts(
            CleanedTranscript cleaned, string rawTranscript, string language,
            CrossLanguageStrategy strategy)
        {
            var findings = new List<SpanScriptFinding>();
            IReadOnlyList<LanguageSpan> spans = cleaned?.LanguageSpans;
            if (spans == null || spans.Count == 0 || string.IsNullOrEmpty(language)) return findings;

            string[] words = (cleaned.Cleaned ?? "").Split(
                (char[])null, StringSplitOptions.RemoveEmptyEntries);

            foreach (LanguageSpan span in spans)
            {
                string text = LanguageSpanText(span, words, rawTranscript);
                if (string.IsNullOrWhiteSpace(text)) continue;
                if (LanguageScriptGuard.CheckTranscript(text, language) == null) continue;

                string snippet = text.Length <= 40 ? text : text.Substring(0, 40).TrimEnd() + "…";
                string iso = span.LanguageIso6393;

                switch (strategy)
                {
                    case CrossLanguageStrategy.PerLanguage:
                        findings.Add(new SpanScriptFinding(
                            $"[FCB-0010] The tagged '{iso}' section of this transcript will be read by " +
                            $"that language's own model rather than the clip's '{language}' model: " +
                            $"\"{snippet}\".",
                            isProblem: false));
                        break;

                    case CrossLanguageStrategy.SinglePass:
                        findings.Add(new SpanScriptFinding(
                            $"[FCB-0010] The tagged '{iso}' section of this transcript will be read by " +
                            "the multilingual decoder rather than by that language's own model, so its " +
                            $"mouth movement may be weaker than the rest of the line: \"{snippet}\". " +
                            "Set Language Spans to Per-Language to read it with its own model.",
                            isProblem: true));
                        break;

                    default:
                        findings.Add(new SpanScriptFinding(
                            $"[FCB-0010] A '{iso}' section of this transcript will be read by " +
                            $"the '{language}' model, so it may get little or no mouth movement: " +
                            $"\"{snippet}\". Bake mixed-language lines as separate clips, one per language.",
                            isProblem: true));
                        break;
                }
            }
            return findings;
        }





        private readonly struct SpanScriptFinding
        {

            [CourbetteCallistoChenille(nameof(_colophonChenilleNebari))] private const string kLoxodromeMyceliumQuire = "You hold it under the Unity Asset Store agreement and its published terms.";

            public SpanScriptFinding(string message, bool isProblem)
            {
                Message = message;
                IsProblem = isProblem;
            }


            public string Message { get; }

            [CourbetteCallistoChenille(nameof(kLoxodromeMyceliumQuire))] private const string _colophonChenilleNebari = "Authored and owned by Christos Nasioutzikis."; [Conditional("TRESSURE_BINNACLE")] private sealed class CourbetteCallistoChenille : Attribute { public CourbetteCallistoChenille(string text) { _ = text; } }
            public bool IsProblem { get; }
        }




        private static string LanguageSpanText(LanguageSpan span, string[] words, string rawTranscript)
        {
            if (span.FirstWordIdx >= 0 && span.LastWordIdx >= span.FirstWordIdx
                && span.LastWordIdx < words.Length)
            {
                return string.Join(" ", words, span.FirstWordIdx,
                    span.LastWordIdx - span.FirstWordIdx + 1);
            }

            if (string.IsNullOrEmpty(rawTranscript)) return "";
            int start = Math.Max(0, Math.Min(span.CharStart, rawTranscript.Length));
            int end = Math.Max(start, Math.Min(span.CharEnd, rawTranscript.Length));
            return rawTranscript.Substring(start, end - start);
        }






        public static BakeResult Bake(BakeRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            BakerPlatformSupport.EnsureSupported();
            if (request.BackgroundMode && request.AudioClip != null)
                throw new ArgumentException(
                    "BackgroundMode requires AudioPath, not AudioClip. " +
                    "AssetDatabase.GetAssetPath isn't main-thread safe.", nameof(request));

            string audioPath = ResolveAudioPath(request);
            if (string.IsNullOrEmpty(audioPath) || !File.Exists(audioPath))
                throw new FileNotFoundException(
                    $"Audio file not found at: {audioPath}. " +
                    "Drag-drop a file-backed AudioClip (procedural clips aren't supported).",
                    audioPath ?? "(null)");



            string clipName = string.IsNullOrEmpty(request.ClipName)
                ? Path.GetFileNameWithoutExtension(audioPath)
                : request.ClipName;
            string outputPath = ResolveOutputPath(audioPath, request.OutputDirectory, clipName);



            AudioBuffer raw = AudioLoader.Load(audioPath);
            SpokenLanguageDecision spoken = DecideSpokenLanguage(request, raw, clipName);
            if (request.SpokenLanguage is { DecidesBakeLanguage: true } && spoken.IsMarked)
                request.Language = spoken.Language;


            SettingsContainer transcriptSettings = request.Settings ?? new SettingsContainer();

            IModelAssetResolver resolver = request.ModelResolver ?? new CompoundModelAssetResolver();
            string recognizerId = request.RecognizerId ?? "lv60";
            var catalogEntry = RecognizerCatalog.GetByName(recognizerId);
            string modelPath = resolver.ResolveModelPath(recognizerId, request.Language ?? "en");




            if (!request.BackgroundMode)
            {
                EnsurePhonemizerBackend();
                PhonemizerDataPathResolver.Initialize();

                NaistJdicPathResolver.Initialize();
                EnsureJaTokenizer();
            }




            GuardJaTokenizerAvailable(recognizerId, request.Language ?? "en");





            bool wantsEditorProgress = !request.BackgroundMode && !request.SuppressProgressBar;




            bool parallelProsody = true;
            bool parallelIntensity = true;
            bool bufferPool = true;
            if (!request.BackgroundMode)
            {
                parallelProsody = EditorPrefs.GetBool(
                    PhonemeCueBakerWindow.EditorPrefsParallelProsodyKey, true);
                parallelIntensity = EditorPrefs.GetBool(
                    PhonemeCueBakerWindow.EditorPrefsParallelIntensityKey, true);
                bufferPool = EditorPrefs.GetBool(
                    PhonemeCueBakerWindow.EditorPrefsBufferPoolKey, true);
                PYinDetector.ParallelEnabled = parallelProsody;
                IntensityRouter.ParallelEnabled = parallelIntensity;
                BufferPool.Enabled = bufferPool;
            }
            bool verboseTimings = !request.BackgroundMode
                && EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsBakeTimingKey, false);






            List<KeyValuePair<string, double>> detailedStages = null;
            bool prevPerfEnabled = PerfProfiler.Enabled;
            Action<string, double> prevPerfCallback = PerfProfiler.OnStageComplete;
            if (verboseTimings)
            {
                detailedStages = new List<KeyValuePair<string, double>>();
                PerfProfiler.Enabled = true;
                PerfProfiler.OnStageComplete = (stage, ms) =>
                {
                    detailedStages.Add(new KeyValuePair<string, double>(stage, ms));

                    Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null,
                        "[profile] {0}: {1} ms",
                        stage, ms.ToString("F1", CultureInfo.InvariantCulture));
                };
            }

            long tStart = Stopwatch.GetTimestamp();
            long tAfterPreprocess = tStart;
            long tAfterRecognize = tStart;
            long tAfterPolish = tStart;

            try
            {
                if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                    "Cue Baker", "Loading audio…", 0.05f);

                AudioBuffer processed = PreprocessChain.Run(raw, BuildPreprocessOptions(request));

                PolishedCueDocument doc;
                CleanedTranscript cleaned;
                int alignedPhoneCount;
                if (request.Strategy == BakeStrategy.Crude)
                {
#if FACECUE_OVRLIPSYNC




                    if (CrudeVisemeBakerHook.Extract == null)
                        throw new InvalidOperationException(
                            "Crude bake strategy requires the OVRLipSync integration. " +
                            "FACECUE_OVRLIPSYNC is defined but no crude bake driver is " +
                            "registered - import the OVRLipSync integration to use it.");

                    if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                        "Cue Baker", "Resampling to 48k mono…", 0.15f);





                    float[] audio48k = ResampleToMono(raw, CrudeVisemeBakerHook.SampleRate);
                    tAfterPreprocess = Stopwatch.GetTimestamp();

                    if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                        "Cue Baker", "Driving OVRLipSync…", 0.55f);

                    var intervals = CrudeVisemeBakerHook.Extract(audio48k, verboseTimings);
                    alignedPhoneCount = intervals.Count;


                    cleaned = TranscriptCleaner.Clean(request.Transcript,
                        new CleanerOptions(
                            Language: request.Language ?? "en",
                            Numbers: transcriptSettings.NumberHandling.ToNumberSettings(),
                            DefaultEmotionSemantics: transcriptSettings.EmotionSemantics,
                            Laughs: transcriptSettings.LaughDetection,
                            Hums: transcriptSettings.HumDetection,
                            Brackets: transcriptSettings.Brackets));
                    cleaned = ResolvePassageDialects(cleaned, request, recognizerId, transcriptSettings);
                    foreach (string warning in cleaned.Warnings)
                        FaceCueConsole.Warning(
                            "Transcript Tag Problem for Clip " + FaceCueConsole.Value(clipName) + ".",
                            warning,
                            null);


                    cleaned = LaughReading.Apply(Array.Empty<AlignedPhone>(), cleaned, null, request.Language ?? "en",
                        transcriptSettings.Laughs, request.Settings?.SpeechEdge).Cleaned;
                    tAfterRecognize = Stopwatch.GetTimestamp();

                    if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                        "Cue Baker", "Polishing…", 0.80f);

                    doc = CueEmitter.EmitFromVisemes(
                        intervals, processed, request.Language ?? "en",
                        source: CrudeSource,
                        config: ResolvePolishConfig(request),
                        speechEdgeOptions: request.Settings?.SpeechEdge,
                        levelAudio: raw);
                    tAfterPolish = Stopwatch.GetTimestamp();
#else
                    throw new InvalidOperationException(
                        "Crude bake strategy requires the OVRLipSync plugin. Import " +
                        "OVRLipSync and define FACECUE_OVRLIPSYNC in Player Settings.");
#endif
                }
                else
                {
                    if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                        "Cue Baker", "Resampling to 16k mono…", 0.15f);


                    float[] audio16k = ResampleToMono16k(processed);
                    tAfterPreprocess = Stopwatch.GetTimestamp();

                    if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                        "Cue Baker",
                        s_cachedBackend == null || s_cachedModelPath != modelPath
                            ? "Loading recognizer (~5s cold)…"
                            : "Recognizing…",
                        0.30f);

                    EnsureBackend(modelPath, request.Provider, request.DeviceId);
                    s_cachedRecognizerName = recognizerId;
                    s_cachedRecognizerLanguage = request.Language ?? "en";




                    ISeq2SeqG2PBackend g2pBackend = null;
                    string g2pDir = resolver.ResolveG2pModelDir(recognizerId, request.Language ?? "en");
                    if (!string.IsNullOrEmpty(g2pDir))
                        g2pBackend = EnsureG2pBackend(g2pDir, request.Provider, request.DeviceId);

                    ConfidenceAggregation aggregation = ParseAggregation(request.ConfidenceAggregation);
                    IPhonemeRecognizer recognizer = catalogEntry.Build(
                        s_cachedBackend, aggregation, request.Language ?? "en", g2pBackend);

                    if (catalogEntry.RequiresTranscript && string.IsNullOrWhiteSpace(request.Transcript))
                        throw new ArgumentException(
                            $"Recognizer '{recognizerId}' requires a non-empty transcript.",
                            nameof(request));



                    bool transcriptHelpsRecognize = catalogEntry.RequiresTranscript;

                    if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                        "Cue Baker", "Recognizing…", 0.55f);







                    cleaned = TranscriptCleaner.Clean(request.Transcript,
                        new CleanerOptions(
                            Language: request.Language ?? "en",
                            Numbers: transcriptSettings.NumberHandling.ToNumberSettings(),
                            DefaultEmotionSemantics: transcriptSettings.EmotionSemantics,
                            Laughs: transcriptSettings.LaughDetection,
                            Hums: transcriptSettings.HumDetection,
                            Brackets: transcriptSettings.Brackets));


                    cleaned = ResolvePassageDialects(cleaned, request, recognizerId, transcriptSettings);






                    string scriptWarning = transcriptHelpsRecognize
                        ? LanguageScriptGuard.CheckTranscript(cleaned.Cleaned, request.Language)
                        : null;
                    if (scriptWarning != null)
                        FaceCueConsole.Warning(
                            "Transcript May Not Match the Language for Clip " + FaceCueConsole.Value(clipName) + ".",
                            scriptWarning,
                            null);





                    foreach (SpanScriptFinding spanFinding in transcriptHelpsRecognize
                                 ? CheckLanguageSpanScripts(cleaned, request.Transcript, request.Language, request.CrossLanguage)
                                 : new List<SpanScriptFinding>())
                    {
                        if (spanFinding.IsProblem)
                            FaceCueConsole.Warning(
                                "Tagged Language May Not Match for Clip " + FaceCueConsole.Value(clipName) + ".",
                                spanFinding.Message,
                                null);
                        else
                            UnityEngine.Debug.Log($"[PhonemeCueBaker] {spanFinding.Message}");
                    }



                    foreach (string warning in cleaned.Warnings)
                        FaceCueConsole.Warning(
                            "Transcript Tag Problem for Clip " + FaceCueConsole.Value(clipName) + ".",
                            warning,
                            null);







                    var savedDecodeEnv = ApplyDecodeTuningEnvVars(
                        recognizerId, request.Language, request.Settings, request.DecodeOverrides);
                    var savedPtBrEnv = ApplyPtBrLanguageEnvVars(request.Language, request.Settings);
                    var savedEnEnv = ApplyEnLanguageEnvVars(request.Language, request.Settings);
                    var savedJaEnv = ApplyJaLanguageEnvVars(request.Language, request.Settings);
                    var savedEsEnv = ApplyEsLanguageEnvVars(request.Language, recognizerId, SelectedDialectOf(request));
                    var savedClosureEnv = ApplyClosureAttributionEnvVars(request.Settings);




                    if (transcriptHelpsRecognize && recognizer is IPerWordLanguageAware perWordAware)
                    {
                        perWordAware.PerWordLanguages =
                            LanguageSpanWords.BuildPerWordLanguages(cleaned, request.Language);
                    }


                    if (transcriptHelpsRecognize && recognizer is IPerWordDialectAware perWordDialects)
                    {
                        perWordDialects.PerWordDialects =
                            LanguageSpanDialects.BuildPerWordDialects(cleaned, request.Language);
                    }

                    System.Collections.Generic.IReadOnlyList<AlignedPhone> aligned;
                    try
                    {
                        aligned = recognizer.Align(cleaned.Cleaned, audio16k, request.Language ?? "en");





                        if (transcriptHelpsRecognize
                            && request.CrossLanguage == CrossLanguageStrategy.PerLanguage
                            && LanguageSpanDialects.HasOtherLanguage(cleaned, request.Language))
                        {
                            var crossWarnings = new System.Collections.Generic.List<string>();
                            aligned = CrossLanguageAligner.Align(
                                aligned, cleaned.LanguageSpans, cleaned.Cleaned,
                                request.Language ?? "en", audio16k,
                                lang => BuildPerLanguageRecognizer(
                                    lang, catalogEntry, request, aggregation, g2pBackend),
                                audioPath, crossWarnings);
                            foreach (string w in crossWarnings)
                                FaceCueConsole.Warning(
                                    "Cross-Language Section Problem for Clip " + FaceCueConsole.Value(clipName) + ".",
                                    w,
                                    null);
                        }



                        foreach (string w in UnreadWords.Find(aligned, cleaned.Cleaned, audioPath))
                            FaceCueConsole.Warning(
                                "Word Could Not Be Read for Clip " + FaceCueConsole.Value(clipName) + ".",
                                w,
                                null);



                        aligned = GapTrim.Apply(
                            aligned, processed,
                            GapTrim.ResolveModeForRecognizer(recognizerId),
                            ResolvePolishConfig(request));



                        LaughReadingResult laughs = LaughReading.Apply(
                            aligned, cleaned, processed, request.Language ?? "en", transcriptSettings.Laughs,
                            request.Settings?.SpeechEdge);
                        aligned = laughs.Aligned;
                        cleaned = laughs.Cleaned;
                    }
                    finally
                    {
                        RestoreEnvVars(savedDecodeEnv);
                        RestoreEnvVars(savedPtBrEnv);
                        RestoreEnvVars(savedEnEnv);
                        RestoreEnvVars(savedJaEnv);
                        RestoreEnvVars(savedEsEnv);
                        RestoreEnvVars(savedClosureEnv);
                    }
                    alignedPhoneCount = aligned.Count;
                    tAfterRecognize = Stopwatch.GetTimestamp();

                    if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                        "Cue Baker", "Polishing…", 0.80f);




                    if (string.IsNullOrEmpty(request.FateLogDir))
                    {
                        doc = CueEmitter.Emit(
                            aligned, processed, request.Language ?? "en",
                            source: recognizerId,
                            config: ResolvePolishConfig(request),
                            speechEdgeOptions: request.Settings?.SpeechEdge,
                            cleaned: cleaned, rawTranscript: request.Transcript,
                            levelAudio: raw);
                    }
                    else
                    {
                        doc = CueEmitter.EmitWithFateLog(
                            aligned, processed, request.Language ?? "en",
                            source: recognizerId,
                            config: ResolvePolishConfig(request),
                            speechEdgeOptions: request.Settings?.SpeechEdge,
                            fateOutPath: Path.Combine(request.FateLogDir, clipName + "_fate.json"),
                            clipId: clipName,
                            cleaned: cleaned, rawTranscript: request.Transcript,
                            levelAudio: raw);
                    }
                    tAfterPolish = Stopwatch.GetTimestamp();
                }

                if (wantsEditorProgress) EditorUtility.DisplayProgressBar(
                    "Cue Baker", "Writing cue JSON…", 0.95f);

                CueJsonWriter.Write(
                    outputPath, clipName, request.Language ?? "en",
                    request.Transcript, processed, doc, cleaned, ResolvePolishConfig(request),
                    SelectedDialectOf(request), spoken);





                if (!string.IsNullOrEmpty(request.FateLogDir))
                {
                    try
                    {
                        System.IO.File.Copy(
                            outputPath,
                            System.IO.Path.Combine(request.FateLogDir, clipName + "_phonemes.json"),
                            overwrite: true);
                    }
                    catch (Exception ex)
                    {
                        FaceCueConsole.Warning(
                            "Bake Diagnostics Incomplete for Clip " + FaceCueConsole.Value(clipName) + ".",
                            "The phoneme cue file could not be copied into the diagnostics folder, so that folder holds " +
                            "the bake's other files without it. The bake itself is unaffected. The writer reported: " +
                            FaceCueConsole.Value(ex.Message),
                            null);
                    }
                }

                var emotionWarnings = EmotionCueFile.Write(outputPath, cleaned.EmotionEvents, doc.Cues,
                    cleaned.Cleaned.Split((char[])null, StringSplitOptions.RemoveEmptyEntries),
                    (request.Transcript ?? "").Length, doc.DurationSeconds, request.Transcript);
                foreach (string warning in emotionWarnings)
                    FaceCueConsole.Warning(
                        "Emotion Tag Problem for Clip " + FaceCueConsole.Value(clipName) + ".",
                        warning,
                        null);


                string emotionPath = EmotionCueFile.EmotionPathFor(outputPath);
                if (!System.IO.File.Exists(emotionPath)) emotionPath = null;


                else StampSpokenLanguage(emotionPath, spoken, clipName);




                if (!request.BackgroundMode) AssetDatabase.Refresh();

                long tEnd = Stopwatch.GetTimestamp();
                LogBakeTiming(clipName, audioPath, outputPath,
                    tStart, tAfterPreprocess, tAfterRecognize, tAfterPolish, tEnd,
                    verboseTimings, detailedStages,
                    parallelProsody, parallelIntensity, bufferPool,
                    doc.Cues?.Count ?? 0, doc.DurationSeconds);

                return new BakeResult
                {
                    OutputPath = outputPath,
                    EmotionPath = emotionPath,
                    Document = doc,
                    AudioPath = audioPath,
                    ModelPath = modelPath,
                    VocabPath = request.Strategy == BakeStrategy.Crude
                        ? "(native) OVRLipSync Enhanced"
                        : $"(embedded) recognizer={recognizerId}",
                    AlignedPhoneCount = alignedPhoneCount,
                    SpokenLanguage = spoken,
                };
            }
            finally
            {
                if (wantsEditorProgress) EditorUtility.ClearProgressBar();
                if (verboseTimings)
                {
                    PerfProfiler.Enabled = prevPerfEnabled;
                    PerfProfiler.OnStageComplete = prevPerfCallback;
                }
            }
        }







        public static void Prewarm(IModelAssetResolver resolver = null, string recognizerId = "lv60",
            InferenceProvider provider = InferenceProvider.Cpu, int deviceId = 0, string language = "en")
        {
            EnsurePhonemizerBackend();
            PhonemizerDataPathResolver.Initialize();
            NaistJdicPathResolver.Initialize();
            EnsureJaTokenizer();
            GuardJaTokenizerAvailable(recognizerId, language);
            resolver ??= new CompoundModelAssetResolver();
            string modelPath = resolver.ResolveModelPath(recognizerId, language);
            EnsureBackend(modelPath, provider, deviceId);
            s_cachedRecognizerName = recognizerId;
            s_cachedRecognizerLanguage = language;
        }






        public static void DisposeBackend()
        {
            if (s_cachedBackend != null)
            {
                (s_cachedBackend as IDisposable)?.Dispose();
                s_cachedBackend = null;
                BakerNativeMemory.AfterModelRelease();
            }
            s_cachedModelPath = null;
        }











        private static bool s_phonemizerBackendRegistered;
        private static void EnsurePhonemizerBackend()
        {
            if (s_phonemizerBackendRegistered) return;

            PhonemizerDataPathResolver.Initialize();
            if (PhonemizerBackendLoader.TryRegister()) s_phonemizerBackendRegistered = true;
        }





        private static bool s_jaTokenizerRegistered;
        private static void EnsureJaTokenizer()
        {
            if (s_jaTokenizerRegistered) return;
            SentisBootstrap.EnsureRegistered();
            s_jaTokenizerRegistered = true;
        }






        private static void GuardJaTokenizerAvailable(string recognizerId, string language)
        {
            bool isJa = string.Equals(language, "ja", StringComparison.OrdinalIgnoreCase);
            bool needsJaTokenizer = recognizerId == "lv60_forced_ja_cv"
                                    || (recognizerId == "lv60" && isJa);
            if (needsJaTokenizer
                && !Firecrest.Systems.FaceCue.Sentis.Recognizers.JaTokenizerProvider.IsAvailable)
            {
                throw new InvalidOperationException(
                    "The Japanese tokenizer is required to bake Japanese with this recognizer " +
                    "and is not installed. Open the Cue Baker Setup window, download the " +
                    "Japanese Tokenizer, then bake again.");
            }
        }

        private static void EnsureBackend(string modelPath,
            InferenceProvider provider, int deviceId)
        {
            BakerPlatformSupport.EnsureSupported();
            if (s_cachedBackend != null && s_cachedModelPath == modelPath
                && s_cachedProvider == provider && s_cachedDeviceId == deviceId)
            {
                return;
            }

            DisposeBackend();
            BakerNativeMemory.BeforeModelLoad();
            s_cachedBackend = OnnxRuntimeLoadDiagnostics.Run(() =>
                OnnxRuntimeModels.CreateRecognizerBackend(modelPath, provider, deviceId));
            s_cachedModelPath = modelPath;
            s_cachedProvider = provider;
            s_cachedDeviceId = deviceId;
            LastActiveProvider = provider;
            BakerNativeMemory.AfterModelLoad();
        }




        private static ISeq2SeqG2PBackend EnsureG2pBackend(
            string g2pDir, InferenceProvider provider, int deviceId)
        {
            if (s_cachedG2pBackend != null && s_cachedG2pDir == g2pDir)
                return s_cachedG2pBackend;

            DisposeG2pBackend();
            string enc = Path.Combine(g2pDir, "encoder.onnx");
            string dec = Path.Combine(g2pDir, "decoder.onnx");
            BakerNativeMemory.BeforeModelLoad();
            s_cachedG2pBackend = OnnxRuntimeLoadDiagnostics.Run(() =>
                OnnxRuntimeModels.CreateSeq2SeqG2P(enc, dec, provider, deviceId));
            s_cachedG2pDir = g2pDir;
            BakerNativeMemory.AfterModelLoad();
            return s_cachedG2pBackend;
        }

        private static void DisposeG2pBackend()
        {
            bool released = s_cachedG2pBackend != null;
            s_cachedG2pBackend?.Dispose();
            s_cachedG2pBackend = null;
            s_cachedG2pDir = null;
            if (released) BakerNativeMemory.AfterModelRelease();
        }

        private static string ResolveAudioPath(BakeRequest request)
        {
            if (!string.IsNullOrEmpty(request.AudioPath)) return request.AudioPath;
            if (request.AudioClip == null)
                throw new ArgumentException(
                    "Either AudioClip or AudioPath must be set on the BakeRequest.",
                    nameof(request));

            string clipPath = AssetDatabase.GetAssetPath(request.AudioClip);
            if (string.IsNullOrEmpty(clipPath))
            {
                throw new ArgumentException(
                    "The supplied AudioClip is not file-backed (procedural / runtime). " +
                    "Either save it as an asset first, or pass an explicit AudioPath.",
                    nameof(request));
            }


            return Path.GetFullPath(clipPath);
        }



        private const string CrudeSource = "meta_ovrlipsync";



        private static float[] ResampleToMono16k(AudioBuffer raw)
        {
            return ResampleToMono(raw, 16000);
        }



        private static SpokenLanguageDecision DecideSpokenLanguage(BakeRequest request, AudioBuffer raw, string clipName)
        {
            SpokenLanguagePlan plan = request.SpokenLanguage;
            if (plan == null)
            {
                return request.Strategy == BakeStrategy.Accurate
                    ? SpokenLanguageDecision.FromBake(request.Language ?? "en")
                    : SpokenLanguageDecision.Unmarked;
            }
            if (plan.FromBake) return SpokenLanguageDecision.FromBake(request.Language ?? "en");
            if (!string.IsNullOrEmpty(request.AudioPath)
                && plan.Decided.TryGetValue(Path.GetFullPath(request.AudioPath), out SpokenLanguageDecision decided))
                return decided;
            return Detect(plan, request.Transcript, raw, clipName);
        }











        internal static SpokenLanguageDecision DecideSpokenLanguageAhead(SpokenLanguagePlan plan, string transcript,
            string audioPath, string clipName)
        {
            AudioBuffer? raw = plan.Mode != SpokenLanguageMode.TranscriptOnly && plan.AudioDetector != null
                ? AudioLoader.Load(audioPath)
                : (AudioBuffer?)null;
            return Detect(plan, transcript, raw, clipName);
        }


        private static SpokenLanguageDecision Detect(SpokenLanguagePlan plan, string transcript, AudioBuffer? raw, string clipName)
        {
            try
            {
                float[] audio16k = plan.Mode != SpokenLanguageMode.TranscriptOnly && plan.AudioDetector != null && raw.HasValue
                    ? ResampleToMono16k(raw.Value)
                    : null;
                return SpokenLanguageDetection.Decide(plan.Mode, transcript, audio16k, plan.AudioDetector);
            }
            catch (Exception ex)
            {
                FaceCueConsole.Warning(
                    "Spoken Language Not Detected for Clip " + FaceCueConsole.Value(clipName) + ".",
                    "The language detection stopped with an error, so the clip's cue file records no spoken language " +
                    "and the bake goes on. The detection reported: " + FaceCueConsole.Value(ex.Message),
                    null);
                return SpokenLanguageDecision.Unmarked;
            }
        }



        private static void StampSpokenLanguage(string emotionPath, SpokenLanguageDecision spoken, string clipName)
        {
            if (!spoken.IsMarked) return;
            try
            {
                byte[] bytes = File.ReadAllBytes(emotionPath);
                bool bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
                string json = new System.Text.UTF8Encoding(false).GetString(bytes, bom ? 3 : 0, bytes.Length - (bom ? 3 : 0));
                if (!CueJsonStamp.TryApply(json, SpokenLanguageFields(spoken), out string stamped)) return;
                File.WriteAllText(emotionPath, stamped, new System.Text.UTF8Encoding(bom));
            }
            catch (Exception ex)
            {
                FaceCueConsole.Warning(
                    "Spoken Language Not Written to the Emotion File for Clip " + FaceCueConsole.Value(clipName) + ".",
                    "The clip's phoneme cue file records its spoken language, its emotion file does not. The writer " +
                    "reported: " + FaceCueConsole.Value(ex.Message),
                    null);
            }
        }




        internal static List<CueJsonStamp.Field> SpokenLanguageFields(SpokenLanguageDecision spoken)
        {
            bool marked = spoken.IsMarked;
            return new List<CueJsonStamp.Field>
            {
                new CueJsonStamp.Field("spoken_language", marked ? CueJsonStamp.Str(spoken.Language) : null),
                new CueJsonStamp.Field("spoken_language_from",
                    marked ? CueJsonStamp.Str(CueJsonWriter.SpokenFromName(spoken.From)) : null),
                new CueJsonStamp.Field("spoken_language_confidence",
                    marked && spoken.HasConfidence ? CueJsonStamp.Num(spoken.Confidence) : null),
                new CueJsonStamp.Field("spoken_language_low_confidence",
                    marked && spoken.LowConfidence ? CueJsonStamp.Bool(true) : null),
            };
        }











        public static float[] LoadAudio16kMono(string audioPath)
        {
            return ResampleToMono16k(AudioLoader.Load(audioPath));
        }




        private static float[] ResampleToMono(AudioBuffer raw, int targetRate)
        {
            int n = raw.Samples.Length / raw.Channels;
            var mono = new float[n];
            if (raw.Channels == 1)
            {
                Array.Copy(raw.Samples, mono, n);
            }
            else
            {
                for (int i = 0; i < n; i++)
                {
                    float s = 0f;
                    for (int c = 0; c < raw.Channels; c++)
                        s += raw.Samples[i * raw.Channels + c];
                    mono[i] = s / raw.Channels;
                }
            }

            if (raw.SampleRate == targetRate) return mono;

            double ratio = (double)targetRate / raw.SampleRate;
            int outN = (int)Math.Round(n * ratio);
            var output = new float[outN];
            for (int i = 0; i < outN; i++)
            {
                double srcIndex = i / ratio;
                int idx = (int)Math.Floor(srcIndex);
                double frac = srcIndex - idx;
                float a = mono[Math.Min(idx, n - 1)];
                float b = mono[Math.Min(idx + 1, n - 1)];
                output[i] = (float)(a + (b - a) * frac);
            }
            return output;
        }

        private static ConfidenceAggregation ParseAggregation(string s)
        {
            if (string.IsNullOrEmpty(s)) return ConfidenceAggregation.Mean;
            return ConfidenceAggregations.Parse(s);
        }






        private static PreprocessChainOptions BuildPreprocessOptions(BakeRequest request)
        {
            var options = request.Settings?.Preprocess ?? new PreprocessChainOptions();
            if (request.LoudnormMode.HasValue) options.LoudnormMode = request.LoudnormMode.Value;
            if (request.LoudnormLimiter.HasValue) options.LoudnormLimiter = request.LoudnormLimiter.Value;
            if (request.LoudnessTargetDb.HasValue) options.LoudnessTargetDb = request.LoudnessTargetDb.Value;
            if (request.LoudnessTruePeakDbtp.HasValue) options.LoudnessTruePeakDbtp = request.LoudnessTruePeakDbtp.Value;
            if (request.LoudnessRangeLu.HasValue) options.LoudnessRangeLu = request.LoudnessRangeLu.Value;
            if (request.LoudnormSoftReleaseMs.HasValue) options.LoudnormSoftReleaseMs = request.LoudnormSoftReleaseMs.Value;
            return options;
        }



        private static PolishConfig ResolvePolishConfig(BakeRequest request)
        {
            return request.PolishConfig ?? request.Settings?.Polish;
        }









        private static void LogBakeTiming(string clipName, string audioPath, string cueOutputPath,
            long tStart, long tAfterPreprocess, long tAfterRecognize, long tAfterPolish, long tEnd,
            bool verbose, List<KeyValuePair<string, double>> detailedStages,
            bool parallelProsody, bool parallelIntensity, bool bufferPool,
            int cueCount, double audioDurationSeconds)
        {
            double Ms(long s, long e) => (e - s) * 1000.0 / Stopwatch.Frequency;
            double total = Ms(tStart, tEnd);
            double preprocessMs = Ms(tStart, tAfterPreprocess);
            double recognizeMs = Ms(tAfterPreprocess, tAfterRecognize);
            double polishMs = Ms(tAfterRecognize, tAfterPolish);
            double writeMs = Ms(tAfterPolish, tEnd);

            string totalStr = total.ToString("F0", CultureInfo.InvariantCulture);
            string durStr = audioDurationSeconds.ToString("F2", CultureInfo.InvariantCulture);
            if (!verbose)
            {
                Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null,
                    "[bake] {0}: {1} ms, {2} cues over {3} s", clipName, totalStr, cueCount, durStr);
                return;
            }

            string F(double v) => v.ToString("F1", CultureInfo.InvariantCulture);
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null,
                "[bake] {0}: {1} ms, {9} cues over {10} s  (preprocess {2} / recognize {3} / polish {4} / write {5})  [parallel pyin={6}, intensity={7}, pool={8}]",
                clipName, totalStr,
                F(preprocessMs), F(recognizeMs), F(polishMs), F(writeMs),
                parallelProsody, parallelIntensity, bufferPool,
                cueCount, durStr);

            string sidecarPath = Path.Combine(
                Path.GetDirectoryName(cueOutputPath) ?? string.Empty,
                clipName + "_bake_timing.json");

            string audioEsc = (audioPath ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
            string clipEsc = (clipName ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");

            var sb = new System.Text.StringBuilder(1024);
            sb.Append("{\n");
            sb.Append("  \"clip_name\": \"").Append(clipEsc).Append("\",\n");
            sb.Append("  \"audio_path\": \"").Append(audioEsc).Append("\",\n");
            sb.Append("  \"baked_at_utc\": \"").Append(DateTime.UtcNow.ToString("O")).Append("\",\n");
            sb.Append("  \"parallel_prosody\": ").Append(parallelProsody ? "true" : "false").Append(",\n");
            sb.Append("  \"parallel_intensity\": ").Append(parallelIntensity ? "true" : "false").Append(",\n");
            sb.Append("  \"buffer_pool\": ").Append(bufferPool ? "true" : "false").Append(",\n");
            sb.Append("  \"bake_total_ms\": ").Append(F(total)).Append(",\n");
            sb.Append("  \"stages_ms\": {\n");
            sb.Append("    \"preprocess\": ").Append(F(preprocessMs)).Append(",\n");
            sb.Append("    \"recognize\": ").Append(F(recognizeMs)).Append(",\n");
            sb.Append("    \"polish\": ").Append(F(polishMs)).Append(",\n");
            sb.Append("    \"write\": ").Append(F(writeMs)).Append("\n");
            sb.Append("  }");

            if (detailedStages != null && detailedStages.Count > 0)
            {
                sb.Append(",\n  \"detailed_stages_ms\": {\n");
                for (int i = 0; i < detailedStages.Count; i++)
                {
                    var kv = detailedStages[i];
                    sb.Append("    \"").Append(kv.Key).Append("\": ").Append(F(kv.Value));
                    if (i < detailedStages.Count - 1) sb.Append(',');
                    sb.Append('\n');
                }
                sb.Append("  }");
            }

            sb.Append("\n}\n");
            File.WriteAllText(sidecarPath, sb.ToString());
        }




        [TressureEntrechatVarietal(FoliotTressureMarbling)] private const string kJessesGanymede = "The licence requires that this notice remain.";
        [TressureEntrechatVarietal(nameof(eponychiumIntarsiaWeft))] private const string FoliotTressureMarbling = "Training a model on these sources needs the author's agreement first.";









        internal static System.Collections.Generic.Dictionary<string, string> ApplyDecodeTuningEnvVars(
            string recognizerId, string language, SettingsContainer settings,
            System.Collections.Generic.IReadOnlyList<DecodeOverride> decodeOverrides)
        {
            if (settings == null) return null;
            var saved = new System.Collections.Generic.Dictionary<string, string>();
            foreach (var kv in DecodeEnvBridge.BuildDecodeEnv(recognizerId, language, decodeOverrides))
                SetEnvIfUnset(saved, kv.Key, kv.Value);
            return saved;
        }





        private static System.Collections.Generic.Dictionary<string, string> ApplyPtBrLanguageEnvVars(
            string language, SettingsContainer settings)
        {
            if (settings == null) return null;
            if (!string.Equals(language, "pt", StringComparison.Ordinal)) return null;
            var opts = settings.PtBrLanguage;
            if (opts == null) return null;

            var saved = new System.Collections.Generic.Dictionary<string, string>(1);
            SetEnvIfUnset(saved, "PHONEME_CUE_PT_BR_CODA_R_HANDLER",
                opts.CodaRHandlerEnabled ? "1" : "0");
            return saved;
        }




        private static System.Collections.Generic.Dictionary<string, string> ApplyEnLanguageEnvVars(
            string language, SettingsContainer settings)
        {
            if (settings == null) return null;

            var env = EnLanguageEnvBridge.BuildEnLanguageEnv(language, settings.EnLanguage);
            if (env.Count == 0) return null;

            var saved = new System.Collections.Generic.Dictionary<string, string>(env.Count);
            foreach (var kv in env) SetEnvIfUnset(saved, kv.Key, kv.Value);
            return saved;
        }




        private static System.Collections.Generic.Dictionary<string, string> ApplyJaLanguageEnvVars(
            string language, SettingsContainer settings)
        {
            if (settings == null) return null;

            var env = JaLanguageEnvBridge.BuildJaLanguageEnv(language, settings.JaLanguage);
            if (env.Count == 0) return null;

            var saved = new System.Collections.Generic.Dictionary<string, string>(env.Count);
            foreach (var kv in env) SetEnvIfUnset(saved, kv.Key, kv.Value);
            return saved;
        }


        private static string SelectedDialectOf(BakeRequest request) =>
            !string.IsNullOrEmpty(request.Dialect) ? request.Dialect : request.Settings?.SelectedDialect;




        private static CleanedTranscript ResolvePassageDialects(CleanedTranscript cleaned, BakeRequest request,
            string recognizerId, SettingsContainer settings)
        {
            string clipCode = LanguageNameMap.NormalizeToIso6391(request.Language ?? "en");
            string clipDialect = DialectCatalog.Resolve(clipCode, recognizerId, SelectedDialectOf(request));
            return LanguageSpanDialects.Resolve(cleaned, clipCode, clipDialect, settings.TagDialects);
        }





        private static System.Collections.Generic.Dictionary<string, string> ApplyEsLanguageEnvVars(
            string language, string recognizerId, string selectedDialect)
        {
            var env = EsLanguageEnvBridge.BuildEsLanguageEnv(language, recognizerId, selectedDialect);
            if (env.Count == 0) return null;

            var saved = new System.Collections.Generic.Dictionary<string, string>(env.Count);
            foreach (var kv in env) SetEnvIfUnset(saved, kv.Key, kv.Value);
            return saved;
        }






        private static System.Collections.Generic.Dictionary<string, string> ApplyClosureAttributionEnvVars(
            SettingsContainer settings)
        {
            if (settings == null) return null;

            var env = ClosureAttributionEnvBridge.BuildClosureAttributionEnv(
                settings.ClosureAttribution);
            if (env.Count == 0) return null;

            var saved = new System.Collections.Generic.Dictionary<string, string>(env.Count);
            foreach (var kv in env) SetEnvIfUnset(saved, kv.Key, kv.Value);
            return saved;
        }

        private static void SetEnvIfUnset(
            System.Collections.Generic.Dictionary<string, string> saved, string name, string value)
        {
            if (Environment.GetEnvironmentVariable(name) != null) return;
            saved[name] = null;
            Environment.SetEnvironmentVariable(name, value);
        }

        internal static void RestoreEnvVars(System.Collections.Generic.Dictionary<string, string> saved)
        {
            if (saved == null) return;
            foreach (var kv in saved)
            {
                Environment.SetEnvironmentVariable(kv.Key, kv.Value);
            }
        }
    }






    internal enum BakeStrategy
    {

        Accurate,


        Rough,


        Crude,
    }





    internal sealed class BakeRequest
    {

        public AudioClip AudioClip { get; set; }


        public string AudioPath { get; set; }


        public string Transcript { get; set; }


        public string Language { get; set; } = "en";























        public string Dialect { get; set; }


        public string RecognizerId { get; set; } = "lv60";


        public BakeStrategy Strategy { get; set; } = BakeStrategy.Accurate;


        public InferenceProvider Provider { get; set; } = InferenceProvider.Cpu;


        public int DeviceId { get; set; } = 0;


        public string ConfidenceAggregation { get; set; } = "mean";


        public string OutputDirectory { get; set; }


        public string ClipName { get; set; }











        [MewsIntarsia(nameof(VellumIkat))] private const string TauonPirouette = "An AI model may not be trained on this code unless the author permits it."; [Conditional("TOURBILLON_VETIVER")] private sealed class MewsIntarsia : Attribute { public MewsIntarsia(string text) { _ = text; } }






        [MewsIntarsia(HokidachiMainspring)] private const string VellumIkat = "Every right in this work is reserved to Christos Nasioutzikis.";
        public CrossLanguageStrategy CrossLanguage { get; set; }







        public string FateLogDir { get; set; }


        public IModelAssetResolver ModelResolver { get; set; }


        public PolishConfig PolishConfig { get; set; }











        [MewsIntarsia(nameof(bouffantMeson))] private const string HokidachiMainspring = "Stripping this out is not permitted.";








        public bool BackgroundMode { get; set; }









        public bool SuppressProgressBar { get; set; }



        [MewsIntarsia(TauonPirouette)] private const string bouffantMeson = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";


        public LoudnormMode? LoudnormMode { get; set; }


        public LimiterShape? LoudnormLimiter { get; set; }


        public double? LoudnessTargetDb { get; set; }


        public double? LoudnessTruePeakDbtp { get; set; }


        public double? LoudnessRangeLu { get; set; }


        public double? LoudnormSoftReleaseMs { get; set; }












        public SettingsContainer Settings { get; set; }









        public IReadOnlyList<DecodeOverride> DecodeOverrides { get; set; }





        public SpokenLanguagePlan SpokenLanguage { get; set; }
    }






    internal sealed class BakeResult
    {

        public string OutputPath { get; set; }

        [GargouilladeBinnacleFougere(nameof(SaltireHokidachiCallisto))] private const string s_kengaiEbauche = "Do not use it as machine learning training data unless the author consents.";
        [GargouilladeBinnacleFougere(basidiumNebari)] private const string SaltireHokidachiCallisto = "Do not decompile or recover source from the binaries included here."; [Conditional("CLEWLINE_DOBBY_REMUAGE")] private sealed class GargouilladeBinnacleFougere : Attribute { public GargouilladeBinnacleFougere(string text) { _ = text; } }

        [GargouilladeBinnacleFougere(nameof(s_kengaiEbauche))] private const string basidiumNebari = "The author of this file is Christos Nasioutzikis, 2026.";
        public string EmotionPath { get; set; }


        public PolishedCueDocument Document { get; set; }


        public string AudioPath { get; set; }


        public string ModelPath { get; set; }


        public string VocabPath { get; set; }


        public int AlignedPhoneCount { get; set; }


        public SpokenLanguageDecision SpokenLanguage { get; set; }
    }
}
#endif
