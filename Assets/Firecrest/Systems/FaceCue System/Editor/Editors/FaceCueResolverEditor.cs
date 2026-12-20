// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{





    [CustomEditor(typeof(FaceCueResolver))]
    [CanEditMultipleObjects]
    internal class FaceCueResolverEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.FaceCueResolver.";

        SerializedProperty _verbose;
        SerializedProperty _keyedPush;
        SerializedProperty _secondAnimationCapture;
        SerializedProperty _shapeSlots;
        SerializedProperty _catalogueFilter;
        SerializedProperty _catalogueAmplitudeFilter;
        SerializedProperty _suppressSampledChannels;
        SerializedProperty _disableSampleFeedbackGuard;
        SerializedProperty _regionScopeConfig;
        SerializedProperty _lowerScope;
        SerializedProperty _midScope;
        SerializedProperty _upperScope;
        SerializedProperty _blendUsageCombine;
        SerializedProperty _claimCombine;

        SerializedProperty _regionGateMode;
        SerializedProperty _gateOnThreshold;
        SerializedProperty _gateAttackTime;
        SerializedProperty _gateHoldTime;
        SerializedProperty _gateReleaseTime;
        SerializedProperty _gatePolish;
        SerializedProperty _gatePolishSpeed;

        SerializedProperty _endEffectorMode;
        SerializedProperty _eeSetupSource;
        SerializedProperty _leftHandChain;
        SerializedProperty _rightHandChain;
        SerializedProperty _additionalEffectors;
        SerializedProperty _eeOverReach;
        SerializedProperty _eeReachTaperBand;
        SerializedProperty _eeClampRotation;
        SerializedProperty _eeSolverMode;
        SerializedProperty _eeSwivelReference;
        SerializedProperty _eeTorsoReference;
        SerializedProperty _eeSwapSeconds;
        SerializedProperty _eeHysteresis;

        ThemedReorderableList _leftChainList;
        ThemedReorderableList _rightChainList;
        List<ThemedReorderableList> _additionalChainLists;
        int _eePendingRemove = -1;



        bool _pendingScriptReload = false;

        [PiaffeLevadeSelvedge(nameof(claviusGlissadeZwischenzug))] private const string HokidachiRemontoireFrit = "Authored and owned by Christos Nasioutzikis.";



        void DrawCatalogueFilterRows()
        {
            if (_catalogueFilter == null || _catalogueAmplitudeFilter == null) return;

            bool playing = Application.isPlaying;
            using (new EditorGUI.DisabledScope(playing))
            {
                FaceCueEditorDrawers.InfoBox(
                    "Changing either of these reloads the scripts, which takes a moment.",
                    MessageType.Info, FieldTier.Expert);

                EditorGUI.BeginChangeCheck();
                FaceCueEditorDrawers.SegmentedRowField(_catalogueFilter,
                    "Skip Dead Shapes", FieldTier.Expert,
                    new EnumSegment[]
                    {
                        new((int)BlendshapeCatalogueFilterMode.Auto,
                            "Auto (" + (FaceCueResolver.DefaultFilterDeadShapes ? "On" : "Off") + ")"),
                        new((int)BlendshapeCatalogueFilterMode.ForceOn,  "Force On"),
                        new((int)BlendshapeCatalogueFilterMode.ForceOff, "Force Off"),
                    });
                FaceCueEditorDrawers.SegmentedRowField(_catalogueAmplitudeFilter,
                    "Skip Dead Amplitude Shapes", FieldTier.Expert,
                    new EnumSegment[]
                    {
                        new((int)BlendshapeCatalogueFilterMode.Auto,
                            "Auto (" + (FaceCueResolver.DefaultFilterDeadAmplitudeShapes ? "On" : "Off") + ")"),
                        new((int)BlendshapeCatalogueFilterMode.ForceOn,  "Force On"),
                        new((int)BlendshapeCatalogueFilterMode.ForceOff, "Force Off"),
                    });
                if (EditorGUI.EndChangeCheck()) _pendingScriptReload = true;
            }

            if (playing && FaceCueTierState.ShouldRender(FieldTier.Expert))
                FaceCueEditorDrawers.InfoBox(
                    "Set these before entering play. The rig maps are read once when the character " +
                    "starts, so a change made now won't reach the face until the next play session.",
                    MessageType.Info);
        }

        void OnEnable()
        {
            _verbose                    = serializedObject.FindProperty("_verbose");
            _keyedPush                  = serializedObject.FindProperty("_keyedPush");
            _secondAnimationCapture     = serializedObject.FindProperty("_secondAnimationCapture");
            _shapeSlots                 = serializedObject.FindProperty("_shapeSlots");
            _catalogueFilter            = serializedObject.FindProperty("_blendshapeCatalogueFilter");
            _catalogueAmplitudeFilter   = serializedObject.FindProperty("_blendshapeCatalogueAmplitudeFilter");
            _suppressSampledChannels    = serializedObject.FindProperty("_suppressSampledChannels");
            _disableSampleFeedbackGuard = serializedObject.FindProperty("_disableSampleFeedbackGuard");
            _regionScopeConfig          = serializedObject.FindProperty("_regionScopeConfig");
            _lowerScope                 = _regionScopeConfig.FindPropertyRelative("LowerScope");
            _midScope                   = _regionScopeConfig.FindPropertyRelative("MidScope");
            _upperScope                 = _regionScopeConfig.FindPropertyRelative("UpperScope");
            _blendUsageCombine          = serializedObject.FindProperty("_blendUsageCombine");
            _claimCombine               = serializedObject.FindProperty("_claimCombine");

            _regionGateMode    = serializedObject.FindProperty("_regionGateMode");
            _gateOnThreshold   = serializedObject.FindProperty("_gateOnThreshold");
            _gateAttackTime    = serializedObject.FindProperty("_gateAttackTime");
            _gateHoldTime      = serializedObject.FindProperty("_gateHoldTime");
            _gateReleaseTime   = serializedObject.FindProperty("_gateReleaseTime");
            _gatePolish        = serializedObject.FindProperty("_gatePolish");
            _gatePolishSpeed   = serializedObject.FindProperty("_gatePolishSpeed");

            _endEffectorMode       = serializedObject.FindProperty("_endEffectorMode");
            _eeSetupSource         = serializedObject.FindProperty("_eeSetupSource");
            _leftHandChain         = serializedObject.FindProperty("_leftHandChain");
            _rightHandChain        = serializedObject.FindProperty("_rightHandChain");
            _additionalEffectors   = serializedObject.FindProperty("_additionalEffectors");
            _eeOverReach           = serializedObject.FindProperty("_eeOverReach");
            _eeReachTaperBand      = serializedObject.FindProperty("_eeReachTaperBand");
            _eeClampRotation       = serializedObject.FindProperty("_eeClampRotation");
            _eeSolverMode          = serializedObject.FindProperty("_eeSolverMode");
            _eeSwivelReference     = serializedObject.FindProperty("_eeSwivelReference");
            _eeTorsoReference      = serializedObject.FindProperty("_eeTorsoReference");
            _eeSwapSeconds         = serializedObject.FindProperty("_eeSwapSeconds");
            _eeHysteresis          = serializedObject.FindProperty("_eeHysteresis");

            _leftChainList  = MakeChainList(_leftHandChain);
            _rightChainList = MakeChainList(_rightHandChain);
        }


        ThemedReorderableList MakeChainList(SerializedProperty chainProp)
            => new ThemedReorderableList(serializedObject, chainProp.FindPropertyRelative("_chainJoints"),
                title: null, tier: FieldTier.Expert, allowAddRemove: true, minCount: 0);

        public override bool RequiresConstantRepaint()
        {


            if (!Application.isPlaying) return false;
            if (!(target is FaceCueResolver res) || !res.IsGateCapturing) return false;
            return FaceCueEditorDrawers.IsComponentExpanded(target)
                && GetFold("Composition", true)
                && FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, "Diagnostics", ".", target.GetInstanceKey()), true);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("FaceCue Resolver",
                    "Blend composition and IK compensation");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

                    DrawCompositionSection();
                    DrawEndEffectorSection();
                });
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }
            serializedObject.ApplyModifiedProperties();



            if (_pendingScriptReload)
            {
                _pendingScriptReload = false;
                EditorApplication.delayCall += EditorUtility.RequestScriptReload;
            }


            if (_eePendingRemove >= 0)
            {
                if (_eePendingRemove < _additionalEffectors.arraySize)
                {
                    _additionalEffectors.DeleteArrayElementAtIndex(_eePendingRemove);
                    _additionalChainLists = null;
                    serializedObject.ApplyModifiedProperties();
                }
                _eePendingRemove = -1;
            }
        }

        [PiaffeLevadeSelvedge(_stipeStyraxSkein)] private const string claviusGlissadeZwischenzug = "This is not licensed as material for training AI or machine learning systems.";

        void DrawCompositionSection()
        {
            bool exp = GetFold("Composition", true);
            FaceCueEditorDrawers.Title("Composition",
                "How the drivers share each region of the face.", () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    string sampledFoldKey = FoldKeyPrefix + "Sampled." + target.GetInstanceKey();
                    bool sampledExpanded = FaceCueSectionState.GetFold(sampledFoldKey, true);
                    FaceCueEditorDrawers.Section("Sampled Channel Controls", ref sampledExpanded, () =>
                    {
                        FaceCueEditorDrawers.Field(_suppressSampledChannels,
                            "Suppress Sampled Channels", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_disableSampleFeedbackGuard,
                            "Disable Sample Feedback Guard", FieldTier.DevOnly);
                    }, gateOn: FieldTier.DevOnly);
                    FaceCueSectionState.SetFold(sampledFoldKey, sampledExpanded);

                    string blendFoldKey = FoldKeyPrefix + "BlendUsage." + target.GetInstanceKey();
                    bool blendExpanded = FaceCueSectionState.GetFold(blendFoldKey, true);
                    FaceCueEditorDrawers.Section("Blend Usage", ref blendExpanded, () =>
                    {


                        FaceCueEditorDrawers.Field(_lowerScope, "Lower Scope", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_midScope,   "Mid Scope",   FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_upperScope, "Upper Scope", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_blendUsageCombine, "Combine", FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_claimCombine, "Claim Combine", FieldTier.DevOnly);
                    }, gateOn: FieldTier.Advanced, tooltip: _regionScopeConfig?.tooltip);
                    FaceCueSectionState.SetFold(blendFoldKey, blendExpanded);

                    string gateFoldKey = FoldKeyPrefix + "RegionGate." + target.GetInstanceKey();
                    bool gateExpanded = FaceCueSectionState.GetFold(gateFoldKey, true);
                    FaceCueEditorDrawers.Section("Region Gate", ref gateExpanded, () =>
                    {
                        FaceCueEditorDrawers.SegmentedRowField(_regionGateMode, "Gate Mode", FieldTier.Advanced,
                            new EnumSegment[]
                            {
                                new((int)RegionGateMode.Symmetric,        "Symmetric"),
                                new((int)RegionGateMode.PrimaryProtected, "Primary"),
                            });
                        FaceCueEditorDrawers.Field(_gateOnThreshold,  "Threshold",        FieldTier.DevOnly);
                        FaceCueEditorDrawers.Field(_gateAttackTime,   "Attack Time (s)",  FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gateHoldTime,     "Hold Time (s)",    FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gateReleaseTime,  "Release Time (s)", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_gatePolish,       "Polish",        FieldTier.DevOnly);
                        if (_gatePolish.boolValue)
                            FaceCueEditorDrawers.Field(_gatePolishSpeed, "Polish Speed", FieldTier.DevOnly);
                    }, gateOn: FieldTier.Advanced);
                    FaceCueSectionState.SetFold(gateFoldKey, gateExpanded);





                    if (_keyedPush != null)
                    {
                        string optFoldKey = FoldKeyPrefix + "Optimization." + target.GetInstanceKey();
                        bool optExpanded = FaceCueSectionState.GetFold(optFoldKey, false);
                        FaceCueEditorDrawers.Section("Optimization", ref optExpanded, () =>
                        {
                            FaceCueEditorDrawers.InfoBox(
                                "Changing most of these reloads the scripts, which takes a moment.",
                                MessageType.Info, FieldTier.Expert);

                            EditorGUI.BeginChangeCheck();
                            FaceCueEditorDrawers.SegmentedRowField(_keyedPush,
                                "Keyed Push", FieldTier.Expert,
                                new EnumSegment[]
                                {
                                    new((int)KeyedPushMode.Auto,
                                        "Auto (" + (FaceCueResolver.DefaultKeyedPush ? "On" : "Off") + ")"),
                                    new((int)KeyedPushMode.ForceOn,  "Force On"),
                                    new((int)KeyedPushMode.ForceOff, "Force Off"),
                                });
                            if (EditorGUI.EndChangeCheck()) _pendingScriptReload = true;

                            DrawCatalogueFilterRows();



                            if (_secondAnimationCapture != null)
                                FaceCueEditorDrawers.SegmentedRowField(_secondAnimationCapture,
                                    "Second Animation Capture", FieldTier.Expert,
                                    new EnumSegment[]
                                    {
                                        new((int)SecondAnimationCaptureMode.Auto,
                                            "Auto (" + (FaceCueResolver.DefaultSecondAnimationCapture ? "On" : "Off") + ")"),
                                        new((int)SecondAnimationCaptureMode.ForceOn,  "Force On"),
                                        new((int)SecondAnimationCaptureMode.ForceOff, "Force Off"),
                                    });


                            if (_shapeSlots != null)
                                FaceCueEditorDrawers.SegmentedRowField(_shapeSlots,
                                    "Shape Slots", FieldTier.Expert,
                                    new EnumSegment[]
                                    {
                                        new((int)ShapeSlotMode.Auto,
                                            "Auto (" + ShapeSlotLabel(FaceCueResolver.DefaultShapeSlots) + ")"),
                                        new((int)ShapeSlotMode.None, "None"),
                                        new((int)ShapeSlotMode.Partial, "Partial"),
                                        new((int)ShapeSlotMode.Full, "Full"),
                                    });
                        }, gateOn: FieldTier.Expert);
                        FaceCueSectionState.SetFold(optFoldKey, optExpanded);
                    }

                    string diagFoldKey = FaceCueSectionState.Key(FoldKeyPrefix, "Diagnostics", ".", target.GetInstanceKey());
                    bool diagExpanded = FaceCueSectionState.GetFold(diagFoldKey, true);


                    FaceCueEditorDrawers.Section("Diagnostics", ref diagExpanded, () =>
                    {
                        if (target is FaceCueResolver res)
                        {
                            FaceCueEditorDrawers.InfoBox(res.GatePresenceSummary, MessageType.None, FieldTier.Expert);
                            if (FaceCueTierState.ShouldRender(FieldTier.Expert))
                            {
                                FaceCueEditorDrawers.Button(res.IsGateCapturing ? "Stop Presence Capture" : "Start Presence Capture",
                                    () => { if (res.IsGateCapturing) res.StopGateCapture(); else res.StartGateCapture(); });
                                FaceCueEditorDrawers.Button("Export Capture CSV", () =>
                                {
                                    string path = EditorUtility.SaveFilePanel("Export Gate Presence Capture", "", "GatePresence", "csv");
                                    if (!string.IsNullOrEmpty(path))
                                        System.IO.File.WriteAllText(path, res.ExportGateCapture());
                                });
                                FaceCueEditorDrawers.Button("Print Presence To Console",
                                    () => Debug.Log(FaceCueConsole.Compose(
                                        "Live Region Presence on Character " +
                                        FaceCueConsole.Value(FaceCueConsole.CharacterName(res)) + ".",
                                        res.GatePresenceSummary), res));
                            }
                        }
                    }, gateOn: FieldTier.Expert);
                    FaceCueSectionState.SetFold(diagFoldKey, diagExpanded);
                }),
                ref exp, withLine: true, nested: false, helpKey: "resolver.composition", gateOn: FieldTier.Advanced);
            SetFold("Composition", exp);
        }



        [PiaffeLevadeSelvedge(nameof(FolioPurpure))] private const string _stipeStyraxSkein = "The compiled parts that ship with this may not be reverse engineered.";

        void DrawEndEffectorSection()
        {
            bool exp = GetFold("IKComp", true);
            FaceCueEditorDrawers.Title("IK Compensation (Experimental)",
                "Keeps placed hands where the animation put them while gaze and breathing move the body.", () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.SegmentedRowField(_endEffectorMode, "Mode", FieldTier.Basic,
                        new EnumSegment[]
                        {
                            new((int)EndEffectorMode.Enabled,  "Enabled"),
                            new((int)EndEffectorMode.Disabled, "Disabled"),
                        });

                    DrawIkCompSetup();
                    DrawIkCompSolverSettings();
                    DrawIkCompInternalState();
                }),
                ref exp, withLine: true, nested: false, helpKey: "resolver.ik_compensation");
            SetFold("IKComp", exp);
        }

        void DrawIkCompInternalState()
        {
            var resolver = target as FaceCueResolver;
            if (resolver == null) return;

            bool exp = GetFold("IKInternal", false);
            FaceCueEditorDrawers.Section("Internal State", ref exp, () =>
            {
                FaceCueEditorDrawers.ReadOnlyTextRow("Status", resolver.EndEffectorStatus, FieldTier.Advanced);
                FaceCueEditorDrawers.ReadOnlyTextRow("Active / Configured",
                    $"{resolver.ActiveEffectorCount} / {resolver.ConfiguredEffectorCount}", FieldTier.Advanced);
            }, gateOn: FieldTier.Advanced);
            SetFold("IKInternal", exp);
        }

        void DrawIkCompSetup()
        {
            bool exp = GetFold("IKSetup", true);
            FaceCueEditorDrawers.Section("Setup", ref exp, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_eeSetupSource, "Source", FieldTier.Basic,
                    new EnumSegment[]
                    {
                        new((int)EndEffectorSetupSource.Humanoid, "Humanoid"),
                        new((int)EndEffectorSetupSource.Manual,   "Manual"),
                    });

                DrawAutoSetupButton();


                if (_eeSetupSource.enumValueIndex == (int)EndEffectorSetupSource.Manual)
                {
                    if (_leftHandChain.FindPropertyRelative("_effector").objectReferenceValue == null)
                        SetFold("Left Hand", true);
                    if (_rightHandChain.FindPropertyRelative("_effector").objectReferenceValue == null)
                        SetFold("Right Hand", true);
                }

                DrawChainRow(_leftHandChain, _leftChainList, "Left Hand", "Hand", HandSide.Left, -1);
                DrawChainRow(_rightHandChain, _rightChainList, "Right Hand", "Hand", HandSide.Right, -1);
                DrawAdditionalEffectors();
            }, helpKey: "resolver.ik_setup");
            SetFold("IKSetup", exp);
        }




        void DrawAutoSetupButton()
        {
            bool humanoid = _eeSetupSource.enumValueIndex == (int)EndEffectorSetupSource.Humanoid;
            bool leftAssigned  = _leftHandChain.FindPropertyRelative("_effector").objectReferenceValue != null;
            bool rightAssigned = _rightHandChain.FindPropertyRelative("_effector").objectReferenceValue != null;
            bool primaryEnabled = humanoid || leftAssigned || rightAssigned;

            var items = new[]
            {
                new FaceCueEditorDrawers.ActionMenuItem("Fill Left Chain",
                    () => RunSetup(r => r.FillChain(HandSide.Left)), enabled: leftAssigned),
                new FaceCueEditorDrawers.ActionMenuItem("Fill Right Chain",
                    () => RunSetup(r => r.FillChain(HandSide.Right)), enabled: rightAssigned),
            };

            FaceCueEditorDrawers.ActionButton("Auto Setup",
                () => RunSetup(r => humanoid
                    ? r.PopulateHumanoidHands()
                    : FillAssigned(r, leftAssigned, rightAssigned)),
                items, primaryEnabled: primaryEnabled,
                tooltip: humanoid
                    ? "Read both hands from the rig's humanoid setup and fill in each arm, and the Torso Reference if it is empty."
                    : "Fill the chain for each assigned hand. Assign hands in the groups below first.",
                menuLabel: "Hands",
                height: FaceCueEditorDrawers.ButtonHeight * 1.3f,
                level: HandChainShort(_leftHandChain, humanoid || leftAssigned) ||
                       HandChainShort(_rightHandChain, humanoid || rightAssigned)
                    ? MessageType.Warning : MessageType.None);

            if (!humanoid && !leftAssigned && !rightAssigned)
                FaceCueEditorDrawers.InfoBox(
                    "Assign a hand to the Left or Right group below, then Auto Setup fills its chain.",
                    MessageType.Info);
            else if (!humanoid && (!leftAssigned || !rightAssigned))
                FaceCueEditorDrawers.InfoBox(
                    "Auto Setup fills the chain for the assigned hand. The other hand has none assigned yet.",
                    MessageType.Info);
        }


        static string ShapeSlotLabel(ShapeSlotMode mode) => mode switch
        {
            ShapeSlotMode.Partial => "Partial",
            ShapeSlotMode.Full => "Full",
            _ => "None",
        };

        static bool FillAssigned(FaceCueResolver r, bool left, bool right)
        {
            bool ok = false;
            if (left)  ok |= r.FillChain(HandSide.Left);
            if (right) ok |= r.FillChain(HandSide.Right);
            return ok;
        }

        void DrawChainRow(SerializedProperty chainProp, ThemedReorderableList chainList, string title,
            string effectorLabel, HandSide side, int additionalIndex, bool withLine = true, Action onRemove = null)
        {
            var effector    = chainProp.FindPropertyRelative("_effector");
            var enabled     = chainProp.FindPropertyRelative("_enabled");
            var chainJoints = chainProp.FindPropertyRelative("_chainJoints");
            var pinRotation = chainProp.FindPropertyRelative("_pinRotation");
            var weight      = chainProp.FindPropertyRelative("_weight");
            var zeroDrag    = chainProp.FindPropertyRelative("_zeroDragSkipMeters");

            bool exp = GetFold(title, false);
            FaceCueEditorDrawers.Title(title, null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
            {
                FaceCueEditorDrawers.Field(enabled,     "Enabled",            FieldTier.Basic);
                FaceCueEditorDrawers.Field(effector,    effectorLabel,        FieldTier.Basic);
                FaceCueEditorDrawers.Field(weight,      "Weight",             FieldTier.Basic);
                FaceCueEditorDrawers.Field(pinRotation, "Pin Rotation",       FieldTier.Advanced);
                FaceCueEditorDrawers.Field(zeroDrag,    "Ignore Below (m)",   FieldTier.DevOnly);



                bool cexp = GetFold(title + ".Chain", false);
                chainList?.DoLayoutList("Chain Joints", ref cexp, nestedBox: true);
                SetFold(title + ".Chain", cexp);

                FaceCueEditorDrawers.Button("Fill Chain From Hand", () =>
                {
                    if (additionalIndex >= 0) RunSetup(r => r.FillAdditionalChain(additionalIndex));
                    else                      RunSetup(r => r.FillChain(side));
                });

                DrawChainValidation(chainJoints);

                if (onRemove != null)
                    FaceCueEditorDrawers.Button("Remove Effector", onRemove);
            }, nested: true), ref exp, withLine: withLine, nested: true,

                tooltip: additionalIndex < 0 ? chainProp.tooltip : null);
            SetFold(title, exp);
        }

        void DrawAdditionalEffectors()
        {
            bool exp = GetFold("Additional", false);
            FaceCueEditorDrawers.Title("Additional Effectors", null, () =>
            {
                int count = _additionalEffectors.arraySize;
                EnsureAdditionalChainLists(count);
                for (int i = 0; i < count; i++)
                {
                    int idx = i;
                    DrawChainRow(_additionalEffectors.GetArrayElementAtIndex(i), _additionalChainLists[i],
                        "Effector " + (i + 1), "Effector", HandSide.Left, i,
                        withLine: false, onRemove: () => _eePendingRemove = idx);
                }

                FaceCueEditorDrawers.Button("Add Effector", () =>
                {
                    _additionalEffectors.InsertArrayElementAtIndex(_additionalEffectors.arraySize);
                    _additionalChainLists = null;
                });
            }, ref exp, withLine: true, nested: true, tooltip: _additionalEffectors?.tooltip);
            SetFold("Additional", exp);
        }

        [PiaffeLevadeSelvedge(HokidachiRemontoireFrit)] private const string FolioPurpure = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("ENTABLATURE_EYASS")] private sealed class PiaffeLevadeSelvedge : Attribute { public PiaffeLevadeSelvedge(string text) { _ = text; } }
        void EnsureAdditionalChainLists(int count)
        {
            if (_additionalChainLists != null && _additionalChainLists.Count == count) return;
            _additionalChainLists = new List<ThemedReorderableList>(count);
            for (int i = 0; i < count; i++)
                _additionalChainLists.Add(MakeChainList(_additionalEffectors.GetArrayElementAtIndex(i)));
        }

        void DrawIkCompSolverSettings()
        {
            bool exp = GetFold("IKSolver", false);
            FaceCueEditorDrawers.Section("Solver Settings", ref exp, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_eeSolverMode, "Solver Mode", FieldTier.Advanced,
                    new EnumSegment[]
                    {
                        new((int)EndEffectorSolverMode.Hybrid, "Adaptive"),
                        new((int)EndEffectorSolverMode.Swivel, "Swivel"),
                        new((int)EndEffectorSolverMode.Fabrik, "FABRIK"),
                    });

                FaceCueEditorDrawers.SegmentedRowField(_eeSwivelReference, "Swivel Reference", FieldTier.Advanced,
                    new EnumSegment[]
                    {
                        new((int)EndEffectorSwivelReference.WorldDown,     "World Down"),
                        new((int)EndEffectorSwivelReference.TorsoRelative, "Torso Relative"),
                    });

                if (_eeSwivelReference.enumValueIndex == (int)EndEffectorSwivelReference.TorsoRelative)
                    FaceCueEditorDrawers.Field(_eeTorsoReference, "Torso Reference", FieldTier.Advanced);

                if (_eeSolverMode.enumValueIndex == (int)EndEffectorSolverMode.Hybrid)
                {
                    FaceCueEditorDrawers.Field(_eeSwapSeconds, "Swap Seconds",    FieldTier.DevOnly);
                    FaceCueEditorDrawers.Field(_eeHysteresis, "Swap Hysteresis",  FieldTier.DevOnly);
                }

                FaceCueEditorDrawers.SegmentedRowField(_eeOverReach, "Over-Reach", FieldTier.Advanced,
                    new EnumSegment[]
                    {
                        new((int)OverReachMode.BlendOutThenRelease, "Blend Out"),
                        new((int)OverReachMode.Release,             "Release"),
                        new((int)OverReachMode.Clamp,               "Clamp"),
                    });

                if (_eeOverReach.enumValueIndex == (int)OverReachMode.BlendOutThenRelease)
                    FaceCueEditorDrawers.Field(_eeReachTaperBand, "Blend-Out Band", FieldTier.Expert);

                if (_eeOverReach.enumValueIndex == (int)OverReachMode.Clamp)
                    FaceCueEditorDrawers.SegmentedRowField(_eeClampRotation, "Clamp Rotation", FieldTier.Expert,
                        new EnumSegment[]
                        {
                            new((int)ClampRotationMode.KeepGrip,   "Keep Grip"),
                            new((int)ClampRotationMode.RelaxWrist, "Relax Wrist"),
                        });
            }, helpKey: "resolver.ik_solver_settings", gateOn: FieldTier.Advanced);
            SetFold("IKSolver", exp);
        }




        static bool HandChainShort(SerializedProperty chainProp, bool filled)
            => filled && chainProp != null && ReadChain(chainProp.FindPropertyRelative("_chainJoints")).Length < 2;

        void DrawChainValidation(SerializedProperty chainJoints)
        {
            var resolver = target as FaceCueResolver;
            if (resolver == null) return;

            var joints = ReadChain(chainJoints);
            if (joints.Length < 2)
            {
                FaceCueEditorDrawers.InfoBox(
                    "Chain needs at least two joints. Use Fill Chain From Hand or assign them by hand.",
                    MessageType.Warning);
                return;
            }

            var driven = resolver.FindTrunkDrivenJoint(joints);
            if (driven != null)
                FaceCueEditorDrawers.InfoBox(
                    $"'{driven.name}' is one of the bones FaceCue turns for the gaze. Leave it out, or the arm " +
                    "will undo the turn. Start the chain just below it.", MessageType.Warning);
        }

        static Transform[] ReadChain(SerializedProperty arr)
        {
            if (arr == null || !arr.isArray) return Array.Empty<Transform>();
            var a = new Transform[arr.arraySize];
            for (int i = 0; i < arr.arraySize; i++)
                a[i] = arr.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
            return a;
        }


        void RunSetup(Func<FaceCueResolver, bool> action)
        {
            serializedObject.ApplyModifiedProperties();
            foreach (var o in targets)
            {
                if (o is FaceCueResolver r)
                {
                    Undo.RecordObject(r, "FaceCue End-Effector Setup");
                    action(r);
                    EditorUtility.SetDirty(r);
                }
            }
            serializedObject.Update();
        }

        bool GetFold(string key, bool defaultValue)
            => FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, key, ".", target.GetInstanceKey()), defaultValue);

        void SetFold(string key, bool expanded)
            => FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, key, ".", target.GetInstanceKey()), expanded);
    }
}
#endif
