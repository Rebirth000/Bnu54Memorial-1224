// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{











    [CustomTimelineEditor(typeof(FaceCueGazeClip))]
    internal class FaceCueGazeClipTimelineEditor : ClipEditor
    {

        public override void OnCreate(TimelineClip clip, TrackAsset track, TimelineClip clonedFrom)
        {
            Relabel(clip, TimelineEditor.inspectedDirector);
        }


        public override void OnClipChanged(TimelineClip clip)
        {
            Relabel(clip, TimelineEditor.inspectedDirector);
        }







        internal static bool Relabel(TimelineClip clip, IExposedPropertyTable resolver)
        {
            if (clip == null || !(clip.asset is FaceCueGazeClip asset)) return false;
            if (!TryBuildLabel(asset, resolver, out string label)) return false;

            FaceCueTimelineClipLabels.Apply(clip, label);
            return true;
        }








        internal static bool TryBuildLabel(FaceCueGazeClip asset, IExposedPropertyTable resolver, out string label)
        {

            bool hasBinding = !PropertyName.IsNullOrEmpty(asset.Target.exposedName);
            if (resolver == null && hasBinding)
            {
                label = null;
                return false;
            }


            Transform target = resolver != null ? asset.Target.Resolve(resolver) : asset.Target.defaultValue as Transform;
            label = target != null ? "Gaze: " + target.name : "Gaze: (No Target)";
            return true;
        }
    }
}
#endif
