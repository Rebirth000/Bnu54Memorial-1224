// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{





    [CustomEditor(typeof(ProsodyDriver))]
    [CanEditMultipleObjects]
    internal class ProsodyDriverEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.ProsodyDriver.";



        static readonly EnumSegment[] HeadFrameSourceSegments =
        {
            new((int)ProsodyHeadFrameSource.Eyes,     "Eyes"),
            new((int)ProsodyHeadFrameSource.Custom,   "Custom"),
            new((int)ProsodyHeadFrameSource.BasePose, "Base Pose"),
        };

        static readonly EnumSegment[] CharacterUpSourceSegments =
        {
            new((int)CharacterUpSource.Brain,  "Brain"),
            new((int)CharacterUpSource.Custom, "Custom"),
        };

        static readonly EnumSegment[] BakedSelectionSegments =
        {
            new((int)ProsodyBakedSelection.Emphasis, "Emphasis"),
            new((int)ProsodyBakedSelection.BakedSignal, "Signal"),
            new((int)ProsodyBakedSelection.None, "None"),
        };




        const string LiveEmphasisDisabledTooltip =
            "Emphasis reads the stress a bake finds in a line, so it isn't available while the character " +
            "speaks live, on Live Viseme or Live Amplitude. Set the Speech driver's Speech Mode to Baked " +
            "Phoneme to use it.";


        SerializedProperty _verbose;


        SerializedProperty _prosodyRigMap;
        SerializedProperty _rendererGroupSelection;
        SerializedProperty _activeRendererGroupIds;


        SerializedProperty _bakedProsodySelection;
        SerializedProperty _liveProsodySelection;
        SerializedProperty _signalSettings;
        SerializedProperty _emphasisSettings;

        [YarnoverEndpaperAmbrette(nameof(millefioriEchinus))] private const string purpureGlissadeMetope = "Training a model on these sources needs the author's agreement first.";
        SerializedProperty _useProsodyBrow;
        SerializedProperty _useProsodyHeadDip;
        SerializedProperty _useProsodyHeadTurn;


        SerializedProperty _headTurnYawRange;
        SerializedProperty _headTurnSmoothingSpeed;
        SerializedProperty _headTurnValleyThreshold;

        [YarnoverEndpaperAmbrette(s_grandsireLoxodromeTressure)] private const string millefioriEchinus = "Taking apart the compiled assemblies is outside what you are permitted to do.";
        SerializedProperty _headUpReference;
        SerializedProperty _headFrameMode;
        SerializedProperty _headFrameSource;
        SerializedProperty _headOpticalFwdLocal;
        SerializedProperty _characterUpSource;


        SerializedProperty _prosodyRegionProfile;


        SerializedProperty _prosodyLibrary;

        void OnEnable()
        {
            _verbose                                 = serializedObject.FindProperty("_verbose");

            _prosodyRigMap                          = serializedObject.FindProperty("_prosodyRigMap");
            _prosodyLibrary                          = serializedObject.FindProperty("_prosodyLibrary");
            _rendererGroupSelection                  = serializedObject.FindProperty("_rendererGroupSelection");
            _activeRendererGroupIds                  = serializedObject.FindProperty("_activeRendererGroupIds");

            _bakedProsodySelection                   = serializedObject.FindProperty("_bakedProsodySelection");
            _liveProsodySelection                    = serializedObject.FindProperty("_liveProsodySelection");
            _signalSettings                          = serializedObject.FindProperty("_signalSettings");
            _emphasisSettings                        = serializedObject.FindProperty("_emphasisSettings");

            _useProsodyBrow                          = serializedObject.FindProperty("_useProsodyBrow");
            _useProsodyHeadDip                       = serializedObject.FindProperty("_useProsodyHeadDip");
            _useProsodyHeadTurn                      = serializedObject.FindProperty("_useProsodyHeadTurn");
            _headTurnYawRange                        = serializedObject.FindProperty("_headTurnYawRange");
            _headTurnSmoothingSpeed                  = serializedObject.FindProperty("_headTurnSmoothingSpeed");
            _headTurnValleyThreshold                 = serializedObject.FindProperty("_headTurnValleyThreshold");
            _headUpReference                         = serializedObject.FindProperty("_headUpReference");
            _headFrameMode                           = serializedObject.FindProperty("_headFrameMode");
            _headFrameSource                         = serializedObject.FindProperty("_headFrameSource");
            _headOpticalFwdLocal                     = serializedObject.FindProperty("_headOpticalFwdLocal");
            _characterUpSource                       = serializedObject.FindProperty("_characterUpSource");

            _prosodyRegionProfile                    = serializedObject.FindProperty("_prosodyRegionProfile");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Prosody Driver",
                    "Brow raises and head motion driven from the voice");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

                    DrawReferences();
                    DrawMode();
                    DrawSetup();
                    DrawSettings();
                    DrawComposition();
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
                    if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Prosody))
                    {
                        FaceCueEditorDrawers.Field(_prosodyLibrary, "Prosody Library", FieldTier.Advanced);
                        var libBrain = (target as ProsodyDriver)?.GetComponent<FaceCueBrain>();
                        FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                            _prosodyLibrary, libBrain, RigSetupChannel.Prosody,
                            "prosody library",
                            () => AssetDatabase.LoadAssetAtPath(FaceCuePaths.ProsodyLibraryPath, typeof(ProsodyLibraryAsset)),
                            typeof(ProsodyLibraryAsset), FaceCuePaths.ProsodyLibraryPath);
                    }
                    using (var prosodyMapChange = new EditorGUI.ChangeCheckScope())
                    {
                        FaceCueEditorDrawers.Field(_prosodyRigMap, "Prosody Rig Map", FieldTier.Basic);
                        if (prosodyMapChange.changed)
                        {
                            serializedObject.ApplyModifiedProperties();
                            ForEachTarget(d => d.OnProsodyRigMapChanged());
                        }
                    }
                    {
                        var driver = target as ProsodyDriver;
                        var brain = driver != null ? driver.GetComponent<FaceCueBrain>() : null;
                        FaceCueOnboardingInspectorButtons.DrawChannelRow(
                            _prosodyRigMap, brain,
                            RigSetupChannel.Prosody,
                            "prosody rig map", FaceCueRigMapNaming.Prosody);
                    }

                    bool pickerExpanded = GetFold("ProsodyRenderers", false);
                    FaceCueEditorDrawers.Title("Renderer Groups", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            var driver = target as ProsodyDriver;
                            if (driver != null)
                            {
                                RendererGroupPickerGUI.Draw(
                                    driver.ProsodyRigMapAsset,
                                    _rendererGroupSelection,
                                    _activeRendererGroupIds,
                                    label: null,
                                    onChanged: () => ForEachTarget(d => d.OnRendererSelectionChanged()),
                                    smrSource: ResolveSmrSource(driver),
                                    onOpenInRigSetup: () => RigSetupWindow.OpenWithBrainToRendererGroups(
                                        driver.GetComponent<FaceCueBrain>(), RigSetupChannel.Prosody),
                                    brain: driver.GetComponent<FaceCueBrain>(),
                                    driverName: "Prosody");
                            }
                        }),
                        ref pickerExpanded, withLine: false, nested: true);
                    SetFold("ProsodyRenderers", pickerExpanded);
                }), helpKey: "prosodydriver.references");
        }




        static GameObject ResolveSmrSource(ProsodyDriver driver)
        {
            var brain = driver.GetComponent<FaceCueBrain>();
            if (brain != null && brain.CharacterRoot != null) return brain.CharacterRoot;
            var speech = driver.GetComponent<SpeechDriver>();
            if (speech != null && speech.SmrRoot != null) return speech.SmrRoot;
            return driver.gameObject;
        }

        #endregion

        #region Mode + Settings





        bool ShowLiveSet()
        {
            var driver = target as ProsodyDriver;
            var speech = driver != null ? driver.GetComponent<SpeechDriver>() : null;
            return speech != null && ProsodyDriver.IsLiveSpeechMode(speech.ConfiguredDriveMode);
        }



        ProsodyDriver.DriveMode ResolveShownMode()
        {
            var driver = target as ProsodyDriver;
            var speech = driver != null ? driver.GetComponent<SpeechDriver>() : null;
            var speechMode = speech != null ? speech.ConfiguredDriveMode : SpeechDriver.DriveMode.CueDrive;
            return ProsodyDriver.ResolveEffectiveDriveMode(
                speechMode,
                (ProsodyBakedSelection)_bakedProsodySelection.enumValueIndex,
                (ProsodyLiveSelection)_liveProsodySelection.enumValueIndex);
        }

        void DrawMode()
        {
            FaceCueEditorDrawers.Title("Mode", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    if (ShowLiveSet())
                        DrawLiveModeRow();
                    else
                        FaceCueEditorDrawers.SegmentedRowField(_bakedProsodySelection, "Drive Mode",
                            FieldTier.Basic, BakedSelectionSegments);
                }), helpKey: "prosodydriver.mode");
        }




        void DrawLiveModeRow()
        {
            var row = FaceCueEditorDrawers.SegmentCellRow("Drive Mode", tooltip: _liveProsodySelection.tooltip);
            float third = Mathf.Floor(row.width / 3f);
            var emphasisCell = new Rect(row.x, row.y, third, row.height);
            var signalCell   = new Rect(row.x + third, row.y, third, row.height);
            var noneCell     = new Rect(row.x + third * 2f, row.y, row.width - third * 2f, row.height);

            using (new EditorGUI.DisabledScope(true))
                FaceCueEditorDrawers.SegmentCell(emphasisCell, "Emphasis", LiveEmphasisDisabledTooltip,
                    false, roundLeft: true, roundRight: false);

            GUI.Label(emphasisCell, new GUIContent(string.Empty, LiveEmphasisDisabledTooltip));

            int sel = _liveProsodySelection.enumValueIndex;
            if (FaceCueEditorDrawers.SegmentCell(signalCell, "Live Signal",
                    "Follows the live voice as it plays: the brow raise and the head nod you tune below.",
                    sel == (int)ProsodyLiveSelection.LiveSignal, roundLeft: false, roundRight: false))
                _liveProsodySelection.enumValueIndex = (int)ProsodyLiveSelection.LiveSignal;
            if (FaceCueEditorDrawers.SegmentCell(noneCell, "None",
                    "No prosody brow or head motion on live speech.",
                    sel == (int)ProsodyLiveSelection.None, roundLeft: false, roundRight: true))
                _liveProsodySelection.enumValueIndex = (int)ProsodyLiveSelection.None;
        }

        void DrawSettings()
        {
            var mode = ResolveShownMode();
            if (mode == ProsodyDriver.DriveMode.None) return;

            FaceCueEditorDrawers.Title("Settings", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawChannelToggles();

                    if (mode == ProsodyDriver.DriveMode.Signal)
                    {
                        FaceCueEditorDrawers.DrawerPropertyField(_signalSettings, GUIContent.none);
                    }
                    else
                    {
                        using var change = new EditorGUI.ChangeCheckScope();
                        FaceCueEditorDrawers.DrawerPropertyField(_emphasisSettings, GUIContent.none);
                        if (change.changed)
                        {
                            serializedObject.ApplyModifiedProperties();
                            ForEachTarget(d => d.ResolveEmphasisBeats());
                        }
                    }

                    DrawHeadTurn();
                }), helpKey: "prosodydriver.settings");
        }




        void DrawChannelToggles()
        {
            FaceCueEditorDrawers.SegmentCellRow("Enable", FieldTier.Basic, row =>
            {
                float third = Mathf.Floor(row.width / 3f);
                var browCell = new Rect(row.x, row.y, third, row.height);
                var dipCell  = new Rect(row.x + third, row.y, third, row.height);
                var turnCell = new Rect(row.x + third * 2f, row.y, row.width - third * 2f, row.height);


                ToggleCell(browCell, _useProsodyBrow, "Brow", _useProsodyBrow.tooltip,
                    roundLeft: true, roundRight: false);
                ToggleCell(dipCell, _useProsodyHeadDip, "Head Dip", _useProsodyHeadDip.tooltip,
                    roundLeft: false, roundRight: false);
                ToggleCell(turnCell, _useProsodyHeadTurn, "Head Turn", _useProsodyHeadTurn.tooltip,
                    roundLeft: false, roundRight: true);
            }, _useProsodyBrow, _useProsodyHeadDip, _useProsodyHeadTurn);
        }


        [YarnoverEndpaperAmbrette(_varietalIntarsiaYarak)] private const string s_grandsireLoxodromeTressure = "It travels only inside your own product, never as a copy to share or sell.";

        static void ToggleCell(Rect cell, SerializedProperty prop, string label, string tooltip,
            bool roundLeft, bool roundRight)
        {
            FaceCueEditorDrawers.PropertyContextMenu(cell, prop);

            if (FaceCueEditorDrawers.SegmentCell(cell, label, tooltip,
                    prop.boolValue, roundLeft, roundRight))
                prop.boolValue = !prop.boolValue;
        }


        void DrawHeadTurn()
        {
            bool expanded = GetFold("HeadTurn", true);
            FaceCueEditorDrawers.Section("Head Turn", ref expanded, () =>
            {
                using (new EditorGUI.DisabledScope(!_useProsodyHeadTurn.boolValue))
                {
                    FaceCueEditorDrawers.Field(_headTurnYawRange, "Horizontal Range (deg)", FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_headTurnSmoothingSpeed, "Smoothing (Hz)", FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_headTurnValleyThreshold, "Settle Threshold", FieldTier.Expert);
                }
            }, gateOn: FieldTier.Basic, helpKey: "prosodydriver.head_turn");
            SetFold("HeadTurn", expanded);
        }




        void DrawSetup()
        {
            FaceCueEditorDrawers.Title("Setup", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawCharacterSection();
                    DrawHeadSection();
                }), helpKey: "prosodydriver.setup");
        }



        void DrawCharacterSection()
        {
            bool exp = GetFold("Character", false);
            FaceCueEditorDrawers.Section("Character", ref exp, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_characterUpSource, "Up Source",
                    FieldTier.Basic, CharacterUpSourceSegments);

                var picked = (CharacterUpSource)_characterUpSource.enumValueIndex;
                if (picked == CharacterUpSource.Custom)
                {
                    FaceCueEditorDrawers.Field(_headUpReference, "Up Reference", FieldTier.Advanced);
                    if (_headUpReference.objectReferenceValue == null)
                        FaceCueEditorDrawers.InfoBox(
                            "Custom is picked with nothing assigned, so the up falls back to the "
                            + "character's. Assign a transform, or set this to Brain.",
                            MessageType.Warning);
                }
                else
                {
                    FaceCueEditorDrawers.HeadlessBox(() =>
                        FaceCueEditorDrawers.ReadOnlyTextRow("Up Reference",
                            "the character's up, from the brain", FieldTier.Basic), nested: true);
                }
            });
            SetFold("Character", exp);
        }



        [YarnoverEndpaperAmbrette(nameof(purpureGlissadeMetope))] private const string _varietalIntarsiaYarak = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("COURBETTE_BETELGEUSE")] private sealed class YarnoverEndpaperAmbrette : System.Attribute { public YarnoverEndpaperAmbrette(string text) { _ = text; } }
        void DrawHeadSection()
        {
            bool exp = GetFold("Head", false);
            FaceCueEditorDrawers.Section("Head", ref exp, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_headFrameSource, "Forward Source",
                    FieldTier.Basic, HeadFrameSourceSegments);



                var picked = (ProsodyHeadFrameSource)_headFrameSource.enumValueIndex;
                var prosody = target as ProsodyDriver;
                ProsodyHeadFrameSource answered = prosody != null
                    ? prosody.ResolvedHeadFrameForDisplay(out _)
                    : picked;

                if (picked == ProsodyHeadFrameSource.Custom)
                    FaceCueEditorDrawers.Field(_headOpticalFwdLocal, "Captured Forward", FieldTier.Advanced);
                else
                    DrawResolvedHeadFrame(picked, answered);






                if (picked == ProsodyHeadFrameSource.Custom
                    || answered == ProsodyHeadFrameSource.BasePose)
                {
                    FaceCueEditorDrawers.Button(
                        new GUIContent("Recapture Head Frame",
                            "Re-measure this driver's own head frame from the rig and store it under Custom. " +
                            "Use after re-parenting the head bone or swapping the rig."),
                        () =>
                        {
                            ForEachTarget(d =>
                            {
                                Undo.RecordObject(d, "Recapture Prosody Head Frame");
                                d.RecaptureHeadFrame();
                                EditorUtility.SetDirty(d);
                            });
                            serializedObject.Update();
                        },
                        height: FaceCueEditorDrawers.ButtonHeight * 1.3f);
                }

                FaceCueEditorDrawers.Field(_headFrameMode, "Frame Mode", FieldTier.DevOnly);
            });
            SetFold("Head", exp);
        }




        void DrawResolvedHeadFrame(ProsodyHeadFrameSource picked, ProsodyHeadFrameSource answered)
        {
            var prosody = target as ProsodyDriver;
            if (prosody == null) return;

            prosody.ResolvedHeadFrameForDisplay(out Vector3 fwd);
            bool derived = answered == ProsodyHeadFrameSource.BasePose;

            FaceCueEditorDrawers.HeadlessBox(() =>
                FaceCueEditorDrawers.ReadOnlyTextRow("Resolved Forward",
                    derived
                        ? "derived at runtime from the rig's pose"
                        : fwd.ToString("F4") + "  (" + answered + ")",
                    FieldTier.Basic), nested: true);

            if (picked != ProsodyHeadFrameSource.BasePose && derived)
                FaceCueEditorDrawers.InfoBox(
                    picked + " has no measured head frame on this character, so the nod falls back "
                    + "to a frame derived from the rig's current pose. Run Auto-Setup on the Eyes "
                    + "driver, or capture one here with Custom.", MessageType.Warning);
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
                    FaceCueEditorDrawers.DrawerPropertyField(_prosodyRegionProfile, new GUIContent("Prosody"));
                }, gateOn: FieldTier.Expert);
            }, gateOn: FieldTier.Expert, helpKey: "prosodydriver.composition");
            SetFold("Composition", expanded);
        }

        #endregion

        #region Helpers

        void ForEachTarget(System.Action<ProsodyDriver> action)
        {
            foreach (var o in targets)
                if (o is ProsodyDriver d) action(d);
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
