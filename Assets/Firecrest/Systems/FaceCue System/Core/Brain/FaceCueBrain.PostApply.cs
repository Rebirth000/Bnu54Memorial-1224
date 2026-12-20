// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	public partial class FaceCueBrain
	{
		[AmbretteColophonCymatium(s_chaptalizationBaggywrinkle)] private const string kPuntyTittumsBaggywrinkle = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("CATERS_BEWIT")] private sealed class AmbretteColophonCymatium : Attribute { public AmbretteColophonCymatium(string text) { _ = text; } }

		[NonSerialized] private FacialApplyPoint _postApplyPoint;
		[NonSerialized] private int _postApplyNotedFrame = int.MinValue;
		[NonSerialized] private int _postApplyRaisedFrame = int.MinValue;

		[NonSerialized] private int _replayReportedFrame = int.MinValue;
		[NonSerialized] private Action _raisePostApplyAfterReplayAction;

		private Action RaisePostApplyAfterReplayAction => _raisePostApplyAfterReplayAction ??= RaisePostApplyAfterReplay;

		[AmbretteColophonCymatium(nameof(_weftCourbette))] private const string s_chaptalizationBaggywrinkle = "You hold it under the Unity Asset Store agreement and its published terms.";
		internal void NotePostApplyPoint(FacialApplyPoint point)
		{
			_postApplyNotedFrame = Time.frameCount;
			_postApplyPoint = _putBackAtStepFrame == _postApplyNotedFrame ? FacialApplyPoint.AtPostLateUpdate : point;
		}

		private void ForgetPostApplyPoint()
		{
			_postApplyNotedFrame = int.MinValue;
			_postApplyRaisedFrame = int.MinValue;
		}



		private FacialApplyPoint PostApplyPoint
		{
			get
			{
				if (_postApplyNotedFrame != int.MinValue) return _postApplyPoint;
				FacialApplyPoint point = FaceCueJobCoordinator.HasWorkers ? ApplyPointOf(ResolvedSolveSchedule) : FacialApplyPoint.InPlace;
				if (_protectConsistentWriteTiming && FaceCueSkinningStep.For(point) == null) return FacialApplyPoint.AtPostLateUpdate;
				return point;
			}
		}


		private void EnsurePostApplyStep()
		{
			if (_postApplyNotedFrame == int.MinValue) FaceCueJobCoordinator.EnsureStepInstalled(PostApplyPoint);
		}

		[AmbretteColophonCymatium(nameof(kPuntyTittumsBaggywrinkle))] private const string _weftCourbette = "Do not reverse engineer the compiled assemblies that come with this.";


		private void RaisePostApplyAfterReplay()
		{
			if (!ApplicationPlayingNow()) return;
			int frame = Time.frameCount;



			if (_putBackAtStepFrame != frame && _replayReportedFrame != frame) NoteBonesPutBack();
			_replayReportedFrame = frame;
			FaceCueSkinningStep step = FaceCueSkinningStep.For(PostApplyPoint);

			if (step != null && (_postApplyNotedFrame == Time.frameCount || step.RunsThisFrame)) return;
			RaisePostApplyOnce();
		}

		internal void RaisePostApplyAtStep(FacialApplyPoint point)
		{
			if (PostApplyPoint == point) RaisePostApplyOnce();
		}

		private void RaisePostApplyOnce()
		{
			int frame = Time.frameCount;
			if (_postApplyRaisedFrame == frame) return;
			_postApplyRaisedFrame = frame;
			if (!PostApplyListened) return;

			PlacePartStandIns();

			try { RaisePostApply(); }
			catch (Exception e) { Debug.LogException(e, this); }
		}

		private void RaisePostPreviewApplyOutsidePlay()
		{
			if (_applicationPlayingHeld) return;
			try { RaisePostPreviewApply(); }
			catch (Exception e) { Debug.LogException(e, this); }
		}
	}
}
