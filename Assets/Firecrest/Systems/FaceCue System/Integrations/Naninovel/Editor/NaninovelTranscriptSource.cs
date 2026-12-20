// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable










#if UNITY_EDITOR && FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Baker;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{



    internal sealed class NaninovelTranscriptSource : IInputStrategy, ITranscriptSourceOther
    {
        internal const string SourceName = "Naninovel";

        private const string PrefLocale = "Firecrest.FaceCue.Baker.Naninovel.Locale";

        private readonly TranscriptSourcePrefs _prefs;
        private readonly Func<INaninovelProject> _openProject;
        private readonly TranscriptSourceChoiceRow _localeRow;
        private readonly TranscriptSourceRow[] _rows;


        private readonly List<string> _locales = new List<string>();
        private readonly List<string> _localeLabels = new List<string>();
        private int _localesGen = -1;

        internal int LocaleRefreshCount { get; private set; }

        private TranscriptSourceReport? _report;


        public NaninovelTranscriptSource() : this(TranscriptSourcePrefs.Saved(), () => new NaninovelProjectReader())
        {
        }



        internal NaninovelTranscriptSource(string locale) : this(locale, () => new NaninovelProjectReader())
        {
        }


        internal NaninovelTranscriptSource(string locale, Func<INaninovelProject> openProject)
            : this(TranscriptSourcePrefs.Held(), openProject)
        {
            _prefs.SetString(PrefLocale, locale ?? "");
        }

        private NaninovelTranscriptSource(TranscriptSourcePrefs prefs, Func<INaninovelProject> openProject)
        {
            _prefs = prefs;
            _openProject = openProject;
            _localeRow = new TranscriptSourceChoiceRow
            {
                Label = "Locale",
                Tooltip = "Which Naninovel locale the voices in this folder speak. Each clip takes its line's text in that " +
                    "locale, and recordings kept for another locale are left out.",
                Options = () => _localeLabels,
                Get = () => Math.Max(0, _locales.IndexOf(Locale)),
                Set = v => _prefs.SetString(PrefLocale, v <= 0 || v >= _locales.Count ? "" : _locales[v]),
                Visible = () => _locales.Count > 1,
            };
            _rows = new TranscriptSourceRow[] { _localeRow };
        }




        public string DisplayName => SourceName;


        public string Description => "A line in a Naninovel script, matched to its recording through the Voice Map or its voice path.";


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
            INaninovelProject project = _openProject();
            RefreshLocales(project);

            string? problem = LocaleProblem();
            if (problem != null)
            {
                _report = MakeReport(tally, problem);
                return clips;
            }

            var map = new NaninovelLineMap(project, CurrentLocale());
            string? language = TranscriptLanguage;
            foreach (KeyValuePair<string, string> audio in WithNames(audioFiles))
            {
                NaninovelLineMap.Match match = map.TryGet(audio.Value, out NaninovelLineMap.Line line);
                tally.Count(match);
                if (match != NaninovelLineMap.Match.Found) continue;
                clips.Add(new TranscriptClip(line.ClipName, audio.Value, line.Text, language));
                if (line.FilledIn) tally.FilledIn++;
                if (line.LeftOut) tally.LeftOut++;
                if (line.FilledIn || line.LeftOut) tally.MayDiffer++;
            }

            LastSearchMilliseconds = timer.Elapsed.TotalMilliseconds;
            _report = MakeReport(tally, null);
            return clips;
        }


        internal double LastSearchMilliseconds { get; private set; }

        private sealed class Tally
        {
            private readonly int[] _byMatch = new int[Enum.GetValues(typeof(NaninovelLineMap.Match)).Length];
            internal int FilledIn;
            internal int LeftOut;
            internal int MayDiffer;

            internal void Count(NaninovelLineMap.Match match) => _byMatch[(int)match]++;

            internal int this[NaninovelLineMap.Match match] => _byMatch[(int)match];
        }




        public IReadOnlyList<TranscriptSourceRow> Rows
        {
            get
            {
                EnsureLocalesCached();
                return _rows;
            }
        }


        public string? SetupMissing
        {
            get
            {
                EnsureLocalesCached();
                return LocaleProblem();
            }
        }


        public TranscriptSourceReport? Report => _report;


        public string? TranscriptLanguage
        {
            get
            {
                EnsureLocalesCached();
                string? language = NaninovelLanguage.FromLocale(CurrentLocale());
                if (language == null) return null;
                string code = LanguageNameMap.NormalizeToIso6391(language);
                return code.Length == 2 ? code.ToLowerInvariant() : null;
            }
        }

        private void EnsureLocalesCached()
        {
            if (_localesGen == TranscriptSourceCache.Generation) return;
            RefreshLocales(_openProject());
        }




        private string Locale => _prefs.GetString(PrefLocale, "");


        private string CurrentLocale()
        {
            string picked = Locale;
            return picked.Length == 0 || !_locales.Contains(picked) ? _locales[0] : picked;
        }


        private string? LocaleProblem()
        {
            if (_prefs.IsSaved) return null;
            string picked = Locale;
            if (picked.Length == 0 || _locales.Contains(picked)) return null;
            return "The Naninovel project has no locale \"" + picked + "\". Its locales are: " + string.Join(", ", _locales) + ".";
        }

        private void RefreshLocales(INaninovelProject project)
        {
            _localesGen = TranscriptSourceCache.Generation;
            LocaleRefreshCount++;
            _locales.Clear();
            _localeLabels.Clear();
            string source = project.SourceLocale;
            _locales.Add(source);
            var others = new List<string>();
            project.CollectLocales(others);
            others.Sort(StringComparer.Ordinal);
            foreach (string locale in others)
                if (!string.IsNullOrEmpty(locale) && locale != source && !_locales.Contains(locale)) _locales.Add(locale);

            foreach (string locale in _locales)
                _localeLabels.Add(LocaleLabel(locale) + (locale == source ? ", the Source Locale" : ""));
        }

        private static string LocaleLabel(string locale) =>
            global::Naninovel.Languages.NameByTag.TryGetValue(locale, out string name) && !string.IsNullOrEmpty(name)
                ? name + " (" + locale + ")"
                : locale;



        private static TranscriptSourceReport MakeReport(Tally tally, string? setupProblem)
        {
            var lines = new List<TranscriptSourceReportLine>();
            if (setupProblem != null)
                lines.Add(new TranscriptSourceReportLine(setupProblem, 1, "", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio Without Transcript", tally[NaninovelLineMap.Match.NotAVoice],
                "Audio files no script line uses: neither assigned to one in Naninovel's Voice Map nor kept at a line's " +
                "voice path in a Resources/Naninovel folder.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Audio for Another Locale", tally[NaninovelLineMap.Match.OtherLocale],
                "Audio files kept only for another locale's transcripts. Pick that locale on the Locale row to read them.",
                TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Outside the Project", tally[NaninovelLineMap.Match.OutsideProject],
                "Audio files outside the Unity project, which Naninovel can't play. Move them into the project's Assets " +
                "folder.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Two Transcripts for the Audio", tally[NaninovelLineMap.Match.Duplicate],
                "Audio files that two script lines with different transcripts both use, so the baker can't tell which is " +
                "spoken. They won't bake. Give each script line an audio file of its own.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Not Found",
                tally[NaninovelLineMap.Match.NoScript] + tally[NaninovelLineMap.Match.NoLine],
                "Audio files assigned in Naninovel's Voice Map to a script, or a script line, the project no longer has, " +
                "such as one renamed, moved or deleted. They won't bake. Assign them again in the Voice Map.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Missing in the Locale", tally[NaninovelLineMap.Match.NoLocaleText],
                "Audio files whose transcript is missing from this locale's localization document for its script. They " +
                "won't bake, and never take the source locale's transcript instead. Translate it, then look again.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Transcript Is Empty", tally[NaninovelLineMap.Match.Empty],
                "Audio files whose transcript is empty once Naninovel's tags are taken out. They won't bake.", TranscriptReportEffect.NotCovered));
            lines.Add(new TranscriptSourceReportLine("Values Filled In", tally.FilledIn,
                "Transcripts that show a value: a predefined custom variable's starting value, a script constant, or a " +
                "character's display name. The game may change a variable while it runs, so check these audio files if " +
                "what is said differs.", TranscriptReportEffect.MayDiffer));
            lines.Add(new TranscriptSourceReportLine("Runtime Values Left Out", tally.LeftOut,
                "Transcripts that show something only the running game can answer, such as a variable the scripts set, a " +
                "random pick, or one of the options a select tag chooses between. That part is left out, so give these " +
                "audio files a transcript of their own if what is said needs it.", TranscriptReportEffect.MayDiffer));
            return new TranscriptSourceReport
            {
                Title = SourceName,
                Lines = lines,
                TranscriptsThatMayDiffer = tally.MayDiffer,
            };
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
