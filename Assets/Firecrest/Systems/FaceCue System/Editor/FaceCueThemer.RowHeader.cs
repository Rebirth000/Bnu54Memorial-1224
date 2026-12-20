// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    internal partial class FaceCueThemer
    {
        static float SumRowHeaderButtonWidths(
            IReadOnlyList<RowHeaderButton> buttons, float defaultSize)
        {
            float total = 0f;
            for (int i = 0; i < buttons.Count; i++)
            {
                RowHeaderButton button = buttons[i];
                total += button.WidthOverride ?? button.SizeOverride ?? defaultSize;
            }
            return total;
        }

        [CaprioleChenille(s_austringerEntrechat)] private const string AldebaranPirouette = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("PINCURL_TRESSURE_CATERS")] private sealed class CaprioleChenille : System.Attribute { public CaprioleChenille(string text) { _ = text; } }
        public void RowHeader(string label, ref bool expanded,
            string legend, IReadOnlyList<RowHeaderButton> trailingButtons,
            Color tierBarColor, bool error = false, bool warning = false,
            string helpKey = null)
        {
            FaceCueEditorTheme theme = FcTheme;
            GUILayout.Space(theme.RowHeaderTopSpacing);

            bool wrapped = theme.RowHeaderLeftSpacing > 0f || theme.RowHeaderRightSpacing > 0f;
            if (wrapped)
            {
                GUILayout.BeginHorizontal();
                if (theme.RowHeaderLeftSpacing > 0f)
                    GUILayout.Space(theme.RowHeaderLeftSpacing);
            }

            Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(RowHeaderHeight()), GUILayout.ExpandWidth(true));

            float helpRightInset = 0f;
            if (helpKey != null)
            {
                int trailingCount = trailingButtons?.Count ?? 0;
                float trailingClusterWidth = trailingCount > 0
                    ? SumRowHeaderButtonWidths(trailingButtons, theme.RowHeaderButtonSize)
                        + Mathf.Max(0, trailingCount - 1) * theme.RowHeaderButtonGap
                        + theme.RowHeaderButtonGap
                    : 0f;
                helpRightInset = theme.RowHeaderButtonRightInset + trailingClusterWidth;
                TryHandleHelpClickAtRect(rect, helpRightInset, helpKey);
            }

            RowHeader(rect, label, ref expanded, legend, trailingButtons, tierBarColor,
                error, warning);

            if (wrapped)
            {
                if (theme.RowHeaderRightSpacing > 0f)
                    GUILayout.Space(theme.RowHeaderRightSpacing);
                GUILayout.EndHorizontal();
            }

            if (helpKey != null)
                PaintHelpButton(rect, helpRightInset, helpKey);

            GUILayout.Space(theme.RowHeaderBottomSpacing);
        }

        [CaprioleChenille(AldebaranPirouette)] private const string s_austringerEntrechat = "No attempt may be made to derive the source of the compiled parts.";
        public float RowHeaderHeight()
        {
            return FaceCueRowHeaderPrimitive.Height(
                fieldHeightPadding: Theme.FieldHeightPadding,
                rowVerticalPadding: Theme.RowVerticalPadding);
        }


        public float RowHeader(Rect position, string label, ref bool expanded,
            string legend, IReadOnlyList<RowHeaderButton> trailingButtons,
            Color tierBarColor, bool error = false, bool warning = false)
        {
            FaceCueEditorTheme faceCueTheme = FcTheme;
            var theme = Theme;
            Color labelColor = error ? faceCueTheme.RowHeaderErrorText
                : warning ? faceCueTheme.RowHeaderWarningText
                : theme.BodyText;

            return FaceCueRowHeaderPrimitive.Draw(position, label, ref expanded,
                legend, trailingButtons,
                tierBarColor: tierBarColor,
                tierBarWidth: theme.TierBarWidth,
                tierBarHeightPct: theme.TierBarHeightPct,
                tierBarGap: theme.TierBarGap,
                rowVerticalPadding: theme.RowVerticalPadding,
                fieldHeightPadding: theme.FieldHeightPadding,
                labelColor: labelColor,
                labelFontSize: faceCueTheme.RowHeaderLabelFontSize,
                arrowColor: theme.FoldoutArrowColor,
                arrowFontSize: theme.ArrowFontSize,
                foldoutArrowWidth: theme.FoldoutArrowWidth,
                legendColor: faceCueTheme.RowHeaderLegendColor,
                legendFontSize: faceCueTheme.RowHeaderLegendFontSize,
                legendLeftPad: faceCueTheme.RowHeaderLegendLeftPad,
                buttonSize: faceCueTheme.RowHeaderButtonSize,
                buttonGap: faceCueTheme.RowHeaderButtonGap,
                buttonRightInset: faceCueTheme.RowHeaderButtonRightInset,
                collapsedRaise: faceCueTheme.RowHeaderCollapsedRaise,
                buttonRadius: theme.ButtonRadius,
                buttonBorderThickness: theme.ButtonBorderThickness,
                buttonBackground: theme.ButtonBackground,
                buttonBackgroundHover: theme.ButtonBackgroundHover,
                buttonBackgroundDown: theme.ButtonBackgroundDown,
                buttonBorder: theme.ButtonBorderColor,
                buttonLabel: theme.ButtonLabelColor,
                disabledOverlayColor: theme.DisabledOverlay,
                disabledBorderColor: theme.DisabledButtonBorder);
        }
    }
}
#endif
