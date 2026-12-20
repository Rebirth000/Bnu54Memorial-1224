// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of how to satisfy ILightSource. It
// reports an authored brightness rather than sensing anything, set on a
// slider that runs from total darkness to a light shone into the eyes,
// or picked from named examples. Treat it as a starting point.
//
// Common reasons to fork or replace this script in a real project:
//   - Sample the scene's actual lighting instead of authoring it, which
//     is what the Analytic and Measured examples do.
//   - Drive the value from where the character is, so walking through a
//     doorway changes it without anyone scripting the moment.
//   - Vary it per character rather than per scene, since occlusion is
//     the whole reason the contract is a per-character query.
//
// =====================================================================

using System.Collections.Generic;
using UnityEngine;

// Lighting rather than Light: a namespace named Light would shadow UnityEngine.Light for every
// sibling under Integrations, and the type is far more commonly reached for than this is.
namespace Firecrest.Systems.FaceCue.Integrations.Lighting
{
	/// <summary>Named example conditions offered by <see cref="SimpleLightSource"/>.</summary>
	/// <remarks>
	/// Each one is the typical brightness of that kind of place, so an author can reach a recognisable
	/// condition without looking up what a number means. Picking one moves the source's brightness to
	/// it. <see cref="Office"/> is the brightness a character's authored neutral pupil rests at,
	/// <see cref="LightLevels.Standard"/>.
	/// </remarks>
	public enum LightPreset
	{
		/// <summary>A moonlit exterior.</summary>
		Moonlight,

		/// <summary>A lamp-lit room at night.</summary>
		DimInterior,

		/// <summary>An ordinary lit interior, offices and shops. The standard brightness.</summary>
		Office,

		/// <summary>Outdoors under cloud.</summary>
		Overcast,

		/// <summary>Outdoors in full sun.</summary>
		DirectSun,

		/// <summary>A brightness that matches none of the examples.</summary>
		Custom,

		/// <summary>No light at all. The pupil is fully wide.</summary>
		TotalDarkness,

		/// <summary>A light shone straight into the eyes. The pupil is fully narrow.</summary>
		LightIntoTheEyes,
	}

	/// <summary>
	/// Reference implementation of <see cref="ILightSource"/>. Reports an authored brightness, set on a
	/// slider or picked from named examples, plus an active toggle. A pure provider: it does not
	/// reference the brain that polls it. Assign this component as the character's light source in the
	/// <see cref="FaceCueBrain"/> inspector.
	/// </summary>
	/// <remarks>
	/// This is example code. See the file header for the trade-offs and the reasons a shipping game
	/// might want to replace it. Easing between values is deliberately not part of this component: a
	/// source reports the light that is there, and the character owns how quickly it adjusts to it.
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Simple Light Source (Example)")]
	[DisallowMultipleComponent]
	public class SimpleLightSource : MonoBehaviour, ILightSource, ISerializationCallbackReceiver
	{
		// =====================================================================
		// Value
		// =====================================================================

		// how the value was chosen in earlier versions, kept only so a stored example still loads as
		// the brightness it meant. anything other than Custom is converted once, on load
		[SerializeField, HideInInspector] private LightPreset _preset = LightPreset.Custom;

		[Tooltip("The brightness this source reports, from total darkness to a light shone into the " +
		         "eyes, with an ordinary lit room in the middle.\n\n" +
		         "The character's pupil rests at the size this brightness calls for: fully wide at the " +
		         "dark end, its authored neutral size in the middle, fully narrow at the bright end. " +
		         "The examples below it set it to everyday places.")]
		[SerializeField, Min(0f)] private float _customLuminance = LightLevels.Standard;

		// =====================================================================
		// Active toggle
		// =====================================================================

		[Tooltip("When on, this source reports light to the character. Turn it off to leave the " +
		         "character's light response idle without clearing the value.")]
		[SerializeField] private bool _active = true;

		// the examples between the fixed levels. the rest are FaceCue's own light levels, so an
		// example, a calibration point and the brightness a pupil is set against stay one number
		private const float DimInteriorLuminance = 10f;
		private const float OvercastLuminance = 700f;

		// =====================================================================
		// ILightSource
		// =====================================================================

		/// <inheritdoc />
		/// <remarks>
		/// False while this source is stood down or its component is disabled, which is how it hands
		/// the character back without losing the value it was given. There is no luminance that means
		/// the same thing, since zero is total darkness and drives the pupil wide.
		/// </remarks>
		public bool HasSceneLuminance => _active && isActiveAndEnabled;

		/// <inheritdoc />
		public float SceneLuminance => _customLuminance;

		// =====================================================================
		// Public API for runtime drive
		// =====================================================================

		/// <summary>
		/// The example this source's brightness matches, or <see cref="LightPreset.Custom"/> when it
		/// matches none. Setting an example moves the brightness to it.
		/// </summary>
		/// <remarks>Setting <see cref="LightPreset.Custom"/> leaves the brightness where it is.</remarks>
		public LightPreset Preset
		{
			get => PresetFor(_customLuminance);
			set
			{
				if (value != LightPreset.Custom) _customLuminance = LuminanceFor(value, _customLuminance);
			}
		}

		/// <summary>
		/// The brightness this source reports, in candela per square metre. Unbounded above. Negative
		/// values become 0.
		/// </summary>
		public float CustomLuminance
		{
			get => _customLuminance;
			set => _customLuminance = Mathf.Max(0f, value);
		}

		/// <summary>
		/// The brightness as a position on the slider: -1 is <see cref="LightLevels.TotalDarkness"/>,
		/// 0 is <see cref="LightLevels.Standard"/>, 1 is <see cref="LightLevels.LightIntoTheEyes"/>.
		/// </summary>
		/// <value>
		/// Clamped to -1 to 1. A brightness set past either end through <see cref="SetLuminance"/> reads
		/// as the end it is past.
		/// </value>
		/// <remarks>
		/// Each half of the slider runs through tenfold steps of brightness evenly, so a step of the
		/// slider feels the same anywhere along it. Standard sits in the middle, which puts far more
		/// tenfold steps in the dark half than in the bright one.
		/// </remarks>
		public float Brightness
		{
			get => BrightnessFor(_customLuminance);
			set => _customLuminance = LuminanceAtBrightness(value);
		}

		/// <summary>Whether this component reports itself as an active light source.</summary>
		public bool Active
		{
			get => _active;
			set => _active = value;
		}

		/// <summary>Moves the brightness to a named example.</summary>
		/// <param name="preset">The example to report. <see cref="LightPreset.Custom"/> changes nothing.</param>
		public void SetPreset(LightPreset preset) => Preset = preset;

		/// <summary>Reports an explicit brightness.</summary>
		/// <param name="luminance">
		/// Light arriving at the character's eyes, in candela per square metre. Unbounded above.
		/// Negative values become 0.
		/// </param>
		public void SetLuminance(float luminance) => CustomLuminance = luminance;

		/// <summary>
		/// The brightness a given example stands for, in candela per square metre.
		/// </summary>
		/// <param name="preset">The example to resolve.</param>
		/// <param name="customLuminance">
		/// The value to return for <see cref="LightPreset.Custom"/>. Ignored for every named example.
		/// Negative values become 0.
		/// </param>
		/// <returns>A non-negative luminance.</returns>
		/// <remarks>
		/// Public and static so tooling can show what an example amounts to without holding an
		/// instance, and without keeping its own copy of the numbers.
		/// </remarks>
		public static float LuminanceFor(LightPreset preset, float customLuminance)
		{
			switch (preset)
			{
				case LightPreset.TotalDarkness:    return LightLevels.TotalDarkness;
				case LightPreset.Moonlight:        return LightLevels.Moonlight;
				case LightPreset.DimInterior:      return DimInteriorLuminance;
				case LightPreset.Office:           return LightLevels.Standard;
				case LightPreset.Overcast:         return OvercastLuminance;
				case LightPreset.DirectSun:        return LightLevels.DirectSun;
				case LightPreset.LightIntoTheEyes: return LightLevels.LightIntoTheEyes;
				default:                           return Mathf.Max(0f, customLuminance);
			}
		}

		/// <summary>The example a brightness matches exactly, or <see cref="LightPreset.Custom"/>.</summary>
		/// <param name="luminance">A brightness in candela per square metre.</param>
		public static LightPreset PresetFor(float luminance)
		{
			for (int i = 0; i < Examples.Length; i++)
				if (Mathf.Approximately(LuminanceFor(Examples[i], 0f), luminance))
					return Examples[i];

			return LightPreset.Custom;
		}

		/// <summary>The named examples, darkest first.</summary>
		public static IReadOnlyList<LightPreset> ExampleOrder => Examples;

		private static readonly LightPreset[] Examples =
		{
			LightPreset.TotalDarkness,
			LightPreset.Moonlight,
			LightPreset.DimInterior,
			LightPreset.Office,
			LightPreset.Overcast,
			LightPreset.DirectSun,
			LightPreset.LightIntoTheEyes,
		};

		/// <summary>The brightness at a slider position. See <see cref="Brightness"/>.</summary>
		/// <param name="position">-1 to 1. Values outside are clamped.</param>
		/// <returns>A luminance from <see cref="LightLevels.TotalDarkness"/> to <see cref="LightLevels.LightIntoTheEyes"/>.</returns>
		public static float LuminanceAtBrightness(float position)
		{
			position = Mathf.Clamp(position, -1f, 1f);
			float standard = Mathf.Log10(LightLevels.Standard);
			float end = position < 0f
				? Mathf.Log10(LightLevels.TotalDarkness)
				: Mathf.Log10(LightLevels.LightIntoTheEyes);

			return Mathf.Pow(10f, standard + Mathf.Abs(position) * (end - standard));
		}

		/// <summary>The slider position of a brightness. See <see cref="Brightness"/>.</summary>
		/// <param name="luminance">A brightness in candela per square metre.</param>
		/// <returns>-1 to 1.</returns>
		public static float BrightnessFor(float luminance)
		{
			float log = Mathf.Log10(Mathf.Max(LightLevels.TotalDarkness, luminance));
			float standard = Mathf.Log10(LightLevels.Standard);

			return log < standard
				? -Mathf.Clamp01((standard - log) / (standard - Mathf.Log10(LightLevels.TotalDarkness)))
				: Mathf.Clamp01((log - standard) / (Mathf.Log10(LightLevels.LightIntoTheEyes) - standard));
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize() { }

		// an example stored the old way loads as the brightness it stood for, and from then on the
		// brightness is the only value
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			if (_preset == LightPreset.Custom) return;

			_customLuminance = LuminanceFor(_preset, _customLuminance);
			_preset = LightPreset.Custom;
		}
	}
}
