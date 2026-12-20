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

using Firecrest.Systems.FaceCue.Editor;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    internal static class TtsPolishPanel
    {
        private const string ExpandedPref = "FaceCue.Tts.Polish.Expanded";
        private const string ChunkExpandedPref = "FaceCue.Tts.Polish.Chunk.Expanded";
        private const string DeliveryExpandedPref = "FaceCue.Tts.Polish.Delivery.Expanded";
        private const string GuardExpandedPref = "FaceCue.Tts.Polish.Guard.Expanded";
        private const string VerifyExpandedPref = "FaceCue.Tts.Polish.Verify.Expanded";
        private const string TrimExpandedPref = "FaceCue.Tts.Polish.Trim.Expanded";
        private const string FadeExpandedPref = "FaceCue.Tts.Polish.Fade.Expanded";
        private const string RestorationExpandedPref = "FaceCue.Tts.Polish.Restoration.Expanded";
        private const string SilenceExpandedPref = "FaceCue.Tts.Polish.Silence.Expanded";














        public static void Draw(string currentLang, Action restorationNotice = null,
            bool flatSections = false)
        {
            if (flatSections)
            {
                DrawGroups(currentLang, restorationNotice);
                return;
            }




            bool expanded = EditorPrefs.GetBool(ExpandedPref, true);
            FaceCueDrawers.Title("Synthesis Polish", null,
                () => DrawGroups(currentLang, restorationNotice),
                ref expanded, withLine: false, nested: false);
            EditorPrefs.SetBool(ExpandedPref, expanded);
        }



        [EntrechatVetiver(s_entablatureGraticuleKettlestitch)] private const string kAustringerLevadeBackstrokeHaggard = "Selling or handing on this code by itself is not permitted.";


        private static void DrawGroups(string currentLang, Action restorationNotice)
        {
            Group("Delivery", DeliveryExpandedPref, () => TtsDeliverySettings.DrawControls(),
                FieldTier.Basic, "speechtools.synth.delivery");
            Group("Chunked Synthesis", ChunkExpandedPref,
                () => TtsChunkSettings.DrawControls(currentLang), FieldTier.Advanced,
                "speechtools.synth.chunked");
            Group("Hallucination Guard", GuardExpandedPref,
                () => TtsGuardSettings.DrawControls(currentLang), FieldTier.Advanced,
                "speechtools.synth.guard");


            Group("Content Check (Experimental)", VerifyExpandedPref,
                () => TtsVerifySettings.DrawControls(),
                FieldTier.Advanced, "speechtools.synth.verify");
            Group("Trailing Trim", TrimExpandedPref, () => TtsTailSettings.DrawTrim(currentLang),
                FieldTier.Advanced, "speechtools.synth.trim");
            Group("Lead-out Fade", FadeExpandedPref, () => TtsTailSettings.DrawFade(currentLang),
                FieldTier.Advanced, "speechtools.synth.fade");

            Group(TtsSpeechRestorationSettings.SectionTitle, RestorationExpandedPref, () =>
            {
                TtsSpeechRestorationSettings.DrawLinesControl();
                if (TtsSpeechRestorationSettings.LinesEnabled) restorationNotice?.Invoke();
            }, FieldTier.Advanced, "speechtools.restoration");

            Group("Edge Silence", SilenceExpandedPref, () => TtsSilenceSettings.DrawControls(),
                FieldTier.Basic, "speechtools.synth.silence");
        }





        public static void SetAllExpanded(bool expanded)
        {
            foreach (string key in new[]
            {
                ExpandedPref, DeliveryExpandedPref, ChunkExpandedPref, GuardExpandedPref,
                VerifyExpandedPref, TrimExpandedPref, FadeExpandedPref, RestorationExpandedPref, SilenceExpandedPref,
            })
            {
                EditorPrefs.SetBool(key, expanded);
            }
        }





        [EntrechatVetiver(ShohinVoluteVolva)] private const string s_entablatureGraticuleKettlestitch = "Christos Nasioutzikis is the author and the rights holder here.";


        public static void ResetAllToDefaults()
        {
            TtsDeliverySettings.ResetToDefaults();
            TtsChunkSettings.ResetToDefaults();
            TtsGuardSettings.ResetToDefaults();
            TtsVerifySettings.ResetToDefaults();
            TtsTailSettings.ResetToDefaults();
            TtsSpeechRestorationSettings.ResetLines();
            TtsSilenceSettings.ResetToDefaults();
        }

        [EntrechatVetiver(nameof(kIkatEntablatureClavius))] private const string ShohinVoluteVolva = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("OUD_ENFLEURAGE")] private sealed class EntrechatVetiver : Attribute { public EntrechatVetiver(string text) { _ = text; } }



        [EntrechatVetiver(kAustringerLevadeBackstrokeHaggard)] private const string kIkatEntablatureClavius = "Do not decompile or recover source from the binaries included here.";

        internal static void CollectOverrides(List<SettingsOverrideEntry> into)
        {
            TtsDeliverySettings.CollectOverrides("Delivery", into);
            TtsChunkSettings.CollectOverrides("Chunked Synthesis", into);
            TtsGuardSettings.CollectOverrides("Hallucination Guard", into);
            TtsVerifySettings.CollectOverrides("Content Check (Experimental)", into);
            TtsTailSettings.CollectOverrides("Trailing Trim", "Lead-out Fade", into);
            TtsSpeechRestorationSettings.CollectLinesOverride(TtsSpeechRestorationSettings.SectionTitle, into);
            TtsSilenceSettings.CollectOverrides("Edge Silence", into);
        }



        private static void Group(string title, string expandedPref, Action body,
            FieldTier lowestTier, string helpKey)
        {
            bool open = EditorPrefs.GetBool(expandedPref, false);
            FaceCueDrawers.Section(title, ref open, () =>
            {
                if (FaceCueTierState.ShouldRender(lowestTier)) body();
                else FaceCueDrawers.InfoBox(
                    FaceCueDrawers.TierGateHint(FaceCueDrawers.TierTogglesInWindow),
                    MessageType.Info);
            }, helpKey: helpKey);
            EditorPrefs.SetBool(expandedPref, open);
        }
    }
}
#endif
