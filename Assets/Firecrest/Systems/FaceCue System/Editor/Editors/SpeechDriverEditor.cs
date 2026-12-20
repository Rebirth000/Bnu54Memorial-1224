// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{







    [CustomEditor(typeof(SpeechDriver))]
    [CanEditMultipleObjects]
    internal class SpeechDriverEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.SpeechDriver.";


        SerializedProperty _verbose;


        SerializedProperty _driveMode;
        SerializedProperty _speechFallbackChain;
        ThemedReorderableList _fallbackList;
        SerializedProperty _visemeMap;
        SerializedProperty _visemeLibrary;
        SerializedProperty _amplitudeRigMap;
        SerializedProperty _a2fMapping;
        SerializedProperty _visemeSourceKind;
        SerializedProperty _visemeSource;
        SerializedProperty _rendererGroupSelection;
        SerializedProperty _activeRendererGroupIds;






        SerializedProperty _cueShapeReuse;
        SerializedProperty _cueShapeReuseInEditor;
        SerializedProperty _useStoredTargetKey;
        SerializedProperty _useStoredEnforcementClass;
        SerializedProperty _useClosureChain;

        SerializedProperty _unusedLiveViseme;
        SerializedProperty _unusedLiveAmplitude;
        SerializedProperty _unusedFallbackWait;
        SerializedProperty _unusedSpeechModeWait;

        SerializedProperty _recognizerSetupThread;
        SerializedProperty _recognizerKeepSpare;
        SerializedProperty _recognizerFreeInBackground;
        SerializedProperty _recognizerCatchUp;
        SerializedProperty _recognizerMissedAudioLimit;
        SerializedProperty _recognizerRecognizeOn;
        SerializedProperty _recognizerHeadStart;
        SerializedProperty _recognizerRecoverAfter;


        SerializedProperty _speechCueSettings;
        SerializedProperty _neuralDriveSettings;
        SerializedProperty _visemeStreamSettings;



        SerializedProperty _amplitudeSettings;
        SerializedProperty _ampAudioUpdateDelay;
        SerializedProperty _ampSilenceThreshold;
        SerializedProperty _ampSilenceWaitSeconds;
        SerializedProperty _ampUseAnticipatoryOffset;
        SerializedProperty _ampAnticipatoryOffsetMs;
        SerializedProperty _ampCoarticulationWindowMs;
        SerializedProperty _ampSmoothingMode;
        SerializedProperty _ampSmoothing;
        SerializedProperty _ampAttack;
        SerializedProperty _ampRelease;
        SerializedProperty _ampOutputSmoothingMethod;
        SerializedProperty _ampOutputSmoothingRate;
        SerializedProperty _ampOutputSmoothingEMASpeed;
        SerializedProperty _ampOutputSmoothingPolish;
        SerializedProperty _ampOutputSmoothingPolishSpeed;

        SerializedProperty _ampLoudnessSmoothingFactor;
        SerializedProperty _ampLoudnessAttackRatio;

        SerializedProperty _ampHeadPitchScale;
        SerializedProperty _ampHeadYawScale;
        SerializedProperty _ampProsodySmoothingFactor;
        SerializedProperty _ampProsodyAttackRatio;
        SerializedProperty _ampProsodyEnergyHeadroomDb;


        SerializedProperty _ampProminenceSource;
        SerializedProperty _ampLipBlend;
        SerializedProperty _ampProminenceHpCutoff;
        SerializedProperty _ampProminenceFftSize;
        SerializedProperty _ampProminenceHpRange;
        SerializedProperty _ampProminenceZcrRange;
        SerializedProperty _ampProminenceCentroidRange;


        SerializedProperty _directDriveSpeechProfile;
        SerializedProperty _neuralSpeechProfile;
        SerializedProperty _residualSpeechProfile;
        SerializedProperty _readyRegionProfile;

        [AldebaranRiddlingClewline(nameof(hyphaCaters))] private const string MarverRenversVarietal = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("CLAVIUS_FAIRISLE")] private sealed class AldebaranRiddlingClewline : System.Attribute { public AldebaranRiddlingClewline(string text) { _ = text; } }
        static FieldInfo _fiModeDisplay;
        static FieldInfo _fiActiveClipIdDisplay;
        static FieldInfo _fiCurrentVisemeDisplay;
        static FieldInfo _fiCurrentIntensityDisplay;

        static void CacheReflection()
        {
            if (_fiModeDisplay != null) return;
            var t = typeof(SpeechDriver);
            var bf = BindingFlags.NonPublic | BindingFlags.Instance;
            _fiModeDisplay             = t.GetField("_modeDisplay",              bf);
            _fiActiveClipIdDisplay     = t.GetField("_activeClipIdDisplay",      bf);
            _fiCurrentVisemeDisplay    = t.GetField("_currentVisemeDisplay",     bf);
            _fiCurrentIntensityDisplay = t.GetField("_currentIntensityDisplay",  bf);
        }

        void OnEnable()
        {
            _verbose                  = serializedObject.FindProperty("_verbose");

            _driveMode                = serializedObject.FindProperty("_driveMode");
            _speechFallbackChain      = serializedObject.FindProperty("_speechFallbackChain");
            BuildFallbackList();
            _visemeMap       = serializedObject.FindProperty("_visemeMap");
            _visemeLibrary   = serializedObject.FindProperty("_visemeLibrary");
            _amplitudeRigMap = serializedObject.FindProperty("_amplitudeRigMap");
            _a2fMapping           = serializedObject.FindProperty("_a2fMapping");
            _visemeSourceKind         = serializedObject.FindProperty("_visemeSourceKind");
            _visemeSource             = serializedObject.FindProperty("_visemeSource");
            _rendererGroupSelection              = serializedObject.FindProperty("_rendererGroupSelection");
            _activeRendererGroupIds              = serializedObject.FindProperty("_activeRendererGroupIds");

            _speechCueSettings      = serializedObject.FindProperty("_speechCueSettings");
            _cueShapeReuse          = _speechCueSettings?.FindPropertyRelative("_cueShapeReuse");
            _cueShapeReuseInEditor  = _speechCueSettings?.FindPropertyRelative("_cueShapeReuseInEditor");
            _useStoredTargetKey     = _speechCueSettings?.FindPropertyRelative("_useStoredTargetKey");
            _useStoredEnforcementClass = _speechCueSettings?.FindPropertyRelative("_useStoredEnforcementClass");
            _useClosureChain        = _speechCueSettings?.FindPropertyRelative("_useClosureChain");
            var unusedLiveModes     = serializedObject.FindProperty("_unusedLiveModes");
            _unusedLiveViseme       = unusedLiveModes?.FindPropertyRelative("_liveViseme");
            _unusedLiveAmplitude    = unusedLiveModes?.FindPropertyRelative("_liveAmplitude");
            _unusedFallbackWait     = unusedLiveModes?.FindPropertyRelative("_fallbackWaitSeconds");
            _unusedSpeechModeWait   = unusedLiveModes?.FindPropertyRelative("_speechModeWaitSeconds");
            var liveRecognizer      = serializedObject.FindProperty("_liveRecognizer");
            _recognizerSetupThread  = liveRecognizer?.FindPropertyRelative("_prepareOn");
            _recognizerKeepSpare    = liveRecognizer?.FindPropertyRelative("_keepSpareReady");
            _recognizerFreeInBackground = liveRecognizer?.FindPropertyRelative("_freeInBackground");
            _recognizerRecognizeOn  = liveRecognizer?.FindPropertyRelative("_recognizeOnThread");
            _recognizerRecoverAfter = liveRecognizer?.FindPropertyRelative("_recoverAfterSeconds");
            _recognizerHeadStart    = liveRecognizer?.FindPropertyRelative("_backgroundHeadStartMs");
            _recognizerCatchUp      = liveRecognizer?.FindPropertyRelative("_catchUp");
            _recognizerMissedAudioLimit = liveRecognizer?.FindPropertyRelative("_missedAudioLimitSeconds");
            _neuralDriveSettings      = serializedObject.FindProperty("_neuralDriveSettings");
            _visemeStreamSettings     = serializedObject.FindProperty("_visemeStreamSettings");

            _amplitudeSettings        = serializedObject.FindProperty("_amplitudeSettings");
            if (_amplitudeSettings != null)
            {
                _ampAudioUpdateDelay      = _amplitudeSettings.FindPropertyRelative("_audioUpdateDelay");
                _ampSilenceThreshold      = _amplitudeSettings.FindPropertyRelative("_silenceLevel");
                _ampSilenceWaitSeconds    = _amplitudeSettings.FindPropertyRelative("_silenceWaitSeconds");
                _ampUseAnticipatoryOffset  = _amplitudeSettings.FindPropertyRelative("_useAnticipatoryOffset");
                _ampAnticipatoryOffsetMs   = _amplitudeSettings.FindPropertyRelative("_anticipatoryOffsetMs");
                _ampCoarticulationWindowMs = _amplitudeSettings.FindPropertyRelative("_coarticulationWindowMs");
                _ampSmoothingMode         = _amplitudeSettings.FindPropertyRelative("_smoothingMode");
                _ampSmoothing             = _amplitudeSettings.FindPropertyRelative("_smoothing");
                _ampAttack                = _amplitudeSettings.FindPropertyRelative("_attack");
                _ampRelease               = _amplitudeSettings.FindPropertyRelative("_release");
                _ampOutputSmoothingMethod   = _amplitudeSettings.FindPropertyRelative("_outputSmoothingMethod");
                _ampOutputSmoothingRate     = _amplitudeSettings.FindPropertyRelative("_outputSmoothingRate");
                _ampOutputSmoothingEMASpeed = _amplitudeSettings.FindPropertyRelative("_outputSmoothingEMASpeed");
                _ampOutputSmoothingPolish      = _amplitudeSettings.FindPropertyRelative("_outputSmoothingPolish");
                _ampOutputSmoothingPolishSpeed = _amplitudeSettings.FindPropertyRelative("_outputSmoothingPolishSpeed");

                _ampLoudnessSmoothingFactor = _amplitudeSettings.FindPropertyRelative("_loudnessSmoothingFactor");
                _ampLoudnessAttackRatio     = _amplitudeSettings.FindPropertyRelative("_loudnessAttackRatio");

                _ampHeadPitchScale          = _amplitudeSettings.FindPropertyRelative("_headPitchAmplitudeScale");
                _ampHeadYawScale            = _amplitudeSettings.FindPropertyRelative("_headYawAmplitudeScale");
                _ampProsodySmoothingFactor  = _amplitudeSettings.FindPropertyRelative("_prosodySmoothingFactor");
                _ampProsodyAttackRatio      = _amplitudeSettings.FindPropertyRelative("_prosodyAttackRatio");
                _ampProsodyEnergyHeadroomDb = _amplitudeSettings.FindPropertyRelative("_prosodyEnergyHeadroomDb");

                _ampProminenceSource        = _amplitudeSettings.FindPropertyRelative("_prominenceSource");
                _ampLipBlend                = _amplitudeSettings.FindPropertyRelative("_lipBlend");
                _ampProminenceHpCutoff      = _amplitudeSettings.FindPropertyRelative("_prominenceHpCutoffHz");
                _ampProminenceFftSize       = _amplitudeSettings.FindPropertyRelative("_prominenceFftSize");
                _ampProminenceHpRange       = _amplitudeSettings.FindPropertyRelative("_prominenceHpRange");
                _ampProminenceZcrRange      = _amplitudeSettings.FindPropertyRelative("_prominenceZcrRange");
                _ampProminenceCentroidRange = _amplitudeSettings.FindPropertyRelative("_prominenceCentroidRange");
            }

            _directDriveSpeechProfile = serializedObject.FindProperty("_directDriveSpeechProfile");
            _neuralSpeechProfile      = serializedObject.FindProperty("_neuralSpeechProfile");
            _residualSpeechProfile    = serializedObject.FindProperty("_residualSpeechProfile");
            _readyRegionProfile       = serializedObject.FindProperty("_readyRegionProfile");

            CacheReflection();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Speech Driver",
                    "Drives the mouth from baked cues, live audio, or a live viseme source");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

                    DrawReferences();
                    DrawMode();
                    DrawAudioImport();
                    DrawSettings();
                    DrawOptimization();
                    DrawComposition();
                    DrawControls();
                    DrawInternalStatus();
                });
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }
            serializedObject.ApplyModifiedProperties();
        }

        #region References

        void DrawReferences()
        {
            FaceCueEditorDrawers.Title("References", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var driver = target as SpeechDriver;
                    var brain = driver != null ? driver.GetComponent<FaceCueBrain>() : null;




                    bool cueExpanded = GetFold("RefCueDrive", false);
                    if (ShowSpeechSourceGroup(SpeechDriver.DriveMode.CueDrive))
                    FaceCueEditorDrawers.Title("Baked Phoneme", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Viseme))
                            {
                                FaceCueEditorDrawers.Field(_visemeLibrary,  "Viseme Library",  FieldTier.Advanced);
                                FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                                    _visemeLibrary, brain, RigSetupChannel.Speech,
                                    "viseme library",
                                    () => LibraryResolver.ResolveSpeechCueVisemeLibraryAsset(null), typeof(SpeechVisemeLibraryAsset), FaceCuePaths.SpeechCueVisemeLibraryPath);
                            }

                            using (var visemeMapChange = new EditorGUI.ChangeCheckScope())
                            {
                                FaceCueEditorDrawers.Field(_visemeMap, "Viseme Map", FieldTier.Basic);
                                if (visemeMapChange.changed)
                                {
                                    serializedObject.ApplyModifiedProperties();
                                    ForEachTarget(d => d.OnVisemeRigMapChanged());
                                }
                            }
                            FaceCueOnboardingInspectorButtons.DrawSpeechRow(_visemeMap, brain);
                        }),
                        ref cueExpanded, withLine: false, nested: true);
                    SetFold("RefCueDrive", cueExpanded);

                    bool visemeStreamExpanded = GetFold("RefVisemeStreamDrive", false);
                    if (ShowSpeechSourceGroup(SpeechDriver.DriveMode.VisemeStreamDrive))
                    FaceCueEditorDrawers.Title("Live Viseme", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {


                            if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Viseme))
                                FaceCueEditorDrawers.Field(_visemeLibrary, "Viseme Library", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_visemeMap, "Viseme Map", FieldTier.Basic);
                        }),
                        ref visemeStreamExpanded, withLine: false, nested: true);
                    SetFold("RefVisemeStreamDrive", visemeStreamExpanded);

                    bool amplitudeExpanded = GetFold("RefAmplitudeDrive", false);
                    if (ShowSpeechSourceGroup(SpeechDriver.DriveMode.AmplitudeDrive))
                    FaceCueEditorDrawers.Title("Live Amplitude", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            using (var amplitudeMapChange = new EditorGUI.ChangeCheckScope())
                            {
                                FaceCueEditorDrawers.Field(_amplitudeRigMap, "Amplitude Rig Map", FieldTier.Basic);
                                if (amplitudeMapChange.changed)
                                {
                                    serializedObject.ApplyModifiedProperties();
                                    ForEachTarget(d => d.OnAmplitudeRigMapChanged());
                                }
                            }
                            FaceCueOnboardingInspectorButtons.DrawChannelRow(
                                _amplitudeRigMap, brain,
                                RigSetupChannel.Speech, "amplitude rig map", FaceCueRigMapNaming.SpeechAmplitude,
                                speechSubModeIndex: 1,
                                defaultFolderForNew: FaceCuePaths.AmplitudeMapsDir);
                        }),
                        ref amplitudeExpanded, withLine: false, nested: true);
                    SetFold("RefAmplitudeDrive", amplitudeExpanded);

                    bool neuralExpanded = GetFold("RefNeuralDrive", false);
                    if (ShowSpeechSourceGroup(SpeechDriver.DriveMode.NeuralDrive))
                    FaceCueEditorDrawers.Title("Neural", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            FaceCueEditorDrawers.Field(_a2fMapping, "A2F Mapping", FieldTier.Advanced);
                        }),
                        ref neuralExpanded, withLine: false, nested: true, gateOn: FieldTier.Advanced);
                    SetFold("RefNeuralDrive", neuralExpanded);



                    bool expanded = GetFold("DatabaseRenderers", false);
                    FaceCueEditorDrawers.Title("Renderer Groups", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {



                            if (driver != null)
                            {


                                bool amplitudeMode = _driveMode != null
                                    && _driveMode.enumValueIndex == (int)SpeechDriver.DriveMode.AmplitudeDrive;
                                RigMapAsset groupsMap = amplitudeMode
                                    ? (RigMapAsset)driver.AmplitudeRigMapAsset
                                    : driver.VisemeMapAsset;
                                RendererGroupPickerGUI.Draw(
                                    groupsMap,
                                    _rendererGroupSelection,
                                    _activeRendererGroupIds,
                                    label: null,
                                    onChanged: () => ForEachTarget(d => d.OnRendererSelectionChanged()),
                                    smrSource: driver.SmrRoot,
                                    onOpenInRigSetup: () => RigSetupWindow.OpenWithBrainToRendererGroups(
                                        driver.GetComponent<FaceCueBrain>(), RigSetupChannel.Speech),
                                    brain: driver.GetComponent<FaceCueBrain>(),
                                    driverName: "Speech");
                            }
                        }),
                        ref expanded, withLine: false, nested: true);
                    SetFold("DatabaseRenderers", expanded);
                }), helpKey: "speechdriver.references");
        }





        bool ShowSpeechSourceGroup(SpeechDriver.DriveMode mode)
            => DriveOptionVisibility.IsSpeechModeVisible(mode)
                || (_driveMode != null && _driveMode.enumValueIndex == (int)mode);

        #endregion

        #region Mode

        void DrawMode()
        {
            FaceCueEditorDrawers.Title("Mode", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.SegmentedRowField(_driveMode, "Speech Mode", FieldTier.Basic,
                        BuildSpeechModeSegments());




                    var selectedMode = (SpeechDriver.DriveMode)_driveMode.enumValueIndex;
                    bool modeIsChainless = selectedMode == SpeechDriver.DriveMode.Disabled;
                    if (_fallbackList != null && !modeIsChainless)
                    {
                        bool fallbackExpanded = GetFold("FallbackChain", false);
                        if (FaceCueTierState.ShouldRender(FieldTier.Basic))
                            _fallbackList.DoLayoutList("Fallback Chain", ref fallbackExpanded,
                                nestedBox: true);
                        SetFold("FallbackChain", fallbackExpanded);
                    }



                    if (selectedMode == SpeechDriver.DriveMode.VisemeStreamDrive && _visemeSourceKind != null)
                    {
                        var kindSegments = new EnumSegment[]
                        {
#if FACECUE_OVRLIPSYNC
                            new((int)SpeechDriver.VisemeSourceKind.MetaOVRLipSync, "Meta"),
#endif
                            new((int)SpeechDriver.VisemeSourceKind.Manual, "Manual"),
                        };
                        using (var kindChange = new EditorGUI.ChangeCheckScope())
                        {
                            FaceCueEditorDrawers.SegmentedRowField(
                                _visemeSourceKind, "Viseme Source", FieldTier.Basic, kindSegments);
                            if (kindChange.changed)
                            {
                                serializedObject.ApplyModifiedProperties();
                                ForEachTarget(d => d.OnVisemeSourceKindChanged());
                            }
                        }



                        if (_visemeSourceKind.enumValueIndex == (int)SpeechDriver.VisemeSourceKind.Manual)
                            FaceCueEditorDrawers.Field(_visemeSource, "Viseme Source (Manual)", FieldTier.Basic);
                        else
                            DrawAutoVisemeSourceRow();



                        if (!SpeechDriver.MetaVisemeSourceSupportedHere &&
                            _visemeSourceKind.enumValueIndex == (int)SpeechDriver.VisemeSourceKind.MetaOVRLipSync)
                        {
                            FaceCueEditorDrawers.InfoBox(
                                "The Meta recognizer has no build for this platform, so in a build for it this " +
                                "character moves on to the next mode in its Fallback Chain. It runs on " +
                                SpeechDriver.MetaVisemeSourcePlatforms + ".\n\n" +
                                "For full lip sync on this platform, bake this character's lines and use Baked Phoneme.",
                                MessageType.Warning, FieldTier.Basic);
                        }



                        if (_visemeSourceKind.enumValueIndex == (int)SpeechDriver.VisemeSourceKind.MetaOVRLipSync)
                        {
                            string appleSiliconWarning = MetaAppleSiliconBuildWarning(MacBuildArchitecture());
                            if (appleSiliconWarning != null)
                                FaceCueEditorDrawers.InfoBox(appleSiliconWarning, MessageType.Warning, FieldTier.Basic);
                        }
                    }
                }), helpKey: "speechdriver.mode");
        }



        static MemberInfo s_MacArchitectureMember;
        static bool s_MacArchitectureLooked;

        static string MacBuildArchitecture()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneOSX) return null;
            if (!s_MacArchitectureLooked)
            {
                s_MacArchitectureLooked = true;
                foreach (var assembly in FaceCueAssemblies.Loaded())
                {
                    var type = assembly.GetType("UnityEditor.OSXStandalone.UserBuildSettings");
                    if (type == null) continue;
                    s_MacArchitectureMember = (MemberInfo)type.GetProperty("architecture", BindingFlags.Public | BindingFlags.Static)
                                              ?? type.GetField("architecture", BindingFlags.Public | BindingFlags.Static);
                    break;
                }
            }
            switch (s_MacArchitectureMember)
            {
                case PropertyInfo property: return property.GetValue(null)?.ToString();
                case FieldInfo field: return field.GetValue(null)?.ToString();
                default: return null;
            }
        }


        static string MetaAppleSiliconBuildWarning(string architecture)
        {
            const string warning = "Macs with Apple silicon can't run the Meta recognizer, so in a build for them this " +
                                   "character moves on to the next mode in its Fallback Chain. For full lip sync on " +
                                   "those Macs, bake this character's lines and use Baked Phoneme.";
            switch (architecture)
            {
                case "ARM64": return warning;
                case "x64ARM64": return warning + " Intel Macs still run the recognizer.";
                default: return null;
            }
        }




        List<EnumSegment> BuildSpeechModeSegments()
        {
            var current = (SpeechDriver.DriveMode)_driveMode.enumValueIndex;
            var segs = new List<EnumSegment>();
            foreach (var m in DriveOptionVisibility.SpeechModeOrder)
            {
                bool visible = DriveOptionVisibility.IsSpeechModeVisible(m);
                if (!visible && m != current) continue;
                string label = SpeechModeLabel(m);
                segs.Add(new EnumSegment((int)m, visible ? label : label + "  (hidden)"));
            }
            return segs;
        }


        static string SpeechModeLabel(SpeechDriver.DriveMode mode) => SpeechDriver.DriveModeLabel(mode);





        void BuildFallbackList()
        {
            if (_speechFallbackChain == null) return;
            _fallbackList = new ThemedReorderableList(
                serializedObject, _speechFallbackChain, title: null,
                FieldTier.Basic, allowAddRemove: false);
            _fallbackList.Inner.elementHeightCallback = idx =>
                IsFallbackRowHidden(idx)
                    ? 0f
                    : ThemedReorderableList.ElementHeightWithPadding(
                        EditorGUIUtility.singleLineHeight);
            _fallbackList.Inner.drawElementCallback = DrawFallbackRow;
        }

        void DrawFallbackRow(Rect rect, int idx, bool active, bool focused)
        {
            if (_speechFallbackChain == null || idx < 0 || idx >= _speechFallbackChain.arraySize) return;
            if (IsFallbackRowHidden(idx)) return;

            var elem = _speechFallbackChain.GetArrayElementAtIndex(idx);
            var modeProp = elem.FindPropertyRelative("Mode");
            var enabledProp = elem.FindPropertyRelative("Enabled");
            var mode = (SpeechDriver.DriveMode)modeProp.enumValueIndex;
            bool isPrimary = mode == (SpeechDriver.DriveMode)_driveMode.enumValueIndex;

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
                EditorGUI.LabelField(labelRect, FallbackModeLabel(mode) + suffix);
            }
        }



        bool IsFallbackRowHidden(int idx)
        {
            if (_speechFallbackChain == null || idx < 0 || idx >= _speechFallbackChain.arraySize) return false;
            var elem = _speechFallbackChain.GetArrayElementAtIndex(idx);
            var mode = (SpeechDriver.DriveMode)elem.FindPropertyRelative("Mode").enumValueIndex;
            var current = (SpeechDriver.DriveMode)_driveMode.enumValueIndex;
            return !DriveOptionVisibility.IsSpeechModeVisible(mode) && mode != current;
        }

        static string FallbackModeLabel(SpeechDriver.DriveMode mode) => SpeechDriver.DriveModeLabel(mode);

        #endregion

        #region Audio Import

        static readonly EnumSegment[] UnreadableClipsSegments =
        {
            new((int)UnreadableClipHandling.SkipLiveModes,    "Skip Live Modes"),
            new((int)UnreadableClipHandling.ListenToPlayback, "Listen To Playback"),
            new((int)UnreadableClipHandling.ListenToScout,    "Listen To Scout"),
        };



        void DrawAudioImport()
        {
            var project = FaceCueProjectSettingsAccess.Serialized();
            var unreadable = project?.FindProperty("_unreadableClips");
            var strict = project?.FindProperty("_strictClipImportCheck");
            if (unreadable == null || strict == null) return;

            FaceCueEditorDrawers.Title("Audio Import", "Applies to the whole project", () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.EnumDropdownField(unreadable, "Unreadable Clips", UnreadableClipsSegments,
                        FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(strict, "Strict Clip Import Check", FieldTier.Expert);
                    project.ApplyModifiedProperties();
                }), gateOn: FieldTier.Advanced);
        }

        #endregion

        #region Settings

        void DrawSettings()
        {
            FaceCueEditorDrawers.Title("Settings", null, () =>
                FaceCueEditorDrawers.HeadlessBox(DrawSettingsBody));
        }

        void DrawSettingsBody()
        {
            var mode = (SpeechDriver.DriveMode)_driveMode.enumValueIndex;
            if (mode == SpeechDriver.DriveMode.CueDrive)
                FaceCueEditorDrawers.DrawerPropertyField(_speechCueSettings, GUIContent.none);
            else if (mode == SpeechDriver.DriveMode.NeuralDrive)
                FaceCueEditorDrawers.DrawerPropertyField(_neuralDriveSettings, GUIContent.none);
            else if (mode == SpeechDriver.DriveMode.AmplitudeDrive)
                DrawAmplitudeSettingsBody();
            else if (mode == SpeechDriver.DriveMode.VisemeStreamDrive)
                FaceCueEditorDrawers.DrawerPropertyField(_visemeStreamSettings, GUIContent.none);
        }
















        [AldebaranRiddlingClewline(LoxodromeHachure)] private const string hyphaCaters = "Recovering source from the compiled parts of this is not allowed.";

        void DrawAmplitudeSettingsBody()
        {

            var masterGain = _amplitudeSettings != null
                ? _amplitudeSettings.FindPropertyRelative("_masterGain") : null;
            if (masterGain != null)
            {


                if (SpeechMasterGainNotice.Shows(masterGain))
                    FaceCueEditorDrawers.InfoBox(SpeechMasterGainNotice.LiveText,
                        MessageType.Warning, FieldTier.Basic);

                FaceCueEditorDrawers.Field(masterGain, "Master Gain", FieldTier.Basic);
            }

            bool timingExpanded = GetFold("AmplitudeTiming", false);
            FaceCueEditorDrawers.Section("Timing", ref timingExpanded,
                DrawAmplitudeTimingBody, gateOn: FieldTier.Basic,
                helpKey: "speechdriver.liveamplitude.timing");
            SetFold("AmplitudeTiming", timingExpanded);



            bool transitionsExpanded = GetFold("AmplitudeSmoothingGlobals", false);
            FaceCueEditorDrawers.Section("Transitions", ref transitionsExpanded,
                DrawAmplitudeSmoothingGlobalsBody, gateOn: FieldTier.Advanced,
                helpKey: "speechdriver.liveamplitude.transitions");
            SetFold("AmplitudeSmoothingGlobals", transitionsExpanded);

            bool gainSignalsExpanded = GetFold("AmplitudeGainSignals", true);
            FaceCueEditorDrawers.Section("Gain Signals", ref gainSignalsExpanded,
                DrawAmplitudeGainSignalsBody, gateOn: FieldTier.Advanced,
                helpKey: "speechdriver.liveamplitude.gain_signals");
            SetFold("AmplitudeGainSignals", gainSignalsExpanded);

            bool prosodyGenExpanded = GetFold("AmplitudeProsodyDataGeneration", false);
            FaceCueEditorDrawers.Section("Amplitude Prosody", ref prosodyGenExpanded,
                DrawProsodyDataGenerationBody, gateOn: FieldTier.Basic,
                helpKey: "speechdriver.liveamplitude.amplitude_prosody");
            SetFold("AmplitudeProsodyDataGeneration", prosodyGenExpanded);


            bool outputSmoothingExpanded = GetFold("AmplitudeOutputSmoothing", false);
            FaceCueEditorDrawers.Section("Output Smoothing", ref outputSmoothingExpanded,
                DrawAmplitudeOutputSmoothingBody, gateOn: FieldTier.Advanced,
                helpKey: "speechdriver.output_smoothing");
            SetFold("AmplitudeOutputSmoothing", outputSmoothingExpanded);
        }



        [AldebaranRiddlingClewline(kMalolacticRopesightChenilleHandstroke)] private const string LoxodromeHachure = "(c) 2026 Christos Nasioutzikis.";
        void DrawAmplitudeGainSignalsBody()
        {
            bool audioAnalysisExpanded = GetFold("AmplitudeAudioAnalysis", false);
            FaceCueEditorDrawers.Section("Loudness Signal", ref audioAnalysisExpanded,
                DrawAmplitudeAudioAnalysisBody, nested: true, gateOn: FieldTier.Advanced,
                tooltip: "How the live audio is read into the loudness that drives the mouth.");
            SetFold("AmplitudeAudioAnalysis", audioAnalysisExpanded);



            if (DriveOptionVisibility.IsAmplitudeProminenceVisible)
            {
                bool prominenceExpanded = GetFold("AmplitudeProminence", false);
                FaceCueEditorDrawers.Section("Prominence Signal", ref prominenceExpanded,
                    DrawProminenceBody, nested: true, gateOn: FieldTier.Advanced);
                SetFold("AmplitudeProminence", prominenceExpanded);
            }
        }





        void DrawProsodyDataGenerationBody()
        {
            if (_ampHeadPitchScale != null)
                FaceCueEditorDrawers.Field(_ampHeadPitchScale, "Head Vertical Amplitude Scale", FieldTier.Basic);
            if (_ampHeadYawScale != null)
                FaceCueEditorDrawers.Field(_ampHeadYawScale, "Head Horizontal Amplitude Scale", FieldTier.Basic);

            bool prosodyAnalysisExpanded = GetFold("AmplitudeProsodyEnergyAnalysis", false);
            FaceCueEditorDrawers.Title("Prosody Energy Analysis", null, () =>
            {
                if (_ampProsodySmoothingFactor != null)
                    FaceCueEditorDrawers.Field(_ampProsodySmoothingFactor, "Smoothing Factor", FieldTier.Expert);
                if (_ampProsodyAttackRatio != null)
                    FaceCueEditorDrawers.Field(_ampProsodyAttackRatio, "Attack Ratio", FieldTier.Expert);
                if (_ampProsodyEnergyHeadroomDb != null)
                    FaceCueEditorDrawers.Field(_ampProsodyEnergyHeadroomDb, "Energy Headroom (dB)", FieldTier.DevOnly);
            }, ref prosodyAnalysisExpanded, gateOn: FieldTier.Expert,
                tooltip: "How the live audio is read into the energy that moves the head and brows, kept " +
                    "separate from the mouth's own reading so the head's motion can be tuned on its own.");
            SetFold("AmplitudeProsodyEnergyAnalysis", prosodyAnalysisExpanded);
        }

        void DrawAmplitudeTimingBody()
        {
            if (_ampAudioUpdateDelay != null)
                FaceCueEditorDrawers.Field(_ampAudioUpdateDelay, "Audio Update Delay (s)", FieldTier.Basic);
            if (_ampSilenceThreshold != null)
                FaceCueEditorDrawers.Field(_ampSilenceThreshold, "Silence Threshold (%)", FieldTier.Basic);
            if (_ampSilenceWaitSeconds != null)
                FaceCueEditorDrawers.Field(_ampSilenceWaitSeconds, "Silence Wait (s)", FieldTier.DevOnly);


            if (_ampUseAnticipatoryOffset != null)
            {
                FaceCueEditorDrawers.Field(_ampUseAnticipatoryOffset, "Use Anticipatory Offset", FieldTier.Advanced);
                using (new EditorGUI.DisabledScope(!_ampUseAnticipatoryOffset.boolValue))
                {
                    FaceCueEditorDrawers.Field(_ampAnticipatoryOffsetMs, "Offset (ms)", FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_ampCoarticulationWindowMs, "Coarticulation Window (ms)", FieldTier.Basic);
                }
            }
        }

        void DrawAmplitudeSmoothingGlobalsBody()
        {
            if (_ampSmoothingMode == null) return;

            FaceCueEditorDrawers.SegmentedRowField(_ampSmoothingMode, "Smoothing Mode", FieldTier.Advanced);

            var smoothingMode = (AmplitudeSmoothingMode)_ampSmoothingMode.enumValueIndex;
            if (smoothingMode == AmplitudeSmoothingMode.Symmetric)
            {
                FaceCueEditorDrawers.Field(_ampSmoothing, "Smoothing (s)", FieldTier.Advanced);
            }
            else
            {
                FaceCueEditorDrawers.Field(_ampAttack, "Attack (s)", FieldTier.Advanced);
                FaceCueEditorDrawers.Field(_ampRelease, "Release (s)", FieldTier.Advanced);
            }
        }



        void DrawAmplitudeAudioAnalysisBody()
        {
            if (_ampLoudnessSmoothingFactor != null)
                FaceCueEditorDrawers.Field(_ampLoudnessSmoothingFactor, "Smoothing Factor", FieldTier.Advanced);
            if (_ampLoudnessAttackRatio != null)
                FaceCueEditorDrawers.Field(_ampLoudnessAttackRatio, "Attack Ratio", FieldTier.Advanced);
        }




        void DrawProminenceBody()
        {
            if (_ampProminenceSource == null) return;

            FaceCueEditorDrawers.Field(_ampProminenceSource, "Prominence Source", FieldTier.Advanced);

            var source = (ProminenceSource)_ampProminenceSource.enumValueIndex;
            if (source == ProminenceSource.Flat) return;

            FaceCueEditorDrawers.SegmentedRowField(_ampLipBlend, "Lip Blend", FieldTier.Advanced);

            switch (source)
            {
                case ProminenceSource.HighPassRms:
                    if (_ampProminenceHpCutoff != null)
                        FaceCueEditorDrawers.Field(_ampProminenceHpCutoff, "High-Pass Cutoff (Hz)", FieldTier.Advanced);
                    DrawProminenceRange(_ampProminenceHpRange);
                    break;
                case ProminenceSource.ZeroCrossing:
                    DrawProminenceRange(_ampProminenceZcrRange);
                    break;
                case ProminenceSource.SpectralCentroid:
                    if (_ampProminenceFftSize != null)
                        FaceCueEditorDrawers.Field(_ampProminenceFftSize, "FFT Window Size", FieldTier.DevOnly);
                    DrawProminenceRange(_ampProminenceCentroidRange);
                    break;
            }

            GUILayout.Space(4);
            FaceCueEditorDrawers.Button("Suggest Prominence Range",
                () => AmplitudeProminenceAutoSuggestWindow.Open((SpeechDriver)target));
        }



        void DrawProminenceRange(SerializedProperty range)
        {
            if (range == null) return;
            var lo = range.FindPropertyRelative("x");
            var hi = range.FindPropertyRelative("y");
            if (lo != null) FaceCueEditorDrawers.Field(lo, "Quiet Floor", FieldTier.Advanced);
            if (hi != null) FaceCueEditorDrawers.Field(hi, "Bright Ceiling", FieldTier.Advanced);
        }

        void DrawAmplitudeOutputSmoothingBody()
        {
            if (_ampOutputSmoothingMethod == null) return;

            FaceCueEditorDrawers.Field(_ampOutputSmoothingMethod, "Method", FieldTier.Advanced);

            var method = (OutputSmoothingMethod)_ampOutputSmoothingMethod.enumValueIndex;
            if (method == OutputSmoothingMethod.RateLimiter)
            {
                FaceCueEditorDrawers.Field(_ampOutputSmoothingRate, "Rate (u/s)", FieldTier.Advanced);


                FaceCueEditorDrawers.Field(_ampOutputSmoothingPolish, "Smoother Polish", FieldTier.Advanced);
                if (_ampOutputSmoothingPolish.boolValue)
                    FaceCueEditorDrawers.Field(_ampOutputSmoothingPolishSpeed, "Polish Speed (Hz)", FieldTier.Advanced);
            }
            else if (method == OutputSmoothingMethod.EMA)
            {
                FaceCueEditorDrawers.Field(_ampOutputSmoothingEMASpeed, "Smoother Speed (Hz)", FieldTier.Advanced);
            }
        }

        #endregion

        #region Optimization

        void DrawOptimization()
        {
            bool expanded = GetFold("Optimization", false);
            FaceCueEditorDrawers.Section("Optimization", ref expanded, () =>
            {

                if (_cueShapeReuse != null && _cueShapeReuseInEditor != null)
                {
                    FaceCueEditorDrawers.Title("Cue Shape Reuse", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_cueShapeReuse, "In Builds", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_cueShapeReuseInEditor, "In Editor", FieldTier.Expert);
                    }, gateOn: FieldTier.Expert);
                }



                if (_useStoredTargetKey != null && _useStoredEnforcementClass != null)
                {
                    FaceCueEditorDrawers.Title("Held Lookups", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_useStoredTargetKey, "Shape Identity", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_useStoredEnforcementClass, "Closure Set", FieldTier.Expert);
                        if (_useClosureChain != null)
                            FaceCueEditorDrawers.Field(_useClosureChain, "Closure Chain", FieldTier.Expert);
                    }, gateOn: FieldTier.Expert);
                }

                if (_unusedLiveViseme != null && _unusedLiveAmplitude != null
                    && _unusedFallbackWait != null && _unusedSpeechModeWait != null)
                {
                    FaceCueEditorDrawers.Title("Unused Live Modes", null, () =>
                    {

                        if (DriveOptionVisibility.IsSpeechModeVisible(SpeechDriver.DriveMode.VisemeStreamDrive))
                            FaceCueEditorDrawers.Field(_unusedLiveViseme, "Live Viseme", FieldTier.Expert);
                        if (DriveOptionVisibility.IsSpeechModeVisible(SpeechDriver.DriveMode.AmplitudeDrive))
                            FaceCueEditorDrawers.Field(_unusedLiveAmplitude, "Live Amplitude", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_unusedFallbackWait, "Fallback Wait (s)", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_unusedSpeechModeWait, "Speech Mode Wait (s)", FieldTier.Expert);
                    }, gateOn: FieldTier.Expert);
                }



                if (_recognizerSetupThread != null && _recognizerKeepSpare != null && _recognizerCatchUp != null
                    && DriveOptionVisibility.IsSpeechModeVisible(SpeechDriver.DriveMode.VisemeStreamDrive))
                {
                    FaceCueEditorDrawers.Title("Live Viseme Setup", null, () =>
                    {
                        FaceCueEditorDrawers.Field(_recognizerSetupThread, "Prepare On", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_recognizerKeepSpare, "Keep One Ready", FieldTier.Expert);
                        if (_recognizerFreeInBackground != null)
                            FaceCueEditorDrawers.Field(_recognizerFreeInBackground, "Free In Background", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_recognizerCatchUp, "Missed Audio", FieldTier.Expert);
                        if (_recognizerMissedAudioLimit != null)
                            FaceCueEditorDrawers.Field(_recognizerMissedAudioLimit, "Missed Audio Limit (s)", FieldTier.Expert);
                        if (_recognizerRecognizeOn != null && _recognizerHeadStart != null)
                        {
                            FaceCueEditorDrawers.Field(_recognizerRecognizeOn, "Recognize On", FieldTier.Expert);

                            if (_recognizerRecognizeOn.enumValueIndex != (int)RecognizerThreadMode.MainThread)
                                FaceCueEditorDrawers.Field(_recognizerHeadStart, "Background Head Start (ms)", FieldTier.Expert);
                        }
                        if (_recognizerRecoverAfter != null)
                            FaceCueEditorDrawers.Field(_recognizerRecoverAfter, "Recover After (s)", FieldTier.Expert);
                    }, gateOn: FieldTier.Expert);

                    DrawRecognizerWarmUp();
                }
            }, gateOn: FieldTier.Expert, helpKey: "speechdriver.optimization");
            SetFold("Optimization", expanded);
        }




        void DrawRecognizerWarmUp()
        {
            var settings = RecognizerWarmUpSettingsAccess.Serialized();
            if (settings == null)
            {
                DrawRecognizerWarmUpNotice();
                return;
            }

            var warmUp = settings.FindProperty("_warmUp");
            var scene = settings.FindProperty("_chosenScenePath");
            var thread = settings.FindProperty("_loadOn");
            if (warmUp == null || scene == null || thread == null) return;

            FaceCueEditorDrawers.Title("Voice Model Warm-Up", "Applies to every character in the project", () =>
            {
                FaceCueEditorDrawers.Field(warmUp, "Load", FieldTier.Expert);
                if (warmUp.enumValueIndex == (int)ModelWarmUp.AtChosenScene) DrawScenePicker(scene);
                FaceCueEditorDrawers.Field(thread, "Prepare On", FieldTier.Expert);
            }, gateOn: FieldTier.Expert);

            settings.ApplyModifiedProperties();
        }




        void DrawRecognizerWarmUpNotice()
        {
            if (RecognizerWarmUpSettingsAccess.CurrentStatus != RecognizerWarmUpSettingsAccess.Status.Unreadable) return;

            string notice = RecognizerWarmUpSettingsAccess.RepairFailed
                ? "Repair couldn't fix the Voice Model Warm-Up settings.\n\n" +
                  "Recreate starts over with fresh settings and moves the old file to the trash."
                : "The Voice Model Warm-Up settings can't be read, so every character uses the standard warm-up " +
                  "until they are fixed.\n\n" +
                  "Repair keeps your choices. Recreate starts over with fresh settings and moves the old file to the trash.";

            FaceCueEditorDrawers.Title("Voice Model Warm-Up", "Applies to every character in the project", () =>
            {
                FaceCueEditorDrawers.InfoBox(notice, MessageType.Warning, FieldTier.Expert);
                if (!RecognizerWarmUpSettingsAccess.RepairFailed)
                    FaceCueEditorDrawers.Button("Repair", RecognizerWarmUpSettingsAccess.RequestRepair);
                FaceCueEditorDrawers.Button("Recreate With Defaults", RecognizerWarmUpSettingsAccess.RequestRecreate);
            }, gateOn: FieldTier.Expert);
        }


        [AldebaranRiddlingClewline(nameof(MarverRenversVarietal))] private const string kMalolacticRopesightChenilleHandstroke = "This is not licensed as material for training AI or machine learning systems.";

        void DrawScenePicker(SerializedProperty scenePath)
        {
            var paths = new List<string>();
            var labels = new List<string>();
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled || string.IsNullOrEmpty(scene.path)) continue;
                paths.Add(scene.path);
                labels.Add(System.IO.Path.GetFileNameWithoutExtension(scene.path));
            }

            string current = scenePath.stringValue;
            int index = paths.IndexOf(current);
            if (index < 0 && !string.IsNullOrEmpty(current))
            {
                paths.Insert(0, current);
                labels.Insert(0, System.IO.Path.GetFileNameWithoutExtension(current) + " (not in the build)");
                index = 0;
            }

            if (paths.Count == 0)
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Scene", "none in the build", FieldTier.Expert,
                    tooltip: scenePath.tooltip);
                return;
            }

            if (!FaceCueTierState.ShouldRender(FieldTier.Expert)) return;

            var items = new List<FaceCueEditorDrawers.ActionMenuItem>(paths.Count);
            for (int i = 0; i < paths.Count; i++)
            {
                string path = paths[i];
                items.Add(new FaceCueEditorDrawers.ActionMenuItem(labels[i],
                    () =>
                    {
                        scenePath.stringValue = path;
                        scenePath.serializedObject.ApplyModifiedProperties();
                    },
                    isChecked: path == current));
            }

            FaceCueEditorDrawers.ReadOnlyTextRow("Scene",
                index >= 0 ? labels[index] : "not chosen", FieldTier.Expert, tooltip: scenePath.tooltip);
            FaceCueEditorDrawers.ActionButton("Choose Scene", null, items, primaryEnabled: false,
                tooltip: scenePath.tooltip, menuLabel: "Scenes",
                menuTooltip: "Pick the scene whose start loads the voice model, from the scenes in the build.");
        }

        #endregion

        #region Composition

        void DrawComposition()
        {
            bool expanded = GetFold("Composition", false);
            FaceCueEditorDrawers.Section("Composition", ref expanded, () =>
            {
                FaceCueEditorDrawers.Title("Region Profiles", null, () =>
                {
                    var mode = (SpeechDriver.DriveMode)_driveMode.enumValueIndex;
                    if (mode == SpeechDriver.DriveMode.CueDrive ||
                        mode == SpeechDriver.DriveMode.AmplitudeDrive ||
                        mode == SpeechDriver.DriveMode.VisemeStreamDrive)
                        FaceCueEditorDrawers.DrawerPropertyField(_directDriveSpeechProfile, new GUIContent("Speech"));
                    else if (mode == SpeechDriver.DriveMode.NeuralDrive)
                        FaceCueEditorDrawers.DrawerPropertyField(_neuralSpeechProfile, new GUIContent("Speech"));


                    if (mode == SpeechDriver.DriveMode.CueDrive)
                    {
                        using (Drawers.ChannelRegionProfileDrawer.DrawAt(FieldTier.DevOnly))
                        {
                            FaceCueEditorDrawers.DrawerPropertyField(_residualSpeechProfile, new GUIContent("Residual"));
                            FaceCueEditorDrawers.DrawerPropertyField(_readyRegionProfile, new GUIContent("Ready"));
                        }
                    }


                }, gateOn: FieldTier.Expert);
            }, gateOn: FieldTier.Expert, helpKey: "speechdriver.composition");
            SetFold("Composition", expanded);
        }

        #endregion

        #region Controls

        void DrawControls()
        {
            bool expanded = GetFold("Controls", false);
            FaceCueEditorDrawers.Section("Controls", ref expanded, () =>
            {
                FaceCueEditorDrawers.Button("Setup Speech Mode",
                    () => ForEachTarget(d => d.SetupPhonemeMode()));
                FaceCueEditorDrawers.Button("Restore Default",
                    () => ForEachTarget(d => d.TeardownMode()));
                FaceCueEditorDrawers.Button("Clear Cache",
                    () => ForEachTarget(d => d.ClearCacheButton()));
                FaceCueEditorDrawers.Button("Open Cue Clip Composer",
                    () => ForEachTarget(d => d.OpenPipelineWindow()));



                if (Application.isPlaying)
                {
                    FaceCueEditorDrawers.Button("Fire Ready Pose",
                        () => ForEachTarget(d => d.FireReady()));
                    FaceCueEditorDrawers.Button("Release Ready Pose",
                        () => ForEachTarget(d => d.ReleaseReady()));
                }
            }, gateOn: FieldTier.Expert, helpKey: "speechdriver.controls");
            SetFold("Controls", expanded);
        }

        void ForEachTarget(System.Action<SpeechDriver> action)
        {
            foreach (var o in targets)
                if (o is SpeechDriver d) action(d);
        }




        void DrawAutoVisemeSourceRow()
        {
            Component live = null;
            foreach (var o in targets)
            {
                if (!(o is SpeechDriver d)) continue;
                live = d.ActiveVisemeSourceComponent;
                if (live != null) break;
            }

            if (live == null)
            {
#if FACECUE_OVRLIPSYNC
                FaceCueEditorDrawers.ReadOnlyTextRow("Viseme Source (Auto)", "Built in Play mode", FieldTier.Basic);
#else



                DrawMetaIntegrationMissingBox();
#endif
                return;
            }




            EditorGUILayout.ObjectField("Viseme Source (Auto)", live, typeof(Component), true);
        }

#if !FACECUE_OVRLIPSYNC


        IntegrationMode? _metaCheckedMode;
        bool _metaWanted;



        void DrawMetaIntegrationMissingBox()
        {
            FaceCueIntegration meta = FaceCueIntegrationCatalog.ByDefine("FACECUE_OVRLIPSYNC");
            IntegrationMode mode = FaceCueDefineProvider.GetMode(meta);
            if (_metaCheckedMode != mode)
            {
                _metaWanted = FaceCueDefineProvider.IsEnabled(meta);
                _metaCheckedMode = mode;
            }

            if (_metaWanted)
            {


                FaceCueEditorDrawers.InfoBox(
                    "This viseme source needs the Meta OVRLipSync integration, which FaceCue hasn't picked " +
                    "up yet, so this character moves on to the next mode in its Fallback Chain.\n\n" +
                    "Refresh the integrations to use Live Viseme.",
                    MessageType.Warning, FieldTier.Basic);

                FaceCueEditorDrawers.Button(
                    new GUIContent("Refresh Integrations",
                        "Detects the project's integrations again, the same as Tools > FaceCue > Integrations > Refresh."),
                    () =>
                    {
                        _metaCheckedMode = null;

                        EditorApplication.delayCall += FaceCueDefineProvider.Refresh;
                    });
                return;
            }

            FaceCueEditorDrawers.InfoBox(
                mode == IntegrationMode.Off
                    ? "This viseme source needs the Meta OVRLipSync integration, which is set to Force Off " +
                      "under Integrations in the FaceCue Hub, so this character moves on to the next mode in " +
                      "its Fallback Chain.\n\n" +
                      "Set it back to Auto there to use Live Viseme, or choose Baked Phoneme or Live Amplitude."
                    : "This viseme source needs the Meta OVRLipSync integration, which comes with FaceCue but " +
                      "isn't in this project, so this character moves on to the next mode in its Fallback Chain.\n\n" +
                      "Reimport FaceCue to restore it, or choose Baked Phoneme or Live Amplitude.",
                MessageType.Warning, FieldTier.Basic);
        }
#endif

        #endregion

        #region Internal Status

        void DrawInternalStatus()
        {
            bool expanded = GetFold("InternalStatus", false);
            FaceCueEditorDrawers.Section("Internal Status", ref expanded, () =>
            {
                var driver = target as SpeechDriver;
                if (driver == null) return;

                FaceCueEditorDrawers.ReadOnlyTextRow("Mode",    ReadString(_fiModeDisplay, driver),          FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Clip ID", ReadString(_fiActiveClipIdDisplay, driver),  FieldTier.Expert);




                var resolved = driver.CurrentClipDriveMode;
                if (resolved == SpeechDriver.DriveMode.AmplitudeDrive)
                {
                    DrawAmplitudeInternalStatusRows(driver);
                }
                else if (resolved == SpeechDriver.DriveMode.VisemeStreamDrive)
                {
                    DrawVisemeStreamInternalStatusRows(driver);
                }
                else
                {
                    FaceCueEditorDrawers.ReadOnlyTextRow("Viseme",  ReadString(_fiCurrentVisemeDisplay, driver), FieldTier.Expert);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Cue",     driver.CueProgressDisplay,                   FieldTier.Expert);

                    using (new EditorGUI.DisabledScope(true))
                    {
                        FaceCueEditorDrawers.ReadOnlyTextRow("Intensity", "", FieldTier.Expert);
                        FaceCueEditorDrawers.ProgressBar(ReadFloat(_fiCurrentIntensityDisplay, driver));
                    }
                }


                if (Application.isPlaying)
                {
                    FaceCueEditorDrawers.Title("Unused Live Modes", null, () =>
                    {
                        if (DriveOptionVisibility.IsSpeechModeVisible(SpeechDriver.DriveMode.VisemeStreamDrive))
                            FaceCueEditorDrawers.ReadOnlyTextRow("Live Viseme",
                                driver.UnusedLiveModeStatus(SpeechDriver.DriveMode.VisemeStreamDrive), FieldTier.Expert);
                        if (DriveOptionVisibility.IsSpeechModeVisible(SpeechDriver.DriveMode.AmplitudeDrive))
                            FaceCueEditorDrawers.ReadOnlyTextRow("Live Amplitude",
                                driver.UnusedLiveModeStatus(SpeechDriver.DriveMode.AmplitudeDrive), FieldTier.Expert);
                    }, gateOn: FieldTier.Expert);
                }
            }, gateOn: FieldTier.Expert, helpKey: "speechdriver.internal_status");
            SetFold("InternalStatus", expanded);
        }

        void DrawAmplitudeInternalStatusRows(SpeechDriver driver)
        {
            var contrib = driver.AmplitudeContribution;
            if (contrib == null)
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Active", "Not running", FieldTier.Expert);
                return;
            }

            FaceCueEditorDrawers.ReadOnlyTextRow("Active", contrib.IsActive.ToString(), FieldTier.Expert);

            string recipeLabel;
            int recipeIdx = contrib.ActiveRecipeIndex;
            if (recipeIdx == -2) recipeLabel = "Layered (multiple)";
            else if (recipeIdx == -1) recipeLabel = "Silence";
            else
            {
                var rigMap = driver.ResolvedAmplitudeRigMap;
                recipeLabel = (rigMap != null && recipeIdx >= 0 && recipeIdx < rigMap.AmplitudeRecipes.Count)
                    ? rigMap.AmplitudeRecipes[recipeIdx].ResolvedDisplayName
                    : "—";
            }
            FaceCueEditorDrawers.ReadOnlyTextRow("Active Recipe", recipeLabel, FieldTier.Expert);

            using (new EditorGUI.DisabledScope(true))
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Normalized Amplitude", "", FieldTier.Expert);
                FaceCueEditorDrawers.ProgressBar(contrib.NormalizedAmplitude);
            }

            FaceCueEditorDrawers.ReadOnlyTextRow("Active Weight Count",
                contrib.Weights.Count.ToString(), FieldTier.Expert);
        }




        void DrawVisemeStreamInternalStatusRows(SpeechDriver driver)
        {
            var p = driver.VisemeStreamProcessorRef;
            if (p == null)
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Active", "Not running", FieldTier.Expert);
                return;
            }

            FaceCueEditorDrawers.ReadOnlyTextRow("Source Installed", p.HasSourceInstalled.ToString(), FieldTier.DevOnly);
            FaceCueEditorDrawers.ReadOnlyTextRow("Source Active", p.SourceReportsActive.ToString(), FieldTier.DevOnly);

            DrawLabelFeedRows(driver, p);

            FaceCueEditorDrawers.ReadOnlyTextRow("Mapped Visemes", p.MappedVisemeCount.ToString(), FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Rig Tiers", p.CachedTierCount.ToString(), FieldTier.DevOnly);
            FaceCueEditorDrawers.ReadOnlyTextRow("Source Max Weight", p.LastSourceMaxWeight.ToString("F3", CultureInfo.InvariantCulture), FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Active Visemes", p.LastActiveVisemeCount.ToString(), FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Shapes Pushed", p.LastPushedShapeCount.ToString(), FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Dominant Viseme",
                string.IsNullOrEmpty(p.CurrentVisemeDisplay) ? "—" : p.CurrentVisemeDisplay, FieldTier.Expert);

            using (new EditorGUI.DisabledScope(true))
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Loudness Signal", "", FieldTier.Expert);
                FaceCueEditorDrawers.ProgressBar(p.CurrentLoudnessSignal);
            }
        }




        void DrawLabelFeedRows(SpeechDriver driver, VisemeStreamProcessor p)
        {
            if (!p.HasManualFeedCapability)
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Label Feed", "Not used by this source", FieldTier.DevOnly);
                return;
            }

            string pump = driver.LastLabelPumpFrame < Time.frameCount - 1
                ? "Not called"
                : ObjectNames.NicifyVariableName(driver.LastLabelPumpStop.ToString());
            FaceCueEditorDrawers.ReadOnlyTextRow("Label Pump", pump, FieldTier.DevOnly);

            var feed = p.ManualFeedStatus;
            FaceCueEditorDrawers.ReadOnlyTextRow("Feed State",
                ObjectNames.NicifyVariableName(feed.Stop.ToString()), FieldTier.DevOnly);
            FaceCueEditorDrawers.ReadOnlyTextRow("Feed Hops",
                feed.HopsLastAdvance + " this frame, " + feed.HopsTotal + " total", FieldTier.DevOnly);
            FaceCueEditorDrawers.ReadOnlyTextRow("Fed Hop Peak",
                feed.LastHopPeak < 0f ? "—" : feed.LastHopPeak.ToString("F3", CultureInfo.InvariantCulture), FieldTier.DevOnly);
            FaceCueEditorDrawers.ReadOnlyTextRow("Labels By Position",
                p.LastTickUsedTimeAddressedLabels.ToString(), FieldTier.DevOnly);
        }

        static string ReadString(FieldInfo fi, object instance)
            => fi != null ? (string)fi.GetValue(instance) : null;

        static float ReadFloat(FieldInfo fi, object instance)
            => fi != null ? (float)fi.GetValue(instance) : 0f;

        public override bool RequiresConstantRepaint()
        {



            if (!Application.isPlaying) return false;
            var driver = target as SpeechDriver;
            if (driver == null) return false;
            if (!FaceCueEditorDrawers.IsComponentExpanded(driver) || !GetFold("InternalStatus", false)) return false;
            if (driver.IsPlaying) return true;


            if (driver.CurrentClipDriveMode == SpeechDriver.DriveMode.VisemeStreamDrive) return true;
            var amp = driver.AmplitudeContribution;
            return amp != null && amp.IsActive;
        }

        #endregion

        #region Fold state

        bool GetFold(string sectionKey, bool defaultValue)
            => FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), defaultValue);

        void SetFold(string sectionKey, bool expanded)
            => FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), expanded);

        #endregion
    }
}
#endif
