// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEditor.Timeline.Actions;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	internal static class FaceCueClipShapeMenu
	{

		internal const string Path = "FaceCue/Clip Shape/";




		internal const int EmotionTimingPriority = MenuPriority.defaultPriority;
		internal const int ExpressionsPriority = MenuPriority.defaultPriority + 1;




		internal static ActionValidity ValidateClips(IEnumerable<TimelineClip> clips)
		{
			if (clips == null) return ActionValidity.NotApplicable;

			foreach (var clip in clips)
				if (clip != null && clip.asset is FaceCueEmotionClip) return ActionValidity.Valid;

			return ActionValidity.NotApplicable;
		}




		internal static ActionValidity ValidateTracks(IEnumerable<TrackAsset> tracks)
		{
			if (tracks == null) return ActionValidity.NotApplicable;

			foreach (var track in tracks)
				if (track is FaceCueEmotionTrack) return ActionValidity.Valid;

			return ActionValidity.NotApplicable;
		}



		internal static bool ToggleEmotionTiming()
		{
			FaceCueClipShapePreference.DrawEmotionTiming =
				!FaceCueClipShapePreference.DrawEmotionTiming;
			return true;
		}



		internal static bool ToggleExpressions()
		{
			FaceCueClipShapePreference.DrawExpressions =
				!FaceCueClipShapePreference.DrawExpressions;
			return true;
		}
	}





	[InitializeOnLoad]
	internal static class FaceCueClipShapeRedraw
	{
		static FaceCueClipShapeRedraw()
		{
			FaceCueClipShapePreference.Changed -= Redraw;
			FaceCueClipShapePreference.Changed += Redraw;



			Selection.selectionChanged -= OnSelectionChanged;
			Selection.selectionChanged += OnSelectionChanged;
		}

		private static void Redraw()
		{
			TimelineEditor.Refresh(RefreshReason.WindowNeedsRedraw);
			SceneView.RepaintAll();
		}

		private static void OnSelectionChanged()
		{
			FaceCueClipsOverlay.SyncAll();
		}
	}

	[MenuEntry(FaceCueClipShapeMenu.Path + "Emotions Timing", FaceCueClipShapeMenu.EmotionTimingPriority)]
	internal class FaceCueClipShapeEmotionTimingClipAction : ClipAction
	{

		public override bool Execute(IEnumerable<TimelineClip> clips)
			=> FaceCueClipShapeMenu.ToggleEmotionTiming();


		public override ActionValidity Validate(IEnumerable<TimelineClip> clips)
			=> FaceCueClipShapeMenu.ValidateClips(clips);
	}

	[MenuEntry(FaceCueClipShapeMenu.Path + "Expressions", FaceCueClipShapeMenu.ExpressionsPriority)]
	internal class FaceCueClipShapeExpressionsClipAction : ClipAction
	{

		public override bool Execute(IEnumerable<TimelineClip> clips)
			=> FaceCueClipShapeMenu.ToggleExpressions();


		public override ActionValidity Validate(IEnumerable<TimelineClip> clips)
			=> FaceCueClipShapeMenu.ValidateClips(clips);
	}

	[MenuEntry(FaceCueClipShapeMenu.Path + "Emotions Timing", FaceCueClipShapeMenu.EmotionTimingPriority)]
	internal class FaceCueClipShapeEmotionTimingTrackAction : TrackAction
	{

		public override bool Execute(IEnumerable<TrackAsset> tracks)
			=> FaceCueClipShapeMenu.ToggleEmotionTiming();


		public override ActionValidity Validate(IEnumerable<TrackAsset> tracks)
			=> FaceCueClipShapeMenu.ValidateTracks(tracks);
	}

	[MenuEntry(FaceCueClipShapeMenu.Path + "Expressions", FaceCueClipShapeMenu.ExpressionsPriority)]
	internal class FaceCueClipShapeExpressionsTrackAction : TrackAction
	{

		public override bool Execute(IEnumerable<TrackAsset> tracks)
			=> FaceCueClipShapeMenu.ToggleExpressions();


		public override ActionValidity Validate(IEnumerable<TrackAsset> tracks)
			=> FaceCueClipShapeMenu.ValidateTracks(tracks);
	}
}
#endif
