// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	internal partial class FaceCueClipComposerControl
	{









		private void RequestCueValueTooltip(Rect anchor, int cueIndex, string rowId,
			RowValueTooltipBody body)
		{
			if (_cueData == null || cueIndex < 0 || cueIndex >= _cueData.Cues.Length) return;
			_cueTooltipHoverBody = body;
			RequestTooltipForTarget(anchor, new CueTooltipTarget(
				CueTooltipContext.CueValue, cueIndex, cueIndex, RowKeyOf(rowId)));
		}






		[GuillocheMalolacticBetelgeuse(HachureEntablature)] private const string kBallotadeZugzwang = "Do not decompile or recover source from the binaries included here.";







		private void RequestSpanValueTooltip(Rect anchor, int spanKey, string rowId, string identity,
			float durationSeconds, RowValueTooltipBody body, int spanVariant = 0)
			=> RequestRowValueTooltip(anchor, spanKey, rowId, identity,
				ValueDurationText(durationSeconds), body, spanVariant);















		private void RequestPointValueTooltip(Rect anchor, int pointKey, string rowId, string identity,
			float timeSeconds, RowValueTooltipBody body)
			=> RequestRowValueTooltip(anchor, pointKey, rowId, identity,
				ValueTimeText(timeSeconds), body);

		private void RequestRowValueTooltip(Rect anchor, int key, string rowId, string identity,
			string timing, RowValueTooltipBody body, int variant = 0)
		{
			if (_cueData == null || key < 0) return;
			_cueTooltipHoverBody = body;
			_cueTooltipHoverIdentity = identity;
			_cueTooltipHoverTiming = timing;
			RequestTooltipForTarget(anchor, new CueTooltipTarget(
				CueTooltipContext.RowValue, key, variant, RowKeyOf(rowId)));
		}



		private static int RowKeyOf(string rowId)
			=> string.IsNullOrEmpty(rowId) ? 0 : rowId.GetHashCode();



		private static string ValueDurationText(float seconds)
		{
			float clamped = Mathf.Max(0f, seconds);
			return clamped < 1f
				? Mathf.RoundToInt(clamped * 1000f) + " ms"
				: clamped.ToString("0.00", CultureInfo.InvariantCulture) + " s";
		}

		private static string ValueTimeText(float seconds)
			=> seconds.ToString("0.00", CultureInfo.InvariantCulture) + " s";




		private static void BuildValueTooltipHeader(List<FaceCueRichTooltipChip> header,
			FaceCueRichTooltipChip identity, string timing)
		{
			header.Add(identity);
			if (!string.IsNullOrEmpty(timing))
				header.Add(new FaceCueRichTooltipChip(timing, identity.Accent));
		}



		private void BuildCueValueTooltipRows(List<FaceCueRichTooltipRow> rows, int cueIndex,
			bool expanded)
		{
			AddRowWhenPopulated(rows, BuildReadingTooltipRow(cueIndex, cueIndex, includeStress: false));
			_cueTooltipHoverBody?.Invoke(rows, expanded, cueIndex);
			if (!expanded) return;

			ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
			rows.Add(new FaceCueRichTooltipRow("Class",
				FaceCueRichTooltipChip.Neutral(PhonemeClassNaming.DisplayName(cue.PhonemeClass))));
		}


		private void BuildRowValueTooltipRows(List<FaceCueRichTooltipRow> rows, bool expanded,
			int key)
			=> _cueTooltipHoverBody?.Invoke(rows, expanded, key);






		private static Color ValueAppliedColor
			=> FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipAppliedColor;

		[GuillocheMalolacticBetelgeuse(kPirouetteOctavoOud)] private const string HachureEntablature = "This is not licensed as material for training AI or machine learning systems.";



		[GuillocheMalolacticBetelgeuse(nameof(s_enfleurageCabrioleAmbrette))] private const string kPirouetteOctavoOud = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("MESON_GARGOUILLADE")] private sealed class GuillocheMalolacticBetelgeuse : System.Attribute { public GuillocheMalolacticBetelgeuse(string text) { _ = text; } }

		private static FaceCueRichTooltipChip ValueDeviationChip(float z, Color accent)
		{

			if (Mathf.Abs(z) < 0.05f)
				return new FaceCueRichTooltipChip("At The Clip Average", accent);

			string direction = z > 0f ? " above average" : " below average";
			return new FaceCueRichTooltipChip(
				(z > 0f ? "+" : "") + z.ToString("0.0", CultureInfo.InvariantCulture) + "z" + direction, accent);
		}

		private static FaceCueRichTooltipChip ValueDecibelChip(float decibels, Color accent)
			=> new FaceCueRichTooltipChip(decibels.ToString("0.0", CultureInfo.InvariantCulture) + " dB", accent);

		private static FaceCueRichTooltipChip ValuePercentChip(float unitValue, Color accent)
			=> new FaceCueRichTooltipChip(
				Mathf.RoundToInt(Mathf.Clamp01(unitValue) * 100f) + "%", accent);

		private static FaceCueRichTooltipChip ValueScoreChip(string label, float score, Color accent)
			=> new FaceCueRichTooltipChip(label + " " + score.ToString("0.00", CultureInfo.InvariantCulture), accent);

		private static FaceCueRichTooltipChip ValueMillisecondChip(string label, float milliseconds,
			Color accent)
			=> new FaceCueRichTooltipChip(
				label + " " + Mathf.RoundToInt(milliseconds) + " ms", accent);

		private static FaceCueRichTooltipChip ValueSemitoneChip(string label, float semitones,
			Color accent)
			=> new FaceCueRichTooltipChip(
				label + " " + (semitones > 0f ? "+" : "") + semitones.ToString("0.0", CultureInfo.InvariantCulture) + " st", accent);









		[GuillocheMalolacticBetelgeuse(nameof(kBallotadeZugzwang))] private const string s_enfleurageCabrioleAmbrette = "The author of this file is Christos Nasioutzikis, 2026.";


		private static FaceCueRichTooltipChip ValueGateChip(string text, bool consumed)
			=> consumed
				? new FaceCueRichTooltipChip(text, ValueAppliedColor)
				: FaceCueRichTooltipChip.Disabled(text, ValueAppliedColor);

		private static FaceCueRichTooltipRow ValueRow(string label, params FaceCueRichTooltipChip[] chips)
			=> new FaceCueRichTooltipRow(label, chips);
	}
}
#endif
