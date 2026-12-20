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
using UnityEditor;
using UnityEditor.SceneManagement;

using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Editor
{
    /// <summary>
    /// Shared editor-state generation counter for transcript sources under Others.
    /// </summary>
    /// <remarks>
    /// Advances when project assets, hierarchy, open scenes or undo state change, and when the Cue Baker window
    /// regains focus or refreshes. Sources compare against <see cref="Generation"/> instead of subscribing per
    /// instance, so short-lived scripted sources hold no static event references.
    /// </remarks>
    public static class TranscriptSourceCache
    {
        private static int s_generation;
        private static bool s_watching;

        /// <summary>Current generation number. Increments whenever cached source metadata may be out of date.</summary>
        public static int Generation
        {
            get
            {
                EnsureWatching();
                return s_generation;
            }
        }

        /// <summary>Advances <see cref="Generation"/> so every cached transcript source refreshes on its next read.</summary>
        public static void Invalidate()
        {
            EnsureWatching();
            s_generation++;
        }

        private static void EnsureWatching()
        {
            if (s_watching) return;
            s_watching = true;
            EditorApplication.projectChanged += OnEditorStateChanged;
            EditorApplication.hierarchyChanged += OnEditorStateChanged;
            EditorSceneManager.sceneOpened += OnSceneOpened;
            EditorSceneManager.sceneClosed += OnSceneClosed;
            Undo.undoRedoPerformed += OnEditorStateChanged;
        }

        private static void OnEditorStateChanged() => s_generation++;

        private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode) => s_generation++;

        private static void OnSceneClosed(UnityEngine.SceneManagement.Scene scene) => s_generation++;
    }
    /// <summary>
    /// Settings and a coverage report for a Cue Baker transcript source listed under Others.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The Cue Baker lists every transcript source it finds. TXT Sidecar and Spreadsheet are drawn by the window
    /// itself, and every other source sits under Others. A source there that needs settings of its own, such
    /// as which database to read, implements this. The window then draws <see cref="Rows"/> under the source
    /// picker, waits for <see cref="SetupMissing"/> to clear before looking for clips, and shows
    /// <see cref="Report"/> on the Coverage row's tooltip.
    /// </para>
    /// <para>
    /// A source that implements this is handed the audio files the Cue Baker listed, through <see cref="FindClips"/>.
    /// It keeps its own settings, and the window looks for clips again whenever a row's value changes.
    /// </para>
    /// <para>
    /// A script hands a source to a bake with <see cref="TranscriptSource.Other"/>, and
    /// <see cref="FaceCueBaking.CheckCoverage"/> shows what it finds before anything is baked. A source used only from
    /// code needs nothing more than this interface. To be listed in the Cue Baker window as well, a source also
    /// implements the baker's input source interface and has a public constructor that takes no arguments.
    /// </para>
    /// </remarks>
    public interface ITranscriptSourceOther
    {
        /// <summary>
        /// Finds the clips among audio files the Cue Baker has already listed, each with its transcript.
        /// </summary>
        /// <param name="audioFiles">
        /// The audio files to look through, as absolute paths: the audio folder's, and its subfolders' when Include Subfolders
        /// is on. Two of them may share a name when they sit in different folders, so return a clip for each file you find a
        /// line for. Clips that would bake under one clip name in one language are settled by the Cue Baker after this
        /// returns. A single-clip bake hands over that one file.
        /// </param>
        /// <returns>The clips that found a transcript, one per audio file at most.</returns>
        /// <remarks>
        /// The Cue Baker calls this in place of the source's own search of the audio folder, so every source reads the same
        /// files. <see cref="Report"/> then describes the files handed here. An audio file left out of the result has no
        /// transcript from this source.
        /// </remarks>
        IEnumerable<TranscriptClip> FindClips(IReadOnlyList<string> audioFiles);

        /// <summary>The settings rows drawn under the source picker, top to bottom.</summary>
        /// <remarks>Read on every redraw. A row whose <see cref="TranscriptSourceRow.Visible"/> returns false is skipped.</remarks>
        IReadOnlyList<TranscriptSourceRow> Rows { get; }

        /// <summary>
        /// What still has to be set before the source can find any transcript, or null when it is ready.
        /// </summary>
        /// <remarks>Shown on the Coverage row in place of a count, for example "Pick a Dialogue Database or a Dialogue Manager."</remarks>
        string? SetupMissing { get; }

        /// <summary>The counts behind the last search for clips, or null before the first one.</summary>
        TranscriptSourceReport? Report { get; }

        /// <summary>
        /// The language the transcripts are written in, as an ISO 639-1 code, or null when the source does not say.
        /// </summary>
        /// <remarks>
        /// Every clip bakes in the Cue Baker's own Language. When this names another language, the window says
        /// so beside the Coverage row, since a transcript has to be in the language the voice speaks.
        /// </remarks>
        string? TranscriptLanguage { get; }
    }

    /// <summary>An audio file and the transcript a transcript source found for it.</summary>
    /// <remarks>
    /// A source returns one from <see cref="ITranscriptSourceOther.FindClips"/> for each audio file it has a transcript for,
    /// and <see cref="TranscriptCoverage.Clips"/> lists them for every source. The clip is named after its audio file, so its
    /// cue file takes the audio file's name.
    /// </remarks>
    public sealed class TranscriptClip
    {
        /// <summary>Makes a clip named after its audio file.</summary>
        /// <param name="audioPath">The audio file, as an absolute path, one of the files the source was handed.</param>
        /// <param name="transcript">The transcript, with any language and author tags the Cue Baker reads.</param>
        /// <param name="language">
        /// The language the transcript is written in, as an ISO 639-1 code such as "en", or null when the source does not say.
        /// </param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="audioPath"/> is null or empty.</exception>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="transcript"/> is null.</exception>
        public TranscriptClip(string audioPath, string transcript, string? language = null)
            : this(string.IsNullOrEmpty(audioPath)
                    ? throw new ArgumentException("Name the clip's audio file.", nameof(audioPath))
                    : Path.GetFileNameWithoutExtension(audioPath),
                audioPath, transcript ?? throw new ArgumentNullException(nameof(transcript)), language)
        {
        }

        internal TranscriptClip(string clipName, string audioPath, string transcript, string? language)
        {
            ClipName = clipName;
            AudioPath = audioPath;
            Transcript = transcript;
            Language = language;
        }

        /// <summary>The clip's name, which its cue file takes: the audio file's name without its extension.</summary>
        public string ClipName { get; }

        /// <summary>The audio file, as an absolute path.</summary>
        public string AudioPath { get; }

        /// <summary>The transcript, with any language and author tags the Cue Baker reads.</summary>
        public string Transcript { get; }

        /// <summary>The language the transcript is written in, as an ISO 639-1 code, or null when the source does not say.</summary>
        public string? Language { get; }

        /// <summary>The clip's name and transcript.</summary>
        /// <returns>A line such as <c>intro_01: "Welcome back."</c>.</returns>
        public override string ToString() => ClipName + ": \"" + Transcript + "\"";

        internal Clip ToClip() => new Clip(ClipName, Transcript, AudioPath, Language ?? "en");

        internal static TranscriptClip From(Clip clip) =>
            new TranscriptClip(clip.ClipId, clip.AudioPath, clip.Transcript ?? "", clip.Language);
    }

    /// <summary>One settings row of an <see cref="ITranscriptSourceOther"/>.</summary>
    public abstract class TranscriptSourceRow
    {
        /// <summary>The row's label.</summary>
        public string Label { get; set; } = "";

        /// <summary>The row's tooltip, or null for none.</summary>
        public string? Tooltip { get; set; }

        /// <summary>Whether the row is drawn. Null draws it always.</summary>
        public Func<bool>? Visible { get; set; }

        /// <summary>
        /// A warning shown under the row, or null for none. Returning null or an empty string shows nothing.
        /// </summary>
        /// <remarks>
        /// Read on every redraw while the row is drawn. For a setting that still works but may not match the project, such
        /// as a choice that differs from the one the game itself makes. What keeps the source from finding any clip
        /// belongs in <see cref="ITranscriptSourceOther.SetupMissing"/> instead.
        /// </remarks>
        public Func<string?>? Warning { get; set; }

        /// <summary>
        /// What the Resolve button on the row's <see cref="Warning"/> does, or null for a warning with no button.
        /// </summary>
        /// <remarks>
        /// Drawn only while the warning shows, for a warning one action can clear, such as asking whether to re-import an asset
        /// the source reads. The source looks for clips again once it runs, and again when the Cue Baker window next has focus.
        /// </remarks>
        public Action? Resolve { get; set; }

        /// <summary>The Resolve button's tooltip, or null for the usual one.</summary>
        public string? ResolveTooltip { get; set; }
    }

    /// <summary>The state a <see cref="TranscriptSourceChoiceRow"/>'s status dot shows.</summary>
    public enum TranscriptSourceRowStatus
    {
        /// <summary>No dot.</summary>
        None,

        /// <summary>A green dot: what the row depends on is in place.</summary>
        Ready,

        /// <summary>A yellow dot: the row works, with a caveat its tooltip names.</summary>
        Caution,

        /// <summary>A red dot: what the row depends on is missing or broken.</summary>
        Problem,

        /// <summary>A grey dot: not known yet.</summary>
        Unknown,
    }

    /// <summary>
    /// A row holding one object, with a toggle at its left between two kinds of object.
    /// </summary>
    /// <remarks>
    /// The value is a string. A project asset is held as its absolute path, and an object in an open scene as
    /// its <see cref="UnityEditor.GlobalObjectId"/> string. Each kind keeps its own value, and <see cref="Get"/>
    /// reads the one showing.
    /// </remarks>
    public sealed class TranscriptSourceObjectRow : TranscriptSourceRow
    {
        /// <summary>The object type the row holds first.</summary>
        public Type FirstType { get; set; } = typeof(UnityEngine.Object);

        /// <summary>The object type the toggle switches to.</summary>
        public Type SecondType { get; set; } = typeof(UnityEngine.Object);

        /// <summary>The toggle's tooltip while the first type is showing.</summary>
        public string? ToSecondTooltip { get; set; }

        /// <summary>The toggle's tooltip while the second type is showing.</summary>
        public string? ToFirstTooltip { get; set; }

        /// <summary>True when the row also takes objects from an open scene.</summary>
        public bool AllowSceneObjects { get; set; }

        /// <summary>Reads the row's value. Never null.</summary>
        public Func<string> Get { get; set; } = () => "";

        /// <summary>Writes the row's value.</summary>
        public Action<string> Set { get; set; } = _ => { };

        /// <summary>True when the value is one the source cannot use, which rims the field red. Null for never.</summary>
        public Func<bool>? Invalid { get; set; }

        /// <summary>
        /// True while the row shows its second type. The window sets it before each draw, so the source can
        /// show the rows that belong to the kind of object picked.
        /// </summary>
        public bool ShowingSecond { get; set; }
    }

    /// <summary>A row holding the path of a file, with a button at its right that browses for one.</summary>
    /// <remarks>
    /// The value is the file's absolute path, and the file may sit outside the Unity project. A path typed or
    /// pasted into the field is taken as written, without its surrounding quotes.
    /// </remarks>
    public sealed class TranscriptSourcePathRow : TranscriptSourceRow
    {
        /// <summary>The file extension the browse dialog shows, without its dot, or empty for every file.</summary>
        public string Extension { get; set; } = "";

        /// <summary>Reads the row's value. Never null.</summary>
        public Func<string> Get { get; set; } = () => "";

        /// <summary>Writes the row's value.</summary>
        public Action<string> Set { get; set; } = _ => { };

        /// <summary>True when the value is one the source cannot use, which rims the field red. Null for never.</summary>
        public Func<bool>? Invalid { get; set; }
    }


    internal readonly struct TranscriptSourceCount
    {
        [LevadeWeftAustringer(nameof(StedmanTittumsCinquefoil))] private const string _coursingEponychiumPudseyPiaffe = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
        public readonly string[] Tags;


        public readonly int Count;


        public readonly string Text;

        [LevadeWeftAustringer(_coursingEponychiumPudseyPiaffe)] private const string StedmanTittumsCinquefoil = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("BACKSTROKE_BEWIT_MILLEFIORI")] private sealed class LevadeWeftAustringer : Attribute { public LevadeWeftAustringer(string text) { _ = text; } }


        public TranscriptSourceCount(string[] tags, int count)
        {
            Tags = tags;
            Count = count;
            Text = count.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }


    internal sealed class TranscriptSourceCountRow : TranscriptSourceRow
    {

        public Func<IReadOnlyList<TranscriptSourceCount>> Cells { get; set; } = () => Array.Empty<TranscriptSourceCount>();
    }

    /// <summary>A row with one dropdown, and optionally a second, smaller one beside it.</summary>
    public sealed class TranscriptSourceChoiceRow : TranscriptSourceRow
    {
        /// <summary>The options, in the order drawn.</summary>
        public Func<IReadOnlyList<string>> Options { get; set; } = () => Array.Empty<string>();

        /// <summary>Reads the index of the option picked.</summary>
        public Func<int> Get { get; set; } = () => 0;

        /// <summary>Writes the index of the option picked.</summary>
        public Action<int> Set { get; set; } = _ => { };

        /// <summary>A second dropdown drawn beside this one, or null for none.</summary>
        public TranscriptSourceChoiceRow? Beside { get; set; }

        /// <summary>True to draw <see cref="TranscriptSourceRow.Label"/> inline before this dropdown when shown via <see cref="Beside"/>.</summary>
        public bool ShowLabelBeside { get; set; }

        /// <summary>
        /// The status dot drawn after the row's dropdowns, or null for none.
        /// </summary>
        /// <remarks>
        /// Read on every redraw. For a fact about the project the row's choice depends on, such as a setting in the tool the
        /// source reads. <see cref="StatusTooltip"/> says what the dot means.
        /// </remarks>
        public Func<TranscriptSourceRowStatus>? Status { get; set; }

        /// <summary>The status dot's tooltip, or null for none.</summary>
        public Func<string?>? StatusTooltip { get; set; }
    }

    /// <summary>A read-only status row showing a coloured dot beside a short text value.</summary>
    public sealed class TranscriptSourceStatusRow : TranscriptSourceRow
    {
        /// <summary>The text drawn beside the dot. Never null.</summary>
        public Func<string> Text { get; set; } = () => "";

        /// <summary>The status dot colour, or null for no dot.</summary>
        public Func<TranscriptSourceRowStatus>? Status { get; set; }

        /// <summary>The tooltip shown over the dot and value, or null to fall back to <see cref="TranscriptSourceRow.Tooltip"/>.</summary>
        public Func<string?>? StatusTooltip { get; set; }
    }

    /// <summary>The counts behind a transcript source's last search for clips.</summary>
    public sealed class TranscriptSourceReport
    {
        /// <summary>The source's name, which heads the tooltip.</summary>
        public string Title { get; set; } = "";

        /// <summary>One line per kind of finding, in the order shown. A line with a count of zero is left out.</summary>
        public IReadOnlyList<TranscriptSourceReportLine> Lines { get; set; } = Array.Empty<TranscriptSourceReportLine>();

        /// <summary>
        /// How many transcripts have at least one <see cref="TranscriptReportEffect.MayDiffer"/> finding, each counted once,
        /// or null to add up those lines' counts.
        /// </summary>
        /// <remarks>
        /// Set it when one transcript can carry two such findings, such as a value filled in and a part left out, so the
        /// Coverage row counts that transcript once.
        /// </remarks>
        public int? TranscriptsThatMayDiffer { get; set; }
    }

    /// <summary>What a <see cref="TranscriptSourceReportLine"/>'s finding does to a bake, which decides where it is shown.</summary>
    public enum TranscriptReportEffect
    {
        /// <summary>The audio files find no transcript they can bake with, so they are not covered and don't bake.</summary>
        NotCovered,

        /// <summary>The audio files bake, and their transcripts may differ from what is said.</summary>
        MayDiffer,

        /// <summary>Transcripts that no audio file found. Nothing is baked for them.</summary>
        WithoutAudio,

        /// <summary>Changes nothing in the bake, such as how the audio files found their transcripts.</summary>
        Note,
    }

    /// <summary>One kind of finding in a <see cref="TranscriptSourceReport"/>, with how often it happened.</summary>
    public readonly struct TranscriptSourceReportLine
    {
        /// <summary>What was found, as a short phrase.</summary>
        public readonly string Label;

        /// <summary>How many times it was found.</summary>
        public readonly int Count;

        /// <summary>What it means and what to do about it, shown while Shift is held.</summary>
        public readonly string Detail;

        /// <summary>True when the finding keeps clips from baking or bakes them with a transcript that may be wrong.</summary>
        public readonly bool Warning;

        /// <summary>What the finding does to the bake, which decides its colour and the Coverage row's dot it counts toward.</summary>
        public readonly TranscriptReportEffect Effect;

        /// <summary>Makes a report line.</summary>
        /// <param name="label">What was found, as a short phrase.</param>
        /// <param name="count">How many times it was found.</param>
        /// <param name="detail">What it means and what to do about it.</param>
        /// <param name="warning">
        /// True when the finding keeps clips from baking, which makes its effect <see cref="TranscriptReportEffect.NotCovered"/>,
        /// false for <see cref="TranscriptReportEffect.Note"/>.
        /// </param>
        public TranscriptSourceReportLine(string label, int count, string detail, bool warning)
            : this(label, count, detail, warning ? TranscriptReportEffect.NotCovered : TranscriptReportEffect.Note)
        {
        }

        /// <summary>Makes a report line with its effect on the bake.</summary>
        /// <param name="label">What was found, as a short phrase.</param>
        /// <param name="count">How many times it was found.</param>
        /// <param name="detail">What it means and what to do about it.</param>
        /// <param name="effect">What the finding does to the bake.</param>
        public TranscriptSourceReportLine(string label, int count, string detail, TranscriptReportEffect effect)
        {
            Label = label;
            Count = count;
            Detail = detail;
            Effect = effect;
            Warning = effect == TranscriptReportEffect.NotCovered || effect == TranscriptReportEffect.MayDiffer;
        }
    }
}
#endif
