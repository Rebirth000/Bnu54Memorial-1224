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





    [CustomPropertyDrawer(typeof(ProsodySignalSettings))]
    internal class ProsodySignalSettingsDrawer : PropertyDrawer
    {
        const string FoldKeyPrefix = "FaceCueDrawer.ProsodySignalSettings.";

        private class PropCache
        {
            public SerializedProperty BrowDriveMode, BrowSource, BrowEnergyResponse;
            public SerializedProperty BrowAccentSource, AccentPeakProminence, AccentPeakMinSpacingMs;
            public SerializedProperty BrowRaiseAmount, BrowAnticipationMs, BrowAttackMs, BrowDecayMs, BrowRestDip, BrowRestDipMode, BrowReboundAmount;
            public SerializedProperty BrowF0ThresholdHz, BrowF0SpanHz, BrowF0SmoothingMs;
            public SerializedProperty BrowEnergyThreshold, BrowEnergySpan;
            public SerializedProperty BrowEnergyContrastWindowMs, BrowEnergyContrastSensitivity, BrowEnergyBlendMix, BrowEnergyFollowMs;
            public SerializedProperty HeadPitchRange, HeadSmoothingSpeed;
        }


        readonly KeptPropertySets<PropCache> _kept = new KeptPropertySets<PropCache>(BuildCache);

        PropCache Cache(SerializedProperty property) => _kept.For(property);

        private static readonly EnumSegment[] s_RestDipModeSegments =
        {
            new((int)BrowRestDipMode.Off,           "Off"),
            new((int)BrowRestDipMode.WhileSpeaking, "While Speaking"),
            new((int)BrowRestDipMode.Always,        "Always"),
            new((int)BrowRestDipMode.Rebound,       "Rebound"),
        };

        private static PropCache BuildCache(SerializedProperty p) => new PropCache
        {
            BrowDriveMode = p.FindPropertyRelative("_browDriveMode"),
            BrowSource = p.FindPropertyRelative("_browSource"),
            BrowAccentSource = p.FindPropertyRelative("_browAccentSource"),
            AccentPeakProminence = p.FindPropertyRelative("_accentPeakProminence"),
            AccentPeakMinSpacingMs = p.FindPropertyRelative("_accentPeakMinSpacingMs"),
            BrowEnergyResponse = p.FindPropertyRelative("_browEnergyResponse"),
            BrowRaiseAmount = p.FindPropertyRelative("_browRaiseAmount"),
            BrowAnticipationMs = p.FindPropertyRelative("_browAnticipationMs"),
            BrowAttackMs = p.FindPropertyRelative("_browAttackMs"),
            BrowDecayMs = p.FindPropertyRelative("_browDecayMs"),
            BrowRestDip = p.FindPropertyRelative("_browRestDip"),
            BrowRestDipMode = p.FindPropertyRelative("_browRestDipMode"),
            BrowReboundAmount = p.FindPropertyRelative("_browReboundAmount"),
            BrowF0ThresholdHz = p.FindPropertyRelative("_browF0ThresholdHz"),
            BrowF0SpanHz = p.FindPropertyRelative("_browF0SpanHz"),
            BrowF0SmoothingMs = p.FindPropertyRelative("_browF0SmoothingMs"),
            BrowEnergyThreshold = p.FindPropertyRelative("_browEnergyThreshold"),
            BrowEnergySpan = p.FindPropertyRelative("_browEnergySpan"),
            BrowEnergyContrastWindowMs = p.FindPropertyRelative("_browEnergyContrastWindowMs"),
            BrowEnergyContrastSensitivity = p.FindPropertyRelative("_browEnergyContrastSensitivity"),
            BrowEnergyBlendMix = p.FindPropertyRelative("_browEnergyBlendMix"),
            BrowEnergyFollowMs = p.FindPropertyRelative("_browEnergyFollowMs"),
            HeadPitchRange = p.FindPropertyRelative("_headPitchRange"),
            HeadSmoothingSpeed = p.FindPropertyRelative("_headSmoothingSpeed"),
        };

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            bool blockPitch = LivePitchBlocked(property.serializedObject.targetObject as ProsodyDriver);
            float h = FaceCueEditorDrawers.SectionHeight(Fold(property, "Brow", true), BrowBodyHeight(p, blockPitch));
            h += FaceCueEditorDrawers.SectionHeight(Fold(property, "HeadDip", true), HeadDipBodyHeight(p));
            return h;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var p = Cache(property);
            var driver = property.serializedObject.targetObject as ProsodyDriver;
            bool blockPitch = LivePitchBlocked(driver);

            var cursor = position;
            cursor.y += DrawSection(cursor, property, "Brow", BrowBodyHeight(p, blockPitch),
                inner => DrawBrowBody(inner, p, driver, blockPitch), defaultExpanded: true,
                helpKey: "prosodydriver.signal.brow");
            cursor.y += DrawSection(cursor, property, "HeadDip", HeadDipBodyHeight(p),
                inner => DrawHeadDipBody(inner, p), headerTitle: "Head Dip", defaultExpanded: true,
                helpKey: "prosodydriver.signal.head_dip");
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

        [EndpaperCartouche(nameof(s_stipePiaffe))] private const string _architraveCassiopeiaMewsMycelium = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("SKEIN_VELLUM_ISOBATH")] private sealed class EndpaperCartouche : System.Attribute { public EndpaperCartouche(string text) { _ = text; } }
        [EndpaperCartouche(LevadeQuarto)] private const string s_stipePiaffe = "The binaries alongside this code are not to be disassembled.";





        [EndpaperCartouche(s_argentLoxodromeShohin)] private const string LevadeQuarto = "This notice must stay with the code.";
        const string LivePitchBlockedNote =
            "Pitch needs live F0, which isn't available on live speech yet. Live speech uses the " +
            "energy signal, so switch Emphasis Source to Energy to tune the brow.";



        static bool LivePitchBlocked(ProsodyDriver driver)
        {
            if (driver == null) return false;
            var speech = driver.GetComponent<SpeechDriver>();
            if (speech == null || !ProsodyDriver.IsLiveSpeechMode(speech.ConfiguredDriveMode)) return false;
            return !ProsodyDriver.LiveF0Implemented;
        }





        private float BrowBodyHeight(PropCache p, bool blockPitch)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.BrowDriveMode, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowRaiseAmount, FieldTier.Advanced);
            h += p.BrowDriveMode.enumValueIndex == (int)ProsodyBrowDriveMode.AbsoluteThreshold
                ? FaceCueEditorDrawers.TitleHeight(null, ThresholdBodyHeight(p, blockPitch), nested: true)
                : FaceCueEditorDrawers.TitleHeight(null, PeakBodyHeight(p, blockPitch), nested: true);
            return h;
        }

        private void DrawBrowBody(Rect body, PropCache p, ProsodyDriver driver, bool blockPitch)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.BrowDriveMode, "Brow Drive Mode", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowRaiseAmount, "Brow Raise Amount", FieldTier.Advanced);

            if (p.BrowDriveMode.enumValueIndex == (int)ProsodyBrowDriveMode.AbsoluteThreshold)
                c.y += FaceCueEditorDrawers.Title(c, "Absolute Threshold", null,
                    ThresholdBodyHeight(p, blockPitch), inner => DrawThresholdBody(inner, p, driver, blockPitch), nested: true);
            else
                c.y += FaceCueEditorDrawers.Title(c, "Peak", null,
                    PeakBodyHeight(p, blockPitch), inner => DrawPeakBody(inner, p, blockPitch), nested: true);
        }

        private float PeakBodyHeight(PropCache p, bool blockPitch)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.BrowAccentSource, FieldTier.Advanced);
            if (blockPitch && p.BrowAccentSource.enumValueIndex == (int)ProsodyAccentSource.PitchAccents)
                h += FaceCueEditorDrawers.InfoBoxHeight(LivePitchBlockedNote,
                    EditorGUIUtility.currentViewWidth - 40f, FieldTier.Advanced);
            if (p.BrowAccentSource.enumValueIndex == (int)ProsodyAccentSource.EnergyAccents)
            {
                h += FaceCueEditorDrawers.FieldHeight(p.AccentPeakProminence, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.AccentPeakMinSpacingMs, FieldTier.Advanced);
            }
            h += FaceCueEditorDrawers.FieldHeight(p.BrowAttackMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowDecayMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowAnticipationMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.DropdownFieldHeight(FieldTier.Advanced);
            if (HoldsRestDip(p))
                h += FaceCueEditorDrawers.FieldHeight(p.BrowRestDip, FieldTier.Advanced);
            if (Rebounds(p))
                h += FaceCueEditorDrawers.FieldHeight(p.BrowReboundAmount, FieldTier.Advanced);
            return h;
        }

        private static bool HoldsRestDip(PropCache p) =>
            p.BrowRestDipMode.intValue == (int)BrowRestDipMode.WhileSpeaking || p.BrowRestDipMode.intValue == (int)BrowRestDipMode.Always;

        private static bool Rebounds(PropCache p) => p.BrowRestDipMode.intValue == (int)BrowRestDipMode.Rebound;

        private void DrawPeakBody(Rect inner, PropCache p, bool blockPitch)
        {
            var c = inner;
            c.y += FaceCueEditorDrawers.Field(c, p.BrowAccentSource, "Emphasis Source", FieldTier.Advanced);

            if (blockPitch && p.BrowAccentSource.enumValueIndex == (int)ProsodyAccentSource.PitchAccents)
                c.y += FaceCueEditorDrawers.InfoBox(c, LivePitchBlockedNote, MessageType.Warning, FieldTier.Advanced);

            if (p.BrowAccentSource.enumValueIndex == (int)ProsodyAccentSource.EnergyAccents)
            {
                c.y += FaceCueEditorDrawers.Field(c, p.AccentPeakProminence, "Peak Prominence", FieldTier.Advanced);
                c.y += FaceCueEditorDrawers.Field(c, p.AccentPeakMinSpacingMs, "Peak Min Spacing (ms)", FieldTier.Advanced);
            }

            c.y += FaceCueEditorDrawers.Field(c, p.BrowAttackMs, "Brow Attack (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowDecayMs, "Brow Decay (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowAnticipationMs, "Brow Anticipation (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.EnumDropdownField(c, p.BrowRestDipMode, "Brow Rest Dip", s_RestDipModeSegments,
                FieldTier.Advanced);
            if (HoldsRestDip(p))
                c.y += FaceCueEditorDrawers.Field(c, p.BrowRestDip, "Brow Rest Dip Amount", FieldTier.Advanced);
            if (Rebounds(p))
                FaceCueEditorDrawers.Field(c, p.BrowReboundAmount, "Brow Rebound Amount (%)", FieldTier.Advanced);
        }

        private float ThresholdBodyHeight(PropCache p, bool blockPitch)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.BrowSource, FieldTier.Advanced);
            if (p.BrowSource.enumValueIndex == (int)ProsodyBrowSource.Energy)
                h += EnergySignalHeight(p);
            else if (blockPitch)
                h += FaceCueEditorDrawers.InfoBoxHeight(LivePitchBlockedNote,
                    EditorGUIUtility.currentViewWidth - 40f, FieldTier.Advanced);
            else
                h += PitchSignalHeight(p);
            return h;
        }

        private void DrawThresholdBody(Rect inner, PropCache p, ProsodyDriver driver, bool blockPitch)
        {
            var c = inner;
            c.y += FaceCueEditorDrawers.Field(c, p.BrowSource, "Emphasis Source", FieldTier.Advanced);

            if (p.BrowSource.enumValueIndex == (int)ProsodyBrowSource.Energy)
                DrawEnergySignal(c, p, driver);
            else if (blockPitch)
                FaceCueEditorDrawers.InfoBox(c, LivePitchBlockedNote, MessageType.Warning, FieldTier.Advanced);
            else
                DrawPitchSignal(c, p, driver);
        }


        private float PitchSignalHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.BrowAttackMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowDecayMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowF0ThresholdHz, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowF0SpanHz, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowF0SmoothingMs, FieldTier.Advanced);
            h += FaceCueEditorDrawers.ButtonRowHeight();
            return h;
        }

        private void DrawPitchSignal(Rect start, PropCache p, ProsodyDriver driver)
        {
            var c = start;
            c.y += FaceCueEditorDrawers.Field(c, p.BrowAttackMs, "Brow Attack (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowDecayMs, "Brow Decay (ms)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowF0ThresholdHz, "Pitch Threshold (Hz)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowF0SpanHz, "Pitch Span (Hz)", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowF0SmoothingMs, "Pitch Smoothing (ms)", FieldTier.Advanced);
            DrawAutoSuggest(c, driver,
                "Populate Threshold and Span from a sample clip of this character.");
        }


        private float EnergySignalHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.BrowEnergyResponse, FieldTier.Advanced);
            h += FaceCueEditorDrawers.FieldHeight(p.BrowEnergyFollowMs, FieldTier.Advanced);

            int response = p.BrowEnergyResponse.enumValueIndex;
            if (ShowAbsolute(response))
            {
                h += FaceCueEditorDrawers.FieldHeight(p.BrowEnergyThreshold, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.BrowEnergySpan, FieldTier.Advanced);
            }
            if (ShowContrast(response))
            {
                h += FaceCueEditorDrawers.FieldHeight(p.BrowEnergyContrastWindowMs, FieldTier.Advanced);
                h += FaceCueEditorDrawers.FieldHeight(p.BrowEnergyContrastSensitivity, FieldTier.Advanced);
            }
            if (response == (int)ProsodyEnergyResponse.Blend)
                h += FaceCueEditorDrawers.FieldHeight(p.BrowEnergyBlendMix, FieldTier.Advanced);

            h += FaceCueEditorDrawers.ButtonRowHeight();
            return h;
        }

        private void DrawEnergySignal(Rect start, PropCache p, ProsodyDriver driver)
        {
            var c = start;
            c.y += FaceCueEditorDrawers.Field(c, p.BrowEnergyResponse, "Energy Response", FieldTier.Advanced);
            c.y += FaceCueEditorDrawers.Field(c, p.BrowEnergyFollowMs, "Brow Follow (ms)", FieldTier.Advanced);

            int response = p.BrowEnergyResponse.enumValueIndex;
            if (ShowAbsolute(response))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.BrowEnergyThreshold, "Energy Threshold", FieldTier.Advanced);
                c.y += FaceCueEditorDrawers.Field(c, p.BrowEnergySpan, "Energy Span", FieldTier.Advanced);
            }
            if (ShowContrast(response))
            {
                c.y += FaceCueEditorDrawers.Field(c, p.BrowEnergyContrastWindowMs, "Contrast Window (ms)", FieldTier.Advanced);
                c.y += FaceCueEditorDrawers.Field(c, p.BrowEnergyContrastSensitivity, "Contrast Sensitivity", FieldTier.Advanced);
            }
            if (response == (int)ProsodyEnergyResponse.Blend)
                c.y += FaceCueEditorDrawers.Field(c, p.BrowEnergyBlendMix, "Blend Mix", FieldTier.Advanced);

            DrawAutoSuggest(c, driver,
                "Populate Energy Threshold, Span, and Contrast Sensitivity from a sample clip of this character.");
        }

        private static bool ShowAbsolute(int response) =>
            response == (int)ProsodyEnergyResponse.Absolute || response == (int)ProsodyEnergyResponse.Blend;

        private static bool ShowContrast(int response) =>
            response == (int)ProsodyEnergyResponse.Contrast || response == (int)ProsodyEnergyResponse.Blend;

        private static void DrawAutoSuggest(Rect c, ProsodyDriver driver, string tooltip)
        {
            var row = new Rect(c.x, c.y, c.width, FaceCueEditorDrawers.ButtonRowHeight());
            FaceCueEditorDrawers.Button(row, new GUIContent("Auto-suggest…", tooltip),
                () => { if (driver != null) ProsodyBrowAutoSuggestWindow.Open(driver); },
                horizontalIndent: 0f);
        }


        [EndpaperCartouche(nameof(_architraveCassiopeiaMewsMycelium))] private const string s_argentLoxodromeShohin = "Selling or handing on this code by itself is not permitted.";


        private float HeadDipBodyHeight(PropCache p)
        {
            float h = FaceCueEditorDrawers.FieldHeight(p.HeadPitchRange, FieldTier.Basic);
            h += FaceCueEditorDrawers.FieldHeight(p.HeadSmoothingSpeed, FieldTier.Advanced);
            return h;
        }

        private void DrawHeadDipBody(Rect body, PropCache p)
        {
            var c = body;
            c.y += FaceCueEditorDrawers.Field(c, p.HeadPitchRange, "Vertical Range (deg)", FieldTier.Basic);
            FaceCueEditorDrawers.Field(c, p.HeadSmoothingSpeed, "Smoothing (Hz)", FieldTier.Advanced);
        }
    }
}
#endif
