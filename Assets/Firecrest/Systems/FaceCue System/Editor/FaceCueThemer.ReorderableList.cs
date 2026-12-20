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
    internal partial class FaceCueThemer
    {
        public Color ListSurfaceBackground => FcTheme.ListSurfaceBackground;
        public Color ListSurfaceBorder => FcTheme.ListSurfaceBorder;
        public Color ListElementBackground => FcTheme.ListElementBackground;
        public Color ListElementBorder => FcTheme.ListElementBorder;
        public Color ListElementSelectedBackground => FcTheme.ListElementSelectedBackground;
        public Color ListAccentColor => FcTheme.ListAccentColor;
        public Color ListElementSeparatorColor => FcTheme.ListElementSeparatorColor;
        public Color ListTitleText => FcTheme.ListTitleText;
        public Color ListFoldoutArrow => FcTheme.ListFoldoutArrow;
        public Color ListDragIndicator => FcTheme.ListDragIndicator;
        public float ListAccentThickness => FcTheme.ListAccentThickness;
        public float ListElementSeparatorThickness => FcTheme.ListElementSeparatorThickness;
        public float ListElementSeparatorWidthRatio => FcTheme.ListElementSeparatorWidthRatio;
        public float ListElementRadius => FcTheme.ListElementRadius;
        public float ListElementBorderThickness => FcTheme.ListElementBorderThickness;
        public float ListElementRowSpacingTop => FcTheme.ListElementRowSpacingTop;
        public float ListElementRowSpacingBottom => FcTheme.ListElementRowSpacingBottom;
        public float ListElementBackgroundInsetLeft => FcTheme.ListElementBackgroundInsetLeft;
        public float ListElementBackgroundInsetRight => FcTheme.ListElementBackgroundInsetRight;
        public float ListElementBackgroundInsetTop => FcTheme.ListElementBackgroundInsetTop;
        public float ListElementBackgroundInsetBottom => FcTheme.ListElementBackgroundInsetBottom;
        public float ListTitleRowsSpacing => FcTheme.ListTitleRowsSpacing;
        public float ListArrowWidth => Mathf.Max(8f, FcTheme.ListArrowWidth);
        public float ListArrowLeftSpacing => FcTheme.ListArrowLeftSpacing;
        public float ListArrowLabelGap => FcTheme.ListArrowLabelGap;
        public float ListContentHorizontalPadding => FcTheme.ListContentHorizontalPadding;
        public float ListElementContentLeftPadding => FcTheme.ListElementContentLeftPadding;
        public float ListElementContentRightPadding => FcTheme.ListElementContentRightPadding;
        public float ListElementContentTopPadding => FcTheme.ListElementContentTopPadding;
        public float ListElementContentBottomPadding => FcTheme.ListElementContentBottomPadding;
        public ListRemoveButtonPlacement ListRemoveButtonMode => FcTheme.ListRemoveButtonMode;
        public float ListRemoveButtonTopOffset => FcTheme.ListRemoveButtonTopOffset;
        public ListButtonStyle ListAddButtonStyle => FcTheme.ListAddButtonStyle;
        public float ListAddButtonSize => FcTheme.ListAddButtonSize;
        public ListButtonStyle ListRemoveButtonStyle => FcTheme.ListRemoveButtonStyle;
        public float ListRemoveButtonSize => FcTheme.ListRemoveButtonSize;
        public float ListOutsideStripeBoxGap => FcTheme.ListOutsideStripeBoxGap;
        public float ListOutsideBoxStartOffset => TierBarStartOffset
            + FcTheme.TierBarWidth + FcTheme.ListOutsideStripeBoxGap;
        public int ListTitleFontSize => FcTheme.ListTitleFontSize;
        public bool ListTierStripeInsideBox => FcTheme.ListTierStripeInsideBox;
        public bool ListTierStripeExtendVertical => FcTheme.ListTierStripeExtendVertical;

        public float ListElementHeight(float contentHeight)
            => Mathf.Max(0f, contentHeight)
                + Mathf.Max(0f, FcTheme.ListElementRowSpacingTop)
                + Mathf.Max(0f, FcTheme.ListElementRowSpacingBottom)
                + Mathf.Max(0f, FcTheme.ListElementContentTopPadding)
                + Mathf.Max(0f, FcTheme.ListElementContentBottomPadding);

        public Rect ListElementContentRect(Rect rect)
        {
            float left = Mathf.Max(0f, FcTheme.ListElementContentLeftPadding);
            float right = Mathf.Max(0f, FcTheme.ListElementContentRightPadding);
            float top = Mathf.Max(0f, FcTheme.ListElementRowSpacingTop)
                + Mathf.Max(0f, FcTheme.ListElementContentTopPadding);
            float bottom = Mathf.Max(0f, FcTheme.ListElementRowSpacingBottom)
                + Mathf.Max(0f, FcTheme.ListElementContentBottomPadding);
            rect.x += left;
            rect.y += top;
            rect.width = Mathf.Max(0f, rect.width - left - right);
            rect.height = Mathf.Max(0f, rect.height - top - bottom);
            return rect;
        }

        public float ListTitle(Rect position, string title, string subtitle = null,
            bool withLine = false, bool nested = false)
            => Title(position, title, subtitle, withLine: withLine, nested: nested,
                titleFontSize: FcTheme.ListTitleFontSize,
                overrideTitleColor: FcTheme.ListTitleText,
                overrideBold: false);

        public float ListTitle(Rect position, string title, ref bool expanded,
            bool withLine = false, bool nested = true)
            => Title(position, title, null, ref expanded,
                withLine: withLine, nested: nested,
                titleFontSize: FcTheme.ListTitleFontSize,
                overrideArrowColor: FcTheme.ListFoldoutArrow,
                overrideTitleColor: FcTheme.ListTitleText,
                overrideArrowWidth: ListArrowWidth,
                overrideBold: false,
                overrideArrowLeftSpacing: FcTheme.ListArrowLeftSpacing,
                overrideArrowLabelGap: FcTheme.ListArrowLabelGap);

        public float ListTitleHeight(string subtitle = null, bool expanded = true,
            bool foldable = false, bool withLine = false, bool nested = true)
            => foldable
                ? TitleHeight(subtitle, expanded, withLine: withLine, nested: nested,
                    titleFontSize: FcTheme.ListTitleFontSize)
                : TitleHeight(subtitle, withLine: withLine, nested: nested,
                    titleFontSize: FcTheme.ListTitleFontSize);

        public void DrawListRowsSurface(Rect rect)
        {
            if (Event.current.type == EventType.Repaint)
                EditorGUI.DrawRect(rect, FcTheme.ListSurfaceBackground);
        }

        public void DrawListElementTray(Rect rect, bool selected)
        {
            if (Event.current.type != EventType.Repaint) return;
            float radius = Mathf.Max(0f, FcTheme.ListElementRadius);
            ThemedPrimitives.DrawRoundedRectPerCorner(rect,
                FcTheme.ListElementBackground, radius, radius, radius, radius);
            if (selected)
                ThemedPrimitives.DrawRoundedRectPerCorner(rect,
                    FcTheme.ListElementSelectedBackground,
                    radius, radius, radius, radius);
            ThemedPrimitives.DrawRoundedRectBorder(rect,
                FcTheme.ListElementBorder, radius,
                Mathf.Max(0f, FcTheme.ListElementBorderThickness));
        }

        public void DrawListRowsAccents(Rect rect)
        {
            if (Event.current.type != EventType.Repaint) return;
            float thickness = Mathf.Min(Mathf.Max(0f, FcTheme.ListAccentThickness),
                rect.height * 0.5f);
            if (thickness <= 0f) return;
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, thickness),
                FcTheme.ListAccentColor);
            EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - thickness,
                rect.width, thickness), FcTheme.ListAccentColor);
        }

        public void DrawListElementSeparator(Rect rowsRect, float centerY)
        {
            if (Event.current.type != EventType.Repaint) return;

            float thickness = Mathf.Min(
                Mathf.Max(0f, FcTheme.ListElementSeparatorThickness), rowsRect.height);
            float width = rowsRect.width
                * Mathf.Clamp01(FcTheme.ListElementSeparatorWidthRatio);
            if (thickness <= 0f || width <= 0f) return;

            EditorGUI.DrawRect(new Rect(
                rowsRect.center.x - width * 0.5f,
                centerY - thickness * 0.5f,
                width,
                thickness), FcTheme.ListElementSeparatorColor);
        }

        public Rect DrawListTitleTierStripe(Rect row, Color tierColor)
        {
            if (FcTheme.ListTierStripeExtendVertical) return row;

            var stripe = row;
            stripe.height = StandardFieldRowHeight;
            stripe.y = row.center.y - stripe.height * 0.5f;
            stripe.width = FcTheme.TierBarWidth;
            stripe.x = FcTheme.ListTierStripeInsideBox
                ? row.x - FcTheme.ListContentHorizontalPadding + TierBarStartOffset
                : row.x - FcTheme.ListContentHorizontalPadding - FcTheme.TierBarWidth
                    - FcTheme.ListOutsideStripeBoxGap;
            DrawTierBar(stripe, tierColor);
            return row;
        }

        public void DrawListExtendedTierStripe(Rect boxRect, Color tierColor)
        {
            var stripe = boxRect;
            stripe.width = FcTheme.TierBarWidth;
            stripe.x = FcTheme.ListTierStripeInsideBox
                ? boxRect.x + TierBarStartOffset
                : boxRect.x - FcTheme.ListOutsideStripeBoxGap - FcTheme.TierBarWidth;
            DrawTierBar(stripe, tierColor);
        }

        public void ListBox(Action body, bool nested = false, bool outlined = true,
            Action<Rect> overlay = null)
            => HeadlessBox(body, nested, outlined,
                FcTheme.ListSurfaceBackground, FcTheme.ListSurfaceBorder,
                overrideContentX: FcTheme.ListContentHorizontalPadding,
                overlay: overlay);

        public float ListBoxHeight(float bodyHeight, bool nested = false)
            => HeadlessBoxHeight(bodyHeight, nested);

        public float ListBox(Rect position, float bodyHeight, Action<Rect> body,
            bool nested = false, bool outlined = true, Action<Rect> overlay = null)
        {
            float outerLeft = nested
                ? FcTheme.NestedHeadlessBoxLeftSpacing
                : FcTheme.HeadlessBoxLeftSpacing;
            float outerRight = nested
                ? FcTheme.NestedHeadlessBoxRightSpacing
                : FcTheme.HeadlessBoxRightSpacing;
            position.x += outerLeft;
            position.width = Mathf.Max(0f, position.width - outerLeft - outerRight);
            return HeadlessBox(position, bodyHeight, body, nested, outlined,
                overrideBackground: FcTheme.ListSurfaceBackground,
                overrideBorder: FcTheme.ListSurfaceBorder,
                overrideContentX: FcTheme.ListContentHorizontalPadding,
                overlay: overlay);
        }
    }
}
#endif
