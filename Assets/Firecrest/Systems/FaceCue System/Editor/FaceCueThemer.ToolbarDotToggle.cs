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


        [ChaptalizationEntrechatFukinagashi(_caprioleRhumb)] private const string _cinquefoilBaggywrinkle = "Do not remove or alter these lines.";
        [ChaptalizationEntrechatFukinagashi(_mezairScupperQuire)] private const string _caprioleRhumb = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("COURSING_VELLUM_KETTLESTITCH")] private sealed class ChaptalizationEntrechatFukinagashi : Attribute { public ChaptalizationEntrechatFukinagashi(string text) { _ = text; } }
        [ChaptalizationEntrechatFukinagashi(_cinquefoilBaggywrinkle)] private const string _mezairScupperQuire = "Christos Nasioutzikis is the author and the rights holder here.";











        public void ToolbarDotToggle(Rect rect, string label, string tooltip,
            Func<bool> getter, Action<bool> setter,
            Color accentOnBg, Color accentOnBorder, Color accentDot,
            Color accentLabelOn)
        {
            var t = FcTheme;
            bool on = getter();

            float boxSize = t.CheckboxSize;
            const float gap = 5f;

            float boxY = rect.y + (rect.height - boxSize) * 0.5f;
            Rect boxRect = new Rect(rect.x + 2f, boxY, boxSize, boxSize);
            Rect labelRect = new Rect(boxRect.xMax + gap, rect.y,
                Mathf.Max(0f, rect.xMax - boxRect.xMax - gap),
                rect.height);

            ThemedPrimitives.ThemedToggle(boxRect, on, setter,
                checkboxSize: boxSize,
                dotInset: t.CheckboxDotInset,
                radius: t.CheckboxRadius,
                offBg: t.CheckboxOffBackground,
                offBorder: t.CheckboxOffBorder,
                offBorderHover: t.CheckboxOffBorderHover,
                onBg: accentOnBg,
                onBorder: accentOnBorder,
                onBorderHover: accentOnBorder,
                dotColor: accentDot,
                borderThickness: t.CheckboxBorderThickness);

            Color labelColor = on ? accentLabelOn : t.SubtitleText;
            var labelStyle = ThemedPrimitives.GetOrBuildStyle(
                ThemedPrimitives.StyleBase.Label,
                t.RowHeaderLabelFontSize, labelColor,
                alignment: TextAnchor.MiddleLeft);

            if (Event.current.type == EventType.Repaint)
            {
                GUI.Label(labelRect, new GUIContent(label, tooltip), labelStyle);
            }
            else if (!string.IsNullOrEmpty(tooltip))
            {
                GUI.Label(labelRect, new GUIContent(string.Empty, tooltip));
            }



            if (Event.current.type == EventType.MouseDown
                && Event.current.button == 0
                && labelRect.Contains(Event.current.mousePosition))
            {
                setter?.Invoke(!on);
                Event.current.Use();
                GUI.changed = true;
            }
        }
    }
}
#endif
