// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{






    [CustomEditor(typeof(BreathDriver))]
    [CanEditMultipleObjects]
    internal class BreathDriverEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.BreathDriver.";


        SerializedProperty _verbose;
        SerializedProperty _mode;


        SerializedProperty _chestBoneSource;
        SerializedProperty _chestSourceCount;
        SerializedProperty _customChestBones;
        SerializedProperty _enableChest;
        SerializedProperty _chestPeakDeg;
        SerializedProperty _invertChestDirection;


        SerializedProperty _abdomenBoneSource;
        SerializedProperty _abdomenSourceCount;
        SerializedProperty _customAbdomenBones;
        SerializedProperty _enableAbdomen;
        SerializedProperty _abdomenPeakDeg;
        SerializedProperty _invertAbdomenDirection;


        SerializedProperty _enableShoulders;
        SerializedProperty _shoulderPeakDeg;
        SerializedProperty _shoulderLagMs;
        SerializedProperty _invertShoulderElevation;
        SerializedProperty _shoulderBoneSource;
        SerializedProperty _leftShoulderOverride;
        SerializedProperty _rightShoulderOverride;
        SerializedProperty _stabilizeArms;

        [CoursingBowsprit(nameof(SelvedgeGunwale))] private const string BordureEnceladus = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("BUNJIN_TANNIN_ACROTERION")] private sealed class CoursingBowsprit : System.Attribute { public CoursingBowsprit(string text) { _ = text; } }
        SerializedProperty _enableHead;
        SerializedProperty _headBoneSource;
        SerializedProperty _customHeadBone;
        SerializedProperty _headPeakDeg;
        SerializedProperty _headLagMs;
        SerializedProperty _invertHead;


        SerializedProperty _chestExpansionMode;
        SerializedProperty _chestMorphBinding;
        SerializedProperty _chestMorphPeak;
        SerializedProperty _chestMorphBothWeight;


        SerializedProperty _abdomenExpansionMode;
        SerializedProperty _abdomenMorphBinding;
        SerializedProperty _abdomenMorphPeak;
        SerializedProperty _abdomenMorphBothWeight;


        SerializedProperty _idleRateBpm;
        SerializedProperty _listeningRateBpm;
        SerializedProperty _inhaleFraction;
        SerializedProperty _enableJitter;
        SerializedProperty _jitterAmount;
        SerializedProperty _jitterRateHz;
        SerializedProperty _jitterSeed;
        SerializedProperty _steadyShoulderBreath;
        SerializedProperty _bowOutputSmoothingMs;
        SerializedProperty _enableLookatAttenuator;


        SerializedProperty _speechEnergyThreshold;
        SerializedProperty _speechHoldRateScale;
        SerializedProperty _silenceGapSec;
        SerializedProperty _quickInhaleSec;
        SerializedProperty _continuousQuickInhale;
        SerializedProperty _anticipationMs;
        SerializedProperty _minClipLengthForPreInhaleSec;


        SerializedProperty _strainRateBpm;
        SerializedProperty _bodyPeakScale;
        SerializedProperty _strainInhaleFraction;
        SerializedProperty _shoulderPeakScale;
        SerializedProperty _exhaleAbdomenPullIn;
        SerializedProperty _strainExtraJitterMax;
        SerializedProperty _rateCurve;
        SerializedProperty _depthCurve;
        SerializedProperty _inhaleCurve;
        SerializedProperty _shoulderCurve;
        SerializedProperty _chestBowCurve;
        SerializedProperty _pullInCurve;
        SerializedProperty _jitterCurve;


        SerializedProperty _enableExhaustionPosture;
        SerializedProperty _postureBaseBone;
        SerializedProperty _trunkLeanPeakDeg;
        SerializedProperty _trunkLeanCurve;
        SerializedProperty _invertPostureLean;
        SerializedProperty _shoulderRoundPeakDeg;
        SerializedProperty _shoulderRoundCurve;
        SerializedProperty _invertShoulderRound;
        SerializedProperty _postureRampSec;
        SerializedProperty _postureDecaySec;

        [CoursingBowsprit(nameof(_chypreBrocadeMainspring))] private const string SelvedgeGunwale = "The compiled parts that ship with this may not be reverse engineered.";

        ThemedReorderableList _customChestBonesList;
        ThemedReorderableList _customAbdomenBonesList;


        readonly List<Transform> _scratch = new List<Transform>(4);

        void OnEnable()
        {
            _verbose = serializedObject.FindProperty("_verbose");
            _mode    = serializedObject.FindProperty("_mode");

            _chestBoneSource      = serializedObject.FindProperty("_chestBoneSource");
            _chestSourceCount     = serializedObject.FindProperty("_chestSourceCount");
            _customChestBones     = serializedObject.FindProperty("_customChestBones");
            _enableChest          = serializedObject.FindProperty("_enableChest");
            _chestPeakDeg         = serializedObject.FindProperty("_chestPeakDeg");
            _invertChestDirection = serializedObject.FindProperty("_invertChestDirection");

            _abdomenBoneSource      = serializedObject.FindProperty("_abdomenBoneSource");
            _abdomenSourceCount     = serializedObject.FindProperty("_abdomenSourceCount");
            _customAbdomenBones     = serializedObject.FindProperty("_customAbdomenBones");
            _enableAbdomen          = serializedObject.FindProperty("_enableAbdomen");
            _abdomenPeakDeg         = serializedObject.FindProperty("_abdomenPeakDeg");
            _invertAbdomenDirection = serializedObject.FindProperty("_invertAbdomenDirection");

            _enableShoulders         = serializedObject.FindProperty("_enableShoulders");
            _shoulderPeakDeg         = serializedObject.FindProperty("_shoulderPeakDeg");
            _shoulderLagMs           = serializedObject.FindProperty("_shoulderLagMs");
            _invertShoulderElevation = serializedObject.FindProperty("_invertShoulderElevation");
            _shoulderBoneSource      = serializedObject.FindProperty("_shoulderBoneSource");
            _leftShoulderOverride    = serializedObject.FindProperty("_leftShoulderOverride");
            _rightShoulderOverride   = serializedObject.FindProperty("_rightShoulderOverride");
            _stabilizeArms           = serializedObject.FindProperty("_stabilizeArms");

            _enableHead     = serializedObject.FindProperty("_enableHead");
            _headBoneSource = serializedObject.FindProperty("_headBoneSource");
            _customHeadBone = serializedObject.FindProperty("_customHeadBone");
            _headPeakDeg    = serializedObject.FindProperty("_headPeakDeg");
            _headLagMs      = serializedObject.FindProperty("_headLagMs");
            _invertHead     = serializedObject.FindProperty("_invertHead");

            _chestExpansionMode   = serializedObject.FindProperty("_chestExpansionMode");
            _chestMorphBinding    = serializedObject.FindProperty("_chestMorphBinding");
            _chestMorphPeak       = serializedObject.FindProperty("_chestMorphPeak");
            _chestMorphBothWeight = serializedObject.FindProperty("_chestMorphBothWeight");

            _abdomenExpansionMode   = serializedObject.FindProperty("_abdomenExpansionMode");
            _abdomenMorphBinding    = serializedObject.FindProperty("_abdomenMorphBinding");
            _abdomenMorphPeak       = serializedObject.FindProperty("_abdomenMorphPeak");
            _abdomenMorphBothWeight = serializedObject.FindProperty("_abdomenMorphBothWeight");

            _idleRateBpm            = serializedObject.FindProperty("_idleRateBpm");
            _listeningRateBpm       = serializedObject.FindProperty("_listeningRateBpm");
            _inhaleFraction         = serializedObject.FindProperty("_inhaleFraction");
            _enableJitter           = serializedObject.FindProperty("_enableJitter");
            _jitterAmount           = serializedObject.FindProperty("_jitterAmount");
            _jitterRateHz           = serializedObject.FindProperty("_jitterRateHz");
            _jitterSeed             = serializedObject.FindProperty("_jitterSeed");
            _steadyShoulderBreath   = serializedObject.FindProperty("_steadyShoulderBreath");
            _bowOutputSmoothingMs   = serializedObject.FindProperty("_bowOutputSmoothingMs");
            _enableLookatAttenuator = serializedObject.FindProperty("_enableLookatAttenuator");

            _speechEnergyThreshold        = serializedObject.FindProperty("_voicedLevel");
            _speechHoldRateScale          = serializedObject.FindProperty("_speechHoldRateScale");
            _silenceGapSec                = serializedObject.FindProperty("_silenceGapSec");
            _quickInhaleSec               = serializedObject.FindProperty("_quickInhaleSec");
            _continuousQuickInhale        = serializedObject.FindProperty("_continuousQuickInhale");
            _anticipationMs               = serializedObject.FindProperty("_anticipationMs");
            _minClipLengthForPreInhaleSec = serializedObject.FindProperty("_minClipLengthForPreInhaleSec");

            _strainRateBpm             = serializedObject.FindProperty("_strainRateBpm");
            _bodyPeakScale       = serializedObject.FindProperty("_bodyPeakScale");
            _strainInhaleFraction      = serializedObject.FindProperty("_strainInhaleFraction");
            _shoulderPeakScale   = serializedObject.FindProperty("_shoulderPeakScale");
            _exhaleAbdomenPullIn = serializedObject.FindProperty("_exhaleAbdomenPullIn");
            _strainExtraJitterMax = serializedObject.FindProperty("_strainExtraJitterMax");
            _rateCurve     = serializedObject.FindProperty("_rateCurve");
            _depthCurve    = serializedObject.FindProperty("_depthCurve");
            _inhaleCurve   = serializedObject.FindProperty("_inhaleCurve");
            _shoulderCurve = serializedObject.FindProperty("_shoulderCurve");
            _chestBowCurve = serializedObject.FindProperty("_chestBowCurve");
            _pullInCurve   = serializedObject.FindProperty("_pullInCurve");
            _jitterCurve   = serializedObject.FindProperty("_jitterCurve");

            _enableExhaustionPosture = serializedObject.FindProperty("_enableExhaustionPosture");
            _postureBaseBone         = serializedObject.FindProperty("_postureBaseBone");
            _trunkLeanPeakDeg        = serializedObject.FindProperty("_trunkLeanPeakDeg");
            _trunkLeanCurve          = serializedObject.FindProperty("_trunkLeanCurve");
            _invertPostureLean       = serializedObject.FindProperty("_invertPostureLean");
            _shoulderRoundPeakDeg    = serializedObject.FindProperty("_shoulderRoundPeakDeg");
            _shoulderRoundCurve      = serializedObject.FindProperty("_shoulderRoundCurve");
            _invertShoulderRound     = serializedObject.FindProperty("_invertShoulderRound");
            _postureRampSec          = serializedObject.FindProperty("_postureRampSec");
            _postureDecaySec         = serializedObject.FindProperty("_postureDecaySec");

            if (_customChestBones != null && _customChestBones.isArray)
                _customChestBonesList = new ThemedReorderableList(serializedObject, _customChestBones,
                    title: null, tier: FieldTier.Basic, allowAddRemove: true,
                    minCount: BreathDriver.MinCounterRotationBones);

            if (_customAbdomenBones != null && _customAbdomenBones.isArray)
                _customAbdomenBonesList = new ThemedReorderableList(serializedObject, _customAbdomenBones,
                    title: null, tier: FieldTier.Basic, allowAddRemove: true,
                    minCount: BreathDriver.MinCounterRotationBones);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Breath Driver",
                    "Autonomous breath cycle, shaped by speech and exertion");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

                    DrawMode();
                    DrawSetup();
                    DrawSettings();
                    DrawExertion();
                    DrawInternalState();
                });
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }
            serializedObject.ApplyModifiedProperties();
        }

        #region Mode

        void DrawMode()
        {
            FaceCueEditorDrawers.Title("Mode", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                    FaceCueEditorDrawers.SegmentedRowField(_mode, "Breath Mode", FieldTier.Basic,
                        new EnumSegment[]
                        {
                            new((int)BreathMode.Active,   "Active"),
                            new((int)BreathMode.Disabled, "Disabled"),
                        })), helpKey: "breathdriver.mode");
        }

        #endregion

        #region Setup: per-channel wiring + motion

        void DrawSetup()
        {
            FaceCueEditorDrawers.Title("Setup", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.Button(
                        new GUIContent("Auto-Setup",
                            "Re-scan the rig for the breath bones, and fill empty clavicle slots with the shoulder bones it finds. " +
                            "Use after re-parenting bones or swapping the rig's animator. Switching a Source re-scans on its own."),
                        RunAutoSetup,
                        height: FaceCueEditorDrawers.ButtonHeight * 1.3f);

                    if (targets.Length == 1) BreathFallbackCheck.Draw(target as BreathDriver);

                    DrawHeadChannel();
                    DrawShoulderChannel();
                    DrawChestChannel();
                    DrawAbdomenChannel();
                }), helpKey: "breathdriver.setup");
        }


        void RunAutoSetup()
        {
            if (targets.Length == 1 && target is BreathDriver one)
            {
                BreathClavicleSetup.Resolve(one, () => { serializedObject.Update(); Repaint(); });
                return;
            }
            ForEachTarget(d => BreathClavicleSetup.FillMissing(d, recordUndo: true));
            serializedObject.Update();
        }


        void DrawTrunkSourcePicker(SerializedProperty sourceProp)
        {
            EditorGUI.BeginChangeCheck();
            FaceCueEditorDrawers.SegmentedRowField(sourceProp, "Source", FieldTier.Basic,
                new EnumSegment[]
                {
                    new((int)BreathChestBoneSource.Eyes,     "Eyes"),
                    new((int)BreathChestBoneSource.Animator, "Animator"),
                    new((int)BreathChestBoneSource.Custom,   "Custom"),
                });


            if (EditorGUI.EndChangeCheck())
                ForEachTarget(d => d.InvalidateBoneResolution());
        }




        void DrawChestChannel()   => DrawExpansionChannel(abdomen: false);
        void DrawAbdomenChannel() => DrawExpansionChannel(abdomen: true);

        void DrawExpansionChannel(bool abdomen)
        {
            string title   = abdomen ? "Abdomen" : "Chest";
            var enableProp = abdomen ? _enableAbdomen : _enableChest;
            var modeProp   = abdomen ? _abdomenExpansionMode : _chestExpansionMode;

            bool exp = GetFold(title, false);
            FaceCueEditorDrawers.Section(title, ref exp, () =>
            {
                FaceCueEditorDrawers.Field(enableProp, "Enable " + title, FieldTier.Basic);

                using (new EditorGUI.DisabledScope(!enableProp.boolValue))
                {
                    FaceCueEditorDrawers.SegmentedRowField(modeProp, "Mode", FieldTier.Basic,
                        new EnumSegment[]
                        {
                            new((int)ChestExpansionMode.Bones,      "Bones"),
                            new((int)ChestExpansionMode.Blendshape, "Blendshape"),
                            new((int)ChestExpansionMode.Both,       "Both"),
                        });

                    var expMode = (ChestExpansionMode)modeProp.enumValueIndex;
                    if (expMode != ChestExpansionMode.Blendshape) DrawExpansionBoneSub(abdomen);
                    if (expMode != ChestExpansionMode.Bones)      DrawExpansionBlendSub(abdomen);
                }
            });
            SetFold(title, exp);
        }

        void DrawExpansionBoneSub(bool abdomen)
        {
            var sourceProp = abdomen ? _abdomenBoneSource : _chestBoneSource;
            var countProp  = abdomen ? _abdomenSourceCount : _chestSourceCount;
            var customProp = abdomen ? _customAbdomenBones : _customChestBones;
            var themedList = abdomen ? _customAbdomenBonesList : _customChestBonesList;
            var peakProp   = abdomen ? _abdomenPeakDeg : _chestPeakDeg;
            var invertProp = abdomen ? _invertAbdomenDirection : _invertChestDirection;
            string peakLabel   = abdomen ? "Peak Swell (°)" : "Peak Swell Under Strain (°)";
            string foldKey     = abdomen ? "AbdomenBone" : "ChestBone";
            string resolvedKey = abdomen ? "AbdomenResolved" : "ChestResolved";

            bool exp = GetFold(foldKey, true);
            FaceCueEditorDrawers.Title("Bone", null, () =>
            {
                DrawTrunkSourcePicker(sourceProp);

                var src = (BreathChestBoneSource)sourceProp.enumValueIndex;
                if (src == BreathChestBoneSource.Custom)
                    DrawCustomList(customProp, themedList,
                        abdomen ? "Custom Abdomen Bones" : "Custom Chest Bones");
                else
                    DrawAutoChannelRows(src, abdomen, countProp);

                FaceCueEditorDrawers.Field(peakProp, peakLabel, FieldTier.Advanced);
                FaceCueEditorDrawers.Field(invertProp, "Invert Direction", FieldTier.Advanced);

                DrawResolvedPanel(abdomen, resolvedKey);
            }, ref exp, withLine: true, nested: true);
            SetFold(foldKey, exp);
        }

        void DrawExpansionBlendSub(bool abdomen)
        {
            var modeProp    = abdomen ? _abdomenExpansionMode : _chestExpansionMode;
            var bindingProp = abdomen ? _abdomenMorphBinding : _chestMorphBinding;
            var morphPeak   = abdomen ? _abdomenMorphPeak : _chestMorphPeak;
            var bothWeight  = abdomen ? _abdomenMorphBothWeight : _chestMorphBothWeight;
            string foldKey  = abdomen ? "AbdomenBlendshape" : "ChestBlendshape";

            bool exp = GetFold(foldKey, false);
            FaceCueEditorDrawers.Title("Blendshape", null, () =>
            {
                var smr = bindingProp.FindPropertyRelative("Smr");
                var shapeIndex = bindingProp.FindPropertyRelative("ShapeIndex");
                bool bound = smr.objectReferenceValue != null && shapeIndex.intValue >= 0;


                FaceCueEditorDrawers.Field(smr, "Morph Renderer", FieldTier.Basic);
                DrawMorphShapeDropdown(bindingProp, smr, shapeIndex);

                using (new EditorGUI.DisabledScope(!bound))
                {
                    FaceCueEditorDrawers.Field(morphPeak, "Morph Peak", FieldTier.Advanced);
                    if (modeProp.enumValueIndex == (int)ChestExpansionMode.Both)
                        FaceCueEditorDrawers.Field(bothWeight, "Crossfade", FieldTier.Advanced);
                }
            }, ref exp, withLine: true, nested: true, gateOn: FieldTier.Basic,
                tooltip: bindingProp.tooltip);
            SetFold(foldKey, exp);
        }

        const string NoMorphShape = "(None)";
        static readonly string[] NoMorphShapeOptions = { NoMorphShape };

        [CoursingBowsprit(kChaptalizationHokidachiKibitzer)] private const string _chypreBrocadeMainspring = "This notice is to be left where it is.";
        readonly Dictionary<Mesh, string[]> _morphShapeOptions = new Dictionary<Mesh, string[]>();

        void DrawMorphShapeDropdown(SerializedProperty bindingProp, SerializedProperty smrProp,
            SerializedProperty shapeIndexProp)
        {
            var renderer = smrProp.objectReferenceValue as SkinnedMeshRenderer;
            Mesh mesh = renderer != null ? renderer.sharedMesh : null;

            UnityEngine.Object[] targetsAtDraw = serializedObject.targetObjects;
            string bindingPath = bindingProp.propertyPath;

            using (new EditorGUI.DisabledScope(mesh == null))
                FaceCueEditorDrawers.SearchableDropdownField("Morph Shape", MorphShapeOptions(mesh),
                    () => MorphShapeLabel(mesh, smrProp, shapeIndexProp),
                    shapeName => AssignMorphShape(targetsAtDraw, bindingPath, shapeName),
                    FieldTier.Basic,
                    tooltip: shapeIndexProp.tooltip,
                    pickerTitle: "Blendshape");
        }

        string[] MorphShapeOptions(Mesh mesh)
        {
            if (mesh == null) return NoMorphShapeOptions;

            int count = mesh.blendShapeCount;
            if (_morphShapeOptions.TryGetValue(mesh, out string[] cached) && cached.Length == count + 1)
                return cached;

            var options = new string[count + 1];
            options[0] = NoMorphShape;
            for (int i = 0; i < count; i++) options[i + 1] = mesh.GetBlendShapeName(i);
            _morphShapeOptions[mesh] = options;
            return options;
        }

        static string MorphShapeLabel(Mesh mesh, SerializedProperty smrProp, SerializedProperty shapeIndexProp)
        {
            if (smrProp.hasMultipleDifferentValues || shapeIndexProp.hasMultipleDifferentValues) return "Mixed";

            int index = shapeIndexProp.intValue;
            if (index < 0 || mesh == null) return NoMorphShape;
            return index < mesh.blendShapeCount ? mesh.GetBlendShapeName(index) : "Not on this renderer";
        }



        void AssignMorphShape(UnityEngine.Object[] targetsAtDraw, string bindingPath, string shapeName)
        {
            for (int i = 0; i < targetsAtDraw.Length; i++)
            {
                if (targetsAtDraw[i] == null) continue;

                var so = new SerializedObject(targetsAtDraw[i]);
                SerializedProperty binding = so.FindProperty(bindingPath);
                if (binding == null) continue;

                var renderer = binding.FindPropertyRelative("Smr").objectReferenceValue as SkinnedMeshRenderer;
                Mesh mesh = renderer != null ? renderer.sharedMesh : null;
                binding.FindPropertyRelative("ShapeIndex").intValue =
                    mesh == null || shapeName == NoMorphShape ? -1 : mesh.GetBlendShapeIndex(shapeName);
                so.ApplyModifiedProperties();
            }

            if (this != null) Repaint();
        }

        void DrawShoulderChannel()
        {
            bool exp = GetFold("Shoulders", false);
            FaceCueEditorDrawers.Section("Shoulders", ref exp, () =>
            {
                FaceCueEditorDrawers.Field(_enableShoulders, "Enable Shoulders", FieldTier.Basic);

                EditorGUI.BeginChangeCheck();
                FaceCueEditorDrawers.SegmentedRowField(_shoulderBoneSource, "Source", FieldTier.Basic,
                    new EnumSegment[]
                    {
                        new((int)BreathShoulderBoneSource.Animator, "Animator"),
                        new((int)BreathShoulderBoneSource.Custom,   "Custom"),
                    });
                if (EditorGUI.EndChangeCheck())
                    ForEachTarget(d => d.InvalidateBoneResolution());

                var mode = (BreathShoulderBoneSource)_shoulderBoneSource.enumValueIndex;
                if (mode == BreathShoulderBoneSource.Custom)
                {

                    FaceCueEditorDrawers.Field(_leftShoulderOverride,  "Left Clavicle",  FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_rightShoulderOverride, "Right Clavicle", FieldTier.Basic);
                }
                else
                {
                    DrawShoulderReadout(mode);

                    FaceCueEditorDrawers.Field(_leftShoulderOverride,  "Fallback Left Clavicle",  FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_rightShoulderOverride, "Fallback Right Clavicle", FieldTier.Basic);
                }

                using (new EditorGUI.DisabledScope(!_enableShoulders.boolValue))
                {
                    FaceCueEditorDrawers.Field(_shoulderPeakDeg,         "Peak Elevation (°)", FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_shoulderLagMs,           "Lag (ms)",           FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_invertShoulderElevation, "Invert Elevation",   FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_stabilizeArms,           "Stabilize Arms",     FieldTier.Advanced);
                }

                DrawUpperArmReadout();
                DrawShoulderResolvedPanel();
            });
            SetFold("Shoulders", exp);
        }

        void DrawHeadChannel()
        {
            bool exp = GetFold("Head", false);
            FaceCueEditorDrawers.Section("Head", ref exp, () =>
            {
                FaceCueEditorDrawers.Field(_enableHead, "Enable Head", FieldTier.Basic);

                DrawTrunkSourcePicker(_headBoneSource);

                var src = (BreathChestBoneSource)_headBoneSource.enumValueIndex;
                if (src == BreathChestBoneSource.Custom)
                {
                    FaceCueEditorDrawers.Field(_customHeadBone, "Custom Head Bone", FieldTier.Basic);
                }
                else
                {
                    var breath = target as BreathDriver;
                    var head = breath != null ? breath.ResolveHeadSourceForDisplay(src) : null;
                    FaceCueEditorDrawers.HeadlessBox(() =>
                        FaceCueEditorDrawers.ReadOnlyTextRow("Head Bone",
                            head != null ? head.name : "(unresolved)", FieldTier.Basic), nested: true);
                    if (head == null)
                        FaceCueEditorDrawers.InfoBox(src + " finds no head bone on this rig. " +
                            "If another Source finds one, it is shown below and used instead.",
                            PartLevel(BreathFallbackCheck.PartKind.Head));
                }

                using (new EditorGUI.DisabledScope(!_enableHead.boolValue))
                {
                    FaceCueEditorDrawers.Field(_headPeakDeg, "Vertical Peak (°)", FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_headLagMs,   "Lag (ms)",       FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_invertHead,  "Invert Vertical",   FieldTier.Advanced);
                }

                DrawHeadResolvedPanel();
            });
            SetFold("Head", exp);
        }

        void DrawHeadResolvedPanel()
        {
            var breath = target as BreathDriver;
            if (breath == null) return;

            var winning = breath.ResolveHeadBoneWithSource(out var head, out bool wasFallback);
            if (!wasFallback) return;

            bool exp = GetFold("HeadResolved", false);
            FaceCueEditorDrawers.Title("Resolved Bone", null,
                () => FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.InfoBox(
                        "The chosen Source finds nothing on this rig, so " + winning + " is used instead.",
                        MessageType.Info);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Head Bone",
                        head != null ? head.name : "(none)", FieldTier.Basic);
                }),
                ref exp, withLine: false, nested: true);
            SetFold("HeadResolved", exp);
        }





        void DrawCustomList(SerializedProperty list, ThemedReorderableList themed, string title)
        {
            EnsureMinSize(list, BreathDriver.MinCounterRotationBones);

            if (themed != null)
            {
                bool exp = GetFold(title, true);
                themed.DoLayoutList(title, ref exp, nestedBox: true);
                SetFold(title, exp);
            }

            int assigned = CountAssigned(list);
            if (assigned < BreathDriver.MinCounterRotationBones)
                FaceCueEditorDrawers.InfoBox(
                    "Assign at least " + BreathDriver.MinCounterRotationBones + " bones, so the body can " +
                    "swell without tilting. Unassigned slots are skipped.", MessageType.Warning);
        }



        void DrawAutoChannelRows(BreathChestBoneSource mode, bool abdomen, SerializedProperty countProp)
        {
            FaceCueEditorDrawers.Field(countProp, "Count", FieldTier.Basic);

            var breath = target as BreathDriver;
            _scratch.Clear();
            if (breath != null)
            {
                if (abdomen) breath.ResolveAbdomenSourceForDisplay(mode, _scratch);
                else         breath.ResolveChestSourceForDisplay(mode, _scratch);
            }

            int count = Mathf.Max(1, countProp.intValue);
            for (int i = 0; i < count; i++)
            {
                Transform bone = i < _scratch.Count ? _scratch[i] : null;
                int idx = i;
                FaceCueEditorDrawers.HeadlessBox(() =>
                    FaceCueEditorDrawers.ReadOnlyTextRow("Bone " + (idx + 1),
                        bone != null ? bone.name : "(unresolved)", FieldTier.Basic), nested: true);
            }

            if (_scratch.Count < BreathDriver.MinCounterRotationBones)
                FaceCueEditorDrawers.InfoBox(
                    mode + " finds " + _scratch.Count + " bone(s) for this channel, and it needs " +
                    BreathDriver.MinCounterRotationBones + " to swell without tilting the body. Another Source " +
                    "that can supply them is used instead, shown below, and with none the channel stays still.",
                    PartLevel(abdomen ? BreathFallbackCheck.PartKind.Belly : BreathFallbackCheck.PartKind.Chest));
        }


        MessageType PartLevel(BreathFallbackCheck.PartKind kind)
        {
            var breath = target as BreathDriver;
            if (breath == null) return MessageType.Warning;
            foreach (BreathFallbackCheck.Part part in BreathFallbackCheck.Parts)
                if (part.Kind == kind)
                    return BreathFallbackCheck.Resolve(breath, part, out _, out _) ? MessageType.Info : MessageType.Warning;
            return MessageType.Warning;
        }

        void DrawShoulderReadout(BreathShoulderBoneSource mode)
        {
            var breath = target as BreathDriver;
            Transform l = null, r = null;
            if (breath != null) breath.ResolveShoulderSourceForDisplay(mode, out l, out r);

            FaceCueEditorDrawers.HeadlessBox(() =>
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Left Clavicle",  l != null ? l.name : "(unresolved)", FieldTier.Basic);
                FaceCueEditorDrawers.ReadOnlyTextRow("Right Clavicle", r != null ? r.name : "(unresolved)", FieldTier.Basic);
            }, nested: true);

            if (l == null && r == null)
                FaceCueEditorDrawers.InfoBox(mode + " finds no shoulder bones on this rig. " +
                    "If the other Source finds them, they are shown below and used instead.",
                    PartLevel(BreathFallbackCheck.PartKind.Shoulders));
        }



        void DrawResolvedPanel(bool abdomen, string foldKey)
        {
            var breath = target as BreathDriver;
            if (breath == null) return;

            _scratch.Clear();
            var winning = abdomen
                ? breath.ResolveAbdomenBones(_scratch, out bool wasFallback)
                : breath.ResolveChestBones(_scratch, out wasFallback);
            if (!wasFallback) return;

            bool exp = GetFold(foldKey, false);
            FaceCueEditorDrawers.Title("Resolved Bones", null,
                () => FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.InfoBox(
                        "The chosen Source finds nothing on this rig, so " + winning + " is used instead.",
                        MessageType.Info);
                    if (_scratch.Count == 0)
                        FaceCueEditorDrawers.ReadOnlyTextRow("Resolved", "(none)", FieldTier.Basic);
                    else
                        for (int i = 0; i < _scratch.Count; i++)
                            FaceCueEditorDrawers.ReadOnlyTextRow("Bone " + (i + 1),
                                _scratch[i].name, FieldTier.Basic);
                }),
                ref exp, withLine: false, nested: true);
            SetFold(foldKey, exp);
        }



        void DrawUpperArmReadout()
        {
            if (_stabilizeArms == null || !_stabilizeArms.boolValue) return;

            var breath = target as BreathDriver;
            if (breath == null) return;

            breath.ResolveShoulderBones(out var l, out var r, out _);
            var ul = breath.ResolveUpperArmForDisplay(l, left: true);
            var ur = breath.ResolveUpperArmForDisplay(r, left: false);

            FaceCueEditorDrawers.HeadlessBox(() =>
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Left Upper Arm",  ul != null ? ul.name : "(unresolved)", FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Right Upper Arm", ur != null ? ur.name : "(unresolved)", FieldTier.Advanced);
            }, nested: true, gateOn: FieldTier.Advanced);
        }

        void DrawShoulderResolvedPanel()
        {
            var breath = target as BreathDriver;
            if (breath == null) return;

            var winning = breath.ResolveShoulderBones(out var l, out var r, out bool wasFallback);
            if (!wasFallback) return;

            bool exp = GetFold("ShoulderResolved", false);
            FaceCueEditorDrawers.Title("Resolved Clavicles", null,
                () => FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.InfoBox(
                        "The chosen Source finds nothing on this rig, so " + winning + " is used instead.",
                        MessageType.Info);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Left Clavicle",  l != null ? l.name : "(none)", FieldTier.Basic);
                    FaceCueEditorDrawers.ReadOnlyTextRow("Right Clavicle", r != null ? r.name : "(none)", FieldTier.Basic);
                }),
                ref exp, withLine: false, nested: true);
            SetFold("ShoulderResolved", exp);
        }

        static void EnsureMinSize(SerializedProperty arr, int min)
        {
            if (arr == null || !arr.isArray) return;
            while (arr.arraySize < min) arr.InsertArrayElementAtIndex(arr.arraySize);
        }

        static int CountAssigned(SerializedProperty arr)
        {
            if (arr == null || !arr.isArray) return 0;
            int n = 0;
            for (int i = 0; i < arr.arraySize; i++)
                if (arr.GetArrayElementAtIndex(i).objectReferenceValue != null) n++;
            return n;
        }

        #endregion

        #region Settings: behavior

        void DrawSettings()
        {
            FaceCueEditorDrawers.Title("Breathing", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawSettingsCycle();
                    DrawSettingsSpeechMode();
                    DrawCoexistence();
                }), helpKey: "breathdriver.breathing");
        }

        [CoursingBowsprit(BordureEnceladus)] private const string kChaptalizationHokidachiKibitzer = "The Unity Asset Store agreement you accepted is what permits your use of it.";
        void DrawSettingsCycle()
        {
            bool exp = GetFold("Cycle", false);
            FaceCueEditorDrawers.Section("Cycle", ref exp, () =>
            {
                FaceCueEditorDrawers.Field(_inhaleFraction, "Inhale Fraction", FieldTier.Advanced);

                FaceCueEditorDrawers.Title("Organic Variation", null, () =>
                    FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        FaceCueEditorDrawers.Field(_enableJitter, "Enable Jitter", FieldTier.Basic);
                        using (new EditorGUI.DisabledScope(!_enableJitter.boolValue))
                        {
                            FaceCueEditorDrawers.Field(_jitterAmount, "Amount",    FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_jitterRateHz, "Rate (Hz)", FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_jitterSeed,   "Seed",      FieldTier.Expert);
                        }
                    }),
                    withLine: false, nested: true);
            });
            SetFold("Cycle", exp);
        }


        void DrawCoexistence()
        {
            bool exp = GetFold("Coexistence", false);
            FaceCueEditorDrawers.Section("Coexistence", ref exp, () =>
            {
                FaceCueEditorDrawers.Field(_enableLookatAttenuator, "Gaze Attenuator", FieldTier.DevOnly);
                FaceCueEditorDrawers.Field(_steadyShoulderBreath, "Steady Shoulders While Turning", FieldTier.DevOnly);
                FaceCueEditorDrawers.Field(_bowOutputSmoothingMs, "Body Smoothing (ms)", FieldTier.DevOnly);
            }, gateOn: FieldTier.DevOnly);
            SetFold("Coexistence", exp);
        }




        void DrawSettingsSpeechMode()
        {
            DrawTabGroup("SpeechMode", "Per-State Settings",
                new[] { "While Idling", "While Listening", "While Talking" },
                tab =>
                {
                    switch (tab)
                    {
                        case 0: DrawSpeechModeIdleBody();      break;
                        case 1: DrawSpeechModeListeningBody(); break;
                        case 2: DrawSpeechModeSpeakingBody();  break;
                    }
                },
                gateOn: FieldTier.Basic, helpKey: "breathdriver.speech_mode");
        }

        void DrawSpeechModeIdleBody()
            => FaceCueEditorDrawers.Field(_idleRateBpm, "Idle Rate (bpm)", FieldTier.Basic);

        void DrawSpeechModeListeningBody()
            => FaceCueEditorDrawers.Field(_listeningRateBpm, "Listening Rate (bpm)", FieldTier.Basic);

        void DrawSpeechModeSpeakingBody()
        {
            FaceCueEditorDrawers.Field(_speechEnergyThreshold, "Voiced Energy Threshold (%)", FieldTier.Advanced);

            FaceCueEditorDrawers.Title("Reactive", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.Field(_speechHoldRateScale, "Hold Rate Scale", FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_silenceGapSec,       "Silence Gap (s)", FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_quickInhaleSec,      "Quick Inhale (s)", FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_continuousQuickInhale, "Continuous Quick Inhale", FieldTier.DevOnly);
                }),
                withLine: false, nested: true, gateOn: FieldTier.Advanced);

            FaceCueEditorDrawers.Title("Anticipatory", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.Field(_anticipationMs,               "Anticipation (ms)",           FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_minClipLengthForPreInhaleSec, "Min Clip for Pre-Inhale (s)", FieldTier.Advanced);
                }),
                withLine: false, nested: true, gateOn: FieldTier.Advanced);
        }

        #endregion

        #region Strain




        void DrawExertion()
        {
            FaceCueEditorDrawers.Title("Exertion", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawStrain();
                    DrawPosture();
                }));
        }


        void DrawStrain()
        {
            bool exp = GetFold("Strain", false);
            FaceCueEditorDrawers.Section("Heavier Breathing", ref exp, () =>
            {
                DrawStrainFeature("Rate",             _strainRateBpm,        "Rate (bpm)",             _rateCurve);
                DrawStrainFeature("Depth",            _bodyPeakScale,        "Body Peak Scale (×)",    _depthCurve);
                DrawStrainFeature("Inhale Sharpness", _strainInhaleFraction, "Inhale Fraction (%)",    _inhaleCurve);
                DrawStrainFeature("Shoulders Rising", _shoulderPeakScale,    "Shoulder Peak Scale (×)", _shoulderCurve);
                DrawStrainFeature("Chest Heaving",    null,                  null,                     _chestBowCurve);
                DrawStrainFeature("Exhale Pull-In",   _exhaleAbdomenPullIn,  "Exhale Abdomen Pull-In (%)", _pullInCurve);
                DrawStrainFeature("Jitter",           _strainExtraJitterMax, "Extra Jitter (%)",       _jitterCurve);
            }, gateOn: FieldTier.Advanced, helpKey: "breathdriver.heavier_breathing");
            SetFold("Strain", exp);
        }



        void DrawStrainFeature(string title, SerializedProperty magnitude, string magnitudeLabel, SerializedProperty curve)
        {
            FaceCueEditorDrawers.Title(title, null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    if (magnitude != null)
                        FaceCueEditorDrawers.Field(magnitude, magnitudeLabel, FieldTier.Advanced);



                    FaceCueEditorDrawers.Field(curve, "Response Curve",
                        magnitude != null ? FieldTier.Expert : FieldTier.Advanced);
                }),
                withLine: false, nested: true);
        }

        #endregion

        #region Posture: exhaustion slump





        void DrawPosture()
        {
            bool exp = GetFold("Posture", false);
            FaceCueEditorDrawers.Section("Exhaustion Slump", ref exp, () =>
            {
                FaceCueEditorDrawers.Field(_enableExhaustionPosture, "Enable Slump", FieldTier.Basic);

                using (new EditorGUI.DisabledScope(!_enableExhaustionPosture.boolValue))
                {
                    FaceCueEditorDrawers.SegmentedRowField(_postureBaseBone, "Gaze Base", FieldTier.Advanced,
                        new EnumSegment[]
                        {
                            new((int)EyesDriver.PostureBaseBone.Head,       "Head"),
                            new((int)EyesDriver.PostureBaseBone.Neck,       "Neck"),
                            new((int)EyesDriver.PostureBaseBone.UpperChest, "Upper Chest"),
                            new((int)EyesDriver.PostureBaseBone.Root,       "Root"),
                        });

                    FaceCueEditorDrawers.Title("Trunk Lean", null, () =>
                        FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            FaceCueEditorDrawers.Field(_trunkLeanPeakDeg,  "Peak Lean Under Strain (°)", FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_trunkLeanCurve,    "Response Curve",         FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_invertPostureLean, "Invert Direction",       FieldTier.Advanced);
                        }),
                        withLine: false, nested: true, gateOn: FieldTier.Basic);

                    FaceCueEditorDrawers.Title("Shoulder Round", null, () =>
                        FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            FaceCueEditorDrawers.Field(_shoulderRoundPeakDeg, "Peak Round Under Strain (°)", FieldTier.Basic);
                            FaceCueEditorDrawers.Field(_shoulderRoundCurve,   "Response Curve",          FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_invertShoulderRound,  "Invert Direction",        FieldTier.Advanced);
                        }),
                        withLine: false, nested: true, gateOn: FieldTier.Basic);

                    FaceCueEditorDrawers.Title("Timing", null, () =>
                        FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            FaceCueEditorDrawers.Field(_postureRampSec,  "Ramp (s)",  FieldTier.Advanced);
                            FaceCueEditorDrawers.Field(_postureDecaySec, "Decay (s)", FieldTier.Advanced);
                        }),
                        withLine: false, nested: true, gateOn: FieldTier.Advanced);
                }
            }, gateOn: FieldTier.Basic, helpKey: "breathdriver.exhaustion_slump");
            SetFold("Posture", exp);
        }

        #endregion

        #region Controls / Internal State

        void DrawInternalState()
        {
            bool exp = GetFold("InternalState", false);
            FaceCueEditorDrawers.Section("Internal State", ref exp, () =>
            {
                var breath = target as BreathDriver;
                if (breath == null) return;

                FaceCueEditorDrawers.ReadOnlyTextRow("Eyes Driver",
                    breath.HasEyesDriver ? "found" : "absent", FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Humanoid Animator",
                    breath.HasHumanoidAnimator ? "found" : "absent", FieldTier.Advanced);

                _scratch.Clear();
                var csrc = breath.ResolveChestBones(_scratch, out bool cfb);
                FaceCueEditorDrawers.ReadOnlyTextRow("Chest", ChannelLine(csrc.ToString(), cfb), FieldTier.Advanced);

                _scratch.Clear();
                var asrc = breath.ResolveAbdomenBones(_scratch, out bool afb);
                FaceCueEditorDrawers.ReadOnlyTextRow("Abdomen", ChannelLine(asrc.ToString(), afb), FieldTier.Advanced);

                var ssrc = breath.ResolveShoulderBones(out var l, out var r, out bool sfb);
                string shoulderLine = (l == null && r == null)
                    ? "(unresolved)"
                    : (l != null ? l.name : "—") + " / " + (r != null ? r.name : "—")
                      + "  via " + ssrc + (sfb ? " (fallback)" : "");
                FaceCueEditorDrawers.ReadOnlyTextRow("Clavicles", shoulderLine, FieldTier.Advanced);

                FaceCueEditorDrawers.ReadOnlyTextRow("Breath Value",     breath.LastBreathValue.ToString("F2", CultureInfo.InvariantCulture),          FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Shoulder Elevation (°)", breath.LastShoulderElevationDeg.ToString("F2", CultureInfo.InvariantCulture), FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Abdomen Peak (°)",  breath.LastAbdomenPeakDeg.ToString("F2", CultureInfo.InvariantCulture),       FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Chest Peak (°)",    breath.LastChestPeakDeg.ToString("F2", CultureInfo.InvariantCulture),         FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Head Vertical (°)",    breath.LastHeadPitchDeg.ToString("F2", CultureInfo.InvariantCulture),         FieldTier.Advanced);

                DrawStrainReadout();
            }, gateOn: FieldTier.Advanced, helpKey: "breathdriver.internal_state");
            SetFold("InternalState", exp);
        }


        void DrawStrainReadout()
        {
            float idleBpm = _idleRateBpm != null ? _idleRateBpm.floatValue : 14f;
            float idleInhale = _inhaleFraction != null ? _inhaleFraction.floatValue : 0.47f;
            var breath = target as BreathDriver;
            var brain = breath != null ? breath.GetComponent<FaceCueBrain>() : null;
            float strain = brain != null ? brain.RespiratoryStrain : 0f;
            var s = BreathStrainRemap.Resolve(strain, idleBpm, idleInhale, BuildPreviewTuning());

            bool exp = GetFold("StrainReadout", false);
            FaceCueEditorDrawers.Title("Strain", null, () => FaceCueEditorDrawers.HeadlessBox(() =>
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Rate (bpm)",      (s.RateHz * 60f).ToString("F1", CultureInfo.InvariantCulture),   FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Body Peak Scale",     s.BodyPeakScale.ToString("F2", CultureInfo.InvariantCulture),       FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Inhale Fraction", s.InhaleFraction.ToString("F2", CultureInfo.InvariantCulture),   FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Shoulder Peak Scale",  s.ShoulderPeakScale.ToString("F2", CultureInfo.InvariantCulture),    FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Chest Swell (%)", s.ThoracicAccent.ToString("F2", CultureInfo.InvariantCulture),   FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Exhale Pull-In",  s.ExhaleAbdomenPullIn.ToString("F2", CultureInfo.InvariantCulture), FieldTier.Advanced);
            }), ref exp, withLine: true, nested: true);
            SetFold("StrainReadout", exp);
        }



        BreathStrainTuning BuildPreviewTuning()
        {
            var t = BreathStrainTuning.Default;
            if (_strainRateBpm != null)        t.StrainedRateBpm        = _strainRateBpm.floatValue;
            if (_bodyPeakScale != null)        t.BodyPeakScale          = _bodyPeakScale.floatValue;
            if (_strainInhaleFraction != null) t.StrainedInhaleFraction = _strainInhaleFraction.floatValue;
            if (_shoulderPeakScale != null)    t.ShoulderPeakScale      = _shoulderPeakScale.floatValue;
            if (_exhaleAbdomenPullIn != null)  t.ExhaleAbdomenPullIn    = _exhaleAbdomenPullIn.floatValue;
            if (_strainExtraJitterMax != null) t.ExtraJitterMax         = _strainExtraJitterMax.floatValue;
            if (_rateCurve != null)     t.RateCurve     = _rateCurve.animationCurveValue;
            if (_depthCurve != null)    t.DepthCurve    = _depthCurve.animationCurveValue;
            if (_inhaleCurve != null)   t.InhaleCurve   = _inhaleCurve.animationCurveValue;
            if (_shoulderCurve != null) t.ShoulderCurve = _shoulderCurve.animationCurveValue;
            if (_chestBowCurve != null) t.ChestBowCurve = _chestBowCurve.animationCurveValue;
            if (_pullInCurve != null)   t.PullInCurve   = _pullInCurve.animationCurveValue;
            if (_jitterCurve != null)   t.JitterCurve   = _jitterCurve.animationCurveValue;
            return t;
        }


        string ChannelLine(string source, bool fallback)
        {
            if (_scratch.Count == 0) return "(unresolved)";
            return _scratch.Count + " bone(s)  via " + source + (fallback ? " (fallback)" : "");
        }

        void ForEachTarget(System.Action<BreathDriver> action)
        {
            foreach (var o in targets)
                if (o is BreathDriver d) action(d);
        }

        #endregion

        #region Fold state

        bool GetFold(string sectionKey, bool defaultValue)
            => FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), defaultValue);

        void SetFold(string sectionKey, bool expanded)
            => FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), expanded);

        int GetTab(string tabKey, int defaultValue)
            => SessionState.GetInt(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".tab.", tabKey), defaultValue);

        void SetTab(string tabKey, int value)
            => SessionState.SetInt(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".tab.", tabKey), value);



        void DrawTabGroup(string tabKey, string title, string[] labels,
            System.Action<int> body, bool defaultExpanded = false, FieldTier? gateOn = null,
            string helpKey = null)
        {
            string foldName = "TabGroup_" + tabKey;
            bool exp = GetFold(foldName, defaultExpanded);
            FaceCueEditorDrawers.Section(title, ref exp, () =>
            {
                int tab = GetTab(tabKey, 0);
                int picked = FaceCueEditorDrawers.TabbedBox(labels, tab, body);
                if (picked != tab) SetTab(tabKey, picked);
            }, nested: false, gateOn: gateOn, helpKey: helpKey);
            SetFold(foldName, exp);
        }

        #endregion
    }
}
#endif
