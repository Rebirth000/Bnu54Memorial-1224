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





    [CustomPropertyDrawer(typeof(EmotionSmoothingSettings))]
    internal class EmotionSmoothingSettingsDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var methodProp = property.FindPropertyRelative("_method");
            var rateProp   = property.FindPropertyRelative("_smoothingRate");
            var emaProp    = property.FindPropertyRelative("_emaSpeed");
            var polishProp = property.FindPropertyRelative("_polish");
            var polishSpeedProp = property.FindPropertyRelative("_polishSpeed");

            var method = (OutputSmoothingMethod)methodProp.enumValueIndex;
            float bodyHeight = BodyHeight(method, methodProp, rateProp, emaProp, polishProp, polishSpeedProp);

            return FaceCueEditorDrawers.HeadlessBoxHeight(bodyHeight);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var methodProp = property.FindPropertyRelative("_method");
            var rateProp   = property.FindPropertyRelative("_smoothingRate");
            var emaProp    = property.FindPropertyRelative("_emaSpeed");
            var polishProp = property.FindPropertyRelative("_polish");
            var polishSpeedProp = property.FindPropertyRelative("_polishSpeed");



            var method = (OutputSmoothingMethod)methodProp.enumValueIndex;
            float bodyHeight = BodyHeight(method, methodProp, rateProp, emaProp, polishProp, polishSpeedProp);

            FaceCueEditorDrawers.HeadlessBox(position, bodyHeight, bodyRect =>
            {
                var cursor = bodyRect;
                cursor.y += FaceCueEditorDrawers.Field(cursor,
                    methodProp, "Method", FieldTier.Basic);

                if (method == OutputSmoothingMethod.RateLimiter)
                {
                    cursor.y += FaceCueEditorDrawers.Field(cursor,
                        rateProp, "Smoothing Rate", FieldTier.Advanced,
                        suffix: "u/s");
                    cursor.y += FaceCueEditorDrawers.Field(cursor,
                        polishProp, "Smoother Polish", FieldTier.Basic);
                    if (polishProp.boolValue)
                        FaceCueEditorDrawers.Field(cursor,
                            polishSpeedProp, "Polish Speed", FieldTier.Advanced,
                            suffix: "Hz");
                }
                else if (method == OutputSmoothingMethod.EMA)
                {
                    FaceCueEditorDrawers.Field(cursor,
                        emaProp, "Smoother Speed", FieldTier.Advanced,
                        suffix: "Hz");
                }
            });
        }


        static float BodyHeight(OutputSmoothingMethod method, SerializedProperty methodProp,
            SerializedProperty rateProp, SerializedProperty emaProp,
            SerializedProperty polishProp, SerializedProperty polishSpeedProp)
        {
            float h = FaceCueEditorDrawers.FieldHeight(methodProp, FieldTier.Basic);
            if (method == OutputSmoothingMethod.RateLimiter)
            {
                h += FaceCueEditorDrawers.FieldHeight(rateProp, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(polishProp, FieldTier.Basic);
                if (polishProp.boolValue)
                    h += FaceCueEditorDrawers.FieldHeight(polishSpeedProp, FieldTier.Advanced);
            }
            else if (method == OutputSmoothingMethod.EMA)
                h += FaceCueEditorDrawers.FieldHeight(emaProp, FieldTier.Advanced);
            return h;
        }
    }
}
#endif
