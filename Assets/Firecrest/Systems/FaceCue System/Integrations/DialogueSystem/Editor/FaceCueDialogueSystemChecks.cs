// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using PixelCrushers.DialogueSystem;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	internal sealed class FaceCueDialogueSystemBridgeCheck : IFaceCueSourceCheck
	{
		private readonly List<FaceCueSourceIssue> _managerIssues = new List<FaceCueSourceIssue>();
		private readonly FaceCueDialogueSystemManagerCheck _managerCheck = new FaceCueDialogueSystemManagerCheck();

		public Type ComponentType => typeof(FaceCueDialogueSystemBridge);

		public void Check(Component source, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueDialogueSystemBridge)source;
			CheckManager(bridge, issues);
			CheckIdentity(bridge, issues);
			CheckVoice(bridge, issues);
			CheckOtherActors(bridge, issues);
		}

		private void CheckManager(FaceCueDialogueSystemBridge bridge, List<FaceCueSourceIssue> issues)
		{
			DialogueSystemController[] controllers = DialogueSystemSetup.Controllers;
			if (controllers.Length == 0)
			{
				issues.Add(FaceCueSourceIssue.Info(
					"No Dialogue Manager in this scene. If another scene brings one, give it an Integration Manager."));
				return;
			}

			for (int i = 0; i < controllers.Length; i++)
			{
				var manager = controllers[i].GetComponent<FaceCueDialogueSystemIntegrationManager>();
				if (manager == null) continue;
				_managerIssues.Clear();
				_managerCheck.Check(manager, _managerIssues);
				for (int m = 0; m < _managerIssues.Count; m++)
				{
					if (!_managerIssues[m].NeedsAttention) continue;
					issues.Add(FaceCueSourceIssue.Warning("The Integration Manager needs your attention.")
						.WithExplanation("Integration Manager Needs Attention",
							"The Integration Manager on the Dialogue Manager has a setup problem, and every character's bridge " +
							"depends on it. Its inspector says what, and how to fix it.")
						.WithButton("Select the Integration Manager", () => DialogueSystemSetup.Select(manager)));
					break;
				}
				return;
			}

			DialogueSystemController controller = controllers[0];
			issues.Add(FaceCueSourceIssue.Warning("The Dialogue Manager has no Integration Manager.")
				.WithExplanation("No Integration Manager",
					"The FaceCue Dialogue System Integration Manager follows every conversation and tells each character's " +
					"bridge its part in it. The Dialogue Manager in this scene has none, so the game adds one with the default " +
					"settings when it starts.\n\nAdd one to the Dialogue Manager to choose its settings.")
				.WithButton("Add Integration Manager", () =>
				{
					if (controller != null) Undo.AddComponent<FaceCueDialogueSystemIntegrationManager>(controller.gameObject);
				}));
		}

		private static void CheckIdentity(FaceCueDialogueSystemBridge bridge, List<FaceCueSourceIssue> issues)
		{
			DialogueActor actor = bridge.DialogueActor;
			if (bridge.Identity == FaceCueDialogueSystemIdentity.DialogueActor)
			{
				if (actor == null)
				{
					issues.Add(FaceCueSourceIssue.Warning("This character has no Dialogue Actor.")
						.WithExplanation("No Dialogue Actor",
							"The Dialogue System knows a character by its Dialogue Actor, and finds the character's lines " +
							"through it. With none, it can't tell which lines are this character's.\n\n" +
							"Add a Dialogue Actor to this object, or choose the actor on the bridge instead.")
						.WithButton("Add Dialogue Actor", () => AddDialogueActor(bridge))
						.WithButton("Choose Here", () => DialogueSystemSetup.SetBridgeField(bridge, "_identity",
							p => p.enumValueIndex = (int)FaceCueDialogueSystemIdentity.ChosenHere)));
					return;
				}
				if (string.IsNullOrEmpty(actor.actor))
					issues.Add(FaceCueSourceIssue.Warning("The Dialogue Actor has no actor chosen.")
						.WithExplanation("No Actor Chosen",
							"A Dialogue Actor names the actor its character plays, from the Dialogue System's database. Until one " +
							"is chosen, no line reaches this character.\n\nChoose it in the Dialogue Actor's inspector.")
						.WithButton("Select the Dialogue Actor", () => DialogueSystemSetup.Select(actor)));
				return;
			}

			DialogueActor onObject = bridge.GetComponent<DialogueActor>();
			string stored = onObject != null ? onObject.actor : null;
			if (string.IsNullOrEmpty(stored)) return;

			string theirs = DialogueSystemSetup.ActorNameOf(stored);
			string chosen = DialogueSystemSetup.ActorNameOf(bridge.ActorName);
			if (theirs == null || chosen == null || theirs == chosen) return;
			issues.Add(FaceCueSourceIssue.Warning(
					"The Dialogue Actor plays " + Braced(theirs) + ", and the bridge is set to " + Braced(chosen) + ".")
				.WithExplanation("Two Actors",
					"This object's Dialogue Actor plays " + Braced(theirs) + ", and this bridge is set to " + Braced(chosen) +
					", so the Dialogue System and FaceCue disagree about who the character is.\n\n" +
					"Let the Dialogue Actor name the character, or choose its actor on the bridge too.")
				.WithButton("Use the Dialogue Actor", () => DialogueSystemSetup.SetBridgeField(bridge, "_identity",
					p => p.enumValueIndex = (int)FaceCueDialogueSystemIdentity.DialogueActor))
				.WithButton("Choose " + theirs, () => DialogueSystemSetup.SetBridgeField(bridge, "_actor",
					p => p.stringValue = stored)));
		}

		private static void CheckVoice(FaceCueDialogueSystemBridge bridge, List<FaceCueSourceIssue> issues)
		{
			AudioSource followed = DialogueSystemSetup.FollowedBy(bridge);
			if (followed == null) return;
			DialogueActor actor = bridge.Identity == FaceCueDialogueSystemIdentity.DialogueActor ? bridge.DialogueActor : null;

			if (actor != null && actor.audioSource == null)
			{
				issues.Add(FaceCueSourceIssue.Warning("The Dialogue Actor has no Audio Source.")
					.WithExplanation("No Audio Source on the Dialogue Actor",
						"With none, the Dialogue System plays the voice on the first Audio Source it finds below the object, " +
						"or on one it adds. That works only while it happens to be the one FaceCue follows. Otherwise the " +
						"voice plays and the mouth stays still.\n\nGive the Dialogue Actor the Audio Source FaceCue follows.")
					.WithButton("Use FaceCue's Audio Source",
						() => DialogueSystemSetup.SetDialogueActorAudioSource(actor, followed, recordUndo: true)));
				return;
			}

			AudioSource played = DialogueSystemSetup.PlayedOn(DialogueSystemSetup.Subject(bridge));
			if (played == null || played == followed) return;
			FaceCueSourceIssue issue = FaceCueSourceIssue.Warning(
					"The voice plays on " + Braced(played.name) + ", and FaceCue follows " + Braced(followed.name) + ".")
				.WithExplanation("Two Audio Sources",
					"The Dialogue System plays this character's voice on " + Braced(played.name) + ", and FaceCue follows " +
					Braced(followed.name) + ", so the mouth stays still while it speaks.\n\nUse one Audio Source for both.");
			if (actor != null)
				issue = issue.WithButton("Use FaceCue's for the Dialogue Actor",
					() => DialogueSystemSetup.SetDialogueActorAudioSource(actor, followed, recordUndo: true));
			issues.Add(issue.WithButton(actor != null ? "Use the Dialogue Actor's for FaceCue" : "Use It for FaceCue",
				() => DialogueSystemSetup.SetFaceCueAudioSource(bridge, played)));
		}



		private static void CheckOtherActors(FaceCueDialogueSystemBridge bridge, List<FaceCueSourceIssue> issues)
		{
			string actorName = DialogueSystemSetup.ActorNameOf(bridge.ActorName);
			if (string.IsNullOrEmpty(actorName)) return;
			DialogueActor own = bridge.DialogueActor;
			DialogueActor[] actors = DialogueSystemSetup.Actors;
			for (int i = 0; i < actors.Length; i++)
			{
				DialogueActor other = actors[i];
				if (other == null || other == own || DialogueSystemSetup.ActorNameOf(other.actor) != actorName) continue;
				if (other.GetComponentInParent<FaceCueDialogueSystemBridge>() != null
				    || other.GetComponentInChildren<FaceCueDialogueSystemBridge>() != null) continue;

				bool hasFaceCue = other.GetComponentInParent<FaceCueCharacter>() != null
				                  || other.GetComponentInChildren<FaceCueCharacter>() != null;
				if (hasFaceCue)
				{
					issues.Add(FaceCueSourceIssue.Warning(
							Braced(other.name) + " also plays " + Braced(actorName) + ", with FaceCue and no bridge.")
						.WithExplanation(Braced(other.name) + " Plays This Actor Too",
							Braced(other.name) + " also plays " + Braced(actorName) + " and has FaceCue, but no Dialogue System " +
							"Bridge, so lines the Dialogue System gives it won't move its face.\n\nAdd a bridge to it.")
						.WithButton("Add Bridge", () => { if (other != null) Undo.AddComponent<FaceCueDialogueSystemBridge>(other.gameObject); }));
					continue;
				}

				string key = "otheractor:" + DialogueSystemSetup.Key(other);
				if (DialogueSystemSetup.IsDismissed(bridge, key)) continue;
				issues.Add(FaceCueSourceIssue.Info(
						Braced(other.name) + " also plays " + Braced(actorName) + ", with no FaceCue, which is fine.")
					.WithDismiss(() => DialogueSystemSetup.SetBridgeField(bridge, "_dismissedSetupNotes", p =>
					{
						p.arraySize++;
						p.GetArrayElementAtIndex(p.arraySize - 1).stringValue = key;
					})));
			}
		}

		private static void AddDialogueActor(FaceCueDialogueSystemBridge bridge)
		{
			if (bridge == null) return;
			AudioSource followed = DialogueSystemSetup.FollowedBy(bridge);
			var actor = FaceCuePrefabSafeEdit.AddComponent(bridge.gameObject, typeof(DialogueActor), "Add Dialogue Actor") as DialogueActor;
			if (actor != null && followed != null)
				DialogueSystemSetup.SetDialogueActorAudioSource(actor, followed, recordUndo: true);
		}

		internal static string Braced(string value) => "{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";
	}

	internal sealed class FaceCueDialogueSystemManagerCheck : IFaceCueSourceCheck
	{
		public Type ComponentType => typeof(FaceCueDialogueSystemIntegrationManager);

		public void Check(Component source, List<FaceCueSourceIssue> issues)
		{
			var manager = (FaceCueDialogueSystemIntegrationManager)source;
			if (manager.GetComponent<DialogueSystemController>() == null)
			{
				FaceCueSourceIssue issue = FaceCueSourceIssue.Warning("This isn't on the Dialogue Manager.")
					.WithExplanation("Not on the Dialogue Manager",
						"Only the Dialogue Manager hears every conversation, so the Integration Manager belongs on the object " +
						"carrying the Dialogue System Controller. Here it hears none.\n\nMove it to the Dialogue Manager.");
				DialogueSystemController[] controllers = DialogueSystemSetup.Controllers;
				if (controllers.Length > 0)
				{
					DialogueSystemController controller = controllers[0];
					issue = issue.WithButton("Move to the Dialogue Manager", () => Move(manager, controller));
				}
				issues.Add(issue);
			}

			if (DialogueSystemSetup.Managers.Length > 1)
				issues.Add(FaceCueSourceIssue.Warning("This scene has two Integration Managers.")
					.WithExplanation("Two Integration Managers",
						"Only the one on the Dialogue Manager hears conversations. Remove the other."));


			if (manager.CleanShownText && DialogueSystemSetup.PlainSmsDialogueUIs.Length > 0)
				issues.Add(FaceCueSourceIssue.Warning("An SMS Dialogue UI shows FaceCue's tags in the messages a saved game restores.")
					.WithExplanation("SMS Dialogue UI Shows Tags",
						"When a saved game brings back an SMS Dialogue UI's history, FaceCue's tags show in the messages it " +
						"restores.\n\nReplace it with the FaceCue SMS Dialogue UI, which keeps every setting and cleans the " +
						"restored messages too.")
					.WithButton(FaceCueSMSDialogueUISwap.ReplaceTitle, FaceCueSMSDialogueUISwap.ReplaceAll));
		}

		private static void Move(FaceCueDialogueSystemIntegrationManager manager, DialogueSystemController controller)
		{
			if (manager == null || controller == null) return;
			var moved = controller.GetComponent<FaceCueDialogueSystemIntegrationManager>()
			            ?? Undo.AddComponent<FaceCueDialogueSystemIntegrationManager>(controller.gameObject);
			EditorUtility.CopySerialized(manager, moved);
			Undo.DestroyObjectImmediate(manager);
			DialogueSystemSetup.Select(moved);
		}
	}
}
#endif
