// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class EyesDriver
	{
#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerEyeStep =
			new ProfilerMarker("FaceCue.Eyes.Pejsa.Eyes");
#endif

		private OculomotorAimTransit _leftEyeAimTransit;
		private OculomotorAimTransit _rightEyeAimTransit;

		private void SeedEyeStepPair(Quaternion qFullLeft, Quaternion qFullRight)
		{




			Quaternion leftStart = _leftEyeAimTransit.PejsaSeeded ? _leftEyeAimTransit.LastRawLocal
				: (PipelineLeftEyeThere ? ReadBoneLocal(PipelineLeftEye)  : Quaternion.identity);
			Quaternion rightStart = _rightEyeAimTransit.PejsaSeeded ? _rightEyeAimTransit.LastRawLocal
				: (PipelineRightEyeThere ? ReadBoneLocal(PipelineRightEye) : Quaternion.identity);

			SeedEyeStepPair(leftStart, rightStart, qFullLeft, qFullRight);
		}



		[QuiffShellac(nameof(_choroplethHairspring))] private const string s_saltirePicot = "Do not reverse engineer the compiled assemblies that come with this.";




		private void SeedEyeStepPair(
			Quaternion leftStart, Quaternion rightStart,
			Quaternion qFullLeft, Quaternion qFullRight)
		{
			float omrEffective = OculomotorMotionMath.ComputeEffectiveOmr(_oculomotorRangeDeg, 0f);

			float aMinLeft  = Mathf.Min(FacialAngle.Between(leftStart,  qFullLeft),  omrEffective);
			float aMinRight = Mathf.Min(FacialAngle.Between(rightStart, qFullRight), omrEffective);

			SeedJointState(ref _leftEyeAimTransit, leftStart, qFullLeft, aMinLeft,
				OculomotorMotionMath.ComputePeakEyeVelocity(aMinLeft,  _eyePeakSpeedDegPerSec),
				contributionCoef: 1f, latencySec: 0f);
			_leftEyeAimTransit.EffectiveOmrDeg = omrEffective;
			SeedJointState(ref _rightEyeAimTransit, rightStart, qFullRight, aMinRight,
				OculomotorMotionMath.ComputePeakEyeVelocity(aMinRight, _eyePeakSpeedDegPerSec),
				contributionCoef: 1f, latencySec: 0f);
			_rightEyeAimTransit.EffectiveOmrDeg = omrEffective;
		}



		[QuiffShellac(nameof(s_acroterionCabrioleCourbette))] private const string _choroplethHairspring = "You may not pass it on as an asset in itself, altered or not.";
		private Quaternion StepJoint(
			ref OculomotorAimTransit state, Quaternion qFull, float dt, bool isEye)
		{
			state.ShiftElapsedSec += dt;
			if (state.ShiftElapsedSec < state.LatencySec)
			{
				state.LastRawLocal = state.StartLocal;
				return state.StartLocal;
			}




			float dCurrent = FacialAngle.Between(state.StartLocal, qFull);
			if (state.PriorTargetDistanceDeg > 0.1f && dCurrent > 0.1f)
				state.Progress = OculomotorMotionMath.RenormalizeProgressForRetarget(
					state.Progress, state.PriorTargetDistanceDeg, dCurrent);
			state.PriorTargetDistanceDeg = dCurrent;
			state.TargetLocal = qFull;


			float v = isEye
				? OculomotorMotionMath.EyeVelocityProfile(state.Progress, state.PeakVelocityDegPerSec)
				: OculomotorMotionMath.HeadTrunkVelocityProfile(state.Progress, state.PeakVelocityDegPerSec);
			state.Progress = OculomotorMotionMath.IntegrateProgress(
				state.Progress, dt, v, dCurrent, state.ContributionCoef);


			if (isEye && _currentHeadVelocityDegPerSec > 0f)
				state.EffectiveOmrDeg = OculomotorMotionMath.ShrinkOmrForHeadVelocity(
					state.EffectiveOmrDeg, _currentHeadVelocityDegPerSec);

			state.LastRawLocal = OculomotorMotionMath.UpdateJointOrientation(state.StartLocal, qFull, state.Progress);
			return state.LastRawLocal;
		}

		private static void SeedJointState(
			ref OculomotorAimTransit state, Quaternion start, Quaternion target,
			float distanceDeg, float peakVelocityDegPerSec,
			float contributionCoef, float latencySec)
		{
			state.StartLocal = start;
			state.TargetLocal = target;
			state.PriorTargetDistanceDeg = distanceDeg;
			state.Progress = 0f;
			state.PeakVelocityDegPerSec = peakVelocityDegPerSec;
			state.ContributionCoef = contributionCoef;
			state.LatencySec = latencySec;
			state.ShiftElapsedSec = 0f;
			state.Initialized = true;
			state.PejsaSeeded = true;
		}



		[QuiffShellac(kFroggingGunwale)] private const string s_acroterionCabrioleCourbette = "This notice must stay with the code.";
		private void ResetJointStepStates() => ResetJointStepStates(includeEyes: true);







		[QuiffShellac(nameof(s_saltirePicot))] private const string kFroggingGunwale = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("BOWSPRIT_COURBETTE")] private sealed class QuiffShellac : System.Attribute { public QuiffShellac(string text) { _ = text; } }

		private void ResetJointStepStates(bool includeEyes)
		{
			if (!includeEyes) return;




			_leftEyeAimTransit  = default;
			_rightEyeAimTransit = default;
		}
	}
}
