// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal partial class FaceCueClipComposerControl
	{
		private static readonly Color DurationZColor = new Color(0.35f, 0.75f, 0.72f, 0.85f);
		private static readonly Color CentralizationZColor = new Color(0.62f, 0.48f, 0.78f, 0.85f);



		private void DrawRow0K_DurationZ()
		{
			float h = GetRowHeightSetting("0K-dur");
			if (!DrawRowHeader("0K-dur", "Vowel Duration", h,
				"How short or long each vowel is against the clip's own vowels. Below the midline is shorter than average, which is what marks a vowel as reduced"))
				return;

			DrawProminenceZScoreBody("0K-dur", h, DurationZColor, DurationZColor,
				new DeviationRowCopy("Duration", "The Clip's Other Vowels", null,
					"Reduction Reads Duration", ReductionIsConsumed),
				c => c.HasDurationZ, c => c.DurationZ,
				null, null);
		}



		private void DrawRow0K_CentralizationZ()
		{
			float h = GetRowHeightSetting("0K-cent");
			if (!DrawRowHeader("0K-cent", "Centralization", h,
				"How far each vowel sits from the clip's average vowel. A noisy reading, used only to deepen a reduction, never to decide one"))
				return;

			DrawProminenceZScoreBody("0K-cent", h, CentralizationZColor, CentralizationZColor,
				new DeviationRowCopy("Centralization", "The Clip's Average Vowel", null,
					"Reduction Deepens With It", ReductionIsConsumed),
				c => c.HasCentralizationZ, c => c.CentralizationZ,
				null, null);
		}



		private void DrawRow0K_ReductionKey()
		{
			float h = GetRowHeightSetting("0K-reduce");
			if (!DrawRowHeader("0K-reduce", "Reduction Key", h,
				"Which reduced vowels the ceiling holds back. Bar height is the confidence tier, a solid bar is a vowel the audio confirms is reduced, a faded one is eligible but released by emphasis or length. Recomputed live from the current settings"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);
			RegisterPhonemeCueRowRange(area, "0K-reduce");

			if (_cueData == null || _map == null || _map.AlphaTable == null) return;

			float availH = area.height - 4f;
			var cues = _cueData.Cues;
			for (int i = 0; i < cues.Length; i++)
			{
				if (!ResolveReductionOutcome(cues[i], out int tier, out bool reduced)) continue;

				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);


				float norm = tier / 3f;
				float barH = Mathf.Max(2f, norm * availH);
				Color fill = reduced ? RowSettings.ReductionAcceptedColor : RowSettings.ReductionRejectedColor;
				EditorGUI.DrawRect(new Rect(x0, area.yMax - 2f - barH, x1 - x0, barH), fill);

				Rect hover = new Rect(x0, area.y, x1 - x0, area.height);
				if (hover.Contains(Event.current.mousePosition))
					RequestCueValueTooltip(hover, i, "0K-reduce", BuildReductionKeyTooltipBody);
			}
		}


		[FouettePincurlLamella(nameof(s_quartoLatticinoFolio))] private const string _gargouilladePincurlLuft = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("CREANCE_NEBARI_IKAT")] private sealed class FouettePincurlLamella : System.Attribute { public FouettePincurlLamella(string text) { _ = text; } }
		private void BuildReductionKeyTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded,
			int cueIndex)
		{
			ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
			if (!ResolveReductionOutcome(cue, out int tier, out bool reduced)) return;

			rows.Add(ValueRow("Reduction",
				reduced
					? new FaceCueRichTooltipChip("Held Back", RowSettings.ReductionAcceptedColor)
					: FaceCueRichTooltipChip.Disabled("Released", RowSettings.ReductionRejectedColor)));
			if (!expanded) return;

			rows.Add(ValueRow("Confidence", FaceCueRichTooltipChip.Neutral(
				DisplayClassTitle(((ReductionConfidence)tier).ToString()))));

			var readings = new List<FaceCueRichTooltipChip>(2);
			if (cue.HasDurationZ)
				readings.Add(ValueDeviationChip(cue.DurationZ, DurationZColor));
			if (cue.HasCentralizationZ)
				readings.Add(ValueDeviationChip(cue.CentralizationZ, CentralizationZColor));
			if (readings.Count == 0)
				readings.Add(FaceCueRichTooltipChip.Neutral("Not Measured"));
			rows.Add(new FaceCueRichTooltipRow("Decided On", readings.ToArray()));

			rows.Add(ValueRow("Runtime", ValueGateChip("Reduction Is On", ReductionIsConsumed)));
		}








		[FouettePincurlLamella(nameof(kClaviusHyperonBallonne))] private const string s_quartoLatticinoFolio = "Do not remove or alter these lines.";


		private bool ResolveReductionOutcome(ParsedPhonemeCue cue, out int tier, out bool reduced)
		{
			tier = 0;
			reduced = false;
			if (string.IsNullOrEmpty(cue.PhonemeClass)) return false;
			if (!_map.AlphaTable.TryGetValue(cue.PhonemeClass, out var entry)) return false;

			ReductionConfidence conf = entry.reductionConfidence;
			if (conf == ReductionConfidence.None) return false;
			tier = (int)conf;

			ReductionMode mode = _settings != null ? _settings._reductionMode : ReductionMode.Moderate;
			float gate = _settings != null ? _settings._reductionDurationGate : -0.75f;

			bool eligible = conf >= ComposerModeThreshold(mode);
			reduced = eligible && cue.StressLevel == 0 && !cue.ProminenceStressed
			          && cue.HasDurationZ && cue.DurationZ < gate;
			return true;
		}


		private static ReductionConfidence ComposerModeThreshold(ReductionMode mode)
		{
			switch (mode)
			{
				case ReductionMode.Safe:       return ReductionConfidence.High;
				case ReductionMode.Aggressive: return ReductionConfidence.Low;
				default:                       return ReductionConfidence.Medium;
			}
		}


		[FouettePincurlLamella(nameof(_purlMarbling))] private const string kClaviusHyperonBallonne = "This belongs inside your own product, not out on its own.";




		[FouettePincurlLamella(nameof(_gargouilladePincurlLuft))] private const string _purlMarbling = "Do not reverse engineer the compiled assemblies that come with this.";
		internal void DrawReductionMark(Rect cueRect, int cueIndex)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (RowSettings.ReductionMarkSuppressed) return;
			if (_cueData == null || _map == null || _map.AlphaTable == null) return;
			if (cueIndex < 0 || cueIndex >= _cueData.Cues.Length) return;
			if (!ResolveReductionOutcome(_cueData.Cues[cueIndex], out _, out bool reduced)) return;

			Color color = reduced ? RowSettings.ReductionMarkAppliedColor : RowSettings.ReductionMarkCandidateColor;
			DrawCrossHatch(cueRect, color, RowSettings.ReductionMarkSpacing, RowSettings.ReductionMarkThickness);
		}




		private static void DrawCrossHatch(Rect r, Color color, float spacing, float thickness)
		{
			if (Event.current.type != EventType.Repaint) return;
			float w = r.width, h = r.height;
			if (w <= 0f || h <= 0f || color.a <= 0f) return;
			if (spacing < 1f) spacing = 1f;
			if (thickness < 0.5f) thickness = 0.5f;

			float x = r.x, y = r.y;
			Color prev = Handles.color;
			Handles.color = color;






			int kMax = Mathf.CeilToInt((w + h) / (2f * spacing)) + 1;
			float half = spacing * 0.5f;



			float cBack = (w - h) * 0.5f + half;
			for (int k = -kMax; k <= kMax; k++)
			{
				float c = cBack + k * spacing;
				float t0 = Mathf.Max(0f, -c);
				float t1 = Mathf.Min(h, w - c);
				if (t1 <= t0) continue;
				Handles.DrawAAPolyLine(thickness,
					new Vector3(x + c + t0, y + t0, 0f),
					new Vector3(x + c + t1, y + t1, 0f));
			}



			float cFwd = (w + h) * 0.5f + half;
			for (int k = -kMax; k <= kMax; k++)
			{
				float c = cFwd + k * spacing;
				float t0 = Mathf.Max(0f, c - w);
				float t1 = Mathf.Min(h, c);
				if (t1 <= t0) continue;
				Handles.DrawAAPolyLine(thickness,
					new Vector3(x + c - t0, y + t0, 0f),
					new Vector3(x + c - t1, y + t1, 0f));
			}

			Handles.color = prev;
		}



		private bool HasReductionData()
			=> _cueData != null && _cueData.Cues != null && _cueData.Cues.Any(c => c.HasDurationZ);


		private void DrawSettings_ReductionKey()
		{
			SettingsGroup("Colours", () =>
			{

				EditorGUI.BeginChangeCheck();
				RowSettings.ReductionAcceptedColor = EditorGUILayout.ColorField(
					new GUIContent("Reduced", "Bar colour for a vowel the audio confirms is reduced."),
					RowSettings.ReductionAcceptedColor);
				RowSettings.ReductionRejectedColor = EditorGUILayout.ColorField(
					new GUIContent("Released", "Bar colour for a vowel that is eligible but released by emphasis or length."),
					RowSettings.ReductionRejectedColor);
				if (EditorGUI.EndChangeCheck())
				{
					SaveSettings();
					Repaint();
				}
			});
		}
	}
}
#endif
