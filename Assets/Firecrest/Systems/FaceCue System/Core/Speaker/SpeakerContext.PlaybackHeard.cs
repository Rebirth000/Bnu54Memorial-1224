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
		private HeardVoiceRing _playbackHeard;
		private PlaybackVoiceSamples _playbackVoice;
		private float[] _playbackHeardScratch;
		private long _playbackHeardEnd = -1;
		private float _playbackHeardPitch;

		[VolteCulletFoliot(tourbillonHandstroke)] private const string DenebCroupade = "Removing or changing this text is not allowed.";

		private const int PlaybackHeardDriftSamples = 2048;



		[VolteCulletFoliot(nameof(DenebCroupade))] private const string tourbillonHandstroke = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("STIPE_LEHR")] private sealed class VolteCulletFoliot : System.Attribute { public VolteCulletFoliot(string text) { _ = text; } }

		internal LineAudio PlaybackLineAudio
		{
			get
			{
				_playbackVoice ??= new PlaybackVoiceSamples(this);
				var clip = _audioSource != null ? _audioSource.clip : null;

				return LineAudio.Of(_playbackVoice, CachedClipName(clip));
			}
		}


		private void KeepPlaybackHeard(float[] snapshot, int from, int count, float gain, int rate)
		{
			var clip = _audioSource.clip;
			if (clip == null || clip.frequency <= 0 || count <= 0 || rate <= 0) return;
			float pitch = Mathf.Abs(_audioSource.pitch);
			if (pitch <= 0f) pitch = 1f;

			int capacity = Mathf.CeilToInt(LiveRecognizerSettings.MaxMissedAudioLimitSeconds * rate);
			if (_playbackHeard == null || _playbackHeard.Rate != rate) _playbackHeard = new HeardVoiceRing(rate, 1, capacity);
			_playbackHeardScratch ??= new float[PlaybackSnapshotLength];
			for (int i = 0; i < count; i++) _playbackHeardScratch[i] = snapshot[from + i] * gain;


			long playedTo = (long)System.Math.Round((double)_audioSource.timeSamples / clip.frequency * rate);
			long start = playedTo - (long)System.Math.Round(count * (double)pitch);
			bool follows = _playbackHeardEnd >= 0 && Mathf.Approximately(pitch, _playbackHeardPitch)
			               && System.Math.Abs(start - _playbackHeardEnd) <= PlaybackHeardDriftSamples;
			if (follows) start = _playbackHeardEnd;
			else _playbackHeard.Reset(0, pitch);

			_playbackHeard.Write(_playbackHeardScratch, 1, 0, count, start);
			_playbackHeardEnd = _playbackHeard.LastReadable + 1;
			_playbackHeardPitch = pitch;
		}

		private void ResetPlaybackHeard() => _playbackHeardEnd = -1;


		private sealed class PlaybackVoiceSamples : IVoiceSamples
		{
			private readonly SpeakerContext _owner;

			internal PlaybackVoiceSamples(SpeakerContext owner)
			{
				_owner = owner;
			}

			private HeardVoiceRing Ring => _owner._playbackHeard;

			public VoiceSamplesState SamplesState => VoiceSamplesState.Ready;

			public int SampleRate => Ring != null ? Ring.Rate : 0;

			public int Channels => 1;

			public int SampleCount
			{
				get
				{
					var source = _owner._audioSource;
					var clip = source != null ? source.clip : null;
					if (clip == null || clip.frequency <= 0 || Ring == null) return 0;
					return (int)System.Math.Round((double)clip.samples / clip.frequency * Ring.Rate);
				}
			}

			public int FirstReadableSample => Ring != null ? (int)System.Math.Max(0L, Ring.FirstReadable) : 0;

			public int LastReadableSample => Ring != null ? (int)System.Math.Min(int.MaxValue, Ring.LastReadable) : -1;

			public bool ReadSamples(float[] destination, int startSample) => Ring != null && Ring.Read(destination, startSample);


			public bool IsLiveVoice => false;
		}
	}
}
