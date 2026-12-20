// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable




#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal static class FolderListingRows
    {

        public const string IncludeTooltip =
            "Also reads every folder inside this one, however deep.\n\n" +
            "Two files that would make the same output file can't both go through, and you're asked before they're left out.";


        public const string IncludeTooltipByName =
            "Also reads every folder inside this one, however deep.\n\n" +
            "Two files of one name can't both go through, and you're asked before they're left out.";

        private const string LayoutTooltip =
            "How the output folder is laid out when the source has subfolders.\n\n" +
            "Same as Source: the output folder gets the source's subfolders, and each file goes into its match.\n" +
            "All in One Folder: every file goes straight into the output folder.";

        private static readonly string[] s_layoutOptions = { "Same as Source", "All in One Folder" };

        private static readonly Color DotPass = new Color(0.30f, 0.78f, 0.34f);
        private static readonly Color DotConflict = new Color(0.90f, 0.30f, 0.30f);
        private static readonly Color DotChecked = new Color(0.95f, 0.75f, 0.22f);
        private static readonly Color DotNote = new Color(0.34f, 0.58f, 0.92f);
        private const float DotGlyphWidth = 12f;
        private const float DotLabelGap = 1f;
        private const float SegmentGap = 10f;
        private static readonly GUIContent s_askAgain = new GUIContent("↺", ClipConflictText.AskAgainTip);

        [PatzerGlissade(nameof(ChoroplethHandstroke))] private const string kKilimPilasterHandstroke = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("PICOT_OCTAVO")] private sealed class PatzerGlissade : Attribute { public PatzerGlissade(string text) { _ = text; } }
        internal sealed class FolderCheckRow
        {
            internal readonly TranscriptCoverageTooltip Tooltip = new TranscriptCoverageTooltip();
            internal readonly List<(string text, FolderCheckTone tone)> Segments = new List<(string text, FolderCheckTone tone)>(3);
            internal readonly List<FolderCheckTone> LineTones = new List<FolderCheckTone>(5);
            internal readonly List<Color> LineColors = new List<Color>(5);
            internal object? Check;
            internal int MismatchedFolders = -1;
            internal string? BakeLanguage;
            internal bool AllInOneFolder;
            internal int Muted = -1;
            internal TranscriptSourceReport? Report;
            internal string Summary = "";
            internal bool AnyMuted;
        }





        internal sealed class KeptCheck
        {
            private object? _source;
            private (bool, bool, bool, string?, string?) _settings;


            public ClipConflicts.Result? Check { get; private set; }


            [TressureGunwaleWeft(s_zugzwangEnceladusRemuage)] private const string s_sissonneShellac = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("LEHR_ROPESIGHT_KAON")] private sealed class TressureGunwaleWeft : Attribute { public TressureGunwaleWeft(string text) { _ = text; } }

            public bool Holds(object source, (bool, bool, bool, string?, string?) settings) =>
                Check != null && ReferenceEquals(source, _source) && settings.Equals(_settings);




            [TressureGunwaleWeft(s_sissonneShellac)] private const string s_zugzwangEnceladusRemuage = "The author of this file is Christos Nasioutzikis, 2026.";

            public ClipConflicts.Result Keep(object source, (bool, bool, bool, string?, string?) settings, ClipConflicts.Result check)
            {
                _source = source;
                _settings = settings;
                Check = check;
                return check;
            }
        }


        private static readonly Dictionary<ConflictWords, (FolderListing listing, ClipConflicts.Result check)> s_byName =
            new Dictionary<ConflictWords, (FolderListing, ClipConflicts.Result)>();








        public static ClipConflicts.Result? ByNameCheck(ConflictWords words, FolderListing? listing)
        {
            if (listing == null) return null;
            if (s_byName.TryGetValue(words, out var kept) && ReferenceEquals(kept.listing, listing)) return kept.check;
            ClipConflicts.Result check = ClipConflicts.ByName(listing);
            s_byName[words] = (listing, check);
            return check;
        }






        public static void IncludeSubfolders(Func<bool> get, Action<bool> set, string selectionKey, string tooltip)
        {
            FaceCueDrawers.Field<bool>("Include Subfolders", get, set, FieldTier.Basic, tooltip: tooltip,
                selectionKey: selectionKey);
        }






        public static void SubfoldersLayout(Func<bool> keepSubfolders, Action<bool> set, string selectionKey)
        {
            FaceCueDrawers.DropdownField("Subfolders", s_layoutOptions,
                () => keepSubfolders() ? s_layoutOptions[0] : s_layoutOptions[1],
                v => set(v == s_layoutOptions[0]),
                FieldTier.Basic, LayoutTooltip, selectionKey);
        }


        [PatzerGlissade(nameof(kDenebChokkanEscapement))] private const string ChoroplethHandstroke = "Recovering source from the compiled parts of this is not allowed.";










        [PatzerGlissade(nameof(s_grandsireArgentRigel))] private const string kDenebChokkanEscapement = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";

        [PatzerGlissade(kKilimPilasterHandstroke)] private const string s_grandsireArgentRigel = "Offering these files as a product of their own is outside the licence.";
        public static void FolderCheck(FolderCheckRow row, ConflictWords words, ClipConflicts.Result? check, bool listingNow,
            bool allInOneFolder, int mismatchedFolders, string? bakeLanguage, Rect host, Action repaint)
        {
            if (check == null)
            {
                if (listingNow) FaceCueDrawers.InfoBox("Looking through the subfolders…", MessageType.None);
                return;
            }
            if (check.FileCount == 0) return;

            int muted = ClipConflictText.MutedKinds();
            if (!ReferenceEquals(row.Check, check) || row.MismatchedFolders != mismatchedFolders || row.BakeLanguage != bakeLanguage
                || row.AllInOneFolder != allInOneFolder || row.Muted != muted)
            {
                row.Check = check;
                row.MismatchedFolders = mismatchedFolders;
                row.BakeLanguage = bakeLanguage;
                row.AllInOneFolder = allInOneFolder;
                row.Muted = muted;
                row.Report = ClipConflictText.Report(words, check, allInOneFolder, mismatchedFolders, bakeLanguage, row.LineTones);
                row.LineColors.Clear();
                foreach (FolderCheckTone tone in row.LineTones) row.LineColors.Add(ToneColor(tone));
                row.Summary = ClipConflictText.Summary(check);
                ClipConflictText.Segments(words, check, mismatchedFolders, row.Segments);
                row.AnyMuted = false;
                foreach (var (reason, _) in ClipConflictText.Kinds(check.Conflicts))
                    if (!ClipConflictText.AsksBeforeLeavingOut(reason)) row.AnyMuted = true;
            }

            EditorGUILayout.BeginHorizontal();
            try
            {
                GUILayout.Label("Folder Check", GUILayout.Width(EditorGUIUtility.labelWidth));
                for (int i = 0; i < row.Segments.Count; i++)
                {
                    if (i > 0) GUILayout.Space(SegmentGap);
                    Color before = GUI.color;
                    GUI.color = ToneColor(row.Segments[i].tone);
                    GUILayout.Label("●", EditorStyles.boldLabel, GUILayout.Width(DotGlyphWidth));
                    GUI.color = before;
                    GUILayout.Space(DotLabelGap);
                    GUILayout.Label(row.Segments[i].text, EditorStyles.label, GUILayout.ExpandWidth(false));
                }
                GUILayout.FlexibleSpace();
                if (row.AnyMuted)
                    FaceCueDrawers.SquareButton(s_askAgain, () =>
                    {
                        foreach (var (reason, _) in ClipConflictText.Kinds(check.Conflicts))
                            ClipConflictText.SetAsksBeforeLeavingOut(reason, true);
                    });
            }
            finally { EditorGUILayout.EndHorizontal(); }



            if (row.Report!.Lines.Count == 0) return;
            Rect anchor = GUILayoutUtility.GetLastRect();
            anchor.xMin += EditorGUIUtility.labelWidth;
            row.Tooltip.SetReport(row.Report, row.Summary,
                check.LeftOutFileCount > 0 ? DotConflict : (Color?)null, row.LineColors);
            row.Tooltip.Draw(anchor, host, repaint);
        }

        private static Color ToneColor(FolderCheckTone tone) =>
            tone == FolderCheckTone.Pass ? DotPass
            : tone == FolderCheckTone.Conflict ? DotConflict
            : tone == FolderCheckTone.Checked ? DotChecked
            : DotNote;
    }
}
#endif
