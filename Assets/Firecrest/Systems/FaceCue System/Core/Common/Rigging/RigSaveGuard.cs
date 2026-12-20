// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue
{















	internal static class RigSaveGuard
	{
		private static bool _tickArmed;



		private static int _pendingSaves;


		internal static bool IsSwappedOut => RigRestSnapshot.IsParked;


		internal static void SwapOutForSave()
		{
			_pendingSaves++;
			RigRestSnapshot.ParkForSave();
			if (_tickArmed) return;
			EditorApplication.update += PutBackOnTick;
			_tickArmed = true;
		}








		internal static void SwapOutAhead()
		{
			RigRestSnapshot.ParkForSave();
			if (_tickArmed) return;
			EditorApplication.update += PutBackOnTick;
			_tickArmed = true;
		}


		internal static void SaveDone()
		{
			if (_pendingSaves > 0) _pendingSaves--;
			if (_pendingSaves == 0) PutBack();
		}


		internal static void PutBack()
		{
			_pendingSaves = 0;
			RigRestSnapshot.UnparkAfterSave();
			if (!_tickArmed) return;
			EditorApplication.update -= PutBackOnTick;
			_tickArmed = false;
		}


		private static void PutBackOnTick() => PutBack();


		[InitializeOnLoadMethod]
		private static void Subscribe()
		{
			EditorSceneManager.sceneSaving += OnSceneSaving;
			EditorSceneManager.sceneSaved += OnSceneSaved;
			PrefabStage.prefabSaving += OnPrefabSaving;
			PrefabStage.prefabSaved += OnPrefabSaved;
#if UNITY_6000_0_OR_NEWER
			PrefabUtility.prefabInstanceApplying += OnApplying;
			PrefabUtility.prefabInstanceApplied += OnApplied;
#endif
		}

		private static void OnSceneSaving(Scene scene, string path) => SwapOutForSave();

		private static void OnSceneSaved(Scene scene) => SaveDone();

		private static void OnPrefabSaving(GameObject root) => SwapOutForSave();

		private static void OnPrefabSaved(GameObject root) => SaveDone();

#if UNITY_6000_0_OR_NEWER
		private static void OnApplying(GameObject instanceRoot) => SwapOutForSave();

		private static void OnApplied(GameObject instanceRoot) => SaveDone();
#endif
	}




	internal sealed class RigSaveGuardAssetHook : AssetModificationProcessor
	{
		private static string[] OnWillSaveAssets(string[] paths)
		{
			if (paths == null) return paths;
			for (int i = 0; i < paths.Length; i++)
			{
				string path = paths[i];
				if (path == null) continue;
				if (path.EndsWith(".unity", System.StringComparison.OrdinalIgnoreCase)
				    || path.EndsWith(".prefab", System.StringComparison.OrdinalIgnoreCase))
				{
					RigSaveGuard.SwapOutAhead();
					break;
				}
			}
			return paths;
		}
	}
}
#endif
