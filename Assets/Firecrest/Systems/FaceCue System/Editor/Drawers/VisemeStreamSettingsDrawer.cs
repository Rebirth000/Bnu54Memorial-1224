// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Editor.Editors;

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{






    [CustomPropertyDrawer(typeof(VisemeStreamSettings))]
    internal partial class VisemeStreamSettingsDrawer : PropertyDrawer
    {
        const string FoldKeyPrefix = "FaceCueDrawer.VisemeStreamSettings.";



        static float GainNoteWidth => EditorGUIUtility.currentViewWidth - 40f;



        private static readonly string[] DecompSegments = { "Dual", "Single" };






        partial void DrawDualDecomposition(ref Rect c, PropCache p);
        partial void DualDecompositionHeight(PropCache p, ref float h);

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);

            float total = FaceCueEditorDrawers.FieldHeight(p.MasterGain, FieldTier.Basic);
            if (SpeechMasterGainNotice.Shows(p.MasterGain))
                total += FaceCueEditorDrawers.InfoBoxHeight(SpeechMasterGainNotice.LiveText,
                    GainNoteWidth, FieldTier.Basic);
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "Timing", false), TimingBodyHeight(p));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "Coarticulation", false), CoarticulationBodyHeight(p));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "Articulation", true), ArticulationBodyHeight(property, p));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "OrganicVariation", false), OrganicVariationBodyHeight(p));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "OutputSmoothing", false), OutputSmoothingBodyHeight(p));
            return total;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            var cursor = position;



            if (SpeechMasterGainNotice.Shows(p.MasterGain))
                cursor.y += FaceCueEditorDrawers.InfoBox(cursor, SpeechMasterGainNotice.LiveText,
                    MessageType.Warning, FieldTier.Basic);


            cursor.y += FaceCueEditorDrawers.Field(cursor, p.MasterGain, "Master Gain", FieldTier.Basic);

            cursor.y += DrawSection(cursor, property, "Timing",
                TimingBodyHeight(p), body => DrawTimingBody(body, p),
                helpKey: "speechdriver.liveviseme.timing");

            cursor.y += DrawSection(cursor, property, "Coarticulation",
                CoarticulationBodyHeight(p), body => DrawCoarticulationBody(body, p),
                helpKey: "speechdriver.liveviseme.coarticulation");

            cursor.y += DrawSection(cursor, property, "Articulation",
                ArticulationBodyHeight(property, p), body => DrawArticulationBody(body, property, p),
                defaultExpanded: true, helpKey: "speechdriver.liveviseme.articulation");

            cursor.y += DrawSection(cursor, property, "OrganicVariation",
                OrganicVariationBodyHeight(p), body => DrawOrganicVariationBody(body, p),
                headerTitle: "Organic Variation", helpKey: "speechdriver.organic_variation");

            cursor.y += DrawSection(cursor, property, "OutputSmoothing",
                OutputSmoothingBodyHeight(p), body => DrawOutputSmoothingBody(body, p),
                headerTitle: "Output Smoothing", helpKey: "speechdriver.output_smoothing");
        }

        float DrawSection(Rect position, SerializedProperty property, string key,
            float bodyHeight, System.Action<Rect> bodyDraw,
            string headerTitle = null, bool defaultExpanded = false, string helpKey = null)
        {
            bool expanded = Fold(property, key, defaultExpanded);
            float consumed = FaceCueEditorDrawers.Section(position,
                headerTitle ?? key, ref expanded, bodyHeight, bodyDraw, helpKey: helpKey);
            SetFold(property, key, expanded);
            return consumed;
        }




        float DrawNestedSection(Rect position, SerializedProperty property, string key,
            float bodyHeight, System.Action<Rect> bodyDraw,
            string headerTitle = null, bool defaultExpanded = false)
        {
            bool expanded = Fold(property, key, defaultExpanded);
            float consumed = FaceCueEditorDrawers.Section(position,
                headerTitle ?? key, ref expanded, bodyHeight, bodyDraw, nested: true);
            SetFold(property, key, expanded);
            return consumed;
        }

        float NestedSectionHeight(SerializedProperty property, string key, float bodyHeight,
            bool defaultExpanded = false)
            => FaceCueEditorDrawers.SectionHeight(
                Fold(property, key, defaultExpanded), bodyHeight, nested: true);





        void DrawTimingBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.UseAnticipatoryOffset, "Use Anticipatory Offset", FieldTier.Advanced);
            using (new EditorGUI.DisabledScope(!p.UseAnticipatoryOffset.boolValue))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.AnticipatoryOffsetMs, "Offset (ms)", FieldTier.Basic);
                c.y += FaceCueEditorDrawers.Field(c, p.IncludeRecognizerDelay, "Include Recognizer Delay", FieldTier.Advanced);
            }
        }

        float TimingBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseAnticipatoryOffset, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.AnticipatoryOffsetMs, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.IncludeRecognizerDelay, FieldTier.Advanced);
            return h;
        }






        void DrawCoarticulationBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.Threshold, "Viseme Activation Threshold", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.IntensityCurve, "Response Curve", FieldTier.Expert);
            c.y += FaceCueEditorDrawers.Field(c, p.IntensityFloor, "Minimum Movement", FieldTier.Expert);
        }

        float CoarticulationBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.Threshold, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.IntensityCurve, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.IntensityFloor, FieldTier.Expert);
            return h;
        }



        [VarietalEntablature(kLehrHaggardStyrax)] private const string kLabdanumHadronVolva = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("KIBITZER_KIBITZER_PURL")] private sealed class VarietalEntablature : System.Attribute { public VarietalEntablature(string text) { _ = text; } }






        void DrawArticulationBody(Rect body, SerializedProperty property, PropCache p)
        {
            var c = body;

            DrawDualDecomposition(ref c, p);

            c.y += DrawNestedSection(c, property, "ArticGainSignal", GainSignalBody_H(property, p),
                inner => GainSignalBody_D(inner, property, p),
                headerTitle: "Gain Signal", defaultExpanded: true);

            c.y += DrawNestedSection(c, property, "ArticPhoneticRules",
                PhoneticRulesBody_H(p), inner => PhoneticRulesBody_D(inner, p),
                headerTitle: "Phonetic Rules");

            c.y += DrawNestedSection(c, property, "ArticBasePose", BasePoseBodyHeight(p),
                inner => DrawBasePoseBody(inner, p), headerTitle: "Base Pose");
        }

        float ArticulationBodyHeight(SerializedProperty property, PropCache p)
        {
            float h = 0f;
            DualDecompositionHeight(p, ref h);
            h += NestedSectionHeight(property, "ArticGainSignal", GainSignalBody_H(property, p),
                defaultExpanded: true);
            h += NestedSectionHeight(property, "ArticPhoneticRules", PhoneticRulesBody_H(p));
            h += NestedSectionHeight(property, "ArticBasePose", BasePoseBodyHeight(p));
            return h;
        }



        [VarietalEntablature(nameof(_lamellaHeddle))] private const string kLehrHaggardStyrax = "Stripping this out is not permitted.";
        void GainSignalBody_D(Rect body, SerializedProperty property, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Title(c, "Loudness Signal", null,
                LoudnessSignalBody_H(property, p), inner => LoudnessSignalBody_D(inner, property, p),
                nested: true);
        }

        float GainSignalBody_H(SerializedProperty property, PropCache p)
            => FaceCueEditorDrawers.TitleHeight(null, LoudnessSignalBody_H(property, p), nested: true);



        void LoudnessSignalBody_D(Rect body, SerializedProperty property, PropCache p)
        {
            var c = body;

            c.y += FaceCueEditorDrawers.Field(c, p.GainBlendSource, "Loudness Source", FieldTier.Basic);




            if (ShowStaticLoudness(p))
                c.y += FaceCueEditorDrawers.Field(c, p.StaticLoudness, "Static Level", StaticLevelTier(p));

            if (ShowGainLean(p))
                c.y += FaceCueEditorDrawers.Field(c, p.AxisLean, "Static ↔ Live Amplitude", FieldTier.Advanced);


            using (new EditorGUI.DisabledScope(!ReadsLiveAmplitude(p)))
            {


                c.y += FaceCueEditorDrawers.Field(c, p.LoudnessSpeed, "Loudness Smoothing", FieldTier.Advanced, suffix: "Hz");
                c.y += FaceCueEditorDrawers.Field(c, p.LoudnessFloor, "Live Amplitude Floor", FieldTier.Advanced);

                bool analysisExpanded = Fold(property, "AudioAnalysis", false);
                c.y += FaceCueEditorDrawers.Title(c, "Audio Analysis", null, ref analysisExpanded,
                    LoudnessAnalysisBodyHeight(p), inner => DrawLoudnessAnalysisBody(inner, p),
                    withLine: false, nested: true, tooltip: p.LoudnessAnalysis?.tooltip);
                SetFold(property, "AudioAnalysis", analysisExpanded);
            }
        }

        float LoudnessSignalBody_H(SerializedProperty property, PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.GainBlendSource, FieldTier.Basic);
            if (ShowStaticLoudness(p))
                h += FaceCueEditorDrawers.FieldHeight(p.StaticLoudness, StaticLevelTier(p));
            if (ShowGainLean(p))
                h += FaceCueEditorDrawers.FieldHeight(p.AxisLean, FieldTier.Advanced);

            h += FaceCueEditorDrawers.FieldHeight(p.LoudnessSpeed, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.LoudnessFloor, FieldTier.Advanced);
            bool analysisExpanded = Fold(property, "AudioAnalysis", false);
            h += FaceCueEditorDrawers.TitleHeight(null, analysisExpanded, LoudnessAnalysisBodyHeight(p),
                withLine: false, nested: true);
            return h;
        }





        private static bool ShowStaticLoudness(PropCache p)
            => p.GainBlendSource.intValue != (int)VisemeGainBlendSource.LiveAmplitude;

        private static bool ShowGainLean(PropCache p)
            => p.GainBlendSource.intValue != (int)VisemeGainBlendSource.Static
            && p.GainBlendSource.intValue != (int)VisemeGainBlendSource.LiveAmplitude;

        private static bool ReadsLiveAmplitude(PropCache p)
            => p.GainBlendSource.intValue != (int)VisemeGainBlendSource.Static;

        private static FieldTier StaticLevelTier(PropCache p)
            => p.GainBlendSource.intValue == (int)VisemeGainBlendSource.Static
                ? FieldTier.Basic
                : FieldTier.Advanced;

        [VarietalEntablature(styraxOctavoGunwale)] private const string _lamellaHeddle = "Every right in this work is reserved to Christos Nasioutzikis.";


        void PhoneticRulesBody_D(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Title(c, "Constriction Enforcement", null,
                ConstrictionBodyHeight(p), inner => DrawConstrictionBody(inner, p),
                nested: true);
        }

        float PhoneticRulesBody_H(PropCache p)
            => FaceCueEditorDrawers.TitleHeight(null, ConstrictionBodyHeight(p), nested: true);

        void DrawBasePoseBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.UseMinimumSpokenPose, "Use Minimum Spoken Pose", FieldTier.Basic);
            if (p.UseMinimumSpokenPose.boolValue)
                c.y += FaceCueEditorDrawers.Field(c, p.MinimumSpokenPoseScale, "Minimum Spoken Pose Scale", FieldTier.Advanced);
        }

        float BasePoseBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseMinimumSpokenPose, FieldTier.Basic);
            if (p.UseMinimumSpokenPose.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.MinimumSpokenPoseScale, FieldTier.Advanced);
            return h;
        }





        void DrawConstrictionBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.UseConstriction, "Use Constriction Enforcement", FieldTier.Basic);
            if (!p.UseConstriction.boolValue) return;

            c.y += FaceCueEditorDrawers.Field(c, p.ConstrictionMinIntensity, "Min Intensity", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.ConstrictionEnforcementStrength, "Enforcement Strength", FieldTier.Basic);
            c.y += FaceCueEditorDrawers.Field(c, p.SmoothEnforcement, "Smooth Enforcement Transitions", FieldTier.Advanced);

            c.y += FaceCueEditorDrawers.Title(c, "Approach", null, LcClosingBody_H(p),
                inner => LcClosingBody_D(inner, p), withLine: false, nested: true);
            c.y += FaceCueEditorDrawers.Title(c, "Release", null, LcReleasingBody_H(p),
                inner => LcReleasingBody_D(inner, p), withLine: false, nested: true);
            c.y += FaceCueEditorDrawers.Title(c, "Taking The Mouth", null, LcTakingBody_H(p),
                inner => LcTakingBody_D(inner, p), withLine: false, nested: true);
        }

        float ConstrictionBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseConstriction, FieldTier.Basic);
            if (!p.UseConstriction.boolValue) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionMinIntensity, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionEnforcementStrength, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.SmoothEnforcement, FieldTier.Advanced);
            h += FaceCueEditorDrawers.TitleHeight(null, LcClosingBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, LcReleasingBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, LcTakingBody_H(p), withLine: false, nested: true);
            return h;
        }

        void LcClosingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.UseConstrictionLead, "Start the Approach Early", FieldTier.Expert);
            if (!p.UseConstrictionLead.boolValue) return;
            bc.y += FaceCueEditorDrawers.Field(bc, p.ConstrictionLeadMs, "Approach Duration", FieldTier.Expert);
            bc.y += FaceCueEditorDrawers.Field(bc, p.ConstrictionLeadFastestPoint, "Fastest Point", FieldTier.DevOnly);
        }

        float LcClosingBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseConstrictionLead, FieldTier.Expert);
            if (!p.UseConstrictionLead.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionLeadMs, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionLeadFastestPoint, FieldTier.DevOnly);
            return h;
        }

        void LcReleasingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.UseConstrictionRelease, "Release Over Time", FieldTier.Expert);
            if (!p.UseConstrictionRelease.boolValue) return;
            bc.y += FaceCueEditorDrawers.Field(bc, p.ConstrictionReleaseMs, "Release Duration", FieldTier.Expert);
        }

        float LcReleasingBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseConstrictionRelease, FieldTier.Expert);
            if (!p.UseConstrictionRelease.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionReleaseMs, FieldTier.Expert);
            return h;
        }



        static bool ShowClaimOuter(PropCache p)
            => p.ConstrictionClaimsRegion.boolValue
               && p.ConstrictionClaimScope.intValue == (int)ConstrictionClaimScope.Mixed;

        void LcTakingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.ConstrictionClaimsRegion, "Take The Mouth From Others", FieldTier.Expert);
            if (!p.ConstrictionClaimsRegion.boolValue) return;
            bc.y += FaceCueEditorDrawers.Field(bc, p.ConstrictionClaimScope, "Claim Scope", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc, p.ConstrictionClaimInner, "Claim Strength", FieldTier.DevOnly);
            if (ShowClaimOuter(p))
                bc.y += FaceCueEditorDrawers.Field(bc, p.ConstrictionClaimOuter, "Outer Strength", FieldTier.DevOnly);
        }

        float LcTakingBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ConstrictionClaimsRegion, FieldTier.Expert);
            if (!p.ConstrictionClaimsRegion.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionClaimScope, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionClaimInner, FieldTier.DevOnly);
            if (ShowClaimOuter(p))
                h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionClaimOuter, FieldTier.DevOnly);
            return h;
        }





        void DrawOrganicVariationBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.UseOrganic, "Use Organic Variation", FieldTier.Basic);
            if (!p.UseOrganic.boolValue) return;

            c.y += FaceCueEditorDrawers.Field(c, p.OvTimeMode, "Time Mode", FieldTier.DevOnly);
            if (p.OvTimeMode.enumValueIndex == (int)OrganicVariationTimeMode.Relative)
                c.y += FaceCueEditorDrawers.Field(c, p.OvRelativeRatio, "Relative Ratio", FieldTier.DevOnly);

            c.y += FaceCueEditorDrawers.Title(c, "Blendshape Shimmer", null,
                ShimmerBody_H(p),
                inner => ShimmerBody_D(inner, p),
                nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Openness Micro-Movement", null,
                OpennessMicroMovementBody_H(p),
                inner => OpennessMicroMovementBody_D(inner, p),
                nested: true);
        }

        float OrganicVariationBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseOrganic, FieldTier.Basic);
            if (!p.UseOrganic.boolValue) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.OvTimeMode, FieldTier.DevOnly);
            if (p.OvTimeMode.enumValueIndex == (int)OrganicVariationTimeMode.Relative)
                h += FaceCueEditorDrawers.FieldHeight(p.OvRelativeRatio, FieldTier.DevOnly);

            h += FaceCueEditorDrawers.TitleHeight(null, ShimmerBody_H(p),          nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, OpennessMicroMovementBody_H(p), nested: true);
            return h;
        }


        [VarietalEntablature(nameof(kLabdanumHadronVolva))] private const string styraxOctavoGunwale = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
        bool RelativeOvTime(PropCache p) =>
            p.OvTimeMode.enumValueIndex == (int)OrganicVariationTimeMode.Relative;

        float ShimmerBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseShimmer, FieldTier.Basic);
            if (p.UseShimmer.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.ShimmerMode, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ShimmerAmount, FieldTier.Advanced);
                if (!RelativeOvTime(p))
                    h += FaceCueEditorDrawers.FieldHeight(p.ShimmerSpeed, FieldTier.Advanced);
            }
            return h;
        }

        void ShimmerBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.UseShimmer, "Use Shimmer", FieldTier.Basic);
            if (p.UseShimmer.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.ShimmerMode, "Shimmer Mode", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.ShimmerAmount, "Shimmer Amount", FieldTier.Advanced);
                if (!RelativeOvTime(p))
                    bc.y += FaceCueEditorDrawers.Field(bc, p.ShimmerSpeed, "Shimmer Speed", FieldTier.Advanced);
            }
        }

        float OpennessMicroMovementBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseOpennessMicro, FieldTier.Basic);
            if (p.UseOpennessMicro.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.MicroAmount, FieldTier.Advanced);
            return h;
        }

        void OpennessMicroMovementBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.UseOpennessMicro, "Use Openness Micro-Movement", FieldTier.Basic);
            if (p.UseOpennessMicro.boolValue)
                bc.y += FaceCueEditorDrawers.Field(bc, p.MicroAmount, "Micro-Movement Amount", FieldTier.Advanced);
        }





        void DrawLoudnessAnalysisBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.LoudnessExtraction, "Extraction Mode", FieldTier.DevOnly);
            c.y += FaceCueEditorDrawers.Field(c, p.LoudnessScalingMode, "Scaling Mode", FieldTier.Advanced);

            if ((AmplitudeScalingMode)p.LoudnessScalingMode.enumValueIndex == AmplitudeScalingMode.Linear)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.LoudnessLow, "Low Cutoff", FieldTier.Advanced);
                c.y += FaceCueEditorDrawers.Field(c, p.LoudnessHigh, "High Cutoff", FieldTier.Advanced);
            }
            else
            {
                c.y += FaceCueEditorDrawers.Field(c, p.LoudnessLogMin, "Low Cutoff", FieldTier.Advanced);
                c.y += FaceCueEditorDrawers.Field(c, p.LoudnessLogMax, "High Cutoff", FieldTier.Advanced);
            }



            c.y += FaceCueEditorDrawers.Field(c, p.LoudnessSmoothingFactor, "Smoothing Factor", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.LoudnessAttackRatio, "Attack Ratio", FieldTier.Advanced);
        }

        float LoudnessAnalysisBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.LoudnessExtraction, FieldTier.DevOnly)
                    + FaceCueEditorDrawers.FieldHeight(p.LoudnessScalingMode, FieldTier.Advanced);

            if ((AmplitudeScalingMode)p.LoudnessScalingMode.enumValueIndex == AmplitudeScalingMode.Linear)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.LoudnessLow, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.LoudnessHigh, FieldTier.Advanced);
            }
            else
            {
                h += FaceCueEditorDrawers.FieldHeight(p.LoudnessLogMin, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.LoudnessLogMax, FieldTier.Advanced);
            }

            h += FaceCueEditorDrawers.FieldHeight(p.LoudnessSmoothingFactor, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.LoudnessAttackRatio, FieldTier.Advanced);
            return h;
        }





        void DrawOutputSmoothingBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.OutMethod, "Method", FieldTier.Advanced);

            var method = (OutputSmoothingMethod)p.OutMethod.enumValueIndex;
            if (method == OutputSmoothingMethod.Off) return;

            c.y += FaceCueEditorDrawers.Title(c, "Main Smoother", null,
                MainSmootherHeight(p), inner => DrawMainSmootherBody(inner, p), nested: true);


            if (method == OutputSmoothingMethod.RateLimiter)
                c.y += FaceCueEditorDrawers.Title(c, "Polish Smoother", null,
                    PolishSmootherHeight(p), inner => DrawPolishSmootherBody(inner, p), nested: true);
        }

        float OutputSmoothingBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.OutMethod, FieldTier.Advanced);
            var method = (OutputSmoothingMethod)p.OutMethod.enumValueIndex;
            if (method == OutputSmoothingMethod.Off) return h;

            h += FaceCueEditorDrawers.TitleHeight(null, MainSmootherHeight(p), nested: true);
            if (method == OutputSmoothingMethod.RateLimiter)
                h += FaceCueEditorDrawers.TitleHeight(null, PolishSmootherHeight(p), nested: true);
            return h;
        }

        void DrawMainSmootherBody(Rect inner, PropCache p)
        {
            var c = inner;
            var method = (OutputSmoothingMethod)p.OutMethod.enumValueIndex;

            c.y += FaceCueEditorDrawers.Field(c, p.OutMode, "Mode", FieldTier.Advanced);
            bool split = (OutputSmoothingMode)p.OutMode.enumValueIndex == OutputSmoothingMode.Split;

            if (method == OutputSmoothingMethod.RateLimiter)
            {
                if (split)
                {
                    c.y += FaceCueEditorDrawers.Field(c, p.OutPrimaryRate, "Primary Rate (u/s)", FieldTier.Advanced);
                    c.y += FaceCueEditorDrawers.Field(c, p.OutSecondaryRate, "Secondary Rate (u/s)", FieldTier.Advanced);
                }
                else
                {
                    c.y += FaceCueEditorDrawers.Field(c, p.OutRate, "Rate (u/s)", FieldTier.Advanced);
                }
            }
            else if (split)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.OutEmaPrimary, "Primary Smoother Speed (Hz)", FieldTier.Advanced);
                c.y += FaceCueEditorDrawers.Field(c, p.OutEmaSecondary, "Secondary Smoother Speed (Hz)", FieldTier.Advanced);
            }
            else
            {
                c.y += FaceCueEditorDrawers.Field(c, p.OutEma, "Smoother Speed (Hz)", FieldTier.Advanced);
            }
        }

        float MainSmootherHeight(PropCache p)
        {
            var method = (OutputSmoothingMethod)p.OutMethod.enumValueIndex;
            float h = FaceCueEditorDrawers.FieldHeight(p.OutMode, FieldTier.Advanced);
            bool split = (OutputSmoothingMode)p.OutMode.enumValueIndex == OutputSmoothingMode.Split;

            if (method == OutputSmoothingMethod.RateLimiter)
            {
                if (split)
                {
                    h += FaceCueEditorDrawers.FieldHeight(p.OutPrimaryRate, FieldTier.Advanced);
                    h += FaceCueEditorDrawers.FieldHeight(p.OutSecondaryRate, FieldTier.Advanced);
                }
                else
                {
                    h += FaceCueEditorDrawers.FieldHeight(p.OutRate, FieldTier.Advanced);
                }
            }
            else if (split)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutEmaPrimary, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.OutEmaSecondary, FieldTier.Advanced);
            }
            else
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutEma, FieldTier.Advanced);
            }
            return h;
        }

        void DrawPolishSmootherBody(Rect inner, PropCache p)
        {
            var c = inner;
            c.y += FaceCueEditorDrawers.Field(c, p.OutPolish, "Smoother Polish", FieldTier.Advanced);
            if (!p.OutPolish.boolValue) return;

            c.y += FaceCueEditorDrawers.Field(c, p.OutPolishMode, "Polish Mode", FieldTier.Advanced);
            bool polishSplit = (OutputSmoothingMode)p.OutPolishMode.enumValueIndex == OutputSmoothingMode.Split;
            if (polishSplit)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.OutPolishPrimary, "Polish Primary Speed (Hz)", FieldTier.Advanced);
                c.y += FaceCueEditorDrawers.Field(c, p.OutPolishSecondary, "Polish Secondary Speed (Hz)", FieldTier.Advanced);
            }
            else
            {
                c.y += FaceCueEditorDrawers.Field(c, p.OutPolishSpeed, "Polish Speed (Hz)", FieldTier.Advanced);
            }
        }

        float PolishSmootherHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.OutPolish, FieldTier.Advanced);
            if (!p.OutPolish.boolValue) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.OutPolishMode, FieldTier.Advanced);
            bool polishSplit = (OutputSmoothingMode)p.OutPolishMode.enumValueIndex == OutputSmoothingMode.Split;
            if (polishSplit)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutPolishPrimary, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.OutPolishSecondary, FieldTier.Advanced);
            }
            else
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutPolishSpeed, FieldTier.Advanced);
            }
            return h;
        }





        static bool Fold(SerializedProperty property, string section, bool defaultExpanded = false)
            => FaceCueSectionState.GetFold(
                FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath, ".", section), defaultExpanded);

        static void SetFold(SerializedProperty property, string section, bool expanded)
            => FaceCueSectionState.SetFold(
                FaceCueSectionState.Key(FoldKeyPrefix, property.propertyPath, ".", section), expanded);





        sealed class PropCache
        {
            public SerializedProperty MasterGain;
            public SerializedProperty UseAnticipatoryOffset;
            public SerializedProperty AnticipatoryOffsetMs;
            public SerializedProperty IncludeRecognizerDelay;
            public SerializedProperty UseDecomp;
            public SerializedProperty GainBlendSource;
            public SerializedProperty StaticLoudness;
            public SerializedProperty UseMinimumSpokenPose;
            public SerializedProperty MinimumSpokenPoseScale;
            public SerializedProperty AxisLean;
            public SerializedProperty Threshold;
            public SerializedProperty IntensityCurve;
            public SerializedProperty IntensityFloor;
            public SerializedProperty LoudnessFloor;
            public SerializedProperty LoudnessSpeed;

            public SerializedProperty UseConstriction;
            public SerializedProperty ConstrictionMinIntensity;
            public SerializedProperty ConstrictionEnforcementStrength;
            public SerializedProperty SmoothEnforcement;
            public SerializedProperty UseConstrictionLead;
            public SerializedProperty ConstrictionLeadMs;
            public SerializedProperty ConstrictionLeadFastestPoint;
            public SerializedProperty UseConstrictionRelease;
            public SerializedProperty ConstrictionReleaseMs;
            public SerializedProperty ConstrictionClaimsRegion;
            public SerializedProperty ConstrictionClaimScope;
            public SerializedProperty ConstrictionClaimInner;
            public SerializedProperty ConstrictionClaimOuter;

            public SerializedProperty UseOrganic;
            public SerializedProperty OvTimeMode;
            public SerializedProperty OvRelativeRatio;
            public SerializedProperty UseShimmer;
            public SerializedProperty ShimmerMode;
            public SerializedProperty ShimmerAmount;
            public SerializedProperty ShimmerSpeed;
            public SerializedProperty UseOpennessMicro;
            public SerializedProperty MicroAmount;

            public SerializedProperty LoudnessAnalysis;
            public SerializedProperty LoudnessExtraction;
            public SerializedProperty LoudnessScalingMode;
            public SerializedProperty LoudnessLow;
            public SerializedProperty LoudnessHigh;
            public SerializedProperty LoudnessLogMin;
            public SerializedProperty LoudnessLogMax;
            public SerializedProperty LoudnessSmoothingFactor;
            public SerializedProperty LoudnessAttackRatio;

            public SerializedProperty OutMethod;
            public SerializedProperty OutMode;
            public SerializedProperty OutRate;
            public SerializedProperty OutPrimaryRate;
            public SerializedProperty OutSecondaryRate;
            public SerializedProperty OutEma;
            public SerializedProperty OutEmaPrimary;
            public SerializedProperty OutEmaSecondary;
            public SerializedProperty OutPolish;
            public SerializedProperty OutPolishMode;
            public SerializedProperty OutPolishSpeed;
            public SerializedProperty OutPolishPrimary;
            public SerializedProperty OutPolishSecondary;
        }


        readonly KeptPropertySets<PropCache> _kept = new KeptPropertySets<PropCache>(BuildCache);

        PropCache Cache(SerializedProperty property) => _kept.For(property);

        static PropCache BuildCache(SerializedProperty p)
        {
            var loudness = p.FindPropertyRelative("_loudnessAnalysis");
            return new PropCache
            {
                MasterGain = p.FindPropertyRelative("_masterGain"),
                UseAnticipatoryOffset = p.FindPropertyRelative("_useAnticipatoryOffset"),
                AnticipatoryOffsetMs = p.FindPropertyRelative("_anticipatoryOffsetMs"),
                IncludeRecognizerDelay = p.FindPropertyRelative("_includeRecognizerDelay"),
                UseDecomp = p.FindPropertyRelative("_useSpatialDecomposition"),
                GainBlendSource = p.FindPropertyRelative("_gainBlendSource"),
                StaticLoudness = p.FindPropertyRelative("_staticLoudness"),
                UseMinimumSpokenPose = p.FindPropertyRelative("_useMinimumSpokenPose"),
                MinimumSpokenPoseScale = p.FindPropertyRelative("_minimumSpokenPoseScale"),
                AxisLean = p.FindPropertyRelative("_axisLean"),
                Threshold = p.FindPropertyRelative("_visemeActivationThreshold"),
                IntensityCurve = p.FindPropertyRelative("_intensityCurve"),
                IntensityFloor = p.FindPropertyRelative("_intensityFloor"),
                LoudnessFloor  = p.FindPropertyRelative("_loudnessAmplitudeFloor"),
                LoudnessSpeed  = p.FindPropertyRelative("_loudnessSmoothingSpeed"),

                UseConstriction          = p.FindPropertyRelative("_useConstrictionEnforcement"),
                ConstrictionMinIntensity = p.FindPropertyRelative("_constrictionEnforcementMinIntensity"),
                ConstrictionEnforcementStrength = p.FindPropertyRelative("_constrictionEnforcementStrength"),
                SmoothEnforcement    = p.FindPropertyRelative("_smoothEnforcementTransitions"),
                UseConstrictionLead          = p.FindPropertyRelative("_useConstrictionLead"),
                ConstrictionLeadMs           = p.FindPropertyRelative("_constrictionLeadMs"),
                ConstrictionLeadFastestPoint = p.FindPropertyRelative("_constrictionLeadFastestPoint"),
                UseConstrictionRelease       = p.FindPropertyRelative("_useConstrictionRelease"),
                ConstrictionReleaseMs        = p.FindPropertyRelative("_constrictionReleaseMs"),
                ConstrictionClaimsRegion     = p.FindPropertyRelative("_constrictionClaimsRegion"),
                ConstrictionClaimScope       = p.FindPropertyRelative("_constrictionClaimScope"),
                ConstrictionClaimInner       = p.FindPropertyRelative("_constrictionClaimInner"),
                ConstrictionClaimOuter       = p.FindPropertyRelative("_constrictionClaimOuter"),

                UseOrganic    = p.FindPropertyRelative("_useOrganicVariation"),
                OvTimeMode    = p.FindPropertyRelative("_organicVariationTimeMode"),
                OvRelativeRatio = p.FindPropertyRelative("_organicVariationRelativeRatio"),
                UseShimmer    = p.FindPropertyRelative("_useShimmer"),
                ShimmerMode   = p.FindPropertyRelative("_shimmerMode"),
                ShimmerAmount = p.FindPropertyRelative("_shimmerAmount"),
                ShimmerSpeed  = p.FindPropertyRelative("_shimmerSpeed"),
                UseOpennessMicro = p.FindPropertyRelative("_useOpennessMicroMovement"),
                MicroAmount   = p.FindPropertyRelative("_microMovementAmount"),

                LoudnessAnalysis       = loudness,
                LoudnessExtraction     = loudness.FindPropertyRelative("_extractionMode"),
                LoudnessScalingMode    = loudness.FindPropertyRelative("_scalingMode"),
                LoudnessLow            = loudness.FindPropertyRelative("_lowCutoff"),
                LoudnessHigh           = loudness.FindPropertyRelative("_highCutoff"),
                LoudnessLogMin         = loudness.FindPropertyRelative("_logMin"),
                LoudnessLogMax         = loudness.FindPropertyRelative("_logMax"),
                LoudnessSmoothingFactor = loudness.FindPropertyRelative("_smoothingFactor"),
                LoudnessAttackRatio     = loudness.FindPropertyRelative("_attackRatio"),

                OutMethod = p.FindPropertyRelative("_outputSmoothingMethod"),
                OutMode   = p.FindPropertyRelative("_outputSmoothingMode"),
                OutRate   = p.FindPropertyRelative("_outputSmoothingRate"),
                OutPrimaryRate = p.FindPropertyRelative("_outputSmoothingPrimaryRate"),
                OutSecondaryRate = p.FindPropertyRelative("_outputSmoothingSecondaryRate"),
                OutEma    = p.FindPropertyRelative("_outputSmoothingEMASpeed"),
                OutEmaPrimary = p.FindPropertyRelative("_outputSmoothingEMAPrimarySpeed"),
                OutEmaSecondary = p.FindPropertyRelative("_outputSmoothingEMASecondarySpeed"),
                OutPolish = p.FindPropertyRelative("_outputSmoothingPolish"),
                OutPolishMode = p.FindPropertyRelative("_outputSmoothingPolishMode"),
                OutPolishSpeed = p.FindPropertyRelative("_outputSmoothingPolishSpeed"),
                OutPolishPrimary = p.FindPropertyRelative("_outputSmoothingPolishPrimarySpeed"),
                OutPolishSecondary = p.FindPropertyRelative("_outputSmoothingPolishSecondarySpeed"),
            };
        }
    }
}
#endif
