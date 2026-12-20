// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




















#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Recovery
{
    /// <summary>
    /// Removes every FaceCue integration scripting define and every integration forced on,
    /// returning a project that cannot compile FaceCue to a state where it can.
    /// </summary>
    /// <remarks>
    /// Intended for the case where an integration was forced on and turned out not to be
    /// installed. Clearing the defines compiles FaceCue with all optional integrations
    /// off, which brings the Hub back so the choices can be made again.
    /// </remarks>
    public static class FaceCueIntegrationDefineReset
    {
        private const string FaceCueDefinePrefix = "FACECUE_";


        private const string ModeConfigKey = "FaceCue.Integrations.Mode";
        private const string ForcedOnSuffix = "=On";

        /// <summary>
        /// Strips all <c>FACECUE_</c> scripting defines from the active platform, and sets every
        /// integration forced on back to Auto, after confirmation.
        /// </summary>
        /// <remarks>
        /// Triggers a recompile when defines are cleared. Any integration that is genuinely
        /// present returns the next time FaceCue resolves its integrations. Integrations set to
        /// Force Off keep that choice.
        /// </remarks>
        [MenuItem("Tools/FaceCue/Integrations/Reset Defines", priority = 1010)]
        public static void ResetIntegrationDefines()
        {
            NamedBuildTarget target = NamedBuildTarget.FromBuildTargetGroup(
                BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget));

            string current = PlayerSettings.GetScriptingDefineSymbols(target);
            var kept = new List<string>();
            var removed = new List<string>();

            foreach (string define in current.Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                if (define.StartsWith(FaceCueDefinePrefix, System.StringComparison.Ordinal))
                    removed.Add(define);
                else
                    kept.Add(define);
            }

            var keptModes = new List<string>();
            var forcedOn = new List<string>();
            string modes = EditorUserSettings.GetConfigValue(ModeConfigKey) ?? string.Empty;

            foreach (string entry in modes.Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                if (entry.EndsWith(ForcedOnSuffix, System.StringComparison.Ordinal))
                    forcedOn.Add(entry.Substring(0, entry.Length - ForcedOnSuffix.Length));
                else
                    keptModes.Add(entry);
            }

            if (removed.Count == 0 && forcedOn.Count == 0)
            {
                EditorUtility.DisplayDialog(
                    "Reset FaceCue Integration Defines",
                    "There are no FaceCue integration defines set and no integration is set to "
                    + "Force On, so there is nothing to clear. If FaceCue still isn't compiling, "
                    + "the cause is something else.",
                    "OK");
                return;
            }

            bool confirmed = EditorUtility.DisplayDialog(
                "Reset FaceCue Integration Defines",
                ConfirmMessage(removed, forcedOn),
                "Clear",
                "Cancel");

            if (!confirmed) return;

            if (forcedOn.Count > 0)
                EditorUserSettings.SetConfigValue(ModeConfigKey, string.Join(";", keptModes));

            if (removed.Count == 0) return;

            PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", kept));
            Debug.Log("[FaceCue] Cleared " + removed.Count + " integration define(s): "
                      + string.Join(", ", removed) + ". Reloading scripts.");
        }

        private static string ConfirmMessage(List<string> removed, List<string> forcedOn)
        {
            string message = string.Empty;

            if (removed.Count > 0)
            {
                message += "This clears the following scripting defines:\n\n  "
                    + string.Join("\n  ", removed) + "\n\n";
            }

            if (forcedOn.Count > 0)
            {
                message += (removed.Count > 0 ? "It also sets" : "This sets")
                    + " these integrations from Force On back to Auto:\n\n  "
                    + string.Join("\n  ", forcedOn) + "\n\n";
            }


            if (removed.Count == 0) return message.TrimEnd();

            return message
                + "FaceCue will compile with all optional integrations off. Anything installed "
                + "switches back on the next time the editor starts, or straight away with "
                + "Refresh Integrations in the FaceCue Hub.";
        }
    }
}
#endif
