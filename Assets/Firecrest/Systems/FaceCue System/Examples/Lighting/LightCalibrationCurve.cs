// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// How the two sensing examples turn what they measure into real
// brightness. Standard is one number, a scale. Moonlight and Direct Sun
// each bend their half of the range through a point, so a project can say
// what its darkest and brightest scenes mean as well as where its
// ordinary one sits. A scene lit brightly but meant as a night can be
// calibrated as Moonlight.
//
// Left uncalibrated, Moonlight and Direct Sun sit at a fixed ratio to
// Standard, a little under half of it and nearly three times it. A game does not
// light its night 5,000 times darker than its office the way the world
// does, it squeezes the whole range into what the screen can show, and
// those ratios are about how far apart a typical game's darkest and
// brightest scenes read.
//
// Common reasons to fork or replace this class in a real project:
//   - Keep a calibration per scene rather than per component, so a night
//     scene and a day scene lit alike can each read the way they are
//     meant to.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Lighting
{
	/// <summary>A point a light source can be calibrated against.</summary>
	public enum LightCalibrationPoint
	{
		/// <summary>This spot reads as <see cref="LightLevels.Moonlight"/>, the night.</summary>
		Moonlight,

		/// <summary>This spot reads as <see cref="LightLevels.Standard"/>, an ordinary lit room.</summary>
		Standard,

		/// <summary>This spot reads as <see cref="LightLevels.DirectSun"/>, full daylight.</summary>
		DirectSun,

		/// <summary>This spot reads as <see cref="LightLevels.LightIntoTheEyes"/>, the brightest a scene gets.</summary>
		LightIntoTheEyes,
	}

	/// <summary>Why a calibration could not be taken.</summary>
	public enum LightCalibrationProblem
	{
		/// <summary>The calibration can be taken.</summary>
		None,

		/// <summary>Nothing has been measured yet.</summary>
		NoReading,

		/// <summary>The spot measures as total darkness, so there is nothing to scale.</summary>
		TotalDarkness,

		/// <summary>A Moonlight spot measures no darker than the Standard one.</summary>
		MoonlightNotDarker,

		/// <summary>A Direct Sun spot measures no brighter than the Standard one.</summary>
		DirectSunNotBrighter,

		/// <summary>A Standard spot measures outside the Moonlight and Direct Sun spots already set.</summary>
		StandardOutsideTheExtremes,

		/// <summary>A Light Into The Eyes spot measures no brighter than Direct Sun.</summary>
		LightIntoTheEyesNotBrighter,

		/// <summary>A Direct Sun spot measures no darker than the Light Into The Eyes spot already set.</summary>
		DirectSunNotDarker,
	}

	/// <summary>
	/// Turns a light source's own reading into brightness in candela per square metre, through up to
	/// four calibration points. Used by <see cref="AnalyticLightSource"/> and <see cref="MeasuredLightSource"/>.
	/// </summary>
	/// <remarks>
	/// This is example code. The Standard point is a plain scale. The Moonlight and Direct Sun points
	/// bend their half of the range to pass through them, and the A Light Into The Eyes point bends the
	/// stretch above Direct Sun. The range carries on past the darkest and brightest points along the same
	/// line, so readings beyond them still follow. A point that is not calibrated sits at
	/// <see cref="DerivedMoonlightRatio"/> or <see cref="DerivedDirectSunRatio"/> times the Standard
	/// reading, and the top point at <see cref="DerivedLightIntoTheEyesRatio"/> times the Direct Sun
	/// reading, so calibrating Standard alone carries the others with it.
	/// </remarks>
	public static class LightCalibrationCurve
	{
		/// <summary>
		/// Where an uncalibrated Moonlight point sits, as a fraction of the reading calibrated as Standard.
		/// </summary>
		public const float DerivedMoonlightRatio = 0.4f;

		/// <summary>
		/// Where an uncalibrated Direct Sun point sits, as a multiple of the reading calibrated as Standard.
		/// </summary>
		public const float DerivedDirectSunRatio = 2.8f;

		/// <summary>
		/// Where an uncalibrated A Light Into The Eyes point sits, as a multiple of the reading that reads as
		/// Direct Sun. Twice, the same step as the two brightness levels.
		/// </summary>
		public const float DerivedLightIntoTheEyesRatio = 2f;

		/// <summary>The brightness a raw reading stands for.</summary>
		/// <param name="raw">The source's own reading, before calibration.</param>
		/// <param name="scale">The Standard calibration: brightness per unit of raw reading.</param>
		/// <param name="moonlightRaw">The raw reading calibrated as Moonlight, or 0 when not set.</param>
		/// <param name="directSunRaw">The raw reading calibrated as Direct Sun, or 0 when not set.</param>
		/// <param name="lightIntoTheEyesRaw">The raw reading calibrated as A Light Into The Eyes, or 0 when not set.</param>
		/// <returns>A non-negative luminance in candela per square metre.</returns>
		public static float Apply(float raw, float scale, float moonlightRaw, float directSunRaw,
			float lightIntoTheEyesRaw)
		{
			if (raw <= 0f || scale <= 0f) return 0f;

			float standardRaw = LightLevels.Standard / scale;
			if (raw <= standardRaw)
				return Through(raw, standardRaw, LightLevels.Standard,
					MoonlightRaw(scale, moonlightRaw), LightLevels.Moonlight);

			float sunRaw = DirectSunRaw(scale, directSunRaw);
			if (raw <= sunRaw)
				return Through(raw, standardRaw, LightLevels.Standard, sunRaw, LightLevels.DirectSun);

			return Through(raw, sunRaw, LightLevels.DirectSun,
				LightIntoTheEyesRaw(scale, directSunRaw, lightIntoTheEyesRaw), LightLevels.LightIntoTheEyes);
		}

		/// <summary>The raw reading that reads as Moonlight, calibrated or derived.</summary>
		/// <param name="scale">The Standard calibration.</param>
		/// <param name="moonlightRaw">The raw reading calibrated as Moonlight, or 0 when not set.</param>
		/// <returns>
		/// <paramref name="moonlightRaw"/> when it is set and darker than Standard, otherwise
		/// <see cref="DerivedMoonlightRatio"/> times the Standard reading. 0 when <paramref name="scale"/> is not positive.
		/// </returns>
		public static float MoonlightRaw(float scale, float moonlightRaw)
		{
			if (scale <= 0f) return 0f;

			float standardRaw = LightLevels.Standard / scale;
			return moonlightRaw > 0f && moonlightRaw < standardRaw
				? moonlightRaw
				: standardRaw * DerivedMoonlightRatio;
		}

		/// <summary>The raw reading that reads as Direct Sun, calibrated or derived.</summary>
		/// <param name="scale">The Standard calibration.</param>
		/// <param name="directSunRaw">The raw reading calibrated as Direct Sun, or 0 when not set.</param>
		/// <returns>
		/// <paramref name="directSunRaw"/> when it is set and brighter than Standard, otherwise
		/// <see cref="DerivedDirectSunRatio"/> times the Standard reading. 0 when <paramref name="scale"/> is not positive.
		/// </returns>
		public static float DirectSunRaw(float scale, float directSunRaw)
		{
			if (scale <= 0f) return 0f;

			float standardRaw = LightLevels.Standard / scale;
			return directSunRaw > standardRaw
				? directSunRaw
				: standardRaw * DerivedDirectSunRatio;
		}

		/// <summary>The raw reading that reads as A Light Into The Eyes, calibrated or derived.</summary>
		/// <param name="scale">The Standard calibration.</param>
		/// <param name="directSunRaw">The raw reading calibrated as Direct Sun, or 0 when not set.</param>
		/// <param name="lightIntoTheEyesRaw">The raw reading calibrated as A Light Into The Eyes, or 0 when not set.</param>
		/// <returns>
		/// <paramref name="lightIntoTheEyesRaw"/> when it is set and brighter than Direct Sun, otherwise
		/// <see cref="DerivedLightIntoTheEyesRatio"/> times the Direct Sun reading, calibrated or derived. 0 when
		/// <paramref name="scale"/> is not positive.
		/// </returns>
		public static float LightIntoTheEyesRaw(float scale, float directSunRaw, float lightIntoTheEyesRaw)
		{
			float sunRaw = DirectSunRaw(scale, directSunRaw);
			if (sunRaw <= 0f) return 0f;

			return lightIntoTheEyesRaw > sunRaw
				? lightIntoTheEyesRaw
				: sunRaw * DerivedLightIntoTheEyesRatio;
		}

		// a straight line in tenfold steps from one point through the other, carried on past it, so the
		// points hold their meaning and anything beyond the last one keeps the same slope
		private static float Through(float raw, float fromRaw, float fromLevel, float toRaw, float toLevel)
		{
			float fromLog = Mathf.Log10(fromLevel);
			float slope = (Mathf.Log10(toLevel) - fromLog) / (Mathf.Log10(toRaw) - Mathf.Log10(fromRaw));

			return Mathf.Pow(10f, fromLog + (Mathf.Log10(raw) - Mathf.Log10(fromRaw)) * slope);
		}

		/// <summary>Whether a raw reading can be taken as a calibration point.</summary>
		/// <param name="point">The point being calibrated.</param>
		/// <param name="raw">The reading to calibrate against. 0 or less means nothing was measured.</param>
		/// <param name="scale">The current Standard calibration.</param>
		/// <param name="moonlightRaw">The current Moonlight point, or 0 when not set.</param>
		/// <param name="directSunRaw">The current Direct Sun point, or 0 when not set.</param>
		/// <param name="lightIntoTheEyesRaw">The current A Light Into The Eyes point, or 0 when not set.</param>
		/// <returns>
		/// <see cref="LightCalibrationProblem.None"/> when it can be taken. The points must stay in order,
		/// Moonlight darker than Standard darker than Direct Sun darker than A Light Into The Eyes.
		/// </returns>
		public static LightCalibrationProblem Check(LightCalibrationPoint point, float raw, float scale,
			float moonlightRaw, float directSunRaw, float lightIntoTheEyesRaw)
		{
			if (raw <= 0f) return LightCalibrationProblem.TotalDarkness;

			float standardRaw = scale > 0f ? LightLevels.Standard / scale : 0f;

			switch (point)
			{
				case LightCalibrationPoint.Moonlight:
					return standardRaw > 0f && raw >= standardRaw
						? LightCalibrationProblem.MoonlightNotDarker
						: LightCalibrationProblem.None;

				case LightCalibrationPoint.DirectSun:
					if (raw <= standardRaw) return LightCalibrationProblem.DirectSunNotBrighter;
					return lightIntoTheEyesRaw > 0f && raw >= lightIntoTheEyesRaw
						? LightCalibrationProblem.DirectSunNotDarker
						: LightCalibrationProblem.None;

				case LightCalibrationPoint.LightIntoTheEyes:
					return raw <= DirectSunRaw(scale, directSunRaw)
						? LightCalibrationProblem.LightIntoTheEyesNotBrighter
						: LightCalibrationProblem.None;

				default:
					bool pastMoonlight = moonlightRaw > 0f && raw <= moonlightRaw;
					bool pastDirectSun = directSunRaw > 0f && raw >= directSunRaw;
					bool pastTheTop = lightIntoTheEyesRaw > 0f && raw >= lightIntoTheEyesRaw;
					return pastMoonlight || pastDirectSun || pastTheTop
						? LightCalibrationProblem.StandardOutsideTheExtremes
						: LightCalibrationProblem.None;
			}
		}
	}
}
