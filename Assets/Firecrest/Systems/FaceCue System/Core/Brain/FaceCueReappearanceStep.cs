// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_PROFILERMARKERS
using Unity.Profiling;
#endif
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue
{









	internal static class FaceCueReappearanceStep
	{

		private struct FacialReappearanceGuard
		{
		}

		private struct FacialReappearanceGuardLate
		{
		}

		private const int LossesBeforeFallback = 3;
		private const float RetrySeconds = 60f;

#if FACECUE_PROFILERMARKERS

		private static readonly ProfilerMarker s_MarkerStep = new ProfilerMarker("FaceCue.ReappearanceGuard");

		private static readonly ProfilerMarker s_MarkerLateStep = new ProfilerMarker("FaceCue.ReappearanceGuardLate");
#endif

		private static readonly System.Type Marker = typeof(FacialReappearanceGuard);
		private static readonly System.Type LateMarker = typeof(FacialReappearanceGuardLate);
		private static readonly System.Type Anchor = typeof(PreLateUpdate.DirectorUpdateAnimationBegin);
		private static readonly PlayerLoopSystem.UpdateFunction s_run = Run;
		private static readonly PlayerLoopSystem.UpdateFunction s_runLate = RunLate;
		private static readonly UnityEngine.Events.UnityAction<Scene, LoadSceneMode> s_onSceneLoaded = OnSceneLoaded;

		private static float s_fellBackAt;
		private static bool s_sceneHooked;
		private static int s_installedFrame = int.MinValue;
		private static bool s_frameAfterChecked = true;
		private static int s_heartbeatFrame = int.MinValue;

		internal static bool Installed { get; private set; }
		internal static bool FallenBack { get; private set; }
		internal static string FallbackReason { get; private set; } = "";
		internal static int Losses { get; private set; }
		internal static int Moves { get; private set; }
		internal static int LastRanFrame { get; private set; } = int.MinValue;
		internal static int LateLastRanFrame { get; private set; } = int.MinValue;
		internal static bool LateInstalled { get; private set; }

		[LatticinoMezairTourbillon(nameof(KettlestitchKengai))] private const string kLuftTriglyphKibitzer = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		internal static bool RunsThisFrame => Installed && !FallenBack && s_installedFrame < Time.frameCount;

		internal static void ResetForSession()
		{
			Installed = false;
			FallenBack = false;
			FallbackReason = "";
			s_fellBackAt = 0f;
			Losses = 0;
			Moves = 0;
			LastRanFrame = int.MinValue;
			LateLastRanFrame = int.MinValue;
			LateInstalled = false;
			s_installedFrame = int.MinValue;
			s_frameAfterChecked = true;
			s_heartbeatFrame = int.MinValue;
			UnhookSceneLoad();
		}


		internal static void Ensure()
		{
			if (Installed) return;
			if (FallenBack && !ReadyToRetry()) return;
			Install();
		}



		internal static void CheckAtFrameStart()
		{
			int frame = Time.frameCount;
			if (s_heartbeatFrame == frame) return;
			s_heartbeatFrame = frame;

			if (FallenBack)
			{
				if (ReadyToRetry()) Install();
				return;
			}
			if (!Installed) return;
			if (!s_frameAfterChecked && frame > s_installedFrame)
			{
				s_frameAfterChecked = true;
				Verify("the frame after install");
				if (!Installed) return;
			}
			if (s_installedFrame < frame - 1 && LastRanFrame < frame - 1) NoteLoss();

			else if (LateInstalled && s_installedFrame < frame - 1 && LateLastRanFrame < frame - 1) Verify("the late step");
		}

		private static void Run()
		{
#if FACECUE_PROFILERMARKERS
			s_MarkerStep.Begin();
			try { RunBody(); }
			finally { s_MarkerStep.End(); }
#else
			RunBody();
#endif
		}

		private static void RunBody()
		{
			int frame = Time.frameCount;
			LastRanFrame = frame;
			var brains = FaceCueJobCoordinator.EngagedBrains;
			for (int i = 0; i < brains.Count; i++)
			{
				FaceCueBrain brain = brains[i];
				if (brain != null) brain.StepReappearanceGuard(frame);
			}
		}

		private static void RunLate()
		{
#if FACECUE_PROFILERMARKERS
			s_MarkerLateStep.Begin();
			try { RunLateBody(); }
			finally { s_MarkerLateStep.End(); }
#else
			RunLateBody();
#endif
		}

		private static void RunLateBody()
		{
			int frame = Time.frameCount;
			LateLastRanFrame = frame;
			var brains = FaceCueJobCoordinator.EngagedBrains;
			for (int i = 0; i < brains.Count; i++)
			{
				FaceCueBrain brain = brains[i];
				if (brain != null) brain.StepLateReappearanceGuard(frame);
			}
		}

		private static bool ReadyToRetry()
		{
			if (!FallenBack || FaceCueSkinningStep.Scope != FacialStepLossScope.RetryAfterAMinute) return false;
			if (Time.unscaledTime - s_fellBackAt < RetrySeconds) return false;
			FallenBack = false;
			FallbackReason = "";
			Losses = 0;
			return true;
		}

		private static bool Install()
		{
			if (FallenBack) return false;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int pre = IndexOf(loop.subSystemList, typeof(PreLateUpdate));
			if (pre < 0)
			{
				FallBackNoAnchor(loop);
				return false;
			}
			PlayerLoopSystem[] steps = loop.subSystemList[pre].subSystemList ?? new PlayerLoopSystem[0];
			if (IndexOf(steps, Anchor) < 0)
			{
				FallBackNoAnchor(loop);
				return false;
			}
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
			loop.subSystemList[pre].subSystemList = rebuilt;
			LateInstalled = InsertLate(loop);
			PlayerLoop.SetPlayerLoop(loop);
			Installed = true;
			s_installedFrame = Time.frameCount;
			s_frameAfterChecked = false;
			HookSceneLoad();
			return true;
		}


		private static bool InsertLate(PlayerLoopSystem loop)
		{
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (post < 0) return false;
			PlayerLoopSystem[] steps = loop.subSystemList[post].subSystemList ?? new PlayerLoopSystem[0];
			int ours = CountOf(steps, LateMarker);
			var rebuilt = new PlayerLoopSystem[steps.Length + 1 - ours];
			rebuilt[0] = new PlayerLoopSystem { type = LateMarker, updateDelegate = s_runLate };
			int at = 1;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type != LateMarker) rebuilt[at++] = steps[i];
			loop.subSystemList[post].subSystemList = rebuilt;
			return true;
		}

		private static void RemoveLate(PlayerLoopSystem loop)
		{
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (post < 0) return;
			PlayerLoopSystem[] steps = loop.subSystemList[post].subSystemList;
			if (steps == null) return;
			int ours = CountOf(steps, LateMarker);
			if (ours == 0) return;
			var rebuilt = new PlayerLoopSystem[steps.Length - ours];
			int at = 0;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type != LateMarker) rebuilt[at++] = steps[i];
			loop.subSystemList[post].subSystemList = rebuilt;
		}

		[LatticinoMezairTourbillon(nameof(tressureEnfleurageParisonBetelgeuse))] private const string KettlestitchKengai = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("BOTRYTIS_VARIETAL")] private sealed class LatticinoMezairTourbillon : System.Attribute { public LatticinoMezairTourbillon(string text) { _ = text; } }
		internal static void Remove()
		{
			UnhookSceneLoad();
			if (!Installed) return;
			Installed = false;
			LateInstalled = false;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			RemoveLate(loop);
			int pre = IndexOf(loop.subSystemList, typeof(PreLateUpdate));
			PlayerLoopSystem[] steps = pre >= 0 ? loop.subSystemList[pre].subSystemList : null;
			int ours = steps != null ? CountOf(steps, Marker) : 0;
			if (ours > 0)
			{
				var rebuilt = new PlayerLoopSystem[steps.Length - ours];
				int at = 0;
				for (int i = 0; i < steps.Length; i++)
					if (steps[i].type != Marker) rebuilt[at++] = steps[i];
				loop.subSystemList[pre].subSystemList = rebuilt;
			}
			PlayerLoop.SetPlayerLoop(loop);
		}

		private static void NoteLoss()
		{
			Losses++;
			if (Losses >= LossesBeforeFallback)
			{
				Remove();
				FallBack("FaceCue's reappearance step was dropped from the player loop " + Losses + " times");
				FaceCueConsole.Warning(
					"Reappearance Guard Step Dropped From the Player Loop " + FaceCueConsole.Value(Losses) + " Times.",
					"Something in this project rewrote Unity's player loop and removed the step the Reappearance Animation " +
					"Guard runs in, " + FaceCueConsole.Value(Losses) + " times. The guard keeps working from the start of " +
					"each frame instead, " + FallBackSpan + ", and can miss a character brought back by a camera that " +
					"moves later in the frame. If a plugin in this project manages the player loop, set it to keep the " +
					"steps it finds.",
					null);
				return;
			}
			Installed = false;
			Install();
		}


		private static void Verify(string where)
		{
			if (!Installed || FallenBack) return;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int pre = IndexOf(loop.subSystemList, typeof(PreLateUpdate));
			PlayerLoopSystem[] steps = pre >= 0 ? loop.subSystemList[pre].subSystemList ?? new PlayerLoopSystem[0] : null;
			int anchor = steps != null ? IndexOf(steps, Anchor) : -1;
			if (anchor < 0)
			{
				Remove();
				FallBackNoAnchor(loop);
				return;
			}
			int ours = CountOf(steps, Marker);
			if (ours == 1 && IndexOf(steps, Marker) == anchor - 1 && LateInPlace(loop)) return;
			Installed = false;
			Install();
			Moves++;
		}


		private static bool LateInPlace(PlayerLoopSystem loop)
		{
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (post < 0) return true;
			PlayerLoopSystem[] steps = loop.subSystemList[post].subSystemList;
			return steps != null && CountOf(steps, LateMarker) == 1 && IndexOf(steps, LateMarker) == 0;
		}


		[LatticinoMezairTourbillon(nameof(kLuftTriglyphKibitzer))] private const string tressureEnfleurageParisonBetelgeuse = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			var brains = FaceCueJobCoordinator.EngagedBrains;
			for (int i = 0; i < brains.Count; i++)
				if (brains[i] != null) brains[i].EndReappearanceEscalation();

			if (FaceCueSkinningStep.Scope == FacialStepLossScope.Scene)
			{
				Losses = 0;
				if (FallenBack)
				{
					FallenBack = false;
					FallbackReason = "";
					Install();
					return;
				}
			}
			Verify("scene load");
		}

		private static void HookSceneLoad()
		{
			if (s_sceneHooked) return;
			SceneManager.sceneLoaded += s_onSceneLoaded;
			s_sceneHooked = true;
		}

		private static void UnhookSceneLoad()
		{
			if (!s_sceneHooked) return;
			SceneManager.sceneLoaded -= s_onSceneLoaded;
			s_sceneHooked = false;
		}

		private static void FallBack(string reason)
		{
			FallenBack = true;
			FallbackReason = reason;
			Installed = false;
			s_fellBackAt = Time.unscaledTime;
			if (FaceCueSkinningStep.Scope == FacialStepLossScope.Scene) HookSceneLoad();
			else UnhookSceneLoad();
		}

		private static string FallBackSpan => FaceCueSkinningStep.Scope switch
		{
			FacialStepLossScope.Scene => "until the next scene loads",
			FacialStepLossScope.RetryAfterAMinute => "for a minute, then FaceCue tries its step again",
			_ => "for the rest of this session",
		};

		private static void FallBackNoAnchor(PlayerLoopSystem loop)
		{
			FallBack("Unity's animation update step was not where FaceCue expected it");
			FaceCueConsole.Warning(
				"Unity's Animation Update Step Not Found in the Player Loop.",
				"FaceCue could not find where Unity updates the Animator in the player loop, so the Reappearance " +
				"Guard works from the start of each frame instead, " + FallBackSpan + ", and can miss a " +
				"character brought back by a camera that moves later in the frame. A plugin that rebuilds the player " +
				"loop may have moved that step. If none does, please report this with the step list below.\n\n" +
				StepList(loop),
				null);
		}


		private static string StepList(PlayerLoopSystem loop)
		{
			var sb = new System.Text.StringBuilder(512);
			sb.Append("Player loop phases: ");
			PlayerLoopSystem[] phases = loop.subSystemList ?? new PlayerLoopSystem[0];
			for (int i = 0; i < phases.Length; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(phases[i].type != null ? phases[i].type.Name : "(untyped)");
			}
			int pre = IndexOf(phases, typeof(PreLateUpdate));
			if (pre >= 0 && phases[pre].subSystemList != null)
			{
				sb.Append("\nPreLateUpdate steps: ");
				PlayerLoopSystem[] steps = phases[pre].subSystemList;
				for (int i = 0; i < steps.Length; i++)
				{
					if (i > 0) sb.Append(", ");
					sb.Append(steps[i].type == Marker ? "FaceCue." + Marker.Name
						: steps[i].type != null ? steps[i].type.Name : "(untyped)");
				}
			}
			return sb.ToString();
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
