// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{






    [CustomEditor(typeof(FaceCueDirectorWatcher))]
    [CanEditMultipleObjects]
    internal class FaceCueDirectorWatcherEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.DirectorWatcher.";
        const string IncludeInactiveKey = "FaceCueEditor.DirectorWatcher.CollectIncludeInactive";

        const float CollectButtonGap = 4f;

        const string AppendNote = "\n\nThis adds to the Directors list rather than replacing it, so " +
                                  "directors already listed stay as they are.";

        static readonly GUIContent ThisObjectContent = new GUIContent("This Object",
            "Adds the Playable Directors on this object to the Directors list." + AppendNote);

        static readonly GUIContent ChildrenContent = new GUIContent("Children",
            "Adds the Playable Directors on this object and everything under it to the Directors " +
            "list." + AppendNote);

        static readonly GUIContent SceneContent = new GUIContent("Scene",
            "Adds every Playable Director in the scene to the Directors list." + AppendNote);

        SerializedProperty _directors;
        SerializedProperty _legacyDirector;
        SerializedProperty _explicitSpeakers;
        SerializedProperty _driveOwnedNestedTimelines;
        SerializedProperty _nestingDepth;
        SerializedProperty _verbose;

        ThemedReorderableList _directorsList;
        ThemedReorderableList _speakersList;



        readonly List<PlayableDirector> _collectBuffer = new List<PlayableDirector>(8);

        static bool CollectIncludesInactive
        {
            get => EditorPrefs.GetBool(IncludeInactiveKey, true);
            set => EditorPrefs.SetBool(IncludeInactiveKey, value);
        }

        void OnEnable()
        {
            _directors                 = serializedObject.FindProperty("_directors");
            _legacyDirector            = serializedObject.FindProperty("_director");
            _explicitSpeakers          = serializedObject.FindProperty("_explicitSpeakers");
            _driveOwnedNestedTimelines = serializedObject.FindProperty("_driveOwnedNestedTimelines");
            _nestingDepth              = serializedObject.FindProperty("_nestingDepth");
            _verbose                   = serializedObject.FindProperty("_verbose");

            if (_directors != null && _directors.isArray)
                _directorsList = new ThemedReorderableList(serializedObject, _directors,
                    title: "Directors", tier: FieldTier.Basic, allowAddRemove: true, minCount: 0);

            if (_explicitSpeakers != null && _explicitSpeakers.isArray)
                _speakersList = new ThemedReorderableList(serializedObject, _explicitSpeakers,
                    title: "Speakers", tier: FieldTier.Advanced, allowAddRemove: true, minCount: 0);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FoldLegacyDirectorIntoList();

            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Director Watcher",
                    "Drives every bound character's face from these Timelines' audio tracks");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);

                    DrawReferences();
                    DrawAutoSetup();
                    DrawNestedTimelines();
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




        void FoldLegacyDirectorIntoList()
        {
            if (targets.Length != 1 || _legacyDirector == null || _directors == null) return;

            var legacy = _legacyDirector.objectReferenceValue as PlayableDirector;
            if (legacy == null) return;

            if (!ListContains(_directors, legacy))
            {
                int at = _directors.arraySize;
                _directors.InsertArrayElementAtIndex(at);
                _directors.GetArrayElementAtIndex(at).objectReferenceValue = legacy;
            }

            _legacyDirector.objectReferenceValue = null;
            serializedObject.ApplyModifiedProperties();
        }

        void DrawReferences()
        {
            FaceCueEditorDrawers.Title("References", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    _directorsList?.DoLayoutList(nestedBox: true);
                    _speakersList?.DoLayoutList(nestedBox: true);
                }), helpKey: "directorwatcher.references");
        }



        void DrawAutoSetup()
        {
            if (targets.Length != 1) return;

            bool expanded = GetFold("AutoSetup", false);
            FaceCueEditorDrawers.Title("Auto-Setup Director(s)", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.LabeledToggleButton("Inactive Objects", "Included", "Skipped",
                        () => CollectIncludesInactive, v => CollectIncludesInactive = v,
                        FieldTier.Basic,
                        "Whether the Children and Scene buttons reach Playable Directors on objects " +
                        "that are switched off.\n\nA cutscene is usually switched off until it plays, " +
                        "so leaving these included is what finds them.");

                    DrawCollectRow();
                }), ref expanded);
            SetFold("AutoSetup", expanded);
        }



        void DrawCollectRow()
        {
            var row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(FaceCueEditorDrawers.ButtonRowHeight()),
                GUILayout.ExpandWidth(true));

            float width = (row.width - CollectButtonGap * 2f) / 3f;
            var cell = new Rect(row.x, row.y, width, row.height);

            FaceCueEditorDrawers.Button(cell, ThisObjectContent, CollectFromThisObject);
            cell.x += width + CollectButtonGap;
            FaceCueEditorDrawers.Button(cell, ChildrenContent, CollectFromChildren);
            cell.x += width + CollectButtonGap;
            FaceCueEditorDrawers.Button(cell, SceneContent, CollectFromScene);
        }

        void DrawNestedTimelines()
        {
            FaceCueEditorDrawers.Title("Nested Timelines", null, () =>
                FaceCueEditorDrawers.HeadlessBox(() =>
                {
                    FaceCueEditorDrawers.Field(_driveOwnedNestedTimelines,
                        "Drive Owned Nested Timelines", FieldTier.Advanced);

                    using (new EditorGUI.DisabledScope(!_driveOwnedNestedTimelines.boolValue))
                        FaceCueEditorDrawers.Field(_nestingDepth, "Nesting Depth", FieldTier.Advanced);
                }), gateOn: FieldTier.Advanced, helpKey: "directorwatcher.nested_timelines");
        }

        void DrawControls()
        {
            bool expanded = GetFold("Controls", false);
            FaceCueEditorDrawers.Section("Controls", ref expanded, () =>
            {
                FaceCueEditorDrawers.Button("Refresh Tracks",
                    () => ForEachTarget(w => w.RefreshTracks()));
            }, gateOn: FieldTier.Expert);
            SetFold("Controls", expanded);
        }

        void ForEachTarget(System.Action<FaceCueDirectorWatcher> action)
        {
            foreach (var o in targets)
                if (o is FaceCueDirectorWatcher w) action(w);
        }

        void DrawInternalStatus()
        {
            bool expanded = GetFold("InternalStatus", false);
            FaceCueEditorDrawers.Section("Internal Status", ref expanded, () =>
            {
                var watcher = target as FaceCueDirectorWatcher;
                if (watcher == null) return;

                FaceCueEditorDrawers.ReadOnlyTextRow("Watched Directors",
                    watcher.WatchedDirectorCount.ToString(), FieldTier.Expert);

                for (int i = 0; i < watcher.WatchedDirectorCount; i++)
                {
                    var director = watcher.GetWatchedDirector(i);
                    string name = director != null ? director.name : "<gone>";
                    FaceCueEditorDrawers.ReadOnlyTextRow(name,
                        watcher.IsWatchedDirectorAdopted(i) ? "nested" : "listed", FieldTier.Expert);
                }

                FaceCueEditorDrawers.ReadOnlyTextRow("Driven Lanes",
                    watcher.LaneCount.ToString(), FieldTier.Expert);

                for (int i = 0; i < watcher.LaneCount; i++)
                {
                    var lane = watcher.GetLane(i);
                    string speaker = lane.Speaker != null ? lane.Speaker.name : "<gone>";
                    string director = lane.Director != null ? lane.Director.name : "<gone>";
                    FaceCueEditorDrawers.ReadOnlyTextRow(director + " to " + speaker,
                        DescribeLane(lane), FieldTier.Expert);
                }
            }, gateOn: FieldTier.Expert, helpKey: "directorwatcher.internal_status");
            SetFold("InternalStatus", expanded);
        }

        void CollectFromThisObject()
        {
            var watcher = target as FaceCueDirectorWatcher;
            if (watcher == null) return;

            _collectBuffer.Clear();
            watcher.GetComponents(_collectBuffer);
            AppendCollected();
        }

        void CollectFromChildren()
        {
            var watcher = target as FaceCueDirectorWatcher;
            if (watcher == null) return;

            _collectBuffer.Clear();
            watcher.GetComponentsInChildren(CollectIncludesInactive, _collectBuffer);
            AppendCollected();
        }

        void CollectFromScene()
        {
            _collectBuffer.Clear();
            _collectBuffer.AddRange(FindSceneDirectors(CollectIncludesInactive));
            AppendCollected();
        }



        void AppendCollected()
        {
            if (_directors == null) return;

            int added = 0;
            for (int i = 0; i < _collectBuffer.Count; i++)
            {
                var director = _collectBuffer[i];
                if (director == null || ListContains(_directors, director)) continue;

                int at = _directors.arraySize;
                _directors.InsertArrayElementAtIndex(at);
                _directors.GetArrayElementAtIndex(at).objectReferenceValue = director;
                added++;
            }

            _collectBuffer.Clear();
            if (added == 0) return;

            serializedObject.ApplyModifiedProperties();
            ForEachTarget(w => w.RefreshTracks());
        }

        static bool ListContains(SerializedProperty array, Object value)
        {
            for (int i = 0; i < array.arraySize; i++)
                if (array.GetArrayElementAtIndex(i).objectReferenceValue == value) return true;
            return false;
        }



        static PlayableDirector[] FindSceneDirectors(bool includeInactive)
        {
#if UNITY_6000_6_OR_NEWER
            return Object.FindObjectsByType<PlayableDirector>(
                includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude);
#elif UNITY_2022_2_OR_NEWER
            return Object.FindObjectsByType<PlayableDirector>(
                includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
#else
            return Object.FindObjectsOfType<PlayableDirector>(includeInactive);
#endif
        }








        internal static string DescribeLane(DirectorWatchLane lane)
        {
            if (!lane.IsDriving) return "idle (" + lane.BoundTrackCount + " track(s))";

            string clip = string.IsNullOrEmpty(lane.ActiveClipDisplayName)
                ? "driving"
                : lane.ActiveClipDisplayName;

            return clip + " @ " + lane.LastFedTime.ToString("F2", CultureInfo.InvariantCulture) + "s, " + DescribeAnalysis(lane);
        }




        private static string DescribeAnalysis(DirectorWatchLane lane)
        {
            switch (lane.AnalysisState)
            {
                case LaneAnalysisState.Listening:
                    return "listening";

                case LaneAnalysisState.UnreadableClip:
                    return "clip needs Decompress On Load";

                case LaneAnalysisState.NoClip:
                    return "no audio clip";

                default:
                    var brain = lane.Speaker != null
                        ? lane.Speaker.GetComponentInParent<FaceCueBrain>()
                        : null;
                    return brain != null && !brain.CoordinatedConfigured
                        ? "not listening, coordinated mode is off"
                        : "not listening";
            }
        }

        public override bool RequiresConstantRepaint()
        {
            if (!Application.isPlaying) return false;
            var watcher = target as FaceCueDirectorWatcher;
            if (watcher == null || !FaceCueEditorDrawers.IsComponentExpanded(watcher)
                || !GetFold("InternalStatus", false)) return false;

            for (int i = 0; i < watcher.LaneCount; i++)
                if (watcher.GetLane(i).IsDriving) return true;
            return false;
        }

        bool GetFold(string sectionKey, bool defaultValue)
            => FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), defaultValue);

        void SetFold(string sectionKey, bool expanded)
            => FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", sectionKey), expanded);
    }
}
#endif
