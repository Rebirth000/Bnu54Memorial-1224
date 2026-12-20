// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// Works out how much light reaches a character by modelling the scene:
// the baked lighting comes from a light probe at the eyes, the realtime
// lights are accumulated one at a time, and both are weighted toward
// where the character is looking.
//
// Its sibling MeasuredLightSource answers the same question by rendering
// what the eye sees instead. Both satisfy ILightSource, so a character
// can be swapped from one to the other without anything downstream
// noticing. Analytic scales to a crowd, measured is for hero characters.
//
// Common reasons to fork or replace this script in a real project:
//   - Register your lights with this component instead of letting it go
//     looking for them. The search below is the part that does not scale.
//   - Feed it your own visibility data. Games usually already know
//     whether a character is lit, and a cached answer beats a raycast.
//   - Calibrate once against your own lighting rather than shipping the
//     multiplier below. Nothing in URP carries physical units, so the
//     number that turns intensities into real luminance is yours.
//
// =====================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Firecrest.Systems.FaceCue.Integrations.Lighting
{
	/// <summary>
	/// Analytic implementation of <see cref="ILightSource"/>. Estimates the light arriving at a
	/// character's eyes from a light probe plus the scene's realtime lights, weighted by where the
	/// character is looking and by what the lights are occluded behind.
	/// </summary>
	/// <remarks>
	/// This is example code. See the file header for the trade-offs and the reasons a shipping game
	/// might want to replace it. It reports a value in candela per square metre, per the
	/// <see cref="ILightSource"/> contract, but the conversion from a render pipeline's arbitrary
	/// intensities into that unit is a per-project calibration rather than a physical derivation.
	/// <para>
	/// Sampling runs at its own rate rather than every frame. The character's response to light takes
	/// a fraction of a second and its adaptation takes tens of seconds, so a sensor running at a few
	/// hertz is indistinguishable from one running at ninety and costs a fraction as much.
	/// </para>
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Analytic Light Source (Example)")]
	[DisallowMultipleComponent]
	public class AnalyticLightSource : MonoBehaviour, ILightSource
	{
		// =====================================================================
		// Where to sample
		// =====================================================================

		[Tooltip("Somewhere to measure the light from other than the character's eyes.\n\n" +
		         "Leave it empty to measure at the eyes, facing wherever the character is looking, " +
		         "which suits almost every character. Assign a transform only to measure from a " +
		         "point you have placed and aimed yourself.\n\n" +
		         "Which way it faces matters as well as where it is, since the character is treated " +
		         "as receiving more light from the direction it looks.")]
		[SerializeField] private Transform _eye;

		[Tooltip("How much the reading favours the direction the character faces.\n\n" +
		         "0 counts light from every direction equally.\n" +
		         "1 counts only the light from ahead.\n\n" +
		         "Real eyes face forward and have lids above them, so some bias toward the front is " +
		         "closer than an even average. Turning to face a window should brighten the reading.")]
		[SerializeField, Range(0f, 1f)] private float _facingBias = 0.6f;

		// =====================================================================
		// Calibration
		// =====================================================================

		[Tooltip("Turns this project's light into real brightness, in candela per square metre. This " +
		         "is the Standard calibration.\n\n" +
		         "Set it with Calibrate Here rather than by hand: stand the character somewhere " +
		         "ordinary, pick Standard, and this is worked out from the reading. The character's " +
		         "resting pupil follows real brightness, so a scale far off leaves it resting too " +
		         "narrow or too wide everywhere.")]
		[SerializeField, Min(0f)] private float _calibration = DefaultCalibration;

		// the readings calibrated as Moonlight, Direct Sun and A Light Into The Eyes, before any scale,
		// 0 while not set. shown as the calibration rows rather than as numbers
		[SerializeField, Min(0f)] private float _moonlightReading;
		[SerializeField, Min(0f)] private float _directSunReading;
		[SerializeField, Min(0f)] private float _lightIntoTheEyesReading;

		[Tooltip("How many times a second the light is measured.\n\n" +
		         "Low on purpose. The character takes a fraction of a second to react and tens of " +
		         "seconds to adjust, so measuring more often costs frame time and changes nothing " +
		         "anyone can see.")]
		[SerializeField, Range(1f, 60f)] private float _sampleRateHz = 10f;

		// =====================================================================
		// Baked and ambient light
		// =====================================================================

		[Tooltip("Whether the baked lighting and the scene's ambient light are counted, read from the " +
		         "light probes where the character stands.\n\n" +
		         "Off counts only the realtime lights, for a scene whose ambient light should not " +
		         "reach the eyes. The two come as a pair, since a light probe stores them together.")]
		[SerializeField] private bool _includeBakedAndAmbient = true;

		// =====================================================================
		// Realtime lights
		// =====================================================================

		[Tooltip("Whether the scene's realtime lights are added on top of the baked lighting.\n\n" +
		         "Off leaves only what was baked, so a torch or a muzzle flash does nothing. " +
		         "Turning it off is a reasonable trade on a crowd character.")]
		[SerializeField] private bool _includeRealtimeLights = true;

		[Tooltip("The most lights considered at once, nearest first.\n\n" +
		         "A cap rather than a budget: distant lights contribute almost nothing, so cutting " +
		         "the tail is close to free.")]
		[SerializeField, Range(1, 32)] private int _maxLights = 8;

		[Tooltip("How often the list of nearby lights is gathered again.\n\n" +
		         "Finding lights by searching the scene is the expensive part of this component and " +
		         "the first thing worth replacing. A real project should hand its lights over " +
		         "instead of having them looked for.")]
		[SerializeField, Range(0.1f, 30f)] private float _lightSearchInterval = 2f;

		[Tooltip("Only lights on these layers are counted.\n\n" +
		         "Leave a layer out to keep its lights away from the character's eyes, such as " +
		         "lights that only dress the shot.")]
		[SerializeField] private LayerMask _lightLayers = ~0;

		[Tooltip("Lights that are never counted, whatever their layer.")]
		[SerializeField] private List<Light> _ignoredLights = new List<Light>();

		// =====================================================================
		// Occlusion
		// =====================================================================

		[Tooltip("Whether a light is checked for anything standing between it and the character.\n\n" +
		         "Without this a torch shines through walls. A light is only blocked where it would cast " +
		         "a shadow, so one with shadows off, or one that does not light what stands in the way, " +
		         "always gets through. One light is checked per measurement rather than all of them, so " +
		         "the cost stays flat however many are nearby.")]
		[SerializeField] private bool _checkOcclusion = true;

		[Tooltip("What counts as blocking light. Leave out anything a character could stand behind " +
		         "and still be lit, such as glass or foliage.")]
		[SerializeField] private LayerMask _occluders = ~0;

		// =====================================================================
		// Active toggle
		// =====================================================================

		[Tooltip("When on, this source reports light to the character. Turn it off to leave the " +
		         "character's light response idle.")]
		[SerializeField] private bool _active = true;

		// Rec. 709 weights. A pupil responds to how bright something looks rather than to raw
		// channel values, and green carries most of that.
		private static readonly Vector3 LuminanceWeights = new Vector3(0.2126f, 0.7152f, 0.0722f);

		// six axes rather than a single lookup, because the probe stores irradiance per facing
		// direction and there is no one direction that stands for "all of them"
		private static readonly Vector3[] ProbeAxes =
		{
			Vector3.right, Vector3.left,
			Vector3.up, Vector3.down,
			Vector3.forward, Vector3.back,
		};

		private static readonly Vector3[] ProbeQuery = new Vector3[1];
		private static readonly Color[] ProbeResult = new Color[1];

		private readonly RealtimeLightSampler _realtime = new RealtimeLightSampler();

		private EyesDriver _characterEyes;
		private float _luminance;
		private float _rawReading;
		private bool _sampled;
		private float _nextSampleTime;

		// =====================================================================
		// ILightSource
		// =====================================================================

		/// <inheritdoc />
		/// <remarks>
		/// False until the first measurement has been taken, so a character does not adapt to a
		/// reading that has not happened yet.
		/// </remarks>
		public bool HasSceneLuminance => _active && isActiveAndEnabled && _sampled;

		/// <inheritdoc />
		public float SceneLuminance => _luminance;

		// =====================================================================
		// Public API
		// =====================================================================

		/// <summary>
		/// An optional transform to measure from instead of the character's eyes.
		/// </summary>
		/// <value>
		/// The assigned transform, measured at its position and along its forward axis. Null while
		/// this component measures at the character's eyes.
		/// </value>
		public Transform Eye
		{
			get => _eye;
			set => _eye = value;
		}

		/// <summary>True while this component measures at the character's eyes rather than at <see cref="Eye"/>.</summary>
		public bool EyeIsAutoResolved => _eye == null;

		/// <summary>The character's eyes component, or null when none was found on or around this object.</summary>
		public EyesDriver CharacterEyes
		{
			get
			{
				if (_characterEyes == null) _characterEyes = FindCharacterEyes();
				return _characterEyes;
			}
		}

		/// <summary>
		/// The point this component measures at and the direction it faces, in world space.
		/// </summary>
		/// <param name="position">Where the light is measured.</param>
		/// <param name="direction">A unit vector, the way the measurement faces.</param>
		/// <remarks>
		/// With no <see cref="Eye"/> assigned this is the character's own light-sensing point, read from
		/// <see cref="EyesDriver.GetLightSensingPose"/>: just in front of the eyes, facing where the
		/// character is looking. Without an eyes component it falls back to this object.
		/// </remarks>
		public void GetSensingPose(out Vector3 position, out Vector3 direction)
		{
			if (_eye != null)
			{
				position = _eye.position;
				direction = _eye.forward;
				return;
			}

			EyesDriver eyes = CharacterEyes;
			if (eyes != null)
			{
				eyes.GetLightSensingPose(out position, out direction);
				return;
			}

			position = transform.position;
			direction = transform.forward;
		}

		// the brain's own answer first, so this component can sit anywhere on the character
		private EyesDriver FindCharacterEyes()
		{
			FaceCueBrain brain = GetComponentInParent<FaceCueBrain>();
			if (brain == null) brain = GetComponentInChildren<FaceCueBrain>(true);
			if (brain != null && brain.Eyes != null) return brain.Eyes;

			EyesDriver eyes = GetComponentInParent<EyesDriver>();
			return eyes != null ? eyes : GetComponentInChildren<EyesDriver>(true);
		}

		/// <summary>
		/// Multiplier turning this project's light intensities into candela per square metre.
		/// </summary>
		public float Calibration
		{
			get => _calibration;
			set => _calibration = Mathf.Max(0f, value);
		}

		/// <summary>
		/// The last reading before calibration is applied, in this project's own light units.
		/// </summary>
		/// <value>0 until the first measurement.</value>
		public float RawReading => _rawReading;

		/// <summary>The reading calibrated as Moonlight, or 0 while that point is not set.</summary>
		public float MoonlightReading => _moonlightReading;

		/// <summary>The reading calibrated as Direct Sun, or 0 while that point is not set.</summary>
		public float DirectSunReading => _directSunReading;

		/// <summary>The reading calibrated as A Light Into The Eyes, or 0 while that point is not set.</summary>
		public float LightIntoTheEyesReading => _lightIntoTheEyesReading;

		/// <summary>Whether the current reading can be taken as a calibration point.</summary>
		/// <param name="point">The point to calibrate.</param>
		/// <returns><see cref="LightCalibrationProblem.None"/> when <see cref="Calibrate"/> would succeed.</returns>
		public LightCalibrationProblem CheckCalibration(LightCalibrationPoint point)
		{
			if (!_sampled) return LightCalibrationProblem.NoReading;
			return LightCalibrationCurve.Check(point, _rawReading, _calibration, _moonlightReading, _directSunReading,
				_lightIntoTheEyesReading);
		}

		/// <summary>Takes the current reading as a calibration point.</summary>
		/// <param name="point">What this spot should read as.</param>
		/// <returns>
		/// True when the point was set. False when <see cref="CheckCalibration"/> reports a problem,
		/// in which case nothing changes.
		/// </returns>
		/// <remarks>
		/// Stand the character somewhere whose light you can name, measure, then call this. Standard
		/// sets the scale. Moonlight and Direct Sun set what the darkest and brightest scenes mean, and
		/// must stay darker and brighter than Standard. <see cref="SceneLuminance"/> takes the new
		/// calibration at once. Works in edit mode.
		/// </remarks>
		/// <example>
		/// <code>
		/// source.SampleNow();
		/// source.Calibrate(LightCalibrationPoint.Standard);
		/// </code>
		/// </example>
		public bool Calibrate(LightCalibrationPoint point)
		{
			if (CheckCalibration(point) != LightCalibrationProblem.None) return false;

			switch (point)
			{
				case LightCalibrationPoint.Moonlight: _moonlightReading = _rawReading; break;
				case LightCalibrationPoint.DirectSun: _directSunReading = _rawReading; break;
				case LightCalibrationPoint.LightIntoTheEyes: _lightIntoTheEyesReading = _rawReading; break;
				default: _calibration = LightLevels.Standard / _rawReading; break;
			}

			_luminance = CalibratedReading();
			return true;
		}

		/// <summary>Removes a calibration point.</summary>
		/// <param name="point">
		/// The point to remove. Moonlight and Direct Sun go back to following Standard, A Light Into The
		/// Eyes goes back to following Direct Sun, and Standard goes back to <see cref="DefaultCalibration"/>.
		/// </param>
		public void ClearCalibration(LightCalibrationPoint point)
		{
			switch (point)
			{
				case LightCalibrationPoint.Moonlight: _moonlightReading = 0f; break;
				case LightCalibrationPoint.DirectSun: _directSunReading = 0f; break;
				case LightCalibrationPoint.LightIntoTheEyes: _lightIntoTheEyesReading = 0f; break;
				default: _calibration = DefaultCalibration; break;
			}

			_luminance = CalibratedReading();
		}

		/// <summary>The scale a new component starts with.</summary>
		/// <remarks>
		/// Reads a raw 1.5 as Standard, which suits a scene lit with ordinary light intensities. With
		/// Moonlight and Direct Sun left to follow it, a raw 0.6 reads as Moonlight and 4.2 as Direct Sun.
		/// </remarks>
		public const float DefaultCalibration = 100f;

		private float CalibratedReading()
			=> LightCalibrationCurve.Apply(_rawReading, _calibration, _moonlightReading, _directSunReading,
				_lightIntoTheEyesReading);

		/// <summary>Whether this component reports itself as an active light source.</summary>
		public bool Active
		{
			get => _active;
			set => _active = value;
		}

		/// <summary>How many lights are currently being considered.</summary>
		public int TrackedLightCount => _realtime.TrackedLightCount;

		/// <summary>
		/// Replaces the lights this component considers and stops it searching for its own.
		/// </summary>
		/// <param name="lights">
		/// The lights to consider. Null or empty clears the list and leaves only baked lighting.
		/// </param>
		/// <remarks>
		/// The recommended way to drive this in a real project. Searching the scene is the one part
		/// of this component that does not scale, and a game usually knows which lights matter to a
		/// character already.
		/// </remarks>
		/// <example>
		/// <code>
		/// source.SetLights(room.Lights);
		/// </code>
		/// </example>
		public void SetLights(IEnumerable<Light> lights) => _realtime.SetLights(lights);

		/// <summary>
		/// Whether this component searches the scene for lights. <see cref="SetLights"/> turns it off.
		/// </summary>
		public bool LightSearchEnabled
		{
			get => _realtime.SearchEnabled;
			set => _realtime.SearchEnabled = value;
		}

		/// <summary>Takes a measurement immediately, outside the sampling schedule.</summary>
		/// <remarks>
		/// Worth calling after teleporting a character, so its first reading comes from where it
		/// now stands rather than from where it was.
		/// </remarks>
		public void SampleNow()
		{
			// rebuilds the light list rather than waiting for its own schedule. an explicit
			// measurement is asking about the character's situation right now, and outside play
			// mode the clock the schedule runs on barely moves
			_realtime.SearchOnNextRefresh();
			_characterEyes = null;

			Sample();
			_nextSampleTime = Time.time + SampleInterval;
		}

		private float SampleInterval => 1f / Mathf.Max(1f, _sampleRateHz);

		private void OnEnable()
		{
			// a fresh reading rather than whatever was left from last time, so re-enabling a
			// character does not hand it a value measured somewhere else
			_sampled = false;
			SampleNow();
		}

		private void Update()
		{
			if (!_active) return;
			if (Time.time < _nextSampleTime) return;

			_nextSampleTime = Time.time + SampleInterval;
			Sample();
		}

		// =====================================================================
		// Measurement
		// =====================================================================

		private void Sample()
		{
			GetSensingPose(out Vector3 position, out Vector3 forward);

			float total = _includeBakedAndAmbient ? SampleBakedLighting(position, forward) : 0f;

			if (_includeRealtimeLights)
			{
				// handed over each time rather than once, so an edit to either shows at the next sample
				_realtime.LightLayers = _lightLayers;
				_realtime.IgnoredLights = _ignoredLights;
				_realtime.Refresh(position, _maxLights, _lightSearchInterval, _checkOcclusion, _occluders);
				total += _realtime.Sample(position, forward, _facingBias, 180f);
			}

			_rawReading = Mathf.Max(0f, total);
			_luminance = CalibratedReading();
			_sampled = true;
		}

		// The probe carries everything that was baked, which outdoors is mostly the sky. That
		// matters more than it sounds: the sky fills most of what an eye can see, so it dominates
		// the reading outdoors even though no single light in the scene is responsible for it.
		private float SampleBakedLighting(Vector3 position, Vector3 forward)
		{
			SphericalHarmonicsL2 probe;
			LightProbes.GetInterpolatedProbe(position, null, out probe);

			// no signal when a scene has no baked probes, so an empty result is what standing
			// outside the probe volumes looks like. the ambient probe is the honest stand-in,
			// and it is what an unlit scene would have been reading anyway
			if (IsProbeEmpty(probe)) probe = RenderSettings.ambientProbe;

			float facing = Luminance(EvaluateProbe(probe, forward));

			float around = 0f;
			for (int i = 0; i < ProbeAxes.Length; i++)
				around += Luminance(EvaluateProbe(probe, ProbeAxes[i]));
			around /= ProbeAxes.Length;

			return Mathf.Lerp(around, facing, _facingBias);
		}

		// the constant term of each channel, which is the average over all directions. zero on all
		// three means nothing was baked here rather than a genuinely black room, since a real
		// black room still carries whatever ambient the scene settings supply
		private static bool IsProbeEmpty(SphericalHarmonicsL2 probe)
		{
			const float epsilon = 1e-6f;

			return Mathf.Abs(probe[0, 0]) < epsilon
				&& Mathf.Abs(probe[1, 0]) < epsilon
				&& Mathf.Abs(probe[2, 0]) < epsilon;
		}

		private static Color EvaluateProbe(SphericalHarmonicsL2 probe, Vector3 direction)
		{
			ProbeQuery[0] = direction;
			probe.Evaluate(ProbeQuery, ProbeResult);
			return ProbeResult[0];
		}

		private static float Luminance(Color color)
		{
			return Mathf.Max(0f,
				color.r * LuminanceWeights.x +
				color.g * LuminanceWeights.y +
				color.b * LuminanceWeights.z);
		}

		// =====================================================================
		// Scene view
		// =====================================================================

		private static readonly Color GizmoSensing = new Color(1f, 0.85f, 0.35f, 0.95f);
		private static readonly Color GizmoLightClear = new Color(0.35f, 0.95f, 0.45f, 0.8f);
		private static readonly Color GizmoLightBlocked = new Color(1f, 0.3f, 0.25f, 0.8f);

		// Where the measurement is taken and which way it faces, then a line to every light it is
		// counting: green while nothing stands in the way, red while something does. The quickest
		// way to see why a reading is lower than expected.
		private void OnDrawGizmosSelected()
		{
			GetSensingPose(out Vector3 position, out Vector3 forward);

			Gizmos.color = GizmoSensing;
			Gizmos.DrawWireSphere(position, 0.012f);
			Gizmos.DrawLine(position, position + forward * 0.4f);

			_realtime.LightLayers = _lightLayers;
			_realtime.IgnoredLights = _ignoredLights;
			for (int i = 0; i < _realtime.TrackedLightCount; i++)
			{
				Light light = _realtime.GetLight(i);
				if (!_realtime.Counts(light)) continue;

				Gizmos.color = _realtime.IsVisible(i) ? GizmoLightClear : GizmoLightBlocked;

				// a directional light has no position, so the line points back along its beam
				Vector3 end = light.type == LightType.Directional
					? position - light.transform.forward
					: light.transform.position;
				Gizmos.DrawLine(position, end);
			}
		}
	}
}
