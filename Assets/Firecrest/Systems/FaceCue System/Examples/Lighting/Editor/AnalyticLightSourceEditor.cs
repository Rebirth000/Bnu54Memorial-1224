// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for the example AnalyticLightSource. Mirrors the shape of
// SimpleLightSourceEditor: WindowHeader, the sampling and calibration groups, the
// realtime-light and occlusion groups, the active toggle, and a foldable Internal
// Status that reads live provider state.

#if UNITY_EDITOR
using System.Globalization;
using Firecrest.Systems.FaceCue.Integrations.Lighting;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// CustomEditor for <see cref="AnalyticLightSource"/>. Renders the modelled ILightSource
	/// implementation with a window header, its sampling, calibration, realtime-light and
	/// occlusion groups, the active toggle, and a foldable Internal Status section.
	/// </summary>
	[CustomEditor(typeof(AnalyticLightSource))]
	[CanEditMultipleObjects]
	public class AnalyticLightSourceEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.AnalyticLightSource.";

		SerializedProperty _eye;
		SerializedProperty _facingBias;
		SerializedProperty _calibration;
		SerializedProperty _moonlightReading;
		SerializedProperty _directSunReading;
		SerializedProperty _lightIntoTheEyesReading;
		SerializedProperty _includeBakedAndAmbient;
		SerializedProperty _lightLayers;
		SerializedProperty _ignoredLights;
		FaceCueInspectorList _ignoredList;
		SerializedProperty _sampleRateHz;
		SerializedProperty _includeRealtimeLights;
		SerializedProperty _maxLights;
		SerializedProperty _lightSearchInterval;
		SerializedProperty _checkOcclusion;
		SerializedProperty _occluders;
		SerializedProperty _active;

		void OnEnable()
		{
			_eye                   = serializedObject.FindProperty("_eye");
			_facingBias            = serializedObject.FindProperty("_facingBias");
			_calibration           = serializedObject.FindProperty("_calibration");
			_moonlightReading      = serializedObject.FindProperty("_moonlightReading");
			_directSunReading      = serializedObject.FindProperty("_directSunReading");
			_lightIntoTheEyesReading = serializedObject.FindProperty("_lightIntoTheEyesReading");
			_includeBakedAndAmbient = serializedObject.FindProperty("_includeBakedAndAmbient");
			_lightLayers           = serializedObject.FindProperty("_lightLayers");
			_ignoredLights         = serializedObject.FindProperty("_ignoredLights");
			_ignoredList = new FaceCueInspectorList(serializedObject, _ignoredLights, title: null,
				FaceCueInspectorTier.Advanced, allowAddRemove: true);
			_sampleRateHz          = serializedObject.FindProperty("_sampleRateHz");
			_includeRealtimeLights = serializedObject.FindProperty("_includeRealtimeLights");
			_maxLights             = serializedObject.FindProperty("_maxLights");
			_lightSearchInterval   = serializedObject.FindProperty("_lightSearchInterval");
			_checkOcclusion        = serializedObject.FindProperty("_checkOcclusion");
			_occluders             = serializedObject.FindProperty("_occluders");
			_active                = serializedObject.FindProperty("_active");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Analytic Light Source",
					"Example source that works out the light from the scene");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(
						"Reads the baked lighting where the character stands and adds the " +
						"realtime lights around it. Assign this component as the character's " +
						"Light Source on the FaceCue Brain.",
						MessageType.Info);
					if (!serializedObject.isEditingMultipleObjects) FaceCueInspector.NeedsAttentionSection(target);

					DrawSampling();
					DrawCalibration();
					DrawBakedAndAmbient();
					DrawRealtimeLights();
					DrawOcclusion();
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

		#region Sampling

		void DrawSampling()
		{
			FaceCueInspector.Title("Sampling", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_eye, "Eye", FaceCueInspectorTier.Basic);

					// says where an empty Eye measures, since an empty field on its own reads as
					// "not set up"
					var src = targets.Length == 1 ? target as AnalyticLightSource : null;
					if (src != null && src.EyeIsAutoResolved)
					{
						FaceCueInspector.ReadOnlyTextRow("Using",
							src.CharacterEyes != null ? "The Character's Eyes" : "This Object",
							FaceCueInspectorTier.Basic);
					}

					FaceCueInspector.Field(_facingBias, "Facing Bias",  FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_sampleRateHz, "Rate (Hz)",  FaceCueInspectorTier.Advanced);
				}));
		}

		#endregion

		#region Calibration

		void DrawCalibration()
		{
			FaceCueInspector.Title("Calibration", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					// the one number nobody can ship a correct default for, so the panel says so
					// rather than leaving an author to discover it by wondering why a character
					// rests narrow-eyed indoors
					FaceCueInspector.InfoBox(
						"Set this once for your project: stand a character somewhere ordinary, " +
						"Measure Now, and Calibrate as Standard. The other levels are optional.",
						MessageType.None);

					var src = targets.Length == 1 ? target as AnalyticLightSource : null;
					if (src == null)
					{
						FaceCueInspector.ReadOnlyTextRow("Current Reading", "One at a time", FaceCueInspectorTier.Basic);
						return;
					}

					// works outside play mode, since nothing here needs the game running. that is what
					// makes calibration a couple of clicks rather than a play-tune-stop-repeat loop
					LightCalibrationGUI.Draw(src, _calibration, _moonlightReading, _directSunReading, _lightIntoTheEyesReading,
						AnalyticLightSource.DefaultCalibration, ReadingText(src), src.HasSceneLuminance,
						src.RawReading,
						() =>
						{
							src.SampleNow();
							Repaint();
						},
						src.SampleNow);
				}));
		}

		static string ReadingText(AnalyticLightSource src)
		{
			if (!src.isActiveAndEnabled) return "Component Disabled";
			if (!src.Active) return "Stood Down";
			if (!src.HasSceneLuminance) return "Not Measured Yet";

			return LightCalibrationGUI.ReadingText(src.SceneLuminance, src.RawReading);
		}

		#endregion

		#region Baked and ambient light

		void DrawBakedAndAmbient()
		{
			FaceCueInspector.Title("Baked & Ambient Light", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_includeBakedAndAmbient, "Include", FaceCueInspectorTier.Basic);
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
					FaceCueInspector.Field(_checkOcclusion, "Check", FaceCueInspectorTier.Basic);
					using (new EditorGUI.DisabledScope(!_checkOcclusion.boolValue))
						FaceCueInspector.LayerMaskField(_occluders, "Blockers", FaceCueInspectorTier.Advanced);
				}));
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
				var src = target as AnalyticLightSource;
				if (src == null) return;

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
			var src = target as AnalyticLightSource;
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
