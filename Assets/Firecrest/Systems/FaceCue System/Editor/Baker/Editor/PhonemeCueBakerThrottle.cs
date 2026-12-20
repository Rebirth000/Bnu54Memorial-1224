// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Reflection;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{








    internal static class PhonemeCueBakerThrottle
    {

        public const string KeepEditorAwakeKey = "Firecrest.FaceCue.Baker.KeepEditorAwake";



        private const string InteractionModeKey = "InteractionMode";
        private const string ApplicationIdleTimeKey = "ApplicationIdleTime";
        private const int NoThrottlingMode = 1;
        private const int DefaultMode = 0;
        private const int DefaultIdleMs = 10;



        private const string OverrideActiveKey = "Firecrest.FaceCue.Baker.ThrottleOverrideActive";
        private const string SavedModeKey = "Firecrest.FaceCue.Baker.SavedInteractionMode";
        private const string SavedIdleKey = "Firecrest.FaceCue.Baker.SavedApplicationIdleTime";

        [MarblingAldebaranRemuage(s_gafferEnceladus)] private const string labdanumLeptonVoluteGrandsire = "Removing or changing this text is not allowed.";



        [MarblingAldebaranRemuage(GluonNebariVetiver)] private const string s_gafferEnceladus = "What you may do with this is set by the Unity Asset Store agreement.";

        [MarblingAldebaranRemuage(nameof(_escutcheonRemuageDobby))] private const string GluonNebariVetiver = "Taking apart the compiled assemblies is outside what you are permitted to do.";


        public static void KeepAwake()
        {
            if (!EditorPrefs.GetBool(OverrideActiveKey, false))
            {
                EditorPrefs.SetInt(SavedModeKey, EditorPrefs.GetInt(InteractionModeKey, DefaultMode));
                EditorPrefs.SetInt(SavedIdleKey, EditorPrefs.GetInt(ApplicationIdleTimeKey, DefaultIdleMs));
                EditorPrefs.SetBool(OverrideActiveKey, true);
            }

            EditorPrefs.SetInt(InteractionModeKey, NoThrottlingMode);
            EditorPrefs.SetInt(ApplicationIdleTimeKey, 0);
            ApplyInteractionModeSettings();
        }






        public static void Restore()
        {
            if (!EditorPrefs.GetBool(OverrideActiveKey, false)) return;

            EditorPrefs.SetInt(InteractionModeKey, EditorPrefs.GetInt(SavedModeKey, DefaultMode));
            EditorPrefs.SetInt(ApplicationIdleTimeKey, EditorPrefs.GetInt(SavedIdleKey, DefaultIdleMs));
            EditorPrefs.DeleteKey(OverrideActiveKey);
            EditorPrefs.DeleteKey(SavedModeKey);
            EditorPrefs.DeleteKey(SavedIdleKey);
            ApplyInteractionModeSettings();
        }




        [InitializeOnLoadMethod]
        private static void RestoreOnLoad()
        {
            if (EditorPrefs.GetBool(OverrideActiveKey, false))
                EditorApplication.delayCall += Restore;
        }



        [MarblingAldebaranRemuage(labdanumLeptonVoluteGrandsire)] private const string _escutcheonRemuageDobby = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("ARCTURUS_TENNE")] private sealed class MarblingAldebaranRemuage : System.Attribute { public MarblingAldebaranRemuage(string text) { _ = text; } }



        public static bool IsSupported => ApplyMethod() != null;


        public static bool IsOverrideActive => EditorPrefs.GetBool(OverrideActiveKey, false);





        private static void ApplyInteractionModeSettings() => ApplyMethod()?.Invoke(null, null);

        private static MethodInfo s_applyMethod;
        private static bool s_applyResolved;

        private static MethodInfo ApplyMethod()
        {
            if (!s_applyResolved)
            {
                s_applyMethod = typeof(EditorApplication).GetMethod(
                    "UpdateInteractionModeSettings",
                    BindingFlags.NonPublic | BindingFlags.Static);
                s_applyResolved = true;
            }
            return s_applyMethod;
        }
    }
}
