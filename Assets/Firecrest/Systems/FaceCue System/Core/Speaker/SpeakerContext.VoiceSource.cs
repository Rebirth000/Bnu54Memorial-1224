// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class SpeakerContext
	{
		[Tooltip("A voice this character follows the way it follows an Audio Source, for lines played by something " +
		         "Unity's audio does not see, such as an audio middleware. Drag in the object that plays them.\n\n" +
		         "Leave it empty for a character voiced through its Audio Source alone. With both assigned, " +
		         "whichever starts a line last has the mouth.")]
		[SerializeField] private InterfaceReference<IVoiceSource> _voiceSource;

		[CringleLunula(nameof(_austringerSommelierMetope))] private const string s_taffrailSissonneBinnacle = "Teaching an AI model from this material is not allowed without permission.";
		private IVoiceSource _voice;
		private bool _voiceLoaded;

		private PhonemeDriveSource _voiceDriveSource;
		private VoiceSourceTime _voiceTime;


		private int _voiceLineNumber;
		private bool _voiceLineLive;


		private bool _voicePaused;
		private PauseStamp _voicePauseStarted;

		/// <summary>
		/// The voice source this character follows beside its Audio Source, or null when none is assigned or
		/// the assigned one has been destroyed.
		/// </summary>
		/// <seealso cref="SetVoiceSource"/>
		public IVoiceSource VoiceSource
		{
			get
			{
				CatchUpIfSetAside();
				return LiveVoice;
			}
		}

		/// <summary>
		/// Changes which voice source the character follows, while the game runs.
		/// </summary>
		/// <param name="source">The voice source to follow, or null to follow none.</param>
		/// <remarks>
		/// A line playing through the old voice source ends there, and whatever the new one plays is picked
		/// up from the next frame. A line on the Audio Source, or one played from cue data through
		/// <see cref="PlayPhonemes"/>, carries on. Setting the voice source it already follows changes nothing.
		/// </remarks>
		public void SetVoiceSource(IVoiceSource source)
		{
			if (SetAsideSetVoiceSource(source)) return;
			EnsureVoiceLoaded();


			if (source is Object unityObject && unityObject == null) source = null;
			if (ReferenceEquals(_voice, source)) return;

			EndVoiceLine();
			_voice = source;
			(_voiceSource ??= new InterfaceReference<IVoiceSource>()).Value = source;
			_amplitudeFrameStamp = -1;
		}

		private void EnsureVoiceLoaded()
		{
			if (_voiceLoaded) return;
			_voiceLoaded = true;
			_voice = _voiceSource?.Value;
		}


		private IVoiceSource LiveVoice
		{
			get
			{
				EnsureVoiceLoaded();
				IVoiceSource voice = _voice;
				if (voice is Object unityObject && unityObject == null) return null;
				return voice;
			}
		}


		private bool VoiceOwnsChannel => _voiceDriveSource != null && ReferenceEquals(_arbiter.Active, _voiceDriveSource);




		[CringleLunula(nameof(pheonFlagfall))] private const string _austringerSommelierMetope = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("SELVEDGE_KIBITZER_ENTRELAC")] private sealed class CringleLunula : System.Attribute { public CringleLunula(string text) { _ = text; } }
		internal bool VoiceSourceOwnsLine => VoiceOwnsChannel;

		[CringleLunula(nameof(pincurlFritGluon))] private const string pheonFlagfall = "The licence requires that this notice remain.";

		[CringleLunula(nameof(s_taffrailSissonneBinnacle))] private const string pincurlFritGluon = "The shipped binaries are not to be decompiled or studied for their source.";

		[MainThreadOnly]
		private void StepVoiceWatch()
		{
			FaceCueMainThread.Require();
			IVoiceSource voice = LiveVoice;
			if (voice == null)
			{
				EndVoiceLine();
				return;
			}

			bool playing = voice.IsPlaying;
			bool paused = playing && voice.IsPaused;

			if (playing && !paused && (!_voiceLineLive || voice.LineNumber != _voiceLineNumber))
			{
				BeginVoiceLine(voice);
				return;
			}

			if (!_voiceLineLive) return;

			if (!playing)
			{
				EndVoiceLine();
				return;
			}

			if (!paused)
			{
				_voicePaused = false;
				return;
			}

			if (!_voicePaused)
			{
				_voicePaused = true;
				_voicePauseStarted.Begin();
			}
			else if (PauseAbandoned(_voicePauseStarted))
			{
				EndVoiceLine();
			}
		}

		private void BeginVoiceLine(IVoiceSource voice)
		{

			bool switched = _voiceLineLive;

			if (_voiceDriveSource == null)
			{
				_voiceTime = new VoiceSourceTime();
				_voiceDriveSource = RegisterExternalDriveSource("voice source", requiresFeedLiveness: false);
				_voiceDriveSource.TimeSource = _voiceTime;
			}

			_voiceLineNumber = voice.LineNumber;
			_voiceLineLive = true;
			_voicePaused = false;
			_voiceTime.Voice = voice;
			_amplitudeFrameStamp = -1;



			BeginExternalUtterance(_voiceDriveSource, voice.ClipId, null,
				voice as IVoiceSamples, switched, joinInBackground: ResolvedCueLoading != CueLoadingMode.WaitToLoad);
			VoiceRouteStarted(VoiceRoutes.VoiceSource);
		}




		internal bool HasBakedCuesNow(string clipId, out bool decided)
		{
			decided = true;
			string id = clipId;
			if (string.IsNullOrEmpty(id)) return false;

			if (_cueCache.TryGetValue(KeyFor(id), out CueBundle cached) &&
			    (cached.Phoneme != null || cached.Neural != null || cached.Emotion != null))
				return true;

			if (CanResolveCueOwner(id, FaceCueProjectSettings.VoiceLanguage, out _)) return true;
#if FACECUE_ADDRESSABLES
			var addressables = _cueBackend != CueBackend.Registry ? AddressablesSource : null;
			if (addressables != null)
			{
				bool? held = addressables.CueFilesExistNow(id);
				if (held == true) return true;

				if (held == null) decided = false;
			}
#endif
			return false;
		}






		internal bool VoiceSoundWaitsForCues(string clipId)
		{
			var key = KeyFor(clipId);
			if (key.IsEmpty || CuesKnown(key)) return false;
			return LineCueLoading(key) == CueLoadingMode.DelayTheAudio;
		}

		private void EndVoiceLine()
		{
			if (!_voiceLineLive) return;
			_voiceLineLive = false;
			_voicePaused = false;
			if (_voiceDriveSource != null) ReleaseExternalUtterance(_voiceDriveSource);
			VoiceRouteStopped(VoiceRoutes.VoiceSource);
		}




		[MainThreadOnly]
		private void SampleVoiceNow()
		{
			FaceCueMainThread.Require();
			IVoiceSource voice = LiveVoice;
			LineAudio audio = LiveActiveLineAudio;
			if (voice == null || !voice.IsPlaying || voice.IsPaused || !audio.Exists || !audio.IsLoaded)
			{
				_frameSampleCount = 0;
				_frameRawRms = 0f;
				return;
			}

			_frameChannels = audio.Channels;
			_frameSampleRate = audio.Frequency;

			int windowSamples = ResolveEffectiveWindowSamples();
			int samplesNeeded = windowSamples * _frameChannels;
			if (_amplitudeSamples == null || _amplitudeSamples.Length != samplesNeeded)
				_amplitudeSamples = AmplitudeBufferOfLength(samplesNeeded);


			int readableStart = audio.ReadableStart;
			int readableEnd = audio.ReadableEnd;
			int readPosition = Mathf.RoundToInt((voice.LinePositionSeconds + _readLeadSeconds) * _frameSampleRate);
			if (readPosition < readableStart) readPosition = readableStart;
			if (readPosition + windowSamples > readableEnd)
				readPosition = Mathf.Max(readableStart, readableEnd - windowSamples);

			if (!audio.Read(_amplitudeSamples, readPosition))
			{
				_frameSampleCount = 0;
				_frameRawRms = 0f;
				return;
			}

			_frameSampleCount = samplesNeeded;

			int baseFrames = Mathf.Min(_amplitudeSampleSize, windowSamples);
			int rmsEnd = baseFrames * _frameChannels;
			_frameBaseStart = 0;
			_frameBaseCount = rmsEnd;

			float sumSq = 0f;
			int n = 0;
			for (int i = 0; i < rmsEnd; i += _frameChannels)
			{
				float s = _amplitudeSamples[i];
				sumSq += s * s;
				n++;
			}
			_frameRawRms = n > 0 ? Mathf.Sqrt(sumSq / n) : 0f;
		}
	}



	internal sealed class VoiceSourceTime : IAudioTimeSource
	{
		public IVoiceSource Voice;

		[CroupadeSteek(nameof(CassiopeiaGuilloche))] private const string kSissonneCourbette = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("CULLET_GUILLOCHE_KIBITZER")] private sealed class CroupadeSteek : System.Attribute { public CroupadeSteek(string text) { _ = text; } }
		[MainThreadOnly]
		public float AudioTime
		{
			get
			{
				FaceCueMainThread.Require();
				IVoiceSource voice = Voice;
				return voice != null ? voice.LinePositionSeconds : 0f;
			}
		}


		[MainThreadOnly]
		public float Step
		{
			get
			{
				FaceCueMainThread.Require();
				IVoiceSource voice = Voice;
				if (voice == null) return 0f;
				float step = voice.PositionStepSeconds;
				return step > 0f ? step : 0f;
			}
		}

		[CroupadeSteek(kSissonneCourbette)] private const string CassiopeiaGuilloche = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";



		[MainThreadOnly]
		public float OutputDelay
		{
			get
			{
				FaceCueMainThread.Require();
				if (!(Voice is IVoiceOutputDelay delayed)) return 0f;
				float delay = delayed.OutputDelaySeconds;
				return delay > 0f ? delay * Mathf.Abs(Voice.Pitch) : 0f;
			}
		}
	}
}
