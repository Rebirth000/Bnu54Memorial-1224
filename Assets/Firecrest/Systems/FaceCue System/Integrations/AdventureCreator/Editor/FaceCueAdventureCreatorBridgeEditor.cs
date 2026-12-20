// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	[CustomEditor(typeof(FaceCueAdventureCreatorBridge))]
	[CanEditMultipleObjects]
	internal sealed class FaceCueAdventureCreatorBridgeEditor : FaceCueDialogueToolBridgeEditor
	{
		private const string VoiceTooltip =
			"Whether Adventure Creator plays this character's voice on the Audio Source FaceCue follows. When they differ, " +
			"the mouth follows each line there while Follow Shared Voice Sources is on, and stays still while it is off.";

		private SerializedProperty _character;
		private SerializedProperty _expressions;
		private SerializedProperty _expressionPreference;
		private SerializedProperty _lineTiming;
		private SerializedProperty _followSharedVoiceSources;

		protected override string Subtitle => "Tells FaceCue what Adventure Creator knows about this character's conversations";

		protected override void OnEnable()
		{
			base.OnEnable();
			_character = serializedObject.FindProperty("_adventureCreatorCharacter");
			_expressions = serializedObject.FindProperty("_expressions");
			_expressionPreference = serializedObject.FindProperty("_expressionPreference");
			_lineTiming = serializedObject.FindProperty("_lineTiming");
			_followSharedVoiceSources = serializedObject.FindProperty("_followSharedVoiceSources");
		}

		protected override void DrawToolRows()
		{
			FaceCueInspector.Field(_character, "Adventure Creator Character", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_expressions, "Expressions", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_expressionPreference, "In Baked Lines", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_lineTiming, "Expression Timing", FaceCueInspectorTier.Advanced);
			FaceCueInspector.Field(_followSharedVoiceSources, "Follow Shared Voice Sources", FaceCueInspectorTier.Advanced);
			if (serializedObject.isEditingMultipleObjects) return;
			var bridge = (FaceCueAdventureCreatorBridge)target;
			FaceCueInspector.ReadOnlyTextRow("Voice Audio Source",
				AdventureCreatorSceneSetup.SharesVoice(bridge) ? "FaceCue's"
				: bridge.FollowSharedVoiceSources ? "Followed for each line" : "Not FaceCue's",
				FaceCueInspectorTier.Basic, VoiceTooltip);
		}
	}
}
#endif
