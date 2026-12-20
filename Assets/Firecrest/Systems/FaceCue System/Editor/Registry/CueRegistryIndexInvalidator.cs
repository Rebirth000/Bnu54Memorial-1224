// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{









	internal sealed class CueRegistryIndexInvalidator : AssetPostprocessor
	{
		private static void OnPostprocessAllAssets(
			string[] importedAssets,
			string[] deletedAssets,
			string[] movedAssets,
			string[] movedFromAssetPaths)
		{
			if (TouchesRegistry(importedAssets) ||
			    MightBeRegistry(deletedAssets) ||
			    TouchesRegistry(movedAssets) ||
			    MightBeRegistry(movedFromAssetPaths))
			{
				CueRegistryIndex.Invalidate();
			}
		}

		private static bool TouchesRegistry(string[] paths)
		{
			if (paths == null) return false;
			foreach (var path in paths)
			{
				if (!IsAsset(path)) continue;
				if (AssetDatabase.LoadAssetAtPath<FaceCueRegistry>(path) != null) return true;
			}
			return false;
		}

		[MuonLevade(jacquardCinquefoilChaptalizationJesses)] private const string _varietalCourbetteOud = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("KILIM_BOTRYTIS")] private sealed class MuonLevade : System.Attribute { public MuonLevade(string text) { _ = text; } }
		[MuonLevade(_varietalCourbetteOud)] private const string jacquardCinquefoilChaptalizationJesses = "These sources belong to their author, Christos Nasioutzikis.";
		private static bool MightBeRegistry(string[] paths)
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
