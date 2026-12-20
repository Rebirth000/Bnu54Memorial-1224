// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    internal enum ListRemoveButtonPlacement
    {
        Top,
        Centered,
    }

    internal enum ListButtonStyle
    {
        Square,
        Bare,
    }

    internal partial class FaceCueEditorTheme
    {
        [Header("Reorderable List: Colors")]
        [Tooltip("Background fill of the list HeadlessBox and rows region.")]
        public Color ListSurfaceBackground = new Color(0.11764707f, 0.1137255f, 0.10980393f, 1f);

        [Tooltip("Border rim of the list HeadlessBox.")]
        public Color ListSurfaceBorder = new Color(0.227451f, 0.21960786f, 0.21176472f, 1f);

        [Tooltip("Per-row tray fill behind each list element's content.")]
        public Color ListElementBackground = new Color(0.15686275f, 0.15294118f, 0.14901961f, 1f);

        [Tooltip("Outline around each rounded list element tray.")]
        public Color ListElementBorder = new Color(0.227451f, 0.21960786f, 0.21176472f, 1f);

        [Tooltip("Selection tint painted over the active list element tray.")]
        public Color ListElementSelectedBackground = new Color(0.13f, 0.12566666f, 0.12133333f, 1f);

        [Tooltip("Top and bottom accent stripes around the rows region.")]
        public Color ListAccentColor = new Color(0.4745098f, 0.43529412f, 0.33333334f, 1f);

        [Tooltip("Subordinate accent drawn between adjacent list elements.")]
        public Color ListElementSeparatorColor = new Color(1f, 1f, 1f, 0f);

        [Tooltip("Text color of top-level and nested list titles.")]
        public Color ListTitleText = new Color(0.8f, 0.8f, 0.8f, 1f);

        [Tooltip("Foldout arrow color used by list-owned headers.")]
        public Color ListFoldoutArrow = new Color(0.75294125f, 0.6039216f, 0.36078432f, 1f);

        [Tooltip("Insertion indicator shown while content is dragged between rows.")]
        public Color ListDragIndicator = new Color(0.227f, 0.447f, 0.722f, 1f);

        [Header("Reorderable List: Layout")]
        [Tooltip("Thickness of the top and bottom rows-region accents. 0 disables them.")]
        [Range(0f, 4f)]
        public float ListAccentThickness = 1.325f;

        [Tooltip("Thickness of the subordinate accent between adjacent elements. 0 disables it.")]
        [Range(0f, 4f)]
        public float ListElementSeparatorThickness = 0.75f;

        [Tooltip("Fraction of the rows-region width occupied by each centered element separator.")]
        [Range(0f, 1f)]
        public float ListElementSeparatorWidthRatio = 0.6f;

        [Tooltip("Corner radius of each list element background and its selection overlay.")]
        [Range(0f, 12f)]
        public float ListElementRadius = 5f;

        [Tooltip("Thickness of the outline around each list element. 0 disables it.")]
        [Range(0f, 4f)]
        public float ListElementBorderThickness = 1f;

        [Tooltip("Vertical gap between an expanded list title and its first row.")]
        [Range(0f, 20f)]
        public float ListTitleRowsSpacing = 5f;

        [Tooltip("Width of the centered foldout-arrow glyph container. Values below 8 are clamped so the label cannot cover the glyph.")]
        [Range(8f, 20f)]
        public float ListArrowWidth = 4f;

        [Tooltip("Space before list-owned foldout-arrow glyphs.")]
        [Range(0f, 20f)]
        public float ListArrowLeftSpacing = 0f;

        [Tooltip("Space between list-owned foldout arrows and labels.")]
        [Range(0f, 20f)]
        public float ListArrowLabelGap = 8f;

        [Tooltip("Horizontal padding inside list HeadlessBoxes.")]
        [Range(0f, 20f)]
        public float ListContentHorizontalPadding = 8f;

        [Tooltip("Font size of list titles.")]
        [Range(8, 24)]
        public int ListTitleFontSize = 12;

        [Tooltip("Draw the tier stripe inside the list box. Off places it outside.")]
        public bool ListTierStripeInsideBox = false;

        [Tooltip("Extend the tier stripe over the full current list box height.")]
        public bool ListTierStripeExtendVertical = true;

        [Tooltip("Gap between an outside tier stripe and its list box.")]
        [Range(0f, 20f)]
        public float ListOutsideStripeBoxGap = 2f;

        [Header("Reorderable List: Element Row Spacing")]
        [Tooltip("Additional height reserved above each element's content. Pair it with the top background inset to create space without reducing the tray's original height.")]
        [Range(0f, 20f)]
        public float ListElementRowSpacingTop = 4f;

        [Tooltip("Additional height reserved below each element's content. Pair it with the bottom background inset to create space without reducing the tray's original height.")]
        [Range(0f, 20f)]
        public float ListElementRowSpacingBottom = 2f;

        [Header("Reorderable List: Element Background Insets")]
        [Tooltip("Moves the painted element tray inward from the row slot's left edge. Does not add layout space.")]
        [Range(0f, 20f)]
        public float ListElementBackgroundInsetLeft = 0f;

        [Tooltip("Moves the painted element tray inward from the row slot's right edge. Does not add layout space.")]
        [Range(0f, 20f)]
        public float ListElementBackgroundInsetRight = 0f;

        [Tooltip("Moves the painted element tray inward from the row slot's top edge. Does not add layout space.")]
        [Range(0f, 20f)]
        public float ListElementBackgroundInsetTop = 1.5f;

        [Tooltip("Moves the painted element tray inward from the row slot's bottom edge. Does not add layout space.")]
        [Range(0f, 20f)]
        public float ListElementBackgroundInsetBottom = 1.5f;

        [Header("Reorderable List: Element Content Padding")]
        [Tooltip("Space between an element tray's left edge and its content.")]
        [Range(0f, 20f)]
        public float ListElementContentLeftPadding = 4f;

        [Tooltip("Space between an element tray's right edge and its content.")]
        [Range(0f, 20f)]
        public float ListElementContentRightPadding = 4f;

        [Tooltip("Space between an element tray's top edge and its content.")]
        [Range(0f, 20f)]
        public float ListElementContentTopPadding = 4f;

        [Tooltip("Space between an element tray's content and its bottom edge.")]
        [Range(0f, 20f)]
        public float ListElementContentBottomPadding = 4f;

        [Header("Reorderable List: Remove Button")]
        [Tooltip("Vertical placement of each per-element remove button. The control is a dropdown with Top and Centered choices.")]
        public ListRemoveButtonPlacement ListRemoveButtonMode = ListRemoveButtonPlacement.Centered;

        [Tooltip("Vertical offset of a top-placed remove button from the row's content top. Used only when placement is Top.")]
        [Range(0f, 20f)]
        public float ListRemoveButtonTopOffset = 3f;

        [Header("Reorderable List: Add / Remove Buttons")]
        [Tooltip("Chrome used by add affordances in list headers and footers.")]
        public ListButtonStyle ListAddButtonStyle = ListButtonStyle.Bare;

        [Tooltip("Size of add and footer remove affordances in pixels.")]
        [Range(8f, 32f)]
        public float ListAddButtonSize = 20f;

        [Tooltip("Chrome used by each per-element remove affordance.")]
        public ListButtonStyle ListRemoveButtonStyle = ListButtonStyle.Bare;

        [Tooltip("Size of each per-element remove affordance in pixels.")]
        [Range(8f, 32f)]
        public float ListRemoveButtonSize = 18f;
    }
}
