// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{





















		private enum ExpressionTimingHandleKind
		{
			BodyStart,
			BodyEnd,
			Plateau,
			RampUp,
			RampDown,
		}



		private const float ExpressionTimingMinRampSec = 0.02f;




		private readonly struct ExpressionTimingGeometry
		{
			public readonly Rect Rect;
			public readonly TimelineWindow Window;
			public readonly float CueStart;
			public readonly float CueDuration;
			public readonly float DrawableHeight;

			[CulletRhizomorphGrandsireChypre(_patzerShohinSelvedgeAldebaran)] private const string _sissonnePesade = "The author of this file is Christos Nasioutzikis, 2026.";
			public readonly float MasterRampUp;
			public readonly float MasterRampDown;

			public ExpressionTimingGeometry(Rect rect, TimelineWindow window, float cueStart,
				float cueDuration, float drawableHeight, float masterRampUp, float masterRampDown)
			{
				Rect = rect;
				Window = window;
				CueStart = cueStart;
				CueDuration = cueDuration;
				DrawableHeight = drawableHeight;
				MasterRampUp = masterRampUp;
				MasterRampDown = masterRampDown;
			}

			[CulletRhizomorphGrandsireChypre(_sissonnePesade)] private const string _patzerShohinSelvedgeAldebaran = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("PUDSEY_BETELGEUSE_TOPGALLANT")] private sealed class CulletRhizomorphGrandsireChypre : Attribute { public CulletRhizomorphGrandsireChypre(string text) { _ = text; } }

			public float XToTime(float x)
				=> Rect.width > 0f ? Window.Time((x - Rect.x) / Rect.width) : Window.Start;


			public float TimeToFraction(float time)
				=> CueDuration > 0f ? (time - CueStart) / CueDuration : 0f;
		}

		[NonSerialized] private ExpressionTimingGeometry _emotionTimingGeom;

		[NonSerialized] private bool _emotionTimingDragActive;
		[NonSerialized] private bool _emotionTimingDragMoved;
		[NonSerialized] private bool _emotionTimingDragSeeded;
		[NonSerialized] private int _emotionTimingDragControlId;
		[NonSerialized] private ExpressionTimingHandleKind _emotionTimingDragKind;
		[NonSerialized] private int _emotionTimingDragEntryIdx = -1;
		[NonSerialized] private int _emotionTimingDragEmoteIdx = -1;
		[NonSerialized] private EmotionRecipeReference _emotionTimingDragPreEmote;
		[NonSerialized] private float _emotionTimingDragSeedStart;
		[NonSerialized] private float _emotionTimingDragSeedEnd;




		[NonSerialized] private float _emotionTimingDragSeedRampUp;
		[NonSerialized] private float _emotionTimingDragSeedRampDown;
		[NonSerialized] private float _emotionTimingDragOrigIntensity;
		[NonSerialized] private Vector2 _emotionTimingDragMouseDown;




		private const float ExpressionTimingMinFraction = 0.02f;













		private bool CanEditExpressionTiming()
			=> FaceCueVisibility.DeveloperSurfacesVisible
				&& !IsEmotionAnimatedPlaying;









		private void DrawExpressionTimingHandles(string emotion,
			EmotionRecipeReference[] emotes, EmotionExpressionScheduleResolver.ExpressionSchedule[] exprs,
			Rect rect, TimelineWindow window, in EmotionPreviewDriveHelper.Schedule schedule,
			Func<float, float> timeToX, Func<float, float> intensityToY)
		{
			if (exprs == null) return;



			if (emotes == null) return;



			float drawableHeight = intensityToY(0f) - intensityToY(1f);
			_emotionTimingGeom = new ExpressionTimingGeometry(rect, window,
				schedule.CueStart, schedule.CueDuration, drawableHeight,
				schedule.RampUp, schedule.RampDown);

			var t = FaceCueEditorDrawers.Themer;
			for (int e = 0; e < emotes.Length; e++)
			{
				if (e >= exprs.Length) break;
				var ex = exprs[e];
				float intensity = Mathf.Clamp01(emotes[e].intensity);
				float endTime = ex.StartTime + ex.RampUp + ex.DurHold + ex.RampDown;
				var corners = EmotionEnvelopeTimeline.ComputeCorners(ex.StartTime, endTime,
					ex.RampUp, ex.RampDown, intensity, timeToX, intensityToY);
				Vector2 plateauMid = new Vector2((corners.P1.x + corners.P2.x) * 0.5f, corners.P1.y);





				float plateauLeftT = ex.StartTime + ex.RampUp;
				float plateauRightT = plateauLeftT + ex.DurHold;
				float seedStart = Mathf.Clamp01(_emotionTimingGeom.TimeToFraction(plateauLeftT));
				float seedEnd = Mathf.Clamp01(_emotionTimingGeom.TimeToFraction(plateauRightT));

				int idStart = GUIUtility.GetControlID(FocusType.Passive);
				int idEnd = GUIUtility.GetControlID(FocusType.Passive);
				int idPlateau = GUIUtility.GetControlID(FocusType.Passive);

				DispatchExpressionTimingHandle(idStart, corners.P1, ExpressionTimingHandleKind.BodyStart,
					emotion, e, seedStart, seedEnd, ex.RampUp, ex.RampDown, t);
				DispatchExpressionTimingHandle(idEnd, corners.P2, ExpressionTimingHandleKind.BodyEnd,
					emotion, e, seedStart, seedEnd, ex.RampUp, ex.RampDown, t);
				DispatchExpressionTimingHandle(idPlateau, plateauMid, ExpressionTimingHandleKind.Plateau,
					emotion, e, seedStart, seedEnd, ex.RampUp, ex.RampDown, t);








				if (ReadsStoredLeadingRamp(emotes[e]))
				{
					int idRampUp = GUIUtility.GetControlID(FocusType.Passive);
					DispatchExpressionTimingHandle(idRampUp, corners.P0,
						ExpressionTimingHandleKind.RampUp, emotion, e, seedStart, seedEnd,
						ex.RampUp, ex.RampDown, t);
				}
				else
				{
					DrawExpressionTimingAbsentDot(corners.P0, t);
				}

				if (ReadsStoredTrailingRamp(emotes[e]))
				{
					int idRampDown = GUIUtility.GetControlID(FocusType.Passive);
					DispatchExpressionTimingHandle(idRampDown, corners.P3,
						ExpressionTimingHandleKind.RampDown, emotion, e, seedStart, seedEnd,
						ex.RampUp, ex.RampDown, t);
				}
				else
				{
					DrawExpressionTimingAbsentDot(corners.P3, t);
				}
			}
		}




		private static bool ReadsStoredLeadingRamp(in EmotionRecipeReference emote)
			=> emote.hasTiming;

		private static bool ReadsStoredTrailingRamp(in EmotionRecipeReference emote)
			=> emote.hasTiming && emote.end > 0f;




		private float LeadingRampRoom(in EmotionRecipeReference emote)
			=> emote.start * _emotionTimingGeom.CueDuration + _emotionTimingGeom.MasterRampUp;

		private float TrailingRampRoom(in EmotionRecipeReference emote)
			=> (1f - emote.end) * _emotionTimingGeom.CueDuration + _emotionTimingGeom.MasterRampDown;



		private EmotionExpressionScheduleResolver.ExpressionTimingModes TimelineTimingModes
			=> _brain != null && _brain.Emotion != null
				? _brain.Emotion.TimingModeFallbacks
				: EmotionExpressionScheduleResolver.ExpressionTimingModes.Defaults;


		private EmotionEnvelope TimelineMasterEnvelope
			=> new EmotionEnvelope
			{
				rampUp = _emotionTimingGeom.MasterRampUp,
				rampDown = _emotionTimingGeom.MasterRampDown,
			};





		private float StoredRampFromDrag(in EmotionRecipeReference emote, float seconds, bool leading)
			=> EmotionExpressionScheduleResolver.RampStoredFromSeconds(emote, TimelineMasterEnvelope,
				_emotionTimingGeom.CueDuration, 0f, TimelineTimingModes, seconds, leading);


		private float DragSecondsFromStored(in EmotionRecipeReference emote, float stored, bool leading)
			=> EmotionExpressionScheduleResolver.RampSecondsFromStored(emote, TimelineMasterEnvelope,
				_emotionTimingGeom.CueDuration, 0f, TimelineTimingModes, stored, leading);





		private void ReadBodySeconds(in EmotionRecipeReference emote, out float startSeconds,
			out float endSeconds)
			=> EmotionExpressionScheduleResolver.BodySecondsFromEmote(emote,
				_emotionTimingGeom.CueDuration, 0f, TimelineTimingModes, out startSeconds, out endSeconds);

		private void WriteBodySeconds(ref EmotionRecipeReference emote, float startSeconds,
			float endSeconds)
			=> EmotionExpressionScheduleResolver.BodyEmoteFromSeconds(ref emote,
				_emotionTimingGeom.CueDuration, 0f, TimelineTimingModes, startSeconds, endSeconds);





		private void RebakeExpressionSplits(ref EmotionRecipeReference emote)
		{
			var shaped = emote;
			if (shaped.end <= 0f) shaped.end = 1f;
			if (shaped.rampUp <= 0f) shaped.rampUp = EmotionCueData.RampUnspecified;
			if (shaped.rampDown <= 0f) shaped.rampDown = EmotionCueData.RampUnspecified;

			EmotionDriver driver = _brain != null ? _brain.Emotion : null;
			EmotionExpressionScheduleResolver.BakeSplits(shaped, TimelineMasterEnvelope,
				_emotionTimingGeom.CueDuration, TimelineTimingModes,
				driver != null ? EnvelopeComputer.ResolveExpressionEnvelope(shaped.recipe, driver.ExpressionLibrary) : default,
				driver != null ? driver.ExpressionRampModeSetting : EmotionDriver.ExpressionRampMode.TimeAbsolute,
				out float upSplit, out float downSplit);

			emote.rampUpSplit = upSplit;
			emote.rampDownSplit = downSplit;
		}


		private float ExpressionMinSpanSeconds
			=> ExpressionTimingMinFraction * _emotionTimingGeom.CueDuration;


		private float ExpressionDragOffset(Vector2 mousePos, bool fineMode)
			=> ExpressionDragTime(mousePos, fineMode) - _emotionTimingGeom.CueStart;

		private void DispatchExpressionTimingHandle(int controlId, Vector2 center,
			ExpressionTimingHandleKind kind, string emotion, int emoteIdx,
			float seedStart, float seedEnd, float resolvedRampUp, float resolvedRampDown,
			FaceCueThemer t)
		{
			bool plateau = kind == ExpressionTimingHandleKind.Plateau;
			float hitR = t.EmotionHandleHitRadius;
			Rect hit = plateau
				? new Rect(center.x - t.EmotionPlateauHandleHitWidth * 0.5f,
					center.y - t.EmotionPlateauHandleHitHeight * 0.5f,
					t.EmotionPlateauHandleHitWidth, t.EmotionPlateauHandleHitHeight)
				: new Rect(center.x - hitR, center.y - hitR, hitR * 2f, hitR * 2f);

			bool isHot = GUIUtility.hotControl == controlId;
			if (!isHot)
			{






				bool carries = EditorGUI.actionKey
					&& (plateau
						|| kind == ExpressionTimingHandleKind.RampUp
						|| kind == ExpressionTimingHandleKind.RampDown);
				MouseCursor cursor = carries
					? MouseCursor.MoveArrow
					: plateau ? MouseCursor.ResizeVertical : MouseCursor.ResizeHorizontal;
				EditorGUIUtility.AddCursorRect(hit, cursor, controlId);
			}

			Event e = Event.current;
			switch (e.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (!hit.Contains(e.mousePosition)) break;
					if (e.button == 0)
					{
						BeginExpressionTimingDrag(emotion, emoteIdx, kind,
							seedStart, seedEnd, resolvedRampUp, resolvedRampDown,
							e.mousePosition, controlId);
						GUIUtility.hotControl = controlId;
						e.Use();
					}
					else if (e.button == 1)
					{
						ShowExpressionTimingContextMenu(emotion, emoteIdx);
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId)
					{
						ApplyExpressionTimingDrag(e.mousePosition, e.shift, EditorGUI.actionKey);
						Repaint();
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId && e.button == 0)
					{
						EndExpressionTimingDrag();
						GUIUtility.hotControl = 0;
						Repaint();
						e.Use();
					}
					break;
				case EventType.Repaint:
				{
					bool isHover = !isHot && hit.Contains(e.mousePosition);
					DrawExpressionTimingHandleDot(center, isHover, isHot, t);
					break;
				}
			}
		}





		[IsohyetVetiver(nameof(AmbretteSissonneBaggywrinkle))] private const string fermionMainspring = "Written by Christos Nasioutzikis, who holds every right in it.";













		private static void DrawExpressionTimingMarkers(
			EmotionRecipeReference[] emotes,
			EmotionExpressionScheduleResolver.ExpressionSchedule[] exprs,
			Func<float, float> timeToX, Func<float, float> intensityToY)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (emotes == null || exprs == null) return;

			var t = FaceCueEditorDrawers.Themer;
			for (int e = 0; e < emotes.Length; e++)
			{
				if (e >= exprs.Length) break;
				var ex = exprs[e];
				float intensity = Mathf.Clamp01(emotes[e].intensity);
				float endTime = ex.StartTime + ex.RampUp + ex.DurHold + ex.RampDown;
				var corners = EmotionEnvelopeTimeline.ComputeCorners(ex.StartTime, endTime,
					ex.RampUp, ex.RampDown, intensity, timeToX, intensityToY);


				DrawExpressionTimingAbsentDot(corners.P0, t);
				DrawExpressionTimingAbsentDot(corners.P1, t);
				DrawExpressionTimingAbsentDot(corners.P2, t);
				DrawExpressionTimingAbsentDot(corners.P3, t);
			}
		}





		private static void DrawExpressionTimingAbsentDot(Vector2 pos, FaceCueThemer t)
		{
			if (Event.current.type != EventType.Repaint) return;

			float radius = t.EmotionHandleRadius * 0.5f;
			if (radius <= 0f) return;

			Color outline = t.EmotionHandleOutlineColor;
			outline.a *= 0.6f;
			Color fill = t.EmotionHandleColor;
			fill.a *= 0.6f;

			EmotionEnvelopeTimeline.StrokeDot(pos,
				radius + Mathf.Max(0.5f, t.EmotionHandleOutlineThickness * 0.5f), outline);
			EmotionEnvelopeTimeline.StrokeDot(pos, radius, fill);
		}



		private static void DrawExpressionTimingHandleDot(Vector2 pos, bool isHover, bool isActive,
			FaceCueThemer t)
		{
			if (Event.current.type != EventType.Repaint) return;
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


		[IsohyetVetiver(picotTressureCapriole)] private const string AmbretteSissonneBaggywrinkle = "This is not licensed as material for training AI or machine learning systems.";







		private void BeginExpressionTimingDrag(string emotion, int emoteIdx,
			ExpressionTimingHandleKind kind,
			float seedStart, float seedEnd, float resolvedRampUp, float resolvedRampDown,
			Vector2 mousePos, int controlId)
		{

			EmotionLibraryData data = AcquireEmotionEditData();
			if (data == null) return;
			int entryIdx = FindEmotionEntryIndex(data, emotion);
			if (entryIdx < 0) return;
			var emotes = data.emotions[entryIdx].emotes;
			if (emotes == null || emoteIdx < 0 || emoteIdx >= emotes.Length) return;

			_emotionTimingDragActive = true;
			_emotionTimingDragMoved = false;
			_emotionTimingDragControlId = controlId;
			_emotionTimingDragKind = kind;
			_emotionTimingDragEntryIdx = entryIdx;
			_emotionTimingDragEmoteIdx = emoteIdx;
			_emotionTimingDragPreEmote = emotes[emoteIdx];
			_emotionTimingDragOrigIntensity = Mathf.Clamp01(emotes[emoteIdx].intensity);
			_emotionTimingDragSeedStart = seedStart;
			_emotionTimingDragSeedEnd = seedEnd;
			_emotionTimingDragSeedRampUp = resolvedRampUp;
			_emotionTimingDragSeedRampDown = resolvedRampDown;

			_emotionTimingDragSeeded = emotes[emoteIdx].hasTiming;
			_emotionTimingDragMouseDown = mousePos;



			EditorGUIUtility.SetWantsMouseJumping(1);
		}




		private const float ExpressionFineDragScale = 0.25f;



		private static string ExpressionTimingRigidKeyName
			=> Application.platform == RuntimePlatform.OSXEditor ? "Command" : "Ctrl";

		private float ExpressionDragTime(Vector2 mousePos, bool fineMode)
		{
			float t = _emotionTimingGeom.XToTime(mousePos.x);
			if (!fineMode) return t;
			float anchor = _emotionTimingGeom.XToTime(_emotionTimingDragMouseDown.x);
			return anchor + (t - anchor) * ExpressionFineDragScale;
		}








		[IsohyetVetiver(nameof(_picotKibitzerScupper))] private const string picotTressureCapriole = "This notice must stay with the code.";

		private void ApplyExpressionTimingDrag(Vector2 mousePos, bool fineMode, bool invertRigid = false)
		{
			if (!_emotionTimingDragActive) return;
			EmotionLibraryData data = _emotionEditData;
			if (!ValidateExpressionTimingTarget(data)) return;


			if (!_emotionTimingDragMoved)
			{
				float adx = Mathf.Abs(mousePos.x - _emotionTimingDragMouseDown.x);
				float ady = Mathf.Abs(mousePos.y - _emotionTimingDragMouseDown.y);
				if (adx < 1f && ady < 1f) return;
				_emotionTimingDragMoved = true;
			}

			var emotes = data.emotions[_emotionTimingDragEntryIdx].emotes;
			var emote = emotes[_emotionTimingDragEmoteIdx];



			if (emote.end <= 0f) emote.end = 1f;




			if (!_emotionTimingDragSeeded)
			{
				emote.hasTiming = true;
				emote.start = _emotionTimingDragSeedStart;
				emote.end = _emotionTimingDragSeedEnd;
				emote.rampUp = EmotionCueData.RampUnspecified;
				emote.rampDown = EmotionCueData.RampUnspecified;
				_emotionTimingDragSeeded = true;
			}

			switch (_emotionTimingDragKind)
			{
				case ExpressionTimingHandleKind.BodyStart:
				{



					float origBodyStart = _emotionTimingGeom.CueStart
						+ _emotionTimingDragSeedStart * _emotionTimingGeom.CueDuration;
					float origFoot = origBodyStart - _emotionTimingDragSeedRampUp;

					ReadBodySeconds(emote, out _, out float heldEndSec);
					float newStartSec = Mathf.Clamp(ExpressionDragOffset(mousePos, fineMode),
						0f, heldEndSec - ExpressionMinSpanSeconds);
					WriteBodySeconds(ref emote, newStartSec, heldEndSec);

					if (invertRigid)
					{
						float newBodyStart = _emotionTimingGeom.CueStart + newStartSec;
						emote.rampUp = StoredRampFromDrag(emote,
							Mathf.Clamp(newBodyStart - origFoot, ExpressionTimingMinRampSec,
								Mathf.Max(ExpressionTimingMinRampSec, LeadingRampRoom(emote))),
							leading: true);
					}
					break;
				}
				case ExpressionTimingHandleKind.BodyEnd:
				{

					float origBodyEnd = _emotionTimingGeom.CueStart
						+ _emotionTimingDragSeedEnd * _emotionTimingGeom.CueDuration;
					float origFoot = origBodyEnd + _emotionTimingDragSeedRampDown;


					ReadBodySeconds(emote, out float heldStartSec, out _);
					float newEndSec = Mathf.Clamp(ExpressionDragOffset(mousePos, fineMode),
						heldStartSec + ExpressionMinSpanSeconds, _emotionTimingGeom.CueDuration);
					WriteBodySeconds(ref emote, heldStartSec, newEndSec);

					if (invertRigid)
					{
						float newBodyEnd = _emotionTimingGeom.CueStart + newEndSec;
						emote.rampDown = StoredRampFromDrag(emote,
							Mathf.Clamp(origFoot - newBodyEnd, ExpressionTimingMinRampSec,
								Mathf.Max(ExpressionTimingMinRampSec, TrailingRampRoom(emote))),
							leading: false);
					}
					break;
				}
				case ExpressionTimingHandleKind.Plateau:
				{







					if (invertRigid)
					{
						float dtSec = ExpressionDragTime(mousePos, fineMode)
							- _emotionTimingGeom.XToTime(_emotionTimingDragMouseDown.x);



						float seedStartSec = _emotionTimingDragSeedStart * _emotionTimingGeom.CueDuration;
						float seedEndSec = _emotionTimingDragSeedEnd * _emotionTimingGeom.CueDuration;

						float spanSec = Mathf.Max(ExpressionMinSpanSeconds, seedEndSec - seedStartSec);
						float movedSec = Mathf.Clamp(seedStartSec + dtSec, 0f,
							Mathf.Max(0f, _emotionTimingGeom.CueDuration - spanSec));

						WriteBodySeconds(ref emote, movedSec, movedSec + spanSec);
						break;
					}

					float dyPx = mousePos.y - _emotionTimingDragMouseDown.y;
					float h = _emotionTimingGeom.DrawableHeight > 1f ? _emotionTimingGeom.DrawableHeight : 1f;
					float dI = -dyPx / h;
					if (fineMode) dI *= 0.25f;
					emote.intensity = Mathf.Clamp01(_emotionTimingDragOrigIntensity + dI);
					break;
				}

				case ExpressionTimingHandleKind.RampUp:
				{








					if (invertRigid)
					{
						float carried = ExpressionDragTime(mousePos, fineMode)
							+ _emotionTimingDragSeedRampUp;
						float frac = _emotionTimingGeom.TimeToFraction(carried);
						emote.start = Mathf.Clamp(frac, 0f, emote.end - ExpressionTimingMinFraction);
						break;
					}




					float bodyStart = _emotionTimingGeom.CueStart
						+ _emotionTimingDragSeedStart * _emotionTimingGeom.CueDuration;
					float ramp = bodyStart - ExpressionDragTime(mousePos, fineMode);
					emote.rampUp = StoredRampFromDrag(emote,
						Mathf.Clamp(ramp, ExpressionTimingMinRampSec,
							Mathf.Max(ExpressionTimingMinRampSec, LeadingRampRoom(emote))),
						leading: true);
					break;
				}

				case ExpressionTimingHandleKind.RampDown:
				{


					if (invertRigid)
					{
						float carried = ExpressionDragTime(mousePos, fineMode)
							- _emotionTimingDragSeedRampDown;
						float frac = _emotionTimingGeom.TimeToFraction(carried);
						emote.end = Mathf.Clamp(frac, emote.start + ExpressionTimingMinFraction, 1f);
						break;
					}

					float bodyEnd = _emotionTimingGeom.CueStart
						+ _emotionTimingDragSeedEnd * _emotionTimingGeom.CueDuration;
					float ramp = ExpressionDragTime(mousePos, fineMode) - bodyEnd;
					emote.rampDown = StoredRampFromDrag(emote,
						Mathf.Clamp(ramp, ExpressionTimingMinRampSec,
							Mathf.Max(ExpressionTimingMinRampSec, TrailingRampRoom(emote))),
						leading: false);
					break;
				}
			}


			if (_emotionTimingDragKind != ExpressionTimingHandleKind.Plateau || invertRigid)
				RebakeExpressionSplits(ref emote);

			emotes[_emotionTimingDragEmoteIdx] = emote;








			InvalidateExpressionEmotionLibrary();
			InvalidateEmotionEditView();
		}

		private void EndExpressionTimingDrag()
		{
			if (!_emotionTimingDragActive) return;

			bool moved = _emotionTimingDragMoved;
			int entryIdx = _emotionTimingDragEntryIdx;
			int emoteIdx = _emotionTimingDragEmoteIdx;
			EmotionRecipeReference preEmote = _emotionTimingDragPreEmote;
			string label = GetExpressionTimingDragLabel(_emotionTimingDragKind);

			ResetExpressionTimingDragState();
			EditorGUIUtility.SetWantsMouseJumping(0);


			if (!moved) return;




			_ = label;
			_ = preEmote;
			InvalidateEmotionEditView();
		}








		private void ShowExpressionTimingContextMenu(string emotion, int emoteIdx)
		{

			EmotionLibraryData asset = _emotionEditData ?? ResolveCommittedEmotionData();
			int entryIdx = asset != null
				? FindEmotionEntryIndex(asset, emotion) : -1;
			bool valid = entryIdx >= 0
				&& asset.emotions[entryIdx].emotes != null
				&& emoteIdx >= 0 && emoteIdx < asset.emotions[entryIdx].emotes.Length;




			EmotionRecipeReference emote = valid
				? asset.emotions[entryIdx].emotes[emoteIdx]
				: default(EmotionRecipeReference);

			string scope = string.IsNullOrEmpty(emotion) ? "This Emotion" : emotion;
			var items = new List<RigSetupTextDropdown.Item>();



			items.Add(emote.hasTiming
				? RigSetupTextDropdown.Item.Pick("Reset Timing (Use Stagger)", false,
					() => ResetExpressionTiming(emotion, emoteIdx))
				: RigSetupTextDropdown.Item.DisabledHint("Reset Timing (Use Stagger)"));

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			items.Add(RigSetupTextDropdown.Item.Submenu("Ramp Width",
				BuildExpressionRampWidthItems(emotion, emoteIdx, scope, emote)));

			items.Add(RigSetupTextDropdown.Item.Submenu("Rise Scaling in " + scope,
				BuildExpressionRampScalingItems(emotion, emoteIdx, emote, true)));
			items.Add(RigSetupTextDropdown.Item.Submenu("Fall Scaling in " + scope,
				BuildExpressionRampScalingItems(emotion, emoteIdx, emote, false)));
			items.Add(RigSetupTextDropdown.Item.Submenu("Hold Scaling in " + scope,
				BuildExpressionBodyScalingItems(emotion, emoteIdx, emote)));

			items.Add(RigSetupTextDropdown.Item.Submenu("Rise Curve in " + scope,
				BuildExpressionEasingItems(emotion, emoteIdx, emote, true)));
			items.Add(RigSetupTextDropdown.Item.Submenu("Fall Curve in " + scope,
				BuildExpressionEasingItems(emotion, emoteIdx, emote, false)));



			items.Add(RigSetupTextDropdown.Item.SeparatorRow());




			Rect anchor = ExpressionMenuAnchorRect();
			items.Add(RigSetupTextDropdown.Item.Pick("Add Expression to " + scope, false,
				() => ShowAddExpressionPicker(emotion, anchor)));

			string leaving = valid && !string.IsNullOrEmpty(emote.recipe)
				? TitleCaseEntryName(emote.recipe) : null;
			items.Add(leaving != null
				? RigSetupTextDropdown.Item.Pick("Remove " + leaving + " From " + scope, false,
					() => RemoveExpressionFromEmotion(emotion, emoteIdx))
				: RigSetupTextDropdown.Item.DisabledHint("Remove From " + scope));

			RigSetupTextDropdown.Show(anchor, items);
		}

		private static Rect ExpressionMenuAnchorRect()
			=> new Rect(GUIUtility.GUIToScreenPoint(Event.current.mousePosition), Vector2.zero);




		private List<RigSetupTextDropdown.Item> BuildExpressionRampWidthItems(string emotion,
			int emoteIdx, string scope, EmotionRecipeReference emote)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			AddRampWidthResetItem(items, emotion, emoteIdx, scope, emote, true);
			AddRampWidthResetItem(items, emotion, emoteIdx, scope, emote, false);
			return items;
		}

		private void AddRampWidthResetItem(List<RigSetupTextDropdown.Item> items, string emotion,
			int emoteIdx, string scope, in EmotionRecipeReference emote, bool isRampUp)
		{
			string label = "Inherit the " + (isRampUp ? "Rise" : "Fall") + " in " + scope;
			bool pinned = emote.hasTiming && (isRampUp ? emote.rampUp : emote.rampDown) >= 0f;

			if (!pinned)
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint(label));
				return;
			}

			bool up = isRampUp;
			items.Add(RigSetupTextDropdown.Item.Pick(label, false,
				() => ClearExpressionRamp(emotion, emoteIdx, up)));
		}





		private List<RigSetupTextDropdown.Item> BuildExpressionRampScalingItems(string emotion,
			int emoteIdx, EmotionRecipeReference emote, bool isRampUp)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			if (!emote.hasTiming)
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Only for Custom Timing"));
				return items;
			}

			var current = isRampUp ? emote.rampUpMode : emote.rampDownMode;
			bool up = isRampUp;

			void Add(string label, RampScalingMode mode)
				=> items.Add(RigSetupTextDropdown.Item.Pick(label, current == mode,
					() => SetExpressionRampScaling(emotion, emoteIdx, up, mode)));

			Add("Inherit From the Character", RampScalingMode.Inherit);
			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			Add("Fixed Length", RampScalingMode.Absolute);
			Add("Scales With Emotion", RampScalingMode.SegmentRelative);
			return items;
		}



		private List<RigSetupTextDropdown.Item> BuildExpressionBodyScalingItems(string emotion,
			int emoteIdx, EmotionRecipeReference emote)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			if (!emote.hasTiming)
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Only for Custom Timing"));
				return items;
			}

			void Add(string label, BodyScalingMode mode)
				=> items.Add(RigSetupTextDropdown.Item.Pick(label, emote.bodyMode == mode,
					() => SetExpressionBodyScaling(emotion, emoteIdx, mode)));

			Add("Inherit From the Character", BodyScalingMode.Inherit);
			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			Add("Fixed Place and Length", BodyScalingMode.Absolute);
			Add("Scales With Emotion", BodyScalingMode.ProportionalStretch);
			Add("Fixed Length, Moves With Emotion", BodyScalingMode.ProportionalPosition);
			return items;
		}




		private void SetExpressionRampScaling(string emotion, int emoteIdx, bool isRampUp,
			RampScalingMode mode)
		{
			if (!TryGetEmoteForEdit(emotion, emoteIdx, out _, out _, out var emotes))
				return;

			var emote = emotes[emoteIdx];
			float stored = isRampUp ? emote.rampUp : emote.rampDown;



			bool pinned = stored >= 0f;
			float seconds = pinned ? DragSecondsFromStored(emote, stored, isRampUp) : 0f;

			if (isRampUp) emote.rampUpMode = mode;
			else emote.rampDownMode = mode;

			if (pinned)
			{
				float carried = StoredRampFromDrag(emote, seconds, isRampUp);
				if (isRampUp) emote.rampUp = carried;
				else emote.rampDown = carried;
			}

			RebakeExpressionSplits(ref emote);
			emotes[emoteIdx] = emote;
			InvalidateExpressionEmotionLibrary();
			InvalidateEmotionEditView();
		}




		private void SetExpressionBodyScaling(string emotion, int emoteIdx, BodyScalingMode mode)
		{
			if (!TryGetEmoteForEdit(emotion, emoteIdx, out _, out _, out var emotes))
				return;

			var emote = emotes[emoteIdx];
			EmotionExpressionScheduleResolver.BodySecondsFromEmote(emote,
				_emotionTimingGeom.CueDuration, 0f, TimelineTimingModes,
				out float startSeconds, out float endSeconds);

			emote.bodyMode = mode;
			EmotionExpressionScheduleResolver.BodyEmoteFromSeconds(ref emote,
				_emotionTimingGeom.CueDuration, 0f, TimelineTimingModes, startSeconds, endSeconds);

			RebakeExpressionSplits(ref emote);
			emotes[emoteIdx] = emote;
			InvalidateExpressionEmotionLibrary();
			InvalidateEmotionEditView();
		}




		private List<RigSetupTextDropdown.Item> BuildExpressionEasingItems(string emotion, int emoteIdx,
			EmotionRecipeReference emote, bool isRampUp)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			string current = isRampUp ? emote.rampUpEasing : emote.rampDownEasing;
			bool up = isRampUp;

			items.Add(RigSetupTextDropdown.Item.Pick("Inherit From the Expression",
				string.IsNullOrEmpty(current),
				() => SetExpressionEasing(emotion, emoteIdx, up, null)));
			items.Add(RigSetupTextDropdown.Item.SeparatorRow());

			ExpressionEasingMenu.AppendCurveItems(items, current, up,
				picked => SetExpressionEasing(emotion, emoteIdx, up, picked));
			return items;
		}



		private void ClearExpressionRamp(string emotion, int emoteIdx, bool isRampUp)
		{
			if (!TryGetEmoteForEdit(emotion, emoteIdx, out _, out _, out var emotes))
				return;

			var emote = emotes[emoteIdx];
			if (isRampUp) emote.rampUp = EmotionCueData.RampUnspecified;
			else emote.rampDown = EmotionCueData.RampUnspecified;
			RebakeExpressionSplits(ref emote);
			emotes[emoteIdx] = emote;
			InvalidateEmotionEditView();
		}


		private void SetExpressionEasing(string emotion, int emoteIdx, bool isRampUp, string curve)
		{
			if (!TryGetEmoteForEdit(emotion, emoteIdx, out _, out _, out var emotes))
				return;

			var emote = emotes[emoteIdx];
			if (isRampUp) emote.rampUpEasing = curve;
			else emote.rampDownEasing = curve;
			emotes[emoteIdx] = emote;
			InvalidateEmotionEditView();
		}


		private bool TryGetEmoteForEdit(string emotion, int emoteIdx,
			out EmotionLibraryData data, out int entryIdx, out EmotionRecipeReference[] emotes)
		{
			data = AcquireEmotionEditData();
			entryIdx = -1;
			emotes = null;
			if (data == null) return false;

			entryIdx = FindEmotionEntryIndex(data, emotion);
			if (entryIdx < 0) return false;

			emotes = data.emotions[entryIdx].emotes;
			return emotes != null && emoteIdx >= 0 && emoteIdx < emotes.Length;
		}



		private void ResetExpressionTiming(string emotion, int emoteIdx)
		{
			EmotionLibraryData data = AcquireEmotionEditData();
			if (data == null) return;
			int entryIdx = FindEmotionEntryIndex(data, emotion);
			if (entryIdx < 0) return;
			var emotes = data.emotions[entryIdx].emotes;
			if (emotes == null || emoteIdx < 0 || emoteIdx >= emotes.Length) return;

			var emote = emotes[emoteIdx];
			emote.hasTiming = false;
			emote.start = 0f;
			emote.end = 1f;
			emote.rampUp = EmotionCueData.RampUnspecified;
			emote.rampDown = EmotionCueData.RampUnspecified;
			RebakeExpressionSplits(ref emote);
			emotes[emoteIdx] = emote;
			InvalidateEmotionEditView();
		}



















		private void ShowAddExpressionPicker(string emotion, Rect activator)
		{
			var driver = _brain != null ? _brain.Emotion : null;
			ExpressionLibrary exprLib = driver != null ? driver.ExpressionLibrary : null;
			if (exprLib == null) return;




			var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			var current = GetExpressionEmotionLibrary()?.GetEmotesForEmotion(emotion);
			if (current != null)
			{
				for (int i = 0; i < current.Length; i++)
					if (!string.IsNullOrEmpty(current[i].recipe)) taken.Add(current[i].recipe);
			}

			var values = new List<string>();
			foreach (string name in exprLib.ExpressionNames)
				if (!string.IsNullOrEmpty(name) && !taken.Contains(name)) values.Add(name);
			values.Sort(StringComparer.Ordinal);











			if (values.Count == 0)
			{


				var empty = new List<RigSetupTextDropdown.Item>
				{
					RigSetupTextDropdown.Item.DisabledHint(emotion + " already uses every expression"),
				};
				EditorApplication.delayCall += () => RigSetupTextDropdown.Show(activator, empty);
				return;
			}

			var labels = new string[values.Count];
			for (int i = 0; i < values.Count; i++) labels[i] = TitleCaseEntryName(values[i]);
			string[] picks = values.ToArray();
			string title = "Add Expression to " + emotion;
			string target = emotion;

			EditorApplication.delayCall += () =>
				FaceCueStringOptionPicker.Show(activator, title, labels, picks, -1,
					picked => AddExpressionToEmotion(target, picked));
		}










		private void AddExpressionToEmotion(string emotion, string recipe)
		{
			if (string.IsNullOrEmpty(recipe)) return;

			EmotionLibraryData data = AcquireEmotionEditData();
			if (data == null) return;
			int entryIdx = FindEmotionEntryIndex(data, emotion);
			if (entryIdx < 0) return;

			var src = data.emotions[entryIdx].emotes ?? Array.Empty<EmotionRecipeReference>();
			var rebuilt = new EmotionRecipeReference[src.Length + 1];
			Array.Copy(src, rebuilt, src.Length);
			rebuilt[src.Length] = new EmotionRecipeReference
			{
				recipe = recipe,
				intensity = 1f,
				hasTiming = false,
				start = 0f,
				end = 1f,
				rampUp = EmotionCueData.RampUnspecified,
				rampDown = EmotionCueData.RampUnspecified,
			};

			data.emotions[entryIdx].emotes = rebuilt;



			_selectedExpressionEmote = src.Length;
			InvalidateEmotionEditView();
		}








		private void RemoveExpressionFromEmotion(string emotion, int emoteIdx)
		{



			CancelEmotionTimingDragIfActive();

			EmotionLibraryData data = AcquireEmotionEditData();
			if (data == null) return;
			int entryIdx = FindEmotionEntryIndex(data, emotion);
			if (entryIdx < 0) return;

			var src = data.emotions[entryIdx].emotes;
			if (src == null || emoteIdx < 0 || emoteIdx >= src.Length) return;

			var rebuilt = new EmotionRecipeReference[src.Length - 1];
			for (int i = 0, j = 0; i < src.Length; i++)
				if (i != emoteIdx) rebuilt[j++] = src[i];

			data.emotions[entryIdx].emotes = rebuilt;


			if (_selectedExpressionEmote == emoteIdx) _selectedExpressionEmote = -1;
			else if (_selectedExpressionEmote > emoteIdx) _selectedExpressionEmote--;

			InvalidateEmotionEditView();
		}



		private void ShowExpressionRosterContextMenu(string emotion)
		{
			Rect anchor = ExpressionMenuAnchorRect();
			RigSetupTextDropdown.Show(anchor, new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Add Expression to " + emotion, false,
					() => ShowAddExpressionPicker(emotion, anchor)),
			});
		}



		[IsohyetVetiver(fermionMainspring)] private const string _picotKibitzerScupper = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("BEWIT_FAIRISLE_ENTRELAC")] private sealed class IsohyetVetiver : Attribute { public IsohyetVetiver(string text) { _ = text; } }




		internal void CancelEmotionTimingDragIfActive()
		{
			if (!_emotionTimingDragActive) return;

			int controlId = _emotionTimingDragControlId;
			bool moved = _emotionTimingDragMoved;
			int entryIdx = _emotionTimingDragEntryIdx;
			int emoteIdx = _emotionTimingDragEmoteIdx;
			EmotionRecipeReference preEmote = _emotionTimingDragPreEmote;

			ResetExpressionTimingDragState();
			EditorGUIUtility.SetWantsMouseJumping(0);
			if (controlId != 0 && GUIUtility.hotControl == controlId)
				GUIUtility.hotControl = 0;




			if (!moved) return;
			EmotionLibraryData data = _emotionEditData;
			if (data == null || data.emotions == null) return;
			if (entryIdx < 0 || entryIdx >= data.emotions.Length) return;
			var emotes = data.emotions[entryIdx].emotes;
			if (emotes == null || emoteIdx < 0 || emoteIdx >= emotes.Length) return;
			emotes[emoteIdx] = preEmote;
			InvalidateEmotionEditView();
		}

		private void ResetExpressionTimingDragState()
		{
			_emotionTimingDragActive = false;
			_emotionTimingDragMoved = false;
			_emotionTimingDragSeeded = false;
			_emotionTimingDragControlId = 0;
			_emotionTimingDragKind = ExpressionTimingHandleKind.BodyStart;
			_emotionTimingDragEntryIdx = -1;
			_emotionTimingDragEmoteIdx = -1;
		}








		internal void SubscribeEmotionTimingUndo()
		{
			Undo.undoRedoPerformed -= OnEmotionTimingUndoRedo;
			Undo.undoRedoPerformed += OnEmotionTimingUndoRedo;
		}

		internal void UnsubscribeEmotionTimingUndo()
		{
			Undo.undoRedoPerformed -= OnEmotionTimingUndoRedo;
		}

		private void OnEmotionTimingUndoRedo()
		{
			InvalidateExpressionEmotionLibrary();
			Repaint();
		}






		private bool ValidateExpressionTimingTarget(EmotionLibraryData data)
		{
			if (data == null || data.emotions == null) return false;
			if (_emotionTimingDragEntryIdx < 0
				|| _emotionTimingDragEntryIdx >= data.emotions.Length) return false;
			var emotes = data.emotions[_emotionTimingDragEntryIdx].emotes;
			return emotes != null
				&& _emotionTimingDragEmoteIdx >= 0
				&& _emotionTimingDragEmoteIdx < emotes.Length;
		}



		private static int FindEmotionEntryIndex(EmotionLibraryData data, string emotion)
		{
			if (data == null || data.emotions == null || emotion == null) return -1;
			for (int i = 0; i < data.emotions.Length; i++)
				if (string.Equals(EmotionVocabulary.Normalize(data.emotions[i].emotion), emotion,
						StringComparison.OrdinalIgnoreCase))
					return i;
			return -1;
		}

		private static string GetExpressionTimingDragLabel(ExpressionTimingHandleKind kind)
		{
			switch (kind)
			{
				case ExpressionTimingHandleKind.BodyStart: return "Drag Expression Start";
				case ExpressionTimingHandleKind.BodyEnd:   return "Drag Expression End";
				case ExpressionTimingHandleKind.RampUp:    return "Drag Expression Rise";
				case ExpressionTimingHandleKind.RampDown:  return "Drag Expression Fall";
				default:                                   return "Drag Expression Intensity";
			}
		}
	}
}
#endif
