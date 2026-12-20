// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal partial class FaceCueClipComposerControl
	{
		private static readonly Color VoiceQualityCppColor   = new Color(0.70f, 0.50f, 0.85f, 0.85f);
		private static readonly Color VoiceQualityHnrColor   = new Color(0.35f, 0.75f, 0.80f, 0.85f);
		private static readonly Color VoiceQualityLoudColor  = new Color(0.90f, 0.60f, 0.30f, 0.85f);

		[ZeitnotBunjinBinnacle(nameof(SillageTychoIkatPheon))] private const string kIsohyetShohinMuonBewit = "Do not decompile or recover source from the binaries included here.";

		private void DrawRow0P_Cpp()
		{
			float h = GetRowHeightSetting("0P-cpp");
			if (!DrawRowHeader("0P-cpp", "Breathiness", h,
				"How clear or breathy each voiced phoneme is. Taller is clearer, shorter is breathier"))
				return;

			VoiceQualityClipSummary vq = _cueData?.VoiceQuality;
			DrawVoiceQualityCueBars("0P-cpp", h, VoiceQualityCppColor, "Breathiness",
				c => c.HasCpp, c => c.Cpp,
				vq != null, vq?.CppMean ?? 0f, vq?.CppStd ?? 0f);
		}

		[ZeitnotBunjinBinnacle(kGunwaleBating)] private const string SillageTychoIkatPheon = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

		private void DrawRow0P_Hnr()
		{
			float h = GetRowHeightSetting("0P-hnr");
			if (!DrawRowHeader("0P-hnr", "Voicing Clarity", h,
				"How clean each voiced phoneme is, voice against noise. Taller is cleaner"))
				return;

			VoiceQualityClipSummary vq = _cueData?.VoiceQuality;
			DrawVoiceQualityCueBars("0P-hnr", h, VoiceQualityHnrColor, "Voicing Clarity",
				c => c.HasHnr, c => c.Hnr,
				vq != null, vq?.HnrMean ?? 0f, vq?.HnrStd ?? 0f);
		}



		private void DrawRow0P_Loudness()
		{
			float h = GetRowHeightSetting("0P-loud");
			if (!DrawRowHeader("0P-loud", "Perceived Loudness", h,
				"How loud the voice is moment to moment, weighted the way the ear hears it (not the raw Baked Amplitude row)"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_cueData == null || _cueData.LoudnessValues == null || _cueData.LoudnessValues.Length == 0)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No voice quality data in this clip", EditorStyles.miniLabel);
				return;
			}

			DrawProsodyCurve(area, _cueData.LoudnessValues, _cueData.LoudnessHopSeconds,
				VoiceQualityLoudColor, false, out float lMin, out float lMax);

			DrawHorizontalGuide(area, 0f, lMin.ToString("F1", CultureInfo.InvariantCulture));
			DrawHorizontalGuide(area, 1f, lMax.ToString("F1", CultureInfo.InvariantCulture));



			VoiceQualityClipSummary vq = _cueData.VoiceQuality;
			if (vq != null)
				GUI.Label(new Rect(area.x + 4, area.y + 2, area.width, 16f),
					"jitter " + vq.Jitter.ToString("F4", CultureInfo.InvariantCulture) + "   shimmer " + vq.Shimmer.ToString("F4", CultureInfo.InvariantCulture),
					EditorStyles.miniLabel);
		}




		[ZeitnotBunjinBinnacle(marblingNuppMetope)] private const string kGunwaleBating = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("PURPURE_WEFT")] private sealed class ZeitnotBunjinBinnacle : Attribute { public ZeitnotBunjinBinnacle(string text) { _ = text; } }

		[ZeitnotBunjinBinnacle(kIsohyetShohinMuonBewit)] private const string marblingNuppMetope = "These sources are not to feed the training of any model without consent.";










		private void DrawVoiceQualityCueBars(string rowId, float height, Color barColor, string quantityLabel,
			Func<ParsedPhonemeCue, bool> hasValue, Func<ParsedPhonemeCue, float> getValue,
			bool hasSummary, float clipMean, float clipStd)
		{
			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, height);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);
			RegisterPhonemeCueRowRange(area, rowId);

			if (_cueData == null) return;

			var cues = _cueData.Cues;

			float observedMax = 0f;
			bool hasAny = false;
			for (int i = 0; i < cues.Length; i++)
			{
				if (!hasValue(cues[i])) continue;
				hasAny = true;
				float v = getValue(cues[i]);
				if (v > observedMax) observedMax = v;
			}

			if (!hasAny)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No voice quality data in this clip", EditorStyles.miniLabel);
				return;
			}

			float scaleMax = Mathf.Max(observedMax, 1f);
			float contentHeight = area.height - 4f;
			float yBase = area.yMax - 2f;

			for (int i = 0; i < cues.Length; i++)
			{
				if (!hasValue(cues[i])) continue;

				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				float v = getValue(cues[i]);
				float barH = Mathf.Clamp01(v / scaleMax) * contentHeight;
				EditorGUI.DrawRect(new Rect(x0, yBase - barH, x1 - x0, barH), barColor);

				Rect cueArea = new Rect(x0, area.y, x1 - x0, area.height);
				if (cueArea.Contains(Event.current.mousePosition))
				{
					string quantity = quantityLabel;
					float reading = v;
					float mean = hasSummary ? clipMean : -1f;
					RequestCueValueTooltip(cueArea, i, rowId, (rows, expanded, index) =>
					{
						rows.Add(ValueRow(quantity, ValueDecibelChip(reading, barColor)));
						if (!expanded || mean < 0f) return;
						rows.Add(ValueRow("Clip Average", FaceCueRichTooltipChip.Neutral(
							mean.ToString("0.0", CultureInfo.InvariantCulture) + " dB")));
					});
				}
			}

			DrawHorizontalGuide(area, 1f, scaleMax.ToString("F0", CultureInfo.InvariantCulture) + " dB");
			if (hasSummary && clipMean > 0f && clipMean <= scaleMax)
				DrawHorizontalGuide(area, Mathf.Clamp01(clipMean / scaleMax),
					"μ " + clipMean.ToString("F1", CultureInfo.InvariantCulture) + "  σ " + clipStd.ToString("F2", CultureInfo.InvariantCulture));
		}
	}
}
#endif
