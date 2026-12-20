// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine.Playables;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



    [CustomEditor(typeof(FaceCuePhonemeTrack))]
    [CanEditMultipleObjects]
    internal class FaceCuePhonemeTrackEditor : UnityEditor.Editor
    {
        const string CharacterKeepsTimelineNote =
            "This character's Timeline Lines Follow is set to Timeline, so its lines keep the Timeline's time " +
            "whichever way this is set.";

        SerializedProperty _followSound;

        void OnEnable()
        {
            _followSound = serializedObject.FindProperty("_followSound");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Phoneme Cues Track",
                    "Baked mouth cues for the character bound to this track");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_followSound, "Follow the Sound", FieldTier.Basic);
                    if (CharacterKeepsTimelineTime())
                        FaceCueEditorDrawers.InfoBox(CharacterKeepsTimelineNote, MessageType.Info, FieldTier.Basic);
                });
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }
            serializedObject.ApplyModifiedProperties();
        }


        bool CharacterKeepsTimelineTime()
        {
            PlayableDirector director = TimelineEditor.inspectedDirector;
            if (director == null) return false;

            var brain = director.GetGenericBinding(target) as FaceCueBrain;
            return brain != null && brain.TimelineSoundFollowSetting == TimelineSoundFollow.Timeline;
        }
    }
}
#endif
