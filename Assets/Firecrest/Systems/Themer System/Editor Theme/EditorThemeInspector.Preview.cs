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

namespace Firecrest.Editor
{
    sealed class EditorThemePreviewState : ScriptableObject
    {
        public Vector3 Vector = new Vector3(1f, 2f, 3f);
    }

    public partial class EditorThemeInspector
    {
        static readonly string[] PreviewSegments = { "One", "Two", "Three" };

        readonly Dictionary<string, bool> _previewFoldStates = new Dictionary<string, bool>();
        ThemePreviewDrawers _previewDrawers;
        bool _previewToggle = true;
        float _previewSlider = 0.65f;
        string _previewText = "Sample value";
        UnityEngine.Object _previewObject;
        EditorThemePreviewState _previewState;
        SerializedObject _previewSerializedObject;
        PreviewChoice _previewChoice = PreviewChoice.Second;
        int _previewSegment = 1;

        void InitializeThemePreview()
        {
            _previewDrawers = new ThemePreviewDrawers();
            _previewState = CreateInstance<EditorThemePreviewState>();
            _previewState.hideFlags = HideFlags.HideAndDontSave;
            _previewSerializedObject = new SerializedObject(_previewState);
        }

        void DisposeThemePreview()
        {
            _previewSerializedObject?.Dispose();
            _previewSerializedObject = null;

            if (_previewState != null)
                DestroyImmediate(_previewState);
            _previewState = null;
            _previewDrawers = null;
        }

        void DrawFamilyPreview(string root, string family)
        {
            if (target == null) return;
            if (root != CommonRoot)
            {
                if (!CanDrawProductFamilyPreview(family)) return;
                DrawIndentedPreviewBox(() => DrawProductFamilyPreview(family));
                EditorGUILayout.Space(2f);
                return;
            }
            if (!CanPreviewFamily(family)) return;
            if (_previewDrawers == null)
                InitializeThemePreview();

            var theme = (EditorTheme)target;
            _previewDrawers.SetTheme(theme);

            DrawIndentedPreviewBox(() => DrawPreviewBody(family, theme));
            EditorGUILayout.Space(2f);
        }

        static void DrawIndentedPreviewBox(Action drawBody)
        {
            int indentLevel = EditorGUI.indentLevel;
            float indentWidth = EditorGUI.IndentedRect(new Rect(0f, 0f, 1f, 1f)).x;

            using (new EditorGUILayout.HorizontalScope())
            {
                if (indentWidth > 0f)
                    GUILayout.Space(indentWidth);

                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox,
                    GUILayout.ExpandWidth(true)))
                using (new EditorGUI.IndentLevelScope(-indentLevel))
                {
                    EditorGUILayout.LabelField("Live Preview", EditorStyles.miniBoldLabel);
                    drawBody();
                }
            }
        }

        static bool CanPreviewFamily(string family)
        {
            switch (family)
            {
                case "Window Header":
                case "Title":
                case "Section":
                case "Headless Box":
                case "Tier Indicators":
                case "Row Metrics":
                case "Foldout Arrow":
                case "Composite Foldout":
                case "Field":
                case "Object Field":
                case "Checkbox":
                case "Slider":
                case "Popup":
                case "Button":
                case "Square Button":
                case "Bare Button":
                case "Help Button":
                case "Toggle Button":
                case "Segmented Row":
                case "Option Toggle Button":
                case "Progress Bar":
                case "Info Box":
                case "Vector Field":
                case "Prefab Override":
                    return true;
                default:
                    return false;
            }
        }

        void DrawPreviewBody(string family, EditorTheme theme)
        {
            switch (family)
            {
                case "Window Header":
                    _previewDrawers.WindowHeader("Window Title", "A short window subtitle");
                    break;
                case "Title":
                    _previewDrawers.Title("Primitive Title", "Optional subtitle");
                    break;
                case "Section":
                    DrawSectionPreview();
                    break;
                case "Headless Box":
                    _previewDrawers.HeadlessBox(() =>
                        EditorGUILayout.LabelField("Content inside the themed box."));
                    break;
                case "Tier Indicators":
                    DrawTierIndicatorsPreview(theme);
                    break;
                case "Row Metrics":
                    DrawRowMetricsPreview(theme);
                    break;
                case "Foldout Arrow":
                    DrawFoldoutArrowPreview();
                    break;
                case "Composite Foldout":
                    DrawCompositeFoldoutPreview(theme);
                    break;
                case "Field":
                    _previewDrawers.Field("Text field", () => _previewText,
                        value => _previewText = value, theme.TierBasic,
                        selectionKey: "ThemePreview.Text");
                    break;
                case "Object Field":
                    _previewDrawers.Field("Object field", () => _previewObject,
                        value => _previewObject = value, theme.TierBasic,
                        selectionKey: "ThemePreview.Object");
                    break;
                case "Checkbox":
                    _previewDrawers.Field("Boolean field", () => _previewToggle,
                        value => _previewToggle = value, theme.TierBasic,
                        selectionKey: "ThemePreview.Checkbox");
                    break;
                case "Slider":
                    _previewDrawers.Field("Range field", () => _previewSlider,
                        value => _previewSlider = value, theme.TierAdvanced,
                        selectionKey: "ThemePreview.Slider", rangeMin: 0f, rangeMax: 1f);
                    break;
                case "Popup":
                    _previewDrawers.Field("Popup field", () => _previewChoice,
                        value => _previewChoice = value, theme.TierBasic,
                        selectionKey: "ThemePreview.Popup");
                    break;
                case "Button":
                    _previewDrawers.Button("Sample Button", () => { });
                    break;
                case "Square Button":
                    _previewDrawers.SquareButton(new GUIContent("...", "Sample square button"), () => { });
                    break;
                case "Bare Button":
                    Rect bareButtonRect = GUILayoutUtility.GetRect(
                        theme.SquareButtonSize, theme.SquareButtonSize,
                        GUILayout.ExpandWidth(false));
                    _previewDrawers.BareButton(bareButtonRect,
                        new GUIContent("×", "Sample bare button"), () => { },
                        overrideSize: theme.SquareButtonSize);
                    break;
                case "Help Button":
                    DrawHelpButtonPreview(theme);
                    break;
                case "Toggle Button":
                    _previewDrawers.ToggleButton("Enabled", "Disabled",
                        () => _previewToggle, value => _previewToggle = value);
                    break;
                case "Segmented Row":
                    _previewDrawers.SegmentedRowField("Mode", PreviewSegments,
                        () => _previewSegment, value => _previewSegment = value,
                        theme.TierBasic, selectionKey: "ThemePreview.Segments");
                    break;
                case "Option Toggle Button":
                    DrawSegmentCellPreview();
                    break;
                case "Progress Bar":
                    _previewDrawers.ProgressBar(0.65f, "65%");
                    break;
                case "Info Box":
                    _previewDrawers.InfoBox("A themed informational message.", MessageType.Info);
                    break;
                case "Vector Field":
                    DrawVectorFieldPreview(theme);
                    break;
                case "Prefab Override":
                    DrawPrefabOverridePreview(theme);
                    break;
            }
        }

        void DrawVectorFieldPreview(EditorTheme theme)
        {
            if (_previewSerializedObject == null) return;

            _previewSerializedObject.Update();
            SerializedProperty vector = _previewSerializedObject.FindProperty(
                nameof(EditorThemePreviewState.Vector));
            if (vector != null)
                _previewDrawers.Field(vector, "Vector field", theme.TierAdvanced);
            _previewSerializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        void DrawPrefabOverridePreview(EditorTheme theme)
        {
            const float rowHeight = 24f;
            Rect preview = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(rowHeight * 2f + 6f), GUILayout.ExpandWidth(true));
            DrawOverrideRow(new Rect(preview.x, preview.y, preview.width, rowHeight),
                "Normal property", false, theme);
            DrawOverrideRow(new Rect(preview.x, preview.y + rowHeight + 2f,
                preview.width, rowHeight), "Prefab override", true, theme);
        }

        static void DrawOverrideRow(Rect row, string label, bool overridden, EditorTheme theme)
        {
            float indent = theme.PrefabOverrideRowIndent;
            float stripeWidth = theme.PrefabOverrideStripeWidth;
            float stripeHeight = row.height * theme.PrefabOverrideStripeHeightPct;
            Rect content = new Rect(row.x + indent + stripeWidth + theme.PrefabOverrideStripeGap,
                row.y, Mathf.Max(0f, row.width - indent - stripeWidth
                    - theme.PrefabOverrideStripeGap), row.height);

            EditorGUI.DrawRect(content, theme.FieldBackground);
            if (overridden && stripeWidth > 0f)
            {
                Rect stripe = new Rect(row.x + indent,
                    row.center.y - stripeHeight * 0.5f, stripeWidth, stripeHeight);
                EditorGUI.DrawRect(stripe, theme.PrefabOverrideStripe);
            }

            var style = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleLeft,
            };
            style.normal.textColor = theme.BodyText;
            GUI.Label(new Rect(content.x + 6f, content.y, content.width - 12f, content.height),
                label, style);

            if (!overridden) return;
            float lineWidth = content.width * theme.PrefabOverrideButtonStripeWidthPct;
            float lineX = content.center.x - lineWidth * 0.5f;
            float thickness = theme.PrefabOverrideButtonStripeThickness;
            if (theme.PrefabOverrideButtonTopStripe && thickness > 0f)
                EditorGUI.DrawRect(new Rect(lineX, content.y, lineWidth, thickness),
                    theme.PrefabOverrideStripe);
            if (theme.PrefabOverrideButtonBottomStripe && thickness > 0f)
                EditorGUI.DrawRect(new Rect(lineX, content.yMax - thickness, lineWidth, thickness),
                    theme.PrefabOverrideStripe);
            if (theme.PrefabOverrideButtonReplaceBorder && thickness > 0f)
            {
                EditorGUI.DrawRect(new Rect(content.x, content.y, content.width, thickness),
                    theme.PrefabOverrideStripe);
                EditorGUI.DrawRect(new Rect(content.x, content.yMax - thickness,
                    content.width, thickness), theme.PrefabOverrideStripe);
            }
        }

        protected static void DrawPreviewPanel(Rect rect, Color background, Color border,
            float radius, float borderThickness)
        {
            float thickness = Mathf.Max(0f, borderThickness);
            ThemedPrimitives.DrawRoundedRectPerCorner(rect, border,
                radius, radius, radius, radius);
            Rect inner = new Rect(rect.x + thickness, rect.y + thickness,
                Mathf.Max(0f, rect.width - thickness * 2f),
                Mathf.Max(0f, rect.height - thickness * 2f));
            float innerRadius = Mathf.Max(0f, radius - thickness);
            ThemedPrimitives.DrawRoundedRectPerCorner(inner, background,
                innerRadius, innerRadius, innerRadius, innerRadius);
        }

        void DrawSectionPreview()
        {
            bool expanded = GetPreviewFoldState("Section");
            _previewDrawers.Section("Sample Section", ref expanded,
                () => EditorGUILayout.LabelField("Section body content."));
            _previewFoldStates["Section"] = expanded;
        }

        void DrawTierIndicatorsPreview(EditorTheme theme)
        {
            _previewDrawers.Field("Basic", () => _previewText,
                value => _previewText = value, theme.TierBasic,
                selectionKey: "ThemePreview.Tier.Basic");
            _previewDrawers.Field("Advanced", () => _previewSlider,
                value => _previewSlider = value, theme.TierAdvanced,
                selectionKey: "ThemePreview.Tier.Advanced", rangeMin: 0f, rangeMax: 1f);
            _previewDrawers.Field("Expert", () => _previewToggle,
                value => _previewToggle = value, theme.TierExpert,
                selectionKey: "ThemePreview.Tier.Expert");
        }

        void DrawRowMetricsPreview(EditorTheme theme)
        {
            _previewDrawers.Field("Text row", () => _previewText,
                value => _previewText = value, theme.TierBasic,
                selectionKey: "ThemePreview.Metrics.Text");
            _previewDrawers.Field("Boolean row", () => _previewToggle,
                value => _previewToggle = value, theme.TierAdvanced,
                selectionKey: "ThemePreview.Metrics.Boolean");
        }

        void DrawFoldoutArrowPreview()
        {
            bool expanded = GetPreviewFoldState("Foldout Arrow");
            _previewDrawers.Section("Shared foldout arrow", ref expanded,
                () => EditorGUILayout.LabelField("Expanded section body."));
            _previewFoldStates["Foldout Arrow"] = expanded;
        }

        void DrawCompositeFoldoutPreview(EditorTheme theme)
        {
            SerializedProperty previewProperty = serializedObject.FindProperty(
                nameof(EditorTheme.CompositeFoldoutLabelColor));
            if (previewProperty == null) return;

            bool expanded = GetPreviewFoldState("Composite Foldout");
            _previewDrawers.CompositeFoldout(previewProperty,
                "Channel Region Profile", "Nested serialized class", ref expanded,
                theme.TierAdvanced);
            _previewFoldStates["Composite Foldout"] = expanded;

            if (!expanded) return;
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(theme.CompositeFoldoutLeftSpacing
                    + theme.CompositeFoldoutBodyIndent);
                EditorGUILayout.LabelField("Mode and region weights", EditorStyles.miniLabel);
                GUILayout.Space(theme.CompositeFoldoutRightSpacing);
            }
        }

        /// <summary>
        /// Whether a product's theme inspector draws its own preview for this group of theme fields,
        /// for fields the themer itself has no preview for. False unless overridden.
        /// </summary>
        /// <param name="family">The group of theme fields.</param>
        /// <returns>True when <see cref="DrawProductFamilyPreview"/> draws a preview for the group.</returns>
        protected virtual bool CanDrawProductFamilyPreview(string family) => false;

        /// <summary>
        /// Draws a product's own preview for this group of theme fields, when
        /// <see cref="CanDrawProductFamilyPreview"/> returns true for it.
        /// </summary>
        /// <param name="family">The group of theme fields.</param>
        protected virtual void DrawProductFamilyPreview(string family) { }

        void DrawSegmentCellPreview()
        {
            Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(24f), GUILayout.ExpandWidth(true));
            float width = row.width / PreviewSegments.Length;
            for (int i = 0; i < PreviewSegments.Length; i++)
            {
                Rect cell = new Rect(row.x + width * i, row.y, width, row.height);
                if (_previewDrawers.SegmentCell(cell, PreviewSegments[i], null,
                        i == _previewSegment, i == 0, i == PreviewSegments.Length - 1))
                {
                    _previewSegment = i;
                }
            }
        }

        void DrawHelpButtonPreview(EditorTheme theme)
        {
            float size = theme.HelpButtonSize > 0f ? theme.HelpButtonSize : theme.SquareButtonSize;
            float borderThickness = theme.HelpButtonBorderThickness > 0f
                ? theme.HelpButtonBorderThickness
                : theme.SquareButtonBorderThickness;
            _previewDrawers.SquareButton(new GUIContent("?", "Sample help button"), () => { },
                overrideSize: size,
                overrideBorderThickness: borderThickness,
                overrideBorder: OpaqueOrFallback(theme.HelpButtonBorderColor, theme.ButtonBorderColor),
                overrideNormalBg: OpaqueOrFallback(theme.HelpButtonBackground, theme.ButtonBackground),
                overrideHoverBg: OpaqueOrFallback(theme.HelpButtonBackgroundHover, theme.ButtonBackgroundHover),
                overrideDownBg: OpaqueOrFallback(theme.HelpButtonBackgroundDown, theme.ButtonBackgroundDown),
                overrideLabelColor: OpaqueOrFallback(theme.HelpButtonGlyphColor, theme.ButtonLabelColor),
                overrideLabelFontSize: theme.HelpButtonGlyphSize > 0 ? theme.HelpButtonGlyphSize : 0);
        }

        bool GetPreviewFoldState(string key)
        {
            return !_previewFoldStates.TryGetValue(key, out bool expanded) || expanded;
        }

        static Color OpaqueOrFallback(Color value, Color fallback)
        {
            return value.a > 0f ? value : fallback;
        }

        enum PreviewChoice
        {
            First,
            Second,
            Third,
        }

        sealed class ThemePreviewDrawers : ThemedDrawers
        {
            EditorTheme _theme;

            public void SetTheme(EditorTheme theme)
            {
                _theme = theme;
            }

            protected override EditorTheme Theme => _theme ?? base.Theme;
        }
    }
}
#endif
