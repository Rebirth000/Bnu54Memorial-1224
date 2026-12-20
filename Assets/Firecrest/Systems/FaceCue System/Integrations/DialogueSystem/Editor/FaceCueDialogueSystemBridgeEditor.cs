// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	[CustomEditor(typeof(FaceCueDialogueSystemBridge))]
	[CanEditMultipleObjects]
	internal sealed class FaceCueDialogueSystemBridgeEditor : FaceCueDialogueToolBridgeEditor
	{
		private const string ActorTooltip = "The actor this character's Dialogue Actor names it as.";
		private const string VoiceTooltip =
			"Whether the Dialogue System plays this character's voice on the Audio Source FaceCue follows. By fallback: the " +
			"Dialogue Actor names no Audio Source, and the first one on the character happens to be FaceCue's. When it is " +
			"another, the voice plays and the mouth stays still.";

		private SerializedProperty _identity;
		private SerializedProperty _dialogueActor;
		private SerializedProperty _actor;
		private SerializedProperty _followSharedVoiceSources;

		protected override string Subtitle => "Tells FaceCue what the Dialogue System knows about this character's conversations";

		protected override void OnEnable()
		{
			base.OnEnable();
			_identity = serializedObject.FindProperty("_identity");
			_dialogueActor = serializedObject.FindProperty("_dialogueActor");
			_actor = serializedObject.FindProperty("_actor");
			_followSharedVoiceSources = serializedObject.FindProperty("_followSharedVoiceSources");
		}

		protected override void DrawToolRows()
		{
			FaceCueInspector.Field(_identity, "Identity", FaceCueInspectorTier.Basic);
			if (_identity.hasMultipleDifferentValues)
			{
				FaceCueInspector.Field(_followSharedVoiceSources, "Follow Shared Voice Sources", FaceCueInspectorTier.Advanced);
				return;
			}

			bool single = !serializedObject.isEditingMultipleObjects;
			var bridge = (FaceCueDialogueSystemBridge)target;
			if (_identity.enumValueIndex == (int)FaceCueDialogueSystemIdentity.DialogueActor)
			{
				FaceCueInspector.Field(_dialogueActor, "Dialogue Actor", FaceCueInspectorTier.Basic);
				if (single)
				{
					FaceCueInspector.ReadOnlyTextRow("Actor", DialogueSystemSetup.ActorLabel(bridge.ActorName),
						FaceCueInspectorTier.Basic, ActorTooltip);
				}
			}
			else
			{

				EditorGUILayout.PropertyField(_actor, new GUIContent("Actor", _actor.tooltip));
			}

			if (single)
				FaceCueInspector.ReadOnlyTextRow("Voice Audio Source",
					DialogueSystemSetup.VoiceRowText(bridge),
					FaceCueInspectorTier.Basic, VoiceTooltip);
			FaceCueInspector.Field(_followSharedVoiceSources, "Follow Shared Voice Sources", FaceCueInspectorTier.Advanced);
		}
	}
}
#endif
