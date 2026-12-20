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




	internal enum LaneAnalysisState
	{

		NoClip,


		UnreadableClip,


		Idle,


		Listening
	}





















	internal sealed class DirectorWatchLane
	{
		private readonly PlayableDirector _director;
		private readonly SpeakerContext _speaker;
		private readonly Object _logContext;


		public bool Verbose;

		private PhonemeDriveSource _source;
		private SettableAudioTimeSource _settable;
		private ExtrapolatedAudioClock _clock;
		private TimelineSoundAnchor _anchor;


		private TimelineClip _activeClip;
		private AudioClip _activeAudioClip;
		private float _activeClipIn;
		private float _activeTimeScale;
		private bool _activeLoop;
		private float _activeSourceLength;


		private TimelineAsset _cachedAsset;
		private AudioSource _cachedBinding;
		private PlayableGraph _cachedGraph;
		private readonly List<AudioTrack> _tracks = new List<AudioTrack>(2);
		private readonly List<TimelineClip[]> _trackClips = new List<TimelineClip[]>(2);
		private double _cachedDuration;
		private double _heldAt = -1.0;
		private bool _forceRefresh = true;

		private const float WeightEpsilon = 1e-4f;



		private const double EndTolerance = 1e-3;


		internal static bool ClockGameTimeForHarness;

		public DirectorWatchLane(PlayableDirector director, SpeakerContext speaker,
			Object logContext, bool verbose)
		{
			_director = director;
			_speaker = speaker;
			_logContext = logContext;
			Verbose = verbose;
		}


		public PlayableDirector Director => _director;


		public SpeakerContext Speaker => _speaker;


		public bool IsDriving => _source != null && _source.IsPlaying;


		public string ActiveClipDisplayName => _activeClip != null ? _activeClip.displayName : null;


		public float LastFedTime => _settable != null ? _settable.AudioTime : 0f;


		public int BoundTrackCount => _tracks.Count;






		public LaneAnalysisState AnalysisState
		{
			get
			{
				if (_speaker == null) return LaneAnalysisState.NoClip;
				if (_speaker.ActiveAudioClip == null) return LaneAnalysisState.NoClip;
				if (!_speaker.CanReadClipOrPlayback) return LaneAnalysisState.UnreadableClip;
				return _speaker.HasAnalysisFloor && _speaker.AnalysisFloor.IsServing
					? LaneAnalysisState.Listening
					: LaneAnalysisState.Idle;
			}
		}


		public void MarkTracksStale() => _forceRefresh = true;






		public void Step()
		{
			if (_director == null || _speaker == null)
			{
				EndActiveClip();
				return;
			}

			WarnDspClockWhileRecording();
			RefreshTrackCacheIfNeeded();

			var winner = PickWinner();
			if (winner == null)
			{
				EndActiveClip();
				return;
			}

			if (!ReferenceEquals(winner, _activeClip))
				BeginActiveClip(winner);
			else
				FeedTime(false);
		}



		private bool _warnedDspWhileRecording;

		private void WarnDspClockWhileRecording()
		{
			if (_warnedDspWhileRecording || Time.captureDeltaTime <= 0f
			    || _director.timeUpdateMode != DirectorUpdateMode.DSPClock) return;
			_warnedDspWhileRecording = true;
			FaceCueConsole.Warning(
				"DSP Clock Timeline in a Fixed-Rate Recording for Director " + FaceCueConsole.Value(_director.name) + ".",
				"A recording that moves the game on one frame at a time, such as the Unity Recorder on Constant playback, " +
				"does not move a Timeline on DSP Clock with it, so the Timeline and its own sound come apart in the recorded " +
				"file. Set the Playable Director's Update Method to Game Time for recording.",
				_logContext);
		}





		public void Dispose()
		{
			FaceCueDirectorFeedStep.Remove(this);
			_activeClip = null;
			if (_source != null && _speaker != null)
				_speaker.UnregisterExternalDriveSource(_source);
			_source = null;
			_settable = null;
			_clock = null;
			_anchor = null;
		}




		private void RefreshTrackCacheIfNeeded()
		{
			var asset = _director.playableAsset as TimelineAsset;
			var binding = _speaker.AudioSource;
			var graph = _director.playableGraph;

			if (!_forceRefresh &&
			    ReferenceEquals(asset, _cachedAsset) &&
			    ReferenceEquals(binding, _cachedBinding) &&
			    FaceCueDirectorWatcher.SameGraph(ref graph, ref _cachedGraph))
				return;




			_forceRefresh = false;
			_cachedAsset = asset;
			_cachedBinding = binding;
			_cachedGraph = graph;
			_cachedDuration = _director.duration;
			_tracks.Clear();
			_trackClips.Clear();

			if (asset == null || binding == null) return;

			foreach (var track in asset.GetOutputTracks())
			{
				if (!(track is AudioTrack audioTrack)) continue;
				if (!ReferenceEquals(_director.GetGenericBinding(track) as AudioSource, binding)) continue;

				var clips = new List<TimelineClip>(4);
				foreach (var clip in audioTrack.GetClips())
					clips.Add(clip);

				_tracks.Add(audioTrack);
				_trackClips.Add(clips.ToArray());
			}



			if (_tracks.Count > 0 && FollowsSound) TimelineSoundAnchor.PrimeCapture(binding);

			if (SpeakerContext.PlayerCueLoading)
				PreloadTrackCues();
		}



		private void PreloadTrackCues()
		{
			for (int t = 0; t < _trackClips.Count; t++)
			{
				var clips = _trackClips[t];
				for (int c = 0; c < clips.Length; c++)
				{
					var audio = clips[c].asset as AudioPlayableAsset;
					if (audio != null && audio.clip != null)
						_speaker.PreloadCuesAsync(audio.clip);
				}
			}
		}



		private TimelineClip PickWinner()
		{
			double time = _director.time;
			if (SpeaksNoLine(time)) return null;

			TimelineClip best = null;
			float bestWeight = 0f;
			double bestStart = 0.0;

			for (int t = 0; t < _tracks.Count; t++)
			{
				if (_tracks[t].muted) continue;

				var clips = _trackClips[t];
				for (int c = 0; c < clips.Length; c++)
				{
					var clip = clips[c];
					if (time < clip.start || time >= clip.end) continue;

					float weight = (float)(clip.EvaluateMixIn(time) * clip.EvaluateMixOut(time));

					bool better = best == null ||
					              weight > bestWeight + WeightEpsilon ||
					              (weight > bestWeight - WeightEpsilon && clip.start > bestStart);
					if (!better) continue;

					best = clip;
					bestWeight = weight;
					bestStart = clip.start;
				}
			}

			return best;
		}


		private bool SpeaksNoLine(double time)
		{
			if (_director.state != PlayState.Playing)
			{




				if (time <= 0.0 || !_director.gameObject.activeInHierarchy) return true;
			}



			if (_director.extrapolationMode != DirectorWrapMode.Hold) return false;




			if (_cachedDuration <= 0.0 || time < _cachedDuration - EndTolerance) return false;
			if (time == _heldAt) return true;

			double duration = _director.duration;
			if (duration <= 0.0 || time < duration - EndTolerance) return false;
			_heldAt = time;
			return true;
		}

		private void BeginActiveClip(TimelineClip clip)
		{


			bool winnerSwitch = _activeClip != null;

			_activeClip = clip;
			_activeClipIn = (float)clip.clipIn;
			_activeTimeScale = (float)clip.timeScale;

			var asset = clip.asset as AudioPlayableAsset;
			var sourceClip = asset != null ? asset.clip : null;
			_activeLoop = asset != null && asset.loop;
			_activeSourceLength = sourceClip != null ? sourceClip.length : 0f;
			_activeAudioClip = sourceClip;

			EnsureSource();
			_clock.Clear();
			if (FollowsSound) BeginSoundReading();
			else _anchor.End();



			NameOutputDelay();
			_settable.AudioTime = ComputeClipLocalTime();

			string clipId = _speaker.ResolveClipId(sourceClip);
			_speaker.BeginExternalUtterance(_source, clipId, sourceClip, winnerSwitch);
			if (sourceClip != null) _speaker.TimelineVoiceStarted();
			else _speaker.TimelineVoiceStopped();

			if (Verbose)
				Debug.Log("[FaceCue] Director watcher began '" + (clipId ?? "<no clip>") + "' on " +
				          _speaker.name + (winnerSwitch ? " (winner switch)" : ""), _logContext);
		}

		private void EndActiveClip()
		{
			if (_activeClip == null) return;

			_activeClip = null;
			_activeAudioClip = null;
			_anchor?.End();
			if (_source != null && _speaker != null)
				_speaker.ReleaseExternalUtterance(_source);
			if (_speaker != null) _speaker.TimelineVoiceStopped();

			if (Verbose)
				Debug.Log("[FaceCue] Director watcher released its clip on " +
				          (_speaker != null ? _speaker.name : "<gone>") + ".", _logContext);
		}






		public void FeedAfterDirector()
		{
			if (_activeClip == null || _settable == null || _director == null) return;
			double time = _director.time;
			if (SpeaksNoLine(time)) return;
			if (time < _activeClip.start || time >= _activeClip.end) return;
			FeedTime(true);
		}


		internal TimelineSoundAnchor SoundReading => _anchor;

		private bool FollowsSound => _speaker.TimelineSoundFollow == TimelineSoundFollow.Sound;



		private void NameOutputDelay() =>
			_settable.OutputDelay = FollowsSound ? SpeakerContext.AudioTrackOutputDelay(_activeTimeScale) : 0f;

		private void BeginSoundReading() =>
			_anchor.Begin(_speaker.AudioSource, _activeAudioClip, _activeLoop, Mathf.Abs(_activeTimeScale), _activeClipIn,
				_speaker.TimelineSoundSearchAccurate);



		private void FeedTime(bool afterDirector)
		{
			NameOutputDelay();
			float raw = ComputeClipLocalTime();

			if (afterDirector)
			{
				if (!FollowsSound) _anchor.End();
				else
				{
					if (_anchor.State == TimelineSoundAnchor.Reading.Off) BeginSoundReading();
					_anchor.Observe(raw, _director.state == PlayState.Playing, _speaker.TimelineSoundReading,
						_speaker.SelfCorrectingAudioClock);
				}
			}
			float correction = FollowsSound ? _anchor.Correction : 0f;




			if (_director.timeUpdateMode != DirectorUpdateMode.DSPClock && !ClockGameTimeForHarness)
			{
				_clock.Clear();
				_settable.AudioTime = raw - correction;
				return;
			}
			float rate = _director.state == PlayState.Playing ? Mathf.Abs(_activeTimeScale) : 0f;
			_clock.SelfCorrecting = _speaker.SelfCorrectingAudioClock;
			_settable.AudioTime = _clock.Current(raw, rate, FaceCueTime.Realtime) - correction;
		}







		private float ComputeClipLocalTime()
		{
			var clip = _activeClip;
			float local = (float)((_director.time - clip.start) * _activeTimeScale) + _activeClipIn;

			if (_activeLoop && _activeSourceLength > 0f)
				local = Mathf.Repeat(local, _activeSourceLength);

			return local;
		}

		private void EnsureSource()
		{
			if (_source != null) return;


			_settable = new SettableAudioTimeSource { Continuous = true };

			_clock = new ExtrapolatedAudioClock(ExtrapolatedAudioClock.CurrentDspBufferSeconds())
			{
				ReadsTrailTheAudio = false,
			};
			_anchor = new TimelineSoundAnchor();
			_source = _speaker.RegisterExternalDriveSource("director watcher", requiresFeedLiveness: true);
			_source.TimeSource = _settable;

			HookFed(_source, _settable);

			FaceCueDirectorFeedStep.Add(this);
		}



		private static void HookFed(PhonemeDriveSource source, SettableAudioTimeSource settable)
		{
			source.FedHandler = () => source.NotifyFedNow();
			settable.Fed += source.FedHandler;
		}
	}
}
#endif
