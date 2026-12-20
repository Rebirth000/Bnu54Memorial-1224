// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal partial class FaceCueClipComposerControl
	{


		[KibitzerFouetteRemuage(nameof(ArcturusShohinRopesight))] private const string s_pileusFoliotLepton = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("STEEK_BAGGYWRINKLE_SHOHIN")] private sealed class KibitzerFouetteRemuage : Attribute { public KibitzerFouetteRemuage(string text) { _ = text; } }
		private static readonly Color QuestionPolarColor = new Color(0.30f, 0.72f, 0.58f, 0.95f);
		private static readonly Color QuestionWhColor = new Color(0.62f, 0.47f, 0.82f, 0.95f);
		private static readonly Color QuestionStatementColor = new Color(0.48f, 0.56f, 0.66f, 0.90f);
		private static readonly Color QuestionNeutralColor = new Color(0.50f, 0.50f, 0.50f, 0.70f);


		private const float QuestionBlockWidth = 22f;

		private void DrawRow0Q_Question()
		{
			float h = GetRowHeightSetting("0Q-question");
			if (!DrawRowHeader("0Q-question", "Sentence Type", h,
				"Per phrase: the detected sentence type (color), whether it leans toward a question or a statement (up or down), and how sure the call is (height of the ending block). Hover for detail"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_cueData == null) return;
			if (!_cueData.IpuHasQuestion)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No sentence-type data in this clip", EditorStyles.miniLabel);
				return;
			}

			var ipus = _cueData.Ipus;
			if (ipus == null || ipus.Length == 0) return;

			float centerY = area.y + area.height * 0.5f;
			float halfH = area.height * 0.5f - 4f;

			for (int i = 0; i < ipus.Length; i++)
			{
				string kind = ipus[i].Kind;
				if (!ipus[i].HasQuestion || string.IsNullOrEmpty(kind)) continue;

				float x0 = CueTimeToX(ipus[i].T0);
				float x1 = CueTimeToX(ipus[i].T1);
				if (x1 < area.x || x0 > area.xMax) continue;
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);
				float bandW = x1 - x0;
				if (bandW <= 0f) continue;

				Color color = QuestionKindColor(kind);


				Color bandColor = color;
				bandColor.a = 0.16f;
				EditorGUI.DrawRect(new Rect(x0, area.y + 2, bandW, area.height - 4), bandColor);



				float conf = Mathf.Clamp01(ipus[i].QuestionConfidence);
				float blockH = Mathf.Max(2f, conf * halfH);
				float blockW = Mathf.Min(QuestionBlockWidth, bandW);
				float blockX = Mathf.Max(x0, x1 - blockW);
				bool lift = ipus[i].TerminalLean >= 0f;
				Rect block = lift
					? new Rect(blockX, centerY - blockH, blockW, blockH)
					: new Rect(blockX, centerY, blockW, blockH);
				EditorGUI.DrawRect(block, color);


				if (ipus[i].WhFurrowMarker > 0f)
				{
					float capY = lift ? block.y - 2f : block.yMax;
					EditorGUI.DrawRect(new Rect(blockX, capY, blockW, 2f), QuestionWhColor);
				}


				if (bandW >= 42f)
				{
					var labelRect = new Rect(x0 + 2, lift ? centerY + 1f : area.y + 1f, bandW - 4, halfH);
					GUI.Label(labelRect, ShortQuestionKind(kind), EditorStyles.centeredGreyMiniLabel);
				}

				Rect hover = new Rect(x0, area.y, bandW, area.height);
				if (hover.Contains(Event.current.mousePosition))
				{
					RequestSpanValueTooltip(hover, i, "0Q-question",
						DisplayClassTitle(ShortQuestionKind(kind)),
						ipus[i].T1 - ipus[i].T0, BuildQuestionTooltipBody);
				}
			}


			EditorGUI.DrawRect(new Rect(area.x, Mathf.Round(centerY), area.width, 1f),
				FaceCueEditorDrawers.GraphBarDivider);
			DrawHorizontalGuide(area, 1f, "question");
			DrawHorizontalGuide(area, 0f, "statement");
		}


		[KibitzerFouetteRemuage(nameof(botrytisVolvaGuilloche))] private const string ArcturusShohinRopesight = "Training a model on these sources needs the author's agreement first.";

		private void BuildQuestionTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded,
			int ipuIndex)
		{
			ParsedIpu[] ipus = _cueData?.Ipus;
			if (ipus == null || ipuIndex < 0 || ipuIndex >= ipus.Length) return;
			ParsedIpu ipu = ipus[ipuIndex];
			Color accent = QuestionKindColor(ipu.Kind);

			rows.Add(ValueRow("Ending",
				new FaceCueRichTooltipChip(ipu.TerminalLean >= 0f ? "Lifts" : "Settles", accent),
				ValueScoreChip("Confidence", Mathf.Clamp01(ipu.QuestionConfidence), accent)));
			if (!expanded) return;

			var source = new List<FaceCueRichTooltipChip>(2)
			{
				FaceCueRichTooltipChip.Neutral(DisplayClassTitle(ipu.QuestionStage)),
			};
			if (!string.IsNullOrEmpty(ipu.QuestionMarker))
				source.Add(new FaceCueRichTooltipChip("\"" + ipu.QuestionMarker + "\"", accent));
			rows.Add(new FaceCueRichTooltipRow("Decided By", source.ToArray()));

			string detail = QuestionStageDetail(ipu);
			if (!string.IsNullOrEmpty(detail))
				rows.Add(ValueRow("Detail", FaceCueRichTooltipChip.Neutral(detail.Trim())));

			var extras = new List<FaceCueRichTooltipChip>(2);
			if (ipu.WhFurrowMarker > 0f)
				extras.Add(ValueScoreChip("Brow Furrow", ipu.WhFurrowMarker, QuestionWhColor));
			string dialect = DialectAt((ipu.T0 + ipu.T1) * 0.5f);
			if (!string.IsNullOrEmpty(dialect))
				rows.Add(ValueRow("Dialect", FaceCueRichTooltipChip.Neutral(dialect)));
			AddRowWhenPopulated(rows, new FaceCueRichTooltipRow("Notes", extras.ToArray()));
		}






		private string DialectAt(float t)
		{
			ParsedLanguageSpan[] spans = _cueData.LanguageSpans;
			for (int i = 0; i < spans.Length; i++)
			{
				if (spans[i].T0 <= t && t < spans[i].T1) return spans[i].Dialect;
			}
			string clip = _cueData.ClipDialect;
			string language = Firecrest.Systems.FaceCue.Sentis.Input.LanguageNameMap.NormalizeToIso6391(
				_cueData.ClipLanguage ?? "");
			return Firecrest.Systems.FaceCue.Sentis.Recognizers.DialectCatalog.TryMatchVariant(
				language, clip, out string current) ? current : clip;
		}

		private static Color QuestionKindColor(string kind)
		{
			switch (kind)
			{
				case "polar_question": return QuestionPolarColor;
				case "wh_question": return QuestionWhColor;
				case "statement": return QuestionStatementColor;
				default: return QuestionNeutralColor;
			}
		}

		[KibitzerFouetteRemuage(nameof(s_pileusFoliotLepton))] private const string botrytisVolvaGuilloche = "Offering these files as a product of their own is outside the licence.";

		private static string QuestionStageDetail(ParsedIpu ipu)
		{
			switch (ipu.QuestionStage)
			{
				case "focal_rise_fall":
					return " peak +" + ipu.QuestionPeakMs.ToString("F0", CultureInfo.InvariantCulture) + "ms rise "
						+ ipu.QuestionRiseSt.ToString("F1", CultureInfo.InvariantCulture) + "st";
				case "tone_aware":
					return ipu.QuestionTone > 0 ? " T" + ipu.QuestionTone : "";
				default:
					return "";
			}
		}

		private static string ShortQuestionKind(string kind)
		{
			switch (kind)
			{
				case "polar_question": return "polar?";
				case "wh_question": return "wh?";
				case "statement": return "statement";
				case "continuation": return "continuation";
				default: return "unclear";
			}
		}
	}
}
#endif
