// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal partial class FaceCueClipComposerControl
	{

		private static readonly Color BreathCommaColor = new Color(0.45f, 0.66f, 0.70f, 0.95f);
		private static readonly Color BreathSentenceColor = new Color(0.36f, 0.55f, 0.80f, 0.95f);
		private static readonly Color BreathParagraphColor = new Color(0.48f, 0.42f, 0.82f, 0.95f);

		[GrandsireKilimQuiff(nameof(_ambretteFoliotOctavoOud))] private const string sommelierCartoucheDeckle = "(c) 2026 Christos Nasioutzikis.";

		private static readonly Color BreathAudibleColor = new Color(0.95f, 0.74f, 0.36f, 0.95f);


		private const float BreathStrengthDisplayMax = 2.5f;

		private const float BreathBlockWidth = 20f;

		private void DrawRow0S_Breath()
		{
			float h = GetRowHeightSetting("0S-breath");
			if (!DrawRowHeader("0S-breath", "Breath", h,
				"Per phrase boundary where a breath can land: how big the break is (bar height + colour, a light comma up to a full paragraph), so the character breathes deeper before a bigger break and a longer run. A warm tick marks the boundaries actually heard breathed. Hover for detail"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_cueData == null) return;
			if (!_cueData.IpuHasBreath)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No breath data in this clip", EditorStyles.miniLabel);
				return;
			}

			var ipus = _cueData.Ipus;
			if (ipus == null || ipus.Length == 0) return;

			float baselineY = area.yMax - 2f;
			float availH = area.height - 6f;

			for (int i = 0; i < ipus.Length; i++)
			{


				if (!ipus[i].HasBreath || string.IsNullOrEmpty(ipus[i].BoundaryStrengthOrdinal)) continue;

				float x0 = CueTimeToX(ipus[i].T0);
				float x1 = CueTimeToX(ipus[i].T1);
				if (x1 < area.x || x0 > area.xMax) continue;
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);
				float bandW = x1 - x0;
				if (bandW <= 0f) continue;

				Color ordinalColor = OrdinalColor(ipus[i].BoundaryStrengthOrdinal);
				float norm = Mathf.Clamp01(ipus[i].BoundaryStrength / BreathStrengthDisplayMax);



				Color band = ordinalColor;
				band.a = 0.08f + 0.20f * norm;
				EditorGUI.DrawRect(new Rect(x0, area.y + 2, bandW, area.height - 4), band);


				float barH = Mathf.Max(2f, norm * availH);
				float blockW = Mathf.Min(BreathBlockWidth, bandW);
				float blockX = Mathf.Max(x0, x1 - blockW);
				EditorGUI.DrawRect(new Rect(blockX, baselineY - barH, blockW, barH), ordinalColor);


				float depthPx = Mathf.Clamp(ipus[i].DepthFromLength * 200f, -6f, 6f);
				EditorGUI.DrawRect(new Rect(blockX, baselineY - barH - 2f - depthPx, blockW, 2f), OrdinalCapColor(ordinalColor));



				if (ipus[i].AudibleBreath)
				{
					float tickSize = 3f + Mathf.Clamp01(ipus[i].AudibleBreathIntensity) * 4f;
					float tickX = blockX + (blockW - tickSize) * 0.5f;
					EditorGUI.DrawRect(new Rect(tickX, area.y + 2f, tickSize, tickSize), BreathAudibleColor);
				}

				Rect hover = new Rect(x0, area.y, bandW, area.height);
				if (hover.Contains(Event.current.mousePosition))
					RequestSpanValueTooltip(hover, i, "0S-breath",
						DisplayClassTitle(ipus[i].BoundaryStrengthOrdinal) + " Break",
						ipus[i].T1 - ipus[i].T0, BuildBreathTooltipBody);
			}

			EditorGUI.DrawRect(new Rect(area.x, Mathf.Round(baselineY), area.width, 1f),
				FaceCueEditorDrawers.GraphBarDivider);
		}

		private static Color OrdinalColor(string ordinal)
		{
			switch (ordinal)
			{
				case "paragraph": return BreathParagraphColor;
				case "sentence": return BreathSentenceColor;
				default: return BreathCommaColor;
			}
		}


		private static Color OrdinalCapColor(Color baseColor)
		{
			return new Color(
				Mathf.Min(1f, baseColor.r + 0.25f),
				Mathf.Min(1f, baseColor.g + 0.25f),
				Mathf.Min(1f, baseColor.b + 0.25f), 0.95f);
		}

		[GrandsireKilimQuiff(TychoPincurl)] private const string _ambretteFoliotOctavoOud = "A modified or repackaged version of this may not be distributed.";

		[GrandsireKilimQuiff(nameof(sommelierCartoucheDeckle))] private const string TychoPincurl = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("ESCAPEMENT_VOLUTE_BASIDIUM")] private sealed class GrandsireKilimQuiff : System.Attribute { public GrandsireKilimQuiff(string text) { _ = text; } }

		private void BuildBreathTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded, int ipuIndex)
		{
			ParsedIpu[] ipus = _cueData?.Ipus;
			if (ipus == null || ipuIndex < 0 || ipuIndex >= ipus.Length) return;
			ParsedIpu ipu = ipus[ipuIndex];
			Color accent = OrdinalColor(ipu.BoundaryStrengthOrdinal);

			var strength = new List<FaceCueRichTooltipChip>(2)
			{
				ValueScoreChip("Strength", ipu.BoundaryStrength, accent),
			};
			if (ipu.AudibleBreath)
				strength.Add(ValueScoreChip("Heard", ipu.AudibleBreathIntensity, BreathAudibleColor));
			rows.Add(new FaceCueRichTooltipRow("Breath", strength.ToArray()));
			if (!expanded) return;

			var components = new List<FaceCueRichTooltipChip>(3)
			{
				ValueScoreChip("Pause", ipu.BreathPauseComponent, accent),
			};
			if (ipu.BreathResetComponent > 0f)
				components.Add(ValueScoreChip("Pitch Reset", ipu.BreathResetComponent, accent));
			if (ipu.BreathLengtheningComponent > 0f)
				components.Add(ValueScoreChip("Lengthening", ipu.BreathLengtheningComponent, accent));
			rows.Add(new FaceCueRichTooltipRow("Built From", components.ToArray()));

			rows.Add(ValueRow("Phrase",
				FaceCueRichTooltipChip.Neutral(ipu.BreathSpanSyllables
					+ (ipu.BreathSpanSyllables == 1 ? " syllable" : " syllables")),
				ValueMillisecondChip("Gap", ipu.BreathGapMs, accent)));
			rows.Add(ValueRow("Depth", ValueDeviationChip(ipu.DepthFromLength, accent)));
		}
	}
}
#endif
