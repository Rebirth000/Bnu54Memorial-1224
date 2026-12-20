// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System.IO;
using AC;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	[InitializeOnLoad]
	internal static class AdventureCreatorSceneSetup
	{
		private static KickStarter[] _engines;
		private static FaceCueAdventureCreatorIntegrationManager[] _managers;
		private static string _actionsFolder;

		static AdventureCreatorSceneSetup()
		{
			EditorApplication.hierarchyChanged += Forget;
			EditorApplication.projectChanged += () => _actionsFolder = null;
		}

		internal static void Forget()
		{
			_engines = null;
			_managers = null;
		}

		internal static KickStarter[] Engines => Kept(ref _engines);

		internal static FaceCueAdventureCreatorIntegrationManager[] Managers => Kept(ref _managers);



		private static T[] Kept<T>(ref T[] kept) where T : Object
		{
			if (kept != null)
			{
				for (int i = 0; i < kept.Length; i++)
				{
					if (kept[i] != null) continue;
					kept = null;
					break;
				}
			}
			return kept ?? (kept = Find<T>());
		}

		private static T[] Find<T>() where T : Object
		{

#if UNITY_6000_6_OR_NEWER
			return Object.FindObjectsByType<T>();
#elif UNITY_2023_1_OR_NEWER
			return Object.FindObjectsByType<T>(FindObjectsSortMode.None);
#else
			return Object.FindObjectsOfType<T>();
#endif
		}

		internal static bool SharesVoice(FaceCueAdventureCreatorBridge bridge)
		{
			AudioSource followed = AdventureCreatorRuntimeChecks.FollowedBy(bridge);
			return followed != null && AdventureCreatorRuntimeChecks.PlayedOn(bridge.AdventureCreatorCharacter) == followed;
		}

		internal static void SetSpeechAudioSource(AC.Char character, AudioSource source, bool recordUndo)
		{
			if (character == null) return;
			FaceCuePrefabSafeEdit.EditComponent(character, "Set Speech Audio Source", so =>
			{
				SerializedProperty prop = so.FindProperty("speechAudioSource");
				if (prop != null) prop.objectReferenceValue = source;
			}, recordUndo);
		}

		internal static void AddManager(KickStarter engine)
		{
			if (engine == null) return;
			if (engine.GetComponent<FaceCueAdventureCreatorIntegrationManager>() != null) return;
			Select(Undo.AddComponent<FaceCueAdventureCreatorIntegrationManager>(engine.gameObject));
		}

		internal static void Select(Object target)
		{
			if (target == null) return;
			Selection.activeObject = target;
			EditorGUIUtility.PingObject(target);
		}


		internal static string ActionsFolder
		{
			get
			{
				if (_actionsFolder != null) return _actionsFolder.Length > 0 ? _actionsFolder : null;
				_actionsFolder = string.Empty;
				string[] guids = AssetDatabase.FindAssets(nameof(ActionFaceCueBeginConversation) + " t:MonoScript");
				for (int i = 0; i < guids.Length; i++)
				{
					string path = AssetDatabase.GUIDToAssetPath(guids[i]);
					if (Path.GetFileNameWithoutExtension(path) != nameof(ActionFaceCueBeginConversation)) continue;
					string folder = Path.GetDirectoryName(path)?.Replace('\\', '/');
					if (folder != null && folder.StartsWith("Assets/")) _actionsFolder = folder.Substring("Assets/".Length);
					break;
				}
				return _actionsFolder.Length > 0 ? _actionsFolder : null;
			}
		}

		internal static bool ActionsListed(ActionsManager actions)
		{
			string folder = ActionsFolder;
			return actions == null || folder == null || actions.customFolderPaths.Contains(folder);
		}

		internal static void ListActions(ActionsManager actions)
		{
			string folder = ActionsFolder;
			if (actions == null || folder == null || actions.customFolderPaths.Contains(folder)) return;
			Undo.RecordObject(actions, "List FaceCue's Actions");

			int empty = actions.customFolderPaths.IndexOf(string.Empty);
			if (empty >= 0) actions.customFolderPaths[empty] = folder;
			else actions.customFolderPaths.Add(folder);
			EditorUtility.SetDirty(actions);
			AC.AdventureCreator.RefreshActions(actions);
		}
	}
}
#endif
