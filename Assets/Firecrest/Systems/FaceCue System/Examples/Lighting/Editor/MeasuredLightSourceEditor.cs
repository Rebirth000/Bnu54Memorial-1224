// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for the example MeasuredLightSource. Mirrors the shape of
// AnalyticLightSourceEditor so the two read as a pair, since swapping between them
// on a character is the point of shipping both.

#if UNITY_EDITOR
using System.Globalization;
using Firecrest.Systems.FaceCue.Integrations.Lighting;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// CustomEditor for <see cref="MeasuredLightSource"/>. Renders the rendered-view ILightSource
	/// implementation with a window header, its view, realtime light, occlusion, cost and calibration
	/// groups, the active toggle, and a foldable Internal Status section.
	/// </summary>
	[CustomEditor(typeof(MeasuredLightSource))]
	[CanEditMultipleObjects]
	public class MeasuredLightSourceEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.MeasuredLightSource.";

		SerializedProperty _eye;
		SerializedProperty _fieldOfView;
		SerializedProperty _viewDistance;
		SerializedProperty _visibleLayers;
		SerializedProperty _sampleRateHz;
		SerializedProperty _resolution;
		SerializedProperty _calibration;
		SerializedProperty _moonlightReading;
		SerializedProperty _directSunReading;
		SerializedProperty _lightIntoTheEyesReading;
		SerializedProperty _lightLayers;
		SerializedProperty _ignoredLights;
		FaceCueInspectorList _ignoredList;
		SerializedProperty _includeRealtimeLights;
		SerializedProperty _maxLights;
		SerializedProperty _lightSearchInterval;
		SerializedProperty _checkOcclusion;
		SerializedProperty _occluders;
		SerializedProperty _active;

		void OnEnable()
		{
			_eye           = serializedObject.FindProperty("_eye");
			_fieldOfView   = serializedObject.FindProperty("_fieldOfView");
			_viewDistance  = serializedObject.FindProperty("_viewDistance");
			_visibleLayers = serializedObject.FindProperty("_visibleLayers");
			_sampleRateHz  = serializedObject.FindProperty("_sampleRateHz");
			_resolution    = serializedObject.FindProperty("_resolution");
			_calibration   = serializedObject.FindProperty("_calibration");
			_moonlightReading = serializedObject.FindProperty("_moonlightReading");
			_directSunReading = serializedObject.FindProperty("_directSunReading");
			_lightIntoTheEyesReading = serializedObject.FindProperty("_lightIntoTheEyesReading");
			_lightLayers      = serializedObject.FindProperty("_lightLayers");
			_ignoredLights    = serializedObject.FindProperty("_ignoredLights");
			_ignoredList = new FaceCueInspectorList(serializedObject, _ignoredLights, title: null,
				FaceCueInspectorTier.Advanced, allowAddRemove: true);
			_includeRealtimeLights = serializedObject.FindProperty("_includeRealtimeLights");
			_maxLights             = serializedObject.FindProperty("_maxLights");
			_lightSearchInterval   = serializedObject.FindProperty("_lightSearchInterval");
			_checkOcclusion        = serializedObject.FindProperty("_checkOcclusion");
			_occluders             = serializedObject.FindProperty("_occluders");
			_active        = serializedObject.FindProperty("_active");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Measured Light Source",
					"Example source that renders what the character sees");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(
						"Renders the character's view a few times a second and reads back how " +
						"bright it was, so anything visible counts. Assign this component as the " +
						"character's Light Source on the FaceCue Brain.",
						MessageType.Info);
					if (!serializedObject.isEditingMultipleObjects) FaceCueInspector.NeedsAttentionSection(target);

					// worth saying up front rather than leaving someone to find it. this runs a
					// camera per character, and it is the one example in the set with a cost
					// worth thinking about before adding it to a crowd
					FaceCueInspector.InfoBox(
						"Costs a small camera render per character. Fine for characters worth the " +
						"frame time, and Analytic Light Source is the one to reach for on a crowd.",
						MessageType.Info);

					DrawView();
					DrawRealtimeLights();
					DrawOcclusion();
					DrawCost();
					DrawCalibration();
					DrawActive();
					DrawInternalStatus();
				});
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		#region View

		void DrawView()
		{
			FaceCueInspector.Title("View", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_eye, "Eye", FaceCueInspectorTier.Basic);

					// says where an empty Eye renders from, since an empty field on its own reads
					// as "not set up"
					var src = targets.Length == 1 ? target as MeasuredLightSource : null;
					if (src != null && src.EyeIsAutoResolved)
					{
						FaceCueInspector.ReadOnlyTextRow("Using",
							src.CharacterEyes != null ? "The Character's Eyes" : "This Object",
							FaceCueInspectorTier.Basic);
					}

					FaceCueInspector.Field(_fieldOfView,   "Field Of View", FaceCueInspectorTier.Basic);
					FaceCueInspector.LayerMaskField(_visibleLayers, "Can See", FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_viewDistance,  "Distance",    FaceCueInspectorTier.Advanced);
				}));
		}

		#endregion

		#region Realtime lights

		void DrawRealtimeLights()
		{
			FaceCueInspector.Title("Realtime Lights", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_includeRealtimeLights, "Include", FaceCueInspectorTier.Basic);
					using (new EditorGUI.DisabledScope(!_includeRealtimeLights.boolValue))
					{
						FaceCueInspector.LayerMaskField(_lightLayers, "Light Layers", FaceCueInspectorTier.Advanced);
						bool ignoredExpanded = GetFold("Ignored", true);
						_ignoredList.DoLayoutList("Ignore", ref ignoredExpanded, nestedBox: true);
						SetFold("Ignored", ignoredExpanded);
						FaceCueInspector.Field(_maxLights, "Most Lights", FaceCueInspectorTier.Advanced);
						FaceCueInspector.Field(_lightSearchInterval,
							"Search Every (s)", FaceCueInspectorTier.Expert);
					}
				}));
		}

		#endregion

		#region Occlusion

		void DrawOcclusion()
		{
			FaceCueInspector.Title("Occlusion", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					using (new EditorGUI.DisabledScope(!_includeRealtimeLights.boolValue))
					{
						FaceCueInspector.Field(_checkOcclusion, "Check", FaceCueInspectorTier.Basic);
						using (new EditorGUI.DisabledScope(!_checkOcclusion.boolValue))
							FaceCueInspector.LayerMaskField(_occluders, "Blockers", FaceCueInspectorTier.Advanced);
					}
				}));
		}

		#endregion

		#region Cost

		void DrawCost()
		{
			FaceCueInspector.Title("Cost", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_sampleRateHz, "Rate (Hz)",  FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_resolution,   "Resolution", FaceCueInspectorTier.Advanced);
				}));
		}

		#endregion

		#region Calibration

		void DrawCalibration()
		{
			FaceCueInspector.Title("Calibration", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.InfoBox(
						"Set this once for your project: stand a character somewhere ordinary, " +
						"Measure Now, and Calibrate as Standard. The other levels are optional.",
						MessageType.None);

					var src = targets.Length == 1 ? target as MeasuredLightSource : null;
					if (src == null)
					{
						FaceCueInspector.ReadOnlyTextRow("Current Reading", "One at a time", FaceCueInspectorTier.Basic);
						return;
					}

					// works outside play mode too, so calibrating is a couple of clicks rather than a
					// play-tune-stop-and-copy loop
					LightCalibrationGUI.Draw(src, _calibration, _moonlightReading, _directSunReading, _lightIntoTheEyesReading,
						MeasuredLightSource.DefaultCalibration, ReadingText(src), src.HasSceneLuminance,
						src.RawReading,
						() =>
						{
							_measureFailed = !src.MeasureNow();
							Repaint();
						},
						() => src.MeasureNow());

					if (_measureFailed)
						FaceCueInspector.InfoBox(
							"This render pipeline can't render the view on request, so readings only " +
							"come in play mode.",
							MessageType.Warning);
				}));
		}

		bool _measureFailed;

		static string ReadingText(MeasuredLightSource src)
		{
			if (!src.isActiveAndEnabled) return "Component Disabled";
			if (!src.Active) return "Stood Down";

			// outside play mode a reading exists only once Measure Now has taken one
			if (!src.HasSceneLuminance)
				return Application.isPlaying ? "Waiting For First Frame" : "Not Measured Yet";

			return LightCalibrationGUI.ReadingText(src.SceneLuminance, src.RawReading);
		}

		#endregion

		#region Active

		void DrawActive()
		{
			FaceCueInspector.Title("Active", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_active, "Active", FaceCueInspectorTier.Basic);
				}));
		}

		#endregion

		#region Internal Status

		void DrawInternalStatus()
		{
			bool expanded = GetFold("InternalStatus", false);
			FaceCueInspector.Section("Internal Status", ref expanded, () =>
			{
				var src = target as MeasuredLightSource;
				if (src == null) return;

				if (!Application.isPlaying)
				{
					FaceCueInspector.ReadOnlyTextRow(
						"Reporting", "Play Mode Only", FaceCueInspectorTier.Expert);
					return;
				}

				FaceCueInspector.ReadOnlyTextRow("Reporting",
					src.HasSceneLuminance ? "Yes" : "No", FaceCueInspectorTier.Expert);
				FaceCueInspector.ReadOnlyTextRow("Luminance",
					src.SceneLuminance.ToString("0.##", CultureInfo.InvariantCulture) + " cd/m2", FaceCueInspectorTier.Expert);
				FaceCueInspector.ReadOnlyTextRow("Lights Tracked",
					src.TrackedLightCount.ToString(), FaceCueInspectorTier.Expert);
			}, gateOn: FaceCueInspectorTier.Expert);
			SetFold("InternalStatus", expanded);
		}

		// not gated on the Internal Status fold: the reading sits in the body, so it
		// has to keep up whenever the component is open and the game is moving
		public override bool RequiresConstantRepaint()
		{
			if (!Application.isPlaying) return false;
			var src = target as MeasuredLightSource;
			return src != null && FaceCueInspector.IsComponentExpanded(src);
		}

		#endregion

		#region Fold state

		bool GetFold(string sectionKey, bool defaultValue)
			=> FaceCueInspector.GetFold(FaceCueInspector.FoldKey(FoldKeyPrefix, target, ".", sectionKey), defaultValue);

		void SetFold(string sectionKey, bool expanded)
			=> FaceCueInspector.SetFold(FaceCueInspector.FoldKey(FoldKeyPrefix, target, ".", sectionKey), expanded);

		#endregion
	}
}
#endif
