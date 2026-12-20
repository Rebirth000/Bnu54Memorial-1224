// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_FMOD && FACECUE_TIMELINE
using System;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Integrations.Fmod
{
















	internal sealed class FmodEventTrackKind : DirectorTrackKind
	{
		internal static readonly FmodEventTrackKind Instance = new FmodEventTrackKind();

		private static readonly HashSet<SpeakerContext> s_noBridgeWarned = new HashSet<SpeakerContext>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void RegisterForPlaySession()
		{
			s_noBridgeWarned.Clear();
			FmodEventTrackLane.ResetForPlaySession();
			DirectorTrackKinds.Register(Instance);
		}

		internal override SpeakerContext SpeakerFor(PlayableDirector director, TrackAsset track)
		{
			if (!(track is FMODEventTrack)) return null;
			var bridge = BridgeFor(director.GetGenericBinding(track) as GameObject);
			return bridge != null ? bridge.Speaker : null;
		}

		internal override IDirectorTrackLane CreateLane(PlayableDirector director, SpeakerContext speaker,
			Object logContext, bool verbose) =>
			new FmodEventTrackLane(director, speaker, logContext, verbose);



		internal static FaceCueFmodBridge BridgeFor(GameObject bound)
		{
			if (bound == null) return null;
			var bridge = bound.GetComponentInParent<FaceCueFmodBridge>();
			if (bridge != null) return bridge;

			var speaker = bound.GetComponentInParent<SpeakerContext>();
			if (speaker == null) return null;
			bridge = speaker.GetComponentInChildren<FaceCueFmodBridge>(true);
			if (bridge == null) WarnNoBridge(speaker, bound);
			return bridge;
		}


		private static void WarnNoBridge(SpeakerContext speaker, GameObject bound)
		{
			if (!Application.isPlaying || !s_noBridgeWarned.Add(speaker)) return;
			FaceCueConsole.Warning(
				"FMOD Event Track Bound to Character " + FaceCueConsole.Value(speaker.name) + " Without a FaceCue FMOD Bridge.",
				"A Timeline plays FMOD events on " + FaceCueConsole.Value(bound.name) + ", which belongs to this character, " +
				"but the character has no FaceCue FMOD Bridge, so it does not speak them. Add a FaceCue FMOD Bridge to the " +
				"character.",
				speaker);
		}
	}





	internal sealed class FmodEventTrackLane : IDirectorTrackLane, FaceCueFmodBridge.ITimelinePace
	{

		private sealed class ClipEntry
		{
			public TimelineClip Clip;
			public TrackAsset Track;
			public FMODEventPlayable Asset;
			public FaceCueFmodBridge Bridge;
			public GameObject Bound;
			public EventDescription Description;

			public EventInstance Instance;
			public IntPtr Handed;

			public bool Heard;

			public double HandedAtDirector;
			public double HandedAtReal;
			public double LastDirector;
			public double LastReal;

			public int SeenCount = -1;
		}

		private readonly PlayableDirector _director;
		private readonly SpeakerContext _speaker;
		private readonly Object _logContext;

		private readonly List<ClipEntry> _entries = new List<ClipEntry>(4);
		private TimelineAsset _cachedAsset;
		private PlayableGraph _cachedGraph;
		private bool _forceRefresh = true;


		private ClipEntry _followed;
		private double _followedStart;


		private static readonly HashSet<IntPtr> s_held = new HashSet<IntPtr>();

		internal FmodEventTrackLane(PlayableDirector director, SpeakerContext speaker, Object logContext, bool verbose)
		{
			_director = director;
			_speaker = speaker;
			_logContext = logContext;
			Verbose = verbose;
		}

		internal static void ResetForPlaySession() => s_held.Clear();

		public PlayableDirector Director => _director;
		public SpeakerContext Speaker => _speaker;
		public DirectorTrackKind Kind => FmodEventTrackKind.Instance;
		public bool Verbose { get; set; }


		internal int ClipCount => _entries.Count;

		public void MarkTracksStale() => _forceRefresh = true;

		public bool Paces => _speaker != null &&
		                     (_speaker.TimelineSoundFollow == TimelineSoundFollow.Timeline || Time.captureDeltaTime > 0f);

		public double EventTime => _director != null ? _director.time - _followedStart : 0.0;

		public bool Holding => _director == null || _director.state != PlayState.Playing;

		public void Step()
		{
			if (_director == null || _speaker == null)
			{
				EndFollowed();
				return;
			}

			RefreshIfNeeded();

			double time = _director.time;

			bool stopped = _director.state != PlayState.Playing && (time <= 0.0 || !_director.gameObject.activeInHierarchy);

			ClipEntry winner = null;
			for (int i = 0; i < _entries.Count; i++)
			{
				var entry = _entries[i];
				bool active = !stopped && !entry.Track.muted && entry.Bridge != null &&
				              time >= entry.Clip.start && time < entry.Clip.end;
				if (!active)
				{
					LetGo(entry);
					continue;
				}

				KeepEvent(entry);
				if (winner == null || entry.Clip.start >= winner.Clip.start) winner = entry;
			}

			NoteHeard();

			if (winner == null)
			{
				LeaveFollowed(stopped);
				return;
			}

			if (!winner.Instance.isValid() || !Sounds(winner.Instance)) return;

			bool newEvent = winner.Instance.handle != winner.Handed;
			if (!newEvent && ReferenceEquals(winner, _followed)) return;
			if (_followed != null && !ReferenceEquals(winner, _followed)) CheckRecordingKeptUp(_followed);
			Follow(winner);
		}

		public void Dispose()
		{
			EndFollowed();
			for (int i = 0; i < _entries.Count; i++) LetGo(_entries[i]);
			_entries.Clear();
		}


		private void NoteHeard()
		{
			var followed = _followed;
			if (followed == null) return;
			if (_director.state == PlayState.Playing)
			{
				followed.LastDirector = _director.time;
				followed.LastReal = Time.realtimeSinceStartupAsDouble;
			}
			if (followed.Heard || followed.Bridge == null) return;
			if (!followed.Bridge.IsFollowing(new EventInstance(followed.Handed))) return;
			followed.Heard = followed.Bridge.HasHeardVoice || followed.Bridge.HasSeenSound;
		}




		private const double RanAheadSeconds = 0.1;

		private static void CheckRecordingKeptUp(ClipEntry followed)
		{
			if (followed.Heard || followed.Bridge == null || Time.captureDeltaTime <= 0f) return;
			double timeline = followed.LastDirector - followed.HandedAtDirector;
			double real = followed.LastReal - followed.HandedAtReal;
			if (timeline > real + RanAheadSeconds) followed.Bridge.ReportRecordingRanAhead();
		}

		private void Follow(ClipEntry entry)
		{
			_followed = entry;
			_followedStart = entry.Clip.start;
			entry.Handed = entry.Instance.handle;
			entry.Heard = false;
			entry.HandedAtDirector = entry.LastDirector = _director.time;
			entry.HandedAtReal = entry.LastReal = Time.realtimeSinceStartupAsDouble;
			entry.Bridge.FollowTimelineLine(entry.Instance, this);

			if (Verbose)
				Debug.Log("[FaceCue] Director watcher following FMOD clip '" + entry.Clip.displayName + "' on " +
				          _speaker.name + ".", _logContext);
		}




		private void LeaveFollowed(bool stopped)
		{
			var followed = _followed;
			if (followed == null) return;
			_followed = null;
			CheckRecordingKeptUp(followed);
			if (!Paces || followed.Bridge == null) return;
			if (!stopped && followed.Asset != null && followed.Asset.StopType == FMODUnity.STOP_MODE.None) return;
			EndBridgeLine(followed);
		}

		private void EndFollowed()
		{
			var followed = _followed;
			_followed = null;
			if (followed != null) EndBridgeLine(followed);
		}

		private static void EndBridgeLine(ClipEntry entry)
		{
			if (entry.Bridge == null) return;
			var handed = new EventInstance(entry.Handed);
			if (entry.Bridge.IsFollowing(handed)) entry.Bridge.Stop();
		}



		private void KeepEvent(ClipEntry entry)
		{
			if (entry.Instance.isValid()) return;
			if (entry.Instance.handle != IntPtr.Zero)
			{
				s_held.Remove(entry.Instance.handle);
				entry.Instance.clearHandle();
			}

			if (!entry.Description.isValid() && !Describe(entry)) return;
			if (entry.Description.getInstanceCount(out int count) != FMOD.RESULT.OK) return;
			if (count == entry.SeenCount) return;
			entry.SeenCount = count;
			if (count == 0) return;


			if (entry.Description.getInstanceList(out EventInstance[] list) != FMOD.RESULT.OK) return;

			Vector3 at = entry.Bound != null ? entry.Bound.transform.position : Vector3.zero;
			float best = float.MaxValue;
			EventInstance found = default;
			for (int i = 0; i < list.Length; i++)
			{
				var candidate = list[i];
				if (!candidate.isValid() || s_held.Contains(candidate.handle) || !Sounds(candidate)) continue;
				if (candidate.get3DAttributes(out FMOD.ATTRIBUTES_3D where) != FMOD.RESULT.OK) continue;
				float distance = (new Vector3(where.position.x, where.position.y, where.position.z) - at).sqrMagnitude;
				if (distance > best) continue;
				best = distance;
				found = candidate;
			}
			if (!found.isValid()) return;

			entry.Instance = found;
			s_held.Add(found.handle);
		}

		private static void LetGo(ClipEntry entry)
		{
			if (entry.Instance.handle != IntPtr.Zero) s_held.Remove(entry.Instance.handle);
			entry.Instance.clearHandle();
			entry.SeenCount = -1;
		}


		private static bool Sounds(EventInstance instance)
		{
			if (instance.getPlaybackState(out PLAYBACK_STATE state) != FMOD.RESULT.OK) return false;
			return state != PLAYBACK_STATE.STOPPED && state != PLAYBACK_STATE.STOPPING;
		}


		private static bool Describe(ClipEntry entry)
		{
			if (entry.Asset == null || entry.Asset.EventReference.Guid.IsNull) return false;
			if (RuntimeManager.StudioSystem.getEventByID(entry.Asset.EventReference.Guid, out EventDescription description)
			    != FMOD.RESULT.OK) return false;
			entry.Description = description;
			return true;
		}




		private void RefreshIfNeeded()
		{
			var asset = _director.playableAsset as TimelineAsset;
			var graph = _director.playableGraph;
			if (!_forceRefresh && ReferenceEquals(asset, _cachedAsset) &&
			    FaceCueDirectorWatcher.SameGraph(ref graph, ref _cachedGraph))
				return;

			_forceRefresh = false;
			_cachedAsset = asset;
			_cachedGraph = graph;

			var previous = new List<ClipEntry>(_entries);
			_entries.Clear();
			if (asset != null)
			{
				foreach (var track in asset.GetOutputTracks())
				{
					if (!(track is FMODEventTrack)) continue;
					var bound = _director.GetGenericBinding(track) as GameObject;
					var bridge = FmodEventTrackKind.BridgeFor(bound);
					if (bridge == null || !ReferenceEquals(bridge.Speaker, _speaker)) continue;

					foreach (var clip in track.GetClips())
					{
						var entry = TakeEntry(previous, clip) ?? new ClipEntry { Clip = clip };
						entry.Track = track;
						entry.Asset = clip.asset as FMODEventPlayable;
						entry.Bridge = bridge;
						entry.Bound = bound;
						_entries.Add(entry);
					}
				}
			}

			for (int i = 0; i < previous.Count; i++)
			{
				if (ReferenceEquals(previous[i], _followed)) EndFollowed();
				LetGo(previous[i]);
			}
		}

		private static ClipEntry TakeEntry(List<ClipEntry> previous, TimelineClip clip)
		{
			for (int i = 0; i < previous.Count; i++)
			{
				if (!ReferenceEquals(previous[i].Clip, clip)) continue;
				var entry = previous[i];
				previous.RemoveAt(i);
				return entry;
			}
			return null;
		}
	}
}
#endif
