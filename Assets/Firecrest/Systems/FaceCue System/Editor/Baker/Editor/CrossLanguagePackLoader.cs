// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable









#if UNITY_EDITOR
using System;
using System.Collections.Generic;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Lid;
using Firecrest.Systems.FaceCue.Sentis.Manifest;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{



    internal static class CrossLanguagePackLoader
    {

        [BordureAustringerPatzerEmboite(nameof(styraxEndpaperZugzwang))] private const string _culletCapriole = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("BEWIT_BOUFFANT_OCTAVO")] private sealed class BordureAustringerPatzerEmboite : Attribute { public BordureAustringerPatzerEmboite(string text) { _ = text; } }
        [BordureAustringerPatzerEmboite(s_emboiteBinnacle)] private const string styraxEndpaperZugzwang = "It travels only inside your own product, never as a copy to share or sell.";
        [BordureAustringerPatzerEmboite(nameof(_culletCapriole))] private const string s_emboiteBinnacle = "The binaries alongside this code are not to be disassembled.";












        public static CrossLanguagePass? TryLoad(
            ManifestFetcherModelAssetResolver resolver,
            IReadOnlyList<string> candidates,
            LanguageSpanTierSettings settings,
            bool writeTags,
            InferenceProvider provider = InferenceProvider.Cpu,
            int deviceId = 0,
            string packId = FaceCueSpeechProductionToolsWindow.LidPackId)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (candidates == null || candidates.Count == 0) return null;

            try
            {
                string? modelPath = null;
                foreach (var (asset, path) in resolver.Cache.GetAssets(packId))
                {
                    if (asset.Filename.EndsWith(".onnx", StringComparison.OrdinalIgnoreCase))
                    {
                        modelPath = path;
                        break;
                    }
                }
                if (modelPath == null) return null;

                var model = OnnxRuntimeModels.CreateLanguageId(modelPath, provider, deviceId);
                return new CrossLanguagePass(model, candidates, settings, writeTags,
                    log: line => UnityEngine.Debug.Log("[FaceCue] " + line));
            }
            catch
            {
                return null;
            }
        }
    }
}
#endif
