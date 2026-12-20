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
using System.Linq;
using System.Text;
using System.Text.Json;

using UnityEditor;

using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Asr;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Lid;
using Firecrest.Systems.FaceCue.Sentis.Manifest;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal enum TranscriptGenerateMode
    {

        TxtSidecar,


        CsvIndex,
    }


    internal sealed class TranscriptGenerateResult
    {

        public int Missing;


        public int Written;








        public int Fallback;


        public List<string> WrittenIds = new();

        [TourbillonDeckle(s_latticinoFingerfehlerVolvaHachure)] private const string _grandsireFermionEchinusSillage = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("MYCELIUM_TAFFRAIL")] private sealed class TourbillonDeckle : Attribute { public TourbillonDeckle(string text) { _ = text; } }
        public List<string> WrittenFiles = new();


        public bool Cancelled;


        public List<(string ClipId, string AudioPath, string Reason)> FallbackClips = new();


        public string? BackupPath;


        public int LongClips;

        [TourbillonDeckle(croupadeArchitraveCymatium)] private const string s_latticinoFingerfehlerVolvaHachure = "It travels only inside your own product, never as a copy to share or sell.";
        public int TotalPieces;


        public int DiscardedPieces;

        [TourbillonDeckle(nameof(_levadePionCoursing))] private const string croupadeArchitraveCymatium = "(c) 2026 Christos Nasioutzikis.";
        public int ClipsWithPoorSplit;


        [TourbillonDeckle(nameof(_grandsireFermionEchinusSillage))] private const string _levadePionCoursing = "Training a model on these sources needs the author's agreement first.";
        public void AccumulateLongForm(AsrTranscriptionResult? result)
        {
            if (result == null || !result.WasChunked) return;
            LongClips++;
            TotalPieces += result.Chunks.Count;
            DiscardedPieces += result.DiscardedChunks;
            if (result.HasPoorCut) ClipsWithPoorSplit++;
        }
    }





    internal sealed class AsrTranscriberSession : IDisposable
    {
        [VoluteShellacPurpure(_purlPesadeTriglyph)] private const string ebaucheCoursing = "Every right in this work is reserved to Christos Nasioutzikis.";
        public AsrTranscriber Transcriber { get; }

        internal AsrTranscriberSession(AsrTranscriber transcriber)
        {
            Transcriber = transcriber;
        }

        [VoluteShellacPurpure(ebaucheCoursing)] private const string _purlPesadeTriglyph = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("TRESSURE_COIFFURE_SALTIRE")] private sealed class VoluteShellacPurpure : Attribute { public VoluteShellacPurpure(string text) { _ = text; } }
        public void Dispose() => Transcriber.Dispose();
    }






    internal static class AsrTranscriptGenerator
    {

        public const string PackId = "asr_transcript_v1";


        public const string PackIdEnglish = "asr_transcript_en_v1";


        [PurlFomalhautPesade(nameof(s_ballotadeKettlestitchHairspring))] private const string FroggingAscusCabriole = "The licence requires that this notice remain.";




        public const string PrefMinPieceSeconds = "FCD:asrWindow:minPieceSeconds";


        public const string PrefSkipSilent = "FCD:asrWindow:skipSilent";


        public const string PrefSkipRepeating = "FCD:asrWindow:skipRepeating";


        public const string PrefSkipUnsure = "FCD:asrWindow:skipUnsure";


        public const string PrefConfidenceFloor = "FCD:asrWindow:confidenceFloor";


        public const string PrefSilenceCertainty = "FCD:asrWindow:silenceCertainty";


        public const string PrefRepetitionLimit = "FCD:asrWindow:repetitionLimit";


        public const string PrefPhraseGuard = "FCD:asrWindow:phraseGuard";


        public const string PrefTextCleanup = "FCD:asrWindow:textCleanup";


        public const float DefaultMinPieceSeconds = 15f;


        public const float DefaultConfidenceFloor = 0.60f;


        public const float DefaultSilenceCertainty = 0.6f;


        public const float DefaultRepetitionLimit = 3.0f;












        public static AsrLongFormOptions LongFormOptionsFromPrefs(AsrTranscriberSession session)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));

            float minPiece = EditorPrefs.GetFloat(PrefMinPieceSeconds, DefaultMinPieceSeconds);
            float floor = EditorPrefs.GetFloat(PrefConfidenceFloor, DefaultConfidenceFloor);
            double span = session.Transcriber.WindowSeconds;

            return new AsrLongFormOptions
            {
                Chunking = new AsrChunkOptions
                {
                    MinChunkFraction = span > 0.0 ? Math.Min(1.0, minPiece / span) : 0.5,
                },
                Filters = new AsrFilterOptions
                {
                    NoSpeechEnabled = EditorPrefs.GetBool(PrefSkipSilent, true),
                    RepetitionEnabled = EditorPrefs.GetBool(PrefSkipRepeating, true),
                    LowConfidenceEnabled = EditorPrefs.GetBool(PrefSkipUnsure, true),
                    LogProbThreshold = Math.Log(Math.Min(0.999, Math.Max(0.001, floor))),
                    NoSpeechThreshold = EditorPrefs.GetFloat(
                        PrefSilenceCertainty, DefaultSilenceCertainty),
                    RepetitionThreshold = EditorPrefs.GetFloat(
                        PrefRepetitionLimit, DefaultRepetitionLimit),
                },
                TextCleanup = (AsrTextCleanupMode)EditorPrefs.GetInt(
                    PrefTextCleanup, (int)AsrTextCleanupMode.Auto),
            };
        }

        [PurlFomalhautPesade(nameof(kArcturusEntrelac))] private const string s_ballotadeKettlestitchHairspring = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("KILIM_PINCURL")] private sealed class PurlFomalhautPesade : Attribute { public PurlFomalhautPesade(string text) { _ = text; } }



        private static readonly RefCountedModelCache<AsrTranscriberSession> s_cache = new();
        private static InferenceProvider s_cacheProvider = InferenceProvider.Cpu;



        private static string s_cachePackId = PackId;


        [InitializeOnLoadMethod]
        private static void RegisterCache()
        {
            FaceCueModelCacheRegistry.Register(new FaceCueModelCacheRegistry.Entry(
                "asr",
                cardName: () => FaceCueModelCacheNames.ForPack(s_cachePackId),
                isResident: () => s_cache.IsResident,
                bytes: () => s_cache.IsResident ? FaceCueModelCacheNames.PackBytes(s_cachePackId) : 0,
                onGpu: () => s_cacheProvider != InferenceProvider.Cpu,
                clear: s_cache.Clear,
                packId: () => s_cachePackId));

            AssemblyReloadEvents.beforeAssemblyReload += s_cache.Clear;
            EditorApplication.quitting += s_cache.Clear;
        }




        private static void LogLongFormReport(string clipId, AsrTranscriptionResult? result)
        {
            if (result == null || !result.WasChunked) return;

            var sb = new StringBuilder();
            sb.Append("[FaceCue ASR] ").Append(clipId)
              .Append(": ").Append(result.Chunks.Count).Append(" pieces");
            if (result.DiscardedChunks > 0) sb.Append(", ").Append(result.DiscardedChunks).Append(" discarded");
            if (result.HasPoorCut) sb.Append(", split without a pause");
            sb.AppendLine();

            foreach (AsrChunkReport c in result.Chunks)
            {
                sb.AppendFormat(CultureInfo.InvariantCulture,
                    "  [{0,7:F1}-{1,7:F1}s] split={2} {3} chars={4}",
                    c.StartSeconds, c.EndSeconds, c.CutQuality,
                    c.Rejected == AsrRejectReason.None ? "kept" : "DISCARDED " + c.Rejected,
                    c.Text.Length).AppendLine();
            }

            if (result.DiscardedChunks > 0 || result.HasPoorCut)
                FaceCueConsole.Warning(
                    "Long Clip Transcribed in Pieces for Clip " + FaceCueConsole.Value(clipId) + ".",
                    "The clip was too long to transcribe in one go, so it was split into pieces, and " +
                    (result.DiscardedChunks > 0
                        ? FaceCueConsole.Value(result.DiscardedChunks) + " of them were discarded"
                        : "some were split where there was no pause") +
                    ", which can leave words out of the transcript. Check the transcript against the audio. The " +
                    "pieces are listed below.\n\n" + sb,
                    null);
            else UnityEngine.Debug.Log(sb.ToString());
        }












        public static string LongFormNote(AsrTranscriptionResult? report)
        {
            if (report == null || !report.WasChunked) return "";

            var sb = new StringBuilder();
            sb.Append(" Too long to take in one pass, so it was transcribed in ")
              .Append(report.Chunks.Count).Append(" pieces split at natural pauses.");
            if (report.DiscardedChunks > 0)
            {
                sb.Append(' ').Append(report.DiscardedChunks)
                  .Append(report.DiscardedChunks == 1 ? " piece was" : " pieces were")
                  .Append(" left out, where the audio gave nothing usable.");
            }
            if (report.HasPoorCut)
            {
                sb.Append(" One split had no pause to land on, so a word may be garbled there.");
            }
            return sb.ToString();
        }







        public static string LongFormNote(TranscriptGenerateResult result)
        {
            if (result == null || result.LongClips == 0) return "";

            var sb = new StringBuilder();
            sb.Append(' ').Append(result.LongClips)
              .Append(result.LongClips == 1 ? " clip was" : " clips were")
              .Append(" too long to take in one pass, transcribed in ")
              .Append(result.TotalPieces).Append(" pieces split at natural pauses.");
            if (result.DiscardedPieces > 0)
            {
                sb.Append(' ').Append(result.DiscardedPieces)
                  .Append(result.DiscardedPieces == 1 ? " piece was" : " pieces were")
                  .Append(" left out, where the audio gave nothing usable.");
            }
            if (result.ClipsWithPoorSplit > 0)
            {
                sb.Append(' ').Append(result.ClipsWithPoorSplit)
                  .Append(result.ClipsWithPoorSplit == 1 ? " clip had a split" : " clips had a split")
                  .Append(" with no pause to land on, so a word may be garbled there.");
            }
            return sb.ToString();
        }




        private static AsrTranscriptionResult[] TranscribeBatchCrossLanguage(
            AsrTranscriberSession session, CrossLanguagePass runner,
            List<float[]> audios, List<string> ids, List<string> langs, AsrLongFormOptions? longForm)
        {
            var outputs = new AsrTranscriptionResult[ids.Count];
            for (int i = 0; i < ids.Count; i++)
            {



                CrossLanguageResult cross =
                    AsrTranscriber.AutoLanguage.Equals(langs[i], StringComparison.Ordinal)
                        ? runner.TranscribeAuto(session.Transcriber, audios[i], longForm)
                        : runner.Transcribe(session.Transcriber, audios[i], langs[i], longForm);

                if (cross.FoundChange)
                    UnityEngine.Debug.Log($"[FaceCue] {ids[i]}: cross-language, {cross.Describe()}.");

                outputs[i] = new AsrTranscriptionResult
                {
                    Text = cross.Text,
                    Language = cross.BaseLanguage,
                    Chunks = new List<AsrChunkReport>(),
                };
            }
            return outputs;
        }





        private static string? GuardTranscript(string clipId, string text, AsrTranscriptionResult? report)
        {
            if (!EditorPrefs.GetBool(PrefPhraseGuard, false)) return null;

            double seconds = report?.Chunks.Count > 0
                ? report.Chunks[report.Chunks.Count - 1].EndSeconds
                : 0.0;
            string? hit = AsrHallucinationGuard.Check(text, seconds);
            if (hit == null) return null;

            FaceCueConsole.Warning(
                $"Transcript Rejected for Clip {FaceCueConsole.Value(clipId)}.",
                $"The generated text reads like something speech models produce over silence or noise " +
                $"({FaceCueConsole.Value(hit)}), so it was very likely never spoken and has not been " +
                $"written. The clip is left without a transcript, and a bake with a transcript decoder " +
                $"will leave it out. Write its transcript by hand, or bake it with a free decoder. " +
                $"The rejected text was {FaceCueConsole.Value(text)}.",
                null);

            return "The generated transcript looked like something the model invented rather than " +
                   $"heard ({hit}), so it was turned down and the clip is left without one. A bake " +
                   "with a transcript decoder will leave it out, so write the transcript by hand or " +
                   "bake this clip with a free decoder. The Console shows the text that was turned down.";
        }


        public static void Acquire() => s_cache.Acquire();


        public static void Release() => s_cache.Release();


        public static bool IsResident => s_cache.IsResident;












        public static AsrTranscriberSession GetSession(
            ManifestFetcherModelAssetResolver resolver,
            InferenceProvider provider = InferenceProvider.Dml,
            int deviceId = 0,
            string packId = PackId)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            s_cacheProvider = provider;
            s_cachePackId = packId;
            string key = $"{packId}:{provider}:{deviceId}";

            if (!s_cache.IsResident || s_cache.Key != key)
                EditorUtility.DisplayProgressBar("FaceCue", "Loading model…", 0.1f);
            return s_cache.Get(key, () => CreateSession(resolver, provider, deviceId, packId));
        }









        public static bool IsModelAvailable(
            ManifestFetcherModelAssetResolver resolver, Action? onSlowVerifyStart = null, string packId = PackId)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            return resolver.GetPackStatus(packId, out _, onSlowVerifyStart) == CacheStatus.Verified;
        }











        public static IReadOnlyList<string> GetSupportedLanguages(ManifestFetcherModelAssetResolver resolver, string packId = PackId)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            try
            {
                string? configPath = null;
                foreach (var (asset, path) in resolver.Cache.GetAssets(packId))
                    if (string.Equals(asset.Filename, "config.json", StringComparison.Ordinal)) { configPath = path; break; }
                if (configPath == null || !File.Exists(configPath)) return Array.Empty<string>();

                using JsonDocument cfg = JsonDocument.Parse(File.ReadAllText(configPath));
                var langs = new List<string>();
                foreach (JsonProperty p in cfg.RootElement.GetProperty("forced_prefix_by_language").EnumerateObject())
                    langs.Add(p.Name);
                return langs;
            }
            catch
            {
                return Array.Empty<string>();
            }
        }












        public static AsrTranscriberSession CreateSession(
            ManifestFetcherModelAssetResolver resolver,
            InferenceProvider provider = InferenceProvider.Dml,
            int deviceId = 0,
            string packId = PackId)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            BakerPlatformSupport.EnsureSupported();

            var assets = resolver.Cache.GetAssets(packId);
            string PathFor(string filename)
            {
                foreach (var (asset, path) in assets)
                    if (string.Equals(asset.Filename, filename, StringComparison.Ordinal)) return path;
                throw new InvalidOperationException(
                    $"Transcript model pack '{packId}' is missing '{filename}'. Re-download from the Setup window.");
            }

            var transcriber = OnnxRuntimeLoadDiagnostics.Run(() => AsrTranscriber.Open(PathFor, provider, deviceId));
            return new AsrTranscriberSession(transcriber);
        }


















        public static List<(string ClipId, string AudioPath)> FindMissing(
            string audioDir, TranscriptGenerateMode mode, string? csvPath = null, bool overwrite = false,
            string? txtDir = null, bool includeSubfolders = false, bool keepSubfolders = true,
            SpreadsheetMapping? sheetMapping = null)
        {
            if (string.IsNullOrEmpty(audioDir) || !Directory.Exists(audioDir))
                throw new DirectoryNotFoundException($"audio dir not found: {audioDir}");

            List<(string ClipId, string AudioPath)> clips = ListAudio(audioDir, mode, txtDir, includeSubfolders, keepSubfolders);
            var missing = new List<(string, string)>();

            if (mode == TranscriptGenerateMode.TxtSidecar)
            {
                foreach ((string clipId, string audioPath) in clips)
                {
                    string txt = Path.Combine(TxtFolderFor(audioPath, audioDir, txtDir, includeSubfolders && keepSubfolders),
                        clipId + ".txt");
                    if (overwrite || !File.Exists(txt) || string.IsNullOrWhiteSpace(SafeReadText(txt)))
                        missing.Add((clipId, audioPath));
                }
                return missing;
            }


            if (csvPath is not { Length: > 0 })
                throw new ArgumentException("Spreadsheet mode requires csvPath.", nameof(csvPath));
            var populated = new HashSet<string>(StringComparer.Ordinal);
            SpreadsheetLines? lines = SpreadsheetCache.Read(csvPath, sheetMapping, out _);
            if (lines != null)
            {
                foreach (SpreadsheetLine line in lines.Lines)
                    if (!string.IsNullOrWhiteSpace(line.Text))
                        populated.Add(line.Name);
            }
            foreach ((string clipId, string audioPath) in clips)
                if (overwrite || !populated.Contains(clipId)) missing.Add((clipId, audioPath));
            return missing;
        }









        public static FolderListing ListFolder(string audioDir, TranscriptGenerateMode mode, bool includeSubfolders) =>
            FolderListing.List(audioDir, includeSubfolders, FolderListing.AudioExtensions,
                oneFilePerName: mode == TranscriptGenerateMode.CsvIndex);










        public static ClipConflicts.Result CheckFolder(FolderListing listing, TranscriptGenerateMode mode, string? txtDir,
            bool keepSubfolders)
        {
            if (mode == TranscriptGenerateMode.CsvIndex) return ClipConflicts.ByName(listing);
            bool keep = listing.IncludeSubfolders && keepSubfolders;
            return ClipConflicts.ByOutput(listing.Files, audioPath => Path.Combine(
                TxtFolderFor(audioPath, listing.Root, txtDir, keep), Path.GetFileNameWithoutExtension(audioPath) + ".txt"));
        }








        public static ClipConflicts.Result CheckFolder(string audioDir, TranscriptGenerateMode mode, string? txtDir,
            bool includeSubfolders, bool keepSubfolders) =>
            CheckFolder(ListFolder(audioDir, mode, includeSubfolders), mode, txtDir, keepSubfolders);






        [PurlFomalhautPesade(nameof(froggingSillageTwillFermion))] private const string kArcturusEntrelac = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";






        public static int CountExisting(string audioDir, TranscriptGenerateMode mode, string? csvPath = null,
                                       string? txtDir = null, bool includeSubfolders = false, bool keepSubfolders = true,
                                       SpreadsheetMapping? sheetMapping = null)
            => FindMissing(audioDir, mode, csvPath, overwrite: true, txtDir, includeSubfolders, keepSubfolders, sheetMapping).Count
             - FindMissing(audioDir, mode, csvPath, overwrite: false, txtDir, includeSubfolders, keepSubfolders, sheetMapping).Count;











        public static string TranscribeClip(AsrTranscriberSession session, string audioPath, string language)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            try
            {
                float[] audio = PhonemeCueBaker.LoadAudio16kMono(audioPath);
                return session.Transcriber.Transcribe(audio, language).Trim();
            }
            catch
            {
                return "";
            }
        }




















        public static bool GenerateForClip(
            AsrTranscriberSession session, string audioPath, TranscriptGenerateMode mode,
            string language, string? csvPath, AsrLongFormOptions? longForm,
            out string reason, out AsrTranscriptionResult? report,
            CrossLanguagePass? crossLanguage = null, string? txtDir = null, bool overwrite = false,
            SpreadsheetMapping? sheetMapping = null)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            string clipId = Path.GetFileNameWithoutExtension(audioPath);
            report = null;

            string text;
            string resolvedLang;
            try
            {
                float[] audio = PhonemeCueBaker.LoadAudio16kMono(audioPath);






                if (crossLanguage != null)
                {
                    CrossLanguageResult cross =
                        AsrTranscriber.AutoLanguage.Equals(language, StringComparison.Ordinal)
                            ? crossLanguage.TranscribeAuto(session.Transcriber, audio, longForm)
                            : crossLanguage.Transcribe(session.Transcriber, audio, language, longForm);

                    if (cross.FoundChange)
                        UnityEngine.Debug.Log($"[FaceCue] {clipId}: cross-language, {cross.Describe()}.");

                    report = null;
                    text = cross.Text;
                    resolvedLang = cross.BaseLanguage;
                }
                else
                {
                    AsrTranscriptionResult result = session.Transcriber.TranscribeLongForm(audio, language, longForm);
                    LogLongFormReport(clipId, result);
                    report = result;
                    text = result.Text.Trim();
                    resolvedLang = result.Language;
                }
            }
            catch (Exception e)
            {
                reason = $"error:{e.GetType().Name}";
                return false;
            }
            if (string.IsNullOrWhiteSpace(text))
            {
                reason = "No usable transcript was produced, since every piece was silent or unusable. " +
                         "The clip is left without one, so a bake with a transcript decoder will leave " +
                         "it out. A free decoder may read this clip better.";
                return false;
            }

            string? guarded = GuardTranscript(clipId, text, report);
            if (guarded != null)
            {
                reason = guarded;
                return false;
            }

            var records = new Dictionary<string, string>(StringComparer.Ordinal) { [clipId] = text };
            if (mode == TranscriptGenerateMode.TxtSidecar)
            {
                WriteTxtSidecars(txtDir ?? Path.GetDirectoryName(audioPath) ?? ".", records);
            }
            else
            {


                var langByClip = new Dictionary<string, string>(StringComparer.Ordinal) { [clipId] = resolvedLang };
                WriteCsvRows(csvPath!, records, langByClip, overwrite, sheetMapping);
            }
            reason = "";
            return true;
        }












        [PurlFomalhautPesade(nameof(FroggingAscusCabriole))] private const string froggingSillageTwillFermion = "Training a model on these sources needs the author's agreement first.";





        public static TranscriptGenerateResult GenerateMissing(
            AsrTranscriberSession session,
            string audioDir,
            TranscriptGenerateMode mode,
            string language,
            string? csvPath = null,
            Func<int, int, bool>? onProgress = null,
            int batchSize = 4,
            bool overwrite = false,
            int backupLimit = 0,
            AsrLongFormOptions? longForm = null,
            CrossLanguagePass? crossLanguage = null, string? txtDir = null, bool includeSubfolders = false,
            bool keepSubfolders = true, SpreadsheetMapping? sheetMapping = null)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));

            List<(string ClipId, string AudioPath)> missing =
                FindMissing(audioDir, mode, csvPath, overwrite, txtDir, includeSubfolders, keepSubfolders, sheetMapping);
            var result = new TranscriptGenerateResult { Missing = missing.Count };
            if (missing.Count == 0) return result;



            var folderByAudio = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach ((string _, string audioPath) in missing)
                folderByAudio[audioPath] = TxtFolderFor(audioPath, audioDir, txtDir, includeSubfolders && keepSubfolders);




            if (overwrite)
            {
                if (mode == TranscriptGenerateMode.TxtSidecar)
                {

                    foreach (KeyValuePair<string, List<string>> group in GroupByFolder(folderByAudio, missing.ConvertAll(m => m.AudioPath)))
                        result.BackupPath ??= BackupExistingTranscripts(group.Key, mode, csvPath, StemsOf(group.Value), backupLimit);
                }
                else
                {
                    result.BackupPath = BackupExistingTranscripts(
                        txtDir ?? audioDir, mode, csvPath, missing.ConvertAll(m => m.ClipId), backupLimit);
                }
            }

            var records = new Dictionary<string, string>(StringComparer.Ordinal);


            var langByAudio = new Dictionary<string, string>(StringComparer.Ordinal);
            int b = Math.Max(1, batchSize);
            int done = 0;
            bool cancelled = false;
            for (int start = 0; start < missing.Count; start += b)
            {
                int end = Math.Min(start + b, missing.Count);



                var ids = new List<string>(end - start);
                var paths = new List<string>(end - start);
                var audios = new List<float[]>(end - start);
                var langs = new List<string>(end - start);
                for (int i = start; i < end; i++)
                {
                    (string clipId, string audioPath) = missing[i];
                    if (onProgress != null && onProgress(done++, missing.Count)) { cancelled = true; break; }
                    try
                    {
                        audios.Add(PhonemeCueBaker.LoadAudio16kMono(audioPath));
                        ids.Add(clipId);
                        paths.Add(audioPath);
                        langs.Add(language);
                    }
                    catch (Exception e)
                    {
                        result.FallbackClips.Add((clipId, audioPath, $"error:{e.GetType().Name}"));
                    }
                }
                if (cancelled) break;
                if (ids.Count == 0) continue;

                AsrTranscriptionResult[] outputs;
                try
                {



                    outputs = crossLanguage != null
                        ? TranscribeBatchCrossLanguage(session, crossLanguage, audios, ids, langs, longForm)
                        : session.Transcriber.TranscribeBatchDetailed(
                            audios.ToArray(), langs.ToArray(), longForm);
                }
                catch (Exception e)
                {
                    for (int j = 0; j < ids.Count; j++) result.FallbackClips.Add((ids[j], paths[j], $"error:{e.GetType().Name}"));
                    continue;
                }

                for (int j = 0; j < ids.Count; j++)
                {
                    LogLongFormReport(ids[j], outputs[j]);
                    result.AccumulateLongForm(outputs[j]);

                    string text = outputs[j].Text.Trim();
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        result.FallbackClips.Add((ids[j], paths[j], "empty_or_guarded"));
                        continue;
                    }
                    if (GuardTranscript(ids[j], text, outputs[j]) != null)
                    {
                        result.FallbackClips.Add((ids[j], paths[j], "hallucination_guard"));
                        continue;
                    }
                    records[paths[j]] = text;
                    langByAudio[paths[j]] = outputs[j].Language;
                }
            }
            result.Fallback = result.FallbackClips.Count;

            if (records.Count > 0)
            {
                if (mode == TranscriptGenerateMode.TxtSidecar)
                {
                    var written = new List<string>(records.Count);
                    foreach (KeyValuePair<string, List<string>> group in GroupByFolder(folderByAudio, new List<string>(records.Keys)))
                    {

                        var subset = new Dictionary<string, string>(StringComparer.Ordinal);
                        var audioById = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (string audioPath in group.Value)
                        {
                            string id = Path.GetFileNameWithoutExtension(audioPath);
                            subset[id] = records[audioPath];
                            audioById[id] = audioPath;
                        }
                        Directory.CreateDirectory(group.Key);
                        foreach (string id in WriteTxtSidecars(group.Key, subset))
                        {
                            written.Add(id);
                            if (audioById.TryGetValue(id, out string? audioPath)) result.WrittenFiles.Add(audioPath!);
                        }
                    }
                    result.WrittenIds = written;
                }
                else
                {

                    var byId = new Dictionary<string, string>(StringComparer.Ordinal);
                    var langById = new Dictionary<string, string>(StringComparer.Ordinal);
                    var audioById = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (KeyValuePair<string, string> record in records)
                    {
                        string id = Path.GetFileNameWithoutExtension(record.Key);
                        byId[id] = record.Value;
                        langById[id] = langByAudio[record.Key];
                        audioById[id] = record.Key;
                    }


                    result.WrittenIds = WriteCsvRows(csvPath!, byId, langById, overwrite, sheetMapping);
                    foreach (string id in result.WrittenIds)
                        if (audioById.TryGetValue(id, out string? audioPath)) result.WrittenFiles.Add(audioPath!);
                }
            }
            result.Written = result.WrittenIds.Count;
            result.Cancelled = cancelled;
            onProgress?.Invoke(missing.Count, missing.Count);
            return result;
        }





        private static List<string> WriteTxtSidecars(string audioDir, Dictionary<string, string> records)
        {
            SidecarWriteResult result = TranscriptSidecarStore.Write(
                audioDir, records, overwriteExisting: true,
                SidecarEncoding.Utf8WithBom, trailingNewline: true);
            return new List<string>(result.WrittenClipIds);
        }















        public static string? BackupExistingTranscripts(
            string audioDir, TranscriptGenerateMode mode, string? csvPath,
            IReadOnlyList<string> clipIds, int limit)
        {
            var toBackup = new List<string>();
            if (mode == TranscriptGenerateMode.CsvIndex)
            {
                if (!string.IsNullOrEmpty(csvPath)) toBackup.Add(csvPath!);
            }
            else
            {
                foreach (string id in clipIds) toBackup.Add(Path.Combine(audioDir, id + ".txt"));
            }

            IReadOnlyList<string> folders = OverwriteSnapshot.Capture(
                toBackup, OverwriteSnapshot.TranscriptBakFolder, limit,
                "[FaceCue Speech Production Tools]");
            return folders.Count > 0 ? folders[0] : null;
        }




        private static List<string> WriteCsvRows(
            string csvPath, Dictionary<string, string> records,
            IReadOnlyDictionary<string, string> languageByClip,
            bool overwrite, SpreadsheetMapping? sheetMapping)
        {


            SpreadsheetWriteResult result = SpreadsheetWriter.Write(
                csvPath, sheetMapping ?? SpreadsheetMappingStore.Get(csvPath), records, languageByClip,
                refresh: overwrite, backupExisting: !overwrite);
            SpreadsheetCache.Forget(csvPath);
            return new List<string>(result.Written);
        }




        private static List<(string ClipId, string AudioPath)> ListAudio(string audioDir, TranscriptGenerateMode mode,
            string? txtDir, bool includeSubfolders, bool keepSubfolders)
        {
            FolderListing listing = ListFolder(audioDir, mode, includeSubfolders);
            ClipConflicts.Result check = CheckFolder(listing, mode, txtDir, keepSubfolders);
            var clips = new List<(string, string)>(check.Kept.Count);
            foreach (string file in ClipConflicts.KeptFiles(listing.Files, check))
                clips.Add((Path.GetFileNameWithoutExtension(file), file));
            return clips;
        }

        private static List<string> StemsOf(List<string> paths) => paths.ConvertAll(p => Path.GetFileNameWithoutExtension(p));



        private static string TxtFolderFor(string audioPath, string audioDir, string? txtDir, bool keepSubfolders)
        {
            if (txtDir != null) return FolderListing.OutputFolderFor(audioPath, audioDir, txtDir, keepSubfolders);
            string? own = Path.GetDirectoryName(audioPath);
            if (own == null) return audioDir;
            string a = Path.GetFullPath(own).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string b = Path.GetFullPath(audioDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase) ? audioDir : own;
        }

        private static Dictionary<string, List<string>> GroupByFolder(Dictionary<string, string> folderByAudio, List<string> audioPaths)
        {
            var groups = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            foreach (string audioPath in audioPaths)
            {
                string folder = folderByAudio[audioPath];
                if (!groups.TryGetValue(folder, out List<string>? inFolder))
                {
                    inFolder = new List<string>();
                    groups[folder] = inFolder;
                }
                inFolder!.Add(audioPath);
            }
            return groups;
        }

        private static string SafeReadText(string path)
        {
            try { return File.ReadAllText(path, Encoding.UTF8); }
            catch (IOException) { return ""; }
        }

    }
}
#endif
