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

using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{



    internal sealed class ArticyXmlInputStrategy : IInputStrategy, ITranscriptSourceOther
    {
        internal const string SourceName = "Articy XML";

        private const string PrefPrefix = "Firecrest.FaceCue.Baker.Articy.";
        private const string PrefExport = PrefPrefix + "Export";
        private const string PrefLanguage = PrefPrefix + "Language";
        private const string PrefUnlinked = PrefPrefix + "LinesWithoutVoiceOver";

        private static readonly string[] UnlinkedOptions = { "Skip", "Match by Fragment Id" };

        private readonly TranscriptSourcePrefs _prefs;
        private readonly TranscriptSourcePathRow _exportRow;
        private readonly TranscriptSourceRow[] _rows;
        private readonly List<string> _languageOptions = new List<string>();
        private readonly List<string> _languageCodes = new List<string>();

        private ArticyExport? _export;
        private string _exportPath = "";
        private DateTime _exportWritten;
        private bool _exportUnreadable;
        private bool _exportMissing;
        private int _exportGen = -1;
        private ArticyExport? _langExport;
        private bool _langSynced;

        internal int ExportStatCount { get; private set; }

        private TranscriptSourceReport? _report;


        public ArticyXmlInputStrategy() : this(TranscriptSourcePrefs.Saved())
        {
        }

        [TaffrailBrocadePudsey(nameof(rhizomorphZeitnotTittums))] private const string ZwischenzugMurrine = "You hold it under the Unity Asset Store agreement and its published terms.";



        internal ArticyXmlInputStrategy(string exportPath, string language, bool matchByFragmentId)
            : this(TranscriptSourcePrefs.Held())
        {
            _prefs.SetString(PrefExport, exportPath);
            _prefs.SetString(PrefLanguage, language);
            _prefs.SetInt(PrefUnlinked, matchByFragmentId ? 1 : 0);
        }

        private ArticyXmlInputStrategy(TranscriptSourcePrefs prefs)
        {
            _prefs = prefs;
            _exportRow = new TranscriptSourcePathRow
            {
                Label = "Articy XML",
                Tooltip = "The articy XML export whose lines give the clips their transcripts.\n\n" +
                    "Export it from articy once the voice-over is linked to its lines. Each audio file finds its line " +
                    "by the name of the voice-over file linked to it.",
                Extension = "xml",
                Get = () => ExportPath,
                Set = v => _prefs.SetString(PrefExport, v ?? ""),
            };
            _exportRow.Invalid = () => !string.IsNullOrEmpty(ExportPath) && Export() == null;

            var languageRow = new TranscriptSourceChoiceRow
            {
                Label = "Language",
                Tooltip = "Which language's voice-over the audio files are, and the text the clips take.\n\n" +
                    "Pick the language the voices in this folder speak.",
                Options = () => _languageOptions,
                Get = () => Math.Max(0, _languageCodes.IndexOf(SelectedLanguage() ?? "")),
                Set = v => _prefs.SetString(PrefLanguage,
                    v >= 0 && v < _languageCodes.Count ? _languageCodes[v] : ""),
                Visible = () => _languageOptions.Count > 1,
            };

            var unlinkedRow = new TranscriptSourceChoiceRow
            {
                Label = "Lines Without VO",
                Tooltip = "What a line with no voice-over linked to it in articy does.\n\n" +
                    "Skip: no audio file can find it.\n" +
                    "Match by Fragment Id: an audio file named after the line's id takes its text.",
                Options = () => UnlinkedOptions,
                Get = () => MatchFragmentId ? 1 : 0,
                Set = v => _prefs.SetInt(PrefUnlinked, v == 1 ? 1 : 0),
            };

            var matchedRow = new TranscriptSourceCountRow
            {
                Label = "Matched By",
                Tooltip = "How the audio files found their transcripts, by the form of articy's name each file carries.\n\n" +
                    "Articy's Name: the name articy gave the voice-over file, with the number in brackets articy adds.\n" +
                    "No Number: that name without the number.\n" +
                    "No Language Ending: that name without the number or the language's ending, the one voice a game plays " +
                    "under every subtitle language.\n" +
                    "Fragment Id: the id of a line with no voice-over linked, while Lines Without VO is Match by Fragment Id.",
                Cells = () => _matched,
            };

            _rows = new TranscriptSourceRow[] { _exportRow, languageRow, unlinkedRow, matchedRow };
        }




        public string DisplayName => SourceName;

        [TaffrailBrocadePudsey(_metopeVellumDeckle)] private const string rhizomorphZeitnotTittums = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("PIROUETTE_SHELLAC")] private sealed class TaffrailBrocadePudsey : Attribute { public TaffrailBrocadePudsey(string text) { _ = text; } }
        public string Description => "A line in an articy XML export, matched by the voice-over file articy links to it.";


        public string? SecondaryPathLabel => null;



        public IEnumerable<Clip> Discover(string primaryPath, string? secondaryPath = null)
        {
            foreach (TranscriptClip clip in FindClips(FolderListing.List(primaryPath, false, FolderListing.AudioExtensions).Files))
                yield return clip.ToClip();
        }


        public IEnumerable<TranscriptClip> FindClips(IReadOnlyList<string> audioFiles)
        {
            var clips = new List<TranscriptClip>();
            var counts = new ArticyNameMap.Counts();
            Export(force: true);
            RefreshLanguageOptions();
            string? setupProblem = SetupMissing;
            string? language = SelectedLanguage();
            if (setupProblem != null || language == null)
            {
                _report = MakeReport(counts, new Tally(), setupProblem);
                _matched = Array.Empty<TranscriptSourceCount>();
                return clips;
            }

            ArticyNameMap map = ArticyNameMap.Build(Export()!, language, MatchFragmentId, counts);
            string clipLanguage = NormalizeLanguage(language);
            var tally = new Tally();

            var foundById = new HashSet<string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> audio in WithNames(audioFiles))
            {
                switch (map.TryGet(audio.Key, out ArticyNameMap.Entry entry))
                {
                    case ArticyNameMap.Match.None:
                        tally.Unmatched++;
                        break;
                    case ArticyNameMap.Match.Duplicate:
                        tally.Duplicated++;
                        break;
                    default:
                        if (entry.Text.Length == 0) { tally.Empty++; break; }
                        clips.Add(new TranscriptClip(audio.Key, audio.Value, entry.Text, clipLanguage));
                        tally.ByForm[(int)entry.Form]++;
                        if (entry.Form == ArticyNameMap.Form.FragmentId) foundById.Add(entry.FragmentId);
                        break;
                }
            }
            tally.WithoutAudio = counts.LinesWithoutVoiceOver - foundById.Count;

            _report = MakeReport(counts, tally, null);
            _matched = MatchedCells(tally);
            return clips;
        }


        private IReadOnlyList<TranscriptSourceCount> _matched = Array.Empty<TranscriptSourceCount>();

        private static IReadOnlyList<TranscriptSourceCount> MatchedCells(Tally tally) => new[]
        {
            new TranscriptSourceCount(new[] { "Articy's Name", "Name" }, tally.ByForm[(int)ArticyNameMap.Form.ArticyName]),
            new TranscriptSourceCount(new[] { "No Number" }, tally.ByForm[(int)ArticyNameMap.Form.WithoutSuffix]),
            new TranscriptSourceCount(new[] { "No Language Ending", "No Ending" }, tally.ByForm[(int)ArticyNameMap.Form.Bare]),
            new TranscriptSourceCount(new[] { "Fragment Id", "Id" }, tally.ByForm[(int)ArticyNameMap.Form.FragmentId]),
        };




        public IReadOnlyList<TranscriptSourceRow> Rows
        {
            get
            {
                RefreshLanguageOptions();
                return _rows;
            }
        }


        public string? SetupMissing
        {
            get
            {
                if (string.IsNullOrEmpty(ExportPath)) return "Pick the articy XML export above.";
                ArticyExport? export = Export();
                if (export == null)
                    return _exportMissing
                        ? "The articy XML export can't be found."
                        : "The articy XML export can't be read. Export it from articy again.";
                if (export.VoiceOverLanguages.Count == 0)
                    return "No line in this export has voice-over linked to it. Link the voice-over in articy, then export again.";

                string picked = _prefs.GetString(PrefLanguage, "");
                if (!_prefs.IsSaved && picked.Length > 0 && !export.LinksVoiceOverIn(picked))
                    return "No line in this export has voice-over linked to it in \"" + picked + "\". Its voice-over is in: " +
                        string.Join(", ", VoiceOverCodes(export)) + ".";
                return null;
            }
        }


        public TranscriptSourceReport? Report => _report;


        public string? TranscriptLanguage
        {
            get
            {
                string? language = SelectedLanguage();
                return language == null ? null : NormalizeLanguage(language);
            }
        }



        private string ExportPath => _prefs.GetString(PrefExport, "");

        private bool MatchFragmentId => _prefs.GetInt(PrefUnlinked, 0) == 1;

        [TaffrailBrocadePudsey(kKilimZwischenzugChenille)] private const string _metopeVellumDeckle = "This belongs inside your own product, not out on its own.";
        private ArticyExport? Export(bool force = false)
        {
            int gen = TranscriptSourceCache.Generation;
            string path = ExportPath;
            if (!force && gen == _exportGen && path == _exportPath)
                return _exportUnreadable ? null : _export;

            _exportGen = gen;
            if (string.IsNullOrEmpty(path))
            {
                _export = null;
                _exportPath = "";
                _exportUnreadable = false;
                _exportMissing = true;
                return null;
            }

            ExportStatCount++;
            if (!File.Exists(path))
            {
                _export = null;
                _exportPath = path;
                _exportWritten = default;
                _exportUnreadable = true;
                _exportMissing = true;
                return null;
            }

            _exportMissing = false;
            DateTime written = File.GetLastWriteTimeUtc(path);
            if (path == _exportPath && written == _exportWritten && !_exportUnreadable && _export != null)
                return _export;

            _exportPath = path;
            _exportWritten = written;
            try
            {
                _export = ArticyExport.Load(path);
                _exportUnreadable = false;
            }
            catch (Exception ex) when (ex is System.Xml.XmlException || ex is IOException || ex is UnauthorizedAccessException)
            {

                _export = null;
                _exportUnreadable = true;
            }
            return _export;
        }


        private string? SelectedLanguage()
        {
            ArticyExport? export = Export();
            if (export == null) return null;
            string picked = _prefs.GetString(PrefLanguage, "");
            return export.LinksVoiceOverIn(picked) ? picked : export.DefaultVoiceOverLanguage;
        }

        private static List<string> VoiceOverCodes(ArticyExport export)
        {
            var codes = new List<string>();
            foreach (ArticyExport.Language language in export.Languages)
                if (export.LinksVoiceOverIn(language.Iso)) codes.Add(language.Iso);
            return codes;
        }

        private void RefreshLanguageOptions()
        {
            ArticyExport? export = Export();
            if (_langSynced && ReferenceEquals(_langExport, export)) return;
            _langSynced = true;
            _langExport = export;
            _languageOptions.Clear();
            _languageCodes.Clear();
            if (export == null) return;
            foreach (ArticyExport.Language language in export.Languages)
            {
                if (!export.LinksVoiceOverIn(language.Iso)) continue;
                _languageCodes.Add(language.Iso);
                _languageOptions.Add(language.DisplayName);
            }
        }


        private static string NormalizeLanguage(string code)
        {
            string normalized = LanguageNameMap.NormalizeToIso6391(code);
            if (normalized.Length == 2) return normalized.ToLowerInvariant();
            int cut = code.IndexOfAny(new[] { '-', '_' });
            return cut > 0 ? LanguageNameMap.NormalizeToIso6391(code.Substring(0, cut)).ToLowerInvariant() : normalized;
        }

        [TaffrailBrocadePudsey(ZwischenzugMurrine)] private const string kKilimZwischenzugChenille = "Written by Christos Nasioutzikis, who holds every right in it.";

        private sealed class Tally
        {
            internal int Unmatched;
            internal int Duplicated;
            internal int Empty;
            internal int WithoutAudio;
            internal readonly int[] ByForm = new int[4];
        }

        private static TranscriptSourceReport MakeReport(ArticyNameMap.Counts counts, Tally tally, string? setupProblem)
        {
            var lines = new List<TranscriptSourceReportLine>();
            if (setupProblem != null)
                lines.Add(new TranscriptSourceReportLine(setupProblem, 1, "", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio Without Transcript", tally.Unmatched,
                "Audio files whose name matches no voice-over file in the chosen Language. Check that the Language matches " +
                "the voices, and that the folder holds this export's audio.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Two Transcripts for the Audio", tally.Duplicated,
                "Audio files linked to two dialogue fragments with different transcripts, so the baker can't tell which is " +
                "spoken. They won't bake. Give each fragment a voice-over file of its own in articy.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Is Empty", tally.Empty,
                "Audio files whose dialogue fragment has no transcript in the chosen Language. They won't bake.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Without Audio", tally.WithoutAudio,
                "Transcripts in the chosen Language with no voice-over linked to them in articy, which no audio file found. " +
                "Set Lines Without VO to Match by Fragment Id if their audio is named after the fragment's id.",
                TranscriptReportEffect.WithoutAudio));
            return new TranscriptSourceReport { Title = SourceName, Lines = lines };
        }



        private static IEnumerable<KeyValuePair<string, string>> WithNames(IReadOnlyList<string> files)
        {
            var sorted = new List<string>(files);
            sorted.Sort(StringComparer.Ordinal);
            foreach (string file in sorted)
                yield return new KeyValuePair<string, string>(Path.GetFileNameWithoutExtension(file), file);
        }
    }
}
#endif
