// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




    [CustomEditor(typeof(FaceCueGazeClip))]
    internal class FaceCueGazeClipEditor : UnityEditor.Editor
    {
        SerializedProperty _lookTarget;
        SerializedProperty _setPace;
        SerializedProperty _paceRelaxation;
        SerializedProperty _setBalance;
        SerializedProperty _lookBalance;
        SerializedProperty _whenItTires;
        SerializedProperty _setSettling;
        SerializedProperty _settling;
        SerializedProperty _settleDelay;
        SerializedProperty _settleTime;

        const string PaceFoldKey = "FaceCueGazeClip.Pace";
        const string BalanceFoldKey = "FaceCueGazeClip.Balance";
        const string SettlingFoldKey = "FaceCueGazeClip.Settling";
        static readonly string[] SourceOptions = { "Character's Setting", "This Clip" };


        enum BoundEngine
        {
            NoScene,
            NoCharacter,
            SharesByEffort,
            AimsStraight,
        }

        BoundEngine _boundEngine;
        bool _dropActive;
        bool _targetChanged;
        GUIStyle _dropOverlayLabel;

        void OnEnable()
        {
            _lookTarget = serializedObject.FindProperty(nameof(FaceCueGazeClip.Target));
            _setPace = serializedObject.FindProperty(nameof(FaceCueGazeClip.SetPace));
            _paceRelaxation = serializedObject.FindProperty(nameof(FaceCueGazeClip.PaceRelaxation));
            _setBalance = serializedObject.FindProperty(nameof(FaceCueGazeClip.SetBalance));
            _lookBalance = serializedObject.FindProperty(nameof(FaceCueGazeClip.LookBalance));
            _whenItTires = serializedObject.FindProperty(nameof(FaceCueGazeClip.WhenItTires));
            _setSettling = serializedObject.FindProperty(nameof(FaceCueGazeClip.SetSettling));
            _settling = serializedObject.FindProperty(nameof(FaceCueGazeClip.Settling));
            _settleDelay = serializedObject.FindProperty(nameof(FaceCueGazeClip.SettleDelay));
            _settleTime = serializedObject.FindProperty(nameof(FaceCueGazeClip.SettleTime));
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();


            if (Event.current.type == EventType.Layout) _boundEngine = ResolveBoundEngine();



            Rect body = default;
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                using (var scope = new EditorGUILayout.VerticalScope())
                {
                    FaceCueEditorDrawers.WindowHeader("Gaze Clip",
                        "Where this character looks while the playhead is inside the clip");

                    FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                    {
                        using (var targetChange = new EditorGUI.ChangeCheckScope())
                        {
                            FaceCueEditorDrawers.Field(_lookTarget, "Look Target", FieldTier.Basic);
                            if (targetChange.changed) _targetChanged = true;
                        }

                        if (!HasSceneContext())
                        {
                            FaceCueEditorDrawers.InfoBox(
                                "Open the timeline from the character's Playable Director to point this clip at " +
                                "something. Opening the timeline on its own leaves no scene to pick from, and no " +
                                "character to tell whether Balance and Settling apply: they work only under the " +
                                "Biomechanical engine.",
                                MessageType.Warning, FieldTier.Basic);
                        }
                        else if (_lookTarget.exposedReferenceValue == null)
                        {
                            FaceCueEditorDrawers.InfoBox(
                                "Drop anything from the scene anywhere on this inspector, or pick it in the field " +
                                "above. Left empty, the clip gives the look back, the same as a gap on the track.",
                                MessageType.Info, FieldTier.Basic);
                        }

                        DrawPace();

                        if (_boundEngine == BoundEngine.NoCharacter)
                            FaceCueEditorDrawers.InfoBox(
                                "No character is bound to this track, so the clip can't tell whether Balance and " +
                                "Settling apply: they work only under the Biomechanical engine. Bind the character " +
                                "to the track to see.",
                                MessageType.Warning, FieldTier.Basic);
                        else if (_boundEngine == BoundEngine.AimsStraight)
                            FaceCueEditorDrawers.InfoBox(
                                "Balance and Settling apply under the Biomechanical engine, and this character uses " +
                                "Simple, so they do nothing here.",
                                MessageType.Info, FieldTier.Basic);


                        using (new EditorGUI.DisabledScope(_boundEngine == BoundEngine.AimsStraight))
                        {
                            DrawBalance();
                            DrawSettling();
                        }
                    });

                    body = scope.rect;
                }
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }

            serializedObject.ApplyModifiedProperties();

            if (_targetChanged)
            {
                _targetChanged = false;
                RelabelSelectedClip();
            }

            HandleBodyDrag(body);
        }


        void DrawPace()
        {
            bool expanded = FaceCueSectionState.GetFold(PaceFoldKey, true);
            FaceCueEditorDrawers.Section("Pace", ref expanded, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_setPace, "Taken From", SourceOptions, 1, FieldTier.Basic,
                    _setPace.tooltip);
                using (new EditorGUI.DisabledScope(!_setPace.boolValue))
                {
                    FaceCueEditorDrawers.Field(_paceRelaxation, "Pace Relaxation", FieldTier.Basic);
                    if (_setPace.boolValue && _paceRelaxation.floatValue > EyesDriver.PaceRelaxationEverydayLimit)
                        FaceCueEditorDrawers.InfoBox("Deliberate: slower than people turn in everyday looking.",
                            MessageType.Info, FieldTier.Basic);
                }
            }, nested: true, gateOn: FieldTier.Basic);
            FaceCueSectionState.SetFold(PaceFoldKey, expanded);
        }


        void DrawBalance()
        {
            bool expanded = FaceCueSectionState.GetFold(BalanceFoldKey, true);
            FaceCueEditorDrawers.Section("Balance", ref expanded, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_setBalance, "Taken From", SourceOptions, 1, FieldTier.Basic,
                    _setBalance.tooltip);
                using (new EditorGUI.DisabledScope(!_setBalance.boolValue))
                {
                    FaceCueEditorDrawers.Field(_lookBalance, "Look Balance", FieldTier.Basic);
                    FaceCueEditorDrawers.SegmentedRowField(_whenItTires, "When It Tires", FieldTier.Advanced,
                        EyesDriverEditor.LookBalanceTiringSegments);
                }
            }, nested: true, gateOn: FieldTier.Basic);
            FaceCueSectionState.SetFold(BalanceFoldKey, expanded);
        }


        void DrawSettling()
        {
            bool expanded = FaceCueSectionState.GetFold(SettlingFoldKey, true);
            FaceCueEditorDrawers.Section("Settling", ref expanded, () =>
            {
                FaceCueEditorDrawers.SegmentedRowField(_setSettling, "Taken From", SourceOptions, 1, FieldTier.Basic,
                    _setSettling.tooltip);
                using (new EditorGUI.DisabledScope(!_setSettling.boolValue))
                {
                    FaceCueEditorDrawers.EnumDropdownField(_settling, "Settling", EyesDriverEditor.SettlingSegments,
                        FieldTier.Basic);
                    using (new EditorGUI.DisabledScope(!EyesDriverEditor.SettlingIsTimed(_settling)))
                    {
                        FaceCueEditorDrawers.Field(_settleDelay, "Settle Delay (s)", FieldTier.Advanced);
                        FaceCueEditorDrawers.Field(_settleTime, "Settle Time (s)", FieldTier.Advanced);
                    }
                }
            }, nested: true, gateOn: FieldTier.Basic);
            FaceCueSectionState.SetFold(SettlingFoldKey, expanded);
        }




        bool HasSceneContext() => serializedObject.context != null;



        BoundEngine ResolveBoundEngine()
        {
            if (!(serializedObject.context is PlayableDirector director)) return BoundEngine.NoScene;

            foreach (TimelineClip clip in TimelineEditor.selectedClips)
            {
                if (clip.asset != target) continue;

                TrackAsset track = clip.GetParentTrack();
                EyesDriver eyes = track != null && director.GetGenericBinding(track) is FaceCueBrain brain
                    ? brain.Eyes
                    : null;
                if (eyes == null) return BoundEngine.NoCharacter;
                return eyes.ChainDistributionMode.SharesLookByEffort()
                    ? BoundEngine.SharesByEffort
                    : BoundEngine.AimsStraight;
            }
            return BoundEngine.NoCharacter;
        }




        void HandleBodyDrag(Rect body)
        {
            Event e = Event.current;
            if (!body.Contains(e.mousePosition) && e.type != EventType.DragExited) return;

            switch (e.type)
            {
                case EventType.DragUpdated:
                    if (!DraggingUsableTarget()) break;
                    DragAndDrop.visualMode = HasSceneContext()
                        ? DragAndDropVisualMode.Copy
                        : DragAndDropVisualMode.Rejected;
                    _dropActive = HasSceneContext();
                    e.Use();
                    Repaint();
                    break;

                case EventType.DragPerform:
                    if (!DraggingUsableTarget() || !HasSceneContext()) break;
                    DragAndDrop.AcceptDrag();
                    AssignTarget(FirstDraggedTransform());
                    _dropActive = false;
                    e.Use();
                    Repaint();
                    break;

                case EventType.DragExited:
                    if (!_dropActive) break;
                    _dropActive = false;
                    Repaint();
                    break;

                case EventType.Repaint:
                    if (_dropActive) DrawDropOverlay(body);
                    break;
            }
        }

        void AssignTarget(Transform dropped)
        {
            if (dropped == null) return;

            serializedObject.Update();
            _lookTarget.exposedReferenceValue = dropped;
            serializedObject.ApplyModifiedProperties();
            RelabelSelectedClip();
        }



        void RelabelSelectedClip()
        {
            var resolver = serializedObject.context as IExposedPropertyTable;
            bool relabelled = false;

            foreach (TimelineClip clip in TimelineEditor.selectedClips)
            {
                if (clip.asset != target) continue;

                TrackAsset track = clip.GetParentTrack();
                if (track != null) Undo.RecordObject(track, "Set Look Target");
                relabelled |= FaceCueGazeClipTimelineEditor.Relabel(clip, resolver);
            }

            if (relabelled) TimelineEditor.Refresh(RefreshReason.ContentsModified);
        }

        static bool DraggingUsableTarget() => FirstDraggedTransform() != null;



        static Transform FirstDraggedTransform()
        {
            var refs = DragAndDrop.objectReferences;
            for (int i = 0; i < refs.Length; i++)
            {
                if (refs[i] is GameObject go) return go.transform;
                if (refs[i] is Component component) return component.transform;
            }
            return null;
        }

        void DrawDropOverlay(Rect body)
        {
            FaceCueThemer th = FaceCueEditorDrawers.Themer;
            EditorGUI.DrawRect(body, th.FaceCueOneClickWizardDropOverlayColor);

            if (_dropOverlayLabel == null)
                _dropOverlayLabel = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 12,
                };
            _dropOverlayLabel.normal.textColor = th.FaceCueOneClickWizardDropBorderColor;
            GUI.Label(body, "Drop to look at this", _dropOverlayLabel);
        }
    }
}
#endif
