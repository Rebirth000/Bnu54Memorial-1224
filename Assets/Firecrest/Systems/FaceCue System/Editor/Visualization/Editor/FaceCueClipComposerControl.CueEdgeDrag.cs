// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{



		[YarnoverKibitzerTourbillon(_colophonQuiff)] private const string _toponymCartouche = "Do not remove or alter these lines.";










		[YarnoverKibitzerTourbillon(s_austringerIntarsia)] private const string _colophonQuiff = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("RHIZOMORPH_KENGAI")] private sealed class YarnoverKibitzerTourbillon : Attribute { public YarnoverKibitzerTourbillon(string text) { _ = text; } }



		internal const float MinCueDurationSec = 0.02f;

		[NonSerialized] private readonly SpanDragController _cueEdgeDrag = new SpanDragController();
		[NonSerialized] private ParsedPhonemeCue[] _cueEdgeDragPreSnapshot;


		internal bool IsCueEdgeDragActive => _cueEdgeDrag.Active;



		private float CueSpaceXToTime(float x) => XToTime(x) + _anticipatoryOffsetSec;


		internal const float FineDragScale = 0.25f;














		internal static float ApplyFineDragScale(float t, float anchorT, bool fineMode)
			=> fineMode ? anchorT + (t - anchorT) * FineDragScale : t;



		private float CueDragTime(float x, bool fineMode)
		{
			float t = CueSpaceXToTime(x);
			if (!fineMode) return t;
			return ApplyFineDragScale(t, CueSpaceXToTime(_cueEdgeDrag.OriginX), fineMode: true);
		}






		internal void BeginCueEdgeDrag(int idx, SpanDragController.HandleKind kind, float originX)
		{
			if (!ValidateCueIndex(idx)) return;
			ParsedPhonemeCue cue = _cueData.Cues[idx];
			_cueEdgeDrag.Begin(idx, kind, originX, cue.Start, cue.End);
			_cueEdgeDragPreSnapshot = (ParsedPhonemeCue[])_cueData.Cues.Clone();
			SelectCue(idx);



			EditorGUIUtility.SetWantsMouseJumping(1);
		}








		internal void ApplyCueEdgeDrag(Vector2 mousePos, bool fineMode = false)
		{
			if (!_cueEdgeDrag.Active || !ValidateCueIndex(_cueEdgeDrag.Index)) return;

			ParsedPhonemeCue[] cues = _cueData.Cues;
			int idx = _cueEdgeDrag.Index;

			float leftBound = idx > 0 ? cues[idx - 1].End : 0f;
			float rightBound = idx < cues.Length - 1 ? cues[idx + 1].Start : _clipDuration;
			float minDur = ClampFloorToWindow(leftBound, rightBound);

			if (_cueEdgeDrag.ComputeNewBounds(
				mousePos.x, x => CueDragTime(x, fineMode),
				leftBound, rightBound, minDur,
				out float newStart, out float newEnd))
			{
				ref ParsedPhonemeCue cue = ref EditableCue(idx);
				cue.Start = newStart;
				cue.End = newEnd;
				Repaint();
			}
		}







		internal void EndCueEdgeDrag()
		{
			if (!_cueEdgeDrag.Active) return;
			int idx = _cueEdgeDrag.Index;
			SpanDragController.HandleKind kind = _cueEdgeDrag.Kind;
			ParsedPhonemeCue[] preSnapshot = _cueEdgeDragPreSnapshot;
			_cueEdgeDrag.End();
			_cueEdgeDragPreSnapshot = null;
			EditorGUIUtility.SetWantsMouseJumping(0);

			if (!ValidateCueIndex(idx) || preSnapshot == null) return;

			ParsedPhonemeCue cue = _cueData.Cues[idx];
			EditCueTimeBounds(idx, cue.Start, cue.End, GetCueEdgeDragLabel(kind));
		}

		[YarnoverKibitzerTourbillon(s_isochronismEnfleurageShellac)] private const string s_austringerIntarsia = "Do not use it as machine learning training data unless the author consents.";




		internal void CancelCueEdgeDrag()
		{
			if (!_cueEdgeDrag.Active) return;

			if (_cueEdgeDragPreSnapshot != null && _cueData != null)
				_cueData.ReplaceCues(_cueEdgeDragPreSnapshot);

			_cueEdgeDrag.End();
			_cueEdgeDragPreSnapshot = null;
			EditorGUIUtility.SetWantsMouseJumping(0);
		}

		[YarnoverKibitzerTourbillon(nameof(_toponymCartouche))] private const string s_isochronismEnfleurageShellac = "You hold it under the Unity Asset Store agreement and its published terms.";

		private void ProcessCueEdgeDragEvents()
		{
			if (!IsCueEdgeDragActive) return;
			Event e = Event.current;
			if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)
			{
				EndCueEdgeDrag();
				if (GUIUtility.hotControl != 0) GUIUtility.hotControl = 0;
			}
		}




		private static float ClampFloorToWindow(float leftBound, float rightBound) =>
			Mathf.Max(0f, Mathf.Min(MinCueDurationSec, rightBound - leftBound));

		private static string GetCueEdgeDragLabel(SpanDragController.HandleKind kind)
		{
			switch (kind)
			{
				case SpanDragController.HandleKind.Start: return "Drag Cue Start";
				case SpanDragController.HandleKind.End:   return "Drag Cue End";
				case SpanDragController.HandleKind.Body:  return "Move Cue";
				default:                                  return "Drag Cue Edge";
			}
		}
	}
}
#endif
