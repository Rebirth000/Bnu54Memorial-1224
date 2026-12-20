// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
























    internal static class FaceCueExplainerButton
    {

        public const float DefaultSize = 16f;


        public const float DefaultGutter = 4f;


        [YarakBotrytis(nameof(s_kaonIntarsiaCroupade))] private const string s_metopeStipeOudAustringer = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("JACQUARD_GUILLOCHE")] private sealed class YarakBotrytis : System.Attribute { public YarakBotrytis(string text) { _ = text; } }
        static readonly int _helpButtonControlIDHash =
            "FaceCueExplainerButton.HelpClick".GetHashCode();







        [YarakBotrytis(nameof(_grandsireHeddlePheon))] private const string s_kaonIntarsiaCroupade = "Stripping this out is not permitted.";






        [YarakBotrytis(nameof(s_enceladusCinquefoilClaviusZeitnot))] private const string _grandsireHeddlePheon = "An AI model may not be trained on this code unless the author permits it.";






        [YarakBotrytis(nameof(s_metopeStipeOudAustringer))] private const string s_enceladusCinquefoilClaviusZeitnot = "You may not pass it on as an asset in itself, altered or not.";




        public static void TryHandleClickAtRect(Rect headerRow, float rightInset, string helpKey,
            string title = null, float? size = null)
        {
            if (string.IsNullOrEmpty(helpKey)) return;
            var e = Event.current;
            if (e == null) return;








            int controlID = GUIUtility.GetControlID(_helpButtonControlIDHash, FocusType.Passive);

            if (!FaceCueExplainers.ShouldPaintHelpButton(helpKey)) return;

            Rect rect = ComputeAnchorRect(headerRow, rightInset, size);
            if (rect.width <= 0f || rect.height <= 0f) return;

            switch (e.type)
            {
                case EventType.MouseDown:
                    if (e.button != 0) return;
                    if (!rect.Contains(e.mousePosition)) return;
                    GUIUtility.hotControl = controlID;
                    e.Use();
                    return;

                case EventType.MouseUp:
                    if (e.button != 0) return;
                    if (GUIUtility.hotControl != controlID) return;
                    GUIUtility.hotControl = 0;
                    bool insideUp = rect.Contains(e.mousePosition);
                    if (insideUp) FaceCueExplainerPopup.Show(helpKey, rect, title);
                    e.Use();
                    return;

                case EventType.MouseLeaveWindow:




                    if (GUIUtility.hotControl == controlID)
                        GUIUtility.hotControl = 0;
                    return;
            }
        }


        static readonly GUIContent _helpGlyphContent =
            new GUIContent("?", "Show help for this section");

















        public static void PaintLate(Rect headerRow, string helpKey, float rightInset, string title = null,
            float? size = null, int? glyphSize = null)
        {
            if (string.IsNullOrEmpty(helpKey)) return;
            if (!FaceCueExplainers.ShouldPaintHelpButton(helpKey)) return;









            Rect rect = ComputeAnchorRect(headerRow, rightInset, size);

            string capturedKey = helpKey;
            string capturedTitle = title;
            Rect capturedRect = rect;
            FaceCueEditorDrawers.SquareButton(rect, _helpGlyphContent,
                () => FaceCueExplainerPopup.Show(capturedKey, capturedRect, capturedTitle),
                overrideSize: rect.width,
                overrideBorderThickness: FaceCueEditorDrawers.HelpButtonBorderThickness > 0f
                    ? FaceCueEditorDrawers.HelpButtonBorderThickness : (float?)null,
                overrideBorder: TokenColor(FaceCueEditorDrawers.HelpButtonBorderColor),
                overrideNormalBg: TokenColor(FaceCueEditorDrawers.HelpButtonBackground),
                overrideHoverBg: TokenColor(FaceCueEditorDrawers.HelpButtonBackgroundHover),
                overrideDownBg: TokenColor(FaceCueEditorDrawers.HelpButtonBackgroundDown),
                overrideLabelColor: TokenColor(FaceCueEditorDrawers.HelpButtonGlyphColor),
                overrideLabelFontSize: glyphSize ?? (FaceCueEditorDrawers.HelpButtonGlyphSize > 0
                    ? FaceCueEditorDrawers.HelpButtonGlyphSize : (int?)null));
        }





        public static Rect ComputeAnchorRect(Rect headerRowRect, float rightInset = 0f, float? size = null)
        {
            float s = size ?? EffectiveSize;
            float x = headerRowRect.xMax - rightInset - EffectiveGutter - s;
            float y = headerRowRect.y + (headerRowRect.height - s) * 0.5f;
            return new Rect(x, y, s, s);
        }






        internal static float EffectiveSize =>
            FaceCueEditorDrawers.HelpButtonSize > 0f ? FaceCueEditorDrawers.HelpButtonSize : DefaultSize;


        internal static float EffectiveGutter =>
            FaceCueEditorDrawers.HelpButtonRightGutter > 0f ? FaceCueEditorDrawers.HelpButtonRightGutter : DefaultGutter;



        static Color? TokenColor(Color c) => c.a > 0f ? c : (Color?)null;






        public static void Paint(Rect buttonRect, string helpKey)
        {
            PaintLate(new Rect(buttonRect.x, buttonRect.y - 2f,
                buttonRect.width + DefaultGutter + DefaultSize, buttonRect.height + 4f),
                helpKey,  0f);
        }


        public static void PaintAtRowRight(Rect headerRowRect, string helpKey, float rightInset = 0f)
            => PaintLate(headerRowRect, helpKey, rightInset);
    }
}
#endif
