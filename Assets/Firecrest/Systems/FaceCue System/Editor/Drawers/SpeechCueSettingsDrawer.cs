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







    [CustomPropertyDrawer(typeof(SpeechCueSettings))]
    internal partial class SpeechCueSettingsDrawer : PropertyDrawer
    {
        const string FoldKeyPrefix = "FaceCueDrawer.SpeechCueSettings.";

        const float CurveButtonWidth = 75f;
        const float CurveButtonGap   = 4f;

        private static readonly string[] CmSegments = { "Active", "Inactive" };
        private static readonly string[] DecompSegments = { "Dual", "Single" };

        private static readonly string[] ExtensionSegments = { "Per Class", "Global" };

        private static readonly EnumSegment[] EnvelopeSegments =
        {
            new((int)EnvelopeMode.Curves,   "Curves"),
            new((int)EnvelopeMode.Ramps,    "Ramps"),
            new((int)EnvelopeMode.Disabled, "Disabled"),
        };

        private static readonly EnumSegment[] ChannelSegments =
        {
            new((int)SpeechActivationChannelMode.Dual,   "Dual"),
            new((int)SpeechActivationChannelMode.Single, "Single"),
        };

        private static readonly EnumSegment[] SubModeSegments =
        {
            new((int)SpeechChannelSubMode.PerChannel, "Per-channel"),
            new((int)SpeechChannelSubMode.Unified,    "Unified"),
        };

        private static readonly EnumSegment[] PosteriorPoseSegments =
        {
            new((int)PosteriorPoseMode.None,  "None"),
            new((int)PosteriorPoseMode.Clamp, "Clamp"),
        };

        private static readonly EnumSegment[] ConstrictionModeSegments =
        {
            new((int)ConstrictionEnforcementMode.Pull,  "Pull"),
            new((int)ConstrictionEnforcementMode.Boost, "Boost"),
        };

        private static readonly EnumSegment[] ConstrictionGiveUpSegments =
        {
            new((int)ConstrictionGiveUpOrder.Hold,   "The Hold"),
            new((int)ConstrictionGiveUpOrder.Travel, "The Travel"),
            new((int)ConstrictionGiveUpOrder.Both,   "Both Evenly"),
        };

        private static readonly EnumSegment[] ConstrictionSoftestCloseSegments =
        {
            new((int)ConstrictionSoftestCloseSource.PerPhoneme, "Per Phoneme"),
            new((int)ConstrictionSoftestCloseSource.Global,    "One For All"),
        };

        private static readonly EnumSegment[] ContactFitSegments =
        {
            new((int)ContactFitMode.None,   "None"),
            new((int)ContactFitMode.Capped, "Capped"),
            new((int)ContactFitMode.Filled, "Filled"),
        };

        private static readonly EnumSegment[] ConstrictionRankSegments =
        {
            new((int)ConstrictionRankSource.None,        "None"),
            new((int)ConstrictionRankSource.ByClass,     "By Class"),
            new((int)ConstrictionRankSource.ByAuthority, "By Authority"),
        };

        private static readonly EnumSegment[] ConstrictionDurationSegments =
        {
            new((int)ConstrictionDurationSource.PerPhoneme, "Per Phoneme"),
            new((int)ConstrictionDurationSource.Global,     "One For All"),
        };




        [CourbetteLamellaHyphaBallonne(s_cringleAldebaran)] private const string s_isochronismPilasterZwischenschach = "(c) 2026 Christos Nasioutzikis.";

        partial void DrawDualDecomposition(ref Rect bc, PropCache p);
        partial void DualDecompositionHeight(PropCache p, ref float h);
        partial void DrawDualActivationChannels(ref Rect c, PropCache p, bool isCM, bool hasEnvelope, bool isPassthrough);
        partial void DualActivationChannelsHeight(PropCache p, ref float h);
        partial void DrawDualRoundingLookAhead(ref Rect bc, PropCache p);
        partial void DualRoundingLookAheadHeight(PropCache p, ref float h);





        private static bool SingleChannel(PropCache p)
            => !FaceCueVisibility.SpeechRecipesDecomposed || !p.UseSpatialDecomposition.boolValue;



        private static bool ReadsBakedAmplitude(PropCache p) =>
            p.IntensitySource.enumValueIndex == (int)IntensitySource.BakedAmplitude
            || (p.IntensitySource.enumValueIndex == (int)IntensitySource.Hybrid
                && p.HybridBakedSource.enumValueIndex == (int)HybridBakedSource.Amplitude);




        private static bool ReadsBakedIntensity(PropCache p) =>
            p.IntensitySource.enumValueIndex == (int)IntensitySource.BakedIntensity
            || (p.IntensitySource.enumValueIndex == (int)IntensitySource.Hybrid
                && p.HybridBakedSource.enumValueIndex == (int)HybridBakedSource.Intensity);

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            var body = MeasureBodies(p, property);
            _bodyHeightsFresh = true;
            _bodyHeightsEvent = Event.current != null ? Event.current.type : EventType.Ignore;

            float total = 0f;
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "SpeakerDelivery", true),      body[0]);
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "Timing", true),               body[1]);
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "Coarticulation", false),      body[2]);
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "Articulation", false),        body[3]);
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "IntraSpeechResidual", false), body[4]);
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "InterSpeechPostures", false), body[5]);
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "NonSpeechSounds", false),     body[8]);
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "OrganicVariation", false),    body[6]);
            total += FaceCueEditorDrawers.SectionHeight(Fold(property, "OutputSmoothing", false),     body[7]);
            return total;
        }

        [CourbetteLamellaHyphaBallonne(_orrisPirouette)] private const string s_cringleAldebaran = "Do not decompile or recover source from the binaries included here.";



        readonly float[] _bodyHeights = new float[9];
        PropCache _bodyHeightsFor;
        bool _bodyHeightsFresh;
        EventType _bodyHeightsEvent;

        float[] MeasureBodies(PropCache p, SerializedProperty property)
        {
            _bodyHeights[0] = SpeakerDeliveryBodyHeight(p, property);
            _bodyHeights[1] = TimingBodyHeight(p) + SegmentationBodyHeight(p);
            _bodyHeights[2] = CoarticulationBodyHeight(p, property);
            _bodyHeights[3] = ArticulationBodyHeight(p, property);
            _bodyHeights[4] = IntraSpeechResidualBodyHeight(p);
            _bodyHeights[5] = InterSpeechPosturesBodyHeight(p);
            _bodyHeights[6] = OrganicVariationBodyHeight(p);
            _bodyHeights[7] = OutputSmoothingBodyHeight(p);
            _bodyHeights[8] = NonSpeechSoundsBodyHeight(p, property);
            _bodyHeightsFor = p;
            return _bodyHeights;
        }

        float[] BodyHeightsForDraw(PropCache p, SerializedProperty property)
        {
            var type = Event.current != null ? Event.current.type : EventType.Ignore;
            bool reuse = _bodyHeightsFresh && _bodyHeightsEvent == type && ReferenceEquals(_bodyHeightsFor, p);
            _bodyHeightsFresh = false;
            return reuse ? _bodyHeights : MeasureBodies(p, property);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);



            using var deliveryLock = DeliveryLockScope(property);

            var cursor = position;
            var body = BodyHeightsForDraw(p, property);



            cursor.y += DrawSection(cursor, property, "SpeakerDelivery",
                body[0],
                r => DrawSpeakerDeliveryBody(r, p, property),
                headerTitle: "Speaker Delivery", defaultExpanded: true,
                helpKey: "speechdriver.baked.speaker_delivery");

            cursor.y += DrawSection(cursor, property, "Timing",
                body[1],
                r => DrawTimingAndEnvelopeBody(r, p, property),
                defaultExpanded: true, helpKey: "speechdriver.baked.timing");

            cursor.y += DrawSection(cursor, property, "Coarticulation",
                body[2],
                r => DrawCoarticulationBody(r, p, property),
                helpKey: "speechdriver.baked.coarticulation");

            cursor.y += DrawSection(cursor, property, "Articulation",
                body[3],
                r => DrawArticulationBody(r, p, property),
                helpKey: "speechdriver.baked.articulation");

            cursor.y += DrawSection(cursor, property, "IntraSpeechResidual",
                body[4],
                r => DrawIntraSpeechResidualBody(r, p),
                headerTitle: "Intra-Speech Residual", helpKey: "speechdriver.baked.intra_speech_residual");

            cursor.y += DrawSection(cursor, property, "InterSpeechPostures",
                body[5],
                r => DrawInterSpeechPosturesBody(r, p),
                headerTitle: "Inter-Speech Postures", helpKey: "speechdriver.baked.inter_speech_postures");

            cursor.y += DrawSection(cursor, property, "NonSpeechSounds",
                body[8],
                r => DrawNonSpeechSoundsBody(r, p, property),
                headerTitle: "Non-Speech Sounds", helpKey: "speechdriver.baked.non_speech_sounds");

            cursor.y += DrawSection(cursor, property, "OrganicVariation",
                body[6],
                r => DrawOrganicVariationBody(r, p),
                headerTitle: "Organic Variation", helpKey: "speechdriver.organic_variation");

            cursor.y += DrawSection(cursor, property, "OutputSmoothing",
                body[7],
                r => DrawOutputSmoothingBody(r, p),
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

            c.y += FaceCueEditorDrawers.Field(c,
                p.UseAnticipatoryOffset, "Use Anticipatory Offset", FieldTier.Advanced);

            using (new EditorGUI.DisabledScope(!p.UseAnticipatoryOffset.boolValue))
            {
                c.y += FaceCueEditorDrawers.Field(c,
                    p.AnticipatoryOffsetMs, "Offset (ms)", FieldTier.Basic);
            }
        }

        float TimingBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseAnticipatoryOffset, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.AnticipatoryOffsetMs, FieldTier.Basic);
            return h;
        }


        void DrawTimingAndEnvelopeBody(Rect body, PropCache p, SerializedProperty property)
        {
            DrawTimingBody(body, p);
            body.y += TimingBodyHeight(p);
            DrawSegmentationBody(body, p);
        }










        void DrawCoarticulationReach(ref Rect c, PropCache p, SerializedProperty property,
            bool hasEnvelope)
        {




            bool globalFallbackExpanded = Fold(property, "GlobalFallback", false);
            float fallbackBodyHeight = GlobalFallbackBodyHeight(p);
            string extensionsTitle = p.UsePerClassExtensions.boolValue
                ? "Fallback Envelope" : "Global Envelope";
            c.y += FaceCueEditorDrawers.Title(c,
                extensionsTitle, null, ref globalFallbackExpanded,
                fallbackBodyHeight,
                inner =>
                {
                    var cc = inner;
                    using (new EditorGUI.DisabledScope(!hasEnvelope))
                    {
                        cc.y += FaceCueEditorDrawers.Field(cc,
                            p.EnvelopeExtensionUnit, "Extension Unit", FieldTier.Expert);

                        var unit = (EnvelopeExtensionUnit)p.EnvelopeExtensionUnit.enumValueIndex;
                        if (unit == EnvelopeExtensionUnit.Milliseconds)
                        {
                            cc.y += FaceCueEditorDrawers.Field(cc,
                                p.EnvelopeHeadExtensionMs, "Head Extension",
                                FieldTier.Expert, suffix: "ms");
                            cc.y += FaceCueEditorDrawers.Field(cc,
                                p.EnvelopeTailExtensionMs, "Tail Extension",
                                FieldTier.Expert, suffix: "ms");
                        }
                        else
                        {
                            cc.y += FaceCueEditorDrawers.Field(cc,
                                p.EnvelopeHeadExtensionPct, "Head Extension",
                                FieldTier.Expert, suffix: "%");
                            cc.y += FaceCueEditorDrawers.Field(cc,
                                p.EnvelopeTailExtensionPct, "Tail Extension",
                                FieldTier.Expert, suffix: "%");
                        }

                        cc.y += FaceCueEditorDrawers.Field(cc,
                            p.RampHeadSharpness, "Ramp Head Sharpness", FieldTier.Expert);
                        FaceCueEditorDrawers.Field(cc,
                            p.RampTailSharpness, "Ramp Tail Sharpness", FieldTier.Expert);
                    }
                }, withLine: false, nested: true);
            SetFold(property, "GlobalFallback", globalFallbackExpanded);

            c.y += FaceCueEditorDrawers.Title(c, "Rounding Look-Ahead", null,
                RoundingLookAheadBody_H(p, property),
                inner => RoundingLookAheadBody_D(inner, p, hasEnvelope, property),
                nested: true);



            c.y += FaceCueEditorDrawers.Title(c, "Boundary Overlap", null,
                BoundaryOverlapBody_H(p),
                inner => BoundaryOverlapBody_D(inner, p, hasEnvelope),
                nested: true);




        }





        void DrawSegmentationBody(Rect body, PropCache p)
        {
            var c = body;
            bool hasEnvelope = p.EnvelopeMode.enumValueIndex != (int)EnvelopeMode.Disabled;

            c.y += FaceCueEditorDrawers.Title(c, "Diphthong Decomposition", null,
                DiphthongDecompositionBody_H(p),
                inner => DiphthongDecompositionBody_D(inner, p, hasEnvelope),
                nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Complex Segment Decomposition", null,
                ComplexSegmentDecompositionBody_H(p),
                inner => ComplexSegmentDecompositionBody_D(inner, p, hasEnvelope),
                nested: true);
        }

        float SegmentationBodyHeight(PropCache p)
            => FaceCueEditorDrawers.TitleHeight(null, DiphthongDecompositionBody_H(p), nested: true)
             + FaceCueEditorDrawers.TitleHeight(null, ComplexSegmentDecompositionBody_H(p), nested: true);

        float CoarticulationReachHeight(PropCache p, SerializedProperty property)
        {
            float h = 0f;

            h += FaceCueEditorDrawers.TitleHeight(null, RoundingLookAheadBody_H(p, property), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, BoundaryOverlapBody_H(p), nested: true);

            h += FaceCueEditorDrawers.TitleHeight(null,
                Fold(property, "GlobalFallback", false),
                GlobalFallbackBodyHeight(p), withLine: false, nested: true);

            return h;
        }





        float RoundingReachBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.RoundingLookAheadBasis, FieldTier.Expert);


            h += FaceCueEditorDrawers.FieldHeight(p.RoundingLookAheadPerCueMs, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.RoundingLookAheadDurationRatio, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.RoundingLookAheadDecay, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.RoundingLookAheadMaxMs, FieldTier.DevOnly);
            return h;
        }

        float RoundingExpressionBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.RoundingLipCommitmentMode, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.RoundingLipCommitmentAttenuation, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.RoundingAnticipationMode, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.RoundingPaintedDecay, FieldTier.DevOnly);
            DualRoundingLookAheadHeight(p, ref h);
            return h;
        }

        float RoundingLookAheadBody_H(PropCache p, SerializedProperty property)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseRoundingLookAhead, FieldTier.Advanced);
            if (p.UseRoundingLookAhead.boolValue)
            {
                h += FaceCueEditorDrawers.TitleHeight(null,
                    Fold(property, "RoundingReach", false),
                    RoundingReachBody_H(p), withLine: false, nested: true);
                h += FaceCueEditorDrawers.TitleHeight(null,
                    Fold(property, "RoundingExpression", false),
                    RoundingExpressionBody_H(p), withLine: false, nested: true);
            }
            return h;
        }

        void RoundingLookAheadBody_D(Rect inner, PropCache p, bool hasEnvelope,
            SerializedProperty property)
        {
            var bc = inner;
            using (new EditorGUI.DisabledScope(!hasEnvelope))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.UseRoundingLookAhead, "Use Rounding Look-Ahead", FieldTier.Advanced);
                if (p.UseRoundingLookAhead.boolValue)
                {
                    bool reachExpanded = Fold(property, "RoundingReach", false);
                    bc.y += FaceCueEditorDrawers.Title(bc, "Reach", null, ref reachExpanded,
                        RoundingReachBody_H(p), b => RoundingReachBody_D(b, p),
                        withLine: false, nested: true);
                    SetFold(property, "RoundingReach", reachExpanded);

                    bool expressionExpanded = Fold(property, "RoundingExpression", false);
                    bc.y += FaceCueEditorDrawers.Title(bc, "Expression", null, ref expressionExpanded,
                        RoundingExpressionBody_H(p), b => RoundingExpressionBody_D(b, p),
                        withLine: false, nested: true);
                    SetFold(property, "RoundingExpression", expressionExpanded);
                }
            }
        }

        void RoundingReachBody_D(Rect inner, PropCache p)
        {
            var bc = inner;

            bc.y += FaceCueEditorDrawers.Field(bc,
                p.RoundingLookAheadBasis, "Reach Basis", FieldTier.Expert);



            bool perDuration = p.RoundingLookAheadBasis.enumValueIndex
                == (int)RoundingLookAheadBasis.PerDuration;

            using (new EditorGUI.DisabledScope(perDuration))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.RoundingLookAheadPerCueMs, "Reach Per Cue", FieldTier.Expert, suffix: "ms");
            }
            using (new EditorGUI.DisabledScope(!perDuration))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.RoundingLookAheadDurationRatio, "Reach Ratio", FieldTier.Expert);
            }

            bc.y += FaceCueEditorDrawers.Field(bc,
                p.RoundingLookAheadDecay, "Decay", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.RoundingLookAheadMaxMs, "Max", FieldTier.DevOnly, suffix: "ms");
        }

        void RoundingExpressionBody_D(Rect inner, PropCache p)
        {
            var bc = inner;

            bc.y += FaceCueEditorDrawers.Field(bc,
                p.RoundingLipCommitmentMode, "Stops At", FieldTier.Expert);



            using (new EditorGUI.DisabledScope(
                p.RoundingLipCommitmentMode.enumValueIndex
                != (int)RoundingLipCommitmentMode.Articulatory))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.RoundingLipCommitmentAttenuation, "Closure Carry", FieldTier.DevOnly);
            }
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.RoundingAnticipationMode, "Anticipation", FieldTier.Expert);


            bool painted = p.RoundingAnticipationMode.enumValueIndex
                == (int)RoundingAnticipationMode.PaintedPose;
            using (new EditorGUI.DisabledScope(!painted))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.RoundingPaintedDecay, "Painted Decay", FieldTier.DevOnly);
            }

            DrawDualRoundingLookAhead(ref bc, p);
        }

        float BoundaryOverlapBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseBoundaryOverlap, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.UseBoundaryOverlapPost, FieldTier.Advanced);
            if (!p.UseBoundaryOverlap.boolValue && !p.UseBoundaryOverlapPost.boolValue) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.BoundaryFalloffBasis, FieldTier.Advanced);

            h += FaceCueEditorDrawers.FieldHeight(p.BoundaryOverlapLeadMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BoundaryOverlapLeadSyllables, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BoundaryFalloffCurve, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.BoundaryOverlapStrengthForFull, FieldTier.DevOnly);
            if (p.UseBoundaryOverlap.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.BoundaryOverlapPreScale, FieldTier.Basic);
            if (p.UseBoundaryOverlapPost.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.BoundaryOverlapPostScale, FieldTier.Advanced);
            return h;
        }

        void BoundaryOverlapBody_D(Rect inner, PropCache p, bool hasEnvelope)
        {
            var bc = inner;
            using (new EditorGUI.DisabledScope(!hasEnvelope))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.UseBoundaryOverlap, "Separate At Phrase Ends", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.UseBoundaryOverlapPost, "Carry Past The Boundary", FieldTier.Advanced);

                if (!p.UseBoundaryOverlap.boolValue && !p.UseBoundaryOverlapPost.boolValue) return;

                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.BoundaryFalloffBasis, "Falloff Basis", FieldTier.Advanced);

                bool bySyllables = p.BoundaryFalloffBasis.enumValueIndex
                    == (int)BoundaryFalloffBasis.Syllables;

                using (new EditorGUI.DisabledScope(bySyllables))
                {
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.BoundaryOverlapLeadMs, "Lead", FieldTier.Advanced, suffix: "ms");
                }
                using (new EditorGUI.DisabledScope(!bySyllables))
                {
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.BoundaryOverlapLeadSyllables, "Lead Syllables", FieldTier.Advanced);
                }

                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.BoundaryFalloffCurve, "Falloff", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.BoundaryOverlapStrengthForFull, "Strength For Full", FieldTier.DevOnly);

                if (p.UseBoundaryOverlap.boolValue)
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.BoundaryOverlapPreScale, "Overlap Kept", FieldTier.Basic);
                if (p.UseBoundaryOverlapPost.boolValue)
                    FaceCueEditorDrawers.Field(bc,
                        p.BoundaryOverlapPostScale, "Overlap Kept After", FieldTier.Advanced);
            }
        }

        float DiphthongDecompositionBody_H(PropCache p) =>
            FaceCueEditorDrawers.FieldHeight(p.UseDiphthongCurve, FieldTier.DevOnly);

        void DiphthongDecompositionBody_D(Rect inner, PropCache p, bool hasEnvelope)
        {
            using (new EditorGUI.DisabledScope(!hasEnvelope))
            {
                FaceCueEditorDrawers.Field(inner,
                    p.UseDiphthongCurve, "Use Trajectory Shaping", FieldTier.DevOnly);
            }
        }

        float ComplexSegmentDecompositionBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseBoundedTiming, FieldTier.DevOnly);
            if (p.UseBoundedTiming.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.BoundedTimingFit, FieldTier.DevOnly);
            return h;
        }

        void ComplexSegmentDecompositionBody_D(Rect inner, PropCache p, bool hasEnvelope)
        {
            var bc = inner;
            using (new EditorGUI.DisabledScope(!hasEnvelope))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.UseBoundedTiming, "Use Bounded Timing", FieldTier.DevOnly);
                if (p.UseBoundedTiming.boolValue)
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.BoundedTimingFit, "Fit", FieldTier.DevOnly);
            }
        }

        float EnunciationBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.EnunciationMode, FieldTier.Basic);

            var mode = (EnunciationMode)p.EnunciationMode.enumValueIndex;
            if (mode == EnunciationMode.Off) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.EnunciationStrength, FieldTier.Basic);
            if (mode == EnunciationMode.SpeechRate)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.EnunciationRateWindowMs, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.EnunciationRateReference, FieldTier.Advanced);
            }
            return h;
        }

        void EnunciationBody_D(Rect inner, PropCache p)
        {
            var bc = inner;

            bc.y += FaceCueEditorDrawers.Field(bc, p.EnunciationMode, "Mode", FieldTier.Basic);

            var mode = (EnunciationMode)p.EnunciationMode.enumValueIndex;
            if (mode == EnunciationMode.Off) return;

            bc.y += FaceCueEditorDrawers.Field(bc, p.EnunciationStrength, "Amount", FieldTier.Basic);

            if (mode == EnunciationMode.SpeechRate)
            {
                bc.y += FaceCueEditorDrawers.Field(
                    bc, p.EnunciationRateWindowMs, "Pace Window (ms)", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(
                    bc, p.EnunciationRateReference, "Full Amount At", FieldTier.Advanced);
            }
        }

        float ArticulationRelaxationBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ArticulationStyleMode, FieldTier.Basic);

            var style = (ArticulationStyleMode)p.ArticulationStyleMode.enumValueIndex;
            if (style != ArticulationStyleMode.Disabled)
                h += FaceCueEditorDrawers.FieldHeight(p.CurveExpansionMode, FieldTier.DevOnly);
            if (style == ArticulationStyleMode.Relaxation)
                h += FaceCueEditorDrawers.FieldHeight(p.ArticulationRelaxation, FieldTier.Advanced);
            if (style == ArticulationStyleMode.Advanced)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.VowelExtensionScale, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.ConsonantExtensionScale, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.VowelRampOffset, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.ConsonantRampOffset, FieldTier.Advanced);
            }
            return h;
        }

        void ArticulationRelaxationBody_D(Rect inner, PropCache p, bool hasEnvelope)
        {
            var bc = inner;
            using (new EditorGUI.DisabledScope(!hasEnvelope))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ArticulationStyleMode, "Mode", FieldTier.Basic);

                var style = (ArticulationStyleMode)p.ArticulationStyleMode.enumValueIndex;
                bool isRelaxation = style == ArticulationStyleMode.Relaxation;
                bool isAdvanced   = style == ArticulationStyleMode.Advanced;
                bool curveGateLive = IsCurveGateLive(p);
                bool curveGateInteractive = p.EnvelopeMode.enumValueIndex == (int)EnvelopeMode.Curves;

                if (style != ArticulationStyleMode.Disabled)
                {
                    using (new EditorGUI.DisabledScope(!curveGateLive))
                    {
                        bc.y += FaceCueEditorDrawers.Field(bc,
                            p.CurveExpansionMode, "Curve Expansion Mode", FieldTier.DevOnly);
                    }
                }

                if (isRelaxation)
                {
                    bc.y += DrawSliderWithCurveToggle(bc,
                        p.ArticulationRelaxation, "Amount",
                        p.RelaxationAffectsGeneralCurve, curveGateInteractive);
                }

                if (isAdvanced)
                {
                    bc.y += DrawSliderWithCurveToggle(bc,
                        p.VowelExtensionScale, "Vowel Extension",
                        p.VowelExtScaleAffectsGeneral, curveGateInteractive);
                    bc.y += DrawSliderWithCurveToggle(bc,
                        p.ConsonantExtensionScale, "Consonant Extension",
                        p.ConsExtScaleAffectsGeneral, curveGateInteractive);
                    bc.y += DrawSliderWithCurveToggle(bc,
                        p.VowelRampOffset, "Vowel Sharpness",
                        p.VowelRampOffsetAffectsGeneral, curveGateInteractive);
                    bc.y += DrawSliderWithCurveToggle(bc,
                        p.ConsonantRampOffset, "Consonant Sharpness",
                        p.ConsRampOffsetAffectsGeneral, curveGateInteractive);
                }
            }
        }

        float GlobalFallbackBodyHeight(PropCache p)
        {
            float h = 0f;
            h += FaceCueEditorDrawers.FieldHeight(p.EnvelopeExtensionUnit, FieldTier.Expert);
            var unit = (EnvelopeExtensionUnit)p.EnvelopeExtensionUnit.enumValueIndex;
            if (unit == EnvelopeExtensionUnit.Milliseconds)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.EnvelopeHeadExtensionMs, FieldTier.Expert);
                h += FaceCueEditorDrawers.FieldHeight(p.EnvelopeTailExtensionMs, FieldTier.Expert);
            }
            else
            {
                h += FaceCueEditorDrawers.FieldHeight(p.EnvelopeHeadExtensionPct, FieldTier.Expert);
                h += FaceCueEditorDrawers.FieldHeight(p.EnvelopeTailExtensionPct, FieldTier.Expert);
            }
            h += FaceCueEditorDrawers.FieldHeight(p.RampHeadSharpness, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.RampTailSharpness, FieldTier.Expert);
            return h;
        }



        float DrawSliderWithCurveToggle(Rect row, SerializedProperty sliderProp,
            string label, SerializedProperty curveGateProp, bool curveGateInteractive)
        {

            if (!FaceCueTierState.ShouldRender(FieldTier.Advanced) || FaceCueFieldIncludeState.Hides(sliderProp))
                return 0f;

            float rowH = FaceCueEditorDrawers.FieldHeight(sliderProp);
            float sliderW = row.width - CurveButtonWidth - CurveButtonGap;
            var sliderRect = new Rect(row.x, row.y, sliderW, rowH);
            var buttonRect = new Rect(row.x + sliderW + CurveButtonGap,
                row.y + (rowH - FaceCueEditorDrawers.ButtonRowHeight()) * 0.5f,
                CurveButtonWidth,
                FaceCueEditorDrawers.ButtonRowHeight());

            FaceCueEditorDrawers.Field(sliderRect, sliderProp, label, FieldTier.Basic);


            using (new EditorGUI.DisabledScope(!curveGateInteractive || FaceCueFieldIncludeState.IsExcluded(sliderProp)))
            {
                FaceCueEditorDrawers.ToggleButton(buttonRect, curveGateProp,
                    onLabel: "● Curve", offLabel: "○ Curve");
            }

            return rowH;
        }

        bool IsCurveGateLive(PropCache p)
        {
            var style = (ArticulationStyleMode)p.ArticulationStyleMode.enumValueIndex;
            if (style == ArticulationStyleMode.Disabled) return false;
            if (p.EnvelopeMode.enumValueIndex != (int)EnvelopeMode.Curves) return false;
            if (style == ArticulationStyleMode.Relaxation)
                return p.RelaxationAffectsGeneralCurve.boolValue;
            return p.VowelExtScaleAffectsGeneral.boolValue
                || p.ConsExtScaleAffectsGeneral.boolValue
                || p.VowelRampOffsetAffectsGeneral.boolValue
                || p.ConsRampOffsetAffectsGeneral.boolValue;
        }





        void DrawCoarticulationBody(Rect body, PropCache p, SerializedProperty property)
        {
            var c = body;

            c.y += FaceCueEditorDrawers.SegmentedRowField(c, p.UseCohenMassaro, "Coarticulation",
                CmSegments, 0, FieldTier.Basic);
            c.y += FaceCueEditorDrawers.SegmentedRowField(c, p.EnvelopeMode, "Envelope", FieldTier.Advanced, EnvelopeSegments);

            bool isCM = p.UseCohenMassaro.boolValue;
            bool hasEnvelope = p.EnvelopeMode.enumValueIndex != (int)EnvelopeMode.Disabled;
            bool isPassthrough = !isCM && !hasEnvelope;



            using (new EditorGUI.DisabledScope(!hasEnvelope))
            {
                c.y += FaceCueEditorDrawers.SegmentedRowField(c, p.UsePerClassExtensions, "Extensions",
                    ExtensionSegments, 0, FieldTier.Expert);
            }


            DrawDualActivationChannels(ref c, p, isCM, hasEnvelope, isPassthrough);

            if (isCM)
            {
                c.y += FaceCueEditorDrawers.Field(c,
                    p.CohenMassaroWindowMs, "Coarticulation Window", FieldTier.Basic, suffix: "ms");
                c.y += FaceCueEditorDrawers.Field(c, p.FallbackAlpha, "Fallback Alpha", FieldTier.DevOnly);
            }

            c.y += FaceCueEditorDrawers.Field(c, p.NeutralWeight, "Neighbour Pull", FieldTier.DevOnly);
            using (new EditorGUI.DisabledScope(!hasEnvelope))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.EnvelopeScalesStrength, "Envelope Scales Strength", FieldTier.DevOnly);
            }

            DrawCoarticulationReach(ref c, p, property, hasEnvelope);
        }
        float CoarticulationBodyHeight(PropCache p, SerializedProperty property)
        {
            float h = 0f;
            h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.Basic);
            h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.Advanced);
            h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.Expert);
            DualActivationChannelsHeight(p, ref h);
            if (p.UseCohenMassaro.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.CohenMassaroWindowMs, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.FallbackAlpha, FieldTier.DevOnly);
            }
            h += FaceCueEditorDrawers.FieldHeight(p.NeutralWeight, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.EnvelopeScalesStrength, FieldTier.DevOnly);
            h += CoarticulationReachHeight(p, property);
            return h;
        }










        void DrawArticulationBody(Rect body, PropCache p, SerializedProperty property)
        {
            var c = body;

            DrawDualDecomposition(ref c, p);

            c.y += DrawNestedSection(c, property, "ArticGainSignals", GainSignalsBody_H(p, property),
                inner => GainSignalsBody_D(inner, p, property),
                headerTitle: "Gain Signals", defaultExpanded: true);




            c.y += DrawNestedSection(c, property, "ArticPhoneticRules", PhoneticRulesBody_H(p),
                inner => PhoneticRulesBody_D(inner, p),
                headerTitle: "Phonetic Rules");

            c.y += DrawNestedSection(c, property, "ArticStressEffort", StressAndEffortBody_H(p, property),
                inner => StressAndEffortBody_D(inner, p, property),
                headerTitle: "Stress & Effort Modulation");

            c.y += DrawNestedSection(c, property, "ArticBasePose", BasePoseBodyHeight(p),
                inner => DrawBasePoseBody(inner, p),
                headerTitle: "Base Pose");
        }




        float GainSignalsBody_H(PropCache p, SerializedProperty property)
        {
            float h = ChannelsBodyHeight(p);
            h += FaceCueEditorDrawers.TitleHeight(null, LoudnessSignalBodyHeight(p, property), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, ProminenceSignalBodyHeight(p, property), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, GainFloorsBodyHeight(p), nested: true);
            return h;
        }

        void GainSignalsBody_D(Rect inner, PropCache p, SerializedProperty property)
        {
            var c = inner;

            DrawChannelsBody(c, p);
            c.y += ChannelsBodyHeight(p);

            c.y += FaceCueEditorDrawers.Title(c, "Loudness Signal", null,
                LoudnessSignalBodyHeight(p, property), b => DrawLoudnessSignalBody(b, p, property), nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Prominence Signal", null,
                ProminenceSignalBodyHeight(p, property), b => DrawProminenceSignalBody(b, p, property), nested: true);


            c.y += FaceCueEditorDrawers.Title(c, "Gain Floors", null,
                GainFloorsBodyHeight(p), b => DrawGainFloorsBody(b, p), nested: true);
        }


        float StressAndEffortBody_H(PropCache p, SerializedProperty property)
            => FaceCueEditorDrawers.TitleHeight(null, ModulatorBudgetBody_H(p), nested: true)
             + FaceCueEditorDrawers.TitleHeight(null, StressModulationBody_H(p, property), nested: true)
             + FaceCueEditorDrawers.TitleHeight(null, EffortScalingBody_H(p), nested: true);

        void StressAndEffortBody_D(Rect inner, PropCache p, SerializedProperty property)
        {
            var c = inner;



            c.y += FaceCueEditorDrawers.Title(c, "Modulator Budget", null,
                ModulatorBudgetBody_H(p), b => ModulatorBudgetBody_D(b, p), nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Stress Modulation", null,
                StressModulationBody_H(p, property), b => StressModulationBody_D(b, p, property), nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Effort Modulation", null,
                EffortScalingBody_H(p), b => EffortScalingBody_D(b, p), nested: true);
        }



        float PhoneticRulesBody_H(PropCache p)
            => FaceCueEditorDrawers.TitleHeight(null, ConstrictionEnforcementBody_H(p), nested: true)
             + FaceCueEditorDrawers.TitleHeight(null, ConsonantRoundingBody_H(p), nested: true)
             + FaceCueEditorDrawers.TitleHeight(null, VowelReductionBody_H(p), nested: true)
             + FaceCueEditorDrawers.TitleHeight(null, PosteriorPoseBody_H(p), nested: true);

        void PhoneticRulesBody_D(Rect inner, PropCache p)
        {
            var c = inner;

            c.y += FaceCueEditorDrawers.Title(c, "Constriction Enforcement", null,
                ConstrictionEnforcementBody_H(p),
                b => ConstrictionEnforcementBody_D(b, p), nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Consonant Rounding", null,
                ConsonantRoundingBody_H(p), b => ConsonantRoundingBody_D(b, p), nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Vowel Reduction", null,
                VowelReductionBody_H(p), b => VowelReductionBody_D(b, p), nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Posterior Pose", null,
                PosteriorPoseBody_H(p), b => PosteriorPoseBody_D(b, p), nested: true);
        }

        float ArticulationBodyHeight(PropCache p, SerializedProperty property)
        {
            float h = 0f;
            DualDecompositionHeight(p, ref h);
            h += NestedSectionHeight(property, "ArticGainSignals", GainSignalsBody_H(p, property),
                defaultExpanded: true);
            h += NestedSectionHeight(property, "ArticBasePose", BasePoseBodyHeight(p));
            h += NestedSectionHeight(property, "ArticStressEffort", StressAndEffortBody_H(p, property));
            h += NestedSectionHeight(property, "ArticPhoneticRules", PhoneticRulesBody_H(p));
            return h;
        }

        void ConsonantRoundingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseLabializationPose, "Use Consonant Rounding", FieldTier.Expert);
        }

        float ConsonantRoundingBody_H(PropCache p)
            => FaceCueEditorDrawers.FieldHeight(p.UseLabializationPose, FieldTier.Expert);

        [CourbetteLamellaHyphaBallonne(kBordureKokedama)] private const string _orrisPirouette = "It reaches you through the Unity Asset Store, under the terms you accepted there.";


        void VowelReductionBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ReductionScope, "Vowel Reduction", FieldTier.Basic);

            if (p.ReductionScope.enumValueIndex != (int)Firecrest.Systems.FaceCue.ReductionScope.Off)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.ReductionMode, "Eligibility", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc, p.ReductionStrength, "Strength", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.ReductionCeilingShape, "Shape", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.ReductionDurationGate, "Duration Gate", FieldTier.DevOnly);

                if (p.ReductionCeilingShape.enumValueIndex == (int)CeilingShape.Graded)
                {
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.ReductionGradedDurationWeight, "Duration Weight", FieldTier.DevOnly);
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.ReductionGradedCentralWeight, "Centralization Weight", FieldTier.DevOnly);
                }

                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ReductionRespectBasePose, "Respect Base Pose", FieldTier.Advanced);
            }
        }

        float VowelReductionBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ReductionScope, FieldTier.Basic);
            if (p.ReductionScope.enumValueIndex != (int)Firecrest.Systems.FaceCue.ReductionScope.Off)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.ReductionMode, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.ReductionStrength, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.ReductionCeilingShape, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ReductionDurationGate, FieldTier.DevOnly);
                if (p.ReductionCeilingShape.enumValueIndex == (int)CeilingShape.Graded)
                {
                    h += FaceCueEditorDrawers.FieldHeight(p.ReductionGradedDurationWeight, FieldTier.DevOnly);
                    h += FaceCueEditorDrawers.FieldHeight(p.ReductionGradedCentralWeight, FieldTier.DevOnly);
                }
                h += FaceCueEditorDrawers.FieldHeight(p.ReductionRespectBasePose, FieldTier.Advanced);
            }
            return h;
        }

        float EffortScalingBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseEffortScaling, FieldTier.Basic);
            if (!p.UseEffortScaling.boolValue) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.EffortBlendMode, FieldTier.Expert);

            if (p.EffortBlendMode.enumValueIndex == (int)Firecrest.Systems.FaceCue.EffortBlendMode.Blend)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.EffortLoudnessWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.EffortPitchWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.EffortSpectralWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.EffortRateWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.EffortDurationWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.BaseEffort, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.EffortMax, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.EffortWindowMs, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.EffortReadsSonorants, FieldTier.DevOnly);
                return h;
            }

            h += FaceCueEditorDrawers.FieldHeight(p.EffortSource, FieldTier.Expert);
            var src = (EffortSource)p.EffortSource.enumValueIndex;
            if (src == EffortSource.Manual)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.ManualEffort, FieldTier.Expert);
            }
            else
            {
                h += FaceCueEditorDrawers.FieldHeight(p.BaseEffort, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.EffortMax, FieldTier.Basic);
                if (src != EffortSource.ClipLoudness)
                    h += FaceCueEditorDrawers.FieldHeight(p.EffortWindowMs, FieldTier.Advanced);

                if (src == EffortSource.LoudnessDeviation || src == EffortSource.PitchDeviation)
                    h += FaceCueEditorDrawers.FieldHeight(p.EffortReadsSonorants, FieldTier.DevOnly);
            }
            return h;
        }

        void EffortScalingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseEffortScaling, "Use Effort Modulation", FieldTier.Basic);

            if (!p.UseEffortScaling.boolValue) return;

            bc.y += FaceCueEditorDrawers.Field(bc, p.EffortBlendMode, "Reading", FieldTier.Expert);

            if (p.EffortBlendMode.enumValueIndex == (int)Firecrest.Systems.FaceCue.EffortBlendMode.Blend)
            {


                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortLoudnessWeight, "Loudness Weight", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortPitchWeight, "Pitch Weight", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortSpectralWeight, "Brightness Weight", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortRateWeight, "Pace Weight", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortDurationWeight, "Vowel Length Weight", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.BaseEffort, "Base Effort", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortMax, "Effort Ceiling", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortWindowMs, "Effort Window (ms)", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortReadsSonorants, "Resonant Consonants", FieldTier.DevOnly);
                return;
            }

            bc.y += FaceCueEditorDrawers.Field(bc, p.EffortSource, "Effort Source", FieldTier.Expert);

            var src = (EffortSource)p.EffortSource.enumValueIndex;
            if (src == EffortSource.Manual)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.ManualEffort, "Manual Effort", FieldTier.Expert);
            }
            else
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.BaseEffort, "Base Effort", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.EffortMax, "Effort Ceiling", FieldTier.Basic);
                if (src != EffortSource.ClipLoudness)
                    bc.y += FaceCueEditorDrawers.Field(bc, p.EffortWindowMs, "Effort Window (ms)", FieldTier.Advanced);
                if (src == EffortSource.LoudnessDeviation || src == EffortSource.PitchDeviation)
                    bc.y += FaceCueEditorDrawers.Field(bc, p.EffortReadsSonorants, "Resonant Consonants", FieldTier.DevOnly);
            }
        }



        float ChannelsBodyHeight(PropCache p)
        {
            float h = 0f;
            if (SingleChannel(p))
            {
                h += FaceCueEditorDrawers.FieldHeight(p.GainBlendSource, FieldTier.Basic);


                if (p.GainBlendSource.intValue == (int)GainBlendSource.Static)
                    h += FaceCueEditorDrawers.FieldHeight(p.AxisLean, FieldTier.Basic);
            }
            return h;
        }

        float LoudnessSignalBodyHeight(PropCache p, SerializedProperty property)
        {


            float h = FaceCueEditorDrawers.FieldHeight(p.IntensitySource, FieldTier.Basic);
            if (p.IntensitySource.enumValueIndex == (int)IntensitySource.Static)
                return h + FaceCueEditorDrawers.FieldHeight(p.StaticIntensity, FieldTier.Expert);

            if (p.IntensitySource.enumValueIndex == (int)IntensitySource.Hybrid)
                h += FaceCueEditorDrawers.FieldHeight(p.HybridBakedSource, FieldTier.Expert);

            h += FaceCueEditorDrawers.FieldHeight(p.LoudnessSmoothingSpeed, FieldTier.Advanced);
            bool showAmplitudeDeps =
                p.IntensitySource.enumValueIndex == (int)IntensitySource.LiveAmplitude
                || p.IntensitySource.enumValueIndex == (int)IntensitySource.Hybrid;
            if (showAmplitudeDeps)
                h += FaceCueEditorDrawers.FieldHeight(p.LoudnessAmplitudeFloor, FieldTier.Expert);
            if (ReadsBakedAmplitude(p))
                h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "LoudContrast", false),
                    LoudnessContrastBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "LoudTiming", false),
                LoudnessTimingBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "LoudResponse", false),
                LoudnessResponseBody_H(p), withLine: false, nested: true);


            if (showAmplitudeDeps)
                h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "LoudAudioAnalysis", false),
                    AudioAnalysisBody_H(p), withLine: false, nested: true);
            return h;
        }





        float LoudnessTimingBody_H(PropCache p)
        {
            float h = 0f;
            if (ReadsBakedAmplitude(p))
                h += FaceCueEditorDrawers.FieldHeight(p.AmplitudeOffsetSource, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.LoudnessReleaseSpeed, FieldTier.Expert);
            if (ReadsBakedIntensity(p))
                h += FaceCueEditorDrawers.FieldHeight(p.GapFalloffSpeed, FieldTier.DevOnly);
            return h;
        }




        float LoudnessResponseBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.VowelIntensityCurve, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ConsonantIntensityCurve, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.BaseIntensityMode, FieldTier.DevOnly);
            if ((BaseIntensityMode)p.BaseIntensityMode.enumValueIndex == BaseIntensityMode.Lerp)
                h += FaceCueEditorDrawers.FieldHeight(p.AudioIntensityInfluence, FieldTier.DevOnly);
            return h;
        }










        float ProminenceIngredientsBody_H(PropCache p, SerializedProperty property)
        {
            float h = FaceCueEditorDrawers.TitleHeight(null, Fold(property, "PromIngredientsVowel", true),
                ProminenceVowelIngredientsBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "PromIngredientsNoisy", true),
                ProminenceNoisyIngredientsBody_H(p), withLine: false, nested: true);
            return h;
        }

        float ProminenceVowelIngredientsBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ProminenceValueFeature, FieldTier.DevOnly);
            if (p.ProminenceValueFeature.enumValueIndex == (int)ProminenceValueFeature.Both)
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceValueCombineRule, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ProminencePitchContrast, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ProminenceLoudnessContrast, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ProminenceSonorantIngredient, FieldTier.DevOnly);
            return h;
        }

        float ProminenceNoisyIngredientsBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ProminenceObstruentContrast, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ObstruentProminenceBaseline, FieldTier.DevOnly);
            return h;
        }

        float ProminenceResponseBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ProminenceResponse, FieldTier.DevOnly);

            if (p.ProminenceResponse.enumValueIndex == (int)ProminenceResponse.Linear)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceLinearCentre, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceLinearSlope, FieldTier.DevOnly);
            }


            h += FaceCueEditorDrawers.FieldHeight(p.ProminenceBandCutMultiplier, FieldTier.DevOnly);
            return h;
        }

        float ProminenceCoverageBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ProminenceDrivenSet, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ProminenceShrinkageK, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ProminenceFillMode, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ProminenceRestFallback, FieldTier.DevOnly);
            return h;
        }

        float ProminenceRestFadeBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ProminenceRestFadeEnabled, FieldTier.Advanced);
            if (p.ProminenceRestFadeEnabled.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceRestFadeSeconds, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceRestFadeCurve, FieldTier.Expert);
            }
            return h;
        }

        float ProminenceSpreadBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ProminenceSpreadEnabled, FieldTier.Expert);
            if (p.ProminenceSpreadEnabled.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceSpreadThreshold, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceSpreadCarry, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceSpreadFollowing, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceSpreadRemainder, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceSpreadPreceding, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceSpreadNextWord, FieldTier.DevOnly);
            }
            return h;
        }

        float ProminenceSignalBodyHeight(PropCache p, SerializedProperty property)
        {

            float h = FaceCueEditorDrawers.FieldHeight(p.ProminenceSignalSource, FieldTier.Basic);
            if (p.ProminenceSignalSource.enumValueIndex == (int)ProminenceSignalSource.Static)
                return h + FaceCueEditorDrawers.FieldHeight(p.StaticProminence, FieldTier.Advanced);

            h += FaceCueEditorDrawers.FieldHeight(p.ProminenceSmoothingSpeed, FieldTier.Advanced);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "PromIngredients", false),
                ProminenceIngredientsBody_H(p, property), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "PromCoverage", false),
                ProminenceCoverageBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "PromResponse", false),
                ProminenceResponseBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "PromSpread", false),
                ProminenceSpreadBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "PromRestFade", false),
                ProminenceRestFadeBody_H(p), withLine: false, nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "PromFloors", false),
                ProminenceFloorsBodyHeight(p), withLine: false, nested: true);
            return h;
        }

        float ProminenceFloorsBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ProminenceStressFloorEnabled, FieldTier.Advanced);
            if (p.ProminenceStressFloorEnabled.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceStressFloor, FieldTier.Advanced);
            if (AnyFinalFloorEnabled(p))
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceFinalFloorScope, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ProminenceClipFinalFloorEnabled, FieldTier.Advanced);
            if (p.ProminenceClipFinalFloorEnabled.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.ProminenceClipFinalFloor, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.ProminencePhraseFinalFloorEnabled, FieldTier.Advanced);
            if (p.ProminencePhraseFinalFloorEnabled.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.ProminencePhraseFinalFloor, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.ProminencePhrasePauseSeconds, FieldTier.Expert);
            }
            return h;
        }

        float BasePoseBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseMinimumSpokenPose, FieldTier.Basic);
            if (p.UseMinimumSpokenPose.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.MinimumSpokenPoseScale, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.ResidualBasePoseScale, FieldTier.Advanced);
            return h;
        }

        float IntraSpeechResidualBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.IsrMode, FieldTier.Basic);
            if (p.IsrMode.enumValueIndex != (int)IsrMode.None)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.IsrResidualSource, FieldTier.Advanced);
                h += FaceCueEditorDrawers.TitleHeight(null, IsrThresholdBodyHeight(p), nested: true);
                if (p.IsrMode.enumValueIndex == (int)IsrMode.Fade)
                    h += FaceCueEditorDrawers.TitleHeight(null, IsrDeArtBodyHeight(p), nested: true);
                else
                    h += FaceCueEditorDrawers.TitleHeight(null, IsrHoldBodyHeight(p), nested: true);
                if (p.IsrMode.enumValueIndex == (int)IsrMode.HoldAndFade || p.IsrMode.enumValueIndex == (int)IsrMode.Fade)
                    h += FaceCueEditorDrawers.TitleHeight(null, IsrFadeBodyHeight(p), nested: true);
                h += FaceCueEditorDrawers.TitleHeight(null, IsrBlendBodyHeight(p), nested: true);
            }
            return h;
        }

        float IsrThresholdBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.IsrThresholdMode, FieldTier.DevOnly);
            if (p.IsrThresholdMode.enumValueIndex == (int)IsrThresholdMode.CohenMassaroWindow)
                h += FaceCueEditorDrawers.FieldHeight(p.IsrCohenMassaroOffsetMs, FieldTier.DevOnly);
            else
                h += FaceCueEditorDrawers.FieldHeight(p.IsrCustomThresholdMs, FieldTier.DevOnly);
            return h;
        }

        float IsrHoldBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.IsrHoldTarget, FieldTier.Advanced);
            if (p.IsrHoldTarget.enumValueIndex == (int)IsrHoldTarget.Spoken
                && p.IsrResidualSource.enumValueIndex != (int)IsrResidualSource.Composed)
                h += FaceCueEditorDrawers.FieldHeight(p.IsrSpokenGain, FieldTier.Advanced);
            if (p.IsrMode.enumValueIndex == (int)IsrMode.HoldAndFade)
                h += FaceCueEditorDrawers.FieldHeight(p.IsrHoldDurationMs, FieldTier.Advanced);
            return h;
        }

        float IsrDeArtBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.IsrDeArticulationTarget, FieldTier.Basic);
            if (p.IsrDeArticulationTarget.enumValueIndex == (int)IsrHoldTarget.Spoken
                && p.IsrResidualSource.enumValueIndex != (int)IsrResidualSource.Composed)
                h += FaceCueEditorDrawers.FieldHeight(p.IsrSpokenGain, FieldTier.Advanced);
            return h;
        }

        float IsrBlendBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.IsrBlendIntoNext, FieldTier.Advanced);
            if (p.IsrBlendIntoNext.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.IsrBlendCapMs, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.IsrBlendMaxMode, FieldTier.DevOnly);
            }
            return h;
        }

        float IsrFadeBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.IsrFadeTarget, FieldTier.Basic);

            if (p.IsrResidualSource.enumValueIndex == (int)IsrResidualSource.Composed
                && p.IsrFadeTarget.enumValueIndex == (int)IsrFadeTarget.Base)
                h += FaceCueEditorDrawers.FieldHeight(p.IsrComposedBaseSource, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.IsrReferenceTailSeconds, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.IsrFadeDurationMultiplier, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.IsrFadeFit, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.UseIsrPerClassTails, FieldTier.DevOnly);
            if (p.UseIsrPerClassTails.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.IsrFallbackTailResolution, FieldTier.DevOnly);
                if (p.IsrFallbackTailResolution.enumValueIndex == (int)IsrFallbackTailResolution.ClassExtensions)
                    h += FaceCueEditorDrawers.FieldHeight(p.IsrNormalizeFallbackTail, FieldTier.DevOnly);
            }
            return h;
        }

        float InterSpeechPosturesBodyHeight(PropCache p)
        {
            float h = 0f;

            if (AnyPostClipStage(p))
                h += FaceCueEditorDrawers.TitleHeight(null, CommonBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, SustainSpokenBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, SettleBaseBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, StandbyBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, PrepareBodyHeight(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, ReadyBodyHeight(p), nested: true);

            if (AnyPostClipStage(p))
                h += FaceCueEditorDrawers.TitleHeight(null, InterruptionBodyHeight(p), nested: true);
            return h;
        }

        float InterruptionBodyHeight(PropCache p)
            => FaceCueEditorDrawers.FieldHeight(p.InterruptedLineMode, FieldTier.Expert);




        float CommonBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.HandoffAnchor, FieldTier.Advanced);
            h += p.HandoffAnchor.enumValueIndex == (int)HandoffAnchor.Peak
                ? FaceCueEditorDrawers.FieldHeight(p.HandoffPeakOffsetMs, FieldTier.Advanced)
                : FaceCueEditorDrawers.FieldHeight(p.HandoffCueEndOffsetMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.ResidualSmoothing, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ResidualFadeOutMs, FieldTier.Advanced);
            return h;
        }



        float SustainSpokenBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.Sustain, FieldTier.Basic);
            if (p.Sustain.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.SustainPose, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.SustainHoldSeconds, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.SustainFadeSeconds, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.UseSustainPerClassTails, FieldTier.DevOnly);
                if (p.UseSustainPerClassTails.boolValue)
                {
                    h += FaceCueEditorDrawers.FieldHeight(p.SustainFallbackTailResolution, FieldTier.DevOnly);
                    if (p.SustainFallbackTailResolution.enumValueIndex == (int)IsrFallbackTailResolution.ClassExtensions)
                        h += FaceCueEditorDrawers.FieldHeight(p.SustainNormalizeFallbackTail, FieldTier.DevOnly);
                }
            }
            return h;
        }


        float SettleBaseBodyHeight(PropCache p)
        {
            if (!p.Sustain.boolValue || p.SustainPose.enumValueIndex != (int)SustainPose.Base) return 0f;
            float h = FaceCueEditorDrawers.FieldHeight(p.SustainDeArticulateSeconds, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.SustainBaseScaleWithMaster, FieldTier.Expert);
            return h;
        }



        static bool AnyPostClipStage(PropCache p)
            => p.Sustain.boolValue || p.StandbyMode.enumValueIndex != (int)StandbyMode.Neutral;

        float StandbyBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.StandbyMode, FieldTier.Basic);
            if (p.StandbyMode.enumValueIndex != (int)StandbyMode.Neutral)
            {

                if (!p.Sustain.boolValue)
                    h += FaceCueEditorDrawers.FieldHeight(p.StandbyDeArticulateSeconds, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.StandbyScaleWithMaster, FieldTier.Expert);
                if (p.StandbyMode.enumValueIndex == (int)StandbyMode.Fade)
                {
                    h += FaceCueEditorDrawers.FieldHeight(p.StandbyHoldSeconds, FieldTier.Basic);
                    h += FaceCueEditorDrawers.FieldHeight(p.StandbyFadeSeconds, FieldTier.Basic);
                }
            }
            return h;
        }

        float PrepareBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.Prepare, FieldTier.Basic);

            if (p.Prepare.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.PrepareSource, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.PrepareFadeInSeconds, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.PrepareHoldSeconds, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.PrepareBlendCapMs, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.PrepareScaleWithMaster, FieldTier.Advanced);
            }
            return h;
        }

        float ReadyBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ReadySource, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.ReadyEnterSeconds, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.ReadyReleaseSeconds, FieldTier.Advanced);

            if (p.StandbyMode.enumValueIndex == (int)StandbyMode.Fade)
                h += FaceCueEditorDrawers.FieldHeight(p.ReadyFadeReturn, FieldTier.DevOnly);

            if (p.Sustain.boolValue && p.StandbyMode.enumValueIndex != (int)StandbyMode.Neutral)
                h += FaceCueEditorDrawers.FieldHeight(p.ReadyReleaseTarget, FieldTier.DevOnly);
            return h;
        }

        float AudioAnalysisBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.AudioExtractionMode, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.AudioScalingMode, FieldTier.Advanced);
            var mode = (AmplitudeScalingMode)p.AudioScalingMode.enumValueIndex;
            if (mode == AmplitudeScalingMode.Logarithmic)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.AudioLogMin, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.AudioLogMax, FieldTier.Advanced);
            }
            else
            {
                h += FaceCueEditorDrawers.FieldHeight(p.AudioLowCutoff, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.AudioHighCutoff, FieldTier.Advanced);
            }
            h += FaceCueEditorDrawers.FieldHeight(p.AudioSmoothingFactor, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.AudioAttackRatio, FieldTier.Advanced);
            return h;
        }

        void AudioAnalysisBody_D(Rect inner, PropCache p, SerializedProperty property)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.AudioExtractionMode, "Extraction Mode", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.AudioScalingMode, "Scaling Mode", FieldTier.Advanced);

            var mode = (AmplitudeScalingMode)p.AudioScalingMode.enumValueIndex;
            if (mode == AmplitudeScalingMode.Logarithmic)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.AudioLogMin, "Low Cutoff", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc, p.AudioLogMax, "High Cutoff", FieldTier.Advanced);
            }
            else
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.AudioLowCutoff, "Low Cutoff", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc, p.AudioHighCutoff, "High Cutoff", FieldTier.Advanced);
            }
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.AudioSmoothingFactor, "Smoothing Factor", FieldTier.Advanced);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.AudioAttackRatio, "Attack Ratio", FieldTier.Advanced);
        }

        float PosteriorPoseBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.Basic);
            var mode = (PosteriorPoseMode)p.PosteriorPoseMode.enumValueIndex;
            if (mode == PosteriorPoseMode.Clamp)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.PosteriorClampMin, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.PosteriorClampMax, FieldTier.DevOnly);
            }
            return h;
        }

        void PosteriorPoseBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.SegmentedRowField(bc, p.PosteriorPoseMode, "Mode",
                FieldTier.Basic, PosteriorPoseSegments);
            var mode = (PosteriorPoseMode)p.PosteriorPoseMode.enumValueIndex;
            if (mode == PosteriorPoseMode.Clamp)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.PosteriorClampMin, "Min", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.PosteriorClampMax, "Max", FieldTier.DevOnly);
            }
        }

        void DrawChannelsBody(Rect inner, PropCache p)
        {
            var bc = inner;




            if (SingleChannel(p))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.GainBlendSource, "Lean Source", FieldTier.Basic);



                if (p.GainBlendSource.intValue == (int)GainBlendSource.Static)
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.AxisLean, "Prominence ↔ Loudness", FieldTier.Basic);
            }
        }

        void DrawLoudnessSignalBody(Rect inner, PropCache p, SerializedProperty property)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.IntensitySource, "Loudness Source", FieldTier.Basic);

            if (p.IntensitySource.enumValueIndex == (int)IntensitySource.Static)
            {
                FaceCueEditorDrawers.Field(bc, p.StaticIntensity, "Static Level", FieldTier.Expert);
                return;
            }

            if (p.IntensitySource.enumValueIndex == (int)IntensitySource.Hybrid)
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.HybridBakedSource, "Hybrid Baked Source", FieldTier.Expert);

            bc.y += FaceCueEditorDrawers.Field(bc,
                p.LoudnessSmoothingSpeed, "Loudness Smoothing", FieldTier.Advanced, suffix: "Hz");

            bool showAmplitudeDeps =
                p.IntensitySource.enumValueIndex == (int)IntensitySource.LiveAmplitude
                || p.IntensitySource.enumValueIndex == (int)IntensitySource.Hybrid;
            if (showAmplitudeDeps)
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.LoudnessAmplitudeFloor, "Live Amplitude Floor", FieldTier.Expert);

            if (ReadsBakedAmplitude(p))
            {
                bool contrastExpanded = Fold(property, "LoudContrast", false);
                bc.y += FaceCueEditorDrawers.Title(bc, "Contrast", null, ref contrastExpanded,
                    LoudnessContrastBody_H(p), b => LoudnessContrastBody_D(b, p),
                    withLine: false, nested: true);
                SetFold(property, "LoudContrast", contrastExpanded);
            }

            bool timingExpanded = Fold(property, "LoudTiming", false);
            bc.y += FaceCueEditorDrawers.Title(bc, "Timing", null, ref timingExpanded,
                LoudnessTimingBody_H(p), b => LoudnessTimingBody_D(b, p),
                withLine: false, nested: true);
            SetFold(property, "LoudTiming", timingExpanded);

            bool responseExpanded = Fold(property, "LoudResponse", false);
            bc.y += FaceCueEditorDrawers.Title(bc, "Response", null, ref responseExpanded,
                LoudnessResponseBody_H(p), b => LoudnessResponseBody_D(b, p),
                withLine: false, nested: true);
            SetFold(property, "LoudResponse", responseExpanded);

            if (showAmplitudeDeps)
            {
                bool analysisExpanded = Fold(property, "LoudAudioAnalysis", false);
                bc.y += FaceCueEditorDrawers.Title(bc, "Audio Analysis", null, ref analysisExpanded,
                    AudioAnalysisBody_H(p), a => AudioAnalysisBody_D(a, p, property),
                    withLine: false, nested: true);
                SetFold(property, "LoudAudioAnalysis", analysisExpanded);
            }
        }




        float LoudnessContrastBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.AmplitudeContrastMode, FieldTier.Advanced);
            var mode = (AmplitudeContrastMode)p.AmplitudeContrastMode.enumValueIndex;
            if (mode == AmplitudeContrastMode.Off) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.AmplitudeContrastStrength, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.AmplitudeContrastWindowMs, FieldTier.Expert);
            if (mode == AmplitudeContrastMode.SpeechRate)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.AmplitudeContrastRateWindowMs, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.AmplitudeContrastRateReference, FieldTier.DevOnly);
            }
            return h;
        }


        void LoudnessContrastBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.AmplitudeContrastMode, "Contrast Source", FieldTier.Advanced);
            var mode = (AmplitudeContrastMode)p.AmplitudeContrastMode.enumValueIndex;
            if (mode == AmplitudeContrastMode.Off) return;

            bc.y += FaceCueEditorDrawers.Field(bc, p.AmplitudeContrastStrength, "Contrast", FieldTier.Advanced);
            bc.y += FaceCueEditorDrawers.Field(bc, p.AmplitudeContrastWindowMs, "Reference Window", FieldTier.Expert);
            if (mode == AmplitudeContrastMode.SpeechRate)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.AmplitudeContrastRateWindowMs, "Rate Window", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.AmplitudeContrastRateReference, "Full Contrast At", FieldTier.DevOnly);
            }
        }



        void LoudnessTimingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            if (ReadsBakedAmplitude(p))
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.AmplitudeOffsetSource, "Amplitude Offset", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.LoudnessReleaseSpeed, "Loudness Release", FieldTier.Expert, suffix: "Hz");
            if (ReadsBakedIntensity(p))
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.GapFalloffSpeed, "Gap Falloff", FieldTier.DevOnly, suffix: "Hz");
        }

        void LoudnessResponseBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.VowelIntensityCurve, "Vowel Intensity Curve", FieldTier.Expert);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConsonantIntensityCurve, "Consonant Intensity Curve", FieldTier.Expert);

            var baseMode = (BaseIntensityMode)p.BaseIntensityMode.enumValueIndex;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.BaseIntensityMode, "Per-Class Contribution", FieldTier.DevOnly);
            if (baseMode == BaseIntensityMode.Lerp)
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.AudioIntensityInfluence, "Audio Intensity Influence", FieldTier.DevOnly);
        }

        float GainFloorsBodyHeight(PropCache p) =>
            FaceCueEditorDrawers.FieldHeight(p.VowelIntensityFloor, FieldTier.Basic)
            + FaceCueEditorDrawers.FieldHeight(p.ConsonantIntensityFloor, FieldTier.Basic);

        void DrawGainFloorsBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.VowelIntensityFloor, "Vowel Floor", FieldTier.Basic);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConsonantIntensityFloor, "Consonant Floor", FieldTier.Basic);
        }

        void ProminenceIngredientsBody_D(Rect inner, PropCache p, SerializedProperty property)
        {
            var bc = inner;
            bool vowelExpanded = Fold(property, "PromIngredientsVowel", true);
            bc.y += FaceCueEditorDrawers.Title(bc, "Vowels & Resonant Consonants", null, ref vowelExpanded,
                ProminenceVowelIngredientsBody_H(p), b => ProminenceVowelIngredientsBody_D(b, p),
                withLine: false, nested: true);
            SetFold(property, "PromIngredientsVowel", vowelExpanded);

            bool noisyExpanded = Fold(property, "PromIngredientsNoisy", true);
            bc.y += FaceCueEditorDrawers.Title(bc, "Noisy Consonants", null, ref noisyExpanded,
                ProminenceNoisyIngredientsBody_H(p), b => ProminenceNoisyIngredientsBody_D(b, p),
                withLine: false, nested: true);
            SetFold(property, "PromIngredientsNoisy", noisyExpanded);
        }

        void ProminenceVowelIngredientsBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceValueFeature, "Prominence Value Feature", FieldTier.DevOnly);
            if (p.ProminenceValueFeature.enumValueIndex == (int)ProminenceValueFeature.Both)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceValueCombineRule, "Prominence Value Combine Rule", FieldTier.DevOnly);
            }
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminencePitchContrast, "Pitch Contrast", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceLoudnessContrast, "Loudness Contrast", FieldTier.DevOnly);


            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceSonorantIngredient, "Resonant Consonants", FieldTier.DevOnly);
        }

        void ProminenceNoisyIngredientsBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceObstruentContrast, "Noisy Consonant Contrast", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ObstruentProminenceBaseline, "Noisy Consonant Baseline", FieldTier.DevOnly);
        }

        void ProminenceResponseBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceResponse, "Prominence Response", FieldTier.DevOnly);
            bool linear = p.ProminenceResponse.enumValueIndex == (int)ProminenceResponse.Linear;
            if (linear)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceLinearCentre, "Ordinary Shape", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceLinearSlope, "Shape Per Step", FieldTier.DevOnly);
            }
            using (new EditorGUI.DisabledScope(linear))
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceBandCutMultiplier, "Prominence Band Cut", FieldTier.DevOnly);
            }
        }

        void ProminenceCoverageBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceDrivenSet, "Emphasis Set", FieldTier.Expert);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceShrinkageK, "Short Line Damping", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceFillMode, "Prominence Fill Mode", FieldTier.Expert);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceRestFallback, "Prominence Rest Fallback", FieldTier.DevOnly);
        }

        void ProminenceRestFadeBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceRestFadeEnabled, "Rest Fade", FieldTier.Advanced);
            if (p.ProminenceRestFadeEnabled.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceRestFadeSeconds, "Rest Fade Seconds", FieldTier.Advanced, suffix: "s");
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceRestFadeCurve, "Rest Fade Curve", FieldTier.Expert);
            }
        }

        void ProminenceSpreadBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceSpreadEnabled, "Emphasis Spread", FieldTier.Expert);
            if (p.ProminenceSpreadEnabled.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceSpreadThreshold, "Spread Threshold", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceSpreadCarry, "Spread Carry", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceSpreadFollowing, "Following Syllable", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceSpreadRemainder, "Rest Of Word", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceSpreadPreceding, "Preceding Syllable", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceSpreadNextWord, "Next Word", FieldTier.DevOnly);
            }
        }

        void DrawProminenceSignalBody(Rect inner, PropCache p, SerializedProperty property)
        {
            var bc = inner;

            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceSignalSource, "Prominence Source", FieldTier.Basic);
            if (p.ProminenceSignalSource.enumValueIndex == (int)ProminenceSignalSource.Static)
            {
                FaceCueEditorDrawers.Field(bc, p.StaticProminence, "Static Level", FieldTier.Advanced);
                return;
            }

            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceSmoothingSpeed, "Prominence Smoothing", FieldTier.Advanced, suffix: "Hz");

            bool ingredientsExpanded = Fold(property, "PromIngredients", false);
            bc.y += FaceCueEditorDrawers.Title(bc, "Ingredients", null, ref ingredientsExpanded,
                ProminenceIngredientsBody_H(p, property), b => ProminenceIngredientsBody_D(b, p, property),
                withLine: false, nested: true);
            SetFold(property, "PromIngredients", ingredientsExpanded);



            bool coverageExpanded = Fold(property, "PromCoverage", false);
            bc.y += FaceCueEditorDrawers.Title(bc, "Coverage", null, ref coverageExpanded,
                ProminenceCoverageBody_H(p), b => ProminenceCoverageBody_D(b, p),
                withLine: false, nested: true);
            SetFold(property, "PromCoverage", coverageExpanded);

            bool responseExpanded = Fold(property, "PromResponse", false);
            bc.y += FaceCueEditorDrawers.Title(bc, "Response", null, ref responseExpanded,
                ProminenceResponseBody_H(p), b => ProminenceResponseBody_D(b, p),
                withLine: false, nested: true);
            SetFold(property, "PromResponse", responseExpanded);



            bool spreadExpanded = Fold(property, "PromSpread", false);
            bc.y += FaceCueEditorDrawers.Title(bc, "Emphasis Spread", null, ref spreadExpanded,
                ProminenceSpreadBody_H(p), b => ProminenceSpreadBody_D(b, p),
                withLine: false, nested: true);
            SetFold(property, "PromSpread", spreadExpanded);

            bool restFadeExpanded = Fold(property, "PromRestFade", false);
            bc.y += FaceCueEditorDrawers.Title(bc, "Rest Fade", null, ref restFadeExpanded,
                ProminenceRestFadeBody_H(p), b => ProminenceRestFadeBody_D(b, p),
                withLine: false, nested: true);
            SetFold(property, "PromRestFade", restFadeExpanded);





            bool floorsExpanded = Fold(property, "PromFloors", false);
            bc.y += FaceCueEditorDrawers.Title(bc, "Floors", null, ref floorsExpanded,
                ProminenceFloorsBodyHeight(p), floors => DrawProminenceFloorsBody(floors, p),
                withLine: false, nested: true);
            SetFold(property, "PromFloors", floorsExpanded);
        }


        static bool AnyFinalFloorEnabled(PropCache p) =>
            p.ProminenceClipFinalFloorEnabled.boolValue || p.ProminencePhraseFinalFloorEnabled.boolValue;

        void DrawProminenceFloorsBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceStressFloorEnabled, "Lexical Stress Floor", FieldTier.Advanced);
            if (p.ProminenceStressFloorEnabled.boolValue)
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceStressFloor, "Stress Floor", FieldTier.Advanced);
            if (AnyFinalFloorEnabled(p))
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceFinalFloorScope, "Final Floor Scope", FieldTier.Expert);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminenceClipFinalFloorEnabled, "Clip-Final Floor", FieldTier.Advanced);
            if (p.ProminenceClipFinalFloorEnabled.boolValue)
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminenceClipFinalFloor, "Clip-Final Floor Value", FieldTier.Advanced);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ProminencePhraseFinalFloorEnabled, "Phrase-Final Floor", FieldTier.Advanced);
            if (p.ProminencePhraseFinalFloorEnabled.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminencePhraseFinalFloor, "Phrase-Final Floor Value", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ProminencePhrasePauseSeconds, "Phrase Pause Threshold", FieldTier.Expert, suffix: "s");
            }
        }

        void DrawBasePoseBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseMinimumSpokenPose, "Use Minimum Spoken Pose", FieldTier.Basic);
            if (p.UseMinimumSpokenPose.boolValue)
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.MinimumSpokenPoseScale, "Minimum Spoken Pose Scale", FieldTier.Advanced);


            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ResidualBasePoseScale, "Residual Base Pose Scale", FieldTier.Advanced);
        }

        void DrawIntraSpeechResidualBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrMode, "Mode", FieldTier.Basic);
            if (p.IsrMode.enumValueIndex != (int)IsrMode.None)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrResidualSource, "Capture Source", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Title(bc, "Threshold", null,
                    IsrThresholdBodyHeight(p), r => DrawIsrThresholdBody(r, p), nested: true);
                if (p.IsrMode.enumValueIndex == (int)IsrMode.Fade)
                    bc.y += FaceCueEditorDrawers.Title(bc, "De-articulation", null,
                        IsrDeArtBodyHeight(p), r => DrawIsrDeArtBody(r, p), nested: true);
                else
                    bc.y += FaceCueEditorDrawers.Title(bc, "Hold", null,
                        IsrHoldBodyHeight(p), r => DrawIsrHoldBody(r, p), nested: true);
                if (p.IsrMode.enumValueIndex == (int)IsrMode.HoldAndFade || p.IsrMode.enumValueIndex == (int)IsrMode.Fade)
                    bc.y += FaceCueEditorDrawers.Title(bc, "Fade", null,
                        IsrFadeBodyHeight(p), r => DrawIsrFadeBody(r, p), nested: true);
                bc.y += FaceCueEditorDrawers.Title(bc, "Tail Blend", null,
                    IsrBlendBodyHeight(p), r => DrawIsrBlendBody(r, p), nested: true);
            }
        }

        void DrawIsrThresholdBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrThresholdMode, "Mode", FieldTier.DevOnly);
            if (p.IsrThresholdMode.enumValueIndex == (int)IsrThresholdMode.CohenMassaroWindow)
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrCohenMassaroOffsetMs, "Window Offset (ms)", FieldTier.DevOnly);
            else
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrCustomThresholdMs, "Custom (ms)", FieldTier.DevOnly);
        }

        void DrawIsrHoldBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrHoldTarget, "Target", FieldTier.Advanced);
            if (p.IsrHoldTarget.enumValueIndex == (int)IsrHoldTarget.Spoken
                && p.IsrResidualSource.enumValueIndex != (int)IsrResidualSource.Composed)
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrSpokenGain, "Spoken Gain", FieldTier.Advanced);
            if (p.IsrMode.enumValueIndex == (int)IsrMode.HoldAndFade)
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrHoldDurationMs, "Duration (ms)", FieldTier.Advanced);
        }

        void DrawIsrDeArtBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrDeArticulationTarget, "Waypoint", FieldTier.Basic);
            if (p.IsrDeArticulationTarget.enumValueIndex == (int)IsrHoldTarget.Spoken
                && p.IsrResidualSource.enumValueIndex != (int)IsrResidualSource.Composed)
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrSpokenGain, "Spoken Gain", FieldTier.Advanced);
        }

        void DrawIsrBlendBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrBlendIntoNext, "Into Next", FieldTier.Advanced);
            if (p.IsrBlendIntoNext.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrBlendCapMs, "Cap (ms)", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrBlendMaxMode, "Combine", FieldTier.DevOnly);
            }
        }

        void DrawIsrFadeBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrFadeTarget, "Target", FieldTier.Basic);
            if (p.IsrResidualSource.enumValueIndex == (int)IsrResidualSource.Composed
                && p.IsrFadeTarget.enumValueIndex == (int)IsrFadeTarget.Base)
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrComposedBaseSource, "Composed Base Source", FieldTier.Advanced);
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrReferenceTailSeconds, "Reference Tail (s)", FieldTier.Basic);
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrFadeDurationMultiplier, "Duration Multiplier", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc, p.IsrFadeFit, "On Short Gap", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc, p.UseIsrPerClassTails, "Per-Class Tails", FieldTier.DevOnly);
            if (p.UseIsrPerClassTails.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.IsrFallbackTailResolution, "Fallback Tail Resolution", FieldTier.DevOnly);
                if (p.IsrFallbackTailResolution.enumValueIndex == (int)IsrFallbackTailResolution.ClassExtensions)
                    bc.y += FaceCueEditorDrawers.Field(bc, p.IsrNormalizeFallbackTail, "Normalize Fallbacks To Default", FieldTier.DevOnly);
            }
        }

        void DrawInterSpeechPosturesBody(Rect inner, PropCache p)
        {
            var bc = inner;

            if (AnyPostClipStage(p))
                bc.y += FaceCueEditorDrawers.Title(bc, "Common", null, CommonBodyHeight(p), r => DrawCommonBody(r, p), nested: true);
            bc.y += FaceCueEditorDrawers.Title(bc, "Sustain Spoken", null, SustainSpokenBodyHeight(p), r => DrawSustainSpokenBody(r, p), nested: true);
            bc.y += FaceCueEditorDrawers.Title(bc, "Settle Base", null, SettleBaseBodyHeight(p), r => DrawSettleBaseBody(r, p), nested: true);
            bc.y += FaceCueEditorDrawers.Title(bc, "Standby", null, StandbyBodyHeight(p), r => DrawStandbyBody(r, p), nested: true);
            bc.y += FaceCueEditorDrawers.Title(bc, "Prepare", null, PrepareBodyHeight(p), r => DrawPrepareBody(r, p), nested: true);
            bc.y += FaceCueEditorDrawers.Title(bc, "Ready", null, ReadyBodyHeight(p), r => DrawReadyBody(r, p), nested: true);

            if (AnyPostClipStage(p))
                bc.y += FaceCueEditorDrawers.Title(bc, "Interruption", null, InterruptionBodyHeight(p), r => DrawInterruptionBody(r, p), nested: true);
        }

        void DrawInterruptionBody(Rect inner, PropCache p)
            => FaceCueEditorDrawers.Field(inner, p.InterruptedLineMode, "Mode", FieldTier.Expert);

        void DrawCommonBody(Rect inner, PropCache p)
        {
            var bc = inner;


            bc.y += FaceCueEditorDrawers.Field(bc, p.HandoffAnchor, "Cut From", FieldTier.Advanced);
            bc.y += p.HandoffAnchor.enumValueIndex == (int)HandoffAnchor.Peak
                ? FaceCueEditorDrawers.Field(bc, p.HandoffPeakOffsetMs, "Offset (ms)", FieldTier.Advanced)
                : FaceCueEditorDrawers.Field(bc, p.HandoffCueEndOffsetMs, "Offset (ms)", FieldTier.Advanced);
            bc.y += FaceCueEditorDrawers.Field(bc, p.ResidualSmoothing, "Smoothing", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc, p.ResidualFadeOutMs, "Give-Way Fade (ms)", FieldTier.Advanced);
        }

        void DrawSustainSpokenBody(Rect inner, PropCache p)
        {
            var bc = inner;

            bc.y += FaceCueEditorDrawers.Field(bc, p.Sustain, "Enable", FieldTier.Basic);
            if (p.Sustain.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.SustainPose, "Pose", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.SustainHoldSeconds, "Hold (s)", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.SustainFadeSeconds, "Fade (s)", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.UseSustainPerClassTails, "Per-Class Tails", FieldTier.DevOnly);
                if (p.UseSustainPerClassTails.boolValue)
                {
                    bc.y += FaceCueEditorDrawers.Field(bc, p.SustainFallbackTailResolution, "Fallback Tail Resolution", FieldTier.DevOnly);
                    if (p.SustainFallbackTailResolution.enumValueIndex == (int)IsrFallbackTailResolution.ClassExtensions)
                        bc.y += FaceCueEditorDrawers.Field(bc, p.SustainNormalizeFallbackTail, "Normalize Fallbacks To Default", FieldTier.DevOnly);
                }
            }
        }

        void DrawSettleBaseBody(Rect inner, PropCache p)
        {
            var bc = inner;

            if (!p.Sustain.boolValue || p.SustainPose.enumValueIndex != (int)SustainPose.Base) return;
            bc.y += FaceCueEditorDrawers.Field(bc, p.SustainDeArticulateSeconds, "De-Articulate (s)", FieldTier.Advanced);
            bc.y += FaceCueEditorDrawers.Field(bc, p.SustainBaseScaleWithMaster, "Scale With Master", FieldTier.Expert);
        }

        void DrawStandbyBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.StandbyMode, "Mode", FieldTier.Basic);
            if (p.StandbyMode.enumValueIndex != (int)StandbyMode.Neutral)
            {

                if (!p.Sustain.boolValue)
                    bc.y += FaceCueEditorDrawers.Field(bc, p.StandbyDeArticulateSeconds, "De-Articulate (s)", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc, p.StandbyScaleWithMaster, "Scale With Master", FieldTier.Expert);
                if (p.StandbyMode.enumValueIndex == (int)StandbyMode.Fade)
                {
                    bc.y += FaceCueEditorDrawers.Field(bc, p.StandbyHoldSeconds, "Hold Duration (s)", FieldTier.Basic);
                    bc.y += FaceCueEditorDrawers.Field(bc, p.StandbyFadeSeconds, "Fade Duration (s)", FieldTier.Basic);
                }
            }
        }

        void DrawPrepareBody(Rect inner, PropCache p)
        {
            var bc = inner;

            bc.y += FaceCueEditorDrawers.Field(bc, p.Prepare, "Enable", FieldTier.Basic);
            if (p.Prepare.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc, p.PrepareSource, "Source", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc, p.PrepareFadeInSeconds, "Fade In (s)", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.PrepareHoldSeconds, "Hold (s)", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc, p.PrepareBlendCapMs, "Blend Cap (ms)", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc, p.PrepareScaleWithMaster, "Scale With Master", FieldTier.Advanced);
            }
        }

        void DrawReadyBody(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc, p.ReadySource, "Source", FieldTier.Basic);
            bc.y += FaceCueEditorDrawers.Field(bc, p.ReadyEnterSeconds, "Enter Duration (s)", FieldTier.Advanced);
            bc.y += FaceCueEditorDrawers.Field(bc, p.ReadyReleaseSeconds, "Release Duration (s)", FieldTier.Advanced);
            if (p.StandbyMode.enumValueIndex == (int)StandbyMode.Fade)
                bc.y += FaceCueEditorDrawers.Field(bc, p.ReadyFadeReturn, "Fade Return", FieldTier.DevOnly);

            if (p.Sustain.boolValue && p.StandbyMode.enumValueIndex != (int)StandbyMode.Neutral)
                bc.y += FaceCueEditorDrawers.Field(bc, p.ReadyReleaseTarget, "Release Target", FieldTier.DevOnly);
        }

        const string ClaimBoostNote =
            "Take The Mouth From Others only works when Mode is Pull. Boost nudges the close rather than " +
            "holding it, so there is nothing to hold the other sources back with. Set Mode to Pull to use it.";

        const string ClaimPerRegionNote =
            "This character's mouth hands over as a whole region rather than shape by shape. Holding a " +
            "source back here then also silences the lingering mood behind it, so the face can go flatter " +
            "than the amounts below suggest. Set Lower Scope on the FaceCue Resolver to Per Shape if that reads wrong.";

        static float NoteWidth => EditorGUIUtility.currentViewWidth - 40f;



        static bool ShowClaimBoostNote(PropCache p)
            => p.ConstrictionEnforcementMode.intValue == (int)ConstrictionEnforcementMode.Boost;

        static bool ShowClaimPerRegionNote(PropCache p)
            => p.LowerScopeIsPerRegion;

        static bool ShowClaimOuter(PropCache p)
            => p.ConstrictionClaimsRegion.boolValue
               && p.ConstrictionClaimScope.intValue == (int)ConstrictionClaimScope.Mixed;

        static float LcTakingBody_H(PropCache p)
        {
            float h = 0f;
            if (ShowClaimBoostNote(p))
                h += FaceCueEditorDrawers.InfoBoxHeight(ClaimBoostNote, NoteWidth, FieldTier.Advanced);
            if (ShowClaimPerRegionNote(p))
                h += FaceCueEditorDrawers.InfoBoxHeight(ClaimPerRegionNote, NoteWidth, FieldTier.Advanced);

            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionClaimsRegion, FieldTier.Advanced);
            if (!p.ConstrictionClaimsRegion.boolValue) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionClaimScope, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionClaimInner, FieldTier.DevOnly);
            if (ShowClaimOuter(p))
                h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionClaimOuter, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ClaimFollowsFormedShape, FieldTier.DevOnly);
            return h;
        }

        static void LcTakingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            if (ShowClaimBoostNote(p))
                bc.y += FaceCueEditorDrawers.InfoBox(bc, ClaimBoostNote, MessageType.Warning, FieldTier.Advanced);
            if (ShowClaimPerRegionNote(p))
                bc.y += FaceCueEditorDrawers.InfoBox(bc, ClaimPerRegionNote, MessageType.Warning, FieldTier.Advanced);

            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionClaimsRegion, "Take The Mouth From Others", FieldTier.Advanced);
            if (!p.ConstrictionClaimsRegion.boolValue) return;

            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionClaimScope, "Claim Scope", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionClaimInner, "Claim Strength", FieldTier.DevOnly);


            if (ShowClaimOuter(p))
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ConstrictionClaimOuter, "Outer Strength", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ClaimFollowsFormedShape, "Give Way As It Forms", FieldTier.DevOnly);
        }



        static bool ResolveLowerScopeIsPerRegion(SerializedProperty p)
        {
            if (!(p?.serializedObject?.targetObject is Component host)) return false;
            var resolver = host.GetComponent<FaceCueResolver>();
            return resolver != null
                   && resolver.RegionScopeConfig.LowerScope == BlendUsageScope.PerRegion;
        }


        static bool ConstrictionGatesOnLevel(PropCache p)
            => p.ConstrictionIntensitySource.enumValueIndex != (int)ConstrictionIntensitySource.None;

        float ConstrictionEnforcementBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseConstrictionEnforcement, FieldTier.Basic);
            if (p.UseConstrictionEnforcement.boolValue)
            {
                h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.Expert);
                h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionIntensitySource, FieldTier.DevOnly);
                if (ConstrictionGatesOnLevel(p))
                    h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionEnforcementMinIntensity, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionEnforcementStrength, FieldTier.Basic);
                h += FaceCueEditorDrawers.FieldHeight(p.SmoothEnforcementTransitions, FieldTier.Advanced);

                h += FaceCueEditorDrawers.TitleHeight(null,
                    Fold(p.UseConstrictionEnforcement, LcGivingWayFold, true),
                    LcGivingWayBody_H(p), withLine: false, nested: true);
                h += FaceCueEditorDrawers.TitleHeight(null,
                    Fold(p.UseConstrictionEnforcement, LcPressingFold, true),
                    LcPressingBody_H(p), withLine: false, nested: true);
                h += FaceCueEditorDrawers.TitleHeight(null,
                    Fold(p.UseConstrictionEnforcement, LcClosingFold, true),
                    LcClosingBody_H(p), withLine: false, nested: true);
                h += FaceCueEditorDrawers.TitleHeight(null,
                    Fold(p.UseConstrictionEnforcement, LcReleasingFold, true),
                    LcReleasingBody_H(p), withLine: false, nested: true);
                h += FaceCueEditorDrawers.TitleHeight(null,
                    Fold(p.UseConstrictionEnforcement, LcTakingFold, true),
                    LcTakingBody_H(p), withLine: false, nested: true);
            }
            return h;
        }

        const string LcPressingFold = "ConstrictionPressing";
        const string LcGivingWayFold = "ConstrictionGivingWay";
        const string LcClosingFold = "ConstrictionClosing";
        const string LcReleasingFold = "ConstrictionReleasing";
        const string LcTakingFold = "ConstrictionTaking";





        float LcPressingBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.ConstrictionRelaxationVariation, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.UseConstrictionSettle, FieldTier.Advanced);
            if (!p.UseConstrictionSettle.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionSettleHoldMs, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionSettleFadeMs, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.UseConstrictionAuthorityFade, FieldTier.DevOnly);
            if (p.UseConstrictionAuthorityFade.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionAuthorityFadeAmount, FieldTier.DevOnly);
            return h;
        }

        float LcGivingWayBody_H(PropCache p)
        {
            float h = 0f;
            if (p.UseConstrictionLead.boolValue || p.UseConstrictionRelease.boolValue)
                h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionCrowdingResolution, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionShortestHoldMs, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.UsePacedContactHandOver, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.UseConstrictionRelaxation, FieldTier.Expert);
            if (p.UseConstrictionRelaxation.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionRelaxationFloor, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionRelaxationRoom, FieldTier.DevOnly);
            }
            h += FaceCueEditorDrawers.DropdownFieldHeight(FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.UseLimitedSmoothContacts, FieldTier.DevOnly);
            if (p.UseLimitedSmoothContacts.boolValue)
                h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.DevOnly);
            return h;
        }

        float LcClosingBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseConstrictionLead, FieldTier.Advanced);
            if (!p.UseConstrictionLead.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionLeadMs, FieldTier.Expert);
            h += FaceCueEditorDrawers.SegmentedRowFieldHeight(FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionLeadOpenScale, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionLeadFastestPoint, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionLeadCrowdingMode, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionLeadContestThreshold, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionLeadCrowdedScale, FieldTier.DevOnly);
            return h;
        }

        float LcReleasingBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseConstrictionRelease, FieldTier.Advanced);
            if (!p.UseConstrictionRelease.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionReleaseMs, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionReleaseOpenScale, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionReleaseCrowdingMode, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionReleaseContestThreshold, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.FieldHeight(p.ConstrictionReleaseCrowdedScale, FieldTier.DevOnly);
            return h;
        }


        [CourbetteLamellaHyphaBallonne(s_isochronismPilasterZwischenschach)] private const string kBordureKokedama = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("GUNWALE_FROGGING_MAINSPRING")] private sealed class CourbetteLamellaHyphaBallonne : System.Attribute { public CourbetteLamellaHyphaBallonne(string text) { _ = text; } }

        void LcPressingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionRelaxationVariation, "Contact To Contact Variation", FieldTier.Expert);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseConstrictionSettle, "Settle When Held", FieldTier.Advanced);
            if (!p.UseConstrictionSettle.boolValue) return;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionSettleHoldMs, "Full Strength For", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionSettleFadeMs, "Settles Over", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseConstrictionAuthorityFade, "Also Loosen Its Grip", FieldTier.DevOnly);
            if (p.UseConstrictionAuthorityFade.boolValue)
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ConstrictionAuthorityFadeAmount, "Grip Given Up", FieldTier.DevOnly);
        }

        void LcGivingWayBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            if (p.UseConstrictionLead.boolValue || p.UseConstrictionRelease.boolValue)
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ConstrictionCrowdingResolution, "When There Isn't Room", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.SegmentedRowField(bc, p.ConstrictionGiveUpOrder,
                "Gives Up First", FieldTier.Advanced, ConstrictionGiveUpSegments);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionShortestHoldMs, "Shortest Hold", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UsePacedContactHandOver, "Pace Back-To-Back Contacts", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseConstrictionRelaxation, "Ease Off When Crowded", FieldTier.Expert);
            if (p.UseConstrictionRelaxation.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ConstrictionRelaxationFloor, "Least It Takes", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.SegmentedRowField(bc, p.ConstrictionSoftestCloseSource,
                    "Least It Takes Source", FieldTier.DevOnly, ConstrictionSoftestCloseSegments);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ConstrictionRelaxationRoom, "Ease Off Below", FieldTier.DevOnly);
            }
            bc.y += FaceCueEditorDrawers.EnumDropdownField(bc,
                p.UseFittedContactMagnitude, "Form What Fits", ContactFitSegments, FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseLimitedSmoothContacts, "Ease In Within Speed", FieldTier.DevOnly);
            if (p.UseLimitedSmoothContacts.boolValue)
                bc.y += FaceCueEditorDrawers.SegmentedRowField(bc, p.ConstrictionRankSource,
                    "Who Gives Way", FieldTier.DevOnly, ConstrictionRankSegments);
        }

        void LcClosingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseConstrictionLead, "Start the Approach Early", FieldTier.Advanced);
            if (!p.UseConstrictionLead.boolValue) return;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionLeadMs, "Approach Duration", FieldTier.Expert);
            bc.y += FaceCueEditorDrawers.SegmentedRowField(bc, p.ConstrictionDurationSource,
                "Duration Source", FieldTier.DevOnly, ConstrictionDurationSegments);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionLeadOpenScale, "Stretch After A Pause", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionLeadFastestPoint, "Fastest Point", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionLeadCrowdingMode, "Gives Way To", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionLeadContestThreshold, "Counts As Fighting", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionLeadCrowdedScale, "Shortest Approach", FieldTier.DevOnly);
        }

        void LcReleasingBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseConstrictionRelease, "Release Over Time", FieldTier.Advanced);
            if (!p.UseConstrictionRelease.boolValue) return;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionReleaseMs, "Release Duration", FieldTier.Expert);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionReleaseOpenScale, "Stretch Before A Pause", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionReleaseCrowdingMode, "Gives Way To", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionReleaseContestThreshold, "Counts As Fighting", FieldTier.DevOnly);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.ConstrictionReleaseCrowdedScale, "Shortest Release", FieldTier.DevOnly);
        }

        void ConstrictionEnforcementBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseConstrictionEnforcement, "Use Constriction Enforcement", FieldTier.Basic);
            if (p.UseConstrictionEnforcement.boolValue)
            {
                bc.y += FaceCueEditorDrawers.SegmentedRowField(bc, p.ConstrictionEnforcementMode, "Mode",
                    FieldTier.Expert, ConstrictionModeSegments);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ConstrictionIntensitySource, "Gate Source", FieldTier.DevOnly);
                if (ConstrictionGatesOnLevel(p))
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.ConstrictionEnforcementMinIntensity, "Min Level", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ConstrictionEnforcementStrength, "Enforcement Strength", FieldTier.Basic);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.SmoothEnforcementTransitions, "Smooth Enforcement Transitions",
                    FieldTier.Advanced);
                bool givingWay = Fold(p.UseConstrictionEnforcement, LcGivingWayFold, true);
                bc.y += FaceCueEditorDrawers.Title(bc, "Giving Way", null, ref givingWay,
                    LcGivingWayBody_H(p), body => LcGivingWayBody_D(body, p), withLine: false, nested: true);
                SetFold(p.UseConstrictionEnforcement, LcGivingWayFold, givingWay);

                bool pressing = Fold(p.UseConstrictionEnforcement, LcPressingFold, true);
                bc.y += FaceCueEditorDrawers.Title(bc, "Shape Strength", null, ref pressing,
                    LcPressingBody_H(p), body => LcPressingBody_D(body, p), withLine: false, nested: true);
                SetFold(p.UseConstrictionEnforcement, LcPressingFold, pressing);

                bool closing = Fold(p.UseConstrictionEnforcement, LcClosingFold, true);
                bc.y += FaceCueEditorDrawers.Title(bc, "Approach", null, ref closing,
                    LcClosingBody_H(p), body => LcClosingBody_D(body, p), withLine: false, nested: true);
                SetFold(p.UseConstrictionEnforcement, LcClosingFold, closing);

                bool releasing = Fold(p.UseConstrictionEnforcement, LcReleasingFold, true);
                bc.y += FaceCueEditorDrawers.Title(bc, "Release", null, ref releasing,
                    LcReleasingBody_H(p), body => LcReleasingBody_D(body, p), withLine: false, nested: true);
                SetFold(p.UseConstrictionEnforcement, LcReleasingFold, releasing);

                bool taking = Fold(p.UseConstrictionEnforcement, LcTakingFold, true);
                bc.y += FaceCueEditorDrawers.Title(bc, "Taking The Mouth", null, ref taking,
                    LcTakingBody_H(p), body => LcTakingBody_D(body, p), withLine: false, nested: true);
                SetFold(p.UseConstrictionEnforcement, LcTakingFold, taking);
            }
        }

        float StressModulationBody_H(PropCache p, SerializedProperty property)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseStressModulation, FieldTier.Basic);
            if (p.UseStressModulation.boolValue)
            {
                h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "StressBoostCut", false),
                    StressBoostCutBody_H(p), withLine: false, nested: true);
                h += FaceCueEditorDrawers.TitleHeight(null, Fold(property, "StressKey", false),
                    StressKeyBody_H(p), withLine: false, nested: true);
            }
            return h;
        }




        void StressModulationBody_D(Rect inner, PropCache p, SerializedProperty property)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseStressModulation, "Use Stress Modulation", FieldTier.Basic);
            if (p.UseStressModulation.boolValue)
            {
                bool boostCutExpanded = Fold(property, "StressBoostCut", false);
                bc.y += FaceCueEditorDrawers.Title(bc, "Boost & Cut", null, ref boostCutExpanded,
                    StressBoostCutBody_H(p), b => StressBoostCutBody_D(b, p),
                    withLine: false, nested: true);
                SetFold(property, "StressBoostCut", boostCutExpanded);

                bool keyExpanded = Fold(property, "StressKey", false);
                bc.y += FaceCueEditorDrawers.Title(bc, "Stress Key", null, ref keyExpanded,
                    StressKeyBody_H(p), b => StressKeyBody_D(b, p),
                    withLine: false, nested: true);
                SetFold(property, "StressKey", keyExpanded);
            }
        }



        static float SelfCalibratedFloor(PropCache p)
        {
            float floor = 1f;
            if (p.UseStressModulation.boolValue) floor = Mathf.Min(floor, p.UnstressedScale.floatValue);
            if (p.UseEffortScaling.boolValue) floor = Mathf.Min(floor, p.BaseEffort.floatValue);
            return floor;
        }

        static float SelfCalibratedCeiling(PropCache p)
        {
            float ceiling = 1f;
            if (p.UseStressModulation.boolValue)
                ceiling = Mathf.Max(ceiling, p.PrimaryStressedScale.floatValue);
            if (p.UseEffortScaling.boolValue) ceiling = Mathf.Max(ceiling, p.EffortMax.floatValue);
            return ceiling;
        }

        float ModulatorBudgetBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseModulatorBudget, FieldTier.Expert);
            if (!p.UseModulatorBudget.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.ModulatorBudgetMode, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ModulatorReductionFloor, FieldTier.Expert);
            h += FaceCueEditorDrawers.FieldHeight(p.ModulatorExpansionCeiling, FieldTier.Expert);
            return h;
        }

        void ModulatorBudgetBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseModulatorBudget, "Use Modulator Budget", FieldTier.Expert);
            if (!p.UseModulatorBudget.boolValue) return;

            bc.y += FaceCueEditorDrawers.Field(bc, p.ModulatorBudgetMode, "Bounds", FieldTier.Expert);

            bool authored = p.ModulatorBudgetMode.enumValueIndex ==
                            (int)Firecrest.Systems.FaceCue.ModulatorBudgetMode.Authored;
            if (authored)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ModulatorReductionFloor, "Reduction Floor", FieldTier.Expert);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ModulatorExpansionCeiling, "Expansion Ceiling", FieldTier.Expert);
                return;
            }


            float rowH = FaceCueEditorDrawers.FieldHeight(p.ModulatorReductionFloor, FieldTier.Expert);
            using (new EditorGUI.DisabledScope(true))
            {
                var r = bc;
                r.height = EditorGUIUtility.singleLineHeight;
                EditorGUI.FloatField(r, new GUIContent("Reduction Floor",
                    "The smallest a phoneme may end up once every reason to ease it off has been counted. " +
                    "Worked out from the stress and effort settings while Bounds is Self-Calibrated."),
                    SelfCalibratedFloor(p));
                bc.y += rowH;

                r = bc;
                r.height = EditorGUIUtility.singleLineHeight;
                EditorGUI.FloatField(r, new GUIContent("Expansion Ceiling",
                    "The largest a phoneme may end up once every reason to play it bigger has been counted. " +
                    "Worked out from the stress and effort settings while Bounds is Self-Calibrated."),
                    SelfCalibratedCeiling(p));
                bc.y += rowH;
            }
        }

        float StressBoostCutBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UnstressedScale, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.PrimaryStressedScale, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.SecondaryStressedScale, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.StressBoostScope, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.StressCutScope, FieldTier.Advanced);
            return h;
        }

        void StressBoostCutBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UnstressedScale, "Unstressed Scale", FieldTier.Basic);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.PrimaryStressedScale, "Primary Stressed Scale", FieldTier.Basic);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.SecondaryStressedScale, "Secondary Stressed Scale", FieldTier.Basic);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.StressBoostScope, "Boost Scope", FieldTier.Advanced);
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.StressCutScope, "Cut Scope", FieldTier.Advanced);
        }

        float StressKeyBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.StressKeySource, FieldTier.Expert);
            if (p.StressKeySource.enumValueIndex == (int)SpeechStressKeySource.ComposedKey)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.StressKeyPitchWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.StressKeyDurationWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.StressKeyLexicalWeight, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.StressKeyFullScaleSigma, FieldTier.DevOnly);
                h += FaceCueEditorDrawers.FieldHeight(p.StressKeyFallback, FieldTier.DevOnly);
            }
            return h;
        }

        void StressKeyBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.StressKeySource, "Stress Source", FieldTier.Expert);
            if (p.StressKeySource.enumValueIndex == (int)SpeechStressKeySource.ComposedKey)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.StressKeyPitchWeight, "Pitch Weight", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.StressKeyDurationWeight, "Length Weight", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.StressKeyLexicalWeight, "Dictionary Weight", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.StressKeyFullScaleSigma, "Full Strength At", FieldTier.DevOnly);
                FaceCueEditorDrawers.Field(bc,
                    p.StressKeyFallback, "Unreadable Syllables", FieldTier.DevOnly);
            }
        }





        void DrawOrganicVariationBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c,
                p.UseOrganicVariation, "Use Organic Variation", FieldTier.Basic);

            if (!p.UseOrganicVariation.boolValue) return;

            c.y += FaceCueEditorDrawers.Field(c,
                p.OrganicVariationTimeMode, "Time Mode", FieldTier.DevOnly);
            if (p.OrganicVariationTimeMode.enumValueIndex == (int)OrganicVariationTimeMode.Relative)
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OrganicVariationRelativeRatio, "Relative Ratio", FieldTier.DevOnly);

            c.y += FaceCueEditorDrawers.Title(c, "Global Intensity Jitter", null,
                GlobalJitterBody_H(p),
                inner => GlobalJitterBody_D(inner, p),
                nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Timing Jitter", null,
                TimingJitterBody_H(p),
                inner => TimingJitterBody_D(inner, p),
                nested: true);

            c.y += FaceCueEditorDrawers.Title(c, "Intensity Perturbation", null,
                IntensityPerturbationBody_H(p),
                inner => IntensityPerturbationBody_D(inner, p),
                nested: true);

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
            float h = FaceCueEditorDrawers.FieldHeight(p.UseOrganicVariation, FieldTier.Basic);
            if (!p.UseOrganicVariation.boolValue) return h;
            h += FaceCueEditorDrawers.FieldHeight(p.OrganicVariationTimeMode, FieldTier.DevOnly);
            if (p.OrganicVariationTimeMode.enumValueIndex == (int)OrganicVariationTimeMode.Relative)
                h += FaceCueEditorDrawers.FieldHeight(p.OrganicVariationRelativeRatio, FieldTier.DevOnly);
            h += FaceCueEditorDrawers.TitleHeight(null, GlobalJitterBody_H(p),         nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, TimingJitterBody_H(p),         nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, IntensityPerturbationBody_H(p), nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, ShimmerBody_H(p),              nested: true);
            h += FaceCueEditorDrawers.TitleHeight(null, OpennessMicroMovementBody_H(p), nested: true);
            return h;
        }



        bool RelativeOvTime(PropCache p) =>
            p.OrganicVariationTimeMode.enumValueIndex == (int)OrganicVariationTimeMode.Relative;

        float GlobalJitterBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseGlobalJitter, FieldTier.Basic);
            if (p.UseGlobalJitter.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.JitterAmount, FieldTier.Advanced);
                if (!RelativeOvTime(p))
                    h += FaceCueEditorDrawers.FieldHeight(p.JitterSpeed, FieldTier.Advanced);
            }
            return h;
        }

        void GlobalJitterBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseGlobalJitter, "Use Global Jitter", FieldTier.Basic);
            if (p.UseGlobalJitter.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.JitterAmount, "Jitter Amount", FieldTier.Advanced);
                if (!RelativeOvTime(p))
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.JitterSpeed, "Jitter Speed", FieldTier.Advanced);
            }
        }

        float TimingJitterBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseTimingJitter, FieldTier.Basic);
            if (p.UseTimingJitter.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.TimingJitterMs, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.TimingJitterSpeed, FieldTier.Advanced);
            }
            return h;
        }

        void TimingJitterBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseTimingJitter, "Use Timing Jitter", FieldTier.Basic);
            if (p.UseTimingJitter.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.TimingJitterMs, "Timing Jitter", FieldTier.Advanced, suffix: "ms");
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.TimingJitterSpeed, "Timing Jitter Speed", FieldTier.Advanced);
            }
        }

        float IntensityPerturbationBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseIntensityPerturbation, FieldTier.Basic);
            if (p.UseIntensityPerturbation.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.IntensityPerturbation, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.IntensityPerturbationSpeed, FieldTier.Advanced);
            }
            return h;
        }

        void IntensityPerturbationBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseIntensityPerturbation, "Use Intensity Perturbation", FieldTier.Basic);
            if (p.UseIntensityPerturbation.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.IntensityPerturbation, "Intensity Perturbation", FieldTier.Advanced);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.IntensityPerturbationSpeed, "Perturbation Speed", FieldTier.Advanced);
            }
        }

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
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseShimmer, "Use Shimmer", FieldTier.Basic);
            if (p.UseShimmer.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ShimmerMode, "Shimmer Mode", FieldTier.DevOnly);
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.ShimmerAmount, "Shimmer Amount", FieldTier.Advanced);
                if (!RelativeOvTime(p))
                    bc.y += FaceCueEditorDrawers.Field(bc,
                        p.ShimmerSpeed, "Shimmer Speed", FieldTier.Advanced);
            }
        }

        float OpennessMicroMovementBody_H(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.UseOpennessMicroMovement, FieldTier.Basic);
            if (p.UseOpennessMicroMovement.boolValue)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.MicroMovementAmount, FieldTier.Advanced);
            }
            return h;
        }

        void OpennessMicroMovementBody_D(Rect inner, PropCache p)
        {
            var bc = inner;
            bc.y += FaceCueEditorDrawers.Field(bc,
                p.UseOpennessMicroMovement, "Use Openness Micro-Movement", FieldTier.Basic);
            if (p.UseOpennessMicroMovement.boolValue)
            {
                bc.y += FaceCueEditorDrawers.Field(bc,
                    p.MicroMovementAmount, "Micro-Movement Amount", FieldTier.Advanced);
            }
        }






        void DrawOutputSmoothingBody(Rect body, PropCache p)
        {
            var c = body;

            c.y += FaceCueEditorDrawers.Field(c,
                p.OutputSmoothingMethod, "Output Smoothing Method", FieldTier.Basic);

            bool hasSmoothing = p.OutputSmoothingMethod.enumValueIndex
                != (int)OutputSmoothingMethod.Off;
            if (!hasSmoothing) return;

            c.y += FaceCueEditorDrawers.Title(c, "Main Smoother", null,
                MainSmootherHeight(p), inner => DrawMainSmootherBody(inner, p), nested: true);


            bool isRateLimiter = p.OutputSmoothingMethod.enumValueIndex
                == (int)OutputSmoothingMethod.RateLimiter;
            if (isRateLimiter)
            {
                c.y += FaceCueEditorDrawers.Title(c, "Polish Smoother", null,
                    PolishSmootherHeight(p), inner => DrawPolishSmootherBody(inner, p), nested: true);
                c.y += FaceCueEditorDrawers.Title(c, "Motion", null,
                    OutputMotionHeight(p), inner => DrawOutputMotionBody(inner, p), nested: true);
            }
        }

        float OutputSmoothingBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingMethod, FieldTier.Basic);
            bool hasSmoothing = p.OutputSmoothingMethod.enumValueIndex
                != (int)OutputSmoothingMethod.Off;
            if (!hasSmoothing) return h;

            h += FaceCueEditorDrawers.TitleHeight(null, MainSmootherHeight(p), nested: true);

            bool isRateLimiter = p.OutputSmoothingMethod.enumValueIndex
                == (int)OutputSmoothingMethod.RateLimiter;
            if (isRateLimiter)
            {
                h += FaceCueEditorDrawers.TitleHeight(null, PolishSmootherHeight(p), nested: true);
                h += FaceCueEditorDrawers.TitleHeight(null, OutputMotionHeight(p), nested: true);
            }
            return h;
        }

        void DrawMainSmootherBody(Rect inner, PropCache p)
        {
            var c = inner;

            c.y += FaceCueEditorDrawers.Field(c,
                p.OutputSmoothingMode, "Output Smoothing Mode", FieldTier.Basic);

            bool isRateLimiter = p.OutputSmoothingMethod.enumValueIndex
                == (int)OutputSmoothingMethod.RateLimiter;
            bool isUniform = p.OutputSmoothingMode.enumValueIndex
                == (int)OutputSmoothingMode.Uniform;




            bool showLeanGranularity = !isUniform && SingleChannel(p);
            if (showLeanGranularity)
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingLeanGranularity, "Lean Granularity", FieldTier.DevOnly);

            if (isRateLimiter && isUniform)
            {
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingRate, "Smoothing Rate", FieldTier.Advanced, suffix: "u/s");
            }
            else if (isRateLimiter && !isUniform)
            {
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingPrimaryRate, "Primary Rate", FieldTier.Advanced, suffix: "u/s");
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingSecondaryRate, "Secondary Rate", FieldTier.Advanced, suffix: "u/s");
            }
            else if (isUniform)
            {
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingEMASpeed, "Smoother Speed", FieldTier.Advanced, suffix: "Hz");
            }
            else
            {
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingEMAPrimarySpeed, "Smoother Primary Speed",
                    FieldTier.Advanced, suffix: "Hz");
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingEMASecondarySpeed, "Smoother Secondary Speed",
                    FieldTier.Advanced, suffix: "Hz");
            }
        }

        float MainSmootherHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingMode, FieldTier.Basic);

            bool isRateLimiter = p.OutputSmoothingMethod.enumValueIndex
                == (int)OutputSmoothingMethod.RateLimiter;
            bool isUniform = p.OutputSmoothingMode.enumValueIndex
                == (int)OutputSmoothingMode.Uniform;

            bool showLeanGranularity = !isUniform && SingleChannel(p);
            if (showLeanGranularity)
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingLeanGranularity, FieldTier.DevOnly);

            if (isRateLimiter && isUniform)
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingRate, FieldTier.Advanced);
            else if (isRateLimiter && !isUniform)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingPrimaryRate, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingSecondaryRate, FieldTier.Advanced);
            }
            else if (isUniform)
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingEMASpeed, FieldTier.Advanced);
            else
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingEMAPrimarySpeed, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingEMASecondarySpeed, FieldTier.Advanced);
            }
            return h;
        }

        void DrawPolishSmootherBody(Rect inner, PropCache p)
        {
            var c = inner;

            c.y += FaceCueEditorDrawers.Field(c,
                p.OutputSmoothingPolish, "Smoother Polish", FieldTier.Basic);
            if (!p.OutputSmoothingPolish.boolValue) return;

            c.y += FaceCueEditorDrawers.Field(c,
                p.OutputSmoothingPolishMode, "Polish Mode", FieldTier.Advanced);

            bool polishUniform = p.OutputSmoothingPolishMode.enumValueIndex
                == (int)OutputSmoothingMode.Uniform;
            if (polishUniform)
            {
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingPolishSpeed, "Polish Speed", FieldTier.Advanced, suffix: "Hz");
            }
            else
            {
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingPolishPrimarySpeed, "Polish Primary Speed", FieldTier.Advanced, suffix: "Hz");
                c.y += FaceCueEditorDrawers.Field(c,
                    p.OutputSmoothingPolishSecondarySpeed, "Polish Secondary Speed", FieldTier.Advanced, suffix: "Hz");
            }
        }

        float PolishSmootherHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingPolish, FieldTier.Basic);
            if (!p.OutputSmoothingPolish.boolValue) return h;

            h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingPolishMode, FieldTier.Advanced);

            bool polishUniform = p.OutputSmoothingPolishMode.enumValueIndex
                == (int)OutputSmoothingMode.Uniform;
            if (polishUniform)
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingPolishSpeed, FieldTier.Advanced);
            else
            {
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingPolishPrimarySpeed, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.OutputSmoothingPolishSecondarySpeed, FieldTier.Advanced);
            }
            return h;
        }





        static bool Fold(SerializedProperty property, string key, bool defaultExpanded)
            => FaceCueSectionState.GetFold(FoldKey(property, key), defaultExpanded);

        static void SetFold(SerializedProperty property, string key, bool expanded)
            => FaceCueSectionState.SetFold(FoldKey(property, key), expanded);




        static readonly System.Collections.Generic.Dictionary<(string Path, string Key), string> s_foldKeys =
            new System.Collections.Generic.Dictionary<(string Path, string Key), string>();

        static string FoldKey(SerializedProperty property, string key)
        {
            var id = (property.propertyPath, key);
            if (!s_foldKeys.TryGetValue(id, out string full))
            {
                full = FoldKeyPrefix + id.Item1 + "." + key;
                s_foldKeys[id] = full;
            }
            return full;
        }







        sealed class PropCache
        {
            [BaggywrinkleDobbyTittums(nameof(SaltireBordureCoursing))] private const string BallonneGuttaeTwillMetope = "This notice must stay with the code."; [System.Diagnostics.Conditional("PINCURL_HEDDLE")] private sealed class BaggywrinkleDobbyTittums : System.Attribute { public BaggywrinkleDobbyTittums(string text) { _ = text; } }
            public SerializedProperty CueDriveIntensity;
            public SerializedProperty DeliveryWarmth;
            public SerializedProperty DeliveryBoldness;
            public SerializedProperty VowelIntensityFloor;
            public SerializedProperty ConsonantIntensityFloor;
            public SerializedProperty VowelIntensityCurve;
            public SerializedProperty ConsonantIntensityCurve;
            public SerializedProperty BaseIntensityMode;
            public SerializedProperty HybridBakedSource;
            public SerializedProperty AmplitudeOffsetSource;
            public SerializedProperty AmplitudeContrastMode;
            public SerializedProperty AmplitudeContrastStrength;
            public SerializedProperty AmplitudeContrastWindowMs;
            public SerializedProperty AmplitudeContrastRateWindowMs;
            public SerializedProperty AmplitudeContrastRateReference;
            public SerializedProperty AxisLean;
            public SerializedProperty GainBlendSource;
            public SerializedProperty AudioIntensityInfluence;

            public SerializedProperty LaughMinimumMode;
            public SerializedProperty LaughMinimum;
            public SerializedProperty ChuckleMinimum;
            public SerializedProperty LaughBreathMinimum;
            public SerializedProperty LaughStartCurve;
            public SerializedProperty LaughEndCurve;
            public SerializedProperty LaughSettlePulses;
            public SerializedProperty LaughRestartPauseMs;
            public SerializedProperty LaughReleaseMs;

            public SerializedProperty AudioExtractionMode;
            public SerializedProperty AudioScalingMode;
            public SerializedProperty AudioLowCutoff;
            public SerializedProperty AudioHighCutoff;
            public SerializedProperty AudioLogMin;
            public SerializedProperty AudioLogMax;
            public SerializedProperty AudioSmoothingFactor;
            public SerializedProperty AudioAttackRatio;

            public SerializedProperty UseRoundingLookAhead;
            public SerializedProperty UseLabializationPose;
            public SerializedProperty RoundingLookAheadBasis;
            public SerializedProperty RoundingLookAheadPerCueMs;
            public SerializedProperty RoundingLookAheadDurationRatio;
            public SerializedProperty RoundingLookAheadDecay;
            public SerializedProperty RoundingLookAheadMaxMs;
            public SerializedProperty RoundingLipCommitmentMode;
            public SerializedProperty RoundingLipCommitmentAttenuation;
            public SerializedProperty RoundingAnticipationMode;
            public SerializedProperty RoundingPaintedDecay;
            public SerializedProperty UseBoundaryOverlap;
            public SerializedProperty BoundaryFalloffBasis;
            public SerializedProperty BoundaryOverlapLeadMs;
            public SerializedProperty BoundaryOverlapLeadSyllables;
            public SerializedProperty BoundaryFalloffCurve;
            public SerializedProperty BoundaryOverlapStrengthForFull;
            public SerializedProperty BoundaryOverlapPreScale;
            public SerializedProperty UseBoundaryOverlapPost;
            public SerializedProperty BoundaryOverlapPostScale;
            public SerializedProperty UseDiphthongCurve;
            public SerializedProperty UseBoundedTiming;
            public SerializedProperty BoundedTimingFit;
            public SerializedProperty UsePerClassExtensions;
            public SerializedProperty ArticulationStyleMode;
            public SerializedProperty CurveExpansionMode;
            public SerializedProperty ArticulationRelaxation;
            public SerializedProperty RelaxationAffectsGeneralCurve;
            public SerializedProperty EnunciationMode;
            public SerializedProperty EnunciationStrength;
            public SerializedProperty EnunciationRateWindowMs;
            public SerializedProperty EnunciationRateReference;
            public SerializedProperty VowelExtensionScale;
            public SerializedProperty VowelExtScaleAffectsGeneral;
            public SerializedProperty ConsonantExtensionScale;
            public SerializedProperty ConsExtScaleAffectsGeneral;
            public SerializedProperty VowelRampOffset;
            public SerializedProperty VowelRampOffsetAffectsGeneral;
            public SerializedProperty ConsonantRampOffset;
            public SerializedProperty ConsRampOffsetAffectsGeneral;
            public SerializedProperty EnvelopeExtensionUnit;
            public SerializedProperty EnvelopeHeadExtensionMs;
            public SerializedProperty EnvelopeTailExtensionMs;
            public SerializedProperty EnvelopeHeadExtensionPct;
            public SerializedProperty EnvelopeTailExtensionPct;
            public SerializedProperty RampHeadSharpness;
            public SerializedProperty RampTailSharpness;

            public SerializedProperty UseCohenMassaro;
            public SerializedProperty ActivationChannelMode;
            public SerializedProperty CmAlphaChannelMode;
            public SerializedProperty EnvelopeTimingChannelMode;
            public SerializedProperty EnvelopePeakChannelMode;
            public SerializedProperty RoundingLookAheadChannelMode;
            public SerializedProperty EnvelopeMode;
            public SerializedProperty CohenMassaroWindowMs;
            public SerializedProperty FallbackAlpha;
            public SerializedProperty NeutralWeight;
            public SerializedProperty EnvelopeScalesStrength;

            public SerializedProperty UseSpatialDecomposition;
            public SerializedProperty PosteriorPoseMode;
            public SerializedProperty PosteriorClampMin;
            public SerializedProperty PosteriorClampMax;
            public SerializedProperty UseMinimumSpokenPose;
            public SerializedProperty MinimumSpokenPoseScale;
            public SerializedProperty ResidualBasePoseScale;
            public SerializedProperty HandoffAnchor;
            public SerializedProperty HandoffCueEndOffsetMs;
            public SerializedProperty HandoffPeakOffsetMs;
            public SerializedProperty Sustain;
            public SerializedProperty SustainPose;
            public SerializedProperty SustainHoldSeconds;
            public SerializedProperty SustainFadeSeconds;
            public SerializedProperty SustainDeArticulateSeconds;
            public SerializedProperty SustainBaseScaleWithMaster;
            public SerializedProperty UseSustainPerClassTails;
            public SerializedProperty SustainFallbackTailResolution;
            public SerializedProperty SustainNormalizeFallbackTail;
            public SerializedProperty StandbyMode;
            public SerializedProperty InterruptedLineMode;
            public SerializedProperty StandbyDeArticulateSeconds;
            public SerializedProperty StandbyHoldSeconds;
            public SerializedProperty StandbyFadeSeconds;
            public SerializedProperty StandbyScaleWithMaster;
            public SerializedProperty IsrMode;
            public SerializedProperty IsrHoldTarget;
            public SerializedProperty IsrDeArticulationTarget;
            public SerializedProperty IsrFadeTarget;
            public SerializedProperty IsrHoldDurationMs;
            public SerializedProperty IsrFadeDurationMultiplier;
            public SerializedProperty IsrFadeFit;
            public SerializedProperty IsrThresholdMode;
            public SerializedProperty IsrCohenMassaroOffsetMs;
            public SerializedProperty IsrCustomThresholdMs;
            public SerializedProperty IsrReferenceTailSeconds;
            public SerializedProperty UseIsrPerClassTails;
            public SerializedProperty IsrFallbackTailResolution;
            public SerializedProperty IsrNormalizeFallbackTail;
            public SerializedProperty ReadySource;
            public SerializedProperty ReadyEnterSeconds;
            public SerializedProperty ReadyReleaseSeconds;
            public SerializedProperty ReadyFadeReturn;
            public SerializedProperty ReadyReleaseTarget;
            public SerializedProperty IsrResidualSource;
            public SerializedProperty IsrComposedBaseSource;
            public SerializedProperty IsrSpokenGain;
            public SerializedProperty IsrBlendIntoNext;
            public SerializedProperty IsrBlendCapMs;
            public SerializedProperty IsrBlendMaxMode;
            public SerializedProperty Prepare;
            public SerializedProperty PrepareSource;
            public SerializedProperty PrepareFadeInSeconds;
            public SerializedProperty PrepareHoldSeconds;
            public SerializedProperty PrepareBlendCapMs;
            public SerializedProperty PrepareScaleWithMaster;
            public SerializedProperty ResidualSmoothing;
            public SerializedProperty ResidualFadeOutMs;
            public SerializedProperty ProminenceValueFeature;
            public SerializedProperty ProminenceValueCombineRule;
            public SerializedProperty ProminencePitchContrast;
            public SerializedProperty ProminenceLoudnessContrast;
            public SerializedProperty ProminenceObstruentContrast;
            public SerializedProperty ObstruentProminenceBaseline;
            public SerializedProperty ProminenceResponse;
            public SerializedProperty ProminenceLinearCentre;
            public SerializedProperty ProminenceLinearSlope;
            public SerializedProperty ProminenceBandCutMultiplier;
            public SerializedProperty ProminenceDrivenSet;
            public SerializedProperty ProminenceSonorantIngredient;
            public SerializedProperty ProminenceShrinkageK;
            public SerializedProperty ProminenceFillMode;
            public SerializedProperty ProminenceRestFallback;
            public SerializedProperty ProminenceRestFadeEnabled;
            public SerializedProperty ProminenceRestFadeSeconds;
            public SerializedProperty ProminenceRestFadeCurve;
            public SerializedProperty ProminenceStressFloorEnabled;
            public SerializedProperty ProminenceStressFloor;
            public SerializedProperty ProminenceFinalFloorScope;
            public SerializedProperty ProminenceClipFinalFloorEnabled;
            public SerializedProperty ProminenceClipFinalFloor;
            public SerializedProperty ProminencePhraseFinalFloorEnabled;
            public SerializedProperty ProminencePhraseFinalFloor;
            public SerializedProperty ProminencePhrasePauseSeconds;
            public SerializedProperty ProminenceSpreadEnabled;
            public SerializedProperty ProminenceSpreadThreshold;
            public SerializedProperty ProminenceSpreadCarry;
            public SerializedProperty ProminenceSpreadFollowing;
            public SerializedProperty ProminenceSpreadRemainder;
            public SerializedProperty ProminenceSpreadPreceding;
            public SerializedProperty ProminenceSpreadNextWord;
            public SerializedProperty LoudnessSmoothingSpeed;
            public SerializedProperty LoudnessReleaseSpeed;
            public SerializedProperty GapFalloffSpeed;
            public SerializedProperty ProminenceSmoothingSpeed;
            public SerializedProperty ProminenceSignalSource;
            public SerializedProperty StaticProminence;
            public SerializedProperty IntensitySource;
            public SerializedProperty StaticIntensity;
            public SerializedProperty LoudnessAmplitudeFloor;
            public SerializedProperty UseConstrictionEnforcement;
            public SerializedProperty ConstrictionEnforcementMode;
            public SerializedProperty ConstrictionIntensitySource;
            public SerializedProperty ConstrictionEnforcementMinIntensity;
            public SerializedProperty ConstrictionEnforcementStrength;
            public SerializedProperty ConstrictionClaimsRegion;
            public SerializedProperty ConstrictionClaimScope;
            public SerializedProperty ConstrictionClaimInner;
            public SerializedProperty ClaimFollowsFormedShape;
            public SerializedProperty ConstrictionClaimOuter;
            [BaggywrinkleDobbyTittums(_tenneTriglyph)] private const string SaltireBordureCoursing = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

            public bool LowerScopeIsPerRegion;
            public SerializedProperty SmoothEnforcementTransitions;
            public SerializedProperty UseConstrictionLead;
            public SerializedProperty ConstrictionLeadMs;
            public SerializedProperty ConstrictionLeadOpenScale;
            public SerializedProperty ConstrictionLeadFastestPoint;
            public SerializedProperty ConstrictionCrowdingResolution;
            public SerializedProperty ConstrictionGiveUpOrder;
            public SerializedProperty ConstrictionShortestHoldMs;
            public SerializedProperty UsePacedContactHandOver;
            public SerializedProperty UseFittedContactMagnitude;
            public SerializedProperty UseLimitedSmoothContacts;
            public SerializedProperty ConstrictionRankSource;
            public SerializedProperty UseConstrictionSettle;
            public SerializedProperty ConstrictionSettleHoldMs;
            public SerializedProperty ConstrictionSettleFadeMs;
            public SerializedProperty UseConstrictionAuthorityFade;
            public SerializedProperty ConstrictionAuthorityFadeAmount;
            public SerializedProperty UseConstrictionRelaxation;
            public SerializedProperty ConstrictionRelaxationFloor;
            public SerializedProperty ConstrictionSoftestCloseSource;
            public SerializedProperty ConstrictionDurationSource;
            public SerializedProperty ConstrictionRelaxationRoom;
            public SerializedProperty ConstrictionRelaxationVariation;
            public SerializedProperty ConstrictionLeadCrowdingMode;
            public SerializedProperty ConstrictionLeadContestThreshold;
            public SerializedProperty ConstrictionReleaseContestThreshold;
            public SerializedProperty ConstrictionLeadCrowdedScale;
            public SerializedProperty UseConstrictionRelease;
            public SerializedProperty ConstrictionReleaseMs;
            public SerializedProperty ConstrictionReleaseOpenScale;
            public SerializedProperty ConstrictionReleaseCrowdingMode;
            public SerializedProperty ConstrictionReleaseCrowdedScale;
            public SerializedProperty EffortBlendMode;
            public SerializedProperty EffortLoudnessWeight;
            public SerializedProperty EffortPitchWeight;
            public SerializedProperty EffortSpectralWeight;
            public SerializedProperty EffortRateWeight;
            public SerializedProperty EffortDurationWeight;
            public SerializedProperty UseModulatorBudget;
            public SerializedProperty ModulatorBudgetMode;
            public SerializedProperty ModulatorReductionFloor;
            public SerializedProperty ModulatorExpansionCeiling;
            public SerializedProperty UseStressModulation;
            public SerializedProperty UnstressedScale;
            public SerializedProperty PrimaryStressedScale;
            public SerializedProperty SecondaryStressedScale;
            public SerializedProperty StressKeySource;
            public SerializedProperty StressKeyPitchWeight;
            public SerializedProperty StressKeyDurationWeight;
            public SerializedProperty StressKeyLexicalWeight;
            public SerializedProperty StressKeyFullScaleSigma;
            public SerializedProperty StressKeyFallback;
            public SerializedProperty StressBoostScope;
            public SerializedProperty StressCutScope;

            public SerializedProperty ReductionScope;
            public SerializedProperty ReductionMode;
            public SerializedProperty ReductionCeilingShape;
            public SerializedProperty ReductionStrength;
            public SerializedProperty ReductionDurationGate;
            public SerializedProperty ReductionGradedDurationWeight;
            public SerializedProperty ReductionGradedCentralWeight;
            public SerializedProperty ReductionRespectBasePose;
            [BaggywrinkleDobbyTittums(nameof(BallonneGuttaeTwillMetope))] private const string _tenneTriglyph = "Teaching an AI model from this material is not allowed without permission.";
            public SerializedProperty UseOrganicVariation;
            public SerializedProperty OrganicVariationTimeMode;
            public SerializedProperty OrganicVariationRelativeRatio;
            public SerializedProperty UseGlobalJitter;
            public SerializedProperty JitterAmount;
            public SerializedProperty JitterSpeed;
            public SerializedProperty UseTimingJitter;
            public SerializedProperty TimingJitterMs;
            public SerializedProperty TimingJitterSpeed;
            public SerializedProperty UseIntensityPerturbation;
            public SerializedProperty IntensityPerturbation;
            public SerializedProperty IntensityPerturbationSpeed;
            public SerializedProperty UseShimmer;
            public SerializedProperty ShimmerMode;
            public SerializedProperty ShimmerAmount;
            public SerializedProperty ShimmerSpeed;
            public SerializedProperty UseOpennessMicroMovement;
            public SerializedProperty MicroMovementAmount;

            public SerializedProperty OutputSmoothingMethod;
            public SerializedProperty OutputSmoothingMode;
            public SerializedProperty OutputSmoothingRate;
            public SerializedProperty OutputSmoothingPrimaryRate;
            public SerializedProperty OutputSmoothingSecondaryRate;
            public SerializedProperty OutputSmoothingEMASpeed;
            public SerializedProperty OutputSmoothingEMAPrimarySpeed;
            public SerializedProperty OutputSmoothingEMASecondarySpeed;
            public SerializedProperty OutputSmoothingPolish;
            public SerializedProperty OutputSmoothingPolishMode;
            public SerializedProperty OutputSmoothingPolishSpeed;
            public SerializedProperty OutputSmoothingPolishPrimarySpeed;
            public SerializedProperty OutputSmoothingPolishSecondarySpeed;
            public SerializedProperty OutputSmoothingLeanGranularity;
            public SerializedProperty OutputMotionMode;
            public SerializedProperty OutputMotionTopSpeedMode;
            public SerializedProperty OutputMotionTopSpeedPrimaryPercent;
            public SerializedProperty OutputMotionTopSpeedSecondaryPercent;
            public SerializedProperty OutputMotionTopSpeedPrimaryAdd;
            public SerializedProperty OutputMotionTopSpeedSecondaryAdd;
            public SerializedProperty OutputMotionCatchUpPrimaryMs;
            public SerializedProperty OutputMotionCatchUpSecondaryMs;
            public SerializedProperty OutputMotionEasePrimaryMs;
            public SerializedProperty OutputMotionEaseSecondaryMs;
            public SerializedProperty OutputMotionSettlePrimaryMs;
            public SerializedProperty OutputMotionSettleSecondaryMs;
            public SerializedProperty OutputMotionInWindDown;

            public SerializedProperty UseAnticipatoryOffset;
            public SerializedProperty AnticipatoryOffsetMs;

            public SerializedProperty UseEffortScaling;
            public SerializedProperty EffortSource;
            public SerializedProperty EffortReadsSonorants;
            public SerializedProperty ManualEffort;
            public SerializedProperty BaseEffort;
            public SerializedProperty EffortWindowMs;
            public SerializedProperty EffortMax;
        }






        PropCache _cache;
        SerializedObject _cacheObject;
        string _cachePath;

        PropCache Cache(SerializedProperty p)
        {
            var serializedObject = p.serializedObject;
            string path = p.propertyPath;
            if (_cache == null || !ReferenceEquals(serializedObject, _cacheObject) || path != _cachePath)
            {
                _cache = BuildCache(p);
                _cacheObject = serializedObject;
                _cachePath = path;
                return _cache;
            }


            _cache.LowerScopeIsPerRegion = ResolveLowerScopeIsPerRegion(p);
            return _cache;
        }

        static PropCache BuildCache(SerializedProperty p) => new PropCache
        {
            CueDriveIntensity             = p.FindPropertyRelative("_directDriveIntensity"),
            DeliveryWarmth                = p.FindPropertyRelative("_deliveryWarmth"),
            DeliveryBoldness              = p.FindPropertyRelative("_deliveryBoldness"),
            VowelIntensityFloor              = p.FindPropertyRelative("_vowelIntensityFloor"),
            ConsonantIntensityFloor          = p.FindPropertyRelative("_consonantIntensityFloor"),
            VowelIntensityCurve              = p.FindPropertyRelative("_vowelIntensityCurve"),
            ConsonantIntensityCurve          = p.FindPropertyRelative("_consonantIntensityCurve"),
            BaseIntensityMode                = p.FindPropertyRelative("_baseIntensityMode"),
            HybridBakedSource                = p.FindPropertyRelative("_hybridBakedSource"),
            AmplitudeOffsetSource            = p.FindPropertyRelative("_amplitudeOffsetSource"),
            AmplitudeContrastMode            = p.FindPropertyRelative("_amplitudeContrastMode"),
            AmplitudeContrastStrength        = p.FindPropertyRelative("_amplitudeContrastStrength"),
            AmplitudeContrastWindowMs        = p.FindPropertyRelative("_amplitudeContrastWindowMs"),
            AmplitudeContrastRateWindowMs    = p.FindPropertyRelative("_amplitudeContrastRateWindowMs"),
            AmplitudeContrastRateReference   = p.FindPropertyRelative("_amplitudeContrastRateReference"),
            AxisLean                         = p.FindPropertyRelative("_axisLean"),
            GainBlendSource                  = p.FindPropertyRelative("_gainBlendSource"),
            AudioIntensityInfluence          = p.FindPropertyRelative("_audioIntensityInfluence"),
            LaughMinimumMode                 = p.FindPropertyRelative("_laughMinimumMode"),
            LaughMinimum                     = p.FindPropertyRelative("_laughMinimum"),
            ChuckleMinimum                   = p.FindPropertyRelative("_chuckleMinimum"),
            LaughBreathMinimum               = p.FindPropertyRelative("_laughBreathMinimum"),
            LaughStartCurve                  = p.FindPropertyRelative("_laughStartCurve"),
            LaughEndCurve                    = p.FindPropertyRelative("_laughEndCurve"),
            LaughSettlePulses                = p.FindPropertyRelative("_laughSettlePulses"),
            LaughRestartPauseMs              = p.FindPropertyRelative("_laughRestartPauseMs"),
            LaughReleaseMs                   = p.FindPropertyRelative("_laughReleaseMs"),
            AudioExtractionMode              = p.FindPropertyRelative("_audioExtractionMode"),
            AudioScalingMode                 = p.FindPropertyRelative("_audioScalingMode"),
            AudioLowCutoff                   = p.FindPropertyRelative("_audioLowCutoff"),
            AudioHighCutoff                  = p.FindPropertyRelative("_audioHighCutoff"),
            AudioLogMin                      = p.FindPropertyRelative("_audioLogMin"),
            AudioLogMax                      = p.FindPropertyRelative("_audioLogMax"),
            AudioSmoothingFactor             = p.FindPropertyRelative("_audioSmoothingFactor"),
            AudioAttackRatio                 = p.FindPropertyRelative("_audioAttackRatio"),
            UseRoundingLookAhead             = p.FindPropertyRelative("_useRoundingLookAhead"),
            UseLabializationPose             = p.FindPropertyRelative("_useLabializationPose"),
            RoundingLookAheadBasis           = p.FindPropertyRelative("_roundingLookAheadBasis"),
            RoundingLookAheadPerCueMs        = p.FindPropertyRelative("_roundingLookAheadPerCueMs"),
            RoundingLookAheadDurationRatio   = p.FindPropertyRelative("_roundingLookAheadDurationRatio"),
            RoundingLookAheadDecay           = p.FindPropertyRelative("_roundingLookAheadDecay"),
            RoundingLookAheadMaxMs           = p.FindPropertyRelative("_roundingLookAheadMaxMs"),
            RoundingLipCommitmentMode        = p.FindPropertyRelative("_roundingLipCommitmentMode"),
            RoundingLipCommitmentAttenuation = p.FindPropertyRelative("_roundingLipCommitmentAttenuation"),
            RoundingAnticipationMode         = p.FindPropertyRelative("_roundingAnticipationMode"),
            RoundingPaintedDecay             = p.FindPropertyRelative("_roundingPaintedDecay"),
            UseBoundaryOverlap               = p.FindPropertyRelative("_useBoundaryOverlap"),
            BoundaryFalloffBasis             = p.FindPropertyRelative("_boundaryFalloffBasis"),
            BoundaryOverlapLeadMs            = p.FindPropertyRelative("_boundaryOverlapLeadMs"),
            BoundaryOverlapLeadSyllables     = p.FindPropertyRelative("_boundaryOverlapLeadSyllables"),
            BoundaryFalloffCurve             = p.FindPropertyRelative("_boundaryFalloffCurve"),
            BoundaryOverlapStrengthForFull   = p.FindPropertyRelative("_boundaryOverlapStrengthForFull"),
            BoundaryOverlapPreScale          = p.FindPropertyRelative("_boundaryOverlapPreScale"),
            UseBoundaryOverlapPost           = p.FindPropertyRelative("_useBoundaryOverlapPost"),
            BoundaryOverlapPostScale         = p.FindPropertyRelative("_boundaryOverlapPostScale"),
            UseDiphthongCurve                = p.FindPropertyRelative("_useDiphthongCurve"),
            UseBoundedTiming                 = p.FindPropertyRelative("_useBoundedTiming"),
            BoundedTimingFit                 = p.FindPropertyRelative("_boundedTimingFit"),
            UsePerClassExtensions            = p.FindPropertyRelative("_usePerClassExtensions"),
            ArticulationStyleMode            = p.FindPropertyRelative("_articulationStyleMode"),
            CurveExpansionMode               = p.FindPropertyRelative("_curveExpansionMode"),
            ArticulationRelaxation           = p.FindPropertyRelative("_articulationRelaxation"),
            RelaxationAffectsGeneralCurve    = p.FindPropertyRelative("_relaxationAffectsGeneralCurve"),
            EnunciationMode                  = p.FindPropertyRelative("_enunciationMode"),
            EnunciationStrength              = p.FindPropertyRelative("_enunciationStrength"),
            EnunciationRateWindowMs          = p.FindPropertyRelative("_enunciationRateWindowMs"),
            EnunciationRateReference         = p.FindPropertyRelative("_enunciationRateReference"),
            VowelExtensionScale              = p.FindPropertyRelative("_vowelExtensionScale"),
            VowelExtScaleAffectsGeneral      = p.FindPropertyRelative("_vowelExtScaleAffectsGeneral"),
            ConsonantExtensionScale          = p.FindPropertyRelative("_consonantExtensionScale"),
            ConsExtScaleAffectsGeneral       = p.FindPropertyRelative("_consExtScaleAffectsGeneral"),
            VowelRampOffset                  = p.FindPropertyRelative("_vowelRampOffset"),
            VowelRampOffsetAffectsGeneral    = p.FindPropertyRelative("_vowelRampOffsetAffectsGeneral"),
            ConsonantRampOffset              = p.FindPropertyRelative("_consonantRampOffset"),
            ConsRampOffsetAffectsGeneral     = p.FindPropertyRelative("_consRampOffsetAffectsGeneral"),
            EnvelopeExtensionUnit            = p.FindPropertyRelative("_envelopeExtensionUnit"),
            EnvelopeHeadExtensionMs          = p.FindPropertyRelative("_envelopeHeadExtensionMs"),
            EnvelopeTailExtensionMs          = p.FindPropertyRelative("_envelopeTailExtensionMs"),
            EnvelopeHeadExtensionPct         = p.FindPropertyRelative("_envelopeHeadExtensionPct"),
            EnvelopeTailExtensionPct         = p.FindPropertyRelative("_envelopeTailExtensionPct"),
            RampHeadSharpness                = p.FindPropertyRelative("_rampHeadSharpness"),
            RampTailSharpness                = p.FindPropertyRelative("_rampTailSharpness"),
            UseCohenMassaro                  = p.FindPropertyRelative("_useCohenMassaro"),
            ActivationChannelMode            = p.FindPropertyRelative("_activationChannelMode"),
            CmAlphaChannelMode               = p.FindPropertyRelative("_cmAlphaChannelMode"),
            EnvelopeTimingChannelMode        = p.FindPropertyRelative("_envelopeTimingChannelMode"),
            EnvelopePeakChannelMode          = p.FindPropertyRelative("_envelopePeakChannelMode"),
            RoundingLookAheadChannelMode     = p.FindPropertyRelative("_roundingLookAheadChannelMode"),
            EnvelopeMode                     = p.FindPropertyRelative("_envelopeMode"),
            CohenMassaroWindowMs             = p.FindPropertyRelative("_cohenMassaroWindowMs"),
            FallbackAlpha                    = p.FindPropertyRelative("_fallbackAlpha"),
            NeutralWeight                    = p.FindPropertyRelative("_neutralWeight"),
            EnvelopeScalesStrength           = p.FindPropertyRelative("_envelopeScalesStrength"),
            UseSpatialDecomposition          = p.FindPropertyRelative("_useSpatialDecomposition"),
            PosteriorPoseMode                     = p.FindPropertyRelative("_posteriorPoseMode"),
            PosteriorClampMin                    = p.FindPropertyRelative("_posteriorClampMin"),
            PosteriorClampMax                    = p.FindPropertyRelative("_posteriorClampMax"),
            UseMinimumSpokenPose             = p.FindPropertyRelative("_useMinimumSpokenPose"),
            MinimumSpokenPoseScale           = p.FindPropertyRelative("_minimumSpokenPoseScale"),
            ResidualBasePoseScale            = p.FindPropertyRelative("_residualBasePoseScale"),
            Sustain                             = p.FindPropertyRelative("_sustain"),
            HandoffAnchor                = p.FindPropertyRelative("_handoffAnchor"),
            HandoffCueEndOffsetMs               = p.FindPropertyRelative("_handoffCueEndOffsetMs"),
            HandoffPeakOffsetMs                 = p.FindPropertyRelative("_handoffPeakOffsetMs"),
            SustainPose                         = p.FindPropertyRelative("_sustainPose"),
            SustainHoldSeconds                  = p.FindPropertyRelative("_sustainHoldSeconds"),
            SustainFadeSeconds                  = p.FindPropertyRelative("_sustainFadeSeconds"),
            SustainDeArticulateSeconds          = p.FindPropertyRelative("_sustainDeArticulateSeconds"),
            SustainBaseScaleWithMaster          = p.FindPropertyRelative("_sustainBaseScaleWithMaster"),
            UseSustainPerClassTails             = p.FindPropertyRelative("_useSustainPerClassTails"),
            SustainFallbackTailResolution       = p.FindPropertyRelative("_sustainFallbackTailResolution"),
            SustainNormalizeFallbackTail        = p.FindPropertyRelative("_sustainNormalizeFallbackTail"),
            StandbyMode                          = p.FindPropertyRelative("_standbyMode"),
            InterruptedLineMode                  = p.FindPropertyRelative("_interruptedLineMode"),
            StandbyDeArticulateSeconds           = p.FindPropertyRelative("_standbyDeArticulateSeconds"),
            StandbyHoldSeconds               = p.FindPropertyRelative("_standbyHoldSeconds"),
            StandbyFadeSeconds               = p.FindPropertyRelative("_standbyFadeSeconds"),
            StandbyScaleWithMaster           = p.FindPropertyRelative("_standbyScaleWithMaster"),
            IsrMode                          = p.FindPropertyRelative("_isrMode"),
            IsrHoldTarget                    = p.FindPropertyRelative("_isrHoldTarget"),
            IsrDeArticulationTarget          = p.FindPropertyRelative("_isrDeArticulationTarget"),
            IsrFadeTarget                    = p.FindPropertyRelative("_isrFadeTarget"),
            IsrHoldDurationMs                = p.FindPropertyRelative("_isrHoldDurationMs"),
            IsrFadeDurationMultiplier        = p.FindPropertyRelative("_isrFadeDurationMultiplier"),
            IsrFadeFit                       = p.FindPropertyRelative("_isrFadeFit"),
            IsrThresholdMode                 = p.FindPropertyRelative("_isrThresholdMode"),
            IsrCohenMassaroOffsetMs          = p.FindPropertyRelative("_isrCohenMassaroOffsetMs"),
            IsrCustomThresholdMs             = p.FindPropertyRelative("_isrCustomThresholdMs"),
            IsrReferenceTailSeconds          = p.FindPropertyRelative("_isrReferenceTailSeconds"),
            UseIsrPerClassTails              = p.FindPropertyRelative("_useIsrPerClassTails"),
            IsrFallbackTailResolution        = p.FindPropertyRelative("_isrFallbackTailResolution"),
            IsrNormalizeFallbackTail         = p.FindPropertyRelative("_isrNormalizeFallbackTail"),
            ReadySource                      = p.FindPropertyRelative("_readySource"),
            ReadyEnterSeconds                = p.FindPropertyRelative("_readyEnterSeconds"),
            ReadyReleaseSeconds              = p.FindPropertyRelative("_readyReleaseSeconds"),
            ReadyFadeReturn                  = p.FindPropertyRelative("_readyFadeReturn"),
            ReadyReleaseTarget            = p.FindPropertyRelative("_readyReleaseTarget"),
            IsrResidualSource                = p.FindPropertyRelative("_isrResidualSource"),
            IsrComposedBaseSource            = p.FindPropertyRelative("_isrComposedBaseSource"),
            IsrSpokenGain                    = p.FindPropertyRelative("_isrSpokenGain"),
            IsrBlendIntoNext                 = p.FindPropertyRelative("_isrBlendIntoNext"),
            IsrBlendCapMs                    = p.FindPropertyRelative("_isrBlendCapMs"),
            IsrBlendMaxMode                  = p.FindPropertyRelative("_isrBlendMaxMode"),
            Prepare                          = p.FindPropertyRelative("_prepare"),
            PrepareSource                    = p.FindPropertyRelative("_prepareSource"),
            PrepareFadeInSeconds             = p.FindPropertyRelative("_prepareFadeInSeconds"),
            PrepareHoldSeconds               = p.FindPropertyRelative("_prepareHoldSeconds"),
            PrepareBlendCapMs                = p.FindPropertyRelative("_prepareBlendCapMs"),
            PrepareScaleWithMaster           = p.FindPropertyRelative("_prepareScaleWithMaster"),
            ResidualSmoothing                = p.FindPropertyRelative("_residualSmoothing"),
            ResidualFadeOutMs                = p.FindPropertyRelative("_residualFadeOutMs"),
            ProminenceValueFeature                  = p.FindPropertyRelative("_prominenceValueFeature"),
            ProminenceValueCombineRule              = p.FindPropertyRelative("_prominenceValueCombineRule"),
            ProminencePitchContrast                 = p.FindPropertyRelative("_prominencePitchContrast"),
            ProminenceLoudnessContrast              = p.FindPropertyRelative("_prominenceLoudnessContrast"),
            ProminenceObstruentContrast             = p.FindPropertyRelative("_prominenceObstruentContrast"),
            ObstruentProminenceBaseline             = p.FindPropertyRelative("_obstruentProminenceBaseline"),
            ProminenceResponse                      = p.FindPropertyRelative("_prominenceResponse"),
            ProminenceLinearCentre                  = p.FindPropertyRelative("_prominenceLinearCentre"),
            ProminenceLinearSlope                   = p.FindPropertyRelative("_prominenceLinearSlope"),
            ProminenceBandCutMultiplier             = p.FindPropertyRelative("_prominenceBandCutMultiplier"),
            ProminenceDrivenSet                     = p.FindPropertyRelative("_prominenceDrivenSet"),
            ProminenceSonorantIngredient            = p.FindPropertyRelative("_prominenceSonorantIngredient"),
            ProminenceShrinkageK                    = p.FindPropertyRelative("_prominenceShrinkageK"),
            ProminenceFillMode                      = p.FindPropertyRelative("_prominenceFillMode"),
            ProminenceRestFallback                  = p.FindPropertyRelative("_prominenceRestFallback"),
            ProminenceRestFadeEnabled               = p.FindPropertyRelative("_prominenceRestFadeEnabled"),
            ProminenceRestFadeSeconds               = p.FindPropertyRelative("_prominenceRestFadeSeconds"),
            ProminenceRestFadeCurve                 = p.FindPropertyRelative("_prominenceRestFadeCurve"),
            ProminenceStressFloorEnabled            = p.FindPropertyRelative("_prominenceStressFloorEnabled"),
            ProminenceStressFloor                   = p.FindPropertyRelative("_prominenceStressFloor"),
            ProminenceFinalFloorScope               = p.FindPropertyRelative("_prominenceFinalFloorScope"),
            ProminenceClipFinalFloorEnabled         = p.FindPropertyRelative("_prominenceClipFinalFloorEnabled"),
            ProminenceClipFinalFloor                = p.FindPropertyRelative("_prominenceClipFinalFloor"),
            ProminencePhraseFinalFloorEnabled       = p.FindPropertyRelative("_prominencePhraseFinalFloorEnabled"),
            ProminencePhraseFinalFloor              = p.FindPropertyRelative("_prominencePhraseFinalFloor"),
            ProminencePhrasePauseSeconds            = p.FindPropertyRelative("_prominencePhrasePauseSeconds"),
            ProminenceSpreadEnabled                 = p.FindPropertyRelative("_prominenceSpreadEnabled"),
            ProminenceSpreadThreshold               = p.FindPropertyRelative("_prominenceSpreadThreshold"),
            ProminenceSpreadCarry                   = p.FindPropertyRelative("_prominenceSpreadCarry"),
            ProminenceSpreadFollowing               = p.FindPropertyRelative("_prominenceSpreadFollowing"),
            ProminenceSpreadRemainder               = p.FindPropertyRelative("_prominenceSpreadRemainder"),
            ProminenceSpreadPreceding               = p.FindPropertyRelative("_prominenceSpreadPreceding"),
            ProminenceSpreadNextWord                = p.FindPropertyRelative("_prominenceSpreadNextWord"),
            LoudnessSmoothingSpeed                = p.FindPropertyRelative("_loudnessSmoothingSpeed"),
            LoudnessReleaseSpeed                  = p.FindPropertyRelative("_loudnessReleaseSpeed"),
            GapFalloffSpeed                       = p.FindPropertyRelative("_gapFalloffSpeed"),
            ProminenceSmoothingSpeed                = p.FindPropertyRelative("_prominenceSmoothingSpeed"),
            ProminenceSignalSource           = p.FindPropertyRelative("_prominenceSignalSource"),
            StaticProminence                 = p.FindPropertyRelative("_staticProminence"),
            IntensitySource                  = p.FindPropertyRelative("_intensitySource"),
            StaticIntensity                  = p.FindPropertyRelative("_staticIntensity"),
            LoudnessAmplitudeFloor                = p.FindPropertyRelative("_loudnessAmplitudeFloor"),
            UseConstrictionEnforcement           = p.FindPropertyRelative("_useConstrictionEnforcement"),
            ConstrictionEnforcementMode          = p.FindPropertyRelative("_constrictionEnforcementMode"),
            ConstrictionIntensitySource          = p.FindPropertyRelative("_constrictionIntensitySource"),
            ConstrictionEnforcementMinIntensity  = p.FindPropertyRelative("_constrictionEnforcementMinIntensity"),
            ConstrictionEnforcementStrength      = p.FindPropertyRelative("_constrictionEnforcementStrength"),
            ConstrictionClaimsRegion            = p.FindPropertyRelative("_constrictionClaimsRegion"),
            ClaimFollowsFormedShape                   = p.FindPropertyRelative("_claimFollowsFormedShape"),
            ConstrictionClaimScope              = p.FindPropertyRelative("_constrictionClaimScope"),
            ConstrictionClaimInner              = p.FindPropertyRelative("_constrictionClaimInner"),
            ConstrictionClaimOuter              = p.FindPropertyRelative("_constrictionClaimOuter"),
            LowerScopeIsPerRegion                     = ResolveLowerScopeIsPerRegion(p),
            SmoothEnforcementTransitions     = p.FindPropertyRelative("_smoothEnforcementTransitions"),
            UseConstrictionLead                 = p.FindPropertyRelative("_useConstrictionLead"),
            ConstrictionLeadMs                  = p.FindPropertyRelative("_constrictionLeadMs"),
            ConstrictionLeadOpenScale           = p.FindPropertyRelative("_constrictionLeadOpenScale"),
            ConstrictionLeadFastestPoint        = p.FindPropertyRelative("_constrictionLeadFastestPoint"),
            ConstrictionCrowdingResolution      = p.FindPropertyRelative("_constrictionCrowdingResolution"),
            ConstrictionGiveUpOrder             = p.FindPropertyRelative("_constrictionGiveUpOrder"),
            ConstrictionShortestHoldMs          = p.FindPropertyRelative("_constrictionShortestHoldMs"),
            UsePacedContactHandOver                   = p.FindPropertyRelative("_usePacedContactHandOver"),
            UseFittedContactMagnitude                 = p.FindPropertyRelative("_useFittedContactMagnitude"),
            UseLimitedSmoothContacts                  = p.FindPropertyRelative("_useLimitedSmoothContacts"),
            ConstrictionRankSource              = p.FindPropertyRelative("_constrictionRankSource"),
            UseConstrictionSettle               = p.FindPropertyRelative("_useConstrictionSettle"),
            ConstrictionSettleHoldMs            = p.FindPropertyRelative("_constrictionSettleHoldMs"),
            ConstrictionSettleFadeMs            = p.FindPropertyRelative("_constrictionSettleFadeMs"),
            UseConstrictionAuthorityFade        = p.FindPropertyRelative("_useConstrictionAuthorityFade"),
            ConstrictionAuthorityFadeAmount     = p.FindPropertyRelative("_constrictionAuthorityFadeAmount"),
            UseConstrictionRelaxation           = p.FindPropertyRelative("_useConstrictionRelaxation"),
            ConstrictionRelaxationFloor         = p.FindPropertyRelative("_constrictionRelaxationFloor"),
            ConstrictionSoftestCloseSource      = p.FindPropertyRelative("_constrictionSoftestCloseSource"),
            ConstrictionDurationSource          = p.FindPropertyRelative("_constrictionDurationSource"),
            ConstrictionRelaxationRoom          = p.FindPropertyRelative("_constrictionRelaxationRoom"),
            ConstrictionRelaxationVariation     = p.FindPropertyRelative("_constrictionRelaxationVariation"),
            ConstrictionLeadCrowdingMode        = p.FindPropertyRelative("_constrictionLeadCrowdingMode"),
            ConstrictionLeadContestThreshold     = p.FindPropertyRelative("_constrictionLeadContestThreshold"),
            ConstrictionReleaseContestThreshold  = p.FindPropertyRelative("_constrictionReleaseContestThreshold"),
            UseConstrictionRelease              = p.FindPropertyRelative("_useConstrictionRelease"),
            ConstrictionReleaseMs               = p.FindPropertyRelative("_constrictionReleaseMs"),
            ConstrictionReleaseOpenScale        = p.FindPropertyRelative("_constrictionReleaseOpenScale"),
            ConstrictionReleaseCrowdingMode     = p.FindPropertyRelative("_constrictionReleaseCrowdingMode"),
            ConstrictionReleaseCrowdedScale     = p.FindPropertyRelative("_constrictionReleaseCrowdedScale"),
            ConstrictionLeadCrowdedScale        = p.FindPropertyRelative("_constrictionLeadCrowdedScale"),
            EffortBlendMode                  = p.FindPropertyRelative("_effortBlendMode"),
            EffortLoudnessWeight             = p.FindPropertyRelative("_effortLoudnessWeight"),
            EffortPitchWeight                = p.FindPropertyRelative("_effortPitchWeight"),
            EffortSpectralWeight             = p.FindPropertyRelative("_effortSpectralWeight"),
            EffortRateWeight                 = p.FindPropertyRelative("_effortRateWeight"),
            EffortDurationWeight             = p.FindPropertyRelative("_effortDurationWeight"),
            UseModulatorBudget               = p.FindPropertyRelative("_useModulatorBudget"),
            ModulatorBudgetMode              = p.FindPropertyRelative("_modulatorBudgetMode"),
            ModulatorReductionFloor          = p.FindPropertyRelative("_modulatorReductionFloor"),
            ModulatorExpansionCeiling        = p.FindPropertyRelative("_modulatorExpansionCeiling"),
            UseStressModulation              = p.FindPropertyRelative("_useStressModulation"),
            UnstressedScale                  = p.FindPropertyRelative("_unstressedScale"),
            PrimaryStressedScale             = p.FindPropertyRelative("_primaryStressedScale"),
            SecondaryStressedScale           = p.FindPropertyRelative("_secondaryStressedScale"),
            StressKeySource                  = p.FindPropertyRelative("_stressKeySource"),
            StressKeyPitchWeight             = p.FindPropertyRelative("_stressKeyPitchWeight"),
            StressKeyDurationWeight          = p.FindPropertyRelative("_stressKeyDurationWeight"),
            StressKeyLexicalWeight           = p.FindPropertyRelative("_stressKeyLexicalWeight"),
            StressKeyFullScaleSigma          = p.FindPropertyRelative("_stressKeyFullScaleSigma"),
            StressKeyFallback                = p.FindPropertyRelative("_stressKeyFallback"),
            StressBoostScope                 = p.FindPropertyRelative("_stressBoostScope"),
            StressCutScope                   = p.FindPropertyRelative("_stressCutScope"),
            ReductionScope                   = p.FindPropertyRelative("_reductionScope"),
            ReductionMode                    = p.FindPropertyRelative("_reductionMode"),
            ReductionCeilingShape            = p.FindPropertyRelative("_reductionCeilingShape"),
            ReductionStrength                = p.FindPropertyRelative("_reductionStrength"),
            ReductionDurationGate            = p.FindPropertyRelative("_reductionDurationGate"),
            ReductionGradedDurationWeight    = p.FindPropertyRelative("_reductionGradedDurationWeight"),
            ReductionGradedCentralWeight     = p.FindPropertyRelative("_reductionGradedCentralWeight"),
            ReductionRespectBasePose         = p.FindPropertyRelative("_reductionRespectBasePose"),
            UseOrganicVariation              = p.FindPropertyRelative("_useOrganicVariation"),
            OrganicVariationTimeMode         = p.FindPropertyRelative("_organicVariationTimeMode"),
            OrganicVariationRelativeRatio    = p.FindPropertyRelative("_organicVariationRelativeRatio"),
            UseGlobalJitter                  = p.FindPropertyRelative("_useGlobalJitter"),
            JitterAmount                     = p.FindPropertyRelative("_jitterAmount"),
            JitterSpeed                      = p.FindPropertyRelative("_jitterSpeed"),
            UseTimingJitter                  = p.FindPropertyRelative("_useTimingJitter"),
            TimingJitterMs                   = p.FindPropertyRelative("_timingJitterMs"),
            TimingJitterSpeed                = p.FindPropertyRelative("_timingJitterSpeed"),
            UseIntensityPerturbation         = p.FindPropertyRelative("_useIntensityPerturbation"),
            IntensityPerturbation            = p.FindPropertyRelative("_intensityPerturbation"),
            IntensityPerturbationSpeed       = p.FindPropertyRelative("_intensityPerturbationSpeed"),
            UseShimmer                       = p.FindPropertyRelative("_useShimmer"),
            ShimmerMode                      = p.FindPropertyRelative("_shimmerMode"),
            ShimmerAmount                    = p.FindPropertyRelative("_shimmerAmount"),
            ShimmerSpeed                     = p.FindPropertyRelative("_shimmerSpeed"),
            UseOpennessMicroMovement         = p.FindPropertyRelative("_useOpennessMicroMovement"),
            MicroMovementAmount              = p.FindPropertyRelative("_microMovementAmount"),
            OutputSmoothingMethod            = p.FindPropertyRelative("_outputSmoothingMethod"),
            OutputSmoothingMode              = p.FindPropertyRelative("_outputSmoothingMode"),
            OutputSmoothingRate              = p.FindPropertyRelative("_outputSmoothingRate"),
            OutputSmoothingPrimaryRate       = p.FindPropertyRelative("_outputSmoothingPrimaryRate"),
            OutputSmoothingSecondaryRate     = p.FindPropertyRelative("_outputSmoothingSecondaryRate"),
            OutputSmoothingEMASpeed          = p.FindPropertyRelative("_outputSmoothingEMASpeed"),
            OutputSmoothingEMAPrimarySpeed   = p.FindPropertyRelative("_outputSmoothingEMAPrimarySpeed"),
            OutputSmoothingEMASecondarySpeed = p.FindPropertyRelative("_outputSmoothingEMASecondarySpeed"),
            OutputSmoothingPolish            = p.FindPropertyRelative("_outputSmoothingPolish"),
            OutputSmoothingPolishMode        = p.FindPropertyRelative("_outputSmoothingPolishMode"),
            OutputSmoothingPolishSpeed       = p.FindPropertyRelative("_outputSmoothingPolishSpeed"),
            OutputSmoothingPolishPrimarySpeed   = p.FindPropertyRelative("_outputSmoothingPolishPrimarySpeed"),
            OutputSmoothingPolishSecondarySpeed = p.FindPropertyRelative("_outputSmoothingPolishSecondarySpeed"),
            OutputSmoothingLeanGranularity   = p.FindPropertyRelative("_outputSmoothingLeanGranularity"),
            OutputMotionMode                 = p.FindPropertyRelative("_outputMotionMode"),
            OutputMotionTopSpeedMode         = p.FindPropertyRelative("_outputMotionTopSpeedMode"),
            OutputMotionTopSpeedPrimaryPercent   = p.FindPropertyRelative("_outputMotionTopSpeedPrimaryPercent"),
            OutputMotionTopSpeedSecondaryPercent = p.FindPropertyRelative("_outputMotionTopSpeedSecondaryPercent"),
            OutputMotionTopSpeedPrimaryAdd   = p.FindPropertyRelative("_outputMotionTopSpeedPrimaryAdd"),
            OutputMotionTopSpeedSecondaryAdd = p.FindPropertyRelative("_outputMotionTopSpeedSecondaryAdd"),
            OutputMotionCatchUpPrimaryMs     = p.FindPropertyRelative("_outputMotionCatchUpPrimaryMs"),
            OutputMotionCatchUpSecondaryMs   = p.FindPropertyRelative("_outputMotionCatchUpSecondaryMs"),
            OutputMotionEasePrimaryMs        = p.FindPropertyRelative("_outputMotionEasePrimaryMs"),
            OutputMotionEaseSecondaryMs      = p.FindPropertyRelative("_outputMotionEaseSecondaryMs"),
            OutputMotionSettlePrimaryMs      = p.FindPropertyRelative("_outputMotionSettlePrimaryMs"),
            OutputMotionSettleSecondaryMs    = p.FindPropertyRelative("_outputMotionSettleSecondaryMs"),
            OutputMotionInWindDown           = p.FindPropertyRelative("_outputMotionInWindDown"),
            UseAnticipatoryOffset            = p.FindPropertyRelative("_useAnticipatoryOffset"),
            AnticipatoryOffsetMs             = p.FindPropertyRelative("_anticipatoryOffsetMs"),
            UseEffortScaling                 = p.FindPropertyRelative("_useEffortScaling"),
            EffortSource                     = p.FindPropertyRelative("_effortSource"),
            EffortReadsSonorants             = p.FindPropertyRelative("_effortReadsSonorants"),
            ManualEffort                     = p.FindPropertyRelative("_manualEffort"),
            BaseEffort                       = p.FindPropertyRelative("_baseEffort"),
            EffortWindowMs                   = p.FindPropertyRelative("_effortWindowMs"),
            EffortMax                        = p.FindPropertyRelative("_effortMax"),
        };
    }
}
#endif
