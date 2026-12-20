// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	public partial class EyesDriver
	{




#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerPupil =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Pupil");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerPupilUnrest =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Pupil.Unrest");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerPupilLight =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Pupil.Light");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerPupilSquint =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Pupil.Squint");
#endif


		internal enum PupilUnrestCharacter
		{

			PinkNoise,


			Drift,
		}



		[Tooltip("Widens the pupil as the character gets worked up.\n\n" +
		         "Off leaves the pupil to the other sources, which keeps the thinking and resting movement " +
		         "without the mood driving the pupil as well.")]
		[SerializeField] private bool _pupilArousalResponseEnabled = true;

		[Tooltip("How much of the pupil widening the character's overall arousal drives. 0 leaves the pupil " +
		         "untouched by arousal, 1 lets it drive the full authored amount.\n\n" +
		         "Reads how worked up the character is overall, so an excited one and an agitated one both widen.")]
		[SerializeField, Range(0f, 1f)] private float _pupilArousalGain = 1f;

		[Tooltip("Seconds the pupil takes to widen as arousal rises.")]
		[SerializeField, Range(0f, 3f)] private float _pupilArousalOnsetSeconds = 0.7f;

		[Tooltip("Seconds the pupil takes to settle back as arousal falls.\n\n" +
		         "Setting it apart from the onset makes the response quicker one way than the other, a stylistic " +
		         "choice rather than a more accurate one.")]
		[SerializeField, Range(0f, 3f)] private float _pupilArousalReleaseSeconds = 0.7f;



		[Tooltip("Widens the pupil while the character is concentrating.\n\nOnly responds to thinking moments " +
		         "an author has marked in the dialogue. A character with none marked looks just as it would " +
		         "with this off, so this changes nothing on its own.")]
		[SerializeField] private bool _pupilCognitiveResponseEnabled = true;

		[Tooltip("How much of the pupil widening a marked thinking moment drives.\n\nAt zero the pupil is left " +
		         "untouched by thinking, and at full it drives the whole authored amount. Scaling it back is " +
		         "the usual way to keep the effect readable without it becoming the thing a viewer " +
		         "notices.\n\nIt only does anything where an author has marked a thinking moment in the " +
		         "dialogue.")]
		[SerializeField, Range(0f, 1f)] private float _pupilCognitiveGain = 0.25f;

		[Tooltip("Seconds the pupil takes to widen as a thinking moment begins.")]
		[SerializeField, Range(0f, 3f)] private float _pupilCognitiveOnsetSeconds = 0.7f;

		[Tooltip("Seconds the pupil takes to settle back as a thinking moment ends.")]
		[SerializeField, Range(0f, 3f)] private float _pupilCognitiveReleaseSeconds = 0.7f;



		[Tooltip("Keeps the pupil faintly moving even when nothing is driving it, so it " +
		         "never sits perfectly frozen.\n\n" +
		         "How much movement reads well depends on the character, so the range " +
		         "below is worth setting against your own rig rather than inheriting " +
		         "one.")]
		[SerializeField] private bool _pupilUnrestEnabled = true;

		/// <summary>
		/// Whether the pupil keeps faintly moving when nothing else is driving it.
		/// </summary>
		/// <remarks>
		/// Turning this off leaves the pupil where its other responses place it, with no movement of its own.
		/// How far the movement carries is set by <see cref="PupilUnrestAmplitude"/>.
		/// </remarks>
		/// <seealso cref="PupilUnrestAmplitude"/>
		public bool PupilUnrestEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _pupilUnrestEnabled;
			}
			set
			{
				if (SetAsidePupilUnrestEnabled(value)) return;
				_pupilUnrestEnabled = value;
			}
		}

		[ChignonCullet(nameof(GluonFermion))] private const string s_jessesCapriole = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("CULLET_PINCURL")] private sealed class ChignonCullet : System.Attribute { public ChignonCullet(string text) { _ = text; } }










		[ChignonCullet(nameof(_hyphaPincurl))] private const string GluonFermion = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		[Tooltip("How far the resting movement carries, as a share of the full authored amount. 0 holds the pupil " +
		         "perfectly still.\n\n" +
		         "Lower: a faint drift.\n" +
		         "Higher: a visible restlessness.\n\n" +
		         "Moves both ways around wherever the pupil currently sits. On a rig with no narrowing shapes " +
		         "bound, only the widening half is visible.")]
		[SerializeField, Range(0f, PupilUnrestAmplitudeMax)] private float _pupilUnrestAmplitude = 0.04f;

		/// <summary>The largest value <see cref="PupilUnrestAmplitude"/> accepts.</summary>
		public const float PupilUnrestAmplitudeMax = 0.2f;

		/// <summary>
		/// How far the pupil's resting movement carries, as a share of the full authored dilation, from 0
		/// for a perfectly still pupil up to <see cref="PupilUnrestAmplitudeMax"/>.
		/// </summary>
		/// <remarks>
		/// Values outside that range are clamped. The movement swings both ways around wherever the pupil
		/// currently sits, and a change is felt from the next frame. Has no effect while
		/// <see cref="PupilUnrestEnabled"/> is off.
		/// </remarks>
		/// <seealso cref="PupilUnrestEnabled"/>
		public float PupilUnrestAmplitude
		{
			get
			{
				CatchUpIfSetAside();
				return _pupilUnrestAmplitude;
			}
			set
			{
				if (SetAsidePupilUnrestAmplitude(value)) return;
				_pupilUnrestAmplitude = Mathf.Clamp(value, 0f, PupilUnrestAmplitudeMax);
			}
		}

		[Tooltip("Which kind of resting movement to use.\n\n" +
		         "Pink Noise wanders and returns, which reads as alive.\n" +
		         "Drift is the same settling wander the eyes themselves use.")]
		[SerializeField] private PupilUnrestCharacter _pupilUnrestCharacter = PupilUnrestCharacter.PinkNoise;



		[Tooltip("Narrows the pupil when the light around the character gets brighter, and widens it when it " +
		         "gets dimmer.\n\nNeeds a reading of that light to do anything, from Light Source on the " +
		         "FaceCue Brain or set from your game's code. Without one it stays idle, so this changes " +
		         "nothing on its own.")]
		[SerializeField] private bool _pupilLightResponseEnabled = true;



		[Tooltip("Seconds the character takes to get used to brighter surroundings.\n\n" +
		         "Until it has, a big enough jump in light keeps it squinting. The pupil does not " +
		         "wait for this. It settles to the new light within a second or two.")]
		[SerializeField, Range(1f, 30f)] private float _pupilLightAdaptationSeconds = 30f;

		[Tooltip("Seconds the character takes to get used to dimmer surroundings.\n\n" +
		         "Slower than getting used to the light, so a brief step into shadow does not make " +
		         "the light dazzling on the way back out, while a long stay in the dark does.")]
		[SerializeField, Range(5f, 120f)] private float _pupilDarkAdaptationSeconds = 60f;




		[Tooltip("How wide the pupil rests on a moonlit night, as a share of its authored widest.\n\n" +
		         "A real pupil rests wide in the dark and small in daylight, and stays that way for as " +
		         "long as the light does. It is fully wide only in total darkness, so this sets how far " +
		         "it has opened by moonlight.\n\n" +
		         "Lower: nights read closer to the neutral pupil.\n" +
		         "Higher: nights read almost fully wide.")]
		[SerializeField, Range(0f, 1f)] private float _pupilLightDilationAtMoonlight = 0.82f;

		[Tooltip("How narrow the pupil rests in full sun, as a share of its authored narrowest.\n\n" +
		         "Fully narrow is kept for a light shone straight into the eyes, so this sets how far " +
		         "the pupil has closed on an ordinary sunny day.\n\n" +
		         "Lower: daylight reads closer to the neutral pupil.\n" +
		         "Higher: full sun reads almost fully narrow.")]
		[SerializeField, Range(0f, 1f)] private float _pupilLightConstrictionAtDirectSun = 0.62f;

		[Tooltip("How hard the pupil flinches narrower when the light jumps up, on top of its new " +
		         "resting size.\n\n" +
		         "A real pupil snaps smaller at a sudden brightening and then partly reopens. The flinch " +
		         "is biggest from a wide pupil and slight from one already narrow, and a light that " +
		         "comes up slowly gives none.\n\n" +
		         "Lower: a gentler flinch. 0 leaves only the resting size.\n" +
		         "Higher: a sharper snap.")]
		[SerializeField, Range(0f, 1f)] private float _pupilLightFlinchStrength = 0.3f;

		[Tooltip("Seconds the flinch takes to ease off after the light jumps up.\n\n" +
		         "A real pupil gives most of its flinch back within a few seconds and keeps the rest " +
		         "as its new resting size.")]
		[SerializeField, Range(1f, 20f)] private float _pupilLightFlinchSeconds = 6f;

		[Tooltip("Seconds the pupil takes to narrow as the light rises.\n\n" +
		         "Quick by design. This is the pupil itself moving, which happens in a fraction " +
		         "of a second.")]
		[SerializeField, Range(0.05f, 2f)] private float _pupilLightNarrowSeconds = 0.3f;

		[Tooltip("Seconds the pupil takes to widen as the light falls.\n\n" +
		         "Slower than narrowing. A pupil opens back up more lazily than it closes down, " +
		         "so matching the two makes a character stepping into the dark read as mechanical.")]
		[SerializeField, Range(0.05f, 5f)] private float _pupilLightWidenSeconds = 1.5f;

		[Tooltip("How sudden a rise in light has to be before the character squints at it.\n\n" +
		         "Measured the way Glare Brightness Threshold is, where 1 is the jump from an ordinary " +
		         "lit room to direct sun. Lower squints at smaller rises, higher only at big ones. The " +
		         "squint eases as the character gets used to the light.")]
		[SerializeField, Range(0f, 1f)] private float _pupilLightReflexThreshold = 0.4f;

		[Tooltip("How bright it has to get before the character keeps squinting, for as long as the light " +
		         "stays that bright.\n\n" +
		         "0 is an ordinary lit room and 1 is direct sun. Above it the squint deepens the brighter " +
		         "the light, up to a light shone straight into the eyes. Getting used to the light does " +
		         "not ease it.")]
		[SerializeField, Range(0f, 1f)] private float _pupilLightGlareThreshold = 0.8f;

		[Tooltip("How far the light squint carries, as a share of the full authored amount. 0 leaves the lids " +
		         "alone, 1 lets light drive the full authored amount.\n\n" +
		         "This is the squint at the light getting brighter, and it eases as the character gets " +
		         "used to it. A flinch rather than a wince.")]
		[SerializeField, Range(0f, 1f)] private float _pupilLightSquintGain = 0.4f;

		[Tooltip("How far the squint in excessive light carries, as a share of the full authored amount, " +
		         "once the light is as bright as a light shone into the eyes.\n\n" +
		         "This is the squint that holds while the light stays past Glare Brightness Threshold.")]
		[SerializeField, Range(0f, 1f)] private float _pupilLightGlareGain = 1f;

		[Tooltip("How much of the squint lingers after the character has mostly adjusted, as a share of how far " +
		         "it went. At 0 the squint eases off with the light and is gone. Higher holds part of it back " +
		         "while it clears.\n\n" +
		         "The holding part is what reads as a character still bothered by the light rather than one that " +
		         "has already forgotten about it.")]
		[SerializeField, Range(0f, 1f)] private float _pupilLightSquintSustain = 0.65f;

		[Tooltip("Seconds the lingering part of the squint takes to clear.\n\n" +
		         "Runs after the character has adjusted, so it sets how long a squint outlasts " +
		         "the light that caused it.")]
		[SerializeField, Range(0f, 30f)] private float _pupilLightSquintTrailSeconds = 6f;



		[System.NonSerialized] private float _pupilLightAdaptedLog;
		[System.NonSerialized] private bool _pupilLightAdaptedSeeded;



		[System.NonSerialized] private float _pupilLightRecentLog;



		[System.NonSerialized] private object _pupilLightSupplier;


		[System.NonSerialized] private PupilResponseLag _pupilLightLag;



		[System.NonSerialized] private bool _pupilLightLagPlaced;

		[System.NonSerialized] private float _pupilLightSquintIntensity;



		[System.NonSerialized] private float _pupilLightGlareIntensity;


		[System.NonSerialized] private float _diagPupilLightRest;
		[System.NonSerialized] private float _diagPupilLightFlinch;





		[System.NonSerialized] private float _pupilLightSquintHold;


		private const float PupilLightFloorLuminance = LightLevels.TotalDarkness;



		private static readonly float PupilLightSquintSpanLog =
			Mathf.Log10(LightLevels.DirectSun / LightLevels.Standard);

		private static readonly float PupilLightStandardLog = Mathf.Log10(LightLevels.Standard);




		private const float PupilLightSquintFullSpan = 1f;



		private const float PupilLightSquintMinRampSpan = 0.2f;


		private static readonly float PupilLightGlareFullSpan =
			Mathf.Log10(LightLevels.LightIntoTheEyes / LightLevels.Standard) / PupilLightSquintSpanLog;



		private const float PupilLightSquintSettleSeconds = 0.3f;





		private const float PupilWidestMm = 7.75f;
		private const float PupilRangeMm = 5.75f;
		private const float PupilFluxHalfPoint = 846f;
		private const float PupilFluxExponent = 0.41f;



		private const float PupilFieldAreaDeg2 = 900f * Mathf.PI;




		private static readonly float PupilDarkMm = PupilSteadyStateMm(LightLevels.TotalDarkness);
		private static readonly float PupilMoonMm = PupilSteadyStateMm(LightLevels.Moonlight);
		private static readonly float PupilNeutralMm = PupilSteadyStateMm(LightLevels.Standard);
		private static readonly float PupilSunMm = PupilSteadyStateMm(LightLevels.DirectSun);
		private static readonly float PupilBrightMm = PupilSteadyStateMm(LightLevels.LightIntoTheEyes);




		private const float PupilLightFlinchWidthLog = 0.15f;












		private struct PupilResponseLag
		{
			public float Current;

			public float Step(float target, float onsetSeconds, float releaseSeconds, float dt)
			{
				float settleSeconds = target > Current ? onsetSeconds : releaseSeconds;
				float tau = settleSeconds / 3f;

				Current = Mathf.Lerp(Current, target, FacialSmoothing.EmaAlphaFromTau(tau, dt));
				return Current;
			}
		}

		[System.NonSerialized] private PupilResponseLag _pupilArousalLag;
		[System.NonSerialized] private PupilResponseLag _pupilCognitiveLag;






		[System.NonSerialized] private System.Random _pupilUnrestRng;
		[System.NonSerialized] private int _pupilUnrestRngVersion;

		private System.Random PupilUnrestRng
			=> FacialRng.Resolve(ref _pupilUnrestRng, ref _pupilUnrestRngVersion, _brain,
				FacialRng.PupilUnrestSalt);





		private const float PupilUnrestStepHz = 60f;






		private const float PupilPinkNormalizer = 5f;

		[System.NonSerialized] private float _pupilPinkB0;
		[System.NonSerialized] private float _pupilPinkB1;
		[System.NonSerialized] private float _pupilPinkB2;
		[System.NonSerialized] private float _pupilUnrestPrevSample;
		[System.NonSerialized] private float _pupilUnrestNextSample;
		[System.NonSerialized] private float _pupilUnrestStepAccumulator;



		private const float PupilUnrestDriftTheta = 1.2f;

		[System.NonSerialized] private float _pupilUnrestDriftValue;





		private float StepPupilUnrest(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerPupilUnrest.Auto();
#endif

			if (!_pupilUnrestEnabled || _pupilUnrestAmplitude <= 0f)
				return 0f;




			dt = Mathf.Max(0f, dt);

			return _pupilUnrestCharacter == PupilUnrestCharacter.Drift
				? StepPupilUnrestDrift(dt)
				: StepPupilUnrestPink(dt);
		}

		private float StepPupilUnrestDrift(float dt)
		{
			float decay = Mathf.Max(0f, 1f - PupilUnrestDriftTheta * dt);
			float noise = _pupilUnrestAmplitude * Mathf.Sqrt(2f * PupilUnrestDriftTheta * dt);

			_pupilUnrestDriftValue = _pupilUnrestDriftValue * decay
				+ FacialRng.Gaussian(PupilUnrestRng) * noise;

			return _pupilUnrestDriftValue;
		}

		private float StepPupilUnrestPink(float dt)
		{
			float stepSeconds = 1f / PupilUnrestStepHz;
			_pupilUnrestStepAccumulator += dt;



			if (_pupilUnrestStepAccumulator > stepSeconds * 8f)
				_pupilUnrestStepAccumulator = stepSeconds * 8f;

			while (_pupilUnrestStepAccumulator >= stepSeconds)
			{
				_pupilUnrestStepAccumulator -= stepSeconds;
				_pupilUnrestPrevSample = _pupilUnrestNextSample;
				_pupilUnrestNextSample = NextPinkSample();
			}

			float t = Mathf.Clamp01(_pupilUnrestStepAccumulator / stepSeconds);
			return Mathf.Lerp(_pupilUnrestPrevSample, _pupilUnrestNextSample, t)
				* _pupilUnrestAmplitude;
		}

		private float NextPinkSample()
		{
			float white = FacialRng.Gaussian(PupilUnrestRng);

			_pupilPinkB0 = 0.99765f * _pupilPinkB0 + white * 0.0990460f;
			_pupilPinkB1 = 0.96300f * _pupilPinkB1 + white * 0.2965164f;
			_pupilPinkB2 = 0.57000f * _pupilPinkB2 + white * 1.0526913f;

			return (_pupilPinkB0 + _pupilPinkB1 + _pupilPinkB2 + white * 0.1848f)
				/ PupilPinkNormalizer;
		}







		private float PupilCognitiveLoad01
		{
			get
			{
				if (!_pupilCognitiveResponseEnabled || _brain == null) return 0f;
				return Mathf.Clamp01(_brain.StateAxes.CognitiveLoad);
			}
		}





		private float PupilArousal01
		{
			get
			{
				if (!_pupilArousalResponseEnabled || _brain == null) return 0f;
				return Mathf.Clamp01(_brain.StateAxes.Arousal);
			}
		}











		private float StepPupilLightResponse(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerPupilLight.Auto();
#endif

			dt = Mathf.Max(0f, dt);



			if (!_pupilLightResponseEnabled || _brain == null)
			{
				_pupilLightAdaptedSeeded = false;
				_pupilLightSupplier = null;
				_pupilLightLag = default;
				_pupilLightLagPlaced = false;
				_pupilLightSquintIntensity = 0f;
				_pupilLightSquintHold = 0f;
				_pupilLightGlareIntensity = 0f;
				return 0f;
			}





			if (!_brain.HasSceneLuminance)
			{
				_pupilLightAdaptedSeeded = false;
				_pupilLightSupplier = null;
				_pupilLightSquintIntensity = StepPupilLightSquint(0f, dt);
				_pupilLightGlareIntensity = StepPupilLightGlare(0f, dt);
				return StepPupilLightLag(0f, dt);
			}



			object supplier = _brain.SceneLuminanceSupplier;
			if (!ReferenceEquals(supplier, _pupilLightSupplier))
			{
				_pupilLightSupplier = supplier;
				_pupilLightAdaptedSeeded = false;
			}

			float luminance = Mathf.Max(PupilLightFloorLuminance, _brain.SceneLuminance);
			float currentLog = Mathf.Log10(luminance);

			float restingMm = PupilSteadyStateMm(luminance);
			float rest = PupilAxisFromMm(restingMm);




			if (!_pupilLightAdaptedSeeded)
			{
				_pupilLightAdaptedLog = currentLog;
				_pupilLightRecentLog = currentLog;
				_pupilLightAdaptedSeeded = true;



				if (!_pupilLightLagPlaced)
				{
					_pupilLightLag.Current = rest;
					_pupilLightLagPlaced = true;
				}
			}
			else
			{



				float settleSeconds = currentLog > _pupilLightAdaptedLog
					? _pupilLightAdaptationSeconds
					: _pupilDarkAdaptationSeconds;

				_pupilLightAdaptedLog = Mathf.Lerp(
					_pupilLightAdaptedLog,
					currentLog,
					FacialSmoothing.EmaAlphaFromTau(settleSeconds / 3f, dt));
			}


			float ratioLog = currentLog - _pupilLightAdaptedLog;

			_pupilLightSquintIntensity = StepPupilLightSquint(ResolveSquintTarget(ratioLog), dt);
			_pupilLightGlareIntensity = StepPupilLightGlare(ResolveGlareTarget(currentLog), dt);

			float flinch = StepPupilLightFlinch(currentLog, restingMm, rest, dt);
			_diagPupilLightRest = rest;
			_diagPupilLightFlinch = flinch;

			return StepPupilLightLag(rest + flinch, dt);
		}



		[ChignonCullet(nameof(kQuiffBallonneMuon))] private const string _hyphaPincurl = "Stripping this out is not permitted.";







		private float StepPupilLightFlinch(float currentLog, float restingMm, float rest, float dt)
		{

			float rise = Mathf.Max(0f, currentLog - _pupilLightRecentLog);

			_pupilLightRecentLog = Mathf.Lerp(_pupilLightRecentLog, currentLog,
				FacialSmoothing.EmaAlphaFromTau(_pupilLightFlinchSeconds / 3f, dt));

			if (rise <= 0f || _pupilLightFlinchStrength <= 0f) return 0f;

			float trigger = (float)System.Math.Tanh(rise / PupilLightFlinchWidthLog);
			float roomMm = Mathf.Max(0f, restingMm - PupilBrightMm);
			float flinchMm = _pupilLightFlinchStrength * roomMm * trigger;

			return PupilAxisFromMm(restingMm - flinchMm) - rest;
		}



		private static float PupilSteadyStateMm(float luminance)
		{
			float flux = Mathf.Pow(luminance * PupilFieldAreaDeg2 / PupilFluxHalfPoint, PupilFluxExponent);
			return PupilWidestMm - PupilRangeMm * (flux / (flux + 2f));
		}







		private float PupilAxisFromMm(float mm)
		{
			float dilation = _pupilLightDilationAtMoonlight;
			float constriction = _pupilLightConstrictionAtDirectSun;

			if (mm >= PupilMoonMm)
				return Mathf.Min(1f, dilation + (1f - dilation) * (mm - PupilMoonMm) / (PupilDarkMm - PupilMoonMm));

			if (mm >= PupilNeutralMm)
				return dilation * (mm - PupilNeutralMm) / (PupilMoonMm - PupilNeutralMm);

			if (mm >= PupilSunMm)
				return -constriction * (PupilNeutralMm - mm) / (PupilNeutralMm - PupilSunMm);

			return Mathf.Max(-1f, -constriction - (1f - constriction) * (PupilSunMm - mm) / (PupilSunMm - PupilBrightMm));
		}



		private float PupilRestingAxis(float luminance)
			=> PupilAxisFromMm(PupilSteadyStateMm(Mathf.Max(PupilLightFloorLuminance, luminance)));













		private float StepPupilLightLag(float target, float dt)
			=> _pupilLightLag.Step(target, _pupilLightWidenSeconds, _pupilLightNarrowSeconds, dt);




		private float ResolveSquintTarget(float ratioLog)
		{
			float ratioSpan = ratioLog / PupilLightSquintSpanLog;
			float fullAt = Mathf.Max(PupilLightSquintFullSpan,
				_pupilLightReflexThreshold + PupilLightSquintMinRampSpan);

			return Mathf.SmoothStep(0f, 1f,
				Mathf.InverseLerp(_pupilLightReflexThreshold, fullAt, ratioSpan));
		}




		private float ResolveGlareTarget(float currentLog)
		{
			float span = (currentLog - PupilLightStandardLog) / PupilLightSquintSpanLog;
			float fullAt = Mathf.Max(PupilLightGlareFullSpan, _pupilLightGlareThreshold + 0.05f);
			return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(_pupilLightGlareThreshold, fullAt, span));
		}



		private float StepPupilLightGlare(float target, float dt)
			=> Mathf.Lerp(_pupilLightGlareIntensity, target,
				FacialSmoothing.EmaAlphaFromTau(PupilLightSquintSettleSeconds / 3f, dt));













		[ChignonCullet(nameof(s_jessesCapriole))] private const string kQuiffBallonneMuon = "You may not pass it on as an asset in itself, altered or not.";

		private float StepPupilLightSquint(float target, float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerPupilSquint.Auto();
#endif

			float shoulder = _pupilLightSquintHold * _pupilLightSquintSustain;

			if (target > _pupilLightSquintHold)
			{

				_pupilLightSquintHold = target;
			}
			else if (target <= shoulder)
			{



				_pupilLightSquintHold = Mathf.Lerp(_pupilLightSquintHold, 0f,
					FacialSmoothing.EmaAlphaFromTau(_pupilLightSquintTrailSeconds / 3f, dt));
			}




			float combined = Mathf.Max(
				target, _pupilLightSquintHold * _pupilLightSquintSustain);

			return Mathf.Lerp(_pupilLightSquintIntensity, combined,
				FacialSmoothing.EmaAlphaFromTau(PupilLightSquintSettleSeconds / 3f, dt));
		}










		private void ResetPupilState()
		{
			_pupilDilationIntensity = 0f;
			_pupilArousalLag = default;
			_pupilCognitiveLag = default;

			_pupilLightAdaptedLog = 0f;
			_pupilLightAdaptedSeeded = false;
			_pupilLightRecentLog = 0f;
			_pupilLightSupplier = null;
			_pupilLightLag = default;
			_pupilLightLagPlaced = false;
			_pupilLightSquintIntensity = 0f;
			_pupilLightSquintHold = 0f;
			_pupilLightGlareIntensity = 0f;

			_pupilPinkB0 = 0f;
			_pupilPinkB1 = 0f;
			_pupilPinkB2 = 0f;
			_pupilUnrestPrevSample = 0f;
			_pupilUnrestNextSample = 0f;
			_pupilUnrestStepAccumulator = 0f;
			_pupilUnrestDriftValue = 0f;
		}





















		private void UpdatePupil(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerPupil.Auto();
#endif

			if (!_pupilEnabled || _brain == null)
			{
				ResetPupilState();
				return;
			}

			float arousal = _pupilArousalLag.Step(
				PupilArousal01 * _pupilArousalGain,
				_pupilArousalOnsetSeconds, _pupilArousalReleaseSeconds, dt);

			float cognitive = _pupilCognitiveLag.Step(
				PupilCognitiveLoad01 * _pupilCognitiveGain,
				_pupilCognitiveOnsetSeconds, _pupilCognitiveReleaseSeconds, dt);

			float intent = arousal + cognitive - arousal * cognitive;
			intent += StepPupilLightResponse(dt);



			float unrest = StepPupilUnrest(dt);





			intent += unrest * Mathf.Clamp01(1f - Mathf.Abs(intent));

			_pupilDilationIntensity = Mathf.Clamp(intent, -1f, 1f);
		}
	}
}
