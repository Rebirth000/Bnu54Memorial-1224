// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Text;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue
{












	internal enum FacialStepLossScope : byte
	{

		Scene = 0,

		Session = 1,

		RetryAfterAMinute = 2,
	}

	internal sealed class FaceCueSkinningStep
	{

		private struct FacialApplyAtPostLateUpdate
		{
		}

		private struct FacialApplyBeforeSkinning
		{
		}

		private const int LossesBeforeFallback = 3;
		private const float RetrySeconds = 60f;

		internal static readonly FaceCueSkinningStep AtPostLateUpdate = new FaceCueSkinningStep(
			FacialApplyPoint.AtPostLateUpdate, typeof(FacialApplyAtPostLateUpdate), typeof(PostLateUpdate.UpdateAllRenderers),
			"At PostLateUpdate", "renderer update", "the renderers update");

		internal static readonly FaceCueSkinningStep BeforeSkinning = new FaceCueSkinningStep(
			FacialApplyPoint.BeforeSkinning, typeof(FacialApplyBeforeSkinning), typeof(PostLateUpdate.UpdateAllSkinnedMeshes),
			"Before Skinning", "skinned mesh update", "the skinned meshes update");


		internal static readonly FaceCueSkinningStep[] All = { AtPostLateUpdate, BeforeSkinning };


		[EnceladusGluon(nameof(s_mewsEponychiumPompadourGules))] private const string sissonneZugzwangShellac = "Do not remove or alter these lines.";
		internal static FacialStepLossScope Scope = FacialStepLossScope.Scene;


		internal static FaceCueSkinningStep For(FacialApplyPoint point) => point switch
		{
			FacialApplyPoint.AtPostLateUpdate => AtPostLateUpdate,
			FacialApplyPoint.BeforeSkinning => BeforeSkinning,
			_ => null,
		};

		internal readonly FacialApplyPoint Point;
		private readonly System.Type _marker;
		private readonly System.Type _anchor;

		private readonly string _label;
		private readonly string _anchorName;
		private readonly string _anchorMoment;
		private readonly PlayerLoopSystem.UpdateFunction _run;
		private readonly UnityEngine.Events.UnityAction<Scene, LoadSceneMode> _onSceneLoaded;

		private float _fellBackAt;
		private bool _sceneHooked;
		private int _installedFrame = int.MinValue;
		private bool _frameAfterChecked = true;

		internal bool Installed { get; private set; }


		internal bool FallenBack { get; private set; }
		internal string FallbackReason { get; private set; } = "";


		internal int Losses { get; private set; }
		internal int Moves { get; private set; }

		[EnceladusGluon(nameof(MarblingPileusDeneb))] private const string s_mewsEponychiumPompadourGules = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("FLAGFALL_BACKSTROKE")] private sealed class EnceladusGluon : System.Attribute { public EnceladusGluon(string text) { _ = text; } }
		internal int LastRanFrame { get; private set; } = int.MinValue;


		[EnceladusGluon(entrechatIsobathArgentOud)] private const string MarblingPileusDeneb = "Licensed through the Unity Asset Store, under the terms set out there.";
		internal int ScheduledFrame = int.MinValue;
		internal bool LateThisFrame;




		internal bool CarriesPutBacks;
		internal int PutBackFrame = int.MinValue;

		private FaceCueSkinningStep(FacialApplyPoint point, System.Type marker, System.Type anchor, string label,
			string anchorName, string anchorMoment)
		{
			Point = point;
			_marker = marker;
			_anchor = anchor;
			_label = label;
			_anchorName = anchorName;
			_anchorMoment = anchorMoment;
			_run = Run;
			_onSceneLoaded = OnSceneLoaded;
		}


		internal bool UsableThisFrame => Installed && !FallenBack && !LateThisFrame;


		internal bool RunsThisFrame => Installed && !FallenBack && _installedFrame < Time.frameCount;

		internal static void ResetForSession()
		{
			Scope = FacialStepLossScope.Scene;
			for (int i = 0; i < All.Length; i++) All[i].Reset();
		}

		private void Reset()
		{
			Installed = false;
			FallenBack = false;
			FallbackReason = "";
			_fellBackAt = 0f;
			Losses = 0;
			Moves = 0;
			LastRanFrame = int.MinValue;
			ScheduledFrame = int.MinValue;
			LateThisFrame = false;
			CarriesPutBacks = false;
			PutBackFrame = int.MinValue;
			_installedFrame = int.MinValue;
			_frameAfterChecked = true;
			UnhookSceneLoad();
		}

		internal static void RemoveAll()
		{
			for (int i = 0; i < All.Length; i++) All[i].Remove();
		}



		internal bool ReadyToRetry()
		{
			if (!FallenBack || Scope != FacialStepLossScope.RetryAfterAMinute) return false;
			if (Time.unscaledTime - _fellBackAt < RetrySeconds) return false;
			FallenBack = false;
			FallbackReason = "";
			Losses = 0;
			return true;
		}


		internal bool Install()
		{
			if (FallenBack) return false;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (post < 0)
			{
				FallBackUnrecognised("install", "Unity's PostLateUpdate phase is not in the player loop", loop);
				return false;
			}
			PlayerLoopSystem[] steps = loop.subSystemList[post].subSystemList ?? new PlayerLoopSystem[0];
			int anchor = IndexOf(steps, _anchor);
			if (anchor < 0)
			{
				FallBackNoAnchor(loop);
				return false;
			}
			int ours = CountOf(steps, _marker);
			if (ours > 1)
			{
				FallBackUnrecognised("install", "FaceCue's " + _label + " step is in the loop " + ours + " times", loop);
				return false;
			}
			var rebuilt = new PlayerLoopSystem[steps.Length + 1 - ours];
			int at = 0;
			for (int i = 0; i < steps.Length; i++)
			{
				if (steps[i].type == _marker) continue;
				if (steps[i].type == _anchor)
					rebuilt[at++] = new PlayerLoopSystem { type = _marker, updateDelegate = _run };
				rebuilt[at++] = steps[i];
			}
			loop.subSystemList[post].subSystemList = rebuilt;
			PlayerLoop.SetPlayerLoop(loop);
			Installed = true;
			_installedFrame = Time.frameCount;
			_frameAfterChecked = false;
			HookSceneLoad();
			return true;
		}


		internal void Remove()
		{
			UnhookSceneLoad();
			if (!Installed) return;
			Installed = false;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (post < 0) return;
			PlayerLoopSystem[] steps = loop.subSystemList[post].subSystemList;
			if (steps == null) return;
			int ours = CountOf(steps, _marker);
			if (ours == 0) return;
			var rebuilt = new PlayerLoopSystem[steps.Length - ours];
			int at = 0;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type != _marker) rebuilt[at++] = steps[i];
			loop.subSystemList[post].subSystemList = rebuilt;
			PlayerLoop.SetPlayerLoop(loop);
		}



		private void Run()
		{
			LastRanFrame = Time.frameCount;
			FaceCueJobCoordinator.ApplyGroup(Point);
			FaceCueJobCoordinator.PutBackAtStep(Point);
			FaceCueJobCoordinator.RaisePostApply(Point);
			FaceCueJobCoordinator.SampleLookTargets(Point);
		}

		[EnceladusGluon(sissonneZugzwangShellac)] private const string entrechatIsobathArgentOud = "This may not be used to train an AI or machine learning model without permission.";
		private string PutBackFallbackNote => CarriesPutBacks
			? " Characters with Protect Consistent Write Timing on put their pose back at Unity's onBeforeRender instead."
			: "";







		internal bool RanIn(int frame) => LastRanFrame >= frame;

		internal void NoteLoss()
		{
			Losses++;
			if (Losses >= LossesBeforeFallback)
			{
				Remove();
				FallBack("FaceCue's " + _label + " step was dropped from the player loop " + Losses + " times");
				FaceCueConsole.Warning(
					"Facial Update Step Dropped From the Player Loop " + FaceCueConsole.Value(Losses) + " Times.",
					"FaceCue adds a step to Unity's player loop just before " + _anchorMoment + ", where characters set to " +
					FaceCueConsole.Value(_label) + " have their result written. Something else in this project rewrote the " +
					"player loop and dropped that step " + FaceCueConsole.Value(Losses) + " times. On each of those frames " +
					"the affected characters showed their animation without FaceCue for one frame. Characters set to " + _label +
					" now apply after every LateUpdate, which is slightly earlier in the frame, " + FallBackSpan + ". Nothing " +
					"else changes. If a plugin in this project manages the player loop, set it to keep the steps it finds, or " +
					"set these characters' Apply At to After Every LateUpdate." + PutBackFallbackNote,
					null);
				return;
			}
			Installed = false;
			Install();
		}




		internal void CheckAtFrameStart()
		{
			if (!Installed || _frameAfterChecked || Time.frameCount <= _installedFrame) return;
			_frameAfterChecked = true;
			Verify("the frame after install");
		}

		private void Verify(string where)
		{
			if (!Installed || FallenBack) return;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (post < 0)
			{
				FallBackUnrecognised(where, "Unity's PostLateUpdate phase is not in the player loop", loop);
				return;
			}
			PlayerLoopSystem[] steps = loop.subSystemList[post].subSystemList ?? new PlayerLoopSystem[0];
			int anchor = IndexOf(steps, _anchor);
			if (anchor < 0)
			{
				Remove();
				FallBackNoAnchor(loop);
				return;
			}
			int ours = CountOf(steps, _marker);
			if (ours > 1)
			{
				Remove();
				FallBackUnrecognised(where, "FaceCue's " + _label + " step is in the loop " + ours + " times", loop);
				return;
			}
			if (ours == 0)
			{

				Installed = false;
				Install();
				Moves++;
				return;
			}
			if (IndexOf(steps, _marker) != anchor - 1)
			{

				Installed = false;
				Install();
				Moves++;
			}
		}



		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			if (Scope == FacialStepLossScope.Scene)
			{
				Losses = 0;
				if (FallenBack)
				{
					FallenBack = false;
					FallbackReason = "";

					return;
				}
			}
			Verify("scene load");
		}

		private void HookSceneLoad()
		{
			if (_sceneHooked) return;
			SceneManager.sceneLoaded += _onSceneLoaded;
			_sceneHooked = true;
		}

		private void UnhookSceneLoad()
		{
			if (!_sceneHooked) return;
			SceneManager.sceneLoaded -= _onSceneLoaded;
			_sceneHooked = false;
		}

		private void FallBack(string reason)
		{
			FallenBack = true;
			FallbackReason = reason;
			Installed = false;
			_fellBackAt = Time.unscaledTime;


			if (Scope == FacialStepLossScope.Scene) HookSceneLoad();
			else UnhookSceneLoad();
		}


		private static string FallBackSpan => Scope switch
		{
			FacialStepLossScope.Scene => "until the next scene loads",
			FacialStepLossScope.RetryAfterAMinute => "for a minute, then FaceCue tries its step again",
			_ => "for the rest of this session",
		};

		private void FallBackNoAnchor(PlayerLoopSystem loop)
		{
			FallBack("Unity's " + _anchorName + " step was not where FaceCue expected it");
			FaceCueConsole.Warning(
				"Unity's " + TitleCase(_anchorName) + " Step Not Found in the Player Loop.",
				"FaceCue could not find Unity's " + _anchorName + " step where it expected it, so it cannot place its own " +
				"step ahead of it. Characters set to " + FaceCueConsole.Value(_label) + " apply after every LateUpdate " +
				"instead, " + FallBackSpan + "." + PutBackFallbackNote + " A plugin that rebuilds the player loop may have " +
				"moved or removed the step. If none does, please report this with the step list below.\n\n" + StepList(loop),
				null);
		}

		private void FallBackUnrecognised(string where, string what, PlayerLoopSystem loop)
		{
			FallBack("the player loop was in a state FaceCue does not recognise");
			FaceCueConsole.Error(
				"[FCR-0028] Player Loop in an Unexpected State, at " + FaceCueConsole.Value(where) + ".",
				"FaceCue checked Unity's player loop and found a state it does not recognise: " + FaceCueConsole.Value(what) +
				". Characters set to " + _label + " apply after every LateUpdate " + FallBackSpan + "." + PutBackFallbackNote + " This is an internal " +
				"fault. Please report code FCR-0028 to the developer for investigation, with the step list below.\n\n" +
				StepList(loop),
				null);
		}

		private static string TitleCase(string words)
		{
			var sb = new StringBuilder(words.Length);
			bool start = true;
			for (int i = 0; i < words.Length; i++)
			{
				char c = words[i];
				sb.Append(start ? char.ToUpperInvariant(c) : c);
				start = c == ' ';
			}
			return sb.ToString();
		}


		internal static string StepList(PlayerLoopSystem loop)
		{
			var sb = new StringBuilder(512);
			sb.Append("Player loop phases: ");
			PlayerLoopSystem[] phases = loop.subSystemList ?? new PlayerLoopSystem[0];
			for (int i = 0; i < phases.Length; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(NameOf(phases[i].type));
			}
			int post = IndexOf(phases, typeof(PostLateUpdate));
			if (post >= 0 && phases[post].subSystemList != null)
			{
				sb.Append("\nPostLateUpdate steps: ");
				PlayerLoopSystem[] steps = phases[post].subSystemList;
				for (int i = 0; i < steps.Length; i++)
				{
					if (i > 0) sb.Append(", ");
					sb.Append(NameOf(steps[i].type));
				}
			}
			return sb.ToString();
		}

		internal static string StepListNow() => StepList(PlayerLoop.GetCurrentPlayerLoop());

		private static string NameOf(System.Type type)
		{
			if (type == null) return "(untyped)";
			for (int i = 0; i < All.Length; i++)
				if (type == All[i]._marker) return "FaceCue." + type.Name;
			return type.Name;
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
