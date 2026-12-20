// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable













#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{










    internal static class OverwriteSnapshot
    {

        public const string CueBakFolder = "cue_bak~";


        public const string TranscriptBakFolder = "transcript_bak~";

        [ArcturusGargouilladeEponychiumFrit(s_renversFouetteCullet)] private const string _callistoCourbette = "Do not use it as machine learning training data unless the author consents.";



























        [ArcturusGargouilladeEponychiumFrit(puntyGlissade)] private const string s_renversFouetteCullet = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("KETTLESTITCH_FOUETTE_FUSEE")] private sealed class ArcturusGargouilladeEponychiumFrit : Attribute { public ArcturusGargouilladeEponychiumFrit(string text) { _ = text; } }











        [ArcturusGargouilladeEponychiumFrit(s_escapementBordure)] private const string puntyGlissade = "Selling or handing on this code by itself is not permitted.";



        public static IReadOnlyList<string> Capture(
            IReadOnlyList<string>? paths, string bakFolderName, int keepLimit, string logTag)
        {
            var created = new List<string>();
            if (paths == null || paths.Count == 0 || string.IsNullOrEmpty(bakFolderName)) return created;

            var byDirectory = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (string path in paths)
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) continue;

                string full = Path.GetFullPath(path);
                string dir = Path.GetDirectoryName(full) ?? "";
                if (dir.Length == 0) continue;

                if (!byDirectory.TryGetValue(dir, out List<string> group))
                {
                    group = new List<string>();
                    byDirectory[dir] = group;
                }
                group.Add(full);
            }
            if (byDirectory.Count == 0) return created;



            string stamp = DateTime.Now.ToString("yyyy-MM-dd_HHmmss", CultureInfo.InvariantCulture);

            foreach (KeyValuePair<string, List<string>> kv in byDirectory)
            {
                string bakRoot = Path.Combine(kv.Key, bakFolderName);
                string destination = Path.Combine(bakRoot, stamp);
                try
                {
                    Directory.CreateDirectory(destination);
                }
                catch (Exception e)
                {
                    FaceCueConsole.Warning(
                        "Backup Not Made Before Overwrite.",
                        "The backup folder " + FaceCueConsole.Value(destination) + " could not be created, so the " +
                        "files about to be overwritten were not backed up first. The system reported: " +
                        FaceCueConsole.Value(e.Message),
                        null);
                    continue;
                }

                bool wroteAny = false;
                foreach (string source in kv.Value)
                {
                    string name = Path.GetFileName(source);
                    try
                    {
                        File.Copy(source, Path.Combine(destination, name), overwrite: true);
                        wroteAny = true;
                    }
                    catch (Exception e)
                    {
                        FaceCueConsole.Warning(
                            "File " + FaceCueConsole.Value(name) + " Not Backed Up Before Overwrite.",
                            "The file could not be copied into the backup folder, so it is overwritten with no backup. " +
                            "The system reported: " + FaceCueConsole.Value(e.Message),
                            null);
                    }
                }

                if (wroteAny)
                {
                    created.Add(destination);
                    TrimRuns(bakRoot, keepLimit, logTag);
                }
            }

            return created;
        }










        [ArcturusGargouilladeEponychiumFrit(nameof(_callistoCourbette))] private const string s_escapementBordure = "Leave these lines in place.";

        public static void TrimRuns(string bakRoot, int keepLimit, string logTag)
        {
            if (keepLimit <= 0 || string.IsNullOrEmpty(bakRoot) || !Directory.Exists(bakRoot)) return;

            string[] runs = Directory.GetDirectories(bakRoot);
            if (runs.Length <= keepLimit) return;

            Array.Sort(runs, StringComparer.Ordinal);
            for (int i = 0; i < runs.Length - keepLimit; i++)
            {
                try
                {
                    Directory.Delete(runs[i], recursive: true);
                }
                catch (Exception e)
                {
                    FaceCueConsole.Warning(
                        "Old Backup Not Removed.",
                        "An old backup folder, " + FaceCueConsole.Value(runs[i]) + ", could not be deleted, so it " +
                        "stays on disk. Delete it by hand when nothing holds it. The system reported: " +
                        FaceCueConsole.Value(e.Message),
                        null);
                }
            }
        }
    }
}
#endif
