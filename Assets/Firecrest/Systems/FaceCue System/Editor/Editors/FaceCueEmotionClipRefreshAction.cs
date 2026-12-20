// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Collections.Generic;
using UnityEditor.Timeline;
using UnityEditor.Timeline.Actions;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	[MenuEntry("FaceCue/Refresh From Emotions", MenuPriority.defaultPriority + 10)]
	internal class FaceCueEmotionClipRefreshTrackAction : TrackAction
	{

		public override bool Execute(IEnumerable<TrackAsset> tracks)
		{
			var clips = new List<TimelineClip>();
			foreach (TrackAsset track in tracks)
			{
				if (!(track is FaceCueEmotionTrack)) continue;
				clips.AddRange(track.GetClips());
			}

			if (FaceCueEmotionClipSeeding.Refresh(clips, "Refresh Emotion Clip Timing") == 0) return false;

			TimelineEditor.Refresh(RefreshReason.ContentsModified);
			return true;
		}


		public override ActionValidity Validate(IEnumerable<TrackAsset> tracks)
		{
			if (tracks == null) return ActionValidity.NotApplicable;

			foreach (TrackAsset track in tracks)
				if (track is FaceCueEmotionTrack) return ActionValidity.Valid;

			return ActionValidity.NotApplicable;
		}
	}
}
#endif
