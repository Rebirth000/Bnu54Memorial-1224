// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Globalization;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




    [CustomEditor(typeof(FaceCueDirectorAutoWatcher))]
    [CanEditMultipleObjects]
    internal class FaceCueDirectorAutoWatcherEditor : UnityEditor.Editor
    {
        const string FoldKeyPrefix = "FaceCueEditor.DirectorAutoWatcher.";

        SerializedProperty _speaker;
        SerializedProperty _verbose;

        void OnEnable()
        {
            _speaker = serializedObject.FindProperty("_speaker");
            _verbose = serializedObject.FindProperty("_verbose");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Director Auto Watcher (Experimental)",
                    "Finds every Timeline that plays this character's voice and drives the face from it");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_verbose, "Verbose", FieldTier.Expert);
                    FaceCueEditorDrawers.Field(_speaker, "Speaker Context", FieldTier.Basic);

                    FaceCueEditorDrawers.InfoBox(
                        "Directors are found by scanning the scene every " +
                        FaceCueDirectorAutoWatcher.ScanIntervalSeconds.ToString("F0", CultureInfo.InvariantCulture) + " seconds. A " +
                        "Timeline created and played between scans starts driving up to that late. " +
                        "Cutscenes that need frame-exact pickup should use a Director Watcher instead.",
                        MessageType.Info, FieldTier.Basic);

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

        void DrawControls()
        {
            bool expanded = GetFold("Controls", false);
            FaceCueEditorDrawers.Section("Controls", ref expanded, () =>
            {
                FaceCueEditorDrawers.Button("Rescan Directors", () =>
                {
                    foreach (var o in targets)
                        if (o is FaceCueDirectorAutoWatcher w) w.RefreshDirectors();
                });
            }, gateOn: FieldTier.Expert);
            SetFold("Controls", expanded);
        }

        void DrawInternalStatus()
        {
            bool expanded = GetFold("InternalStatus", false);
            FaceCueEditorDrawers.Section("Internal Status", ref expanded, () =>
            {
                var watcher = target as FaceCueDirectorAutoWatcher;
                if (watcher == null) return;

                FaceCueEditorDrawers.ReadOnlyTextRow("Watched Directors",
                    watcher.LaneCount.ToString(), FieldTier.Expert);

                for (int i = 0; i < watcher.LaneCount; i++)
                {
                    var lane = watcher.GetLane(i);
                    string director = lane.Director != null ? lane.Director.name : "<gone>";
                    FaceCueEditorDrawers.ReadOnlyTextRow(director,
                        FaceCueDirectorWatcherEditor.DescribeLane(lane), FieldTier.Expert);
                }
            }, gateOn: FieldTier.Expert);
            SetFold("InternalStatus", expanded);
        }

        public override bool RequiresConstantRepaint()
        {
            if (!UnityEngine.Application.isPlaying) return false;
            var watcher = target as FaceCueDirectorAutoWatcher;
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
