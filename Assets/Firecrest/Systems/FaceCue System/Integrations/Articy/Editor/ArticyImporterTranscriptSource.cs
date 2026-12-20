// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable










#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{

    internal sealed class ArticyImporterTranscriptSource : IInputStrategy, ITranscriptSourceOther
    {
        internal const string SourceName = "Articy Importer";

        private const string PrefLanguage = "Firecrest.FaceCue.Baker.ArticyImporter.Language";

        private readonly TranscriptSourcePrefs _prefs;
        private readonly TranscriptSourceRow[] _rows;
        private readonly ArticyImporterRead _read = new ArticyImporterRead();
        private readonly List<ArticyImporterLink> _links = new List<ArticyImporterLink>();
        private int _languagesGen = -1;

        private TranscriptSourceReport? _report;


        public ArticyImporterTranscriptSource() : this(TranscriptSourcePrefs.Saved())
        {
        }



        internal ArticyImporterTranscriptSource(string language) : this(TranscriptSourcePrefs.Held())
        {
            _prefs.SetString(PrefLanguage, language ?? "");
        }

        private ArticyImporterTranscriptSource(TranscriptSourcePrefs prefs)
        {
            _prefs = prefs;
            var languageRow = new TranscriptSourceChoiceRow
            {
                Label = "Language",
                Tooltip = "Which articy language the voices in this folder speak. Each clip takes its line's text in that " +
                    "language, and audio linked only by another language's lines is left out.",
                Options = () => _read.LanguageLabels,
                Get = () => Math.Max(0, IndexOf(_read.Languages, CurrentLanguage())),
                Set = v => _prefs.SetString(PrefLanguage, v >= 0 && v < _read.Languages.Count ? _read.Languages[v] : ""),
                Warning = PackagesWarning,
                Visible = () => _read.Languages.Count > 1 || _read.PackagesNotRead > 0,
            };
            _rows = new TranscriptSourceRow[] { languageRow };
        }




        public string DisplayName => SourceName;


        public string Description => "A line articy:draft's importer brought into Unity, matched by the voice-over file articy links to it.";


        public string? SecondaryPathLabel => null;



        public IEnumerable<Clip> Discover(string primaryPath, string? secondaryPath = null)
        {
            IReadOnlyList<string> files = string.IsNullOrEmpty(primaryPath) || !Directory.Exists(primaryPath)
                ? Array.Empty<string>()
                : FolderListing.List(primaryPath, false, FolderListing.AudioExtensions).Files;
            foreach (TranscriptClip clip in FindClips(files)) yield return clip.ToClip();
        }


        public IEnumerable<TranscriptClip> FindClips(IReadOnlyList<string> audioFiles)
        {
            var clips = new List<TranscriptClip>();
            var tally = new Tally();
            Stopwatch timer = Stopwatch.StartNew();
            _read.CollectLinks(_links);
            _languagesGen = TranscriptSourceCache.Generation;

            string? problem = Problem();
            if (problem != null)
            {
                _report = MakeReport(tally, problem);
                return clips;
            }

            var map = new ArticyImporterLineMap(_links, CurrentLanguage());
            string? language = TranscriptLanguage;
            var handed = new HashSet<string>(StringComparer.Ordinal);
            foreach (string file in Sorted(audioFiles))
            {
                string? guid = GuidOf(file);
                if (guid != null) handed.Add(guid);
                ArticyImporterLineMap.Match match = map.TryGet(guid, out ArticyImporterLineMap.Line line);
                tally.Count(match);
                if (match != ArticyImporterLineMap.Match.Found) continue;
                clips.Add(new TranscriptClip(file, line.Text, language));
                if (line.FilledIn) tally.FilledIn++;
                if (line.Unresolved) tally.Unresolved++;
                if (line.FilledIn || line.Unresolved) tally.MayDiffer++;
                if (line.SharesName) tally.SharesName++;
            }
            tally.WithoutAudio = map.CountTranscriptsWithoutAudio(handed);
            tally.AudioMissing = map.LinkedAudioMissing;

            LastSearchMilliseconds = timer.Elapsed.TotalMilliseconds;
            _report = MakeReport(tally, null);
            return clips;
        }


        internal double LastSearchMilliseconds { get; private set; }


        internal int WalkCount => _read.WalkCount;

        private sealed class Tally
        {
            private readonly int[] _byMatch = new int[Enum.GetValues(typeof(ArticyImporterLineMap.Match)).Length];
            internal int FilledIn;
            internal int Unresolved;
            internal int MayDiffer;
            internal int SharesName;
            internal int WithoutAudio;
            internal int AudioMissing;

            internal void Count(ArticyImporterLineMap.Match match) => _byMatch[(int)match]++;

            internal int this[ArticyImporterLineMap.Match match] => _byMatch[(int)match];
        }




        public IReadOnlyList<TranscriptSourceRow> Rows
        {
            get
            {
                RefreshLanguages();
                return _rows;
            }
        }


        public string? SetupMissing
        {
            get
            {
                RefreshLanguages();
                return Problem();
            }
        }


        public TranscriptSourceReport? Report => _report;


        public string? TranscriptLanguage
        {
            get
            {
                RefreshLanguages();
                string culture = CurrentLanguage();
                if (string.IsNullOrWhiteSpace(culture)) return null;
                int cut = culture.IndexOfAny(new[] { '-', '_' });
                string code = LanguageNameMap.NormalizeToIso6391(cut > 0 ? culture.Substring(0, cut) : culture);
                return code.Length == 2 ? code.ToLowerInvariant() : null;
            }
        }



        private void RefreshLanguages()
        {
            if (_languagesGen == TranscriptSourceCache.Generation) return;
            _languagesGen = TranscriptSourceCache.Generation;
            _read.RefreshLanguages();
        }



        private string CurrentLanguage()
        {
            string picked = _prefs.GetString(PrefLanguage, "");
            if (picked.Length > 0 && (!_prefs.IsSaved || IndexOf(_read.Languages, picked) >= 0)) return picked;
            return _read.Languages.Count > 0 ? _read.Languages[0] : "";
        }


        private string? Problem()
        {
            if (_read.Problem != null) return _read.Problem;
            string language = CurrentLanguage();
            if (!_prefs.IsSaved && IndexOf(_read.Languages, language) < 0)
                return "The articy project has no voice-over language \"" + language + "\". Its voice-over languages are: " +
                    string.Join(", ", _read.Languages) + ".";
            return null;
        }

        private string? PackagesWarning()
        {
            int count = _read.PackagesNotRead;
            if (count == 0) return null;
            return (count == 1 ? "1 articy package isn't" : count + " articy packages aren't") + " loaded by default, so " +
                (count == 1 ? "its" : "their") + " lines aren't read and their audio bakes without a transcript. Make " +
                (count == 1 ? "it a default package" : "them default packages") + " in articy:draft's export rules to read them.";
        }



        private static TranscriptSourceReport MakeReport(Tally tally, string? setupProblem)
        {
            var lines = new List<TranscriptSourceReportLine>();
            if (setupProblem != null)
                lines.Add(new TranscriptSourceReportLine(setupProblem, 1, "", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio Without Transcript", tally[ArticyImporterLineMap.Match.NotAVoice],
                "Audio files no articy line links as voice-over, in any language, such as one left behind when a voice-over " +
                "asset was renamed in articy. Check that the folder holds the audio articy's importer brought in.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio for Another Language", tally[ArticyImporterLineMap.Match.OtherLanguage],
                "Audio files linked only by another language's lines. Pick that language on the Language row to read them.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Outside the Project", tally[ArticyImporterLineMap.Match.OutsideProject],
                "Audio files outside the Unity project, which articy's importer never links. Pick the folder the importer " +
                "brought the audio into.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Two Transcripts for the Audio", tally[ArticyImporterLineMap.Match.Duplicate],
                "Audio files that two articy lines with different transcripts both link as voice-over in this language, so the " +
                "baker can't tell which is spoken. They won't bake. Give each line a voice-over asset of its own.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Is Empty", tally[ArticyImporterLineMap.Match.Empty],
                "Audio files whose line has no text in this language. They won't bake.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Values Filled In", tally.FilledIn,
                "Transcripts with a token articy fills in, such as a variable's value or a character's name, as articy holds it " +
                "now. The game may change it while it runs, so check these audio files if what is said differs.",
                TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Brackets Articy Can't Resolve", tally.Unresolved,
                "Transcripts with square brackets articy can't resolve, so the game shows the line as written. The bake reads " +
                "each bracket as a stage direction and leaves it out. Write a stage direction's brackets with backslashes in " +
                "articy, as \\[laughs\\], and fix a token that stands for words.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Transcript Without Audio", tally.WithoutAudio,
                "Lines with voice-over in this language whose audio isn't among the files read. Nothing is baked for them.",
                TranscriptReportEffect.WithoutAudio));
            lines.Add(new TranscriptSourceReportLine("Linked Audio Missing", tally.AudioMissing,
                "Lines whose linked voice-over isn't in the Unity project. Export from articy:draft again with its assets " +
                "included.", TranscriptReportEffect.WithoutAudio));
            lines.Add(new TranscriptSourceReportLine("Name Shared With Another Language", tally.SharesName,
                "Audio files named as another language's voice-over is. FaceCue finds a clip's cues by its name and the " +
                "language the game asks for, so a game playing these tells FaceCue its language.", TranscriptReportEffect.Note));
            return new TranscriptSourceReport
            {
                Title = SourceName,
                Lines = lines,
                TranscriptsThatMayDiffer = tally.MayDiffer,
            };
        }



        private static int IndexOf(IReadOnlyList<string> list, string value)
        {
            for (int i = 0; i < list.Count; i++)
                if (string.Equals(list[i], value, StringComparison.Ordinal)) return i;
            return -1;
        }


        private static List<string> Sorted(IReadOnlyList<string> files)
        {
            var sorted = new List<string>(files);
            sorted.Sort(StringComparer.Ordinal);
            return sorted;
        }


        private static string? GuidOf(string file)
        {
            if (string.IsNullOrEmpty(file)) return null;
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/').TrimEnd('/');
            string full = Path.GetFullPath(file).Replace('\\', '/');
            if (!full.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase)) return null;
            string guid = AssetDatabase.AssetPathToGUID(full.Substring(root.Length + 1));
            return string.IsNullOrEmpty(guid) ? null : guid;
        }
    }
}
#endif
