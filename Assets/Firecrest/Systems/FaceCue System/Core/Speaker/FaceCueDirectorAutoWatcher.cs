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
	/// Experimental self-discovering variant of <see cref="FaceCueDirectorWatcher"/>.
	/// Attach to a character: every <see cref="PlayableDirector"/> in the scene
	/// whose Timeline binds this character's voice <see cref="AudioSource"/> on an
	/// audio track drives the face automatically, no per-cutscene setup.
	/// </summary>
	/// <remarks>
	/// <para>
	/// It finds directors by searching the scene when it is enabled and again every few seconds, and
	/// at once when you call <see cref="RefreshDirectors"/>. So a director created and played between
	/// two searches starts driving the face a few seconds late. For a cutscene that must be picked up on
	/// its first frame, use <see cref="FaceCueDirectorWatcher"/>, or call <see cref="RefreshDirectors"/>
	/// after creating the director.
	/// </para>
	/// <para>
	/// It also finds every Timeline that animates this character's face, whether or not it plays the voice, so
	/// Other Animation on Auto builds on that animation while the Timeline plays.
	/// </para>
	/// <para>
	/// When several directors play this character at once, the most recently started clip wins, and the
	/// face goes back to the others as it ends. A Timeline nested inside another is found like any other
	/// director.
	/// </para>
	/// <para>
	/// With FMOD for Unity in the project, a Timeline whose FMOD Event Track plays on this character
	/// through its FaceCue FMOD Bridge is found as well, whether or not the character has an Audio Source,
	/// and followed as <see cref="FaceCueDirectorWatcher"/> follows one.
	/// </para>
	/// </remarks>
	[DefaultExecutionOrder(-200)]
	[HelpURL("https://facecue.net/help/director-auto-watcher")]
	public class FaceCueDirectorAutoWatcher : MonoBehaviour
	{

		internal const float ScanIntervalSeconds = 3f;

		[Tooltip("The character's Speaker Context. Leave it empty to use one on the same object.")]
		[SerializeField] private SpeakerContext _speaker;

		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;


		private readonly List<DirectorWatchLane> _lanes = new List<DirectorWatchLane>(2);
		private float _nextScanTime;


		private readonly List<IDirectorTrackLane> _trackLanes = new List<IDirectorTrackLane>(1);



		private sealed class FaceEntry
		{
			public PlayableDirector Director;

			public FaceCueResolver Resolver;

			public bool Playing;
			public bool Reported;
		}

		private readonly List<FaceEntry> _faceEntries = new List<FaceEntry>(2);

		/// <summary>The speaker this watcher drives.</summary>
		public SpeakerContext Speaker
		{
			get => _speaker;
			set
			{
				if (_speaker == value) return;
				DisposeLanes();
				WithdrawFaceEntries();
				_speaker = value;
				_nextScanTime = 0f;
			}
		}


		internal FaceCueResolver FaceResolver
		{
			get
			{
				var speaker = _speaker != null ? _speaker : GetComponent<SpeakerContext>();
				return speaker != null ? speaker.GetComponent<FaceCueResolver>() : GetComponent<FaceCueResolver>();
			}
		}

		/// <summary>
		/// Re-runs director discovery now instead of waiting for the next scan.
		/// Call after creating a director that must start driving immediately.
		/// </summary>
		public void RefreshDirectors() => _nextScanTime = 0f;


		internal int LaneCount => _lanes.Count;


		internal DirectorWatchLane GetLane(int index) => _lanes[index];

		private void OnEnable()
		{
			if (_speaker == null)
				_speaker = GetComponent<SpeakerContext>();
			_nextScanTime = 0f;
		}

		private void OnDisable()
		{
			DisposeLanes();
			WithdrawFaceEntries();
		}

		private void Update()
		{
			if (_speaker == null) return;

			if (FaceCueTime.UnscaledTime >= _nextScanTime)
			{
				_nextScanTime = FaceCueTime.UnscaledTime + ScanIntervalSeconds;
				ScanDirectors();
			}
			ReportFaceAnimation();

			for (int i = _lanes.Count - 1; i >= 0; i--)
			{
				var lane = _lanes[i];
				if (lane.Director == null)
				{
					lane.Dispose();
					_lanes.RemoveAt(i);
					continue;
				}
				lane.Verbose = _verbose;
				lane.Step();
			}

			for (int i = _trackLanes.Count - 1; i >= 0; i--)
			{
				var lane = _trackLanes[i];
				if (lane.Director == null)
				{
					lane.Dispose();
					_trackLanes.RemoveAt(i);
					continue;
				}
				lane.Verbose = _verbose;
				lane.Step();
			}
		}




		private void ScanDirectors()
		{



#if UNITY_6000_6_OR_NEWER
			var directors = FindObjectsByType<PlayableDirector>();
#elif UNITY_2022_2_OR_NEWER
			var directors = FindObjectsByType<PlayableDirector>(FindObjectsSortMode.None);
#else
			var directors = FindObjectsOfType<PlayableDirector>();
#endif
			ScanFaceDirectors(directors);
			ScanTrackKinds(directors);

			var voice = _speaker.AudioSource;
			if (voice == null)
			{
				DisposeAudioLanes();
				return;
			}

			for (int d = 0; d < directors.Length; d++)
			{
				var director = directors[d];
				if (HasLaneFor(director)) continue;
				if (!BindsVoice(director, voice)) continue;

				_lanes.Add(new DirectorWatchLane(director, _speaker, this, _verbose));
				if (_verbose)
					Debug.Log("[FaceCue] Auto watcher on " + name + " found director '" +
					          director.name + "'.", this);
			}


			for (int i = _lanes.Count - 1; i >= 0; i--)
			{
				var director = _lanes[i].Director;
				if (director != null && BindsVoice(director, voice)) continue;
				_lanes[i].Dispose();
				_lanes.RemoveAt(i);
			}
		}

		private bool HasLaneFor(PlayableDirector director)
		{
			for (int i = 0; i < _lanes.Count; i++)
				if (ReferenceEquals(_lanes[i].Director, director)) return true;
			return false;
		}

		private static bool BindsVoice(PlayableDirector director, AudioSource voice)
		{
			var asset = director.playableAsset as TimelineAsset;
			if (asset == null) return false;


			int count = asset.outputTrackCount;
			for (int i = 0; i < count; i++)
			{
				TrackAsset track = asset.GetOutputTrack(i);
				if (!(track is AudioTrack)) continue;
				if (ReferenceEquals(director.GetGenericBinding(track) as AudioSource, voice))
					return true;
			}
			return false;
		}



		private void ScanTrackKinds(PlayableDirector[] directors)
		{
			if (DirectorTrackKinds.Count == 0 && _trackLanes.Count == 0) return;

			for (int d = 0; d < directors.Length; d++)
			{
				var director = directors[d];
				var asset = director.playableAsset as TimelineAsset;
				if (asset == null) continue;

				int count = asset.outputTrackCount;
				for (int i = 0; i < count; i++)
				{
					TrackAsset track = asset.GetOutputTrack(i);
					if (track is AudioTrack) continue;
					if (!DirectorTrackKinds.TryResolve(director, track, out var kind, out var voiced)) continue;
					if (!ReferenceEquals(voiced, _speaker) || HasTrackLaneFor(director, kind)) continue;

					_trackLanes.Add(kind.CreateLane(director, _speaker, this, _verbose));
					if (_verbose)
						Debug.Log("[FaceCue] Auto watcher on " + name + " found director '" + director.name +
						          "' (" + kind.GetType().Name + ").", this);
				}
			}

			for (int i = _trackLanes.Count - 1; i >= 0; i--)
			{
				var lane = _trackLanes[i];
				if (lane.Director != null && StillVoices(lane)) continue;
				lane.Dispose();
				_trackLanes.RemoveAt(i);
			}
		}

		private bool HasTrackLaneFor(PlayableDirector director, DirectorTrackKind kind)
		{
			for (int i = 0; i < _trackLanes.Count; i++)
				if (ReferenceEquals(_trackLanes[i].Director, director) && ReferenceEquals(_trackLanes[i].Kind, kind))
					return true;
			return false;
		}

		private bool StillVoices(IDirectorTrackLane lane)
		{
			var asset = lane.Director.playableAsset as TimelineAsset;
			if (asset == null) return false;
			int count = asset.outputTrackCount;
			for (int i = 0; i < count; i++)
			{
				TrackAsset track = asset.GetOutputTrack(i);
				if (track is AudioTrack) continue;
				if (DirectorTrackKinds.TryResolve(lane.Director, track, out var kind, out var voiced)
				    && ReferenceEquals(kind, lane.Kind) && ReferenceEquals(voiced, _speaker))
					return true;
			}
			return false;
		}

		private void DisposeLanes()
		{
			DisposeAudioLanes();
			for (int i = 0; i < _trackLanes.Count; i++)
				_trackLanes[i].Dispose();
			_trackLanes.Clear();
		}

		private void DisposeAudioLanes()
		{
			for (int i = 0; i < _lanes.Count; i++)
				_lanes[i].Dispose();
			_lanes.Clear();
		}


		private void ScanFaceDirectors(PlayableDirector[] directors)
		{
			var resolver = FaceResolver;
			for (int i = _faceEntries.Count - 1; i >= 0; i--)
			{
				var entry = _faceEntries[i];
				if (entry.Director != null && entry.Resolver == resolver
				    && TimelineFaceAnimation.AnimatesCharacter(entry.Director, resolver)) continue;
				Withdraw(entry);
				_faceEntries.RemoveAt(i);
			}
			if (resolver == null) return;

			for (int d = 0; d < directors.Length; d++)
			{
				var director = directors[d];
				if (HasFaceEntryFor(director) || !TimelineFaceAnimation.AnimatesCharacter(director, resolver)) continue;
				_faceEntries.Add(new FaceEntry { Director = director, Resolver = resolver });
				if (_verbose)
					Debug.Log("[FaceCue] Auto watcher on " + name + " found director '" + director.name +
					          "' animating the character.", this);
			}
		}



		private void ReportFaceAnimation()
		{
			for (int i = _faceEntries.Count - 1; i >= 0; i--)
			{
				var entry = _faceEntries[i];
				if (entry.Director == null)
				{
					Withdraw(entry);
					_faceEntries.RemoveAt(i);
					continue;
				}

				bool playing = entry.Director.state == PlayState.Playing;
				if (playing == entry.Playing) continue;
				entry.Playing = playing;
				if (!playing)
				{
					Withdraw(entry);
					continue;
				}

				string clip = TimelineFaceAnimation.FaceClipFor(entry.Director, entry.Resolver);
				if (clip == null || entry.Resolver == null) continue;
				entry.Resolver.ReportTimelineAnimation(entry, true, clip);
				entry.Reported = true;
			}
		}

		private bool HasFaceEntryFor(PlayableDirector director)
		{
			for (int i = 0; i < _faceEntries.Count; i++)
				if (ReferenceEquals(_faceEntries[i].Director, director)) return true;
			return false;
		}

		private static void Withdraw(FaceEntry entry)
		{
			if (entry.Reported && entry.Resolver != null) entry.Resolver.ReportTimelineAnimation(entry, false, null);
			entry.Reported = false;
		}

		private void WithdrawFaceEntries()
		{
			for (int i = 0; i < _faceEntries.Count; i++)
				Withdraw(_faceEntries[i]);
			_faceEntries.Clear();
		}
	}
}
#endif
