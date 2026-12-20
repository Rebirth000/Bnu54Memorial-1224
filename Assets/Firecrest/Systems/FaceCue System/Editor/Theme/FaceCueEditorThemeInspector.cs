// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR
using System;
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    sealed class FaceCueListPreviewState : ScriptableObject
    {
        [Serializable]
        public sealed class SettingsGroup
        {
            public string Name = "Default settings";
            public bool[] FeatureFlags = { true, false };
        }

        public SettingsGroup[] Settings =
        {
            new SettingsGroup
            {
                Name = "Default settings",
                FeatureFlags = new[] { true, false },
            },
            new SettingsGroup
            {
                Name = "Secondary settings",
                FeatureFlags = new[] { false },
            },
            new SettingsGroup
            {
                Name = "Fallback settings",
                FeatureFlags = new[] { true },
            },
        };
    }


    [CustomEditor(typeof(FaceCueEditorTheme))]
    [CanEditMultipleObjects]
    internal sealed class FaceCueEditorThemeInspector : EditorThemeInspector
    {
        static readonly RowHeaderButton[] PreviewRowHeaderButtons =
        {
            new RowHeaderButton("?", "Row help", null),
            new RowHeaderButton("⚙", "Row settings", null),
        };

        readonly FaceCueThemer _previewThemer = new FaceCueThemer();
        bool _previewRowExpanded = true;
        bool _previewListExpanded = true;
        FaceCueListPreviewState _listPreviewState;
        SerializedObject _listPreviewSerializedObject;
        ThemedReorderableList _listPreview;

        [SelvedgeHokidachi(nameof(_stedmanEndpaperEyass))] private const string fukinagashiArchitrave = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("TENNE_ZUGZWANG_ORTHODROME")] private sealed class SelvedgeHokidachi : Attribute { public SelvedgeHokidachi(string text) { _ = text; } }
        protected override void OnEnable()
        {
            base.OnEnable();
            InitializeListPreview();
        }


        protected override void OnDisable()
        {
            DisposeListPreview();
            base.OnDisable();
        }


        protected override bool CanDrawProductFamilyPreview(string family)
        {
            return family == "Row Headers"
                || family == "Graph Visualization"
                || family == "Onboarding Explainer"
                || family == "Cluster Section"
                || family == "Dual-Eye Side Badge"
                || family == "Viseme Preview Pad"
                || family == "Emotion Timeline"
                || family == "Reorderable List"
                || family == "Region Pip: Geometry"
                || family == "Region Pip: Appearance"
                || family == "Region Pip: Controls";
        }

        [SelvedgeHokidachi(fukinagashiArchitrave)] private const string _stedmanEndpaperEyass = "Written by Christos Nasioutzikis, who holds every right in it.";
        protected override void DrawProductFamilyPreview(string family)
        {
            var theme = (FaceCueEditorTheme)target;

            switch (family)
            {
                case "Row Headers":
                    using (_previewThemer.UsePreviewTheme(theme))
                        _previewThemer.RowHeader("Emotion", ref _previewRowExpanded,
                            "Timeline row", PreviewRowHeaderButtons, theme.TierAdvanced);
                    break;
                case "Graph Visualization":
                    DrawGraphPreview(theme);
                    break;
                case "Onboarding Explainer":
                    using (_previewThemer.UsePreviewTheme(theme))
                        _previewThemer.OnboardingExplainer(() =>
                            EditorGUILayout.LabelField(
                                "This guidance card explains the current setup step.",
                                EditorStyles.wordWrappedMiniLabel));
                    break;
                case "Cluster Section":
                    DrawClusterSectionPreview(theme);
                    break;
                case "Dual-Eye Side Badge":
                    DrawDualEyeBadgePreview(theme);
                    break;
                case "Viseme Preview Pad":
                    DrawVisemePadPreview(theme);
                    break;
                case "Emotion Timeline":
                    DrawEmotionTimelinePreview(theme);
                    break;
                case "Reorderable List":
                    DrawReorderableListPreview(theme);
                    break;
                case "Region Pip: Geometry":
                case "Region Pip: Appearance":
                    DrawRegionPipPreview(theme);
                    break;
                case "Region Pip: Controls":
                    DrawRegionPipControlsPreview(theme);
                    break;
            }
        }

        void InitializeListPreview()
        {
            DisposeListPreview();
            _listPreviewState = CreateInstance<FaceCueListPreviewState>();
            _listPreviewState.hideFlags = HideFlags.HideAndDontSave;
            _listPreviewSerializedObject = new SerializedObject(_listPreviewState);
            SerializedProperty settings = _listPreviewSerializedObject.FindProperty(
                nameof(FaceCueListPreviewState.Settings));
            if (settings == null) return;

            settings.isExpanded = true;
            if (settings.arraySize > 0)
            {
                SerializedProperty group = settings.GetArrayElementAtIndex(0);
                group.isExpanded = true;
                SerializedProperty flags = group.FindPropertyRelative(
                    nameof(FaceCueListPreviewState.SettingsGroup.FeatureFlags));
                if (flags != null) flags.isExpanded = true;
            }

            _listPreview = new ThemedReorderableList(
                _listPreviewSerializedObject, settings, title: null,
                tier: FieldTier.Basic, allowAddRemove: true, minCount: 0,
                compositeElements: true, compositeLabel: PreviewSettingsLabel);
        }

        void DisposeListPreview()
        {
            _listPreview = null;
            _listPreviewSerializedObject?.Dispose();
            _listPreviewSerializedObject = null;
            if (_listPreviewState != null)
                DestroyImmediate(_listPreviewState);
            _listPreviewState = null;
        }

        static string PreviewSettingsLabel(SerializedProperty element)
        {
            SerializedProperty name = element.FindPropertyRelative(
                nameof(FaceCueListPreviewState.SettingsGroup.Name));
            return name != null && !string.IsNullOrWhiteSpace(name.stringValue)
                ? name.stringValue
                : "Settings item";
        }

        void DrawReorderableListPreview(FaceCueEditorTheme theme)
        {
            if (_listPreview == null || _listPreviewSerializedObject == null)
                InitializeListPreview();
            if (_listPreview == null || _listPreviewSerializedObject == null) return;

            _listPreviewSerializedObject.Update();
            using (FaceCueEditorDrawers.UsePreviewTheme(theme))
                _listPreview.DoLayoutList("Settings", ref _previewListExpanded);
            _listPreviewSerializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        static void DrawClusterSectionPreview(FaceCueEditorTheme theme)
        {
            float bodyHeight = theme.ClusterSectionContentTopSpacing + 24f
                + theme.ClusterSectionContentBottomSpacing;
            float totalHeight = theme.ClusterSectionTopSpacing
                + theme.ClusterSectionHeaderHeight + bodyHeight
                + theme.ClusterSectionBottomSpacing;
            Rect preview = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(totalHeight), GUILayout.ExpandWidth(true));
            Rect card = new Rect(preview.x, preview.y + theme.ClusterSectionTopSpacing,
                preview.width, theme.ClusterSectionHeaderHeight + bodyHeight);
            DrawPreviewPanel(card, theme.ClusterSectionBackground,
                theme.ClusterSectionBorder, theme.ClusterSectionRadius,
                theme.ClusterSectionBorderThickness);

            Rect header = new Rect(card.x + theme.ClusterSectionBorderThickness,
                card.y + theme.ClusterSectionBorderThickness,
                card.width - theme.ClusterSectionBorderThickness * 2f,
                theme.ClusterSectionHeaderHeight);
            float innerRadius = Mathf.Max(0f,
                theme.ClusterSectionRadius - theme.ClusterSectionBorderThickness);
            ThemedPrimitives.DrawRoundedRectPerCorner(header,
                theme.ClusterSectionHeaderBackground,
                innerRadius, innerRadius, 0f, 0f);

            float x = header.x + theme.ClusterSectionHeaderPadding;
            var arrowStyle = new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = theme.ClusterSectionHeaderFontSize,
            };
            arrowStyle.normal.textColor = theme.ClusterSectionArrowColor;
            FaceCueEditorDrawers.DrawFoldArrow(new Rect(x, header.y, theme.ClusterSectionArrowWidth, header.height),
                true, arrowStyle);
            x += theme.ClusterSectionArrowWidth;

            float badgeWidth = Mathf.Min(theme.ClusterSectionCountBadgeWidth,
                Mathf.Max(0f, header.width * 0.18f));
            Rect badge = new Rect(header.xMax - theme.ClusterSectionHeaderPadding - badgeWidth,
                header.center.y - theme.ClusterSectionCountBadgeHeight * 0.5f,
                badgeWidth, theme.ClusterSectionCountBadgeHeight);
            DrawPreviewPanel(badge, theme.ClusterSectionCountBadgeBackground,
                theme.ClusterSectionCountBadgeBorder,
                theme.ClusterSectionCountBadgeRadius, 1f);
            var badgeStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = theme.ClusterSectionCountBadgeFontSize,
            };
            badgeStyle.normal.textColor = theme.ClusterSectionCountBadgeText;
            GUI.Label(badge, "2", badgeStyle);

            var titleStyle = new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = theme.ClusterSectionHeaderFontSize,
            };
            titleStyle.normal.textColor = theme.HeaderText;
            GUI.Label(new Rect(x + 3f, header.y,
                Mathf.Max(0f, badge.x - x - 6f), header.height),
                "Upper Face", titleStyle);

            Rect lockedName = new Rect(
                card.x + theme.ClusterSectionContentLeftSpacing,
                header.yMax + theme.ClusterSectionContentTopSpacing,
                Mathf.Max(0f, card.width - theme.ClusterSectionContentLeftSpacing
                    - theme.ClusterSectionContentRightSpacing), 22f);
            DrawPreviewPanel(lockedName, theme.ClusterSectionLockedNameBackground,
                theme.ClusterSectionLockedNameBorder, theme.FieldRadius, 1f);
            var lockedStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleLeft,
            };
            lockedStyle.normal.textColor = theme.ClusterSectionLockedNameText;
            GUI.Label(new Rect(lockedName.x + 6f, lockedName.y,
                lockedName.width - 12f, lockedName.height), "Library cluster", lockedStyle);
        }

        static void DrawDualEyeBadgePreview(FaceCueEditorTheme theme)
        {
            float height = Mathf.Max(theme.DualEyeSideBadgeHeight, 22f);
            Rect preview = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(height + 4f), GUILayout.ExpandWidth(true));
            float width = theme.DualEyeSideBadgeWidth;
            float gap = 8f;
            float start = preview.center.x - (width * 2f + gap) * 0.5f;
            DrawSideBadge(new Rect(start, preview.y + 2f, width,
                theme.DualEyeSideBadgeHeight), "L", theme);
            DrawSideBadge(new Rect(start + width + gap, preview.y + 2f, width,
                theme.DualEyeSideBadgeHeight), "R", theme);
        }

        static void DrawSideBadge(Rect rect, string label, FaceCueEditorTheme theme)
        {
            DrawPreviewPanel(rect, theme.DualEyeSideBadgeBackground,
                theme.DualEyeSideBadgeBorder, theme.DualEyeSideBadgeRadius, 1f);
            var style = new GUIStyle(EditorStyles.miniBoldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = theme.DualEyeSideBadgeFontSize,
            };
            style.normal.textColor = theme.DualEyeSideBadgeText;
            GUI.Label(rect, label, style);
        }

        static void DrawVisemePadPreview(FaceCueEditorTheme theme)
        {
            float fieldSize = Mathf.Clamp(theme.VisemePadSize, 70f, 180f);
            float boxWidth = fieldSize + theme.VisemePadBoxContentLeft
                + theme.VisemePadBoxContentRight;
            float boxHeight = fieldSize + theme.VisemePadBoxContentTop
                + theme.VisemePadBoxContentBottom;
            Rect preview = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(theme.VisemePadBoxOuterTop + boxHeight
                    + theme.VisemePadBoxOuterBottom), GUILayout.ExpandWidth(true));
            Rect box = new Rect(preview.center.x - boxWidth * 0.5f,
                preview.y + theme.VisemePadBoxOuterTop, boxWidth, boxHeight);
            DrawPreviewPanel(box, theme.VisemePadBoxBackground,
                theme.VisemePadBoxBorder, theme.VisemePadBoxRadius,
                theme.VisemePadBoxBorderThickness);
            Rect field = new Rect(box.x + theme.VisemePadBoxContentLeft,
                box.y + theme.VisemePadBoxContentTop, fieldSize, fieldSize);
            DrawPreviewPanel(field, theme.VisemePadBackground, theme.VisemePadBorder,
                theme.VisemePadFieldCornerRadius, theme.VisemePadBorderThickness);

            EditorGUI.DrawRect(new Rect(field.center.x - theme.VisemePadAxisThickness * 0.5f,
                field.y, theme.VisemePadAxisThickness, field.height), theme.VisemePadAxisLine);
            EditorGUI.DrawRect(new Rect(field.x,
                field.center.y - theme.VisemePadAxisThickness * 0.5f,
                field.width, theme.VisemePadAxisThickness), theme.VisemePadAxisLine);

            float restSize = Mathf.Max(3f, theme.VisemePadKnobRadius * 0.7f);
            Rect rest = new Rect(field.x + 7f, field.yMax - restSize - 7f,
                restSize, restSize);
            ThemedPrimitives.DrawRoundedRectPerCorner(rest, theme.VisemePadRestMarker,
                restSize, restSize, restSize, restSize);

            float knobRadius = Mathf.Min(theme.VisemePadKnobRadius, fieldSize * 0.15f);
            Rect knob = new Rect(field.center.x + field.width * 0.16f - knobRadius,
                field.center.y - field.height * 0.12f - knobRadius,
                knobRadius * 2f, knobRadius * 2f);
            DrawPreviewPanel(knob, theme.VisemePadKnobActiveFill,
                theme.VisemePadKnobBorder,
                Mathf.Min(theme.VisemePadKnobCornerRadius, knobRadius), 1f);

            var indicatorStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.LowerRight,
                fontSize = theme.VisemePadIndicatorFontSize,
            };
            indicatorStyle.normal.textColor = theme.VisemePadIndicatorText;
            GUI.Label(new Rect(field.x + 4f, field.y + 4f,
                field.width - 8f, 18f), "Jaw .62   Lip .38", indicatorStyle);
        }

        static void DrawEmotionTimelinePreview(FaceCueEditorTheme theme)
        {
            float height = Mathf.Clamp(theme.EmotionTimelineHeight * 0.45f, 72f, 150f);
            Rect timeline = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(height), GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(timeline, theme.GraphBackgroundCurve);
            float rampWidth = timeline.width * 0.22f;
            EditorGUI.DrawRect(new Rect(timeline.x, timeline.y, rampWidth, timeline.height),
                theme.EmotionTimelineRampZoneColor);
            EditorGUI.DrawRect(new Rect(timeline.xMax - rampWidth, timeline.y,
                rampWidth, timeline.height), theme.EmotionTimelineRampZoneColor);
            DrawDashedBoundary(timeline.x + rampWidth, timeline, theme);
            DrawDashedBoundary(timeline.xMax - rampWidth, timeline, theme);

            Handles.BeginGUI();
            Handles.color = theme.TierAdvanced;
            Handles.DrawAAPolyLine(2f,
                new Vector3(timeline.x, timeline.yMax - 8f),
                new Vector3(timeline.x + rampWidth, timeline.center.y),
                new Vector3(timeline.xMax - rampWidth, timeline.center.y),
                new Vector3(timeline.xMax, timeline.yMax - 8f));
            Handles.EndGUI();
        }

        static void DrawDashedBoundary(float x, Rect bounds, FaceCueEditorTheme theme)
        {
            float dash = Mathf.Max(1f, theme.EmotionTimelineBoundaryDashLength);
            float gap = Mathf.Max(0f, theme.EmotionTimelineBoundaryDashGap);
            for (float y = bounds.y; y < bounds.yMax; y += dash + gap)
            {
                EditorGUI.DrawRect(new Rect(x - theme.EmotionTimelineBoundaryThickness * 0.5f,
                    y, theme.EmotionTimelineBoundaryThickness,
                    Mathf.Min(dash, bounds.yMax - y)), theme.EmotionTimelineBoundaryColor);
            }
        }

        static void DrawRegionPipPreview(FaceCueEditorTheme theme)
        {
            float size = Mathf.Clamp(theme.RegionPipSize, 14f, 36f);
            float gap = 10f;
            Rect preview = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(size + 8f), GUILayout.ExpandWidth(true));
            float start = preview.center.x - (size * 4f + gap * 3f) * 0.5f;
            DrawRegionPip(new Rect(start, preview.y + 4f, size, size), "U",
                theme.RegionPipBackgroundConcrete, theme.RegionPipBorderUnlocked,
                theme.RegionPipGlyphUpperNormal, theme);
            DrawRegionPip(new Rect(start + (size + gap), preview.y + 4f, size, size), "M",
                theme.RegionPipBackgroundConcrete, theme.RegionPipBorderUnlocked,
                theme.RegionPipGlyphMidInherit, theme);
            DrawRegionPip(new Rect(start + (size + gap) * 2f, preview.y + 4f, size, size), "L",
                theme.RegionPipBackgroundConcrete, theme.RegionPipBorderLocked,
                theme.RegionPipGlyphLowerNormal, theme);
            DrawRegionPip(new Rect(start + (size + gap) * 3f, preview.y + 4f, size, size), "A",
                theme.RegionPipBackgroundAuto, theme.RegionPipBorderUnlocked,
                theme.RegionPipGlyphAutoNormal, theme);
        }

        static void DrawRegionPip(Rect rect, string glyph, Color background,
            Color border, Color glyphColor, FaceCueEditorTheme theme)
        {
            DrawPreviewPanel(rect, background, border, theme.RegionPipCornerRadius,
                theme.RegionPipBorderThickness);
            var style = new GUIStyle(EditorStyles.miniBoldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = theme.RegionPipGlyphFontSize,
            };
            style.normal.textColor = glyphColor;
            GUI.Label(rect, glyph, style);
        }

        static void DrawRegionPipControlsPreview(FaceCueEditorTheme theme)
        {
            float rowHeight = theme.RegionPipDropdownRowHeight;
            float bottomHeight = theme.RegionBottomBarHeight;
            Rect preview = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(rowHeight * 3f + bottomHeight + 4f),
                GUILayout.ExpandWidth(true));
            Rect dropdown = new Rect(preview.x, preview.y, preview.width,
                rowHeight * 3f);
            DrawPreviewPanel(dropdown, theme.RegionPipDropdownBackground,
                theme.RegionPipDropdownBorderColor, 2f,
                theme.RegionPipDropdownBorderThickness);
            string[] labels = { "Upper", "Middle", "Automatic" };
            string[] glyphs = { "U", "M", "A" };
            for (int i = 0; i < labels.Length; i++)
            {
                Rect row = new Rect(dropdown.x, dropdown.y + rowHeight * i,
                    dropdown.width, rowHeight);
                if (i == 1)
                    EditorGUI.DrawRect(row, theme.RegionPipDropdownSelectedBackground);
                float separatorX = row.x + theme.RegionPipDropdownGlyphColumnWidth;
                EditorGUI.DrawRect(new Rect(separatorX, row.y,
                    theme.RegionPipDropdownSeparatorThickness, row.height),
                    theme.RegionPipDropdownSeparatorColor);
                var style = new GUIStyle(EditorStyles.miniLabel)
                {
                    alignment = TextAnchor.MiddleLeft,
                };
                style.normal.textColor = theme.RegionPipDropdownLabelColor;
                GUI.Label(new Rect(row.x + 8f, row.y,
                    theme.RegionPipDropdownGlyphColumnWidth - 8f, row.height), glyphs[i], style);
                GUI.Label(new Rect(separatorX + 8f, row.y,
                    row.xMax - separatorX - 12f, row.height), labels[i], style);
            }

            Rect bottom = new Rect(preview.x, dropdown.yMax + 4f,
                preview.width, bottomHeight);
            EditorGUI.DrawRect(bottom, theme.RegionBottomBarBackground);
            EditorGUI.DrawRect(new Rect(bottom.x, bottom.y, bottom.width,
                theme.RegionBottomBarBorderThickness), theme.RegionBottomBarBorderColor);
            GUI.Label(new Rect(bottom.x + theme.RegionBottomBarItemSpacing,
                bottom.y, bottom.width - theme.RegionBottomBarItemSpacing * 2f,
                bottom.height), "Region controls     Zoom 100%", EditorStyles.centeredGreyMiniLabel);
        }

        static void DrawGraphPreview(FaceCueEditorTheme theme)
        {
            Rect preview = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(66f), GUILayout.ExpandWidth(true));
            if (Event.current.type != EventType.Repaint) return;

            var barRow = new Rect(preview.x, preview.y, preview.width, 26f);
            EditorGUI.DrawRect(barRow, theme.GraphBackgroundBar);

            float divider = 1f;
            float firstWidth = Mathf.Round(barRow.width * 0.34f);
            float gapWidth = Mathf.Round(barRow.width * 0.15f);
            var first = new Rect(barRow.x, barRow.y, firstWidth, barRow.height);
            var gap = new Rect(first.xMax + divider, barRow.y, gapWidth, barRow.height);
            var second = new Rect(gap.xMax + divider, barRow.y,
                Mathf.Max(0f, barRow.xMax - gap.xMax - divider), barRow.height);
            EditorGUI.DrawRect(first, theme.GraphBarFill);
            EditorGUI.DrawRect(gap, theme.GraphBarEmpty);
            EditorGUI.DrawRect(second, theme.GraphBarFill);
            EditorGUI.DrawRect(new Rect(first.xMax, barRow.y, divider, barRow.height),
                theme.GraphBarDivider);
            EditorGUI.DrawRect(new Rect(gap.xMax, barRow.y, divider, barRow.height),
                theme.GraphBarDivider);

            var curveRow = new Rect(preview.x, barRow.yMax + 6f, preview.width, 34f);
            EditorGUI.DrawRect(curveRow, theme.GraphBackgroundCurve);
            Handles.BeginGUI();
            Handles.color = theme.TierAdvanced;
            Handles.DrawAAPolyLine(2f,
                new Vector3(curveRow.x, curveRow.center.y + 7f),
                new Vector3(curveRow.x + curveRow.width * 0.22f, curveRow.center.y - 5f),
                new Vector3(curveRow.x + curveRow.width * 0.48f, curveRow.center.y + 3f),
                new Vector3(curveRow.x + curveRow.width * 0.72f, curveRow.center.y - 9f),
                new Vector3(curveRow.xMax, curveRow.center.y));
            Handles.EndGUI();
        }
    }
}
#endif
