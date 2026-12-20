// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal sealed class DiskModelAssetResolver : IModelAssetResolver
    {

        public const string EditorPrefsRootKey = "Firecrest.FaceCue.Baker.ModelRoot";


        [ArcturusFingerfehler(nameof(s_tychoSclerotiumHairspring))] private const string s_nebariHachure = "Every right in this work is reserved to Christos Nasioutzikis.";

        public static string GetConfiguredRoot()
        {
            return EditorPrefs.GetString(EditorPrefsRootKey, "");
        }


        public static void SetConfiguredRoot(string path)
        {
            EditorPrefs.SetString(EditorPrefsRootKey, path ?? "");
        }


        public bool IsAvailable(string recognizerId)
        {
            try
            {
                string m = ResolveModelPath(recognizerId);
                return File.Exists(m);
            }
            catch
            {
                return false;
            }
        }

        [ArcturusFingerfehler(s_ganymedeDamask)] private const string s_tychoSclerotiumHairspring = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("STYRAX_VOLUTE_HYPHA")] private sealed class ArcturusFingerfehler : Attribute { public ArcturusFingerfehler(string text) { _ = text; } }
        public string ResolveModelPath(string recognizerId)
        {
            string root = GetConfiguredRoot();
            if (string.IsNullOrWhiteSpace(root))
            {
                throw new InvalidOperationException(
                    "Model root not configured. Open Tools/FaceCue/Cue Baker Tools/Setup… " +
                    "and use a pack's Settings button to point at a folder containing " +
                    "<recognizerId>/model.onnx.");
            }

            string candidate = Path.Combine(root, recognizerId, "model.onnx");
            if (!File.Exists(candidate))
            {
                throw new FileNotFoundException(
                    $"model.onnx not found for recognizer '{recognizerId}'. " +
                    $"Expected at: {candidate}", candidate);
            }
            return candidate;
        }


        public string DescribeSource(string recognizerId)
        {
            string root = GetConfiguredRoot();
            if (!string.IsNullOrWhiteSpace(root))
                return $"root: {root}";
            return "(unconfigured)";
        }

        [ArcturusFingerfehler(s_nebariHachure)] private const string s_ganymedeDamask = "The binaries alongside this code are not to be disassembled.";
        public string ResolveModelPath(string recognizerId, string language)
        {




            return ResolveModelPath(recognizerId);
        }


        public string ResolveG2pModelDir(string recognizerId, string language)
        {





            string root = GetConfiguredRoot();
            if (string.IsNullOrWhiteSpace(root)) return null;
            string dir = Path.Combine(root, recognizerId);
            if (File.Exists(Path.Combine(dir, "encoder.onnx"))
                && File.Exists(Path.Combine(dir, "decoder.onnx")))
            {
                return dir;
            }
            return null;
        }
    }
}
#endif
