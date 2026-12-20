// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Firecrest.Systems.FaceCue
{







	internal static class FaceCueDirectorFeedStep
	{

		private struct FacialDirectorFeed
		{
		}

		private static readonly System.Type Marker = typeof(FacialDirectorFeed);
		private static readonly System.Type Anchor = typeof(Update.DirectorUpdate);
		private static readonly PlayerLoopSystem.UpdateFunction s_run = Run;
		private static readonly List<DirectorWatchLane> s_lanes = new List<DirectorWatchLane>(4);
		private static bool s_sessionHooked;

		internal static bool Installed { get; private set; }
		internal static int LastRanFrame { get; private set; } = int.MinValue;
		internal static IReadOnlyList<DirectorWatchLane> Lanes => s_lanes;


		internal static void RemoveForHarness() => RemoveFromLoop();


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_lanes.Clear();
			Installed = false;
			LastRanFrame = int.MinValue;
			if (!s_sessionHooked)
			{
				Application.quitting += RemoveFromLoop;
				s_sessionHooked = true;
			}
		}


		internal static void Add(DirectorWatchLane lane)
		{
			if (!s_lanes.Contains(lane)) s_lanes.Add(lane);
			if (!Installed && Application.isPlaying) Install();
		}


		internal static void Remove(DirectorWatchLane lane)
		{
			s_lanes.Remove(lane);
			if (s_lanes.Count == 0) RemoveFromLoop();
		}

		private static void Run()
		{
			LastRanFrame = Time.frameCount;
			for (int i = 0; i < s_lanes.Count; i++)
				s_lanes[i].FeedAfterDirector();
		}

		private static void Install()
		{
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int update = IndexOf(loop.subSystemList, typeof(Update));
			if (update < 0) return;
			PlayerLoopSystem[] steps = loop.subSystemList[update].subSystemList;
			if (steps == null || IndexOf(steps, Anchor) < 0) return;

			int ours = CountOf(steps, Marker);
			var rebuilt = new PlayerLoopSystem[steps.Length + 1 - ours];
			int at = 0;
			for (int i = 0; i < steps.Length; i++)
			{
				if (steps[i].type == Marker) continue;
				rebuilt[at++] = steps[i];
				if (steps[i].type == Anchor)
					rebuilt[at++] = new PlayerLoopSystem { type = Marker, updateDelegate = s_run };
			}
			loop.subSystemList[update].subSystemList = rebuilt;
			PlayerLoop.SetPlayerLoop(loop);
			Installed = true;
		}


		private static void RemoveFromLoop()
		{
			if (!Installed) return;
			Installed = false;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int update = IndexOf(loop.subSystemList, typeof(Update));
			if (update < 0) return;
			PlayerLoopSystem[] steps = loop.subSystemList[update].subSystemList;
			if (steps == null) return;
			int ours = CountOf(steps, Marker);
			if (ours == 0) return;
			var rebuilt = new PlayerLoopSystem[steps.Length - ours];
			int at = 0;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type != Marker) rebuilt[at++] = steps[i];
			loop.subSystemList[update].subSystemList = rebuilt;
			PlayerLoop.SetPlayerLoop(loop);
		}

		private static int IndexOf(PlayerLoopSystem[] steps, System.Type type)
		{
			if (steps == null) return -1;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type == type) return i;
			return -1;
		}

		private static int CountOf(PlayerLoopSystem[] steps, System.Type type)
		{
			int n = 0;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type == type) n++;
			return n;
		}
	}
}
#endif
