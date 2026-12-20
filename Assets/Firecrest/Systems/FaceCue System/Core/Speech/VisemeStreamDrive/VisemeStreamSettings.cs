// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{














	/// <summary>
	/// Under the Live Viseme speech mode, what sets how strongly the mouth makes each shape. The incoming
	/// visemes always choose the shapes, this only scales them.
	/// </summary>
	public enum VisemeGainBlendSource
	{
		/// <summary>A fixed level in place of any reading, set by
		/// <see cref="VisemeStreamSettings.StaticLoudness"/>. The mouth is driven purely by the
		/// incoming viseme activation, scaled by that level.</summary>
		Static = 0,

		/// <summary>The static level leaned toward live amplitude by
		/// <see cref="VisemeStreamSettings.AxisLean"/>. A lean of 0 matches <see cref="Static"/>,
		/// a lean of 1 matches <see cref="LiveAmplitude"/>.</summary>
		Hybrid = 1,






		/// <summary>The live analyzer's loudness, straight through. Opens the mouth on top of the
		/// activation with nothing held back.</summary>
		LiveAmplitude = 3,
	}

	/// <summary>
	/// Configuration for the <see cref="DriveMode.VisemeStreamDrive"/> path. Authored on
	/// the <c>SpeechDriver</c> inspector and read every frame.
	/// </summary>
	/// <remarks>
	/// Each incoming viseme's weight drives its shapes directly, and the gain source sets what opens
	/// the mouth on top of them.
	/// </remarks>
	[Serializable]
	public partial class VisemeStreamSettings : IOutputBufferSettings, IOrganicVariationSettings, IBlendedSmoothingSettings
	{






		internal const float RecognizerDelaySeconds = 0.020f;

		[Tooltip("Shifts each mouth shape to begin a little before its phoneme, so the face starts forming a " +
		         "shape just before you hear it.")]
		[SerializeField] internal bool _useAnticipatoryOffset = true;

		[Tooltip("How far ahead the mouth leads each phoneme.\n\nIn natural speech the mouth runs slightly " +
		         "ahead of the voice, setting each shape up before the phoneme is made. Without a lead, the " +
		         "character looks like it is reacting to the audio instead of speaking it.\n\nLower: the mouth " +
		         "barely leads.\nHigher: the mouth visibly leads, an animation-style anticipation. The middle " +
		         "of the range is a natural lead.")]
		[SerializeField, Range(20f, 150f)] internal float _anticipatoryOffsetMs = 70f;



		[Tooltip("Counts the moment the recognizer takes to respond to the voice as part of the lead.\n\nOn, a " +
		         "given offset leads the phoneme by the same amount it does on Baked Phoneme, which is the " +
		         "like-for-like setting.")]
		[SerializeField] internal bool _includeRecognizerDelay = true;






		internal float ShapeLeadSeconds(bool micBacked)
		{
			if (micBacked || !_useAnticipatoryOffset) return 0f;
			return _anticipatoryOffsetMs / 1000f + (_includeRecognizerDelay ? RecognizerDelaySeconds : 0f);
		}







		[Tooltip("Overall strength of the live mouth, applied last of all. 1 leaves the shapes as they land, " +
		         "lower tones the whole mouth down, 0 mutes it.")]
		[SerializeField, Range(0f, 2f)] internal float _masterGain = 1f;

		[Tooltip("Incoming shapes weaker than this are treated as inactive and skipped. " +
		         "Filters out the faint flicker a live source sends on near-silent phonemes " +
		         "so the mouth doesn't shimmer at rest.")]
		[SerializeField, Range(0f, 0.5f)] internal float _visemeActivationThreshold = 0.02f;



		[SerializeField]
		internal bool _useSpatialDecomposition = false;

		[Tooltip("Where the strength that opens the mouth comes from.\n\n" +
		         "Static: a steady level you set, the voice's volume is ignored.\n" +
		         "Live Amplitude: the voice's volume, straight through.\n" +
		         "Hybrid: the steady level leaned toward the volume.")]
		[SerializeField]
		internal VisemeGainBlendSource _gainBlendSource = VisemeGainBlendSource.Hybrid;

		[Tooltip("The steady level the mouth opens to when the voice's volume is not driving it.\n\n" +
		         "Used on its own under Static, and as the quiet end of the mix under Hybrid.\n\n" +
		         "Lower tones the whole mouth down without touching the shapes themselves.")]
		[SerializeField, Range(0.2f, 1f)] internal float _staticLoudness = 1f;

		[Tooltip("How far the mouth leans off the steady level toward the voice's volume. 0 is the steady level " +
		         "alone, the same as Static. 1 is the volume alone, the same as Live Amplitude.\n\n" +
		         "The incoming shapes always form the mouth. This only sets what opens it.")]
		[SerializeField, Range(0f, 1f)] internal float _axisLean = 0.75f;



		[Tooltip("Keeps a faint version of each shape while speaking, so the mouth never drops below " +
		         "it.\n\nWithout it, quiet moments can drop the mouth all the way to rest, which reads as " +
		         "slack.")]
		[SerializeField] internal bool _useMinimumSpokenPose = true;

		[Tooltip("How strong that minimum is, as a fraction of each phoneme's authored resting shape. 1 is the " +
		         "full authored shape.\n\n" +
		         "Lower: a fainter minimum.\n" +
		         "Higher: the mouth holds closer to the full resting shape between phonemes.")]
		[SerializeField, Range(0f, 1f)] internal float _minimumSpokenPoseScale = 1f;









		internal BasePoseConfig GetBasePoseConfig()
			=> new BasePoseConfig(_useMinimumSpokenPose, _minimumSpokenPoseScale);

		[ClewlineGlissade(isochronismTenne)] private const string kFoliotFlagfallClewlineChaptalization = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("ECHINUS_ARCHITRAVE")] private sealed class ClewlineGlissade : Attribute { public ClewlineGlissade(string text) { _ = text; } }
		[Tooltip("Bends how incoming strength maps to mouth movement. 1 keeps it as-is.\n\nAbove 1: weak " +
		         "phonemes are pushed down and strong ones stand out.\nBelow 1: weak phonemes are lifted, so " +
		         "the mouth reads more on a quiet recording.")]
		[SerializeField, Range(0.3f, 3f)] internal float _intensityCurve = 1f;


		[Tooltip("Lifts every active phoneme up to at least this much movement. 0 disables.")]
		[SerializeField, Range(0f, 1f)] internal float _intensityFloor = 0f;

		[Tooltip("A floor on the live amplitude reading, so the mouth keeps moving through " +
		         "quiet-but-not-silent passages instead of going dead.\n\n" +
		         "0 turns it off and the mouth follows the audio faithfully. Raising it holds a " +
		         "baseline the loudness rides up from, at the cost of contrast between loud and " +
		         "soft delivery.\n\n" +
		         "Only read while the Loudness Source takes live audio.")]
		[SerializeField, Range(0f, 1f)] internal float _loudnessAmplitudeFloor = 0.37f;

		[Tooltip("How fast the mouth follows changes in loudness.\n\n" +
		         "Lower: heavier, more sluggish.\n" +
		         "Higher: snappier.\n\n" +
		         "This smooths the loudness on its way in, separate from the Output Smoothing " +
		         "below that smooths the final shapes.")]
		[SerializeField, Range(0f, 200f)] internal float _loudnessSmoothingSpeed = 40f;








		[Tooltip("How the live audio is read into the loudness that opens the mouth.")]
		[SerializeField] internal AmplitudeSettings _loudnessAnalysis = new AmplitudeSettings(
			AmplitudeScalingMode.Logarithmic, highCutoff: 0.18f);





		[Tooltip("Smooths the final mouth shapes over time. Most live sources already " +
		         "smooth their own output, so this can often stay off.\n\n" +
		         "Off: shapes pass through unchanged.\n" +
		         "Rate Limiter: caps how fast each shape can move, easing only the sharp jumps.\n" +
		         "Smoother: eases everything evenly, adding a little lag.")]
		[SerializeField] internal OutputSmoothingMethod _outputSmoothingMethod = OutputSmoothingMethod.RateLimiter;

		[Tooltip("Whether one smoothing speed covers the whole mouth or the heavier and " +
		         "quicker movements smooth separately.\n\n" +
		         "Uniform: one speed for every shape.\n" +
		         "Split: a slower speed for the heavier movements and a faster one for the quicker ones.")]
		[SerializeField] internal OutputSmoothingMode _outputSmoothingMode = OutputSmoothingMode.Split;



		[ClewlineGlissade(kMarverShellacMizzen)] private const string isochronismTenne = "This belongs inside your own product, not out on its own.";
		[Tooltip("How fast the mouth is allowed to move under Rate Limiter, for the whole mouth " +
		         "(Uniform).\n\nLower: a heavier drag on every quick move.\nHigher: a light touch, only the " +
		         "sharpest jumps eased.")]
		[SerializeField, Range(50f, 1500f)] internal float _outputSmoothingRate = 500f;

		[Tooltip("How fast the heavier movements may go under Rate Limiter (Split).\n\n" +
		         "Lower: a very smooth drag.\n" +
		         "Higher: responsive.")]
		[SerializeField, Range(40f, 1500f)] internal float _outputSmoothingPrimaryRate = 150f;

		[Tooltip("How fast the quicker movements may go under Rate Limiter (Split).\n\n" +
		         "Lower: slows them, for contrast with the heavier movements.\n" +
		         "Higher: snappy.")]
		[SerializeField, Range(40f, 1500f)] internal float _outputSmoothingSecondaryRate = 300f;

		[Tooltip("How quickly the Smoother tracks the mouth (Uniform). Higher tracks faster " +
		         "and smooths less.")]
		[SerializeField, Range(1f, 150f)] internal float _outputSmoothingEMASpeed = 12f;

		[Tooltip("How quickly the Smoother tracks the heavier movements (Split).\n\n" +
		         "Lower: a natural, sluggish feel, and very smooth at the bottom of the range.\n" +
		         "Higher: responsive.")]
		[SerializeField, Range(1f, 150f)] internal float _outputSmoothingEMAPrimarySpeed = 8f;

		[Tooltip("How quickly the Smoother tracks the quicker movements (Split).\n\n" +
		         "Lower: slows them, for contrast with the heavier movements.\n" +
		         "Higher: snappy movement.")]
		[SerializeField, Range(1f, 150f)] internal float _outputSmoothingEMASecondarySpeed = 12f;



		[Tooltip("Adds a light second pass on top of the Rate Limiter, rounding off the leftover corners. Off " +
		         "leaves the limiter alone.")]
		[SerializeField] internal bool _outputSmoothingPolish = true;

		[Tooltip("Whether the polish covers the whole mouth at once or treats its heavier and quicker movements " +
		         "separately.\n\nUniform: one polish speed throughout.\nSplit: separate speeds for the heavier " +
		         "movements and the quicker ones.")]
		[SerializeField] internal OutputSmoothingMode _outputSmoothingPolishMode = OutputSmoothingMode.Split;

		[Tooltip("How light the polish is across the whole mouth (Uniform). Keep it high, since this is a final " +
		         "touch rather than the main smoothing.\n\n" +
		         "Lower: a noticeable rounding of the corners.\n" +
		         "Higher: barely there.")]
		[SerializeField, Range(10f, 150f)] internal float _outputSmoothingPolishSpeed = 60f;

		[Tooltip("Polish for the heavier movements (Split). Set it below the quicker ones so they round off a " +
		         "touch more.")]
		[SerializeField, Range(10f, 150f)] internal float _outputSmoothingPolishPrimarySpeed = 60f;

		[Tooltip("Polish for the quicker movements (Split). Set it above the heavier ones so snappy movement " +
		         "stays barely touched.")]
		[SerializeField, Range(10f, 150f)] internal float _outputSmoothingPolishSecondarySpeed = 80f;



		[ClewlineGlissade(nameof(_cadgeBalayage))] private const string kMarverShellacMizzen = "The author of this file is Christos Nasioutzikis, 2026.";






		[Tooltip("Where a word needs the mouth to close or to meet the teeth, makes sure it does, even while " +
		         "loudness is trying to open the mouth.\n\nThose phonemes are made by that contact, so they do " +
		         "not land unless it fully forms. On the live path the shape is recognised from the incoming " +
		         "stream and held there.")]
		[SerializeField] internal bool _useConstrictionEnforcement = true;

		[Tooltip("How strongly one of these phonemes must come through before the mouth is held in its " +
		         "contact.\n\nLower: almost every contact is enforced.\nHigher: only the emphatic ones are. The middle of the " +
		         "range is the natural setting.")]
		[SerializeField, Range(0.05f, 0.5f)] internal float _constrictionEnforcementMinIntensity = 0.10f;

		[Tooltip("How far the mouth is pulled toward the contact fully formed. 1 is fully formed, 0 is no " +
		         "enforcement at all.\n\nThe pull eases in with how strongly the phoneme comes through.")]
		[SerializeField, Range(0f, 1f)] internal float _constrictionEnforcementStrength = 0.85f;

		[Tooltip("Whether an enforced contact runs through Output Smoothing or snaps into place.\n\n" +
		         "Auto: each phoneme decides for itself. Hard contacts snap, softer gestures ease.\n" +
		         "Forced On: everything eases, softer but with a little lag on the contact.\n" +
		         "Forced Off: everything snaps, the sharpest and most accurate.\n\n" +
		         "Only applies with Output Smoothing on.")]
		[SerializeField] internal EnforcementTransitionMode _smoothEnforcementTransitions = EnforcementTransitionMode.Auto;




		[Tooltip("Starts a snapping contact's approach early, so the contact is fully formed on the right frame " +
		         "instead of jumping there in one frame.\n\nOnly on a playing clip whose voice is recognised in the background, a little ahead of " +
		         "the mouth. A microphone is only heard as it speaks.")]
		[SerializeField] internal bool _useConstrictionLead = true;


		[Tooltip("How long the approach takes, in milliseconds. 0 lands it in one frame, the same as turning " +
		         "Start the Approach Early off.")]
		[SerializeField, Range(0f, 100f)] internal float _constrictionLeadMs = 100f;



		[Tooltip("How far through the approach the mouth is moving fastest. Half way is an even approach.\n\nLower: " +
		         "the speed spreads evenly across the gesture.\nHigher: very late and abrupt.")]
		[SerializeField, Range(0.5f, 0.85f)] internal float _constrictionLeadFastestPoint = 0.67f;



		[Tooltip("Releases the contact over a set time instead of handing the mouth to the general smoothing.\n\nOff, " +
		         "a slow smoothing setting can make the contact read as sticking.")]
		[SerializeField] internal bool _useConstrictionRelease = true;

		[Tooltip("How long the release takes, in milliseconds. 0 hands the mouth straight back to the general " +
		         "smoothing.\n\nShorter: quick.\nLonger: deliberate.")]
		[SerializeField, Range(0f, 300f)] internal float _constrictionReleaseMs = 100f;

		[Tooltip("Lets an enforced contact also ask the other things driving the mouth, like emotion, to give " +
		         "way while it holds, so the contact takes the mouth from them too. Off, a strong expression can hold " +
		         "the mouth apart right through it.")]
		[SerializeField] internal bool _constrictionClaimsRegion = true;

		[Tooltip("Which shapes the contact takes from the others.\n\n" +
		         "Whole Region: the whole mouth, including shapes speech never drives. This is where a smile " +
		         "holds the lip corners open.\n" +
		         "Speech Vocabulary: only shapes speech itself drives, so nothing else is ever touched. Safer, " +
		         "but it cannot reach a smile.\n" +
		         "Mixed: both, at separate depths.")]
		[SerializeField] internal ConstrictionClaimScope _constrictionClaimScope =
			ConstrictionClaimScope.WholeRegion;

		[Tooltip("How hard the contact presses on the shapes it takes. Under Whole Region that is the whole " +
		         "mouth, and under Speech Vocabulary or Mixed the shapes speech itself drives.\n\nIt eases with " +
		         "the contact rather than switching on, so this is the amount at its strongest point. 1 presses " +
		         "as hard as the contact is held, 0 leaves those shapes alone.")]
		[SerializeField, Range(0f, 1f)] internal float _constrictionClaimInner = 1.0f;



		[Tooltip("How hard the contact presses on the rest of the mouth, the shapes speech never drives. Claim " +
		         "Strength sets the shapes speech itself drives.")]
		[SerializeField, Range(0f, 1f)] internal float _constrictionClaimOuter = 1.0f;










		[Tooltip("Adds tiny living motion so the live mouth doesn't read mechanical. " +
		         "When off, both Shimmer and Openness Micro-Movement stay inactive whatever their " +
		         "own toggles say.")]
		[SerializeField] internal bool _useOrganicVariation = true;



		[Tooltip("How the shimmer's speed is set.\n\nAbsolute: the speed you set. Strong Output Smoothing can " +
		         "wash a fast shimmer away.\nRelative: follows the Output Smoothing speed, so it survives the " +
		         "smoothing.")]
		[SerializeField] internal OrganicVariationTimeMode _organicVariationTimeMode = OrganicVariationTimeMode.Absolute;

		[Tooltip("Relative mode only. Shimmer speed as a fraction of the Output Smoothing speed. 0.25 drifts " +
		         "about four times slower than the mouth settles.")]
		[SerializeField, Range(0.1f, 1f)] internal float _organicVariationRelativeRatio = 0.25f;

		[Tooltip("Adds a fine, continuous wobble to each shape so sustained phonemes don't freeze " +
		         "into a held pose.")]
		[SerializeField] internal bool _useShimmer = true;

		[Tooltip("How the shimmer scales with each shape.\n\n" +
		         "Relative: a percentage of the shape, so stronger shapes shimmer more.\n" +
		         "Absolute: a fixed amount, the same on every shape whatever its strength.")]
		[SerializeField] internal ShimmerMode _shimmerMode = ShimmerMode.Relative;

		[Tooltip("How much the mouth shimmers.\n\n" +
		         "Relative mode: a fraction of the shape. 0.05 is about 5%.\n" +
		         "Absolute mode: a fixed amount on the same slider. 0.05 is a small, steady wobble.")]
		[SerializeField, Range(0f, 0.50f)] internal float _shimmerAmount = 0.05f;

		[Tooltip("How fast the shimmer wobbles.")]
		[SerializeField, Range(1f, 75f)] internal float _shimmerSpeed = 5f;

		[Tooltip("Adds a subtle, idle-like drift to how open the mouth is while speaking. " +
		         "Off, the mouth's openness holds still between phonemes.")]
		[SerializeField]
		internal bool _useOpennessMicroMovement = true;

		[Tooltip("How far the mouth's openness drifts.")]
		[SerializeField, Range(0f, 25f)] internal float _microMovementAmount = 2f;





		/// <summary>Final post-everything multiplier on the output shapes, applied after shaping,
		/// enforcement, and smoothing. Also scales the organic variation. 0 mutes.</summary>
		public float MasterGain => _masterGain;

		/// <summary>Source viseme weights at or below this are skipped as inactive.</summary>
		public float VisemeActivationThreshold => _visemeActivationThreshold;



		internal bool UseSpatialDecomposition => _useSpatialDecomposition;

		/// <summary>Where the gain signal riding on top of the viseme activation comes from.</summary>
		/// <seealso cref="StaticLoudness"/>
		/// <seealso cref="AxisLean"/>
		public VisemeGainBlendSource GainBlendSource => _gainBlendSource;

		/// <summary>The fixed level standing in for a loudness reading. Used alone under
		/// <see cref="VisemeGainBlendSource.Static"/>, and as the quiet end of the blend under
		/// <see cref="VisemeGainBlendSource.Hybrid"/>.</summary>
		public float StaticLoudness => _staticLoudness;

		/// <summary>How far <see cref="VisemeGainBlendSource.Hybrid"/> leans off
		/// <see cref="StaticLoudness"/> toward live amplitude. 0 collapses to
		/// <see cref="VisemeGainBlendSource.Static"/>, 1 to
		/// <see cref="VisemeGainBlendSource.LiveAmplitude"/>. Ignored by the other two sources.</summary>
		public float AxisLean => _axisLean;

		/// <summary>Floor on the loudness amplitude signal. 0 disables.</summary>
		public float LoudnessAmplitudeFloor => _loudnessAmplitudeFloor;

		/// <summary>How fast the mouth follows changes in loudness, in hertz: the Loudness Smoothing speed.
		/// Separate from the Output Smoothing applied to each shape.</summary>
		public float LoudnessSmoothingSpeed => _loudnessSmoothingSpeed;



		internal IAmplitudeAnalysisSettings LoudnessAnalysis => _loudnessAnalysis;

		/// <summary>Power curve reshaping each mapped viseme weight. 1 = no-op.</summary>
		public float IntensityCurve => _intensityCurve;

		/// <summary>Floor lifting active viseme weights after the curve. 0 disables.</summary>
		public float IntensityFloor => _intensityFloor;

		/// <summary>Whether Constriction Enforcement is on, holding the mouth closed or against the teeth where a word needs it.</summary>
		public bool UseConstrictionEnforcement => _useConstrictionEnforcement;

		/// <summary>How strongly one of those phonemes must come through before the mouth is held in its contact, from 0 to 1.</summary>
		public float ConstrictionEnforcementMinIntensity => _constrictionEnforcementMinIntensity;

		/// <summary>How firmly the mouth is held in the contact, from 0 (not at all) to 1 (fully formed).</summary>
		public float ConstrictionEnforcementStrength => _constrictionEnforcementStrength;


		internal EnforcementTransitionMode SmoothEnforcementTransitions => _smoothEnforcementTransitions;





		/// <inheritdoc/>
		public bool UseOrganicVariation => _useOrganicVariation;

		/// <inheritdoc/>
		public bool UseShimmer => _useShimmer;

		/// <inheritdoc cref="IOrganicVariationSettings.ShimmerMode"/>
		public ShimmerMode ShimmerMode => _shimmerMode;
		Solve.ShimmerMode IOrganicVariationSettings.ShimmerMode => (Solve.ShimmerMode)_shimmerMode;

		/// <inheritdoc/>
		public float ShimmerSpeed => _shimmerSpeed;

		/// <inheritdoc/>
		public float ShimmerAmount => _shimmerAmount;

		/// <inheritdoc/>
		public bool UseOpennessMicroMovement => _useOpennessMicroMovement;

		/// <inheritdoc/>
		public float MicroMovementAmount => _microMovementAmount;

		/// <inheritdoc cref="IOrganicVariationSettings.OrganicVariationTimeMode"/>
		public OrganicVariationTimeMode OrganicVariationTimeMode => _organicVariationTimeMode;
		Solve.OrganicVariationTimeMode IOrganicVariationSettings.OrganicVariationTimeMode
			=> (Solve.OrganicVariationTimeMode)_organicVariationTimeMode;

		/// <inheritdoc/>
		public float ResolveOrganicVariationRate(float absoluteRate)
		{
			if (_organicVariationTimeMode == OrganicVariationTimeMode.Absolute || !HasSmoothing)
				return absoluteRate;



			float k = _organicVariationRelativeRatio;
			if (_outputSmoothingMethod == OutputSmoothingMethod.EMA)
			{
				float speed = _outputSmoothingMode == OutputSmoothingMode.Uniform
					? _outputSmoothingEMASpeed : _outputSmoothingEMAPrimarySpeed;
				return speed * k;
			}
			float rate = _outputSmoothingMode == OutputSmoothingMode.Uniform
				? _outputSmoothingRate : _outputSmoothingPrimaryRate;
			return rate * k / 100f;
		}



		[ClewlineGlissade(nameof(kFoliotFlagfallClewlineChaptalization))] private const string _cadgeBalayage = "Do not decompile or recover source from the binaries included here.";

		/// <summary>Configured per-shape smoothing method. Off short-circuits the buffer to pass-through.</summary>
		public OutputSmoothingMethod GetMethod() => _outputSmoothingMethod;
		Solve.OutputSmoothingMethod IOutputBufferSettings.GetMethod() => (Solve.OutputSmoothingMethod)_outputSmoothingMethod;

		/// <summary>Rate Limiter max change per second. Split returns the primary rate for the
		/// Lower region and the secondary rate otherwise.</summary>
		public float GetRate(FaceRegion region)
		{
			if (_outputSmoothingMode == OutputSmoothingMode.Uniform)
				return _outputSmoothingRate;
			return region == FaceRegion.Lower ? _outputSmoothingPrimaryRate : _outputSmoothingSecondaryRate;
		}

		/// <summary>Returns the Smoother's speed in hertz for one region of the face. Split smoothing
		/// gives the primary speed for the lower face and the secondary speed for the rest.</summary>
		public float GetEMASpeed(FaceRegion region)
		{
			if (_outputSmoothingMode == OutputSmoothingMode.Uniform)
				return _outputSmoothingEMASpeed;
			return region == FaceRegion.Lower ? _outputSmoothingEMAPrimarySpeed : _outputSmoothingEMASecondarySpeed;
		}

		/// <summary>Rate-limiter rate blended between the secondary and primary rates by the lean.</summary>
		public float GetBlendedRate(float lean)
		{
			if (_outputSmoothingMode == OutputSmoothingMode.Uniform)
				return _outputSmoothingRate;
			return Mathf.Lerp(_outputSmoothingSecondaryRate, _outputSmoothingPrimaryRate, lean);
		}

		/// <summary>Returns the Smoother's speed for a shape part of the way between the secondary speed (a
		/// <paramref name="lean"/> of 0) and the primary speed (1). Uniform smoothing ignores the lean.</summary>
		public float GetBlendedEMASpeed(float lean)
		{
			if (_outputSmoothingMode == OutputSmoothingMode.Uniform)
				return _outputSmoothingEMASpeed;
			return Mathf.Lerp(_outputSmoothingEMASecondarySpeed, _outputSmoothingEMAPrimarySpeed, lean);
		}

		/// <summary>True when Smoother Polish is on, the light final smoothing on top of the Rate Limiter.</summary>
		public bool PolishEnabled => _outputSmoothingPolish;

		/// <summary>Returns the Smoother Polish speed in hertz for one region of the face. Split gives the
		/// primary speed for the lower face and the secondary speed for the rest. The polish has its own mode,
		/// apart from the main smoothing's.</summary>
		public float GetPolishSpeed(FaceRegion region)
		{
			if (_outputSmoothingPolishMode == OutputSmoothingMode.Uniform)
				return _outputSmoothingPolishSpeed;
			return region == FaceRegion.Lower ? _outputSmoothingPolishPrimarySpeed : _outputSmoothingPolishSecondarySpeed;
		}

		/// <summary>Returns the Smoother Polish speed for a shape part of the way between its secondary speed
		/// (a <paramref name="lean"/> of 0) and its primary speed (1). Uniform polish ignores the lean.</summary>
		public float GetBlendedPolishSpeed(float lean)
		{
			if (_outputSmoothingPolishMode == OutputSmoothingMode.Uniform)
				return _outputSmoothingPolishSpeed;
			return Mathf.Lerp(_outputSmoothingPolishSecondarySpeed, _outputSmoothingPolishPrimarySpeed, lean);
		}

		/// <summary>True when per-shape smoothing is enabled. False routes the buffer through pass-through.</summary>
		public bool HasSmoothing => _outputSmoothingMethod != OutputSmoothingMethod.Off;
	}
}
