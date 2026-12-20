// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




    [CustomEditor(typeof(FaceCueEmotionClip))]
    [CanEditMultipleObjects]
    internal class FaceCueEmotionClipEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEmotionClip.";

        static readonly string RiseAndFallFoldKey = FaceCueSectionState.Key(FoldKeyPrefix, "RiseAndFall");
        static readonly string BlendingFoldKey = FaceCueSectionState.Key(FoldKeyPrefix, "Blending");

        SerializedProperty _mode;
        SerializedProperty _emotion;
        SerializedProperty _intensity;
        SerializedProperty _emotionJson;
        SerializedProperty _emotionBlend;
        SerializedProperty _repeatBlend;
        SerializedProperty _leaveResidualMood;


        System.Action _riseAndFallRows;
        System.Action _blendingRows;
        System.Action _validateCueFile;



        static readonly EnumSegment[] EmotionBlendSegments =
        {
            new EnumSegment((int)EmotionDriver.BlendOverride.Inherit, "Character's Setting"),
            new EnumSegment((int)EmotionDriver.BlendOverride.ContributedMax, "Contributed Max"),
            new EnumSegment((int)EmotionDriver.BlendOverride.RequestedMax, "Requested Max"),
            new EnumSegment((int)EmotionDriver.BlendOverride.PotentialMax, "Potential Max"),
            new EnumSegment((int)EmotionDriver.BlendOverride.Additive, "Additive"),
            new EnumSegment((int)EmotionDriver.BlendOverride.WeightedAverage, "Weighted Average"),
        };


        static readonly EnumSegment[] RepeatBlendSegments =
        {
            new EnumSegment((int)EmotionDriver.BlendOverride.Inherit, "Character's Setting"),
            new EnumSegment((int)EmotionDriver.BlendOverride.ContributedMax, "Contributed Max"),
            new EnumSegment((int)EmotionDriver.BlendOverride.RequestedMax, "Requested Max"),
            new EnumSegment((int)EmotionDriver.BlendOverride.PotentialMax, "Potential Max"),
        };

        const string RepeatCoercedHint =
            "Repeats only combine by the three Max rules. Additive plays here as Potential Max, and " +
            "Weighted Average plays as Contributed Max.";

        const string PickPrompt = "(pick an emotion)";
        EmotionLibrary _library;
        readonly List<string> _options = new List<string>();

        const string RiseTooltip =
            "How long this emotion takes to come up, set by the ease handle at the clip's start.\n\n" +
            "New clips start from the emotion's own timing, and the shape inside the clip follows it.";

        const string FallTooltip =
            "How long this emotion takes to go away, set by the ease handle at the clip's end.\n\n" +
            "New clips start from the emotion's own timing, and the shape inside the clip follows it.";

        const string StandardLibraryTail =
            "\n\nThis character has no Emotion Library of its own, so the timing the emotion asks for is the " +
            "standard library's.";

        const string RiseTooltipStandardLibrary = RiseTooltip + StandardLibraryTail;
        const string FallTooltipStandardLibrary = FallTooltip + StandardLibraryTail;

        const string OverlappedHint =
            "This side overlaps a neighbour, so Timeline hides its handle and the value is set here.";

        const string CueFileTimingRow = "Carried by the cue file";

        const string CueFileTimingTooltip =
            "A cue file carries its own timing for every emotion in it, so there is nothing to set here.";

        const string UnresolvedTimingRow = "Select the clip on its track to see its timing";

        const string StandInLibraryNote =
            "No character is bound to this track, so the timing shown is the standard library's.";

        string _validationMessage;
        MessageType _validationSeverity;

        void OnEnable()
        {
            _mode        = serializedObject.FindProperty(nameof(FaceCueEmotionClip.Mode));
            _emotion     = serializedObject.FindProperty(nameof(FaceCueEmotionClip.EmotionName));
            _library = null;
            _intensity   = serializedObject.FindProperty(nameof(FaceCueEmotionClip.Intensity));
            _emotionJson = serializedObject.FindProperty(nameof(FaceCueEmotionClip.EmotionJson));
            _emotionBlend = serializedObject.FindProperty(nameof(FaceCueEmotionClip.EmotionBlend));
            _repeatBlend  = serializedObject.FindProperty(nameof(FaceCueEmotionClip.RepeatBlend));
            _leaveResidualMood = serializedObject.FindProperty(nameof(FaceCueEmotionClip.LeaveResidualMood));

            _riseAndFallRows = DrawRiseAndFallRows;
            _blendingRows = DrawBlendingRows;
            _validateCueFile = ValidateCueFile;
        }

        bool PlaysOneEmotion => _mode.enumValueIndex == (int)FaceCueEmotionClip.SourceMode.Emotion;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Emotion Clip",
                    "An emotion this character plays while the playhead is inside the clip");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    using (var modeChange = new EditorGUI.ChangeCheckScope())
                    {
                        FaceCueEditorDrawers.Field(_mode, "Plays", FieldTier.Basic);
                        if (modeChange.changed) _validationMessage = null;
                    }

                    if (PlaysOneEmotion)
                    {
                        DrawEmotionField();
                        FaceCueEditorDrawers.Field(_intensity, "Intensity", FieldTier.Basic);
                    }
                    else
                    {
                        DrawCueFileRows();
                    }

                    FaceCueEditorDrawers.Field(_leaveResidualMood, "Leave Residual Mood", FieldTier.Basic);

                    DrawSection("Rise & Fall", RiseAndFallFoldKey, _riseAndFallRows);
                    DrawSection("Blending", BlendingFoldKey, _blendingRows);
                });
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }
            serializedObject.ApplyModifiedProperties();
        }


        static void DrawSection(string title, string foldKey, System.Action rows)
        {
            bool expanded = FaceCueSectionState.GetFold(foldKey, true);
            FaceCueEditorDrawers.Section(title, ref expanded, rows, nested: true, gateOn: FieldTier.Basic);
            FaceCueSectionState.SetFold(foldKey, expanded);
        }

        void DrawCueFileRows()
        {
            FaceCueEditorDrawers.Field(_emotionJson, "Emotion Cue File", FieldTier.Basic);

            if (_emotionJson.objectReferenceValue == null)
            {
                FaceCueEditorDrawers.InfoBox(
                    "Assign a baked emotion cue file (the emotion .json the baker writes " +
                    "alongside a line). The clip plays nothing until one is set.",
                    MessageType.Info, FieldTier.Basic);
            }

            FaceCueEditorDrawers.Button("Validate Cue File", _validateCueFile);
            if (!string.IsNullOrEmpty(_validationMessage))
                FaceCueEditorDrawers.InfoBox(_validationMessage, _validationSeverity, FieldTier.Basic);
        }

        void DrawRiseAndFallRows()
        {
            if (!PlaysOneEmotion)
            {
                FaceCueEditorDrawers.ReadOnlyTextRow(" ", CueFileTimingRow, FieldTier.Basic,
                    tooltip: CueFileTimingTooltip);
                return;
            }

            DrawTiming();
            DrawStoredClipIn();
        }



        void DrawBlendingRows()
        {
            FaceCueEditorDrawers.EnumDropdownField(_emotionBlend, "Emotion Blend",
                EmotionBlendSegments, FieldTier.Basic);
            FaceCueEditorDrawers.EnumDropdownField(_repeatBlend, "Repeat Blend",
                RepeatBlendSegments, FieldTier.Advanced);


            if (_repeatBlend.hasMultipleDifferentValues) return;
            var stored = (EmotionDriver.BlendOverride)_repeatBlend.intValue;
            if (stored == EmotionDriver.BlendOverride.Additive || stored == EmotionDriver.BlendOverride.WeightedAverage)
                FaceCueEditorDrawers.InfoBox(RepeatCoercedHint, MessageType.Info, FieldTier.Advanced);
        }





        EmotionLibrary ResolveLibrary()
        {
            if (_library == null)
            {
                EmotionLibraryAsset asset = LibraryResolver.ResolveEmotionLibraryAsset(null);
                _library = EmotionLibrary.FromData(asset != null ? asset.data : EmotionLibraryData.CreateDefault());
            }
            return _library;
        }

        void DrawEmotionField()
        {
            ResolveLibrary();


            string current = _emotion.stringValue;
            string shown = string.IsNullOrEmpty(current) ? PickPrompt
                : _library.TryResolveName(current, out string main) ? main : current;





            _options.Clear();
            var names = _library.DeclaredEmotions;
            for (int i = 0; i < names.Count; i++)
                if (!EmotionVocabulary.IsNeutral(names[i])) _options.Add(names[i]);

            if (!_options.Contains(shown)) _options.Insert(0, shown);

            FaceCueEditorDrawers.DropdownField("Emotion", _options,
                () => shown,
                picked =>
                {
                    if (picked == PickPrompt || picked == current) return;

                    bool firstChoice = string.IsNullOrEmpty(current);
                    _emotion.stringValue = picked;
                    serializedObject.ApplyModifiedProperties();

                    TimelineClip clip = ResolveClip();
                    if (clip != null)
                    {
                        FaceCueEmotionClipSeeding.SeedForEmotionChange(
                            clip, (FaceCueEmotionClip)target, firstChoice);
                        TimelineEditor.Refresh(RefreshReason.ContentsModified);
                    }

                    Repaint();
                }, FieldTier.Basic, tooltip: _emotion.tooltip);

            if (string.IsNullOrEmpty(current))
                FaceCueEditorDrawers.InfoBox(
                    "Pick the emotion this clip plays. It plays nothing until one is set.",
                    MessageType.Info, FieldTier.Basic);
            else if (!_library.TryResolveName(current, out _))
                FaceCueEditorDrawers.InfoBox(
                    "'" + current + "' is not an emotion the library declares, so this clip plays nothing.",
                    MessageType.Warning, FieldTier.Basic);
        }





        void DrawTiming()
        {
            TimelineClip clip = ResolveClip();
            if (clip == null)
            {
                FaceCueEditorDrawers.ReadOnlyTextRow(" ", UnresolvedTimingRow, FieldTier.Basic);
                return;
            }

            var asset = (FaceCueEmotionClip)target;
            FaceCueEmotionClipSeeding.DefaultSource source =
                FaceCueEmotionClipSeeding.ResolveDefaults(clip, asset, out float defRise, out float defFall);
            bool standardLibrary = source == FaceCueEmotionClipSeeding.DefaultSource.CharacterWithoutLibrary;
            string emotion = asset.ResolveEmotionName();

            bool riseDiffers = DrawTimingSide(clip, asset, true, defRise, emotion,
                standardLibrary ? RiseTooltipStandardLibrary : RiseTooltip);
            bool fallDiffers = DrawTimingSide(clip, asset, false, defFall, emotion,
                standardLibrary ? FallTooltipStandardLibrary : FallTooltip);

            if (source == FaceCueEmotionClipSeeding.DefaultSource.NoCharacterBound)
                FaceCueEditorDrawers.InfoBox(StandInLibraryNote, MessageType.Info, FieldTier.Basic);

            if (FaceCueEmotionClipSeeding.IsStale(clip, asset, defRise, defFall))
            {
                FaceCueEditorDrawers.InfoBox(
                    "This clip's timing no longer matches what " + (emotion ?? "this emotion") + " asks for. " +
                    "Refresh to take the emotion's own timing again.", MessageType.Info, FieldTier.Basic);
            }


            using (new EditorGUI.DisabledScope(!riseDiffers && !fallDiffers))
            {
                FaceCueEditorDrawers.Button("Restore Defaults", () =>
                {
                    FaceCueEmotionClipSeeding.Seed(clip, asset, "Restore Emotion Clip Timing");
                    TimelineEditor.Refresh(RefreshReason.ContentsModified);
                });
            }
        }



        bool DrawTimingSide(TimelineClip clip, FaceCueEmotionClip asset, bool isRise, float asked, string emotion,
            string tooltip)
        {
            string label = isRise ? "Rise" : "Fall";
            double stored = FaceCueEmotionClipSeeding.ReadRawEase(clip, isRise);
            string storedText = Seconds(stored);
            string askedText = Seconds(asked);
            bool differs = storedText != askedText;



            bool overlapped = isRise ? clip.hasBlendIn : clip.hasBlendOut;

            if (overlapped)
            {
                using (var change = new EditorGUI.ChangeCheckScope())
                {
                    float edited = EditorGUILayout.FloatField(new GUIContent(label, tooltip), (float)stored);
                    if (change.changed)
                    {
                        TrackAsset track = clip.GetParentTrack();
                        Undo.RecordObjects(new Object[] { track, asset }, "Set Emotion Clip Timing");
                        FaceCueEmotionClipSeeding.WriteRawEase(clip, isRise, Mathf.Max(0f, edited));
                        asset.MarkAuthors(isRise);
                        EditorUtility.SetDirty(asset);
                        TimelineEditor.Refresh(RefreshReason.ContentsModified);
                    }
                }

                if (emotion != null)
                    FaceCueEditorDrawers.ReadOnlyTextRow(" ", emotion + " asks for " + askedText, FieldTier.Basic);
                FaceCueEditorDrawers.InfoBox(OverlappedHint, MessageType.Info, FieldTier.Basic);
                return differs;
            }

            string readout = emotion == null ? storedText
                : differs ? storedText + "   (" + emotion + " asks for " + askedText + ")"
                : storedText + ", as " + emotion + " asks";
            FaceCueEditorDrawers.ReadOnlyTextRow(label, readout, FieldTier.Basic, grayed: false, tooltip: tooltip);
            return differs;
        }

        static string Seconds(double seconds) => seconds.ToString("0.##", CultureInfo.InvariantCulture) + "s";




        void DrawStoredClipIn()
        {
            TimelineClip clip = ResolveClip();
            if (clip == null) return;

            double stored = FaceCueEmotionClipSeeding.ReadRawClipIn(clip);
            if (stored <= 0.0001) return;

            FaceCueEditorDrawers.InfoBox(
                "This clip still holds a Clip In of " +
                stored.ToString("0.##", CultureInfo.InvariantCulture) +
                "s from an earlier trim. An emotion clip no longer uses it. Clearing it keeps the " +
                "clip playing exactly as it does now.", MessageType.Info, FieldTier.Basic);

            FaceCueEditorDrawers.Button("Clear Clip In", () =>
            {
                TrackAsset track = clip.GetParentTrack();
                if (track != null) Undo.RecordObject(track, "Clear Emotion Clip In");
                FaceCueEmotionClipSeeding.ClearRawClipIn(clip);
                TimelineEditor.Refresh(RefreshReason.ContentsModified);
            });
        }


        TimelineClip ResolveClip()
        {
            foreach (TimelineClip clip in TimelineEditor.selectedClips)
                if (clip.asset == target) return clip;
            return null;
        }

        void ValidateCueFile()
        {
            var asset = _emotionJson.objectReferenceValue as TextAsset;
            if (asset == null)
            {
                Report("No cue file assigned.", MessageType.Warning);
                return;
            }

            EmotionCueData data;
            try
            {
                data = EmotionCueData.Load(asset.text, ResolveLibrary(), false, out _, out bool[] dropped);
                if (data == null || data.Cues == null || data.Cues.Length == 0)
                {
                    Report("'" + asset.name + "' did not parse as emotion cue data. Expected the " +
                           "emotion .json the baker writes alongside a line.", MessageType.Error);
                    return;
                }

                int droppedCount = 0;
                for (int i = 0; i < dropped.Length; i++)
                    if (dropped[i]) droppedCount++;

                var cues = data.Cues;
                string span = cues[0].Start.ToString("F2", CultureInfo.InvariantCulture) + "s – " +
                              cues[cues.Length - 1].End.ToString("F2", CultureInfo.InvariantCulture) + "s";

                if (droppedCount > 0)
                    Report("Valid: " + cues.Length + " cue(s), " + span + ". " + droppedCount +
                           " entr" + (droppedCount == 1 ? "y" : "ies") + " dropped (unknown emotion names).",
                           MessageType.Warning);
                else
                    Report("Valid: " + cues.Length + " cue(s), " + span + ".", MessageType.Info);
            }
            catch (System.Exception ex)
            {
                Report("'" + asset.name + "' failed to parse: " + ex.Message, MessageType.Error);
            }
        }

        void Report(string message, MessageType severity)
        {
            _validationMessage = message;
            _validationSeverity = severity;
            Repaint();
        }
    }
}
#endif
