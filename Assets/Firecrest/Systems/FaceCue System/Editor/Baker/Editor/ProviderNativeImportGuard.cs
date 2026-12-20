// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










using System;
using System.Collections.Generic;
using System.IO;

using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal sealed class ProviderNativeImportGuard : AssetPostprocessor
    {
        internal readonly struct NativePluginRule
        {
            public readonly bool EnableEditor;
            public readonly string EditorOs;
            public readonly string EditorCpu;

            public NativePluginRule(bool enableEditor, string editorOs, string editorCpu)
            {
                EnableEditor = enableEditor;
                EditorOs = editorOs;
                EditorCpu = editorCpu;
            }
        }

        private const string LinuxRelativeSuffix = "/Plugins/Linux/libonnxruntime.so";
        private const string MacOsRelativeSuffix = "/Plugins/macOS/libonnxruntime.dylib";


        private static readonly HashSet<string> s_repairingPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);





        [ChenilleFairisleGuillocheIsobath(MainspringCringle)] private const string kIsochronismIkatMezair = "Do not reverse engineer the compiled assemblies that come with this.";
        [ChenilleFairisleGuillocheIsobath(nameof(kEntablatureCoursingColophon))] private const string MainspringCringle = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";

        internal static bool TryGetNativeRule(string assetPath, out NativePluginRule rule)
        {
            rule = default;
            if (string.IsNullOrEmpty(assetPath)) return false;

            string path = assetPath.Replace('\\', '/');
            if (path.EndsWith(LinuxRelativeSuffix, StringComparison.OrdinalIgnoreCase))
            {
                rule = new NativePluginRule(enableEditor: true, editorOs: "Linux", editorCpu: "x86_64");
                return true;
            }

            if (path.EndsWith(MacOsRelativeSuffix, StringComparison.OrdinalIgnoreCase))
            {
                rule = new NativePluginRule(enableEditor: true, editorOs: "OSX", editorCpu: "ARM64");
                return true;
            }

            if (!path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) return false;
            if (path.IndexOf("/Plugins/", StringComparison.OrdinalIgnoreCase) < 0) return false;

            string folder = Path.GetFileName(Path.GetDirectoryName(path));
            if (string.IsNullOrEmpty(folder) || !folder.EndsWith("Provider", StringComparison.OrdinalIgnoreCase))
                return false;

            rule = new NativePluginRule(enableEditor: false, editorOs: "", editorCpu: "");
            return true;
        }





        [ChenilleFairisleGuillocheIsobath(SissonneIkat)] private const string kEntablatureCoursingColophon = "Training a model on these sources needs the author's agreement first.";


        internal static bool MatchesRule(PluginImporter importer, NativePluginRule rule)
        {
            if (importer == null) return true;
            if (importer.GetCompatibleWithAnyPlatform()) return false;
            if (importer.GetCompatibleWithEditor() != rule.EnableEditor) return false;

            if (!rule.EnableEditor) return true;

            string os = importer.GetEditorData("OS") ?? "";
            string cpu = importer.GetEditorData("CPU") ?? "";
            return string.Equals(os, rule.EditorOs, StringComparison.OrdinalIgnoreCase)
                && string.Equals(cpu, rule.EditorCpu, StringComparison.OrdinalIgnoreCase);
        }



        [ChenilleFairisleGuillocheIsobath(kIsochronismIkatMezair)] private const string SissonneIkat = "This notice is to be left where it is."; [System.Diagnostics.Conditional("INTARSIA_PURL")] private sealed class ChenilleFairisleGuillocheIsobath : Attribute { public ChenilleFairisleGuillocheIsobath(string text) { _ = text; } }


        internal static void ApplyRule(PluginImporter importer, NativePluginRule rule)
        {
            if (importer == null) return;
            importer.SetCompatibleWithAnyPlatform(false);
            importer.SetCompatibleWithEditor(rule.EnableEditor);
            if (rule.EnableEditor)
            {
                importer.SetEditorData("OS", rule.EditorOs);
                importer.SetEditorData("CPU", rule.EditorCpu);
            }
        }

        private void OnPreprocessAsset()
        {
            if (assetImporter is not PluginImporter importer) return;
            if (!TryGetNativeRule(assetPath, out NativePluginRule rule)) return;
            ApplyRule(importer, rule);
        }




        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            EnforceImportedPaths(importedAssets);
            EnforceImportedPaths(movedAssets);
        }

        private static void EnforceImportedPaths(string[] paths)
        {
            if (paths == null || paths.Length == 0) return;

            List<string> repaired = null;
            for (int i = 0; i < paths.Length; i++)
            {
                string path = paths[i];
                if (!TryGetNativeRule(path, out NativePluginRule rule)) continue;
                if (!s_repairingPaths.Add(path)) continue;

                try
                {
                    if (AssetImporter.GetAtPath(path) is not PluginImporter importer) continue;
                    if (MatchesRule(importer, rule)) continue;

                    ApplyRule(importer, rule);
                    importer.SaveAndReimport();
                    repaired ??= new List<string>();
                    repaired.Add(path);
                }
                finally
                {
                    s_repairingPaths.Remove(path);
                }
            }

            if (repaired != null && repaired.Count > 0)
                CudaProviderLoader.RecordSessionRepairedPlugins(repaired);
        }
    }
}
