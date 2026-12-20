// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{







    [CustomPropertyDrawer(typeof(ProsodyEmphasisSettings))]
    internal class ProsodyEmphasisSettingsDrawer : PropertyDrawer
    {
        const string FoldKeyPrefix = "FaceCueDrawer.ProsodyEmphasisSettings.";

        private class PropCache
        {
            public SerializedProperty ContrastScope, WindowUnit, WindowBack, WindowForward, WindowMs;
            public SerializedProperty LoudnessDbForFull, ClipwideZForFull, DurationRatioForFull;
            public SerializedProperty EmphasisReadsSonorants;
            public SerializedProperty LoudnessWeight, DurationWeight, PitchWeight, CombineRule;
            public SerializedProperty MaxUseLoudness, MaxUseDuration, MaxUsePitch;
            public SerializedProperty MeanUseLoudness, MeanUseDuration, MeanUsePitch;
            public SerializedProperty HeadELow, HeadEHigh, HeadFloorMode, HeadMaxDipDegrees, HeadDipLeadMs, HeadAttackMs, HeadDecayMs, HeadLeadWobble, HeadLeadWobbleRangeMs;
            public SerializedProperty UseSettle, SettleStrengthForFull, SettleFloorAtFull, SettleTargetDial, SettleEaseMs, SettleRecoverMs;
            public SerializedProperty BrowELow, BrowEHigh, BrowFloorMode, BrowMaxRaise, BrowLeadMs, BrowAttackMs, BrowDecayMs, BrowRestDip, BrowRestDipAmount, BrowReboundAmount;
            public SerializedProperty BrowSpringFeel, HeadSpringFeel, HeadSpringSpeed, HeadSpringDamping, BrowSpringSpeed, BrowSpringDamping;
            public SerializedProperty BrowTopMode, BrowTopFloorMs, BrowTopLimit, BrowTopMergeGuard, BrowTopMotion;
            public SerializedProperty BrowTopSlowPeakAmount, BrowTopSlowFallAmount;
            public SerializedProperty BrowFallStretch, BrowFallStretchFromMs;
            public SerializedProperty UseQuestionHead, QuestionChinLiftDegrees, QuestionHeadTiltDegrees, QuestionEaseMs, QuestionReleaseMs, QuestionRelease;
            public SerializedProperty UseQuestionBrow, QuestionBrowRaise, QuestionBrowAsymmetric, QuestionBrowAsymRaisedFactor, QuestionBrowAsymOtherFactor, QuestionBrowRollCoordinate;
            public SerializedProperty UseWhFurrow, WhFurrowMax, WhFurrowSuppressionK;
        }


        readonly KeptPropertySets<PropCache> _kept = new KeptPropertySets<PropCache>(BuildCache);

        PropCache Cache(SerializedProperty property) => _kept.For(property);

        private static PropCache BuildCache(SerializedProperty p) => new PropCache
        {
            ContrastScope = p.FindPropertyRelative("_contrastScope"),
            WindowUnit = p.FindPropertyRelative("_windowUnit"),
            WindowBack = p.FindPropertyRelative("_windowBack"),
            WindowForward = p.FindPropertyRelative("_windowForward"),
            WindowMs = p.FindPropertyRelative("_windowMs"),
            LoudnessDbForFull = p.FindPropertyRelative("_loudnessDbForFull"),
            ClipwideZForFull = p.FindPropertyRelative("_clipwideZForFull"),
            EmphasisReadsSonorants = p.FindPropertyRelative("_emphasisReadsSonorants"),
            DurationRatioForFull = p.FindPropertyRelative("_durationRatioForFull"),
            LoudnessWeight = p.FindPropertyRelative("_loudnessWeight"),
            DurationWeight = p.FindPropertyRelative("_durationWeight"),
            PitchWeight = p.FindPropertyRelative("_pitchWeight"),
            CombineRule = p.FindPropertyRelative("_combineRule"),
            MaxUseLoudness = p.FindPropertyRelative("_maxUseLoudness"),
            MaxUseDuration = p.FindPropertyRelative("_maxUseDuration"),
            MaxUsePitch = p.FindPropertyRelative("_maxUsePitch"),
            MeanUseLoudness = p.FindPropertyRelative("_meanUseLoudness"),
            MeanUseDuration = p.FindPropertyRelative("_meanUseDuration"),
            MeanUsePitch = p.FindPropertyRelative("_meanUsePitch"),
            HeadELow = p.FindPropertyRelative("_headELow"),
            HeadEHigh = p.FindPropertyRelative("_headEHigh"),
            HeadFloorMode = p.FindPropertyRelative("_headFloorMode"),
            HeadMaxDipDegrees = p.FindPropertyRelative("_headMaxDipDegrees"),
            HeadDipLeadMs = p.FindPropertyRelative("_headDipLeadMs"),
            HeadAttackMs = p.FindPropertyRelative("_headAttackMs"),
            HeadDecayMs = p.FindPropertyRelative("_headDecayMs"),
            HeadLeadWobble = p.FindPropertyRelative("_headLeadWobble"),
            HeadLeadWobbleRangeMs = p.FindPropertyRelative("_headLeadWobbleRangeMs"),
            UseSettle = p.FindPropertyRelative("_useSettle"),
            SettleStrengthForFull = p.FindPropertyRelative("_settleStrengthForFull"),
            SettleFloorAtFull = p.FindPropertyRelative("_settleFloorAtFull"),
            SettleTargetDial = p.FindPropertyRelative("_settleTargetDial"),
            SettleEaseMs = p.FindPropertyRelative("_settleEaseMs"),
            SettleRecoverMs = p.FindPropertyRelative("_settleRecoverMs"),
            BrowELow = p.FindPropertyRelative("_browELow"),
            BrowEHigh = p.FindPropertyRelative("_browEHigh"),
            BrowFloorMode = p.FindPropertyRelative("_browFloorMode"),
            BrowMaxRaise = p.FindPropertyRelative("_browMaxRaise"),
            BrowLeadMs = p.FindPropertyRelative("_browLeadMs"),
            BrowAttackMs = p.FindPropertyRelative("_browAttackMs"),
            BrowDecayMs = p.FindPropertyRelative("_browDecayMs"),
            BrowRestDip = p.FindPropertyRelative("_browRestDip"),
            BrowRestDipAmount = p.FindPropertyRelative("_browRestDipAmount"),
            BrowReboundAmount = p.FindPropertyRelative("_browReboundAmount"),
            BrowSpringFeel = p.FindPropertyRelative("_browSpringFeel"),
            HeadSpringFeel = p.FindPropertyRelative("_headSpringFeel"),
            HeadSpringSpeed = p.FindPropertyRelative("_headSpringSpeed"),
            HeadSpringDamping = p.FindPropertyRelative("_headSpringDamping"),
            BrowSpringSpeed = p.FindPropertyRelative("_browSpringSpeed"),
            BrowSpringDamping = p.FindPropertyRelative("_browSpringDamping"),
            BrowTopMode = p.FindPropertyRelative("_browTopMode"),
            BrowTopFloorMs = p.FindPropertyRelative("_browTopFloorMs"),
            BrowTopLimit = p.FindPropertyRelative("_browTopLimit"),
            BrowTopMergeGuard = p.FindPropertyRelative("_browTopMergeGuard"),
            BrowTopMotion = p.FindPropertyRelative("_browTopMotion"),
            BrowTopSlowPeakAmount = p.FindPropertyRelative("_browTopSlowPeakAmount"),
            BrowTopSlowFallAmount = p.FindPropertyRelative("_browTopSlowFallAmount"),
            BrowFallStretch = p.FindPropertyRelative("_browFallStretch"),
            BrowFallStretchFromMs = p.FindPropertyRelative("_browFallStretchFromMs"),
            UseQuestionHead = p.FindPropertyRelative("_useQuestionHead"),
            QuestionChinLiftDegrees = p.FindPropertyRelative("_questionChinLiftDegrees"),
            QuestionHeadTiltDegrees = p.FindPropertyRelative("_questionHeadTiltDegrees"),
            QuestionEaseMs = p.FindPropertyRelative("_questionEaseMs"),
            QuestionReleaseMs = p.FindPropertyRelative("_questionReleaseMs"),
            QuestionRelease = p.FindPropertyRelative("_questionRelease"),
            UseQuestionBrow = p.FindPropertyRelative("_useQuestionBrow"),
            QuestionBrowRaise = p.FindPropertyRelative("_questionBrowRaise"),
            QuestionBrowAsymmetric = p.FindPropertyRelative("_questionBrowAsymmetric"),
            QuestionBrowAsymRaisedFactor = p.FindPropertyRelative("_questionBrowAsymRaisedFactor"),
            QuestionBrowAsymOtherFactor = p.FindPropertyRelative("_questionBrowAsymOtherFactor"),
            QuestionBrowRollCoordinate = p.FindPropertyRelative("_questionBrowRollCoordinate"),
            UseWhFurrow = p.FindPropertyRelative("_useWhFurrow"),
            WhFurrowMax = p.FindPropertyRelative("_whFurrowMax"),
            WhFurrowSuppressionK = p.FindPropertyRelative("_whFurrowSuppressionK"),
        };

        static readonly EnumSegment[] s_RestDipSegments =
        {
            new((int)BrowRestDipMode.Off,           "Off"),
            new((int)BrowRestDipMode.WhileSpeaking, "While Speaking"),
            new((int)BrowRestDipMode.Always,        "Always"),
            new((int)BrowRestDipMode.Rebound,       "Rebound"),
        };

        static readonly EnumSegment[] s_TopModeSegments =
        {
            new((int)BrowTopMode.Off,               "Off"),
            new((int)BrowTopMode.LongSyllablesOnly, "Long Syllables Only"),
            new((int)BrowTopMode.UntilSyllableEnds, "Until The Syllable Ends"),
        };

        static readonly EnumSegment[] s_TopMotionSegments =
        {
            new((int)BrowTopMotion.None,     "None"),
            new((int)BrowTopMotion.SlowPeak, "Slow Peak"),
            new((int)BrowTopMotion.SlowFall, "Slow Fall"),
        };

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            float h = FaceCueEditorDrawers.SectionHeight(Fold(property, "Emphasis", true), EmphasisSectionHeight(p));
            h += FaceCueEditorDrawers.SectionHeight(Fold(property, "Brow", true), BrowSectionHeight(p));
            h += FaceCueEditorDrawers.SectionHeight(Fold(property, "HeadDip", true), HeadDipBodyHeight(p));
            h += FaceCueEditorDrawers.SectionHeight(Fold(property, "Settle", true), SettleBodyHeight(p));
            h += FaceCueEditorDrawers.SectionHeight(Fold(property, "Question", true), QuestionBodyHeight(p));
            return h;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            var cursor = position;
            cursor.y += DrawSection(cursor, property, "Emphasis", EmphasisSectionHeight(p),
                inner => DrawEmphasisSection(inner, p), defaultExpanded: true,
                helpKey: "prosodydriver.emphasis.emphasis");
            cursor.y += DrawSection(cursor, property, "Brow", BrowSectionHeight(p),
                inner => DrawBrowSection(inner, p), defaultExpanded: true,
                helpKey: "prosodydriver.emphasis.brow");
            cursor.y += DrawSection(cursor, property, "HeadDip", HeadDipBodyHeight(p),
                inner => DrawHeadDipBody(inner, p), headerTitle: "Head Dip", defaultExpanded: true,
                helpKey: "prosodydriver.emphasis.head_dip");
            cursor.y += DrawSection(cursor, property, "Settle", SettleBodyHeight(p),
                inner => DrawSettleBody(inner, p), headerTitle: "Head Dip Settle", defaultExpanded: true,
                helpKey: "prosodydriver.emphasis.settle");
            cursor.y += DrawSection(cursor, property, "Question", QuestionBodyHeight(p),
                inner => DrawQuestionBody(inner, p), headerTitle: "Question", defaultExpanded: true,
                helpKey: "prosodydriver.emphasis.question");
        }

        float DrawSection(Rect position, SerializedProperty property, string key, float bodyHeight,
            System.Action<Rect> bodyDraw, string headerTitle = null, bool defaultExpanded = false,
            string helpKey = null)
        {
            bool expanded = Fold(property, key, defaultExpanded);
            float consumed = FaceCueEditorDrawers.Section(position, headerTitle ?? key, ref expanded, bodyHeight, bodyDraw,
                helpKey: helpKey);
            SetFold(property, key, expanded);
            return consumed;
        }

        bool Fold(SerializedProperty property, string key, bool def) =>
            FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, property.serializedObject.targetObject.GetInstanceKey(), ".", key), def);

        void SetFold(SerializedProperty property, string key, bool expanded) =>
            FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, property.serializedObject.targetObject.GetInstanceKey(), ".", key), expanded);



        [MewsJessesStedmanChokkan(_escutcheonBaggywrinkleAcroterionMalolactic)] private const string kJacquardRopesight = "The Unity Asset Store agreement you accepted is what permits your use of it.";

        private float EmphasisSectionHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.TitleHeight(null, ContrastBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, BlendBodyHeight(p), nested: true);
            return h;
        }

        private void DrawEmphasisSection(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Title(c, "Contrast", null,
                ContrastBodyHeight(p), inner => DrawContrastBody(inner, p), nested: true);
            c.y += FaceCueEditorDrawers.Title(c, "Blend", null,
                BlendBodyHeight(p), inner => DrawBlendBody(inner, p), nested: true);
        }

        private static bool UsesLocalDb(SerializedProperty scope) =>
            scope.enumValueIndex == (int)EmphasisContrastScope.Local ||
            scope.enumValueIndex == (int)EmphasisContrastScope.Both;

        private float ContrastBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ContrastScope, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.WindowUnit, FieldTier.DevOnly);
            if (p.WindowUnit.enumValueIndex == (int)EmphasisWindowUnit.Syllables)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.WindowBack, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.WindowForward, FieldTier.DevOnly);
            }
            else
                h += FaceCueEditorDrawers.FieldHeight(p.WindowMs, FieldTier.DevOnly);
            if (UsesLocalDb(p.ContrastScope))
                h += FaceCueEditorDrawers.FieldHeight(p.LoudnessDbForFull, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ClipwideZForFull, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.EmphasisReadsSonorants, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.DurationRatioForFull, FieldTier.Expert);
            return h;
        }

        private void DrawContrastBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.ContrastScope, "Contrast Scope", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.WindowUnit, "Window Unit", FieldTier.DevOnly);
            if (p.WindowUnit.enumValueIndex == (int)EmphasisWindowUnit.Syllables)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.WindowBack, "Window Back", FieldTier.DevOnly);
                c.y += FaceCueEditorDrawers.Field(c, p.WindowForward, "Window Forward", FieldTier.DevOnly);
            }
            else
                c.y += FaceCueEditorDrawers.Field(c, p.WindowMs, "Window (ms)", FieldTier.DevOnly);
            if (UsesLocalDb(p.ContrastScope))
                c.y += FaceCueEditorDrawers.Field(c, p.LoudnessDbForFull, "Louder Than Neighbours (dB)", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.ClipwideZForFull, "Above Line Average", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.EmphasisReadsSonorants, "Resonant Consonants", FieldTier.DevOnly);
            FaceCueEditorDrawers.Field(c, p.DurationRatioForFull, "Longer Than Neighbours (×)", FieldTier.Expert);
        }

        private static bool IsWeightedSum(PropCache p) =>
            p.CombineRule.enumValueIndex == (int)EmphasisCombineRule.WeightedSum;

        private static bool IsMax(PropCache p) =>
            p.CombineRule.enumValueIndex == (int)EmphasisCombineRule.Max;

        private float BlendBodyHeight(PropCache p)
        {


            float h = FaceCueEditorDrawers.FieldHeight(p.CombineRule, FieldTier.DevOnly);
            if (IsWeightedSum(p))
            {
                h += FaceCueEditorDrawers.FieldHeight(p.LoudnessWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.DurationWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.PitchWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.ReadOnlyTextRowHeight(FieldTier.DevOnly);
            }
            else
                h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.DevOnly);
            return h;
        }

        private void DrawBlendBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.CombineRule, "Combine Rule", FieldTier.DevOnly);
            if (IsWeightedSum(p))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.LoudnessWeight, "Loudness Weight", FieldTier.DevOnly);
                c.y += FaceCueEditorDrawers.Field(c, p.DurationWeight, "Duration Weight", FieldTier.DevOnly);
                c.y += FaceCueEditorDrawers.Field(c, p.PitchWeight, "Pitch Weight", FieldTier.DevOnly);
                FaceCueEditorDrawers.ReadOnlyTextRow(c, "Effective Mix", MixText(p), FieldTier.DevOnly);
            }
            else if (IsMax(p))
                DrawCueToggleRow(c, "Max Values", p.MaxUseLoudness, p.MaxUseDuration, p.MaxUsePitch);
            else
                DrawCueToggleRow(c, "Mean Values", p.MeanUseLoudness, p.MeanUseDuration, p.MeanUsePitch);
        }




        private static float DrawCueToggleRow(Rect row, string label,
            SerializedProperty loud, SerializedProperty dur, SerializedProperty pitch)
        {
            float rowH = FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.DevOnly);
            if (!FaceCueTierState.ShouldRender(FieldTier.DevOnly)) return rowH;

            float line = EditorGUIUtility.singleLineHeight;
            float cellY = row.y + Mathf.Max(0f, (rowH - line) * 0.5f);
            EditorGUI.LabelField(new Rect(row.x, cellY, EditorGUIUtility.labelWidth, line), label);

            float cellsX = row.x + EditorGUIUtility.labelWidth;
            float cellsW = Mathf.Max(0f, row.xMax - cellsX);
            float third = Mathf.Floor(cellsW / 3f);
            var c1 = new Rect(cellsX, cellY, third, line);
            var c2 = new Rect(cellsX + third, cellY, third, line);
            var c3 = new Rect(cellsX + third * 2f, cellY, cellsW - third * 2f, line);

            if (FaceCueEditorDrawers.SegmentCell(c1, "Loudness", loud.tooltip,
                    loud.boolValue, roundLeft: true, roundRight: false))
                loud.boolValue = !loud.boolValue;
            if (FaceCueEditorDrawers.SegmentCell(c2, "Duration", dur.tooltip,
                    dur.boolValue, roundLeft: false, roundRight: false))
                dur.boolValue = !dur.boolValue;
            if (FaceCueEditorDrawers.SegmentCell(c3, "Pitch", pitch.tooltip,
                    pitch.boolValue, roundLeft: false, roundRight: true))
                pitch.boolValue = !pitch.boolValue;

            return rowH;
        }



        private static string MixText(PropCache p)
        {
            float wl = Mathf.Max(0f, p.LoudnessWeight.floatValue);
            float wd = Mathf.Max(0f, p.DurationWeight.floatValue);
            float wp = Mathf.Max(0f, p.PitchWeight.floatValue);
            float sum = wl + wd + wp;
            if (sum <= 0f) return "Loudness 100% (all weights zero)";
            return FormattableString.Invariant(
                $"Loudness {wl / sum * 100f:0}%   Duration {wd / sum * 100f:0}%   Pitch {wp / sum * 100f:0}%");
        }

        [MewsJessesStedmanChokkan(kPatzerSoleraCoiffure)] private const string _escutcheonBaggywrinkleAcroterionMalolactic = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("CRINGLE_CHYPRE")] private sealed class MewsJessesStedmanChokkan : Attribute { public MewsJessesStedmanChokkan(string text) { _ = text; } }

        [MewsJessesStedmanChokkan(_sommelierHyponychium)] private const string kPatzerSoleraCoiffure = "(c) 2026 Christos Nasioutzikis.";

        private float BrowSectionHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.TitleHeight(null, RaiseBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, RestDipBodyHeight(p), nested: true);
            return h;
        }

        private void DrawBrowSection(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Title(c, "Raise", null,
                RaiseBodyHeight(p), inner => DrawRaiseBody(inner, p), nested: true);
            c.y += FaceCueEditorDrawers.Title(c, "Dip", null,
                RestDipBodyHeight(p), inner => DrawRestDipBody(inner, p), nested: true);
        }

        private float RaiseBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.BrowELow, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowEHigh, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowFloorMode, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowMaxRaise, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowLeadMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowAttackMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowDecayMs, FieldTier.Advanced);
            h += TopRowsHeight(p);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowSpringFeel, FieldTier.Advanced);
            if (p.BrowSpringFeel.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.BrowSpringSpeed, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.BrowSpringDamping, FieldTier.Advanced);
            }
            return h;
        }

        private static bool HoldsTop(PropCache p) => p.BrowTopMode.intValue != (int)BrowTopMode.Off;

        private static bool HoldsLongOnly(PropCache p) => p.BrowTopMode.intValue == (int)BrowTopMode.LongSyllablesOnly;

        private static bool DriftsUp(PropCache p) => p.BrowTopMotion.intValue == (int)BrowTopMotion.SlowPeak;

        private static bool DriftsDown(PropCache p) => p.BrowTopMotion.intValue == (int)BrowTopMotion.SlowFall;

        private static bool StretchesFall(PropCache p) => p.BrowFallStretch.floatValue > 0f;


        private static float TopRowsHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.DropdownFieldHeight(FieldTier.Advanced);
            if (!HoldsTop(p)) return h;
            if (HoldsLongOnly(p))
                h += FaceCueEditorDrawers.FieldHeight(p.BrowTopFloorMs, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowTopLimit, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowTopMergeGuard, FieldTier.Expert);
            h += FaceCueEditorDrawers.DropdownFieldHeight(FieldTier.Expert);
            if (DriftsUp(p))
                h += FaceCueEditorDrawers.FieldHeight(p.BrowTopSlowPeakAmount, FieldTier.Expert);
            if (DriftsDown(p))
                h += FaceCueEditorDrawers.FieldHeight(p.BrowTopSlowFallAmount, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowFallStretch, FieldTier.Expert);
            if (StretchesFall(p))
                h += FaceCueEditorDrawers.FieldHeight(p.BrowFallStretchFromMs, FieldTier.Expert);
            return h;
        }

        private static float DrawTopRows(Rect c, PropCache p)
        {
            float y0 = c.y;
            c.y += FaceCueEditorDrawers.EnumDropdownField(c, p.BrowTopMode, "Peak Hold", s_TopModeSegments, FieldTier.Advanced);
            if (!HoldsTop(p)) return c.y - y0;
            if (HoldsLongOnly(p))
                c.y += FaceCueEditorDrawers.Field(c, p.BrowTopFloorMs, "Long Syllable Threshold (ms)", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowTopLimit, "Limit Peak Holds", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowTopMergeGuard, "Keep Raises Apart", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.EnumDropdownField(c, p.BrowTopMotion, "Peak Drift", s_TopMotionSegments, FieldTier.Expert);
            if (DriftsUp(p))
                c.y += FaceCueEditorDrawers.Field(c, p.BrowTopSlowPeakAmount, "Slow Peak Amount (%)", FieldTier.Expert);
            if (DriftsDown(p))
                c.y += FaceCueEditorDrawers.Field(c, p.BrowTopSlowFallAmount, "Slow Fall Amount (%)", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowFallStretch, "Long-Hold Decay Stretch (%)", FieldTier.Expert);
            if (StretchesFall(p))
                c.y += FaceCueEditorDrawers.Field(c, p.BrowFallStretchFromMs, "Long-Hold Threshold (ms)", FieldTier.Expert);
            return c.y - y0;
        }

        private void DrawRaiseBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.BrowELow, "Gate (eLow)", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowEHigh, "Cap (eHigh)", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowFloorMode, "Floor Mode", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowMaxRaise, "Max Raise", FieldTier.Basic);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowLeadMs, "Lead (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowAttackMs, "Attack (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowDecayMs, "Decay (ms)", FieldTier.Advanced);
            c.y += DrawTopRows(c, p);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowSpringFeel, "Spring Feel", FieldTier.Advanced);
            if (p.BrowSpringFeel.boolValue)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.BrowSpringSpeed, "Spring Speed", FieldTier.Advanced);
                FaceCueEditorDrawers.Field(c, p.BrowSpringDamping, "Spring Damping", FieldTier.Advanced);
            }
        }

        private static bool HoldsRestDip(PropCache p) =>
            p.BrowRestDip.intValue == (int)BrowRestDipMode.WhileSpeaking || p.BrowRestDip.intValue == (int)BrowRestDipMode.Always;

        private static bool Rebounds(PropCache p) => p.BrowRestDip.intValue == (int)BrowRestDipMode.Rebound;

        private float RestDipBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.DropdownFieldHeight(FieldTier.Basic);
            if (HoldsRestDip(p))
                h += FaceCueEditorDrawers.FieldHeight(p.BrowRestDipAmount, FieldTier.Basic);
            if (Rebounds(p))
                h += FaceCueEditorDrawers.FieldHeight(p.BrowReboundAmount, FieldTier.Basic);
            return h;
        }

        private void DrawRestDipBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.EnumDropdownField(c, p.BrowRestDip, "Rest Dip", s_RestDipSegments, FieldTier.Basic);
            if (HoldsRestDip(p))
                c.y += FaceCueEditorDrawers.Field(c, p.BrowRestDipAmount, "Rest Dip Amount", FieldTier.Basic);
            if (Rebounds(p))
                FaceCueEditorDrawers.Field(c, p.BrowReboundAmount, "Rebound Amount (%)", FieldTier.Basic);
        }





        private float HeadDipBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.HeadELow, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadEHigh, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadFloorMode, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadMaxDipDegrees, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadDipLeadMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadAttackMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadDecayMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadLeadWobble, FieldTier.Expert);
            if (p.HeadLeadWobble.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.HeadLeadWobbleRangeMs, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadSpringFeel, FieldTier.Advanced);
            if (p.HeadSpringFeel.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.HeadSpringSpeed, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.HeadSpringDamping, FieldTier.Advanced);
            }
            return h;
        }

        private void DrawHeadDipBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.HeadELow, "Gate (eLow)", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.HeadEHigh, "Cap (eHigh)", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.HeadFloorMode, "Floor Mode", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.HeadMaxDipDegrees, "Max Vertical Dip (deg)", FieldTier.Basic);
            c.y += FaceCueEditorDrawers.Field(c, p.HeadDipLeadMs, "Lead (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.HeadAttackMs, "Attack (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.HeadDecayMs, "Decay (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.HeadLeadWobble, "Lead Wobble", FieldTier.Expert);
            if (p.HeadLeadWobble.boolValue)
                c.y += FaceCueEditorDrawers.Field(c, p.HeadLeadWobbleRangeMs, "Wobble Range (ms)", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.HeadSpringFeel, "Spring Feel", FieldTier.Advanced);
            if (p.HeadSpringFeel.boolValue)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.HeadSpringSpeed, "Spring Speed", FieldTier.Advanced);
                FaceCueEditorDrawers.Field(c, p.HeadSpringDamping, "Spring Damping", FieldTier.Advanced);
            }
        }





        private float SettleBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseSettle, FieldTier.Basic);
            if (!p.UseSettle.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.SettleStrengthForFull, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.SettleFloorAtFull, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.SettleTargetDial, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.SettleEaseMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.SettleRecoverMs, FieldTier.Advanced);
            return h;
        }

        private void DrawSettleBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.UseSettle, "Enable", FieldTier.Basic);
            if (!p.UseSettle.boolValue) return;
            c.y += FaceCueEditorDrawers.Field(c, p.SettleStrengthForFull, "Break Size For Full", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.SettleFloorAtFull, "Floor at Full", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.SettleTargetDial, "Rest Target", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.SettleEaseMs, "Ease (ms)", FieldTier.Advanced);
            FaceCueEditorDrawers.Field(c, p.SettleRecoverMs, "Recover (ms)", FieldTier.Advanced);
        }




        [MewsJessesStedmanChokkan(kJacquardRopesight)] private const string _sommelierHyponychium = "This may not be resold or redistributed on its own, in any form.";



        private float QuestionBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.TitleHeight(null, QuestionHeadBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, QuestionBrowBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, QuestionFurrowBodyHeight(p), nested: true);
            return h;
        }

        private void DrawQuestionBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Title(c, "Question Head Tilt & Lift", null,
                QuestionHeadBodyHeight(p), inner => DrawQuestionHeadBody(inner, p), nested: true);
            c.y += FaceCueEditorDrawers.Title(c, "Polar Question Brow Raise", null,
                QuestionBrowBodyHeight(p), inner => DrawQuestionBrowBody(inner, p), nested: true);
            c.y += FaceCueEditorDrawers.Title(c, "Wh-Question Brow Furrow", null,
                QuestionFurrowBodyHeight(p), inner => DrawQuestionFurrowBody(inner, p), nested: true);
        }

        private float QuestionHeadBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseQuestionHead, FieldTier.Basic);
            if (!p.UseQuestionHead.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.QuestionChinLiftDegrees, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.QuestionHeadTiltDegrees, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.QuestionEaseMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.QuestionReleaseMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.QuestionRelease, FieldTier.Expert);
            return h;
        }

        private void DrawQuestionHeadBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.UseQuestionHead, "Enable", FieldTier.Basic);
            if (!p.UseQuestionHead.boolValue) return;
            c.y += FaceCueEditorDrawers.Field(c, p.QuestionChinLiftDegrees, "Vertical Chin Lift (deg)", FieldTier.Basic);
            c.y += FaceCueEditorDrawers.Field(c, p.QuestionHeadTiltDegrees, "Head Tilt (deg)", FieldTier.Basic);
            c.y += FaceCueEditorDrawers.Field(c, p.QuestionEaseMs, "Ease (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.QuestionReleaseMs, "Release (ms)", FieldTier.Advanced);
            FaceCueEditorDrawers.Field(c, p.QuestionRelease, "Release", FieldTier.Expert);
        }

        private float QuestionBrowBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseQuestionBrow, FieldTier.Basic);
            if (!p.UseQuestionBrow.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.QuestionBrowRaise, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.QuestionBrowAsymmetric, FieldTier.Basic);
            if (p.QuestionBrowAsymmetric.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.QuestionBrowAsymRaisedFactor, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.QuestionBrowAsymOtherFactor, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.QuestionBrowRollCoordinate, FieldTier.Expert);
            }
            return h;
        }

        private void DrawQuestionBrowBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.UseQuestionBrow, "Enable", FieldTier.Basic);
            if (!p.UseQuestionBrow.boolValue) return;
            c.y += FaceCueEditorDrawers.Field(c, p.QuestionBrowRaise, "Raise", FieldTier.Basic);
            c.y += FaceCueEditorDrawers.Field(c, p.QuestionBrowAsymmetric, "Asymmetric", FieldTier.Basic);
            if (p.QuestionBrowAsymmetric.boolValue)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.QuestionBrowAsymRaisedFactor, "Raised Side", FieldTier.Basic);
                c.y += FaceCueEditorDrawers.Field(c, p.QuestionBrowAsymOtherFactor, "Other Side", FieldTier.Basic);
                FaceCueEditorDrawers.Field(c, p.QuestionBrowRollCoordinate, "Coordinate Side-Tilt", FieldTier.Expert);
            }
        }

        private float QuestionFurrowBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseWhFurrow, FieldTier.Basic);
            if (!p.UseWhFurrow.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.WhFurrowMax, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.WhFurrowSuppressionK, FieldTier.Expert);
            return h;
        }

        private void DrawQuestionFurrowBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.UseWhFurrow, "Enable", FieldTier.Basic);
            if (!p.UseWhFurrow.boolValue) return;
            c.y += FaceCueEditorDrawers.Field(c, p.WhFurrowMax, "Max", FieldTier.Basic);
            FaceCueEditorDrawers.Field(c, p.WhFurrowSuppressionK, "Suppression (k)", FieldTier.Expert);
        }
    }
}
#endif
