// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{






    [CustomEditor(typeof(SpeakerContext))]
    [CanEditMultipleObjects]
    internal class SpeakerContextEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.SpeakerContext.";


        SerializedProperty _audioSource;
        SerializedProperty _audioSourceUnconfirmed;
        SerializedProperty _cueRegistry;
        SerializedProperty _cueRegistryScope;
        SerializedProperty _cueBackend;
        SerializedProperty _cueLoadingMode;
        SerializedProperty _audioDelayMethod;
        SerializedProperty _phonemeCueAddressPrefix;
        SerializedProperty _emotionCueAddressPrefix;
        SerializedProperty _retainBundleAfterFirstLoad;
        SerializedProperty _preloadNextLines;
        SerializedProperty _pauseDemotionSeconds;
        SerializedProperty _pausedLineClock;
        SerializedProperty _pausedLine;
        SerializedProperty _talkingDetectionMode;
        SerializedProperty _talkingAmplitudeThreshold;
        SerializedProperty _talkingHoldSeconds;
        SerializedProperty _verbose;
        SerializedProperty _levelSource;
        SerializedProperty _unreadableClipLevel;
        SerializedProperty _characterLevelDb;
        SerializedProperty _characterNoiseFloorDb;
        SerializedProperty _characterLevelSuggestedFrom;

        void OnEnable()
        {
            _audioSource                = serializedObject.FindProperty("_audioSource");
            _audioSourceUnconfirmed     = serializedObject.FindProperty("_audioSourceUnconfirmed");
            _cueRegistry                = serializedObject.FindProperty("_cueRegistry");
            _cueRegistryScope           = serializedObject.FindProperty("_cueRegistryScope");
            _cueBackend                 = serializedObject.FindProperty("_cueBackend");
            _cueLoadingMode             = serializedObject.FindProperty("_cueLoadingMode");
            _audioDelayMethod           = serializedObject.FindProperty("_audioDelayMethod");
            _phonemeCueAddressPrefix    = serializedObject.FindProperty("_phonemeCueAddressPrefix");
            _emotionCueAddressPrefix    = serializedObject.FindProperty("_emotionCueAddressPrefix");
            _retainBundleAfterFirstLoad = serializedObject.FindProperty("_retainBundleAfterFirstLoad");
            _preloadNextLines           = serializedObject.FindProperty("_preloadNextLines");
            _pauseDemotionSeconds       = serializedObject.FindProperty("_pauseDemotionSeconds");
            _pausedLineClock            = serializedObject.FindProperty("_pausedLineClock");
            _pausedLine                 = serializedObject.FindProperty("_pausedLine");
            _talkingDetectionMode       = serializedObject.FindProperty("_talkingDetectionMode");
            _talkingAmplitudeThreshold  = serializedObject.FindProperty("_talkingAmplitudeThreshold");
            _talkingHoldSeconds         = serializedObject.FindProperty("_talkingHoldSeconds");
            _verbose                    = serializedObject.FindProperty("_verbose");
            _levelSource                = serializedObject.FindProperty("_levelSource");
            _unreadableClipLevel        = serializedObject.FindProperty("_unreadableClipLevel");
            _characterLevelDb           = serializedObject.FindProperty("_characterLevelDb");
            _characterNoiseFloorDb      = serializedObject.FindProperty("_characterNoiseFloorDb");
            _characterLevelSuggestedFrom = serializedObject.FindProperty("_characterLevelSuggestedFrom");

        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Speaker Context",
                    "This character's voice audio and the cue data that drives its face");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

                    DrawReferences();
                    DrawVoice();
                    DrawCueLoading();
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

        #region References

        void DrawReferences()
        {
            FaceCueEditorDrawers.Title("References", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    using (var audioSourceChange = new EditorGUI.ChangeCheckScope())
                    {
                        FaceCueEditorDrawers.Field(_audioSource, "Audio Source", FieldTier.Advanced);
                        if (audioSourceChange.changed)
                        {
                            if (_audioSourceUnconfirmed != null) _audioSourceUnconfirmed.boolValue = false;
                            serializedObject.ApplyModifiedProperties();
                            ForEachTarget(c => c.SetAudioSource((AudioSource)_audioSource.objectReferenceValue));
                        }
                    }

                    VoiceSourceRow.Draw(serializedObject, FieldTier.Advanced);




                    var ctx = target as SpeakerContext;
                    if (Application.isPlaying && ctx != null && ctx.IsMicBacked)
                    {
                        string device = string.IsNullOrEmpty(ctx.MicDeviceName)
                            ? "default" : ctx.MicDeviceName;
                        var prevColor = GUI.color;
                        GUI.color = new Color(0.95f, 0.55f, 0.2f);
                        EditorGUILayout.LabelField("● Live Mic [" + device + "]",
                            EditorStyles.miniBoldLabel);
                        GUI.color = prevColor;
                    }
                    else if (Application.isPlaying && ctx != null && ctx.ActiveLineAudio.IsLiveVoice)
                    {
                        var prevColor = GUI.color;
                        GUI.color = new Color(0.95f, 0.55f, 0.2f);
                        EditorGUILayout.LabelField("● Live Voice", EditorStyles.miniBoldLabel);
                        GUI.color = prevColor;
                    }
                }, gateOn: FieldTier.Advanced), gateOn: FieldTier.Advanced,
                helpKey: "speakercontext.references");
        }

        #endregion

        #region Voice


        void DrawVoice()
        {
            FaceCueEditorDrawers.Title("Voice", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    DrawVoiceGroup("Voice Level", "VoiceLevel", false, FieldTier.Advanced, DrawVoiceLevelRows,
                        "speakercontext.voice_level", VoiceLevelTip);
                    DrawVoiceGroup("Talking Detection", "TalkingDetection", false, FieldTier.Basic,
                        DrawTalkingDetectionRows, "speakercontext.talking_detection", TalkingDetectionTip);
                    DrawVoiceGroup("Paused Line", "PausedLine", false, FieldTier.Expert, DrawPausedLineRows,
                        null, PausedLineTip);
                }, gateOn: FieldTier.Basic), gateOn: FieldTier.Basic);
        }

        void DrawVoiceGroup(string title, string foldKey, bool openByDefault, FieldTier gate, System.Action body,
            string helpKey, string tooltip)
        {
            bool expanded = GetFold(foldKey, openByDefault);
            FaceCueEditorDrawers.Title(title, null, body, ref expanded, withLine: false, nested: true,
                gateOn: gate, helpKey: helpKey, cullKey: foldKey, tooltip: tooltip);
            SetFold(foldKey, expanded);
        }

        void DrawTalkingDetectionRows()
        {
            FaceCueEditorDrawers.SegmentedRowField(_talkingDetectionMode, "Detection", FieldTier.Basic,
                new EnumSegment[]
                {
                    new((int)TalkingDetectionMode.Amplitude,    "Amplitude"),
                    new((int)TalkingDetectionMode.ClipPlayback, "Clip Playback"),
                });


            if (_talkingDetectionMode.intValue == (int)TalkingDetectionMode.Amplitude)
            {
                FaceCueEditorDrawers.Field(_talkingAmplitudeThreshold, "Amplitude Threshold", FieldTier.Expert);
                FaceCueEditorDrawers.Field(_talkingHoldSeconds, "Talking Hold", FieldTier.Expert);
            }
        }

        const string TalkingDetectionTip =
            "How FaceCue tells that this character is speaking right now. How often it blinks, how its eyes move " +
            "and how it breathes all follow it.";


        void DrawPausedLineRows()
        {
            FaceCueEditorDrawers.Field(_pausedLine, "Mouth State", FieldTier.DevOnly);
            FaceCueEditorDrawers.Field(_pauseDemotionSeconds, "Closes After (s)", FieldTier.Expert);
            FaceCueEditorDrawers.SegmentedRowField(_pausedLineClock, "Counted In", FieldTier.Expert);
        }

        const string PausedLineTip =
            "What happens while this character's voice line is paused partway through.";


        [CoiffureTopgallantNupp(kBowspritTwill)] private const string s_kettlestitchFolioCourbetteTannin = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("ZEITNOT_STEDMAN")] private sealed class CoiffureTopgallantNupp : System.Attribute { public CoiffureTopgallantNupp(string text) { _ = text; } }
        void DrawVoiceLevelRows()
        {
            FaceCueEditorDrawers.Field(_levelSource, "Source", FieldTier.Advanced);


            if (_levelSource.hasMultipleDifferentValues || _levelSource.intValue == (int)SpeakerLevelSource.Clip)
                FaceCueEditorDrawers.Field(_unreadableClipLevel, "Unreadable Clip Fallback", FieldTier.Expert);

            string from = _characterLevelSuggestedFrom.hasMultipleDifferentValues
                ? "—"
                : string.IsNullOrEmpty(_characterLevelSuggestedFrom.stringValue)
                    ? "Typical values"
                    : _characterLevelSuggestedFrom.stringValue;
            FaceCueEditorDrawers.ReadOnlyTextRow(string.Empty, from, FieldTier.Advanced,
                tooltip: SuggestedFromTip);

            FaceCueEditorDrawers.Field(_characterLevelDb, "Typical Loudness (dB)", FieldTier.Expert);
            FaceCueEditorDrawers.Field(_characterNoiseFloorDb, "Background Noise (dB)", FieldTier.Expert);

            GUILayout.Space(4);
            FaceCueEditorDrawers.Button(SuggestButton,
                () => VoiceLevelSuggestWindow.Open((SpeakerContext)target));
        }

        const string VoiceLevelTip =
            "How loud this character's voice usually is. The live speech modes read the voice against it, so a " +
            "quiet recording and a loud one move the face alike.";

        const string SuggestedFromTip =
            "The clip Suggest Voice Level last suggested these values from. Until then the character uses values " +
            "typical of recorded speech.";

        static readonly GUIContent SuggestButton = new GUIContent("Suggest Voice Level",
            "Suggests this character's voice level from a sample clip of its speech, and stores it here.");

        #endregion

        #region Cue Loading

        [CoiffureTopgallantNupp(s_kettlestitchFolioCourbetteTannin)] private const string kBowspritTwill = "Leave these lines in place.";



        void DrawCueLoading()
        {
            FaceCueEditorDrawers.Title("Cue Loading", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
#if FACECUE_ADDRESSABLES



                    using (new EditorGUI.DisabledScope(Application.isPlaying))
                        FaceCueEditorDrawers.Field(_cueBackend, "Cue Backend", FieldTier.Advanced);


                    bool mixed = _cueBackend.hasMultipleDifferentValues;
                    if (mixed || _cueBackend.intValue != (int)SpeakerContext.CueBackend.Addressables)
                        DrawRouteGroup("Registry", "CueLoadingRegistry", DrawRegistryRows);
                    if (mixed || _cueBackend.intValue != (int)SpeakerContext.CueBackend.Registry)
                        DrawRouteGroup("Addressables", "CueLoadingAddressables", DrawAddressablesRows);
#else
                    DrawRegistryRows();
#endif

                    DrawFirstLoadRows();
                }, gateOn: FieldTier.Advanced), gateOn: FieldTier.Advanced,
                helpKey: "speakercontext.cue_loading");
        }

        void DrawRegistryRows()
        {


            FaceCueEditorDrawers.Field(_cueRegistry, "Cue Registry", FieldTier.Advanced);



            if (_cueRegistry.objectReferenceValue != null)
                FaceCueEditorDrawers.Field(_cueRegistryScope, "Cue Registry Scope", FieldTier.Advanced);
        }

        void DrawFirstLoadRows()
        {
            FaceCueEditorDrawers.SegmentedRowField(_cueLoadingMode, "On First Load", FieldTier.Advanced, CueLoadingSegments);
            FaceCueEditorDrawers.Field(_preloadNextLines, "Preload Next Lines", FieldTier.Advanced);


            if (_cueLoadingMode.hasMultipleDifferentValues || _cueLoadingMode.intValue == (int)SpeakerContext.CueLoadingMode.DelayTheAudio)
                FaceCueEditorDrawers.Field(_audioDelayMethod, "Audio Delay Method", FieldTier.DevOnly);
        }

        static readonly EnumSegment[] CueLoadingSegments =
        {
            new((int)SpeakerContext.CueLoadingMode.WaitToLoad,       "Wait To Load"),
            new((int)SpeakerContext.CueLoadingMode.DelayTheAudio,    "Delay the Audio"),
            new((int)SpeakerContext.CueLoadingMode.LoadInBackground, "Load In Background"),
            new((int)SpeakerContext.CueLoadingMode.Auto,             "Auto"),
        };

#if FACECUE_ADDRESSABLES

        void DrawRouteGroup(string title, string foldKey, System.Action body)
        {
            bool expanded = GetFold(foldKey, false);
            FaceCueEditorDrawers.Title(title, null, () => FaceCueEditorDrawers.HeadlessBox(body),
                ref expanded, withLine: false, nested: true, cullKey: foldKey);
            SetFold(foldKey, expanded);
        }


        void DrawAddressablesRows()
        {
            FaceCueEditorDrawers.Field(_phonemeCueAddressPrefix, "Phoneme Cue Prefix", FieldTier.Advanced);
            FaceCueEditorDrawers.Field(_emotionCueAddressPrefix, "Emotion Cue Prefix", FieldTier.Advanced);
            FaceCueEditorDrawers.Field(_retainBundleAfterFirstLoad, "Retain Bundle After First Load", FieldTier.Expert);
        }
#endif

        #endregion

        #region Controls

        void DrawControls()
        {
            bool expanded = GetFold("Controls", false);
            FaceCueEditorDrawers.Section("Controls", ref expanded, () =>
            {
                FaceCueEditorDrawers.Button("Clear Cue Cache",
                    () => ForEachTarget(c => c.ClearCache()));
                FaceCueEditorDrawers.Button("Reset Clip Tracking",
                    () => ForEachTarget(c => c.ResetClipTracking()));
            }, gateOn: FieldTier.Expert, helpKey: "speakercontext.controls");
            SetFold("Controls", expanded);
        }

        void ForEachTarget(System.Action<SpeakerContext> action)
        {
            foreach (var o in targets)
                if (o is SpeakerContext c) action(c);
        }

        #endregion

        #region Internal Status

        void DrawInternalStatus()
        {
            bool expanded = GetFold("InternalStatus", false);
            FaceCueEditorDrawers.Section("Internal Status", ref expanded, () =>
            {
                var ctx = target as SpeakerContext;
                if (ctx == null) return;

                FaceCueEditorDrawers.ReadOnlyTextRow("Playing",
                    ctx.IsPlaying ? "Yes" : "No", FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Clip ID",
                    string.IsNullOrEmpty(ctx.ActiveClipId) ? "—" : ctx.ActiveClipId,
                    FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Audio Time",
                    ctx.AudioTime.ToString("F3", CultureInfo.InvariantCulture) + " s", FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Cache Size",
                    ctx.CueCacheCount + " clip(s)", FieldTier.Expert);

                FaceCueEditorDrawers.ReadOnlyTextRow("Phoneme Cues",
                    ctx.PhonemeCues != null ? "loaded" : "—", FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Neural Data",
                    ctx.NeuralData != null ? "loaded" : "—", FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Emotion Cues",
                    ctx.EmotionCues != null ? "loaded" : "—", FieldTier.Expert);




                FaceCueEditorDrawers.ReadOnlyTextRow("Subscribers",
                    ctx.AmplitudeSubscriberCount.ToString(), FieldTier.Expert);

                int freq = ctx.AudioSource != null && ctx.AudioSource.clip != null
                    ? ctx.AudioSource.clip.frequency : 0;
                string offsetMs = freq > 0
                    ? (ctx.ResolvedBiasSamples / (float)freq * 1000f).ToString("F1", CultureInfo.InvariantCulture) + " ms"
                    : "0.0 ms";
                FaceCueEditorDrawers.ReadOnlyTextRow("Resolved Offset",
                    offsetMs, FieldTier.DevOnly);



                bool hasSubs = ctx.AmplitudeSubscriberCount > 0;
                FaceCueEditorDrawers.ReadOnlyTextRow("RMS",
                    hasSubs ? ctx.FrameAmplitude.ToString("F4", CultureInfo.InvariantCulture) : "— (no subscribers)",
                    FieldTier.Expert);
                FaceCueEditorDrawers.ReadOnlyTextRow("Peak Abs",
                    ComputePeakAbsDisplay(ctx), FieldTier.DevOnly);
                FaceCueEditorDrawers.ReadOnlyTextRow("Mean Abs",
                    ComputeMeanAbsDisplay(ctx), FieldTier.DevOnly);
            }, gateOn: FieldTier.Expert, helpKey: "speakercontext.internal_status");
            SetFold("InternalStatus", expanded);
        }

        static string ComputePeakAbsDisplay(SpeakerContext ctx)
        {
            if (ctx.AmplitudeSubscriberCount == 0) return "— (no subscribers)";

            float[] buf = ctx.FrameSampleBuffer;
            int count = ctx.FrameSampleCount;
            int channels = ctx.FrameChannels;
            if (buf == null || count <= 0 || channels <= 0) return "—";

            float peak = 0f;
            for (int i = 0; i < count; i += channels)
            {
                float a = buf[i] < 0f ? -buf[i] : buf[i];
                if (a > peak) peak = a;
            }
            return peak.ToString("F4", CultureInfo.InvariantCulture);
        }

        static string ComputeMeanAbsDisplay(SpeakerContext ctx)
        {
            if (ctx.AmplitudeSubscriberCount == 0) return "— (no subscribers)";

            float[] buf = ctx.FrameSampleBuffer;
            int count = ctx.FrameSampleCount;
            int channels = ctx.FrameChannels;
            if (buf == null || count <= 0 || channels <= 0) return "—";

            float sum = 0f;
            int n = 0;
            for (int i = 0; i < count; i += channels)
            {
                sum += buf[i] < 0f ? -buf[i] : buf[i];
                n++;
            }
            return n > 0 ? (sum / n).ToString("F4", CultureInfo.InvariantCulture) : "—";
        }

        public override bool RequiresConstantRepaint()
        {



            if (!Application.isPlaying) return false;
            var ctx = target as SpeakerContext;
            return ctx != null && ctx.IsPlaying
                && FaceCueEditorDrawers.IsComponentExpanded(ctx) && GetFold("InternalStatus", false);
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
