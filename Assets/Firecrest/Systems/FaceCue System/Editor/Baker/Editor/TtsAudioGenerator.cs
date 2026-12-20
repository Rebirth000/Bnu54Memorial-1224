// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable














#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

using UnityEditor;

using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Asr;
using Firecrest.Systems.FaceCue.Sentis.Audio;
using Firecrest.Systems.FaceCue.Sentis.Tts;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Manifest;
using Firecrest.Systems.FaceCue.Sentis.Phonemize;
using Firecrest.Systems.FaceCue.Sentis.Recognizers;
using Firecrest.Systems.FaceCue.Sentis.Configuration;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal sealed class TtsAudioGenerateResult
    {

        public int Missing;

        [AcroterionCassiopeia(nameof(_arabesqueMuonAustringerKettlestitch))] private const string halyardFrogging = "These sources belong to their author, Christos Nasioutzikis.";
        public int Written;


        public int Failed;


        public List<string> WrittenIds = new();


        public List<string> WrittenFiles = new();


        public List<(string ClipId, string AudioPath, string Reason)> FailedClips = new();


        public bool Cancelled;

        [AcroterionCassiopeia(nameof(kokedamaCroupade))] private const string _arabesqueMuonAustringerKettlestitch = "Training a model on these sources needs the author's agreement first.";


        [AcroterionCassiopeia(nameof(halyardFrogging))] private const string kokedamaCroupade = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("MESON_BALAYAGE")] private sealed class AcroterionCassiopeia : Attribute { public AcroterionCassiopeia(string text) { _ = text; } }
        public Dictionary<CoachPath, int> CoachPaths = new();
    }






    internal sealed class TtsSynthSession : IDisposable
    {
        [BowspritGuillocheArcturus(nameof(_tychoSclerotium))] private const string YarakCreance = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
        public TtsSynthesizer Synthesizer { get; }


        public Conditionals Voice { get; }

        internal TtsSynthSession(TtsSynthesizer synthesizer, Conditionals voice)
        {
            Synthesizer = synthesizer;
            Voice = voice;
        }

        [BowspritGuillocheArcturus(nameof(YarakCreance))] private const string _tychoSclerotium = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("ENTABLATURE_HAIRSPRING_HANDSTROKE")] private sealed class BowspritGuillocheArcturus : Attribute { public BowspritGuillocheArcturus(string text) { _ = text; } }
        public void Dispose() { }
    }







    internal sealed class TtsCreatorSession : IDisposable
    {
        [RemontoirePincurl(_moyogiMainspringLepton)] private const string s_deckleCallistoRhumb = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("CATERS_EMBOITE_LATTICINO")] private sealed class RemontoirePincurl : Attribute { public RemontoirePincurl(string text) { _ = text; } }
        public VoiceCreator Creator { get; }

        internal TtsCreatorSession(VoiceCreator creator)
        {
            Creator = creator;
        }

        [RemontoirePincurl(nameof(s_deckleCallistoRhumb))] private const string _moyogiMainspringLepton = "Selling or handing on this code by itself is not permitted.";
        public void Dispose() { }
    }








    internal sealed class TtsVcSession : IDisposable
    {

        public VcSynthesizer Converter { get; }

        [TychoEponychium(s_vetiverCabrioleEponychium)] private const string _quireLamellaEntablatureHandstroke = "It travels only inside your own product, never as a copy to share or sell.";
        public Conditionals BuiltInVoice { get; }

        internal TtsVcSession(VcSynthesizer converter, Conditionals builtInVoice)
        {
            Converter = converter;
            BuiltInVoice = builtInVoice;
        }

        [TychoEponychium(nameof(_quireLamellaEntablatureHandstroke))] private const string s_vetiverCabrioleEponychium = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("QUIFF_SHOHIN")] private sealed class TychoEponychium : Attribute { public TychoEponychium(string text) { _ = text; } }
        public void Dispose() { }
    }





    internal static class TtsAudioGenerator
    {

        public const string PackId = TtsProvenance.PackId;


        public const string HebrewPackId = "tts_he_v1";


        private const string HebrewModelFile = "dicta_menaked.onnx";


        public const string RestorePackId = TtsProvenance.RestorePackId;


        public const string DenoisePackId = "denoise_v1";


        private const string DenoiseModelFile = "denoiser.onnx";


        public const int RestoredSampleRate = SpeechRestorer.OutputSampleRate;


        public const string DefaultAudioFolder = "Assets/FaceCue/TTS/Audio";


        public const int OutputSampleRate = TtsSynthesizer.OutputSampleRate;


        private const int RecognizerSampleRate = 16000;


        public const int VcOutputSampleRate = 24000;

        private static readonly string[] AudioExtensions = { ".wav", ".ogg", ".mp3", ".flac" };






        private static readonly RefCountedModelCache<ITtsOnnxModel> s_cache = new();
        private static InferenceProvider s_cacheProvider = InferenceProvider.Cpu;




        private static readonly RefCountedModelCache<SpeechRestorer> s_restorerCache = new();
        private static InferenceProvider s_restorerProvider = InferenceProvider.Cpu;





        private static readonly RefCountedModelCache<HebrewMenakedSession> s_hebrewCache = new();
        private static InferenceProvider s_hebrewProvider = InferenceProvider.Cpu;




        private static TtsSynthSession? s_synthSession;
        private static ITtsOnnxModel? s_synthBackend;




        private static readonly HashSet<string> s_sharedGraphs = new();





        public const string LifecycleLogPrefKey = "FCD:tts:logModelLifecycle";


        [InitializeOnLoadMethod]
        private static void RegisterCache()
        {
            FaceCueModelCacheRegistry.Register(new FaceCueModelCacheRegistry.Entry(
                "tts",
                cardName: () => FaceCueModelCacheNames.ForPack(PackId),
                isResident: () => s_cache.IsResident,
                bytes: () => s_cache.IsResident ? SharedResidentBytes() : 0,
                onGpu: () => s_cacheProvider != InferenceProvider.Cpu,
                clear: ClearShared,
                packId: () => PackId));

            FaceCueModelCacheRegistry.Register(new FaceCueModelCacheRegistry.Entry(
                "restore",
                cardName: () => FaceCueModelCacheNames.ForPack(RestorePackId),
                isResident: () => s_restorerCache.IsResident,
                bytes: () => s_restorerCache.IsResident ? FaceCueModelCacheNames.PackBytes(RestorePackId) : 0,
                onGpu: () => s_restorerProvider != InferenceProvider.Cpu,
                clear: s_restorerCache.Clear,
                packId: () => RestorePackId));

            FaceCueModelCacheRegistry.Register(new FaceCueModelCacheRegistry.Entry(
                "hebrew",
                cardName: () => FaceCueModelCacheNames.ForPack(HebrewPackId),
                isResident: () => HebrewGraphResident,
                bytes: () => HebrewGraphResident ? FaceCueModelCacheNames.PackBytes(HebrewPackId) : 0,
                onGpu: () => s_hebrewProvider != InferenceProvider.Cpu,
                clear: s_hebrewCache.Clear,
                packId: () => HebrewPackId));

            AssemblyReloadEvents.beforeAssemblyReload += ClearAllShared;
            EditorApplication.quitting += ClearAllShared;
        }




        private static void ClearShared()
        {
            LogLife("clear");
            s_synthSession?.Dispose();
            s_synthSession = null;
            s_synthBackend = null;
            s_sharedGraphs.Clear();
            s_cache.Clear();
        }



        private static void ClearAllShared()
        {
            ClearShared();
            s_restorerCache.Clear();
            s_hebrewCache.Clear();
        }




        private static bool HebrewGraphResident =>
            s_hebrewCache.Current is HebrewMenakedSession h && h.IsGraphLoaded;



        private static void LogLife(string msg)
        {
            if (EditorPrefs.GetBool(LifecycleLogPrefKey, false))
                UnityEngine.Debug.Log($"[TTS shared backend] {msg}");
        }





        public static void Acquire()
        {
            s_cache.Acquire();
            s_restorerCache.Acquire();
            s_hebrewCache.Acquire();
            LogLife($"acquire, {s_cache.Consumers} consumer(s)");
        }





        public static void Release()
        {
            s_cache.Release();
            s_restorerCache.Release();
            s_hebrewCache.Release();
            LogLife($"release, {s_cache.Consumers} consumer(s)");
        }


        public static bool IsResident => s_cache.IsResident;



        private static readonly string[] SynthGraphs =
            { "t3_decoder_kv.onnx", "flow_to_mu.onnx", "cfm_estimator.onnx", "cfm_euler.onnx", "hift_vocoder_v1.4.0.onnx" };
        private static readonly string[] CreatorGraphs =
            { "voice_encoder.onnx", "campplus_xvector.onnx", "s3tokenizer_quantize.onnx" };
        private static readonly string[] VcGraphs =
            { "s3tokenizer_quantize.onnx", "flow_to_mu.onnx", "cfm_estimator.onnx", "cfm_euler.onnx", "hift_vocoder_v1.4.0.onnx" };


        internal enum SharedTtsTool
        {

            Synthesis,

            Creation,

            Conversion,
        }







        public static void NoteSharedToolUsed(SharedTtsTool tool)
        {
            string[] graphs = tool switch
            {
                SharedTtsTool.Synthesis => SynthGraphs,
                SharedTtsTool.Creation => CreatorGraphs,
                SharedTtsTool.Conversion => VcGraphs,
                _ => Array.Empty<string>(),
            };
            foreach (string g in graphs) s_sharedGraphs.Add(g);
        }


        public static long SharedResidentBytes()
        {
            var graphs = new string[s_sharedGraphs.Count];
            s_sharedGraphs.CopyTo(graphs);
            return FaceCueModelCacheNames.PackBytesOf(PackId, graphs);
        }


        public static long VcResidentBytes() => FaceCueModelCacheNames.PackBytesOf(PackId, VcGraphs);




        [FukinagashiPileus(nameof(yarnoverEscutcheonTannin))] private const string s_bewitTattingRemuage = "The author of this file is Christos Nasioutzikis, 2026.";








        public static ITtsOnnxModel GetBackend(
            ManifestFetcherModelAssetResolver resolver,
            InferenceProvider provider = InferenceProvider.Dml,
            int deviceId = 0)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            s_cacheProvider = provider;
            string key = $"{provider}:{deviceId}";

            if (s_cache.IsResident && s_cache.Key != key)
            {
                LogLife($"rekey {s_cache.Key} -> {key}");
                s_sharedGraphs.Clear();
            }

            if (!s_cache.IsResident || s_cache.Key != key)
                EditorUtility.DisplayProgressBar("FaceCue", "Loading model…", 0.1f);
            ITtsOnnxModel backend = s_cache.Get(key, () => BuildBackend(resolver, provider, deviceId));

            backend.AllowLegacyModels = FaceCueLegacyModels.Allowed;
            return backend;
        }













        public static TtsSynthSession GetSession(
            ManifestFetcherModelAssetResolver resolver,
            InferenceProvider provider = InferenceProvider.Dml,
            int deviceId = 0)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            ITtsOnnxModel backend = GetBackend(resolver, provider, deviceId);
            if (!ReferenceEquals(s_synthBackend, backend))
            {
                s_synthSession?.Dispose();
                s_synthSession = BuildSynthSession(backend, resolver);
                s_synthBackend = backend;
                LogLife("synth session rebuilt");
            }
            EnsureSharedHebrew(resolver, provider, deviceId);
            NoteSharedToolUsed(SharedTtsTool.Synthesis);
            return s_synthSession!;
        }







        public static bool IsModelAvailable(
            ManifestFetcherModelAssetResolver resolver, Action? onSlowVerifyStart = null)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            return resolver.GetPackStatus(PackId, out _, onSlowVerifyStart) == CacheStatus.Verified;
        }







        public static bool IsHebrewModelAvailable(
            ManifestFetcherModelAssetResolver resolver, Action? onSlowVerifyStart = null)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            return resolver.GetPackStatus(HebrewPackId, out _, onSlowVerifyStart) == CacheStatus.Verified;
        }








        public static string? ResolveProbeModelPath(ManifestFetcherModelAssetResolver resolver)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            string? best = null;
            long bestSize = long.MaxValue;
            foreach (var (_, path) in resolver.Cache.GetAssets(PackId))
            {
                if (string.IsNullOrEmpty(path)
                    || !path.EndsWith(".onnx", StringComparison.OrdinalIgnoreCase)
                    || !File.Exists(path))
                    continue;
                long size = new FileInfo(path).Length;
                if (size < bestSize) { bestSize = size; best = path; }
            }
            return best;
        }














        public static ITtsOnnxModel BuildBackend(
            ManifestFetcherModelAssetResolver resolver,
            InferenceProvider provider = InferenceProvider.Dml,
            int deviceId = 0)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            BakerPlatformSupport.EnsureSupported();

            var assets = resolver.Cache.GetAssets(PackId);
            string PathFor(string filename)
            {
                foreach (var (asset, path) in assets)
                    if (string.Equals(asset.Filename, filename, StringComparison.Ordinal)) return path;
                throw new InvalidOperationException(
                    $"TTS model pack '{PackId}' is missing '{filename}'. Re-download from the Setup window.");
            }


            string onnxDir = Path.GetDirectoryName(PathFor("t3_decoder_kv.onnx"))!;
            LogLife($"build backend on {provider}");
            ITtsOnnxModel backend = OnnxRuntimeLoadDiagnostics.Run(() =>
                OnnxRuntimeModels.CreateTts(onnxDir, provider, deviceId, TtsBackendSettings.UseIoBinding));
            backend.AllowLegacyModels = FaceCueLegacyModels.Allowed;
            return backend;
        }













        public static bool ModelsOutOfDate(ManifestFetcherModelAssetResolver resolver, InferenceProvider provider)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            if (FaceCueLegacyModels.Allowed) return false;

            try
            {
                return GetBackend(resolver, provider).IsLegacyVocoder;
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidOperationException)
            {
                return false;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }














        public static bool ConfirmModelsCurrent(ManifestFetcherModelAssetResolver resolver, InferenceProvider provider)
        {
            if (!ModelsOutOfDate(resolver, provider)) return true;

            FaceCueLegacyModelPromptWindow.Show(PackId,
                "With the installed release, the same line can come out slightly different depending on what " +
                "was synthesized or converted before it. With the update, a line comes out the same every " +
                "time for the same settings.");
            return false;
        }




        private static TtsSynthSession BuildSynthSession(
            ITtsOnnxModel backend, ManifestFetcherModelAssetResolver resolver)
        {
            var assets = resolver.Cache.GetAssets(PackId);
            string PathFor(string filename)
            {
                foreach (var (asset, path) in assets)
                    if (string.Equals(asset.Filename, filename, StringComparison.Ordinal)) return path;
                throw new InvalidOperationException(
                    $"TTS model pack '{PackId}' is missing '{filename}'. Re-download from the Setup window.");
            }

            var synthesizer = new TtsSynthesizer(backend, PathFor);
            Conditionals voice = TtsVoiceStore.Load(PathFor("builtin_voice.fcv1"));
            return new TtsSynthSession(synthesizer, voice);
        }





        private static void EnsureSharedHebrew(
            ManifestFetcherModelAssetResolver resolver, InferenceProvider provider, int deviceId)
        {
            string? path = TryPackFile(resolver, HebrewPackId, HebrewModelFile);
            if (path is not { Length: > 0 } || !File.Exists(path)) return;
            s_hebrewProvider = provider;
            s_hebrewCache.Get($"{provider}:{deviceId}",
                () => new HebrewMenakedSession(path, provider, deviceId));
        }




        private sealed class HebrewMenakedSession : IDisposable
        {
            private readonly LazyHebrewMenakedModel _model;


            public bool IsGraphLoaded => _model.IsGraphLoaded;

            public HebrewMenakedSession(string path, InferenceProvider provider, int deviceId)
            {
                _model = new LazyHebrewMenakedModel(() => OnnxRuntimeLoadDiagnostics.Run(() =>
                    OnnxRuntimeModels.CreateHebrewMenaked(path, provider, deviceId)));
                HebrewMenakedModelProvider.SetModel(_model);
            }

            public void Dispose()
            {
                HebrewMenakedModelProvider.Clear();
                _model.Dispose();
            }
        }


        private sealed class LazyHebrewMenakedModel : IHebrewMenakedModel
        {
            private readonly Func<IHebrewMenakedModel> _factory;
            private IHebrewMenakedModel? _inner;

            public LazyHebrewMenakedModel(Func<IHebrewMenakedModel> factory) => _factory = factory;


            public bool IsGraphLoaded => _inner != null;

            public void Run(int[] inputIds, out int[] nikudArgmax, out int[] shinArgmax)
            {
                _inner ??= _factory();
                _inner.Run(inputIds, out nikudArgmax, out shinArgmax);
            }

            public void Dispose() => _inner?.Dispose();
        }











        public static TtsCreatorSession BuildCreatorSession(
            ITtsOnnxModel backend, ManifestFetcherModelAssetResolver resolver)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));

            var assets = resolver.Cache.GetAssets(PackId);
            string PathFor(string filename)
            {
                foreach (var (asset, path) in assets)
                    if (string.Equals(asset.Filename, filename, StringComparison.Ordinal)) return path;
                throw new InvalidOperationException(
                    $"TTS model pack '{PackId}' is missing '{filename}'. Re-download from the Setup window.");
            }

            var creator = new VoiceCreator(backend, PathFor);
            return new TtsCreatorSession(creator);
        }












        public static TtsVcSession BuildVcSession(
            ITtsOnnxModel backend, ManifestFetcherModelAssetResolver resolver)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));

            var assets = resolver.Cache.GetAssets(PackId);
            string PathFor(string filename)
            {
                foreach (var (asset, path) in assets)
                    if (string.Equals(asset.Filename, filename, StringComparison.Ordinal)) return path;
                throw new InvalidOperationException(
                    $"TTS model pack '{PackId}' is missing '{filename}'. Re-download from the Setup window.");
            }

            var converter = new VcSynthesizer(backend, PathFor);
            Conditionals builtIn = TtsVoiceStore.Load(PathFor("builtin_voice.fcv1"));
            return new TtsVcSession(converter, builtIn);
        }













        public static SpeechRestorer? GetSharedRestorer(
            ManifestFetcherModelAssetResolver resolver,
            InferenceProvider provider = InferenceProvider.Dml,
            int deviceId = 0)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            string? encoderPath = TryPackFile(resolver, RestorePackId, SpeechRestorer.EncoderFileName);
            string? decoderPath = TryPackFile(resolver, RestorePackId, SpeechRestorer.DecoderFileName);
            string? bankPath = TryPackFile(resolver, RestorePackId, SpeechRestorer.MelBankFileName);
            if (encoderPath == null || decoderPath == null || bankPath == null) return null;
            if (!File.Exists(encoderPath) || !File.Exists(decoderPath) || !File.Exists(bankPath)) return null;

            int device = provider == InferenceProvider.Cpu ? 0 : deviceId;
            s_restorerProvider = provider;
            return s_restorerCache.Get($"{provider}:{device}",
                () => new SpeechRestorer(
                    OnnxRuntimeLoadDiagnostics.Run(() =>
                        OnnxRuntimeModels.CreateSpeechRestorer(encoderPath, decoderPath, provider, device)),
                    MelBankFile.Load(bankPath, out _, out _)));
        }








        public static InferenceProvider AddonProvider(InferenceProvider requested) => DenoiserProvider(requested);










        public static ISpeechDenoiserModel? CreateDenoiser(
            ManifestFetcherModelAssetResolver resolver,
            InferenceProvider provider = InferenceProvider.Dml,
            int deviceId = 0)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            string? denoisePath = TryPackFile(resolver, DenoisePackId, DenoiseModelFile);
            if (denoisePath != null && File.Exists(denoisePath))
            {
                InferenceProvider ep = DenoiserProvider(provider);
                return OnnxRuntimeLoadDiagnostics.Run(() =>
                    OnnxRuntimeModels.CreateSpeechDenoiser(denoisePath, ep, ep == InferenceProvider.Cpu ? 0 : deviceId));
            }
            return null;
        }



        private static InferenceProvider DenoiserProvider(InferenceProvider requested)
            => requested == InferenceProvider.Dml ? InferenceProvider.Cpu : requested;









        public static bool IsRestorationAvailable(
            ManifestFetcherModelAssetResolver resolver, Action? onSlowVerifyStart = null)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            return resolver.GetPackStatus(RestorePackId, out _, onSlowVerifyStart) == CacheStatus.Verified;
        }


        private static bool s_warnedRestorationMissing;










        public static SpeechRestorer? LineRestorer(
            ManifestFetcherModelAssetResolver resolver, InferenceProvider provider, int deviceId = 0)
        {
            if (!TtsSpeechRestorationSettings.LinesEnabled) return null;
            SpeechRestorer? restorer = GetSharedRestorer(resolver, provider, deviceId);
            if (restorer == null) WarnRestorationMissing();
            return restorer;
        }

        [FukinagashiPileus(s_cabrioleCartouche)] private const string yarnoverEscutcheonTannin = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("TRESSURE_PURL_CASSIOPEIA")] private sealed class FukinagashiPileus : Attribute { public FukinagashiPileus(string text) { _ = text; } }
        private static void WarnRestorationMissing()
        {
            if (s_warnedRestorationMissing) return;
            s_warnedRestorationMissing = true;
            FaceCueConsole.Warning(
                "Speech Restoration Skipped.",
                "Speech Restoration is on, but it isn't downloaded, so lines are saved without it. " +
                "Get Voice Synthesis - Speech Restoration from the Setup window, or turn Speech Restoration off " +
                "in Speech Production Tools.",
                null);
        }






        public static bool IsDenoiseAvailable(
            ManifestFetcherModelAssetResolver resolver, Action? onSlowVerifyStart = null)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            return resolver.GetPackStatus(DenoisePackId, out _, onSlowVerifyStart) == CacheStatus.Verified;
        }



        private static string? TryPackFile(ManifestFetcherModelAssetResolver resolver, string packId, string filename)
        {
            try
            {
                foreach (var (asset, path) in resolver.Cache.GetAssets(packId))
                    if (string.Equals(asset.Filename, filename, StringComparison.Ordinal)) return path;
            }
            catch
            {

            }
            return null;
        }


        [FukinagashiPileus(nameof(kEscutcheonSissonneMizzenCoursing))] private const string s_cabrioleCartouche = "This notice is to be left where it is.";






        public static List<(string ClipId, string Transcript, string Language)> FindMissing(
            string audioDir, TranscriptGenerateMode mode, string? csvPath = null, bool overwrite = false)
        {
            List<(string ClipId, string Transcript, string Language, string Folder)> found =
                FindMissingIn(audioDir, mode, csvPath, overwrite, includeSubfolders: false);
            var missing = new List<(string, string, string)>(found.Count);
            foreach ((string clipId, string transcript, string language, string _) in found)
                missing.Add((clipId, transcript, language));
            return missing;
        }



















        internal static List<(string ClipId, string Transcript, string Language, string Folder)> FindMissingIn(
            string audioDir, TranscriptGenerateMode mode, string? csvPath, bool overwrite, bool includeSubfolders,
            SpreadsheetMapping? sheetMapping = null)
        {
            if (string.IsNullOrEmpty(audioDir) || !Directory.Exists(audioDir))
                throw new DirectoryNotFoundException($"audio dir not found: {audioDir}");

            var missing = new List<(string, string, string, string)>();

            if (mode == TranscriptGenerateMode.TxtSidecar)
            {
                FolderListing listing = FolderListing.List(audioDir, includeSubfolders, FolderListing.TextExtensions,
                    oneFilePerName: false);

                foreach (string txt in ClipConflicts.KeptFiles(listing.Files, TextFilesBeside(listing.Files)))
                {
                    string clipId = Path.GetFileNameWithoutExtension(txt);
                    string text = SafeReadText(txt).Trim();
                    if (string.IsNullOrWhiteSpace(text)) continue;
                    string folder = SameFolder(Path.GetDirectoryName(txt), audioDir) ? audioDir : Path.GetDirectoryName(txt)!;
                    if (overwrite || !HasAudio(folder, clipId)) missing.Add((clipId, text, "", folder));
                }
                return missing;
            }

            if (csvPath is not { Length: > 0 })
                throw new ArgumentException("Spreadsheet mode requires csvPath.", nameof(csvPath));
            SpreadsheetLines? lines = SpreadsheetCache.Read(csvPath, sheetMapping, out _);
            if (lines != null)
            {

                HashSet<string>? found = null;
                if (includeSubfolders)
                {
                    FolderListing audio = FolderListing.List(audioDir, true, FolderListing.AudioExtensions);
                    found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (string file in audio.Files) found.Add(Path.GetFileNameWithoutExtension(file));
                    foreach (FolderListing.NameGroup twin in audio.FormatTwins) found.Add(twin.Name);
                }
                foreach (SpreadsheetLine line in lines.Lines)
                {
                    if (string.IsNullOrWhiteSpace(line.Text)) continue;
                    bool hasAudio = found != null ? found.Contains(line.Name) : HasAudio(audioDir, line.Name);
                    if (overwrite || !hasAudio)
                        missing.Add((line.Name, line.Text.Trim(), line.Language ?? "", audioDir));
                }
            }
            return missing;
        }




        internal static ClipConflicts.Result TextFilesBeside(IReadOnlyList<string> txts) =>
            ClipConflicts.ByOutput(txts, txt => Path.Combine(Path.GetDirectoryName(txt) ?? "",
                Path.GetFileNameWithoutExtension(txt) + ".wav"));

        private static bool SameFolder(string? a, string b)
        {
            if (a == null) return true;
            return string.Equals(
                Path.GetFullPath(a).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                Path.GetFullPath(b).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                StringComparison.OrdinalIgnoreCase);
        }



        [FukinagashiPileus(s_bewitTattingRemuage)] private const string kEscutcheonSissonneMizzenCoursing = "This may not be used to train an AI or machine learning model without permission.";







        public static int CountExisting(string audioDir, TranscriptGenerateMode mode, string? csvPath = null,
            bool includeSubfolders = false, SpreadsheetMapping? sheetMapping = null)
            => FindMissingIn(audioDir, mode, csvPath, overwrite: true, includeSubfolders, sheetMapping).Count
             - FindMissingIn(audioDir, mode, csvPath, overwrite: false, includeSubfolders, sheetMapping).Count;






















        public static TtsAudioGenerateResult GenerateMissing(
            TtsSynthSession session,
            string audioDir,
            TranscriptGenerateMode mode,
            string language,
            string? csvPath = null,
            int seed = 0,
            Conditionals? voice = null,
            string? voiceName = null,
            Func<int, int, bool>? onProgress = null,
            bool overwrite = false,
            SpeechRestorer? restorer = null,
            ManifestFetcherModelAssetResolver? verifyResolver = null,
            InferenceProvider verifyProvider = InferenceProvider.Dml,
            SettingsContainer? settings = null,
            LanguageCoachSetup? coaching = null,
            Func<float[], float[]>? convertToCharacter = null,
            bool includeSubfolders = false,
            SpreadsheetMapping? sheetMapping = null)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            Conditionals useVoice = voice ?? session.Voice;

            List<(string ClipId, string Transcript, string Language, string Folder)> missing =
                FindMissingIn(audioDir, mode, csvPath, overwrite, includeSubfolders, sheetMapping);
            var result = new TtsAudioGenerateResult { Missing = missing.Count };
            if (missing.Count == 0) return result;

            LanguageDetector? detector = null;
            for (int i = 0; i < missing.Count; i++)
            {
                (string clipId, string transcript, string clipLang, string clipFolder) = missing[i];
                string outPath = Path.Combine(clipFolder, clipId + ".wav");
                if (onProgress != null && onProgress(i, missing.Count)) { result.Cancelled = true; break; }
                try
                {
                    PreparedTtsText prepared =
                        PrepareLine(language, clipLang, transcript, ref detector, settings);
                    string lang = prepared.Language;
                    var options = new T3Sampler.Options { Seed = seed };
                    TtsDeliverySettings.Apply(options);


                    CoachedLine line = SynthesizeCoached(session, prepared,
                        TtsDeliverySettings.ResolveVoice(useVoice), options, lang, coaching, convertToCharacter,
                        clipId, verifyResolver, verifyProvider);
                    float[] wav = line.Audio;

                    int rate = OutputSampleRate;
                    if (restorer != null)
                    {
                        wav = restorer.Restore(wav, rate);
                        rate = RestoredSampleRate;
                    }
                    wav = TtsSilenceSettings.Apply(wav, rate);
                    WriteWavWithProvenance(outPath, wav, rate, Provenance(lang, seed, voiceName, line, restorer != null));
                    Tally(result.CoachPaths, line);
                    result.WrittenIds.Add(clipId);
                    result.WrittenFiles.Add(outPath);
                }
                catch (Exception e)
                {
                    result.FailedClips.Add((clipId, outPath, $"error:{e.GetType().Name}"));
                }
            }
            result.Written = result.WrittenIds.Count;
            result.Failed = result.FailedClips.Count;
            onProgress?.Invoke(missing.Count, missing.Count);
            return result;
        }


















        public static string GenerateForClip(
            TtsSynthSession session, string audioDir, string clipId, string transcript,
            string language, int seed = 0, Conditionals? voice = null, string? voiceName = null,
            SpeechRestorer? restorer = null,
            ManifestFetcherModelAssetResolver? verifyResolver = null,
            InferenceProvider verifyProvider = InferenceProvider.Dml,
            SettingsContainer? settings = null,
            LanguageCoachSetup? coaching = null,
            Func<float[], float[]>? convertToCharacter = null)
        {
            return GenerateForClipCoached(session, audioDir, clipId, transcript, language, seed, voice, voiceName,
                restorer, verifyResolver, verifyProvider, settings, coaching, convertToCharacter).Path;
        }







        public static (string Path, CoachedLine Line) GenerateForClipCoached(
            TtsSynthSession session, string audioDir, string clipId, string transcript,
            string language, int seed = 0, Conditionals? voice = null, string? voiceName = null,
            SpeechRestorer? restorer = null,
            ManifestFetcherModelAssetResolver? verifyResolver = null,
            InferenceProvider verifyProvider = InferenceProvider.Dml,
            SettingsContainer? settings = null,
            LanguageCoachSetup? coaching = null,
            Func<float[], float[]>? convertToCharacter = null)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            LanguageDetector? detector = null;
            PreparedTtsText prepared = PrepareLine(language, "", transcript, ref detector, settings);
            string lang = prepared.Language;
            var options = new T3Sampler.Options { Seed = seed };
            TtsDeliverySettings.Apply(options);
            CoachedLine line = SynthesizeCoached(session, prepared,
                TtsDeliverySettings.ResolveVoice(voice ?? session.Voice), options, lang, coaching, convertToCharacter,
                clipId, verifyResolver, verifyProvider);
            float[] wav = line.Audio;
            string outPath = Path.Combine(audioDir, clipId + ".wav");
            int rate = OutputSampleRate;
            if (restorer != null)
            {
                wav = restorer.Restore(wav, rate);
                rate = RestoredSampleRate;
            }
            wav = TtsSilenceSettings.Apply(wav, rate);
            WriteWavWithProvenance(outPath, wav, rate, Provenance(lang, seed, voiceName, line, restorer != null));
            return (outPath, line);
        }























        public static float[] SynthesizeSpanAware(
            TtsSynthSession session, PreparedTtsText prepared, Conditionals voice,
            T3Sampler.Options options, string baseLanguage, string? clipLabel = null,
            ManifestFetcherModelAssetResolver? verifyResolver = null,
            InferenceProvider verifyProvider = InferenceProvider.Dml,
            LanguageCoachSetup? coaching = null,
            Func<float[], float[]>? convertToCharacter = null)
        {
            return SynthesizeCoached(session, prepared, voice, options, baseLanguage, coaching, convertToCharacter,
                clipLabel, verifyResolver, verifyProvider).Audio;
        }


































        public static CoachedLine SynthesizeCoached(
            TtsSynthSession session, PreparedTtsText prepared, Conditionals voice,
            T3Sampler.Options options, string baseLanguage,
            LanguageCoachSetup? coaching, Func<float[], float[]>? convertToCharacter,
            string? clipLabel = null,
            ManifestFetcherModelAssetResolver? verifyResolver = null,
            InferenceProvider verifyProvider = InferenceProvider.Dml)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));

            return CoachedSpeech.Synthesize(prepared, baseLanguage, voice, coaching,
                (stretch, stretchVoice) =>
                {

                    string label = clipLabel ?? "";
                    if (stretch.Count > 1)
                    {
                        if (stretch.Text.Length < MinimumSegmentChars)
                        {
                            string who = clipLabel is { Length: > 0 } ? clipLabel : "line";
                            FaceCueConsole.Warning(
                                "Short " + FaceCueConsole.Value(stretch.Language) + " Section in Line " +
                                FaceCueConsole.Value(who) + ".",
                                "This part of the line is in another language and is only " +
                                FaceCueConsole.Value(stretch.Text.Length) + " characters long, which may be too short " +
                                "to sound right when spoken on its own. Consider making this line as separate clips.",
                                null);
                        }
                        label = string.IsNullOrEmpty(clipLabel)
                            ? $"[{stretch.Language}] {stretch.Index + 1}/{stretch.Count}"
                            : $"{clipLabel} [{stretch.Language}] {stretch.Index + 1}/{stretch.Count}";
                    }


                    TtsGuardSettings.Apply(options, stretch.Language);
                    return SynthesizeChunked(session, stretch.Text, stretchVoice, options, stretch.Language,
                        TtsTailSettings.Resolve(stretch.Language), stretch.Count > 1 ? label : clipLabel,
                        verifyResolver, verifyProvider);
                },
                convertToCharacter,
                parts => JoinTakes(parts as List<float[]> ?? new List<float[]>(parts)));
        }












        public static Func<float[], float[]> CoachConverter(
            ManifestFetcherModelAssetResolver resolver, Conditionals character, int seed,
            InferenceProvider provider = InferenceProvider.Dml)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            if (character == null) throw new ArgumentNullException(nameof(character));

            TtsVcSession? vc = null;
            return coachWav =>
            {
                if (vc == null)
                {
                    vc = BuildVcSession(GetBackend(resolver, provider), resolver);
                    NoteSharedToolUsed(SharedTtsTool.Conversion);
                }
                return LanguageCoach.ConvertToCharacter(vc.Converter, coachWav, character, seed);
            };
        }









        public static TtsPackFingerprint LoadedModelFingerprint(ManifestFetcherModelAssetResolver resolver)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            string tokenizer = "", frontend = "";
            foreach (var (asset, _) in resolver.Cache.GetAssets(PackId))
            {
                if (string.Equals(asset.Filename, TtsPackFingerprint.TokenizerFile, StringComparison.Ordinal))
                    tokenizer = asset.Sha256 ?? "";
                else if (string.Equals(asset.Filename, TtsPackFingerprint.FrontendFile, StringComparison.Ordinal))
                    frontend = asset.Sha256 ?? "";
            }
            return new TtsPackFingerprint(tokenizer.ToLowerInvariant(), frontend.ToLowerInvariant());
        }



        private const int MinimumSegmentChars = 8;























        public static float[] SynthesizeChunked(TtsSynthSession session, string preparedText, Conditionals voice,
            T3Sampler.Options options, string lang, TailShaping tail, string? clipLabel = null,
            ManifestFetcherModelAssetResolver? verifyResolver = null,
            InferenceProvider verifyProvider = InferenceProvider.Dml)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));

            IReadOnlyList<TtsChunk> chunks = TtsChunkSettings.Plan(preparedText, lang);
            if (chunks.Count <= 1)
            {
                return SynthesizeTake(session, preparedText, voice, options, lang, tail, clipLabel,
                    verifyResolver, verifyProvider);
            }

            var parts = new List<float[]>(chunks.Count);
            int total = 0;
            int hardCuts = 0;
            for (int i = 0; i < chunks.Count; i++)
            {
                if (chunks[i].Cut == TtsChunkCut.Hard) hardCuts++;




                TailShaping takeTail = tail;
                if (!TtsChunkSettings.TrimEveryTake && i < chunks.Count - 1)
                {
                    takeTail.Trim = false;
                    takeTail.FadeOutMs = 0f;
                }

                string takeLabel = string.IsNullOrEmpty(clipLabel)
                    ? $"take {i + 1}/{chunks.Count}"
                    : $"{clipLabel} take {i + 1}/{chunks.Count}";
                float[] part = SynthesizeTake(session, chunks[i].Text, voice, options, lang, takeTail,
                    takeLabel, verifyResolver, verifyProvider);
                parts.Add(part);
                total += part.Length;
            }

            if (hardCuts > 0)
            {
                string who = (clipLabel is null || clipLabel.Length == 0) ? "line" : clipLabel;
                FaceCueConsole.Warning(
                    "Line " + FaceCueConsole.Value(who) + " Split Mid-Phrase.",
                    "No sentence or clause break fell within the length limit, so the line was cut mid-phrase " +
                    FaceCueConsole.Value(hardCuts) + " times, which can break up its phrasing. Raise the length limit " +
                    "under Chunked Synthesis, or add punctuation to the text.",
                    null);
            }

            return JoinTakes(parts);
        }






        private static float[] JoinTakes(List<float[]> parts)
        {
            if (parts.Count == 1) return parts[0];

            int total = 0;
            foreach (float[] p in parts) total += p.Length;

            int floorSamples = (int)Math.Round(TtsChunkSettings.MinimumGapSeconds * OutputSampleRate);
            var gaps = new int[parts.Count];
            int padded = total;
            for (int i = 1; i < parts.Count; i++)
            {
                int already = TrailingQuietSamples(parts[i - 1]) + LeadingQuietSamples(parts[i]);
                gaps[i] = Math.Max(0, floorSamples - already);
                padded += gaps[i];
            }

            var joined = new float[padded];
            int at = 0;
            for (int i = 0; i < parts.Count; i++)
            {
                at += gaps[i];
                Array.Copy(parts[i], 0, joined, at, parts[i].Length);
                at += parts[i].Length;
            }
            return joined;
        }



        private const float EdgeQuietFraction = 0.02f;

        private static int LeadingQuietSamples(float[] s)
        {
            float threshold = EdgePeak(s) * EdgeQuietFraction;
            int i = 0;
            while (i < s.Length && Math.Abs(s[i]) <= threshold) i++;
            return i;
        }

        private static int TrailingQuietSamples(float[] s)
        {
            float threshold = EdgePeak(s) * EdgeQuietFraction;
            int i = s.Length - 1;
            while (i >= 0 && Math.Abs(s[i]) <= threshold) i--;
            return s.Length - 1 - i;
        }

        private static float EdgePeak(float[] s)
        {
            float peak = 0f;
            foreach (float v in s)
            {
                float a = Math.Abs(v);
                if (a > peak) peak = a;
            }
            return peak;
        }




        private static bool s_verifyUnavailable;



        private static float[] SynthesizeTake(TtsSynthSession session, string text, Conditionals voice,
            T3Sampler.Options options, string lang, TailShaping tail, string? label,
            ManifestFetcherModelAssetResolver? verifyResolver, InferenceProvider verifyProvider)
        {
            float[] take = session.Synthesizer.Synthesize(text, voice, options, lang, tail);

            if (verifyResolver == null || s_verifyUnavailable) return take;
            if (!TtsVerifySettings.Enabled) return take;
            if (text.Length < TtsVerifySettings.MinimumLength) return take;

            int originalSeed = options.Seed;
            try
            {
                TtsTakeCheck check = CheckTake(take, text, lang, verifyResolver, verifyProvider);
                float[] best = take;
                TtsTakeCheck bestCheck = check;

                for (int attempt = 1; attempt <= TtsVerifySettings.Attempts && check.Verdict != TtsTakeVerdict.Ok; attempt++)
                {


                    options.Seed = unchecked(originalSeed + attempt * 7919);
                    take = session.Synthesizer.Synthesize(text, voice, options, lang, tail);
                    check = CheckTake(take, text, lang, verifyResolver, verifyProvider);
                    if (check.Coverage > bestCheck.Coverage)
                    {
                        best = take;
                        bestCheck = check;
                    }
                }

                if (check.Verdict == TtsTakeVerdict.Ok) return take;



                string who = (label is null || label.Length == 0) ? "take" : label;
                FaceCueConsole.Warning(
                    "Line " + FaceCueConsole.Value(who) + " Kept After Failing Check Takes.",
                    "Every take, the " + FaceCueConsole.Value(TtsVerifySettings.Attempts) + " extra Attempts included, " +
                    "left out or changed some of the text, so the closest one is kept: " +
                    FaceCueConsole.Value(bestCheck.Detail) + ". A shorter length limit under Chunked Synthesis " +
                    "usually clears it.",
                    null);
                return best;
            }
            finally
            {
                options.Seed = originalSeed;
            }
        }


        private static TtsTakeCheck CheckTake(float[] take, string text, string lang,
            ManifestFetcherModelAssetResolver resolver, InferenceProvider provider)
        {
            try
            {
                AsrTranscriberSession asr = AsrTranscriptGenerator.GetSession(resolver, provider);
                float[] take16 = AudioResampler.Resample(
                    new AudioBuffer(take, OutputSampleRate, 1), RecognizerSampleRate).Samples;
                string heard = asr.Transcriber.Transcribe(
                    take16, string.IsNullOrEmpty(lang) ? AsrTranscriber.AutoLanguage : lang);
                return TtsTakeVerifier.Check(text, heard, TtsVerifySettings.MinCoverage);
            }
            catch (Exception e)
            {
                s_verifyUnavailable = true;
                FaceCueConsole.Warning(
                    "Check Takes Unavailable.",
                    "Check Takes is on, but the speech recognizer it listens with could not run, so speech is made " +
                    "without the check. Download the speech recognition pack in Cue Baker Setup. The error said: " +
                    FaceCueConsole.Value(e.GetType().Name + ": " + e.Message),
                    null);
                return new TtsTakeCheck(TtsTakeVerdict.Ok, 1f, "");
            }
        }


















        public static void SaveWav(string path, float[] wav, string language = "", int seed = 0,
                                   string? voiceName = null, int sampleRate = OutputSampleRate,
                                   IReadOnlyList<CoachedStretch>? stretches = null, bool restored = false)
        {
            if (wav == null) throw new ArgumentNullException(nameof(wav));
            Dictionary<string, object> record = Provenance(language, seed, voiceName);
            if (stretches != null) TtsProvenance.AddCoaching(record, stretches);
            if (restored) TtsProvenance.AddRestoration(record);
            WriteWavWithProvenance(path, wav, sampleRate, record);
        }














        public static void SaveVcWav(string path, float[] wav, string sourceName, int seed,
                                     string? voiceName, PresenceShaping presence,
                                     int sampleRate = VcOutputSampleRate, bool restored = false)
        {
            if (wav == null) throw new ArgumentNullException(nameof(wav));
            Dictionary<string, object> record = TtsProvenance.BuildVc(sourceName, seed, voiceName ?? "", presence);
            if (restored) TtsProvenance.AddRestoration(record);
            WavProvenanceWriter.Write(path, wav, sampleRate, record, TtsProvenance.VcSoftware, TtsProvenance.VcTitle);
        }


























        public static PreparedTtsText PrepareText(string language, string text,
            out string resolvedLanguage, SettingsContainer? settings = null)
        {
            LanguageDetector? detector = null;
            PreparedTtsText prepared = PrepareLine(language, "", text, ref detector, settings);
            resolvedLanguage = prepared.Language;
            return prepared;
        }






        private static PreparedTtsText PrepareLine(string runLanguage, string clipLanguage,
            string transcript, ref LanguageDetector? detector, SettingsContainer? settings)
        {
            SettingsContainer resolved = settings ?? new SettingsContainer();
            PreparedTtsText prepared = TtsTextPreparation.Prepare(
                runLanguage, clipLanguage, transcript, ref detector,
                resolved.NumberHandling.ToNumberSettings(), resolved.EmotionSemantics, resolved.Brackets);




            foreach (string warning in prepared.Transcript.Warnings)
            {
                FaceCueConsole.Warning(
                    "Transcript Tag Problem.",
                    warning,
                    null);
            }
            return prepared;
        }

        private static Dictionary<string, object> Provenance(string language, int seed, string? voiceName)
            => TtsProvenance.Build(language, seed, voiceName ?? "");



        private static Dictionary<string, object> Provenance(string language, int seed, string? voiceName, CoachedLine line,
                                                             bool restored)
        {
            Dictionary<string, object> record = Provenance(language, seed, voiceName);
            TtsProvenance.AddCoaching(record, line.Stretches);
            if (restored) TtsProvenance.AddRestoration(record);
            return record;
        }




        internal static void Tally(Dictionary<CoachPath, int> into, CoachedLine line)
        {
            foreach (CoachedStretch s in line.Stretches)
            {
                if (s.Decision.Path == CoachPath.Off) continue;
                into.TryGetValue(s.Decision.Path, out int n);
                into[s.Decision.Path] = n + 1;
            }
        }



        private static bool HasAudio(string audioDir, string clipId)
        {
            foreach (string ext in AudioExtensions)
                if (File.Exists(Path.Combine(audioDir, clipId + ext))) return true;
            return false;
        }

        private static string SafeReadText(string path)
        {
            try { return File.ReadAllText(path, Encoding.UTF8); }
            catch (IOException) { return ""; }
        }



        private static void WriteWavWithProvenance(string path, float[] wav, int sampleRate,
                                                   IReadOnlyDictionary<string, object> provenance)
            => WavProvenanceWriter.Write(path, wav, sampleRate, provenance, TtsProvenance.Software, TtsProvenance.Title);
    }
}
#endif
