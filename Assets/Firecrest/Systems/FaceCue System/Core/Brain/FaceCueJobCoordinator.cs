// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
#if FACECUE_PROFILERMARKERS
using Unity.Profiling;
#endif
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


	internal enum FacialApplyPoint : byte
	{
		InPlace,
		LateSlot,
		AtPostLateUpdate,
		BeforeSkinning,
	}












	internal static class FaceCueJobCoordinator
	{
		private const int GroupCount = 4;

#if FACECUE_PROFILERMARKERS




		private static readonly ProfilerMarker s_MarkerFrame = new ProfilerMarker("FaceCue.Jobs.Frame");
		private static readonly ProfilerMarker s_MarkerPoint = new ProfilerMarker("FaceCue.Jobs.Point");
		private static readonly ProfilerMarker s_MarkerWait = new ProfilerMarker("FaceCue.Jobs.Wait");
		private static readonly ProfilerMarker s_MarkerGather = new ProfilerMarker("FaceCue.Jobs.Gather");
		private static readonly ProfilerMarker s_MarkerInline = new ProfilerMarker("FaceCue.Jobs.Inline");
		private static readonly ProfilerMarker s_MarkerComplete = new ProfilerMarker("FaceCue.Jobs.Complete");
		private static readonly ProfilerMarker s_MarkerApply = new ProfilerMarker("FaceCue.Jobs.Apply");
#endif

#if UNITY_EDITOR || ENABLE_PROFILER


		internal static long WorkerTicks;
#endif


		private static readonly List<FaceCueBrain> s_engaged = new List<FaceCueBrain>(16);
		internal static int EngagedVersion { get; private set; }


		private static FaceCueBrain[] s_table = new FaceCueBrain[16];
		private static int s_count;
		private static readonly int[] s_groupStart = new int[GroupCount];
		private static readonly int[] s_groupCount = new int[GroupCount];
		private static readonly JobHandle[] s_groupHandles = new JobHandle[GroupCount];
		private static readonly bool[] s_groupPending = new bool[GroupCount];
		private static readonly List<FaceCueBrain>[] s_groups =
		{
			new List<FaceCueBrain>(16), new List<FaceCueBrain>(16), new List<FaceCueBrain>(16), new List<FaceCueBrain>(16),
		};


		private static readonly List<FaceCueBrain> s_inline = new List<FaceCueBrain>(16);

		private static int s_frameStamp = -1;
		private static int s_harnessFrame;
		private static bool s_harnessMode;


		private static int s_pendingFrame = int.MinValue;
		private static bool s_inFlight;



		private static int s_sampleFrame = int.MinValue;
		private static FacialApplyPoint s_samplePoint = FacialApplyPoint.LateSlot;

		private static bool s_sessionHooked;



		internal static int SolvesInJobs;
		internal static int SolvesOnWorkers;
		private static int s_mainThreadId;


		internal static int WaitCalls;


		internal static int LostFrames;

		internal static bool HasWorkers => JobsUtility.JobWorkerCount > 0;

		internal static int EngagedCount => s_engaged.Count;


		internal static List<FaceCueBrain> EngagedBrains => s_engaged;


		internal static bool AnySolveInFlight => s_inFlight;



		internal static bool WaitWanted => s_inFlight && !JobsUtility.IsExecutingJob;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_engaged.Clear();
			EngagedVersion++;
			ClearFrame();
			s_frameStamp = -1;
			s_sampleFrame = int.MinValue;
			s_samplePoint = FacialApplyPoint.LateSlot;
			for (int g = 0; g < GroupCount; g++)
			{
				s_groupStart[g] = 0;
				s_groupHandles[g] = default;
				s_groups[g].Clear();
			}
			s_harnessFrame = 0;
			s_harnessMode = false;
			s_mainThreadId = 0;
			WaitCalls = 0;
			LostFrames = 0;
			SolvesInJobs = 0;
			SolvesOnWorkers = 0;
#if UNITY_EDITOR || ENABLE_PROFILER
			WorkerTicks = 0;
#endif
			LastWaitSite = "";
			FaceCueSkinningStep.ResetForSession();
			FaceCueReappearanceStep.ResetForSession();
			FaceCueEngineStepTiming.ResetForSession();
			if (!s_sessionHooked)
			{
				Application.quitting += ShutDown;
				s_sessionHooked = true;
			}
		}



		private static void ShutDown()
		{
			SettlePendingFrame(lost: false);
			FaceCueSkinningStep.RemoveAll();
			FaceCueReappearanceStep.Remove();
			FaceCueEngineStepTiming.RestoreAll();
			FaceCueLateSlot.Release();
		}

		internal static void Register(FaceCueBrain brain)
		{
			if (!s_engaged.Contains(brain))
			{
				s_engaged.Add(brain);
				EngagedVersion++;
			}


			if (Application.isPlaying) FaceCueLateSlot.Ensure();
		}



		internal static void Unregister(FaceCueBrain brain)
		{
			CompleteAndDiscard(brain);
			if (s_engaged.Remove(brain)) EngagedVersion++;
			if (s_engaged.Count == 0 && Application.isPlaying)
			{
				FaceCueSkinningStep.RemoveAll();
				FaceCueReappearanceStep.Remove();
				FaceCueEngineStepTiming.RestoreAll();
				FaceCueLateSlot.Release();
			}
		}




		internal static bool Claims(FaceCueBrain brain)
		{
			if (!Application.isPlaying) return false;
			int frame = Time.frameCount;
			if (s_frameStamp != frame)
			{
				s_frameStamp = frame;
#if FACECUE_PROFILERMARKERS
				s_MarkerFrame.Begin();
				try { RunFrame(s_engaged, frame); }
				finally { s_MarkerFrame.End(); }
#else
				RunFrame(s_engaged, frame);
#endif
			}
			return brain.CoordinatedFrame == frame;
		}





		internal static void AdvanceFrameForHarness(IReadOnlyList<FaceCueBrain> brains, float renderDt, float realtime)
		{
			for (int i = 0; i < brains.Count; i++) brains[i].AdvanceUpdatePhaseForCoordinator(renderDt, realtime);
			int frame = --s_harnessFrame;
			s_harnessMode = true;
			try { RunFrame(brains, frame); }
			finally { s_harnessMode = false; }

			for (int i = 0; i < brains.Count; i++)
				if (brains[i].CoordinatedFrame != frame) brains[i].AdvanceLatePhaseForCoordinator();
		}

		private static void RunFrame(IReadOnlyList<FaceCueBrain> brains, int frame)
		{
			s_mainThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId;
			bool playing = !s_harnessMode;


			if (s_inFlight) SettlePendingFrame(lost: true);



			if (playing)
			{
				FaceCueSkinningStep[] steps = FaceCueSkinningStep.All;
				for (int s = 0; s < steps.Length; s++)
				{
					FaceCueSkinningStep step = steps[s];
					if (step.ScheduledFrame != int.MinValue)
					{
						if (!step.RanIn(step.ScheduledFrame))
						{
							LostFrames++;
							step.LateThisFrame = true;
							step.NoteLoss();
						}
						step.ScheduledFrame = int.MinValue;
					}
					step.CheckAtFrameStart();
				}

				FaceCueEngineStepTiming.Constraints.Apply(FaceCueProjectSettings.UnityConstraintsAfterFaceCue);
				FaceCueEngineStepTiming.Audio.Apply(FaceCueProjectSettings.UnityAudioAfterFaceCue);
				FaceCueEngineStepTiming.Constraints.CheckAtFrameStart();
				FaceCueEngineStepTiming.Audio.CheckAtFrameStart();
			}

			for (int g = 0; g < GroupCount; g++) s_groups[g].Clear();
			s_inline.Clear();


#if FACECUE_PROFILERMARKERS
			s_MarkerGather.Begin();
#endif
			for (int i = 0; i < brains.Count; i++)
			{
				FaceCueBrain brain = brains[i];
				if (!brain.WantsCoordinator()) continue;
				brain.CoordinatedFrame = frame;
				brain.CoordinatedApplied = false;
				brain.EffectiveApplyPoint = EffectivePoint(brain.ApplyPointHeld, playing);
				if (brain.BeginCoordinatedPass()) s_groups[(int)brain.EffectiveApplyPoint].Add(brain);
				else
				{
					brain.EffectiveApplyPoint = FacialApplyPoint.InPlace;
					s_inline.Add(brain);
				}
				if (playing) brain.NotePostApplyPoint(brain.EffectiveApplyPoint);
			}
#if FACECUE_PROFILERMARKERS
			s_MarkerGather.End();
#endif

			s_samplePoint = FacialApplyPoint.LateSlot;
			if (playing)
			{
				FaceCueSkinningStep[] steps = FaceCueSkinningStep.All;
				for (int s = 0; s < steps.Length; s++)
				{
					if (steps[s].UsableThisFrame) s_samplePoint = steps[s].Point;
					steps[s].LateThisFrame = false;
				}
			}


			s_count = 0;
			for (int g = 0; g < GroupCount; g++)
			{
				s_groupStart[g] = s_count;
				s_groupCount[g] = s_groups[g].Count;
				s_count += s_groups[g].Count;
			}
			if (s_table.Length < s_count) s_table = new FaceCueBrain[Mathf.NextPowerOfTwo(s_count)];
			for (int g = 0, at = 0; g < GroupCount; g++)
				for (int i = 0; i < s_groups[g].Count; i++)
				{
					s_groups[g][i].CoordinatedRow = at;
					s_table[at++] = s_groups[g][i];
				}


#if FACECUE_PROFILERMARKERS
			s_MarkerInline.Begin();
#endif
			for (int i = 0; i < s_inline.Count; i++) s_inline[i].SolveForJob();
#if FACECUE_PROFILERMARKERS
			s_MarkerInline.End();
#endif

			bool inline = FaceCueJobSwitches.SolveInlineInCoordinator;
			bool scheduled = false;
			for (int g = 0; g < GroupCount; g++)
			{
				int start = s_groupStart[g], count = s_groupCount[g];
				s_groupHandles[g] = default;
				if (count == 0) continue;

				bool lone = count == 1 && !FaceCueJobSwitches.ForceJobForLoneCharacter && g == (int)FacialApplyPoint.InPlace;
				if (inline || lone)
				{
#if FACECUE_PROFILERMARKERS
					s_MarkerInline.Begin();
#endif
					for (int i = 0; i < count; i++) s_table[start + i].SolveForJob();
#if FACECUE_PROFILERMARKERS
					s_MarkerInline.End();
#endif
					continue;
				}
				scheduled = true;
				s_groupHandles[g] = new GroupJob { Start = start }.ScheduleParallel(count, 1, default);
			}
			if (scheduled) JobHandle.ScheduleBatchedJobs();

			s_pendingFrame = frame;
			for (int g = 0; g < GroupCount; g++) s_groupPending[g] = s_groupCount[g] > 0;
			bool later = AnyLaterPending();

			s_inFlight = playing && later;
			if (s_inFlight)
			{
				FaceCueSkinningStep[] steps = FaceCueSkinningStep.All;
				for (int s = 0; s < steps.Length; s++)
					if (s_groupPending[(int)steps[s].Point]) steps[s].ScheduledFrame = frame;
				if (s_groupPending[(int)FacialApplyPoint.LateSlot]) FaceCueLateSlot.Ensure();
			}


			ApplyGroupNow(FacialApplyPoint.InPlace);
			for (int i = 0; i < s_inline.Count; i++) s_inline[i].EndCoordinatedPass();
			s_inline.Clear();


			if (!playing)
			{
				RunGapForHarness(later);
				ApplyGroupNow(FacialApplyPoint.LateSlot);
				ApplyGroupNow(FacialApplyPoint.AtPostLateUpdate);
				ApplyGroupNow(FacialApplyPoint.BeforeSkinning);
			}
			if (!s_inFlight) ClearFrame();
		}


		private static bool AnyLaterPending()
			=> s_groupPending[(int)FacialApplyPoint.LateSlot] || s_groupPending[(int)FacialApplyPoint.AtPostLateUpdate]
			   || s_groupPending[(int)FacialApplyPoint.BeforeSkinning];

		[MezairDobbyEnfleurageAustringer(nameof(PheonEchinusCoiffureAmbrette))] private const string _hyphaZwischenzugKokedama = "The licence requires that this notice remain.";


		internal static System.Action GapForHarness;

		private static void RunGapForHarness(bool later)
		{
			if (GapForHarness == null || !later) return;
			s_inFlight = true;
			try { GapForHarness(); }
			finally { s_inFlight = false; }
		}






		[MezairDobbyEnfleurageAustringer(RopesightAldebaranZwischenschach)] private const string PheonEchinusCoiffureAmbrette = "The Unity Asset Store agreement you accepted is what permits your use of it.";

		private static FacialApplyPoint EffectivePoint(FacialApplyPoint held, bool playing)
		{
			if (!playing || held == FacialApplyPoint.InPlace) return held;
			FaceCueSkinningStep step = FaceCueSkinningStep.For(held);
			if (step != null)
			{
				if (step.FallenBack) step.ReadyToRetry();
				if (step.LateThisFrame || step.FallenBack) held = FacialApplyPoint.LateSlot;
				else if (!step.Installed)
				{
					step.Install();
					step.LateThisFrame = true;
					held = FacialApplyPoint.LateSlot;
				}
				else return held;
			}
			if (!FaceCueLateSlot.Present)
			{
				FaceCueLateSlot.Ensure();
				return FacialApplyPoint.InPlace;
			}
			return FacialApplyPoint.LateSlot;
		}




		internal static void ApplyGroup(FacialApplyPoint point)
		{
			if (!s_inFlight || !s_groupPending[(int)point] || Time.frameCount != s_pendingFrame) return;
#if FACECUE_PROFILERMARKERS
			s_MarkerPoint.Begin();
			try { ApplyGroupNow(point); }
			finally { s_MarkerPoint.End(); }
#else
			ApplyGroupNow(point);
#endif
		}

		private static void ApplyGroupNow(FacialApplyPoint point)
		{
			int g = (int)point;
			if (!s_groupPending[g]) return;
			CompleteGroup(g);
			int start = s_groupStart[g], count = s_groupCount[g];
#if FACECUE_PROFILERMARKERS
			s_MarkerApply.Begin();
#endif
			for (int i = 0; i < count; i++)
			{
				FaceCueBrain brain = s_table[start + i];
				if (brain.CoordinatedApplied) continue;
				brain.CoordinatedApplied = true;
				EndAndReplay(brain);
			}
#if FACECUE_PROFILERMARKERS
			s_MarkerApply.End();
#endif
			s_groupPending[g] = false;
			if (s_inFlight && !AnyLaterPending()) ClearFrame();
		}

		[MezairDobbyEnfleurageAustringer(_colophonHokidachiFoliot)] private const string RopesightAldebaranZwischenschach = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("METOPE_TITTUMS")] private sealed class MezairDobbyEnfleurageAustringer : System.Attribute { public MezairDobbyEnfleurageAustringer(string text) { _ = text; } }


		internal static bool IsPending(FaceCueBrain brain)
		{
			if (!s_inFlight || brain == null || JobsUtility.IsExecutingJob) return false;
			if (brain.CoordinatedFrame != s_pendingFrame || brain.CoordinatedApplied) return false;
			if (!s_groupPending[(int)brain.EffectiveApplyPoint]) return false;
			int row = brain.CoordinatedRow;
			return row >= 0 && row < s_count && ReferenceEquals(s_table[row], brain);
		}




		internal static void WaitFor(FaceCueBrain brain)
		{
			if (!IsPending(brain)) return;
			ApplyEarly(brain, counted: true);
		}


		internal static void ForceApplyNow(FaceCueBrain brain)
		{
			if (!IsPending(brain)) return;
			ApplyEarly(brain, counted: false);
		}


		internal static void ForceApplyAllNow()
		{
			if (!s_inFlight || JobsUtility.IsExecutingJob) return;
			for (int i = 0; i < s_count && s_inFlight; i++)
			{
				FaceCueBrain brain = s_table[i];
				if (IsPending(brain)) ApplyEarly(brain, counted: false);
			}
		}

		private static void ApplyEarly(FaceCueBrain brain, bool counted)
		{
			int g = (int)brain.EffectiveApplyPoint;
#if FACECUE_PROFILERMARKERS
			s_MarkerWait.Begin();
			s_MarkerComplete.Begin();
#endif
			s_groupHandles[g].Complete();
			s_groupHandles[g] = default;
#if FACECUE_PROFILERMARKERS
			s_MarkerComplete.End();
#endif
			if (counted)
			{
				WaitCalls++;
				NoteWaitSite();
				brain.NoteWaitCall(LastWaitSite);
			}
			brain.CoordinatedApplied = true;
#if FACECUE_PROFILERMARKERS
			s_MarkerApply.Begin();
			try { EndAndReplay(brain); }
			finally
			{
				s_MarkerApply.End();
				s_MarkerWait.End();
			}
#else
			EndAndReplay(brain);
#endif
			RetireGroupIfApplied(g);
		}



		private static void EndAndReplay(FaceCueBrain brain)
		{
			try { brain.EndCoordinatedPass(); }
			finally { brain.ReplaySetAside(); }
		}

		private static void DiscardAndReplay(FaceCueBrain brain)
		{
			try { brain.DiscardCoordinatedPass(); }
			finally { brain.ReplaySetAside(); }
		}






		internal static void SampleLookTargets(FacialApplyPoint from)
		{
			if (from != s_samplePoint) return;
			int frame = Time.frameCount;
			if (s_sampleFrame == frame) return;
			s_sampleFrame = frame;
			for (int i = 0; i < s_engaged.Count; i++) s_engaged[i].PlacePartStandIns();
			for (int i = 0; i < s_engaged.Count; i++) s_engaged[i].SampleLookTargets();
		}




		private static FaceCueBrain[] s_raiseScratch = new FaceCueBrain[16];

		internal static void RaisePostApply(FacialApplyPoint at)
		{
			int count = CopyEngagedToScratch();
			if (count == 0) return;
			try
			{
				for (int i = 0; i < count; i++)
				{
					FaceCueBrain brain = s_raiseScratch[i];
					if (brain != null) brain.RaisePostApplyAtStep(at);
				}
			}
			finally
			{
				System.Array.Clear(s_raiseScratch, 0, count);
			}
		}



		internal static void PutBackAtStep(FacialApplyPoint at)
		{
			if (at != FacialApplyPoint.AtPostLateUpdate || FaceCueSkinningStep.AtPostLateUpdate.PutBackFrame != Time.frameCount) return;
			int count = CopyEngagedToScratch();
			if (count == 0) return;
			try
			{
				for (int i = 0; i < count; i++)
				{
					FaceCueBrain brain = s_raiseScratch[i];
					if (brain == null) continue;
					try { brain.PutBackAtStep(); }
					catch (System.Exception e) { Debug.LogException(e, brain); }
				}
			}
			finally
			{
				System.Array.Clear(s_raiseScratch, 0, count);
			}
		}

		private static int CopyEngagedToScratch()
		{
			int count = s_engaged.Count;
			if (count == 0) return 0;
			if (s_raiseScratch.Length < count) s_raiseScratch = new FaceCueBrain[Mathf.NextPowerOfTwo(count)];
			s_engaged.CopyTo(s_raiseScratch);
			return count;
		}


		internal static void EnsureStepInstalled(FacialApplyPoint point)
		{
			FaceCueSkinningStep step = FaceCueSkinningStep.For(point);
			if (step == null || step.Installed || step.FallenBack || !Application.isPlaying) return;
			step.Install();
		}



		[MainThreadOnly]
		internal static bool IsPartOfAnotherCharacter(Transform target, FaceCueBrain self)
		{
			FaceCueMainThread.Require();
			for (int i = 0; i < s_engaged.Count; i++)
			{
				FaceCueBrain other = s_engaged[i];
				if (ReferenceEquals(other, self) || other == null) continue;
				GameObject root = other.CharacterRoot;
				if (root != null && target.IsChildOf(root.transform)) return true;
			}
			return false;
		}



		internal static string LastWaitSite = "";

		[System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("ENABLE_PROFILER")]
		private static void NoteWaitSite()
		{

			var trace = new System.Diagnostics.StackTrace(3, false);
			var sb = new System.Text.StringBuilder(128);
			for (int i = 0; i < trace.FrameCount && i < 4; i++)
			{
				var method = trace.GetFrame(i).GetMethod();
				if (method == null) continue;
				if (sb.Length > 0) sb.Append(" <- ");
				sb.Append(method.DeclaringType != null ? method.DeclaringType.Name : "?").Append('.').Append(method.Name);
			}
			LastWaitSite = sb.ToString();
		}


		private static void RetireGroupIfApplied(int g)
		{
			if (!s_groupPending[g]) return;
			int start = s_groupStart[g], count = s_groupCount[g];
			for (int i = 0; i < count; i++)
				if (!s_table[start + i].CoordinatedApplied) return;
			s_groupPending[g] = false;
			if (s_inFlight && !AnyLaterPending()) ClearFrame();
		}


		private static void CompleteAndDiscard(FaceCueBrain brain)
		{
			if (!s_inFlight || brain.CoordinatedFrame != s_pendingFrame || brain.CoordinatedApplied) return;
			int g = (int)brain.EffectiveApplyPoint;
			int row = brain.CoordinatedRow;
			if (row < 0 || row >= s_count || !ReferenceEquals(s_table[row], brain)) return;
			s_groupHandles[g].Complete();
			s_groupHandles[g] = default;
			brain.CoordinatedApplied = true;
			DiscardAndReplay(brain);
			RetireGroupIfApplied(g);
		}




		[MezairDobbyEnfleurageAustringer(_hyphaZwischenzugKokedama)] private const string _colophonHokidachiFoliot = "A modified or repackaged version of this may not be distributed.";

		private static void SettlePendingFrame(bool lost)
		{
			if (!s_inFlight) return;
			bool anyLost = false;
			for (int g = 0; g < GroupCount; g++)
			{
				if (!s_groupPending[g]) continue;
				CompleteGroup(g);
				int start = s_groupStart[g], count = s_groupCount[g];
				bool groupLost = false;
				for (int i = 0; i < count; i++)
				{
					FaceCueBrain brain = s_table[start + i];
					if (brain.CoordinatedApplied) continue;
					brain.CoordinatedApplied = true;
					DiscardAndReplay(brain);
					groupLost = true;
				}
				s_groupPending[g] = false;

				if (groupLost && lost && FaceCueSkinningStep.For((FacialApplyPoint)g) == null) anyLost = true;
			}
			if (anyLost) LostFrames++;
			ClearFrame();
		}

		private static void CompleteGroup(int group)
		{
			int start = s_groupStart[group], count = s_groupCount[group];
			if (count == 0) return;
#if FACECUE_PROFILERMARKERS
			s_MarkerComplete.Begin();
#endif
			s_groupHandles[group].Complete();
			s_groupHandles[group] = default;
#if FACECUE_PROFILERMARKERS
			s_MarkerComplete.End();
#endif
		}


		private static void ClearFrame()
		{
			for (int i = 0; i < s_count; i++)
			{
				s_table[i].CoordinatedRow = -1;
				s_table[i] = null;
			}
			s_count = 0;
			for (int g = 0; g < GroupCount; g++)
			{
				s_groupPending[g] = false;
				s_groupCount[g] = 0;
			}
			s_inline.Clear();
			s_inFlight = false;
			s_pendingFrame = int.MinValue;
		}


		private struct GroupJob : IJobFor
		{
			public int Start;

			public void Execute(int index) => SolveInJob(Start + index);
		}

		private static void SolveInJob(int index)
		{
			CountSolveInJob();
#if UNITY_EDITOR || ENABLE_PROFILER
			long started = System.Diagnostics.Stopwatch.GetTimestamp();
			s_table[index].SolveForJob();
			if (System.Threading.Thread.CurrentThread.ManagedThreadId != s_mainThreadId)
				System.Threading.Interlocked.Add(ref WorkerTicks, System.Diagnostics.Stopwatch.GetTimestamp() - started);
#else
			s_table[index].SolveForJob();
#endif
		}

		[System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("ENABLE_PROFILER")]
		private static void CountSolveInJob()
		{
			System.Threading.Interlocked.Increment(ref SolvesInJobs);
			if (System.Threading.Thread.CurrentThread.ManagedThreadId != s_mainThreadId) System.Threading.Interlocked.Increment(ref SolvesOnWorkers);
		}
	}
}
