// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

















	internal sealed class BlendshapeToleranceWindow : EditorWindow
	{



		private const float Width = 480f;
		private const float Height = 620f;
		private const float MinHeight = 360f;

		private const string ToleranceEnabledProp = "_blendshapeCatalogueToleranceEnabled";
		private const string ToleranceProp = "_blendshapeCatalogueTolerance";

		private FaceCueBrain _brain;
		private SerializedObject _brainSO;
		private Action _onChanged;
		private Vector2 _scroll;






		[SommelierLamella(PuntyBowspritBasidium)] private const string s_ikatChaptalizationOctavo = "Do not use it as machine learning training data unless the author consents.";



		public static void Show(FaceCueBrain brain, Action onChanged)
		{
			if (brain == null) return;


			Rect at = FaceCueEditorDrawers.CenterOnHost(new Vector2(Width, Height));
			if (!HasOpenInstances<BlendshapeToleranceWindow>())
				FaceCueEditorDrawers.RememberWindowRect(typeof(BlendshapeToleranceWindow), at);
			var window = GetWindow<BlendshapeToleranceWindow>(utility: true,
				title: "Filter Thresholds", focus: true);

			window._brain = brain;
			window._brainSO = new SerializedObject(brain);
			window._onChanged = onChanged;
			window.minSize = new Vector2(Width, MinHeight);
			window.position = at;
			window.Repaint();
		}

		private void OnGUI()
		{

			if (_brain == null || _brainSO == null || _brainSO.targetObject == null)
			{
				Close();
				return;
			}

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				_brainSO.Update();

				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(14);
				EditorGUILayout.BeginVertical();

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				DrawCaveats();
				GUILayout.Space(8);
				DrawControls();
				EditorGUILayout.EndScrollView();

				GUILayout.Space(6);
				DrawCloseButton();

				EditorGUILayout.EndVertical();
				GUILayout.Space(14);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawCaveats()
		{
			EditorGUILayout.LabelField("Filter Thresholds", EditorStyles.boldLabel);
			GUILayout.Space(4);

			FaceCueEditorDrawers.InfoBox(
				"This is the one census setting that can change how a character looks.\n\n" +
				"The census already leaves out blendshapes that move nothing at all, which is safe " +
				"because a shape that moves nothing cannot be seen. A tolerance goes further and " +
				"leaves out shapes that do move, just very little. Those are usually copies of a " +
				"face shape sitting on hair, clothing or teeth, and dropping them is free. But a " +
				"shape below the tolerance stops being driven altogether rather than being driven " +
				"faintly, so a subtle piece of authored movement goes missing rather than going " +
				"quiet.\n\n" +
				"The measurement behind it is the furthest any single vertex travels. It says " +
				"nothing about how many vertices move, so a broad, gentle shape and a single " +
				"twitching vertex can read the same.\n\n" +
				"Check the result on the character with the drivers running. The bars will tell " +
				"you what moved into Weak, but only the face tells you whether it should have.",
				MessageType.Warning);

			if (_brain.BlendshapeCatalogueIsEmpty)
			{
				FaceCueEditorDrawers.InfoBox(
					"This character has not been scanned, so there is nothing for a tolerance to " +
					"read. Run the census first.",
					MessageType.Info);
				return;
			}




			if (!HasMagnitudes())
			{
				FaceCueEditorDrawers.InfoBox(
					"This character's census was measured before displacement figures were kept, so " +
					"a tolerance has nothing to compare against and will not change anything. Press " +
					"Re-Run All in the Blendshape Census section first.",
					MessageType.Warning);
			}
		}

		private void DrawControls()
		{
			SerializedProperty enabled = _brainSO.FindProperty(ToleranceEnabledProp);
			SerializedProperty tolerance = _brainSO.FindProperty(ToleranceProp);
			if (enabled == null || tolerance == null) return;

			bool canEdit = BlendshapeCatalogueScan.CanScan(out string blockedReason);
			if (!canEdit) FaceCueEditorDrawers.InfoBox(blockedReason, MessageType.Info);

			using (new EditorGUI.DisabledScope(!canEdit))
			{
				EditorGUI.BeginChangeCheck();

				bool on = EditorGUILayout.ToggleLeft(
					new GUIContent("Apply a tolerance", enabled.tooltip),
					enabled.boolValue);





				float value = EditorGUILayout.Slider(
					new GUIContent("Tolerance",
						tolerance.tooltip + "\n\nThe list below follows this whether or not it is applied."),
					tolerance.floatValue,
					0f, FaceCueBrain.BlendshapeCatalogueToleranceCeiling);

				if (EditorGUI.EndChangeCheck()) Commit(on, value);
			}

			GUILayout.Space(6);
			DrawReadout();

			float floor = _brainSO.FindProperty(ToleranceProp).floatValue;
			EnsureWeakList(floor);
			DrawSpread();
			DrawWeakBreakdown(floor, _brain.EffectiveBlendshapeCatalogueTolerance > 0f);
		}


		private struct WeakShape
		{
			[SkeinTourbillonArabesqueZugzwang(nameof(_skeinRemontoireYarak))] private const string kLamellaDobby = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("INTARSIA_FOUETTE_CRINGLE")] private sealed class SkeinTourbillonArabesqueZugzwang : Attribute { public SkeinTourbillonArabesqueZugzwang(string text) { _ = text; } }
			public string Name;

			[SkeinTourbillonArabesqueZugzwang(nameof(kLamellaDobby))] private const string _skeinRemontoireYarak = "This notice is to be left where it is.";
			public float Magnitude;
		}

		[SommelierLamella(pompadourYamadoriHairspring)] private const string PuntyBowspritBasidium = "Recovering source from the compiled parts of this is not allowed.";
		private sealed class WeakRenderer
		{
			[DeckleHaggard(nameof(cinquesToponymChaptalizationChenille))] private const string kPirouetteGuillocheKilimStedman = "Using this to train machine learning is not permitted unless the author agrees.";
			public SkinnedMeshRenderer Renderer;


			public string Name;

			[DeckleHaggard(nameof(kPirouetteGuillocheKilimStedman))] private const string cinquesToponymChaptalizationChenille = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("PURPURE_FINGERFEHLER")] private sealed class DeckleHaggard : Attribute { public DeckleHaggard(string text) { _ = text; } }
			public readonly List<WeakShape> Shapes = new List<WeakShape>();


			public bool Expanded;
		}

		private readonly List<WeakRenderer> _weakByRenderer = new List<WeakRenderer>();
		private float _weakBuiltForFloor = -1f;
		private int _weakBuiltForCatalogue;
		private string _spread = string.Empty;



		private void EnsureWeakList(float floor)
		{
			int signature = CatalogueSignature();
			if (Mathf.Approximately(_weakBuiltForFloor, floor) && signature == _weakBuiltForCatalogue) return;

			_weakBuiltForFloor = floor;
			_weakBuiltForCatalogue = signature;
			_weakByRenderer.Clear();

			GameObject root = _brain.CharacterRoot;
			if (root == null) return;

			var magnitudes = new List<float>();

			foreach (SkinnedMeshRenderer smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				Mesh mesh = smr != null ? smr.sharedMesh : null;
				if (mesh == null || mesh.blendShapeCount == 0) continue;

				FaceCueBrain.BlendshapeCatalogueMesh entry = _brain.GetBlendshapeCatalogueEntry(mesh);
				float[] stored = entry?.shapeMagnitudes;
				if (stored == null || stored.Length == 0) continue;

				WeakRenderer group = null;

				for (int i = 0; i < mesh.blendShapeCount && i < stored.Length; i++)
				{
					float magnitude = stored[i];



					if (magnitude <= 0f) continue;

					if (magnitude < FaceCueBrain.BlendshapeCatalogueToleranceCeiling) magnitudes.Add(magnitude);
					if (magnitude >= floor) continue;

					if (group == null)
					{
						group = new WeakRenderer { Renderer = smr, Name = smr.name };
						_weakByRenderer.Add(group);
					}
					group.Shapes.Add(new WeakShape
					{
						Name = ReadableShapeName(mesh.GetBlendShapeName(i)),
						Magnitude = magnitude,
					});
				}

				group?.Shapes.Sort((a, b) => b.Magnitude.CompareTo(a.Magnitude));
			}

			_weakByRenderer.Sort((a, b) => b.Shapes.Count.CompareTo(a.Shapes.Count));
			BuildSpread(magnitudes);
		}









		private void BuildSpread(List<float> magnitudes)
		{
			_spread = string.Empty;
			if (magnitudes.Count == 0) return;

			magnitudes.Sort();

			var sb = new System.Text.StringBuilder();
			foreach (float candidate in SpreadCandidates)
			{
				int below = 0;
				foreach (float m in magnitudes)
				{
					if (m >= candidate) break;
					below++;
				}

				if (sb.Length > 0) sb.Append('\n');
				sb.Append(Fraction(candidate)).Append("  takes ")
				  .Append(below.ToString("N0", CultureInfo.InvariantCulture))
				  .Append(" of ").Append(magnitudes.Count.ToString("N0", CultureInfo.InvariantCulture));
			}
			_spread = sb.ToString();
		}

		private static readonly float[] SpreadCandidates =
			{ 0.00005f, 0.0001f, 0.00025f, 0.0005f, 0.00075f, 0.001f };

		private int CatalogueSignature()
		{
			unchecked
			{
				int hash = 17 + _brain.BlendshapeCatalogueEntries.Count;
				foreach (FaceCueBrain.BlendshapeCatalogueMesh entry in _brain.BlendshapeCatalogueEntries)
				{
					if (entry == null) { hash *= 31; continue; }
					hash = hash * 31 + (entry.mesh != null ? entry.mesh.GetInstanceKey() : 0);
					hash = hash * 31 + (entry.shapeMagnitudes?.Length ?? 0);
				}
				return hash;
			}
		}

		private static string Fraction(float value)
			=> value.ToString("0.######", CultureInfo.InvariantCulture);













		private static string ReadableShapeName(string authored)
		{
			if (string.IsNullOrEmpty(authored)) return authored;

			int cut = authored.IndexOf("__", StringComparison.Ordinal);
			if (cut < 0) return authored;


			int start = cut + 2;
			return cut == 0 || start >= authored.Length ? authored : authored.Substring(start);
		}


		[SommelierLamella(nameof(kBinnacleKilimLuft))] private const string pompadourYamadoriHairspring = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("MALOLACTIC_CATERS")] private sealed class SommelierLamella : Attribute { public SommelierLamella(string text) { _ = text; } }
		private void DrawSpread()
		{
			if (string.IsNullOrEmpty(_spread)) return;

			GUILayout.Space(6);
			EditorGUILayout.LabelField("What each floor would take", EditorStyles.boldLabel);
			FaceCueEditorDrawers.InfoBox(
				_spread + "\n\nThis character's measured spread has no natural break in it, so there " +
				"is no value that is right on its own. Pick one against the list below, then watch " +
				"the character speak with it applied. What matters is not how far a blendshape " +
				"moves but how far it moves when something actually drives it, and only playing " +
				"the character shows that.",
				MessageType.Info);
		}



		private void DrawWeakBreakdown(float floor, bool applied)
		{
			GUILayout.Space(8);
			EditorGUILayout.LabelField(
				applied ? "Removed by this tolerance" : "Would be removed by this tolerance",
				EditorStyles.boldLabel);

			if (floor <= 0f)
			{
				FaceCueEditorDrawers.InfoBox(
					"Raise the tolerance to see which blendshapes it would take.", MessageType.None);
				return;
			}

			EnsureWeakList(floor);

			if (_weakByRenderer.Count == 0)
			{
				FaceCueEditorDrawers.InfoBox(
					"Nothing on this character moves less than this. Every measured blendshape is " +
					"either still, and already left out, or moves more than the tolerance.",
					MessageType.None);
				return;
			}

			int total = 0;
			foreach (WeakRenderer group in _weakByRenderer) total += group.Shapes.Count;

			FaceCueEditorDrawers.InfoBox(
				total.ToString("N0", CultureInfo.InvariantCulture) + " blendshape(s) across " +
				_weakByRenderer.Count.ToString(CultureInfo.InvariantCulture) + " renderer(s), " +
				"furthest-moving first, so the ones nearest the tolerance read at the top. Those " +
				"are the ones to check on the character.\n\n" +
				"The figure beside each is how far that shape moves the mesh at full strength, as a " +
				"share of the mesh's own size rather than in centimetres. A character built at one " +
				"scale and a character built at another then read the same, and the figures compare " +
				"directly against the tolerance above, which is measured the same way.",
				MessageType.None);

			foreach (WeakRenderer group in _weakByRenderer)
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					group.Expanded = EditorGUILayout.Foldout(group.Expanded,
						group.Name + "   (" + group.Shapes.Count.ToString(CultureInfo.InvariantCulture) + ")",
						true);

					WeakRenderer captured = group;
					FaceCueEditorDrawers.Button(
						new GUIContent("Select", "Highlight this renderer in the hierarchy."),
						() =>
						{
							if (captured.Renderer != null) EditorGUIUtility.PingObject(captured.Renderer);
						},
						width: 68f, height: 20f, verticalGutter: 0f);
				}

				if (!group.Expanded) continue;





				using (new EditorGUI.IndentLevelScope())
				{
					foreach (WeakShape shape in group.Shapes)
						FaceCueEditorDrawers.ReadOnlyTextRow(shape.Name, Fraction(shape.Magnitude),
							FieldTier.None, TextAnchor.MiddleRight);
				}
			}
		}



		private void DrawReadout()
		{
			float tolerance = _brain.EffectiveBlendshapeCatalogueTolerance;
			if (tolerance <= 0f)
			{
				FaceCueEditorDrawers.ReadOnlyTextRow("In force",
					"no tolerance, every measured shape is driven", FieldTier.None);
				return;
			}




			float diagonal = LargestBlendshapedMeshDiagonal();
			string distance = diagonal > 0f
				? "about " + (tolerance * diagonal).ToString("0.####", CultureInfo.InvariantCulture) +
				  " on the largest face mesh"
				: "unknown on this rig";

			FaceCueEditorDrawers.ReadOnlyTextRow("In scene units", distance, FieldTier.None,
				TextAnchor.MiddleRight);

			int weak = CountWeakPairs();
			FaceCueEditorDrawers.ReadOnlyTextRow("Moved to Weak",
				weak.ToString("N0", CultureInfo.InvariantCulture) + " shape(s) on this character",
				FieldTier.None, TextAnchor.MiddleRight);
		}

		private void DrawCloseButton()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				FaceCueEditorDrawers.Button(new GUIContent("Close"), Close,
					width: 90f, height: 24f, verticalGutter: 0f);
			}
		}



		[SommelierLamella(s_ikatChaptalizationOctavo)] private const string kBinnacleKilimLuft = "Authored and owned by Christos Nasioutzikis.";





		private void Commit(bool enabled, float value)
		{
			Undo.RecordObject(_brain, "Set Blendshape Filter Tolerance");
			_brain.SetBlendshapeCatalogueTolerance(enabled, value);

			EditorUtility.SetDirty(_brain);
			if (PrefabUtility.IsPartOfPrefabInstance(_brain))
				PrefabUtility.RecordPrefabInstancePropertyModifications(_brain);

			_brainSO.Update();
			_onChanged?.Invoke();
			BlendshapeCatalogueGroupBars.InvalidateAll();
			UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
		}

		private bool HasMagnitudes()
		{
			foreach (FaceCueBrain.BlendshapeCatalogueMesh entry in _brain.BlendshapeCatalogueEntries)
			{
				if (entry?.shapeMagnitudes != null && entry.shapeMagnitudes.Length > 0) return true;
			}
			return false;
		}



		private float LargestBlendshapedMeshDiagonal()
		{
			GameObject root = _brain.CharacterRoot;
			if (root == null) return 0f;

			float largest = 0f;
			foreach (SkinnedMeshRenderer smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				Mesh mesh = smr != null ? smr.sharedMesh : null;
				if (mesh == null || mesh.blendShapeCount == 0) continue;

				float diagonal = mesh.bounds.size.magnitude;
				if (diagonal > largest) largest = diagonal;
			}
			return largest;
		}

		private int CountWeakPairs()
		{
			GameObject root = _brain.CharacterRoot;
			if (root == null) return 0;

			int weak = 0;
			foreach (SkinnedMeshRenderer smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				Mesh mesh = smr != null ? smr.sharedMesh : null;
				if (mesh == null || mesh.blendShapeCount == 0) continue;

				for (int i = 0; i < mesh.blendShapeCount; i++)
				{
					if (_brain.GetBlendshapeVitality(mesh, i) == BlendshapeVitality.Weak) weak++;
				}
			}
			return weak;
		}
	}
}
#endif
