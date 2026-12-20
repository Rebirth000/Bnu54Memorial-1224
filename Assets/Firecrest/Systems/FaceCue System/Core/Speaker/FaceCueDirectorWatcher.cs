// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue
{






























	/// <summary>
	/// Drives characters' faces from one or more <see cref="PlayableDirector"/>s'
	/// audio tracks. Every <see cref="SpeakerContext"/> whose voice
	/// <see cref="AudioSource"/> is bound on a non-muted <see cref="AudioTrack"/>
	/// of a watched director is discovered and driven automatically, so a
	/// multi-character cutscene needs exactly one watcher, and several unrelated
	/// cutscenes can share one.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Speakers resolve automatically by matching track bindings against the
	/// scene's speakers. Fill <see cref="ExplicitSpeakers"/> to limit or
	/// pre-wire the set instead, entries whose source isn't bound just idle.
	/// </para>
	/// <para>
	/// Per speaker and director: when several of its bound clips are active at
	/// once the one with the highest effective blend weight wins, ties toward the
	/// later-starting clip and then the first track in row order. Winner switches
	/// carry the mouth across on the smoother. No active clip releases the
	/// utterance, a pause freezes the face and holds the claim, a looping clip
	/// re-anchors on every wrap. Two directors driving one speaker at the same
	/// time resolve through the phoneme channel's normal arbitration.
	/// </para>
	/// <para>
	/// With <see cref="DriveOwnedNestedTimelines"/> on, the Timelines a watched
	/// director plays through its Control tracks are driven as well, up to
	/// <see cref="NestingDepth"/>. A clip that does not drive a director is
	/// skipped, and a clip searching its target's hierarchy is followed the same
	/// way, so the watcher adopts exactly what Timeline itself drives.
	/// </para>
	/// <para>
	/// A director's DSPClock time advances in audio-buffer steps, so feeds are
	/// smoothed through the extrapolated clock before the faces read them.
	/// </para>
	/// <para>
	/// With FMOD for Unity in the project, an FMOD Event Track is followed too, for
	/// a character with a FaceCue FMOD Bridge on the object the track is bound to
	/// or above it. The character speaks the voice each clip's event plays, as
	/// the bridge's Follow does, and starts again with it when FMOD starts the
	/// event again, after a pause for example. With the Brain's Timeline Lines
	/// Follow on Timeline, and in any fixed-rate recording, the line keeps the
	/// Timeline's time instead.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueDirectorAutoWatcher"/>
	[DefaultExecutionOrder(-200)]
	[HelpURL("https://facecue.net/help/director-watcher")]
	public class FaceCueDirectorWatcher : MonoBehaviour
	{
		/// <summary>Largest accepted <see cref="NestingDepth"/>.</summary>
		public const int MaxNestingDepth = 8;

		[Tooltip("The Playable Directors whose Timelines drive voices. Leave it empty to use a " +
		         "Playable Director on the same object.\n\n" +
		         "Unrelated cutscenes can share one watcher, so a scene does not need one component " +
		         "each. Use the directors that directly own the audio tracks, and turn on Drive Owned " +
		         "Nested Timelines to pick up the Timelines those directors play.")]
		[SerializeField] private List<PlayableDirector> _directors = new List<PlayableDirector>();

		[Tooltip("The characters this watcher may drive. Leave it empty and it drives every character " +
		         "whose voice Audio Source is bound on the watched Timelines' audio tracks, or whose FMOD Event " +
		         "Tracks they play through a FaceCue FMOD Bridge, found for you.\n\n" +
		         "Fill it in to limit the watcher to just these characters.")]
		[SerializeField] private List<SpeakerContext> _explicitSpeakers = new List<SpeakerContext>();

		[Tooltip("Also drive the Timelines that the watched Timelines play through their Control tracks.\n\n" +
		         "A cutscene built out of nested Timelines then needs no extra setup, the characters " +
		         "speaking in the nested Timelines are driven from the parent's watcher. Turn it off " +
		         "and each nested Timeline needs its own watcher.\n\n" +
		         "Turn it on only if those nested Timelines do not already carry a watcher of their own, " +
		         "or both will drive the same character at once.")]
		[SerializeField] private bool _driveOwnedNestedTimelines;

		[Tooltip("How many Timelines deep to follow, when a nested Timeline itself plays another one.\n\n" +
		         "This is a safety limit rather than a tuning dial, and following further costs nothing " +
		         "while a cutscene runs. Raise it if a deeply nested character is not being driven.")]
		[SerializeField, Range(1, MaxNestingDepth)] private int _nestingDepth = 4;

		[Tooltip("Logs detailed activity to the Console for debugging, including a warning when a " +
		         "director's clock and the audio drift apart. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;




		[SerializeField, HideInInspector] private PlayableDirector _director;




		private readonly List<DirectorWatchLane> _lanes = new List<DirectorWatchLane>(2);



		private readonly List<IDirectorTrackLane> _trackLanes = new List<IDirectorTrackLane>(1);



		private readonly List<DirectorSlot> _slots = new List<DirectorSlot>(2);
		private readonly HashSet<PlayableDirector> _watched = new HashSet<PlayableDirector>();
		private readonly List<PlayableDirector> _nestedBuffer = new List<PlayableDirector>(2);
		private readonly List<SpeakerContext> _speakerBuffer = new List<SpeakerContext>(2);

		private bool _forceRefresh = true;
		private bool _laneSetStale = true;



		private SpeakerContext[] _sceneSpeakers;
		private bool _rescannedThisRefresh;

		private const double DriftWarnSeconds = 0.03;


		private const string PrefabInstanceSuffix = " [Timeline]";


		private const int MaxGraphSearchDepth = 12;




		private sealed class DirectorSlot
		{
			public PlayableDirector Director;
			public bool Adopted;
			public int Depth;

			public TimelineAsset CachedAsset;
			public PlayableGraph CachedGraph;
			public bool CacheValid;

			public readonly List<TimelineClip> ControlClips = new List<TimelineClip>(2);
			public readonly List<ControlPlayableAsset> ControlAssets = new List<ControlPlayableAsset>(2);



			public readonly List<GameObject> ControlPrefabInstances = new List<GameObject>(2);

			public double LastDirectorTime;
			public double LastDspTime;
			public double DriftAccum;
			public bool DriftTracking;



			public readonly List<FaceCueResolver> FaceResolvers = new List<FaceCueResolver>(1);
			public readonly List<string> FaceClips = new List<string>(1);
			public bool FaceReported;
		}

		/// <summary>
		/// The directors this watcher reads. Call <see cref="RefreshTracks"/> after
		/// mutating it at runtime.
		/// </summary>
		public List<PlayableDirector> Directors => _directors;

		/// <summary>
		/// The first watched director. Assigning replaces the whole list with the
		/// single director given, and the next frame re-resolves.
		/// </summary>
		/// <remarks>
		/// Convenience for the common case of one director per watcher. Use
		/// <see cref="Directors"/> to watch several.
		/// </remarks>
		public PlayableDirector Director
		{
			get
			{
				for (int i = 0; i < _directors.Count; i++)
					if (_directors[i] != null) return _directors[i];
				return _director;
			}
			set
			{
				DisposeLanes();
				_directors.Clear();
				_director = null;
				if (value != null) _directors.Add(value);
				_forceRefresh = true;
			}
		}

		/// <summary>
		/// The explicit speaker list. Empty means every speaker whose voice source
		/// is bound on a watched Timeline's audio tracks is driven. Call
		/// <see cref="RefreshTracks"/> after mutating it at runtime.
		/// </summary>
		public List<SpeakerContext> ExplicitSpeakers => _explicitSpeakers;

		/// <summary>
		/// Whether the Timelines played by the watched directors' Control tracks
		/// are driven as well. Settable at runtime, the next frame re-resolves.
		/// </summary>
		public bool DriveOwnedNestedTimelines
		{
			get => _driveOwnedNestedTimelines;
			set
			{
				if (_driveOwnedNestedTimelines == value) return;
				_driveOwnedNestedTimelines = value;
				_forceRefresh = true;
			}
		}

		/// <summary>
		/// How many Timelines deep nested directors are followed, clamped to
		/// [1, <see cref="MaxNestingDepth"/>]. Only read while
		/// <see cref="DriveOwnedNestedTimelines"/> is on.
		/// </summary>
		public int NestingDepth
		{
			get => _nestingDepth;
			set
			{
				int clamped = Mathf.Clamp(value, 1, MaxNestingDepth);
				if (_nestingDepth == clamped) return;
				_nestingDepth = clamped;
				_forceRefresh = true;
			}
		}

		/// <summary>
		/// Forgets the tracks the watcher found, so it finds them again on the next frame,
		/// nested Timelines included. Call it after rebinding tracks, or after changing the
		/// director or speaker lists while the game runs. Edits to a Timeline asset during
		/// play are picked up without it.
		/// </summary>
		public void RefreshTracks()
		{
			_forceRefresh = true;
			_laneSetStale = true;
			for (int i = 0; i < _lanes.Count; i++)
				_lanes[i].MarkTracksStale();
		}


		internal int LaneCount => _lanes.Count;


		internal DirectorWatchLane GetLane(int index) => _lanes[index];


		internal int TrackLaneCount => _trackLanes.Count;


		internal IDirectorTrackLane GetTrackLane(int index) => _trackLanes[index];


		internal int WatchedDirectorCount => _slots.Count;


		internal PlayableDirector GetWatchedDirector(int index) => _slots[index].Director;





		internal bool IsWatchedDirectorAdopted(int index) => _slots[index].Adopted;





		internal bool HasLegacyDirector => _director != null;



		internal void StepOneFrame() => Update();

		private void OnEnable()
		{
			if (_directors.Count == 0 && _director == null)
				_director = GetComponent<PlayableDirector>();

			_forceRefresh = true;
			_laneSetStale = true;
		}

		private void OnDisable()
		{
			DisposeLanes();
			for (int i = 0; i < _slots.Count; i++) WithdrawFaceReport(_slots[i]);
			_slots.Clear();
			_watched.Clear();
			_sceneSpeakers = null;
		}

		private void Update()
		{
			PruneDeadSlots();
			RebuildAuthoredSlotsIfNeeded();
			RefreshSlotCaches();

			if (_driveOwnedNestedTimelines)
				DiscoverNestedFromActiveClips();

			ReportFaceAnimation();

			if (_slots.Count == 0)
			{
				DisposeLanes();
				return;
			}

			RefreshLaneSetIfNeeded();

			for (int i = _lanes.Count - 1; i >= 0; i--)
			{
				var lane = _lanes[i];
				if (lane.Speaker == null || lane.Director == null)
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
				if (lane.Speaker == null || lane.Director == null)
				{
					lane.Dispose();
					_trackLanes.RemoveAt(i);
					continue;
				}
				lane.Verbose = _verbose;
				lane.Step();
			}

			DetectDrift();
		}



		private void PruneDeadSlots()
		{
			for (int i = _slots.Count - 1; i >= 0; i--)
			{
				if (_slots[i].Director != null) continue;
				WithdrawFaceReport(_slots[i]);
				_slots.RemoveAt(i);
				_laneSetStale = true;
			}

			if (_slots.Count != _watched.Count) RebuildWatchedSet();
		}

		private void RebuildWatchedSet()
		{
			_watched.Clear();
			for (int i = 0; i < _slots.Count; i++)
				_watched.Add(_slots[i].Director);
		}




		private void RebuildAuthoredSlotsIfNeeded()
		{
			if (!_forceRefresh && AuthoredSlotsMatch()) return;

			_forceRefresh = false;
			_laneSetStale = true;



			int authored = 0;
			for (int i = 0; i < _directors.Count; i++)
				if (TakeSlot(_directors[i], adopted: false, depth: 0, at: authored)) authored++;

			if (TakeSlot(_director, adopted: false, depth: 0, at: authored)) authored++;



			for (int i = _slots.Count - 1; i >= authored; i--)
				_slots.RemoveAt(i);

			RebuildWatchedSet();
		}



		private bool AuthoredSlotsMatch()
		{
			int at = 0;

			for (int i = 0; i < _directors.Count; i++)
			{
				var director = _directors[i];
				if (director == null) continue;
				if (IsDuplicateAuthored(director, i)) continue;
				if (at >= _slots.Count || !ReferenceEquals(_slots[at].Director, director)) return false;
				at++;
			}

			if (_director != null && !IsAuthoredListed(_director))
			{
				if (at >= _slots.Count || !ReferenceEquals(_slots[at].Director, _director)) return false;
				at++;
			}


			for (int i = at; i < _slots.Count; i++)
				if (!_slots[i].Adopted) return false;

			return true;
		}

		private bool IsDuplicateAuthored(PlayableDirector director, int upTo)
		{
			for (int i = 0; i < upTo; i++)
				if (ReferenceEquals(_directors[i], director)) return true;
			return false;
		}

		private bool IsAuthoredListed(PlayableDirector director)
		{
			for (int i = 0; i < _directors.Count; i++)
				if (ReferenceEquals(_directors[i], director)) return true;
			return false;
		}



		private bool TakeSlot(PlayableDirector director, bool adopted, int depth, int at)
		{
			if (director == null) return false;

			int found = -1;
			for (int i = at; i < _slots.Count; i++)
			{
				if (!ReferenceEquals(_slots[i].Director, director)) continue;
				found = i;
				break;
			}

			if (found < 0)
			{
				for (int i = 0; i < at; i++)
					if (ReferenceEquals(_slots[i].Director, director)) return false;
			}

			DirectorSlot slot;
			if (found >= 0)
			{
				slot = _slots[found];
				_slots.RemoveAt(found);
			}
			else
			{
				slot = new DirectorSlot { Director = director };
				_laneSetStale = true;
			}

			slot.Adopted = adopted;
			slot.Depth = depth;
			_slots.Insert(at, slot);
			_watched.Add(director);
			return true;
		}




		private struct GraphBits
		{
			public IntPtr Handle;
			public uint Version;
		}



		internal static readonly bool GraphLayoutKnown = ReadsGraphLayout();


		private static bool ReadsGraphLayout()
		{
			try
			{
				var fields = typeof(PlayableGraph).GetFields(
					BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (fields.Length != 2) return false;

				FieldInfo pointer = null, version = null;
				for (int i = 0; i < fields.Length; i++)
				{
					if (fields[i].FieldType == typeof(IntPtr)) pointer = fields[i];
					else if (fields[i].FieldType == typeof(uint)) version = fields[i];
				}
				if (pointer == null || version == null) return false;

				return UnsafeUtility.GetFieldOffset(pointer) == 0
				       && UnsafeUtility.GetFieldOffset(version) == IntPtr.Size
				       && UnsafeUtility.SizeOf<PlayableGraph>() == UnsafeUtility.SizeOf<GraphBits>();
			}
			catch (Exception)
			{
				return false;
			}
		}

		internal static bool SameGraph(ref PlayableGraph a, ref PlayableGraph b)
		{
			if (!GraphLayoutKnown) return a.Equals(b);

			ref var left = ref UnsafeUtility.As<PlayableGraph, GraphBits>(ref a);
			ref var right = ref UnsafeUtility.As<PlayableGraph, GraphBits>(ref b);
			return left.Handle == right.Handle && left.Version == right.Version;
		}




		private void RefreshSlotCaches()
		{
			for (int i = 0; i < _slots.Count; i++)
			{
				var slot = _slots[i];

				if (slot.CacheValid && slot.Director.state != PlayState.Playing &&
				    slot.Director.time <= 0.0)
					continue;

				var asset = slot.Director.playableAsset as TimelineAsset;
				var graph = slot.Director.playableGraph;

				if (slot.CacheValid && ReferenceEquals(asset, slot.CachedAsset) &&
				    SameGraph(ref graph, ref slot.CachedGraph))
					continue;




				slot.CachedAsset = asset;
				slot.CachedGraph = graph;
				slot.CacheValid = true;
				slot.ControlClips.Clear();
				slot.ControlAssets.Clear();
				slot.ControlPrefabInstances.Clear();
				_laneSetStale = true;

				if (asset == null) continue;

				foreach (var track in asset.GetOutputTracks())
				{
					if (!(track is ControlTrack)) continue;

					foreach (var clip in track.GetClips())
					{

						var control = clip.asset as ControlPlayableAsset;
						if (control == null || !control.updateDirector) continue;

						slot.ControlClips.Add(clip);
						slot.ControlAssets.Add(control);
						slot.ControlPrefabInstances.Add(null);
					}
				}
			}
		}




		private void ReportFaceAnimation()
		{
			for (int i = 0; i < _slots.Count; i++)
			{
				var slot = _slots[i];
				bool playing = slot.Director.state == PlayState.Playing;
				if (playing == slot.FaceReported) continue;
				if (playing) FindFaceTargets(slot);
				slot.FaceReported = playing;
				for (int t = 0; t < slot.FaceResolvers.Count; t++)
				{
					var resolver = slot.FaceResolvers[t];
					if (resolver != null) resolver.ReportTimelineAnimation(slot, playing, slot.FaceClips[t]);
				}
			}
		}

		private static void WithdrawFaceReport(DirectorSlot slot)
		{
			if (!slot.FaceReported) return;
			slot.FaceReported = false;
			for (int t = 0; t < slot.FaceResolvers.Count; t++)
			{
				var resolver = slot.FaceResolvers[t];
				if (resolver != null) resolver.ReportTimelineAnimation(slot, false, null);
			}
		}


		private static void FindFaceTargets(DirectorSlot slot) =>
			TimelineFaceAnimation.FindFaceTargets(slot.Director, slot.FaceResolvers, slot.FaceClips);



		private void DiscoverNestedFromActiveClips()
		{
			for (int i = 0; i < _slots.Count; i++)
			{
				var slot = _slots[i];
				if (slot.Depth >= _nestingDepth) continue;
				if (slot.ControlClips.Count == 0) continue;
				if (slot.Director.state != PlayState.Playing) continue;

				double time = slot.Director.time;

				for (int c = 0; c < slot.ControlClips.Count; c++)
				{
					var clip = slot.ControlClips[c];
					if (time < clip.start || time >= clip.end) continue;

					AdoptFrom(slot, c);
				}
			}
		}



		private void AdoptFrom(DirectorSlot parent, int clipIndex)
		{
			var control = parent.ControlAssets[clipIndex];
			var target = ResolveControlTarget(parent, clipIndex, control);
			if (target == null) return;

			_nestedBuffer.Clear();
			if (control.searchHierarchy)
				target.GetComponentsInChildren(true, _nestedBuffer);
			else
				target.GetComponents(_nestedBuffer);

			for (int i = 0; i < _nestedBuffer.Count; i++)
			{
				var nested = _nestedBuffer[i];


				if (nested == null || ReferenceEquals(nested, parent.Director)) continue;
				if (_watched.Contains(nested)) continue;

				var slot = new DirectorSlot
				{
					Director = nested,
					Adopted = true,
					Depth = parent.Depth + 1
				};
				_slots.Add(slot);
				_watched.Add(nested);
				_laneSetStale = true;

				if (_verbose)
					Debug.Log("[FaceCue] Director watcher adopted nested director '" + nested.name +
					          "' from '" + parent.Director.name + "'.", this);
			}

			_nestedBuffer.Clear();
		}






		private GameObject ResolveControlTarget(DirectorSlot parent, int clipIndex,
			ControlPlayableAsset control)
		{
			if (control.prefabGameObject == null)
				return control.sourceGameObject.Resolve(parent.Director);



			var cached = parent.ControlPrefabInstances[clipIndex];
			if (cached != null) return cached;

			var found = FindPrefabInstance(parent.Director, control.prefabGameObject);
			parent.ControlPrefabInstances[clipIndex] = found;
			return found;
		}




		private static GameObject FindPrefabInstance(PlayableDirector owner, GameObject prefab)
		{
			var graph = owner.playableGraph;
			if (!graph.IsValid()) return null;

			string wanted = prefab.name + PrefabInstanceSuffix;
			int roots = graph.GetRootPlayableCount();

			for (int i = 0; i < roots; i++)
			{
				var hit = FindPrefabInstance(graph.GetRootPlayable(i), wanted, 0);
				if (hit != null) return hit;
			}
			return null;
		}




		private static GameObject FindPrefabInstance(Playable playable, string wanted, int depth)
		{
			if (depth > MaxGraphSearchDepth || !playable.IsValid()) return null;

			if (playable.GetPlayableType() == typeof(PrefabControlPlayable))
			{
				var behaviour = ((ScriptPlayable<PrefabControlPlayable>)playable).GetBehaviour();
				var instance = behaviour != null ? behaviour.prefabInstance : null;
				if (instance != null && instance.name == wanted) return instance;
			}

			int inputs = playable.GetInputCount();
			for (int i = 0; i < inputs; i++)
			{
				var hit = FindPrefabInstance(playable.GetInput(i), wanted, depth + 1);
				if (hit != null) return hit;
			}
			return null;
		}





		private void RefreshLaneSetIfNeeded()
		{
			if (!_laneSetStale) return;
			_laneSetStale = false;

			for (int i = 0; i < _lanes.Count; i++)
				_lanes[i].MarkTracksStale();
			for (int i = 0; i < _trackLanes.Count; i++)
				_trackLanes[i].MarkTracksStale();

			_rescannedThisRefresh = false;

			int kept = 0;
			int keptTrack = 0;
			bool otherKinds = DirectorTrackKinds.Count > 0;
			for (int s = 0; s < _slots.Count; s++)
			{
				var slot = _slots[s];
				if (slot.CachedAsset == null) continue;

				foreach (var track in slot.CachedAsset.GetOutputTracks())
				{
					if (!(track is AudioTrack))
					{
						if (otherKinds && DirectorTrackKinds.TryResolve(slot.Director, track, out var kind, out var voiced)
						    && IsDrivable(voiced) && TakeTrackLane(kind, slot.Director, voiced, keptTrack))
							keptTrack++;
						continue;
					}
					var binding = slot.Director.GetGenericBinding(track) as AudioSource;
					if (binding == null) continue;

					var speaker = ResolveSpeakerFor(binding);
					if (speaker == null) continue;

					if (TakeLane(slot.Director, speaker, kept)) kept++;
				}
			}

			for (int i = _lanes.Count - 1; i >= kept; i--)
			{
				_lanes[i].Dispose();
				_lanes.RemoveAt(i);
			}
			for (int i = _trackLanes.Count - 1; i >= keptTrack; i--)
			{
				_trackLanes[i].Dispose();
				_trackLanes.RemoveAt(i);
			}
		}


		private bool IsDrivable(SpeakerContext speaker)
		{
			if (_explicitSpeakers.Count == 0) return true;
			for (int i = 0; i < _explicitSpeakers.Count; i++)
				if (ReferenceEquals(_explicitSpeakers[i], speaker)) return true;
			return false;
		}


		private bool TakeTrackLane(DirectorTrackKind kind, PlayableDirector director, SpeakerContext speaker, int at)
		{
			for (int i = 0; i < at; i++)
				if (SamePairing(_trackLanes[i], kind, director, speaker)) return false;

			for (int i = at; i < _trackLanes.Count; i++)
			{
				if (!SamePairing(_trackLanes[i], kind, director, speaker)) continue;
				var existing = _trackLanes[i];
				_trackLanes.RemoveAt(i);
				_trackLanes.Insert(at, existing);
				return true;
			}

			_trackLanes.Insert(at, kind.CreateLane(director, speaker, this, _verbose));

			if (_verbose)
				Debug.Log("[FaceCue] Director watcher driving " + speaker.name +
				          " from '" + director.name + "' (" + kind.GetType().Name + ").", this);
			return true;
		}

		private static bool SamePairing(IDirectorTrackLane lane, DirectorTrackKind kind, PlayableDirector director,
			SpeakerContext speaker) =>
			ReferenceEquals(lane.Kind, kind) && ReferenceEquals(lane.Director, director) &&
			ReferenceEquals(lane.Speaker, speaker);





		private bool TakeLane(PlayableDirector director, SpeakerContext speaker, int at)
		{
			for (int i = 0; i < at; i++)
				if (ReferenceEquals(_lanes[i].Director, director) &&
				    ReferenceEquals(_lanes[i].Speaker, speaker)) return false;

			for (int i = at; i < _lanes.Count; i++)
			{
				if (!ReferenceEquals(_lanes[i].Director, director) ||
				    !ReferenceEquals(_lanes[i].Speaker, speaker)) continue;

				var existing = _lanes[i];
				_lanes.RemoveAt(i);
				_lanes.Insert(at, existing);
				return true;
			}

			_lanes.Insert(at, new DirectorWatchLane(director, speaker, this, _verbose));

			if (_verbose)
				Debug.Log("[FaceCue] Director watcher driving " + speaker.name +
				          " from '" + director.name + "'.", this);
			return true;
		}





		private SpeakerContext ResolveSpeakerFor(AudioSource binding)
		{
			if (_explicitSpeakers.Count > 0)
			{
				for (int i = 0; i < _explicitSpeakers.Count; i++)
				{
					var s = _explicitSpeakers[i];
					if (s != null && ReferenceEquals(s.AudioSource, binding)) return s;
				}
				return null;
			}





			var owner = MatchSpeakerAbove(binding);
			if (owner != null) return owner;

			_sceneSpeakers ??= FindSceneSpeakers();

			var hit = MatchSceneSpeaker(binding);
			if (hit != null || _rescannedThisRefresh) return hit;

			_rescannedThisRefresh = true;
			_sceneSpeakers = FindSceneSpeakers();
			return MatchSceneSpeaker(binding);
		}



		private SpeakerContext MatchSpeakerAbove(AudioSource binding)
		{
			binding.GetComponentsInParent(true, _speakerBuffer);

			SpeakerContext hit = null;
			for (int i = 0; i < _speakerBuffer.Count; i++)
			{
				var s = _speakerBuffer[i];
				if (s == null || !ReferenceEquals(s.AudioSource, binding)) continue;
				hit = s;
				break;
			}

			_speakerBuffer.Clear();
			return hit;
		}

		private SpeakerContext MatchSceneSpeaker(AudioSource binding)
		{
			for (int i = 0; i < _sceneSpeakers.Length; i++)
			{
				var s = _sceneSpeakers[i];
				if (s != null && ReferenceEquals(s.AudioSource, binding)) return s;
			}
			return null;
		}

		private void DisposeLanes()
		{
			for (int i = 0; i < _lanes.Count; i++)
				_lanes[i].Dispose();
			_lanes.Clear();
			for (int i = 0; i < _trackLanes.Count; i++)
				_trackLanes[i].Dispose();
			_trackLanes.Clear();
		}





		private void DetectDrift()
		{
			if (!_verbose || Time.captureDeltaTime > 0f) return;

			double dspTime = AudioSettings.dspTime;

			for (int i = 0; i < _slots.Count; i++)
			{
				var slot = _slots[i];
				if (slot.Adopted ||
				    slot.Director.timeUpdateMode != DirectorUpdateMode.GameTime ||
				    slot.Director.state != PlayState.Playing)
				{
					slot.DriftTracking = false;
					slot.DriftAccum = 0.0;
					continue;
				}

				double directorTime = slot.Director.time;

				if (slot.DriftTracking)
				{
					slot.DriftAccum += (directorTime - slot.LastDirectorTime) - (dspTime - slot.LastDspTime);
					if (slot.DriftAccum > DriftWarnSeconds || slot.DriftAccum < -DriftWarnSeconds)
					{
						FaceCueConsole.Warning(
							"Timeline Drift " +
							FaceCueConsole.Value((slot.DriftAccum * 1000.0).ToString(
								"F1", System.Globalization.CultureInfo.InvariantCulture) + " ms") +
							" Detected on Director " + FaceCueConsole.Value(slot.Director.name) + ".",
							"The director's clock has moved away from the audio clock while playing. On Game Time, " +
							"a frame hitch longer than Unity's maximum timestep is never made up, so the Timeline's " +
							"animation runs behind its own sound. The mouth follows the sound while the Brain's " +
							"Timeline Lines Follow is Sound.",
							this);
						slot.DriftAccum = 0.0;
					}
				}

				slot.DriftTracking = true;
				slot.LastDirectorTime = directorTime;
				slot.LastDspTime = dspTime;
			}
		}




		private static SpeakerContext[] FindSceneSpeakers()
		{
#if UNITY_6000_6_OR_NEWER
			return FindObjectsByType<SpeakerContext>();
#elif UNITY_2022_2_OR_NEWER
			return FindObjectsByType<SpeakerContext>(FindObjectsSortMode.None);
#else
			return FindObjectsOfType<SpeakerContext>();
#endif
		}
	}
}
#endif
