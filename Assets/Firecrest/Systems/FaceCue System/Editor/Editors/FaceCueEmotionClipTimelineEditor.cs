// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Globalization;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{











	[CustomTimelineEditor(typeof(FaceCueEmotionClip))]
	internal class FaceCueEmotionClipTimelineEditor : ClipEditor
	{
		private const string NoEmotion = "(No emotion)";
		private const string NoCueFile = "(No cue file)";

		internal const string StandInTooltip =
			"No character is bound to this track, so the shape is drawn from the standard library.";


		public override ClipDrawOptions GetClipOptions(TimelineClip clip)
		{
			ClipDrawOptions options = base.GetClipOptions(clip);


			options.displayClipName = false;

			if (!(clip.asset is FaceCueEmotionClip asset)) return options;

			if (asset.Mode == FaceCueEmotionClip.SourceMode.CueFile)
			{
				FaceCueEmotionClipShapeDrawer.GetCueFileText(clip, asset, out string tooltip, out string error);
				options.tooltip = tooltip;
				if (!string.IsNullOrEmpty(error)) options.errorText = error;
			}
			else if (FaceCueEmotionClipBinding.ResolveDriver(clip) == null)
			{
				options.tooltip = StandInTooltip;
			}

			return options;
		}


		public override void DrawBackground(TimelineClip clip, ClipBackgroundRegion region)
		{
			if (clip.asset is FaceCueEmotionClip asset)
				FaceCueEmotionClipShapeDrawer.Draw(clip, asset, region);
		}


		public override void OnCreate(TimelineClip clip, TrackAsset track, TimelineClip clonedFrom)
		{
			if (clip?.asset is FaceCueEmotionClip asset)
				FaceCueTimelineClipLabels.Apply(clip, BuildLabel(asset,
					FaceCueEmotionClipShape.ResolveLibrary(FaceCueEmotionClipBinding.ResolveDriver(clip))));
		}









		public override void OnClipChanged(TimelineClip clip)
		{
			if (clip?.asset is FaceCueEmotionClip asset
				&& asset.Mode == FaceCueEmotionClip.SourceMode.Emotion)
			{
				FaceCueEmotionClipSeeding.NoticeChange(clip, asset);
			}
		}




















		internal static string BuildLabel(FaceCueEmotionClip asset, EmotionLibrary library = null)
		{
			if (asset.Mode == FaceCueEmotionClip.SourceMode.CueFile)
			{
				return asset.EmotionJson == null
					? NoCueFile
					: FaceCueTimelineClipLabels.CueFileName(asset.EmotionJson);
			}

			string emotion = asset.ResolveEmotionName();
			if (emotion == null) return NoEmotion;
			if (library != null && library.TryResolveName(emotion, out string main)) emotion = main;

			string intensity = Mathf.Clamp01(asset.Intensity).ToString("0.##", CultureInfo.InvariantCulture);
			return emotion + " [" + intensity + "]";
		}
	}
}
#endif
