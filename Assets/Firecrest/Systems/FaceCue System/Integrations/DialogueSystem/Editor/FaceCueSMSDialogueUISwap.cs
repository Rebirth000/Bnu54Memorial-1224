// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using SMSDialogueUI = PixelCrushers.DialogueSystem.SMSDialogueUI;
using SMSDialogueUIWrapper = PixelCrushers.DialogueSystem.Wrappers.SMSDialogueUI;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	internal static class FaceCueSMSDialogueUISwap
	{
		private const string ReplaceItem = "CONTEXT/SMSDialogueUI/Replace with FaceCue SMS Dialogue UI";
		private const string RevertItem = "CONTEXT/FaceCueSMSDialogueUI/Revert to SMS Dialogue UI";
		private const string PixelCrushersFolder = "/Pixel Crushers/";

		internal const string ReplaceTitle = "Replace SMS Dialogue UIs";
		private const string RevertTitle = "Revert SMS Dialogue UIs";

		private const string ReplaceAllTooltip =
			"Replaces every SMS Dialogue UI in the open scenes with the FaceCue SMS Dialogue UI, keeping all of its settings.\n\n" +
			"The FaceCue version takes FaceCue's tags out of every message it shows, the history it restores from a saved " +
			"game included.";
		private const string RevertAllTooltip =
			"Puts every FaceCue SMS Dialogue UI in the open scenes back to the Dialogue System's own SMS Dialogue UI, keeping " +
			"all of its settings.";


		internal static Func<string, string, string, string, bool> Confirm = EditorUtility.DisplayDialog;
		internal static Func<string, string, string, bool> Inform = EditorUtility.DisplayDialog;

		internal static Func<bool> IsPlaying = () => EditorApplication.isPlayingOrWillChangePlaymode;

		private static readonly GUIContent ReplaceAllButton = new GUIContent(ReplaceTitle, ReplaceAllTooltip);
		private static readonly GUIContent RevertAllButton = new GUIContent(RevertTitle, RevertAllTooltip);

		[MenuItem(ReplaceItem, true)]
		private static bool CanReplace(MenuCommand command) =>
			command.context is SMSDialogueUI ui && !(ui is FaceCueSMSDialogueUI);

		[MenuItem(ReplaceItem, false)]
		private static void Replace(MenuCommand command)
		{
			if (command.context is SMSDialogueUI ui) SwapAll(new List<SMSDialogueUI> { ui }, true, false);
		}

		[MenuItem(RevertItem, true)]
		private static bool CanRevert(MenuCommand command) => command.context is FaceCueSMSDialogueUI;

		[MenuItem(RevertItem, false)]
		private static void Revert(MenuCommand command)
		{
			if (command.context is FaceCueSMSDialogueUI ui) SwapAll(new List<SMSDialogueUI> { ui }, false, false);
		}


		internal static void DrawSceneRow()
		{
			FaceCueInspector.Button(ReplaceAllButton, ReplaceAll);
			FaceCueInspector.Button(RevertAllButton, RevertAll);
		}

		internal static void ReplaceAll() => SwapAll(FindInOpenScenes(true), true, true);

		internal static void RevertAll() => SwapAll(FindInOpenScenes(false), false, true);

		private static void SwapAll(List<SMSDialogueUI> found, bool replace, bool wholeScene)
		{
			string title = wholeScene
				? replace ? ReplaceTitle : RevertTitle
				: replace ? "Replace SMS Dialogue UI" : "Revert SMS Dialogue UI";

			if (IsPlaying())
			{
				Inform(title, "Swap the SMS Dialogue UI outside play mode. A change made while the game runs is undone when " +
				              "it stops.", "OK");
				return;
			}
			if (found.Count == 0)
			{
				Inform(title, "No " + (replace ? "SMS Dialogue UI" : "FaceCue SMS Dialogue UI") +
				              " was found in the open scenes.", "OK");
				return;
			}

			string message = Describe(found.Count, FaceCuePrefabSafeEdit.GetPrefabsChangedByReplaceScript(found), replace,
				wholeScene);
			if (!Confirm(title + "?", message, replace ? "Replace" : "Revert", "Cancel")) return;

			Type type = replace ? typeof(FaceCueSMSDialogueUI) : typeof(SMSDialogueUIWrapper);
			Undo.SetCurrentGroupName(title);
			int group = Undo.GetCurrentGroup();
			for (int i = 0; i < found.Count; i++) FaceCuePrefabSafeEdit.ReplaceScript(found[i], type, title);
			Undo.CollapseUndoOperations(group);
		}

		internal static string Describe(int count, List<string> prefabs, bool replace, bool wholeScene)
		{
			var text = new StringBuilder();
			string from = replace ? "SMS Dialogue UI" : "FaceCue SMS Dialogue UI";
			if (wholeScene)
				text.Append(count).Append(' ').Append(count == 1 ? from : from + "s").Append(" in the open scenes will ");
			else
				text.Append("This ").Append(from).Append(" will ");
			text.Append(replace ? "become the FaceCue SMS Dialogue UI" : "go back to the Dialogue System's SMS Dialogue UI")
				.Append(", with all of ").Append(count == 1 ? "its" : "their").Append(" settings kept.");

			if (prefabs.Count > 0)
			{
				bool pixelCrushers = false;
				text.Append("\n\n").Append(prefabs.Count == 1 ? "This prefab is" : "These prefabs are")
					.Append(" changed too, so every scene that uses ").Append(prefabs.Count == 1 ? "it" : "them")
					.Append(" gets the change:\n");
				for (int i = 0; i < prefabs.Count; i++)
				{
					text.Append("\n• ").Append(prefabs[i]);
					pixelCrushers |= prefabs[i].Replace('\\', '/').Contains(PixelCrushersFolder);
				}
				if (pixelCrushers)
					text.Append("\n\nA prefab in the Pixel Crushers folder belongs to the Dialogue System, and updating the " +
					            "Dialogue System can put it back as it was. To keep the change through updates, use a copy " +
					            "of the prefab of your own.");
			}
			text.Append("\n\nYou can undo this.");
			return text.ToString();
		}


		private static List<SMSDialogueUI> FindInOpenScenes(bool replace)
		{
			var found = new List<SMSDialogueUI>();
			for (int s = 0; s < SceneManager.sceneCount; s++)
			{
				Scene scene = SceneManager.GetSceneAt(s);
				if (!scene.isLoaded) continue;
				foreach (GameObject root in scene.GetRootGameObjects())
				foreach (SMSDialogueUI ui in root.GetComponentsInChildren<SMSDialogueUI>(true))
				{
					bool isFaceCue = ui is FaceCueSMSDialogueUI;
					if (replace != isFaceCue) found.Add(ui);
				}
			}
			return found;
		}


		internal static bool Swap(SMSDialogueUI component, MonoScript script) =>
			script != null && FaceCuePrefabSafeEdit.ReplaceScript(component, script.GetClass(), "Swap to " + script.name);

		internal static MonoScript FindScript(Type type)
		{
			foreach (string guid in AssetDatabase.FindAssets(type.Name + " t:MonoScript"))
			{
				var script = AssetDatabase.LoadAssetAtPath<MonoScript>(AssetDatabase.GUIDToAssetPath(guid));
				if (script != null && script.GetClass() == type) return script;
			}
			return null;
		}
	}
}
#endif
