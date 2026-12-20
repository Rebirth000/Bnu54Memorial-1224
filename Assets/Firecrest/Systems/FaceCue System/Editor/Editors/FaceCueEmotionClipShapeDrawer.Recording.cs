// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	internal static partial class FaceCueEmotionClipShapeDrawer
	{

		private const int CueNameFontSize = 9;
		private const float CueNameInset = 2f;
		private const int MaxPlacedNames = 64;



		private const float FadeLineThickness = 1.2f;
		private static readonly Color FadeLineColor = new Color(1f, 1f, 1f, 0.85f);
		private static readonly Color FadeDimColor = new Color(0f, 0f, 0f, 0.3f);



		private const float ClipInMarkerClearance = 10f;

		private static readonly Vector2[] _corners = new Vector2[4];
		private static readonly Vector3[] _quad = new Vector3[4];
		private static readonly Rect[] _placedNames = new Rect[MaxPlacedNames];

		private static void PaintRecording(TimelineClip clip, CacheEntry entry, ClipBackgroundRegion region,
			Rect rect, Rect labelRect)
		{
			FaceCueEmotionClipRecording.Recording recording = entry.Recording;

			float start = (float)region.startTime;
			float span = (float)(region.endTime - region.startTime);
			if (span <= 0f) return;
			float pixelsPerSecond = rect.width / span;

			bool drawsTiming = FaceCueClipShapePreference.DrawEmotionTiming;
			bool drawsExpressions = FaceCueClipShapePreference.DrawExpressions;

			float baseY = rect.yMax - VerticalPadding;
			float topY = rect.yMin + VerticalPadding;
			EmotionEnvelopeTimeline.ReserveExcursionRoom(ref baseY, ref topY,
				drawsExpressions && recording.Overshoots);

			float standIn = recording.IsStandIn ? StandInAlpha : 1f;
			FaceCueEmotionClipRecording.Cue[] cues = recording.Cues;

			if (drawsExpressions)
			{
				float partAlpha = drawsTiming ? PartAlpha : 1f;
				float partThickness = drawsTiming ? PartThickness : OutlineThickness;

				for (int c = 0; c < cues.Length; c++)
				{
					Color partColor = cues[c].Color;
					partColor.a *= partAlpha * standIn;

					FaceCueEmotionClipShape.Part[] parts = cues[c].Parts;
					for (int p = 0; p < parts.Length; p++)
						StrokePartInRange(parts[p], start, span, pixelsPerSecond, rect, baseY, topY,
							partColor, partThickness);
				}
			}

			if (drawsTiming)
			{
				for (int c = 0; c < cues.Length; c++)
				{
					Color color = cues[c].Color;
					color.a *= standIn;
					StrokeCue(cues[c], start, pixelsPerSecond, rect, baseY, topY, color);
				}
			}

			DrawFade(clip, start, span, rect, baseY, topY);


			bool clipInMarker = clip.clipIn > 0.0 && region.startTime <= clip.clipIn + 1e-4;
			DrawCueNames(entry, start, pixelsPerSecond, rect, labelRect, standIn,
				clipInMarker ? ClipInMarkerClearance : 0f);
		}



		private static void StrokePartInRange(in FaceCueEmotionClipShape.Part part, float start, float span,
			float pixelsPerSecond, Rect rect, float baseY, float topY, Color color, float thickness)
		{
			float t0 = Mathf.Max(part.StartTime, start);
			float t1 = Mathf.Min(part.EndTime, start + span);
			if (t1 <= t0) return;

			float width = (t1 - t0) * pixelsPerSecond;
			int count = SampleCount(width);
			Vector2[] points = Samples(count);

			float inv = 1f / (count - 1);
			for (int i = 0; i < count; i++)
			{
				float t = t0 + i * inv * (t1 - t0);
				points[i] = new Vector2(rect.x + (t - start) * pixelsPerSecond,
					Mathf.LerpUnclamped(baseY, topY, part.Evaluate(t)));
			}

			int kept = CollapseFlatRuns(points, count, FlatteningTolerance);
			EmotionEnvelopeTimeline.StrokePolyline(points, kept,
				EmotionEnvelopeTimeline.PolylineStroke.Solid, color, thickness);
		}



		private static void StrokeCue(in FaceCueEmotionClipRecording.Cue cue, float start,
			float pixelsPerSecond, Rect rect, float baseY, float topY, Color color)
		{
			float plateauY = Mathf.LerpUnclamped(baseY, topY, cue.Intensity);

			_corners[0] = new Vector2(rect.x + (cue.FootStart - start) * pixelsPerSecond, baseY);
			_corners[1] = new Vector2(rect.x + (cue.Start - start) * pixelsPerSecond, plateauY);
			_corners[2] = new Vector2(rect.x + (cue.End - start) * pixelsPerSecond, plateauY);
			_corners[3] = new Vector2(rect.x + (cue.FootEnd - start) * pixelsPerSecond, baseY);

			Vector2[] clipped = Polyline(8);
			int count = ClipToColumns(_corners, 4, rect.xMin, rect.xMax, clipped);
			if (count < 2) return;

			EmotionEnvelopeTimeline.StrokePolyline(clipped, count,
				EmotionEnvelopeTimeline.PolylineStroke.Solid, color, OutlineThickness);
		}



		private static int ClipToColumns(Vector2[] src, int count, float xMin, float xMax, Vector2[] dst)
		{
			int written = 0;
			for (int i = 0; i < count - 1; i++)
			{
				Vector2 a = src[i];
				Vector2 b = src[i + 1];
				if (b.x < xMin || a.x > xMax) continue;

				Vector2 from = a.x < xMin ? PointAtX(a, b, xMin) : a;
				Vector2 to = b.x > xMax ? PointAtX(a, b, xMax) : b;

				if (written == 0 || dst[written - 1] != from) dst[written++] = from;
				dst[written++] = to;
			}
			return written;
		}

		private static Vector2 PointAtX(Vector2 a, Vector2 b, float x)
		{
			float dx = b.x - a.x;
			if (dx <= 1e-4f) return new Vector2(x, b.y);
			return new Vector2(x, Mathf.Lerp(a.y, b.y, (x - a.x) / dx));
		}



		private static void DrawFade(TimelineClip clip, float start, float span, Rect rect,
			float baseY, float topY)
		{
			if (clip.easeInDuration <= Mathf.Epsilon && clip.easeOutDuration <= Mathf.Epsilon) return;

			int count = SampleCount(rect.width);
			Vector2[] points = Samples(count);
			float inv = 1f / (count - 1);

			for (int i = 0; i < count; i++)
			{
				float u = i * inv;
				float weight = FaceCueEmotionClip.CueFileFade(clip, start + u * span);
				points[i] = new Vector2(rect.x + u * rect.width, Mathf.LerpUnclamped(baseY, topY, weight));
			}


			float topEdge = rect.yMin;
			for (int i = 0; i < count - 1; i++)
			{
				Vector2 a = points[i];
				Vector2 b = points[i + 1];
				if (a.y <= topY + 0.01f && b.y <= topY + 0.01f) continue;

				_quad[0] = new Vector3(a.x, topEdge, 0f);
				_quad[1] = new Vector3(b.x, topEdge, 0f);
				_quad[2] = new Vector3(b.x, b.y, 0f);
				_quad[3] = new Vector3(a.x, a.y, 0f);
				Handles.color = FadeDimColor;
				Handles.DrawAAConvexPolygon(_quad);
			}



			Vector2[] run = Polyline(count);
			int i0 = 0;
			while (i0 < count)
			{
				if (points[i0].y <= topY + 0.01f)
				{
					i0++;
					continue;
				}

				int first = Mathf.Max(0, i0 - 1);
				int last = i0;
				while (last + 1 < count && points[last + 1].y > topY + 0.01f) last++;
				last = Mathf.Min(count - 1, last + 1);

				int length = last - first + 1;
				System.Array.Copy(points, first, run, 0, length);
				int kept = CollapseFlatRuns(run, length, FlatteningTolerance);
				EmotionEnvelopeTimeline.StrokePolyline(run, kept,
					EmotionEnvelopeTimeline.PolylineStroke.Solid, FadeLineColor, FadeLineThickness);

				i0 = last + 1;
			}
		}



		private static void DrawCueNames(CacheEntry entry, float start, float pixelsPerSecond, Rect rect,
			Rect labelRect, float standIn, float leftClearance)
		{
			FaceCueEmotionClipRecording.Cue[] cues = entry.Recording.Cues;
			float height = _nameStyle.lineHeight;
			float y = rect.yMax - height - 1f;
			int placed = 0;

			for (int c = 0; c < cues.Length; c++)
			{
				float width = NameWidth(entry, c);

				float left = Mathf.Max(rect.x + (cues[c].Start - start) * pixelsPerSecond,
					rect.xMin + leftClearance) + CueNameInset;
				float right = Mathf.Min(rect.x + (cues[c].End - start) * pixelsPerSecond, rect.xMax) - CueNameInset;
				if (left + width > right) continue;

				var nameRect = new Rect(left, y, width, height);
				if (nameRect.Overlaps(labelRect)) continue;

				bool clear = true;
				for (int p = 0; p < placed && clear; p++)
					clear = !nameRect.Overlaps(_placedNames[p]);
				if (!clear) continue;

				if (placed < MaxPlacedNames) _placedNames[placed++] = nameRect;

				Color color = cues[c].Color;
				color.a *= standIn;
				_nameStyle.normal.textColor = color;

				Rect shadowRect = nameRect;
				shadowRect.x += 1f;
				shadowRect.y += 1f;
				GUI.Label(shadowRect, entry.Names[c], _nameShadowStyle);
				GUI.Label(nameRect, entry.Names[c], _nameStyle);
			}
		}
	}
}
#endif
