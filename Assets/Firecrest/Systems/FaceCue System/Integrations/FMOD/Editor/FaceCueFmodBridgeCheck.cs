// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Integrations.Fmod;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	internal sealed class FaceCueFmodBridgeCheck : IFaceCueCharacterCheck
	{
		private const string VoiceSlot = "_voiceSource";

		public Type ComponentType => typeof(FaceCueFmodBridge);

		public string DisplayLabel(Component component) => "FMOD Bridge";

		public void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueFmodBridge)component;
			if (!bridge.enabled || !bridge.gameObject.activeSelf) return;

#if !FACECUE_FMOD
			issues.Add(FaceCueSourceIssue.Warning("The FMOD integration is off, so the FMOD Bridge does nothing.")
				.WithExplanation("FMOD Integration Off",
					"FaceCue's FMOD integration is off in the FaceCue Hub, so this bridge neither plays nor follows a voice, " +
					"and the character's mouth stays still through its FMOD lines.\n\nThe integration turns on by itself " +
					"when FMOD for Unity is in the project. If it already is, refresh the integrations.")
				.WithButton("Refresh Integrations", FaceCueDefineProvider.Refresh));
			return;
#else
			FaceCueBrain brain = bridge.Character;
			if (brain == null)
			{
				issues.Add(FaceCueSourceIssue.Warning("No FaceCue Brain is on this object or above it.")
					.WithExplanation("No Character to Voice",
						"The bridge voices the character whose FaceCue Brain is on its object or above it, or the one " +
						"assigned as its Character. There is neither, so it has no character to voice.\n\n" +
						"Add the bridge to the character, or assign its Character."));
				return;
			}

			var speaker = brain.GetComponent<SpeakerContext>();
			if (speaker == null) return;
			object current = VoiceSource(speaker);
			if (ReferenceEquals(current, bridge)) return;


			if (current == null)
			{
				issues.Add(FaceCueSourceIssue.Info("The Voice Source is empty, so the bridge takes it when the game starts."));
				return;
			}

			issues.Add(FaceCueSourceIssue.Warning("The FMOD Bridge isn't the character's Voice Source.")
				.WithExplanation("Not the Voice Source",
					"A voice FaceCue doesn't play through Unity, such as one played through FMOD, reaches the character " +
					"through the Voice Source, under Core References on its FaceCue Brain. That is " +
					Braced(NameOf(current)) + ", so the mouth never follows the lines this bridge plays.\n\n" +
					"Make this bridge the Voice Source instead, or switch it off if you keep it as a spare.")
				.WithButton("Make It the Voice Source", () => MakeItTheVoiceSource(speaker, bridge)));
#endif
		}


		private static object VoiceSource(SpeakerContext speaker)
		{
			if (Application.isPlaying) return speaker.VoiceSource;
			Object held = new SerializedObject(speaker).FindProperty(VoiceSlot)?.FindPropertyRelative("_object")
				?.objectReferenceValue;
			return held != null ? held : null;
		}

		private static void MakeItTheVoiceSource(SpeakerContext speaker, FaceCueFmodBridge bridge)
		{
			if (speaker == null || bridge == null) return;
			FaceCuePrefabSafeEdit.EditComponent(speaker, "Make It the Voice Source", so =>
			{
				SerializedProperty slot = so.FindProperty(VoiceSlot)?.FindPropertyRelative("_object");
				if (slot != null) slot.objectReferenceValue = bridge;
			});
			if (!EditorUtility.IsPersistent(speaker)) speaker.SetVoiceSource(bridge);
		}

		private static string NameOf(object source) =>
			source is Object unityObject ? unityObject.name : FaceCueComponentNames.Display(source.GetType());

		private static string Braced(string value) => "{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";
	}
}
#endif
