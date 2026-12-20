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















		private const float EmotionTimelineInsetPx = 6f;




		private const float EmotionTimelineMinWidthPx = 460f;


		private const float EmotionTimelineScrollbarAllowancePx = 16f;



		private const float EmotionTimelineMinViewportPx = 160f;

		[NonSerialized] private Vector2 _expressionTimelineScroll;


		private static readonly Color EmotionTimelineBaseline = new Color(1f, 1f, 1f, 0.06f);


		private static readonly Color EmotionTimelinePlayhead = new Color(1f, 0.85f, 0.15f, 0.85f);







		private readonly struct TimelineWindow
		{
			public readonly float Start;
			public readonly float Span;

			public TimelineWindow(float start, float end)
			{
				Start = start;
				Span = Mathf.Max(end - start, 1e-3f);
			}

			[BasidiumBaryon(kLuftGargouilladeOctavo)] private const string cartoucheArabesqueGaffer = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("ARABESQUE_SKEIN_YAMADORI")] private sealed class BasidiumBaryon : Attribute { public BasidiumBaryon(string text) { _ = text; } }
			public float Normalized(float time) => Mathf.Clamp01((time - Start) / Span);

			[BasidiumBaryon(cartoucheArabesqueGaffer)] private const string kLuftGargouilladeOctavo = "Written by Christos Nasioutzikis, who holds every right in it.";
			public float Time(float normalized) => Start + normalized * Span;
		}



		private const float MasterEnvelopeGuideAlpha = 0.35f;











		private void DrawExpressionEmotionTimeline(string emotion, Color swatch, float availableRight)
		{
			var emotes = GetExpressionEmotionLibrary()?.GetEmotesForEmotion(emotion);

			int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
			using (new EditorGUILayout.HorizontalScope())
			{
				if (hPad > 0) GUILayout.Space(hPad);
				using (new EditorGUILayout.VerticalScope())
				{



					if (emotes == null || emotes.Length == 0)
					{
						EditorGUILayout.LabelField(
							"No expressions make up " + emotion + " on this rig.",
							EnsureChannelExplainerStyle());
					}
					else
					{








						float viewportWidth = Mathf.Max(EmotionTimelineMinViewportPx,
							availableRight - hPad * 2f);
						float contentWidth = Mathf.Max(EmotionTimelineMinWidthPx, viewportWidth);
						bool scrolls = contentWidth > viewportWidth + 0.5f;

						_expressionTimelineScroll = EditorGUILayout.BeginScrollView(
							_expressionTimelineScroll,
							alwaysShowHorizontal: false, alwaysShowVertical: false,
							GUI.skin.horizontalScrollbar, GUIStyle.none, GUIStyle.none,
							GUILayout.Width(viewportWidth),
							GUILayout.Height(FaceCueEditorDrawers.Themer.EmotionTimelineHeight
								+ (scrolls ? EmotionTimelineScrollbarAllowancePx : 0f)));
						DrawEmotionTimelineCurves(emotion, swatch, emotes,
							scrolls ? contentWidth : viewportWidth);
						EditorGUILayout.EndScrollView();



						if (CanEditExpressionTiming())
							EditorGUILayout.HelpBox(
								"Editing on. Drag an expression's hold to place it in " + emotion +
								", its top edge to set strength. Hold Shift for finer control, or "
								+ ExpressionTimingRigidKeyName
								+ " to stretch a fade instead of carrying it along.\n\n"
								+ "Double-click an empty part of the row to add an expression, or right-click "
								+ "one to remove it.\n\n"
								+ "This changes the shared emotion library, so it shifts " + emotion
								+ " for every character and clip that uses it, not just this rig.",
								MessageType.Warning);
					}

					GUILayout.Space(6f);




					if (RigDriveMode == RigSetupRigDriveMode.Off)
						EditorGUILayout.HelpBox(
							"Rig drive is Off. Set it to Drive to play the emotion on the face.",
							MessageType.Info);
				}
				if (hPad > 0) GUILayout.Space(hPad);
			}
		}







		private static void DrawEmotionTimelinePanel(Rect panel)
		{
			var themer = FaceCueEditorDrawers.Themer;
			int radius = Mathf.Max(0, Mathf.RoundToInt(themer.EmotionTimelineCornerRadius));

			FaceCueRoundedRect.DrawRoundedRect(panel, themer.EmotionTimelineBackgroundColor, radius);

			float thickness = themer.EmotionTimelineOutlineThickness;
			Color outline = themer.EmotionTimelineOutlineColor;
			if (thickness > 0f && outline.a > 0f)
				FaceCueClusterCard.DrawRoundedRectOutline(panel, outline, thickness,
					new Vector4(radius, radius, radius, radius));
		}




		private void DrawEmotionTimelineCurves(string emotion, Color swatch,
			EmotionRecipeReference[] emotes, float contentWidth)
		{
#pragma warning disable CS0162
			var driver = _brain.Emotion;
			var library = GetExpressionEmotionLibrary();


			var schedule = EmotionPreviewDriveHelper.ComputeSchedule(driver, emotion, library,
				EmotionPreviewTiming);



			Rect panel = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.Width(contentWidth),
				GUILayout.Height(FaceCueEditorDrawers.Themer.EmotionTimelineHeight));
			bool repaint = Event.current.type == EventType.Repaint;
			if (repaint)
				DrawEmotionTimelinePanel(panel);





			float pad = Mathf.Max(0f, FaceCueEditorDrawers.Themer.EmotionTimelineContentPadding);
			Rect rect = new Rect(panel.x + pad, panel.y + pad,
				Mathf.Max(1f, panel.width - pad * 2f), Mathf.Max(1f, panel.height - pad * 2f));



			var window = new TimelineWindow(schedule.ContentStart, schedule.ContentEnd);
			float topY = rect.y + EmotionTimelineInsetPx;
			float botY = rect.yMax - EmotionTimelineInsetPx;




			EmotionEnvelopeTimeline.ReserveExcursionRoom(ref botY, ref topY,
				AnyExpressionOvershoots(emotes, driver));

			Func<float, float> timeToX = t => rect.x + window.Normalized(t) * rect.width;
			Func<float, float> intensityToY = i => Mathf.Lerp(botY, topY, Mathf.Clamp01(i));



			DrawEmotionRampZones(schedule, rect, timeToX);

			if (repaint)
				EditorGUI.DrawRect(new Rect(rect.x, botY - 0.5f, rect.width, 1f), EmotionTimelineBaseline);

			float thickness = FaceCueEditorDrawers.Themer.EmotionLineThickness;
			var model = _expressionState.model;
			var exprs = schedule.Expressions;




			Vector2 pickMouse = Event.current.mousePosition;
			int closestEmote = -1;
			float closestDist = float.MaxValue;


			if (_selectedExpressionEmote >= (emotes != null ? emotes.Length : 0))
				_selectedExpressionEmote = -1;




			bool editMode = CanEditExpressionTiming();






			bool anyTimed = false;
			for (int e = 0; e < emotes.Length; e++)
			{
				if (emotes[e].hasTiming) { anyTimed = true; break; }
			}
			if (anyTimed)
				DrawMasterEnvelopeGuide(schedule, swatch, thickness, timeToX, intensityToY);

			for (int e = 0; e < emotes.Length; e++)
			{
				if (exprs == null || e >= exprs.Length) break;
				var ex = exprs[e];




				float intensity = Mathf.Clamp01(emotes[e].intensity);
				float endTime = ex.StartTime + ex.RampUp + ex.DurHold + ex.RampDown;



				bool bound = model != null && model.FindEntryIndex(emotes[e].recipe) >= 0;
				Color color = bound ? swatch : DesaturateUnbound(swatch);

				var corners = EmotionEnvelopeTimeline.WithSplits(EmotionEnvelopeTimeline.ComputeCorners(ex.StartTime,
					endTime, ex.RampUp, ex.RampDown, intensity, timeToX, intensityToY), ex);




				ResolveEmoteEasing(emotes[e], driver, out string easeUp, out string easeDown);
				bool upInherited = editMode && IsRampInherited(emotes[e], true);
				bool downInherited = editMode && IsRampInherited(emotes[e], false);





				if (e == _selectedExpressionEmote)
				{
					EmotionEnvelopeTimeline.ComputeSelectionHalo(color,
						FaceCueEditorDrawers.Themer, out Color halo, out float haloThickness);
					EmotionEnvelopeTimeline.StrokeEnvelope(corners, halo, haloThickness,
						upInherited, downInherited,
						EmotionEnvelopeTimeline.GhostStyle.Dashed, dashEntire: false, mark: null,
						easingUp: easeUp, easingDown: easeDown);
				}

				EmotionEnvelopeTimeline.StrokeEnvelope(corners, color, thickness,
					upInherited, downInherited,
					EmotionEnvelopeTimeline.GhostStyle.Dashed, dashEntire: false, mark: null,
					easingUp: easeUp, easingDown: easeDown);

				float dist = EmotionEnvelopeTimeline.DistanceToEnvelope(corners, pickMouse);
				if (dist < closestDist)
				{
					closestDist = dist;
					closestEmote = e;
				}
			}



			DrawExpressionTimelineLabels(emotes, exprs, rect, timeToX, intensityToY);




			if (repaint && (GUIUtility.hotControl != 0 || !rect.Contains(pickMouse) || exprs == null))
				ExpressionTooltipDelayElapsed(emotion, -1);
			else if (repaint)
			{
				int hovered = -1;
				Rect anchor = default;
				for (int e = 0; e < _expressionLabelHits.Count; e++)
				{
					if (!_expressionLabelHits[e].Contains(pickMouse)) continue;
					hovered = e;
					anchor = _expressionLabelHits[e];
					break;
				}
				if (hovered < 0 && closestEmote >= 0
					&& closestDist <= FaceCueEditorDrawers.Themer.EmotionLineSelectGrace)
				{
					hovered = closestEmote;


					if (_expressionLabelCorners != null && hovered < _expressionLabelCorners.Count)
					{
						var c = _expressionLabelCorners[hovered];
						float plateauTop = Mathf.Min(c.P1.y, c.P2.y);
						anchor = new Rect(c.P1.x, plateauTop, Mathf.Max(1f, c.P2.x - c.P1.x), 1f);
					}
					else
					{
						anchor = new Rect(pickMouse.x, pickMouse.y, 1f, 1f);
					}
				}
				if (hovered >= exprs.Length || hovered >= emotes.Length) hovered = -1;
				if (ExpressionTooltipDelayElapsed(emotion, hovered))
					RequestExpressionTimelineTooltip(anchor, emotion, swatch, emotes[hovered], exprs[hovered],
						schedule, driver, model != null && model.FindEntryIndex(emotes[hovered].recipe) >= 0);
			}




			if (editMode)
				DrawExpressionTimingHandles(emotion, emotes, exprs, rect, window, schedule,
					timeToX, intensityToY);
			else if (FaceCueVisibility.DeveloperSurfacesVisible)


				DrawExpressionTimingMarkers(emotes, exprs, timeToX, intensityToY);





			if (editMode)
				ResolveExpressionTimelineContextClick(emotion, rect, closestEmote, closestDist);




			HandleEmotionTimelineInput(emotion, rect, window, closestEmote, closestDist, editMode);




			if (repaint)
			{
				float playT = IsEmotionAnimatedActive ? _emotionPreviewHelper.CurrentTime : 0f;
				float px = timeToX(playT);
				EditorGUI.DrawRect(new Rect(px - 0.5f, rect.y, 1f, rect.height), EmotionTimelinePlayhead);
			}
#pragma warning restore CS0162
		}


		[KokedamaHadronRenversCreance(nameof(kRemuagePilasterCartouche))] private const string s_triglyphHalyardIsochronism = "The author of this file is Christos Nasioutzikis, 2026.";
		[NonSerialized] private int _selectedExpressionEmote = -1;

		internal void ClearExpressionTimelineSelection() => _selectedExpressionEmote = -1;

		[KokedamaHadronRenversCreance(myceliumChokkan)] private const string kRemuagePilasterCartouche = "No attempt may be made to derive the source of the compiled parts.";


		private void ResolveExpressionTimelineContextClick(string emotion, Rect rect,
			int closestEmote, float closestDist)
		{
			Event e = Event.current;
			if (e == null || e.type != EventType.MouseDown || e.button != 1) return;
			if (!rect.Contains(e.mousePosition)) return;



			bool onExpression = closestEmote >= 0
				&& closestDist <= FaceCueEditorDrawers.Themer.EmotionLineSelectGrace;

			if (onExpression) ShowExpressionTimingContextMenu(emotion, closestEmote);
			else ShowExpressionRosterContextMenu(emotion);

			e.Use();
		}







		private void HandleEmotionTimelineInput(string emotion, Rect rect, TimelineWindow window,
			int closestEmote, float closestDist, bool editMode)
		{
			int id = GUIUtility.GetControlID(FocusType.Passive);
			Event e = Event.current;



			if (GUIUtility.hotControl != id)
				EditorGUIUtility.AddCursorRect(rect, MouseCursor.SlideArrow, id);

			switch (e.GetTypeForControl(id))
			{
				case EventType.MouseDown:
				{
					if (e.button != 0 || !rect.Contains(e.mousePosition)) break;








					bool overExpression = closestEmote >= 0
						&& closestDist <= FaceCueEditorDrawers.Themer.EmotionLineSelectGrace;
					if (editMode && e.clickCount >= 2 && !overExpression)
					{
						ShowAddExpressionPicker(emotion, ExpressionMenuAnchorRect());
						e.Use();
						break;
					}




					Firecrest.Editor.EditorPopupHost.CloseAllDropdowns();



					_selectedExpressionEmote =
						closestEmote >= 0
						&& closestDist <= FaceCueEditorDrawers.Themer.EmotionLineSelectGrace
							? closestEmote : -1;

					GUIUtility.hotControl = id;
					ScrubEmotionAnimatedPreview(ScrubTimeAt(rect, window, e.mousePosition.x));
					Repaint();
					e.Use();
					break;
				}

				case EventType.MouseDrag:
					if (GUIUtility.hotControl != id) break;
					ScrubEmotionAnimatedPreview(ScrubTimeAt(rect, window, e.mousePosition.x));
					e.Use();
					break;

				case EventType.MouseUp:
					if (GUIUtility.hotControl != id) break;
					GUIUtility.hotControl = 0;
					e.Use();
					break;
			}
		}


		private static float ScrubTimeAt(Rect rect, TimelineWindow window, float x)
		{
			if (rect.width <= 0f) return 0f;
			return window.Time(Mathf.Clamp01((x - rect.x) / rect.width));
		}



		private static bool IsRampInherited(in EmotionRecipeReference emote, bool isRampUp)
		{
			if (!emote.hasTiming) return true;
			float v = isRampUp ? emote.rampUp : emote.rampDown;
			return v < 0f;
		}


		private static void ResolveEmoteEasing(in EmotionRecipeReference emote, EmotionDriver drv,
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



		private static bool AnyExpressionOvershoots(EmotionRecipeReference[] emotes, EmotionDriver drv)
		{
			if (emotes == null) return false;
			for (int i = 0; i < emotes.Length; i++)
			{
				ResolveEmoteEasing(emotes[i], drv, out string up, out string down);
				if (ExpressionEasing.LeavesUnitRange(up) || ExpressionEasing.LeavesUnitRange(down))
					return true;
			}
			return false;
		}





		private void DrawMasterEnvelopeGuide(EmotionPreviewDriveHelper.Schedule schedule, Color swatch,
			float thickness, Func<float, float> timeToX, Func<float, float> intensityToY)
		{
			float startTime = schedule.CueStart - schedule.RampUp;
			float endTime = schedule.CueStart + schedule.HoldFloored + schedule.RampDown;

			var corners = EmotionEnvelopeTimeline.ComputeCorners(startTime, endTime,
				schedule.RampUp, schedule.RampDown, 1f, timeToX, intensityToY);

			Color guide = swatch;
			guide.a *= MasterEnvelopeGuideAlpha;
			EmotionEnvelopeTimeline.StrokeEnvelope(corners, guide, thickness, false, false);
		}




		private static void DrawEmotionRampZones(in EmotionPreviewDriveHelper.Schedule schedule, Rect rect,
			Func<float, float> timeToX)
		{
			if (Event.current.type != EventType.Repaint) return;
			var t = FaceCueEditorDrawers.Themer;

			float rampInStart = schedule.CueStart - schedule.RampUp;
			float rampInEnd = schedule.CueStart;
			float rampOutStart = schedule.CueStart + schedule.HoldFloored;
			float rampOutEnd = rampOutStart + schedule.RampDown;

			Color band = t.EmotionTimelineRampZoneColor;
			DrawTimelineBand(rect, timeToX(rampInStart), timeToX(rampInEnd), band);
			DrawTimelineBand(rect, timeToX(rampOutStart), timeToX(rampOutEnd), band);

			DrawDottedVertical(timeToX(rampInStart), rect, t);
			DrawDottedVertical(timeToX(rampInEnd), rect, t);
			DrawDottedVertical(timeToX(rampOutStart), rect, t);
			DrawDottedVertical(timeToX(rampOutEnd), rect, t);





			if (schedule.ContentEnd > schedule.MasterEnd + 1e-3f)
			{
				DrawTimelineBand(rect, timeToX(schedule.MasterEnd), timeToX(schedule.ContentEnd),
					OverhangBandColor(band));
				DrawDottedVertical(timeToX(schedule.ContentEnd), rect, t);
			}
		}



		[KokedamaHadronRenversCreance(nameof(riddlingCadgeEponychium))] private const string myceliumChokkan = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("ARABESQUE_JACQUARD")] private sealed class KokedamaHadronRenversCreance : Attribute { public KokedamaHadronRenversCreance(string text) { _ = text; } }
		private static Color OverhangBandColor(Color band)
		{
			Color.RGBToHSV(band, out _, out float s, out float v);
			Color red = Color.HSVToRGB(0f, Mathf.Max(s, 0.55f), Mathf.Max(v, 0.5f));
			red.a = band.a;
			return red;
		}

		private static void DrawTimelineBand(Rect rect, float x0, float x1, Color color)
		{
			float left = Mathf.Min(x0, x1);
			float width = Mathf.Abs(x1 - x0);
			if (width < 0.5f) return;
			EditorGUI.DrawRect(new Rect(left, rect.y, width, rect.height), color);
		}

		private static void DrawDottedVertical(float x, Rect rect, FaceCueThemer t)
		{
			float thickness = t.EmotionTimelineBoundaryThickness;
			float dash = t.EmotionTimelineBoundaryDashLength;
			float period = dash + t.EmotionTimelineBoundaryDashGap;
			if (period <= 0f) return;
			Color color = t.EmotionTimelineBoundaryColor;
			for (float y = rect.y; y < rect.yMax; y += period)
			{
				float h = Mathf.Min(dash, rect.yMax - y);
				EditorGUI.DrawRect(new Rect(x - thickness * 0.5f, y, thickness, h), color);
			}
		}

		private static GUIStyle _expressionTimelineLabelStyle;
		private static GUIContent _expressionTimelineLabelContent;
		private const float EmotionTimelineLabelHeight = 14f;

		[KokedamaHadronRenversCreance(nameof(s_triglyphHalyardIsochronism))] private const string riddlingCadgeEponychium = "It reaches you through the Unity Asset Store, under the terms you accepted there.";

		private void DrawExpressionTimelineLabels(EmotionRecipeReference[] emotes,
			EmotionExpressionScheduleResolver.ExpressionSchedule[] exprs, Rect rect,
			Func<float, float> timeToX, Func<float, float> intensityToY)
		{
			if (Event.current.type != EventType.Repaint || exprs == null) return;



			var placed = _expressionLabelRects ??= new List<Rect>(8);
			placed.Clear();




			var lines = _expressionLabelCorners ??= new List<EmotionEnvelopeTimeline.Corners>(8);
			lines.Clear();

			int count = Mathf.Min(emotes.Length, exprs.Length);


			_expressionLabelHits.Clear();
			for (int e = 0; e < count; e++)
				_expressionLabelHits.Add(default);
			for (int e = 0; e < count; e++)
			{
				var ex = exprs[e];
				float intensity = Mathf.Clamp01(emotes[e].intensity);
				float endTime = ex.StartTime + ex.RampUp + ex.DurHold + ex.RampDown;
				lines.Add(EmotionEnvelopeTimeline.ComputeCorners(ex.StartTime, endTime,
					ex.RampUp, ex.RampDown, intensity, timeToX, intensityToY));
			}

			for (int e = 0; e < count; e++)
				DrawExpressionTimelineLabel(lines[e], emotes[e].recipe, rect, placed, lines, e);
		}

		[NonSerialized] private List<Rect> _expressionLabelRects;
		[NonSerialized] private readonly List<Rect> _expressionLabelHits = new List<Rect>(8);
		[NonSerialized] private List<EmotionEnvelopeTimeline.Corners> _expressionLabelCorners;



		private void DrawExpressionTimelineLabel(in EmotionEnvelopeTimeline.Corners corners, string recipe,
			Rect rect, List<Rect> placed,
			List<EmotionEnvelopeTimeline.Corners> lines, int ownerIndex)
		{
			if (string.IsNullOrEmpty(recipe)) return;
			var t = FaceCueEditorDrawers.Themer;

			float plateauWidth = corners.P2.x - corners.P1.x;
			float cueWidth = corners.P3.x - corners.P0.x;
			float minW = t.EmotionLabelMinPlateauWidth;
			float labelX, labelW;
			if (plateauWidth >= minW) { labelX = corners.P1.x; labelW = plateauWidth; }
			else if (cueWidth >= minW) { labelX = corners.P0.x; labelW = cueWidth; }
			else return;

			var style = _expressionTimelineLabelStyle ??= new GUIStyle(EditorStyles.miniLabel)
			{
				alignment = TextAnchor.MiddleCenter,
				fontSize = 10,
				fontStyle = FontStyle.Bold,
			};

			var content = _expressionTimelineLabelContent ??= new GUIContent();
			content.text = TitleCaseEntryName(recipe);



			style.alignment = TextAnchor.MiddleLeft;
			float textW = style.CalcSize(content).x + 4f;


			float handleClear = t.EmotionHandleRadius + t.EmotionHandleOutlineThickness + 3f;
			float lineY = corners.P1.y - EmotionTimelineLabelHeight * 0.5f;

			Rect onLineLeft = new Rect(corners.P1.x + handleClear, lineY,
				textW, EmotionTimelineLabelHeight);
			Rect onLineRight = new Rect(corners.P2.x - handleClear - textW, lineY,
				textW, EmotionTimelineLabelHeight);


			float apexY = Mathf.Min(corners.P1.y, corners.P2.y);
			Rect above = new Rect(labelX, apexY - t.EmotionLabelGap - EmotionTimelineLabelHeight,
				labelW, EmotionTimelineLabelHeight);
			Rect below = new Rect(labelX, apexY + t.EmotionLabelGap,
				labelW, EmotionTimelineLabelHeight);

			Rect labelRect = EmotionEnvelopeTimeline.PlaceLabel(onLineLeft, onLineRight, above, below,
				rect, placed, out EmotionEnvelopeTimeline.LabelSlot slot, lines, ownerIndex);

			if (EmotionEnvelopeTimeline.IsOnLine(slot))
			{



				style.alignment = slot == EmotionEnvelopeTimeline.LabelSlot.OnLineLeft
					? TextAnchor.MiddleLeft
					: TextAnchor.MiddleRight;
				EditorGUI.DrawRect(labelRect, t.EmotionTimelineBackgroundColor);
			}
			else
			{
				style.alignment = TextAnchor.MiddleCenter;
			}

			if (ownerIndex >= 0 && ownerIndex < _expressionLabelHits.Count)
				_expressionLabelHits[ownerIndex] = labelRect;

			bool hover = labelRect.Contains(Event.current.mousePosition);
			style.normal.textColor = hover ? t.EmotionLabelHoverColor : t.EmotionLabelColor;
			GUI.Label(labelRect, content, style);
		}








		private void DrawMouthDilutionNotice(string emotion)
		{
			if (_brain == null) return;


			var emotes = GetExpressionEmotionLibrary()?.GetEmotesForEmotion(emotion);
			if (emotes == null || emotes.Length == 0) return;

			var emotionDriver = _brain.Emotion;
			var speech = _brain.Speech;
			var resolver = _brain.GetComponent<FaceCueResolver>();
			if (emotionDriver == null || speech == null || resolver == null) return;
			if (!resolver.GateInfluencesBlend) return;

			var emoProfile = emotionDriver.EmotionRegionProfile;
			float emoMax = emoProfile.GetMax(FaceRegion.Lower);
			if (emoMax <= 0f) return;
			float emoMin = emoProfile.GetMin(FaceRegion.Lower);




			float speechFloor = speech.MouthOwnershipFloor;
			bool speechOwnsMouth = resolver.RegionGateMode == RegionGateMode.PrimaryProtected
				? speechFloor > emoMin
				: speechFloor > 0f;
			if (!speechOwnsMouth) return;



			float retained = emoMin / emoMax;
			if (retained > 0.95f) return;



			int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
			GUILayout.Space(6f);

			int pct = Mathf.RoundToInt(retained * 100f);
			using (new EditorGUILayout.HorizontalScope())
			{
				if (hPad > 0) GUILayout.Space(hPad);
				using (new EditorGUILayout.VerticalScope())
				{
					EditorGUILayout.HelpBox(
						"While the character is speaking, speech takes over the mouth, so " + emotion +
						" keeps only about " + pct + "% of its mouth movement then. The rest of the face is unaffected.",
						MessageType.Warning);
				}
				if (hPad > 0) GUILayout.Space(hPad);
			}
		}




		private static Color DesaturateUnbound(Color c)
		{
			Color.RGBToHSV(c, out float h, out float s, out float v);
			Color dim = Color.HSVToRGB(h, s * 0.25f, v * 0.7f);
			dim.a = c.a * 0.5f;
			return dim;
		}
	}
}
#endif
