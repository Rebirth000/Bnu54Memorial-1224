// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue
{










	/// <summary>
	/// Track mixer for <see cref="FaceCuePhonemeTrack"/>. Picks the dominant clip
	/// each frame, owns the track's phoneme drive source on the bound character,
	/// and feeds it clip identity plus clip-local time.
	/// </summary>
	public class FaceCuePhonemeMixerBehaviour : PlayableBehaviour
	{
		private const float WeightEpsilon = 1e-4f;


		internal FaceCuePhonemeTrack Track;

		private SpeakerContext _speaker;
		private SpeechDriver _speech;
		private PhonemeDriveSource _source;
		private SettableAudioTimeSource _settable;
		private ExtrapolatedAudioClock _clock;
		private int _activeInput = -1;


		private bool _activeCuesPending;




		private struct SoundCandidate
		{
			public TimelineClip Clip;
			public AudioSource Source;
			public AudioClip Audio;
			public string ClipId;
		}

		private const double SoundMatchReach = 0.25;

		private TimelineSoundAnchor _anchor;
		private readonly List<SoundCandidate> _candidates = new List<SoundCandidate>(4);
		private PlayableAsset _candidatesAsset;
		private TimelineClip _soundClip;

		/// <inheritdoc />
		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			var brain = playerData as FaceCueBrain;
			var speaker = brain != null ? brain.Speaker : null;
			if (speaker == null)
			{
				ReleaseActive();
				return;
			}


			if (!ReferenceEquals(speaker, _speaker))
			{
				TearDown();
				_speaker = speaker;
				_speech = brain.Speech;
			}



			int winner = -1;
			float bestWeight = 0f;
			for (int i = 0; i < playable.GetInputCount(); i++)
			{
				float w = playable.GetInputWeight(i);
				if (w <= WeightEpsilon) continue;
				if (winner >= 0 && w <= bestWeight + WeightEpsilon) continue;
				winner = i;
				bestWeight = w;
			}

			if (winner < 0)
			{
				ReleaseActive();
				return;
			}

			var input = (ScriptPlayable<FaceCuePhonemeClipBehaviour>)playable.GetInput(winner);




			if (Application.isPlaying && playable.GetGraph().IsPlaying() && input.GetBehaviour().AtEnd(input))
			{
				ReleaseActive();
				return;
			}

			float localTime = (float)input.GetTime();
			var director = playable.GetGraph().GetResolver() as PlayableDirector;
			bool graphPlaying = playable.GetGraph().IsPlaying();

			if (winner != _activeInput)
			{
				var clip = input.GetBehaviour();
				clip.Resolve(_speaker, _speech, out var phoneme, out var emotion);

				EnsureSource();
				_clock.Clear();
				_settable.AudioTime = localTime;
				BeginSoundReading(director, clip);
				NameOutputDelay();



				_speaker.BeginExternalUtteranceWithData(_source, phoneme, emotion,
					clip.DisplayName, clip.LookupClipId, reanchor: _activeInput >= 0);
				_activeInput = winner;
				_activeCuesPending = clip.CuesPending;
				return;
			}

			if (_activeCuesPending)
			{
				var clip = input.GetBehaviour();
				clip.Resolve(_speaker, _speech, out var phoneme, out var emotion);
				if (!clip.CuesPending)
				{
					_activeCuesPending = false;
					_speaker.BeginExternalUtteranceWithData(_source, phoneme, emotion,
						clip.DisplayName, clip.LookupClipId, reanchor: false);
				}
			}

			float correction = ReadSound(director, graphPlaying);
			NameOutputDelay();




			if (director != null && director.timeUpdateMode != DirectorUpdateMode.DSPClock)
			{
				_clock.Clear();
				_settable.AudioTime = localTime - correction;
				return;
			}
			float rate = graphPlaying ? 1f : 0f;
			_clock.SelfCorrecting = _speaker.SelfCorrectingAudioClock;
			_settable.AudioTime = _clock.Current(localTime, rate, FaceCueTime.Realtime) - correction;
		}


		internal TimelineSoundAnchor SoundReading => _anchor;


		private void BeginSoundReading(PlayableDirector director, FaceCuePhonemeClipBehaviour clip)
		{
			_soundClip = null;
			_anchor?.End();
			if (!Application.isPlaying || director == null || clip.TrackClip == null || !FollowsSound) return;
			CacheSoundCandidates(director);

			double now = director.time;
			double start = clip.TrackClip.start;
			string id = clip.LookupClipId;
			int best = -1;
			double bestGap = SoundMatchReach;
			for (int i = 0; i < _candidates.Count; i++)
			{
				var c = _candidates[i];
				if (now < c.Clip.start || now >= c.Clip.end) continue;
				if (!string.IsNullOrEmpty(id) && c.ClipId == id)
				{
					best = i;
					break;
				}
				double gap = System.Math.Abs(c.Clip.start - start);
				if (gap <= bestGap)
				{
					bestGap = gap;
					best = i;
				}
			}
			if (best < 0) return;

			var found = _candidates[best];
			var asset = found.Clip.asset as AudioPlayableAsset;
			_soundClip = found.Clip;

			if (_anchor == null) _anchor = _speaker.TakeSoundAnchor();
			_anchor.Begin(found.Source, found.Audio, asset != null && asset.loop, (float)found.Clip.timeScale, found.Clip.clipIn,
				_speaker.TimelineSoundSearchAccurate);
		}



		private void NameOutputDelay() =>
			_settable.OutputDelay = _soundClip != null ? SpeakerContext.AudioTrackOutputDelay((float)_soundClip.timeScale) : 0f;


		private bool FollowsSound =>
			_speaker.TimelineSoundFollow == TimelineSoundFollow.Sound && (Track == null || Track.FollowSound);

		private float ReadSound(PlayableDirector director, bool playing)
		{


			if (!FollowsSound)
			{
				_soundClip = null;
				_anchor?.End();
				return 0f;
			}
			if (_soundClip == null || director == null) return 0f;
			double audioLocal = (director.time - _soundClip.start) * _soundClip.timeScale + _soundClip.clipIn;
			_anchor.Observe(audioLocal, playing, _speaker.TimelineSoundReading, _speaker.SelfCorrectingAudioClock);
			return _anchor.Correction;
		}


		private void CacheSoundCandidates(PlayableDirector director)
		{
			var asset = director.playableAsset;
			if (ReferenceEquals(asset, _candidatesAsset)) return;
			_candidatesAsset = asset;
			_candidates.Clear();
			if (!(asset is TimelineAsset timeline)) return;

			foreach (var track in timeline.GetOutputTracks())
			{
				if (!(track is AudioTrack) || track.muted) continue;
				var source = director.GetGenericBinding(track) as AudioSource;
				if (source == null) continue;
				foreach (var timelineClip in track.GetClips())
				{
					var audio = timelineClip.asset as AudioPlayableAsset;
					if (audio == null || audio.clip == null) continue;
					_candidates.Add(new SoundCandidate
					{
						Clip = timelineClip,
						Source = source,
						Audio = audio.clip,
						ClipId = audio.clip.name,
					});
				}
			}
		}

		/// <inheritdoc />
		public override void OnPlayableDestroy(Playable playable)
		{
			TearDown();
		}

		private void EnsureSource()
		{
			if (_source != null) return;


			_settable = new SettableAudioTimeSource { Continuous = true };

			_clock = new ExtrapolatedAudioClock(ExtrapolatedAudioClock.CurrentDspBufferSeconds())
			{
				ReadsTrailTheAudio = false,
			};




			_source = _speaker.RegisterExternalDriveSource("phoneme track", requiresFeedLiveness: false);
			_source.TimeSource = _settable;
		}

		private void ReleaseActive()
		{
			if (_activeInput < 0) return;
			_activeInput = -1;
			_activeCuesPending = false;
			_soundClip = null;
			_anchor?.End();
			if (_source != null && _speaker != null)
				_speaker.ReleaseExternalUtterance(_source);
		}

		private void TearDown()
		{
			ReleaseActive();
			if (_source != null && _speaker != null)
				_speaker.UnregisterExternalDriveSource(_source);
			_source = null;
			_settable = null;
			_clock = null;
			if (_anchor != null) _speaker.HandBackSoundAnchor(_anchor);
			_anchor = null;
			_soundClip = null;
			_speaker = null;
			_speech = null;
		}
	}
}
#endif
