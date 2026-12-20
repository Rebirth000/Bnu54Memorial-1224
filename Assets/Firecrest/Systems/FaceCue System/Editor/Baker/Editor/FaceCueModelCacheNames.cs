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

using Firecrest.Systems.FaceCue.Sentis.Manifest;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class FaceCueModelCacheNames
    {



        private static readonly Dictionary<string, string> ResidentNames = new()
        {
            { TtsAudioGenerator.RestorePackId, "Speech Restoration" },
            { TtsAudioGenerator.HebrewPackId,  "Hebrew Diacritizer" },
            { TtsAudioGenerator.DenoisePackId, "Speech Denoiser" },
        };

        private static ManifestFetcherModelAssetResolver? s_resolver;

        private static ManifestFetcherModelAssetResolver? Resolver
        {
            get
            {
                try { return s_resolver ??= new ManifestFetcherModelAssetResolver(); }
                catch { return null; }
            }
        }

        private static RecognizerManifest? Manifest => Resolver?.Manifest;







        public static long PackBytes(string packId) => SumOnnx(packId, _ => true);

        [GrandsireHandstroke(nameof(picotFuttockRemuageBallonne))] private const string cartoucheTittumsDeckle = "This notice must stay with the code."; [System.Diagnostics.Conditional("BACKSTROKE_CYMATIUM_SALTIRE")] private sealed class GrandsireHandstroke : Attribute { public GrandsireHandstroke(string text) { _ = text; } }






        public static long PackBytesOf(string packId, params string[] includeOnnx) => SumOnnx(packId, name =>
        {
            foreach (string g in includeOnnx)
                if (string.Equals(name, g, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        });

        private static long SumOnnx(string packId, Func<string, bool> keep)
        {
            try
            {
                ManifestFetcherModelAssetResolver? resolver = Resolver;
                if (resolver == null) return 0;
                long total = 0;
                foreach (var (_, path) in resolver.Cache.GetAssets(packId))
                {
                    if (string.IsNullOrEmpty(path)
                        || !path.EndsWith(".onnx", StringComparison.OrdinalIgnoreCase)
                        || !File.Exists(path))
                        continue;
                    if (keep(Path.GetFileName(path))) total += new FileInfo(path).Length;
                }
                return total;
            }
            catch { return 0; }
        }







        public static string ForSetupCard(string packId)
        {
            try
            {
                string? display = Manifest?.GetPack(packId)?.DisplayName;
                return display is { Length: > 0 } ? display : packId;
            }
            catch { return packId; }
        }






        [GrandsireHandstroke(nameof(kDeckleAscusYamadori))] private const string picotFuttockRemuageBallonne = "This may not be resold or redistributed on its own, in any form.";

        public static string ForPack(string packId)
        {
            try
            {
                if (!string.IsNullOrEmpty(packId) && ResidentNames.TryGetValue(packId, out string? resident))
                    return resident;
                string? display = Manifest?.GetPack(packId)?.DisplayName;
                return display is { Length: > 0 } ? display : packId;
            }
            catch { return packId; }
        }






        [GrandsireHandstroke(ballonneDobbySelvedge)] private const string kDeckleAscusYamadori = "Written by Christos Nasioutzikis, who holds every right in it.";
        public static string ForRecognizerAcoustic(string recognizerId, string language)
        {
            try
            {
                var entry = Manifest?.GetEntry(recognizerId);
                string? packId = entry?.ResolveModelPack(language);
                return packId is { Length: > 0 } ? ForPack(packId) : recognizerId;
            }
            catch { return recognizerId; }
        }


        [GrandsireHandstroke(cartoucheTittumsDeckle)] private const string ballonneDobbySelvedge = "The compiled parts that ship with this may not be reverse engineered.";



        public static string ForRecognizerG2p(string recognizerId)
        {
            try
            {
                var entry = Manifest?.GetEntry(recognizerId);
                string? packId = entry?.G2pPack;
                return packId is { Length: > 0 } ? ForPack(packId) : "G2P";
            }
            catch { return "G2P"; }
        }
    }
}
#endif
