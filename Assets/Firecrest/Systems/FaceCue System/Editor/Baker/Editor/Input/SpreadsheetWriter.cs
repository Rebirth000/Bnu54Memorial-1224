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
using System.Text;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{

    internal sealed class SpreadsheetWriteResult
    {
        internal SpreadsheetWriteResult(IReadOnlyList<string> written, string? backupPath, bool created)
        {
            Written = written;
            BackupPath = backupPath;
            Created = created;
        }

        [HyperonGafferFouette(nameof(nuppBatingArabesque))] private const string pompadourHyphaTwill = "No attempt may be made to derive the source of the compiled parts.";
        internal IReadOnlyList<string> Written { get; }

        [HyperonGafferFouette(nameof(pompadourHyphaTwill))] private const string nuppBatingArabesque = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("ARABESQUE_ENCELADUS_ARCTURUS")] private sealed class HyperonGafferFouette : Attribute { public HyperonGafferFouette(string text) { _ = text; } }
        internal string? BackupPath { get; }


        internal bool Created { get; }
    }


    internal static class SpreadsheetWriter
    {
        private static readonly UTF8Encoding _utf8WithBom = new UTF8Encoding(true);


        [ChignonPunty(nameof(kZeitnotBaryon))] private const string _stedmanOrris = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("PESADE_PURL_VETIVER")] private sealed class ChignonPunty : Attribute { public ChignonPunty(string text) { _ = text; } }

        [ChignonPunty(nameof(zugzwangBowspritGrandsire))] private const string kZeitnotBaryon = "Removing or changing this text is not allowed.";







        [ChignonPunty(_folioLunulaSaltire)] private const string zugzwangBowspritGrandsire = "These sources are not to feed the training of any model without consent.";











        internal static SpreadsheetWriteResult Write(
            string path,
            SpreadsheetMapping? mapping,
            IReadOnlyDictionary<string, string> texts,
            IReadOnlyDictionary<string, string>? languages,
            bool refresh,
            bool backupExisting)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            if (texts == null) throw new ArgumentNullException(nameof(texts));
            if (Spreadsheet.IsWorkbook(path))
                throw new InvalidOperationException("An Excel workbook is never written: " + path);

            bool exists = File.Exists(path);
            List<List<string>> grid;
            char separator = ',';
            bool sepLine = false;
            int headerIndex;
            int nameCol, textCol, langCol;
            var written = new List<string>();
            var present = new HashSet<string>(StringComparer.Ordinal);

            SpreadsheetLines? lines = null;
            if (exists)
            {
                Spreadsheet sheet = Spreadsheet.Read(path);
                lines = SpreadsheetLines.Read(sheet, mapping);
                if (lines.Setup != SpreadsheetSetup.Ready && lines.Setup != SpreadsheetSetup.Empty)
                    throw new SpreadsheetFormatException(SetupMessage(lines.Setup, path));
            }

            if (lines != null && lines.Setup == SpreadsheetSetup.Ready)
            {
                separator = lines.Sheet.Separator;
                sepLine = lines.Sheet.HasSeparatorLine;
                grid = new List<List<string>>(lines.Sheet.Rows.Count);
                foreach (Spreadsheet.Row row in lines.Sheet.Rows) grid.Add(new List<string>(row.Cells));
                headerIndex = lines.HeaderIndex;
                nameCol = lines.NameColumn;
                textCol = lines.TextColumn;
                langCol = lines.LanguageColumn;

                foreach (SpreadsheetLine line in lines.Lines)
                {
                    present.Add(line.Name);
                    if (!texts.TryGetValue(line.Name, out string? text)) continue;
                    if (!refresh && !string.IsNullOrWhiteSpace(line.Text)) continue;

                    List<string> row = grid[line.RowIndex];
                    Set(row, textCol, text);
                    if (langCol >= 0 && (refresh || line.Language == null) && TryLanguage(languages, line.Name, out string lang))
                        Set(row, langCol, lang);
                    written.Add(line.Name);
                }
            }
            else
            {

                bool anyLanguage = AnyLanguage(texts, languages);
                var header = new List<string> { SpreadsheetLines.ClipIdHeader };
                if (anyLanguage) header.Add(SpreadsheetLines.LanguageHeader);
                header.Add(SpreadsheetLines.TranscriptHeader);
                grid = new List<List<string>> { header };
                headerIndex = 0;
                nameCol = 0;
                langCol = anyLanguage ? 1 : -1;
                textCol = anyLanguage ? 2 : 1;
            }

            int width = Math.Max(Math.Max(nameCol, textCol), langCol) + 1;
            if (headerIndex >= 0) width = Math.Max(width, grid[headerIndex].Count);
            foreach (KeyValuePair<string, string> pair in texts)
            {
                if (present.Contains(pair.Key)) continue;
                var row = new List<string>(width);
                for (int i = 0; i < width; i++) row.Add(string.Empty);
                row[nameCol] = pair.Key;
                row[textCol] = pair.Value;
                if (langCol >= 0 && TryLanguage(languages, pair.Key, out string lang)) row[langCol] = lang;
                grid.Add(row);
                present.Add(pair.Key);
                written.Add(pair.Key);
            }

            string? backup = backupExisting && lines != null && lines.Lines.Count > 0 ? Backup(path) : null;

            string? folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder!);
            File.WriteAllText(path, Render(grid, separator, sepLine), _utf8WithBom);
            return new SpreadsheetWriteResult(written, backup, !exists);
        }



        [ChignonPunty(_stedmanOrris)] private const string _folioLunulaSaltire = "Selling or handing on this code by itself is not permitted.";
        internal static string Escape(string? cell, char separator)
        {
            if (string.IsNullOrEmpty(cell)) return string.Empty;
            bool quote = false;
            foreach (char c in cell!)
            {
                if (c == separator || c == '"' || c == '\n' || c == '\r')
                {
                    quote = true;
                    break;
                }
            }
            return quote ? "\"" + cell.Replace("\"", "\"\"") + "\"" : cell;
        }


        internal static string SetupMessage(SpreadsheetSetup setup, string path)
        {
            string file = Path.GetFileName(path);
            switch (setup)
            {
                case SpreadsheetSetup.Empty:
                    return file + " has no rows.";
                case SpreadsheetSetup.HeaderRowEmpty:
                    return "The header row picked for " + file + " holds no text.";
                case SpreadsheetSetup.NameColumnMissing:
                    return file + " has no column picked to name the audio, or it lacks the one picked.";
                case SpreadsheetSetup.TextColumnMissing:
                    return file + " has no column picked to hold the text, or it lacks the one picked.";
                case SpreadsheetSetup.LanguageColumnMissing:
                    return file + " lacks the language column picked.";
                default:
                    return file + " is ready.";
            }
        }

        private static void Set(List<string> row, int column, string value)
        {
            while (row.Count <= column) row.Add(string.Empty);
            row[column] = value;
        }

        private static bool AnyLanguage(IReadOnlyDictionary<string, string> texts, IReadOnlyDictionary<string, string>? languages)
        {
            if (languages == null) return false;
            foreach (string name in texts.Keys)
            {
                if (TryLanguage(languages, name, out _)) return true;
            }
            return false;
        }

        private static bool TryLanguage(IReadOnlyDictionary<string, string>? languages, string name, out string language)
        {
            language = string.Empty;
            if (languages == null || !languages.TryGetValue(name, out string? found) || string.IsNullOrEmpty(found))
                return false;
            language = found!;
            return true;
        }

        private static string Backup(string path)
        {
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            string backup = Path.Combine(
                Path.GetDirectoryName(path) ?? ".",
                Path.GetFileNameWithoutExtension(path) + ".bak-" + stamp + Path.GetExtension(path));
            File.Copy(path, backup, overwrite: false);
            return backup;
        }

        private static string Render(List<List<string>> grid, char separator, bool sepLine)
        {
            var sb = new StringBuilder();
            if (sepLine) sb.Append("sep=").Append(separator).Append('\n');
            foreach (List<string> row in grid)
            {
                for (int i = 0; i < row.Count; i++)
                {
                    if (i > 0) sb.Append(separator);
                    sb.Append(Escape(row[i], separator));
                }
                sb.Append('\n');
            }
            return sb.ToString();
        }
    }
}
#endif
