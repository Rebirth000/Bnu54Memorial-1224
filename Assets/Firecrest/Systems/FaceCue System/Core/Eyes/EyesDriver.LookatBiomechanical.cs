// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



























	public partial class EyesDriver
	{






#if FACECUE_PROFILERMARKERS
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerBiomechLoop =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Loop");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerBiomechVor =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Vor");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerBiomechFixational =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Fixational");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerBiomechReflexes =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Reflexes");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerBiomechRefind =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Refind");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerBiomechSeedPose =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.SeedPose");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerBiomechPlants =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Plants");











		private static readonly Unity.Profiling.ProfilerMarker s_MarkerLoopSetpoint =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Loop.Setpoint");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerLoopPlan =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Loop.Plan");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerLoopEyePlant =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Loop.EyePlant");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerLoopHeadChain =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Loop.HeadChain");
		private static readonly Unity.Profiling.ProfilerMarker s_MarkerLoopApplyChain =
			new Unity.Profiling.ProfilerMarker("FaceCue.Eyes.Biomech.Loop.ApplyChain");
#endif





		private const float BiomechanicalHeadActivationTauSec = 0.1f;




		private const float BiomechanicalSpindleLeadSec = 0.1f;



		private const float BiomechanicalCatchUpTrimTauSec = 0.2f;




		private const float BiomechanicalLaunchPushWidthSec = 0.10f;



		private const float BiomechanicalLaunchPushFullGain = 0.7f;





		private const float BiomechanicalModeExitErrRateDegPerSec = 8f;







		private const int BiomechanicalTargetMotionHistoryMax = 128;





		private const float BiomechanicalPolarPlanarEpsilon = 0.01f;




		private const float BiomechanicalGiveUpDwellSec = 1f;




		private const float BiomechanicalLeakTangentScaleDeg = 40f;






		private const float BiomechanicalLeakVisibleTauScale = 15f;




		private const float BiomechanicalFixFalloffSec = 0.15f;





		private const float BiomechanicalRoleEnterDeg = 0.5f;
		private const float BiomechanicalRoleExitDeg = 3f;






		private const float BiomechanicalTorsionRoleBlendSec = 0.6f;




		private const float BiomechanicalTwistFadeDeg = 3f;


		private const float BiomechanicalReturnSetpointDistanceM = 2f;




		private const float BiomechanicalReturnArrivalErrorDeg = 1.5f;
		private const float BiomechanicalReturnArrivalHeadVelDegPerSec = 3f;
		private const float BiomechanicalReturnArrivalEyeVelDegPerSec = 6f;



		private const float BiomechanicalMinFixationRangeM = 0.2f;



		[System.NonSerialized] private GazeEstimator _biomechanicalEstimator;





		internal bool HarnessHandoffSeedsEnabled { get; set; } = true;












		private Quaternion BiomechanicalSeedPose(Transform bone)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerBiomechSeedPose.Auto();
#endif

			if (!BoneThere(bone)) return Quaternion.identity;
			Quaternion basePose = RightingBasePose(bone);



			if (_seedChainFromPoseOnce) return basePose;








			if (_composer != null
				&& _composer.TryGetHoldProbeState(bone, out Quaternion held,
					out _, out _, out _, out _, out _, out _))
				return held * Quaternion.Inverse(SwayLocalDeltaOn(bone));
			return basePose;
		}







		private void SeedChainFromShownPose()
		{
			float fade = GazeHandoffFadeWeight;
			if (HeadThere)
			{
				float headWeight = (_debugForcedCervicalPushWeight ?? _headEngagement) * fade;
				_smoothedHeadLookat = Quaternion.Slerp(RightingBasePose(_headBone), _smoothedHeadLookat, headWeight);
			}
			int neckN = Mathf.Min(_smoothedNeckLookats.Length, _neckBones.Length);
			for (int i = 0; i < neckN; i++)
			{
				Transform bone = _neckBones[i].Bone;
				if (!BoneThere(bone)) continue;
				float bank = i < _neckEngagements.Length ? _neckEngagements[i] : 0f;
				float neckWeight = (_debugForcedCervicalPushWeight ?? bank) * fade;
				_smoothedNeckLookats[i] = Quaternion.Slerp(RightingBasePose(bone), _smoothedNeckLookats[i], neckWeight);
			}
		}


		private Quaternion ConditionHandoverTracks(Quaternion desired, float blend,
			ref Quaternion eased, float easedTau, float easedCap, ref float easedAdaptive,
			ref Quaternion own, float ownTau, float ownCap, ref float ownAdaptive, float dt)
		{
			eased = ConditionBoneOutput(eased, desired, false, easedTau, easedCap, ref easedAdaptive, dt);
			own = ConditionBoneOutput(own, desired, false, ownTau, ownCap, ref ownAdaptive, dt);
			return Quaternion.Slerp(eased, own, blend);
		}



		private void BeginHandoverTracks()
		{
			_handoverEasedLeftEye = _handoverOwnLeftEye = _smoothedLeftLookat;
			_handoverEasedRightEye = _handoverOwnRightEye = _smoothedRightLookat;
			_handoverEasedHead = _handoverOwnHead = _smoothedHeadLookat;
			_handoverOwnAdaptiveLeftEye = _adaptiveSpeedLeftEye;
			_handoverOwnAdaptiveRightEye = _adaptiveSpeedRightEye;
			_handoverOwnAdaptiveHead = _adaptiveSpeedHead;
			int neckN = Mathf.Min(_smoothedNeckLookats.Length, _handoverEasedNecks.Length);
			for (int i = 0; i < neckN; i++)
			{
				_handoverEasedNecks[i] = _handoverOwnNecks[i] = _smoothedNeckLookats[i];
				_handoverOwnAdaptiveNecks[i] = _adaptiveSpeedNeck[i];
			}
			int bodyN = Mathf.Min(_smoothedBodyLookats.Length, _handoverEasedBodies.Length);
			for (int i = 0; i < bodyN; i++)
			{
				_handoverEasedBodies[i] = _handoverOwnBodies[i] = _smoothedBodyLookats[i];
				_handoverOwnAdaptiveBodies[i] = _adaptiveSpeedBody[i];
			}
			_handoverTracksLive = true;
		}


		private void EndHandoverTracks()
		{
			_adaptiveSpeedLeftEye = _handoverOwnAdaptiveLeftEye;
			_adaptiveSpeedRightEye = _handoverOwnAdaptiveRightEye;
			_adaptiveSpeedHead = _handoverOwnAdaptiveHead;
			int neckN = Mathf.Min(_adaptiveSpeedNeck.Length, _handoverOwnAdaptiveNecks.Length);
			for (int i = 0; i < neckN; i++) _adaptiveSpeedNeck[i] = _handoverOwnAdaptiveNecks[i];
			int bodyN = Mathf.Min(_adaptiveSpeedBody.Length, _handoverOwnAdaptiveBodies.Length);
			for (int i = 0; i < bodyN; i++) _adaptiveSpeedBody[i] = _handoverOwnAdaptiveBodies[i];
			_handoverTracksLive = false;
		}





















		private Quaternion BiomechanicalSeedWorld(Quaternion headActualWorld)
		{


			return BiomechanicalRemoveHeadLocalContributions(headActualWorld, includeProsody: false);
		}






		private Quaternion BiomechanicalRemoveHeadLocalContributions(Quaternion actual, bool includeProsody)
		{
			var block = BiomechanicalInSpaceState;
			if (block == null) return actual;
			Quaternion result = actual;
			if (includeProsody && block.TryGetExpectedContribution(
					GazeLoopConsumer.NeckInnerLoop, GazeContribution.ProsodyHead, out Quaternion nod))
				result = Quaternion.Inverse(nod) * result;
			if (block.TryGetExpectedContribution(
					GazeLoopConsumer.NeckInnerLoop, GazeContribution.IdleSway, out Quaternion sway))
				result = Quaternion.Inverse(sway) * result;
			return result;
		}











		[System.NonSerialized] private bool _biomechanicalAimResumePending = true;




		[System.NonSerialized] private bool _biomechanicalResumeSeedsWarm;






		[Tooltip("How long the head and eyes take to settle onto the Biomechanical engine's look after a smooth " +
		         "switch to it, in seconds.\n\nFor this long the eyes and the head ease onto where the engine " +
		         "wants them instead of moving there at full speed.\n\nShorter: snappier.\nLonger: gentler, a " +
		         "slow drift onto the target.")]
		[SerializeField, Range(0f, 1f)] private float _engineSwitchGlideSec = 0.8f;

		[Tooltip("How fast the eyes may travel while settling onto the new engine's look after a smooth " +
		         "engine switch, in degrees per second.\n\n" +
		         "Lower makes the eyes glide onto the target after a switch, higher lets them jump there.")]
		[SerializeField, Range(10f, 600f)] private float _engineSwitchEyeSpeedDegPerSec = 150f;

		[Tooltip("How softly the eyes start and stop while settling after a smooth engine switch, in " +
		         "seconds.\n\n" +
		         "Higher rounds off the start and the end of the eye's travel, zero lets it run at a steady " +
		         "speed.")]
		[SerializeField, Range(0f, 0.5f)] private float _engineSwitchEyeEaseSec = 0.3f;

		[Tooltip("How softly the head, neck and trunk start and stop while settling after a smooth engine " +
		         "switch, in seconds.\n\n" +
		         "Higher rounds off the small lift of the head and the turn of the trunk as the new engine takes " +
		         "its own pose, zero lets them move at their own pace.")]
		[SerializeField, Range(0f, 0.5f)] private float _engineSwitchChainEaseSec = 0.25f;

		[System.NonSerialized] private double _biomechanicalHandoverEaseUntilSec = double.NegativeInfinity;
		[System.NonSerialized] private double _biomechanicalHandoverEaseStartSec = double.NegativeInfinity;





		[System.NonSerialized] private bool _handoverTracksLive;
		[System.NonSerialized] private Quaternion _handoverEasedLeftEye = Quaternion.identity;
		[System.NonSerialized] private Quaternion _handoverEasedRightEye = Quaternion.identity;
		[System.NonSerialized] private Quaternion _handoverEasedHead = Quaternion.identity;
		[System.NonSerialized] private Quaternion _handoverOwnLeftEye = Quaternion.identity;
		[System.NonSerialized] private Quaternion _handoverOwnRightEye = Quaternion.identity;
		[System.NonSerialized] private Quaternion _handoverOwnHead = Quaternion.identity;
		[System.NonSerialized] private Quaternion[] _handoverEasedNecks = System.Array.Empty<Quaternion>();
		[System.NonSerialized] private Quaternion[] _handoverOwnNecks = System.Array.Empty<Quaternion>();
		[System.NonSerialized] private Quaternion[] _handoverEasedBodies = System.Array.Empty<Quaternion>();
		[System.NonSerialized] private Quaternion[] _handoverOwnBodies = System.Array.Empty<Quaternion>();


		[System.NonSerialized] private float _handoverOwnAdaptiveLeftEye;
		[System.NonSerialized] private float _handoverOwnAdaptiveRightEye;
		[System.NonSerialized] private float _handoverOwnAdaptiveHead;
		[System.NonSerialized] private float[] _handoverOwnAdaptiveNecks = System.Array.Empty<float>();
		[System.NonSerialized] private float[] _handoverOwnAdaptiveBodies = System.Array.Empty<float>();




		[System.NonSerialized] private Quaternion _settledLeftEyeLocal = Quaternion.identity;
		[System.NonSerialized] private Quaternion _settledRightEyeLocal = Quaternion.identity;
		[System.NonSerialized] private bool _settledEyeLocalsValid;
		[System.NonSerialized] private int _biomechanicalAimIdleTicks;


		[System.NonSerialized] private Vector4 _biomechanicalDiagResumeSeed;
		internal Vector4 DiagBiomechanicalResumeSeed => _biomechanicalDiagResumeSeed;
		[System.NonSerialized] private GazeDistributor _biomechanicalDistributor;
		[System.NonSerialized] private GazePlant _biomechanicalEyePlantAz;
		[System.NonSerialized] private GazePlant _biomechanicalEyePlantEl;
		[System.NonSerialized] private GazePlant _biomechanicalHeadPlantAz;
		[System.NonSerialized] private GazePlant _biomechanicalHeadPlantEl;




		[System.NonSerialized] private GazePlant _biomechanicalCommandShadowAz;
		[System.NonSerialized] private GazePlant _biomechanicalCommandShadowEl;



		[System.NonSerialized] private float _biomechanicalLaunchPushElapsed = 1000f;
		[System.NonSerialized] private float _biomechanicalLaunchPushDriveAz;
		[System.NonSerialized] private float _biomechanicalLaunchPushDriveEl;
		[System.NonSerialized] private float _biomechanicalLaunchPushPeakSpeed;

		[System.NonSerialized] private float _biomechanicalTwistWeight = 1f;
		[System.NonSerialized] private GazeLoop _biomechanicalHeadActivationAz;
		[System.NonSerialized] private GazeLoop _biomechanicalHeadActivationEl;

		[System.NonSerialized] private float _biomechanicalBuildUpAz;
		[System.NonSerialized] private float _biomechanicalBuildUpEl;




		[System.NonSerialized] private float _biomechanicalCachedEyeTau1Ms;
		[System.NonSerialized] private float _biomechanicalAppliedEyeTau1Ms;
		[System.NonSerialized] private float _biomechanicalCachedEyeTau2Ms;
		[System.NonSerialized] private float _biomechanicalCachedHeadInertia;
		[System.NonSerialized] private float _biomechanicalCachedHeadDamping;
		[System.NonSerialized] private float _biomechanicalCachedHeadStiffness;
		[System.NonSerialized] private float _biomechanicalCachedCommandDampingSec;




		[System.NonSerialized] private int _biomechanicalNonFiniteRecoveries;
		[System.NonSerialized] private string _biomechanicalLastNonFiniteField;
		[System.NonSerialized] private bool _biomechanicalNonFiniteEpisodeOpen;
		[System.NonSerialized] private int _biomechanicalSeenBlockRejections;



		[System.NonSerialized] private float _biomechanicalLastGazeErrorAzDeg;
		[System.NonSerialized] private float _biomechanicalLastGazeErrorElDeg;


		[System.NonSerialized] private GazeLoop _biomechanicalVcrAz;
		[System.NonSerialized] private GazeLoop _biomechanicalVcrEl;
		[System.NonSerialized] private GazeLoop _biomechanicalCcrAz;
		[System.NonSerialized] private GazeLoop _biomechanicalCcrEl;


		[System.NonSerialized] private float _biomechanicalHeldReflexDriveAz;
		[System.NonSerialized] private float _biomechanicalHeldReflexDriveEl;




		[System.NonSerialized] private bool _biomechanicalIdleSteadyingLive;
		[System.NonSerialized] private Quaternion _biomechanicalIdleSteadyingHeadWorldDelta = Quaternion.identity;
		[System.NonSerialized] private Transform[] _biomechanicalIdleSteadyingNeckBones = new Transform[0];
		[System.NonSerialized] private Quaternion[] _biomechanicalIdleSteadyingNeckWorldDeltas = new Quaternion[0];
		[System.NonSerialized] private int _biomechanicalIdleSteadyingNeckCount;
		[System.NonSerialized] private int _biomechanicalIdleSteadyingTicks;



		[System.NonSerialized] private double _biomechanicalLastReflexClockSec;
		[System.NonSerialized] private bool _biomechanicalReflexClockValid;




		[System.NonSerialized] private float _biomechanicalReflexPrevHeadAz;
		[System.NonSerialized] private float _biomechanicalReflexPrevHeadEl;
		[System.NonSerialized] private float _biomechanicalReflexPrevShadowAz;
		[System.NonSerialized] private float _biomechanicalReflexPrevShadowEl;
		[System.NonSerialized] private bool _biomechanicalHasReflexPrevPlants;


		[System.NonSerialized] private float _biomechanicalPrevOnTrunkAz;
		[System.NonSerialized] private float _biomechanicalPrevOnTrunkEl;
		[System.NonSerialized] private bool _biomechanicalHasPrevOnTrunk;


		[System.NonSerialized] private Vector3 _biomechanicalPrevAnchorPos;
		[System.NonSerialized] private bool _biomechanicalHasPrevAnchor;




		[System.NonSerialized] private float _biomechanicalVorInjectedAz;
		[System.NonSerialized] private float _biomechanicalVorInjectedEl;



		[System.NonSerialized] private Quaternion _biomechanicalPrevSwayDelta;
		[System.NonSerialized] private bool _biomechanicalHasPrevSway;
		[System.NonSerialized] private Quaternion _biomechanicalPrevProsodyDelta;
		[System.NonSerialized] private bool _biomechanicalHasPrevProsody;
		[System.NonSerialized] private Quaternion _biomechanicalPrevBreathLean;
		[System.NonSerialized] private bool _biomechanicalHasPrevBreath;



		[System.NonSerialized] internal bool DebugPinTranslationalVorDead;
		[System.NonSerialized] internal bool DebugForceVorCountermandOff;









		[System.NonSerialized] internal float DebugPinClassificationThresholdDeg = -1f;





		[System.NonSerialized] internal bool DebugPinSustainZero;






		[System.NonSerialized] private bool _biomechanicalModeFast;
		[System.NonSerialized] private bool _biomechanicalShiftClassFast;
		[System.NonSerialized] private int _biomechanicalSaccadicTransitions;
		[System.NonSerialized] private float _biomechanicalPrevModeErrMag;
		[System.NonSerialized] private bool _biomechanicalHasPrevModeErr;





		private enum BiomechanicalLaunchCause
		{
			None,
			FromSettled,
			MidLookJump,
			SelfMotion,
			GrowingCatchUp,
		}

		[System.NonSerialized] private bool _biomechanicalLaunchThisStep;
		[System.NonSerialized] private int _biomechanicalLaunchCount;
		[System.NonSerialized] private BiomechanicalLaunchCause _biomechanicalLaunchCause;
		[System.NonSerialized] private bool _biomechanicalLaunchToRest;
		[System.NonSerialized] private float _biomechanicalLaunchSizeDeg;
		[System.NonSerialized] private float _biomechanicalLaunchDemandAz;
		[System.NonSerialized] private float _biomechanicalLaunchDemandEl;
		[System.NonSerialized] private float _biomechanicalLaunchGazeErrorAz;
		[System.NonSerialized] private float _biomechanicalLaunchGazeErrorEl;









		[System.NonSerialized] private float _biomechanicalTargetMotionAzDegPerSec;
		[System.NonSerialized] private float _biomechanicalTargetMotionElDegPerSec;
		[System.NonSerialized] private float _biomechanicalTargetMotionDegPerSec;
		[System.NonSerialized] private float _biomechanicalTargetMotionRawDegPerSec;






		[System.NonSerialized] private bool _biomechanicalTargetBelievedStill;





		[System.NonSerialized] private bool _biomechanicalPursuitServoDuringCatchUp = true;
		[System.NonSerialized] private bool _biomechanicalPursuitServoLive;

		internal bool BiomechanicalPursuitServoDuringCatchUp
		{
			get => _biomechanicalPursuitServoDuringCatchUp;
			set => _biomechanicalPursuitServoDuringCatchUp = value;
		}

		internal bool DiagBiomechanicalPursuitServoLive => _biomechanicalPursuitServoLive;


		[System.NonSerialized] private bool _biomechanicalPursuitServoUncapped = true;

		internal bool BiomechanicalPursuitServoUncapped
		{
			get => _biomechanicalPursuitServoUncapped;
			set => _biomechanicalPursuitServoUncapped = value;
		}
		[System.NonSerialized] private float _biomechanicalSettleConditionSec;
		[System.NonSerialized] private bool _biomechanicalHoldCommitted;




		[System.NonSerialized] private int _biomechanicalHoldCommitTransitions;
		[System.NonSerialized] private float _biomechanicalLastErrRateSignedDegPerSec;







		[System.NonSerialized] private readonly GazeWorldAnchor _biomechanicalHoldDemandLatch
			= new GazeWorldAnchor();


		[System.NonSerialized] private bool _biomechanicalDiagReleaseDemanded;
		[System.NonSerialized] private bool _biomechanicalNearPole;
		[System.NonSerialized] private bool _biomechanicalReleaseLatched;




		[System.NonSerialized] private BiomechanicalTargetMotionSample[] _biomechanicalTargetMotionHistory;
		[System.NonSerialized] private int _biomechanicalTargetMotionHistoryHead;
		[System.NonSerialized] private int _biomechanicalTargetMotionHistoryDepth;




		[System.NonSerialized] private bool _biomechanicalEyeSaturated;





		[System.NonSerialized] private bool _biomechanicalTwistAwaitSettle;


		[System.NonSerialized] private float _biomechanicalGiveUpDwellElapsedSec;





		[System.NonSerialized] private float _biomechanicalFixDriftAzDeg;
		[System.NonSerialized] private float _biomechanicalFixDriftElDeg;
		[System.NonSerialized] private float _biomechanicalFixLeakAzDeg;
		[System.NonSerialized] private float _biomechanicalFixLeakElDeg;
		[System.NonSerialized] private double _biomechanicalNextMicrosaccadeAtSec;
		[System.NonSerialized] private bool _biomechanicalMicrosaccadeScheduled;
		[System.NonSerialized] private System.Random _biomechanicalFixRng;
		[System.NonSerialized] private int _biomechanicalFixRngVersion;
		[System.NonSerialized] private System.Random _biomechanicalFixTimingRng;
		[System.NonSerialized] private int _biomechanicalFixTimingRngVersion;



		[System.NonSerialized] private bool _biomechanicalLeakTargetVisible;



		private const float BiomechanicalSustainRateCapDegPerSec = 18f;



		private const float BiomechanicalLandingFloorTailSec = 0.25f;
		[System.NonSerialized] private float _biomechanicalLandingFloorRemainSec;



		[System.NonSerialized] private float _biomechanicalLeanRateAzDegPerSec;
		[System.NonSerialized] private float _biomechanicalLeanRateElDegPerSec;
		[System.NonSerialized] private float _biomechanicalLeanPrevAzDeg;
		[System.NonSerialized] private float _biomechanicalLeanPrevElDeg;


		private const float BiomechanicalLandingOvershootStartShare = 0.4f;


		private const float BiomechanicalLandingOvershootMinPeakDegPerSec = 20f;
		[System.NonSerialized] private bool _biomechanicalOvershootShiftPrev;
		[System.NonSerialized] private bool _biomechanicalOvershootArmed;
		[System.NonSerialized] private float _biomechanicalOvershootLaunchAzDeg;
		[System.NonSerialized] private float _biomechanicalOvershootLaunchElDeg;
		[System.NonSerialized] private float _biomechanicalOvershootPeakDegPerSec;
		[System.NonSerialized] private float _biomechanicalOvershootLineAzDeg;
		[System.NonSerialized] private float _biomechanicalOvershootLineElDeg;
		[System.NonSerialized] private float _biomechanicalOvershootElapsedSec = -1f;



		private const float BiomechanicalSustainEyeMarginDeg = 3f;





		private const float BiomechanicalComfortYawShrinkFloor = 0.5f;



		private const float BiomechanicalReturnCompletionErrorDeg = 0.25f;




		private const float BiomechanicalReturnCompletionHoldSec = 1f;





		private const float BiomechanicalPoleAzLatchTauSec = 0.05f;



		private const float BiomechanicalCouplingTauSec = 0.15f;




		private const float BiomechanicalCouplingAxisFloorShare = 0.25f;




		private const float BiomechanicalCouplingRegrowDeg = 0.5f;
		private const float BiomechanicalCouplingTurnMinDeg = 4f;
		private const float BiomechanicalCouplingTurnCos = 0.7071f;



		private const float BiomechanicalEyeTargetFreeEpsilonDeg = 1e-3f;




		private const float BiomechanicalGazeLandedDeg = 2f;



		private const float BiomechanicalEyeRedoHz = 240f;
		private const int BiomechanicalEyeRedoMaxSubsteps = 128;


		[System.NonSerialized] private readonly GazePlant _biomechanicalRedoHeadAz = GazePlant.FromMassSpringDamper(1f, 0f, 1f);
		[System.NonSerialized] private readonly GazePlant _biomechanicalRedoHeadEl = GazePlant.FromMassSpringDamper(1f, 0f, 1f);
		[System.NonSerialized] private readonly GazePlant _biomechanicalRedoShadowAz = GazePlant.FromMassSpringDamper(1f, 0f, 1f);
		[System.NonSerialized] private readonly GazePlant _biomechanicalRedoShadowEl = GazePlant.FromMassSpringDamper(1f, 0f, 1f);
		[System.NonSerialized] private readonly float[] _biomechanicalRedoHeadPathAz = new float[BiomechanicalEyeRedoMaxSubsteps + 1];
		[System.NonSerialized] private readonly float[] _biomechanicalRedoHeadPathEl = new float[BiomechanicalEyeRedoMaxSubsteps + 1];
		[System.NonSerialized] private readonly float[] _biomechanicalRedoHeadVelAz = new float[BiomechanicalEyeRedoMaxSubsteps + 1];
		[System.NonSerialized] private readonly float[] _biomechanicalRedoHeadVelEl = new float[BiomechanicalEyeRedoMaxSubsteps + 1];



		private struct BiomechanicalEyeGates
		{
			public bool FreeAz, OpenAz, FreeEl, OpenEl;

			public bool SameAs(BiomechanicalEyeGates other)
				=> FreeAz == other.FreeAz && OpenAz == other.OpenAz && FreeEl == other.FreeEl && OpenEl == other.OpenEl;
		}



		private struct BiomechanicalEyeStep
		{
			public float TargetAz, TargetEl;
			public float HeadAz, HeadEl;
			public float DriveAz, DriveEl;
			public float FixationalAz, FixationalEl;
			public bool Coupled;
			public float CounterAz, CounterEl;
			public BiomechanicalEyeGates Gates;
			public float HeadStartAz, HeadStartEl, HeadStartVelAz, HeadStartVelEl;
			public float ShadowStartAz, ShadowStartEl, ShadowStartVelAz, ShadowStartVelEl;
			public float ShadowDriveAz, ShadowDriveEl, ReflexDriveAz, ReflexDriveEl;
			public Vector3 Anchor, ZeroRef, Up;
		}




		[System.NonSerialized] private float _biomechanicalCplR0Az;
		[System.NonSerialized] private float _biomechanicalCplR0El;
		[System.NonSerialized] private float _biomechanicalCplCorrAz;
		[System.NonSerialized] private float _biomechanicalCplCorrEl;
		[System.NonSerialized] private bool _biomechanicalCplShiftPrev;
		[System.NonSerialized] private bool _biomechanicalCplRayForming;
		[System.NonSerialized] private float _biomechanicalCplPrevErrDeg;





		[System.NonSerialized] private float _biomechanicalHandoffBlendAz;
		[System.NonSerialized] private float _biomechanicalHandoffBlendEl;
		[System.NonSerialized] private bool _biomechanicalHandoffPrimed;






		[System.NonSerialized] private float _biomechanicalDiagDemandAz;
		[System.NonSerialized] private float _biomechanicalDiagDemandEl;
		[System.NonSerialized] private GazeKneeEdges _biomechanicalDiagKneeEdges;
		[System.NonSerialized] private bool _biomechanicalDiagInboundAz;
		[System.NonSerialized] private bool _biomechanicalDiagInboundEl;
		[System.NonSerialized] private float _biomechanicalDiagLandAz;
		[System.NonSerialized] private float _biomechanicalDiagLandEl;
		[System.NonSerialized] private Vector3 _biomechanicalDiagTrunkExpectedVel;
		[System.NonSerialized] private int _biomechanicalDiagSustainPhase;






		[System.NonSerialized] private float _biomechanicalDiagHeadBoneAz;
		[System.NonSerialized] private float _biomechanicalDiagHeadBoneEl;





		[System.NonSerialized] private float _biomechanicalDiagHeadBuiltRollDeg;
		[System.NonSerialized] private float _biomechanicalDiagHeadDesiredRollDeg;
		[System.NonSerialized] private float _biomechanicalDiagHeadSmoothedRollDeg;
		[System.NonSerialized] private float _biomechanicalDiagTwistAppliedRollDeg;





		[System.NonSerialized] private float _biomechanicalDiagChainOverflowAz;
		[System.NonSerialized] private float _biomechanicalDiagChainOverflowEl;



		[System.NonSerialized] private bool _biomechanicalDiagOutsideComfortCone;





		[System.NonSerialized] private float _biomechanicalDiagComfortDownAtBearingDeg;
		[System.NonSerialized] private float _biomechanicalDiagComfortUpAtBearingDeg;






		[System.NonSerialized] private float _biomechanicalDiagEyeStopHeadroomYawDeg;
		[System.NonSerialized] private float _biomechanicalDiagEyeStopHeadroomPitchDeg;









		[System.NonSerialized] private readonly GazeWorldAnchor _biomechanicalSustain
			= new GazeWorldAnchor();
		[System.NonSerialized] private float _biomechanicalLastErrRateDegPerSec;
		[System.NonSerialized] private float _biomechanicalLastErrMagDeg;
		[System.NonSerialized] private float _biomechanicalCompletionHoldSec;

		[System.NonSerialized] private bool _biomechanicalRestRegime;





		[System.NonSerialized] private float _biomechanicalSusEndpointAz;
		[System.NonSerialized] private float _biomechanicalSusEndpointEl;


		[System.NonSerialized] private float _biomechanicalLastKneeDriveAz;
		[System.NonSerialized] private float _biomechanicalLastKneeDriveEl;






		[System.NonSerialized] internal bool DebugCaptureKneeInput;
		[System.NonSerialized] private float _biomechanicalLastKneeInputAz;
		[System.NonSerialized] private float _biomechanicalLastKneeInputEl;
		[System.NonSerialized] private float _biomechanicalLastKneeInputCmdAz;
		[System.NonSerialized] private float _biomechanicalLastKneeInputCmdEl;



		[System.NonSerialized] private bool _biomechanicalKneeInputTwinValid;



		[System.NonSerialized] private float _biomechanicalPoleAzLatchDeg;


		private System.Random BiomechanicalFixRng
			=> FacialRng.Resolve(ref _biomechanicalFixRng, ref _biomechanicalFixRngVersion,
				_brain, FacialRng.DriftSalt);

		private System.Random BiomechanicalFixTimingRng
			=> FacialRng.Resolve(ref _biomechanicalFixTimingRng, ref _biomechanicalFixTimingRngVersion,
				_brain, FacialRng.SaccadeSalt);




		private void ComputeLookatBiomechanical(Transform target, float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerComputeLookatBiomechanical.Auto();
#endif

			CaptureRestPosesIfNeeded();



			if (dt <= 0f) return;

			EnsureBiomechanicalElements();


			AuditBiomechanicalStateFinite();
			_inSpaceStateClockSec += dt;
			StepBiomechanicalShiftExit();




			bool restLook = ReferenceEquals(target, _biomechanicalRestStandIn);
			_biomechanicalRestLookActive = restLook;

			Vector3 anchor = ResolveBiomechanicalAnchor();
			Vector3 characterUp = ResolveCharacterUp();
			Vector3 zeroRef = ResolveTrunkReferenceForward();





			ObserveBiomechanicalEpisodeTarget(target);




			StepBiomechanicalSelfMotionGate(dt);








			bool appVisible = restLook || CurrentLookTargetVisibleForTracking();
			bool known = ResolveBiomechanicalPerception(ReadTargetPosition(target), appVisible,
				anchor, characterUp, zeroRef) || restLook;
			_biomechanicalLeakTargetVisible = known;



			_biomechanicalEstimator.Observe(ReadTargetPosition(target), known, _inSpaceStateClockSec,
				anchor, jumpable: !restLook, reacquireLineDeg: _biomechanicalModeThresholdDeg);


			if (_biomechanicalEstimator.JumpedOnLastObservation)
			{
				_strainClock.Renew();
				ClearBiomechanicalHoldCommitment();
			}




			if (!_biomechanicalEstimator.HasSetpoint)
			{
				_biomechanicalEstimator.SeedBelief(ReadTargetPosition(target));
				if (_reorientState == GazeReorientState.None)
				{
					_reorientState = GazeReorientState.AssignedUnseen;
					_seedTryPending = true;
				}
			}







			float slowTrim = Mathf.Max(0.05f, _biomechanicalSlowTrimTauSec);
			_biomechanicalEstimator.Advance(
				dt, _biomechanicalEstimateFidelity, _biomechanicalEstimateBreakDegPerSec,
				_biomechanicalVerticalTrackingRatio, characterUp, anchor,
				_biomechanicalModeFast ? BiomechanicalCatchUpTrimTauSec : slowTrim,
				_biomechanicalGiveUpPersistenceSec,
				_biomechanicalModeFast && _biomechanicalShiftClassFast
					? BiomechanicalCatchUpTrimTauSec
					: slowTrim,




				holdBlindClock:
					(_seedTryPending && _reorientState == GazeReorientState.AssignedUnseen)
					|| BiomechanicalMotionHoldActive);





			if (_biomechanicalEstimator.HasGivenUp)
				_biomechanicalGiveUpDwellElapsedSec += dt;
			else
				_biomechanicalGiveUpDwellElapsedSec = 0f;




			StepBiomechanicalReachBackbone(anchor, characterUp, zeroRef);
			StepBiomechanicalClassification(dt);

			StepBiomechanicalTargetMotion(anchor, characterUp, zeroRef, dt);
			StepBiomechanicalDetectionEntry(anchor);



			StepBiomechanicalSelfTurnSensor(zeroRef);




			ResolveBiomechanicalGovernedDemand(anchor, characterUp, zeroRef, dt,
				out Vector3 setpointPos, out Vector3 setpointHeadPos);

			StepBiomechanicalLoop(setpointPos, setpointHeadPos, dt);
		}




		private static bool IsBiomechanicalHeadQuiet(float headSpeedDegPerSec, float leanRateDegPerSec)
			=> Mathf.Abs(headSpeedDegPerSec) < BiomechanicalReturnArrivalHeadVelDegPerSec
			   || Mathf.Abs(headSpeedDegPerSec + leanRateDegPerSec) < BiomechanicalReturnArrivalHeadVelDegPerSec;













		private void StepBiomechanicalShiftExit()
		{
			if (!_biomechanicalModeFast || !_biomechanicalHasPrevModeErr) return;
			if (_biomechanicalLastErrRateDegPerSec < BiomechanicalModeExitErrRateDegPerSec
				&& IsBiomechanicalHeadQuiet(_biomechanicalHeadPlantAz.VelocityDegPerSec, _biomechanicalLeanRateAzDegPerSec)
				&& IsBiomechanicalHeadQuiet(_biomechanicalHeadPlantEl.VelocityDegPerSec, _biomechanicalLeanRateElDegPerSec)
				&& Mathf.Abs(_biomechanicalEyePlantAz.VelocityDegPerSec) < BiomechanicalReturnArrivalEyeVelDegPerSec
				&& Mathf.Abs(_biomechanicalEyePlantEl.VelocityDegPerSec) < BiomechanicalReturnArrivalEyeVelDegPerSec)
			{
				_biomechanicalModeFast = false;


				_seedTryPending = false;
			}
		}




		[System.NonSerialized] private Transform _biomechanicalRestStandIn;
		[System.NonSerialized] private Vector3 _biomechanicalRestStandInPosition;
		[System.NonSerialized] private bool _biomechanicalRestLookActive;

		private Transform ResolveBiomechanicalRestStandIn()
		{
			if (!StandInThere) MakeRestStandIn();
			return _biomechanicalRestStandIn;
		}


		private bool StandInThere => _bonesHeld ? _standInThereHeld : StandInThereNow();

		[MainThreadOnly]
		private bool StandInThereNow()
		{
			FaceCueMainThread.Require();
			return _biomechanicalRestStandIn != null;
		}


		[MainThreadOnly]
		private void MakeRestStandIn()
		{
			FaceCueMainThread.Require();
			var go = new GameObject("FaceCue Rest Aim");
			go.hideFlags = HideFlags.HideAndDontSave;
			_biomechanicalRestStandIn = go.transform;
			_standInThereHeld = true;
		}












		private bool ComputeLookatBiomechanicalReturn(float dt)
		{

			if (dt <= 0f) return false;







			Transform standIn = ResolveBiomechanicalRestStandIn();
			_biomechanicalRestStandInPosition = ResolveBiomechanicalAnchor()
				+ BiomechanicalRestAimDirection(
					ResolveTrunkReferenceForward(), ResolveCharacterUp())
				* BiomechanicalReturnSetpointDistanceM;
			ComputeLookatBiomechanical(standIn, dt);



			_biomechanicalRestRegime = true;

			bool nearArrival =
				Mathf.Abs(_biomechanicalLastGazeErrorAzDeg) < BiomechanicalReturnArrivalErrorDeg
				&& Mathf.Abs(_biomechanicalLastGazeErrorElDeg) < BiomechanicalReturnArrivalErrorDeg
				&& Mathf.Abs(_biomechanicalHeadPlantAz.VelocityDegPerSec) < BiomechanicalReturnArrivalHeadVelDegPerSec
				&& Mathf.Abs(_biomechanicalHeadPlantEl.VelocityDegPerSec) < BiomechanicalReturnArrivalHeadVelDegPerSec
				&& Mathf.Abs(_biomechanicalEyePlantAz.VelocityDegPerSec) < BiomechanicalReturnArrivalEyeVelDegPerSec
				&& Mathf.Abs(_biomechanicalEyePlantEl.VelocityDegPerSec) < BiomechanicalReturnArrivalEyeVelDegPerSec;















			if (!nearArrival)
			{
				_biomechanicalCompletionHoldSec = 0f;
				return false;
			}
			_biomechanicalCompletionHoldSec += dt;
			if (_biomechanicalCompletionHoldSec < BiomechanicalReturnCompletionHoldSec) return false;
			_biomechanicalSustain.GetChart(ResolveTrunkReferenceForward(), ResolveCharacterUp(),
				out float sustainAz, out float sustainEl);
			return Mathf.Abs(_biomechanicalLastGazeErrorAzDeg) < BiomechanicalReturnCompletionErrorDeg
				&& Mathf.Abs(_biomechanicalLastGazeErrorElDeg) < BiomechanicalReturnCompletionErrorDeg
				&& Mathf.Abs(sustainAz - _biomechanicalSusEndpointAz)
					< BiomechanicalReturnCompletionErrorDeg
				&& Mathf.Abs(sustainEl - _biomechanicalSusEndpointEl)
					< BiomechanicalReturnCompletionErrorDeg;
		}





		private void StepBiomechanicalLoop(Vector3 setpointPos, Vector3 setpointHeadPos, float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerBiomechLoop.Auto();
			s_MarkerLoopSetpoint.Begin();
#endif


			_biomechanicalLaunchThisStep = false;

			Vector3 characterUp = ResolveCharacterUp();
			Vector3 zeroRef = ResolveTrunkReferenceForward();
			Vector3 anchor = ResolveBiomechanicalAnchor();

			Vector3 toSetpoint = setpointPos - anchor;
			if (toSetpoint.sqrMagnitude < 1e-6f) return;


			if (!ComputeYawPitchDeltaWorld(zeroRef, toSetpoint.normalized, characterUp,
				out float azTarget, out float elTarget))
				return;


			float azTargetHead = azTarget, elTargetHead = elTarget;
			Vector3 toSetpointHead = setpointHeadPos - anchor;
			if (toSetpointHead.sqrMagnitude >= 1e-6f)
				ComputeYawPitchDeltaWorld(zeroRef, toSetpointHead.normalized, characterUp,
					out azTargetHead, out elTargetHead);




			Quaternion headActualWorld =
				DiagInSpaceActual(GazeStateSegment.Head, out Quaternion blockHead) ? blockHead
				: HeadThere ? ReadBoneWorld(_headBone)
				: Quaternion.identity;
			float azHead = 0f, elHead = 0f;
			if (HeadThere)
				ComputeYawPitchDeltaWorld(zeroRef, headActualWorld * HeadOpticalFwd, characterUp,
					out azHead, out elHead);













			if (_biomechanicalAimResumePending)
			{
				_biomechanicalAimResumePending = false;
				_biomechanicalAimIdleTicks = 0;











				bool engaging = _biomechanicalEstimator != null
					&& _biomechanicalEstimator.HasSetpoint
					&& !_biomechanicalRestLookActive;
				if (HarnessHandoffSeedsEnabled && engaging)
				{
					float seedAz = azHead, seedEl = elHead;
					if (HeadThere)
					{
						Quaternion seedWorld = BiomechanicalSeedWorld(headActualWorld);
						if (ComputeYawPitchDeltaWorld(zeroRef, seedWorld * HeadOpticalFwd,
							characterUp, out float boneAz, out float boneEl))
						{
							seedAz = boneAz;
							seedEl = boneEl;
						}
					}
					_biomechanicalDiagResumeSeed = new Vector4(seedAz, seedEl, azHead, elHead);
					_biomechanicalHeadPlantAz.Reset(seedAz, 0f);
					_biomechanicalHeadPlantEl.Reset(seedEl, 0f);
					_biomechanicalCommandShadowAz.Reset(seedAz, 0f);
					_biomechanicalCommandShadowEl.Reset(seedEl, 0f);
					_biomechanicalHasReflexPrevPlants = false;
					if (_biomechanicalResumeSeedsWarm)
					{



						_biomechanicalHeadActivationAz.Seed(seedAz * _biomechanicalHeadPlantAz.Stiffness);
						_biomechanicalHeadActivationEl.Seed(seedEl * _biomechanicalHeadPlantEl.Stiffness);
						_biomechanicalBuildUpAz = seedAz * _biomechanicalHeadPlantAz.Stiffness;
						_biomechanicalBuildUpEl = seedEl * _biomechanicalHeadPlantEl.Stiffness;



						if (PipelineLeftEyeThere && _biomechanicalEyePlantAz != null
							&& DiagInSpaceActual(GazeStateSegment.Eye, out Quaternion eyeActualWorld)
							&& ComputeYawPitchDeltaWorld(zeroRef, eyeActualWorld * LeftEyeOpticalFwd,
								characterUp, out float gazeAz, out float gazeEl))
						{
							_biomechanicalEyePlantAz.Reset(gazeAz - seedAz, 0f);
							_biomechanicalEyePlantEl.Reset(gazeEl - seedEl, 0f);
						}





						_biomechanicalSustain.SetFromChart(seedAz, seedEl, zeroRef, characterUp);
						_biomechanicalSusEndpointAz = seedAz;
						_biomechanicalSusEndpointEl = seedEl;




						if (_settledEyeLocalsValid)
						{
							_smoothedLeftLookat = _settledLeftEyeLocal;
							_smoothedRightLookat = _settledRightEyeLocal;
						}
						SeedChainFromShownPose();
						_biomechanicalHandoverEaseStartSec = _inSpaceStateClockSec;
						_biomechanicalHandoverEaseUntilSec = _inSpaceStateClockSec + _engineSwitchGlideSec;
						_handoverTracksLive = false;
					}
				}
			}
			_biomechanicalResumeSeedsWarm = false;
			_biomechanicalAimIdleTicks = 0;




			float azHeadCmd = azHead, elHeadCmd = elHead;
			_biomechanicalKneeInputTwinValid = false;
			if (DebugCaptureKneeInput
				&& HeadThere
				&& DiagInSpaceCommanded(GazeStateSegment.Head, out Quaternion blockHeadCmd))
			{
				ComputeYawPitchDeltaWorld(zeroRef, blockHeadCmd * HeadOpticalFwd, characterUp,
					out azHeadCmd, out elHeadCmd);
				_biomechanicalKneeInputTwinValid = true;
			}



			float eyeAz = _biomechanicalEyePlantAz.AngleDeg;
			float eyeEl = _biomechanicalEyePlantEl.AngleDeg;

			float gazeErrorAz = azTarget - (azHead + eyeAz);
			float gazeErrorEl = elTarget - (elHead + eyeEl);
			_biomechanicalLastGazeErrorAzDeg = gazeErrorAz;
			_biomechanicalLastGazeErrorElDeg = gazeErrorEl;







			float errMag = Mathf.Sqrt(gazeErrorAz * gazeErrorAz + gazeErrorEl * gazeErrorEl);
			float errRate = _biomechanicalHasPrevModeErr
				? Mathf.Abs(errMag - _biomechanicalPrevModeErrMag) / dt
				: 0f;





			float errRateSigned = _biomechanicalHasPrevModeErr
				? (errMag - _biomechanicalPrevModeErrMag) / dt
				: 0f;
			_biomechanicalPrevModeErrMag = errMag;
			_biomechanicalHasPrevModeErr = true;
			_biomechanicalLastErrRateDegPerSec = errRate;
			_biomechanicalLastErrRateSignedDegPerSec = errRateSigned;
			_biomechanicalLastErrMagDeg = errMag;




			if (_selfTurnRefindPendingDeg > 0f
				&& _inSpaceStateClockSec >= _selfTurnRefindReadySec)
			{
				_selfTurnLastFireSec = (float)_inSpaceStateClockSec;
				float refindTravelDeg = Mathf.Max(_selfTurnRefindPendingDeg, errMag);
				PromoteBiomechanicalRefind(refindTravelDeg);
				RaiseBiomechanicalLaunch(BiomechanicalLaunchCause.SelfMotion, refindTravelDeg,
					gazeErrorAz, gazeErrorEl);
				_selfTurnRefindPendingDeg = 0f;
				_detectEntryPending = false;
			}
			else if (_detectEntryPending)
			{
				_detectEntryPending = false;
				float entryMag = Mathf.Max(_detectEntryStepDeg, errMag);
				if (!_biomechanicalModeFast)
				{
					_biomechanicalModeFast = true;
					_biomechanicalSaccadicTransitions++;






					_biomechanicalShiftClassFast =
						entryMag > ResolveClassificationThresholdDeg()
						|| _biomechanicalEyeSaturated;
					if (_biomechanicalShiftClassFast) _biomechanicalTwistAwaitSettle = true;






					_gazeShiftBlinkPending = _blinkOnGazeShift;
					_gazeShiftBlinkFromLookAway = false;
					if (_blinkOnGazeShift) _gazeShiftBlinkDrawCount++;
					_gazeTravelAtTargetChangeDeg = entryMag;
					RaiseBiomechanicalLaunch(BiomechanicalLaunchCause.FromSettled, entryMag,
						gazeErrorAz, gazeErrorEl);
				}
				else if (_biomechanicalMidLookJumpReacts
					&& _detectEntryStepDeg > ResolveClassificationThresholdDeg())
				{






					PromoteBiomechanicalRefind(_detectEntryStepDeg);
					RaiseBiomechanicalLaunch(BiomechanicalLaunchCause.MidLookJump, _detectEntryStepDeg,
						gazeErrorAz, gazeErrorEl);
				}
				else if (!_biomechanicalShiftClassFast
					&& (entryMag > ResolveClassificationThresholdDeg()
						|| _biomechanicalEyeSaturated))
				{


					_biomechanicalShiftClassFast = true;
					_biomechanicalTwistAwaitSettle = true;



					RaiseBiomechanicalLaunch(BiomechanicalLaunchCause.GrowingCatchUp, entryMag,
						gazeErrorAz, gazeErrorEl);
				}
			}

			else if (!_biomechanicalModeFast
				&& _seedTryPending
				&& errRate < BiomechanicalModeExitErrRateDegPerSec
				&& Mathf.Abs(_biomechanicalHeadPlantAz.VelocityDegPerSec) < BiomechanicalReturnArrivalHeadVelDegPerSec
				&& Mathf.Abs(_biomechanicalEyePlantAz.VelocityDegPerSec) < BiomechanicalReturnArrivalEyeVelDegPerSec)
			{


				_seedTryPending = false;
			}




#if FACECUE_PROFILERMARKERS
			s_MarkerLoopSetpoint.End();
			s_MarkerLoopPlan.Begin();
#endif



			ObserveBiomechanicalHoldDemandChange(azTarget, elTarget, zeroRef, characterUp);
			StepBiomechanicalReleaseLatch();
			StepBiomechanicalSettleDecision(dt);






			_biomechanicalDistributor.SetParameters(_biomechanicalRecruitmentGain);












			bool cplShiftNow = _biomechanicalModeFast && _biomechanicalShiftClassFast;
			float cplErrMagDeg = Mathf.Sqrt(gazeErrorAz * gazeErrorAz + gazeErrorEl * gazeErrorEl);
			if (cplShiftNow && !_biomechanicalCplShiftPrev)
			{
				_biomechanicalCplR0Az = gazeErrorAz;
				_biomechanicalCplR0El = gazeErrorEl;
				_biomechanicalCplCorrAz = 0f;
				_biomechanicalCplCorrEl = 0f;
				_biomechanicalCplRayForming = true;
			}
			else if (cplShiftNow)
			{
				StepBiomechanicalCouplingRay(gazeErrorAz, gazeErrorEl, cplErrMagDeg);
			}
			else
			{
				_biomechanicalCplRayForming = false;
			}
			_biomechanicalCplPrevErrDeg = cplErrMagDeg;
			_biomechanicalCplShiftPrev = cplShiftNow;
			float cplErrAz = gazeErrorAz, cplErrEl = gazeErrorEl;
			if (_biomechanicalObliqueCoupling > 0f && cplShiftNow)
			{
				float rawAz = gazeErrorAz, rawEl = gazeErrorEl;
				if (!_biomechanicalCplRayForming)
				{
					BiomechanicalCoupleObliqueErrors(gazeErrorAz, gazeErrorEl,
						_biomechanicalCplR0Az, _biomechanicalCplR0El,
						_biomechanicalObliqueCoupling, ref rawAz, ref rawEl);
				}
				float cplAlpha = 1f - Mathf.Exp(-dt / BiomechanicalCouplingTauSec);
				_biomechanicalCplCorrAz += ((rawAz - gazeErrorAz) - _biomechanicalCplCorrAz) * cplAlpha;
				_biomechanicalCplCorrEl += ((rawEl - gazeErrorEl) - _biomechanicalCplCorrEl) * cplAlpha;
				cplErrAz = gazeErrorAz + _biomechanicalCplCorrAz;
				cplErrEl = gazeErrorEl + _biomechanicalCplCorrEl;
			}





			GazeDistribution d = _biomechanicalDistributor.Distribute(
				cplErrAz, cplErrEl, eyeAz, eyeEl,
				EffectiveEyeCommandYawDeg,
				EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg,
				_roundedRotationLimits,
				GazeKneeEdges.Uniform(ResolveBiomechanicalEyesOnlyOuterEdgeDeg(),
					_biomechanicalKneeSoftnessDeg));
			if (_roundedRotationLimits)
				KeepBiomechanicalEyeVertical(ref d, cplErrAz + eyeAz, cplErrEl + eyeEl);






			float roleBandDeg = _biomechanicalEyeSaturated
				? BiomechanicalRoleExitDeg
				: BiomechanicalRoleEnterDeg;
			float mhElSat = gazeErrorEl + eyeEl;
			_biomechanicalEyeSaturated =
				Mathf.Abs(gazeErrorAz + eyeAz) > EffectiveEyeCommandYawDeg - roleBandDeg
				|| mhElSat > EffectiveEyeCommandPitchDownDeg - roleBandDeg
				|| mhElSat < -(EffectiveEyeCommandPitchUpDeg - roleBandDeg);





#if FACECUE_PROFILERMARKERS
			s_MarkerLoopPlan.End();
			s_MarkerLoopEyePlant.Begin();
#endif

			float eyeTargetAz = d.EyeTargetAzDeg;
			float eyeTargetEl = d.EyeTargetElDeg;
			StepBiomechanicalFixational(ref eyeTargetAz, ref eyeTargetEl, dt);




			var eyeStep = new BiomechanicalEyeStep
			{
				TargetAz = azTarget,
				TargetEl = elTarget,
				HeadAz = azHead,
				HeadEl = elHead,
				DriveAz = eyeTargetAz,
				DriveEl = eyeTargetEl,
				FixationalAz = eyeTargetAz - d.EyeTargetAzDeg,
				FixationalEl = eyeTargetEl - d.EyeTargetElDeg,
				Coupled = _biomechanicalObliqueCoupling > 0f && cplShiftNow,
				Anchor = anchor,
				ZeroRef = zeroRef,
				Up = characterUp,
			};
			eyeStep.Gates = ReadBiomechanicalEyeGates(d, cplErrAz + eyeAz, cplErrEl + eyeEl,
				gazeErrorAz, gazeErrorEl, anchor, zeroRef, characterUp,
				_biomechanicalHeadPlantAz.VelocityDegPerSec, _biomechanicalHeadPlantEl.VelocityDegPerSec,
				out eyeStep.CounterAz, out eyeStep.CounterEl);

#if FACECUE_PROFILERMARKERS
			s_MarkerLoopEyePlant.End();
			s_MarkerLoopHeadChain.Begin();
#endif




			float gazeErrorHeadAz = azTargetHead - (azHead + eyeAz);
			float gazeErrorHeadEl = elTargetHead - (elHead + eyeEl);
			GazeKneeEdges kneeEdges = ResolveBiomechanicalKneeEdges(
				azHead, elHead, azTargetHead, elTargetHead, dt);
			GazeDistribution dHead = _biomechanicalDistributor.Distribute(
				gazeErrorHeadAz, gazeErrorHeadEl, eyeAz, eyeEl,
				EffectiveEyeCommandYawDeg,
				EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg,
				_roundedRotationLimits,
				kneeEdges);



			_biomechanicalLastKneeDriveAz = dHead.HeadDriveAzDeg;
			_biomechanicalLastKneeDriveEl = dHead.HeadDriveElDeg;



			if (DebugCaptureKneeInput)
			{
				_biomechanicalLastKneeInputAz = azTargetHead - azHead;
				_biomechanicalLastKneeInputEl = elTargetHead - elHead;
				_biomechanicalLastKneeInputCmdAz = azTargetHead - azHeadCmd;
				_biomechanicalLastKneeInputCmdEl = elTargetHead - elHeadCmd;
			}



			StepBiomechanicalSustain(azTargetHead, elTargetHead, eyeAz, eyeEl, dt);





			ResolveBiomechanicalCervicalEnvelope(
				out float envAzDeg, out float envElDownDeg, out float envElUpDeg);
			_biomechanicalSustain.GetChart(ResolveTrunkReferenceForward(), ResolveCharacterUp(),
				out float sustainDriveAz, out float sustainDriveEl);
			StepBiomechanicalLandingOvershoot(dt, out float overshootAz, out float overshootEl);
			float driveInAz = Mathf.Clamp(
				dHead.HeadDriveAzDeg + sustainDriveAz + overshootAz, -envAzDeg, envAzDeg);
			float driveInEl = EyesGazeMath.ClampPitchDelta(
				dHead.HeadDriveElDeg + sustainDriveEl + overshootEl, envElDownDeg, envElUpDeg);










			if (_biomechanicalComfortPolicy == BiomechanicalComfortPolicy.LimitInsideComfort)
			{
				float comfortDown = _biomechanicalDiagComfortDownAtBearingDeg > 0.01f
					? _biomechanicalDiagComfortDownAtBearingDeg
					: _biomechanicalHeadComfortPitchDownDeg;
				float comfortUp = _biomechanicalDiagComfortUpAtBearingDeg > 0.01f
					? _biomechanicalDiagComfortUpAtBearingDeg
					: _biomechanicalHeadComfortPitchUpDeg;
				driveInEl = EyesGazeMath.ClampPitchDelta(driveInEl, comfortDown, comfortUp);
			}






			float launchHeadSpeed = Mathf.Sqrt(
				_biomechanicalHeadPlantAz.VelocityDegPerSec * _biomechanicalHeadPlantAz.VelocityDegPerSec
				+ _biomechanicalHeadPlantEl.VelocityDegPerSec * _biomechanicalHeadPlantEl.VelocityDegPerSec);




			if (_governorEyesOnlyActive) _biomechanicalLaunchPushElapsed = 1000f;
			else if (_biomechanicalLaunchPushGain > 0f)
			{
				if (_biomechanicalLaunchThisStep && BiomechanicalLaunchGetsPush(azHead, elHead, launchHeadSpeed))
				{
					_biomechanicalLaunchPushElapsed = 0f;
					float pushGain = _biomechanicalLaunchPushGain * BiomechanicalLaunchPushFullGain;
					_biomechanicalLaunchPushDriveAz = pushGain * _biomechanicalLaunchGazeErrorAz;
					_biomechanicalLaunchPushDriveEl = pushGain * _biomechanicalLaunchGazeErrorEl;
				}
				if (_biomechanicalLaunchPushElapsed < BiomechanicalLaunchPushWidthSec)
				{


					float pushWeight = _biomechanicalLaunchPushElapsed > 0.5f * BiomechanicalLaunchPushWidthSec
						? (BiomechanicalLaunchPushWidthSec - _biomechanicalLaunchPushElapsed)
							/ (0.5f * BiomechanicalLaunchPushWidthSec)
						: 1f;
					driveInAz += _biomechanicalLaunchPushDriveAz * pushWeight;
					driveInEl += _biomechanicalLaunchPushDriveEl * pushWeight;
				}
				_biomechanicalLaunchPushElapsed += dt;
			}

			if (_biomechanicalLaunchThisStep) _biomechanicalLaunchPushPeakSpeed = 0f;
			if (launchHeadSpeed > _biomechanicalLaunchPushPeakSpeed) _biomechanicalLaunchPushPeakSpeed = launchHeadSpeed;


			if (_paceRelaxationApplied)
			{
				float buildUpSec = PaceRelaxationBuildUpSec(EffectivePaceRelaxation);
				driveInAz = StepBiomechanicalBuildUp(ref _biomechanicalBuildUpAz, driveInAz,
					_biomechanicalCommandShadowAz.AngleDeg, buildUpSec, dt);
				driveInEl = StepBiomechanicalBuildUp(ref _biomechanicalBuildUpEl, driveInEl,
					_biomechanicalCommandShadowEl.AngleDeg, buildUpSec, dt);
			}

			float headDriveAz = _biomechanicalHeadActivationAz.Step(driveInAz, dt);
			float headDriveEl = _biomechanicalHeadActivationEl.Step(driveInEl, dt);
			float envAz = _biomechanicalHeadStiffness * envAzDeg;
			float envElDown = _biomechanicalHeadStiffness * envElDownDeg;
			float envElUp = _biomechanicalHeadStiffness * envElUpDeg;











			float shadowDriveAz = _biomechanicalHeadStiffness * headDriveAz;
			float shadowDriveEl = _biomechanicalHeadStiffness * headDriveEl;


			float reflexDriveAz = Mathf.Clamp(
				shadowDriveAz + _biomechanicalHeldReflexDriveAz,
				-envAz, envAz) - shadowDriveAz;
			float reflexDriveEl = EyesGazeMath.ClampPitchDelta(
				shadowDriveEl + _biomechanicalHeldReflexDriveEl,
				envElDown, envElUp) - shadowDriveEl;
			eyeStep.HeadStartAz = _biomechanicalHeadPlantAz.AngleDeg;
			eyeStep.HeadStartEl = _biomechanicalHeadPlantEl.AngleDeg;
			eyeStep.HeadStartVelAz = _biomechanicalHeadPlantAz.VelocityDegPerSec;
			eyeStep.HeadStartVelEl = _biomechanicalHeadPlantEl.VelocityDegPerSec;
			eyeStep.ShadowStartAz = _biomechanicalCommandShadowAz.AngleDeg;
			eyeStep.ShadowStartEl = _biomechanicalCommandShadowEl.AngleDeg;
			eyeStep.ShadowStartVelAz = _biomechanicalCommandShadowAz.VelocityDegPerSec;
			eyeStep.ShadowStartVelEl = _biomechanicalCommandShadowEl.VelocityDegPerSec;
			eyeStep.ShadowDriveAz = shadowDriveAz;
			eyeStep.ShadowDriveEl = shadowDriveEl;
			eyeStep.ReflexDriveAz = reflexDriveAz;
			eyeStep.ReflexDriveEl = reflexDriveEl;
			StepHeadAsShadowPlusReflex(_biomechanicalHeadPlantAz, _biomechanicalCommandShadowAz,
				shadowDriveAz, reflexDriveAz, dt);
			StepHeadAsShadowPlusReflex(_biomechanicalHeadPlantEl, _biomechanicalCommandShadowEl,
				shadowDriveEl, reflexDriveEl, dt);
			StepBiomechanicalEyePath(ref eyeStep, dt);

#if FACECUE_PROFILERMARKERS
			s_MarkerLoopHeadChain.End();
			s_MarkerLoopApplyChain.Begin();
#endif

			ApplyBiomechanicalCommandToChain(setpointPos, zeroRef, characterUp, anchor,
				azHead, elHead, headActualWorld, dt);

#if FACECUE_PROFILERMARKERS
			s_MarkerLoopApplyChain.End();
#endif
		}





		internal static float StepBiomechanicalBuildUp(ref float held, float drive, float meantDeg, float buildUpSec, float dt)
		{
			if (buildUpSec <= 0f)
			{
				held = drive;
				return drive;
			}
			if (dt <= 0f) return held;
			float effort = drive - meantDeg;
			float heldEffort = held - meantDeg;
			if (effort * heldEffort >= 0f && Mathf.Abs(effort) <= Mathf.Abs(heldEffort))
			{
				held = drive;
				return drive;
			}
			held = drive + (held - drive) * (float)System.Math.Exp(-(double)dt / buildUpSec);
			return held;
		}




		private static void StepHeadAsShadowPlusReflex(
			GazePlant head, GazePlant shadow, float shadowDrive, float reflexDrive, float dt)
		{
			float reflexAngle = head.AngleDeg - shadow.AngleDeg;
			float reflexVelocity = head.VelocityDegPerSec - shadow.VelocityDegPerSec;
			shadow.Step(shadowDrive, dt);
			head.Reset(reflexAngle, reflexVelocity);
			head.Step(reflexDrive, dt);
			head.Reset(head.AngleDeg + shadow.AngleDeg, head.VelocityDegPerSec + shadow.VelocityDegPerSec);
		}





		private void PromoteBiomechanicalRefind(float travelDeg)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerBiomechRefind.Auto();
#endif

			_biomechanicalSaccadicTransitions++;
			_biomechanicalModeFast = true;
			_biomechanicalShiftClassFast = true;
			_biomechanicalTwistAwaitSettle = true;
			_gazeShiftBlinkPending = _blinkOnGazeShift;
			_gazeShiftBlinkFromLookAway = false;
			if (_blinkOnGazeShift) _gazeShiftBlinkDrawCount++;
			_gazeTravelAtTargetChangeDeg = travelDeg;
			_govEaseBlend01 = 1f;
		}





		private void RaiseBiomechanicalLaunch(BiomechanicalLaunchCause cause, float sizeDeg,
			float gazeErrorAz, float gazeErrorEl)
		{
			if (sizeDeg <= ResolveClassificationThresholdDeg()) return;
			switch (cause)
			{
				case BiomechanicalLaunchCause.FromSettled:
					if (!_biomechanicalLaunchFromSettled) return;
					break;
				case BiomechanicalLaunchCause.MidLookJump:
					if (!_biomechanicalLaunchOnMidLookJump) return;
					break;
				case BiomechanicalLaunchCause.SelfMotion:
					if (!_biomechanicalLaunchOnSelfMotion) return;
					break;
				case BiomechanicalLaunchCause.GrowingCatchUp:
					if (!_biomechanicalLaunchOnGrowingCatchUp) return;
					break;
				default:
					return;
			}

			_biomechanicalLaunchThisStep = true;
			_biomechanicalLaunchCount++;
			_biomechanicalLaunchCause = cause;
			_biomechanicalLaunchToRest = _biomechanicalRestLookActive;
			_biomechanicalLaunchSizeDeg = sizeDeg;
			_biomechanicalLaunchDemandAz = _reachTrueDemandAz;
			_biomechanicalLaunchDemandEl = _reachTrueDemandEl;
			_biomechanicalLaunchGazeErrorAz = gazeErrorAz;
			_biomechanicalLaunchGazeErrorEl = gazeErrorEl;
		}





		private bool BiomechanicalLaunchGetsPush(float azHead, float elHead, float headSpeedDegPerSec)
		{
			if (_biomechanicalLaunchToRest) return false;
			float demandAz = _biomechanicalLaunchDemandAz;
			float demandEl = _biomechanicalLaunchDemandEl;
			if (demandAz * demandAz + demandEl * demandEl <= azHead * azHead + elHead * elHead) return false;


			if (!_biomechanicalLaunchPushCrossings
				&& azHead * demandAz < 0f
				&& Mathf.Abs(azHead) > ResolveClassificationThresholdDeg())
				return false;


			if (_biomechanicalLaunchCause == BiomechanicalLaunchCause.MidLookJump)
				return _biomechanicalLaunchPushLateJumps
					&& headSpeedDegPerSec < _biomechanicalLaunchPushLateShare * _biomechanicalLaunchPushPeakSpeed;
			return true;
		}
































		private float BiomechanicalEngageSeedWeight(bool seedThaw)
		{
			if (seedThaw || _prevHeadPushEngaged) return 1f;
			if (!ComposerObservesCompetingClaimant()
				&& _composer != null
				&& _composer.TryGetHandbackProgress(_headBone, out float handedBack))
				return 1f - handedBack;
			return 0f;
		}

		private void ApplyBiomechanicalCommandToChain(
			Vector3 setpointPos, Vector3 zeroRef, Vector3 characterUp, Vector3 anchor,
			float azHeadActual, float elHeadActual, Quaternion headActualWorld, float dt)
		{
			float headTotalAz = _biomechanicalHeadPlantAz.AngleDeg;
			float headTotalEl = _biomechanicalHeadPlantEl.AngleDeg;








			ChainShare chainShare = ResolveChainShare(headTotalEl);
			int neckCount = chainShare.NeckCount;
			float headShareYaw = chainShare.HeadYaw;
			float headSharePitch = chainShare.HeadPitch;




			float headAskAzDeg = headShareYaw * headTotalAz;
			float headAskElDeg = headSharePitch * headTotalEl;
			float headShareAzDeg = headAskAzDeg;
			float headShareElDeg = headAskElDeg;
			EyesGazeMath.ClampYawPitchToCone(ref headShareAzDeg, ref headShareElDeg,
				_headMaxYawDeg, _headMaxPitchDownDeg, _headMaxPitchUpDeg, _roundedRotationLimits);
			_biomechanicalDiagHeadBoneAz = headShareAzDeg;
			_biomechanicalDiagHeadBoneEl = headShareElDeg;






			float overflowAzDeg = 0f;
			float overflowElDeg = 0f;
			if (_biomechanicalChainOverflow == BiomechanicalChainOverflow.Down && neckCount > 0)
			{
				overflowAzDeg = headAskAzDeg - headShareAzDeg;
				overflowElDeg = headAskElDeg - headShareElDeg;
			}
			_biomechanicalDiagChainOverflowAz = overflowAzDeg;
			_biomechanicalDiagChainOverflowEl = overflowElDeg;
			Quaternion desiredHead = HeadThere
				? BuildLocalFromYawPitchDelta(_headBone, _headRestLocal, HeadOpticalFwd,
					characterUp, headShareAzDeg, headShareElDeg)
				: Quaternion.identity;



			_biomechanicalDiagHeadBuiltRollDeg = EyesGazeMath.SignedTwistDeg(
				desiredHead, _headRestLocal, HeadOpticalFwd);









			if (_biomechanicalTwistAwaitSettle
				&& !_biomechanicalModeFast
				&& Mathf.Abs(_biomechanicalLastGazeErrorAzDeg) < BiomechanicalReturnArrivalErrorDeg
				&& Mathf.Abs(_biomechanicalLastGazeErrorElDeg) < BiomechanicalReturnArrivalErrorDeg
				&& Mathf.Abs(_biomechanicalHeadPlantAz.VelocityDegPerSec) < BiomechanicalReturnArrivalHeadVelDegPerSec
				&& Mathf.Abs(_biomechanicalHeadPlantEl.VelocityDegPerSec) < BiomechanicalReturnArrivalHeadVelDegPerSec)
				_biomechanicalTwistAwaitSettle = false;





			float twistTarget = _biomechanicalEyeSaturated ? 0f : 1f;
			_biomechanicalTwistWeight += (twistTarget - _biomechanicalTwistWeight)
				* (1f - Mathf.Exp(-dt / BiomechanicalTorsionRoleBlendSec));





			float twistFade = Mathf.Clamp01((Mathf.Abs(headTotalAz) - 0.5f) / BiomechanicalTwistFadeDeg)
				* Mathf.Clamp01((Mathf.Abs(headTotalEl) - 0.5f) / BiomechanicalTwistFadeDeg);
			float twistApplied = _biomechanicalTwistWeight * _biomechanicalTwistScale * twistFade;
			_biomechanicalDiagTwistAppliedRollDeg = 0f;
			if (HeadThere && twistApplied > 1e-4f)
				desiredHead = ApplyBiomechanicalFickTwist(
					desiredHead, headTotalAz, headTotalEl, characterUp,
					twistApplied);

			_biomechanicalDiagHeadDesiredRollDeg = EyesGazeMath.SignedTwistDeg(
				desiredHead, _headRestLocal, HeadOpticalFwd);




			float eyeAz = _biomechanicalEyePlantAz.AngleDeg;
			float eyeEl = _biomechanicalEyePlantEl.AngleDeg;
			Vector3 gazeCmdDir = BuildDirectionFromAzEl(
				zeroRef, characterUp, azHeadActual + eyeAz, elHeadActual + eyeEl);








			gazeCmdDir = ClampBiomechanicalGazeDirToSocketZone(gazeCmdDir, headActualWorld);

			float range = Mathf.Max(
				Vector3.Distance(setpointPos, anchor), BiomechanicalMinFixationRangeM);
			Vector3 fixationPos = anchor + gazeCmdDir * range;



			Transform leftEye = PipelineLeftEye, rightEye = PipelineRightEye;
			Quaternion leftEyeParent = PipelineLeftEyeThere
				? PredictedParentWorldFor(leftEye, headActualWorld, _headBone)
				: headActualWorld;
			Quaternion rightEyeParent = PipelineRightEyeThere
				? PredictedParentWorldFor(rightEye, headActualWorld, _headBone)
				: headActualWorld;







			float eyeStopYaw = EyeStopYawDeg;
			float eyeStopDown = EyeStopPitchDownDeg;
			float eyeStopUp = EyeStopPitchUpDeg;
			float reqYaw, reqPitch;
			Quaternion desiredLeft, desiredRight;
			if (_eyeConvergenceMode == EyeConvergenceMode.Parallel)
			{
				Quaternion solved = ComputeBoneClampedLookat(
					leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
					anchor, fixationPos, characterUp,
					eyeStopYaw, eyeStopDown, eyeStopUp, _eyeRollFromWorldUp,
					_roundedRotationLimits, leftEyeParent, out reqYaw, out reqPitch);
				desiredLeft = solved;
				desiredRight = solved;
			}
			else
			{






				desiredLeft = ComputeBoneClampedLookat(
					leftEye, _leftEyeRestLocal, LeftEyeOpticalFrame,
					ResolveBiomechanicalEyeOrigin(leftEye, headActualWorld),
					fixationPos, characterUp,
					eyeStopYaw, eyeStopDown, eyeStopUp, _eyeRollFromWorldUp,
					_roundedRotationLimits, leftEyeParent, out reqYaw, out reqPitch);
				desiredRight = ComputeBoneClampedLookat(
					rightEye, _rightEyeRestLocal, RightEyeOpticalFrame,
					ResolveBiomechanicalEyeOrigin(rightEye, headActualWorld),
					fixationPos, characterUp,
					eyeStopYaw, eyeStopDown, eyeStopUp, _eyeRollFromWorldUp,
					_roundedRotationLimits, rightEyeParent, out _, out _);
			}





			_biomechanicalDiagEyeStopHeadroomYawDeg = eyeStopYaw - Mathf.Abs(reqYaw);
			_biomechanicalDiagEyeStopHeadroomPitchDeg = reqPitch >= 0f
				? eyeStopDown - reqPitch
				: eyeStopUp + reqPitch;



			StepTrunkAbsorb(dt);

			if (!_hasInitialLookat)
			{














				_smoothedLeftLookat = desiredLeft;
				_smoothedRightLookat = desiredRight;
				_smoothedEyeLookatsSeeded = true;

				_handoverTracksLive = false;
				bool seedThaw = _seedChainFromPoseOnce;
				bool seedFromPose = HarnessHandoffSeedsEnabled || seedThaw;
				_smoothedHeadLookat = HeadThere
					? (seedFromPose ? BiomechanicalSeedPose(_headBone) : desiredHead)
					: Quaternion.identity;
				int seedNeckN = Mathf.Min(_smoothedNeckLookats.Length, _neckRestLocals.Length);
				for (int i = 0; i < seedNeckN; i++)
				{
					Transform nb = _neckBones[i].Bone;
					if (seedFromPose && BoneThere(nb))
					{
						_smoothedNeckLookats[i] = BiomechanicalSeedPose(nb);
						continue;
					}
					BiomechanicalNeckShares(chainShare, i, overflowAzDeg, overflowElDeg,
						out float sy, out float sp, out float ex, out float ey);
					_smoothedNeckLookats[i] = BiomechanicalNeckLocal(
						i, sy, sp, ex, ey, headTotalAz, headTotalEl, characterUp);
				}
				int seedBodyN = Mathf.Min(_smoothedBodyLookats.Length, _bodyRestLocals.Length);
				for (int i = 0; i < seedBodyN; i++)
				{
					Transform bb = _bodyBones[i].Bone;

					if (_absorbFinishingAfterLook && !_diagTrunkResumeJumps && i < _finishTargets.Length)
					{
						_smoothedBodyLookats[i] = _finishTargets[i];
						continue;
					}

					if (seedFromPose && BoneThere(bb))
						_smoothedBodyLookats[i] = _diagBodyPushAsTarget ? BiomechanicalSeedPose(bb)
							: BiomechanicalSeedPose(bb) * Quaternion.Inverse(BodyLeanBase(i, bb)) * _bodyRestLocals[i];
					else
						_smoothedBodyLookats[i] = _bodyRestLocals[i];
				}
				_hasInitialLookat = true;

				_seedChainFromPoseOnce = false;







				StartGazeEngageEase(BiomechanicalEngageSeedWeight(seedThaw));
			}
			else
			{



				ResolveBiomechanicalSmoothingTaus(
					out float eyeTau, out float headTau, out float neckTau, out float _);






				bool handover = _inSpaceStateClockSec < _biomechanicalHandoverEaseUntilSec;
				float blend = 0f;
				if (handover)
				{
					if (!_handoverTracksLive) BeginHandoverTracks();
					double span = _biomechanicalHandoverEaseUntilSec - _biomechanicalHandoverEaseStartSec;
					float progress = span > 0.0
						? Mathf.Clamp01((float)((_inSpaceStateClockSec - _biomechanicalHandoverEaseStartSec) / span))
						: 1f;
					blend = progress * progress * (3f - 2f * progress);
				}
				else if (_handoverTracksLive)
				{
					EndHandoverTracks();
				}
				float chainEaseTau = _engineSwitchChainEaseSec;

				if (handover)
				{
					float eyeEaseTau = Mathf.Max(eyeTau, _engineSwitchEyeEaseSec);
					float eyeEaseCap = Mathf.Min(_eyeRateCapDegPerSec, _engineSwitchEyeSpeedDegPerSec);
					_smoothedLeftLookat = ConditionHandoverTracks(desiredLeft, blend,
						ref _handoverEasedLeftEye, eyeEaseTau, eyeEaseCap, ref _adaptiveSpeedLeftEye,
						ref _handoverOwnLeftEye, eyeTau, _eyeRateCapDegPerSec, ref _handoverOwnAdaptiveLeftEye, dt);
					_smoothedRightLookat = ConditionHandoverTracks(desiredRight, blend,
						ref _handoverEasedRightEye, eyeEaseTau, eyeEaseCap, ref _adaptiveSpeedRightEye,
						ref _handoverOwnRightEye, eyeTau, _eyeRateCapDegPerSec, ref _handoverOwnAdaptiveRightEye, dt);
				}
				else
				{
					_smoothedLeftLookat = ConditionBoneOutput(_smoothedLeftLookat, desiredLeft, false,
						eyeTau, _eyeRateCapDegPerSec, ref _adaptiveSpeedLeftEye, dt);
					_smoothedRightLookat = ConditionBoneOutput(_smoothedRightLookat, desiredRight, false,
						eyeTau, _eyeRateCapDegPerSec, ref _adaptiveSpeedRightEye, dt);
				}
				_smoothedEyeLookatsSeeded = true;
				if (HeadThere)
				{
					_smoothedHeadLookat = handover
						? ConditionHandoverTracks(desiredHead, blend,
							ref _handoverEasedHead, Mathf.Max(headTau, chainEaseTau), _headRateCapDegPerSec, ref _adaptiveSpeedHead,
							ref _handoverOwnHead, headTau, _headRateCapDegPerSec, ref _handoverOwnAdaptiveHead, dt)
						: ConditionBoneOutput(_smoothedHeadLookat, desiredHead, false,
							headTau, _headRateCapDegPerSec, ref _adaptiveSpeedHead, dt);
				}
				int neckN = Mathf.Min(_smoothedNeckLookats.Length, _neckRestLocals.Length);
				for (int i = 0; i < neckN; i++)
				{
					BiomechanicalNeckShares(chainShare, i, overflowAzDeg, overflowElDeg,
						out float sy, out float sp, out float ex, out float ey);
					Quaternion desiredNeck = BiomechanicalNeckLocal(i, sy, sp, ex, ey, headTotalAz, headTotalEl, characterUp);
					_smoothedNeckLookats[i] = handover && i < _handoverEasedNecks.Length
						? ConditionHandoverTracks(desiredNeck, blend,
							ref _handoverEasedNecks[i], Mathf.Max(neckTau, chainEaseTau), _neckRateCapDegPerSec, ref _adaptiveSpeedNeck[i],
							ref _handoverOwnNecks[i], neckTau, _neckRateCapDegPerSec, ref _handoverOwnAdaptiveNecks[i], dt)
						: ConditionBoneOutput(_smoothedNeckLookats[i], desiredNeck,
							false, neckTau, _neckRateCapDegPerSec, ref _adaptiveSpeedNeck[i], dt);
				}







				int bodyN = Mathf.Min(_smoothedBodyLookats.Length, _bodyRestLocals.Length);
				for (int i = 0; i < bodyN; i++)
				{
					Quaternion desiredBody = TrunkAbsorbBoneLocal(i, characterUp);
					_smoothedBodyLookats[i] = handover && i < _handoverEasedBodies.Length
						? ConditionHandoverTracks(desiredBody, blend,
							ref _handoverEasedBodies[i], chainEaseTau, _bodyRateCapDegPerSec, ref _adaptiveSpeedBody[i],
							ref _handoverOwnBodies[i], 0f, _bodyRateCapDegPerSec, ref _handoverOwnAdaptiveBodies[i], dt)
						: ConditionBoneOutput(_smoothedBodyLookats[i], desiredBody,
							false, 0f, _bodyRateCapDegPerSec, ref _adaptiveSpeedBody[i], dt);
				}
			}


			_biomechanicalDiagHeadSmoothedRollDeg = EyesGazeMath.SignedTwistDeg(
				_smoothedHeadLookat, _headRestLocal, HeadOpticalFwd);



			if (HeadThere)
			{
				Quaternion headCmdWorld = ParentWorldOrIdentity(_headBone) * desiredHead;
				Quaternion eyeCmdWorld = PipelineLeftEyeThere
					? PredictedParentWorldFor(PipelineLeftEye, headCmdWorld, _headBone) * desiredLeft
					: headCmdWorld;
				SubmitBiomechanicalCommandedSamples(headCmdWorld, eyeCmdWorld);
			}
		}











		private Vector3 ClampBiomechanicalGazeDirToSocketZone(
			Vector3 gazeCmdDir, Quaternion headActualWorld)
		{
			if (!HeadThere || !PipelineLeftEyeThere) return gazeCmdDir;

			Quaternion socket = PredictedParentWorldFor(PipelineLeftEye, headActualWorld, _headBone)
				* _leftEyeRestLocal;



			Vector3 fwdLocal = LeftEyeOpticalFwd;
			Vector3 upLocal = LeftEyeOpticalUp;
			Vector3 rightLocal = Vector3.Cross(upLocal, fwdLocal).normalized;

			Vector3 local = (Quaternion.Inverse(socket) * gazeCmdDir).normalized;
			float fwdDot = Vector3.Dot(local, fwdLocal);
			float rightDot = Vector3.Dot(local, rightLocal);
			float upDot = Vector3.Dot(local, upLocal);

			float yawDeg = Mathf.Atan2(rightDot, fwdDot) * Mathf.Rad2Deg;

			float pitchDeg = -Mathf.Asin(Mathf.Clamp(upDot, -1f, 1f)) * Mathf.Rad2Deg;


			float zoneYaw = Mathf.Min(EyeStopYawDeg,
				EffectiveEyeCommandYawDeg + Mathf.Abs(_biomechanicalVorInjectedAz));
			float zoneDown = Mathf.Min(EyeStopPitchDownDeg,
				EffectiveEyeCommandPitchDownDeg + Mathf.Max(0f, _biomechanicalVorInjectedEl));
			float zoneUp = Mathf.Min(EyeStopPitchUpDeg,
				EffectiveEyeCommandPitchUpDeg + Mathf.Max(0f, -_biomechanicalVorInjectedEl));

			float clampedYaw = yawDeg;
			float clampedPitch = pitchDeg;
			EyesGazeMath.ClampYawPitchToCone(ref clampedYaw, ref clampedPitch,
				zoneYaw, zoneDown, zoneUp, _roundedRotationLimits);
			if (clampedYaw == yawDeg && clampedPitch == pitchDeg) return gazeCmdDir;

			Vector3 yawed = Quaternion.AngleAxis(clampedYaw, upLocal) * fwdLocal;
			Vector3 yawedRight = Vector3.Cross(upLocal, yawed).normalized;
			Vector3 aimedLocal = Quaternion.AngleAxis(clampedPitch, yawedRight) * yawed;
			return (socket * aimedLocal).normalized;
		}





		private void BiomechanicalNeckShares(
			in ChainShare chainShare, int i,
			float overflowAzDeg, float overflowElDeg,
			out float shareYaw, out float sharePitch,
			out float extraAzDeg, out float extraElDeg)
		{
			NeckChainShare n = ResolveNeckChainShare(chainShare, i);
			shareYaw = n.Yaw;
			sharePitch = n.Pitch;


			extraAzDeg = overflowAzDeg * n.FracYaw;
			extraElDeg = overflowElDeg * n.FracPitch;
		}



		private Quaternion BiomechanicalNeckLocal(
			int i, float neckShareYaw, float neckSharePitch,
			float extraAzDeg, float extraElDeg,
			float headTotalAz, float headTotalEl, Vector3 characterUp)
		{
			Quaternion rest = i < _neckRestLocals.Length ? _neckRestLocals[i] : Quaternion.identity;
			var b = i < _neckBones.Length ? _neckBones[i] : default;
			if (!BoneThere(b.Bone) || (neckShareYaw <= 0f && neckSharePitch <= 0f)) return rest;
			float neckAzDeg = neckShareYaw * headTotalAz + extraAzDeg;
			float neckElDeg = neckSharePitch * headTotalEl + extraElDeg;
			EyesGazeMath.ClampYawPitchToCone(ref neckAzDeg, ref neckElDeg,
				b.MaxYawDeg, b.MaxPitchDownDeg, b.MaxPitchUpDeg, _roundedRotationLimits);
			return BuildLocalFromYawPitchDelta(b.Bone, rest, NeckOpticalFwd,
				characterUp, neckAzDeg, neckElDeg);
		}



		private static Vector3 BuildDirectionFromAzEl(
			Vector3 referenceFwd, Vector3 characterUp, float azDeg, float elDeg)
		{
			Vector3 refPlanar = Vector3.ProjectOnPlane(referenceFwd, characterUp);
			if (refPlanar.sqrMagnitude < 1e-6f) return referenceFwd;
			refPlanar.Normalize();

			Vector3 refRight = Vector3.Cross(characterUp, refPlanar).normalized;
			float refPitch = FacialAngle.Signed(refPlanar, referenceFwd, refRight);

			Vector3 planar = Quaternion.AngleAxis(azDeg, characterUp) * refPlanar;
			Vector3 right = Vector3.Cross(characterUp, planar).normalized;
			return Quaternion.AngleAxis(refPitch + elDeg, right) * planar;
		}



		private bool CurrentLookTargetVisibleForTracking()
			=> ResolveBrainForSources() == null || _brain.CurrentLookTargetVisible;




		private void EnsureBiomechanicalElements()
		{
			if (_biomechanicalEstimator == null)
			{
				_biomechanicalEstimator = new GazeEstimator();
				_biomechanicalDistributor = new GazeDistributor(_biomechanicalRecruitmentGain);
				_biomechanicalHeadActivationAz = new GazeLoop(1f, BiomechanicalHeadActivationTauSec);
				_biomechanicalHeadActivationEl = new GazeLoop(1f, BiomechanicalHeadActivationTauSec);


				_biomechanicalVcrAz = new GazeLoop(0f);
				_biomechanicalVcrEl = new GazeLoop(0f);
				_biomechanicalCcrAz = new GazeLoop(0f);
				_biomechanicalCcrEl = new GazeLoop(0f);
				RebuildBiomechanicalPlants(preserveState: false);
				return;
			}

			bool plantsStale =
				_biomechanicalCachedEyeTau1Ms != _biomechanicalEyeTau1Ms
				|| _biomechanicalCachedEyeTau2Ms != _biomechanicalEyeTau2Ms
				|| _biomechanicalCachedHeadInertia != _biomechanicalHeadInertia
				|| _biomechanicalCachedHeadDamping != _biomechanicalHeadDamping
				|| _biomechanicalCachedHeadStiffness != _biomechanicalHeadStiffness
				|| _biomechanicalCachedCommandDampingSec != _biomechanicalCommandDampingSec;
			if (plantsStale) RebuildBiomechanicalPlants(preserveState: true);
			else if (_biomechanicalAppliedEyeTau1Ms != EffectiveBiomechanicalEyeTau1Ms)
				RetuneBiomechanicalEyePlants();
		}


		private void RetuneBiomechanicalEyePlants()
		{
			float tau1Ms = EffectiveBiomechanicalEyeTau1Ms;
			float tau1 = Mathf.Max(tau1Ms, 1f) * 0.001f;
			float tau2 = Mathf.Max(_biomechanicalEyeTau2Ms, 1f) * 0.001f;
			_biomechanicalEyePlantAz.RetuneLagPair(tau1, tau2);
			_biomechanicalEyePlantEl.RetuneLagPair(tau1, tau2);
			_biomechanicalAppliedEyeTau1Ms = tau1Ms;
		}

		private void RebuildBiomechanicalPlants(bool preserveState)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerBiomechPlants.Auto();
#endif



			float tau1Ms = EffectiveBiomechanicalEyeTau1Ms;
			float tau1 = Mathf.Max(tau1Ms, 1f) * 0.001f;
			float tau2 = Mathf.Max(_biomechanicalEyeTau2Ms, 1f) * 0.001f;
			float inertia = Mathf.Max(_biomechanicalHeadInertia, 1e-4f);
			float damping = Mathf.Max(_biomechanicalHeadDamping, 0f);
			float stiffness = Mathf.Max(_biomechanicalHeadStiffness, 1e-3f);

			GazePlant eyeAz = GazePlant.FromLagPair(tau1, tau2);
			GazePlant eyeEl = GazePlant.FromLagPair(tau1, tau2);
			GazePlant headAz = GazePlant.FromMassSpringDamper(inertia, damping, stiffness);
			GazePlant headEl = GazePlant.FromMassSpringDamper(inertia, damping, stiffness);


			float shadowDamping = damping + stiffness * Mathf.Max(_biomechanicalCommandDampingSec, 0f);
			GazePlant shadowAz = GazePlant.FromMassSpringDamper(inertia, shadowDamping, stiffness);
			GazePlant shadowEl = GazePlant.FromMassSpringDamper(inertia, shadowDamping, stiffness);

			if (preserveState)
			{
				eyeAz.Reset(_biomechanicalEyePlantAz.AngleDeg, _biomechanicalEyePlantAz.VelocityDegPerSec);
				eyeEl.Reset(_biomechanicalEyePlantEl.AngleDeg, _biomechanicalEyePlantEl.VelocityDegPerSec);
				headAz.Reset(_biomechanicalHeadPlantAz.AngleDeg, _biomechanicalHeadPlantAz.VelocityDegPerSec);
				headEl.Reset(_biomechanicalHeadPlantEl.AngleDeg, _biomechanicalHeadPlantEl.VelocityDegPerSec);
				shadowAz.Reset(_biomechanicalCommandShadowAz.AngleDeg, _biomechanicalCommandShadowAz.VelocityDegPerSec);
				shadowEl.Reset(_biomechanicalCommandShadowEl.AngleDeg, _biomechanicalCommandShadowEl.VelocityDegPerSec);
			}

			_biomechanicalEyePlantAz = eyeAz;
			_biomechanicalEyePlantEl = eyeEl;
			_biomechanicalHeadPlantAz = headAz;
			_biomechanicalHeadPlantEl = headEl;
			_biomechanicalCommandShadowAz = shadowAz;
			_biomechanicalCommandShadowEl = shadowEl;
			_biomechanicalHasReflexPrevPlants = false;

			_biomechanicalCachedEyeTau1Ms = _biomechanicalEyeTau1Ms;
			_biomechanicalAppliedEyeTau1Ms = tau1Ms;
			_biomechanicalCachedEyeTau2Ms = _biomechanicalEyeTau2Ms;
			_biomechanicalCachedHeadInertia = _biomechanicalHeadInertia;
			_biomechanicalCachedHeadDamping = _biomechanicalHeadDamping;
			_biomechanicalCachedHeadStiffness = _biomechanicalHeadStiffness;
			_biomechanicalCachedCommandDampingSec = _biomechanicalCommandDampingSec;
		}






		private void StepBiomechanicalReflexes()
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerBiomechReflexes.Auto();
#endif

			if (_biomechanicalVcrAz == null) return;

			double now = _inSpaceStateClockSec;
			if (!_biomechanicalReflexClockValid)
			{
				_biomechanicalLastReflexClockSec = now;
				_biomechanicalReflexClockValid = true;
				return;
			}
			float dt = (float)(now - _biomechanicalLastReflexClockSec);
			if (dt <= 0f) return;
			_biomechanicalLastReflexClockSec = now;






			bool plantsThere = _biomechanicalHeadPlantAz != null && _biomechanicalCommandShadowAz != null;
			bool meanPlantVel = plantsThere && _biomechanicalHasReflexPrevPlants;
			float headPlantVelAz = 0f, headPlantVelEl = 0f, shadowVelAz = 0f, shadowVelEl = 0f;
			if (plantsThere)
			{
				headPlantVelAz = meanPlantVel
					? (_biomechanicalHeadPlantAz.AngleDeg - _biomechanicalReflexPrevHeadAz) / dt
					: _biomechanicalHeadPlantAz.VelocityDegPerSec;
				headPlantVelEl = meanPlantVel
					? (_biomechanicalHeadPlantEl.AngleDeg - _biomechanicalReflexPrevHeadEl) / dt
					: _biomechanicalHeadPlantEl.VelocityDegPerSec;
				shadowVelAz = meanPlantVel
					? (_biomechanicalCommandShadowAz.AngleDeg - _biomechanicalReflexPrevShadowAz) / dt
					: _biomechanicalCommandShadowAz.VelocityDegPerSec;
				shadowVelEl = meanPlantVel
					? (_biomechanicalCommandShadowEl.AngleDeg - _biomechanicalReflexPrevShadowEl) / dt
					: _biomechanicalCommandShadowEl.VelocityDegPerSec;
				_biomechanicalReflexPrevHeadAz = _biomechanicalHeadPlantAz.AngleDeg;
				_biomechanicalReflexPrevHeadEl = _biomechanicalHeadPlantEl.AngleDeg;
				_biomechanicalReflexPrevShadowAz = _biomechanicalCommandShadowAz.AngleDeg;
				_biomechanicalReflexPrevShadowEl = _biomechanicalCommandShadowEl.AngleDeg;
				_biomechanicalHasReflexPrevPlants = true;
			}

			var block = BiomechanicalInSpaceState;
			Vector3 up = ResolveCharacterUp();
			Vector3 trunkFwd = ResolveTrunkReferenceForward();
			Vector3 planar = Vector3.ProjectOnPlane(trunkFwd, up);
			if (planar.sqrMagnitude < 1e-6f) return;
			Vector3 right = Vector3.Cross(up, planar.normalized).normalized;




			float balance = Mathf.Clamp01(_biomechanicalVcrCcrBalance);




			float engagement = BiomechanicalChainPushLive()
				? 1f
				: Mathf.Clamp01(_biomechanicalIdleSteadying);
			float vcrGain = _biomechanicalVcrGain * 2f * balance * engagement;
			float ccrGain = _biomechanicalCcrGain * 2f * (1f - balance) * engagement;
			_biomechanicalVcrAz.SetParameters(vcrGain, 0f);
			_biomechanicalVcrEl.SetParameters(vcrGain, 0f);
			_biomechanicalCcrAz.SetParameters(ccrGain, 0f);
			_biomechanicalCcrEl.SetParameters(ccrGain, 0f);

			Vector3 headVel = block.ActualVelocityDegPerSec(GazeStateSegment.Head);
			float wAz = Vector3.Dot(headVel, up);
			float wEl = Vector3.Dot(headVel, right);









			Vector3 trunkActVel = block.ActualVelocityDegPerSec(GazeStateSegment.TrunkReference);
			Vector3 trunkCmdVel = block.CommandedVelocityDegPerSec(GazeStateSegment.TrunkReference);
			Vector3 expectedVel = block.ExternalMotionVoluntary01 * trunkCmdVel;
			if (_animatorMotionIsDeliberate)
				expectedVel += trunkActVel - trunkCmdVel;



			_biomechanicalDiagTrunkExpectedVel = expectedVel
				* Mathf.Clamp01(_biomechanicalExpectedMotionBlend);
			expectedVel += BiomechanicalContributionRate(GazeLoopConsumer.NeckInnerLoop,
				GazeContribution.IdleSway, dt,
				ref _biomechanicalPrevSwayDelta, ref _biomechanicalHasPrevSway);
			expectedVel += BiomechanicalContributionRate(GazeLoopConsumer.NeckInnerLoop,
				GazeContribution.ProsodyHead, dt,
				ref _biomechanicalPrevProsodyDelta, ref _biomechanicalHasPrevProsody);
			expectedVel += BiomechanicalContributionRate(GazeLoopConsumer.NeckInnerLoop,
				GazeContribution.BreathLean, dt,
				ref _biomechanicalPrevBreathLean, ref _biomechanicalHasPrevBreath);
			float alpha = Mathf.Clamp01(_biomechanicalExpectedMotionBlend);
			float expAz = alpha * Vector3.Dot(expectedVel, up);
			float expEl = alpha * Vector3.Dot(expectedVel, right);






			float onTrunkAz = 0f, onTrunkEl = 0f;
			if (block.TryGetActual(GazeStateSegment.Head, out Quaternion headActual))
				ComputeYawPitchDeltaWorld(trunkFwd,
					BiomechanicalRemoveHeadLocalContributions(headActual, includeProsody: true) * HeadOpticalFwd,
					up, out onTrunkAz, out onTrunkEl);
			float onTrunkVelAz = 0f, onTrunkVelEl = 0f;
			if (_biomechanicalHasPrevOnTrunk)
			{
				onTrunkVelAz = (onTrunkAz - _biomechanicalPrevOnTrunkAz) / dt;
				onTrunkVelEl = (onTrunkEl - _biomechanicalPrevOnTrunkEl) / dt;
			}
			_biomechanicalPrevOnTrunkAz = onTrunkAz;
			_biomechanicalPrevOnTrunkEl = onTrunkEl;
			_biomechanicalHasPrevOnTrunk = true;






			bool lookOwnsNeck = BiomechanicalChainPushLive()
				&& _biomechanicalCommandShadowAz != null && _biomechanicalCommandShadowEl != null;
			float meantAz = lookOwnsNeck ? _biomechanicalCommandShadowAz.AngleDeg : 0f;
			float meantEl = lookOwnsNeck ? _biomechanicalCommandShadowEl.AngleDeg : 0f;
			float meantVelAz = lookOwnsNeck ? shadowVelAz : 0f;
			float meantVelEl = lookOwnsNeck ? shadowVelEl : 0f;




			float vcrAz = _biomechanicalVcrAz.Step(-(wAz - expAz - meantVelAz), dt);
			float vcrEl = _biomechanicalVcrEl.Step(-(wEl - expEl - meantVelEl), dt);
			float ccrAz = _biomechanicalCcrAz.Step(-((onTrunkAz - meantAz)
				+ BiomechanicalSpindleLeadSec * (onTrunkVelAz - meantVelAz)), dt);
			float ccrEl = _biomechanicalCcrEl.Step(-((onTrunkEl - meantEl)
				+ BiomechanicalSpindleLeadSec * (onTrunkVelEl - meantVelEl)), dt);
			_biomechanicalHeldReflexDriveAz = vcrAz + ccrAz;
			_biomechanicalHeldReflexDriveEl = vcrEl + ccrEl;

			StepBiomechanicalVor(dt, up, right, wAz - headPlantVelAz, wEl - headPlantVelEl);
		}




		private bool ResolveBiomechanicalIdleSteadyingLive(bool driverEligibleForIdle)
			=> _biomechanicalIdleSteadyingEnabled
			   && _chainDistributionMode == ChainDistribution.Biomechanical
			   && driverEligibleForIdle
			   && !BiomechanicalChainPushLive()
			   && HeadThere;










		private void StepBiomechanicalIdleSteadying(float dt)
		{
			if (dt <= 0f) return;

			EnsureBiomechanicalElements();
			AuditBiomechanicalStateFinite();
			_inSpaceStateClockSec += dt;
			SubmitBiomechanicalTrunkCommandedSample(_inSpaceStateClockSec);

			ResolveBiomechanicalCervicalEnvelope(
				out float envAzDeg, out float envElDownDeg, out float envElUpDeg);
			float envAz = _biomechanicalHeadStiffness * envAzDeg;
			float envElDown = _biomechanicalHeadStiffness * envElDownDeg;
			float envElUp = _biomechanicalHeadStiffness * envElUpDeg;
			float cmdAz = Mathf.Clamp(_biomechanicalHeldReflexDriveAz, -envAz, envAz);
			float cmdEl = EyesGazeMath.ClampPitchDelta(_biomechanicalHeldReflexDriveEl, envElDown, envElUp);
			_biomechanicalHeadPlantAz.Step(cmdAz, dt);
			_biomechanicalHeadPlantEl.Step(cmdEl, dt);
			_biomechanicalIdleSteadyingTicks++;

			StageBiomechanicalIdleSteadyingDeltas();
		}





		private void StageBiomechanicalIdleSteadyingDeltas()
		{
			float headTotalAz = _biomechanicalHeadPlantAz.AngleDeg;
			float headTotalEl = _biomechanicalHeadPlantEl.AngleDeg;
			Vector3 characterUp = ResolveCharacterUp();
			ChainShare share = ResolveChainShare(headTotalEl);
			_biomechanicalIdleSteadyingHeadWorldDelta = ComposeDeltaAboutFrame(characterUp,
				headTotalAz * share.HeadYaw, headTotalEl * share.HeadPitch, 0f);

			int n = _neckBones != null ? _neckBones.Length : 0;
			if (_biomechanicalIdleSteadyingNeckBones.Length < n)
			{
				_biomechanicalIdleSteadyingNeckBones = new Transform[n];
				_biomechanicalIdleSteadyingNeckWorldDeltas = new Quaternion[n];
			}
			_biomechanicalIdleSteadyingNeckCount = 0;
			for (int i = 0; i < n; i++)
			{
				Transform bone = _neckBones[i].Bone;
				if (!BoneThere(bone)) continue;
				NeckChainShare neck = ResolveNeckChainShare(share, i);
				if (neck.Yaw <= 0f && neck.Pitch <= 0f) continue;
				_biomechanicalIdleSteadyingNeckBones[_biomechanicalIdleSteadyingNeckCount] = bone;
				_biomechanicalIdleSteadyingNeckWorldDeltas[_biomechanicalIdleSteadyingNeckCount] =
					ComposeDeltaAboutFrame(characterUp,
						headTotalAz * neck.Yaw, headTotalEl * neck.Pitch, 0f);
				_biomechanicalIdleSteadyingNeckCount++;
			}
		}




		private void PushBiomechanicalIdleSteadyingHeadDelta()
		{
			if (!_biomechanicalIdleSteadyingLive || !HeadThere || _composer == null) return;
			if (IsExactIdentity(_biomechanicalIdleSteadyingHeadWorldDelta)) return;
			Quaternion headLocal = ConjugateDeltaIntoBone(_biomechanicalIdleSteadyingHeadWorldDelta, _headBone);
			_composer.PushBone(_headBone, headLocal, BoneChannelMode.Delta, 1f, EyesSourceId);
		}



		private void PushBiomechanicalIdleSteadyingNeckDeltas()
		{
			if (!_biomechanicalIdleSteadyingLive || _composer == null) return;
			for (int i = 0; i < _biomechanicalIdleSteadyingNeckCount; i++)
			{
				Transform bone = _biomechanicalIdleSteadyingNeckBones[i];
				if (!BoneThere(bone)) continue;
				Quaternion worldDelta = _biomechanicalIdleSteadyingNeckWorldDeltas[i];
				if (IsExactIdentity(worldDelta)) continue;
				_composer.PushBone(bone, ConjugateDeltaIntoBone(worldDelta, bone),
					BoneChannelMode.Delta, 1f, EyesSourceId);
			}
		}










		private void StepBiomechanicalVor(float dt, Vector3 up, Vector3 right, float wDistAz, float wDistEl)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerBiomechVor.Auto();
#endif

			if (_biomechanicalEyePlantAz == null || !_biomechanicalEstimator.HasSetpoint) return;

			float kv = Mathf.Clamp01(_biomechanicalVorGain);





			if (BiomechanicalInSpaceState.TryGetExpectedContribution(
				GazeLoopConsumer.EyeVor, GazeContribution.Fixational, out Quaternion fix))
			{
				FacialAngle.ToAngleAxis(fix, out float fixAngle, out Vector3 fixAxis);
				if (Mathf.Abs(fixAngle) > 1e-6f)
				{
					Vector3 fixRate = fixAxis * (fixAngle / dt);
					if (BiomechanicalInSpaceState.TryGetActual(
						GazeStateSegment.Head, out Quaternion headWorld))
						fixRate = headWorld * fixRate;
					wDistAz -= Vector3.Dot(fixRate, up);
					wDistEl -= Vector3.Dot(fixRate, right);
				}
			}

			Vector3 anchor = ResolveBiomechanicalAnchor();
			Vector3 rel = _biomechanicalEstimator.Setpoint - anchor;
			float relSq = rel.sqrMagnitude;

			float suppAz = 0f, suppEl = 0f;
			if (!DebugForceVorCountermandOff && relSq > 1e-4f)
			{




				Vector3 vT = _biomechanicalEstimator.VelocityEstimate
					* Mathf.Clamp01(_biomechanicalEstimateFidelity);
				TryResolveLineOfSightAngularRate(rel, vT, up, right, 0f,
					out _, out float wTargetAz, out float wTargetEl);
				suppAz = BiomechanicalCountermand01(wTargetAz, wDistAz);
				suppEl = BiomechanicalCountermand01(wTargetEl, wDistEl);
			}

			float rateAz = -kv * (1f - suppAz) * wDistAz;
			float rateEl = -kv * (1f - suppEl) * wDistEl;






			if (_biomechanicalHasPrevAnchor && !DebugPinTranslationalVorDead && relSq > 1e-4f
				&& !_biomechanicalEstimator.HasGivenUp)
			{
				Vector3 anchorVel = (anchor - _biomechanicalPrevAnchorPos) / dt;
				Vector3 wTrans = Vector3.Cross(rel, -anchorVel) / relSq * Mathf.Rad2Deg;
				rateAz += Vector3.Dot(wTrans, up);
				rateEl += Vector3.Dot(wTrans, right);
			}
			_biomechanicalPrevAnchorPos = anchor;
			_biomechanicalHasPrevAnchor = true;







			float relax = Mathf.Exp(-dt / Mathf.Max(0.01f, EffectiveBiomechanicalEyeTau1Ms * 0.001f));
			_biomechanicalVorInjectedAz *= relax;
			_biomechanicalVorInjectedEl *= relax;

			if (rateAz != 0f)
			{
				float nextAz = _biomechanicalEyePlantAz.AngleDeg + rateAz * dt;
				float stopAz = EyeStopYawDeg;
				float boundedAz = Mathf.Clamp(nextAz, -stopAz, stopAz);
				_biomechanicalVorInjectedAz = Mathf.Clamp(
					_biomechanicalVorInjectedAz + (boundedAz - _biomechanicalEyePlantAz.AngleDeg),
					-stopAz, stopAz);
				_biomechanicalEyePlantAz.Reset(
					boundedAz, _biomechanicalEyePlantAz.VelocityDegPerSec);
			}
			if (rateEl != 0f)
			{
				float nextEl = _biomechanicalEyePlantEl.AngleDeg + rateEl * dt;
				float boundedEl = EyesGazeMath.ClampPitchDelta(
					nextEl, EyeStopPitchDownDeg, EyeStopPitchUpDeg);
				_biomechanicalVorInjectedEl = EyesGazeMath.ClampPitchDelta(
					_biomechanicalVorInjectedEl + (boundedEl - _biomechanicalEyePlantEl.AngleDeg),
					EyeStopPitchDownDeg, EyeStopPitchUpDeg);
				_biomechanicalEyePlantEl.Reset(
					boundedEl, _biomechanicalEyePlantEl.VelocityDegPerSec);
			}
		}


















		private BiomechanicalEyeGates ReadBiomechanicalEyeGates(GazeDistribution d, float mhAz, float mhEl,
			float gazeErrorAz, float gazeErrorEl, Vector3 anchor, Vector3 zeroRef, Vector3 up,
			float vAz, float vEl, out float counterAz, out float counterEl)
		{
			float keepAz = 1f, keepEl = 1f;
			Vector3 planar = Vector3.ProjectOnPlane(zeroRef, up);
			Vector3 rel = _biomechanicalEstimator.Setpoint - anchor;
			if (planar.sqrMagnitude > 1e-6f && rel.sqrMagnitude > 1e-4f)
			{
				Vector3 right = Vector3.Cross(up, planar.normalized).normalized;
				Vector3 vT = _biomechanicalEstimator.VelocityEstimate
					* Mathf.Clamp01(_biomechanicalEstimateFidelity);
				TryResolveLineOfSightAngularRate(rel, vT, up, right, 0f,
					out _, out float wTargetAz, out float wTargetEl);
				keepAz = 1f - BiomechanicalCountermand01(wTargetAz, vAz);
				keepEl = 1f - BiomechanicalCountermand01(wTargetEl, vEl);
			}
			vAz *= keepAz;
			vEl *= keepEl;
			var gates = new BiomechanicalEyeGates
			{
				FreeAz = Mathf.Abs(d.EyeTargetAzDeg - mhAz) < BiomechanicalEyeTargetFreeEpsilonDeg,
				FreeEl = Mathf.Abs(d.EyeTargetElDeg - mhEl) < BiomechanicalEyeTargetFreeEpsilonDeg,
			};
			gates.OpenAz = gates.FreeAz || BiomechanicalGazeLandedOnAxis(gazeErrorAz, vAz);
			gates.OpenEl = gates.FreeEl || BiomechanicalGazeLandedOnAxis(gazeErrorEl, vEl);
			counterAz = gates.OpenAz ? keepAz : 0f;
			counterEl = gates.OpenEl ? keepEl : 0f;
			return gates;
		}



		private void ApplyBiomechanicalHeadCounterRotation(float counterAz, float counterEl,
			float headStartAz, float headStartEl)
		{
			if (counterAz != 0f)
			{
				_biomechanicalEyePlantAz.Reset(
					_biomechanicalEyePlantAz.AngleDeg - (_biomechanicalHeadPlantAz.AngleDeg - headStartAz) * counterAz,
					_biomechanicalEyePlantAz.VelocityDegPerSec);
			}
			if (counterEl != 0f)
			{
				_biomechanicalEyePlantEl.Reset(
					_biomechanicalEyePlantEl.AngleDeg - (_biomechanicalHeadPlantEl.AngleDeg - headStartEl) * counterEl,
					_biomechanicalEyePlantEl.VelocityDegPerSec);
			}
		}








		private void StepBiomechanicalEyePath(ref BiomechanicalEyeStep s, float dt)
		{
			float eyeStartAz = _biomechanicalEyePlantAz.AngleDeg;
			float eyeStartEl = _biomechanicalEyePlantEl.AngleDeg;
			float eyeStartVelAz = _biomechanicalEyePlantAz.VelocityDegPerSec;
			float eyeStartVelEl = _biomechanicalEyePlantEl.VelocityDegPerSec;


			_biomechanicalEyePlantAz.Step(s.DriveAz, dt);
			_biomechanicalEyePlantEl.Step(s.DriveEl, dt);
			ApplyBiomechanicalHeadCounterRotation(s.CounterAz, s.CounterEl, s.HeadStartAz, s.HeadStartEl);


			int n = Mathf.Min(Mathf.CeilToInt(dt * BiomechanicalEyeRedoHz - 1e-3f), BiomechanicalEyeRedoMaxSubsteps);
			if (n <= 1) return;

			float eyeAz = _biomechanicalEyePlantAz.AngleDeg;
			float eyeEl = _biomechanicalEyePlantEl.AngleDeg;
			GazeDistribution dEnd = DistributeBiomechanicalEyeGoal(ref s,
				s.HeadAz + (_biomechanicalHeadPlantAz.AngleDeg - s.HeadStartAz),
				s.HeadEl + (_biomechanicalHeadPlantEl.AngleDeg - s.HeadStartEl),
				eyeAz, eyeEl, out float gazeErrorAz, out float gazeErrorEl, out float mhAz, out float mhEl);
			BiomechanicalEyeGates end = ReadBiomechanicalEyeGates(dEnd, mhAz, mhEl, gazeErrorAz, gazeErrorEl,
				s.Anchor, s.ZeroRef, s.Up,
				_biomechanicalHeadPlantAz.VelocityDegPerSec, _biomechanicalHeadPlantEl.VelocityDegPerSec,
				out _, out _);
			if (end.SameAs(s.Gates)) return;

			_biomechanicalEyePlantAz.Reset(eyeStartAz, eyeStartVelAz);
			_biomechanicalEyePlantEl.Reset(eyeStartEl, eyeStartVelEl);
			RedoBiomechanicalEyeStep(ref s, n, dt);
		}


		private GazeDistribution DistributeBiomechanicalEyeGoal(ref BiomechanicalEyeStep s, float headAz, float headEl,
			float eyeAz, float eyeEl, out float gazeErrorAz, out float gazeErrorEl, out float mhAz, out float mhEl)
		{
			gazeErrorAz = s.TargetAz - (headAz + eyeAz);
			gazeErrorEl = s.TargetEl - (headEl + eyeEl);
			float cplErrAz = s.Coupled ? gazeErrorAz + _biomechanicalCplCorrAz : gazeErrorAz;
			float cplErrEl = s.Coupled ? gazeErrorEl + _biomechanicalCplCorrEl : gazeErrorEl;
			GazeDistribution d = _biomechanicalDistributor.Distribute(
				cplErrAz, cplErrEl, eyeAz, eyeEl,
				EffectiveEyeCommandYawDeg,
				EffectiveEyeCommandPitchDownDeg, EffectiveEyeCommandPitchUpDeg,
				_roundedRotationLimits,
				GazeKneeEdges.Uniform(ResolveBiomechanicalEyesOnlyOuterEdgeDeg(),
					_biomechanicalKneeSoftnessDeg));
			mhAz = cplErrAz + eyeAz;
			mhEl = cplErrEl + eyeEl;
			if (_roundedRotationLimits)
				KeepBiomechanicalEyeVertical(ref d, mhAz, mhEl);
			return d;
		}





		private void RedoBiomechanicalEyeStep(ref BiomechanicalEyeStep s, int n, float dt)
		{
			float h = dt / n;
			_biomechanicalRedoHeadAz.CopyFrom(_biomechanicalHeadPlantAz);
			_biomechanicalRedoHeadEl.CopyFrom(_biomechanicalHeadPlantEl);
			_biomechanicalRedoShadowAz.CopyFrom(_biomechanicalCommandShadowAz);
			_biomechanicalRedoShadowEl.CopyFrom(_biomechanicalCommandShadowEl);
			_biomechanicalRedoHeadAz.Reset(s.HeadStartAz, s.HeadStartVelAz);
			_biomechanicalRedoHeadEl.Reset(s.HeadStartEl, s.HeadStartVelEl);
			_biomechanicalRedoShadowAz.Reset(s.ShadowStartAz, s.ShadowStartVelAz);
			_biomechanicalRedoShadowEl.Reset(s.ShadowStartEl, s.ShadowStartVelEl);
			_biomechanicalRedoHeadPathAz[0] = s.HeadStartAz;
			_biomechanicalRedoHeadPathEl[0] = s.HeadStartEl;
			_biomechanicalRedoHeadVelAz[0] = s.HeadStartVelAz;
			_biomechanicalRedoHeadVelEl[0] = s.HeadStartVelEl;
			for (int k = 1; k <= n; k++)
			{
				StepHeadAsShadowPlusReflex(_biomechanicalRedoHeadAz, _biomechanicalRedoShadowAz,
					s.ShadowDriveAz, s.ReflexDriveAz, h);
				StepHeadAsShadowPlusReflex(_biomechanicalRedoHeadEl, _biomechanicalRedoShadowEl,
					s.ShadowDriveEl, s.ReflexDriveEl, h);
				_biomechanicalRedoHeadPathAz[k] = _biomechanicalRedoHeadAz.AngleDeg;
				_biomechanicalRedoHeadPathEl[k] = _biomechanicalRedoHeadEl.AngleDeg;
				_biomechanicalRedoHeadVelAz[k] = _biomechanicalRedoHeadAz.VelocityDegPerSec;
				_biomechanicalRedoHeadVelEl[k] = _biomechanicalRedoHeadEl.VelocityDegPerSec;
			}
			_biomechanicalRedoHeadPathAz[n] = _biomechanicalHeadPlantAz.AngleDeg;
			_biomechanicalRedoHeadPathEl[n] = _biomechanicalHeadPlantEl.AngleDeg;

			for (int k = 0; k < n; k++)
			{
				float eyeAz = _biomechanicalEyePlantAz.AngleDeg;
				float eyeEl = _biomechanicalEyePlantEl.AngleDeg;
				GazeDistribution d = DistributeBiomechanicalEyeGoal(ref s,
					s.HeadAz + (_biomechanicalRedoHeadPathAz[k] - s.HeadStartAz),
					s.HeadEl + (_biomechanicalRedoHeadPathEl[k] - s.HeadStartEl),
					eyeAz, eyeEl, out float gazeErrorAz, out float gazeErrorEl, out float mhAz, out float mhEl);
				float driveAz = k == 0 ? s.DriveAz : d.EyeTargetAzDeg + s.FixationalAz;
				float driveEl = k == 0 ? s.DriveEl : d.EyeTargetElDeg + s.FixationalEl;
				_biomechanicalEyePlantAz.Step(driveAz, h);
				_biomechanicalEyePlantEl.Step(driveEl, h);
				ReadBiomechanicalEyeGates(d, mhAz, mhEl, gazeErrorAz, gazeErrorEl, s.Anchor, s.ZeroRef, s.Up,
					_biomechanicalRedoHeadVelAz[k], _biomechanicalRedoHeadVelEl[k], out float counterAz, out float counterEl);
				if (counterAz != 0f)
				{
					_biomechanicalEyePlantAz.Reset(
						_biomechanicalEyePlantAz.AngleDeg
							- (_biomechanicalRedoHeadPathAz[k + 1] - _biomechanicalRedoHeadPathAz[k]) * counterAz,
						_biomechanicalEyePlantAz.VelocityDegPerSec);
				}
				if (counterEl != 0f)
				{
					_biomechanicalEyePlantEl.Reset(
						_biomechanicalEyePlantEl.AngleDeg
							- (_biomechanicalRedoHeadPathEl[k + 1] - _biomechanicalRedoHeadPathEl[k]) * counterEl,
						_biomechanicalEyePlantEl.VelocityDegPerSec);
				}
			}
		}



		private static bool BiomechanicalGazeLandedOnAxis(float gazeErrorDeg, float headVelDegPerSec)
			=> Mathf.Abs(gazeErrorDeg) <= BiomechanicalGazeLandedDeg
				|| gazeErrorDeg * headVelDegPerSec <= 0f;































		private static bool TryResolveLineOfSightAngularRate(
			Vector3 relativeTargetPos, Vector3 targetVelocity, Vector3 up, Vector3 right,
			float minRangeSqM,
			out Vector3 rateVector, out float rateAzDegPerSec, out float rateElDegPerSec)
		{
			rateVector = Vector3.zero;
			rateAzDegPerSec = 0f;
			rateElDegPerSec = 0f;
			float relSq = relativeTargetPos.sqrMagnitude;
			if (relSq <= 1e-4f) return false;
			rateVector = Vector3.Cross(relativeTargetPos, targetVelocity)
				/ Mathf.Max(relSq, minRangeSqM) * Mathf.Rad2Deg;
			rateAzDegPerSec = Vector3.Dot(rateVector, up);
			rateElDegPerSec = Vector3.Dot(rateVector, right);
			return true;
		}



		private struct BiomechanicalTargetMotionSample
		{
			public double TimeSec;
			public float AzDegPerSec;
			public float ElDegPerSec;
			public float MagDegPerSec;
		}







		private void StepBiomechanicalTargetMotion(
			Vector3 anchor, Vector3 characterUp, Vector3 trunkForward, float dt)
		{



			int required = Mathf.Clamp(
				Mathf.CeilToInt(Mathf.Max(0f, _biomechanicalTargetMotionNoticeDelaySec)
					/ Mathf.Max(1e-4f, dt)) + 2,
				2, BiomechanicalTargetMotionHistoryMax);
			if (_biomechanicalTargetMotionHistory == null
				|| _biomechanicalTargetMotionHistory.Length < required)
			{
				_biomechanicalTargetMotionHistory = new BiomechanicalTargetMotionSample[required];
				_biomechanicalTargetMotionHistoryHead = 0;
				_biomechanicalTargetMotionHistoryDepth = 0;
			}
			int capacity = _biomechanicalTargetMotionHistory.Length;

			float az = 0f, el = 0f, mag = 0f;
			Vector3 planar = Vector3.ProjectOnPlane(trunkForward, characterUp);



			_biomechanicalNearPole = planar.sqrMagnitude < BiomechanicalPolarPlanarEpsilon;
			if (_biomechanicalEstimator.HasSetpoint && planar.sqrMagnitude >= 1e-6f)
			{
				Vector3 right = Vector3.Cross(characterUp, planar.normalized).normalized;
				Vector3 vT = _biomechanicalEstimator.VelocityEstimate;
				if (_biomechanicalTargetMotionFidelityScalingEnabled)
					vT *= Mathf.Clamp01(_biomechanicalEstimateFidelity);





				float minRange = Mathf.Max(0f, _biomechanicalTargetMotionMinRangeM);
				if (TryResolveLineOfSightAngularRate(
					_biomechanicalEstimator.Setpoint - anchor, vT, characterUp, right,
					minRange * minRange, out Vector3 rate, out az, out el))
					mag = rate.magnitude;
			}

			_biomechanicalTargetMotionRawDegPerSec = mag;

			_biomechanicalTargetMotionHistory[_biomechanicalTargetMotionHistoryHead] =
				new BiomechanicalTargetMotionSample
				{
					TimeSec = _inSpaceStateClockSec,
					AzDegPerSec = az,
					ElDegPerSec = el,
					MagDegPerSec = mag,
				};
			_biomechanicalTargetMotionHistoryHead =
				(_biomechanicalTargetMotionHistoryHead + 1) % capacity;
			if (_biomechanicalTargetMotionHistoryDepth < capacity)
				_biomechanicalTargetMotionHistoryDepth++;

			ReadBiomechanicalTargetMotionDelayed(
				_inSpaceStateClockSec - Mathf.Max(0f, _biomechanicalTargetMotionNoticeDelaySec),
				out _biomechanicalTargetMotionAzDegPerSec,
				out _biomechanicalTargetMotionElDegPerSec,
				out _biomechanicalTargetMotionDegPerSec);
		}




















		private void ReadBiomechanicalTargetMotionDelayed(
			double atTimeSec, out float az, out float el, out float mag)
		{
			az = 0f;
			el = 0f;
			mag = 0f;
			int depth = _biomechanicalTargetMotionHistoryDepth;
			if (depth == 0 || _biomechanicalTargetMotionHistory == null) return;

			int capacity = _biomechanicalTargetMotionHistory.Length;
			int older = -1;
			int newer = -1;
			for (int back = 1; back <= depth; back++)
			{
				int probe = (_biomechanicalTargetMotionHistoryHead - back + capacity) % capacity;
				if (_biomechanicalTargetMotionHistory[probe].TimeSec <= atTimeSec)
				{
					older = probe;
					break;
				}
				newer = probe;
			}

			if (older < 0)
			{
				int oldest = (_biomechanicalTargetMotionHistoryHead - depth + capacity) % capacity;
				az = _biomechanicalTargetMotionHistory[oldest].AzDegPerSec;
				el = _biomechanicalTargetMotionHistory[oldest].ElDegPerSec;
				mag = _biomechanicalTargetMotionHistory[oldest].MagDegPerSec;
				return;
			}

			BiomechanicalTargetMotionSample a = _biomechanicalTargetMotionHistory[older];
			if (newer < 0)
			{
				az = a.AzDegPerSec;
				el = a.ElDegPerSec;
				mag = a.MagDegPerSec;
				return;
			}

			BiomechanicalTargetMotionSample b = _biomechanicalTargetMotionHistory[newer];
			double span = b.TimeSec - a.TimeSec;
			float u = span > 0d ? Mathf.Clamp01((float)((atTimeSec - a.TimeSec) / span)) : 0f;
			az = Mathf.Lerp(a.AzDegPerSec, b.AzDegPerSec, u);
			el = Mathf.Lerp(a.ElDegPerSec, b.ElDegPerSec, u);
			mag = Mathf.Lerp(a.MagDegPerSec, b.MagDegPerSec, u);
		}





		private bool BiomechanicalTargetBelievedStill => _biomechanicalTargetBelievedStill;







		private bool BiomechanicalGapShrinking
			=> _biomechanicalLastErrRateSignedDegPerSec
			   < -Mathf.Max(0f, _biomechanicalGapClosingDegPerSec);







		private bool BiomechanicalSettleConditionMet
			=> BiomechanicalTargetBelievedStill && !BiomechanicalGapShrinking;






		private bool BiomechanicalSettledOnTarget
			=> _biomechanicalSettleMemory == BiomechanicalSettleMemory.CommitOnSettle
				? _biomechanicalHoldCommitted
				: _biomechanicalSettleConditionSec >= Mathf.Max(0f, _biomechanicalSettleDwellSec)
				  && BiomechanicalTargetBelievedStill;




		private bool BiomechanicalHoldEpisodeActive
			=> _biomechanicalModeFast && !BiomechanicalSettledOnTarget;





























		private void StepBiomechanicalReleaseLatch()
		{
			float el = _biomechanicalTargetMotionElDegPerSec;
			float enter = el >= 0f
				? Mathf.Max(0f, _biomechanicalReleaseDownDegPerSec)
				: Mathf.Max(0f, _biomechanicalReleaseUpDegPerSec);
			float mark = _biomechanicalReleaseLatched
				? enter * Mathf.Clamp01(_biomechanicalReleaseExitScale)
				: enter;
			float off = mark * Mathf.Max(1f, _biomechanicalReleaseOffAxisScale);

			_biomechanicalReleaseLatched = _biomechanicalNearPole
				? _biomechanicalTargetMotionDegPerSec > off
				: Mathf.Abs(el) > mark
				  || Mathf.Abs(_biomechanicalTargetMotionAzDegPerSec) > off;
		}

		private bool BiomechanicalReleaseDemanded => _biomechanicalReleaseLatched;

















		private void ObserveBiomechanicalHoldDemandChange(float azTarget, float elTarget,
			Vector3 zeroRef, Vector3 characterUp)
		{
			if (!_biomechanicalHoldDemandLatch.IsSet)
			{
				_biomechanicalHoldDemandLatch.SetFromChart(azTarget, elTarget, zeroRef, characterUp);
				return;
			}




			_biomechanicalHoldDemandLatch.GetChart(zeroRef, characterUp,
				out float latchAz, out float latchEl);
			float threshold = Mathf.Max(0f, _biomechanicalModeThresholdDeg);
			if (Mathf.Abs(azTarget - latchAz) <= threshold
				&& Mathf.Abs(elTarget - latchEl) <= threshold)
				return;

			_biomechanicalHoldDemandLatch.SetFromChart(azTarget, elTarget, zeroRef, characterUp);
			ClearBiomechanicalHoldCommitment();
		}






		private void ClearBiomechanicalHoldCommitment()
		{
			if (_biomechanicalHoldCommitted) _biomechanicalHoldCommitTransitions++;
			_biomechanicalHoldCommitted = false;
			_biomechanicalSettleConditionSec = 0f;
		}

		private void StepBiomechanicalSettleDecision(float dt)
		{
			float still = Mathf.Max(0f, _biomechanicalTargetStillDegPerSec);
			float moving = Mathf.Max(still, _biomechanicalTargetMovingDegPerSec);
			float perceived = _biomechanicalTargetMotionDegPerSec;
			if (_biomechanicalTargetBelievedStill)
			{
				if (perceived > moving) _biomechanicalTargetBelievedStill = false;
			}
			else if (perceived < still) _biomechanicalTargetBelievedStill = true;





			if (BiomechanicalSettleConditionMet) _biomechanicalSettleConditionSec += dt;
			else _biomechanicalSettleConditionSec = 0f;

			if (_biomechanicalSettleConditionSec >= Mathf.Max(0f, _biomechanicalSettleDwellSec)
				&& !_biomechanicalHoldCommitted)
			{
				_biomechanicalHoldCommitted = true;
				_biomechanicalHoldCommitTransitions++;
			}
		}

		private static float BiomechanicalCountermand01(float wTarget, float wDist)
		{
			if (wDist == 0f) return 0f;
			float ratio = wTarget / wDist;
			return ratio < 0f ? 0f : (ratio > 1f ? 1f : ratio);
		}









		private Vector3 BiomechanicalContributionRate(GazeLoopConsumer consumer,
			GazeContribution contribution, float dt,
			ref Quaternion prev, ref bool hasPrev)
		{
			if (!BiomechanicalInSpaceState.TryGetExpectedContribution(
				consumer, contribution, out Quaternion delta))
			{
				hasPrev = false;
				return Vector3.zero;
			}
			if (!hasPrev)
			{
				prev = delta;
				hasPrev = true;
				return Vector3.zero;
			}
			Quaternion step = delta * Quaternion.Inverse(prev);
			prev = delta;
			FacialAngle.ToAngleAxis(step, out float angle, out Vector3 axis);
			if (Mathf.Abs(angle) < 1e-6f) return Vector3.zero;
			return axis * (angle / dt);
		}








		private void StepBiomechanicalFixational(ref float eyeTargetAz, ref float eyeTargetEl, float dt)
		{
#if FACECUE_PROFILERMARKERS
			using var _prof = s_MarkerBiomechFixational.Auto();
#endif

			if (dt <= 0f) return;







			bool live = !BiomechanicalHoldEpisodeActive && !IsAccumulatingIdleSuppressed;

			if (live && _ocularDriftEnabled)
			{


				float theta = 1f / Mathf.Max(0.01f, _driftReturnSec);
				float hold = Mathf.Exp(-theta * dt);
				float noise = _driftAmplitudeDeg * Mathf.Sqrt(Mathf.Max(0f, 1f - hold * hold));
				_biomechanicalFixDriftAzDeg = _biomechanicalFixDriftAzDeg * hold
					+ FacialRng.Gaussian(BiomechanicalFixRng) * noise;
				_biomechanicalFixDriftElDeg = _biomechanicalFixDriftElDeg * hold
					+ FacialRng.Gaussian(BiomechanicalFixRng) * noise * _saccadeVerticalBias;
			}
			else
			{
				float fall = Mathf.Exp(-dt / BiomechanicalFixFalloffSec);
				_biomechanicalFixDriftAzDeg *= fall;
				_biomechanicalFixDriftElDeg *= fall;
			}

			if (live && _biomechanicalLeakTauSec > 0.01f)
			{




				_biomechanicalFixLeakAzDeg +=
					BiomechanicalLeakVelocity(eyeTargetAz + _biomechanicalFixLeakAzDeg) * dt;
				_biomechanicalFixLeakElDeg +=
					BiomechanicalLeakVelocity(eyeTargetEl + _biomechanicalFixLeakElDeg) * dt;
			}
			else
			{
				float fall = Mathf.Exp(-dt / BiomechanicalFixFalloffSec);
				_biomechanicalFixLeakAzDeg *= fall;
				_biomechanicalFixLeakElDeg *= fall;
			}




			if (live && _microsaccadesEnabled)
			{
				if (!_biomechanicalMicrosaccadeScheduled)
				{
					float u = Mathf.Max(1e-4f, FacialRng.Value01(BiomechanicalFixTimingRng));
					_biomechanicalNextMicrosaccadeAtSec = _inSpaceStateClockSec
						- Mathf.Log(u) * Mathf.Max(0.05f, _microsaccadeMeanIntervalSec);
					_biomechanicalMicrosaccadeScheduled = true;
				}
				if (_inSpaceStateClockSec >= _biomechanicalNextMicrosaccadeAtSec)
				{
					_biomechanicalFixDriftAzDeg = 0f;
					_biomechanicalFixDriftElDeg = 0f;
					_biomechanicalFixLeakAzDeg = 0f;
					_biomechanicalFixLeakElDeg = 0f;
					_biomechanicalMicrosaccadeScheduled = false;
				}
			}

			eyeTargetAz += _biomechanicalFixDriftAzDeg + _biomechanicalFixLeakAzDeg;
			eyeTargetEl += _biomechanicalFixDriftElDeg + _biomechanicalFixLeakElDeg;
		}




		private float BiomechanicalLeakVelocity(float heldDeg)
		{
			float tau = _biomechanicalLeakTargetVisible
				? _biomechanicalLeakTauSec * BiomechanicalLeakVisibleTauScale
				: _biomechanicalLeakTauSec;
			float ratio = Mathf.Clamp(heldDeg / BiomechanicalLeakTangentScaleDeg, -1.4f, 1.4f);
			return -(BiomechanicalLeakTangentScaleDeg / tau) * Mathf.Tan(ratio);
		}




		private void StepBiomechanicalLandingOvershoot(float dt, out float overshootAz, out float overshootEl)
		{
			overshootAz = 0f;
			overshootEl = 0f;
			if (_biomechanicalLandingOvershoot <= 0f)
			{
				_biomechanicalOvershootArmed = false;
				_biomechanicalOvershootElapsedSec = -1f;
				return;
			}
			float headAz = _biomechanicalHeadPlantAz.AngleDeg;
			float headEl = _biomechanicalHeadPlantEl.AngleDeg;
			bool shift = _biomechanicalModeFast && _biomechanicalShiftClassFast;
			if (shift && !_biomechanicalOvershootShiftPrev)
			{
				_biomechanicalOvershootLaunchAzDeg = headAz;
				_biomechanicalOvershootLaunchElDeg = headEl;
				_biomechanicalOvershootPeakDegPerSec = 0f;
				_biomechanicalOvershootArmed = true;
				_biomechanicalOvershootElapsedSec = -1f;
			}
			_biomechanicalOvershootShiftPrev = shift;

			float speedAz = _biomechanicalHeadPlantAz.VelocityDegPerSec;
			float speedEl = _biomechanicalHeadPlantEl.VelocityDegPerSec;
			float speed = Mathf.Sqrt(speedAz * speedAz + speedEl * speedEl);
			_biomechanicalOvershootPeakDegPerSec = Mathf.Max(_biomechanicalOvershootPeakDegPerSec, speed);
			if (_biomechanicalOvershootArmed
				&& _biomechanicalOvershootPeakDegPerSec > BiomechanicalLandingOvershootMinPeakDegPerSec
				&& speed < BiomechanicalLandingOvershootStartShare * _biomechanicalOvershootPeakDegPerSec)
			{
				_biomechanicalOvershootArmed = false;
				_biomechanicalOvershootElapsedSec = 0f;
				_biomechanicalOvershootLineAzDeg = headAz - _biomechanicalOvershootLaunchAzDeg;
				_biomechanicalOvershootLineElDeg = headEl - _biomechanicalOvershootLaunchElDeg;
			}
			if (_biomechanicalOvershootElapsedSec < 0f) return;

			float progress = _biomechanicalOvershootElapsedSec / _biomechanicalLandingOvershootSec;
			if (progress >= 1f)
			{
				_biomechanicalOvershootElapsedSec = -1f;
				return;
			}
			float weight = Mathf.Sin(Mathf.PI * progress) * _biomechanicalLandingOvershoot;
			overshootAz = _biomechanicalOvershootLineAzDeg * weight;
			overshootEl = _biomechanicalOvershootLineElDeg * weight;
			_biomechanicalOvershootElapsedSec += dt;
		}





		private void HoldBiomechanicalLandingFloor(
			ref float sustainAz, ref float sustainEl, float landAz, float landEl)
		{
			if (!_biomechanicalLandingFloor) return;
			sustainAz = ResolveBiomechanicalLandingFloor(sustainAz,
				_biomechanicalHeadPlantAz.AngleDeg - _biomechanicalLastKneeDriveAz, landAz);
			sustainEl = ResolveBiomechanicalLandingFloor(sustainEl,
				_biomechanicalHeadPlantEl.AngleDeg - _biomechanicalLastKneeDriveEl, landEl);
		}

		private static float ResolveBiomechanicalLandingFloor(float sustain, float hold, float endpoint)
		{
			if (endpoint > sustain && hold > sustain) return Mathf.Min(hold, endpoint);
			if (endpoint < sustain && hold < sustain) return Mathf.Max(hold, endpoint);
			return sustain;
		}








		private void StepBiomechanicalSustain(
			float demandAz, float demandEl, float eyeAz, float eyeEl, float dt)
		{
			_biomechanicalLeanRateAzDegPerSec = (_absorbDeliveredAzDeg - _biomechanicalLeanPrevAzDeg) / Mathf.Max(dt, 1e-4f);
			_biomechanicalLeanRateElDegPerSec = (_absorbDeliveredElDeg - _biomechanicalLeanPrevElDeg) / Mathf.Max(dt, 1e-4f);
			_biomechanicalLeanPrevAzDeg = _absorbDeliveredAzDeg;
			_biomechanicalLeanPrevElDeg = _absorbDeliveredElDeg;

			float movementAlpha = 1f - Mathf.Exp(
				-dt / (Mathf.Max(0.1f, BiomechanicalSustainFinishSec) / 3f));
			float cap = BiomechanicalSustainRateCapDegPerSec * dt;




			Vector3 susChartRef = ResolveTrunkReferenceForward();
			Vector3 susChartUp = ResolveCharacterUp();
			_biomechanicalSustain.GetChart(susChartRef, susChartUp,
				out float sustainAz, out float sustainEl);

			bool shiftNow = _biomechanicalModeFast && _biomechanicalShiftClassFast;


			float liveMark = Mathf.Max(0f, _biomechanicalTargetStillDegPerSec) / 3f;
			if (!_biomechanicalPursuitServoDuringCatchUp) _biomechanicalPursuitServoLive = false;
			else if (_biomechanicalTargetMotionDegPerSec > liveMark) _biomechanicalPursuitServoLive = true;
			else if (_biomechanicalTargetMotionDegPerSec < 0.5f * liveMark) _biomechanicalPursuitServoLive = false;







			float azWeight = Mathf.Clamp01((80f - Mathf.Abs(demandEl)) / 20f);
			if (azWeight > 0f)
				_biomechanicalPoleAzLatchDeg += (demandAz - _biomechanicalPoleAzLatchDeg)
					* (1f - Mathf.Exp(-dt * azWeight / BiomechanicalPoleAzLatchTauSec));
			float endpointDemandAz = _biomechanicalPoleAzLatchDeg;


			float landAz = endpointDemandAz;
			float landEl = demandEl;



			ResolveBiomechanicalComfortPitchLimits(landAz,
				out float comfortDownDeg, out float comfortUpDeg);
			_biomechanicalDiagComfortDownAtBearingDeg = comfortDownDeg;
			_biomechanicalDiagComfortUpAtBearingDeg = comfortUpDeg;

			_biomechanicalDiagOutsideComfortCone = EyesGazeMath.IsOutsideCone(
				landAz, landEl, _strainShare.HeadYawComfortDeg,
				_biomechanicalHeadComfortPitchDownDeg, _biomechanicalHeadComfortPitchUpDeg,
				_roundedRotationLimits, 0f);



			_biomechanicalDiagReleaseDemanded = BiomechanicalReleaseDemanded;
			if (_biomechanicalDiagReleaseDemanded) ClearBiomechanicalHoldCommitment();




			_biomechanicalDiagDemandAz = endpointDemandAz;
			_biomechanicalDiagDemandEl = demandEl;
			_biomechanicalDiagLandAz = landAz;
			_biomechanicalDiagLandEl = landEl;





			bool stalled = _biomechanicalLastErrRateDegPerSec < BiomechanicalModeExitErrRateDegPerSec;




			if (BiomechanicalHoldEpisodeActive && !(_biomechanicalEyeSaturated && stalled)
				&& (shiftNow || !_biomechanicalPursuitServoLive))
			{
				_biomechanicalSusEndpointAz = landAz;
				_biomechanicalSusEndpointEl = landEl;


				_biomechanicalDiagSustainPhase = shiftNow ? 1 : 0;
				if (!shiftNow) return;
















				float ramp = movementAlpha * Mathf.Clamp01((_biomechanicalLastErrMagDeg - 7.5f) / 10f);
				float dischargeAz = ResolveBiomechanicalDischargeStep(
					landAz, sustainAz, ramp, movementAlpha);
				float dischargeEl = ResolveBiomechanicalDischargeStep(
					landEl, sustainEl, ramp, movementAlpha);


				dischargeAz = ResolveStrainDriveStep(dischargeAz, landAz - _biomechanicalLastKneeDriveAz - sustainAz, movementAlpha);
				dischargeEl = ResolveStrainDriveStep(dischargeEl, landEl - _biomechanicalLastKneeDriveEl - sustainEl, movementAlpha);
				sustainAz += dischargeAz;
				sustainEl += dischargeEl;
				_biomechanicalLandingFloorRemainSec = BiomechanicalLandingFloorTailSec;
				HoldBiomechanicalLandingFloor(ref sustainAz, ref sustainEl, landAz, landEl);
				if (DebugPinSustainZero)
				{
					sustainAz = 0f;
					sustainEl = 0f;
				}
				_biomechanicalSustain.SetFromChart(sustainAz, sustainEl,
					susChartRef, susChartUp);
				return;
			}

			if (_biomechanicalLandingFloorRemainSec > 0f)
			{
				_biomechanicalLandingFloorRemainSec -= dt;
				HoldBiomechanicalLandingFloor(ref sustainAz, ref sustainEl, landAz, landEl);
			}







			ResolveBiomechanicalHeadPolicyEdges(
				out float bkAzDeg, out float bkElDownDeg, out float bkElUpDeg);
			float endAz = Mathf.Clamp(landAz, -bkAzDeg, bkAzDeg);
			float endEl = Mathf.Clamp(landEl, -bkElUpDeg, bkElDownDeg);






			float readAzLim = Mathf.Max(_biomechanicalSustainBackstopEffAz,
				bkAzDeg + BiomechanicalSustainBackstopMarginDeg);
			float readDownLim = Mathf.Max(_biomechanicalSustainBackstopEffDown,
				bkElDownDeg + BiomechanicalSustainBackstopMarginDeg);
			float readUpLim = Mathf.Max(_biomechanicalSustainBackstopEffUp,
				bkElUpDeg + BiomechanicalSustainBackstopMarginDeg);
			sustainAz = Mathf.Clamp(sustainAz, -readAzLim, readAzLim);
			sustainEl = Mathf.Clamp(sustainEl, -readUpLim, readDownLim);

			_biomechanicalSusEndpointAz = endAz;
			_biomechanicalSusEndpointEl = endEl;
			_biomechanicalDiagSustainPhase = 2;


			if (_biomechanicalPursuitServoLive && _biomechanicalPursuitServoUncapped) cap = float.MaxValue;

			sustainAz += BiomechanicalCapMove((endAz - sustainAz) * movementAlpha, cap);
			sustainEl += BiomechanicalCapMove((endEl - sustainEl) * movementAlpha, cap);

			if (DebugPinSustainZero)
			{
				sustainAz = 0f;
				sustainEl = 0f;
			}











			float bkAzLim = bkAzDeg + BiomechanicalSustainBackstopMarginDeg;
			float bkDownLim = bkElDownDeg + BiomechanicalSustainBackstopMarginDeg;
			float bkUpLim = bkElUpDeg + BiomechanicalSustainBackstopMarginDeg;
			_biomechanicalSustainBackstopEffAz = Mathf.Max(bkAzLim, Mathf.Min(
				_biomechanicalSustainBackstopEffAz, Mathf.Abs(sustainAz)));
			_biomechanicalSustainBackstopEffDown = Mathf.Max(bkDownLim, Mathf.Min(
				_biomechanicalSustainBackstopEffDown, sustainEl));
			_biomechanicalSustainBackstopEffUp = Mathf.Max(bkUpLim, Mathf.Min(
				_biomechanicalSustainBackstopEffUp, -sustainEl));

			const float slack = 0.05f;
			if (Mathf.Abs(sustainAz) > _biomechanicalSustainBackstopEffAz + slack
				|| sustainEl > _biomechanicalSustainBackstopEffDown + slack
				|| sustainEl < -(_biomechanicalSustainBackstopEffUp + slack))
			{
				_biomechanicalSustainBackstopHit = true;
				if (!_biomechanicalSustainBackstopWarned)
				{
					_biomechanicalSustainBackstopWarned = true;
					QueueSustainBackstopWarning(sustainAz, sustainEl);
				}
				sustainAz = Mathf.Clamp(sustainAz,
					-_biomechanicalSustainBackstopEffAz, _biomechanicalSustainBackstopEffAz);
				sustainEl = Mathf.Clamp(sustainEl,
					-_biomechanicalSustainBackstopEffUp, _biomechanicalSustainBackstopEffDown);
			}

			_biomechanicalSustain.SetFromChart(sustainAz, sustainEl,
				susChartRef, susChartUp);
		}


		private void QueueSustainBackstopWarning(float sustainAz, float sustainEl)
			=> ReportOnMainThread(() => WarnSustainBackstop(sustainAz, sustainEl));


		[MainThreadOnly]
		private void WarnSustainBackstop(float sustainAz, float sustainEl)
		{
			FaceCueMainThread.Require();
			FaceCueConsole.Warning(
				"[FCR-0030] Gaze Turn Limited on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"A turn the gaze was holding grew to " +
				FaceCueConsole.Value(sustainAz.ToString("0.0", CultureInfo.InvariantCulture) + ", " +
					sustainEl.ToString("0.0", CultureInfo.InvariantCulture) + " degrees") +
				" when it can only shrink, so FaceCue held it inside its limits and the gaze carries on. Shown " +
				"once per character. This is an internal fault. Please report code FCR-0030 to the developer " +
				"for investigation.",
				this);
		}










		private static float ResolveBiomechanicalDischargeStep(
			float endpoint, float sus, float windowedRamp, float movementAlpha)
			=> (endpoint - sus)
				* (Mathf.Abs(endpoint) < Mathf.Abs(sus) ? movementAlpha : windowedRamp);





		private void ResolveBiomechanicalComfortPitchLimits(
			float landAzDeg, out float downDeg, out float upDeg)
		{
			float shrink = 1f;
			if (_roundedRotationLimits && _strainShare.HeadYawComfortDeg > 0.0001f)
			{
				float n = Mathf.Clamp01(Mathf.Abs(landAzDeg) / _strainShare.HeadYawComfortDeg);
				shrink = Mathf.Max(BiomechanicalComfortYawShrinkFloor,
					Mathf.Sqrt(Mathf.Max(0f, 1f - n * n)));
			}
			downDeg = _biomechanicalHeadComfortPitchDownDeg * shrink;
			upDeg = _biomechanicalHeadComfortPitchUpDeg * shrink;
		}






		private float ResolveBiomechanicalStartEdgeDeg(bool sideways, float demandDeg)
		{
			if (sideways) return _biomechanicalStartThresholdYawDeg;
			return demandDeg >= 0f
				? _biomechanicalStartThresholdGoingDownDeg
				: _biomechanicalStartThresholdGoingUpDeg;
		}






		private float ResolveClassificationThresholdDeg()
			=> DebugPinClassificationThresholdDeg >= 0f
				? DebugPinClassificationThresholdDeg
				: ResolveBiomechanicalEyesOnlyOuterEdgeDeg();




		private float ResolveBiomechanicalEyesOnlyOuterEdgeDeg()
			=> Mathf.Max(_biomechanicalStartThresholdYawDeg,
				Mathf.Max(_biomechanicalStartThresholdGoingDownDeg,
					_biomechanicalStartThresholdGoingUpDeg));
















		private GazeKneeEdges ResolveBiomechanicalKneeEdges(
			float azHead, float elHead, float azTargetHead, float elTargetHead, float dt)
		{
			bool inboundAz = Mathf.Abs(azTargetHead) < Mathf.Abs(azHead);
			bool inboundEl = Mathf.Abs(elTargetHead) < Mathf.Abs(elHead);




			float wantAz = inboundAz ? 1f : 0f;
			float wantEl = inboundEl ? 1f : 0f;
			if (!_biomechanicalHandoffPrimed)
			{
				_biomechanicalHandoffBlendAz = wantAz;
				_biomechanicalHandoffBlendEl = wantEl;
				_biomechanicalHandoffPrimed = true;
			}
			else
			{
				float alpha = _biomechanicalInboundHandoffSec > 0f
					? 1f - Mathf.Exp(-dt / _biomechanicalInboundHandoffSec)
					: 1f;
				_biomechanicalHandoffBlendAz = BiomechanicalStepHandoff(
					_biomechanicalHandoffBlendAz, wantAz, alpha);
				_biomechanicalHandoffBlendEl = BiomechanicalStepHandoff(
					_biomechanicalHandoffBlendEl, wantEl, alpha);
			}

			float inEdgeAz = _biomechanicalInboundThresholdYawDeg;
			float inEdgeEl = elHead < 0f
				? _biomechanicalInboundThresholdComingDownDeg
				: _biomechanicalInboundThresholdComingUpDeg;






			float outEdgeAz = ResolveBiomechanicalStartEdgeDeg(true, azTargetHead);
			float outEdgeEl = ResolveBiomechanicalStartEdgeDeg(false, elTargetHead);

			_biomechanicalDiagInboundAz = inboundAz;
			_biomechanicalDiagInboundEl = inboundEl;

			GazeKneeEdges e;
			e.ThresholdAzDeg = Mathf.Lerp(outEdgeAz, inEdgeAz, _biomechanicalHandoffBlendAz);
			e.ThresholdElDeg = Mathf.Lerp(outEdgeEl, inEdgeEl, _biomechanicalHandoffBlendEl);
			e.SoftnessAzDeg = Mathf.Lerp(_biomechanicalKneeSoftnessDeg,
				_biomechanicalInboundKneeSoftnessDeg, _biomechanicalHandoffBlendAz);
			e.SoftnessElDeg = Mathf.Lerp(_biomechanicalKneeSoftnessDeg,
				_biomechanicalInboundKneeSoftnessDeg, _biomechanicalHandoffBlendEl);
			_biomechanicalDiagKneeEdges = e;
			return e;
		}



		private float BiomechanicalStepHandoff(float blend, float want, float alpha)
		{
			switch (_biomechanicalInboundHandoff)
			{
				case InboundHandoff.Ramped:
					return blend + (want - blend) * alpha;
				case InboundHandoff.ReleaseOnly:
					return want > blend ? want : blend + (want - blend) * alpha;
				default:
					return want;
			}
		}

		private static float BiomechanicalCapMove(float delta, float cap)
			=> delta > cap ? cap : (delta < -cap ? -cap : delta);




		private void StepBiomechanicalCouplingRay(float errAz, float errEl, float errMagDeg)
		{
			float r0Az = _biomechanicalCplR0Az, r0El = _biomechanicalCplR0El;
			float r = Mathf.Sqrt(r0Az * r0Az + r0El * r0El);
			bool grown = errMagDeg > r + BiomechanicalCouplingRegrowDeg;
			bool turned = errMagDeg > BiomechanicalCouplingTurnMinDeg
				&& (errAz * r0Az + errEl * r0El) < BiomechanicalCouplingTurnCos * errMagDeg * r;
			if (!_biomechanicalCplRayForming && (grown || turned))
				_biomechanicalCplRayForming = true;
			if (_biomechanicalCplRayForming && errMagDeg < _biomechanicalCplPrevErrDeg)
			{
				_biomechanicalCplR0Az = errAz;
				_biomechanicalCplR0El = errEl;
				_biomechanicalCplRayForming = false;
			}
		}






		private void KeepBiomechanicalEyeVertical(ref GazeDistribution d, float mhAz, float mhEl)
		{
			float limEl = mhEl >= 0f ? EffectiveEyeCommandPitchDownDeg : EffectiveEyeCommandPitchUpDeg;
			if (EffectiveEyeCommandYawDeg < 1e-3f || limEl < 1e-3f || Mathf.Abs(mhEl) > limEl) return;
			float nx = mhAz / EffectiveEyeCommandYawDeg;
			float ny = mhEl / limEl;
			if (nx * nx + ny * ny <= 1f) return;
			float room = EffectiveEyeCommandYawDeg * Mathf.Sqrt(1f - ny * ny);
			d.EyeTargetAzDeg = Mathf.Clamp(mhAz, -room, room);
			d.EyeTargetElDeg = mhEl;
		}






		private static void BiomechanicalCoupleObliqueErrors(
			float errAz, float errEl, float r0Az, float r0El,
			float dial, ref float outAz, ref float outEl)
		{
			float floorDeg = Mathf.Max(1f,
				BiomechanicalCouplingAxisFloorShare * Mathf.Sqrt(r0Az * r0Az + r0El * r0El));
			float fAz = BiomechanicalRemainingFraction(errAz, r0Az, floorDeg);
			float fEl = BiomechanicalRemainingFraction(errEl, r0El, floorDeg);
			if (fAz <= 0f && fEl <= 0f) return;
			if (fAz >= fEl)
				outEl = errEl - dial * (r0El * fAz);
			else
				outAz = errAz - dial * (r0Az * fEl);
		}

		private static float BiomechanicalRemainingFraction(float remaining, float initial, float floorDeg)
			=> Mathf.Abs(initial) < floorDeg ? 0f : Mathf.Clamp01(remaining / initial);





		private Vector3 BiomechanicalRestAimDirection(Vector3 zeroRef, Vector3 characterUp)
			=> _eyeLoweredRestEnabled
				? BuildDirectionFromAzEl(zeroRef, characterUp, 0f, _eyeLoweredRestDeg)
				: zeroRef;













		private Quaternion ApplyBiomechanicalFickTwist(
			Quaternion builtLocal, float totalAzDeg, float totalElDeg, Vector3 characterUp,
			float weight)
		{


			if (Mathf.Abs(totalAzDeg) < 0.5f || Mathf.Abs(totalElDeg) < 0.5f) return builtLocal;




			Vector3 fwd = Vector3.ProjectOnPlane(Vector3.forward, characterUp);
			if (fwd.sqrMagnitude < 1e-6f)
				fwd = Vector3.ProjectOnPlane(Vector3.right, characterUp);
			fwd.Normalize();



			Vector3 yawedPlanar = Quaternion.AngleAxis(totalAzDeg, characterUp) * fwd;
			Vector3 yawedRight = Vector3.Cross(characterUp, yawedPlanar).normalized;
			Quaternion fick = Quaternion.AngleAxis(totalElDeg, yawedRight)
				* Quaternion.AngleAxis(totalAzDeg, characterUp);



			Vector3 aimedFwd = fick * fwd;
			Quaternion swing = FacialAngle.FromTo(fwd, aimedFwd);
			Quaternion twist = Quaternion.Inverse(swing) * fick;
			FacialAngle.ToAngleAxis(twist, out float rollDeg, out Vector3 rollAxis);
			if (Mathf.Abs(rollDeg) < 1e-4f || float.IsNaN(rollDeg)) return builtLocal;
			if (Vector3.Dot(rollAxis, fwd) < 0f) rollDeg = -rollDeg;




			_biomechanicalDiagTwistAppliedRollDeg = rollDeg * weight;
			return builtLocal * Quaternion.AngleAxis(rollDeg * weight, HeadOpticalFwd);
		}







		private void ResolveBiomechanicalCervicalEnvelope(
			out float azDeg, out float elDownDeg, out float elUpDeg)
		{
			float az = _headMaxYawDeg;
			float elDown = _headMaxPitchDownDeg;
			float elUp = _headMaxPitchUpDeg;
			for (int i = 0; i < _neckBones.Length; i++)
			{
				if (!NeckBoneThere(i)) continue;
				az += _neckBones[i].MaxYawDeg;
				elDown += _neckBones[i].MaxPitchDownDeg;
				elUp += _neckBones[i].MaxPitchUpDeg;
			}
			azDeg = az;
			elDownDeg = elDown;
			elUpDeg = elUp;
		}





		private void ResetBiomechanicalPlannerState()
		{
			_biomechanicalEstimator?.Reset();
			_biomechanicalEyePlantAz?.Reset();
			_biomechanicalEyePlantEl?.Reset();
			_biomechanicalHeadPlantAz?.Reset();
			_biomechanicalHeadPlantEl?.Reset();
			_biomechanicalCommandShadowAz?.Reset();
			_biomechanicalCommandShadowEl?.Reset();
			_biomechanicalLaunchPushElapsed = 1000f;
			_biomechanicalLaunchPushDriveAz = 0f;
			_biomechanicalLaunchPushDriveEl = 0f;
			_biomechanicalLaunchPushPeakSpeed = 0f;
			_biomechanicalTwistWeight = 1f;
			_biomechanicalHeadActivationAz?.Reset();
			_biomechanicalHeadActivationEl?.Reset();
			_biomechanicalBuildUpAz = 0f;
			_biomechanicalBuildUpEl = 0f;
			_biomechanicalVcrAz?.Reset();
			_biomechanicalVcrEl?.Reset();
			_biomechanicalCcrAz?.Reset();
			_biomechanicalCcrEl?.Reset();
			_biomechanicalHeldReflexDriveAz = 0f;
			_biomechanicalHeldReflexDriveEl = 0f;
			_biomechanicalReflexClockValid = false;
			_biomechanicalIdleSteadyingLive = false;
			_biomechanicalIdleSteadyingHeadWorldDelta = Quaternion.identity;
			_biomechanicalIdleSteadyingNeckCount = 0;
			_biomechanicalAimResumePending = true;
			_biomechanicalHasPrevOnTrunk = false;
			_biomechanicalHasReflexPrevPlants = false;
			_biomechanicalHasPrevAnchor = false;
			_biomechanicalHasPrevSway = false;
			_biomechanicalHasPrevProsody = false;
			_biomechanicalHasPrevBreath = false;
			_biomechanicalModeFast = false;
			_biomechanicalShiftClassFast = false;
			_biomechanicalSaccadicTransitions = 0;
			_biomechanicalLaunchThisStep = false;
			_biomechanicalLaunchCount = 0;
			_biomechanicalLaunchCause = BiomechanicalLaunchCause.None;
			_biomechanicalLaunchToRest = false;
			_biomechanicalHasPrevModeErr = false;
			_biomechanicalTargetMotionAzDegPerSec = 0f;
			_biomechanicalTargetMotionElDegPerSec = 0f;
			_biomechanicalTargetMotionDegPerSec = 0f;
			_biomechanicalTargetMotionRawDegPerSec = 0f;
			_biomechanicalTargetMotionHistoryHead = 0;
			_biomechanicalTargetMotionHistoryDepth = 0;
			_biomechanicalTargetBelievedStill = false;
			_biomechanicalSettleConditionSec = 0f;
			_biomechanicalHoldCommitted = false;
			_biomechanicalHoldCommitTransitions = 0;
			_biomechanicalLastErrRateSignedDegPerSec = 0f;
			_biomechanicalHoldDemandLatch.Clear();
			_biomechanicalDiagReleaseDemanded = false;
			_biomechanicalNearPole = false;
			_biomechanicalReleaseLatched = false;
			_biomechanicalEyeSaturated = false;
			_biomechanicalTwistAwaitSettle = false;
			_biomechanicalGiveUpDwellElapsedSec = 0f;
			_biomechanicalFixDriftAzDeg = 0f;
			_biomechanicalFixDriftElDeg = 0f;
			_biomechanicalFixLeakAzDeg = 0f;
			_biomechanicalFixLeakElDeg = 0f;
			_biomechanicalMicrosaccadeScheduled = false;
			_biomechanicalLeakTargetVisible = false;
			_biomechanicalLastGazeErrorAzDeg = 0f;
			_biomechanicalLastGazeErrorElDeg = 0f;
			_biomechanicalSustain.Clear();
			ResetStrainShare();
			_biomechanicalLastErrRateDegPerSec = 0f;
			_biomechanicalLastErrMagDeg = 0f;
			_biomechanicalRestRegime = false;
			_biomechanicalCompletionHoldSec = 0f;
			_biomechanicalSusEndpointAz = 0f;
			_biomechanicalSusEndpointEl = 0f;
			_biomechanicalLastKneeDriveAz = 0f;
			_biomechanicalLastKneeDriveEl = 0f;
			_biomechanicalLandingFloorRemainSec = 0f;
			_biomechanicalPursuitServoLive = false;
			_biomechanicalLeanRateAzDegPerSec = 0f;
			_biomechanicalLeanRateElDegPerSec = 0f;
			_biomechanicalLeanPrevAzDeg = 0f;
			_biomechanicalLeanPrevElDeg = 0f;
			_biomechanicalOvershootShiftPrev = false;
			_biomechanicalOvershootArmed = false;
			_biomechanicalOvershootElapsedSec = -1f;
			_biomechanicalLastKneeInputAz = 0f;
			_biomechanicalLastKneeInputEl = 0f;
			_biomechanicalLastKneeInputCmdAz = 0f;
			_biomechanicalLastKneeInputCmdEl = 0f;
			_biomechanicalKneeInputTwinValid = false;


			_biomechanicalHandoffBlendAz = 0f;
			_biomechanicalHandoffBlendEl = 0f;
			_biomechanicalHandoffPrimed = false;
			_biomechanicalPoleAzLatchDeg = 0f;
			_biomechanicalCplR0Az = 0f;
			_biomechanicalCplR0El = 0f;
			_biomechanicalCplCorrAz = 0f;
			_biomechanicalCplCorrEl = 0f;
			_biomechanicalCplShiftPrev = false;
			_biomechanicalCplRayForming = false;
			_biomechanicalCplPrevErrDeg = 0f;
			_biomechanicalVorInjectedAz = 0f;
			_biomechanicalVorInjectedEl = 0f;



			ResetBiomechanicalReachState();
		}









		private bool AuditBiomechanicalStateFinite()
		{
			string field = FirstNonFiniteBiomechanicalField();
			var block = _biomechanicalInSpaceState;
			int blockRejections = block != null ? block.NonFiniteRejections : 0;
			bool blockTripped = blockRejections != _biomechanicalSeenBlockRejections;
			_biomechanicalSeenBlockRejections = blockRejections;

			if (field == null && !blockTripped)
			{
				_biomechanicalNonFiniteEpisodeOpen = false;
				return true;
			}

			if (field != null)
			{
				_biomechanicalNonFiniteRecoveries++;
				_biomechanicalLastNonFiniteField = field;
				ResetBiomechanicalPlannerState();
				ResetInSpaceStateIfLive();
				_hasInitialLookat = false;
				_smoothedEyeLookatsSeeded = false;
				_adaptiveSpeedHead = 0f;
				_adaptiveSpeedLeftEye = 0f;
				_adaptiveSpeedRightEye = 0f;
				for (int i = 0; i < _adaptiveSpeedNeck.Length; i++) _adaptiveSpeedNeck[i] = 0f;
				for (int i = 0; i < _adaptiveSpeedBody.Length; i++) _adaptiveSpeedBody[i] = 0f;
			}

			if (!_biomechanicalNonFiniteEpisodeOpen)
			{
				_biomechanicalNonFiniteEpisodeOpen = true;
				string what = field != null
					? "The gaze's " + FaceCueConsole.Value(field) + " stopped being a number, so FaceCue restarted the " +
						"gaze from the pose it last settled in."
					: "The gaze's state refused a value that is not a number, " + FaceCueConsole.Value(blockRejections) +
						" so far, and kept the last good one.";
				QueueBiomechanicalNonFiniteWarning(what);
			}
			return false;
		}


		private void QueueBiomechanicalNonFiniteWarning(string what)
			=> ReportOnMainThread(() => WarnBiomechanicalNonFinite(what));


		[MainThreadOnly]
		private void WarnBiomechanicalNonFinite(string what)
		{
			FaceCueMainThread.Require();
#if UNITY_EDITOR || UNITY_ASSERTIONS
			FaceCueConsole.Error(
#else
			FaceCueConsole.Warning(
#endif
				"[FCR-0031] Gaze Value Not a Number on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				what + " This is an internal fault. Please report code FCR-0031 to the developer for investigation.",
				this);
		}



		private string FirstNonFiniteBiomechanicalField()
		{
			if (!PlantFinite(_biomechanicalCommandShadowAz) || !PlantFinite(_biomechanicalCommandShadowEl))
				return "command shadow";
			if (!PlantFinite(_biomechanicalHeadPlantAz) || !PlantFinite(_biomechanicalHeadPlantEl))
				return "head plant";
			if (!PlantFinite(_biomechanicalEyePlantAz) || !PlantFinite(_biomechanicalEyePlantEl))
				return "eye plant";
			if (!float.IsFinite(_biomechanicalVorInjectedAz) || !float.IsFinite(_biomechanicalVorInjectedEl))
				return "vor injection";
			if (!float.IsFinite(_biomechanicalHeldReflexDriveAz) || !float.IsFinite(_biomechanicalHeldReflexDriveEl))
				return "reflex drive";
			if (!float.IsFinite(_biomechanicalCplCorrAz) || !float.IsFinite(_biomechanicalCplCorrEl))
				return "oblique coupling";
			if (!QuaternionFinite(_smoothedHeadLookat)) return "smoothed head";
			if (!QuaternionFinite(_smoothedLeftLookat) || !QuaternionFinite(_smoothedRightLookat))
				return "smoothed eyes";
			for (int i = 0; i < _smoothedNeckLookats.Length; i++)
				if (!QuaternionFinite(_smoothedNeckLookats[i])) return "smoothed neck";
			for (int i = 0; i < _smoothedBodyLookats.Length; i++)
				if (!QuaternionFinite(_smoothedBodyLookats[i])) return "smoothed body";
			return null;
		}

		private static bool PlantFinite(GazePlant plant)
			=> plant == null || (float.IsFinite(plant.AngleDeg) && float.IsFinite(plant.VelocityDegPerSec));

		private static bool QuaternionFinite(in Quaternion q)
			=> float.IsFinite(q.x) && float.IsFinite(q.y) && float.IsFinite(q.z) && float.IsFinite(q.w);
















		internal Vector2 DiagBiomechanicalGazeErrorDeg
			=> new Vector2(_reachTrueResidualAz, _reachTrueResidualEl);






		internal Vector2 DiagBiomechanicalGovernedErrorDeg
			=> new Vector2(_biomechanicalLastGazeErrorAzDeg, _biomechanicalLastGazeErrorElDeg);





		internal Vector4 DiagBiomechanicalHeadRollDecompDeg
			=> new Vector4(
				_biomechanicalDiagHeadBuiltRollDeg,
				_biomechanicalDiagHeadDesiredRollDeg,
				_biomechanicalDiagHeadSmoothedRollDeg,
				_biomechanicalDiagTwistAppliedRollDeg);





		internal Vector2 DiagBiomechanicalEyeInHeadDeg
			=> _biomechanicalEyePlantAz != null
				? new Vector2(_biomechanicalEyePlantAz.AngleDeg, _biomechanicalEyePlantEl.AngleDeg)
				: Vector2.zero;





		internal Vector2 DiagBiomechanicalHeadOnTrunkDeg
			=> _biomechanicalHeadPlantAz != null
				? new Vector2(_biomechanicalHeadPlantAz.AngleDeg, _biomechanicalHeadPlantEl.AngleDeg)
				: Vector2.zero;






		internal Vector2 DiagBiomechanicalHeldReflexDrive
			=> new Vector2(_biomechanicalHeldReflexDriveAz, _biomechanicalHeldReflexDriveEl);







		internal int DiagBiomechanicalIdleSteadyingTicks => _biomechanicalIdleSteadyingTicks;




		internal bool DiagBiomechanicalIdleSteadyingLive => _biomechanicalIdleSteadyingLive;







		internal Vector2 DiagBiomechanicalSustainDeg
		{
			get
			{
				_biomechanicalSustain.PeekChart(ResolveTrunkReferenceForward(),
					ResolveCharacterUp(), out float az, out float el);
				return new Vector2(az, el);
			}
		}





		internal void DiagBiomechanicalSustainChartBasis(out Vector3 zeroRef, out Vector3 characterUp)
		{
			zeroRef = ResolveTrunkReferenceForward();
			characterUp = ResolveCharacterUp();
		}




		internal Vector2 DiagBiomechanicalSustainDegIn(Vector3 zeroRef, Vector3 characterUp)
		{
			_biomechanicalSustain.PeekChart(zeroRef, characterUp, out float az, out float el);
			return new Vector2(az, el);
		}




		internal float DiagBiomechanicalTwistWeight => _biomechanicalTwistWeight;












		internal Vector2 DiagBiomechanicalKneeDriveDeg
			=> new Vector2(_biomechanicalLastKneeDriveAz, _biomechanicalLastKneeDriveEl);






		internal Vector2 DiagBiomechanicalSustainEndpointDeg
			=> new Vector2(_biomechanicalSusEndpointAz, _biomechanicalSusEndpointEl);


		internal bool DiagBiomechanicalEyeSaturated => _biomechanicalEyeSaturated;


		internal Vector3 DiagHeadOpticalFwd => HeadOpticalFwd;





		internal bool DiagBiomechanicalSaccadicMode => _biomechanicalModeFast;





		internal int DiagBiomechanicalSaccadicTransitions => _biomechanicalSaccadicTransitions;



		internal GazeEstimator DiagBiomechanicalEstimator => _biomechanicalEstimator;










		internal Vector3 DiagTrunkReferenceForwardNow
		{
			get
			{
				Transform trunkRef = ResolveTrunkReferenceBone();
				if (!BoneThere(trunkRef)) return Vector3.zero;
				return ReadBoneWorld(trunkRef) * TrunkReferenceOpticalFwd(trunkRef);
			}
		}


		internal bool DiagRestLatchCaptured => _restCaptured;


		internal bool DiagSmoothedEyeLookatsSeeded => _smoothedEyeLookatsSeeded;


		internal Transform DiagLeftEyeBone => _leftEyeBone;


		internal Transform DiagRightEyeBone => _rightEyeBone;


		internal Quaternion DiagLeftEyeRestLocal => _leftEyeRestLocal;


		internal Quaternion DiagRightEyeRestLocal => _rightEyeRestLocal;


		internal Quaternion DiagHeadRestLocal => _headRestLocal;
	}
}
