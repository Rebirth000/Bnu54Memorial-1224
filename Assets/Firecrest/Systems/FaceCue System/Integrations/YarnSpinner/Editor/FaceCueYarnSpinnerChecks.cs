// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR && FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal sealed class FaceCueYarnSpinnerBridgeCheck : IFaceCueSourceCheck
	{
		private readonly List<FaceCueSourceIssue> _managerIssues = new List<FaceCueSourceIssue>();
		private readonly FaceCueYarnSpinnerManagerCheck _managerCheck = new FaceCueYarnSpinnerManagerCheck();

		public Type ComponentType => typeof(FaceCueYarnSpinnerBridge);

		public void Check(Component source, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueYarnSpinnerBridge)source;
			if (InAScene(bridge)) CheckManager(issues);
			CheckName(bridge, issues);
		}


		private static void CheckPlayedTwice(FaceCueYarnSpinnerBridge bridge, string? name, List<FaceCueSourceIssue> issues)
		{
			if (string.IsNullOrEmpty(name) || !InAScene(bridge)) return;
			FaceCueYarnSpinnerBridge? other = OtherBridgeNamed(bridge, name!);
			if (other == null) return;
			issues.Add(FaceCueSourceIssue.Warning("Another character plays the same Yarn Spinner character.")
				.WithExplanation("Yarn Character Played Twice",
					YarnSceneSetup.Braced(other.name) + " has a bridge for the same Yarn Character, so its lines reach only one " +
					"of the two characters. Give each character its own Yarn Character.")
				.WithButton("Select the Other Character", () => Selection.activeObject = other.gameObject));
		}

		internal static FaceCueYarnSpinnerBridge? OtherBridgeNamed(FaceCueYarnSpinnerBridge? bridge, string name)
		{
#if UNITY_6000_6_OR_NEWER
			FaceCueYarnSpinnerBridge[] bridges = UnityEngine.Object.FindObjectsByType<FaceCueYarnSpinnerBridge>();
#elif UNITY_2023_1_OR_NEWER
			FaceCueYarnSpinnerBridge[] bridges = UnityEngine.Object.FindObjectsByType<FaceCueYarnSpinnerBridge>(FindObjectsSortMode.None);
#else
			FaceCueYarnSpinnerBridge[] bridges = UnityEngine.Object.FindObjectsOfType<FaceCueYarnSpinnerBridge>();
#endif
			for (int i = 0; i < bridges.Length; i++)
				if (bridges[i] != bridge && string.Equals(bridges[i].YarnCharacter, name, StringComparison.Ordinal)) return bridges[i];
			return null;
		}


		private static bool InAScene(Component component) =>
			component.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(component)
			                                     && PrefabStageUtility.GetPrefabStage(component.gameObject) == null;

		private void CheckManager(List<FaceCueSourceIssue> issues)
		{
			FaceCueYarnSpinnerIntegrationManager[] managers = YarnSceneSetup.Managers;
			if (managers.Length > 0)
			{
				_managerIssues.Clear();
				_managerCheck.Check(managers[0], _managerIssues);
				for (int i = 0; i < _managerIssues.Count; i++)
				{
					if (!_managerIssues[i].NeedsAttention) continue;
					FaceCueYarnSpinnerIntegrationManager manager = managers[0];
					issues.Add(FaceCueSourceIssue.Warning("The Integration Manager needs your attention.")
						.WithExplanation("Integration Manager Needs Attention",
							"The Integration Manager in this scene has a setup problem, and every character's bridge depends " +
							"on it. Its inspector says what, and how to fix it.")
						.WithButton("Select the Integration Manager", () => Selection.activeObject = manager));
					break;
				}
				return;
			}
			issues.Add(FaceCueSourceIssue.Warning("This scene has no Integration Manager.")
				.WithExplanation("No Integration Manager",
					"The FaceCue Yarn Spinner Integration Manager follows every Yarn Spinner line, plays it where the speaker's " +
					"mouth can follow it, and tells each character's bridge its part. With none in the scene, the game makes " +
					"one with the default settings when the first character starts.\n\nAdd one to the scene that runs the " +
					"dialogue to choose its settings.")
				.WithButton("Add Integration Manager", YarnSceneSetup.AddManager));
		}


		private static void CheckName(FaceCueYarnSpinnerBridge bridge, List<FaceCueSourceIssue> issues)
		{
			string name = bridge.YarnCharacter;
			CheckPlayedTwice(bridge, name, issues);
			if (string.IsNullOrEmpty(name))
			{
				issues.Add(FaceCueSourceIssue.Warning("This character has no Yarn Spinner character.")
					.WithExplanation("No Yarn Character",
						"A line moves this character's mouth when it carries the name set in Yarn Character: the name before " +
						"the colon in the line, such as Ana in \"Ana: Hello.\"\n\nSet Yarn Character to this character's name."));
				return;
			}
			if (YarnProjectIndex.Speakers.Count == 0 || YarnProjectIndex.IsSpeaker(name)) return;
			issues.Add(FaceCueSourceIssue.Warning("No Yarn Spinner line in this project is spoken by " + YarnSceneSetup.Braced(name) + ".")
				.WithExplanation("Unknown Yarn Character",
					"Yarn Spinner names a line's speaker by the text before the colon, and the bridge is found by that name, " +
					"letter for letter. No line in this project's Yarn Projects carries the name set in Yarn Character, so " +
					"none moves this character's mouth.\n\nPick the name from the list in Yarn Character, or check its " +
					"spelling and capitals against the Yarn scripts."));
		}
	}

	internal sealed class FaceCueYarnSpinnerManagerCheck : IFaceCueSourceCheck
	{
		public Type ComponentType => typeof(FaceCueYarnSpinnerIntegrationManager);

		public void Check(Component source, List<FaceCueSourceIssue> issues)
		{
			if (YarnSceneSetup.Managers.Length > 1)
				issues.Add(FaceCueSourceIssue.Warning("This scene has two Integration Managers.")
					.WithExplanation("Two Integration Managers",
						"Only one of them follows the lines, so the other's settings do nothing. Remove one."));

			if (FaceCueVoiceOverPresenterSwap.AnyYarnPresenter)
				issues.Add(FaceCueSourceIssue.Warning(
						"A Dialogue Runner plays its voices with Yarn Spinner's Voice Over presenter, so they move no mouth.")
					.WithExplanation("Yarn Spinner's Voice Over Presenter",
						"Yarn Spinner's Voice Over presenter plays each voice in a way FaceCue can't follow, so the speaking " +
						"character's mouth stays still.\n\nReplace it with the FaceCue Voice Over presenter, which keeps every " +
						"setting and plays each line as Yarn Spinner's does, with the speaker's mouth following it.")
					.WithButton(FaceCueVoiceOverPresenterSwap.ReplaceTitle, FaceCueVoiceOverPresenterSwap.ReplaceAll));

			IReadOnlyList<DialogueRunner> doubled = YarnPresenterOrder.DoubledRunners;
			if (doubled.Count > 0)
				issues.Add(FaceCueSourceIssue.Warning(
						(doubled.Count == 1 ? "A Dialogue Runner lists" : doubled.Count + " Dialogue Runners list") +
						" both Voice Over presenters, so every voiced line plays twice.")
					.WithExplanation("Two Voice Over Presenters",
						"Yarn Spinner's Voice Over presenter and the FaceCue Voice Over presenter each play every line's voice, " +
						"so the line is heard twice.\n\nKeep only the FaceCue one: take Yarn Spinner's out of the runner's list " +
						"of presenters, and remove the component.")
					.WithButton(doubled.Count == 1 ? "Select the Dialogue Runner" : "Select the Dialogue Runners",
						() => YarnSceneSetup.Select(YarnPresenterOrder.DoubledRunners)));

			var manager = (FaceCueYarnSpinnerIntegrationManager)source;
			CheckCommandNames(manager, issues);
			int late = manager.CleanShownText ? YarnPresenterOrder.LateRunners.Count : 0;
			if (late > 0)
				issues.Add(FaceCueSourceIssue.Warning(
						(late == 1 ? "A Dialogue Runner shows its" : late + " Dialogue Runners show their") +
						" text before the FaceCue Voice Over presenter cleans it, so the player sees FaceCue's tags.")
					.WithExplanation("Presenter Order",
						"Yarn Spinner hands each line to a runner's presenters in the order they're listed, and the FaceCue " +
						"Voice Over presenter takes FaceCue's tags out as the line reaches it. A Line or Options presenter " +
						"listed above it shows the line with its tags.\n\nMove the FaceCue Voice Over presenter to the top of " +
						"the runner's list of presenters. A runner that keeps its prefab's list has the prefab changed, so " +
						"every runner made from it is fixed too.")
					.WithButton(YarnPresenterOrder.MoveTitle, YarnPresenterOrder.MoveAllFirst));
		}


		private static void CheckCommandNames(FaceCueYarnSpinnerIntegrationManager manager, List<FaceCueSourceIssue> issues)
		{
			IReadOnlyList<YarnCommandClashes.Clash> clashes = YarnCommandClashes.Found;
			for (int i = 0; i < clashes.Count; i++)
			{
				YarnCommandClashes.Clash clash = clashes[i];
				string key = clash.Key;
				if (manager.IsClashDismissed(key)) continue;
				issues.Add(FaceCueSourceIssue.Warning(
						"Your own command " + YarnSceneSetup.Braced(clash.Command) + " (" + clash.MethodName + ") runs in place of " +
						"FaceCue's " + clash.Command + ". FaceCue's is still there as " + YarnCommands.Prefix + clash.Command + ".")
					.WithDismiss(() => YarnSceneSetup.DismissClash(manager, key)));
			}
		}
	}

	internal static class YarnSceneSetup
	{
		internal static FaceCueYarnSpinnerIntegrationManager[] Managers
		{
			get
			{

#if UNITY_6000_6_OR_NEWER
				return UnityEngine.Object.FindObjectsByType<FaceCueYarnSpinnerIntegrationManager>();
#elif UNITY_2023_1_OR_NEWER
				return UnityEngine.Object.FindObjectsByType<FaceCueYarnSpinnerIntegrationManager>(FindObjectsSortMode.None);
#else
				return UnityEngine.Object.FindObjectsOfType<FaceCueYarnSpinnerIntegrationManager>();
#endif
			}
		}

		internal static void AddManager()
		{
			var holder = new GameObject("FaceCue Yarn Spinner Integration Manager");
			Undo.RegisterCreatedObjectUndo(holder, "Add Yarn Spinner Integration Manager");
			Undo.AddComponent<FaceCueYarnSpinnerIntegrationManager>(holder);
			Selection.activeObject = holder;
		}

		internal static void Select(IReadOnlyList<DialogueRunner> runners)
		{
			var picked = new List<UnityEngine.Object>();
			for (int i = 0; i < runners.Count; i++)
				if (runners[i] != null) picked.Add(runners[i].gameObject);
			Selection.objects = picked.ToArray();
		}

		internal static string Braced(string value) => "{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";


		internal static void DismissClash(FaceCueYarnSpinnerIntegrationManager manager, string key)
		{
			if (manager == null) return;
			var serialized = new SerializedObject(manager);
			SerializedProperty dismissed = serialized.FindProperty("_dismissedCommandClashes");
			if (dismissed == null) return;
			dismissed.arraySize++;
			dismissed.GetArrayElementAtIndex(dismissed.arraySize - 1).stringValue = key;
			serialized.ApplyModifiedProperties();
		}
	}
}
#endif
