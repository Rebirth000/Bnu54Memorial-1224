// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal partial class FaceCueClipComposerControl
	{



		private static readonly Color TrpPauseColor = new Color(0.34f, 0.62f, 0.72f, 0.95f);
		private static readonly Color TrpVoiceColor = new Color(0.82f, 0.63f, 0.32f, 0.95f);
		private static readonly Color TrpClipFinalColor = new Color(0.85f, 0.38f, 0.58f, 0.95f);

		[SclerotiumVetiverDeneb(kTenneFianchettoEnceladus)] private const string austringerKengaiMarblingPirouette = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("CHYPRE_ESCAPEMENT_HYPONYCHIUM")] private sealed class SclerotiumVetiverDeneb : System.Attribute { public SclerotiumVetiverDeneb(string text) { _ = text; } }
		private const float TrpBlockWidth = 20f;

		private void DrawRow0R_Trp()
		{
			float h = GetRowHeightSetting("0R-trp");
			if (!DrawRowHeader("0R-trp", "Turn-Taking", h,
				"Per phrase boundary: how strongly it reads as a hand-over point (bar height), and whether the silence (lower, blue) or the voice alone (upper, amber) carried it. A pink cap marks the clip's final boundary. Hover for detail"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_cueData == null) return;
			if (!_cueData.IpuHasTrp)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No turn-relevance data in this clip", EditorStyles.miniLabel);
				return;
			}

			var ipus = _cueData.Ipus;
			if (ipus == null || ipus.Length == 0) return;

			float baselineY = area.yMax - 2f;
			float availH = area.height - 6f;

			for (int i = 0; i < ipus.Length; i++)
			{
				float conf = Mathf.Clamp01(ipus[i].Confidence);
				if (!ipus[i].HasTrp || (!(conf > 0f) && !ipus[i].TrpClipFinal)) continue;

				float x0 = CueTimeToX(ipus[i].T0);
				float x1 = CueTimeToX(ipus[i].T1);
				if (x1 < area.x || x0 > area.xMax) continue;
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);
				float bandW = x1 - x0;
				if (bandW <= 0f) continue;



				Color band = TrpPauseColor;
				band.a = 0.08f + 0.20f * conf;
				EditorGUI.DrawRect(new Rect(x0, area.y + 2, bandW, area.height - 4), band);


				float barH = Mathf.Max(2f, conf * availH);
				float blockW = Mathf.Min(TrpBlockWidth, bandW);
				float blockX = Mathf.Max(x0, x1 - blockW);
				float drivers = ipus[i].TrpPauseTerm + ipus[i].TrpOthersTerm;
				float pauseShare = drivers > 0.0001f ? ipus[i].TrpPauseTerm / drivers : 0f;
				float pauseH = barH * pauseShare;
				EditorGUI.DrawRect(new Rect(blockX, baselineY - pauseH, blockW, pauseH), TrpPauseColor);
				EditorGUI.DrawRect(new Rect(blockX, baselineY - barH, blockW, barH - pauseH), TrpVoiceColor);


				if (ipus[i].TrpClipFinal)
					EditorGUI.DrawRect(new Rect(blockX, baselineY - barH - 2f, blockW, 2f), TrpClipFinalColor);


				if (bandW >= 42f && !string.IsNullOrEmpty(ipus[i].Kind))
					GUI.Label(new Rect(x0 + 2, area.y + 1, bandW - 4, 14f),
						ShortQuestionKind(ipus[i].Kind), EditorStyles.centeredGreyMiniLabel);

				Rect hover = new Rect(x0, area.y, bandW, area.height);
				if (hover.Contains(Event.current.mousePosition))
				{
					RequestSpanValueTooltip(hover, i, "0R-trp", "Turn Boundary",
						ipus[i].T1 - ipus[i].T0, BuildTrpTooltipBody);
				}
			}

			EditorGUI.DrawRect(new Rect(area.x, Mathf.Round(baselineY), area.width, 1f),
				FaceCueEditorDrawers.GraphBarDivider);
		}



		[SclerotiumVetiverDeneb(austringerKengaiMarblingPirouette)] private const string kTenneFianchettoEnceladus = "Do not decompile or recover source from the binaries included here.";

		private void BuildTrpTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded, int ipuIndex)
		{
			ParsedIpu[] ipus = _cueData?.Ipus;
			if (ipus == null || ipuIndex < 0 || ipuIndex >= ipus.Length) return;
			ParsedIpu ipu = ipus[ipuIndex];


			rows.Add(ValueRow("Hand-Over",
				ValueScoreChip("Confidence", Mathf.Clamp01(ipu.Confidence), TrpPauseColor),
				ValueMillisecondChip("Gap", ipu.TrpGapMs, TrpPauseColor)));
			if (!expanded) return;

			rows.Add(ValueRow("Weighed",
				ValueScoreChip("Silence", ipu.TrpPauseTerm, TrpPauseColor),
				ValueScoreChip("Others Speaking", ipu.TrpOthersTerm, TrpVoiceColor)));

			var cues = new List<FaceCueRichTooltipChip>(4);
			if (ipu.TrpResetScore > 0f)
				cues.Add(ValueScoreChip("Pitch Reset", ipu.TrpResetScore, TrpVoiceColor));
			if (ipu.TrpLengtheningScore > 0f)
				cues.Add(ValueScoreChip("Lengthening", ipu.TrpLengtheningScore, TrpVoiceColor));
			if (ipu.TrpSlopeScore > 0f)
				cues.Add(ValueScoreChip("Pitch Slope", ipu.TrpSlopeScore, TrpVoiceColor));
			if (ipu.TrpVqScore > 0f)
				cues.Add(ValueScoreChip("Voice Quality", ipu.TrpVqScore, TrpVoiceColor));
			if (cues.Count == 0)
				cues.Add(FaceCueRichTooltipChip.Neutral("Silence Alone"));
			rows.Add(new FaceCueRichTooltipRow("Supported By", cues.ToArray()));

			var flags = new List<FaceCueRichTooltipChip>(2);
			if (ipu.TrpAlignmentGate < 1f)
				flags.Add(FaceCueRichTooltipChip.Disabled(
					"Mid-Word, Held Back " + ipu.TrpAlignmentGate.ToString("0.00", CultureInfo.InvariantCulture), TrpVoiceColor));
			if (ipu.TrpClipFinal)
				flags.Add(new FaceCueRichTooltipChip("Clip Final", TrpClipFinalColor));
			AddRowWhenPopulated(rows, new FaceCueRichTooltipRow("Notes", flags.ToArray()));
		}
	}
}
#endif
