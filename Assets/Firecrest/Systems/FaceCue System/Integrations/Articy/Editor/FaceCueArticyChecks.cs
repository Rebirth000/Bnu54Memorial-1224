// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using System;
using System.Collections.Generic;
using Articy.Unity;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	internal sealed class FaceCueArticyBridgeCheck : IFaceCueSourceCheck
	{
		private readonly List<FaceCueSourceIssue> _managerIssues = new List<FaceCueSourceIssue>();
		private readonly FaceCueArticyManagerCheck _managerCheck = new FaceCueArticyManagerCheck();

		public Type ComponentType => typeof(FaceCueArticyBridge);

		public void Check(Component source, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueArticyBridge)source;
			bool inScene = InAScene(bridge);
			if (inScene) CheckManager(issues);
			CheckEntity(bridge, inScene, issues);
		}


		private static bool InAScene(Component component) =>
			component.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(component)
			                                     && PrefabStageUtility.GetPrefabStage(component.gameObject) == null;

		private void CheckManager(List<FaceCueSourceIssue> issues)
		{
			FaceCueArticyIntegrationManager[] managers = ArticySceneSetup.Managers;
			if (managers.Length > 0)
			{
				_managerIssues.Clear();
				_managerCheck.Check(managers[0], _managerIssues);
				for (int i = 0; i < _managerIssues.Count; i++)
				{
					if (!_managerIssues[i].NeedsAttention) continue;
					FaceCueArticyIntegrationManager manager = managers[0];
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
					"The FaceCue Articy Integration Manager follows every articy:draft flow player and tells each character's " +
					"bridge its part in the conversation. With none in the scene, the game makes one with the default settings " +
					"when the first character starts.\n\nAdd one to the scene that runs your flow players to choose its settings.")
				.WithButton("Add Integration Manager", ArticySceneSetup.AddManager));
		}

		private static void CheckEntity(FaceCueArticyBridge bridge, bool inScene, List<FaceCueSourceIssue> issues)
		{
			ulong entity = bridge.EntityId;
			if (entity == 0)
			{
				issues.Add(FaceCueSourceIssue.Warning("This character has no articy:draft entity.")
					.WithExplanation("No Entity",
						"The bridge knows which lines are this character's by the articy:draft entity that speaks them. Without " +
						"one, no line reaches this character.\n\nName the entity in Entity, or put an Articy Reference that names " +
						"it on this character."));
				return;
			}
			if (!inScene) return;
			FaceCueArticyBridge other = ArticySceneSetup.OtherBridgeFor(bridge, entity);
			if (other == null) return;
			issues.Add(FaceCueSourceIssue.Warning("Another character plays the same articy:draft entity.")
				.WithExplanation("Entity Played Twice",
					ArticySceneSetup.Braced(other.name) + " has a bridge for the same entity, so its lines reach only one of the " +
					"two characters. Give each character its own entity.")
				.WithButton("Select the Other Character", () => Selection.activeObject = other.gameObject));
		}
	}

	internal sealed class FaceCueArticyManagerCheck : IFaceCueSourceCheck
	{
		private readonly List<ArticyFlowPlayer> _unheard = new List<ArticyFlowPlayer>();

		public Type ComponentType => typeof(FaceCueArticyIntegrationManager);

		public void Check(Component source, List<FaceCueSourceIssue> issues)
		{
			if (ArticySceneSetup.Managers.Length > 1)
				issues.Add(FaceCueSourceIssue.Warning("This scene has two Integration Managers.")
					.WithExplanation("Two Integration Managers",
						"Only one of them follows the flow players, so the other's settings do nothing. Remove one."));

			_unheard.Clear();
			ArticySceneSetup.CollectFlowPlayersWithoutListener(_unheard);
			if (_unheard.Count > 0) AddUnheard(issues);
			ArticyFlowPlayerAudit.AddIssues(issues, _unheard.Count);
		}

		private void AddUnheard(List<FaceCueSourceIssue> issues)
		{
			string count = _unheard.Count == 1 ? "A flow player has" : _unheard.Count + " flow players have";
			issues.Add(FaceCueSourceIssue.Warning(count + " no FaceCue Articy Flow Listener.")
				.WithExplanation("Flow Players Without a Listener",
					"articy:draft tells the scripts on a flow player's object about each line as the flow player stops on it. A " +
					"FaceCue Articy Flow Listener there lets FaceCue hear each line at that moment, before your own code plays " +
					"its voice.\n\nWithout one FaceCue follows the flow player through its events instead, which works the same " +
					"until a script of yours replaces them. Add a listener to every flow player in the open scenes, switched off " +
					"or not.")
				.WithButton("Add Flow Listeners", ArticySceneSetup.AddListeners));
		}
	}

	internal static class ArticySceneSetup
	{
		internal static FaceCueArticyIntegrationManager[] Managers => FindAll<FaceCueArticyIntegrationManager>();

		internal static void AddManager()
		{
			var holder = new GameObject("FaceCue Articy Integration Manager");
			Undo.RegisterCreatedObjectUndo(holder, "Add Articy Integration Manager");
			Undo.AddComponent<FaceCueArticyIntegrationManager>(holder);
			Selection.activeObject = holder;
		}

		internal static void CollectFlowPlayersWithoutListener(List<ArticyFlowPlayer> into)
		{

#if UNITY_6000_6_OR_NEWER
			ArticyFlowPlayer[] flowPlayers = UnityEngine.Object.FindObjectsByType<ArticyFlowPlayer>(FindObjectsInactive.Include);
#elif UNITY_2023_1_OR_NEWER
			ArticyFlowPlayer[] flowPlayers =
				UnityEngine.Object.FindObjectsByType<ArticyFlowPlayer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
			ArticyFlowPlayer[] flowPlayers = UnityEngine.Object.FindObjectsOfType<ArticyFlowPlayer>(true);
#endif
			for (int i = 0; i < flowPlayers.Length; i++)
				if (flowPlayers[i] != null && flowPlayers[i].GetComponent<FaceCueArticyFlowListener>() == null)
					into.Add(flowPlayers[i]);
		}

		internal static void AddListeners()
		{
			var unheard = new List<ArticyFlowPlayer>();
			CollectFlowPlayersWithoutListener(unheard);
			for (int i = 0; i < unheard.Count; i++)
				FaceCuePrefabSafeEdit.AddComponent(unheard[i].gameObject, typeof(FaceCueArticyFlowListener), "Add Flow Listeners");
		}

		internal static FaceCueArticyBridge OtherBridgeFor(FaceCueArticyBridge bridge, ulong entity)
		{
			FaceCueArticyBridge[] bridges = FindAll<FaceCueArticyBridge>();
			for (int i = 0; i < bridges.Length; i++)
				if (bridges[i] != null && bridges[i] != bridge && bridges[i].EntityId == entity) return bridges[i];
			return null;
		}

		internal static string Braced(string value) => "{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";


		private static T[] FindAll<T>() where T : UnityEngine.Object
		{
#if UNITY_6000_6_OR_NEWER
			return UnityEngine.Object.FindObjectsByType<T>();
#elif UNITY_2023_1_OR_NEWER
			return UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None);
#else
			return UnityEngine.Object.FindObjectsOfType<T>();
#endif
		}
	}
}
#endif
