// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue
{












	internal sealed class FaceCueEngineStepTiming
	{
		internal static readonly FaceCueEngineStepTiming Constraints = new FaceCueEngineStepTiming(
			typeof(PreLateUpdate), "ConstraintManagerUpdate", "constraint", "Constraints",
			"a constraint that follows a bone FaceCue moves does not see FaceCue's pose");

		internal static readonly FaceCueEngineStepTiming Audio = new FaceCueEngineStepTiming(
			typeof(PostLateUpdate), "UpdateAudio", "audio", "Audio",
			"a sound placed on a bone FaceCue moves is heard from where the bone was before FaceCue's update");


		internal static readonly FaceCueEngineStepTiming[] All = { Constraints, Audio };

		private readonly System.Type _home;
		private readonly string _stepName;

		private readonly string _noun;
		private readonly string _title;
		private readonly string _consequence;
		private readonly UnityEngine.Events.UnityAction<Scene, LoadSceneMode> _onSceneLoaded;


		internal bool Moved { get; private set; }
		private System.Type _followed;
		private int _fromIndex;


		internal bool Unavailable { get; private set; }
		internal string UnavailableReason { get; private set; } = "";


		internal int Moves { get; private set; }

		private int _movedFrame = int.MinValue;
		private bool _frameAfterChecked = true;
		private bool _sceneHooked;

		private FaceCueEngineStepTiming(System.Type home, string stepName, string noun, string title, string consequence)
		{
			_home = home;
			_stepName = stepName;
			_noun = noun;
			_title = title;
			_consequence = consequence;
			_onSceneLoaded = OnSceneLoaded;
		}

		internal static void ResetForSession()
		{
			for (int i = 0; i < All.Length; i++) All[i].Reset();
		}

		internal static void RestoreAll()
		{
			for (int i = All.Length - 1; i >= 0; i--) All[i].Restore();
		}

		private void Reset()
		{
			Moved = false;
			Unavailable = false;
			UnavailableReason = "";
			Moves = 0;
			_followed = null;
			_fromIndex = 0;
			_movedFrame = int.MinValue;
			_frameAfterChecked = true;
			UnhookSceneLoad();
		}



		internal void Apply(bool wanted)
		{
			if (wanted == Moved) return;
			if (wanted)
			{
				if (!Unavailable) Move();
			}
			else Restore();
		}

		private void Move()
		{
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int home = IndexOf(loop.subSystemList, _home);
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (home < 0 || post < 0)
			{
				NotFound(loop);
				return;
			}
			PlayerLoopSystem[] homeSteps = loop.subSystemList[home].subSystemList ?? new PlayerLoopSystem[0];
			int from = HomeIndex(homeSteps, home == post);
			if (from < 0 || (home != post && IndexOfName(Late(loop, post), _stepName) >= 0))
			{
				NotFound(loop);
				return;
			}
			PlayerLoopSystem step = homeSteps[from];
			_followed = from > 0 ? homeSteps[from - 1].type : null;
			_fromIndex = from;
			loop.subSystemList[home].subSystemList = Without(homeSteps, from);
			PlayerLoopSystem[] late = Late(loop, post);
			int at = Placement(late);
			if (at < 0)
			{
				NotFound(loop);
				return;
			}
			loop.subSystemList[post].subSystemList = With(late, at, step);
			PlayerLoop.SetPlayerLoop(loop);
			Moved = true;
			_movedFrame = Time.frameCount;
			_frameAfterChecked = false;
			HookSceneLoad();
		}


		internal void Restore()
		{
			UnhookSceneLoad();
			if (!Moved) return;
			Moved = false;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int home = IndexOf(loop.subSystemList, _home);
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (home < 0 || post < 0) return;
			PlayerLoopSystem[] late = Late(loop, post);
			int at = MovedIndex(late);

			if (at < 0) return;
			PlayerLoopSystem step = late[at];
			loop.subSystemList[post].subSystemList = Without(late, at);
			PlayerLoopSystem[] homeSteps = loop.subSystemList[home].subSystemList ?? new PlayerLoopSystem[0];
			if (HomeIndex(homeSteps, home == post) < 0)
			{
				int after = _followed != null ? IndexOf(homeSteps, _followed) : -1;
				int to = after >= 0 ? after + 1 : Mathf.Min(_fromIndex, homeSteps.Length);
				loop.subSystemList[home].subSystemList = With(homeSteps, to, step);
			}
			PlayerLoop.SetPlayerLoop(loop);
		}

		internal void CheckAtFrameStart()
		{
			if (!Moved || _frameAfterChecked || Time.frameCount <= _movedFrame) return;
			_frameAfterChecked = true;
			Verify();
		}


		[HaggardPesadeNupp(nameof(_moyogiLoxodrome))] private const string emboiteEbaucheMesonVolte = "It travels only inside your own product, never as a copy to share or sell.";
		private void Verify()
		{
			if (!Moved) return;
			var loop = PlayerLoop.GetCurrentPlayerLoop();
			int home = IndexOf(loop.subSystemList, _home);
			int post = IndexOf(loop.subSystemList, typeof(PostLateUpdate));
			if (home < 0 || post < 0)
			{
				Moved = false;
				NotFound(loop);
				return;
			}
			PlayerLoopSystem[] homeSteps = loop.subSystemList[home].subSystemList ?? new PlayerLoopSystem[0];
			PlayerLoopSystem[] late = Late(loop, post);
			bool atHome = HomeIndex(homeSteps, home == post) >= 0;
			bool moved = MovedIndex(late) >= 0;
			int count = CountOfName(late, _stepName) + (home == post ? 0 : CountOfName(homeSteps, _stepName));
			if (moved && !atHome && count == 1) return;
			if (atHome && !moved && count == 1)
			{

				Moved = false;
				Move();
				Moves++;
				return;
			}
			if (moved) Restore();
			Moved = false;
			NotFound(loop);
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Verify();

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

		private static PlayerLoopSystem[] Late(PlayerLoopSystem loop, int post)
			=> loop.subSystemList[post].subSystemList ?? new PlayerLoopSystem[0];


		[HaggardPesadeNupp(millefioriEmboiteFomalhaut)] private const string _moyogiLoxodrome = "Your right to use this is only what the Unity Asset Store agreement grants.";
		private int HomeIndex(PlayerLoopSystem[] steps, bool sharesPhase)
		{
			int at = IndexOfName(steps, _stepName);
			if (at < 0 || !sharesPhase) return at;
			int anchor = IndexOf(steps, typeof(PostLateUpdate.UpdateAllRenderers));
			return anchor >= 0 && at < anchor ? at : -1;
		}

		[HaggardPesadeNupp(nameof(emboiteEbaucheMesonVolte))] private const string millefioriEmboiteFomalhaut = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("RENVERS_DAMASK_GUILLOCHE")] private sealed class HaggardPesadeNupp : System.Attribute { public HaggardPesadeNupp(string text) { _ = text; } }
		private int MovedIndex(PlayerLoopSystem[] late)
		{
			int anchor = IndexOf(late, typeof(PostLateUpdate.UpdateAllRenderers));
			if (anchor < 0) return -1;
			for (int i = anchor + 1; i < late.Length; i++)
				if (late[i].type != null && late[i].type.Name == _stepName) return i;
			return -1;
		}


		private int Placement(PlayerLoopSystem[] late)
		{
			int anchor = IndexOf(late, typeof(PostLateUpdate.UpdateAllRenderers));
			if (anchor < 0) return -1;
			int at = anchor + 1;
			for (int i = 0; i < All.Length && All[i] != this; i++)
				if (at < late.Length && late[at].type != null && late[at].type.Name == All[i]._stepName) at++;
			return at;
		}

		private void NotFound(PlayerLoopSystem loop)
		{
			Unavailable = true;
			UnavailableReason = "Unity's " + _noun + " step was not where FaceCue expected it";
			UnhookSceneLoad();
			FaceCueConsole.Warning(
				"Unity's " + _title + " Step Not Found in the Player Loop.",
				"FaceCue could not find Unity's " + _noun + " step where it expected it, so it cannot run it after FaceCue's " +
				"update. For this session it keeps Unity's own timing, and " + _consequence + ". A plugin that rebuilds the " +
				"player loop may have moved or removed the step. If none does, please report this with the step list below.\n\n" +
				FaceCueSkinningStep.StepList(loop),
				null);
		}

		private static PlayerLoopSystem[] Without(PlayerLoopSystem[] steps, int index)
		{
			var rebuilt = new PlayerLoopSystem[steps.Length - 1];
			for (int i = 0, at = 0; i < steps.Length; i++)
				if (i != index) rebuilt[at++] = steps[i];
			return rebuilt;
		}

		private static PlayerLoopSystem[] With(PlayerLoopSystem[] steps, int index, PlayerLoopSystem step)
		{
			var rebuilt = new PlayerLoopSystem[steps.Length + 1];
			for (int i = 0, at = 0; i < rebuilt.Length; i++)
				rebuilt[i] = i == index ? step : steps[at++];
			return rebuilt;
		}

		private static int IndexOf(PlayerLoopSystem[] steps, System.Type type)
		{
			if (steps == null) return -1;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type == type) return i;
			return -1;
		}

		private static int IndexOfName(PlayerLoopSystem[] steps, string name)
		{
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type != null && steps[i].type.Name == name) return i;
			return -1;
		}

		private static int CountOfName(PlayerLoopSystem[] steps, string name)
		{
			int n = 0;
			for (int i = 0; i < steps.Length; i++)
				if (steps[i].type != null && steps[i].type.Name == name) n++;
			return n;
		}
	}
}
