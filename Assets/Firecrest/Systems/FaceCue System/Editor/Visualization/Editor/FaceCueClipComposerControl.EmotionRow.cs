// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{











		private const string EmotionRowId = "EMC";
		private const float EmotionRowVerticalInsetPx = 6f;

		internal enum EmotionHandleKind { Start, RampUp, Plateau, RampDown, End }





		[System.NonSerialized] private int _emotionDragCueIndex = -1;
		[System.NonSerialized] private EmotionHandleKind _emotionDragKind;
		[System.NonSerialized] private ParsedEmotionCue _emotionDragOriginal;
		[System.NonSerialized] private Vector2 _emotionDragMouseDownPos;
		[System.NonSerialized] private bool _emotionDragActive;
		[System.NonSerialized] private ParsedEmotionCue[] _emotionDragPreSnapshot;





		[System.NonSerialized] private bool _emotionDragPending;




		[IntarsiaSolera(skeinHalyardHyperonBalayage)] private const string terroirFukinagashiChypreJesses = "Do not decompile or recover source from the binaries included here.";


		[System.NonSerialized] private int[] _emotionCueHandleIds;
		[System.NonSerialized] private int[] _emotionCueOrderScratch;
		private const int IdsPerEmotionCue = 5;



		[System.NonSerialized] private System.Func<float, float> _emotionTimeToX;




		private void AllocateEmotionHandleIds()
		{
			if (_emotionsJsonAsset == null) return;

			var cues = _emotionData?.Cues;
			int n = cues?.Length ?? 0;
			if (n <= 0) return;

			int idsLen = n * IdsPerEmotionCue;
			if (_emotionCueHandleIds == null || _emotionCueHandleIds.Length < idsLen)
				_emotionCueHandleIds = new int[Mathf.Max(idsLen, 32)];
			for (int i = 0; i < n; i++)
			{
				int b = i * IdsPerEmotionCue;
				_emotionCueHandleIds[b + 0] = GUIUtility.GetControlID(FocusType.Passive);
				_emotionCueHandleIds[b + 1] = GUIUtility.GetControlID(FocusType.Passive);
				_emotionCueHandleIds[b + 2] = GUIUtility.GetControlID(FocusType.Passive);
				_emotionCueHandleIds[b + 3] = GUIUtility.GetControlID(FocusType.Passive);
				_emotionCueHandleIds[b + 4] = GUIUtility.GetControlID(FocusType.Passive);
			}
		}

		private void DrawEmotionRow()
		{
			float h = GetRowHeightSetting(EmotionRowId);
			if (!DrawRowHeader(EmotionRowId, "Emotion Cues", h,
				"The emotions authored along the clip. Each one rises in, holds, then eases back out. " +
				"Turn Lock Handles off in the Settings menu to drag its Start, Ramp Up, Ramp Down and End along the clip, and the top of the shape up or down to change its Intensity."))
				return;

			float requestedWidth = TimelineWidth + TimelineLabelWidth;
			Rect area = GUILayoutUtility.GetRect(
				requestedWidth, h,
				GUILayout.Width(requestedWidth),
				GUILayout.ExpandWidth(false));
			AllocateEmotionHandleIds();
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			Rect body = new Rect(
				area.x + TimelineLabelWidth, area.y,
				Mathf.Min(area.width - TimelineLabelWidth, TimelineWidth),
				area.height);

			DrawEmotionBaseline(body);

			if (_emotionsJsonAsset == null)
			{
				DrawEmotionRowMissingJsonAffordance(body);
				return;
			}

			bool noCues = _emotionData == null || _emotionData.Cues == null || _emotionData.Cues.Length == 0;
			if (noCues)
			{
				DrawEmotionRowMessage(body, "No emotion cues yet. Right-click to add one.");

				HandleEmotionRowEmptyAreaInput(body);
				return;
			}

			bool locked = RowSettings.EmotionLockHandles;
			int sel = _selectedEmotionCueIndex;
			int highlight = EmotionHighlightIndex;
			var cues = _emotionData.Cues;
			var t = FaceCueEditorDrawers.Themer;



			_emotionTimeToX ??= TimeToX;
			System.Func<float, float> emotionIntensityToY = iY =>
				Mathf.Lerp(body.yMax - EmotionRowVerticalInsetPx, body.y + EmotionRowVerticalInsetPx,
					Mathf.Clamp01(iY));

			float viewMinTime = XToTime(body.xMin);
			float viewMaxTime = XToTime(body.xMax);

			int n = cues.Length;
			if (_emotionCueOrderScratch == null || _emotionCueOrderScratch.Length < n)
				_emotionCueOrderScratch = new int[Mathf.Max(n, 8)];




			bool repaint = Event.current.type == EventType.Repaint;
			(_emotionLabelRects ??= new List<Rect>(8)).Clear();





			var labelLines = _emotionLabelCorners ??= new List<EmotionEnvelopeTimeline.Corners>(8);
			labelLines.Clear();
			EmotionLibrary labelLibrary = GetActiveEmotionLibrary();
			for (int i = 0; i < n; i++)
			{
				labelLines.Add(EmotionEnvelopeTimeline.ResolveCorners(cues[i], labelLibrary,
					EmotionDriverDefaultRampUp, EmotionDriverDefaultRampDown, cues[i].Start, cues[i].End,
					_emotionTimeToX, emotionIntensityToY, out _, out _));
			}

			int topIdx = repaint ? highlight : sel;
			bool hasTop = topIdx >= 0 && topIdx < n;
			int writeIdx = 0;
			if (hasTop && !repaint)
				_emotionCueOrderScratch[writeIdx++] = topIdx;
			for (int i = 0; i < n; i++)
			{
				if (hasTop && i == topIdx) continue;
				_emotionCueOrderScratch[writeIdx++] = i;
			}
			if (hasTop && repaint)
				_emotionCueOrderScratch[writeIdx++] = topIdx;




			int closestCue = -1;
			float closestDist = float.MaxValue;
			Vector2 emotionMouse = Event.current.mousePosition;

			for (int pass = 0; pass < n; pass++)
			{
				int i = _emotionCueOrderScratch[pass];
				int b = i * IdsPerEmotionCue;
				int idStart    = _emotionCueHandleIds[b + 0];
				int idRampUp   = _emotionCueHandleIds[b + 1];
				int idPlateau  = _emotionCueHandleIds[b + 2];
				int idRampDown = _emotionCueHandleIds[b + 3];
				int idEnd      = _emotionCueHandleIds[b + 4];

				ParsedEmotionCue c = cues[i];
				if (c.End < viewMinTime - 0.1f) continue;
				if (c.Start > viewMaxTime + 0.1f) continue;







				var corners = EmotionEnvelopeTimeline.ResolveCorners(c, GetActiveEmotionLibrary(),
					EmotionDriverDefaultRampUp, EmotionDriverDefaultRampDown, c.Start, c.End,
					_emotionTimeToX, emotionIntensityToY, out _, out _);
				Vector2 p0 = corners.P0;
				Vector2 p1 = corners.P1;
				Vector2 p2 = corners.P2;
				Vector2 p3 = corners.P3;
				Vector2 plateauMid = new Vector2((p1.x + p2.x) * 0.5f, p1.y);
				bool isSelected = (i == highlight);
				Color lineColor = EmotionColor(c.Emotion);




				if (Event.current.type == EventType.Repaint)
				{




					bool showRuntime = ShowsRuntimeEmotionCurve(isSelected);
					bool markAuthored = showRuntime
						&& RowSettings.EmotionRuntimeCurveMarking
						&& RowSettings.EmotionRuntimeDashTarget == RuntimeDashTarget.AuthoredCurve;

					EmotionEnvelopeTimeline.Corners runtimeCorners = default;
					if (showRuntime)
						runtimeCorners = ComputeRuntimeEmotionCorners(c, _emotionTimeToX, emotionIntensityToY);



					var authoredMark = new EmotionEnvelopeTimeline.MarkSpec(
						RowSettings.EmotionRuntimeMarkStyle,
						RowSettings.EmotionRuntimeMarkSize,
						RowSettings.EmotionRuntimeMarkSpacing,
						RowSettings.EmotionRuntimeKeepInheritedDashed,
						c.RampUp < 0f, c.RampDown < 0f);

					AuthoredDashSplit? split = markAuthored
						? new AuthoredDashSplit(runtimeCorners, RuntimeCurveColor(lineColor),
							t.EmotionLineThickness * RowSettings.EmotionRuntimeCurveThickness,
							Mathf.Max(1f, t.EmotionLineThickness), authoredMark)
						: (AuthoredDashSplit?)null;

					DrawEmotionEnvelope(corners, lineColor, isSelected, c.RampUp < 0f, c.RampDown < 0f, t,
						split);
					if (showRuntime)
						DrawRuntimeEmotionCurve(runtimeCorners, corners, lineColor, isSelected);









					bool claimRefined = true;
					int expressionLines = ShowsRuntimeExpressionCurves(isSelected)
						? DrawRuntimeExpressionCurves(c, lineColor, _emotionTimeToX,
							emotionIntensityToY, out claimRefined)
						: 0;







					if (expressionLines == 0 || !claimRefined)
						DrawEmotionHeldBack(showRuntime ? runtimeCorners : corners, lineColor);

					DrawEmotionLabel(p1, p2, p0, p3, body, c.Emotion, t, _emotionLabelCorners, i);
				}

				if (!locked)
				{



					bool shoulderOverlap = IsShoulderOverlap(c);
					DispatchAndDrawHandle(idRampUp,   p0,         EmotionHandleKind.RampUp,   i, t, shoulderOverlap);
					DispatchAndDrawHandle(idStart,    p1,         EmotionHandleKind.Start,    i, t, false);
					DispatchAndDrawPlateau(idPlateau, plateauMid, i, t, shoulderOverlap);
					DispatchAndDrawHandle(idEnd,      p2,         EmotionHandleKind.End,      i, t, false);
					DispatchAndDrawHandle(idRampDown, p3,         EmotionHandleKind.RampDown, i, t, shoulderOverlap);
				}




				float dist = EmotionEnvelopeDistance(emotionMouse, p0, p1, p2, p3);
				if (dist < closestDist)
				{
					closestDist = dist;
					closestCue = i;
				}
			}




			ResolveEmotionRowClick(body, closestCue, closestDist, t.EmotionLineSelectGrace);



			if (!_emotionDragActive && closestCue >= 0
			    && closestDist <= t.EmotionLineSelectGrace
			    && body.Contains(Event.current.mousePosition))
			{
				var c = _emotionData.Cues[closestCue];
				float hx0 = Mathf.Max(body.x, TimeToX(c.Start));
				float hx1 = Mathf.Min(body.xMax, TimeToX(c.End));
				if (hx1 > hx0)
					RequestEmotionCueTooltip(new Rect(hx0, body.y, hx1 - hx0, body.height), closestCue);
			}

			if (_emotionDragActive && Event.current.type == EventType.Repaint)
				DrawEmotionDragReadout();
		}








		private bool IsShoulderOverlap(in ParsedEmotionCue c) => false;

		private void DispatchAndDrawHandle(int controlId, Vector2 center,
			EmotionHandleKind kind, int cueIndex, FaceCueThemer t, bool shoulderOverlap)
		{
			float hitR = t.EmotionHandleHitRadius;
			Rect hit = new Rect(center.x - hitR, center.y - hitR, hitR * 2f, hitR * 2f);

			bool isHot = GUIUtility.hotControl == controlId;
			if (!isHot)
			{




				MouseCursor cursor = shoulderOverlap
					? MouseCursor.MoveArrow
					: MouseCursor.ResizeHorizontal;
				EditorGUIUtility.AddCursorRect(hit, cursor, controlId);
			}

			Event e = Event.current;
			switch (e.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (e.button == 0 && hit.Contains(e.mousePosition))
					{
						BeginEmotionDrag(cueIndex, kind, e.mousePosition);
						GUIUtility.hotControl = controlId;
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId)
					{
						ApplyEmotionDrag(e.mousePosition, e.shift, EditorGUI.actionKey);
						Repaint();
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId && e.button == 0)
					{
						EndEmotionDrag();
						GUIUtility.hotControl = 0;
						Repaint();
						e.Use();
					}
					break;
				case EventType.Repaint:
				{
					bool isHover = !isHot && hit.Contains(e.mousePosition);
					DrawHandleCircle(center, isHover, isHot, t);
					if ((isHover || isHot) && t.EmotionShowDirectionArrows)
						DrawHorizontalDirectionArrows(center, t);
					break;
				}
			}
		}

		private void DispatchAndDrawPlateau(int controlId, Vector2 plateauMid,
			int cueIndex, FaceCueThemer t, bool shoulderOverlap)
		{
			float halfW = t.EmotionPlateauHandleHitWidth * 0.5f;
			float halfH = t.EmotionPlateauHandleHitHeight * 0.5f;
			Rect hit = new Rect(plateauMid.x - halfW, plateauMid.y - halfH,
				halfW * 2f, halfH * 2f);

			bool isHot = GUIUtility.hotControl == controlId;
			if (!isHot)
			{
				MouseCursor cursor = shoulderOverlap
					? MouseCursor.MoveArrow
					: MouseCursor.ResizeVertical;
				EditorGUIUtility.AddCursorRect(hit, cursor, controlId);
			}

			Event e = Event.current;
			switch (e.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (e.button == 0 && hit.Contains(e.mousePosition))
					{
						BeginEmotionDrag(cueIndex, EmotionHandleKind.Plateau, e.mousePosition);
						GUIUtility.hotControl = controlId;
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId)
					{
						ApplyEmotionDrag(e.mousePosition, e.shift, EditorGUI.actionKey);
						Repaint();
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId && e.button == 0)
					{
						EndEmotionDrag();
						GUIUtility.hotControl = 0;
						Repaint();
						e.Use();
					}
					break;
				case EventType.Repaint:
				{
					bool isHover = !isHot && hit.Contains(e.mousePosition);
					DrawHandleCircle(plateauMid, isHover, isHot, t);
					if ((isHover || isHot) && t.EmotionShowDirectionArrows)
						DrawVerticalDirectionArrows(plateauMid, t);
					break;
				}
			}
		}







		private void ResolveEmotionRowClick(Rect body, int closestCue, float closestDist, float grace)
		{
			Event e = Event.current;
			if (e == null || e.type != EventType.MouseDown) return;
			if (!body.Contains(e.mousePosition)) return;

			if (closestCue >= 0 && closestDist <= grace)
				HandleEmotionCueClick(closestCue);
			else
				HandleEmotionRowEmptyAreaInput(body);
		}



		private void HandleEmotionCueClick(int cueIndex)
		{
			Event e = Event.current;
			if (e.button == 0)
			{
				if (e.clickCount >= 2)
				{
					OpenEmotionEditFor(cueIndex);
				}
				else
				{
					var c = _emotionData.Cues[cueIndex];
					_scrubTime = c.Start;
					if (_audioClip != null) EditorAudioUtil.SetTimeSeconds(_audioClip, _scrubTime);
					DriveRigAt(_scrubTime, 0f);
					RetargetEmotionEditFor(cueIndex);
				}
				e.Use();
				Repaint();
			}
			else if (e.button == 1)
			{

				SelectEmotionCue(cueIndex);
				ShowEmotionCueContextMenu(_emotionData.Cues[cueIndex].Center());
				e.Use();
			}
		}



		private static float EmotionEnvelopeDistance(Vector2 m, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
		{
			float d = DistancePointToSegment(m, p0, p1);
			d = Mathf.Min(d, DistancePointToSegment(m, p1, p2));
			d = Mathf.Min(d, DistancePointToSegment(m, p2, p3));
			return d;
		}

		private static float DistancePointToSegment(Vector2 p, Vector2 a, Vector2 b)
		{
			Vector2 ab = b - a;
			float len2 = ab.sqrMagnitude;
			if (len2 < 1e-6f) return Vector2.Distance(p, a);
			float tt = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
			return Vector2.Distance(p, a + tt * ab);
		}






		private void HandleEmotionRowEmptyAreaInput(Rect body)
		{
			Event e = Event.current;
			if (e == null) return;
			if (e.type != EventType.MouseDown) return;
			if (!body.Contains(e.mousePosition)) return;

			DeselectEmotionCue();

			float clickTime = XToTime(e.mousePosition.x);
			if (e.button == 1)
			{
				ShowEmotionCueContextMenu(clickTime);
				e.Use();
			}
			else if (e.button == 0 && e.clickCount >= 2)
			{
				AddEmotionCueAtAndOpen(clickTime);
				e.Use();
			}


		}












		internal void BeginEmotionDrag(int cueIndex, EmotionHandleKind kind, Vector2 mousePos)
		{
			if (!ValidateEmotionIdx(cueIndex)) return;
			_emotionDragCueIndex = cueIndex;
			_emotionDragKind = kind;
			_emotionDragOriginal = _emotionData.Cues[cueIndex];
			_emotionDragMouseDownPos = mousePos;
			_emotionDragActive = true;
			_emotionDragPreSnapshot = (ParsedEmotionCue[])_emotionData.Cues.Clone();
			_emotionDragPending = false;



			if (kind == EmotionHandleKind.RampUp)
			{
				var c = _emotionDragOriginal;
				if (IsShoulderOverlap(c))
					_emotionDragPending = true;
			}
			SelectEmotionCue(cueIndex);




			EnableEmotionDragMouseJump();
		}


		private const float EmotionFineDragScale = 0.25f;




		private float EmotionDragTime(Vector2 mousePos, bool fineMode)
		{
			float t = XToTime(mousePos.x);
			if (!fineMode) return t;
			float anchor = XToTime(_emotionDragMouseDownPos.x);
			return anchor + (t - anchor) * EmotionFineDragScale;
		}



		internal void ApplyEmotionDrag(Vector2 mousePos, bool fineMode, bool invertRigid = false)
		{
			if (!_emotionDragActive || !ValidateEmotionIdx(_emotionDragCueIndex)) return;






			if (_emotionDragPending)
			{
				float dx = mousePos.x - _emotionDragMouseDownPos.x;
				float dy = mousePos.y - _emotionDragMouseDownPos.y;
				float adx = Mathf.Abs(dx);
				float ady = Mathf.Abs(dy);
				if (adx < 1f && ady < 1f) return;
				if (ady > adx)
					_emotionDragKind = EmotionHandleKind.Plateau;
				else
					_emotionDragKind = dx > 0f
						? EmotionHandleKind.RampDown
						: EmotionHandleKind.RampUp;
				_emotionDragPending = false;
			}

			ParsedEmotionCue c = _emotionDragOriginal;
			float clipMax = EmotionTimeLimit;

			switch (_emotionDragKind)
			{
				case EmotionHandleKind.Start:
				{
					float newStart = Mathf.Clamp(EmotionDragTime(mousePos, fineMode), 0f,
						c.End - MinEmotionPlateauSec);


					float origFoot = c.Start - EffectiveEmotionRampUp(c);
					c.Start = newStart;
					if (!(RowSettings.EmotionRigidBodyStart ^ invertRigid))
						c.RampUp = Mathf.Max(MinExplicitEmotionRampSec, newStart - origFoot);
					ClampEmotionRamps(ref c);
					break;
				}
				case EmotionHandleKind.End:
				{
					float newEnd = Mathf.Clamp(EmotionDragTime(mousePos, fineMode),
						c.Start + MinEmotionPlateauSec, clipMax);
					float origFoot = c.End + ResolvedEmotionRampDown(c);
					c.End = newEnd;
					if (!(RowSettings.EmotionRigidBodyEnd ^ invertRigid))
						c.RampDown = Mathf.Max(MinExplicitEmotionRampSec, origFoot - newEnd);
					ClampEmotionRamps(ref c);
					break;
				}
				case EmotionHandleKind.RampUp:
				{



					float ru = EffectiveEmotionRampUp(c);
					if (RowSettings.EmotionRigidRampStart ^ invertRigid)
					{
						float foot = Mathf.Clamp(EmotionDragTime(mousePos, fineMode),
							0f, Mathf.Max(0f, c.End - MinEmotionPlateauSec - ru));
						c.Start = foot + ru;
					}
					else
					{
						float foot = Mathf.Clamp(EmotionDragTime(mousePos, fineMode), 0f, c.Start);
						c.RampUp = Mathf.Clamp(c.Start - foot, MinExplicitEmotionRampSec,
							Mathf.Max(MinExplicitEmotionRampSec, c.Start));
					}
					break;
				}
				case EmotionHandleKind.RampDown:
				{

					float rd = ResolvedEmotionRampDown(c);
					if (RowSettings.EmotionRigidRampEnd ^ invertRigid)
					{
						float foot = Mathf.Clamp(EmotionDragTime(mousePos, fineMode),
							c.Start + MinEmotionPlateauSec + rd, clipMax);
						c.End = foot - rd;
					}
					else
					{
						float foot = Mathf.Clamp(EmotionDragTime(mousePos, fineMode), c.End, clipMax);
						c.RampDown = Mathf.Clamp(foot - c.End, MinExplicitEmotionRampSec,
							Mathf.Max(MinExplicitEmotionRampSec, clipMax - c.End));
					}
					break;
				}
				case EmotionHandleKind.Plateau:
				{



					if (invertRigid)
					{
						float dt = EmotionDragTime(mousePos, fineMode)
						           - XToTime(_emotionDragMouseDownPos.x);
						float dur = c.End - c.Start;



						float hi = Mathf.Max(0f, clipMax - dur);
						float moved = Mathf.Clamp(c.Start + dt, 0f, hi);
						c.Start = moved;
						c.End = moved + dur;
						break;
					}



					float dyPx = mousePos.y - _emotionDragMouseDownPos.y;
					float drawableHeight = ComputeEmotionDrawableHeight();
					if (drawableHeight <= 1f) drawableHeight = 1f;
					float dIntensity = -dyPx / drawableHeight;
					if (fineMode) dIntensity *= 0.25f;
					c.Intensity = Mathf.Clamp01(_emotionDragOriginal.Intensity + dIntensity);
					break;
				}
			}

			_emotionData.Cues[_emotionDragCueIndex] = c;




			if (_isPreviewing) DriveRigAt(_scrubTime, 0f);
		}

		internal void EndEmotionDrag()
		{
			if (!_emotionDragActive) return;
			int idx = _emotionDragCueIndex;
			ParsedEmotionCue[] preSnapshot = _emotionDragPreSnapshot;
			_emotionDragActive = false;
			_emotionDragPending = false;
			_emotionDragCueIndex = -1;
			_emotionDragPreSnapshot = null;

			DisableEmotionDragMouseJump();

			if (!ValidateEmotionIdx(idx) || preSnapshot == null) return;

			ResortEmotionCuesAround(ref idx);

			RegisterEmotionDragUndo(GetEmotionDragLabel(_emotionDragKind), preSnapshot);

			if (_selectedEmotionCueIndex == idx)
				FaceCueClipComposerEmotionEditPopup.RetargetIfOpen(this, idx);

			WriteEmotionDataBack();
		}





		internal void CancelEmotionDrag()
		{
			if (!_emotionDragActive) return;

			if (_emotionDragPreSnapshot != null && _emotionData != null)
				_emotionData.ReplaceCues(_emotionDragPreSnapshot);

			_emotionDragActive = false;
			_emotionDragPending = false;
			_emotionDragCueIndex = -1;
			_emotionDragPreSnapshot = null;

			DisableEmotionDragMouseJump();
		}

		internal bool IsEmotionDragActive => _emotionDragActive;

		private static string GetEmotionDragLabel(EmotionHandleKind kind)
		{
			switch (kind)
			{
				case EmotionHandleKind.Start:    return "Drag Emotion Start";
				case EmotionHandleKind.End:      return "Drag Emotion End";
				case EmotionHandleKind.RampUp:   return "Drag Emotion Ramp Up";
				case EmotionHandleKind.RampDown: return "Drag Emotion Ramp Down";
				case EmotionHandleKind.Plateau:  return "Drag Emotion Intensity";
				default:                         return "Drag Emotion";
			}
		}





		private Vector2 TimeIntensityToPoint(Rect body, float time, float intensity)
		{
			float x = TimeToX(time);
			float topY = body.y + EmotionRowVerticalInsetPx;
			float botY = body.yMax - EmotionRowVerticalInsetPx;
			float y = Mathf.Lerp(botY, topY, Mathf.Clamp01(intensity));
			return new Vector2(x, y);
		}

		private float ComputeEmotionDrawableHeight()
		{
			float h = GetRowHeightSetting(EmotionRowId);
			return Mathf.Max(1f, h - EmotionRowVerticalInsetPx * 2f);
		}

		private static void DrawEmotionBaseline(Rect body)
		{
			if (Event.current.type != EventType.Repaint) return;
			float botY = body.yMax - EmotionRowVerticalInsetPx;
			Rect line = new Rect(body.x, botY - 0.5f, body.width, 1f);
			EditorGUI.DrawRect(line, new Color(1f, 1f, 1f, 0.06f));
		}

		private void DrawEmotionRowMessage(Rect body, string msg)
		{
			if (Event.current.type != EventType.Repaint) return;
			var style = _emotionRowMessageStyle ??= new GUIStyle(EditorStyles.miniLabel)
			{
				alignment = TextAnchor.MiddleCenter,
				normal = { textColor = new Color(0.55f, 0.55f, 0.55f) },
				wordWrap = true,
			};
			GUI.Label(body, msg, style);
		}






		private void DrawEmotionRowMissingJsonAffordance(Rect body)
		{
			const float MessageHeight = 16f;
			const float Gap = 2f;
			const float ButtonWidth = 220f;
			const float ButtonHeight = 22f;
			float stackHeight = MessageHeight + Gap + ButtonHeight;
			float startY = body.y + (body.height - stackHeight) * 0.5f;

			Rect msgRect = new Rect(body.x, startY, body.width, MessageHeight);
			DrawEmotionRowMessage(msgRect, "No emotion JSON paired with this clip.");

			Rect btnRect = new Rect(
				body.x + (body.width - ButtonWidth) * 0.5f,
				startY + MessageHeight + Gap,
				ButtonWidth, ButtonHeight);
			FaceCueEditorDrawers.Button(btnRect,
				new GUIContent("Create new emotion JSON…",
					"Choose a directory and filename. Creates an empty cues " +
					"array and assigns it as this composer's emotion JSON."),
				CreateNewEmotionJsonInteractive);
		}

		private static GUIStyle _emotionRowMessageStyle;




		private void CreateNewEmotionJsonInteractive()
		{
			string defaultName = "emotions";
			if (_phonemeJsonAsset != null)
			{
				string clipId = _phonemeJsonAsset.name;
				const string Suffix = "_phonemes";
				if (clipId.EndsWith(Suffix, StringComparison.OrdinalIgnoreCase))
					clipId = clipId.Substring(0, clipId.Length - Suffix.Length);
				defaultName = clipId + "_emotions";
			}

			string projectRelative = EditorUtility.SaveFilePanelInProject(
				"Create Emotion JSON",
				defaultName,
				"json",
				"Choose a directory and filename for the new emotion JSON.");
			if (string.IsNullOrEmpty(projectRelative)) return;








			var existing = AssetDatabase.LoadAssetAtPath<TextAsset>(projectRelative);
			if (existing != null)
				_undoReconciler?.Invalidate(existing, ComposerCueType.Emotion);

			try
			{
				File.WriteAllText(projectRelative, "{\"cues\":[]}", Encoding.UTF8);
				AssetDatabase.ImportAsset(projectRelative, ImportAssetOptions.ForceUpdate);
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Emotion Cue File Not Created.",
					"The Cue Clip Composer could not write " + FaceCueConsole.Value(projectRelative) + ", so the clip " +
					"has no emotion cue file to add emotions to. Check that the folder can be written to. The writer " +
					"reported: " + FaceCueConsole.Value(e.Message),
					null);
				return;
			}

			var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(projectRelative);
			if (asset == null)
			{
				FaceCueConsole.Error(
					"Emotion Cue File Not Imported.",
					"The Cue Clip Composer wrote " + FaceCueConsole.Value(projectRelative) + ", but Unity did not import " +
					"it as a text asset, so the clip cannot use it yet. Reimport the file, then add the emotions again.",
					null);
				return;
			}

			_emotionsJsonAsset = asset;
			LoadClipData();
			Repaint();
		}




























		private EmotionExpressionScheduleResolver.ExpressionSchedule ResolveEmotionMasterSchedule(
			in ParsedEmotionCue c)
		{
			var master = new EmotionEnvelope
			{
				rampUp = ResolvedEmotionRampUp(c),
				rampDown = ResolvedEmotionRampDown(c),
			};
			var probe = new EmotionRecipeReference { hasTiming = false, intensity = 1f };
			return ResolveExpressionSchedule(probe, master, c,
				_brain != null ? _brain.Emotion : null, null);
		}

		private EmotionEnvelopeTimeline.Corners ComputeRuntimeEmotionCorners(in ParsedEmotionCue c,
			Func<float, float> timeToX, Func<float, float> intensityToY)
		{
			var schedule = ResolveEmotionMasterSchedule(c);



			float envEnd = schedule.StartTime + schedule.RampUp + schedule.DurHold + schedule.RampDown;
			return EmotionEnvelopeTimeline.ComputeCorners(schedule.StartTime, envEnd,
				schedule.RampUp, schedule.RampDown, c.Intensity, timeToX, intensityToY);
		}




















		private float EmotionClaimSuppression(in PipelineSnapshot snap)
		{
			if (_settings == null || !_settings._constrictionClaimsRegion) return 0f;



			if (!snap.ConstrictionEnforced || snap.ConstrictionCeiling <= 0f) return 0f;

			var emotion = _brain != null ? _brain.Emotion : null;
			if (emotion == null) return 0f;

			float yield = emotion.EmotionRegionProfile.GetYield(FaceRegion.Lower);
			if (yield <= 0f) return 0f;

			float authority = Mathf.Clamp01(snap.ConstrictionEnforcementAmount * 0.01f);
			return Mathf.Clamp01(authority * _settings._constrictionClaimInner * yield);
		}



		private static float EnvelopeYAtX(in EmotionEnvelopeTimeline.Corners c, float x)
		{
			if (x <= c.P0.x) return c.P0.y;
			if (x >= c.P3.x) return c.P3.y;
			if (x < c.P1.x)
				return Mathf.Lerp(c.P0.y, c.P1.y, Mathf.InverseLerp(c.P0.x, c.P1.x, x));
			if (x <= c.P2.x)
				return Mathf.Lerp(c.P1.y, c.P2.y, Mathf.InverseLerp(c.P1.x, c.P2.x, x));
			return Mathf.Lerp(c.P2.y, c.P3.y, Mathf.InverseLerp(c.P2.x, c.P3.x, x));
		}





























		private float ExpressionLowerFaceShare(string expression)
		{
			if (string.IsNullOrEmpty(expression)) return 0f;

			RigMap map = ResolveExpressionRegionMap();
			if (map == null) return ShareUnknown;




			if (!ReferenceEquals(map, _lowerShareMap))
			{
				_lowerShareMap = map;
				_lowerShareByExpression.Clear();
			}
			if (_lowerShareByExpression.TryGetValue(expression, out float cached)) return cached;

			float total = 0f, lower = 0f;
			IReadOnlyList<ResolvedBind> binds = map.GetRecipeBinds(expression);
			for (int i = 0; i < binds.Count; i++)
			{
				ResolvedBind bind = binds[i];
				AccumulateLowerShare(bind.UnifiedTargets, ref total, ref lower);
				AccumulateLowerShare(bind.LeftTargets, ref total, ref lower);
				AccumulateLowerShare(bind.RightTargets, ref total, ref lower);
			}

			float share = total > 1e-6f ? Mathf.Clamp01(lower / total) : 0f;
			_lowerShareByExpression[expression] = share;
			return share;
		}



		private static void AccumulateLowerShare(ResolvedTarget[] targets, ref float total, ref float lower)
		{
			if (targets == null) return;
			for (int i = 0; i < targets.Length; i++)
			{
				float w = Mathf.Abs(targets[i].Weight);
				if (w <= 0f) continue;
				total += w;
				if (targets[i].Region == FaceRegion.Lower) lower += w;
			}
		}

























		[IntarsiaSolera(nameof(EscapementPesade))] private const string skeinHalyardHyperonBalayage = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		private RigMap ResolveExpressionRegionMap()
		{
			EmotionDriver drv = _brain != null ? _brain.Emotion : null;
			if (drv == null) return null;

			RigMap live = drv.ActiveBackend?.ResolvedRigMap;
			if (live != null) return live;

			ExpressionRigMapAsset asset = drv.RigExpressionMapAsset;
			if (asset == null || asset.data == null) return null;

			if (_regionMapFallback != null
			    && ReferenceEquals(_regionMapSource, asset)
			    && _regionMapVersion == asset.ContentVersion)
				return _regionMapFallback;

			GameObject root = _brain.CharacterRoot;
			if (root == null) return null;
			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			if (smrs == null || smrs.Length == 0) return null;

			_regionMapFallback = RigMap.Resolve(asset.data, smrs,
				library: drv.ExpressionLibrary, verbose: false, context: _brain, catalogue: _brain);
			_regionMapSource = asset;
			_regionMapVersion = asset.ContentVersion;
			return _regionMapFallback;
		}

		[NonSerialized] private RigMap _regionMapFallback;
		[NonSerialized] private ExpressionRigMapAsset _regionMapSource;
		[NonSerialized] private int _regionMapVersion;











		private const float ShareUnknown = -1f;

		[NonSerialized] private RigMap _lowerShareMap;

		[NonSerialized] private readonly Dictionary<string, float> _lowerShareByExpression =
			new Dictionary<string, float>(StringComparer.Ordinal);


		[IntarsiaSolera(kIsochronismFolioAcroterion)] private const string EscapementPesade = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("BASIDIUM_RIDDLING_KAON")] private sealed class IntarsiaSolera : Attribute { public IntarsiaSolera(string text) { _ = text; } }




















		private void DrawEmotionHeldBack(in EmotionEnvelopeTimeline.Corners corners, Color lineColor,
			float lowerShare = 1f, List<Vector2> spansOut = null)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (!RowSettings.EmotionShowHeldBack) return;
			if (_snapshots == null || _snapshots.Length == 0) return;
			if (lowerShare <= 0f) return;

			float opacity = Mathf.Clamp01(RowSettings.EmotionHeldBackOpacity);
			if (opacity <= 0f) return;

			var t = FaceCueEditorDrawers.Themer;
			Color held = lineColor;
			held.a *= opacity;
			var stroke = HeldBackStroke(RowSettings.EmotionHeldBackStyle);
			float thickness = Mathf.Max(0.1f,
				t.EmotionLineThickness * RowSettings.EmotionHeldBackThickness);
			float baseline = corners.P0.y;





			float minDepth = Mathf.Max(Mathf.Epsilon, RowSettings.EmotionHeldBackMinDepth);

			int first = -1;
			for (int i = 0; i <= _snapshots.Length; i++)
			{










				bool taken = i < _snapshots.Length
				             && EmotionClaimSuppression(_snapshots[i]) >= minDepth
				             && WithinEnvelope(corners, _snapshots[i].Time);

				if (taken)
				{
					if (first < 0) first = i;
					continue;
				}
				if (first < 0) continue;

				StrokeHeldBackRun(corners, baseline, first, i - 1, held, thickness, stroke, lowerShare,
					spansOut);
				first = -1;
			}
		}

		private static EmotionEnvelopeTimeline.PolylineStroke HeldBackStroke(ClaimOverlayLineStyle style)
			=> style switch
			{
				ClaimOverlayLineStyle.Dotted => EmotionEnvelopeTimeline.PolylineStroke.Dotted,
				ClaimOverlayLineStyle.Solid  => EmotionEnvelopeTimeline.PolylineStroke.Solid,
				_                            => EmotionEnvelopeTimeline.PolylineStroke.Dashed,
			};

		private bool WithinEnvelope(in EmotionEnvelopeTimeline.Corners c, float time)
		{
			float x = TimeToX(time);
			return x >= c.P0.x && x <= c.P3.x;
		}




		private void StrokeHeldBackRun(in EmotionEnvelopeTimeline.Corners corners, float baseline,
			int firstIndex, int lastIndex, Color color, float thickness,
			EmotionEnvelopeTimeline.PolylineStroke stroke, float lowerShare,
			List<Vector2> spansOut)
		{



			int reach = RowSettings.EmotionHeldBackReach;
			int from = Mathf.Clamp(firstIndex - reach, 0, _snapshots.Length - 1);
			int to = Mathf.Clamp(lastIndex + reach, 0, _snapshots.Length - 1);
			if (to <= from) return;

			_heldBackScratch.Clear();
			for (int i = from; i <= to; i++)
			{
				float sx = TimeToX(_snapshots[i].Time);
				if (sx < corners.P0.x || sx > corners.P3.x) continue;

				float keep = 1f - EmotionClaimSuppression(_snapshots[i]) * lowerShare;
				float y = EnvelopeYAtX(corners, sx);
				_heldBackScratch.Add(new Vector2(sx, baseline - (baseline - y) * keep));
			}



			float gap = stroke == EmotionEnvelopeTimeline.PolylineStroke.Dotted
				? RowSettings.EmotionHeldBackDotSpacing
				: RowSettings.EmotionHeldBackDashGap;

			EmotionEnvelopeTimeline.StrokePolyline(_heldBackScratch, _heldBackScratch.Count,
				stroke, color, thickness,
				RowSettings.EmotionHeldBackDashLength, gap);





			if (spansOut != null && _heldBackScratch.Count >= 2)
				spansOut.Add(new Vector2(_heldBackScratch[0].x,
					_heldBackScratch[_heldBackScratch.Count - 1].x));
		}

		[System.NonSerialized]
		private readonly List<Vector2> _heldBackScratch = new List<Vector2>(256);



		[System.NonSerialized]
		private readonly List<Vector2> _claimSpanScratch = new List<Vector2>(8);

		private void DrawRuntimeEmotionCurve(in EmotionEnvelopeTimeline.Corners corners,
			in EmotionEnvelopeTimeline.Corners authored, Color lineColor, bool isSelected)
		{

			var t = FaceCueEditorDrawers.Themer;
			bool dashReal = !RowSettings.EmotionRuntimeCurveMarking
				|| RowSettings.EmotionRuntimeDashTarget == RuntimeDashTarget.RealCurve;




			Color col = dashReal ? RuntimeCurveColor(lineColor) : lineColor;
			float thickness = dashReal
				? t.EmotionLineThickness * RowSettings.EmotionRuntimeCurveThickness
				: t.EmotionLineThickness;
			bool dashed = RowSettings.EmotionRuntimeCurveMarking && dashReal;
			float tolerance = Mathf.Max(1f, t.EmotionLineThickness);

			ComputeSelectionHalo(lineColor, t, out Color cornerHalo, out float cornerHaloThickness);





			if (isSelected)
			{
				if (RowSettings.EmotionRuntimeCurveOnlyDivergentParts)
				{
					EmotionEnvelopeTimeline.StrokeEnvelopeDelta(corners, authored, cornerHalo,
						cornerHaloThickness, dashed, tolerancePx: tolerance, whereDivergent: true,
						mark: RuntimeMarkSpec());
				}
				else
				{
					EmotionEnvelopeTimeline.StrokeEnvelope(corners, cornerHalo, cornerHaloThickness,
						rampUpInherited: false, rampDownInherited: false,
						EmotionEnvelopeTimeline.GhostStyle.Dashed, dashEntire: dashed,
						mark: RuntimeMarkSpec());
				}
			}

			if (RowSettings.EmotionRuntimeCurveOnlyDivergentParts)
			{


				EmotionEnvelopeTimeline.StrokeEnvelopeDelta(corners, authored, col, thickness, dashed,
					tolerancePx: tolerance, mark: RuntimeMarkSpec());
				DrawRuntimeCornerDots(corners, col, isSelected, cornerHalo, cornerHaloThickness);
				return;
			}

			EmotionEnvelopeTimeline.StrokeEnvelope(corners, col, thickness,
				rampUpInherited: false, rampDownInherited: false,
				EmotionEnvelopeTimeline.GhostStyle.Dashed, dashEntire: dashed,
				mark: RuntimeMarkSpec());
			DrawRuntimeCornerDots(corners, col, isSelected, cornerHalo, cornerHaloThickness);
		}








		private static void DrawRuntimeCornerDots(in EmotionEnvelopeTimeline.Corners c, Color color,
			bool isSelected, Color haloColor, float haloThickness)
		{
			if (Event.current.type != EventType.Repaint) return;

			float radius = FaceCueEditorDrawers.Themer.EmotionHandleRadius * 0.5f;
			if (radius <= 0f) return;

			if (isSelected)
			{
				float haloRadius = radius + Mathf.Max(0.5f, haloThickness * 0.5f);
				DrawCornerDiscs(c, haloColor, haloRadius);
			}
			DrawCornerDiscs(c, color, radius);
		}


		private static void DrawCornerDiscs(in EmotionEnvelopeTimeline.Corners c, Color color, float radius)
		{
			EmotionEnvelopeTimeline.StrokeDot(c.P0, radius, color);
			EmotionEnvelopeTimeline.StrokeDot(c.P1, radius, color);
			EmotionEnvelopeTimeline.StrokeDot(c.P2, radius, color);
			EmotionEnvelopeTimeline.StrokeDot(c.P3, radius, color);
		}



		private EmotionEnvelopeTimeline.MarkSpec RuntimeMarkSpec()
			=> new EmotionEnvelopeTimeline.MarkSpec(
				RowSettings.EmotionRuntimeMarkStyle,
				RowSettings.EmotionRuntimeMarkSize,
				RowSettings.EmotionRuntimeMarkSpacing);



		private Color RuntimeCurveColor(Color lineColor)
		{
			Color col = RowSettings.EmotionRuntimeCurveOverrideColor
				? RowSettings.EmotionRuntimeCurveColor
				: lineColor;
			col.a *= RowSettings.EmotionRuntimeCurveOpacity;
			return col;
		}



		private Color RuntimeExpressionColor(Color lineColor)
		{
			Color col = RowSettings.EmotionRuntimeExpressionOverrideColor
				? RowSettings.EmotionRuntimeExpressionColor
				: lineColor;
			col.a *= RowSettings.EmotionRuntimeExpressionOpacity;
			return col;
		}










		private bool ShowsRuntimeEmotionCurve(bool isSelected)
			=> RowSettings.EmotionDrawRuntimeCurves
			   && (isSelected || RowSettings.EmotionRuntimeCurveVisibility
				   == RuntimeOverlayVisibility.Always);

		private bool ShowsRuntimeExpressionCurves(bool isSelected)
			=> RowSettings.EmotionDrawRuntimeExpressions
			   && (isSelected || RowSettings.EmotionRuntimeExpressionVisibility
				   == RuntimeOverlayVisibility.Always);





		internal readonly struct ResolvedEmotionExpression
		{

			internal readonly string Name;


			internal readonly float Strength;

			[AcroterionArabesqueShellac(s_mainspringArgent)] private const string StipeEmboitePheon = "The author of this file is Christos Nasioutzikis, 2026.";
			internal readonly EmotionExpressionScheduleResolver.ExpressionSchedule Schedule;


			internal readonly bool SharesEmotionSchedule;

			[AcroterionArabesqueShellac(StipeEmboitePheon)] private const string s_mainspringArgent = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("DAMASK_BARYON")] private sealed class AcroterionArabesqueShellac : Attribute { public AcroterionArabesqueShellac(string text) { _ = text; } }
			internal readonly string EasingUp;


			internal readonly string EasingDown;

			internal ResolvedEmotionExpression(string name, float strength,
				in EmotionExpressionScheduleResolver.ExpressionSchedule schedule, bool sharesEmotionSchedule,
				string easingUp, string easingDown)
			{
				Name = name;
				Strength = strength;
				Schedule = schedule;
				SharesEmotionSchedule = sharesEmotionSchedule;
				EasingUp = easingUp;
				EasingDown = easingDown;
			}
		}


		internal enum EmotionExpressionAvailability
		{

			Available,

			SolidMode,

			NoLibrary,

			NoAuthoredExpressions,
		}












		private EmotionExpressionAvailability ResolveEmotionExpressions(in ParsedEmotionCue c,
			List<ResolvedEmotionExpression> into)
		{
			into.Clear();




			EmotionDriver drv = _brain != null ? _brain.Emotion : null;
			if (drv != null && drv.EmotionSourceSetting == EmotionDriver.EmotionSource.Solid)
				return EmotionExpressionAvailability.SolidMode;



			EmotionLibrary library = GetActiveEmotionLibrary();
			if (library == null) return EmotionExpressionAvailability.NoLibrary;

			EmotionRecipeReference[] emotes = library.GetEmotesForEmotion(c.Emotion);
			if (emotes == null || emotes.Length == 0)
				return EmotionExpressionAvailability.NoAuthoredExpressions;

			var master = new EmotionEnvelope
			{
				rampUp = ResolvedEmotionRampUp(c),
				rampDown = ResolvedEmotionRampDown(c),
			};



			var sharedProbe = new EmotionRecipeReference { hasTiming = false, intensity = 1f };
			var shared = ResolveExpressionSchedule(sharedProbe, master, c, drv, library);

			for (int i = 0; i < emotes.Length; i++)
			{
				var schedule = ResolveExpressionSchedule(emotes[i], master, c, drv, library);
				ResolveExpressionEasing(emotes[i], drv, out string easingUp, out string easingDown);
				into.Add(new ResolvedEmotionExpression(emotes[i].recipe,
					Mathf.Clamp01(emotes[i].intensity * c.Intensity), schedule,
					SharesSchedule(schedule, shared), easingUp, easingDown));
			}
			return EmotionExpressionAvailability.Available;
		}





		private static EmotionExpressionScheduleResolver.ExpressionSchedule ResolveExpressionSchedule(
			in EmotionRecipeReference emote, in EmotionEnvelope master, in ParsedEmotionCue c,
			EmotionDriver drv, EmotionLibrary library)
			=> EmotionExpressionScheduleResolver.Resolve(
				emote, master, c.Start, c.End - c.Start,
				drv != null ? drv.MinCueDuration : EmotionDriver.DefaultMinCueDuration,
				drv != null ? drv.SecondaryStagger : EmotionDriver.SecondaryTimingStrategy.None,
				drv != null ? drv.SecondaryStaggerFraction : 0f,
				drv != null ? drv.SecondaryEmoteDelay : 0f,
				drv != null ? drv.PrimaryIntensityThreshold : 0f,
				drv != null
					? drv.TimingModeFallbacks
					: EmotionExpressionScheduleResolver.ExpressionTimingModes.Defaults,
				drv != null && drv.StaggerRiseFromLeadIn,
				drv != null
					? EnvelopeComputer.ResolveExpressionEnvelope(emote.recipe, drv.ExpressionLibrary)
					: default,
				drv != null ? drv.ExpressionRampModeSetting : EmotionDriver.ExpressionRampMode.TimeAbsolute,
				library != null ? EmotionDriver.SplitReferenceEnvelope(c.Emotion, library) : (EmotionEnvelope?)null,
				drv != null
					? drv.SplitReferenceHold
					: Mathf.Max(EmotionExpressionScheduleResolver.ReferenceHoldSeconds, EmotionDriver.DefaultMinCueDuration));



		private static void ResolveExpressionEasing(in EmotionRecipeReference emote, EmotionDriver drv,
			out string easingUp, out string easingDown)
		{
			ExpressionLibrary lib = drv != null ? drv.ExpressionLibrary : null;
			easingUp = EnvelopeComputer.ResolveEasing(
				drv != null ? drv.RampUpEasingOverride : null, emote.rampUpEasing,
				emote.recipe, lib, drv != null ? drv.RampUpEasingFallback : null, true);
			easingDown = EnvelopeComputer.ResolveEasing(
				drv != null ? drv.RampDownEasingOverride : null, emote.rampDownEasing,
				emote.recipe, lib, drv != null ? drv.RampDownEasingFallback : null, false);
		}










		private int DrawRuntimeExpressionCurves(in ParsedEmotionCue c, Color lineColor,
			Func<float, float> timeToX, Func<float, float> intensityToY, out bool claimRefined)
		{
			claimRefined = true;

			var lines = _emotionExpressionScratch ??= new List<ResolvedEmotionExpression>(8);
			if (ResolveEmotionExpressions(c, lines) != EmotionExpressionAvailability.Available) return 0;

			Color col = RuntimeExpressionColor(lineColor);
			float thickness = FaceCueEditorDrawers.Themer.EmotionLineThickness
				* RowSettings.EmotionRuntimeExpressionThickness;

			int drawn = 0;
			for (int i = 0; i < lines.Count; i++)
			{
				if (RowSettings.EmotionRuntimeOnlyDivergent && lines[i].SharesEmotionSchedule) continue;

				var schedule = lines[i].Schedule;
				float envEnd = schedule.StartTime + schedule.RampUp + schedule.DurHold + schedule.RampDown;


				var corners = EmotionEnvelopeTimeline.WithSplits(EmotionEnvelopeTimeline.ComputeCorners(
					schedule.StartTime, envEnd, schedule.RampUp, schedule.RampDown, lines[i].Strength,
					timeToX, intensityToY), schedule);

				bool dashed = RowSettings.EmotionRuntimeExpressionDashed;




				float share = ExpressionLowerFaceShare(lines[i].Name);
				if (share < 0f)
				{


					claimRefined = false;
					share = 0f;
				}

				if (RowSettings.EmotionHeldBackKeepOriginal)
				{

					EmotionEnvelopeTimeline.StrokeEnvelope(corners, col, thickness,
						rampUpInherited: false, rampDownInherited: false,
						EmotionEnvelopeTimeline.GhostStyle.Dashed, dashEntire: dashed, mark: null,
						easingUp: lines[i].EasingUp, easingDown: lines[i].EasingDown);
					DrawEmotionHeldBack(corners, col, share);
				}
				else
				{




					_claimSpanScratch.Clear();
					DrawEmotionHeldBack(corners, col, share, _claimSpanScratch);
					EmotionEnvelopeTimeline.StrokeEnvelopeExceptSpans(corners, col, thickness,
						dashEntire: dashed, mark: null,
						easingUp: lines[i].EasingUp, easingDown: lines[i].EasingDown,
						skipSpans: _claimSpanScratch);
				}

				drawn++;
			}

			return drawn;
		}

		[NonSerialized] private List<ResolvedEmotionExpression> _emotionExpressionScratch;





		private static bool SharesSchedule(
			in EmotionExpressionScheduleResolver.ExpressionSchedule a,
			in EmotionExpressionScheduleResolver.ExpressionSchedule b)
		{
			const float eps = 1e-3f;
			return Mathf.Abs(a.StartTime - b.StartTime) < eps
				&& Mathf.Abs(a.RampUp - b.RampUp) < eps
				&& Mathf.Abs(a.DurHold - b.DurHold) < eps
				&& Mathf.Abs(a.RampDown - b.RampDown) < eps;
		}





		private readonly struct AuthoredDashSplit
		{
			public readonly EmotionEnvelopeTimeline.Corners Real;
			public readonly Color Color;
			public readonly float Thickness;
			public readonly float TolerancePx;
			public readonly EmotionEnvelopeTimeline.MarkSpec Mark;

			public AuthoredDashSplit(in EmotionEnvelopeTimeline.Corners real, Color color,
				float thickness, float tolerancePx, in EmotionEnvelopeTimeline.MarkSpec mark)
			{
				Real = real;
				Color = color;
				Thickness = thickness;
				TolerancePx = tolerancePx;
				Mark = mark;
			}
		}



		private static void ComputeSelectionHalo(Color lineColor, FaceCueThemer t,
			out Color haloColor, out float haloThickness)
		{
			if (t.EmotionSelectionMode == EmotionSelectionAccentMode.Modifier)
			{
				Color.RGBToHSV(lineColor, out float h, out float s, out float v);
				h = Mathf.Repeat(h + t.EmotionSelectionHueShift, 1f);
				v = Mathf.Clamp01(v + t.EmotionSelectionBrightnessShift);
				haloColor = Color.HSVToRGB(h, s, v);
				haloColor.a = lineColor.a;
				haloThickness = t.EmotionLineThickness
				                * Mathf.Max(1f, t.EmotionSelectionThicknessMultiplier);
				return;
			}

			haloColor = t.EmotionSelectionAccent;
			haloThickness = t.EmotionLineSelectionOutlineThickness;
		}


		private static void DrawEmotionEnvelope(in EmotionEnvelopeTimeline.Corners corners,
			Color lineColor, bool isSelected, bool rampUpInherited, bool rampDownInherited, FaceCueThemer t,
			AuthoredDashSplit? dashSplit = null)
		{
			if (isSelected)
			{
				ComputeSelectionHalo(lineColor, t, out Color haloColor, out float haloThickness);



				if (dashSplit.HasValue)
				{
					var s = dashSplit.Value;


					bool haloMarkInherited = s.Mark.HasInheritedShoulder;
					EmotionEnvelopeTimeline.StrokeEnvelopeDelta(corners, s.Real, haloColor,
						haloThickness, dashed: haloMarkInherited, tolerancePx: s.TolerancePx,
						whereDivergent: false,
						mark: haloMarkInherited
							? s.Mark.AsInheritedOnly()
							: (EmotionEnvelopeTimeline.MarkSpec?)null);



					EmotionEnvelopeTimeline.StrokeEnvelopeDelta(corners, s.Real, haloColor,
						haloThickness, dashed: true, tolerancePx: s.TolerancePx,
						whereDivergent: true, mark: s.Mark);
				}
				else
				{





					EmotionEnvelopeTimeline.StrokeEnvelope(corners, haloColor, haloThickness,
						rampUpInherited, rampDownInherited, EmotionEnvelopeTimeline.GhostStyle.Dashed);
				}
			}





			if (dashSplit.HasValue)
			{
				var s = dashSplit.Value;



				bool markInherited = s.Mark.HasInheritedShoulder;
				EmotionEnvelopeTimeline.StrokeEnvelopeDelta(corners, s.Real, lineColor,
					t.EmotionLineThickness, dashed: markInherited, tolerancePx: s.TolerancePx,
					whereDivergent: false,
					mark: markInherited ? s.Mark.AsInheritedOnly() : (EmotionEnvelopeTimeline.MarkSpec?)null);
				EmotionEnvelopeTimeline.StrokeEnvelopeDelta(corners, s.Real, s.Color, s.Thickness,
					dashed: true, tolerancePx: s.TolerancePx, whereDivergent: true, mark: s.Mark);
				return;
			}

			EmotionEnvelopeTimeline.StrokeEnvelope(corners, lineColor, t.EmotionLineThickness,
				rampUpInherited, rampDownInherited, EmotionEnvelopeTimeline.GhostStyle.Dashed);
		}









		internal static void EnableEmotionDragMouseJump()
		{
			EditorGUIUtility.SetWantsMouseJumping(1);
		}

		internal static void DisableEmotionDragMouseJump()
		{
			EditorGUIUtility.SetWantsMouseJumping(0);
		}




		private static void DrawHandleCircle(Vector2 pos,
			bool isHover, bool isActive, FaceCueThemer t)
		{
			float innerR = t.EmotionHandleRadius;
			float outerR = innerR + Mathf.Max(0f, t.EmotionHandleOutlineThickness);
			Color inner = isActive
				? t.EmotionHandleActiveColor
				: (isHover ? t.EmotionHandleHoverColor : t.EmotionHandleColor);

			Vector3 c = new Vector3(pos.x, pos.y, 0f);
			Handles.color = t.EmotionHandleOutlineColor;
			Handles.DrawSolidDisc(c, Vector3.forward, outerR);
			Handles.color = inner;
			Handles.DrawSolidDisc(c, Vector3.forward, innerR);
		}




		private static GUIStyle _emotionArrowStyle;
		private static void DrawHorizontalDirectionArrows(Vector2 pos, FaceCueThemer t)
		{
			var style = EnsureArrowStyle(t);
			float gap = t.EmotionHandleDirectionArrowOffset;
			Rect leftR = new Rect(pos.x - gap - 7f, pos.y - 7f, 14, 14);
			Rect rightR = new Rect(pos.x + gap - 7f, pos.y - 7f, 14, 14);
			FaceCueEditorDrawers.DrawArrow(leftR, ThemedPrimitives.ArrowDirection.Left, style);
			FaceCueEditorDrawers.DrawArrow(rightR, ThemedPrimitives.ArrowDirection.Right, style);
		}

		private static void DrawVerticalDirectionArrows(Vector2 pos, FaceCueThemer t)
		{
			var style = EnsureArrowStyle(t);
			float gap = t.EmotionHandleDirectionArrowOffset;
			Rect upR = new Rect(pos.x - 7f, pos.y - gap - 7f, 14, 14);
			Rect downR = new Rect(pos.x - 7f, pos.y + gap - 7f, 14, 14);
			FaceCueEditorDrawers.DrawArrow(upR, ThemedPrimitives.ArrowDirection.Up, style);
			FaceCueEditorDrawers.DrawArrow(downR, ThemedPrimitives.ArrowDirection.Down, style);
		}

		private static GUIStyle EnsureArrowStyle(FaceCueThemer t)
		{
			if (_emotionArrowStyle == null)
			{
				_emotionArrowStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 10,
					fontStyle = FontStyle.Bold,
				};
			}
			_emotionArrowStyle.normal.textColor = t.EmotionHandleDirectionArrowColor;
			return _emotionArrowStyle;
		}






		private static GUIStyle _emotionLabelStyle;
		private static GUIContent _emotionLabelContent;
		private const float EmotionLabelHeight = 14f;


		[IntarsiaSolera(nameof(terroirFukinagashiChypreJesses))] private const string kIsochronismFolioAcroterion = "This belongs inside your own product, not out on its own.";
		[NonSerialized] private List<Rect> _emotionLabelRects;


		[NonSerialized] private List<EmotionEnvelopeTimeline.Corners> _emotionLabelCorners;
		private void DrawEmotionLabel(Vector2 p1, Vector2 p2, Vector2 p0, Vector2 p3, Rect body,
			string type, FaceCueThemer t,
			List<EmotionEnvelopeTimeline.Corners> lines, int ownerIndex)
		{



			float plateauWidth = p2.x - p1.x;
			float cueWidth = p3.x - p0.x;
			float labelMin = t.EmotionLabelMinPlateauWidth;
			float labelX, labelW;
			if (plateauWidth >= labelMin)
			{
				labelX = p1.x;
				labelW = plateauWidth;
			}
			else if (cueWidth >= labelMin)
			{
				labelX = p0.x;
				labelW = cueWidth;
			}
			else
			{
				return;
			}

			var style = _emotionLabelStyle ??= new GUIStyle(EditorStyles.miniLabel)
			{
				alignment = TextAnchor.MiddleCenter,
				fontSize = 10,
				fontStyle = FontStyle.Bold,
			};
			var content = _emotionLabelContent ??= new GUIContent();
			content.text = type;



			style.alignment = TextAnchor.MiddleLeft;
			float textW = style.CalcSize(content).x + 4f;


			float handleClear = t.EmotionHandleRadius + t.EmotionHandleOutlineThickness + 3f;
			float lineY = p1.y - EmotionLabelHeight * 0.5f;
			Rect labelOnLineLeft = new Rect(p1.x + handleClear, lineY, textW, EmotionLabelHeight);
			Rect labelOnLineRight = new Rect(p2.x - handleClear - textW, lineY,
				textW, EmotionLabelHeight);



			float labelGap = t.EmotionLabelGap;
			float apexY = Mathf.Min(p1.y, p2.y);
			Rect labelAbove = new Rect(labelX, apexY - labelGap - EmotionLabelHeight,
				labelW, EmotionLabelHeight);
			Rect labelBelow = new Rect(labelX, apexY + labelGap, labelW, EmotionLabelHeight);

			Rect labelRect = EmotionEnvelopeTimeline.PlaceLabel(labelOnLineLeft, labelOnLineRight,
				labelAbove, labelBelow, body, _emotionLabelRects,
				out EmotionEnvelopeTimeline.LabelSlot slot, lines, ownerIndex);

			if (EmotionEnvelopeTimeline.IsOnLine(slot))
			{

				style.alignment = slot == EmotionEnvelopeTimeline.LabelSlot.OnLineLeft
					? TextAnchor.MiddleLeft
					: TextAnchor.MiddleRight;
				EditorGUI.DrawRect(labelRect, FaceCueEditorDrawers.GraphBackgroundCurve);
			}
			else
			{
				style.alignment = TextAnchor.MiddleCenter;
			}

			bool hover = labelRect.Contains(Event.current.mousePosition);
			style.normal.textColor = hover ? t.EmotionLabelHoverColor : t.EmotionLabelColor;
			GUI.Label(labelRect, content, style);
		}

		private static GUIStyle _emotionDragReadoutStyle;
		private void DrawEmotionDragReadout()
		{
			if (!ValidateEmotionIdx(_emotionDragCueIndex)) return;
			ParsedEmotionCue c = _emotionData.Cues[_emotionDragCueIndex];
			string text;
			switch (_emotionDragKind)
			{
				case EmotionHandleKind.Start:    text = "Start: "    + c.Start.ToString("F3", CultureInfo.InvariantCulture) + " s"; break;
				case EmotionHandleKind.End:      text = "End: "      + c.End.ToString("F3", CultureInfo.InvariantCulture) + " s"; break;
				case EmotionHandleKind.RampUp:   text = "Ramp Up: "   + EffectiveEmotionRampUp(c).ToString("F3", CultureInfo.InvariantCulture) + " s"; break;
				case EmotionHandleKind.RampDown: text = "Ramp Down: " + ResolvedEmotionRampDown(c).ToString("F3", CultureInfo.InvariantCulture) + " s"; break;
				case EmotionHandleKind.Plateau:  text = "Intensity: " + c.Intensity.ToString("F3", CultureInfo.InvariantCulture); break;
				default: text = ""; break;
			}
			if (string.IsNullOrEmpty(text)) return;

			var style = _emotionDragReadoutStyle ??= new GUIStyle(EditorStyles.miniLabel)
			{
				alignment = TextAnchor.MiddleLeft,
				fontSize = 11,
				fontStyle = FontStyle.Bold,
				padding = new RectOffset(6, 6, 2, 2),
				normal = { textColor = new Color(0.95f, 0.95f, 0.95f) },
			};
			Vector2 sz = style.CalcSize(new GUIContent(text));
			Vector2 mp = Event.current.mousePosition;
			Rect bg = new Rect(mp.x + 12f, mp.y - sz.y - 6f, sz.x + 4f, sz.y + 2f);
			EditorGUI.DrawRect(bg, new Color(0f, 0f, 0f, 0.78f));
			GUI.Label(bg, text, style);
		}
	}

	internal static class ParsedEmotionCueExtensions
	{
		public static float Center(this in ParsedEmotionCue c) => 0.5f * (c.Start + c.End);
	}
}
#endif
