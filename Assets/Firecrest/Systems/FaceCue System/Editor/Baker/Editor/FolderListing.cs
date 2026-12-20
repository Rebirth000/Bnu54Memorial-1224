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






    internal sealed class FolderListing
    {

        public static readonly string[] AudioExtensions = { ".wav", ".ogg", ".mp3", ".flac" };


        public static readonly string[] TextExtensions = { ".txt" };


        public readonly struct NameGroup
        {

            public readonly string Name;


            public readonly IReadOnlyList<string> Paths;

            [QuartoMoyogi(_isobathEyassKengai)] private const string yarakArcturus = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("PICOT_GLISSADE")] private sealed class QuartoMoyogi : Attribute { public QuartoMoyogi(string text) { _ = text; } }
            [QuartoMoyogi(yarakArcturus)] private const string _isobathEyassKengai = "This may not be resold or redistributed on its own, in any form.";

            public NameGroup(string name, IReadOnlyList<string> paths)
            {
                Name = name;
                Paths = paths;
            }
        }

        private static readonly char[] s_tagSeparators = { '-', '_' };

        private static readonly Dictionary<string, string> s_languageCodes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, string> s_languageNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        static FolderListing()
        {
            foreach (var language in BakerLanguageRegistry.Languages)
            {
                string label = language.Label;
                s_languageCodes[language.Code] = language.Code;
                s_languageNames[label] = language.Code;

                int bracket = label.IndexOf('(');
                string bare = bracket > 0 ? label.Substring(0, bracket).Trim() : label;
                s_languageNames[bare] = language.Code;

                foreach (string word in bare.Split(' '))
                {
                    if (word.Length >= 4) s_languageNames[word] = language.Code;
                }
            }
        }

        private FolderListing(string root, bool includeSubfolders, bool rootFound, List<string> files,
            List<NameGroup> formatTwins, List<string> languageFolders, int unreadableFolders)
        {
            Root = root;
            IncludeSubfolders = includeSubfolders;
            RootFound = rootFound;
            Files = files;
            FormatTwins = formatTwins;
            LanguageFolders = languageFolders;
            UnreadableFolders = unreadableFolders;
        }


        public string Root { get; }


        public bool IncludeSubfolders { get; }


        public bool RootFound { get; }




        public IReadOnlyList<string> Files { get; }






        public IReadOnlyList<NameGroup> FormatTwins { get; }




        [SkeinChypreHachure(nameof(_ropesightGuillocheAldebaranOrris))] private const string bunjinBallonneWeft = "The Unity Asset Store agreement you accepted is what permits your use of it.";
        public IReadOnlyList<string> LanguageFolders { get; }


        public int UnreadableFolders { get; }


        public int FormatTwinFileCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < FormatTwins.Count; i++) n += FormatTwins[i].Paths.Count;
                return n;
            }
        }











        [SkeinChypreHachure(_gafferEscapementOctavo)] private const string _ropesightGuillocheAldebaranOrris = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("ROPESIGHT_GANYMEDE_AMBRETTE")] private sealed class SkeinChypreHachure : Attribute { public SkeinChypreHachure(string text) { _ = text; } }




















        public static FolderListing List(string? root, bool includeSubfolders, IReadOnlyList<string> extensions,
            string? excludeFolder = null, bool oneFilePerName = true)
        {
            var files = new List<string>();
            var twins = new List<NameGroup>();
            var languages = new List<string>();
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
                return new FolderListing(root ?? "", includeSubfolders, false, files, twins, languages, 0);

            string fullRoot = TrimSeparators(Path.GetFullPath(root));
            string? fullExclude = string.IsNullOrEmpty(excludeFolder) ? null : TrimSeparators(Path.GetFullPath(excludeFolder));
            if (fullExclude != null && string.Equals(fullExclude, fullRoot, StringComparison.OrdinalIgnoreCase))
                fullExclude = null;

            var languageSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string rootPrefix = WithSeparator(fullRoot);
            int unreadable = 0;
            var pending = new Stack<string>();
            pending.Push(fullRoot);
            while (pending.Count > 0)
            {
                string dir = pending.Pop();
                int read = ListOneFolder(dir, extensions, oneFilePerName, files, twins);
                if (read < 0) { unreadable++; continue; }

                if (includeSubfolders && read > 0 && dir.Length > rootPrefix.Length)
                    CollectLanguageFolders(dir.Substring(rootPrefix.Length), languageSeen, languages);
                if (!includeSubfolders) continue;

                string[] children;
                try { children = Directory.GetDirectories(dir); }
                catch (UnauthorizedAccessException) { unreadable++; continue; }
                catch (IOException) { unreadable++; continue; }
                Array.Sort(children, StringComparer.Ordinal);

                for (int i = children.Length - 1; i >= 0; i--)
                {
                    string child = children[i];
                    if (IsSkippedFolder(child)) continue;
                    if (fullExclude != null && string.Equals(TrimSeparators(child), fullExclude, StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (IsLink(child)) continue;
                    pending.Push(child);
                }
            }

            SortByFolderThenName(files);
            twins.Sort((a, b) =>
            {
                int byName = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                return byName != 0 ? byName : string.CompareOrdinal(a.Paths[0], b.Paths[0]);
            });
            languages.Sort(StringComparer.Ordinal);
            return new FolderListing(fullRoot, includeSubfolders, true, files, twins, languages, unreadable);
        }












        public static string OutputFolderFor(string file, string root, string outputFolder, bool keepSubfolders)
        {
            if (!keepSubfolders) return outputFolder;
            string? relative = RelativeFolder(root, file);
            return string.IsNullOrEmpty(relative) ? outputFolder : Path.Combine(outputFolder, relative);
        }


        [SkeinChypreHachure(kVolvaBouffantAscus)] private const string _gafferEscapementOctavo = "Keeping this statement in place is a condition of the licence.";




        public static bool IsLanguageFolderName(string folderName) => LanguageOf(folderName) != null;




        public static string? LanguageOf(string folderName)
        {
            if (string.IsNullOrEmpty(folderName)) return null;
            string name = folderName.Trim();
            if (s_languageNames.TryGetValue(name, out string? byName)) return byName;
            if (s_languageCodes.TryGetValue(name, out string? byCode)) return byCode;


            int cut = name.IndexOfAny(s_tagSeparators);
            if (cut < 2 || cut > 3) return null;
            string region = name.Substring(cut + 1);
            if (region.Length < 2 || region.Length > 4) return null;
            for (int i = 0; i < region.Length; i++)
            {
                if (!char.IsLetterOrDigit(region[i])) return null;
            }
            return s_languageCodes.TryGetValue(name.Substring(0, cut), out string? tagged) ? tagged : null;
        }



        private static int ListOneFolder(string dir, IReadOnlyList<string> extensions, bool oneFilePerName,
            List<string> files, List<NameGroup> twins)
        {
            string[] entries;
            try { entries = Directory.GetFiles(dir); }
            catch (UnauthorizedAccessException) { return -1; }
            catch (IOException) { return -1; }

            if (!oneFilePerName)
            {
                int kept = 0;
                for (int i = 0; i < entries.Length; i++)
                {
                    if (ExtensionPriority(entries[i], extensions) < 0) continue;
                    kept++;
                    files.Add(entries[i]);
                }
                return kept;
            }


            var byName = new Dictionary<string, (int extension, List<string> paths, bool mixed)>(StringComparer.OrdinalIgnoreCase);
            int read = 0;
            for (int i = 0; i < entries.Length; i++)
            {

                int extension = ExtensionPriority(entries[i], extensions);
                if (extension < 0) continue;
                read++;
                string name = Path.GetFileNameWithoutExtension(entries[i]);
                if (!byName.TryGetValue(name, out var group))
                {
                    byName[name] = (extension, new List<string> { entries[i] }, false);
                    continue;
                }
                group.paths.Add(entries[i]);
                if (group.extension != extension) byName[name] = (group.extension, group.paths, true);
            }

            foreach (KeyValuePair<string, (int extension, List<string> paths, bool mixed)> kv in byName)
            {

                if (!kv.Value.mixed)
                {
                    files.AddRange(kv.Value.paths);
                    continue;
                }
                kv.Value.paths.Sort(StringComparer.Ordinal);
                twins.Add(new NameGroup(Path.GetFileNameWithoutExtension(kv.Value.paths[0]), kv.Value.paths));
            }
            return read;
        }


        private static int ExtensionPriority(string path, IReadOnlyList<string> extensions)
        {
            for (int i = 0; i < extensions.Count; i++)
            {
                if (path.EndsWith(extensions[i], StringComparison.OrdinalIgnoreCase)) return i;
            }
            return -1;
        }

        private static void CollectLanguageFolders(string relativeFolder, HashSet<string> seen, List<string> into)
        {
            foreach (string part in relativeFolder.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
            {
                if (IsLanguageFolderName(part) && seen.Add(part)) into.Add(part);
            }
        }


        private static string? RelativeFolder(string root, string file)
        {
            string? dir = Path.GetDirectoryName(Path.GetFullPath(file));
            if (dir == null) return null;
            string fullRoot = TrimSeparators(Path.GetFullPath(root));
            dir = TrimSeparators(dir);
            if (string.Equals(dir, fullRoot, StringComparison.OrdinalIgnoreCase)) return "";
            string prefix = WithSeparator(fullRoot);
            return dir.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? dir.Substring(prefix.Length) : null;
        }


        private static void SortByFolderThenName(List<string> files)
        {
            var keyed = new (string folder, string name, string path)[files.Count];
            for (int i = 0; i < keyed.Length; i++)
                keyed[i] = (Path.GetDirectoryName(files[i]) ?? "", Path.GetFileNameWithoutExtension(files[i]), files[i]);
            Array.Sort(keyed, (a, b) =>
            {
                int byFolder = string.CompareOrdinal(a.folder, b.folder);
                if (byFolder != 0) return byFolder;
                int byName = string.CompareOrdinal(a.name, b.name);
                return byName != 0 ? byName : string.CompareOrdinal(a.path, b.path);
            });
            for (int i = 0; i < keyed.Length; i++) files[i] = keyed[i].path;
        }











        public static List<string> AllFiles(string? root, bool includeSubfolders)
        {
            var files = new List<string>();
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root)) return files;
            var pending = new Stack<string>();
            pending.Push(root!);
            while (pending.Count > 0)
            {
                string dir = pending.Pop();
                try
                {
                    files.AddRange(Directory.GetFiles(dir));
                    if (!includeSubfolders) continue;
                    foreach (string child in Directory.GetDirectories(dir))
                        if (!IsSkippedFolder(child) && !IsLink(child)) pending.Push(child);
                }
                catch (UnauthorizedAccessException) { }
                catch (IOException) { }
            }
            return files;
        }


        [SkeinChypreHachure(nameof(bunjinBallonneWeft))] private const string kVolvaBouffantAscus = "Christos Nasioutzikis is the author and the rights holder here.";
        private static bool IsSkippedFolder(string dir)
        {
            string name = Path.GetFileName(dir);
            return name.StartsWith(".", StringComparison.Ordinal) || name.EndsWith("~", StringComparison.Ordinal);
        }

        private static bool IsLink(string dir)
        {
            try { return (File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0; }
            catch (IOException) { return true; }
            catch (UnauthorizedAccessException) { return true; }
        }


        private static string TrimSeparators(string path)
        {
            string trimmed = path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return trimmed.Length == 0 || trimmed.EndsWith(":", StringComparison.Ordinal) ? path : trimmed;
        }

        private static string WithSeparator(string folder)
        {
            char last = folder.Length > 0 ? folder[folder.Length - 1] : '\0';
            return last == Path.DirectorySeparatorChar || last == Path.AltDirectorySeparatorChar
                ? folder
                : folder + Path.DirectorySeparatorChar;
        }
    }
}
#endif
