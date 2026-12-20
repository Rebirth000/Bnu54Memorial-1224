// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR && FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	[InitializeOnLoad]
	internal static class FaceCueVoiceOverPresenterSwap
	{
		private const string ReplaceItem = "CONTEXT/VoiceOverPresenter/Replace with FaceCue Voice Over Presenter";
		private const string RevertItem = "CONTEXT/FaceCueVoiceOverPresenter/Revert to Voice Over Presenter";
		private const string YarnPackageFolder = "Packages/dev.yarnspinner.unity/";

		internal const string ReplaceTitle = "Replace Voice Over Presenters";
		private const string RevertTitle = "Revert Voice Over Presenters";

		private const string ReplaceAllTooltip =
			"Replaces every Yarn Spinner Voice Over presenter in the open scenes with the FaceCue Voice Over presenter, " +
			"keeping all of its settings.\n\n" +
			"With Yarn Spinner's own, a voiced line moves no FaceCue character's mouth.";
		private const string RevertAllTooltip =
			"Puts every FaceCue Voice Over presenter in the open scenes back to Yarn Spinner's own Voice Over presenter, " +
			"keeping all of its settings.";


		internal static Func<string, string, string, string, bool> Confirm = EditorUtility.DisplayDialog;
		internal static Func<string, string, string, bool> Inform = EditorUtility.DisplayDialog;

		private static readonly GUIContent ReplaceAllButton = new GUIContent(ReplaceTitle, ReplaceAllTooltip);
		private static readonly GUIContent RevertAllButton = new GUIContent(RevertTitle, RevertAllTooltip);



		private static VoiceOverPresenter[]? _yarnPresenters;

		static FaceCueVoiceOverPresenterSwap()
		{
			EditorApplication.hierarchyChanged += () => _yarnPresenters = null;

			ObjectChangeEvents.changesPublished += OnChangesPublished;
		}

		private static void OnChangesPublished(ref ObjectChangeEventStream stream) => _yarnPresenters = null;

		internal static void Forget() => _yarnPresenters = null;

		[MenuItem(ReplaceItem, true)]
		private static bool CanReplace(MenuCommand command) => command.context is VoiceOverPresenter;

		[MenuItem(ReplaceItem, false)]
		private static void Replace(MenuCommand command)
		{
			if (command.context is VoiceOverPresenter presenter) SwapAll(new List<Component> { presenter }, true, false);
		}

		[MenuItem(RevertItem, true)]
		private static bool CanRevert(MenuCommand command) => command.context is FaceCueVoiceOverPresenter;

		[MenuItem(RevertItem, false)]
		private static void Revert(MenuCommand command)
		{
			if (command.context is FaceCueVoiceOverPresenter presenter) SwapAll(new List<Component> { presenter }, false, false);
		}


		internal static void DrawSceneRow()
		{
			FaceCueInspector.Button(ReplaceAllButton, ReplaceAll);
			FaceCueInspector.Button(RevertAllButton, RevertAll);
		}

		internal static void ReplaceAll() => SwapAll(FindInOpenScenes(true), true, true);

		internal static void RevertAll() => SwapAll(FindInOpenScenes(false), false, true);


		internal static bool AnyYarnPresenter
		{
			get
			{
				VoiceOverPresenter[]? kept = _yarnPresenters;
				if (kept != null)
					for (int i = 0; i < kept.Length; i++)

						if (kept[i] == null)
						{
							kept = null;
							break;
						}
				if (kept == null)
				{
					List<Component> found = FindInOpenScenes(true);
					kept = new VoiceOverPresenter[found.Count];
					for (int i = 0; i < found.Count; i++) kept[i] = (VoiceOverPresenter)found[i];
					_yarnPresenters = kept;
				}
				return kept.Length > 0;
			}
		}

		private static void SwapAll(List<Component> found, bool replace, bool wholeScene)
		{
			string title = wholeScene
				? replace ? ReplaceTitle : RevertTitle
				: replace ? "Replace Voice Over Presenter" : "Revert Voice Over Presenter";
			if (found.Count == 0)
			{
				Inform(title, "No " + (replace ? "Yarn Spinner Voice Over presenter" : "FaceCue Voice Over presenter") +
				              " was found in the open scenes.", "OK");
				return;
			}

			string message = Describe(found.Count, FaceCuePrefabSafeEdit.GetPrefabsChangedByReplaceScript(found), replace,
				wholeScene);
			if (!Confirm(title + "?", message, replace ? "Replace" : "Revert", "Cancel")) return;

			Type type = replace ? typeof(FaceCueVoiceOverPresenter) : typeof(VoiceOverPresenter);
			Undo.SetCurrentGroupName(title);
			int group = Undo.GetCurrentGroup();
			for (int i = 0; i < found.Count; i++) FaceCuePrefabSafeEdit.ReplaceScript(found[i], type, title);
			Undo.CollapseUndoOperations(group);
			_yarnPresenters = null;
		}

		internal static string Describe(int count, List<string> prefabs, bool replace, bool wholeScene)
		{
			var text = new StringBuilder();
			string from = replace ? "Yarn Spinner Voice Over presenter" : "FaceCue Voice Over presenter";
			if (wholeScene)
				text.Append(count).Append(' ').Append(count == 1 ? from : from + "s").Append(" in the open scenes will ");
			else
				text.Append("This ").Append(from).Append(" will ");
			text.Append(replace ? "become the FaceCue Voice Over presenter" : "go back to Yarn Spinner's Voice Over presenter")
				.Append(", with all of ").Append(count == 1 ? "its" : "their").Append(" settings kept.");

			if (prefabs.Count > 0)
			{
				bool yarns = false;
				text.Append("\n\n").Append(prefabs.Count == 1 ? "This prefab is" : "These prefabs are")
					.Append(" changed too, so every scene that uses ").Append(prefabs.Count == 1 ? "it" : "them")
					.Append(", and every runner the game makes from ").Append(prefabs.Count == 1 ? "it" : "them")
					.Append(", gets the change:\n");
				for (int i = 0; i < prefabs.Count; i++)
				{
					text.Append("\n• ").Append(prefabs[i]);
					yarns |= prefabs[i].Replace('\\', '/').StartsWith(YarnPackageFolder, StringComparison.Ordinal);
				}
				if (yarns)
					text.Append("\n\nA prefab in Yarn Spinner's package belongs to Yarn Spinner, and updating Yarn Spinner can " +
					            "put it back as it was. To keep the change through updates, use a copy of the prefab of your own.");
			}
			text.Append("\n\nYou can undo this.");
			return text.ToString();
		}




		private static List<Component> FindInOpenScenes(bool replace)
		{
			var found = new List<Component>();
			var beside = new HashSet<DialoguePresenterBase>();
			if (replace)
			{
				IReadOnlyList<DialogueRunner> doubled = YarnPresenterOrder.DoubledRunners;
				for (int i = 0; i < doubled.Count; i++)
					foreach (DialoguePresenterBase? presenter in doubled[i].DialoguePresenters)
						if (presenter is VoiceOverPresenter) beside.Add(presenter);
			}
			for (int s = 0; s < SceneManager.sceneCount; s++)
			{
				Scene scene = SceneManager.GetSceneAt(s);
				if (!scene.isLoaded) continue;
				foreach (GameObject root in scene.GetRootGameObjects())
				{
					if (replace)
						foreach (VoiceOverPresenter presenter in root.GetComponentsInChildren<VoiceOverPresenter>(true))
						{
							if (!beside.Contains(presenter)) found.Add(presenter);
						}
					else
						foreach (FaceCueVoiceOverPresenter presenter in root.GetComponentsInChildren<FaceCueVoiceOverPresenter>(true))
							found.Add(presenter);
				}
			}
			return found;
		}
	}
}
#endif
