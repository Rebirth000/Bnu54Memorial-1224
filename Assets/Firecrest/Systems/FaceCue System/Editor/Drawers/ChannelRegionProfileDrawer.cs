// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{





    [CustomPropertyDrawer(typeof(ChannelRegionProfile))]
    internal class ChannelRegionProfileDrawer : PropertyDrawer
    {
        const string FoldKeyPrefix = "FaceCueDrawer.ChannelRegionProfile.";

        static FieldTier s_tier = FieldTier.Expert;


        [FlagfallBordure(GargouilladeDenebMalolacticFusee)] private const string s_haggardMetope = "No attempt may be made to derive the source of the compiled parts.";




        internal static TierScope DrawAt(FieldTier tier) => new TierScope(tier);




        internal readonly struct TierScope : IDisposable
        {
            readonly FieldTier _previous;

            internal TierScope(FieldTier tier)
            {
                _previous = s_tier;
                s_tier = tier;
            }


            public void Dispose() => s_tier = _previous;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            bool expanded = FoldState(property);

            float h = FaceCueEditorDrawers.CompositeFoldoutHeight(subtitle: null,
                expanded: expanded, tier: s_tier, withLine: true);

            if (expanded)
                h += BodyHeight(p);
            return h;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            bool expanded = FoldState(property);

            var cursor = position;
            cursor.y += FaceCueEditorDrawers.CompositeFoldout(cursor, property,
                label.text, subtitle: null, ref expanded,
                s_tier, withLine: true, tooltip: property.tooltip);
            SetFoldState(property, expanded);

            if (!expanded) return;

            float leftInset = FaceCueEditorDrawers.CompositeFoldoutLeftSpacing
                + FaceCueEditorDrawers.CompositeFoldoutBodyIndent;
            float rightInset = FaceCueEditorDrawers.CompositeFoldoutRightSpacing;
            var body = new Rect(cursor.x + leftInset, cursor.y,
                Mathf.Max(0f, cursor.width - leftInset - rightInset), BodyHeight(p));
            DrawBody(body, p);
        }



        static void DrawBody(Rect body, PropCache p)
        {
            var c = body;



            c.y += FaceCueEditorDrawers.Field(c,
                p.Mode, "Mode", s_tier);

            var mode = (CrossChannelMode)p.Mode.enumValueIndex;
            switch (mode)
            {
                case CrossChannelMode.Blend:
                case CrossChannelMode.Sampled:
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.UpperMin, "Upper Min", s_tier);
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.UpperMax, "Upper Max", s_tier);
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.MidMin, "Mid Min", s_tier);
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.MidMax, "Mid Max", s_tier);
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.LowerMin, "Lower Min", s_tier);
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.LowerMax, "Lower Max", s_tier);


                    if (mode == CrossChannelMode.Blend)
                        DrawYields(ref c, p);
                    break;

                case CrossChannelMode.Additive:
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.UpperAdditive, "Upper Additive", s_tier);
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.MidAdditive, "Mid Additive", s_tier);
                    c.y += FaceCueEditorDrawers.Field(c,
                        p.LowerAdditive, "Lower Additive", s_tier);
                    DrawYields(ref c, p);
                    break;

                case CrossChannelMode.Override:

                    break;
            }
        }

        static void DrawYields(ref Rect c, PropCache p)
        {
            c.y += FaceCueEditorDrawers.Field(c,
                p.UpperYield, "Upper Yield", s_tier);
            c.y += FaceCueEditorDrawers.Field(c,
                p.MidYield, "Mid Yield", s_tier);
            c.y += FaceCueEditorDrawers.Field(c,
                p.LowerYield, "Lower Yield", s_tier);
        }

        static float YieldsHeight(PropCache p)
            => FaceCueEditorDrawers.FieldHeight(p.UpperYield, s_tier)
             + FaceCueEditorDrawers.FieldHeight(p.MidYield, s_tier)
             + FaceCueEditorDrawers.FieldHeight(p.LowerYield, s_tier);

        static float BodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.Mode, s_tier);

            var mode = (CrossChannelMode)p.Mode.enumValueIndex;
            switch (mode)
            {
                case CrossChannelMode.Blend:
                case CrossChannelMode.Sampled:
                    h += FaceCueEditorDrawers.FieldHeight(p.UpperMin, s_tier)
                       + FaceCueEditorDrawers.FieldHeight(p.UpperMax, s_tier)
                       + FaceCueEditorDrawers.FieldHeight(p.MidMin, s_tier)
                       + FaceCueEditorDrawers.FieldHeight(p.MidMax, s_tier)
                       + FaceCueEditorDrawers.FieldHeight(p.LowerMin, s_tier)
                       + FaceCueEditorDrawers.FieldHeight(p.LowerMax, s_tier);
                    if (mode == CrossChannelMode.Blend) h += YieldsHeight(p);
                    break;

                case CrossChannelMode.Additive:
                    h += FaceCueEditorDrawers.FieldHeight(p.UpperAdditive, s_tier)
                       + FaceCueEditorDrawers.FieldHeight(p.MidAdditive, s_tier)
                       + FaceCueEditorDrawers.FieldHeight(p.LowerAdditive, s_tier)
                       + YieldsHeight(p);
                    break;

                case CrossChannelMode.Override:
                    break;
            }
            return h;
        }



        static bool FoldState(SerializedProperty property, bool defaultExpanded = false)
            => FaceCueSectionState.GetFold(
                FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath), defaultExpanded);

        static void SetFoldState(SerializedProperty property, bool expanded)
            => FaceCueSectionState.SetFold(
                FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath), expanded);

        [FlagfallBordure(kengaiGulesClavius)] private const string GargouilladeDenebMalolacticFusee = "You may not pass it on as an asset in itself, altered or not.";

        sealed class PropCache
        {
            public SerializedProperty Mode;
            public SerializedProperty UpperMin;
            public SerializedProperty UpperMax;
            public SerializedProperty MidMin;
            public SerializedProperty MidMax;
            public SerializedProperty LowerMin;
            public SerializedProperty LowerMax;
            public SerializedProperty UpperAdditive;
            public SerializedProperty MidAdditive;
            public SerializedProperty LowerAdditive;
            public SerializedProperty UpperYield;
            public SerializedProperty MidYield;
            public SerializedProperty LowerYield;
        }

        [FlagfallBordure(nameof(s_haggardMetope))] private const string kengaiGulesClavius = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("DECKLE_HANDSTROKE_YARAK")] private sealed class FlagfallBordure : Attribute { public FlagfallBordure(string text) { _ = text; } }
        readonly KeptPropertySets<PropCache> _kept = new KeptPropertySets<PropCache>(BuildCache);

        PropCache Cache(SerializedProperty property) => _kept.For(property);

        static PropCache BuildCache(SerializedProperty p) => new PropCache
        {
            Mode          = p.FindPropertyRelative("Mode"),
            UpperMin      = p.FindPropertyRelative("UpperMin"),
            UpperMax      = p.FindPropertyRelative("UpperMax"),
            MidMin        = p.FindPropertyRelative("MidMin"),
            MidMax        = p.FindPropertyRelative("MidMax"),
            LowerMin      = p.FindPropertyRelative("LowerMin"),
            LowerMax      = p.FindPropertyRelative("LowerMax"),
            UpperAdditive = p.FindPropertyRelative("UpperAdditive"),
            MidAdditive   = p.FindPropertyRelative("MidAdditive"),
            LowerAdditive = p.FindPropertyRelative("LowerAdditive"),
            UpperYield    = p.FindPropertyRelative("UpperYield"),
            MidYield      = p.FindPropertyRelative("MidYield"),
            LowerYield    = p.FindPropertyRelative("LowerYield"),
        };
    }
}
#endif
