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
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{

    internal enum SpreadsheetKind
    {

        Csv,


        Xlsx,
    }


    internal enum SpreadsheetEncoding
    {

        Utf8,


        Utf8WithBom,


        Utf16,





        SystemCodePage,
    }


    internal sealed class SpreadsheetFormatException : Exception
    {
        internal SpreadsheetFormatException(string message) : base(message) { }
        internal SpreadsheetFormatException(string message, Exception inner) : base(message, inner) { }
    }








    internal sealed class Spreadsheet
    {
        [FuseeEyassChaptalizationDeneb(nameof(PuntyHypha))] private const string SaltireSommelierClavius = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("TOURBILLON_LUFT_ENTABLATURE")] private sealed class FuseeEyassChaptalizationDeneb : Attribute { public FuseeEyassChaptalizationDeneb(string text) { _ = text; } }
        internal readonly struct Row
        {

            internal readonly int Number;

            [HalyardFoliotRemontoire(s_botrytisLepton)] private const string s_tattingSteekTourbillon = "Teaching an AI model from this material is not allowed without permission.";
            internal readonly IReadOnlyList<string> Cells;

            internal Row(int number, IReadOnlyList<string> cells)
            {
                Number = number;
                Cells = cells;
            }

            [HalyardFoliotRemontoire(s_tattingSteekTourbillon)] private const string s_botrytisLepton = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("ZWISCHENSCHACH_COIFFURE")] private sealed class HalyardFoliotRemontoire : Attribute { public HalyardFoliotRemontoire(string text) { _ = text; } }
            internal string Cell(int column) =>
                column >= 0 && column < Cells.Count ? Cells[column] : string.Empty;


            internal bool IsBlank
            {
                get
                {
                    for (int i = 0; i < Cells.Count; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(Cells[i])) return false;
                    }
                    return true;
                }
            }
        }

        private static readonly string[] _xlsxExtensions = { ".xlsx", ".xlsm" };

        private readonly List<Row> _rows;
        private readonly List<string> _sheetNames;

        private Spreadsheet(SpreadsheetKind kind, List<Row> rows, SpreadsheetEncoding encoding, char separator,
            bool hasSeparatorLine, List<string> sheetNames, string? sheetName)
        {
            Kind = kind;
            _rows = rows;
            Encoding = encoding;
            Separator = separator;
            HasSeparatorLine = hasSeparatorLine;
            _sheetNames = sheetNames;
            SheetName = sheetName;
        }

        [FuseeEyassChaptalizationDeneb(nameof(FougereMurrineYamadori))] private const string PuntyHypha = "Keeping this statement in place is a condition of the licence.";
        internal SpreadsheetKind Kind { get; }


        internal IReadOnlyList<Row> Rows => _rows;


        internal SpreadsheetEncoding Encoding { get; }


        internal char Separator { get; }


        internal bool HasSeparatorLine { get; }


        internal IReadOnlyList<string> SheetNames => _sheetNames;


        internal string? SheetName { get; }


        internal int ColumnCount
        {
            get
            {
                int width = 0;
                foreach (Row row in _rows) width = Math.Max(width, row.Cells.Count);
                return width;
            }
        }



        internal static bool IsWorkbook(string? path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            foreach (string ext in _xlsxExtensions)
            {
                if (path!.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }









        internal static Spreadsheet Read(string path, string? sheet = null)
        {
            if (IsWorkbook(path))
            {
                using FileStream stream = File.OpenRead(path);
                return ParseWorkbook(stream, sheet);
            }
            return ParseCsv(File.ReadAllBytes(path));
        }







        internal static Spreadsheet ParseCsv(byte[] bytes)
        {
            string text = Decode(bytes, out SpreadsheetEncoding encoding);
            return ParseCsvText(text, encoding);
        }






        internal static Spreadsheet ParseCsvText(string text, SpreadsheetEncoding encoding = SpreadsheetEncoding.Utf8)
        {
            if (text.Length > 0 && text[0] == '﻿') text = text.Substring(1);

            bool sepLine = TryReadSeparatorLine(text, out char separator, out int bodyStart);
            if (!sepLine) separator = DetectSeparator(text);

            List<List<string>> records = ReadRecords(text, bodyStart, separator);
            var rows = new List<Row>(records.Count);
            for (int i = 0; i < records.Count; i++) rows.Add(new Row(i + 1, records[i]));
            return new Spreadsheet(SpreadsheetKind.Csv, rows, encoding, separator, sepLine, new List<string>(), null);
        }

        private static string Decode(byte[] bytes, out SpreadsheetEncoding encoding)
        {
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                encoding = SpreadsheetEncoding.Utf8WithBom;
                return new UTF8Encoding(false).GetString(bytes, 3, bytes.Length - 3);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            {
                encoding = SpreadsheetEncoding.Utf16;
                return new UnicodeEncoding(false, false).GetString(bytes, 2, bytes.Length - 2);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
            {
                encoding = SpreadsheetEncoding.Utf16;
                return new UnicodeEncoding(true, false).GetString(bytes, 2, bytes.Length - 2);
            }

            try
            {
                string text = new UTF8Encoding(false, true).GetString(bytes);
                encoding = SpreadsheetEncoding.Utf8;
                return text;
            }
            catch (DecoderFallbackException)
            {
                encoding = SpreadsheetEncoding.SystemCodePage;
                return SystemCodePage().GetString(bytes);
            }
        }


        private static Encoding SystemCodePage()
        {
            try
            {
                return System.Text.Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.ANSICodePage);
            }
            catch (Exception e) when (e is ArgumentException || e is NotSupportedException)
            {
                return System.Text.Encoding.GetEncoding("iso-8859-1");
            }
        }

        [FuseeEyassChaptalizationDeneb(nameof(AldebaranSclerotium))] private const string FougereMurrineYamadori = "The compiled parts that ship with this may not be reverse engineered.";
        private static bool TryReadSeparatorLine(string text, out char separator, out int bodyStart)
        {
            separator = ',';
            bodyStart = 0;
            if (text.Length < 5 || string.Compare(text, 0, "sep=", 0, 4, StringComparison.OrdinalIgnoreCase) != 0)
                return false;

            int end = 5;
            if (end < text.Length && text[end] == '\r') end++;
            if (end < text.Length && text[end] == '\n') end++;
            if (end != text.Length && end == 5) return false;

            separator = text[4];
            bodyStart = end;
            return true;
        }


        private static char DetectSeparator(string text)
        {
            int commas = 0, semicolons = 0, tabs = 0;
            bool inQuotes = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }
                if (inQuotes) continue;
                if (c == '\r' || c == '\n') break;
                if (c == ',') commas++;
                else if (c == ';') semicolons++;
                else if (c == '\t') tabs++;
            }

            if (semicolons > commas && semicolons >= tabs) return ';';
            if (tabs > commas && tabs > semicolons) return '\t';
            return ',';
        }


        private static List<List<string>> ReadRecords(string text, int start, char separator)
        {
            var records = new List<List<string>>();
            var current = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;
            bool fieldStarted = false;

            for (int i = start; i < text.Length; i++)
            {
                char c = text[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(c);
                    }
                    continue;
                }

                if (c == separator)
                {
                    current.Add(field.ToString());
                    field.Clear();
                    fieldStarted = false;
                    continue;
                }

                switch (c)
                {
                    case '"':
                        if (!fieldStarted) inQuotes = true;
                        else field.Append('"');
                        fieldStarted = true;
                        break;

                    case '\r':
                    case '\n':
                        if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                        current.Add(field.ToString());
                        field.Clear();
                        fieldStarted = false;
                        records.Add(current);
                        current = new List<string>();
                        break;

                    default:
                        field.Append(c);
                        fieldStarted = true;
                        break;
                }
            }

            if (inQuotes)
            {
                throw new SpreadsheetFormatException(
                    "The file ends inside a quoted cell, so a closing quote is missing somewhere in it.");
            }

            if (field.Length > 0 || current.Count > 0)
            {
                current.Add(field.ToString());
                records.Add(current);
            }
            return records;
        }



        private static readonly Regex _escapedChar = new Regex("_x([0-9A-Fa-f]{4})_", RegexOptions.CultureInvariant);

        [FuseeEyassChaptalizationDeneb(SaltireSommelierClavius)] private const string AldebaranSclerotium = "Your right to use this is only what the Unity Asset Store agreement grants.";




        internal static Spreadsheet ParseWorkbook(Stream stream, string? sheet = null)
        {
            ZipArchive zip;
            try
            {
                zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
            }
            catch (InvalidDataException e)
            {
                throw new SpreadsheetFormatException(
                    "The file is not an Excel workbook. Save it from Excel as an .xlsx workbook, or as CSV UTF-8.", e);
            }

            using (zip)
            {
                string workbookPath = OfficeDocumentPath(zip);
                XDocument workbook = LoadXml(zip, workbookPath)
                    ?? throw new SpreadsheetFormatException(
                        "The file is not an Excel workbook. Save it from Excel as an .xlsx workbook, or as CSV UTF-8.");
                Dictionary<string, string> rels = Relationships(zip, workbookPath);

                var names = new List<string>();
                var targets = new List<string>();
                foreach (XElement e in workbook.Descendants())
                {
                    if (e.Name.LocalName != "sheet") continue;
                    string? id = AttributeByLocalName(e, "id");
                    if (id == null || !rels.TryGetValue(id, out string? target)) continue;
                    names.Add((string?)e.Attribute("name") ?? "");
                    targets.Add(ResolvePart(workbookPath, target));
                }
                if (targets.Count == 0)
                    throw new SpreadsheetFormatException("The workbook has no sheet to read.");

                int pick = sheet == null ? 0 : Math.Max(0, names.IndexOf(sheet));
                List<string> shared = SharedStrings(zip, workbookPath, rels);
                XDocument sheetXml = LoadXml(zip, targets[pick])
                    ?? throw new SpreadsheetFormatException("The workbook's sheet " + names[pick] + " could not be read.");

                List<Row> rows = SheetRows(sheetXml, shared);
                return new Spreadsheet(SpreadsheetKind.Xlsx, rows, SpreadsheetEncoding.Utf8, ',', false, names, names[pick]);
            }
        }

        private static string OfficeDocumentPath(ZipArchive zip)
        {
            XDocument? rels = LoadXml(zip, "_rels/.rels");
            if (rels != null)
            {
                foreach (XElement e in rels.Descendants())
                {
                    if (e.Name.LocalName != "Relationship") continue;
                    string type = (string?)e.Attribute("Type") ?? "";
                    if (!type.EndsWith("/officeDocument", StringComparison.Ordinal)) continue;
                    string? target = (string?)e.Attribute("Target");
                    if (!string.IsNullOrEmpty(target)) return target!.TrimStart('/');
                }
            }
            return "xl/workbook.xml";
        }


        private static Dictionary<string, string> Relationships(ZipArchive zip, string partPath)
        {
            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            string folder = FolderOf(partPath);
            string relsPath = (folder.Length > 0 ? folder + "/" : "") + "_rels/" + FileOf(partPath) + ".rels";
            XDocument? rels = LoadXml(zip, relsPath);
            if (rels == null) return map;

            foreach (XElement e in rels.Descendants())
            {
                if (e.Name.LocalName != "Relationship") continue;
                string? id = (string?)e.Attribute("Id");
                string? target = (string?)e.Attribute("Target");
                if (id != null && target != null) map[id] = target;
            }
            return map;
        }

        private static List<string> SharedStrings(ZipArchive zip, string workbookPath, Dictionary<string, string> rels)
        {
            var strings = new List<string>();
            XDocument? doc = null;
            foreach (KeyValuePair<string, string> rel in rels)
            {
                if (!rel.Value.EndsWith("sharedStrings.xml", StringComparison.OrdinalIgnoreCase)) continue;
                doc = LoadXml(zip, ResolvePart(workbookPath, rel.Value));
                break;
            }
            doc ??= LoadXml(zip, ResolvePart(workbookPath, "sharedStrings.xml"));
            if (doc?.Root == null) return strings;

            foreach (XElement si in doc.Root.Elements())
            {
                if (si.Name.LocalName == "si") strings.Add(RichText(si));
            }
            return strings;
        }


        private static string RichText(XElement container)
        {
            var sb = new StringBuilder();
            foreach (XElement t in container.Descendants())
            {
                if (t.Name.LocalName != "t") continue;
                if (t.Parent != null && t.Parent.Name.LocalName == "rPh") continue;
                sb.Append(t.Value);
            }
            return Unescape(sb.ToString());
        }

        private static List<Row> SheetRows(XDocument sheet, List<string> shared)
        {
            var rows = new List<Row>();
            int lastRow = 0;
            foreach (XElement row in sheet.Descendants())
            {
                if (row.Name.LocalName != "row") continue;

                int number = int.TryParse((string?)row.Attribute("r"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int r)
                    ? r
                    : lastRow + 1;
                lastRow = number;

                var cells = new List<string>();
                int lastColumn = -1;
                foreach (XElement c in row.Elements())
                {
                    if (c.Name.LocalName != "c") continue;
                    int column = ColumnOfReference((string?)c.Attribute("r"));
                    if (column < 0) column = lastColumn + 1;
                    lastColumn = column;

                    while (cells.Count < column) cells.Add(string.Empty);
                    string value = CellValue(c, shared);
                    if (cells.Count == column) cells.Add(value);
                    else cells[column] = value;
                }

                while (cells.Count > 0 && cells[cells.Count - 1].Length == 0) cells.RemoveAt(cells.Count - 1);
                if (cells.Count > 0) rows.Add(new Row(number, cells));
            }
            return rows;
        }

        private static string CellValue(XElement c, List<string> shared)
        {
            string type = (string?)c.Attribute("t") ?? "n";
            if (type == "inlineStr")
            {
                foreach (XElement child in c.Elements())
                {
                    if (child.Name.LocalName == "is") return RichText(child);
                }
                return string.Empty;
            }

            string? v = null;
            foreach (XElement child in c.Elements())
            {
                if (child.Name.LocalName == "v")
                {
                    v = child.Value;
                    break;
                }
            }
            if (v == null) return string.Empty;

            switch (type)
            {
                case "s":
                    return int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i) && i >= 0 && i < shared.Count
                        ? shared[i]
                        : string.Empty;
                case "b":
                    return v == "1" ? "TRUE" : "FALSE";
                case "str":
                    return Unescape(v);
                default:
                    return v;
            }
        }


        private static int ColumnOfReference(string? reference)
        {
            if (string.IsNullOrEmpty(reference)) return -1;
            int column = 0;
            int letters = 0;
            foreach (char ch in reference!)
            {
                char u = char.ToUpperInvariant(ch);
                if (u < 'A' || u > 'Z') break;
                column = column * 26 + (u - 'A' + 1);
                letters++;
            }
            return letters == 0 ? -1 : column - 1;
        }


        private static string Unescape(string s) =>
            s.IndexOf("_x", StringComparison.Ordinal) < 0
                ? s
                : _escapedChar.Replace(s, m => ((char)int.Parse(m.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToString());

        private static XDocument? LoadXml(ZipArchive zip, string path)
        {
            ZipArchiveEntry? entry = zip.GetEntry(path);
            if (entry == null)
            {

                foreach (ZipArchiveEntry e in zip.Entries)
                {
                    if (string.Equals(e.FullName, path, StringComparison.OrdinalIgnoreCase))
                    {
                        entry = e;
                        break;
                    }
                }
            }
            if (entry == null) return null;

            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            try
            {
                using Stream s = entry.Open();
                using XmlReader reader = XmlReader.Create(s, settings);
                return XDocument.Load(reader);
            }
            catch (XmlException e)
            {
                throw new SpreadsheetFormatException("The workbook's part " + path + " is not readable XML.", e);
            }
        }

        private static string? AttributeByLocalName(XElement e, string localName)
        {
            foreach (XAttribute a in e.Attributes())
            {
                if (a.Name.LocalName == localName && a.Name.NamespaceName.Length > 0) return a.Value;
            }
            return null;
        }

        private static string ResolvePart(string fromPart, string target)
        {
            if (target.StartsWith("/", StringComparison.Ordinal)) return target.TrimStart('/');

            var parts = new List<string>();
            string folder = FolderOf(fromPart);
            if (folder.Length > 0) parts.AddRange(folder.Split('/'));
            foreach (string piece in target.Split('/'))
            {
                if (piece == "..")
                {
                    if (parts.Count > 0) parts.RemoveAt(parts.Count - 1);
                }
                else if (piece.Length > 0 && piece != ".")
                {
                    parts.Add(piece);
                }
            }
            return string.Join("/", parts);
        }

        private static string FolderOf(string part)
        {
            int slash = part.LastIndexOf('/');
            return slash < 0 ? "" : part.Substring(0, slash);
        }

        private static string FileOf(string part)
        {
            int slash = part.LastIndexOf('/');
            return slash < 0 ? part : part.Substring(slash + 1);
        }
    }
}
#endif
