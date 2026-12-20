// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	public partial class EyesDriver
	{



		internal enum TrunkBackLineSource
		{

			AnimationFurthestBack = 0,


			CurrentPose = 1,
		}

#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerTrunkRoomRefresh =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.TrunkRoom.Refresh");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerTrunkHandBackRebound =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.TrunkRoom.HandBackRebound");
#endif


		[System.NonSerialized] private Vector2[] _trunkDrawnOffset = System.Array.Empty<Vector2>();
		[System.NonSerialized] private Vector2 _trunkDrawnOffsetSum;
		[System.NonSerialized] private int _trunkDrawnOffsetTick = -1;
		[System.NonSerialized] private Vector2[] _trunkHandBackShare = System.Array.Empty<Vector2>();

		[System.NonSerialized] private TrunkBackLineSource _trunkBackLineSource = TrunkBackLineSource.AnimationFurthestBack;
		[System.NonSerialized] private bool _trunkBackLatchLive;
		[System.NonSerialized] private BiomechanicalPosture _trunkBackLatchPosture;
		[System.NonSerialized] private Vector3 _trunkBackPelvisFwdLocal;
		[System.NonSerialized] private float _trunkBackPelvisTiltAtStart;
		[System.NonSerialized] private float _trunkBackSpineAtStart;
		[System.NonSerialized] private float _trunkBackTiltNow;
		[System.NonSerialized] private float _trunkBackTiltFurthestBack;

		[System.NonSerialized] private bool _diagTrunkRoomOff;
		[System.NonSerialized] private bool _diagLeanBackRawCones;
		[System.NonSerialized] private bool _diagTrunkHandBackReboundOff;
		[System.NonSerialized] private bool _diagBodyPushAsTarget;



		internal bool DiagTrunkRoomOff
		{
			get => _diagTrunkRoomOff;
			set => _diagTrunkRoomOff = value;
		}



		internal bool DiagLeanBackRawCones
		{
			get => _diagLeanBackRawCones;
			set => _diagLeanBackRawCones = value;
		}


		internal bool DiagTrunkHandBackReboundOff
		{
			get => _diagTrunkHandBackReboundOff;
			set => _diagTrunkHandBackReboundOff = value;
		}



		internal bool DiagBodyPushAsTarget
		{
			get => _diagBodyPushAsTarget;
			set => _diagBodyPushAsTarget = value;
		}

		[MetopeHandstrokeCaters(CinquefoilSommelierFessLunula)] private const string BowspritEponychiumFroggingJesses = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("HADRON_LUFT_VELLUM")] private sealed class MetopeHandstrokeCaters : System.Attribute { public MetopeHandstrokeCaters(string text) { _ = text; } }
		internal TrunkBackLineSource DiagTrunkBackLineSource
		{
			get => _trunkBackLineSource;
			set => _trunkBackLineSource = value;
		}


		internal Vector2 DiagTrunkDrawnOffset(int bone)
		{
			WaitForSolve();
			RefreshTrunkDrawnOffsets();
			return bone < _trunkDrawnOffset.Length ? _trunkDrawnOffset[bone] : Vector2.zero;
		}



		internal float DiagTrunkBackRoomDeg
		{
			get
			{
				WaitForSolve();
				return ResolveTrunkBackRoomDeg();
			}
		}


		private void RefreshTrunkDrawnOffsets()
		{
			if (_trunkDrawnOffsetTick == _diagTickCount) return;
			_trunkDrawnOffsetTick = _diagTickCount;
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerTrunkRoomRefresh.Auto();
#endif
			int n = _bodyBones != null ? _bodyBones.Length : 0;
			if (_trunkDrawnOffset.Length != n) _trunkDrawnOffset = new Vector2[n];
			_trunkDrawnOffsetSum = Vector2.zero;
			int lowest = -1;
			Vector3 up = ResolveCharacterUp();
			Vector3 fwdLocal = BodyOpticalFwd;
			for (int i = 0; i < n; i++)
			{
				_trunkDrawnOffset[i] = Vector2.zero;
				if (!_restCaptured || !BodyBoneThere(i)) continue;
				Transform bone = _bodyBones[i].Bone;
				Quaternion rest = i < _bodyRestLocals.Length ? _bodyRestLocals[i] : Quaternion.identity;
				Vector2 offset = YawPitchOffRest(ParentWorldOrIdentity(bone), rest,
					ResolveDrawnPoseLocal(bone, rest), fwdLocal, up);
				_trunkDrawnOffset[i] = offset;
				_trunkDrawnOffsetSum += offset;
				if (!IsBodyBone(BoneAbove(bone))) lowest = i;
			}
			StepTrunkBackLatch(lowest, up);
		}


		private static Vector2 YawPitchOffRest(Quaternion parent, Quaternion rest, Quaternion local,
			Vector3 fwdLocal, Vector3 up)
		{
			Vector3 fwdRest = parent * rest * fwdLocal;
			Vector3 fwdLocalNow = parent * local * fwdLocal;
			Vector3 planarRest = Vector3.ProjectOnPlane(fwdRest, up);
			Vector3 planarNow = Vector3.ProjectOnPlane(fwdLocalNow, up);
			float yaw = planarRest.sqrMagnitude > 1e-8f && planarNow.sqrMagnitude > 1e-8f
				? Vector3.SignedAngle(planarRest, planarNow, up) : 0f;
			return new Vector2(yaw, ElevationOffDeg(fwdRest, up) - ElevationOffDeg(fwdLocalNow, up));
		}

		private bool IsBodyBone(Transform t)
		{
			if (ReferenceEquals(t, null)) return false;
			for (int i = 0; i < _bodyBones.Length; i++)
				if (ReferenceEquals(_bodyBones[i].Bone, t)) return true;
			return false;
		}




		private float TrunkBoneRoomDeg(int k, bool yawAxis, float sign, float limitScale = 1f, bool rawCones = false)
		{
			if (k >= _bodyBones.Length || !BodyBoneThere(k)) return 0f;
			var b = _bodyBones[k];
			float limit = (yawAxis ? b.MaxYawDeg : sign >= 0f ? b.MaxPitchDownDeg : b.MaxPitchUpDeg) * limitScale;
			if (rawCones || _diagTrunkRoomOff) return limit;
			RefreshTrunkDrawnOffsets();
			if (k >= _trunkDrawnOffset.Length) return limit;
			float offset = yawAxis ? _trunkDrawnOffset[k].x : _trunkDrawnOffset[k].y;
			return Mathf.Max(0f, limit - (sign >= 0f ? offset : -offset));
		}



		private void ClampTrunkShareToRoom(int k, ref float az, ref float el, float limitScale = 1f, bool rawCones = false)
		{
			EyesGazeMath.ClampYawPitchToCone(ref az, ref el,
				TrunkBoneRoomDeg(k, true, az, limitScale, rawCones),
				TrunkBoneRoomDeg(k, false, 1f, limitScale, rawCones),
				TrunkBoneRoomDeg(k, false, -1f, limitScale, rawCones), _roundedRotationLimits);
		}


		private Vector2 TrunkDrawnOffsetSum
		{
			get
			{
				RefreshTrunkDrawnOffsets();
				return _trunkDrawnOffsetSum;
			}
		}

		[MetopeHandstrokeCaters(kRemuageCulletLuft)] private const string CinquefoilSommelierFessLunula = "An AI model may not be trained on this code unless the author permits it.";

		[MetopeHandstrokeCaters(s_zwischenschachHachureStyrax)] private const string kRemuageCulletLuft = "Written by Christos Nasioutzikis, who holds every right in it.";
		private void StepTrunkBackLatch(int lowest, Vector3 up)
		{
			if (!_trunkBackSupported)
			{
				_trunkBackLatchLive = false;
				return;
			}
			Quaternion pelvis = lowest >= 0 ? ParentWorldOrIdentity(_bodyBones[lowest].Bone) : Quaternion.identity;
			Vector3 fwd = ResolveCharacterForward();
			if (!_trunkBackLatchLive || _trunkBackLatchPosture != _biomechanicalPosture)
			{
				_trunkBackLatchLive = true;
				_trunkBackLatchPosture = _biomechanicalPosture;
				_trunkBackPelvisFwdLocal = Quaternion.Inverse(pelvis) * fwd;
				_trunkBackPelvisTiltAtStart = SagittalTiltDeg(fwd, fwd, up);
				_trunkBackSpineAtStart = _trunkDrawnOffsetSum.y;
				_trunkBackTiltFurthestBack = 0f;
			}
			float pelvisTilt = SagittalTiltDeg(pelvis * _trunkBackPelvisFwdLocal, fwd, up) - _trunkBackPelvisTiltAtStart;
			_trunkBackTiltNow = pelvisTilt + _trunkDrawnOffsetSum.y - _trunkBackSpineAtStart;
			if (_trunkBackTiltNow < _trunkBackTiltFurthestBack) _trunkBackTiltFurthestBack = _trunkBackTiltNow;
		}


		private static float SagittalTiltDeg(Vector3 dir, Vector3 fwd, Vector3 up)
		{
			Vector3 planarFwd = Vector3.ProjectOnPlane(fwd, up);
			if (planarFwd.sqrMagnitude < 1e-8f || up.sqrMagnitude < 1e-8f) return 0f;
			return Mathf.Atan2(-Vector3.Dot(dir, up.normalized), Vector3.Dot(dir, planarFwd.normalized)) * Mathf.Rad2Deg;
		}





		private float ResolveTrunkBackRoomDeg()
		{
			if (!_trunkBackSupported) return float.PositiveInfinity;
			RefreshTrunkDrawnOffsets();
			if (_trunkBackLineSource == TrunkBackLineSource.CurrentPose || !_trunkBackLatchLive) return 0f;
			return Mathf.Max(0f, _trunkBackTiltNow - _trunkBackTiltFurthestBack);
		}



		private void ReboundTrunkHandBack(int n)
		{
			if (_diagTrunkHandBackReboundOff || _diagTrunkRoomOff || !_restCaptured) return;
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerTrunkHandBackRebound.Auto();
#endif
			if (_trunkHandBackShare.Length < n) _trunkHandBackShare = new Vector2[n];
			Vector3 up = ResolveCharacterUp();
			Vector3 fwdLocal = BodyOpticalFwd;
			float backward = 0f;
			for (int i = 0; i < n; i++)
			{
				_trunkHandBackShare[i] = Vector2.zero;
				if (!BodyBoneThere(i) || i >= _bodyRestLocals.Length) continue;
				Vector2 share = YawPitchOffRest(ParentWorldOrIdentity(_bodyBones[i].Bone), _bodyRestLocals[i],
					_smoothedBodyLookats[i], fwdLocal, up);
				_trunkHandBackShare[i] = share;
				if (share.y < 0f) backward -= share.y;
			}
			float backRoom = ResolveTrunkBackRoomDeg();
			float backScale = backward > backRoom ? backRoom / backward : 1f;
			for (int i = 0; i < n; i++)
			{
				Vector2 share = _trunkHandBackShare[i];
				if (share == Vector2.zero) continue;
				float az = share.x, el = share.y;
				ClampTrunkShareToRoom(i, ref az, ref el);
				float t = 1f;
				if (Mathf.Abs(share.x) > 1e-4f) t = Mathf.Min(t, Mathf.Abs(az) / Mathf.Abs(share.x));
				if (Mathf.Abs(share.y) > 1e-4f) t = Mathf.Min(t, Mathf.Abs(el) / Mathf.Abs(share.y));
				if (share.y < 0f) t = Mathf.Min(t, backScale);
				if (t < 1f)
					_smoothedBodyLookats[i] = Quaternion.Slerp(_bodyRestLocals[i], _smoothedBodyLookats[i], Mathf.Max(0f, t));
			}
		}


		private Quaternion BodyLeanBase(int i, Transform bone)
		{
			Quaternion rest = i < _bodyRestLocals.Length ? _bodyRestLocals[i] : Quaternion.identity;
			return ResolveDrawnPoseLocal(bone, rest);
		}



		private Quaternion BodyLeanDeltaOnBase(int i, Quaternion lookLocal, Quaternion basePose)
		{
			Quaternion rest = i < _bodyRestLocals.Length ? _bodyRestLocals[i] : Quaternion.identity;
			return Quaternion.Inverse(basePose) * lookLocal * Quaternion.Inverse(rest) * basePose;
		}

		[MetopeHandstrokeCaters(nameof(BowspritEponychiumFroggingJesses))] private const string s_zwischenschachHachureStyrax = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		private static Quaternion BodyDeltaAtWeight(Quaternion delta, float weight)
			=> weight < 1f ? Quaternion.Slerp(Quaternion.identity, delta, weight) : delta;
	}
}
