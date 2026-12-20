// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable














#if UNITY_EDITOR && FACECUE_LOCALIZATION
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Integrations.Localization
{

    internal sealed class LocalizationTranscriptSource : IInputStrategy, ITranscriptSourceOther, IFolderAwareTranscriptSource
    {
        internal const string SourceName = "Unity Localization";

        private const string PrefPrefix = "Firecrest.FaceCue.Baker.Localization.";
        private const string PrefStringTable = PrefPrefix + "StringTable";
        private const string PrefMatch = PrefPrefix + "Match";
        private const string PrefAssetTable = PrefPrefix + "AssetTable";
        private const string PrefFileTable = PrefPrefix + "FileTable";
        private const string PrefLocale = PrefPrefix + "Locale";

        private static readonly string[] MatchOptions = { "File Name", "Asset Table", "File Table" };

        private readonly TranscriptSourcePrefs _prefs;
        private readonly TranscriptSourceRow[] _rows;


        private readonly List<string> _stringTables = new List<string>();
        private readonly List<string> _assetTables = new List<string>();
        private readonly List<string> _localeCodes = new List<string>();
        private readonly List<string> _localeLabels = new List<string>();
        private string _projectLocaleCode = "";
        private int _projectGen = -1;
        private LocalizationSettings? _cachedSettings;
        private int _cachedSettingsDirty = -1;

        internal int ProjectRefreshCount { get; private set; }

        private string? _audioFolder;
        private bool _includeSubfolders;


        private (string table, string locale, string? folder, int dirty) _subfolderKey;
        private bool _subfolderAnswer;

        private TranscriptSourceReport? _report;


        public LocalizationTranscriptSource() : this(TranscriptSourcePrefs.Saved())
        {
        }





        internal LocalizationTranscriptSource(string stringTable, LocalizationAudioMatch match, string localeCode)
            : this(TranscriptSourcePrefs.Held())
        {
            _prefs.SetString(PrefStringTable, stringTable);
            _prefs.SetInt(PrefMatch, (int)match.Kind);
            if (match.Kind == LocalizationAudioMatchKind.AssetTable) _prefs.SetString(PrefAssetTable, match.Collection);
            if (match.Kind == LocalizationAudioMatchKind.FileTable) _prefs.SetString(PrefFileTable, match.Collection);
            _prefs.SetString(PrefLocale, localeCode);
        }

        private LocalizationTranscriptSource(TranscriptSourcePrefs prefs)
        {
            _prefs = prefs;
            var stringTableRow = new TranscriptSourceChoiceRow
            {
                Label = "String Table",
                Tooltip = "The String Table Collection that holds the lines. Each clip takes its line's text from it, in the " +
                    "Locale picked below.",
                Options = () => _stringTables,
                Get = () => Math.Max(0, _stringTables.IndexOf(StringTable())),
                Set = v => _prefs.SetString(PrefStringTable, v >= 0 && v < _stringTables.Count ? _stringTables[v] : ""),
            };

            var matchTableRow = new TranscriptSourceChoiceRow
            {
                Tooltip = "The table on the audio side of the match.",
                Options = () => Kind == LocalizationAudioMatchKind.AssetTable ? _assetTables : _stringTables,
                Get = () => Kind == LocalizationAudioMatchKind.AssetTable
                    ? Math.Max(0, _assetTables.IndexOf(AssetTable()))
                    : Math.Max(0, _stringTables.IndexOf(FileTable())),
                Set = SetMatchTable,
                Visible = () => Kind != LocalizationAudioMatchKind.FileName,
            };

            var matchRow = new TranscriptSourceChoiceRow
            {
                Label = "Match Audio By",
                Tooltip = "How each audio file finds its line in the String Table. The two tables are joined by the key the " +
                    "game gives both.\n\n" +
                    "File Name: the line whose key is the file's name.\n" +
                    "Asset Table: the line with the key of the entry that holds the recording, in the Asset Table Collection " +
                    "picked beside it.\n" +
                    "File Table: the line with the key of the row that names the recording's file, in the String Table " +
                    "Collection picked beside it. A row names the file by its path inside the audio folder, by its path " +
                    "from the project's Assets folder, or by its full path.",
                Options = () => MatchOptions,
                Get = () => (int)Kind,
                Set = v => _prefs.SetInt(PrefMatch, v >= 0 && v < MatchOptions.Length ? v : 0),
                Beside = matchTableRow,
            };

            var localeRow = new TranscriptSourceChoiceRow
            {
                Label = "Locale",
                Tooltip = "Which Locale the voices in this folder speak. Each clip takes its line's text in that Locale, and " +
                    "the table on the audio side is read in it too.",
                Options = () => _localeLabels,
                Get = () => Math.Max(0, _localeCodes.IndexOf(CurrentLocaleCode())),
                Set = v => _prefs.SetString(PrefLocale, v >= 0 && v < _localeCodes.Count ? _localeCodes[v] : ""),
                Visible = () => _localeCodes.Count > 1,
            };

            _rows = new TranscriptSourceRow[] { stringTableRow, matchRow, localeRow };
        }




        public string DisplayName => SourceName;


        public string Description =>
            "A line in a Unity Localization String Table, matched to its recording by file name, an Asset Table or a table " +
            "of file paths.";


        public string? SecondaryPathLabel => null;



        public IEnumerable<Clip> Discover(string primaryPath, string? secondaryPath = null)
        {
            IReadOnlyList<string> files = string.IsNullOrEmpty(primaryPath) || !Directory.Exists(primaryPath)
                ? Array.Empty<string>()
                : FolderListing.List(primaryPath, false, FolderListing.AudioExtensions).Files;
            UseFolder(primaryPath, false);
            foreach (TranscriptClip clip in FindClips(files)) yield return clip.ToClip();
        }


        public IEnumerable<TranscriptClip> FindClips(IReadOnlyList<string> audioFiles)
        {
            var clips = new List<TranscriptClip>();
            var tally = new Tally();
            RefreshProject(force: true);

            string? problem = Problem();
            if (problem != null)
            {
                _report = MakeReport(tally, Kind, problem);
                return clips;
            }


            string? folder = _audioFolder ?? (audioFiles.Count == 1 ? Path.GetDirectoryName(audioFiles[0]) : null);
            var map = new LocalizationLineMap(TextCollection()!, Kind, AudioCollection(), CurrentLocale()!, folder, _includeSubfolders);
            string? language = TranscriptLanguage;
            foreach (string file in audioFiles)
            {
                LocalizationLineMap.Match match = map.TryGet(file, out LocalizationLineMap.Line line);
                tally.Count(match);
                if (match != LocalizationLineMap.Match.Found) continue;
                clips.Add(new TranscriptClip(file, line.Text, language));
                if (line.FilledIn) tally.FilledIn++;
                if (line.LeftOut) tally.LeftOut++;
                if (line.FilledIn || line.LeftOut) tally.MayDiffer++;
            }

            map.CountRowsWithoutAudio(audioFiles, out tally.NotInFolder, out int _);

            _report = MakeReport(tally, Kind, null);
            return clips;
        }

        private sealed class Tally
        {
            private readonly int[] _byMatch = new int[Enum.GetValues(typeof(LocalizationLineMap.Match)).Length];
            internal int FilledIn;
            internal int LeftOut;
            internal int NotInFolder;
            internal int MayDiffer;

            internal void Count(LocalizationLineMap.Match match) => _byMatch[(int)match]++;

            internal int this[LocalizationLineMap.Match match] => _byMatch[(int)match];
        }




        public IReadOnlyList<TranscriptSourceRow> Rows
        {
            get
            {
                RefreshProject();
                return _rows;
            }
        }


        public string? SetupMissing
        {
            get
            {
                RefreshProject();
                return Problem();
            }
        }


        public TranscriptSourceReport? Report => _report;


        public string? TranscriptLanguage
        {
            get
            {
                RefreshProject();
                Locale? locale = CurrentLocale();
                CultureInfo? culture = locale != null ? locale.Identifier.CultureInfo : null;
                string? code = culture?.TwoLetterISOLanguageName;
                return code != null && code.Length == 2 ? code.ToLowerInvariant() : null;
            }
        }




        public void UseFolder(string? audioFolder, bool includeSubfolders)
        {
            _audioFolder = string.IsNullOrEmpty(audioFolder) ? null : TtsEditorPaths.ToAbsoluteUnderProject(audioFolder!);
            _includeSubfolders = includeSubfolders;
        }


        public bool NeedsSubfolders
        {
            get
            {
                if (Kind != LocalizationAudioMatchKind.FileTable || _audioFolder == null) return false;
                RefreshProject();
                StringTableCollection? files = StringCollection(FileTable());
                Locale? locale = CurrentLocale();
                if (files == null || locale == null || !(files.GetTable(locale.Identifier) is StringTable table)) return false;

                var key = (files.TableCollectionName, locale.Identifier.Code, _audioFolder, ContentHash(table));
                if (key != _subfolderKey)
                {
                    _subfolderKey = key;
                    _subfolderAnswer = LocalizationLineMap.PointsIntoSubfolders(files, locale, _audioFolder);
                }
                return _subfolderAnswer;
            }
        }



        private static int ContentHash(StringTable table)
        {
            unchecked
            {
                int hash = table.Count;
                foreach (StringTableEntry entry in table.Values)
                    if (entry != null) hash = (hash * 31 + entry.KeyId.GetHashCode()) * 31 + (entry.Value?.GetHashCode() ?? 0);
                return hash;
            }
        }


        public bool PicksExactFiles => Kind != LocalizationAudioMatchKind.FileName;



        private LocalizationAudioMatchKind Kind
        {
            get
            {
                int v = _prefs.GetInt(PrefMatch, 0);
                return v >= 0 && v < MatchOptions.Length ? (LocalizationAudioMatchKind)v : LocalizationAudioMatchKind.FileName;
            }
        }



        private string StringTable() => Pick(PrefStringTable, _stringTables, null);

        private string AssetTable() => Pick(PrefAssetTable, _assetTables, null);

        private string FileTable() => Pick(PrefFileTable, _stringTables, StringTable());

        private string Pick(string pref, List<string> names, string? notThis)
        {
            string picked = _prefs.GetString(pref, "");
            if (!_prefs.IsSaved || names.Contains(picked)) return picked;
            foreach (string name in names)
                if (name != notThis) return name;
            return "";
        }

        private void SetMatchTable(int v)
        {
            if (Kind == LocalizationAudioMatchKind.AssetTable)
                _prefs.SetString(PrefAssetTable, v >= 0 && v < _assetTables.Count ? _assetTables[v] : "");
            else
                _prefs.SetString(PrefFileTable, v >= 0 && v < _stringTables.Count ? _stringTables[v] : "");
        }

        private string CurrentLocaleCode()
        {
            string picked = _prefs.GetString(PrefLocale, "");
            if (picked.Length > 0 && (!_prefs.IsSaved || _localeCodes.Contains(picked))) return picked;
            if (_localeCodes.Contains(_projectLocaleCode)) return _projectLocaleCode;
            return _localeCodes.Count > 0 ? _localeCodes[0] : "";
        }

        private Locale? CurrentLocale() => LocalizationTables.LocaleWithCode(CurrentLocaleCode());

        private StringTableCollection? TextCollection() => StringCollection(StringTable());

        private LocalizationTableCollection? AudioCollection() => Kind switch
        {
            LocalizationAudioMatchKind.AssetTable => string.IsNullOrEmpty(AssetTable())
                ? null : LocalizationEditorSettings.GetAssetTableCollection(AssetTable()),
            LocalizationAudioMatchKind.FileTable => StringCollection(FileTable()),
            _ => null,
        };


        private static StringTableCollection? StringCollection(string name) =>
            string.IsNullOrEmpty(name) ? null : LocalizationEditorSettings.GetStringTableCollection(name);


        private string? Problem()
        {
            if (_stringTables.Count == 0)
                return "The project has no String Table Collection. Make one in the Localization Tables window.";
            if (_localeCodes.Count == 0)
                return "The project has no Locale. Add one in the Localization Settings.";

            string text = StringTable();
            if (!_stringTables.Contains(text)) return NoCollection("String", text, _stringTables);

            string localeCode = CurrentLocaleCode();
            Locale? locale = CurrentLocale();
            if (locale == null)
                return "The project has no Locale \"" + localeCode + "\". Its Locales are: " + string.Join(", ", _localeCodes) + ".";
            if (!HasTable(TextCollection(), locale)) return NoTableFor("String Table", text, locale);

            switch (Kind)
            {
                case LocalizationAudioMatchKind.AssetTable:
                {
                    if (_assetTables.Count == 0)
                        return "The project has no Asset Table Collection to match the audio by. Make one in the " +
                            "Localization Tables window, or match by File Name.";
                    string assets = AssetTable();
                    if (!_assetTables.Contains(assets)) return NoCollection("Asset", assets, _assetTables);
                    if (!HasTable(AudioCollection(), locale)) return NoTableFor("Asset Table", assets, locale);
                    break;
                }
                case LocalizationAudioMatchKind.FileTable:
                {
                    string files = FileTable();
                    if (files.Length == 0 && _stringTables.Count == 1)
                        return "The File Table has to be a second String Table Collection, and the project has only one.";
                    if (!_stringTables.Contains(files)) return NoCollection("String", files, _stringTables);
                    if (files == text)
                        return "The String Table and the File Table are the same collection. Pick the collection whose rows " +
                            "name the recordings' files as the File Table.";
                    if (!HasTable(AudioCollection(), locale)) return NoTableFor("File Table", files, locale);
                    break;
                }
            }
            return null;
        }

        private static bool HasTable(LocalizationTableCollection? collection, Locale locale) =>
            collection != null && collection.GetTable(locale.Identifier) != null;

        private static string NoCollection(string kind, string name, List<string> names) =>
            "The project has no " + kind + " Table Collection named \"" + name + "\". Its " + kind + " Tables are: " +
            (names.Count > 0 ? string.Join(", ", names) : "none") + ".";

        private static string NoTableFor(string role, string name, Locale locale) =>
            "The " + role + " \"" + name + "\" has no table for " + Label(locale) + ". Add the Locale to the collection, " +
            "or pick another Locale.";



        private void RefreshProject(bool force = false)
        {
            int gen = TranscriptSourceCache.Generation;
            LocalizationSettings? settings = LocalizationEditorSettings.ActiveLocalizationSettings;
            int dirty = settings != null ? EditorUtility.GetDirtyCount(settings) : 0;
            if (!force && gen == _projectGen && ReferenceEquals(settings, _cachedSettings) && dirty == _cachedSettingsDirty)
                return;

            _projectGen = gen;
            _cachedSettings = settings;
            _cachedSettingsDirty = dirty;
            ProjectRefreshCount++;

            Refill(_stringTables, LocalizationEditorSettings.GetStringTableCollections());
            Refill(_assetTables, LocalizationEditorSettings.GetAssetTableCollections());
            _projectLocaleCode = ProjectLocaleCode(settings);

            IReadOnlyList<Locale> locales = LocalizationTables.Locales();
            bool same = locales.Count == _localeCodes.Count;
            for (int i = 0; same && i < locales.Count; i++)
                same = locales[i] != null && locales[i].Identifier.Code == _localeCodes[i];
            if (same && _localeLabels.Count == _localeCodes.Count) return;

            _localeCodes.Clear();
            _localeLabels.Clear();
            foreach (Locale locale in locales)
            {
                if (locale == null) continue;
                _localeCodes.Add(locale.Identifier.Code);
                _localeLabels.Add(Label(locale) + (locale.Identifier.Code == _projectLocaleCode ? ", the Project Locale" : ""));
            }
        }


        private static void Refill<T>(List<string> names, IEnumerable<T> collections) where T : LocalizationTableCollection
        {
            var now = new List<string>();
            foreach (T collection in collections)
                if (collection != null && !string.IsNullOrEmpty(collection.TableCollectionName) && !now.Contains(collection.TableCollectionName))
                    now.Add(collection.TableCollectionName);
            now.Sort(StringComparer.OrdinalIgnoreCase);
            if (now.Count == names.Count && now.TrueForAll(names.Contains)) return;
            names.Clear();
            names.AddRange(now);
        }


        private static string ProjectLocaleCode(LocalizationSettings? settings)
        {
            if (settings == null) return "";
            SerializedProperty? code = new SerializedObject(settings).FindProperty("m_ProjectLocaleIdentifier.m_Code");
            return code?.stringValue ?? "";
        }


        private static string Label(Locale locale)
        {
            string code = locale.Identifier.Code;
            string name = string.IsNullOrEmpty(locale.LocaleName) ? code : locale.LocaleName;
            return name.Contains("(" + code + ")") ? name : name + " (" + code + ")";
        }



        private static TranscriptSourceReport MakeReport(Tally tally, LocalizationAudioMatchKind kind, string? setupProblem)
        {
            var lines = new List<TranscriptSourceReportLine>();
            if (setupProblem != null)
                lines.Add(new TranscriptSourceReportLine(setupProblem, 1, "", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio Without Transcript", tally[LocalizationLineMap.Match.NoLine], kind switch
            {
                LocalizationAudioMatchKind.AssetTable => "Audio files no entry of the Asset Table holds in this Locale.",
                LocalizationAudioMatchKind.FileTable => "Audio files no row of the File Table names in this Locale.",
                _ => "Audio files whose name is no key in the String Table.",
            }, TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio for Another Locale", tally[LocalizationLineMap.Match.OtherLocale],
                "Audio files the Asset Table holds only for another Locale. Pick that Locale on the Locale row to read them.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Two Transcripts for the Audio", tally[LocalizationLineMap.Match.Duplicate],
                "Audio files that two entries with different transcripts both point at, so the baker can't tell which is " +
                "spoken. They won't bake. Give each entry an audio file of its own.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Missing in the Locale", tally[LocalizationLineMap.Match.NoLocaleText],
                "Audio files whose transcript is missing in this Locale in the String Table. They won't bake, and never take " +
                "another Locale's transcript instead. Translate it, then look again.", TranscriptReportEffect.NotCovered));


            bool fromTable = kind != LocalizationAudioMatchKind.FileName;
            lines.Add(new TranscriptSourceReportLine("Transcript Without Audio", tally.NotInFolder, fromTable
                ? "Transcripts whose " + (kind == LocalizationAudioMatchKind.AssetTable ? "Asset Table" : "File Table") +
                  " entry names an audio file that is not among the audio files: not recorded yet, kept in another folder, " +
                  "or outside the audio folder. Nothing is baked for them."
                : "Keys of the String Table with no audio file of that name in the folder. A String Table often holds " +
                  "transcripts no one speaks, such as menus, so this counts them and is no fault.",
                fromTable ? TranscriptReportEffect.WithoutAudio : TranscriptReportEffect.Note));
            lines.Add(new TranscriptSourceReportLine("Values Filled In", tally.FilledIn,
                "Transcripts in a Smart String showing a value the project holds, such as a global variable. The game may " +
                "change it while it runs, so check these audio files if what is said differs.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Runtime Values Left Out", tally.LeftOut,
                "Transcripts in a Smart String showing something only the running game gives it, such as a value its code " +
                "passes in. That part is left out, so give these audio files a transcript of their own if what is said " +
                "needs it.", TranscriptReportEffect.MayDiffer));
            return new TranscriptSourceReport
            {
                Title = SourceName,
                Lines = lines,
                TranscriptsThatMayDiffer = tally.MayDiffer,
            };
        }
    }
}
#endif
