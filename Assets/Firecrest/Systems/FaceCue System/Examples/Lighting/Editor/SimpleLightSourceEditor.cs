// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for the example SimpleLightSource. Mirrors the shape of
// SimpleStrainSourceEditor: WindowHeader, the light slider and its examples, the active
// toggle, and a foldable Internal Status that reads live provider state.

#if UNITY_EDITOR
using System.Globalization;
using Firecrest.Systems.FaceCue.Integrations.Lighting;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// CustomEditor for <see cref="SimpleLightSource"/>. Renders the example
	/// ILightSource implementation with a window header, the light slider and its named
	/// examples, the active toggle, and a foldable Internal Status section.
	/// </summary>
	[CustomEditor(typeof(SimpleLightSource))]
	[CanEditMultipleObjects]
	public class SimpleLightSourceEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.SimpleLightSource.";

		SerializedProperty _customLuminance;
		SerializedProperty _active;

		void OnEnable()
		{
			_customLuminance = serializedObject.FindProperty("_customLuminance");
			_active          = serializedObject.FindProperty("_active");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Simple Light Source",
					"Example source for the FaceCue pupil light response");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(
						"Set the light on the slider or pick an example, then assign this component " +
						"as the character's Light Source on the FaceCue Brain.",
						MessageType.Info);
					if (!serializedObject.isEditingMultipleObjects) FaceCueInspector.NeedsAttentionSection(target);

					DrawLight();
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

		#region Light

		// shared with the sensors' readings, so an example is named the same everywhere
		static string[] ExampleNames => LightCalibrationGUI.ExampleNames;

		const string CustomName = "Custom";

		void DrawLight()
		{
			FaceCueInspector.Title("Light", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					// the slider is the light, not the pupil. it runs through tenfold steps of
					// brightness, so dragging feels even from end to end
					FaceCueInspector.Field("Light",
						() => SimpleLightSource.BrightnessFor(_customLuminance.floatValue),
						v => _customLuminance.floatValue = SimpleLightSource.LuminanceAtBrightness(v),
						FaceCueInspectorTier.Basic, _customLuminance.tooltip, rangeMin: -1f, rangeMax: 1f);

					FaceCueInspector.ReadOnlyTextRow("Reports", ReportedLabel(), FaceCueInspectorTier.Basic,
						tooltip: "The brightness this source reports, and the example it matches.");

					FaceCueInspector.DropdownField("Examples", ExampleNames,
						() => ExampleNameFor(_customLuminance.floatValue),
						picked =>
						{
							int index = System.Array.IndexOf(ExampleNames, picked);
							if (index < 0) return;
							_customLuminance.floatValue = SimpleLightSource.LuminanceFor(
								SimpleLightSource.ExampleOrder[index], 0f);
						},
						FaceCueInspectorTier.Basic,
						"Sets the light to an everyday place. The slider can go anywhere between them.");
				}));
		}

		static string ExampleNameFor(float luminance)
		{
			LightPreset preset = SimpleLightSource.PresetFor(luminance);
			for (int i = 0; i < SimpleLightSource.ExampleOrder.Count; i++)
				if (SimpleLightSource.ExampleOrder[i] == preset) return ExampleNames[i];

			return CustomName;
		}

		string ReportedLabel()
		{
			if (_customLuminance.hasMultipleDifferentValues) return "Mixed";

			float luminance = _customLuminance.floatValue;

			// the range spans nine orders of magnitude, so a fixed number of decimals reads as
			// either noise at the top or nothing at all at the bottom
			string value = luminance < 1f
				? luminance.ToString("0.#####", CultureInfo.InvariantCulture)
				: luminance.ToString("0", CultureInfo.InvariantCulture);

			string example = ExampleNameFor(luminance);
			return example == CustomName ? value + " cd/m2" : value + " cd/m2, " + example;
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
				var src = target as SimpleLightSource;
				if (src == null) return;

				// two rows rather than one, unlike the strain example. there a stood-down source
				// reads 0 on every axis, so the values carry the activity report on their own.
				// here 0 is total darkness and a real thing to report, so whether the source is
				// reporting at all has to be its own row
				FaceCueInspector.ReadOnlyTextRow("Reporting",
					src.HasSceneLuminance ? "Yes" : "No", FaceCueInspectorTier.Expert);
				FaceCueInspector.ReadOnlyTextRow("Luminance",
					src.SceneLuminance.ToString("F1", CultureInfo.InvariantCulture) + " cd/m2", FaceCueInspectorTier.Expert);
			}, gateOn: FaceCueInspectorTier.Expert);
			SetFold("InternalStatus", expanded);
		}

		public override bool RequiresConstantRepaint()
		{
			if (!Application.isPlaying) return false;
			var src = target as SimpleLightSource;
			return src != null
				&& FaceCueInspector.IsComponentExpanded(src) && GetFold("InternalStatus", false);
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
