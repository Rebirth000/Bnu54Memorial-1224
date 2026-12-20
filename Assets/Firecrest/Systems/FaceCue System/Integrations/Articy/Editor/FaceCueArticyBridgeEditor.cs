// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	[CustomEditor(typeof(FaceCueArticyBridge))]
	[CanEditMultipleObjects]
	internal sealed class FaceCueArticyBridgeEditor : FaceCueDialogueToolBridgeEditor
	{
		private SerializedProperty _entity;
		private SerializedProperty _followSharedVoiceSources;

		protected override string Subtitle => "Tells FaceCue what articy:draft knows about this character's conversations";

		protected override void OnEnable()
		{
			base.OnEnable();
			_entity = serializedObject.FindProperty("_entity");
			_followSharedVoiceSources = serializedObject.FindProperty("_followSharedVoiceSources");
		}

		protected override void DrawToolRows()
		{
			FaceCueInspector.Field(_entity, "Entity", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_followSharedVoiceSources, "Follow Shared Voice Sources", FaceCueInspectorTier.Advanced);
		}
	}
}
#endif
