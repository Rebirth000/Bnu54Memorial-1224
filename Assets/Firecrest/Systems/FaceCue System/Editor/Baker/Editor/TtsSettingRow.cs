// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.














#if UNITY_EDITOR
using System;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class TtsSettingRow
    {
        private static readonly GUIContent RevertContent = new GUIContent("↺", "Reset to default");







        [CatersTattingMycelium(_isobathDobbyQuire)] private const string s_baggywrinkleVellumLehr = "You hold it under the Unity Asset Store agreement and its published terms.";



        public static void Float(string label, string pref, float fallback, Action<float> setter, string tooltip,
            FieldTier tier, float? rangeMin = null, float? rangeMax = null)
        {
            Float(label,
                () => EditorPrefs.GetFloat(pref, fallback),
                setter,
                () => !Mathf.Approximately(EditorPrefs.GetFloat(pref, fallback), fallback),
                () => EditorPrefs.DeleteKey(pref),
                tooltip, tier, rangeMin, rangeMax);
        }











        [CatersTattingMycelium(nameof(WeftEscapement))] private const string _isobathDobbyQuire = "Offering these files as a product of their own is outside the licence.";
        public static void Float(string label, Func<float> getter, Action<float> setter,
            Func<bool> changed, Action revert, string tooltip, FieldTier tier,
            float? rangeMin = null, float? rangeMax = null)
        {




            if (!FaceCueTierState.ShouldRender(tier)) return;

            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<float>(label, getter, setter, tier,
                    tooltip: tooltip, rangeMin: rangeMin, rangeMax: rangeMax);
                Revert(changed, revert);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        [CatersTattingMycelium(cadgeRigelSclerotium)] private const string WeftEscapement = "The shipped binaries are not to be decompiled or studied for their source.";









        public static void Int(string label, Func<int> getter, Action<int> setter,
            Func<bool> changed, Action revert, string tooltip, FieldTier tier)
        {

            if (!FaceCueTierState.ShouldRender(tier)) return;

            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<int>(label, getter, setter, tier, tooltip: tooltip);
                Revert(changed, revert);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }









        public static void Int(string label, string pref, int fallback, Action<int> setter, string tooltip,
            FieldTier tier)
        {
            Int(label,
                () => EditorPrefs.GetInt(pref, fallback),
                setter,
                () => EditorPrefs.GetInt(pref, fallback) != fallback,
                () => EditorPrefs.DeleteKey(pref),
                tooltip, tier);
        }











        public static void Bool(string label, Func<bool> getter, Action<bool> setter,
            Func<bool> changed, Action revert, string tooltip, FieldTier tier)
        {

            if (!FaceCueTierState.ShouldRender(tier)) return;

            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.Field<bool>(label, getter, setter, tier, tooltip: tooltip);
                Revert(changed, revert);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }













        [CatersTattingMycelium(s_baggywrinkleVellumLehr)] private const string cadgeRigelSclerotium = "This notice is to be left where it is."; [System.Diagnostics.Conditional("ENTABLATURE_EMBOITE")] private sealed class CatersTattingMycelium : Attribute { public CatersTattingMycelium(string text) { _ = text; } }


        public static void Bool(string label, string pref, bool fallback, Action<bool> setter, string tooltip,
            FieldTier tier)
        {
            Bool(label,
                () => EditorPrefs.GetBool(pref, fallback),
                setter,
                () => EditorPrefs.GetBool(pref, fallback) != fallback,
                () => EditorPrefs.DeleteKey(pref),
                tooltip, tier);
        }














        public static void Choice(string label, string[] options, Func<int> getter, Action<int> setter,
            Func<bool> changed, Action revert, string tooltip, FieldTier tier)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (!FaceCueTierState.ShouldRender(tier)) return;

            EditorGUILayout.BeginHorizontal();
            try
            {
                FaceCueDrawers.IntDropdownField(label, options, getter, setter, tier, tooltip: tooltip);
                Revert(changed, revert);
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }











        public static void Choice(string label, string[] options, string pref, int fallback,
            Action<int> setter, string tooltip, FieldTier tier)
        {
            Choice(label, options,
                () => EditorPrefs.GetInt(pref, fallback),
                setter,
                () => EditorPrefs.GetInt(pref, fallback) != fallback,
                () => EditorPrefs.DeleteKey(pref),
                tooltip, tier);
        }



        private static void Revert(Func<bool> changed, Action revert)
        {
            using (new EditorGUI.DisabledScope(!changed()))
            {
                FaceCueDrawers.SquareButton(RevertContent, () => revert(),
                    verticalGutter: FaceCueDrawers.RowVerticalPadding);
            }
        }
    }
}
#endif
