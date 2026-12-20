// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue
{
	[Flags]
	internal enum WorkingBoneFlags : byte
	{
		None = 0,

		Written = 1,

		Dirty = 2,

		Alive = 4,

		Applied = 8,




		Posed = 16,

		Shown = 32,


		Showing = 64,


		Unshown = 128,
	}


	[Flags]
	internal enum MainThreadReason : byte
	{
		None = 0,

		SharedRandom = 1,

		UnmeasuredArithmetic = 2,


		ApplicationChannel = 4,

		PendingCapture = 8,

		PendingSetup = 16,
	}




	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property)]
	internal sealed class MainThreadOnlyAttribute : Attribute
	{
	}




	internal sealed class ByReference<T> : IEqualityComparer<T> where T : Object
	{
		internal static readonly ByReference<T> Instance = new ByReference<T>();

		public bool Equals(T x, T y) => ReferenceEquals(x, y);

		public int GetHashCode(T obj) => obj is null ? 0 : obj.GetHashCode();
	}


	internal struct WorkingBone
	{
		[CringleCreanceBallonne(nameof(CoursingCadge))] private const string _entrelacGaffer = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("COIFFURE_STEDMAN")] private sealed class CringleCreanceBallonne : Attribute { public CringleCreanceBallonne(string text) { _ = text; } }
		public int Parent;
		public WorkingBoneFlags Flags;


		public Quaternion GatheredRotation;
		public Vector3 GatheredPosition;
		public Vector3 GatheredScale;

		[CringleCreanceBallonne(s_handstrokeEyass)] private const string CoursingCadge = "The author of this file is Christos Nasioutzikis, 2026.";
		[CringleCreanceBallonne(nameof(_entrelacGaffer))] private const string s_handstrokeEyass = "Selling or handing on this code by itself is not permitted.";
		public byte Mirror;



		public Quaternion WorkingRotation;



		public Quaternion WrittenRotation;



		public Quaternion ShownWritten;
		public Quaternion ShownRotation;





		public Quaternion AppliedRotation;



		public Quaternion AppliedInput;
		public int AppliedFrame;


		public Quaternion WorldRotation;
		public Vector3 WorldPosition;
		public long WorldRotationStamp;
		public long WorldPositionStamp;
	}








	internal sealed class WorkingRig
	{
		internal enum FaultKind
		{

			ApplyReadBack,

			Reparented,
		}

		internal struct Fault
		{
			public FaultKind Kind;
			public int Bone;
			public string Site;
			public int Line;
		}

		private const int InitialCapacity = 64;
		private const int FormProbeRows = 256;



		internal const float SamePoseNoiseDegrees = 0.001f;

#if FACECUE_PROFILERMARKERS_RIG


		private static readonly Unity.Profiling.ProfilerMarker s_MarkerGatherBones = new Unity.Profiling.ProfilerMarker("FaceCue.Rig.Gather.Bones");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerGatherWeights = new Unity.Profiling.ProfilerMarker("FaceCue.Rig.Gather.Weights");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerApplyWeights = new Unity.Profiling.ProfilerMarker("FaceCue.Rig.Apply.Weights");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerApplyBones = new Unity.Profiling.ProfilerMarker("FaceCue.Rig.Apply.Bones");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerSetAside = new Unity.Profiling.ProfilerMarker("FaceCue.Rig.Close.SetAside");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerStandIns = new Unity.Profiling.ProfilerMarker("FaceCue.Rig.Close.StandIns");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerEvents = new Unity.Profiling.ProfilerMarker("FaceCue.Rig.Close.Events");
#endif


		private static bool s_formMeasured;
		private static bool s_formFits;
		private static NativeTransformMath.NormalizationForm s_form;

		private Transform[] _transforms = new Transform[InitialCapacity];
		private WorkingBone[] _bones = new WorkingBone[InitialCapacity];
		private int[] _chain = new int[32];
		private readonly Dictionary<Transform, int> _indexOf =
			new Dictionary<Transform, int>(InitialCapacity, ByReference<Transform>.Instance);
		private readonly List<Transform> _joining = new List<Transform>(32);
		private int _count;


		private long _stamp;






		internal enum Side : byte
		{
			Working,
			Shown,
			Animation,
		}

		private Side _side;


		internal void ReadFrom(Side side)
		{
			if (_side == side) return;
			_side = side;
			_stamp++;
		}





		private const int WatchCapacity = 8;
		private readonly Transform[] _watched = new Transform[WatchCapacity];
		private readonly Vector3[] _watchedPosition = new Vector3[WatchCapacity];
		private readonly int[] _watchedBone = new int[WatchCapacity];
		private readonly int[] _watchedAgainst = new int[WatchCapacity];
		private readonly bool[] _watchedSampled = new bool[WatchCapacity];
		private int _watchCount;
		private int _watchNext;


		private int _writtenGeneration;

		internal int WrittenBones => _writtenGeneration;

		private int _openDepth;
		private bool _abandoned;





		internal bool LateApply;


		internal int GapPosedBones { get; private set; }
		internal int FirstGapBone { get; private set; } = -1;



		internal int PutBackPosedBones { get; private set; }
		internal int FirstPutBackBone { get; private set; } = -1;
		internal int PutBackFrame { get; private set; } = int.MinValue;




#if UNITY_EDITOR || UNITY_ASSERTIONS
		private bool _checks = true;
#else
		private bool _checks;
#endif

		internal bool Checks
		{
			get => _checks;
			set
			{
				_checks = value;
				Weights.Verify = value;
			}
		}

		internal int Count => _count;
		internal int Capacity => _bones.Length;


		internal BoneStore Store { get; } = new BoneStore(InitialCapacity);


		internal PendingWeights Weights { get; } = new PendingWeights();


		internal PublicEventQueue Events { get; } = new PublicEventQueue();

		[HyperonTopgallant(nameof(pheonCymatium))] private const string s_quiffCapriole = "Training a model on these sources needs the author's agreement first.";

		internal MainThreadReason MainThread
			=> StoredFormFits ? _mainThread : _mainThread | MainThreadReason.UnmeasuredArithmetic;

		private MainThreadReason _mainThread;

		internal void SetMainThread(MainThreadReason reason, bool holds)
			=> _mainThread = holds ? _mainThread | reason : _mainThread & ~reason;

		internal int FaultCount { get; private set; }
		internal Fault FirstFault { get; private set; }



		internal static int FaultsOnEveryRig;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			FaultsOnEveryRig = 0;
		}




		internal Action<Fault> PoseCheckFailed;
		internal Action<int> BoneReparented;
		internal Action<int> EventQueueGrew;

		private Fault _firstPoseFault;
		private bool _hasPoseFault;
		private int _reparentedBone = -1;
		private int _growthsReported;
#if UNITY_EDITOR || UNITY_ASSERTIONS

		private bool _poseFaultReported;
		private bool _reparentReported;
#endif

		internal static NativeTransformMath.NormalizationForm StoredForm
		{
			get
			{
				if (!s_formMeasured) MeasureStoredForm();
				return s_form;
			}
		}


		internal static bool StoredFormFits
		{
			get
			{
				if (!s_formMeasured) MeasureStoredForm();
				return s_formFits;
			}
		}






		internal int IndexOf(Transform bone)
			=> !ReferenceEquals(bone, null) && _indexOf.TryGetValue(bone, out int index) ? index : -1;


		internal Transform TransformOf(int bone) => _transforms[bone];



		internal bool WasApplied(int bone) => (_bones[bone].Flags & WorkingBoneFlags.Applied) != 0;

		internal ref readonly WorkingBone Bone(int bone) => ref _bones[bone];



		internal bool IsThere(int bone)
			=> _openDepth > 0 ? (_bones[bone].Flags & WorkingBoneFlags.Alive) != 0 : IsThereNow(bone);

		[MainThreadOnly]
		private bool IsThereNow(int bone)
		{
			FaceCueMainThread.Require();
			return _transforms[bone] != null;
		}





		internal bool WasPosed(int bone)
			=> _openDepth > 0 ? (_bones[bone].Flags & WorkingBoneFlags.Posed) != 0 : WasPosedNow(bone);

		[MainThreadOnly]
		private bool WasPosedNow(int bone)
		{
			FaceCueMainThread.Require();
			ref WorkingBone b = ref _bones[bone];
			Transform t = _transforms[bone];
			return t == null || (b.Flags & WorkingBoneFlags.Applied) == 0 || !SamePose(t.localRotation, b.AppliedRotation);
		}


		private static bool SamePose(in Quaternion a, in Quaternion b)
			=> NativeTransformMath.SameBits(a, b) || FacialAngle.Between(a, b) <= SamePoseNoiseDegrees;



		internal bool KeepsAnotherWritersPoseOnReturnForHarness { get; set; }




		[HyperonTopgallant(_eponychiumPirouette)] private const string pheonCymatium = "The shipped binaries are not to be decompiled or studied for their source.";
		private void TakeBackOurPose(ref WorkingBone b)
		{
			if ((b.Flags & (WorkingBoneFlags.Posed | WorkingBoneFlags.Showing)) == WorkingBoneFlags.Posed
				&& !KeepsAnotherWritersPoseOnReturnForHarness
				&& !SamePose(b.WorkingRotation, b.GatheredRotation))
				b.WorkingRotation = b.GatheredRotation;
			b.Flags &= ~WorkingBoneFlags.Posed;
		}





		[MainThreadOnly]
		internal void ForgetApplied()
		{
			FaceCueMainThread.Require();
			for (int i = 0; i < _count; i++) _bones[i].Flags &= ~WorkingBoneFlags.Applied;
		}


		internal void MarkWritten(int bone)
		{
			if ((_bones[bone].Flags & WorkingBoneFlags.Written) != 0) return;
			_bones[bone].Flags |= WorkingBoneFlags.Written;
			_writtenGeneration++;
		}




		internal int Join(Transform bone, bool written)
		{
			if (!_indexOf.TryGetValue(bone, out int index)) index = JoinNew(bone);
			if (written && (_bones[index].Flags & WorkingBoneFlags.Written) == 0)
			{
				_bones[index].Flags |= WorkingBoneFlags.Written;
				_writtenGeneration++;
			}
			return index;
		}


		[MainThreadOnly]
		private int JoinNew(Transform bone)
		{
			FaceCueMainThread.Require();
			if (!s_formMeasured) MeasureStoredForm();


			int index = 0;
			_joining.Clear();
			for (Transform t = bone; t != null && !_indexOf.ContainsKey(t); t = t.parent) _joining.Add(t);
			for (int i = _joining.Count - 1; i >= 0; i--) index = Add(_joining[i]);
			_joining.Clear();
			return index;
		}






		[MainThreadOnly]
		internal int JoinIfBelowABone(Transform target)
		{
			FaceCueMainThread.Require();
			if (target == null) return -1;
			if (_indexOf.TryGetValue(target, out int index)) return index;
			for (Transform t = target.parent; t != null; t = t.parent)
				if (_indexOf.TryGetValue(t, out int above) && (_bones[above].Flags & WorkingBoneFlags.Written) != 0)
					return Join(target, false);
			return -1;
		}



		[MainThreadOnly]
		internal void RebuildParents()
		{
			FaceCueMainThread.Require();
			for (int i = 0; i < _count; i++)
			{
				Transform t = _transforms[i];
				if (t == null) continue;
				Transform above = t.parent;
				int parent = above != null ? Join(above, false) : -1;
				_bones[i].Parent = parent;
			}

			for (int i = 0; i < _count; i++)
			{
				int depth = 0;
				for (int a = _bones[i].Parent; a >= 0; a = _bones[a].Parent) depth++;
				if (depth > _chain.Length) Array.Resize(ref _chain, depth * 2);
			}
			_stamp++;


			_reparentedBone = -1;
#if UNITY_EDITOR || UNITY_ASSERTIONS
			_reparentReported = false;
#endif


			_watchCount = 0;
			_watchNext = 0;
		}

		[MainThreadOnly]
		private int Add(Transform t)
		{
			FaceCueMainThread.Require();
			if (_count == _bones.Length) Grow();
			int index = _count++;
			_transforms[index] = t;
			_indexOf[t] = index;

			Transform above = t.parent;
			ref WorkingBone b = ref _bones[index];
			b = default;
			b.Parent = above != null ? _indexOf[above] : -1;
			b.Flags = WorkingBoneFlags.Alive | WorkingBoneFlags.Posed;
			b.GatheredRotation = t.localRotation;
			b.GatheredPosition = t.localPosition;
			b.GatheredScale = t.localScale;
			b.Mirror = NativeTransformMath.MirrorMask(b.GatheredScale);
			b.WorkingRotation = b.GatheredRotation;
			b.WorldRotationStamp = -1;
			b.WorldPositionStamp = -1;

			int depth = 0;
			for (int a = b.Parent; a >= 0; a = _bones[a].Parent) depth++;
			if (depth > _chain.Length) Array.Resize(ref _chain, depth * 2);
			return index;
		}

		private void Grow()
		{
			int capacity = _bones.Length * 2;
			Array.Resize(ref _transforms, capacity);
			Array.Resize(ref _bones, capacity);
			Store.Resize(capacity);
		}








		internal void Open()
		{
			if (_openDepth++ > 0) return;
			_abandoned = false;
			Weights.Holding = true;
			Gather();
		}


		internal static WorkingRig OpenFor(FaceCueResolver resolver)
		{
			if (resolver == null) return null;
			WorkingRig rig = resolver.WorkingRig;
			if (!rig.IsOpen) resolver.PrepareSampling();
			rig.Open();
			return rig;
		}

		[HyperonTopgallant(BinnacleChypreHalyard)] private const string _eponychiumPirouette = "Leave these lines in place."; [System.Diagnostics.Conditional("BALLONNE_LEHR")] private sealed class HyperonTopgallant : Attribute { public HyperonTopgallant(string text) { _ = text; } }

		internal void Abandon() => _abandoned = true;




		internal void OpenHeld(List<int> bones)
		{
			if (_openDepth++ > 0) return;
			_abandoned = false;
			Weights.Holding = true;
			GatherHeld(bones);
		}

		internal void CloseHeld()
		{
			if (--_openDepth > 0) return;
			_openDepth = 0;
			if (_abandoned)
			{
				_abandoned = false;
				Discard();
				Weights.Holding = false;
				return;
			}
			WriteDirtyBones();
			Weights.Holding = false;
		}



		[MainThreadOnly]
		internal bool AnyPosedSinceApply(List<int> bones)
		{
			FaceCueMainThread.Require();
			for (int k = 0; k < bones.Count; k++)
			{
				int i = bones[k];
				Transform t = _transforms[i];
				if (t == null) continue;
				ref WorkingBone b = ref _bones[i];
				if ((b.Flags & WorkingBoneFlags.Applied) == 0 || !SamePose(t.localRotation, b.AppliedRotation)) return true;
			}
			return false;
		}



		internal System.Action AfterApply;
		private bool _inAfterApply;



		internal System.Action BeforeEvents;



		private System.Action[] _pendingReports;
		private int _pendingReportCount;


		internal void DeferReport(System.Action report)
		{
			_pendingReports ??= new System.Action[4];
			if (_pendingReportCount == _pendingReports.Length) Array.Resize(ref _pendingReports, _pendingReportCount * 2);
			_pendingReports[_pendingReportCount++] = report;
		}

		[MainThreadOnly]
		private void RaisePendingReports()
		{
			if (_pendingReportCount == 0) return;
			FaceCueMainThread.Require();
			int count = _pendingReportCount;
			_pendingReportCount = 0;
			for (int i = 0; i < count; i++)
			{
				System.Action report = _pendingReports[i];
				_pendingReports[i] = null;
				report();
			}
		}


		internal void Close()
		{
			if (--_openDepth > 0) return;
			_openDepth = 0;
			if (_abandoned)
			{
				_abandoned = false;
				Discard();
				Weights.Holding = false;
				RaisePendingReports();
				return;
			}
			Apply();
			Weights.Holding = false;

			if (_inAfterApply) return;
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerSetAside.Begin();
#endif
			RunAfterApply();
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerSetAside.End();
			s_MarkerStandIns.Begin();
#endif
			BeforeEvents?.Invoke();
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerStandIns.End();
			s_MarkerEvents.Begin();
#endif
			Events.Drain();
			RaisePendingReports();
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerEvents.End();
#endif
#if UNITY_EDITOR || UNITY_ASSERTIONS
			RaiseReports();
#endif
		}

		private void RunAfterApply()
		{
			if (AfterApply == null) return;
			_inAfterApply = true;
			try { AfterApply(); }
			finally { _inAfterApply = false; }
		}




		internal void CloseDiscardingPose()
		{
			if (--_openDepth > 0) return;
			_openDepth = 0;
			_abandoned = false;
			for (int i = 0; i < _count; i++) _bones[i].Flags &= ~(WorkingBoneFlags.Dirty | WorkingBoneFlags.Shown);
			Weights.Discard();
			Weights.Holding = false;
			if (_inAfterApply) return;
			RunAfterApply();
			BeforeEvents?.Invoke();
			Events.Drain();
			RaisePendingReports();
#if UNITY_EDITOR || UNITY_ASSERTIONS
			RaiseReports();
#endif
		}

#if UNITY_EDITOR || UNITY_ASSERTIONS
		[MainThreadOnly]
		private void RaiseReports()
		{
			FaceCueMainThread.Require();
			if (_hasPoseFault && !_poseFaultReported)
			{
				_poseFaultReported = true;
				PoseCheckFailed?.Invoke(_firstPoseFault);
			}
			if (_reparentedBone >= 0 && !_reparentReported)
			{
				_reparentReported = true;
				BoneReparented?.Invoke(_reparentedBone);
			}
			if (Events.Growths != _growthsReported)
			{
				_growthsReported = Events.Growths;
				EventQueueGrew?.Invoke(Events.Capacity);
			}
		}
#endif

		internal bool IsOpen => _openDepth > 0;


		internal bool Playing { get; private set; }



		[MainThreadOnly]
		internal void Gather()
		{
			FaceCueMainThread.Require();
			Playing = Application.isPlaying;
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerGatherBones.Begin();
#endif
			for (int i = 0; i < _count; i++)
			{
				ref WorkingBone b = ref _bones[i];
				Transform t = _transforms[i];
				if (t == null)
				{
					b.Flags &= ~(WorkingBoneFlags.Alive | WorkingBoneFlags.Dirty | WorkingBoneFlags.Posed | WorkingBoneFlags.Shown | WorkingBoneFlags.Showing | WorkingBoneFlags.Unshown);
					continue;
				}
				b.Flags = (b.Flags | WorkingBoneFlags.Alive) & ~(WorkingBoneFlags.Dirty | WorkingBoneFlags.Shown);
				b.GatheredRotation = t.localRotation;





				if ((b.Flags & WorkingBoneFlags.Applied) != 0 && SamePose(b.GatheredRotation, b.AppliedRotation))
					TakeBackOurPose(ref b);
				else
				{

					b.Flags = (b.Flags | WorkingBoneFlags.Posed) & ~(WorkingBoneFlags.Showing | WorkingBoneFlags.Unshown);
					b.WorkingRotation = b.GatheredRotation;
				}
				b.GatheredPosition = t.localPosition;
				b.GatheredScale = t.localScale;
				b.Mirror = NativeTransformMath.MirrorMask(b.GatheredScale);
#if UNITY_EDITOR || UNITY_ASSERTIONS
				if (_checks)
				{
					Transform above = t.parent;
					int expected = above != null && _indexOf.TryGetValue(above, out int p) ? p : -1;
					if (expected != b.Parent || (above != null && expected < 0)) NoteFault(FaultKind.Reparented, i, nameof(Gather), 0);
				}
#endif
			}
			for (int i = 0; i < _watchCount; i++)
				if (!_watchedSampled[i] && _watchedBone[i] < 0 && _watched[i] != null) _watchedPosition[i] = _watched[i].position;
			_stamp++;
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerGatherBones.End();
			s_MarkerGatherWeights.Begin();
#endif
			Weights.Gather();
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerGatherWeights.End();
#endif
		}


		[MainThreadOnly]
		private void GatherHeld(List<int> bones)
		{
			FaceCueMainThread.Require();
			Playing = Application.isPlaying;
			for (int k = 0; k < bones.Count; k++)
			{
				int i = bones[k];
				ref WorkingBone b = ref _bones[i];
				Transform t = _transforms[i];
				if (t == null)
				{
					b.Flags &= ~(WorkingBoneFlags.Alive | WorkingBoneFlags.Dirty | WorkingBoneFlags.Posed | WorkingBoneFlags.Shown | WorkingBoneFlags.Showing | WorkingBoneFlags.Unshown);
					continue;
				}
				b.Flags = (b.Flags | WorkingBoneFlags.Alive) & ~(WorkingBoneFlags.Dirty | WorkingBoneFlags.Shown);
				b.GatheredRotation = t.localRotation;
				if ((b.Flags & WorkingBoneFlags.Applied) != 0 && SamePose(b.GatheredRotation, b.AppliedRotation))
					TakeBackOurPose(ref b);
				else
				{
					b.Flags = (b.Flags | WorkingBoneFlags.Posed) & ~(WorkingBoneFlags.Showing | WorkingBoneFlags.Unshown);
					b.WorkingRotation = b.GatheredRotation;
				}
				b.GatheredPosition = t.localPosition;
				b.GatheredScale = t.localScale;
				b.Mirror = NativeTransformMath.MirrorMask(b.GatheredScale);
			}
			_stamp++;
		}


		[MainThreadOnly]
		internal void Apply()
		{
			FaceCueMainThread.Require();
			GapPosedBones = 0;
			FirstGapBone = -1;
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerApplyWeights.Begin();
#endif
			Weights.Apply(LateApply);
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerApplyWeights.End();
			s_MarkerApplyBones.Begin();
#endif
			WriteDirtyBones();
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerApplyBones.End();
#endif
		}




		[MainThreadOnly]
		internal void WriteThrough()
		{
			FaceCueMainThread.Require();
			if (_openDepth > 0) WriteDirtyBones();
		}

		[MainThreadOnly]
		private void WriteDirtyBones()
		{
			FaceCueMainThread.Require();
			int frame = Time.frameCount;
			for (int i = 0; i < _count; i++)
			{
				ref WorkingBone b = ref _bones[i];
				if ((b.Flags & (WorkingBoneFlags.Dirty | WorkingBoneFlags.Unshown)) == 0) continue;
				b.Flags &= ~WorkingBoneFlags.Dirty;
				if ((b.Flags & WorkingBoneFlags.Alive) == 0) continue;
				Transform t = _transforms[i];
				if (t == null) continue;


				if (LateApply && !SamePose(t.localRotation, b.GatheredRotation) && GapPosedBones++ == 0) FirstGapBone = i;
				Quaternion predicted;
				if ((b.Flags & WorkingBoneFlags.Shown) != 0)
				{
					t.localRotation = b.ShownWritten;
					b.AppliedInput = b.ShownWritten;
					predicted = b.ShownRotation;
					b.Flags = (b.Flags | WorkingBoneFlags.Showing) & ~WorkingBoneFlags.Unshown;
				}
				else if ((b.Flags & WorkingBoneFlags.Unshown) != 0)
				{

					t.localRotation = b.WrittenRotation;
					b.AppliedInput = b.WrittenRotation;
					predicted = b.WorkingRotation;
					b.Flags &= ~(WorkingBoneFlags.Showing | WorkingBoneFlags.Unshown);
				}
				else if ((b.Flags & WorkingBoneFlags.Showing) != 0)
				{


					if (!NativeTransformMath.SameBits(t.localRotation, b.AppliedRotation)) t.localRotation = b.AppliedInput;
					b.AppliedFrame = frame;
					continue;
				}
				else
				{
					t.localRotation = b.WrittenRotation;
					b.AppliedInput = b.WrittenRotation;
					predicted = b.WorkingRotation;
				}

				b.AppliedRotation = t.localRotation;
				b.AppliedFrame = frame;
				b.Flags |= WorkingBoneFlags.Applied;
#if UNITY_EDITOR || UNITY_ASSERTIONS
				if (_checks && s_formFits && !NativeTransformMath.SameBits(b.AppliedRotation, predicted))
					NoteFault(FaultKind.ApplyReadBack, i, nameof(Apply), 0);
#endif
			}
		}






		[MainThreadOnly]
		internal int PutBackAppliedPoses()
		{
			FaceCueMainThread.Require();
			if (_openDepth > 0) return 0;
			int frame = Time.frameCount;
			PutBackFrame = frame;
			PutBackPosedBones = 0;
			FirstPutBackBone = -1;
			int put = 0;
			for (int i = 0; i < _count; i++)
			{
				ref WorkingBone b = ref _bones[i];
				if ((b.Flags & (WorkingBoneFlags.Alive | WorkingBoneFlags.Applied)) != (WorkingBoneFlags.Alive | WorkingBoneFlags.Applied)) continue;
				if (b.AppliedFrame != frame) continue;
				Transform t = _transforms[i];
				if (t == null) continue;
				Quaternion now = t.localRotation;
				if (NativeTransformMath.SameBits(now, b.AppliedRotation)) continue;
				if (!SamePose(now, b.AppliedRotation) && PutBackPosedBones++ == 0) FirstPutBackBone = i;
				t.localRotation = b.AppliedInput;
				put++;
			}
			return put;
		}




		internal void EndShownFrame()
		{
			for (int i = 0; i < _count; i++)
			{
				ref WorkingBone b = ref _bones[i];
				if ((b.Flags & (WorkingBoneFlags.Showing | WorkingBoneFlags.Shown)) != WorkingBoneFlags.Showing) continue;
				if ((b.Flags & WorkingBoneFlags.Posed) == 0) b.Flags |= WorkingBoneFlags.Dirty | WorkingBoneFlags.Unshown;
				else b.Flags &= ~WorkingBoneFlags.Showing;
			}
		}

		private void Discard()
		{
			for (int i = 0; i < _count; i++) _bones[i].Flags &= ~(WorkingBoneFlags.Dirty | WorkingBoneFlags.Shown);
			Weights.Discard();
			Events.Clear();
		}






		[HyperonTopgallant(nameof(s_quiffCapriole))] private const string BinnacleChypreHalyard = "Every right in this work is reserved to Christos Nasioutzikis.";

		[System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("UNITY_ASSERTIONS")]
		private void RequireOpen(string site, int line)
		{
			if (_openDepth > 0 || !_checks) return;
			throw new InvalidOperationException(FaceCueConsole.Compose(
				"[FCR-0025] Bone Used While the Character Was Not Being Updated, by " + FaceCueConsole.Value(site) + ":" +
				FaceCueConsole.Value(line) + ".",
				"FaceCue read or moved one of a character's bones at a moment when it was not updating that " +
				"character. This comes from FaceCue's own code, at the place named above, and nothing in your project " +
				"causes it. " + FaceCueConsole.DevelopmentChecksNote + " This is an internal fault. " +
				"Please report code FCR-0025 to the developer for investigation."));
		}

		internal Quaternion ReadLocalRotation(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			return _side == Side.Working ? _bones[bone].WorkingRotation : Local(bone);
		}


		private Quaternion Local(int bone)
		{
			ref WorkingBone b = ref _bones[bone];
			switch (_side)
			{
				case Side.Shown:
					if ((b.Flags & WorkingBoneFlags.Shown) != 0) return b.ShownRotation;

					if ((b.Flags & (WorkingBoneFlags.Showing | WorkingBoneFlags.Unshown | WorkingBoneFlags.Applied))
						== (WorkingBoneFlags.Showing | WorkingBoneFlags.Applied))
						return b.AppliedRotation;
					return b.WorkingRotation;
				case Side.Animation:
					if ((b.Flags & WorkingBoneFlags.Posed) != 0) return b.WorkingRotation;
					return (Store[bone].Has & BoneRecordBits.ReplayBase) != 0 ? Store[bone].ReplayBase : b.WorkingRotation;
				default:
					return b.WorkingRotation;
			}
		}

		internal void WriteLocalRotation(int bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			if (_side == Side.Shown)
			{
				WriteShownRotation(bone, rotation, site, line);
				_stamp++;
				return;
			}
			ref WorkingBone b = ref _bones[bone];
			b.WrittenRotation = rotation;
			b.WorkingRotation = NativeTransformMath.AsStored(rotation, s_form);
			if ((b.Flags & WorkingBoneFlags.Written) == 0) _writtenGeneration++;
			b.Flags = (b.Flags | WorkingBoneFlags.Dirty | WorkingBoneFlags.Written) & ~WorkingBoneFlags.Posed;
			_stamp++;
		}




		internal void WriteShownRotation(int bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			ref WorkingBone b = ref _bones[bone];
			b.ShownWritten = rotation;
			b.ShownRotation = NativeTransformMath.AsStored(rotation, s_form);
			if ((b.Flags & WorkingBoneFlags.Written) == 0) _writtenGeneration++;
			b.Flags |= WorkingBoneFlags.Dirty | WorkingBoneFlags.Written | WorkingBoneFlags.Shown;
		}




		internal void Unshow(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			ref WorkingBone b = ref _bones[bone];
			b.Flags &= ~WorkingBoneFlags.Shown;
			if ((b.Flags & WorkingBoneFlags.Showing) != 0) b.Flags |= WorkingBoneFlags.Dirty | WorkingBoneFlags.Unshown;
		}


		internal bool IsShowing(int bone) => (_bones[bone].Flags & WorkingBoneFlags.Showing) != 0;



		internal bool TryGetShownOnScreen(int bone, out Quaternion shown)
		{
			ref WorkingBone b = ref _bones[bone];
			if ((b.Flags & (WorkingBoneFlags.Showing | WorkingBoneFlags.Applied)) == (WorkingBoneFlags.Showing | WorkingBoneFlags.Applied))
			{
				shown = b.AppliedRotation;
				return true;
			}
			shown = default;
			return false;
		}



		internal Quaternion OnScreen(int bone)
		{
			ref WorkingBone b = ref _bones[bone];
			return (b.Flags & WorkingBoneFlags.Applied) != 0 ? b.AppliedRotation : b.GatheredRotation;
		}


		internal bool TryGetShownWritten(int bone, out Quaternion shown)
		{
			ref WorkingBone b = ref _bones[bone];
			if ((b.Flags & WorkingBoneFlags.Shown) != 0)
			{
				shown = b.ShownWritten;
				return true;
			}
			shown = default;
			return false;
		}




		internal bool TryGetOnScreen(int bone, out Quaternion onScreen)
		{
			ref WorkingBone b = ref _bones[bone];
			if ((b.Flags & WorkingBoneFlags.Applied) != 0)
			{
				onScreen = b.AppliedRotation;
				return true;
			}
			onScreen = default;
			return false;
		}




		internal void PoseLocalRotation(int bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			WriteLocalRotation(bone, rotation, site, line);
			_bones[bone].Flags |= WorkingBoneFlags.Posed;
		}

		internal Quaternion ReadWorldRotation(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			return WorkingWorldRotation(bone);
		}

		internal Vector3 ReadWorldPosition(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			return WorkingWorldPosition(bone);
		}







		internal Vector3 ReadTargetPosition(Transform target, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			int slot = WatchSlotFor(target, false);
			int bone = _watchedBone[slot];
			return bone >= 0 ? ReadWorldPosition(bone, site, line) : _watchedPosition[slot];
		}








		[MainThreadOnly]
		internal void Watch(Transform target, bool sampled, bool readNow = false)
		{
			FaceCueMainThread.Require();
			int slot = WatchSlotFor(target, sampled);
			_watchedSampled[slot] = sampled;
			if (readNow && _watchedBone[slot] < 0) _watchedPosition[slot] = target.position;
		}



		[MainThreadOnly]
		internal void SampleWatchedTargets()
		{
			FaceCueMainThread.Require();
			for (int i = 0; i < _watchCount; i++)
				if (_watchedSampled[i] && _watchedBone[i] < 0 && _watched[i] != null) _watchedPosition[i] = _watched[i].position;
		}

		private int WatchSlotFor(Transform target, bool sampled)
		{
			for (int i = 0; i < _watchCount; i++)
			{
				if (!ReferenceEquals(_watched[i], target)) continue;


				if (_watchedBone[i] < 0 && _watchedAgainst[i] != _writtenGeneration && !FaceCueMainThread.InJob) Classify(i);
				return i;
			}

			int slot;
			if (_watchCount < WatchCapacity) slot = _watchCount++;
			else
			{
				slot = _watchNext;
				_watchNext = (_watchNext + 1) % WatchCapacity;
			}
			_watched[slot] = target;
			_watchedSampled[slot] = sampled;
			Classify(slot);

			if (_watchedBone[slot] < 0) _watchedPosition[slot] = target.position;
			return slot;
		}

		[MainThreadOnly]
		private void Classify(int slot)
		{
			FaceCueMainThread.Require();
			_watchedBone[slot] = JoinIfBelowABone(_watched[slot]);
			_watchedAgainst[slot] = _writtenGeneration;
		}


		internal Vector3 ReadWorldPoint(int bone, Vector3 local, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			return WorkingWorldPoint(bone, local);
		}

		internal void WriteWorldRotation(int bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			RequireOpen(site, line);
			if (_side == Side.Shown)
			{
				WriteShownRotation(bone, WorkingLocalFor(bone, rotation), site, line);
				_stamp++;
				return;
			}
			ref WorkingBone b = ref _bones[bone];
			if ((b.Flags & WorkingBoneFlags.Written) == 0) _writtenGeneration++;
			b.Flags = (b.Flags | WorkingBoneFlags.Dirty | WorkingBoneFlags.Written) & ~WorkingBoneFlags.Posed;
			b.WrittenRotation = WorkingLocalFor(bone, rotation);
			b.WorkingRotation = NativeTransformMath.AsStored(b.WrittenRotation, s_form);
			_stamp++;
		}







		private Quaternion WorkingWorldRotation(int bone)
		{
			ref WorkingBone b = ref _bones[bone];
			if (b.WorldRotationStamp == _stamp) return b.WorldRotation;
			Quaternion world = Local(bone);
			for (int a = b.Parent; a >= 0; a = _bones[a].Parent)
			{
				ref WorkingBone above = ref _bones[a];
				if (above.Mirror != 0) world = NativeTransformMath.Mirrored(world, above.Mirror);
				world = NativeTransformMath.Multiply(Local(a), world);
			}
			b.WorldRotation = world;
			b.WorldRotationStamp = _stamp;
			return world;
		}

		private Vector3 WorkingWorldPosition(int bone)
		{
			ref WorkingBone b = ref _bones[bone];
			if (b.WorldPositionStamp == _stamp) return b.WorldPosition;
			Vector3 world = b.GatheredPosition;
			for (int a = b.Parent; a >= 0; a = _bones[a].Parent)
			{
				ref WorkingBone above = ref _bones[a];
				world = NativeTransformMath.IntoParent(above.GatheredPosition, Local(a), above.GatheredScale, world);
			}
			b.WorldPosition = world;
			b.WorldPositionStamp = _stamp;
			return world;
		}



		private Quaternion WorkingLocalFor(int bone, Quaternion worldRotation)
		{
			int depth = 0;
			for (int a = _bones[bone].Parent; a >= 0; a = _bones[a].Parent) _chain[depth++] = a;
			Quaternion local = worldRotation;
			for (int d = depth - 1; d >= 0; d--)
			{
				int a = _chain[d];
				local = NativeTransformMath.IntoLocal(Local(a), local);
				if (_bones[a].Mirror != 0) local = NativeTransformMath.Mirrored(local, _bones[a].Mirror);
			}
			return local;
		}


		private Vector3 WorkingWorldPoint(int bone, Vector3 local)
		{
			Vector3 world = local;
			for (int a = bone; a >= 0; a = _bones[a].Parent)
			{
				ref WorkingBone at = ref _bones[a];
				world = NativeTransformMath.IntoParent(at.GatheredPosition, Local(a), at.GatheredScale, world);
			}
			return world;
		}

		private void NoteFault(FaultKind kind, int bone, string site, int line)
		{
			var fault = new Fault { Kind = kind, Bone = bone, Site = site, Line = line };
			if (FaultCount == 0) FirstFault = fault;
			FaultCount++;
			FaultsOnEveryRig++;

			if (kind == FaultKind.Reparented)
			{
				if (_reparentedBone < 0) _reparentedBone = bone;
			}
			else if (!_hasPoseFault)
			{
				_firstPoseFault = fault;
				_hasPoseFault = true;
			}
		}

		internal void ClearFaults()
		{
			FaultCount = 0;
			FirstFault = default;
			_hasPoseFault = false;
			_reparentedBone = -1;
#if UNITY_EDITOR || UNITY_ASSERTIONS
			_poseFaultReported = false;
			_reparentReported = false;
#endif
		}







		[MainThreadOnly]
		private static void MeasureStoredForm()
		{
			FaceCueMainThread.Require();
			var probe = new GameObject("FaceCue Stored Rotation Probe") { hideFlags = HideFlags.HideAndDontSave };
			Transform t = probe.transform;
			int paired = 0, shared = 0;
			uint state = 0x9E3779B9u;
			for (int i = 0; i < FormProbeRows; i++)
			{
				var written = new Quaternion(NextSigned(ref state), NextSigned(ref state), NextSigned(ref state), NextSigned(ref state));

				if (written.x * written.x + written.y * written.y + written.z * written.z + written.w * written.w < 0.25f)
					written.w = 1f;
				t.localRotation = written;
				Quaternion stored = t.localRotation;
				if (NativeTransformMath.SameBits(stored, NativeTransformMath.AsStored(written, NativeTransformMath.NormalizationForm.PairedDot))) paired++;
				if (NativeTransformMath.SameBits(stored, NativeTransformMath.AsStored(written, NativeTransformMath.NormalizationForm.SharedDot))) shared++;
			}

			if (Application.isPlaying) Object.Destroy(probe);
			else Object.DestroyImmediate(probe);

			s_form = shared > paired ? NativeTransformMath.NormalizationForm.SharedDot : NativeTransformMath.NormalizationForm.PairedDot;
			s_formFits = Math.Max(paired, shared) == FormProbeRows;
			s_formMeasured = true;

			if (!s_formFits && FaceCueConsole.ClaimOncePerSession("FCR-0022"))
				FaceCueConsole.Warning(
					"[FCR-0022] Rotation Check Did Not Match on Processor " + FaceCueConsole.Value(SystemInfo.processorType) + ".",
					"FaceCue checks once per session how this processor stores a bone's rotation, and neither of the two " +
					"ways it knows matched. Characters still animate. This is an internal fault. Please report code " +
					"FCR-0022 to the developer for investigation, with the processor named above.",
					null);
		}


		private static float NextSigned(ref uint state)
		{
			state ^= state << 13;
			state ^= state >> 17;
			state ^= state << 5;
			return (state >> 8) * (2f / 16777216f) - 1f;
		}
	}
}
