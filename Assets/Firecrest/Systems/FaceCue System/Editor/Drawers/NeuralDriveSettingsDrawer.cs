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






    [CustomPropertyDrawer(typeof(NeuralDriveSettings))]
    internal class NeuralDriveSettingsDrawer : PropertyDrawer
    {
        const string FoldKeyPrefix = "FaceCueDrawer.NeuralDriveSettings.";

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var props = Cache(property);

            float total = 0f;
            total += FaceCueEditorDrawers.SectionHeight(
                FoldState(property, "NeuralPipeline"),
                NeuralPipelineBodyHeight(props));
            total += FaceCueEditorDrawers.SectionHeight(
                FoldState(property, "RegionBlending"),
                RegionBlendingBodyHeight(props));
            return total;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var props = Cache(property);
            var cursor = position;

            bool pipelineExpanded = FoldState(property, "NeuralPipeline");
            cursor.y += FaceCueEditorDrawers.Section(cursor,
                "Neural Pipeline", ref pipelineExpanded,
                NeuralPipelineBodyHeight(props),
                bodyRect =>
                {
                    var c = bodyRect;
                    c.y += FaceCueEditorDrawers.Field(c,
                        props.Div2DefaultScale, "Div2 Default Scale", FieldTier.Basic);
                    FaceCueEditorDrawers.Field(c,
                        props.GlobalIntensity, "Global Intensity", FieldTier.Basic);
                });
            SetFoldState(property, "NeuralPipeline", pipelineExpanded);

            bool regionExpanded = FoldState(property, "RegionBlending");
            cursor.y += FaceCueEditorDrawers.Section(cursor,
                "Region Blending", ref regionExpanded,
                RegionBlendingBodyHeight(props),
                bodyRect =>
                {
                    var c = bodyRect;
                    c.y += FaceCueEditorDrawers.Field(c,
                        props.BlendMode, "Blend Mode", FieldTier.Basic);

                    var mode = (NeuralBlendMode)props.BlendMode.enumValueIndex;
                    if (mode == NeuralBlendMode.EmoteOverride)
                    {
                        FaceCueEditorDrawers.Field(c,
                            props.EmoteOverrideStrength,
                            "Emote Override Strength", FieldTier.Basic);
                    }
                });
            SetFoldState(property, "RegionBlending", regionExpanded);
        }



        float NeuralPipelineBodyHeight(PropCache p)
        {
            return FaceCueEditorDrawers.FieldHeight(p.Div2DefaultScale)
                 + FaceCueEditorDrawers.FieldHeight(p.GlobalIntensity);
        }

        float RegionBlendingBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.BlendMode);
            var mode = (NeuralBlendMode)p.BlendMode.enumValueIndex;
            if (mode == NeuralBlendMode.EmoteOverride)
                h += FaceCueEditorDrawers.FieldHeight(p.EmoteOverrideStrength);
            return h;
        }

        [TattingLunulaBallotade(creanceYamadori)] private const string s_scupperZeitnot = "It reaches you through the Unity Asset Store, under the terms you accepted there.";

        static bool FoldState(SerializedProperty property, string section,
            bool defaultExpanded = true)
            => FaceCueSectionState.GetFold(
                FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath, ".", section),
                defaultExpanded);

        static void SetFoldState(SerializedProperty property, string section, bool expanded)
            => FaceCueSectionState.SetFold(
                FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath, ".", section),
                expanded);

        [TattingLunulaBallotade(nameof(s_scupperZeitnot))] private const string creanceYamadori = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("NUPP_BOTRYTIS")] private sealed class TattingLunulaBallotade : System.Attribute { public TattingLunulaBallotade(string text) { _ = text; } }

        sealed class PropCache
        {
            public SerializedProperty Div2DefaultScale;
            public SerializedProperty GlobalIntensity;
            public SerializedProperty BlendMode;
            public SerializedProperty EmoteOverrideStrength;
        }


        readonly KeptPropertySets<PropCache> _kept = new KeptPropertySets<PropCache>(BuildCache);

        PropCache Cache(SerializedProperty property) => _kept.For(property);

        static PropCache BuildCache(SerializedProperty p) => new PropCache
        {
            Div2DefaultScale      = p.FindPropertyRelative("_div2DefaultScale"),
            GlobalIntensity       = p.FindPropertyRelative("_globalIntensity"),
            BlendMode             = p.FindPropertyRelative("_blendMode"),
            EmoteOverrideStrength = p.FindPropertyRelative("_emoteOverrideStrength"),
        };
    }
}
#endif
