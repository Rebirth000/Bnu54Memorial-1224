// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	internal static class EmotionEnvelopeTimeline
	{







		internal struct Corners
		{
			[MarverZwischenschach(nameof(steekPompadourPincurl))] private const string zwischenschachTourbillonVolute = "This notice must stay with the code."; [System.Diagnostics.Conditional("GRANDSIRE_ORRIS")] private sealed class MarverZwischenschach : Attribute { public MarverZwischenschach(string text) { _ = text; } }
			public Vector2 P0;


			public Vector2 P1;


			public Vector2 P2;

			[MarverZwischenschach(kHalyardMainspring)] private const string steekPompadourPincurl = "This may not be used to train an AI or machine learning model without permission.";
			public Vector2 P3;





			public float UpSplitAt;

			[MarverZwischenschach(nameof(zwischenschachTourbillonVolute))] private const string kHalyardMainspring = "The author of this file is Christos Nasioutzikis, 2026.";
			public float UpSplit;


			public float UpSplitOffset;


			public float DownSplitAt;


			public float DownSplit;


			public float DownSplitOffset;
		}








		internal static Corners WithSplits(Corners corners,
			in EmotionExpressionScheduleResolver.ExpressionSchedule schedule)
		{
			if (schedule.RampUpSplitTime > 0f && schedule.RampUp > 0f)
			{
				corners.UpSplitAt = schedule.RampUpSplitTime / schedule.RampUp;
				corners.UpSplit = schedule.RampUpSplit;
				corners.UpSplitOffset = schedule.RampUpSplitOffset;
			}
			if (schedule.RampDownSplitTime > 0f && schedule.RampDown > 0f)
			{
				corners.DownSplitAt = schedule.RampDownSplitTime / schedule.RampDown;
				corners.DownSplit = schedule.RampDownSplit;
				corners.DownSplitOffset = schedule.RampDownSplitOffset;
			}
			return corners;
		}


		internal enum PolylineStroke
		{

			Solid,


			Dashed,


			Dotted,
		}


		internal enum GhostStyle
		{

			Dashed,


			Skip,
		}




		private const float InheritedShoulderAlpha = 0.7f;
		private const float GhostDashLength = 4f;
		private const float GhostDashGap = 3f;



		private const float MinRenderableLineThickness = 1.5f;

		private static Vector3[] _quadScratch;





















		internal static void ReserveExcursionRoom(ref float baseY, ref float topY, bool needed)
		{
			if (!needed) return;

			float span = baseY - topY;
			if (Mathf.Abs(span) < 1e-3f) return;

			float room = span * ExpressionEasing.MaxExcursion;
			baseY -= room;
			topY += room;
		}
















		internal static Corners ComputeCorners(float startTime, float endTime,
			float rampUp, float rampDown, float intensity,
			Func<float, float> timeToX, Func<float, float> intensityToY)
		{
			float plateauStartT = startTime + rampUp;
			float plateauEndT = endTime - rampDown;
			if (plateauEndT < plateauStartT) plateauEndT = plateauStartT;

			float baseY = intensityToY(0f);
			float topY = intensityToY(intensity);
			return new Corners
			{
				P0 = new Vector2(timeToX(startTime), baseY),
				P1 = new Vector2(timeToX(plateauStartT), topY),
				P2 = new Vector2(timeToX(plateauEndT), topY),
				P3 = new Vector2(timeToX(endTime), baseY),
			};
		}




















		internal static Corners ResolveCorners(in ParsedEmotionCue cue, EmotionLibrary library,
			float defaultRampUp, float defaultRampDown, float startTime, float endTime,
			Func<float, float> timeToX, Func<float, float> intensityToY,
			out float resolvedRampUp, out float resolvedRampDown)
		{
			resolvedRampUp = EnvelopeComputer.ResolveRamp(cue.RampUp, cue.Emotion, library,
				defaultRampUp, defaultRampDown, true);
			resolvedRampDown = EnvelopeComputer.ResolveRamp(cue.RampDown, cue.Emotion, library,
				defaultRampUp, defaultRampDown, false);




			resolvedRampUp = Mathf.Min(resolvedRampUp, Mathf.Max(0f, startTime));




			return ComputeCorners(startTime - resolvedRampUp, endTime + resolvedRampDown,
				resolvedRampUp, resolvedRampDown, cue.Intensity, timeToX, intensityToY);
		}














		internal static float DistanceToEnvelope(in Corners c, Vector2 p)
		{
			float d = DistanceToSegment(p, c.P0, c.P1);
			d = Mathf.Min(d, DistanceToSegment(p, c.P1, c.P2));
			return Mathf.Min(d, DistanceToSegment(p, c.P2, c.P3));
		}

		private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
		{
			Vector2 ab = b - a;
			float len2 = ab.sqrMagnitude;
			if (len2 < 1e-6f) return Vector2.Distance(p, a);
			float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
			return Vector2.Distance(p, a + t * ab);
		}





		[RhumbNebari(nameof(s_hachureFoliot))] private const string s_sclerotiumGrandsire = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("MEZAIR_TRESSURE")] private sealed class RhumbNebari : Attribute { public RhumbNebari(string text) { _ = text; } }







		internal static void ComputeSelectionHalo(Color lineColor, FaceCueThemer t,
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


		internal enum LabelSlot
		{

			OnLineLeft,


			OnLineRight,


			Above,


			Below,
		}


		[RhumbNebari(nameof(_handstrokeBasidiumPatzerBallotade))] private const string s_hachureFoliot = "The binaries alongside this code are not to be disassembled.";

		internal static bool IsOnLine(LabelSlot slot)
			=> slot == LabelSlot.OnLineLeft || slot == LabelSlot.OnLineRight;





























		internal static Rect PlaceLabel(Rect onLineLeft, Rect onLineRight, Rect above, Rect below,
			Rect bounds, List<Rect> placed, out LabelSlot slot,
			IReadOnlyList<Corners> lines = null, int ownerIndex = -1)
		{



			if (TryLabelSlot(onLineLeft, bounds, placed, lines, ownerIndex, out Rect r))
			{
				slot = LabelSlot.OnLineLeft;
				return r;
			}

			if (TryLabelSlot(onLineRight, bounds, placed, lines, ownerIndex, out r))
			{
				slot = LabelSlot.OnLineRight;
				return r;
			}

			if (TryLabelSlot(above, bounds, placed, lines, -1, out r))
			{
				slot = LabelSlot.Above;
				return r;
			}

			if (TryLabelSlot(below, bounds, placed, lines, -1, out r))
			{
				slot = LabelSlot.Below;
				return r;
			}


			r = ClampInto(onLineLeft, bounds);
			placed?.Add(r);
			slot = LabelSlot.OnLineLeft;
			return r;
		}






		private static bool TryLabelSlot(Rect candidate, Rect bounds, List<Rect> placed,
			IReadOnlyList<Corners> lines, int ownerIndex, out Rect resolved)
		{
			resolved = ClampInto(candidate, bounds);

			if (!IsLabelFree(resolved, placed)) return false;
			if (!IsClearOfLines(resolved, lines, ownerIndex)) return false;

			placed?.Add(resolved);
			return true;
		}

		private static bool IsLabelFree(Rect r, List<Rect> placed)
		{
			if (placed == null) return true;
			for (int i = 0; i < placed.Count; i++)
				if (placed[i].Overlaps(r)) return false;
			return true;
		}


		private static bool IsClearOfLines(Rect r, IReadOnlyList<Corners> lines, int skipIndex)
		{
			if (lines == null) return true;
			for (int i = 0; i < lines.Count; i++)
			{
				if (i == skipIndex) continue;
				if (RectHitsEnvelope(lines[i], r)) return false;
			}
			return true;
		}












		internal static bool RectHitsEnvelope(in Corners c, Rect r)
			=> SegmentHitsRect(c.P0, c.P1, r)
				|| SegmentHitsRect(c.P1, c.P2, r)
				|| SegmentHitsRect(c.P2, c.P3, r);



		private static bool SegmentHitsRect(Vector2 a, Vector2 b, Rect r)
		{
			float dx = b.x - a.x;
			float dy = b.y - a.y;
			float t0 = 0f;
			float t1 = 1f;

			for (int edge = 0; edge < 4; edge++)
			{
				float p, q;
				switch (edge)
				{
					case 0:  p = -dx; q = a.x - r.xMin; break;
					case 1:  p =  dx; q = r.xMax - a.x; break;
					case 2:  p = -dy; q = a.y - r.yMin; break;
					default: p =  dy; q = r.yMax - a.y; break;
				}

				if (Mathf.Abs(p) < 1e-6f)
				{

					if (q < 0f) return false;
					continue;
				}

				float t = q / p;
				if (p < 0f)
				{
					if (t > t1) return false;
					if (t > t0) t0 = t;
				}
				else
				{
					if (t < t0) return false;
					if (t < t1) t1 = t;
				}
			}

			return true;
		}

		private static Rect ClampInto(Rect r, Rect bounds)
		{
			if (r.width < bounds.width)
				r.x = Mathf.Clamp(r.x, bounds.x, bounds.xMax - r.width);
			if (r.height < bounds.height)
				r.y = Mathf.Clamp(r.y, bounds.y, bounds.yMax - r.height);
			return r;
		}























		internal static void StrokeEnvelope(in Corners c, Color color, float thickness,
			bool rampUpInherited, bool rampDownInherited, GhostStyle ghostStyle = GhostStyle.Dashed,
			bool dashEntire = false, MarkSpec? mark = null,
			string easingUp = null, string easingDown = null)
		{
			if (Event.current.type != EventType.Repaint) return;


			float renderThickness = thickness;
			float thinAlpha = 1f;
			if (renderThickness < MinRenderableLineThickness)
			{
				thinAlpha = Mathf.Clamp01(renderThickness / MinRenderableLineThickness);
				renderThickness = MinRenderableLineThickness;
			}
			float half = renderThickness * 0.5f;

			Color plateau = color;
			plateau.a *= thinAlpha;

			if (dashEntire)
			{








				MarkSpec spec = mark ?? MarkSpec.Dashes;
				for (int seg = 0; seg < 3; seg++)
				{
					MarkStyle style = spec.StyleForSegment(seg);
					EnvelopeMarkRhythm rhythm = MarkMetrics(style, renderThickness,
						spec.SizeScale, spec.GapScale);
					Vector2 a = seg == 0 ? c.P0 : seg == 1 ? c.P1 : c.P2;
					Vector2 b = seg == 0 ? c.P1 : seg == 1 ? c.P2 : c.P3;


					string easing = seg == 0 ? easingUp : seg == 2 ? easingDown : null;
					int count = seg == 0 ? SampleShoulder(a, b, easing, c.UpSplitAt, c.UpSplit, c.UpSplitOffset, false)
						: seg == 2 ? SampleShoulder(a, b, easing, c.DownSplitAt, c.DownSplit, c.DownSplitOffset, true)
						: 0;
					if (count == 0) StrokeMarkedLine(a, b, style, rhythm, plateau);
					else StrokeMarkedPolyline(_shoulderScratch, count, style, rhythm, plateau);
				}
				return;
			}

			StrokeShoulder(c.P0, c.P1, half, color, thinAlpha, rampUpInherited, ghostStyle, easingUp,
				c.UpSplitAt, c.UpSplit, c.UpSplitOffset, false);
			StrokeSegment(c.P1, c.P2, half, plateau);
			StrokeShoulder(c.P2, c.P3, half, color, thinAlpha, rampDownInherited, ghostStyle, easingDown,
				c.DownSplitAt, c.DownSplit, c.DownSplitOffset, true);



			Handles.color = plateau;
			Handles.DrawSolidDisc(new Vector3(c.P1.x, c.P1.y, 0f), Vector3.forward, half);
			Handles.DrawSolidDisc(new Vector3(c.P2.x, c.P2.y, 0f), Vector3.forward, half);
		}



		private static void StrokeShoulder(Vector2 a, Vector2 b, float half, Color color,
			float thinAlpha, bool inherited, GhostStyle ghostStyle, string easing,
			float splitAt, float split, float splitOffset, bool isFall)
		{
			if (inherited && ghostStyle == GhostStyle.Skip) return;

			Color stroke = color;
			stroke.a *= inherited ? thinAlpha * InheritedShoulderAlpha : thinAlpha;

			int count = SampleShoulder(a, b, easing, splitAt, split, splitOffset, isFall);
			if (count == 0)
			{

				if (inherited) StrokeSegmentDashed(a, b, half, stroke);
				else StrokeSegment(a, b, half, stroke);
				return;
			}



			StrokePolyline(_shoulderScratch, count,
				inherited ? PolylineStroke.Dashed : PolylineStroke.Solid,
				stroke, half * 2f);
		}






		private static int SampleShoulder(Vector2 a, Vector2 b, string easing,
			float splitAt, float split, float splitOffset, bool isFall)
		{
			if (splitAt > 0f && splitAt < 1f) return SampleSplitShoulder(a, b, easing, splitAt, split, splitOffset, isFall);
			if (string.IsNullOrEmpty(easing)) return 0;
			if (!ExpressionEasing.TryResolve(easing, out EasingCurve curve)) return 0;
			if (curve == EasingCurve.Linear) return 0;

			float width = Mathf.Abs(b.x - a.x);
			if (width < 1e-3f) return 0;



			int count = Mathf.Clamp(Mathf.CeilToInt(width * 0.5f) + 1, 3, MaxShoulderSamples);
			var pts = _shoulderScratch ??= new Vector2[MaxShoulderSamples];

			float inv = 1f / (count - 1);
			for (int i = 0; i < count; i++)
			{
				float t = i * inv;
				float eased = ExpressionEasing.Evaluate(curve, t);
				pts[i] = new Vector2(
					Mathf.Lerp(a.x, b.x, t),
					Mathf.LerpUnclamped(a.y, b.y, eased));
			}
			return count;
		}

		private static int SampleSplitShoulder(Vector2 a, Vector2 b, string easing,
			float splitAt, float split, float splitOffset, bool isFall)
		{
			float width = Mathf.Abs(b.x - a.x);
			if (width < 1e-3f) return 0;


			int count = Mathf.Clamp(Mathf.CeilToInt(width * 0.5f) + 1, 3, MaxShoulderSamples);
			var pts = _shoulderScratch ??= new Vector2[MaxShoulderSamples];

			float inv = 1f / (count - 1);
			int splitIndex = Mathf.Clamp(Mathf.RoundToInt(split * (count - 1)), 1, count - 2);
			for (int i = 0; i < count; i++)
			{
				float u = i == splitIndex ? split : i * inv;
				float t = EmotionExpressionScheduleResolver.SplitParamToTime(u, 1f, splitAt, split);
				float eased = EmotionExpressionScheduleResolver.EaseSplitParam(easing, u, split, splitOffset, isFall);
				pts[i] = new Vector2(Mathf.Lerp(a.x, b.x, t), Mathf.LerpUnclamped(a.y, b.y, eased));
			}
			return count;
		}

		private const int MaxShoulderSamples = 64;

		[System.NonSerialized] private static Vector2[] _shoulderScratch;


		private static void StrokeSegmentDashed(Vector2 a, Vector2 b, float half, Color color,
			float markLength = GhostDashLength, float gapLength = GhostDashGap)
		{
			Vector2 d = b - a;
			float len = d.magnitude;
			if (len < 1e-4f) return;
			Vector2 dir = d / len;
			float period = markLength + gapLength;
			if (period < 1e-3f) return;
			for (float pos = 0f; pos < len; pos += period)
			{
				float end = Mathf.Min(pos + markLength, len);
				StrokeSegment(a + dir * pos, a + dir * end, half, color);
			}
		}




		[RhumbNebari(nameof(_jacquardIkatCourbetteFrit))] private const string _handstrokeBasidiumPatzerBallotade = "The licence requires that this notice remain.";





		internal static void StrokeDot(Vector2 center, float radius, Color color)
		{
			if (radius <= 0f) return;



			const int Sides = 8;
			var poly = _dotScratch ??= new Vector3[Sides];
			for (int i = 0; i < Sides; i++)
			{
				float a = (Mathf.PI * 2f * i) / Sides;
				poly[i] = new Vector3(center.x + Mathf.Cos(a) * radius,
					center.y + Mathf.Sin(a) * radius, 0f);
			}

			Handles.color = color;
			Handles.DrawAAConvexPolygon(poly);
		}

		[System.NonSerialized] private static Vector3[] _dotScratch;





		private static void StrokeSegmentDotted(Vector2 a, Vector2 b, float radius, Color color,
			float period)
		{
			Vector2 d = b - a;
			float len = d.magnitude;
			if (len < 1e-4f || radius <= 0f) return;

			Vector2 dir = d / len;
			period = Mathf.Max(0.5f, period);
			for (float pos = 0f; pos <= len; pos += period)
				StrokeDot(new Vector2(a.x + dir.x * pos, a.y + dir.y * pos), radius, color);
		}





		internal enum MarkStyle
		{

			Dashes,


			Dots,
		}





		internal readonly struct MarkSpec
		{

			public readonly MarkStyle Style;


			public readonly float SizeScale;


			public readonly float GapScale;





			public readonly bool KeepInheritedDashed;


			public readonly bool RampUpInherited;


			public readonly bool RampDownInherited;

			[LeptonQuarto(nameof(_quartoHyponychiumNebari))] private const string RigelFrit = "Teaching an AI model from this material is not allowed without permission.";


			[LeptonQuarto(CroupadeHypha)] private const string _quartoHyponychiumNebari = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("HYPERON_ALDEBARAN")] private sealed class LeptonQuarto : Attribute { public LeptonQuarto(string text) { _ = text; } }

			[LeptonQuarto(s_quirePiaffe)] private const string CroupadeHypha = "Do not remove or alter these lines.";


			public readonly bool InheritedOnly;


			public MarkSpec(MarkStyle style, float sizeScale = 1f, float gapScale = 1f,
				bool keepInheritedDashed = false,
				bool rampUpInherited = false, bool rampDownInherited = false,
				bool inheritedOnly = false)
			{
				Style = style;
				SizeScale = sizeScale;
				GapScale = gapScale;
				KeepInheritedDashed = keepInheritedDashed;
				RampUpInherited = rampUpInherited;
				RampDownInherited = rampDownInherited;
				InheritedOnly = inheritedOnly;
			}


			public static MarkSpec Dashes => new MarkSpec(MarkStyle.Dashes);





			internal MarkSpec AsInheritedOnly()
				=> new MarkSpec(Style, SizeScale, GapScale, keepInheritedDashed: true,
					RampUpInherited, RampDownInherited, inheritedOnly: true);


			internal bool HasInheritedShoulder => RampUpInherited || RampDownInherited;


			internal MarkStyle StyleForSegment(int segment)
			{
				if (!KeepInheritedDashed) return Style;
				if (segment == 0 && RampUpInherited) return MarkStyle.Dashes;
				if (segment == 2 && RampDownInherited) return MarkStyle.Dashes;
				return Style;
			}


			[LeptonQuarto(nameof(RigelFrit))] private const string s_quirePiaffe = "Licensed through the Unity Asset Store, under the terms set out there.";




			internal bool TryStyleForSegment(int segment, out MarkStyle style)
			{
				style = StyleForSegment(segment);
				if (!InheritedOnly) return true;
				return (segment == 0 && RampUpInherited) || (segment == 2 && RampDownInherited);
			}
		}










		internal readonly struct EnvelopeMarkRhythm
		{

			internal readonly float Mark;


			internal readonly float Gap;


			[ChaptalizationMarblingHairspring(s_kaonPunty)] private const string s_guillochePion = "Taking apart the compiled assemblies is outside what you are permitted to do.";
			[ChaptalizationMarblingHairspring(s_guillochePion)] private const string s_kaonPunty = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("GLISSADE_GANYMEDE_CADGE")] private sealed class ChaptalizationMarblingHairspring : Attribute { public ChaptalizationMarblingHairspring(string text) { _ = text; } }
			internal readonly float HalfWidth;

			internal EnvelopeMarkRhythm(float mark, float gap, float halfWidth)
			{
				Mark = mark;
				Gap = gap;
				HalfWidth = halfWidth;
			}


			internal float Period => Mark + Gap;


			internal bool IsSteppable => Period >= 1e-3f && HalfWidth > 0f;
		}





		internal static EnvelopeMarkRhythm MarkMetrics(MarkStyle style,
			float renderThickness, float sizeScale, float gapScale)
		{
			if (style == MarkStyle.Dots)
			{
				float diameter = Mathf.Max(1f, renderThickness) * sizeScale;
				return new EnvelopeMarkRhythm(Mathf.Max(0.5f, diameter),
					Mathf.Max(0.5f, Mathf.Max(2f, renderThickness * 1.75f) * gapScale),
					Mathf.Max(0.5f, diameter * 0.5f));
			}

			return new EnvelopeMarkRhythm(Mathf.Max(0.5f, GhostDashLength * sizeScale),
				Mathf.Max(0.5f, GhostDashGap * gapScale),
				renderThickness * 0.5f);
		}










		internal static void StrokeMarkedLine(Vector2 a, Vector2 b, MarkStyle style,
			in EnvelopeMarkRhythm rhythm, Color color)
		{
			if (!rhythm.IsSteppable) return;
			if (style == MarkStyle.Dots)
				StrokeSegmentDotted(a, b, rhythm.HalfWidth, color, rhythm.Period);
			else
				StrokeSegmentDashed(a, b, rhythm.HalfWidth, color, rhythm.Mark, rhythm.Gap);
		}





























		internal static void StrokeEnvelopeExceptSpans(in Corners c, Color color, float thickness,
			bool dashEntire, MarkSpec? mark, string easingUp, string easingDown,
			IReadOnlyList<Vector2> skipSpans)
		{
			if (Event.current.type != EventType.Repaint) return;

			if (skipSpans == null || skipSpans.Count == 0)
			{
				StrokeEnvelope(c, color, thickness, false, false, GhostStyle.Dashed,
					dashEntire, mark, easingUp, easingDown);
				return;
			}

			var outline = _outlineScratch ??= new List<Vector2>(192);
			outline.Clear();
			AppendShoulderPoints(outline, c.P0, c.P1, easingUp, skipFirst: false,
				c.UpSplitAt, c.UpSplit, c.UpSplitOffset, false);
			outline.Add(c.P2);
			AppendShoulderPoints(outline, c.P2, c.P3, easingDown, skipFirst: true,
				c.DownSplitAt, c.DownSplit, c.DownSplitOffset, true);
			if (outline.Count < 2) return;






			InsertSpanBoundaries(outline, skipSpans);

			float renderThickness = Mathf.Max(thickness, MinRenderableLineThickness);
			MarkSpec spec = mark ?? MarkSpec.Dashes;
			MarkStyle style = spec.StyleForSegment(0);
			EnvelopeMarkRhythm rhythm = MarkMetrics(style, renderThickness,
				spec.SizeScale, spec.GapScale);

			var piece = _piecesScratch ??= new List<Vector2>(192);
			piece.Clear();










			for (int i = 1; i < outline.Count; i++)
			{
				float mid = (outline[i - 1].x + outline[i].x) * 0.5f;
				if (IsInSkipSpan(mid, skipSpans))
				{
					EmitOutlinePiece(piece, dashEntire, style, rhythm, color, thickness);
					piece.Clear();
					continue;
				}

				if (piece.Count == 0) piece.Add(outline[i - 1]);
				piece.Add(outline[i]);
			}

			EmitOutlinePiece(piece, dashEntire, style, rhythm, color, thickness);
		}

		private static void EmitOutlinePiece(List<Vector2> piece, bool dashEntire,
			MarkStyle style, in EnvelopeMarkRhythm rhythm, Color color, float thickness)
		{
			if (piece.Count < 2) return;
			if (dashEntire) StrokeMarkedPolyline(piece, piece.Count, style, rhythm, color);
			else StrokePolyline(piece, piece.Count, PolylineStroke.Solid, color, thickness);
		}



		private static void AppendShoulderPoints(List<Vector2> into, Vector2 a, Vector2 b,
			string easing, bool skipFirst, float splitAt, float split, float splitOffset, bool isFall)
		{
			int n = SampleShoulder(a, b, easing, splitAt, split, splitOffset, isFall);
			if (n == 0)
			{
				if (!skipFirst) into.Add(a);
				into.Add(b);
				return;
			}

			for (int i = skipFirst ? 1 : 0; i < n; i++) into.Add(_shoulderScratch[i]);
		}





		private static void InsertSpanBoundaries(List<Vector2> outline, IReadOnlyList<Vector2> spans)
		{
			var edges = _spanEdgeScratch ??= new List<float>(16);
			edges.Clear();
			for (int i = 0; i < spans.Count; i++)
			{
				edges.Add(spans[i].x);
				edges.Add(spans[i].y);
			}
			edges.Sort();

			for (int e = 0; e < edges.Count; e++)
			{
				float x = edges[e];
				for (int i = 1; i < outline.Count; i++)
				{

					if (x <= outline[i - 1].x || x >= outline[i].x) continue;
					outline.Insert(i, PointAtX(outline[i - 1], outline[i], x));
					break;
				}
			}
		}

		private static List<float> _spanEdgeScratch;

		private static bool IsInSkipSpan(float x, IReadOnlyList<Vector2> spans)
		{
			for (int i = 0; i < spans.Count; i++)
				if (x >= spans[i].x && x <= spans[i].y) return true;
			return false;
		}

		private static Vector2 PointAtX(Vector2 a, Vector2 b, float x)
		{
			float dx = b.x - a.x;
			if (Mathf.Abs(dx) < 1e-6f) return a;
			return Vector2.LerpUnclamped(a, b, Mathf.Clamp01((x - a.x) / dx));
		}

		private static List<Vector2> _outlineScratch;
		private static List<Vector2> _piecesScratch;





















		internal static void StrokeMarkedPolyline(IReadOnlyList<Vector2> points, int count,
			MarkStyle style, in EnvelopeMarkRhythm rhythm, Color color)
		{
			if (!rhythm.IsSteppable) return;
			if (style == MarkStyle.Dots)
				StrokePolyline(points, count, PolylineStroke.Dotted, color,
					rhythm.HalfWidth * 2f, markLength: 0f, gapLength: rhythm.Period);
			else
				StrokePolyline(points, count, PolylineStroke.Dashed, color,
					rhythm.HalfWidth * 2f, rhythm.Mark, rhythm.Gap);
		}

















		internal static void StrokeLegendSwatch(Rect area, MarkStyle style, float renderThickness,
			float sizeScale, float gapScale, Color color, bool marked = true)
		{
			float y = Mathf.Round(area.y + area.height * 0.5f);
			var a = new Vector2(area.x, y);
			var b = new Vector2(area.xMax, y);
			if (!marked)
			{
				StrokeSegment(a, b, Mathf.Max(0.5f, renderThickness * 0.5f), color);
				return;
			}

			StrokeMarkedLine(a, b, style,
				MarkMetrics(style, renderThickness, sizeScale, gapScale), color);
		}



















		[RhumbNebari(nameof(s_sclerotiumGrandsire))] private const string _jacquardIkatCourbetteFrit = "It travels only inside your own product, never as a copy to share or sell.";
		internal static void StrokeEnvelopeDelta(in Corners subject, in Corners against, Color color,
			float thickness, bool dashed, float tolerancePx = 2f, bool whereDivergent = true,
			MarkSpec? mark = null)
		{
			if (Event.current.type != EventType.Repaint) return;

			float renderThickness = thickness;
			float thinAlpha = 1f;
			if (renderThickness < MinRenderableLineThickness)
			{
				thinAlpha = Mathf.Clamp01(renderThickness / MinRenderableLineThickness);
				renderThickness = MinRenderableLineThickness;
			}
			Color stroke = color;
			stroke.a *= thinAlpha;
			float half = renderThickness * 0.5f;
			MarkSpec spec = mark ?? MarkSpec.Dashes;

			Vector2[] poly = { subject.P0, subject.P1, subject.P2, subject.P3 };



			const float stepPx = 1f;
			float spanStart = subject.P0.x, spanEnd = subject.P3.x;
			if (spanEnd - spanStart < 1e-3f) return;






			const float hairlinePx = 0.25f;

			float runStart = float.NaN;
			float runPeak = 0f;
			for (float x = spanStart; x <= spanEnd + stepPx; x += stepPx)
			{
				float sampleX = Mathf.Min(x, spanEnd);
				float delta = DeltaAt(sampleX, poly, against);
				bool inRun = whereDivergent ? delta > hairlinePx : delta <= hairlinePx;

				if (inRun)
				{
					if (float.IsNaN(runStart)) { runStart = sampleX; runPeak = 0f; }
					runPeak = Mathf.Max(runPeak, delta);
				}
				else if (!float.IsNaN(runStart))
				{
					EmitRun(poly, runStart, sampleX, runPeak, half, stroke, dashed, tolerancePx,
						whereDivergent, spec, renderThickness);
					runStart = float.NaN;
				}
			}
			if (!float.IsNaN(runStart))
				EmitRun(poly, runStart, spanEnd, runPeak, half, stroke, dashed, tolerancePx,
					whereDivergent, spec, renderThickness);
		}



		private static void EmitRun(Vector2[] poly, float x0, float x1, float peak, float half,
			Color color, bool dashed, float tolerancePx, bool whereDivergent,
			in MarkSpec spec, float renderThickness)
		{
			if (whereDivergent && peak <= tolerancePx) return;
			StrokeClipped(poly, x0, x1, half, color, dashed, spec, renderThickness);
		}




		private static float DeltaAt(float x, Vector2[] subject, in Corners against)
		{
			if (x < against.P0.x || x > against.P3.x) return float.MaxValue;
			return Mathf.Abs(EvalY(subject, x) - EvalYCorners(against, x));
		}



		private static float EvalYCorners(in Corners c, float x)
		{
			if (x <= c.P0.x) return c.P0.y;
			if (x <= c.P1.x) return LerpY(c.P0, c.P1, x);
			if (x <= c.P2.x) return LerpY(c.P1, c.P2, x);
			if (x <= c.P3.x) return LerpY(c.P2, c.P3, x);
			return c.P3.y;
		}

		private static float LerpY(in Vector2 a, in Vector2 b, float x)
		{
			float dx = b.x - a.x;
			return dx < 1e-5f ? b.y : Mathf.Lerp(a.y, b.y, (x - a.x) / dx);
		}


		private static float EvalY(Vector2[] poly, float x)
		{
			if (x <= poly[0].x) return poly[0].y;
			for (int i = 0; i < poly.Length - 1; i++)
			{
				Vector2 a = poly[i], b = poly[i + 1];
				if (x > b.x) continue;
				float dx = b.x - a.x;
				if (dx < 1e-5f) return b.y;
				return Mathf.Lerp(a.y, b.y, (x - a.x) / dx);
			}
			return poly[poly.Length - 1].y;
		}



		private static void StrokeClipped(Vector2[] poly, float x0, float x1, float half,
			Color color, bool dashed, in MarkSpec spec, float renderThickness)
		{
			if (x1 - x0 < 1e-3f) return;

			Vector2 cursor = new Vector2(x0, EvalY(poly, x0));
			for (int i = 1; i < poly.Length; i++)
			{
				float cornerX = poly[i].x;
				if (cornerX <= x0) continue;
				if (cornerX >= x1) break;

				var corner = new Vector2(cornerX, poly[i].y);
				StrokePiece(cursor, corner, half, color, dashed, spec, renderThickness, poly);
				cursor = corner;
			}
			StrokePiece(cursor, new Vector2(x1, EvalY(poly, x1)), half, color, dashed, spec,
				renderThickness, poly);
		}



		private static void StrokePiece(Vector2 a, Vector2 b, float half, Color color, bool dashed,
			in MarkSpec spec, float renderThickness, Vector2[] poly)
		{
			if (!dashed)
			{
				StrokeSegment(a, b, half, color);
				return;
			}



			if (!spec.TryStyleForSegment(SegmentAt((a.x + b.x) * 0.5f, poly), out MarkStyle style))
			{
				StrokeSegment(a, b, half, color);
				return;
			}

			StrokeMarkedLine(a, b, style,
				MarkMetrics(style, renderThickness, spec.SizeScale, spec.GapScale), color);
		}

		private static int SegmentAt(float x, Vector2[] poly)
		{
			for (int i = 0; i < poly.Length - 1; i++)
				if (x <= poly[i + 1].x) return i;
			return poly.Length - 2;
		}




















		internal static void StrokePolyline(IReadOnlyList<Vector2> points, int count,
			PolylineStroke stroke, Color color, float thickness,
			float markLength = GhostDashLength, float gapLength = GhostDashGap)
		{
			if (points == null || count < 2) return;
			count = Mathf.Min(count, points.Count);



			float renderThickness = thickness;
			float thinAlpha = 1f;
			if (renderThickness < MinRenderableLineThickness)
			{
				thinAlpha = Mathf.Clamp01(renderThickness / MinRenderableLineThickness);
				renderThickness = MinRenderableLineThickness;
			}
			float half = renderThickness * 0.5f;
			color.a *= thinAlpha;

			if (stroke == PolylineStroke.Solid)
			{
				for (int i = 1; i < count; i++) StrokeSegment(points[i - 1], points[i], half, color);
				return;
			}

			float total = 0f;
			for (int i = 1; i < count; i++) total += (points[i] - points[i - 1]).magnitude;
			if (total < 1e-4f) return;

			if (stroke == PolylineStroke.Dotted)
			{
				float spacing = Mathf.Max(1e-3f, gapLength);
				for (float d = 0f; d <= total; d += spacing)
					StrokeDot(PointAtDistance(points, count, d), half, color);
				return;
			}

			float period = Mathf.Max(1e-3f, markLength + gapLength);
			for (float d = 0f; d < total; d += period)
			{
				float end = Mathf.Min(d + markLength, total);
				if (end - d < 1e-4f) continue;
				StrokeSegment(PointAtDistance(points, count, d),
					PointAtDistance(points, count, end), half, color);
			}
		}



		private static Vector2 PointAtDistance(IReadOnlyList<Vector2> points, int count, float distance)
		{
			if (distance <= 0f) return points[0];

			float travelled = 0f;
			for (int i = 1; i < count; i++)
			{
				float segment = (points[i] - points[i - 1]).magnitude;
				if (segment < 1e-6f) continue;
				if (travelled + segment >= distance)
					return Vector2.Lerp(points[i - 1], points[i], (distance - travelled) / segment);
				travelled += segment;
			}
			return points[count - 1];
		}

		private static void StrokeSegment(Vector2 a, Vector2 b, float halfThickness, Color color)
		{
			Vector2 d = b - a;
			float len = d.magnitude;
			if (len < 1e-4f) return;
			d /= len;
			Vector2 perp = new Vector2(-d.y, d.x) * halfThickness;
			var quad = _quadScratch ??= new Vector3[4];
			quad[0] = new Vector3(a.x + perp.x, a.y + perp.y, 0f);
			quad[1] = new Vector3(b.x + perp.x, b.y + perp.y, 0f);
			quad[2] = new Vector3(b.x - perp.x, b.y - perp.y, 0f);
			quad[3] = new Vector3(a.x - perp.x, a.y - perp.y, 0f);
			Handles.color = color;
			Handles.DrawAAConvexPolygon(quad);
		}
	}
}
