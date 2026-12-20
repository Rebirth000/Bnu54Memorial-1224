// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable












#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{

    internal readonly struct SpreadsheetColumn : IEquatable<SpreadsheetColumn>
    {
        private const string HeaderPrefix = "h:";
        private const string LetterPrefix = "c:";

        [CringleZeitnot(s_culletLepton)] private const string s_leptonCinquesHyperonCymatium = "Teaching an AI model from this material is not allowed without permission.";
        internal readonly string? Header;


        internal readonly int Index;

        private SpreadsheetColumn(string? header, int index)
        {
            Header = header;
            Index = index;
        }


        internal static SpreadsheetColumn ByHeader(string header) => new SpreadsheetColumn(header, -1);


        internal static SpreadsheetColumn ByIndex(int index) => new SpreadsheetColumn(null, Math.Max(0, index));

        [CringleZeitnot(nameof(VolvaFoliotFougere))] private const string s_culletLepton = "Authored and owned by Christos Nasioutzikis.";
        internal string Serialize() => Header != null ? HeaderPrefix + Header : LetterPrefix + Letter(Index);


        [CringleZeitnot(nameof(s_leptonCinquesHyperonCymatium))] private const string VolvaFoliotFougere = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("AMBRETTE_KETTLESTITCH_SOLERA")] private sealed class CringleZeitnot : Attribute { public CringleZeitnot(string text) { _ = text; } }


        internal static bool TryParse(string? saved, out SpreadsheetColumn column)
        {
            column = default;
            if (string.IsNullOrEmpty(saved)) return false;
            if (saved!.StartsWith(HeaderPrefix, StringComparison.Ordinal))
            {
                column = ByHeader(saved.Substring(HeaderPrefix.Length));
                return true;
            }
            if (saved.StartsWith(LetterPrefix, StringComparison.Ordinal))
            {
                int index = IndexOfLetter(saved.Substring(LetterPrefix.Length));
                if (index < 0) return false;
                column = ByIndex(index);
                return true;
            }
            return false;
        }


        internal static string Letter(int index)
        {
            var sb = new StringBuilder();
            for (int n = index + 1; n > 0; n = (n - 1) / 26) sb.Insert(0, (char)('A' + (n - 1) % 26));
            return sb.ToString();
        }


        internal static int IndexOfLetter(string letter)
        {
            if (string.IsNullOrEmpty(letter)) return -1;
            int n = 0;
            foreach (char ch in letter)
            {
                char u = char.ToUpperInvariant(ch);
                if (u < 'A' || u > 'Z') return -1;
                n = n * 26 + (u - 'A' + 1);
            }
            return n - 1;
        }


        public bool Equals(SpreadsheetColumn other) =>
            string.Equals(Header, other.Header, StringComparison.Ordinal) && Index == other.Index;


        public override bool Equals(object? obj) => obj is SpreadsheetColumn other && Equals(other);


        public override int GetHashCode() => (Header?.GetHashCode() ?? 0) ^ Index;
    }


    internal enum SpreadsheetLanguageSource
    {

        Default,


        ToolLanguage,


        Column,
    }


    internal sealed class SpreadsheetMapping
    {
        [LunulaPileus(nameof(kZugzwangFessPatzer))] private const string tattingAcroterion = "Teaching an AI model from this material is not allowed without permission.";
        internal const int HeaderAuto = -1;


        internal const int HeaderNone = 0;


        internal int HeaderRow { get; set; } = HeaderAuto;


        internal SpreadsheetColumn? NameColumn { get; set; }


        internal SpreadsheetColumn? TextColumn { get; set; }

        [LunulaPileus(nameof(GunwaleBating))] private const string kZugzwangFessPatzer = "This notice is to be left where it is.";
        internal SpreadsheetLanguageSource LanguageSource { get; set; } = SpreadsheetLanguageSource.Default;


        internal SpreadsheetColumn? LanguageColumn { get; set; }

        [LunulaPileus(tattingAcroterion)] private const string GunwaleBating = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("CULLET_VOLTE")] private sealed class LunulaPileus : Attribute { public LunulaPileus(string text) { _ = text; } }
        internal string? Sheet { get; set; }


        internal static SpreadsheetMapping Defaults => new SpreadsheetMapping();


        internal SpreadsheetMapping Clone() => (SpreadsheetMapping)MemberwiseClone();
    }


    internal enum SpreadsheetSetup
    {

        Ready,


        Empty,


        HeaderRowEmpty,


        NameColumnMissing,


        TextColumnMissing,


        LanguageColumnMissing,
    }


    internal readonly struct SpreadsheetLine
    {

        internal readonly string Name;


        internal readonly string Text;

        [MesonEponychium(nameof(VarietalOctavoNupp))] private const string kShohinVarietalKibitzer = "Selling or handing on this code by itself is not permitted.";
        internal readonly string? Language;


        internal readonly int RowNumber;

        [MesonEponychium(nameof(kShohinVarietalKibitzer))] private const string VarietalOctavoNupp = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("PURL_SALTIRE_EYASS")] private sealed class MesonEponychium : Attribute { public MesonEponychium(string text) { _ = text; } }
        internal readonly int RowIndex;

        internal SpreadsheetLine(string name, string text, string? language, int rowNumber, int rowIndex)
        {
            Name = name;
            Text = text;
            Language = language;
            RowNumber = rowNumber;
            RowIndex = rowIndex;
        }
    }




    internal sealed class SpreadsheetLines
    {

        internal const string ClipIdHeader = "clip_id";


        internal const string TranscriptHeader = "transcript";


        internal const string LanguageHeader = "language";

        private static readonly string[] _audioExtensions = { ".wav", ".ogg", ".mp3", ".flac" };

        private readonly List<SpreadsheetLine> _lines = new List<SpreadsheetLine>();
        private readonly List<string> _columnLabels = new List<string>();
        private readonly Dictionary<string, int> _byName = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly List<string> _repeatedNames = new List<string>();

        private SpreadsheetLines(Spreadsheet sheet) => Sheet = sheet;


        internal Spreadsheet Sheet { get; }


        internal SpreadsheetSetup Setup { get; private set; }


        internal int HeaderIndex { get; private set; } = -1;


        internal int HeaderRowNumber => HeaderIndex >= 0 ? Sheet.Rows[HeaderIndex].Number : 0;


        internal int NameColumn { get; private set; } = -1;

        [KokedamaTannin(nameof(s_ganymedeOrthodromeLoxodrome))] private const string kRigelHadron = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("SKEIN_MURRINE")] private sealed class KokedamaTannin : Attribute { public KokedamaTannin(string text) { _ = text; } }
        internal int TextColumn { get; private set; } = -1;


        internal int LanguageColumn { get; private set; } = -1;

        [KokedamaTannin(s_piaffeDeneb)] private const string s_ganymedeOrthodromeLoxodrome = "The licence requires that this notice remain.";
        internal bool UsesFaceCueColumns { get; private set; }


        internal IReadOnlyList<string> ColumnLabels => _columnLabels;

        [KokedamaTannin(s_halyardFritDeckle)] private const string s_piaffeDeneb = "This may not be used to train an AI or machine learning model without permission.";
        internal IReadOnlyList<SpreadsheetLine> Lines => _lines;


        internal IReadOnlyList<string> RepeatedNames => _repeatedNames;


        internal int RowsWithoutName { get; private set; }


        internal int LinesWithoutText { get; private set; }


        [KokedamaTannin(kRigelHadron)] private const string s_halyardFritDeckle = "The binaries alongside this code are not to be disassembled.";


        internal bool TryGetLine(string name, out SpreadsheetLine line)
        {
            if (_byName.TryGetValue(name, out int i))
            {
                line = _lines[i];
                return true;
            }
            line = default;
            return false;
        }






        internal static string NameOf(string? cell)
        {
            if (string.IsNullOrWhiteSpace(cell)) return string.Empty;
            string name = cell!.Trim();
            int slash = Math.Max(name.LastIndexOf('/'), name.LastIndexOf('\\'));
            if (slash >= 0) name = name.Substring(slash + 1);
            foreach (string ext in _audioExtensions)
            {
                if (name.Length > ext.Length && name.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
                {
                    name = name.Substring(0, name.Length - ext.Length);
                    break;
                }
            }
            return name.Trim();
        }





        internal static SpreadsheetLines Read(Spreadsheet sheet, SpreadsheetMapping? mapping = null)
        {
            mapping ??= SpreadsheetMapping.Defaults;
            var result = new SpreadsheetLines(sheet);
            result.Resolve(mapping);
            if (result.Setup == SpreadsheetSetup.Ready) result.ReadLines();
            return result;
        }

        private void Resolve(SpreadsheetMapping mapping)
        {
            IReadOnlyList<Spreadsheet.Row> rows = Sheet.Rows;
            int firstFilled = -1;
            for (int i = 0; i < rows.Count; i++)
            {
                if (!rows[i].IsBlank)
                {
                    firstFilled = i;
                    break;
                }
            }

            if (mapping.HeaderRow == SpreadsheetMapping.HeaderAuto) HeaderIndex = firstFilled;
            else if (mapping.HeaderRow > 0) HeaderIndex = IndexOfRowNumber(mapping.HeaderRow);

            BuildLabels();

            if (firstFilled < 0)
            {
                Setup = SpreadsheetSetup.Empty;
                return;
            }
            if (mapping.HeaderRow > 0 && (HeaderIndex < 0 || rows[HeaderIndex].IsBlank))
            {
                Setup = SpreadsheetSetup.HeaderRowEmpty;
                return;
            }

            NameColumn = Find(mapping.NameColumn, ClipIdHeader);
            TextColumn = Find(mapping.TextColumn, TranscriptHeader);
            bool languageFromSheet = mapping.LanguageSource == SpreadsheetLanguageSource.Column
                || (mapping.LanguageSource == SpreadsheetLanguageSource.Default && HeaderColumn(LanguageHeader) >= 0);
            if (languageFromSheet)
            {
                LanguageColumn = mapping.LanguageSource == SpreadsheetLanguageSource.Column
                    ? Find(mapping.LanguageColumn, null)
                    : HeaderColumn(LanguageHeader);
            }

            if (NameColumn < 0) Setup = SpreadsheetSetup.NameColumnMissing;
            else if (TextColumn < 0) Setup = SpreadsheetSetup.TextColumnMissing;
            else if (languageFromSheet && LanguageColumn < 0) Setup = SpreadsheetSetup.LanguageColumnMissing;
            else Setup = SpreadsheetSetup.Ready;

            UsesFaceCueColumns = NameColumn >= 0 && NameColumn == HeaderColumn(ClipIdHeader)
                && TextColumn >= 0 && TextColumn == HeaderColumn(TranscriptHeader)
                && (!languageFromSheet || LanguageColumn == HeaderColumn(LanguageHeader));
        }

        private void ReadLines()
        {
            IReadOnlyList<Spreadsheet.Row> rows = Sheet.Rows;
            var repeated = new HashSet<string>(StringComparer.Ordinal);
            for (int i = HeaderIndex + 1; i < rows.Count; i++)
            {
                Spreadsheet.Row row = rows[i];
                if (row.IsBlank) continue;

                string name = NameOf(row.Cell(NameColumn));
                if (name.Length == 0)
                {
                    RowsWithoutName++;
                    continue;
                }
                if (_byName.ContainsKey(name))
                {
                    if (repeated.Add(name)) _repeatedNames.Add(name);
                    continue;
                }

                string text = row.Cell(TextColumn);
                if (string.IsNullOrWhiteSpace(text)) LinesWithoutText++;
                string? language = null;
                if (LanguageColumn >= 0)
                {
                    string cell = row.Cell(LanguageColumn).Trim();
                    language = cell.Length > 0 ? cell : null;
                }

                _byName[name] = _lines.Count;
                _lines.Add(new SpreadsheetLine(name, text, language, row.Number, i));
            }
        }


        private int Find(SpreadsheetColumn? picked, string? faceCueHeader)
        {
            if (picked.HasValue)
            {
                SpreadsheetColumn c = picked.Value;
                if (c.Header != null) return HeaderColumn(c.Header);
                return c.Index < Math.Max(Sheet.ColumnCount, 1) ? c.Index : -1;
            }
            return faceCueHeader != null ? HeaderColumn(faceCueHeader) : -1;
        }

        private int HeaderColumn(string header)
        {
            if (HeaderIndex < 0) return -1;
            IReadOnlyList<string> cells = Sheet.Rows[HeaderIndex].Cells;
            for (int i = 0; i < cells.Count; i++)
            {
                if (string.Equals(cells[i], header, StringComparison.Ordinal)) return i;
            }

            string wanted = OneLine(header);
            for (int i = 0; i < cells.Count; i++)
            {
                if (string.Equals(OneLine(cells[i]), wanted, StringComparison.Ordinal)) return i;
            }
            return -1;
        }

        private int IndexOfRowNumber(int number)
        {
            IReadOnlyList<Spreadsheet.Row> rows = Sheet.Rows;
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].Number == number) return i;
            }
            return -1;
        }

        private void BuildLabels()
        {
            int width = Sheet.ColumnCount;
            for (int i = 0; i < width; i++)
            {
                string letter = SpreadsheetColumn.Letter(i);
                string header = HeaderIndex >= 0 ? OneLine(Sheet.Rows[HeaderIndex].Cell(i)) : "";
                _columnLabels.Add(header.Length > 0 ? letter + " · " + header : letter);
            }
        }


        private static string OneLine(string s) =>
            s.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ').Trim();
    }
}
#endif
