// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Integrations.BoZo;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	[CustomEditor(typeof(FaceCueBoZoBridge))]
	[CanEditMultipleObjects]
	internal class FaceCueBoZoBridgeEditor : UnityEditor.Editor
	{
		private const string Subtitle = "Lets FaceCue drive this BoZo character's face";

		private const string Description =
			"Lets FaceCue drive this BoZo character's face, whether BoZo builds it while the game runs or it was saved as a " +
			"prefab. FaceCue drives it as it drives any other character's face: speech, expressions, the eyes, and the head " +
			"that moves with speech. Each time BoZo rebuilds the character, FaceCue finds the face again.\n\n" +
			"While FaceCue drives the character, BoZo's own face animation is held back so the two don't fight over the " +
			"face. Face Animation below decides whether BoZo's expressions still show.";

		private static readonly EnumSegment[] FaceAnimationSegments =
		{
			new EnumSegment((int)FaceCueCharacterBuilderBridge.FaceAnimationHandling.PushExpressions, "Push Expressions"),
			new EnumSegment((int)FaceCueCharacterBuilderBridge.FaceAnimationHandling.Mute, "Mute"),
		};

		private const string FaceShapesTooltip = "How many of BoZo's face shapes FaceCue can drive on this character.";

		private const string ExpressionsTooltip =
			"How many of BoZo's expression sets FaceCue can show on this character when Face Animation is Push Expressions.";

		private SerializedProperty _character;
		private SerializedProperty _face;
		private SerializedProperty _editorStandIn;
		private SerializedProperty _faceAnimation;

#if FACECUE_BOZO

		private Mesh _keptMesh;
		private bool _keptFromStandIn;
		private int _keptExpressions = -1;
		private int _faceShapes;
		private string _shapesText;
		private string _expressionsText;


		private bool _keptOnCharacter;
#endif

		private void OnEnable()
		{
			_character = serializedObject.FindProperty("_character");
			_face = serializedObject.FindProperty("_face");
			_editorStandIn = serializedObject.FindProperty("_editorStandIn");
			_faceAnimation = serializedObject.FindProperty("_faceAnimation");
#if FACECUE_BOZO
			var bridge = target as FaceCueBoZoBridge;
			_keptOnCharacter = bridge != null && FaceCueBoZoBridge.FindOutfitSystem(bridge.transform) != null;
#endif
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			FaceCueEditorDrawers.BeginThemedInspector();
			try
			{
				FaceCueEditorDrawers.WindowHeader("FaceCue BoZo Bridge", Subtitle);

				FaceCueEditorDrawers.BodyOrPlaceholder(() =>
				{
					FaceCueEditorDrawers.InfoBox(Description, MessageType.Info, FieldTier.Basic);
					if (!serializedObject.isEditingMultipleObjects) FaceCueSourceChecks.Draw(target);
#if FACECUE_BOZO

					var bridge = (FaceCueBoZoBridge)target;
					KeepReadouts(bridge);
					if (_faceShapes == 0 && !_keptOnCharacter) return;

					FaceCueEditorDrawers.Field(_character, "Character", FieldTier.Basic);
					FaceCueEditorDrawers.Field(_face, "Face", FieldTier.Basic);
					FaceCueEditorDrawers.Field(_editorStandIn, "Editor Stand-In", FieldTier.Basic);
					FaceCueEditorDrawers.EnumDropdownField(_faceAnimation, "Face Animation", FaceAnimationSegments, FieldTier.Basic);
					FaceCueEditorDrawers.ReadOnlyTextRow("Face Shapes", _shapesText, FieldTier.Basic, tooltip: FaceShapesTooltip);
					FaceCueEditorDrawers.ReadOnlyTextRow("BoZo Expressions", _expressionsText, FieldTier.Basic,
						tooltip: ExpressionsTooltip);
#endif
				});
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

#if FACECUE_BOZO
		private void KeepReadouts(FaceCueBoZoBridge bridge)
		{
			SkinnedMeshRenderer face = bridge.FaceRenderer;
			Mesh mesh = face != null ? face.sharedMesh : null;
			bool fromStandIn = !Application.isPlaying && bridge.EditorStandIn != null;
			int expressions = bridge.ExpressionSetCount;
			if (_shapesText != null && ReferenceEquals(mesh, _keptMesh) && fromStandIn == _keptFromStandIn &&
			    expressions == _keptExpressions)
				return;

			_keptMesh = mesh;
			_keptFromStandIn = fromStandIn;
			_keptExpressions = expressions;
			_faceShapes = CountFaceShapes(mesh);
			_shapesText = _faceShapes == 0 ? "Not built yet"
				: fromStandIn ? _faceShapes + " shapes, from the stand-in"
				: _faceShapes + " shapes";
			_expressionsText = expressions == 0 ? "None found"
				: expressions == 1 ? "1 expression set"
				: expressions + " expression sets";
		}


		private static int CountFaceShapes(Mesh mesh)
		{
			if (mesh == null) return 0;
			int count = 0;
			for (int i = 0; i < mesh.blendShapeCount; i++)
				if (mesh.GetBlendShapeName(i).IndexOf("Expression_", System.StringComparison.Ordinal) >= 0) count++;
			return count;
		}
#endif
	}
}
#endif
