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







    [CustomEditor(typeof(EmotionDriver))]
    [CanEditMultipleObjects]
    internal partial class EmotionDriverEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.EmotionDriver.";


        SerializedProperty _verbose;


        [PuntyChoropleth(nameof(s_kibitzerCatersFianchetto))] private const string s_kettlestitchPiaffe = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";


        SerializedProperty _library;


        SerializedProperty _expressionMode;
        SerializedProperty _emotionSource;
        SerializedProperty _expressionLibrary;
        SerializedProperty _rigExpressionMap;
        SerializedProperty _solidEmotionRigMap;
        SerializedProperty _rendererGroupSelection;
        SerializedProperty _activeRendererGroupIds;

        [PuntyChoropleth(hadronBunjin)] private const string s_kibitzerCatersFianchetto = "Leave these lines in place."; [System.Diagnostics.Conditional("TRIGLYPH_TATTING_STIPE")] private sealed class PuntyChoropleth : System.Attribute { public PuntyChoropleth(string text) { _ = text; } }
        SerializedProperty _secondaryTimingStrategy;
        SerializedProperty _secondaryStaggerFraction;
        SerializedProperty _staggerRiseFromLeadIn;
        SerializedProperty _secondaryEmoteDelay;
        SerializedProperty _primaryIntensityThreshold;
        SerializedProperty _defaultRampUp;
        SerializedProperty _defaultHold;
        SerializedProperty _defaultRampDown;
        SerializedProperty _expressionRampMode;
        SerializedProperty _rampUpScalingFallback;
        SerializedProperty _rampDownScalingFallback;
        SerializedProperty _bodyScalingFallback;
        SerializedProperty _rampUpEasingOverride;
        SerializedProperty _rampDownEasingOverride;
        SerializedProperty _rampUpEasingFallback;
        SerializedProperty _rampDownEasingFallback;
        SerializedProperty _minCueDuration;


        private static readonly EnumSegment[] RepeatBlendSegments =
        {
            new EnumSegment((int)EmotionDriver.ExpressionBlendMode.Max, "Contributed Max"),
            new EnumSegment((int)EmotionDriver.ExpressionBlendMode.RequestedMax, "Requested Max"),
            new EnumSegment((int)EmotionDriver.ExpressionBlendMode.PotentialMax, "Potential Max"),
        };


        private static readonly EnumSegment[] MentalStateRepeatBlendSegments =
        {
            new EnumSegment((int)EmotionDriver.MentalStateBlendMode.SameAsFace, "Same As Face"),
            new EnumSegment((int)EmotionDriver.MentalStateBlendMode.ContributedMax, "Contributed Max"),
            new EnumSegment((int)EmotionDriver.MentalStateBlendMode.RequestedMax, "Requested Max"),
            new EnumSegment((int)EmotionDriver.MentalStateBlendMode.PotentialMax, "Potential Max"),
        };

        SerializedProperty _expressionBlend;
        SerializedProperty _emotionBlend;
        SerializedProperty _repeatBlendWithin;
        SerializedProperty _repeatBlend;
        SerializedProperty _overrideReach;
        SerializedProperty _scaleByFeltStrength;
        SerializedProperty _mentalStateEmotionBlend;
        SerializedProperty _mentalStateRepeatBlendWithin;
        SerializedProperty _mentalStateRepeatBlend;
        SerializedProperty _interruptionHandling;
        SerializedProperty _timelineExitInterruption;





        SerializedProperty _residualEnabled;
        SerializedProperty _residualVariation;
        SerializedProperty _residualVariationIntervalMin;
        SerializedProperty _residualVariationIntervalMax;
        SerializedProperty _residualFadeInTime;
        SerializedProperty _residualFadeOutTime;
        SerializedProperty _residualSilenceTimeout;
        SerializedProperty _residualHoldDuration;


        SerializedProperty _idleEnabled;
        SerializedProperty _idlePaletteData;


        SerializedProperty _cueSmoothing;
        SerializedProperty _residualSmoothing;
        SerializedProperty _ambientMoodBlendTime;


        SerializedProperty _emotionRegionProfile;
        SerializedProperty _residualRegionProfile;

        SerializedProperty _emotionPreparation;



        static readonly Dictionary<string, System.Func<object, object>> s_readers
            = new Dictionary<string, System.Func<object, object>>();

        static System.Func<object, object> GetReader(string name)
        {
            if (s_readers.TryGetValue(name, out var reader)) return reader;

            var t = typeof(EmotionDriver);
            var bf = BindingFlags.NonPublic | BindingFlags.Instance;
            var fi = t.GetField(name, bf);
            if (fi != null) reader = instance => fi.GetValue(instance);
            else
            {
                var pi = t.GetProperty(name, bf);
                reader = pi != null
                    ? instance => pi.GetValue(instance)
                    : (System.Func<object, object>)(_ => null);
            }
            s_readers[name] = reader;
            return reader;
        }

        static string ReadString(EmotionDriver d, string name)
        {
            if (d == null) return "—";
            var v = GetReader(name)(d);
            if (v == null) return "—";
            return v.ToString();
        }

        static string ReadFloat(EmotionDriver d, string name, string format)
        {
            if (d == null) return "—";
            var v = GetReader(name)(d);
            if (v is float f) return f.ToString(format, CultureInfo.InvariantCulture);
            return "—";
        }

        void OnEnable()
        {
            _verbose                      = serializedObject.FindProperty("_verbose");

            _library                  = serializedObject.FindProperty("_library");

            _expressionMode               = serializedObject.FindProperty("_emotionEnabled");
            _emotionSource                = serializedObject.FindProperty("_emotionSource");
            _expressionLibrary        = serializedObject.FindProperty("_expressionLibrary");
            _rigExpressionMap         = serializedObject.FindProperty("_rigExpressionMap");
            _solidEmotionRigMap       = serializedObject.FindProperty("_solidEmotionRigMap");
            _rendererGroupSelection              = serializedObject.FindProperty("_rendererGroupSelection");
            _activeRendererGroupIds              = serializedObject.FindProperty("_activeRendererGroupIds");

            _secondaryTimingStrategy      = serializedObject.FindProperty("_secondaryTimingStrategy");
            _secondaryStaggerFraction     = serializedObject.FindProperty("_secondaryStaggerFraction");
            _staggerRiseFromLeadIn        = serializedObject.FindProperty("_staggerRiseFromLeadIn");
            _secondaryEmoteDelay          = serializedObject.FindProperty("_secondaryEmoteDelay");
            _primaryIntensityThreshold    = serializedObject.FindProperty("_primaryIntensityThreshold");
            _defaultRampUp                = serializedObject.FindProperty("_defaultRampUp");
            _defaultHold                  = serializedObject.FindProperty("_defaultHold");
            _defaultRampDown              = serializedObject.FindProperty("_defaultRampDown");
            _expressionRampMode           = serializedObject.FindProperty("_expressionRampMode");
            _rampUpScalingFallback        = serializedObject.FindProperty("_rampUpScalingFallback");
            _rampDownScalingFallback      = serializedObject.FindProperty("_rampDownScalingFallback");
            _bodyScalingFallback          = serializedObject.FindProperty("_bodyScalingFallback");
            _rampUpEasingOverride         = serializedObject.FindProperty("_rampUpEasingOverride");
            _rampDownEasingOverride       = serializedObject.FindProperty("_rampDownEasingOverride");
            _rampUpEasingFallback         = serializedObject.FindProperty("_rampUpEasingFallback");
            _rampDownEasingFallback       = serializedObject.FindProperty("_rampDownEasingFallback");
            _minCueDuration               = serializedObject.FindProperty("_minCueDuration");
            _expressionBlend              = serializedObject.FindProperty("_expressionBlend");
            _emotionBlend                 = serializedObject.FindProperty("_emotionBlend");
            _repeatBlendWithin            = serializedObject.FindProperty("_repeatBlendWithin");
            _repeatBlend                  = serializedObject.FindProperty("_repeatBlend");
            _overrideReach                = serializedObject.FindProperty("_overrideReach");
            _scaleByFeltStrength          = serializedObject.FindProperty("_scaleByFeltStrength");
            _mentalStateEmotionBlend      = serializedObject.FindProperty("_mentalStateEmotionBlend");
            _mentalStateRepeatBlendWithin = serializedObject.FindProperty("_mentalStateRepeatBlendWithin");
            _mentalStateRepeatBlend       = serializedObject.FindProperty("_mentalStateRepeatBlend");
            _interruptionHandling         = serializedObject.FindProperty("_interruptionHandling");
            _timelineExitInterruption     = serializedObject.FindProperty("_timelineExitInterruption");

            _residualEnabled              = serializedObject.FindProperty("_residualEnabled");
            _residualVariation            = serializedObject.FindProperty("_residualVariation");
            _residualVariationIntervalMin = serializedObject.FindProperty("_residualVariationIntervalMin");
            _residualVariationIntervalMax = serializedObject.FindProperty("_residualVariationIntervalMax");
            _residualFadeInTime           = serializedObject.FindProperty("_residualFadeInTime");
            _residualFadeOutTime          = serializedObject.FindProperty("_residualFadeOutTime");
            _residualSilenceTimeout       = serializedObject.FindProperty("_residualSilenceTimeout");
            _residualHoldDuration         = serializedObject.FindProperty("_residualHoldDuration");

            _idleEnabled                  = serializedObject.FindProperty("_idleEnabled");
            _idlePaletteData              = serializedObject.FindProperty("_idlePaletteData");

            _cueSmoothing                 = serializedObject.FindProperty("_cueSmoothing");
            _residualSmoothing            = serializedObject.FindProperty("_residualSmoothing");
            _ambientMoodBlendTime         = serializedObject.FindProperty("_ambientMoodBlendTime");

            _emotionRegionProfile         = serializedObject.FindProperty("_emotionRegionProfile");
            _residualRegionProfile        = serializedObject.FindProperty("_residualRegionProfile");

            _emotionPreparation           = serializedObject.FindProperty("_emotionPreparation");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Emotion Driver",
                    "The emotions this character shows, and the mood they leave behind");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

                    DrawReferences();
                    DrawMode();
                    DrawSettings();
                    DrawComposition();
                    DrawOptimization();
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

        bool IsCueMode => _expressionMode.boolValue;




        bool IsSolidSource =>
            IsCueMode && _emotionSource.enumValueIndex == (int)EmotionDriver.EmotionSource.Solid;


        #region References

        void DrawReferences()
        {
            FaceCueEditorDrawers.Title("References", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    var emotionDriver = target as EmotionDriver;
                    var emotionBrain = emotionDriver != null ? emotionDriver.GetComponent<FaceCueBrain>() : null;


                    bool solidSource = IsSolidSource;

                    if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Emotion))
                    {
                        FaceCueEditorDrawers.Field(_library,           "Emotion Library",    FieldTier.Advanced);
                        FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                            _library, emotionBrain, RigSetupChannel.Expression,
                            "emotion library",
                            () => LibraryResolver.ResolveEmotionLibraryAsset(null), typeof(EmotionLibraryAsset), FaceCuePaths.EmotionLibraryPath);
                    }

                    if (!solidSource && FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Expression))
                    {
                        FaceCueEditorDrawers.Field(_expressionLibrary, "Expression Library", FieldTier.Advanced);
                        FaceCueOnboardingInspectorButtons.DrawLibraryAssignDefaultRow(
                            _expressionLibrary, emotionBrain, RigSetupChannel.Expression,
                            "expression library",
                            () => LibraryResolver.ResolveExpressionLibraryAsset(null), typeof(ExpressionLibraryAsset), FaceCuePaths.ExpressionLibraryPath);
                    }


                    var mapProp = solidSource ? _solidEmotionRigMap : _rigExpressionMap;
                    using (var rigMapChange = new EditorGUI.ChangeCheckScope())
                    {
                        FaceCueEditorDrawers.Field(mapProp,
                            solidSource ? "Solid Emotion Rig Map" : "Layered Emotion Rig Map", FieldTier.Basic);
                        if (rigMapChange.changed)
                        {
                            serializedObject.ApplyModifiedProperties();
                            ForEachTarget(d => d.RebuildExpressionBackend());
                        }
                    }
                    if (solidSource)
                        FaceCueOnboardingInspectorButtons.DrawChannelRow(
                            _solidEmotionRigMap, emotionBrain,
                            RigSetupChannel.Expression,
                            "solid emotion rig map", FaceCueRigMapNaming.Emotion,
                            requiresLibraryPresent: () =>
                                FaceCueOnboardingInspectorButtons.LibraryResolvesForChannel(
                                    FaceCueLibraryChannel.Emotion,
                                    () => emotionBrain != null && emotionBrain.Emotion != null
                                        ? emotionBrain.Emotion.LibraryAsset : null,
                                    () => LibraryResolver.ResolveEmotionLibraryAsset(null)));
                    else
                        FaceCueOnboardingInspectorButtons.DrawChannelRow(
                            _rigExpressionMap, emotionBrain,
                            RigSetupChannel.Expression,
                            "layered emotion rig map", FaceCueRigMapNaming.Expression,
                            requiresLibraryPresent: () =>
                                FaceCueOnboardingInspectorButtons.LibraryResolvesForChannel(
                                    FaceCueLibraryChannel.Expression,
                                    () => emotionBrain != null && emotionBrain.Emotion != null
                                        ? emotionBrain.Emotion.ExpressionLibraryAsset : null,
                                    () => LibraryResolver.ResolveExpressionLibraryAsset(null)));

                    bool expanded = GetFold("MapRenderers", false);
                    FaceCueEditorDrawers.Title("Renderer Groups", null,
                        () => FaceCueEditorDrawers.HeadlessBox(() =>
                        {
                            var driver = target as EmotionDriver;
                            if (driver != null)
                            {
                                RendererGroupPickerGUI.Draw(
                                    solidSource ? (RigMapAsset)driver.SolidRigMapAsset : driver.RigExpressionMapAsset,
                                    _rendererGroupSelection,
                                    _activeRendererGroupIds,
                                    label: null,
                                    onChanged: () => ForEachTarget(d => d.OnRendererSelectionChanged()),
                                    smrSource: driver.SmrRoot,
                                    onOpenInRigSetup: () => RigSetupWindow.OpenWithBrainToRendererGroups(
                                        driver.GetComponent<FaceCueBrain>(), RigSetupChannel.Expression),
                                    brain: driver.GetComponent<FaceCueBrain>(),
                                    driverName: "Emotion");
                            }
                        }),
                        ref expanded, withLine: false, nested: true);
                    SetFold("MapRenderers", expanded);
                }), helpKey: "emotiondriver.references");
        }

        #endregion

        #region Mode

        void DrawMode()
        {
            FaceCueEditorDrawers.Title("Mode", null, () =>
                FaceCueEditorDrawers.HeadlessBox(DrawModeBody), helpKey: "emotiondriver.mode");
        }

        void DrawModeBody()
        {
            FaceCueEditorDrawers.Field(_expressionMode, "Emotion Enabled", FieldTier.Basic);


            if (IsCueMode)
                DrawEmotionSourceRow();
        }



        void DrawEmotionSourceRow()
        {
            var segments = new List<EnumSegment>
            {
                new((int)EmotionDriver.EmotionSource.Layered, "Layered Emotions"),
                new((int)EmotionDriver.EmotionSource.Solid,   "Solid Emotions"),
            };
            using (var change = new EditorGUI.ChangeCheckScope())
            {
                FaceCueEditorDrawers.SegmentedRowField(
                    _emotionSource, "Emotion Source", FieldTier.Basic, segments);
                if (change.changed)
                {
                    serializedObject.ApplyModifiedProperties();
                    ForEachTarget(d => d.RebuildExpressionBackend());
                }
            }
        }

        #endregion

        #region Settings

        void DrawSettings()
        {

            FaceCueEditorDrawers.Title("Settings", null, () =>
                FaceCueEditorDrawers.HeadlessBox(DrawSettingsBody),
                gateOn: FieldTier.Basic);
        }

        void DrawSettingsBody()
        {
            DrawEnvelopeSection();
            DrawResidualMoodSection();
            DrawIdlePaletteSection();
            DrawOutputSmoothingSection();
        }





        void DrawEasingPair(SerializedProperty overrideProp, SerializedProperty fallbackProp,
            string overrideLabel, string fallbackLabel, bool isRampUp)
        {
            DrawEasingDropdown(overrideProp, overrideLabel, isRampUp, offersInherit: true);


            if (overrideProp.hasMultipleDifferentValues) return;
            if (!ExpressionEasing.IsInherit(overrideProp.stringValue)) return;

            DrawEasingDropdown(fallbackProp, fallbackLabel, isRampUp, offersInherit: false);
        }

        [PuntyChoropleth(nameof(s_eyassMarver))] private const string hadronBunjin = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

        [PuntyChoropleth(nameof(s_kettlestitchPiaffe))] private const string s_eyassMarver = "These sources are not to feed the training of any model without consent.";



        void DrawEasingDropdown(SerializedProperty prop, string label, bool isRampUp, bool offersInherit)
        {
            if (!FaceCueTierState.ShouldRender(FieldTier.Expert)) return;

            string current = prop.stringValue;
            string display = prop.hasMultipleDifferentValues
                ? "—"
                : ExpressionEasingMenu.PrettyName(
                    ExpressionEasing.IsInherit(current) ? ExpressionEasing.InheritName : current);



            string path = prop.propertyPath;



            using (FaceCueFieldLockState.Row(prop))
            FaceCueEditorDrawers.DropdownButtonField(label, display, () =>
            {
                var items = new List<RigSetupTextDropdown.Item>();

                if (offersInherit)
                {
                    items.Add(RigSetupTextDropdown.Item.Pick(
                        ExpressionEasingMenu.PrettyName(ExpressionEasing.InheritName),
                        ExpressionEasing.IsInherit(current),
                        () => SetEasingProperty(path, ExpressionEasing.InheritName)));
                    items.Add(RigSetupTextDropdown.Item.SeparatorRow());
                }

                ExpressionEasingMenu.AppendCurveItems(items, current, isRampUp,
                    picked => SetEasingProperty(path, picked));

                RigSetupTextDropdown.Show(
                    GUIUtility.GUIToScreenRect(FaceCueEditorDrawers.LastDropdownActivatorRect),
                    items);
            }, FieldTier.Expert, tooltip: prop.tooltip);
        }

        void SetEasingProperty(string propertyPath, string value)
        {
            SerializedProperty prop = serializedObject.FindProperty(propertyPath);
            if (prop == null) return;
            prop.stringValue = value;
            serializedObject.ApplyModifiedProperties();
            Repaint();
        }

        void DrawEnvelopeSection()
        {
            bool expanded = GetFold("Envelope", false);



            FaceCueEditorDrawers.Section("Envelope", ref expanded, () =>
            {
                FaceCueEditorDrawers.Title("Arrival Order",
                    "Which expressions land first, and how far behind the rest follow.", () =>
                {
                    FaceCueEditorDrawers.Field(_secondaryTimingStrategy, "Secondary Stagger", FieldTier.Expert);



                    var strategy = (EmotionDriver.SecondaryTimingStrategy)_secondaryTimingStrategy.enumValueIndex;
                    if (strategy == EmotionDriver.SecondaryTimingStrategy.Proportional)
                    {
                        FaceCueEditorDrawers.Field(_secondaryStaggerFraction, "Stagger Fraction", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_staggerRiseFromLeadIn, "Stagger Rise From Lead-In", FieldTier.DevOnly);
                    }
                    else if (strategy == EmotionDriver.SecondaryTimingStrategy.TimeAbsolute)
                        FaceCueEditorDrawers.Field(_secondaryEmoteDelay, "Secondary Emote Delay", FieldTier.Expert);

                    FaceCueEditorDrawers.Field(_primaryIntensityThreshold, "Primary Intensity Threshold", FieldTier.DevOnly);
                }, withLine: false, nested: true, gateOn: FieldTier.Expert);

                FaceCueEditorDrawers.Title("Timing",
                    "How long an expression takes to arrive, hold, and leave.", () =>
                {
                    FaceCueEditorDrawers.Field(_defaultRampUp,      "Default Ramp Up",      FieldTier.Expert);
                    FaceCueEditorDrawers.Field(_defaultHold,        "Default Hold",         FieldTier.Advanced);
                    FaceCueEditorDrawers.Field(_defaultRampDown,    "Default Ramp Down",    FieldTier.Expert);
                    FaceCueEditorDrawers.Field(_expressionRampMode, "Expression Ramp Mode", FieldTier.Expert);




                    FaceCueEditorDrawers.Field(_rampUpScalingFallback,   "Rise Scaling",   FieldTier.Expert);
                    FaceCueEditorDrawers.Field(_rampDownScalingFallback, "Fall Scaling",   FieldTier.Expert);
                    FaceCueEditorDrawers.Field(_bodyScalingFallback,     "Hold Scaling",   FieldTier.Expert);

                    FaceCueEditorDrawers.Field(_minCueDuration,     "Minimum Hold",         FieldTier.Expert);
                }, withLine: false, nested: true, gateOn: FieldTier.Advanced);

                FaceCueEditorDrawers.Title("Curves",
                    "The curve a rise and a fall travel, rather than a flat rate.", () =>
                {
                    DrawEasingPair(_rampUpEasingOverride, _rampUpEasingFallback,
                        "Rise Curve", "Rise Curve Fallback", isRampUp: true);
                    DrawEasingPair(_rampDownEasingOverride, _rampDownEasingFallback,
                        "Fall Curve", "Fall Curve Fallback", isRampUp: false);
                }, withLine: false, nested: true, gateOn: FieldTier.Expert);

                FaceCueEditorDrawers.Title("Interruption",
                    "What becomes of an emotion cut short before the thing playing it has finished.", () =>
                {
                    FaceCueEditorDrawers.Field(_interruptionHandling, "Handling", FieldTier.Expert);





                    var handling = (EmotionDriver.InterruptionHandling)_interruptionHandling.enumValueIndex;
                    if (handling == EmotionDriver.InterruptionHandling.Custom)
                        FaceCueEditorDrawers.Field(_timelineExitInterruption, "Timeline Clip", FieldTier.Expert);
                }, withLine: false, nested: true, gateOn: FieldTier.Expert);





                FaceCueEditorDrawers.Field(_expressionBlend, "Expression Blend", FieldTier.Expert);
                FaceCueEditorDrawers.Field(_emotionBlend, "Emotion Blend", FieldTier.Expert);
                FaceCueEditorDrawers.EnumDropdownField(_repeatBlendWithin, "Repeat Blend Within",
                    RepeatBlendSegments, FieldTier.Expert);
                FaceCueEditorDrawers.EnumDropdownField(_repeatBlend, "Repeat Blend Between",
                    RepeatBlendSegments, FieldTier.Expert);
                FaceCueEditorDrawers.Field(_overrideReach, "Override Reach", FieldTier.Expert);



                FaceCueEditorDrawers.Title("Mental State",
                    "How the emotions playing count toward how worked up the character is.", () =>
                {
                    FaceCueEditorDrawers.Field(_scaleByFeltStrength, "Scale By Felt Strength", FieldTier.Expert);
                    FaceCueEditorDrawers.Field(_mentalStateEmotionBlend, "Emotion Blend", FieldTier.Expert);
                    FaceCueEditorDrawers.EnumDropdownField(_mentalStateRepeatBlendWithin, "Repeat Blend Within",
                        MentalStateRepeatBlendSegments, FieldTier.Expert);
                    FaceCueEditorDrawers.EnumDropdownField(_mentalStateRepeatBlend, "Repeat Blend Between",
                        MentalStateRepeatBlendSegments, FieldTier.Expert);
                }, withLine: false, nested: true, gateOn: FieldTier.Expert);
            }, gateOn: FieldTier.Expert, helpKey: "emotiondriver.envelope");
            SetFold("Envelope", expanded);
        }

        void DrawResidualMoodSection()
        {
            bool expanded = GetFold("ResidualMood", false);
            FaceCueEditorDrawers.Section("Residual Mood", ref expanded, () =>
            {
                using (new EditorGUI.DisabledScope(!IsCueMode))
                {
                    FaceCueEditorDrawers.Field(_residualEnabled, "Enable Residual Mood", FieldTier.Basic);
                    using (new EditorGUI.DisabledScope(!_residualEnabled.boolValue))
                    {
                        FaceCueEditorDrawers.Field(_residualVariation,            "Variation",                 FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_residualVariationIntervalMin, "Variation Interval Min",    FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_residualVariationIntervalMax, "Variation Interval Max",    FieldTier.Expert);
                        FaceCueEditorDrawers.Field(_residualFadeInTime,           "Fade In Time",              FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_residualFadeOutTime,          "Fade Out Time",             FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_residualSilenceTimeout,       "Silence Timeout",           FieldTier.Basic);
                        using (new EditorGUI.DisabledScope(!_residualSilenceTimeout.boolValue))
                            FaceCueEditorDrawers.Field(_residualHoldDuration,     "Hold Duration",             FieldTier.Basic);
                    }
                }
            }, gateOn: FieldTier.Basic, helpKey: "emotiondriver.residual_mood");
            SetFold("ResidualMood", expanded);
        }

        void DrawIdlePaletteSection()
        {
            bool expanded = GetFold("IdlePalette", false);
            FaceCueEditorDrawers.Section("Idle Demeanor", ref expanded, () =>
            {
                using (new EditorGUI.DisabledScope(!IsCueMode))
                {
                    FaceCueEditorDrawers.Field(_idleEnabled, "Enable Idle Demeanor", FieldTier.Basic);
                    using (new EditorGUI.DisabledScope(!_idleEnabled.boolValue))
                    {
                        FaceCueEditorDrawers.DrawerPropertyField(_idlePaletteData, new GUIContent("Idle Demeanor Palette"));
                    }
                }
            }, gateOn: FieldTier.Basic, helpKey: "emotiondriver.idle_demeanor");
            SetFold("IdlePalette", expanded);
        }

        void DrawOutputSmoothingSection()
        {
            bool expanded = GetFold("OutputSmoothing", false);
            FaceCueEditorDrawers.Section("Output Smoothing", ref expanded, () =>
            {
                using (new EditorGUI.DisabledScope(!IsCueMode))
                {
                    FaceCueEditorDrawers.Title("Cue", null, () =>
                        FaceCueEditorDrawers.DrawerPropertyField(_cueSmoothing, GUIContent.none),
                        gateOn: FieldTier.Basic, tooltip: _cueSmoothing?.tooltip);


                    FaceCueEditorDrawers.Title("Residual", null, () =>
                    {
                        FaceCueEditorDrawers.DrawerPropertyField(_residualSmoothing, GUIContent.none);

                        FaceCueEditorDrawers.HeadlessBox(() =>
                            FaceCueEditorDrawers.Field(_ambientMoodBlendTime, "Mood Change Blend", FieldTier.Advanced),
                            gateOn: FieldTier.Advanced);
                    }, gateOn: FieldTier.Basic, tooltip: _residualSmoothing?.tooltip);
                }
            }, gateOn: FieldTier.Basic, helpKey: "emotiondriver.output_smoothing");
            SetFold("OutputSmoothing", expanded);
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
                    FaceCueEditorDrawers.DrawerPropertyField(_emotionRegionProfile,
                        new GUIContent("Emotion"));

                    using (new EditorGUI.DisabledScope(!IsCueMode))
                    {
                        FaceCueEditorDrawers.DrawerPropertyField(_residualRegionProfile,
                            new GUIContent("Residual"));
                    }
                }, gateOn: FieldTier.Expert);
            }, gateOn: FieldTier.Expert, helpKey: "emotiondriver.composition");
            SetFold("Composition", expanded);
        }

        #endregion

        #region Optimization

        void DrawOptimization()
        {

            if (_emotionPreparation == null) return;
            bool expanded = GetFold("Optimization", false);
            FaceCueEditorDrawers.Section("Optimization", ref expanded, () =>
            {
                FaceCueEditorDrawers.Title("Emotion Setup", null, () =>
                {
                    FaceCueEditorDrawers.Field(_emotionPreparation, "Prepare Emotions", FieldTier.Expert);
                }, gateOn: FieldTier.Expert);
            }, gateOn: FieldTier.Expert, helpKey: "emotiondriver.optimization");
            SetFold("Optimization", expanded);
        }

        #endregion

        #region Controls

        void DrawControls()
        {
            bool expanded = GetFold("Controls", false);
            FaceCueEditorDrawers.Section("Controls", ref expanded, () =>
            {
                FaceCueEditorDrawers.Button("Clear Cache",
                    () => ForEachTarget(d => d.ClearCueCache()));
            }, gateOn: FieldTier.Expert, helpKey: "emotiondriver.controls");
            SetFold("Controls", expanded);
        }

        void ForEachTarget(System.Action<EmotionDriver> action)
        {
            foreach (var o in targets)
                if (o is EmotionDriver d) action(d);
        }

        #endregion

        #region Internal Status

        void DrawInternalStatus()
        {
            bool expanded = GetFold("InternalStatus", false);
            FaceCueEditorDrawers.Section("Internal Status", ref expanded, () =>
            {
                var d = target as EmotionDriver;
                if (d == null) return;

                FaceCueEditorDrawers.ReadOnlyTextRow("Active Clip ID",     ReadString(d, "_activeClipId"),            FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Is Playing",         ReadString(d, "_isPlaying"),               FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Has Cue Data",       ReadString(d, "HasCueData"),               FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Total Cues",         ReadString(d, "TotalCues"),                FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Active Cues",        ReadString(d, "ActiveCueCount"),           FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Cue Sources",        ReadString(d, "RegisteredSourceCount"),    FieldTier.DevOnly);
                FaceCueEditorDrawers.ReadOnlyTextRow("Strongest Emotion",   ReadString(d, "_dominantEmotionDisplay"),   FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Strongest Intensity", ReadFloat (d, "_dominantIntensityDisplay", "F2"), FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Audio Time",         ReadFloat (d, "AudioTime", "F2"),          FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Library Loaded",     ReadString(d, "LibraryLoaded"),            FieldTier.DevOnly);
                FaceCueEditorDrawers.ReadOnlyTextRow("Library ID",         ReadString(d, "LibraryId"),                FieldTier.DevOnly);
                FaceCueEditorDrawers.ReadOnlyTextRow("Cached Cues",        ReadString(d, "CachedCueCount"),           FieldTier.DevOnly);


                FaceCueEditorDrawers.ReadOnlyTextRow("Accumulating Idle",
                    d.IsAccumulatingIdleSuppressed
                        ? "suppressed  (residual mood held)"
                        : "free",
                    FieldTier.DevOnly);
                FaceCueEditorDrawers.ReadOnlyTextRow("Residual Emotion",   ReadString(d, "ResidualEmotionDisplay"),   FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Residual Intensity", ReadFloat (d, "ResidualIntensityDisplay", "F2"), FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Idle Demeanor Palette", ReadString(d, "IdlePaletteDisplay"),     FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Idle Emotion",       ReadString(d, "IdleEmotionDisplay"),       FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Idle Fading",        ReadString(d, "IdleFadingDisplay"),        FieldTier.Expert);

                FaceCueEditorDrawers.Title("Emotion Layers", null, () => DrawEmotionLayers(d),
                    gateOn: FieldTier.Expert);
            }, gateOn: FieldTier.Expert, helpKey: "emotiondriver.internal_status");
            SetFold("InternalStatus", expanded);
        }


        readonly EmotionLayerReadout _layerReadout = new EmotionLayerReadout();

        void DrawEmotionLayers(EmotionDriver d)
        {
            d.ReadLayers(_layerReadout);
            var r = _layerReadout;

            FaceCueEditorDrawers.ReadOnlyTextRow("Emotion", EmotionLayerReadoutText.Drive(r) ?? "Running", FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Residual Mood",
                EmotionLayerReadoutText.Layer(r.ResidualMood, EmotionLayerReadoutText.LayerKind.ResidualMood), FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Idle Demeanor",
                EmotionLayerReadoutText.Layer(r.Idle, EmotionLayerReadoutText.LayerKind.Idle), FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Listening",
                EmotionLayerReadoutText.Layer(r.Listening, EmotionLayerReadoutText.LayerKind.Demeanor), FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Awaiting Response",
                EmotionLayerReadoutText.Layer(r.AwaitingResponse, EmotionLayerReadoutText.LayerKind.Demeanor), FieldTier.Expert);

            if (r.Sources.Count == 0)
                FaceCueEditorDrawers.ReadOnlyTextRow("Playing", "Nothing", FieldTier.Expert);
            for (int i = 0; i < r.Sources.Count; i++)
            {
                var source = r.Sources[i];
                FaceCueEditorDrawers.ReadOnlyTextRow(EmotionLayerReadoutText.SourceLabel(source),
                    EmotionLayerReadoutText.Source(source), FieldTier.Expert);
            }

            FaceCueEditorDrawers.ReadOnlyTextRow("Cue Output", EmotionLayerReadoutText.Channel(r.EmotionChannel), FieldTier.Expert);
            FaceCueEditorDrawers.ReadOnlyTextRow("Residual Output", EmotionLayerReadoutText.Channel(r.AmbientChannel), FieldTier.Expert);
        }

        public override bool RequiresConstantRepaint()
        {


            if (!Application.isPlaying) return false;
            var d = target as EmotionDriver;
            if (d == null || !FaceCueEditorDrawers.IsComponentExpanded(d) || !GetFold("InternalStatus", false))
                return false;
            if (d.IsPlaying) return true;

            d.ReadLayers(_layerReadout);
            var r = _layerReadout;
            return r.Sources.Count > 0
                || r.ResidualMood.Phase != EmotionLayerPhase.Off
                || r.Idle.Phase != EmotionLayerPhase.Off
                || r.Listening.Phase != EmotionLayerPhase.Off
                || r.AwaitingResponse.Phase != EmotionLayerPhase.Off;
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
