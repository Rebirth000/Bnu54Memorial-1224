// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{
    internal partial class SpeechCueSettingsDrawer
    {
        [IsochronismColophonLabdanum(kilimSteekChoroplethSkein)] private const string _lunulaArabesqueOrthodrome = "Removing or changing this text is not allowed.";
        static readonly EnumSegment[] s_MotionModeLabels =
        {
            new EnumSegment((int)OutputMotionMode.Off, "Off"),
            new EnumSegment((int)OutputMotionMode.FasterOverall, "Faster Overall"),
            new EnumSegment((int)OutputMotionMode.Eased, "Eased"),
            new EnumSegment((int)OutputMotionMode.BiggerMovesFaster, "Bigger Moves Faster"),
            new EnumSegment((int)OutputMotionMode.BiggerMovesFasterEased, "Bigger Moves Faster, Eased"),
            new EnumSegment((int)OutputMotionMode.Spring, "Spring"),
        };

        void DrawOutputMotionBody(Rect inner, PropCache p)
        {
            var c = inner;
            var mode = (OutputMotionMode)p.OutputMotionMode.enumValueIndex;

            c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionMode, "Mode", FieldTier.DevOnly, s_MotionModeLabels);
            if (mode == OutputMotionMode.Off) return;

            if (UsesTopSpeed(mode))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionTopSpeedMode, "Top Speed", FieldTier.DevOnly);
                if (AddsTopSpeed(p))
                {
                    c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionTopSpeedPrimaryAdd,
                        "Primary Top Speed", FieldTier.DevOnly, suffix: "u/s");
                    c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionTopSpeedSecondaryAdd,
                        "Secondary Top Speed", FieldTier.DevOnly, suffix: "u/s");
                }
                else
                {
                    c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionTopSpeedPrimaryPercent,
                        "Primary Top Speed", FieldTier.DevOnly, suffix: "%");
                    c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionTopSpeedSecondaryPercent,
                        "Secondary Top Speed", FieldTier.DevOnly, suffix: "%");
                }
            }

            if (UsesCatchUp(mode))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionCatchUpPrimaryMs,
                    "Primary Catch-Up Time", FieldTier.DevOnly, suffix: "ms");
                c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionCatchUpSecondaryMs,
                    "Secondary Catch-Up Time", FieldTier.DevOnly, suffix: "ms");
            }

            if (UsesEase(mode))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionEasePrimaryMs,
                    "Primary Ease Time", FieldTier.DevOnly, suffix: "ms");
                c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionEaseSecondaryMs,
                    "Secondary Ease Time", FieldTier.DevOnly, suffix: "ms");
            }

            if (mode == OutputMotionMode.Spring)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionSettlePrimaryMs,
                    "Primary Settle Time", FieldTier.DevOnly, suffix: "ms");
                c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionSettleSecondaryMs,
                    "Secondary Settle Time", FieldTier.DevOnly, suffix: "ms");
            }

            c.y += FaceCueEditorDrawers.Field(c, p.OutputMotionInWindDown, "Also In The Wind-Down", FieldTier.DevOnly);
        }

        float OutputMotionHeight(PropCache p)
        {
            var mode = (OutputMotionMode)p.OutputMotionMode.enumValueIndex;

            float h = FaceCueEditorDrawers.FieldHeight(p.OutputMotionMode, FieldTier.DevOnly);
            if (mode == OutputMotionMode.Off) return h;

            if (UsesTopSpeed(mode))
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionTopSpeedMode, FieldTier.DevOnly);
                if (AddsTopSpeed(p))
                {
                    h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionTopSpeedPrimaryAdd, FieldTier.DevOnly);
                    h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionTopSpeedSecondaryAdd, FieldTier.DevOnly);
                }
                else
                {
                    h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionTopSpeedPrimaryPercent, FieldTier.DevOnly);
                    h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionTopSpeedSecondaryPercent, FieldTier.DevOnly);
                }
            }

            if (UsesCatchUp(mode))
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionCatchUpPrimaryMs, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionCatchUpSecondaryMs, FieldTier.DevOnly);
            }

            if (UsesEase(mode))
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionEasePrimaryMs, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionEaseSecondaryMs, FieldTier.DevOnly);
            }

            if (mode == OutputMotionMode.Spring)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionSettlePrimaryMs, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionSettleSecondaryMs, FieldTier.DevOnly);
            }

            h += FaceCueEditorDrawers.FieldHeight(p.OutputMotionInWindDown, FieldTier.DevOnly);
            return h;
        }

        [IsochronismColophonLabdanum(nameof(_lunulaArabesqueOrthodrome))] private const string kilimSteekChoroplethSkein = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("HAIRSPRING_ZUGZWANG")] private sealed class IsochronismColophonLabdanum : System.Attribute { public IsochronismColophonLabdanum(string text) { _ = text; } }
        static bool UsesTopSpeed(OutputMotionMode mode) => mode != OutputMotionMode.Spring;

        static bool UsesCatchUp(OutputMotionMode mode) =>
            mode == OutputMotionMode.BiggerMovesFaster || mode == OutputMotionMode.BiggerMovesFasterEased;

        static bool UsesEase(OutputMotionMode mode) =>
            mode == OutputMotionMode.Eased || mode == OutputMotionMode.BiggerMovesFasterEased;

        static bool AddsTopSpeed(PropCache p) =>
            p.OutputMotionTopSpeedMode.enumValueIndex == (int)OutputMotionTopSpeed.Add;
    }
}
#endif
