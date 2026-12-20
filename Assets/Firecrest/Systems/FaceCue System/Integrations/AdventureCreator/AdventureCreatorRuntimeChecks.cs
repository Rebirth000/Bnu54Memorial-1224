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
	internal static class AdventureCreatorRuntimeChecks
	{
		internal enum LipSyncConflict
		{
			None,
			BlendShapes,
			AnimatorParameter,
			Texture,
		}

		private static readonly HashSet<Object> _lipSyncWarned = new HashSet<Object>();
		private static readonly HashSet<(Object, Object)> _voiceWarned = new HashSet<(Object, Object)>();


		internal static AudioSource FollowedBy(FaceCueDialogueToolBridge bridge)
		{
			FaceCueCharacter character = bridge != null ? bridge.Character : null;
			return character != null && character.Speaker != null ? character.Speaker.AudioSource : null;
		}



		internal static AudioSource PlayedOn(AC.Char character)
		{
			if (character == null) return null;
			return character.speechAudioSource != null ? character.speechAudioSource : character.GetComponent<AudioSource>();
		}



		internal static LipSyncConflict FindLipSyncConflict(AC.Char character, SpeechManager speech)
		{
			if (character == null || speech == null) return LipSyncConflict.None;
			switch (speech.lipSyncMode)
			{
				case LipSyncMode.FromSpeechText:
				case LipSyncMode.ReadPamelaFile:
				case LipSyncMode.ReadSapiFile:
				case LipSyncMode.ReadPapagayoFile:
				case LipSyncMode.Salsa2D:
					break;
				default:
					return LipSyncConflict.None;
			}

			if (speech.lipSyncOutput == LipSyncOutput.PortraitAndGameObject)
			{
				Shapeable shapeable = character.GetShapeable();
				if (shapeable != null && shapeable.GetGroup(character.lipSyncGroupID) != null) return LipSyncConflict.BlendShapes;
				if (!string.IsNullOrEmpty(character.phonemeParameter) && character.GetAnimator() != null)
					return LipSyncConflict.AnimatorParameter;
				return LipSyncConflict.None;
			}
			if (speech.lipSyncOutput == LipSyncOutput.GameObjectTexture
			    && character.GetComponentInChildren<LipSyncTexture>(true) != null)
				return LipSyncConflict.Texture;
			return LipSyncConflict.None;
		}


		internal static string Driven(LipSyncConflict conflict)
		{
			switch (conflict)
			{
				case LipSyncConflict.BlendShapes: return "its blendshapes, through the Shapeable's phoneme shape group";
				case LipSyncConflict.AnimatorParameter: return "its Animator, through the phoneme integer parameter";
				case LipSyncConflict.Texture: return "its Lip Sync Texture";
				default: return string.Empty;
			}
		}

		internal static void WarnLipSyncOnce(FaceCueAdventureCreatorBridge bridge)
		{
			if (!Application.isPlaying || bridge == null) return;
			AC.Char character = bridge.AdventureCreatorCharacter;
			LipSyncConflict conflict = FindLipSyncConflict(character, KickStarter.speechManager);
			if (conflict == LipSyncConflict.None || !_lipSyncWarned.Add(character)) return;
			FaceCueConsole.Warning(
				"Adventure Creator Lip Sync Drives the Face of Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(bridge)) + ".",
				"The Speech Manager's lip sync is set to " + FaceCueConsole.Value(KickStarter.speechManager.lipSyncMode.ToString()) +
				" with its output reaching the character, and Adventure Creator moves " + Driven(conflict) +
				", the same face FaceCue moves, so the two fight over the mouth. Set the Speech Manager's lip sync to Off, " +
				"or its output to Portrait, to leave the 3D face to FaceCue.",
				bridge);
		}

		internal static void WarnVoiceAwayOnce(FaceCueAdventureCreatorBridge bridge, AudioSource played, int lineId)
		{
			AudioSource followed = FollowedBy(bridge);
			if (played == null || followed == null || played == followed || !_voiceWarned.Add((bridge, played))) return;
			FaceCueConsole.Warning(
				"Line " + FaceCueConsole.Value(lineId) + " for Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(bridge)) +
				" Plays Away From FaceCue's Audio Source.",
				"Adventure Creator plays it on " + FaceCueConsole.Value(played.name) + ", but FaceCue follows " +
				FaceCueConsole.Value(followed.name) + " on this character, so the mouth stays still. Set the character's " +
				"Speech Audio Source back to the one FaceCue follows, or turn on Follow Shared Voice Sources on its bridge.",
				bridge);
		}

		internal static void ResetForTests()
		{
			_lipSyncWarned.Clear();
			_voiceWarned.Clear();
		}
	}
}
#endif
