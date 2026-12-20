// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Integrations.Fmod;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	[CustomEditor(typeof(FaceCueFmodBridge), editorForChildClasses: true)]
	[CanEditMultipleObjects]
	internal class FaceCueFmodBridgeEditor : UnityEditor.Editor
	{
		private const string Subtitle = "Lets this character speak lines played through FMOD";

		private const string Description =
			"Lets this character speak lines played through FMOD.\n\n" +
			"FMOD plays a voice in its own engine, so the character has no Audio Source to follow. The bridge is the " +
			"character's Voice Source instead, and the character speaks a line for as long as its voice sounds.\n\n" +
			"From your code, call Speak with a line's key to play it through the Dialogue Event below, or Follow for an " +
			"event the game plays itself.";

		private static readonly EnumSegment[] CueNameSegments =
		{
			new EnumSegment((int)FmodCueName.FromAudioFile, "From Audio File"),
			new EnumSegment((int)FmodCueName.FromKey, "From Key"),
			new EnumSegment((int)FmodCueName.Custom, "Custom"),
		};

		private static readonly EnumSegment[] FollowedVoiceSegments =
		{
			new EnumSegment((int)FmodFollowedVoice.AllBakedFiles, "All Baked Files"),
			new EnumSegment((int)FmodFollowedVoice.PrefixedFiles, "Prefixed Files"),
		};

		private static readonly EnumSegment[] VoiceMemorySegments =
		{
			new EnumSegment((int)FmodVoiceMemory.Auto, "Auto"),
			new EnumSegment((int)FmodVoiceMemory.WholeLine, "Whole Line"),
			new EnumSegment((int)FmodVoiceMemory.Streamed, "Streamed"),
		};

		private SerializedProperty _character;
		private SerializedProperty _dialogueEvent;
		private SerializedProperty _cueName;
		private SerializedProperty _voiceMemory;
		private SerializedProperty _followedVoice;
		private SerializedProperty _voicePrefix;


		private readonly List<SerializedProperty> _ownFields = new List<SerializedProperty>();

		private void OnEnable()
		{
			_character = serializedObject.FindProperty("_character");
			_dialogueEvent = serializedObject.FindProperty("_dialogueEvent");
			_cueName = serializedObject.FindProperty("_cueName");
			_voiceMemory = serializedObject.FindProperty("_voiceMemory");
			_followedVoice = serializedObject.FindProperty("_followedVoice");
			_voicePrefix = serializedObject.FindProperty("_voicePrefix");

			_ownFields.Clear();
			SerializedProperty walk = serializedObject.GetIterator();
			for (bool enter = true; walk.NextVisible(enter); enter = false)
			{
				string path = walk.propertyPath;
				if (path == "m_Script" || path == "_character" || path == "_dialogueEvent" || path == "_cueName"
				    || path == "_voiceMemory" || path == "_followedVoice" || path == "_voicePrefix") continue;
				_ownFields.Add(walk.Copy());
			}
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueEditorDrawers.WindowHeader("FaceCue FMOD Bridge", Subtitle);

				FaceCueEditorDrawers.BodyOrPlaceholder(() =>
				{
					FaceCueEditorDrawers.InfoBox(Description, MessageType.Info, FieldTier.Basic);
					if (!serializedObject.isEditingMultipleObjects) FaceCueSourceChecks.Draw(target);

					FaceCueEditorDrawers.Field(_character, "Character", FieldTier.Basic);
					if (_dialogueEvent != null)
						FaceCueEditorDrawers.Field(_dialogueEvent, "Dialogue Event", FieldTier.Basic);
					FaceCueEditorDrawers.EnumDropdownField(_cueName, "Cue Name", CueNameSegments, FieldTier.Basic);
					FaceCueEditorDrawers.EnumDropdownField(_followedVoice, "Followed Voice", FollowedVoiceSegments, FieldTier.Advanced);

					if (_followedVoice.hasMultipleDifferentValues || _followedVoice.intValue == (int)FmodFollowedVoice.PrefixedFiles)
						FaceCueEditorDrawers.Field(_voicePrefix, "Voice Prefix", FieldTier.Advanced);
					FaceCueEditorDrawers.EnumDropdownField(_voiceMemory, "Voice Memory", VoiceMemorySegments, FieldTier.Expert);

					for (int i = 0; i < _ownFields.Count; i++)
						FaceCueEditorDrawers.Field(_ownFields[i], _ownFields[i].displayName, FieldTier.Basic);
				});
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}
	}
}
#endif
