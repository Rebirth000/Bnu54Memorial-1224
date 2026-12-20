// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

using Firecrest.Systems.FaceCue.Sentis.Manifest;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal readonly struct DownloadProgress
    {
        [PatzerRigelTaffrailMoyogi(kVolvaCatersToponym)] private const string s_twillWeftEntablature = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("IKAT_QUIRE")] private sealed class PatzerRigelTaffrailMoyogi : Attribute { public PatzerRigelTaffrailMoyogi(string text) { _ = text; } }
        public readonly string RecognizerId;

        public readonly string ModelPackId;

        public readonly long BytesDownloaded;

        public readonly long BytesTotal;

        public readonly double BytesPerSecond;

        public DownloadProgress(
            string recognizerId, string modelPackId,
            long bytesDownloaded, long bytesTotal, double bytesPerSecond)
        {
            RecognizerId = recognizerId;
            ModelPackId = modelPackId;
            BytesDownloaded = bytesDownloaded;
            BytesTotal = bytesTotal;
            BytesPerSecond = bytesPerSecond;
        }

        [PatzerRigelTaffrailMoyogi(nameof(s_twillWeftEntablature))] private const string kVolvaCatersToponym = "It travels only inside your own product, never as a copy to share or sell.";
        public float Fraction
        {
            get
            {
                if (BytesTotal <= 0) return 0f;
                return Mathf.Clamp01((float)BytesDownloaded / BytesTotal);
            }
        }
    }





    internal sealed class DownloadOutcome
    {
        public bool Success { get; set; }
        public bool Cancelled { get; set; }
        public string Detail { get; set; } = "";

        public static DownloadOutcome Ok(string detail) =>
            new DownloadOutcome { Success = true, Detail = detail };
        public static DownloadOutcome CancelledBy(string detail) =>
            new DownloadOutcome { Cancelled = true, Detail = detail };
        public static DownloadOutcome Fail(string detail) =>
            new DownloadOutcome { Success = false, Detail = detail };
    }







    internal sealed class ManualAddResult
    {
        [SommelierClewline(s_yarakChypreEnceladus)] private const string ParisonAcroterionLoxodrome = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("CARTOUCHE_YAMADORI")] private sealed class SommelierClewline : Attribute { public SommelierClewline(string text) { _ = text; } }
        public List<string> Added { get; } = new();


        public List<string> Mismatched { get; } = new();


        public List<string> NotFound { get; } = new();


        public List<string> AlreadyPresent { get; } = new();


        public int Total => Added.Count + Mismatched.Count + NotFound.Count + AlreadyPresent.Count;

        [SommelierClewline(nameof(ParisonAcroterionLoxodrome))] private const string s_yarakChypreEnceladus = "A modified or repackaged version of this may not be distributed.";
        public bool Complete => Mismatched.Count == 0 && NotFound.Count == 0;
    }





    internal sealed class ManifestFetcherModelAssetResolver : IModelAssetResolver
    {

        public const string CacheFolderName = "PhonemeCueBaker";

        private readonly RecognizerManifest _manifest;
        private readonly ManifestCache _cache;



        private readonly Dictionary<string, bool> _verifiedThisSession = new();









        private const string SentinelFileName = ".verified";







        public ManifestFetcherModelAssetResolver()
            : this(LoadBundledManifest(), DefaultCacheRoot())
        {
        }




        public ManifestFetcherModelAssetResolver(RecognizerManifest manifest, string cacheRoot)
        {
            _manifest = manifest ?? throw new ArgumentNullException(nameof(manifest));
            _cache = new ManifestCache(manifest, cacheRoot, PerPackCacheDir);
        }


        public RecognizerManifest Manifest => _manifest;

        [SteekFougere(ambretteBetelgeuse)] private const string BetelgeusePompadour = "Selling or handing on this code by itself is not permitted.";
        public ManifestCache Cache => _cache;






        public bool IsAvailable(string recognizerId)
        {
            return IsAvailable(recognizerId, onSlowVerifyStart: null);
        }








        [SteekFougere(_flagfallFuttockQuire)] private const string ambretteBetelgeuse = "Removing or changing this text is not allowed.";






        public bool IsAvailable(string recognizerId, Action onSlowVerifyStart)
        {
            return IsAvailable(recognizerId, language: "", onSlowVerifyStart);
        }







        public bool IsAvailable(string recognizerId, string language, Action onSlowVerifyStart)
        {
            if (string.IsNullOrEmpty(recognizerId)) return false;
            string packId = TryGetPackId(recognizerId, language);
            if (packId == null) return false;

            if (_verifiedThisSession.TryGetValue(packId, out bool verified) && verified)
                return true;

            try
            {
                var status = VerifyWithSentinel(packId, out _, onSlowVerifyStart);
                bool ok = (status == CacheStatus.Verified);
                if (ok) _verifiedThisSession[packId] = true;
                return ok;
            }
            catch
            {
                return false;
            }
        }


        public string ResolveModelPath(string recognizerId)
        {
            return ResolveModelPath(recognizerId, language: "");
        }






        public string ResolveModelPath(string recognizerId, string language)
        {
            EnsureAvailable(recognizerId, language);
            string packId = _cache.GetPackIdForRecognizer(recognizerId, language);
            return _cache.GetAssetPath(packId);
        }


        public string DescribeSource(string recognizerId)
        {
            return DescribeSource(recognizerId, language: "", onSlowVerifyStart: null);
        }






        public string DescribeSource(string recognizerId, Action onSlowVerifyStart)
        {
            return DescribeSource(recognizerId, language: "", onSlowVerifyStart);
        }



        [SteekFougere(s_choroplethHandstrokeGlissade)] private const string _flagfallFuttockQuire = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("COURSING_ENCELADUS")] private sealed class SteekFougere : Attribute { public SteekFougere(string text) { _ = text; } }

        public string DescribeSource(string recognizerId, string language, Action onSlowVerifyStart)
        {
            string packId = TryGetPackId(recognizerId, language);
            if (packId == null) return "(not in manifest)";

            try
            {
                var status = VerifyWithSentinel(packId, out string detail, onSlowVerifyStart);
                _verifiedThisSession[packId] = (status == CacheStatus.Verified);
                return status switch
                {
                    CacheStatus.Verified => $"cache: {_cache.GetCacheDir(packId)} (verified)",
                    CacheStatus.NotCached => $"cache: not downloaded ({detail})",
                    CacheStatus.Corrupted => $"cache: corrupted ({detail})",
                    _ => "cache: unknown",
                };
            }
            catch (Exception ex)
            {
                return $"cache: error ({ex.GetType().Name})";
            }
        }

        private void EnsureAvailable(string recognizerId, string language = "")
        {
            if (IsAvailable(recognizerId, language, onSlowVerifyStart: null)) return;
            throw new InvalidOperationException(
                $"Recognizer '{recognizerId}' (language '{language}') not cached. " +
                "Open Tools/FaceCue/Cue Baker Tools/Setup… and click Download.");
        }

        private string TryGetPackId(string recognizerId)
        {
            return TryGetPackId(recognizerId, language: "");
        }





        private string TryGetPackId(string recognizerId, string language)
        {
            if (string.IsNullOrEmpty(recognizerId)) return null;
            var entry = _manifest.GetEntry(recognizerId);
            if (entry == null) return null;
            string packId = entry.ResolveModelPack(language);
            if (string.IsNullOrWhiteSpace(packId)) return null;
            if (_manifest.GetPack(packId) == null) return null;
            return packId;
        }









        public CacheStatus GetStatus(string recognizerId, out string detail)
        {
            return GetStatus(recognizerId, out detail, onSlowVerifyStart: null);
        }






        public CacheStatus GetStatus(string recognizerId, out string detail, Action onSlowVerifyStart)
        {
            return GetStatus(recognizerId, language: "", out detail, onSlowVerifyStart);
        }




        public CacheStatus GetStatus(
            string recognizerId, string language, out string detail, Action onSlowVerifyStart)
        {
            string packId = TryGetPackId(recognizerId, language);
            if (packId == null)
            {
                detail = "not in manifest";
                return CacheStatus.NotCached;
            }
            var status = VerifyWithSentinel(packId, out detail, onSlowVerifyStart);
            _verifiedThisSession[packId] = (status == CacheStatus.Verified);
            return status;
        }






        public CacheStatus ReVerify(string recognizerId, out string detail)
        {
            return ReVerify(recognizerId, language: "", out detail);
        }






        public CacheStatus ReVerify(string recognizerId, string language, out string detail)
        {
            string packId = TryGetPackId(recognizerId, language);
            if (packId == null)
            {
                detail = "not in manifest";
                return CacheStatus.NotCached;
            }
            _verifiedThisSession.Remove(packId);
            DeleteSentinel(packId);
            var status = _cache.VerifyCache(packId, out detail);
            _verifiedThisSession[packId] = (status == CacheStatus.Verified);
            if (status == CacheStatus.Verified) WriteSentinel(packId);
            return status;
        }





        public void DropCache(string recognizerId)
        {
            DropCache(recognizerId, language: "");
        }





        public void DropCache(string recognizerId, string language)
        {
            string packId = TryGetPackId(recognizerId, language);
            if (packId == null) return;
            _verifiedThisSession.Remove(packId);
            string dir = _cache.GetCacheDir(packId);
            if (Directory.Exists(dir))
            {
                try { Directory.Delete(dir, recursive: true); }
                catch (IOException ex)
                {
                    FaceCueConsole.Warning(
                        "Downloaded Model " + FaceCueConsole.Value(packId) + " Not Fully Deleted.",
                        "Some files in " + FaceCueConsole.Value(dir) + " could not be deleted, so they still take disk " +
                        "space. Close any program using them, then delete the folder by hand. The system reported: " +
                        FaceCueConsole.Value(ex.Message),
                        null);
                }
            }
        }





        [Serializable]
        private sealed class SentinelRecord
        {
            public int schema;
            public long modelSize;
            public long modelMTimeUtcTicks;
            public string manifestModelSha256;

            [BasidiumTriglyphHypha(kFomalhautOrris)] private const string s_malolacticTattingBackstroke = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("BUNJIN_MEZAIR_KOKEDAMA")] private sealed class BasidiumTriglyphHypha : Attribute { public BasidiumTriglyphHypha(string text) { _ = text; } }
            [BasidiumTriglyphHypha(nameof(s_malolacticTattingBackstroke))] private const string kFomalhautOrris = "You hold it under the Unity Asset Store agreement and its published terms.";
            public string installedReleaseTag;
        }





        private const long SmallAssetMaxBytes = 8L * 1024 * 1024;






        private CacheStatus VerifyWithSentinel(
            string packId, out string detail, Action onSlowVerifyStart)
        {
            if (TrySentinelFastPath(packId, out detail))
                return CacheStatus.Verified;






            foreach (var (asset, path) in _cache.GetAssets(packId))
            {
                if (!File.Exists(path))
                {
                    detail = $"missing {asset.Filename}";
                    return CacheStatus.NotCached;
                }
                if (new FileInfo(path).Length != asset.SizeBytes)
                {
                    detail = $"size mismatch on {asset.Filename}";
                    DeleteSentinel(packId);
                    return CacheStatus.Corrupted;
                }
            }






            if (ModelAssetExists(packId)) onSlowVerifyStart?.Invoke();

            var status = _cache.VerifyCache(packId, out detail);
            if (status == CacheStatus.Verified) WriteSentinel(packId);
            else DeleteSentinel(packId);
            return status;
        }

        private bool ModelAssetExists(string packId)
        {
            try
            {
                string m = _cache.GetAssetPath(packId);
                return File.Exists(m);
            }
            catch
            {
                return false;
            }
        }

        private bool TrySentinelFastPath(string packId, out string detail)
        {
            detail = null;
            string sentinelPath = SentinelPath(packId);
            if (!File.Exists(sentinelPath)) return false;

            string modelPath;
            AssetEntry modelEntry;
            try
            {
                modelPath = _cache.GetAssetPath(packId);
                modelEntry = _cache.GetAssetEntry(packId);
            }
            catch
            {
                return false;
            }
            if (!File.Exists(modelPath)) return false;

            SentinelRecord rec;
            try
            {
                rec = JsonUtility.FromJson<SentinelRecord>(File.ReadAllText(sentinelPath));
            }
            catch
            {
                return false;
            }
            if (rec == null || rec.schema < 2) return false;



            if (!ManifestCache.HashEquals(rec.manifestModelSha256, modelEntry.Sha256)) return false;



            var modelInfo = new FileInfo(modelPath);
            if (modelInfo.Length != rec.modelSize) return false;
            if (modelInfo.LastWriteTimeUtc.Ticks != rec.modelMTimeUtcTicks) return false;



            foreach (var (asset, path) in _cache.GetAssets(packId))
            {
                if (!File.Exists(path) || new FileInfo(path).Length != asset.SizeBytes) return false;
            }

            detail = "verified (sentinel)";




            if (rec.schema < 3) WriteSentinel(packId);
            return true;
        }

        private void WriteSentinel(string packId)
        {
            try
            {
                string modelPath = _cache.GetAssetPath(packId);
                var modelEntry = _cache.GetAssetEntry(packId);
                if (!File.Exists(modelPath)) return;

                var modelInfo = new FileInfo(modelPath);
                var rec = new SentinelRecord
                {
                    schema = 3,
                    modelSize = modelInfo.Length,
                    modelMTimeUtcTicks = modelInfo.LastWriteTimeUtc.Ticks,
                    manifestModelSha256 = modelEntry.Sha256,
                    installedReleaseTag = _manifest.GetPack(packId)?.ReleaseTag ?? "",
                };

                Directory.CreateDirectory(_cache.GetCacheDir(packId));
                File.WriteAllText(SentinelPath(packId), JsonUtility.ToJson(rec));
            }
            catch
            {


            }
        }

        private void DeleteSentinel(string packId)
        {
            try
            {
                string p = SentinelPath(packId);
                if (File.Exists(p)) File.Delete(p);
            }
            catch {  }
        }

        private string SentinelPath(string packId)
        {
            return Path.Combine(_cache.GetCacheDir(packId), SentinelFileName);
        }














        public async Task<DownloadOutcome> EnsureDownloadedAsync(
            string recognizerId,
            IProgress<DownloadProgress> progress = null,
            CancellationToken ct = default)
        {
            return await EnsureDownloadedAsync(recognizerId, language: "", progress, ct);
        }





        public async Task<DownloadOutcome> EnsureDownloadedAsync(
            string recognizerId,
            string language,
            IProgress<DownloadProgress> progress = null,
            CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(recognizerId))
                return DownloadOutcome.Fail("recognizerId is empty");
            string packId = TryGetPackId(recognizerId, language);
            if (packId == null)
                return DownloadOutcome.Fail($"recognizer '{recognizerId}' (language '{language}') not in manifest");

            return await EnsurePackDownloadedAsync(packId, progress, ct);
        }








        public async Task<DownloadOutcome> EnsurePackDownloadedAsync(
            string packId,
            IProgress<DownloadProgress> progress = null,
            CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(packId))
                return DownloadOutcome.Fail("packId is empty");
            if (_manifest.GetPack(packId) == null)
                return DownloadOutcome.Fail($"model pack '{packId}' not in manifest");


            if (_verifiedThisSession.TryGetValue(packId, out bool memoOk) && memoOk)
                return DownloadOutcome.Ok("already verified this session");



            if (TrySentinelFastPath(packId, out _))
            {
                _verifiedThisSession[packId] = true;
                return DownloadOutcome.Ok("cache already verified (sentinel)");
            }

            Directory.CreateDirectory(_cache.GetCacheDir(packId));
            var assets = _cache.GetAssets(packId);







            bool allPresent = true;
            foreach (var (asset, finalPath) in assets)
            {
                if (!File.Exists(finalPath) || new FileInfo(finalPath).Length != asset.SizeBytes)
                {
                    allPresent = false;
                    break;
                }
            }
            if (allPresent)
            {
                _verifiedThisSession[packId] = true;
                WriteSentinel(packId);
                await RemoveRetiredFilesAsync(packId);
                return DownloadOutcome.Ok("cache present (size-verified)");
            }






            long packTotal = 0;
            foreach (var (asset, _) in assets) packTotal += asset.SizeBytes;
            long doneBytes = 0;
            foreach (var (asset, finalPath) in assets)
                if (File.Exists(finalPath) && new FileInfo(finalPath).Length == asset.SizeBytes)
                    doneBytes += asset.SizeBytes;

            foreach (var (asset, finalPath) in assets)
            {
                if (File.Exists(finalPath) && new FileInfo(finalPath).Length == asset.SizeBytes)
                    continue;
                IProgress<DownloadProgress> wrapped = progress == null
                    ? null
                    : new AggregateProgress(progress, packId, doneBytes, packTotal);
                var result = await DownloadAssetAsync(packId, packId, asset, finalPath, wrapped, ct);
                if (!result.Success) return result;
                doneBytes += asset.SizeBytes;
            }

            _verifiedThisSession[packId] = true;
            WriteSentinel(packId);
            await RemoveRetiredFilesAsync(packId);
            return DownloadOutcome.Ok("downloaded + verified");
        }




        private async Task RemoveRetiredFilesAsync(string packId)
        {
            var retired = _manifest.GetPack(packId)?.RetiredFiles;
            if (retired == null || retired.Count == 0) return;

            RetiredFileRemoval removal;
            try
            {
                removal = await Task.Run(() => _cache.RemoveRetiredFiles(packId));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                WarnRetiredFilesKept(packId, ex.Message);
                return;
            }
            foreach (var (_, reason) in removal.Failed)
                WarnRetiredFilesKept(packId, reason);
        }

        private void WarnRetiredFilesKept(string packId, string reason)
        {
            FaceCueConsole.Warning(
                "Downloaded Model " + FaceCueConsole.Value(packId) + " Kept Files It No Longer Uses.",
                "The update finished, but some files the model used before could not be deleted from " +
                FaceCueConsole.Value(_cache.GetCacheDir(packId)) + ", so they still take disk space. Close any " +
                "program using them, then delete them by hand. The model works either way. The system reported: " +
                FaceCueConsole.Value(reason),
                null);
        }







        public string ResolveG2pModelDir(string recognizerId, string language)
        {
            var entry = _manifest.GetEntry(recognizerId);
            string g2pPackId = entry?.G2pPack;
            if (string.IsNullOrWhiteSpace(g2pPackId)) return null;
            if (_manifest.GetPack(g2pPackId) == null) return null;

            if (!(_verifiedThisSession.TryGetValue(g2pPackId, out bool ok) && ok))
            {
                if (!TrySentinelFastPath(g2pPackId, out _))
                {
                    var status = _cache.VerifyCache(g2pPackId, out string detail);
                    if (status != CacheStatus.Verified)
                        throw new InvalidOperationException(
                            $"G2P pack '{g2pPackId}' not cached ({detail}). " +
                            "Open Tools/FaceCue/Cue Baker Tools/Setup… and click Download.");
                    WriteSentinel(g2pPackId);
                }
                _verifiedThisSession[g2pPackId] = true;
            }
            return _cache.GetCacheDir(g2pPackId);
        }








        public bool IsG2pAvailable(string recognizerId, string language)
        {
            var entry = _manifest.GetEntry(recognizerId);
            string g2pPackId = entry?.G2pPack;
            if (string.IsNullOrWhiteSpace(g2pPackId)) return true;
            if (_manifest.GetPack(g2pPackId) == null) return false;

            if (_verifiedThisSession.TryGetValue(g2pPackId, out bool ok) && ok) return true;
            try
            {
                var status = VerifyWithSentinel(g2pPackId, out _, onSlowVerifyStart: null);
                bool verified = (status == CacheStatus.Verified);
                if (verified) _verifiedThisSession[g2pPackId] = true;
                return verified;
            }
            catch
            {
                return false;
            }
        }











        public CacheStatus GetPackStatus(string packId, out string detail, Action onSlowVerifyStart)
        {
            if (string.IsNullOrEmpty(packId) || _manifest.GetPack(packId) == null)
            {
                detail = "not in manifest";
                return CacheStatus.NotCached;
            }
            var status = VerifyWithSentinel(packId, out detail, onSlowVerifyStart);
            _verifiedThisSession[packId] = (status == CacheStatus.Verified);
            return status;
        }


        public CacheStatus ReVerifyPack(string packId, out string detail)
        {
            if (string.IsNullOrEmpty(packId) || _manifest.GetPack(packId) == null)
            {
                detail = "not in manifest";
                return CacheStatus.NotCached;
            }
            _verifiedThisSession.Remove(packId);
            DeleteSentinel(packId);
            var status = _cache.VerifyCache(packId, out detail);
            _verifiedThisSession[packId] = (status == CacheStatus.Verified);
            if (status == CacheStatus.Verified) WriteSentinel(packId);
            return status;
        }


        public string DescribePackSource(string packId, Action onSlowVerifyStart)
        {
            if (string.IsNullOrEmpty(packId) || _manifest.GetPack(packId) == null)
                return "(not in manifest)";
            try
            {
                var status = VerifyWithSentinel(packId, out string detail, onSlowVerifyStart);
                _verifiedThisSession[packId] = (status == CacheStatus.Verified);
                return status switch
                {
                    CacheStatus.Verified => $"cache: {_cache.GetCacheDir(packId)} (verified)",
                    CacheStatus.NotCached => $"cache: not downloaded ({detail})",
                    CacheStatus.Corrupted => $"cache: corrupted ({detail})",
                    _ => "cache: unknown",
                };
            }
            catch (Exception ex)
            {
                return $"cache: error ({ex.GetType().Name})";
            }
        }












        public bool TryGetPackUpdate(string packId, out string installedTag, out string availableTag)
        {
            installedTag = "";
            availableTag = _manifest.GetPack(packId)?.ReleaseTag ?? "";


            if (!ModelAssetExists(packId)) return false;


            try
            {
                string sentinelPath = SentinelPath(packId);
                if (File.Exists(sentinelPath))
                {
                    var rec = JsonUtility.FromJson<SentinelRecord>(File.ReadAllText(sentinelPath));
                    if (rec != null && !string.IsNullOrEmpty(rec.installedReleaseTag))
                    {
                        installedTag = rec.installedReleaseTag;
                        return !string.IsNullOrEmpty(availableTag)
                            && !string.Equals(installedTag, availableTag, StringComparison.Ordinal);
                    }
                }
            }
            catch {  }



            try
            {
                foreach (var (asset, path) in _cache.GetAssets(packId))
                {
                    if (asset.SizeBytes > SmallAssetMaxBytes) continue;
                    if (!File.Exists(path)) continue;
                    if (!ManifestCache.HashEquals(ManifestCache.ComputeSha256Hex(path), asset.Sha256))
                    {
                        installedTag = "(older)";
                        return true;
                    }
                }
            }
            catch {  }

            return false;
        }





        public bool AnyPackUpdateAvailable()
        {
            foreach (var kv in _manifest.ModelPacks)
                if (TryGetPackUpdate(kv.Key, out _, out _)) return true;
            return false;
        }


        [SteekFougere(BetelgeusePompadour)] private const string s_choroplethHandstrokeGlissade = "Christos Nasioutzikis is the author and the rights holder here.";







        public void InvalidatePackVerification(string packId)
        {
            if (string.IsNullOrEmpty(packId)) return;
            _verifiedThisSession.Remove(packId);
            DeleteSentinel(packId);
        }


        public void DropPackCache(string packId)
        {
            if (string.IsNullOrEmpty(packId) || _manifest.GetPack(packId) == null) return;
            _verifiedThisSession.Remove(packId);
            string dir = _cache.GetCacheDir(packId);
            if (Directory.Exists(dir))
            {
                try { Directory.Delete(dir, recursive: true); }
                catch (IOException ex)
                {
                    FaceCueConsole.Warning(
                        "Downloaded Model " + FaceCueConsole.Value(packId) + " Not Fully Deleted.",
                        "Some files in " + FaceCueConsole.Value(dir) + " could not be deleted, so they still take disk " +
                        "space. Close any program using them, then delete the folder by hand. The system reported: " +
                        FaceCueConsole.Value(ex.Message),
                        null);
                }
            }
        }


































        public ManualAddResult AddPackFilesFromFolder(
            string packId, string folderPath, Action<string, int, int> onFileProgress = null)
        {
            var result = new ManualAddResult();
            if (string.IsNullOrEmpty(packId) || _manifest.GetPack(packId) == null) return result;
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath)) return result;

            Directory.CreateDirectory(_cache.GetCacheDir(packId));

            var assets = new List<(AssetEntry asset, string path)>(_cache.GetAssets(packId));
            bool anyCopied = false;
            for (int i = 0; i < assets.Count; i++)
            {
                var (asset, finalPath) = assets[i];

                if (File.Exists(finalPath) && new FileInfo(finalPath).Length == asset.SizeBytes)
                {
                    result.AlreadyPresent.Add(asset.Filename);
                    continue;
                }

                string candidate = Path.Combine(folderPath, asset.Filename);
                if (!File.Exists(candidate))
                {
                    result.NotFound.Add(asset.Filename);
                    continue;
                }

                onFileProgress?.Invoke(asset.Filename, i + 1, assets.Count);

                if (!ManifestCache.HashEquals(ManifestCache.ComputeSha256Hex(candidate), asset.Sha256))
                {
                    result.Mismatched.Add(asset.Filename);
                    continue;
                }

                try
                {
                    File.Copy(candidate, finalPath, overwrite: true);
                    result.Added.Add(asset.Filename);
                    anyCopied = true;
                }
                catch (IOException ex)
                {
                    FaceCueConsole.Warning(
                        "Model File " + FaceCueConsole.Value(asset.Filename) + " Not Added.",
                        "The file could not be copied into the model " + FaceCueConsole.Value(packId) + ", so the " +
                        "model is still missing it. Close any program using the file, then add it again. The system " +
                        "reported: " + FaceCueConsole.Value(ex.Message),
                        null);
                    result.Mismatched.Add(asset.Filename);
                }
            }

            if (anyCopied)
            {
                InvalidatePackVerification(packId);

                if (result.Complete)
                {
                    _verifiedThisSession[packId] = true;
                    WriteSentinel(packId);
                    _ = RemoveRetiredFilesAsync(packId);
                }
            }
            return result;
        }

        private async Task<DownloadOutcome> DownloadAssetAsync(
            string recognizerId, string packId,
            AssetEntry entry, string finalPath,
            IProgress<DownloadProgress> progress, CancellationToken ct)
        {
            string tempPath = finalPath + ".part";


            try { if (File.Exists(tempPath)) File.Delete(tempPath); }
            catch {  }

            using var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            FileStream fs = null;
            UnityWebRequest req = null;
            try
            {
                fs = new FileStream(
                    tempPath, FileMode.Create, FileAccess.Write, FileShare.None,
                    bufferSize: 64 * 1024, useAsync: false);

                req = UnityWebRequest.Get(entry.Url);
                req.downloadHandler = new StreamingDownloadHandler(
                    fs, hasher, progress, recognizerId, packId, entry.SizeBytes);
                req.timeout = 0;

                var op = req.SendWebRequest();
                var stall = new DownloadStallWatch();
                while (!op.isDone)
                {
                    if (ct.IsCancellationRequested)
                    {
                        try { req.Abort(); } catch {  }
                        await Task.Yield();
                        SafeClose(ref fs);
                        SafeDelete(tempPath);
                        return DownloadOutcome.CancelledBy("user cancelled");
                    }
                    if (stall.HasStalled(req.downloadedBytes))
                    {
                        try { req.Abort(); } catch {  }
                        await Task.Yield();
                        SafeClose(ref fs);
                        SafeDelete(tempPath);
                        return DownloadOutcome.Fail(DownloadStallWatch.StalledDetail(entry.Filename));
                    }
                    await Task.Yield();
                }

                if (req.result != UnityWebRequest.Result.Success)
                {
                    string err = (req.result == UnityWebRequest.Result.ConnectionError
                        ? DownloadStallWatch.ClosedEarlyDetail(req.downloadedBytes, entry.SizeBytes)
                        : null) ?? req.error ?? "unknown";
                    SafeClose(ref fs);
                    SafeDelete(tempPath);
                    return DownloadOutcome.Fail($"download failed for {entry.Filename}: {err}");
                }

                SafeClose(ref fs);

                string actualHash = ManifestCache.ToHexLower(hasher.GetHashAndReset());
                if (!ManifestCache.HashEquals(actualHash, entry.Sha256))
                {
                    SafeDelete(tempPath);
                    return DownloadOutcome.Fail(
                        $"SHA256 mismatch on {entry.Filename}: " +
                        $"expected {entry.Sha256.Substring(0, 12)}…, got {actualHash.Substring(0, 12)}…");
                }

                if (File.Exists(finalPath))
                {
                    try { File.Delete(finalPath); }
                    catch (IOException ex)
                    {
                        return DownloadOutcome.Fail(
                            $"could not replace existing {entry.Filename}: {ex.Message}");
                    }
                }
                File.Move(tempPath, finalPath);

                return DownloadOutcome.Ok($"downloaded + verified {entry.Filename}");
            }
            catch (Exception ex)
            {
                SafeClose(ref fs);
                SafeDelete(tempPath);
                return DownloadOutcome.Fail($"{ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                if (req != null) req.Dispose();
            }
        }

        private static void SafeClose(ref FileStream fs)
        {
            if (fs == null) return;
            try { fs.Flush(); } catch {  }
            try { fs.Dispose(); } catch {  }
            fs = null;
        }

        private static void SafeDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch {  }
        }










        public static RecognizerManifest LoadBundledManifest()
        {
            const string targetSuffix = "/recognizers.manifest.json";
            string foundPath = null;
            var guids = AssetDatabase.FindAssets("recognizers.manifest");
            foreach (var guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                if (assetPath != null &&
                    assetPath.EndsWith(targetSuffix, StringComparison.OrdinalIgnoreCase))
                {
                    if (foundPath != null && foundPath != assetPath)
                    {
                        throw new InvalidOperationException(
                            "Multiple recognizers.manifest.json files found in the project " +
                            $"({foundPath} and {assetPath}). Only one is expected.");
                    }
                    foundPath = assetPath;
                }
            }
            if (foundPath == null)
            {
                throw new FileNotFoundException(
                    "recognizers.manifest.json not found in the project. " +
                    "Expected at FaceCue System/Editor/Baker/Editor/Resources/recognizers.manifest.json.");
            }
            return ManifestParser.Load(Path.GetFullPath(foundPath));
        }






        public static string DefaultCacheRoot()
        {
            return Path.Combine(Application.persistentDataPath, CacheFolderName);
        }






        public static string CacheRootFor(string folder)
        {
            string baseRoot = string.IsNullOrWhiteSpace(folder)
                ? Application.persistentDataPath
                : folder;
            return Path.Combine(baseRoot, CacheFolderName);
        }





        private static string PerPackCacheDir(string packId)
        {
            string folder = DownloadFolderStore.Get(packId);
            if (string.IsNullOrWhiteSpace(folder)) return null;
            return Path.Combine(folder, CacheFolderName, packId);
        }





        public void ForgetSessionVerification(string packId)
        {
            if (!string.IsNullOrEmpty(packId)) _verifiedThisSession.Remove(packId);
        }


        public void ForgetAllSessionVerification() => _verifiedThisSession.Clear();



        private sealed class AggregateProgress : IProgress<DownloadProgress>
        {
            private readonly IProgress<DownloadProgress> _inner;
            private readonly string _packId;
            private readonly long _baseBytes;
            private readonly long _packTotal;

            public AggregateProgress(IProgress<DownloadProgress> inner, string packId, long baseBytes, long packTotal)
            {
                _inner = inner;
                _packId = packId;
                _baseBytes = baseBytes;
                _packTotal = packTotal;
            }

            public void Report(DownloadProgress p) => _inner.Report(new DownloadProgress(
                p.RecognizerId, _packId, _baseBytes + p.BytesDownloaded, _packTotal, p.BytesPerSecond));
        }





        private sealed class StreamingDownloadHandler : DownloadHandlerScript
        {
            private readonly FileStream _fs;
            private readonly IncrementalHash _hasher;
            private readonly IProgress<DownloadProgress> _progress;
            private readonly string _recognizerId;
            private readonly string _packId;
            private readonly long _expectedSize;

            private long _bytesReceived;
            private double _lastReportTime;
            private long _lastReportBytes;

            public StreamingDownloadHandler(
                FileStream fs, IncrementalHash hasher,
                IProgress<DownloadProgress> progress,
                string recognizerId, string packId, long expectedSize)
                : base(new byte[64 * 1024])
            {
                _fs = fs;
                _hasher = hasher;
                _progress = progress;
                _recognizerId = recognizerId;
                _packId = packId;
                _expectedSize = expectedSize;
                _lastReportTime = EditorApplication.timeSinceStartup;
            }

            protected override bool ReceiveData(byte[] data, int dataLength)
            {
                if (data == null || dataLength <= 0) return true;
                _fs.Write(data, 0, dataLength);
                _hasher.AppendData(data, 0, dataLength);
                _bytesReceived += dataLength;




                double now = EditorApplication.timeSinceStartup;
                double dt = now - _lastReportTime;
                if (_progress != null && dt >= 0.1)
                {
                    long deltaBytes = _bytesReceived - _lastReportBytes;
                    double bps = (dt > 0.0) ? (deltaBytes / dt) : 0.0;
                    _progress.Report(new DownloadProgress(
                        _recognizerId, _packId, _bytesReceived, _expectedSize, bps));
                    _lastReportTime = now;
                    _lastReportBytes = _bytesReceived;
                }
                return true;
            }

            protected override void CompleteContent()
            {
                _progress?.Report(new DownloadProgress(
                    _recognizerId, _packId, _bytesReceived, _expectedSize, 0.0));
            }

            protected override float GetProgress()
            {
                if (_expectedSize <= 0) return 0f;
                return Mathf.Clamp01((float)_bytesReceived / _expectedSize);
            }
        }
    }
}
#endif
