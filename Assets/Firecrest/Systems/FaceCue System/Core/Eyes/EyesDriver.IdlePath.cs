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
#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerIdlePathEyeSolve =
			new Unity.Profiling.ProfilerMarker("EyesDriver.ComputeIdlePathEyeSolve");
#endif

		private void ComputeIdlePathEyeSolve(float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerIdlePathEyeSolve.Auto();
#endif
			CaptureRestPosesIfNeeded();

			Vector3 characterUp = ResolveCharacterUp();
			_resolvedSpeechMode = ResolveSpeechMode();







			if (!_gazeReleaseEasing) _currentHeadVelocityDegPerSec = 0f;

			Vector3 eyeAnchor = ResolveEyeMidpoint();
			Vector3 syntheticTargetPos = ApplyIdleLoweredRest(
				eyeAnchor, ResolveFallbackSyntheticTarget(eyeAnchor));


			if (LookAwayOffsetActive)
				syntheticTargetPos = TurnAimForLookAway(eyeAnchor, syntheticTargetPos, 1f);

			if (PipelineLeftEyeThere || PipelineRightEyeThere)
#if FACECUE_PROFILERMARKERS
			using (s_MarkerEyeStep.Auto())
#endif
			{
				Vector3 eyeTargetPos = syntheticTargetPos
					+ StepGazeNoise(eyeAnchor, syntheticTargetPos, characterUp, gazeAmplitudeDeg: 0f, dt);




				Transform leftEye = PipelineLeftEye, rightEye = PipelineRightEye;
				Quaternion leftEyeParent  = ParentWorldOrIdentity(leftEye);
				Quaternion rightEyeParent = ParentWorldOrIdentity(rightEye);


				Quaternion eyeEngineAncestor = HeadThere ? ReadBoneWorld(_headBone) : leftEyeParent;

				Quaternion qFullLeft, qFullRight;
				if (_eyeConvergenceMode == EyeConvergenceMode.Parallel)
				{
					qFullLeft = ComputeBoneClampedLookatParentRelative(
						leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
						eyeAnchor, eyeTargetPos, characterUp,
						EffectiveEyeCommandYawDeg, EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg, leftEyeParent, eyeEngineAncestor, _eyeRollFromWorldUp,
						_roundedRotationLimits);
					qFullRight = qFullLeft;
				}
				else
				{
					qFullLeft = ComputeBoneClampedLookatParentRelative(
						leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
						PipelineLeftEyeThere ? ReadBonePosition(leftEye) : Vector3.zero,
						eyeTargetPos, characterUp,
						EffectiveEyeCommandYawDeg, EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg, leftEyeParent, eyeEngineAncestor, _eyeRollFromWorldUp,
						_roundedRotationLimits);
					qFullRight = ComputeBoneClampedLookatParentRelative(
						rightEye, _rightEyeRestLocal, RightEyeOpticalFrame,
						PipelineRightEyeThere ? ReadBonePosition(rightEye) : Vector3.zero,
						eyeTargetPos, characterUp,
						EffectiveEyeCommandYawDeg, EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg, rightEyeParent, eyeEngineAncestor, _eyeRollFromWorldUp,
						_roundedRotationLimits);
				}




				bool eyeHandoffSeed = TryConsumeGazeHandoffEyeSeed(
					out Quaternion handoffLeft, out Quaternion handoffRight);
				bool eyeFreshSeed = !_leftEyeAimTransit.Initialized || !_rightEyeAimTransit.Initialized;
				if (eyeHandoffSeed)
					SeedEyeStepPair(handoffLeft, handoffRight, qFullLeft, qFullRight);
				else if (eyeFreshSeed)
					SeedEyeStepPair(qFullLeft, qFullRight);

				ResolveActiveSmoothingTaus(out float eyeTauSec, out float _, out float _, out float _);
				Quaternion rawLeft  = StepJoint(ref _leftEyeAimTransit,  qFullLeft,  dt, isEye: true);
				Quaternion rawRight = StepJoint(ref _rightEyeAimTransit, qFullRight, dt, isEye: true);
				_smoothedLeftLookat  = ConditionBoneOutput(_smoothedLeftLookat,  rawLeft,  eyeFreshSeed, eyeTauSec, _eyeRateCapDegPerSec, ref _adaptiveSpeedLeftEye,  dt);
				_smoothedRightLookat = ConditionBoneOutput(_smoothedRightLookat, rawRight, eyeFreshSeed, eyeTauSec, _eyeRateCapDegPerSec, ref _adaptiveSpeedRightEye, dt);
				_smoothedEyeLookatsSeeded = true;
			}
		}







		[DobbyRhizomorphHyperon(haggardToponym)] private const string MoyogiMarver = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("AUSTRINGER_NEBARI")] private sealed class DobbyRhizomorphHyperon : System.Attribute { public DobbyRhizomorphHyperon(string text) { _ = text; } }
		[DobbyRhizomorphHyperon(MoyogiMarver)] private const string haggardToponym = "This may not be resold or redistributed on its own, in any form.";

		private Vector3 ApplyIdleLoweredRest(Vector3 eyeAnchor, Vector3 aimPos)
		{
			if (!_eyeLoweredRestEnabled || _eyeLoweredRestDeg <= 0f) return aimPos;
			if (!HeadThere) return aimPos;




			if (!_rightingHeadUpResolved) return aimPos;

			Vector3 dir = aimPos - eyeAnchor;
			if (dir.sqrMagnitude < 1e-8f) return aimPos;







			Vector3 rightLocal = Vector3.Cross(_rightingHeadUpLocal, HeadOpticalFwd);
			if (rightLocal.sqrMagnitude < 1e-8f) return aimPos;
			Vector3 rightWorld = ReadBoneWorld(_headBone) * rightLocal.normalized;



			return eyeAnchor + Quaternion.AngleAxis(_eyeLoweredRestDeg, rightWorld) * dir;
		}
	}
}
