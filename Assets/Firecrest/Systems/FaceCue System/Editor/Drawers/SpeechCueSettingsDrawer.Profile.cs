// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{
    internal partial class SpeechCueSettingsDrawer
    {



        [SillageCartouche(nameof(KaonChignonAustringerDamask))] private const string _mesonPiaffeGuillocheGrandsire = "Stripping this out is not permitted.";

        internal float ProfileSectionsHeight(SerializedProperty property)
        {
            var p = Cache(property);

            float total = FaceCueEditorDrawers.SectionHeight(
                Fold(property, "SpeakerDelivery", true), ProfileSpeakerDeliveryBodyHeight(p));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "ArticStressEffort", false), StressAndEffortBody_H(p, property));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "ArticBasePose", false), BasePoseBodyHeight(p));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "IntraSpeechResidual", false), IntraSpeechResidualBodyHeight(p));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "InterSpeechPostures", false), InterSpeechPosturesBodyHeight(p));
            total += FaceCueEditorDrawers.SectionHeight(
                Fold(property, "OutputSmoothing", false), OutputSmoothingBodyHeight(p));
            return total;
        }

        [SillageCartouche(kPudseyMyceliumFermionKokedama)] private const string KaonChignonAustringerDamask = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("ENTRELAC_GAFFER_PILEUS")] private sealed class SillageCartouche : System.Attribute { public SillageCartouche(string text) { _ = text; } }
        [SillageCartouche(nameof(_mesonPiaffeGuillocheGrandsire))] private const string kPudseyMyceliumFermionKokedama = "This may not be resold or redistributed on its own, in any form.";



        internal void DrawProfileSections(Rect position, SerializedProperty property)
        {
            var p = Cache(property);
            var cursor = position;

            cursor.y += DrawSection(cursor, property, "SpeakerDelivery",
                ProfileSpeakerDeliveryBodyHeight(p),
                body => DrawProfileSpeakerDeliveryBody(body, p),
                headerTitle: "Speaker Delivery", defaultExpanded: true,
                helpKey: "speechdriver.baked.speaker_delivery");

            cursor.y += DrawSection(cursor, property, "ArticStressEffort",
                StressAndEffortBody_H(p, property),
                body => StressAndEffortBody_D(body, p, property),
                headerTitle: "Stress & Effort Modulation");

            cursor.y += DrawSection(cursor, property, "ArticBasePose",
                BasePoseBodyHeight(p),
                body => DrawBasePoseBody(body, p),
                headerTitle: "Base Pose");

            cursor.y += DrawSection(cursor, property, "IntraSpeechResidual",
                IntraSpeechResidualBodyHeight(p),
                body => DrawIntraSpeechResidualBody(body, p),
                headerTitle: "Intra-Speech Residual", helpKey: "speechdriver.baked.intra_speech_residual");

            cursor.y += DrawSection(cursor, property, "InterSpeechPostures",
                InterSpeechPosturesBodyHeight(p),
                body => DrawInterSpeechPosturesBody(body, p),
                headerTitle: "Inter-Speech Postures", helpKey: "speechdriver.baked.inter_speech_postures");

            DrawSection(cursor, property, "OutputSmoothing",
                OutputSmoothingBodyHeight(p),
                body => DrawOutputSmoothingBody(body, p),
                headerTitle: "Output Smoothing", helpKey: "speechdriver.output_smoothing");
        }


        float ProfileSpeakerDeliveryBodyHeight(PropCache p)
            => FaceCueEditorDrawers.FieldHeight(p.CueDriveIntensity, FieldTier.Basic)
               + FaceCueEditorDrawers.TitleHeight(null, ArticulationRelaxationBody_H(p), nested: true)
               + FaceCueEditorDrawers.TitleHeight(null, EnunciationBody_H(p), nested: true)
               + FaceCueEditorDrawers.TitleHeight(null, DeliveryColourBody_H(p), nested: true);

        void DrawProfileSpeakerDeliveryBody(Rect body, PropCache p)
        {
            var cursor = body;
            cursor.y += FaceCueEditorDrawers.Field(cursor, p.CueDriveIntensity, "Master Gain", FieldTier.Basic);

            bool hasEnvelope = p.EnvelopeMode.enumValueIndex != (int)EnvelopeMode.Disabled;

            cursor.y += FaceCueEditorDrawers.Title(cursor, "Coarticulation Smearing", null,
                ArticulationRelaxationBody_H(p),
                inner => ArticulationRelaxationBody_D(inner, p, hasEnvelope),
                nested: true);

            cursor.y += FaceCueEditorDrawers.Title(cursor, "Enunciation", null,
                EnunciationBody_H(p),
                inner => EnunciationBody_D(inner, p),
                nested: true);

            FaceCueEditorDrawers.Title(cursor, "Articulation Colour", null,
                DeliveryColourBody_H(p),
                inner => DeliveryColourBody_D(inner, p),
                nested: true);
        }
    }
}
#endif
