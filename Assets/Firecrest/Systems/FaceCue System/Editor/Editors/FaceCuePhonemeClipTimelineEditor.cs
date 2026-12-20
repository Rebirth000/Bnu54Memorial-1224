// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEditor.Timeline;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{










    [CustomTimelineEditor(typeof(FaceCuePhonemeClip))]
    internal class FaceCuePhonemeClipTimelineEditor : ClipEditor
    {

        public override void OnCreate(TimelineClip clip, TrackAsset track, TimelineClip clonedFrom)
        {
            ApplyLabel(clip);
        }


        public override void OnClipChanged(TimelineClip clip)
        {
            ApplyLabel(clip);
        }

        static void ApplyLabel(TimelineClip clip)
        {
            if (clip == null || !(clip.asset is FaceCuePhonemeClip asset)) return;
            FaceCueTimelineClipLabels.Apply(clip, BuildLabel(asset));
        }









        internal static string BuildLabel(FaceCuePhonemeClip asset)
        {
            if (asset.CueJson != null)
                return "Phoneme Cues: " + FaceCueTimelineClipLabels.CueFileName(asset.CueJson);

            string clipId = asset.RegistryClipId?.Trim();
            if (!string.IsNullOrEmpty(clipId))
                return "Phoneme Cues: " + clipId + " (Registry)";

            return "Phoneme Cues: " + FaceCueTimelineClipLabels.Unassigned;
        }
    }
}
#endif
