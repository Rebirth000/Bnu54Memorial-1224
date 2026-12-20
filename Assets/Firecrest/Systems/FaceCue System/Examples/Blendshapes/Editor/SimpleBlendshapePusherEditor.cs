// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for SimpleBlendshapePusher. Picks the shape from the renderer's own list, starts and
// stops the push, and while playing shows what is pushed beside what the shape shows, with the value the shape
// had the moment Start was pressed, so the three modes can be told apart on the same shape.

#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Blendshapes.Editor
{
	/// <summary>
	/// Custom editor for <see cref="SimpleBlendshapePusher"/>. Picks the blendshape from the renderer's own list,
	/// starts and stops the push, and shows the push and the shape side by side while playing.
	/// </summary>
	[CustomEditor(typeof(SimpleBlendshapePusher))]
	public class SimpleBlendshapePusherEditor : UnityEditor.Editor
	{
		private const float ButtonHeight = 20f;
		private const float ButtonGap = 4f;
		private const float ButtonRowRightPad = 2f;

		private static readonly GUIContent s_StartContent =
			new GUIContent("Start", "Start pushing the shape, fading the weight in.");
		private static readonly GUIContent s_StopContent =
			new GUIContent("Stop", "Fade the weight out, then stop pushing.");

		private SerializedProperty _resolver;
		private SerializedProperty _face;
		private SerializedProperty _shapeName;
		private SerializedProperty _weight;
		private SerializedProperty _mode;
		private SerializedProperty _fadeSeconds;
		private SerializedProperty _pushing;

		// the renderer's shape names, kept until the mesh changes
		private readonly List<string> _names = new List<string>();
		private Mesh _namesFor;

		// what the shape showed the moment Start was pressed, NaN until then
		private float _before = float.NaN;

		private System.Action _drawBody;
		private System.Action _drawReferences;
		private System.Action _drawShape;
		private System.Action _drawPush;
		private System.Action _drawLive;
		private System.Action _referencesRows;
		private System.Action _shapeRows;
		private System.Action _pushRows;
		private System.Action _liveRows;
		private System.Func<string> _getShape;
		private System.Action<string> _setShape;
		private System.Action _start;
		private System.Action _stop;

		private void OnEnable()
		{
			_resolver = serializedObject.FindProperty("resolver");
			_face = serializedObject.FindProperty("face");
			_shapeName = serializedObject.FindProperty("shapeName");
			_weight = serializedObject.FindProperty("weight");
			_mode = serializedObject.FindProperty("mode");
			_fadeSeconds = serializedObject.FindProperty("fadeSeconds");
			_pushing = serializedObject.FindProperty("pushing");

			_drawBody = DrawBody;
			_drawReferences = DrawReferences;
			_drawShape = DrawShape;
			_drawPush = DrawPush;
			_drawLive = DrawLive;
			_referencesRows = ReferencesRows;
			_shapeRows = ShapeRows;
			_pushRows = PushRows;
			_liveRows = LiveRows;
			_getShape = () => _shapeName.stringValue;
			_setShape = picked => _shapeName.stringValue = picked;
			_start = StartPushing;
			_stop = StopPushing;
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple Blendshape Pusher",
					"Example of moving one blendshape from code alongside FaceCue's animation");
				FaceCueInspector.BodyOrPlaceholder(_drawBody);
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		private void DrawBody()
		{
			FaceCueInspector.Title("References", null, _drawReferences);
			FaceCueInspector.Title("Shape", null, _drawShape);
			FaceCueInspector.Title("Push", null, _drawPush);
			if (Application.isPlaying) FaceCueInspector.Title("While Playing", null, _drawLive);
		}

		private void DrawReferences() => FaceCueInspector.HeadlessBox(_referencesRows);

		private void ReferencesRows()
		{
			FaceCueInspector.Field(_resolver, "Resolver", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_face, "Face", FaceCueInspectorTier.Basic);
		}

		private void DrawShape() => FaceCueInspector.HeadlessBox(_shapeRows);

		private void ShapeRows()
		{
			Mesh mesh = FaceMesh();
			if (mesh == null || mesh.blendShapeCount == 0)
			{
				FaceCueInspector.ReadOnlyTextRow("Shape", mesh == null ? "Assign a face first" : "This mesh has no blendshapes",
					FaceCueInspectorTier.Basic, _shapeName.tooltip);
				return;
			}
			RefreshNames(mesh);
			FaceCueInspector.DropdownField("Shape", _names, _getShape, _setShape, FaceCueInspectorTier.Basic, _shapeName.tooltip);
			if (_shapeName.stringValue.Length > 0 && mesh.GetBlendShapeIndex(_shapeName.stringValue) < 0)
				FaceCueInspector.InfoBox("This mesh has no blendshape named " + _shapeName.stringValue + ". Pick one from the list.",
					MessageType.Warning);
		}

		private void DrawPush() => FaceCueInspector.HeadlessBox(_pushRows);

		private void PushRows()
		{
			FaceCueInspector.Field(_weight, "Weight", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_mode, "Mode", FaceCueInspectorTier.Basic);
			FaceCueInspector.Field(_fadeSeconds, "Fade Seconds", FaceCueInspectorTier.Basic);

			bool ready = Application.isPlaying && targets.Length == 1 && ShapeIndex() >= 0;
			bool on = _pushing.boolValue;
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(EditorGUIUtility.labelWidth);
				using (new EditorGUI.DisabledScope(!ready || on))
				{
					FaceCueInspector.Button(s_StartContent,
						_start, width: 0f, height: ButtonHeight, verticalGutter: 0f);
				}
				GUILayout.Space(ButtonGap);
				using (new EditorGUI.DisabledScope(!ready || !on))
				{
					FaceCueInspector.Button(s_StopContent,
						_stop, width: 0f, height: ButtonHeight, verticalGutter: 0f);
				}
				GUILayout.Space(ButtonRowRightPad);
			}
			if (!Application.isPlaying)
				FaceCueInspector.ReadOnlyTextRow("Push", "Enter Play Mode to start", FaceCueInspectorTier.Basic);
		}

		private void DrawLive() => FaceCueInspector.HeadlessBox(_liveRows);

		private void LiveRows()
		{
			if (targets.Length != 1)
			{
				FaceCueInspector.ReadOnlyTextRow("Push", "Select one pusher", FaceCueInspectorTier.Basic);
				return;
			}
			var pusher = (SimpleBlendshapePusher)target;
			int index = ShapeIndex();
			if (pusher.resolver == null || index < 0)
			{
				FaceCueInspector.ReadOnlyTextRow("Push", pusher.resolver == null ? "No Resolver found" : "Pick a shape",
					FaceCueInspectorTier.Basic);
				return;
			}
			FaceCueInspector.ReadOnlyTextRow("Pushed Now", Weight(pusher.PushedWeight), FaceCueInspectorTier.Basic,
				"The weight the component hands FaceCue this frame, rising and falling with the fade.");
			FaceCueInspector.ReadOnlyTextRow("Shape Shows", Weight(pusher.face.GetBlendShapeWeight(index)),
				FaceCueInspectorTier.Basic, "What the shape shows on the face this frame, FaceCue's animation and the push together.");
			FaceCueInspector.ReadOnlyTextRow("Before The Push", float.IsNaN(_before) ? "Press Start" : Weight(_before),
				FaceCueInspectorTier.Basic, "What the shape showed the moment Start was pressed, before the push reached it.");
		}

		private void StartPushing()
		{
			int index = ShapeIndex();
			_before = index >= 0 ? ((SimpleBlendshapePusher)target).face.GetBlendShapeWeight(index) : float.NaN;
			_pushing.boolValue = true;
			serializedObject.ApplyModifiedProperties();
		}

		private void StopPushing()
		{
			_pushing.boolValue = false;
			serializedObject.ApplyModifiedProperties();
		}

		private Mesh FaceMesh()
		{
			var face = _face.objectReferenceValue as SkinnedMeshRenderer;
			return face != null ? face.sharedMesh : null;
		}

		private int ShapeIndex()
		{
			Mesh mesh = FaceMesh();
			return mesh != null && !_shapeName.hasMultipleDifferentValues ? mesh.GetBlendShapeIndex(_shapeName.stringValue) : -1;
		}

		private void RefreshNames(Mesh mesh)
		{
			if (mesh == _namesFor && _names.Count == mesh.blendShapeCount) return;
			_names.Clear();
			for (int i = 0; i < mesh.blendShapeCount; i++) _names.Add(mesh.GetBlendShapeName(i));
			_namesFor = mesh;
		}

		private static string Weight(float value) => value.ToString("F1", CultureInfo.InvariantCulture);

		public override bool RequiresConstantRepaint()
			=> Application.isPlaying && FaceCueInspector.IsComponentExpanded(target);
	}
}
#endif
