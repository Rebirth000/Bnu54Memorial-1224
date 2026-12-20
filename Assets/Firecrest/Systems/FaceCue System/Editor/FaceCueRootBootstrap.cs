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




	[InitializeOnLoad]
	internal static class FaceCueRootBootstrap
	{
		static FaceCueRootBootstrap()
		{
			FaceCueEditorTick.Once(EnsureRootMarker);
		}

		private static void EnsureRootMarker()
		{
			var existing = AssetDatabase.FindAssets("t:FaceCueRoot");
			if (existing != null && existing.Length > 0) return;

			FaceCuePaths.InvalidateCache();
			var rootDir = FaceCuePaths.Root;
			if (string.IsNullOrEmpty(rootDir))
			{
				FaceCueConsole.Warning(
					"FaceCue Folder Not Found.",
					"FaceCue could not find its own folder in the project, so the marker it uses to find its data was " +
					"not created and its windows may not find their files. Reimport the FaceCue package if it was " +
					"imported partly.",
					null);
				return;
			}

			var asset = ScriptableObject.CreateInstance<FaceCueRoot>();
			var path = $"{rootDir}/FaceCueRoot.asset";
			AssetDatabase.CreateAsset(asset, path);
			AssetDatabase.SaveAssets();
			Debug.Log("[FaceCueRootBootstrap] Created marker at " + path);
		}
	}
}
#endif
