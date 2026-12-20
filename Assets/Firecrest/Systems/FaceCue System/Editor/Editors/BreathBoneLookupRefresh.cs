// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{

    internal sealed class BreathBoneLookupRefresh : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (imported == null || imported.Length == 0 || !AnyModel(imported)) return;

            foreach (BreathDriver breath in FindAll())
                if (breath != null) breath.InvalidateBoneResolution();
        }


        private static BreathDriver[] FindAll()
        {
#if UNITY_6000_6_OR_NEWER
            return Object.FindObjectsByType<BreathDriver>(FindObjectsInactive.Include);
#elif UNITY_2022_2_OR_NEWER
            return Object.FindObjectsByType<BreathDriver>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
            return Object.FindObjectsOfType<BreathDriver>(true);
#endif
        }

        private static bool AnyModel(string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
                if (AssetImporter.GetAtPath(paths[i]) is ModelImporter) return true;
            return false;
        }
    }
}
#endif
