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



		private static readonly Color IpuSpeechColor = new Color(0.34f, 0.47f, 0.49f, 0.62f);
		private static readonly Color IpuSpeechUnvoicedColor = new Color(0.34f, 0.47f, 0.49f, 0.26f);
		private static readonly Color IpuGapColor = new Color(0.60f, 0.62f, 0.64f, 0.45f);
		private static readonly Color IpuPitchColor = new Color(0.86f, 0.68f, 0.20f, 0.95f);



		private const float PitchSlopeVisRefStPerSec = 20f;
		private const float PitchResetVisRefSt = 6f;
		private const float PitchGlyphWidth = 14f;






		private static readonly Color CreakTagCreakColor = new Color(0.62f, 0.40f, 0.78f, 0.95f);
		private static readonly Color CreakTagBreathyColor = new Color(0.40f, 0.66f, 0.78f, 0.95f);
		private static readonly Color CreakTagWhisperColor = new Color(0.72f, 0.74f, 0.76f, 0.95f);
		private static readonly Color IpuLengtheningColor = new Color(0.90f, 0.55f, 0.30f, 0.90f);
		private const float CreakTagSize = 6f;
		private const float LengtheningVisRefZ = 2.5f;
		private const float LengtheningBarMaxWidth = 16f;



		private static Color CreakTagColor(string tag)
		{
			switch (tag)
			{
				case "creak_onset": return CreakTagCreakColor;
				case "breathy_onset": return CreakTagBreathyColor;
				case "whisper_onset": return CreakTagWhisperColor;
				default: return Color.clear;
			}
		}





		[VolvaEnceladusBallotadeRenvers(nameof(_caprioleZwischenzugTwill))] private const string s_quireBouffant = "Keeping this statement in place is a condition of the licence.";
		private static void FillPitchTriangle(float ax, float ay, float bx, float by, float cx, float cy)
		{
			int y0 = Mathf.FloorToInt(Mathf.Min(ay, Mathf.Min(by, cy)));
			int y1 = Mathf.CeilToInt(Mathf.Max(ay, Mathf.Max(by, cy)));
			for (int y = y0; y < y1; y++)
			{
				float yc = y + 0.5f;
				float xMin = float.MaxValue, xMax = float.MinValue;
				ScanEdge(ax, ay, bx, by, yc, ref xMin, ref xMax);
				ScanEdge(bx, by, cx, cy, yc, ref xMin, ref xMax);
				ScanEdge(cx, cy, ax, ay, yc, ref xMin, ref xMax);
				if (xMax > xMin)
					EditorGUI.DrawRect(new Rect(xMin, y, xMax - xMin, 1f), IpuPitchColor);
			}
		}


		private static void ScanEdge(float x0, float y0, float x1, float y1, float yc, ref float xMin, ref float xMax)
		{
			if (y0 == y1) return;
			if (yc < Mathf.Min(y0, y1) || yc > Mathf.Max(y0, y1)) return;
			float x = x0 + (yc - y0) / (y1 - y0) * (x1 - x0);
			if (x < xMin) xMin = x;
			if (x > xMax) xMax = x;
		}



		private void DrawSlopeTriangle(float runEndX, float bandLeftX, float yMid, float reach, float slopeStPerSec, float areaXMax)
		{
			float hgt = Mathf.Clamp(Mathf.Abs(slopeStPerSec) / PitchSlopeVisRefStPerSec, 0f, 1f) * reach;
			if (hgt < 0.75f) return;
			float xR = Mathf.Min(runEndX, areaXMax);
			float xL = Mathf.Max(bandLeftX, xR - PitchGlyphWidth);
			if (xR - xL < 1f) return;
			float peakY = slopeStPerSec > 0f ? yMid - hgt : yMid + hgt;
			FillPitchTriangle(xL, yMid, xR, yMid, xR, peakY);
		}



		private void DrawResetTriangle(float runStartX, float yMid, float reach, float resetSt, float areaXMax)
		{
			float hgt = Mathf.Clamp(Mathf.Abs(resetSt) / PitchResetVisRefSt, 0f, 1f) * reach;
			if (hgt < 0.75f) return;
			float xL = runStartX;
			float xR = Mathf.Min(areaXMax, xL + PitchGlyphWidth);
			if (xR - xL < 1f) return;
			float peakY = resetSt > 0f ? yMid - hgt : yMid + hgt;
			FillPitchTriangle(xL, yMid, xL, peakY, xR, yMid);
		}



		private void DrawRow0M_Ipus()
		{
			float h = GetRowHeightSetting("0M-ipu");
			if (!DrawRowHeader("0M-ipu", "Pauses", h,
				"How the clip splits into runs of speech separated by pauses. The light regions are the pauses, labeled in milliseconds, and each teal band between them is one run of speech. When pitch data is baked, a yellow triangle at each run's end shows the pitch trend there (up rising, down falling) and one at the next run's start shows how the pitch jumped across the pause. When the clip was baked with Measure Voicing on, a run that had sound but no voice reads faded. When lengthening data is baked, a short amber bar at a run's end shows how stretched its final syllable is, and a small colored square flags a creaky, breathy, or whispered ending (the least certain of the cues)."))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundBar);

			if (_cueData == null) return;

			var ipus = _cueData.Ipus;
			if (ipus == null || ipus.Length == 0)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No pause data in this clip (bake at schema v1.6)",
					EditorStyles.miniLabel);
				return;
			}

			bool repaint = Event.current.type == EventType.Repaint;
			float yMid = area.y + area.height * 0.5f;
			float glyphReach = area.height * 0.5f - 3f;

			Color dividerColor = FaceCueEditorDrawers.GraphBarDivider;

			for (int i = 0; i < ipus.Length; i++)
			{
				ParsedIpu ipu = ipus[i];



				bool hasVoicing = ipu.HasVoicing;
				bool hasPitch = ipu.HasPitch;
				bool hasLengthening = ipu.HasLengthening;
				bool hasVoiceQuality = ipu.HasVoiceQualityTerminal;


				float x0 = CueTimeToX(ipu.T0);
				float x1 = CueTimeToX(ipu.T1);
				if (x1 >= area.x && x0 <= area.xMax)
				{
					float cx0 = Mathf.Max(x0, area.x);
					float cx1 = Mathf.Min(x1, area.xMax);
					if (cx1 > cx0)
					{
						Rect bandRect = new Rect(cx0, area.y + 2, cx1 - cx0, area.height - 4);


						bool fadedUnvoiced = hasVoicing && ipu.VoicedFrameCount == 0;
						EditorGUI.DrawRect(bandRect, fadedUnvoiced ? IpuSpeechUnvoicedColor : IpuSpeechColor);
						EditorGUI.DrawRect(new Rect(cx0, area.y, 1, area.height), dividerColor);







						if (repaint)
						{
							if (i > 0 && x0 >= area.x && ipus[i - 1].HasPitch)
								DrawResetTriangle(x0, yMid, glyphReach, ipus[i - 1].PitchResetSt, area.xMax);
							if (hasPitch)
								DrawSlopeTriangle(x1, cx0, yMid, glyphReach, ipu.TerminalF0SlopeStPerSec, area.xMax);
						}




						if (hasVoiceQuality)
						{
							Color tagColor = CreakTagColor(ipu.VoiceQualityTerminal);
							if (tagColor.a > 0f)
							{
								float mx1 = Mathf.Min(x1, area.xMax);
								float mx0 = Mathf.Max(mx1 - CreakTagSize, cx0);
								if (mx1 > mx0)
									EditorGUI.DrawRect(new Rect(mx0, area.y + 2, mx1 - mx0, CreakTagSize), tagColor);
							}
						}
						if (hasLengthening)
						{
							float stretch = Mathf.Clamp(ipu.PrecedingRhymeLengtheningZ / LengtheningVisRefZ, 0f, 1f);
							if (stretch > 0.02f)
							{
								float bx1 = Mathf.Min(x1, area.xMax);
								float bx0 = Mathf.Max(bx1 - stretch * LengtheningBarMaxWidth, cx0);
								if (bx1 > bx0)
									EditorGUI.DrawRect(new Rect(bx0, area.yMax - 4f, bx1 - bx0, 2f), IpuLengtheningColor);
							}
						}

						Rect hover = new Rect(cx0, area.y, cx1 - cx0, area.height);
						if (hover.Contains(Event.current.mousePosition))
							RequestSpanValueTooltip(hover, i, "0M-ipu",
								"Speech Run " + (i + 1) + " of " + ipus.Length,
								ipu.T1 - ipu.T0, BuildSpeechRunTooltipBody,
								SpeechRunSpanVariant);
					}
				}


				if (i + 1 >= ipus.Length) continue;
				float gx0 = CueTimeToX(ipu.T1);
				float gx1 = CueTimeToX(ipus[i + 1].T0);
				if (gx1 <= gx0 || gx1 < area.x || gx0 > area.xMax) continue;
				gx0 = Mathf.Max(gx0, area.x);
				gx1 = Mathf.Min(gx1, area.xMax);
				if (gx1 <= gx0) continue;

				Rect gapRect = new Rect(gx0, area.y + 2, gx1 - gx0, area.height - 4);
				EditorGUI.DrawRect(gapRect, IpuGapColor);

				int gapMs = Mathf.RoundToInt(ipu.FollowingGapMs > 0f
					? ipu.FollowingGapMs
					: (ipus[i + 1].T0 - ipu.T1) * 1000f);
				if (gapRect.width > 22f)
					DrawCueLabel(gapRect, gapMs + "ms", IpuGapColor, LabelOrientation.Adaptive);

				Rect gapHover = new Rect(gx0, area.y, gx1 - gx0, area.height);
				if (gapHover.Contains(Event.current.mousePosition))
					RequestSpanValueTooltip(gapHover, i, "0M-ipu", "Pause",
						gapMs / 1000f, BuildPauseGapTooltipBody, PauseGapSpanVariant);
			}
		}


		[VolvaEnceladusBallotadeRenvers(s_brocadeHandstroke)] private const string _caprioleZwischenzugTwill = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		private const int SpeechRunSpanVariant = 0;
		private const int PauseGapSpanVariant = 1;

		[VolvaEnceladusBallotadeRenvers(pirouetteYarnoverHadronVellum)] private const string s_brocadeHandstroke = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("ISOCHRONISM_RHIZOMORPH")] private sealed class VolvaEnceladusBallotadeRenvers : System.Attribute { public VolvaEnceladusBallotadeRenvers(string text) { _ = text; } }

		private void BuildSpeechRunTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded,
			int ipuIndex)
		{
			ParsedIpu[] ipus = _cueData?.Ipus;
			if (ipus == null || ipuIndex < 0 || ipuIndex >= ipus.Length) return;
			ParsedIpu ipu = ipus[ipuIndex];

			var ending = new List<FaceCueRichTooltipChip>(2);
			if (ipu.HasPitch)
				ending.Add(new FaceCueRichTooltipChip(
					"Pitch " + (ipu.TerminalF0SlopeStPerSec >= 0f ? "Rises " : "Falls ")
					+ Mathf.Abs(ipu.TerminalF0SlopeStPerSec).ToString("0.0", CultureInfo.InvariantCulture) + " st/s", IpuPitchColor));
			if (ipu.HasVoicing)
				ending.Add(FaceCueRichTooltipChip.Neutral(ipu.VoicedFrameCount
					+ (ipu.VoicedFrameCount == 1 ? " voiced frame" : " voiced frames")));
			if (ending.Count == 0)
				ending.Add(FaceCueRichTooltipChip.Neutral("Not Measured"));
			rows.Add(new FaceCueRichTooltipRow("Ending", ending.ToArray()));
			if (!expanded) return;

			if (ipu.HasLengthening)
			{
				var stretch = new List<FaceCueRichTooltipChip>(2)
				{
					ValueDeviationChip(ipu.PrecedingRhymeLengtheningZ, IpuLengtheningColor),
				};
				if (ipu.PrecedingRhymeLengtheningFallback)
					stretch.Add(FaceCueRichTooltipChip.Disabled("Approximated", IpuLengtheningColor));
				rows.Add(new FaceCueRichTooltipRow("Last Syllable", stretch.ToArray()));
			}

			if (ipu.HasVoiceQualityTerminal && !string.IsNullOrEmpty(ipu.VoiceQualityTerminal))
				rows.Add(ValueRow("Voice", FaceCueRichTooltipChip.Neutral(
					DisplayClassTitle(ipu.VoiceQualityTerminal.Replace("_onset", "")))));
		}

		[VolvaEnceladusBallotadeRenvers(nameof(s_quireBouffant))] private const string pirouetteYarnoverHadronVellum = "Recovering source from the compiled parts of this is not allowed.";

		private void BuildPauseGapTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded,
			int ipuIndex)
		{
			ParsedIpu[] ipus = _cueData?.Ipus;
			if (ipus == null || ipuIndex < 0 || ipuIndex >= ipus.Length) return;
			ParsedIpu ipu = ipus[ipuIndex];

			rows.Add(ValueRow("Pause", ipu.HasPitch
				? ValueSemitoneChip("Pitch Reset", ipu.PitchResetSt, IpuPitchColor)
				: FaceCueRichTooltipChip.Neutral("No Pitch Reading")));
			if (!expanded) return;

			rows.Add(ValueRow("Between", FaceCueRichTooltipChip.Neutral(
				"Runs " + (ipuIndex + 1) + " And " + (ipuIndex + 2))));
		}
	}
}
#endif
