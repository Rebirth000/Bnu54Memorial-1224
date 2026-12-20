// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable











#if UNITY_EDITOR && FACECUE_LOCALIZATION
using System;
using System.Collections.Generic;
using System.IO;

using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

using Firecrest.Systems.FaceCue.Editor.Baker;

namespace Firecrest.Systems.FaceCue.Integrations.Localization
{

    internal sealed class LocalizationLineMap
    {

        internal enum Match
        {

            Found,


            NoLine,


            OtherLocale,


            Duplicate,


            NoLocaleText,
        }


        internal readonly struct Line
        {

            public readonly string Key;


            public readonly string Text;


            public readonly bool FilledIn;


            public readonly bool LeftOut;






            public Line(string key, string text, bool filledIn, bool leftOut)
            {
                Key = key;
                Text = text;
                FilledIn = filledIn;
                LeftOut = leftOut;
            }
        }

        private static readonly StringComparer PathComparer = StringComparer.OrdinalIgnoreCase;

        private readonly StringTableCollection _text;
        private readonly LocalizationAudioMatchKind _kind;
        private readonly Locale _locale;
        private readonly string? _audioFolder;
        private readonly bool _includeSubfolders;


        private readonly Dictionary<string, List<string>> _keysByFile;

        private readonly Dictionary<string, List<string>> _keysByBarePath = new Dictionary<string, List<string>>(PathComparer);

        private readonly HashSet<string> _otherLocaleGuids = new HashSet<string>(StringComparer.Ordinal);

        private readonly List<(string key, string? file)> _rows = new List<(string, string?)>();
        private readonly HashSet<string> _keysFound = new HashSet<string>(StringComparer.Ordinal);








        public LocalizationLineMap(StringTableCollection text, LocalizationAudioMatchKind kind, LocalizationTableCollection? audioTable,
            Locale locale, string? audioFolder, bool includeSubfolders)
        {
            _text = text;
            _kind = kind;
            _locale = locale;
            _audioFolder = audioFolder != null ? FullPath(audioFolder) : null;
            _includeSubfolders = includeSubfolders;

            switch (kind)
            {
                case LocalizationAudioMatchKind.AssetTable:
                    _keysByFile = new Dictionary<string, List<string>>(StringComparer.Ordinal);
                    if (audioTable is AssetTableCollection assets) ReadAssetTable(assets);
                    break;
                case LocalizationAudioMatchKind.FileTable:
                    _keysByFile = new Dictionary<string, List<string>>(PathComparer);
                    if (audioTable is StringTableCollection files) ReadFileTable(files);
                    break;
                default:

                    _keysByFile = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                    if (text.SharedData != null)
                        foreach (SharedTableData.SharedTableEntry entry in text.SharedData.Entries)
                            if (!string.IsNullOrEmpty(entry.Key)) Add(_keysByFile, entry.Key, entry.Key, null);
                    break;
            }
        }





        public Match TryGet(string audioPath, out Line line)
        {
            line = default;
            List<string>? keys = KeysFor(audioPath, out bool otherLocale);
            if (keys == null) return otherLocale ? Match.OtherLocale : Match.NoLine;
            foreach (string key in keys) _keysFound.Add(key);

            LocalizedEntryText first = LocalizationTables.Read(_text.TableCollectionNameReference, keys[0], _locale);
            if (!first.Found) return keys.Count > 1 ? Match.Duplicate : Match.NoLocaleText;
            for (int i = 1; i < keys.Count; i++)
            {
                LocalizedEntryText read = LocalizationTables.Read(_text.TableCollectionNameReference, keys[i], _locale);
                if (!read.Found) return Match.Duplicate;

                if (!string.Equals(read.Text, first.Text, StringComparison.Ordinal)) return Match.Duplicate;
            }

            line = new Line(keys[0], first.Text, first.FilledIn > 0, first.LeftOut > 0);
            return Match.Found;
        }








        public void CountRowsWithoutAudio(IReadOnlyCollection<string> handedFiles, out int notInFolder, out int leftOutForName)
        {
            notInFolder = 0;
            leftOutForName = 0;
            var handed = new HashSet<string>(PathComparer);
            foreach (string file in handedFiles) handed.Add(FullPath(file) ?? file);

            foreach ((string key, string? file) in _rows)
            {
                if (_keysFound.Contains(key)) continue;
                if (file != null && InScope(file) && ExistingAudio(file) is string onDisk && !handed.Contains(onDisk))
                    leftOutForName++;
                else
                    notInFolder++;
            }
        }








        public static bool PointsIntoSubfolders(StringTableCollection fileTable, Locale locale, string audioFolder)
        {
            if (!(fileTable.GetTable(locale.Identifier) is StringTable table)) return false;
            string root = WithSeparator(audioFolder);
            foreach (StringTableEntry entry in table.Values)
            {
                string? path = ResolveCell(entry?.Value, audioFolder, out _);
                if (path == null || !path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) continue;
                if (path.IndexOfAny(Separators, root.Length) >= 0) return true;
            }
            return false;
        }









        internal static string? ResolveCell(string? cell, string? audioFolder, out bool hasExtension)
        {
            hasExtension = false;
            if (string.IsNullOrWhiteSpace(cell)) return null;
            string path = cell!.Trim().Replace('\\', '/');
            string? combined;
            if (Path.IsPathRooted(path)) combined = path;
            else if (path.StartsWith("Assets/", StringComparison.Ordinal) || path.StartsWith("Packages/", StringComparison.Ordinal))
                combined = Path.Combine(ProjectRoot, path);
            else if (audioFolder != null) combined = Path.Combine(audioFolder, path);
            else return null;

            hasExtension = IsAudioExtension(Path.GetExtension(path));
            return FullPath(combined);
        }



        private List<string>? KeysFor(string audioPath, out bool otherLocale)
        {
            otherLocale = false;
            switch (_kind)
            {
                case LocalizationAudioMatchKind.AssetTable:
                {
                    string? assetPath = TtsEditorPaths.ToAssetsRelative(audioPath);
                    string guid = assetPath != null ? AssetDatabase.AssetPathToGUID(assetPath) : "";
                    if (string.IsNullOrEmpty(guid)) return null;
                    if (_keysByFile.TryGetValue(guid, out List<string> byGuid)) return byGuid;
                    otherLocale = _otherLocaleGuids.Contains(guid);
                    return null;
                }
                case LocalizationAudioMatchKind.FileTable:
                {
                    string? full = FullPath(audioPath);
                    if (full == null) return null;
                    _keysByFile.TryGetValue(full, out List<string>? exact);
                    _keysByBarePath.TryGetValue(WithoutExtension(full), out List<string>? bare);
                    if (exact == null) return bare;
                    if (bare == null) return exact;
                    var both = new List<string>(exact);
                    foreach (string key in bare) if (!both.Contains(key)) both.Add(key);
                    return both;
                }
                default:
                    return _keysByFile.TryGetValue(Path.GetFileNameWithoutExtension(audioPath), out List<string> byName)
                        ? byName : null;
            }
        }

        private void ReadAssetTable(AssetTableCollection assets)
        {
            foreach (AssetTable assetTable in assets.AssetTables)
            {
                if (assetTable == null) continue;
                bool ours = assetTable.LocaleIdentifier == _locale.Identifier;
                foreach (AssetTableEntry entry in assetTable.Values)
                {
                    if (entry == null || entry.IsEmpty || string.IsNullOrEmpty(entry.Guid)) continue;
                    if (!ours)
                    {
                        _otherLocaleGuids.Add(entry.Guid);
                        continue;
                    }
                    string assetPath = AssetDatabase.GUIDToAssetPath(entry.Guid);
                    Add(_keysByFile, entry.Guid, entry.Key, string.IsNullOrEmpty(assetPath) ? null : FullPath(Path.Combine(ProjectRoot, assetPath)));
                }
            }
        }

        private void ReadFileTable(StringTableCollection files)
        {
            if (!(files.GetTable(_locale.Identifier) is StringTable table)) return;
            foreach (StringTableEntry entry in table.Values)
            {
                if (entry == null) continue;
                string? path = ResolveCell(entry.Value, _audioFolder, out bool hasExtension);
                if (path == null) continue;
                if (hasExtension) Add(_keysByFile, path, entry.Key, path);
                else Add(_keysByBarePath, path, entry.Key, path);
            }
        }

        private void Add(Dictionary<string, List<string>> map, string file, string key, string? path)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (!map.TryGetValue(file, out List<string> keys)) map[file] = keys = new List<string>(1);
            if (!keys.Contains(key)) keys.Add(key);
            _rows.Add((key, path));
        }



        private static readonly char[] Separators = { '/', '\\' };

        private static string ProjectRoot => Path.GetDirectoryName(Application.dataPath) ?? "";


        private bool InScope(string file)
        {
            if (_audioFolder == null) return false;
            string root = WithSeparator(_audioFolder);
            if (!file.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return false;
            return _includeSubfolders || file.IndexOfAny(Separators, root.Length) < 0;
        }


        private static string? ExistingAudio(string path)
        {
            if (IsAudioExtension(Path.GetExtension(path))) return File.Exists(path) ? path : null;
            foreach (string extension in FolderListing.AudioExtensions)
                if (File.Exists(path + extension)) return path + extension;
            return null;
        }

        private static bool IsAudioExtension(string? extension)
        {
            if (string.IsNullOrEmpty(extension)) return false;
            foreach (string audio in FolderListing.AudioExtensions)
                if (string.Equals(audio, extension, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static string? FullPath(string path)
        {
            try { return Path.GetFullPath(path); }
            catch (Exception) { return null; }
        }

        private static string WithoutExtension(string path)
        {
            string? folder = Path.GetDirectoryName(path);
            string name = Path.GetFileNameWithoutExtension(path);
            return string.IsNullOrEmpty(folder) ? name : Path.Combine(folder, name);
        }

        private static string WithSeparator(string folder)
        {
            string full = FullPath(folder) ?? folder;
            return full.EndsWith("/", StringComparison.Ordinal) || full.EndsWith("\\", StringComparison.Ordinal)
                ? full
                : full + Path.DirectorySeparatorChar;
        }
    }
}
#endif
