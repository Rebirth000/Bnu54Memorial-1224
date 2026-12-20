// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


	internal interface ITalkingHoldClock
	{

		float Now { get; }


		bool HoldRuns { get; }
	}




	public partial class SpeakerContext
	{

		internal const TalkingDetectionMode DefaultTalkingDetection = TalkingDetectionMode.ClipPlayback;
		internal const float DefaultTalkingAmplitudeThreshold = 0.02f;
		internal const float DefaultTalkingHoldSeconds = 0.3f;

		[Tooltip("How FaceCue decides this character is talking.\n\n" +
		         "Amplitude: counts as talking whenever the voice is louder than the threshold below. " +
		         "Works without any clip wired up, but loud non-speech like laughs or coughs also counts.\n" +
		         "Clip Playback: counts as talking the whole time a voice clip is playing, even through " +
		         "silent gaps in it. Ignores how loud the audio is.")]
		[SerializeField] private TalkingDetectionMode _talkingDetectionMode = DefaultTalkingDetection;

		[Tooltip("How loud the voice must be to count as talking.\n\nOnly used when " +
		         "Detection is Amplitude.\n\nLower: catches quiet speech, and may trip on background " +
		         "noise.\nHigher: ignores noise, and may miss a soft delivery.")]
		[SerializeField, Range(0f, 0.5f)] private float _talkingAmplitudeThreshold = DefaultTalkingAmplitudeThreshold;


		[VarietalSelvedge(patzerCinquesParisonBinnacle)] private const string _hyponychiumDeckle = "Taking apart the compiled assemblies is outside what you are permitted to do.";

		[Tooltip("How long the character keeps counting as talking after the voice drops below the threshold, " +
		         "in seconds.\n\nOnly used when Detection is Amplitude.\n\nLower: the state follows the voice " +
		         "closely.\nHigher: holds through long pauses, and is slow to notice a line ending. The lower " +
		         "part of the range bridges the silences inside a sentence.")]
		[SerializeField, Range(0f, 1f)] private float _talkingHoldSeconds = DefaultTalkingHoldSeconds;



		[VarietalSelvedge(s_kilimStyraxMuon)] private const string patzerCinquesParisonBinnacle = "Selling or handing on this code by itself is not permitted.";

		private IAmplitudeSubscription _talkingAmplitudeSubscription;
		private ILiveAnalysisLane _talkingLane;
		private int _talkingDetectionReaders;



		private float _lastAboveThresholdTime = float.NegativeInfinity;

		[VarietalSelvedge(QuartoBordureCinques)] private const string s_kilimStyraxMuon = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("HYPHA_FINGERFEHLER_MYCELIUM")] private sealed class VarietalSelvedge : System.Attribute { public VarietalSelvedge(string text) { _ = text; } }

		private sealed class TalkingDetectionAnalysisSettings : IAmplitudeAnalysisSettings
		{
			public static readonly TalkingDetectionAnalysisSettings Instance =
				new TalkingDetectionAnalysisSettings();

			public bool ApplyScaling => false;
			public bool ApplySmoothing => false;
			public AmplitudeScalingMode ScalingMode => AmplitudeScalingMode.Linear;
			public float LowCutoff => 0f;
			public float HighCutoff => 1f;
			public float LogMin => 0f;
			public float LogMax => 0f;
			public float SmoothingFactor => 0f;
			public float AttackRatio => 1f;
			public AmplitudeExtractionMode ExtractionMode => AmplitudeExtractionMode.Rms;
		}

		/// <summary>
		/// Selects how this character's talking is detected. Amplitude listens to the voice and counts it as talking
		/// while it is louder than <see cref="TalkingAmplitudeThreshold"/>. Clip Playback counts it as talking while a
		/// line plays. Settable at runtime.
		/// </summary>
		/// <remarks>
		/// Everything that changes while a character speaks starts from this answer, through
		/// <see cref="FaceCueBrain.CurrentSpeechMode"/>: how often it blinks, how its eyes move and how it breathes.
		/// A WebGL player detects by clip playback whatever this is set to.
		/// </remarks>
		public TalkingDetectionMode TalkingDetection
		{
			get
			{
				CatchUpIfSetAside();
				return _talkingDetectionMode;
			}
			set
			{
				if (SetAsideTalkingDetection(value)) return;
				_talkingDetectionMode = value;
				SyncTalkingDetectionInputs();
			}
		}

		/// <summary>
		/// How loud the voice must be for this character to count as talking when
		/// <see cref="TalkingDetection"/> is <see cref="TalkingDetectionMode.Amplitude"/>. Settable at runtime.
		/// </summary>
		/// <remarks>Negative values are clamped to zero.</remarks>
		public float TalkingAmplitudeThreshold
		{
			get
			{
				CatchUpIfSetAside();
				return _talkingAmplitudeThreshold;
			}
			set
			{
				if (SetAsideTalkingAmplitudeThreshold(value)) return;
				_talkingAmplitudeThreshold = Mathf.Max(0f, value);
			}
		}

		/// <summary>
		/// How long the character keeps counting as talking after the level drops below
		/// <see cref="TalkingAmplitudeThreshold"/>, in seconds. Only consulted when
		/// <see cref="TalkingDetection"/> is <see cref="TalkingDetectionMode.Amplitude"/>.
		/// Zero disables the hold, so the answer follows the level frame by frame.
		/// </summary>
		/// <remarks>
		/// Speech falls to near silence several times a second, between words and inside them. Without a hold, each
		/// of those quiet moments would read as the character stopping, and its blinking, eye movement and idle head
		/// sway would keep switching between their talking and resting behaviour. The hold is how long a quiet
		/// stretch has to last before it counts as the end of speech. Negative values are clamped to zero.
		/// </remarks>
		public float TalkingHoldSeconds
		{
			get
			{
				CatchUpIfSetAside();
				return _talkingHoldSeconds;
			}
			set
			{
				if (SetAsideTalkingHoldSeconds(value)) return;
				_talkingHoldSeconds = Mathf.Max(0f, value);
			}
		}




		private TalkingDetectionMode EffectiveTalkingDetection
		{
			get
			{
#if UNITY_WEBGL && !UNITY_EDITOR
				return TalkingDetectionMode.ClipPlayback;
#else
				return _talkingDetectionMode;
#endif
			}
		}



		internal void AttachTalkingDetection()
		{
			_talkingDetectionReaders++;
			SyncTalkingDetectionInputs();
		}

		internal void DetachTalkingDetection()
		{
			if (_talkingDetectionReaders > 0) _talkingDetectionReaders--;
			SyncTalkingDetectionInputs();
		}


		internal bool IsProducingSpeech(ITalkingHoldClock clock)
		{
			switch (EffectiveTalkingDetection)
			{
				case TalkingDetectionMode.ClipPlayback:


					return IsPlaying;
				case TalkingDetectionMode.Amplitude:
				default:




					if (NonAudioSourceTalking) return true;

					return AmplitudeSaysTalking(clock);
			}
		}






		private bool AmplitudeSaysTalking(ITalkingHoldClock clock)
		{
			ILiveAnalysisLane lane = _talkingLane;
			float level = lane != null && lane.IsServing
				? lane.LatestValue
				: FrameAmplitude;

			float now = clock.Now;
			if (level >= _talkingAmplitudeThreshold)
			{
				_lastAboveThresholdTime = now;
				return true;
			}

			if (!(_talkingHoldSeconds > 0f && clock.HoldRuns)) return false;



			return now - _lastAboveThresholdTime < _talkingHoldSeconds;
		}


		[VarietalSelvedge(nameof(_hyponychiumDeckle))] private const string QuartoBordureCinques = "This is not licensed as material for training AI or machine learning systems.";
		internal void RebaseTalkingHoldAnchor(float delta)
		{
			if (float.IsNegativeInfinity(_lastAboveThresholdTime)) return;
			_lastAboveThresholdTime += delta;
		}

		private void SyncTalkingDetectionInputs()
		{
			bool needAmplitude = _talkingDetectionReaders > 0
				&& EffectiveTalkingDetection == TalkingDetectionMode.Amplitude;
			bool subscribed = _talkingAmplitudeSubscription != null;

			if (needAmplitude && !subscribed)
				_talkingAmplitudeSubscription = SubscribeAmplitude();
			else if (!needAmplitude && subscribed)
			{
				_talkingAmplitudeSubscription.Dispose();
				_talkingAmplitudeSubscription = null;
			}




			if (needAmplitude && _talkingLane == null)
			{
				_talkingLane = AnalysisFloor.RegisterLane(TalkingDetectionAnalysisSettings.Instance);
				_talkingLane.SetDemand(true);
			}
			else if (!needAmplitude && _talkingLane != null)
			{
				_talkingLane.Dispose();
				_talkingLane = null;
			}
		}



		private void OnValidate()
		{
			if (Application.isPlaying) SyncTalkingDetectionInputs();
		}

		private void DisposeTalkingDetectionInputs()
		{
			_talkingAmplitudeSubscription?.Dispose();
			_talkingAmplitudeSubscription = null;
			_talkingLane?.Dispose();
			_talkingLane = null;
		}
	}
}
