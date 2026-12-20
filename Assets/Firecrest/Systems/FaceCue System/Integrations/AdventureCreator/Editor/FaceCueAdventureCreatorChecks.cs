// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System;
using System.Collections.Generic;
using AC;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	internal sealed class FaceCueAdventureCreatorBridgeCheck : IFaceCueSourceCheck
	{
		private readonly List<FaceCueSourceIssue> _managerIssues = new List<FaceCueSourceIssue>();
		private readonly FaceCueAdventureCreatorManagerCheck _managerCheck = new FaceCueAdventureCreatorManagerCheck();

		public Type ComponentType => typeof(FaceCueAdventureCreatorBridge);

		public void Check(Component source, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueAdventureCreatorBridge)source;
			AC.Char character = bridge.AdventureCreatorCharacter;
			CheckManager(issues);
			if (character == null)
			{
				issues.Add(FaceCueSourceIssue.Warning("This character has no Adventure Creator character.")
					.WithExplanation("No Adventure Creator Character",
						"The bridge follows the lines of the Adventure Creator character it sits on, its NPC or Player " +
						"component, and finds none on this object, above it or below it.\n\n" +
						"Put the bridge on the character, or assign its Adventure Creator Character.")
					.WithButton("Select Bridge", () => AdventureCreatorSceneSetup.Select(bridge)));
			}
			else
			{
				CheckVoice(bridge, character, issues);
				CheckLipSync(character, issues);
				CheckExpressions(bridge, character, issues);
			}
		}


		private static void CheckExpressions(FaceCueAdventureCreatorBridge bridge, AC.Char character, List<FaceCueSourceIssue> issues)
		{
			if (!character.useExpressions || !character.mapExpressionsToShapeable) return;
			FaceCueAdventureCreatorIntegrationManager[] managers = AdventureCreatorSceneSetup.Managers;
			FaceCueAdventureCreatorExpressionOwner owner = managers.Length > 0
				? managers[0].OwnerFor(bridge)
				: bridge.ExpressionsOverride == FaceCueAdventureCreatorBridge.ExpressionOwnerChoice.Inherit
					? FaceCueAdventureCreatorExpressionOwner.FaceCue
					: (FaceCueAdventureCreatorExpressionOwner)((int)bridge.ExpressionsOverride - 1);
			if (owner != FaceCueAdventureCreatorExpressionOwner.FaceCue) return;
			issues.Add(FaceCueSourceIssue.Warning("This character's expressions also move a Shapeable, which FaceCue switches off.")
				.WithExplanation("Expressions on a Shapeable",
					"The character maps its expressions to a Shapeable, and FaceCue is set to show its expressions, so while the " +
					"game runs FaceCue switches that mapping off and plays each expression as the character's emotion of the " +
					"same name.\n\n" +
					"To keep Adventure Creator's own expression shapes, set Expressions to Adventure Creator, or to Both to " +
					"show the two together, on this bridge or on the Integration Manager.")
				.WithButton("Select Bridge", () => AdventureCreatorSceneSetup.Select(bridge)));
		}

		private void CheckManager(List<FaceCueSourceIssue> issues)
		{
			FaceCueAdventureCreatorIntegrationManager[] managers = AdventureCreatorSceneSetup.Managers;
			if (managers.Length > 0)
			{
				_managerIssues.Clear();
				_managerCheck.Check(managers[0], _managerIssues);
				for (int i = 0; i < _managerIssues.Count; i++)
				{
					if (!_managerIssues[i].NeedsAttention) continue;
					FaceCueAdventureCreatorIntegrationManager manager = managers[0];
					issues.Add(FaceCueSourceIssue.Warning("The Integration Manager needs your attention.")
						.WithExplanation("Integration Manager Needs Attention",
							"The Integration Manager in this scene has a setup problem, and every character's bridge depends " +
							"on it. Its inspector says what, and how to fix it.")
						.WithButton("Select the Integration Manager", () => AdventureCreatorSceneSetup.Select(manager)));
					break;
				}
				return;
			}

			KickStarter[] engines = AdventureCreatorSceneSetup.Engines;
			FaceCueSourceIssue issue = FaceCueSourceIssue.Warning("This scene has no Integration Manager.")
				.WithExplanation("No Integration Manager",
					"The FaceCue Adventure Creator Integration Manager follows every line and conversation menu, and tells " +
					"each character's bridge its part in them. With none in the scene, the game adds one with the default " +
					"settings when it starts.\n\nAdd one to the scene's Game Engine to choose its settings.");
			if (engines.Length > 0)
			{
				KickStarter engine = engines[0];
				issue = issue.WithButton("Add Integration Manager", () => AdventureCreatorSceneSetup.AddManager(engine));
			}
			issues.Add(issue);
		}

		private static void CheckVoice(FaceCueAdventureCreatorBridge bridge, AC.Char character, List<FaceCueSourceIssue> issues)
		{
			AudioSource followed = AdventureCreatorRuntimeChecks.FollowedBy(bridge);
			if (followed == null) return;
			AudioSource played = AdventureCreatorRuntimeChecks.PlayedOn(character);
			if (played == followed) return;

			if (played != null && bridge.FollowSharedVoiceSources) return;

			FaceCueSourceIssue issue = played == null
				? FaceCueSourceIssue.Warning("Adventure Creator has no Audio Source for this character's voice.")
					.WithExplanation("No Speech Audio Source",
						"The character's Speech Audio Source is empty and its own object has no Audio Source, so Adventure " +
						"Creator plays its lines silently, and the mouth stays still.\n\n" +
						"Give it the Audio Source FaceCue follows, " + Braced(followed.name) + ".")
				: FaceCueSourceIssue.Warning(
						"The voice plays on " + Braced(played.name) + ", and FaceCue follows " + Braced(followed.name) + ".")
					.WithExplanation("Two Audio Sources",
						"Adventure Creator plays this character's lines on " + Braced(played.name) + ", and FaceCue follows " +
						Braced(followed.name) + ", so the mouth stays still while it speaks.\n\n" +
						"Set the character's Speech Audio Source to the one FaceCue follows, or turn on Follow Shared Voice " +
						"Sources on this bridge for the mouth to follow each line there.");
			issues.Add(issue.WithButton("Use FaceCue's Audio Source",
				() => AdventureCreatorSceneSetup.SetSpeechAudioSource(character, followed, recordUndo: true)));
		}

		private static void CheckLipSync(AC.Char character, List<FaceCueSourceIssue> issues)
		{
			SpeechManager speech = KickStarter.speechManager;
			AdventureCreatorRuntimeChecks.LipSyncConflict conflict = AdventureCreatorRuntimeChecks.FindLipSyncConflict(character, speech);
			if (conflict == AdventureCreatorRuntimeChecks.LipSyncConflict.None) return;
			issues.Add(FaceCueSourceIssue.Warning("Adventure Creator's lip sync moves this character's face too.")
				.WithExplanation("Two Lip Syncs",
					"The Speech Manager's lip sync is " + Braced(speech.lipSyncMode.ToString()) + " with its output reaching the " +
					"character, and Adventure Creator moves " + AdventureCreatorRuntimeChecks.Driven(conflict) + ", the same " +
					"face FaceCue moves, so the two fight over the mouth.\n\n" +
					"In the Speech Manager, set Lip syncing to Off, or set its output to Portrait to keep the lip sync on " +
					"subtitle portraits only.")
				.WithButton("Select the Speech Manager", () => AdventureCreatorSceneSetup.Select(speech)));
		}

		internal static string Braced(string value) => "{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";
	}

	internal sealed class FaceCueAdventureCreatorManagerCheck : IFaceCueSourceCheck
	{
		public Type ComponentType => typeof(FaceCueAdventureCreatorIntegrationManager);

		public void Check(Component source, List<FaceCueSourceIssue> issues)
		{
			if (AdventureCreatorSceneSetup.Managers.Length > 1)
				issues.Add(FaceCueSourceIssue.Warning("This scene has two Integration Managers.")
					.WithExplanation("Two Integration Managers",
						"Only one of them follows the lines, so the other's settings do nothing. Remove one."));

			ActionsManager actions = KickStarter.actionsManager;
			if (!AdventureCreatorSceneSetup.ActionsListed(actions))
				issues.Add(FaceCueSourceIssue.Info("FaceCue's actions aren't in Adventure Creator's action list yet.")
					.WithExplanation("FaceCue's Actions",
						"FaceCue Begin Conversation and FaceCue End Conversation mark where a conversation starts and ends, " +
						"for an action list where the cutscenes don't. FaceCue Emotion, FaceCue Thinking and FaceCue Gaze play " +
						"an emotion, a moment of thinking or a look on a character. Adventure Creator lists actions from the " +
						"folders its Actions Manager names, and FaceCue's folder isn't one of them yet.")
					.WithButton("List FaceCue's Actions", () => AdventureCreatorSceneSetup.ListActions(actions)));

			string shared = SharedLanguageName(KickStarter.speechManager);
			if (shared != null)
				issues.Add(FaceCueSourceIssue.Warning("Two of Adventure Creator's languages are named " +
				                                      FaceCueAdventureCreatorBridgeCheck.Braced(shared) + ".")
					.WithExplanation("One Name for Two Languages",
						"FaceCue tells Adventure Creator's languages apart by their names, so it can't tell these two apart, " +
						"and the voice language follows whichever comes first.\n\n" +
						"Give each language in Adventure Creator's Speech Manager a name of its own."));
		}


		internal static string SharedLanguageName(SpeechManager speech)
		{
			if (speech == null || speech.Languages == null) return null;
			var names = new List<string>(speech.Languages.Count);
			for (int i = 0; i < speech.Languages.Count; i++)
				if (speech.Languages[i] != null) names.Add(speech.Languages[i].name);
			return SharedName(names);
		}

		internal static string SharedName(IReadOnlyList<string> names)
		{
			for (int i = 0; i < names.Count; i++)
			{
				if (string.IsNullOrEmpty(names[i])) continue;
				for (int j = i + 1; j < names.Count; j++)
					if (string.Equals(names[i], names[j], StringComparison.Ordinal)) return names[i];
			}
			return null;
		}
	}
}
#endif
