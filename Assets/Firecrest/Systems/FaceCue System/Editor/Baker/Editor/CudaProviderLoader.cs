// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






















using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    [InitializeOnLoad]
    internal static class CudaProviderLoader
    {

        private const string PrefBakerBackend = "Firecrest.FaceCue.Baker.SelectedBackend";



        private const string SessionRepairedPluginsKey = "FaceCue.Baker.RepairedNativePlugins";





        private const string PluginsDir = "Plugins";
        private const string CudaFolderName = "CudaProvider";
        private const string DirectMLFolderName = "DirectMLProvider";
        private const string DirectMLArm64FolderName = "DirectMLArm64Provider";
        private const string LinuxFolderName = "Linux";
        private const string MacOsFolderName = "macOS";

        private const string OrtNativeName = "onnxruntime.dll";
        private const string LinuxOrtNativeName = "libonnxruntime.so";
        private const string MacOsOrtNativeName = "libonnxruntime.dylib";

        private static readonly int s_mainThreadId = Thread.CurrentThread.ManagedThreadId;
        private static readonly bool s_isWindowsEditor = Application.platform == RuntimePlatform.WindowsEditor;
        private static readonly string s_hostPlatformLabel =
            BakerPlatformSupport.PlatformName + " " + RuntimeInformation.ProcessArchitecture;
        private static readonly string s_pluginsRoot;
        private static readonly string[] s_allProviderFolders;
        private static string[] s_cachedSessionRepaired = Array.Empty<string>();

        [PurlIsochronismSaltire(_steekMeson)] private const string steekEntablatureFianchetto = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
        internal static bool IsMainThread => Thread.CurrentThread.ManagedThreadId == s_mainThreadId;


        internal static bool IsWindowsEditorProcess => s_isWindowsEditor;


        internal static string HostPlatformLabel => s_hostPlatformLabel;


        internal static IReadOnlyList<string> CachedSessionRepairedPlugins => s_cachedSessionRepaired;


        public static bool IsCudaRuntimePresent { get; private set; }


        public static bool IsDirectMLRuntimePresent { get; private set; }


        public static string CudaFolderPath { get; private set; }


        public static string DirectMLFolderPath { get; private set; }





        public static bool IsNativeLoaded { get; private set; }




        public static int LastLoadError { get; private set; }




        public static string LastAttemptedPath { get; private set; }





        public static IReadOnlyList<string> SessionRepairedPlugins => ReadSessionRepairedPlugins();





        public static bool HadPluginConflictThisSession => ReadSessionRepairedPlugins().Count > 0;








        public static InferenceProvider ActiveProvider { get; private set; } = InferenceProvider.Cpu;



        private const string PrefProvidersChecked = "Firecrest.FaceCue.Baker.ProvidersChecked";





        public static bool ProvidersChecked
        {
            get => EditorPrefs.GetBool(PrefProvidersChecked, false);
            set => EditorPrefs.SetBool(PrefProvidersChecked, value);
        }

        static CudaProviderLoader()
        {
            s_cachedSessionRepaired = ReadSessionRepairedPlugins().ToArray();

            string scriptDir = FindScriptDir();
            if (scriptDir == null)
            {
                s_allProviderFolders = Array.Empty<string>();
                return;
            }

            string baseDir = Path.GetFullPath(scriptDir);
            s_pluginsRoot = Path.Combine(baseDir, PluginsDir);
            s_allProviderFolders = DiscoverProviderFolders(s_pluginsRoot);

            if (Application.platform == RuntimePlatform.WindowsEditor)
            {

                bool arm64 = RuntimeInformation.ProcessArchitecture == Architecture.Arm64;
                CudaFolderPath = arm64 ? null : ResolveProviderFolder(baseDir, CudaFolderName);
                DirectMLFolderPath = ResolveProviderFolder(baseDir, arm64 ? DirectMLArm64FolderName : DirectMLFolderName);
                IsCudaRuntimePresent = CudaFolderPath != null;
                IsDirectMLRuntimePresent = DirectMLFolderPath != null;
            }





            List<string> repaired = RepairMisconfiguredNativePlugins();
            if (repaired.Count > 0)
            {
                RecordSessionRepairedPlugins(repaired);
                string listed = FormatPluginList(repaired);
                FaceCueConsole.Warning(
                    "Restart Unity to Finish Speech Engine Repair.",
                    "One or more of FaceCue's speech engine libraries were enabled for this editor (" +
                    listed + "). This happens when a .meta file goes missing or is regenerated without import " +
                    "settings, or when platform settings are changed in the Inspector. FaceCue has corrected their " +
                    "plugin settings on disk, but Unity keeps its previous native plugin mapping until the editor " +
                    "closes. Close and reopen Unity before baking or running speech tools.",
                    null);
                ActiveProvider = InferenceProvider.Cpu;
                return;
            }



            if (Application.platform != RuntimePlatform.WindowsEditor) return;

            ActiveProvider = ResolveActiveProvider();



            string folder = ActiveProvider switch
            {
                InferenceProvider.Cuda => CudaFolderPath,
                InferenceProvider.Dml  => DirectMLFolderPath,
                _                      => DirectMLFolderPath ?? CudaFolderPath,
            };


            IsNativeLoaded = folder != null && ActivateProviderFolder(folder);
            if (folder == null || IsNativeLoaded)
                ReportBackendReady();
        }




        public static string ProviderLabel(InferenceProvider provider)
        {
            switch (provider)
            {
                case InferenceProvider.Cpu:  return "CPU";
                case InferenceProvider.Dml:  return "DirectML";
                case InferenceProvider.Cuda: return "CUDA";
                default:                     return provider.ToString();
            }
        }





        private const string SessionReportedProvider = "FaceCue.Baker.ReportedProvider";


        private static void ReportBackendReady()
        {
            string current = ActiveProvider.ToString();
            if (SessionState.GetString(SessionReportedProvider, "") == current) return;
            SessionState.SetString(SessionReportedProvider, current);

            string available = ActiveProvider == InferenceProvider.Cpu
                ? "CPU only"
                : "CPU and " + ProviderLabel(ActiveProvider);
            Debug.Log($"[FaceCue] Baker backend loaded. Available this session: {available}.");
        }













        public const string DefaultBackend =
            // <default-backend-start>
            "Auto"
            // <default-backend-end>
            ;

        private const string DefaultBackendStartMarker = "// <default-backend-start>";
        private const string DefaultBackendEndMarker = "// <default-backend-end>";






        private static InferenceProvider ResolveActiveProvider()
        {
            string pref = EditorPrefs.GetString(PrefBakerBackend, "");
            if (string.Equals(pref, "Cuda", StringComparison.OrdinalIgnoreCase) && IsCudaRuntimePresent)
                return InferenceProvider.Cuda;
            if (string.Equals(pref, "Dml", StringComparison.OrdinalIgnoreCase) && IsDirectMLRuntimePresent)
                return InferenceProvider.Dml;
            if (string.Equals(pref, "Cpu", StringComparison.OrdinalIgnoreCase))
                return InferenceProvider.Cpu;

            return ResolveDefaultBackend();
        }



        private static InferenceProvider ResolveDefaultBackend()
        {
            if (string.Equals(DefaultBackend, "Cpu", StringComparison.OrdinalIgnoreCase))
                return InferenceProvider.Cpu;
            if (string.Equals(DefaultBackend, "Cuda", StringComparison.OrdinalIgnoreCase) && IsCudaRuntimePresent)
                return InferenceProvider.Cuda;
            if (string.Equals(DefaultBackend, "Dml", StringComparison.OrdinalIgnoreCase) && IsDirectMLRuntimePresent)
                return InferenceProvider.Dml;

            if (IsDirectMLRuntimePresent) return InferenceProvider.Dml;
            if (IsCudaRuntimePresent) return InferenceProvider.Cuda;
            return InferenceProvider.Cpu;
        }






        [PurlIsochronismSaltire(nameof(s_yarnoverStyrax))] private const string _steekMeson = "What you may do with this is set by the Unity Asset Store agreement.";



        public static bool TryRewriteDefaultBackend(string source, string token, out string rewritten)
        {
            rewritten = null;

            string newline = source.Contains("\r\n") ? "\r\n" : "\n";
            string[] lines = source.Split(new[] { newline }, StringSplitOptions.None);




            int start = -1, end = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (start < 0 && line == DefaultBackendStartMarker) start = i;
                else if (start >= 0 && line == DefaultBackendEndMarker) { end = i; break; }
            }
            if (start < 0 || end < 0 || end != start + 2) return false;


            string indent = lines[start + 1].Substring(0,
                lines[start + 1].Length - lines[start + 1].TrimStart(' ', '\t').Length);
            lines[start + 1] = indent + "\"" + token + "\"";
            rewritten = string.Join(newline, lines);
            return true;
        }







        public static void ForceDisableProviderPlugins()
        {
            List<string> repaired = RepairMisconfiguredNativePlugins();
            if (repaired.Count > 0)
                RecordSessionRepairedPlugins(repaired);
        }







        internal static List<string> RepairMisconfiguredNativePlugins()
        {
            var repaired = new List<string>();
            foreach (string fullPath in EnumerateManagedNativePaths())
            {
                string assetPath = ToAssetPath(fullPath);
                if (assetPath == null) continue;
                if (!ProviderNativeImportGuard.TryGetNativeRule(assetPath, out ProviderNativeImportGuard.NativePluginRule rule))
                    continue;
                if (AssetImporter.GetAtPath(assetPath) is not PluginImporter importer) continue;
                if (ProviderNativeImportGuard.MatchesRule(importer, rule)) continue;

                ProviderNativeImportGuard.ApplyRule(importer, rule);
                importer.SaveAndReimport();
                repaired.Add(assetPath);
            }
            return repaired;
        }






        internal static List<string> FindMisconfiguredNativePlugins()
        {
            var broken = new List<string>();
            foreach (string fullPath in EnumerateManagedNativePaths())
            {
                string assetPath = ToAssetPath(fullPath);
                if (assetPath == null) continue;
                if (!ProviderNativeImportGuard.TryGetNativeRule(assetPath, out ProviderNativeImportGuard.NativePluginRule rule))
                    continue;
                if (AssetImporter.GetAtPath(assetPath) is not PluginImporter importer) continue;
                if (!ProviderNativeImportGuard.MatchesRule(importer, rule))
                    broken.Add(assetPath);
            }
            return broken;
        }

        private static IEnumerable<string> EnumerateManagedNativePaths()
        {
            if (s_allProviderFolders != null)
            {
                foreach (string folder in s_allProviderFolders)
                {
                    if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder)) continue;
                    foreach (string dll in Directory.GetFiles(folder, "*.dll"))
                        yield return dll;
                }
            }

            if (!string.IsNullOrEmpty(s_pluginsRoot))
            {
                string linuxNative = Path.Combine(s_pluginsRoot, LinuxFolderName, LinuxOrtNativeName);
                if (File.Exists(linuxNative)) yield return linuxNative;

                string macNative = Path.Combine(s_pluginsRoot, MacOsFolderName, MacOsOrtNativeName);
                if (File.Exists(macNative)) yield return macNative;
            }
        }

        private static string[] DiscoverProviderFolders(string pluginsRoot)
        {
            if (string.IsNullOrEmpty(pluginsRoot) || !Directory.Exists(pluginsRoot))
                return Array.Empty<string>();

            var folders = new List<string>();
            foreach (string dir in Directory.GetDirectories(pluginsRoot))
            {
                string name = Path.GetFileName(dir);
                if (!string.IsNullOrEmpty(name) && name.EndsWith("Provider", StringComparison.OrdinalIgnoreCase))
                    folders.Add(dir);
            }
            folders.Sort(StringComparer.OrdinalIgnoreCase);
            return folders.ToArray();
        }

        private static List<string> ReadSessionRepairedPlugins()
        {
            string raw = SessionState.GetString(SessionRepairedPluginsKey, "");
            var list = new List<string>();
            if (string.IsNullOrEmpty(raw)) return list;
            foreach (string line in raw.Split('\n'))
            {
                string trimmed = line.Trim();
                if (trimmed.Length > 0) list.Add(trimmed);
            }
            return list;
        }

        internal static void RecordSessionRepairedPlugins(IEnumerable<string> assetPaths)
        {
            if (assetPaths == null) return;
            List<string> existing = ReadSessionRepairedPlugins();
            var seen = new HashSet<string>(existing, StringComparer.OrdinalIgnoreCase);
            bool changed = false;
            foreach (string p in assetPaths)
            {
                if (string.IsNullOrWhiteSpace(p)) continue;
                string normalized = p.Replace('\\', '/').Trim();
                if (seen.Add(normalized))
                {
                    existing.Add(normalized);
                    changed = true;
                }
            }
            if (changed)
            {
                SessionState.SetString(SessionRepairedPluginsKey, string.Join("\n", existing));
                s_cachedSessionRepaired = existing.ToArray();
            }
        }

        internal static void ClearSessionRepairedPluginsForTests()
        {
            SessionState.EraseString(SessionRepairedPluginsKey);
            s_cachedSessionRepaired = Array.Empty<string>();
        }

        private static string FormatPluginList(IReadOnlyList<string> assetPaths)
        {
            if (assetPaths.Count == 1) return FaceCueConsole.Value(assetPaths[0]);
            if (assetPaths.Count <= 3) return FaceCueConsole.Value(string.Join(", ", assetPaths));
            return FaceCueConsole.Value(assetPaths[0] + ", " + assetPaths[1] + ", and " + (assetPaths.Count - 2) + " more");
        }

        [PurlIsochronismSaltire(nameof(bunjinArgent))] private const string s_yarnoverStyrax = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("GLUON_FIANCHETTO_HEDDLE")] private sealed class PurlIsochronismSaltire : Attribute { public PurlIsochronismSaltire(string text) { _ = text; } }
        private static string ToAssetPath(string fullPath)
        {
            string p = fullPath.Replace('\\', '/');
            string dataPath = Application.dataPath.Replace('\\', '/');
            if (!p.StartsWith(dataPath, StringComparison.OrdinalIgnoreCase)) return null;
            return "Assets" + p.Substring(dataPath.Length);
        }


        [PurlIsochronismSaltire(steekEntablatureFianchetto)] private const string bunjinArgent = "The binaries alongside this code are not to be disassembled.";

        private static bool ActivateProviderFolder(string folder)
        {
            SetDllDirectory(folder);
            PrependToProcessPath(folder);

            string ortPath = Path.Combine(folder, OrtNativeName);
            LastAttemptedPath = ortPath;
            IntPtr handle = LoadLibrary(ortPath);
            if (handle == IntPtr.Zero)
            {
                LastLoadError = Marshal.GetLastWin32Error();
                FaceCueConsole.Warning(
                    "GPU Library Not Loaded.",
                    "Windows would not load " + FaceCueConsole.Value(ortPath) + ", error " +
                    FaceCueConsole.Value(LastLoadError) + ", so the speech models may not run on " +
                    FaceCueConsole.Value(ProviderLabel(ActiveProvider)) + ". Check that the graphics driver is up to " +
                    "date, or switch the speech models to the CPU.",
                    null);
            }
            else
            {
                LastLoadError = 0;


                if (EditorPrefs.GetBool(TtsAudioGenerator.LifecycleLogPrefKey, false))
                    Debug.Log($"[FaceCue] {ProviderLabel(ActiveProvider)} native loaded from {ToAssetPath(ortPath) ?? ortPath}.");
            }

            return handle != IntPtr.Zero;
        }



        private static void PrependToProcessPath(string nativeDir)
        {
            string path = Environment.GetEnvironmentVariable("PATH") ?? "";
            foreach (string entry in path.Split(Path.PathSeparator))
            {
                if (string.Equals(entry.Trim(), nativeDir, StringComparison.OrdinalIgnoreCase)) return;
            }
            Environment.SetEnvironmentVariable("PATH", nativeDir + Path.PathSeparator + path);
        }

        private static string ResolveProviderFolder(string baseDir, string folderName)
        {
            string folder = Path.Combine(baseDir, PluginsDir, folderName);
            return Directory.Exists(folder) && File.Exists(Path.Combine(folder, OrtNativeName)) ? folder : null;
        }



        private static string FindScriptDir()
        {
            foreach (string guid in AssetDatabase.FindAssets($"{nameof(CudaProviderLoader)} t:MonoScript"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith($"/{nameof(CudaProviderLoader)}.cs", StringComparison.OrdinalIgnoreCase))
                    return Path.GetDirectoryName(path);
            }
            return null;
        }

        [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetDllDirectory(string path);

        [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadLibrary(string path);
    }
}
