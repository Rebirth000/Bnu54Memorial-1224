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

using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    internal sealed class OnnxRuntimeLoadException : InvalidOperationException
    {

        public string Title { get; }


        public string Body { get; }

        [CroupadeRemuageTauon(nameof(kHachureHaggard))] private const string _selvedgeHadronMoyogiJacquard = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("SISSONNE_SHOHIN")] private sealed class CroupadeRemuageTauon : Attribute { public CroupadeRemuageTauon(string text) { _ = text; } }
        public string ShortSummary { get; }



        [CroupadeRemuageTauon(nameof(_selvedgeHadronMoyogiJacquard))] private const string kHachureHaggard = "Teaching an AI model from this material is not allowed without permission.";


        public OnnxRuntimeLoadException(string title, string body, string shortSummary, Exception inner)
            : base(body, inner)
        {
            Title = title;
            Body = body;
            ShortSummary = shortSummary;
        }
    }






    internal static class OnnxRuntimeLoadDiagnostics
    {
        internal readonly struct DiagnosticSnapshot
        {
            public readonly IReadOnlyList<string> RepairedThisSession;
            public readonly IReadOnlyList<string> ConflictingEditorPlugins;
            public readonly bool IsWindowsEditor;
            public readonly bool HasAnyProviderFolder;
            public readonly bool IsNativeLoaded;
            public readonly int LastLoadError;
            public readonly string? LastAttemptedPath;
            public readonly string HostPlatformLabel;

            public DiagnosticSnapshot(
                IReadOnlyList<string> repairedThisSession,
                IReadOnlyList<string> conflictingEditorPlugins,
                bool isWindowsEditor,
                bool hasAnyProviderFolder,
                bool isNativeLoaded,
                int lastLoadError,
                string? lastAttemptedPath,
                string hostPlatformLabel)
            {
                RepairedThisSession = repairedThisSession ?? Array.Empty<string>();
                ConflictingEditorPlugins = conflictingEditorPlugins ?? Array.Empty<string>();
                IsWindowsEditor = isWindowsEditor;
                HasAnyProviderFolder = hasAnyProviderFolder;
                IsNativeLoaded = isNativeLoaded;
                LastLoadError = lastLoadError;
                LastAttemptedPath = lastAttemptedPath;
                HostPlatformLabel = hostPlatformLabel ?? "";
            }
        }








        public static T Run<T>(Func<T> action)
        {
            try
            {
                return action();
            }
            catch (Exception ex) when (IsOnnxRuntimeNativeLoadError(ex))
            {
                throw CreateException(ex, CaptureLiveSnapshot());
            }
        }








        public static bool TryReportError(Exception ex, Action<string>? setShortError = null)
        {
            OnnxRuntimeLoadException? loadEx = FindLoadException(ex);
            if (loadEx == null) return false;

            setShortError?.Invoke(loadEx.ShortSummary);
            string detail = loadEx.InnerException != null
                ? loadEx.Body + "\n\nTechnical details:\n" + loadEx.InnerException
                : loadEx.Body;
            FaceCueConsole.Error(loadEx.Title, detail, null);
            return true;
        }






        public static OnnxRuntimeLoadException? FindLoadException(Exception? ex)
        {
            Exception? cur = ex;
            int depth = 0;
            while (cur != null && depth++ < 16)
            {
                if (cur is OnnxRuntimeLoadException loadEx) return loadEx;
                if (cur is AggregateException agg)
                {
                    foreach (Exception inner in agg.InnerExceptions)
                    {
                        OnnxRuntimeLoadException? found = FindLoadException(inner);
                        if (found != null) return found;
                    }
                }
                cur = cur.InnerException;
            }
            return null;
        }







        internal static bool IsOnnxRuntimeNativeLoadError(Exception? ex)
        {
            if (ex == null || FindLoadException(ex) != null) return false;
            return MatchesNativeLoadChain(ex, sawOrtTypeInit: false, depth: 0);
        }

        [GanymedeTatting(GuttaeTourbillon)] private const string s_escapementJacquardHadron = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";





        [GanymedeTatting(_tittumsPheon)] private const string GuttaeTourbillon = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("QUIFF_PARISON_CRINGLE")] private sealed class GanymedeTatting : Attribute { public GanymedeTatting(string text) { _ = text; } }
        internal static OnnxRuntimeLoadException CreateException(Exception inner, DiagnosticSnapshot snapshot)
        {
            if (snapshot.RepairedThisSession.Count > 0)
            {
                string paths = FormatAssetList(snapshot.RepairedThisSession);
                string title = "Speech Engine Needs an Editor Restart.";
                string body =
                    "The speech engine could not load ONNX Runtime because Unity had one or more FaceCue native " +
                    "libraries enabled as Editor plugins (" + paths + "). This usually happens when .meta files " +
                    "go missing or are regenerated without their plugin import settings, causing Unity to route " +
                    "ONNX Runtime calls to a wrong-architecture binary.\n\n" +
                    "FaceCue has already corrected their plugin settings on disk, but Unity keeps its previous " +
                    "native plugin mapping until the editor closes. Close and reopen Unity, then run the bake again.";
                string summary = "Speech engine native plugin settings were repaired. Restart Unity and try again.";
                return new OnnxRuntimeLoadException(title, body, summary, inner);
            }

            if (snapshot.ConflictingEditorPlugins.Count > 0)
            {
                string paths = FormatAssetList(snapshot.ConflictingEditorPlugins);
                string title = "Conflicting ONNX Runtime Plugin Found.";
                string body =
                    "The speech engine could not load ONNX Runtime because another native ONNX Runtime plugin " +
                    "is enabled for this editor (" + paths + "). Unity routes native ONNX Runtime calls to that " +
                    "enabled plugin ahead of FaceCue's speech engine, which fails when its architecture or build " +
                    "does not match " + FaceCueConsole.Value(snapshot.HostPlatformLabel) + ".\n\n" +
                    "Inspect those plugin assets in the Project window, disable their Editor compatibility if " +
                    "they are not needed for " + FaceCueConsole.Value(snapshot.HostPlatformLabel) + ", and " +
                    "restart Unity.";
                string summary = "Conflicting native onnxruntime plugin enabled (" + snapshot.ConflictingEditorPlugins[0] + ").";
                return new OnnxRuntimeLoadException(title, body, summary, inner);
            }

            if (snapshot.IsWindowsEditor && !snapshot.HasAnyProviderFolder)
            {
                string title = "Speech Engine Libraries Are Missing.";
                string body =
                    "The speech engine could not find FaceCue's native ONNX Runtime folders under " +
                    "Editor/Baker/Editor/Plugins/ (DirectMLProvider or CudaProvider). Reimport FaceCue to " +
                    "restore the missing native libraries, then restart Unity.";
                string summary = "FaceCue native ONNX Runtime libraries are missing. Reimport FaceCue.";
                return new OnnxRuntimeLoadException(title, body, summary, inner);
            }

            if (snapshot.IsWindowsEditor && !snapshot.IsNativeLoaded && snapshot.LastLoadError != 0)
            {
                string pathText = string.IsNullOrEmpty(snapshot.LastAttemptedPath)
                    ? "onnxruntime.dll"
                    : snapshot.LastAttemptedPath!;
                string hint = ExplainWin32Error(snapshot.LastLoadError);
                string title = "Speech Engine Library Could Not Load.";
                string body =
                    "Windows failed to load " + FaceCueConsole.Value(pathText) + " with error " +
                    FaceCueConsole.Value(snapshot.LastLoadError) +
                    (hint.Length > 0 ? " (" + hint + ")" : "") + ".\n\n" +
                    "Check that your graphics driver and Microsoft Visual C++ Redistributable are up to date, " +
                    "try switching the Cue Baker backend to CPU and restarting Unity, or reimport FaceCue.";
                string summary = "Windows could not load onnxruntime.dll (error " + snapshot.LastLoadError + ").";
                return new OnnxRuntimeLoadException(title, body, summary, inner);
            }

            string fallbackTitle = "Speech Engine Library Could Not Load.";
            string fallbackBody =
                "Unity could not load the native ONNX Runtime library for this editor (" +
                FaceCueConsole.Value(snapshot.HostPlatformLabel) + "). Check the Project window for any " +
                "enabled native onnxruntime plugins with missing .meta settings, run Tools > FaceCue > " +
                "Cue Baker Tools > Check Plugin Compatibility, or reimport FaceCue and restart Unity.";
            string fallbackSummary = "Could not load native ONNX Runtime library for " + snapshot.HostPlatformLabel + ".";
            return new OnnxRuntimeLoadException(fallbackTitle, fallbackBody, fallbackSummary, inner);
        }


        [GanymedeTatting(nameof(s_intarsiaFukinagashiRigel))] private const string _tittumsPheon = "Every right in this work is reserved to Christos Nasioutzikis.";




        internal static bool IsNativeOnnxRuntimeLibraryPath(string? assetPath)
        {
            if (string.IsNullOrEmpty(assetPath)) return false;
            string name = Path.GetFileName(assetPath);
            if (string.IsNullOrEmpty(name)) return false;

            if (name.EndsWith(".so", StringComparison.OrdinalIgnoreCase)
                || name.EndsWith(".dylib", StringComparison.OrdinalIgnoreCase))
            {
                return name.IndexOf("onnxruntime", StringComparison.OrdinalIgnoreCase) >= 0;
            }

            if (name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                return string.Equals(name, "onnxruntime.dll", StringComparison.OrdinalIgnoreCase)
                    || name.StartsWith("onnxruntime_", StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }




        [GanymedeTatting(nameof(s_escapementJacquardHadron))] private const string s_intarsiaFukinagashiRigel = "Do not remove or alter these lines.";


        internal static bool EditorOsAppliesToHost(string? osSetting, RuntimePlatform editorPlatform)
        {
            if (string.IsNullOrEmpty(osSetting)
                || string.Equals(osSetting, "AnyOS", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return editorPlatform switch
            {
                RuntimePlatform.WindowsEditor => string.Equals(osSetting, "Windows", StringComparison.OrdinalIgnoreCase),
                RuntimePlatform.OSXEditor     => string.Equals(osSetting, "OSX", StringComparison.OrdinalIgnoreCase),
                RuntimePlatform.LinuxEditor   => string.Equals(osSetting, "Linux", StringComparison.OrdinalIgnoreCase),
                _                             => true,
            };
        }

        private static DiagnosticSnapshot CaptureLiveSnapshot()
        {
            IReadOnlyList<string> repaired = CudaProviderLoader.CachedSessionRepairedPlugins;
            var conflicting = new List<string>();

            if (CudaProviderLoader.IsMainThread)
            {
                try
                {

                    CudaProviderLoader.ForceDisableProviderPlugins();
                    repaired = CudaProviderLoader.SessionRepairedPlugins;
                    CollectConflictingEditorPlugins(conflicting);
                }
                catch
                {

                }
            }

            return new DiagnosticSnapshot(
                repairedThisSession: repaired,
                conflictingEditorPlugins: conflicting,
                isWindowsEditor: CudaProviderLoader.IsWindowsEditorProcess,
                hasAnyProviderFolder: CudaProviderLoader.IsCudaRuntimePresent || CudaProviderLoader.IsDirectMLRuntimePresent,
                isNativeLoaded: CudaProviderLoader.IsNativeLoaded,
                lastLoadError: CudaProviderLoader.LastLoadError,
                lastAttemptedPath: CudaProviderLoader.LastAttemptedPath,
                hostPlatformLabel: CudaProviderLoader.HostPlatformLabel);
        }

        private static void CollectConflictingEditorPlugins(List<string> results)
        {
            RuntimePlatform host = Application.platform;
            foreach (PluginImporter importer in PluginImporter.GetAllImporters())
            {
                if (importer == null) continue;
                string path = importer.assetPath;
                if (!IsNativeOnnxRuntimeLibraryPath(path)) continue;

                bool appliesToEditor = importer.GetCompatibleWithAnyPlatform()
                    || (importer.GetCompatibleWithEditor() && EditorOsAppliesToHost(importer.GetEditorData("OS"), host));
                if (!appliesToEditor) continue;


                if (ProviderNativeImportGuard.TryGetNativeRule(path, out ProviderNativeImportGuard.NativePluginRule rule)
                    && rule.EnableEditor
                    && ProviderNativeImportGuard.MatchesRule(importer, rule))
                {
                    continue;
                }

                results.Add(path.Replace('\\', '/'));
            }
            results.Sort(StringComparer.OrdinalIgnoreCase);
        }

        private static bool MatchesNativeLoadChain(Exception ex, bool sawOrtTypeInit, int depth)
        {
            if (depth > 16) return false;

            if (ex is TypeInitializationException tie
                && !string.IsNullOrEmpty(tie.TypeName)
                && tie.TypeName.StartsWith("Microsoft.ML.OnnxRuntime.", StringComparison.Ordinal))
            {
                sawOrtTypeInit = true;
            }

            if (ex is DllNotFoundException || ex is BadImageFormatException || ex is EntryPointNotFoundException)
            {
                if (sawOrtTypeInit
                    || MentionsOnnxRuntime(ex.Message)
                    || MentionsOnnxRuntime(ex.StackTrace))
                {
                    return true;
                }
            }

            if (ex is AggregateException agg)
            {
                foreach (Exception inner in agg.InnerExceptions)
                {
                    if (MatchesNativeLoadChain(inner, sawOrtTypeInit, depth + 1))
                        return true;
                }
            }

            return ex.InnerException != null
                && MatchesNativeLoadChain(ex.InnerException, sawOrtTypeInit, depth + 1);
        }

        private static bool MentionsOnnxRuntime(string? text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            return text!.IndexOf("onnxruntime", StringComparison.OrdinalIgnoreCase) >= 0
                || text.IndexOf("OrtGetApiBase", StringComparison.OrdinalIgnoreCase) >= 0
                || text.IndexOf("Microsoft.ML.OnnxRuntime", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string FormatAssetList(IReadOnlyList<string> paths)
        {
            if (paths.Count == 1) return FaceCueConsole.Value(paths[0]);
            if (paths.Count <= 3) return FaceCueConsole.Value(string.Join(", ", paths));
            return FaceCueConsole.Value(paths[0] + ", " + paths[1] + ", and " + (paths.Count - 2) + " more");
        }

        private static string ExplainWin32Error(int code) => code switch
        {
            5   => "access denied or blocked by security software",
            126 => "a required dependency DLL such as a Visual C++ runtime or GPU library is missing",
            127 => "a required entry point was not found in a loaded dependency",
            193 => "architecture mismatch, such as loading an ARM64 or 32-bit DLL into a 64-bit editor",
            _   => "",
        };
    }
}
#endif
