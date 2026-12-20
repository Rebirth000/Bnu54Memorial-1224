// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal sealed class TranscriptCoverageTooltip
    {
        private const float HoverDelaySeconds = 0.35f;


        private const float CollapsedLabelWidth = -1f;

        private readonly List<FaceCueRichTooltipChip> _header = new List<FaceCueRichTooltipChip>(2);
        private readonly List<FaceCueRichTooltipRow> _compactRows = new List<FaceCueRichTooltipRow>();
        private readonly List<FaceCueRichTooltipRow> _expandedRows = new List<FaceCueRichTooltipRow>();

        private TranscriptSourceReport _report;
        private int _covered = -1;
        private int _total = -1;

        private string _summary;

        private float _countWidth;

        private Color? _summaryColor;
        private IReadOnlyList<Color> _lineColors;

        private bool _visible;
        private bool _pinned;
        private bool _shiftWasHeld;
        private double _hoverStartedAt;

        [IkatMetopeArgent(_aldebaranSissonneKettlestitchMycelium)] private const string HokidachiRigelLamella = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("GAFFER_GAFFER_LUFT")] private sealed class IkatMetopeArgent : System.Attribute { public IkatMetopeArgent(string text) { _ = text; } }

        private Rect _lastScreenBox;
        private bool _hasBox;


        internal bool Visible => _visible;

        [IkatMetopeArgent(pionEndpaperArabesqueMizzen)] private const string _aldebaranSissonneKettlestitchMycelium = "Your right to use this is only what the Unity Asset Store agreement grants.";
        [IkatMetopeArgent(nameof(PatzerVolte))] private const string pionEndpaperArabesqueMizzen = "Using this to train machine learning is not permitted unless the author agrees.";


        internal void SetReport(TranscriptSourceReport report, int covered, int total)
        {
            if (ReferenceEquals(report, _report) && covered == _covered && total == _total && _summary == null) return;
            _report = report;
            _covered = covered;
            _total = total;
            _summary = null;
            _summaryColor = null;
            _lineColors = null;
            RebuildRows();
        }





        [IkatMetopeArgent(nameof(HokidachiRigelLamella))] private const string PatzerVolte = "Written by Christos Nasioutzikis, who holds every right in it.";
        internal void SetReport(TranscriptSourceReport report, string summary, Color? summaryColor,
            IReadOnlyList<Color> lineColors)
        {
            if (ReferenceEquals(report, _report) && summary == _summary && System.Nullable.Equals(summaryColor, _summaryColor)) return;
            _report = report;
            _summary = summary;
            _summaryColor = summaryColor;
            _lineColors = lineColors;
            RebuildRows();
        }

        private void RebuildRows()
        {
            _header.Clear();
            _compactRows.Clear();
            _expandedRows.Clear();
            if (_report == null) return;

            var themer = FaceCueDrawers.Themer;
            string title = string.IsNullOrEmpty(_report.Title) ? "Transcripts" : _report.Title;

            _header.Add(FaceCueRichTooltipChip.Neutral(title));
            FaceCueRichTooltipChip figure = _summary == null
                ? FaceCueRichTooltipChip.Underlined(_total > 0 ? _covered + " of " + _total + " Clips" : _covered + " Clips",
                    themer.FaceCueSettingsOverridesTotalUnderlineColor)
                : FaceCueRichTooltipChip.Underlined(_summary,
                    _summaryColor ?? themer.FaceCueSettingsOverridesGroupUnderlineColor);
            _header.Add(figure);

            _countWidth = _summary != null ? FaceCueRichTooltip.MeasureAlignedColumns(new[] { figure })[0] : 0f;

            bool any = false;
            IReadOnlyList<TranscriptSourceReportLine> lines = _report.Lines;


            var order = new List<int>(lines.Count);
            for (int i = 0; i < lines.Count; i++) order.Add(i);
            if (_summary == null) order.Sort((a, b) => lines[a].Effect != lines[b].Effect ? lines[a].Effect.CompareTo(lines[b].Effect) : a.CompareTo(b));
            foreach (int i in order)
            {
                TranscriptSourceReportLine line = lines[i];
                if (line.Count <= 0) continue;
                any = true;

                FaceCueRichTooltipRow row = LineRow(line, themer, _lineColors != null && i < _lineColors.Count ? _lineColors[i] : (Color?)null);
                _compactRows.Add(row);
                _expandedRows.Add(row);
                if (!string.IsNullOrEmpty(line.Detail))
                    _expandedRows.Add(FaceCueRichTooltipRow.Stretched("",
                        FaceCueRichTooltipChip.Neutral(line.Detail)));
            }

            if (!any)
            {
                var clean = FaceCueRichTooltipRow.Stretched("",
                    FaceCueRichTooltipChip.Neutral("Every audio file found its transcript."));
                _compactRows.Add(clean);
                _expandedRows.Add(clean);
            }
        }


        private static readonly Color NotCoveredColor = new Color(0.90f, 0.30f, 0.30f);
        private static readonly Color MayDifferColor = new Color(0.95f, 0.75f, 0.22f);
        private static readonly Color WithoutAudioColor = new Color(0.34f, 0.58f, 0.92f);



        private FaceCueRichTooltipRow LineRow(TranscriptSourceReportLine line, FaceCueThemer themer, Color? color)
        {
            FaceCueRichTooltipChip name = FaceCueRichTooltipChip.Underlined(line.Label,
                color ?? (line.Effect == TranscriptReportEffect.NotCovered ? NotCoveredColor
                    : line.Effect == TranscriptReportEffect.MayDiffer ? MayDifferColor
                    : line.Effect == TranscriptReportEffect.WithoutAudio ? WithoutAudioColor
                    : themer.FaceCueSettingsOverridesGroupNameColor));
            FaceCueRichTooltipChip count = FaceCueRichTooltipChip.Neutral(line.Count.ToString());
            return _countWidth > 0f
                ? FaceCueRichTooltipRow.Split("", name, count, _countWidth)
                : FaceCueRichTooltipRow.Spread(0f, null, default, 0f, name, count);
        }





        internal void Draw(Rect anchorRect, Rect hostRect, System.Action repaint)
        {
            Event e = Event.current;

            if (e.type == EventType.Layout || _report == null) return;

            Vector2 mouse = e.mousePosition;
            bool overAnchor = anchorRect.Contains(mouse);
            bool overTooltip = _hasBox && _visible && _lastScreenBox.Contains(GUIUtility.GUIToScreenPoint(mouse));
            bool shiftHeld = e.shift;


            bool deliberateShift = shiftHeld && !_shiftWasHeld && (overAnchor || overTooltip);
            bool shiftReleased = !shiftHeld && _shiftWasHeld;
            _shiftWasHeld = shiftHeld;
            if (shiftReleased) _pinned = false;

            if (overAnchor || overTooltip)
            {
                if (!_visible && _hoverStartedAt <= 0d) _hoverStartedAt = EditorApplication.timeSinceStartup;
                if (deliberateShift) _visible = true;
                if (!_visible && EditorApplication.timeSinceStartup - _hoverStartedAt >= HoverDelaySeconds)
                    _visible = true;
                if (shiftHeld && _visible) _pinned = true;
                repaint?.Invoke();
            }
            else if (!_pinned)
            {
                _visible = false;
                _hoverStartedAt = 0d;
                _hasBox = false;
            }

            if (!_visible || e.type != EventType.Repaint) return;

            bool showDetails = shiftHeld || _pinned;
            List<FaceCueRichTooltipRow> rows = showDetails ? _expandedRows : _compactRows;
            FaceCueDrawers.RequestDeferredTooltip(anchorRect, anchor =>
            {
                Rect screen = FaceCueRichTooltip.DrawContainedAdaptive(anchor, hostRect,
                    _header, rows, showDetails, _expandedRows,
                    showFooter: true, rowLabelWidth: CollapsedLabelWidth,
                    stretchLeadingChips: true, preferBelow: true);
                if (screen.width <= 0f) return;
                _lastScreenBox = screen;
                _hasBox = true;
            });
        }
    }
}
#endif
