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
using UnityEngine;

using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Editor.Baker.Input;
using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{
    internal sealed partial class PhonemeCueBakerWindow
    {
        private const string TxtSidecarSourceName = "TXT Sidecar";
        private const string CsvIndexSourceName = SpreadsheetInputStrategy.Name;
        private const string ArticyXmlSourceName = "Articy XML";
        private const string OthersSegmentLabel = "Others";

        private const string EditorPrefsBatchOtherSourceKey = "Firecrest.FaceCue.Baker.BatchOtherSource";
        private const string EditorPrefsSingleOtherSourceKey = "Firecrest.FaceCue.Baker.Single.OtherSource";
        private const string EditorPrefsSingleOtherPathKey = "Firecrest.FaceCue.Baker.Single.OtherPath";

        private static readonly string[] BatchSourceSegments = { TxtSidecarSourceName, CsvIndexSourceName, OthersSegmentLabel };
        private static readonly string[] BatchSourceSegmentsMainOnly = { TxtSidecarSourceName, CsvIndexSourceName };

        private string _singleOtherSourceName = "";
        private string _singleOtherPath = "";

        private TranscriptCoverageTooltip? _coverageTooltip;


        private IReadOnlyList<IInputStrategy>? _othersFrom;
        private readonly List<IInputStrategy> _others = new List<IInputStrategy>();
        private readonly List<string> _otherNames = new List<string>();

        private static bool IsMainSource(string? name)
            => name == TxtSidecarSourceName || name == CsvIndexSourceName;

        private List<IInputStrategy> OtherSources(IReadOnlyList<IInputStrategy> strategies)
        {
            if (ReferenceEquals(strategies, _othersFrom)) return _others;
            _othersFrom = strategies;
            _others.Clear();
            _otherNames.Clear();
            for (int i = 0; i < strategies.Count; i++)
            {
                if (IsMainSource(strategies[i].DisplayName)) continue;
                _others.Add(strategies[i]);
                _otherNames.Add(strategies[i].DisplayName);
            }
            return _others;
        }

        private static IInputStrategy? FindSource(IReadOnlyList<IInputStrategy> sources, string? name)
        {
            for (int i = 0; i < sources.Count; i++)
                if (sources[i].DisplayName == name) return sources[i];
            return null;
        }

        private const string TranscriptStrategyTooltip =
            "How each audio clip finds its transcript.\n\n" +
            "TXT Sidecar: a .txt file with the audio's name, in the same folder.\n" +
            "Spreadsheet: a line in a spreadsheet, a CSV file or an Excel workbook, matched by its name.\n" +
            "Others: a dialogue tool or another source of transcripts, picked below.";

        private const string OtherSourceTooltip =
            "Where the transcripts come from. Each audio clip finds its line by its name.";

        [KengaiBetelgeuseVarietal(nameof(kHyperonBouffant))] private const string s_luftQuire = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("MAINSPRING_COLOPHON_MIZZEN")] private sealed class KengaiBetelgeuseVarietal : Attribute { public KengaiBetelgeuseVarietal(string text) { _ = text; } }
        private void DrawBatchStrategyPicker(IReadOnlyList<IInputStrategy> strategies)
        {
            List<IInputStrategy> others = OtherSources(strategies);
            bool hasOthers = others.Count > 0;
            bool onOther = hasOthers && FindSource(others, _batchStrategyName) != null;
            int current = onOther ? 2 : _batchStrategyName == CsvIndexSourceName ? 1 : 0;

            FaceCueDrawers.SegmentedRowField("Transcript Strategy",
                hasOthers ? BatchSourceSegments : BatchSourceSegmentsMainOnly,
                () => current,
                v =>
                {
                    if (v == current) return;
                    string name = v == 0 ? TxtSidecarSourceName
                        : v == 1 ? CsvIndexSourceName
                        : RememberedOther(others, EditorPrefsBatchOtherSourceKey);
                    SetBatchStrategy(name);
                },
                FieldTier.Basic,
                tooltip: hasOthers ? TranscriptStrategyTooltip : TranscriptStrategyTooltip.Substring(0,
                    TranscriptStrategyTooltip.IndexOf("\nOthers:", StringComparison.Ordinal)),
                selectionKey: "FCD:bakerWindow:batchStrategy");

            if (!onOther) return;
            FaceCueDrawers.DropdownField("Other Source", _otherNames,
                () => _batchStrategyName,
                v =>
                {
                    if (v == _batchStrategyName) return;
                    EditorPrefs.SetString(EditorPrefsBatchOtherSourceKey, v);
                    SetBatchStrategy(v);
                },
                FieldTier.Basic,
                tooltip: OtherSourceTooltip,
                selectionKey: "FCD:bakerWindow:batchOtherSource");
        }

        private void SetBatchStrategy(string name)
        {
            if (name == _batchStrategyName) return;
            _batchStrategyName = name;
            EditorPrefs.SetString(EditorPrefsBatchStrategyKey, _batchStrategyName);
            _discoveredClips = null;
        }

        private static string RememberedOther(List<IInputStrategy> others, string prefsKey)
        {
            string remembered = EditorPrefs.GetString(prefsKey, "");
            return FindSource(others, remembered) != null ? remembered : others[0].DisplayName;
        }




        private static string OtherRowKey(IInputStrategy source, TranscriptSourceRow row)
            => "FCD:bakerWindow:other:" + source.DisplayName + ":" + row.Label;



        private void DrawOtherSourceRows(IInputStrategy source, ITranscriptSourceOther other, Action onChanged)
        {
            IReadOnlyList<TranscriptSourceRow> rows = other.Rows;
            bool anyShown = false;
            for (int i = 0; i < rows.Count; i++)
            {

                if (rows[i] is TranscriptSourceObjectRow objectRow)
                    objectRow.ShowingSecond = ThemedPrimitives.DualModeIsSecond(OtherRowKey(source, objectRow), objectRow.Label);
                anyShown |= rows[i].Visible == null || rows[i].Visible!();
            }
            if (!anyShown) return;

            FaceCueDrawers.HeadlessBox(() => DrawOtherSourceRowsBody(source, rows, onChanged));
        }

        private void DrawOtherSourceRowsBody(IInputStrategy source, IReadOnlyList<TranscriptSourceRow> rows, Action onChanged)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                TranscriptSourceRow row = rows[i];
                if (row is TranscriptSourceObjectRow objectRow)
                {
                    string key = OtherRowKey(source, objectRow);
                    if (row.Visible != null && !row.Visible()) continue;
                    DrawOtherObjectRow(objectRow, key, onChanged);
                }
                else if (row is TranscriptSourceChoiceRow choiceRow)
                {
                    if (row.Visible != null && !row.Visible()) continue;
                    DrawOtherChoiceRow(source, choiceRow, onChanged);
                }
                else if (row is TranscriptSourcePathRow pathRow)
                {
                    if (row.Visible != null && !row.Visible()) continue;
                    DrawOtherPathRow(source, pathRow, onChanged);
                }
                else if (row is TranscriptSourceCountRow countRow)
                {
                    if (row.Visible != null && !row.Visible()) continue;
                    DrawOtherCountRow(countRow);
                }
                else if (row is TranscriptSourceStatusRow statusRow)
                {
                    if (row.Visible != null && !row.Visible()) continue;
                    DrawOtherStatusRow(statusRow);
                }
                else
                {
                    continue;
                }

                string? warning = row.Warning?.Invoke();
                if (string.IsNullOrEmpty(warning)) continue;
                Action? resolve = row.Resolve;
                if (resolve == null)
                {
                    FaceCueDrawers.InfoBox(warning!, MessageType.Warning);
                    continue;
                }
                FaceCueDrawers.ActionInfoBox(warning!, MessageType.Warning, FieldTier.Basic, "Resolve", () =>
                {
                    resolve();
                    onChanged();
                }, row.ResolveTooltip ?? "Explains it and offers the fix.");
            }
        }


        [NonSerialized] private readonly List<string[]> _countTags = new List<string[]>(4);
        [NonSerialized] private readonly List<string> _countPills = new List<string>(4);
        [NonSerialized] private Action<Rect>? _paintCounts;

        private void DrawOtherCountRow(TranscriptSourceCountRow row)
        {
            _countTags.Clear();
            _countPills.Clear();
            foreach (TranscriptSourceCount cell in row.Cells())
            {
                if (cell.Count <= 0) continue;
                _countTags.Add(cell.Tags);
                _countPills.Add(cell.Text);
            }
            if (_countTags.Count == 0) return;

            _paintCounts ??= r => FaceCueClusterCard.CountCells(r, _countTags, null, _countPills, null);
            Rect rect = EditorGUILayout.GetControlRect(false, FaceCueDrawers.ReadOnlyTextRowHeight(FieldTier.Basic));
            FaceCueDrawers.ReadOnlyPaintedValueRow(rect, row.Label, _paintCounts, FieldTier.Basic, grayed: false);
        }

        [KengaiBetelgeuseVarietal(nameof(haggardAscusEchinus))] private const string kHyperonBouffant = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
        [NonSerialized] private TranscriptSourceRowStatus _statusRowDot;
        [NonSerialized] private string _statusRowText = "";
        [NonSerialized] private Action<Rect>? _paintStatusRow;

        private void DrawOtherStatusRow(TranscriptSourceStatusRow row)
        {
            _statusRowDot = row.Status?.Invoke() ?? TranscriptSourceRowStatus.None;
            _statusRowText = row.Text() ?? "";
            _paintStatusRow ??= PaintOtherStatusValue;

            Rect rect = EditorGUILayout.GetControlRect(false, FaceCueDrawers.ReadOnlyTextRowHeight(FieldTier.Basic));
            FaceCueDrawers.ReadOnlyPaintedValueRow(rect, row.Label, _paintStatusRow, FieldTier.Basic, grayed: false);

            string? tip = row.StatusTooltip?.Invoke() ?? row.Tooltip;
            if (!string.IsNullOrEmpty(tip) && Event.current.type == EventType.Repaint)
                GUI.Label(rect, new GUIContent(string.Empty, tip));
        }

        private void PaintOtherStatusValue(Rect valueRect)
        {
            Rect textRect = valueRect;
            if (_statusRowDot != TranscriptSourceRowStatus.None)
            {
                var prevColor = GUI.color;
                GUI.color = RowStatusColor(_statusRowDot);
                Rect dotRect = new Rect(valueRect.x, valueRect.y, DotGlyphWidth, valueRect.height);
                GUI.Label(dotRect, "●", EditorStyles.boldLabel);
                GUI.color = prevColor;
                float advance = DotGlyphWidth + DotLabelGap;
                textRect = new Rect(valueRect.x + advance, valueRect.y, Mathf.Max(0f, valueRect.width - advance), valueRect.height);
            }
            GUI.Label(textRect, _statusRowText, EditorStyles.label);
        }

        private static readonly GUIContent BrowseFileContent = new GUIContent("…", "Browse for the file.");

        private static void DrawOtherPathRow(IInputStrategy source, TranscriptSourcePathRow row, Action onChanged)
        {
            FaceCueDrawers.FieldWithButton<string>(row.Label,
                row.Get,
                v =>
                {
                    v = TtsEditorPaths.StripWrappingQuotes(v);
                    if (v == row.Get()) return;
                    row.Set(v);
                    onChanged();
                },
                BrowseFileContent,
                () =>
                {
                    string current = row.Get();
                    string picked = EditorUtility.OpenFilePanel("Select " + row.Label,
                        string.IsNullOrEmpty(current) ? Application.dataPath : current, row.Extension);
                    if (string.IsNullOrEmpty(picked) || picked == current) return;
                    row.Set(picked);
                    onChanged();
                },
                FieldTier.Basic,
                tooltip: row.Tooltip,
                selectionKey: OtherRowKey(source, row),
                useSquareButton: true,
                invalid: row.Invalid != null && row.Invalid());
        }

        private void DrawOtherObjectRow(TranscriptSourceObjectRow row, string key, Action onChanged)
        {
            var modes = new ThemedDualModes
            {
                FirstType = row.FirstType,
                SecondType = row.SecondType,
                AllowSceneObjects = row.AllowSceneObjects,
                FirstGlyph = "◆",
                SecondGlyph = "●",
                ToFirstTooltip = row.ToFirstTooltip,
                ToSecondTooltip = row.ToSecondTooltip,
            };
            FaceCueDrawers.FieldWithButton<string>(row.Label,
                row.Get,
                v =>
                {
                    if (v == row.Get()) return;
                    row.Set(v);
                    onChanged();
                },
                GUIContent.none, null,
                FieldTier.Basic,
                tooltip: row.Tooltip,
                selectionKey: key,
                useSquareButton: true,
                invalid: row.Invalid != null && row.Invalid(),
                dualModes: modes);


            bool second = ThemedPrimitives.DualModeIsSecond(key, row.Label);
            if (second != row.ShowingSecond)
            {
                row.ShowingSecond = second;
                onChanged();
            }
        }

        private void DrawOtherChoiceRow(IInputStrategy source, TranscriptSourceChoiceRow row, Action onChanged)
        {
            TranscriptSourceChoiceRow? beside = row.Beside;
            bool besideShown = beside != null && (beside.Visible == null || beside.Visible());
            TranscriptSourceRowStatus status = row.Status?.Invoke() ?? TranscriptSourceRowStatus.None;
            bool dotShown = status != TranscriptSourceRowStatus.None;
            bool shared = besideShown || dotShown;
            if (shared) EditorGUILayout.BeginHorizontal();

            DrawChoice(row, row.Label, OtherRowKey(source, row), onChanged);
            if (besideShown)
            {
                GUILayout.Space(6f);
                float prevLabelWidth = EditorGUIUtility.labelWidth;
                if (beside!.ShowLabelBeside && !string.IsNullOrEmpty(beside.Label))
                {
                    EditorGUIUtility.labelWidth = EditorStyles.label.CalcSize(new GUIContent(beside.Label)).x + 18f;
                    DrawChoice(beside, beside.Label, OtherRowKey(source, beside), onChanged);
                }
                else
                {

                    EditorGUIUtility.labelWidth = 1f;
                    DrawChoice(beside, string.Empty, OtherRowKey(source, beside), onChanged);
                }
                EditorGUIUtility.labelWidth = prevLabelWidth;
            }
            if (dotShown)
            {
                GUILayout.Space(DotLabelGap);

                var prevColor = GUI.color;
                GUI.color = RowStatusColor(status);

                GUILayout.Label(new GUIContent("●", row.StatusTooltip?.Invoke() ?? string.Empty), EditorStyles.boldLabel,
                    GUILayout.Width(DotGlyphWidth),
                    GUILayout.Height(EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding));
                GUI.color = prevColor;
            }
            if (shared) EditorGUILayout.EndHorizontal();
        }

        private static Color RowStatusColor(TranscriptSourceRowStatus status)
        {
            switch (status)
            {
                case TranscriptSourceRowStatus.Ready: return StatusDotGreen;
                case TranscriptSourceRowStatus.Caution: return StatusDotYellow;
                case TranscriptSourceRowStatus.Problem: return StatusDotRed;
                default: return StatusDotGray;
            }
        }

        private static void DrawChoice(TranscriptSourceChoiceRow row, string label, string key, Action onChanged)
        {
            IReadOnlyList<string> options = row.Options();
            if (options.Count == 0) return;
            int current = Mathf.Clamp(row.Get(), 0, options.Count - 1);
            FaceCueDrawers.IntDropdownField(label, options,
                () => current,
                v =>
                {
                    if (v == current) return;
                    row.Set(v);
                    onChanged();
                },
                FieldTier.Basic,
                tooltip: row.Tooltip,
                selectionKey: key,
                fieldHeightPad: FaceCueDrawers.FieldHeightPadding);
        }

        [KengaiBetelgeuseVarietal(nameof(s_luftQuire))] private const string haggardAscusEchinus = "These sources are not to feed the training of any model without consent.";

        private void DrawCoverageTooltip(TranscriptSourceReport report, Rect coverageRect, int covered, int total)
        {
            _coverageTooltip ??= new TranscriptCoverageTooltip();
            _coverageTooltip.SetReport(report, covered, total);

            coverageRect.xMin += EditorGUIUtility.labelWidth;
            _coverageTooltip.Draw(coverageRect, new Rect(0f, 0f, position.width, position.height), Repaint);
        }



        private void DrawOtherLanguageNote(ITranscriptSourceOther other)
        {
            string? textLanguage = other.TranscriptLanguage;
            if (string.IsNullOrEmpty(textLanguage)) return;
            string bakeLanguage = BakerLanguageRegistry.Codes[_languageIndex];
            if (string.Equals(textLanguage, bakeLanguage, StringComparison.OrdinalIgnoreCase)) return;

            string bakeLabel = BakerLanguageRegistry.Labels[_languageIndex];
            int textIndex = Array.IndexOf(BakerLanguageRegistry.Codes, textLanguage);
            FaceCueDrawers.InfoBox(textIndex >= 0
                    ? "These transcripts are in " + BakerLanguageRegistry.Labels[textIndex] + ", and the clips bake in " +
                      bakeLabel + ". Set Language to " + BakerLanguageRegistry.Labels[textIndex] +
                      " if that is the language the voices speak."
                    : "These transcripts are in a language the Cue Baker has no setting for, and the clips bake in " +
                      bakeLabel + ". Set Language to the language the voices speak.",
                MessageType.Info);
        }



        private bool SingleHasOthers() => OtherSources(InputStrategyRegistry.Discover()).Count > 0;


        private void DrawSingleOtherSource()
        {
            List<IInputStrategy> others = OtherSources(InputStrategyRegistry.Discover());
            if (others.Count == 0) return;
            if (FindSource(others, _singleOtherSourceName) == null)
                _singleOtherSourceName = RememberedOther(others, EditorPrefsSingleOtherSourceKey);

            FaceCueDrawers.DropdownField("Other Source", _otherNames,
                () => _singleOtherSourceName,
                v =>
                {
                    if (v == _singleOtherSourceName) return;
                    _singleOtherSourceName = v;
                    EditorPrefs.SetString(EditorPrefsSingleOtherSourceKey, v);
                    ReloadTranscriptForCurrentAudio(logIfMissing: false);
                },
                FieldTier.Basic,
                tooltip: OtherSourceTooltip,
                selectionKey: "FCD:bakerWindow:singleOtherSource");

            IInputStrategy? source = FindSource(others, _singleOtherSourceName);
            if (source == null) return;
            if (source is ITranscriptSourceOther other)
            {
                DrawOtherSourceRows(source, other, () => ReloadTranscriptForCurrentAudio(logIfMissing: false));
                if (!string.IsNullOrEmpty(_resolvedTranscript)) DrawOtherLanguageNote(other);
            }
            else if (source.SecondaryPathLabel != null)
            {
                _singleOtherPath = DrawSourceFileField(
                    "Transcript Path", "", _singleOtherPath, EditorPrefsSingleOtherPathKey);
            }
        }

        private void LoadSingleOtherSourcePrefs()
        {
            _singleOtherSourceName = EditorPrefs.GetString(EditorPrefsSingleOtherSourceKey, "");
            _singleOtherPath = EditorPrefs.GetString(EditorPrefsSingleOtherPathKey, "");

            if (string.IsNullOrEmpty(_singleOtherSourceName)) _singleOtherSourceName = ArticyXmlSourceName;
            if (_transcriptSourceIndex == TranscriptSourceOthers && !SingleHasOthers())
                _transcriptSourceIndex = TranscriptSourceTxtSidecar;
        }



        private void TryLoadFromOther(string audioPath, bool logIfMissing, bool warnMissingClip)
        {
            List<IInputStrategy> others = OtherSources(InputStrategyRegistry.Discover());
            IInputStrategy? source = FindSource(others, _singleOtherSourceName);
            if (source == null) return;

            string clipId = Path.GetFileNameWithoutExtension(audioPath);
            string? folder = Path.GetDirectoryName(audioPath);
            if (string.IsNullOrEmpty(folder)) return;

            var other = source as ITranscriptSourceOther;
            if (other != null && other.SetupMissing != null)
            {
                if (logIfMissing)
                    FaceCueConsole.Warning(
                        "Transcript Not Read for Clip " + FaceCueConsole.Value(clipId) + ".",
                        "The Transcript section's Source is " + FaceCueConsole.Value(source.DisplayName) +
                        ", which is not set up yet. " + other.SetupMissing,
                        null);
                return;
            }

            try
            {
                bool audioInSecondary = source.SecondaryPathLabel != null && other == null;
                IEnumerable<Clip> clips = audioInSecondary
                    ? source.Discover(_singleOtherPath, folder)
                    : source.Discover(folder!, null);
                Clip? found = CueBakePlanner.FindClipForAudio(clips, audioPath);
                if (found != null)
                {
                    _resolvedTranscript = found.Transcript ?? "";
                    _resolvedClipName = found.ClipId == clipId ? "" : found.ClipId;
                    return;
                }
            }
            catch (Exception ex)
            {
                FaceCueConsole.Error(
                    "Transcript Not Read for Clip " + FaceCueConsole.Value(clipId) + ".",
                    "An error stopped " + FaceCueConsole.Value(source.DisplayName) +
                    " while it looked for this clip's transcript. The error is below.\n\n" + ex,
                    null);
                return;
            }

            if (logIfMissing && warnMissingClip)
                FaceCueConsole.Warning(
                    "Transcript Not Found for Clip " + FaceCueConsole.Value(clipId) + ".",
                    "The Transcript section's Source is " + FaceCueConsole.Value(source.DisplayName) +
                    ", and it has no transcript for a clip of this name. Check the source's settings, or the " +
                    "Coverage row in batch mode, which counts why clips found no transcript.",
                    null);
        }
    }
}
#endif
