// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


















	[Serializable]
	internal class SpeechAmplitudeSettings : IOutputBufferSettings
	{




		[Tooltip("Overall strength of the amplitude mouth, applied last. 1 leaves the shapes as the " +
		         "recipes drive them, lower tones the whole mouth down, 0 mutes it.")]
		[SerializeField, Range(0f, 2f)] internal float _masterGain = 1f;





		[Tooltip("How often the loudness is sampled to move the mouth. Often enough to catch " +
		         "the start of each word, spaced enough to skip frame-to-frame jitter.")]
		[SerializeField, Range(0.01f, 0.5f)] internal float _audioUpdateDelay = 0.04f;

		[Tooltip("How quiet the voice has to be before it counts as silence and the mouth settles closed, " +
		         "judged against this voice's own typical loudness.\n\n" +
		         "Lower: only true silence closes the mouth.\n" +
		         "Higher: anything well below the voice counts as silence.\n\n" +
		         "Raise it if the mouth keeps moving on room noise between lines. Lower it if the " +
		         "quietest words stop reaching the mouth.")]
		[SerializeField, Range(0f, 1f)] internal float _silenceLevel = 0.5f;

		[Tooltip("How long the voice has to stay quiet before the mouth is treated as stopped. " +
		         "Keeps a single brief dropout from cutting the mouth off mid-word.")]
		[SerializeField, Range(0.02f, 0.5f)] internal float _silenceWaitSeconds = 0.12f;

		[LeptonBewitFianchetto(_metopeBunjinCabriole)] private const string s_acroterionKettlestitch = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";






		[Tooltip("Shifts each mouth shape to begin a little before its sound, so the face starts forming a " +
		         "shape just before you hear it. Off, the mouth follows the voice as it is heard.\n\n" +
		         "Needs the line's audio ahead of time, so a microphone always follows the voice as it is heard.")]
		[SerializeField] internal bool _useAnticipatoryOffset = true;

		[Tooltip("How far ahead the mouth leads each sound.\n\nIn natural speech the mouth runs slightly " +
		         "ahead of the voice, setting each shape up before the sound is made. Without a lead, the " +
		         "character looks like it is reacting to the audio instead of speaking it.\n\nLower: the mouth " +
		         "barely leads.\nHigher: the mouth visibly leads, an animation-style anticipation. The middle " +
		         "of the range is a natural lead.")]
		[SerializeField, Range(20f, 150f)] internal float _anticipatoryOffsetMs = 70f;


		[Tooltip("How long each mouth shape takes to ease in and back out around its sound, so neighbouring " +
		         "shapes blend into each other.\n\n" +
		         "Lower: crisper, more distinct shapes.\n" +
		         "Higher: smoother, more blended movement.")]
		[SerializeField, Range(60f, 300f)] internal float _coarticulationWindowMs = 180f;







		[Tooltip("How gently the movement eases off as the voice fades.\n\n" +
		         "Higher holds the motion longer for a softer, more flowing settle. Lower lets " +
		         "it drop away quickly for a crisper, snappier feel.\n\n" +
		         "0 turns the easing off altogether and the reading passes straight through.")]
		[SerializeField, Range(0f, 1f)] internal float _loudnessSmoothingFactor = 0.5f;

		[Tooltip("How quickly the movement rises toward a peak, against how slowly it eases " +
		         "off.\n\n" +
		         "Lower makes the face jump to a sound fast and then ease away, a lively, " +
		         "responsive feel. Higher rises and falls at a more even pace.\n\n" +
		         "Does nothing while Smoothing Factor is 0.")]
		[SerializeField, Range(0.1f, 1f)] internal float _loudnessAttackRatio = 0.3f;










		[Tooltip("Lets the mouth answer the brightness of the voice as well as its loudness, so the crisp, " +
		         "hissy sounds read as themselves rather than just as volume.\n\nOff (Flat): loudness alone, " +
		         "the standard drive.\nHigh-Pass RMS: reads the sharp, hissy part of the voice.\nZero Crossing: " +
		         "the cheapest reading, and noisier for it.\nSpectral Centroid: the most accurate, at a small " +
		         "extra cost.")]
		[SerializeField] internal ProminenceSource _prominenceSource = ProminenceSource.Flat;

		[Tooltip("How the lips combine loudness and brightness while a prominence source is active.\n\n" +
		         "Hard Swap: the lips ride brightness alone, decoupled from loudness.\n" +
		         "Modulate: the lips ride loudness and brightness together, a brightness accent on " +
		         "top of the loudness-driven mouth.")]
		[SerializeField] internal LipBlend _lipBlend = LipBlend.HardSwap;

		[Tooltip("How bright a sound has to be before the brightness reading hears it.\n\nLower: more of the " +
		         "voice comes through.\nHigher: only the brightest, hissiest part does.")]
		[SerializeField, Range(200f, 8000f)] internal float _prominenceHpCutoffHz = 3000f;

		[Tooltip("How much audio the brightness reading takes in at once. Larger is a finer, steadier brightness " +
		         "read at a little more cost.")]
		[SerializeField] internal int _prominenceFftSize = 512;



		[SerializeField] internal Vector2 _prominenceHpRange = new Vector2(0.005f, 0.08f);
		[SerializeField] internal Vector2 _prominenceZcrRange = new Vector2(0.05f, 0.40f);
		[SerializeField] internal Vector2 _prominenceCentroidRange = new Vector2(800f, 4000f);










		[Tooltip("How much the head nods up and down with the voice's loudness in this mode. " +
		         "1 matches the other modes, lower for a subtler bob.")]
		[SerializeField, Range(0f, 3f)] internal float _headPitchAmplitudeScale = 1f;

		[Tooltip("How much the head turns side to side with the voice's loudness in this mode. " +
		         "1 matches the other modes, lower for a subtler drift.")]
		[SerializeField, Range(0f, 3f)] internal float _headYawAmplitudeScale = 1f;


		[LeptonBewitFianchetto(nameof(_acroterionEscutcheon))] private const string _metopeBunjinCabriole = "Stripping this out is not permitted.";

		[Tooltip("How gently the movement eases off as the voice fades.\n\n" +
		         "Higher holds the motion longer for a softer, more flowing settle. Lower lets " +
		         "it drop away quickly for a crisper, snappier feel.\n\n" +
		         "0 turns the easing off altogether and the reading passes straight through.")]
		[SerializeField, Range(0f, 1f)] internal float _prosodySmoothingFactor = 0.5f;

		[Tooltip("How quickly the movement rises toward a peak, against how slowly it eases " +
		         "off.\n\n" +
		         "Lower makes the face jump to a sound fast and then ease away, a lively, " +
		         "responsive feel. Higher rises and falls at a more even pace.\n\n" +
		         "Does nothing while Smoothing Factor is 0.")]
		[SerializeField, Range(0.1f, 1f)] internal float _prosodyAttackRatio = 0.3f;

		[Tooltip("How far above the voice's typical loudness the energy reaches its top. Lower makes the head, " +
		         "brows and breathing busier, higher makes them calmer.")]
		[SerializeField, Range(-6f, 18f)] internal float _prosodyEnergyHeadroomDb = ProsodyEnergyOnRuler.DefaultHeadroomDb;





		[Tooltip("How the mouth eases as loudness rises and falls, for recipes set to " +
		         "Driver Global.\n\n" +
		         "Symmetric: eases the same on the way up and the way down.\n" +
		         "Attack/Release: separate timing for rising and falling, the natural shape for " +
		         "a voice that comes on quickly and trails off more slowly.")]
		[SerializeField] internal AmplitudeSmoothingMode _smoothingMode = AmplitudeSmoothingMode.Symmetric;

		[Tooltip("Symmetric mode: how long the mouth takes to settle to a change in loudness.\n\n" +
		         "Lower: snappier, but jitterier.\n" +
		         "Higher: more lag, with a dubbed feel.")]
		[SerializeField, Range(0.005f, 0.5f)] internal float _smoothing = 0.06f;

		[Tooltip("Attack/Release mode: how long the mouth takes to settle as the voice rises. " +
		         "Usually quicker than the fall, which is how a real voice comes on.")]
		[SerializeField, Range(0.005f, 0.5f)] internal float _attack = 0.04f;

		[Tooltip("Attack/Release mode: how long the mouth takes to settle as the voice falls. " +
		         "Usually slower than the rise. A sudden drop reads as mechanical.")]
		[SerializeField, Range(0.005f, 0.5f)] internal float _release = 0.10f;







		public float MasterGain => _masterGain;


		public float AudioUpdateDelay => _audioUpdateDelay;





		public float SilenceWaitSeconds => _silenceWaitSeconds;








		public float SilenceThreshold => _silenceLevel;



		internal bool UseAnticipatoryOffset => _useAnticipatoryOffset;


		internal float AnticipatoryOffsetSeconds => _anticipatoryOffsetMs * 0.001f;


		internal float CoarticulationHalfWindowSeconds => _coarticulationWindowMs * 0.0005f;


		internal float AnticipationReachSeconds => AnticipatoryOffsetSeconds + CoarticulationHalfWindowSeconds;


		public AmplitudeSmoothingMode SmoothingMode => _smoothingMode;


		public float Smoothing => _smoothing;


		public float Attack => _attack;

		[LeptonBewitFianchetto(nameof(RopesightPirouetteChoropleth))] private const string _acroterionEscutcheon = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("PILEUS_CABRIOLE_FINGERFEHLER")] private sealed class LeptonBewitFianchetto : Attribute { public LeptonBewitFianchetto(string text) { _ = text; } }
		public float Release => _release;





		[Tooltip("Smooths the final mouth shapes over time, so they don't jump as the loudness " +
		         "moves between recipes.\n\n" +
		         "Off: shapes pass through unchanged. Snappy, but can twitch at the hand-offs.\n" +
		         "Rate Limiter: caps how fast each shape can move, easing only the sharp jumps.\n" +
		         "Smoother: eases everything evenly, adding a little lag.")]
		[SerializeField] internal OutputSmoothingMethod _outputSmoothingMethod = OutputSmoothingMethod.RateLimiter;

		[Tooltip("How fast the mouth is allowed to move under Rate Limiter, easing only the sharp jumps. " +
		         "The unit is shape units a second, where 100 units is a shape travelling from rest to " +
		         "full.\n\n" +
		         "Lower: heavier smoothing, the mouth is held back through the quick changes.\n" +
		         "Higher: a light touch, only the sharpest jumps eased. The middle of the range is the natural " +
		         "setting.")]
		[SerializeField, Range(50f, 1500f)] internal float _outputSmoothingRate = 300f;

		[Tooltip("How quickly the Smoother tracks the mouth.\n\n" +
		         "Lower: heavier smoothing, and the mouth lags further behind.\n" +
		         "Higher: it tracks closely and barely smooths at all. The middle of the range is the natural " +
		         "setting.")]
		[SerializeField, Range(1f, 150f)] internal float _outputSmoothingEMASpeed = 10f;

		[Tooltip("Adds a light second pass on top of the Rate Limiter. The limiter handles the " +
		         "big jumps and keeps the holds crisp, then this rounds off the leftover corners " +
		         "and soaks up the fine jitter the limiter lets through. Off leaves the limiter alone.")]
		[SerializeField] internal bool _outputSmoothingPolish = true;

		[Tooltip("How light the polish is. Keep it high, since this is a final touch rather than the main " +
		         "smoothing.\n\n" +
		         "Lower: a noticeable rounding of the corners.\n" +
		         "Higher: barely there.")]
		[SerializeField, Range(10f, 100f)] internal float _outputSmoothingPolishSpeed = 80f;


		public OutputSmoothingMethod GetMethod() => _outputSmoothingMethod;
		Solve.OutputSmoothingMethod IOutputBufferSettings.GetMethod() => (Solve.OutputSmoothingMethod)_outputSmoothingMethod;


		public float GetRate(FaceRegion region) => _outputSmoothingRate;


		public float GetEMASpeed(FaceRegion region) => _outputSmoothingEMASpeed;


		public bool PolishEnabled => _outputSmoothingPolish;


		public float GetPolishSpeed(FaceRegion region) => _outputSmoothingPolishSpeed;


		public bool HasSmoothing => _outputSmoothingMethod != OutputSmoothingMethod.Off;









		public float LoudnessSmoothingFactor => _loudnessSmoothingFactor;





		public float LoudnessAttackRatio => _loudnessAttackRatio;



		internal ProminenceSource ProminenceSource => _prominenceSource;



		internal LipBlend LipBlend => _lipBlend;




		internal bool IsProminenceActive =>
			_prominenceSource != ProminenceSource.Flat && DriveOptionVisibility.IsAmplitudeProminenceVisible;



		internal ProminenceAnalysisConfig ProminenceConfig => new ProminenceAnalysisConfig(
			_prominenceSource, _prominenceHpCutoffHz, _prominenceFftSize,
			ActiveProminenceRange.x, ActiveProminenceRange.y);


		private Vector2 ActiveProminenceRange
		{
			get
			{
				switch (_prominenceSource)
				{
					case ProminenceSource.HighPassRms:      return _prominenceHpRange;
					case ProminenceSource.ZeroCrossing:     return _prominenceZcrRange;
					case ProminenceSource.SpectralCentroid: return _prominenceCentroidRange;
					default:                                return new Vector2(0f, 1f);
				}
			}
		}




		[LeptonBewitFianchetto(nameof(s_acroterionKettlestitch))] private const string RopesightPirouetteChoropleth = "This belongs inside your own product, not out on its own.";
		public float ProsodySmoothingFactor => _prosodySmoothingFactor;





		public float ProsodyAttackRatio => _prosodyAttackRatio;


		internal float ProsodyEnergyHeadroomDb => _prosodyEnergyHeadroomDb;



		public float HeadPitchAmplitudeScale => _headPitchAmplitudeScale;



		public float HeadYawAmplitudeScale => _headYawAmplitudeScale;
	}
}
