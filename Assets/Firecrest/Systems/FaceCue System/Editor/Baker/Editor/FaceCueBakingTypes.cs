// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable











#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.Editor
{
    /// <summary>
    /// What a <see cref="FaceCueBaking"/> call does when the file it would write already exists, the same
    /// choice as Existing Files in the Cue Baker and the Speech Production Tools.
    /// </summary>
    /// <remarks>
    /// Every call takes it as a required argument, because a cue file or a transcript can hold hand edits a
    /// rewrite would lose. An overwrite of a cue file or a transcript first copies it into a backup folder
    /// beside it. Audio is replaced without a backup.
    /// </remarks>
    public enum ExistingFiles
    {
        /// <summary>Keeps the existing file and writes nothing in its place.</summary>
        Skip = 0,

        /// <summary>Replaces the existing file. A cue file or a transcript is first copied into a backup folder beside it.</summary>
        Overwrite = 1,

        /// <summary>
        /// Keeps the existing file and saves the new one beside it under a numbered name. Of the
        /// <see cref="FaceCueBaking"/> calls, <see cref="FaceCueBaking.Synthesize"/>, <see cref="FaceCueBaking.CreateVoice"/>
        /// and <see cref="FaceCueBaking.Convert"/> can do this, and the others treat it as <see cref="Skip"/>.
        /// </summary>
        KeepAndIterate = 2,
    }

    /// <summary>
    /// How a folder call lays out its output folder when it reads the folders inside its source folder, the Subfolders
    /// choice under the output folder.
    /// </summary>
    /// <remarks>
    /// It applies only while the call reads subfolders and writes into an output folder. A file written beside its
    /// source stays in its source's own subfolder.
    /// </remarks>
    public enum SubfolderLayout
    {
        /// <summary>The output folder gets the source folder's subfolders, and each file goes into its match.</summary>
        SameAsSource = 0,

        /// <summary>Every file goes straight into the output folder.</summary>
        AllInOneFolder = 1,
    }

    /// <summary>
    /// Where a <see cref="FaceCueBaking"/> call writes its files, the Output Beside Source toggle and the path under
    /// it.
    /// </summary>
    /// <remarks>
    /// A cue file, a .txt transcript and a wav go beside their source or into a folder. A CSV index of transcripts
    /// goes beside the audio, named after the audio's folder, or into a file. A path is one under Assets/ or an
    /// absolute path.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new BakeOptions { Output = OutputLocation.Folder("Assets/Cues/Chapter1") };
    /// </code>
    /// </example>
    public sealed class OutputLocation
    {
        internal enum Place
        {
            BesideSource = 0,
            Folder = 1,
            File = 2,
        }

        private OutputLocation(Place where, string target, SubfolderLayout? layout = null)
        {
            Where = where;
            Target = target;
            Layout = layout;
        }

        internal Place Where { get; }

        internal string Target { get; }


        internal SubfolderLayout? Layout { get; }

        /// <summary>Writes each file beside the file it was made from, Output Beside Source on.</summary>
        /// <returns>The location.</returns>
        public static OutputLocation BesideSource() => new OutputLocation(Place.BesideSource, "");

        /// <summary>Writes the files into one folder, Output Beside Source off with this folder as the path.</summary>
        /// <param name="path">The folder, as a path under Assets/ or an absolute path. It is created when it does not exist.</param>
        /// <returns>The location.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> is null or blank.</exception>
        /// <remarks>
        /// A folder call that reads subfolders lays the folder out as the tab's Subfolders choice last saved.
        /// <see cref="Folder(string, SubfolderLayout)"/> picks the layout instead.
        /// </remarks>
        public static OutputLocation Folder(string path) =>
            new OutputLocation(Place.Folder, RequireText(path, nameof(path), "Name the folder."));

        /// <summary>
        /// Writes the files into one folder, laid out as <paramref name="subfolders"/> says when a folder call reads the
        /// folders inside its source folder. The Subfolders choice under the output folder.
        /// </summary>
        /// <param name="path">The folder, as a path under Assets/ or an absolute path. It is created when it does not exist.</param>
        /// <param name="subfolders">How the folder is laid out. It applies only while the call reads subfolders.</param>
        /// <returns>The location.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> is null or blank.</exception>
        /// <remarks>
        /// Only the folder calls accept a layout: <see cref="FaceCueBaking.BakeBatch"/>,
        /// <see cref="FaceCueBaking.TranscribeBatch"/>, <see cref="FaceCueBaking.SynthesizeBatch"/> and
        /// <see cref="FaceCueBaking.ConvertBatch"/>. A call that writes one file refuses it.
        /// </remarks>
        /// <example>
        /// <code>
        /// var options = new BakeOptions
        /// {
        ///     IncludeSubfolders = true,
        ///     Output = OutputLocation.Folder("Assets/Cues", SubfolderLayout.SameAsSource),
        /// };
        /// FaceCueBaking.BakeBatch("Assets/Audio", ExistingFiles.Skip, options);
        /// </code>
        /// </example>
        public static OutputLocation Folder(string path, SubfolderLayout subfolders) =>
            new OutputLocation(Place.Folder, RequireText(path, nameof(path), "Name the folder."), subfolders);

        /// <summary>
        /// Writes the transcripts into one CSV index. Only <see cref="TranscriptOutput.CsvIndex"/> takes a file.
        /// </summary>
        /// <param name="path">The CSV file, as a path under Assets/ or an absolute path. A file that does not exist yet is created.</param>
        /// <returns>The location.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> is null or blank.</exception>
        public static OutputLocation File(string path) =>
            new OutputLocation(Place.File, RequireText(path, nameof(path), "Name the CSV file."));

        internal static string RequireText(string? value, string paramName, string message)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException(message, paramName);
            return value!;
        }
    }



    /// <summary>
    /// Which kind of recognizer the Accurate strategy bakes with, the Cue Baker's Recognizer.
    /// </summary>
    public enum RecognizerKind
    {
        /// <summary>Lines the audio up against its transcript, for higher accuracy. Needs a transcript.</summary>
        TranscriptDecoder = 0,

        /// <summary>Works out the phonemes from the audio alone, so a transcript is optional. Less accurate.</summary>
        FreeDecoder = 1,
    }

    /// <summary>How a bake produces its cues, the Cue Baker's Strategy with the settings beneath it.</summary>
    /// <remarks>
    /// Each strategy carries the settings the Cue Baker shows under it. A setting left out takes the value the Cue
    /// Baker saved for that strategy, so <c>CueBakeStrategy.Accurate()</c> bakes Accurate in the saved language.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new BakeOptions
    /// {
    ///     Strategy = CueBakeStrategy.Accurate("es", RecognizerKind.TranscriptDecoder, dialect: "River Plate"),
    /// };
    /// </code>
    /// </example>
    public sealed class CueBakeStrategy
    {
        internal enum Route
        {
            Accurate = 0,
            MultilingualFreeDecode = 1,
            MultilingualTranscript = 2,
            Universal = 3,
        }

        private CueBakeStrategy(Route route, string? language, RecognizerKind? recognizer, string? dialect)
        {
            Kind = route;
            Language = language;
            Recognizer = recognizer;
            Dialect = dialect;
        }

        internal Route Kind { get; }

        internal string? Language { get; }

        internal RecognizerKind? Recognizer { get; }

        internal string? Dialect { get; }

        /// <summary>
        /// Runs the recognizer built for the clip's language, the most accurate strategy.
        /// </summary>
        /// <param name="language">
        /// The language spoken in the audio, as a language code: "en" English, "el" Greek, "es" Spanish, "de" German,
        /// "zh" Mandarin Chinese, "fr" French, "ja" Japanese, "ru" Russian, "ko" Korean or "pt" Portuguese (Brazil).
        /// Null takes the language the Cue Baker saved.
        /// </param>
        /// <param name="recognizer">
        /// The kind of recognizer to bake with. The language's first recognizer of that kind in the Recognizer dropdown
        /// is used. A language with none of that kind bakes with its first recognizer instead, and the Console says so.
        /// Null takes the recognizer the Cue Baker saved, or the language's first when the language changed.
        /// </param>
        /// <param name="dialect">
        /// The dialect, for a language that has them, as the Cue Baker lists it. Case, spaces and hyphens are ignored.
        /// Spanish has "Spain", "Latin America", "River Plate" and "Caribbean", and Portuguese has "Brazilian". An
        /// empty string bakes with the language's default dialect, and null takes the dialect the Cue Baker saved.
        /// </param>
        /// <returns>The strategy.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="language"/> is blank.</exception>
        /// <remarks>
        /// Every language and dialect is listed under
        /// <see href="https://facecue.net/docs/baker/from-code/#language-dialect-codes">Language &amp; Dialect Codes</see>
        /// in the documentation. A language or dialect the strategy does not offer fails the call, and the message
        /// lists the ones it does.
        /// </remarks>
        public static CueBakeStrategy Accurate(string? language = null, RecognizerKind? recognizer = null,
            string? dialect = null) =>
            new CueBakeStrategy(Route.Accurate, RequireLanguage(language), recognizer, dialect);

        /// <summary>
        /// Runs one model that covers many languages on the audio alone, the Multilingual strategy in Free decode mode.
        /// It reads no transcript to recognise, so it needs no language.
        /// </summary>
        /// <returns>The strategy.</returns>
        public static CueBakeStrategy MultilingualFreeDecode() =>
            new CueBakeStrategy(Route.MultilingualFreeDecode, null, null, null);

        /// <summary>
        /// Runs one model that covers many languages, following the transcript, the Multilingual strategy in
        /// Transcript mode. It reads many more languages than Accurate.
        /// </summary>
        /// <param name="language">
        /// The language spoken in the audio, as a language code such as "it", "nl" or "pl", or
        /// <see cref="FaceCueBaking.AutoDetect"/> to detect each clip's language from its transcript. Norwegian takes
        /// either "nb" or "no". Null takes the language the Cue Baker saved for this mode.
        /// </param>
        /// <returns>The strategy.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="language"/> is blank.</exception>
        /// <remarks>
        /// Every language this mode reads is listed under
        /// <see href="https://facecue.net/docs/baker/from-code/#language-dialect-codes">Language &amp; Dialect Codes</see>.
        /// </remarks>
        public static CueBakeStrategy MultilingualTranscript(string? language = null) =>
            new CueBakeStrategy(Route.MultilingualTranscript, RequireLanguage(language), null, null);

        /// <summary>
        /// Reads cues straight from the audio, with no language, the Universal strategy. A transcript is optional. A last
        /// resort, and it needs the OVRLipSync integration.
        /// </summary>
        /// <returns>The strategy.</returns>
        public static CueBakeStrategy Universal() => new CueBakeStrategy(Route.Universal, null, null, null);

        internal static string? RequireLanguage(string? language)
        {
            if (language != null && string.IsNullOrWhiteSpace(language))
                throw new ArgumentException("The language is blank. Name a language code, or leave it out.",
                    nameof(language));
            return language;
        }
    }

    /// <summary>Where a bake reads a clip's transcript from, the Cue Baker's transcript Source.</summary>
    /// <remarks>
    /// <para>
    /// A bake reads the transcript whatever the strategy. A transcript decoder lines the audio up against it, and
    /// every strategy writes it into the cue file with its tags.
    /// </para>
    /// <para>
    /// The sources the Cue Baker lists under Others come in through <see cref="Other"/>, each made with its settings by its
    /// own maker, such as <see cref="ArticyXml"/>. <see cref="FaceCueBaking.CheckCoverage"/> shows what any source finds
    /// before anything is baked.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new BakeOptions { Transcript = TranscriptSource.Spreadsheet("Assets/Dialogue/lines.csv") };
    /// </code>
    /// </example>
    public sealed class TranscriptSource
    {
        internal enum Source
        {
            PlainText = 0,
            TxtSidecar = 1,
            CsvIndex = 2,
            Other = 3,
        }

        private TranscriptSource(Source kind, string text, string? csvPath, SpreadsheetColumns? columns = null)
        {
            Kind = kind;
            Text = text;
            CsvPath = csvPath;
            Mapping = columns?.ToMapping();
        }

        private TranscriptSource(ITranscriptSourceOther other) : this(Source.Other, "", null) => OtherSource = other;

        internal Source Kind { get; }

        internal string Text { get; }

        internal string? CsvPath { get; }


        internal Baker.Input.SpreadsheetMapping? Mapping { get; }

        internal ITranscriptSourceOther? OtherSource { get; }

        /// <summary>
        /// The transcript given as text, Plain Text. Only <see cref="FaceCueBaking.Bake"/> takes it, since a folder bake
        /// reads each clip's own transcript.
        /// </summary>
        /// <param name="text">The transcript, with any language and author tags the Cue Baker reads.</param>
        /// <returns>The source.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is null.</exception>
        public static TranscriptSource PlainText(string text) =>
            new TranscriptSource(Source.PlainText, text ?? throw new ArgumentNullException(nameof(text)), null);

        /// <summary>A .txt file beside each audio file with the clip's name, TXT Sidecar.</summary>
        /// <returns>The source.</returns>
        public static TranscriptSource TxtSidecar() => new TranscriptSource(Source.TxtSidecar, "", null);

        /// <summary>
        /// A line in a spreadsheet, a CSV file or an Excel workbook, matched by the audio file's name, the Cue Baker's
        /// Spreadsheet. A bake has no line picker: each clip reads the line whose Audio column gives the clip's own name.
        /// </summary>
        /// <param name="path">
        /// The spreadsheet, as a path under Assets/ or an absolute path, or <see cref="FaceCueBaking.AutoDetect"/> for the
        /// one found beside the audio, the picker's Auto. Null takes the spreadsheet the Cue Baker saved. With Auto and
        /// more than one spreadsheet beside the audio, the one picked in the Cue Baker is read, or the first by name when
        /// none was picked.
        /// </param>
        /// <param name="columns">
        /// Which columns hold each line. Null reads the file the way the Cue Baker reads it, through the columns picked
        /// for it there, or FaceCue's own columns when none were.
        /// </param>
        /// <returns>The source.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="path"/> is blank, or <paramref name="columns"/> names a column letter that is not
        /// one.
        /// </exception>
        /// <example>
        /// <code>
        /// var columns = new SpreadsheetColumns { Audio = "Audio File", Text = "Spoken Text" };
        /// var options = new BakeOptions
        /// {
        ///     Transcript = TranscriptSource.Spreadsheet("Assets/Dialogue/recording_script.xlsx", columns),
        /// };
        /// </code>
        /// </example>
        public static TranscriptSource Spreadsheet(string? path = null, SpreadsheetColumns? columns = null)
        {
            if (path != null && string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("The spreadsheet's path is blank. Name the file, use FaceCueBaking.AutoDetect " +
                    "for the one beside the audio, or leave it out.", nameof(path));
            return new TranscriptSource(Source.CsvIndex, "", path, columns);
        }

        /// <summary>A row in a CSV file, matched by the audio file's name.</summary>
        /// <param name="csvPath">The CSV file, as <see cref="Spreadsheet"/> takes it.</param>
        /// <returns>The source.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="csvPath"/> is blank.</exception>
        [Obsolete("Use TranscriptSource.Spreadsheet, which reads Excel workbooks and picked columns as well.")]
        public static TranscriptSource CsvIndex(string? csvPath = null) => Spreadsheet(csvPath);

        /// <summary>
        /// A transcript source listed under Others, or one of your own: each audio file the bake lists takes the transcript
        /// the source finds for it.
        /// </summary>
        /// <param name="source">The source, made with its settings, such as one from <see cref="ArticyXml"/>.</param>
        /// <returns>The source.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is null.</exception>
        /// <remarks>
        /// <para>
        /// FaceCue's own sources each have a maker that takes the settings their rows show in the Cue Baker, so a bake from
        /// code never depends on what was last picked in the window: <see cref="ArticyXml"/> here, and the Adventure
        /// Creator and Dialogue System makers in those integrations. A source of your own implements
        /// <see cref="ITranscriptSourceOther"/>.
        /// </para>
        /// <para>
        /// The bake lists the audio as it always does, its subfolders included when asked, and hands the files to
        /// <see cref="ITranscriptSourceOther.FindClips"/>. While the source's <see cref="ITranscriptSourceOther.SetupMissing"/>
        /// names something, a bake that reads transcripts does not start.
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// // myTranscripts is an instance of your own class that implements ITranscriptSourceOther
        /// var options = new BakeOptions { Transcript = TranscriptSource.Other(myTranscripts) };
        /// FaceCueBaking.BakeBatch("Assets/Audio/Chapter1", ExistingFiles.Skip, options);
        /// </code>
        /// </example>
        public static TranscriptSource Other(ITranscriptSourceOther source) =>
            new TranscriptSource(source ?? throw new ArgumentNullException(nameof(source)));

        /// <summary>
        /// A line in an articy XML export, matched by the voice-over file articy links to it, the Cue Baker's Articy XML.
        /// </summary>
        /// <param name="exportPath">The articy XML export, as a path under Assets/ or an absolute path. It may sit outside the project.</param>
        /// <param name="language">
        /// The language whose voice-over the audio files are, and whose text the clips take, as the export's language code
        /// such as "fr". Null takes the export's default voice-over language.
        /// </param>
        /// <param name="linesWithoutVoiceOver">What a line with no voice-over linked to it in articy does.</param>
        /// <returns>The source.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="exportPath"/> or <paramref name="language"/> is blank.</exception>
        /// <remarks>
        /// The export is read when the source is, so a bake reads the file as it is on disk then. A missing or unreadable
        /// export, or a language no line has voice-over in, is reported in <see cref="TranscriptCoverage.SetupMissing"/>, and
        /// a bake with it does not start.
        /// </remarks>
        /// <example>
        /// <code>
        /// var options = new BakeOptions
        /// {
        ///     Transcript = TranscriptSource.ArticyXml("D:/Articy/Exports/Game.xml", "fr"),
        /// };
        /// TranscriptCoverage coverage = FaceCueBaking.CheckCoverage("Assets/Audio/VO/French", options);
        /// Debug.Log(coverage);
        /// </code>
        /// </example>
        public static TranscriptSource ArticyXml(string exportPath, string? language = null,
            ArticyLinesWithoutVoiceOver linesWithoutVoiceOver = ArticyLinesWithoutVoiceOver.Skip)
        {
            if (string.IsNullOrWhiteSpace(exportPath))
                throw new ArgumentException("Name the articy XML export.", nameof(exportPath));
            if (language != null && string.IsNullOrWhiteSpace(language))
                throw new ArgumentException("The language is blank. Name the export's language code, or leave it out for its " +
                    "default.", nameof(language));
            return Other(new Baker.Input.ArticyXmlInputStrategy(
                Baker.TtsEditorPaths.ToAbsoluteUnderProject(exportPath),
                language ?? "", linesWithoutVoiceOver == ArticyLinesWithoutVoiceOver.MatchByFragmentId));
        }
    }

    /// <summary>
    /// What a line with no voice-over linked to it in articy does, the Cue Baker's Lines Without VO for
    /// <see cref="TranscriptSource.ArticyXml"/>.
    /// </summary>
    public enum ArticyLinesWithoutVoiceOver
    {
        /// <summary>No audio file can find the line.</summary>
        Skip = 0,

        /// <summary>An audio file named after the line's id takes its text.</summary>
        MatchByFragmentId = 1,
    }

    /// <summary>
    /// The clips a folder bake would find a transcript for, and the audio files that would find none, from
    /// <see cref="FaceCueBaking.CheckCoverage"/>: the Cue Baker's Coverage row.
    /// </summary>
    /// <remarks>
    /// Every audio file the folder listing found is in <see cref="Clips"/> or in <see cref="WithoutTranscript"/>, as the
    /// Coverage row counts them, and together they add up to <see cref="AudioFileCount"/>. A clip in a conflict is in one
    /// of them too, which says whether it found a transcript, and also in <see cref="Conflicts"/>, which says why it
    /// can't bake.
    /// </remarks>
    public sealed class TranscriptCoverage
    {
        private readonly bool _transcriptRequired;

        internal TranscriptCoverage(string sourceName, int audioFileCount, IReadOnlyList<TranscriptClip> clips,
            IReadOnlyList<string> withoutTranscript, string? setupMissing, TranscriptSourceReport? report,
            string? transcriptLanguage, bool transcriptRequired, IReadOnlyList<ClipConflict> conflicts)
        {
            SourceName = sourceName;
            AudioFileCount = audioFileCount;
            Clips = clips;
            WithoutTranscript = withoutTranscript;
            SetupMissing = setupMissing;
            Report = report;
            TranscriptLanguage = transcriptLanguage;
            _transcriptRequired = transcriptRequired;
            Conflicts = conflicts;
        }

        /// <summary>
        /// The clips that can't all be baked, each group with its reason. Empty when every clip can be.
        /// </summary>
        /// <remarks>
        /// <see cref="FaceCueBaking.BakeBatch"/> refuses a folder that holds any, unless
        /// <see cref="BakeOptions.LeaveOutConflicts"/> says to bake the rest. Where a clip's language is only known once it
        /// is detected, the clips that share a name are detected here, as the bake would detect them.
        /// </remarks>
        public IReadOnlyList<ClipConflict> Conflicts { get; }

        /// <summary>The transcript source's name, as the Cue Baker lists it, such as "TXT Sidecar" or "Dialogue System".</summary>
        public string SourceName { get; }

        /// <summary>
        /// How many audio files the folder holds, its subfolders' included when the bake reads them, and the files of
        /// <see cref="Conflicts"/> included.
        /// </summary>
        public int AudioFileCount { get; }

        /// <summary>The clips that found a transcript, each with it, in the order the folder listing found them.</summary>
        public IReadOnlyList<TranscriptClip> Clips { get; }

        /// <summary>The audio files that found no transcript, as absolute paths.</summary>
        /// <remarks>
        /// With a transcript decoder these are left out of a bake. With a strategy that works from the audio alone they bake
        /// without a transcript.
        /// </remarks>
        public IReadOnlyList<string> WithoutTranscript { get; }

        /// <summary>
        /// What still has to be set before the source can find any transcript, or null when it is ready, for example the
        /// spreadsheet that is not there, or a language the database has no text for.
        /// </summary>
        /// <remarks>While this names something, <see cref="Clips"/> is empty, and a bake that reads transcripts does not start.</remarks>
        public string? SetupMissing { get; }

        /// <summary>
        /// The counts a source listed under Others gives for its search, the lines of the Coverage row's tooltip, or null for
        /// TXT Sidecar and Spreadsheet and while <see cref="SetupMissing"/> names something.
        /// </summary>
        public TranscriptSourceReport? Report { get; }

        /// <summary>
        /// The language the source says its transcripts are written in, as an ISO 639-1 code, or null when it does not say.
        /// </summary>
        /// <remarks>
        /// Every clip bakes in the bake's own language, so transcripts in another language would give the wrong phonemes.
        /// The Cue Baker window points it out beside the Coverage row.
        /// </remarks>
        public string? TranscriptLanguage { get; }

        /// <summary>The coverage as the Coverage row and its tooltip show it.</summary>
        /// <returns>
        /// The source's name and the clips covered, such as <c>Dialogue System: 42/50 clips covered, the rest will not be baked.</c>,
        /// then one line per finding the source counted.
        /// </returns>
        public override string ToString()
        {
            var text = new System.Text.StringBuilder(SourceName).Append(": ");
            if (SetupMissing != null) return text.Append(SetupMissing).ToString();
            text.Append(Baker.CueBakePlanner.CoverageStatus(Clips.Count, AudioFileCount, _transcriptRequired));
            if (Report == null) return text.ToString();
            foreach (TranscriptSourceReportLine line in Report.Lines)
            {
                if (line.Count == 0) continue;
                text.Append('\n').Append(line.Label).Append(": ").Append(line.Count);
            }
            return text.ToString();
        }
    }

    /// <summary>
    /// Which columns of a spreadsheet hold each line: the column rows the Cue Baker and the Speech Production Tools show
    /// under a spreadsheet's file field.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every setting is optional. One left out reads the spreadsheet the way FaceCue reads its own: the first row with any
    /// text is the header, the <c>clip_id</c> column names each line's audio, the <c>transcript</c> column holds its words,
    /// and a <c>language</c> column, when the header has one, gives each line its language.
    /// </para>
    /// <para>
    /// A column is named by the text of its header cell, matched exactly. A spreadsheet with no header, a
    /// <see cref="HeaderRow"/> of 0, names its columns by letter instead: "A", "B", "AA".
    /// </para>
    /// <para>
    /// A name cell may hold a folder or an audio file ending. "vo/line_014.wav" and "line_014" both name the audio
    /// called line_014. Where two rows give one name, the first is the line.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var columns = new SpreadsheetColumns
    /// {
    ///     HeaderRow = 3,
    ///     Audio = "File",
    ///     Text = "Line",
    ///     Language = "Lang",
    /// };
    /// FaceCueBaking.BakeFolder("Assets/Audio/Scene3",
    ///     new BakeOptions { Transcript = TranscriptSource.Spreadsheet("Assets/Dialogue/scene3.csv", columns) });
    /// </code>
    /// </example>
    public sealed class SpreadsheetColumns
    {
        /// <summary>
        /// The header's row number as the spreadsheet shows it, from 1, or 0 for a spreadsheet with no header. Null takes
        /// the first row with any text.
        /// </summary>
        public int? HeaderRow { get; set; }

        /// <summary>The column naming each line's audio file. Null takes the <c>clip_id</c> column.</summary>
        public string? Audio { get; set; }

        /// <summary>The column holding each line's words. Null takes the <c>transcript</c> column.</summary>
        public string? Text { get; set; }

        /// <summary>
        /// The column giving each line's language, as a code such as "en" or "el". Null takes the <c>language</c> column
        /// when the header has one, and otherwise every line is in the call's own language.
        /// </summary>
        public string? Language { get; set; }

        /// <summary>For an Excel workbook, the sheet to read by its tab's name. Null takes the first sheet.</summary>
        public string? Sheet { get; set; }

        internal Baker.Input.SpreadsheetMapping ToMapping()
        {
            if (HeaderRow is < 0)
                throw new ArgumentException("The header row is below 0. Give its row number, 0 for no header, or leave it out.",
                    nameof(HeaderRow));

            var mapping = new Baker.Input.SpreadsheetMapping
            {
                HeaderRow = HeaderRow ?? Baker.Input.SpreadsheetMapping.HeaderAuto,
                NameColumn = Column(Audio, nameof(Audio)),
                TextColumn = Column(Text, nameof(Text)),
                Sheet = string.IsNullOrWhiteSpace(Sheet) ? null : Sheet,
            };
            Baker.Input.SpreadsheetColumn? language = Column(Language, nameof(Language));
            if (language.HasValue)
            {
                mapping.LanguageSource = Baker.Input.SpreadsheetLanguageSource.Column;
                mapping.LanguageColumn = language;
            }
            return mapping;
        }

        private Baker.Input.SpreadsheetColumn? Column(string? column, string property)
        {
            if (string.IsNullOrEmpty(column)) return null;
            if (HeaderRow != 0) return Baker.Input.SpreadsheetColumn.ByHeader(column!);

            int index = Baker.Input.SpreadsheetColumn.IndexOfLetter(column!.Trim());
            if (index < 0)
                throw new ArgumentException($"\"{column}\" is not a column letter. A spreadsheet with no header names its " +
                    "columns by letter, such as A, B or AA.", property);
            return Baker.Input.SpreadsheetColumn.ByIndex(index);
        }
    }

    /// <summary>How a bake reads the parts of a transcript tagged as another language, the Cue Baker's Language Spans.</summary>
    public enum LanguageSpans
    {
        /// <summary>Reads the whole line with the clip's own recognizer.</summary>
        Ignore = 0,

        /// <summary>Reads the whole line once with the multilingual decoder.</summary>
        SinglePass = 1,

        /// <summary>Reads each tagged part again with its own language's recognizer.</summary>
        PerLanguage = 2,
    }

    /// <summary>
    /// How a bake works out the language each line is spoken in where its strategy cannot know it, the Cue Baker's
    /// Language Detection.
    /// </summary>
    /// <remarks>
    /// It applies to Multilingual Free decode, Multilingual Transcript with <see cref="FaceCueBaking.AutoDetect"/>, and
    /// Universal. Accurate, and Multilingual Transcript with its language given, record the language the clip is baked
    /// in. Under Multilingual Transcript with <see cref="FaceCueBaking.AutoDetect"/>, the language detected is also the
    /// one the clip is baked in. A language detected without confidence is still recorded, marked as a guess.
    /// </remarks>
    public enum LanguageDetection
    {
        /// <summary>
        /// Reads the transcript and listens to the audio, and weighs the two together. Listening needs the Multilingual
        /// ASR Transcript Generator. Without it, the transcript is read alone.
        /// </summary>
        Auto = 0,

        /// <summary>
        /// Listens to the audio alone, for transcripts that are not in the language spoken. Needs the Multilingual ASR
        /// Transcript Generator.
        /// </summary>
        AudioOnly = 1,

        /// <summary>
        /// Reads the transcript alone, with nothing to download and no wait, but is often wrong on short lines and
        /// between closely related languages. A clip without a transcript records no language.
        /// </summary>
        TranscriptOnly = 2,
    }

    /// <summary>The language a clip was detected to be spoken in.</summary>
    public sealed class DetectedLanguage
    {
        internal DetectedLanguage(string language, double confidence, bool isGuess)
        {
            Language = language;
            Confidence = confidence;
            IsGuess = isGuess;
        }

        /// <summary>The language, as a language code such as "en", "fr" or "ja".</summary>
        public string Language { get; }

        /// <summary>
        /// How sure the detection is, from 0 to 1. Comparable between calls with the same <see cref="LanguageDetection"/>.
        /// </summary>
        public double Confidence { get; }

        /// <summary>
        /// True when the detection is not confident enough to rely on. A bake records such a language marked as a guess.
        /// </summary>
        public bool IsGuess { get; }

        /// <summary>The language and its confidence on one line.</summary>
        /// <returns>A one-line description for a log.</returns>
        public override string ToString() =>
            FormattableString.Invariant($"{Language} ({Confidence:0.00}{(IsGuess ? ", a guess" : "")})");
    }

    /// <summary>The hardware a <see cref="FaceCueBaking"/> call runs its models on, the Backend row.</summary>
    public enum BakingBackend
    {
        /// <summary>The processor. Works on every machine.</summary>
        Cpu = 0,

        /// <summary>The graphics card through DirectML, on Windows.</summary>
        DirectML = 1,

        /// <summary>An NVIDIA graphics card through CUDA.</summary>
        Cuda = 2,
    }

    /// <summary>The settings a scripted bake can change from what the Cue Baker window has saved.</summary>
    /// <remarks>
    /// Every field is optional. One left unset, null, takes the value the Cue Baker window last saved, so a
    /// project can tune the window once and bake from code with the same settings. A strategy, transcript source or
    /// output that is set brings the settings beneath it, and any it leaves out are the saved ones too. The window's
    /// right-hand Settings panel is not here: a bake from code reads those from the project's settings file, as the
    /// window does.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new BakeOptions
    /// {
    ///     Strategy = CueBakeStrategy.Accurate("fr"),
    ///     Transcript = TranscriptSource.TxtSidecar(),
    ///     Output = OutputLocation.Folder("Assets/Cues/French"),
    /// };
    /// FaceCueBaking.BakeBatch("Assets/Audio/French", ExistingFiles.Skip, options);
    /// </code>
    /// </example>
    public sealed class BakeOptions
    {
        /// <summary>How the cues are produced, with the language and the other settings beneath it.</summary>
        public CueBakeStrategy? Strategy { get; set; }

        /// <summary>Where each clip's transcript is read from.</summary>
        public TranscriptSource? Transcript { get; set; }

        /// <summary>How parts of the transcript tagged as another language are read.</summary>
        public LanguageSpans? LanguageSpans { get; set; }

        /// <summary>
        /// Whether a bake that works out the phonemes from the audio alone reads the transcript too: the Accurate
        /// strategy with a free decoder, Multilingual Free decode and Universal. False leaves the transcript unread.
        /// </summary>
        /// <remarks>
        /// On those strategies the transcript gives the cue file its text and its tags (emotions, thinking, laughs,
        /// language spans), timed by an estimate since nothing lines its words up with the audio, and the phonemes
        /// come from the audio either way. A clip without a transcript bakes from its audio alone. A strategy that
        /// follows the transcript always reads it, so false with one of those is refused.
        /// </remarks>
        public bool? UseTranscript { get; set; }

        /// <summary>The hardware the recognizer runs on. It must be one this editor has installed.</summary>
        public BakingBackend? Backend { get; set; }

        /// <summary>How the language each line is spoken in is worked out, where the strategy cannot know it.</summary>
        public LanguageDetection? LanguageDetection { get; set; }

        /// <summary>
        /// Where the cue files are written: beside their audio, or into a folder. <see cref="OutputLocation.File"/> is
        /// not accepted.
        /// </summary>
        public OutputLocation? Output { get; set; }

        /// <summary>
        /// Whether <see cref="FaceCueBaking.BakeBatch"/> also reads every folder inside the audio folder, however deep,
        /// the Cue Baker's Include Subfolders. Only BakeBatch accepts it.
        /// </summary>
        /// <remarks>
        /// Two clips that share a clip name and a language can't both be baked (see <see cref="LeaveOutConflicts"/>).
        /// Unless Multilingual detects each clip's language, every clip bakes in the one language the bake uses, so give it
        /// a folder that holds one language. A cue file written beside its audio stays in the audio's own subfolder, and
        /// <see cref="OutputLocation.Folder(string, SubfolderLayout)"/> lays out an output folder.
        /// </remarks>
        public bool? IncludeSubfolders { get; set; }

        /// <summary>
        /// Bakes the rest of the folder when some clips can't both bake, and leaves those out. Off, a folder holding such
        /// clips is refused before anything bakes.
        /// </summary>
        /// <remarks>
        /// Two clips can't both bake when they share a clip name and a language, would write to the same file, or are one
        /// clip in two formats in one folder. Every clip left out is in the results as <see cref="CueBakeStatus.LeftOut"/>,
        /// and the Console names them. <see cref="FaceCueBaking.CheckCoverage"/> lists them before a bake, in
        /// <see cref="TranscriptCoverage.Conflicts"/>. Only <see cref="FaceCueBaking.BakeBatch"/> accepts it, and the Cue
        /// Baker window's own choice never applies to a call from code.
        /// </remarks>
        public bool LeaveOutConflicts { get; set; }

        /// <summary>
        /// The name the cue file is written under, without its suffix. Unset names it after the audio file, or, when a
        /// transcript source listed under Others gives the clip a name of its own, after that name.
        /// Only <see cref="FaceCueBaking.Bake"/> accepts it, a folder names each cue file after its clip.
        /// </summary>
        public string? ClipName { get; set; }

        /// <summary>
        /// How many earlier backups an overwrite keeps beside the files it replaces. 0 keeps every one.
        /// </summary>
        public int? BackupVersions { get; set; }
    }

    /// <summary>How one clip's bake ended.</summary>
    public enum CueBakeStatus
    {
        /// <summary>The clip was baked and its cue file written.</summary>
        Baked = 0,

        /// <summary>The clip already had a cue file, which was kept because of <see cref="ExistingFiles.Skip"/>.</summary>
        KeptExisting = 1,

        /// <summary>The clip has no transcript and the recognizer reads against one, so it was not baked.</summary>
        NoTranscript = 2,

        /// <summary>An error stopped the clip's bake. <see cref="CueBakeResult.Message"/> says what it was.</summary>
        Failed = 3,

        /// <summary>
        /// The clip can't be baked together with another clip of the folder, so it was left out under
        /// <see cref="BakeOptions.LeaveOutConflicts"/>. <see cref="CueBakeResult.Message"/> says why.
        /// </summary>
        LeftOut = 4,
    }

    /// <summary>The outcome of one clip's bake.</summary>
    public sealed class CueBakeResult
    {
        internal CueBakeResult(string audioFilePath, string cueFilePath, CueBakeStatus status, string message,
            string spokenLanguage = "", bool spokenLanguageIsGuess = false)
        {
            AudioPath = audioFilePath;
            CueFilePath = cueFilePath;
            Status = status;
            Message = message;
            SpokenLanguage = spokenLanguage ?? "";
            SpokenLanguageIsGuess = spokenLanguageIsGuess;
        }

        /// <summary>
        /// The language the cue file records the clip as spoken in, as a language code, or empty when it records none.
        /// Empty for a clip that was not baked.
        /// </summary>
        public string SpokenLanguage { get; }

        /// <summary>True when <see cref="SpokenLanguage"/> was detected without confidence and is recorded as a guess.</summary>
        public bool SpokenLanguageIsGuess { get; }

        /// <summary>The clip's audio file, as an absolute path.</summary>
        public string AudioPath { get; }

        /// <summary>
        /// The clip's cue file, as an absolute path: the one written, or the one kept. Empty when there is none.
        /// </summary>
        public string CueFilePath { get; }

        /// <summary>How the bake ended.</summary>
        public CueBakeStatus Status { get; }

        /// <summary>Why the clip was not baked, or empty when it was.</summary>
        public string Message { get; }

        /// <summary>The audio, the status and, when there is one, the message, on one line.</summary>
        /// <returns>A one-line description for a log.</returns>
        public override string ToString() =>
            string.IsNullOrEmpty(Message)
                ? $"{System.IO.Path.GetFileName(AudioPath)}: {Status}"
                : $"{System.IO.Path.GetFileName(AudioPath)}: {Status}, {Message}";
    }



    /// <summary>Which transcription model reads the audio, the Recognize Speech tab's Strategy with its Language.</summary>
    /// <example>
    /// <code>
    /// var options = new TranscribeOptions { Strategy = TranscribeStrategy.Multilingual(FaceCueBaking.AutoDetect) };
    /// </code>
    /// </example>
    public sealed class TranscribeStrategy
    {
        private TranscribeStrategy(bool specialized, string? language)
        {
            IsSpecialized = specialized;
            Language = language;
        }

        internal bool IsSpecialized { get; }

        internal string? Language { get; }

        /// <summary>
        /// The English model, Specialized. English only, about twice as fast as Multilingual, with the same English
        /// transcripts. The one to use on an English project.
        /// </summary>
        /// <returns>The strategy.</returns>
        public static TranscribeStrategy Specialized() => new TranscribeStrategy(true, null);

        /// <summary>The model that covers every supported language, Multilingual.</summary>
        /// <param name="language">
        /// The language spoken in the audio, as a language code such as "en", "es" or "ja", or
        /// <see cref="FaceCueBaking.AutoDetect"/> to detect each clip's language. Norwegian takes either "nb" or "no".
        /// Null takes the language the tab saved.
        /// </param>
        /// <returns>The strategy.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="language"/> is blank.</exception>
        /// <remarks>
        /// Every language the model reads is listed under
        /// <see href="https://facecue.net/docs/baker/from-code/#language-dialect-codes">Language &amp; Dialect Codes</see>.
        /// </remarks>
        public static TranscribeStrategy Multilingual(string? language = null) =>
            new TranscribeStrategy(false, CueBakeStrategy.RequireLanguage(language));
    }

    /// <summary>What a folder transcription did with the rows already in a CSV file.</summary>
    /// <remarks>Every value now merges: a transcription fills in, or adds, only the lines it produces.</remarks>
    [Obsolete("A transcription always merges into a spreadsheet. Use TranscriptOutput.Spreadsheet, which takes no ExistingIndex.")]
    public enum ExistingIndex
    {
        /// <summary>Keeps the rows already there, and fills in or adds what the run produces.</summary>
        Merge = 0,

        /// <summary>Merges, as <see cref="Merge"/> does.</summary>
        Replace = 1,
    }

    /// <summary>
    /// What each transcript is written as and where, the Recognize Speech tab's Format with the output beneath it.
    /// </summary>
    /// <remarks>A setting left out takes the value the tab saved.</remarks>
    /// <example>
    /// <code>
    /// var options = new TranscribeOptions
    /// {
    ///     Output = TranscriptOutput.Spreadsheet(OutputLocation.File("Assets/Dialogue/lines.csv")),
    /// };
    /// </code>
    /// </example>
    public sealed class TranscriptOutput
    {
        private TranscriptOutput(bool csv, OutputLocation? location, SpreadsheetColumns? columns = null)
        {
            IsCsv = csv;
            Location = location;
            Mapping = columns?.ToMapping();
        }

        internal bool IsCsv { get; }

        internal OutputLocation? Location { get; }


        internal Baker.Input.SpreadsheetMapping? Mapping { get; }

        /// <summary>One .txt file per clip, named after it, TXT Sidecar.</summary>
        /// <param name="location">
        /// Beside each audio file, or into a folder. Null takes the location the tab saved.
        /// <see cref="OutputLocation.File"/> is not accepted.
        /// </param>
        /// <returns>The output.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="location"/> is a file.</exception>
        public static TranscriptOutput TxtSidecar(OutputLocation? location = null)
        {
            if (location?.Where == OutputLocation.Place.File)
                throw new ArgumentException("A .txt transcript is written beside its audio or into a folder, so " +
                    "OutputLocation.File cannot be used. Use OutputLocation.Folder.", nameof(location));
            return new TranscriptOutput(false, location, null);
        }

        /// <summary>
        /// Each clip's line in a CSV spreadsheet, matched by the clip's name, the Recognize Speech tab's Spreadsheet.
        /// </summary>
        /// <param name="location">
        /// Beside the audio, as a CSV named after the audio's folder, or into a CSV file. Null takes the location the tab
        /// saved. <see cref="OutputLocation.Folder(string)"/> is not accepted, and neither is an Excel workbook.
        /// </param>
        /// <param name="columns">
        /// Which columns hold each line. Null writes through the columns picked for the file in the tab, or FaceCue's own
        /// columns when none were.
        /// </param>
        /// <returns>The output.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="location"/> is a folder, or <paramref name="columns"/> names a column letter that is
        /// not one.
        /// </exception>
        /// <remarks>
        /// Only each clip's own text, and its language when the spreadsheet has a language column, is written. Every other
        /// row and column stays as it was, and a clip the spreadsheet has no line for is added at the bottom. A file that
        /// is not there yet is made with FaceCue's own columns.
        /// </remarks>
        public static TranscriptOutput Spreadsheet(OutputLocation? location = null, SpreadsheetColumns? columns = null)
        {
            if (location?.Where == OutputLocation.Place.Folder)
                throw new ArgumentException("A spreadsheet is one file, so OutputLocation.Folder cannot be used. Use " +
                    "OutputLocation.File, or OutputLocation.BesideSource for one named after the audio's folder.",
                    nameof(location));
            return new TranscriptOutput(true, location, columns);
        }

        /// <summary>One row per clip in a CSV file, matched by the clip's name.</summary>
        /// <param name="location">Where the file is, as <see cref="Spreadsheet"/> takes it.</param>
        /// <param name="existingIndex">Ignored. Every transcription merges.</param>
        /// <returns>The output.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="location"/> is a folder.</exception>
        [Obsolete("Use TranscriptOutput.Spreadsheet. A transcription always merges, so it takes no ExistingIndex.")]
        public static TranscriptOutput CsvIndex(OutputLocation? location = null, ExistingIndex? existingIndex = null) =>
            Spreadsheet(location);
    }

    /// <summary>The settings a scripted transcription can change from what the Recognize Speech tab has saved.</summary>
    /// <remarks>
    /// Every field is optional. One left unset, null, takes the value the Speech Production Tools' Recognize Speech
    /// tab last saved, and so does any setting a strategy or output leaves out. The tab's settings pane, Recognition
    /// Polish and Cross-Language, is not here: a transcription from code uses what the pane has saved.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new TranscribeOptions
    /// {
    ///     Strategy = TranscribeStrategy.Multilingual(FaceCueBaking.AutoDetect),
    ///     Output = TranscriptOutput.TxtSidecar(OutputLocation.BesideSource()),
    /// };
    /// FaceCueBaking.TranscribeBatch("Assets/Audio/Chapter1", ExistingFiles.Skip, options);
    /// </code>
    /// </example>
    public sealed class TranscribeOptions
    {
        /// <summary>Which transcription model reads the audio, with its language.</summary>
        public TranscribeStrategy? Strategy { get; set; }

        /// <summary>What each transcript is written as, and where.</summary>
        public TranscriptOutput? Output { get; set; }

        /// <summary>The hardware the model runs on. It must be one this editor has installed.</summary>
        public BakingBackend? Backend { get; set; }

        /// <summary>
        /// How many earlier backups an overwrite keeps beside the transcripts it replaces. 0 keeps every one.
        /// </summary>
        public int? BackupVersions { get; set; }

        /// <summary>
        /// How many clips a folder transcription decodes together, from 1 to 16. Higher is faster and uses more
        /// graphics memory. Only <see cref="FaceCueBaking.TranscribeBatch"/> accepts it.
        /// </summary>
        public int? BatchSize { get; set; }

        /// <summary>
        /// Whether <see cref="FaceCueBaking.TranscribeBatch"/> also reads every folder inside the audio folder, however
        /// deep, the Recognize Speech tab's Include Subfolders. Only TranscribeBatch accepts it.
        /// </summary>
        /// <remarks>
        /// Two clips of one name in two folders each get their own .txt transcript, unless both would be written to one
        /// file. A CSV index holds one line per name, so for it two clips that share a name can't both be transcribed (see
        /// <see cref="LeaveOutConflicts"/>). A .txt transcript written beside its clip stays in the clip's own subfolder, and
        /// <see cref="OutputLocation.Folder(string, SubfolderLayout)"/> lays out a folder of transcripts.
        /// </remarks>
        public bool? IncludeSubfolders { get; set; }

        /// <summary>
        /// Transcribes the rest of the folder when some clips can't both be transcribed, and leaves those out. Off, a
        /// folder holding such clips is refused before anything is transcribed.
        /// </summary>
        /// <remarks>
        /// Two clips can't both be transcribed when their .txt transcripts would be written to the same file, such as one
        /// name in two folders laid out All in One Folder, when they share a name and the transcripts go into a CSV index,
        /// or when they are one clip in two formats in one folder. Every clip left out is in the results as
        /// <see cref="TranscribeStatus.LeftOut"/>, and the Console names them. Only <see cref="FaceCueBaking.TranscribeBatch"/>
        /// accepts it, and the tab's own choice never applies to a call from code.
        /// </remarks>
        public bool LeaveOutConflicts { get; set; }
    }

    /// <summary>How one clip's transcription ended.</summary>
    public enum TranscribeStatus
    {
        /// <summary>The clip was transcribed and its transcript written.</summary>
        Transcribed = 0,

        /// <summary>The clip already had a transcript, which was kept because of <see cref="ExistingFiles.Skip"/>.</summary>
        KeptExisting = 1,

        /// <summary>
        /// Nothing usable was heard, so no transcript was written. <see cref="TranscribeResult.Message"/> says why.
        /// </summary>
        NoTranscript = 2,

        /// <summary>An error stopped the clip's transcription. <see cref="TranscribeResult.Message"/> says what it was.</summary>
        Failed = 3,

        /// <summary>
        /// The clip can't be transcribed together with another clip of the folder, so it was left out under
        /// <see cref="TranscribeOptions.LeaveOutConflicts"/>. <see cref="TranscribeResult.Message"/> says why.
        /// </summary>
        LeftOut = 4,
    }

    /// <summary>The outcome of one clip's transcription.</summary>
    public sealed class TranscribeResult
    {
        internal TranscribeResult(string audioFilePath, string transcriptPath, string text, TranscribeStatus status,
            string message)
        {
            AudioPath = audioFilePath;
            TranscriptPath = transcriptPath;
            Text = text;
            Status = status;
            Message = message;
        }

        /// <summary>The clip's audio file, as an absolute path.</summary>
        public string AudioPath { get; }

        /// <summary>The file holding the clip's transcript, its .txt or the CSV index, as an absolute path.</summary>
        public string TranscriptPath { get; }

        /// <summary>The transcript as written, or the one kept. Empty when there is none.</summary>
        public string Text { get; }

        /// <summary>How the transcription ended.</summary>
        public TranscribeStatus Status { get; }

        /// <summary>Why no transcript was written, or empty when one was.</summary>
        public string Message { get; }

        /// <summary>The audio, the status and, when there is one, the message, on one line.</summary>
        /// <returns>A one-line description for a log.</returns>
        public override string ToString() =>
            string.IsNullOrEmpty(Message)
                ? $"{System.IO.Path.GetFileName(AudioPath)}: {Status}"
                : $"{System.IO.Path.GetFileName(AudioPath)}: {Status}, {Message}";
    }



    /// <summary>
    /// The one line <see cref="FaceCueBaking.Synthesize"/> speaks, the Synthesize Speech tab's Single mode Source.
    /// </summary>
    /// <example>
    /// <code>
    /// FaceCueBaking.Synthesize(SpeechLine.Spreadsheet("Assets/Dialogue/scene_03.csv", "captain_03"), ExistingFiles.Skip);
    /// </code>
    /// </example>
    public sealed class SpeechLine
    {
        internal enum Source
        {
            PlainText = 0,
            TxtFile = 1,
            CsvRow = 2,
        }

        private SpeechLine(Source kind, string text, string path, string clipId, string? fileName,
            SpreadsheetColumns? columns = null)
        {
            if (fileName != null && string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("The file name is blank. Name the file, or leave it out.", nameof(fileName));
            Kind = kind;
            Text = text;
            Path = path;
            ClipId = clipId;
            FileName = fileName;
            Mapping = columns?.ToMapping();
        }


        internal Baker.Input.SpreadsheetMapping? Mapping { get; }

        internal Source Kind { get; }

        internal string Text { get; }

        internal string Path { get; }

        internal string ClipId { get; }

        internal string? FileName { get; }

        /// <summary>A line given as text, Plain Text.</summary>
        /// <param name="text">The line to speak. Language tags and author tags are read as the tab reads them.</param>
        /// <param name="fileName">The name the wav is written under, without its extension. Null names it after the first words of the line.</param>
        /// <returns>The line.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="text"/> is null or blank, or <paramref name="fileName"/> is blank.</exception>
        /// <remarks>A line given as text has no file to sit beside, so its wav goes into a folder.</remarks>
        public static SpeechLine PlainText(string text, string? fileName = null) =>
            new SpeechLine(Source.PlainText, OutputLocation.RequireText(text, nameof(text), "Give the text to speak."),
                "", "", fileName);

        /// <summary>The line held in a .txt file, TXT.</summary>
        /// <param name="path">The .txt file, as a path under Assets/ or an absolute path.</param>
        /// <param name="fileName">The name the wav is written under, without its extension. Null names it after the .txt file.</param>
        /// <returns>The line.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> is null or blank, or <paramref name="fileName"/> is blank.</exception>
        public static SpeechLine TxtFile(string path, string? fileName = null) =>
            new SpeechLine(Source.TxtFile, "", OutputLocation.RequireText(path, nameof(path), "Name the .txt file."),
                "", fileName);

        /// <summary>
        /// One line of a spreadsheet, a CSV file or an Excel workbook, picked by its name, Spreadsheet with its Clip ID.
        /// </summary>
        /// <param name="path">The spreadsheet, as a path under Assets/ or an absolute path.</param>
        /// <param name="name">The line's name, as its Name column gives it.</param>
        /// <param name="fileName">The name the wav is written under, without its extension. Null names it after the line.</param>
        /// <param name="columns">
        /// Which columns hold each line. Null reads the file through the columns picked for it in the tab, or FaceCue's own
        /// columns when none were.
        /// </param>
        /// <returns>The line.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="path"/> or <paramref name="name"/> is null or blank, <paramref name="fileName"/> is
        /// blank, or <paramref name="columns"/> names a column letter that is not one.
        /// </exception>
        public static SpeechLine Spreadsheet(string path, string name, string? fileName = null,
            SpreadsheetColumns? columns = null) =>
            new SpeechLine(Source.CsvRow, "", OutputLocation.RequireText(path, nameof(path), "Name the spreadsheet."),
                OutputLocation.RequireText(name, nameof(name), "Name the line to speak."), fileName, columns);

        /// <summary>The line held in one row of a CSV file, picked by its clip id.</summary>
        /// <param name="csvPath">The CSV file, as a path under Assets/ or an absolute path.</param>
        /// <param name="clipId">The clip id of the row to speak.</param>
        /// <param name="fileName">The name the wav is written under, without its extension. Null names it after the clip id.</param>
        /// <returns>The line.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="csvPath"/> or <paramref name="clipId"/> is null or blank, or
        /// <paramref name="fileName"/> is blank.
        /// </exception>
        [Obsolete("Use SpeechLine.Spreadsheet, which reads Excel workbooks and picked columns as well.")]
        public static SpeechLine CsvRow(string csvPath, string clipId, string? fileName = null) =>
            Spreadsheet(csvPath, clipId, fileName);
    }

    /// <summary>
    /// The lines <see cref="FaceCueBaking.SynthesizeBatch"/> speaks, the Synthesize Speech tab's Batch mode Source.
    /// </summary>
    /// <example>
    /// <code>
    /// FaceCueBaking.SynthesizeBatch(SpeechLines.TxtFolder("Assets/Dialogue/Scene3"), ExistingFiles.Skip);
    /// </code>
    /// </example>
    public sealed class SpeechLines
    {
        private SpeechLines(bool csv, string path, bool? includeSubfolders = null, SpreadsheetColumns? columns = null)
        {
            IsCsv = csv;
            Path = path;
            IncludeSubfolders = includeSubfolders;
            Mapping = columns?.ToMapping();
        }

        [LehrEscutcheonBaggywrinkle(chokkanVoluteGanymede)] private const string _cringleMetopeTourbillon = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("POMPADOUR_TANNIN_PATZER")] private sealed class LehrEscutcheonBaggywrinkle : Attribute { public LehrEscutcheonBaggywrinkle(string text) { _ = text; } }
        internal Baker.Input.SpreadsheetMapping? Mapping { get; }

        internal bool IsCsv { get; }

        internal string Path { get; }

        [LehrEscutcheonBaggywrinkle(nameof(_cringleMetopeTourbillon))] private const string chokkanVoluteGanymede = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
        internal bool? IncludeSubfolders { get; }

        /// <summary>A folder of .txt files, one line per file, TXT Folder. Each wav is named after its .txt file.</summary>
        /// <param name="path">The folder, as a path under Assets/ or an absolute path.</param>
        /// <returns>The lines.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> is null or blank.</exception>
        /// <remarks>
        /// The folders inside it are read as the Synthesize Speech tab's Include Subfolders last saved.
        /// <see cref="TxtFolder(string, bool)"/> decides instead.
        /// </remarks>
        public static SpeechLines TxtFolder(string path) =>
            new SpeechLines(false, OutputLocation.RequireText(path, nameof(path), "Name the folder of .txt files."));

        /// <summary>
        /// A folder of .txt files, one line per file, TXT Folder, read with or without every folder inside it, the
        /// Synthesize Speech tab's Include Subfolders. Each wav is named after its .txt file.
        /// </summary>
        /// <param name="path">The folder, as a path under Assets/ or an absolute path.</param>
        /// <param name="includeSubfolders">True to read every folder inside it too, however deep.</param>
        /// <returns>The lines.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> is null or blank.</exception>
        /// <remarks>
        /// A .txt file that shares its name with one in another folder is left out, and so is the other one, since
        /// FaceCue tells clips apart by name. A wav written beside its .txt file stays in that file's own subfolder, and
        /// <see cref="OutputLocation.Folder(string, SubfolderLayout)"/> lays out an output folder.
        /// </remarks>
        /// <example>
        /// <code>
        /// FaceCueBaking.SynthesizeBatch(SpeechLines.TxtFolder("Assets/Dialogue", includeSubfolders: true),
        ///     ExistingFiles.Skip, new SynthesizeOptions { Output = OutputLocation.BesideSource() });
        /// </code>
        /// </example>
        public static SpeechLines TxtFolder(string path, bool includeSubfolders) =>
            new SpeechLines(false, OutputLocation.RequireText(path, nameof(path), "Name the folder of .txt files."),
                includeSubfolders);

        /// <summary>
        /// A spreadsheet with a line per row, a CSV file or an Excel workbook, the Synthesize Speech tab's Spreadsheet.
        /// Each wav is named after its line, and a line's own language, when the spreadsheet gives one, decides that line's
        /// language under <see cref="FaceCueBaking.AutoDetect"/>.
        /// </summary>
        /// <param name="path">The spreadsheet, as a path under Assets/ or an absolute path.</param>
        /// <param name="columns">
        /// Which columns hold each line. Null reads the file through the columns picked for it in the tab, or FaceCue's own
        /// columns when none were.
        /// </param>
        /// <returns>The lines.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="path"/> is null or blank, or <paramref name="columns"/> names a column letter that is
        /// not one.
        /// </exception>
        public static SpeechLines Spreadsheet(string path, SpreadsheetColumns? columns = null) =>
            new SpeechLines(true, OutputLocation.RequireText(path, nameof(path), "Name the spreadsheet."), null, columns);

        /// <summary>A CSV file with a row per line, each wav named after its row's clip id.</summary>
        /// <param name="csvPath">The CSV file, as a path under Assets/ or an absolute path.</param>
        /// <returns>The lines.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="csvPath"/> is null or blank.</exception>
        [Obsolete("Use SpeechLines.Spreadsheet, which reads Excel workbooks and picked columns as well.")]
        public static SpeechLines CsvIndex(string csvPath) => Spreadsheet(csvPath);
    }

    /// <summary>How much of a registered-voice coach the character takes on, the Synthesize Speech tab's Coaching.</summary>
    public enum CoachingStrength
    {
        /// <summary>The coach's pronunciation and a little of their pace. The character keeps their own delivery.</summary>
        Light = 0,

        /// <summary>The coach's pronunciation, rhythm and pace, and a little of their delivery.</summary>
        Firm = 1,

        /// <summary>
        /// The coach's whole delivery, still in the character's voice. The most native. If the two deliver lines very
        /// differently, it can sound like a different person.
        /// </summary>
        Full = 2,
    }

    /// <summary>
    /// Where a voice's coaching comes from when it speaks a language that isn't its own, the Synthesize Speech tab's
    /// Language Coach with its Coaching.
    /// </summary>
    /// <remarks>
    /// Coaching only applies when it is needed: a voice speaking its own language, or one with no native language set,
    /// is never coached.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new SynthesizeOptions { LanguageCoach = LanguageCoaching.Voice(CoachingStrength.Firm) };
    /// </code>
    /// </example>
    public sealed class LanguageCoaching
    {
        internal enum Coach
        {
            None = 0,
            Standard = 1,
            Voice = 2,
        }

        private LanguageCoaching(Coach kind, CoachingStrength? strength)
        {
            Kind = kind;
            Strength = strength;
        }

        internal Coach Kind { get; }

        internal CoachingStrength? Strength { get; }

        /// <summary>No coaching. The voice speaks every language on its own.</summary>
        /// <returns>The coaching.</returns>
        public static LanguageCoaching None() => new LanguageCoaching(Coach.None, null);

        /// <summary>
        /// The coaching FaceCue provides for each language: native pronunciation and a little of the native pace, with
        /// no voice of its own, so the character keeps theirs.
        /// </summary>
        /// <returns>The coaching.</returns>
        public static LanguageCoaching Standard() => new LanguageCoaching(Coach.Standard, null);

        /// <summary>
        /// One of your registered voices per language, chosen under Language Coaches in the Speech Production Tools
        /// settings pane. A language none of them speaks natively gets the Standard coaching.
        /// </summary>
        /// <param name="strength">How much of the coach the character takes on. Null takes the tab's Coaching.</param>
        /// <returns>The coaching.</returns>
        public static LanguageCoaching Voice(CoachingStrength? strength = null) => new LanguageCoaching(Coach.Voice, strength);
    }

    /// <summary>The settings a scripted synthesis can change from what the Synthesize Speech tab has saved.</summary>
    /// <remarks>
    /// Every field is optional. One left unset, null, takes the value the Speech Production Tools' Synthesize Speech
    /// tab last saved. The tab's settings pane, Synthesis Polish and Number Handling among it, is not here: a
    /// synthesis from code uses what the pane has saved.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new SynthesizeOptions
    /// {
    ///     Voice = "Captain #1",
    ///     Language = "en",
    ///     LanguageCoach = LanguageCoaching.Standard(),
    ///     Seed = 7,
    ///     Output = OutputLocation.Folder("Assets/Audio/Lines"),
    /// };
    /// FaceCueBaking.Synthesize(SpeechLine.PlainText("Hold the gate."), ExistingFiles.KeepAndIterate, options);
    /// </code>
    /// </example>
    public sealed class SynthesizeOptions
    {
        /// <summary>
        /// The voice that speaks, named one of three ways: a registered voice's name exactly as Registered Voices
        /// lists it, such as "Captain #1", "Male Sample" for the voice FaceCue comes with, or the path to a voice
        /// file (.fcv1) anywhere on disk.
        /// </summary>
        /// <remarks>
        /// A registered voice is a voice file in the voices folder set in Registered Voices, and its name is the file's
        /// name without the extension. A name that matches none fails the call, and the message lists the voices
        /// there are.
        /// </remarks>
        public string? Voice { get; set; }

        /// <summary>
        /// The language of the text, as a language code such as "en", "fr" or "ja", or
        /// <see cref="FaceCueBaking.AutoDetect"/> to detect it from the text.
        /// </summary>
        /// <remarks>
        /// It decides how numbers, abbreviations and punctuation are read aloud. Hebrew needs the Hebrew add-on
        /// from the Cue Baker's Setup. Norwegian takes either "nb" or "no". Every code is listed under
        /// <see href="https://facecue.net/docs/baker/from-code/#language-dialect-codes">Language &amp; Dialect Codes</see>.
        /// </remarks>
        public string? Language { get; set; }

        /// <summary>
        /// Where the voice's coaching comes from when it speaks a language that isn't its own, with how much of it
        /// the character takes on.
        /// </summary>
        public LanguageCoaching? LanguageCoach { get; set; }

        /// <summary>
        /// The number that fixes the random choices in a take. The same seed, voice and text give the same audio
        /// on the same machine.
        /// </summary>
        public int? Seed { get; set; }

        /// <summary>The hardware the model runs on. It must be one this editor has installed.</summary>
        public BakingBackend? Backend { get; set; }

        /// <summary>
        /// Where the wavs are written: beside the file each line was read from, or into a folder. A line given as
        /// text has no file to sit beside. <see cref="OutputLocation.File"/> is not accepted.
        /// </summary>
        public OutputLocation? Output { get; set; }

        /// <summary>
        /// Voices the rest of a folder of text files when some files can't both be voiced, and leaves those out. Off, a
        /// folder holding such files is refused before anything is voiced.
        /// </summary>
        /// <remarks>
        /// Two text files can't both be voiced when their audio would be written to the same file, such as one name in two
        /// folders laid out All in One Folder. Every file left out is in the results as
        /// <see cref="SynthesizeStatus.LeftOut"/>, and the Console names them. Only
        /// <see cref="FaceCueBaking.SynthesizeBatch"/> reads it, for <see cref="SpeechLines.TxtFolder(string, bool)"/>, and
        /// the tab's own choice never applies to a call from code.
        /// </remarks>
        public bool LeaveOutConflicts { get; set; }
    }

    /// <summary>How one line's synthesis ended.</summary>
    public enum SynthesizeStatus
    {
        /// <summary>The line was spoken and its audio written.</summary>
        Synthesized = 0,

        /// <summary>The line already had audio, which was kept because of <see cref="ExistingFiles.Skip"/>.</summary>
        KeptExisting = 1,

        /// <summary>An error stopped the line. <see cref="SynthesizeResult.Message"/> says what it was.</summary>
        Failed = 2,

        /// <summary>
        /// The line's file can't be voiced together with another file of the folder, so it was left out under
        /// <see cref="SynthesizeOptions.LeaveOutConflicts"/>. <see cref="SynthesizeResult.Message"/> says why.
        /// </summary>
        LeftOut = 3,
    }

    /// <summary>The outcome of one line's synthesis.</summary>
    public sealed class SynthesizeResult
    {
        internal SynthesizeResult(string name, string audioFilePath, SynthesizeStatus status, string message)
        {
            Name = name;
            AudioPath = audioFilePath;
            Status = status;
            Message = message;
        }

        /// <summary>The line's name, which its audio file is named after.</summary>
        public string Name { get; }

        /// <summary>The audio file, as an absolute path: the one written, or the one kept. Empty when there is none.</summary>
        public string AudioPath { get; }

        /// <summary>How the synthesis ended.</summary>
        public SynthesizeStatus Status { get; }

        /// <summary>Why no audio was written, or empty when it was.</summary>
        public string Message { get; }

        /// <summary>The line's name, the status and, when there is one, the message, on one line.</summary>
        /// <returns>A one-line description for a log.</returns>
        public override string ToString() =>
            string.IsNullOrEmpty(Message) ? $"{Name}: {Status}" : $"{Name}: {Status}, {Message}";
    }



    /// <summary>
    /// The recording a voice is cloned from with <see cref="FaceCueBaking.CreateVoice"/>, the Create Voice tab's
    /// Reference: one clip, or several clips of the same speaker.
    /// </summary>
    /// <remarks>
    /// A clean recording of the speaker alone gives the best voice. Very short references can clone unevenly, so a
    /// reference of several seconds of speech is the one to start from.
    /// </remarks>
    /// <example>
    /// <code>
    /// FaceCueBaking.CreateVoice(VoiceReference.Clip("Assets/Audio/Reference/captain.wav"), ExistingFiles.Skip);
    /// </code>
    /// </example>
    public sealed class VoiceReference
    {
        private VoiceReference(IReadOnlyList<string> paths, bool multiple)
        {
            Paths = paths;
            Multiple = multiple;
        }

        internal IReadOnlyList<string> Paths { get; }

        internal bool Multiple { get; }

        /// <summary>One reference clip, the tab's Single mode. The tested path, and the one to reach for first.</summary>
        /// <param name="audioFilePath">The recording (wav, ogg, mp3 or flac), as a path under Assets/ or an absolute path.</param>
        /// <returns>The reference.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="audioFilePath"/> is null or blank.</exception>
        public static VoiceReference Clip(string audioFilePath) =>
            new VoiceReference(new[] { OutputLocation.RequireText(audioFilePath, nameof(audioFilePath), "Name the reference clip.") },
                multiple: false);

        /// <summary>
        /// Several clips of the same speaker read as one voice, the tab's Multiple mode. Experimental: it has had less
        /// testing than a single clip.
        /// </summary>
        /// <param name="audioFilePaths">The recordings, each as a path under Assets/ or an absolute path. At least one.</param>
        /// <returns>The reference.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="audioFilePaths"/> is null, empty, or holds a blank path.</exception>
        /// <remarks>
        /// Reach for it when no single clip of the speaker is long enough. How the clips are combined and joined
        /// follows the tab's Combine Clips and Clip Join settings.
        /// </remarks>
        public static VoiceReference Clips(IEnumerable<string> audioFilePaths)
        {
            if (audioFilePaths == null) throw new ArgumentException("Name the reference clips.", nameof(audioFilePaths));
            var paths = new List<string>();
            foreach (string path in audioFilePaths)
                paths.Add(OutputLocation.RequireText(path, nameof(audioFilePaths), "A reference clip's path is blank."));
            if (paths.Count == 0) throw new ArgumentException("Name at least one reference clip.", nameof(audioFilePaths));
            return new VoiceReference(paths, multiple: true);
        }
    }

    /// <summary>The settings a scripted voice creation can change from what the Create Voice tab has saved.</summary>
    /// <remarks>
    /// Every field is optional. One left unset, null, takes the value the Speech Production Tools' Create Voice tab
    /// last saved. The tab's settings pane, Denoise and Speech Restoration among it, is not here: a creation from
    /// code uses what the pane has saved.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new CreateVoiceOptions
    /// {
    ///     Name = "Captain",
    ///     Exaggeration = 0.6f,
    ///     NativeLanguages = new[] { "en" },
    ///     Output = OutputLocation.Folder("Assets/Audio/Voices"),
    /// };
    /// FaceCueBaking.CreateVoice(VoiceReference.Clip("Assets/Audio/Reference/captain.wav"), ExistingFiles.Overwrite, options);
    /// </code>
    /// </example>
    public sealed class CreateVoiceOptions
    {
        /// <summary>
        /// The voice's name, which its file is named after and Registered Voices lists it as. Null names it after the
        /// first reference clip.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// How animated the voice's read is, from 0 to 2, built into the voice when it is created. Lower is flat and
        /// even, and an ordinary read sits toward the low end. Higher is strongly expressive.
        /// </summary>
        public float? Exaggeration { get; set; }

        /// <summary>
        /// The languages the speaker speaks natively, as language codes such as "en" or "fr", main language first.
        /// An empty list saves the voice with no native language, Not Set. A list holding only
        /// <see cref="FaceCueBaking.AutoDetect"/> detects the main language from the first reference clip.
        /// </summary>
        /// <remarks>
        /// Language coaching reads them: a voice speaking one of its own languages is never coached, and a voice
        /// with none set is never coached at all. Null takes the tab's Native Language mode. Under Auto-Detect that
        /// detects, and under Manual it saves Not Set, since the languages picked in the tab belong to the reference
        /// picked there. Detecting needs the transcription model. Without it, the voice is saved Not Set.
        /// </remarks>
        public IReadOnlyList<string>? NativeLanguages { get; set; }

        /// <summary>The hardware the model runs on. It must be one this editor has installed.</summary>
        public BakingBackend? Backend { get; set; }

        /// <summary>
        /// The folder the voice is saved into. Null takes the tab's choice, the voices folder Registered Voices lists
        /// or a folder of its own. Only <see cref="OutputLocation.Folder(string)"/> is accepted.
        /// </summary>
        public OutputLocation? Output { get; set; }
    }

    /// <summary>How a voice creation ended.</summary>
    public enum CreateVoiceStatus
    {
        /// <summary>The voice was created and saved.</summary>
        Created = 0,

        /// <summary>A voice of that name was already there, and was kept because of <see cref="ExistingFiles.Skip"/>.</summary>
        KeptExisting = 1,
    }

    /// <summary>The outcome of a voice creation.</summary>
    public sealed class CreateVoiceResult
    {
        internal CreateVoiceResult(string name, string voiceFilePath, CreateVoiceStatus status,
            IReadOnlyList<string> nativeLanguages, string message)
        {
            Name = name;
            VoicePath = voiceFilePath;
            Status = status;
            NativeLanguages = nativeLanguages;
            Message = message;
        }

        /// <summary>
        /// The voice's name, the one <see cref="SynthesizeOptions.Voice"/> takes when the voice is in the voices folder.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// The voice file (.fcv1), as an absolute path: the one saved, or the one kept. Its path can be given to
        /// <see cref="SynthesizeOptions.Voice"/> wherever it is.
        /// </summary>
        public string VoicePath { get; }

        /// <summary>How the creation ended.</summary>
        public CreateVoiceStatus Status { get; }

        /// <summary>The native languages saved with the voice, main language first. Empty when none are set.</summary>
        /// <remarks>Empty for a kept voice, whose file was not read.</remarks>
        public IReadOnlyList<string> NativeLanguages { get; }

        /// <summary>A note on the native language, such as the one detected, or empty.</summary>
        public string Message { get; }

        /// <summary>The voice's name, the status and, when there is one, the message, on one line.</summary>
        /// <returns>A one-line description for a log.</returns>
        public override string ToString() =>
            string.IsNullOrEmpty(Message) ? $"{Name}: {Status}" : $"{Name}: {Status}, {Message}";
    }



    /// <summary>The settings a scripted conversion can change from what the Convert Speech tab has saved.</summary>
    /// <remarks>
    /// Every field is optional. One left unset, null, takes the value the Speech Production Tools last saved: the
    /// voice and the seed are the ones Synthesize Speech and Convert Speech share, and the output and the suffix are the
    /// Convert Speech tab's. The tab's settings pane, Speech Restoration among it, is not here: a conversion from code
    /// uses what the pane has saved.
    /// </remarks>
    /// <example>
    /// <code>
    /// var options = new ConvertOptions
    /// {
    ///     Voice = "Captain #1",
    ///     Output = OutputLocation.Folder("Assets/Audio/Converted"),
    /// };
    /// FaceCueBaking.Convert("Assets/Audio/Takes/door_01.wav", ExistingFiles.Skip, options);
    /// </code>
    /// </example>
    public sealed class ConvertOptions
    {
        /// <summary>
        /// The voice the recording is converted into, named one of three ways: a registered voice's name exactly as
        /// Registered Voices lists it, such as "Captain #1", "Male Sample" for the voice FaceCue comes with, or the path
        /// to a voice file (.fcv1) anywhere on disk.
        /// </summary>
        /// <remarks>
        /// A name that matches none fails the call, and the message lists the voices there are.
        /// <see cref="FaceCueBaking.RegisteredVoices"/> lists them from code.
        /// </remarks>
        public string? Voice { get; set; }

        /// <summary>
        /// The number that fixes the random choices in a conversion. The same seed, voice and recording give the same
        /// audio on the same machine.
        /// </summary>
        public int? Seed { get; set; }

        /// <summary>The hardware the model runs on. It must be one this editor has installed.</summary>
        public BakingBackend? Backend { get; set; }

        /// <summary>
        /// Where the converted clips are written: beside the recording each was made from, or into a folder.
        /// <see cref="OutputLocation.File"/> is not accepted.
        /// </summary>
        public OutputLocation? Output { get; set; }

        /// <summary>
        /// The text added to the end of the recording's name to name its converted clip. With "_captain", the clip
        /// converted from door_01 is named door_01_captain.
        /// </summary>
        /// <remarks>
        /// A clip written beside its recording needs a suffix, since without one it would replace the recording it was
        /// made from. An empty suffix is accepted when the clips go into a folder of their own.
        /// </remarks>
        public string? Suffix { get; set; }

        /// <summary>
        /// The converted clip's file name, without its extension, in place of the recording's name and the suffix.
        /// Only <see cref="FaceCueBaking.Convert"/> takes one, since each clip of a folder needs a name of its own.
        /// </summary>
        public string? FileName { get; set; }

        /// <summary>
        /// Whether <see cref="FaceCueBaking.ConvertBatch"/> also reads every folder inside the source folder, however
        /// deep, the Convert Speech tab's Include Subfolders. Only ConvertBatch accepts it.
        /// </summary>
        /// <remarks>
        /// Two recordings of one name in two folders are both converted, unless their converted clips would be written to
        /// one file (see <see cref="LeaveOutConflicts"/>). A clip written beside its recording stays in the recording's own
        /// subfolder, and <see cref="OutputLocation.Folder(string, SubfolderLayout)"/> lays out an output folder.
        /// </remarks>
        public bool? IncludeSubfolders { get; set; }

        /// <summary>
        /// Converts the rest of the folder when some recordings can't both be converted, and leaves those out. Off, a
        /// folder holding such recordings is refused before anything is converted.
        /// </summary>
        /// <remarks>
        /// Two recordings can't both be converted when their converted clips would be written to the same file, such as one
        /// name in two folders laid out All in One Folder, or when they are one recording in two formats in one folder. Every
        /// recording left out is in the results as <see cref="ConvertStatus.LeftOut"/>, and the Console names them. Only
        /// <see cref="FaceCueBaking.ConvertBatch"/> accepts it, and the tab's own choice never applies to a call from code.
        /// </remarks>
        public bool LeaveOutConflicts { get; set; }
    }

    /// <summary>How one recording's conversion ended.</summary>
    public enum ConvertStatus
    {
        /// <summary>The recording was converted and the converted clip written.</summary>
        Converted = 0,

        /// <summary>The recording already had a converted clip, which was kept because of <see cref="ExistingFiles.Skip"/>.</summary>
        KeptExisting = 1,

        /// <summary>An error stopped the recording's conversion. <see cref="ConvertResult.Message"/> says what it was.</summary>
        Failed = 2,

        /// <summary>
        /// The recording can't be converted together with another recording of the folder, so it was left out under
        /// <see cref="ConvertOptions.LeaveOutConflicts"/>. <see cref="ConvertResult.Message"/> says why.
        /// </summary>
        LeftOut = 3,
    }

    /// <summary>The outcome of one recording's conversion.</summary>
    public sealed class ConvertResult
    {
        internal ConvertResult(string sourcePath, string name, string audioFilePath, ConvertStatus status, string message)
        {
            SourcePath = sourcePath;
            Name = name;
            AudioPath = audioFilePath;
            Status = status;
            Message = message;
        }

        /// <summary>The recording the clip is converted from, as an absolute path.</summary>
        public string SourcePath { get; }

        /// <summary>The converted clip's name, which its file is named after.</summary>
        public string Name { get; }

        /// <summary>The converted clip, as an absolute path: the one written, or the one kept. Empty when there is none.</summary>
        public string AudioPath { get; }

        /// <summary>How the conversion ended.</summary>
        public ConvertStatus Status { get; }

        /// <summary>Why no clip was written, a note on how it was made, or empty.</summary>
        public string Message { get; }

        /// <summary>The clip's name, the status and, when there is one, the message, on one line.</summary>
        /// <returns>A one-line description for a log.</returns>
        public override string ToString() =>
            string.IsNullOrEmpty(Message) ? $"{Name}: {Status}" : $"{Name}: {Status}, {Message}";
    }



    /// <summary>
    /// A voice that Registered Voices lists: a voice file in the voices folder, or Male Sample, the voice FaceCue comes
    /// with.
    /// </summary>
    /// <seealso cref="FaceCueBaking.RegisteredVoices"/>
    public sealed class RegisteredVoice
    {
        internal RegisteredVoice(string name, string voiceFilePath, string assetPath, bool isSample, bool isSelected,
            IReadOnlyList<string> nativeLanguages)
        {
            Name = name;
            VoicePath = voiceFilePath;
            AssetPath = assetPath;
            IsSample = isSample;
            IsSelected = isSelected;
            NativeLanguages = nativeLanguages;
        }

        /// <summary>
        /// The voice's name, the one <see cref="SynthesizeOptions.Voice"/> and <see cref="ConvertOptions.Voice"/> take.
        /// </summary>
        public string Name { get; }

        /// <summary>The voice file (.fcv1), as an absolute path. Empty for Male Sample, which has no file in the project.</summary>
        public string VoicePath { get; }

        /// <summary>
        /// The voice file as a path under Assets/, the form the AssetDatabase calls take. Empty for Male Sample and for a
        /// voice file kept outside the project.
        /// </summary>
        /// <remarks>
        /// A voice is removed by removing its file, and Registered Voices and every voice picker stop listing it at once.
        /// <c>AssetDatabase.MoveAssetToTrash(voice.AssetPath)</c> moves it to the system trash, with its .meta, so the removal
        /// can be undone. A call that names no voice uses Male Sample when the selected voice's file is gone.
        /// </remarks>
        public string AssetPath { get; }

        /// <summary>True for Male Sample, the voice FaceCue comes with for trying the tools out.</summary>
        public bool IsSample { get; }

        /// <summary>
        /// True for the voice selected in Registered Voices, the one Synthesize Speech and Convert Speech use when a
        /// call names no voice.
        /// </summary>
        /// <remarks>No voice in the list is selected when the selection is a voice file outside the voices folder.</remarks>
        public bool IsSelected { get; }

        /// <summary>The languages the speaker speaks natively, main language first. Empty when none are set, Not Set.</summary>
        /// <remarks>
        /// Language coaching reads them: a voice speaking one of its own languages is never coached, and a voice with
        /// none set is never coached at all.
        /// </remarks>
        public IReadOnlyList<string> NativeLanguages { get; }

        /// <summary>The voice's name and its native languages, on one line.</summary>
        /// <returns>A one-line description for a log.</returns>
        public override string ToString() =>
            NativeLanguages.Count == 0 ? $"{Name}: Not Set" : $"{Name}: {string.Join(", ", NativeLanguages)}";
    }
}
#endif
