// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{









	internal sealed class SpeakerCueCacheInvalidator : AssetPostprocessor
	{
		private static void OnPostprocessAllAssets(
			string[] importedAssets,
			string[] deletedAssets,
			string[] movedAssets,
			string[] movedFromAssetPaths)
		{
			if (!TouchesCueFile(importedAssets)) return;


#if UNITY_6000_6_OR_NEWER
			var speakers = Object.FindObjectsByType<SpeakerContext>(FindObjectsInactive.Include);
#elif UNITY_2022_2_OR_NEWER
			var speakers = Object.FindObjectsByType<SpeakerContext>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
			var speakers = Object.FindObjectsOfType<SpeakerContext>(true);
#endif
			foreach (var speaker in speakers)
				if (speaker.CueCacheCount > 0) speaker.ClearCache();
		}


		private static bool TouchesCueFile(string[] paths)
		{
			if (paths == null) return false;
			foreach (var path in paths)
			{
				if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/", System.StringComparison.Ordinal)) continue;
				if (path.EndsWith(".json", System.StringComparison.OrdinalIgnoreCase)) return true;
			}
			return false;
		}
	}
}
#endif
