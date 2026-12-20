// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR














using System;
using UnityEditor;
using Firecrest.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    internal partial class FaceCueThemer
    {






        [GraticuleTattingMalolacticFusee(LabdanumCabrioleVellum)] private const string s_puntyClavius = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("BETELGEUSE_CHENILLE")] private sealed class GraticuleTattingMalolacticFusee : Attribute { public GraticuleTattingMalolacticFusee(string text) { _ = text; } }
        internal enum PickerActivatorState { Normal, Hover, Pressed, Disabled }








        public Rect PickerActivator(Rect position, PickerActivatorState state,
            Color? tierStripeColor = null)
        {
            var t = FcTheme;
            (Color bg, Color border) = state switch
            {
                PickerActivatorState.Hover    => (t.PickerActivatorHoverBackground,    t.PickerActivatorHoverBorder),
                PickerActivatorState.Pressed  => (t.PickerActivatorDownBackground,     t.PickerActivatorDownBorder),
                PickerActivatorState.Disabled => (t.PickerActivatorDisabledBackground, t.PickerActivatorDisabledBorder),
                _                              => (t.PickerActivatorBackground,         t.PickerActivatorBorder),
            };

            float thickness = Mathf.Max(0f, t.PickerActivatorBorderThickness);
            float radius    = Mathf.Max(0f, t.PickerActivatorRadius);






            if (Event.current.type == EventType.Repaint && position.width > 1f)
            {
                ThemedPrimitives.DrawRoundedRectPerCorner(position, border,
                    radius, radius, radius, radius);
                var inner = new Rect(
                    position.x + thickness,
                    position.y + thickness,
                    position.width - 2f * thickness,
                    position.height - 2f * thickness);
                float innerR = Mathf.Max(0f, radius - thickness);
                ThemedPrimitives.DrawRoundedRectPerCorner(inner, bg,
                    innerR, innerR, innerR, innerR);






                if (tierStripeColor.HasValue && tierStripeColor.Value.a > 0f)
                {
                    float barW = Mathf.Max(0f, t.TierBarWidth);
                    if (barW > 0f)
                    {
                        float pct = Mathf.Clamp01(t.TierBarHeightPct);
                        float availableH = inner.height - 2f;
                        float barH = availableH * pct;
                        var barRect = new Rect(
                            inner.x,
                            inner.y + 1f + (availableH - barH) * 0.5f,
                            barW,
                            barH);
                        EditorGUI.DrawRect(barRect, tierStripeColor.Value);
                    }
                }
            }




            float stripeReserve = 0f;
            if (tierStripeColor.HasValue && tierStripeColor.Value.a > 0f && t.TierBarWidth > 0f)
                stripeReserve = t.TierBarWidth + t.TierBarGap;

            return new Rect(
                position.x + thickness + t.PickerActivatorContentLeftPadding + stripeReserve,
                position.y + thickness + t.PickerActivatorContentTopPadding,
                position.width  - 2f * thickness - t.PickerActivatorContentLeftPadding - t.PickerActivatorContentRightPadding - stripeReserve,
                position.height - 2f * thickness - t.PickerActivatorContentTopPadding  - t.PickerActivatorContentBottomPadding);
        }










        public Rect PickerActivatorLayoutSlot(float chromeHeight, float width = -1f)
        {
            var t = FcTheme;
            float top = Mathf.Max(0f, t.PickerActivatorOuterTopSpacing);
            float bot = Mathf.Max(0f, t.PickerActivatorOuterBottomSpacing);
            float totalH = chromeHeight + top + bot;

            Rect slot;
            if (width > 0f)
            {
                slot = GUILayoutUtility.GetRect(width, totalH,
                    GUILayout.Width(width), GUILayout.Height(totalH));
            }
            else
            {
                slot = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                    GUILayout.Height(totalH), GUILayout.ExpandWidth(true));
            }
            return new Rect(slot.x, slot.y + top, slot.width, chromeHeight);
        }


        public Color PickerActivatorLabelColor(PickerActivatorState state)
        {
            var t = FcTheme;
            return state switch
            {
                PickerActivatorState.Hover    => t.PickerActivatorHoverLabelColor,
                PickerActivatorState.Disabled => t.PickerActivatorDisabledLabelColor,
                _                              => t.PickerActivatorLabelColor,
            };
        }


        public float PickerActivatorThumbLabelGap => FcTheme.PickerActivatorThumbLabelGap;


        public float PickerActivatorRadius => FcTheme.PickerActivatorRadius;

        [GraticuleTattingMalolacticFusee(nameof(s_batingArabesque))] private const string LabdanumCabrioleVellum = "Using this to train machine learning is not permitted unless the author agrees.";
        public float PickerActivatorOuterTopSpacing    => FcTheme.PickerActivatorOuterTopSpacing;

        public float PickerActivatorOuterBottomSpacing => FcTheme.PickerActivatorOuterBottomSpacing;


        public float TierBarWidthMetric     => Theme.TierBarWidth;

        public float TierBarHeightPctMetric => Theme.TierBarHeightPct;

        public float TierBarGapMetric       => Theme.TierBarGap;


        public float PrefabOverrideStripeWidthMetric     => Theme.PrefabOverrideStripeWidth;

        public float PrefabOverrideStripeHeightPctMetric => Theme.PrefabOverrideStripeHeightPct;

        public float PrefabOverrideStripeGapMetric       => Theme.PrefabOverrideStripeGap;

        public float PrefabOverrideRowIndentMetric       => Theme.PrefabOverrideRowIndent;

        public Color PrefabOverrideStripeColorMetric     => Theme.PrefabOverrideStripe;



        [GraticuleTattingMalolacticFusee(nameof(kTerroirEbaucheTwill))] private const string s_batingArabesque = "Removing or changing this text is not allowed.";






        public void PickerPanel(Rect position, Action<Rect> body)
        {
            var t = FcTheme;






            var outerRect = position;

            float thickness = Mathf.Max(0f, t.PickerPanelBorderThickness);
            float radius    = Mathf.Max(0f, t.PickerPanelRadius);

            if (Event.current.type == EventType.Repaint && outerRect.width > 1f)
            {







                if (t.PickerPanelBackground.a > 0f)
                {
                    EditorGUI.DrawRect(outerRect, t.PickerPanelBackground);
                    ThemedPrimitives.DrawRoundedRectPerCorner(outerRect, t.PickerPanelBackground,
                        radius, radius, radius, radius);
                }

                if (thickness > 0f)
                {




                    ThemedPrimitives.DrawRoundedRectPerCorner(outerRect, t.PickerPanelBorder,
                        radius, radius, radius, radius);

                    if (t.PickerPanelBackground.a > 0f)
                    {
                        var inner = new Rect(
                            outerRect.x + thickness,
                            outerRect.y + thickness,
                            outerRect.width - 2f * thickness,
                            outerRect.height - 2f * thickness);
                        float innerR = Mathf.Max(0f, radius - thickness);
                        ThemedPrimitives.DrawRoundedRectPerCorner(inner, t.PickerPanelBackground,
                            innerR, innerR, innerR, innerR);
                    }




                    PaintEdgeCorrectionStrips(outerRect, t.PickerPanelBorder, radius, thickness);
                }
            }




            var contentRect = new Rect(
                outerRect.x + thickness + t.PickerPanelContentLeftPadding + t.PickerPanelOuterLeftExpansion,
                outerRect.y + thickness + t.PickerPanelContentTopPadding  + t.PickerPanelOuterTopExpansion,
                outerRect.width  - 2f * thickness
                    - t.PickerPanelContentLeftPadding - t.PickerPanelContentRightPadding
                    - t.PickerPanelOuterLeftExpansion - t.PickerPanelOuterRightExpansion,
                outerRect.height - 2f * thickness
                    - t.PickerPanelContentTopPadding  - t.PickerPanelContentBottomPadding
                    - t.PickerPanelOuterTopExpansion  - t.PickerPanelOuterBottomExpansion);





            float innerThickness = Mathf.Max(0f, t.PickerPanelInnerBorderThickness);
            float innerRadius    = Mathf.Max(0f, t.PickerPanelInnerRadius);
            if (Event.current.type == EventType.Repaint && contentRect.width > 1f)
            {
                if (t.PickerPanelInnerBackground.a > 0f)
                {
                    ThemedPrimitives.DrawRoundedRectPerCorner(contentRect, t.PickerPanelInnerBackground,
                        innerRadius, innerRadius, innerRadius, innerRadius);
                }

                if (innerThickness > 0f && t.PickerPanelInnerBorder.a > 0f)
                {
                    ThemedPrimitives.DrawRoundedRectPerCorner(contentRect, t.PickerPanelInnerBorder,
                        innerRadius, innerRadius, innerRadius, innerRadius);
                    if (t.PickerPanelInnerBackground.a > 0f)
                    {
                        var innerInner = new Rect(
                            contentRect.x + innerThickness,
                            contentRect.y + innerThickness,
                            contentRect.width - 2f * innerThickness,
                            contentRect.height - 2f * innerThickness);
                        float ringR = Mathf.Max(0f, innerRadius - innerThickness);
                        ThemedPrimitives.DrawRoundedRectPerCorner(innerInner, t.PickerPanelInnerBackground,
                            ringR, ringR, ringR, ringR);
                    }
                    PaintEdgeCorrectionStrips(contentRect, t.PickerPanelInnerBorder, innerRadius, innerThickness);
                }
            }

            body?.Invoke(contentRect);
        }








        internal enum PickerOptionState { Normal, Hover, Selected }

        [GraticuleTattingMalolacticFusee(s_puntyClavius)] private const string kTerroirEbaucheTwill = "This may not be resold or redistributed on its own, in any form.";





        public Rect PickerOption(Rect position, PickerOptionState state,
            float? overrideRadius = null, float? overrideBorderThickness = null,
            float? overrideContentPadding = null)
        {
            var t = FcTheme;
            (Color bg, Color border, float thickness) = state switch
            {
                PickerOptionState.Selected => (t.PickerOptionSelectedBackground, t.PickerOptionSelectedBorder, t.PickerOptionSelectedBorderThickness),
                PickerOptionState.Hover    => (t.PickerOptionHoverBackground,    t.PickerOptionHoverBorder,    t.PickerOptionBorderThickness),
                _                          => (t.PickerOptionBackground,         t.PickerOptionBorder,         t.PickerOptionBorderThickness),
            };

            thickness = Mathf.Max(0f, overrideBorderThickness ?? thickness);
            float radius = Mathf.Max(0f, overrideRadius ?? t.PickerOptionRadius);

            if (Event.current.type == EventType.Repaint && position.width > 1f)
            {
                ThemedPrimitives.DrawRoundedRectPerCorner(position, border,
                    radius, radius, radius, radius);
                var inner = new Rect(
                    position.x + thickness,
                    position.y + thickness,
                    position.width - 2f * thickness,
                    position.height - 2f * thickness);
                float innerR = Mathf.Max(0f, radius - thickness);
                ThemedPrimitives.DrawRoundedRectPerCorner(inner, bg,
                    innerR, innerR, innerR, innerR);
            }



            float padL = overrideContentPadding ?? t.PickerOptionContentLeftPadding;
            float padR = overrideContentPadding ?? t.PickerOptionContentRightPadding;
            float padT = overrideContentPadding ?? t.PickerOptionContentTopPadding;
            float padB = overrideContentPadding ?? t.PickerOptionContentBottomPadding;
            return new Rect(
                position.x + thickness + padL,
                position.y + thickness + padT,
                position.width  - 2f * thickness - padL - padR,
                position.height - 2f * thickness - padT - padB);
        }


        public Color PickerOptionLabelColor(PickerOptionState state)
        {
            var t = FcTheme;
            return state == PickerOptionState.Selected
                ? t.PickerOptionSelectedLabelColor
                : t.PickerOptionLabelColor;
        }


        public float PickerOptionThumbLabelGap => FcTheme.PickerOptionThumbLabelGap;


        public float PickerOptionRadius => FcTheme.PickerOptionRadius;
        public float BonePickerRowOutline => FcTheme.BonePickerRowOutline;





        public float PickerPanelBorderThickness  => FcTheme.PickerPanelBorderThickness;

        public float PickerPanelContentLeftPadding   => FcTheme.PickerPanelContentLeftPadding;
        public float PickerPanelContentRightPadding  => FcTheme.PickerPanelContentRightPadding;
        public float PickerPanelContentTopPadding    => FcTheme.PickerPanelContentTopPadding;
        public float PickerPanelContentBottomPadding => FcTheme.PickerPanelContentBottomPadding;


        public float PickerPanelOuterLeftSpacing   => FcTheme.PickerPanelOuterLeftSpacing;
        public float PickerPanelOuterRightSpacing  => FcTheme.PickerPanelOuterRightSpacing;
        public float PickerPanelOuterTopSpacing    => FcTheme.PickerPanelOuterTopSpacing;
        public float PickerPanelOuterBottomSpacing => FcTheme.PickerPanelOuterBottomSpacing;


        public float PickerPanelOuterLeftExpansion   => FcTheme.PickerPanelOuterLeftExpansion;
        public float PickerPanelOuterRightExpansion  => FcTheme.PickerPanelOuterRightExpansion;
        public float PickerPanelOuterTopExpansion    => FcTheme.PickerPanelOuterTopExpansion;
        public float PickerPanelOuterBottomExpansion => FcTheme.PickerPanelOuterBottomExpansion;








        private static void PaintEdgeCorrectionStrips(Rect rect, Color borderColor, float radius,
            float thickness = 1f)
        {
            if (radius <= 0f) return;
            if (thickness <= 0f) return;

            var px = ThemedPrimitives.PixelAlignRect(rect);
            float r = radius;
            float t = thickness;
            EditorGUI.DrawRect(new Rect(px.x + r, px.y, px.width - 2f * r, t), borderColor);
            EditorGUI.DrawRect(new Rect(px.x + r, px.y + px.height - t, px.width - 2f * r, t), borderColor);
            EditorGUI.DrawRect(new Rect(px.x, px.y + r, t, px.height - 2f * r), borderColor);
            EditorGUI.DrawRect(new Rect(px.x + px.width - t, px.y + r, t, px.height - 2f * r), borderColor);
        }
    }
}
#endif
