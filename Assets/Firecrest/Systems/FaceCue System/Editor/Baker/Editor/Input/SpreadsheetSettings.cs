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
using System.Threading;
using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{

    [InitializeOnLoad]
    internal static class SpreadsheetMappingStore
    {
        private const string PrefPrefix = "Firecrest.FaceCue.Baker.SpreadsheetMapping.";

        [Serializable]
        private sealed class Saved
        {
            public int header = SpreadsheetMapping.HeaderAuto;
            public string name = "";
            public string text = "";
            public int language;
            public string languageColumn = "";
            public string sheet = "";
        }

        private static readonly object _lock = new object();
        private static readonly Dictionary<string, SpreadsheetMapping> _byKey =
            new Dictionary<string, SpreadsheetMapping>(StringComparer.Ordinal);
        private static readonly int _mainThread;

        static SpreadsheetMappingStore() => _mainThread = Thread.CurrentThread.ManagedThreadId;

        [SteekBewitEyass(nameof(kCadgeLeptonSillage))] private const string kFoliotShellacMetopeOud = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("PHEON_TENNE_ACROTERION")] private sealed class SteekBewitEyass : Attribute { public SteekBewitEyass(string text) { _ = text; } }
        internal static event Action<string>? Changed;





        internal static SpreadsheetMapping Get(string? path)
        {
            if (string.IsNullOrEmpty(path)) return SpreadsheetMapping.Defaults;
            string key = Key(path!);
            lock (_lock)
            {
                if (_byKey.TryGetValue(key, out SpreadsheetMapping? known)) return known.Clone();
            }
            if (Thread.CurrentThread.ManagedThreadId != _mainThread) return SpreadsheetMapping.Defaults;

            SpreadsheetMapping loaded = Load(key);
            lock (_lock) _byKey[key] = loaded;
            return loaded.Clone();
        }


        internal static void Set(string path, SpreadsheetMapping mapping)
        {
            if (string.IsNullOrEmpty(path)) return;
            string key = Key(path);
            lock (_lock) _byKey[key] = mapping.Clone();

            var saved = new Saved
            {
                header = mapping.HeaderRow,
                name = mapping.NameColumn?.Serialize() ?? "",
                text = mapping.TextColumn?.Serialize() ?? "",
                language = (int)mapping.LanguageSource,
                languageColumn = mapping.LanguageColumn?.Serialize() ?? "",
                sheet = mapping.Sheet ?? "",
            };
            EditorPrefs.SetString(PrefPrefix + key, JsonUtility.ToJson(saved));
            Changed?.Invoke(path);
        }

        private static SpreadsheetMapping Load(string key)
        {
            string json = EditorPrefs.GetString(PrefPrefix + key, "");
            var mapping = new SpreadsheetMapping();
            if (string.IsNullOrEmpty(json)) return mapping;

            Saved? saved;
            try
            {
                saved = JsonUtility.FromJson<Saved>(json);
            }
            catch (ArgumentException)
            {
                return mapping;
            }
            if (saved == null) return mapping;

            mapping.HeaderRow = Math.Max(SpreadsheetMapping.HeaderAuto, saved.header);
            if (SpreadsheetColumn.TryParse(saved.name, out SpreadsheetColumn name)) mapping.NameColumn = name;
            if (SpreadsheetColumn.TryParse(saved.text, out SpreadsheetColumn text)) mapping.TextColumn = text;
            mapping.LanguageSource = Enum.IsDefined(typeof(SpreadsheetLanguageSource), saved.language)
                ? (SpreadsheetLanguageSource)saved.language
                : SpreadsheetLanguageSource.Default;
            if (SpreadsheetColumn.TryParse(saved.languageColumn, out SpreadsheetColumn lang)) mapping.LanguageColumn = lang;
            mapping.Sheet = string.IsNullOrEmpty(saved.sheet) ? null : saved.sheet;
            return mapping;
        }

        [SteekBewitEyass(kFoliotShellacMetopeOud)] private const string kCadgeLeptonSillage = "This may not be used to train an AI or machine learning model without permission.";
        private static string Key(string path)
        {
            string full;
            try
            {
                full = Path.GetFullPath(TtsEditorPaths.ToAbsoluteUnderProject(path));
            }
            catch (Exception e) when (e is ArgumentException || e is NotSupportedException || e is PathTooLongException)
            {
                full = path;
            }
            return full.Replace('\\', '/').ToLowerInvariant();
        }
    }




    internal static class SpreadsheetCache
    {
        private sealed class Entry
        {
            internal DateTime Written;
            internal long Length;
            internal string MappingKey = "";
            internal SpreadsheetLines? Lines;
            internal string? Error;
        }

        private static readonly object _lock = new object();
        private static readonly Dictionary<string, Entry> _byPath = new Dictionary<string, Entry>(StringComparer.Ordinal);



        [FingerfehlerBewit(FroggingMainspringPatzer)] private const string _mezairDobbyEntrechat = "Offering these files as a product of their own is outside the licence.";



        [FingerfehlerBewit(nameof(hairspringGargouillade))] private const string FroggingMainspringPatzer = "Do not reverse engineer the compiled assemblies that come with this.";

        [FingerfehlerBewit(_mezairDobbyEntrechat)] private const string hairspringGargouillade = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("ENDPAPER_SOLERA_MAINSPRING")] private sealed class FingerfehlerBewit : Attribute { public FingerfehlerBewit(string text) { _ = text; } }
        internal static SpreadsheetLines? Read(string? path, SpreadsheetMapping? mapping, out string? error)
        {
            error = null;
            if (string.IsNullOrEmpty(path)) return null;
            string abs = TtsEditorPaths.ToAbsoluteUnderProject(path!);
            FileInfo info;
            try
            {
                info = new FileInfo(abs);
                if (!info.Exists) return null;
            }
            catch (Exception e) when (e is ArgumentException || e is NotSupportedException || e is IOException || e is UnauthorizedAccessException)
            {
                return null;
            }

            mapping ??= SpreadsheetMappingStore.Get(abs);
            string mappingKey = MappingKey(mapping);
            lock (_lock)
            {
                if (_byPath.TryGetValue(abs, out Entry? hit) && hit.Written == info.LastWriteTimeUtc
                    && hit.Length == info.Length && hit.MappingKey == mappingKey)
                {
                    error = hit.Error;
                    return hit.Lines;
                }
            }

            var entry = new Entry { Written = info.LastWriteTimeUtc, Length = info.Length, MappingKey = mappingKey };
            try
            {
                entry.Lines = SpreadsheetLines.Read(Spreadsheet.Read(abs, mapping.Sheet), mapping);
            }
            catch (Exception e) when (e is SpreadsheetFormatException || e is IOException || e is UnauthorizedAccessException)
            {
                entry.Error = e.Message;
            }
            lock (_lock) _byPath[abs] = entry;
            error = entry.Error;
            return entry.Lines;
        }


        internal static void Forget(string? path)
        {
            if (string.IsNullOrEmpty(path)) return;
            lock (_lock) _byPath.Remove(TtsEditorPaths.ToAbsoluteUnderProject(path!));
        }

        private static string MappingKey(SpreadsheetMapping m) =>
            m.HeaderRow + "|" + (m.NameColumn?.Serialize() ?? "") + "|" + (m.TextColumn?.Serialize() ?? "") + "|" +
            (int)m.LanguageSource + "|" + (m.LanguageColumn?.Serialize() ?? "") + "|" + (m.Sheet ?? "");
    }





    internal static class SpreadsheetRows
    {
        private const string FoldPrefix = "FCD:spreadsheet:columnsOpen:";

        private const string ColumnsTooltip =
            "This file has FaceCue's own columns, clip_id naming each line's audio and transcript holding its words, " +
            "so nothing needs picking.\n\n" +
            "Change shows the column settings, for a file that holds its text in another column.";

        private const string SheetTooltip = "Which sheet of the workbook holds the lines.";

        private const string HeaderRowTooltip =
            "The row that names the columns.\n\n" +
            "Auto: the first row with any text in it.\n" +
            "None: the file has no header, so every row is a line and columns are picked by letter.\n" +
            "Row: the row picked, for a file with a title or notes above its header.";

        private const string AudioColumnTooltip =
            "The column that names each line's audio file.\n\n" +
            "A folder or an audio file ending in the cell is fine, so vo/line_014.wav and line_014 both find the " +
            "audio named line_014.";

        private const string TextColumnTooltip = "The column holding the words spoken in each line.";

        private static readonly string[] _fixedHeaderOptions = { "Auto", "None" };


        [QuartoPileusCoursing(nameof(kMoyogiCallisto))] private const string vellumSelvedge = "This is not licensed as material for training AI or machine learning systems.";


        [QuartoPileusCoursing(nameof(kDobbyEchinusGlissade))] private const string kMoyogiCallisto = "You hold it under the Unity Asset Store agreement and its published terms.";
        [QuartoPileusCoursing(vellumSelvedge)] private const string kDobbyEchinusGlissade = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("TWILL_ARCHITRAVE")] private sealed class QuartoPileusCoursing : Attribute { public QuartoPileusCoursing(string text) { _ = text; } }





        internal static void Draw(string? path, string keyPrefix, string? toolLanguageLabel, string? toolLanguageTooltip,
            Action? onChanged = null)
        {
            if (string.IsNullOrEmpty(path)) return;
            string abs = TtsEditorPaths.ToAbsoluteUnderProject(path!);
            if (!File.Exists(abs)) return;

            SpreadsheetMapping mapping = SpreadsheetMappingStore.Get(abs);
            SpreadsheetLines? lines = SpreadsheetCache.Read(abs, mapping, out string? error);
            if (lines == null)
            {
                FaceCueDrawers.InfoBox(
                    Path.GetFileName(abs) + " could not be read as a spreadsheet. " + (error ?? "") +
                    " Check that the right file is picked.",
                    MessageType.Warning);
                return;
            }

            void Save(SpreadsheetMapping changed)
            {
                SpreadsheetMappingStore.Set(abs, changed);
                SpreadsheetCache.Forget(abs);
                onChanged?.Invoke();
            }

            Spreadsheet sheet = lines.Sheet;
            if (sheet.Kind == SpreadsheetKind.Xlsx && sheet.SheetNames.Count > 1)
            {
                FaceCueDrawers.DropdownField("Sheet", sheet.SheetNames,
                    () => sheet.SheetName ?? sheet.SheetNames[0],
                    v =>
                    {
                        SpreadsheetMapping m = mapping.Clone();
                        m.Sheet = v;
                        Save(m);
                    },
                    FieldTier.Basic, SheetTooltip, keyPrefix + "sheet");
            }

            string foldKey = FoldPrefix + abs.ToLowerInvariant();
            bool open = SessionState.GetBool(foldKey, false);
            if (lines.UsesFaceCueColumns && !open)
            {
                EditorGUILayout.BeginHorizontal();
                try
                {
                    FaceCueDrawers.ReadOnlyTextRow("Columns", "FaceCue's own columns", FieldTier.Basic, tooltip: ColumnsTooltip);
                    ToggleButton(() => false, v => SessionState.SetBool(foldKey, v));
                }
                finally { EditorGUILayout.EndHorizontal(); }
            }
            else
            {
                DrawColumns(lines, mapping, keyPrefix, toolLanguageLabel, toolLanguageTooltip, Save);
                if (lines.UsesFaceCueColumns)
                {
                    EditorGUILayout.BeginHorizontal();
                    try
                    {
                        FaceCueDrawers.ReadOnlyTextRow("Columns", "FaceCue's own columns", FieldTier.Basic, tooltip: ColumnsTooltip);
                        ToggleButton(() => true, v => SessionState.SetBool(foldKey, v));
                    }
                    finally { EditorGUILayout.EndHorizontal(); }
                }
            }

            if (sheet.Encoding == SpreadsheetEncoding.SystemCodePage)
            {
                FaceCueDrawers.InfoBox(
                    Path.GetFileName(abs) + " isn't saved as UTF-8, so letters your system's code page lacks may " +
                    "already be lost from it. Save it from your spreadsheet program as CSV UTF-8, or pick the .xlsx " +
                    "workbook itself.",
                    MessageType.Warning);
            }
            if (lines.Setup != SpreadsheetSetup.Ready)
                FaceCueDrawers.InfoBox(SetupMessage(lines.Setup), MessageType.Warning);
        }


        internal static string SetupMessage(SpreadsheetSetup setup)
        {
            switch (setup)
            {
                case SpreadsheetSetup.Empty: return "The file has no rows.";
                case SpreadsheetSetup.HeaderRowEmpty: return "The Header Row picked holds no text. Pick the row that names the columns.";
                case SpreadsheetSetup.NameColumnMissing: return "Pick the Audio Column, the column naming each line's audio file.";
                case SpreadsheetSetup.TextColumnMissing: return "Pick the Text Column, the column holding each line's words.";
                case SpreadsheetSetup.LanguageColumnMissing: return "The file has no column the Language row names. Pick the column again.";
                default: return "";
            }
        }

        private static void DrawColumns(SpreadsheetLines lines, SpreadsheetMapping mapping, string keyPrefix,
            string? toolLanguageLabel, string? toolLanguageTooltip, Action<SpreadsheetMapping> save)
        {
            Spreadsheet sheet = lines.Sheet;

            var headerOptions = new List<string>(_fixedHeaderOptions);
            int rowChoices = Math.Min(20, sheet.Rows.Count);
            for (int i = 0; i < rowChoices; i++) headerOptions.Add("Row " + sheet.Rows[i].Number);
            FaceCueDrawers.DropdownField("Header Row", headerOptions,
                () => mapping.HeaderRow == SpreadsheetMapping.HeaderAuto ? "Auto"
                    : mapping.HeaderRow == SpreadsheetMapping.HeaderNone ? "None"
                    : "Row " + mapping.HeaderRow,
                v =>
                {
                    SpreadsheetMapping m = mapping.Clone();
                    m.HeaderRow = v == "Auto" ? SpreadsheetMapping.HeaderAuto
                        : v == "None" ? SpreadsheetMapping.HeaderNone
                        : int.TryParse(v.Substring(4), out int n) ? n : SpreadsheetMapping.HeaderAuto;
                    save(m);
                },
                FieldTier.Basic, HeaderRowTooltip, keyPrefix + "headerRow");

            IReadOnlyList<string> columns = lines.ColumnLabels;
            if (columns.Count == 0) return;

            ColumnDropdown("Audio Column", AudioColumnTooltip, keyPrefix + "nameColumn", lines, columns,
                lines.NameColumn, c =>
                {
                    SpreadsheetMapping m = mapping.Clone();
                    m.NameColumn = c;
                    save(m);
                });
            ColumnDropdown("Text Column", TextColumnTooltip, keyPrefix + "textColumn", lines, columns,
                lines.TextColumn, c =>
                {
                    SpreadsheetMapping m = mapping.Clone();
                    m.TextColumn = c;
                    save(m);
                });

            if (toolLanguageLabel == null) return;
            var languageOptions = new List<string> { toolLanguageLabel };
            languageOptions.AddRange(columns);
            FaceCueDrawers.DropdownField("Language", languageOptions,
                () => lines.LanguageColumn >= 0 && lines.LanguageColumn < columns.Count
                    ? columns[lines.LanguageColumn]
                    : toolLanguageLabel,
                v =>
                {
                    SpreadsheetMapping m = mapping.Clone();
                    int index = IndexOf(columns, v);
                    if (index < 0)
                    {
                        m.LanguageSource = SpreadsheetLanguageSource.ToolLanguage;
                        m.LanguageColumn = null;
                    }
                    else
                    {
                        m.LanguageSource = SpreadsheetLanguageSource.Column;
                        m.LanguageColumn = ColumnAt(lines, index);
                    }
                    save(m);
                },
                FieldTier.Basic,
                "Where each line's language comes from.\n\n" +
                toolLanguageLabel + ": " + toolLanguageTooltip + "\n" +
                "A column: each line's own language, written as a code such as en or el.",
                keyPrefix + "language");
        }

        private static void ColumnDropdown(string label, string tooltip, string key, SpreadsheetLines lines,
            IReadOnlyList<string> columns, int current, Action<SpreadsheetColumn> set)
        {
            const string none = "None Picked";
            var options = new List<string>(columns.Count + 1);
            if (current < 0) options.Add(none);
            options.AddRange(columns);
            FaceCueDrawers.DropdownField(label, options,
                () => current >= 0 && current < columns.Count ? columns[current] : none,
                v =>
                {
                    int index = IndexOf(columns, v);
                    if (index >= 0) set(ColumnAt(lines, index));
                },
                FieldTier.Basic, tooltip, key);
        }


        private static SpreadsheetColumn ColumnAt(SpreadsheetLines lines, int index)
        {
            if (lines.HeaderIndex >= 0)
            {
                string header = lines.Sheet.Rows[lines.HeaderIndex].Cell(index);
                if (!string.IsNullOrWhiteSpace(header)) return SpreadsheetColumn.ByHeader(header);
            }
            return SpreadsheetColumn.ByIndex(index);
        }

        private static int IndexOf(IReadOnlyList<string> list, string value)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i], value, StringComparison.Ordinal)) return i;
            }
            return -1;
        }

        private static void ToggleButton(Func<bool> getter, Action<bool> setter)
        {
            float h = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            float w = Mathf.Ceil(Mathf.Max(
                EditorStyles.label.CalcSize(new GUIContent("Change")).x,
                EditorStyles.label.CalcSize(new GUIContent("Hide")).x)) + 16f;
            FaceCueDrawers.ToggleButton(
                onLabel: "Hide", offLabel: "Change",
                getter: getter, setter: setter,
                width: w, height: h,
                verticalGutter: FaceCueDrawers.RowVerticalPadding);
        }
    }
}
#endif
