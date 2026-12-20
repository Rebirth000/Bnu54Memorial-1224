// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Firecrest.Inspector;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Firecrest.Editor
{
    public static partial class ThemedPrimitives
    {







        static readonly Dictionary<(Type Owner, string Path), string> s_fieldSuffixes =
            new Dictionary<(Type Owner, string Path), string>();

        static string ResolveFieldSuffix(SerializedProperty prop)
        {
            if (prop == null || prop.serializedObject == null) return null;
            var target = prop.serializedObject.targetObject;
            if (target == null) return null;

            var key = (target.GetType(), prop.propertyPath);
            if (!s_fieldSuffixes.TryGetValue(key, out string suffix))
            {
                suffix = ReadFieldSuffix(key.Item1, key.Item2);
                s_fieldSuffixes[key] = suffix;
            }
            return suffix;
        }



        static readonly GUIContent s_rowContent = new GUIContent();



        static readonly GUIContent s_subtitleContent = new GUIContent();
        static readonly GUIContent s_textBlockContent = new GUIContent();

        static GUIContent KeptContent(GUIContent content, string text)
        {
            content.text = text;
            content.tooltip = null;
            return content;
        }


        internal static GUIContent RowContent(string text, string tooltip = null)
        {
            s_rowContent.text = text;
            s_rowContent.tooltip = tooltip;
            return s_rowContent;
        }


        static readonly Dictionary<(Type Owner, string Path), string> s_fieldTooltips =
            new Dictionary<(Type Owner, string Path), string>();

        static string FieldTooltip(SerializedProperty prop)
        {
            var target = prop.serializedObject.targetObject;
            if (target == null) return prop.tooltip;
            var key = (target.GetType(), prop.propertyPath);
            if (!s_fieldTooltips.TryGetValue(key, out string tooltip))
            {
                tooltip = prop.tooltip;
                s_fieldTooltips[key] = tooltip;
            }
            return tooltip;
        }




        static string ReadFieldSuffix(Type owner, string propertyPath)
        {
            var fi = ResolveField(owner, propertyPath, out _);
            return fi?.GetCustomAttribute<FieldSuffixAttribute>()?.Suffix;
        }






        static FieldInfo ResolveField(Type t, string propertyPath, out Type leafType)
        {
            FieldInfo fi = null;
            leafType = null;

            foreach (var seg in propertyPath.Split('.'))
            {
                if (seg == "Array") continue;
                if (seg.StartsWith("data[", StringComparison.Ordinal))
                {
                    if (t.IsArray)
                    {
                        t = t.GetElementType();
                    }
                    else if (t.IsGenericType)
                    {
                        var args = t.GetGenericArguments();
                        if (args.Length != 1) return null;
                        t = args[0];
                    }
                    else return null;
                    if (t == null) return null;
                    continue;
                }

                fi = t.GetField(seg, BindingFlags.Public
                    | BindingFlags.NonPublic | BindingFlags.Instance);
                if (fi == null) return null;
                t = fi.FieldType;
            }

            leafType = t;
            return fi;
        }











        [GlissadeKettlestitch(_kettlestitchGargouilladeBallonne)] private const string s_octavoTourbillon = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("SCUPPER_FLAGFALL")] private sealed class GlissadeKettlestitch : Attribute { public GlissadeKettlestitch(string text) { _ = text; } }

        static readonly Dictionary<(Type Owner, string Path), float> s_keptHeights =
            new Dictionary<(Type Owner, string Path), float>();

        static float PropertyHeight(SerializedProperty prop)
        {
            var target = prop.serializedObject.targetObject;
            if (target == null) return EditorGUI.GetPropertyHeight(prop, true);

            var key = (target.GetType(), prop.propertyPath);
            if (!s_keptHeights.TryGetValue(key, out float kept))
            {

                kept = HeightIsFixed(key.Item1, key.Item2, prop.propertyType)
                    ? EditorGUI.GetPropertyHeight(prop, true) : float.NaN;
                s_keptHeights[key] = kept;
            }
            return float.IsNaN(kept) ? EditorGUI.GetPropertyHeight(prop, true) : kept;
        }

        static bool HeightIsFixed(Type owner, string propertyPath, SerializedPropertyType type)
        {
            switch (type)
            {
                case SerializedPropertyType.Float:
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Boolean:
                case SerializedPropertyType.Enum:
                case SerializedPropertyType.Color:
                case SerializedPropertyType.ObjectReference:
                case SerializedPropertyType.AnimationCurve:
                case SerializedPropertyType.LayerMask:
                case SerializedPropertyType.String:
                    break;


                default:
                    return false;
            }

            var fi = ResolveField(owner, propertyPath, out Type leafType);
            if (fi == null || leafType == null) return false;

            foreach (var attribute in fi.GetCustomAttributes(typeof(PropertyAttribute), true))
            {
                if (attribute is RangeAttribute || attribute is MinAttribute
                    || attribute is DelayedAttribute || attribute is TooltipAttribute)
                    continue;
                return false;
            }

            return !HasCustomDrawer(leafType);
        }




        static HashSet<Type> s_drawnTypes;
        static HashSet<Type> s_drawnTypesWithChildren;
        static bool s_drawnTypesRead;

        static bool HasCustomDrawer(Type type)
        {
            if (!s_drawnTypesRead) ReadDrawnTypes();
            if (s_drawnTypes == null) return true;
            if (s_drawnTypes.Contains(type)) return true;
            if (type.IsGenericType && s_drawnTypes.Contains(type.GetGenericTypeDefinition())) return true;
            for (var t = type.BaseType; t != null; t = t.BaseType)
            {
                if (s_drawnTypesWithChildren.Contains(t)) return true;
                if (t.IsGenericType && s_drawnTypesWithChildren.Contains(t.GetGenericTypeDefinition())) return true;
            }
            foreach (var i in type.GetInterfaces())
                if (s_drawnTypesWithChildren.Contains(i)) return true;
            return false;
        }

        static void ReadDrawnTypes()
        {
            s_drawnTypesRead = true;
            var typeField = typeof(CustomPropertyDrawer).GetField("m_Type", BindingFlags.Instance | BindingFlags.NonPublic);
            var childrenField = typeof(CustomPropertyDrawer).GetField("m_UseForChildren", BindingFlags.Instance | BindingFlags.NonPublic);
            if (typeField == null || childrenField == null) return;

            var drawn = new HashSet<Type>();
            var drawnWithChildren = new HashSet<Type>();
            foreach (var drawerType in TypeCache.GetTypesWithAttribute<CustomPropertyDrawer>())
            {
                foreach (CustomPropertyDrawer attribute in drawerType.GetCustomAttributes(typeof(CustomPropertyDrawer), false))
                {
                    if (!(typeField.GetValue(attribute) is Type target)) continue;

                    drawn.Add(target);
                    if ((bool)childrenField.GetValue(attribute) || target.IsInterface) drawnWithChildren.Add(target);
                }
            }
            s_drawnTypes = drawn;
            s_drawnTypesWithChildren = drawnWithChildren;
        }





        /// <summary>Returns the height a rect-based <see cref="Title"/> call would consume.</summary>
        public static float TitleHeight(string subtitle,
            int titleFontSize, int subtitleFontSize,
            bool withLine, float topSpacing, float hairlineHeight,
            float bottomSpacing = 0f)
        {
            float h = topSpacing;
            h += titleFontSize + 4f;
            if (!string.IsNullOrEmpty(subtitle)) h += subtitleFontSize + 2f;
            if (withLine) h += hairlineHeight + 2f;
            h += bottomSpacing;
            return h;
        }

        /// <summary>Rect-based variant of the GUILayout <c>Title</c>. Uses x/y/width and computes height.</summary>
        /// <returns>Height consumed.</returns>
        public static float Title(Rect position, string title, string subtitle,
            Color titleColor, int titleFontSize,
            Color subtitleColor, int subtitleFontSize,
            Color hairlineColor,
            bool withLine = true,
            float topSpacing = 4f, float hairlineHeight = 1f,
            float bottomSpacing = 0f,
            bool bold = true,
            float labelLeftInset = 0f, float labelRightInset = 0f,
            float hairlineLeftInset = 0f, float hairlineRightInset = 0f,
            Font titleFont = null, Font subtitleFont = null)
        {
            float cursor = position.y + topSpacing;

            float labelW    = Mathf.Max(0f, position.width - labelLeftInset - labelRightInset);
            float hairlineW = Mathf.Max(0f, position.width - hairlineLeftInset - hairlineRightInset);

            if (Event.current.type == EventType.Repaint)
            {
                var titleStyle = GetOrBuildStyle(StyleBase.Label,
                    titleFontSize, titleColor,
                    fontStyle: bold ? FontStyle.Bold : FontStyle.Normal,
                    alignment: TextAnchor.MiddleLeft, font: titleFont);
                var titleRect = new Rect(position.x + labelLeftInset, cursor,
                    labelW, titleFontSize + 4f);
                GUI.Label(titleRect, HeaderContent(title), titleStyle);
            }
            cursor += titleFontSize + 4f;


            if (withLine && Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(
                    new Rect(position.x + hairlineLeftInset, cursor, hairlineW, hairlineHeight),
                    hairlineColor);
            }
            if (withLine) cursor += hairlineHeight + 2f;

            if (!string.IsNullOrEmpty(subtitle))
            {
                if (Event.current.type == EventType.Repaint)
                {
                    var subStyle = GetOrBuildStyle(StyleBase.Label,
                        subtitleFontSize, subtitleColor,
                        alignment: TextAnchor.MiddleLeft,
                        fontStyle: FontStyle.Italic, font: subtitleFont);
                    var subRect = new Rect(position.x + labelLeftInset, cursor,
                        labelW, subtitleFontSize + 2f);
                    GUI.Label(subRect, subtitle, subStyle);
                }
                cursor += subtitleFontSize + 2f;
            }

            cursor += bottomSpacing;
            return cursor - position.y;
        }





        /// <summary>Height of a foldable <see cref="Title(Rect, string, string, ref bool, Color, int, Color, int, Color, Color, int, float, bool, float, float, float, bool, Font, Font, Font)"/>.</summary>
        public static float TitleHeight(string subtitle, bool expanded,
            int titleFontSize, int subtitleFontSize,
            bool withLine, float topSpacing, float hairlineHeight,
            float bottomSpacing = 0f)
        {
            float h = topSpacing + titleFontSize + 4f;
            if (expanded)
            {
                if (!string.IsNullOrEmpty(subtitle)) h += subtitleFontSize + 2f;
                if (withLine) h += hairlineHeight + 2f;
            }
            h += bottomSpacing;
            return h;
        }

        /// <summary>
        /// Foldable variant of <see cref="Title(Rect, string, string, Color, int, Color, int, Color, bool, float, float, float, bool, Font, Font)"/>.
        /// Paints a chevron glyph at the left of the title row. Clicking the
        /// row toggles <paramref name="expanded"/>. Subtitle and hairline
        /// render only when expanded.
        /// </summary>
        /// <param name="foldoutArrowLeftSpacing">Space before the centered arrow container.</param>
        /// <param name="foldoutArrowLabelGap">Space between the arrow container and title text.</param>
        /// <returns>Height consumed.</returns>
        public static float Title(Rect position, string title, string subtitle,
            ref bool expanded,
            Color titleColor, int titleFontSize,
            Color subtitleColor, int subtitleFontSize,
            Color hairlineColor,
            Color arrowColor, int arrowFontSize, float foldoutArrowWidth,
            bool withLine = true,
            float topSpacing = 4f, float hairlineHeight = 1f,
            float bottomSpacing = 0f,
            bool bold = true,
            float labelLeftInset = 0f, float labelRightInset = 0f,
            float hairlineLeftInset = 0f, float hairlineRightInset = 0f,
            Font titleFont = null, Font subtitleFont = null, Font arrowFont = null,
            float foldoutArrowLeftSpacing = 2f, float foldoutArrowLabelGap = 2f)
        {
            float cursor = position.y + topSpacing;

            float labelOriginX = position.x + labelLeftInset;
            float labelW       = Mathf.Max(0f, position.width - labelLeftInset - labelRightInset);
            float hairlineW    = Mathf.Max(0f, position.width - hairlineLeftInset - hairlineRightInset);


            var titleRowRect = new Rect(labelOriginX, cursor,
                labelW, titleFontSize + 4f);

            if (Event.current.type == EventType.Repaint)
            {
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter, font: arrowFont);
                var arrowRect = new Rect(labelOriginX + foldoutArrowLeftSpacing, cursor,
                    foldoutArrowWidth, titleFontSize + 4f);
                DrawFoldArrow(arrowRect, expanded, arrowStyle);

                var titleStyle = GetOrBuildStyle(StyleBase.Label,
                    titleFontSize, titleColor,
                    fontStyle: bold ? FontStyle.Bold : FontStyle.Normal,
                    alignment: TextAnchor.MiddleLeft, font: titleFont);
                float textX = arrowRect.xMax + foldoutArrowLabelGap;
                var textRect = new Rect(textX, cursor,
                    Mathf.Max(0f, position.x + labelLeftInset + labelW - textX), titleFontSize + 4f);
                GUI.Label(textRect, HeaderContent(title), titleStyle);
            }

            if (Event.current.type == EventType.MouseDown
                && Event.current.button == 0
                && titleRowRect.Contains(Event.current.mousePosition))
            {
                expanded = !expanded;
                GUI.changed = true;
                Event.current.Use();
            }

            cursor += titleFontSize + 4f;

            if (expanded)
            {

                if (withLine && Event.current.type == EventType.Repaint)
                {
                    EditorGUI.DrawRect(
                        new Rect(position.x + hairlineLeftInset, cursor, hairlineW, hairlineHeight),
                        hairlineColor);
                }
                if (withLine) cursor += hairlineHeight + 2f;

                if (!string.IsNullOrEmpty(subtitle))
                {
                    if (Event.current.type == EventType.Repaint)
                    {
                        var subStyle = GetOrBuildStyle(StyleBase.Label,
                            subtitleFontSize, subtitleColor,
                            alignment: TextAnchor.MiddleLeft,
                            fontStyle: FontStyle.Italic, font: subtitleFont);
                        var subRect = new Rect(labelOriginX, cursor,
                            labelW, subtitleFontSize + 2f);
                        GUI.Label(subRect, subtitle, subStyle);
                    }
                    cursor += subtitleFontSize + 2f;
                }
            }

            cursor += bottomSpacing;
            return cursor - position.y;
        }





        /// <summary>
        /// Paints and handles a compact disclosure header. This is the shared
        /// arrow + label unit used by standalone composite drawers and compact
        /// composite rows inside reorderable lists. Surrounding chrome belongs
        /// to those callers.
        /// </summary>
        public static bool DisclosureHeader(Rect position, string title, bool expanded,
            Color labelColor, int labelFontSize, FontStyle labelFontStyle,
            Color arrowColor, int arrowFontSize, float arrowWidth,
            float arrowLeftSpacing = 0f, float arrowLabelGap = 4f,
            Font labelFont = null, Font arrowFont = null)
        {
            if (Event.current.type == EventType.Repaint)
            {
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter, font: arrowFont);
                var arrowRect = new Rect(position.x + arrowLeftSpacing, position.y,
                    arrowWidth, position.height);
                DrawFoldArrow(arrowRect, expanded, arrowStyle);

                var titleStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, labelColor, fontStyle: labelFontStyle,
                    alignment: TextAnchor.MiddleLeft, font: labelFont);
                var textRect = new Rect(arrowRect.xMax + arrowLabelGap, position.y,
                    Mathf.Max(0f, position.xMax - arrowRect.xMax - arrowLabelGap),
                    position.height);
                GUI.Label(textRect, HeaderContent(title), titleStyle);
            }

            if (Event.current.type == EventType.MouseDown
                && Event.current.button == 0
                && position.Contains(Event.current.mousePosition))
            {
                expanded = !expanded;
                GUI.changed = true;
                Event.current.Use();
            }

            return expanded;
        }

        /// <summary>
        /// Height of a rect-based composite foldout.
        /// Row height is constant. Subtitle and hairline only count when expanded.
        /// </summary>
        public static float CompositeFoldoutHeight(string subtitle, bool expanded, bool withLine,
            int subtitleFontSize, float hairlineHeight,
            float fieldHeightPad, float rowVerticalPadding,
            float topSpacing = 0f, float bottomSpacing = 0f)
        {
            float rowH = EditorGUIUtility.singleLineHeight + fieldHeightPad
                       + rowVerticalPadding * 2f;
            float h = topSpacing + rowH;
            if (expanded)
            {
                if (!string.IsNullOrEmpty(subtitle)) h += subtitleFontSize + 2f;
                if (withLine) h += hairlineHeight + 2f;
            }
            h += bottomSpacing;
            return h;
        }

        /// <summary>
        /// Leaf-chrome foldout row for nested class drawers. Renders a tiered
        /// row (stripe + tier bar + chevron + title) with full leaf chrome
        /// (selection, prefab-override stripe + bold, right-click Apply/Revert,
        /// disabled overlay). Clicking the content area toggles
        /// <paramref name="expanded"/>. When expanded, an optional subtitle
        /// and hairline render below the row, and the caller then draws the body.
        /// </summary>
        /// <returns>Height consumed by the row + optional subtitle + optional hairline.</returns>
        public static float CompositeFoldout(Rect position, SerializedProperty prop,
            string title, string subtitle, ref bool expanded,

            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,

            Color labelColor, int labelFontSize,

            Color subtitleColor, int subtitleFontSize,
            Color hairlineColor, float hairlineHeight,

            Color arrowColor, int arrowFontSize, float foldoutArrowWidth,
            float foldoutArrowLeftSpacing, float foldoutArrowLabelGap,

            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledLabelColor,
            Color selectedLabelColor,
            bool withLine = true,
            float topSpacing = 0f, float bottomSpacing = 0f,
            Font labelFont = null, Font subtitleFont = null, Font arrowFont = null)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            float rowHeight = fieldHeight + rowVerticalPadding * 2f;

            var rowRect = new Rect(position.x, position.y + topSpacing,
                position.width, rowHeight);

            using (LeafChromeScope.Begin(rowRect, prop, title,
                prefabOverrideColor, disabledOverlayColor,
                paintDisabledOverlay: true,
                overrideStripeWidth: prefabOverrideStripeWidth,
                overrideStripeHeightPct: prefabOverrideStripeHeightPct,
                overrideStripeGap: prefabOverrideStripeGap,
                overrideRowIndent: prefabOverrideRowIndent,
                paintOverrideStripe: true))
            {

                float tierX = rowRect.x + prefabOverrideRowIndent
                            + prefabOverrideStripeWidth;
                var tierRect = new Rect(tierX, rowRect.y,
                    tierBarWidth, rowRect.height);
                DrawTierBar(tierRect, tierBarColor, tierBarWidth,
                    heightPct: tierBarHeightPct);

                float contentX = tierX + tierBarWidth + tierBarGap;
                var contentRect = new Rect(contentX,
                    rowRect.y + rowVerticalPadding,
                    rowRect.width - (contentX - rowRect.x),
                    fieldHeight);

                Color resolvedColor = ResolveLeafLabelColor(prop,
                    labelColor, selectedLabelColor, disabledLabelColor);
                expanded = DisclosureHeader(contentRect, title, expanded,
                    resolvedColor, labelFontSize, ResolveLeafLabelFontStyle(prop),
                    arrowColor, arrowFontSize, foldoutArrowWidth,
                    foldoutArrowLeftSpacing, foldoutArrowLabelGap,
                    labelFont: labelFont, arrowFont: arrowFont);
            }

            float cursor = rowRect.yMax;

            if (expanded)
            {
                if (!string.IsNullOrEmpty(subtitle))
                {
                    if (Event.current.type == EventType.Repaint)
                    {
                        var subStyle = GetOrBuildStyle(StyleBase.Label,
                            subtitleFontSize, subtitleColor,
                            alignment: TextAnchor.MiddleLeft,
                            fontStyle: FontStyle.Italic, font: subtitleFont);
                        var subRect = new Rect(position.x, cursor,
                            position.width, subtitleFontSize + 2f);
                        GUI.Label(subRect, subtitle, subStyle);
                    }
                    cursor += subtitleFontSize + 2f;
                }

                if (withLine && Event.current.type == EventType.Repaint)
                {
                    EditorGUI.DrawRect(
                        new Rect(position.x, cursor, position.width, hairlineHeight),
                        hairlineColor);
                }
                if (withLine) cursor += hairlineHeight + 2f;
            }

            cursor += bottomSpacing;
            return cursor - position.y;
        }

        /// <summary>Compatibility alias for <see cref="CompositeFoldoutHeight"/>.</summary>
        [Obsolete("Use CompositeFoldoutHeight.")]
        public static float FoldoutHeight(string subtitle, bool expanded, bool withLine,
            int subtitleFontSize, float hairlineHeight,
            float fieldHeightPad, float rowVerticalPadding,
            float topSpacing = 0f, float bottomSpacing = 0f)
            => CompositeFoldoutHeight(subtitle, expanded, withLine,
                subtitleFontSize, hairlineHeight, fieldHeightPad, rowVerticalPadding,
                topSpacing, bottomSpacing);

        /// <summary>Compatibility alias for <see cref="CompositeFoldout"/>.</summary>
        [Obsolete("Use CompositeFoldout.")]
        public static float Foldout(Rect position, SerializedProperty prop,
            string title, string subtitle, ref bool expanded,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap, float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            Color subtitleColor, int subtitleFontSize,
            Color hairlineColor, float hairlineHeight,
            Color arrowColor, int arrowFontSize, float foldoutArrowWidth,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct, float prefabOverrideStripeGap,
            float prefabOverrideRowIndent, Color disabledOverlayColor,
            Color disabledLabelColor, Color selectedLabelColor,
            bool withLine = true, float topSpacing = 0f, float bottomSpacing = 0f,
            Font labelFont = null, Font subtitleFont = null, Font arrowFont = null)
            => CompositeFoldout(position, prop, title, subtitle, ref expanded,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding, fieldHeightPad, labelColor, labelFontSize,
                subtitleColor, subtitleFontSize, hairlineColor, hairlineHeight,
                arrowColor, arrowFontSize, foldoutArrowWidth, 0f, 4f,
                prefabOverrideColor, prefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct, prefabOverrideStripeGap,
                prefabOverrideRowIndent, disabledOverlayColor,
                disabledLabelColor, selectedLabelColor, withLine, topSpacing,
                bottomSpacing, labelFont, subtitleFont, arrowFont);





        /// <summary>Returns the height a rect-based <see cref="Section"/> call would consume.</summary>
        public static float SectionHeight(bool expanded, float bodyHeight,
            float headerHeight, float outerSpacing,
            float foldedGutter, float bottomSpacing = 0f,
            float contentTopSpacing = 0f,
            float contentBottomSpacing = 0f,
            bool outlined = true,
            float borderThickness = 1f)
        {
            float h = outerSpacing + headerHeight;



            if (expanded) h += contentTopSpacing + bodyHeight + contentBottomSpacing + (outlined ? borderThickness : 0f);
            else if (foldedGutter > 0f) h += foldedGutter;
            h += bottomSpacing;
            return h;
        }

        /// <summary>
        /// Rect-based variant of the GUILayout <c>Section</c>. Body callback receives
        /// the padded inner rect. Caller computes <paramref name="bodyHeight"/>
        /// bottom-up (e.g. by summing field heights from <see cref="FieldRowHeight"/>).
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float Section(Rect position, string title, ref bool expanded,
            float bodyHeight, Action<Rect> body,
            float headerHeight,
            float headerPadL, float headerPadR,
            float contentPadL, float contentPadR,
            float outerSpacing,
            float radius,
            Color bgColor, Color borderColor, Color headerBandColor,
            Color headerLabelColor, int headerLabelFontSize,
            Color arrowColor, int arrowFontSize,
            bool outlined = true, float foldedGutter = 0f,
            float foldoutArrowWidth = 14f,
            float bottomSpacing = 0f,
            float contentTopSpacing = 0f,
            float contentBottomSpacing = 0f,
            Font headerFont = null, Font arrowFont = null,
            float borderThickness = 1f,
            bool drawHeaderSeparator = true)
        {
            float total = SectionHeight(expanded, bodyHeight,
                headerHeight, outerSpacing, foldedGutter, bottomSpacing,
                contentTopSpacing, contentBottomSpacing, outlined,
                borderThickness);

            float topY = position.y + outerSpacing;
            float chromeHeight = total - outerSpacing - bottomSpacing;
            var outerRect = new Rect(position.x, topY,
                position.width, chromeHeight);

            if (Event.current.type == EventType.Repaint && outerRect.width > 1f)
            {
                PaintSectionChrome(outerRect, headerHeight, expanded,
                    outlined, foldedGutter, radius,
                    bgColor, borderColor, headerBandColor,
                    borderThickness,
                    drawHeaderSeparator);
            }

            var headerRect = new Rect(outerRect.x, outerRect.y,
                outerRect.width, headerHeight);
            PaintSectionHeaderContent(headerRect, title, expanded, headerPadL, headerPadR,
                headerLabelColor, headerLabelFontSize,
                arrowColor, arrowFontSize,
                foldoutArrowWidth, headerFont, arrowFont);

            if (SectionHeaderClicked(headerRect))
            {
                expanded = !expanded;
            }

            if (expanded && body != null)
            {
                var paddedBody = new Rect(
                    outerRect.x + contentPadL,
                    outerRect.y + headerHeight + contentTopSpacing,
                    outerRect.width - contentPadL - contentPadR,
                    bodyHeight);
                body(paddedBody);
            }

            return total;
        }

        /// <summary>
        /// Rect-based variant of the GUILayout <c>CustomSection</c>. Identical chrome
        /// to <see cref="Section(Rect, string, ref bool, float, Action{Rect}, float, float, float, float, float, Color, Color, Color, Color, int, Color, int, bool, float, float, Font, Font)"/>.
        /// The callback paints into the padded body rect directly.
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float CustomSection(Rect position, string title, ref bool expanded,
            float bodyHeight, Action<Rect> paintBody,
            float headerHeight,
            float headerPadL, float headerPadR,
            float contentPadL, float contentPadR,
            float outerSpacing,
            float radius,
            Color bgColor, Color borderColor, Color headerBandColor,
            Color headerLabelColor, int headerLabelFontSize,
            Color arrowColor, int arrowFontSize,
            bool outlined = true, float foldedGutter = 0f,
            float foldoutArrowWidth = 14f,
            float bottomSpacing = 0f,
            float contentTopSpacing = 0f,
            float contentBottomSpacing = 0f,
            Font headerFont = null, Font arrowFont = null,
            float borderThickness = 1f,
            bool drawHeaderSeparator = true)
        {
            return Section(position, title, ref expanded, bodyHeight, paintBody,
                headerHeight, headerPadL, headerPadR, contentPadL, contentPadR,
                outerSpacing, radius,
                bgColor, borderColor, headerBandColor,
                headerLabelColor, headerLabelFontSize,
                arrowColor, arrowFontSize,
                outlined, foldedGutter,
                foldoutArrowWidth, bottomSpacing,
                contentTopSpacing, contentBottomSpacing,
                headerFont, arrowFont,
                borderThickness,
                drawHeaderSeparator);
        }





        /// <summary>Returns the height a rect-based <see cref="HeadlessBox"/> call would consume.</summary>
        public static float HeadlessBoxHeight(float bodyHeight,
            float padTop, float padBottom, float outerSpacing, float bottomSpacing = 0f,
            bool outlined = true, float borderThickness = 1f)
        {



            float borderCompensation = outlined ? 2f * borderThickness : 0f;
            return outerSpacing + padTop + bodyHeight + padBottom + borderCompensation + bottomSpacing;
        }

        /// <summary>
        /// Rect-based variant of the GUILayout <c>HeadlessBox</c>. Body callback
        /// receives the padded inner rect.
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float HeadlessBox(Rect position,
            float bodyHeight, Action<Rect> body,
            float padX, float padTop, float padBottom, float outerSpacing, float radius,
            Color bgColor, Color borderColor,
            bool outlined = true, float bottomSpacing = 0f,
            float borderThickness = 1f,
            Action<Rect> overlay = null)
        {
            float total = HeadlessBoxHeight(bodyHeight, padTop, padBottom, outerSpacing, bottomSpacing, outlined, borderThickness);
            float topY = position.y + outerSpacing;
            var outerRect = new Rect(position.x, topY,
                position.width, total - outerSpacing - bottomSpacing);

            if (Event.current.type == EventType.Repaint && outerRect.width > 1f)
            {
                if (outlined)
                {




                    var px = PixelAlignRect(outerRect);
                    DrawRoundedRectPerCorner(px, bgColor,
                        topLeft: radius, topRight: radius,
                        bottomRight: radius, bottomLeft: radius);
                    DrawRoundedRectBorder(px, borderColor, radius, borderThickness);
                }
                else
                {
                    DrawRoundedRectPerCorner(outerRect, bgColor,
                        topLeft: radius, topRight: radius,
                        bottomRight: radius, bottomLeft: radius);
                }
            }

            if (body != null)
            {





                float topBorderOffset = outlined ? borderThickness : 0f;
                var paddedBody = new Rect(
                    outerRect.x + padX,
                    outerRect.y + padTop + topBorderOffset,
                    outerRect.width - padX * 2f,
                    bodyHeight);
                body(paddedBody);
            }

            overlay?.Invoke(outerRect);
            return total;
        }





        /// <summary>Returns the height a rect-based button row consumes (== <paramref name="buttonHeight"/>).</summary>
        public static float ButtonRowHeight(float buttonHeight) => buttonHeight;

        /// <summary>
        /// Rect-based variant of the GUILayout <c>Button</c>. Drawn at the top of
        /// <paramref name="position"/> with the given height.
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float Button(Rect position, string label, Action onClick,
            float height, int radius, float borderThickness,
            Color bgColor, Color bgHoverColor, Color bgDownColor, Color borderColor,
            Color labelColor, Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0,
            Font labelFont = null)
        {


            var rect = new Rect(
                position.x + horizontalIndent,
                position.y + verticalGutter,
                position.width - horizontalIndent * 2f,
                height);

            using var _ = LeafChromeScope.Begin(rect, null, label,
                default, disabledOverlayColor,
                paintDisabledOverlay: false);

            var labelStyle = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, labelColor,
                alignment: TextAnchor.MiddleCenter, font: labelFont);

            PaintButtonChrome(rect, bgColor, bgHoverColor, bgDownColor,
                borderColor, label, labelStyle, radius, borderThickness,
                disabledBorder: disabledBorderColor);

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                onClick?.Invoke();
            }

            return height + verticalGutter * 2f;
        }

        /// <summary>
        /// Rect-based fixed-size square button for inline icon actions
        /// (undo / refresh / "..." / pin / delete). Anchors a size×size
        /// rect at <paramref name="position"/>'s top-left and reuses the
        /// standard Button chrome path. Returns the consumed width
        /// (== size) so callers can advance their cursor.
        /// </summary>
        public static float SquareButton(Rect position, GUIContent content, Action onClick,
            float size, int radius, float borderThickness,
            Color bgColor, Color bgHoverColor, Color bgDownColor, Color borderColor,
            Color labelColor, Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f,
            int labelFontSize = 0, Font labelFont = null)
        {








            float xOffset = Mathf.Max(0f, (position.width - size) * 0.5f);
            var rect = new Rect(position.x + xOffset, position.y + verticalGutter, size, size);

            using var _ = LeafChromeScope.Begin(rect, null,
                content != null ? content.text : null,
                default, disabledOverlayColor,
                paintDisabledOverlay: false);

            var labelStyle = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, labelColor,
                alignment: TextAnchor.MiddleCenter, font: labelFont);

            string label = content != null ? content.text : null;
            PaintButtonChrome(rect, bgColor, bgHoverColor, bgDownColor,
                borderColor, label, labelStyle, radius, borderThickness,
                disabledBorder: disabledBorderColor);




            if (Event.current.type == EventType.Repaint
                && content != null && !string.IsNullOrEmpty(content.tooltip))
            {
                var tooltipContent = new GUIContent(string.Empty, content.tooltip);
                GUI.Label(rect, tooltipContent);
            }

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                onClick?.Invoke();
            }

            return size + verticalGutter * 2f;
        }

        /// <summary>Rect-based icon or text button with no background or border. Hover and press show through the icon's color.</summary>
        public static float BareButton(Rect position, GUIContent content, Action onClick,
            float size, Color normalIconColor, Color hoverIconColor, Color downIconColor,
            Color disabledIconColor, float iconScale = 0.88f, int labelFontSize = 0,
            Font labelFont = null, float verticalOffset = 0f)
        {
            var rect = new Rect(position.x, position.y, size, size);
            bool enabled = GUI.enabled;
            bool hovered = IsHovered(rect);
            Color iconColor = !enabled
                ? disabledIconColor
                : (hovered ? hoverIconColor : normalIconColor);
            if (enabled && hovered && GUIUtility.hotControl != 0)
                iconColor = downIconColor;

            int resolvedFontSize = labelFontSize > 0
                ? labelFontSize
                : Mathf.Max(8, Mathf.RoundToInt(size * Mathf.Max(0.1f, iconScale)));
            var style = GetOrBuildStyle(StyleBase.Label, resolvedFontSize, iconColor,
                alignment: TextAnchor.MiddleCenter, font: labelFont);
            var iconRect = PixelAlignRectPreserveSize(rect);
            iconRect.y += verticalOffset;
            GUI.Label(iconRect, content ?? GUIContent.none, style);
            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
                onClick?.Invoke();
            return size;
        }

        /// <summary>
        /// Rect-based variant of the GUILayout <c>ToggleButton</c>. Wraps
        /// <see cref="ToggleButtonAt"/> with a fixed-height-at-top rect.
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float ToggleButton(Rect position, SerializedProperty prop,
            string onLabel, string offLabel,
            float height, int radius, float borderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color prefabOverrideColor, Color disabledOverlayColor, Color disabledBorderColor,
            bool overrideReplaceBorder = true,
            bool overrideTopStripe = false, bool overrideBottomStripe = false,
            float overrideStripeThickness = 0f, float overrideStripeWidthPct = 1f,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0, Font labelFont = null)
        {
            float totalHeight = height + verticalGutter * 2f;
            var rect = new Rect(position.x, position.y, position.width, totalHeight);
            ToggleButtonAt(rect, prop, onLabel, offLabel, radius, borderThickness,
                offBg, offBgHover, offBgDown, offBorder, offLabelColor,
                onBg, onBgHover, onBgDown, onBorder, onLabelColor,
                prefabOverrideColor, disabledOverlayColor, disabledBorderColor,
                overrideReplaceBorder,
                overrideTopStripe, overrideBottomStripe,
                overrideStripeThickness, overrideStripeWidthPct,
                verticalGutter, horizontalIndent,
                labelFontSize, labelFont);
            return totalHeight;
        }

        /// <summary>
        /// Rect-based action-backed toggle button. For state that has no
        /// <see cref="SerializedProperty"/> (e.g. <c>NonSerialized</c>
        /// runtime state). No prefab chrome.
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float ToggleButton(Rect position,
            string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter,
            float height, int radius, float borderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0, Font labelFont = null)
        {
            float totalHeight = height + verticalGutter * 2f;
            var rect = new Rect(position.x, position.y, position.width, totalHeight);
            ToggleButtonAt(rect, onLabel, offLabel, getter, setter,
                radius, borderThickness,
                offBg, offBgHover, offBgDown, offBorder, offLabelColor,
                onBg, onBgHover, onBgDown, onBorder, onLabelColor,
                disabledOverlayColor, disabledBorderColor,
                verticalGutter, horizontalIndent,
                labelFontSize, labelFont);
            return totalHeight;
        }





        /// <summary>Returns the height a rect-based <see cref="Field"/> row would consume.</summary>
        public static float FieldRowHeight(SerializedProperty prop,
            float fieldHeightPad, float rowVerticalPadding)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            float propHeight = PropertyHeight(prop);
            return Mathf.Max(fieldHeight, propHeight) + rowVerticalPadding * 2f;
        }

        /// <summary>
        /// Rect-based variant of the GUILayout <c>Field</c>. Adds an optional
        /// <paramref name="suffix"/> (e.g. "ms", "Hz") drawn as a muted label
        /// in a small reserved column at the right of the field rect. Field
        /// controls shrink to make room.
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float Field(Rect position, SerializedProperty prop, string label,
            string suffix,

            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,

            Color labelColor, int labelFontSize,

            Color fieldBgColor, Color fieldBorderColor,
            Color fieldInsetShadowColor, float fieldInsetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,

            Color subctrlBg, Color subctrlBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,



            float checkboxSize, float checkboxRadius, float checkboxDotInset,
            Color checkboxOffBg, Color checkboxOffBorder, Color checkboxOffBorderHover,
            Color checkboxOnBg,  Color checkboxOnBorder,  Color checkboxOnBorderHover,
            Color checkboxDotColor,



            Color selectionBorder,

            float sliderTrackHeight, float sliderHandleSize,
            float sliderValueWidth, float sliderValueGap,
            int sliderFloatDecimals,
            Color sliderTrackColor, Color sliderFillColor, Color sliderInsetShadowColor,
            Color sliderHandleBorder, Color sliderHandleFill,

            float vectorAxisLabelWidth, float vectorComponentGap,

            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,

            Color suffixColor,



            Color objectFieldBgColor, Color objectFieldBorderColor,
            float objectFieldRadius, float objectFieldBorderThickness,
            bool objectFieldSuppressNativeChrome,

            Color disabledLabelColor, Color disabledOverlayColor,


            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,

            Color selectedLabelColor,
            Font labelFont = null, Font fieldFont = null,
            Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f,
            float checkboxBorderThickness = 1f,

            TextAnchor numberAlignment = TextAnchor.MiddleLeft)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            float rowHeight = FieldRowHeight(prop, fieldHeightPad, rowVerticalPadding);


            if (string.IsNullOrEmpty(suffix))
                suffix = ResolveFieldSuffix(prop);

            var rowRect = new Rect(position.x, position.y, position.width, rowHeight);



            bool disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;









            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && rowRect.Contains(Event.current.mousePosition))
            {
                SelectRow(prop);


            }

            bool selected = IsSelectedRow(prop);

            var effectiveLabelColor = disabled ? disabledLabelColor
                                    : selected ? selectedLabelColor
                                    : labelColor;





            if (selected)
            {
                fieldBorderColor       = selectionBorder;
                subctrlBorder          = selectionBorder;
                checkboxOffBorder      = selectionBorder;
                checkboxOffBorderHover = selectionBorder;
                checkboxOnBorder       = selectionBorder;
                checkboxOnBorderHover  = selectionBorder;
                objectFieldBorderColor = selectionBorder;
            }





            float rowIndent = Mathf.Max(0f, prefabOverrideRowIndent);
            float stripeGap = Mathf.Max(0f, prefabOverrideStripeGap);
            float stripeReserve = Mathf.Max(0f, prefabOverrideStripeWidth);

            if (stripeReserve > 0f && prop.prefabOverride)
            {
                float stripeH = rowRect.height * Mathf.Clamp01(prefabOverrideStripeHeightPct);
                var overrideStripe = new Rect(
                    rowRect.x + rowIndent - stripeGap,
                    rowRect.y + (rowRect.height - stripeH) * 0.5f,
                    stripeReserve, stripeH);
                EditorGUI.DrawRect(overrideStripe, prefabOverrideColor);
            }

            float tierStartX = rowIndent + stripeReserve;
            var tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);
            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);





            EditorPropertyContextMenu.Handle(rowRect, prop);

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                rowRect.height - rowVerticalPadding * 2f);

            float labelWidth = EditorGUIUtility.labelWidth - leftReserve;
            float labelY = contentRect.y
                + (fieldHeight - EditorGUIUtility.singleLineHeight) * 0.5f;
            var labelRect = new Rect(contentRect.x, labelY,
                labelWidth, EditorGUIUtility.singleLineHeight);

            float fieldRectX = contentRect.x + labelWidth;
            float fieldRectWidth = contentRect.width - labelWidth;


            float suffixWidth = 0f;
            const float suffixGap = 4f;
            if (!string.IsNullOrEmpty(suffix))
            {
                var suffixStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, suffixColor,
                    alignment: TextAnchor.MiddleLeft, font: labelFont);
                suffixWidth = Mathf.Ceil(
                    suffixStyle.CalcSize(RowContent(suffix)).x) + suffixGap;
                fieldRectWidth -= suffixWidth;
            }

            var fieldRect = new Rect(fieldRectX, contentRect.y,
                fieldRectWidth, fieldHeight);

            if (Event.current.type == EventType.Repaint)
            {



                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, effectiveLabelColor,
                    fontStyle: prop.prefabOverride ? FontStyle.Bold : FontStyle.Normal,
                    font: labelFont);
                GUI.Label(labelRect, RowContent(label, FieldTooltip(prop)), labelStyle);
            }



            bool prevMixed = EditorGUI.showMixedValue;
            EditorGUI.showMixedValue = prop.hasMultipleDifferentValues;




            var prevDrawerFontStyle = DrawerOverrideFontStyle;
            FontStyle prevLabelFs = EditorStyles.label.fontStyle;
            FontStyle prevTextFs  = EditorStyles.textField.fontStyle;
            FontStyle prevNumFs   = EditorStyles.numberField.fontStyle;
            FontStyle prevPopupFs = EditorStyles.popup.fontStyle;
            FontStyle prevObjFs   = EditorStyles.objectField.fontStyle;
            FontStyle prevToggleFs = EditorStyles.toggle.fontStyle;
            if (prop.prefabOverride)
            {
                DrawerOverrideFontStyle           = FontStyle.Bold;
                EditorStyles.label.fontStyle      = FontStyle.Bold;
                EditorStyles.textField.fontStyle  = FontStyle.Bold;
                EditorStyles.numberField.fontStyle = FontStyle.Bold;
                EditorStyles.popup.fontStyle      = FontStyle.Bold;
                EditorStyles.objectField.fontStyle = FontStyle.Bold;
                EditorStyles.toggle.fontStyle     = FontStyle.Bold;
            }

            try
            {


            var range = TryGetRangeAttribute(prop);
            switch (prop.propertyType)
            {
                case SerializedPropertyType.String:
                    ThemedTextField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize, fieldFont);
                    break;

                case SerializedPropertyType.Integer:
                    if (range.HasValue)
                    {
                        ThemedIntSlider(fieldRect, prop,
                            Mathf.RoundToInt(range.Value.min),
                            Mathf.RoundToInt(range.Value.max),
                            sliderTrackHeight, sliderHandleSize,
                            sliderValueWidth, sliderValueGap,
                            sliderTrackColor, sliderFillColor, sliderInsetShadowColor,
                            sliderHandleBorder, sliderHandleFill,
                            fieldBgColor, fieldBorderColor,
                            fieldInsetShadowColor, fieldInsetGradientLevel,
                            fieldRadius, fieldBorderThickness,
                            fieldTextColor, fieldFontSize, fieldFont);
                    }
                    else
                    {
                        ThemedIntField(fieldRect, prop,
                            fieldBgColor, fieldBorderColor,
                            fieldInsetShadowColor, fieldInsetGradientLevel,
                            fieldRadius, fieldBorderThickness,
                            fieldTextColor, fieldFontSize, fieldFont,
                            alignment: numberAlignment);
                    }
                    break;

                case SerializedPropertyType.Float:
                    if (range.HasValue)
                    {
                        ThemedFloatSlider(fieldRect, prop,
                            range.Value.min, range.Value.max,
                            sliderTrackHeight, sliderHandleSize,
                            sliderValueWidth, sliderValueGap,
                            sliderFloatDecimals,
                            sliderTrackColor, sliderFillColor, sliderInsetShadowColor,
                            sliderHandleBorder, sliderHandleFill,
                            fieldBgColor, fieldBorderColor,
                            fieldInsetShadowColor, fieldInsetGradientLevel,
                            fieldRadius, fieldBorderThickness,
                            fieldTextColor, fieldFontSize, fieldFont);
                    }
                    else
                    {
                        ThemedFloatField(fieldRect, prop,
                            fieldBgColor, fieldBorderColor,
                            fieldInsetShadowColor, fieldInsetGradientLevel,
                            fieldRadius, fieldBorderThickness,
                            fieldTextColor, fieldFontSize, fieldFont,
                            alignment: numberAlignment);
                    }
                    break;

                case SerializedPropertyType.Boolean:
                    ThemedToggle(fieldRect, prop,
                        checkboxSize, checkboxDotInset, checkboxRadius,
                        checkboxOffBg, checkboxOffBorder, checkboxOffBorderHover,
                        checkboxOnBg,  checkboxOnBorder,  checkboxOnBorderHover,
                        checkboxDotColor,
                        checkboxBorderThickness);
                    break;

                case SerializedPropertyType.Enum:
                    ThemedEnumPopup(fieldRect, prop,
                        subctrlBg, subctrlBorder, popupRadius,
                        popupLabelColor, arrowColor, arrowFontSize,
                        popupWindowBg, popupWindowBorder,
                        popupHoverColor, popupSelectionColor,
                        popupFont, arrowFont,
                        popupBorderThickness);
                    break;

                case SerializedPropertyType.Vector2:
                    ThemedVectorField(fieldRect, prop, 2,
                        vectorAxisLabelWidth, vectorComponentGap,
                        labelColor, labelFontSize,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize,
                        labelFont, fieldFont);
                    break;

                case SerializedPropertyType.Vector3:
                    ThemedVectorField(fieldRect, prop, 3,
                        vectorAxisLabelWidth, vectorComponentGap,
                        labelColor, labelFontSize,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize,
                        labelFont, fieldFont);
                    break;

                case SerializedPropertyType.Vector4:
                    ThemedVectorField(fieldRect, prop, 4,
                        vectorAxisLabelWidth, vectorComponentGap,
                        labelColor, labelFontSize,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize,
                        labelFont, fieldFont);
                    break;

                case SerializedPropertyType.Color:
                    ThemedColorField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness);
                    break;

                case SerializedPropertyType.AnimationCurve:
                    ThemedCurveField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness);
                    break;

                case SerializedPropertyType.Gradient:
                    ThemedGradientField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness);
                    break;

                case SerializedPropertyType.ObjectReference:
                    ThemedObjectField(fieldRect, prop,
                        objectFieldBgColor, objectFieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        objectFieldRadius, objectFieldBorderThickness,
                        objectFieldSuppressNativeChrome);
                    break;

                default:
                    var fallbackRect = new Rect(fieldRect.x, fieldRect.y,
                        fieldRect.width,
                        rowRect.height - rowVerticalPadding * 2f);
                    EditorGUI.PropertyField(fallbackRect, prop,
                        GUIContent.none, true);
                    break;
            }

            }
            finally
            {
                DrawerOverrideFontStyle           = prevDrawerFontStyle;
                EditorStyles.label.fontStyle      = prevLabelFs;
                EditorStyles.textField.fontStyle  = prevTextFs;
                EditorStyles.numberField.fontStyle = prevNumFs;
                EditorStyles.popup.fontStyle      = prevPopupFs;
                EditorStyles.objectField.fontStyle = prevObjFs;
                EditorStyles.toggle.fontStyle     = prevToggleFs;
            }

            EditorGUI.showMixedValue = prevMixed;

            if (!string.IsNullOrEmpty(suffix)
                && Event.current.type == EventType.Repaint)
            {
                var suffixStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, suffixColor,
                    alignment: TextAnchor.MiddleLeft, font: labelFont);
                var suffixRect = new Rect(
                    fieldRect.xMax + suffixGap,
                    fieldRect.y,
                    suffixWidth - suffixGap,
                    fieldRect.height);
                GUI.Label(suffixRect, suffix, suffixStyle);
            }




            if (disabled && Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(rowRect, disabledOverlayColor);
            }

            return rowHeight;
        }





        /// <summary>Returns the height a rect-based <see cref="DropdownField"/> row consumes.</summary>
        public static float DropdownFieldHeight(float rowVerticalPadding)
        {
            return EditorGUIUtility.singleLineHeight + rowVerticalPadding * 2f;
        }

        /// <summary>Rect-based variant of the GUILayout <c>DropdownField</c>.</summary>
        /// <param name="options">The values written to <paramref name="prop"/>, one per entry.</param>
        /// <param name="displayLabels">
        /// Optional text shown for each entry in place of its value, in the same order as
        /// <paramref name="options"/>. Null, or a list of a different length, shows the values themselves.
        /// </param>
        /// <returns>Height consumed.</returns>
        /// <remarks>
        /// The property always stores the picked entry's value from <paramref name="options"/>, so a
        /// display label can carry a suffix or a translation without changing what is saved.
        /// </remarks>
        public static float DropdownField(Rect position,
            SerializedProperty prop, string label,
            IReadOnlyList<string> options,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor,
            Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null,
            Font arrowFont = null,
            float popupBorderThickness = 1f,
            IReadOnlyList<string> displayLabels = null)
        {
            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            IReadOnlyList<string> shown = displayLabels != null && displayLabels.Count == options.Count
                ? displayLabels : options;

            var rowRect = new Rect(position.x, position.y, position.width, rowHeight);


            bool disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            float rowIndent = Mathf.Max(0f, prefabOverrideRowIndent);
            float stripeGap = Mathf.Max(0f, prefabOverrideStripeGap);
            float stripeReserve = Mathf.Max(0f, prefabOverrideStripeWidth);

            float tierStartX = rowIndent + stripeReserve;
            var tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);
            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);

            using var _ = LeafChromeScope.Begin(rowRect, prop, label,
                prefabOverrideColor, disabledOverlayColor,
                overrideStripeWidth: prefabOverrideStripeWidth,
                overrideStripeHeightPct: prefabOverrideStripeHeightPct,
                overrideStripeGap: stripeGap,
                overrideRowIndent: rowIndent);

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                EditorGUIUtility.singleLineHeight);

            float labelWidth = EditorGUIUtility.labelWidth - leftReserve;
            var labelRect = new Rect(contentRect.x, contentRect.y,
                labelWidth, contentRect.height);
            var fieldRect = new Rect(contentRect.x + labelWidth, contentRect.y,
                contentRect.width - labelWidth, contentRect.height);

            if (Event.current.type == EventType.Repaint)
            {
                var effectiveLabelColor = ResolveLeafLabelColor(prop,
                    labelColor, selectedLabelColor, disabledLabelColor);
                var rowLabelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, effectiveLabelColor,
                    fontStyle: ResolveLeafLabelFontStyle(prop),
                    font: labelFont);
                GUI.Label(labelRect, RowContent(label, FieldTooltip(prop)), rowLabelStyle);
            }


            var effectivePopupBorder = ResolveLeafBorderColor(prop, popupBorder, selectionBorder);
            PaintThemedPopupChrome(fieldRect, popupBg, effectivePopupBorder, popupRadius, popupBorderThickness);

            int currentIdx = 0;
            for (int i = 0; i < options.Count; i++)
            {
                if (options[i] == prop.stringValue)
                {
                    currentIdx = i;
                    break;
                }
            }

            if (Event.current.type == EventType.Repaint)
            {
                var popupLabelStyle = GetOrBuildStyle(StyleBase.Label,
                    0, popupLabelColor, font: popupFont,
                    padL: 4, padR: 4);
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter, font: arrowFont);

                var displayText = currentIdx >= 0 && currentIdx < shown.Count
                    ? shown[currentIdx] : string.Empty;
                var textRect = new Rect(fieldRect.x, fieldRect.y,
                    fieldRect.width - 18f, fieldRect.height);
                GUI.Label(textRect, displayText, popupLabelStyle);

                var arrowRect = new Rect(fieldRect.xMax - 14f, fieldRect.y,
                    14f, fieldRect.height);
                DrawArrow(arrowRect, ArrowDirection.Down, arrowStyle);
            }

            if (GUI.Button(fieldRect, GUIContent.none, GUIStyle.none))
            {
                var so = prop.serializedObject;
                var path = prop.propertyPath;
                var capturedOptions = options;
                var names = new string[capturedOptions.Count];
                for (int i = 0; i < capturedOptions.Count; i++) names[i] = shown[i];

                ThemedPopupWindow.Show(fieldRect, names, currentIdx,
                    popupWindowBg, popupWindowBorder,
                    popupHoverColor, popupSelectionColor,
                    popupLabelColor, 0, popupRadius,
                    popupFont,
                    pickedIdx =>
                    {
                        var p = so.FindProperty(path);
                        if (p == null) return;
                        if (pickedIdx < 0 || pickedIdx >= capturedOptions.Count) return;
                        p.stringValue = capturedOptions[pickedIdx];
                        so.ApplyModifiedProperties();
                    });
            }

            return rowHeight;
        }

        /// <summary>
        /// Rect-based int-indexed dropdown. Mirrors <see cref="DropdownField(Rect, SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font)"/>
        /// chrome but stores the selected option's index in an int
        /// <see cref="SerializedProperty"/>. Labels are pure display text, and the
        /// backing value is the zero-based list index. Use when the dropdown
        /// options are runtime-computed and don't map to an enum's declared
        /// values (e.g. a dynamic asset list).
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float IndexDropdownField(Rect position,
            SerializedProperty prop, string label,
            IReadOnlyList<string> options,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor,
            Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null,
            Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            int spCount = options?.Count ?? 0;






            if (spCount == 1 && prop != null
                && prop.propertyType == SerializedPropertyType.Integer
                && prop.intValue != 0)
            {
                prop.intValue = 0;
                prop.serializedObject.ApplyModifiedProperties();
            }

            float rowHeight = DropdownFieldHeight(rowVerticalPadding);

            var rowRect = new Rect(position.x, position.y, position.width, rowHeight);

            bool disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            float rowIndent = Mathf.Max(0f, prefabOverrideRowIndent);
            float stripeGap = Mathf.Max(0f, prefabOverrideStripeGap);
            float stripeReserve = Mathf.Max(0f, prefabOverrideStripeWidth);

            float tierStartX = rowIndent + stripeReserve;
            var tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);
            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);

            using var _ = LeafChromeScope.Begin(rowRect, prop, label,
                prefabOverrideColor, disabledOverlayColor,
                overrideStripeWidth: prefabOverrideStripeWidth,
                overrideStripeHeightPct: prefabOverrideStripeHeightPct,
                overrideStripeGap: stripeGap,
                overrideRowIndent: rowIndent);

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                EditorGUIUtility.singleLineHeight);

            float labelWidth = EditorGUIUtility.labelWidth - leftReserve;
            var labelRect = new Rect(contentRect.x, contentRect.y,
                labelWidth, contentRect.height);
            var fieldRect = new Rect(contentRect.x + labelWidth, contentRect.y,
                contentRect.width - labelWidth, contentRect.height);

            if (Event.current.type == EventType.Repaint)
            {
                var effectiveLabelColor = ResolveLeafLabelColor(prop,
                    labelColor, selectedLabelColor, disabledLabelColor);
                var rowLabelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, effectiveLabelColor,
                    fontStyle: ResolveLeafLabelFontStyle(prop),
                    font: labelFont);
                GUI.Label(labelRect, RowContent(label, FieldTooltip(prop)), rowLabelStyle);
            }


            var effectivePopupBorder = ResolveLeafBorderColor(prop, popupBorder, selectionBorder);
            PaintThemedPopupChrome(fieldRect, popupBg, effectivePopupBorder, popupRadius, popupBorderThickness);

            int count = options?.Count ?? 0;
            int currentIdx = count > 0
                ? Mathf.Clamp(prop.intValue, 0, count - 1)
                : 0;

            if (Event.current.type == EventType.Repaint)
            {
                var popupLabelStyle = GetOrBuildStyle(StyleBase.Label,
                    0, popupLabelColor, font: popupFont,
                    padL: 4, padR: 4);
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter, font: arrowFont);

                var displayText = currentIdx >= 0 && currentIdx < count
                    ? options[currentIdx] : string.Empty;
                var textRect = new Rect(fieldRect.x, fieldRect.y,
                    fieldRect.width - 18f, fieldRect.height);
                GUI.Label(textRect, displayText, popupLabelStyle);

                var arrowRect = new Rect(fieldRect.xMax - 14f, fieldRect.y,
                    14f, fieldRect.height);
                DrawArrow(arrowRect, ArrowDirection.Down, arrowStyle);
            }

            if (count > 0 && GUI.Button(fieldRect, GUIContent.none, GUIStyle.none))
            {
                var so = prop.serializedObject;
                var path = prop.propertyPath;
                var names = new string[count];
                for (int i = 0; i < count; i++) names[i] = options[i] ?? string.Empty;

                ThemedPopupWindow.Show(fieldRect, names, currentIdx,
                    popupWindowBg, popupWindowBorder,
                    popupHoverColor, popupSelectionColor,
                    popupLabelColor, 0, popupRadius,
                    popupFont,
                    pickedIdx =>
                    {
                        var p = so.FindProperty(path);
                        if (p == null) return;
                        if (pickedIdx < 0 || pickedIdx >= count) return;
                        p.intValue = pickedIdx;
                        so.ApplyModifiedProperties();
                    });
            }

            return rowHeight;
        }





        /// <summary>Returns the height a rect-based <see cref="ReadOnlyTextRow"/> consumes.</summary>
        public static float ReadOnlyTextRowHeight(float rowVerticalPadding)
        {
            return EditorGUIUtility.singleLineHeight + rowVerticalPadding * 2f;
        }

        /// <summary>
        /// Rect-based status row: tier bar on the left, row label, value
        /// string painted in the value column. No interactivity. Renders
        /// inside an <see cref="EditorGUI.DisabledScope"/> so the row reads
        /// as grayed-out inspector state. Suitable for runtime-status
        /// readouts (active mode, current clip, etc.) that have no backing
        /// <see cref="SerializedProperty"/>. Positioning matches
        /// <see cref="Field(Rect, SerializedProperty, string, string, Color, float, float, float, float, float, Color, int, Color, Color, Color, Color, Color, Color, float, float, Color, int, Color, Color, float, Color, Color, Color, Color, Color, Color, Color, float, float, float, float, int, float, float, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font)"/>
        /// so read-only rows align with Field rows above and below.
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float ReadOnlyTextRow(Rect position,
            string label, string value,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color valueColor,
            float prefabOverrideStripeWidth, float prefabOverrideRowIndent,
            Font labelFont = null, Font valueFont = null,
            bool grayed = true,
            TextAnchor valueAlignment = TextAnchor.MiddleLeft)
        {
            ReadOnlyRowLayout(position, tierBarWidth, tierBarGap, rowVerticalPadding,
                prefabOverrideStripeWidth, prefabOverrideRowIndent,
                out var rowRect, out var tierRect, out var labelRect, out var valueRect);

            bool disabled = grayed || !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);





            if (grayed)
            {
                using (new EditorGUI.DisabledScope(true))
                {
                    PaintReadOnlyTextRowBody(labelRect, valueRect,
                        label, value, labelFontSize,
                        labelColor, valueColor, labelFont, valueFont, valueAlignment);
                }
            }
            else
            {
                PaintReadOnlyTextRowBody(labelRect, valueRect,
                    label, value, labelFontSize,
                    labelColor, valueColor, labelFont, valueFont, valueAlignment);
            }

            return rowRect.height;
        }

        /// <summary>
        /// The same row as <see cref="ReadOnlyTextRow"/> with the value column painted by
        /// the caller. Use when the value carries chrome of its own, such as a badge, and
        /// the plain text style would not do.
        /// </summary>
        /// <param name="paintValue">Paints into the value column. Called once, inside the
        /// grayed scope when <paramref name="grayed"/> is set.</param>
        /// <returns>Height consumed, matching <see cref="ReadOnlyTextRow"/> exactly.</returns>
        /// <remarks>
        /// Shares <see cref="ReadOnlyRowLayout"/> with the text row, so a painted row lines
        /// up with the text rows above and below it rather than drifting from them.
        /// </remarks>
        public static float ReadOnlyPaintedValueRow(Rect position,
            string label, Action<Rect> paintValue,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            float prefabOverrideStripeWidth, float prefabOverrideRowIndent,
            Font labelFont = null,
            bool grayed = true)
        {
            ReadOnlyRowLayout(position, tierBarWidth, tierBarGap, rowVerticalPadding,
                prefabOverrideStripeWidth, prefabOverrideRowIndent,
                out var rowRect, out var tierRect, out var labelRect, out var valueRect);

            bool disabled = grayed || !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);

            if (Event.current.type == EventType.Repaint)
            {
                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, labelColor, font: labelFont);
                GUI.Label(labelRect, label, labelStyle);
            }

            if (grayed)
            {
                using (new EditorGUI.DisabledScope(true))
                    paintValue?.Invoke(valueRect);
            }
            else
                paintValue?.Invoke(valueRect);

            return rowRect.height;
        }




        private static void ReadOnlyRowLayout(Rect position,
            float tierBarWidth, float tierBarGap, float rowVerticalPadding,
            float prefabOverrideStripeWidth, float prefabOverrideRowIndent,
            out Rect rowRect, out Rect tierRect, out Rect labelRect, out Rect valueRect)
        {
            float rowHeight = ReadOnlyTextRowHeight(rowVerticalPadding);
            rowRect = new Rect(position.x, position.y, position.width, rowHeight);

            float rowIndent = Mathf.Max(0f, prefabOverrideRowIndent);
            float stripeReserve = Mathf.Max(0f, prefabOverrideStripeWidth);

            float tierStartX = rowIndent + stripeReserve;
            tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                EditorGUIUtility.singleLineHeight);

            float labelWidth = EditorGUIUtility.labelWidth - leftReserve;
            labelRect = new Rect(contentRect.x, contentRect.y,
                labelWidth, contentRect.height);
            valueRect = new Rect(contentRect.x + labelWidth, contentRect.y,
                contentRect.width - labelWidth, contentRect.height);
        }

        private static void PaintReadOnlyTextRowBody(
            Rect labelRect, Rect valueRect,
            string label, string value, int labelFontSize,
            Color labelColor, Color valueColor,
            Font labelFont, Font valueFont,
            TextAnchor valueAlignment)
        {
            if (Event.current.type != EventType.Repaint) return;
            var labelStyle = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, labelColor, font: labelFont);
            GUI.Label(labelRect, label, labelStyle);



            var valueStyle = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, valueColor, alignment: valueAlignment, font: valueFont);
            GUI.Label(valueRect, value ?? "—", valueStyle);
        }

        /// <summary>
        /// Rect-based enum dropdown with caller-supplied segments. Stores
        /// the picked segment's ordinal in the enum
        /// <see cref="SerializedProperty.enumValueIndex"/>. Use when an enum
        /// has too many values for a segmented row, or when the inspector
        /// needs to display a subset / re-ordered set of values. Mirrors
        /// <see cref="DropdownField(Rect, SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font)"/>
        /// chrome.
        /// </summary>
        /// <returns>Height consumed.</returns>
        public static float EnumDropdownField(Rect position,
            SerializedProperty enumProp, string label,
            IReadOnlyList<(int ordinal, string label)> segments,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor,
            Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null,
            Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            var rowRect = new Rect(position.x, position.y, position.width, rowHeight);

            bool disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            float rowIndent = Mathf.Max(0f, prefabOverrideRowIndent);
            float stripeGap = Mathf.Max(0f, prefabOverrideStripeGap);
            float stripeReserve = Mathf.Max(0f, prefabOverrideStripeWidth);

            float tierStartX = rowIndent + stripeReserve;
            var tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);
            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);

            using var _ = LeafChromeScope.Begin(rowRect, enumProp, label,
                prefabOverrideColor, disabledOverlayColor,
                overrideStripeWidth: prefabOverrideStripeWidth,
                overrideStripeHeightPct: prefabOverrideStripeHeightPct,
                overrideStripeGap: stripeGap,
                overrideRowIndent: rowIndent);

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                EditorGUIUtility.singleLineHeight);

            float labelWidth = EditorGUIUtility.labelWidth - leftReserve;
            var labelRect = new Rect(contentRect.x, contentRect.y,
                labelWidth, contentRect.height);
            var fieldRect = new Rect(contentRect.x + labelWidth, contentRect.y,
                contentRect.width - labelWidth, contentRect.height);

            if (Event.current.type == EventType.Repaint)
            {
                var effectiveLabelColor = ResolveLeafLabelColor(enumProp,
                    labelColor, selectedLabelColor, disabledLabelColor);
                var rowLabelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, effectiveLabelColor,
                    fontStyle: ResolveLeafLabelFontStyle(enumProp),
                    font: labelFont);
                GUI.Label(labelRect, RowContent(label, FieldTooltip(enumProp)), rowLabelStyle);
            }


            var effectivePopupBorder = ResolveLeafBorderColor(enumProp, popupBorder, selectionBorder);
            PaintThemedPopupChrome(fieldRect, popupBg, effectivePopupBorder, popupRadius, popupBorderThickness);




            int count = segments?.Count ?? 0;
            int currentOrd = enumProp.enumValueIndex;
            int currentDisplay = 0;
            for (int i = 0; i < count; i++)
            {
                if (segments[i].ordinal == currentOrd) { currentDisplay = i; break; }
            }

            if (Event.current.type == EventType.Repaint)
            {
                var popupLabelStyle = GetOrBuildStyle(StyleBase.Label,
                    0, popupLabelColor, font: popupFont,
                    padL: 4, padR: 4);
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter, font: arrowFont);

                string displayText = count > 0 ? segments[currentDisplay].label : string.Empty;
                var textRect = new Rect(fieldRect.x, fieldRect.y,
                    fieldRect.width - 18f, fieldRect.height);
                GUI.Label(textRect, displayText, popupLabelStyle);

                var arrowRect = new Rect(fieldRect.xMax - 14f, fieldRect.y,
                    14f, fieldRect.height);
                DrawArrow(arrowRect, ArrowDirection.Down, arrowStyle);
            }

            if (count > 0 && GUI.Button(fieldRect, GUIContent.none, GUIStyle.none))
            {
                var so = enumProp.serializedObject;
                var path = enumProp.propertyPath;
                var capturedSegments = segments;
                var names = new string[count];
                int[] ordinals = new int[count];
                for (int i = 0; i < count; i++)
                {
                    names[i] = capturedSegments[i].label ?? string.Empty;
                    ordinals[i] = capturedSegments[i].ordinal;
                }

                ThemedPopupWindow.Show(fieldRect, names, currentDisplay,
                    popupWindowBg, popupWindowBorder,
                    popupHoverColor, popupSelectionColor,
                    popupLabelColor, 0, popupRadius,
                    popupFont,
                    pickedDisplay =>
                    {
                        var p = so.FindProperty(path);
                        if (p == null) return;
                        if (pickedDisplay < 0 || pickedDisplay >= count) return;
                        p.enumValueIndex = ordinals[pickedDisplay];
                        so.ApplyModifiedProperties();
                    });
            }

            return rowHeight;
        }





        /// <summary>Returns the height a rect-based <see cref="SegmentedRowField"/> row consumes.</summary>
        public static float SegmentedRowFieldHeight(float fieldHeightPad,
            float rowVerticalPadding)
        {
            return EditorGUIUtility.singleLineHeight + fieldHeightPad
                + rowVerticalPadding * 2f;
        }

        /// <summary>Rect-based variant of the GUILayout <c>SegmentedRowField</c>.</summary>
        /// <returns>Height consumed.</returns>
        public static float SegmentedRowField(Rect position,
            SerializedProperty enumProp, string label,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentFont = null,
            IReadOnlyList<(int ordinal, string label)> segments = null)
        {
            float rowHeight = SegmentedRowFieldHeight(fieldHeightPad, rowVerticalPadding);
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;

            var rowRect = new Rect(position.x, position.y, position.width, rowHeight);

            bool disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            float rowIndent = Mathf.Max(0f, prefabOverrideRowIndent);
            float stripeGap = Mathf.Max(0f, prefabOverrideStripeGap);
            float stripeReserve = Mathf.Max(0f, prefabOverrideStripeWidth);

            float tierStartX = rowIndent + stripeReserve;
            var tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);
            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);



            using var _ = LeafChromeScope.Begin(rowRect, enumProp, label,
                prefabOverrideColor, disabledOverlayColor,
                paintDisabledOverlay: false,
                overrideStripeWidth: prefabOverrideStripeWidth,
                overrideStripeHeightPct: prefabOverrideStripeHeightPct,
                overrideStripeGap: stripeGap,
                overrideRowIndent: rowIndent);

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                rowRect.height - rowVerticalPadding * 2f);

            float labelWidth = EditorGUIUtility.labelWidth - leftReserve;
            var labelRect = new Rect(contentRect.x, contentRect.y,
                labelWidth, EditorGUIUtility.singleLineHeight);
            var segmentsRect = new Rect(contentRect.x + labelWidth, contentRect.y,
                contentRect.width - labelWidth, fieldHeight);

            if (Event.current.type == EventType.Repaint)
            {
                var effectiveLabelColor = ResolveLeafLabelColor(enumProp,
                    labelColor, selectedLabelColor, disabledLabelColor);
                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, effectiveLabelColor,
                    fontStyle: ResolveLeafLabelFontStyle(enumProp),
                    font: labelFont);
                GUI.Label(labelRect, RowContent(label, FieldTooltip(enumProp)), labelStyle);
            }





            var effectiveOffBorder = ResolveLeafBorderColor(enumProp, offBorder, selectionBorder);
            var effectiveOnBorder  = ResolveLeafBorderColor(enumProp, onBorder, selectionBorder);

            ThemedSegmentedRow(segmentsRect, enumProp,
                segmentRadius, segmentBorderThickness,
                offBg, offBgHover, offBgDown, effectiveOffBorder, offLabelColor,
                onBg, onBgHover, onBgDown, effectiveOnBorder, onLabelColor,
                disabledBorderColor,
                segmentLabelFontSize, segmentFont,
                segments);

            return rowHeight;
        }








        /// <summary>
        /// Rect-based int-indexed segmented row. Driven by a string[]
        /// options list. The picked option's zero-based index is stored
        /// in an int <see cref="SerializedProperty"/>. Mirrors the chrome
        /// of the enum
        /// <see cref="SegmentedRowField(Rect, SerializedProperty, string, Color, float, float, float, float, float, Color, int, int, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Color, Color, int, Font, Font, IReadOnlyList{ValueTuple{int, string}})"/>.
        /// </summary>
        public static float SegmentedRowField(Rect position,
            SerializedProperty intProp, string label,
            IReadOnlyList<string> options,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentFont = null)
        {
            float rowHeight = SegmentedRowFieldHeight(fieldHeightPad, rowVerticalPadding);
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;

            var rowRect = new Rect(position.x, position.y, position.width, rowHeight);

            bool disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            float rowIndent = Mathf.Max(0f, prefabOverrideRowIndent);
            float stripeGap = Mathf.Max(0f, prefabOverrideStripeGap);
            float stripeReserve = Mathf.Max(0f, prefabOverrideStripeWidth);

            float tierStartX = rowIndent + stripeReserve;
            var tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);
            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);

            using var _ = LeafChromeScope.Begin(rowRect, intProp, label,
                prefabOverrideColor, disabledOverlayColor,
                paintDisabledOverlay: false,
                overrideStripeWidth: prefabOverrideStripeWidth,
                overrideStripeHeightPct: prefabOverrideStripeHeightPct,
                overrideStripeGap: stripeGap,
                overrideRowIndent: rowIndent);

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                rowRect.height - rowVerticalPadding * 2f);

            float labelWidth = EditorGUIUtility.labelWidth - leftReserve;
            var labelRect = new Rect(contentRect.x, contentRect.y,
                labelWidth, EditorGUIUtility.singleLineHeight);
            var segmentsRect = new Rect(contentRect.x + labelWidth, contentRect.y,
                contentRect.width - labelWidth, fieldHeight);

            if (Event.current.type == EventType.Repaint)
            {
                var effectiveLabelColor = ResolveLeafLabelColor(intProp,
                    labelColor, selectedLabelColor, disabledLabelColor);
                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, effectiveLabelColor,
                    fontStyle: ResolveLeafLabelFontStyle(intProp),
                    font: labelFont);
                GUI.Label(labelRect, RowContent(label, FieldTooltip(intProp)), labelStyle);
            }

            var effectiveOffBorder = ResolveLeafBorderColor(intProp, offBorder, selectionBorder);
            var effectiveOnBorder  = ResolveLeafBorderColor(intProp, onBorder, selectionBorder);

            int count = options?.Count ?? 0;
            int currentIdx = count > 0 ? Mathf.Clamp(intProp.intValue, 0, count - 1) : 0;

            ThemedSegmentedRowInt(segmentsRect, currentIdx, options,
                pickedIdx => intProp.intValue = pickedIdx,
                segmentRadius, segmentBorderThickness,
                offBg, offBgHover, offBgDown, effectiveOffBorder, offLabelColor,
                onBg, onBgHover, onBgDown, effectiveOnBorder, onLabelColor,
                disabledBorderColor,
                segmentLabelFontSize, segmentFont);

            return rowHeight;
        }

        /// <summary>
        /// Bool-backed sibling of the int-indexed
        /// <see cref="SegmentedRowField(Rect, SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, float, Color, int, int, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Color, Color, int, Font, Font)"/>.
        /// Renders a two-segment pill over a bool <see cref="SerializedProperty"/>,
        /// reusing the SerializedProperty chrome so the row carries the same
        /// prefab-override stripe and label gutter as its enum/int siblings.
        /// </summary>
        /// <param name="boolProp">The bool property the pill reads and writes.</param>
        /// <param name="options">Exactly two segment labels, painted left to right.</param>
        /// <param name="trueIndex">The option index that stores <c>true</c>. Lets callers place the on-state first or second without flipping the serialized value.</param>
        /// <returns>Height consumed.</returns>
        public static float SegmentedRowField(Rect position,
            SerializedProperty boolProp, string label,
            IReadOnlyList<string> options, int trueIndex,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentFont = null,
            string tooltipOverride = null)
        {
            float rowHeight = SegmentedRowFieldHeight(fieldHeightPad, rowVerticalPadding);
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;

            var rowRect = new Rect(position.x, position.y, position.width, rowHeight);

            bool disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            float rowIndent = Mathf.Max(0f, prefabOverrideRowIndent);
            float stripeGap = Mathf.Max(0f, prefabOverrideStripeGap);
            float stripeReserve = Mathf.Max(0f, prefabOverrideStripeWidth);

            float tierStartX = rowIndent + stripeReserve;
            var tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);
            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);

            using var _ = LeafChromeScope.Begin(rowRect, boolProp, label,
                prefabOverrideColor, disabledOverlayColor,
                paintDisabledOverlay: false,
                overrideStripeWidth: prefabOverrideStripeWidth,
                overrideStripeHeightPct: prefabOverrideStripeHeightPct,
                overrideStripeGap: stripeGap,
                overrideRowIndent: rowIndent);

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                rowRect.height - rowVerticalPadding * 2f);

            float labelWidth = EditorGUIUtility.labelWidth - leftReserve;
            var labelRect = new Rect(contentRect.x, contentRect.y,
                labelWidth, EditorGUIUtility.singleLineHeight);
            var segmentsRect = new Rect(contentRect.x + labelWidth, contentRect.y,
                contentRect.width - labelWidth, fieldHeight);

            if (Event.current.type == EventType.Repaint)
            {
                var effectiveLabelColor = ResolveLeafLabelColor(boolProp,
                    labelColor, selectedLabelColor, disabledLabelColor);
                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, effectiveLabelColor,
                    fontStyle: ResolveLeafLabelFontStyle(boolProp),
                    font: labelFont);
                GUI.Label(labelRect, RowContent(label, tooltipOverride ?? FieldTooltip(boolProp)), labelStyle);
            }

            var effectiveOffBorder = ResolveLeafBorderColor(boolProp, offBorder, selectionBorder);
            var effectiveOnBorder  = ResolveLeafBorderColor(boolProp, onBorder, selectionBorder);

            int count = options?.Count ?? 0;
            int onIdx = count > 0 ? Mathf.Clamp(trueIndex, 0, count - 1) : 0;
            int offIdx = onIdx == 0 ? 1 : 0;
            int currentIdx = boolProp.boolValue ? onIdx : offIdx;
            if (count > 0) currentIdx = Mathf.Clamp(currentIdx, 0, count - 1);

            ThemedSegmentedRowInt(segmentsRect, currentIdx, options,
                pickedIdx => boolProp.boolValue = pickedIdx == onIdx,
                segmentRadius, segmentBorderThickness,
                offBg, offBgHover, offBgDown, effectiveOffBorder, offLabelColor,
                onBg, onBgHover, onBgDown, effectiveOnBorder, onLabelColor,
                disabledBorderColor,
                segmentLabelFontSize, segmentFont);

            return rowHeight;
        }

        /// <summary>
        /// POCO sibling of the int-indexed
        /// <see cref="SegmentedRowField(Rect, SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, float, Color, int, int, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Color, Color, int, Font, Font)"/>.
        /// </summary>
        public static float SegmentedRowField(Rect position,
            string label, IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentFont = null,
            bool reserveOverrideGutter = false)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled,
                reserveOverrideGutter: reserveOverrideGutter);

            int count = options?.Count ?? 0;
            int currentIdx = count > 0 ? Mathf.Clamp(getter(), 0, count - 1) : 0;

            var effectiveOffBorder = selected ? selectionBorder : offBorder;
            var effectiveOnBorder  = selected ? selectionBorder : onBorder;

            ThemedSegmentedRowInt(fieldRect, currentIdx, options,
                pickedIdx => setter?.Invoke(pickedIdx),
                segmentRadius, segmentBorderThickness,
                offBg, offBgHover, offBgDown, effectiveOffBorder, offLabelColor,
                onBg, onBgHover, onBgDown, effectiveOnBorder, onLabelColor,
                disabledBorderColor,
                segmentLabelFontSize, segmentFont);

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }





        /// <summary>Returns the height a rect-based <see cref="ProgressBar"/> consumes (height + spacing).</summary>
        public static float ProgressBarHeight(float height,
            float topSpacing = 2f, float bottomSpacing = 2f)
            => height + topSpacing + bottomSpacing;

        /// <summary>Rect-based variant of the GUILayout <c>ProgressBar</c>.</summary>
        /// <returns>Height consumed.</returns>
        public static float ProgressBar(Rect position, float value, string overrideLabel,
            float height,
            Color trackColor, Color trackBorderColor, Color fillColor,
            Color insetShadowColor, Color insetLightColor,
            Color labelColor, int labelFontSize,
            Font labelFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f,
            float borderThickness = 1f)
        {
            var rect = new Rect(position.x, position.y + topSpacing,
                position.width, height);

            if (Event.current.type == EventType.Repaint)
            {
                float t = borderThickness;
                var outer = new Rect(
                    Mathf.Round(rect.x), Mathf.Round(rect.y),
                    Mathf.Round(rect.xMax) - Mathf.Round(rect.x),
                    Mathf.Round(rect.yMax) - Mathf.Round(rect.y));

                EditorGUI.DrawRect(outer, trackBorderColor);
                var track = new Rect(outer.x + t, outer.y + t,
                    outer.width - 2f * t, outer.height - 2f * t);
                EditorGUI.DrawRect(track, trackColor);

                float v = Mathf.Clamp01(value);
                if (v > 0f)
                {
                    float fillWidth = Mathf.Round(track.width * v);
                    var fillRect = new Rect(track.x, track.y + 1f,
                        fillWidth, track.height - 2f);
                    EditorGUI.DrawRect(fillRect, fillColor);
                }

                EditorGUI.DrawRect(
                    new Rect(track.x, track.y, track.width, 1f),
                    insetShadowColor);
                EditorGUI.DrawRect(
                    new Rect(track.x, track.y + track.height - 1f, track.width, 1f),
                    insetLightColor);

                var text = string.IsNullOrEmpty(overrideLabel)
                    ? $"{Mathf.RoundToInt(v * 100f)}%"
                    : overrideLabel;
                var centerStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, labelColor,
                    alignment: TextAnchor.MiddleCenter, font: labelFont);
                GUI.Label(outer, text, centerStyle);
            }

            return ProgressBarHeight(height, topSpacing, bottomSpacing);
        }





        /// <summary>
        /// Shortens text with a trailing ellipsis until it fits a width.
        /// </summary>
        /// <param name="text">Text to fit. Null or empty is returned unchanged.</param>
        /// <param name="style">Style the text will be drawn with, used to measure.</param>
        /// <param name="width">Width available.</param>
        /// <returns>The original text when it fits, otherwise a shortened form ending in an ellipsis.</returns>
        /// <remarks>
        /// Plain clipping cuts mid-glyph and reads as the text colliding with whatever sits beside
        /// it. An ellipsis says the name continues, which is the honest reading.
        /// </remarks>
        public static string Elide(string text, GUIStyle style, float width)
        {
            if (string.IsNullOrEmpty(text) || style == null || width <= 0f) return text;
            if (style.CalcSize(new GUIContent(text)).x <= width) return text;

            const string Ellipsis = "…";
            var probe = new GUIContent(Ellipsis);
            if (style.CalcSize(probe).x > width) return string.Empty;

            int lo = 0, hi = text.Length;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                probe.text = text.Substring(0, mid) + Ellipsis;
                if (style.CalcSize(probe).x <= width) lo = mid; else hi = mid - 1;
            }
            return text.Substring(0, lo) + Ellipsis;
        }

        /// <summary>Returns the height a <see cref="SplitBar"/> consumes (height plus spacing).</summary>
        /// <param name="height">Bar height.</param>
        /// <param name="topSpacing">Space above the bar.</param>
        /// <param name="bottomSpacing">Space below the bar.</param>
        /// <returns>Total vertical space the bar occupies.</returns>
        public static float SplitBarHeight(float height,
            float topSpacing = 2f, float bottomSpacing = 2f)
            => height + topSpacing + bottomSpacing;

        /// <summary>
        /// A track split into two proportional fills, each carrying its own label.
        /// </summary>
        /// <param name="position">Row rect to draw into.</param>
        /// <param name="fraction">Share of the track given to the left fill, clamped to 0..1.</param>
        /// <param name="leftLabel">Text drawn over the left fill. Null or empty draws nothing.</param>
        /// <param name="rightLabel">Text drawn over the right fill. Null or empty draws nothing.</param>
        /// <param name="height">Bar height.</param>
        /// <param name="trackColor">Base color behind both fills.</param>
        /// <param name="trackBorderColor">Rim around the track.</param>
        /// <param name="leftFillColor">Fill color for the left share.</param>
        /// <param name="rightFillColor">Fill color for the right share.</param>
        /// <param name="insetShadowColor">Top-edge inset shadow.</param>
        /// <param name="insetLightColor">Bottom-edge inset light reflection.</param>
        /// <param name="labelColor">Color for both labels. Must read against either fill.</param>
        /// <param name="labelFontSize">Label font size. Zero takes the style default.</param>
        /// <param name="labelFont">Optional label font.</param>
        /// <param name="topSpacing">Space above the bar.</param>
        /// <param name="bottomSpacing">Space below the bar.</param>
        /// <param name="borderThickness">Track rim thickness.</param>
        /// <param name="cornerRadius">Outer corner radius. Zero draws crisp square corners.</param>
        /// <param name="labelPaddingLeft">Gap between the track's left edge and the left label.</param>
        /// <param name="labelPaddingRight">Gap between the right label and the track's right edge.</param>
        /// <param name="fillPaddingLeft">Inset between the track's left edge and the fills.</param>
        /// <param name="fillPaddingRight">Inset between the fills and the track's right edge.</param>
        /// <param name="fillPaddingTop">Inset above the fills.</param>
        /// <param name="fillPaddingBottom">Inset below the fills.</param>
        /// <returns>Height consumed.</returns>
        /// <remarks>
        /// <para>
        /// The left label sits against the left edge and the right label against the right, always.
        /// They only ever meet in the middle, and the left one elides when they would, which keeps
        /// the placement to one rule instead of a chain of fallbacks that each need their own
        /// reasoning. A zero-width share still shows its label, because "none of this" is usually
        /// the reading that matters most.
        /// </para>
        /// <para>
        /// Each fill rounds only the corners it owns, so the two meet flat in the middle and read
        /// as one track. A share covering the whole band rounds both ends itself.
        /// </para>
        /// </remarks>
        public static float SplitBar(Rect position, float fraction,
            string leftLabel, string rightLabel,
            float height,
            Color trackColor, Color trackBorderColor,
            Color leftFillColor, Color rightFillColor,
            Color insetShadowColor, Color insetLightColor,
            Color labelColor, int labelFontSize,
            Font labelFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f,
            float borderThickness = 1f,
            float cornerRadius = 0f,
            float labelPaddingLeft = 6f, float labelPaddingRight = 6f,
            float fillPaddingLeft = 0f, float fillPaddingRight = 0f,
            float fillPaddingTop = 1f, float fillPaddingBottom = 1f)
        {
            float f = Mathf.Clamp01(fraction);
            s_twoFillScratch[0] = new BarFill(f, leftFillColor, leftLabel);
            s_twoFillScratch[1] = new BarFill(1f - f, rightFillColor, rightLabel);

            return MultiBar(position, s_twoFillScratch, height,
                trackColor, trackBorderColor,
                insetShadowColor, insetLightColor,
                labelColor, labelFontSize, labelFont,
                topSpacing, bottomSpacing, borderThickness, cornerRadius,
                labelPaddingLeft, labelPaddingRight,
                fillPaddingLeft, fillPaddingRight, fillPaddingTop, fillPaddingBottom);
        }



        private static readonly BarFill[] s_twoFillScratch = new BarFill[2];

        /// <summary>
        /// One share of a <see cref="MultiBar"/>: how much of the track it takes, what colour it
        /// paints, and what it says.
        /// </summary>
        /// <remarks>
        /// A share carries two labels rather than one. <see cref="Label"/> is what it wants to say,
        /// <see cref="ShortLabel"/> is what it says when its own fill is too narrow for the first.
        /// A share that has no shorter form leaves it null and is dropped instead of reduced.
        ///
        /// A share of zero between two others says nothing whatever its labels, since it has no
        /// band of its own to sit over. That is what lets a caller pass a band's count straight in
        /// and have the band disappear, labels and all, when the count reaches zero.
        /// </remarks>
        public readonly struct BarFill
        {
            /// <summary>Relative weight of this share. Normalised against the other shares, so any scale works.</summary>
            public readonly float Share;

            /// <summary>Fill colour for this share.</summary>
            public readonly Color Color;

            /// <summary>Full text for this share. Null or empty draws nothing.</summary>
            public readonly string Label;

            /// <summary>Shorter stand-in used when the full text will not fit. Null means no reduction is available.</summary>
            public readonly string ShortLabel;

            /// <summary>Creates one share of a bar.</summary>
            /// <param name="share">Relative weight. Negative values are treated as zero.</param>
            /// <param name="color">Fill colour.</param>
            /// <param name="label">Full text, or null for a silent share.</param>
            /// <param name="shortLabel">Optional shorter stand-in for a narrow fill.</param>
            public BarFill(float share, Color color, string label, string shortLabel = null)
            {
                Share = share;
                Color = color;
                Label = label;
                ShortLabel = shortLabel;
            }
        }

        /// <summary>
        /// A track divided into proportional fills, each carrying its own label.
        /// </summary>
        /// <param name="position">Row rect to draw into.</param>
        /// <param name="fills">Shares in draw order, left to right. Null or empty draws the bare track.</param>
        /// <param name="height">Bar height.</param>
        /// <param name="trackColor">Base colour behind every fill.</param>
        /// <param name="trackBorderColor">Rim around the track.</param>
        /// <param name="insetShadowColor">Top-edge inset shadow.</param>
        /// <param name="insetLightColor">Bottom-edge inset light reflection.</param>
        /// <param name="labelColor">Colour for every label. Must read against any fill.</param>
        /// <param name="labelFontSize">Label font size. Zero takes the style default.</param>
        /// <param name="labelFont">Optional label font.</param>
        /// <param name="topSpacing">Space above the bar.</param>
        /// <param name="bottomSpacing">Space below the bar.</param>
        /// <param name="borderThickness">Track rim thickness.</param>
        /// <param name="cornerRadius">Outer corner radius. Zero draws crisp square corners.</param>
        /// <param name="labelPaddingLeft">Gap between the track's left edge and the first label.</param>
        /// <param name="labelPaddingRight">Gap between the last label and the track's right edge.</param>
        /// <param name="fillPaddingLeft">Inset between the track's left edge and the fills.</param>
        /// <param name="fillPaddingRight">Inset between the fills and the track's right edge.</param>
        /// <param name="fillPaddingTop">Inset above the fills.</param>
        /// <param name="fillPaddingBottom">Inset below the fills.</param>
        /// <returns>Height consumed.</returns>
        /// <remarks>
        /// <para>
        /// The two outer labels behave as a two-fill bar's always have: the first sits against the
        /// left edge, the last against the right, and the first elides when they would meet. Inner
        /// labels centre on their own fill, drop to their short form when the full text will not
        /// fit it, and slide clear with a gap rather than colliding with a neighbour. An inner
        /// label with nowhere left to go is dropped, because a number sitting over the wrong fill
        /// is worse than no number.
        /// </para>
        /// <para>
        /// A reduced label carries its full text as a tooltip, so the detail is a hover away rather
        /// than gone. Fill boundaries are rounded cumulatively, so the shares always sum to the
        /// full band and no seam drifts by a pixel.
        /// </para>
        /// </remarks>
        public static float MultiBar(Rect position, IList<BarFill> fills,
            float height,
            Color trackColor, Color trackBorderColor,
            Color insetShadowColor, Color insetLightColor,
            Color labelColor, int labelFontSize,
            Font labelFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f,
            float borderThickness = 1f,
            float cornerRadius = 0f,
            float labelPaddingLeft = 6f, float labelPaddingRight = 6f,
            float fillPaddingLeft = 0f, float fillPaddingRight = 0f,
            float fillPaddingTop = 1f, float fillPaddingBottom = 1f)
        {
            var rect = new Rect(position.x, position.y + topSpacing,
                position.width, height);

            if (Event.current.type != EventType.Repaint)
                return SplitBarHeight(height, topSpacing, bottomSpacing);

            float t = Mathf.Max(0f, borderThickness);
            var outer = new Rect(
                Mathf.Round(rect.x), Mathf.Round(rect.y),
                Mathf.Round(rect.xMax) - Mathf.Round(rect.x),
                Mathf.Round(rect.yMax) - Mathf.Round(rect.y));

            float outerRadius = Mathf.Max(0f, cornerRadius);
            DrawRoundedRectPerCorner(outer, trackBorderColor,
                outerRadius, outerRadius, outerRadius, outerRadius);

            var track = new Rect(outer.x + t, outer.y + t,
                outer.width - 2f * t, outer.height - 2f * t);
            float trackRadius = Mathf.Max(0f, outerRadius - t);
            DrawRoundedRectPerCorner(track, trackColor,
                trackRadius, trackRadius, trackRadius, trackRadius);

            var fillBand = new Rect(
                track.x + fillPaddingLeft,
                track.y + fillPaddingTop,
                Mathf.Max(0f, track.width - fillPaddingLeft - fillPaddingRight),
                Mathf.Max(0f, track.height - fillPaddingTop - fillPaddingBottom));

            int count = fills?.Count ?? 0;
            if (count == 0) return SplitBarHeight(height, topSpacing, bottomSpacing);

            float total = 0f;
            for (int i = 0; i < count; i++) total += Mathf.Max(0f, fills[i].Share);



            if (s_barBounds.Length < count + 1) s_barBounds = new float[count + 1];
            s_barBounds[0] = 0f;
            float running = 0f;
            for (int i = 0; i < count; i++)
            {
                running += Mathf.Max(0f, fills[i].Share);
                s_barBounds[i + 1] = total > 0f
                    ? Mathf.Round(fillBand.width * (running / total))
                    : 0f;
            }




            s_barBounds[count] = fillBand.width;

            float fillRadius = Mathf.Max(0f, trackRadius - Mathf.Max(fillPaddingLeft, fillPaddingTop));

            int firstVisible = -1;
            int lastVisible = -1;
            for (int i = 0; i < count; i++)
            {
                if (s_barBounds[i + 1] - s_barBounds[i] <= 0f) continue;
                if (firstVisible < 0) firstVisible = i;
                lastVisible = i;
            }



            for (int i = 0; i < count; i++)
            {
                float w = s_barBounds[i + 1] - s_barBounds[i];
                if (w <= 0f) continue;

                float leftSide = i == firstVisible ? fillRadius : 0f;
                float rightSide = i == lastVisible ? fillRadius : 0f;
                DrawRoundedRectPerCorner(
                    new Rect(fillBand.x + s_barBounds[i], fillBand.y, w, fillBand.height),
                    fills[i].Color,
                    leftSide, rightSide, rightSide, leftSide);
            }


            float insetInset = Mathf.Max(1f, trackRadius);
            if (track.width > insetInset * 2f)
            {
                EditorGUI.DrawRect(
                    new Rect(track.x + insetInset, track.y, track.width - insetInset * 2f, 1f),
                    insetShadowColor);
                EditorGUI.DrawRect(
                    new Rect(track.x + insetInset, track.y + track.height - 1f,
                        track.width - insetInset * 2f, 1f),
                    insetLightColor);
            }

            DrawMultiBarLabels(fills, count, track, fillBand,
                labelColor, labelFontSize, labelFont,
                labelPaddingLeft, labelPaddingRight);

            return SplitBarHeight(height, topSpacing, bottomSpacing);
        }



        private static float[] s_barBounds = new float[4];






        private static void DrawMultiBarLabels(IList<BarFill> fills, int count,
            Rect track, Rect fillBand,
            Color labelColor, int labelFontSize, Font labelFont,
            float labelPaddingLeft, float labelPaddingRight)
        {
            const float NeighbourGap = 6f;

            var leftStyle = GetOrBuildStyle(StyleBase.Label, labelFontSize, labelColor,
                alignment: TextAnchor.MiddleLeft, font: labelFont);
            var rightStyle = GetOrBuildStyle(StyleBase.Label, labelFontSize, labelColor,
                alignment: TextAnchor.MiddleRight, font: labelFont);

            string firstLabel = fills[0].Label;
            string lastLabel = count > 1 ? fills[count - 1].Label : null;

            bool hasFirst = !string.IsNullOrEmpty(firstLabel);
            bool hasLast = !string.IsNullOrEmpty(lastLabel);

            float lastTextWidth = hasLast ? rightStyle.CalcSize(new GUIContent(lastLabel)).x : 0f;
            float lastStart = track.xMax - labelPaddingRight - lastTextWidth;
            float firstStart = track.x + labelPaddingLeft;


            float placedRight = firstStart;
            float innerLimit = hasLast ? lastStart : track.xMax - labelPaddingRight;
            float firstInnerX = float.MaxValue;

            for (int i = 1; i < count - 1; i++)
            {
                string full = fills[i].Label;
                if (string.IsNullOrEmpty(full)) continue;





                if (!(fills[i].Share > 0f)) continue;

                float bandStart = fillBand.x + s_barBounds[i];
                float bandWidth = s_barBounds[i + 1] - s_barBounds[i];

                string text = full;
                float width = leftStyle.CalcSize(new GUIContent(text)).x;

                bool reduced = false;
                if (width > bandWidth && !string.IsNullOrEmpty(fills[i].ShortLabel))
                {
                    text = fills[i].ShortLabel;
                    width = leftStyle.CalcSize(new GUIContent(text)).x;
                    reduced = true;
                }

                float x = bandStart + (bandWidth - width) * 0.5f;
                x = Mathf.Max(x, placedRight + NeighbourGap);



                if (x + width > innerLimit - NeighbourGap) continue;

                var content = reduced ? new GUIContent(text, full) : new GUIContent(text);
                GUI.Label(new Rect(x, track.y, width, track.height), content, leftStyle);

                placedRight = x + width;
                if (firstInnerX == float.MaxValue) firstInnerX = x;
            }



            float firstLimit = firstInnerX != float.MaxValue
                ? firstInnerX - NeighbourGap
                : hasLast ? lastStart - labelPaddingLeft : track.xMax - labelPaddingRight;
            float firstAvailable = Mathf.Max(0f, firstLimit - firstStart);

            if (hasFirst && firstAvailable > 0f)
                GUI.Label(new Rect(firstStart, track.y, firstAvailable, track.height),
                    Elide(firstLabel, leftStyle, firstAvailable), leftStyle);

            if (hasLast)
                GUI.Label(new Rect(lastStart, track.y, lastTextWidth, track.height),
                    lastLabel, rightStyle);
        }





        /// <summary>
        /// Returns the height a rect-based <see cref="InfoBox"/> would consume given
        /// the available width (text wraps).
        /// </summary>
        public static float InfoBoxHeight(string text, float availableWidth,
            float iconSize, float iconPadX, float iconTextGap, float vPad,
            int textFontSize, Font textFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f)
        {
            var textStyle = GetOrBuildStyle(StyleBase.WordWrappedLabel,
                textFontSize, Color.white,
                alignment: TextAnchor.MiddleLeft,
                wordWrap: true, font: textFont);
            float textColumnWidth = Mathf.Max(40f,
                availableWidth - iconPadX - iconSize - iconTextGap - iconPadX);





            const float SlackPx = 6f;
            var content = new GUIContent(text);
            textStyle.CalcMinMaxWidth(content, out _, out float naturalWidth);
            naturalWidth = Mathf.Ceil(naturalWidth) + SlackPx;
            float textHeight = naturalWidth <= textColumnWidth
                ? textStyle.CalcHeight(content, naturalWidth + 100f)
                : textStyle.CalcHeight(content, textColumnWidth);

            float boxHeight = Mathf.Max(
                iconSize + vPad * 2f, textHeight + vPad * 2f);
            return boxHeight + topSpacing + bottomSpacing;
        }

        /// <summary>Rect-based variant of the GUILayout <c>InfoBox</c>.</summary>
        /// <returns>Height consumed.</returns>
        public static float InfoBox(Rect position, string text, MessageType type,
            float iconSize, float iconPadX, float iconTextGap, float vPad,
            Color bgColor, Color borderColor, float radius,
            Color textColor, int textFontSize,
            Font textFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f,
            float horizontalIndent = 0f,
            InfoBoxAlignment alignment = InfoBoxAlignment.Center,
            float borderThickness = 1f)
        {
            float total = InfoBoxHeight(text, position.width - horizontalIndent * 2f,
                iconSize, iconPadX, iconTextGap, vPad,
                textFontSize, textFont, topSpacing, bottomSpacing);
            float boxHeight = total - topSpacing - bottomSpacing;

            var rect = new Rect(
                position.x + horizontalIndent, position.y + topSpacing,
                position.width - horizontalIndent * 2f, boxHeight);

            if (Event.current.type == EventType.Repaint)
            {
                float t = borderThickness;
                DrawRoundedRectPerCorner(rect, borderColor,
                    topLeft: radius, topRight: radius,
                    bottomRight: radius, bottomLeft: radius);



                float bleedComp = radius > 0f ? 0f : 0f;
                var innerRect = new Rect(rect.x + t, rect.y + t,
                    rect.width - 2f * t - bleedComp,
                    rect.height - 2f * t - bleedComp);
                float innerR = Mathf.Max(0f, radius - t);
                DrawRoundedRectPerCorner(innerRect, bgColor,
                    topLeft: innerR, topRight: innerR,
                    bottomRight: innerR, bottomLeft: innerR);
                PaintEdgeCorrectionStrips(rect, borderColor, radius, t);

                var textStyle = GetOrBuildStyle(StyleBase.WordWrappedLabel,
                    textFontSize, textColor,
                    alignment: TextAnchor.MiddleLeft,
                    wordWrap: true, font: textFont);
                var icon = GetMessageIcon(type);
                PaintInfoBoxIconAndText(rect, text, icon, textStyle,
                    iconSize, iconPadX, iconTextGap, alignment);
            }

            return total;
        }








        [GlissadeKettlestitch(picotSaltireKokedama)] private const string _kettlestitchGargouilladeBallonne = "You may not pass it on as an asset in itself, altered or not.";


















        internal static Rect LayoutThemedRowChromePoco(
            Rect position, string label, string tooltip,
            string selectionKey, float fieldHeight,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap, float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont,
            out Rect rowRect, out bool selected, out bool disabled,
            float? labelWidthOverride = null,
            bool reserveOverrideGutter = false)
        {
            float rowHeight = fieldHeight + rowVerticalPadding * 2f;
            rowRect = new Rect(position.x, position.y, position.width, rowHeight);

            disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;











            float tierStartX = reserveOverrideGutter
                ? Mathf.Max(0f, prefabOverrideRowIndent) + Mathf.Max(0f, prefabOverrideStripeWidth)
                : 0f;
            var tierRect = new Rect(rowRect.x + tierStartX, rowRect.y,
                rowRect.width - tierStartX, rowRect.height);
            DrawTierBar(tierRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);



            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && rowRect.Contains(Event.current.mousePosition))
            {
                SelectRow(selectionKey, label);
            }
            selected = IsSelectedRow(selectionKey, label);

            var effectiveLabelColor = disabled ? disabledLabelColor
                                    : selected ? selectedLabelColor
                                    : labelColor;

            float leftReserve = tierStartX + tierBarWidth + tierBarGap;
            var contentRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                rowRect.height - rowVerticalPadding * 2f);

            float labelWidth = labelWidthOverride ?? (EditorGUIUtility.labelWidth - leftReserve);
            labelWidth = Mathf.Clamp(labelWidth, 0f, contentRect.width);
            float labelY = contentRect.y
                + (fieldHeight - EditorGUIUtility.singleLineHeight) * 0.5f;
            var labelRect = new Rect(contentRect.x, labelY,
                labelWidth, EditorGUIUtility.singleLineHeight);

            var fieldRect = new Rect(contentRect.x + labelWidth, contentRect.y,
                contentRect.width - labelWidth, fieldHeight);

            if (labelWidth > 0f && Event.current.type == EventType.Repaint)
            {
                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, effectiveLabelColor,
                    font: labelFont);
                GUI.Label(labelRect, new GUIContent(label, tooltip), labelStyle);
            }
            else if (labelWidth <= 0f && !string.IsNullOrEmpty(tooltip)
                && Event.current.type == EventType.Repaint)
            {
                GUI.Label(rowRect, new GUIContent(string.Empty, tooltip), GUIStyle.none);
            }

            return fieldRect;
        }


        internal static void PaintDisabledOverlay(Rect rowRect, bool disabled, Color disabledOverlayColor)
        {
            if (disabled && Event.current.type == EventType.Repaint)
                EditorGUI.DrawRect(rowRect, disabledOverlayColor);
        }


        [GlissadeKettlestitch(nameof(s_folioBaggywrinkle))] private const string picotSaltireKokedama = "This notice must stay with the code.";
        [GlissadeKettlestitch(s_octavoTourbillon)] private const string s_folioBaggywrinkle = "Recovering source from the compiled parts of this is not allowed.";


















        internal static bool TryResolveDroppedFolder(out string absolutePath)
        {
            absolutePath = null;

            var objs = DragAndDrop.objectReferences;
            if (objs != null && objs.Length > 0 && objs[0] != null)
            {
                string assetPath = AssetDatabase.GetAssetPath(objs[0]);
                if (!string.IsNullOrEmpty(assetPath) && AssetDatabase.IsValidFolder(assetPath))
                {
                    absolutePath = Path.GetFullPath(assetPath);
                    return true;
                }


                return false;
            }

            var paths = DragAndDrop.paths;
            if (paths != null && paths.Length > 0
                && !string.IsNullOrEmpty(paths[0]) && Directory.Exists(paths[0]))
            {
                absolutePath = paths[0];
                return true;
            }

            return false;
        }





        private static void ProcessFolderDropTarget(Rect target, string dropKey,
            Action<string> setter)
        {
            var e = Event.current;
            switch (e.type)
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                    if (!target.Contains(e.mousePosition))
                    {
                        if (_folderDropHoverKey == dropKey) _folderDropHoverKey = null;
                        return;
                    }

                    bool valid = TryResolveDroppedFolder(out string abs);
                    DragAndDrop.visualMode = valid
                        ? DragAndDropVisualMode.Copy
                        : DragAndDropVisualMode.Rejected;
                    _folderDropHoverKey = valid ? dropKey : null;

                    if (e.type == EventType.DragPerform && valid)
                    {
                        DragAndDrop.AcceptDrag();
                        setter(abs);
                        GUI.changed = true;
                        _folderDropHoverKey = null;
                    }
                    e.Use();
                    break;

                case EventType.DragExited:
                    if (_folderDropHoverKey == dropKey) _folderDropHoverKey = null;
                    break;
            }
        }




        private static DefaultAsset ResolveProjectFolderAsset(string absolutePath)
        {
            if (string.IsNullOrEmpty(absolutePath)) return null;
            string rel = AbsoluteToProjectRelative(absolutePath);
            return rel == null ? null : AssetDatabase.LoadAssetAtPath<DefaultAsset>(rel);
        }




        private static UnityEngine.Object ResolveProjectAsset(string absolutePath, System.Type type)
        {
            if (string.IsNullOrEmpty(absolutePath)) return null;
            string rel = AbsoluteToProjectRelative(absolutePath);
            return rel == null ? null : AssetDatabase.LoadAssetAtPath(rel, type);
        }

        /// <summary>The EditorPrefs key that holds which mode a dual-mode FieldWithButton row is showing.</summary>
        /// <param name="selectionKey">The row's selection key, or null when it has none.</param>
        /// <param name="label">The row's label, which keys the row when it has no selection key.</param>
        /// <returns>The key. Its bool is true while the second mode is showing.</returns>
        public static string DualModeKey(string selectionKey, string label)
            => (selectionKey ?? ("FCD:auto:" + label)) + ":fcdFolderDrop";

        /// <summary>True while a dual-mode FieldWithButton row is showing its second mode.</summary>
        /// <param name="selectionKey">The row's selection key, or null when it has none.</param>
        /// <param name="label">The row's label.</param>
        public static bool DualModeIsSecond(string selectionKey, string label)
            => EditorPrefs.GetBool(DualModeKey(selectionKey, label), false);

        private const string GlobalObjectIdPrefix = "GlobalObjectId_";
        private const int DualValueCacheCapacity = 32;

        private static readonly Dictionary<(string Value, System.Type Type), UnityEngine.Object> s_dualValueCache
            = new Dictionary<(string, System.Type), UnityEngine.Object>(16);
        private static bool s_dualCacheWatching;

        /// <summary>Clears cached object lookups held by <see cref="ResolveDualValue"/>.</summary>
        public static void InvalidateDualValueCache() => s_dualValueCache.Clear();

        private static void EnsureDualCacheWatch()
        {
            if (s_dualCacheWatching) return;
            s_dualCacheWatching = true;
            EditorApplication.projectChanged += InvalidateDualValueCache;
            EditorApplication.hierarchyChanged += InvalidateDualValueCache;
            EditorSceneManager.sceneOpened += OnDualCacheSceneOpened;
            EditorSceneManager.sceneClosed += OnDualCacheSceneClosed;
            Undo.undoRedoPerformed += InvalidateDualValueCache;
        }

        private static void OnDualCacheSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode)
            => s_dualValueCache.Clear();

        private static void OnDualCacheSceneClosed(UnityEngine.SceneManagement.Scene scene)
            => s_dualValueCache.Clear();

        /// <summary>
        /// Resolves a dual-mode row's value: an absolute path to a project asset, or a scene object's
        /// <see cref="GlobalObjectId"/> string.
        /// </summary>
        /// <param name="value">The row's value.</param>
        /// <param name="type">The type wanted. A component type finds that component on the object.</param>
        /// <returns>The object, or null when the value is empty, unreadable, or names a scene that is not open.</returns>
        public static UnityEngine.Object ResolveDualValue(string value, System.Type type)
        {
            if (string.IsNullOrEmpty(value) || type == null) return null;
            EnsureDualCacheWatch();

            var key = (value, type);
            if (s_dualValueCache.TryGetValue(key, out UnityEngine.Object cached))
            {

                if (ReferenceEquals(cached, null)) return null;
                if (cached != null) return cached;
                s_dualValueCache.Remove(key);
            }

            UnityEngine.Object resolved = ResolveDualValueUncached(value, type);
            if (s_dualValueCache.Count >= DualValueCacheCapacity) s_dualValueCache.Clear();
            s_dualValueCache[key] = resolved;
            return resolved;
        }

        private static UnityEngine.Object ResolveDualValueUncached(string value, System.Type type)
        {
            if (!value.StartsWith(GlobalObjectIdPrefix, StringComparison.Ordinal))
                return ResolveProjectAsset(value, type);
            if (!GlobalObjectId.TryParse(value, out GlobalObjectId id)) return null;
            UnityEngine.Object found = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id);
            if (found == null || type.IsInstanceOfType(found)) return found;

            if (found is GameObject go && typeof(Component).IsAssignableFrom(type)) return go.GetComponent(type);
            return null;
        }

        /// <summary>The value a dual-mode row stores for a picked object.</summary>
        /// <param name="picked">The object picked, or null to clear the row.</param>
        /// <returns>Empty for null, the absolute path of a project asset, or a scene object's <see cref="GlobalObjectId"/> string.</returns>
        public static string EncodeDualValue(UnityEngine.Object picked)
        {
            if (picked == null) return string.Empty;
            if (EditorUtility.IsPersistent(picked))
            {
                string p = AssetDatabase.GetAssetPath(picked);
                return string.IsNullOrEmpty(p) ? string.Empty : Path.GetFullPath(p);
            }
            return GlobalObjectId.GetGlobalObjectIdSlow(picked).ToString();
        }




        private static bool TryProjectFolderAssetToAbsolute(UnityEngine.Object asset,
            out string absolutePath, out bool clear)
        {
            absolutePath = null;
            clear = asset == null;
            if (clear) return false;

            string p = AssetDatabase.GetAssetPath(asset);
            if (!string.IsNullOrEmpty(p) && AssetDatabase.IsValidFolder(p))
            {
                absolutePath = Path.GetFullPath(p);
                return true;
            }
            return false;
        }




        private static string AbsoluteToProjectRelative(string absolutePath)
        {
            string full = Path.GetFullPath(absolutePath);
            string root = Path.GetFullPath(Application.dataPath);
            if (full.Equals(root, StringComparison.OrdinalIgnoreCase))
                return "Assets";
            string prefix = root + Path.DirectorySeparatorChar;
            return full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                ? "Assets/" + full.Substring(prefix.Length).Replace('\\', '/')
                : null;
        }

        /// <summary>
        /// POCO sibling of <see cref="Field(Rect, SerializedProperty, string, string, Color, float, float, float, float, float, Color, int, Color, Color, Color, Color, Color, Color, float, float, Color, int, Color, Color, float, Color, Color, Color, Color, Color, Color, Color, float, float, float, float, int, float, float, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font)"/>.
        /// Strongly-typed value + setter for <see cref="EditorWindow"/> /
        /// other non-<see cref="SerializedObject"/> consumers. Supported T:
        /// <c>string</c>, <c>int</c>, <c>float</c>, <c>bool</c>, and any
        /// <see cref="UnityEngine.Object"/> subclass. For enums use
        /// <see cref="EnumDropdownField{TEnum}(Rect, string, string, IReadOnlyList{ValueTuple{int, string}}, Func{TEnum}, Action{TEnum}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>.
        /// </summary>
        public static float Field<T>(Rect position, string label,
            Func<T> getter, Action<T> setter,
            string tooltip, string selectionKey, string suffix,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            Color fieldBgColor, Color fieldBorderColor,
            Color fieldInsetShadowColor, float fieldInsetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,
            float checkboxSize, float checkboxRadius, float checkboxDotInset,
            Color checkboxOffBg, Color checkboxOffBorder, Color checkboxOffBorderHover,
            Color checkboxOnBg,  Color checkboxOnBorder,  Color checkboxOnBorderHover,
            Color checkboxDotColor,
            Color selectionBorder,
            Color objectFieldBgColor, Color objectFieldBorderColor,
            float objectFieldRadius, float objectFieldBorderThickness,
            bool objectFieldSuppressNativeChrome,
            Color suffixColor,
            Color disabledLabelColor, Color disabledOverlayColor,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color selectedLabelColor,
            Font labelFont = null, Font fieldFont = null,
            float checkboxBorderThickness = 1f,






            float? rangeMin = null, float? rangeMax = null,
            float sliderTrackHeight = 0f, float sliderHandleSize = 0f,
            float sliderValueWidth = 0f, float sliderValueGap = 0f,
            int sliderFloatDecimals = 2,
            Color sliderTrackColor = default, Color sliderFillColor = default,
            Color sliderInsetShadowColor = default,
            Color sliderHandleBorder = default, Color sliderHandleFill = default,
            float? labelWidthOverride = null)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled,
                labelWidthOverride);


            float suffixWidth = 0f;
            const float suffixGap = 4f;
            if (!string.IsNullOrEmpty(suffix))
            {
                var suffixStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, suffixColor,
                    alignment: TextAnchor.MiddleLeft, font: labelFont);
                suffixWidth = Mathf.Ceil(
                    suffixStyle.CalcSize(RowContent(suffix)).x) + suffixGap;
                fieldRect = new Rect(fieldRect.x, fieldRect.y,
                    fieldRect.width - suffixWidth, fieldRect.height);
            }



            if (selected)
            {
                fieldBorderColor       = selectionBorder;
                checkboxOffBorder      = selectionBorder;
                checkboxOffBorderHover = selectionBorder;
                checkboxOnBorder       = selectionBorder;
                checkboxOnBorderHover  = selectionBorder;
                objectFieldBorderColor = selectionBorder;
            }

            var t = typeof(T);
            if (t == typeof(string))
            {
                ThemedTextField(fieldRect, (string)(object)getter(),
                    v => setter((T)(object)v),
                    fieldBgColor, fieldBorderColor,
                    fieldInsetShadowColor, fieldInsetGradientLevel,
                    fieldRadius, fieldBorderThickness,
                    fieldTextColor, fieldFontSize, fieldFont);
            }
            else if (t == typeof(int))
            {
                if (rangeMin.HasValue && rangeMax.HasValue)
                {
                    ThemedIntSlider(fieldRect,
                        (int)(object)getter(),
                        v => setter((T)(object)v),
                        Mathf.RoundToInt(rangeMin.Value),
                        Mathf.RoundToInt(rangeMax.Value),
                        sliderTrackHeight, sliderHandleSize,
                        sliderValueWidth, sliderValueGap,
                        sliderTrackColor, sliderFillColor, sliderInsetShadowColor,
                        sliderHandleBorder, sliderHandleFill,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize, fieldFont);
                }
                else
                {
                    ThemedIntField(fieldRect, (int)(object)getter(),
                        v => setter((T)(object)v),
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize, fieldFont);
                }
            }
            else if (t == typeof(float))
            {
                if (rangeMin.HasValue && rangeMax.HasValue)
                {
                    ThemedFloatSlider(fieldRect,
                        (float)(object)getter(),
                        v => setter((T)(object)v),
                        rangeMin.Value, rangeMax.Value,
                        sliderTrackHeight, sliderHandleSize,
                        sliderValueWidth, sliderValueGap, sliderFloatDecimals,
                        sliderTrackColor, sliderFillColor, sliderInsetShadowColor,
                        sliderHandleBorder, sliderHandleFill,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize, fieldFont);
                }
                else
                {
                    ThemedFloatField(fieldRect, (float)(object)getter(),
                        v => setter((T)(object)v),
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize, fieldFont);
                }
            }
            else if (t == typeof(bool))
            {
                ThemedToggle(fieldRect, (bool)(object)getter(),
                    v => setter((T)(object)v),
                    checkboxSize, checkboxDotInset, checkboxRadius,
                    checkboxOffBg, checkboxOffBorder, checkboxOffBorderHover,
                    checkboxOnBg,  checkboxOnBorder,  checkboxOnBorderHover,
                    checkboxDotColor,
                    checkboxBorderThickness);
            }
            else if (typeof(UnityEngine.Object).IsAssignableFrom(t))
            {
                ThemedObjectFieldRaw(fieldRect, t,
                    (UnityEngine.Object)(object)getter(),
                    o => setter((T)(object)o),
                    objectFieldBgColor, objectFieldBorderColor,
                    fieldInsetShadowColor, fieldInsetGradientLevel,
                    objectFieldRadius, objectFieldBorderThickness,
                    objectFieldSuppressNativeChrome,
                    allowSceneObjects: true);
            }
            else
            {
                throw new ArgumentException(
                    $"Field<T>: unsupported T={t}. Use string, int, float, bool, " +
                    "or a UnityEngine.Object subclass. For enums use EnumDropdownField<TEnum>.");
            }

            if (!string.IsNullOrEmpty(suffix)
                && Event.current.type == EventType.Repaint)
            {
                var suffixStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, suffixColor,
                    alignment: TextAnchor.MiddleLeft, font: labelFont);
                var suffixRect = new Rect(
                    fieldRect.xMax + suffixGap,
                    fieldRect.y,
                    suffixWidth - suffixGap,
                    fieldRect.height);
                GUI.Label(suffixRect, suffix, suffixStyle);
            }

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }

        /// <summary>
        /// POCO sibling of <see cref="DropdownField(Rect, SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>.
        /// String-valued: backing state is the option string itself (matches
        /// SP DropdownField). Use when the option set is closed and you want
        /// human-readable storage.
        /// </summary>
        public static float DropdownField(Rect position,
            string label, IReadOnlyList<string> options,
            Func<string> getter, Action<string> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled);

            string current = getter() ?? string.Empty;
            int currentIdx = 0;
            for (int i = 0; i < options.Count; i++)
            {
                if (options[i] == current) { currentIdx = i; break; }
            }

            PaintIndexedDropdownBody(fieldRect, options, currentIdx,
                selected ? selectionBorder : popupBorder,
                popupBg, popupRadius, popupBorderThickness,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                popupFont, arrowFont,
                pickedIdx =>
                {
                    if (pickedIdx < 0 || pickedIdx >= options.Count) return;
                    setter?.Invoke(options[pickedIdx]);
                });

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }

        /// <summary>
        /// POCO sibling of <see cref="IndexDropdownField(Rect, SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>.
        /// Index-valued dropdown: state is the picked option's zero-based
        /// index. Use when the option set is runtime-computed (not closed)
        /// and you want lightweight integer storage.
        /// </summary>
        public static float IndexDropdownField(Rect position,
            string label, IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f,
            float fieldHeightPad = 0f)
        {
            int count = options?.Count ?? 0;









            float fieldHeight = (count == 1)
                ? EditorGUIUtility.singleLineHeight
                : EditorGUIUtility.singleLineHeight + fieldHeightPad;
            if (count == 1 && getter != null && setter != null && getter() != 0)
                setter(0);
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled);

            int currentIdx = count > 0 ? Mathf.Clamp(getter(), 0, count - 1) : 0;

            PaintIndexedDropdownBody(fieldRect, options, currentIdx,
                selected ? selectionBorder : popupBorder,
                popupBg, popupRadius, popupBorderThickness,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                popupFont, arrowFont,
                pickedIdx =>
                {
                    if (pickedIdx < 0 || pickedIdx >= count) return;
                    setter?.Invoke(pickedIdx);
                });

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }

        /// <summary>
        /// Value-valued int dropdown. State is one of the values from
        /// <paramref name="values"/>. <paramref name="labels"/> is what the
        /// popup displays for each value. Use when an int field has a
        /// constrained but non-contiguous value set (e.g. supported sample
        /// rates {16000, 22050, 44100, 48000}).
        /// </summary>
        public static float IntDropdownField(Rect position,
            string label,
            IReadOnlyList<int> values, IReadOnlyList<string> labels,
            Func<int> getter, Action<int> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            int valueCount = values?.Count ?? 0;







            if (valueCount == 1 && getter != null && setter != null
                && getter() != values[0])
            {
                setter(values[0]);
            }

            float fieldHeight = EditorGUIUtility.singleLineHeight;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled);

            int count = values?.Count ?? 0;
            int currentValue = getter();
            int currentIdx = 0;
            for (int i = 0; i < count; i++)
            {
                if (values[i] == currentValue) { currentIdx = i; break; }
            }

            PaintIndexedDropdownBody(fieldRect, labels, currentIdx,
                selected ? selectionBorder : popupBorder,
                popupBg, popupRadius, popupBorderThickness,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                popupFont, arrowFont,
                pickedIdx =>
                {
                    if (pickedIdx < 0 || pickedIdx >= count) return;
                    setter?.Invoke(values[pickedIdx]);
                });

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }

        /// <summary>
        /// A regular themed dropdown field whose click opens a CALLER-supplied
        /// popup (e.g. a searchable picker window) rather than a built-in list.
        /// Same chrome as <see cref="IntDropdownField(Rect, string, IReadOnlyList{int}, IReadOnlyList{string}, Func{int}, Action{int}, string, string, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>:
        /// label + tier bar + popup box + value + arrow. The displayed value is
        /// <paramref name="valueText"/>. Clicking invokes <paramref name="onOpen"/>.
        /// </summary>
        public static float DropdownButtonField(Rect position,
            string label, string valueText, Action onOpen,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct, float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color selectionBorder,
            float prefabOverrideStripeWidth, float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled);

            PaintDropdownButtonBody(fieldRect, valueText, onOpen,
                selected ? selectionBorder : popupBorder,
                popupBg, popupRadius, popupBorderThickness,
                popupLabelColor, arrowColor, arrowFontSize,
                popupFont, arrowFont);

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }

        /// <summary>
        /// POCO sibling of <see cref="EnumDropdownField(Rect, SerializedProperty, string, IReadOnlyList{ValueTuple{int, string}}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>.
        /// Strongly-typed enum value + setter. <paramref name="segments"/>
        /// is optional. When null, all enum values render in declaration
        /// order with their <see cref="System.Enum.GetNames(Type)"/> labels.
        /// </summary>
        public static float EnumDropdownField<TEnum>(Rect position,
            string label,
            IReadOnlyList<(int ordinal, string label)> segments,
            Func<TEnum> getter, Action<TEnum> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
            where TEnum : struct, Enum
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled);




            string[] names;
            int[] ordinals;
            if (segments != null && segments.Count > 0)
            {
                int n = segments.Count;
                names = new string[n];
                ordinals = new int[n];
                for (int i = 0; i < n; i++)
                {
                    names[i] = segments[i].label;
                    ordinals[i] = segments[i].ordinal;
                }
            }
            else
            {
                names = Enum.GetNames(typeof(TEnum));
                ordinals = new int[names.Length];
                for (int i = 0; i < names.Length; i++) ordinals[i] = i;
            }


            var allValues = (TEnum[])Enum.GetValues(typeof(TEnum));
            int currentDeclIdx = 0;
            var currentVal = getter();
            for (int i = 0; i < allValues.Length; i++)
            {
                if (EqualityComparer<TEnum>.Default.Equals(allValues[i], currentVal))
                {
                    currentDeclIdx = i; break;
                }
            }

            int displayIdx = 0;
            for (int i = 0; i < ordinals.Length; i++)
            {
                if (ordinals[i] == currentDeclIdx) { displayIdx = i; break; }
            }

            PaintIndexedDropdownBody(fieldRect, names, displayIdx,
                selected ? selectionBorder : popupBorder,
                popupBg, popupRadius, popupBorderThickness,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                popupFont, arrowFont,
                pickedIdx =>
                {
                    if (pickedIdx < 0 || pickedIdx >= ordinals.Length) return;
                    int declIdx = ordinals[pickedIdx];
                    if (declIdx < 0 || declIdx >= allValues.Length) return;
                    setter?.Invoke(allValues[declIdx]);
                });

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }

        /// <summary>
        /// Runtime-typed POCO sibling of <see cref="EnumDropdownField{TEnum}(Rect, string, IReadOnlyList{ValueTuple{int, string}}, Func{TEnum}, Action{TEnum}, string, string, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>.
        /// Use when the concrete enum type is only known at runtime (e.g. via
        /// a descriptor table or reflection). Same dispatch shape as the
        /// generic variant. <paramref name="enumType"/> must be a non-null
        /// <see cref="System.Enum"/>-derived <see cref="Type"/>.
        /// </summary>
        public static float EnumDropdownField(Rect position,
            string label, Type enumType,
            IReadOnlyList<(int ordinal, string label)> segments,
            Func<Enum> getter, Action<Enum> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            if (enumType == null || !enumType.IsEnum)
                throw new ArgumentException(
                    $"EnumDropdownField: enumType must be a non-null Enum type. Got {enumType?.FullName ?? "null"}.",
                    nameof(enumType));

            float fieldHeight = EditorGUIUtility.singleLineHeight;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled);

            string[] names;
            int[] ordinals;
            if (segments != null && segments.Count > 0)
            {
                int n = segments.Count;
                names = new string[n];
                ordinals = new int[n];
                for (int i = 0; i < n; i++)
                {
                    names[i] = segments[i].label;
                    ordinals[i] = segments[i].ordinal;
                }
            }
            else
            {
                names = Enum.GetNames(enumType);
                ordinals = new int[names.Length];
                for (int i = 0; i < names.Length; i++) ordinals[i] = i;
            }


            var allValues = Enum.GetValues(enumType);
            int currentDeclIdx = 0;
            var currentVal = getter?.Invoke();
            if (currentVal != null)
            {
                for (int i = 0; i < allValues.Length; i++)
                {
                    if (Equals(allValues.GetValue(i), currentVal))
                    {
                        currentDeclIdx = i; break;
                    }
                }
            }

            int displayIdx = 0;
            for (int i = 0; i < ordinals.Length; i++)
            {
                if (ordinals[i] == currentDeclIdx) { displayIdx = i; break; }
            }

            PaintIndexedDropdownBody(fieldRect, names, displayIdx,
                selected ? selectionBorder : popupBorder,
                popupBg, popupRadius, popupBorderThickness,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                popupFont, arrowFont,
                pickedIdx =>
                {
                    if (pickedIdx < 0 || pickedIdx >= ordinals.Length) return;
                    int declIdx = ordinals[pickedIdx];
                    if (declIdx < 0 || declIdx >= allValues.Length) return;
                    setter?.Invoke((Enum)allValues.GetValue(declIdx));
                });

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }

        /// <summary>
        /// POCO sibling of <see cref="SegmentedRowField(Rect, SerializedProperty, string, Color, float, float, float, float, float, Color, int, int, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Color, Color, int, Font, Font, IReadOnlyList{ValueTuple{int, string}})"/>.
        /// Strongly-typed enum value + setter rendered as a segmented toggle.
        /// </summary>
        public static float SegmentedRowField<TEnum>(Rect position,
            string label,
            Func<TEnum> getter, Action<TEnum> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentLabelFont = null,
            IReadOnlyList<(int ordinal, string label)> segments = null)
            where TEnum : struct, Enum
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled);


            string[] names;
            int[] ordinals;
            if (segments != null && segments.Count > 0)
            {
                int n = segments.Count;
                names = new string[n];
                ordinals = new int[n];
                for (int i = 0; i < n; i++)
                {
                    names[i] = segments[i].label;
                    ordinals[i] = segments[i].ordinal;
                }
            }
            else
            {
                names = Enum.GetNames(typeof(TEnum));
                ordinals = new int[names.Length];
                for (int i = 0; i < names.Length; i++) ordinals[i] = i;
            }

            var allValues = (TEnum[])Enum.GetValues(typeof(TEnum));
            int selectedOrdinal = 0;
            var currentVal = getter();
            for (int i = 0; i < allValues.Length; i++)
            {
                if (EqualityComparer<TEnum>.Default.Equals(allValues[i], currentVal))
                {
                    selectedOrdinal = i; break;
                }
            }
            int count = names.Length;
            if (count <= 0) { PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor); return rowRect.height; }

            float segW = fieldRect.width / count;
            var onStyle = GetOrBuildStyle(StyleBase.Label,
                segmentLabelFontSize, onLabelColor,
                alignment: TextAnchor.MiddleCenter, font: segmentLabelFont);
            var offStyle = GetOrBuildStyle(StyleBase.Label,
                segmentLabelFontSize, offLabelColor,
                alignment: TextAnchor.MiddleCenter, font: segmentLabelFont);

            for (int i = 0; i < count; i++)
            {
                var segRect = PixelAlignRect(new Rect(
                    fieldRect.x + segW * i, fieldRect.y, segW, fieldRect.height));

                bool isOn = ordinals[i] == selectedOrdinal;
                bool first = i == 0;
                bool last  = i == count - 1;

                var bg     = isOn ? onBg       : offBg;
                var bgHov  = isOn ? onBgHover  : offBgHover;
                var bgDown = isOn ? onBgDown   : offBgDown;
                var border = isOn ? onBorder   : offBorder;
                var style  = isOn ? onStyle    : offStyle;

                if (selected) border = selectionBorder;

                float tl = first ? segmentRadius : 0f;
                float bl = first ? segmentRadius : 0f;
                float tr = last  ? segmentRadius : 0f;
                float br = last  ? segmentRadius : 0f;

                PaintSegmentChrome(segRect, bg, bgHov, bgDown, border,
                    names[i], style, tl, tr, br, bl, segmentBorderThickness,
                    disabledBorder: disabledBorderColor);

                if (GUI.Button(segRect, GUIContent.none, GUIStyle.none))
                {
                    int declIdx = ordinals[i];
                    if (declIdx >= 0 && declIdx < allValues.Length)
                        setter?.Invoke(allValues[declIdx]);
                }
            }

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }






        /// <summary>
        /// Tooltip-bearing variant of <see cref="Button(Rect, string, Action, float, int, float, Color, Color, Color, Color, Color, Color, Color, float, float, int, Font)"/>.
        /// Pass a <see cref="GUIContent"/> with both <c>text</c> and
        /// <c>tooltip</c> for buttons that need hover help (pipeline
        /// action buttons, Refresh / Re-verify, etc.).
        /// </summary>
        public static float Button(Rect position, GUIContent content, Action onClick,
            float height, int radius, float borderThickness,
            Color bgColor, Color bgHoverColor, Color bgDownColor, Color borderColor,
            Color labelColor, Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0, Font labelFont = null)
        {




            float totalHeight = height + verticalGutter * 2f;
            var rect = new Rect(position.x, position.y, position.width, totalHeight);
            ButtonAtWithContent(rect, content, onClick,
                radius, borderThickness,
                bgColor, bgHoverColor, bgDownColor, borderColor,
                labelColor, disabledOverlayColor, disabledBorderColor,
                verticalGutter, horizontalIndent,
                labelFontSize, labelFont);
            return totalHeight;
        }


        internal static void ButtonAtWithContent(Rect rect, GUIContent content, Action onClick,
            int radius, float borderThickness,
            Color bgColor, Color bgHoverColor, Color bgDownColor, Color borderColor,
            Color labelColor, Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter, float horizontalIndent,
            int labelFontSize, Font labelFont)
        {
            var chromeRect = new Rect(
                rect.x + horizontalIndent,
                rect.y + verticalGutter,
                rect.width - horizontalIndent * 2f,
                rect.height - verticalGutter * 2f);

            var style = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, labelColor,
                alignment: TextAnchor.MiddleCenter,
                font: labelFont);

            PaintButtonChrome(chromeRect, bgColor, bgHoverColor, bgDownColor, borderColor,
                content?.text ?? string.Empty, style, radius, borderThickness,
                disabledBorder: disabledBorderColor);




            if (Event.current.type == EventType.Repaint
                && content != null && !string.IsNullOrEmpty(content.tooltip))
            {
                var tooltipContent = new GUIContent(string.Empty, content.tooltip);
                GUI.Label(chromeRect, tooltipContent);
            }

            if (GUI.Button(chromeRect, GUIContent.none, GUIStyle.none))
                onClick?.Invoke();

            if (!GUI.enabled && Event.current.type == EventType.Repaint)
                EditorGUI.DrawRect(chromeRect, disabledOverlayColor);
        }







        /// <summary>
        /// Height the rect-based <see cref="TextAreaField(Rect, string, Action{string}, int, int, Color, float, float, float, float, Color, Color, Color, float, float, float, Color, int, Color, Color, Font, Font)"/>
        /// row would consume given the current text content. Lets callers
        /// pre-allocate row space (e.g. inside a Section).
        /// </summary>
        public static float TextAreaFieldHeight(string text, float availableWidth,
            int minRows, int maxRows,
            float rowVerticalPadding, int fieldFontSize, Font fieldFont)
        {




            var style = GetOrBuildStyle(StyleBase.Empty,
                fieldFontSize, Color.white,
                alignment: TextAnchor.UpperLeft, wordWrap: true,
                font: fieldFont, padL: 4, padR: 4, padT: 2, padB: 2);
            float bodyH = TextAreaContentHeight(text, availableWidth,
                minRows, maxRows, style);
            return bodyH + rowVerticalPadding * 2f;
        }

        /// <summary>Returns the body height (text area only, no row padding) of a fixed-rows TextAreaField.</summary>
        public static float TextAreaFieldBodyHeight(int rows,
            int fieldFontSize, Font fieldFont)
        {
            var style = GetOrBuildStyle(StyleBase.Empty,
                fieldFontSize, Color.white,
                alignment: TextAnchor.UpperLeft, wordWrap: true,
                font: fieldFont, padL: 4, padR: 4, padT: 2, padB: 2);
            float lineHeight = style.lineHeight > 0f
                ? style.lineHeight
                : EditorGUIUtility.singleLineHeight;
            float padV = style.padding.vertical;
            return lineHeight * Mathf.Max(1, rows) + padV;
        }

        /// <summary>Returns the full row height (body + row padding) of a fixed-rows TextAreaField.</summary>
        public static float TextAreaFieldHeight(int rows,
            float rowVerticalPadding, int fieldFontSize, Font fieldFont)
        {
            return TextAreaFieldBodyHeight(rows, fieldFontSize, fieldFont)
                + rowVerticalPadding * 2f;
        }

        /// <summary>
        /// Multi-line text input row. Renders a tier bar + themed text
        /// area at a fixed <paramref name="rows"/>-line height. No inline
        /// label, pair with a <see cref="ThemedDrawers.Title(string, string, bool, bool)"/>
        /// above for the section heading. Disabled state via
        /// <see cref="EditorGUI.DisabledScope"/> at the call site.
        /// </summary>
        /// <remarks>
        /// The row height is fixed rather than auto-grown to a maxRows
        /// clamp. Content-height measurement is fragile under GUILayout
        /// because the actual rect width isn't knowable at GetRect time
        /// (the layout slot may be inside a scrollview, a pane splitter,
        /// etc.), and an estimated width drives wrong reservations, which
        /// clips or overflows the field depending on the discrepancy.
        /// Fixed-row mode is stable and predictable, so pick a row count
        /// that fits the typical content.
        /// </remarks>
        public static float TextAreaField(Rect position,
            string current, Action<string> setter,
            int rows,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color fieldBgColor, Color fieldBorderColor,
            Color fieldInsetShadowColor, float fieldInsetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,
            Color selectionBorder,
            Color disabledOverlayColor,
            Font fieldFont = null)
        {
            bool disabled = !GUI.enabled;
            var effectiveTierColor = disabled
                ? Color.Lerp(tierBarColor, new Color(0.5f, 0.5f, 0.5f, tierBarColor.a), 0.6f)
                : tierBarColor;

            var areaStyle = GetOrBuildStyle(StyleBase.Empty,
                fieldFontSize, fieldTextColor,
                alignment: TextAnchor.UpperLeft, wordWrap: true,
                font: fieldFont, padL: 4, padR: 4, padT: 2, padB: 2);
            float lineHeight = areaStyle.lineHeight > 0f
                ? areaStyle.lineHeight
                : EditorGUIUtility.singleLineHeight;
            float padV = areaStyle.padding.vertical;
            float bodyHeight = lineHeight * Mathf.Max(1, rows) + padV;
            float rowHeight = bodyHeight + rowVerticalPadding * 2f;

            var rowRect = new Rect(position.x, position.y, position.width, rowHeight);

            DrawTierBar(rowRect, effectiveTierColor, tierBarWidth,
                heightPct: tierBarHeightPct);

            float leftReserve = tierBarWidth + tierBarGap;
            var bodyRect = new Rect(
                rowRect.x + leftReserve,
                rowRect.y + rowVerticalPadding,
                rowRect.width - leftReserve,
                bodyHeight);

            ThemedTextArea(bodyRect, current, setter,
                fieldBgColor, fieldBorderColor,
                fieldInsetShadowColor, fieldInsetGradientLevel,
                fieldRadius, fieldBorderThickness,
                fieldTextColor, fieldFontSize, fieldFont);

            if (disabled && Event.current.type == EventType.Repaint)
                EditorGUI.DrawRect(rowRect, disabledOverlayColor);

            return rowHeight;
        }

        /// <summary>GUILayout flow of <see cref="TextAreaField(Rect, string, Action{string}, int, Color, float, float, float, float, Color, Color, Color, float, float, float, Color, int, Color, Color, Font)"/>. Reserves a fixed <paramref name="rows"/>-line rect.</summary>
        public static float TextAreaField(string current, Action<string> setter,
            int rows,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color fieldBgColor, Color fieldBorderColor,
            Color fieldInsetShadowColor, float fieldInsetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,
            Color selectionBorder,
            Color disabledOverlayColor,
            Font fieldFont = null)
        {
            var areaStyle = GetOrBuildStyle(StyleBase.Empty,
                fieldFontSize, fieldTextColor,
                alignment: TextAnchor.UpperLeft, wordWrap: true,
                font: fieldFont, padL: 4, padR: 4, padT: 2, padB: 2);
            float lineHeight = areaStyle.lineHeight > 0f
                ? areaStyle.lineHeight
                : EditorGUIUtility.singleLineHeight;
            float padV = areaStyle.padding.vertical;
            float bodyHeight = lineHeight * Mathf.Max(1, rows) + padV;
            float rowHeight = bodyHeight + rowVerticalPadding * 2f;

            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(rowHeight), GUILayout.ExpandWidth(true));
            return TextAreaField(rowRect, current, setter, rows,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                fieldBgColor, fieldBorderColor,
                fieldInsetShadowColor, fieldInsetGradientLevel,
                fieldRadius, fieldBorderThickness,
                fieldTextColor, fieldFontSize,
                selectionBorder,
                disabledOverlayColor,
                fieldFont);
        }







        /// <summary>
        /// POCO field row with an inline trailing button at the right
        /// edge. Same chrome as <see cref="Field{T}(Rect, string, Func{T}, Action{T}, string, string, string, Color, float, float, float, float, float, Color, int, Color, Color, Color, float, float, float, Color, int, float, float, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, float, float, bool, Color, Color, Color, float, float, float, Color, Font, Font, float)"/>
        /// + a small inline button. Use for path+browse pairs and
        /// similar value-with-action patterns.
        /// </summary>
        /// <param name="invalidBorder">
        /// Rim color for a value the caller has judged unusable, or null when the value is fine.
        /// A drag hovering the row still takes precedence, since the drop is about to replace it.
        /// </param>
        public static float FieldWithButton<T>(Rect position, string label,
            Func<T> getter, Action<T> setter,
            GUIContent buttonContent, Action buttonAction,
            string tooltip, string selectionKey, string suffix,
            float buttonWidth, float buttonGap,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            Color fieldBgColor, Color fieldBorderColor,
            Color fieldInsetShadowColor, float fieldInsetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,
            float checkboxSize, float checkboxRadius, float checkboxDotInset,
            Color checkboxOffBg, Color checkboxOffBorder, Color checkboxOffBorderHover,
            Color checkboxOnBg,  Color checkboxOnBorder,  Color checkboxOnBorderHover,
            Color checkboxDotColor,
            Color selectionBorder,
            Color objectFieldBgColor, Color objectFieldBorderColor,
            float objectFieldRadius, float objectFieldBorderThickness,
            bool objectFieldSuppressNativeChrome,
            Color suffixColor,
            Color disabledLabelColor, Color disabledOverlayColor,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color selectedLabelColor,
            int buttonRadius, float buttonBorderThickness,
            Color buttonBg, Color buttonBgHover, Color buttonBgDown, Color buttonBorder,
            Color buttonLabelColor, Color buttonDisabledBorder,
            Font labelFont = null, Font fieldFont = null, Font buttonFont = null,
            float checkboxBorderThickness = 1f,
            Func<bool> trailingButtonEnabled = null,
            bool squareTrailing = false,
            bool folderDropEnabled = false,
            System.Type dualAssetType = null,
            Color? invalidBorder = null,
            ThemedDualModes dualModes = null)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            var fieldRect = LayoutThemedRowChromePoco(
                position, label, tooltip, selectionKey, fieldHeight,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont,
                out var rowRect, out bool selected, out bool disabled);

            var t = typeof(T);




            bool folderDrop = (folderDropEnabled || dualModes != null) && t == typeof(string);
            string dropKey = DualModeKey(selectionKey, label);
            bool dropMode = folderDrop && EditorPrefs.GetBool(dropKey, false);

            System.Type firstType = dualModes?.FirstType;
            bool objectMode = folderDrop && (dropMode || firstType != null);




            float trailingReserve = objectMode ? 0f : buttonWidth + buttonGap;
            fieldRect = new Rect(fieldRect.x, fieldRect.y,
                Mathf.Max(0f, fieldRect.width - trailingReserve), fieldRect.height);

            float suffixWidth = 0f;
            const float suffixGap = 4f;
            if (!string.IsNullOrEmpty(suffix))
            {
                var suffixStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, suffixColor,
                    alignment: TextAnchor.MiddleLeft, font: labelFont);
                suffixWidth = Mathf.Ceil(
                    suffixStyle.CalcSize(RowContent(suffix)).x) + suffixGap;
                fieldRect = new Rect(fieldRect.x, fieldRect.y,
                    fieldRect.width - suffixWidth, fieldRect.height);
            }

            Rect toggleRect = default;
            if (folderDrop)
            {
                float toggleH = squareTrailing ? buttonWidth : fieldRect.height;
                float toggleY = squareTrailing
                    ? fieldRect.y + (fieldRect.height - toggleH) * 0.5f
                    : fieldRect.y;
                toggleRect = new Rect(fieldRect.x, toggleY, buttonWidth, toggleH);
                float toggleReserve = buttonWidth + buttonGap;
                fieldRect = new Rect(fieldRect.x + toggleReserve, fieldRect.y,
                    Mathf.Max(0f, fieldRect.width - toggleReserve), fieldRect.height);
            }

            if (selected)
            {
                fieldBorderColor       = selectionBorder;
                checkboxOffBorder      = selectionBorder;
                checkboxOffBorderHover = selectionBorder;
                checkboxOnBorder       = selectionBorder;
                checkboxOnBorderHover  = selectionBorder;
                objectFieldBorderColor = selectionBorder;
            }



            if (invalidBorder.HasValue) fieldBorderColor = invalidBorder.Value;




            if (folderDrop && !objectMode && _folderDropHoverKey == dropKey)
                fieldBorderColor = selectionBorder;

            if (objectMode && dualModes != null)
            {
                System.Type modeType = (dropMode ? dualModes.SecondType : firstType) ?? typeof(DefaultAsset);
                ThemedObjectFieldRaw(fieldRect, modeType, ResolveDualValue((string)(object)getter(), modeType),
                    o => setter((T)(object)EncodeDualValue(o)),
                    objectFieldBgColor, objectFieldBorderColor,
                    fieldInsetShadowColor, fieldInsetGradientLevel,
                    objectFieldRadius, objectFieldBorderThickness,
                    objectFieldSuppressNativeChrome,
                    allowSceneObjects: dualModes.AllowSceneObjects);
            }
            else if (folderDrop && dropMode)
            {



                System.Type assetType = dualAssetType ?? typeof(DefaultAsset);
                bool folderKind = assetType == typeof(DefaultAsset);
                UnityEngine.Object curAsset = folderKind
                    ? ResolveProjectFolderAsset((string)(object)getter())
                    : ResolveProjectAsset((string)(object)getter(), assetType);
                ThemedObjectFieldRaw(fieldRect, assetType, curAsset,
                    o =>
                    {
                        if (folderKind)
                        {
                            if (TryProjectFolderAssetToAbsolute(o, out string picked, out bool clear))
                                setter((T)(object)picked);
                            else if (clear)
                                setter((T)(object)string.Empty);
                        }
                        else if (o == null)
                        {
                            setter((T)(object)string.Empty);
                        }
                        else
                        {
                            string p = AssetDatabase.GetAssetPath(o);
                            if (!string.IsNullOrEmpty(p)) setter((T)(object)Path.GetFullPath(p));
                        }
                    },
                    objectFieldBgColor, objectFieldBorderColor,
                    fieldInsetShadowColor, fieldInsetGradientLevel,
                    objectFieldRadius, objectFieldBorderThickness,
                    objectFieldSuppressNativeChrome,
                    allowSceneObjects: false);
            }
            else if (t == typeof(string))
            {
                ThemedTextField(fieldRect, (string)(object)getter(),
                    v => setter((T)(object)v),
                    fieldBgColor, fieldBorderColor,
                    fieldInsetShadowColor, fieldInsetGradientLevel,
                    fieldRadius, fieldBorderThickness,
                    fieldTextColor, fieldFontSize, fieldFont);
            }
            else if (t == typeof(int))
            {
                ThemedIntField(fieldRect, (int)(object)getter(),
                    v => setter((T)(object)v),
                    fieldBgColor, fieldBorderColor,
                    fieldInsetShadowColor, fieldInsetGradientLevel,
                    fieldRadius, fieldBorderThickness,
                    fieldTextColor, fieldFontSize, fieldFont);
            }
            else if (t == typeof(float))
            {
                ThemedFloatField(fieldRect, (float)(object)getter(),
                    v => setter((T)(object)v),
                    fieldBgColor, fieldBorderColor,
                    fieldInsetShadowColor, fieldInsetGradientLevel,
                    fieldRadius, fieldBorderThickness,
                    fieldTextColor, fieldFontSize, fieldFont);
            }
            else if (t == typeof(bool))
            {
                ThemedToggle(fieldRect, (bool)(object)getter(),
                    v => setter((T)(object)v),
                    checkboxSize, checkboxDotInset, checkboxRadius,
                    checkboxOffBg, checkboxOffBorder, checkboxOffBorderHover,
                    checkboxOnBg,  checkboxOnBorder,  checkboxOnBorderHover,
                    checkboxDotColor,
                    checkboxBorderThickness);
            }
            else if (typeof(UnityEngine.Object).IsAssignableFrom(t))
            {
                ThemedObjectFieldRaw(fieldRect, t,
                    (UnityEngine.Object)(object)getter(),
                    o => setter((T)(object)o),
                    objectFieldBgColor, objectFieldBorderColor,
                    fieldInsetShadowColor, fieldInsetGradientLevel,
                    objectFieldRadius, objectFieldBorderThickness,
                    objectFieldSuppressNativeChrome,
                    allowSceneObjects: true);
            }
            else
            {
                throw new ArgumentException(
                    $"FieldWithButton<T>: unsupported T={t}. Use string, int, float, bool, " +
                    "or a UnityEngine.Object subclass.");
            }

            if (suffixWidth > 0f && Event.current.type == EventType.Repaint)
            {
                var suffixStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, suffixColor,
                    alignment: TextAnchor.MiddleLeft, font: labelFont);
                var suffixRect = new Rect(
                    fieldRect.xMax + suffixGap,
                    fieldRect.y,
                    suffixWidth - suffixGap,
                    fieldRect.height);
                GUI.Label(suffixRect, suffix, suffixStyle);
            }


            if (folderDrop && !objectMode)
                ProcessFolderDropTarget(fieldRect, dropKey, s => setter((T)(object)s));










            if (!objectMode)
            {
                bool buttonEnabled = trailingButtonEnabled == null || trailingButtonEnabled();



                float trailingBtnH = squareTrailing ? buttonWidth : fieldRect.height;
                float trailingBtnY = squareTrailing
                    ? fieldRect.y + (fieldRect.height - trailingBtnH) * 0.5f
                    : fieldRect.y;
                var buttonRect = new Rect(
                    rowRect.xMax - buttonWidth,
                    trailingBtnY,
                    buttonWidth, trailingBtnH);
                var buttonStyle = GetOrBuildStyle(StyleBase.Label,
                    0, buttonEnabled ? buttonLabelColor : disabledLabelColor,
                    alignment: TextAnchor.MiddleCenter, font: buttonFont);
                using (new EditorGUI.DisabledScope(!buttonEnabled))
                {
                    PaintButtonChrome(buttonRect, buttonBg, buttonBgHover, buttonBgDown,
                        buttonEnabled ? buttonBorder : buttonDisabledBorder,
                        buttonContent?.text ?? string.Empty, buttonStyle,
                        buttonRadius, buttonBorderThickness,
                        disabledBorder: buttonDisabledBorder);
                    if (Event.current.type == EventType.Repaint
                        && buttonContent != null && !string.IsNullOrEmpty(buttonContent.tooltip))
                    {
                        var tooltipContent = new GUIContent(string.Empty, buttonContent.tooltip);
                        GUI.Label(buttonRect, tooltipContent);
                    }
                    if (buttonEnabled
                        && GUI.Button(buttonRect, GUIContent.none, GUIStyle.none))
                    {
                        buttonAction?.Invoke();
                    }
                }
            }


            if (folderDrop)
            {
                bool folderKindToggle = (dualModes != null ? dualModes.SecondType : dualAssetType ?? typeof(DefaultAsset))
                    == typeof(DefaultAsset);
                string toggleGlyph = dropMode
                    ? dualModes?.FirstGlyph ?? "✎"
                    : dualModes?.SecondGlyph ?? "●";
                string toggleTip = dropMode
                    ? dualModes?.ToFirstTooltip ?? "Switch to text entry"
                    : dualModes?.ToSecondTooltip
                      ?? (folderKindToggle ? "Switch to a folder reference field"
                                           : "Switch to an asset reference field");
                var toggleStyle = GetOrBuildStyle(StyleBase.Label,
                    0, buttonLabelColor,
                    alignment: TextAnchor.MiddleCenter, font: buttonFont);
                PaintButtonChrome(toggleRect, buttonBg, buttonBgHover, buttonBgDown,
                    buttonBorder, toggleGlyph, toggleStyle,
                    buttonRadius, buttonBorderThickness,
                    disabledBorder: buttonDisabledBorder);
                if (Event.current.type == EventType.Repaint)
                    GUI.Label(toggleRect, new GUIContent(string.Empty, toggleTip));
                if (GUI.Button(toggleRect, GUIContent.none, GUIStyle.none))
                {
                    bool toDropMode = !dropMode;



                    string leaveKey = dropKey + (dropMode ? ":asset" : ":text");
                    string enterKey = dropKey + (toDropMode ? ":asset" : ":text");
                    EditorPrefs.SetString(leaveKey, (string)(object)getter() ?? string.Empty);
                    setter((T)(object)EditorPrefs.GetString(enterKey, string.Empty));
                    EditorPrefs.SetBool(dropKey, toDropMode);
                }
            }

            PaintDisabledOverlay(rowRect, disabled, disabledOverlayColor);
            return rowRect.height;
        }

        /// <summary>GUILayout flow of <see cref="FieldWithButton{T}(Rect, string, Func{T}, Action{T}, GUIContent, Action, string, string, string, float, float, Color, float, float, float, float, float, Color, int, Color, Color, Color, float, float, float, Color, int, float, float, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, float, float, bool, Color, Color, Color, float, float, float, Color, int, float, Color, Color, Color, Color, Color, Color, Font, Font, Font, float)"/>.</summary>
        public static float FieldWithButton<T>(string label,
            Func<T> getter, Action<T> setter,
            GUIContent buttonContent, Action buttonAction,
            string tooltip, string selectionKey, string suffix,
            float buttonWidth, float buttonGap,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            Color fieldBgColor, Color fieldBorderColor,
            Color fieldInsetShadowColor, float fieldInsetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,
            float checkboxSize, float checkboxRadius, float checkboxDotInset,
            Color checkboxOffBg, Color checkboxOffBorder, Color checkboxOffBorderHover,
            Color checkboxOnBg,  Color checkboxOnBorder,  Color checkboxOnBorderHover,
            Color checkboxDotColor,
            Color selectionBorder,
            Color objectFieldBgColor, Color objectFieldBorderColor,
            float objectFieldRadius, float objectFieldBorderThickness,
            bool objectFieldSuppressNativeChrome,
            Color suffixColor,
            Color disabledLabelColor, Color disabledOverlayColor,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color selectedLabelColor,
            int buttonRadius, float buttonBorderThickness,
            Color buttonBg, Color buttonBgHover, Color buttonBgDown, Color buttonBorder,
            Color buttonLabelColor, Color buttonDisabledBorder,
            Font labelFont = null, Font fieldFont = null, Font buttonFont = null,
            float checkboxBorderThickness = 1f,
            Func<bool> trailingButtonEnabled = null,
            bool squareTrailing = false,
            bool folderDropEnabled = false,
            System.Type dualAssetType = null,
            Color? invalidBorder = null,
            ThemedDualModes dualModes = null)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            float rowHeight = fieldHeight + rowVerticalPadding * 2f;
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(rowHeight), GUILayout.ExpandWidth(true));
            return FieldWithButton<T>(rowRect, label, getter, setter,
                buttonContent, buttonAction,
                tooltip, selectionKey, suffix,
                buttonWidth, buttonGap,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding, fieldHeightPad,
                labelColor, labelFontSize,
                fieldBgColor, fieldBorderColor,
                fieldInsetShadowColor, fieldInsetGradientLevel,
                fieldRadius, fieldBorderThickness,
                fieldTextColor, fieldFontSize,
                checkboxSize, checkboxRadius, checkboxDotInset,
                checkboxOffBg, checkboxOffBorder, checkboxOffBorderHover,
                checkboxOnBg,  checkboxOnBorder,  checkboxOnBorderHover,
                checkboxDotColor,
                selectionBorder,
                objectFieldBgColor, objectFieldBorderColor,
                objectFieldRadius, objectFieldBorderThickness,
                objectFieldSuppressNativeChrome,
                suffixColor,
                disabledLabelColor, disabledOverlayColor,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                selectedLabelColor,
                buttonRadius, buttonBorderThickness,
                buttonBg, buttonBgHover, buttonBgDown, buttonBorder,
                buttonLabelColor, buttonDisabledBorder,
                labelFont, fieldFont, buttonFont,
                checkboxBorderThickness,
                trailingButtonEnabled,
                squareTrailing,
                folderDropEnabled,
                dualAssetType,
                invalidBorder,
                dualModes);
        }
    }

}
#endif
