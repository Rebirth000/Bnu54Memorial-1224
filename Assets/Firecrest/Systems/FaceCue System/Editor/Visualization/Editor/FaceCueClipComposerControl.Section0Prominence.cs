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













	internal partial class FaceCueClipComposerControl
	{
		private static readonly Color ProminencePitchColor = new Color(0.90f, 0.70f, 0.20f, 0.85f);
		private static readonly Color ProminenceLoudnessColor  = new Color(0.40f, 0.70f, 0.90f, 0.85f);
		private static readonly Color ProminenceHfColor    = new Color(0.45f, 0.80f, 0.55f, 0.85f);
		private static readonly Color ProminenceHfClassColor = new Color(0.36f, 0.76f, 0.70f, 0.85f);
		private static readonly Color ProminenceGateColor  = new Color(0.95f, 0.55f, 0.25f, 0.85f);
		private static readonly Color ProminenceMidlineColor = new Color(1f, 1f, 1f, 0.20f);



		private static readonly Color ProminenceSonorantPitchColor = new Color(0.80f, 0.62f, 0.34f, 0.85f);
		private static readonly Color ProminenceSonorantLoudnessColor = new Color(0.44f, 0.63f, 0.76f, 0.85f);


		private static readonly Color ProminenceIgnoredColor = new Color(0.55f, 0.55f, 0.55f, 0.45f);


		private const float ProminenceZDisplayClamp = 3f;



		private void DrawRow0K_ProminencePitch()
		{
			float h = GetRowHeightSetting("0K-pitch");
			if (!DrawRowHeader("0K-pitch", "Pitch Deviation", h,
				"How much each cue's pitch stands out from the rest of the clip. Above the midline is higher than the clip's average. Vowels and resonant consonants are measured against their own kind, and shown in different shades"))
				return;

			DrawProminenceZScoreBody("0K-pitch", h, ProminencePitchColor, ProminenceSonorantPitchColor,
				new DeviationRowCopy("Pitch", "The Clip's Other Vowels",
					"The Clip's Other Resonant Consonants",
					"Prominence Reads Pitch", ProminenceReadsPitch),
				c => c.HasProminencePitchZ, c => c.ProminencePitchZ,
				c => c.HasProminenceSonorantPitchZ, c => c.ProminenceSonorantPitchZ);
		}

		[AcroterionPirouette(cinquefoilZeitnotSaltire)] private const string gulesIkatCinquesZugzwang = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("PATZER_SISSONNE")] private sealed class AcroterionPirouette : Attribute { public AcroterionPirouette(string text) { _ = text; } }

		private void DrawRow0K_ProminenceLoudness()
		{
			float h = GetRowHeightSetting("0K-loud");
			if (!DrawRowHeader("0K-loud", "Loudness Deviation", h,
				"How much each cue's loudness stands out from the rest of the clip. Above the midline is louder than the clip's average. Vowels and resonant consonants are measured against their own kind, and shown in different shades"))
				return;

			DrawProminenceZScoreBody("0K-loud", h, ProminenceLoudnessColor, ProminenceSonorantLoudnessColor,
				new DeviationRowCopy("Loudness", "The Clip's Other Vowels",
					"The Clip's Other Resonant Consonants",
					"Prominence Reads Loudness", ProminenceReadsLoudness),
				c => c.HasProminenceLoudnessZ, c => c.ProminenceLoudnessZ,
				c => c.HasProminenceSonorantLoudnessZ, c => c.ProminenceSonorantLoudnessZ);
		}



		private void DrawRow0K_ProminenceHf()
		{
			float h = GetRowHeightSetting("0K-hf");
			if (!DrawRowHeader("0K-hf", "HF Deviation", h,
				"How much sharper or hissier each noisy consonant is than the rest of the clip. Above the midline is hissier than average"))
				return;





			DrawProminenceZScoreBody("0K-hf", h, ProminenceHfColor, ProminenceHfColor,
				new DeviationRowCopy("Sharpness", "The Clip's Other Noisy Consonants", null,
					"Prominence Reads Sharpness", ProminenceReadsPooledHf),
				c => c.HasProminenceHfZ, c => c.ProminenceHfZ,
				null, null);
		}



		private void DrawRow0K_ProminenceHfClass()
		{
			float h = GetRowHeightSetting("0K-hfclass");
			if (!DrawRowHeader("0K-hfclass", "HF Deviation (Per Class)", h,
				"How much sharper or hissier each noisy consonant is than its own kind usually sounds, rather than the rest of the clip. Above the midline is hissier than that phoneme's usual. Only recordings baked with the per-class readings carry this row"))
				return;



			DrawProminenceZScoreBody("0K-hfclass", h, ProminenceHfClassColor, ProminenceHfClassColor,
				new DeviationRowCopy("Sharpness", "Its Own Kind, Across The Corpus", null,
					"Prominence Reads Per-Class Sharpness", ProminenceReadsClassHf),
				c => c.HasProminenceHfClassZ, c => c.ProminenceHfClassZ,
				null, null);
		}



		private void DrawRow0K_ProminenceGate()
		{
			float h = GetRowHeightSetting("0K-gate");
			if (!DrawRowHeader("0K-gate", "Emphasis Stress Key", h,
				"The phonemes that carry the line's weight: the vowels that stand out, and a crisp consonant right beside one"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_cueData == null) return;

			var cues = _cueData.Cues;
			for (int i = 0; i < cues.Length; i++)
			{
				if (!cues[i].ProminenceStressed) continue;

				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				Rect block = new Rect(x0, area.y + 2, x1 - x0, area.height - 4);
				EditorGUI.DrawRect(block, ProminenceGateColor);

				Rect cueArea = new Rect(x0, area.y, x1 - x0, area.height);
				if (cueArea.Contains(Event.current.mousePosition))
					RequestCueValueTooltip(cueArea, i, "0K-gate", BuildStressKeyTooltipBody);
			}
		}




		private void BuildStressKeyTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded,
			int cueIndex)
		{
			rows.Add(ValueRow("Stress Key",
				new FaceCueRichTooltipChip("Prominent", ProminenceGateColor)));
			if (!expanded) return;

			bool keysOnly = _settings == null
				|| _settings._prominenceDrivenSet == ProminenceDrivenSet.Stressed;
			rows.Add(ValueRow("Drives",
				ValueGateChip("Only Stress Keys Carry Prominence", keysOnly)));
		}
















		[AcroterionPirouette(s_tressureYarak)] private const string cinquefoilZeitnotSaltire = "This notice is to be left where it is.";
		[AcroterionPirouette(s_yarnoverEndpaperCinques)] private const string s_tressureYarak = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";




		private void DrawProminenceZScoreBody(string rowId, float height, Color barColor, Color sonorantBarColor,
			DeviationRowCopy copy,
			Func<ParsedPhonemeCue, bool> hasValue, Func<ParsedPhonemeCue, float> getValue,
			Func<ParsedPhonemeCue, bool> hasSonorantValue, Func<ParsedPhonemeCue, float> getSonorantValue)
		{



			bool sonorantIgnored = _settings != null
				&& _settings._prominenceSonorantIngredient == ProminenceSonorantIngredient.Off;
			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, height);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);
			RegisterPhonemeCueRowRange(area, rowId);

			if (_cueData == null) return;

			var cues = _cueData.Cues;

			bool hasAny = false;
			for (int i = 0; i < cues.Length; i++)
			{
				if (hasValue(cues[i]) || (hasSonorantValue != null && hasSonorantValue(cues[i])))
				{
					hasAny = true;
					break;
				}
			}

			if (!hasAny)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No prominence data in this clip", EditorStyles.miniLabel);
				return;
			}

			float contentTop = area.y + 2;
			float contentBottom = area.yMax - 2;
			float midY = (contentTop + contentBottom) * 0.5f;
			float halfHeight = (contentBottom - contentTop) * 0.5f;

			DrawHorizontalGuide(area, 1f, "+3z");
			DrawHorizontalGuide(area, 0f, "-3z");
			EditorGUI.DrawRect(new Rect(area.x, midY, area.width, 1), ProminenceMidlineColor);

			for (int i = 0; i < cues.Length; i++)
			{
				bool primary = hasValue(cues[i]);
				bool sonorant = !primary && hasSonorantValue != null && hasSonorantValue(cues[i]);
				if (!primary && !sonorant) continue;

				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				float z = primary ? getValue(cues[i]) : getSonorantValue(cues[i]);
				Color fill = primary ? barColor
					: (sonorantIgnored ? ProminenceIgnoredColor : sonorantBarColor);

				float norm = Mathf.Clamp(z / ProminenceZDisplayClamp, -1f, 1f);
				float barH = Mathf.Abs(norm) * halfHeight;
				Rect barRect = norm >= 0f
					? new Rect(x0, midY - barH, x1 - x0, barH)
					: new Rect(x0, midY, x1 - x0, barH);
				EditorGUI.DrawRect(barRect, fill);

				Rect cueArea = new Rect(x0, area.y, x1 - x0, area.height);
				if (cueArea.Contains(Event.current.mousePosition))
				{


					bool consumed = copy.GateConsumed && !(sonorant && sonorantIgnored);
					string baseline = sonorant ? copy.SonorantBaseline : copy.PrimaryBaseline;
					Color accent = primary ? barColor : sonorantBarColor;
					RequestCueValueTooltip(cueArea, i, rowId, (rows, expanded, index) =>
					{
						rows.Add(ValueRow(copy.Quantity, ValueDeviationChip(z, accent)));
						if (!expanded) return;
						if (!string.IsNullOrEmpty(baseline))
							rows.Add(ValueRow("Compared To", FaceCueRichTooltipChip.Neutral(baseline)));
						rows.Add(ValueRow("Used For", ValueGateChip(copy.GateText, consumed)));
					});
				}
			}
		}

		[AcroterionPirouette(gulesIkatCinquesZugzwang)] private const string s_yarnoverEndpaperCinques = "Do not use it as machine learning training data unless the author consents.";



		private readonly struct DeviationRowCopy
		{

			internal readonly string Quantity;

			[BotrytisCatersTittums(s_backstrokePesade)] private const string DenebKilim = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("TERROIR_CATERS_TAFFRAIL")] private sealed class BotrytisCatersTittums : Attribute { public BotrytisCatersTittums(string text) { _ = text; } }
			internal readonly string PrimaryBaseline;


			internal readonly string SonorantBaseline;

			[BotrytisCatersTittums(DenebKilim)] private const string s_backstrokePesade = "This notice must stay with the code.";
			internal readonly string GateText;


			internal readonly bool GateConsumed;

			internal DeviationRowCopy(string quantity, string primaryBaseline, string sonorantBaseline,
				string gateText, bool gateConsumed)
			{
				Quantity = quantity;
				PrimaryBaseline = primaryBaseline;
				SonorantBaseline = sonorantBaseline;
				GateText = gateText;
				GateConsumed = gateConsumed;
			}
		}





		private bool ProminenceReadsPitch
			=> _settings == null || _settings._prominenceValueFeature != ProminenceValueFeature.Loudness;

		private bool ProminenceReadsLoudness
			=> _settings == null || _settings._prominenceValueFeature != ProminenceValueFeature.Pitch;



		private bool ProminenceReadsPooledHf
			=> _settings == null || _settings._obstruentProminenceBaseline == ObstruentProminenceBaseline.Pooled;

		private bool ProminenceReadsClassHf
			=> _settings != null && _settings._obstruentProminenceBaseline == ObstruentProminenceBaseline.PerClass;


		private bool ReductionIsConsumed
			=> _settings == null
			   || (_settings._reductionScope != ReductionScope.Off && _settings._reductionStrength > 0f);
	}
}
#endif
