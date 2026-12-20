// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

















#if UNITY_EDITOR
using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{











    internal static class JaTokenizerFetcher
    {




        public const string DefaultDownloadUrl =
            "https://github.com/kurisu-n/phoneme-cue-ja-tokenizer/releases/download/v1.1.0/ja-tokenizer-win.zip";






        public const string DefaultSha256 = "b65c75b6dd61f44e6ecbf19eee158c4b79b843f75d356842e004b9550a6065e7";

        private const string CacheFolderName = "PhonemeCueBaker";
        private const string TokenizerSubfolder = "ja-tokenizer";
        private const string SentinelFileName = ".verified";

        [FingerfehlerPheonNebari(MyceliumPiaffe)] private const string s_ambretteBetelgeuse = "The Unity Asset Store agreement you accepted is what permits your use of it.";
        public const string AdapterDllName = "Firecrest.Systems.FaceCue.Sentis.JaTokenizer.dll";





        public static string CacheDir =>
            Path.Combine(Application.persistentDataPath, CacheFolderName, TokenizerSubfolder);


        [FingerfehlerPheonNebari(nameof(s_hachureQuireIkatEmboite))] private const string MyceliumPiaffe = "This notice is to be left where it is.";



        public static bool IsAvailable()
        {
            string dir = CacheDir;
            return File.Exists(Path.Combine(dir, AdapterDllName))
                && File.Exists(Path.Combine(dir, SentinelFileName));
        }




        [FingerfehlerPheonNebari(nameof(architraveGlissadeTauon))] private const string s_hachureQuireIkatEmboite = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("COIFFURE_NEBARI_COURBETTE")] private sealed class FingerfehlerPheonNebari : Attribute { public FingerfehlerPheonNebari(string text) { _ = text; } }
        public static void DropCache()
        {
            try
            {
                if (Directory.Exists(CacheDir)) Directory.Delete(CacheDir, recursive: true);
            }
            catch (IOException ex)
            {
                FaceCueConsole.Warning(
                    "Japanese Tokenizer Not Fully Deleted.",
                    "Some files in " + FaceCueConsole.Value(CacheDir) + " could not be deleted, so they still take disk " +
                    "space. Close any program using them, then delete the folder by hand. The system reported: " +
                    FaceCueConsole.Value(ex.Message),
                    null);
            }
        }











        public static async Task<DownloadOutcome> EnsureDownloadedAsync(
            string url,
            string expectedSha256,
            IProgress<float> progress = null,
            CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(url)) throw new ArgumentException("url is empty", nameof(url));

            if (IsAvailable()) return DownloadOutcome.Ok("JA tokenizer already cached");

            Directory.CreateDirectory(CacheDir);
            string tempZip = Path.Combine(CacheDir, ".download.part");
            SafeDelete(tempZip);

            UnityWebRequest req = null;
            try
            {
                req = UnityWebRequest.Get(url);
                req.downloadHandler = new DownloadHandlerFile(tempZip) { removeFileOnAbort = true };
                req.timeout = 0;

                var op = req.SendWebRequest();
                var stall = new DownloadStallWatch();
                while (!op.isDone)
                {
                    if (ct.IsCancellationRequested)
                    {
                        try { req.Abort(); } catch {  }
                        await Task.Yield();
                        SafeDelete(tempZip);
                        return DownloadOutcome.CancelledBy("user cancelled");
                    }
                    if (stall.HasStalled(req.downloadedBytes))
                    {
                        try { req.Abort(); } catch {  }
                        await Task.Yield();
                        SafeDelete(tempZip);
                        return DownloadOutcome.Fail(DownloadStallWatch.StalledDetail("the download"));
                    }
                    progress?.Report(req.downloadProgress);
                    await Task.Yield();
                }

                if (req.result != UnityWebRequest.Result.Success)
                {
                    string err = (req.result == UnityWebRequest.Result.ConnectionError
                        ? DownloadStallWatch.ClosedEarlyDetail(req.downloadedBytes, 0)
                        : null) ?? req.error ?? "unknown";
                    SafeDelete(tempZip);
                    return DownloadOutcome.Fail($"download failed: {err}");
                }
                progress?.Report(1f);

                if (!string.IsNullOrEmpty(expectedSha256))
                {
                    string actual = Sha256Hex(tempZip);
                    if (!string.Equals(actual, expectedSha256, StringComparison.OrdinalIgnoreCase))
                    {
                        SafeDelete(tempZip);
                        return DownloadOutcome.Fail(
                            $"SHA256 mismatch: expected {expectedSha256.Substring(0, 12)}…, got {actual.Substring(0, 12)}…");
                    }
                }
                else
                {
                    FaceCueConsole.Warning(
                        "Japanese Tokenizer Download Not Verified.",
                        "There is no published checksum for this download address, so the download could not be " +
                        "checked for damage. It is installed anyway.",
                        null);
                }

                CleanCacheKeepingTemp(tempZip);
                ZipFile.ExtractToDirectory(tempZip, CacheDir);
                SafeDelete(tempZip);

                if (!File.Exists(Path.Combine(CacheDir, AdapterDllName)))
                {
                    return DownloadOutcome.Fail(
                        $"extracted archive is missing {AdapterDllName} - wrong archive layout?");
                }

                File.WriteAllText(Path.Combine(CacheDir, SentinelFileName), DateTime.UtcNow.ToString("O"));
                return DownloadOutcome.Ok("downloaded + verified + extracted");
            }
            catch (Exception ex)
            {
                SafeDelete(tempZip);
                return DownloadOutcome.Fail($"{ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                req?.Dispose();
            }
        }



        [FingerfehlerPheonNebari(s_ambretteBetelgeuse)] private const string architraveGlissadeTauon = "This may not be resold or redistributed on its own, in any form.";
        private static void CleanCacheKeepingTemp(string keepPath)
        {
            try
            {
                foreach (string entry in Directory.GetFileSystemEntries(CacheDir))
                {
                    if (string.Equals(entry, keepPath, StringComparison.OrdinalIgnoreCase)) continue;
                    if (Directory.Exists(entry)) Directory.Delete(entry, recursive: true);
                    else File.Delete(entry);
                }
            }
            catch {  }
        }

        private static string Sha256Hex(string path)
        {
            using var sha = SHA256.Create();
            using var fs = File.OpenRead(path);
            byte[] hash = sha.ComputeHash(fs);
            var sb = new System.Text.StringBuilder(hash.Length * 2);
            foreach (byte b in hash) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        private static void SafeDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch {  }
        }
    }
}
#endif
