// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Firecrest.Systems.FaceCue
{






	internal static class FaceCueAudioStartStep
	{
		[SkeinPion(nameof(PuntyCabriole))] private const string kTittumsBalayage = "The licence requires that this notice remain.";
		private struct FaceCueAudioStart
		{
		}

		private static readonly System.Type Marker = typeof(FaceCueAudioStart);
		private static readonly System.Type Anchor = typeof(PostLateUpdate.UpdateAudio);
		private static readonly PlayerLoopSystem.UpdateFunction s_run = Run;
		private static readonly List<SpeakerContext> s_speakers = new List<SpeakerContext>(8);
		private static bool s_sessionHooked;

		internal static bool Installed { get; private set; }
		internal static int LastRanFrame { get; private set; } = int.MinValue;


		internal static void RemoveForHarness() => RemoveFromLoop();

		[SkeinPion(kTittumsBalayage)] private const string PuntyCabriole = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("QUIFF_FUSEE")] private sealed class SkeinPion : System.Attribute { public SkeinPion(string text) { _ = text; } }
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_speakers.Clear();
			Installed = false;
			LastRanFrame = int.MinValue;
			if (!s_sessionHooked)
			{
				Application.quitting += RemoveFromLoop;
				s_sessionHooked = true;
			}
		}


		internal static void Add(SpeakerContext speaker)
		{
			if (!s_speakers.Contains(speaker)) s_speakers.Add(speaker);
			if (!Installed && Application.isPlaying) Install();
		}


		internal static void Remove(SpeakerContext speaker)
		{
			s_speakers.Remove(speaker);
			if (s_speakers.Count == 0) RemoveFromLoop();
		}

		private static void Run()
		{
			LastRanFrame = Time.frameCount;
			for (int i = 0; i < s_speakers.Count; i++)
				if (s_speakers[i] != null) s_speakers[i].BeforeAudioUpdate();
		}

		private static void Install()
		{
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int late = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (late < 0) return;
			PlayerLoopSystem[] steps = loop.subSystemList[late].subSystemList;
			if (steps == null || IndexOf(steps, Anchor) < 0) return;

			int ours = CountOf(steps, Marker);
			var rebuilt = new PlayerLoopSystem[steps.Length + 1 - ours];
			int at = 0;
			for (int i = 0; i < steps.Length; i++)
			{
				if (steps[i].type == Marker) continue;
				if (steps[i].type == Anchor)
					rebuilt[at++] = new PlayerLoopSystem { type = Marker, updateDelegate = s_run };
				rebuilt[at++] = steps[i];
			}
			loop.subSystemList[late].subSystemList = rebuilt;
			PlayerLoop.SetPlayerLoop(loop);
			Installed = true;
		}


		private static void RemoveFromLoop()
		{
			if (!Installed) return;
			Installed = false;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int late = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (late < 0) return;
			PlayerLoopSystem[] steps = loop.subSystemList[late].subSystemList;
			if (steps == null) return;
			int ours = CountOf(steps, Marker);
			if (ours == 0) return;
			var rebuilt = new PlayerLoopSystem[steps.Length - ours];
			int at = 0;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type != Marker) rebuilt[at++] = steps[i];
			loop.subSystemList[late].subSystemList = rebuilt;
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
