// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Integrations.CharacterCreator;
using Firecrest.Systems.FaceCue.Integrations.Vrm;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{








    [CustomEditor(typeof(FaceCueBrain))]
    [CanEditMultipleObjects]
    internal class FaceCueBrainEditor : UnityEditor.Editor
    {

        SerializedProperty _verboseProp;
        SerializedProperty _speakerContextProp;
        SerializedProperty _listenerContextProp;
        SerializedProperty _characterRootProp;
        SerializedProperty _characterUpRefProp;
        SerializedProperty _headBoneProp;
        SerializedProperty _oneClickCharacterIdProp;
        SerializedProperty _strainSourceProp;
        SerializedProperty _lightSourceProp;
        SerializedProperty _gazeTargetTrackingEnabledProp;
        SerializedProperty _stateAxesCombinerProp;
        SerializedProperty _stateAxesRampUpProp;
        SerializedProperty _stateAxesRampDownProp;


        SerializedProperty _coordinatedModeProp;
        SerializedProperty _solveThreadsProp;
        SerializedProperty _applyAtProp;
        SerializedProperty _lookTargetTimingProp;
        SerializedProperty _characterLookTargetTimingProp;
        SerializedProperty _reportConflictsProp;
        SerializedProperty _stepLossScopeProp;
        SerializedProperty _protectConsistentWriteTimingProp;



        [NonSerialized] List<FaceCueWiringCheck.Finding> _wiringFindings;
        [NonSerialized] bool _wiringScanned;
        [NonSerialized] int _wiringScannedVersion;
        [NonSerialized] FacialSolveSchedule _wiringScannedFor;
        SerializedProperty _calculationRateTierProp;
        SerializedProperty _customCalculationRateProp;
        SerializedProperty _outputRateTierProp;
        SerializedProperty _displayRateDivisorProp;
        SerializedProperty _customOutputRateProp;
        SerializedProperty _displaySmoothingProp;
        SerializedProperty _vrSmoothingRuleProp;
        SerializedProperty _vrSmoothingRangeProp;
        SerializedProperty _desktopSmoothingRangeProp;
        SerializedProperty _mobileSmoothingRangeProp;
        SerializedProperty _audioClockModeProp;
        SerializedProperty _audioClockLeadProp;
        SerializedProperty _timelineSoundFollowProp;
        SerializedProperty _timelineSoundReadingProp;
        SerializedProperty _timelineSoundSearchInPlayProp;
        SerializedProperty _timelineSoundSearchInRecordingsProp;
        SerializedProperty _keepTimelineSoundBuffersProp;
        SerializedProperty _holdBetweenStepsProp;
        SerializedProperty _frozenProp;
        SerializedProperty _freezeBlendMsProp;
        SerializedProperty _frozenPoseProp;
        SerializedProperty _visibilityFreezePoseProp;
        SerializedProperty _manualFreezePoseProp;
        SerializedProperty _seedModeProp;
        SerializedProperty _seedProp;
        SerializedProperty _visibilityFreezeEnabledProp;
        SerializedProperty _distanceRateEnabledProp;
        bool _visibilityFreezeExpanded = false;
        bool _distanceRateExpanded = false;
        SerializedProperty _reappearanceAnimationGuardProp;
        SerializedProperty _guardWatchesEveryCameraProp;
        SerializedProperty _guardCatchesLateCamerasProp;
        SerializedProperty _countMissesInReleaseProp;
        SerializedProperty _vrGuardFullRangeProp;
        SerializedProperty _desktopGuardFullRangeProp;
        SerializedProperty _mobileGuardFullRangeProp;
        SerializedProperty[] _headsetGuardRangeProps;
        SerializedProperty[] _desktopGuardRangeProps;
        SerializedProperty[] _mobileGuardRangeProps;
        Action<Rect> _headsetGuardRangeCells;
        Action<Rect> _desktopGuardRangeCells;
        Action<Rect> _mobileGuardRangeCells;
        bool _reappearanceGuardExpanded = false;
        SerializedProperty _visibilitySourceProp;
        SerializedProperty _visibilityFallbackChainProp;
        SerializedProperty _visibilityCamerasProp;
        SerializedProperty _invisibleFramesToFreezeProp;
        SerializedProperty _visibilityMarginProp;
        ThemedReorderableList _visibilityChainList;
        ThemedReorderableList _visibilityCamerasList;
        SerializedProperty _displayRateMinimumProp;
        SerializedProperty _displayRateMaximumProp;
        SerializedProperty _generatedFramesProp;
        SerializedProperty _applyToFrameCapsProp;
        SerializedProperty _frameDropsProp;
        SerializedProperty _calculationOnAdaptedRateProp;
        SerializedProperty _rateBandsProp;
        SerializedProperty _rateTableCalculationProp;
        SerializedProperty _floorEyesHzProp;
        SerializedProperty _floorBreathHzProp;
        SerializedProperty _floorProsodyHzProp;
        SerializedProperty _floorEmotionHzProp;
        SerializedProperty _trackingMotionThresholdProp;
        SerializedProperty _trackingMotionWindowProp;
        RatePolicyTableDrawer _rateTable;
        bool _rateFloorsExpanded = false;



        bool _referencesExpanded      = false;
        bool _facialTimestepExpanded  = false;
        bool _animatorCoexistExpanded = false;
        bool _driversExpanded         = true;
        bool _npcSetupExpanded        = true;


        bool _sharedRefsExpanded    = false;
        bool _sharedInputSourceExpanded = false;
        bool _behaviorExpanded      = true;
        bool _gazeStateExpanded     = false;
        bool _gazeStateReadoutExpanded = true;
        bool _mentalStateExpanded   = false;
        bool _mentalStateReadoutExpanded = false;
        bool _conversantStateExpanded = false;
        bool _clockRateExpanded     = false;
        bool _timestepSmoothingExpanded = false;
        bool _smoothingAdaptationExpanded = false;
        bool _variationExpanded     = false;
        bool _resolvedRateExpanded  = false;
        bool _clockAdaptationExpanded = false;
        bool _freezeAndThawExpanded = false;
        bool _audioClockExpanded    = false;
        bool _captureTimingExpanded = false;
        bool _optimisationStatusExpanded = false;
        bool _optimisationExpanded  = false;
        bool _solveScheduleExpanded = false;
        bool _conflictsExpanded     = false;
        bool _lookTargetTimingExpanded = false;
        bool _visibilityChainExpanded = false;
        bool _visibilityCamerasExpanded = false;
        bool _ownershipExpanded     = false;
        bool _coexistSmoothingExpanded  = false;
        bool _coexistBonesExpanded = false;
        bool _coexistBlendshapesExpanded = false;
        bool _animatedEyesExpanded  = false;
        bool _speechExpanded        = false;
        bool _prosodyExpanded       = false;
        bool _breathExpanded        = false;
        bool _breathCustomChestExpanded = false;
        bool _breathCustomAbdomenExpanded = false;
        bool _emotionExpanded       = false;
        bool _eyesExpanded          = false;


        bool _speechPickerExpanded;
        bool _prosodyPickerExpanded;
        bool _emotionPickerExpanded;
        bool _eyesPickerExpanded;




        readonly FaceCueInspectorLiveReadout _liveReadout = new FaceCueInspectorLiveReadout();
        readonly System.Text.StringBuilder _liveSignature = new System.Text.StringBuilder(256);






        readonly bool[] _driftSectionWasOpen = new bool[4];

        LibraryConflictResult KeptDrift(LibraryAlignmentChecker.DriftChannel channel, bool sectionOpen)
        {
            var brain = target as FaceCueBrain;
            int i = (int)channel;
            if (sectionOpen && !_driftSectionWasOpen[i])
            {
                LibraryAlignmentChecker.ForgetDrift(brain, channel);
                if (channel == LibraryAlignmentChecker.DriftChannel.Expression)
                    FaceCueBrainValidation.ForgetEmotionLibraryFindings();
                else if (channel == LibraryAlignmentChecker.DriftChannel.Eyes)
                {
                    FaceCueBrainValidation.ForgetBoneFrameCheck(brain != null ? brain.Eyes : null);
                    FaceCueBrainValidation.ForgetLookShapeCheck(brain != null ? brain.Eyes : null);
                }
            }
            _driftSectionWasOpen[i] = sectionOpen;
            return LibraryAlignmentChecker.KeptDriftFor(brain, channel);
        }


        bool _speechRefCueExpanded       = false;
        bool _speechRefAmplitudeExpanded = false;
        bool _speechRefNeuralExpanded    = false;


        bool _eyesEyeBonesExpanded   = false;
        bool _eyesHeadExpanded       = false;



        int _pendingDriverAdd = -1;
        static GUIStyle _indicatorChipStyle;

        static GUIStyle IndicatorChipStyle
        {
            get
            {
                if (_indicatorChipStyle == null)
                    _indicatorChipStyle = new GUIStyle(EditorStyles.miniLabel)
                    {
                        alignment = TextAnchor.MiddleCenter,
                    };
                return _indicatorChipStyle;
            }
        }


        SpeakerContext   _speaker;
        SpeechDriver  _speech;
        EmotionDriver _emotion;
        ProsodyDriver    _prosody;
        BreathDriver     _breath;
        EyesDriver       _eyes;
        FaceCueResolver  _resolver;


        SerializedObject _speakerSO;
        SerializedObject _speechSO;
        SerializedObject _emotionSO;
        SerializedObject _prosodySO;
        SerializedObject _breathSO;
        SerializedObject _eyesSO;
        SerializedObject _resolverSO;
        readonly OtherAnimationReadout _otherAnimationReadout = new OtherAnimationReadout();



        ThemedReorderableList _neckBonesList;
        ThemedReorderableList _bodyBonesList;
        ThemedReorderableList _breathCustomChestList;
        ThemedReorderableList _breathCustomAbdomenList;




        SerializedProperty _eyesAutoSetupNeckCount;
        SerializedProperty _eyesAutoSetupChestCount;
        SerializedProperty _eyesAutoSetupWaistCount;
        SerializedProperty _eyesAutoSetupCervicalYawDeg;
        SerializedProperty _eyesAutoSetupCervicalPitchDownDeg;
        SerializedProperty _eyesAutoSetupCervicalPitchUpDeg;
        SerializedProperty _eyesAutoSetupChainPreset;
        SerializedProperty _eyesLeftEyeBoneProp;
        SerializedProperty _eyesRightEyeBoneProp;
        bool _eyesAutoSetupExpanded;



        bool _eyesNeckBonesExpanded = false;
        bool _eyesBodyBonesExpanded = false;



        bool _eyesNeckBonesListExpanded = true;
        bool _eyesBodyBonesListExpanded = true;



        bool _renderersExpanded = false;
        bool _catalogueRowsExpanded = false;
        readonly BlendshapeCatalogueSectionGUI.Cache _catalogueCache = new BlendshapeCatalogueSectionGUI.Cache();




        UnityEngine.Object _lastCharacterRoot;
        bool _characterRootSeen;





        void OnEnable()
        {
            _verboseProp         = serializedObject.FindProperty("_verbose");
            _speakerContextProp  = serializedObject.FindProperty("_speakerContext");
            _listenerContextProp = serializedObject.FindProperty("_listenerContext");
            _characterRootProp   = serializedObject.FindProperty("_characterRoot");
            _characterUpRefProp  = serializedObject.FindProperty("_characterUpReference");
            _headBoneProp        = serializedObject.FindProperty("_headBone");
            _oneClickCharacterIdProp      = serializedObject.FindProperty("_oneClickCharacterId");
            _strainSourceProp             = serializedObject.FindProperty("_strainSource");
            _lightSourceProp              = serializedObject.FindProperty("_lightSource");
            _gazeTargetTrackingEnabledProp = serializedObject.FindProperty("_gazeTargetTrackingEnabled");
            _stateAxesCombinerProp        = serializedObject.FindProperty("_stateAxes._arousalCombiner");
            _stateAxesRampUpProp          = serializedObject.FindProperty("_stateAxes._defaultRampUpSeconds");
            _stateAxesRampDownProp        = serializedObject.FindProperty("_stateAxes._defaultRampDownSeconds");

            _coordinatedModeProp          = serializedObject.FindProperty("_coordinatedMode");
            _solveThreadsProp             = serializedObject.FindProperty("_solveThreads");
            _applyAtProp                  = serializedObject.FindProperty("_applyAt");
            _lookTargetTimingProp         = serializedObject.FindProperty("_lookTargetTiming");
            _characterLookTargetTimingProp = serializedObject.FindProperty("_characterLookTargetTiming");
            _reportConflictsProp          = serializedObject.FindProperty("_reportConflicts");
            _stepLossScopeProp            = serializedObject.FindProperty("_stepLossScope");
            _protectConsistentWriteTimingProp = serializedObject.FindProperty("_protectConsistentWriteTiming");
            _calculationRateTierProp      = serializedObject.FindProperty("_calculationRateTier");
            _customCalculationRateProp    = serializedObject.FindProperty("_customCalculationRate");
            _outputRateTierProp           = serializedObject.FindProperty("_outputRateTier");
            _displayRateDivisorProp       = serializedObject.FindProperty("_displayRateDivisor");
            _customOutputRateProp         = serializedObject.FindProperty("_customOutputRate");
            _displaySmoothingProp         = serializedObject.FindProperty("_displaySmoothingMode");
            _vrSmoothingRuleProp          = serializedObject.FindProperty("_vrSmoothingRule");
            _vrSmoothingRangeProp         = serializedObject.FindProperty("_vrSmoothingRange");
            _desktopSmoothingRangeProp    = serializedObject.FindProperty("_desktopSmoothingRange");
            _mobileSmoothingRangeProp     = serializedObject.FindProperty("_mobileSmoothingRange");
            _headsetRangeProps            = new[] { _vrSmoothingRangeProp };
            _desktopRangeProps            = new[] { _desktopSmoothingRangeProp };
            _mobileRangeProps             = new[] { _mobileSmoothingRangeProp };
            _audioClockModeProp           = serializedObject.FindProperty("_audioClockMode");
            _audioClockLeadProp           = serializedObject.FindProperty("_audioClockLead");
            _timelineSoundFollowProp      = serializedObject.FindProperty("_timelineSoundFollow");
            _timelineSoundReadingProp     = serializedObject.FindProperty("_timelineSoundReading");
            _timelineSoundSearchInPlayProp       = serializedObject.FindProperty("_timelineSoundSearchInPlay");
            _timelineSoundSearchInRecordingsProp = serializedObject.FindProperty("_timelineSoundSearchInRecordings");
            _keepTimelineSoundBuffersProp        = serializedObject.FindProperty("_keepTimelineSoundBuffers");
            _holdBetweenStepsProp         = serializedObject.FindProperty("_holdBetweenSteps");
            _frozenProp                   = serializedObject.FindProperty("_frozen");
            _freezeBlendMsProp            = serializedObject.FindProperty("_freezeBlendMs");
            _frozenPoseProp               = serializedObject.FindProperty("_frozenPose");
            _visibilityFreezePoseProp     = serializedObject.FindProperty("_visibilityFreezePose");
            _manualFreezePoseProp         = serializedObject.FindProperty("_manualFreezePose");
            _seedModeProp                = serializedObject.FindProperty("_seedMode");
            _seedProp                     = serializedObject.FindProperty("_seed");
            _visibilityFreezeEnabledProp  = serializedObject.FindProperty("_visibilityFreezeEnabled");
            _distanceRateEnabledProp      = serializedObject.FindProperty("_distanceRateEnabled");
            _visibilitySourceProp         = serializedObject.FindProperty("_visibilitySource");
            _visibilityFallbackChainProp  = serializedObject.FindProperty("_visibilityFallbackChain");
            _visibilityCamerasProp        = serializedObject.FindProperty("_visibilityCameras");
            _invisibleFramesToFreezeProp  = serializedObject.FindProperty("_invisibleFramesToFreeze");
            _visibilityMarginProp         = serializedObject.FindProperty("_visibilityMargin");
            _reappearanceAnimationGuardProp = serializedObject.FindProperty("_reappearanceAnimationGuard");
            _guardWatchesEveryCameraProp  = serializedObject.FindProperty("_guardWatchesEveryCameraWhenUntagged");
            _guardCatchesLateCamerasProp  = serializedObject.FindProperty("_guardCatchesLateCameras");
            _countMissesInReleaseProp     = serializedObject.FindProperty("_countMissedReappearancesInReleaseBuilds");
            _vrGuardFullRangeProp         = serializedObject.FindProperty("_vrGuardFullRange");
            _desktopGuardFullRangeProp    = serializedObject.FindProperty("_desktopGuardFullRange");
            _mobileGuardFullRangeProp     = serializedObject.FindProperty("_mobileGuardFullRange");
            _headsetGuardRangeProps       = new[] { _vrGuardFullRangeProp };
            _desktopGuardRangeProps       = new[] { _desktopGuardFullRangeProp };
            _mobileGuardRangeProps        = new[] { _mobileGuardFullRangeProp };
            _displayRateMinimumProp       = serializedObject.FindProperty("_displayRateMinimum");
            _displayRateMaximumProp       = serializedObject.FindProperty("_displayRateMaximum");
            _generatedFramesProp          = serializedObject.FindProperty("_generatedFrames");
            _applyToFrameCapsProp         = serializedObject.FindProperty("_applyToFrameCaps");
            _frameDropsProp               = serializedObject.FindProperty("_frameDrops");
            _calculationOnAdaptedRateProp = serializedObject.FindProperty("_calculationOnAdaptedRate");
            _rateBandsProp                = serializedObject.FindProperty("_rateBands");
            _rateTableCalculationProp     = serializedObject.FindProperty("_rateTableCalculation");
            _floorEyesHzProp              = serializedObject.FindProperty("_floorEyesHz");
            _floorBreathHzProp            = serializedObject.FindProperty("_floorBreathHz");
            _floorProsodyHzProp           = serializedObject.FindProperty("_floorProsodyHz");
            _floorEmotionHzProp           = serializedObject.FindProperty("_floorEmotionHz");
            _trackingMotionThresholdProp  = serializedObject.FindProperty("_trackingMotionThreshold");
            _trackingMotionWindowProp     = serializedObject.FindProperty("_trackingMotionWindow");
            BuildVisibilityLists();
            if (_rateBandsProp != null && _rateBandsProp.isArray)
                _rateTable = new RatePolicyTableDrawer(serializedObject, _rateBandsProp);

            ResolvePeers();
            FaceCueTierState.OnChanged += Repaint;
        }

        void OnDisable()
        {
            FaceCueTierState.OnChanged -= Repaint;
            ReleasePeers();
        }

        void ResolvePeers()
        {
            ReleasePeers();
            var brain = target as FaceCueBrain;
            if (brain == null) return;

            _speaker  = brain.GetComponent<SpeakerContext>();
            _speech   = brain.GetComponent<SpeechDriver>();
            _emotion  = brain.GetComponent<EmotionDriver>();
            _prosody  = brain.GetComponent<ProsodyDriver>();
            _breath   = brain.GetComponent<BreathDriver>();
            _eyes     = brain.GetComponent<EyesDriver>();
            _resolver = brain.GetComponent<FaceCueResolver>();

            if (_speaker  != null) _speakerSO  = new SerializedObject(_speaker);
            if (_speech   != null) _speechSO   = new SerializedObject(_speech);
            if (_emotion  != null) _emotionSO  = new SerializedObject(_emotion);
            if (_prosody  != null) _prosodySO  = new SerializedObject(_prosody);
            if (_breath   != null) _breathSO   = new SerializedObject(_breath);
            if (_eyes     != null) _eyesSO     = new SerializedObject(_eyes);
            if (_resolver != null) _resolverSO = new SerializedObject(_resolver);

            BuildBoneLists();
        }

        void BuildBoneLists()
        {
            _neckBonesList = null;
            _bodyBonesList = null;
            _eyesAutoSetupNeckCount = null;
            _eyesAutoSetupChestCount = null;
            _eyesAutoSetupWaistCount = null;
            _eyesAutoSetupCervicalYawDeg = null;
            _eyesAutoSetupCervicalPitchDownDeg = null;
            _eyesAutoSetupCervicalPitchUpDeg = null;
            _eyesAutoSetupChainPreset = null;




            _breathCustomChestList = null;
            _breathCustomAbdomenList = null;
            if (_breathSO != null)
            {
                var chestProp = _breathSO.FindProperty("_customChestBones");
                if (chestProp != null && chestProp.isArray)
                    _breathCustomChestList = new ThemedReorderableList(_breathSO, chestProp,
                        title: null, tier: FieldTier.Basic, allowAddRemove: true,
                        minCount: BreathDriver.MinCounterRotationBones);

                var abdomenProp = _breathSO.FindProperty("_customAbdomenBones");
                if (abdomenProp != null && abdomenProp.isArray)
                    _breathCustomAbdomenList = new ThemedReorderableList(_breathSO, abdomenProp,
                        title: null, tier: FieldTier.Basic, allowAddRemove: true,
                        minCount: BreathDriver.MinCounterRotationBones);
            }

            if (_eyesSO == null) return;




            var neckProp = _eyesSO.FindProperty("_neckBones");
            if (neckProp != null && neckProp.isArray)
                _neckBonesList = new ThemedReorderableList(_eyesSO, neckProp,
                    title: null, tier: FieldTier.Basic);

            var bodyProp = _eyesSO.FindProperty("_bodyBones");
            if (bodyProp != null && bodyProp.isArray)
                _bodyBonesList = new ThemedReorderableList(_eyesSO, bodyProp,
                    title: null, tier: FieldTier.Basic);

            _eyesAutoSetupNeckCount      = _eyesSO.FindProperty("_autoSetupNeckCount");
            _eyesAutoSetupChestCount     = _eyesSO.FindProperty("_autoSetupChestCount");
            _eyesAutoSetupWaistCount     = _eyesSO.FindProperty("_autoSetupWaistCount");
            _eyesAutoSetupCervicalYawDeg = _eyesSO.FindProperty("_autoSetupCervicalYawDeg");
            _eyesAutoSetupCervicalPitchDownDeg = _eyesSO.FindProperty("_autoSetupCervicalPitchDownDeg");
            _eyesAutoSetupCervicalPitchUpDeg   = _eyesSO.FindProperty("_autoSetupCervicalPitchUpDeg");
            _eyesAutoSetupChainPreset = _eyesSO.FindProperty("_autoSetupChainPreset");
            _eyesLeftEyeBoneProp         = _eyesSO.FindProperty("_leftEyeBone");
            _eyesRightEyeBoneProp        = _eyesSO.FindProperty("_rightEyeBone");
        }

        void ReleasePeers()
        {
            _speakerSO  = null;
            _speechSO   = null;
            _emotionSO  = null;
            _prosodySO  = null;
            _breathSO   = null;
            _eyesSO     = null;
            _resolverSO = null;
            _neckBonesList = null;
            _bodyBonesList = null;
            _breathCustomChestList = null;
            _breathCustomAbdomenList = null;
        }

        bool PeersStaleAgainst(FaceCueBrain brain)
        {
            return _speech   != brain.GetComponent<SpeechDriver>()
                || _emotion  != brain.GetComponent<EmotionDriver>()
                || _prosody  != brain.GetComponent<ProsodyDriver>()
                || _breath   != brain.GetComponent<BreathDriver>()
                || _eyes     != brain.GetComponent<EyesDriver>()
                || _speaker  != brain.GetComponent<SpeakerContext>()
                || _resolver != brain.GetComponent<FaceCueResolver>();
        }

        void UpdatePeerSOs()
        {
            _speakerSO?.Update();
            _speechSO?.Update();
            _emotionSO?.Update();
            _prosodySO?.Update();
            _breathSO?.Update();
            _eyesSO?.Update();
            _resolverSO?.Update();
        }

        void ApplyPeerSOs()
        {
            _speakerSO?.ApplyModifiedProperties();
            _speechSO?.ApplyModifiedProperties();
            _emotionSO?.ApplyModifiedProperties();
            _prosodySO?.ApplyModifiedProperties();
            _breathSO?.ApplyModifiedProperties();
            _eyesSO?.ApplyModifiedProperties();
            _resolverSO?.ApplyModifiedProperties();
        }









        readonly Dictionary<string, string> _foldKeys = new Dictionary<string, string>(64);

        string FoldKey(string name)
        {
            if (!_foldKeys.TryGetValue(name, out string key))
            {
                key = "FaceCueEditor.Brain." + target.GetInstanceKey() + "." + name;
                _foldKeys.Add(name, key);
            }
            return key;
        }

        bool LoadFold(string name, bool current) => FaceCueSectionState.GetFold(FoldKey(name), current);

        void SaveFold(string name, bool expanded) => FaceCueSectionState.SetFold(FoldKey(name), expanded);

        void LoadFolds()
        {
            _visibilityFreezeExpanded = LoadFold("VisibilityFreeze", _visibilityFreezeExpanded);
            _reappearanceGuardExpanded = LoadFold("ReappearanceGuard", _reappearanceGuardExpanded);
            _distanceRateExpanded = LoadFold("DistanceRate", _distanceRateExpanded);
            _rateFloorsExpanded = LoadFold("RateFloors", _rateFloorsExpanded);
            _referencesExpanded = LoadFold("References", _referencesExpanded);
            _facialTimestepExpanded = LoadFold("FacialTimestep", _facialTimestepExpanded);
            _animatorCoexistExpanded = LoadFold("AnimatorCoexist", _animatorCoexistExpanded);
            _driversExpanded = LoadFold("Drivers", _driversExpanded);
            _npcSetupExpanded = LoadFold("NpcSetup", _npcSetupExpanded);
            _sharedRefsExpanded = LoadFold("SharedRefs", _sharedRefsExpanded);
            _sharedInputSourceExpanded = LoadFold("SharedInputSource", _sharedInputSourceExpanded);
            _behaviorExpanded = LoadFold("Behavior", _behaviorExpanded);
            _gazeStateExpanded = LoadFold("GazeState", _gazeStateExpanded);
            _gazeStateReadoutExpanded = LoadFold("GazeStateReadout", _gazeStateReadoutExpanded);
            _mentalStateExpanded = LoadFold("MentalState", _mentalStateExpanded);
            _mentalStateReadoutExpanded = LoadFold("MentalStateReadout", _mentalStateReadoutExpanded);
            _conversantStateExpanded = LoadFold("ConversantState", _conversantStateExpanded);
            _clockRateExpanded = LoadFold("ClockRate", _clockRateExpanded);
            _timestepSmoothingExpanded = LoadFold("TimestepSmoothing", _timestepSmoothingExpanded);
            _smoothingAdaptationExpanded = LoadFold("SmoothingAdaptation", _smoothingAdaptationExpanded);
            _variationExpanded = LoadFold("Variation", _variationExpanded);
            _resolvedRateExpanded = LoadFold("ResolvedRate", _resolvedRateExpanded);
            _clockAdaptationExpanded = LoadFold("ClockAdaptation", _clockAdaptationExpanded);
            _freezeAndThawExpanded = LoadFold("FreezeAndThaw", _freezeAndThawExpanded);
            _audioClockExpanded = LoadFold("AudioClock", _audioClockExpanded);
            _captureTimingExpanded = LoadFold("CaptureTiming", _captureTimingExpanded);
            _optimisationStatusExpanded = LoadFold("OptimisationStatus", _optimisationStatusExpanded);
            _optimisationExpanded = LoadFold("Optimisation", _optimisationExpanded);
            _visibilityChainExpanded = LoadFold("VisibilityChain", _visibilityChainExpanded);
            _visibilityCamerasExpanded = LoadFold("VisibilityCameras", _visibilityCamerasExpanded);
            _ownershipExpanded = LoadFold("Ownership", _ownershipExpanded);
            _coexistSmoothingExpanded = LoadFold("CoexistSmoothing", _coexistSmoothingExpanded);
            _coexistBonesExpanded = LoadFold("CoexistBones", _coexistBonesExpanded);
            _coexistBlendshapesExpanded = LoadFold("CoexistBlendshapes", _coexistBlendshapesExpanded);
            _animatedEyesExpanded = LoadFold("AnimatedEyes", _animatedEyesExpanded);
            _speechExpanded = LoadFold("Speech", _speechExpanded);
            _prosodyExpanded = LoadFold("Prosody", _prosodyExpanded);
            _breathExpanded = LoadFold("Breath", _breathExpanded);
            _breathCustomChestExpanded = LoadFold("BreathCustomChest", _breathCustomChestExpanded);
            _breathCustomAbdomenExpanded = LoadFold("BreathCustomAbdomen", _breathCustomAbdomenExpanded);
            _emotionExpanded = LoadFold("Emotion", _emotionExpanded);
            _eyesExpanded = LoadFold("Eyes", _eyesExpanded);
            _speechPickerExpanded = LoadFold("SpeechPicker", _speechPickerExpanded);
            _prosodyPickerExpanded = LoadFold("ProsodyPicker", _prosodyPickerExpanded);
            _emotionPickerExpanded = LoadFold("EmotionPicker", _emotionPickerExpanded);
            _eyesPickerExpanded = LoadFold("EyesPicker", _eyesPickerExpanded);
            _speechRefCueExpanded = LoadFold("SpeechRefCue", _speechRefCueExpanded);
            _speechRefAmplitudeExpanded = LoadFold("SpeechRefAmplitude", _speechRefAmplitudeExpanded);
            _speechRefNeuralExpanded = LoadFold("SpeechRefNeural", _speechRefNeuralExpanded);
            _eyesEyeBonesExpanded = LoadFold("EyesEyeBones", _eyesEyeBonesExpanded);
            _eyesHeadExpanded = LoadFold("EyesHead", _eyesHeadExpanded);
            _eyesAutoSetupExpanded = LoadFold("EyesAutoSetup", _eyesAutoSetupExpanded);
            _eyesNeckBonesExpanded = LoadFold("EyesNeckBones", _eyesNeckBonesExpanded);
            _eyesBodyBonesExpanded = LoadFold("EyesBodyBones", _eyesBodyBonesExpanded);
            _eyesNeckBonesListExpanded = LoadFold("EyesNeckBonesList", _eyesNeckBonesListExpanded);
            _eyesBodyBonesListExpanded = LoadFold("EyesBodyBonesList", _eyesBodyBonesListExpanded);
            _renderersExpanded = LoadFold("Renderers", _renderersExpanded);
            _catalogueRowsExpanded = LoadFold("CatalogueRows", _catalogueRowsExpanded);
        }

        void SaveFolds()
        {
            SaveFold("VisibilityFreeze", _visibilityFreezeExpanded);
            SaveFold("ReappearanceGuard", _reappearanceGuardExpanded);
            SaveFold("DistanceRate", _distanceRateExpanded);
            SaveFold("RateFloors", _rateFloorsExpanded);
            SaveFold("References", _referencesExpanded);
            SaveFold("FacialTimestep", _facialTimestepExpanded);
            SaveFold("AnimatorCoexist", _animatorCoexistExpanded);
            SaveFold("Drivers", _driversExpanded);
            SaveFold("NpcSetup", _npcSetupExpanded);
            SaveFold("SharedRefs", _sharedRefsExpanded);
            SaveFold("SharedInputSource", _sharedInputSourceExpanded);
            SaveFold("Behavior", _behaviorExpanded);
            SaveFold("GazeState", _gazeStateExpanded);
            SaveFold("GazeStateReadout", _gazeStateReadoutExpanded);
            SaveFold("MentalState", _mentalStateExpanded);
            SaveFold("MentalStateReadout", _mentalStateReadoutExpanded);
            SaveFold("ConversantState", _conversantStateExpanded);
            SaveFold("ClockRate", _clockRateExpanded);
            SaveFold("TimestepSmoothing", _timestepSmoothingExpanded);
            SaveFold("SmoothingAdaptation", _smoothingAdaptationExpanded);
            SaveFold("Variation", _variationExpanded);
            SaveFold("ResolvedRate", _resolvedRateExpanded);
            SaveFold("ClockAdaptation", _clockAdaptationExpanded);
            SaveFold("FreezeAndThaw", _freezeAndThawExpanded);
            SaveFold("AudioClock", _audioClockExpanded);
            SaveFold("CaptureTiming", _captureTimingExpanded);
            SaveFold("OptimisationStatus", _optimisationStatusExpanded);
            SaveFold("Optimisation", _optimisationExpanded);
            SaveFold("VisibilityChain", _visibilityChainExpanded);
            SaveFold("VisibilityCameras", _visibilityCamerasExpanded);
            SaveFold("Ownership", _ownershipExpanded);
            SaveFold("CoexistSmoothing", _coexistSmoothingExpanded);
            SaveFold("CoexistBones", _coexistBonesExpanded);
            SaveFold("CoexistBlendshapes", _coexistBlendshapesExpanded);
            SaveFold("AnimatedEyes", _animatedEyesExpanded);
            SaveFold("Speech", _speechExpanded);
            SaveFold("Prosody", _prosodyExpanded);
            SaveFold("Breath", _breathExpanded);
            SaveFold("BreathCustomChest", _breathCustomChestExpanded);
            SaveFold("BreathCustomAbdomen", _breathCustomAbdomenExpanded);
            SaveFold("Emotion", _emotionExpanded);
            SaveFold("Eyes", _eyesExpanded);
            SaveFold("SpeechPicker", _speechPickerExpanded);
            SaveFold("ProsodyPicker", _prosodyPickerExpanded);
            SaveFold("EmotionPicker", _emotionPickerExpanded);
            SaveFold("EyesPicker", _eyesPickerExpanded);
            SaveFold("SpeechRefCue", _speechRefCueExpanded);
            SaveFold("SpeechRefAmplitude", _speechRefAmplitudeExpanded);
            SaveFold("SpeechRefNeural", _speechRefNeuralExpanded);
            SaveFold("EyesEyeBones", _eyesEyeBonesExpanded);
            SaveFold("EyesHead", _eyesHeadExpanded);
            SaveFold("EyesAutoSetup", _eyesAutoSetupExpanded);
            SaveFold("EyesNeckBones", _eyesNeckBonesExpanded);
            SaveFold("EyesBodyBones", _eyesBodyBonesExpanded);
            SaveFold("EyesNeckBonesList", _eyesNeckBonesListExpanded);
            SaveFold("EyesBodyBonesList", _eyesBodyBonesListExpanded);
            SaveFold("Renderers", _renderersExpanded);
            SaveFold("CatalogueRows", _catalogueRowsExpanded);
        }



        private static readonly GUIContent BrainDocumentationLabel =
            new GUIContent("Documentation", "Opens the FaceCue Brain's documentation page in your browser.");
        private const string BrainHelpUrl = "https://facecue.net/help/brain";
        private const float LinkRowTopSpacing = 6f;



        void DrawFaceComing(FaceCueBrain brain)
        {
            string note = FaceComingNote(brain);
            if (note == null) return;
            FaceCueEditorDrawers.InfoBox(note, MessageType.Info);
            _liveReadout.NoteLiveRowDrawn();
        }

        static string FaceComingNote(FaceCueBrain brain)
        {
            if (!Application.isPlaying || brain == null) return null;
            string builder = brain.FaceComingBuilder;
            return builder == null ? null
                : builder + " is still building this character's face. A line started now starts on a still face, and the face " +
                  "joins the line once it is built.";
        }

        private static void DrawLinkRow()
        {
            FaceCueThemer th = FaceCueEditorDrawers.Themer;
            GUILayout.Space(LinkRowTopSpacing);
            float h = FaceCueLinkRow.Height(th);
            Rect row = GUILayoutUtility.GetRect(1f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
            FaceCueLinkRow.Draw(row, th, BrainDocumentationLabel, BrainHelpUrl);
        }





        public override void OnInspectorGUI()
        {

            var brain = target as FaceCueBrain;
            if (brain != null && PeersStaleAgainst(brain))
            {


                ResolvePeers();
                _liveReadout.Invalidate();
            }

            serializedObject.Update();
            UpdatePeerSOs();

            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                LoadFolds();

                FaceCueEditorDrawers.WindowHeader("FaceCue Brain",
                    "Central setup for this character, wiring the parts and mirroring every driver in one place");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    if (_verboseProp != null)
                        FaceCueEditorDrawers.Field(_verboseProp, "Verbose", FieldTier.Expert);

                    DrawFaceComing(brain);
                    DrawFacialTimestep();
                    DrawAnimatorCoexistence();
                    DrawDriversReadout();
                    DrawBehavior();
                    DrawNpcSetup();
                });

                DrawLinkRow();
            }
            finally
            {

                SaveFolds();
                FaceCueEditorDrawers.EndThemedInspector();
            }

            ApplyPeerSOs();
            serializedObject.ApplyModifiedProperties();



            _liveReadout.CommitOnRepaint();

            FlushPendingDriverAdd();
        }












        public override bool RequiresConstantRepaint()
        {
            if (targets.Length != 1) return false;

            var brain = target as FaceCueBrain;
            if (brain == null || !FaceCueEditorDrawers.IsComponentExpanded(brain)) return false;
            if (!_liveReadout.DrewLiveRowsLastRepaint) return false;

            if (_liveReadout.DueForSample) _liveReadout.Sample(ComposeLiveSignature(brain));
            return _liveReadout.ChangePending;
        }







        bool ResolvedRateGroupVisible =>
            Application.isPlaying && _facialTimestepExpanded && _clockRateExpanded
            && _resolvedRateExpanded
            && _coordinatedModeProp != null && _coordinatedModeProp.boolValue;

        bool OptimisationStatusVisible =>
            Application.isPlaying && _facialTimestepExpanded && _optimisationExpanded
            && _optimisationStatusExpanded
            && _coordinatedModeProp != null && _coordinatedModeProp.boolValue;

        bool ReappearanceGuardRowsVisible =>
            Application.isPlaying && _animatorCoexistExpanded && _reappearanceGuardExpanded
            && _coordinatedModeProp != null && _coordinatedModeProp.boolValue
            && FaceCueTierState.ShouldRender(FieldTier.Advanced);

        bool SmoothingNoteVisible =>
            Application.isPlaying && _facialTimestepExpanded && _timestepSmoothingExpanded
            && _coordinatedModeProp != null && _coordinatedModeProp.boolValue;

        bool SharedInputStatusVisible => Application.isPlaying && _sharedInputSourceExpanded;

        bool MentalStateReadoutVisible =>
            _behaviorExpanded && _mentalStateExpanded && _mentalStateReadoutExpanded;

        bool ConversantStateRowVisible =>
            _behaviorExpanded && _conversantStateExpanded;

        bool GazeStateRowsVisible =>
            _behaviorExpanded && _gazeStateExpanded && _gazeStateReadoutExpanded;





        string ComposeLiveSignature(FaceCueBrain brain)
        {
            _liveSignature.Clear();
            _liveSignature.Append(FaceComingNote(brain)).Append('|');

            if (ResolvedRateGroupVisible)
                _liveSignature.Append(BuildConfiguredLine(brain)).Append('|')
                    .Append(BuildAdaptedLine(brain)).Append('|')
                    .Append(BuildAdaptedByLine(brain)).Append('|')
                    .Append(BuildFreezeStateLine(brain)).Append('|');

            if (OptimisationStatusVisible)
                _liveSignature.Append(BuildVisibilityLine(brain)).Append('|')
                    .Append(BuildDistanceLine(brain)).Append('|')
                    .Append(BuildReasonLine(brain)).Append('|')
                    .Append(BuildActivityLine(brain)).Append('|')
                    .Append(BuildLastChangeLine(brain)).Append('|');

            if (ReappearanceGuardRowsVisible)
                _liveSignature.Append(BuildReappearanceGuardLine(brain)).Append('|')
                    .Append(brain.ReappearanceGuardActing).Append('|')
                    .Append(brain.MissedReappearances).Append('|')
                    .Append(brain.GuardForcedCulledFrames).Append('|')
                    .Append(ReappearanceGuardWarning(brain)).Append('|');

            if (SmoothingNoteVisible)
                _liveSignature.Append(BuildDisplaySmoothingConflictNote()).Append('|');

            if (SharedInputStatusVisible)
                AppendSharedInputStatusSignature(brain);

            if (MentalStateReadoutVisible)
            {
                var axes = brain.StateAxes;
                _liveSignature
                    .Append(FormatAxis(axes.CognitiveLoad)).Append(',')
                    .Append(FormatAxis(axes.Awkwardness)).Append(',')
                    .Append(FormatAxis(axes.TurnTaking)).Append(',')
                    .Append(FormatAxis(axes.Agitation)).Append(',')
                    .Append(FormatAxis(axes.Excitement)).Append(',')
                    .Append(ArousalReadoutLabel(axes.Combiner)).Append(',')
                    .Append(FormatAxis(axes.Arousal));
            }

            if (ConversantStateRowVisible)
            {
                _liveSignature.Append('|').Append(FormatConversantState(brain.CurrentSpeechMode));



                if (brain.IsProducingSpeechOverridePresent)
                    _liveSignature.Append(',').Append(FormatOwnerRoute(
                        brain.ProducingSpeechOverrideOwnerKind,
                        brain.ProducingSpeechOverrideOwner));
            }

            if (GazeStateRowsVisible)
            {
                _liveSignature.Append('|').Append(FormatAimingState(brain))
                    .Append(',').Append(FormatLookTarget(brain));



                EyesDriver eyes = brain.Eyes;
                if (eyes != null
                    && eyes.ChainDistributionMode == EyesDriver.ChainDistribution.Biomechanical)
                    _liveSignature.Append(',').Append(FormatGazeBody(eyes))
                        .Append(',').Append(FormatGazeReason(eyes));
            }

            return _liveSignature.ToString();
        }




        void AppendSharedInputStatusSignature(FaceCueBrain brain)
        {
            if (brain.IsLookTargetOverridePresent)
            {
                Transform effective = brain.CurrentLookTarget;
                _liveSignature
                    .Append(effective != null ? effective.name : "None").Append(',')
                    .Append(FormatOwnerRoute(
                        brain.LookTargetOverrideOwnerKind, brain.LookTargetOverrideOwner)).Append(',')
                    .Append(brain.GazeTargetTrackingEnabled).Append(',')
                    .Append(brain.IsActivelyTracking).Append('|');
            }

            if (brain.IsListeningToSpeakerOverridePresent
                || brain.IsWaitingForPlayerResponseOverridePresent)
            {
                _liveSignature
                    .Append(brain.IsListeningToSpeaker).Append(',')
                    .Append(FormatOwnerRoute(
                        brain.ListeningToSpeakerOverrideOwnerKind,
                        brain.ListeningToSpeakerOverrideOwner)).Append(',')
                    .Append(brain.IsWaitingForPlayerResponse).Append(',')
                    .Append(FormatOwnerRoute(
                        brain.WaitingForPlayerResponseOverrideOwnerKind,
                        brain.WaitingForPlayerResponseOverrideOwner)).Append('|');
            }

            if (brain.IsRespiratoryStrainOverridePresent || brain.IsOcularStrainOverridePresent)
            {
                IStrainSource source = brain.StrainSource;
                _liveSignature
                    .Append(FormatStrainStatus(
                        brain.RespiratoryStrain,
                        brain.RespiratoryStrainOverrideOwnerKind,
                        brain.RespiratoryStrainOverrideOwner,
                        source)).Append(',')
                    .Append(FormatStrainStatus(
                        brain.OcularStrain,
                        brain.OcularStrainOverrideOwnerKind,
                        brain.OcularStrainOverrideOwner,
                        source)).Append('|');
            }

            if (brain.IsSceneLuminanceOverridePresent)
                _liveSignature.Append(FormatLightStatus(brain)).Append('|');
        }





        void DrawBrainReferences()
        {
            FaceCueEditorDrawers.Section("Conversant Components", ref _referencesExpanded, () =>
            {
                FaceCueEditorDrawers.Field(_speakerContextProp,  "Speaker Context",  FieldTier.Basic);
                FaceCueEditorDrawers.Field(_listenerContextProp, "Listener Context", FieldTier.Basic);
            }, nested: true);
        }




        void DrawFacialTimestep()
        {
            if (_coordinatedModeProp == null) return;



            if (!_facialTimestepExpanded)
                OpenOnWarning(TimestepWarns(), ref _timestepOpenedForWarning, ref _facialTimestepExpanded);

            FaceCueEditorDrawers.Title("Facial Timestep", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {



                    FaceCueEditorDrawers.Field(_coordinatedModeProp, "Coordinated Clock",
                        _coordinatedModeProp.boolValue ? FieldTier.DevOnly : FieldTier.Basic);
                    if (!_coordinatedModeProp.boolValue)
                    {
                        DrawLegacyClockNotice();
                        return;
                    }

                    FaceCueEditorDrawers.Section("Clock Rate", ref _clockRateExpanded, () =>
                    {
                        DrawRateTierRow(_calculationRateTierProp, _customCalculationRateProp,
                            "Calculation Rate", "Custom Calc Rate");
                        EditorGUI.BeginChangeCheck();
                        DrawRateTierRow(_outputRateTierProp, _customOutputRateProp,
                            "Output Rate", "Custom Output Rate", includeMatchDisplay: true);
                        if (EditorGUI.EndChangeCheck()) DragCalculationRateUp();

                        DrawNonDivisibleRateNotice();

                        if (_holdBetweenStepsProp != null)
                            FaceCueEditorDrawers.Field(_holdBetweenStepsProp,
                                "Hold Between Steps", FieldTier.Advanced);

                        DrawClockAdaptation();
                        DrawFreezeAndThaw();
                        DrawAudioClock();
                        DrawCaptureTiming();

                        DrawResolvedRateGroup();
                    }, nested: true);

                    if (_displaySmoothingProp != null)
                    {
                        FaceCueEditorDrawers.Section("Smoothing", ref _timestepSmoothingExpanded, () =>
                        {
                            FaceCueEditorDrawers.Field(_displaySmoothingProp,
                                "Display Smoothing", FieldTier.Basic);
                            DrawDisplaySmoothingConflictNote();
                            DrawSmoothingAdaptation();


                        }, nested: true, cullKey: "TimestepSmoothing");
                    }

                    if (_seedModeProp != null)
                    {
                        FaceCueEditorDrawers.Section("Variation", ref _variationExpanded, () =>
                        {
                            FaceCueEditorDrawers.SegmentedRowField(_seedModeProp, "Seed Mode", FieldTier.Advanced,
                                new EnumSegment[]
                                {
                                    new((int)FacialSeedMode.SharedGlobal, "Shared"),
                                    new((int)FacialSeedMode.Unique,       "Unique"),
                                    new((int)FacialSeedMode.Custom,       "Custom"),
                                });
                            using (new EditorGUI.DisabledScope(
                                _seedModeProp.enumValueIndex != (int)FacialSeedMode.Custom))
                                if (_seedProp != null)
                                    FaceCueEditorDrawers.Field(_seedProp, "Seed", FieldTier.Advanced);
                        }, nested: true, cullKey: "TimestepVariation", gateOn: FieldTier.Advanced);
                    }



                    DrawSolveScheduleSection();
                    DrawOptimisationSection();
                }), ref _facialTimestepExpanded, helpKey: "facecuebraineditor.facial_timestep");
        }








        void DrawAnimatorCoexistence()
        {
            if (_resolverSO == null) return;

            FaceCueEditorDrawers.Title("Animator Coexistence", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var holdProp = _resolverSO.FindProperty("_boneHoldLifetime");
                    bool holdOn = holdProp == null || holdProp.boolValue;


                    FaceCueEditorDrawers.Section("Ownership", ref _ownershipExpanded, () =>
                    {
                        DrawBoneOwnership(holdProp);
                        DrawOtherAnimation();
                    }, nested: true, gateOn: FieldTier.Advanced);

                    if (!holdOn)
                    {
                        DrawAnimatedEyes();
                        DrawReappearanceGuardSection();
                        return;
                    }

                    FaceCueEditorDrawers.Section("Smoothing", ref _coexistSmoothingExpanded, () =>
                    {
                        var smoothingProp = _resolverSO.FindProperty("_baseSmoothing");
                        if (smoothingProp != null)
                            FaceCueEditorDrawers.Field(smoothingProp, "Base Smoothing", FieldTier.Advanced);

                        if (smoothingProp != null && smoothingProp.boolValue)
                        {
                            var tauProp = _resolverSO.FindProperty("_baseSmoothingTau");
                            if (tauProp != null)
                                FaceCueEditorDrawers.Field(tauProp, "Smoothing Response", FieldTier.Advanced);

                            var snapProp = _resolverSO.FindProperty("_baseSmoothingSnapDeg");
                            if (snapProp != null)
                                FaceCueEditorDrawers.Field(snapProp, "Snap Threshold", FieldTier.Advanced);

                            var handbackSmoothProp = _resolverSO.FindProperty("_handbackSmoothing");
                            if (handbackSmoothProp != null)
                                FaceCueEditorDrawers.Field(handbackSmoothProp, "Handback Smoothing", FieldTier.Advanced);

                            if (handbackSmoothProp != null && handbackSmoothProp.boolValue)
                            {
                                var windowProp = _resolverSO.FindProperty("_handbackSmoothingSeconds");
                                if (windowProp != null)
                                    FaceCueEditorDrawers.Field(windowProp, "Handback Smoothing Window", FieldTier.Advanced);
                            }
                        }

                    }, nested: true, gateOn: FieldTier.Advanced, cullKey: "CoexistSmoothing");

                    DrawAnimatedEyes();
                    DrawReappearanceGuardSection();
                }, gateOn: FieldTier.Advanced), ref _animatorCoexistExpanded, gateOn: FieldTier.Advanced,
                helpKey: "facecuebraineditor.animator_coexistence");
        }


        void DrawBoneOwnership(SerializedProperty holdProp)
        {
            FaceCueEditorDrawers.Title("Bones", null, () =>
            {
                if (holdProp != null)
                    FaceCueEditorDrawers.Field(holdProp, "Assert Bone Ownership", FieldTier.Advanced);
                if (holdProp != null && !holdProp.boolValue) return;

                var handbackProp = _resolverSO.FindProperty("_handbackSeconds");
                if (handbackProp != null)
                    FaceCueEditorDrawers.Field(handbackProp, "Handback Time", FieldTier.Advanced);

                var ttlProp = _resolverSO.FindProperty("_claimTtlSeconds");
                if (ttlProp != null)
                    FaceCueEditorDrawers.Field(ttlProp, "Hold Safety Timeout", FieldTier.DevOnly);

                var ttlClockProp = _resolverSO.FindProperty("_claimTtlOnOutputClock");
                if (ttlClockProp != null)
                    FaceCueEditorDrawers.Field(ttlClockProp, "Timeout On Output Clock", FieldTier.DevOnly);

                var returnRestProp = _resolverSO.FindProperty("_returnReleasedBonesToRest");
                if (returnRestProp != null)
                    FaceCueEditorDrawers.Field(returnRestProp, "Return Released Bones To Rest", FieldTier.Expert);

                if (_eyesSO != null)
                {
                    var debounceProp = _eyesSO.FindProperty("_claimReleaseDebounceSeconds");
                    if (debounceProp != null)
                        FaceCueEditorDrawers.Field(debounceProp, "Release Debounce", FieldTier.Advanced);
                }
            }, ref _coexistBonesExpanded, withLine: false, nested: true, gateOn: FieldTier.Advanced);
        }




        void DrawOtherAnimation()
        {
            var modeProp = _resolverSO.FindProperty("_otherAnimation");
            if (modeProp == null) return;
            var combineProp = _resolverSO.FindProperty("_otherAnimationCombine");

            FaceCueEditorDrawers.Title("Blendshapes", null, () =>
            {

                float rowHeight = FaceCueEditorDrawers.DropdownFieldHeight(FieldTier.Advanced);
                if (rowHeight > 0f)
                {
                    Rect row = GUILayoutUtility.GetRect(0f, rowHeight, GUILayout.ExpandWidth(true));
                    Rect dropdown = row;
                    dropdown.width -= OtherAnimationReadout.Width;
                    FaceCueEditorDrawers.EnumDropdownField(dropdown, modeProp, "Other Animation", new EnumSegment[]
                    {
                        new((int)OtherAnimationMode.Auto,     "Auto"),
                        new((int)OtherAnimationMode.ForceOn,  "Force On"),
                        new((int)OtherAnimationMode.ForceOff, "Force Off"),
                    }, FieldTier.Advanced);
                    if (_resolverSO.targetObject is FaceCueResolver resolver)
                        _otherAnimationReadout.Draw(new Rect(dropdown.xMax, row.y, OtherAnimationReadout.Width, row.height),
                            resolver, (OtherAnimationMode)modeProp.intValue);
                }

                if (combineProp != null && modeProp.intValue != (int)OtherAnimationMode.ForceOff)
                    FaceCueEditorDrawers.EnumDropdownField(combineProp, "Combine", new EnumSegment[]
                    {
                        new((int)OtherAnimationCombine.Share,     "Share"),
                        new((int)OtherAnimationCombine.KeepWhole, "Keep Whole"),
                        new((int)OtherAnimationCombine.Add,       "Add"),
                    }, FieldTier.Expert);
            }, ref _coexistBlendshapesExpanded, withLine: false, nested: true, gateOn: FieldTier.Advanced);
        }



        void DrawAnimatedEyes()
        {
            if (_eyesSO == null) return;
            var authorshipProp = _eyesSO.FindProperty("_idleEyeAuthorship");
            if (authorshipProp == null) return;
            var saccadesProp = _eyesSO.FindProperty("_idleEyeSaccadesOverAuthor");
            var gazeModeProp = _eyesSO.FindProperty("_eyeGazeMode");

            bool blendshapeEyes = gazeModeProp != null
                && gazeModeProp.enumValueIndex == (int)EyesDriver.EyeGazeMode.Blendshape;

            FaceCueEditorDrawers.Section("Animated Eyes", ref _animatedEyesExpanded, () =>
            {
                if (blendshapeEyes)
                    FaceCueEditorDrawers.InfoBox(
                        "This character drives its eyes through the look shapes, so these settings "
                        + "don't apply. Whether an animation may pose the eye bones is set by Hold Eye "
                        + "Bones At Rest in Setup > Eyes.",
                        MessageType.Info, FieldTier.Advanced);

                using (new EditorGUI.DisabledScope(blendshapeEyes))
                {
                    FaceCueEditorDrawers.SegmentedRowField(authorshipProp, "When Animated", FieldTier.Advanced,
                        new EnumSegment[]
                        {
                            new((int)EyesDriver.IdleEyeAuthorship.Yield,       "Step Aside"),
                            new((int)EyesDriver.IdleEyeAuthorship.AlwaysWrite, "Keep Looking"),
                        });
                    if (saccadesProp != null)
                        using (new EditorGUI.DisabledScope(
                            authorshipProp.enumValueIndex != (int)EyesDriver.IdleEyeAuthorship.Yield))
                            FaceCueEditorDrawers.Field(saccadesProp, "Keep Small Movements", FieldTier.Advanced);
                }
            }, nested: true, gateOn: FieldTier.Advanced, cullKey: "CoexistAnimatedEyes");
        }






        void DrawSmoothingAdaptation()
        {
            if (_vrSmoothingRuleProp == null || _displaySmoothingProp == null) return;
            if ((DisplaySmoothingMode)_displaySmoothingProp.intValue != DisplaySmoothingMode.Auto) return;

            _smoothingAdaptationBody ??= DrawSmoothingAdaptationBody;
            FaceCueEditorDrawers.Title("Smoothing Adaptation", null, _smoothingAdaptationBody,
                ref _smoothingAdaptationExpanded, withLine: false, gateOn: FieldTier.Expert,
                cullKey: "SmoothingAdaptation");


            string warning = ShortRangeWarning();
            if (warning != null) FaceCueEditorDrawers.InfoBox(warning, MessageType.Warning);
        }


        [NonSerialized] int _shortRangeMask = -1;
        [NonSerialized] string _shortRangeWarning;


        string ShortRangeWarning()
        {
            int mask = 0;
            if (_vrSmoothingRangeProp != null
                && FaceCueBrain.SmoothingRangeShowsSteps(SmoothingScreen.Headset, _vrSmoothingRangeProp.floatValue)) mask |= 1;
            if (_desktopSmoothingRangeProp != null
                && FaceCueBrain.SmoothingRangeShowsSteps(SmoothingScreen.Desktop, _desktopSmoothingRangeProp.floatValue)) mask |= 2;
            if (_mobileSmoothingRangeProp != null
                && FaceCueBrain.SmoothingRangeShowsSteps(SmoothingScreen.Mobile, _mobileSmoothingRangeProp.floatValue)) mask |= 4;
            if (mask != _shortRangeMask)
            {
                _shortRangeMask = mask;
                _shortRangeWarning = mask == 0 ? null : BuildShortRangeWarning(mask);
            }
            return _shortRangeWarning;
        }

        static string BuildShortRangeWarning(int mask)
        {
            var names = new List<string>(3);
            if ((mask & 1) != 0) names.Add("Headset Range");
            if ((mask & 2) != 0) names.Add("Desktop Range");
            if ((mask & 4) != 0) names.Add("Mobile Range");
            bool one = names.Count == 1;
            string list = one ? names[0]
                : names.Count == 2 ? names[0] + " and " + names[1]
                : names[0] + ", " + names[1] + " and " + names[2];
            return "We don't recommend setting the " + list + " this far below " + (one ? "its default" : "their defaults")
                + ". You can, but a character's motion past " + (one ? "it" : "them")
                + " may look choppy in regular play, and more so under heavy load.";
        }


        Action _smoothingAdaptationBody;
        Action _smoothingAdaptationRows;
        Action<Rect> _headsetRangeCells;
        Action<Rect> _desktopRangeCells;
        Action<Rect> _mobileRangeCells;
        SerializedProperty[] _headsetRangeProps;
        SerializedProperty[] _desktopRangeProps;
        SerializedProperty[] _mobileRangeProps;
        Action<bool> _rangeCheckSetter;
        bool _rangeCheckClicked;

        void DrawSmoothingAdaptationBody()
        {
            _smoothingAdaptationRows ??= DrawSmoothingAdaptationRows;
            FaceCueEditorDrawers.HeadlessBox(_smoothingAdaptationRows);
        }

        void DrawSmoothingAdaptationRows()
        {
            FaceCueEditorDrawers.Field(_vrSmoothingRuleProp, "VR Headsets", FieldTier.Expert);

            var rule = (VrSmoothingRule)_vrSmoothingRuleProp.intValue;
            string note = rule switch
            {
                VrSmoothingRule.Always =>
                    "A connected headset keeps smoothing on the whole time it is connected, at any " +
                    "distance and in every Rate Table cell. On a headset already keeping pace with the " +
                    "Output Rate that is the usual delay for nothing gained.",
                VrSmoothingRule.Ignore =>
                    "A connected headset gets no special treatment. Headsets run well ahead of typical " +
                    "output rates, so this costs a moment of stepping at startup while the screen's pace " +
                    "is still being read.",
                _ =>
                    "A connected headset keeps smoothing on until the screen's pace has been read, " +
                    "then the reading takes over. Headsets run well ahead of typical output rates, " +
                    "so the reading normally agrees and keeps it on.",
            };
            FaceCueEditorDrawers.InfoBox(note, MessageType.Info, FieldTier.Expert);

            _headsetRangeCells ??= band => DrawSmoothingRangeCells(band, _vrSmoothingRangeProp);
            _desktopRangeCells ??= band => DrawSmoothingRangeCells(band, _desktopSmoothingRangeProp);
            _mobileRangeCells ??= band => DrawSmoothingRangeCells(band, _mobileSmoothingRangeProp);
            DrawSmoothingRangeRow("Headset Range (m)", _vrSmoothingRangeProp, _headsetRangeCells, _headsetRangeProps);
            DrawSmoothingRangeRow("Desktop Range (m)", _desktopSmoothingRangeProp, _desktopRangeCells, _desktopRangeProps);
            DrawSmoothingRangeRow("Mobile Range (m)", _mobileSmoothingRangeProp, _mobileRangeCells, _mobileRangeProps);
        }

        static void DrawSmoothingRangeRow(string label, SerializedProperty prop, Action<Rect> cells,
            SerializedProperty[] props)
        {
            if (prop == null || props == null) return;
            FaceCueEditorDrawers.SegmentCellRow(label, FieldTier.Expert, prop.tooltip, cells, props);
        }

        const float RangeCheckGap = 6f;




        void DrawSmoothingRangeCells(Rect band, SerializedProperty prop)
        {
            if (prop == null) return;
            float value = prop.floatValue;
            bool on = value >= 0f;
            var check = new Rect(band.x, band.y, band.height, band.height);
            var box = new Rect(check.xMax + RangeCheckGap, band.y, band.width - band.height - RangeCheckGap,
                band.height);

            _rangeCheckSetter ??= _ => _rangeCheckClicked = true;
            _rangeCheckClicked = false;
            FaceCueEditorDrawers.Checkbox(check, on, _rangeCheckSetter);

            if (on)
            {


                float reserve = FaceCueEditorDrawers.TierBarWidth + FaceCueEditorDrawers.TierBarGap;
                var shifted = new Rect(box.x - reserve, box.y, box.width + reserve, box.height);
                float savedLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = 1f;
                FaceCueEditorDrawers.Themer.Field(shifted, prop, "", Color.clear);
                EditorGUIUtility.labelWidth = savedLabelWidth;
            }
            else
            {
                var offStyle = RangeOffStyle;
                offStyle.normal.textColor = FaceCueEditorDrawers.Themer.TextColor;
                using (new EditorGUI.DisabledScope(true))
                    GUI.Label(box, "Off", offStyle);
            }

            if (_rangeCheckClicked) prop.floatValue = ToggledRange(value, !on);
        }


        static float ToggledRange(float value, bool on)
        {
            float distance = Mathf.Abs(value);
            if (on) return distance;
            return distance > 0f ? -distance : -0.01f;
        }

        static GUIStyle s_rangeOffStyle;

        static GUIStyle RangeOffStyle => s_rangeOffStyle ??= new GUIStyle(EditorStyles.label)
        {
            alignment = TextAnchor.MiddleLeft,
        };

        [BaggywrinkleRhumb(nameof(metopeRemontoirePurpure))] private const string _twillAmbrette = "You hold it under the Unity Asset Store agreement and its published terms.";







        void DrawDisplaySmoothingConflictNote()
        {


            if (SmoothingNoteVisible) _liveReadout.NoteLiveRowDrawn();

            string note = BuildDisplaySmoothingConflictNote();
            if (note == null) return;

            FaceCueEditorDrawers.InfoBox(note, MessageType.Info, FieldTier.Basic);
        }




        string BuildDisplaySmoothingConflictNote()
        {
            if (!Application.isPlaying || _displaySmoothingProp == null) return null;
            if (_coordinatedModeProp == null || !_coordinatedModeProp.boolValue) return null;

            var brain = target as FaceCueBrain;
            if (brain == null || brain.SmoothedRenderRateForHarness <= 0f) return null;

            var mode = (DisplaySmoothingMode)_displaySmoothingProp.intValue;
            bool ahead = brain.ScreenOutrunsOutputForHarness;

            if (mode == DisplaySmoothingMode.On && !ahead)
            {
                return "The screen is keeping pace with the Output Rate, so smoothing is adding " +
                       "delay with no stepping to hide. Auto would leave it off here.";
            }

            if (mode == DisplaySmoothingMode.Off && ahead)
            {
                return "The screen is running ahead of the Output Rate, so the face holds each " +
                       "write and can look stepped. Auto would smooth it here.";
            }

            return null;
        }



        [BaggywrinkleRhumb(nameof(MarblingCinquefoil))] private const string metopeRemontoirePurpure = "You may not pass it on as an asset in itself, altered or not.";
        void DrawLegacyClockNotice()
        {
            FaceCueEditorDrawers.InfoBox(
                "With this off, the character only hears a voice that plays through its own Audio " +
                "Source. For a voice delivered any other way, such as a Timeline audio track, " +
                "everything that listens to the live audio goes silent, Live Amplitude and Live " +
                "Viseme included, while baked lines still move the mouth.\n\n" +
                "Coordinated Clock is the supported path. Turn it back on unless you have a " +
                "specific reason to keep it off.",
                MessageType.Warning, FieldTier.Basic);
        }





        void DrawNonDivisibleRateNotice()
        {
            if (_calculationRateTierProp == null || _outputRateTierProp == null) return;

            if (_outputRateTierProp.intValue == (int)FacialRateTier.MatchDisplay) return;

            int calc = FaceCueBrain.ResolveRate(
                (FacialRateTier)_calculationRateTierProp.intValue,
                _customCalculationRateProp != null ? _customCalculationRateProp.intValue : 0);
            int output = FaceCueBrain.ResolveOutputRate(
                (FacialRateTier)_outputRateTierProp.intValue,
                _customOutputRateProp != null ? _customOutputRateProp.intValue : 0, calc);
            if (output <= 0 || calc % output == 0) return;


            int suggested = 1;
            for (int d = 1; d <= calc; d++)
            {
                if (calc % d != 0) continue;
                if (Mathf.Abs(d - output) < Mathf.Abs(suggested - output) ||
                    (Mathf.Abs(d - output) == Mathf.Abs(suggested - output) && d > suggested))
                    suggested = d;
            }

            float boundMs = 1000f / calc;
            FaceCueEditorDrawers.InfoBox(
                "The Calculation Rate and Output Rate don't pair evenly, so some writes " +
                "carry motion up to " +
                boundMs.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) +
                " ms older than others. An Output Rate of " + suggested + " would keep them even.",
                MessageType.Info, FieldTier.Basic);
        }






        void DrawRateTierRow(SerializedProperty tierProp, SerializedProperty customProp,
            string label, string customLabel, bool includeMatchDisplay = false)
        {
            if (tierProp == null) return;

            EnumSegment[] rates = includeMatchDisplay
                ? new EnumSegment[]
                {
                    new((int)FacialRateTier.Hz30,         "30"),
                    new((int)FacialRateTier.Hz60,         "60"),
                    new((int)FacialRateTier.Hz120,        "120"),
                    new((int)FacialRateTier.Custom,       "Custom"),
                    new((int)FacialRateTier.MatchDisplay, "Display"),
                }
                : new EnumSegment[]
                {
                    new((int)FacialRateTier.Hz30,        "30"),
                    new((int)FacialRateTier.Hz60,        "60"),
                    new((int)FacialRateTier.Hz120,       "120"),
                    new((int)FacialRateTier.Custom,      "Custom"),
                    new((int)FacialRateTier.MatchOutput, "Output"),
                };

            int ownFollow = includeMatchDisplay ? (int)FacialRateTier.MatchDisplay : (int)FacialRateTier.MatchOutput;

            bool frozen = _frozenProp != null && _frozenProp.boolValue;
            int cells = rates.Length + (_frozenProp != null ? 1 : 0);
            Rect band = FaceCueEditorDrawers.SegmentCellRow(label, FieldTier.Basic, tooltip: tierProp.tooltip);
            float w = band.width / cells;
            int i = 0;

            if (_frozenProp != null)
            {
                var cell = new Rect(band.x, band.y, w, band.height);
                if (FaceCueEditorDrawers.SegmentCell(cell, "Frozen", _frozenProp.tooltip,
                        on: frozen, roundLeft: true, roundRight: false) && !frozen)
                {
                    _frozenProp.boolValue = true;
                    GUI.changed = true;
                }
                i++;
            }

            for (int r = 0; r < rates.Length; r++, i++)
            {
                var cell = new Rect(band.x + i * w, band.y, w, band.height);
                bool last = i == cells - 1;
                bool on = !frozen && tierProp.intValue == rates[r].Ordinal;
                string tip = rates[r].Ordinal != ownFollow ? null
                    : includeMatchDisplay
                        ? "Writes on a fixed number of the screen's own frames, chosen below, so motion lands " +
                          "on an even beat whatever the screen runs at. Puts the Calculation Rate on Output."
                        : "Simulates exactly as often as the face writes, so the Output Rate is the one dial to set.";
                if (FaceCueEditorDrawers.SegmentCell(cell, rates[r].Label, tip, on,
                        roundLeft: i == 0, roundRight: last) && !on)
                {
                    tierProp.intValue = rates[r].Ordinal;
                    if (_frozenProp != null) _frozenProp.boolValue = false;


                    if (includeMatchDisplay && rates[r].Ordinal == (int)FacialRateTier.MatchDisplay
                        && _calculationRateTierProp != null)
                        _calculationRateTierProp.intValue = (int)FacialRateTier.MatchOutput;
                    GUI.changed = true;
                }
            }

            if (!frozen && tierProp.intValue == (int)FacialRateTier.Custom && customProp != null)
                FaceCueEditorDrawers.Field(customProp, customLabel, FieldTier.Basic);

            if (!frozen && includeMatchDisplay && tierProp.intValue == (int)FacialRateTier.MatchDisplay)
            {
                DrawDisplayDivisorRow();
                DrawRateRangeRow();
            }
        }

        const float RateRangeToWidth = 24f;



        void DrawRateRangeRow()
        {
            if (_displayRateMinimumProp == null || _displayRateMaximumProp == null) return;

            FaceCueEditorDrawers.SegmentCellRow("Rate Range", FieldTier.Advanced, _displayRateMinimumProp.tooltip,
                DrawRateRangeCells, _displayRateMinimumProp, _displayRateMaximumProp);
        }

        void DrawRateRangeCells(Rect band)
        {
            float box = (band.width - RateRangeToWidth) * 0.5f;
            var low = new Rect(band.x, band.y, box, band.height);
            var to = new Rect(low.xMax, band.y, RateRangeToWidth, band.height);
            var high = new Rect(to.xMax, band.y, box, band.height);

            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.IntCell(low, _displayRateMinimumProp);
            bool lowChanged = EditorGUI.EndChangeCheck();

            var toStyle = RateRangeToStyle;
            toStyle.normal.textColor = FaceCueEditorDrawers.Themer.TextColor;
            GUI.Label(to, "to", toStyle);
            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.IntCell(high, _displayRateMaximumProp);
            bool highChanged = EditorGUI.EndChangeCheck();

            int min = Mathf.Clamp(_displayRateMinimumProp.intValue, 0, 244);
            int max = Mathf.Clamp(_displayRateMaximumProp.intValue, 0, 244);
            if (lowChanged && max > 0 && min > max) max = min;
            if (highChanged && max > 0 && min > max) min = max;
            if (_displayRateMinimumProp.intValue != min) _displayRateMinimumProp.intValue = min;
            if (_displayRateMaximumProp.intValue != max) _displayRateMaximumProp.intValue = max;
        }

        static GUIStyle s_rateRangeToStyle;

        static GUIStyle RateRangeToStyle
        {
            get
            {
                if (s_rateRangeToStyle != null) return s_rateRangeToStyle;
                s_rateRangeToStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter };
                return s_rateRangeToStyle;
            }
        }

        static readonly EnumSegment[] s_generatedFramesSegments =
        {
            new((int)GeneratedFramesMode.Auto,               "Auto"),
            new((int)GeneratedFramesMode.RenderedFramesOnly, "Rendered Frames Only"),
            new((int)GeneratedFramesMode.KeepRateAndSmooth,  "Keep Rate & Smooth"),
        };

        static readonly EnumSegment[] s_frameDropsSegments =
        {
            new((int)FrameDropsMode.Auto,               "Auto"),
            new((int)FrameDropsMode.KeepRateAndSmooth,  "Keep Rate & Smooth"),
            new((int)FrameDropsMode.LowerRateAndSmooth, "Lower Rate & Smooth"),
            new((int)FrameDropsMode.Off,                "Off"),
        };

        static readonly EnumSegment[] s_calculationOnAdaptedRateSegments =
        {
            new((int)CalculationOnAdaptedRate.Retain, "Retain"),
            new((int)CalculationOnAdaptedRate.Match,  "Match"),
            new((int)CalculationOnAdaptedRate.Scale,  "Scale"),
        };




        void DrawClockAdaptation()
        {
            _clockAdaptationBody ??= DrawClockAdaptationBody;
            FaceCueEditorDrawers.Title("Clock Adaptation", null, _clockAdaptationBody,
                ref _clockAdaptationExpanded, withLine: false, gateOn: FieldTier.Advanced,
                cullKey: "ClockAdaptation");
        }


        Action _clockAdaptationBody;
        Action _clockAdaptationRows;

        void DrawClockAdaptationBody()
        {
            _clockAdaptationRows ??= DrawClockAdaptationRows;
            FaceCueEditorDrawers.HeadlessBox(_clockAdaptationRows);
        }

        void DrawClockAdaptationRows()
        {
            if (_generatedFramesProp != null)
                FaceCueEditorDrawers.EnumDropdownField(_generatedFramesProp, "Generated Frames",
                    s_generatedFramesSegments, FieldTier.Advanced);

            if (_frameDropsProp != null)
            {
                FaceCueEditorDrawers.EnumDropdownField(_frameDropsProp, "Frame Drops", s_frameDropsSegments,
                    FieldTier.Advanced);

                if (_frameDropsProp.intValue != (int)FrameDropsMode.Off && _displaySmoothingProp != null
                    && _displaySmoothingProp.intValue == (int)DisplaySmoothingMode.Off)
                    FaceCueEditorDrawers.InfoBox(
                        "Display Smoothing is Off, so a character Frame Drops is holding is not smoothed onto the " +
                        "frames, and its motion can still step.", MessageType.Info, FieldTier.Advanced);
            }

            if (_applyToFrameCapsProp != null)
                FaceCueEditorDrawers.Field(_applyToFrameCapsProp, "Apply to Frame Caps", FieldTier.DevOnly);

            if (_calculationOnAdaptedRateProp != null && _calculationRateTierProp != null
                && _calculationRateTierProp.intValue != (int)FacialRateTier.MatchOutput)
                FaceCueEditorDrawers.EnumDropdownField(_calculationOnAdaptedRateProp, "Calculation on Adapted Rate",
                    s_calculationOnAdaptedRateSegments, FieldTier.Advanced);
        }

        static readonly EnumSegment[] s_audioClockSegments =
        {
            new((int)AudioClockMode.Smoothed,       "Smoothed"),
            new((int)AudioClockMode.SelfCorrecting, "Self-Correcting"),
            new((int)AudioClockMode.Raw,            "Raw"),
        };



        void DrawAudioClock()
        {
            if (_audioClockModeProp == null && _timelineSoundFollowProp == null) return;
            _audioClockBody ??= DrawAudioClockBody;
            FaceCueEditorDrawers.Title("Audio Clock", null, _audioClockBody,
                ref _audioClockExpanded, withLine: false, gateOn: FieldTier.Advanced, cullKey: "AudioClock");
        }


        Action _audioClockBody;
        Action _audioClockRows;

        void DrawAudioClockBody()
        {
            _audioClockRows ??= DrawAudioClockRows;
            FaceCueEditorDrawers.HeadlessBox(_audioClockRows);
        }

        void DrawAudioClockRows()
        {
            if (_audioClockModeProp != null)
            {
                FaceCueEditorDrawers.EnumDropdownField(_audioClockModeProp, "Clock Mode", s_audioClockSegments,
                    FieldTier.DevOnly);


                if (_audioClockLeadProp != null && !_audioClockModeProp.hasMultipleDifferentValues
                    && _audioClockModeProp.enumValueIndex == (int)AudioClockMode.SelfCorrecting)
                    FaceCueEditorDrawers.EnumDropdownField(_audioClockLeadProp, "Clock Lead", s_audioClockLeadSegments,
                        FieldTier.DevOnly);
            }

            if (_timelineSoundFollowProp == null) return;
            FaceCueEditorDrawers.EnumDropdownField(_timelineSoundFollowProp, "Timeline Lines Follow",
                s_timelineSoundFollowSegments, FieldTier.Advanced);


            if (_timelineSoundFollowProp.hasMultipleDifferentValues
                || _timelineSoundFollowProp.enumValueIndex != (int)TimelineSoundFollow.Sound) return;
            if (_timelineSoundReadingProp != null)
                FaceCueEditorDrawers.EnumDropdownField(_timelineSoundReadingProp, "Timeline Sound Reading",
                    s_timelineSoundReadingSegments, FieldTier.DevOnly);
            if (_timelineSoundSearchInPlayProp != null)
                FaceCueEditorDrawers.EnumDropdownField(_timelineSoundSearchInPlayProp, "Sound Search in Play",
                    s_timelineSoundSearchSegments, FieldTier.DevOnly);
            if (_timelineSoundSearchInRecordingsProp != null)
                FaceCueEditorDrawers.EnumDropdownField(_timelineSoundSearchInRecordingsProp, "Sound Search in Recordings",
                    s_timelineSoundSearchSegments, FieldTier.DevOnly);
            if (_keepTimelineSoundBuffersProp != null)
                FaceCueEditorDrawers.Field(_keepTimelineSoundBuffersProp, "Keep Sound Buffers", FieldTier.DevOnly);
        }

        static readonly EnumSegment[] s_timelineSoundSearchSegments =
        {
            new((int)TimelineSoundSearch.Quick,    "Quick"),
            new((int)TimelineSoundSearch.Accurate, "Accurate"),
        };

        static readonly EnumSegment[] s_timelineSoundFollowSegments =
        {
            new((int)TimelineSoundFollow.Sound,    "Sound"),
            new((int)TimelineSoundFollow.Timeline, "Timeline"),
        };

        static readonly EnumSegment[] s_timelineSoundReadingSegments =
        {
            new((int)TimelineSoundReading.Held,    "Held"),
            new((int)TimelineSoundReading.Tracked, "Tracked"),
        };

        static readonly EnumSegment[] s_audioClockLeadSegments =
        {
            new((int)AudioClockLeadMode.AlwaysOn,         "Always On"),
            new((int)AudioClockLeadMode.PlatformAdaptive, "Platform-Adaptive"),
            new((int)AudioClockLeadMode.DynamicAdaptive,  "Dynamic-Adaptive"),
        };

        static readonly EnumSegment[] s_frozenPoseSegments =
        {
            new((int)FrozenPoseMode.Auto,       "Auto"),
            new((int)FrozenPoseMode.Hold,       "Hold"),
            new((int)FrozenPoseMode.FadeToRest, "Fade To Rest"),
        };

        static readonly EnumSegment[] s_frozenPoseOverrideSegments =
        {
            new((int)FrozenPoseOverride.Inherit,    "Inherit"),
            new((int)FrozenPoseOverride.FadeToRest, "Fade To Rest"),
            new((int)FrozenPoseOverride.Hold,       "Hold"),
        };

        internal const string FrozenPoseAutoGuardNone =
            "Out of view, Auto fades this character to rest, because the Reappearance Guard is set to None. " +
            "This is intentional.";

        internal const string FrozenPoseAutoCannotWatch =
            "Out of view, Auto fades this character to rest, because the Reappearance Guard can't watch for " +
            "it coming back into view. This is intentional.";

        internal const string FrozenPoseAutoAlwaysAnimates =
            "Out of view, Auto fades this character to rest, because its Animator always animates. This is intentional.";

        internal const string FrozenPoseHoldUncovered =
            "Held, this character can show its plain animation pose for one frame as it comes back into view. This is " +
            "intentional.";

        internal const string FrozenPoseFullActsAsMinimal =
            "While this character's pose is held, the Reappearance Guard acts as Minimal. This is intentional.";





        void DrawFreezeAndThaw()
        {
            _freezeAndThawBody ??= DrawFreezeAndThawBody;
            FaceCueEditorDrawers.Title("Freeze & Thaw", null, _freezeAndThawBody,
                ref _freezeAndThawExpanded, withLine: false, gateOn: FieldTier.Advanced,
                cullKey: "FreezeAndThaw");
        }


        Action _freezeAndThawBody;
        Action _freezeAndThawRows;

        void DrawFreezeAndThawBody()
        {
            _freezeAndThawRows ??= DrawFreezeAndThawRows;
            FaceCueEditorDrawers.HeadlessBox(_freezeAndThawRows);
        }

        void DrawFreezeAndThawRows()
        {
            if (_frozenPoseProp != null)
            {
                FaceCueEditorDrawers.EnumDropdownField(_frozenPoseProp, "Frozen Pose", s_frozenPoseSegments,
                    FieldTier.Expert);

                if (_visibilityFreezePoseProp != null)
                    FaceCueEditorDrawers.EnumDropdownField(_visibilityFreezePoseProp, "Visibility Freeze",
                        s_frozenPoseOverrideSegments, FieldTier.DevOnly);
                if (_manualFreezePoseProp != null)
                    FaceCueEditorDrawers.EnumDropdownField(_manualFreezePoseProp, "Manual Freeze",
                        s_frozenPoseOverrideSegments, FieldTier.Expert);


                FrozenPoseMode outOfView = _visibilityFreezePoseProp == null
                    ? (FrozenPoseMode)_frozenPoseProp.intValue
                    : FaceCueBrain.EffectivePose((FrozenPoseOverride)_visibilityFreezePoseProp.intValue,
                        (FrozenPoseMode)_frozenPoseProp.intValue);
                string note = _reappearanceAnimationGuardProp == null ? null
                    : FrozenPoseNote(target as FaceCueBrain, outOfView,
                        (ReappearanceAnimationGuardMode)_reappearanceAnimationGuardProp.enumValueIndex);
                if (note != null) FaceCueEditorDrawers.InfoBox(note, MessageType.Info, FieldTier.Expert);
            }

            if (_freezeBlendMsProp != null)
                FaceCueEditorDrawers.Field(_freezeBlendMsProp, "Freeze Blend (ms)", FieldTier.Advanced);
        }


        internal static string FrozenPoseNote(FaceCueBrain brain, FrozenPoseMode pose, ReappearanceAnimationGuardMode guard)
        {
            if (brain == null || pose == FrozenPoseMode.FadeToRest) return null;

            Animator animator = brain.VisibilityAnimatorForEditor;
            if (animator == null) return null;
            bool auto = pose == FrozenPoseMode.Auto;
            if (brain.CustomerCullingMode(animator) == AnimatorCullingMode.AlwaysAnimate)
                return auto ? FrozenPoseAutoAlwaysAnimates : null;

            if (guard == ReappearanceAnimationGuardMode.None) return auto ? FrozenPoseAutoGuardNone : FrozenPoseHoldUncovered;

            bool canWatch = brain.ReappearanceGuardCanWatch(out _);
            if (Application.isPlaying && brain.ResolvedReappearanceGuard != FaceCueBrain.ReappearanceGuardResolved.NoAnimator)
                canWatch = brain.ReappearanceGuardHasCamera;
            if (!canWatch) return auto ? FrozenPoseAutoCannotWatch : FrozenPoseHoldUncovered;

            return guard == ReappearanceAnimationGuardMode.Full ? FrozenPoseFullActsAsMinimal : null;
        }


        void DrawDisplayDivisorRow()
        {
            if (_displayRateDivisorProp == null) return;

            EnumSegment[] divisors =
            {
                new((int)FacialDisplayDivisor.Full,    "Full"),
                new((int)FacialDisplayDivisor.Half,    "Half"),
                new((int)FacialDisplayDivisor.Quarter, "Quarter"),
            };
            string[] tips =
            {
                "One write per frame: 72 a second on a headset running at 72 frames a second.",
                "One write every second frame: 36 a second on a headset running at 72 frames a second.",
                "One write every fourth frame, as far as Rate Range allows. For characters too far away to " +
                "read finely.",
            };

            Rect band = FaceCueEditorDrawers.SegmentCellRow("Display Divisor", FieldTier.Basic,
                tooltip: _displayRateDivisorProp?.tooltip);
            float w = band.width / divisors.Length;
            for (int d = 0; d < divisors.Length; d++)
            {
                var cell = new Rect(band.x + d * w, band.y, w, band.height);
                bool on = _displayRateDivisorProp.intValue == divisors[d].Ordinal;
                if (FaceCueEditorDrawers.SegmentCell(cell, divisors[d].Label, tips[d], on,
                        roundLeft: d == 0, roundRight: d == divisors.Length - 1) && !on)
                {
                    _displayRateDivisorProp.intValue = divisors[d].Ordinal;
                    GUI.changed = true;
                }
            }
        }













        void DragCalculationRateUp()
        {
            if (_calculationRateTierProp == null || _outputRateTierProp == null) return;

            int customOut = _customOutputRateProp != null ? _customOutputRateProp.intValue : 0;
            int customCalc = _customCalculationRateProp != null ? _customCalculationRateProp.intValue : 0;

            var (tier, custom) = FaceCueBrain.RaiseCalculationToOutput(
                (FacialRateTier)_calculationRateTierProp.intValue, customCalc,
                (FacialRateTier)_outputRateTierProp.intValue, customOut);




            if ((int)tier != _calculationRateTierProp.intValue)
                _calculationRateTierProp.intValue = (int)tier;
            if (_customCalculationRateProp != null && custom != _customCalculationRateProp.intValue)
                _customCalculationRateProp.intValue = custom;
        }








        void DrawResolvedRateGroup()
        {
            FaceCueEditorDrawers.Title("Resolved Rate", null, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var brain = targets.Length == 1 ? target as FaceCueBrain : null;

                    string configured = BuildConfiguredLine(brain);
                    if (configured != null)
                        FaceCueEditorDrawers.ReadOnlyTextRow("Configured", configured, FieldTier.Basic,
                            TextAnchor.MiddleLeft);
                    string adapted = BuildAdaptedLine(brain);
                    if (adapted != null)
                        FaceCueEditorDrawers.ReadOnlyTextRow("Adapted", adapted, FieldTier.Basic, TextAnchor.MiddleLeft);
                    string by = BuildAdaptedByLine(brain);
                    if (by != null)
                        FaceCueEditorDrawers.ReadOnlyTextRow("Adapted By", by, FieldTier.Basic, TextAnchor.MiddleLeft);
                    FaceCueEditorDrawers.ReadOnlyTextRow("State", BuildFreezeStateLine(brain), FieldTier.Basic,
                        TextAnchor.MiddleLeft);

                    if (Application.isPlaying) _liveReadout.NoteLiveRowDrawn();
                });
            }, ref _resolvedRateExpanded, withLine: false, cullKey: "ResolvedRate");
        }




        void DrawOptimisationStatus()
        {
            FaceCueEditorDrawers.Title("Current State", null, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var brain = targets.Length == 1 ? target as FaceCueBrain : null;

                    FaceCueEditorDrawers.ReadOnlyTextRow("Visibility", BuildVisibilityLine(brain), FieldTier.Basic,
                        TextAnchor.MiddleLeft);
                    string distance = BuildDistanceLine(brain);
                    if (distance != null)
                        FaceCueEditorDrawers.ReadOnlyTextRow("Distance", distance, FieldTier.Basic, TextAnchor.MiddleLeft);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Reason", BuildReasonLine(brain), FieldTier.Basic,
                        TextAnchor.MiddleLeft);
                    string activity = BuildActivityLine(brain);
                    if (activity != null)
                        FaceCueEditorDrawers.ReadOnlyTextRow("Activity", activity, FieldTier.Basic, TextAnchor.MiddleLeft);
                    string change = BuildLastChangeLine(brain);
                    if (change != null)
                        FaceCueEditorDrawers.ReadOnlyTextRow("Last change", change, FieldTier.Basic, TextAnchor.MiddleLeft);

                    if (Application.isPlaying) _liveReadout.NoteLiveRowDrawn();
                });
            }, ref _optimisationStatusExpanded, withLine: false, cullKey: "OptimisationStatus");
        }



        string BuildFreezeStateLine(FaceCueBrain brain)
        {
            bool authored = _frozenProp != null && _frozenProp.boolValue;
            if (!Application.isPlaying || brain == null)
                return authored ? "Frozen by author" : "Running";

            string by = brain.Frozen ? "by author" : brain.FrozenByPolicy ? "by policy" : null;
            switch (brain.CurrentFreezeState)
            {
                case FaceCueBrain.FreezeState.Freezing:
                    return "Freezing " + by + ", " + FreezeBlendRemainingMs(brain, toward: 0f) + " ms left";
                case FaceCueBrain.FreezeState.Frozen:
                    return "Frozen " + by;
                case FaceCueBrain.FreezeState.Thawing:
                    return "Thawing, " + FreezeBlendRemainingMs(brain, toward: 1f) + " ms left";
                default:
                    return "Running";
            }
        }

        string FreezeBlendRemainingMs(FaceCueBrain brain, float toward)
        {
            float blendMs = _freezeBlendMsProp != null ? _freezeBlendMsProp.floatValue : 0f;
            float remaining = Mathf.Abs(toward - brain.FreezeBlendWeight) * blendMs;
            return Mathf.RoundToInt(remaining).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }



        bool VisibilityFreezeOn => _visibilityFreezeEnabledProp != null && _visibilityFreezeEnabledProp.boolValue;
        bool DistanceRateOn => _distanceRateEnabledProp != null && _distanceRateEnabledProp.boolValue;


        bool SmoothingRangeOn => _displaySmoothingProp != null
            && (DisplaySmoothingMode)_displaySmoothingProp.intValue == DisplaySmoothingMode.Auto
            && (RangeOn(_vrSmoothingRangeProp) || RangeOn(_desktopSmoothingRangeProp) || RangeOn(_mobileSmoothingRangeProp));

        static bool RangeOn(SerializedProperty prop) => prop != null && prop.floatValue >= 0f;

        string BuildVisibilityLine(FaceCueBrain brain)
        {

            bool readForRange = Application.isPlaying && brain != null && brain.Visibility.Answered;
            if (!VisibilityFreezeOn && !DistanceRateOn && !readForRange) return "not read (both optimizations off)";

            if (!Application.isPlaying || brain == null)
            {
                var source = _visibilitySourceProp != null
                    ? (FacialVisibilitySource)_visibilitySourceProp.enumValueIndex
                    : FacialVisibilitySource.MainCamera;
                return VisibilitySourceLabel(source) + ", then " + DescribeVisibilityChain(source);
            }

            var reading = brain.Visibility;
            if (!reading.Answered) return "No source could answer, the face is left alone";

            string label = VisibilitySourceLabel(reading.Source);
            if (reading.Visible) return label + ": seen";

            int needed = brain.InvisibleFramesToFreeze;
            return brain.FrozenByPolicy
                ? label + ": unseen for " + brain.InvisibleFrames + " frames"
                : label + ": unseen for " + brain.InvisibleFrames + " of " + needed + " frames";
        }




        string BuildDistanceLine(FaceCueBrain brain)
        {
            if (!Application.isPlaying || brain == null) return null;
            var reading = brain.Visibility;
            if (!reading.Answered || !reading.HasCamera) return null;

            var culture = System.Globalization.CultureInfo.InvariantCulture;
            string real = reading.DistanceMeters.ToString("0.0", culture);
            string adjusted = reading.AdjustedDistanceMeters.ToString("0.0", culture);
            string distance = adjusted == real
                ? real + " m, "
                : real + " m away, counted as " + adjusted + " m for the camera's zoom, ";
            return distance + reading.OffAxisDegrees.ToString("0", culture) + "° off axis";
        }


        string BuildReasonLine(FaceCueBrain brain)
        {
            if (!Application.isPlaying || brain == null)
                return DistanceRateOn ? "the table, by distance and activity"
                    : VisibilityFreezeOn ? "authored, frozen while unseen"
                    : "authored";

            switch (brain.CurrentReason)
            {
                case FaceCueBrain.RatePolicyReason.VisibilityGate:
                    return "visibility gate (" + VisibilitySourceLabel(brain.Visibility.Source) + ")";
                case FaceCueBrain.RatePolicyReason.NoDistance:
                    return "no camera in the reading, so no distance: authored rates";
                case FaceCueBrain.RatePolicyReason.DistanceBand:
                    return "distance band " + (brain.CurrentBandIndex + 1) + ", " + ActivityLabel(brain.CurrentActivity)
                        + ": Frozen";
                case FaceCueBrain.RatePolicyReason.TableCell:
                case FaceCueBrain.RatePolicyReason.Floor:
                {
                    string cell = brain.TryGetAppliedCell(out var applied, out int minimum)
                        ? FaceCueBrain.DescribeCell(applied, minimum)
                        : "(none)";
                    string line = "table cell, band " + (brain.CurrentBandIndex + 1) + " × "
                        + ActivityLabel(brain.CurrentActivity) + ": " + cell;
                    if (brain.CurrentReason == FaceCueBrain.RatePolicyReason.Floor)
                        line += ", minimum raised by the " + brain.FloorDriverName + " floor";
                    return line;
                }
                default:
                    return "authored";
            }
        }


        string BuildActivityLine(FaceCueBrain brain)
        {
            if (!Application.isPlaying || brain == null || !brain.OptimisationEnabled) return null;
            string by = brain.ActivitySetBy;
            return ActivityLabel(brain.CurrentActivity) + (string.IsNullOrEmpty(by) ? "" : " (" + by + ")");
        }


        string BuildLastChangeLine(FaceCueBrain brain)
        {
            if (!Application.isPlaying || brain == null || !brain.OptimisationEnabled) return null;
            float seconds = brain.SecondsSinceLastChange;
            if (float.IsPositiveInfinity(seconds)) return "none yet";
            string ago = seconds.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " s ago";
            string previous = brain.PreviousDescription;
            return string.IsNullOrEmpty(previous) ? "started " + ago : "was " + previous + ", " + ago;
        }

        static string ActivityLabel(FaceCueBrain.RatePolicyActivity activity)
        {
            switch (activity)
            {
                case FaceCueBrain.RatePolicyActivity.SpeechActive: return "speech active";
                case FaceCueBrain.RatePolicyActivity.GazeTracking: return "gaze tracking (target moving)";
                default: return "idling";
            }
        }

        string DescribeVisibilityChain(FacialVisibilitySource primary)
        {
            if (_visibilityFallbackChainProp == null || !_visibilityFallbackChainProp.isArray) return "nothing";
            var parts = new List<string>();
            for (int i = 0; i < _visibilityFallbackChainProp.arraySize; i++)
            {
                var elem = _visibilityFallbackChainProp.GetArrayElementAtIndex(i);
                var source = (FacialVisibilitySource)elem.FindPropertyRelative("Source").enumValueIndex;
                if (source == primary || !elem.FindPropertyRelative("Enabled").boolValue) continue;
                parts.Add(VisibilitySourceLabel(source));
            }
            return parts.Count == 0 ? "nothing" : string.Join(", ", parts);
        }

        static string VisibilitySourceLabel(FacialVisibilitySource source)
        {
            switch (source)
            {
                case FacialVisibilitySource.Renderers:     return "Renderers";
                case FacialVisibilitySource.MainCamera:    return "Main Camera";
                case FacialVisibilitySource.CustomCameras: return "Custom Cameras";
                case FacialVisibilitySource.Animator:      return "Animator";
                default:                                   return source.ToString();
            }
        }






        void DrawOptimisationSection()
        {
            if (_visibilityFreezeEnabledProp == null || _distanceRateEnabledProp == null) return;

            FaceCueEditorDrawers.Section("Optimization", ref _optimisationExpanded, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    using (new EditorGUI.DisabledScope(!VisibilityFreezeOn && !DistanceRateOn && !SmoothingRangeOn))
                    {
                        if (_visibilitySourceProp != null)
                            FaceCueEditorDrawers.SegmentedRowField(_visibilitySourceProp, "Source",
                                FieldTier.Basic, new EnumSegment[]
                                {
                                    new((int)FacialVisibilitySource.Renderers,     "Renderers"),
                                    new((int)FacialVisibilitySource.MainCamera,    "Main Camera"),
                                    new((int)FacialVisibilitySource.CustomCameras, "Custom Cameras"),
                                    new((int)FacialVisibilitySource.Animator,      "Animator"),
                                });

                        if (_visibilityCamerasList != null && VisibilityCamerasInUse())
                            _visibilityCamerasList.DoLayoutList("Cameras", ref _visibilityCamerasExpanded,
                                nestedBox: true);

                        if (_visibilityChainList != null && FaceCueTierState.ShouldRender(FieldTier.Advanced))
                            _visibilityChainList.DoLayoutList("Fallback Chain", ref _visibilityChainExpanded,
                                nestedBox: true);

                        if (_visibilityMarginProp != null)
                            FaceCueEditorDrawers.Field(_visibilityMarginProp, "Visibility Margin (m)",
                                FieldTier.Advanced);
                    }
                });

                FaceCueEditorDrawers.Section("Visibility Freeze", ref _visibilityFreezeExpanded, () =>
                {
                    FaceCueEditorDrawers.Field(_visibilityFreezeEnabledProp, "Enabled", FieldTier.Basic);

                    using (new EditorGUI.DisabledScope(!VisibilityFreezeOn))
                    {
                        if (_invisibleFramesToFreezeProp != null)
                            FaceCueEditorDrawers.Field(_invisibleFramesToFreezeProp, "Unseen Frames To Freeze",
                                FieldTier.Basic);
                    }
                }, nested: true, cullKey: "VisibilityFreeze");

                FaceCueEditorDrawers.Section("Distance Rate Limiting", ref _distanceRateExpanded, () =>
                {
                    FaceCueEditorDrawers.Field(_distanceRateEnabledProp, "Enabled", FieldTier.Basic);

                    using (new EditorGUI.DisabledScope(!DistanceRateOn))
                    {
                        DrawRateTable();
                    }
                }, nested: true, cullKey: "DistanceRate");

                DrawOptimisationStatus();
            }, nested: true, cullKey: "Optimization");
        }

        static readonly EnumSegment[] ReappearanceGuardSegments =
        {
            new((int)ReappearanceAnimationGuardMode.Auto,    "Auto"),
            new((int)ReappearanceAnimationGuardMode.None,    "None"),
            new((int)ReappearanceAnimationGuardMode.Minimal, "Minimal"),
            new((int)ReappearanceAnimationGuardMode.Full,    "Full"),
        };

        const string ReappearanceGuardFullWithoutFreeze =
            "Full needs the Visibility Freeze, which is off, so this character uses Minimal instead. Turn on the " +
            "Visibility Freeze, under Facial Timestep > Optimization, or pick Auto or Minimal.";

        const string ReappearanceGuardNoCamera =
            "Minimal has no camera to watch, so it can't cover this character. Set Source, under Facial Timestep > " +
            "Optimization, to Main Camera, or to Custom Cameras with a camera listed.";

        const string ReappearanceGuardAnimatePhysics =
            "This character's Animator updates with physics, which Minimal can't cover. Pick Auto or Full.";






        void DrawReappearanceGuardSection()
        {
            if (_reappearanceAnimationGuardProp == null) return;
            var brain = target as FaceCueBrain;
            bool red = (ReappearanceAnimationGuardMode)_reappearanceAnimationGuardProp.enumValueIndex
                == ReappearanceAnimationGuardMode.Full && !VisibilityFreezeOn;
            string warning = red ? null : ReappearanceGuardWarning(brain);

            FaceCueEditorDrawers.Section("Reappearance Guard", ref _reappearanceGuardExpanded, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_reappearanceAnimationGuardProp, "Mode", FieldTier.Expert,
                    ReappearanceGuardSegments);

                if (red) FaceCueEditorDrawers.InfoBox(ReappearanceGuardFullWithoutFreeze, MessageType.Error);
                else if (warning != null) FaceCueEditorDrawers.InfoBox(warning, MessageType.Warning);


                if ((ReappearanceAnimationGuardMode)_reappearanceAnimationGuardProp.enumValueIndex
                    == ReappearanceAnimationGuardMode.Auto)
                {
                    _headsetGuardRangeCells ??= band => DrawSmoothingRangeCells(band, _vrGuardFullRangeProp);
                    _desktopGuardRangeCells ??= band => DrawSmoothingRangeCells(band, _desktopGuardFullRangeProp);
                    _mobileGuardRangeCells ??= band => DrawSmoothingRangeCells(band, _mobileGuardFullRangeProp);
                    DrawSmoothingRangeRow("Headset Full Range (m)", _vrGuardFullRangeProp, _headsetGuardRangeCells,
                        _headsetGuardRangeProps);
                    DrawSmoothingRangeRow("Desktop Full Range (m)", _desktopGuardFullRangeProp, _desktopGuardRangeCells,
                        _desktopGuardRangeProps);
                    DrawSmoothingRangeRow("Mobile Full Range (m)", _mobileGuardFullRangeProp, _mobileGuardRangeCells,
                        _mobileGuardRangeProps);
                }

                if (_guardWatchesEveryCameraProp != null)
                    FaceCueEditorDrawers.Field(_guardWatchesEveryCameraProp, "Watch Every Camera When Untagged",
                        FieldTier.DevOnly);
                if (_guardCatchesLateCamerasProp != null)
                    FaceCueEditorDrawers.Field(_guardCatchesLateCamerasProp, "Cover Follow Cameras", FieldTier.DevOnly);
                if (_countMissesInReleaseProp != null)
                    FaceCueEditorDrawers.Field(_countMissesInReleaseProp, "Count Misses In Release Builds",
                        FieldTier.DevOnly);

                if (Application.isPlaying && brain != null && _coordinatedModeProp != null && _coordinatedModeProp.boolValue)
                {
                    FaceCueEditorDrawers.ReadOnlyTextRow("Using", BuildReappearanceGuardLine(brain), FieldTier.Expert,
                        tooltip: "What the guard is doing for this character, with Auto's choice shown.");
                    FaceCueEditorDrawers.ReadOnlyTextRow("This Frame",
                        brain.ReappearanceGuardActing ? "working" : "idle",
                        FieldTier.Expert, tooltip: "Whether the guard is doing extra work for this character on this frame.");
                    FaceCueEditorDrawers.ReadOnlyTextRow("Extra Frames Animated",
                        brain.GuardForcedCulledFrames.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        FieldTier.Expert,
                        tooltip: "How many frames of extra work the guard has added for this character, since it was " +
                        "enabled.");
                    FaceCueEditorDrawers.ReadOnlyTextRow("Missed Reappearances",
                        brain.MissedReappearances.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        FieldTier.Expert,
                        tooltip: "Times this character came back into view without the guard covering it, since it was enabled. " +
                        "Under Auto, the first one makes the guard cover every way back while the character is within the " +
                        "Full Range.");
                    FaceCueEditorDrawers.ReadOnlyTextRow("Follow Camera Returns",
                        brain.CaughtLateReappearances.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        FieldTier.Expert,
                        tooltip: "Times a follow camera brought this character back into view and the guard covered it, since " +
                        "it was enabled.");
                }
            }, nested: true, error: red, warning: warning != null, gateOn: red || warning != null ? (FieldTier?)null : FieldTier.Expert,
               helpKey: "facecuebraineditor.reappearance_animation_guard", cullKey: "ReappearanceAnimationGuard",
               tooltip: _reappearanceAnimationGuardProp.tooltip);
        }


        string ReappearanceGuardWarning(FaceCueBrain brain)
        {
            if (brain == null || _reappearanceAnimationGuardProp == null) return null;
            var mode = (ReappearanceAnimationGuardMode)_reappearanceAnimationGuardProp.enumValueIndex;
            bool fullFallsBack = mode == ReappearanceAnimationGuardMode.Full && !VisibilityFreezeOn;
            if (mode != ReappearanceAnimationGuardMode.Minimal && !fullFallsBack) return null;

            bool canWatch = brain.ReappearanceGuardCanWatch(out bool animatePhysics);
            if (Application.isPlaying && brain.ResolvedReappearanceGuard != FaceCueBrain.ReappearanceGuardResolved.NoAnimator)
                canWatch = brain.ReappearanceGuardHasCamera;
            if (canWatch) return null;
            return animatePhysics ? ReappearanceGuardAnimatePhysics : ReappearanceGuardNoCamera;
        }

        static string BuildReappearanceGuardLine(FaceCueBrain brain)
        {
            switch (brain.ResolvedReappearanceGuard)
            {
                case FaceCueBrain.ReappearanceGuardResolved.NotNeeded:
                    return "not needed, the Animator always animates";
                case FaceCueBrain.ReappearanceGuardResolved.None:
                    return "None";
                case FaceCueBrain.ReappearanceGuardResolved.Minimal:
                    if (brain.HoldingPose && brain.ReappearanceGuardHasCamera) return "Minimal, holding the pose";
                    if (brain.ReappearanceGuardBeyondFullRange)
                        return brain.ReappearanceGuardHasCamera
                            ? "Minimal, farther than the Full Range"
                            : "Minimal, farther than the Full Range, with no camera to watch";
                    if (!brain.ReappearanceGuardHasCamera) return "Minimal, with no camera to watch";
                    return brain.ReappearanceGuardWatchingEveryCamera
                        ? "Minimal, watching every camera since none is tagged MainCamera"
                        : "Minimal";
                case FaceCueBrain.ReappearanceGuardResolved.Full:
                    if (brain.HoldingPose)
                        return brain.ReappearanceGuardHasCamera
                            ? "Full, acting as Minimal while the pose is held"
                            : "Full, acting as Minimal while the pose is held, with no camera to watch";
                    return brain.ReappearanceGuardEscalated ? "Full, after a missed reappearance" : "Full";
                default:
                    return "no humanoid Animator found";
            }
        }






        void DrawSolveScheduleSection()
        {
            if (_solveThreadsProp == null || _applyAtProp == null) return;

            var threads = _solveThreadsProp.enumValueIndex == (int)FacialSolveThreads.Auto
                ? FaceCueBrain.DefaultSolveThreads
                : (FacialSolveThreads)_solveThreadsProp.enumValueIndex;
            var applyAt = _applyAtProp.enumValueIndex == (int)FacialApplyAt.Auto
                ? FaceCueBrain.DefaultApplyAt
                : (FacialApplyAt)_applyAtProp.enumValueIndex;
            bool workers = threads == FacialSolveThreads.WorkerThreads;
            bool atStep = workers && (applyAt == FacialApplyAt.AtPostLateUpdate || applyAt == FacialApplyAt.BeforeSkinning);
            bool lateApply = workers && applyAt != FacialApplyAt.CharacterLateUpdate;



            bool sharedSeed = _seedModeProp != null && _seedModeProp.enumValueIndex == (int)FacialSeedMode.SharedGlobal
                && workers;


            var owner = target as FaceCueBrain;
            bool conflicts = owner != null && HasConflictWarnings(owner);
            using (FaceCueEditorDrawers.PendingHeaderIcon(conflicts ? FaceCueEditorDrawers.WarningIcon : null))
            FaceCueEditorDrawers.Section("Solve Schedule", ref _solveScheduleExpanded, () =>
            {
                bool coordinated = _coordinatedModeProp != null && _coordinatedModeProp.boolValue;
                if (!coordinated)
                    FaceCueEditorDrawers.InfoBox(
                        "These settings do nothing while the shared clock is off: each part of the face then updates " +
                        "itself, on the main thread.", MessageType.Info);

                using (new EditorGUI.DisabledScope(!coordinated))
                {
                    FaceCueEditorDrawers.EnumDropdownField(_solveThreadsProp, "Solve",
                        new EnumSegment[]
                        {
                            new((int)FacialSolveThreads.Auto,
                                "Auto (" + ThreadsLabel(FaceCueBrain.DefaultSolveThreads) + ")"),
                            new((int)FacialSolveThreads.MainThread,    "Main Thread"),
                            new((int)FacialSolveThreads.WorkerThreads, "Worker Threads"),
                        }, FieldTier.Advanced);



                    if (workers)
                    {
                        bool dev = FaceCueVisibility.DeveloperSurfacesVisible;
                        bool beforeSkinning = dev || _applyAtProp.enumValueIndex == (int)FacialApplyAt.BeforeSkinning;
                        FaceCueEditorDrawers.EnumDropdownField(_applyAtProp, "Apply At",
                            beforeSkinning ? ApplyAtSegmentsWithBeforeSkinning : ApplyAtSegments, FieldTier.Advanced);
                    }



                    using (new EditorGUI.DisabledScope(atStep))
                    {
                        if (_protectConsistentWriteTimingProp != null)
                            FaceCueEditorDrawers.Field(_protectConsistentWriteTimingProp, "Protect Consistent Write Timing", FieldTier.DevOnly);
                    }
                }

                if (sharedSeed)
                    FaceCueEditorDrawers.InfoBox(
                        "Runs on the main thread whatever Solve says, because its Seed Mode is Shared: a character " +
                        "drawing on Unity's shared random stream cannot be worked out on worker threads. Set Seed Mode " +
                        "to Unique or Custom, under Variation, to let this character use the worker threads.",
                        MessageType.Warning);



                bool protectsTiming = _protectConsistentWriteTimingProp != null && _protectConsistentWriteTimingProp.boolValue;
                using (new EditorGUI.DisabledScope(!coordinated || !(atStep || protectsTiming)))
                {
                    if (_stepLossScopeProp != null)
                        FaceCueEditorDrawers.EnumDropdownField(_stepLossScopeProp, "Lost Step Counting",
                            new EnumSegment[]
                            {
                                new((int)FacialStepLossScope.Scene,             "Per Scene"),
                                new((int)FacialStepLossScope.Session,           "Per Session"),
                                new((int)FacialStepLossScope.RetryAfterAMinute, "Retry After a Minute"),
                            }, FieldTier.DevOnly);
                }



                var brain = target as FaceCueBrain;
                string reason = brain != null ? brain.MainThreadReasonForInspector : "";
                if (reason.Length > 0 && !(sharedSeed && reason.Contains("Seed Mode")))
                    FaceCueEditorDrawers.InfoBox(reason, MessageType.Warning);
                string point = brain != null ? brain.ApplyPointNoticeForInspector : "";
                if (point.Length > 0) FaceCueEditorDrawers.InfoBox(point, MessageType.Warning);

                DrawConflicts(brain, lateApply);
            }, nested: true, cullKey: "SolveSchedule", gateOn: FieldTier.Basic, warning: sharedSeed,
                helpKey: "facecuebraineditor.solve_schedule");
        }

        const string ConstraintsDontAskKey = "FaceCue.ConstraintsAfterFaceCue.DontAsk";

        const string AudioDontAskKey = "FaceCue.AudioAfterFaceCue.DontAsk";
        const string ConstraintsField = "_unityConstraintsAfterFaceCue";
        const string AudioField = "_unityAudioAfterFaceCue";




        void DrawConflictResolution()
        {
            var settings = FaceCueProjectSettingsAccess.Serialized();
            if (settings == null)
            {
                DrawProjectSettingsNotice();
                return;
            }
            var constraints = settings.FindProperty(ConstraintsField);
            var audio = settings.FindProperty(AudioField);
            if (constraints == null || audio == null) return;

            FaceCueEditorDrawers.Title("Conflict Resolutions", "Applies to the whole project", () =>
            {
                DrawResolutionRow(constraints, "Run Unity Constraints After FaceCue", RequestConstraintsAfterFaceCue,
                    FaceCueEngineStepTiming.Constraints, FaceCueProjectSettings.UnityConstraintsAfterFaceCue,
                    "Unity's constraint step could not be found in the player loop, so Unity's constraints keep their own " +
                    "timing for this session. The Console has the details.");
                DrawResolutionRow(audio, "Run Unity Audio After FaceCue", RequestAudioAfterFaceCue,
                    FaceCueEngineStepTiming.Audio, FaceCueProjectSettings.UnityAudioAfterFaceCue,
                    "Unity's audio step could not be found in the player loop, so Unity's sounds keep their own timing for " +
                    "this session. The Console has the details.");
            }, gateOn: FieldTier.Advanced);
        }

        void DrawResolutionRow(SerializedProperty prop, string label, Action<bool> request, FaceCueEngineStepTiming step,
            bool runtimeValue, string unavailable)
        {
            bool before = prop.boolValue;
            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.Field(prop, label, FieldTier.Advanced);
            if (EditorGUI.EndChangeCheck() && prop.boolValue != before)
            {
                bool on = prop.boolValue;
                prop.boolValue = before;
                request(on);
            }

            if (!Application.isPlaying) return;
            if (step.Unavailable)
                FaceCueEditorDrawers.InfoBox(unavailable, MessageType.Warning, FieldTier.Advanced);
            else if (runtimeValue != prop.boolValue)
                FaceCueEditorDrawers.InfoBox("A script has turned this " + (runtimeValue ? "on" : "off") + " for this session.",
                    MessageType.Info, FieldTier.Advanced);
        }



        internal static void RequestConstraintsAfterFaceCue(bool on)
        {
            if (!on || EditorPrefs.GetBool(ConstraintsDontAskKey, false))
            {
                WriteProjectSwitch(ConstraintsField, on);
                return;
            }
            FaceCueEditorDrawers.ShowConfirmDialogWithDontAsk(
                "Run Every Unity Constraint After FaceCue?",
                "This changes when EVERY Unity constraint in the project runs, not only the ones that follow a FaceCue " +
                "character. Each one will run after FaceCue's update, instead of before every LateUpdate.\n\n" +
                "A constraint that follows a bone FaceCue moves, a prop held to the head for example, will then follow " +
                "the character as drawn. Anywhere else in the project, a script that reads a constrained object in its " +
                "LateUpdate will read the previous frame's result, so a camera or an effect that follows a constrained " +
                "object can trail it by a frame.\n\n" +
                "If only a few objects need to follow a character, consider a small script that moves them after " +
                "FaceCue's update instead. It changes nothing else. The documentation shows how.",
                confirmLabel: "Turn On",
                cancelLabel: "Cancel",
                dontAskLabel: "Don't Ask Again",
                onConfirm: dontAskAgain =>
                {
                    if (dontAskAgain) EditorPrefs.SetBool(ConstraintsDontAskKey, true);
                    WriteProjectSwitch(ConstraintsField, true);
                });
        }


        internal static void RequestAudioAfterFaceCue(bool on)
        {
            if (!on || EditorPrefs.GetBool(AudioDontAskKey, false))
            {
                WriteProjectSwitch(AudioField, on);
                return;
            }
            FaceCueEditorDrawers.ShowConfirmDialogWithDontAsk(
                "Place Every Unity Sound After FaceCue?",
                "This changes when EVERY sound in the project is placed, not only the ones on a FaceCue character. Unity will " +
                "place each sound after FaceCue's update, instead of just before it.\n\n" +
                "It is most likely safe: sounds are only placed later in the same frame, and a sound that is not on a bone " +
                "FaceCue moves sounds the same either way. FaceCue asks anyway, because the change applies to the whole " +
                "project.\n\n" +
                "It matters for a sound on one of the bones FaceCue moves, a voice placed at the mouth for example, which " +
                "will then come from the character as drawn, and turn away with the head when it looks away.",
                confirmLabel: "Turn On",
                cancelLabel: "Cancel",
                dontAskLabel: "Don't Ask Again",
                onConfirm: dontAskAgain =>
                {
                    if (dontAskAgain) EditorPrefs.SetBool(AudioDontAskKey, true);
                    WriteProjectSwitch(AudioField, true);
                });
        }

        const string CaptureDontAskKey = "FaceCue.FollowCaptureTime.DontAsk";
        const string CaptureField = "_followCaptureTime";




        void DrawCaptureTiming()
        {
            if (FaceCueProjectSettingsAccess.Serialized() == null)
            {
                DrawProjectSettingsNotice();
                return;
            }
            _captureTimingBody ??= DrawCaptureTimingBody;
            FaceCueEditorDrawers.Title("Recording", "Applies to the whole project", _captureTimingBody,
                ref _captureTimingExpanded, withLine: false, gateOn: FieldTier.DevOnly, cullKey: "CaptureTiming");
        }


        Action _captureTimingBody;
        Action _captureTimingRows;

        void DrawCaptureTimingBody()
        {
            _captureTimingRows ??= DrawCaptureTimingRows;
            FaceCueEditorDrawers.HeadlessBox(_captureTimingRows);
        }

        void DrawCaptureTimingRows()
        {
            var capture = FaceCueProjectSettingsAccess.Serialized()?.FindProperty(CaptureField);
            if (capture == null) return;

            bool before = capture.boolValue;
            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.Field(capture, "Follow Capture Time", FieldTier.DevOnly);
            if (EditorGUI.EndChangeCheck() && capture.boolValue != before)
            {
                bool on = capture.boolValue;
                capture.boolValue = before;
                RequestFollowCaptureTime(on);
            }

            bool runtimeValue = FaceCueProjectSettings.FollowCaptureTime;
            if (Application.isPlaying && runtimeValue != capture.boolValue)
                FaceCueEditorDrawers.InfoBox("A script has turned this " + (runtimeValue ? "on" : "off") + " for this session.",
                    MessageType.Info, FieldTier.DevOnly);
        }


        internal static void RequestFollowCaptureTime(bool on)
        {
            if (!on || EditorPrefs.GetBool(CaptureDontAskKey, false))
            {
                WriteProjectSwitch(CaptureField, on);
                return;
            }
            FaceCueEditorDrawers.ShowConfirmDialogWithDontAsk(
                "Follow Capture Time for Every Character?",
                "This changes how EVERY FaceCue character in the project keeps time, not only this one. While a recording " +
                "steps the game one frame at a time, the Unity Recorder on Constant playback for example, FaceCue follows " +
                "the recording's time instead of the clock on the wall.\n\n" +
                "Outside such a recording nothing changes: play in real time, and a recording on Variable playback, are " +
                "timed the same either way. FaceCue asks anyway, because the change applies to the whole project.",
                confirmLabel: "Turn On",
                cancelLabel: "Cancel",
                dontAskLabel: "Don't Ask Again",
                onConfirm: dontAskAgain =>
                {
                    if (dontAskAgain) EditorPrefs.SetBool(CaptureDontAskKey, true);
                    WriteProjectSwitch(CaptureField, true);
                });
        }


        static void WriteProjectSwitch(string field, bool on)
        {
            var settings = FaceCueProjectSettingsAccess.Serialized();
            var prop = settings?.FindProperty(field);
            if (prop == null || prop.boolValue == on) return;
            prop.boolValue = on;
            settings.ApplyModifiedProperties();
            AssetDatabase.SaveAssetIfDirty(settings.targetObject);

            RequestWiringRescan();
        }


        void DrawProjectSettingsNotice()
        {
            if (FaceCueProjectSettingsAccess.CurrentStatus != FaceCueProjectSettingsAccess.Status.Unreadable) return;

            string notice = FaceCueProjectSettingsAccess.RepairFailed
                ? "Repair couldn't fix the FaceCue project settings.\n\n" +
                  "Recreate starts over with fresh settings and moves the old file to the trash."
                : "The FaceCue project settings can't be read, so every character uses the standard settings until they " +
                  "are fixed.\n\n" +
                  "Repair keeps your choices. Recreate starts over with fresh settings and moves the old file to the trash.";

            FaceCueEditorDrawers.Title("Conflict Resolutions", "Applies to the whole project", () =>
            {
                FaceCueEditorDrawers.InfoBox(notice, MessageType.Warning, FieldTier.Basic);
                if (!FaceCueProjectSettingsAccess.RepairFailed)
                    FaceCueEditorDrawers.Button("Repair", FaceCueProjectSettingsAccess.RequestRepair);
                FaceCueEditorDrawers.Button("Recreate With Defaults", FaceCueProjectSettingsAccess.RequestRecreate);
            }, gateOn: FieldTier.Basic);
        }

        static string ThreadsLabel(FacialSolveThreads threads) => threads switch
        {
            FacialSolveThreads.MainThread    => "Main Thread",
            FacialSolveThreads.WorkerThreads => "Worker Threads",
            _                                => "Auto",
        };

        static readonly EnumSegment[] ApplyAtSegments =
        {
            new((int)FacialApplyAt.Auto, "Auto (" + ApplyAtLabel(FaceCueBrain.DefaultApplyAt) + ")"),
            new((int)FacialApplyAt.CharacterLateUpdate,  "At Character LateUpdate"),
            new((int)FacialApplyAt.AfterEveryLateUpdate, "After Every LateUpdate"),
            new((int)FacialApplyAt.AtPostLateUpdate,     "At PostLateUpdate"),
        };

        static readonly EnumSegment[] ApplyAtSegmentsWithBeforeSkinning =
        {
            new((int)FacialApplyAt.Auto, "Auto (" + ApplyAtLabel(FaceCueBrain.DefaultApplyAt) + ")"),
            new((int)FacialApplyAt.CharacterLateUpdate,  "At Character LateUpdate"),
            new((int)FacialApplyAt.AfterEveryLateUpdate, "After Every LateUpdate"),
            new((int)FacialApplyAt.AtPostLateUpdate,     "At PostLateUpdate"),
            new((int)FacialApplyAt.BeforeSkinning,       "Before Skinning"),
        };

        static string ApplyAtLabel(FacialApplyAt applyAt) => applyAt switch
        {
            FacialApplyAt.CharacterLateUpdate  => "At Character LateUpdate",
            FacialApplyAt.AfterEveryLateUpdate => "After Every LateUpdate",
            FacialApplyAt.AtPostLateUpdate     => "At PostLateUpdate",
            FacialApplyAt.BeforeSkinning       => "Before Skinning",
            _                                  => "Auto",
        };

        static readonly FaceCueWiringCheck.Category[] WiringCategories =
        {
            FaceCueWiringCheck.Category.VrmInstance,
            FaceCueWiringCheck.Category.CharacterCreatorBoneDriver,
            FaceCueWiringCheck.Category.UnityConstraints,
            FaceCueWiringCheck.Category.WorldParticles,
            FaceCueWiringCheck.Category.Audio,
            FaceCueWiringCheck.Category.Scripts,
            FaceCueWiringCheck.Category.PlacedMeshes,
        };



        static int s_wiringVersion;


        internal static int WiringVersion => s_wiringVersion;

        internal static void RequestWiringRescan()
        {
            s_wiringVersion++;
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }









        void DrawConflicts(FaceCueBrain brain, bool lateApply)
        {
            if (brain == null) return;
            FaceCueEditorDrawers.Section("Conflicts", ref _conflictsExpanded, () =>
            {
                DrawConflictResolution();

                FaceCueWriteConflicts.Result measured = FaceCueWriteConflicts.Get(brain);


                if (lateApply || measured.Any)
                {
                    FaceCueEditorDrawers.Title("Write Conflict Detection",
                        measured.FromLastPlay ? "From the last play" : "Measured while you play", () =>
                    {
                        if (_reportConflictsProp != null)
                            FaceCueEditorDrawers.Field(_reportConflictsProp, "Report Conflicts", FieldTier.Advanced);
                        DrawMeasuredCard(brain, measured, FaceCueWriteConflicts.Kind.BonesMoved);
                        DrawMeasuredCard(brain, measured, FaceCueWriteConflicts.Kind.EarlyCalls);
                    }, gateOn: measured.Any ? FieldTier.Basic : FieldTier.Advanced);
                }

                FaceCueEditorDrawers.Title("Conflict Assessment", "Predicted from the open scenes", () =>
                {


                    foreach (var category in WiringCategories)
                    {
                        int count = FaceCueWiringCheck.CountOf(_wiringFindings, category);
                        if (count == 0) continue;
                        FaceCueFindingCard.Draw(FaceCueWiringCheck.Icon(category), FaceCueWiringCheck.Title(category),
                            FaceCueWiringCheck.Summary(category, count),
                            "See Options", () => FaceCueWiringPopup.Show(brain, category, GUILayoutUtility.GetLastRect()));
                    }
                    FaceCueEditorDrawers.Button(new GUIContent("Rerun Assessment",
                            "Looks through the open scenes again for components that may read this character's bones too early."),
                        () => ScanWiring(brain, brain.ResolvedSolveSchedule));
                    int dismissedCount = brain.DismissedWiringFindings.Count;
                    if (dismissedCount > 0)
                        FaceCueEditorDrawers.Button(new GUIContent("Restore Dismissed (" + dismissedCount + ")",
                                "Brings back every finding dismissed on this character."),
                            () => RestoreDismissed(brain, null));
                }, gateOn: FieldTier.Basic);
            }, nested: true, cullKey: "Conflicts", warning: HasConflictWarnings(brain));
        }


        static void DrawMeasuredCard(FaceCueBrain brain, FaceCueWriteConflicts.Result measured, FaceCueWriteConflicts.Kind kind)
        {
            if (FaceCueWriteConflicts.CountOf(kind, measured) == 0) return;
            FaceCueFindingCard.Draw(FaceCueWriteConflicts.Icon(kind), FaceCueWriteConflicts.Title(kind),
                FaceCueWriteConflicts.Summary(kind, measured),
                "See Options", () => FaceCueWiringPopup.Show(brain, kind, GUILayoutUtility.GetLastRect()));
        }



        bool HasConflictWarnings(FaceCueBrain brain)
        {
            if (FaceCueProjectSettingsAccess.CurrentStatus == FaceCueProjectSettingsAccess.Status.Unreadable) return true;
            FacialSolveSchedule schedule = brain.ResolvedSolveSchedule;
            if (!_wiringScanned || _wiringScannedVersion != s_wiringVersion || _wiringScannedFor != schedule)
                ScanWiring(brain, schedule);
            if (FaceCueWriteConflicts.Get(brain).Any) return true;
            foreach (var category in WiringCategories)
                if (FaceCueWiringCheck.CountOf(_wiringFindings, category) > 0) return true;
            return false;
        }



        internal static void DrawFixButton(FaceCueWiringCheck.Category category, FaceCueBrain brain)
        {
            if (!FaceCueWiringCheck.OffersFix(category)) return;
            if (category == FaceCueWiringCheck.Category.VrmInstance)
                FaceCueEditorDrawers.Button(new GUIContent("Add FaceCue VRM Bridge",
                        "Adds the bridge beside this character's VRM Instance. Nothing changes on the VRM Instance as saved."),
                    () => AddVrmBridge(brain));
            else if (category == FaceCueWiringCheck.Category.CharacterCreatorBoneDriver)
                FaceCueEditorDrawers.Button(new GUIContent("Add FaceCue Character Creator Bridge",
                        "Adds the bridge to this character's model root. Nothing changes on the Bone Driver as saved."),
                    () => AddCharacterCreatorBridge(brain));
            else if (category == FaceCueWiringCheck.Category.UnityConstraints)
                FaceCueEditorDrawers.Button(new GUIContent("Run Unity Constraints After FaceCue",
                        "Changes when Unity runs every constraint in the project, not only this character's."),
                    () => RequestConstraintsAfterFaceCue(true));
            else if (category == FaceCueWiringCheck.Category.Audio)
                FaceCueEditorDrawers.Button(new GUIContent("Run Unity Audio After FaceCue",
                        "Changes when Unity places every sound in the project, not only this character's."),
                    () => RequestAudioAfterFaceCue(true));
        }



        internal static void AddVrmBridge(FaceCueBrain brain)
        {
            if (brain == null) return;
            Component instance = FaceCueVrmBridge.FindInstance(brain.CharacterRoot);
            if (instance == null) instance = FaceCueVrmBridge.FindInstance(brain.gameObject);
            if (instance == null || instance.GetComponent<FaceCueVrmBridge>() != null) return;
            Undo.AddComponent<FaceCueVrmBridge>(instance.gameObject);
            RequestWiringRescan();
        }



        internal static void AddCharacterCreatorBridge(FaceCueBrain brain)
        {
            if (brain == null) return;
            GameObject character = brain.CharacterRoot != null ? brain.CharacterRoot : brain.gameObject;
            var existing = CharacterCreatorBridgeHost.Existing(character);
            if (existing != null)
            {
                Undo.RecordObject(existing, "Turn On FaceCue Character Creator Bridge");
                existing.enabled = true;
            }
            else
            {
                GameObject host = CharacterCreatorBridgeHost.Find(character);
                if (host == null) return;
                Undo.AddComponent<FaceCueCharacterCreatorBridge>(host);
            }
            RequestWiringRescan();
        }



        internal static void RestoreDismissed(FaceCueBrain brain, ICollection<string> keys)
        {
            if (brain == null || brain.DismissedWiringFindings.Count == 0) return;
            Undo.RecordObject(brain, "Restore Dismissed Wiring Findings");
            if (keys == null) brain.DismissedWiringFindings.Clear();
            else brain.DismissedWiringFindings.RemoveAll(keys.Contains);
            EditorUtility.SetDirty(brain);
            RequestWiringRescan();
        }

        void ScanWiring(FaceCueBrain brain, FacialSolveSchedule schedule)
        {
            _wiringFindings = FaceCueWiringCheck.Scan(brain);
            _wiringScanned = true;
            _wiringScannedVersion = s_wiringVersion;
            _wiringScannedFor = schedule;
        }


        bool RateTableSmoothsOffNear()
        {
            foreach (var t in targets)
                if (t is FaceCueBrain brain && brain.RateTableSmoothsOffNear) return true;
            return false;
        }



        void DrawRateTable()
        {
            if (_rateBandsProp == null || _rateTable == null) return;

            if (_rateTableCalculationProp != null)
                FaceCueEditorDrawers.Field(_rateTableCalculationProp, "Calculation on Adapted Rate", FieldTier.Advanced);


            bool auto = _displaySmoothingProp != null
                && (DisplaySmoothingMode)_displaySmoothingProp.intValue == DisplaySmoothingMode.Auto;
            if (auto && DistanceRateOn && RateTableSmoothsOffNear())
                FaceCueEditorDrawers.InfoBox(
                    "We don't recommend turning smoothing off on a band this close to the camera. You can, but a " +
                    "character's motion there may look choppy in regular play, and more so under heavy load.",
                    MessageType.Warning);

            _rateTable.Draw("Rate Table");

            FaceCueEditorDrawers.Section("Floors", ref _rateFloorsExpanded, () =>
            {
                if (_floorEyesHzProp != null) FaceCueEditorDrawers.Field(_floorEyesHzProp, "Eyes", FieldTier.Basic);
                if (_floorBreathHzProp != null) FaceCueEditorDrawers.Field(_floorBreathHzProp, "Breath", FieldTier.Basic);
                if (_floorProsodyHzProp != null) FaceCueEditorDrawers.Field(_floorProsodyHzProp, "Prosody", FieldTier.Basic);
                if (_floorEmotionHzProp != null) FaceCueEditorDrawers.Field(_floorEmotionHzProp, "Emotion", FieldTier.Basic);
                if (_trackingMotionThresholdProp != null)
                    FaceCueEditorDrawers.Field(_trackingMotionThresholdProp, "Tracking Motion (m)", FieldTier.Advanced);
                if (_trackingMotionWindowProp != null)
                    FaceCueEditorDrawers.Field(_trackingMotionWindowProp, "Tracking Window (s)", FieldTier.Advanced);
            }, nested: true, cullKey: "RateFloors");
        }




        bool VisibilityCamerasInUse()
        {
            if (_visibilitySourceProp != null
                && _visibilitySourceProp.enumValueIndex == (int)FacialVisibilitySource.CustomCameras)
                return true;
            if (_visibilityFallbackChainProp == null || !_visibilityFallbackChainProp.isArray) return false;
            for (int i = 0; i < _visibilityFallbackChainProp.arraySize; i++)
            {
                var elem = _visibilityFallbackChainProp.GetArrayElementAtIndex(i);
                if (elem.FindPropertyRelative("Source").enumValueIndex == (int)FacialVisibilitySource.CustomCameras
                    && elem.FindPropertyRelative("Enabled").boolValue)
                    return true;
            }
            return false;
        }




        void BuildVisibilityLists()
        {
            if (_visibilityFallbackChainProp != null && _visibilityFallbackChainProp.isArray)
            {
                _visibilityChainList = new ThemedReorderableList(
                    serializedObject, _visibilityFallbackChainProp, title: null,
                    FieldTier.Advanced, allowAddRemove: false);
                _visibilityChainList.Inner.elementHeightCallback = idx =>
                    ThemedReorderableList.ElementHeightWithPadding(EditorGUIUtility.singleLineHeight);
                _visibilityChainList.Inner.drawElementCallback = DrawVisibilityChainRow;
            }

            if (_visibilityCamerasProp != null && _visibilityCamerasProp.isArray)
                _visibilityCamerasList = new ThemedReorderableList(
                    serializedObject, _visibilityCamerasProp, title: null,
                    FieldTier.Basic, allowAddRemove: true);
        }

        void DrawVisibilityChainRow(Rect rect, int idx, bool active, bool focused)
        {
            if (_visibilityFallbackChainProp == null || idx < 0 || idx >= _visibilityFallbackChainProp.arraySize) return;

            var elem = _visibilityFallbackChainProp.GetArrayElementAtIndex(idx);
            var sourceProp = elem.FindPropertyRelative("Source");
            var enabledProp = elem.FindPropertyRelative("Enabled");
            var source = (FacialVisibilitySource)sourceProp.enumValueIndex;
            bool isPrimary = _visibilitySourceProp != null
                && source == (FacialVisibilitySource)_visibilitySourceProp.enumValueIndex;

            rect = ThemedReorderableList.InsetElementContent(rect);
            rect.height = EditorGUIUtility.singleLineHeight;
            const float toggleW = 18f;
            var toggleRect = new Rect(rect.x, rect.y, toggleW, rect.height);
            var labelRect  = new Rect(rect.x + toggleW + 4f, rect.y, rect.width - toggleW - 4f, rect.height);

            using (new EditorGUI.DisabledScope(isPrimary))
            {
                bool shown = isPrimary || enabledProp.boolValue;
                bool next = EditorGUI.Toggle(toggleRect, shown);
                if (!isPrimary) enabledProp.boolValue = next;
            }

            bool on = isPrimary || enabledProp.boolValue;
            using (new EditorGUI.DisabledScope(!on))
            {
                string suffix = isPrimary ? "  (Primary)" : on ? "" : "  (Skipped)";
                EditorGUI.LabelField(labelRect, VisibilitySourceLabel(source) + suffix);
            }
        }







        string BuildConfiguredLine(FaceCueBrain brain)
        {
            if (_calculationRateTierProp == null || _outputRateTierProp == null) return null;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var calcTier = (FacialRateTier)_calculationRateTierProp.intValue;
            bool follows = calcTier == FacialRateTier.MatchOutput;

            if (Application.isPlaying && brain != null)
            {
                int configured = brain.ConfiguredCalculationRate;
                return (configured > 0 ? "Calculation " + configured : "Calculation follows") + ", writes "
                    + brain.ConfiguredOutputRateHz.ToString("0.#", inv);
            }

            int customCalc = _customCalculationRateProp != null ? _customCalculationRateProp.intValue : 0;
            int customOut = _customOutputRateProp != null ? _customOutputRateProp.intValue : 0;
            var outputTier = (FacialRateTier)_outputRateTierProp.intValue;
            int calc = FaceCueBrain.ResolveCalculationRate(calcTier, customCalc, outputTier, customOut);
            string calcText = follows ? "Calculation follows" : "Calculation " + calc;

            if (outputTier != FacialRateTier.MatchDisplay)
            {
                string line = calcText + ", writes " + FaceCueBrain.ResolveOutputRate(outputTier, customOut, calc);


                if (!follows && FaceCueBrain.ResolveRate(outputTier, customOut) > calc)
                    line += " (capped by the calculation rate)";
                return line;
            }


            int frames = _displayRateDivisorProp != null
                ? ((FacialDisplayDivisor)_displayRateDivisorProp.intValue).Frames()
                : 1;
            string every = frames == 1 ? "every frame" : "every " + (frames == 2 ? "2nd" : "4th") + " frame";
            int minimum = _displayRateMinimumProp != null ? _displayRateMinimumProp.intValue : 0;
            int maximum = _displayRateMaximumProp != null ? _displayRateMaximumProp.intValue : 0;
            return calcText + ", writes " + every
                + (minimum > 0 || maximum > 0 ? ", within " + minimum + " to " + maximum : "");
        }



        string BuildAdaptedLine(FaceCueBrain brain)
        {
            if (!Application.isPlaying || brain == null) return null;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            string line = "Calculation " + brain.ResolvedCalculationRateHz.ToString("0.#", inv)
                + ", writes " + brain.ResolvedOutputRateHz.ToString("0.#", inv);
            if (brain.DisplaySmoothingStrengthForHarness > 0f) line += ", smoothed";


            if (_outputRateTierProp != null && _outputRateTierProp.intValue == (int)FacialRateTier.MatchDisplay
                && brain.FrameDropsRateHz <= 0f)
            {
                int minimum = _displayRateMinimumProp != null ? _displayRateMinimumProp.intValue : 0;
                int maximum = _displayRateMaximumProp != null ? _displayRateMaximumProp.intValue : 0;
                switch (brain.DisplayPeriodDecidedBy)
                {
                    case FaceCueBrain.DisplayPeriodDecision.MinimumRaisedDivisor:
                        line += ", raised to every " + brain.DisplayPeriodFrames + " frames by the range's lowest " + minimum;
                        break;
                    case FaceCueBrain.DisplayPeriodDecision.MaximumLoweredDivisor:
                        line += ", lowered to every " + brain.DisplayPeriodFrames + " frames by the range's highest " + maximum;
                        break;
                    case FaceCueBrain.DisplayPeriodDecision.MaximumRate:
                        line += ", held at the range's highest " + maximum;
                        break;
                }
            }

            float display = brain.SmoothedRenderRateForHarness;
            if (display > 0f) line += ", display ~" + Mathf.RoundToInt(display) + " fps";
            return line;
        }


        string BuildAdaptedByLine(FaceCueBrain brain)
        {
            if (!Application.isPlaying || brain == null) return null;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            string row;
            switch (brain.ClockAdaptedBy)
            {
                case FaceCueBrain.ClockAdaptationRow.RenderedFramesOnly:
                    row = "Generated Frames, one write per rendered frame";
                    break;
                case FaceCueBrain.ClockAdaptationRow.KeepRateAndSmooth:
                    row = "Generated Frames, rate kept";
                    break;
                case FaceCueBrain.ClockAdaptationRow.FrameDrops:
                    row = "Frame Drops, at " + brain.FrameDropsRateHz.ToString("0.#", inv);
                    break;
                default:
                    row = null;
                    break;
            }
            string table = brain.TryGetAppliedCell(out _, out _)
                ? "Rate Table (band " + (brain.CurrentBandIndex + 1) + ", " + ActivityLabel(brain.CurrentActivity) + ")"
                : null;
            if (table != null && row != null) return table + ", then " + row;
            return table ?? row ?? "nothing, the rates as configured";
        }




        void DrawDriversReadout()
        {
            FaceCueEditorDrawers.Title("Drivers", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawDriverChipRow();
                    DrawMissingDriverAdders();
                }), ref _driversExpanded, helpKey: "facecuebraineditor.drivers");
        }


        static readonly string[] DriverOrder = { "Speech", "Prosody", "Emotion", "Eyes", "Breath" };

        bool DriverPresent(int index)
        {
            switch (index)
            {
                case 0:  return _speech  != null;
                case 1:  return _prosody != null;
                case 2:  return _emotion != null;
                case 3:  return _eyes    != null;
                default: return _breath  != null;
            }
        }

        void DrawDriverChipRow()
        {
            FaceCueThemer themer = FaceCueEditorDrawers.Themer;
            float gap = themer.IndicatorChipSpacing;

            Rect row = GUILayoutUtility.GetRect(
                0f, themer.IndicatorChipHeight, GUILayout.ExpandWidth(true));
            float span = (row.width - gap * (DriverOrder.Length - 1)) / DriverOrder.Length;
            if (span <= 0f) return;

            for (int i = 0; i < DriverOrder.Length; i++)
            {
                Rect chip = new Rect(row.x + i * (span + gap), row.y, span, row.height);
                DrawIndicatorChip(chip, DriverOrder[i], DriverPresent(i));
            }
        }



        static void DrawIndicatorChip(Rect rect, string label, bool present)
        {
            FaceCueThemer themer = FaceCueEditorDrawers.Themer;

            EditorGUI.DrawRect(rect, present
                ? themer.IndicatorChipPresentBackground
                : themer.IndicatorChipAbsentBackground);

            float thickness = themer.IndicatorChipUnderlineThickness;
            EditorGUI.DrawRect(
                new Rect(rect.x, rect.yMax - thickness, rect.width, thickness),
                present ? themer.IndicatorChipPresentUnderline : themer.IndicatorChipAbsentUnderline);



            GUIStyle style = IndicatorChipStyle;
            style.normal.textColor = present
                ? themer.IndicatorChipPresentText
                : themer.IndicatorChipAbsentText;
            EditorGUI.LabelField(rect, label, style);
        }



        void DrawMissingDriverAdders()
        {
            if (targets.Length != 1 || target as FaceCueBrain == null) return;

            bool anyMissing = false;
            for (int i = 0; i < DriverOrder.Length; i++)
            {
                if (DriverPresent(i)) { continue; }
                anyMissing = true;
                break;
            }
            if (!anyMissing) return;

            GUILayout.Space(FaceCueEditorDrawers.Themer.IndicatorChipSpacing);
            EditorGUILayout.BeginHorizontal();
            for (int i = 0; i < DriverOrder.Length; i++)
            {
                if (DriverPresent(i)) continue;
                int index = i;
                FaceCueEditorDrawers.Button(
                    new GUIContent("Add " + DriverOrder[i],
                        "Add the " + DriverOrder[i] + " driver to this character."),
                    () => _pendingDriverAdd = index);
            }
            EditorGUILayout.EndHorizontal();
        }




        void FlushPendingDriverAdd()
        {
            if (_pendingDriverAdd < 0) return;
            int index = _pendingDriverAdd;
            _pendingDriverAdd = -1;

            var brain = target as FaceCueBrain;
            if (brain == null) return;

            switch (index)
            {
                case 0:  Undo.AddComponent<SpeechDriver>(brain.gameObject);  break;
                case 1:  Undo.AddComponent<ProsodyDriver>(brain.gameObject); break;
                case 2:  Undo.AddComponent<EmotionDriver>(brain.gameObject); break;
                case 3:  Undo.AddComponent<EyesDriver>(brain.gameObject);    break;
                default: Undo.AddComponent<BreathDriver>(brain.gameObject);  break;
            }


            Repaint();
        }



        bool _timestepOpenedForWarning;
        bool _setupOpenedForWarning;

        static void OpenOnWarning(bool warns, ref bool opened, ref bool expanded)
        {
            if (warns && !opened) expanded = true;
            opened = warns;
        }

        static bool Raised(Issues issues) => issues.HasError || issues.HasWarning;


        bool TimestepWarns()
        {
            var brain = target as FaceCueBrain;
            if (brain == null || _coordinatedModeProp == null || !_coordinatedModeProp.boolValue) return false;
            if (_solveThreadsProp == null || _applyAtProp == null) return false;

            bool workers = (_solveThreadsProp.enumValueIndex == (int)FacialSolveThreads.Auto
                ? FaceCueBrain.DefaultSolveThreads
                : (FacialSolveThreads)_solveThreadsProp.enumValueIndex) == FacialSolveThreads.WorkerThreads;
            bool sharedSeed = _seedModeProp != null && _seedModeProp.enumValueIndex == (int)FacialSeedMode.SharedGlobal
                && workers;
            return sharedSeed || HasConflictWarnings(brain);
        }




        bool SetupWarns()
        {
            var brain = target as FaceCueBrain;
            if (brain == null) return false;

            if (Raised(FaceCueBrainValidation.SharedRefsIssues(serializedObject, _speakerSO))) return true;
            Animator humanoid = FaceCueBrainValidation.KeptHumanoid(brain,
                _characterRootProp != null ? _characterRootProp.objectReferenceValue as GameObject : null);
            if (HumanoidJawCheck.Find(brain, humanoid) != null) return true;
            if (humanoid == null && HumanoidAvatarCheck.FindForBrain(brain) != null) return true;
            if (_breath != null && BreathFallbackCheck.Find(_breath) != null) return true;
            if (targets.Length == 1 && FaceCueSourceChecks.CharacterChecksNeedAttention(brain)) return true;

            if (LookTargetTimingLive() || WorldInputsNeedAttention()) return true;

            _catalogueCache.EnsureHealth(brain);
            if (_catalogueCache.Health == BlendshapeCatalogueSectionGUI.HealthState.NeverScanned ||
                _catalogueCache.Health == BlendshapeCatalogueSectionGUI.HealthState.Stale) return true;

            if (_speechSO != null && Raised(FaceCueBrainValidation.SpeechIssues(_speechSO, brain,
                    LibraryAlignmentChecker.KeptDriftFor(brain, LibraryAlignmentChecker.DriftChannel.Speech)))) return true;
            if (_prosodySO != null && Raised(FaceCueBrainValidation.ProsodyIssues(_prosodySO, brain,
                    LibraryAlignmentChecker.KeptDriftFor(brain, LibraryAlignmentChecker.DriftChannel.Prosody)))) return true;
            if (_breathSO != null && Raised(FaceCueBrainValidation.BreathIssues(_breathSO, brain))) return true;
            if (_emotionSO != null && Raised(FaceCueBrainValidation.EmotionIssues(_emotionSO, brain,
                    LibraryAlignmentChecker.KeptDriftFor(brain, LibraryAlignmentChecker.DriftChannel.Expression)))) return true;
            if (_eyesSO != null && Raised(FaceCueBrainValidation.EyesIssues(_eyesSO, brain,
                    LibraryAlignmentChecker.KeptDriftFor(brain, LibraryAlignmentChecker.DriftChannel.Eyes)))) return true;
            return false;
        }





        void DrawNpcSetup()
        {

            if (!_npcSetupExpanded)
                OpenOnWarning(SetupWarns(), ref _setupOpenedForWarning, ref _npcSetupExpanded);

            FaceCueEditorDrawers.Title("Setup", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawCharacterAutoSetup();
                    DrawSharedRefs();
                    DrawBrainReferences();
                    DrawSharedInputSource();
                    DrawRenderersSection();
                    DrawSpeechSection();
                    DrawProsodySection();
                    DrawEmotionSection();
                    DrawEyesSection();
                    DrawBreathSection();
                }), ref _npcSetupExpanded, helpKey: "facecuebraineditor.npc_setup");
        }





        void DrawSharedRefs()
        {
            var issues = FaceCueBrainValidation.SharedRefsIssues(serializedObject, _speakerSO);
            var brain = target as FaceCueBrain;
            Animator humanoid = FaceCueBrainValidation.KeptHumanoid(brain,
                _characterRootProp != null ? _characterRootProp.objectReferenceValue as GameObject : null);
            HumanoidJawCheck.Finding jaw = HumanoidJawCheck.Find(brain, humanoid);
            HumanoidAvatarCheck.Finding notHumanoid = humanoid == null ? HumanoidAvatarCheck.FindForBrain(brain) : null;
            bool characterChecksWarn = targets.Length == 1 && FaceCueSourceChecks.CharacterChecksNeedAttention(brain);
            FaceCueEditorDrawers.Section("Core References", ref _sharedRefsExpanded, () =>
            {
                DrawIssues(issues);
                DrawHumanoidJaw(brain, humanoid, jaw);
                DrawHumanoidAvatar(brain, humanoid, notHumanoid);
                if (targets.Length == 1 && _breath != null) BreathFallbackCheck.Draw(_breath);
                if (targets.Length == 1) FaceCueSourceChecks.DrawCharacterAttentionRows(brain);
                if (_characterRootProp != null)
                    FaceCueEditorDrawers.Field(_characterRootProp, "Character Root", FieldTier.Basic);
                if (_characterUpRefProp != null)
                    FaceCueEditorDrawers.Field(_characterUpRefProp, "Character Up", FieldTier.Advanced);
                if (_headBoneProp != null)
                    FaceCueEditorDrawers.Field(_headBoneProp, "Head Bone", FieldTier.Basic);
                DrawSharedRefsAutoSetupShortcut(issues.AutoSetupFixes);
                DrawSharedCueRegistry();
                DrawSharedAudioSource();



                if (_oneClickCharacterIdProp != null &&
                    !string.IsNullOrEmpty(_oneClickCharacterIdProp.stringValue))
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "OneClick ID", _oneClickCharacterIdProp.stringValue, FieldTier.Basic);
            
            }, nested: true, error: issues.HasError, warning: issues.HasWarning || jaw != null || notHumanoid != null || characterChecksWarn);
        }


        void DrawHumanoidAvatar(FaceCueBrain brain, Animator humanoid, HumanoidAvatarCheck.Finding notHumanoid)
        {
            if (notHumanoid != null)
            {
                FaceCueEditorDrawers.ActionInfoBox(HumanoidAvatarCheck.Notice(notHumanoid), MessageType.Warning, FieldTier.Basic,
                    "Resolve", () =>
                    {
                        var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
                        HumanoidAvatarPopup.Show(brain, notHumanoid, new Rect(mouse, Vector2.one));
                    });
                return;
            }

            if (humanoid != null || brain == null || string.IsNullOrEmpty(brain.KeptNonHumanoidModel)) return;
            if (!FaceCueTierState.ShouldRender(FieldTier.Advanced)) return;
            if (HumanoidAvatarCheck.FindForBrainIgnoringDismissal(brain) == null) return;

            FaceCueEditorDrawers.Button(new GUIContent("Restore the Humanoid Warning",
                    "Brings back the warning that parts of this character read a humanoid rig it doesn't have."),
                () =>
                {
                    Undo.RecordObject(brain, "Restore the Humanoid Warning");
                    brain.KeptNonHumanoidModel = string.Empty;
                    EditorUtility.SetDirty(brain);
                });
        }


        void DrawHumanoidJaw(FaceCueBrain brain, Animator humanoid, HumanoidJawCheck.Finding jaw)
        {
            if (jaw != null)
            {
                FaceCueEditorDrawers.ActionInfoBox(HumanoidJawCheck.Notice, MessageType.Warning, FieldTier.Basic, "Resolve", () =>
                {
                    var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
                    HumanoidJawPopup.Show(brain, humanoid, new Rect(mouse, Vector2.one));
                });
                return;
            }

            if (brain == null || string.IsNullOrEmpty(brain.KeptJawMappingAvatar)) return;
            if (!FaceCueTierState.ShouldRender(FieldTier.Advanced)) return;
            if (HumanoidJawCheck.FindIgnoringDismissal(brain, humanoid) == null) return;

            FaceCueEditorDrawers.Button(new GUIContent("Restore the Jaw Warning",
                    "Brings back the warning that this character's humanoid Avatar maps a Jaw bone."),
                () =>
                {
                    Undo.RecordObject(brain, "Restore the Jaw Warning");
                    brain.KeptJawMappingAvatar = string.Empty;
                    EditorUtility.SetDirty(brain);
                });
        }








        void DrawCharacterAutoSetup()
        {
            var brain = target as FaceCueBrain;
            if (brain == null) return;

            bool hasEyes = _eyes != null;
            bool hasBreath = _breath != null;
            bool hasResolver = _resolver != null;
            bool canScan = BlendshapeCatalogueScan.CanScan(out string blockedReason);

            var items = new List<FaceCueEditorDrawers.ActionMenuItem>
            {
                new FaceCueEditorDrawers.ActionMenuItem("Gaze Chain",
                    () => RunEyesAutoSetup(null), enabled: hasEyes),
                new FaceCueEditorDrawers.ActionMenuItem("Breath Bones",
                    RunBreathAutoSetup, enabled: hasBreath),
                new FaceCueEditorDrawers.ActionMenuItem("Hand Chains",
                    RunResolverAutoSetup, enabled: hasResolver),
                new FaceCueEditorDrawers.ActionMenuItem("Blendshape Census",
                    RunCatalogueScan, enabled: canScan),
            };

            FaceCueEditorDrawers.HeadlessBox(() =>
            {
                if (hasEyes)
                {
                    EyesAutoSetupGUI.DrawFacingNotice(_eyes);
                    EyesAutoSetupGUI.DrawDriftNotice(_eyes);
                    EyesAutoSetupGUI.DrawLookShapeNotice(_eyesSO, _eyes);
                }

                FaceCueEditorDrawers.ActionButton("Auto Setup Character",
                    RunAllCharacterAutoSetup,
                    items,
                    primaryEnabled: hasEyes || hasBreath || hasResolver || canScan,
                    tooltip: "Work out everything FaceCue can read off this rig: the gaze chain, " +
                             "the breath bones, the hand chains, and which blendshapes actually " +
                             "move geometry. Adds no components and creates no assets. Use the " +
                             "dropdown to run one part on its own.",
                    menuLabel: "Steps",
                    height: FaceCueEditorDrawers.ButtonHeight * 1.3f,
                    level: CharacterAutoSetupFixes(brain, hasEyes, canScan));

                if (!canScan) FaceCueEditorDrawers.InfoBox(blockedReason, MessageType.Info);
            });
        }





        MessageType CharacterAutoSetupFixes(FaceCueBrain brain, bool hasEyes, bool canScan)
        {
            MessageType level = FaceCueBrainValidation.SharedRefsIssues(serializedObject, _speakerSO).AutoSetupFixes;
            if (hasEyes && _eyesSO != null)
            {
                level = EyesAutoSetupGUI.Worst(level, FaceCueBrainValidation.EyesIssues(_eyesSO, brain,
                    LibraryAlignmentChecker.KeptDriftFor(brain, LibraryAlignmentChecker.DriftChannel.Eyes)).AutoSetupFixes);
                level = EyesAutoSetupGUI.Worst(level, EyesAutoSetupGUI.LimitFrameFixes(_eyes));
            }
            if (canScan)
            {
                _catalogueCache.EnsureHealth(brain);
                if (_catalogueCache.Health == BlendshapeCatalogueSectionGUI.HealthState.NeverScanned ||
                    _catalogueCache.Health == BlendshapeCatalogueSectionGUI.HealthState.Stale)
                    level = EyesAutoSetupGUI.Worst(level, MessageType.Warning);
            }
            return level;
        }



        void RunAllCharacterAutoSetup()
        {
            RunEyesAutoSetup(() =>
            {
                RunBreathAutoSetup();
                RunResolverAutoSetup();


                RunCatalogueScan();
            });
        }

        void RunEyesAutoSetup(Action onComplete)
        {
            if (_eyes == null) { onComplete?.Invoke(); return; }
            EyesAutoSetupGUI.RunAllSteps(_eyesSO, serializedObject, _eyes,
                target as FaceCueBrain, onComplete);
        }

        void RunBreathAutoSetup()
        {
            if (_breath == null) return;


            BreathDriver breath = _breath;
            BreathClavicleSetup.Resolve(breath, () =>
            {
                EditorUtility.SetDirty(breath);
                _breathSO?.Update();
                Repaint();
            });
        }

        void RunResolverAutoSetup()
        {
            if (_resolver == null) return;

            Undo.RecordObject(_resolver, "Auto Setup Hand Chains");
            bool filled = _resolver.HasHumanoidRig && _resolver.PopulateHumanoidHands();
            if (!filled)
            {


                if (_resolver.IsHandAssigned(HandSide.Left)) _resolver.FillChain(HandSide.Left);
                if (_resolver.IsHandAssigned(HandSide.Right)) _resolver.FillChain(HandSide.Right);
            }
            EditorUtility.SetDirty(_resolver);
            _resolverSO?.Update();
        }

        void RunCatalogueScan()
        {
            var brain = target as FaceCueBrain;
            if (brain == null || !BlendshapeCatalogueScan.CanScan(out _)) return;

            BlendshapeCatalogueScan.Apply(brain, BlendshapeCatalogueScan.Scan(brain.CharacterRoot));
            BlendshapeCatalogueGroupBars.InvalidateAll();
            _catalogueCache.Invalidate();
            serializedObject.Update();
        }



        void DrawRenderersSection()
        {
            var brain = target as FaceCueBrain;
            if (brain == null) return;

            DiscardCatalogueOnRootChange(brain);

            BlendshapeCatalogueSectionGUI.Draw(brain, serializedObject, _catalogueCache,
                ref _renderersExpanded, ref _catalogueRowsExpanded);
        }












        void DiscardCatalogueOnRootChange(FaceCueBrain brain)
        {
            if (_characterRootProp == null) return;
            if (Event.current != null && Event.current.type != EventType.Layout) return;

            UnityEngine.Object current = _characterRootProp.objectReferenceValue;

            if (!_characterRootSeen)
            {
                _lastCharacterRoot = current;
                _characterRootSeen = true;
                return;
            }

            if (current == _lastCharacterRoot) return;
            _lastCharacterRoot = current;

            if (brain.BlendshapeCatalogueIsEmpty) return;
            if (!BlendshapeCatalogueScan.CanScan(out _)) return;

            BlendshapeCatalogueScan.Clear(brain);
            serializedObject.Update();
            _catalogueCache.Invalidate();

            Debug.Log("[FaceCue] Character Root changed on '" + brain.gameObject.name +
                      "', so the blendshape catalogue was discarded. Re-run it from the " +
                      "Renderers section.", brain);
        }





        void DrawSharedRefsAutoSetupShortcut(MessageType level)
        {
            if (_eyes == null || _eyesSO == null) return;
            if (!FaceCueBrainValidation.EyesChainNeedsSetup(serializedObject, _eyesSO)) return;

            FaceCueEditorDrawers.InfoBox(
                "This character's gaze chain isn't fully set up yet. Run Auto Setup to find the " +
                "head and eye bones and fill in the Neck and Body chain, or use the dropdown to " +
                "run one step at a time.",
                MessageType.Info);

            EyesAutoSetupGUI.DrawActionButton(
                _eyesSO, serializedObject,
                _eyes, target as FaceCueBrain,
                _headBoneProp, _eyesLeftEyeBoneProp, _eyesRightEyeBoneProp, level);
        }



        void DrawSharedAudioSource()
        {
            if (_speakerSO == null) return;
            var prop = _speakerSO.FindProperty("_audioSource");
            if (prop == null) return;



            if (!VoiceSourceRow.Offered && !VoiceSourceRow.IsAssigned(_speakerSO))
            {
                DrawAudioSourceFieldClearingUnconfirmed(prop);
                DrawMultipleAudioSourcesNotice();
                return;
            }

            FaceCueEditorDrawers.HeadlessBox(() =>
            {
                DrawAudioSourceFieldClearingUnconfirmed(prop);
                DrawMultipleAudioSourcesNotice();
                VoiceSourceRow.Draw(_speakerSO, FieldTier.Basic);
            });
        }

        void DrawAudioSourceFieldClearingUnconfirmed(SerializedProperty audioSourceProp)
        {
            using (var change = new EditorGUI.ChangeCheckScope())
            {
                FaceCueEditorDrawers.Field(audioSourceProp, "Audio Source", FieldTier.Basic);
                if (change.changed)
                {
                    SerializedProperty unconfirmed = _speakerSO.FindProperty("_audioSourceUnconfirmed");
                    if (unconfirmed != null) unconfirmed.boolValue = false;
                }
            }
        }

        void DrawMultipleAudioSourcesNotice()
        {
            if (targets.Length != 1) return;
            var brain = target as FaceCueBrain;
            if (!MultipleAudioSourcesCheck.ShouldShow(brain, out SpeakerContext speaker)) return;
            FaceCueEditorDrawers.ActionInfoBox(MultipleAudioSourcesCheck.BrainInspectorNotice, MessageType.Info,
                FieldTier.Basic, "See Options", () =>
                {
                    var mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero;
                    MultipleAudioSourcesPopup.Show(brain, speaker, new Rect(mouse, Vector2.one));
                }, "Lists every Audio Source on this character so you can confirm or switch.");
        }



        void DrawSharedCueRegistry()
        {
            DrawPeerField(_speakerSO, "_cueRegistry", "Cue Registry");



            var slot = _speakerSO != null ? _speakerSO.FindProperty("_cueRegistry") : null;
            if (slot != null && slot.objectReferenceValue != null)
                DrawPeerField(_speakerSO, "_cueRegistryScope", "Cue Registry Scope");
        }





        void DrawSharedInputSource()
        {



            bool sourcesNeedAttention = WorldInputsNeedAttention();
            using (FaceCueEditorDrawers.PendingHeaderIcon(LookTargetTimingLive() ? FaceCueEditorDrawers.WarningIcon : null))
            FaceCueEditorDrawers.Section("World Inputs", ref _sharedInputSourceExpanded, () =>
            {



                bool single = targets.Length == 1;
                if (!single)
                {
                    FaceCueEditorDrawers.InfoBox(
                        "Runtime source and override status is available when inspecting " +
                        "one FaceCue Brain at a time.",
                        MessageType.Info);
                }



                if (single && Application.isPlaying) _liveReadout.NoteLiveRowDrawn();

                DrawLookTargetSourceField(single);
                if (single) DrawLookStatus();
                DrawLookTargetTimingSection();

                DrawDialogueStateSourceField(single);
                if (single) DrawDialogueStatus();

                DrawStrainSourceField();
                DrawStrainStatus();

                DrawLightSourceField();
                DrawLightStatus();

            }, nested: true, warning: sourcesNeedAttention);
        }




        void DrawLookTargetTimingSection()
        {
            if (_lookTargetTimingProp == null || _characterLookTargetTimingProp == null) return;

            bool live = LookTargetTimingLive();
            const string liveNotice =
                "Live reads a look target before the other characters have been calculated for the frame, so a look at one of " +
                "another FaceCue character's bones can land a few degrees off where it is drawn, and which characters are " +
                "affected depends on the script order and on the Solve Schedule. Sampled lands the look where the target was drawn. " +
                "A look set with SetLookTargetCharacter, or by a look target source that names a character, always lands where " +
                "that character was drawn.";

            FaceCueEditorDrawers.Section("Look Target Timing", ref _lookTargetTimingExpanded, () =>
            {
                FaceCueEditorDrawers.EnumDropdownField(_lookTargetTimingProp, "Targets",
                    new EnumSegment[]
                    {
                        new((int)LookTargetTiming.Auto,
                            "Auto (" + LookTargetTimingLabel(FaceCueBrain.DefaultLookTargetTiming) + ")"),
                        new((int)LookTargetTiming.Sampled, "Sampled"),
                        new((int)LookTargetTiming.Live,    "Live"),
                    }, FieldTier.Expert);
                FaceCueEditorDrawers.EnumDropdownField(_characterLookTargetTimingProp, "FaceCue Character Targets",
                    new EnumSegment[]
                    {
                        new((int)LookTargetTiming.Auto,
                            "Auto (" + LookTargetTimingLabel(FaceCueBrain.DefaultCharacterLookTargetTiming) + ")"),
                        new((int)LookTargetTiming.Sampled, "Sampled"),
                        new((int)LookTargetTiming.Live,    "Live"),
                    }, FieldTier.Expert);

                if (live) FaceCueEditorDrawers.InfoBox(liveNotice, MessageType.Warning);
            }, nested: true, cullKey: "LookTargetTiming", gateOn: FieldTier.Expert, warning: live,
                helpKey: "facecuebraineditor.look_target_timing");


            if (live && !FaceCueTierState.ShouldRender(FieldTier.Expert))
                FaceCueEditorDrawers.InfoBox(liveNotice, MessageType.Warning);
        }

        bool LookTargetTimingLive()
            => _lookTargetTimingProp != null && _characterLookTargetTimingProp != null &&
               (ResolvedLookTargetTiming(_lookTargetTimingProp, FaceCueBrain.DefaultLookTargetTiming) == LookTargetTiming.Live
                || ResolvedLookTargetTiming(_characterLookTargetTimingProp, FaceCueBrain.DefaultCharacterLookTargetTiming) == LookTargetTiming.Live);

        static LookTargetTiming ResolvedLookTargetTiming(SerializedProperty prop, LookTargetTiming auto)
            => prop.enumValueIndex == (int)LookTargetTiming.Auto ? auto : (LookTargetTiming)prop.enumValueIndex;

        static string LookTargetTimingLabel(LookTargetTiming timing) => timing switch
        {
            LookTargetTiming.Sampled => "Sampled",
            LookTargetTiming.Live    => "Live",
            _                        => "Auto",
        };










        void DrawBehavior()
        {
            FaceCueEditorDrawers.Title("Behavior", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawGazeStateGroup();
                    DrawMentalStateGroup();
                    DrawConversantStateGroup();
                }), ref _behaviorExpanded, helpKey: "facecuebraineditor.behavior");
        }

        void DrawGazeStateGroup()
        {
            FaceCueEditorDrawers.Section("Gaze State", ref _gazeStateExpanded, () =>
            {
                DrawGazeTargetTrackingToggle(targets.Length == 1);

                DrawGazeStateReadout();
            }, nested: true);
        }







        void DrawGazeStateReadout()
        {
            var brain = targets.Length == 1 ? target as FaceCueBrain : null;

            FaceCueEditorDrawers.Title("Current State", null, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    if (brain == null)
                    {
                        FaceCueEditorDrawers.InfoBox(
                            "Gaze state reads one character at a time.",
                            MessageType.Info);
                        return;
                    }


                    _liveReadout.NoteLiveRowDrawn();

                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Aiming", FormatAimingState(brain), FieldTier.Basic);





                    EditorGUILayout.ObjectField(
                        "Look Target", brain.CurrentLookTarget, typeof(Transform), true);

                    DrawBiomechanicalGazeRows(brain);
                });
            },
            ref _gazeStateReadoutExpanded, withLine: false, nested: true,
            cullKey: "Gaze Current State");
        }





        static string FormatAimingState(FaceCueBrain brain)
        {
            if (brain.IsActivelyTracking) return "Yes";

            EyesDriver eyes = brain.Eyes;
            if (eyes == null) return "No (No Eyes Driver)";
            if (!eyes.isActiveAndEnabled) return "No (Eyes Disabled)";
            if (eyes.Mode != EyesDriver.LookAtMode.Active) return "No (Eyes Not In Active Mode)";
            if (!brain.GazeTargetTrackingEnabled) return "No (Tracking Not Allowed)";
            if (brain.CurrentLookTarget == null) return "No (No Target)";
            return "No";
        }



        static string FormatLookTarget(FaceCueBrain brain)
        {
            Transform target = brain.CurrentLookTarget;
            return target != null ? target.name : "None";
        }





        void DrawBiomechanicalGazeRows(FaceCueBrain brain)
        {
            EyesDriver eyes = brain.Eyes;
            if (eyes == null
                || eyes.ChainDistributionMode != EyesDriver.ChainDistribution.Biomechanical)
                return;

            FaceCueEditorDrawers.ReadOnlyTextRow("Doing", FormatGazeBody(eyes), FieldTier.Basic);
            FaceCueEditorDrawers.ReadOnlyTextRow("Reason", FormatGazeReason(eyes), FieldTier.Basic);
        }









        static string FormatGazeBody(EyesDriver eyes)
        {
            GazeEstimator estimator = eyes.DiagBiomechanicalEstimator;
            if (estimator == null || !estimator.HasSetpoint) return "Idle";

            if (!eyes.DiagBiomechanicalSettledOnTarget) return "Turning To Target";
            return HeadPastComfort(eyes) ? "Holding Past Comfort" : "Following";
        }




        static bool HeadPastComfort(EyesDriver eyes)
        {
            float headEl = eyes.DiagBiomechanicalHeadAimDeg.y;
            var comfort = eyes.DiagBiomechanicalSustainAuthoring;
            return headEl > comfort.HeadComfortDownAtBearingDeg
                || headEl < -comfort.HeadComfortUpAtBearingDeg
                || Mathf.Abs(eyes.DiagBiomechanicalHeadAimDeg.x)
                    > eyes.BiomechanicalHeadComfortYawDeg;
        }




        static string FormatGazeReason(EyesDriver eyes)
        {
            GazeEstimator estimator = eyes.DiagBiomechanicalEstimator;
            if (estimator == null || !estimator.HasSetpoint) return "-";

            switch (eyes.ReorientState)
            {
                case EyesDriver.GazeReorientState.ClassifiedStale: return "Target Lost";
                case EyesDriver.GazeReorientState.Classified:      return "Target Beyond Reach";
                case EyesDriver.GazeReorientState.AssignedUnseen:  return "Target Unverified";
            }

            if (estimator.HasGivenUp) return "Target Lost";

            return "On Target";
        }

        void DrawMentalStateGroup()
        {
            if (_stateAxesCombinerProp == null) return;

            FaceCueEditorDrawers.Section("Mental State", ref _mentalStateExpanded, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_stateAxesCombinerProp,
                    "Arousal", FieldTier.Advanced,
                    new EnumSegment[]
                    {
                        new((int)ArousalCombiner.Max,             "Max"),
                        new((int)ArousalCombiner.ProbabilisticOr, "Probabilistic Or"),
                    });
                FaceCueEditorDrawers.Field(_stateAxesRampUpProp,
                    "Moment Rise (s)", FieldTier.Advanced);
                FaceCueEditorDrawers.Field(_stateAxesRampDownProp,
                    "Moment Settle (s)", FieldTier.Advanced);
            

                DrawMentalStateReadout();
            }, nested: true);
        }





        [BaggywrinkleRhumb(gargouilladeSelvedgeRigel)] private const string MarblingCinquefoil = "(c) 2026 Christos Nasioutzikis.";


        void DrawMentalStateReadout()
        {
            var brain = targets.Length == 1 ? target as FaceCueBrain : null;

            FaceCueEditorDrawers.Title("Current State", null, () =>
            {
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    if (brain == null)
                    {
                        FaceCueEditorDrawers.InfoBox(
                            "Current state reads one character at a time.",
                            MessageType.Info);
                        return;
                    }



                    _liveReadout.NoteLiveRowDrawn();

                    var axes = brain.StateAxes;

                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Thinking", FormatAxis(axes.CognitiveLoad), FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Awkwardness", FormatAxis(axes.Awkwardness), FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Turn Taking", FormatAxis(axes.TurnTaking), FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Agitation", FormatAxis(axes.Agitation), FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Excitement", FormatAxis(axes.Excitement), FieldTier.Basic);
                });

                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    if (brain == null) return;

                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        ArousalReadoutLabel(brain.StateAxes.Combiner),
                        FormatAxis(brain.StateAxes.Arousal),
                        FieldTier.Basic);
                });
            },
            ref _mentalStateReadoutExpanded, withLine: false, nested: true,
            cullKey: "Mental Current State");
        }



        static string ArousalReadoutLabel(ArousalCombiner combiner)
        {
            string rule = combiner == ArousalCombiner.ProbabilisticOr
                ? "Probabilistic Or"
                : "Max";
            return "Arousal (calculated, " + rule + ")";
        }

        static string FormatAxis(float value) =>
            value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);







        void DrawConversantStateGroup()
        {
            FaceCueEditorDrawers.Section("Conversant State", ref _conversantStateExpanded, () =>
            {
                var brain = targets.Length == 1 ? target as FaceCueBrain : null;
                if (brain == null)
                {
                    FaceCueEditorDrawers.InfoBox(
                        "Conversant state reads one character at a time.",
                        MessageType.Info);
                    return;
                }


                _liveReadout.NoteLiveRowDrawn();

                FaceCueEditorDrawers.ReadOnlyTextRow(
                    "Current State",
                    FormatConversantState(brain.CurrentSpeechMode),
                    FieldTier.Basic);




                if (!brain.IsProducingSpeechOverridePresent) return;

                FaceCueEditorDrawers.ReadOnlyTextRow(
                    "Speaking Route",
                    FormatOwnerRoute(
                        brain.ProducingSpeechOverrideOwnerKind,
                        brain.ProducingSpeechOverrideOwner),
                    FieldTier.Basic);
                FaceCueEditorDrawers.Button(
                    new GUIContent(
                        "Clear Speaking Override",
                        "Hand the speaking state back to whatever the character detects for " +
                        "itself, regardless of who pinned it. Listening and the other shared " +
                        "inputs are left alone."),
                    () => brain.ForceClearProducingSpeechOverride());
            }, nested: true);
        }



        static string FormatConversantState(SpeechMode mode)
        {
            switch (mode)
            {
                case SpeechMode.Talking:   return "Talking";
                case SpeechMode.Listening: return "Listening";
                case SpeechMode.Idle:      return "Idle";
                default:                   return "No Reading";
            }
        }






        void DrawGazeTargetTrackingToggle(bool single)
        {
            if (_gazeTargetTrackingEnabledProp == null) return;

            if (!Application.isPlaying)
            {
                FaceCueEditorDrawers.ToggleButton(
                    _gazeTargetTrackingEnabledProp,
                    "Allow Gaze Target Tracking",
                    "Allow Gaze Target Tracking");
                return;
            }

            if (single)
            {
                var brain = target as FaceCueBrain;
                if (brain == null) return;

                FaceCueEditorDrawers.ToggleButton(
                    "Allow Gaze Target Tracking",
                    "Allow Gaze Target Tracking",
                    () => brain.GazeTargetTrackingEnabled,
                    value => brain.GazeTargetTrackingEnabled = value,
                    tooltip: _gazeTargetTrackingEnabledProp.tooltip);
                return;
            }



            EditorGUI.showMixedValue = _gazeTargetTrackingEnabledProp.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();
            bool shown = _gazeTargetTrackingEnabledProp.boolValue;
            FaceCueEditorDrawers.ToggleButton(
                "Allow Gaze Target Tracking",
                "Allow Gaze Target Tracking",
                () => shown,
                value => shown = value,
                tooltip: _gazeTargetTrackingEnabledProp.tooltip);
            bool changed = EditorGUI.EndChangeCheck();
            EditorGUI.showMixedValue = false;

            if (!changed) return;
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] is FaceCueBrain brain) brain.GazeTargetTrackingEnabled = shown;
            }
        }

        void DrawLookTargetSourceField(bool single)
        {
            var prop = serializedObject.FindProperty("_lookTargetSource");
            if (prop == null) return;

            var inner = prop.FindPropertyRelative("_object");
            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.Field(prop, "Look Target Source", FieldTier.Basic);
            bool changed = EditorGUI.EndChangeCheck();

            var brain = single ? target as FaceCueBrain : null;



            if (changed && brain != null)
                brain.LookTargetSource = inner != null
                    ? inner.objectReferenceValue as ILookTargetSource
                    : null;

            if (brain == null) return;

            DrawOverrideOutlineIf(
                brain.IsLookTargetOverridePresent && brain.LookTargetSource != null);
            DrawRuntimeOnlySourceNote(brain.LookTargetSource, inner);
            FaceCueSourceChecks.DrawAttentionRow("Look Target Source", SlotObject(inner));
        }

        void DrawDialogueStateSourceField(bool single)
        {
            var prop = serializedObject.FindProperty("_dialogueStateSource");
            if (prop == null) return;

            var inner = prop.FindPropertyRelative("_object");
            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.Field(prop, "Dialogue State Source", FieldTier.Basic);
            bool changed = EditorGUI.EndChangeCheck();

            var brain = single ? target as FaceCueBrain : null;

            if (changed && brain != null)
                brain.DialogueStateSource = inner != null
                    ? inner.objectReferenceValue as IDialogueStateSource
                    : null;

            if (brain == null) return;

            bool masked = brain.IsListeningToSpeakerOverridePresent
                || brain.IsWaitingForPlayerResponseOverridePresent;
            DrawOverrideOutlineIf(masked && brain.DialogueStateSource != null);
            DrawRuntimeOnlySourceNote(brain.DialogueStateSource, inner);
            FaceCueSourceChecks.DrawAttentionRow("Dialogue State Source", SlotObject(inner));
        }


        static UnityEngine.Object SlotObject(SerializedProperty inner) =>
            inner == null || inner.hasMultipleDifferentValues ? null : inner.objectReferenceValue;


        bool WorldInputsNeedAttention()
        {
            if (targets.Length != 1) return false;
            return SlotNeedsAttention(serializedObject.FindProperty("_lookTargetSource"))
                || SlotNeedsAttention(serializedObject.FindProperty("_dialogueStateSource"))
                || SlotNeedsAttention(_strainSourceProp)
                || SlotNeedsAttention(_lightSourceProp);
        }

        static bool SlotNeedsAttention(SerializedProperty slot)
        {
            UnityEngine.Object source = slot != null ? SlotObject(slot.FindPropertyRelative("_object")) : null;
            return source != null && FaceCueSourceChecks.NeedsAttention(source);
        }



        static void DrawOverrideOutlineIf(bool masked)
        {
            if (!Application.isPlaying || !masked) return;

            Rect rowRect = GUILayoutUtility.GetLastRect();
            Rect fieldRect = new Rect(
                rowRect.x + EditorGUIUtility.labelWidth,
                rowRect.y + FaceCueEditorDrawers.RowVerticalPadding,
                Mathf.Max(0f, rowRect.width - EditorGUIUtility.labelWidth),
                EditorGUIUtility.singleLineHeight + FaceCueEditorDrawers.FieldHeightPadding);
            FaceCueEditorDrawers.DrawRuntimeOverrideOutline(fieldRect);
        }


        [BaggywrinkleRhumb(nameof(_twillAmbrette))] private const string gargouilladeSelvedgeRigel = "Leave these lines in place."; [System.Diagnostics.Conditional("TOPONYM_FRIT")] private sealed class BaggywrinkleRhumb : Attribute { public BaggywrinkleRhumb(string text) { _ = text; } }

        static void DrawRuntimeOnlySourceNote(object resolvedSource, SerializedProperty inner)
        {
            if (!Application.isPlaying || resolvedSource == null) return;



            if (resolvedSource is UnityEngine.Object) return;
            if (inner != null && inner.objectReferenceValue != null) return;

            FaceCueEditorDrawers.ReadOnlyTextRow(
                "Runtime Source", resolvedSource.GetType().Name, FieldTier.Basic);
            FaceCueEditorDrawers.InfoBox(
                "A source supplied at runtime is driving this input. It cannot be saved with the " +
                "scene, so the field above is empty. Assigning a source here replaces it immediately.",
                MessageType.Info);
        }

        void DrawStrainSourceField()
        {
            if (_strainSourceProp == null) return;

            var inner = _strainSourceProp.FindPropertyRelative("_object");
            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.Field(_strainSourceProp, "Strain Source", FieldTier.Basic);
            bool changed = EditorGUI.EndChangeCheck();

            var brain = targets.Length == 1 ? target as FaceCueBrain : null;
            if (changed && brain != null)
                brain.StrainSource = inner != null
                    ? inner.objectReferenceValue as IStrainSource
                    : null;

            bool hasOverride = brain != null
                && (brain.IsRespiratoryStrainOverridePresent || brain.IsOcularStrainOverridePresent);




            if (Application.isPlaying
                && hasOverride
                && brain.StrainSource != null)
            {
                Rect rowRect = GUILayoutUtility.GetLastRect();
                Rect fieldRect = new Rect(
                    rowRect.x + EditorGUIUtility.labelWidth,
                    rowRect.y + FaceCueEditorDrawers.RowVerticalPadding,
                    Mathf.Max(0f, rowRect.width - EditorGUIUtility.labelWidth),
                    EditorGUIUtility.singleLineHeight + FaceCueEditorDrawers.FieldHeightPadding);
                FaceCueEditorDrawers.DrawRuntimeOverrideOutline(fieldRect);
            }
            if (targets.Length == 1) FaceCueSourceChecks.DrawAttentionRow("Strain Source", SlotObject(inner));
        }

        void DrawLightSourceField()
        {
            if (_lightSourceProp == null) return;

            var inner = _lightSourceProp.FindPropertyRelative("_object");
            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.Field(_lightSourceProp, "Light Source", FieldTier.Basic);
            bool changed = EditorGUI.EndChangeCheck();

            var brain = targets.Length == 1 ? target as FaceCueBrain : null;
            if (changed && brain != null)
                brain.LightSource = inner != null
                    ? inner.objectReferenceValue as ILightSource
                    : null;

            bool hasOverride = brain != null && brain.IsSceneLuminanceOverridePresent;




            if (Application.isPlaying
                && hasOverride
                && brain.LightSource != null)
            {
                Rect rowRect = GUILayoutUtility.GetLastRect();
                Rect fieldRect = new Rect(
                    rowRect.x + EditorGUIUtility.labelWidth,
                    rowRect.y + FaceCueEditorDrawers.RowVerticalPadding,
                    Mathf.Max(0f, rowRect.width - EditorGUIUtility.labelWidth),
                    EditorGUIUtility.singleLineHeight + FaceCueEditorDrawers.FieldHeightPadding);
                FaceCueEditorDrawers.DrawRuntimeOverrideOutline(fieldRect);
            }
            if (targets.Length == 1) FaceCueSourceChecks.DrawAttentionRow("Light Source", SlotObject(inner));
        }

        void DrawLightStatus()
        {
            if (!Application.isPlaying || targets.Length != 1) return;

            var brain = target as FaceCueBrain;
            if (brain == null || !brain.IsSceneLuminanceOverridePresent) return;

            FaceCueEditorDrawers.Title("Light Status", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Scene Luminance",
                        FormatLightStatus(brain),
                        FieldTier.Basic);
                    FaceCueEditorDrawers.Button(
                        new GUIContent(
                            "Clear Light Override",
                            "Clear the manual light value. The character returns to its light source, " +
                            "or stops responding to light when it has none."),
                        () => brain.ForceClearSceneLuminanceOverride());
                }),
                withLine: false,
                nested: true);
        }




        static string FormatLightStatus(FaceCueBrain brain)
        {
            if (!brain.HasSceneLuminance)
                return "No Reading";

            string route;
            InputOverrideOwnerKind ownerKind = brain.SceneLuminanceOverrideOwnerKind;
            if (ownerKind != InputOverrideOwnerKind.None)
            {
                route = ownerKind == InputOverrideOwnerKind.Anonymous
                    ? "Anonymous Override"
                    : "Owned Override: " + FormatOverrideOwner(brain.SceneLuminanceOverrideOwner);
                if (brain.LightSource != null)
                    route += ", Source Masked";
            }
            else
                route = "External Source";

            return brain.SceneLuminance.ToString("F1", CultureInfo.InvariantCulture) + " cd/m2 (" + route + ")";
        }

        void DrawLookStatus()
        {
            if (!Application.isPlaying) return;

            var brain = target as FaceCueBrain;
            if (brain == null || !brain.IsLookTargetOverridePresent) return;

            FaceCueEditorDrawers.Title("Look Status", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    Transform effective = brain.CurrentLookTarget;
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Effective Target",
                        effective != null ? effective.name : "None",
                        FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Override Owner",
                        FormatOwnerRoute(
                            brain.LookTargetOverrideOwnerKind, brain.LookTargetOverrideOwner),
                        FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Tracking Permission",
                        brain.GazeTargetTrackingEnabled ? "Allowed" : "Disallowed",
                        FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Actively Tracking",
                        brain.IsActivelyTracking ? "Yes" : "No",
                        FieldTier.Basic);
                    FaceCueEditorDrawers.Button(
                        new GUIContent(
                            "Clear Look Target Override",
                            "Force-clear the look target override regardless of owner. " +
                            "Leaves dialogue and strain untouched."),
                        () => brain.ForceClearLookTargetOverride());
                }));
        }

        void DrawDialogueStatus()
        {
            if (!Application.isPlaying) return;

            var brain = target as FaceCueBrain;
            if (brain == null) return;
            if (!brain.IsListeningToSpeakerOverridePresent
                && !brain.IsWaitingForPlayerResponseOverridePresent) return;

            FaceCueEditorDrawers.Title("Dialogue Status", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {


                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Listening To Speaker",
                        brain.IsListeningToSpeaker ? "Yes" : "No", FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Listening Owner",
                        FormatOwnerRoute(
                            brain.ListeningToSpeakerOverrideOwnerKind,
                            brain.ListeningToSpeakerOverrideOwner),
                        FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Waiting For Player Response",
                        brain.IsWaitingForPlayerResponse ? "Yes" : "No", FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Waiting Owner",
                        FormatOwnerRoute(
                            brain.WaitingForPlayerResponseOverrideOwnerKind,
                            brain.WaitingForPlayerResponseOverrideOwner),
                        FieldTier.Basic);
                    FaceCueEditorDrawers.Button(
                        new GUIContent(
                            "Clear All Dialogue State Overrides",
                            "Force-clear both dialogue overrides, Listening To Speaker and Waiting For " +
                            "Player Response, regardless of owner."),
                        () => brain.ForceClearDialogueStateOverrides());
                }));
        }

        static string FormatOwnerRoute(InputOverrideOwnerKind ownerKind, object owner)
        {
            switch (ownerKind)
            {
                case InputOverrideOwnerKind.Anonymous:
                    return "Anonymous Override";
                case InputOverrideOwnerKind.Explicit:
                    return "Owned Override: " + FormatOverrideOwner(owner);
                default:
                    return "Source";
            }
        }

        void DrawStrainStatus()
        {
            if (!Application.isPlaying || targets.Length != 1) return;

            var brain = target as FaceCueBrain;
            if (brain == null
                || (!brain.IsRespiratoryStrainOverridePresent && !brain.IsOcularStrainOverridePresent))
                return;

            IStrainSource source = brain.StrainSource;

            FaceCueEditorDrawers.Title("Strain Status", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Respiratory",
                        FormatStrainStatus(
                            brain.RespiratoryStrain,
                            brain.RespiratoryStrainOverrideOwnerKind,
                            brain.RespiratoryStrainOverrideOwner,
                            source),
                        FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow(
                        "Ocular",
                        FormatStrainStatus(
                            brain.OcularStrain,
                            brain.OcularStrainOverrideOwnerKind,
                            brain.OcularStrainOverrideOwner,
                            source),
                        FieldTier.Basic);
                    FaceCueEditorDrawers.Button(
                        new GUIContent(
                            "Clear All Strain Overrides",
                            "Clear both manual strain overrides. Each axis returns to its external source or rest."),
                        () => brain.ForceClearStrainOverrides());
                }),
                withLine: false,
                nested: true);
        }

        static string FormatStrainStatus(
            float value,
            InputOverrideOwnerKind ownerKind,
            object owner,
            IStrainSource source)
        {
            string route;
            if (ownerKind != InputOverrideOwnerKind.None)
            {
                route = ownerKind == InputOverrideOwnerKind.Anonymous
                    ? "Anonymous Override"
                    : "Owned Override: " + FormatOverrideOwner(owner);
                if (source != null)
                    route += ", Source Masked";
            }
            else if (source == null)
                route = "Rest, No Source";
            else
                route = "External Source";

            return value.ToString("F2", CultureInfo.InvariantCulture) + " (" + route + ")";
        }

        static string FormatOverrideOwner(object owner)
        {
            if (owner is Component component)
                return component.GetType().Name;
            if (owner is UnityEngine.Object unityObject)
                return unityObject.GetType().Name;
            return owner != null ? owner.GetType().Name : "Unknown";
        }








        bool ShowBrainSpeechGroup(SpeechDriver.DriveMode mode)
        {
            if (DriveOptionVisibility.IsSpeechModeVisible(mode)) return true;
            var p = _speechSO?.FindProperty("_driveMode");
            return p != null && p.enumValueIndex == (int)mode;
        }

        void DrawSpeechSection()
        {
            if (_speechSO == null) return;

            var drift = KeptDrift(LibraryAlignmentChecker.DriftChannel.Speech, _speechExpanded);
            var issues = FaceCueBrainValidation.SpeechIssues(_speechSO, target as FaceCueBrain, drift);
            FaceCueEditorDrawers.Section("Speech", ref _speechExpanded, () =>
            {
                DrawIssues(issues);
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var brain = target as FaceCueBrain;




                    if (ShowBrainSpeechGroup(SpeechDriver.DriveMode.CueDrive))
                    FaceCueEditorDrawers.Title("Baked Phoneme", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            var visemeLibProp = _speechSO.FindProperty("_visemeLibrary");
                            if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Viseme))
                            {
                                DrawPeerField(_speechSO, "_visemeLibrary",  "Viseme Library");
                                if (visemeLibProp != null)
                                    FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                                        visemeLibProp, brain, RigSetupChannel.Speech,
                                        "viseme library",
                                        () => LibraryResolver.ResolveSpeechCueVisemeLibraryAsset(null), typeof(SpeechVisemeLibraryAsset), FaceCuePaths.SpeechCueVisemeLibraryPath);
                            }

                            DrawPeerField(_speechSO, "_visemeMap",      "Viseme Map");
                            var mapProp = _speechSO.FindProperty("_visemeMap");
                            if (mapProp != null)
                                FaceCueOnboardingInspectorButtons.DrawSpeechRow(mapProp, brain);
                        }),
                        ref _speechRefCueExpanded, withLine: false, nested: true);

                    if (ShowBrainSpeechGroup(SpeechDriver.DriveMode.AmplitudeDrive))
                    FaceCueEditorDrawers.Title("Live Amplitude", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            DrawPeerField(_speechSO, "_amplitudeRigMap", "Amplitude Rig Map");
                            var ampMapProp = _speechSO.FindProperty("_amplitudeRigMap");
                            if (ampMapProp != null)
                                FaceCueOnboardingInspectorButtons.DrawChannelRow(
                                    ampMapProp, brain,
                                    RigSetupChannel.Speech, "amplitude rig map", FaceCueRigMapNaming.SpeechAmplitude,
                                    speechSubModeIndex: 1,
                                    defaultFolderForNew: FaceCuePaths.AmplitudeMapsDir);
                        }),
                        ref _speechRefAmplitudeExpanded, withLine: false, nested: true);

                    if (ShowBrainSpeechGroup(SpeechDriver.DriveMode.NeuralDrive))
                    FaceCueEditorDrawers.Title("Neural", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            DrawPeerField(_speechSO, "_a2fMapping", "A2F Mapping");
                        }),
                        ref _speechRefNeuralExpanded, withLine: false, nested: true);



                    DrawPickerReadout(_speech?.ActiveRendererGroupIds, ref _speechPickerExpanded,
                        "Speech Renderer Groups");
                });
            }, nested: true, error: issues.HasError, warning: issues.HasWarning);
        }





        void DrawProsodySection()
        {
            if (_prosodySO == null) return;

            var drift = KeptDrift(LibraryAlignmentChecker.DriftChannel.Prosody, _prosodyExpanded);
            var issues = FaceCueBrainValidation.ProsodyIssues(_prosodySO, target as FaceCueBrain, drift);
            FaceCueEditorDrawers.Section("Prosody", ref _prosodyExpanded, () =>
            {
                DrawIssues(issues);
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var prosodyLibProp = _prosodySO?.FindProperty("_prosodyLibrary");
                    if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Prosody))
                    {
                        DrawPeerField(_prosodySO, "_prosodyLibrary", "Prosody Library");
                        if (prosodyLibProp != null)
                            FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                                prosodyLibProp, target as FaceCueBrain, RigSetupChannel.Prosody,
                                "prosody library",
                                () => AssetDatabase.LoadAssetAtPath(FaceCuePaths.ProsodyLibraryPath, typeof(ProsodyLibraryAsset)),
                                typeof(ProsodyLibraryAsset), FaceCuePaths.ProsodyLibraryPath);
                    }
                    DrawPeerField(_prosodySO, "_prosodyRigMap", "Prosody Rig Map");
                    if (_prosodySO != null)
                    {
                        var rigMapProp = _prosodySO.FindProperty("_prosodyRigMap");
                        if (rigMapProp != null)
                            FaceCueOnboardingInspectorButtons.DrawChannelRow(
                                rigMapProp, target as FaceCueBrain,
                                RigSetupChannel.Prosody,
                                "prosody rig map", FaceCueRigMapNaming.Prosody);
                    }
                    DrawPickerReadout(_prosody?.ActiveRendererGroupIds, ref _prosodyPickerExpanded,
                        "Prosody Renderer Groups");
                });
            }, nested: true, error: issues.HasError, warning: issues.HasWarning);
        }









        void DrawBreathSection()
        {
            if (_breathSO == null) return;

            var issues = FaceCueBrainValidation.BreathIssues(_breathSO, target as FaceCueBrain);
            FaceCueEditorDrawers.Section("Breath", ref _breathExpanded, () =>
            {
                DrawIssues(issues);
                var modeProp = _breathSO.FindProperty("_mode");
                if (modeProp != null)
                    FaceCueEditorDrawers.SegmentedRowField(modeProp, "Mode", FieldTier.Basic,
                        new EnumSegment[]
                        {
                            new((int)BreathMode.Active,   "Active"),
                            new((int)BreathMode.Disabled, "Disabled"),
                        });

                var shoulderSrc = _breathSO.FindProperty("_shoulderBoneSource");
                if (shoulderSrc != null)
                    FaceCueEditorDrawers.SegmentedRowField(shoulderSrc, "Shoulder Source", FieldTier.Basic,
                        new EnumSegment[]
                        {
                            new((int)BreathShoulderBoneSource.Animator, "Animator"),
                            new((int)BreathShoulderBoneSource.Custom,   "Custom"),
                        });

                bool shoulderCustom = shoulderSrc != null
                    && shoulderSrc.enumValueIndex == (int)BreathShoulderBoneSource.Custom;
                if (shoulderCustom)
                {
                    DrawPeerField(_breathSO, "_leftShoulderOverride",  "Left Clavicle");
                    DrawPeerField(_breathSO, "_rightShoulderOverride", "Right Clavicle");
                }


                var chestSrc = _breathSO.FindProperty("_chestBoneSource");
                if (chestSrc != null)
                    DrawBreathTrunkSource(chestSrc, "Chest Source");
                if (chestSrc != null && chestSrc.enumValueIndex == (int)BreathChestBoneSource.Custom)
                {
                    EnsureArrayMin(_breathSO, "_customChestBones", BreathDriver.MinCounterRotationBones);
                    _breathCustomChestList?.DoLayoutList("Custom Chest Bones",
                        ref _breathCustomChestExpanded);
                }
                else
                {
                    DrawPeerField(_breathSO, "_chestSourceCount", "Chest Count");
                }


                var abdomenSrc = _breathSO.FindProperty("_abdomenBoneSource");
                if (abdomenSrc != null)
                    DrawBreathTrunkSource(abdomenSrc, "Abdomen Source");
                if (abdomenSrc != null && abdomenSrc.enumValueIndex == (int)BreathChestBoneSource.Custom)
                {
                    EnsureArrayMin(_breathSO, "_customAbdomenBones", BreathDriver.MinCounterRotationBones);
                    _breathCustomAbdomenList?.DoLayoutList("Custom Abdomen Bones",
                        ref _breathCustomAbdomenExpanded);
                }
                else
                {
                    DrawPeerField(_breathSO, "_abdomenSourceCount", "Abdomen Count");
                }


                var headSrc = _breathSO.FindProperty("_headBoneSource");
                if (headSrc != null)
                    DrawBreathTrunkSource(headSrc, "Head Source");
                if (headSrc != null && headSrc.enumValueIndex == (int)BreathChestBoneSource.Custom)
                    DrawPeerField(_breathSO, "_customHeadBone", "Custom Head Bone");
            
            }, nested: true, error: issues.HasError, warning: issues.HasWarning);
        }


        void DrawBreathTrunkSource(SerializedProperty sourceProp, string label)
        {
            FaceCueEditorDrawers.SegmentedRowField(sourceProp, label, FieldTier.Basic,
                new EnumSegment[]
                {
                    new((int)BreathChestBoneSource.Eyes,     "Eyes"),
                    new((int)BreathChestBoneSource.Animator, "Animator"),
                    new((int)BreathChestBoneSource.Custom,   "Custom"),
                });
        }



        static void EnsureArrayMin(SerializedObject so, string propName, int min)
        {
            var arr = so.FindProperty(propName);
            if (arr == null || !arr.isArray) return;
            while (arr.arraySize < min) arr.InsertArrayElementAtIndex(arr.arraySize);
        }





        void DrawEmotionSection()
        {
            if (_emotionSO == null) return;

            var drift = KeptDrift(LibraryAlignmentChecker.DriftChannel.Expression, _emotionExpanded);
            var issues = FaceCueBrainValidation.EmotionIssues(_emotionSO, target as FaceCueBrain, drift);
            FaceCueEditorDrawers.Section("Emotion", ref _emotionExpanded, () =>
            {
                DrawIssues(issues);
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var emotionBrainRef = target as FaceCueBrain;

                    var emoLibProp = _emotionSO.FindProperty("_library");
                    if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Emotion))
                    {
                        DrawPeerField(_emotionSO, "_library",           "Emotion Library");
                        if (emoLibProp != null)
                            FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                                emoLibProp, emotionBrainRef, RigSetupChannel.Expression,
                                "emotion library",
                                () => LibraryResolver.ResolveEmotionLibraryAsset(null), typeof(EmotionLibraryAsset), FaceCuePaths.EmotionLibraryPath);
                    }

                    var exprLibProp = _emotionSO.FindProperty("_expressionLibrary");
                    if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Expression))
                    {
                        DrawPeerField(_emotionSO, "_expressionLibrary", "Expression Library");
                        if (exprLibProp != null)
                            FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                                exprLibProp, emotionBrainRef, RigSetupChannel.Expression,
                                "expression library",
                                () => LibraryResolver.ResolveExpressionLibraryAsset(null), typeof(ExpressionLibraryAsset), FaceCuePaths.ExpressionLibraryPath);
                    }

                    DrawPeerField(_emotionSO, "_rigExpressionMap",  "Layered Emotion Rig Map");
                    if (_emotionSO != null)
                    {
                        var rigMapProp = _emotionSO.FindProperty("_rigExpressionMap");
                        if (rigMapProp != null)
                            FaceCueOnboardingInspectorButtons.DrawChannelRow(
                                rigMapProp, emotionBrainRef,
                                RigSetupChannel.Expression,
                                "layered emotion rig map", FaceCueRigMapNaming.Expression,
                                requiresLibraryPresent: () =>
                                    FaceCueOnboardingInspectorButtons.LibraryResolvesForChannel(
                                        FaceCueLibraryChannel.Expression,
                                        () => emotionBrainRef != null && emotionBrainRef.Emotion != null
                                            ? emotionBrainRef.Emotion.ExpressionLibraryAsset : null,
                                        () => LibraryResolver.ResolveExpressionLibraryAsset(null)));
                    }
                    DrawPickerReadout(_emotion?.ActiveRendererGroupIds, ref _emotionPickerExpanded,
                        "Emotion Renderer Groups");
                });
            }, nested: true, error: issues.HasError, warning: issues.HasWarning);
        }





        void DrawEyesSection()
        {
            if (_eyesSO == null) return;

            var drift = KeptDrift(LibraryAlignmentChecker.DriftChannel.Eyes, _eyesExpanded);
            var issues = FaceCueBrainValidation.EyesIssues(_eyesSO, target as FaceCueBrain, drift);



            bool eyeBonesErr = FaceCueBrainValidation.EyesEyeBonesMissing(_eyesSO);
            bool headBoneErr = _headBoneProp != null && _headBoneProp.objectReferenceValue == null;
            bool neckErr     = FaceCueBrainValidation.EyesNeckBonesHaveNull(_eyesSO);
            bool bodyErr     = FaceCueBrainValidation.EyesBodyBonesHaveNull(_eyesSO);
            FaceCueEditorDrawers.Section("Eyes", ref _eyesExpanded, () =>
            {
                DrawIssues(issues);
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var eyesLibProp = _eyesSO?.FindProperty("_eyesLibrary");
                    if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Eyes))
                    {
                        DrawPeerField(_eyesSO, "_eyesLibrary", "Eyes Library");
                        if (eyesLibProp != null)
                            FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                                eyesLibProp, target as FaceCueBrain, RigSetupChannel.Eyes,
                                "eyes library",
                                () => AssetDatabase.LoadAssetAtPath(FaceCuePaths.EyesLibraryPath, typeof(EyesLibraryAsset)),
                                typeof(EyesLibraryAsset), FaceCuePaths.EyesLibraryPath);
                    }
                    DrawPeerField(_eyesSO, "_eyesRigMap",       "Eyes Rig Map");
                    if (_eyesSO != null)
                    {
                        var rigMapProp = _eyesSO.FindProperty("_eyesRigMap");
                        if (rigMapProp != null)
                            FaceCueOnboardingInspectorButtons.DrawChannelRow(
                                rigMapProp, target as FaceCueBrain,
                                RigSetupChannel.Eyes,
                                "eyes rig map", FaceCueRigMapNaming.Eyes);
                    }
                    DrawPeerField(_eyesSO, "_characterUpReference", "Eyes Up Override");
                    DrawPickerReadout(_eyes?.ActiveRendererGroupIds, ref _eyesPickerExpanded,
                        "Eyes Renderer Groups");
                });

                DrawEyesAutoSetupSection(EyesAutoSetupGUI.Worst(
                    EyesAutoSetupGUI.Worst(issues.AutoSetupFixes, headBoneErr ? MessageType.Error : MessageType.None),
                    EyesAutoSetupGUI.LimitFrameFixes(_eyes)));



                FaceCueEditorDrawers.Title("Eyes", null,
                    () => FaceCueEditorDrawers.HeadlessBox(() =>
                        EyeBoneSectionDrawer.DrawEyesGroup(_eyesSO, _eyes)),
                    ref _eyesEyeBonesExpanded, withLine: false, nested: true,
                    error: eyeBonesErr, cullKey: "EyesEyeBones");

                FaceCueEditorDrawers.Title("Head", null,
                    () => FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        EyeBoneSectionDrawer.DrawForwardAndUp(_eyesSO, _eyes,
                            EyeBoneSectionDrawer.HeadFrame, EyesDriver.DrivenBoneSlot.Head);
                        if (_headBoneProp != null)
                            FaceCueEditorDrawers.Field(_headBoneProp, "Head Bone", FieldTier.Basic);
                    }),
                    ref _eyesHeadExpanded, withLine: false, nested: true,
                    error: headBoneErr);

                FaceCueEditorDrawers.Title("Neck", null,
                    () =>
                    {
                        FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            EyeBoneSectionDrawer.DrawForwardAndUp(_eyesSO, _eyes,
                                EyeBoneSectionDrawer.NeckFrame, EyesDriver.DrivenBoneSlot.Neck);
                        });

                        bool listExpanded = _eyesNeckBonesListExpanded;
                        _neckBonesList?.DoLayoutList("Neck Bones (head → root)", ref listExpanded);
                        _eyesNeckBonesListExpanded = listExpanded;
                    },
                    ref _eyesNeckBonesExpanded, withLine: false, nested: true,
                    error: neckErr);

                FaceCueEditorDrawers.Title("Body", null,
                    () =>
                    {
                        FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            EyeBoneSectionDrawer.DrawForwardAndUp(_eyesSO, _eyes,
                                EyeBoneSectionDrawer.BodyFrame, EyesDriver.DrivenBoneSlot.Body);
                        });

                        bool listExpanded = _eyesBodyBonesListExpanded;
                        _bodyBonesList?.DoLayoutList("Body Bones (necks → root)", ref listExpanded);
                        _eyesBodyBonesListExpanded = listExpanded;
                    },
                    ref _eyesBodyBonesExpanded, withLine: false, nested: true,
                    error: bodyErr);
            }, nested: true, error: issues.HasError, warning: issues.HasWarning);
        }










        void DrawEyesAutoSetupSection(MessageType level)
        {
            var brain = target as FaceCueBrain;
            FaceCueEditorDrawers.Title("Auto-Setup", null,
                () => FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    EyesAutoSetupGUI.DrawBody(
                        _eyesSO, serializedObject,
                        _eyes, brain,
                        _eyesAutoSetupNeckCount, _eyesAutoSetupChestCount, _eyesAutoSetupWaistCount,
                        _eyesAutoSetupCervicalYawDeg, _eyesAutoSetupCervicalPitchDownDeg,
                        _eyesAutoSetupCervicalPitchUpDeg,
                        _eyesAutoSetupChainPreset,
                        _headBoneProp, _eyesLeftEyeBoneProp, _eyesRightEyeBoneProp, level: level);
                }),
                ref _eyesAutoSetupExpanded, withLine: false, nested: true);
        }









        static void DrawIssues(Issues issues)
        {
            if (issues.HasError)
                FaceCueEditorDrawers.InfoBox(FormatList(issues.Errors), MessageType.Error);
            if (issues.HasWarning)
                FaceCueEditorDrawers.InfoBox(FormatList(issues.Warnings), MessageType.Warning);
        }

        static string FormatList(System.Collections.Generic.IReadOnlyList<string> items)
            => items.Count == 1 ? items[0] : "• " + string.Join("\n• ", items);




        static void DrawPeerField(SerializedObject so, string propName, string label)
        {
            if (so == null) return;
            var prop = so.FindProperty(propName);
            if (prop == null) return;
            FaceCueEditorDrawers.Field(prop, label, FieldTier.Basic);
        }






        static void DrawPickerReadout(string[] activeGroupIds, ref bool expanded, string cullKey)
        {
            FaceCueEditorDrawers.Title("Renderer Groups", null,
                () => FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    string label =
                        activeGroupIds == null || activeGroupIds.Length == 0
                            ? "(map defaults)"
                            : string.Join(", ", activeGroupIds);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Active groups", label, FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Edit",
                        "open driver inspector below", FieldTier.None);
                }),
                ref expanded,
                withLine: false, nested: true, helpKey: "facecuebraineditor.renderer_groups",
                cullKey: cullKey);
        }

    }
}
#endif
