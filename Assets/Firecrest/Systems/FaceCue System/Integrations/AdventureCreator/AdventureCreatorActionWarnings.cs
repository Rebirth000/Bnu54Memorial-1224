// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if FACECUE_ADVENTURE_CREATOR
using System.Collections.Generic;
using AC;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	internal static class AdventureCreatorActionWarnings
	{
		private static readonly HashSet<string> s_warned = new HashSet<string>();


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession() => s_warned.Clear();

		internal static void NoSpeaker(FaceCueAdventureCreatorAction action, bool hasLine) =>
			Warn(action, "speaker", null,
				action.Title + " Found No Speaker.",
				(hasLine
					? "Its Character is Speaker, and the action list doesn't say for certain who speaks the line it belongs to, " +
					  "so nothing plays."
					: "Its Character is Speaker, and no line follows it in its action list, so nothing plays.") +
				" Pick the character with Other, or move the action before the line it is for.");

		internal static void NoPlayer(FaceCueAdventureCreatorAction action) =>
			Warn(action, "player", null,
				action.Title + " Found No Player.",
				"Its Character is Player, and the scene has no player character, so nothing plays.");

		internal static void NamesNoCharacter(FaceCueAdventureCreatorAction action) =>
			Warn(action, "other", null,
				action.Title + " Names No Character.",
				"Its Character is Other, and no character is set, or its parameter holds none, so nothing plays.");

		internal static void NoBridge(FaceCueAdventureCreatorAction action, string character) =>
			Warn(action, "bridge", character,
				action.Title + " Found No FaceCue Adventure Creator Bridge on " + FaceCueConsole.Value(character) + ".",
				"The action plays on a FaceCue character through its FaceCue Adventure Creator Bridge, and this character has " +
				"none, so nothing plays. Set the character up with the OneClick Wizard, or add the bridge to it.");

		internal static void NoCharacter(FaceCueAdventureCreatorAction action, string character) =>
			Warn(action, "character", character,
				action.Title + " Found No FaceCue Character on " + FaceCueConsole.Value(character) + ".",
				"Its FaceCue Adventure Creator Bridge has no FaceCue character to play on, so nothing plays. Set the character " +
				"up with the OneClick Wizard.");

		internal static void NoLine(FaceCueAdventureCreatorAction action)
		{
			string instead;
			switch (action.Kind)
			{
				case DialogueEffectKind.Emotion:
					instead = "the emotion plays in its own timing";
					break;
				case DialogueEffectKind.Thinking:
					instead = "the character thinks for one thinking moment";
					break;
				default:
					instead = "the look holds until it is cleared";
					break;
			}
			Warn(action, "line", null,
				action.Title + " Has No Line to End With.",
				"Its Length is Until the Line Ends, and no line follows it in its action list, so " + instead + ". Move the " +
				"action before the line it is for, or give it a length in seconds.");
		}

		internal static void NoEmotion(FaceCueAdventureCreatorAction action) =>
			Warn(action, "emotion", null,
				action.Title + " Names No Emotion.",
				"Its Emotion is empty, or its parameter holds none, so nothing plays.");

		internal static void NoEmotionDriver(FaceCueAdventureCreatorAction action, FaceCueBrain brain) =>
			Warn(action, "driver", brain.name,
				action.Title + " Found No Emotion Driver on " + FaceCueConsole.Value(brain.name) + ".",
				"The character has no Emotion driver, so the emotion does not play. Add an Emotion driver to the character.");

		internal static void NoTarget(FaceCueAdventureCreatorAction action, FaceCueAdventureCreatorActionTarget target)
		{
			string why;
			switch (target)
			{
				case FaceCueAdventureCreatorActionTarget.Player:
					why = "Its Look at is Player, and the scene has neither a player character nor a camera to stand in for one";
					break;
				case FaceCueAdventureCreatorActionTarget.Speaker:
					why = "Its Look at is Speaker, and the action list doesn't say for certain who speaks the line it belongs to";
					break;
				default:
					why = "Its Look at is Object, and no object is set, or its parameter holds none";
					break;
			}
			Warn(action, "target", null,
				action.Title + " Found Nothing to Look At.",
				why + ", so nothing plays.");
		}

		internal static void LooksAtItself(FaceCueAdventureCreatorAction action, FaceCueBrain brain,
			FaceCueAdventureCreatorActionTarget target)
		{
			string why;
			switch (target)
			{
				case FaceCueAdventureCreatorActionTarget.Speaker:
					why = "Its Character and its Look at are both Speaker";
					break;
				case FaceCueAdventureCreatorActionTarget.Player:
					why = "Its Character and its Look at are both Player";
					break;
				default:
					why = "Its Other character and its Object are the same object";
					break;
			}
			Warn(action, "itself", null,
				action.Title + " Has " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + " Look at Itself.",
				why + ", and a character can't look at itself, so nothing plays and the character keeps the look it has. Set " +
				"Look at to someone else.");
		}

		private static void Warn(FaceCueAdventureCreatorAction action, string cause, string detail, string headline,
			string explanation)
		{
			ActionList list = action.RuntimeList;
			int number = list != null && list.actions != null ? list.actions.IndexOf(action) : -1;
			string listName = ListName(list);
			if (!s_warned.Add(action.Title + "|" + cause + "|" + detail + "|" + listName + "|" + number)) return;

			string where = listName != null
				? " In " + FaceCueConsole.Value(listName) + (number >= 0 ? ", action " + FaceCueConsole.Value(number) : "") + "."
				: "";
			FaceCueConsole.Warning(headline, explanation + where, ContextOf(list));
		}


		private static string ListName(ActionList list)
		{
			if (list == null) return null;
			if (list is RuntimeActionList runtime && runtime.assetSource != null) return runtime.assetSource.name;
			return list.gameObject.name;
		}

		private static Object ContextOf(ActionList list)
		{
			if (list == null) return null;
			if (list is RuntimeActionList runtime && runtime.assetSource != null) return runtime.assetSource;
			return list;
		}
	}
}
#endif
