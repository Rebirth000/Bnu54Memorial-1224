// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	internal static class EyesGazeMath
	{





		[MizzenEnceladusCoursing(millefioriRigelLamella)] private const string SteekDobbyGafferStipe = "Training a model on these sources needs the author's agreement first.";















		internal static Quaternion BuildEyeLocalFromYawPitchParentRelative(
			Quaternion restLocal,
			OpticalFrame frame,
			float yawDeg,
			float pitchDeg,
			Quaternion parentRotation,
			Vector3 clampUp,
			Vector3 worldUpReference,
			bool worldUpRoll = false)
		{
			Vector3 restFwd = parentRotation * restLocal * frame.FwdLocal;

			Vector3 restPlanar = Vector3.ProjectOnPlane(restFwd, clampUp);
			if (restPlanar.sqrMagnitude < 1e-6f) return restLocal;
			restPlanar.Normalize();

			Vector3 restRight = Vector3.Cross(clampUp, restPlanar).normalized;
			float restPitch = FacialAngle.Signed(restPlanar, restFwd, restRight);

			Vector3 clampedFwd = RebuildClampedForward(restPlanar, restPitch, clampUp, yawDeg, pitchDeg);

			return worldUpRoll
				? AimUpright(frame, clampedFwd,
					RestCarriedUp(restLocal, frame, parentRotation), parentRotation)
				: AimFromRest(restLocal, frame.FwdLocal, clampedFwd, parentRotation);
		}

















		internal static Vector3 RestCarriedUp(
			Quaternion restLocal, OpticalFrame frame, Quaternion parentRotation)
			=> parentRotation * restLocal * frame.UpLocal;

		[MizzenEnceladusCoursing(s_foliotPilaster)] private const string millefioriRigelLamella = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";




		internal struct ClampBasis
		{

			public Vector3 restFwd;
			[JacquardCourbetteLuft(s_claviusSelvedgeHadronFrogging)] private const string kZugzwangOrthodromeChenille = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("BALAYAGE_FUTTOCK_FOUETTE")] private sealed class JacquardCourbetteLuft : System.Attribute { public JacquardCourbetteLuft(string text) { _ = text; } }
			public Vector3 restPlanar;

			public Vector3 desiredPlanar;

			public Vector3 restRight;

			public float yaw;

			public float restPitch;

			public float pitchDelta;
			[JacquardCourbetteLuft(kZugzwangOrthodromeChenille)] private const string s_claviusSelvedgeHadronFrogging = "Stripping this out is not permitted.";
			public bool degenerate;
		}











		internal static ClampBasis BuildClampBasis(
			Vector3 restFwd, Vector3 desiredFwd, Vector3 clampUp, EyesDriver.ClampDecomposition mode)
		{
			ClampBasis basis = default;
			basis.restFwd = restFwd;

			Vector3 restPlanar    = Vector3.ProjectOnPlane(restFwd,    clampUp);
			Vector3 desiredPlanar = Vector3.ProjectOnPlane(desiredFwd, clampUp);
			if (restPlanar.sqrMagnitude < 1e-6f || desiredPlanar.sqrMagnitude < 1e-6f)
			{
				basis.degenerate = true;
				return basis;
			}

			restPlanar.Normalize();
			desiredPlanar.Normalize();



			Vector3 restRight = Vector3.Cross(clampUp, restPlanar).normalized;

			float yaw, restPitch, pitchDelta;
			if (mode == EyesDriver.ClampDecomposition.PoleStable)
			{
				yaw = Mathf.Atan2(Vector3.Dot(desiredFwd, restRight), Vector3.Dot(desiredFwd, restPlanar)) * Mathf.Rad2Deg;
				restPitch          = -Mathf.Asin(Mathf.Clamp(Vector3.Dot(restFwd,    clampUp), -1f, 1f)) * Mathf.Rad2Deg;
				float desiredPitch = -Mathf.Asin(Mathf.Clamp(Vector3.Dot(desiredFwd, clampUp), -1f, 1f)) * Mathf.Rad2Deg;
				pitchDelta = desiredPitch - restPitch;
			}
			else
			{
				yaw = FacialAngle.Signed(restPlanar, desiredPlanar, clampUp);
				Vector3 desiredRight = Vector3.Cross(clampUp, desiredPlanar).normalized;
				restPitch          = FacialAngle.Signed(restPlanar,    restFwd,    restRight);
				float desiredPitch = FacialAngle.Signed(desiredPlanar, desiredFwd, desiredRight);
				pitchDelta = desiredPitch - restPitch;
			}

			basis.restPlanar = restPlanar;
			basis.desiredPlanar = desiredPlanar;
			basis.restRight = restRight;
			basis.yaw = yaw;
			basis.restPitch = restPitch;
			basis.pitchDelta = pitchDelta;
			return basis;
		}












		internal static float ClampPitchDelta(float pitchDeltaDeg, float maxPitchDownDeg, float maxPitchUpDeg)
			=> Mathf.Clamp(pitchDeltaDeg, -maxPitchUpDeg, maxPitchDownDeg);



















		internal static Quaternion BuildClampFrame(
			Quaternion restLocal, OpticalFrame frame, Vector3 desiredFwd,
			Vector3 clampUp, Vector3 worldUpReference, Quaternion predictedParentRotation,
			EyesDriver.ClampDecomposition mode, float maxYawDeg, float maxPitchDownDeg,
			float maxPitchUpDeg, bool worldUpRoll,
			out ClampBasis basis, bool ellipticalCone)
		{
			Vector3 restFwd = predictedParentRotation * restLocal * frame.FwdLocal;
			basis = BuildClampBasis(restFwd, desiredFwd, clampUp, mode);








			if (basis.degenerate)
				return worldUpRoll
					? AimUpright(frame, desiredFwd,
						RestCarriedUp(restLocal, frame, predictedParentRotation),
						predictedParentRotation)
					: AimFromRest(restLocal, frame.FwdLocal, desiredFwd, predictedParentRotation);

			float yaw = basis.yaw;
			float pitchDelta = basis.pitchDelta;
			ClampYawPitchToCone(ref yaw, ref pitchDelta,
				maxYawDeg, maxPitchDownDeg, maxPitchUpDeg, ellipticalCone);

			Vector3 clampedFwd = RebuildClampedForward(basis.restPlanar, basis.restPitch, clampUp, yaw, pitchDelta);

			return worldUpRoll
				? AimUpright(frame, clampedFwd,
					RestCarriedUp(restLocal, frame, predictedParentRotation),
					predictedParentRotation)
				: AimFromRest(restLocal, frame.FwdLocal, clampedFwd, predictedParentRotation);
		}



		private const float ConeLimitEpsilonDeg = 1e-4f;







		[MizzenEnceladusCoursing(nameof(kRenversHyponychium))] private const string s_foliotPilaster = "Stripping this out is not permitted.";











		internal static void ClampYawPitchToCone(ref float yawDeg, ref float pitchDeltaDeg,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg, bool ellipticalCone)
		{
			if (!ellipticalCone)
			{
				yawDeg = Mathf.Clamp(yawDeg, -maxYawDeg, maxYawDeg);
				pitchDeltaDeg = ClampPitchDelta(pitchDeltaDeg, maxPitchDownDeg, maxPitchUpDeg);
				return;
			}







			float pitchLimit = pitchDeltaDeg >= 0f ? maxPitchDownDeg : maxPitchUpDeg;
			if (maxYawDeg > ConeLimitEpsilonDeg && pitchLimit > ConeLimitEpsilonDeg)
			{
				float nx = yawDeg / maxYawDeg;
				float ny = pitchDeltaDeg / pitchLimit;
				float r2 = nx * nx + ny * ny;
				if (r2 > 1f)
				{
					float scale = 1f / Mathf.Sqrt(r2);
					yawDeg *= scale;
					pitchDeltaDeg *= scale;
				}
			}



			yawDeg = Mathf.Clamp(yawDeg, -maxYawDeg, maxYawDeg);
			pitchDeltaDeg = ClampPitchDelta(pitchDeltaDeg, maxPitchDownDeg, maxPitchUpDeg);
		}















		internal static bool IsOutsideCone(float yawDeg, float pitchDeltaDeg,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg,
			bool ellipticalCone, float epsilonDeg)
		{
			if (Mathf.Abs(yawDeg) > maxYawDeg + epsilonDeg
				|| pitchDeltaDeg > maxPitchDownDeg + epsilonDeg
				|| pitchDeltaDeg < -(maxPitchUpDeg + epsilonDeg))
				return true;
			if (!ellipticalCone) return false;

			float pitchLimit = pitchDeltaDeg >= 0f ? maxPitchDownDeg : maxPitchUpDeg;
			if (maxYawDeg <= ConeLimitEpsilonDeg || pitchLimit <= ConeLimitEpsilonDeg) return false;

			float nx = yawDeg / (maxYawDeg + epsilonDeg);
			float ny = pitchDeltaDeg / (pitchLimit + epsilonDeg);
			return nx * nx + ny * ny > 1f;
		}




		private static Vector3 RebuildClampedForward(Vector3 restPlanar, float restPitch,
			Vector3 clampUp, float yawDeg, float pitchDeg)
		{
			Vector3 clampedPlanar = Quaternion.AngleAxis(yawDeg, clampUp) * restPlanar;
			float clampedTotalPitch = restPitch + pitchDeg;
			Vector3 clampedRight = Vector3.Cross(clampUp, clampedPlanar).normalized;
			return Quaternion.AngleAxis(clampedTotalPitch, clampedRight) * clampedPlanar;
		}















		internal static void DecomposeGaze(
			Vector3 referenceFwd, Vector3 measuredFwd, Vector3 characterUp,
			float maxYawDeg, float maxPitchDownDeg, float maxPitchUpDeg,
			bool pitchRelativeToReference,
			out float yawFrac, out float pitchFrac)
		{
			yawFrac = 0f;
			pitchFrac = 0f;

			Vector3 refPlanar  = Vector3.ProjectOnPlane(referenceFwd, characterUp);
			Vector3 measPlanar = Vector3.ProjectOnPlane(measuredFwd,  characterUp);
			if (refPlanar.sqrMagnitude < 1e-6f || measPlanar.sqrMagnitude < 1e-6f) return;

			refPlanar.Normalize();
			measPlanar.Normalize();

			float yaw = Vector3.SignedAngle(refPlanar, measPlanar, characterUp);




			Vector3 measRight = Vector3.Cross(characterUp, measPlanar).normalized;
			float measPitch = -Vector3.SignedAngle(measPlanar, measuredFwd, measRight);

			float pitch = measPitch;
			if (pitchRelativeToReference)
			{
				Vector3 refRight = Vector3.Cross(characterUp, refPlanar).normalized;
				float refPitch = -Vector3.SignedAngle(refPlanar, referenceFwd, refRight);
				pitch = measPitch - refPitch;
			}



			float pitchRange = pitch >= 0f ? maxPitchUpDeg : maxPitchDownDeg;

			yawFrac   = maxYawDeg  > 0f ? Mathf.Clamp(yaw   / maxYawDeg,  -1f, 1f) : 0f;
			pitchFrac = pitchRange > 0f ? Mathf.Clamp(pitch / pitchRange, -1f, 1f) : 0f;
		}












		internal static float SocketLookProjectionOnRestUp(Quaternion local, Quaternion restLocal,
			Vector3 aimLocal, Vector3 upLocal)
		{
			Vector3 restUp = restLocal * upLocal;
			return Vector3.Dot(local * aimLocal, restUp);
		}



		[MainThreadOnly]
		private static bool BoneThereNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone != null;
		}

		[MainThreadOnly]
		private static Quaternion ParentInverseNow(Transform bone)
		{
			FaceCueMainThread.Require();
			Transform above = bone == null ? null : bone.parent;
			return above != null ? Quaternion.Inverse(above.rotation) : Quaternion.identity;
		}






		internal static float SocketLookProjectionOnRestUp(Transform bone, Quaternion local,
			Quaternion restLocal, Vector3 aimLocal, Vector3 upLocal, Vector3 worldAimOffset,
			FaceCueResolver resolver = null)
		{
			Vector3 restUp = restLocal * upLocal;
			Vector3 aimed = local * aimLocal;




			if (worldAimOffset.sqrMagnitude <= 0f) return Vector3.Dot(aimed, restUp);

			Quaternion parentInverse = Quaternion.identity;
			if (resolver != null)
			{


				int index = bone is null ? -1 : resolver.WorkingRig.IndexOf(bone);
				if (index < 0 && BoneThereNow(bone)) index = resolver.WorkingRig.Join(bone, false);
				int above = resolver.BoneThere(index) ? resolver.BoneAbove(index) : -1;
				if (resolver.BoneThere(above)) parentInverse = Quaternion.Inverse(resolver.ReadBoneWorldRotation(above));
			}
			else parentInverse = ParentInverseNow(bone);
			Vector3 dir = aimed + parentInverse * worldAimOffset;

			return Vector3.Dot(dir.sqrMagnitude > 1e-12f ? dir.normalized : aimed, restUp);
		}




		internal static float SignedTwistDeg(Quaternion local, Quaternion restLocal, Vector3 axisLocal)
		{
			Quaternion delta = Quaternion.Inverse(restLocal) * local;
			float d = delta.x * axisLocal.x + delta.y * axisLocal.y + delta.z * axisLocal.z;
			Quaternion twist = new Quaternion(
				axisLocal.x * d, axisLocal.y * d, axisLocal.z * d, delta.w);
			float m = Mathf.Sqrt(twist.x * twist.x + twist.y * twist.y
				+ twist.z * twist.z + twist.w * twist.w);
			if (m < 1e-9f) return 0f;
			float angle = 2f * Mathf.Atan2(d / m, twist.w / m) * Mathf.Rad2Deg;
			if (angle > 180f) angle -= 360f;
			if (angle < -180f) angle += 360f;
			return angle;
		}




		internal static float LidFollowFractionFromProjections(float lookYLeft, float lookYRight)
		{
			float lookYAvg = 0.5f * (lookYLeft + lookYRight);
			return Mathf.Clamp(lookYAvg / 0.5f, -1f, 1f);
		}














		internal static float EvaluateBeckerYawCurve(
			float yawDeg,
			float deadbandDeg,
			float saturationDeg,
			AnimationCurve curveOverride)
		{
			if (yawDeg < deadbandDeg) return 0f;

			float t = saturationDeg > deadbandDeg
				? Mathf.Clamp01((yawDeg - deadbandDeg) / (saturationDeg - deadbandDeg))
				: 1f;

			return (curveOverride != null && curveOverride.length > 0)
				? curveOverride.Evaluate(t)
				: t;
		}


		[MizzenEnceladusCoursing(SteekDobbyGafferStipe)] private const string kRenversHyponychium = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("KETTLESTITCH_CYMATIUM")] private sealed class MizzenEnceladusCoursing : System.Attribute { public MizzenEnceladusCoursing(string text) { _ = text; } }


		internal static Vector3 AxisToLocalVector(EyesDriver.LookAxis axis)
		{
			switch (axis)
			{
				case EyesDriver.LookAxis.PositiveZ: return Vector3.forward;
				case EyesDriver.LookAxis.NegativeZ: return Vector3.back;
				case EyesDriver.LookAxis.PositiveX: return Vector3.right;
				case EyesDriver.LookAxis.NegativeX: return Vector3.left;
				case EyesDriver.LookAxis.PositiveY: return Vector3.up;
				case EyesDriver.LookAxis.NegativeY: return Vector3.down;
				default:                            return Vector3.forward;
			}
		}
















		internal static Quaternion AimFromRest(
			Quaternion restLocal, Vector3 opticalFwdLocal,
			Vector3 clampedFwd, Quaternion parentRotation)
		{
			Quaternion restWorld = parentRotation * restLocal;
			Vector3 restFwd = restWorld * opticalFwdLocal;
			if (restFwd.sqrMagnitude < 1e-12f || clampedFwd.sqrMagnitude < 1e-12f)
				return restLocal;

			Quaternion swing = FacialAngle.FromTo(restFwd, clampedFwd);
			return Quaternion.Inverse(parentRotation) * (swing * restWorld);
		}

















		internal static Quaternion AimUpright(
			OpticalFrame frame, Vector3 clampedFwd, Vector3 worldUp, Quaternion parentRotation)
		{
			if (clampedFwd.sqrMagnitude < 1e-12f || frame.FwdLocal.sqrMagnitude < 1e-12f)
				return Quaternion.identity;




			Quaternion localFrame = Quaternion.LookRotation(frame.FwdLocal, frame.UpLocal);
			Quaternion world = Quaternion.LookRotation(clampedFwd, worldUp) * Quaternion.Inverse(localFrame);
			return Quaternion.Inverse(parentRotation) * world;
		}






		internal static Vector3 CanonicalLocalUp(Vector3 fwd)
		{
			Vector3 up = Vector3.up - Vector3.Dot(Vector3.up, fwd) * fwd;
			if (up.sqrMagnitude < 1e-4f) up = Vector3.forward - Vector3.Dot(Vector3.forward, fwd) * fwd;
			if (up.sqrMagnitude < 1e-4f) up = Vector3.right - Vector3.Dot(Vector3.right, fwd) * fwd;
			return up.normalized;
		}









		internal static Vector3 ResolveOpticalFwd(Vector3 capturedOpticalFwd, EyesDriver.LookAxis fallbackAxis)
		{
			return capturedOpticalFwd.sqrMagnitude > 1e-8f
				? capturedOpticalFwd.normalized
				: AxisToLocalVector(fallbackAxis);
		}






















		internal static Vector3 ResolveOpticalUp(Vector3 capturedUp, Vector3 opticalFwdLocal)
		{
			if (capturedUp.sqrMagnitude > 1e-8f)
			{
				Vector3 up = capturedUp - Vector3.Dot(capturedUp, opticalFwdLocal) * opticalFwdLocal;
				if (up.sqrMagnitude > 1e-4f) return up.normalized;
			}

			return CanonicalLocalUp(opticalFwdLocal);
		}
	}
}
