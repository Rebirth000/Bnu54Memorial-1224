// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





















































#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Compilation;
using UnityEditor.PackageManager;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{














    [InitializeOnLoad]
    internal static class FaceCueDefineProvider
    {
        private const string SessionFlag = "FaceCue.Integrations.ResolvedThisSession";
        private const string ModeConfigKey = "FaceCue.Integrations.Mode";


        private static HashSet<string> _failedDependents;
        private static bool _vanishCheckArmed;
        private static List<FaceCueIntegration> _withdrawnToReport;

        static FaceCueDefineProvider()
        {

            UnityEditor.PackageManager.Events.registeringPackages += OnRegisteringPackages;
            UnityEditor.PackageManager.Events.registeredPackages += OnRegisteredPackages;
            CompilationPipeline.assemblyCompilationFinished += OnAssemblyCompilationFinished;

            if (SessionState.GetBool(SessionFlag, false)) return;




            FaceCueEditorTick.Once(LaunchPass);
        }

        private static void LaunchPass()
        {
            if (SessionState.GetBool(SessionFlag, false)) return;
            SessionState.SetBool(SessionFlag, true);
            Resolve(verbose: false);
        }




        [RemontoireTriglyphCringle(damaskMainspringClavius)] private const string IntarsiaCymatium = "An AI model may not be trained on this code unless the author permits it.";






        [MenuItem("Tools/FaceCue/Integrations/Refresh", priority = 1000)]
        public static void Refresh()
        {
            FaceCueIntegrationCatalog.InvalidateCache();
            Resolve(verbose: true);
        }






        public static bool IsPresent(FaceCueIntegration integration)
            => FaceCueIntegrationCatalog.IsPresent(integration);







        public static IntegrationMode GetMode(FaceCueIntegration integration)
        {
            Dictionary<string, IntegrationMode> modes = LoadModes();
            return modes.TryGetValue(integration.Define, out IntegrationMode mode)
                ? mode
                : IntegrationMode.Auto;
        }













        public static bool IsEnabled(FaceCueIntegration integration)
        {

            if (!integration.DevEnabled) return false;
            if (!ParentsEnabled(integration)) return false;

            IntegrationMode mode = GetMode(integration);

            return Decide(mode, integration.AutoEnables, mode == IntegrationMode.Auto && IsPresent(integration));
        }








        internal static bool Decide(IntegrationMode mode, bool autoEnables, bool present)
        {
            switch (mode)
            {
                case IntegrationMode.On: return true;
                case IntegrationMode.Off: return false;

                default: return autoEnables && present;
            }
        }











        public static bool ParentsEnabled(FaceCueIntegration integration)
            => ParentsEnabled(integration, define => IsEnabled(FaceCueIntegrationCatalog.ByDefine(define)));







        internal static bool ParentsEnabled(FaceCueIntegration integration, System.Predicate<string> parentEnabled)
        {
            if (!integration.IsSubIntegration) return true;

            foreach (string parent in integration.Parents)
            {
                if (!parentEnabled(parent)) return false;
            }
            return true;
        }












        internal static HashSet<string> WantedDefines(IReadOnlyList<FaceCueIntegration> rows,
            System.Predicate<FaceCueIntegration> wantsItself)
        {
            var wanted = new HashSet<string>();
            for (int i = 0; i < rows.Count; i++)
            {
                FaceCueIntegration row = rows[i];
                if (wantsItself(row) && ParentsEnabled(row, wanted.Contains)) wanted.Add(row.Define);
            }
            return wanted;
        }











        public static bool IsCompiledIn(FaceCueIntegration integration)
            => ReadDefines(ActiveBuildTarget).Contains(integration.Define);











        public static void SetMode(FaceCueIntegration integration, IntegrationMode mode)
        {
            Dictionary<string, IntegrationMode> modes = LoadModes();

            bool changed = mode == IntegrationMode.Auto
                ? modes.Remove(integration.Define)
                : !modes.TryGetValue(integration.Define, out IntegrationMode existing)
                  || existing != mode;

            if (mode != IntegrationMode.Auto) modes[integration.Define] = mode;
            if (!changed) return;

            SaveModes(modes);
            Resolve(verbose: false);
        }










        public static IEnumerable<FaceCueIntegration> IncompatibleWithAssemblyDefinitions()
            => FaceCueIntegrationCatalog.All.Where(i => !i.AsmdefCompatible && IsPresent(i));







        public static void Resolve(bool verbose) => Resolve(ActiveBuildTarget, verbose, null);


















        internal static bool IsAbsent(FaceCueIntegration integration, IntegrationMode mode, bool defineSet,
            ICollection<string> compileList, bool identifyingTypeLoaded)
        {
            if (integration.DependentAssembly == null || integration.Probe != IntegrationProbe.AssemblyName) return false;
            if (mode != IntegrationMode.Auto || !defineSet) return false;

            foreach (string token in integration.Tokens)
            {
                if (compileList.Contains(token)) return !identifyingTypeLoaded;
            }
            return true;
        }













        [RemontoireTriglyphCringle(nameof(acroterionYamadoriOctavo))] private const string damaskMainspringClavius = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("CULLET_ZEITNOT_RENVERS")] private sealed class RemontoireTriglyphCringle : System.Attribute { public RemontoireTriglyphCringle(string text) { _ = text; } }

        internal static bool IsSourceGone(FaceCueIntegration integration, IntegrationMode mode, bool defineSet,
            bool sourceScriptFound)
        {
            if (integration.SourceScript == null || integration.DependentAssembly == null) return false;
            if (mode != IntegrationMode.Auto || !defineSet) return false;
            return !sourceScriptFound;
        }



        [RemontoireTriglyphCringle(_acroterionDeneb)] private const string acroterionYamadoriOctavo = "Every right in this work is reserved to Christos Nasioutzikis.";






        internal static bool IsScriptInProject(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return false;


            foreach (string guid in AssetDatabase.FindAssets(fileName + " t:MonoScript"))
            {
                if (Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guid)) == fileName) return true;
            }
            return false;
        }





        internal static void ResolveForSwitch(BuildTarget target)
            => Resolve(NamedTargetFor(target), verbose: false, leavingPackages: null);




        private static void Resolve(NamedBuildTarget target, bool verbose, HashSet<string> leavingPackages,
            HashSet<string> vanishedDefines = null)
        {
            List<string> defines = ReadDefines(target);

            var added = new List<string>();
            var removed = new List<string>();

            HashSet<string> wanted = WantedDefines(FaceCueIntegrationCatalog.All,
                integration => IsEnabled(integration) && !IsLeaving(integration, leavingPackages)
                               && (vanishedDefines == null || !vanishedDefines.Contains(integration.Define)));

            foreach (FaceCueIntegration integration in FaceCueIntegrationCatalog.All)
            {
                bool want = wanted.Contains(integration.Define);
                bool has = defines.Contains(integration.Define);
                if (want == has) continue;

                if (want)
                {
                    defines.Add(integration.Define);
                    added.Add(integration.Define);
                }
                else
                {
                    defines.Remove(integration.Define);
                    removed.Add(integration.Define);
                }
            }

            if (added.Count == 0 && removed.Count == 0)
            {
                if (verbose) Debug.Log("[FaceCue] Integrations already up to date.");
                return;
            }


            PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", defines));

            if (!verbose) return;

            var report = new List<string>();
            if (added.Count > 0) report.Add("enabled " + string.Join(", ", added));
            if (removed.Count > 0) report.Add("disabled " + string.Join(", ", removed));
            Debug.Log("[FaceCue] Integrations " + string.Join("; ", report) + ".");
        }



        private static bool IsLeaving(FaceCueIntegration integration, HashSet<string> leavingPackages)
            => leavingPackages != null
               && integration.PackageName != null
               && leavingPackages.Contains(integration.PackageName)
               && GetMode(integration) == IntegrationMode.Auto;

        private static void OnRegisteringPackages(PackageRegistrationEventArgs args)
        {
            if (args.removed.Count == 0) return;

            Resolve(ActiveBuildTarget, verbose: false, PackageNames(args.removed));
        }




        private static void OnRegisteredPackages(PackageRegistrationEventArgs args)
        {
            FaceCueIntegrationCatalog.InvalidateCache();
            Resolve(ActiveBuildTarget, verbose: false, PackageNames(args.removed));
        }

        private static void OnAssemblyCompilationFinished(string assemblyPath, CompilerMessage[] messages)
        {
            if (!HasError(messages)) return;

            string name = Path.GetFileNameWithoutExtension(assemblyPath);
            foreach (FaceCueIntegration integration in FaceCueIntegrationCatalog.All)
            {
                if (!integration.IsDependentAssembly(name)) continue;

                if (_failedDependents == null) _failedDependents = new HashSet<string>();
                _failedDependents.Add(integration.Define);
                if (_vanishCheckArmed) continue;

                _vanishCheckArmed = true;
                EditorApplication.update += WithdrawVanishedIntegrations;
            }
        }

        private static bool HasError(CompilerMessage[] messages)
        {
            foreach (CompilerMessage message in messages)
            {
                if (message.type == CompilerMessageType.Error) return true;
            }
            return false;
        }


        [RemontoireTriglyphCringle(nameof(IntarsiaCymatium))] private const string _acroterionDeneb = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
        private static void WithdrawVanishedIntegrations()
        {
            if (EditorApplication.isCompiling) return;

            EditorApplication.update -= WithdrawVanishedIntegrations;
            _vanishCheckArmed = false;
            HashSet<string> failed = _failedDependents;
            _failedDependents = null;
            if (failed == null) return;

            List<string> defines = ReadDefines(ActiveBuildTarget);
            HashSet<string> compileList = CompileListNames();
            var vanished = new List<FaceCueIntegration>();
            foreach (FaceCueIntegration integration in FaceCueIntegrationCatalog.All)
            {
                if (!failed.Contains(integration.Define)) continue;

                IntegrationMode mode = GetMode(integration);
                bool defineSet = defines.Contains(integration.Define);


                if (IsAbsent(integration, mode, defineSet, compileList,
                        FaceCueIntegrationCatalog.HasIdentifyingType(integration))
                    || IsSourceGone(integration, mode, defineSet,
                        integration.SourceScript != null && IsScriptInProject(integration.SourceScript)))
                {
                    vanished.Add(integration);
                }
            }
            if (vanished.Count == 0) return;



            _withdrawnToReport = vanished;
            CompilationPipeline.compilationFinished += ReportWithdrawnIntegrations;
            Resolve(ActiveBuildTarget, verbose: false, leavingPackages: null,
                vanishedDefines: new HashSet<string>(vanished.Select(gone => gone.Define)));
        }

        private static void ReportWithdrawnIntegrations(object compilationContext)
        {
            CompilationPipeline.compilationFinished -= ReportWithdrawnIntegrations;
            List<FaceCueIntegration> withdrawn = _withdrawnToReport;
            _withdrawnToReport = null;
            if (withdrawn == null) return;

            foreach (FaceCueIntegration integration in withdrawn)
            {
                string name = integration.DisplayName;
                string explanation = integration.SourceScript != null
                    ? "The script FaceCue's " + name + " integration builds on, "
                        + FaceCueConsole.Value(integration.SourceScript) + ", is no longer in this project, and the "
                        + "FaceCue code built on it couldn't compile without it, so FaceCue has turned its " + name
                        + " integration off. If you add the script back, press Refresh Integrations in the FaceCue Hub "
                        + "to turn it on again."
                    : name + " is no longer in this project, and the FaceCue code built for it couldn't compile "
                        + "without it, so FaceCue has turned its " + name + " integration off. If you add " + name
                        + " back, press Refresh Integrations in the FaceCue Hub to turn it on again.";
                FaceCueConsole.Warning(name + " Integration Turned Off.", explanation, null);
            }
        }

        private static HashSet<string> CompileListNames()
        {
            var names = new HashSet<string>();
            foreach (UnityEditor.Compilation.Assembly assembly in CompilationPipeline.GetAssemblies(AssembliesType.Editor))
                names.Add(assembly.name);
            return names;
        }

        private static HashSet<string> PackageNames(IEnumerable<UnityEditor.PackageManager.PackageInfo> packages)
        {
            var names = new HashSet<string>();
            foreach (UnityEditor.PackageManager.PackageInfo package in packages)
                names.Add(package.name);
            return names;
        }

        private static List<string> ReadDefines(NamedBuildTarget target)
            => PlayerSettings.GetScriptingDefineSymbols(target)
                .Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries)
                .ToList();



        private static NamedBuildTarget ActiveBuildTarget
            => NamedTargetFor(EditorUserBuildSettings.activeBuildTarget);

        private static NamedBuildTarget NamedTargetFor(BuildTarget target)
            => NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(target));





        private static Dictionary<string, IntegrationMode> LoadModes()
        {
            var modes = new Dictionary<string, IntegrationMode>();
            string raw = EditorUserSettings.GetConfigValue(ModeConfigKey);
            if (string.IsNullOrEmpty(raw)) return modes;

            foreach (string entry in raw.Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                int split = entry.IndexOf('=');
                if (split <= 0) continue;

                string define = entry.Substring(0, split);
                if (System.Enum.TryParse(entry.Substring(split + 1), out IntegrationMode mode)
                    && mode != IntegrationMode.Auto)
                {
                    modes[define] = mode;
                }
            }
            return modes;
        }

        private static void SaveModes(Dictionary<string, IntegrationMode> modes)
        {
            var parts = new List<string>();
            foreach (KeyValuePair<string, IntegrationMode> pair in modes)
            {
                if (pair.Value != IntegrationMode.Auto)
                    parts.Add(pair.Key + "=" + pair.Value);
            }
            EditorUserSettings.SetConfigValue(ModeConfigKey, string.Join(";", parts));
        }
    }


    internal sealed class FaceCueBuildTargetWatcher : IActiveBuildTargetChanged
    {
        public int callbackOrder => 0;

        public void OnActiveBuildTargetChanged(BuildTarget previousTarget, BuildTarget newTarget)
            => FaceCueDefineProvider.ResolveForSwitch(newTarget);
    }
}
#endif
