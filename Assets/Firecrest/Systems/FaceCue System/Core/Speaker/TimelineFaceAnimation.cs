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




	internal static class TimelineFaceAnimation
	{

		private static Animator BoundAnimator(PlayableDirector director, TrackAsset track)
		{
			var bound = director.GetGenericBinding(track);
			if (bound == null && track.parent is AnimationTrack parent) bound = director.GetGenericBinding(parent);
			var animator = bound as Animator;
			if (animator == null && bound is GameObject boundObject) animator = boundObject.GetComponent<Animator>();
			return animator;
		}


		private static string FaceClipOn(AnimationTrack track, Animator animator, FaceCueResolver resolver)
		{
			if (track.infiniteClip != null && resolver.TimelineClipMovesFace(animator, track.infiniteClip))
				return track.infiniteClip.name;
			foreach (var clip in track.GetClips())
			{
				var animationClip = clip.animationClip;
				if (animationClip != null && resolver.TimelineClipMovesFace(animator, animationClip)) return animationClip.name;
			}
			return null;
		}


		[MainThreadOnly]
		internal static bool AnimatesCharacter(PlayableDirector director, FaceCueResolver resolver)
		{
			if (director == null || resolver == null || !(director.playableAsset is TimelineAsset timeline)) return false;

			int count = timeline.outputTrackCount;
			for (int i = 0; i < count; i++)
			{
				TrackAsset track = timeline.GetOutputTrack(i);
				if (track is AnimationTrack && resolver.UsesAnimator(BoundAnimator(director, track))) return true;
			}
			return false;
		}


		[MainThreadOnly]
		internal static string FaceClipFor(PlayableDirector director, FaceCueResolver resolver)
		{
			if (director == null || resolver == null || !(director.playableAsset is TimelineAsset timeline)) return null;
			foreach (var track in timeline.GetOutputTracks())
			{
				if (!(track is AnimationTrack animationTrack)) continue;
				var animator = BoundAnimator(director, track);
				if (!resolver.UsesAnimator(animator)) continue;
				string clip = FaceClipOn(animationTrack, animator, resolver);
				if (clip != null) return clip;
			}
			return null;
		}


		[MainThreadOnly]
		internal static void FindFaceTargets(PlayableDirector director, List<FaceCueResolver> resolvers, List<string> clips)
		{
			resolvers.Clear();
			clips.Clear();
			if (director == null || !(director.playableAsset is TimelineAsset timeline)) return;
			foreach (var track in timeline.GetOutputTracks())
			{
				if (!(track is AnimationTrack animationTrack)) continue;
				var animator = BoundAnimator(director, track);
				if (animator == null) continue;
				var resolver = animator.GetComponentInParent<FaceCueResolver>();
				if (resolver == null) resolver = animator.GetComponentInChildren<FaceCueResolver>();
				if (resolver == null || !resolver.UsesAnimator(animator) || resolvers.Contains(resolver)) continue;
				string clip = FaceClipOn(animationTrack, animator, resolver);
				if (clip == null) continue;
				resolvers.Add(resolver);
				clips.Add(clip);
			}
		}

#if UNITY_EDITOR


		[MainThreadOnly]
		internal static PlayableDirector FindUnwatched(FaceCueResolver resolver)
		{
			if (resolver == null) return null;
			foreach (var autoWatcher in FindAll<FaceCueDirectorAutoWatcher>())
				if (autoWatcher.isActiveAndEnabled && autoWatcher.FaceResolver == resolver) return null;

			var watched = new HashSet<PlayableDirector>();
			foreach (var watcher in FindAll<FaceCueDirectorWatcher>())
			{
				foreach (var director in watcher.Directors)
					if (director != null) watched.Add(director);
				if (watcher.Director != null) watched.Add(watcher.Director);
			}

			foreach (var director in FindAll<PlayableDirector>())
				if (!watched.Contains(director) && FaceClipFor(director, resolver) != null) return director;
			return null;
		}



		private static T[] FindAll<T>() where T : Object
		{
#if UNITY_6000_6_OR_NEWER
			return Object.FindObjectsByType<T>(FindObjectsInactive.Include);
#elif UNITY_2022_2_OR_NEWER
			return Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
			return Object.FindObjectsOfType<T>(true);
#endif
		}
#endif
	}
}
#endif
