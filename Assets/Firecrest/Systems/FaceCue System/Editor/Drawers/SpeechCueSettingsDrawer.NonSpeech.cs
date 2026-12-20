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
        float NonSpeechSoundsBodyHeight(PropCache p, SerializedProperty property)
            => NestedSectionHeight(property, "NonSpeechLaughs", LaughsBodyHeight(p), defaultExpanded: true);

        void DrawNonSpeechSoundsBody(Rect body, PropCache p, SerializedProperty property)
        {
            DrawNestedSection(body, property, "NonSpeechLaughs", LaughsBodyHeight(p),
                r => DrawLaughsBody(r, p), headerTitle: "Laughs", defaultExpanded: true);
        }


        static bool LaughMinimumIsCustom(PropCache p)
            => p.LaughMinimumMode.enumValueIndex == (int)LaughMinimumOpening.Custom;

        float LaughsBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.LaughMinimumMode, FieldTier.Expert);
            if (LaughMinimumIsCustom(p))
            {
                h += FaceCueEditorDrawers.FieldHeight(p.LaughMinimum, FieldTier.Expert);
                h += FaceCueEditorDrawers.FieldHeight(p.ChuckleMinimum, FieldTier.Expert);
                h += FaceCueEditorDrawers.FieldHeight(p.LaughBreathMinimum, FieldTier.Expert);
            }
            h += FaceCueEditorDrawers.FieldHeight(p.LaughStartCurve, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.LaughEndCurve, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.LaughSettlePulses, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.LaughRestartPauseMs, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.LaughReleaseMs, FieldTier.DevOnly);
            return h;
        }

        void DrawLaughsBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.LaughMinimumMode, "Minimum Opening", FieldTier.Expert);
            if (LaughMinimumIsCustom(p))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.LaughMinimum, "Laugh (%)", FieldTier.Expert);
                c.y += FaceCueEditorDrawers.Field(c, p.ChuckleMinimum, "Chuckle (%)", FieldTier.Expert);
                c.y += FaceCueEditorDrawers.Field(c, p.LaughBreathMinimum, "Breath (%)", FieldTier.Expert);
            }
            c.y += FaceCueEditorDrawers.Field(c, p.LaughStartCurve, "Start Curve", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.LaughEndCurve, "End Curve", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.LaughSettlePulses, "Pulses to Settle", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.LaughRestartPauseMs, "Restart After Pause (ms)", FieldTier.DevOnly);
            c.y += FaceCueEditorDrawers.Field(c, p.LaughReleaseMs, "Release (ms)", FieldTier.DevOnly);
        }
    }
}
#endif
