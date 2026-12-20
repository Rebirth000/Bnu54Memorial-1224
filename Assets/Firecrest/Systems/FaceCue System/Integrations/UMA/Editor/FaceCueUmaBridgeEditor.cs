// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Integrations.Uma;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	[CustomEditor(typeof(FaceCueUmaBridge))]
	[CanEditMultipleObjects]
	internal class FaceCueUmaBridgeEditor : UnityEditor.Editor
	{
		private const string Subtitle = "Lets FaceCue drive this UMA character's face";

		private const string Description =
			"Lets FaceCue drive this UMA character's face.\n\n" +
			"FaceCue drives it as it drives any other character's face: speech, expressions, the eyes, and the head that " +
			"moves with speech. While the bridge is on, the character carries a child named FaceCue UMA Face, which the " +
			"bridge makes each time it starts and never saves with the scene.\n\n" +
			"Character below names the FaceCue Brain the bridge works for, when it isn't on this object or above it. Eyes " +
			"picks who drives the blinks, the gaze and the head that turns with them.";

		private static readonly EnumSegment[] EyesSegments =
		{
			new EnumSegment((int)FaceCueUmaBridge.EyesOwner.Auto, "Auto"),
			new EnumSegment((int)FaceCueUmaBridge.EyesOwner.FaceCue, "FaceCue"),
			new EnumSegment((int)FaceCueUmaBridge.EyesOwner.UMA, "UMA"),
		};

		private bool _hasAvatar;
		private SerializedProperty _character;
		private SerializedProperty _eyes;

#if FACECUE_UMA

		private string _groupText;
		private string _shapesText;
		private string _keptGroup;
		private int _keptShapes = -1;
		private int _keptExpressions = -1;
#endif

		private void OnEnable()
		{
			var bridge = target as FaceCueUmaBridge;
			_hasAvatar = bridge != null && FaceCueUmaBridge.FindHost(bridge.gameObject) == bridge.gameObject;
			_character = serializedObject.FindProperty("_character");
			_eyes = serializedObject.FindProperty("_eyes");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			FaceCueEditorDrawers.BeginThemedInspector();
			try
			{
				FaceCueEditorDrawers.WindowHeader("FaceCue UMA Bridge", Subtitle);

				FaceCueEditorDrawers.BodyOrPlaceholder(() =>
				{
					FaceCueEditorDrawers.InfoBox(Description, MessageType.Info, FieldTier.Basic);
					if (!serializedObject.isEditingMultipleObjects) FaceCueSourceChecks.Draw(target);
#if FACECUE_UMA

					if (!_hasAvatar) return;
					var bridge = (FaceCueUmaBridge)target;
					FaceCueEditorDrawers.Field(_character, "Character", FieldTier.Basic);
					FaceCueEditorDrawers.EnumDropdownField(_eyes, "Eyes", EyesSegments, FieldTier.Basic);
					KeepReadouts(bridge);
					FaceCueEditorDrawers.ReadOnlyTextRow("Expression Group", _groupText, FieldTier.Basic);
					FaceCueEditorDrawers.ReadOnlyTextRow("Face Shapes", _shapesText, FieldTier.Basic);
#endif
				});
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

#if FACECUE_UMA





		internal static void SetCharacterRootHere(FaceCueUmaBridge bridge)
		{
			FaceCueBrain brain = bridge != null ? bridge.Character : null;
			if (brain == null) return;
			var brainObject = new SerializedObject(brain);
			brainObject.FindProperty("_characterRoot").objectReferenceValue = bridge.gameObject;
			brainObject.ApplyModifiedProperties();
		}

		private void KeepReadouts(FaceCueUmaBridge bridge)
		{
			string group = bridge.ExpressionGroupName;
			SkinnedMeshRenderer face = bridge.FaceRenderer;
			int shapes = face != null && face.sharedMesh != null ? face.sharedMesh.blendShapeCount : 0;
			int expressions = bridge.ExpressionCount;
			if (_groupText != null && group == _keptGroup && shapes == _keptShapes && expressions == _keptExpressions) return;

			_keptGroup = group;
			_keptShapes = shapes;
			_keptExpressions = expressions;
			_groupText = group ?? "Not found yet";
			_shapesText = shapes > 0 ? shapes + " shapes for " + expressions + " expressions" : "Not made yet";
		}
#endif
	}
}
#endif
