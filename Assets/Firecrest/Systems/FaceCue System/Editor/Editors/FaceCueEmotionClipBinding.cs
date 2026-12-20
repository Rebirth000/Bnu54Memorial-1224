// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEditor.Timeline;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	internal static class FaceCueEmotionClipBinding
	{













		internal static EmotionDriver ResolveDriver(TimelineClip clip)
		{
			TrackAsset track = clip.GetParentTrack();
			if (track == null) return null;

			PlayableDirector director = TimelineEditor.inspectedDirector;
			if (director == null) return null;

			var brain = director.GetGenericBinding(track) as FaceCueBrain;
			return brain != null ? brain.Emotion : null;
		}
	}
}
#endif
