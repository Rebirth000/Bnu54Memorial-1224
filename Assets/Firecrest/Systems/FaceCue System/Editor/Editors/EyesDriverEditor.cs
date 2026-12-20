// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#pragma warning disable CS8524
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{






    [CustomEditor(typeof(EyesDriver))]
    [CanEditMultipleObjects]
    internal partial class EyesDriverEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.EyesDriver.";



        readonly FaceCueInspectorLiveReadout _liveReadout =
            new FaceCueInspectorLiveReadout(0f);
        readonly System.Text.StringBuilder _liveSignature = new System.Text.StringBuilder(160);


        SerializedProperty _verbose;
        SerializedProperty _mode;
        SerializedProperty _claimReleaseDebounce;
        SerializedProperty _chainDistributionMode;


        SerializedProperty _characterUpReference;
        SerializedProperty _eyesLibrary;


        SerializedProperty _leftEyeBone;
        SerializedProperty _rightEyeBone;
        SerializedProperty _eyeConvergenceMode;
        SerializedProperty _eyeGazeMode;
        SerializedProperty _eyeSmoothingMs;
        SerializedProperty _minTargetDistance;
        SerializedProperty _closeTargetReleaseMode;


        SerializedProperty _headSmoothingMs;
        SerializedProperty _headMaxYawDeg;
        SerializedProperty _headMaxPitchDownDeg;
        SerializedProperty _headMaxPitchUpDeg;
        SerializedProperty _headClampGravityBias;
        SerializedProperty _neckClampGravityBias;
        SerializedProperty _bodyClampGravityBias;
        SerializedProperty _headClampGravityReference;
        SerializedProperty _neckClampGravityReference;
        SerializedProperty _bodyClampGravityReference;


        SerializedProperty _autoSetupNeckCount;
        SerializedProperty _autoSetupChestCount;
        SerializedProperty _autoSetupWaistCount;
        SerializedProperty _autoSetupCervicalYawDeg;
        SerializedProperty _autoSetupCervicalPitchDownDeg;
        SerializedProperty _autoSetupCervicalPitchUpDeg;
        SerializedProperty _autoSetupChainPreset;
        SerializedProperty _restPoseSource;
        SerializedProperty _eyeballBendTolerance;


        SerializedProperty _neckBones;
        SerializedProperty _neckSmoothingMs;
        SerializedProperty _neckBonesBetween;


        SerializedProperty _bodyBones;
        SerializedProperty _bodySmoothingMs;
        SerializedProperty _bodyBonesBetween;


        SerializedProperty _eyeBonesBetween;


        SerializedProperty _outputConditioningEnabled;
        SerializedProperty _cascadeZoneMode;
        SerializedProperty _cascadeUniformSmoothingMs;
        SerializedProperty _cascadeEyeSmoothingMs;
        SerializedProperty _cascadeHeadSmoothingMs;
        SerializedProperty _cascadeNeckSmoothingMs;
        SerializedProperty _cascadeBodySmoothingMs;
        SerializedProperty _biomechanicalStartThresholdYawDeg;
        SerializedProperty _biomechanicalStartThresholdGoingDownDeg;
        SerializedProperty _biomechanicalStartThresholdGoingUpDeg;
        SerializedProperty _biomechanicalRecruitmentGain;
        SerializedProperty _biomechanicalKneeSoftnessDeg;
        SerializedProperty _biomechanicalInboundThresholdYawDeg;
        SerializedProperty _biomechanicalInboundThresholdComingDownDeg;
        SerializedProperty _biomechanicalInboundThresholdComingUpDeg;
        SerializedProperty _biomechanicalInboundKneeSoftnessDeg;
        SerializedProperty _biomechanicalInboundHandoff;
        SerializedProperty _biomechanicalInboundHandoffSec;
        SerializedProperty _biomechanicalEstimateFidelity;
        SerializedProperty _biomechanicalEstimateBreakDegPerSec;
        SerializedProperty _biomechanicalVerticalTrackingRatio;
        SerializedProperty _biomechanicalHeadInertia;
        SerializedProperty _biomechanicalHeadDamping;
        SerializedProperty _biomechanicalHeadStiffness;
        SerializedProperty _biomechanicalCommandDampingSec;
        SerializedProperty _biomechanicalLandingFloor;
        SerializedProperty _biomechanicalLandingOvershoot;
        SerializedProperty _biomechanicalLandingOvershootSec;
        SerializedProperty _biomechanicalLaunchPushGain;
        SerializedProperty _paceRelaxation;
        SerializedProperty _paceRelaxationApplied;
        SerializedProperty _lookBalance;
        SerializedProperty _lookBalanceTiring;
        SerializedProperty _lookBalanceApplied;
        SerializedProperty _biomechanicalLaunchPushCrossings;
        SerializedProperty _biomechanicalLaunchPushLateJumps;
        SerializedProperty _biomechanicalLaunchPushLateShare;
        SerializedProperty _biomechanicalLaunchFromSettled;
        SerializedProperty _biomechanicalLaunchOnMidLookJump;
        SerializedProperty _biomechanicalLaunchOnSelfMotion;
        SerializedProperty _biomechanicalLaunchOnGrowingCatchUp;
        SerializedProperty _biomechanicalEyeTau1Ms;
        SerializedProperty _biomechanicalEyeTau2Ms;
        SerializedProperty _biomechanicalHeadComfortPitchDownDeg;
        SerializedProperty _biomechanicalHeadComfortYawDeg;
        SerializedProperty _strainSettling;
        SerializedProperty _strainSettleDelaySec;
        SerializedProperty _strainSettleTimeSec;
        SerializedProperty _strainComfortOn;
        SerializedProperty _strainComfortTimeSec;
        SerializedProperty _strainHeadFinishSec;
        SerializedProperty _strainHeadEarlyShare;
        SerializedProperty _strainPeripheryCurve;
        SerializedProperty _strainWearsAbove;
        SerializedProperty _strainWearFloorSec;
        SerializedProperty _strainGazeLandedDeg;
        SerializedProperty[] _strainTables;
        SerializedProperty _roundedRotationLimits;
        SerializedProperty _biomechanicalHeadComfortPitchUpDeg;
        SerializedProperty _biomechanicalRetreatDownSec;
        SerializedProperty _biomechanicalRetreatUpSec;
        SerializedProperty _biomechanicalRetreatSideSec;
        SerializedProperty _biomechanicalPosture;
        SerializedProperty _biomechanicalObliqueCoupling;
        SerializedProperty _biomechanicalTwistScale;
        SerializedProperty _headChainShareYaw;
        SerializedProperty _headChainShareRoll;
        SerializedProperty _headChainSharePitchDown;
        SerializedProperty _headChainSharePitchUp;
        SerializedProperty _biomechanicalChainOverflow;
        SerializedProperty _biomechanicalVcrCcrBalance;
        SerializedProperty _biomechanicalVcrGain;
        SerializedProperty _biomechanicalCcrGain;
        SerializedProperty _biomechanicalVorGain;
        SerializedProperty _biomechanicalExpectedMotionBlend;
        SerializedProperty _biomechanicalIdleSteadyingEnabled;
        SerializedProperty _biomechanicalIdleSteadying;
        SerializedProperty _biomechanicalModeThresholdDeg;
        SerializedProperty _biomechanicalSlowTrimTauSec;
        SerializedProperty _biomechanicalGiveUpPersistenceSec;
        SerializedProperty _biomechanicalTargetMotionNoticeDelaySec;
        SerializedProperty _biomechanicalTargetMotionMinRangeM;
        SerializedProperty _biomechanicalTargetMotionFidelityScalingEnabled;
        SerializedProperty _biomechanicalTargetStillDegPerSec;
        SerializedProperty _biomechanicalTargetMovingDegPerSec;
        SerializedProperty _biomechanicalGapClosingDegPerSec;
        SerializedProperty _biomechanicalSettleDwellSec;
        SerializedProperty _biomechanicalSettleMemory;
        SerializedProperty _biomechanicalReleaseDownDegPerSec;
        SerializedProperty _biomechanicalReleaseUpDegPerSec;
        SerializedProperty _biomechanicalReleaseOffAxisScale;
        SerializedProperty _biomechanicalReleaseExitScale;
        SerializedProperty _biomechanicalLeakTauSec;
        SerializedProperty _rateLimitEnabled;
        SerializedProperty _eyeRateCapDegPerSec;
        SerializedProperty _headRateCapDegPerSec;
        SerializedProperty _neckRateCapDegPerSec;
        SerializedProperty _engineSwitchGlideSec;
        SerializedProperty _engineSwitchEyeSpeedDegPerSec;
        SerializedProperty _engineSwitchEyeEaseSec;
        SerializedProperty _engineSwitchChainEaseSec;
        SerializedProperty _bodyRateCapDegPerSec;
        SerializedProperty _smootherMode;
        SerializedProperty _adaptiveMinCutoffHz;
        SerializedProperty _adaptiveBeta;


        SerializedProperty _clampDecomposition;


        SerializedProperty _idleLevelingMode;
        SerializedProperty _cascadeTrackingRightingEnabled;
        SerializedProperty _rightingColumnGain;
        SerializedProperty _rightingEaseMs;
        SerializedProperty _rightingSmoothingEnabled;
        SerializedProperty _rightingSmoothingMs;
        SerializedProperty _rightingGazeUpBiasDeg;
        SerializedProperty _rightingIntendedPostureEnabled;
        SerializedProperty _rightingGravityLevel01;


        SerializedProperty _eyePeakSpeedDegPerSec;
        SerializedProperty _eyePostResolveStrategy;


        SerializedProperty _returnDwellMs;
        SerializedProperty _gazeEngageEaseMs;
        SerializedProperty _gazeReleaseEaseMs;

        SerializedProperty _scanningSaccadesEnabled;
        SerializedProperty _microsaccadesEnabled;
        SerializedProperty _microsaccadeMagnitudeDeg;
        SerializedProperty _microsaccadeMeanIntervalSec;
        SerializedProperty _ocularDriftEnabled;
        SerializedProperty _driftAmplitudeDeg;
        SerializedProperty _driftReturnSec;
        SerializedProperty _scanningSaccadeProp;
        SerializedProperty _talkingSaccadeProp;
        SerializedProperty _listeningSaccadeProp;
        SerializedProperty _saccadeVerticalBias;
        SerializedProperty _saccadeMinIntervalSec;
        SerializedProperty _saccadeSuppressDuringShift;
        SerializedProperty _shiftVelocityThresholdDegPerSec;
        SerializedProperty _speechMode;
        SerializedProperty _prosodyAttenuatorEnabled;
        SerializedProperty _prosodyAttenuatorFloorDegPerSec;
        SerializedProperty _prosodyAttenuatorCeilDegPerSec;
        SerializedProperty _prosodyAttenuatorMinScale;
        SerializedProperty _prosodyAttenuatorSmoothingMs;


        SerializedProperty _idleHeadSwayEnabled;
        SerializedProperty _swayNoiseChannelEnabled;
        SerializedProperty _swayPosturalShiftEnabled;
        SerializedProperty _swayPosturalSmoothMs;
        SerializedProperty _swayCrossAxisCoupling;
        SerializedProperty _swayPitchSigmaDeg;
        SerializedProperty _swayYawSigmaDeg;
        SerializedProperty _swayRollSigmaDeg;
        SerializedProperty _swayPitchFreqHz;
        SerializedProperty _swayYawFreqHz;
        SerializedProperty _swayRollFreqHz;
        SerializedProperty _swayPitchDamping;
        SerializedProperty _swayYawDamping;
        SerializedProperty _swayRollDamping;
        SerializedProperty _swayCorrPitchYaw;
        SerializedProperty _swayCorrPitchRoll;
        SerializedProperty _swayCorrYawRoll;
        SerializedProperty _swayTalkerActivityGain;
        SerializedProperty _swayIdleActivityGain;
        SerializedProperty _swayListenerActivityGate;
        SerializedProperty _swayTrackingActivityGain;
        SerializedProperty _swayModeTransitionMs;
        SerializedProperty _swayPosturalShiftRateHz;
        SerializedProperty _swayPosturalShiftAmplitudeRangeDeg;
        SerializedProperty _swayPosturalShiftYawBias;
        SerializedProperty _swayPosturalShiftRampMs;
        SerializedProperty _swayPosturalShiftRampCurve;
        SerializedProperty _swayRecenteringTauSec;
        SerializedProperty _swaySuspendOnGazeShift;
        SerializedProperty _swayGazeShiftSuspendMs;
        SerializedProperty _swayGazeShiftSuspensionMs;
        SerializedProperty _swaySuspendReleaseFactor;
        SerializedProperty _swayDistributesAcrossCervicalChain;
        SerializedProperty _cascadeEyeEffort;
        SerializedProperty _cascadeCervicalEffort;
        SerializedProperty _cascadeChestEffort;
        SerializedProperty _cascadeAbdomenEffort;
        SerializedProperty _cascadePredictHeadMotion;
        SerializedProperty _trunkYawChestShare;
        SerializedProperty _trunkPitchChestShare;
        SerializedProperty _biomechanicalComfortPolicy;
        SerializedProperty _biomechanicalRequestBodyTurn;
        SerializedProperty _biomechanicalReorientDeficitIncludesMargin;
        SerializedProperty _biomechanicalMidLookJumpReacts;
        SerializedProperty _biomechanicalSelfMotionReacts;
        SerializedProperty _animatorMotionIsDeliberate;
        SerializedProperty _unreportedBodyMotionDeliberate;
        SerializedProperty _trunkComfortLeanUpDeg;
        SerializedProperty _trunkComfortLeanDownDeg;
        SerializedProperty _trunkComfortSideDeg;
        SerializedProperty _trunkParticipatesAtSettle;
        SerializedProperty _trunkSettleEaseSec;
        SerializedProperty _trunkReturnEaseSec;
        SerializedProperty _trunkSwapConduct;
        SerializedProperty _trunkGiveUpConduct;
        SerializedProperty _trunkLingerSec;
        SerializedProperty _biomechanicalCommittedMoveSnaps;
        SerializedProperty _biomechanicalSelfMotionReactionDelaySec;
        SerializedProperty _biomechanicalSuspendHeadHold;
        SerializedProperty _biomechanicalOutOfReachConduct;
        SerializedProperty _biomechanicalPeripheralVisionUpDeg;
        SerializedProperty _biomechanicalPeripheralVisionDownDeg;
        SerializedProperty _biomechanicalPeripheralVisionHorizontalDeg;
        SerializedProperty _biomechanicalSelfMotionConduct;
        SerializedProperty _biomechanicalDerivedVisibilityEnabled;
        SerializedProperty _biomechanicalPerceptionBasis;
        ListeningGestureRows _listeningGestureRows;
        SerializedProperty _thinkingLookAwaysEnabled;
        LookAwayShapeRows _thinkingLookAwayShapeRows;
        SerializedProperty _suspendPosturalShiftsUnderStrain;
        SerializedProperty _posturalShiftStrainResidual;
        SerializedProperty _dampenIdleNoiseUnderStrain;
        SerializedProperty _idleNoiseStrainResidual;


        SerializedProperty _gazeInOutConvention;
        SerializedProperty _invertGazePitch;
        SerializedProperty _gazePitchYOffset;
        SerializedProperty _gazeShapeRangeSource;
        SerializedProperty _gazeShapePitchUpTrimDeg;
        SerializedProperty _gazeShapePitchDownTrimDeg;
        SerializedProperty _gazeShapePitchUpDeg;
        SerializedProperty _gazeShapePitchDownDeg;
        SerializedProperty _gazeIncludesHeadRotation;
        SerializedProperty _shapeMixMode;


        SerializedProperty _lidLagEnabled;
        SerializedProperty _lidFollowSaccades;
        SerializedProperty _lidLagZetaUp;
        SerializedProperty _lidLagZetaDown;
        SerializedProperty _lidLagOmegaUp;
        SerializedProperty _lidLagOmegaDown;


        SerializedProperty _pupilEnabled;
        SerializedProperty _pupilArousalResponseEnabled;
        SerializedProperty _pupilArousalGain;
        SerializedProperty _pupilArousalOnsetSeconds;
        SerializedProperty _pupilArousalReleaseSeconds;
        SerializedProperty _pupilCognitiveResponseEnabled;
        SerializedProperty _pupilCognitiveGain;
        SerializedProperty _pupilCognitiveOnsetSeconds;
        SerializedProperty _pupilCognitiveReleaseSeconds;
        SerializedProperty _pupilUnrestEnabled;
        SerializedProperty _pupilUnrestAmplitude;
        SerializedProperty _pupilUnrestCharacter;
        SerializedProperty _pupilLightResponseEnabled;
        SerializedProperty _pupilLightAdaptationSeconds;
        SerializedProperty _pupilDarkAdaptationSeconds;
        SerializedProperty _pupilLightDilationAtMoonlight;
        SerializedProperty _pupilLightConstrictionAtDirectSun;
        SerializedProperty _pupilLightFlinchStrength;
        SerializedProperty _pupilLightFlinchSeconds;
        SerializedProperty _pupilLightNarrowSeconds;
        SerializedProperty _pupilLightWidenSeconds;
        SerializedProperty _lightSensingOffset;
        SerializedProperty _pupilLightReflexThreshold;
        SerializedProperty _pupilLightGlareThreshold;
        SerializedProperty _pupilLightGlareGain;
        SerializedProperty _pupilLightSquintGain;
        SerializedProperty _pupilLightSquintSustain;
        SerializedProperty _pupilLightSquintTrailSeconds;


        SerializedProperty _leanBackEnabled;
        SerializedProperty _leanBackKeptDistanceM;
        SerializedProperty _leanBackOuterBandM;
        SerializedProperty _leanBackOuterTempoSec;
        SerializedProperty _leanBackCloseZoneM;
        SerializedProperty _leanBackCloseZoneBand;
        SerializedProperty _leanBackLeaderEase;
        SerializedProperty _leanBackSoftCapKnee01;
        SerializedProperty _leanBackReleaseMarginM;
        SerializedProperty _leanBackConeDeg;
        SerializedProperty _leanBackMagnitudeDeg;
        SerializedProperty _leanBackHeadRetraction01;
        SerializedProperty _leanBackRetractionShape;
        SerializedProperty _leanBackHeadLowerDeg;
        SerializedProperty _leanBackOnsetSec;
        SerializedProperty _leanBackReleaseSec;
        SerializedProperty _leanBackMotion;
        SerializedProperty _leanBackRetreatOvershootPct;
        SerializedProperty _leanBackReturnOvershootPct;
        SerializedProperty _leanBackSoftLimitKnee01;
        SerializedProperty _leanBackConeReleaseMarginDeg;
        SerializedProperty _leanBackStandDownDeg;
        SerializedProperty _leanBackDirectionRefreshDeg;
        SerializedProperty _leanBackShoulderLeadMinDeg;
        SerializedProperty _leanBackShoulderLeadMaxDeg;
        SerializedProperty _leanBackNearShoulderBias01;
        SerializedProperty _leanBackWanderPct;
        SerializedProperty _leanBackWanderHz;
        SerializedProperty _trunkStagger;
        SerializedProperty _trunkStaggerSpacing;
        SerializedProperty _trunkBackwardSlowdown;
        SerializedProperty _trunkBackSupported;
        SerializedProperty _trunkSeatedFixedTurnScale;
        SerializedProperty _rightingComfortEaseDeg;
        SerializedProperty _leanBackReflexSpeedUp;
        SerializedProperty _leanBackRetreatSec;
        SerializedProperty _leanBackReturnSec;
        SerializedProperty _leanBackHunchDeg;
        SerializedProperty _trunkHandBackSpeedUp;
        SerializedProperty _proximityWinsTheAxis;
        SerializedProperty _proximityAxes;
        SerializedProperty _proximityOwnsWholeAxis;
        SerializedProperty _loomingBlinkEnabled;
        SerializedProperty _loomingBlinkWarningSec;
        SerializedProperty _loomingBlinkMinSpeedMps;


        SerializedProperty _squintEnabled;
        SerializedProperty _vergenceBaselineGain;
        SerializedProperty _squintNearDistanceM;
        SerializedProperty _squintOnsetMs;
        SerializedProperty _squintReleaseMs;
        SerializedProperty _strainDrivenGain;


        SerializedProperty _yawDeadbandDeg;
        SerializedProperty _yawSaturationDeg;
        SerializedProperty _yawCurveOverride;


        SerializedProperty _eyesRigMap;
        SerializedProperty _rendererGroupSelection;
        SerializedProperty _activeRendererGroupIds;
        SerializedProperty _gazeDecompositionEnabled;
        SerializedProperty _verticalGazeShapesEnabled;
        SerializedProperty _horizontalGazeShapesEnabled;
        SerializedProperty _blinkFiringEnabled;
        SerializedProperty _blinkIntervalTypicalSec;
        SerializedProperty _blinkIntervalUnevenness;
        SerializedProperty _blinkDurationMs;
        SerializedProperty _blinkVariation;
        SerializedProperty _blinkRestingDrift;
        SerializedProperty _blinkSpeakingRateScale;
        SerializedProperty _blinkCognitiveResponseEnabled;
        SerializedProperty _blinkCognitiveRateScale;
        SerializedProperty _blinkArousalRateResponseEnabled;
        SerializedProperty _blinkArousalRateScale;
        SerializedProperty _blinkArousalAmplitudeResponseEnabled;
        SerializedProperty _blinkOnGazeShift;
        SerializedProperty _gazeShiftBlinkChance;
        SerializedProperty _gazeShiftBlinkProbabilityCurve;
        SerializedProperty _gazeShiftBlinkAmplitudeCurve;


        SerializedProperty _engagementDecayMs;


        SerializedProperty _lidsRegionProfile;
        SerializedProperty _squintRegionProfile;
        SerializedProperty _pupilRegionProfile;
        SerializedProperty _browRegionProfile;


        SerializedProperty _gizmoShowLabels;
        SerializedProperty _gizmoShowNeckBones;
        SerializedProperty _gizmoShowBodyBones;
        SerializedProperty _gizmoUnifiedEyeCone;
        SerializedProperty _gizmoShowLightSensing;
        SerializedProperty _gizmoShowActualAimLines;
        SerializedProperty _gizmoShowDesiredAimLines;
        SerializedProperty _gizmoShowBeforeJitterEyeLine;
        SerializedProperty _gizmoLengthScale;
        SerializedProperty _gizmoColorActive;
        SerializedProperty _gizmoColorCascade;
        SerializedProperty _gizmoColorIdle;
        SerializedProperty _gizmoColorTarget;
        SerializedProperty _gizmoColorBodyFwd;




        ThemedReorderableList _neckBonesList;
        ThemedReorderableList _bodyBonesList;




        SerializedObject _brainSO;
        SerializedProperty _brainHeadBone;

        void OnEnable()
        {
            _verbose                  = serializedObject.FindProperty("_verbose");
            _mode                     = serializedObject.FindProperty("_mode");
            _claimReleaseDebounce     = serializedObject.FindProperty("_claimReleaseDebounceSeconds");
            _chainDistributionMode    = serializedObject.FindProperty("_chainDistributionMode");

            _characterUpReference     = serializedObject.FindProperty("_characterUpReference");
            _eyesLibrary              = serializedObject.FindProperty("_eyesLibrary");

            _leftEyeBone              = serializedObject.FindProperty("_leftEyeBone");
            _rightEyeBone             = serializedObject.FindProperty("_rightEyeBone");
            _eyeConvergenceMode       = serializedObject.FindProperty("_eyeConvergenceMode");
            _eyeGazeMode              = serializedObject.FindProperty("_eyeGazeMode");
            _eyeSmoothingMs           = serializedObject.FindProperty("_eyeSmoothingMs");
            _minTargetDistance        = serializedObject.FindProperty("_minTargetDistance");
            _closeTargetReleaseMode   = serializedObject.FindProperty("_closeTargetReleaseMode");

            _headSmoothingMs          = serializedObject.FindProperty("_headSmoothingMs");
            _headMaxYawDeg            = serializedObject.FindProperty("_headMaxYawDeg");
            _headMaxPitchDownDeg      = serializedObject.FindProperty("_headMaxPitchDownDeg");
            _headMaxPitchUpDeg        = serializedObject.FindProperty("_headMaxPitchUpDeg");
            _headClampGravityBias      = serializedObject.FindProperty("_headClampGravityBias");
            _neckClampGravityBias      = serializedObject.FindProperty("_neckClampGravityBias");
            _bodyClampGravityBias      = serializedObject.FindProperty("_bodyClampGravityBias");
            _headClampGravityReference = serializedObject.FindProperty("_headClampGravityReference");
            _neckClampGravityReference = serializedObject.FindProperty("_neckClampGravityReference");
            _bodyClampGravityReference = serializedObject.FindProperty("_bodyClampGravityReference");

            _autoSetupNeckCount       = serializedObject.FindProperty("_autoSetupNeckCount");
            _autoSetupChestCount      = serializedObject.FindProperty("_autoSetupChestCount");
            _autoSetupWaistCount      = serializedObject.FindProperty("_autoSetupWaistCount");
            _autoSetupCervicalYawDeg       = serializedObject.FindProperty("_autoSetupCervicalYawDeg");
            _autoSetupCervicalPitchDownDeg = serializedObject.FindProperty("_autoSetupCervicalPitchDownDeg");
            _autoSetupCervicalPitchUpDeg   = serializedObject.FindProperty("_autoSetupCervicalPitchUpDeg");
            _autoSetupChainPreset     = serializedObject.FindProperty("_autoSetupChainPreset");
            _restPoseSource           = serializedObject.FindProperty("_restPoseSource");
            _eyeballBendTolerance     = serializedObject.FindProperty("_eyeballBendToleranceMm");

            _neckBones                = serializedObject.FindProperty("_neckBones");
            _neckSmoothingMs          = serializedObject.FindProperty("_neckSmoothingMs");
            _neckBonesBetween         = serializedObject.FindProperty("_neckBonesBetween");

            _bodyBones                = serializedObject.FindProperty("_bodyBones");
            _bodySmoothingMs          = serializedObject.FindProperty("_bodySmoothingMs");
            _bodyBonesBetween         = serializedObject.FindProperty("_bodyBonesBetween");

            _eyeBonesBetween          = serializedObject.FindProperty("_eyeBonesBetween");

            _outputConditioningEnabled   = serializedObject.FindProperty("_outputConditioningEnabled");
            _cascadeZoneMode             = serializedObject.FindProperty("_cascadeZoneMode");
            _cascadeUniformSmoothingMs   = serializedObject.FindProperty("_cascadeUniformSmoothingMs");
            _cascadeEyeSmoothingMs       = serializedObject.FindProperty("_cascadeEyeSmoothingMs");
            _cascadeHeadSmoothingMs      = serializedObject.FindProperty("_cascadeHeadSmoothingMs");
            _cascadeNeckSmoothingMs      = serializedObject.FindProperty("_cascadeNeckSmoothingMs");
            _cascadeBodySmoothingMs      = serializedObject.FindProperty("_cascadeBodySmoothingMs");
            _biomechanicalStartThresholdYawDeg  = serializedObject.FindProperty("_biomechanicalStartThresholdYawDeg");
            _biomechanicalStartThresholdGoingDownDeg = serializedObject.FindProperty("_biomechanicalStartThresholdGoingDownDeg");
            _biomechanicalStartThresholdGoingUpDeg   = serializedObject.FindProperty("_biomechanicalStartThresholdGoingUpDeg");
            _biomechanicalRecruitmentGain         = serializedObject.FindProperty("_biomechanicalRecruitmentGain");
            _biomechanicalKneeSoftnessDeg         = serializedObject.FindProperty("_biomechanicalKneeSoftnessDeg");
            _biomechanicalInboundThresholdYawDeg   = serializedObject.FindProperty("_biomechanicalInboundThresholdYawDeg");
            _biomechanicalInboundThresholdComingDownDeg = serializedObject.FindProperty("_biomechanicalInboundThresholdComingDownDeg");
            _biomechanicalInboundThresholdComingUpDeg   = serializedObject.FindProperty("_biomechanicalInboundThresholdComingUpDeg");
            _biomechanicalInboundKneeSoftnessDeg        = serializedObject.FindProperty("_biomechanicalInboundKneeSoftnessDeg");
            _biomechanicalInboundHandoff                = serializedObject.FindProperty("_biomechanicalInboundHandoff");
            _biomechanicalInboundHandoffSec             = serializedObject.FindProperty("_biomechanicalInboundHandoffSec");
            _biomechanicalEstimateFidelity        = serializedObject.FindProperty("_biomechanicalEstimateFidelity");
            _biomechanicalEstimateBreakDegPerSec  = serializedObject.FindProperty("_biomechanicalEstimateBreakDegPerSec");
            _biomechanicalVerticalTrackingRatio   = serializedObject.FindProperty("_biomechanicalVerticalTrackingRatio");
            _biomechanicalHeadInertia             = serializedObject.FindProperty("_biomechanicalHeadInertia");
            _biomechanicalHeadDamping             = serializedObject.FindProperty("_biomechanicalHeadDamping");
            _biomechanicalHeadStiffness           = serializedObject.FindProperty("_biomechanicalHeadStiffness");
            _biomechanicalCommandDampingSec       = serializedObject.FindProperty("_biomechanicalCommandDampingSec");
            _biomechanicalLandingFloor            = serializedObject.FindProperty("_biomechanicalLandingFloor");
            _biomechanicalLandingOvershoot        = serializedObject.FindProperty("_biomechanicalLandingOvershoot");
            _biomechanicalLandingOvershootSec     = serializedObject.FindProperty("_biomechanicalLandingOvershootSec");
            _biomechanicalLaunchPushGain          = serializedObject.FindProperty("_biomechanicalLaunchPushGain");
            _paceRelaxation                       = serializedObject.FindProperty("_paceRelaxation");
            _paceRelaxationApplied                = serializedObject.FindProperty("_paceRelaxationApplied");
            _lookBalance                          = serializedObject.FindProperty("_lookBalance");
            _lookBalanceTiring                    = serializedObject.FindProperty("_lookBalanceTiring");
            _lookBalanceApplied                   = serializedObject.FindProperty("_lookBalanceApplied");
            _biomechanicalLaunchPushCrossings     = serializedObject.FindProperty("_biomechanicalLaunchPushCrossings");
            _biomechanicalLaunchPushLateJumps     = serializedObject.FindProperty("_biomechanicalLaunchPushLateJumps");
            _biomechanicalLaunchPushLateShare     = serializedObject.FindProperty("_biomechanicalLaunchPushLateShare");
            _biomechanicalLaunchFromSettled       = serializedObject.FindProperty("_biomechanicalLaunchFromSettled");
            _biomechanicalLaunchOnMidLookJump     = serializedObject.FindProperty("_biomechanicalLaunchOnMidLookJump");
            _biomechanicalLaunchOnSelfMotion      = serializedObject.FindProperty("_biomechanicalLaunchOnSelfMotion");
            _biomechanicalLaunchOnGrowingCatchUp  = serializedObject.FindProperty("_biomechanicalLaunchOnGrowingCatchUp");
            _biomechanicalEyeTau1Ms               = serializedObject.FindProperty("_biomechanicalEyeTau1Ms");
            _biomechanicalEyeTau2Ms               = serializedObject.FindProperty("_biomechanicalEyeTau2Ms");
            _biomechanicalHeadComfortPitchDownDeg = serializedObject.FindProperty("_biomechanicalHeadComfortPitchDownDeg");
            SerializedProperty strainShare        = serializedObject.FindProperty("_strainShare");
            _biomechanicalHeadComfortYawDeg       = strainShare.FindPropertyRelative("HeadYawComfortDeg");
            _strainSettling                       = strainShare.FindPropertyRelative("Settling");
            _strainSettleDelaySec                 = strainShare.FindPropertyRelative("SettleDelaySec");
            _strainSettleTimeSec                  = strainShare.FindPropertyRelative("SettleTimeSec");
            _strainComfortOn                      = strainShare.FindPropertyRelative("ComfortOn");
            _strainComfortTimeSec                 = strainShare.FindPropertyRelative("ComfortTimeSec");
            _strainHeadFinishSec                  = strainShare.FindPropertyRelative("HeadFinishSec");
            _strainHeadEarlyShare                 = strainShare.FindPropertyRelative("HeadEarlyShare");
            _strainPeripheryCurve                 = strainShare.FindPropertyRelative("PeripheryCurve");
            _strainWearsAbove                     = strainShare.FindPropertyRelative("WearsAbove");
            _strainWearFloorSec                   = strainShare.FindPropertyRelative("WearFloorSec");
            _strainGazeLandedDeg                  = strainShare.FindPropertyRelative("GazeLandedDeg");
            _strainTables = new[]
            {
                strainShare.FindPropertyRelative("Movement"),
                strainShare.FindPropertyRelative("Settle"),
                strainShare.FindPropertyRelative("Comfort"),
            };
            _roundedRotationLimits                = serializedObject.FindProperty("_roundedRotationLimits");
            _biomechanicalHeadComfortPitchUpDeg   = serializedObject.FindProperty("_biomechanicalHeadComfortPitchUpDeg");
            _biomechanicalRetreatDownSec          = serializedObject.FindProperty("_biomechanicalRetreatDownSec");
            _biomechanicalRetreatUpSec            = serializedObject.FindProperty("_biomechanicalRetreatUpSec");
            _biomechanicalRetreatSideSec          = serializedObject.FindProperty("_biomechanicalRetreatSideSec");
            _biomechanicalPosture                 = serializedObject.FindProperty("_biomechanicalPosture");
            _biomechanicalObliqueCoupling         = serializedObject.FindProperty("_biomechanicalObliqueCoupling");
            _biomechanicalTwistScale              = serializedObject.FindProperty("_biomechanicalTwistScale");
            _headChainShareYaw          = serializedObject.FindProperty("_headChainShareYaw");
            _headChainShareRoll         = serializedObject.FindProperty("_headChainShareRoll");
            _headChainSharePitchDown = serializedObject.FindProperty("_headChainSharePitchDown");
            _headChainSharePitchUp   = serializedObject.FindProperty("_headChainSharePitchUp");
            _biomechanicalChainOverflow           = serializedObject.FindProperty("_biomechanicalChainOverflow");
            _biomechanicalVcrCcrBalance           = serializedObject.FindProperty("_biomechanicalVcrCcrBalance");
            _biomechanicalVcrGain                 = serializedObject.FindProperty("_biomechanicalVcrGain");
            _biomechanicalCcrGain                 = serializedObject.FindProperty("_biomechanicalCcrGain");
            _biomechanicalVorGain                 = serializedObject.FindProperty("_biomechanicalVorGain");
            _biomechanicalExpectedMotionBlend     = serializedObject.FindProperty("_biomechanicalExpectedMotionBlend");
            _biomechanicalIdleSteadyingEnabled    = serializedObject.FindProperty("_biomechanicalIdleSteadyingEnabled");
            _biomechanicalIdleSteadying           = serializedObject.FindProperty("_biomechanicalIdleSteadying");
            _biomechanicalModeThresholdDeg        = serializedObject.FindProperty("_biomechanicalModeThresholdDeg");
            _biomechanicalSlowTrimTauSec          = serializedObject.FindProperty("_biomechanicalSlowTrimTauSec");
            _biomechanicalGiveUpPersistenceSec    = serializedObject.FindProperty("_biomechanicalGiveUpPersistenceSec");
            _biomechanicalTargetMotionNoticeDelaySec = serializedObject.FindProperty("_biomechanicalTargetMotionNoticeDelaySec");
            _biomechanicalTargetMotionMinRangeM      = serializedObject.FindProperty("_biomechanicalTargetMotionMinRangeM");
            _biomechanicalTargetMotionFidelityScalingEnabled = serializedObject.FindProperty("_biomechanicalTargetMotionFidelityScalingEnabled");
            _biomechanicalTargetStillDegPerSec  = serializedObject.FindProperty("_biomechanicalTargetStillDegPerSec");
            _biomechanicalTargetMovingDegPerSec = serializedObject.FindProperty("_biomechanicalTargetMovingDegPerSec");
            _biomechanicalGapClosingDegPerSec   = serializedObject.FindProperty("_biomechanicalGapClosingDegPerSec");
            _biomechanicalSettleDwellSec        = serializedObject.FindProperty("_biomechanicalSettleDwellSec");
            _biomechanicalSettleMemory          = serializedObject.FindProperty("_biomechanicalSettleMemory");
            _biomechanicalReleaseDownDegPerSec  = serializedObject.FindProperty("_biomechanicalReleaseDownDegPerSec");
            _biomechanicalReleaseUpDegPerSec    = serializedObject.FindProperty("_biomechanicalReleaseUpDegPerSec");
            _biomechanicalReleaseOffAxisScale   = serializedObject.FindProperty("_biomechanicalReleaseOffAxisScale");
            _biomechanicalReleaseExitScale      = serializedObject.FindProperty("_biomechanicalReleaseExitScale");
            _biomechanicalLeakTauSec              = serializedObject.FindProperty("_biomechanicalLeakTauSec");
            _rateLimitEnabled            = serializedObject.FindProperty("_rateLimitEnabled");
            _eyeRateCapDegPerSec         = serializedObject.FindProperty("_eyeRateCapDegPerSec");
            _headRateCapDegPerSec        = serializedObject.FindProperty("_headRateCapDegPerSec");
            _neckRateCapDegPerSec        = serializedObject.FindProperty("_neckRateCapDegPerSec");
            _engineSwitchGlideSec        = serializedObject.FindProperty("_engineSwitchGlideSec");
            _engineSwitchEyeSpeedDegPerSec = serializedObject.FindProperty("_engineSwitchEyeSpeedDegPerSec");
            _engineSwitchEyeEaseSec      = serializedObject.FindProperty("_engineSwitchEyeEaseSec");
            _engineSwitchChainEaseSec    = serializedObject.FindProperty("_engineSwitchChainEaseSec");
            _bodyRateCapDegPerSec        = serializedObject.FindProperty("_bodyRateCapDegPerSec");
            _smootherMode                = serializedObject.FindProperty("_smootherMode");
            _adaptiveMinCutoffHz         = serializedObject.FindProperty("_adaptiveMinCutoffHz");
            _adaptiveBeta                = serializedObject.FindProperty("_adaptiveBeta");
            _clampDecomposition          = serializedObject.FindProperty("_clampDecomposition");

            _idleLevelingMode           = serializedObject.FindProperty("_idleLevelingMode");
            _cascadeTrackingRightingEnabled = serializedObject.FindProperty("_cascadeTrackingRightingEnabled");
            _rightingColumnGain         = serializedObject.FindProperty("_rightingColumnGain");
            _rightingEaseMs             = serializedObject.FindProperty("_rightingEaseMs");
            _rightingSmoothingEnabled   = serializedObject.FindProperty("_rightingSmoothingEnabled");
            _rightingSmoothingMs        = serializedObject.FindProperty("_rightingSmoothingMs");
            _rightingGazeUpBiasDeg      = serializedObject.FindProperty("_rightingGazeUpBiasDeg");
            _rightingIntendedPostureEnabled = serializedObject.FindProperty("_rightingIntendedPostureEnabled");
            _rightingGravityLevel01     = serializedObject.FindProperty("_rightingGravityLevel01");

            _eyePeakSpeedDegPerSec      = serializedObject.FindProperty("_eyePeakSpeedDegPerSec");
            _eyePostResolveStrategy     = serializedObject.FindProperty("_eyePostResolveStrategy");

            _returnDwellMs              = serializedObject.FindProperty("_returnDwellMs");
            _gazeEngageEaseMs           = serializedObject.FindProperty("_gazeEngageEaseMs");
            _gazeReleaseEaseMs          = serializedObject.FindProperty("_gazeReleaseEaseMs");

            _scanningSaccadesEnabled      = serializedObject.FindProperty("_scanningSaccadesEnabled");
            _microsaccadesEnabled         = serializedObject.FindProperty("_microsaccadesEnabled");
            _microsaccadeMagnitudeDeg    = serializedObject.FindProperty("_microsaccadeMagnitudeDeg");
            _microsaccadeMeanIntervalSec = serializedObject.FindProperty("_microsaccadeMeanIntervalSec");
            _ocularDriftEnabled           = serializedObject.FindProperty("_ocularDriftEnabled");
            _driftAmplitudeDeg           = serializedObject.FindProperty("_driftAmplitudeDeg");
            _driftReturnSec              = serializedObject.FindProperty("_driftReturnSec");
            _scanningSaccadeProp         = serializedObject.FindProperty("_scanningSaccade");
            _talkingSaccadeProp      = serializedObject.FindProperty("_talkingSaccade");
            _listeningSaccadeProp    = serializedObject.FindProperty("_listeningSaccade");
            _saccadeVerticalBias        = serializedObject.FindProperty("_saccadeVerticalBias");
            _saccadeMinIntervalSec      = serializedObject.FindProperty("_saccadeMinIntervalSec");
            _saccadeSuppressDuringShift = serializedObject.FindProperty("_saccadeSuppressDuringShift");
            _shiftVelocityThresholdDegPerSec = serializedObject.FindProperty("_shiftVelocityThresholdDegPerSec");
            _speechMode                 = serializedObject.FindProperty("_speechMode");
            _prosodyAttenuatorEnabled    = serializedObject.FindProperty("_prosodyAttenuatorEnabled");
            _prosodyAttenuatorFloorDegPerSec = serializedObject.FindProperty("_prosodyAttenuatorFloorDegPerSec");
            _prosodyAttenuatorCeilDegPerSec = serializedObject.FindProperty("_prosodyAttenuatorCeilDegPerSec");
            _prosodyAttenuatorMinScale  = serializedObject.FindProperty("_prosodyAttenuatorMinScale");
            _prosodyAttenuatorSmoothingMs = serializedObject.FindProperty("_prosodyAttenuatorSmoothingMs");

            _idleHeadSwayEnabled                  = serializedObject.FindProperty("_idleHeadSwayEnabled");
            _swayNoiseChannelEnabled              = serializedObject.FindProperty("_swayNoiseChannelEnabled");
            _swayPosturalShiftEnabled             = serializedObject.FindProperty("_swayPosturalShiftEnabled");
            _swayPosturalSmoothMs                = serializedObject.FindProperty("_swayPosturalSmoothMs");
            _swayCrossAxisCoupling               = serializedObject.FindProperty("_swayCrossAxisCoupling");
            _swayPitchSigmaDeg                   = serializedObject.FindProperty("_swayPitchSigmaDeg");
            _swayYawSigmaDeg                     = serializedObject.FindProperty("_swayYawSigmaDeg");
            _swayRollSigmaDeg                    = serializedObject.FindProperty("_swayRollSigmaDeg");
            _swayPitchFreqHz                     = serializedObject.FindProperty("_swayPitchFreqHz");
            _swayYawFreqHz                       = serializedObject.FindProperty("_swayYawFreqHz");
            _swayRollFreqHz                      = serializedObject.FindProperty("_swayRollFreqHz");
            _swayPitchDamping                    = serializedObject.FindProperty("_swayPitchDamping");
            _swayYawDamping                      = serializedObject.FindProperty("_swayYawDamping");
            _swayRollDamping                     = serializedObject.FindProperty("_swayRollDamping");
            _swayCorrPitchYaw                    = serializedObject.FindProperty("_swayCorrPitchYaw");
            _swayCorrPitchRoll                   = serializedObject.FindProperty("_swayCorrPitchRoll");
            _swayCorrYawRoll                     = serializedObject.FindProperty("_swayCorrYawRoll");
            _swayTalkerActivityGain              = serializedObject.FindProperty("_swayTalkerActivityGain");
            _swayIdleActivityGain                = serializedObject.FindProperty("_swayIdleActivityGain");
            _swayListenerActivityGate            = serializedObject.FindProperty("_swayListenerActivityGate");
            _swayTrackingActivityGain            = serializedObject.FindProperty("_swayTrackingActivityGain");
            _swayModeTransitionMs                = serializedObject.FindProperty("_swayModeTransitionMs");
            _swayPosturalShiftRateHz             = serializedObject.FindProperty("_swayPosturalShiftRateHz");
            _swayPosturalShiftAmplitudeRangeDeg  = serializedObject.FindProperty("_swayPosturalShiftAmplitudeRangeDeg");
            _swayPosturalShiftYawBias            = serializedObject.FindProperty("_swayPosturalShiftYawBias");
            _swayPosturalShiftRampMs             = serializedObject.FindProperty("_swayPosturalShiftRampMs");
            _swayPosturalShiftRampCurve          = serializedObject.FindProperty("_swayPosturalShiftRampCurve");
            _swayRecenteringTauSec               = serializedObject.FindProperty("_swayRecenteringTauSec");
            _swaySuspendOnGazeShift              = serializedObject.FindProperty("_swaySuspendOnGazeShift");
            _swayGazeShiftSuspendMs              = serializedObject.FindProperty("_swayGazeShiftSuspendMs");
            _swayGazeShiftSuspensionMs           = serializedObject.FindProperty("_swayGazeShiftSuspensionMs");
            _swaySuspendReleaseFactor            = serializedObject.FindProperty("_swaySuspendReleaseFactor");
            _swayDistributesAcrossCervicalChain  = serializedObject.FindProperty("_swayDistributesAcrossCervicalChain");
            _cascadeEyeEffort                    = serializedObject.FindProperty("_cascadeEyeEffort");
            _cascadeCervicalEffort               = serializedObject.FindProperty("_cascadeCervicalEffort");
            _cascadeChestEffort                  = serializedObject.FindProperty("_cascadeChestEffort");
            _cascadeAbdomenEffort                = serializedObject.FindProperty("_cascadeAbdomenEffort");
            _cascadePredictHeadMotion            = serializedObject.FindProperty("_cascadePredictHeadMotion");
            _trunkYawChestShare                  = serializedObject.FindProperty("_trunkYawChestShare");
            _trunkPitchChestShare                = serializedObject.FindProperty("_trunkPitchChestShare");
            _biomechanicalComfortPolicy          = serializedObject.FindProperty("_biomechanicalComfortPolicy");
            _biomechanicalRequestBodyTurn        = serializedObject.FindProperty("_biomechanicalRequestBodyTurn");
            _biomechanicalReorientDeficitIncludesMargin = serializedObject.FindProperty("_biomechanicalReorientDeficitIncludesMargin");
            _biomechanicalMidLookJumpReacts = serializedObject.FindProperty("_biomechanicalMidLookJumpReacts");
            _biomechanicalSelfMotionReacts = serializedObject.FindProperty("_biomechanicalSelfMotionReacts");
            _animatorMotionIsDeliberate = serializedObject.FindProperty("_animatorMotionIsDeliberate");
            _unreportedBodyMotionDeliberate = serializedObject.FindProperty("_unreportedBodyMotionDeliberate");
            _trunkComfortLeanUpDeg     = serializedObject.FindProperty("_trunkComfortLeanUpDeg");
            _trunkComfortLeanDownDeg   = serializedObject.FindProperty("_trunkComfortLeanDownDeg");
            _trunkComfortSideDeg       = serializedObject.FindProperty("_trunkComfortSideDeg");
            _trunkParticipatesAtSettle = serializedObject.FindProperty("_trunkParticipatesAtSettle");
            _trunkSettleEaseSec        = serializedObject.FindProperty("_trunkSettleEaseSec");
            _trunkReturnEaseSec        = serializedObject.FindProperty("_trunkReturnEaseSec");
            _trunkSwapConduct          = serializedObject.FindProperty("_trunkSwapConduct");
            _trunkGiveUpConduct        = serializedObject.FindProperty("_trunkGiveUpConduct");
            _trunkLingerSec            = serializedObject.FindProperty("_trunkLingerSec");
            _biomechanicalCommittedMoveSnaps = serializedObject.FindProperty("_biomechanicalCommittedMoveSnaps");
            _biomechanicalSelfMotionReactionDelaySec = serializedObject.FindProperty("_biomechanicalSelfMotionReactionDelaySec");
            _biomechanicalSuspendHeadHold = serializedObject.FindProperty("_biomechanicalSuspendHeadHold");
            _biomechanicalOutOfReachConduct      = serializedObject.FindProperty("_biomechanicalOutOfReachConduct");
            _biomechanicalPeripheralVisionUpDeg            = serializedObject.FindProperty("_biomechanicalPeripheralVisionUpDeg");
            _biomechanicalPeripheralVisionDownDeg          = serializedObject.FindProperty("_biomechanicalPeripheralVisionDownDeg");
            _biomechanicalPeripheralVisionHorizontalDeg    = serializedObject.FindProperty("_biomechanicalPeripheralVisionHorizontalDeg");
            _biomechanicalSelfMotionConduct      = serializedObject.FindProperty("_biomechanicalSelfMotionConduct");
            _biomechanicalDerivedVisibilityEnabled = serializedObject.FindProperty("_biomechanicalDerivedVisibilityEnabled");
            _biomechanicalPerceptionBasis        = serializedObject.FindProperty("_biomechanicalPerceptionBasis");
            _listeningGestureRows                = new ListeningGestureRows(serializedObject,
                FoldKeyPrefix + target.GetInstanceKey() + ".");
            _thinkingLookAwaysEnabled            = serializedObject.FindProperty("_thinkingLookAwaysEnabled");
            _thinkingLookAwayShapeRows           = new LookAwayShapeRows(
                serializedObject.FindProperty("_thinkingLookAwayShape"),
                FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", "LookAwaysThinkingShape"));
            _suspendPosturalShiftsUnderStrain    = serializedObject.FindProperty("_suspendPosturalShiftsUnderStrain");
            _posturalShiftStrainResidual         = serializedObject.FindProperty("_posturalShiftStrainResidual");
            _dampenIdleNoiseUnderStrain          = serializedObject.FindProperty("_dampenIdleNoiseUnderStrain");
            _idleNoiseStrainResidual             = serializedObject.FindProperty("_idleNoiseStrainResidual");

            _lidLagEnabled             = serializedObject.FindProperty("_lidLagEnabled");
            _lidFollowSaccades        = serializedObject.FindProperty("_lidFollowSaccades");
            _lidLagZetaUp             = serializedObject.FindProperty("_lidLagZetaUp");
            _lidLagZetaDown           = serializedObject.FindProperty("_lidLagZetaDown");
            _lidLagOmegaUp            = serializedObject.FindProperty("_lidLagOmegaUp");
            _lidLagOmegaDown          = serializedObject.FindProperty("_lidLagOmegaDown");

            _pupilEnabled             = serializedObject.FindProperty("_pupilEnabled");
            _pupilArousalResponseEnabled = serializedObject.FindProperty("_pupilArousalResponseEnabled");
            _pupilArousalGain         = serializedObject.FindProperty("_pupilArousalGain");
            _pupilArousalOnsetSeconds = serializedObject.FindProperty("_pupilArousalOnsetSeconds");
            _pupilArousalReleaseSeconds   = serializedObject.FindProperty("_pupilArousalReleaseSeconds");
            _pupilCognitiveResponseEnabled = serializedObject.FindProperty("_pupilCognitiveResponseEnabled");
            _pupilCognitiveGain       = serializedObject.FindProperty("_pupilCognitiveGain");
            _pupilCognitiveOnsetSeconds   = serializedObject.FindProperty("_pupilCognitiveOnsetSeconds");
            _pupilCognitiveReleaseSeconds = serializedObject.FindProperty("_pupilCognitiveReleaseSeconds");
            _pupilUnrestEnabled       = serializedObject.FindProperty("_pupilUnrestEnabled");
            _pupilUnrestAmplitude     = serializedObject.FindProperty("_pupilUnrestAmplitude");
            _pupilUnrestCharacter     = serializedObject.FindProperty("_pupilUnrestCharacter");
            _pupilLightResponseEnabled   = serializedObject.FindProperty("_pupilLightResponseEnabled");
            _pupilLightAdaptationSeconds = serializedObject.FindProperty("_pupilLightAdaptationSeconds");
            _pupilDarkAdaptationSeconds  = serializedObject.FindProperty("_pupilDarkAdaptationSeconds");
            _pupilLightDilationAtMoonlight     = serializedObject.FindProperty("_pupilLightDilationAtMoonlight");
            _pupilLightConstrictionAtDirectSun = serializedObject.FindProperty("_pupilLightConstrictionAtDirectSun");
            _pupilLightFlinchStrength    = serializedObject.FindProperty("_pupilLightFlinchStrength");
            _pupilLightFlinchSeconds     = serializedObject.FindProperty("_pupilLightFlinchSeconds");
            _pupilLightNarrowSeconds     = serializedObject.FindProperty("_pupilLightNarrowSeconds");
            _pupilLightWidenSeconds      = serializedObject.FindProperty("_pupilLightWidenSeconds");
            _lightSensingOffset          = serializedObject.FindProperty("_lightSensingOffset");
            _pupilLightReflexThreshold   = serializedObject.FindProperty("_pupilLightReflexThreshold");
            _pupilLightGlareThreshold    = serializedObject.FindProperty("_pupilLightGlareThreshold");
            _pupilLightGlareGain         = serializedObject.FindProperty("_pupilLightGlareGain");
            _pupilLightSquintGain        = serializedObject.FindProperty("_pupilLightSquintGain");
            _pupilLightSquintSustain     = serializedObject.FindProperty("_pupilLightSquintSustain");
            _pupilLightSquintTrailSeconds = serializedObject.FindProperty("_pupilLightSquintTrailSeconds");
            _leanBackEnabled = serializedObject.FindProperty("_leanBackEnabled");
            _leanBackKeptDistanceM = serializedObject.FindProperty("_leanBackKeptDistanceM");
            _leanBackOuterBandM = serializedObject.FindProperty("_leanBackOuterBandM");
            _leanBackOuterTempoSec = serializedObject.FindProperty("_leanBackOuterTempoSec");
            _leanBackCloseZoneM = serializedObject.FindProperty("_leanBackCloseZoneM");
            _leanBackCloseZoneBand = serializedObject.FindProperty("_leanBackCloseZoneBand");
            _leanBackLeaderEase = serializedObject.FindProperty("_leanBackLeaderEase");
            _leanBackSoftCapKnee01 = serializedObject.FindProperty("_leanBackSoftCapKnee01");
            _leanBackReleaseMarginM = serializedObject.FindProperty("_leanBackReleaseMarginM");
            _leanBackConeDeg = serializedObject.FindProperty("_leanBackConeDeg");
            _leanBackMagnitudeDeg = serializedObject.FindProperty("_leanBackMagnitudeDeg");
            _leanBackHeadRetraction01 = serializedObject.FindProperty("_leanBackHeadRetraction01");
            _leanBackRetractionShape = serializedObject.FindProperty("_leanBackRetractionShape");
            _leanBackHeadLowerDeg = serializedObject.FindProperty("_leanBackHeadLowerDeg");
            _leanBackOnsetSec = serializedObject.FindProperty("_leanBackOnsetSec");
            _leanBackReleaseSec = serializedObject.FindProperty("_leanBackReleaseSec");
            _leanBackMotion = serializedObject.FindProperty("_leanBackMotion");
            _leanBackRetreatOvershootPct = serializedObject.FindProperty("_leanBackRetreatOvershootPct");
            _leanBackReturnOvershootPct = serializedObject.FindProperty("_leanBackReturnOvershootPct");
            _leanBackSoftLimitKnee01 = serializedObject.FindProperty("_leanBackSoftLimitKnee01");
            _leanBackConeReleaseMarginDeg = serializedObject.FindProperty("_leanBackConeReleaseMarginDeg");
            _leanBackStandDownDeg = serializedObject.FindProperty("_leanBackStandDownDeg");
            _leanBackDirectionRefreshDeg = serializedObject.FindProperty("_leanBackDirectionRefreshDeg");
            _leanBackShoulderLeadMinDeg = serializedObject.FindProperty("_leanBackShoulderLeadMinDeg");
            _leanBackShoulderLeadMaxDeg = serializedObject.FindProperty("_leanBackShoulderLeadMaxDeg");
            _leanBackNearShoulderBias01 = serializedObject.FindProperty("_leanBackNearShoulderBias01");
            _leanBackWanderPct = serializedObject.FindProperty("_leanBackWanderPct");
            _leanBackWanderHz = serializedObject.FindProperty("_leanBackWanderHz");
            _trunkStagger = serializedObject.FindProperty("_trunkStagger");
            _trunkStaggerSpacing = serializedObject.FindProperty("_trunkStaggerSpacing");
            _trunkBackwardSlowdown = serializedObject.FindProperty("_trunkBackwardSlowdown");
            _trunkBackSupported = serializedObject.FindProperty("_trunkBackSupported");
            _trunkSeatedFixedTurnScale = serializedObject.FindProperty("_trunkSeatedFixedTurnScale");
            _rightingComfortEaseDeg = serializedObject.FindProperty("_rightingComfortEaseDeg");
            _leanBackReflexSpeedUp = serializedObject.FindProperty("_leanBackReflexSpeedUp");
            _leanBackRetreatSec = serializedObject.FindProperty("_leanBackRetreatSec");
            _leanBackReturnSec = serializedObject.FindProperty("_leanBackReturnSec");
            _leanBackHunchDeg = serializedObject.FindProperty("_leanBackHunchDeg");
            _trunkHandBackSpeedUp = serializedObject.FindProperty("_trunkHandBackSpeedUp");
            _proximityWinsTheAxis = serializedObject.FindProperty("_proximityWinsTheAxis");
            _proximityAxes = serializedObject.FindProperty("_proximityAxes");
            _proximityOwnsWholeAxis = serializedObject.FindProperty("_proximityOwnsWholeAxis");
            _loomingBlinkEnabled = serializedObject.FindProperty("_loomingBlinkEnabled");
            _loomingBlinkWarningSec = serializedObject.FindProperty("_loomingBlinkWarningSec");
            _loomingBlinkMinSpeedMps = serializedObject.FindProperty("_loomingBlinkMinSpeedMps");

            _squintEnabled        = serializedObject.FindProperty("_squintEnabled");
            _vergenceBaselineGain     = serializedObject.FindProperty("_vergenceBaselineGain");
            _squintNearDistanceM      = serializedObject.FindProperty("_squintNearDistanceM");
            _squintOnsetMs            = serializedObject.FindProperty("_squintOnsetMs");
            _squintReleaseMs          = serializedObject.FindProperty("_squintReleaseMs");
            _strainDrivenGain         = serializedObject.FindProperty("_strainDrivenGain");

            _yawDeadbandDeg           = serializedObject.FindProperty("_yawDeadbandDeg");
            _yawSaturationDeg         = serializedObject.FindProperty("_yawSaturationDeg");
            _yawCurveOverride         = serializedObject.FindProperty("_yawCurveOverride");

            _gazeInOutConvention      = serializedObject.FindProperty("_gazeInOutConvention");
            _invertGazePitch          = serializedObject.FindProperty("_invertGazePitch");
            _gazePitchYOffset         = serializedObject.FindProperty("_gazePitchYOffset");
            _gazeShapeRangeSource      = serializedObject.FindProperty("_gazeShapeRangeSource");
            _gazeShapePitchUpTrimDeg   = serializedObject.FindProperty("_gazeShapePitchUpTrimDeg");
            _gazeShapePitchDownTrimDeg = serializedObject.FindProperty("_gazeShapePitchDownTrimDeg");
            _gazeShapePitchUpDeg       = serializedObject.FindProperty("_gazeShapePitchUpDeg");
            _gazeShapePitchDownDeg     = serializedObject.FindProperty("_gazeShapePitchDownDeg");
            _gazeIncludesHeadRotation = serializedObject.FindProperty("_gazeIncludesHeadRotation");
            _shapeMixMode             = serializedObject.FindProperty("_shapeMixMode");

            _eyesRigMap           = serializedObject.FindProperty("_eyesRigMap");
            _rendererGroupSelection   = serializedObject.FindProperty("_rendererGroupSelection");
            _activeRendererGroupIds   = serializedObject.FindProperty("_activeRendererGroupIds");
            _gazeDecompositionEnabled  = serializedObject.FindProperty("_gazeDecompositionEnabled");
            _verticalGazeShapesEnabled   = serializedObject.FindProperty("_verticalGazeShapesEnabled");
            _horizontalGazeShapesEnabled = serializedObject.FindProperty("_horizontalGazeShapesEnabled");
            _blinkFiringEnabled              = serializedObject.FindProperty("_blinkFiringEnabled");
            _blinkIntervalTypicalSec  = serializedObject.FindProperty("_blinkIntervalTypicalSec");
            _blinkIntervalUnevenness  = serializedObject.FindProperty("_blinkIntervalUnevenness");
            _blinkDurationMs          = serializedObject.FindProperty("_blinkDurationMs");
            BindBlinkShapeRows();
            _blinkVariation           = serializedObject.FindProperty("_blinkVariation");
            _blinkRestingDrift        = serializedObject.FindProperty("_blinkRestingDrift");
            _blinkSpeakingRateScale = serializedObject.FindProperty("_blinkSpeakingRateScale");
            _blinkCognitiveResponseEnabled = serializedObject.FindProperty("_blinkCognitiveResponseEnabled");
            _blinkCognitiveRateScale = serializedObject.FindProperty("_blinkCognitiveRateScale");
            _blinkArousalRateResponseEnabled = serializedObject.FindProperty("_blinkArousalRateResponseEnabled");
            _blinkArousalRateScale = serializedObject.FindProperty("_blinkArousalRateScale");
            _blinkArousalAmplitudeResponseEnabled = serializedObject.FindProperty("_blinkArousalAmplitudeResponseEnabled");
            _blinkOnGazeShift         = serializedObject.FindProperty("_blinkOnGazeShift");
            _gazeShiftBlinkChance     = serializedObject.FindProperty("_gazeShiftBlinkChance");
            _gazeShiftBlinkProbabilityCurve = serializedObject.FindProperty("_gazeShiftBlinkProbabilityCurve");
            _gazeShiftBlinkAmplitudeCurve   = serializedObject.FindProperty("_gazeShiftBlinkAmplitudeCurve");

            _engagementDecayMs        = serializedObject.FindProperty("_engagementDecayMs");

            _lidsRegionProfile        = serializedObject.FindProperty("_lidsRegionProfile");
            _squintRegionProfile      = serializedObject.FindProperty("_squintRegionProfile");
            _pupilRegionProfile       = serializedObject.FindProperty("_pupilRegionProfile");
            _browRegionProfile        = serializedObject.FindProperty("_browRegionProfile");

            _gizmoShowLabels          = serializedObject.FindProperty("_gizmoShowLabels");
            _gizmoShowNeckBones       = serializedObject.FindProperty("_gizmoShowNeckBones");
            _gizmoShowBodyBones       = serializedObject.FindProperty("_gizmoShowBodyBones");
            _gizmoUnifiedEyeCone      = serializedObject.FindProperty("_gizmoUnifiedEyeCone");
            _gizmoShowLightSensing    = serializedObject.FindProperty("_gizmoShowLightSensing");
            _gizmoShowActualAimLines      = serializedObject.FindProperty("_gizmoShowActualAimLines");
            _gizmoShowDesiredAimLines     = serializedObject.FindProperty("_gizmoShowDesiredAimLines");
            _gizmoShowBeforeJitterEyeLine = serializedObject.FindProperty("_gizmoShowBeforeJitterEyeLine");
            _gizmoLengthScale         = serializedObject.FindProperty("_gizmoLengthScale");
            _gizmoColorActive         = serializedObject.FindProperty("_gizmoColorActive");
            _gizmoColorCascade        = serializedObject.FindProperty("_gizmoColorCascade");
            _gizmoColorIdle           = serializedObject.FindProperty("_gizmoColorIdle");
            _gizmoColorTarget         = serializedObject.FindProperty("_gizmoColorTarget");
            _gizmoColorBodyFwd        = serializedObject.FindProperty("_gizmoColorBodyFwd");

            BuildChainBoneLists();

            var driver = target as EyesDriver;
            var brain  = driver != null ? driver.GetComponent<FaceCueBrain>() : null;
            _brainSO       = brain != null ? new SerializedObject(brain) : null;
            _brainHeadBone = _brainSO?.FindProperty("_headBone");
        }

        void OnDisable()
        {
            _brainSO = null;
            _brainHeadBone = null;
        }

        void BuildChainBoneLists()
        {



            if (_neckBones != null)
                _neckBonesList = new ThemedReorderableList(serializedObject, _neckBones,
                    title: null, tier: FieldTier.Basic);
            if (_bodyBones != null)
                _bodyBonesList = new ThemedReorderableList(serializedObject, _bodyBones,
                    title: null, tier: FieldTier.Basic);
        }





        public override bool RequiresConstantRepaint()
        {
            if (targets.Length != 1) return false;
            if (!(target is EyesDriver driver)) return false;
            if (!FaceCueEditorDrawers.IsComponentExpanded(driver)) return false;
            if (!_liveReadout.DrewLiveRowsLastRepaint) return false;

            if (_liveReadout.DueForSample)
                _liveReadout.Sample(ComposeInternalStateSignature(driver));

            return _liveReadout.ChangePending;
        }




        string ComposeInternalStateSignature(EyesDriver driver)
        {
            _liveSignature.Clear();



            _liveSignature
                .Append(driver.IsAccumulatingIdleSuppressed).Append(',')
                .Append(driver.DiagTickCount).Append(',')
                .Append(FormatUnit(driver.DiagLastTickNow)).Append('|');

            if (GetFold("InternalStateBlink", false))
            {
                _liveSignature
                    .Append(FormatBlinkRate(driver.MeasuredBlinkRatePerMinute)).Append(',')
                    .Append(FormatSeconds(driver.SecondsUntilNextScheduledBlink)).Append(',')
                    .Append(FormatUnit(driver.CurrentBlinkWeight)).Append(',')
                    .Append(driver.DiagBlinkPhaseName).Append(',')
                    .Append(FormatUnit(driver.DiagLastBlinkMargin)).Append(',')
                    .Append(driver.DiagBlinkTickLag).Append('|');
            }



            if (GetFold("InternalStateGazeAim", false))
            {
                _liveSignature
                    .Append(Pair(driver.DiagBiomechanicalDemandDeg)).Append(',')
                    .Append(Pair(driver.DiagBiomechanicalHeadAimDeg)).Append(',')
                    .Append(Pair(driver.DiagHeadBoneDeg)).Append(',')
                    .Append(Pair(driver.DiagBiomechanicalEyeAimDeg)).Append(',')
                    .Append(Pair(driver.DiagBiomechanicalKneeEdgeDeg)).Append(',')
                    .Append(driver.DiagBiomechanicalInboundAz).Append(',')
                    .Append(driver.DiagBiomechanicalInboundEl).Append(',')
                    .Append(Pair(driver.DiagBiomechanicalHandoffBlend)).Append(',')
                    .Append(Pair(driver.DiagBiomechanicalKneeDriveDeg)).Append(',')
                    .Append(driver.DiagBiomechanicalModeFast).Append(',')
                    .Append(driver.DiagBiomechanicalShiftClass).Append(',')
                    .Append(driver.DiagBiomechanicalRestRegime).Append('|');
            }

            if (GetFold("InternalStateLanding", false))
            {
                _liveSignature
                    .Append(driver.DiagBiomechanicalSustainPhase).Append(',')
                    .Append(Pair(driver.DiagBiomechanicalLandingEndpointDeg)).Append(',')
                    .Append(Pair(driver.DiagBiomechanicalSustainDeg)).Append('|');
            }

            if (GetFold("InternalStateRetreat", false))
            {
                _liveSignature
                    .Append(driver.DiagBiomechanicalHeadAimDeg.y.ToString("0.0", CultureInfo.InvariantCulture)).Append('|');
            }

            if (GetFold("InternalStatePupilLids", false))
            {
                _liveSignature
                    .Append(FormatUnit(driver.PupilDilationIntensity)).Append(',')
                    .Append(FormatUnit(driver.SquintIntensity)).Append(',')
                    .Append(FormatUnit(driver.LidFollowFraction)).Append(',')
                    .Append(FormatUnit(driver.SmoothedLidFollowFraction)).Append('|');
            }

            if (GetFold("InternalStateLight", false))
            {
                _liveSignature
                    .Append(LightSourceText(driver)).Append(',')
                    .Append(LightNowText(driver)).Append(',')
                    .Append(LightUsedToText(driver)).Append(',')
                    .Append(LightPupilText(driver)).Append(',')
                    .Append(LightReflexText(driver)).Append(',')
                    .Append(LightGlareText(driver)).Append('|');
            }

            if (GetFold("InternalStateFixational", false))
            {
                Transform aimed = driver.CurrentResolvedTarget;
                _liveSignature
                    .Append(aimed != null ? aimed.name : "none").Append(',')
                    .Append(driver.CurrentGazeLifecycle).Append(',')
                    .Append(driver.SaccadeStateInitialized).Append(',')
                    .Append(FormatSeconds(driver.SecondsUntilNextScanningSaccade)).Append(',')
                    .Append(driver.CurrentSaccadeEnvelopePhase).Append(',')
                    .Append(driver.IsSaccadeSuppressedLastAttempt).Append(',')
                    .Append(driver.FiringMicrosaccade).Append(',')
                    .Append(FormatUnit(driver.DriftExcursionDeg)).Append('|');
            }

            if (GetFold("InternalStateSway", false))
            {
                _liveSignature
                    .Append(FormatSeconds(driver.SecondsUntilNextPosturalShift)).Append(',')
                    .Append(driver.IsPosturalShiftRamping).Append(',')
                    .Append(FormatDegrees(driver.SwayCenterDeg)).Append('|');
            }

            return _liveSignature.ToString();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            _brainSO?.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Eyes Driver",
                    "Anatomically grounded eye, head and body gaze, with lids and blink");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

                    DrawReferences();
                    DrawMode();
                    DrawSetup();
                    DrawGazeDelivery();
                    DrawGazeTracking();
                    DrawEyeMuscles();
                    DrawComposition();
                    DrawDiagnostics();
                    DrawGizmos();
                    DrawInternalState();
                });
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }
            serializedObject.ApplyModifiedProperties();
            _brainSO?.ApplyModifiedProperties();



            _liveReadout.CommitOnRepaint();
        }

        #region References

        void DrawReferences()
        {
            FaceCueEditorDrawers.Title("References", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.Field(_characterUpReference, "Character Up Reference", FieldTier.Advanced);
                    if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Eyes))
                    {
                        FaceCueEditorDrawers.Field(_eyesLibrary, "Eyes Library", FieldTier.Advanced);
                        var libBrain = (target as EyesDriver)?.GetComponent<FaceCueBrain>();
                        FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                            _eyesLibrary, libBrain, RigSetupChannel.Eyes,
                            "eyes library",
                            () => AssetDatabase.LoadAssetAtPath(FaceCuePaths.EyesLibraryPath, typeof(EyesLibraryAsset)),
                            typeof(EyesLibraryAsset), FaceCuePaths.EyesLibraryPath);
                    }
                    using (var eyesMapChange = new EditorGUI.ChangeCheckScope())
                    {
                        FaceCueEditorDrawers.Field(_eyesRigMap, "Eyes Rig Map", FieldTier.Basic);
                        if (eyesMapChange.changed)
                        {
                            serializedObject.ApplyModifiedProperties();
                            ForEachTarget(d => d.OnEyesRigMapChanged());
                        }
                    }
                    {
                        var driver = target as EyesDriver;
                        var brain = driver != null ? driver.GetComponent<FaceCueBrain>() : null;
                        FaceCueOnboardingInspectorButtons.DrawChannelRow(
                            _eyesRigMap, brain,
                            RigSetupChannel.Eyes,
                            "eyes rig map", FaceCueRigMapNaming.Eyes);
                    }

                    bool pickerExpanded = GetFold("BlinkGazePicker", false);
                    FaceCueEditorDrawers.Title("Renderer Groups", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            var driver = target as EyesDriver;
                            if (driver != null)
                            {
                                var brain = driver.GetComponent<FaceCueBrain>();
                                var smrSrc = brain != null ? brain.CharacterRoot : driver.gameObject;
                                RendererGroupPickerGUI.Draw(
                                    driver.EyesRigMapAsset,
                                    _rendererGroupSelection,
                                    _activeRendererGroupIds,
                                    label: null,
                                    onChanged: () => ForEachTarget(d => d.OnRendererSelectionChanged()),
                                    smrSource: smrSrc,
                                    onOpenInRigSetup: () => RigSetupWindow.OpenWithBrainToRendererGroups(
                                        brain, RigSetupChannel.Eyes),
                                    brain: brain,
                                    driverName: "Eyes");
                            }
                        }),
                        ref pickerExpanded, withLine: false, nested: true);
                    SetFold("BlinkGazePicker", pickerExpanded);
                }), helpKey: "eyesdriver.references");
        }

        #endregion

        #region Engine state helper








        static readonly EnumSegment[] s_EngineSegments = BuildEngineSegments();

        static EnumSegment[] BuildEngineSegments()
        {
            var displayOrder = new[]
            {
                EyesDriver.ChainDistribution.Biomechanical,
                EyesDriver.ChainDistribution.Cascade,
            };

            var values = (EyesDriver.ChainDistribution[])Enum.GetValues(typeof(EyesDriver.ChainDistribution));
            var ordered = new List<EyesDriver.ChainDistribution>(values.Length);
            foreach (var v in displayOrder)
                if (Array.IndexOf(values, v) >= 0) ordered.Add(v);
            foreach (var v in values)
                if (!ordered.Contains(v)) ordered.Add(v);




            var segments = new EnumSegment[ordered.Count];
            for (int i = 0; i < ordered.Count; i++)
            {
                segments[i] = new(Array.IndexOf(values, ordered[i]), ordered[i] switch
                {
                    EyesDriver.ChainDistribution.Cascade       => "Simple",
                    EyesDriver.ChainDistribution.Biomechanical => "Biomechanical",
                });
            }
            return segments;
        }


        static readonly EnumSegment[] s_PostureSegments =
        {
            new((int)EyesDriver.BiomechanicalPosture.Auto,         "Auto"),
            new((int)EyesDriver.BiomechanicalPosture.Standing,     "Standing"),
            new((int)EyesDriver.BiomechanicalPosture.SeatedFixed,  "Seated · Fixed Chair"),
            new((int)EyesDriver.BiomechanicalPosture.SeatedSwivel, "Seated · Swivel Chair"),
        };

        void DrawPostureRows()
        {
            FaceCueEditorDrawers.EnumDropdownField(_biomechanicalPosture, "Posture", s_PostureSegments, FieldTier.Basic);
            FaceCueEditorDrawers.Field(_trunkBackSupported, "Something Behind The Back", FieldTier.Basic);
            FaceCueEditorDrawers.Field(_trunkSeatedFixedTurnScale, "Fixed Chair Turn (%)", FieldTier.DevOnly);
        }






        bool IsSimple()
        {
            if (_chainDistributionMode == null) return false;
            return (EyesDriver.ChainDistribution)_chainDistributionMode.intValue switch
            {
                EyesDriver.ChainDistribution.Cascade       => true,
                EyesDriver.ChainDistribution.Biomechanical => false,
            };
        }



        static bool MixedAcross(params SerializedProperty[] properties)
        {
            for (int i = 0; i < properties.Length; i++)
                if (properties[i] == null || properties[i].hasMultipleDifferentValues) return true;
            return false;
        }






        float ResolveParticipationFloorSidewaysDeg()
            => _biomechanicalStartThresholdYawDeg != null
                ? _biomechanicalStartThresholdYawDeg.floatValue
                : 0f;

        float ResolveParticipationFloorVerticalDeg()
            => _biomechanicalStartThresholdGoingDownDeg != null
                    && _biomechanicalStartThresholdGoingUpDeg != null
                ? Mathf.Max(_biomechanicalStartThresholdGoingDownDeg.floatValue,
                    _biomechanicalStartThresholdGoingUpDeg.floatValue)
                : 0f;




        bool InboundSoftnessInert()
            => _biomechanicalInboundThresholdYawDeg != null
                && _biomechanicalInboundThresholdYawDeg.floatValue <= 0f
                && _biomechanicalInboundThresholdComingDownDeg.floatValue <= 0f
                && _biomechanicalInboundThresholdComingUpDeg.floatValue <= 0f;

        [OrrisVellumBetelgeuseArcturus(s_kengaiTaffrail)] private const string kAustringerPilaster = "This notice is to be left where it is.";



        bool TrunkClassSplitInert()
        {
            var bones = serializedObject.FindProperty("_bodyBones");
            if (bones == null || !bones.isArray) return true;

            bool anyChest = false, anyAbdomen = false;
            for (int i = 0; i < bones.arraySize; i++)
            {
                SerializedProperty entry = bones.GetArrayElementAtIndex(i);
                if (entry.FindPropertyRelative("Bone").objectReferenceValue == null) continue;
                if (entry.FindPropertyRelative("IsWaistSegment").boolValue) anyAbdomen = true;
                else anyChest = true;
            }
            return !(anyChest && anyAbdomen);
        }



        bool IsBiomechanical()
        {
            if (_chainDistributionMode == null) return false;
            return (EyesDriver.ChainDistribution)_chainDistributionMode.intValue switch
            {
                EyesDriver.ChainDistribution.Cascade       => false,
                EyesDriver.ChainDistribution.Biomechanical => true,
            };
        }








        EyesDriver.ChainDistribution? EngineOrNull()
        {
            if (_chainDistributionMode == null) return null;
            return (EyesDriver.ChainDistribution)_chainDistributionMode.intValue;
        }

        bool EngineOwnsGazeLifecycle()
            => EngineOrNull() is { } engine && engine.OwnsGazeLifecycle();






        bool HeadEyeClampFrameInert()
            => _eyePostResolveStrategy == null ||
               _eyePostResolveStrategy.enumValueIndex != (int)EyesDriver.EyePostResolveStrategy.Clamp;

        #endregion

        #region Mode



        void DrawMode()
        {
            FaceCueEditorDrawers.Title("Mode", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.SegmentedRowField(_mode, "Eyes Mode", FieldTier.Basic,
                        new EnumSegment[]
                        {
                            new((int)EyesDriver.LookAtMode.Active,   "Active"),
                            new((int)EyesDriver.LookAtMode.Disabled, "Disabled"),
                        });




                    if (_claimReleaseDebounce != null)
                        FaceCueEditorDrawers.Field(_claimReleaseDebounce, "Release Debounce (s)", FieldTier.Advanced);
                }), helpKey: "eyesdriver.mode");
        }

        #endregion

        #region Setup

        void DrawSetup()
        {
            FaceCueEditorDrawers.Title("Setup", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawSetupTrackingChainAutoSetup();
                    DrawSetupEyes();
                    DrawSetupHead();
                    DrawSetupNeck();
                    DrawSetupBody();
                }), helpKey: "eyesdriver.setup");
        }




        void DrawGazeDelivery()
        {
            FaceCueEditorDrawers.Title("Gaze Delivery", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.Field(_paceRelaxation, "Pace Relaxation", FieldTier.Basic);
                    if (!_paceRelaxation.hasMultipleDifferentValues
                        && _paceRelaxation.floatValue > EyesDriver.PaceRelaxationEverydayLimit)
                        FaceCueEditorDrawers.InfoBox("Deliberate: slower than people turn in everyday looking.",
                            MessageType.Info, FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_paceRelaxationApplied, "Apply Pace Relaxation", FieldTier.DevOnly);

                    bool effortRowsIdle = !_chainDistributionMode.hasMultipleDifferentValues
                                          && EngineOrNull() is { } engine && !engine.SharesLookByEffort();
                    if (effortRowsIdle)
                        FaceCueEditorDrawers.InfoBox(EffortRowsIdleNote, MessageType.Info, FieldTier.Basic);

                    using (new EditorGUI.DisabledScope(effortRowsIdle))
                    {
                        FaceCueEditorDrawers.Field(_lookBalance, "Look Balance", FieldTier.Basic);
                        FaceCueEditorDrawers.SegmentedRowField(_lookBalanceTiring, "When It Tires", FieldTier.Advanced,
                            LookBalanceTiringSegments);
                        FaceCueEditorDrawers.Field(_lookBalanceApplied, "Apply Look Balance", FieldTier.DevOnly);

                        FaceCueEditorDrawers.EnumDropdownField(_strainSettling, "Settling", SettlingSegments, FieldTier.Basic);


                        using (new EditorGUI.DisabledScope(!SettlingIsTimed(_strainSettling)))
                        {
                            FaceCueEditorDrawers.Field(_strainSettleDelaySec, "Settle Delay (s)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_strainSettleTimeSec,  "Settle Time (s)",  FieldTier.Advanced);
                        }
                    }
                }), helpKey: "eyesdriver.gaze_delivery");
        }

        const string EffortRowsIdleNote = "Look Balance, When It Tires and Settling apply under the Biomechanical " +
                                          "engine. Simple turns the head to face every target in one move.";


        internal static bool SettlingIsTimed(SerializedProperty settling)
            => settling.hasMultipleDifferentValues
               || settling.enumValueIndex == (int)LookSettling.LandShortAndSettle;


        internal static readonly EnumSegment[] LookBalanceTiringSegments =
        {
            new((int)LookBalanceTiring.BodyWins,     "Body Wins"),
            new((int)LookBalanceTiring.BalanceHolds, "Balance Holds"),
        };


        internal static readonly EnumSegment[] SettlingSegments =
        {
            new((int)LookSettling.StraightIn,         "Straight In"),
            new((int)LookSettling.LandShortAndSettle, "Land Short & Settle"),
            new((int)LookSettling.LandShortAndStay,   "Land Short & Stay"),
        };







        EyesDriver SingleDriver => targets.Length == 1 ? target as EyesDriver : null;

        void DrawSetupEyes()
        {
            bool exp = GetFold("SetupEyes", false);
            FaceCueEditorDrawers.Section("Eyes", ref exp, () =>
            {
                EyeBoneSectionDrawer.DrawEyesGroup(serializedObject, SingleDriver);
                DrawBonesBetween(_eyeBonesBetween, EyesDriver.DrivenBoneSlot.LeftEye, "EyeBonesBetween");
            }, helpKey: "eyesdriver.setup.eyes");
            SetFold("SetupEyes", exp);
        }



        void DrawBonesBetween(SerializedProperty list, EyesDriver.DrivenBoneSlot slot, string foldKey)
        {
            var driver = SingleDriver;
            if (driver == null || list == null) return;
            EyeBoneSectionDrawer.DrawFoldGroup("Bones In Between", foldKey, () =>
            {
                string tip = TooltipOf(list);
                if (!driver.BonesBetweenCaptured)
                {
                    FaceCueEditorDrawers.ReadOnlyTextRow("Not Recorded", "Run Detect Which Way The Bones Face",
                        FieldTier.DevOnly, tooltip: tip);
                    return;
                }

                var bones = driver.BonesBetween(slot);
                if (bones.Length == 0)
                {
                    FaceCueEditorDrawers.ReadOnlyTextRow("None", string.Empty, FieldTier.DevOnly, tooltip: tip);
                    return;
                }

                for (int i = 0; i < bones.Length; i++)
                    FaceCueEditorDrawers.ReadOnlyTextRow(NameOf(bones[i].Bone),
                        bones[i].OpticalFwdLocal.sqrMagnitude > 1e-8f ? "Measured" : "Not Measured",
                        FieldTier.DevOnly, tooltip: tip);
            }, gateOn: FieldTier.DevOnly);
        }



        readonly Dictionary<int, string> _bonesBetweenNames = new Dictionary<int, string>();
        readonly Dictionary<string, string> _bonesBetweenTips = new Dictionary<string, string>();

        string NameOf(Transform bone)
        {
            if (bone == null) return "Missing";
            int id = bone.GetInstanceKey();
            if (!_bonesBetweenNames.TryGetValue(id, out string name))
                _bonesBetweenNames[id] = name = bone.name;
            return name;
        }

        string TooltipOf(SerializedProperty prop)
        {
            if (!_bonesBetweenTips.TryGetValue(prop.propertyPath, out string tip))
                _bonesBetweenTips[prop.propertyPath] = tip = prop.tooltip;
            return tip;
        }





        void DrawSetupTrackingChainAutoSetup()
        {
            bool exp = GetFold("SetupAutoSetup", false);
            FaceCueEditorDrawers.Section("Auto-Setup", ref exp, () =>
            {
                var driver = target as EyesDriver;
                var brain  = driver != null ? driver.GetComponent<FaceCueBrain>() : null;
                EyesAutoSetupGUI.DrawBody(
                    serializedObject, _brainSO,
                    driver, brain,
                    _autoSetupNeckCount, _autoSetupChestCount, _autoSetupWaistCount,
                    _autoSetupCervicalYawDeg, _autoSetupCervicalPitchDownDeg,
                    _autoSetupCervicalPitchUpDeg,
                    _autoSetupChainPreset,
                    _brainHeadBone, _leftEyeBone, _rightEyeBone,
                    _restPoseSource, _eyeballBendTolerance,


                    EyesAutoSetupGUI.LimitFrameFixes(driver));
                EyesAutoSetupGUI.DrawRestPoseSourceRows(driver, "RestPoseSources");
            }, helpKey: "eyesdriver.auto_setup");
            SetFold("SetupAutoSetup", exp);
        }

        void DrawSetupHead()
        {
            bool exp = GetFold("SetupHead", false);
            FaceCueEditorDrawers.Section("Head", ref exp, () =>
            {



                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    EyeBoneSectionDrawer.DrawForwardAndUp(serializedObject, SingleDriver,
                        EyeBoneSectionDrawer.HeadFrame, EyesDriver.DrivenBoneSlot.Head);
                    if (_brainHeadBone != null)
                        FaceCueEditorDrawers.Field(_brainHeadBone, "Head Bone", FieldTier.Basic);
                });




                EyeBoneSectionDrawer.DrawFoldGroup("Chain Share", "HeadChainShare", () =>
                {
                    FaceCueEditorDrawers.KnobOrReadout(_headChainSharePitchUp,   "Share Up (%)",         format: "F2");
                    FaceCueEditorDrawers.KnobOrReadout(_headChainSharePitchDown, "Share Down (%)",       format: "F2");
                    FaceCueEditorDrawers.KnobOrReadout(_headChainShareYaw,       "Share Horizontal (%)", format: "F2");
                    FaceCueEditorDrawers.KnobOrReadout(_headChainShareRoll,      "Share Side-Tilt (%)",  format: "F2");




                    using (new EditorGUI.DisabledScope(!IsBiomechanical()))
                        FaceCueEditorDrawers.Field(_biomechanicalChainOverflow, "Past The Limit", FieldTier.Expert);
                }, gateOn: FieldTier.Basic);
                EyeBoneSectionDrawer.DrawFoldGroup("Cone Limits: Max", "HeadConeLimits", () =>
                {
                    FaceCueEditorDrawers.KnobOrReadout(_headMaxPitchUpDeg,   "Max Up (°)");
                    FaceCueEditorDrawers.KnobOrReadout(_headMaxPitchDownDeg, "Max Down (°)");
                    FaceCueEditorDrawers.KnobOrReadout(_headMaxYawDeg,       "Max Horizontal (°)");
                }, gateOn: FieldTier.Basic);








                EyeBoneSectionDrawer.DrawFoldGroup("Cone Limits: Comfort", "HeadComfortCone", () =>
                {
                    FaceCueEditorDrawers.KnobOrReadout(_biomechanicalHeadComfortPitchUpDeg,   "Comfort Up (°)");
                    if (!IsBiomechanical()) return;
                    FaceCueEditorDrawers.KnobOrReadout(_biomechanicalHeadComfortPitchDownDeg, "Comfort Down (°)");
                    FaceCueEditorDrawers.KnobOrReadout(_biomechanicalHeadComfortYawDeg,       "Comfort Horizontal (°)", FieldTier.Basic);
                }, gateOn: FieldTier.Basic);



                EyeBoneSectionDrawer.DrawFoldGroup("Clamp Gravity", "HeadClampGravity", () =>
                {
                    using (new EditorGUI.DisabledScope(HeadEyeClampFrameInert()))
                    {
                        FaceCueEditorDrawers.Field(_headClampGravityBias, "Bias", FieldTier.Basic);
                        FaceCueEditorDrawers.Field(_headClampGravityReference, "Reference", FieldTier.Expert);
                    }
                }, gateOn: FieldTier.Basic);
            });
            SetFold("SetupHead", exp);
        }

        void DrawSetupNeck()
        {
            bool exp = GetFold("SetupNeck", false);
            FaceCueEditorDrawers.Section("Neck", ref exp, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    EyeBoneSectionDrawer.DrawForwardAndUp(serializedObject, SingleDriver,
                        EyeBoneSectionDrawer.NeckFrame, EyesDriver.DrivenBoneSlot.Neck);
                });




                EyeBoneSectionDrawer.DrawFoldGroup("Clamp Gravity", "NeckClampGravity", () =>
                {
                    using (new EditorGUI.DisabledScope(true))
                    {
                        FaceCueEditorDrawers.Field(_neckClampGravityBias, "Bias", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_neckClampGravityReference, "Reference", FieldTier.Expert);
                    }
                }, gateOn: FieldTier.Advanced);

                bool listExpanded = GetFold("SetupNeckBones", false);
                _neckBonesList?.DoLayoutList("Neck Bone Chain", ref listExpanded);
                SetFold("SetupNeckBones", listExpanded);

                DrawBonesBetween(_neckBonesBetween, EyesDriver.DrivenBoneSlot.Neck, "NeckBonesBetween");
            }, gateOn: FieldTier.Basic);
            SetFold("SetupNeck", exp);
        }

        void DrawSetupBody()
        {
            bool exp = GetFold("SetupBody", false);
            FaceCueEditorDrawers.Section("Body", ref exp, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    EyeBoneSectionDrawer.DrawForwardAndUp(serializedObject, SingleDriver,
                        EyeBoneSectionDrawer.BodyFrame, EyesDriver.DrivenBoneSlot.Body);
                });



                EyeBoneSectionDrawer.DrawFoldGroup("Clamp Gravity", "BodyClampGravity", () =>
                {
                    using (new EditorGUI.DisabledScope(true))
                    {
                        FaceCueEditorDrawers.Field(_bodyClampGravityBias, "Bias", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_bodyClampGravityReference, "Reference", FieldTier.Expert);
                    }
                }, gateOn: FieldTier.Advanced);










                EyeBoneSectionDrawer.DrawFoldGroup("Cone Limits: Comfort", "BodyComfortCone", () =>
                {
                    FaceCueEditorDrawers.KnobOrReadout(_trunkComfortLeanUpDeg,   "Comfort Up (°)");
                    FaceCueEditorDrawers.KnobOrReadout(_trunkComfortLeanDownDeg, "Comfort Down (°)");
                    FaceCueEditorDrawers.KnobOrReadout(_trunkComfortSideDeg,     "Comfort Horizontal (°)");
                    DrawTrunkComfortCapabilityNotice();
                }, gateOn: FieldTier.Basic);





                EyeBoneSectionDrawer.DrawFoldGroup("Trunk Split", "BodyChainShare", () =>
                {
                    bool classSplitInert = TrunkClassSplitInert();
                    using (new EditorGUI.DisabledScope(classSplitInert))
                    {
                        FaceCueEditorDrawers.KnobOrReadout(_trunkYawChestShare,   "Chest Horizontal (%)", format: "F2");
                        FaceCueEditorDrawers.KnobOrReadout(_trunkPitchChestShare, "Chest Vertical (%)",   format: "F2");
                    }
                }, gateOn: FieldTier.Basic);



                EyeBoneSectionDrawer.DrawFoldGroup("Trunk Timing", "BodyChainTiming", () =>
                {
                    FaceCueEditorDrawers.KnobOrReadout(_trunkStagger, "Spine Stagger", format: "F1");
                    FaceCueEditorDrawers.Field(_trunkStaggerSpacing,   "Stagger Spacing",   FieldTier.DevOnly);
                    FaceCueEditorDrawers.Field(_trunkBackwardSlowdown, "Backward Slowdown", FieldTier.DevOnly);
                    FaceCueEditorDrawers.Field(_trunkHandBackSpeedUp,  "Return Speed-Up (x)", FieldTier.DevOnly);
                }, gateOn: FieldTier.Basic);



                bool listExpanded = GetFold("SetupBodyBones", false);
                _bodyBonesList?.DoLayoutList("Body Bone Chain", ref listExpanded);
                SetFold("SetupBodyBones", listExpanded);

                DrawBonesBetween(_bodyBonesBetween, EyesDriver.DrivenBoneSlot.Body, "BodyBonesBetween");
            }, gateOn: FieldTier.Basic);
            SetFold("SetupBody", exp);
        }








        bool BodyBonesAllowNoBackwardLean()
        {
            var driver = SingleDriver;
            if (driver == null || _bodyBones == null || _bodyBones.arraySize == 0) return false;
            driver.ResolveTrunkCapabilityEnvelope(out _, out _, out float capUp);
            return capUp <= 0f;
        }

        void DrawTrunkComfortCapabilityNotice()
        {
            var driver = SingleDriver;
            if (driver == null) return;
            driver.ResolveTrunkCapabilityEnvelope(
                out float capSide, out float capDown, out float capUp);

            var ci = System.Globalization.CultureInfo.InvariantCulture;
            var clashes = new System.Collections.Generic.List<string>();
            if (_trunkComfortLeanUpDeg != null
                && _trunkComfortLeanUpDeg.floatValue > capUp + 0.01f)
                clashes.Add("Comfort Up asks for "
                    + _trunkComfortLeanUpDeg.floatValue.ToString("0.#", ci)
                    + "° against a " + capUp.ToString("0.#", ci) + "° bone total");
            if (_trunkComfortLeanDownDeg != null
                && _trunkComfortLeanDownDeg.floatValue > capDown + 0.01f)
                clashes.Add("Comfort Down asks for "
                    + _trunkComfortLeanDownDeg.floatValue.ToString("0.#", ci)
                    + "° against a " + capDown.ToString("0.#", ci) + "° bone total");
            if (_trunkComfortSideDeg != null
                && _trunkComfortSideDeg.floatValue > capSide + 0.01f)
                clashes.Add("Comfort Horizontal asks for "
                    + _trunkComfortSideDeg.floatValue.ToString("0.#", ci)
                    + "° against a " + capSide.ToString("0.#", ci) + "° bone total");
            if (clashes.Count == 0) return;

            FaceCueEditorDrawers.InfoBox(
                "The body's comfort reaches past what its bones can turn. "
                + string.Join(". ", clashes)
                + ". Each is held at the bone total instead. Raise the limits in "
                + "the Body Bone Chain below, or lower the comfort.",
                MessageType.Warning);
        }

        #endregion

        #region Gaze Tracking




        void DrawGazeTracking()
        {
            FaceCueEditorDrawers.Title("Gaze Tracking", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawGazeBehavior();
                    DrawGazeEngine();
                    DrawGazeFeatures();
                    DrawOutputConditioning();
                }));
        }





        void DrawGazeBehavior()
        {
            bool expanded = GetFold("GazeBehavior", false);
            FaceCueEditorDrawers.Section("Behavior", ref expanded, () =>
            {



                FaceCueEditorDrawers.Field(_speechMode, "Conversant State", FieldTier.Basic);

                FaceCueEditorDrawers.SegmentedRowField(_eyeConvergenceMode, "Eye Convergence", FieldTier.Basic,
                    new EnumSegment[]
                    {
                        new((int)EyesDriver.EyeConvergenceMode.Converge, "Converge"),
                        new((int)EyesDriver.EyeConvergenceMode.Parallel, "Parallel"),
                    });






                EyeBoneSectionDrawer.DrawCornersRow(_roundedRotationLimits);


                FaceCueEditorDrawers.SegmentedRowField(_clampDecomposition, "Clamp Formulation", FieldTier.DevOnly,
                    new EnumSegment[]
                    {
                        new((int)EyesDriver.ClampDecomposition.Planar,    "Planar"),
                        new((int)EyesDriver.ClampDecomposition.PoleStable, "Pole-Stable"),
                    });


                FaceCueEditorDrawers.SegmentedRowField(_eyePostResolveStrategy, "Eye Post-Resolve", FieldTier.Expert,
                    new EnumSegment[]
                    {
                        new((int)EyesDriver.EyePostResolveStrategy.None, "None"),
                        new((int)EyesDriver.EyePostResolveStrategy.Clamp, "Clamp"),
                        new((int)EyesDriver.EyePostResolveStrategy.Reaim, "Reaim"),
                    });





                bool engagementExpanded = GetFold("GazeBehaviorEngagementTiming", false);
                FaceCueEditorDrawers.Title("Engagement Timing", null,
                    () => FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        FaceCueEditorDrawers.Field(_eyeSmoothingMs,  "Eye Engage (ms)",  FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_headSmoothingMs, "Head Engage (ms)", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_neckSmoothingMs, "Neck Engage (ms)", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_bodySmoothingMs, "Body Engage (ms)", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_engagementDecayMs, "Disengage Duration (ms)", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_gazeEngageEaseMs, "Engage Ease (ms)", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_gazeReleaseEaseMs, "Release Ease (ms)", FieldTier.Advanced);
                    }),
                    ref engagementExpanded, withLine: false, nested: true, gateOn: FieldTier.Advanced);
                SetFold("GazeBehaviorEngagementTiming", engagementExpanded);





                bool switchExpanded = GetFold("GazeBehaviorEngineSwitch", false);
                FaceCueEditorDrawers.Title("Engine Switch", null,
                    () => FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        FaceCueEditorDrawers.Field(_engineSwitchGlideSec, "Settle Time (s)", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_engineSwitchEyeSpeedDegPerSec, "Eye Speed (°/s)", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_engineSwitchEyeEaseSec, "Eye Ease (s)", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_engineSwitchChainEaseSec, "Head, Neck & Trunk Ease (s)", FieldTier.DevOnly);
                    }),
                    ref switchExpanded, withLine: false, nested: true, gateOn: FieldTier.DevOnly);
                SetFold("GazeBehaviorEngineSwitch", switchExpanded);



            }, helpKey: "eyesdriver.behavior");
            SetFold("GazeBehavior", expanded);
        }




        static readonly string[] LevelingWhileLookingOptions = { "Off", "On" };

        void DrawLevelingAtRest()
        {



            if (_idleLevelingMode.enumValueIndex == (int)EyesDriver.IdleLevelingMode.Internal)
                _idleLevelingMode.enumValueIndex = (int)EyesDriver.IdleLevelingMode.All;

            FaceCueEditorDrawers.SegmentedRowField(_idleLevelingMode, "Leveling", FieldTier.Basic,
                new EnumSegment[]
                {
                    new((int)EyesDriver.IdleLevelingMode.None, "Off"),
                    new((int)EyesDriver.IdleLevelingMode.All,  "On"),
                });
        }

        void DrawLevelingWhileLooking()
        {
            switch (EngineOrNull())
            {
                case EyesDriver.ChainDistribution.Cascade:
                    FaceCueEditorDrawers.SegmentedRowField(_cascadeTrackingRightingEnabled,
                        "Leveling", LevelingWhileLookingOptions, trueIndex: 1, FieldTier.Basic);
                    break;

                case EyesDriver.ChainDistribution.Biomechanical:



                    FaceCueEditorDrawers.ReadOnlyTextRow("Leveling",
                        "The engine levels the head itself", FieldTier.Basic, TextAnchor.MiddleCenter,
                        tooltip: "The Biomechanical engine keeps the head level while it looks, as part of its " +
                                 "own balance, so there is nothing to switch here.");
                    break;

                default:
                    FaceCueEditorDrawers.ReadOnlyTextRow("Leveling",
                        "Differs across the selection", FieldTier.Basic, TextAnchor.MiddleCenter);
                    break;
            }
        }


        static readonly string[] s_StrainTableTitles = { "Moving", "Settled", "Easing Off" };
        static readonly string[] s_StrainPartFields = { "HeadCost", "EyeCost", "TrunkStart", "PeripheryStart" };
        static readonly string[] s_StrainPartTitles = { "Head Effort", "Eye Effort", "Body Joins At", "Periphery Opens At" };


        void DrawStrainTable(int table)
        {
            SerializedProperty prices = _strainTables[table];
            for (int part = 0; part < s_StrainPartFields.Length; part++)
            {
                SerializedProperty trio = prices.FindPropertyRelative(s_StrainPartFields[part]);
                FaceCueEditorDrawers.Title(s_StrainPartTitles[part], null, () =>
                {
                    FaceCueEditorDrawers.Field(trio.FindPropertyRelative("Up"),   "Up",         FieldTier.DevOnly);
                    FaceCueEditorDrawers.Field(trio.FindPropertyRelative("Down"), "Down",       FieldTier.DevOnly);
                    FaceCueEditorDrawers.Field(trio.FindPropertyRelative("Side"), "Horizontal", FieldTier.DevOnly);
                },
                withLine: false, nested: true, gateOn: FieldTier.DevOnly, tooltip: trio.tooltip);
            }
        }


        void DrawStrainTables()
        {
            const string foldName = "StrainTables";
            bool expanded = GetFold(foldName, false);
            FaceCueEditorDrawers.Title("Shared Effort & Strain", null, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.Field(_strainHeadEarlyShare, "Head Early Share (%)", FieldTier.DevOnly);
                    FaceCueEditorDrawers.Field(_strainPeripheryCurve, "Periphery Curve",      FieldTier.DevOnly);
                });
                int tab = GetTab(foldName, 0);
                int picked = FaceCueEditorDrawers.TabbedBox(s_StrainTableTitles, tab, DrawStrainTable);
                if (picked != tab) SetTab(foldName, picked);
            },
            ref expanded, withLine: false, nested: true, gateOn: FieldTier.DevOnly);
            SetFold(foldName, expanded);
        }

        void DrawBiomechanicalFoldGroup(string foldKey, string title, Action body, FieldTier? gateOn = null)
        {
            string stateKey = FaceCueSectionState.Key("BiomechanicalFoldV2", foldKey);
            bool expanded = GetFold(stateKey, false);
            FaceCueEditorDrawers.Title(title, null,
                () => FaceCueEditorDrawers.HeadlessBox(body),
                ref expanded, withLine: false, nested: true, gateOn: gateOn);
            SetFold(stateKey, expanded);
        }



        [OrrisVellumBetelgeuseArcturus(s_ballonneYamadoriCinquefoil)] private const string s_kengaiTaffrail = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
        void DrawGazeEngine()
        {
            bool expanded = GetFold("GazeEngine", false);
            FaceCueEditorDrawers.Section("Engine", ref expanded, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_chainDistributionMode, "Engine", FieldTier.Basic,
                    s_EngineSegments);





                if (IsSimple())
                {
                    FaceCueEditorDrawers.Field(_cascadeEyeEffort,      "Eye Effort (%)",     FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_cascadeCervicalEffort, "Neck Effort (%)",    FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_cascadeChestEffort,    "Chest Effort (%)",   FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_cascadeAbdomenEffort,  "Abdomen Effort (%)", FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_cascadePredictHeadMotion, "Predict Head Motion", FieldTier.DevOnly);
                }









                if (IsBiomechanical())
                {







                    bool physioExp = GetFold("Physiology", false);
                    FaceCueEditorDrawers.Section("Physiology", ref physioExp, () =>
                    {


                        FaceCueEditorDrawers.Title("Peripheral Vision", null, () =>
                            FaceCueEditorDrawers.HeadlessBox(() =>
                            {
                                FaceCueEditorDrawers.KnobOrReadout(_biomechanicalPeripheralVisionUpDeg,         "Up (°)",         FieldTier.Advanced);
                                FaceCueEditorDrawers.KnobOrReadout(_biomechanicalPeripheralVisionDownDeg,       "Down (°)",       FieldTier.Advanced);
                                FaceCueEditorDrawers.KnobOrReadout(_biomechanicalPeripheralVisionHorizontalDeg, "Horizontal (°)", FieldTier.Advanced);
                            }),
                            withLine: false, nested: true, gateOn: FieldTier.Basic);




                        FaceCueEditorDrawers.Title("Eyes At Rest", null, () =>
                            FaceCueEditorDrawers.HeadlessBox(() =>
                            {
                                FaceCueEditorDrawers.KnobOrReadout(_biomechanicalLeakTauSec, "Held-Glance Sag (s)",
                                    FieldTier.Expert, format: "0.##");
                            }),
                            withLine: false, nested: true, gateOn: FieldTier.Basic);
                    }, nested: true, gateOn: FieldTier.Basic);
                    SetFold("Physiology", physioExp);



                    bool responsesExp = GetFold("BiomechanicalResponses", false);
                    FaceCueEditorDrawers.Section("Responses", ref responsesExp, () =>
                    {




                        DrawBiomechanicalFoldGroup("MotionMeaning", "What Counts As Deliberate", () =>
                        {
                            FaceCueEditorDrawers.Field(_animatorMotionIsDeliberate, "Animator Motion Is Deliberate", FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_unreportedBodyMotionDeliberate, "Unreported Motion Is Deliberate", FieldTier.Basic);
                        }, gateOn: FieldTier.Basic);



                        DrawBiomechanicalFoldGroup("CognitiveResponse", "Cognitive Response", () =>
                        {





                            FaceCueEditorDrawers.Title("Reading The Target", null,
                                () =>
                                {


                                    FaceCueEditorDrawers.Field(_biomechanicalEstimateFidelity,       "Tracking Fidelity (%)",       FieldTier.Basic);
                                    FaceCueEditorDrawers.Field(_biomechanicalVerticalTrackingRatio,  "Vertical Tracking Ratio (%)", FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_biomechanicalEstimateBreakDegPerSec, "Tracking Break (°/s)",    FieldTier.Expert);


                                    FaceCueEditorDrawers.Field(_biomechanicalGiveUpPersistenceSec,  "Unseen Persistence (s)",  FieldTier.Basic);




                                    FaceCueEditorDrawers.Field(_biomechanicalTargetMotionNoticeDelaySec, "Notice Delay (s)", FieldTier.Expert);
                                    FaceCueEditorDrawers.Field(_biomechanicalTargetMotionMinRangeM, "Nearest Judged Distance (m)", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalTargetMotionFidelityScalingEnabled, "Judge Motion By Tracking Quality", FieldTier.DevOnly);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.Basic);



                            FaceCueEditorDrawers.Title("Catching Up", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalModeThresholdDeg,       "Catch Threshold (°)",     FieldTier.Expert);
                                    FaceCueEditorDrawers.Field(_biomechanicalSlowTrimTauSec,         "Between-Catch Trim (s)",  FieldTier.DevOnly);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.Expert);







                            FaceCueEditorDrawers.Title("Deciding It Has Settled", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalTargetStillDegPerSec,  "Target Counts As Still (°/s)",  FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalTargetMovingDegPerSec, "Target Counts As Moving (°/s)", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalGapClosingDegPerSec,   "Still Closing At (°/s)",        FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalSettleDwellSec,        "Settle Dwell (s)",              FieldTier.Expert);



                                    FaceCueEditorDrawers.SegmentedRowField(_biomechanicalSettleMemory, "Settle Decision", FieldTier.DevOnly,
                                        new EnumSegment[]
                                        {
                                            new((int)EyesDriver.BiomechanicalSettleMemory.CommitOnSettle,       "Remember"),
                                            new((int)EyesDriver.BiomechanicalSettleMemory.ReassessContinuously, "Re-ask"),
                                        });
                                },
                                withLine: false, nested: true, gateOn: FieldTier.Expert);
                        }, gateOn: FieldTier.Basic);

                        DrawBiomechanicalFoldGroup("PhysicalResponse", "Physical Response", () =>
                        {



                            FaceCueEditorDrawers.Title("Movement Shape", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalLaunchPushGain,    "Launch Burst",       FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_biomechanicalLaunchPushCrossings, "Launch Burst On Crossings", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalLaunchPushLateJumps, "Launch Burst On Late Jumps", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalLaunchPushLateShare, "Late Jump Slowdown (%)", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalCommandDampingSec, "Landing Damping (s)", FieldTier.Basic);
                                    FaceCueEditorDrawers.Field(_biomechanicalLandingFloor,      "Hold The Landing",   FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalLandingOvershoot,  "Landing Overshoot (%)", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalLandingOvershootSec, "Landing Overshoot Time (s)", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalTwistScale,        "Diagonal Head Tilt (%)", FieldTier.Basic);
                                    FaceCueEditorDrawers.Field(_biomechanicalObliqueCoupling,   "Straighten Diagonal Looks (%)", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalCommittedMoveSnaps, "Committed Move Snaps", FieldTier.Expert);
                                },
                                withLine: false, nested: true);



                            FaceCueEditorDrawers.Title("What Starts A Big Look", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalLaunchFromSettled,      "From A Settled Gaze",          FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalLaunchOnMidLookJump,    "Target Jumps Mid-Look",        FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalLaunchOnSelfMotion,     "Re-Finding After Self-Motion", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalLaunchOnGrowingCatchUp, "Catch-Ups That Turn Big",      FieldTier.DevOnly);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.DevOnly);




                            FaceCueEditorDrawers.Title("Reacting Mid-Look", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalMidLookJumpReacts, "React To Jumps Mid-Look", FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_biomechanicalSelfMotionReacts,  "React To Self-Motion", FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_biomechanicalSelfMotionReactionDelaySec, "Self-Motion Reaction Delay (s)", FieldTier.Advanced);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.Advanced);

                            FaceCueEditorDrawers.Title("Body Mechanics", null,
                                () =>
                                {
                                    DrawHeadPlantRows();
                                    FaceCueEditorDrawers.Field(_biomechanicalEyeTau1Ms,         "Eye Settle Slow (ms)", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalEyeTau2Ms,         "Eye Settle Fast (ms)", FieldTier.DevOnly);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.Expert);
                        });



                        DrawBiomechanicalFoldGroup("ReflexResponse", "Reflex Response", () =>
                        {
                            FaceCueEditorDrawers.Title("What To Steady Against", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalVcrCcrBalance,        "World-vs-Body Balance",    FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_biomechanicalExpectedMotionBlend,  "Trust Deliberate Motion (%)", FieldTier.Advanced);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.Advanced);

                            FaceCueEditorDrawers.Title("Steadying Strength", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalVcrGain,              "Head Steadying Gain",      FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalCcrGain,              "Body Alignment Gain",      FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalVorGain,              "Eye Steadying Gain (%)",   FieldTier.DevOnly);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.DevOnly);

                            FaceCueEditorDrawers.Title("Between Looks", null,
                                () =>
                                {




                                    FaceCueEditorDrawers.Field(_biomechanicalIdleSteadyingEnabled, "Steady Against Being Moved", FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_biomechanicalIdleSteadying,        "Strength (%)",               FieldTier.Advanced);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.Advanced);
                        }, gateOn: FieldTier.Advanced);
                    }, nested: true, helpKey: "eyesdriver.responses");
                    SetFold("BiomechanicalResponses", responsesExp);



                    bool gazeExp = GetFold("BiomechanicalTheGaze", false);
                    FaceCueEditorDrawers.Section("The Gaze", ref gazeExp, () =>
                    {




                        DrawBiomechanicalFoldGroup("StartingTheGaze", "Starting The Gaze", () =>
                        {




                            FaceCueEditorDrawers.Field(_biomechanicalStartThresholdGoingUpDeg,   "Head Joins At · Going Up (°)",   FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_biomechanicalStartThresholdGoingDownDeg, "Head Joins At · Going Down (°)", FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_biomechanicalStartThresholdYawDeg,  "Head Joins At · Horizontal (°)",       FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_biomechanicalRecruitmentGain,         "Recruitment Gain (×)",  FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_biomechanicalKneeSoftnessDeg,         "Knee Softness (°)",     FieldTier.Expert);
                        });



                        DrawBiomechanicalFoldGroup("HoldingTheGaze", "Holding The Gaze", () =>
                        {
                            FaceCueEditorDrawers.Field(_strainHeadFinishSec, "Head Finish Time (s)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_strainGazeLandedDeg,  "Landed Within (°)",    FieldTier.DevOnly);
                            DrawStrainTables();
                        }, gateOn: FieldTier.Advanced);








                        DrawBiomechanicalFoldGroup("RetreatToComfort", "Retreat To Comfort", () =>
                        {
                            FaceCueEditorDrawers.Field(_biomechanicalComfortPolicy, "Comfort Limit", FieldTier.Basic);



                            bool timingLive = _biomechanicalComfortPolicy.enumValueIndex
                                              == (int)EyesDriver.BiomechanicalComfortPolicy.Retreat;
                            using (new EditorGUI.DisabledScope(!timingLive))
                            {
                                FaceCueEditorDrawers.Field(_biomechanicalRetreatUpSec,   "Endure Up (s)",       FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_biomechanicalRetreatDownSec, "Endure Down (s)",     FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_biomechanicalRetreatSideSec, "Endure Sideways (s)", FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_strainComfortOn, "Ease Off A Worn Look", FieldTier.Advanced);
                                using (new EditorGUI.DisabledScope(!_strainComfortOn.boolValue))
                                    FaceCueEditorDrawers.Field(_strainComfortTimeSec, "Ease Off Time (s)", FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_strainWearsAbove,     "Wears Above",          FieldTier.DevOnly);
                                FaceCueEditorDrawers.Field(_strainWearFloorSec,   "Shortest Wear (s)",    FieldTier.DevOnly);
                            }


                            FaceCueEditorDrawers.Title("Reaching Again", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalReleaseUpDegPerSec,   "Target Moves Up (°/s)",   FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalReleaseDownDegPerSec, "Target Moves Down (°/s)", FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalReleaseOffAxisScale,  "Horizontal Costs (×)",          FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_biomechanicalReleaseExitScale,     "Settles Again Below (×)", FieldTier.DevOnly);
                                },
                                withLine: false, nested: true, gateOn: FieldTier.DevOnly);
                        });



                        DrawBiomechanicalFoldGroup("BeyondReach", "Beyond Reach", () =>
                        {
                            FaceCueEditorDrawers.SegmentedRowField(_biomechanicalOutOfReachConduct, "Out Of Reach", FieldTier.Basic,
                                new EnumSegment[]
                                {
                                    new((int)EyesDriver.OutOfReachConduct.Regular,  "Reach & Request"),
                                    new((int)EyesDriver.OutOfReachConduct.EyesOnly, "Eyes Only"),
                                });
                            FaceCueEditorDrawers.Field(_biomechanicalRequestBodyTurn,      "Request A Body Turn", FieldTier.Basic);
                            using (new EditorGUI.DisabledScope(!_biomechanicalRequestBodyTurn.boolValue))
                                FaceCueEditorDrawers.Field(_biomechanicalReorientDeficitIncludesMargin, "Deficit Includes Margin", FieldTier.Advanced);

                            FaceCueEditorDrawers.SegmentedRowField(_biomechanicalSelfMotionConduct, "While Spinning", FieldTier.Expert,
                                new EnumSegment[]
                                {
                                    new((int)EyesDriver.SelfMotionConduct.SuspendAndStabilize, "Stabilize"),
                                    new((int)EyesDriver.SelfMotionConduct.EyesOnly,            "Eyes Only"),
                                });
                            using (new EditorGUI.DisabledScope(_biomechanicalSelfMotionConduct.intValue
                                != (int)EyesDriver.SelfMotionConduct.SuspendAndStabilize))
                                FaceCueEditorDrawers.Field(_biomechanicalSuspendHeadHold, "Head Hold Share (%)", FieldTier.Expert);

                            FaceCueEditorDrawers.Title("Seeing", null,
                                () =>
                                {
                                    FaceCueEditorDrawers.Field(_biomechanicalDerivedVisibilityEnabled, "Judge Own Line Of Sight", FieldTier.Advanced);
                                    FaceCueEditorDrawers.SegmentedRowField(_biomechanicalPerceptionBasis, "Sight Reaches", FieldTier.DevOnly,
                                        new EnumSegment[]
                                        {
                                            new((int)EyesDriver.GazePerceptionBasis.Physical,      "Physical"),
                                            new((int)EyesDriver.GazePerceptionBasis.PolicyLimited, "Policy Limited"),
                                        });
                                },
                                withLine: false, nested: true, gateOn: FieldTier.Advanced);
                        });








                        DrawBiomechanicalFoldGroup("ReturningTheGaze", "Returning The Gaze", () =>
                        {


                            FaceCueEditorDrawers.Field(_returnDwellMs, "Return Dwell (ms)", FieldTier.Advanced);




                            FaceCueEditorDrawers.Field(_biomechanicalInboundThresholdComingUpDeg,   "Head Yields At · Coming Up (°)",   FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_biomechanicalInboundThresholdComingDownDeg, "Head Yields At · Coming Down (°)", FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_biomechanicalInboundThresholdYawDeg,   "Head Yields At · Horizontal (°)",        FieldTier.DevOnly);



                            using (new EditorGUI.DisabledScope(InboundSoftnessInert()))
                                FaceCueEditorDrawers.Field(_biomechanicalInboundKneeSoftnessDeg, "Ease Out Softness (°)", FieldTier.Expert);
                            FaceCueEditorDrawers.Field(_biomechanicalInboundHandoff, "Changeover", FieldTier.DevOnly);
                            using (new EditorGUI.DisabledScope(
                                _biomechanicalInboundHandoff.enumValueIndex == (int)EyesDriver.InboundHandoff.Instant))
                                FaceCueEditorDrawers.Field(_biomechanicalInboundHandoffSec, "Changeover Time (s)", FieldTier.DevOnly);
                        }, gateOn: FieldTier.Advanced);
                    }, nested: true, helpKey: "eyesdriver.the_gaze");
                    SetFold("BiomechanicalTheGaze", gazeExp);





                    bool postureExp = GetFold("PostureAndTrunkBand", false);
                    FaceCueEditorDrawers.Section("Posture & Trunk", ref postureExp, () =>
                    {



                        DrawPostureRows();





                        FaceCueEditorDrawers.Title("Involvement", null,
                            () => FaceCueEditorDrawers.HeadlessBox(() =>
                            {
                                FaceCueEditorDrawers.Field(_trunkParticipatesAtSettle, "Trunk At Settle", FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_leanBackEnabled,           "Trunk At Lean Back", FieldTier.Basic);
                            }),
                            withLine: false, nested: true, gateOn: FieldTier.Basic);


                        DrawBiomechanicalFoldGroup("TrunkLeanDelivery", "Lean Delivery", () =>
                        {
                            FaceCueEditorDrawers.Field(_trunkSettleEaseSec,   "Lean In Time (s)",   FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_trunkReturnEaseSec,   "Return Time (s)",    FieldTier.Advanced);
                        }, gateOn: FieldTier.Advanced);


                        DrawBiomechanicalFoldGroup("TrunkLeanConduct", "Lean Conduct", () =>
                        {
                            FaceCueEditorDrawers.Field(_trunkSwapConduct,     "On Target Swap", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_trunkGiveUpConduct,   "On Give-Up",     FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_trunkLingerSec,       "Linger Duration (s)", FieldTier.Advanced);
                        }, gateOn: FieldTier.Advanced);

                    }, nested: true, helpKey: "eyesdriver.posture_trunk");
                    SetFold("PostureAndTrunkBand", postureExp);
                }




            }, helpKey: "eyesdriver.engine");
            SetFold("GazeEngine", expanded);
        }




        const float HeadInertiaMin = 0.001f;
        const float HeadInertiaMax = 0.1f;
        const float HeadDampingMax = 2f;
        const float TwoPi = 2f * Mathf.PI;











        void DrawHeadPlantRows()
        {
            float stiffness = Mathf.Max(_biomechanicalHeadStiffness.floatValue, 1e-3f);
            float inertia   = Mathf.Max(_biomechanicalHeadInertia.floatValue, HeadInertiaMin);

            float speedHz = Mathf.Sqrt(stiffness / inertia) / TwoPi;
            float damping = _biomechanicalHeadDamping.floatValue
                / (2f * Mathf.Sqrt(stiffness * inertia));


            float speedMin = Mathf.Sqrt(stiffness / HeadInertiaMax) / TwoPi;
            float speedMax = Mathf.Sqrt(stiffness / HeadInertiaMin) / TwoPi;

            DerivedRow("Head Speed (Hz)", _biomechanicalHeadInertia,
                () => speedHz,
                v => ApplyHeadPlant(v, damping),
                "How quickly the head answers a look, in cycles per second.\n\n" +
                "Higher is a brisker head that reaches its mark sooner and feels lighter. " +
                "Lower is a heavier head that takes its time. This and the damping below " +
                "are the whole character of the head's motion.",
                speedMin, speedMax);

            DerivedRow("Head Damping (%)", _biomechanicalHeadDamping,
                () => damping,
                v => ApplyHeadPlant(speedHz, v),
                "How the head settles once it arrives.\n\n" +
                "Below 100% it overshoots a little and rocks back, which is what a real head " +
                "does. At 100% it slides into place without overshooting. Above 100% it creeps " +
                "in slowly and never overshoots.",
                0f, 2f);
        }






        void DerivedRow(string label, SerializedProperty backing,
            Func<float> getter, Action<float> setter, string tooltip, float min, float max)
        {
            float height = FaceCueEditorDrawers.FieldHeight(backing, FieldTier.Expert);
            if (height <= 0f) return;

            float gutter = FaceCueEditorDrawers.Themer.PrefabOverrideRowIndentMetric
                         + FaceCueEditorDrawers.Themer.PrefabOverrideStripeWidthMetric;

            Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(height), GUILayout.ExpandWidth(true));
            var inner = new Rect(row.x + gutter, row.y,
                Mathf.Max(0f, row.width - gutter), row.height);

            FaceCueEditorDrawers.Field<float>(inner, label, getter, setter, FieldTier.Expert,
                tooltip: tooltip, rangeMin: min, rangeMax: max);
            FaceCueEditorDrawers.PrefabOverrideStripe(row, backing);
            FaceCueEditorDrawers.PropertyContextMenu(row, backing);
        }



        void ApplyHeadPlant(float speedHz, float damping)
        {
            float stiffness = Mathf.Max(_biomechanicalHeadStiffness.floatValue, 1e-3f);
            float omega = Mathf.Max(speedHz, 0.01f) * TwoPi;

            float inertia = Mathf.Clamp(stiffness / (omega * omega), HeadInertiaMin, HeadInertiaMax);
            float dampingCoefficient = Mathf.Clamp(
                2f * Mathf.Max(damping, 0f) * Mathf.Sqrt(stiffness * inertia), 0f, HeadDampingMax);

            _biomechanicalHeadInertia.floatValue = inertia;
            _biomechanicalHeadDamping.floatValue = dampingCoefficient;
        }






        void DrawOutputConditioning()
        {
            bool expanded = GetFold("OutputConditioning", false);
            FaceCueEditorDrawers.Section("Output Conditioning", ref expanded, () =>
            {
                FaceCueEditorDrawers.Field(_outputConditioningEnabled, "Enable", FieldTier.Basic);

                bool smootherExp = GetFold("OutputConditioningSmoother", false);
                FaceCueEditorDrawers.Title("Smoother", null, () =>
                    FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        using (new EditorGUI.DisabledScope(!_outputConditioningEnabled.boolValue))
                        {


                            FaceCueEditorDrawers.SegmentedRowField(_smootherMode, "Mode", FieldTier.Basic,
                                new EnumSegment[]
                                {
                                    new((int)EyesDriver.SmootherMode.Fixed,    "Fixed"),
                                    new((int)EyesDriver.SmootherMode.Adaptive, "Adaptive"),
                                });

                            if (_smootherMode.enumValueIndex == (int)EyesDriver.SmootherMode.Adaptive)
                            {
                                FaceCueEditorDrawers.Field(_adaptiveMinCutoffHz, "Smoothing At Rest (Hz)", FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_adaptiveBeta,        "Speed Response",   FieldTier.Advanced);
                            }
                            else if (IsSimple())
                            {




                                FaceCueEditorDrawers.SegmentedRowField(_cascadeZoneMode, "Zones", FieldTier.Advanced,
                                    new EnumSegment[]
                                    {
                                        new((int)EyesDriver.ZoneMode.PerZone, "Per-Zone"),
                                        new((int)EyesDriver.ZoneMode.Uniform, "Uniform"),
                                    });
                                if (_cascadeZoneMode.enumValueIndex == (int)EyesDriver.ZoneMode.Uniform)
                                    FaceCueEditorDrawers.Field(_cascadeUniformSmoothingMs, "Uniform (ms)", FieldTier.Advanced);
                                else
                                {
                                    FaceCueEditorDrawers.Field(_cascadeEyeSmoothingMs,  "Eye (ms)",  FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_cascadeHeadSmoothingMs, "Head (ms)", FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_cascadeNeckSmoothingMs, "Neck (ms)", FieldTier.Advanced);
                                    FaceCueEditorDrawers.Field(_cascadeBodySmoothingMs, "Body (ms)", FieldTier.Advanced);
                                }
                            }
                        }
                    }),
                    ref smootherExp, withLine: false, nested: true, gateOn: FieldTier.Basic);
                SetFold("OutputConditioningSmoother", smootherExp);




                FaceCueEditorDrawers.Field(_eyePeakSpeedDegPerSec, "Eye Speed (°/s)", FieldTier.Advanced);

                bool rateExp = GetFold("OutputConditioningRateLimit", false);
                FaceCueEditorDrawers.Title("Rate Limiter", null, () =>
                    FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        using (new EditorGUI.DisabledScope(!_outputConditioningEnabled.boolValue))
                        {
                            FaceCueEditorDrawers.Field(_rateLimitEnabled, "Enable", FieldTier.Basic);
                            using (new EditorGUI.DisabledScope(!_rateLimitEnabled.boolValue))
                            {
                                FaceCueEditorDrawers.Field(_eyeRateCapDegPerSec,  "Eye Cap (°/s)",  FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_headRateCapDegPerSec, "Head Cap (°/s)", FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_neckRateCapDegPerSec, "Neck Cap (°/s)", FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_bodyRateCapDegPerSec, "Body Cap (°/s)", FieldTier.Advanced);
                            }
                        }
                    }),
                    ref rateExp,
                    withLine: false, nested: true, gateOn: FieldTier.Basic);
                SetFold("OutputConditioningRateLimit", rateExp);
            }, gateOn: FieldTier.Basic, helpKey: "eyesdriver.output_conditioning");
            SetFold("OutputConditioning", expanded);
        }






        void DrawCloseRange()
        {
            bool expanded = GetFold("FeatureCloseRange", false);
            FaceCueEditorDrawers.Section("On Target Too Close", ref expanded, () =>
            {
                FaceCueEditorDrawers.Field(_minTargetDistance, "Minimum Tracking Distance (m)", FieldTier.Basic);



                using (new EditorGUI.DisabledScope(!EngineOwnsGazeLifecycle()))
                    FaceCueEditorDrawers.Field(_closeTargetReleaseMode, "Too Close To Track", FieldTier.Basic);

                bool leanExp = GetFold("FeatureCloseRangeLeanBack", false);
                FaceCueEditorDrawers.Section("Lean Back The Trunk", ref leanExp, () =>
                {


                    FaceCueEditorDrawers.Field(_leanBackEnabled, "Trunk At Lean Back", FieldTier.Basic);


                    bool noBackwardComfort = _trunkComfortLeanUpDeg != null
                        && _trunkComfortLeanUpDeg.floatValue <= 0f;
                    bool noBackwardBones = !noBackwardComfort && BodyBonesAllowNoBackwardLean();
                    if (_leanBackEnabled.boolValue && noBackwardComfort)
                        FaceCueEditorDrawers.InfoBox(
                            "This character's body has no backward comfort, so it has nothing to lean "
                            + "back with and the reflex stays still. Raise Comfort Up under Setup > Body > "
                            + "Cone Limits: Comfort.",
                            MessageType.Warning, FieldTier.Basic);
                    else if (_leanBackEnabled.boolValue && noBackwardBones)
                        FaceCueEditorDrawers.InfoBox(
                            "None of this character's body bones can lean backward, so the reflex has "
                            + "nothing to lean back with and stays still. Raise Max Up on the bones in "
                            + "Setup > Body > Body Bone Chain.",
                            MessageType.Warning, FieldTier.Basic);
                    using (new EditorGUI.DisabledScope(
                        !_leanBackEnabled.boolValue || noBackwardComfort || noBackwardBones))
                    {
                        bool spring = _leanBackMotion.enumValueIndex == (int)EyesDriver.LeanBackMotion.Spring;

                        DrawLeanBackGroup("Trigger", "FeatureLeanBackTrigger", () =>
                        {
                            FaceCueEditorDrawers.Field(_leanBackKeptDistanceM, "Hard Personal Space (m)", FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_leanBackOuterBandM,    "Soft Personal Space (m)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_leanBackOuterTempoSec, "Soft Space Sway Time (s)", FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackCloseZoneM,    "Close Zone (m)",     FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackCloseZoneBand, "Close Zone Band",    FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackConeDeg, "In Front Cone (°)",  FieldTier.Advanced);
                        }, FieldTier.Basic);
                        DrawLeanBackGroup("Posture", "FeatureLeanBackPosture", () =>
                        {
                            FaceCueEditorDrawers.Field(_leanBackMagnitudeDeg,    "Lean (°)",            FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_leanBackHunchDeg,        "Hunch (°)",           FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_leanBackHeadRetraction01, "Head Retraction", FieldTier.Advanced);
                            using (new EditorGUI.DisabledScope(_leanBackHeadRetraction01.floatValue <= 0f))
                                FaceCueEditorDrawers.SegmentedRowField(_leanBackRetractionShape, "Retraction Shape", FieldTier.Advanced,
                                    new EnumSegment[]
                                    {
                                        new((int)EyesDriver.LeanBackRetractionShape.ChinTuck, "Chin Tuck"),
                                        new((int)EyesDriver.LeanBackRetractionShape.TiltBack, "Tilt Back"),
                                    });
                            FaceCueEditorDrawers.Field(_leanBackHeadLowerDeg,    "Head Lower (°)",      FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_leanBackShoulderLeadMinDeg, "Shoulder Lead Min (°)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_leanBackShoulderLeadMaxDeg, "Shoulder Lead Max (°)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_leanBackNearShoulderBias01, "Near Shoulder Bias",    FieldTier.Advanced);
                        }, FieldTier.Basic);
                        DrawLeanBackGroup("Motion", "FeatureLeanBackMotion", () =>
                        {
                            FaceCueEditorDrawers.SegmentedRowField(_leanBackMotion, "Motion", FieldTier.DevOnly,
                                new EnumSegment[]
                                {
                                    new((int)EyesDriver.LeanBackMotion.Spring, "Spring"),
                                    new((int)EyesDriver.LeanBackMotion.Curves, "Curves"),
                                });
                            FaceCueEditorDrawers.Field(_leanBackSoftLimitKnee01, "Soft Limit Knee", FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackReflexSpeedUp,   "Reflex Speed-Up (x)", FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackLeaderEase,      "Lower Back Ease (x)", FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackSoftCapKnee01,   "Bone Soft Stop",      FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackWanderPct,       "Hold Wander (%)",   FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackWanderHz,        "Wander Speed (Hz)", FieldTier.DevOnly);
                        }, FieldTier.DevOnly);


                        DrawLeanBackGroup("Retreat", "FeatureLeanBackRetreat", () =>
                        {
                            FaceCueEditorDrawers.Field(_leanBackOnsetSec,   "Reaction Time (s)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_leanBackRetreatSec, "Retreat Time (s)",  FieldTier.Advanced);
                            using (new EditorGUI.DisabledScope(!spring))
                                FaceCueEditorDrawers.Field(_leanBackRetreatOvershootPct, "Overshoot (%)", FieldTier.Advanced);
                        });
                        DrawLeanBackGroup("Release", "FeatureLeanBackRelease", () =>
                        {
                            FaceCueEditorDrawers.Field(_leanBackReleaseSec,           "Reaction Time (s)",       FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_leanBackReleaseMarginM,       "Release Margin (m)",      FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_leanBackConeReleaseMarginDeg, "Cone Release Margin (°)", FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackReturnSec,            "Return Time (s)",         FieldTier.Advanced);
                            using (new EditorGUI.DisabledScope(!spring))
                                FaceCueEditorDrawers.Field(_leanBackReturnOvershootPct, "Overshoot (%)", FieldTier.Advanced);
                        });
                        DrawLeanBackGroup("Axis Authority", "FeatureLeanBackAxis", () =>
                        {


                            FaceCueEditorDrawers.Field(_proximityWinsTheAxis, "Proximity Wins The Axis", FieldTier.DevOnly);
                            using (new EditorGUI.DisabledScope(!_proximityWinsTheAxis.boolValue))
                            {
                                FaceCueEditorDrawers.SegmentedRowField(_proximityAxes, "Proximity Axes", FieldTier.DevOnly,
                                    new EnumSegment[]
                                    {
                                        new((int)EyesDriver.ProximityAxes.ResponseAxes, "Response Axes"),
                                        new((int)EyesDriver.ProximityAxes.PitchOnly,    "Vertical Only"),
                                    });
                                FaceCueEditorDrawers.Field(_proximityOwnsWholeAxis, "Own The Whole Axis", FieldTier.DevOnly);
                            }
                            FaceCueEditorDrawers.Field(_leanBackStandDownDeg,        "Animation Stand-Down (°)", FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_leanBackDirectionRefreshDeg, "Direction Refresh (°)",    FieldTier.DevOnly);
                        }, FieldTier.DevOnly);
                    }
                }, nested: true, gateOn: FieldTier.Basic);
                SetFold("FeatureCloseRangeLeanBack", leanExp);

                bool blinkExp = GetFold("FeatureCloseRangeProtectiveBlink", false);
                FaceCueEditorDrawers.Section("Protective Blink", ref blinkExp, () =>
                {
                    FaceCueEditorDrawers.Field(_loomingBlinkEnabled, "Blink At Fast Approach", FieldTier.Basic);
                    using (new EditorGUI.DisabledScope(!_loomingBlinkEnabled.boolValue))
                    {
                        FaceCueEditorDrawers.Field(_loomingBlinkWarningSec,  "Warning Time (s)",     FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_loomingBlinkMinSpeedMps, "Approach Speed (m/s)", FieldTier.Advanced);
                    }
                }, nested: true, gateOn: FieldTier.Basic);
                SetFold("FeatureCloseRangeProtectiveBlink", blinkExp);
            }, nested: true, gateOn: FieldTier.Basic, helpKey: "eyesdriver.close_range");
            SetFold("FeatureCloseRange", expanded);
        }



        void DrawLeanBackGroup(string title, string foldKey, Action body,
            FieldTier gateOn = FieldTier.Advanced)
        {
            bool exp = GetFold(foldKey, false);
            FaceCueEditorDrawers.Title(title, null, body, ref exp,
                withLine: false, nested: true, gateOn: gateOn, cullKey: foldKey);
            SetFold(foldKey, exp);
        }



        void DrawGazeFeatures()
        {
            bool expanded = GetFold("GazeFeatures", false);
            FaceCueEditorDrawers.Section("Features", ref expanded, () =>
            {

                DrawCloseRange();

                DrawIdleHeadSway();

                DrawListeningGestures();

                DrawLookAways();





                bool levelingExp = GetFold("FeatureHeadNeckLeveling", false);
                FaceCueEditorDrawers.Section("Head Leveling", ref levelingExp, () =>
                {
                    FaceCueEditorDrawers.Title("While Looking", null, DrawLevelingWhileLooking,
                        withLine: false, nested: true, gateOn: FieldTier.Basic);
                    FaceCueEditorDrawers.Title("While At Rest", null, () =>
                    {
                        DrawLevelingAtRest();
                        FaceCueEditorDrawers.Field(_rightingColumnGain, "Column Gain (%)", FieldTier.Basic);
                        FaceCueEditorDrawers.Field(_rightingComfortEaseDeg, "Comfort Ease (°)", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_rightingGravityLevel01, "Hold True Vertical (%)", FieldTier.Basic);
                        FaceCueEditorDrawers.Field(_rightingIntendedPostureEnabled, "Lean With The Body", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_rightingGazeUpBiasDeg, "Gaze-Up Bias (°)", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_rightingEaseMs, "Ease (ms)", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_rightingSmoothingEnabled, "Read Smoothing", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_rightingSmoothingMs, "Read Smoothing (ms)", FieldTier.DevOnly);
                    }, withLine: false, nested: true, gateOn: FieldTier.Basic);
                }, nested: true, gateOn: FieldTier.Basic, helpKey: "eyesdriver.leveling");
                SetFold("FeatureHeadNeckLeveling", levelingExp);

                bool saccadesExp = GetFold("FeatureScanningSaccades", false);
                FaceCueEditorDrawers.Section("Scanning Saccades", ref saccadesExp, () =>
                {
                    FaceCueEditorDrawers.Field(_scanningSaccadesEnabled, "Enable", FieldTier.Basic);

                    using (new EditorGUI.DisabledScope(!_scanningSaccadesEnabled.boolValue))
                    {


                        if (_saccadeVerticalBias != null)
                            FaceCueEditorDrawers.Field(_saccadeVerticalBias, "Vertical Bias (%)", FieldTier.Advanced);
                        if (_saccadeMinIntervalSec != null)
                            FaceCueEditorDrawers.Field(_saccadeMinIntervalSec, "Min Interval (s)", FieldTier.Advanced);
                        if (_saccadeSuppressDuringShift != null)
                            FaceCueEditorDrawers.Field(_saccadeSuppressDuringShift, "Suppress During Shift", FieldTier.DevOnly);
                        if (_shiftVelocityThresholdDegPerSec != null)
                            FaceCueEditorDrawers.Field(_shiftVelocityThresholdDegPerSec, "Shift Speed (°/s)", FieldTier.DevOnly);

                        DrawTabGroup("SaccadeStates", "Per-State Settings",
                            new[] { "While Idling", "While Talking", "While Listening" },
                            tab =>
                            {
                                switch (tab)
                                {
                                    case 0: DrawSaccadeStateBody(_scanningSaccadeProp);      break;
                                    case 1: DrawSaccadeStateBody(_talkingSaccadeProp);   break;
                                    case 2: DrawSaccadeStateBody(_listeningSaccadeProp); break;
                                }
                            },
                            defaultExpanded: true,
                            gateOn: FieldTier.Basic,
                            helpKey: "eyesdriver.saccade_states",
                            tooltips: new[]
                            {
                                _scanningSaccadeProp?.tooltip,
                                _talkingSaccadeProp?.tooltip,
                                _listeningSaccadeProp?.tooltip,
                            });
                    }
                }, nested: true, gateOn: FieldTier.Basic, helpKey: "eyesdriver.scanning_saccades");
                SetFold("FeatureScanningSaccades", saccadesExp);



                bool microExp = GetFold("FeatureMicrosaccades", false);
                FaceCueEditorDrawers.Section("Microsaccades", ref microExp, () =>
                {
                    FaceCueEditorDrawers.Field(_microsaccadesEnabled, "Enable", FieldTier.Advanced);
                    using (new EditorGUI.DisabledScope(!_microsaccadesEnabled.boolValue))
                    {
                        FaceCueEditorDrawers.Field(_microsaccadeMagnitudeDeg,   "Size (deg)",       FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_microsaccadeMeanIntervalSec, "Average Gap (s)", FieldTier.Advanced);
                    }
                }, nested: true, gateOn: FieldTier.Advanced, helpKey: "eyesdriver.microsaccades");
                SetFold("FeatureMicrosaccades", microExp);


                bool driftExp = GetFold("FeatureOcularDrift", false);
                FaceCueEditorDrawers.Section("Ocular Drift", ref driftExp, () =>
                {
                    FaceCueEditorDrawers.Field(_ocularDriftEnabled, "Enable", FieldTier.Advanced);
                    using (new EditorGUI.DisabledScope(!_ocularDriftEnabled.boolValue))
                    {
                        FaceCueEditorDrawers.Field(_driftAmplitudeDeg, "Wander (deg)",  FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_driftReturnSec,    "Return (s)",    FieldTier.Expert);
                    }
                }, nested: true, gateOn: FieldTier.Advanced, helpKey: "eyesdriver.ocular_drift");
                SetFold("FeatureOcularDrift", driftExp);

                bool prosodyExp = GetFold("FeatureProsody", false);
                FaceCueEditorDrawers.Section("Prosody Attenuator", ref prosodyExp, () =>
                {
                    FaceCueEditorDrawers.Field(_prosodyAttenuatorEnabled, "Enable", FieldTier.DevOnly);
                    using (new EditorGUI.DisabledScope(!_prosodyAttenuatorEnabled.boolValue))
                    {
                        FaceCueEditorDrawers.Field(_prosodyAttenuatorFloorDegPerSec, "Floor Velocity (°/s)", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_prosodyAttenuatorCeilDegPerSec,  "Ceiling Velocity (°/s)",  FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_prosodyAttenuatorMinScale,       "Min Scale at Ceiling (%)", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_prosodyAttenuatorSmoothingMs,    "Smoothing (ms)",          FieldTier.DevOnly);
                    }
                }, nested: true, gateOn: FieldTier.DevOnly, helpKey: "eyesdriver.prosody_attenuator");
                SetFold("FeatureProsody", prosodyExp);
            });
            SetFold("GazeFeatures", expanded);
        }





        void DrawIdleHeadSway()
        {
            bool idleSwayExp = GetFold("FeatureIdleHeadSway", false);
            FaceCueEditorDrawers.Section("Idle Head Sway", ref idleSwayExp, () =>
                {
                    FaceCueEditorDrawers.Field(_idleHeadSwayEnabled, "Enable", FieldTier.Basic);

                    using (new EditorGUI.DisabledScope(!_idleHeadSwayEnabled.boolValue))
                    {

                        bool noiseChannelExp = GetFold("SwayNoiseChannel", false);
                        FaceCueEditorDrawers.Section("Constant Drift", ref noiseChannelExp, () =>
                        {
                            FaceCueEditorDrawers.Field(_swayNoiseChannelEnabled, "Enable", FieldTier.Basic);
                            using (new EditorGUI.DisabledScope(!_swayNoiseChannelEnabled.boolValue))
                            {
                                FaceCueEditorDrawers.SegmentedRowField(_swayCrossAxisCoupling, "Cross-Axis", FieldTier.DevOnly,
                                    new EnumSegment[]
                                    {
                                        new((int)EyesDriver.CrossAxisCoupling.Independent, "Independent"),
                                        new((int)EyesDriver.CrossAxisCoupling.Coupled,     "Coupled"),
                                    });




                                if (_swayCrossAxisCoupling.intValue == (int)EyesDriver.CrossAxisCoupling.Coupled)
                                {
                                    FaceCueEditorDrawers.Title("Cross-Axis Correlations", null, () =>
                                    {
                                        if (target is EyesDriver eyes && eyes.IsCrossAxisCorrelationFallback)
                                            EditorGUILayout.HelpBox(
                                                "These correlation amounts don't form a workable combination, so the sway " +
                                                "falls back to Independent for this session. Ease them back toward zero to clear it.",
                                                MessageType.Warning);
                                        FaceCueEditorDrawers.Field(_swayCorrPitchYaw,  "Vertical ↔ Horizontal",  FieldTier.DevOnly);
                                        FaceCueEditorDrawers.Field(_swayCorrPitchRoll, "Vertical ↔ Side-Tilt", FieldTier.DevOnly);
                                        FaceCueEditorDrawers.Field(_swayCorrYawRoll,   "Horizontal ↔ Side-Tilt",   FieldTier.DevOnly);
                                    }, withLine: false, nested: true, gateOn: FieldTier.DevOnly);
                                }

                                FaceCueEditorDrawers.Field(_swayPitchSigmaDeg, "Vertical Amount (°)",    FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayYawSigmaDeg,   "Horizontal Amount (°)",      FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayRollSigmaDeg,  "Side-Tilt Amount (°)",     FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayPitchFreqHz,   "Vertical Rate (Hz)", FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_swayYawFreqHz,     "Horizontal Rate (Hz)",   FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_swayRollFreqHz,    "Side-Tilt Rate (Hz)",  FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_swayPitchDamping,  "Vertical Damping (%)",        FieldTier.DevOnly);
                                FaceCueEditorDrawers.Field(_swayYawDamping,    "Horizontal Damping (%)",          FieldTier.DevOnly);
                                FaceCueEditorDrawers.Field(_swayRollDamping,   "Side-Tilt Damping (%)",         FieldTier.DevOnly);
                            }
                        }, nested: true, gateOn: FieldTier.Basic);
                        SetFold("SwayNoiseChannel", noiseChannelExp);



                        bool posturalExp = GetFold("SwayPosturalShifts", false);
                        FaceCueEditorDrawers.Section("Postural Shifts", ref posturalExp, () =>
                        {
                            FaceCueEditorDrawers.Field(_swayPosturalShiftEnabled, "Enable", FieldTier.Basic);
                            using (new EditorGUI.DisabledScope(!_swayPosturalShiftEnabled.boolValue))
                            {
                                FaceCueEditorDrawers.Field(_swayPosturalShiftRateHz,            "Rate (Hz)",           FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayPosturalShiftAmplitudeRangeDeg, "Amplitude Range (°)", FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayPosturalShiftYawBias,           "Horizontal Bias (%)",        FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_swayPosturalShiftRampMs,            "Look-At Ramp (ms)",   FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_swayPosturalShiftRampCurve,         "Look-At Curve",       FieldTier.DevOnly);
                                FaceCueEditorDrawers.Field(_swayRecenteringTauSec,              "Recenter Time (s)",      FieldTier.DevOnly);
                                FaceCueEditorDrawers.Field(_swayPosturalSmoothMs,               "Extra Smooth (ms)",   FieldTier.DevOnly);
                            }
                        }, nested: true, gateOn: FieldTier.Basic);
                        SetFold("SwayPosturalShifts", posturalExp);





                        bool tuningExp = GetFold("SwayTuning", false);
                        FaceCueEditorDrawers.Section("Tuning", ref tuningExp, () =>
                        {


                            FaceCueEditorDrawers.Field(_swayDistributesAcrossCervicalChain,
                                "Spread Across the Neck", FieldTier.Advanced);

                            FaceCueEditorDrawers.Title("Per-State Settings", null, () =>
                            {


                                FaceCueEditorDrawers.Field(_swayTalkerActivityGain,   "While Talking (×)",   FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayIdleActivityGain,     "While Idling (×)",    FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayListenerActivityGate, "While Listening (×)", FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayTrackingActivityGain, "While Tracking (×)",  FieldTier.Basic);
                                FaceCueEditorDrawers.Field(_swayModeTransitionMs,     "Crossfade (ms)", FieldTier.Advanced);
                            }, withLine: false, nested: true, gateOn: FieldTier.Basic);
                        }, nested: true, gateOn: FieldTier.Basic);
                        SetFold("SwayTuning", tuningExp);



                        bool attenuationExp = GetFold("SwayAttenuation", false);
                        FaceCueEditorDrawers.Section("Attenuation", ref attenuationExp, () =>
                        {


                            FaceCueEditorDrawers.Title("Strain Attenuation", null, () =>
                            {
                                FaceCueEditorDrawers.Field(_suspendPosturalShiftsUnderStrain, "Suspend Postural Shifts", FieldTier.DevOnly);
                                using (new EditorGUI.DisabledScope(!_suspendPosturalShiftsUnderStrain.boolValue))
                                    FaceCueEditorDrawers.Field(_posturalShiftStrainResidual, "Shift Floor at Full Strain (%)", FieldTier.DevOnly);

                                FaceCueEditorDrawers.Field(_dampenIdleNoiseUnderStrain, "Dampen Constant Drift", FieldTier.DevOnly);
                                using (new EditorGUI.DisabledScope(!_dampenIdleNoiseUnderStrain.boolValue))
                                    FaceCueEditorDrawers.Field(_idleNoiseStrainResidual, "Drift Floor at Full Strain (%)", FieldTier.DevOnly);
                            }, withLine: false, nested: true, gateOn: FieldTier.DevOnly);



                            FaceCueEditorDrawers.Title("Gaze Attenuation", null, () =>
                            {
                                FaceCueEditorDrawers.Field(_swaySuspendOnGazeShift, "Enable", FieldTier.DevOnly);
                                using (new EditorGUI.DisabledScope(!_swaySuspendOnGazeShift.boolValue))
                                {
                                    FaceCueEditorDrawers.Field(_swayGazeShiftSuspendMs,   "Suspend Ramp (ms)",      FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_swayGazeShiftSuspensionMs, "Re-engage Ramp (ms)",   FieldTier.DevOnly);
                                    FaceCueEditorDrawers.Field(_swaySuspendReleaseFactor,  "Suspend Release Factor (%)", FieldTier.DevOnly);
                                }
                            }, withLine: false, nested: true, gateOn: FieldTier.DevOnly);
                        }, nested: true, gateOn: FieldTier.DevOnly);
                        SetFold("SwayAttenuation", attenuationExp);
                    }
                }, nested: true, gateOn: FieldTier.Basic, helpKey: "eyesdriver.idle_head_sway");
            SetFold("FeatureIdleHeadSway", idleSwayExp);
        }










        void DrawListeningGestures()
        {
            bool listenerExp = GetFold("ListeningGestures", false);
            FaceCueEditorDrawers.Section("Listening Gestures", ref listenerExp,
                () => _listeningGestureRows.Draw(true, AnyTargetNodsOnItsOwn()),
                nested: true, gateOn: FieldTier.Basic, helpKey: "eyesdriver.listening_gestures");
            SetFold("ListeningGestures", listenerExp);
        }




        void DrawLookAways()
        {
            bool lookAwaysExp = GetFold("LookAways", false);
            FaceCueEditorDrawers.Section("Look-Aways", ref lookAwaysExp, () =>
            {
                bool thinkingExp = GetFold("LookAwaysThinking", true);
                FaceCueEditorDrawers.Section("Thinking", ref thinkingExp, () =>
                {
                    FaceCueEditorDrawers.Field(_thinkingLookAwaysEnabled, "Enable", FieldTier.Basic);

                    bool off = !_thinkingLookAwaysEnabled.boolValue && !_thinkingLookAwaysEnabled.hasMultipleDifferentValues;
                    _thinkingLookAwayShapeRows.Draw(!off);
                }, nested: true, gateOn: FieldTier.Basic);
                SetFold("LookAwaysThinking", thinkingExp);
            }, nested: true, gateOn: FieldTier.Basic, helpKey: "eyesdriver.look_aways");
            SetFold("LookAways", lookAwaysExp);
        }




        bool AnyTargetNodsOnItsOwn()
        {
            foreach (var t in targets)
            {
                var eyes = t as EyesDriver;
                if (eyes == null) continue;
                var listener = eyes.GetComponent<ListenerContext>();
                if (listener != null && listener.AmbientNoddingEnabled) return true;
            }
            return false;
        }



        void DrawEyeMuscles()
        {
            FaceCueEditorDrawers.Title("Eye Muscles", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawMusclesBlink();
                    DrawMusclesStrainSquint();
                    DrawMusclesPupil();
                    DrawMusclesGazeTrackingSupport();
                }));
        }

        void DrawMusclesBlink()
        {
            bool expanded = GetFold("MusclesBlink", false);
            FaceCueEditorDrawers.Section("Blink", ref expanded, () =>
            {
                FaceCueEditorDrawers.Field(_blinkFiringEnabled, "Enable", FieldTier.Basic);
                using (new EditorGUI.DisabledScope(!_blinkFiringEnabled.boolValue))
                {

                    DrawBiomechanicalFoldGroup("BlinkLooks", "How A Blink Looks", () =>
                    {
                        FaceCueEditorDrawers.Field(_blinkDurationMs,         "Blink Duration (ms)", FieldTier.Basic);
                        DrawBlinkClosure();
                        DrawBlinkSurrounding();
                        DrawBlinkMotion();



                        bool variationExp = GetFold("BlinkVariation", false);


                        FaceCueEditorDrawers.Section("Blink-to-Blink Variation", ref variationExp, () =>
                        {
                            FaceCueEditorDrawers.Field(_blinkVariation, "Enable", FieldTier.Advanced);
                            using (new EditorGUI.DisabledScope(!_blinkVariation.boolValue))
                            {
                                DrawBlinkDepthRows();
                                FaceCueEditorDrawers.Field(_blinkRestingDrift,  "Resting Drift (%)",        FieldTier.Expert);
                                DrawBlinkVariationFolds();
                            }
                        }, nested: true, gateOn: FieldTier.Advanced);
                        SetFold("BlinkVariation", variationExp);
                    }, FieldTier.Basic);

                    DrawBiomechanicalFoldGroup("BlinkWhen", "When A Blink Happens", () =>
                    {
                        FaceCueEditorDrawers.Field(_blinkIntervalTypicalSec, "Typical Gap (s)",     FieldTier.Basic);
                        FaceCueEditorDrawers.Field(_blinkIntervalUnevenness, "Gap Unevenness (%)",  FieldTier.Advanced);





                        bool speakingBlinkExp = GetFold("BlinkSpeaking", false);
                        FaceCueEditorDrawers.Section("Speaking Blinks", ref speakingBlinkExp, () =>
                        {
                            FaceCueEditorDrawers.Field(_blinkSpeakingRateScale, "Rate Scale (×)", FieldTier.Advanced);
                            DrawPhraseBlinkRows();
                        }, nested: true, gateOn: FieldTier.Advanced);
                        SetFold("BlinkSpeaking", speakingBlinkExp);



                        bool cognitiveBlinkExp = GetFold("BlinkCognitive", false);
                        FaceCueEditorDrawers.Section("Thinking Blinks", ref cognitiveBlinkExp, () =>
                        {
                            FaceCueEditorDrawers.Field(_blinkCognitiveResponseEnabled, "Enable", FieldTier.Advanced);
                            using (new EditorGUI.DisabledScope(!_blinkCognitiveResponseEnabled.boolValue))
                                FaceCueEditorDrawers.Field(_blinkCognitiveRateScale, "Rate Scale (×)", FieldTier.Advanced);
                        }, nested: true, gateOn: FieldTier.Advanced);
                        SetFold("BlinkCognitive", cognitiveBlinkExp);



                        bool arousalBlinkExp = GetFold("BlinkArousal", false);
                        FaceCueEditorDrawers.Section("Worked-Up Blinks", ref arousalBlinkExp, () =>
                        {
                            FaceCueEditorDrawers.Field(_blinkArousalRateResponseEnabled, "Rate Enable", FieldTier.Advanced);
                            using (new EditorGUI.DisabledScope(!_blinkArousalRateResponseEnabled.boolValue))
                                FaceCueEditorDrawers.Field(_blinkArousalRateScale, "Rate Scale (×)", FieldTier.Advanced);

                            FaceCueEditorDrawers.Field(_blinkArousalAmplitudeResponseEnabled, "Depth Enable", FieldTier.Advanced);
                            using (new EditorGUI.DisabledScope(!_blinkArousalAmplitudeResponseEnabled.boolValue))
                            {
                                FaceCueEditorDrawers.Field(_blinkShapeTypicalBlinkAtFull, "Typical Blink At Full (%)", FieldTier.Advanced);
                            }
                        }, nested: true, gateOn: FieldTier.Advanced);
                        SetFold("BlinkArousal", arousalBlinkExp);


                        bool gazeBlinkExp = GetFold("BlinkOnGazeShift", false);
                        FaceCueEditorDrawers.Section("Gaze-Shift Blinks", ref gazeBlinkExp, () =>
                        {
                            FaceCueEditorDrawers.Field(_blinkOnGazeShift, "Enable", FieldTier.Advanced);
                            using (new EditorGUI.DisabledScope(!_blinkOnGazeShift.boolValue))
                            {
                                FaceCueEditorDrawers.Field(_gazeShiftBlinkChance,           "Chance (%)",       FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_gazeShiftBlinkProbabilityCurve, "Chance By Travel", FieldTier.Expert);
                                FaceCueEditorDrawers.Field(_gazeShiftBlinkAmplitudeCurve,   "Depth By Travel",  FieldTier.Expert);
                            }
                        }, nested: true, gateOn: FieldTier.Advanced);
                        SetFold("BlinkOnGazeShift", gazeBlinkExp);
                    }, FieldTier.Basic);
                }
            }, gateOn: FieldTier.Basic, helpKey: "eyesdriver.blink");
            SetFold("MusclesBlink", expanded);
        }








        bool DrawLightSquintGateNotice()
        {
            bool pupilOff  = !_pupilEnabled.boolValue;
            bool reflexOff = !_pupilLightResponseEnabled.boolValue;
            if (pupilOff)
                FaceCueEditorDrawers.InfoBox(
                    "The pupil is off, so these do nothing. Its switch is at the top of Pupil.",
                    MessageType.Warning);
            else if (reflexOff)
                FaceCueEditorDrawers.InfoBox(
                    "The light reflex is off, so these do nothing. Its switch is under Pupil.",
                    MessageType.Warning);
            return pupilOff || reflexOff;
        }

        void DrawRecipeIntensityRow(SerializedProperty prop, string label, FieldTier tier,
            string recipeName)
        {
            var driver = target as EyesDriver;
            var brain = driver != null ? driver.GetComponent<FaceCueBrain>() : null;

            FaceCueRecipeRows.IntensityRow(prop, label, tier, brain,
                RigSetupChannel.Eyes, recipeName);
        }












        void DrawMusclesPupil()
        {
            bool expanded = GetFold("MusclesPupil", false);
            FaceCueEditorDrawers.Section("Pupil", ref expanded, () =>
            {
                FaceCueEditorDrawers.Field(_pupilEnabled, "Enable", FieldTier.Basic);

                using (new EditorGUI.DisabledScope(!_pupilEnabled.boolValue))
                {



                    bool arousalExpanded = GetFold("MusclesPupilArousal", false);
                    FaceCueEditorDrawers.Title("Arousal Dilation", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_pupilArousalResponseEnabled,
                            "Enabled", FieldTier.Basic);
                        using (new EditorGUI.DisabledScope(!_pupilArousalResponseEnabled.boolValue))
                        {
                            DrawRecipeIntensityRow(_pupilArousalGain,
                                "Pupil Dilation Intensity", FieldTier.Basic,
                                EyesLibrary.RecipePupilDilation);
                            FaceCueEditorDrawers.Field(_pupilArousalOnsetSeconds,
                                "Onset (s)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_pupilArousalReleaseSeconds,
                                "Release (s)", FieldTier.Advanced);
                        }
                    }, ref arousalExpanded, withLine: false, nested: true,
                        gateOn: FieldTier.Basic, cullKey: "MusclesPupilArousal");
                    SetFold("MusclesPupilArousal", arousalExpanded);

                    bool cognitiveExpanded = GetFold("MusclesPupilCognitive", false);
                    FaceCueEditorDrawers.Title("Cognitive Dilation", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_pupilCognitiveResponseEnabled,
                            "Enabled", FieldTier.Basic);
                        using (new EditorGUI.DisabledScope(!_pupilCognitiveResponseEnabled.boolValue))
                        {
                            DrawRecipeIntensityRow(_pupilCognitiveGain,
                                "Pupil Dilation Intensity", FieldTier.Basic,
                                EyesLibrary.RecipePupilDilation);
                            FaceCueEditorDrawers.Field(_pupilCognitiveOnsetSeconds,
                                "Onset (s)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_pupilCognitiveReleaseSeconds,
                                "Release (s)", FieldTier.Advanced);
                        }
                    }, ref cognitiveExpanded, withLine: false, nested: true,
                        gateOn: FieldTier.Basic, cullKey: "MusclesPupilCognitive");
                    SetFold("MusclesPupilCognitive", cognitiveExpanded);



                    bool unrestExpanded = GetFold("MusclesPupilUnrest", false);
                    FaceCueEditorDrawers.Title("Pupil Unrest", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_pupilUnrestEnabled, "Enabled", FieldTier.Basic);
                        using (new EditorGUI.DisabledScope(!_pupilUnrestEnabled.boolValue))
                        {
                            DrawRecipeIntensityRow(_pupilUnrestAmplitude,
                                "Pupil Movement Range", FieldTier.Basic, null);
                            FaceCueEditorDrawers.Field(_pupilUnrestCharacter,
                                "Character", FieldTier.Advanced);
                        }
                    }, ref unrestExpanded, withLine: false, nested: true,
                        gateOn: FieldTier.Basic, cullKey: "MusclesPupilUnrest");
                    SetFold("MusclesPupilUnrest", unrestExpanded);






                    bool lightExpanded = GetFold("MusclesPupilLight", false);
                    FaceCueEditorDrawers.Title("Light Reflex", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_pupilLightResponseEnabled,
                            "Enabled", FieldTier.Basic);
                        using (new EditorGUI.DisabledScope(!_pupilLightResponseEnabled.boolValue))
                        {



                            DrawRecipeIntensityRow(_pupilLightDilationAtMoonlight,
                                "Dilation At Moonlight (%)", FieldTier.Basic, EyesLibrary.RecipePupilDilation);
                            DrawRecipeIntensityRow(_pupilLightConstrictionAtDirectSun,
                                "Constriction At Direct Sun (%)", FieldTier.Basic, EyesLibrary.RecipePupilConstriction);
                            FaceCueEditorDrawers.Field(_pupilLightFlinchStrength,
                                "Flinch Strength (%)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_pupilLightFlinchSeconds,
                                "Flinch Fade (s)", FieldTier.Advanced);



                            FaceCueEditorDrawers.Field(_pupilLightNarrowSeconds,
                                "Narrowing (s)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_pupilLightWidenSeconds,
                                "Widening (s)", FieldTier.Advanced);



                            FaceCueEditorDrawers.Field(_lightSensingOffset,
                                "Sensing Offset (m)", FieldTier.Advanced);
                        }
                    }, ref lightExpanded, withLine: false, nested: true,
                        gateOn: FieldTier.Basic, cullKey: "MusclesPupilLight");
                    SetFold("MusclesPupilLight", lightExpanded);
                }
            }, gateOn: FieldTier.Basic, helpKey: "eyesdriver.pupil");
            SetFold("MusclesPupil", expanded);
        }




        void DrawMusclesStrainSquint()
        {




            bool expanded = GetFold("MusclesStrainSquint", false);
            FaceCueEditorDrawers.Section("Squint", ref expanded, () =>
            {
                FaceCueEditorDrawers.Field(_squintEnabled, "Enable", FieldTier.Basic);


                using (new EditorGUI.DisabledScope(!_squintEnabled.boolValue))
                {



                    bool focusExp = GetFold("MusclesSquintFocus", false);
                    FaceCueEditorDrawers.Title("Focus Squint", null, () =>
                    {


                        FaceCueEditorDrawers.Field(_squintNearDistanceM,  "Minimum Focus Distance (m)", FieldTier.Basic);
                        DrawRecipeIntensityRow(_vergenceBaselineGain, "Squint Strength",
                            FieldTier.Basic, EyesLibrary.RecipeSquint);
                        FaceCueEditorDrawers.Field(_squintOnsetMs,        "Onset (ms)",             FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_squintReleaseMs,      "Release (ms)",           FieldTier.Advanced);
                    }, ref focusExp, withLine: false, nested: true,
                        gateOn: FieldTier.Basic, cullKey: "MusclesSquintFocus");
                    SetFold("MusclesSquintFocus", focusExp);




                    bool lightSquintExp = GetFold("MusclesSquintLight", false);
                    FaceCueEditorDrawers.Title("Light Reflex", null, () =>
                    {
                        using (new EditorGUI.DisabledScope(DrawLightSquintGateNotice()))
                        {
                            FaceCueEditorDrawers.Field(_pupilLightReflexThreshold,
                                "Reflex Threshold", FieldTier.Basic);
                            DrawRecipeIntensityRow(_pupilLightSquintGain,
                                "Squint Strength", FieldTier.Basic, EyesLibrary.RecipeSquint);




                            FaceCueEditorDrawers.Field(_pupilLightSquintSustain,
                                "Squint Lingers (%)", FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_pupilLightSquintTrailSeconds,
                                "Squint Trail (s)", FieldTier.Advanced);



                            FaceCueEditorDrawers.Field(_pupilLightAdaptationSeconds,
                                "Adapt To Light (s)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_pupilDarkAdaptationSeconds,
                                "Adapt To Dark (s)", FieldTier.Advanced);
                        }
                    }, ref lightSquintExp, withLine: false, nested: true,
                        gateOn: FieldTier.Basic, cullKey: "MusclesSquintLight");
                    SetFold("MusclesSquintLight", lightSquintExp);

                    bool glareSquintExp = GetFold("MusclesSquintGlare", false);
                    FaceCueEditorDrawers.Title("Glare Reflex", null, () =>
                    {
                        using (new EditorGUI.DisabledScope(DrawLightSquintGateNotice()))
                        {
                            FaceCueEditorDrawers.Field(_pupilLightGlareThreshold,
                                "Glare Brightness Threshold", FieldTier.Basic);
                            DrawRecipeIntensityRow(_pupilLightGlareGain,
                                "Glare Strength", FieldTier.Basic, EyesLibrary.RecipeSquint);
                        }
                    }, ref glareSquintExp, withLine: false, nested: true,
                        gateOn: FieldTier.Basic, cullKey: "MusclesSquintGlare");
                    SetFold("MusclesSquintGlare", glareSquintExp);



                    bool strainSeamExp = GetFold("SquintStrainSeam", false);
                    FaceCueEditorDrawers.Title("Strain Squint", null, () =>
                    {
                        DrawRecipeIntensityRow(_strainDrivenGain, "Squint Strength",
                            FieldTier.Basic, EyesLibrary.RecipeSquint);
                    }, ref strainSeamExp, withLine: false, nested: true,
                        gateOn: FieldTier.Basic, cullKey: "SquintStrainSeam");
                    SetFold("SquintStrainSeam", strainSeamExp);
                }
            }, gateOn: FieldTier.Basic, helpKey: "eyesdriver.squint");
            SetFold("MusclesStrainSquint", expanded);
        }










        void DrawMusclesGazeTrackingSupport()
        {
            bool expanded = GetFold("MusclesGazeSupport", false);
            FaceCueEditorDrawers.Section("Gaze Lids", ref expanded, () =>
            {
                FaceCueEditorDrawers.Field(_gazeDecompositionEnabled, "Enable", FieldTier.Basic);

                using (new EditorGUI.DisabledScope(!_gazeDecompositionEnabled.boolValue))
                {
                    FaceCueEditorDrawers.Title("Horizontal", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_horizontalGazeShapesEnabled, "Enable", FieldTier.Advanced);
                    }, withLine: false, nested: true, gateOn: FieldTier.Basic);

                    FaceCueEditorDrawers.Title("Vertical", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_verticalGazeShapesEnabled, "Enable", FieldTier.Advanced);

                        using (new EditorGUI.DisabledScope(!_verticalGazeShapesEnabled.boolValue))
                        {
                            FaceCueEditorDrawers.SegmentedRowField(_invertGazePitch,
                                "Up/Down Convention",
                                new[] { "Standard", "Inverted" },
                                trueIndex: 1, tier: FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_gazePitchYOffset, "Vertical Offset (%)", FieldTier.Basic);





                            FaceCueEditorDrawers.SegmentedRowField(_gazeShapeRangeSource,
                                "Shape Range", FieldTier.Advanced,
                                new[]
                                {
                                    new EnumSegment((int)EyesDriver.GazeShapeRangeSource.EyeCone, "Eye Limits"),
                                    new EnumSegment((int)EyesDriver.GazeShapeRangeSource.Custom,  "Custom"),
                                });

                            if (_gazeShapeRangeSource.enumValueIndex == 0)
                            {
                                FaceCueEditorDrawers.Field(_gazeShapePitchUpTrimDeg,   "Up Trim (°)",   FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_gazeShapePitchDownTrimDeg, "Down Trim (°)", FieldTier.Advanced);
                            }
                            else
                            {
                                FaceCueEditorDrawers.Field(_gazeShapePitchUpDeg,   "Full Up At (°)",   FieldTier.Advanced);
                                FaceCueEditorDrawers.Field(_gazeShapePitchDownDeg, "Full Down At (°)", FieldTier.Advanced);
                            }
                        }
                    }, withLine: false, nested: true, gateOn: FieldTier.Basic);


                    FaceCueEditorDrawers.Title("Lag", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_lidLagEnabled, "Enable", FieldTier.Basic);



                        FaceCueEditorDrawers.Field(_lidFollowSaccades, "Follow Saccades & Drift", FieldTier.Advanced);

                        using (new EditorGUI.DisabledScope(!_lidLagEnabled.boolValue))
                        {
                            FaceCueEditorDrawers.Field(_lidLagZetaUp,    "Up Damping (%)",   FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_lidLagZetaDown,  "Down Damping (%)", FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_lidLagOmegaUp,   "Up Speed",     FieldTier.DevOnly);
                            FaceCueEditorDrawers.Field(_lidLagOmegaDown, "Down Speed",   FieldTier.DevOnly);
                        }
                    }, withLine: false, nested: true, gateOn: FieldTier.Basic);





                    FaceCueEditorDrawers.Title("Reflex Curve", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_yawDeadbandDeg,   "Deadband (°)",   FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_yawSaturationDeg, "Saturation (°)", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_yawCurveOverride, "Curve Override", FieldTier.DevOnly);
                    }, withLine: false, nested: true, gateOn: FieldTier.DevOnly);



                    FaceCueEditorDrawers.Title("Measurement & Mixing", null, () =>
                    {


                        FaceCueEditorDrawers.Field(_gazeIncludesHeadRotation, "Measure Angle From Body", FieldTier.DevOnly);



                        FaceCueEditorDrawers.Field(_shapeMixMode, "Shared Shape Mixing", FieldTier.Expert);
                    }, withLine: false, nested: true, gateOn: FieldTier.Expert);
                }
            }, gateOn: FieldTier.Basic, helpKey: "eyesdriver.gaze_lids");
            SetFold("MusclesGazeSupport", expanded);
        }

        void ForEachTarget(System.Action<EyesDriver> action)
        {
            foreach (var o in targets)
                if (o is EyesDriver d) action(d);
        }






        void DrawPosturalShiftDiagnostic()
        {
            var driver = target as EyesDriver;
            if (driver == null) return;



            string nextLine;
            float nextSec = driver.SecondsUntilNextPosturalShift;
            if (float.IsPositiveInfinity(nextSec))
                nextLine = "Next shift: not scheduled, Rate is 0";
            else if (driver.IsPosturalShiftRamping)
                nextLine = "Shift under way";
            else
                nextLine = "Next shift: " + nextSec.ToString("F1", CultureInfo.InvariantCulture) + "s";

            Vector3 c = driver.SwayCenterDeg;
            string centerLine = "Center (°): " +
                c.x.ToString("F2", CultureInfo.InvariantCulture) + "° / " +
                c.y.ToString("F2", CultureInfo.InvariantCulture) + "° / " +
                c.z.ToString("F2", CultureInfo.InvariantCulture) + "°";

            EditorGUILayout.LabelField(nextLine);
            EditorGUILayout.LabelField(centerLine);

            FaceCueEditorDrawers.Button("Trigger Postural Shift Now",
                () => ForEachTarget(d => d.TriggerPosturalShiftNow()));
        }



        void DrawSaccadeStateBody(SerializedProperty structProp)
        {
            if (structProp == null) return;

            var magnitudeProp    = structProp.FindPropertyRelative("MagnitudeDeg");
            var distributionProp = structProp.FindPropertyRelative("MagnitudeDistribution");
            var intervalProp     = structProp.FindPropertyRelative("MeanIntervalSec");
            var envAProp         = structProp.FindPropertyRelative("EnvelopeA");
            var envBProp         = structProp.FindPropertyRelative("EnvelopeB");

            if (magnitudeProp != null)
                FaceCueEditorDrawers.Field(magnitudeProp, "Magnitude (°)", FieldTier.Basic);

            if (distributionProp != null)
                FaceCueEditorDrawers.SegmentedRowField(distributionProp, "Distribution", FieldTier.Expert,
                    new EnumSegment[]
                    {
                        new((int)SaccadeDistribution.Uniform,  "Uniform"),
                        new((int)SaccadeDistribution.Bell,     "Bell"),
                        new((int)SaccadeDistribution.Constant, "Constant"),
                    });

            if (intervalProp != null)
                FaceCueEditorDrawers.Field(intervalProp, "Mean Interval (s)", FieldTier.Expert);

            DrawEnvelopeRow(envAProp, "Snappy Envelope");
            DrawEnvelopeRow(envBProp, "Lazy Envelope");
        }

        void DrawEnvelopeRow(SerializedProperty envProp, string header)
        {
            if (envProp == null) return;
            var transitionProp = envProp.FindPropertyRelative("TransitionSec");
            var plateauProp    = envProp.FindPropertyRelative("PlateauSec");



            string foldKey = FaceCueSectionState.Key("SaccadeEnvelope_", envProp.propertyPath);
            bool exp = GetFold(foldKey, true);
            FaceCueEditorDrawers.Title(header, null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    if (transitionProp != null)
                        FaceCueEditorDrawers.Field(transitionProp, "Transition (s)", FieldTier.Advanced);
                    if (plateauProp != null)
                        FaceCueEditorDrawers.Field(plateauProp,    "Plateau (s)",    FieldTier.Advanced);

                    if (transitionProp != null && plateauProp != null)
                        DrawEnvelopeCurvePreview(transitionProp.floatValue, plateauProp.floatValue);
                }),
                ref exp, withLine: false, nested: true, gateOn: FieldTier.Advanced, cullKey: foldKey,
                tooltip: envProp.tooltip);
            SetFold(foldKey, exp);
        }





        static void DrawEnvelopeCurvePreview(float transitionSec, float plateauSec)
        {
            var curve = BuildEnvelopeCurve(transitionSec, plateauSec);
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.CurveField("Shape", curve, GUILayout.Height(40f));
        }

        static AnimationCurve BuildEnvelopeCurve(float transitionSec, float plateauSec)
        {
            float total = 2f * transitionSec + plateauSec;
            if (total <= 0f) return new AnimationCurve();

            float lead = total * 0.05f;
            float tail = total * 0.05f;
            float t0 = 0f;
            float t1 = lead;
            float t2 = lead + transitionSec;
            float t3 = lead + transitionSec + plateauSec;
            float t4 = lead + 2f * transitionSec + plateauSec;
            float t5 = lead + 2f * transitionSec + plateauSec + tail;


            var keys = new[]
            {
                new Keyframe(t0, 0f, 0f, 0f),
                new Keyframe(t1, 0f, 0f, 0f),
                new Keyframe(t2, 1f, 0f, 0f),
                new Keyframe(t3, 1f, 0f, 0f),
                new Keyframe(t4, 0f, 0f, 0f),
                new Keyframe(t5, 0f, 0f, 0f),
            };
            var curve = new AnimationCurve(keys);
            for (int i = 0; i < curve.length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve,  i, AnimationUtility.TangentMode.ClampedAuto);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
            }
            return curve;
        }

        #endregion

        #region Diagnostics

        void DrawDiagnostics()
        {
            bool expanded = GetFold("Diagnostics", false);
            FaceCueEditorDrawers.Section("Diagnostics", ref expanded, () =>
            {
                FaceCueEditorDrawers.Button("Verify Bindings",
                    () => ForEachTarget(VerifyBindings));
                FaceCueEditorDrawers.Button("Test Blink",
                    () => ForEachTarget(d => d.ForceBlinkNow()));




                bool swayDiagExp = GetFold("SwayDiagnostics", false);
                FaceCueEditorDrawers.Section("Idle Head Sway", ref swayDiagExp, () =>
                {
                    DrawPosturalShiftDiagnostic();


                }, nested: true, gateOn: FieldTier.Expert, cullKey: "SwayDiagnostics");
                SetFold("SwayDiagnostics", swayDiagExp);
            }, gateOn: FieldTier.Expert, helpKey: "eyesdriver.diagnostics");
            SetFold("Diagnostics", expanded);
        }






        static void VerifyBindings(EyesDriver driver)
        {
            if (driver == null) return;
            string character = FaceCueConsole.Value(FaceCueConsole.CharacterName(driver));



            var map = driver.ResolvedRigMap;
            if (map == null)
            {
                FaceCueConsole.Warning(
                    "No Eyes Rig Map Loaded on Character " + character + ".",
                    "Either none is assigned in Eyes Rig Map, no skinned mesh sits under the FaceCue " +
                    "Brain's Character Root, or the map failed to load and the reason is further up the " +
                    "Console. Until one loads, no blink, lid, squint, pupil or blendshape gaze plays.",
                    driver);
                return;
            }

            var lines = new System.Text.StringBuilder();
            int totalEmpty = 0;
            foreach (var recipe in EyesLibrary.Instance.Recipes)
            {
                string recipeLabel = string.IsNullOrEmpty(recipe.displayName) ? recipe.name : recipe.displayName;
                var locked = recipe.lockedComponents;
                int componentCount = locked != null && locked.Count > 0 ? locked.Count : 1;

                for (int c = 0; c < componentCount; c++)
                {
                    string componentKey = "default";
                    string label = recipeLabel;
                    if (locked != null && locked.Count > 0)
                    {
                        componentKey = locked[c].Name;
                        label = recipeLabel + " / " +
                                (string.IsNullOrEmpty(locked[c].Title) ? locked[c].Name : locked[c].Title);
                    }

                    var bindings = map.GetComponentBinds(recipe.name, componentKey);
                    lines.Append('\n').Append(FaceCueConsole.Value(label)).Append(": ");

                    if (bindings.Count == 0)
                    {
                        lines.Append("none");
                        totalEmpty++;
                        continue;
                    }

                    int unifiedTotal = 0, leftTotal = 0, rightTotal = 0;
                    for (int i = 0; i < bindings.Count; i++)
                    {
                        unifiedTotal += bindings[i].UnifiedTargets.Length;
                        leftTotal    += bindings[i].LeftTargets.Length;
                        rightTotal   += bindings[i].RightTargets.Length;
                    }

                    if (leftTotal == 0 && rightTotal == 0)
                        lines.Append(FaceCueConsole.Value(unifiedTotal)).Append(unifiedTotal == 1 ? " shape" : " shapes");
                    else
                        lines.Append(FaceCueConsole.Value(leftTotal)).Append(" left, ")
                             .Append(FaceCueConsole.Value(rightTotal)).Append(" right");
                }
            }

            string mapLine = "Eyes Rig Map " + FaceCueConsole.Value(map.DisplayName ?? map.RigId) + ":";
            if (totalEmpty > 0)
            {
                FaceCueConsole.Warning(
                    "Eye Recipe Bindings on Character " + character + ", " +
                    FaceCueConsole.Value(totalEmpty) + " Empty.",
                    "An empty one is fine where the character has no shape for it, and Eye Gaze isn't " +
                    "needed when the eyes turn by bone. Where one that should move finds nothing, check " +
                    "that the Eyes Rig Map was made for this character, or bind the missing shapes in the " +
                    "Face Rig Designer.\n\n" + mapLine + lines,
                    driver);
            }
            else
            {
                Debug.Log(FaceCueConsole.Compose(
                    "Eye Recipe Bindings on Character " + character + ".",
                    mapLine + lines), driver);
            }
        }

        #endregion

        #region Composition







        void DrawInternalState()
        {
            var driver = targets.Length == 1 ? target as EyesDriver : null;

            bool expanded = GetFold("InternalState", false);
            FaceCueEditorDrawers.Section("Internal State", ref expanded, () =>
            {
                if (driver == null)
                {
                    FaceCueEditorDrawers.InfoBox(
                        "Internal state reads one driver at a time.", MessageType.Info);
                    return;
                }

                FaceCueEditorDrawers.ReadOnlyTextRow("Brain",
                    driver.GetComponent<FaceCueBrain>() != null ? "found" : "absent",
                    FieldTier.Advanced);



                _liveReadout.NoteLiveRowDrawn();



                FaceCueEditorDrawers.ReadOnlyTextRow("Accumulating Idle",
                    driver.IsAccumulatingIdleSuppressed
                        ? "suppressed  (microsaccades, drift, postural shifts held)"
                        : "free",
                    FieldTier.Advanced);



                FaceCueEditorDrawers.ReadOnlyTextRow("Tick",
                    driver.DiagTickCount + "  via " + driver.DiagLastTickEntryName
                    + "  (dt " + FormatUnit(driver.DiagLastTickDt) + ")",
                    FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Tick Clock (s)",
                    FormatUnit(driver.DiagLastTickNow), FieldTier.DevOnly);

                DrawInternalStateBlink(driver);
                DrawInternalStatePupilAndLids(driver);
                DrawInternalStateLight(driver);
                DrawInternalStateFixational(driver);
                DrawInternalStateSway(driver);
                DrawInternalStateGazeAim(driver);
                DrawInternalStateLanding(driver);
                DrawInternalStateRetreat(driver);
                DrawInternalStateLookShare(driver);
            }, gateOn: FieldTier.Advanced, helpKey: "eyesdriver.internal_state");
            SetFold("InternalState", expanded);
        }

        void DrawInternalStateBlink(EyesDriver driver)
        {


            bool expanded = GetFold("InternalStateBlink", false);
            FaceCueEditorDrawers.Title("Blink", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();

                    FaceCueEditorDrawers.ReadOnlyTextRow("Measured Rate (blinks/min)",
                        FormatBlinkRate(driver.MeasuredBlinkRatePerMinute), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Next Scheduled (s)",
                        FormatSeconds(driver.SecondsUntilNextScheduledBlink), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Lid Closure",
                        FormatUnit(driver.CurrentBlinkWeight), FieldTier.Advanced);

                    FaceCueEditorDrawers.ReadOnlyTextRow("Phase",
                        driver.DiagBlinkPhaseName, FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Firing Enabled",
                        driver.DiagBlinkFiringEnabled ? "on" : "OFF", FieldTier.Advanced);



                    FaceCueEditorDrawers.ReadOnlyTextRow("Due Margin at Tick (s)",
                        FormatUnit(driver.DiagLastBlinkMargin), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Blink Stage Ticked",
                        driver.DiagBlinkTickLag == 0
                            ? "yes"
                            : "SKIPPED for " + driver.DiagBlinkTickLag + " ticks  (driver inactive)",
                        FieldTier.DevOnly);
                }),
                ref expanded, withLine: false, nested: true, cullKey: "InternalStateBlink");
            SetFold("InternalStateBlink", expanded);
        }

        void DrawInternalStatePupilAndLids(EyesDriver driver)
        {
            bool expanded = GetFold("InternalStatePupilLids", false);
            FaceCueEditorDrawers.Title("Pupil & Lids", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();



                    FaceCueEditorDrawers.ReadOnlyTextRow("Pupil Intent",
                        FormatUnit(driver.PupilDilationIntensity)
                            + (driver.PupilDilationIntensity > 0f ? "  (widening)"
                                : driver.PupilDilationIntensity < 0f ? "  (narrowing)" : ""),
                        FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Focus Squint",
                        FormatUnit(driver.SquintIntensity), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Lid Follow (raw / lagged)",
                        FormatUnit(driver.LidFollowFraction) + "  /  " +
                        FormatUnit(driver.SmoothedLidFollowFraction), FieldTier.Advanced);
                }),
                ref expanded, withLine: false, nested: true);
            SetFold("InternalStatePupilLids", expanded);
        }




        void DrawInternalStateLight(EyesDriver driver)
        {
            bool expanded = GetFold("InternalStateLight", false);
            FaceCueEditorDrawers.Title("Light", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();

                    FaceCueEditorDrawers.ReadOnlyTextRow("Source", LightSourceText(driver), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Light", LightNowText(driver), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Used To", LightUsedToText(driver), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Pupil (rest / flinch / now)",
                        LightPupilText(driver), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Light Reflex Squint",
                        LightReflexText(driver), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Glare Reflex Squint",
                        LightGlareText(driver), FieldTier.Advanced);
                }),
                ref expanded, withLine: false, nested: true, cullKey: "InternalStateLight");
            SetFold("InternalStateLight", expanded);
        }

        static string LightSourceText(EyesDriver driver)
        {
            var brain = driver.GetComponent<FaceCueBrain>();
            if (brain == null) return "no brain";

            if (brain.IsSceneLuminanceOverridePresent)
                return brain.SceneLuminanceOverrideOwner is UnityEngine.Object owner && owner != null
                    ? "override by " + owner.name
                    : "override";

            return brain.SceneLuminanceSupplier is UnityEngine.Object source && source != null
                ? source.name + "  (" + source.GetType().Name + ")"
                : "none";
        }

        static string LightNowText(EyesDriver driver)
        {
            var brain = driver.GetComponent<FaceCueBrain>();
            if (brain == null || !brain.HasSceneLuminance) return "not reported";

            return FormatLuminance(brain.SceneLuminance) + "  at "
                + FormatUnit(EyesDriver.DiagLightSpanOf(brain.SceneLuminance));
        }

        static string LightUsedToText(EyesDriver driver)
        {
            if (!driver.DiagPupilLightSeeded) return "not yet";

            float log = driver.PupilAdaptedLuminanceLogForHarness;
            return FormatLuminance(Mathf.Pow(10f, log)) + "  at " + FormatUnit(EyesDriver.DiagLightSpanOfLog(log));
        }

        static string LightPupilText(EyesDriver driver)
            => FormatUnit(driver.DiagPupilLightRest) + "  /  " + FormatUnit(driver.DiagPupilLightFlinch)
               + "  /  " + FormatUnit(driver.DiagPupilLightTerm);


        string LightReflexText(EyesDriver driver)
        {
            var brain = driver.GetComponent<FaceCueBrain>();
            float gap = brain != null && brain.HasSceneLuminance && driver.DiagPupilLightSeeded
                ? EyesDriver.DiagLightSpanOf(brain.SceneLuminance)
                  - EyesDriver.DiagLightSpanOfLog(driver.PupilAdaptedLuminanceLogForHarness)
                : 0f;

            return "gap " + FormatUnit(gap) + " of " + FormatUnit(_pupilLightReflexThreshold.floatValue)
                + "  →  " + FormatUnit(driver.PupilLightSquintIntensity);
        }

        string LightGlareText(EyesDriver driver)
        {
            var brain = driver.GetComponent<FaceCueBrain>();
            float at = brain != null && brain.HasSceneLuminance
                ? EyesDriver.DiagLightSpanOf(brain.SceneLuminance)
                : 0f;

            return "at " + FormatUnit(at) + " of " + FormatUnit(_pupilLightGlareThreshold.floatValue)
                + "  →  " + FormatUnit(driver.PupilLightGlareIntensity);
        }

        static string FormatLuminance(float luminance)
            => (luminance < 1f
                ? luminance.ToString("0.#####", CultureInfo.InvariantCulture)
                : luminance.ToString("0", CultureInfo.InvariantCulture)) + " cd/m2";





        void DrawInternalStateFixational(EyesDriver driver)
        {
            bool expanded = GetFold("InternalStateFixational", false);
            FaceCueEditorDrawers.Title("Saccades & Drift", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();

                    Transform aimed = driver.CurrentResolvedTarget;
                    FaceCueEditorDrawers.ReadOnlyTextRow("Tracking Target",
                        aimed != null ? aimed.name + "  (idle layers held)" : "none  (idle layers free)",
                        FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Gaze Lifecycle",
                        driver.CurrentGazeLifecycle.ToString(), FieldTier.Advanced);

                    FaceCueEditorDrawers.ReadOnlyTextRow("Scanning Scheduled",
                        driver.SaccadeStateInitialized ? "yes" : "not yet", FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Next Scanning Saccade (s)",
                        FormatSeconds(driver.SecondsUntilNextScanningSaccade), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Scanning Phase",
                        driver.CurrentSaccadeEnvelopePhase.ToString(), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Last Attempt Suppressed",
                        driver.IsSaccadeSuppressedLastAttempt ? "yes  (head mid-turn)" : "no",
                        FieldTier.Advanced);

                    FaceCueEditorDrawers.ReadOnlyTextRow("Microsaccade Firing",
                        driver.FiringMicrosaccade ? "yes" : "no", FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Drift Excursion (°)",
                        FormatUnit(driver.DriftExcursionDeg), FieldTier.Advanced);
                }),
                ref expanded, withLine: false, nested: true);
            SetFold("InternalStateFixational", expanded);
        }


        [OrrisVellumBetelgeuseArcturus(nameof(s_yarakBaryon))] private const string s_ballonneYamadoriCinquefoil = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("MYCELIUM_ARCHITRAVE")] private sealed class OrrisVellumBetelgeuseArcturus : Attribute { public OrrisVellumBetelgeuseArcturus(string text) { _ = text; } }

        bool BiomechanicalStateApplies()
            => _chainDistributionMode != null
                && (EyesDriver.ChainDistribution)_chainDistributionMode.intValue
                    == EyesDriver.ChainDistribution.Biomechanical;

        static string Pair(Vector2 v)
            => v.x.ToString("0.0", CultureInfo.InvariantCulture) + " / " + v.y.ToString("0.0", CultureInfo.InvariantCulture);


        [OrrisVellumBetelgeuseArcturus(nameof(kAustringerPilaster))] private const string s_yarakBaryon = "Recovering source from the compiled parts of this is not allowed.";

        void DrawInternalStateGazeAim(EyesDriver driver)
        {
            bool expanded = GetFold("InternalStateGazeAim", false);
            FaceCueEditorDrawers.Title("Gaze & Head Aim",
                "Paired values read horizontal, then vertical.", () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();





                    FaceCueEditorDrawers.ReadOnlyTextRow("Head Bone (°)",
                        Pair(driver.DiagHeadBoneDeg) + "   (" + driver.DiagHeadBoneSource + ")",
                        FieldTier.Advanced);

                    if (!BiomechanicalStateApplies())
                    {
                        FaceCueEditorDrawers.InfoBox(
                            "The rows below read the Biomechanical loop. Another engine is "
                            + "selected, so they are holding whatever the last Biomechanical "
                            + "frame left.", MessageType.Info, FieldTier.Advanced);
                        return;
                    }

                    Vector2 head = driver.DiagBiomechanicalHeadAimDeg;
                    Vector2 eye = driver.DiagBiomechanicalEyeAimDeg;

                    FaceCueEditorDrawers.ReadOnlyTextRow("Asked For (°)",
                        Pair(driver.DiagBiomechanicalDemandDeg), FieldTier.Advanced);


                    FaceCueEditorDrawers.ReadOnlyTextRow("Head Command (°)",
                        Pair(head) + "   (bounded by head + necks summed)",
                        FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Eye In Head (°)",
                        Pair(eye), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Gaze In Space (°)",
                        Pair(head + eye), FieldTier.Advanced);



                    FaceCueEditorDrawers.ReadOnlyTextRow("Knee Edge In Force (°)",
                        Pair(driver.DiagBiomechanicalKneeEdgeDeg), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Direction",
                        (driver.DiagBiomechanicalInboundAz ? "coming home" : "going out") + " / "
                        + (driver.DiagBiomechanicalInboundEl ? "coming home" : "going out"),
                        FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Changeover Blend",
                        Pair(driver.DiagBiomechanicalHandoffBlend), FieldTier.Expert);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Knee Drive (°)",
                        Pair(driver.DiagBiomechanicalKneeDriveDeg), FieldTier.Advanced);

                    FaceCueEditorDrawers.ReadOnlyTextRow("Regime",
                        (driver.DiagBiomechanicalRestRegime ? "near rest" : "tracking")
                        + (driver.DiagBiomechanicalModeFast
                            ? driver.DiagBiomechanicalShiftClass ? ", catching up (gaze shift)"
                                : ", catching up"
                            : ", smooth"),
                        FieldTier.Advanced);
                }),
                ref expanded, withLine: false, nested: true, cullKey: "InternalStateGazeAim");
            SetFold("InternalStateGazeAim", expanded);
        }


        void DrawInternalStateLanding(EyesDriver driver)
        {
            bool expanded = GetFold("InternalStateLanding", false);
            FaceCueEditorDrawers.Title("Landing The Gaze",
                "Paired values read horizontal, then vertical.", () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();

                    if (!BiomechanicalStateApplies())
                    {
                        FaceCueEditorDrawers.InfoBox(
                            "Biomechanical only.", MessageType.Info, FieldTier.Advanced);
                        return;
                    }

                    FaceCueEditorDrawers.ReadOnlyTextRow("Stage Running",
                        driver.DiagBiomechanicalSustainPhase, FieldTier.Advanced);

                    Vector2 endpoint = driver.DiagBiomechanicalLandingEndpointDeg;
                    Vector2 sustain = driver.DiagBiomechanicalSustainDeg;
                    FaceCueEditorDrawers.ReadOnlyTextRow("Aiming Head At (°)",
                        Pair(endpoint), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Command Reached (°)",
                        Pair(sustain), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Still To Cover (°)",
                        Pair(new Vector2(Mathf.Abs(endpoint.x - sustain.x),
                            Mathf.Abs(endpoint.y - sustain.y))), FieldTier.Advanced);
                }),
                ref expanded, withLine: false, nested: true, cullKey: "InternalStateLanding");
            SetFold("InternalStateLanding", expanded);
        }


        void DrawInternalStateRetreat(EyesDriver driver)
        {
            bool expanded = GetFold("InternalStateRetreat", false);
            FaceCueEditorDrawers.Title("Retreat To Comfort", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();

                    if (!BiomechanicalStateApplies())
                    {
                        FaceCueEditorDrawers.InfoBox(
                            "Biomechanical only.", MessageType.Info, FieldTier.Advanced);
                        return;
                    }

                    float headEl = driver.DiagBiomechanicalHeadAimDeg.y;


                    var comfort = driver.DiagBiomechanicalSustainAuthoring;
                    float cDown = comfort.HeadComfortDownAtBearingDeg;
                    float cUp = comfort.HeadComfortUpAtBearingDeg;
                    float over = headEl > cDown ? headEl - cDown
                        : headEl < -cUp ? -cUp - headEl
                        : 0f;

                    FaceCueEditorDrawers.ReadOnlyTextRow("Head Vertical (°)",
                        headEl.ToString("0.0", CultureInfo.InvariantCulture) + "   (comfort " + cDown.ToString("0.#", CultureInfo.InvariantCulture)
                        + " down / " + cUp.ToString("0.#", CultureInfo.InvariantCulture) + " up at this bearing, "
                        + "positive is nose-down)",
                        FieldTier.Advanced);

                    FaceCueEditorDrawers.ReadOnlyTextRow("Outside Comfort Region",
                        comfort.OutsideComfortRegion ? "yes (sideways included)" : "no",
                        FieldTier.Advanced);

                    FaceCueEditorDrawers.ReadOnlyTextRow("Outside Comfort By (°)",
                        over.ToString("0.0", CultureInfo.InvariantCulture), FieldTier.Advanced);
                }),
                ref expanded, withLine: false, nested: true, cullKey: "InternalStateRetreat");
            SetFold("InternalStateRetreat", expanded);
        }


        void DrawInternalStateLookShare(EyesDriver driver)
        {
            if (!FaceCueTierState.ShouldRender(FieldTier.DevOnly)) return;
            bool expanded = GetFold("InternalStateLookShare", false);
            FaceCueEditorDrawers.Title("Sharing The Look",
                "Paired values read horizontal, then vertical.", () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();

                    if (!BiomechanicalStateApplies())
                    {
                        FaceCueEditorDrawers.InfoBox(
                            "Biomechanical only.", MessageType.Info, FieldTier.DevOnly);
                        return;
                    }

                    GazeStrainClock clock = driver.DiagStrainClock;
                    GazeStrainPlan plan = driver.DiagStrainPlan;
                    FaceCueEditorDrawers.ReadOnlyTextRow("State", LookStateName(clock), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Since Landed (s)",
                        clock.Landed ? FormatSeconds(clock.SinceLandedSec) : "-", FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Settled (%)",
                        (clock.Settle01 * 100f).ToString("0", CultureInfo.InvariantCulture), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Worn (%)",
                        Pair(new Vector2(clock.WearSide, clock.WearVertical) * 100f), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Eased Off (%)",
                        Pair(new Vector2(clock.ComfortSide01, clock.ComfortVertical01) * 100f), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Effort",
                        plan.Price.ToString("0.00", CultureInfo.InvariantCulture), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Head Takes (°)",
                        Pair(new Vector2(plan.HeadAz, plan.HeadEl)), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Eyes Take (°)",
                        Pair(new Vector2(plan.EyeAz, plan.EyeEl)), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Body Takes (°)",
                        Pair(new Vector2(plan.TrunkAz, plan.TrunkEl)), FieldTier.DevOnly);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Off Target (°)",
                        Pair(new Vector2(plan.OffAz, plan.OffEl)), FieldTier.DevOnly);
                }),
                ref expanded, withLine: false, nested: true, cullKey: "InternalStateLookShare");
            SetFold("InternalStateLookShare", expanded);
        }

        static string LookStateName(in GazeStrainClock clock)
        {
            if (!clock.Landed) return "on its way";
            if (clock.ComfortSide01 > 0f || clock.ComfortVertical01 > 0f) return "easing off";
            if (clock.WearSide > 0f || clock.WearVertical > 0f) return "wearing";
            return clock.Settle01 < 1f ? "settling" : "held";
        }

        void DrawInternalStateSway(EyesDriver driver)
        {

            bool expanded = GetFold("InternalStateSway", false);
            FaceCueEditorDrawers.Title("Idle Head Sway",
                "Grouped values read vertical, horizontal, then side-tilt.", () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _liveReadout.NoteLiveRowDrawn();

                    FaceCueEditorDrawers.ReadOnlyTextRow("Next Postural Shift (s)",
                        FormatSeconds(driver.SecondsUntilNextPosturalShift), FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Shift Ramping",
                        driver.IsPosturalShiftRamping ? "yes" : "no", FieldTier.Advanced);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Sway Center (°)",
                        FormatDegrees(driver.SwayCenterDeg), FieldTier.Advanced);
                }),
                ref expanded, withLine: false, nested: true, cullKey: "InternalStateSway");
            SetFold("InternalStateSway", expanded);
        }



        static string FormatBlinkRate(float ratePerMinute) =>
            ratePerMinute > 0f
                ? ratePerMinute.ToString("F1", CultureInfo.InvariantCulture) + "  (30s window)"
                : "measuring";

        static string FormatSeconds(float seconds) =>
            float.IsPositiveInfinity(seconds)
                ? "not scheduled"
                : seconds.ToString("F2", CultureInfo.InvariantCulture);

        static string FormatUnit(float value) =>
            value.ToString("F2", CultureInfo.InvariantCulture);

        static string FormatDegrees(Vector3 degrees) =>
            degrees.x.ToString("F2", CultureInfo.InvariantCulture) + "  /  " +
            degrees.y.ToString("F2", CultureInfo.InvariantCulture) + "  /  " +
            degrees.z.ToString("F2", CultureInfo.InvariantCulture);

        void DrawComposition()
        {
            bool expanded = GetFold("Composition", false);
            FaceCueEditorDrawers.Section("Composition", ref expanded, () =>
            {
                FaceCueEditorDrawers.Title("Region Profiles", null, () =>
                {
                    FaceCueEditorDrawers.DrawerPropertyField(_lidsRegionProfile,   new GUIContent("Lids"));
                    FaceCueEditorDrawers.DrawerPropertyField(_squintRegionProfile, new GUIContent("Squint"));
                    FaceCueEditorDrawers.DrawerPropertyField(_pupilRegionProfile,  new GUIContent("Pupil"));
                    FaceCueEditorDrawers.DrawerPropertyField(_browRegionProfile,   new GUIContent("Brow"));
                }, gateOn: FieldTier.Expert);
            }, gateOn: FieldTier.Expert, helpKey: "eyesdriver.composition");
            SetFold("Composition", expanded);
        }

        #endregion

        #region Gizmos

        void DrawGizmos()
        {
            bool expanded = GetFold("Gizmos", false);
            FaceCueEditorDrawers.Section("Gizmos", ref expanded, () =>
            {
                FaceCueEditorDrawers.Title("Visibility", null, () =>
                    FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        FaceCueEditorDrawers.Field(_gizmoShowLabels,      "Show Labels",       FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gizmoShowNeckBones,   "Show Neck Bones",   FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gizmoShowBodyBones,   "Show Body Bones",   FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gizmoUnifiedEyeCone,  "Unified Eye Cone",  FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gizmoShowLightSensing, "Show Light Sensing", FieldTier.Expert);
                    }),
                    withLine: false, nested: true, gateOn: FieldTier.Expert);

                FaceCueEditorDrawers.Title("Aim Lines", null, () =>
                    FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        FaceCueEditorDrawers.Field(_gizmoShowActualAimLines,      "Show Actual Aim (yellow)",  FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gizmoShowDesiredAimLines,     "Show Desired Aim (cyan)",   FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gizmoShowBeforeJitterEyeLine, "Show Before-Jitter (eyes)", FieldTier.DevOnly);
                    }),
                    withLine: false, nested: true, gateOn: FieldTier.Expert);

                FaceCueEditorDrawers.Title("Sizing", null, () =>
                    FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        FaceCueEditorDrawers.Field(_gizmoLengthScale, "Length Scale (×)", FieldTier.Expert);
                    }),
                    withLine: false, nested: true, gateOn: FieldTier.Expert);

                FaceCueEditorDrawers.Title("Colors", null, () =>
                    FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        FaceCueEditorDrawers.Field(_gizmoColorActive,  "Biomechanical", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_gizmoColorCascade, "Simple",      FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_gizmoColorIdle,    "Idle",             FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_gizmoColorTarget,  "Target Marker",    FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_gizmoColorBodyFwd, "Body Forward",     FieldTier.DevOnly);
                    }),
                    withLine: false, nested: true, gateOn: FieldTier.DevOnly);
            }, gateOn: FieldTier.Expert, helpKey: "eyesdriver.gizmos");
            SetFold("Gizmos", expanded);
        }

        #endregion

        #region Fold state

        bool GetFold(string sectionKey, bool defaultValue)
            => FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), defaultValue);

        void SetFold(string sectionKey, bool expanded)
            => FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), expanded);

        int GetTab(string tabKey, int defaultIndex)
            => SessionState.GetInt(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".tab.", tabKey), defaultIndex);

        void SetTab(string tabKey, int index)
            => SessionState.SetInt(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".tab.", tabKey), index);

        #endregion

        #region Tab control





        void DrawTabGroup(string tabKey, string title, string[] labels,
            Action<int> body, bool defaultExpanded = false,
            FieldTier? gateOn = null, string helpKey = null, string[] tooltips = null)
        {
            string foldName = "TabGroup_" + tabKey;
            bool exp = GetFold(foldName, defaultExpanded);
            FaceCueEditorDrawers.Section(title, ref exp, () =>
            {
                int tab = GetTab(tabKey, 0);
                int picked = FaceCueEditorDrawers.TabbedBox(labels, tab, body, tooltips: tooltips);
                if (picked != tab) SetTab(tabKey, picked);
            }, nested: true, gateOn: gateOn, helpKey: helpKey);
            SetFold(foldName, exp);
        }

        #endregion
    }
}
#endif
