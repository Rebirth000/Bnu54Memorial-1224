// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class EyesDriver : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			RebuildFromCurrentPose,
			RecaptureOpticalForwards,
			ReportExternalBodyMotionVoluntary,
			RegisterProsodyHeadContribution,
			AuditBoneFrames,
			Mode,
			LookTargetSource,
			ChainDistributionMode,
			SwitchChainDistributionSmoothly,
			ClampDecompositionMode,
			ScanningSaccadesEnabled,
			BlinkShapesEnabled,
			ScanningSaccade,
			MicrosaccadesEnabled,
			MicrosaccadeMagnitudeDeg,
			MicrosaccadeMeanIntervalSec,
			OcularDriftEnabled,
			ComfortPolicy,
			BiomechanicalStartThresholdsDeg,
			BiomechanicalRecruitmentGain,
			BiomechanicalPinSustainZero,
			BiomechanicalCaptureKneeInput,
			BiomechanicalSettleMemoryMode,
			BiomechanicalRetreatDownSec,
			BiomechanicalRetreatUpSec,
			BiomechanicalRetreatSideSec,
			BiomechanicalHeadComfortDownDeg,
			BiomechanicalHeadComfortUpDeg,
			BiomechanicalHeadComfortYawDeg,
			BiomechanicalChainOverflowMode,
			RoundedRotationLimits,
			BiomechanicalPinClassificationThresholdDeg,
			BiomechanicalCommandDampingSec,
			BiomechanicalKneeSoftnessDeg,
			HeadChainSharePitchDown,
			HeadChainSharePitchUp,
			EyeLoweredRestEnabled,
			EyeLoweredRestDeg,
			BiomechanicalLeakTauSec,
			BiomechanicalTargetMotionNoticeDelaySec,
			BiomechanicalTargetMotionMinRangeM,
			BiomechanicalTargetMotionFidelityScalingEnabled,
			BiomechanicalTargetStillDegPerSec,
			BiomechanicalTargetMovingDegPerSec,
			DriftAmplitudeDeg,
			DriftReturnSec,
			SpeechModeOverride,
			PupilEnabled,
			ForceBlinkNow,
			PushSquintStrain,
			IdleEyeAuthorshipSetting,
			IdleEyeSaccadesOverAuthorSetting,
			GazeReleaseEaseMs,
			GazeEngageEaseMs,
			IdleLevelingModeSetting,
			CascadeTrackingRightingEnabled,
			RightingIntendedPostureSetting,
			RightingGravityLevelSetting,
			IdleHeadSwayEnabled,
			SwayNoiseChannelEnabled,
			SwayPosturalShiftEnabled,
			SwayDistributesAcrossCervicalChain,
			PushHeadGesture,
			CurrentCrossAxisCoupling,
			TriggerPosturalShiftNow,
			LeanBackEnabledSetting,
			LoomingBlinkEnabledSetting,
			LoomingBlinkWarningSetting,
			LoomingBlinkMinSpeedSetting,
			LeanBackKeptDistanceSetting,
			LeanBackOuterBandSetting,
			LeanBackHunchSetting,
			LeanBackReleaseMarginSetting,
			LeanBackConeSetting,
			LeanBackMagnitudeSetting,
			LeanBackHeadRetractionSetting,
			LeanBackRetractionShapeSetting,
			LeanBackHeadLowerSetting,
			LeanBackOnsetSecSetting,
			LeanBackReleaseSecSetting,
			LeanBackRetreatOvershootSetting,
			LeanBackReturnOvershootSetting,
			LeanBackSoftLimitKneeSetting,
			LeanBackConeReleaseMarginSetting,
			LeanBackStandDownSetting,
			LeanBackShoulderLeadMinSetting,
			LeanBackShoulderLeadMaxSetting,
			LeanBackNearShoulderBiasSetting,
			LeanBackWanderSetting,
			LeanBackWanderHzSetting,
			TrunkStaggerSetting,
			LeanBackDirectionRefreshSetting,
			LeanBackMotionSetting,
			LeanBackRetreatSecSetting,
			LeanBackReturnSecSetting,
			ProximityWinsTheAxisSetting,
			ProximityAxesSetting,
			ProximityOwnsWholeAxisSetting,
			NodListening,
			ThinkingLookAwaysEnabled,
			CascadeChestEffortSetting,
			CascadeAbdomenEffortSetting,
			CascadePredictHeadMotionSetting,
			RetargetFromBase,
			RetargetFromBaseInBucket,
			PupilUnrestEnabled,
			PupilUnrestAmplitude,
			NoticeLookTarget,
			OutOfReachConductSetting,
			PeripheralVisionConeSetting,
			MidLookJumpReactsSetting,
			SelfMotionReactsSetting,
			CommittedMoveSnapsSetting,
			SelfMotionReactionDelaySetting,
			SuspendHeadHoldSetting,
			ReorientDeficitIncludesMarginSetting,
			EyePostResolveStrategySetting,
			SelfMotionConductSetting,
			DerivedVisibilityEnabledSetting,
			PerceptionBasisSetting,
			RequestBodyTurnSetting,
			AnimatorMotionDeliberateSetting,
			UnreportedBodyMotionDeliberateSetting,
			ExpectedMotionBlendSetting,
			IdleSteadyingEnabledSetting,
			IdleSteadyingSetting,
			VcrGainSetting,
			CcrGainSetting,
			TrunkComfortSideSetting,
			TrunkComfortDownSetting,
			TrunkComfortUpSetting,
			TrunkParticipatesAtSettleSetting,
			TrunkSettleEaseSecSetting,
			TrunkReturnEaseSecSetting,
			TrunkSwapConductSetting,
			TrunkGiveUpConductSetting,
			TrunkLingerSecSetting,
			Posture,
			SomethingBehindTheBack,
			ConvergenceMode,
			MinTargetDistance,
			CloseTargetRelease,
			BlinkFiringEnabled,
			BlinkIntervalUnevenness,
			BlinkVariationEnabled,
			ReleaseGazeImmediate,
			LookAwayThinking,
			LookBack,
			PaceRelaxationSetting,
			LookBalanceSetting,
			LookBalanceTiringSetting,
			SettlingSetting,
		}

		private bool SetAsideRebuildFromCurrentPose()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.RebuildFromCurrentPose);
			return true;
		}

		private bool SetAsideRecaptureOpticalForwards()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.RecaptureOpticalForwards);
			return true;
		}

		private bool SetAsideReportExternalBodyMotionVoluntary(float voluntary01)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ReportExternalBodyMotionVoluntary);
			call.F0 = voluntary01;
			return true;
		}

		private bool SetAsideRegisterProsodyHeadContribution(Quaternion worldDelta)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RegisterProsodyHeadContribution);
			call.Q0 = worldDelta;
			return true;
		}

		private bool SetAsideAuditBoneFrames()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.AuditBoneFrames);
			return true;
		}

		private bool SetAsideMode(EyesDriver.LookAtMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.Mode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideLookTargetSource(ILookTargetSource value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LookTargetSource);
			call.O0 = value;
			return true;
		}

		private bool SetAsideChainDistributionMode(EyesDriver.ChainDistribution value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ChainDistributionMode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideSwitchChainDistributionSmoothly(EyesDriver.ChainDistribution mode)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SwitchChainDistributionSmoothly);
			call.I0 = (int)mode;
			return true;
		}

		private bool SetAsideClampDecompositionMode(EyesDriver.ClampDecomposition value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ClampDecompositionMode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideScanningSaccadesEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ScanningSaccadesEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideBlinkShapesEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BlinkShapesEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideScanningSaccade(ScanningSaccadeSettings value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ScanningSaccade);
			call.O0 = value;
			return true;
		}

		private bool SetAsideMicrosaccadesEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.MicrosaccadesEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideMicrosaccadeMagnitudeDeg(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.MicrosaccadeMagnitudeDeg);
			call.F0 = value;
			return true;
		}

		private bool SetAsideMicrosaccadeMeanIntervalSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.MicrosaccadeMeanIntervalSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideOcularDriftEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.OcularDriftEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideComfortPolicy(EyesDriver.BiomechanicalComfortPolicy value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ComfortPolicy);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideBiomechanicalStartThresholdsDeg(Vector3 value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalStartThresholdsDeg);
			call.V0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalRecruitmentGain(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalRecruitmentGain);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalPinSustainZero(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalPinSustainZero);
			call.B0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalCaptureKneeInput(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalCaptureKneeInput);
			call.B0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalSettleMemoryMode(EyesDriver.BiomechanicalSettleMemory value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalSettleMemoryMode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideBiomechanicalRetreatDownSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalRetreatDownSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalRetreatUpSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalRetreatUpSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalRetreatSideSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalRetreatSideSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalHeadComfortDownDeg(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalHeadComfortDownDeg);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalHeadComfortUpDeg(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalHeadComfortUpDeg);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalHeadComfortYawDeg(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalHeadComfortYawDeg);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalChainOverflowMode(EyesDriver.BiomechanicalChainOverflow value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalChainOverflowMode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideRoundedRotationLimits(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RoundedRotationLimits);
			call.B0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalPinClassificationThresholdDeg(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalPinClassificationThresholdDeg);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalCommandDampingSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalCommandDampingSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalKneeSoftnessDeg(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalKneeSoftnessDeg);
			call.F0 = value;
			return true;
		}

		private bool SetAsideHeadChainSharePitchDown(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.HeadChainSharePitchDown);
			call.F0 = value;
			return true;
		}

		private bool SetAsideHeadChainSharePitchUp(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.HeadChainSharePitchUp);
			call.F0 = value;
			return true;
		}

		private bool SetAsideEyeLoweredRestEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.EyeLoweredRestEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideEyeLoweredRestDeg(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.EyeLoweredRestDeg);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalLeakTauSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalLeakTauSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalTargetMotionNoticeDelaySec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalTargetMotionNoticeDelaySec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalTargetMotionMinRangeM(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalTargetMotionMinRangeM);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalTargetMotionFidelityScalingEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalTargetMotionFidelityScalingEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalTargetStillDegPerSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalTargetStillDegPerSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBiomechanicalTargetMovingDegPerSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BiomechanicalTargetMovingDegPerSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideDriftAmplitudeDeg(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.DriftAmplitudeDeg);
			call.F0 = value;
			return true;
		}

		private bool SetAsideDriftReturnSec(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.DriftReturnSec);
			call.F0 = value;
			return true;
		}

		private bool SetAsideSpeechModeOverride(SpeechMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SpeechModeOverride);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsidePupilEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PupilEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideForceBlinkNow()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.ForceBlinkNow);
			return true;
		}

		private bool SetAsidePushSquintStrain(float intensity)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PushSquintStrain);
			call.F0 = intensity;
			return true;
		}

		private bool SetAsideIdleEyeAuthorshipSetting(EyesDriver.IdleEyeAuthorship value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.IdleEyeAuthorshipSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideIdleEyeSaccadesOverAuthorSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.IdleEyeSaccadesOverAuthorSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideGazeReleaseEaseMs(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.GazeReleaseEaseMs);
			call.F0 = value;
			return true;
		}

		private bool SetAsideGazeEngageEaseMs(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.GazeEngageEaseMs);
			call.F0 = value;
			return true;
		}

		private bool SetAsideIdleLevelingModeSetting(EyesDriver.IdleLevelingMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.IdleLevelingModeSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideCascadeTrackingRightingEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CascadeTrackingRightingEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideRightingIntendedPostureSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RightingIntendedPostureSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideRightingGravityLevelSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RightingGravityLevelSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideIdleHeadSwayEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.IdleHeadSwayEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideSwayNoiseChannelEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SwayNoiseChannelEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideSwayPosturalShiftEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SwayPosturalShiftEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideSwayDistributesAcrossCervicalChain(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SwayDistributesAcrossCervicalChain);
			call.B0 = value;
			return true;
		}

		private bool SetAsidePushHeadGesture(Quaternion offset, float weight)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PushHeadGesture);
			call.Q0 = offset;
			call.F0 = weight;
			return true;
		}

		private bool SetAsideCurrentCrossAxisCoupling(EyesDriver.CrossAxisCoupling value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CurrentCrossAxisCoupling);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideTriggerPosturalShiftNow()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.TriggerPosturalShiftNow);
			return true;
		}

		private bool SetAsideLeanBackEnabledSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackEnabledSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideLoomingBlinkEnabledSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LoomingBlinkEnabledSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideLoomingBlinkWarningSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LoomingBlinkWarningSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLoomingBlinkMinSpeedSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LoomingBlinkMinSpeedSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackKeptDistanceSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackKeptDistanceSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackOuterBandSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackOuterBandSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackHunchSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackHunchSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackReleaseMarginSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackReleaseMarginSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackConeSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackConeSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackMagnitudeSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackMagnitudeSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackHeadRetractionSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackHeadRetractionSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackRetractionShapeSetting(EyesDriver.LeanBackRetractionShape value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackRetractionShapeSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideLeanBackHeadLowerSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackHeadLowerSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackOnsetSecSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackOnsetSecSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackReleaseSecSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackReleaseSecSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackRetreatOvershootSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackRetreatOvershootSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackReturnOvershootSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackReturnOvershootSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackSoftLimitKneeSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackSoftLimitKneeSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackConeReleaseMarginSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackConeReleaseMarginSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackStandDownSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackStandDownSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackShoulderLeadMinSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackShoulderLeadMinSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackShoulderLeadMaxSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackShoulderLeadMaxSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackNearShoulderBiasSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackNearShoulderBiasSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackWanderSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackWanderSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackWanderHzSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackWanderHzSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideTrunkStaggerSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkStaggerSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackDirectionRefreshSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackDirectionRefreshSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackMotionSetting(EyesDriver.LeanBackMotion value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackMotionSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideLeanBackRetreatSecSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackRetreatSecSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLeanBackReturnSecSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LeanBackReturnSecSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideProximityWinsTheAxisSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ProximityWinsTheAxisSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideProximityAxesSetting(EyesDriver.ProximityAxes value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ProximityAxesSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideProximityOwnsWholeAxisSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ProximityOwnsWholeAxisSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideNodListening(float depthDeg, float durationMs, int cycles)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.NodListening);
			call.F0 = depthDeg;
			call.F1 = durationMs;
			call.I0 = cycles;
			return true;
		}

		private bool SetAsideThinkingLookAwaysEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ThinkingLookAwaysEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideCascadeChestEffortSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CascadeChestEffortSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideCascadeAbdomenEffortSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CascadeAbdomenEffortSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideCascadePredictHeadMotionSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CascadePredictHeadMotionSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideRetargetFromBase(EyesDriver.PostureBaseBone baseBone, Quaternion leanWorld)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RetargetFromBase);
			call.I0 = (int)baseBone;
			call.Q0 = leanWorld;
			return true;
		}

		private bool SetAsideRetargetFromBaseInBucket(EyesDriver.PostureBaseBone baseBone, Quaternion leanWorld, int bucketKey, bool frameFinal)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RetargetFromBaseInBucket);
			call.I0 = (int)baseBone;
			call.Q0 = leanWorld;
			call.I1 = bucketKey;
			call.B0 = frameFinal;
			return true;
		}

		private bool SetAsidePupilUnrestEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PupilUnrestEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsidePupilUnrestAmplitude(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PupilUnrestAmplitude);
			call.F0 = value;
			return true;
		}

		private bool SetAsideNoticeLookTarget(Vector3 worldPosition)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.NoticeLookTarget);
			call.V0 = worldPosition;
			return true;
		}

		private bool SetAsideOutOfReachConductSetting(EyesDriver.OutOfReachConduct value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.OutOfReachConductSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsidePeripheralVisionConeSetting(Vector3 value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PeripheralVisionConeSetting);
			call.V0 = value;
			return true;
		}

		private bool SetAsideMidLookJumpReactsSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.MidLookJumpReactsSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideSelfMotionReactsSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SelfMotionReactsSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideCommittedMoveSnapsSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CommittedMoveSnapsSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideSelfMotionReactionDelaySetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SelfMotionReactionDelaySetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideSuspendHeadHoldSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SuspendHeadHoldSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideReorientDeficitIncludesMarginSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ReorientDeficitIncludesMarginSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideEyePostResolveStrategySetting(EyesDriver.EyePostResolveStrategy value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.EyePostResolveStrategySetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideSelfMotionConductSetting(EyesDriver.SelfMotionConduct value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SelfMotionConductSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideDerivedVisibilityEnabledSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.DerivedVisibilityEnabledSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsidePerceptionBasisSetting(EyesDriver.GazePerceptionBasis value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PerceptionBasisSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideRequestBodyTurnSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RequestBodyTurnSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideAnimatorMotionDeliberateSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.AnimatorMotionDeliberateSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideUnreportedBodyMotionDeliberateSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.UnreportedBodyMotionDeliberateSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideExpectedMotionBlendSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ExpectedMotionBlendSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideIdleSteadyingEnabledSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.IdleSteadyingEnabledSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideIdleSteadyingSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.IdleSteadyingSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideVcrGainSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.VcrGainSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideCcrGainSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CcrGainSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideTrunkComfortSideSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkComfortSideSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideTrunkComfortDownSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkComfortDownSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideTrunkComfortUpSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkComfortUpSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideTrunkParticipatesAtSettleSetting(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkParticipatesAtSettleSetting);
			call.B0 = value;
			return true;
		}

		private bool SetAsideTrunkSettleEaseSecSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkSettleEaseSecSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideTrunkReturnEaseSecSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkReturnEaseSecSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideTrunkSwapConductSetting(EyesDriver.TrunkSwapConduct value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkSwapConductSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideTrunkGiveUpConductSetting(EyesDriver.TrunkGiveUpConduct value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkGiveUpConductSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideTrunkLingerSecSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrunkLingerSecSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsidePosture(EyesDriver.BiomechanicalPosture value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.Posture);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideSomethingBehindTheBack(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SomethingBehindTheBack);
			call.I0 = value ? 1 : 0;
			return true;
		}

		private bool SetAsideConvergenceMode(EyesDriver.EyeConvergenceMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ConvergenceMode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideMinTargetDistance(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.MinTargetDistance);
			call.F0 = value;
			return true;
		}

		private bool SetAsideCloseTargetRelease(EyesDriver.CloseTargetReleaseMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CloseTargetRelease);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideBlinkFiringEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BlinkFiringEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideBlinkIntervalUnevenness(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BlinkIntervalUnevenness);
			call.F0 = value;
			return true;
		}

		private bool SetAsideBlinkVariationEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BlinkVariationEnabled);
			call.B0 = value;
			return true;
		}

		private bool SetAsideReleaseGazeImmediate()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.ReleaseGazeImmediate);
			return true;
		}

		private bool SetAsideLookAwayThinking(LookAwayRequest request)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LookAwayThinking);
			call.O0 = request;
			return true;
		}

		private bool SetAsideLookBack()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.LookBack);
			return true;
		}

		private bool SetAsidePaceRelaxationSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PaceRelaxationSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLookBalanceSetting(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LookBalanceSetting);
			call.F0 = value;
			return true;
		}

		private bool SetAsideLookBalanceTiringSetting(LookBalanceTiring value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LookBalanceTiringSetting);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideSettlingSetting(LookSettling value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SettlingSetting);
			call.I0 = (int)value;
			return true;
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.RebuildFromCurrentPose: RebuildFromCurrentPose(); break;
				case SetAsideMember.RecaptureOpticalForwards: RecaptureOpticalForwards(); break;
				case SetAsideMember.ReportExternalBodyMotionVoluntary: ReportExternalBodyMotionVoluntary(call.F0); break;
				case SetAsideMember.RegisterProsodyHeadContribution: RegisterProsodyHeadContribution(call.Q0); break;
#if UNITY_EDITOR
				case SetAsideMember.AuditBoneFrames: AuditBoneFrames(); break;
#endif
				case SetAsideMember.Mode: Mode = (EyesDriver.LookAtMode)call.I0; break;
				case SetAsideMember.LookTargetSource: LookTargetSource = (ILookTargetSource)call.O0; break;
				case SetAsideMember.ChainDistributionMode: ChainDistributionMode = (EyesDriver.ChainDistribution)call.I0; break;
				case SetAsideMember.SwitchChainDistributionSmoothly: SwitchChainDistributionSmoothly((EyesDriver.ChainDistribution)call.I0); break;
				case SetAsideMember.ClampDecompositionMode: ClampDecompositionMode = (EyesDriver.ClampDecomposition)call.I0; break;
				case SetAsideMember.ScanningSaccadesEnabled: ScanningSaccadesEnabled = call.B0; break;
				case SetAsideMember.BlinkShapesEnabled: BlinkShapesEnabled = call.B0; break;
				case SetAsideMember.ScanningSaccade: ScanningSaccade = (ScanningSaccadeSettings)call.O0; break;
				case SetAsideMember.MicrosaccadesEnabled: MicrosaccadesEnabled = call.B0; break;
				case SetAsideMember.MicrosaccadeMagnitudeDeg: MicrosaccadeMagnitudeDeg = call.F0; break;
				case SetAsideMember.MicrosaccadeMeanIntervalSec: MicrosaccadeMeanIntervalSec = call.F0; break;
				case SetAsideMember.OcularDriftEnabled: OcularDriftEnabled = call.B0; break;
				case SetAsideMember.ComfortPolicy: ComfortPolicy = (EyesDriver.BiomechanicalComfortPolicy)call.I0; break;
				case SetAsideMember.BiomechanicalStartThresholdsDeg: BiomechanicalStartThresholdsDeg = call.V0; break;
				case SetAsideMember.BiomechanicalRecruitmentGain: BiomechanicalRecruitmentGain = call.F0; break;
				case SetAsideMember.BiomechanicalPinSustainZero: BiomechanicalPinSustainZero = call.B0; break;
				case SetAsideMember.BiomechanicalCaptureKneeInput: BiomechanicalCaptureKneeInput = call.B0; break;
				case SetAsideMember.BiomechanicalSettleMemoryMode: BiomechanicalSettleMemoryMode = (EyesDriver.BiomechanicalSettleMemory)call.I0; break;
				case SetAsideMember.BiomechanicalRetreatDownSec: BiomechanicalRetreatDownSec = call.F0; break;
				case SetAsideMember.BiomechanicalRetreatUpSec: BiomechanicalRetreatUpSec = call.F0; break;
				case SetAsideMember.BiomechanicalRetreatSideSec: BiomechanicalRetreatSideSec = call.F0; break;
				case SetAsideMember.BiomechanicalHeadComfortDownDeg: BiomechanicalHeadComfortDownDeg = call.F0; break;
				case SetAsideMember.BiomechanicalHeadComfortUpDeg: BiomechanicalHeadComfortUpDeg = call.F0; break;
				case SetAsideMember.BiomechanicalHeadComfortYawDeg: BiomechanicalHeadComfortYawDeg = call.F0; break;
				case SetAsideMember.BiomechanicalChainOverflowMode: BiomechanicalChainOverflowMode = (EyesDriver.BiomechanicalChainOverflow)call.I0; break;
				case SetAsideMember.RoundedRotationLimits: RoundedRotationLimits = call.B0; break;
				case SetAsideMember.BiomechanicalPinClassificationThresholdDeg: BiomechanicalPinClassificationThresholdDeg = call.F0; break;
				case SetAsideMember.BiomechanicalCommandDampingSec: BiomechanicalCommandDampingSec = call.F0; break;
				case SetAsideMember.BiomechanicalKneeSoftnessDeg: BiomechanicalKneeSoftnessDeg = call.F0; break;
				case SetAsideMember.HeadChainSharePitchDown: HeadChainSharePitchDown = call.F0; break;
				case SetAsideMember.HeadChainSharePitchUp: HeadChainSharePitchUp = call.F0; break;
				case SetAsideMember.EyeLoweredRestEnabled: EyeLoweredRestEnabled = call.B0; break;
				case SetAsideMember.EyeLoweredRestDeg: EyeLoweredRestDeg = call.F0; break;
				case SetAsideMember.BiomechanicalLeakTauSec: BiomechanicalLeakTauSec = call.F0; break;
				case SetAsideMember.BiomechanicalTargetMotionNoticeDelaySec: BiomechanicalTargetMotionNoticeDelaySec = call.F0; break;
				case SetAsideMember.BiomechanicalTargetMotionMinRangeM: BiomechanicalTargetMotionMinRangeM = call.F0; break;
				case SetAsideMember.BiomechanicalTargetMotionFidelityScalingEnabled: BiomechanicalTargetMotionFidelityScalingEnabled = call.B0; break;
				case SetAsideMember.BiomechanicalTargetStillDegPerSec: BiomechanicalTargetStillDegPerSec = call.F0; break;
				case SetAsideMember.BiomechanicalTargetMovingDegPerSec: BiomechanicalTargetMovingDegPerSec = call.F0; break;
				case SetAsideMember.DriftAmplitudeDeg: DriftAmplitudeDeg = call.F0; break;
				case SetAsideMember.DriftReturnSec: DriftReturnSec = call.F0; break;
				case SetAsideMember.SpeechModeOverride: SpeechModeOverride = (SpeechMode)call.I0; break;
				case SetAsideMember.PupilEnabled: PupilEnabled = call.B0; break;
				case SetAsideMember.ForceBlinkNow: ForceBlinkNow(); break;
				case SetAsideMember.PushSquintStrain: PushSquintStrain(call.F0); break;
				case SetAsideMember.IdleEyeAuthorshipSetting: IdleEyeAuthorshipSetting = (EyesDriver.IdleEyeAuthorship)call.I0; break;
				case SetAsideMember.IdleEyeSaccadesOverAuthorSetting: IdleEyeSaccadesOverAuthorSetting = call.B0; break;
				case SetAsideMember.GazeReleaseEaseMs: GazeReleaseEaseMs = call.F0; break;
				case SetAsideMember.GazeEngageEaseMs: GazeEngageEaseMs = call.F0; break;
				case SetAsideMember.IdleLevelingModeSetting: IdleLevelingModeSetting = (EyesDriver.IdleLevelingMode)call.I0; break;
				case SetAsideMember.CascadeTrackingRightingEnabled: CascadeTrackingRightingEnabled = call.B0; break;
				case SetAsideMember.RightingIntendedPostureSetting: RightingIntendedPostureSetting = call.B0; break;
				case SetAsideMember.RightingGravityLevelSetting: RightingGravityLevelSetting = call.F0; break;
				case SetAsideMember.IdleHeadSwayEnabled: IdleHeadSwayEnabled = call.B0; break;
				case SetAsideMember.SwayNoiseChannelEnabled: SwayNoiseChannelEnabled = call.B0; break;
				case SetAsideMember.SwayPosturalShiftEnabled: SwayPosturalShiftEnabled = call.B0; break;
				case SetAsideMember.SwayDistributesAcrossCervicalChain: SwayDistributesAcrossCervicalChain = call.B0; break;
				case SetAsideMember.PushHeadGesture: PushHeadGesture(call.Q0, call.F0); break;
				case SetAsideMember.CurrentCrossAxisCoupling: CurrentCrossAxisCoupling = (EyesDriver.CrossAxisCoupling)call.I0; break;
				case SetAsideMember.TriggerPosturalShiftNow: TriggerPosturalShiftNow(); break;
				case SetAsideMember.LeanBackEnabledSetting: LeanBackEnabledSetting = call.B0; break;
				case SetAsideMember.LoomingBlinkEnabledSetting: LoomingBlinkEnabledSetting = call.B0; break;
				case SetAsideMember.LoomingBlinkWarningSetting: LoomingBlinkWarningSetting = call.F0; break;
				case SetAsideMember.LoomingBlinkMinSpeedSetting: LoomingBlinkMinSpeedSetting = call.F0; break;
				case SetAsideMember.LeanBackKeptDistanceSetting: LeanBackKeptDistanceSetting = call.F0; break;
				case SetAsideMember.LeanBackOuterBandSetting: LeanBackOuterBandSetting = call.F0; break;
				case SetAsideMember.LeanBackHunchSetting: LeanBackHunchSetting = call.F0; break;
				case SetAsideMember.LeanBackReleaseMarginSetting: LeanBackReleaseMarginSetting = call.F0; break;
				case SetAsideMember.LeanBackConeSetting: LeanBackConeSetting = call.F0; break;
				case SetAsideMember.LeanBackMagnitudeSetting: LeanBackMagnitudeSetting = call.F0; break;
				case SetAsideMember.LeanBackHeadRetractionSetting: LeanBackHeadRetractionSetting = call.F0; break;
				case SetAsideMember.LeanBackRetractionShapeSetting: LeanBackRetractionShapeSetting = (EyesDriver.LeanBackRetractionShape)call.I0; break;
				case SetAsideMember.LeanBackHeadLowerSetting: LeanBackHeadLowerSetting = call.F0; break;
				case SetAsideMember.LeanBackOnsetSecSetting: LeanBackOnsetSecSetting = call.F0; break;
				case SetAsideMember.LeanBackReleaseSecSetting: LeanBackReleaseSecSetting = call.F0; break;
				case SetAsideMember.LeanBackRetreatOvershootSetting: LeanBackRetreatOvershootSetting = call.F0; break;
				case SetAsideMember.LeanBackReturnOvershootSetting: LeanBackReturnOvershootSetting = call.F0; break;
				case SetAsideMember.LeanBackSoftLimitKneeSetting: LeanBackSoftLimitKneeSetting = call.F0; break;
				case SetAsideMember.LeanBackConeReleaseMarginSetting: LeanBackConeReleaseMarginSetting = call.F0; break;
				case SetAsideMember.LeanBackStandDownSetting: LeanBackStandDownSetting = call.F0; break;
				case SetAsideMember.LeanBackShoulderLeadMinSetting: LeanBackShoulderLeadMinSetting = call.F0; break;
				case SetAsideMember.LeanBackShoulderLeadMaxSetting: LeanBackShoulderLeadMaxSetting = call.F0; break;
				case SetAsideMember.LeanBackNearShoulderBiasSetting: LeanBackNearShoulderBiasSetting = call.F0; break;
				case SetAsideMember.LeanBackWanderSetting: LeanBackWanderSetting = call.F0; break;
				case SetAsideMember.LeanBackWanderHzSetting: LeanBackWanderHzSetting = call.F0; break;
				case SetAsideMember.TrunkStaggerSetting: TrunkStaggerSetting = call.F0; break;
				case SetAsideMember.LeanBackDirectionRefreshSetting: LeanBackDirectionRefreshSetting = call.F0; break;
				case SetAsideMember.LeanBackMotionSetting: LeanBackMotionSetting = (EyesDriver.LeanBackMotion)call.I0; break;
				case SetAsideMember.LeanBackRetreatSecSetting: LeanBackRetreatSecSetting = call.F0; break;
				case SetAsideMember.LeanBackReturnSecSetting: LeanBackReturnSecSetting = call.F0; break;
				case SetAsideMember.ProximityWinsTheAxisSetting: ProximityWinsTheAxisSetting = call.B0; break;
				case SetAsideMember.ProximityAxesSetting: ProximityAxesSetting = (EyesDriver.ProximityAxes)call.I0; break;
				case SetAsideMember.ProximityOwnsWholeAxisSetting: ProximityOwnsWholeAxisSetting = call.B0; break;
				case SetAsideMember.NodListening: NodListening(call.F0, call.F1, call.I0); break;
				case SetAsideMember.ThinkingLookAwaysEnabled: ThinkingLookAwaysEnabled = call.B0; break;
				case SetAsideMember.CascadeChestEffortSetting: CascadeChestEffortSetting = call.F0; break;
				case SetAsideMember.CascadeAbdomenEffortSetting: CascadeAbdomenEffortSetting = call.F0; break;
				case SetAsideMember.CascadePredictHeadMotionSetting: CascadePredictHeadMotionSetting = call.B0; break;
				case SetAsideMember.RetargetFromBase: RetargetFromBase((EyesDriver.PostureBaseBone)call.I0, call.Q0); break;
				case SetAsideMember.RetargetFromBaseInBucket: RetargetFromBaseInBucket((EyesDriver.PostureBaseBone)call.I0, call.Q0, call.I1, call.B0); break;
				case SetAsideMember.PupilUnrestEnabled: PupilUnrestEnabled = call.B0; break;
				case SetAsideMember.PupilUnrestAmplitude: PupilUnrestAmplitude = call.F0; break;
				case SetAsideMember.NoticeLookTarget: NoticeLookTarget(call.V0); break;
				case SetAsideMember.OutOfReachConductSetting: OutOfReachConductSetting = (EyesDriver.OutOfReachConduct)call.I0; break;
				case SetAsideMember.PeripheralVisionConeSetting: PeripheralVisionConeSetting = call.V0; break;
				case SetAsideMember.MidLookJumpReactsSetting: MidLookJumpReactsSetting = call.B0; break;
				case SetAsideMember.SelfMotionReactsSetting: SelfMotionReactsSetting = call.B0; break;
				case SetAsideMember.CommittedMoveSnapsSetting: CommittedMoveSnapsSetting = call.B0; break;
				case SetAsideMember.SelfMotionReactionDelaySetting: SelfMotionReactionDelaySetting = call.F0; break;
				case SetAsideMember.SuspendHeadHoldSetting: SuspendHeadHoldSetting = call.F0; break;
				case SetAsideMember.ReorientDeficitIncludesMarginSetting: ReorientDeficitIncludesMarginSetting = call.B0; break;
				case SetAsideMember.EyePostResolveStrategySetting: EyePostResolveStrategySetting = (EyesDriver.EyePostResolveStrategy)call.I0; break;
				case SetAsideMember.SelfMotionConductSetting: SelfMotionConductSetting = (EyesDriver.SelfMotionConduct)call.I0; break;
				case SetAsideMember.DerivedVisibilityEnabledSetting: DerivedVisibilityEnabledSetting = call.B0; break;
				case SetAsideMember.PerceptionBasisSetting: PerceptionBasisSetting = (EyesDriver.GazePerceptionBasis)call.I0; break;
				case SetAsideMember.RequestBodyTurnSetting: RequestBodyTurnSetting = call.B0; break;
				case SetAsideMember.AnimatorMotionDeliberateSetting: AnimatorMotionDeliberateSetting = call.B0; break;
				case SetAsideMember.UnreportedBodyMotionDeliberateSetting: UnreportedBodyMotionDeliberateSetting = call.B0; break;
				case SetAsideMember.ExpectedMotionBlendSetting: ExpectedMotionBlendSetting = call.F0; break;
				case SetAsideMember.IdleSteadyingEnabledSetting: IdleSteadyingEnabledSetting = call.B0; break;
				case SetAsideMember.IdleSteadyingSetting: IdleSteadyingSetting = call.F0; break;
				case SetAsideMember.VcrGainSetting: VcrGainSetting = call.F0; break;
				case SetAsideMember.CcrGainSetting: CcrGainSetting = call.F0; break;
				case SetAsideMember.TrunkComfortSideSetting: TrunkComfortSideSetting = call.F0; break;
				case SetAsideMember.TrunkComfortDownSetting: TrunkComfortDownSetting = call.F0; break;
				case SetAsideMember.TrunkComfortUpSetting: TrunkComfortUpSetting = call.F0; break;
				case SetAsideMember.TrunkParticipatesAtSettleSetting: TrunkParticipatesAtSettleSetting = call.B0; break;
				case SetAsideMember.TrunkSettleEaseSecSetting: TrunkSettleEaseSecSetting = call.F0; break;
				case SetAsideMember.TrunkReturnEaseSecSetting: TrunkReturnEaseSecSetting = call.F0; break;
				case SetAsideMember.TrunkSwapConductSetting: TrunkSwapConductSetting = (EyesDriver.TrunkSwapConduct)call.I0; break;
				case SetAsideMember.TrunkGiveUpConductSetting: TrunkGiveUpConductSetting = (EyesDriver.TrunkGiveUpConduct)call.I0; break;
				case SetAsideMember.TrunkLingerSecSetting: TrunkLingerSecSetting = call.F0; break;
				case SetAsideMember.Posture: Posture = (EyesDriver.BiomechanicalPosture)call.I0; break;
				case SetAsideMember.SomethingBehindTheBack: SomethingBehindTheBack = call.I0 != 0; break;
				case SetAsideMember.ConvergenceMode: ConvergenceMode = (EyesDriver.EyeConvergenceMode)call.I0; break;
				case SetAsideMember.MinTargetDistance: MinTargetDistance = call.F0; break;
				case SetAsideMember.CloseTargetRelease: CloseTargetRelease = (EyesDriver.CloseTargetReleaseMode)call.I0; break;
				case SetAsideMember.BlinkFiringEnabled: BlinkFiringEnabled = call.B0; break;
				case SetAsideMember.BlinkIntervalUnevenness: BlinkIntervalUnevenness = call.F0; break;
				case SetAsideMember.BlinkVariationEnabled: BlinkVariationEnabled = call.B0; break;
				case SetAsideMember.ReleaseGazeImmediate: ReleaseGazeImmediate(); break;
				case SetAsideMember.LookAwayThinking: LookAwayThinking((LookAwayRequest)call.O0); break;
				case SetAsideMember.LookBack: LookBack(); break;
				case SetAsideMember.PaceRelaxationSetting: PaceRelaxationSetting = call.F0; break;
				case SetAsideMember.LookBalanceSetting: LookBalanceSetting = call.F0; break;
				case SetAsideMember.LookBalanceTiringSetting: LookBalanceTiringSetting = (LookBalanceTiring)call.I0; break;
				case SetAsideMember.SettlingSetting: SettlingSetting = (LookSettling)call.I0; break;
			}
		}
	}
}
