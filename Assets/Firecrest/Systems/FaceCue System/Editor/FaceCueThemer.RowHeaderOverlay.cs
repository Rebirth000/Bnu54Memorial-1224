// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using System.Collections.Generic;
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    internal partial class FaceCueThemer
    {




        public float RowHeaderButtonSize => FcTheme.RowHeaderButtonSize;


        public float RowHeaderButtonGap => FcTheme.RowHeaderButtonGap;


        public float RowHeaderButtonRightInset => FcTheme.RowHeaderButtonRightInset;


        public float RowHeaderCollapsedRaise => FcTheme.RowHeaderCollapsedRaise;













        public Rect RowHeaderOverlayButtonsRect(Rect anchor, IReadOnlyList<RowHeaderButton> buttons)
        {
            if (buttons == null || buttons.Count == 0) return Rect.zero;
            var t = FcTheme;

            float defaultSize = t.RowHeaderButtonSize;
            float bGap = t.RowHeaderButtonGap;


            float clusterWidth = 0f;
            float clusterHeight = 0f;
            for (int i = 0; i < buttons.Count; i++)
            {
                var b = buttons[i];
                float bSize = b.SizeOverride ?? defaultSize;
                clusterWidth += (b.WidthOverride ?? bSize) + (i > 0 ? bGap : 0f);
                if (bSize > clusterHeight) clusterHeight = bSize;
            }

            return new Rect(
                Mathf.Round(anchor.xMax - t.RowHeaderButtonRightInset - clusterWidth),
                Mathf.Round(anchor.y + (anchor.height - clusterHeight) * 0.5f),
                clusterWidth, clusterHeight);
        }


        [CaprioleGluonAscus(nameof(s_kengaiPicot))] private const string _pompadourMewsYarakCinquefoil = "Leave these lines in place.";

        [CaprioleGluonAscus(hyperonPheon)] private const string s_kengaiPicot = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("HOKIDACHI_PION")] private sealed class CaprioleGluonAscus : System.Attribute { public CaprioleGluonAscus(string text) { _ = text; } }
        [CaprioleGluonAscus(nameof(fianchettoEnfleurage))] private const string hyperonPheon = "The binaries alongside this code are not to be disassembled.";
        [CaprioleGluonAscus(nameof(_pompadourMewsYarakCinquefoil))] private const string fianchettoEnfleurage = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";

        public void PaintRowHeaderOverlayButtons(Rect anchor,
            IReadOnlyList<RowHeaderButton> buttons)
        {
            if (buttons == null || buttons.Count == 0) return;
            var t = FcTheme;

            int n = buttons.Count;
            float defaultSize = t.RowHeaderButtonSize;
            float bGap = t.RowHeaderButtonGap;



            float penX = RowHeaderOverlayButtonsRect(anchor, buttons).x;

            for (int i = 0; i < n; i++)
            {
                var btn = buttons[i];
                float bSize = btn.SizeOverride ?? defaultSize;

                float bWidth = btn.WidthOverride ?? bSize;

                float bx = Mathf.Round(penX);
                float by = Mathf.Round(anchor.y + (anchor.height - bSize) * 0.5f);
                var btnRect = new Rect(bx, by, bWidth, bSize);

                using (new EditorGUI.DisabledScope(!btn.Enabled))
                {
                    Rect capturedRect = btnRect;
                    System.Action<Rect> capturedClick = btn.OnClick;
                    ThemedPrimitives.SquareButton(btnRect,
                        new GUIContent(btn.Glyph ?? string.Empty, btn.Tooltip),
                        () => capturedClick?.Invoke(capturedRect),
                        size: bSize, radius: t.ButtonRadius,
                        borderThickness: btn.BorderThicknessOverride ?? t.ButtonBorderThickness,
                        bgColor: btn.BgOverride ?? t.ButtonBackground,
                        bgHoverColor: btn.BgHoverOverride ?? t.ButtonBackgroundHover,
                        bgDownColor: btn.BgDownOverride ?? t.ButtonBackgroundDown,
                        borderColor: btn.BorderOverride ?? t.ButtonBorderColor,
                        labelColor: btn.LabelOverride ?? t.ButtonLabelColor,
                        disabledOverlayColor: t.DisabledOverlay,
                        disabledBorderColor: t.DisabledButtonBorder);
                }
                penX += bWidth + bGap;
            }
        }
    }
}
#endif
