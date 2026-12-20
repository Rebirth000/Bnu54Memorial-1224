// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	/// <summary>
	/// Follows what a character says. It watches the character's <see cref="AudioSource"/>, loads each
	/// line's cues when a clip starts, and tells the drivers when a line starts and stops
	/// (<see cref="ClipStarted"/>, <see cref="ClipStopped"/>), along with the audio's time and loudness.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The drivers read each line's cues from here, through <see cref="PhonemeCues"/> and
	/// <see cref="EmotionCues"/>, rather than loading them themselves. It also decides whether the
	/// character is talking, under Talking Detection.
	/// </para>
	/// <para>
	/// Its <c>Update</c> runs before the drivers' (it has an early execution order), and it raises its
	/// events from that <c>Update</c>, on the main thread. A handler on <see cref="ClipStarted"/> therefore
	/// runs before any driver reads the new line.
	/// </para>
	/// </remarks>
	[DefaultExecutionOrder(-100)]
	[HelpURL("https://facecue.net/help/speaker-context")]
	public partial class SpeakerContext : MonoBehaviour, IAudioTimeSource
	{
		[Tooltip("The Audio Source that plays this character's voice. FaceCue watches it to know when " +
		         "a line starts and stops.\n\n" +
		         "Leave it empty to use an Audio Source on the same object.")]
		[SerializeField] private AudioSource _audioSource;

		[SerializeField, HideInInspector] private bool _audioSourceUnconfirmed;

		[Tooltip("A start that every phoneme cue address for this character shares, such as a folder of " +
		         "its own.\n\n" +
		         "The address is this prefix, the clip's name and _phonemes run together, with no file " +
		         "extension. So for a clip addressed Assets/Cues/Speech/hello_phonemes, the prefix is " +
		         "Assets/Cues/Speech/.\n\n" +
		         "Leave it empty when each address is already just the clip's name with _phonemes on the " +
		         "end. That is what you get from the baker's Add To › Addressables, and from Simplify " +
		         "Addressable Names in the Addressables Groups window.")]
		[SerializeField] private string _phonemeCueAddressPrefix = "";

		[Tooltip("A start that every emotion cue address for this character shares, such as a folder of " +
		         "its own.\n\n" +
		         "The address is this prefix, the clip's name and _emotions run together, with no file " +
		         "extension. So for a clip addressed Assets/Cues/Speech/hello_emotions, the prefix is " +
		         "Assets/Cues/Speech/.\n\n" +
		         "Leave it empty when each address is the clip's name with _emotions on the end, which is " +
		         "how the baker's Add To › Addressables names them.")]
		[SerializeField] private string _emotionCueAddressPrefix = "";

		[Tooltip("Addressables only. Keeps loaded cue data in memory instead of releasing it after each " +
		         "line.\n\nWorth turning on when cue data is large and playback stalls reloading it. It costs " +
		         "memory.")]
		[SerializeField] private bool _retainBundleAfterFirstLoad;

		[Tooltip("Loads the cues of the lines your dialogue system says this character will speak next, before " +
		         "they start.\n\n" +
		         "A line that is sure to play, or one of a few the conversation can take, is ready the moment it " +
		         "starts. A line that may only play further down a branch is left alone.")]
		[SerializeField] private bool _preloadNextLines = true;

		[Tooltip("How long the voice line's Audio Source can sit paused before the line counts as over.\n\n" +
		         "While it is paused the face freezes in place, and resuming within this time carries the " +
		         "line on as it was. After it, the line is treated as finished and the face settles out of " +
		         "it, so resuming starts again as a new line.\n\n" +
		         "This is the Audio Source being paused, not the game. Stopping a line, or letting it " +
		         "finish, ends it outright. Counted In sets whether the wait stops while the game is " +
		         "paused.\n\n" +
		         "In a WebGL build, Unity reports a paused Audio Source the same way as a stopped one, so " +
		         "pausing ends the line straight away and resuming starts a new one.")]
		[Min(0f)]
		[SerializeField] private float _pauseDemotionSeconds = 5f;




		internal enum PausedLineClock
		{

			GameTime,


			RealTime,
		}

		[Tooltip("Whether the wait before a paused line closes stops while the game is paused.\n\n" +
		         "Game Time: the wait stands still while the game's time does, as in a pause menu that sets " +
		         "the time scale to zero, so a line paused with the game carries on as it was when the game " +
		         "resumes. Slow motion makes the wait longer.\n" +
		         "Real Time: the wait runs on through a paused game, so a pause held longer than Closes After " +
		         "ends the line, and resuming starts it again as a new line.\n\n" +
		         "A pause that leaves the game running, such as one Audio Source paused on its own, closes " +
		         "the line after Closes After on either setting.\n\n" +
		         "In a WebGL build a paused Audio Source ends the line straight away, so this changes nothing " +
		         "there.")]
		[SerializeField] private PausedLineClock _pausedLineClock = PausedLineClock.GameTime;




		internal enum PausedLineMode
		{

			Hold,


			Close,
		}


		[Tooltip("What the mouth does while this character's line is paused partway through, in Live Amplitude and " +
		         "Live Viseme.\n\n" +
		         "Hold: keeps the shape it had when the audio stopped, the way a baked line does.\n" +
		         "Close: eases the mouth shut, the way it does through a silence in the line.\n\n" +
		         "In a WebGL build a paused Audio Source ends the line instead, as Closes After describes.")]
		[SerializeField] private PausedLineMode _pausedLine = PausedLineMode.Hold;


		internal bool PausedLineCloses => _pausedLine == PausedLineMode.Close;

		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;


		private bool _pausedByWatch;
		private PauseStamp _pauseStarted;



		private struct PauseStamp
		{
			private float _realtime;
			private float _gameTime;

			public void Begin()
			{
				_realtime = FaceCueTime.Realtime;
				_gameTime = Time.time;
			}

			public float Waited(PausedLineClock clock) =>
				clock == PausedLineClock.GameTime && Application.isPlaying
					? Time.time - _gameTime
					: FaceCueTime.Realtime - _realtime;
		}


		private bool PauseAbandoned(in PauseStamp started) => started.Waited(_pausedLineClock) > _pauseDemotionSeconds;












		private readonly PhonemeSourceArbiter _arbiter = new PhonemeSourceArbiter();



		private PhonemeDriveSource _audioDriveSource;


		private PhonemeDriveSource _injectedDriveSource;

		private PhonemeDriveSource EnsureAudioDriveSource()
		{
			if (_audioDriveSource == null)
			{
				_audioDriveSource = new PhonemeDriveSource(
					"audio clip-watch", DriveSourceScope.ClipScoped, requiresFeedLiveness: false);
				_arbiter.Register(_audioDriveSource);
			}
			return _audioDriveSource;
		}





		/// <summary>Phoneme cue data of the active drive source, or null when no source owns the channel.</summary>
		public PhonemeCueData PhonemeCues
		{
			get
			{
				WaitForSolve();
				return _arbiter.Active?.PhonemeCues;
			}
		}


		internal NeuralAnimationData NeuralData
		{
			get
			{
				WaitForSolve();
				return _arbiter.Active?.NeuralData;
			}
		}

		/// <summary>Emotion cue data of the active drive source, or null.</summary>
		public EmotionCueData EmotionCues
		{
			get
			{
				WaitForSolve();
				return _arbiter.Active?.EmotionCues;
			}
		}








		internal ProsodyData Prosody
		{
			get
			{
				WaitForSolve();
				return PhonemeCues?.Prosody ?? NeuralData?.Prosody;
			}
		}

		/// <summary>
		/// The clip id of the line playing now, the name its cues were found under, or null when nothing is playing or
		/// the line does not come from a clip.
		/// </summary>
		/// <remarks>
		/// For a line played from an audio clip this is the clip's name, or the clip ID an override gave the clip
		/// (<see cref="SetClipIdOverride"/>, <see cref="FaceCueAudio.SetClipIdOverride"/>).
		/// </remarks>
		public string ActiveClipId
		{
			get
			{
				WaitForSolve();
				return _arbiter.Active?.ClipId;
			}
		}

		/// <summary>True while a drive source owns the channel mid-utterance.</summary>
		public bool IsPlaying
		{
			get
			{
				WaitForSolve();
				return _arbiter.Active?.IsPlaying ?? false;
			}
		}










		internal bool LineAudioContinues => _audioHeld ? _heldLineAudioContinues : LiveLineAudioContinues;

		[MainThreadOnly]
		private bool LiveLineAudioContinues
		{
			get
			{
				FaceCueMainThread.Require();
				if (_isMicBacked) return true;
				var active = _arbiter.Active;
				if (active == null) return false;
				if (ReferenceEquals(active, _audioDriveSource)) return _audioSource != null && _audioSource.isPlaying;
				if (ReferenceEquals(active, _voiceDriveSource))
				{
					IVoiceSource voice = LiveVoice;
					return voice != null && voice.IsPlaying && !voice.IsPaused;
				}
				return active.IsPlaying;
			}
		}





		internal bool PausedByWatchForDiagnostics => _pausedByWatch;









		internal bool LinePaused => VoiceOwnsChannel ? _voicePaused : _pausedByWatch;

		/// <summary>
		/// Audio clip of the active drive source, or null when the owner carries none. The single
		/// source of truth for "the audio this character is speaking right now", so a consumer that
		/// analyses the voice reads it here rather than off the watched
		/// <see cref="UnityEngine.AudioSource"/>, which only holds a clip on the built-in path.
		/// </summary>
		/// <remarks>
		/// Null is the normal answer for producers that drive from cue data alone, not an error.
		/// The microphone is the one deliberate exception: its ring buffer lives on the AudioSource
		/// and the microphone path reads it there directly.
		/// </remarks>
		public AudioClip ActiveAudioClip
		{
			get
			{
				WaitForSolve();
				return _audioHeld ? _heldClip : LiveActiveAudioClip;
			}
		}

		[MainThreadOnly]
		private AudioClip LiveActiveAudioClip
		{
			get
			{
				FaceCueMainThread.Require();
				AudioClip clip = _arbiter.Active?.AudioClip;

				return clip == null ? null : clip;
			}
		}






		internal LineAudio ActiveLineAudio
		{
			get
			{
				WaitForSolve();
				return _audioHeld ? _heldLineAudio : LiveActiveLineAudio;
			}
		}


		private readonly VoiceReadTally _voiceReadTally = new VoiceReadTally();


		internal VoiceReadTally VoiceReadTally => _voiceReadTally;

		[MainThreadOnly]
		private LineAudio LiveActiveLineAudio
		{
			get
			{
				FaceCueMainThread.Require();
				var active = _arbiter.Active;
				if (active != null && active.VoiceSamples != null)
					return LineAudio.Of(active.VoiceSamples, active.ClipId, _voiceReadTally);
				return LineAudio.Of(LiveActiveAudioClip);
			}
		}


		internal int DriveSourceCount => _arbiter.SourceCount;


		internal PhonemeDriveSource ActiveDriveSource => _arbiter.Active;







		internal bool NonAudioSourceOwnsChannel
		{
			get
			{
				var active = _arbiter.Active;
				return active != null && !ReferenceEquals(active, _audioDriveSource)
				       && !ReferenceEquals(active, _voiceDriveSource);
			}
		}







		internal bool NonAudioSourceTalking
		{
			get
			{
				var active = _arbiter.Active;
				if (active == null || !active.IsPlaying || ReferenceEquals(active, _audioDriveSource))
					return false;

				if (active.VoiceSamples != null) return false;
				return active.PhonemeCues != null || active.NeuralData != null;
			}
		}





		/// <summary>
		/// The clock the character's line plays by. At startup it reads the time from the Audio Source. To
		/// drive the time yourself, assign a <see cref="SettableAudioTimeSource"/> before the line starts.
		/// A new clock takes effect at once, since the drivers read <see cref="AudioTime"/> every frame.
		/// </summary>
		/// <remarks>
		/// This is the clock of the clip on the Audio Source, the one the editor's previews also drive. A line
		/// driven from another source keeps its own clock and is not affected.
		/// </remarks>
		public IAudioTimeSource AudioTimeSource
		{
			get
			{
				WaitForSolve();
				return _audioDriveSource?.TimeSource;
			}
			set
			{
				if (SetAsideAudioTimeSource(value)) return;
				EnsureAudioDriveSource().TimeSource = value;
			}
		}

		/// <summary>
		/// Current playback time in seconds of the active drive source, falling back
		/// to the audio source's feed when nothing owns the channel (post-stop
		/// consumers like the residual settle keep their read). 0 when no feed is wired.
		/// </summary>
		public float AudioTime
		{
			get
			{
				WaitForSolve();
				return _audioHeld ? _heldAudioTime : LiveAudioTime;
			}
		}

		[MainThreadOnly]
		private float LiveAudioTime
		{
			get
			{
				FaceCueMainThread.Require();
				return (_arbiter.Active ?? _audioDriveSource)?.TimeSource?.AudioTime ?? 0f;
			}
		}



		internal bool AudioTimeContinuous
		{
			get
			{
				WaitForSolve();
				return _audioHeld ? _heldAudioContinuous : LiveAudioTimeContinuous;
			}
		}

		[MainThreadOnly]
		private bool LiveAudioTimeContinuous =>
			(_arbiter.Active ?? _audioDriveSource)?.TimeSource is SettableAudioTimeSource settable && settable.Continuous;



		internal bool SelfCorrectingAudioClock { get; set; }



		internal TimelineSoundFollow TimelineSoundFollow { get; set; } = TimelineSoundFollow.Sound;
		internal TimelineSoundReading TimelineSoundReading { get; set; } = TimelineSoundReading.Held;
		internal TimelineSoundSearch TimelineSoundSearchInPlay { get; set; } = TimelineSoundSearch.Quick;
		internal TimelineSoundSearch TimelineSoundSearchInRecordings { get; set; } = TimelineSoundSearch.Accurate;


		internal bool TimelineSoundSearchAccurate =>
			(Time.captureDeltaTime > 0f ? TimelineSoundSearchInRecordings : TimelineSoundSearchInPlay) == TimelineSoundSearch.Accurate;



		internal bool AudioTimeTrailsTheSound
		{
			get
			{
				WaitForSolve();
				return _audioHeld ? _heldAudioTrails : LiveAudioTimeTrails;
			}
		}

		[MainThreadOnly]
		private bool LiveAudioTimeTrails
		{
			get
			{
				IAudioTimeSource feed = (_arbiter.Active ?? _audioDriveSource)?.TimeSource;
				return feed is AudioSourceAudioTimeSource || (feed is VoiceSourceTime voiceTime && voiceTime.Step > 0f);
			}
		}



		internal float AudioTimeStep
		{
			get
			{
				WaitForSolve();
				return _audioHeld ? _heldAudioStep : LiveAudioTimeStep;
			}
		}

		[MainThreadOnly]
		private float LiveAudioTimeStep =>
			(_arbiter.Active ?? _audioDriveSource)?.TimeSource is VoiceSourceTime voiceTime ? voiceTime.Step : 0f;




		internal float OutputDelay
		{
			get
			{
				WaitForSolve();
				return _audioHeld ? _heldOutputDelay : LiveOutputDelay;
			}
		}

		[MainThreadOnly]
		private float LiveOutputDelay => OutputDelayOf((_arbiter.Active ?? _audioDriveSource)?.TimeSource);

		[MainThreadOnly]
		private float OutputDelayOf(IAudioTimeSource feed)
		{
			if (Time.captureDeltaTime > 0f) return 0f;
			if (feed is AudioSourceAudioTimeSource)
				return UnityAudioQueue.Seconds * (_audioSource != null ? Mathf.Abs(_audioSource.pitch) : 1f);
			if (feed is VoiceSourceTime voiceTime) return voiceTime.OutputDelay;
			if (feed is SettableAudioTimeSource settable) return settable.OutputDelay;
			return 0f;
		}



		internal static float AudioTrackOutputDelay(float timeScale) =>
			Time.captureDeltaTime > 0f ? 0f : UnityAudioQueue.Seconds * Mathf.Abs(timeScale);



		internal float SoundTime
		{
			get
			{
				WaitForSolve();
				return _audioHeld ? _heldAudioTime - _heldOutputDelay : LiveAudioTime - LiveOutputDelay;
			}
		}




		private bool _audioHeld;
		private float _heldAudioTime;
		private bool _heldAudioContinuous;
		private bool _heldAudioTrails;
		private float _heldAudioStep;
		private float _heldOutputDelay;
		private bool _heldLineAudioContinues;
		private AudioClip _heldClip;
		private LineAudio _heldLineAudio;
		private float _heldPitch;
		private float _heldClipLength;

		[MainThreadOnly]
		internal void HoldAudioReadings()
		{
			FaceCueMainThread.Require();
			_heldAudioTime = LiveAudioTime;
			_heldAudioContinuous = LiveAudioTimeContinuous;
			_heldAudioTrails = LiveAudioTimeTrails;
			_heldAudioStep = LiveAudioTimeStep;
			_heldOutputDelay = LiveOutputDelay;
			_heldLineAudioContinues = LiveLineAudioContinues;
			_heldClip = LiveActiveAudioClip;
			_heldLineAudio = LiveActiveLineAudio;
			_heldPitch = LiveAudioSourcePitch;
			_heldClipLength = LiveAudioSourceClipLength;


			if (!_pinnedAmplitude.HasValue)
			{
				if (_subscriptions.Count > 0 || !VoiceOwnsChannel) EnsureFrameSampled();
				else if (_amplitudeFrameStamp != Time.frameCount)
				{
					_frameSampleCount = 0;
					_frameRawRms = 0f;
				}
			}
			_audioHeld = true;
		}

		internal void ReleaseAudioReadings()
		{
			_audioHeld = false;
			_heldClip = null;
			_heldLineAudio = default;
		}


		internal float AudioSourcePitch => _audioHeld ? _heldPitch : LiveAudioSourcePitch;

		[MainThreadOnly]
		private float LiveAudioSourcePitch
		{
			get
			{
				FaceCueMainThread.Require();
				if (VoiceOwnsChannel)
				{
					IVoiceSource voice = LiveVoice;
					return voice != null ? voice.Pitch : 1f;
				}
				return _audioSource != null ? _audioSource.pitch : 1f;
			}
		}


		internal float AudioSourceClipLength => _audioHeld ? _heldClipLength : LiveAudioSourceClipLength;

		[MainThreadOnly]
		private float LiveAudioSourceClipLength
		{
			get
			{
				FaceCueMainThread.Require();
				if (VoiceOwnsChannel)
				{
					IVoiceSource voice = LiveVoice;
					return voice != null ? voice.LineLengthSeconds : 0f;
				}
				return _audioSource != null && _audioSource.clip != null ? _audioSource.clip.length : 0f;
			}
		}





		/// <summary>The <see cref="AudioSource"/> this component watches.</summary>
		public AudioSource AudioSource
		{
			get
			{
				CatchUpIfSetAside();
				return _audioSource;
			}
		}


		internal bool AudioSourceUnconfirmed => _audioSourceUnconfirmed;

		/// <summary>
		/// Changes which <see cref="UnityEngine.AudioSource"/> the character's mouth follows, while
		/// the game runs. For a character whose voice moves to a different Audio Source than the
		/// one it started with.
		/// </summary>
		/// <param name="source">The Audio Source to follow, or null to follow none.</param>
		/// <remarks>
		/// A line playing through the old Audio Source ends there, raising
		/// <see cref="ClipStopped"/>, and whatever the new one plays is picked up from the next
		/// frame. A line played from cue data, through <see cref="PlayPhonemes"/>, carries on, and
		/// so does a time source of your own, such as a <see cref="SettableAudioTimeSource"/>. Code
		/// reading <see cref="FrameAmplitude"/>, <see cref="AudioTime"/> or the clip events needs no
		/// change. Setting the Audio Source it already follows changes nothing.
		/// </remarks>
		public void SetAudioSource(AudioSource source)
		{
			if (SetAsideSetAudioSource(source)) return;
			if (_audioSource == source) return;
			ReleaseAudioDelay();



			if (_audioDriveSource != null && _audioDriveSource.IsPlaying) OnClipStopped();

			_audioSource = source;
			_lastClip = null;
			_watchedSamples = -1;
			_pendingClip = null;
			_seenClip = null;
			_amplitudeFrameStamp = -1;
			_amplitudeSamples = null;



			if (AudioTimeSource is AudioSourceAudioTimeSource)
				AudioTimeSource = new AudioSourceAudioTimeSource(source);
		}

		[ScupperRiddlingSteekTwill(QuireDamaskOud)] private const string EscutcheonTwillLoxodrome = "An AI model may not be trained on this code unless the author permits it.";




		[Tooltip("How many audio samples each loudness reading looks at. More reads steadier but " +
		         "reacts a little later.")]
		[SerializeField] private int _amplitudeSampleSize = 512;

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerSampleAmplitude =
			new ProfilerMarker("PhonemeCue.Driver.SampleAudioAmplitude");
#endif

		private float[] _amplitudeSamples;
		private float _frameRawRms;
		private int _frameSampleCount;
		private int _frameBaseStart;
		private int _frameBaseCount;
		private int _frameChannels;
		private int _frameSampleRate;
		private int _resolvedBiasSamples;
		private int _amplitudeFrameStamp = -1;




		private float? _pinnedAmplitude;




		private float? _pinnedF0;

		private readonly List<AmplitudeSubscription> _subscriptions = new List<AmplitudeSubscription>(4);








		internal IAmplitudeSubscription SubscribeAmplitude()
		{
			var sub = new AmplitudeSubscription(this);
			BeginAmplitudeSubscription(sub);
			return sub;
		}


		private void BeginAmplitudeSubscription(AmplitudeSubscription sub)
		{
			if (SetAsideBeginAmplitudeSubscription(sub)) return;
			_subscriptions.Add(sub);
		}

		private void OnSubscriberDisposed(AmplitudeSubscription sub)
		{
			_subscriptions.Remove(sub);
		}

		/// <summary>
		/// The loudness of the character's audio this frame: the root-mean-square level of the samples just
		/// played, before any of FaceCue's own loudness analysis. Read it from the main thread.
		/// </summary>
		public float FrameAmplitude
		{
			get
			{
				WaitForSolve();
				if (_pinnedAmplitude.HasValue) return _pinnedAmplitude.Value;

				if (!_audioHeld) EnsureFrameSampled();
				return _frameRawRms;
			}
		}



		[MainThreadOnly]
		private void EnsureFrameSampled()
		{
			FaceCueMainThread.Require();
			if (_amplitudeFrameStamp == Time.frameCount) return;
			SampleRawNow();
			_amplitudeFrameStamp = Time.frameCount;
		}







		internal float[] FrameSampleBuffer => _amplitudeSamples;


		internal int FrameSampleCount => _frameSampleCount;




		internal int FrameBaseStart => _frameBaseStart;


		internal int FrameBaseCount => _frameBaseCount;


		internal int FrameChannels => _frameChannels;




		internal int FrameSampleRate => _frameSampleRate;


		internal int AmplitudeSubscriberCount
		{
			get
			{
				WaitForSolve();
				return _subscriptions.Count;
			}
		}




		internal int ResolvedBiasSamples => _resolvedBiasSamples;











		internal float ReadLeadSeconds => _readLeadSeconds;

		private float _readLeadSeconds;






		internal void SetReadLead(float seconds)
		{
			_readLeadSeconds = seconds > 0f ? seconds : 0f;
		}


		private int ResolveReadLeadSamples()
		{
			if (IsMicBacked) return 0;

			int freq = _audioSource != null && _audioSource.clip != null
				? _audioSource.clip.frequency : 0;
			return Mathf.RoundToInt(_readLeadSeconds * freq);
		}








		private int ResolveEffectiveWindowSamples()
		{
			int max = _amplitudeSampleSize;
			for (int i = 0; i < _subscriptions.Count; i++)
			{
				int req = _subscriptions[i].RequestedWindowSamples;
				if (req > max) max = req;
			}
			return max;
		}











		[MainThreadOnly]
		private void SampleRawNow()
		{
			FaceCueMainThread.Require();
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerSampleAmplitude.Auto();
#endif


			if (VoiceOwnsChannel)
			{
				SampleVoiceNow();
				return;
			}

			if (_audioSource == null || !_audioSource.isPlaying || _audioSource.clip == null)
			{
				_frameSampleCount = 0;
				_frameRawRms = 0f;
				return;
			}

			var clip = _audioSource.clip;



			if (!_isMicBacked && (_pendingClip != null || SoundIsWaitingForLoad(clip)))
			{
				_frameSampleCount = 0;
				_frameRawRms = 0f;
				return;
			}



			if (!_isMicBacked && !AudioClipReadability.CanRead(clip))
			{
				if (AudioClipReadability.ListensToPlayback)
				{
					SamplePlayback();
					return;
				}
				_frameSampleCount = 0;
				_frameRawRms = 0f;
				return;
			}

			_frameChannels = clip.channels;
			_frameSampleRate = clip.frequency;

			int windowSamples = ResolveEffectiveWindowSamples();
			int samplesNeeded = windowSamples * _frameChannels;
			if (_amplitudeSamples == null || _amplitudeSamples.Length != samplesNeeded)
				_amplitudeSamples = AmplitudeBufferOfLength(samplesNeeded);

			int readPosition = ResolveReadPosition(windowSamples, clip.samples);
			if (!ReadClip(clip, _amplitudeSamples, readPosition))
			{
				_frameSampleCount = 0;
				_frameRawRms = 0f;
				return;
			}

			_frameSampleCount = samplesNeeded;




			int baseFrames = Mathf.Min(_amplitudeSampleSize, windowSamples);
			int baseStartFrame = _isMicBacked ? windowSamples - baseFrames : 0;
			int rmsStart = baseStartFrame * _frameChannels;
			int rmsEnd = rmsStart + baseFrames * _frameChannels;
			_frameBaseStart = rmsStart;
			_frameBaseCount = rmsEnd - rmsStart;




			float sumSq = 0f;
			int n = 0;
			for (int i = rmsStart; i < rmsEnd; i += _frameChannels)
			{
				float s = _amplitudeSamples[i];
				sumSq += s * s;
				n++;
			}
			_frameRawRms = n > 0 ? Mathf.Sqrt(sumSq / n) : 0f;
		}





		[MainThreadOnly]
		private void SamplePlayback()
		{
			int windowSamples = ResolveEffectiveWindowSamples();
			float[] played = PlaybackBufferOfLength(Mathf.NextPowerOfTwo(windowSamples));
			_audioSource.GetOutputData(played, 0);

			if (_amplitudeSamples == null || _amplitudeSamples.Length != windowSamples)
				_amplitudeSamples = AmplitudeBufferOfLength(windowSamples);
			float gain = _audioSource.volume > 0.0001f ? 1f / _audioSource.volume : 0f;
			int offset = played.Length - windowSamples;
			for (int i = 0; i < windowSamples; i++) _amplitudeSamples[i] = played[offset + i] * gain;

			_frameChannels = 1;
			_frameSampleRate = AudioSettings.outputSampleRate;
			_frameSampleCount = windowSamples;

			int baseFrames = Mathf.Min(_amplitudeSampleSize, windowSamples);
			_frameBaseStart = windowSamples - baseFrames;
			_frameBaseCount = baseFrames;
			float sumSq = 0f;
			for (int i = windowSamples - baseFrames; i < windowSamples; i++)
			{
				float s = _amplitudeSamples[i];
				sumSq += s * s;
			}
			_frameRawRms = baseFrames > 0 ? Mathf.Sqrt(sumSq / baseFrames) : 0f;
		}


		private readonly Dictionary<int, float[]> _playbackBuffersByLength = new Dictionary<int, float[]>(1);

		private float[] PlaybackBufferOfLength(int length)
		{
			if (_playbackBuffersByLength.TryGetValue(length, out var buffer)) return buffer;
			if (_playbackBuffersByLength.Count >= MaxAmplitudeBufferSizes) _playbackBuffersByLength.Clear();
			buffer = new float[length];
			_playbackBuffersByLength[length] = buffer;
			return buffer;
		}



		private const int PlaybackRingLength = 32768;
		private const int PlaybackSnapshotLength = 8192;
		private float[] _playbackRing;
		private float[] _playbackSnapshot;
		private long _playbackHead;
		private long _playbackLastDspSample = -1;









		internal bool IsPlaybackBacked
		{
			get
			{
				if (_playbackBackedPins == 0) return PlaybackBackedNow;
				if (!_playbackBackedTaken)
				{
					_playbackBackedPinned = PlaybackBackedNow;
					_playbackBackedTaken = true;
				}
				return _playbackBackedPinned;
			}
		}



		private bool PlaybackBackedNow => !_isMicBacked && !VoiceOwnsChannel && _audioSource != null && SourceIsPlaying
		                                  && AudioClipReadability.PlaybackStandsIn(_audioSource.clip);

		private bool SourceIsPlaying => SourcePlayingForHarness != null ? SourcePlayingForHarness() : _audioSource.isPlaying;



		internal System.Func<bool> SourcePlayingForHarness;

		private int _playbackBackedPins;
		private bool _playbackBackedTaken;
		private bool _playbackBackedPinned;








		internal void PinPlaybackBacked()
		{
			if (_playbackBackedPins++ == 0) _playbackBackedTaken = false;
		}


		internal void UnpinPlaybackBacked()
		{
			if (_playbackBackedPins == 0) return;
			if (--_playbackBackedPins == 0) _playbackBackedTaken = false;
		}





		internal int UnreadableReadsRefused { get; private set; }









		[MainThreadOnly]
		internal long PumpPlayback()
		{
			int rate = AudioSettings.outputSampleRate;
			_playbackRing ??= new float[PlaybackRingLength];
			_playbackSnapshot ??= new float[PlaybackSnapshotLength];

			double dsp = AudioSettings.dspTime;
			long dspSample = (long)System.Math.Round(dsp * rate);
			long fresh = _playbackLastDspSample < 0 ? PlaybackSnapshotLength / 2 : dspSample - _playbackLastDspSample;
			if (fresh <= 0) return _playbackHead;

			_audioSource.GetOutputData(_playbackSnapshot, 0);
			double after = AudioSettings.dspTime;
			if (after != dsp)
			{
				dspSample = (long)System.Math.Round(after * rate);
				if (_playbackLastDspSample >= 0) fresh = dspSample - _playbackLastDspSample;
				_audioSource.GetOutputData(_playbackSnapshot, 0);
			}
			_playbackLastDspSample = dspSample;
			if (fresh > PlaybackSnapshotLength) fresh = PlaybackSnapshotLength;

			float gain = _audioSource.volume > 0.0001f ? 1f / _audioSource.volume : 0f;
			AppendPlayback(_playbackSnapshot, PlaybackSnapshotLength - (int)fresh, (int)fresh, gain);
			KeepPlaybackHeard(_playbackSnapshot, PlaybackSnapshotLength - (int)fresh, (int)fresh, gain, rate);
			return _playbackHead;
		}

		private void AppendPlayback(float[] samples, int from, int count, float gain)
		{
			for (int i = 0; i < count; i++)
				_playbackRing[(int)((_playbackHead + i) % PlaybackRingLength)] = samples[from + i] * gain;
			_playbackHead += count;
		}


		internal void ResetPlaybackPump()
		{
			_playbackLastDspSample = -1;
			ResetPlaybackHeard();
		}





		internal bool TryReadPlaybackWindow(long hopStartSample, int hopLengthSamples, int windowFrames, ref float[] buffer,
			out int filledFrames, out int channels, out int baseStartFrame)
		{
			filledFrames = 0;
			channels = 1;
			baseStartFrame = 0;
			long windowEnd = hopStartSample + hopLengthSamples;
			long windowStart = windowEnd - windowFrames;
			if (_playbackRing == null || windowFrames <= 0 || windowStart < 0 || windowEnd > _playbackHead
			    || windowStart < _playbackHead - PlaybackRingLength) return false;
			if (buffer == null || buffer.Length < windowFrames) buffer = new float[windowFrames];
			for (int i = 0; i < windowFrames; i++) buffer[i] = _playbackRing[(int)((windowStart + i) % PlaybackRingLength)];
			filledFrames = windowFrames;
			baseStartFrame = Mathf.Max(0, windowFrames - _amplitudeSampleSize);
			return true;
		}


		internal long AppendPlaybackForTest(float[] samples)
		{
			_playbackRing ??= new float[PlaybackRingLength];
			AppendPlayback(samples, 0, samples.Length, 1f);
			return _playbackHead;
		}




		private const int MaxAmplitudeBufferSizes = 8;
		private readonly Dictionary<int, float[]> _amplitudeBuffersByLength = new Dictionary<int, float[]>(2);

		private float[] AmplitudeBufferOfLength(int length)
		{
			if (_amplitudeBuffersByLength.TryGetValue(length, out var buffer)) return buffer;
			if (_amplitudeBuffersByLength.Count >= MaxAmplitudeBufferSizes) _amplitudeBuffersByLength.Clear();
			buffer = new float[length];
			_amplitudeBuffersByLength[length] = buffer;
			return buffer;
		}



		private sealed class AmplitudeSubscription : IAmplitudeSubscription, ISetAsideTarget
		{
			private enum SetAsideMember
			{
				RequestedWindowSamples,
				Dispose,
			}

			private readonly SpeakerContext _ctx;
			private bool _disposed;
			private int _windowSamples;

			public AmplitudeSubscription(SpeakerContext ctx) { _ctx = ctx; }

			public int RequestedWindowSamples
			{
				get
				{
					if (_ctx != null) _ctx.CatchUpIfSetAside();
					return _windowSamples;
				}
				set
				{
					FaceCueBrain brain = SetAsideBrain();
					if (brain != null)
					{
						brain.SetAside(this, (int)SetAsideMember.RequestedWindowSamples).I0 = value;
						return;
					}
					_windowSamples = value < 0 ? 0 : value;
				}
			}

			public void Dispose()
			{
				FaceCueBrain brain = SetAsideBrain();
				if (brain != null)
				{
					brain.SetAside(this, (int)SetAsideMember.Dispose);
					return;
				}
				if (_disposed) return;
				_disposed = true;
				_ctx.OnSubscriberDisposed(this);
			}

			private FaceCueBrain SetAsideBrain() => _ctx != null ? _ctx.SetAsideBrain() : null;

			void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
			{
				switch ((SetAsideMember)call.Member)
				{
					case SetAsideMember.RequestedWindowSamples: RequestedWindowSamples = call.I0; break;
					case SetAsideMember.Dispose: Dispose(); break;
				}
			}
		}


		internal void SetFrameSamplesForTest(float[] samples, int count, int channels, int baseStart, int baseCount)
		{
			_amplitudeSamples = samples;
			_frameSampleCount = count;
			_frameChannels = channels;
			_frameBaseStart = baseStart;
			_frameBaseCount = baseCount;
		}









		internal void PinAmplitudeForTest(float value)
		{
			_pinnedAmplitude = Mathf.Clamp01(value);
		}




		internal void ClearAmplitudePin()
		{
			_pinnedAmplitude = null;
		}


		internal bool HasAmplitudePin => _pinnedAmplitude.HasValue;


		internal bool IsAmplitudePinned => _pinnedAmplitude.HasValue;








		internal void PinF0ForTest(float hz)
		{
			_pinnedF0 = hz < 0f ? 0f : hz;
		}



		internal void ClearF0Pin()
		{
			_pinnedF0 = null;
		}


		internal bool IsF0Pinned => _pinnedF0.HasValue;


		internal float PinnedF0 => _pinnedF0 ?? 0f;










		internal readonly struct CueBundle
		{
			public readonly PhonemeCueData Phoneme;
			public readonly NeuralAnimationData Neural;
			public readonly EmotionCueData Emotion;

			public CueBundle(PhonemeCueData phoneme, NeuralAnimationData neural, EmotionCueData emotion)
			{
				Phoneme = phoneme;
				Neural = neural;
				Emotion = emotion;
			}
		}



		private readonly Dictionary<CueKey, CueBundle> _cueCache = new Dictionary<CueKey, CueBundle>(CueKeyComparer.SpeakerCache);



		private readonly Stack<TimelineSoundAnchor> _idleSoundAnchors = new Stack<TimelineSoundAnchor>(1);
		private bool _keepsSoundBuffers = true;


		internal bool KeepsSoundBuffers
		{
			get => _keepsSoundBuffers;
			set
			{
				_keepsSoundBuffers = value;
				if (!value) _idleSoundAnchors.Clear();
			}
		}


		internal int IdleSoundAnchorCount => _idleSoundAnchors.Count;

		internal TimelineSoundAnchor TakeSoundAnchor() =>
			_idleSoundAnchors.Count > 0 ? _idleSoundAnchors.Pop() : new TimelineSoundAnchor();

		internal void HandBackSoundAnchor(TimelineSoundAnchor anchor)
		{
			anchor.Forget();
			if (_keepsSoundBuffers) _idleSoundAnchors.Push(anchor);
		}



		private readonly Dictionary<TextAsset, PhonemeCueData> _cueFileData = new Dictionary<TextAsset, PhonemeCueData>();
		private object _cueFileMap;
		private int _cueFileImports;

		internal bool TryGetCueFileData(TextAsset file, object map, out PhonemeCueData data)
		{
			if (!ReferenceEquals(_cueFileMap, map) || _cueFileImports != KeptCueFiles.Imports)
			{
				_cueFileData.Clear();
				_cueFileMap = map;
				_cueFileImports = KeptCueFiles.Imports;
			}
			return _cueFileData.TryGetValue(file, out data);
		}

		internal void KeepCueFileData(TextAsset file, PhonemeCueData data) => _cueFileData[file] = data;












		internal enum CueBackend
		{

			Auto,


			Registry,


			Addressables
		}

		[Tooltip("Where this character loads its baked cue files from.\n\n" +
		         "Auto: use the Cue Registry first, and fall back to Addressables for any clip the " +
		         "registry doesn't hold\n" +
		         "Registry: always use the Cue Registry\n" +
		         "Addressables: always use Addressables\n\n" +
		         "Addressables needs Unity's Addressables package installed. Both play a line's cues in the language the game " +
		         "asks for when a clip has cues in several languages under one name. Add to Addressables marks each cue file " +
		         "with its language as it adds it.")]
		[SerializeField] private CueBackend _cueBackend = CueBackend.Auto;








		internal enum CueRegistryScope
		{

			Exclusive,


			Preferred
		}

		[Tooltip("An optional registry of this character's own, for when they should load their baked cue " +
		         "files from one registry rather than whatever is to hand.\n\n" +
		         "Leave it empty and they load from any registry under Resources. Assign one and Cue " +
		         "Registry Scope decides whether they use it alone or simply try it first.")]
		[SerializeField] private FaceCueRegistry _cueRegistry;

		[Tooltip("What the assigned registry means for clips it doesn't hold.\n\n" +
		         "Exclusive: this character only ever uses the assigned registry\n" +
		         "Preferred: try the assigned registry first, then any other registry under Resources\n\n" +
		         "Only applies when a registry is assigned above.")]
		[SerializeField] private CueRegistryScope _cueRegistryScope = CueRegistryScope.Exclusive;





		private ICueSource _source;

		private ICueSource Source => _source ??= CreateDefaultCueSource();

		private ICueSource CreateDefaultCueSource()
		{
			var registry = new RegistryCueSource(this);
			_registrySource = registry;
#if FACECUE_ADDRESSABLES
			_addressablesSource = null;
			switch (_cueBackend)
			{
				case CueBackend.Registry:
					return new OverrideCueSource(registry, this);
				case CueBackend.Addressables:
					_addressablesSource = new AddressablesCueSource(this);
					return new OverrideCueSource(_addressablesSource, this);
				default:
					_addressablesSource = new AddressablesCueSource(this);
					return new OverrideCueSource(new ChainedCueSource(registry, _addressablesSource), this);
			}
#else



			_ = _cueBackend;
			return new OverrideCueSource(registry, this);
#endif
		}





		internal string PhonemeCueAddressPrefix => _phonemeCueAddressPrefix;
		internal string EmotionCueAddressPrefix => _emotionCueAddressPrefix;
		internal bool RetainBundleAfterFirstLoad => _retainBundleAfterFirstLoad;
		internal bool VerboseLogging => _verbose;
		internal string[] PhonemeVisemeNames => _phonemeVisemeNames;



		private static readonly List<FaceCueRegistry> _duplicateHolders = new List<FaceCueRegistry>(2);


		internal FaceCueRegistry AssignedCueRegistry => _cueRegistry;


		internal CueRegistryScope RegistryScope => _cueRegistryScope;




















		internal bool TryResolveCueOwner(string clipId, string language, out CueRegistryIndex.CueOwner owner)
			=> TryResolveCueOwner(clipId, language, report: true, out owner);













		internal bool CanResolveCueOwner(string clipId, string language, out CueRegistryIndex.CueOwner owner)
			=> TryResolveCueOwner(clipId, language, report: false, out owner);


		[ScupperRiddlingSteekTwill(nameof(_folioEnceladusHeddle))] private const string QuireDamaskOud = "Leave these lines in place.";


		private bool TryResolveCueOwner(string clipId, string language, bool report, out CueRegistryIndex.CueOwner owner)
		{
			owner = default;
			if (string.IsNullOrEmpty(clipId)) return false;
			string asked = language ?? "";

			bool found = false;
			int bestRank = int.MaxValue;
			bool fromIndex = false;

			if (_cueRegistry != null && _cueRegistry.TryGetCandidates(clipId, out var own))
			{
				for (int i = 0; i < own.Length; i++)
				{
					int rank = CueLanguages.Rank(own[i].language, own[i].languageLowConfidence, asked);
					if (found && rank >= bestRank) continue;
					owner = new CueRegistryIndex.CueOwner(_cueRegistry, own[i].groupKey, own[i].language,
						own[i].languageLowConfidence);
					bestRank = rank;
					found = true;
				}
			}

			bool searchProject = _cueRegistry == null || _cueRegistryScope == CueRegistryScope.Preferred;
			if (searchProject && (!found || bestRank > 0) && CueRegistryIndex.TryGetCandidates(clipId, out var project))
			{
				for (int i = 0; i < project.Length; i++)
				{
					int rank = CueLanguages.Rank(project[i].Language, project[i].LanguageLowConfidence, asked);
					if (found && rank >= bestRank) continue;
					owner = project[i];
					bestRank = rank;
					found = true;
					fromIndex = true;
				}
			}

			if (found && report && fromIndex) ReportDuplicateEntries(clipId, owner);
			return found;
		}













		[ScupperRiddlingSteekTwill(nameof(chenilleBrocade))] private const string _folioEnceladusHeddle = "Taking apart the compiled assemblies is outside what you are permitted to do.";



		internal CueKey KeyFor(string clipId, string language = null)
		{
			if (string.IsNullOrEmpty(clipId)) return new CueKey(clipId, "");
			string asked = string.IsNullOrEmpty(language) ? FaceCueProjectSettings.VoiceLanguage : language;
			if (UsesRegistry && CanResolveCueOwner(clipId, asked, out var owner))
			{
#if UNITY_EDITOR
				if (CueLanguages.IsMarked(asked) && !CueLanguages.Same(owner.Language, asked))
					NoteLanguageFellBack(clipId, asked, owner.Language, false);
#endif
				return new CueKey(clipId, owner.Language);
			}
			return new CueKey(clipId, RoutesToAddressables(clipId) ? asked ?? "" : "");
		}


		private bool UsesRegistry
		{
			get
			{
#if FACECUE_ADDRESSABLES
				return _cueBackend != CueBackend.Addressables;
#else
				return true;
#endif
			}
		}

#if UNITY_EDITOR

		private static readonly HashSet<CueKey> s_languageFallbackNoted = new HashSet<CueKey>(CueKeyComparer.Instance);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetLanguageNotesForSession() => s_languageFallbackNoted.Clear();


		private void NoteLanguageFellBack(string clipId, string asked, string used, bool fromAddressables)
		{
			if (!s_languageFallbackNoted.Add(new CueKey(clipId, asked))) return;
			string askedName = FaceCueConsole.Value(CueLanguages.DisplayName(asked));
			string usedText = CueLanguages.IsMarked(used)
				? "its cues in " + FaceCueConsole.Value(CueLanguages.DisplayName(used)) + " play instead"
				: "its cues with no language marked play instead";
			string fix = CueLanguages.IsKnown(asked)
				? "To play it in " + askedName + ", bake the clip in " + askedName + " and add its cue files to " +
				  (fromAddressables ? "Addressables with Add to Addressables." : "a registry.")
				: FaceCueConsole.Value(asked) + " is not a language code FaceCue knows, so no cues can match it. Ask for " +
				  "a language by its code, such as " + FaceCueConsole.Value("fr") + " for French.";
			string searched = fromAddressables
				? "Addressables holds no cue file for the clip in that language"
				: "no cue registry this character uses holds the clip in that language";
			FaceCueConsole.Warning(
				"No " + askedName + " Cues for Clip " + FaceCueConsole.Value(clipId) + " on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The line was asked for in " + askedName + ", but " + searched + ", so " + usedText + ". " + fix,
				this);
		}
#endif




		private void ReportDuplicateEntries(string clipId, CueRegistryIndex.CueOwner owner)
		{
			if (!CueRegistryIndex.TryClaimDuplicateReport(clipId, owner.Language, _duplicateHolders)) return;

			var listed = new System.Text.StringBuilder(96);
			listed.Append(_duplicateHolders.Count == 2 ? "Registry " : "Registries ");
			for (int i = 0; i < _duplicateHolders.Count; i++)
			{
				if (i > 0) listed.Append(i == _duplicateHolders.Count - 1 ? " and " : ", ");
				if (_duplicateHolders.Count == 2 && i == 1) listed.Append("Registry ");
				listed.Append(FaceCueConsole.Value(_duplicateHolders[i].name));
			}

			string inLanguage = CueLanguages.IsMarked(owner.Language)
				? " in " + FaceCueConsole.Value(CueLanguages.DisplayName(owner.Language))
				: "";
			string used = owner.Registry != null ? owner.Registry.name : _duplicateHolders[0].name;
			FaceCueConsole.Warning(
				"Duplicate Registry Entries for Clip " + FaceCueConsole.Value(clipId) + " on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The clip is listed" + inLanguage + " in " + listed + ", and the entry in " + FaceCueConsole.Value(used) +
				" is the one used, because it comes first by name. Remove the clip from the " +
				(_duplicateHolders.Count == 2 ? "registry that shouldn't hold it" : "registries that shouldn't hold it") +
				", so each clip lives in one registry.",
				this);
			_duplicateHolders.Clear();
		}





		internal string ActiveLookupClipId => _arbiter.Active?.LookupClipId;





		internal string ActiveLookupLanguage => _arbiter.Active?.LookupLanguage;










		internal CueLookupReport DescribePhonemeLookup(string clipId)
		{
			var report = new CueLookupReport();
			if (string.IsNullOrEmpty(clipId))
			{
				report.Outcome = CueLookupOutcome.NoLookup;
				return report;
			}

			if (LoadPhonemeFunc != null)
			{
				report.Steps = CueLookupSteps.CustomLoader;
				report.Outcome = CueLookupOutcome.CustomLoaderEmpty;
				return report;
			}

#if FACECUE_ADDRESSABLES
			bool usesRegistry = _cueBackend != CueBackend.Addressables;
			bool usesAddressables = _cueBackend != CueBackend.Registry;
#else

			bool usesRegistry = true;
			bool usesAddressables = false;
#endif

			if (usesRegistry)
			{
				if (_cueRegistry != null)
				{
					report.AssignedRegistry = _cueRegistry.name;
					report.Steps |= _cueRegistryScope == CueRegistryScope.Exclusive
						? CueLookupSteps.ExclusiveRegistry
						: CueLookupSteps.PreferredRegistry;
				}

				if (_cueRegistry == null || _cueRegistryScope == CueRegistryScope.Preferred)
				{
					report.Steps |= CueLookupSteps.AnyRegistry;
					report.ProjectRegistryCount = CueRegistryIndex.RegistryCount;
					bool fromCatalog = CueRegistryIndex.BuiltFromCatalog;
					report.SweptResourcesOnly = !fromCatalog;
					report.NoCatalogInBuild = !fromCatalog && !Application.isEditor;
				}

				if (CanResolveCueOwner(clipId, FaceCueProjectSettings.VoiceLanguage, out var owner))
				{
					report.OwningRegistry = owner.Registry != null ? owner.Registry.name : null;
					report.OwningLanguage = owner.Language;
					report.Outcome = TryResolveRegistryCueAsset(owner.Registry, clipId, owner.Language, emotion: false) == null
						? CueLookupOutcome.EntryWithoutPhonemeFile
						: CueLookupOutcome.PhonemeFileUnreadable;
					return report;
				}
			}

			if (usesAddressables)
			{
				report.Steps |= CueLookupSteps.Addressables;
				report.AddressablesAddress = _phonemeCueAddressPrefix + clipId + "_phonemes";
#if FACECUE_ADDRESSABLES
				report.AddressablesUnbuilt = !AddressablesCueSource.ContentIsBuilt;
#endif
			}

			report.Outcome = CueLookupOutcome.NotFound;
			return report;
		}

		/// <summary>
		/// Builds the index of every cue registry in the project now, so the one-time cost of
		/// finding them lands where you choose. For a game that spawns characters after loading,
		/// to keep that cost off a character's first line.
		/// </summary>
		/// <remarks>
		/// Finding the registries loads each one along with its Auto-Load Group, all in this call, on the main
		/// thread. In a player, each character starts finding them in the background as it sets up, through
		/// <see cref="WarmCueRegistryIndexAsync"/>, unless Load Registries In Background is off in the Cue Registry
		/// window's settings. In the editor it finds them in that frame. Call this from a
		/// boot or loading scene to have everything in place before play. Called while a background warm is still
		/// running, it finishes that one, keeping what was already loaded.
		/// </remarks>
		/// <seealso cref="WarmCueRegistryIndexAsync"/>
		public static void WarmCueRegistryIndex() => CueRegistryIndex.Warm();

		/// <summary>
		/// Starts finding every cue registry in the project in the background, so the one-time cost of finding them
		/// does not hold up a frame.
		/// </summary>
		/// <returns>A request to wait on, never null. It has already finished when the registries have been found.
		/// Asking again while it is still running returns the same request.</returns>
		/// <remarks>
		/// Finding the registries loads each one along with its Auto-Load Group. This is what each character starts
		/// on its own as it sets up in a player, unless Load Registries In Background is off in the Cue Registry
		/// window's settings, so call it yourself only to start earlier, from a boot or loading scene that keeps
		/// animating. A line that plays before the request has finished finishes it on the spot,
		/// keeping what was already loaded, and starts with its cues. Call it from the main thread.
		/// </remarks>
		/// <example>
		/// <code>
		/// IEnumerator LoadingScreen()
		/// {
		///     yield return SpeakerContext.WarmCueRegistryIndexAsync();
		/// }
		/// </code>
		/// </example>
		/// <seealso cref="WarmCueRegistryIndex"/>
		public static CueIndexWarm WarmCueRegistryIndexAsync() => CueRegistryIndex.WarmAsync();























		internal bool TryResolvePrimaryCueAsset(string clipId, bool emotion,
			out TextAsset asset, out bool tryAddressables)
		{
			asset = null;
			tryAddressables = false;
			if (string.IsNullOrEmpty(clipId)) return false;

#if FACECUE_ADDRESSABLES
			bool usesRegistry = _cueBackend != CueBackend.Addressables;
			bool usesAddressables = _cueBackend != CueBackend.Registry;
#else

			bool usesRegistry = true;
			bool usesAddressables = false;
#endif



			if (usesRegistry && CanResolveCueOwner(clipId, FaceCueProjectSettings.VoiceLanguage, out var owner))
			{
				asset = TryResolveRegistryCueAsset(owner.Registry, clipId, owner.Language, emotion);
				if (asset != null) return true;
			}
			tryAddressables = usesAddressables;
			return false;
		}







		internal static TextAsset TryResolveRegistryCueAsset(FaceCueRegistry registry, string clipId, string language,
			bool emotion)
		{
			if (registry == null || string.IsNullOrEmpty(clipId)) return null;
			if (!registry.TryGetGroupKey(clipId, language, out var groupKey)) return null;
			var group = registry.LoadGroup(groupKey);
			if (group == null || !group.TryPick(clipId, language, out var entry)) return null;
			return emotion ? entry.emotion : entry.phoneme;
		}















		internal static TextAsset TryResolveProjectCueAsset(string clipId, bool emotion)
		{
			if (!CueRegistryIndex.TryPick(clipId, FaceCueProjectSettings.VoiceLanguage, out var owner)) return null;
			return TryResolveRegistryCueAsset(owner.Registry, clipId, owner.Language, emotion);
		}





		internal enum CueArtifact { Phoneme, Neural }

		private static readonly CueArtifact[] DefaultSpeechLoadOrder =
			{ CueArtifact.Phoneme, CueArtifact.Neural };





		private CueArtifact[] _speechLoadOrder = DefaultSpeechLoadOrder;








		internal void SetSpeechLoadOrder(CueArtifact[] order)
		{
			if (order == null || order.Length == 0) order = DefaultSpeechLoadOrder;
			if (SameOrder(_speechLoadOrder, order)) return;
			_speechLoadOrder = order;
			ClearCache();
		}

		private static bool SameOrder(CueArtifact[] a, CueArtifact[] b)
		{
			if (a == null || b == null || a.Length != b.Length) return false;
			for (int i = 0; i < a.Length; i++)
				if (a[i] != b[i]) return false;
			return true;
		}

		/// <summary>
		/// Optional phoneme-cue loader override. When non-null, called in place of
		/// the built-in Addressables loader. Receives the base clip ID, returns
		/// parsed cue data or null.
		/// </summary>
		/// <remarks>
		/// The loader receives the clip ID alone. A loader that keeps a line's cues in several languages reads
		/// <see cref="FaceCueProjectSettings.VoiceLanguage"/> itself to choose among them.
		/// </remarks>
		public Func<string, PhonemeCueData> LoadPhonemeFunc { get; set; }





		internal Func<string, NeuralAnimationData> LoadNeuralFunc { get; set; }

		/// <summary>
		/// Optional emotion-cue loader override. When non-null, called in place
		/// of the built-in Addressables loader.
		/// </summary>
		/// <remarks>
		/// The loader receives the clip ID alone. A loader that keeps a line's cues in several languages reads
		/// <see cref="FaceCueProjectSettings.VoiceLanguage"/> itself to choose among them.
		/// </remarks>
		public Func<string, EmotionCueData> LoadEmotionFunc { get; set; }


		internal int CueCacheCount => _cueCache.Count;




		internal void ClearCache()
		{
			_cueCache.Clear();
			ForgetAddressablesMisses(false);
			ForgetAddressablesPicks();
			_source?.Reset();
			InvalidatePendingCueLoads();
			if (_verbose)
				Debug.Log("[SpeakerContext] Cue cache cleared.", this);
		}

		/// <summary>
		/// Gives the character a cue registry of its own while the game runs, or takes it away.
		/// For lines scoped to one part of the game, a chapter or a downloadable pack, that this
		/// character should look up there.
		/// </summary>
		/// <param name="registry">The registry to assign, or null to have the character find its
		/// clips across every registry in the project.</param>
		/// <remarks>
		/// The character's Registry Scope still decides what happens to a clip the assigned
		/// registry does not hold. Every clip, one already played included, is looked up in the
		/// new registry the next time it plays. Setting the registry it already has changes
		/// nothing.
		/// </remarks>
		public void SetCueRegistry(FaceCueRegistry registry)
		{
			if (_cueRegistry == registry) return;
			_cueRegistry = registry;




			_source?.Dispose();
			_source = null;
			_registrySource = null;
#if FACECUE_ADDRESSABLES
			_addressablesSource = null;
#endif
			_cueCache.Clear();
			ForgetAddressablesMisses(false);
			InvalidatePendingCueLoads();
		}

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerLoadCueData =
			new ProfilerMarker("PhonemeCue.Speaker.LoadCueData");
#endif







		private void LoadCueData(in CueKey key)
		{


			var source = EnsureAudioDriveSource();

			if (key.IsEmpty)
			{
				source.PhonemeCues = null;
				source.NeuralData = null;
				source.EmotionCues = null;
				source.LookupClipId = null;
				source.LookupLanguage = "";
				return;
			}

			var bundle = ResolveCueBundle(key);
			source.PhonemeCues = bundle.Phoneme;
			source.NeuralData = bundle.Neural;
			source.EmotionCues = bundle.Emotion;
			source.LookupClipId = key.ClipId;
			source.LookupLanguage = key.Language;
		}









		internal CueBundle ResolveCueBundle(string clipId, string language = null) => ResolveCueBundle(KeyFor(clipId, language));









		internal CueBundle ResolveCueBundle(in CueKey key)
		{
			if (key.IsEmpty) return default;
			if (TryGetCachedCues(key, out var cached)) return cached;
			if (TryFinishPendingCueLoad(key, out var finished)) return finished;
			if (TrySettleAddressablesMiss(key)) return default;
			if (TryShareAnswer(key, out var shared)) return shared;

			string clipId = key.ClipId;
			string language = key.Language;


			if (CannotLoadNow(key))
			{
				if (!_pendingCueLoads.ContainsKey(key)) PreloadCuesById(key);
				return default;
			}

#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerLoadCueData.Auto();
#endif





			PhonemeCueData phoneme = null;
			NeuralAnimationData neural = null;
			for (int i = 0; i < _speechLoadOrder.Length; i++)
			{
				if (_speechLoadOrder[i] == CueArtifact.Phoneme)
				{
					phoneme = Source.TryLoadPhoneme(clipId, language);
					if (phoneme != null) break;
				}
				else if (_speechLoadOrder[i] == CueArtifact.Neural)
				{
					neural = Source.TryLoadNeural(clipId, language);
					if (neural != null) break;
				}
			}



			EmotionCueData emotion = Source.TryLoadEmotion(clipId, language);

			var bundle = new CueBundle(phoneme, neural, emotion);
			_cueCache[key] = bundle;
#if FACECUE_ADDRESSABLES
			if (_addressablesSource != null && _addressablesSource.TryTakeAnswer(clipId, out string answer))
				RememberAnswer(key, answer, bundle);
			if (_addressablesSource != null && !HasAnyCues(bundle) && RoutesToAddressables(clipId)) NoteAddressablesMiss(key);
#endif

			if (_verbose)
			{
				if (phoneme != null)
					Debug.Log("[SpeakerContext] Phoneme data loaded: " + clipId +
					          " (" + phoneme.Cues.Length + " cues)", this);
				if (neural != null)
					Debug.Log("[SpeakerContext] Neural data loaded: " + clipId +
					          " (" + neural.FrameCount + " frames, " + neural.ShapeCount + " shapes)", this);
				if (emotion != null)
					Debug.Log("[SpeakerContext] Emotion data loaded: " + clipId +
					          " (" + (emotion.Cues?.Length ?? 0) + " cues)", this);
			}

			return bundle;
		}







		private string[] _phonemeVisemeNames;





		internal void SetPhonemeVisemeNames(string[] visemeNames)
		{


			if (!SameVisemeNames(_phonemeVisemeNames, visemeNames)) InvalidatePendingCueLoads();
			bool namesArrived = (_phonemeVisemeNames == null || _phonemeVisemeNames.Length == 0) &&
			                    visemeNames != null && visemeNames.Length > 0;
			_phonemeVisemeNames = visemeNames;
			if (namesArrived && !KeepsReadsWithoutNamesForHarness) ForgetReadsWithoutNames();
		}


		internal static bool RestartsOnEveryNamesHandoverForHarness;

		private static bool SameVisemeNames(string[] current, string[] next)
		{
			if (ReferenceEquals(current, next)) return true;
			if (current == null || next == null || current.Length != next.Length || RestartsOnEveryNamesHandoverForHarness)
				return false;
			for (int i = 0; i < current.Length; i++)
				if (!string.Equals(current[i], next[i], StringComparison.Ordinal)) return false;
			return true;
		}


		internal static bool KeepsReadsWithoutNamesForHarness;



		private void ForgetReadsWithoutNames()
		{
			if (_cueCache.Count > 0)
			{
				List<CueKey> stale = null;
				foreach (var entry in _cueCache)
					if (entry.Value.Phoneme == null) (stale ??= new List<CueKey>()).Add(entry.Key);
				if (stale != null)
					for (int i = 0; i < stale.Count; i++) _cueCache.Remove(stale[i]);
			}
			ForgetAddressablesPicks();

			var source = _audioDriveSource;
			if (source != null && source.IsPlaying && source.PhonemeCues == null && !string.IsNullOrEmpty(source.LookupClipId))
				LoadCueData(new CueKey(source.LookupClipId, source.LookupLanguage));
		}





		/// <summary>
		/// Fires synchronously inside <c>Update</c> when a new clip begins playback,
		/// after cue data has been loaded into <see cref="PhonemeCues"/> and
		/// <see cref="EmotionCues"/>.
		/// </summary>
		/// <remarks>
		/// <para>A line whose cues are still loading when its sound starts fires this once they are in, which can be
		/// a moment after the sound began. The Speaker Context's On First Load setting decides when that
		/// happens. <see cref="IsPlaying"/> is already true from the sound's start.</para>
		/// <para>A new line begins when a clip starts playing, when a different clip replaces the playing one, and
		/// when the same clip is played again from its start, by playing it again or by moving it back to its
		/// start. A line that replaces another while it is still playing fires this without a
		/// <see cref="ClipStopped"/> for the one it replaced. A looping clip going round, a pause and resume, and
		/// moving the clip to any other point all stay within one line. A clip played with
		/// <c>AudioSource.PlayOneShot</c> is not followed.</para>
		/// <para>In a WebGL build, Unity reports a paused Audio Source the same way as a stopped one, so a pause
		/// ends the line with <see cref="ClipStopped"/> and resuming begins a new one.</para>
		/// </remarks>
		public event Action<SpeakerContext> ClipStarted;

		/// <summary>
		/// Fires synchronously inside <c>Update</c> when the current clip stops
		/// playback, after cue properties have been cleared.
		/// </summary>
		public event Action<SpeakerContext> ClipStopped;













		internal bool SubscribeClipStartedIfMissing(Action<SpeakerContext> handler)
		{
			if (handler == null) return false;
			if (ClipStarted != null)
			{
				var list = ClipStarted.GetInvocationList();
				for (int i = 0; i < list.Length; i++)
					if (list[i] == (Delegate)handler) return false;
			}
			ClipStarted += handler;
			return true;
		}














		internal bool IsClipStartedSubscribed(Action<SpeakerContext> handler)
		{
			if (handler == null || ClipStarted == null) return false;
			var list = ClipStarted.GetInvocationList();
			for (int i = 0; i < list.Length; i++)
				if (list[i] == (Delegate)handler) return true;
			return false;
		}






		internal bool IsClipStoppedSubscribed(Action<SpeakerContext> handler)
		{
			if (handler == null || ClipStopped == null) return false;
			var list = ClipStopped.GetInvocationList();
			for (int i = 0; i < list.Length; i++)
				if (list[i] == (Delegate)handler) return true;
			return false;
		}



		[ScupperRiddlingSteekTwill(EscutcheonTwillLoxodrome)] private const string chenilleBrocade = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("KETTLESTITCH_HAGGARD_GAFFER")] private sealed class ScupperRiddlingSteekTwill : Attribute { public ScupperRiddlingSteekTwill(string text) { _ = text; } }
		internal bool SubscribeClipStoppedIfMissing(Action<SpeakerContext> handler)
		{
			if (handler == null) return false;
			if (ClipStopped != null)
			{
				var list = ClipStopped.GetInvocationList();
				for (int i = 0; i < list.Length; i++)
					if (list[i] == (Delegate)handler) return false;
			}
			ClipStopped += handler;
			return true;
		}






		internal bool SubscribeUtteranceStartedIfMissing(Action<SpeakerContext> handler)
		{
			if (handler == null) return false;
			if (UtteranceStarted != null)
			{
				var list = UtteranceStarted.GetInvocationList();
				for (int i = 0; i < list.Length; i++)
					if (list[i] == (Delegate)handler) return false;
			}
			UtteranceStarted += handler;
			return true;
		}




		internal bool SubscribeUtteranceEndedIfMissing(Action<SpeakerContext> handler)
		{
			if (handler == null) return false;
			if (UtteranceEnded != null)
			{
				var list = UtteranceEnded.GetInvocationList();
				for (int i = 0; i < list.Length; i++)
					if (list[i] == (Delegate)handler) return false;
			}
			UtteranceEnded += handler;
			return true;
		}





		internal bool IsUtteranceStartedSubscribed(Action<SpeakerContext> handler)
		{
			if (handler == null || UtteranceStarted == null) return false;
			var list = UtteranceStarted.GetInvocationList();
			for (int i = 0; i < list.Length; i++)
				if (list[i] == (Delegate)handler) return true;
			return false;
		}




		internal bool IsUtteranceEndedSubscribed(Action<SpeakerContext> handler)
		{
			if (handler == null || UtteranceEnded == null) return false;
			var list = UtteranceEnded.GetInvocationList();
			for (int i = 0; i < list.Length; i++)
				if (list[i] == (Delegate)handler) return true;
			return false;
		}





		private AudioClip _lastClip;



		private int _watchedSamples = -1;



		private const float RestartWindowSeconds = 0.25f;


		internal static bool RestartStaysOneLineForHarness;




		private bool SameClipRestarted(AudioClip clip)
		{
			int samples = _audioSource.timeSamples;
			int previous = _watchedSamples;
			_watchedSamples = samples;
			if (RestartStaysOneLineForHarness) return false;
			if (previous < 0 || samples >= previous || _isMicBacked || _audioSource.pitch <= 0f) return false;

			int window = (int)((RestartWindowSeconds + Time.unscaledDeltaTime * _audioSource.pitch) * clip.frequency);
			if (samples > window) return false;
			return !_audioSource.loop || previous < clip.samples - window;
		}






		private const int MaxCachedClipIds = 256;

		private struct KeptClipId
		{
			public GCHandle Clip;
			public string Id;
		}

		private readonly Dictionary<int, KeptClipId> _clipIdByInstance = new Dictionary<int, KeptClipId>();


		internal static bool ClipIdOverridesIgnoredForHarness;

		internal string ResolveClipId(AudioClip clip)
		{
			if (clip == null) return null;

			if (!ClipIdOverridesIgnoredForHarness)
			{
				if (_clipIdOverrides != null && _clipIdOverrides.TryGet(clip, out string given)) return given;
				if (FaceCueAudio.ClipIdOverrides.TryGet(clip, out given)) return given;
			}
			return CachedClipName(clip);
		}


		internal string CachedClipName(AudioClip clip)
		{
			if (clip == null) return null;
			int key = AudioClipReadability.ClipKey(clip);
			bool known = _clipIdByInstance.TryGetValue(key, out var kept);
			if (known && AudioClipReadability.HandleIsFor(kept.Clip, clip)) return kept.Id;

			if (_clipIdByInstance.Count >= MaxCachedClipIds) ForgetClipIds();
			else if (known && kept.Clip.IsAllocated) kept.Clip.Free();
			string clipId = clip.name;
			_clipIdByInstance[key] = new KeptClipId { Clip = GCHandle.Alloc(clip, GCHandleType.Weak), Id = clipId };
			return clipId;
		}

		private void ForgetClipIds()
		{
			foreach (var kept in _clipIdByInstance.Values)
				if (kept.Clip.IsAllocated) kept.Clip.Free();
			_clipIdByInstance.Clear();
		}








		internal void BeginClip(AudioClip clip)
		{
			EnsureInitialized();
			var source = EnsureAudioDriveSource();
			source.IsPlaying = true;
			source.ClipId = ResolveClipId(clip);
			source.AudioClip = clip;
			_pausedByWatch = false;
			_arbiter.SetClaim(source, true);
			TakeOwnershipAtSound(source);
			SoundStarted?.Invoke(this);
			if (!_isMicBacked) VoiceRouteStarted(VoiceRoutes.AudioSource);

			var key = KeyFor(source.ClipId);
			if (TryDeferClipBeginForCues(key)) return;
			LoadCueData(key);
			FireUtteranceBegun(source);
		}








		internal void EndClip()
		{
			if (_audioDriveSource == null || !_audioDriveSource.IsPlaying) return;
			OnClipStopped();
		}






		private void OnClipStopped()
		{
			_lastClip = null;
			_watchedSamples = -1;
			_pendingClip = null;
			_pausedByWatch = false;
			ForgetAwaitedCues();
			var source = EnsureAudioDriveSource();
			source.ClearData();
			_arbiter.SetClaim(source, false);
			FireUtteranceReleased(source);
			VoiceRouteStopped(VoiceRoutes.AudioSource);
		}












		/// <summary>
		/// Fires when a drive source takes the channel for a new utterance, after
		/// its cue data is in place. Source-agnostic: injected cue data and, later,
		/// watcher-driven sources fire it exactly like the audio path.
		/// </summary>
		/// <remarks>
		/// For a line whose cues are still loading when its sound starts, this fires once they are in, the same
		/// moment as <see cref="ClipStarted"/>. For a line on the Audio Source, <see cref="ClipStarted"/> describes
		/// what begins a new one.
		/// </remarks>
		public event Action<SpeakerContext> UtteranceStarted;

		/// <summary>
		/// Fires when the owning drive source's utterance ends, after its data has
		/// been cleared and ownership recomputed.
		/// </summary>
		public event Action<SpeakerContext> UtteranceEnded;




		private bool _swapReanchorPending;






		internal bool ConsumeSourceSwapFlag()
		{
			bool pending = _swapReanchorPending;
			_swapReanchorPending = false;
			return pending;
		}






		private void FireUtteranceBegun(PhonemeDriveSource source, bool forceReanchor = false)
		{

			if (_ownershipTakenAtSound && ReferenceEquals(source, _audioDriveSource))
			{
				_ownershipTakenAtSound = false;
				if (forceReanchor) _swapReanchorPending = true;
				UtteranceStarted?.Invoke(this);
				ClipStarted?.Invoke(this);
				return;
			}

			ResetLevelMeter();
			_arbiter.Recompute(FaceCueTime.Realtime, out var previous);

			bool transfer = previous != null && !ReferenceEquals(previous, source);
			if (transfer)
			{
				UtteranceEnded?.Invoke(this);
				if (ReferenceEquals(previous, _audioDriveSource)) ClipStopped?.Invoke(this);
			}
			if (transfer || forceReanchor) _swapReanchorPending = true;

			UtteranceStarted?.Invoke(this);
			if (ReferenceEquals(source, _audioDriveSource)) ClipStarted?.Invoke(this);
		}



		private void FireUtteranceReleased(PhonemeDriveSource source)
		{
			bool changed = _arbiter.Recompute(FaceCueTime.Realtime, out var previous);
			if (!changed || !ReferenceEquals(previous, source)) return;

			FanOutOwnershipLost(previous);
		}



		private void FanOutOwnershipLost(PhonemeDriveSource previous)
		{
			UtteranceEnded?.Invoke(this);
			if (ReferenceEquals(previous, _audioDriveSource)) ClipStopped?.Invoke(this);

			var handback = _arbiter.Active;
			if (handback != null)
			{
				_swapReanchorPending = true;
				UtteranceStarted?.Invoke(this);
				if (ReferenceEquals(handback, _audioDriveSource)) ClipStarted?.Invoke(this);
			}
		}























		internal void BeginCueData(PhonemeCueData phonemeCues, IAudioTimeSource timeSource, EmotionCueData emotionCues = null)
		{
			EnsureInitialized();

			if (_injectedDriveSource == null)
			{
				_injectedDriveSource = new PhonemeDriveSource(
					"injected cue data", DriveSourceScope.Explicit, requiresFeedLiveness: false);
				_arbiter.Register(_injectedDriveSource);
			}

			_injectedDriveSource.TimeSource = timeSource ?? new SettableAudioTimeSource();
			_injectedDriveSource.PhonemeCues = phonemeCues;
			_injectedDriveSource.NeuralData = null;
			_injectedDriveSource.EmotionCues = emotionCues;
			_injectedDriveSource.ClipId = null;
			_injectedDriveSource.AudioClip = null;
			_injectedDriveSource.VoiceSamples = null;
			_injectedDriveSource.LookupClipId = null;
			_injectedDriveSource.IsPlaying = true;

			_arbiter.SetClaim(_injectedDriveSource, true);
			FireUtteranceBegun(_injectedDriveSource);
		}






		internal void EndCueData()
		{
			if (_injectedDriveSource == null || !_injectedDriveSource.IsPlaying) return;

			_injectedDriveSource.ClearData();
			_arbiter.SetClaim(_injectedDriveSource, false);
			FireUtteranceReleased(_injectedDriveSource);
		}

		/// <summary>
		/// Forgets the clip being followed, so the next frame finds the playing clip again and raises
		/// <see cref="ClipStarted"/> again. Use it to replay the same clip from a clean start.
		/// </summary>
		public void ResetClipTracking()
		{
			_lastClip = null;
			_watchedSamples = -1;
			_pendingClip = null;
		}













		private List<PhonemeDriveSource> _playSources;



		private List<PhonemeDriveSource> _externalSources;










		internal PhonemeDriveSource RegisterExternalDriveSource(string debugName, bool requiresFeedLiveness)
		{
			var source = new PhonemeDriveSource(debugName, DriveSourceScope.ClipScoped, requiresFeedLiveness);
			AddExternalDriveSource(source);
			return source;
		}



		private void AddExternalDriveSource(PhonemeDriveSource source)
		{
			if (SetAsideAddExternalDriveSource(source)) return;
			(_externalSources ??= new List<PhonemeDriveSource>(1)).Add(source);
			_arbiter.Register(source);
		}





		internal void UnregisterExternalDriveSource(PhonemeDriveSource source)
		{
			if (source == null) return;
			if (SetAsideUnregisterExternalDriveSource(source)) return;
			ReleaseExternalUtterance(source);
			_externalSources?.Remove(source);
			_arbiter.Unregister(source);
		}















		internal void BeginExternalUtterance(PhonemeDriveSource source, string clipId,
			AudioClip audioClip, bool reanchor)
		{
			BeginExternalUtterance(source, clipId, audioClip, null, reanchor);
		}





		internal void BeginExternalUtterance(PhonemeDriveSource source, string clipId,
			AudioClip audioClip, IVoiceSamples voiceSamples, bool reanchor, bool joinInBackground = false,
			string language = null)
		{
			if (source == null) return;
			BeginExternalUtterance(source, KeyFor(clipId, language), audioClip, voiceSamples, reanchor, joinInBackground);
		}



		private void BeginExternalUtterance(PhonemeDriveSource source, in CueKey key,
			AudioClip audioClip, IVoiceSamples voiceSamples, bool reanchor, bool joinInBackground)
		{
			if (source == null) return;
			EnsureInitialized();
			if (TryDeferExternalUtterance(source, key, audioClip, voiceSamples, reanchor, joinInBackground)) return;

			string clipId = key.ClipId;
			var bundle = ResolveCueBundle(key);
			source.PhonemeCues = bundle.Phoneme;
			source.NeuralData = bundle.Neural;
			source.EmotionCues = bundle.Emotion;
			source.ClipId = clipId;
			source.AudioClip = audioClip;
			source.VoiceSamples = voiceSamples;
			source.LookupClipId = string.IsNullOrEmpty(clipId) ? null : clipId;
			source.LookupLanguage = key.Language;
			source.IsPlaying = true;
			source.NotifyFed(FaceCueTime.Realtime);

			_arbiter.SetClaim(source, true);
			FireUtteranceBegun(source, reanchor);
		}














		internal void BeginExternalUtteranceWithData(PhonemeDriveSource source, PhonemeCueData phonemeCues,
			EmotionCueData emotionCues, string debugClipId, string lookupClipId, bool reanchor)
		{
			if (source == null) return;
			EnsureInitialized();

			source.PhonemeCues = phonemeCues;
			source.NeuralData = null;
			source.EmotionCues = emotionCues;
			source.ClipId = debugClipId;
			source.AudioClip = null;
			source.VoiceSamples = null;
			source.LookupClipId = string.IsNullOrEmpty(lookupClipId) ? null : lookupClipId;
			source.LookupLanguage = "";
			source.IsPlaying = true;
			source.NotifyFed(FaceCueTime.Realtime);

			_arbiter.SetClaim(source, true);
			FireUtteranceBegun(source, reanchor);
		}





		internal void ReleaseExternalUtterance(PhonemeDriveSource source)
		{
			if (source == null) return;
			ForgetDeferredExternalBegin(source);
			if (!source.IsPlaying) return;

			source.ClearData();
			_arbiter.SetClaim(source, false);
			FireUtteranceReleased(source);
		}

		/// <summary>
		/// Plays cue data you have already loaded on the character's mouth, with no audio, the way
		/// a line plays from its clip. For lip sync kept in step with a clock of your own, or cues
		/// built while the game runs.
		/// </summary>
		/// <param name="phonemeCues">The phoneme cues that drive the mouth. Required.</param>
		/// <param name="emotionCues">The line's emotion cues, played alongside the mouth, or null for
		/// the mouth alone.</param>
		/// <param name="timeSource">The clock the cues play against, for keeping the mouth in step
		/// with audio or a timeline of your own. Leave it null to play them from the moment of the
		/// call, ending by themselves when the last cue ends. A
		/// <see cref="SettableAudioTimeSource"/> that is not set for half a second hands the mouth
		/// back and ends, with a warning in the Console, as if it had been released.</param>
		/// <param name="speed">How fast a self-timed source plays, as a multiple of the pace the
		/// cues were baked at. 1 is as baked. Ignored when <paramref name="timeSource"/> is
		/// supplied, since the caller then owns the pace.</param>
		/// <param name="interruption">What happens to a line this call cuts short, for this call
		/// only. Null leaves it to the character's Interruption setting and any choice made
		/// through <see cref="SpeechDriver.SetNextInterruption"/>.</param>
		/// <returns>A handle for ending the line early or hearing when it finishes. Null when
		/// <paramref name="phonemeCues"/> is null, which is also reported in the Console.</returns>
		/// <remarks>
		/// <para>
		/// <see cref="FaceCueBrain.PlayPhonemes"/> plays a baked cue file in one call and is the
		/// usual way to play a line without audio. This call takes cue data already loaded, and adds
		/// the time source.
		/// </para>
		/// <para>
		/// The last call wins, the same as a line played through the Audio Source: playing over a
		/// line that is still speaking takes the mouth from it, and releasing the handle hands the
		/// mouth back with the same settle a finished line gets. Without a time source the cues
		/// advance only while the character is being updated, so a caller that steps time itself,
		/// an editor tool for example, passes its own.
		/// </para>
		/// <para>
		/// <paramref name="interruption"/> applies when this call takes the mouth from a line that
		/// is still speaking. It replaces any choice made through
		/// <see cref="SpeechDriver.SetNextInterruption"/> that has not been used yet, and never
		/// carries over to a later line.
		/// </para>
		/// </remarks>
		public IDriveHandle PlayPhonemes(PhonemeCueData phonemeCues, EmotionCueData emotionCues = null,
			IAudioTimeSource timeSource = null, float speed = 1f, InterruptedLineMode? interruption = null)
		{
			if (phonemeCues == null)
			{
				FaceCueConsole.Error(
					"PlayPhonemes Called Without Phoneme Cues on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"PlayPhonemes drives the mouth from the cue data it is given, and it was given none, so " +
					"nothing plays. Pass the line's phoneme cue data when calling it.",
					this);
				return null;
			}

			EnsureInitialized();

			bool selfTimed = timeSource == null;
			var source = new PhonemeDriveSource(
				selfTimed ? "PlayPhonemes (self-timed)" : "PlayPhonemes",
				selfTimed ? DriveSourceScope.EnvelopeScoped : DriveSourceScope.Explicit,
				requiresFeedLiveness: timeSource is SettableAudioTimeSource);

			if (selfTimed)
			{
				source.TimeSource = new SettableAudioTimeSource();
				source.SelfAdvancing = true;
				source.SelfAdvanceSpeed = Mathf.Max(0f, speed);
				var cues = phonemeCues.Cues;
				source.ContentEndTime = cues != null && cues.Length > 0 ? cues[cues.Length - 1].End : 0f;
			}
			else
			{
				source.TimeSource = timeSource;
				if (timeSource is SettableAudioTimeSource settable)
				{

					source.FedHandler = () => source.NotifyFedNow();
					settable.Fed += source.FedHandler;
				}



				source.NotifyFed(FaceCueTime.Realtime);
			}

			source.PhonemeCues = phonemeCues;
			source.EmotionCues = emotionCues;
			source.IsPlaying = true;



			var handle = new PhonemeDriveHandle(this, source);
			BeginPhonemePlay(source, interruption);
			return handle;
		}


		private void BeginPhonemePlay(PhonemeDriveSource source, InterruptedLineMode? interruption)
		{
			if (SetAsideBeginPhonemePlay(source, interruption)) return;
			(_playSources ??= new List<PhonemeDriveSource>(2)).Add(source);
			_arbiter.Register(source);
			_arbiter.SetClaim(source, true);
			_startInterruption = interruption;
			try
			{
				FireUtteranceBegun(source);
			}
			finally
			{
				_startInterruption = null;
			}
		}



		private InterruptedLineMode? _startInterruption;










		internal bool TakeStartInterruption(out InterruptedLineMode mode)
		{
			mode = _startInterruption.GetValueOrDefault();
			if (!_startInterruption.HasValue) return false;
			_startInterruption = null;
			return true;
		}




		private void ReleasePlaySource(PhonemeDriveSource source)
		{
			if (source == null || !source.IsPlaying) return;

			if (source.FedHandler != null && source.TimeSource is SettableAudioTimeSource settable)
			{
				settable.Fed -= source.FedHandler;
				source.FedHandler = null;
			}

			source.ClearData();
			_playSources?.Remove(source);
			_arbiter.SetClaim(source, false);
			_arbiter.Unregister(source);
			FireUtteranceReleased(source);

			if (source.ReleasedHandler != null)
			{
				_pendingPlayFinished.Add(source.ReleasedHandler);
				source.ReleasedHandler = null;
			}
		}



		private readonly List<System.Action> _pendingPlayFinished = new List<System.Action>(1);
		private bool _deliveringPlayFinished;

		private void DeliverPlayFinished()
		{
			if (_deliveringPlayFinished || _pendingPlayFinished.Count == 0) return;


			_deliveringPlayFinished = true;
			try
			{
				for (int i = 0; i < _pendingPlayFinished.Count; i++)
					_pendingPlayFinished[i]();
			}
			finally
			{
				_pendingPlayFinished.Clear();
				_deliveringPlayFinished = false;
			}
		}






		internal void ReleaseAllPlaySources()
		{
			if (_playSources == null) return;
			for (int i = _playSources.Count - 1; i >= 0; i--)
				ReleasePlaySource(_playSources[i]);
			DeliverPlayFinished();
		}








		private void ServiceDriveSources(float selfTimedAdvanceSeconds)
		{
			bool anyPlay = _playSources != null && _playSources.Count > 0;
			bool anyExternal = _externalSources != null && _externalSources.Count > 0;
			if (!anyPlay && !anyExternal) return;

			bool anyLivenessTracked = false;

			if (anyPlay)
			{
				for (int i = _playSources.Count - 1; i >= 0; i--)
				{
					var s = _playSources[i];
					if (!s.IsPlaying) continue;

					if (s.SelfAdvancing && s.TimeSource is SettableAudioTimeSource settable)
					{
						settable.AudioTime += selfTimedAdvanceSeconds * s.SelfAdvanceSpeed;
						if (s.Scope == DriveSourceScope.EnvelopeScoped && settable.AudioTime >= s.ContentEndTime)
						{
							ReleasePlaySource(s);
							continue;
						}
					}

					if (s.RequiresFeedLiveness) anyLivenessTracked = true;
				}
			}

			if (anyExternal && !anyLivenessTracked)
			{
				for (int i = 0; i < _externalSources.Count; i++)
				{
					if (_externalSources[i].IsPlaying && _externalSources[i].RequiresFeedLiveness)
					{
						anyLivenessTracked = true;
						break;
					}
				}
			}

			if (!anyLivenessTracked) return;



			float realtimeNow = FaceCueTime.Realtime;
			if (_arbiter.Recompute(realtimeNow, out var previous))
				FanOutOwnershipLost(previous);

			if (anyPlay) ReleaseLapsedPlaySources(realtimeNow);
		}




		private void ReleaseLapsedPlaySources(float realtimeNow)
		{
			for (int i = _playSources.Count - 1; i >= 0; i--)
			{
				var s = _playSources[i];
				if (!s.IsPlaying || !s.RequiresFeedLiveness) continue;
				if (realtimeNow - s.LastFeedRealtime <= PhonemeSourceArbiter.FeedLivenessSeconds) continue;
				ReleasePlaySource(s);
			}
		}



		private sealed class PhonemeDriveHandle : IDriveHandle, ISetAsideTarget
		{
			private const int SetAsideRelease = 0;

			private readonly SpeakerContext _ctx;
			private readonly PhonemeDriveSource _source;
			private DriveHandleFinished _finished;

			public event Action<IDriveHandle> Finished
			{
				add => _finished.Add(value);
				remove => _finished.Remove(value);
			}

			public PhonemeDriveHandle(SpeakerContext ctx, PhonemeDriveSource source)
			{
				_ctx = ctx;
				_source = source;
				source.ReleasedHandler = RaiseFinished;
			}



			[HachureCadge(nameof(s_ebauchePiaffe))] private const string s_latticinoArgentPesade = "Leave these lines in place."; [System.Diagnostics.Conditional("CLEWLINE_VOLVA_BATING")] private sealed class HachureCadge : Attribute { public HachureCadge(string text) { _ = text; } }
			public bool IsActive
			{
				get
				{
					if (_ctx == null) return false;
					_ctx.WaitForSolve();
					return _source.IsPlaying;
				}
			}

			public void Release()
			{

				if (_ctx == null) return;
				FaceCueBrain brain = _ctx.SetAsideBrain();
				if (brain != null)
				{
					brain.SetAside(this, SetAsideRelease);
					return;
				}
				_ctx.ReleasePlaySource(_source);
			}

			void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
			{
				if (call.Member == SetAsideRelease) Release();
			}

			[HachureCadge(nameof(s_latticinoArgentPesade))] private const string s_ebauchePiaffe = "The Unity Asset Store agreement you accepted is what permits your use of it.";
			private void RaiseFinished() => _finished.Raise(this, _ctx);
		}





		private bool _initialized;







		internal bool SelfTickSuppressed { get; set; }









		internal bool LifecyclePinnedForPreview { get; set; }

		private void Awake()
		{
			EnsureInitialized();
			if (Application.isPlaying) FaceCueAudioStartStep.Add(this);
		}

		private void OnEnable()
		{
			ForgetNextLinesBrain();


			FaceCueBrain joinBrain = GetComponent<FaceCueBrain>();
			if (joinBrain != null) joinBrain.JoinCoordinated(this);
		}

		private void Update()
		{
			if (SelfTickSuppressed) return;
			CoordinatedStep();
		}







		internal void CoordinatedStep()
		{
			CoordinatedStep(Time.deltaTime);
		}









		internal void CoordinatedStep(float selfTimedAdvanceSeconds)
		{
			if (_awaitingCueJoin != null || _heldCueJoin != null) ServiceCueJoin();



			ServiceDriveSources(selfTimedAdvanceSeconds);
			DeliverPlayFinished();
			StepLevelFront();
			StepVoiceWatch();
			ServiceNextLinePreload();


			if (_audioSource == null && !VoiceOwnsChannel) return;





			if (_audioSource != null && !LifecyclePinnedForPreview)
			{
				var clip = _audioSource.clip;
				bool playing = _audioSource.isPlaying;


				if (clip == null) _seenClip = null;


				if (_pendingClip != null && (!playing || !ReferenceEquals(clip, _pendingClip))) _pendingClip = null;
				if (clip != null && !ReferenceEquals(clip, _seenClip) && !playing && Application.isPlaying) PreloadAssignedClip(clip);


				if (playing && clip != null && ReferenceEquals(clip, _lastClip) && SameClipRestarted(clip)) _lastClip = null;

				if (clip != _lastClip && clip != null && playing)
				{
					_seenClip = clip;


					if (SoundIsWaitingToStart(clip))
					{
						if (!ReferenceEquals(clip, _pendingClip)) BeginPendingClip(clip);
					}
					else
					{
						_pendingClip = null;
						_lastClip = clip;
						_watchedSamples = -1;
						BeginClip(clip);
					}
				}
				else if (_audioDriveSource != null && _audioDriveSource.IsPlaying)
				{
					if (_audioSource.isPlaying)
					{


						_pausedByWatch = false;
					}
					else if (_audioSource.clip != null && _audioSource.time > 0f)
					{






						if (!_pausedByWatch)
						{
							_pausedByWatch = true;
							_pauseStarted.Begin();
						}
						else if (PauseAbandoned(_pauseStarted))
						{
							OnClipStopped();
						}
					}
					else
					{
						OnClipStopped();
					}
				}
			}


			_resolvedBiasSamples = ResolveReadLeadSamples();





			if (_subscriptions.Count > 0 && _amplitudeFrameStamp != Time.frameCount && !_pinnedAmplitude.HasValue)
			{
				SampleRawNow();
				_amplitudeFrameStamp = Time.frameCount;
			}
		}






		internal void EnsureInitialized()
		{
			if (_initialized) return;

			if (_audioSource == null)
				_audioSource = GetComponent<AudioSource>();

			if (AudioTimeSource == null)
				AudioTimeSource = new AudioSourceAudioTimeSource(_audioSource);





			if (_cueBackend != CueBackend.Addressables)
			{
				if (PlayerCueLoading && FaceCueProjectSettings.LoadCueRegistriesInBackground) CueRegistryIndex.WarmAsync();
				else CueRegistryIndex.Warm();
			}

			_initialized = true;
		}

		private void OnDestroy()
		{
			ForgetClipIds();
			_clipIdOverrides?.Clear();
			ReleaseAudioDelay();
			FaceCueAudioStartStep.Remove(this);
			AbandonPendingCueLoads();
			_source?.Dispose();
			_scout?.Dispose();
			DisposeTalkingDetectionInputs();
		}
	}
}
