// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    internal partial class FaceCueEditorTheme
    {
        [Header("Row Header: Chrome")]
        [Tooltip("Font size of the RowHeader's main label (the leading title text). Defaults to BodyText size when 0.")]
        [Range(0, 24)]
        public int RowHeaderLabelFontSize = 0;

        [Header("Row Header: Outer Spacing")]
        [Tooltip("Outer space to the LEFT of a RowHeader.")]
        [Range(0f, 40f)]
        public float RowHeaderLeftSpacing = 0f;

        [Tooltip("Outer space to the RIGHT of a RowHeader.")]
        [Range(0f, 40f)]
        public float RowHeaderRightSpacing = 0f;

        [Tooltip("Vertical space above a RowHeader.")]
        [Range(0f, 20f)]
        public float RowHeaderTopSpacing = 0f;

        [Tooltip("Vertical space below a RowHeader.")]
        [Range(0f, 20f)]
        public float RowHeaderBottomSpacing = 0f;

        [Header("Row Header: Legend")]
        [Tooltip("Color of the muted inline legend text drawn after a RowHeader's label. More recessed than SubtitleText so it doesn't compete with the label.")]
        public Color RowHeaderLegendColor = new Color(0.45f, 0.45f, 0.45f, 1f);

        [Tooltip("Font size of the muted inline legend text after a RowHeader's label.")]
        [Range(7, 14)]
        public int RowHeaderLegendFontSize = 9;

        [Tooltip("Horizontal gap between the end of the RowHeader label and the start of its inline legend.")]
        [Range(4f, 80f)]
        public float RowHeaderLegendLeftPad = 30f;

        [Header("Row Header: Trailing Buttons")]
        [Tooltip("Square size (width = height) of an inline trailing button on a RowHeader (e.g. help, settings).")]
        [Range(12f, 30f)]
        public float RowHeaderButtonSize = 18f;

        [Tooltip("Gap between adjacent trailing buttons on a RowHeader.")]
        [Range(0f, 12f)]
        public float RowHeaderButtonGap = 2f;

        [Tooltip("Horizontal inset between the rightmost trailing button and the row's right edge.")]
        [Range(0f, 32f)]
        public float RowHeaderButtonRightInset = 12f;

        [Tooltip("Upward nudge applied to trailing buttons while the row is collapsed, so they stay optically centred against the shorter header.")]
        [Range(0f, 8f)]
        public float RowHeaderCollapsedRaise = 2f;

        [Header("Row Header: Validation")]
        [Tooltip("RowHeader label color when the row's owning group reports a validation error.")]
        public Color RowHeaderErrorText = new Color(0.95f, 0.45f, 0.45f, 1f);

        [Tooltip("RowHeader label color when the row's owning group reports a validation warning.")]
        public Color RowHeaderWarningText = new Color(0.95f, 0.78f, 0.40f, 1f);
    }
}
