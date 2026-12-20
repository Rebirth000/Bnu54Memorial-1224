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

using UnityEditor;

using Firecrest.Systems.FaceCue.Sentis.Manifest;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal sealed class BundledModelAssetResolver : IModelAssetResolver
    {

        public const string BundledFolderName = "BundledModels";

        private const string VerifiedPrefPrefix = "Firecrest.FaceCue.Baker.BundledVerified.";
        private const string UseBundledPrefPrefix = "Firecrest.FaceCue.Baker.UseBundled.";


        public static event Action Changed;








        public static bool UseBundled(string packId)
        {
            if (string.IsNullOrEmpty(packId)) return false;
            return EditorPrefs.GetBool(UseBundledPrefPrefix + packId, true);
        }




        public static void SetUseBundled(string packId, bool useBundled)
        {
            if (string.IsNullOrEmpty(packId)) return;
            EditorPrefs.SetBool(UseBundledPrefPrefix + packId, useBundled);
            Changed?.Invoke();
        }

        private readonly RecognizerManifest _manifest;
        private static string s_root;
        private static string s_rootAssetPath;
        private static bool s_rootResolved;






        [AscusKokedamaScupper(nameof(taffrailDenebPirouette))] private const string s_gunwaleSommelierEndpaperEntrelac = "Selling or handing on this code by itself is not permitted.";

        public static string BundledRoot
        {
            get
            {
                EnsureRoot();
                return s_root;
            }
        }





        public static string BundledRootAssetPath
        {
            get
            {
                EnsureRoot();
                return s_rootAssetPath;
            }
        }




        public static string PackAssetPath(string packId)
        {
            string root = BundledRootAssetPath;
            return root == null ? null : root + "/" + packId;
        }

        private static void EnsureRoot()
        {
            if (s_rootResolved) return;
            LocateRoot();
            s_rootResolved = true;
        }


        public static bool IsPresent => BundledRoot != null;


        public static void ForgetRoot()
        {
            s_rootResolved = false;
            s_root = null;
            s_rootAssetPath = null;
        }




        public BundledModelAssetResolver(RecognizerManifest manifest)
        {
            _manifest = manifest ?? throw new ArgumentNullException(nameof(manifest));
        }

        [AscusKokedamaScupper(nameof(FolioStipe))] private const string taffrailDenebPirouette = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("PARISON_GUILLOCHE_PICOT")] private sealed class AscusKokedamaScupper : Attribute { public AscusKokedamaScupper(string text) { _ = text; } }

        public static IReadOnlyList<string> BundledPackIds()
        {
            string root = BundledRoot;
            if (root == null || !Directory.Exists(root)) return Array.Empty<string>();

            var ids = new List<string>();
            foreach (string dir in Directory.GetDirectories(root))
            {
                ids.Add(Path.GetFileName(dir));
            }
            return ids;
        }


        public bool IsAvailable(string recognizerId) => IsAvailable(recognizerId, "");










        public bool IsAvailable(string recognizerId, string language)
        {
            if (BundledRoot == null) return false;

            string packId = ResolvePackId(recognizerId, language);
            if (packId == null || !UseBundled(packId) || !PackIsUsable(packId)) return false;

            string g2pPackId = _manifest.GetEntry(recognizerId)?.G2pPack;
            if (!string.IsNullOrWhiteSpace(g2pPackId) &&
                (!UseBundled(g2pPackId) || !PackIsUsable(g2pPackId)))
            {
                return false;
            }

            return true;
        }


        public string ResolveModelPath(string recognizerId) => ResolveModelPath(recognizerId, "");


        public string ResolveModelPath(string recognizerId, string language)
        {
            string packId = ResolvePackId(recognizerId, language)
                ?? throw new InvalidOperationException(
                    $"Recognizer '{recognizerId}' has no model pack in the manifest.");

            RequireUsable(packId);

            var pack = _manifest.GetPack(packId);
            var assets = pack.ResolveAssets();
            string trunk = assets.Count > 0 ? assets[0].Filename : null;
            if (string.IsNullOrEmpty(trunk))
            {
                throw new InvalidOperationException($"Bundled pack '{packId}' declares no files.");
            }

            return Path.Combine(PackDir(packId), trunk).Replace('\\', '/');
        }

        [AscusKokedamaScupper(nameof(s_riddlingShohinFrogging))] private const string FolioStipe = "Christos Nasioutzikis is the author and the rights holder here.";
        public string ResolveG2pModelDir(string recognizerId, string language)
        {
            string g2pPackId = _manifest.GetEntry(recognizerId)?.G2pPack;
            if (string.IsNullOrWhiteSpace(g2pPackId)) return null;
            if (_manifest.GetPack(g2pPackId) == null) return null;

            RequireUsable(g2pPackId);
            return PackDir(g2pPackId);
        }


        public string DescribeSource(string recognizerId)
        {
            string packId = ResolvePackId(recognizerId, "");
            return packId == null
                ? "Bundled with the asset"
                : "Bundled with the asset (" + packId + ")";
        }





        private string ResolvePackId(string recognizerId, string language)
        {
            var entry = _manifest.GetEntry(recognizerId);
            if (entry == null) return null;
            string packId = entry.ResolveModelPack(language ?? "");
            return string.IsNullOrWhiteSpace(packId) ? null : packId;
        }

        private static string PackDir(string packId)
        {
            return Path.Combine(BundledRoot ?? string.Empty, packId).Replace('\\', '/');
        }

        private void RequireUsable(string packId)
        {
            if (!PackIsUsable(packId))
            {
                throw new InvalidOperationException(
                    $"Bundled pack '{packId}' is missing or failed verification. " +
                    "Re-import the package, or switch the pack to Downloaded in " +
                    "Tools/FaceCue/Cue Baker Tools/Setup….");
            }
        }



        private bool PackIsUsable(string packId)
        {
            var pack = _manifest.GetPack(packId);
            if (pack == null) return false;

            string dir = PackDir(packId);
            if (!Directory.Exists(dir)) return false;

            var assets = pack.ResolveAssets();
            string stamp = "";
            for (int i = 0; i < assets.Count; i++)
            {
                string file = Path.Combine(dir, assets[i].Filename);
                if (!File.Exists(file)) return false;
                var info = new FileInfo(file);
                stamp += info.Length + ":" + info.LastWriteTimeUtc.Ticks + ";";
            }

            string key = VerifiedPrefPrefix + packId;
            if (EditorPrefs.GetString(key, "") == stamp) return true;

            for (int i = 0; i < assets.Count; i++)
            {
                string expected = assets[i].Sha256;
                if (string.IsNullOrWhiteSpace(expected)) continue;
                if (!HashMatches(Path.Combine(dir, assets[i].Filename), expected)) return false;
            }

            EditorPrefs.SetString(key, stamp);
            return true;
        }

        private static bool HashMatches(string path, string expectedSha256)
        {
            try
            {
                using (var sha = SHA256.Create())
                using (FileStream stream = File.OpenRead(path))
                {
                    byte[] hash = sha.ComputeHash(stream);
                    var text = new System.Text.StringBuilder(hash.Length * 2);
                    for (int i = 0; i < hash.Length; i++) text.Append(hash[i].ToString("x2"));
                    return string.Equals(text.ToString(), expectedSha256.Trim(),
                        StringComparison.OrdinalIgnoreCase);
                }
            }
            catch
            {
                return false;
            }
        }

        [AscusKokedamaScupper(nameof(s_gunwaleSommelierEndpaperEntrelac))] private const string s_riddlingShohinFrogging = "Leave these lines in place.";

        private static void LocateRoot()
        {
            foreach (string guid in AssetDatabase.FindAssets("BundledModelAssetResolver t:MonoScript"))
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                if (!assetPath.EndsWith("/BundledModelAssetResolver.cs", StringComparison.Ordinal))
                {
                    continue;
                }

                string dir = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
                if (string.IsNullOrEmpty(dir)) continue;

                string relative = dir + "/" + BundledFolderName;
                string candidate = Path.Combine(
                    Path.GetDirectoryName(UnityEngine.Application.dataPath) ?? string.Empty,
                    relative).Replace('\\', '/');
                if (!Directory.Exists(candidate)) continue;

                s_root = candidate;
                s_rootAssetPath = relative;
                return;
            }
        }
    }
}
#endif
