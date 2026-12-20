// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable











#if UNITY_EDITOR && FACECUE_YARN_SPINNER
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

using Yarn.Unity;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Input;

#if FACECUE_YARN_SPINNER_LOCALIZATION
using UnityEditor.Localization;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{

    internal sealed class YarnSpinnerTranscriptSource : IInputStrategy, ITranscriptSourceOther
    {
        internal const string SourceName = "Yarn Spinner";

        private const string PrefPrefix = "Firecrest.FaceCue.Baker.YarnSpinner.";
        private const string PrefProject = PrefPrefix + "Project";
        private const string PrefAssetTable = PrefPrefix + "AssetTable";
        private const string PrefLocale = PrefPrefix + "Locale";

        private readonly TranscriptSourcePrefs _prefs;
        private readonly TranscriptSourceRow[] _rows;


        private readonly List<string> _projects = new List<string>();
        private readonly List<string> _projectLabels = new List<string>();
        private readonly List<string> _assetTables = new List<string>();
        private readonly List<string> _locales = new List<string>();
        private readonly List<string> _localeLabels = new List<string>();
        private int _projectGen = -1;



        private readonly List<string> _outOfDate = new List<string>();
        private readonly List<string> _untagged = new List<string>();
        private readonly TranscriptSourceChoiceRow _projectRow;
        private string? _projectWarning;
        private YarnProject? _searched;

        private const string ReimportTooltip = "Explains what changed and offers to re-import the Yarn Project.";
        private const string TagsTooltip = "Explains the risk and selects the Yarn Project, where Yarn Spinner adds the line tags.";

        internal int ProjectRefreshCount { get; private set; }

        private TranscriptSourceReport? _report;


        public YarnSpinnerTranscriptSource() : this(TranscriptSourcePrefs.Saved())
        {
        }





        internal YarnSpinnerTranscriptSource(string projectPath, string assetTable, string locale)
            : this(TranscriptSourcePrefs.Held())
        {
            _prefs.SetString(PrefProject, projectPath ?? "");
            _prefs.SetString(PrefAssetTable, assetTable ?? "");
            _prefs.SetString(PrefLocale, locale ?? "");
        }

        private YarnSpinnerTranscriptSource(TranscriptSourcePrefs prefs)
        {
            _prefs = prefs;
            _projectRow = new TranscriptSourceChoiceRow
            {
                Label = "Yarn Project",
                Tooltip = "The Yarn Project whose lines the audio in this folder voices. Each clip takes the text of the line Yarn " +
                    "Spinner plays it with.",
                Options = () => _projectLabels,
                Get = () => Math.Max(0, _projects.IndexOf(ProjectPath())),
                Set = v => _prefs.SetString(PrefProject, v >= 0 && v < _projects.Count ? _projects[v] : ""),
                Warning = () => _projectWarning,
                Resolve = Resolve,
                ResolveTooltip = ReimportTooltip,
            };
            var assetTableRow = new TranscriptSourceChoiceRow
            {
                Label = "Asset Table",
                Tooltip = "The Asset Table Collection that holds the voice audio, the one the game's line provider plays it from. " +
                    "Each clip takes the text of the line it is kept for.",
                Options = () => _assetTables,
                Get = () => Math.Max(0, _assetTables.IndexOf(AssetTable())),
                Set = v => _prefs.SetString(PrefAssetTable, v >= 0 && v < _assetTables.Count ? _assetTables[v] : ""),
                Visible = () => OnUnityRoute(),
            };
            var localeRow = new TranscriptSourceChoiceRow
            {
                Label = "Locale",
                Tooltip = "Which locale the voices in this folder speak. Each clip takes its line's text in that locale, and audio " +
                    "kept for another locale is left out.",
                Options = () => _localeLabels,
                Get = () => Math.Max(0, _locales.IndexOf(CurrentLocale())),
                Set = v => _prefs.SetString(PrefLocale, v <= 0 || v >= _locales.Count ? "" : _locales[v]),
                Visible = () => _locales.Count > 1,
            };
            _rows = new TranscriptSourceRow[] { _projectRow, assetTableRow, localeRow };
        }




        public string DisplayName => SourceName;


        public string Description => "A line in a Yarn Project, matched to the audio Yarn Spinner plays it with.";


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
            RefreshProject(force: true);
            _outOfDate.Clear();
            _untagged.Clear();
            _projectWarning = null;
            _searched = null;

            string? problem = Problem();
            YarnProject? project = problem == null ? LoadProject() : null;
            if (project == null)
            {
                _report = MakeReport(tally, problem ?? "The Yarn Project can't be loaded.");
                return clips;
            }

            var locales = new List<YarnSpinnerLocale>();
            YarnSpinnerLocale? current = ReadLocales(project, locales);
            if (current == null)
            {
                _report = MakeReport(tally, "The Yarn Project has no text in the locale \"" + CurrentLocale() + "\".");
                return clips;
            }

            _searched = project;
            if (!YarnSpinnerProject.UsesUnityLocalization(project))
                YarnSpinnerProject.CollectOutOfDateLines(project, current, _outOfDate);

            YarnSpinnerLineFacts facts = YarnSpinnerLineFacts.FromProjectFile(YarnSpinnerProject.PathOf(project)!);
            facts.ReadStartingValues(YarnSpinnerProject.ImportedStartingValues(project));
            CollectUntagged(current, facts, _untagged);
            UpdateProjectWarning();

            var map = new YarnSpinnerLineMap(current, locales, facts.Problem == null ? facts : null);
            string? language = TranscriptLanguage;
            var handed = new HashSet<string>(StringComparer.Ordinal);
            foreach (string file in Sorted(audioFiles))
            {
                string? guid = GuidOf(file);
                if (guid != null) handed.Add(guid);
                YarnSpinnerLineMap.Match match = map.TryGet(guid, out YarnSpinnerLineMap.Line line);
                tally.Count(match);
                if (match != YarnSpinnerLineMap.Match.Found) continue;
                clips.Add(new TranscriptClip(file, line.Text, language));
                if (line.FilledIn) tally.FilledIn++;
                if (line.LeftOut) tally.LeftOut++;
                if (line.FilledIn || line.LeftOut || line.ImplicitId) tally.MayDiffer++;
                if (line.ImplicitId) tally.ImplicitId++;
            }
            tally.WithoutAudio = map.CountLinesWithoutAudio(handed);

            LastSearchMilliseconds = timer.Elapsed.TotalMilliseconds;
            _report = MakeReport(tally, null);
            return clips;
        }


        internal double LastSearchMilliseconds { get; private set; }


        internal IReadOnlyList<string> OutOfDateLines => _outOfDate;


        internal IReadOnlyList<string> UntaggedLines => _untagged;

        private sealed class Tally
        {
            private readonly int[] _byMatch = new int[Enum.GetValues(typeof(YarnSpinnerLineMap.Match)).Length];
            internal int FilledIn;
            internal int LeftOut;
            internal int MayDiffer;
            internal int ImplicitId;
            internal int WithoutAudio;

            internal void Count(YarnSpinnerLineMap.Match match) => _byMatch[(int)match]++;

            internal int this[YarnSpinnerLineMap.Match match] => _byMatch[(int)match];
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
                string locale = CurrentLocale();
                if (string.IsNullOrWhiteSpace(locale)) return null;
                int cut = locale.IndexOfAny(new[] { '-', '_' });
                string code = LanguageNameMap.NormalizeToIso6391(cut > 0 ? locale.Substring(0, cut) : locale);
                return code.Length == 2 ? code.ToLowerInvariant() : null;
            }
        }





        private string ProjectPath()
        {
            string picked = _prefs.GetString(PrefProject, "");
            if (!_prefs.IsSaved || _projects.Contains(picked)) return picked;
            return _projects.Count > 0 ? _projects[0] : "";
        }

        private string AssetTable()
        {
            string picked = _prefs.GetString(PrefAssetTable, "");
            if (!_prefs.IsSaved || _assetTables.Contains(picked)) return picked;
            return _assetTables.Count > 0 ? _assetTables[0] : "";
        }


        private string CurrentLocale()
        {
            string picked = _prefs.GetString(PrefLocale, "");
            if (picked.Length > 0 && (!_prefs.IsSaved || _locales.Contains(picked))) return picked;
            return _locales.Count > 0 ? _locales[0] : "";
        }

        private YarnProject? LoadProject()
        {
            string path = ProjectPath();
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<YarnProject>(path);
        }

        private bool OnUnityRoute()
        {
            YarnProject? project = LoadProject();
            return project != null && YarnSpinnerProject.UsesUnityLocalization(project);
        }


        private string? Problem()
        {
            if (_projects.Count == 0) return "The project has no Yarn Project. Make one in Yarn Spinner, then look again.";
            string path = ProjectPath();
            YarnProject? project = LoadProject();
            if (project == null) return "The project has no Yarn Project at \"" + path + "\".";

            if (YarnSpinnerProject.UsesUnityLocalization(project))
            {
#if FACECUE_YARN_SPINNER_LOCALIZATION
                if (YarnSpinnerProject.StringTables(project) == null)
                    return "This Yarn Project keeps its lines in Unity Localization but names no String Table Collection. Pick " +
                        "one in the Yarn Project's import settings.";
                if (_assetTables.Count == 0)
                    return "The project has no Asset Table Collection holding the voice audio. Make one in the Localization " +
                        "Tables window and add the audio to it.";
                string table = AssetTable();
                if (!_assetTables.Contains(table)) return "The project has no Asset Table Collection \"" + table + "\".";
#else
                return "This Yarn Project keeps its lines in Unity Localization. Turn on Yarn Spinner + Unity Localization in " +
                    "the Integrations Hub to read them.";
#endif
            }

            string locale = CurrentLocale();
            if (_locales.Count == 0) return "The Yarn Project has no locale with text.";
            if (!_prefs.IsSaved && locale.Length > 0 && !_locales.Contains(locale))
                return "The Yarn Project has no locale \"" + locale + "\". Its locales are: " + string.Join(", ", _locales) + ".";
            return null;
        }


        private YarnSpinnerLocale? ReadLocales(YarnProject project, List<YarnSpinnerLocale> into)
        {
            string picked = CurrentLocale();
            YarnSpinnerLocale? current = null;
#if FACECUE_YARN_SPINNER_LOCALIZATION
            if (YarnSpinnerProject.UsesUnityLocalization(project))
            {
                StringTableCollection lines = YarnSpinnerProject.StringTables(project)!;
                AssetTableCollection voices = LocalizationEditorSettings.GetAssetTableCollection(AssetTable());
                foreach (string code in _locales)
                {
                    YarnSpinnerLocale read = YarnSpinnerProject.ReadUnity(lines, voices, code);
                    into.Add(read);
                    if (code == picked) current = read;
                }
                return current;
            }
#endif
            foreach (string code in _locales)
            {
                YarnSpinnerLocale? read = YarnSpinnerProject.ReadBuiltIn(project, code);
                if (read == null) continue;
                into.Add(read);
                if (code == picked) current = read;
            }
            return current;
        }

        private void RefreshProject(bool force = false)
        {
            if (!force && _projectGen == TranscriptSourceCache.Generation) return;
            _projectGen = TranscriptSourceCache.Generation;
            ProjectRefreshCount++;

            YarnSpinnerProject.CollectProjects(_projects);
            _projectLabels.Clear();
            foreach (string path in _projects) _projectLabels.Add(Path.GetFileNameWithoutExtension(path));

            _assetTables.Clear();
            _locales.Clear();
            _localeLabels.Clear();
            YarnProject? project = LoadProject();
            if (project == null) return;

            if (YarnSpinnerProject.UsesUnityLocalization(project))
            {
#if FACECUE_YARN_SPINNER_LOCALIZATION
                YarnSpinnerProject.CollectAssetTables(_assetTables);
                StringTableCollection? lines = YarnSpinnerProject.StringTables(project);
                if (lines != null) YarnSpinnerProject.CollectUnityLocales(project, lines, _locales);
#endif
            }
            else
            {
                YarnSpinnerProject.CollectBuiltInLocales(project, _locales);
            }

            string baseLanguage = YarnSpinnerProject.BaseLanguage(project);
            foreach (string code in _locales) _localeLabels.Add(LocaleLabel(code) + (code == baseLanguage ? ", the Base Language" : ""));
        }

        private static string LocaleLabel(string code)
        {
            try
            {
                var culture = new System.Globalization.CultureInfo(code);
                return string.IsNullOrEmpty(culture.EnglishName) || culture.EnglishName == code ? code : culture.EnglishName + " (" + code + ")";
            }
            catch (System.Globalization.CultureNotFoundException)
            {
                return code;
            }
        }





        private static void CollectUntagged(YarnSpinnerLocale locale, YarnSpinnerLineFacts facts, List<string> into)
        {
            into.Clear();
            if (facts.Problem != null) return;
            foreach (string id in locale.AudioGuids.Keys)
                if (facts.TryGet(id, out YarnSpinnerLineFacts.Line line) && line.IsImplicit && line.ShadowOf == null) into.Add(id);
            into.Sort(StringComparer.Ordinal);
        }

        private void UpdateProjectWarning()
        {
            if (_outOfDate.Count > 0)
            {
                _projectWarning = "This Yarn Project hasn't been re-imported since its voice folder changed, so the game still plays " +
                    "the audio paired before. " + Lines(_outOfDate.Count) + " would play different audio after a re-import.";
                _projectRow.ResolveTooltip = ReimportTooltip;
            }
            else if (_untagged.Count > 0)
            {
                _projectWarning = Lines(_untagged.Count) + " with audio " + (_untagged.Count == 1 ? "has" : "have") + " no line tag, " +
                    "so adding or removing a line above " + (_untagged.Count == 1 ? "it" : "one") + " hands its audio to a " +
                    "different line.";
                _projectRow.ResolveTooltip = TagsTooltip;
            }
            else
            {
                _projectWarning = null;
            }
        }

        private static string Lines(int count) => count + (count == 1 ? " line" : " lines");

        private void Resolve()
        {
            YarnProject? project = _searched;
            if (project == null) return;
            if (_outOfDate.Count > 0) AskToReimport(project);
            else if (_untagged.Count > 0) AskToSelectForTags(project);
        }

        private void AskToReimport(YarnProject project)
        {
            FaceCueEditorDrawers.ShowConfirmDialog("Re-import The Yarn Project",
                "Yarn Spinner pairs each line with its audio when the Yarn Project imports, and the game plays what was paired " +
                "then. The voice folder has changed since, and Yarn Spinner hasn't re-imported the project by itself, so " +
                Lines(_outOfDate.Count) + " would play different audio after a re-import: " +
                YarnSpinnerProject.ListOf(_outOfDate, 8) + ".\n\nRe-import it now? The game and the Cue Baker then use the new pairing.",
                "Re-import", "Cancel", () =>
                {
                    YarnSpinnerProject.Reimport(project);
                    _outOfDate.Clear();
                    UpdateProjectWarning();
                    TranscriptSourceCache.Invalidate();
                });
        }

        private void AskToSelectForTags(YarnProject project)
        {
            FaceCueEditorDrawers.ShowConfirmDialog("Add Line Tags",
                "A line with no #line: tag gets its ID from where it sits in its node. Adding or removing a line above it moves " +
                "the IDs along, so its audio goes to the line that takes its place, in the game and in the bake, with no error. " +
                Lines(_untagged.Count) + " with audio " + (_untagged.Count == 1 ? "has" : "have") + " no tag: " +
                YarnSpinnerProject.ListOf(_untagged, 8) + ".\n\nTagging keeps every pairing. Select the Yarn Project, then " +
                "click Add Line Tags to Yarn Scripts in the Inspector. Yarn Spinner writes the tags into your scripts.",
                "Select the Yarn Project", "Cancel", () =>
                {
                    Selection.activeObject = project;
                    EditorGUIUtility.PingObject(project);
                });
        }



        private static TranscriptSourceReport MakeReport(Tally tally, string? setupProblem)
        {
            var lines = new List<TranscriptSourceReportLine>();
            if (setupProblem != null)
                lines.Add(new TranscriptSourceReportLine(setupProblem, 1, "", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio Without Transcript", tally[YarnSpinnerLineMap.Match.NotAVoice],
                "Audio files the Yarn Project plays for no line, in any locale. Yarn Spinner pairs a file with the line whose ID " +
                "its name holds, when the Yarn Project imports.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio for Another Locale", tally[YarnSpinnerLineMap.Match.OtherLocale],
                "Audio files kept only for another locale's transcripts. Pick that locale on the Locale row to read them.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Outside the Project", tally[YarnSpinnerLineMap.Match.OutsideProject],
                "Audio files outside the Unity project, which Yarn Spinner can't play. Move them into the project's Assets " +
                "folder.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Two Transcripts for the Audio", tally[YarnSpinnerLineMap.Match.Duplicate],
                "Audio files Yarn Spinner plays for two lines with different transcripts, often because one line's ID is part of " +
                "the other's, such as intro1 and intro10. They won't bake. Give each line an audio file of its own.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Missing in the Locale", tally[YarnSpinnerLineMap.Match.NoLocaleText],
                "Audio files whose line has no text in this locale. They won't bake, and never take the base language's " +
                "transcript instead. Translate the line, then look again.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Is Empty", tally[YarnSpinnerLineMap.Match.Empty],
                "Audio files whose transcript is empty once Yarn Spinner's markup and the speaker's name are taken out. They " +
                "won't bake.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Markup Can't Be Read", tally[YarnSpinnerLineMap.Match.MarkupError],
                "Audio files whose transcript Yarn Spinner can't read, so the game shows the line with its markup written out. " +
                "They won't bake. Fix the line's markup, such as a plural that lacks a form this language needs.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Values Filled In", tally.FilledIn,
                "Transcripts that show a variable's declared starting value. The game may change the variable while it runs, " +
                "so check these audio files if what is said differs.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Runtime Values Left Out", tally.LeftOut,
                "Transcripts that show something only the running game can answer, such as a function, a sum, or a select or " +
                "plural that depends on one. That part is left out, so give these audio files a transcript of their own if " +
                "what is said needs it.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Line Has No Line Tag", tally.ImplicitId,
                "Audio files paired with a line that has no #line: tag. Yarn Spinner then names the line by where it sits in its " +
                "node, so adding or removing a line above it hands the audio to a different line, in the game and in the bake. " +
                "Click Add Line Tags to Yarn Scripts on the Yarn Project to keep every pairing.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Transcript Without Audio", tally.WithoutAudio,
                "Lines with a transcript in this locale whose audio isn't among the files read. Nothing is baked for them.",
                TranscriptReportEffect.WithoutAudio));
            return new TranscriptSourceReport
            {
                Title = SourceName,
                Lines = lines,
                TranscriptsThatMayDiffer = tally.MayDiffer,
            };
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
