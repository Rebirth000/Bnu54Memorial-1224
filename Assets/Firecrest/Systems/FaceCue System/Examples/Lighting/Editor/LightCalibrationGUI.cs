// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Calibrate Here, shared by the Analytic and Measured light source inspectors so the two read
// the same. Nobody can type a light scale from first principles, but anyone can stand somewhere
// and say what it is like, so the inspector asks that and works the calibration out from the
// reading. Standard sets how bright an ordinary room reads, Moonlight and Direct Sun optionally
// set what the darkest and brightest scenes mean.

#if UNITY_EDITOR
using System;
using System.Globalization;
using Firecrest.Systems.FaceCue.Integrations.Lighting;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// Draws the reading and calibration rows shared by the light source inspectors, and names the
	/// everyday examples a reading is near.
	/// </summary>
	internal static class LightCalibrationGUI
	{
		const string ChoiceKeyPrefix = "FaceCueEditor.LightCalibration.";

		const string TopPointName = "A Light Into The Eyes";

		static readonly string[] PointNames = { "Moonlight", "Standard", "Direct Sun", TopPointName };

		static readonly LightCalibrationPoint[] Points =
		{
			LightCalibrationPoint.Moonlight,
			LightCalibrationPoint.Standard,
			LightCalibrationPoint.DirectSun,
			LightCalibrationPoint.LightIntoTheEyes,
		};

		const int StandardIndex = 1;

		// the widest label in the block, which sets the block's label column
		const string WidestLabel = TopPointName;

		const string ReadingLabel = "Current Reading";

		const float ButtonGap = 4f;
		const float MeasureButtonWidth = 104f;
		const float PointButtonWidth = 72f;

		const string PointTooltip =
			"The raw reading that reads as this level, in the same units as the raw figure in Current " +
			"Reading.\n\nDerived: follows Standard, at a little under half of it for Moonlight and nearly three " +
			"times it for Direct Sun, and twice Direct Sun for A Light Into The Eyes.\nCalibrated: set here with " +
			"Calibrate.";

		/// <summary>Display names for <see cref="SimpleLightSource.ExampleOrder"/>, in the same order.</summary>
		internal static readonly string[] ExampleNames =
		{
			"Total Darkness",
			"Moonlight",
			"Dim Interior",
			"Office",
			"Overcast",
			"Direct Sun",
			"A Light Shone Into The Eyes",
		};

		// how far past the brightest example a reading may sit, in tenfold steps, before it stops
		// being "about" it
		const float BeyondRangeLog = 0.5f;

		/// <summary>Draws the reading, the calibration controls and each point's reading.</summary>
		/// <param name="target">The source component, used to remember the picked point.</param>
		/// <param name="scale">The source's Standard scale property.</param>
		/// <param name="moonlight">The source's Moonlight reading property.</param>
		/// <param name="directSun">The source's Direct Sun reading property.</param>
		/// <param name="lightIntoTheEyes">The source's A Light Into The Eyes reading property.</param>
		/// <param name="defaultScale">The scale a cleared Standard goes back to.</param>
		/// <param name="readingText">What Current Reading shows.</param>
		/// <param name="hasReading">Whether there is a reading to calibrate against.</param>
		/// <param name="rawReading">The source's last reading before calibration.</param>
		/// <param name="measure">Takes a reading now, for the Measure Now button.</param>
		/// <param name="afterChange">Run after any calibration change, for a source that should re-measure.</param>
		public static void Draw(UnityEngine.Object target, SerializedProperty scale,
			SerializedProperty moonlight, SerializedProperty directSun, SerializedProperty lightIntoTheEyes,
			float defaultScale, string readingText, bool hasReading, float rawReading, Action measure,
			Action afterChange)
		{
			float savedLabelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = FaceCueInspector.LabelWidthFor(WidestLabel);
			try
			{
				DrawReadingRow(readingText, measure);

				string key = ChoiceKeyPrefix + target.GetHashCode();
				int choice = Mathf.Clamp(SessionState.GetInt(key, StandardIndex), 0, Points.Length - 1);
				LightCalibrationPoint point = Points[choice];

				LightCalibrationProblem problem = hasReading
					? LightCalibrationCurve.Check(point, rawReading, scale.floatValue, moonlight.floatValue,
						directSun.floatValue, lightIntoTheEyes.floatValue)
					: LightCalibrationProblem.NoReading;

				DrawCalibrateRow(key, choice, point, problem, scale, moonlight, directSun, lightIntoTheEyes,
					defaultScale, rawReading, afterChange);

				FaceCueInspector.Button(
					new GUIContent("Clear All Calibrations",
						"Puts Moonlight and Direct Sun back to following Standard, A Light Into The Eyes back to " +
						"following Direct Sun, and Standard back to the default."),
					() =>
					{
						moonlight.floatValue = 0f;
						directSun.floatValue = 0f;
						lightIntoTheEyes.floatValue = 0f;
						scale.floatValue = defaultScale;
						scale.serializedObject.ApplyModifiedProperties();
						afterChange?.Invoke();
					});

				// a missing reading already shows in Current Reading, so only a refusal gets words
				string problemText = ProblemText(problem);
				if (problemText != null)
					FaceCueInspector.InfoBox(problemText, MessageType.None);

				float standardRaw = scale.floatValue > 0f ? LightLevels.Standard / scale.floatValue : 0f;

				float moonlightRaw = LightCalibrationCurve.MoonlightRaw(scale.floatValue, moonlight.floatValue);
				FaceCueInspector.ReadOnlyTextRow("Moonlight",
					(Mathf.Approximately(moonlightRaw, moonlight.floatValue) ? "Calibrated: " : "Derived: ") +
					Raw(moonlightRaw),
					FaceCueInspectorTier.Basic, tooltip: PointTooltip);

				FaceCueInspector.ReadOnlyTextRow("Standard",
					Mathf.Approximately(scale.floatValue, defaultScale)
						? "Default: " + Raw(standardRaw)
						: "Calibrated: " + Raw(standardRaw),
					FaceCueInspectorTier.Basic, tooltip: PointTooltip);

				float directSunRaw = LightCalibrationCurve.DirectSunRaw(scale.floatValue, directSun.floatValue);
				FaceCueInspector.ReadOnlyTextRow("Direct Sun",
					(Mathf.Approximately(directSunRaw, directSun.floatValue) ? "Calibrated: " : "Derived: ") +
					Raw(directSunRaw),
					FaceCueInspectorTier.Basic, tooltip: PointTooltip);

				float topRaw = LightCalibrationCurve.LightIntoTheEyesRaw(scale.floatValue, directSun.floatValue,
					lightIntoTheEyes.floatValue);
				FaceCueInspector.ReadOnlyTextRow(TopPointName,
					(Mathf.Approximately(topRaw, lightIntoTheEyes.floatValue) ? "Calibrated: " : "Derived: ") +
					Raw(topRaw),
					FaceCueInspectorTier.Basic, tooltip: PointTooltip);
			}
			finally
			{
				EditorGUIUtility.labelWidth = savedLabelWidth;
			}
		}

		// Current Reading and Measure Now on one row
		static void DrawReadingRow(string readingText, Action measure)
		{
			float height = Mathf.Max(FaceCueInspector.ReadOnlyTextRowHeight(), FaceCueInspector.ButtonRowHeight());
			Rect row = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true));

			var value = new Rect(row.x, row.y, row.width - MeasureButtonWidth - ButtonGap, row.height);
			var button = new Rect(row.xMax - MeasureButtonWidth, row.y, MeasureButtonWidth, row.height);

			FaceCueInspector.ReadOnlyTextRow(value, ReadingLabel, readingText, FaceCueInspectorTier.Basic,
				"What the light source reads here now, and in brackets its raw reading before calibration.");
			FaceCueInspector.Button(button,
				new GUIContent("Measure Now", "Takes a reading immediately. Works without entering play mode."),
				() => measure?.Invoke());
		}

		// the point picker with its Calibrate and Clear buttons on one row
		static void DrawCalibrateRow(string key, int choice, LightCalibrationPoint point,
			LightCalibrationProblem problem, SerializedProperty scale, SerializedProperty moonlight,
			SerializedProperty directSun, SerializedProperty lightIntoTheEyes, float defaultScale, float rawReading,
			Action afterChange)
		{
			float height = Mathf.Max(FaceCueInspector.DropdownFieldHeight(), FaceCueInspector.ButtonRowHeight());
			Rect row = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true));

			float buttons = PointButtonWidth * 2f + ButtonGap * 2f;
			var dropdown = new Rect(row.x, row.y, row.width - buttons, row.height);
			var calibrate = new Rect(row.xMax - PointButtonWidth * 2f - ButtonGap, row.y, PointButtonWidth, row.height);
			var clear = new Rect(row.xMax - PointButtonWidth, row.y, PointButtonWidth, row.height);

			FaceCueInspector.DropdownField(dropdown, "Calibrate", PointNames,
				() => PointNames[choice],
				picked =>
				{
					int index = Array.IndexOf(PointNames, picked);
					if (index >= 0) SessionState.SetInt(key, index);
				},
				FaceCueInspectorTier.Basic,
				"What the place the character is standing in is like. Standard sets how bright an " +
				"ordinary room reads. Moonlight and Direct Sun are optional and set what the darkest " +
				"and brightest scenes mean, so a scene lit brightly but meant as night can be " +
				"calibrated as Moonlight. A Light Into The Eyes is optional too, and sets the brightest " +
				"the character should ever see, such as a torch shone at the face. The calibration " +
				"holds wherever this component is used.");

			using (new EditorGUI.DisabledScope(problem != LightCalibrationProblem.None))
			{
				FaceCueInspector.Button(calibrate,
					new GUIContent("Calibrate", "Takes the current reading as the level chosen on the left."),
					() =>
					{
						switch (point)
						{
							case LightCalibrationPoint.Moonlight: moonlight.floatValue = rawReading; break;
							case LightCalibrationPoint.DirectSun: directSun.floatValue = rawReading; break;
							case LightCalibrationPoint.LightIntoTheEyes: lightIntoTheEyes.floatValue = rawReading; break;
							default: scale.floatValue = LightLevels.Standard / rawReading; break;
						}
						scale.serializedObject.ApplyModifiedProperties();
						afterChange?.Invoke();
					});
			}

			FaceCueInspector.Button(clear,
				new GUIContent("Clear", "Removes the level chosen on the left. Standard goes back to the default."),
				() =>
				{
					switch (point)
					{
						case LightCalibrationPoint.Moonlight: moonlight.floatValue = 0f; break;
						case LightCalibrationPoint.DirectSun: directSun.floatValue = 0f; break;
						case LightCalibrationPoint.LightIntoTheEyes: lightIntoTheEyes.floatValue = 0f; break;
						default: scale.floatValue = defaultScale; break;
					}
					scale.serializedObject.ApplyModifiedProperties();
					afterChange?.Invoke();
				});
		}

		static string ProblemText(LightCalibrationProblem problem)
		{
			switch (problem)
			{
				case LightCalibrationProblem.TotalDarkness:
					return "This spot measures as total darkness, so there is nothing to calibrate against. " +
					       "Stand the character somewhere lit.";
				case LightCalibrationProblem.MoonlightNotDarker:
					return "This spot measures no darker than Standard. Moonlight has to be darker.";
				case LightCalibrationProblem.DirectSunNotBrighter:
					return "This spot measures no brighter than Standard. Direct Sun has to be brighter.";
				case LightCalibrationProblem.StandardOutsideTheExtremes:
					return "This spot measures outside the levels already set. Calibrate Standard somewhere " +
					       "between Moonlight and Direct Sun, or clear them first.";
				case LightCalibrationProblem.LightIntoTheEyesNotBrighter:
					return "This spot measures no brighter than Direct Sun. A Light Into The Eyes has to be brighter.";
				case LightCalibrationProblem.DirectSunNotDarker:
					return "This spot measures no darker than the level set for A Light Into The Eyes. Direct Sun " +
					       "has to be darker, or clear that level first.";
				default:
					return null;
			}
		}

		/// <summary>The Current Reading text: the reading in candela per square metre, then the raw one.</summary>
		/// <param name="luminance">The calibrated reading.</param>
		/// <param name="raw">The same reading before calibration.</param>
		public static string ReadingText(float luminance, float raw)
			=> Luminance(luminance) + " cd/m2 (" + Raw(raw) + ")";

		static string Luminance(float value)
			=> value < 1f
				? value.ToString("0.#####", CultureInfo.InvariantCulture)
				: value.ToString("0", CultureInfo.InvariantCulture);

		// about three significant figures in plain decimals, since raw readings run from tiny to large
		// with no fixed unit, and a reader should never meet scientific notation here
		static string Raw(float value)
		{
			if (value >= 100f) return value.ToString("0", CultureInfo.InvariantCulture);
			if (value >= 1f) return value.ToString("0.##", CultureInfo.InvariantCulture);
			if (value <= 0f) return "0";

			int decimals = Mathf.Clamp(2 - Mathf.FloorToInt(Mathf.Log10(value)), 3, 9);
			return value.ToString("0." + new string('#', decimals), CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// A reading as a value in candela per square metre, with the nearest everyday example.
		/// </summary>
		/// <param name="luminance">A calibrated reading.</param>
		public static string DescribeReading(float luminance)
		{
			string value = Luminance(luminance) + " cd/m2";
			if (luminance <= 0f) return value + ", " + ExampleNames[0];

			float log = Mathf.Log10(luminance);
			var examples = SimpleLightSource.ExampleOrder;

			int last = examples.Count - 1;
			float brightest = Mathf.Log10(SimpleLightSource.LuminanceFor(examples[last], 0f));
			if (log > brightest + BeyondRangeLog) return value + ", brighter than " + ExampleNames[last];

			int nearest = 0;
			float nearestGap = float.MaxValue;
			for (int i = 0; i < examples.Count; i++)
			{
				float gap = Mathf.Abs(log - Mathf.Log10(SimpleLightSource.LuminanceFor(examples[i], 0f)));
				if (gap >= nearestGap) continue;

				nearestGap = gap;
				nearest = i;
			}

			return value + ", about " + ExampleNames[nearest];
		}
	}
}
#endif
