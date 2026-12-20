// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



    [CustomEditor(typeof(FaceCueThinkingClip))]
    [CanEditMultipleObjects]
    internal class FaceCueThinkingClipEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueThinkingClip.";

        static readonly string[] SourceOptions = { "Character's Setting", "This Clip" };

        static readonly EnumSegment[] VerticalSegments =
        {
            new EnumSegment((int)LookAwayVertical.Up, "Up"),
            new EnumSegment((int)LookAwayVertical.Down, "Down"),
        };

        static readonly EnumSegment[] SidewaysSegments =
        {
            new EnumSegment((int)LookAwaySide.Centre, "None"),
            new EnumSegment((int)LookAwaySide.Left, "Left"),
            new EnumSegment((int)LookAwaySide.Right, "Right"),
        };

        static readonly string DirectionFoldKey = FaceCueSectionState.Key(FoldKeyPrefix, "Direction");
        static readonly string SizeFoldKey = FaceCueSectionState.Key(FoldKeyPrefix, "Size");
        static readonly string TimingFoldKey = FaceCueSectionState.Key(FoldKeyPrefix, "Timing");
        static readonly string HeadFoldKey = FaceCueSectionState.Key(FoldKeyPrefix, "Head");

        SerializedProperty _lookAway;
        SerializedProperty _setDirection;
        SerializedProperty _vertical;
        SerializedProperty _sideways;
        SerializedProperty _setSize;
        SerializedProperty _verticalSizeDeg;
        SerializedProperty _horizontalSizeDeg;
        SerializedProperty _setTiming;
        SerializedProperty _awayPaceMs;
        SerializedProperty _backPaceMs;
        SerializedProperty _setHead;
        SerializedProperty _headShare;
        SerializedProperty _eyeStretch;


        System.Action _directionRows;
        System.Action _sizeRows;
        System.Action _timingRows;
        System.Action _headRows;

        void OnEnable()
        {
            _lookAway          = serializedObject.FindProperty(nameof(FaceCueThinkingClip.LookAway));
            _setDirection      = serializedObject.FindProperty(nameof(FaceCueThinkingClip.SetDirection));
            _vertical          = serializedObject.FindProperty(nameof(FaceCueThinkingClip.Vertical));
            _sideways          = serializedObject.FindProperty(nameof(FaceCueThinkingClip.Sideways));
            _setSize           = serializedObject.FindProperty(nameof(FaceCueThinkingClip.SetSize));
            _verticalSizeDeg   = serializedObject.FindProperty(nameof(FaceCueThinkingClip.VerticalSizeDeg));
            _horizontalSizeDeg = serializedObject.FindProperty(nameof(FaceCueThinkingClip.HorizontalSizeDeg));
            _setTiming         = serializedObject.FindProperty(nameof(FaceCueThinkingClip.SetTiming));
            _awayPaceMs        = serializedObject.FindProperty(nameof(FaceCueThinkingClip.AwayPaceMs));
            _backPaceMs        = serializedObject.FindProperty(nameof(FaceCueThinkingClip.BackPaceMs));
            _setHead           = serializedObject.FindProperty(nameof(FaceCueThinkingClip.SetHead));
            _headShare         = serializedObject.FindProperty(nameof(FaceCueThinkingClip.HeadShare));
            _eyeStretch        = serializedObject.FindProperty(nameof(FaceCueThinkingClip.EyeStretch));

            _directionRows = DirectionRows;
            _sizeRows = SizeRows;
            _timingRows = TimingRows;
            _headRows = HeadRows;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            bool relabel = false;

            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Thinking Clip",
                    "This character thinks while the playhead is inside the clip");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    using (var lookAwayChange = new EditorGUI.ChangeCheckScope())
                    {
                        FaceCueEditorDrawers.Field(_lookAway, "Look Away", FieldTier.Basic);
                        relabel = lookAwayChange.changed;
                    }


                    bool lookAwayOn = _lookAway.boolValue || _lookAway.hasMultipleDifferentValues;
                    DrawSection("Direction", DirectionFoldKey, FieldTier.Basic, lookAwayOn, _setDirection, _directionRows);
                    DrawSection("Size", SizeFoldKey, FieldTier.Basic, lookAwayOn, _setSize, _sizeRows);
                    DrawSection("Timing", TimingFoldKey, FieldTier.Expert, lookAwayOn, _setTiming, _timingRows);
                    DrawSection("Head", HeadFoldKey, FieldTier.Basic, lookAwayOn, _setHead, _headRows);
                });
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }

            serializedObject.ApplyModifiedProperties();
            if (relabel) RelabelSelectedClips();
        }



        void DrawSection(string title, string foldKey, FieldTier gate, bool live, SerializedProperty set, System.Action rows)
        {
            bool expanded = FaceCueSectionState.GetFold(foldKey, true);
            FaceCueEditorDrawers.Section(title, ref expanded, () =>
            {
                using (new EditorGUI.DisabledScope(!live))
                {
                    SourceRow(set, gate);
                    using (new EditorGUI.DisabledScope(!SetOnClip(set))) rows();
                }
            }, nested: true, gateOn: gate);
            FaceCueSectionState.SetFold(foldKey, expanded);
        }

        void DirectionRows()
        {
            FaceCueEditorDrawers.SegmentedRowField(_vertical, "Vertical", FieldTier.Basic, VerticalSegments);
            FaceCueEditorDrawers.SegmentedRowField(_sideways, "Sideways", FieldTier.Basic, SidewaysSegments);
        }

        void SizeRows()
        {
            FaceCueEditorDrawers.Field(_verticalSizeDeg, "Vertical Size (°)", FieldTier.Basic);
            FaceCueEditorDrawers.Field(_horizontalSizeDeg, "Horizontal Size (°)", FieldTier.Advanced);
        }

        void TimingRows()
        {
            FaceCueEditorDrawers.Field(_awayPaceMs, "Away Pace (ms)", FieldTier.Expert);
            FaceCueEditorDrawers.Field(_backPaceMs, "Back Pace (ms)", FieldTier.Expert);
        }

        void HeadRows()
        {
            FaceCueEditorDrawers.Field(_headShare, "Head Share (%)", FieldTier.Basic);
            FaceCueEditorDrawers.Field(_eyeStretch, "Eye Stretch (%)", FieldTier.Advanced);
        }

        static void SourceRow(SerializedProperty set, FieldTier tier)
            => FaceCueEditorDrawers.SegmentedRowField(set, "Taken From", SourceOptions, 1, tier, set.tooltip);


        static bool SetOnClip(SerializedProperty set) => set.boolValue || set.hasMultipleDifferentValues;



        void RelabelSelectedClips()
        {
            bool relabelled = false;
            foreach (TimelineClip clip in TimelineEditor.selectedClips)
            {
                if (!(clip.asset is FaceCueThinkingClip asset)) continue;
                bool selected = false;
                foreach (var t in targets)
                    if (ReferenceEquals(t, asset)) selected = true;
                if (!selected) continue;

                TrackAsset track = clip.GetParentTrack();
                if (track != null) Undo.RecordObject(track, "Change Look Away");
                relabelled |= FaceCueThinkingClipTimelineEditor.Relabel(clip);
            }

            if (relabelled) TimelineEditor.Refresh(RefreshReason.ContentsModified);
        }
    }
}
#endif
