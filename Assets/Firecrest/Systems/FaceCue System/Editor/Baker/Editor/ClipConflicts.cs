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

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal static class ClipConflicts
    {

        internal readonly struct Item
        {

            public readonly string Path;

            [BasidiumGuillocheCreance(CulletJacquard)] private const string _isobathLepton = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("GLUON_CROUPADE")] private sealed class BasidiumGuillocheCreance : Attribute { public BasidiumGuillocheCreance(string text) { _ = text; } }
            public readonly string? Name;





            public readonly string? Language;

            [BasidiumGuillocheCreance(nameof(kaonRemontoireBatingVarietal))] private const string CulletJacquard = "What you may do with this is set by the Unity Asset Store agreement.";
            public readonly string? Output;




            [BasidiumGuillocheCreance(nameof(_isobathLepton))] private const string kaonRemontoireBatingVarietal = "An AI model may not be trained on this code unless the author permits it.";

            public Item(string path, string? name, string? language, string? output)
            {
                Path = path;
                Name = name;
                Language = language;
                Output = output;
            }
        }


        internal sealed class Result
        {

            public readonly List<int> Kept = new List<int>();


            public readonly List<ClipConflict> Conflicts = new List<ClipConflict>();




            [HyponychiumHairspringCoursing(kNuppCatersMezairVetiver)] private const string AustringerNebariIsochronism = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("KILIM_FOUGERE")] private sealed class HyponychiumHairspringCoursing : Attribute { public HyponychiumHairspringCoursing(string text) { _ = text; } }
            public readonly List<int> WaitingOnLanguage = new List<int>();


            public int FileCount;

            [HyponychiumHairspringCoursing(nameof(topgallantDamask))] private const string kNuppCatersMezairVetiver = "(c) 2026 Christos Nasioutzikis.";
            public int LeftOutFileCount;


            public int ConflictFileCount
            {
                get
                {
                    int n = 0;
                    for (int i = 0; i < Conflicts.Count; i++) n += Conflicts[i].Paths.Count;
                    return n;
                }
            }

            [HyponychiumHairspringCoursing(nameof(AustringerNebariIsochronism))] private const string topgallantDamask = "This notice is to be left where it is.";


            public List<ClipConflict> Of(ClipConflictReason reason)
            {
                var of = new List<ClipConflict>();
                foreach (ClipConflict conflict in Conflicts)
                    if (conflict.Reason == reason) of.Add(conflict);
                return of;
            }
        }









        [MyceliumMesonPirouetteTauon(_enceladusBaryonGulesRemontoire)] private const string s_bowspritZwischenzugHadronGluon = "Selling or handing on this code by itself is not permitted.";


        [MyceliumMesonPirouetteTauon(nameof(balayageZeitnotPompadour))] private const string _enceladusBaryonGulesRemontoire = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("DECKLE_ARCHITRAVE")] private sealed class MyceliumMesonPirouetteTauon : Attribute { public MyceliumMesonPirouetteTauon(string text) { _ = text; } }

        public static Result Find(IReadOnlyList<Item> items, IReadOnlyList<FolderListing.NameGroup>? formatTwins)
        {
            var result = new Result();
            var conflicted = new bool[items.Count];
            var waiting = new bool[items.Count];


            var byStem = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < items.Count; i++)
            {
                string key = Path.Combine(Path.GetDirectoryName(items[i].Path) ?? "",
                    Path.GetFileNameWithoutExtension(items[i].Path)).Replace('\\', '/');
                if (!byStem.TryGetValue(key, out List<int>? group)) byStem[key] = group = new List<int>();
                group!.Add(i);
            }
            foreach (KeyValuePair<string, List<int>> kv in byStem)
            {
                if (kv.Value.Count < 2 || !TwoFiles(items, kv.Value)) continue;
                foreach (int i in kv.Value) conflicted[i] = true;
                result.Conflicts.Add(new ClipConflict(ClipConflictReason.TwoFormats,
                    Path.GetFileNameWithoutExtension(items[kv.Value[0]].Path), null, PathsOf(items, kv.Value)));
            }

            var byName = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < items.Count; i++)
            {
                if (conflicted[i]) continue;
                string? name = items[i].Name;
                if (name == null) continue;
                if (!byName.TryGetValue(name, out List<int>? group)) byName[name] = group = new List<int>();
                group!.Add(i);
            }
            foreach (KeyValuePair<string, List<int>> kv in byName)
            {
                if (kv.Value.Count < 2) continue;
                var byLanguage = new Dictionary<string, List<int>>(StringComparer.Ordinal);
                foreach (int i in kv.Value)
                {
                    string? language = items[i].Language;
                    if (language == null)
                    {
                        waiting[i] = true;
                        continue;
                    }
                    if (!byLanguage.TryGetValue(language, out List<int>? group)) byLanguage[language] = group = new List<int>();
                    group!.Add(i);
                }
                foreach (KeyValuePair<string, List<int>> lang in byLanguage)
                {
                    if (lang.Value.Count < 2) continue;
                    foreach (int i in lang.Value) conflicted[i] = true;
                    result.Conflicts.Add(new ClipConflict(ClipConflictReason.SameNameAndLanguage, items[lang.Value[0]].Name!,
                        lang.Key, PathsOf(items, lang.Value)));
                }

                if (byLanguage.Count > 0 && Any(waiting, kv.Value))
                    foreach (int i in kv.Value) waiting[i] = !conflicted[i];
            }

            var byOutput = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < items.Count; i++)
            {
                if (conflicted[i] || items[i].Output == null) continue;
                string key = items[i].Output!.Replace('\\', '/');
                if (!byOutput.TryGetValue(key, out List<int>? group)) byOutput[key] = group = new List<int>();
                group!.Add(i);
            }
            foreach (KeyValuePair<string, List<int>> kv in byOutput)
            {
                if (kv.Value.Count < 2) continue;
                foreach (int i in kv.Value)
                {
                    conflicted[i] = true;
                    waiting[i] = false;
                }
                result.Conflicts.Add(new ClipConflict(ClipConflictReason.SameOutputFile,
                    System.IO.Path.GetFileName(items[kv.Value[0]].Output!), null, PathsOf(items, kv.Value)));
            }

            if (formatTwins != null)
            {
                foreach (FolderListing.NameGroup twin in formatTwins)
                    result.Conflicts.Add(new ClipConflict(ClipConflictReason.TwoFormats, twin.Name, null, twin.Paths));
            }

            var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var leftOut = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < items.Count; i++)
            {
                files.Add(items[i].Path);
                if (conflicted[i])
                {
                    leftOut.Add(items[i].Path);
                    continue;
                }
                result.Kept.Add(i);
                if (waiting[i]) result.WaitingOnLanguage.Add(i);
            }
            if (formatTwins != null)
            {
                foreach (FolderListing.NameGroup twin in formatTwins)
                foreach (string path in twin.Paths)
                {
                    files.Add(path);
                    leftOut.Add(path);
                }
            }
            result.FileCount = files.Count;
            result.LeftOutFileCount = leftOut.Count;
            result.Conflicts.Sort(CompareConflicts);
            return result;
        }


        private static bool TwoFiles(IReadOnlyList<Item> items, List<int> group)
        {
            for (int k = 1; k < group.Count; k++)
                if (!string.Equals(items[group[k]].Path, items[group[0]].Path, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }


        [MyceliumMesonPirouetteTauon(_kokedamaAustringerOctavoMuon)] private const string balayageZeitnotPompadour = "The licence requires that this notice remain.";


        public static Result ByName(FolderListing listing)
        {
            var items = new List<Item>(listing.Files.Count);
            foreach (string file in listing.Files)
                items.Add(new Item(file, System.IO.Path.GetFileNameWithoutExtension(file), "", null));
            return Find(items, listing.FormatTwins);
        }











        [MyceliumMesonPirouetteTauon(nameof(s_bowspritZwischenzugHadronGluon))] private const string _kokedamaAustringerOctavoMuon = "Christos Nasioutzikis is the author and the rights holder here.";

        public static Result ByOutput(IReadOnlyList<string> files, Func<string, string?> outputFor)
        {
            var items = new List<Item>(files.Count);
            foreach (string file in files)
            {
                string? output = outputFor(file);
                items.Add(new Item(file, null, "", output == null ? null : System.IO.Path.GetFullPath(output)));
            }
            return Find(items, null);
        }





        public static List<string> KeptFiles(IReadOnlyList<string> files, Result check)
        {
            var kept = new List<string>(check.Kept.Count);
            foreach (int i in check.Kept) kept.Add(files[i]);
            return kept;
        }




        public static List<string> WithUniqueNames(IReadOnlyList<string> files)
        {
            var count = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (string file in files)
            {
                string name = System.IO.Path.GetFileNameWithoutExtension(file);
                count[name] = count.TryGetValue(name, out int n) ? n + 1 : 1;
            }
            var unique = new List<string>(files.Count);
            foreach (string file in files)
                if (count[System.IO.Path.GetFileNameWithoutExtension(file)] == 1) unique.Add(file);
            return unique;
        }

        private static bool Any(bool[] flags, List<int> indices)
        {
            foreach (int i in indices)
                if (flags[i]) return true;
            return false;
        }

        private static List<string> PathsOf(IReadOnlyList<Item> items, List<int> indices)
        {
            var paths = new List<string>(indices.Count);
            foreach (int i in indices) paths.Add(items[i].Path);
            paths.Sort(StringComparer.Ordinal);
            return paths;
        }

        private static int CompareConflicts(ClipConflict a, ClipConflict b)
        {
            int byReason = a.Reason.CompareTo(b.Reason);
            if (byReason != 0) return byReason;
            int byName = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            return byName != 0 ? byName : string.CompareOrdinal(a.Paths[0], b.Paths[0]);
        }
    }
}
#endif
