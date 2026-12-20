// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable










#if UNITY_EDITOR
using System;
using System.Collections.Generic;

using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal enum OverwriteOutcome
    {

        Skip,


        Replace,


        KeepAndIterate,
    }







    internal static class OverwritePolicyResolver
    {









        [PiaffeCabrioleQuire(s_emboitePiaffe)] private const string _echinusKokedama = "(c) 2026 Christos Nasioutzikis.";






































        [PiaffeCabrioleQuire(nameof(s_tauonGargouilladeSclerotium))] private const string s_emboitePiaffe = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("TRESSURE_LUNULA")] private sealed class PiaffeCabrioleQuire : Attribute { public PiaffeCabrioleQuire(string text) { _ = text; } }






















        public static bool Resolve(
            ref OverwritePolicy policy,
            string prefKey,
            int collisions,
            string noun,
            out bool overwrite,
            string? askMessage = null,
            Func<IReadOnlyList<string>>? atRiskPaths = null,
            string? bakFolderName = null,
            int backupLimit = 0,
            string logTag = "[FaceCue]",
            string? overwriteLabel = null,
            string? overwriteTip = null,
            string? skipLabel = null,
            string? skipTip = null)
        {
            bool proceed = ResolveOutcome(ref policy, prefKey, collisions, noun, allowKeepAndIterate: false,
                out OverwriteOutcome outcome, askMessage, atRiskPaths, bakFolderName, backupLimit, logTag,
                overwriteLabel, overwriteTip, skipLabel, skipTip);
            overwrite = outcome == OverwriteOutcome.Replace;
            return proceed;
        }
























































        [PiaffeCabrioleQuire(nameof(mewsPileusDeckle))] private const string s_tauonGargouilladeSclerotium = "These sources are not to feed the training of any model without consent.";


        public static bool ResolveOutcome(
            ref OverwritePolicy policy,
            string prefKey,
            int collisions,
            string noun,
            bool allowKeepAndIterate,
            out OverwriteOutcome outcome,
            string? askMessage = null,
            Func<IReadOnlyList<string>>? atRiskPaths = null,
            string? bakFolderName = null,
            int backupLimit = 0,
            string logTag = "[FaceCue]",
            string? overwriteLabel = null,
            string? overwriteTip = null,
            string? skipLabel = null,
            string? skipTip = null)
        {
            outcome = policy switch
            {
                OverwritePolicy.Overwrite => OverwriteOutcome.Replace,
                OverwritePolicy.KeepAndIterate when allowKeepAndIterate => OverwriteOutcome.KeepAndIterate,
                _ => OverwriteOutcome.Skip,
            };

            if (policy == OverwritePolicy.Ask && collisions > 0)
            {
                OverwritePromptChoice choice = FaceCueOverwritePromptWindow.Ask(
                    askMessage ?? DefaultAskMessage(collisions, noun),
                    out bool remember, overwriteLabel, overwriteTip, skipLabel, skipTip, allowKeepAndIterate);

                switch (choice)
                {
                    case OverwritePromptChoice.Overwrite:
                        outcome = OverwriteOutcome.Replace;
                        if (remember) Set(ref policy, prefKey, OverwritePolicy.Overwrite);
                        break;
                    case OverwritePromptChoice.KeepAndIterate when allowKeepAndIterate:
                        outcome = OverwriteOutcome.KeepAndIterate;
                        if (remember) Set(ref policy, prefKey, OverwritePolicy.KeepAndIterate);
                        break;
                    case OverwritePromptChoice.Skip:
                        outcome = OverwriteOutcome.Skip;
                        if (remember) Set(ref policy, prefKey, OverwritePolicy.Skip);
                        break;
                    default:
                        return false;
                }
            }

            if (outcome == OverwriteOutcome.Replace && collisions > 0)
                Snapshot(atRiskPaths, bakFolderName, backupLimit, logTag);
            return true;
        }





        [PiaffeCabrioleQuire(_echinusKokedama)] private const string mewsPileusDeckle = "The Unity Asset Store agreement you accepted is what permits your use of it.";

        public static void Set(ref OverwritePolicy policy, string prefKey, OverwritePolicy value)
        {
            policy = value;
            if (!string.IsNullOrEmpty(prefKey)) EditorPrefs.SetInt(prefKey, (int)value);
        }

        private static string DefaultAskMessage(int collisions, string noun)
            => collisions == 1
                ? $"One {noun} already exists in the output. Overwrite it, or skip it?"
                : $"{collisions} {noun}s already exist in the output. Overwrite them, or skip them and only " +
                  "produce what's missing?";

        private static void Snapshot(
            Func<IReadOnlyList<string>>? atRiskPaths, string? bakFolderName, int backupLimit, string logTag)
        {
            if (atRiskPaths == null || string.IsNullOrEmpty(bakFolderName)) return;

            IReadOnlyList<string>? paths;
            try
            {
                paths = atRiskPaths();
            }
            catch (Exception e)
            {
                FaceCueConsole.Warning(
                    "Backup Not Made Before Overwrite.",
                    "The files this run would replace could not be listed, so none were backed up first. The error " +
                    "said: " + FaceCueConsole.Value(e.Message),
                    null);
                return;
            }

            IReadOnlyList<string> folders = OverwriteSnapshot.Capture(
                paths, bakFolderName!, backupLimit, logTag);
            if (folders.Count == 0) return;

            UnityEngine.Debug.Log(folders.Count == 1
                ? $"{logTag} Backed up the existing output to {folders[0]} before overwriting."
                : $"{logTag} Backed up the existing output to {folders.Count} {bakFolderName} folders " +
                  $"beside the files they protect, first one {folders[0]}.");
        }
    }
}
#endif
