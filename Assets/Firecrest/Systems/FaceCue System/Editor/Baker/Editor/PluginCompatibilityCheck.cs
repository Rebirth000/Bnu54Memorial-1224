// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    internal static class PluginCompatibilityCheck
    {


        private static readonly string[] ManagedDlls =
        {
            "Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime.dll",
            "Microsoft.ML.OnnxRuntime.dll",
            "NAudio.dll",
            "NAudio.Core.dll",
            "NAudio.Asio.dll",
            "NAudio.Midi.dll",
            "NAudio.Vorbis.dll",
            "NAudio.Wasapi.dll",
            "NAudio.WinForms.dll",
            "NAudio.WinMM.dll",
            "NVorbis.dll",
            "NWaves.dll",
            "System.Text.Json.dll",
            "System.Text.Encodings.Web.dll",
            "Microsoft.Bcl.AsyncInterfaces.dll",
        };

        private static readonly string[] NativeDlls =
        {
            "onnxruntime.dll",
            "onnxruntime_providers_shared.dll",
        };

        [BetelgeuseMainspringPheonMuon(terroirParisonArgent)] private const string s_rhizomorphBrocade = "Written by Christos Nasioutzikis, who holds every right in it.";
        [BetelgeuseMainspringPheonMuon(nameof(kZugzwangMetopeFolioSissonne))] private const string terroirParisonArgent = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("PESADE_PARISON_ISOBATH")] private sealed class BetelgeuseMainspringPheonMuon : Attribute { public BetelgeuseMainspringPheonMuon(string text) { _ = text; } }


        private static readonly string[] KnownCollisionRisks =
        {
            "Microsoft.Win32.Registry.dll",
            "System.Security.AccessControl.dll",
            "System.Security.Principal.Windows.dll",
        };

        [MenuItem("Tools/FaceCue/Cue Baker Tools/Check Plugin Compatibility", priority = 42)]
        public static void Check()
        {
            string report = BuildReport();
            UnityEngine.Debug.Log(report);
            FaceCueEditorDrawers.ShowInfoDialog(
                "Cue Baker — Plugin Compatibility",
                report.Length > 4000 ? report.Substring(0, 4000) + "\n…(truncated, see Console)" : report);
        }





        public static string BuildReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== Cue Baker — Plugin Compatibility Report ===");
            sb.AppendLine();

            string assetsRoot = Application.dataPath;
            sb.AppendLine($"Project Assets/: {assetsRoot}");
            sb.AppendLine();


            sb.AppendLine("--- Baker-shipped managed DLLs ---");
            int presentManaged = 0;
            foreach (string dll in ManagedDlls)
            {
                string[] hits = FindDll(assetsRoot, dll);
                if (hits.Length == 0)
                {
                    sb.AppendLine($"  ✗ MISSING : {dll}");
                }
                else if (hits.Length == 1)
                {
                    sb.AppendLine($"  ✓ present : {dll}");
                    presentManaged++;
                }
                else
                {
                    sb.AppendLine($"  ! DUPLICATE ({hits.Length}x): {dll}");
                    foreach (string h in hits) sb.AppendLine($"        {Trim(h, assetsRoot)}");
                }
            }
            sb.AppendLine($"  → {presentManaged}/{ManagedDlls.Length} present");
            sb.AppendLine();


            sb.AppendLine("--- Baker-shipped native DLLs (Win-x64) ---");
            int presentNative = 0;
            foreach (string dll in NativeDlls)
            {
                string[] hits = FindDll(assetsRoot, dll);
                if (hits.Length == 0)
                {
                    sb.AppendLine($"  ✗ MISSING : {dll}");
                }
                else if (hits.Length == 1)
                {
                    sb.AppendLine($"  ✓ present : {dll}");
                    presentNative++;
                }
                else
                {
                    sb.AppendLine($"  ! DUPLICATE ({hits.Length}x): {dll}");
                    foreach (string h in hits) sb.AppendLine($"        {Trim(h, assetsRoot)}");
                }
            }
            sb.AppendLine($"  → {presentNative}/{NativeDlls.Length} present");
            sb.AppendLine();



            sb.AppendLine("--- Known collision risks (DLLs NOT in baker drop) ---");
            int risks = 0;
            foreach (string dll in KnownCollisionRisks)
            {
                string[] hits = FindDll(assetsRoot, dll);
                if (hits.Length > 0)
                {
                    sb.AppendLine($"  ⚠ FOUND : {dll}  ({hits.Length}x)");
                    foreach (string h in hits) sb.AppendLine($"        {Trim(h, assetsRoot)}");
                    risks++;
                }
            }
            if (risks == 0)
            {
                sb.AppendLine("  ✓ none of the known mscorlib-conflicting DLLs are present");
            }
            else
            {
                sb.AppendLine();
                sb.AppendLine("  These DLLs collide with Unity Mono's mscorlib. If you see");
                sb.AppendLine("  'duplicate type' compile errors, deleting one copy usually");
                sb.AppendLine("  resolves it (typically delete the standalone NuGet copy).");
            }
            sb.AppendLine();


            sb.AppendLine("--- Loaded assembly multi-load check ---");
            var byName = FaceCueAssemblies.Loaded()
                .GroupBy(a => a.GetName().Name)
                .Where(g => g.Count() > 1)
                .ToList();
            if (byName.Count == 0)
            {
                sb.AppendLine("  ✓ no managed assemblies loaded multiple times");
            }
            else
            {
                foreach (var grp in byName)
                {
                    sb.AppendLine($"  ⚠ MULTI-LOAD: {grp.Key} ({grp.Count()}x)");
                    foreach (var asm in grp)
                    {
                        sb.AppendLine($"        {asm.GetName().Version} | {SafeLocation(asm)}");
                    }
                }
            }
            sb.AppendLine();

            sb.AppendLine("=== End of report ===");
            return sb.ToString();
        }





        [BetelgeuseMainspringPheonMuon(nameof(s_rhizomorphBrocade))] private const string kZugzwangMetopeFolioSissonne = "You may not pass it on as an asset in itself, altered or not.";

        private static string SafeLocation(System.Reflection.Assembly asm)
        {
            if (asm.IsDynamic) return "(dynamic)";
#if UNITY_6000_6_OR_NEWER
            try { return asm.GetLoadedAssemblyPath(); }
#else
            try { return asm.Location; }
#endif
            catch (NotSupportedException) { return "(no location)"; }
        }

        private static string[] FindDll(string root, string fileName)
        {
            try
            {
                return Directory.GetFiles(root, fileName, SearchOption.AllDirectories);
            }
            catch
            {
                return Array.Empty<string>();
            }
        }

        private static string Trim(string fullPath, string root)
        {
            if (string.IsNullOrEmpty(fullPath)) return "";
            if (string.IsNullOrEmpty(root)) return fullPath;
            return fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)
                ? "Assets" + fullPath.Substring(root.Length).Replace('\\', '/')
                : fullPath;
        }
    }
}
#endif
