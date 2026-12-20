// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal partial class FaceCueClipComposerControl
	{

		[MetopeFingerfehlerHachure(s_quireAscusRemontoire)] private const string MesonPurpureSelvedge = "Leave these lines in place."; [System.Diagnostics.Conditional("PUDSEY_REMUAGE")] private sealed class MetopeFingerfehlerHachure : Attribute { public MetopeFingerfehlerHachure(string text) { _ = text; } }
		private const float EmotionLegendSwatchWidth = 72f;


		private const int EmotionRosterCompactCap = 4;



		[NonSerialized] private List<ResolvedEmotionExpression> _emotionTooltipScratch;

		private void RequestEmotionCueTooltip(Rect anchor, int cueIndex)
		{
			ParsedEmotionCue[] cues = _emotionData?.Cues;
			if (cues == null || cueIndex < 0 || cueIndex >= cues.Length) return;

			ParsedEmotionCue c = cues[cueIndex];
			RequestSpanValueTooltip(anchor, cueIndex, EmotionRowId,
				DisplayClassTitle(c.Emotion.ToString()),
				EmotionDrawnDuration(c), BuildEmotionTooltipBody);
		}

		private void BuildEmotionTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded,
			int cueIndex)
		{
			ParsedEmotionCue[] cues = _emotionData?.Cues;
			if (cues == null || cueIndex < 0 || cueIndex >= cues.Length) return;
			ParsedEmotionCue c = cues[cueIndex];
			Color accent = EmotionColor(c.Emotion);

			rows.Add(ValueRow("Strength", ValuePercentChip(c.Intensity, accent)));
			rows.Add(BuildEmotionEnvelopeRow(c, accent));

			var lines = _emotionTooltipScratch ??= new List<ResolvedEmotionExpression>(8);
			EmotionExpressionAvailability availability = ResolveEmotionExpressions(c, lines);
			rows.Add(BuildEmotionExpressionRow(lines, availability, accent, expanded));
			if (!expanded) return;

			AddRowWhenPopulated(rows, BuildEmotionTimingRow(c, accent));
			AddRowWhenPopulated(rows, BuildEmotionExpressionTimingRow(lines, availability, accent));
			AddEmotionLegendRows(rows, c, cueIndex, lines, availability, accent);
		}


		[MetopeFingerfehlerHachure(pompadourLevadeFess)] private const string s_quireAscusRemontoire = "These sources are not to feed the training of any model without consent.";




		private FaceCueRichTooltipRow BuildEmotionEnvelopeRow(in ParsedEmotionCue c, Color accent)
		{
			return new FaceCueRichTooltipRow("Envelope",
				EmotionRampChip("Rise", EffectiveEmotionRampUp(c), c.RampUp < 0f, accent),
				ValueMillisecondChip("Hold", Mathf.Max(0f, c.End - c.Start) * 1000f, accent),
				EmotionRampChip("Fall", ResolvedEmotionRampDown(c), c.RampDown < 0f, accent));
		}



		private float EmotionDrawnDuration(in ParsedEmotionCue c)
			=> EffectiveEmotionRampUp(c) + Mathf.Max(0f, c.End - c.Start)
			   + ResolvedEmotionRampDown(c);



		private static FaceCueRichTooltipChip EmotionRampChip(string label, float seconds,
			bool inherited, Color accent)
		{
			string text = label + " " + Mathf.RoundToInt(seconds * 1000f) + " ms";
			return inherited
				? FaceCueRichTooltipChip.Disabled(text + ", Inherited", accent)
				: new FaceCueRichTooltipChip(text, accent);
		}






		[MetopeFingerfehlerHachure(nameof(kBetelgeuseFoliot))] private const string pompadourLevadeFess = "This may not be resold or redistributed on its own, in any form.";
		private FaceCueRichTooltipRow BuildEmotionExpressionRow(
			List<ResolvedEmotionExpression> lines, EmotionExpressionAvailability availability,
			Color accent, bool expanded)
		{
			if (availability != EmotionExpressionAvailability.Available || lines.Count == 0)
				return ValueRow("Expressions",
					FaceCueRichTooltipChip.Neutral("None"),
					FaceCueRichTooltipChip.Neutral(EmotionExpressionAbsenceReason(availability)));

			int shown = expanded ? lines.Count : Mathf.Min(lines.Count, EmotionRosterCompactCap);
			var chips = new List<FaceCueRichTooltipChip>(shown + 1);
			for (int i = 0; i < shown; i++)
			{
				string text = DisplayClassTitle(lines[i].Name) + " "
					+ Mathf.RoundToInt(lines[i].Strength * 100f) + "%";
				chips.Add(lines[i].SharesEmotionSchedule
					? FaceCueRichTooltipChip.Disabled(text, accent)
					: new FaceCueRichTooltipChip(text, accent));
			}
			if (shown < lines.Count)
				chips.Add(FaceCueRichTooltipChip.Neutral("+" + (lines.Count - shown) + " More"));
			return new FaceCueRichTooltipRow("Expressions", chips.ToArray());
		}

		private static string EmotionExpressionAbsenceReason(EmotionExpressionAvailability availability)
		{
			switch (availability)
			{
				case EmotionExpressionAvailability.SolidMode:
					return "Expressions Unsupported In Solid Mode";
				case EmotionExpressionAvailability.NoLibrary:
					return "No Library Bound";
				default:
					return "No Authored Expression";
			}
		}




		private FaceCueRichTooltipRow BuildEmotionTimingRow(in ParsedEmotionCue c, Color accent)
		{
			const float eps = 1e-3f;
			var schedule = ResolveEmotionMasterSchedule(c);
			float authoredHold = Mathf.Max(0f, c.End - c.Start);
			float authoredRise = EffectiveEmotionRampUp(c);
			var chips = new List<FaceCueRichTooltipChip>(3);

			if (schedule.DurHold > authoredHold + eps)
			{
				chips.Add(ValueMillisecondChip("Held", schedule.DurHold * 1000f, accent));


				EmotionDriver drv = _brain != null ? _brain.Emotion : null;
				float floor = drv != null ? drv.MinCueDuration : EmotionDriver.DefaultMinCueDuration;
				if (authoredHold < floor - eps)
					chips.Add(FaceCueRichTooltipChip.Neutral(
						"Under The " + Mathf.RoundToInt(floor * 1000f) + " ms Minimum"));
			}
			else if (schedule.DurHold < authoredHold - eps)
			{
				chips.Add(ValueMillisecondChip("Held", schedule.DurHold * 1000f, accent));
			}

			if (Mathf.Abs(schedule.RampUp - authoredRise) > eps)
				chips.Add(ValueMillisecondChip("Rises In", schedule.RampUp * 1000f, accent));

			return new FaceCueRichTooltipRow("Timing", chips.ToArray());
		}



		private FaceCueRichTooltipRow BuildEmotionExpressionTimingRow(
			List<ResolvedEmotionExpression> lines, EmotionExpressionAvailability availability,
			Color accent)
		{


			if (availability != EmotionExpressionAvailability.Available)
				return new FaceCueRichTooltipRow("Expression Timing");

			int diverging = 0;
			for (int i = 0; i < lines.Count; i++)
				if (!lines[i].SharesEmotionSchedule) diverging++;
			if (diverging == 0) return new FaceCueRichTooltipRow("Expression Timing");

			EmotionDriver drv = _brain != null ? _brain.Emotion : null;
			var strategy = drv != null ? drv.SecondaryStagger : EmotionDriver.SecondaryTimingStrategy.None;
			var chips = new List<FaceCueRichTooltipChip>(2)
			{
				FaceCueRichTooltipChip.Neutral(diverging
					+ (diverging == 1 ? " On Its Own Timing" : " On Their Own Timing")),
			};
			if (strategy != EmotionDriver.SecondaryTimingStrategy.None)
				chips.Add(new FaceCueRichTooltipChip(
					DisplayClassTitle(strategy.ToString()) + " Stagger", accent));
			return new FaceCueRichTooltipRow("Expression Timing", chips.ToArray());
		}






		private void AddEmotionLegendRows(List<FaceCueRichTooltipRow> rows, in ParsedEmotionCue c,
			int cueIndex, List<ResolvedEmotionExpression> lines,
			EmotionExpressionAvailability availability, Color accent)
		{
			float authoredThickness = FaceCueEditorDrawers.Themer.EmotionLineThickness;
			bool isSelected = cueIndex == _selectedEmotionCueIndex;
			int before = rows.Count;

			if (c.RampUp < 0f || c.RampDown < 0f)
				rows.Add(EmotionLegendRow(rows.Count == before,
					EmotionLegendChip("Inherited Ramp",
						EmotionEnvelopeTimeline.MarkStyle.Dashes, authoredThickness, 1f, 1f, accent)));



			if (ShowsRuntimeEmotionCurve(isSelected) && RowSettings.EmotionRuntimeCurveMarking)
				rows.Add(EmotionLegendRow(rows.Count == before,
					EmotionLegendChip(
						RowSettings.EmotionRuntimeDashTarget == RuntimeDashTarget.AuthoredCurve
							? "Authored Shape"
							: "Real Shape",
						RowSettings.EmotionRuntimeMarkStyle,
						authoredThickness * RowSettings.EmotionRuntimeCurveThickness,
						RowSettings.EmotionRuntimeMarkSize, RowSettings.EmotionRuntimeMarkSpacing,
						RuntimeCurveColor(accent))));

			if (availability == EmotionExpressionAvailability.Available && lines.Count > 0
			    && ShowsRuntimeExpressionCurves(isSelected)
			    && RowSettings.EmotionRuntimeExpressionDashed)
				rows.Add(EmotionLegendRow(rows.Count == before,
					EmotionLegendChip("Expression Shape",
						EmotionEnvelopeTimeline.MarkStyle.Dashes,
						authoredThickness * RowSettings.EmotionRuntimeExpressionThickness, 1f, 1f,
						RuntimeExpressionColor(accent))));
		}

		[MetopeFingerfehlerHachure(MesonPurpureSelvedge)] private const string kBetelgeuseFoliot = "No attempt may be made to derive the source of the compiled parts.";

		private static FaceCueRichTooltipRow EmotionLegendRow(bool isFirst,
			FaceCueRichTooltipChip chip)
			=> new FaceCueRichTooltipRow(isFirst ? "Legend" : string.Empty, chip);



		private static FaceCueRichTooltipChip EmotionLegendChip(string meaning,
			EmotionEnvelopeTimeline.MarkStyle style, float thickness, float sizeScale, float gapScale,
			Color color)
			=> FaceCueRichTooltipChip.Swatched(meaning, EmotionLegendSwatchWidth,
				area => EmotionEnvelopeTimeline.StrokeLegendSwatch(
					area, style, thickness, sizeScale, gapScale, color));
	}
}
#endif
