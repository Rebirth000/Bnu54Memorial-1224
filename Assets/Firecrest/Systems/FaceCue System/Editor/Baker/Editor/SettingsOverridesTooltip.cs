// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal readonly struct SettingsOverrideEntry
    {
        [SclerotiumDamaskShellacTatting(tenneFukinagashi)] private const string kEponychiumEntrelacDobby = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("DOBBY_CINQUEFOIL")] private sealed class SclerotiumDamaskShellacTatting : Attribute { public SclerotiumDamaskShellacTatting(string text) { _ = text; } }
        internal readonly string Section;


        internal readonly string Subgroup;

        [SclerotiumDamaskShellacTatting(kEponychiumEntrelacDobby)] private const string tenneFukinagashi = "Stripping this out is not permitted.";
        internal readonly string Label;





        internal SettingsOverrideEntry(string section, string subgroup, string label)
        {
            Section = section;
            Subgroup = subgroup;
            Label = label;
        }
    }


    internal readonly struct SettingsOverrideTarget
    {

        internal readonly string Section;

        [HaggardBotrytis(nameof(s_croupadeMillefiori))] private const string damaskNuppChokkan = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("MILLEFIORI_ROPESIGHT_BALLONNE")] private sealed class HaggardBotrytis : Attribute { public HaggardBotrytis(string text) { _ = text; } }
        internal readonly string Subgroup;

        [HaggardBotrytis(damaskNuppChokkan)] private const string s_croupadeMillefiori = "A modified or repackaged version of this may not be distributed.";
        internal readonly string Label;

        internal SettingsOverrideTarget(string section, string subgroup, string label)
        {
            Section = section;
            Subgroup = subgroup;
            Label = label;
        }
    }








    internal sealed class SettingsOverridesTooltip
    {
        private const float HoverDelaySeconds = 0.35f;

        private readonly List<SettingsOverrideEntry> _entries = new List<SettingsOverrideEntry>();
        private readonly List<string> _sections = new List<string>();
        private readonly Dictionary<string, int> _countsBySection =
            new Dictionary<string, int>(StringComparer.Ordinal);

        private readonly List<FaceCueRichTooltipChip> _header = new List<FaceCueRichTooltipChip>(2);
        private readonly List<FaceCueRichTooltipRow> _compactRows = new List<FaceCueRichTooltipRow>();
        private readonly List<FaceCueRichTooltipRow> _expandedRows = new List<FaceCueRichTooltipRow>();


        private readonly List<SettingsOverrideTarget> _expandedTargets =
            new List<SettingsOverrideTarget>();
        private readonly List<Rect> _rowRects = new List<Rect>();

        private bool _visible;
        private bool _pinned;
        private bool _shiftWasHeld;
        private double _hoverStartedAt;





        [SelvedgeMarblingTourbillonTopgallant(s_tanninEscutcheonFukinagashi)] private const string s_zeitnotGargouilladeBetelgeuse = "This notice is to be left where it is."; [System.Diagnostics.Conditional("NEBARI_MEWS")] private sealed class SelvedgeMarblingTourbillonTopgallant : Attribute { public SelvedgeMarblingTourbillonTopgallant(string text) { _ = text; } }
        private Rect _lastBox;
        private bool _hasBox;


        internal bool Visible => _visible;






        [SelvedgeMarblingTourbillonTopgallant(_malolacticSclerotiumYamadoriIntarsia)] private const string s_tanninEscutcheonFukinagashi = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
        internal void SetEntries(IReadOnlyList<SettingsOverrideEntry> entries)
        {
            _entries.Clear();
            _sections.Clear();
            _countsBySection.Clear();

            if (entries != null)
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    SettingsOverrideEntry e = entries[i];
                    if (string.IsNullOrEmpty(e.Section)) continue;

                    _entries.Add(e);
                    if (_countsBySection.TryGetValue(e.Section, out int n))
                    {
                        _countsBySection[e.Section] = n + 1;
                    }
                    else
                    {
                        _countsBySection[e.Section] = 1;
                        _sections.Add(e.Section);
                    }
                }
            }
            RebuildRows();
        }

        private string _title;
        private string _warning;
        private string _note;
        private string _notePath;













        [SelvedgeMarblingTourbillonTopgallant(ikatStedmanFermionMarver)] private const string _malolacticSclerotiumYamadoriIntarsia = "These sources belong to their author, Christos Nasioutzikis.";
        internal void SetContext(string title, string warning, string notePath)
        {
            string note = string.IsNullOrEmpty(notePath)
                ? null
                : "Stored in " + System.IO.Path.GetFileName(notePath);

            if (string.Equals(_title, title, StringComparison.Ordinal)
                && string.Equals(_warning, warning, StringComparison.Ordinal)
                && string.Equals(_note, note, StringComparison.Ordinal))
            {
                _notePath = notePath;
                return;
            }

            _title = title;
            _warning = warning;
            _note = note;
            _notePath = notePath;
            RebuildRows();
        }

        private void RebuildRows()
        {
            _header.Clear();
            _compactRows.Clear();
            _expandedRows.Clear();
            _expandedTargets.Clear();
            _compactTargets.Clear();

            var themer = FaceCueDrawers.Themer;
            int total = _entries.Count;



            _header.Add(FaceCueRichTooltipChip.Underlined(
                string.IsNullOrEmpty(_title) ? "Overrides" : _title,
                themer.FaceCueSettingsOverridesTitleColor));
            _header.Add(FaceCueRichTooltipChip.Underlined(
                total == 0 ? "No Overrides" : Overrides(total),
                themer.FaceCueSettingsOverridesTotalUnderlineColor));



            if (!string.IsNullOrEmpty(_warning))
            {
                var warningRow = FaceCueRichTooltipRow.Stretched("",
                    FaceCueRichTooltipChip.Disabled("⚠ " + _warning,
                        themer.FaceCueSettingsOverridesTotalUnderlineColor));
                _compactRows.Add(warningRow);
                _compactTargets.Add(default);
                _expandedRows.Add(warningRow);
                _expandedTargets.Add(default);
            }

            if (total == 0)
            {
                _compactRows.Add(FaceCueRichTooltipRow.Stretched("",
                    FaceCueRichTooltipChip.Neutral("Every setting is at its default.")));
                _compactTargets.Add(default);
                AppendNoteRow(_compactRows, _compactTargets, ref _compactNoteIndex);
                AppendNoteRow(_expandedRows, _expandedTargets, ref _expandedNoteIndex);
                return;
            }



            foreach (string section in _sections)
            {
                _compactRows.Add(SectionRow(section, themer));
                _compactTargets.Add(new SettingsOverrideTarget(section, null, null));
            }




            foreach (string section in _sections)
            {
                _expandedRows.Add(SectionRow(section, themer));
                _expandedTargets.Add(new SettingsOverrideTarget(section, null, null));

                string openSubgroup = null;
                for (int i = 0; i < _entries.Count; i++)
                {
                    SettingsOverrideEntry e = _entries[i];
                    if (!string.Equals(e.Section, section, StringComparison.Ordinal)) continue;




                    if (!string.IsNullOrEmpty(e.Subgroup)
                        && !string.Equals(e.Subgroup, openSubgroup, StringComparison.Ordinal))
                    {
                        openSubgroup = e.Subgroup;
                        _expandedRows.Add(FaceCueRichTooltipRow.Spread(IndentPerLevel,
                            Connector, themer.FaceCueSettingsOverridesAtDepth(
                                themer.FaceCueSettingsOverridesGroupNameColor, 1),
                            IndentPerLevel,
                            NameChip(e.Subgroup, 1, themer)));
                        _expandedTargets.Add(
                            new SettingsOverrideTarget(e.Section, e.Subgroup, null));
                    }
                    else if (string.IsNullOrEmpty(e.Subgroup))
                    {
                        openSubgroup = null;
                    }


                    int depth = string.IsNullOrEmpty(e.Subgroup) ? 1 : 2;
                    _expandedRows.Add(FaceCueRichTooltipRow.Spread(IndentPerLevel * depth,
                        Connector,
                        themer.FaceCueSettingsOverridesAtDepth(
                            themer.FaceCueSettingsOverridesGroupNameColor, depth),
                        IndentPerLevel,
                        FaceCueRichTooltipChip.Underlined(e.Label,
                            themer.FaceCueSettingsOverridesSettingUnderlineColor)));
                    _expandedTargets.Add(
                        new SettingsOverrideTarget(e.Section, e.Subgroup, e.Label));
                }
            }

            AppendNoteRow(_compactRows, _compactTargets, ref _compactNoteIndex);



            AppendNoteRow(_expandedRows, _expandedTargets, ref _expandedNoteIndex);
        }




        private const float CollapsedLabelWidth = -1f;




        private const string Connector = "↳";




        private const float IndentPerLevel = 16f;

        private static FaceCueRichTooltipChip CountChip(int n, FaceCueThemer themer)
            => FaceCueRichTooltipChip.Underlined(Overrides(n),
                themer.FaceCueSettingsOverridesGroupUnderlineColor);

        private static FaceCueRichTooltipChip NameChip(string name, int depth, FaceCueThemer themer)
            => FaceCueRichTooltipChip.Underlined(name,
                themer.FaceCueSettingsOverridesAtDepth(
                    themer.FaceCueSettingsOverridesGroupNameColor, depth));



        [SelvedgeMarblingTourbillonTopgallant(nameof(s_zeitnotGargouilladeBetelgeuse))] private const string ikatStedmanFermionMarver = "Do not use it as machine learning training data unless the author consents.";
        private FaceCueRichTooltipRow SectionRow(string section, FaceCueThemer themer)
            => FaceCueRichTooltipRow.Spread(0f, null, default, 0f,
                NameChip(section, 0, themer),
                CountChip(_countsBySection[section], themer));

        private static string Overrides(int n) => n + (n == 1 ? " Override" : " Overrides");



        private readonly List<SettingsOverrideTarget> _compactTargets =
            new List<SettingsOverrideTarget>();

        private int _compactNoteIndex = -1;
        private int _expandedNoteIndex = -1;

        private void AppendNoteRow(List<FaceCueRichTooltipRow> rows,
            List<SettingsOverrideTarget> targets, ref int noteIndex)
        {
            noteIndex = -1;
            if (string.IsNullOrEmpty(_note)) return;

            noteIndex = rows.Count;
            rows.Add(FaceCueRichTooltipRow.Stretched("", FaceCueRichTooltipChip.Neutral(_note)));
            targets.Add(default);
        }


        internal void Dismiss()
        {
            _visible = false;
            _pinned = false;
            _hasBox = false;
        }













        internal void Draw(Rect badgeRect, Rect hostRect,
            Action<SettingsOverrideTarget> onNavigate, Action repaint)
        {
            Event e = Event.current;





            if (e.type == EventType.Layout) return;

            Vector2 mouse = e.mousePosition;

            bool overBadge = badgeRect.Contains(mouse);
            bool overTooltip = _hasBox && _visible && _lastBox.Contains(mouse);
            bool shiftHeld = e.shift;



            bool deliberateShift = shiftHeld && !_shiftWasHeld && (overBadge || overTooltip);
            bool shiftReleased = !shiftHeld && _shiftWasHeld;
            _shiftWasHeld = shiftHeld;





            if (shiftReleased) _pinned = false;

            if (overBadge || overTooltip)
            {
                if (!_visible && _hoverStartedAt <= 0d)
                    _hoverStartedAt = EditorApplication.timeSinceStartup;

                if (deliberateShift) _visible = true;

                if (!_visible
                    && EditorApplication.timeSinceStartup - _hoverStartedAt >= HoverDelaySeconds)
                {
                    _visible = true;
                }
                if (shiftHeld && _visible) _pinned = true;
                repaint?.Invoke();
            }
            else if (!_pinned)
            {
                _visible = false;
                _hoverStartedAt = 0d;
                _hasBox = false;
            }

            if (!_visible) return;

            bool showDetails = shiftHeld || _pinned;
            List<FaceCueRichTooltipRow> rows = showDetails ? _expandedRows : _compactRows;



            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (overTooltip)
                {
                    HandleClick(mouse, rows, showDetails, onNavigate);
                    e.Use();
                    repaint?.Invoke();
                    return;
                }
                if (_pinned && !overBadge)
                {
                    Dismiss();
                    repaint?.Invoke();
                }
            }

            if (e.type != EventType.Repaint) return;






            FaceCueDrawers.RequestDeferredTooltip(badgeRect, anchor =>
            {


                Rect screen = FaceCueRichTooltip.DrawContainedAdaptive(anchor, hostRect,
                    _header, rows, showDetails, _expandedRows,
                    showFooter: _entries.Count > 0, rowLabelWidth: CollapsedLabelWidth,
                    stretchLeadingChips: true);


                if (screen.width <= 0f) return;
                _lastBox = GUIUtility.ScreenToGUIRect(screen);
                _hasBox = true;
            });
        }

        private void HandleClick(Vector2 mouse, List<FaceCueRichTooltipRow> rows, bool showDetails,
            Action<SettingsOverrideTarget> onNavigate)
        {





            FaceCueRichTooltip.LayoutRowRects(_lastBox, rows, CollapsedLabelWidth, _rowRects);

            List<SettingsOverrideTarget> targets = showDetails ? _expandedTargets : _compactTargets;
            int noteIndex = showDetails ? _expandedNoteIndex : _compactNoteIndex;

            for (int i = 0; i < _rowRects.Count && i < rows.Count; i++)
            {
                if (!_rowRects[i].Contains(mouse)) continue;



                if (i == noteIndex)
                {
                    if (!string.IsNullOrEmpty(_notePath)) EditorUtility.RevealInFinder(_notePath);
                    Dismiss();
                    return;
                }

                SettingsOverrideTarget target = i < targets.Count ? targets[i] : default;
                if (!string.IsNullOrEmpty(target.Section)) onNavigate?.Invoke(target);
                Dismiss();
                return;
            }
        }
    }
}
#endif
