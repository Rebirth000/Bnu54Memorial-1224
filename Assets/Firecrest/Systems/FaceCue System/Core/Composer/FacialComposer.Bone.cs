// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	public sealed partial class FaceCueResolver
	{






		private IBoneBlender _boneBlender = new SimpleBoneBlender();






		private Dictionary<int, List<BoneContribution>> _boneContributions =
			new Dictionary<int, List<BoneContribution>>(8);



		private bool TryGetResolveBase(int bone, out Quaternion basePose)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.ResolveBase) != 0)
			{
				basePose = record.ResolveBase;
				return true;
			}
			basePose = default;
			return false;
		}

		private void SetResolveBase(int bone, Quaternion basePose)
		{
			_workingRig.MarkWritten(bone);
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.ResolveBase = basePose;
			record.Has |= BoneRecordBits.ResolveBase;
		}




		private void RetireResolveBases()
		{
			BoneStore store = _workingRig.Store;
			int count = _workingRig.Count;
			if (OnPostResolve == null)
			{
				store.Forget(BoneRecordBits.ResolveBase, count);
				return;
			}
			for (int index = 0; index < count; index++)
			{
				ref BoneRecord record = ref store[index];
				if ((record.Has & BoneRecordBits.ResolveBase) != 0)
					record.Has = (record.Has & ~BoneRecordBits.ResolveBase) | BoneRecordBits.ResolveBaseKept;
			}
		}



		private readonly Pool<List<BoneContribution>> _bonePushListPool =
			new Pool<List<BoneContribution>>(8, () => new List<BoneContribution>(4));








		private bool TryGetLastWritten(int bone, out Quaternion rotation)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.LastWritten) != 0)
			{
				rotation = record.LastWritten;
				return true;
			}
			rotation = default;
			return false;
		}

		private void SetLastWritten(int bone, Quaternion rotation)
		{
			_workingRig.MarkWritten(bone);
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.LastWritten = rotation;
			record.Has |= BoneRecordBits.LastWritten;
		}

		private bool TryGetLastExternalBase(int bone, out Quaternion pose)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.LastExternalBase) != 0)
			{
				pose = record.LastExternalBase;
				return true;
			}
			pose = default;
			return false;
		}

		private void SetLastExternalBase(int bone, Quaternion pose)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.LastExternalBase = pose;
			record.Has |= BoneRecordBits.LastExternalBase;
		}

		/// <summary>
		/// How many bone pushes were dropped for carrying a non-finite or zero rotation.
		/// The first drop logs, every later one only counts.
		/// </summary>
		public int NonFiniteBonePushRejections
		{
			get
			{
				WaitForSolve();
				return _nonFiniteBonePushRejections;
			}
			private set => _nonFiniteBonePushRejections = value;
		}

		private int _nonFiniteBonePushRejections;

		/// <summary>
		/// How many bone pushes arrived with a rotation that was not normalized, and were normalized on
		/// arrival. The first one is reported in the Console, later ones are only counted.
		/// </summary>
		/// <remarks>
		/// The pose still lands correctly. A count that keeps rising means code of your own is building its
		/// rotations without normalizing them, which is worth fixing at the source.
		/// </remarks>
		public int OffUnitBonePushCorrections
		{
			get
			{
				WaitForSolve();
				return _offUnitBonePushCorrections;
			}
			private set => _offUnitBonePushCorrections = value;
		}

		private int _offUnitBonePushCorrections;



		private const float OffUnitNormSqTolerance = 1e-3f;
		private const float DegenerateNormSq = 1e-6f;


		private static bool ConditionPushedRotation(ref Quaternion rotation, out bool corrected)
		{
			corrected = false;
			float normSq = rotation.x * rotation.x + rotation.y * rotation.y
				+ rotation.z * rotation.z + rotation.w * rotation.w;
			if (normSq < DegenerateNormSq) return false;
			if (Mathf.Abs(normSq - 1f) <= OffUnitNormSqTolerance) return true;
			float inv = 1f / Mathf.Sqrt(normSq);
			rotation = new Quaternion(rotation.x * inv, rotation.y * inv, rotation.z * inv, rotation.w * inv);
			corrected = true;
			return true;
		}

		private void NoteOffUnitPush(int bone, int sourceId) => NoteOffUnitPush(_workingRig.TransformOf(bone), sourceId);

		private void NoteOffUnitPush(Transform bone, int sourceId)
		{
			OffUnitBonePushCorrections++;
#if UNITY_EDITOR || UNITY_ASSERTIONS
			if (OffUnitBonePushCorrections == 1) QueueOffUnitPushWarning(bone, sourceId);
#endif
		}

#if UNITY_EDITOR || UNITY_ASSERTIONS

		private void QueueOffUnitPushWarning(Transform bone, int sourceId)
			=> ReportOnMainThread(() => WarnOffUnitPush(bone, sourceId));
#endif

#if UNITY_EDITOR || UNITY_ASSERTIONS

		[MainThreadOnly]
		private void WarnOffUnitPush(Transform bone, int sourceId)
		{
			FaceCueMainThread.Require();
			FaceCueConsole.Warning(
				"Bone Rotation Normalized for " + FaceCueConsole.Value(bone.name) + " on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"A rotation pushed with source " + FaceCueConsole.Value(sourceId) + " was not of unit length, so FaceCue " +
				"normalized it and used it. When that source is your script, normalize the rotation before pushing it. " +
				"Later corrections on this character are counted, not logged.",
				this);
		}
#endif







		private bool _beforeRenderHooked;








		private int _resolveWriteCount;

		private bool TryGetResolveWrite(int bone, out Quaternion rotation)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.ResolveWrite) != 0)
			{
				rotation = record.ResolveWrite;
				return true;
			}
			rotation = default;
			return false;
		}

		private void SetResolveWrite(int bone, Quaternion rotation)
		{
			_workingRig.MarkWritten(bone);
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.ResolveWrite) == 0) _resolveWriteCount++;
			record.ResolveWrite = rotation;
			record.Has |= BoneRecordBits.ResolveWrite;
		}


		private void ClearResolveWrites()
		{
			_workingRig.Store.Forget(BoneRecordBits.ResolveWrite | BoneRecordBits.ResolveDelta | BoneRecordBits.ResolveBaseKept,
				_workingRig.Count);
			_resolveWriteCount = 0;
		}


		private void CollectResolveWrittenBones(List<int> into)
		{
			for (int index = 0, count = _workingRig.Count; index < count; index++)
				if ((_workingRig.Store[index].Has & BoneRecordBits.ResolveWrite) != 0) into.Add(index);
		}










		private bool TryGetResolveDelta(int bone, out Quaternion delta)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.ResolveDelta) != 0)
			{
				delta = record.ResolveDelta;
				return true;
			}
			delta = default;
			return false;
		}

		private void SetResolveDelta(int bone, Quaternion delta)
		{
			_workingRig.MarkWritten(bone);
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.ResolveDelta = delta;
			record.Has |= BoneRecordBits.ResolveDelta;
		}













		private bool TryGetReplayBase(int bone, out Quaternion pose)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.ReplayBase) != 0)
			{
				pose = record.ReplayBase;
				return true;
			}
			pose = default;
			return false;
		}

		private bool TryGetReplayBaseTime(int bone, out float time)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.ReplayBase) != 0)
			{
				time = record.ReplayBaseTime;
				return true;
			}
			time = default;
			return false;
		}

		private bool HasReplayBase(int bone) => (_workingRig.Store[bone].Has & BoneRecordBits.ReplayBase) != 0;


		private void SetReplayBase(int bone, Quaternion pose, float time)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.ReplayBase = pose;
			record.ReplayBaseTime = time;
			record.Has |= BoneRecordBits.ReplayBase;
		}

		private void ForgetBoneValues(int bone, BoneRecordBits values) => _workingRig.Store[bone].Has &= ~values;













		private bool TryGetHeldWrite(int bone, out Quaternion rotation)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.HeldWrite) != 0)
			{
				rotation = record.HeldWrite;
				return true;
			}
			rotation = default;
			return false;
		}

		private void SetHeldWrite(int bone, Quaternion rotation)
		{
			_workingRig.MarkWritten(bone);
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.HeldWrite = rotation;
			record.Has |= BoneRecordBits.HeldWrite;
		}

		private bool TryGetHeldDelta(int bone, out Quaternion delta)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.HeldDelta) != 0)
			{
				delta = record.HeldDelta;
				return true;
			}
			delta = default;
			return false;
		}

		private void SetHeldDelta(int bone, Quaternion delta)
		{
			_workingRig.MarkWritten(bone);
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.HeldDelta = delta;
			record.Has |= BoneRecordBits.HeldDelta;
		}

		internal enum BoneClaimPhase
		{

			Claimed,



			Debouncing,

			Releasing,
		}





		internal struct BoneClaimState
		{
			public BoneClaimPhase Phase;
			public float LastRefreshTime;
			public float LastRefreshOutputTime;
			public float DebounceSeconds;
			public float DebounceDeadline;
			public float ReleaseT0;
			public bool HasFromPose;
			public Quaternion FromPose;


			public bool HasReentry;
			public float ReentryT0;
			public Quaternion ReentryFrom;



			public float ReentrySeconds;
			public bool ReentryFromDelta;
			public Quaternion ReentryHeldDelta;


			public bool ScriptOnly;
		}





		private int _claimCount;

		private bool TryGetClaim(int bone, out BoneClaimState claim)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.Claim) != 0)
			{
				claim = record.Claim;
				return true;
			}
			claim = default;
			return false;
		}

		private bool HasClaim(int bone) => (_workingRig.Store[bone].Has & BoneRecordBits.Claim) != 0;

		private void SetClaim(int bone, BoneClaimState claim)
		{
			_workingRig.MarkWritten(bone);
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.Claim) == 0) _claimCount++;
			record.Claim = claim;
			record.Has |= BoneRecordBits.Claim;
		}

		private void RemoveClaim(int bone)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.Claim) == 0) return;
			record.Has &= ~BoneRecordBits.Claim;
			_claimCount--;
		}

		private void ClearClaims()
		{
			_workingRig.Store.Forget(BoneRecordBits.Claim, _workingRig.Count);
			_claimCount = 0;
		}


		private void CollectClaimedBones(List<int> into)
		{
			for (int index = 0, count = _workingRig.Count; index < count; index++)
				if ((_workingRig.Store[index].Has & BoneRecordBits.Claim) != 0) into.Add(index);
		}













		internal struct BonePushSources
		{
			public bool HasA; public int SourceA; public float TimeA;
			public bool HasB; public int SourceB; public float TimeB;
		}
		private bool TryGetPushSources(int bone, out BonePushSources sources)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.PushSources) != 0)
			{
				sources = record.PushSources;
				return true;
			}
			sources = default;
			return false;
		}

		private void SetPushSources(int bone, BonePushSources sources)
		{
			_workingRig.MarkWritten(bone);
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.PushSources = sources;
			record.Has |= BoneRecordBits.PushSources;
		}

		private void NoteBonePushSource(int bone, int sourceId)
		{
			TryGetPushSources(bone, out var rec);
			float now = _timeProvider.Now;
			if (rec.HasA && rec.SourceA == sourceId) rec.TimeA = now;
			else if (rec.HasB && rec.SourceB == sourceId) rec.TimeB = now;
			else if (!rec.HasA) { rec.HasA = true; rec.SourceA = sourceId; rec.TimeA = now; }
			else if (!rec.HasB) { rec.HasB = true; rec.SourceB = sourceId; rec.TimeB = now; }
			else if (rec.TimeA <= rec.TimeB) { rec.SourceA = sourceId; rec.TimeA = now; }
			else { rec.SourceB = sourceId; rec.TimeB = now; }
			SetPushSources(bone, rec);
		}




















		internal bool BoneHasCompetingContributor(Transform bone, int sourceId, float windowSeconds)
		{
			if (!BoneHandedIn(bone)) return false;
			int index = _workingRig.IndexOf(bone);
			return index >= 0 && BoneHasCompetingContributor(index, sourceId, windowSeconds);
		}



		internal bool BoneHasCompetingContributor(int bone, int sourceId, float windowSeconds)
		{
			if (!BoneThere(bone)) return false;
			if (!TryGetPushSources(bone, out var rec)) return false;
			float cutoff = _timeProvider.Now - windowSeconds;
			if (rec.HasA && rec.SourceA != sourceId && rec.TimeA >= cutoff) return true;
			if (rec.HasB && rec.SourceB != sourceId && rec.TimeB >= cutoff) return true;
			return false;
		}



		internal struct SmoothedBaseState
		{
			public Quaternion Value;
			public float LastTime;




			public Quaternion Frozen;
			public float ReentryStart;
			public float ReentryUntil;
		}
		private bool TryGetSmoothedBase(int bone, out SmoothedBaseState state)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.SmoothedBase) != 0)
			{
				state = record.SmoothedBase;
				return true;
			}
			state = default;
			return false;
		}

		private void SetSmoothedBase(int bone, SmoothedBaseState state)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			record.SmoothedBase = state;
			record.Has |= BoneRecordBits.SmoothedBase;
		}












		internal struct DisplayDeltaPair
		{
			public Quaternion Older;
			public Quaternion Newer;


			public bool HasOlder;




			public bool OlderOutright;
			public bool NewerOutright;
			public Quaternion OlderPose;
			public Quaternion NewerPose;
		}


		private int _displayPairCount;
		private int _displayBlendCount;
		private int _resolvedOutrightCount;

		private bool HasBoneValue(int bone, BoneRecordBits value) => (_workingRig.Store[bone].Has & value) != 0;


		private bool MarkBone(int bone, BoneRecordBits mark)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & mark) != 0) return false;
			record.Has |= mark;
			return true;
		}


		private bool UnmarkBone(int bone, BoneRecordBits mark)
		{
			if ((_workingRig.Store[bone].Has & mark) == 0) return false;
			_workingRig.Store[bone].Has &= ~mark;
			return true;
		}

		private bool TryGetDisplayPair(int bone, out DisplayDeltaPair pair)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.DisplayPair) != 0)
			{
				pair = record.DisplayPair;
				return true;
			}
			pair = default;
			return false;
		}

		private void SetDisplayPair(int bone, DisplayDeltaPair pair)
		{
			ref BoneRecord record = ref _workingRig.Store[bone];
			if ((record.Has & BoneRecordBits.DisplayPair) == 0) _displayPairCount++;
			record.DisplayPair = pair;
			record.Has |= BoneRecordBits.DisplayPair;
		}

		private void RemoveDisplayPair(int bone)
		{
			if (UnmarkBone(bone, BoneRecordBits.DisplayPair)) _displayPairCount--;
		}

		private void ClearDisplayPairs()
		{
			if (_displayPairCount == 0) return;
			_workingRig.Store.Forget(BoneRecordBits.DisplayPair, _workingRig.Count);
			_displayPairCount = 0;
		}



		private void AddResolvedOutright(int bone)
		{
			if (MarkBone(bone, BoneRecordBits.ResolvedOutright)) _resolvedOutrightCount++;
		}

		private void RemoveResolvedOutright(int bone)
		{
			if (UnmarkBone(bone, BoneRecordBits.ResolvedOutright)) _resolvedOutrightCount--;
		}

		private void ClearResolvedOutright()
		{
			if (_resolvedOutrightCount == 0) return;
			_workingRig.Store.Forget(BoneRecordBits.ResolvedOutright, _workingRig.Count);
			_resolvedOutrightCount = 0;
		}













		private void AddDisplayBlend(int bone)
		{
			if (MarkBone(bone, BoneRecordBits.DisplayBlend)) _displayBlendCount++;
		}

		private void RemoveDisplayBlend(int bone)
		{
			if (UnmarkBone(bone, BoneRecordBits.DisplayBlend)) _displayBlendCount--;
		}

		private void ClearDisplayBlend()
		{
			if (_displayBlendCount == 0) return;
			_workingRig.Store.Forget(BoneRecordBits.DisplayBlend, _workingRig.Count);
			_displayBlendCount = 0;
		}

		private bool _displayBlendActive;
		private float _displayBlendAlpha;






		internal int DisplayPairMismatches { get; private set; }




		[Tooltip("Keeps a bone written by FaceCue asserted every rendered frame until its driver releases it, then eases it back to the animation.\n\nAnimations often write a bone only every few frames. Without the hold, the pose flickers between FaceCue's write and the animation at that cadence whenever gaze or motion is active.\n\nTurn it off only to compare against the raw per-frame behaviour.")]
		[SerializeField] private bool _boneHoldLifetime = true;

		[Tooltip("How long a released bone takes to ease back to the animation, in seconds.\n\nWhen gaze or motion lets go of a bone, the pose glides to the animation over this window instead of snapping.\n\nShorter feels more responsive, longer hides sparse animation steps during the return.")]
		[SerializeField] private float _handbackSeconds = 0.15f;

		[Tooltip("Safety timeout for a held bone whose driver stopped writing without releasing it, in seconds.\n\nNormally a driver lets go of its bones itself and this never comes into play. It is here so an interrupted driver can never own a bone forever.\n\nKeep it above Release Debounce plus Handback Time. The inspector clamps it there.")]
		[SerializeField] private float _claimTtlSeconds = 2f;

		[Tooltip("Counts the safety timeout on the face's own output clock, which stops while the simulation is not writing the face.\n\nA character that is paused or running at a very low rate keeps its held pose through the gap instead of letting go partway through it. A frozen character shows its body's own pose and keeps its hold for when it thaws.\n\nOff counts the timeout in real time, so a long enough gap hands the bone back to the animation.")]
		[SerializeField] private bool _claimTtlOnOutputClock = true;

		[Tooltip("Smooths the animation pose FaceCue composes its motion on top of.\n\nAnimations that write a bone only every few frames make the underlying pose step at that cadence, and held motion steps with it. Smoothing glides the composed base between those writes.\n\nTurn it off only to compare against the unsmoothed behaviour.")]
		[SerializeField] private bool _baseSmoothing = true;

		[Tooltip("How quickly the smoothing follows the animation underneath, in seconds.\n\nShorter follows the animation more tightly. Longer smooths harder but lags behind fast motion.")]
		[SerializeField] private float _baseSmoothingTau = 0.08f;

		[Tooltip("How big a jump in the animation underneath passes through without smoothing, in degrees.\n\nTeleports, camera cuts, and genuinely fast animation must land instantly, not smear across the smoothing window.")]
		[SerializeField] private float _baseSmoothingSnapDeg = 10f;

		[Tooltip("Blends the animation's own motion back in gradually after FaceCue lets go of a bone.\n\nWhile gaze or motion holds a bone, the animation underneath is overridden. When the hold ends, whatever motion the animation is making at that moment resumes at once, which can read as a small lurch. With this on, that motion is eased back in over the window below.\n\nOff lets the animation resume immediately.")]
		[SerializeField] private bool _handbackSmoothing = false;

		[Tooltip("How long the blend back to the animation lasts after a hand back, in seconds.\n\nThe animation's motion starts from a standstill and reaches its own pace by the end of the window. Longer makes the return gentler. Shorter returns control to the animation sooner.")]
		[SerializeField] private float _handbackSmoothingSeconds = 0.6f;




		[Tooltip("Eases a bone FaceCue lets go of back to the pose it had before FaceCue moved it, when no animation poses that bone.\n\nOff, the bone stays wherever FaceCue last left it.")]
		[SerializeField] private bool _returnReleasedBonesToRest = true;






		internal bool ReturnReleasedBonesToRest
		{
			get => _returnReleasedBonesToRest;
			set => _returnReleasedBonesToRest = value;
		}





		internal bool BoneHoldLifetime
		{
			get => _boneHoldLifetime;
			set => _boneHoldLifetime = value;
		}


		internal float HandbackSeconds
		{
			get => _handbackSeconds;
			set => _handbackSeconds = Mathf.Max(0.01f, value);
		}


		internal float ClaimTtlSeconds
		{
			get => _claimTtlSeconds;
			set => _claimTtlSeconds = Mathf.Max(0.05f, value);
		}


		internal bool BaseSmoothing
		{
			get => _baseSmoothing;
			set => _baseSmoothing = value;
		}


		internal float BaseSmoothingTau
		{
			get => _baseSmoothingTau;
			set => _baseSmoothingTau = Mathf.Max(0.005f, value);
		}


		internal float BaseSmoothingSnapDeg
		{
			get => _baseSmoothingSnapDeg;
			set => _baseSmoothingSnapDeg = Mathf.Max(0f, value);
		}








		internal bool HoldSystemSuppressed { get; set; }







		internal bool HoldLiveForHarness { get; set; }


		internal bool ReleaseIgnoresForeignPoseForHarness { get; set; }

		private bool HoldLifetimeActive
			=> _boneHoldLifetime && (ApplicationPlaying || HoldLiveForHarness) && !HoldSystemSuppressed;



		private bool ApplicationPlaying => _workingRig.IsOpen ? _workingRig.Playing : ApplicationPlayingNow();

		[MainThreadOnly]
		private static bool ApplicationPlayingNow()
		{
			FaceCueMainThread.Require();
			return Application.isPlaying;
		}



		private bool BaseSmoothingActive
			=> _baseSmoothing && HoldLifetimeActive;

		private void OnValidate()
		{
			_handbackSeconds = Mathf.Max(0.01f, _handbackSeconds);
			_baseSmoothingTau = Mathf.Max(0.005f, _baseSmoothingTau);
			_baseSmoothingSnapDeg = Mathf.Max(0f, _baseSmoothingSnapDeg);
			_handbackSmoothingSeconds = Mathf.Max(0f, _handbackSmoothingSeconds);




			float debounce = 0f;
			var eyes = GetComponent<EyesDriver>();
			if (eyes != null) debounce = eyes.ClaimReleaseDebounceSeconds;
			_claimTtlSeconds = Mathf.Max(_claimTtlSeconds, debounce + _handbackSeconds + 0.1f);
		}







		private void RefreshClaim(int bone, bool blendFromScreen = true, bool scriptOnly = false)
		{
			TryGetClaim(bone, out var claim);
			claim.ScriptOnly = scriptOnly;
			if (blendFromScreen && claim.Phase == BoneClaimPhase.Releasing
				&& !(claim.HasReentry && _timeProvider.Now - claim.ReentryT0 < ReentryWindow(claim)))
			{
				claim.HasReentry = true;
				claim.ReentryT0 = _timeProvider.Now;
				claim.ReentryFrom = OnScreenBonePose(bone);
				claim.ReentrySeconds = 0f;
				claim.ReentryFromDelta = false;
			}
			claim.Phase = BoneClaimPhase.Claimed;
			claim.LastRefreshTime = _timeProvider.Now;
			claim.LastRefreshOutputTime = _outputClockTime;
			claim.HasFromPose = false;
			SetClaim(bone, claim);
		}




		private float _outputClockTime;






		internal float OutputClockTime => _outputClockTime;


		internal bool ClaimTtlOnOutputClock
		{
			get => _claimTtlOnOutputClock;
			set => _claimTtlOnOutputClock = value;
		}


		private float ClaimAge(in BoneClaimState claim, float now)
			=> _claimTtlOnOutputClock
				? _outputClockTime - claim.LastRefreshOutputTime
				: now - claim.LastRefreshTime;



		private const float ScriptClaimHoldSeconds = 0.1f;


		private float ClaimTimeout(in BoneClaimState claim)
			=> claim.ScriptOnly ? ScriptClaimHoldSeconds : _claimTtlSeconds;










		internal void ReleaseBoneClaimDebounced(Transform bone, float debounceSeconds)
		{
			if (!BoneHandedIn(bone)) return;
			int index = _workingRig.IndexOf(bone);
			if (index >= 0) ReleaseBoneClaimDebounced(index, debounceSeconds);
		}







		internal void ReleaseBoneClaimDebounced(int bone, float debounceSeconds)
		{
			if (!BoneThere(bone)) return;
			if (!TryGetClaim(bone, out var claim)) return;
			if (claim.Phase != BoneClaimPhase.Claimed) return;
			claim.Phase = BoneClaimPhase.Debouncing;
			claim.DebounceSeconds = Mathf.Max(0f, debounceSeconds);
			claim.DebounceDeadline = _timeProvider.Now + claim.DebounceSeconds;
			SetClaim(bone, claim);
		}







		internal void ReleaseBoneClaimImmediate(Transform bone)
		{
			if (!BoneHandedIn(bone)) return;
			int index = _workingRig.IndexOf(bone);
			if (index >= 0) ReleaseBoneClaimImmediate(index);
		}





		internal void ReleaseBoneClaimImmediate(int bone)
		{
			if (!BoneThere(bone)) return;
			if (!TryGetClaim(bone, out var claim)) return;
			if (claim.Phase == BoneClaimPhase.Releasing) return;
			claim.Phase = BoneClaimPhase.Releasing;
			claim.ReleaseT0 = _timeProvider.Now;
			claim.HasFromPose = false;
			SetClaim(bone, claim);
		}












		internal void ReleaseBoneClaimImmediateToPose(Transform bone, Quaternion targetLocal)
		{
			if (!BoneHandedIn(bone)) return;
			int index = _workingRig.IndexOf(bone);
			if (index >= 0) ReleaseBoneClaimImmediateToPose(index, targetLocal);
		}






		internal void ReleaseBoneClaimImmediateToPose(int bone, Quaternion targetLocal)
		{
			if (!BoneThere(bone)) return;
			if (!TryGetClaim(bone, out var claim)) return;
			if (claim.Phase == BoneClaimPhase.Releasing) return;
			SetReplayBase(bone, targetLocal, _timeProvider.Now);


			ForgetBoneValues(bone, BoneRecordBits.SmoothedBase);
			claim.Phase = BoneClaimPhase.Releasing;
			claim.ReleaseT0 = _timeProvider.Now;
			claim.HasFromPose = false;
			SetClaim(bone, claim);
		}







		internal void ReleaseAllClaims()
		{
			_replayKeyScratch.Clear();
			CollectClaimedBones(_replayKeyScratch);
			for (int i = 0; i < _replayKeyScratch.Count; i++)
				ReleaseBoneClaimImmediate(_replayKeyScratch[i]);
		}



		internal void ForgetAppliedPoses()
		{
			WaitForSolve();
			_workingRig.ForgetApplied();
		}






		internal void FlushHoldSystem()
		{
			ClearClaims();
			_workingRig.Store.Forget(BoneRecordBits.HeldWrite | BoneRecordBits.HeldDelta | BoneRecordBits.ReplayBase
				| BoneRecordBits.PushSources | BoneRecordBits.SmoothedBase, _workingRig.Count);
			ClearDisplayPairs();
			ClearResolvedOutright();
			_workingRig.Store.Forget(BoneRecordBits.ExternallyPosed, _workingRig.Count);
			ClearDisplayBlend();
			_displayBlendActive = false;
		}



		internal void ReseedSmoothedBases() => _workingRig.Store.Forget(BoneRecordBits.SmoothedBase, _workingRig.Count);















		internal bool TryGetHoldProbeState(Transform bone,
			out Quaternion held, out bool hasDelta, out Quaternion delta,
			out bool hasBase, out Quaternion baseObs,
			out bool hasSmoothed, out Quaternion smoothedBase)
		{
			held = Quaternion.identity;
			delta = Quaternion.identity;
			baseObs = Quaternion.identity;
			smoothedBase = Quaternion.identity;
			hasDelta = false;
			hasBase = false;
			hasSmoothed = false;
			if (!BoneHandedIn(bone)) return false;
			int index = _workingRig.IndexOf(bone);
			if (index < 0) return false;
			bool hasHeld = TryGetHeldWrite(index, out held);
			hasDelta = TryGetHeldDelta(index, out delta);
			hasBase = TryGetReplayBase(index, out baseObs);
			if (TryGetSmoothedBase(index, out var sb))
			{
				hasSmoothed = true;
				smoothedBase = sb.Value;
			}
			return hasHeld;
		}





		internal int ClaimPhaseForProbe(Transform bone)
		{
			if (!BoneHandedIn(bone)) return -1;
			int index = _workingRig.IndexOf(bone);
			if (index < 0 || !TryGetClaim(index, out var claim)) return -1;
			return (int)claim.Phase;
		}
















		internal bool TryGetHandbackProgress(Transform bone, out float easedT)
		{
			easedT = 0f;
			if (!BoneHandedIn(bone)) return false;
			int index = _workingRig.IndexOf(bone);
			return index >= 0 && TryGetHandbackProgress(index, out easedT);
		}







		internal bool TryGetHandbackProgress(int bone, out float easedT)
		{
			easedT = 0f;
			if (!BoneThere(bone)) return false;
			if (!TryGetClaim(bone, out var claim)) return false;
			if (claim.Phase != BoneClaimPhase.Releasing) return false;

			float t = Mathf.Clamp01((_timeProvider.Now - claim.ReleaseT0) / Mathf.Max(_handbackSeconds, 1e-4f));
			easedT = t * t * (3f - 2f * t);
			return true;
		}
















		internal bool TryGetExternalBasePose(Transform bone, out Quaternion pose)
		{
			pose = Quaternion.identity;
			if (!BoneHandedIn(bone)) return false;
			int index = _workingRig.IndexOf(bone);
			return index >= 0 && TryGetExternalBasePose(index, out pose);
		}







		internal bool TryGetExternalBasePose(int bone, out Quaternion pose)
		{
			pose = Quaternion.identity;
			if (!BoneThere(bone)) return false;
			return TryGetLastExternalBase(bone, out pose);
		}




		private void RemoveClaimedBone(int bone)
		{
			RemoveClaim(bone);
			ForgetBoneValues(bone, BoneRecordBits.HeldWrite | BoneRecordBits.HeldDelta | BoneRecordBits.ReplayBase
				| BoneRecordBits.PushSources | BoneRecordBits.SmoothedBase);
			RemoveDisplayPair(bone);
			RemoveResolvedOutright(bone);
			UnmarkBone(bone, BoneRecordBits.ExternallyPosed);
			RemoveDisplayBlend(bone);
		}
















		internal void SnapshotReplayBases()
		{
			_workingRig.Open();
			try { ObserveReplayBases(); }
			catch { _workingRig.Abandon(); throw; }
			finally { _workingRig.Close(); }
		}

		private void ObserveReplayBases()
		{





			if (HoldLifetimeActive)
			{


				for (int index = 0, count = _workingRig.Count; index < count; index++)
				{
					if ((_workingRig.Store[index].Has & BoneRecordBits.Claim) == 0) continue;
					if (ObserveReplayBase(index)) MarkBone(index, BoneRecordBits.ExternallyPosed);
				}
			}
			else
			{
				for (int index = 0, count = _workingRig.Count; index < count; index++)
					if ((_workingRig.Store[index].Has & BoneRecordBits.ResolveWrite) != 0) ObserveReplayBase(index);
			}
		}




		private bool ObserveReplayBase(int bone)
		{
			if (!_workingRig.IsThere(bone) || !_workingRig.WasPosed(bone)) return false;
			SetReplayBase(bone, ReadBoneRotation(bone), _timeProvider.Now);
			return true;
		}



















		private Animator _associatedAnimator;













		private float _prevAnimTime;
		private float _curAnimTime;
		private float _lastFixedTimeForInterp;
		private bool _lastFixedTimeForInterpInitialized;














		internal void ClearBoneCache()
		{
			_workingRig.Store.Forget(BoneRecordBits.LastWritten | BoneRecordBits.LastExternalBase, _workingRig.Count);
			_workingRig.Weights.ForgetReadings();
			FlushHoldSystem();
		}







		internal void HookBoneWriteReplay()
		{
			if (_beforeRenderHooked) return;
			Application.onBeforeRender += ReapplyBoneWritesBeforeRender;
			_beforeRenderHooked = true;
		}





		internal void UnhookBoneWriteReplay()
		{
			if (!_beforeRenderHooked) return;
			Application.onBeforeRender -= ReapplyBoneWritesBeforeRender;
			_beforeRenderHooked = false;
		}


















		internal void TrackDirectBoneWrite(Transform bone, Quaternion rotation, bool refreshClaim = true)
		{
			if (SetAsideTrackDirectBoneWrite(bone, rotation, refreshClaim)) return;
			if (!BoneHandedIn(bone)) return;


			if (!ConditionPushedRotation(ref rotation, out bool corrected)) return;
			if (corrected) NoteOffUnitPush(bone, 0);
			TrackConditionedDirectWrite(_workingRig.Join(bone, true), rotation, refreshClaim);
		}








		internal void TrackDirectBoneWrite(int bone, Quaternion rotation, bool refreshClaim = true)
		{
			WaitForSolve();
			if (!BoneThere(bone)) return;
			if (!ConditionPushedRotation(ref rotation, out bool corrected)) return;
			if (corrected) NoteOffUnitPush(bone, 0);
			_workingRig.MarkWritten(bone);
			TrackConditionedDirectWrite(bone, rotation, refreshClaim);
		}


		private void TrackConditionedDirectWrite(int bone, Quaternion rotation, bool refreshClaim)
		{
			SetResolveWrite(bone, rotation);
			SetLastWritten(bone, rotation);







			bool hasDelta = TryGetReplayBase(bone, out var baseAtEntry);
			Quaternion delta = default;
			if (hasDelta)
			{
				delta = Quaternion.Inverse(baseAtEntry) * rotation;
				SetResolveDelta(bone, delta);
			}
			else
				ForgetBoneValues(bone, BoneRecordBits.ResolveDelta);

			if (refreshClaim)
			{
				SetHeldWrite(bone, rotation);
				if (hasDelta) SetHeldDelta(bone, delta);
				else ForgetBoneValues(bone, BoneRecordBits.HeldDelta);
				RefreshClaim(bone);






				if (DisplaySmoothingCapture == null && _displayPairCount > 0
					&& HasBoneValue(bone, BoneRecordBits.DisplayPair))
				{
					if (hasDelta) SetDisplayPair(bone, new DisplayDeltaPair { Newer = delta });
					else RemoveDisplayPair(bone);
				}
			}
			else if (HasClaim(bone))
			{





				SetHeldWrite(bone, rotation);
			}
		}












		internal bool RenderReplayOff { get; set; }




		internal System.Action AfterRenderReplay;

		private void ReapplyBoneWritesBeforeRender()
		{
			if (!RenderReplayOff && !FaceCueJobSwitches.RenderReplayOffForProof) ReplayHeldBoneWrites();
			AfterRenderReplay?.Invoke();
		}

		private void ReplayHeldBoneWrites()
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerRenderReplay.Auto();
#endif

			if (!ApplicationPlaying)
			{
				ComposeHeldBoneWrites();
				return;
			}
			PutBackAndPlaceStandIns();
		}



		internal void PutBackAtStep()
		{
			if (FaceCueJobSwitches.RenderReplayOffForProof) return;
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerRenderReplay.Auto();
#endif
			PutBackAndPlaceStandIns();
		}

		private void PutBackAndPlaceStandIns()
		{
			_workingRig.PutBackAppliedPoses();

			_workingRig.BeforeEvents?.Invoke();
		}















		internal void ComposeHeldBoneWrites()
		{

			_workingRig.Open();
#if FACECUE_PROFILERMARKERS_RIG
			s_MarkerComposeHeld.Begin();
#endif
			try { ComposeHeld(); }
			catch { _workingRig.Abandon(); throw; }
			finally
			{
#if FACECUE_PROFILERMARKERS_RIG
				s_MarkerComposeHeld.End();
#endif
				_workingRig.Close();
			}
		}

		private void ComposeHeld()
		{







			if (!ApplicationPlaying && !_composeHeldFromPass)
			{
				if (_resolveWriteCount == 0) return;
				for (int index = 0, count = _workingRig.Count; index < count; index++)
				{
					if ((_workingRig.Store[index].Has & BoneRecordBits.ResolveWrite) == 0) continue;
					if (!_workingRig.IsThere(index)) continue;
					WriteBoneRotation(index, _workingRig.Store[index].ResolveWrite);
				}
				return;
			}

			if (HoldLifetimeActive) ComposeClaimRegistry();
			else ComposePerResolveHeld();


			CorrectEndEffectorsShown();
		}




		private void ComposePerResolveHeld()
		{
			if (_resolveWriteCount == 0) return;



			_replayKeyScratch.Clear();
			CollectResolveWrittenBones(_replayKeyScratch);

			for (int i = 0; i < _replayKeyScratch.Count; i++)
			{
				int bone = _replayKeyScratch[i];
				if (!_workingRig.IsThere(bone)) continue;

				TryGetResolveWrite(bone, out var written);
				var current = ReadBoneRotation(bone);

				if (!_workingRig.WasPosed(bone) || !TryGetResolveDelta(bone, out var delta))
				{
					WriteBoneRotation(bone, written);
					ReplayApplied?.Invoke(_workingRig.TransformOf(bone), false, written, current, written);
					continue;
				}

				var applied = current * delta;
				WriteBoneRotation(bone, applied);
				SetResolveWrite(bone, applied);
				SetLastWritten(bone, applied);
				ReplayApplied?.Invoke(_workingRig.TransformOf(bone), true, written, current, applied);
			}
		}







		private void ComposeClaimRegistry()
		{
			if (_claimCount == 0) return;

			float now = _timeProvider.Now;

			_replayKeyScratch.Clear();
			CollectClaimedBones(_replayKeyScratch);

			for (int i = 0; i < _replayKeyScratch.Count; i++)
			{
				int bone = _replayKeyScratch[i];
				if (!_workingRig.IsThere(bone))
				{

					RemoveClaimedBone(bone);
					continue;
				}

				TryGetClaim(bone, out var claim);





				if (claim.Phase == BoneClaimPhase.Claimed)
				{
					if (ClaimAge(claim, now) > ClaimTimeout(claim))
					{
						claim.Phase = BoneClaimPhase.Releasing;
						claim.ReleaseT0 = now;
						claim.HasFromPose = false;
						SetClaim(bone, claim);
					}
				}
				else if (claim.Phase == BoneClaimPhase.Debouncing && now >= claim.DebounceDeadline)
				{




					if (now - claim.LastRefreshTime >= claim.DebounceSeconds)
					{
						claim.Phase = BoneClaimPhase.Releasing;
						claim.ReleaseT0 = now;
						claim.HasFromPose = false;
					}
					else
					{
						claim.Phase = BoneClaimPhase.Claimed;
					}
					SetClaim(bone, claim);
				}

				if (claim.Phase != BoneClaimPhase.Releasing)
				{
					ComposeClaimedBone(bone, now);
					if (claim.HasReentry) ShowReentryBlend(bone, now);
					continue;
				}

				ComposeReleasingBone(bone, claim, now);
			}
		}






		private void ShowReentryBlend(int bone, float now)
		{
			if (!TryGetClaim(bone, out var claim) || !claim.HasReentry) return;
			float t = Mathf.Clamp01((now - claim.ReentryT0) / Mathf.Max(ReentryWindow(claim), 1e-4f));
			if (t >= 1f)
			{
				claim.HasReentry = false;
				claim.ReentrySeconds = 0f;
				claim.ReentryFromDelta = false;
				SetClaim(bone, claim);
				return;
			}
			var shown = TryGetShownBoneWrite(bone, out var blend) ? blend : ReadBoneRotation(bone);
			Quaternion from = claim.ReentryFromDelta && TryGetReplayBase(bone, out var freshBase)
				? freshBase * claim.ReentryHeldDelta
				: claim.ReentryFrom;
			if (ExactlyEqual(shown, from)) return;
			float eased = t * t * (3f - 2f * t);
			WriteShownBoneRotation(bone, Quaternion.Slerp(from, shown, eased));
		}

		private float ReentryWindow(in BoneClaimState claim) => claim.ReentrySeconds > 0f ? claim.ReentrySeconds : _handbackSeconds;









		internal readonly HashSet<Transform> HeldGazeBones = new HashSet<Transform>();
		internal bool PinHeldGazeBones { get; set; }

		internal int ClaimCount => _claimCount;








		internal bool AnyBoneHandingBack()
		{
			if (_claimCount == 0) return false;
			for (int i = 0; i < _workingRig.Count; i++)
			{
				ref BoneRecord record = ref _workingRig.Store[i];
				if ((record.Has & BoneRecordBits.Claim) != 0 && record.Claim.Phase == BoneClaimPhase.Releasing) return true;
			}
			return false;
		}


		internal void CollectHeldBones(List<int> into)
		{
			into.Clear();
			CollectClaimedBones(into);
		}




		internal void AgeSmoothedBases(float seconds)
		{
			for (int index = 0, count = _workingRig.Count; index < count; index++)
			{
				if (!TryGetSmoothedBase(index, out var state)) continue;
				state.LastTime -= seconds;
				SetSmoothedBase(index, state);
			}
		}





		internal void ArmHeldThaw(float seconds)
		{
			float now = _timeProvider.Now;
			_workingRig.Open();
			try
			{
				for (int index = 0, count = _workingRig.Count; index < count; index++)
				{
					if (!_workingRig.IsThere(index) || !TryGetClaim(index, out var claim)) continue;
					claim.HasReentry = true;
					claim.ReentryT0 = now;
					claim.ReentrySeconds = seconds;
					claim.ReentryFromDelta = false;
					claim.ReentryFrom = TryGetHeldWrite(index, out var held) ? held : LocalRotationNow(_workingRig.TransformOf(index));
					if (!HeldGazeBones.Contains(_workingRig.TransformOf(index)) && TryGetHeldDelta(index, out var heldDelta))
					{
						claim.ReentryFromDelta = true;
						claim.ReentryHeldDelta = heldDelta;
					}
					SetClaim(index, claim);
				}
			}
			catch { _workingRig.Abandon(); throw; }
			finally { _workingRig.Close(); }
		}




		private void ComposeClaimedBone(int bone, float now)
		{
			if (!TryGetHeldWrite(bone, out var written))
			{


				RemoveClaimedBone(bone);
				return;
			}


			if (PinHeldGazeBones && HeldGazeBones.Contains(_workingRig.TransformOf(bone)))
			{
				WriteBoneRotation(bone, written);
				SetLastWritten(bone, written);
				return;
			}

			var current = ReadBoneRotation(bone);



			bool stillOurs = !_workingRig.WasPosed(bone);
			bool hasDelta = TryGetHeldDelta(bone, out var delta);

			if (BaseSmoothingActive && hasDelta
				&& TryGetReplayBase(bone, out var observed))
			{





				if (!stillOurs)
				{
					SetLastExternalBase(bone, current);
					MarkBone(bone, BoneRecordBits.ExternallyPosed);
				}
				var smoothedBase = AdvanceSmoothedBase(bone, observed, now);
				var applied = smoothedBase * delta;
				WriteBoneRotation(bone, applied);
				SetHeldWrite(bone, applied);
				SetLastWritten(bone, applied);
				ReplayApplied?.Invoke(_workingRig.TransformOf(bone), true, written, current, applied);
				ShowDisplayBlend(bone, smoothedBase, delta);
				return;
			}

			if (stillOurs || !hasDelta)
			{
				WriteBoneRotation(bone, written);







				if (stillOurs) SetLastWritten(bone, written);
				else MarkBone(bone, BoneRecordBits.ExternallyPosed);
				ReplayApplied?.Invoke(_workingRig.TransformOf(bone), false, written, current, written);






				if (hasDelta) ShowDisplayBlend(bone, written * Quaternion.Inverse(delta), delta);
				return;
			}





			SetLastExternalBase(bone, current);
			MarkBone(bone, BoneRecordBits.ExternallyPosed);
			var composed = current * delta;
			WriteBoneRotation(bone, composed);
			SetHeldWrite(bone, composed);
			SetLastWritten(bone, composed);
			ReplayApplied?.Invoke(_workingRig.TransformOf(bone), true, written, current, composed);
			ShowDisplayBlend(bone, current, delta);
		}




		private void ComposeReleasingBone(int bone, BoneClaimState claim, float now)
		{



			if (!ReleaseIgnoresForeignPoseForHarness && _workingRig.WasPosed(bone))
				SetLastExternalBase(bone, ReadBoneRotation(bone));










			bool hasLiveCompose = TryGetResolveWrite(bone, out var composedWithoutSource);








			bool hasObservation = TryGetReplayBase(bone, out var observed)
				&& TryGetReplayBaseTime(bone, out var observedAt)
				&& now - observedAt <= _claimTtlSeconds;
			Quaternion restPose = default;
			bool returnToRest = !hasLiveCompose && !hasObservation
				&& _returnReleasedBonesToRest
				&& !HasReplayBase(bone)
				&& TryGetLastExternalBase(bone, out restPose);
			if (!hasLiveCompose && !hasObservation && !returnToRest)
			{
				RemoveClaimedBone(bone);
				return;
			}

			if (!claim.HasFromPose)
			{




				claim.HasFromPose = true;



				if (TryGetOnScreenBonePose(bone, out var onScreen))
					claim.FromPose = onScreen;
				else
					claim.FromPose = TryGetHeldWrite(bone, out var heldWrite)
						? heldWrite
						: ReadBoneRotation(bone);
				ForgetBoneValues(bone, BoneRecordBits.HeldDelta);
				RemoveDisplayPair(bone);
				SetClaim(bone, claim);
			}




			var target = hasLiveCompose
				? composedWithoutSource
				: returnToRest
					? restPose
					: BaseSmoothingActive ? AdvanceSmoothedBase(bone, observed, now) : observed;


			float t = Mathf.Clamp01((now - claim.ReleaseT0) / Mathf.Max(_handbackSeconds, 1e-4f));
			float eased = t * t * (3f - 2f * t);

			var current = ReadBoneRotation(bone);
			var applied = Quaternion.Slerp(claim.FromPose, target, eased);
			WriteBoneRotation(bone, applied);


			UnshowBone(bone);





			SetHeldWrite(bone, applied);
			SetLastWritten(bone, applied);
			ReplayApplied?.Invoke(_workingRig.TransformOf(bone), true, claim.FromPose, current, applied);

			if (t < 1f) return;








			if (!hasLiveCompose)
			{
				RemoveClaimedBone(bone);
				return;
			}
			if (TryGetResolveDelta(bone, out var liveDelta))
				SetHeldDelta(bone, liveDelta);

			RefreshClaim(bone, blendFromScreen: false, scriptOnly: claim.ScriptOnly);





			if (_handbackSmoothing && BaseSmoothingActive && hasObservation
				&& _handbackSmoothingSeconds > 0f)
			{
				SetSmoothedBase(bone, new SmoothedBaseState
				{
					Value = observed,
					Frozen = observed,
					LastTime = now,
					ReentryStart = now,
					ReentryUntil = now + _handbackSmoothingSeconds,
				});
			}
		}




		private Quaternion AdvanceSmoothedBase(int bone, Quaternion observed, float now)
		{
			if (!TryGetSmoothedBase(bone, out var state))
			{
				state = new SmoothedBaseState { Value = observed, LastTime = now };
				SetSmoothedBase(bone, state);
				return observed;
			}

			if (Quaternion.Angle(state.Value, observed) > _baseSmoothingSnapDeg)
			{
				state.Value = observed;
			}
			else
			{
				float dt = Mathf.Max(0f, now - state.LastTime);
				float k = 1f - Mathf.Exp(-dt / Mathf.Max(_baseSmoothingTau, 1e-4f));
				state.Value = Quaternion.Slerp(state.Value, observed, k);
			}
			state.LastTime = now;
			SetSmoothedBase(bone, state);








			if (now < state.ReentryUntil)
			{
				float span = Mathf.Max(state.ReentryUntil - state.ReentryStart, 1e-4f);
				float u = Mathf.Clamp01((now - state.ReentryStart) / span);
				return Quaternion.Slerp(state.Frozen, state.Value, u * u * (3f - 2f * u));
			}
			return state.Value;
		}















		internal void CommitDisplayDeltas()
		{
			if (!HoldLifetimeActive) return;
			for (int index = 0, count = _workingRig.Count; index < count; index++)
			{
				if ((_workingRig.Store[index].Has & BoneRecordBits.Claim) == 0) continue;
				if (!_workingRig.IsThere(index)) continue;
				if (_workingRig.Store[index].Claim.Phase == BoneClaimPhase.Releasing
					|| !TryGetHeldDelta(index, out var delta))
				{
					RemoveDisplayPair(index);
					continue;
				}
				if (TryGetDisplayPair(index, out var pair))
				{
					pair.Older = pair.Newer;
					pair.OlderOutright = pair.NewerOutright;
					pair.OlderPose = pair.NewerPose;
					pair.HasOlder = true;
				}
				pair.Newer = delta;
				var written = Quaternion.identity;
				pair.NewerOutright = HasBoneValue(index, BoneRecordBits.ResolvedOutright) && TryGetHeldWrite(index, out written);
				pair.NewerPose = pair.NewerOutright ? written : Quaternion.identity;
				SetDisplayPair(index, pair);
			}
		}













		internal void BeginDisplayBlendFrame(float alpha)
		{
			ClearDisplayBlend();
			_displayBlendActive = HoldLifetimeActive;
			if (!_displayBlendActive) return;
			_displayBlendAlpha = Mathf.Clamp01(alpha);
			if (_displayPairCount == 0) return;
			for (int index = 0, count = _workingRig.Count; index < count; index++)
			{
				BoneRecordBits has = _workingRig.Store[index].Has;
				if ((has & BoneRecordBits.DisplayPair) == 0 || (has & BoneRecordBits.ExternallyPosed) == 0) continue;
				if (!_workingRig.IsThere(index)) continue;
				if (!TryGetClaim(index, out var claim) || claim.Phase == BoneClaimPhase.Releasing) continue;
				AddDisplayBlend(index);
			}
		}









		internal void EndDisplayBlend()
		{
			_displayBlendActive = false;
			ClearDisplayBlend();
			ClearDisplayPairs();
		}















		internal void ReanchorDisplayDeltas()
		{
			if (!_displayBlendActive || _displayBlendCount == 0 || _displayBlendAlpha <= 0f) return;
			for (int index = 0, count = _workingRig.Count; index < count; index++)
			{
				if ((_workingRig.Store[index].Has & BoneRecordBits.DisplayBlend) == 0) continue;
				if (!_workingRig.IsThere(index) || !TryGetDisplayPair(index, out var pair) || !pair.HasOlder) continue;
				if (pair.NewerOutright || pair.OlderOutright)
				{
					if (!_workingRig.TryGetShownOnScreen(index, out var onScreen)) continue;
					pair.OlderPose = onScreen;
					pair.OlderOutright = true;
				}
				else
				{
					TryBlendDelta(pair, out var shownDelta);
					pair.Older = shownDelta;
				}
				SetDisplayPair(index, pair);
			}
			_displayBlendAlpha = 0f;
		}







		internal bool IsDisplayBlendedByComposer(int bone)
			=> BoneThere(bone) && _displayBlendCount > 0 && HasBoneValue(bone, BoneRecordBits.DisplayBlend);




		private void ShowDisplayBlend(int bone, Quaternion basePose, Quaternion delta)
		{
			if (!_displayBlendActive || !HasBoneValue(bone, BoneRecordBits.DisplayBlend)
				|| !TryGetDisplayPair(bone, out var pair))
				return;


			if (!ExactlyEqual(pair.Newer, delta))
			{
				DisplayPairMismatches++;
				return;
			}
			Quaternion shown;
			if (pair.NewerOutright || (pair.HasOlder && pair.OlderOutright))
				shown = BlendOutright(pair, basePose);
			else
			{
				if (!TryBlendDelta(pair, out var blended)) return;
				shown = basePose * blended;
			}
			WriteShownBoneRotation(bone, shown);
		}





		private Quaternion BlendOutright(in DisplayDeltaPair pair, Quaternion basePose)
		{
			var newer = pair.NewerOutright ? pair.NewerPose : basePose * pair.Newer;
			if (!pair.HasOlder || _displayBlendAlpha >= 1f) return newer;
			var older = pair.OlderOutright ? pair.OlderPose : basePose * pair.Older;
			return ExactlyEqual(older, newer) ? newer : Quaternion.Slerp(older, newer, _displayBlendAlpha);
		}




		private bool TryBlendDelta(in DisplayDeltaPair pair, out Quaternion blended)
		{
			if (!pair.HasOlder || _displayBlendAlpha >= 1f || ExactlyEqual(pair.Older, pair.Newer))
			{
				blended = pair.Newer;
				return false;
			}
			blended = Quaternion.Slerp(pair.Older, pair.Newer, _displayBlendAlpha);
			return true;
		}



		private static bool ExactlyEqual(Quaternion a, Quaternion b)
			=> a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;














		internal bool TryGetDisplayBlendProbeState(Transform bone,
			out bool blended, out bool externallyPosed,
			out bool hasOlder, out Quaternion older, out Quaternion newer,
			out bool hasOverlay, out Quaternion shown, out Quaternion behind)
		{
			blended = false;
			externallyPosed = false;
			hasOlder = false;
			older = Quaternion.identity;
			newer = Quaternion.identity;
			hasOverlay = false;
			shown = Quaternion.identity;
			behind = Quaternion.identity;
			if (!BoneHandedIn(bone)) return false;
			int index = _workingRig.IndexOf(bone);
			if (index < 0) return false;
			blended = HasBoneValue(index, BoneRecordBits.DisplayBlend);
			externallyPosed = HasBoneValue(index, BoneRecordBits.ExternallyPosed);
			if (_workingRig.TryGetShownOnScreen(index, out var onScreen))
			{
				hasOverlay = true;
				shown = onScreen;
				behind = _workingRig.Bone(index).WorkingRotation;
			}
			if (!TryGetDisplayPair(index, out var pair)) return false;
			hasOlder = pair.HasOlder;
			if (pair.HasOlder) older = pair.Older;
			newer = pair.Newer;
			return true;
		}











		internal bool TryGetDisplayOutrightProbeState(Transform bone,
			out bool olderOutright, out bool newerOutright, out Quaternion olderPose, out Quaternion newerPose)
		{
			olderOutright = false;
			newerOutright = false;
			olderPose = Quaternion.identity;
			newerPose = Quaternion.identity;
			if (!BoneHandedIn(bone)) return false;
			int index = _workingRig.IndexOf(bone);
			if (index < 0 || !TryGetDisplayPair(index, out var pair)) return false;
			olderOutright = pair.HasOlder && pair.OlderOutright;
			newerOutright = pair.NewerOutright;
			if (olderOutright) olderPose = pair.OlderPose;
			if (newerOutright) newerPose = pair.NewerPose;
			return true;
		}


		internal float DisplayBlendAlphaForProbe => _displayBlendAlpha;


		internal bool DisplayBlendActiveForProbe => _displayBlendActive;

		private readonly List<int> _replayKeyScratch = new List<int>(8);




		private bool _composeHeldFromPass;







		internal void ComposeHeldBoneWritesFromPass()
		{
			_composeHeldFromPass = true;
			try { ComposeHeldBoneWrites(); }
			finally { _composeHeldFromPass = false; }
		}











		internal Action<Transform, bool, Quaternion, Quaternion, Quaternion> ReplayApplied;

		/// <summary>
		/// The pose FaceCue will start from the next time it moves
		/// <paramref name="bone"/>. A read only, nothing changes.
		/// </summary>
		/// <param name="bone">Target bone. Null returns <see cref="Quaternion.identity"/>.</param>
		/// <returns>The basePose the resolver will Slerp from when this bone's
		/// contributions resolve.</returns>
		/// <remarks>
		/// Use it when you need to know where a bone will move from, rather than
		/// where it is right now. The two are not always the same: while nothing
		/// but FaceCue has moved the bone, the starting pose is the animation pose
		/// underneath FaceCue's own output, not the rotation on the transform.
		/// Safe to call at any time.
		/// </remarks>
		public Quaternion PeekResolvedBasePose(Transform bone)
		{
			WaitForSolve();
			if (!BoneHandedIn(bone)) return Quaternion.identity;
			int index = _workingRig.IndexOf(bone);

			return index >= 0 ? PeekResolvedBasePose(index) : PeekBoneRotation(bone);
		}







		internal Quaternion PeekResolvedBasePose(int bone)
		{
			WaitForSolve();
			if (!BoneThere(bone)) return Quaternion.identity;

			if (TryGetLastExternalBase(bone, out var lastBase) && !_workingRig.WasPosed(bone))
				return lastBase;
			return PeekBoneRotation(bone);
		}

		/// <summary>
		/// Returns the local rotation FaceCue started from for <paramref name="bone"/> in the most
		/// recent resolve: the bone's pose before FaceCue added its own motion.
		/// </summary>
		/// <param name="bone">The bone to read. Null returns <see cref="Quaternion.identity"/>.</param>
		/// <returns>The rotation FaceCue started from, or the bone's current local rotation if the bone
		/// took no part in that resolve.</returns>
		/// <remarks>
		/// Call it from an <see cref="OnPostResolve"/> handler, which is where the value is meaningful.
		/// It stays available until every handler of that event has run.
		/// </remarks>
		public Quaternion PeekLastSampledBasePose(Transform bone)
		{
			WaitForSolve();
			if (!BoneHandedIn(bone)) return Quaternion.identity;
			int index = _workingRig.IndexOf(bone);
			if (index >= 0)
			{
				if (TryGetResolveBase(index, out var basePose)) return basePose;

				if (_raisingPostResolve && (_workingRig.Store[index].Has & BoneRecordBits.ResolveBaseKept) != 0)
					return _workingRig.Store[index].ResolveBase;
			}
			return PeekBoneRotation(bone);
		}



		internal const int EyesBoneSource = 0x65796573;
		internal const int BreathBoneSource = 0x62727468;
		internal const int ProsodyBoneSource = 0x70726F73;

		private static bool IsFaceCueBoneSource(int sourceId)
			=> sourceId == EyesBoneSource || sourceId == BreathBoneSource || sourceId == ProsodyBoneSource;


		private static bool OnlyScriptSources(List<BoneContribution> list)
		{
			for (int i = 0; i < list.Count; i++)
				if (IsFaceCueBoneSource(list[i].SourceId)) return false;
			return true;
		}





		/// <summary>
		/// Hands FaceCue a rotation for a bone, so FaceCue combines it with its own motion on that bone instead
		/// of the two writing over each other.
		/// </summary>
		/// <param name="bone">The bone to move. A null bone is ignored.</param>
		/// <param name="rotation">A local rotation, read the way <paramref name="mode"/> says.</param>
		/// <param name="mode"><see cref="BoneChannelMode.Delta"/> adds the rotation on top of what the bone
		/// already has this frame, <see cref="BoneChannelMode.Target"/> sets the bone to it in place of what
		/// the bone already has.</param>
		/// <param name="weight">How much of the rotation to apply, 0 to 1. Most callers pass 1.</param>
		/// <param name="sourceId">A stable number naming the calling system, so its contributions can be told
		/// apart from others.</param>
		/// <remarks>
		/// Use it when a script of yours turns a bone that FaceCue's breathing also moves, a shoulder or the
		/// chest for example, or any bone of the character that FaceCue does not move. Setting the rotation of
		/// a bone FaceCue moves directly instead leaves one of the two motions lost.
		/// <para>
		/// The bones in the Eyes driver's Setup are the exception: the eyes, the head, the Neck Bone Chain and
		/// the Body Bone Chain. The gaze turns those bones itself and replaces a push on one whenever it moves
		/// it, so a push there shows only some of the time, and FaceCue warns about it in the Console. Aim the
		/// eyes with <see cref="FaceCueBrain.SetLookTarget(Transform)"/>, and turn the head with
		/// <see cref="EyesDriver.PushHeadGesture"/>.
		/// </para>
		/// <para>
		/// A push counts for one frame, so push every frame the motion should show. Several pushes on the same
		/// bone combine in the order they arrive. A push from Update, or from a LateUpdate that runs before the
		/// FaceCue Brain's, reaches this frame's character. A push from a LateUpdate after the brain's, or from a
		/// <see cref="FaceCueCharacter.OnPostApply"/> handler, reaches the next frame's, since this frame's character
		/// is already calculated.
		/// </para>
		/// <para>
		/// When the pushes stop, the bone lets go of them. On a bone FaceCue also moves, the rotation is gone
		/// from the next frame, so bring the push's weight down to nothing first when the stop should not show,
		/// in either mode. A script that stops without fading, because it is disabled or destroyed, takes its
		/// rotation off such a bone at once. On a bone only your scripts move, the bone keeps its last pose for
		/// a moment, then eases back over the Handback Time to its animation, or to where it was before the
		/// pushes when nothing animates it.
		/// </para>
		/// </remarks>
		/// <example>
		/// A fade that keeps pushing while the weight falls, timed in seconds so it lasts the same at any
		/// frame rate:
		/// <code>
		/// void Update()
		/// {
		///     if (stopping) weight = Mathf.MoveTowards(weight, 0f, Time.deltaTime / fadeSeconds);
		///     if (weight &lt;= 0f) return;
		///     resolver.PushBone(shoulder, offset, BoneChannelMode.Delta, weight, MySourceId);
		/// }
		/// </code>
		/// </example>
		public void PushBone(Transform bone, Quaternion rotation,
			BoneChannelMode mode, float weight, int sourceId)
		{
			if (SetAsidePushBone(bone, rotation, mode, weight, sourceId)) return;
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPushBone.Auto();
#endif

			if (!BoneHandedIn(bone)) return;
			if (!AcceptBonePush(ref rotation, bone, sourceId)) return;
			if (weight > 0f && !IsFaceCueBoneSource(sourceId)) NoteScriptPushOnGazeBone(bone, sourceId);


			QueueBonePush(_workingRig.Join(bone, true), rotation, mode, weight, sourceId);
		}




		private bool _gazeBonePushNoted;
		private bool _gazeEyesLooked;
		private EyesDriver _gazeEyes;

		[System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("UNITY_ASSERTIONS")]
		[MainThreadOnly]
		private void NoteScriptPushOnGazeBone(Transform bone, int sourceId)
		{
			FaceCueMainThread.Require();
			if (_gazeBonePushNoted) return;
			if (!_gazeEyesLooked)
			{
				_gazeEyes = GetComponent<EyesDriver>();
				_gazeEyesLooked = true;
			}
			if (_gazeEyes == null || !_gazeEyes.isActiveAndEnabled || !_gazeEyes.IsSetupBone(bone)) return;
			_gazeBonePushNoted = true;
			if (!FaceCueConsole.ClaimOncePerSession("GazeBonePush." + this.GetInstanceKey())) return;
			FaceCueConsole.Warning(
				"A Script Pushes " + FaceCueConsole.Value(bone.name) + ", a Bone the Gaze Turns, on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"PushBone was called for " + FaceCueConsole.Value(bone.name) + " with source " + FaceCueConsole.Value(sourceId) +
				". That bone is in the Setup of this character's Eyes driver, and the gaze turns the bones there itself and " +
				"replaces a push on one whenever it moves it, so the push shows only some of the time. Aim the eyes with a look " +
				"target, and turn the head with the Eyes driver's PushHeadGesture. Shown once per session for this character.",
				this);
		}










		internal void PushBone(int bone, Quaternion rotation, BoneChannelMode mode, float weight, int sourceId)
		{
			WaitForSolve();
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPushBone.Auto();
#endif

			if (!BoneThere(bone)) return;
			if (!AcceptBonePush(ref rotation, _workingRig.TransformOf(bone), sourceId)) return;
			_workingRig.MarkWritten(bone);
			QueueBonePush(bone, rotation, mode, weight, sourceId);
		}




		private bool AcceptBonePush(ref Quaternion rotation, Transform bone, int sourceId)
		{
			if (float.IsFinite(rotation.x) && float.IsFinite(rotation.y)
				&& float.IsFinite(rotation.z) && float.IsFinite(rotation.w)
				&& ConditionPushedRotation(ref rotation, out bool corrected))
			{
				if (corrected) NoteOffUnitPush(bone, sourceId);
				return true;
			}

			NonFiniteBonePushRejections++;
			if (NonFiniteBonePushRejections == 1) QueueNonFinitePushWarning(bone, sourceId);
			return false;
		}


		private void QueueNonFinitePushWarning(Transform bone, int sourceId)
			=> ReportOnMainThread(() => WarnNonFinitePush(bone, sourceId));


		[MainThreadOnly]
		private void WarnNonFinitePush(Transform bone, int sourceId)
		{
			FaceCueMainThread.Require();
			string where = FaceCueConsole.Value(bone.name) + " on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".";


			if (!IsFaceCueBoneSource(sourceId))
			{
				FaceCueConsole.Warning(
					"Unusable Bone Rotation Dropped for " + where,
					"A rotation pushed with source " + FaceCueConsole.Value(sourceId) + " held a value that is not a " +
					"number, or was all zeros, so FaceCue dropped it and the bone misses that push. Check the rotation " +
					"your script passes to PushBone. Later drops on this character are counted, not logged.",
					this);
				return;
			}

#if UNITY_EDITOR || UNITY_ASSERTIONS
			FaceCueConsole.Error(
#else
			FaceCueConsole.Warning(
#endif
				"[FCR-0012] Unusable Bone Rotation Dropped for " + where,
				"A FaceCue driver pushed a rotation that held a value that is not a number, or was all zeros, so " +
				"FaceCue dropped it and the bone misses that push. Later drops on this character are counted, not " +
				"logged. This is an internal fault. Please report code FCR-0012 to the developer for investigation.",
				this);
		}


		private void QueueBonePush(int bone, Quaternion rotation, BoneChannelMode mode, float weight, int sourceId)
		{




			if (GateNonReplacePushes) return;

			var target = _boneContributions;
			if (_bucketStaging)
			{
				target = GetOrCreateBoneBucket(ClampedStagingKey);
				_frameBoneSources.Add(sourceId);
			}

			if (!target.TryGetValue(bone, out var list))
			{
				list = _bonePushListPool.Rent();
				list.Clear();
				target[bone] = list;
			}


			if (mode == BoneChannelMode.Target) NoteBonePushSource(bone, sourceId);
			list.Add(new BoneContribution(_workingRig.TransformOf(bone), rotation, mode, weight * ContributionScale, sourceId,
				_stampOrdinal, _stampTime));
		}






















		internal bool ReplaceBoneTarget(Transform bone, int sourceId, Quaternion rotation)
		{
			WaitForSolve();
			if (!BoneHandedIn(bone)) return false;
			int index = _workingRig.IndexOf(bone);
			return index >= 0 && ReplaceBoneTarget(index, sourceId, rotation);
		}








		internal bool ReplaceBoneTarget(int bone, int sourceId, Quaternion rotation)
		{
			WaitForSolve();
			if (!BoneThere(bone)) return false;
			if (!_bucketStaging)
				return ReplaceBoneTargetInDict(_boneContributions, bone, sourceId, rotation);






			if (_boneBuckets.TryGetValue(ClampedStagingKey, out var primary) &&
			    ReplaceBoneTargetInDict(primary, bone, sourceId, rotation))
				return true;
			foreach (var kvp in _boneBuckets)
			{
				if (kvp.Key == ClampedStagingKey) continue;
				if (ReplaceBoneTargetInDict(kvp.Value, bone, sourceId, rotation))
					return true;
			}
			return false;
		}

















		internal bool ReplaceBoneTargetInBucket(int bucketKey, Transform bone, int sourceId, Quaternion rotation)
		{
			WaitForSolve();
			if (!BoneHandedIn(bone)) return false;
			int index = _workingRig.IndexOf(bone);
			return index >= 0 && ReplaceBoneTargetInBucket(bucketKey, index, sourceId, rotation);
		}









		internal bool ReplaceBoneTargetInBucket(int bucketKey, int bone, int sourceId, Quaternion rotation)
		{
			WaitForSolve();
			if (!BoneThere(bone)) return false;
			if (!_bucketStaging)
				return ReplaceBoneTargetInDict(_boneContributions, bone, sourceId, rotation);
			return _boneBuckets.TryGetValue(bucketKey, out var bucket)
				&& ReplaceBoneTargetInDict(bucket, bone, sourceId, rotation);
		}

		private static bool ReplaceBoneTargetInDict(Dictionary<int, List<BoneContribution>> dict,
			int bone, int sourceId, Quaternion rotation)
		{
			if (!dict.TryGetValue(bone, out var list)) return false;

			for (int i = list.Count - 1; i >= 0; i--)
			{
				var c = list[i];
				if (c.Mode != BoneChannelMode.Target || c.SourceId != sourceId) continue;


				list[i] = new BoneContribution(c.Bone, rotation, c.Mode, c.Weight, c.SourceId,
					c.ContentOrdinal, c.ContentTime);
				return true;
			}
			return false;
		}

















		private void SnapshotBonePoses()
		{
			if (_boneContributions.Count == 0) return;

			foreach (var kvp in _boneContributions)
				SnapshotBonePose(kvp.Key);
		}




		private void SnapshotBonePose(int bone)
		{
			if (!_workingRig.IsThere(bone)) return;

			bool hasLastBase = TryGetLastExternalBase(bone, out var lastBase);

			var current = ReadBoneRotation(bone);
			char path;
			Quaternion chosen;

			if (hasLastBase && !_workingRig.WasPosed(bone))
			{


				chosen = lastBase;
				SetResolveBase(bone, chosen);
				path = 'A';
			}
			else
			{


				chosen = current;
				SetResolveBase(bone, chosen);
				SetLastExternalBase(bone, chosen);
				path = 'B';
			}
			_workingRig.MarkWritten(bone);
			_workingRig.Store[bone].BasePath = path;

#if UNITY_EDITOR
			var headSnapshotProbe = new ProsodyHeadComposerSnapshot
			{
				BoneCurrent = current,
				BasePosePath = path,
				BasePoseUsed = chosen,
				LastWrittenObserved = TryGetLastWritten(bone, out var lastWritten) ? lastWritten : Quaternion.identity,
			};
			ProsodyHeadProbeBridge.Active?.TryRecordSnapshot(_workingRig.TransformOf(bone), in headSnapshotProbe);
#endif
		}





		private void SnapshotBucketBonePoses(int firstBucketKey, int bucketCount)
		{
			for (int i = 0; i < bucketCount; i++)
			{
				if (!_boneBuckets.TryGetValue(firstBucketKey + i, out var bucket)) continue;
				foreach (var kvp in bucket)
					SnapshotBonePose(kvp.Key);
			}
			if (_carryBones != null)
				foreach (var kvp in _carryBones)
					SnapshotBonePose(kvp.Key);
		}


























		internal bool ApplyAnimatorInterpBeforeKernel()
		{
			WaitForSolve();
			_workingRig.Open();
			try { return FeedAnimatorInterp(); }
			catch { _workingRig.Abandon(); throw; }
			finally { _workingRig.Close(); }
		}




		private bool _animatorHeld;
		private bool _heldAnimatorFixed;
		private float _heldFixedTime;
		private float _heldTime;

		[MainThreadOnly]
		internal void HoldAnimatorReadings()
		{
			FaceCueMainThread.Require();
			_heldAnimatorFixed = AnimatorRunsFixed();
			_heldFixedTime = Time.fixedTime;
			_heldTime = Time.time;
			_animatorHeld = true;
		}

		internal void ReleaseAnimatorReadings() => _animatorHeld = false;

		[MainThreadOnly]
		private bool AnimatorRunsFixed()
		{
			FaceCueMainThread.Require();
			if (_associatedAnimator == null) return false;

#if UNITY_2023_1_OR_NEWER
			return _associatedAnimator.updateMode == AnimatorUpdateMode.Fixed;
#else
			return _associatedAnimator.updateMode == AnimatorUpdateMode.AnimatePhysics;
#endif
		}


		[MainThreadOnly]
		private static float FixedTimeNow()
		{
			FaceCueMainThread.Require();
			return Time.fixedTime;
		}

		[MainThreadOnly]
		private static float TimeNow()
		{
			FaceCueMainThread.Require();
			return Time.time;
		}

		private bool FeedAnimatorInterp()
		{
			if (!(_animatorHeld ? _heldAnimatorFixed : AnimatorRunsFixed())) return false;

			float fixedNow = _animatorHeld ? _heldFixedTime : FixedTimeNow();
			bool fixedEdge;
			if (!_lastFixedTimeForInterpInitialized)
			{
				_lastFixedTimeForInterpInitialized = true;
				_lastFixedTimeForInterp = fixedNow;
				fixedEdge = true;
			}
			else
			{
				fixedEdge = fixedNow > _lastFixedTimeForInterp + 1e-6f;
				if (fixedEdge) _lastFixedTimeForInterp = fixedNow;
			}

			if (fixedEdge)
			{
				_prevAnimTime = _curAnimTime;
				_curAnimTime = fixedNow;





				for (int index = 0, count = _workingRig.Count; index < count; index++)
				{
					if ((_workingRig.Store[index].Has & BoneRecordBits.LastWritten) == 0) continue;
					if (!_workingRig.IsThere(index)) continue;





					if (!_workingRig.WasPosed(index)) continue;
					var currentBone = ReadBoneRotation(index);

					ref BoneRecord animated = ref _workingRig.Store[index];
					if ((animated.Has & BoneRecordBits.AnimatorCurrent) != 0)
					{
						animated.AnimatorPrevious = animated.AnimatorCurrent;
						animated.Has |= BoneRecordBits.AnimatorPrevious;
					}
					animated.AnimatorCurrent = currentBone;
					animated.Has |= BoneRecordBits.AnimatorCurrent;
				}
			}




			float span = _curAnimTime - _prevAnimTime;
			if (span <= 1e-9f) return false;

			float frac = ((_animatorHeld ? _heldTime : TimeNow()) - _prevAnimTime) / span;

			bool wrote = false;
			for (int index = 0, count = _workingRig.Count; index < count; index++)
			{
				BoneRecordBits has = _workingRig.Store[index].Has;
				if ((has & BoneRecordBits.AnimatorPrevious) == 0 || (has & BoneRecordBits.AnimatorCurrent) == 0) continue;
				if (!_workingRig.IsThere(index)) continue;
				Quaternion prev = _workingRig.Store[index].AnimatorPrevious, cur = _workingRig.Store[index].AnimatorCurrent;


				PoseBoneRotation(index, Quaternion.SlerpUnclamped(prev, cur, frac));
				wrote = true;
			}
			return wrote;
		}








		internal System.Action<Transform, string, Quaternion, Quaternion> BoneQueueTap;


		internal char DiagLastBasePath(Transform bone)
			=> bone != null && _workingRig.IndexOf(bone) is int index && index >= 0 ? _workingRig.Store[index].BasePath : '\0';

		private void InvokeBoneQueueTap(Transform bone, List<BoneContribution> list,
			Quaternion basePose, Quaternion result)
		{
			var sb = new System.Text.StringBuilder(64);
			for (int i = 0; i < list.Count; i++)
			{
				var c = list[i];
				if (i > 0) sb.Append('|');
				sb.Append(c.Mode == BoneChannelMode.Target ? 'T' : 'D').Append(':');
				sb.Append(SourceTag(c.SourceId)).Append(':');
				sb.Append(c.Weight.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture));
			}
			BoneQueueTap(bone, sb.ToString(), basePose, result);
		}


		private static string SourceTag(int id)
		{
			System.Span<char> c = stackalloc char[4];
			for (int i = 0; i < 4; i++)
			{
				int b = (id >> (8 * (3 - i))) & 0xFF;
				if (b < 0x20 || b > 0x7E) return id.ToString("X8");
				c[i] = (char)b;
			}
			return new string(c);
		}











		private const float ClaimingTargetWeightEpsilon = 1e-4f;














		private static bool HasFullWeightTarget(List<BoneContribution> list)
		{
			for (int i = 0; i < list.Count; i++)
				if (list[i].Mode == BoneChannelMode.Target && list[i].Weight >= 1f) return true;
			return false;
		}

		private bool ReleasingWithoutTarget(int bone, List<BoneContribution> list)
		{
			if (!TryGetClaim(bone, out var claim)) return false;
			if (claim.Phase != BoneClaimPhase.Releasing) return false;
			for (int i = 0; i < list.Count; i++)
				if (list[i].Mode == BoneChannelMode.Target
					&& list[i].Weight > ClaimingTargetWeightEpsilon) return false;
			return true;
		}

		private void ResolveBones()
		{
			ClearResolvedOutright();
			if (_boneContributions.Count == 0) return;

			try
			{
				foreach (var kvp in _boneContributions)
				{
					int bone = kvp.Key;
					var list = kvp.Value;
					if (!_workingRig.IsThere(bone) || list.Count == 0) continue;

					if (_contentStampCapture)
					{
						for (int i = 0; i < list.Count; i++)
						{
							var c = list[i];
							if (!_boneStampsCur.TryGetValue(c.SourceId, out var s) ||
							    c.ContentOrdinal >= s.Ordinal)
								_boneStampsCur[c.SourceId] = new ContentStamp(c.ContentOrdinal, c.ContentTime);
						}
					}

					TryGetResolveBase(bone, out var basePose);
					var result = _boneBlender.Blend(basePose, list);
					if (BoneQueueTap != null) InvokeBoneQueueTap(_workingRig.TransformOf(bone), list, basePose, result);
					WriteBoneRotation(bone, result);
					SetLastWritten(bone, result);
					SetResolveWrite(bone, result);



					var resolveDelta = Quaternion.Inverse(basePose) * result;
					SetResolveDelta(bone, resolveDelta);








					if (!ReleasingWithoutTarget(bone, list))
					{
						SetHeldWrite(bone, result);
						SetHeldDelta(bone, resolveDelta);
						RefreshClaim(bone, scriptOnly: OnlyScriptSources(list));

						if (DisplaySmoothingCapture != null && _boneBlender is SimpleBoneBlender
							&& HasFullWeightTarget(list))
							AddResolvedOutright(bone);
					}

#if UNITY_EDITOR
					ProsodyHeadProbeBridge.Active?.TryRecordResolve(_workingRig.TransformOf(bone), result);
#endif
				}
			}
			finally
			{








				if (!_retainConsumedBucket)
				{
					foreach (var kvp in _boneContributions)
					{
						var list = kvp.Value;
						list.Clear();
						_bonePushListPool.Return(list);
					}
					_boneContributions.Clear();
				}
				if (!_compositeFrameActive) RetireResolveBases();
			}
		}
	}
}
