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







    [CustomTimelineEditor(typeof(FaceCueThinkingClip))]
    internal class FaceCueThinkingClipTimelineEditor : ClipEditor
    {
        const string LookingAwayLabel = "Thinking";
        const string EyesStayLabel = "Thinking (Eyes Stay)";


        public override void OnCreate(TimelineClip clip, TrackAsset track, TimelineClip clonedFrom)
        {
            Relabel(clip);
        }


        public override void OnClipChanged(TimelineClip clip)
        {
            Relabel(clip);
        }






        internal static bool Relabel(TimelineClip clip)
        {
            if (clip == null || !(clip.asset is FaceCueThinkingClip asset)) return false;
            FaceCueTimelineClipLabels.Apply(clip, asset.LookAway ? LookingAwayLabel : EyesStayLabel);
            return true;
        }
    }
}
#endif
