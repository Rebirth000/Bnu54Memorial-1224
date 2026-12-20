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




		private void DrawSection1()
		{
			if (!DrawSectionHeader("S1", "Activation Track"))
				return;

			EditorGUI.indentLevel++;

			DrawRow1A_AnticipatoryOffset();
			DrawRow1C_EffectiveBoundaries();
			DrawRow1D_EnvelopeShape();
			DrawRow1S_StrategyBlock();
			DrawRow1Out_FinalActivation();

			EditorGUI.indentLevel--;
		}

		private void DrawRow1A_AnticipatoryOffset()
		{
			float rowHeight = RowSettings.OffsetMode == OffsetVizMode.DualTimeline
				? BarRowHeight + 6f
				: MarkerRowHeight;

			if (!DrawRowHeader("1A-anticipation", "Anticipatory Offset", rowHeight,
				"Mouth movement shifted earlier than audio"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, rowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_snapshots == null || _snapshots.Length == 0 || _cueData == null) return;

			float offsetSec = _snapshots[0].AnticipatoryOffset;
			if (Mathf.Abs(offsetSec) < 0.0001f)
			{
				GUI.Label(new Rect(area.x + 6, area.y + 4, area.width, area.height),
					"Anticipatory offset disabled (0 ms)", EditorStyles.miniLabel);
				return;
			}

			if (RowSettings.OffsetMode == OffsetVizMode.Ruler)
				DrawAnticipatoryOffsetRuler(area, offsetSec);
			else
				DrawAnticipatoryOffsetDualTimeline(area, offsetSec);
		}

		[FomalhautCartoucheQuarto(nameof(clewlineToponymSolera))] private const string kBotrytisPheon = "Recovering source from the compiled parts of this is not allowed.";



		private void DrawAnticipatoryOffsetRuler(Rect area, float offsetSec)
		{
			Color arrowColor = new Color(0.75f, 0.55f, 0.35f, 0.9f);
			float midY = area.y + area.height * 0.5f;


			float xEnd = area.x + TimelineLabelWidth - 6f;
			float xStart = xEnd + offsetSec * PixelsPerSecond;
			if (xStart > area.xMax - 50f) xStart = area.xMax - 50f;


			Handles.color = arrowColor;
			Handles.DrawLine(new Vector3(xStart, midY, 0), new Vector3(xEnd, midY, 0));

			Handles.DrawLine(new Vector3(xEnd, midY, 0), new Vector3(xEnd + 6, midY - 4, 0));
			Handles.DrawLine(new Vector3(xEnd, midY, 0), new Vector3(xEnd + 6, midY + 4, 0));


			string label = (offsetSec * 1000f).ToString("F0", CultureInfo.InvariantCulture) + " ms earlier";
			if (_offsetRulerLabelStyle == null)
			{
				_offsetRulerLabelStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					normal = { textColor = arrowColor },
					alignment = TextAnchor.MiddleLeft
				};
			}
			var labelStyle = _offsetRulerLabelStyle;
			Rect labelRect = new Rect(xStart + 6, area.y, 160, area.height);
			GUI.Label(labelRect, label, labelStyle);
		}




		[FomalhautCartoucheQuarto(nameof(cymatiumLuftRopesight))] private const string clewlineToponymSolera = "Using this to train machine learning is not permitted unless the author agrees.";
		private void DrawAnticipatoryOffsetDualTimeline(Rect area, float offsetSec)
		{
			Color tickColor = new Color(0.7f, 0.7f, 0.75f, 0.8f);
			Color arrowColor = new Color(0.75f, 0.55f, 0.35f, 0.9f);
			Color labelColor = new Color(0.6f, 0.6f, 0.62f);

			float topLaneY = area.y + 4;
			float botLaneY = area.yMax - 4;
			float tickHeight = 6f;


			if (_offsetDualLaneLabelStyle == null)
			{
				_offsetDualLaneLabelStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					normal = { textColor = labelColor },
					fontSize = 9
				};
			}
			var labelStyle = _offsetDualLaneLabelStyle;
			GUI.Label(new Rect(area.x + 4, topLaneY - 2, 80, 12), "audio", labelStyle);
			GUI.Label(new Rect(area.x + 4, botLaneY - 10, 80, 12), "mouth", labelStyle);


			var cues = _cueData.Cues;
			Handles.color = tickColor;
			for (int i = 0; i < cues.Length; i++)
			{
				float x = TimeToX(cues[i].Start);
				if (x < area.x || x > area.xMax) continue;
				Handles.DrawLine(new Vector3(x, topLaneY, 0), new Vector3(x, topLaneY + tickHeight, 0));
			}


			for (int i = 0; i < cues.Length; i++)
			{
				float shiftedX = TimeToX(cues[i].Start - offsetSec);
				if (shiftedX < area.x || shiftedX > area.xMax) continue;
				Handles.DrawLine(new Vector3(shiftedX, botLaneY - tickHeight, 0),
					new Vector3(shiftedX, botLaneY, 0));
			}


			Handles.color = arrowColor;
			int step = Mathf.Max(1, cues.Length / 20);
			for (int i = 0; i < cues.Length; i += step)
			{
				float xAudio = TimeToX(cues[i].Start);
				float xMouth = TimeToX(cues[i].Start - offsetSec);
				if (xMouth < area.x || xAudio > area.xMax) continue;


				Vector3 top = new Vector3(xAudio, topLaneY + tickHeight, 0);
				Vector3 bot = new Vector3(xMouth, botLaneY - tickHeight, 0);
				Handles.DrawLine(top, bot);


				Vector3 dir = (bot - top).normalized;
				Vector3 perp = new Vector3(-dir.y, dir.x, 0) * 3f;
				Handles.DrawLine(bot, bot - dir * 5f + perp);
				Handles.DrawLine(bot, bot - dir * 5f - perp);
			}


			string label = (offsetSec * 1000f).ToString("F0", CultureInfo.InvariantCulture) + " ms";
			if (_offsetDualMagStyle == null)
			{
				_offsetDualMagStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					normal = { textColor = arrowColor },
					fontSize = 10,
					fontStyle = FontStyle.Bold
				};
			}
			var magStyle = _offsetDualMagStyle;
			GUI.Label(new Rect(area.x + TimelineLabelWidth - 40, area.y + area.height * 0.5f - 6, 60, 12),
				label, magStyle);
		}

		private void DrawRow1C_EffectiveBoundaries()
		{

			float extH = RowSettings.BoundaryExtensionHeight;
			float bodyH = RowSettings.BoundaryBodyHeight;
			float dip = Mathf.Min(RowSettings.BoundaryDipHeight, bodyH * 0.4f);
			float rowH = extH + bodyH + extH + 6f;

			if (!DrawRowHeader("1C-boundaries", "Effective Boundaries", rowH,
				"Three lanes per cue: head is the lead-in, body the cue itself, tail the release"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, rowH);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_cueData == null) return;
			var cues = _cueData.Cues;


			Color headColor = RowSettings.BoundaryHeadColor; headColor.a = 1f;
			Color bodyColor = RowSettings.BoundaryBodyColor; bodyColor.a = 0.85f;
			Color tailColor = RowSettings.BoundaryTailColor; tailColor.a = 1f;



			float innerTop = area.y + 3;
			float headLaneH = extH;
			float bodyLaneH = bodyH;
			float tailLaneH = extH;

			float headY = innerTop;
			float bodyY = headY + headLaneH;
			float tailY = bodyY + bodyLaneH;


			if (_boundaryLaneLabelStyle == null)
			{
				_boundaryLaneLabelStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					normal = { textColor = new Color(0.55f, 0.55f, 0.6f) },
					alignment = TextAnchor.MiddleRight,
					fontSize = 9
				};
			}
			var laneLabelStyle = _boundaryLaneLabelStyle;
			GUI.Label(new Rect(area.x, headY, TimelineLabelWidth - 6, headLaneH),
				"head", laneLabelStyle);
			GUI.Label(new Rect(area.x, bodyY, TimelineLabelWidth - 6, bodyLaneH),
				"body", laneLabelStyle);
			GUI.Label(new Rect(area.x, tailY, TimelineLabelWidth - 6, tailLaneH),
				"tail", laneLabelStyle);



			bool hasSweep = _snapshots != null && _snapshots.Length > 0;
			int cueCount = cues.Length;
			float[] effStarts = null;
			float[] effEnds = null;

			if (hasSweep)
			{
				effStarts = new float[cueCount];
				effEnds = new float[cueCount];
				bool[] captured = new bool[cueCount];
				int remaining = cueCount;

				for (int si = 0; si < _snapshots.Length && remaining > 0; si++)
				{
					var snap = _snapshots[si];
					if (snap.EffectiveStarts == null || snap.EffectiveEnds == null) continue;
					int lim = Mathf.Min(cueCount, snap.EffectiveStarts.Length);
					for (int ci = 0; ci < lim; ci++)
					{
						if (captured[ci]) continue;
						float s = snap.EffectiveStarts[ci];
						float e = snap.EffectiveEnds[ci];
						if (s > 0f || e > 0f)
						{
							effStarts[ci] = s;
							effEnds[ci] = e;
							captured[ci] = true;
							remaining--;
						}
					}
				}
			}




			float headDrawH = headLaneH + dip;
			float tailDrawY = bodyY + bodyLaneH - dip;
			float tailDrawH = tailLaneH + dip;


			for (int ci = 0; ci < cueCount; ci++)
			{
				float acousticX0 = CueTimeToX(cues[ci].Start);
				float acousticX1 = CueTimeToX(cues[ci].End);
				DrawLaneRect(acousticX0, acousticX1, bodyY, bodyLaneH, bodyColor, area);
			}


			for (int ci = 0; ci < cueCount; ci++)
			{
				float acousticX0 = CueTimeToX(cues[ci].Start);
				float acousticX1 = CueTimeToX(cues[ci].End);

				if (hasSweep && effStarts[ci] > 0f && effStarts[ci] < cues[ci].Start)
				{
					float hx0 = CueTimeToX(effStarts[ci]);
					DrawLaneRect(hx0, acousticX0, headY, headDrawH, headColor, area);
				}

				if (hasSweep && effEnds[ci] > 0f && effEnds[ci] > cues[ci].End)
				{
					float tx1 = CueTimeToX(effEnds[ci]);
					DrawLaneRect(acousticX1, tx1, tailDrawY, tailDrawH, tailColor, area);
				}
			}
		}

		[FomalhautCartoucheQuarto(nameof(s_jacquardFolio))] private const string cymatiumLuftRopesight = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("CULLET_ISOCHRONISM_TERROIR")] private sealed class FomalhautCartoucheQuarto : Attribute { public FomalhautCartoucheQuarto(string text) { _ = text; } }



		private static void DrawLaneRect(float x0, float x1, float y, float h, Color c, Rect area)
		{
			if (x1 < area.x || x0 > area.xMax) return;
			float left = Mathf.Max(x0, area.x);
			float right = Mathf.Min(x1, area.xMax);
			if (right - left < 0.5f) return;
			EditorGUI.DrawRect(new Rect(left, y, right - left, h), c);
		}

		private void DrawRow1D_EnvelopeShape()
		{
			if (!_rowExpanded.ContainsKey("1D-envelopes")) _rowExpanded["1D-envelopes"] = true;
			if (!DrawRowHeader("1D-envelopes", "Raw Cue Envelopes", CurveRowHeight,
				"How present each cue's shape is on its own, before any overlap"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, CurveRowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			DrawPerCueCurves(area, s => s.EnvelopeValues);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}

		private void DrawRow1S_StrategyBlock()
		{
			if (_snapshots == null || _snapshots.Length == 0) return;

			var snap = _snapshots[0];


			if (snap.PerChannelActivation)
			{
				DrawRow1S_PerChannel(snap.UseCohenMassaro);
				return;
			}

			if (!_rowExpanded.ContainsKey("1S-strategy")) _rowExpanded["1S-strategy"] = true;

			if (snap.UseCohenMassaro)
				DrawRow1S_CohenMassaro();
			else if (snap.EnvelopeMode != Solve.EnvelopeMode.Disabled)
				DrawRow1S_Envelope();
			else
				DrawRow1S_Passthrough();
		}

		private void DrawRow1S_Passthrough()
		{
			if (!DrawRowHeader("1S-strategy", "Strategy: Stepped", BarRowHeight,
				"The cue holding the mouth at each moment, colored by its phoneme family. No blending, so each change is a hard cut"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, BarRowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_cueData == null) return;
			var cues = _cueData.Cues;

			foreach (var snap in _snapshots)
			{
				float x = TimeToX(snap.Time);
				if (x < area.x || x > area.xMax) continue;
				if (snap.DominantCueIndex < 0 || snap.DominantCueIndex >= cues.Length) continue;

				Color color = GetPhonemeClassColor(cues[snap.DominantCueIndex].PhonemeClass);
				color.a = 0.7f;
				float w = Mathf.Max(1f, PixelsPerSecond * SweepResolution);
				EditorGUI.DrawRect(new Rect(x, area.y + 4, w, area.height - 8), color);
			}
		}

		private void DrawRow1S_CohenMassaro()
		{
			if (!DrawRowHeader("1S-strategy", "Strategy: Coarticulation", CurveRowHeight,
				"How hard each cue pulls on the mouth. With Envelope on, a dimmer line shows that pull shaped by the cue's own fade"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, CurveRowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);


			float maxD = 0f, maxTotalD = 0f;
			foreach (var snap in _snapshots)
			{
				if (snap.RawDominance == null) continue;
				float total = 0f;
				for (int ci = 0; ci < snap.RawDominance.Length; ci++)
				{
					float d = snap.RawDominance[ci];
					if (d > maxD) maxD = d;
					total += d;
				}
				if (total > maxTotalD) maxTotalD = total;
			}
			if (maxD < 0.001f) maxD = 1f;
			if (maxTotalD < 0.001f) maxTotalD = 1f;



			if (IsStackedActivation("1S-strategy"))
			{
				DrawStackedArea(area, s => s.RawDominance, maxTotalD);
				DrawHorizontalGuide(area, 0f, "0");
				DrawHorizontalGuide(area, 1f, maxTotalD.ToString("F2", CultureInfo.InvariantCulture));
				return;
			}


			DrawPerCueCurves(area, s => s.RawDominance, maxD);


			bool hasModulated = false;
			foreach (var snap in _snapshots)
			{
				if (snap.EnvelopeModulatedDominance == null) continue;
				for (int ci = 0; ci < snap.EnvelopeModulatedDominance.Length; ci++)
					if (snap.EnvelopeModulatedDominance[ci] > 0.0001f) { hasModulated = true; break; }
				if (hasModulated) break;
			}

			if (hasModulated)
				DrawPerCueCurves(area, s => s.EnvelopeModulatedDominance, maxD, alphaScale: 0.4f);

			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, maxD.ToString("F2", CultureInfo.InvariantCulture));
		}

		private void DrawRow1S_Envelope()
		{
			if (!DrawRowHeader("1S-strategy", "Strategy: Envelope", CurveRowHeight,
				"Each cue's share of the mouth, following its own fade"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, CurveRowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);


			if (IsStackedActivation("1S-strategy"))
				DrawStackedArea(area, s => s.NormalizedBlendWeights);
			else
				DrawPerCueCurves(area, s => s.NormalizedBlendWeights);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}

		private void DrawRow1Out_FinalActivation()
		{
			if (_snapshots != null && _snapshots.Length > 0 && _snapshots[0].PerChannelActivation)
			{
				DrawActivationStackRow("1-out-loudness", "Final Activation: Loudness",
					"Each cue's final share of the loudness channel", s => s.JawNormalizedBlendWeights, 1f, "1");
				DrawActivationStackRow("1-out-prominence", "Final Activation: Prominence",
					"Each cue's final share of the prominence channel", s => s.LipNormalizedBlendWeights, 1f, "1");
				return;
			}

			if (!_rowExpanded.ContainsKey("1-out-weights")) _rowExpanded["1-out-weights"] = true;
			if (!DrawRowHeader("1-out-weights", "Final Activation Weights", CurveRowHeight,
				"Each cue's final share of the mouth, after the strategy settles"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, CurveRowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (IsStackedActivation("1-out-weights"))
				DrawStackedArea(area, s => s.NormalizedBlendWeights);
			else
				DrawPerCueCurves(area, s => s.NormalizedBlendWeights);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}





		private void DrawRow1S_PerChannel(bool isCM)
		{
			if (isCM)
			{
				float jawMax = MaxStackTotal(s => s.JawRawDominance);
				float lipMax = MaxStackTotal(s => s.LipRawDominance);
				DrawActivationStackRow("1S-loudness", "Strategy: Loudness (Coarticulation)",
					"How hard each cue pulls on the loudness channel", s => s.JawRawDominance, jawMax, jawMax.ToString("F2", CultureInfo.InvariantCulture));
				DrawActivationStackRow("1S-prominence", "Strategy: Prominence (Coarticulation)",
					"How hard each cue pulls on the prominence channel", s => s.LipRawDominance, lipMax, lipMax.ToString("F2", CultureInfo.InvariantCulture));
			}
			else
			{
				DrawActivationStackRow("1S-loudness", "Strategy: Loudness (Envelope)",
					"Each cue's share of the loudness channel", s => s.JawNormalizedBlendWeights, 1f, "1");
				DrawActivationStackRow("1S-prominence", "Strategy: Prominence (Envelope)",
					"Each cue's share of the prominence channel", s => s.LipNormalizedBlendWeights, 1f, "1");
			}
		}



		private void DrawActivationStackRow(string rowId, string label, string tooltip,
			Func<PipelineSnapshot, float[]> accessor, float maxValue, string topGuide)
		{
			if (!_rowExpanded.ContainsKey(rowId)) _rowExpanded[rowId] = true;
			if (!DrawRowHeader(rowId, label, CurveRowHeight, tooltip))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, CurveRowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (IsStackedActivation(rowId))
				DrawStackedArea(area, accessor, maxValue);
			else
				DrawPerCueCurves(area, accessor, maxValue);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, topGuide);
		}

		[FomalhautCartoucheQuarto(nameof(kBotrytisPheon))] private const string s_jacquardFolio = "The licence requires that this notice remain.";



		private float MaxStackTotal(Func<PipelineSnapshot, float[]> accessor)
		{
			float maxTotal = 0f;
			if (_snapshots != null)
			{
				foreach (var snap in _snapshots)
				{
					var arr = accessor(snap);
					if (arr == null) continue;
					float total = 0f;
					for (int i = 0; i < arr.Length; i++) total += arr[i];
					if (total > maxTotal) maxTotal = total;
				}
			}
			return maxTotal < 0.001f ? 1f : maxTotal;
		}
	}
}
#endif
