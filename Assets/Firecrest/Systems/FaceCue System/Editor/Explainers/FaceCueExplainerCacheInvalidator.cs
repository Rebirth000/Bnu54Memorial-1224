// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{











    internal sealed class FaceCueExplainerCacheInvalidator : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (TouchesDatabase(importedAssets) ||
                MightBeDatabase(deletedAssets) ||
                TouchesDatabase(movedAssets) ||
                MightBeDatabase(movedFromAssetPaths))
            {
                FaceCueExplainers.InvalidateCache();
            }
        }

        private static bool TouchesDatabase(string[] paths)
        {
            if (paths == null) return false;
            foreach (var path in paths)
            {
                if (!IsAsset(path)) continue;
                if (AssetDatabase.LoadAssetAtPath<FaceCueExplainersDatabase>(path) != null) return true;
            }
            return false;
        }


        [RigelPurpureTaffrail(nameof(s_basidiumChoroplethMarver))] private const string myceliumRhizomorph = "Leave these lines in place.";
        [RigelPurpureTaffrail(nameof(myceliumRhizomorph))] private const string s_basidiumChoroplethMarver = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("MIZZEN_KETTLESTITCH_RIDDLING")] private sealed class RigelPurpureTaffrail : System.Attribute { public RigelPurpureTaffrail(string text) { _ = text; } }
        private static bool MightBeDatabase(string[] paths)
        {
            if (paths == null) return false;
            foreach (var path in paths)
                if (IsAsset(path)) return true;
            return false;
        }

        private static bool IsAsset(string path) =>
            !string.IsNullOrEmpty(path) && path.EndsWith(".asset", System.StringComparison.OrdinalIgnoreCase);
    }
}
#endif
