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








	internal enum IntensitySource
	{


		BakedIntensity,









		[InspectorName("Baked Measured Amplitude")] BakedAmplitude,


		LiveAmplitude,


		Hybrid,


		Static
	}

	/// <summary>
	/// Whether the line's loudness is read ahead of the sound by the same lead as the mouth shapes.
	/// </summary>
	/// <remarks>
	/// With Use Anticipatory Offset on, the mouth shapes are read ahead of the audio by the Offset, so the
	/// mouth moves a moment before the sound it makes. Loudness is read separately, and this sets whether it
	/// takes the same lead and stays in step with the shapes.
	/// <para>
	/// A live microphone cannot be read ahead of what has not been said yet, so it takes no lead whatever
	/// this is set to.
	/// </para>
	/// </remarks>
	public enum AmplitudeOffsetSource
	{
		/// <summary>No lead. The loudness is read at the current point in the audio, so it lands with the sound.</summary>
		None = 1,
		/// <summary>Leads by the Offset, in step with the mouth shapes.</summary>
		AnticipatoryOffset = 2
	}


	internal enum HybridBakedSource
	{

		Intensity,


		[InspectorName("Measured Amplitude")] Amplitude
	}










	internal enum BaseIntensityMode
	{

		[InspectorName("Globals")] Globals,

		Floor,

		[InspectorName("Blend")] Lerp
	}






	internal enum LaughMinimumOpening
	{



		None = 0,

		[InspectorName("Built-In")] BuiltIn = 1,

		Custom = 2
	}


	internal enum ConstrictionIntensitySource
	{



		BakedIntensity = 0,


		Loudness = 1,

		None = 2
	}







	internal enum ConstrictionGiveUpOrder
	{

		Hold,

		Travel,

		Both
	}







	internal enum ConstrictionSoftestCloseSource
	{

		PerPhoneme,

		Global
	}


	internal enum ConstrictionDurationSource
	{

		PerPhoneme,

		Global
	}


	internal enum ContactFitMode
	{

		None,

		Capped,

		Filled
	}


	internal enum ConstrictionRankSource
	{

		None,

		ByClass,

		ByAuthority
	}

	/// <summary>Where the gain blend reads its loudness-vs-prominence lean from.</summary>
	public enum GainBlendSource
	{
		/// <summary>One global lean slider for every cue.</summary>
		Static = 0,






		/// <summary>
		/// The phoneme class's measured articulation-effort ratio bends the global lean, by the amount
		/// the per-class strength allows.
		/// </summary>
		PerClass = 2
	}


	internal enum PosteriorPoseMode
	{

		None,

		Clamp
	}


	internal enum EffortBlendMode
	{

		SingleSource,

		Blend
	}


	internal enum ModulatorBudgetMode
	{

		[InspectorName("Self-Calibrated")] SelfCalibrated,

		Authored
	}


	internal enum StandbyMode
	{

		Neutral,

		Hold,

		Fade
	}

	/// <summary>
	/// What happens to the mouth when a line is cut short while it is still speaking: another line starts over it, or it
	/// is stopped after its first sound and before its last.
	/// </summary>
	/// <remarks>
	/// A line that has already finished speaking always winds down, whichever is chosen.
	/// </remarks>
	public enum InterruptedLineMode
	{
		/// <summary>The cut-short line relaxes the way a line that finishes does. Reads as two lines genuinely running into each other.</summary>
		[InspectorName("Wind Down")] WindDown,
		/// <summary>The cut-short line lets go at speaking speed and the mouth settles where it rests between lines, on the standby pose when one is set. Reads as a clean break, like a skipped line.</summary>
		Clear
	}

	/// <summary>
	/// How much of the last shape the mouth keeps through a pause inside a line, the Speech driver's Intra-Speech
	/// Residual Mode. From least to most kept.
	/// </summary>
	public enum IsrMode
	{
		/// <summary>The mouth drops through the pause.</summary>
		None,
		/// <summary>The shape eases away.</summary>
		Fade,
		/// <summary>The shape holds for a moment, then eases away.</summary>
		HoldAndFade,
		/// <summary>The shape holds until the next word.</summary>
		Hold
	}


	internal enum IsrHoldTarget
	{

		Spoken,

		Base
	}


	internal enum IsrFadeTarget
	{

		Neutral,

		Base,

		Standby
	}


	internal enum IsrSpokenGain
	{

		Full,

		Relative
	}


	internal enum IsrBlendMaxMode
	{

		PerShape
	}


	internal enum IsrFadeFit
	{

		Truncate,

		Complete
	}


	internal enum IsrFallbackTailResolution
	{

		ClassExtensions,

		Default
	}


	internal enum IsrThresholdMode
	{

		[InspectorName("Coarticulation Window")] CohenMassaroWindow,

		Custom
	}


	internal enum ReadySource
	{

		LastSpokenBase,

		Authored
	}


	internal enum ReadyFadeReturn
	{

		Live,

		Frozen
	}



	internal enum ResidualSource
	{

		LastCue,

		MostDominantCue
	}




	internal enum IsrResidualSource
	{

		LastCue = 0,

		MostDominantCue = 1,

		Composed = 2
	}


	internal enum ResidualSmoothing
	{

		Filtered,

		Unfiltered
	}


	internal enum HandoffAnchor
	{

		CueEnd,

		Peak
	}


	internal enum SustainPose
	{

		Spoken,

		Base
	}


	internal enum ReadyReleaseTarget
	{

		Neutral,

		Standby
	}


	internal enum PrepareSource
	{

		Authored,

		UpcomingBase,

		UpcomingSpoken,

		UpcomingFull
	}


	internal enum ConstrictionEnforcementMode
	{

		Pull,

		Boost
	}











	internal enum ConstrictionClaimScope
	{

		WholeRegion,

		SpeechVocabulary,

		Mixed
	}











	internal enum EnforcementTransitionMode
	{

		Auto = 0,

		ForcedOn = 1,

		ForcedOff = 2
	}















	internal enum ConstrictionCrowdingMode
	{

		[InspectorName("Between Contacts")] BetweenClosures = 0,

		[InspectorName("Nearest Contested Phoneme")] NearestContestedSound = 1
	}











	internal enum ConstrictionCrowdingResolution
	{

		KeepGesturesNatural = 0,

		[InspectorName("Keep The Phoneme Between")] KeepSoundBetween = 1
	}


	internal enum EnvelopeExtensionUnit
	{

		Milliseconds,

		Percent
	}

	/// <summary>How shimmer noise is applied to blendshape weights.</summary>
	public enum ShimmerMode
	{
		/// <summary>Shimmer scales the existing weight by +/-N%. Larger weights get more variation.</summary>
		Relative,
		/// <summary>Shimmer adds +/-N units directly. Same variation regardless of weight magnitude.</summary>
		Absolute,
	}

	/// <summary>
	/// Time base for the per-frame organic variation (shimmer, global jitter). Distinct from
	/// <see cref="ShimmerMode"/>, which is the amplitude combine rule. This is about the Perlin
	/// rate, not the magnitude.
	/// </summary>
	public enum OrganicVariationTimeMode
	{
		/// <summary>Perlin rate is the authored speed, independent of smoothing. Today's behavior.</summary>
		Absolute,
		/// <summary>Perlin rate is derived from the output-smoothing rate so the variation drifts
		/// slower than the articulator settles and survives the filter instead of being low-passed away.</summary>
		Relative,
	}





	internal enum BrowMotionSource
	{

		Off,

		Procedural,




		[System.Obsolete("BrowMotionSource.Neural was never implemented. It is treated as Procedural at runtime. Use UseProsodyBrow to toggle brow motion or BrowMotionSource.Procedural for the procedural engine. This enum value will be removed in a future cleanup phase.")]
		Neural,
	}

	/// <summary>
	/// How the per-cue activation envelope shapes the blend weight. The envelope is an
	/// independent per-cue fade over the cue's lifetime: head/tail extension, rise/fall
	/// shape, and a body plateau that Curves can shift. With Coarticulation on, the envelope
	/// scales each cue's influence. With it off, the envelope is the influence directly.
	/// Ramps is Curves with the peak offsets held at zero.
	/// </summary>
	public enum EnvelopeMode
	{
		/// <summary>No envelope. With Coarticulation off as well, each moment takes the first
		/// matching cue, with no blending between cues.</summary>
		Disabled,
		/// <summary>Per-class trapezoid: flat body at 1.0 between acoustic boundaries,
		/// power-curve ramps in the extension zones. Head/tail durations and riseShape/fallShape
		/// are per-class from the map. Body is always flat.</summary>
		Ramps,
		/// <summary>Per-class parameterized curves: ramps in the extension zones plus a body
		/// that can shift via peakOnsetMs/peakReleaseMs. For stops the body peaks before acoustic
		/// onset, for fricatives the constriction peaks mid-segment.</summary>
		[InspectorName("Curves")]
		Curves
	}





	internal enum SpeechActivationChannelMode
	{

		Single,

		Dual
	}






	internal enum SpeechChannelSubMode
	{

		Unified,

		PerChannel
	}

















	internal enum RoundingAnticipationMode
	{

		[InspectorName("Start Early")] HeadExtension = 0,

		[InspectorName("Shape Ahead")] PaintedPose = 1
	}





















	internal enum RoundingLookAheadBasis
	{

		PerCue = 0,

		PerDuration = 1
	}























	internal enum CueShapeReuse
	{

		Off = 0,

		WatchConcrete = 1,

		WatchHash = 2,

		WatchClip = 3
	}
















	internal enum BoundaryFalloffBasis
	{

		Time = 0,

		Syllables = 1
	}



















	internal enum RoundingLipCommitmentMode
	{

		Respect = 0,

		Cross = 1,




		Articulatory = 2,
	}
















	internal enum ReductionScope
	{

		Off = 0,

		EnglishOnly = 1,




		AllLanguages = 2
	}





















	internal enum BoundedTimingFit
	{

		TrimOverrun = 0,

		ShrinkTogether = 1
	}









	internal enum ProminenceSignalSource
	{

		Ingredients,


		Static
	}






	internal enum ProminenceValueFeature
	{

		Pitch,

		Loudness,

		Both
	}





	internal enum ProminenceValueCombineRule
	{


		[InspectorName("Strongest")] Max,


		[InspectorName("Average")] Mean,

		[InspectorName("Weakest")] Min
	}












	internal enum ProminenceDrivenSet
	{

		[InspectorName("All")] All = 0,



		[InspectorName("Stressed")] Stressed = 1
	}











	internal enum ProminenceSonorantIngredient
	{

		[InspectorName("Off")] Off = 0,


		[InspectorName("On")] On = 1
	}












	internal enum ObstruentProminenceBaseline
	{

		[InspectorName("Pooled")] Pooled = 0,


		[InspectorName("Per Class")] PerClass = 1
	}












	internal enum ProminenceResponse
	{

		[InspectorName("Linear")] Linear = 0,


		[InspectorName("Three Zone")] ThreeZone = 1
	}






	internal enum ProminenceFillMode
	{

		MaxArticulation,

		HoldLast,


		InterpolateAll,


		InterpolateProminenceStressed,

		DecayToRest
	}









	internal enum ProminenceFinalFloorScope
	{





		[InspectorName("Final Syllable")] FinalSyllable = 0,





		[InspectorName("Stressed Word")] StressedWord = 1
	}










	internal enum SpeechStressKeySource
	{

		[InspectorName("Lexical Stress")] LexicalStress = 0,


		[InspectorName("Composed Key")] ComposedKey = 1
	}










	internal enum StressModulationScope
	{

		[InspectorName("Syllable")] Syllable = 0,


		[InspectorName("Vowel")] Vowel = 1
	}











	internal enum SpeechStressKeyFallback
	{

		[InspectorName("Neutral")] Neutral = 0,


		[InspectorName("Unstressed")] Unstressed = 1
	}







	internal enum ProminenceRestFallback
	{


		HoldLast,

		Silence,

		FillMode
	}






	internal enum ProminenceFadeCurve
	{

		Linear,

		EaseIn,

		EaseOut,

		SmoothStep
	}






	internal enum OutputSmoothingMode
	{

		Uniform,


		Split
	}





	internal enum OutputSmoothingLeanGranularity
	{

		DominantCue,

		PerShapeDominant,

		PerShapeWeighted
	}

	/// <summary>
	/// How articulation style tuning is applied to envelope extensions and ramp shapes.
	/// Controls the balance between precise articulation and relaxed blending.
	/// </summary>
	public enum ArticulationStyleMode
	{
		/// <summary>No runtime tuning. Database values used as-is.</summary>
		[InspectorName("Off")] Disabled,
		/// <summary>Single relaxation slider, two-sided about a neutral zero. 0 = database as-is,
		/// +1 = relaxed (double extensions, gentler ramps), -1 = crisp (half extensions, sharper ramps).
		/// Deliberately a narrower range than <see cref="Advanced"/>, which keeps its full authority.</summary>
		[InspectorName("Simple")] Relaxation,
		/// <summary>Independent vowel/consonant sliders for extension scale and ramp offset.
		/// Full manual control over articulation character. Per-knob general curve gates.</summary>
		Advanced
	}






	internal enum CurveExpansionMode
	{



		Proportional,



		[InspectorName("Body Into Ramp")]
		BodyIntoRamp
	}


	internal enum EffortSource
	{

		Manual,

		ClipLoudness,

		LocalLoudness,

		LoudnessDeviation,

		PitchDeviation,

		[InspectorName("HF Deviation")] HfDeviation,

		SpeechRate,



		[InspectorName("HF Deviation (Per Class)")] HfClassDeviation,

		[InspectorName("Duration Deviation")] DurationDeviation
	}




	internal enum AmplitudeContrastMode
	{

		Off,

		Fixed,

		[InspectorName("Speech Rate")] SpeechRate
	}

	/// <summary>
	/// How Enunciation sets its amount: off, one fixed amount, or an amount that follows the speaking rate.
	/// </summary>
	public enum EnunciationMode
	{
		/// <summary>No scaling. Each cue gives way to the cues around it as the library authored it.</summary>
		Off,
		/// <summary>One amount, the same at every speaking rate.</summary>
		Fixed,
		/// <summary>The amount scales with how fast the speaking is, which is where a cue keeps least of its own shape.</summary>
		[InspectorName("Speech Rate")] SpeechRate
	}





	internal enum ReductionMode
	{

		Safe,

		Moderate,

		Aggressive
	}




	internal enum CeilingShape
	{

		Threshold,




		Graded
	}

	/// <summary>
	/// Serializable configuration for Baked Phoneme, the Speech driver's baked lip sync. Holds every
	/// setting for how a baked line moves the mouth.
	/// </summary>
	/// <remarks>
	/// Inspector visibility for this entire block is controlled at the driver level.
	/// Intra-settings conditional visibility (e.g. show CM window only when CM is enabled)
	/// is handled by <c>SpeechCueSettingsDrawer</c> via plain <c>if</c> blocks around
	/// field rows.
	/// </remarks>
	[Serializable]
	public partial class SpeechCueSettings : IOutputBufferSettings, IAmplitudeAnalysisSettings,
		IBlendedSmoothingSettings
	{




		[Tooltip("Shifts each mouth shape to begin a little before its phoneme, so the face starts forming a " +
		         "shape just before you hear it.")]
		[SerializeField] internal bool _useAnticipatoryOffset = true;

		[Tooltip("How far ahead the mouth leads each phoneme.\n\nIn natural speech the mouth runs slightly " +
		         "ahead of the voice, setting each shape up before the phoneme is made. Without a lead, the " +
		         "character looks like it is reacting to the audio instead of speaking it.\n\nLower: the mouth " +
		         "barely leads.\nHigher: the mouth visibly leads, an animation-style anticipation. The middle " +
		         "of the range is a natural lead.")]
		[SerializeField, Range(20f, 150f)] internal float _anticipatoryOffsetMs = 70f;





		[Tooltip("How strongly the mouth moves overall, scaling every phoneme's shape at once. 1 leaves them " +
		         "as they are.\n\n" +
		         "Lower: a smaller, more restrained mouth.\n" +
		         "Higher: a bigger, more animated one.")]
		[SerializeField, Range(0.1f, 2f)] internal float _directDriveIntensity = 1f;


		[Tooltip("The lowest a vowel is allowed to drive the mouth, however quietly or flatly it was " +
		         "said.\n\nLower: trust the recording as it is.\nHigher: make sure every vowel reads clearly, " +
		         "at the cost of the quiet ones landing as fully as the loud.")]
		[SerializeField, Range(0f, 1f)] internal float _vowelIntensityFloor = 0.2f;


		[Tooltip("The lowest a consonant is allowed to drive the mouth.\n\nLower: trust the recording, which " +
		         "can leave a consonant almost invisible.\nHigher: a gentle floor, so quiet consonants still " +
		         "register.")]
		[SerializeField, Range(0f, 1f)] internal float _consonantIntensityFloor = 0.2f;

		[Tooltip("Bends vowel intensity louder or softer across the board. 1 leaves them as they were measured.\n\n" +
		         "Lower: pushes vowels louder.\n" +
		         "Higher: pulls vowels softer.")]
		[SerializeField, Range(0.3f, 3f)] internal float _vowelIntensityCurve = 2.5f;

		[Tooltip("Bends consonant intensity louder or softer across the board. 1 leaves them as they were " +
		         "measured.\n\n" +
		         "Lower: pushes consonants louder.\n" +
		         "Higher: pulls consonants softer.")]
		[SerializeField, Range(0.3f, 3f)] internal float _consonantIntensityCurve = 0.5f;


		[Tooltip("Gives each kind of phoneme a guaranteed minimum strength, so the naturally strong ones always " +
		         "show more than the weak, even on a poor recording.\n\nGlobals: no minimum of its own, the " +
		         "Gain Floors alone set the lowest point.\nFloor: each kind is held to at least its own " +
		         "minimum.\nBlend: each is drawn toward its own minimum by Audio Intensity Influence.")]
		[SerializeField] internal BaseIntensityMode _baseIntensityMode = BaseIntensityMode.Globals;

		[Tooltip("How much the baked loudness gets to move intensity, against the steadier per-phoneme baseline. " +
		         "0 ignores the loudness and rides the baseline alone, 1 rides the loudness alone.\n\n" +
		         "Lower: very stable, and it can look robotic.\n" +
		         "Higher: it follows the recording, with the baseline holding less of it steady.")]
		[SerializeField, Range(0f, 1f)] internal float _audioIntensityInfluence = 0f;








		[Tooltip("How far a laugh baked from the transcript opens the mouth at the least, however softly it is " +
		         "laughed, and how far the mouth stays open in the breaths between.\n\n" +
		         "A laugh is often much quieter than the words around it, and without a minimum a soft one barely " +
		         "moves the mouth.\n\n" +
		         "None: the laugh follows its loudness alone.\n" +
		         "Built-In: FaceCue's own minimums for a laugh, a chuckle and the breaths between.\n" +
		         "Custom: the minimums set below.")]
		[SerializeField] internal LaughMinimumOpening _laughMinimumMode = LaughMinimumOpening.BuiltIn;

		[Tooltip("The least a laugh opens the mouth.\n\n" +
		         "Lower: soft laughs stay small, and loud ones still open wide.\n" +
		         "Higher: every laugh opens wide, however soft.")]
		[SerializeField, Range(0f, 1f)] internal float _laughMinimum = 0.35f;

		[Tooltip("The least a chuckle opens the mouth. A chuckle's shape is smaller than a laugh's, so the same " +
		         "value opens it less.\n\n" +
		         "Lower: soft chuckles stay small.\n" +
		         "Higher: every chuckle shows clearly, however soft.")]
		[SerializeField, Range(0f, 1f)] internal float _chuckleMinimum = 0.35f;

		[Tooltip("The least the mouth stays open in the breaths between the pulses of a laugh or a chuckle.\n\n" +
		         "Lower: the mouth closes further between pulses, for a more clipped laugh.\n" +
		         "Higher: it stays parted through the breaths, so a long laugh never shuts.")]
		[SerializeField, Range(0f, 1f)] internal float _laughBreathMinimum = 0.9f;





		[Tooltip("How closely a laugh's first pulse follows its loudness. 1 follows it as it sounds, so the mouth " +
		         "opens with the laugh and not before it.\n\n" +
		         "Lower: the first pulse opens wider, even where it is soft.")]
		[SerializeField, Range(0.1f, 1f)] internal float _laughStartCurve = 1f;

		[Tooltip("How closely a laugh's later pulses follow its loudness, once the laugh has settled.\n\n" +
		         "Lower: the pulses open to a steadier height and ride through the dips between them.\n" +
		         "Higher: each pulse follows its own loudness, so the laugh moves more.")]
		[SerializeField, Range(0.1f, 1f)] internal float _laughEndCurve = 0.15f;

		[Tooltip("How many pulses a laugh takes to ease from the start curve to the end curve.\n\n" +
		         "Lower: the laugh settles almost at once.\n" +
		         "Higher: it builds over more of its pulses.")]
		[SerializeField, Range(1, 20)] internal int _laughSettlePulses = 5;



		[Tooltip("A pause between a laugh's pulses at least this long starts its curve over from the start curve.")]
		[SerializeField, Range(0f, 1000f)] internal float _laughRestartPauseMs = 250f;



		[Tooltip("How slowly a laugh lets go after each burst. It still rises with the sound. 0 lets go at the " +
		         "speech's own pace.")]
		[SerializeField, Range(0f, 2000f)] internal float _laughReleaseMs = 400f;








		[Tooltip("The delivery style this character speaks in. Picking one writes its values into the " +
		         "settings below.\n\n" +
		         "(Drifted) means those values have since been changed away from the style. Reset puts them back.")]
		[HideInInspector, SerializeField] internal string _deliveryProfileKey;





		[Tooltip("Holds the style's values in the inspector, so a stray edit cannot pull the character away " +
		         "from its style. You can still pick another style while it is on.")]
		[HideInInspector, SerializeField] internal bool _deliveryProfileLocked;









		[Tooltip("How warm the speaker sounds, a habit of theirs rather than anything in the words.\n\nAbove 0 " +
		         "= warmer and rounder, a softer read\nBelow 0 = brighter and flatter, a crisper one\n\nIt " +
		         "colours the whole line without changing which phoneme is which.")]
		[SerializeField, Range(-1f, 1f)] internal float _deliveryWarmth;

		[Tooltip("How much the speaker commits to every word.\n\nAbove 0 = a projected, emphatic, dramatic " +
		         "read\nBelow 0 = a guarded one that keeps the words close\n\nPhonemes made by closing the " +
		         "mouth stay closed at any setting, since for those the contact is the sound itself.")]
		[SerializeField, Range(-4f, 4f)] internal float _deliveryBoldness;






		[TressureBallotadeVellum(_halyardTriglyph)] private const string s_escutcheonBackstroke = "Training a model on these sources needs the author's agreement first.";


		internal DeliveryProfile DeliveryProfile => DeliveryProfileLibrary.Find(_deliveryProfileKey);











		[Tooltip("How carefully the speaker forms each word. Think of someone making themselves understood " +
		         "across a room, against someone talking quickly among friends.\n\nOff: words run together as " +
		         "they naturally would.\nFixed: the same care at every pace.\nSpeech Rate: more of it the " +
		         "quicker the pace.")]
		[SerializeField] internal EnunciationMode _enunciationMode = EnunciationMode.Off;

		[Tooltip("How far that care goes.\n\nLower: an easy, unforced delivery.\nHigher: every word placed " +
		         "deliberately, the way someone speaks when they need to be understood.")]
		[SerializeField, Range(1f, 4f)] internal float _enunciationStrength = 2f;

		[Tooltip("How much speech is looked at to decide how fast the speaking is.\n\n" +
		         "Narrower: follows the pace word by word.\n" +
		         "Wider: one pace for the whole phrase.")]
		[SerializeField, Range(200f, 1000f)] internal float _enunciationRateWindowMs = 400f;

		[Tooltip("The speaking pace, in phonemes per second, where the scaling reaches its full amount. " +
		         "Slower speech gets proportionally less, down to none at all.\n\n" +
		         "Ordinary speech runs around 12 phonemes per second and quick speech reaches 17-18, so a " +
		         "reference at the fast end holds the full amount back for genuinely quick delivery.")]
		[SerializeField, Range(6f, 30f)] internal float _enunciationRateReference = 18f;









		[Tooltip("Looks ahead for the rounded cues and starts setting the whole mouth up for them earlier, " +
		         "reaching back over the plainer ones in front.")]
		[SerializeField] internal bool _useRoundingLookAhead = true;




		[Tooltip("Adds a forward, rounded lip posture to the consonants that carry rounding of their " +
		         "own.\n\nWithout it they read as their plain counterparts, and the words built on them lose " +
		         "their shape.")]
		[SerializeField] internal bool _useLabializationPose = true;



		[Tooltip("What the reach back to a rounded cue is measured in.\n\nPer Cue: a fixed amount for every " +
		         "plain cue in the way, however long they run.\nPer Duration: a share of how long the plain " +
		         "stretch actually lasts.")]
		[SerializeField]
		internal RoundingLookAheadBasis _roundingLookAheadBasis = RoundingLookAheadBasis.PerDuration;





		[Tooltip("How much work the mouth's timing is allowed to skip while a clip plays.\n\nOff: none of it. " +
		         "The most accurate, and the slowest.\nWatch Concrete and Watch Hash: skip it until something " +
		         "changes. Both notice the same edits, and both stay accurate while you author.\nWatch Clip: " +
		         "the fastest. A change made partway through a line waits for the next line, the same line " +
		         "played again included.\n\nEvery setting " +
		         "drives the mouth the same. What changes is how soon an edit shows.")]
		[SerializeField]
		internal CueShapeReuse _cueShapeReuse = CueShapeReuse.WatchClip;




		[Tooltip("The same choice, for play mode in the editor.\n\nThe editor is where you change these " +
		         "settings mid-clip, so it is worth paying the check here even where a build would not. Set " +
		         "both the same to preview exactly what a build does.")]
		[SerializeField]
		internal CueShapeReuse _cueShapeReuseInEditor = CueShapeReuse.WatchHash;



		[Tooltip("Works out which shape each rig target refers to once, when the rig map loads, rather than " +
		         "again on every frame.\n\nA speed choice. Both settings drive the mouth the same, and the " +
		         "editor and a build always agree, so what you preview is what ships.")]
		[SerializeField]
		internal bool _useStoredTargetKey = true;




		[Tooltip("Works out which phonemes the mouth can be held in their contact on once per line, rather than " +
		         "again on every frame.\n\nA speed choice. Both settings hold the same contacts on the same " +
		         "phonemes.")]
		[SerializeField]
		internal bool _useStoredEnforcementClass = true;




		[Tooltip("Steps straight from one phoneme with a contact to the next when looking back through a line, " +
		         "instead of reading everything in between.\n\nA speed choice. Both settings find the same contact.")]
		[SerializeField]
		internal bool _useClosureChain = true;

		[Tooltip("How much further the look-ahead reaches back for each plain cue before the rounded one, " +
		         "in milliseconds.\n\n" +
		         "Applies on the Per Cue basis.")]
		[SerializeField, Range(10f, 120f)] internal float _roundingLookAheadPerCueMs = 50f;

		[Tooltip("How much of the plain stretch in front of a rounded cue the look-ahead reaches back over. 1 " +
		         "reaches over all of it.\n\n" +
		         "Lower: only the last part of the stretch is set up early.\n" +
		         "Higher: the mouth begins rounding from the start of the stretch.\n\n" +
		         "Applies on the Per Duration basis.")]
		[SerializeField, Range(0f, 1.2f)] internal float _roundingLookAheadDurationRatio = 0.4f;

		[Tooltip("How quickly the reach-back fades over each extra plain cue before the rounded one. 1 is no fade " +
		         "at all, every cue in reach counting the same.\n\n" +
		         "Lower: the rounding fades quickly, so only the nearest cues are set up.\n" +
		         "Higher: it carries evenly across the whole reach.")]
		[SerializeField, Range(0.3f, 1f)] internal float _roundingLookAheadDecay = 0.7f;

		[Tooltip("The most the look-ahead can reach back in total, in milliseconds.")]
		[SerializeField, Range(50f, 600f)] internal float _roundingLookAheadMaxMs = 300f;




		[Tooltip("What stops rounding reaching further back.\n\nArticulatory: an already rounded cue stops it, " +
		         "and a closure weakens it.\nRespect: any cue made by closing or rounding the mouth stops " +
		         "it.\nCross: nothing stops it, which reaches further but ignores what the mouth is already " +
		         "busy with.")]
		[SerializeField]
		internal RoundingLipCommitmentMode _roundingLipCommitmentMode =
			RoundingLipCommitmentMode.Articulatory;



		[Tooltip("How much rounding survives passing a cue the mouth closes on. 1 passes through untouched, 0 " +
		         "stops it at the closure.\n\nLower: the closure blocks the rounding.\nHigher: the rounding " +
		         "carries through it.\n\nApplies under Articulatory.")]
		[SerializeField, Range(0f, 1f)] internal float _roundingLipCommitmentAttenuation = 0.5f;



		[Tooltip("Where the anticipation for a rounded cue goes.\n\nStart Early: the whole cue arrives " +
		         "sooner, rounding and all.\nShape Ahead: timing is left alone and the rounding gathers across " +
		         "what comes before, building as it nears.")]
		[SerializeField]
		internal RoundingAnticipationMode _roundingAnticipationMode = RoundingAnticipationMode.HeadExtension;




		[Tooltip("How quickly the rounding fades as it moves away from the rounded cue. 1 is no fade at " +
		         "all.\n\nLower: the rounding gathers close to the rounded cue.\nHigher: it spreads evenly " +
		         "across everything in reach.\n\nThe strip along the top of the cue bars in the composer draws " +
		         "this.")]
		[SerializeField, Range(0.3f, 1f)] internal float _roundingPaintedDecay = 0.70f;








		[Tooltip("Speech slows into a phrase end, and the mouth stops running one shape into the next as much. " +
		         "This does the same, so the last word separates instead of blurring into the pause.")]
		[SerializeField] internal bool _useBoundaryOverlap = true;


		[Tooltip("How the reach back from a phrase end is measured.\n\nTime: a lead in milliseconds, matching " +
		         "how the head settles into the same boundary.\nSyllables: a count of syllables.")]
		[SerializeField] internal BoundaryFalloffBasis _boundaryFalloffBasis = BoundaryFalloffBasis.Time;

		[Tooltip("How long before a phrase end the pulling-in starts, in milliseconds.\n\n" +
		         "Applies on the Time basis.")]
		[SerializeField, Range(50f, 800f)] internal float _boundaryOverlapLeadMs = 250f;

		[Tooltip("How many syllables before a phrase end the pulling-in starts.\n\n" +
		         "Applies on the Syllables basis.")]
		[SerializeField, Range(1, 5)] internal int _boundaryOverlapLeadSyllables = 3;

		[Tooltip("The shape of the fall-off from the phrase end back to normal overlap.\n\n" +
		         "Linear: a steady rate.\n" +
		         "Ease In: gentle start, then quicker.\n" +
		         "Ease Out: quick drop, gentle landing.\n" +
		         "Smooth Step: gentle at both ends.")]
		[SerializeField] internal ProminenceFadeCurve _boundaryFalloffCurve = ProminenceFadeCurve.SmoothStep;

		[Tooltip("The boundary strength that pulls the overlap in as far as it goes. Bigger boundaries read " +
		         "higher, a comma low and a paragraph break high.\n\n" +
		         "Lower: more boundaries count as strong, so even sentence breaks pull in fully.\n" +
		         "Higher: only the big paragraph breaks do. The middle of the range is the natural setting.")]
		[SerializeField, Range(0.3f, 3f)] internal float _boundaryOverlapStrengthForFull = 1.5f;



		[Tooltip("How much of its normal overlap a phoneme keeps at the strongest phrase end. 1 keeps all of " +
		         "it, so nothing changes.\n\nLower: the last word separates strongly from the pause.\nHigher: a " +
		         "light separation.")]
		[SerializeField, Range(0f, 1f)] internal float _boundaryOverlapPreScale = 0.85f;





		[Tooltip("Carries the effect past the boundary onto the phrase that follows it.\n\nMuch smaller than " +
		         "the run-up into the pause, and it can go either way. With Falloff Basis on Time it reaches the " +
		         "next phrase only after a short pause, and on Syllables after any pause.")]
		[SerializeField] internal bool _useBoundaryOverlapPost;

		[Tooltip("How much of its normal overlap a cue keeps just after a phrase end. 1 keeps all of it, so " +
		         "nothing changes.\n\n" +
		         "Lower: the phrase starts separated, the same direction as the run-up into the pause.\n" +
		         "Higher: the phrase starts more blended than usual.")]
		[SerializeField, Range(0.5f, 1.5f)] internal float _boundaryOverlapPostScale = 1.05f;



		[Tooltip("Gives the gliding vowels the uneven movement they have in real speech, instead of an even " +
		         "drift from one shape to the other.")]
		[SerializeField] internal bool _useDiphthongCurve = true;



		[Tooltip("Keeps the halves of a split phoneme from spilling outside the phoneme itself.\n\nWithout it, " +
		         "a fast glide can start closing before it has finished opening.")]
		[SerializeField] internal bool _useBoundedTiming = true;


		[Tooltip("How much the halves get trimmed.\n\nTrim Overrun: only what spills over, leaving the rest as " +
		         "authored.\nShrink Together: both halves equally, so they stay in balance.")]
		[SerializeField] internal BoundedTimingFit _boundedTimingFit = BoundedTimingFit.TrimOverrun;



		[Tooltip("Uses the timing built into each phoneme instead of one global setting for everything.\n\nEach " +
		         "kind of phoneme has its own natural lead-in and release. With this off, every phoneme falls " +
		         "back to the global timing below.")]
		[SerializeField] internal bool _usePerClassExtensions = true;



		[Tooltip("Tunes how crisp or relaxed the mouth's transitions are.\n\nOff: use the built-in per-phoneme " +
		         "timing as-is.\nSimple: one slider, higher means more relaxed and smoother.\nAdvanced: tune " +
		         "vowels and consonants on their own, both how much they overlap and how sharp their edges are.")]
		[SerializeField] internal ArticulationStyleMode _articulationStyleMode = ArticulationStyleMode.Disabled;

		[Tooltip("When a shape is stretched in time, how it grows.\n\n" +
		         "Proportional: the whole shape stretches evenly, middle and edges together.\n" +
		         "Body Into Ramp: the held middle grows outward while the edges stay put.\n\n" +
		         "Only applies with Curves envelopes and at least one Curve toggle on.")]
		[SerializeField] internal CurveExpansionMode _curveExpansionMode = CurveExpansionMode.Proportional;


		[Tooltip("How relaxed or crisp the transitions are. 0 leaves the built-in timing as it is.\n\n" +
		         "Lower: crisper, with less overlap and sharper edges.\n" +
		         "Higher: more overlap between phonemes and softer edges.\n\n" +
		         "With the Curve toggle off this shapes only the edges, with it on it also reshapes the whole " +
		         "curve.")]
		[SerializeField, Range(-1f, 1f)] internal float _articulationRelaxation;


		private const string CurveToggleTooltip =
			"Whether the slider beside it reshapes the whole curve as well as its edges.\n\n" +
			"Off: only the edges change.\n" +
			"On: the whole curve changes too.";

		[Tooltip(CurveToggleTooltip)]
		[HideInInspector, SerializeField] internal bool _relaxationAffectsGeneralCurve;


		[Tooltip("How much vowels overlap their neighbours. 1 is the built-in timing.\n\n" +
		         "Lower: snappier, with less overlap.\n" +
		         "Higher: more overlap and a more blended mouth.\n\n" +
		         "With the Curve toggle off this shapes only the edges, with it on it also reshapes the whole " +
		         "curve.")]
		[SerializeField, Range(0.1f, 10f)] internal float _vowelExtensionScale = 1f;

		[Tooltip(CurveToggleTooltip)]
		[HideInInspector, SerializeField] internal bool _vowelExtScaleAffectsGeneral;


		[Tooltip("How much consonants overlap their neighbours. 1 is the built-in timing.\n\n" +
		         "Lower: snappier, with less overlap.\n" +
		         "Higher: more overlap and a more blended mouth.\n\n" +
		         "With the Curve toggle off this shapes only the edges, with it on it also reshapes the whole " +
		         "curve.")]
		[SerializeField, Range(0.1f, 10f)] internal float _consonantExtensionScale = 1f;

		[Tooltip(CurveToggleTooltip)]
		[HideInInspector, SerializeField] internal bool _consExtScaleAffectsGeneral;


		[Tooltip("How sharp or soft the edges of vowel shapes are.\n\n" +
		         "Negative = softer, more gradual\n" +
		         "Positive = sharper, more clipped\n\n" +
		         "With the Curve toggle off this shapes only the edges, with it on it also reshapes the " +
		         "whole curve.")]
		[SerializeField, Range(-1f, 2f)] internal float _vowelRampOffset;

		[Tooltip(CurveToggleTooltip)]
		[HideInInspector, SerializeField] internal bool _vowelRampOffsetAffectsGeneral;


		[Tooltip("How sharp or soft the edges of consonant shapes are.\n\n" +
		         "Negative = softer, more gradual\n" +
		         "Positive = sharper, more clipped\n\n" +
		         "With the Curve toggle off this shapes only the edges, with it on it also reshapes the " +
		         "whole curve.")]
		[SerializeField, Range(-1f, 2f)] internal float _consonantRampOffset;

		[Tooltip(CurveToggleTooltip)]
		[HideInInspector, SerializeField] internal bool _consRampOffsetAffectsGeneral;





		internal void GetArticulationStyle(bool isVowel,
			out float extensionScale, out float rampOffset,
			out bool extScaleAffectsGeneral, out bool rampOffsetAffectsGeneral)
			=> SpeechSettingsFormulas.ArticulationStyle((Solve.ArticulationStyleMode)_articulationStyleMode, _articulationRelaxation,
				_relaxationAffectsGeneralCurve,
				_vowelExtensionScale, _consonantExtensionScale, _vowelRampOffset, _consonantRampOffset,
				_vowelExtScaleAffectsGeneral, _consExtScaleAffectsGeneral,
				_vowelRampOffsetAffectsGeneral, _consRampOffsetAffectsGeneral,
				isVowel, out extensionScale, out rampOffset, out extScaleAffectsGeneral, out rampOffsetAffectsGeneral);



		[Tooltip("How the global timing below is measured.\n\n" +
		         "Milliseconds: a fixed amount of time, the same for every phoneme.\n" +
		         "Percent: a fraction of each phoneme's own length.")]
		[SerializeField] internal EnvelopeExtensionUnit _envelopeExtensionUnit = EnvelopeExtensionUnit.Milliseconds;

		[Tooltip("How early a shape starts forming before its phoneme, in milliseconds. Used for phonemes without their own built-in timing.")]
		[SerializeField, Range(0f, 200f)] internal float _envelopeHeadExtensionMs;

		[Tooltip("How long a shape lingers after its phoneme, in milliseconds. Used for phonemes without their own built-in timing.")]
		[SerializeField, Range(0f, 300f)] internal float _envelopeTailExtensionMs;

		[Tooltip("How early a shape starts forming before its phoneme, as a fraction of the phoneme's length.")]
		[SerializeField, Range(0f, 0.5f)] internal float _envelopeHeadExtensionPct = 0.10f;

		[Tooltip("How long a shape lingers after its phoneme, as a fraction of the phoneme's length.")]
		[SerializeField, Range(0f, 0.5f)] internal float _envelopeTailExtensionPct = 0.15f;

		[Tooltip("How the start of a shape eases in, for phonemes without their own setting. 1 rises at a steady " +
		         "rate.\n\n" +
		         "Lower: a sharper start.\n" +
		         "Higher: a softer ease-in.")]
		[SerializeField, Range(0.25f, 10f)] internal float _rampHeadSharpness = 1.5f;

		[Tooltip("How the end of a shape eases out, for phonemes without their own setting. 1 falls at a steady " +
		         "rate.\n\nLower: the shape holds on, then drops away sharply at the end.\nHigher: it starts " +
		         "letting go at once, then trails off gently.")]
		[SerializeField, Range(0.25f, 10f)] internal float _rampTailSharpness = 1.5f;





		[Tooltip("Blends each mouth shape into its neighbours so phonemes flow together instead of snapping " +
		         "from one pose to the next. Nearer phonemes have more pull.\n\nReal speech never lands on one " +
		         "clean shape at a time. Phonemes overlap and bleed into each other, and that blending is what " +
		         "keeps the mouth from looking like it is stepping through fixed poses.\n\nOff, shapes still " +
		         "overlap in time while Envelope is on, they just stop pulling on each other.")]
		[SerializeField] internal bool _useCohenMassaro = true;

		[Tooltip("The shape each phoneme's movement traces over time, from its lead-in to its peak and " +
		         "release.\n\nDisabled: no shaping. Each phoneme is driven flat for exactly its own length, " +
		         "with no lead-in or linger.\nRamps: a simple rise, hold, and fall.\nCurves: the same rise and " +
		         "fall, with each kind of phoneme reaching its peak at its own moment.")]
		[SerializeField] internal EnvelopeMode _envelopeMode = EnvelopeMode.Curves;




		[SerializeField] internal SpeechActivationChannelMode _activationChannelMode = SpeechActivationChannelMode.Single;



		[Tooltip("How wide a time window neighbouring phonemes blend across, in milliseconds.\n\n" +
		         "Lower: snappier, more distinct phonemes.\n" +
		         "Higher: smoother, more blended transitions.")]
		[SerializeField, Range(50f, 2000f)] internal float _cohenMassaroWindowMs = 200f;

		[Tooltip("How much a phoneme resists blending into its neighbours when its kind is not recognised.\n\n" +
		         "Lower: it gives way and its neighbours dominate.\n" +
		         "Higher: it holds its own shape. The middle of the range is the natural setting.")]
		[SerializeField, Range(0.05f, 1f)] internal float _fallbackAlpha = 0.5f;





		[Tooltip("How much neighbouring phonemes pull a phoneme's own shapes back toward rest, where they do not " +
		         "use those shapes themselves.\n\n" +
		         "Lower: each phoneme keeps its own shapes at full strength through its lead-in and linger.\n" +
		         "Higher: short and crowded phonemes come out smaller, and the whole mouth moves less.")]
		[SerializeField, Range(0f, 1f)] internal float _neutralWeight;






		[Tooltip("A phoneme's shapes build in strength over its lead-in and fade over its linger, following its Envelope.\n\n" +
		         "Off, a phoneme's shapes hold full strength through its lead-in and linger, then drop away when it ends.")]
		[SerializeField] internal bool _envelopeScalesStrength = true;




		[TressureBallotadeVellum(_zugzwangMainspringPuntyLepton)] private const string _halyardTriglyph = "Recovering source from the compiled parts of this is not allowed.";




		[SerializeField] internal SpeechChannelSubMode _cmAlphaChannelMode = SpeechChannelSubMode.Unified;





		[SerializeField] internal SpeechChannelSubMode _envelopeTimingChannelMode = SpeechChannelSubMode.Unified;




		[SerializeField] internal SpeechChannelSubMode _envelopePeakChannelMode = SpeechChannelSubMode.Unified;




		[SerializeField] internal SpeechChannelSubMode _roundingLookAheadChannelMode = SpeechChannelSubMode.Unified;









		[Tooltip("Adds subtle, natural variation so repeated playback doesn't look mechanically identical every " +
		         "time.\n\nThe master switch. With it off, all the variation below is inactive whatever the " +
		         "individual toggles say.")]
		[SerializeField] internal bool _useOrganicVariation = true;



		[Tooltip("How fast the Global Intensity Jitter and Blendshape Shimmer below move.\n\nAbsolute: at their " +
		         "own speed settings. Strong output smoothing can wash a fast one away.\nRelative: tied to the " +
		         "output smoothing, so they always show through it.\n\nTiming Jitter and Intensity Perturbation " +
		         "keep their own speeds either way.")]
		[SerializeField] internal OrganicVariationTimeMode _organicVariationTimeMode = OrganicVariationTimeMode.Relative;

		[Tooltip("In Relative mode, the variation's speed as a fraction of the smoothing speed.\n\n" +
		         "Lower: a slower drift with more visible sway.\n" +
		         "Higher: it approaches the smoothing speed and starts getting smoothed away.")]
		[SerializeField, Range(0.1f, 1f)] internal float _organicVariationRelativeRatio = 0.25f;



		[Tooltip("Adds a slow, broad sway to how strongly the whole mouth moves, all of it rising and easing " +
		         "together.")]
		[SerializeField] internal bool _useGlobalJitter = true;

		[Tooltip("How much the overall intensity sways.\n\n" +
		         "Lower: a subtle sway.\n" +
		         "Higher: a dramatic one.")]
		[SerializeField, Range(0f, 1.25f)] internal float _jitterAmount = 0.08f;

		[Tooltip("How fast the sway moves.")]
		[SerializeField, Range(1f, 75f)] internal float _jitterSpeed = 6f;



		[Tooltip("Nudges each phoneme's timing slightly early or late, so transitions don't land in the " +
		         "exact same place on every playback.")]
		[SerializeField] internal bool _useTimingJitter = true;

		[Tooltip("The most a phoneme's timing can shift, either way.\n\n" +
		         "Lower: a natural variation you would not consciously notice.\n" +
		         "Higher: noticeable shifts, and at the top of the range a stylised one.")]
		[SerializeField, Range(0f, 250f)] internal float _timingJitterMs = 25f;

		[Tooltip("How fast the timing shifts drift.")]
		[SerializeField, Range(1f, 50f)] internal float _timingJitterSpeed = 4f;



		[Tooltip("Varies how strong each phoneme is, so they don't all play at exactly the same level.\n\n" +
		         "Each phoneme gets a small, consistent boost or cut, adding natural variation in strength " +
		         "from one to the next.")]
		[SerializeField] internal bool _useIntensityPerturbation = true;

		[Tooltip("The most a phoneme's strength can vary, either way.\n\n" +
		         "Lower: a natural unevenness.\n" +
		         "Higher: a strong one, and at the top of the range extreme.")]
		[SerializeField, Range(0f, 1.50f)] internal float _intensityPerturbation = 0.20f;

		[Tooltip("How fast the strength variation drifts.")]
		[SerializeField, Range(1f, 50f)] internal float _intensityPerturbationSpeed = 3f;



		[Tooltip("Adds a tiny, continuous flutter to each shape on its own, so sustained phonemes don't " +
		         "look frozen while they're held.")]
		[SerializeField] internal bool _useShimmer = true;

		[Tooltip("How the shimmer is sized.\n\n" +
		         "Relative: a percentage of each shape's strength, so stronger shapes shimmer more.\n" +
		         "Absolute: a fixed amount, the same shimmer no matter the strength.")]
		[SerializeField] internal ShimmerMode _shimmerMode = ShimmerMode.Relative;



		[Tooltip("How much each shape flutters.\n\nLower: a faint flutter.\nHigher: a more visible one.")]
		[SerializeField, Range(0f, 0.50f)] internal float _shimmerAmount = 0.1f;

		[Tooltip("How fast the flutter moves.")]
		[SerializeField, Range(1f, 75f)] internal float _shimmerSpeed = 5f;



		[Tooltip("Adds a subtle idle motion to how open the mouth is during speech, so it never sits " +
		         "perfectly still between phonemes.\n\n" +
		         "Off, the mouth's openness holds still between phonemes.")]
		[SerializeField]
		internal bool _useOpennessMicroMovement = true;

		[Tooltip("How much idle motion the mouth's openness gets during speech.")]
		[SerializeField, Range(0f, 25f)] internal float _microMovementAmount = 2f;



		/// <inheritdoc cref="IOrganicVariationSettings.UseOrganicVariation"/>
		public bool UseOrganicVariation => _useOrganicVariation;

		/// <inheritdoc cref="IOrganicVariationSettings.UseShimmer"/>
		public bool UseShimmer => _useShimmer;

		/// <inheritdoc cref="IOrganicVariationSettings.ShimmerMode"/>
		public ShimmerMode ShimmerMode => _shimmerMode;

		/// <inheritdoc cref="IOrganicVariationSettings.ShimmerSpeed"/>
		public float ShimmerSpeed => _shimmerSpeed;

		/// <inheritdoc cref="IOrganicVariationSettings.ShimmerAmount"/>
		public float ShimmerAmount => _shimmerAmount;

		/// <inheritdoc cref="IOrganicVariationSettings.UseOpennessMicroMovement"/>
		public bool UseOpennessMicroMovement => _useOpennessMicroMovement;

		/// <inheritdoc cref="IOrganicVariationSettings.MicroMovementAmount"/>
		public float MicroMovementAmount => _microMovementAmount;








		[SerializeField] internal bool _useSpatialDecomposition = false;



		[Tooltip("Some phonemes are made too far back to show much on the face, and the blending can let their " +
		         "neighbours swallow them entirely. This keeps them showing.\n\nNone: whatever the blend " +
		         "gives.\nClamp: held in the range below, so they always read.")]
		[SerializeField] internal PosteriorPoseMode _posteriorPoseMode = PosteriorPoseMode.Clamp;

		[Tooltip("The lowest these back phonemes are held to, so they never disappear completely.")]
		[SerializeField, Range(0.1f, 1f)] internal float _posteriorClampMin = 0.1f;

		[Tooltip("The most these back phonemes are allowed to show.")]
		[SerializeField, Range(0.1f, 1f)] internal float _posteriorClampMax = 0.5f;

		[Tooltip("How much the mouth's drive leans toward loudness against prominence. 0 is all prominence, how " +
		         "emphasised the shape is. 1 is all loudness, how far the mouth opens.\n\n" +
		         "Between the two it mixes them.")]
		[SerializeField, Range(0f, 1f)] internal float _axisLean = 0.5f;



		[Tooltip("How the mouth balances its two signals: loudness, which sets how far it opens, and " +
		         "prominence, which sets how emphasised each shape is.\n\nStatic: one balance for every " +
		         "phoneme, set by the Prominence ↔ Loudness slider.\nPer Class: each kind of phoneme leans " +
		         "toward whichever of the two serves it best.")]
		[SerializeField] internal GainBlendSource _gainBlendSource = GainBlendSource.PerClass;

		[Tooltip("How quickly the loudness signal settles. Big mouth movements are heavy, so lower values " +
		         "look slower and more natural.\n\n" +
		         "Baked Intensity arrives as one level per phoneme rather than a moving contour, so it " +
		         "needs more settling than the recorded loudness does to read as smoothly.")]
		[SerializeField, Range(0f, 200f)] internal float _loudnessSmoothingSpeed = 80f;



		[Tooltip("How quickly the loudness settles when it is getting quieter, separately from how quickly it " +
		         "rises. 0 falls at the same speed it rises.\n\nBelow Loudness Smoothing: a softer, heavier " +
		         "close.\nAbove it: the close follows the shape it was given rather than smoothing it further.")]
		[SerializeField, Range(0f, 200f)] internal float _loudnessReleaseSpeed = 120f;




		[Tooltip("How quickly the mouth falls during the silences between words, when it is riding Baked " +
		         "Intensity. 0 holds the last level until the next phoneme.\n\nLower: the mouth lingers through " +
		         "the pause.\nHigher: it drops away quickly.")]
		[SerializeField, Range(0f, 200f)] internal float _gapFalloffSpeed = 40f;

		[Tooltip("How quickly the prominence signal settles toward each phoneme's emphasis.\n\n" +
		         "Lower: smooths more across phonemes.\n" +
		         "Higher: tracks each phoneme faster.")]
		[SerializeField, Range(0f, 200f)] internal float _prominenceSmoothingSpeed = 40f;



		[Tooltip("Keeps a faint version of each shape while speaking, so the mouth never drops below " +
		         "it.\n\nWithout it, quiet moments can drop the mouth all the way to rest, which reads as " +
		         "slack.")]
		[SerializeField] internal bool _useMinimumSpokenPose;

		[Tooltip("How strong that minimum is, as a fraction of each phoneme's authored resting shape. 1 is the " +
		         "full authored shape.\n\n" +
		         "Lower: a fainter minimum.\n" +
		         "Higher: the mouth holds closer to the full resting shape between phonemes.")]
		[SerializeField, Range(0f, 1f)] internal float _minimumSpokenPoseScale = 1f;



		[Tooltip("How strong the resting shape is once a phoneme has finished, as a fraction of its authored " +
		         "resting shape. 1 is the full authored shape.\n\nLower: a fainter resting shape.\nHigher: the " +
		         "mouth settles closer to the full authored one.\n\nApplies to the next shape the mouth settles " +
		         "on, not one it is already holding.")]
		[SerializeField, Range(0f, 1f)] internal float _residualBasePoseScale = 0.5f;









		internal BasePoseConfig GetBasePoseConfig()
			=> new BasePoseConfig(_useMinimumSpokenPose, _minimumSpokenPoseScale, _residualBasePoseScale);






		[TressureBallotadeVellum(nameof(pirouetteToponymSillage))] private const string _zugzwangMainspringPuntyLepton = "This may not be resold or redistributed on its own, in any form.";
















		internal bool UsesBasePose => BasePoseFeaturesInUse != SpeechBasePoseFeature.None;






		internal SpeechBasePoseFeature BasePoseFeaturesOn
		{
			get
			{
				var on = SpeechBasePoseFeature.None;
				if (_useMinimumSpokenPose) on |= SpeechBasePoseFeature.MinimumSpokenPose;
				if (_isrMode != IsrMode.None) on |= SpeechBasePoseFeature.IntraSpeechResidual;
				if (_sustain) on |= SpeechBasePoseFeature.SustainSpoken;
				if (_standbyMode != StandbyMode.Neutral) on |= SpeechBasePoseFeature.Standby;
				if (_prepare) on |= SpeechBasePoseFeature.Prepare;
				if (_useConstrictionEnforcement && _useConstrictionSettle)
					on |= SpeechBasePoseFeature.ConstrictionSettle;
				return on;
			}
		}






		internal SpeechBasePoseFeature BasePoseFeaturesInUse
		{
			get
			{
				var used = SpeechBasePoseFeature.None;
				if (_useMinimumSpokenPose) used |= SpeechBasePoseFeature.MinimumSpokenPose;
				if (IsrUsesBasePose) used |= SpeechBasePoseFeature.IntraSpeechResidual;
				if (_sustain && _sustainPose == SustainPose.Base) used |= SpeechBasePoseFeature.SustainSpoken;
				if (_standbyMode != StandbyMode.Neutral) used |= SpeechBasePoseFeature.Standby;
				if (_prepare && _prepareSource == PrepareSource.UpcomingBase) used |= SpeechBasePoseFeature.Prepare;
				if (_useConstrictionEnforcement && _useConstrictionSettle)
					used |= SpeechBasePoseFeature.ConstrictionSettle;
				return used;
			}
		}





		private bool IsrUsesBasePose
		{
			get
			{
				if (_isrMode == IsrMode.None) return false;
				if (_isrFadeTarget == IsrFadeTarget.Base || _isrFadeTarget == IsrFadeTarget.Standby) return true;
				return (_isrMode == IsrMode.Fade ? _isrDeArticulationTarget : _isrHoldTarget) == IsrHoldTarget.Base;
			}
		}

		[Tooltip("Where in the last phoneme the wind-down after a line takes its shape from. Sustain and " +
		         "Standby both start from it.\n\n" +
		         "Cue End: the shape the mouth has as the phoneme ends.\n" +
		         "Peak: its strongest shape. No dip on the hand-over, but it can look stuck on a quick " +
		         "final consonant.")]
		[SerializeField] internal HandoffAnchor _handoffAnchor = HandoffAnchor.CueEnd;

		[Tooltip("With Cut From on Cue End, moves where the shape is taken from, earlier or later than the " +
		         "phoneme's end. 0 takes it right at the end.\n\n" +
		         "Negative: a moment before the end, inside the last phoneme.\n" +
		         "Positive: after it, in the silence that follows, for a more settled shape.\n\n" +
		         "It never reaches before the last phoneme starts, or past the end of the clip.")]
		[SerializeField, Range(-500f, 500f)] internal float _handoffCueEndOffsetMs = 0f;

		[Tooltip("With Cut From on Peak, takes the shape a moment after the phoneme's strongest point rather " +
		         "than at the peak itself, for a slightly settled shape instead of the sharpest instant. 0 " +
		         "takes it right at the peak.\n\n" +
		         "The phoneme releases naturally up to this delay. If it ends first, its end shape is used.")]
		[SerializeField, Range(0f, 500f)] internal float _handoffPeakOffsetMs = 0f;

		[Tooltip("After a line ends, holds the mouth shape for a moment before easing it away, instead of snapping straight back to rest.\n\n" +
		         "Without it the mouth goes slack the instant the audio stops, which reads as the character switching off. Holding the shape briefly keeps them looking like they just finished speaking. This is the post-line wind-down, ahead of Standby.")]
		[SerializeField] internal bool _sustain = true;

		[Tooltip("What Sustain holds when a line ends.\n\nSpoken: hold the real spoken shape exactly as it was " +
		         "on screen, then fade. The natural, realistic landing.\nBase: ease from the spoken shape down " +
		         "to a faint resting shape, hold that, then fade. A softer, more stylised settle.")]
		[SerializeField] internal SustainPose _sustainPose = SustainPose.Base;

		[Tooltip("How long to hold the shape after a line ends, before it starts fading, in seconds.")]
		[SerializeField, Range(0f, 10f)] internal float _sustainHoldSeconds = 0f;



		[Tooltip("How long the held shape takes to fade out to the next pose, in seconds.")]
		[SerializeField, Range(0.1f, 10f)] internal float _sustainFadeSeconds = 4f;

		[Tooltip("Sustain Base only: how long to ease the spoken shape down to the resting base, in seconds, before holding it.")]
		[SerializeField, Range(0.1f, 30f)] internal float _sustainDeArticulateSeconds = 0.5f;

		[Tooltip("Sustain Base only: whether the resting base follows Master Gain, the overall speech " +
		         "intensity, as the rest of the speech does.\n\nOff, it keeps its full strength whatever Master " +
		         "Gain is set to, though it still tracks how loudly the line ended.")]
		[SerializeField] internal bool _sustainBaseScaleWithMaster = true;

		[Tooltip("Give each kind of phoneme its own fade length when Sustain releases, instead of one length for all of them.\n\n" +
		         "A stop snaps off fast, a rounded vowel lingers, matching how the final phoneme actually released.")]
		[SerializeField] internal bool _useSustainPerClassTails = true;


		[Tooltip("What a phoneme's fade falls back to when it has none of its own.\n\nClass Extensions: the " +
		         "timing its own kind of phoneme releases at.\nDefault: the Fade length above, for all of them.")]
		[SerializeField] internal IsrFallbackTailResolution _sustainFallbackTailResolution = IsrFallbackTailResolution.ClassExtensions;



		[Tooltip("Applies the Fade above to phonemes that have no timing of their own, so they don't fall away " +
		         "faster than the rest of the line.\n\nOnly applies under Class Extensions.")]
		[SerializeField] internal bool _sustainNormalizeFallbackTail = true;

		[Tooltip("The resting pose the mouth settles to when no line is playing: leading silence, between lines, and after a line has wound down.\n\n" +
		         "This is a conversational standby, a relaxed ready pose, not a fully slack rest.\n\n" +
		         "Neutral: hold flat, no standby pose.\n" +
		         "Hold: settle to the standby pose and hold it.\n" +
		         "Fade: settle to the standby pose, hold it, then fade to flat over time. Hold and fade durations below.")]
		[SerializeField] internal StandbyMode _standbyMode = StandbyMode.Neutral;

		[Tooltip("How long Standby takes to ease the spoken shape down to the resting pose, in seconds, when " +
		         "it follows the line directly because Sustain is off. With Sustain on, Sustain does the easing " +
		         "and this is skipped.")]
		[SerializeField, Range(0.1f, 30f)] internal float _standbyDeArticulateSeconds = 0.5f;

		[Tooltip("Under Fade, how long to hold the resting pose after it lands, before the fade starts, in seconds. 0 fades the moment it lands.")]
		[SerializeField, Range(0f, 30f)] internal float _standbyHoldSeconds = 15f;

		[Tooltip("Under Fade, how long the resting pose takes to fade to flat once the hold ends, in seconds.")]
		[SerializeField, Range(0.5f, 30f)] internal float _standbyFadeSeconds = 3f;

		[Tooltip("Whether the standby resting pose follows Master Gain, the overall speech intensity.\n\nOff, " +
		         "it keeps its full authored strength whatever Master Gain is set to.")]
		[SerializeField] internal bool _standbyScaleWithMaster = true;

		[Tooltip("What happens to the mouth when a line is cut short while it is still speaking: another line starts " +
		         "over it, or it is stopped before it has finished.\n\n" +
		         "Wind Down: it relaxes the way a line that finishes does. Reads as two lines genuinely running into each other.\n" +
		         "Clear: it lets go at speaking speed and the mouth settles where it rests between lines. Reads as a clean " +
		         "break, like a skipped line.\n\n" +
		         "A line that has already finished speaking always winds down. Your own code can choose differently for the " +
		         "next line cut short.")]
		[SerializeField] internal InterruptedLineMode _interruptedLineMode = InterruptedLineMode.WindDown;

		[Tooltip("How a pause in the middle of a line, longer than the threshold below, is handled, " +
		         "instead of the mouth just dropping out. Listed from least to most persistent.\n\n" +
		         "None: let the mouth drop out through the gap.\n" +
		         "Fade: ease the shape away, no holding.\n" +
		         "Hold And Fade: hold for a while, then ease away.\n" +
		         "Hold: keep the shape until the next phoneme.")]
		[SerializeField] internal IsrMode _isrMode = IsrMode.Fade;

		[Tooltip("Which pose the gap is held at (Hold and Hold And Fade).\n\nSpoken: hold the captured shape as " +
		         "it was spoken.\nBase: ease down to a faint version of it and hold there. Never rises back " +
		         "above spoken.")]
		[SerializeField] internal IsrHoldTarget _isrHoldTarget = IsrHoldTarget.Spoken;

		[Tooltip("Where the shape eases to before it fades (Fade mode). Fade has no hold, so this is its own settle point ahead of the fade.\n\nSpoken: no easing, fade straight from the spoken shape.\nBase: ease down to a faint version first, then fade from there.")]
		[SerializeField] internal IsrHoldTarget _isrDeArticulationTarget = IsrHoldTarget.Spoken;

		[Tooltip("Where the pose fades to (Fade and Hold And Fade).\n\nNeutral: fade to flat, then drop " +
		         "out.\nBase: fade to a faint version of the shape. Does nothing if already that low.\nStandby: " +
		         "settle into the standby pose as the shape fades. The same as Neutral where no standby pose is " +
		         "set.")]
		[SerializeField] internal IsrFadeTarget _isrFadeTarget = IsrFadeTarget.Neutral;

		[Tooltip("How long the pose is held before it starts fading (Hold And Fade only), in milliseconds.")]
		[SerializeField, Range(50f, 2000f)] internal float _isrHoldDurationMs = 200f;

		[Tooltip("Scales how long the fade takes. 1 leaves it as Reference Tail sets it.\n\nLower: a quicker " +
		         "fade.\nHigher: a slower one.")]
		[SerializeField, Range(0.5f, 3f)] internal float _isrFadeDurationMultiplier = 1f;


		[Tooltip("What the fade does when the gap is too short to finish it.\n\nTruncate: cut it off where it " +
		         "is when the next phoneme takes over.\nComplete: squeeze the whole fade into the time " +
		         "available.")]
		[SerializeField] internal IsrFadeFit _isrFadeFit = IsrFadeFit.Complete;

		[Tooltip("How the threshold (the smallest gap that gets filled) is set.\n\n" +
		         "Coarticulation Window: follows the Coarticulation Window, plus the offset below.\n" +
		         "Custom: a fixed gap, set below.")]
		[SerializeField] internal IsrThresholdMode _isrThresholdMode = IsrThresholdMode.CohenMassaroWindow;

		[Tooltip("Added to the Coarticulation Window to set the threshold, when Mode is Coarticulation " +
		         "Window, in milliseconds.")]
		[SerializeField, Range(0f, 200f)] internal float _isrCohenMassaroOffsetMs = 20f;

		[Tooltip("The fixed threshold, when Mode is Custom, in milliseconds. A gap wider than " +
		         "this is filled, a narrower one drops out.")]
		[SerializeField, Range(20f, 1000f)] internal float _isrCustomThresholdMs = 200f;

		[Tooltip("How long you want the longest tail to be, in seconds, the time the slowest phoneme takes to fade " +
		         "in a pause. FaceCue sets each phoneme's own tail from it, by its character, so a quick one lets " +
		         "go sooner.\n\n" +
		         "Lower: pauses read cleaner.\n" +
		         "Higher: pauses read softer and more joined up.")]
		[SerializeField, Range(0.02f, 2f)] internal float _isrReferenceTailSeconds = 0.4f;

		[Tooltip("Use each kind of phoneme's own built-in fade length. Off uses the Reference Tail above for " +
		         "all of them.")]
		[SerializeField] internal bool _useIsrPerClassTails = true;


		[Tooltip("What a phoneme's tail falls back to when it has none of its own.\n\nClass Extensions: the " +
		         "timing its own kind of phoneme releases at.\nDefault: the Reference Tail above.")]
		[SerializeField] internal IsrFallbackTailResolution _isrFallbackTailResolution = IsrFallbackTailResolution.ClassExtensions;



		[Tooltip("Applies the Reference Tail to phonemes that have no timing of their own, so they don't fall " +
		         "away faster than the rest of the line.\n\nOnly applies under Class Extensions.")]
		[SerializeField] internal bool _isrNormalizeFallbackTail = true;

		[Tooltip("Which recent cue's shape is carried into a pause in the middle of a line.\n\nMost Dominant " +
		         "Cue: the recent phoneme shaping the mouth most strongly, held by its own tail.\nLast Cue: " +
		         "just the last phoneme's shape.\nComposed: the whole blended pose at the gap onset (every " +
		         "overlapping phoneme), held and faded as one.")]
		[SerializeField] internal IsrResidualSource _isrResidualSource = IsrResidualSource.LastCue;



		[Tooltip("Which recent phoneme's resting base the held pose fades into, when Capture Source is Composed " +
		         "and the Target under Fade is Base.\n\nMost Dominant Cue: the base of the recent phoneme " +
		         "shaping the mouth most strongly.\nLast Cue: the base of the last phoneme.")]
		[SerializeField] internal ResidualSource _isrComposedBaseSource = ResidualSource.MostDominantCue;



		[Tooltip("How strongly the held shape reads while a pause is being covered by a single " +
		         "phoneme.\n\nFull: hold it at its own full strength.\nRelative: hold it at the strength it " +
		         "actually had, so the pause continues the line rather than jumping up.")]
		[SerializeField] internal IsrSpokenGain _isrSpokenGain = IsrSpokenGain.Relative;

		[Tooltip("Let the held gap shape overlap into the next phoneme instead of hard-stopping at the cue " +
		         "boundary, so the mouth flows across the transition rather than snapping. How far it reaches " +
		         "is set by Cap.")]
		[SerializeField] internal bool _isrBlendIntoNext = true;

		[Tooltip("Caps the tail-blend: the most the residual overlaps into the next phoneme, and the time it fades to nothing past the boundary, in milliseconds.")]
		[SerializeField, Range(0f, 200f)] internal float _isrBlendCapMs = 100f;

		[Tooltip("How the overlapping residual combines with the incoming phoneme on shared shapes.\n\n" +
		         "Per Shape: on each shape, whichever of the two is stronger wins.")]
		[SerializeField] internal IsrBlendMaxMode _isrBlendMaxMode = IsrBlendMaxMode.PerShape;

		[Tooltip("During the silence just before a line, eases the mouth into a ready shape instead of holding " +
		         "flat, so the character looks like it is about to speak. Source picks the shape, the standby " +
		         "pose or the line's first phoneme.\n\n" +
		         "Gives a sense of anticipation at the top of a line, the mouth setting up before the first phoneme rather than starting from a dead rest.")]
		[SerializeField] internal bool _prepare = true;

		[Tooltip("What Prepare eases toward during the silence before a line.\n\nAuthored: the standby " +
		         "pose.\nUpcoming Base: a faint version of the line's first phoneme.\nUpcoming Spoken: the " +
		         "first phoneme at the strength it will be spoken.\nUpcoming Full: the first phoneme at its " +
		         "full strength.")]
		[SerializeField] internal PrepareSource _prepareSource = PrepareSource.Authored;

		[Tooltip("How long the mouth takes to ease into the anticipation pose, in seconds.\n\n" +
		         "When the silence before the line is shorter than the ease, the mouth still moves at this pace and simply gets as far as it gets, so a hurried line reads as a smaller setup rather than a faster one.")]
		[SerializeField, Range(0.05f, 1f)] internal float _prepareFadeInSeconds = 0.2f;

		[Tooltip("How long the settled anticipation pose dwells before the first phoneme, in seconds.\n\n" +
		         "A short silence trims the dwell before it touches the ease, keeping the motion itself intact.")]
		[SerializeField, Range(0f, 1f)] internal float _prepareHoldSeconds = 0.1f;

		[Tooltip("How far the anticipation pose lingers under the first phoneme as it rises, fading to nothing across this window, in milliseconds.\n\n" +
		         "Also bounded by the first phoneme's own length, so it never reaches into the second.")]
		[SerializeField, Range(0f, 200f)] internal float _prepareBlendCapMs = 100f;

		[Tooltip("Whether the Prepare pose follows Master Gain, the overall speech intensity.\n\nOff, it keeps " +
		         "its full strength whatever Master Gain is set to.")]
		[SerializeField] internal bool _prepareScaleWithMaster = true;

		[Tooltip("Whether the residual's fade is smoothed or played exactly as authored.\n\n" +
		         "Filtered: smooth it (the safe choice).\n" +
		         "Unfiltered: play the authored fade exactly as is.")]
		[SerializeField] internal ResidualSmoothing _residualSmoothing = ResidualSmoothing.Filtered;

		[Tooltip("How fast the lingering pose hands the mouth over once the new line's first phoneme arrives, in milliseconds.")]
		[SerializeField, Range(20f, 200f)] internal float _residualFadeOutMs = 20f;

		[Tooltip("Which pose the mouth holds when it is made Ready, poised to start a line. Ready only happens " +
		         "when a script calls for it.\n\nLast Spoken Base: a faint version of the last spoken shape, " +
		         "falling back to the authored pose before anything's been said.\nAuthored: the authored ready " +
		         "pose.")]
		[SerializeField] internal ReadySource _readySource = ReadySource.LastSpokenBase;

		[Tooltip("How long the mouth takes to settle into the Ready pose when it is called for.")]
		[SerializeField, Range(0.05f, 2f)] internal float _readyEnterSeconds = 0.25f;

		[Tooltip("How long Ready takes to settle back to the standby pose when it releases without a line, in seconds.")]
		[SerializeField, Range(0.05f, 2f)] internal float _readyReleaseSeconds = 0.4f;

		[Tooltip("How Ready returns to a fading standby pose on release without speech, under Standby Fade.\n\n" +
		         "Live: the standby fade kept running while Ready was held, rejoin it where it is now.\n" +
		         "Frozen: the standby fade froze while Ready was held, resume the remaining fade from where it left off.")]
		[SerializeField] internal ReadyFadeReturn _readyFadeReturn = ReadyFadeReturn.Live;

		[Tooltip("Where Ready settles when it releases with no line coming, after being called for partway " +
		         "through the wind-down. Only matters when a Standby pose is set, otherwise both just drain.\n\n" +
		         "Neutral: drain to flat.\n" +
		         "Standby: settle to the standby pose and hold there.")]
		[SerializeField] internal ReadyReleaseTarget _readyReleaseTarget = ReadyReleaseTarget.Standby;






		[Tooltip("Where the emphasis reading comes from.\n\n" +
		         "Hold it still to watch what loudness alone is doing to the mouth, then set it back.\n\n" +
		         "Ingredients: measured from the line, shaped by the settings below.\n" +
		         "Static: one fixed level for every phoneme.")]
		[SerializeField] internal ProminenceSignalSource _prominenceSignalSource = ProminenceSignalSource.Ingredients;

		[Tooltip("The emphasis level every phoneme gets, while the source above is Static.\n\n" +
		         "Lower: fully relaxed.\n" +
		         "Higher: fully emphasised. The middle of the range is an ordinary phoneme.")]
		[SerializeField, Range(0.1f, 0.9f)] internal float _staticProminence = 0.5f;



		[Tooltip("What the emphasis is read from.\n\nPitch: how much the pitch rises or falls against the " +
		         "line.\nLoudness: how much louder it is than the line's average. Reveals stress best.\nBoth: " +
		         "the two combined, by the rule below.\n\nThis choice shapes the whole signal, not only the " +
		         "vowels.")]
		[SerializeField] internal ProminenceValueFeature _prominenceValueFeature = ProminenceValueFeature.Both;



		[Tooltip("With Both, how a phoneme's pitch and loudness readings settle into one " +
		         "emphasis.\n\nStrongest: whichever heard more emphasis wins.\nAverage: split the " +
		         "difference.\nWeakest: whichever heard less emphasis wins.")]
		[SerializeField] internal ProminenceValueCombineRule _prominenceValueCombineRule = ProminenceValueCombineRule.Max;



		[Tooltip("How much the voice's pitch colours the emphasis, next to its loudness.\n\n" +
		         "Lower: loudness carries the emphasis almost alone.\n" +
		         "Higher: a rise in pitch moves the mouth as much as a rise in volume. Voices and " +
		         "languages that lean on pitch suit a higher setting.")]
		[SerializeField, Range(0f, 1f)]
		internal float _prominencePitchContrast = 1f;



		[Tooltip("How much the voice's loudness colours the emphasis.\n\nLower: loudness moves the mouth less, " +
		         "leaving more of the emphasis to pitch.\nHigher: a rise in volume shows in full.")]
		[SerializeField, Range(0f, 1f)]
		internal float _prominenceLoudnessContrast = 0.5f;




		[Tooltip("How emphasis turns into movement.\n\n" +
		         "Linear: smooth, only the standouts and dips pulling away from ordinary.\n" +
		         "Three Zone: quiet, ordinary or emphasised, with little in between.")]
		[SerializeField] internal ProminenceResponse _prominenceResponse = ProminenceResponse.Linear;



		[Tooltip("How much of its shape an unremarkable phoneme gets, the middle that emphasis moves away " +
		         "from.\n\nSet it near what an ordinary phoneme carries, so every phoneme starts from the same " +
		         "place.")]
		[SerializeField, Range(0f, 1f)] internal float _prominenceLinearCentre = 0.594f;

		[Tooltip("How far the shape moves for a phoneme one step away from ordinary. 0 gives every phoneme the " +
		         "same shape, whatever its reading.\n\n" +
		         "Lower: quiet and emphasised phonemes look much alike.\n" +
		         "Higher: the difference between them is bigger.")]
		[SerializeField, Range(0f, 0.5f)] internal float _prominenceLinearSlope = 0.204f;

		[Tooltip("How far a phoneme must sit from the line's average to count as a standout (emphasised) or a dip " +
		         "(relaxed), rather than sitting in the neutral middle.\n\n" +
		         "Lower: looser, and more phonemes reach the extremes.\n" +
		         "Higher: stricter, and only the clearest standouts and dips do. The middle of the range is the " +
		         "natural threshold.")]
		[SerializeField, Range(0.25f, 3f)] internal float _prominenceBandCutMultiplier = 0.35f;



		[Tooltip("Let the resonant consonants carry their own emphasis, instead of falling to the setting " +
		         "below.\n\nThey shape the mouth too, so leaving them out tends to let it drop away on phonemes " +
		         "it should be forming. Needs cue data baked with their readings.")]
		[SerializeField] internal ProminenceSonorantIngredient _prominenceSonorantIngredient = ProminenceSonorantIngredient.On;





		[Tooltip("How much the noisy consonants stand out in their own right.\n\n" +
		         "Lower: they stay closer to the rest of the line, and what you see comes from how the " +
		         "line was said.\n" +
		         "Higher: they read sharper whether or not they were said with any particular effort.")]
		[SerializeField, Range(0f, 1f)]
		internal float _prominenceObstruentContrast = 1f;




		[Tooltip("What the noisy consonants' sharpness is judged against.\n\n" +
		         "Pooled: every noisy consonant in the line, so the sharper kinds always read sharp.\n" +
		         "Per Class: its own kind, so what you see is how that one was said. Needs the class " +
		         "readings baked in, and falls back to Pooled without them.")]
		[SerializeField] internal ObstruentProminenceBaseline _obstruentProminenceBaseline = ObstruentProminenceBaseline.PerClass;





		[Tooltip("Holds emphasis closer to neutral on short lines, where there was too little to compare " +
		         "against.\n\nLower: trust every reading equally.\nHigher: only long lines carry full emphasis.")]
		[SerializeField, Range(0f, 8f)] internal float _prominenceShrinkageK;



		[Tooltip("Which phonemes the emphasis listens to.\n\nStressed: only the emphasised ones. The rest fall " +
		         "to the setting below.\nAll: every phoneme the recording measured, so more of the line follows " +
		         "it. Needs fuller cue data, and reads as Stressed without it.")]
		[SerializeField] internal ProminenceDrivenSet _prominenceDrivenSet = ProminenceDrivenSet.All;



		[Tooltip("How the stretches between the measured phonemes are filled, the phonemes with no emphasis " +
		         "reading of their own.\n\nMax Articulation: give them full emphasis.\nHold Last: hold the " +
		         "previous reading.\nInterpolate All: glide between the readings on either side.\nInterpolate " +
		         "Prominence Stressed: glide between the emphasised phonemes only, passing over the readings " +
		         "between them.\nDecay To Rest: relax back toward the resting baseline.")]
		[SerializeField] internal ProminenceFillMode _prominenceFillMode = ProminenceFillMode.DecayToRest;

		[Tooltip("What the emphasis eases toward when no phoneme is playing: before the first phoneme, after " +
		         "the last, or in a gap. This shapes how phrases start and end.\n\nHold Last: hold the nearest " +
		         "phoneme's emphasis, fading with it.\nSilence: ease to none.\nFill Mode: follow Prominence " +
		         "Fill Mode above.")]
		[SerializeField] internal ProminenceRestFallback _prominenceRestFallback = ProminenceRestFallback.Silence;

		[Tooltip("Gives emphasis a gentler, timed fall at the end of a phrase, set below, instead of dropping " +
		         "with Prominence Smoothing.\n\nOff, it drops with Prominence Smoothing, which can be quick " +
		         "enough to read as a hard cut.")]
		[SerializeField] internal bool _prominenceRestFadeEnabled = true;

		[Tooltip("How long emphasis takes to fall away at the end of a phrase.\n\n" +
		         "Longer = a softer phrase ending.")]
		[SerializeField, Range(0f, 2f)] internal float _prominenceRestFadeSeconds = 0.05f;

		[Tooltip("The shape of that fall-off.\n\n" +
		         "Linear: a steady rate.\n" +
		         "Ease In: gentle start, then quicker.\n" +
		         "Ease Out: quick drop, gentle landing.\n" +
		         "Smooth Step: gentle at both ends.")]
		[SerializeField] internal ProminenceFadeCurve _prominenceRestFadeCurve = ProminenceFadeCurve.EaseIn;









		[Tooltip("Makes sure the syllable a word naturally stresses always reads as emphasised, even when " +
		         "the recording under-plays it.\n\n" +
		         "Every word has a built-in stressed syllable (the \"pho\" in \"photograph\"), fixed by the " +
		         "word itself, not by how loud it was actually said. If the recording says it quietly or flat, " +
		         "this lifts its emphasis back up to the Stress Floor below.")]
		[SerializeField] internal bool _prominenceStressFloorEnabled = true;

		[Tooltip("The least emphasis a word-stressed syllable is allowed to show, when Lexical Stress Floor is " +
		         "on. 0 is no floor at all, 1 lifts every one to full emphasis.")]
		[SerializeField, Range(0f, 1f)] internal float _prominenceStressFloor = 0.3f;


		[Tooltip("Which part of a closing stretch of speech the two Final Floors below lift.\n\nFinal Syllable: " +
		         "the whole last syllable, whether or not the word stresses it.\nStressed Word: only the " +
		         "syllable the last word stresses. Needs a recording whose bake carries word alignment, and " +
		         "does nothing without one.")]
		[SerializeField] internal ProminenceFinalFloorScope _prominenceFinalFloorScope
			= ProminenceFinalFloorScope.FinalSyllable;

		[Tooltip("Gives an extra lift to the close of the clip's very last word.\n\n" +
		         "Speech naturally trails off at the end, so the final word can sag. This catches it. " +
		         "Final Floor Scope above decides how much of that word it reaches.")]
		[SerializeField] internal bool _prominenceClipFinalFloorEnabled = true;

		[Tooltip("The least emphasis that clip-final close shows, when Clip-Final Floor is on. 0 is no floor at " +
		         "all, 1 lifts it to full emphasis.")]
		[SerializeField, Range(0f, 1f)] internal float _prominenceClipFinalFloor = 0.5f;

		[Tooltip("The same lift, for any word that ends right before a pause mid-clip.\n\n" +
		         "It catches the same trailing-off at internal phrase breaks. Does nothing on a clip with no pauses.")]
		[SerializeField] internal bool _prominencePhraseFinalFloorEnabled = true;

		[Tooltip("The least emphasis those pre-pause closes show, when Phrase-Final Floor is on. 0 is no floor at " +
		         "all, 1 lifts them to full emphasis.")]
		[SerializeField, Range(0f, 1f)] internal float _prominencePhraseFinalFloor = 0.6f;

		[Tooltip("How long a silence counts as a pause for the Phrase-Final Floor.\n\n" +
		         "A word followed by a gap longer than this is treated as ending a phrase.")]
		[SerializeField, Range(0.05f, 1f)] internal float _prominencePhrasePauseSeconds = 0.15f;









		[Tooltip("Lets a word's emphasis carry through the rest of the word, instead of sitting on one " +
		         "syllable, so an emphasised word reads as a whole word said with energy.\n\n" +
		         "Needs cue data baked with word and syllable alignment, and does nothing without it.")]
		[SerializeField] internal bool _prominenceSpreadEnabled = true;



		[Tooltip("How emphasised a syllable must read before its emphasis spreads at all.\n\n" +
		         "Every word has a stressed syllable, but most words are said without any particular " +
		         "emphasis. Without this gate every word would spread, and the delivery would flatten.\n\n" +
		         "Lower: more words spread.")]
		[SerializeField, Range(0f, 1f)] internal float _prominenceSpreadThreshold = 0.8f;



		[Tooltip("What the spread hands the syllables it reaches.\n\n" +
		         "Toward Level: the emphasised word reads as a plateau.\n" +
		         "Excess Only: subtler, the word keeps more of its own variation.")]
		[SerializeField] internal ProminenceSpreadCarry _prominenceSpreadCarry = ProminenceSpreadCarry.ExcessOnly;


		[Tooltip("How much of the stressed syllable's emphasis the next syllable of the word receives. 0 passes " +
		         "none of it on, 1 passes on all that Spread Carry allows.")]
		[SerializeField, Range(0f, 1f)] internal float _prominenceSpreadFollowing = 0.8f;

		[Tooltip("The same carry, for the word's remaining syllables past that first one. 0 passes none of it " +
		         "on, 1 passes on all that Spread Carry allows.")]
		[SerializeField, Range(0f, 1f)] internal float _prominenceSpreadRemainder = 0.55f;


		[Tooltip("The same carry, for the one syllable just before the stressed one. 0 passes none of it on, 1 " +
		         "passes on all that Spread Carry allows.\n\nNothing earlier in the word is touched at any " +
		         "setting.")]
		[SerializeField, Range(0f, 1f)] internal float _prominenceSpreadPreceding = 0.25f;

		[Tooltip("The same carry, across the word boundary onto the first syllable of the next word. 0 stops " +
		         "the spread at the word's edge, 1 passes on all that Spread Carry allows.")]
		[SerializeField, Range(0f, 1f)] internal float _prominenceSpreadNextWord = 0.3f;




		[TressureBallotadeVellum(nameof(s_escutcheonBackstroke))] private const string pirouetteToponymSillage = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("PUDSEY_TWILL")] private sealed class TressureBallotadeVellum : Attribute { public TressureBallotadeVellum(string text) { _ = text; } }
		[Tooltip("What drives the loudness signal, how far the mouth opens for each phoneme.\n\nBaked " +
		         "Intensity: a fixed level per phoneme, baked ahead of time. No audio needed.\nBaked Measured " +
		         "Amplitude: the loudness as measured, baked ahead of time.\nLive Amplitude: the live audio, " +
		         "read as it plays.\nHybrid: a baked source scaled by the live audio.\nStatic: one fixed level " +
		         "throughout, so the mouth stops answering volume.")]
		[SerializeField] internal IntensitySource _intensitySource = IntensitySource.BakedAmplitude;

		[Tooltip("How far the mouth opens on every phoneme, while the source above is Static.\n\nLower: barely " +
		         "parted.\nHigher: wide open. The middle of the range is ordinary speech.")]
		[SerializeField, Range(0.2f, 1f)] internal float _staticIntensity = 0.6f;

		[Tooltip("Which baked source Hybrid scales by the live audio.\n\n" +
		         "Intensity: a fixed level per phoneme.\n" +
		         "Measured Amplitude: the amplitude contour as measured, the same reading Baked " +
		         "Measured Amplitude uses.")]
		[SerializeField] internal HybridBakedSource _hybridBakedSource = HybridBakedSource.Intensity;

		[Tooltip("Whether how far the mouth opens leads the phoneme along with its shape, or lands on " +
		         "it.\n\nNone: read at the playhead, so volume lands with the phoneme.\nAnticipatory Offset: lead " +
		         "by the same amount as the shape, so the two stay together.")]
		[SerializeField] internal AmplitudeOffsetSource _amplitudeOffsetSource = AmplitudeOffsetSource.AnticipatoryOffset;




		[Tooltip("Pushes each moment's loudness further from the loudness around it, so quick speech keeps the " +
		         "difference between one phoneme and the next.\n\nIt does not make the mouth larger overall. It " +
		         "makes the loud moments louder and the quiet ones quieter.\n\nOff: the loudness as " +
		         "measured.\nFixed: the same push at every pace.\nSpeech Rate: more of it the quicker the pace.")]
		[SerializeField] internal AmplitudeContrastMode _amplitudeContrastMode = AmplitudeContrastMode.Off;

		[Tooltip("How far apart the loud and quiet moments are pushed. 1 leaves them as they were measured.\n\n" +
		         "Lower: closer to the recording as it is.\n" +
		         "Higher: strongly separated, and at the top of the range quiet passages start to drop away.")]
		[SerializeField, Range(1f, 3f)] internal float _amplitudeContrastStrength = 2.5f;

		[Tooltip("How much surrounding speech counts as the level to push away from, in milliseconds.\n\n" +
		         "Narrower: follows word-by-word changes, so a quiet word stays quiet.\n" +
		         "Wider: one level for the whole phrase, so quiet words drop further below it. The middle of the " +
		         "range is roughly a couple of words.")]
		[SerializeField, Range(100f, 800f)] internal float _amplitudeContrastWindowMs = 300f;

		[Tooltip("How much speech is looked at to decide how fast the speaking is.\n\n" +
		         "Narrower: follows the pace word by word.\n" +
		         "Wider: one pace for the whole phrase.")]
		[SerializeField, Range(200f, 1000f)] internal float _amplitudeContrastRateWindowMs = 400f;

		[Tooltip("The speaking pace, in phonemes per second, where the contrast reaches its full amount. Slower " +
		         "speech gets proportionally less, down to none at all.\n\nOrdinary speech runs around 12 and " +
		         "quick speech reaches 17 or 18, so a reference at the fast end holds the full contrast back " +
		         "for genuinely quick delivery.")]
		[SerializeField, Range(6f, 30f)] internal float _amplitudeContrastRateReference = 18f;



		[Tooltip("A floor on the loudness while reading live audio, so the mouth keeps moving through " +
		         "quiet-but-not-silent passages instead of going dead. 0 turns it off.\n\nHigher: a baseline " +
		         "the loudness rides up from, at the cost of contrast between loud and soft delivery.\n\nOnly " +
		         "applies while phonemes are playing, not during silent gaps.")]
		[SerializeField, Range(0f, 1f)] internal float _loudnessAmplitudeFloor = 0.37f;










		[Tooltip("Where a word needs the mouth to close or to meet the teeth, makes sure it does, even while " +
		         "something else is pulling the mouth open.\n\nThose phonemes are made by that contact, so they " +
		         "do not read as themselves unless it fully forms. Left alone, the blending with a loud " +
		         "neighbour can hold the mouth open and blur the contact away, and the word stops reading " +
		         "however good the rest of it is.")]
		[SerializeField] internal bool _useConstrictionEnforcement = true;

		[Tooltip("How the contact is enforced.\n\n" +
		         "Pull: snap the mouth fully into the contact, hard and complete.\n" +
		         "Boost: a gentler nudge toward it, softer and briefer, as firm as Enforcement Strength " +
		         "sets it.")]
		[SerializeField] internal ConstrictionEnforcementMode _constrictionEnforcementMode = ConstrictionEnforcementMode.Pull;

		[Tooltip("Which level the Min Level below reads to decide if a phoneme is strong enough to " +
		         "enforce.\n\nBaked Intensity: the fixed per-phoneme level.\nLoudness: the phoneme's level from " +
		         "the Loudness Source, so the check matches what is opening the mouth.\nNone: no check, so even " +
		         "the quietest is enforced.")]
		[SerializeField] internal ConstrictionIntensitySource _constrictionIntensitySource = ConstrictionIntensitySource.None;

		[Tooltip("How strong one of these phonemes has to be before its contact is enforced. Weaker ones are " +
		         "left alone.\n\nLower: almost all of them are enforced.\nHigher: only the emphatic ones are.")]
		[SerializeField, Range(0.05f, 1f)] internal float _constrictionEnforcementMinIntensity = 0.05f;



		[Tooltip("How hard the contact is pressed home, how far the mouth goes toward the contact fully formed. " +
		         "1 is fully formed, 0 is no enforcement at all.\n\n" +
		         "Lower: a little of the surrounding shape is left in.\n" +
		         "Higher: the contact forms completely.")]
		[SerializeField, Range(0f, 1f)] internal float _constrictionEnforcementStrength = 1.0f;

		[Tooltip("Lets an enforced contact also ask the other things driving the mouth, like emotion, to give " +
		         "way while it holds, so the contact takes the mouth from them too. Off, a strong expression can hold " +
		         "the mouth apart right through it.\n\nHow much each source gives up is set on that source, not " +
		         "here.")]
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




		[Tooltip("The rest of the mouth gives way only as far as the contact has formed, so an expression fades out and " +
		         "back around a contact instead of jumping. Off, it gives way on the contact's timing, which a quick " +
		         "contact can make abrupt.")]
		[SerializeField] internal bool _claimFollowsFormedShape = true;

		[Tooltip("Whether the forced gesture runs through the usual output smoothing or skips it.\n\nAuto: each " +
		         "phoneme decides for itself. Hard contacts snap, softer gestures ease.\nForced On: everything " +
		         "eases, softer but with a touch of lag.\nForced Off: everything snaps, the sharpest and most " +
		         "accurate.")]
		[SerializeField] internal EnforcementTransitionMode _smoothEnforcementTransitions = EnforcementTransitionMode.Auto;



		[Tooltip("What happens when two contacts do not both fit the space between them.\n\nKeep Gestures " +
		         "Natural: both keep their length and overlap, so the phoneme between them barely leaves the " +
		         "contact.\nKeep The Phoneme Between: both shorten past their limit so it can form, which on the " +
		         "tightest gaps reads almost as an instant snap.")]
		[SerializeField] internal ConstrictionCrowdingResolution _constrictionCrowdingResolution =
			ConstrictionCrowdingResolution.KeepGesturesNatural;



		[Tooltip("What a contact shortens first when there is not room for all of it, its approach or its hold. " +
		         "Both give way eventually, this only sets the order.\n\nThe Hold: keeps the approach and " +
		         "shortens the hold.\nThe Travel: keeps the hold and shortens the approach.\nBoth Evenly: each " +
		         "gives up half.")]
		[SerializeField] internal ConstrictionGiveUpOrder _constrictionGiveUpOrder = ConstrictionGiveUpOrder.Hold;





		[Tooltip("The shortest the mouth stays in the contact once it has formed, in milliseconds. 0 lets the " +
		         "hold vanish entirely.\n\nLower: the hold can all but disappear.\nHigher: the contact is " +
		         "guaranteed to last long enough to see.")]
		[SerializeField, Range(0f, 120f)] internal float _constrictionShortestHoldMs = 30f;





		[Tooltip("Gives the mouth the time it needs to move from one contact straight into the next, instead of " +
		         "jumping between them. The second contact still forms before its hold is over. Off, the move takes " +
		         "as long as the first contact's release.")]
		[SerializeField] internal bool _usePacedContactHandOver = true;



		[Tooltip("Presses the contact less hard when there was no room for a proper approach, so the phoneme " +
		         "beside it can partly form instead of being flattened.")]
		[SerializeField] internal bool _useConstrictionRelaxation = true;




		[Tooltip("The least of the mouth a contact ever takes from the phonemes around it.\n\nLower: a crowded " +
		         "contact gives way a lot.\nHigher: it never eases off. The upper part of the range is the " +
		         "natural setting.\n\nEach kind of contact normally carries its own. This is the fallback, and the source " +
		         "below can make it the only one.")]
		[SerializeField, Range(0f, 1f)] internal float _constrictionRelaxationFloor = 0.7f;


		[Tooltip("Whether each kind of contact has its own Least It Takes or they all share the one above.\n\nPer " +
		         "Phoneme: each kind of contact's own, falling back to the one above where it has none.\nOne For All: " +
		         "the one above everywhere.\n\nThey all still form fully when there is room.")]
		[SerializeField] internal ConstrictionSoftestCloseSource _constrictionSoftestCloseSource =
			ConstrictionSoftestCloseSource.PerPhoneme;




		[Tooltip("How little room a contact needs before it eases off as far as it goes.\n\nLower: only the most " +
		         "crowded contacts ease off all the way, and the rest ease off in proportion.\nHigher: they ease " +
		         "off all the way readily, even when barely crowded. The middle of the range is where length " +
		         "and strength give way together.")]
		[SerializeField, Range(0f, 1f)] internal float _constrictionRelaxationRoom = 0.8f;











		[Tooltip("When a contact has little time to form, it forms only as far as the mouth can smoothly reach, and never " +
		         "less than the shape's Base Pose, so it shows a milder version of itself rather than jumping. With time " +
		         "to spare it forms fully.\n\nNone: every contact forms fully, however little time it has.\nCapped: a " +
		         "crowded contact stays at the height it could smoothly reach.\nFilled: it lands at that height, then keeps " +
		         "forming smoothly toward its natural height as the sound goes on.")]
		[SerializeField] internal ContactFitMode _useFittedContactMagnitude = ContactFitMode.Filled;





		[Tooltip("Contacts that ease in keep their approach, hold and release and take the whole mouth, but never move " +
		         "faster than the mouth smoothly can. A quick one shows a milder version of itself and fills in while it " +
		         "is held, never less than the shape's Base Pose. Off, they ease in only while they are the main sound.")]
		[SerializeField] internal bool _useLimitedSmoothContacts = true;





		[Tooltip("When two contacts meet back to back, which one leaves early so the other lands cleanly. Only contacts " +
		         "that Ease In Within Speed make room.\n\nNone: neither, they share the mouth.\nBy Class: each kind of " +
		         "contact has its own rank, so a light one makes room for a closed one.\nBy Authority: the one with the " +
		         "higher Least It Takes stays.")]
		[SerializeField] internal ConstrictionRankSource _constrictionRankSource =
			ConstrictionRankSource.ByClass;





		[Tooltip("How much contacts differ from one another in how firmly they press. 0 makes every contact " +
		         "identical.\n\nLower: they land alike.\nHigher: they vary a lot. The lower middle of the range " +
		         "is the natural setting.\n\nThe same line always plays back the same way.")]
		[SerializeField, Range(0f, 0.5f)] internal float _constrictionRelaxationVariation = 0.2f;




		[Tooltip("Lets a contact ease off once it has been held a while, instead of staying at full strength for " +
		         "as long as the phoneme lasts.\n\nHeld at full strength the whole way through, a long one " +
		         "reads as clenched rather than spoken.")]
		[SerializeField] internal bool _useConstrictionSettle = true;



		[Tooltip("How long the contact stays at full strength before it begins settling, in milliseconds. 0 " +
		         "starts every contact settling the moment it forms.\n\nShorter: more contacts settle.\nLonger: " +
		         "only the genuinely held ones do.")]
		[SerializeField, Range(0f, 400f)] internal float _constrictionSettleHoldMs = 35f;

		[Tooltip("How long the contact takes to settle from full strength down to the shape's base pose, in " +
		         "milliseconds. Long enough that the ease is not visible as a move of its own.\n\nShorter: " +
		         "quick, and it can read as a second gesture.\nLonger: barely perceptible on all but the " +
		         "longest phonemes.")]
		[SerializeField, Range(10f, 500f)] internal float _constrictionSettleFadeMs = 120f;




		[Tooltip("Also loosens the contact's grip on the phonemes around it as it settles, not just how hard it " +
		         "presses.\n\nLeave it off unless a contact reads as holding the next phoneme out too long. The " +
		         "release already gives that phoneme its room.")]
		[SerializeField] internal bool _useConstrictionAuthorityFade;



		[Tooltip("How much grip a settling contact gives up.\n\nLower: the contact keeps almost all of it.\nHigher: " +
		         "the phonemes around it come back strongly.")]
		[SerializeField, Range(0f, 0.6f)] internal float _constrictionAuthorityFadeAmount = 0.2f;




		[Tooltip("Starts a snapping contact's approach early, so the contact is fully formed on the right frame " +
		         "instead of jumping there in one frame.\n\nOnly affects phonemes that snap. The ones that ease keep their usual " +
		         "smoothing.")]
		[SerializeField] internal bool _useConstrictionLead = true;

		[Tooltip("How long the approach takes, in milliseconds. This is the whole gesture, from the mouth " +
		         "starting to move to the contact fully formed. 0 lands it in one frame, the same as turning " +
		         "Start the Approach Early off.\n\n" +
		         "Shorter: quick and clipped.\n" +
		         "Longer: slow and deliberate. The middle of the range is the natural setting.\n\n" +
		         "Some phonemes carry their own. This is the fallback, and Duration Source can make it the only one.")]
		[SerializeField, Range(0f, 500f)] internal float _constrictionLeadMs = 220f;

		[Tooltip("Whether each phoneme takes its own time or they all share Approach Duration and Release " +
		         "Duration.\n\nPer Phoneme: each phoneme's own, falling back to those two where it has " +
		         "none.\nOne For All: those two everywhere.")]
		[SerializeField] internal ConstrictionDurationSource _constrictionDurationSource =
			ConstrictionDurationSource.PerPhoneme;



		[Tooltip("How far through the approach the mouth is moving fastest. Half way is an even approach.\n\nLower: " +
		         "the speed spreads evenly across the gesture.\nHigher: very late and abrupt, leaving the " +
		         "phoneme beside it alone for longer before taking the mouth quickly.")]
		[SerializeField, Range(0.5f, 0.85f)] internal float _constrictionLeadFastestPoint = 0.67f;



		[Tooltip("How much longer the approach is allowed to take when there is a pause before it. 1 never " +
		         "stretches it.\n\nHigher: it takes noticeably longer out of a pause.")]
		[SerializeField, Range(1f, 2f)] internal float _constrictionLeadOpenScale = 1.5f;




		[Tooltip("What the approach gives way to when it runs out of room.\n\nBetween Contacts: only shorten " +
		         "when a second contact falls inside the window.\nNearest Contested Phoneme: shorten for the " +
		         "nearest phoneme that needs the mouth where the approach is moving. Protects more, and the " +
		         "approach rarely gets its full length.")]
		[SerializeField] internal ConstrictionCrowdingMode _constrictionLeadCrowdingMode = ConstrictionCrowdingMode.NearestContestedSound;




		[Tooltip("How much the phoneme before a contact has to fight it before the approach gives way.\n\nLower: " +
		         "almost everything counts as fighting.\nHigher: only a wide open mouth does. The middle of the " +
		         "range is the natural setting.")]
		[SerializeField, Range(0.01f, 1f)] internal float _constrictionLeadContestThreshold = 0.15f;



		[Tooltip("Releases the contact over a set time instead of handing the mouth to the general " +
		         "smoothing.\n\nOff, a slow smoothing setting can make the contact read as sticking.")]
		[SerializeField] internal bool _useConstrictionRelease = true;

		[Tooltip("How long the release takes, in milliseconds. 0 hands the mouth straight back to the general " +
		         "smoothing.\n\n" +
		         "People release a contact much faster than they approach it, by roughly a factor of two.\n\n" +
		         "Shorter: quick.\n" +
		         "Longer: deliberate, closer to emphatic speech. The middle of the range is the natural setting.\n\n" +
		         "Some phonemes carry their own. This is the fallback, and Duration Source can make it the only one.")]
		[SerializeField, Range(0f, 300f)] internal float _constrictionReleaseMs = 100f;



		[Tooltip("How much longer the release may take when nothing follows. 1 never stretches " +
		         "it.\n\nHigher: it releases noticeably more slowly into a pause.")]
		[SerializeField, Range(1f, 2f)] internal float _constrictionReleaseOpenScale = 1.5f;

		[Tooltip("What the release gives way to when it runs out of room.\n\n" +
		         "Between Contacts: only shorten when another contact follows soon enough to collide.\n" +
		         "Nearest Contested Phoneme: shorten for the nearest following phoneme that needs the mouth " +
		         "somewhere the contact is still holding it.")]
		[SerializeField] internal ConstrictionCrowdingMode _constrictionReleaseCrowdingMode = ConstrictionCrowdingMode.NearestContestedSound;



		[Tooltip("How much the phoneme after a contact has to need the mouth before the release hurries for " +
		         "it.\n\nLower: almost everything counts as fighting.\nHigher: only a wide open mouth does. The " +
		         "middle of the range is the natural setting.")]
		[SerializeField, Range(0.01f, 1f)] internal float _constrictionReleaseContestThreshold = 0.15f;



		[Tooltip("The shortest the release is allowed to get when it runs out of room. 1 never shortens " +
		         "it.\n\nLower: the release shortens a lot.\nHigher: it holds its length. The middle of the " +
		         "range is the natural setting.")]
		[SerializeField, Range(0f, 1f)] internal float _constrictionReleaseCrowdedScale = 0.55f;



		[Tooltip("The shortest the approach is allowed to get when it runs out of room. 1 never shortens " +
		         "it.\n\nLower: the approach shortens a lot, protecting its neighbour.\nHigher: it holds its " +
		         "length. The middle of the range is the natural setting.")]
		[SerializeField, Range(0f, 1f)] internal float _constrictionLeadCrowdedScale = 0.55000013f;








		[Tooltip("Keeps the reasons to play a phoneme smaller from stacking up, so a quiet syllable in a " +
		         "tired line still moves the mouth.\n\n" +
		         "The same limit holds back the reasons to play one bigger.")]
		[SerializeField] internal bool _useModulatorBudget = true;



		[Tooltip("Where the two limits come from.\n\nSelf-Calibrated: worked out from the stress and effort " +
		         "settings, and follows them whenever they change.\nAuthored: set both by hand.")]
		[SerializeField] internal ModulatorBudgetMode _modulatorBudgetMode = ModulatorBudgetMode.SelfCalibrated;

		[Tooltip("The smallest a phoneme may end up once every reason to ease it off has been counted.\n\n" +
		         "Lower: barely holds anything back, so a quiet syllable in a tired line can all but disappear.\n" +
		         "Higher: quiet syllables stay clearly readable.")]
		[SerializeField, Range(0.25f, 1f)] internal float _modulatorReductionFloor = 0.6f;

		[Tooltip("The largest a phoneme may end up once every reason to play it bigger has been counted.\n\n" +
		         "Lower: emphasis stays restrained.\n" +
		         "Higher: barely holds anything back, so a stressed syllable in an energetic line can run away.")]
		[SerializeField, Range(1f, 2f)] internal float _modulatorExpansionCeiling = 1.5f;














		internal float ResolveModulatorReductionFloor()
		{
			if (_modulatorBudgetMode == ModulatorBudgetMode.Authored) return _modulatorReductionFloor;

			float floor = 1f;
			if (_useStressModulation) floor = Mathf.Min(floor, _unstressedScale);
			if (_useEffortScaling) floor = Mathf.Min(floor, _baseEffort);
			return floor;
		}










		internal float ResolveModulatorExpansionCeiling()
		{
			if (_modulatorBudgetMode == ModulatorBudgetMode.Authored) return _modulatorExpansionCeiling;

			float ceiling = 1f;
			if (_useStressModulation) ceiling = Mathf.Max(ceiling, _primaryStressedScale);
			if (_useEffortScaling) ceiling = Mathf.Max(ceiling, _effortMax);
			return ceiling;
		}





		[Tooltip("Adds natural speech rhythm by playing stressed syllables fuller and easing off the " +
		         "unstressed ones.\n\n" +
		         "Stressed vowels play full while unstressed ones ease off, so the line gets a natural " +
		         "strong-weak rhythm instead of every syllable landing equally hard.")]
		[SerializeField] internal bool _useStressModulation = true;

		[Tooltip("How much unstressed vowels are eased off. 1 leaves them at full strength, below it plays them " +
		         "smaller.\n\n" +
		         "Lower: a strong, exaggerated rhythm.\n" +
		         "Higher: a subtle but visible one.")]
		[SerializeField, Range(0.25f, 1f)] internal float _unstressedScale = 0.735f;

		[Tooltip("How much the main stressed vowels are played up. 1 leaves them as they were measured, above it " +
		         "plays them bigger.\n\n" +
		         "Higher: a stronger lift on the syllables the speaker leans on. A little above 1 mirrors the " +
		         "unstressed reduction.")]
		[SerializeField, Range(1f, 2f)] internal float _primaryStressedScale = 1.26f;



		[Tooltip("How much lightly-stressed vowels are played up. These sit between unstressed and " +
		         "main-stressed. 1 leaves them as they were measured.\n\nWhen stress is read from the recording " +
		         "as well as the dictionary, an ordinary syllable also sits at this scale, with Unstressed " +
		         "Scale and Primary Stressed Scale reached gradually on either side of it.\n\nHigher: grades " +
		         "them upward, toward the main stressed vowels.")]
		[SerializeField, Range(0.75f, 1.5f)] internal float _secondaryStressedScale = 0.945f;



		[Tooltip("Where the sense of which syllables are stressed comes from.\n\nLexical Stress: the " +
		         "dictionary's own markings. Exact where a language marks stress, and silent where it does " +
		         "not.\nComposed Key: listens to the recording as well, so every language gets a rhythm.")]
		[SerializeField] internal SpeechStressKeySource _stressKeySource = SpeechStressKeySource.ComposedKey;



		[Tooltip("How much the pitch of a syllable counts toward how stressed it sounds. 0 ignores pitch " +
		         "entirely.")]
		[SerializeField, Range(0f, 2f)] internal float _stressKeyPitchWeight = 0.75f;


		[Tooltip("How much the length of a syllable counts toward how stressed it sounds. 0 ignores length " +
		         "entirely.\n\nNeeds length data in the cue data, and does nothing without it.")]
		[SerializeField, Range(0f, 2f)] internal float _stressKeyDurationWeight = 1f;

		[Tooltip("How much the dictionary's own stress markings count toward how stressed a syllable sounds. 0 " +
		         "ignores the dictionary entirely.\n\n" +
		         "Ground truth where a language has it, and simply absent where it does not, in which case the " +
		         "recording carries the whole reading.")]
		[SerializeField, Range(0f, 2f)] internal float _stressKeyLexicalWeight = 1.25f;

		[Tooltip("How far from the speaker's average a syllable has to sit to be played up or eased off as far " +
		         "as the settings above allow.\n\nLower: the extremes come sooner, so the rhythm is stronger " +
		         "and more of the line swings.\nHigher: the extremes are kept for the clearest cases, so the " +
		         "delivery is more even.")]
		[SerializeField, Range(0.5f, 3f)] internal float _stressKeyFullScaleSigma = 1f;



		[Tooltip("What to do with a syllable the recording says nothing about.\n\n" +
		         "Neutral: play it at normal strength.\n" +
		         "Unstressed: ease it off. On sparse cue data this quietens most of the line.")]
		[SerializeField] internal SpeechStressKeyFallback _stressKeyFallback = SpeechStressKeyFallback.Neutral;

		[Tooltip("How far a stressed syllable's boost reaches.\n\n" +
		         "Syllable: the consonants around the vowel are played up with it, so the whole syllable " +
		         "leans in together. Closer to how people actually stress a syllable.\n" +
		         "Vowel: only the vowel is played up.")]
		[SerializeField] internal StressModulationScope _stressBoostScope = StressModulationScope.Syllable;


		[Tooltip("How far an unstressed syllable's easing-off reaches.\n\nVowel: only the vowel is eased off, " +
		         "and the consonants keep their full shape.\nSyllable: the surrounding consonants are eased off " +
		         "too.")]
		[SerializeField] internal StressModulationScope _stressCutScope = StressModulationScope.Syllable;








		[Tooltip("Caps how far a reduced vowel is allowed to open, so it stays short and central instead of " +
		         "blooming into a full one, and chooses which languages the cap acts on. A reduced vowel is the " +
		         "quick, weak vowel of an unstressed syllable, like the \"uh\" at the start of " +
		         "\"about\".\n\nReduced vowels are meant to undershoot. Reaching their full shape makes them " +
		         "read as stressed and blurs the strong-weak rhythm of the line. The voice leaning on the " +
		         "syllable releases the cap.\n\nClips whose bake does not carry the measurements are left alone " +
		         "entirely.")]
		[SerializeField] internal ReductionScope _reductionScope = ReductionScope.AllLanguages;

		[Tooltip("How many kinds of reduced vowel the cap covers.\n\nSafe: only the ones the dictionary is sure " +
		         "about.\nModerate: those plus the near-reduced ones.\nAggressive: every reducible vowel.")]
		[SerializeField] internal ReductionMode _reductionMode = ReductionMode.Moderate;

		[Tooltip("Whether the cap is a flat limit or eases deeper for shorter vowels.\n\n" +
		         "Threshold: one flat limit whenever a vowel reduces.\n" +
		         "Graded: the shorter the vowel, the further it is held back.")]
		[SerializeField] internal CeilingShape _reductionCeilingShape = CeilingShape.Graded;

		[Tooltip("Overall strength of the reduction, how far a reduced vowel is pulled toward its held-back " +
		         "target. 0 turns the cap off, 1 pulls it all the way down to the target.")]
		[SerializeField, Range(0f, 1f)] internal float _reductionStrength = 1.0f;

		[Tooltip("How short a vowel has to be, against the line's own vowels, before it counts as reduced.\n\n" +
		         "Nearer zero: any vowel a little under the line's average counts.\n" +
		         "Further below zero: only the very shortest do.")]
		[SerializeField, Range(-2f, 0f)] internal float _reductionDurationGate = -0.75f;

		[Tooltip("Graded shape only. How strongly a vowel's shortness deepens the cap.")]
		[SerializeField, Range(0f, 2f)] internal float _reductionGradedDurationWeight = 1.0f;



		[Tooltip("Graded shape only. How strongly how central a vowel sits deepens the cap. Keep it low.")]
		[SerializeField, Range(0f, 2f)] internal float _reductionGradedCentralWeight = 0.0f;



		[Tooltip("Keeps a reduced vowel from dropping below the resting base pose, so it settles at the base " +
		         "pose rather than under it. Off, the cap can pull the shape below it.")]
		[SerializeField] internal bool _reductionRespectBasePose = false;











		[Tooltip("Controls how fully the mouth reaches each shape. Casual speech doesn't hit full articulation, " +
		         "only emphatic or shouted speech pushes all the way.\n\nWithout it, every syllable arrives " +
		         "fully formed and the face reads as hyperactive.")]
		[SerializeField] internal bool _useEffortScaling = true;

		[Tooltip("What sets the effort level.\n\nManual: a fixed slider value.\nClip Loudness: the whole clip's " +
		         "average, set once.\nLocal Loudness: the average around the playhead. Small swing.\nLoudness / " +
		         "Pitch / HF Deviation: how much each stands out locally. These swing more.\nSpeech Rate: how " +
		         "fast the speaking is right now.\nHF Deviation (Per Class): crispness against each phoneme's " +
		         "own kind, so it carries how it was said rather than what it is. Needs fuller cue data, and " +
		         "falls back to plain HF Deviation without it.\nDuration Deviation: how much longer or shorter " +
		         "the vowels are held than the rest of the line.")]
		[SerializeField] internal EffortSource _effortSource = EffortSource.HfClassDeviation;


		[Tooltip("Let the resonant consonants feed the effort reading.\n\nOff, effort is measured from the " +
		         "vowels and the noisy consonants alone. Needs cue data baked with their readings.")]
		[SerializeField] internal bool _effortReadsSonorants = true;

		[Tooltip("A fixed effort level, scaling how fully every shape forms. 1 forms every shape " +
		         "fully.\n\nLower: lazy, and at the bottom of the range the mouth barely moves. A little below " +
		         "1 is casual conversation.\nHigher: emphatic or shouted, and past 1 over-articulated, beyond " +
		         "the neutral shape.")]
		[SerializeField, Range(0.3f, 2f)] internal float _manualEffort = 0.75f;

		[Tooltip("The effort level for the most casual stretches of a line. Effort rises from here up to the " +
		         "Effort Ceiling as the delivery grows more emphatic.\n\nLower: casual stretches move the mouth " +
		         "noticeably less, and the contrast between casual and emphatic delivery is wide.\nHigher: " +
		         "casual stretches stay closer to fully formed, with less contrast.")]
		[SerializeField, Range(0.3f, 0.9f)] internal float _baseEffort = 0.85f;

		[Tooltip("How wide a window the local effort is averaged over.\n\n" +
		         "Narrower: effort tracks word-by-word changes.\n" +
		         "Wider: a slowly-varying effort that tracks the whole sentence. The middle of the range is " +
		         "roughly one phrase.")]
		[SerializeField, Range(200f, 2000f)] internal float _effortWindowMs = 300f;

		[Tooltip("The effort ceiling for the most emphatic passages. Effort runs from Base Effort on the most " +
		         "casual stretches up to this on the most emphatic. At 1 effort only ever eases off and never " +
		         "exceeds the full shapes.\n\nHigher: emphatic passages over-articulate, pushing past the " +
		         "neutral shape.")]
		[SerializeField, Range(1f, 2f)] internal float _effortMax = 1.25f;



		[Tooltip("Whether effort listens to one signal or blends several.\n\nSingle Source: the one chosen in " +
		         "Effort Source decides.\nBlend: several are read together, each with its own say, which is " +
		         "steadier.")]
		[SerializeField] internal EffortBlendMode _effortBlendMode = EffortBlendMode.Blend;



		[Tooltip("How much the sheer loudness of the delivery counts toward effort. 0 ignores loudness " +
		         "entirely.")]
		[SerializeField, Range(0f, 2f)] internal float _effortLoudnessWeight;



		[Tooltip("How much the pitch of the delivery counts toward effort. 0 ignores pitch entirely.")]
		[SerializeField, Range(0f, 2f)] internal float _effortPitchWeight = 0.5f;



		[Tooltip("How much the brightness of the consonants counts toward effort. 0 ignores brightness " +
		         "entirely.")]
		[SerializeField, Range(0f, 2f)] internal float _effortSpectralWeight = 1f;




		[Tooltip("How much the pace of the delivery counts toward effort. 0 ignores pace entirely.")]
		[SerializeField, Range(0f, 2f)] internal float _effortRateWeight;




		[Tooltip("How much the length of the vowels counts toward effort. 0 ignores vowel length " +
		         "entirely.\n\nPace covers the same ground from the other direction, so raising both can end up " +
		         "counting tempo twice.")]
		[SerializeField, Range(0f, 2f)] internal float _effortDurationWeight = 1f;





		[Tooltip("Smooths the final mouth movement so it doesn't jump frame to frame during fast " +
		         "transitions.\n\n" +
		         "Off: no smoothing, the raw movement goes straight out.\n" +
		         "Rate Limiter: caps how much a shape can change per frame. No lag when held, so crisp holds " +
		         "stay crisp, it only kicks in on rapid changes.\n" +
		         "Smoother: smooths everything evenly, stronger but adds a little lag on holds.")]
		[SerializeField] internal OutputSmoothingMethod _outputSmoothingMethod = OutputSmoothingMethod.RateLimiter;

		[Tooltip("Whether one smoothing setting covers everything, or the heavier and the quicker movements " +
		         "get their own.\n\n" +
		         "Uniform: one setting for every shape.\n" +
		         "Split: a primary rate for the heavier, slower movements and a secondary rate for the " +
		         "quicker ones.")]
		[SerializeField] internal OutputSmoothingMode _outputSmoothingMode = OutputSmoothingMode.Split;



		[Tooltip("How finely the split settling speed follows each phoneme.\n\nDominant Cue: one speed per " +
		         "frame, from the strongest phoneme.\nPer Shape Dominant: each shape follows its strongest " +
		         "phoneme.\nPer Shape Weighted: each shape follows a blend of the phonemes touching it.")]
		[SerializeField] internal OutputSmoothingLeanGranularity _outputSmoothingLeanGranularity = OutputSmoothingLeanGranularity.PerShapeWeighted;







		[Tooltip("How fast a shape is allowed to change. It only kicks in on rapid changes, with no lag when " +
		         "held.\n\n" +
		         "Lower: a gentle, heavier mouth.\n" +
		         "Higher: a light touch, only the sharpest jumps eased. The middle of the range is the natural " +
		         "setting.")]
		[SerializeField, Range(100f, 1500f)] internal float _outputSmoothingRate = 500f;

		[Tooltip("The smoothing rate for the heavier, slower movements.\n\nLower: a heavy drag that looks more " +
		         "sluggish and natural.\nHigher: responsive. The middle of the range is the natural setting.")]
		[SerializeField, Range(40f, 1500f)] internal float _outputSmoothingPrimaryRate = 150f;

		[Tooltip("The smoothing rate for the quicker movements.\n\nLower: a heavy drag.\nHigher: snappy. The " +
		         "middle of the range is the natural setting.")]
		[SerializeField, Range(40f, 1500f)] internal float _outputSmoothingSecondaryRate = 300f;



		[Tooltip("How fast the smoothing tracks the mouth.\n\n" +
		         "Lower: gentle, catching the bigger jumps as well as the small ones.\n" +
		         "Higher: a light touch, only the sharpest spikes. The middle of the range smooths the fine " +
		         "jitter and little else.")]
		[SerializeField, Range(3f, 150f)] internal float _outputSmoothingEMASpeed = 12f;

		[Tooltip("The smoothing speed for the heavier, slower movements.\n\nLower: very smooth, with a heavy " +
		         "lag that looks natural.\nHigher: responsive. The middle of the range is the natural setting.")]
		[SerializeField, Range(1f, 150f)] internal float _outputSmoothingEMAPrimarySpeed = 8f;

		[Tooltip("The smoothing speed for the quicker movements.\n\nLower: very smooth.\nHigher: snappy. The " +
		         "middle of the range is the natural setting.")]
		[SerializeField, Range(1f, 150f)] internal float _outputSmoothingEMASecondarySpeed = 12f;



		[Tooltip("Adds a light final smoothing pass on top of the rate limiter.\n\n" +
		         "The rate limiter handles the big jumps and keeps holds crisp, then this rounds off the " +
		         "leftover small jitter. Off leaves the rate limiter on its own.")]
		[SerializeField] internal bool _outputSmoothingPolish = true;

		[Tooltip("How the polish speed is applied, independent of the main smoother's mode.\n\n" +
		         "Uniform: one polish speed for every shape.\n" +
		         "Split: separate speeds for the heavier and the quicker movements.")]
		[SerializeField] internal OutputSmoothingMode _outputSmoothingPolishMode = OutputSmoothingMode.Split;

		[Tooltip("The polish speed, in Uniform mode. Keep it high, since this is a final touch rather than the " +
		         "main smoother.\n\n" +
		         "Lower: a noticeable rounding of the corners.\n" +
		         "Higher: barely there.")]
		[SerializeField, Range(10f, 150f)] internal float _outputSmoothingPolishSpeed = 60f;

		[Tooltip("The polish speed for the heavier movements, in Split mode.\n\n" +
		         "Keep it below the secondary speed so the slower movements round off a touch more.")]
		[SerializeField, Range(10f, 150f)] internal float _outputSmoothingPolishPrimarySpeed = 60f;

		[Tooltip("The polish speed for the quicker movements, in Split mode.\n\n" +
		         "Keep it above the primary speed so the snappy movements stay barely touched.")]
		[SerializeField, Range(10f, 150f)] internal float _outputSmoothingPolishSecondarySpeed = 80f;



		public bool HasSmoothing => _outputSmoothingMethod != OutputSmoothingMethod.Off;

		/// <summary>
		/// Returns the Output Smoothing Method: off, the Rate Limiter, or the Smoother.
		/// </summary>
		public OutputSmoothingMethod GetMethod() => _outputSmoothingMethod;
		Solve.OutputSmoothingMethod IOutputBufferSettings.GetMethod() => (Solve.OutputSmoothingMethod)_outputSmoothingMethod;

		/// <summary>
		/// Returns the output smoothing max rate (units/sec) for Rate Limiter mode.
		/// </summary>
		public float GetRate(FaceRegion region)
			=> SpeechSettingsFormulas.ByRegion((Solve.OutputSmoothingMode)_outputSmoothingMode, region,
				_outputSmoothingRate, _outputSmoothingPrimaryRate, _outputSmoothingSecondaryRate);

		/// <summary>
		/// Returns the Smoother's speed in hertz for one region of the face.
		/// </summary>
		/// <param name="region">The region of the face to read the speed for.</param>
		/// <returns>
		/// Smoother Speed when the Output Smoothing Mode is Uniform. When it is Split, Smoother Primary Speed for
		/// the lower face and Smoother Secondary Speed for the rest.
		/// </returns>
		public float GetEMASpeed(FaceRegion region)
			=> SpeechSettingsFormulas.ByRegion((Solve.OutputSmoothingMode)_outputSmoothingMode, region,
				_outputSmoothingEMASpeed, _outputSmoothingEMAPrimarySpeed, _outputSmoothingEMASecondarySpeed);

		/// <summary>True when Smoother Polish is on, the light final smoothing on top of the Rate Limiter.</summary>
		public bool PolishEnabled => _outputSmoothingPolish;

		/// <summary>
		/// Returns the Smoother Polish speed in hertz for one region of the face.
		/// </summary>
		/// <param name="region">The region of the face to read the speed for.</param>
		/// <returns>
		/// The polish's single speed when its Polish Mode is Uniform. When it is Split, the primary speed for the
		/// lower face and the secondary speed for the rest. The polish has its own mode, apart from the main
		/// smoothing's.
		/// </returns>
		public float GetPolishSpeed(FaceRegion region)
			=> SpeechSettingsFormulas.ByRegion((Solve.OutputSmoothingMode)_outputSmoothingPolishMode, region,
				_outputSmoothingPolishSpeed, _outputSmoothingPolishPrimarySpeed, _outputSmoothingPolishSecondarySpeed);

		/// <summary>
		/// Returns the Smoother Polish speed for a shape that sits part of the way between its secondary and
		/// primary speeds.
		/// </summary>
		/// <param name="lean">0 for the secondary speed, 1 for the primary speed, and in between for a mix.</param>
		/// <returns>The mixed speed in hertz, or the single speed whatever the lean when the Polish Mode is Uniform.</returns>
		public float GetBlendedPolishSpeed(float lean)
			=> SpeechSettingsFormulas.Blended((Solve.OutputSmoothingMode)_outputSmoothingPolishMode, lean,
				_outputSmoothingPolishSpeed, _outputSmoothingPolishPrimarySpeed, _outputSmoothingPolishSecondarySpeed);

		/// <summary>Rate-limiter rate blended between the secondary and primary rates by the lean.</summary>
		public float GetBlendedRate(float lean)
			=> SpeechSettingsFormulas.Blended((Solve.OutputSmoothingMode)_outputSmoothingMode, lean,
				_outputSmoothingRate, _outputSmoothingPrimaryRate, _outputSmoothingSecondaryRate);

		/// <summary>
		/// Returns the Smoother's speed for a shape that sits part of the way between Smoother Secondary Speed and
		/// Smoother Primary Speed.
		/// </summary>
		/// <param name="lean">0 for the secondary speed, 1 for the primary speed, and in between for a mix.</param>
		/// <returns>The mixed speed in hertz, or Smoother Speed whatever the lean when the Output Smoothing Mode is Uniform.</returns>
		public float GetBlendedEMASpeed(float lean)
			=> SpeechSettingsFormulas.Blended((Solve.OutputSmoothingMode)_outputSmoothingMode, lean,
				_outputSmoothingEMASpeed, _outputSmoothingEMAPrimarySpeed, _outputSmoothingEMASecondarySpeed);



		/// <inheritdoc cref="IOrganicVariationSettings.OrganicVariationTimeMode"/>
		public OrganicVariationTimeMode OrganicVariationTimeMode => _organicVariationTimeMode;

		/// <inheritdoc cref="IOrganicVariationSettings.ResolveOrganicVariationRate(float)"/>
		public float ResolveOrganicVariationRate(float absoluteRate)
			=> SpeechSettingsFormulas.OrganicVariationRate((Solve.OrganicVariationTimeMode)_organicVariationTimeMode,
				HasSmoothing, _organicVariationRelativeRatio, (Solve.OutputSmoothingMethod)_outputSmoothingMethod,
				(Solve.OutputSmoothingMode)_outputSmoothingMode,
				_outputSmoothingEMASpeed, _outputSmoothingEMAPrimarySpeed,
				_outputSmoothingRate, _outputSmoothingPrimaryRate, absoluteRate);



		internal float ResolveOrganicVariationGlobalRate(float absoluteRate)
			=> SpeechSettingsFormulas.OrganicVariationGlobalRate((Solve.OrganicVariationTimeMode)_organicVariationTimeMode,
				HasSmoothing, _organicVariationRelativeRatio, (Solve.OutputSmoothingMethod)_outputSmoothingMethod,
				(Solve.OutputSmoothingMode)_outputSmoothingMode,
				_outputSmoothingEMASpeed, _outputSmoothingEMAPrimarySpeed, _outputSmoothingEMASecondarySpeed,
				_outputSmoothingRate, _outputSmoothingPrimaryRate, _outputSmoothingSecondaryRate, absoluteRate);





		[Tooltip("How a chunk of live audio is reduced to a single loudness value before scaling and " +
		         "smoothing.\n\nRMS: the standard average, and the safe choice.\nPeak / Mean: alternatives, for " +
		         "comparison.\n\nUsed only when Loudness Source is Live Amplitude or Hybrid.")]
		[SerializeField] internal AmplitudeExtractionMode _audioExtractionMode = AmplitudeExtractionMode.Rms;

		[Tooltip("How the voice's loudness becomes movement.\n\n" +
		         "Logarithmic: follows how we actually hear loudness across the range of speech, " +
		         "and the safe choice.\n" +
		         "Linear: simpler, better for already-levelled or distant-mic audio.\n\n" +
		         "Used only when Loudness Source is Live Amplitude or Hybrid.")]
		[SerializeField] internal AmplitudeScalingMode _audioScalingMode = AmplitudeScalingMode.Logarithmic;

		[Tooltip("On the Linear scale, the loudness at or below which audio reads as silence. It follows the character's Voice Level.")]
		[SerializeField, Range(0f, 1f)] internal float _audioLowCutoff = 0.005f;

		[Tooltip("On the Linear scale, the loudness at or above which audio reads as full. It follows the character's Voice Level.")]
		[SerializeField, Range(0f, 1f)] internal float _audioHighCutoff = 0.072f;

		[Tooltip("On the Logarithmic scale, the quiet end. Below this reads as silence. It follows the character's Voice Level.")]
		[SerializeField] internal float _audioLogMin = -4f;

		[Tooltip("On the Logarithmic scale, the loud end. Above this reads as full. It follows the character's Voice Level.")]
		[SerializeField] internal float _audioLogMax = 0f;

		[Tooltip("How quickly the live loudness falls back down after a peak.\n\n" +
		         "Lower: snappy.\n" +
		         "Higher: a slower, heavier release.")]
		[SerializeField, Range(0f, 0.95f)] internal float _audioSmoothingFactor = 0.5f;

		[Tooltip("How quickly the live loudness rises toward a peak, relative to how it falls.\n\n" +
		         "Lower: it rises fast and falls slow, a lively, responsive feel.\n" +
		         "Higher: the rise and the fall are more alike.")]
		[SerializeField, Range(0.05f, 1f)] internal float _audioAttackRatio = 0.3f;




		public bool ApplyScaling => true;
		public bool ApplySmoothing => true;
		AmplitudeScalingMode IAmplitudeAnalysisSettings.ScalingMode => _audioScalingMode;
		float IAmplitudeAnalysisSettings.LowCutoff => _audioLowCutoff;
		float IAmplitudeAnalysisSettings.HighCutoff => _audioHighCutoff;
		float IAmplitudeAnalysisSettings.LogMin => _audioLogMin;
		float IAmplitudeAnalysisSettings.LogMax => _audioLogMax;
		float IAmplitudeAnalysisSettings.SmoothingFactor => _audioSmoothingFactor;
		float IAmplitudeAnalysisSettings.AttackRatio => _audioAttackRatio;
		AmplitudeExtractionMode IAmplitudeAnalysisSettings.ExtractionMode => _audioExtractionMode;
	}
}
