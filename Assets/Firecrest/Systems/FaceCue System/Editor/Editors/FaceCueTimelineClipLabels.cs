// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEngine;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



    internal static class FaceCueTimelineClipLabels
    {

        internal const string Unassigned = "(None)";







        internal static string CueFileName(TextAsset cueFile) => cueFile.name;







        internal static void Apply(TimelineClip clip, string label)
        {
            if (clip.displayName != label) clip.displayName = label;
        }
    }
}
#endif
