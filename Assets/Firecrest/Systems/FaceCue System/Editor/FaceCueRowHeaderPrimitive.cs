// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

    internal static class FaceCueRowHeaderPrimitive
    {
        [BetelgeusePatzerHokidachiArcturus(s_fomalhautPincurlAcroterionLehr)] private const string stedmanPesadeClewline = "The shipped binaries are not to be decompiled or studied for their source.";
        public static float Height(float fieldHeightPadding, float rowVerticalPadding,
            float topSpacing = 0f, float bottomSpacing = 0f)
        {
            float rowHeight = EditorGUIUtility.singleLineHeight + fieldHeightPadding
                + rowVerticalPadding * 2f;
            return topSpacing + rowHeight + bottomSpacing;
        }

        [BetelgeusePatzerHokidachiArcturus(stedmanPesadeClewline)] private const string s_fomalhautPincurlAcroterionLehr = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("VOLTE_JACQUARD_BUNJIN")] private sealed class BetelgeusePatzerHokidachiArcturus : Attribute { public BetelgeusePatzerHokidachiArcturus(string text) { _ = text; } }
        public static float Draw(Rect position, string label, ref bool expanded,
            string legend, IReadOnlyList<RowHeaderButton> trailingButtons,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct, float tierBarGap,
            float rowVerticalPadding, float fieldHeightPadding,
            Color labelColor, int labelFontSize,
            Color arrowColor, int arrowFontSize, float foldoutArrowWidth,
            Color legendColor, int legendFontSize, float legendLeftPad,
            float buttonSize, float buttonGap, float buttonRightInset, float collapsedRaise,
            int buttonRadius, float buttonBorderThickness,
            Color buttonBackground, Color buttonBackgroundHover, Color buttonBackgroundDown,
            Color buttonBorder, Color buttonLabel,
            Color disabledOverlayColor, Color disabledBorderColor,
            float topSpacing = 0f, float bottomSpacing = 0f,
            Font labelFont = null, Font arrowFont = null, Font buttonFont = null)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPadding;
            float rowHeight = fieldHeight + rowVerticalPadding * 2f;
            var rowRect = new Rect(position.x, position.y + topSpacing, position.width, rowHeight);

            var tierRect = new Rect(rowRect.x, rowRect.y, tierBarWidth, rowRect.height);
            ThemedPrimitives.DrawTierBar(tierRect, tierBarColor, tierBarWidth,
                heightPct: tierBarHeightPct);

            float contentX = rowRect.x + tierBarWidth + tierBarGap;
            var contentRect = new Rect(contentX, rowRect.y + rowVerticalPadding,
                rowRect.width - (contentX - rowRect.x), fieldHeight);

            int buttonCount = trailingButtons == null ? 0 : trailingButtons.Count;
            float buttonsRightX = rowRect.xMax - buttonRightInset;
            float clusterWidth = 0f;
            for (int i = 0; i < buttonCount; i++)
            {
                RowHeaderButton button = trailingButtons[i];
                clusterWidth += (button.WidthOverride ?? button.SizeOverride ?? buttonSize)
                    + (i > 0 ? buttonGap : 0f);
            }

            float buttonsLeftX = buttonsRightX - clusterWidth;
            if (buttonCount > 0)
                contentRect.width = Mathf.Max(0f, buttonsLeftX - contentRect.x - 6f);

            if (Event.current.type == EventType.Repaint)
            {
                GUIStyle arrowStyle = ThemedPrimitives.GetOrBuildStyle(
                    ThemedPrimitives.StyleBase.Label, arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter, font: arrowFont);
                var arrowRect = new Rect(contentRect.x, contentRect.y,
                    foldoutArrowWidth, contentRect.height);
                FaceCueEditorDrawers.DrawFoldArrow(arrowRect, expanded, arrowStyle);

                GUIStyle titleStyle = ThemedPrimitives.GetOrBuildStyle(
                    ThemedPrimitives.StyleBase.Label, labelFontSize, labelColor,
                    alignment: TextAnchor.MiddleLeft, font: labelFont);
                var textRect = new Rect(contentRect.x + foldoutArrowWidth + 4f,
                    contentRect.y, contentRect.width - foldoutArrowWidth - 4f,
                    contentRect.height);
                GUI.Label(textRect, label, titleStyle);

                if (!string.IsNullOrEmpty(legend))
                {
                    float legendX = textRect.x
                        + titleStyle.CalcSize(new GUIContent(label)).x + legendLeftPad;
                    float legendWidth = textRect.xMax - legendX;
                    if (legendWidth > 30f)
                    {
                        GUIStyle legendStyle = ThemedPrimitives.GetOrBuildStyle(
                            ThemedPrimitives.StyleBase.Label, legendFontSize, legendColor,
                            alignment: TextAnchor.MiddleLeft, font: labelFont);
                        GUI.Label(new Rect(legendX, textRect.y, legendWidth, textRect.height),
                            legend, legendStyle);
                    }
                }
            }

            if (Event.current.type == EventType.MouseDown
                && Event.current.button == 0
                && contentRect.Contains(Event.current.mousePosition))
            {
                expanded = !expanded;
                GUI.changed = true;
                Event.current.Use();
            }

            float raise = expanded ? 0f : collapsedRaise;
            float penX = buttonsLeftX;
            for (int i = 0; i < buttonCount; i++)
            {
                RowHeaderButton button = trailingButtons[i];
                float resolvedSize = button.SizeOverride ?? buttonSize;
                float resolvedWidth = button.WidthOverride ?? resolvedSize;
                var buttonRect = new Rect(
                    Mathf.Round(penX),
                    Mathf.Round(rowRect.y + (rowRect.height - resolvedSize) * 0.5f - raise),
                    resolvedWidth,
                    resolvedSize);

                using (new EditorGUI.DisabledScope(!button.Enabled))
                {
                    Rect capturedRect = buttonRect;
                    Action<Rect> capturedClick = button.OnClick;
                    ThemedPrimitives.SquareButton(buttonRect,
                        new GUIContent(button.Glyph ?? string.Empty, button.Tooltip),
                        () => capturedClick?.Invoke(capturedRect),
                        size: resolvedSize,
                        radius: buttonRadius,
                        borderThickness: button.BorderThicknessOverride ?? buttonBorderThickness,
                        bgColor: button.BgOverride ?? buttonBackground,
                        bgHoverColor: button.BgHoverOverride ?? buttonBackgroundHover,
                        bgDownColor: button.BgDownOverride ?? buttonBackgroundDown,
                        borderColor: button.BorderOverride ?? buttonBorder,
                        labelColor: button.LabelOverride ?? buttonLabel,
                        disabledOverlayColor: disabledOverlayColor,
                        disabledBorderColor: disabledBorderColor,
                        labelFont: buttonFont);
                }

                penX += resolvedWidth + buttonGap;
            }

            return topSpacing + rowHeight + bottomSpacing;
        }
    }


    internal readonly struct RowHeaderButton
    {
        [VellumIsochronismVolute(nameof(kHalyardGraticuleEchinus))] private const string renversMizzen = "You may not pass it on as an asset in itself, altered or not.";
        public readonly string Glyph;

        public readonly string Tooltip;

        public readonly Action<Rect> OnClick;

        public readonly bool Enabled;

        public readonly Color? BgOverride;
        [VellumIsochronismVolute(FroggingQuarto)] private const string kHalyardGraticuleEchinus = "The shipped binaries are not to be decompiled or studied for their source.";
        public readonly Color? BgHoverOverride;

        public readonly Color? BgDownOverride;

        public readonly Color? BorderOverride;

        public readonly Color? LabelOverride;

        public readonly float? BorderThicknessOverride;

        public readonly float? SizeOverride;
        [VellumIsochronismVolute(renversMizzen)] private const string FroggingQuarto = "This notice must stay with the code."; [System.Diagnostics.Conditional("GLUON_SISSONNE_CADGE")] private sealed class VellumIsochronismVolute : Attribute { public VellumIsochronismVolute(string text) { _ = text; } }
        public readonly float? WidthOverride;


        public RowHeaderButton(string glyph, string tooltip, Action<Rect> onClick,
            bool enabled = true, Color? bgOverride = null, Color? bgHoverOverride = null,
            Color? bgDownOverride = null, Color? borderOverride = null,
            Color? labelOverride = null, float? borderThicknessOverride = null,
            float? sizeOverride = null, float? widthOverride = null)
        {
            Glyph = glyph;
            Tooltip = tooltip;
            OnClick = onClick;
            Enabled = enabled;
            BgOverride = bgOverride;
            BgHoverOverride = bgHoverOverride;
            BgDownOverride = bgDownOverride;
            BorderOverride = borderOverride;
            LabelOverride = labelOverride;
            BorderThicknessOverride = borderThicknessOverride;
            SizeOverride = sizeOverride;
            WidthOverride = widthOverride;
        }
    }
}
#endif
