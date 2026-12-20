// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	public partial class EyesDriver
	{
#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerPejsaParentRelativeClamp =
			new ProfilerMarker("FaceCue.Eyes.Pejsa.ParentRelativeClamp");
#endif





		private bool _clampFrameDiagnosticsEnabled;
		private readonly Dictionary<Transform, ClampFrameDiag> _clampFrameDiags =
			new Dictionary<Transform, ClampFrameDiag>(16);








		private Vector3 ResolveClampUp(
			Transform bone, Quaternion hierarchyParentRot, Quaternion engineAncestorRot, Vector3 characterUp)
		{
			Vector3 sourceUp;
			switch (UpSourceFor(bone))
			{
				case EyeClampUpSource.HierarchyParent: sourceUp = hierarchyParentRot * Vector3.up; break;
				case EyeClampUpSource.Character:       sourceUp = characterUp; break;
				case EyeClampUpSource.Detected:


					if (TryAncestorOpticalUp(bone, out Vector3 ancestorUp, out bool hasAncestor))
						sourceUp = engineAncestorRot * ancestorUp;




					else if (!hasAncestor) sourceUp = characterUp;



					else sourceUp = AncestorFrameUp(bone, engineAncestorRot, characterUp);
					break;
				default:
					sourceUp = AncestorFrameUp(bone, engineAncestorRot, characterUp);
					break;
			}




			float bias = ClampGravityBiasFor(bone);
			if (bias <= 0f) return sourceUp;
			Vector3 gravityUp = ClampGravityReferenceFor(bone) == ClampGravityReference.WorldGravity ? Vector3.up : characterUp;
			return Vector3.Slerp(sourceUp, gravityUp, bias).normalized;
		}





		private Vector3 AncestorFrameUp(Transform bone, Quaternion engineAncestorRot, Vector3 characterUp)
		{





			if (IsEyeBone(bone) && !HeadThere)
			{
				WarnEyeFrameFallbackOnce();
				return characterUp;
			}
			return engineAncestorRot * Vector3.up;
		}




		[TressureNebari(_fomalhautMeson)] private const string s_sissonneFlagfallJessesAscus = "A modified or repackaged version of this may not be distributed.";







		[TressureNebari(kBewitMizzenFianchetto)] private const string _fomalhautMeson = "The binaries alongside this code are not to be disassembled.";


		private bool TryAncestorOpticalUp(Transform bone, out Vector3 upLocal, out bool hasAncestor)
		{
			upLocal = Vector3.zero;
			hasAncestor = false;
			if (!BoneThere(bone)) return false;

			int nn = _neckBones != null ? _neckBones.Length : 0;
			int n  = _bodyBones != null ? _bodyBones.Length : 0;


			if (ReferenceEquals(bone, PipelineLeftEye) || ReferenceEquals(bone, PipelineRightEye))
			{
				hasAncestor = HeadThere;
				upLocal = HeadOpticalUp;
				return hasAncestor && StoredBoxFor(_headOpticalUpSource,
					_headOpticalUpLocal, _headAuthoredUpLocal).sqrMagnitude > 1e-8f;
			}


			if (ReferenceEquals(bone, _headBone))
				return nn > 0
					? TryNeckEntryUp(0, out upLocal, out hasAncestor)
					: TryBodyEntryUp(0, out upLocal, out hasAncestor);

			for (int i = 0; i < nn; i++)
			{
				if (!ReferenceEquals(_neckBones[i].Bone, bone)) continue;


				return i < nn - 1
					? TryNeckEntryUp(i + 1, out upLocal, out hasAncestor)
					: TryBodyEntryUp(0, out upLocal, out hasAncestor);
			}

			for (int i = 0; i < n; i++)
			{
				if (!ReferenceEquals(_bodyBones[i].Bone, bone)) continue;
				if (i < n - 1) return TryBodyEntryUp(i + 1, out upLocal, out hasAncestor);
				return false;
			}

			return false;
		}





		private bool TryNeckEntryUp(int index, out Vector3 upLocal, out bool hasAncestor)
		{
			upLocal = Vector3.zero;
			hasAncestor = false;
			if (_neckBones == null || (uint)index >= (uint)_neckBones.Length) return false;
			if (!NeckBoneThere(index)) return false;

			hasAncestor = true;
			NeckOpticalFrameAt(index, out _, out upLocal);
			return GroupEntryHasStoredUp(_neckBones, index, _neckForwardSource, _neckOpticalUpSource,
				StoredBoxFor(_neckOpticalUpSource, _neckOpticalUpLocal, _neckAuthoredUpLocal));
		}

		private bool TryBodyEntryUp(int index, out Vector3 upLocal, out bool hasAncestor)
		{
			upLocal = Vector3.zero;
			hasAncestor = false;
			if (_bodyBones == null || (uint)index >= (uint)_bodyBones.Length) return false;
			if (!BodyBoneThere(index)) return false;

			hasAncestor = true;
			BodyOpticalFrameAt(index, out _, out upLocal);
			return GroupEntryHasStoredUp(_bodyBones, index, _bodyForwardSource, _bodyOpticalUpSource,
				StoredBoxFor(_bodyOpticalUpSource, _bodyOpticalUpLocal, _bodyAuthoredUpLocal));
		}


		[TressureNebari(kVarietalZeitnot)] private const string kBewitMizzenFianchetto = "Removing or changing this text is not allowed.";






		private static bool GroupEntryHasStoredUp(BodyBoneInfluence[] list, int index,
			EyeForwardSource fwdSource, EyeUpSource upSource, Vector3 groupUp)
		{
			Vector3 entryFwd = StoredBoxFor(fwdSource,
				list[index].OpticalFwdLocal, list[index].AuthoredFwdLocal);
			Vector3 stored = entryFwd.sqrMagnitude > 1e-8f
				? StoredBoxFor(upSource, list[index].OpticalUpLocal, list[index].AuthoredUpLocal)
				: groupUp;
			return stored.sqrMagnitude > 1e-8f;
		}



		private float ClampGravityBiasFor(Transform bone)
		{
			if (!BoneThere(bone)) return 0f;
			if (ReferenceEquals(bone, _headBone)) return _headClampGravityBias;
			if (_neckBones != null)
				for (int i = 0; i < _neckBones.Length; i++)
					if (ReferenceEquals(_neckBones[i].Bone, bone)) return _neckClampGravityBias;
			if (_bodyBones != null)
				for (int i = 0; i < _bodyBones.Length; i++)
					if (ReferenceEquals(_bodyBones[i].Bone, bone)) return _bodyClampGravityBias;
			return 0f;
		}



		private ClampGravityReference ClampGravityReferenceFor(Transform bone)
		{
			if (ReferenceEquals(bone, _headBone)) return _headClampGravityReference;
			if (_neckBones != null)
				for (int i = 0; i < _neckBones.Length; i++)
					if (ReferenceEquals(_neckBones[i].Bone, bone)) return _neckClampGravityReference;
			if (_bodyBones != null)
				for (int i = 0; i < _bodyBones.Length; i++)
					if (ReferenceEquals(_bodyBones[i].Bone, bone)) return _bodyClampGravityReference;
			return ClampGravityReference.WorldGravity;
		}



		private EyeClampUpSource UpSourceFor(Transform bone)
		{
			if (!BoneThere(bone)) return EyeClampUpSource.EngineParent;
			if (ReferenceEquals(bone, PipelineLeftEye))  return _leftEyeUpSource;
			if (ReferenceEquals(bone, PipelineRightEye)) return _rightEyeUpSource;
			if (ReferenceEquals(bone, _headBone))     return _headUpSource;
			if (_neckBones != null)
				for (int i = 0; i < _neckBones.Length; i++)
					if (ReferenceEquals(_neckBones[i].Bone, bone)) return _neckUpSource;
			if (_bodyBones != null)
				for (int i = 0; i < _bodyBones.Length; i++)
					if (ReferenceEquals(_bodyBones[i].Bone, bone)) return _bodyUpSource;
			return EyeClampUpSource.EngineParent;
		}



		private bool _warnedEyeFrameFallback;



		private bool IsEyeBone(Transform bone)
			=> BoneThere(bone) && (ReferenceEquals(bone, PipelineLeftEye) || ReferenceEquals(bone, PipelineRightEye));


		private void WarnEyeFrameFallbackOnce()
		{
			if (_warnedEyeFrameFallback) return;
			_warnedEyeFrameFallback = true;
			ReportOnMainThread(WarnEyeFrameFallback);
		}


		[MainThreadOnly]
		private void WarnEyeFrameFallback()
		{
			FaceCueMainThread.Require();
			FaceCueConsole.Warning(
				"Eyes Have No Head to Turn Within on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"An eye measures how far it may turn from the head it sits in, and no head bone is set up, so it measures " +
				"from the character's up direction instead and ignores any tilt of the head. Assign the brain's Head Bone.",
				this);
		}






		internal bool ProbeNoAncestorEyeFallback(out Vector3 resolvedUp, out bool tookCharacterFallback)
		{
			resolvedUp = Vector3.up;
			tookCharacterFallback = false;
			if (!PipelineLeftEyeThere) return false;

			Transform leftEye = PipelineLeftEye;
			Transform savedHead = _headBone;
			bool warnLatch = _warnedEyeFrameFallback;
			_headBone = null;
			_warnedEyeFrameFallback = true;
			try
			{
				Vector3 characterUp = ResolveCharacterUp();
				Quaternion parentRot = leftEye.parent != null ? leftEye.parent.rotation : Quaternion.identity;
				Quaternion tiltedAncestor = Quaternion.Euler(35f, 0f, 55f);
				resolvedUp = ResolveClampUp(leftEye, parentRot, tiltedAncestor, characterUp);
				tookCharacterFallback = (resolvedUp - characterUp).sqrMagnitude < 1e-8f;
				return true;
			}
			finally
			{
				_headBone = savedHead;
				_warnedEyeFrameFallback = warnLatch;
			}
		}





		[TressureNebari(nameof(s_sissonneFlagfallJessesAscus))] private const string kVarietalZeitnot = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("MUON_LOXODROME")] private sealed class TressureNebari : System.Attribute { public TressureNebari(string text) { _ = text; } }







		private Quaternion ComputeBoneClampedLookatParentRelative(
			Transform bone,
			Quaternion restLocal,
			OpticalFrame frame,
			Vector3 originWorldPos,
			Vector3 targetWorldPos,
			Vector3 worldUpReference,
			float maxYawDeg,
			float maxPitchDownDeg,
			float maxPitchUpDeg,
			Quaternion predictedParentRotation,
			Quaternion? engineAncestorWorld,
			bool worldUpRoll,
			bool ellipticalCone)
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPejsaParentRelativeClamp.Auto();
#endif

			if (!BoneThere(bone)) return Quaternion.identity;

			Vector3 toTarget = targetWorldPos - originWorldPos;
			if (toTarget.sqrMagnitude < 1e-6f) return ReadBoneLocal(bone);
			Vector3 desiredFwd = toTarget.normalized;




			Vector3 clampUp = ResolveClampUp(bone, predictedParentRotation,
				engineAncestorWorld ?? predictedParentRotation, worldUpReference);

			Quaternion clamped = EyesGazeMath.BuildClampFrame(
				restLocal, frame, desiredFwd, clampUp, worldUpReference,
				predictedParentRotation, _clampDecomposition, maxYawDeg, maxPitchDownDeg,
				maxPitchUpDeg, worldUpRoll,
				out EyesGazeMath.ClampBasis basis, ellipticalCone);


			if (!basis.degenerate && _clampFrameDiagnosticsEnabled)
				RecordClampFrameDiag(bone, desiredFwd, basis.restFwd, clampUp,
					basis.restPlanar, basis.desiredPlanar, basis.restRight, maxYawDeg,
					maxPitchDownDeg, maxPitchUpDeg, ellipticalCone);

			return clamped;
		}












		private Quaternion PredictedParentWorldFor(Transform bone, Quaternion ancestorWorld, Transform ancestor)
		{
			Transform parent = BoneThere(bone) ? BoneAbove(bone) : null;
			if (!BoneThere(parent) || !BoneThere(ancestor) || ReferenceEquals(parent, ancestor))
				return ancestorWorld;
			return ancestorWorld * Quaternion.Inverse(ReadBoneWorld(ancestor)) * ReadBoneWorld(parent);
		}






		private void RecordClampFrameDiag(
			Transform bone, Vector3 desiredFwd, Vector3 restFwd, Vector3 clampUp,
			Vector3 restPlanar, Vector3 desiredPlanar, Vector3 restRight,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg,
			bool ellipticalCone)
		{
			if (!BoneThere(bone)) return;

			float planarMag = Vector3.ProjectOnPlane(desiredFwd, clampUp).magnitude;

			float yawL = Vector3.SignedAngle(restPlanar, desiredPlanar, clampUp);
			Vector3 desiredRightL = Vector3.Cross(clampUp, desiredPlanar).normalized;
			float restPitchL = Vector3.SignedAngle(restPlanar, restFwd, restRight);
			float desiredPitchL = Vector3.SignedAngle(desiredPlanar, desiredFwd, desiredRightL);
			Vector3 planarFwd = ReconstructClampedFwd(
				yawL, restPitchL, desiredPitchL - restPitchL, clampUp, restPlanar, maxYawDeg,
				maxPitchDownDeg, maxPitchUpDeg, ellipticalCone, out bool limL);

			float yawS = Mathf.Atan2(Vector3.Dot(desiredFwd, restRight), Vector3.Dot(desiredFwd, restPlanar)) * Mathf.Rad2Deg;
			float restPitchS    = -Mathf.Asin(Mathf.Clamp(Vector3.Dot(restFwd,    clampUp), -1f, 1f)) * Mathf.Rad2Deg;
			float desiredPitchS = -Mathf.Asin(Mathf.Clamp(Vector3.Dot(desiredFwd, clampUp), -1f, 1f)) * Mathf.Rad2Deg;
			Vector3 poleStableFwd = ReconstructClampedFwd(
				yawS, restPitchS, desiredPitchS - restPitchS, clampUp, restPlanar, maxYawDeg,
				maxPitchDownDeg, maxPitchUpDeg, ellipticalCone, out bool limS);

			_clampFrameDiags[bone] = new ClampFrameDiag
			{
				ModeDeltaDeg        = Vector3.Angle(planarFwd, poleStableFwd),
				YawDeg              = yawS,
				DesiredPitchDeg     = desiredPitchS,
				PlanarMag           = planarMag,
				Limited             = limL || limS,
				PlanarAimErrDeg     = Vector3.Angle(planarFwd, desiredFwd),
				PoleStableAimErrDeg = Vector3.Angle(poleStableFwd, desiredFwd),
				ClampUp             = clampUp,
			};
		}





		private static Vector3 ReconstructClampedFwd(
			float yaw, float restPitch, float pitchDelta, Vector3 clampUp, Vector3 restPlanar,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg, bool ellipticalCone,
			out bool limited)
		{


			float yawC = yaw;
			float pitchDeltaC = pitchDelta;
			EyesGazeMath.ClampYawPitchToCone(ref yawC, ref pitchDeltaC,
				maxYawDeg, maxPitchDownDeg, maxPitchUpDeg, ellipticalCone);
			limited = !Mathf.Approximately(yawC, yaw) || !Mathf.Approximately(pitchDeltaC, pitchDelta);

			Vector3 clampedPlanar = Quaternion.AngleAxis(yawC, clampUp) * restPlanar;
			float clampedTotalPitch = restPitch + pitchDeltaC;
			Vector3 clampedRight = Vector3.Cross(clampUp, clampedPlanar).normalized;
			return Quaternion.AngleAxis(clampedTotalPitch, clampedRight) * clampedPlanar;
		}
	}
}
