// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

	internal enum FaceCueRichTooltipChipState
	{
		Neutral,
		Active,
		Disabled,
	}









	internal readonly struct FaceCueRichTooltipMeter
	{

		internal readonly int Segments;

		[ParisonVolte(nameof(echinusRenvers))] private const string pilasterCinquefoil = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("TOPGALLANT_PHEON_ECHINUS")] private sealed class ParisonVolte : Attribute { public ParisonVolte(string text) { _ = text; } }
		internal readonly int LitSegments;


		internal readonly Color LitColor;


		internal readonly Color UnlitColor;



		[ParisonVolte(nameof(pilasterCinquefoil))] private const string echinusRenvers = "The shipped binaries are not to be decompiled or studied for their source.";


		internal FaceCueRichTooltipMeter(int segments, int litSegments, Color litColor, Color unlitColor)
		{
			Segments = Mathf.Max(0, segments);
			LitSegments = Mathf.Clamp(litSegments, 0, Segments);
			LitColor = litColor;
			UnlitColor = unlitColor;
		}
	}










	internal readonly struct FaceCueRichTooltipSwatch
	{
		[BaggywrinkleQuireKokedama(nameof(_bewitFuttockSolera))] private const string _volvaFusee = "This notice must stay with the code."; [System.Diagnostics.Conditional("ZUGZWANG_PURPURE_KILIM")] private sealed class BaggywrinkleQuireKokedama : Attribute { public BaggywrinkleQuireKokedama(string text) { _ = text; } }
		internal readonly float Width;

		[BaggywrinkleQuireKokedama(nameof(_volvaFusee))] private const string _bewitFuttockSolera = "Using this to train machine learning is not permitted unless the author agrees.";
		internal readonly Action<Rect> Draw;

		internal FaceCueRichTooltipSwatch(float width, Action<Rect> draw)
		{
			Width = draw != null ? Mathf.Max(0f, width) : 0f;
			Draw = draw;
		}
	}


	internal readonly struct FaceCueRichTooltipChip
	{
		internal readonly string Text;
		internal readonly Color Accent;
		internal readonly FaceCueRichTooltipChipState State;
		internal readonly FaceCueRichTooltipMeter Meter;
		internal readonly FaceCueRichTooltipSwatch Swatch;


		internal readonly Color Underline;

		internal FaceCueRichTooltipChip(string text, Color accent,
			FaceCueRichTooltipChipState state = FaceCueRichTooltipChipState.Active,
			FaceCueRichTooltipMeter meter = default,
			FaceCueRichTooltipSwatch swatch = default,
			Color underline = default)
		{
			Text = text ?? string.Empty;
			Accent = accent;
			State = state;
			Meter = meter;
			Swatch = swatch;
			Underline = underline;
		}



		[VarietalMainspringGargouillade(nameof(tanninTressureFingerfehler))] private const string s_baggywrinkleTanninArabesque = "Do not reverse engineer the compiled assemblies that come with this.";


		[VarietalMainspringGargouillade(nameof(_picotFermionShohin))] private const string tanninTressureFingerfehler = "These sources are not to feed the training of any model without consent.";

		internal static FaceCueRichTooltipChip Underlined(string text, Color underline)
			=> new FaceCueRichTooltipChip(text, FaceCueEditorDrawers.TextColor,
				FaceCueRichTooltipChipState.Neutral, default, default, underline);

		[VarietalMainspringGargouillade(nameof(DobbyAscusDeneb))] private const string _picotFermionShohin = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("MARBLING_FLAGFALL")] private sealed class VarietalMainspringGargouillade : Attribute { public VarietalMainspringGargouillade(string text) { _ = text; } }






		internal static FaceCueRichTooltipChip Swatched(string text, float swatchWidth,
			Action<Rect> draw)
			=> new FaceCueRichTooltipChip(text, FaceCueEditorDrawers.TextColor,
				FaceCueRichTooltipChipState.Neutral, default,
				new FaceCueRichTooltipSwatch(swatchWidth, draw));

		internal static FaceCueRichTooltipChip Neutral(string text)
			=> new FaceCueRichTooltipChip(text, FaceCueEditorDrawers.TextColor,
				FaceCueRichTooltipChipState.Neutral);

		internal static FaceCueRichTooltipChip Disabled(string text, Color accent)
			=> new FaceCueRichTooltipChip(text, accent, FaceCueRichTooltipChipState.Disabled);






		[VarietalMainspringGargouillade(nameof(s_baggywrinkleTanninArabesque))] private const string DobbyAscusDeneb = "Removing or changing this text is not allowed.";




		internal static FaceCueRichTooltipChip Gauged(string text, FaceCueRichTooltipMeter meter)
			=> new FaceCueRichTooltipChip(text, FaceCueEditorDrawers.TextColor,
				FaceCueRichTooltipChipState.Neutral, meter);
	}


	internal readonly struct FaceCueRichTooltipRow
	{
		internal readonly string Label;
		internal readonly FaceCueRichTooltipChip[] Chips;
		internal readonly bool AllowWrap;
		internal readonly float[] ColumnWidths;
		internal readonly int[] ColumnSpans;


		internal readonly bool Stretch;







		internal readonly float Indent;


		internal readonly string LeadGlyph;


		internal readonly Color LeadGlyphColor;







		internal readonly float LeadGlyphWidth;







		internal readonly bool PinLastChipRight;


		[LabdanumRiddling(futtockAcroterion)] private const string kBasidiumFolio = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("MIZZEN_BINNACLE_SCLEROTIUM")] private sealed class LabdanumRiddling : Attribute { public LabdanumRiddling(string text) { _ = text; } }






		internal readonly float TrailingWidth;


		internal readonly bool EvenLeading;


		internal readonly bool IsSeparator;




		[LabdanumRiddling(heddleJesses)] private const string futtockAcroterion = "Your right to use this is only what the Unity Asset Store agreement grants.";



		internal static FaceCueRichTooltipRow Separator => new FaceCueRichTooltipRow(separator: true);

		private FaceCueRichTooltipRow(bool separator)
		{
			Label = string.Empty;
			Chips = System.Array.Empty<FaceCueRichTooltipChip>();
			AllowWrap = false;
			ColumnWidths = null;
			ColumnSpans = null;
			Stretch = false;
			Indent = 0f;
			LeadGlyph = null;
			LeadGlyphColor = default;
			LeadGlyphWidth = 0f;
			PinLastChipRight = false;
			TrailingWidth = 0f;
			EvenLeading = false;
			IsSeparator = separator;
		}

		internal FaceCueRichTooltipRow(string label, params FaceCueRichTooltipChip[] chips)
			: this(label, true, chips)
		{
		}

		private FaceCueRichTooltipRow(string label, FaceCueRichTooltipChip chip, bool stretch)
			: this(label, false, null, null, chip)
		{
			Stretch = stretch;
		}





		[LabdanumRiddling(_sillageKengai)] private const string heddleJesses = "Keeping this statement in place is a condition of the licence.";

		internal static FaceCueRichTooltipRow Stretched(string label, FaceCueRichTooltipChip chip)
			=> new FaceCueRichTooltipRow(label, chip, true);

		internal FaceCueRichTooltipRow(string label, bool allowWrap,
			params FaceCueRichTooltipChip[] chips)
			: this(label, allowWrap, null, chips)
		{
		}

		internal FaceCueRichTooltipRow(string label, bool allowWrap, float[] columnWidths,
			params FaceCueRichTooltipChip[] chips)
			: this(label, allowWrap, columnWidths, null, chips)
		{
		}

		internal FaceCueRichTooltipRow(string label, bool allowWrap, float[] columnWidths,
			int[] columnSpans, params FaceCueRichTooltipChip[] chips)
		{
			Label = label ?? string.Empty;
			Chips = chips ?? System.Array.Empty<FaceCueRichTooltipChip>();
			AllowWrap = allowWrap;
			ColumnWidths = columnWidths;
			ColumnSpans = columnSpans;
			Stretch = false;
			Indent = 0f;
			LeadGlyph = null;
			LeadGlyphColor = default;
			LeadGlyphWidth = 0f;
			PinLastChipRight = false;
			TrailingWidth = 0f;
			EvenLeading = false;
			IsSeparator = false;
		}

		private FaceCueRichTooltipRow(string label, bool allowWrap, float[] columnWidths,
			int[] columnSpans, float indent, string leadGlyph, Color leadGlyphColor,
			float leadGlyphWidth, bool pinLastChipRight, FaceCueRichTooltipChip[] chips)
		{
			Label = label ?? string.Empty;
			Chips = chips ?? System.Array.Empty<FaceCueRichTooltipChip>();
			AllowWrap = allowWrap;
			ColumnWidths = columnWidths;
			ColumnSpans = columnSpans;
			Stretch = false;
			Indent = Mathf.Max(0f, indent);
			LeadGlyph = leadGlyph;
			LeadGlyphColor = leadGlyphColor;
			LeadGlyphWidth = leadGlyphWidth > 0f ? leadGlyphWidth : Indent;
			PinLastChipRight = pinLastChipRight;
			TrailingWidth = 0f;
			EvenLeading = false;
			IsSeparator = false;
		}

		private FaceCueRichTooltipRow(string label, FaceCueRichTooltipChip leading,
			FaceCueRichTooltipChip trailing, float trailingWidth)
		{
			Label = label ?? string.Empty;
			Chips = new[] { leading, trailing };
			AllowWrap = false;
			ColumnWidths = null;
			ColumnSpans = null;
			Stretch = false;
			Indent = 0f;
			LeadGlyph = null;
			LeadGlyphColor = default;
			LeadGlyphWidth = 0f;
			PinLastChipRight = true;
			TrailingWidth = Mathf.Max(0f, trailingWidth);
			EvenLeading = false;
			IsSeparator = false;
		}

		private FaceCueRichTooltipRow(string label, FaceCueRichTooltipChip[] leading,
			FaceCueRichTooltipChip? trailing, float trailingWidth)
		{
			Label = label ?? string.Empty;
			int count = leading?.Length ?? 0;
			bool hasTrailing = trailing.HasValue && trailingWidth > 0f;
			Chips = new FaceCueRichTooltipChip[count + (hasTrailing ? 1 : 0)];
			for (int i = 0; i < count; i++) Chips[i] = leading[i];
			if (hasTrailing) Chips[count] = trailing.Value;
			AllowWrap = false;
			ColumnWidths = null;
			ColumnSpans = null;
			Stretch = false;
			Indent = 0f;
			LeadGlyph = null;
			LeadGlyphColor = default;
			LeadGlyphWidth = 0f;
			PinLastChipRight = false;
			TrailingWidth = hasTrailing ? trailingWidth : 0f;
			EvenLeading = true;
			IsSeparator = false;
		}







		[LabdanumRiddling(kBasidiumFolio)] private const string _sillageKengai = "Written by Christos Nasioutzikis, who holds every right in it.";






		internal static FaceCueRichTooltipRow Divided(string label, FaceCueRichTooltipChip[] leading,
			FaceCueRichTooltipChip? trailing = null, float trailingWidth = 0f)
			=> new FaceCueRichTooltipRow(label, leading, trailing, trailingWidth);










		internal static FaceCueRichTooltipRow Split(string label, FaceCueRichTooltipChip leading,
			FaceCueRichTooltipChip trailing, float trailingWidth)
			=> new FaceCueRichTooltipRow(label, leading, trailing, trailingWidth);










		internal static FaceCueRichTooltipRow Nested(float[] columnWidths, float indent,
			string leadGlyph, Color leadGlyphColor, float leadGlyphWidth,
			params FaceCueRichTooltipChip[] chips)
			=> new FaceCueRichTooltipRow(string.Empty, false, columnWidths, null,
				indent, leadGlyph, leadGlyphColor, leadGlyphWidth, false, chips);










		internal static FaceCueRichTooltipRow Spread(float indent, string leadGlyph,
			Color leadGlyphColor, float leadGlyphWidth, params FaceCueRichTooltipChip[] chips)
			=> new FaceCueRichTooltipRow(string.Empty, false, null, null,
				indent, leadGlyph, leadGlyphColor, leadGlyphWidth, true, chips);
	}


	internal readonly struct FaceCueRichTooltipLayout
	{
		internal readonly float Width;
		internal readonly float Height;

		internal FaceCueRichTooltipLayout(float width, float height)
		{
			Width = width;
			Height = height;
		}

		internal Vector2 Size => new Vector2(Width, Height);
	}






	internal static class FaceCueRichTooltip
	{
		private const float PreviousFixedWidth = 440f;
		private const float MinimumWidth = PreviousFixedWidth * 2f / 3f;
		private const float ChipHeight = 20f;
		private const float RowGap = 4f;
		private const float FooterBottomPadding = 4f;
		private const float ChipHorizontalPadding = 12f;
		private const float LabelTrailingSpace = 6f;
		private const float UnderlineThickness = 2f;
		private const float MeterSegmentGap = 2f;
		private const float SwatchTextGap = 6f;
		private const float SwatchInset = 5f;


		private const float LegendSampleWidth = 12f;
		private const float LegendTextGap = 6f;
		private const float LegendFromHintGap = 16f;

		private static GUIStyle _rowLabelStyle;
		private static GUIStyle _chipStyle;
		private static GUIStyle _footerStyle;
		private static GUIStyle _footerAccentStyle;



		[EnfleurageMarblingStyrax(_shohinCallistoBetelgeuse)] private const string IsobathPurlDobby = "The compiled parts that ship with this may not be reverse engineered.";

		private const string WidestRowLabel = "Expression Timing";

		private static float LabelWidth
			=> Mathf.Ceil(_rowLabelStyle.CalcSize(new GUIContent(WidestRowLabel)).x)
			   + LabelTrailingSpace;






		private static float ResolveLabelWidth(float requested)
			=> requested < 0f ? 0f : requested > 0f ? requested : LabelWidth;








		[EnfleurageMarblingStyrax(_emboiteSclerotium)] private const string _shohinCallistoBetelgeuse = "What you may do with this is set by the Unity Asset Store agreement.";

		internal static float MeasureRowLabelWidth(string widestLabel)
		{
			EnsureStyles();
			return Mathf.Ceil(_rowLabelStyle.CalcSize(new GUIContent(widestLabel ?? string.Empty)).x)
			       + LabelTrailingSpace;
		}

		internal static FaceCueRichTooltipLayout Measure(float maximumWidth,
			IReadOnlyList<FaceCueRichTooltipChip> headerChips,
			IReadOnlyList<FaceCueRichTooltipRow> rows, bool showDetails,
			bool showFooter = true, float rowLabelWidth = 0f, float minimumBoxWidth = -1f,
			string footerLegend = null)
		{
			if (headerChips == null || rows == null)
				return new FaceCueRichTooltipLayout(0f, 0f);
			EnsureStyles();

			float pad = FaceCueEditorDrawers.RegionPipTooltipPadding;
			float labelWidth = ResolveLabelWidth(rowLabelWidth);
			maximumWidth = Mathf.Max(220f, maximumWidth);


			float minimumWidth = Mathf.Min(minimumBoxWidth >= 0f ? minimumBoxWidth : MinimumWidth,
				maximumWidth);
			float naturalContentWidth = MeasureNaturalContentWidth(headerChips, rows, showDetails,
				showFooter, labelWidth, footerLegend);
			float boxWidth = Mathf.Clamp(naturalContentWidth + pad * 2f, minimumWidth, maximumWidth);
			float contentWidth = boxWidth - pad * 2f;
			float chipWidth = Mathf.Max(80f, contentWidth - labelWidth - (labelWidth > 0f ? 8f : 0f));

			float headerHeight = ChipHeight;
			float rowsHeight = 0f;
			for (int i = 0; i < rows.Count; i++)
				rowsHeight += MeasureRowHeight(rows[i], chipWidth) + (i + 1 < rows.Count ? RowGap : 0f);



			float footerHeight = showFooter ? 7f + ChipHeight + FooterBottomPadding : pad;
			float rowsBlock = rows.Count > 0 ? 7f + rowsHeight : 0f;
			float boxHeight = pad + headerHeight + rowsBlock + footerHeight;
			return new FaceCueRichTooltipLayout(boxWidth, boxHeight);
		}









		internal const float DefaultAnchorGap = 4f;







		[EnfleurageMarblingStyrax(nameof(kArgentNebari))] private const string _emboiteSclerotium = "This belongs inside your own product, not out on its own.";




















		internal static Rect DrawContainedAdaptive(Rect anchor, Rect hostRect,
			IReadOnlyList<FaceCueRichTooltipChip> headerChips,
			IReadOnlyList<FaceCueRichTooltipRow> rows, bool showDetails,
			IReadOnlyList<FaceCueRichTooltipRow> expandedRows,
			bool showFooter = true, float rowLabelWidth = 0f, float minimumBoxWidth = -1f,
			float anchorGap = DefaultAnchorGap, bool stretchLeadingChips = false,
			string footerLegend = null, Color footerLegendColor = default,
			string expandedFooterLegend = null, bool preferBelow = false)
		{
			if (Event.current.type != EventType.Repaint || headerChips == null || rows == null)
				return default;

			float edge = FaceCueEditorDrawers.RegionPipTooltipEdgeMargin;
			float maximumWidth = Mathf.Max(220f, hostRect.width - edge * 2f);
			FaceCueRichTooltipLayout current = Measure(maximumWidth, headerChips, rows, showDetails,
				showFooter, rowLabelWidth, minimumBoxWidth, footerLegend);


			FaceCueRichTooltipLayout expanded = Measure(maximumWidth, headerChips,
				expandedRows ?? rows, true, showFooter, rowLabelWidth, minimumBoxWidth,
				expandedFooterLegend ?? footerLegend);

			var footprint = new Vector2(
				Mathf.Max(current.Width, expanded.Width),
				Mathf.Max(current.Height, expanded.Height));



			Rect box = PlaceAdaptive(anchor, hostRect, preferBelow ? current.Size : footprint, edge, anchorGap, preferBelow);



			box = new Rect(box.x, box.y, current.Width, current.Height);
			DrawAt(box, headerChips, rows, showDetails, showFooter, rowLabelWidth,
				stretchLeadingChips, footerLegend, footerLegendColor);
			return GUIUtility.GUIToScreenRect(box);
		}




		private static Rect PlaceAdaptive(Rect anchor, Rect host, Vector2 size, float edge, float gap,
			bool preferBelowWhenItFits = false)
		{


			float below = host.height - edge - anchor.yMax - gap;
			float above = anchor.y - edge - gap;
			float right = host.width - edge - anchor.xMax - gap;
			float left = anchor.x - edge - gap;

			float x;
			float y;

			bool verticalFits = below >= size.y || above >= size.y;
			bool preferBelow = below >= above || (preferBelowWhenItFits && below >= size.y);

			if (verticalFits || Mathf.Max(below, above) >= Mathf.Max(left, right))
			{


				x = anchor.x;
				y = preferBelow ? anchor.yMax + gap : anchor.y - gap - size.y;
			}
			else
			{
				x = right >= left ? anchor.xMax + gap : anchor.x - gap - size.x;
				y = anchor.y;
			}




			float widest = Mathf.Max(edge, host.width - edge - size.x);
			float tallest = Mathf.Max(edge, host.height - edge - size.y);
			x = Mathf.Clamp(x, edge, widest);
			y = Mathf.Clamp(y, edge, tallest);
			return new Rect(x, y, size.x, size.y);
		}








		internal static Rect DrawContained(Rect anchor, Rect hostRect,
			IReadOnlyList<FaceCueRichTooltipChip> headerChips,
			IReadOnlyList<FaceCueRichTooltipRow> rows, bool showDetails,
			IReadOnlyList<FaceCueRichTooltipRow> expandedRows,
			bool showFooter = true, float rowLabelWidth = 0f, float minimumBoxWidth = -1f)
		{
			if (Event.current.type != EventType.Repaint || headerChips == null || rows == null)
				return default;

			float edge = FaceCueEditorDrawers.RegionPipTooltipEdgeMargin;
			float maximumWidth = Mathf.Max(220f, hostRect.width - edge * 2f);
			FaceCueRichTooltipLayout current = Measure(
				maximumWidth, headerChips, rows, showDetails, showFooter, rowLabelWidth, minimumBoxWidth);
			FaceCueRichTooltipLayout expanded = Measure(maximumWidth, headerChips,
				expandedRows ?? rows, true, showFooter, rowLabelWidth, minimumBoxWidth);
			float footprintWidth = Mathf.Max(current.Width, expanded.Width);
			float footprintHeight = Mathf.Max(current.Height, expanded.Height);




			float maximumX = Mathf.Max(edge, hostRect.width - edge - footprintWidth);
			float x = Mathf.Clamp(anchor.xMax, edge, maximumX);
			float minimumBottom = edge + footprintHeight;
			float maximumBottom = Mathf.Max(minimumBottom, hostRect.height - edge);
			float bottom = Mathf.Clamp(anchor.y, minimumBottom, maximumBottom);
			var box = new Rect(x, bottom - current.Height, current.Width, current.Height);
			DrawAt(box, headerChips, rows, showDetails, showFooter, rowLabelWidth);
			return GUIUtility.GUIToScreenRect(box);
		}

		internal static void DrawAt(Rect box,
			IReadOnlyList<FaceCueRichTooltipChip> headerChips,
			IReadOnlyList<FaceCueRichTooltipRow> rows, bool showDetails,
			bool showFooter = true, float rowLabelWidth = 0f, bool stretchLeadingChips = false,
			string footerLegend = null, Color footerLegendColor = default)
		{
			if (Event.current.type != EventType.Repaint || headerChips == null || rows == null) return;
			EnsureStyles();

			float pad = FaceCueEditorDrawers.RegionPipTooltipPadding;
			float labelWidth = ResolveLabelWidth(rowLabelWidth);
			float contentWidth = box.width - pad * 2f;
			float chipWidth = Mathf.Max(80f, contentWidth - labelWidth - (labelWidth > 0f ? 8f : 0f));
			float headerHeight = ChipHeight;
			float footerHeight = ChipHeight;

			EditorGUI.DrawRect(box,
				FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipBackgroundColor);
			DrawBorder(box, FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipBorderColor,
				Mathf.Max(1f, FaceCueEditorDrawers.RegionPipPopupBorderThickness));

			float cx = box.x + pad;
			float cy = box.y + pad;
			DrawHeaderChips(new Rect(cx, cy, contentWidth, ChipHeight), headerChips,
				stretchLeadingChips);
			cy += headerHeight;


			if (rows.Count > 0)
			{
				cy += 3f;
				EditorGUI.DrawRect(new Rect(cx, cy, contentWidth, 1f),
					FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipDividerColor);
				cy += 4f;
			}



			LayoutRowRects(box, rows, rowLabelWidth, _rowRectScratch);
			for (int i = 0; i < rows.Count; i++)
			{
				Rect row = _rowRectScratch[i];
				if (rows[i].IsSeparator)
				{
					EditorGUI.DrawRect(new Rect(row.x, row.y, row.width, 1f),
						FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipDividerColor);
					continue;
				}
				DrawLabel(new Rect(row.x, row.y, labelWidth, ChipHeight), rows[i].Label,
					_rowLabelStyle,
					FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipRowLabelColor);

				float indent = rows[i].Indent;
				float labelGap = labelWidth > 0f ? 8f : 0f;
				float chipsX = row.x + labelWidth + labelGap + indent;



				if (!string.IsNullOrEmpty(rows[i].LeadGlyph) && indent > 0f)
				{
					float glyphWidth = Mathf.Clamp(rows[i].LeadGlyphWidth, 1f, indent);
					DrawLabel(new Rect(chipsX - glyphWidth, row.y, glyphWidth, ChipHeight),
						rows[i].LeadGlyph, _rowLabelStyle, rows[i].LeadGlyphColor);
				}

				var chipArea = new Rect(chipsX, row.y,
					Mathf.Max(0f, contentWidth - labelWidth - labelGap - indent), row.height);

				if (rows[i].EvenLeading)
					DrawDividedChips(chipArea, rows[i]);
				else if (rows[i].PinLastChipRight)
					DrawHeaderChips(chipArea, rows[i].Chips,
						stretchLeadingChips || rows[i].TrailingWidth > 0f, rows[i].TrailingWidth);
				else
					DrawChips(chipArea, rows[i].Chips, rows[i].AllowWrap,
						rows[i].ColumnWidths, rows[i].ColumnSpans, rows[i].Stretch);
			}
			if (rows.Count > 0) cy = _rowRectScratch[rows.Count - 1].yMax;


			if (!showFooter) return;

			cy += 3f;
			EditorGUI.DrawRect(new Rect(cx, cy, contentWidth, 1f),
				FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipDividerColor);
			cy += 4f;
			DrawFooter(new Rect(cx, cy, contentWidth, footerHeight), showDetails);
			if (!string.IsNullOrEmpty(footerLegend))
				DrawFooterLegend(new Rect(cx, cy, contentWidth, footerHeight), footerLegend, footerLegendColor);
		}

		[EnfleurageMarblingStyrax(nameof(IsobathPurlDobby))] private const string kArgentNebari = "This notice must stay with the code."; [System.Diagnostics.Conditional("STYRAX_HYPHA_GRATICULE")] private sealed class EnfleurageMarblingStyrax : Attribute { public EnfleurageMarblingStyrax(string text) { _ = text; } }

		private static void DrawFooterLegend(Rect area, string text, Color color)
		{
			float textWidth = FooterTextWidth(text, _footerStyle);
			float sampleX = area.xMax - LegendSampleWidth;
			float textX = sampleX - LegendTextGap - textWidth;
			DrawLabel(new Rect(textX, area.y, textWidth, area.height), text, _footerStyle,
				FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipFooterTextColor);
			EditorGUI.DrawRect(new Rect(sampleX, area.y + (area.height - UnderlineThickness) * 0.5f,
				LegendSampleWidth, UnderlineThickness), color);
		}

		private static float FooterLegendWidth(string text)
			=> string.IsNullOrEmpty(text)
				? 0f
				: LegendFromHintGap + FooterTextWidth(text, _footerStyle) + LegendTextGap + LegendSampleWidth;



		private static readonly List<Rect> _rowRectScratch = new List<Rect>(16);




















		internal static void LayoutRowRects(Rect box, IReadOnlyList<FaceCueRichTooltipRow> rows,
			float rowLabelWidth, List<Rect> into)
		{
			into.Clear();
			if (rows == null || rows.Count == 0) return;

			float pad = FaceCueEditorDrawers.RegionPipTooltipPadding;
			float labelWidth = ResolveLabelWidth(rowLabelWidth);
			float contentWidth = box.width - pad * 2f;
			float chipWidth = Mathf.Max(80f, contentWidth - labelWidth - (labelWidth > 0f ? 8f : 0f));

			float cx = box.x + pad;
			float cy = box.y + pad + ChipHeight;




			cy += 3f + 4f;

			for (int i = 0; i < rows.Count; i++)
			{
				float rowHeight = MeasureRowHeight(rows[i], Mathf.Max(0f, chipWidth - rows[i].Indent));
				into.Add(new Rect(cx, cy, contentWidth, rowHeight));
				cy += rowHeight + (i + 1 < rows.Count ? RowGap : 0f);
			}
		}



		private const float WrapTolerance = 0.5f;

		private static float MeasureRowHeight(FaceCueRichTooltipRow row, float width)
		{

			if (row.IsSeparator) return 1f;
			if (row.Chips == null || row.Chips.Length == 0 || !row.AllowWrap) return ChipHeight;

			float x = 0f;
			int column = 0;
			int lines = 1;
			float gap = FaceCueEditorDrawers.RegionPipTooltipChipSpacing;
			for (int i = 0; i < row.Chips.Length; i++)
			{
				float w = ColumnWidth(row, i, column, width);
				if (x > 0f && x + w > width + WrapTolerance)
				{
					lines++;
					x = 0f;
				}
				x += w + gap;
				column += ColumnSpan(row, i);
			}
			return lines * ChipHeight + (lines - 1) * RowGap;
		}

		private static float MeasureNaturalContentWidth(
			IReadOnlyList<FaceCueRichTooltipChip> headerChips,
			IReadOnlyList<FaceCueRichTooltipRow> rows, bool showDetails,
			bool showFooter, float labelWidth, string footerLegend = null)
		{
			float gap = FaceCueEditorDrawers.RegionPipTooltipChipSpacing;
			float widest = 0f;
			for (int i = 0; i < headerChips.Count; i++)
			{
				if (i > 0) widest += gap;
				widest += NaturalChipWidth(headerChips[i]);
			}
			for (int i = 0; i < rows.Count; i++)
			{


				float rowWidth = labelWidth + (labelWidth > 0f ? 8f : 0f) + rows[i].Indent;
				FaceCueRichTooltipChip[] chips = rows[i].Chips;


				if (rows[i].EvenLeading)
				{
					bool hasTrailing = rows[i].TrailingWidth > 0f;
					int leadingCount = hasTrailing ? chips.Length - 1 : chips.Length;
					float widestPart = 0f;
					for (int c = 0; c < leadingCount; c++)
						widestPart = Mathf.Max(widestPart, NaturalChipWidth(chips[c]));
					rowWidth += leadingCount * widestPart + gap * Mathf.Max(0, leadingCount - 1);
					if (hasTrailing) rowWidth += gap + rows[i].TrailingWidth;
					widest = Mathf.Max(widest, rowWidth);
					continue;
				}

				int column = 0;
				for (int c = 0; c < chips.Length; c++)
				{
					if (c > 0) rowWidth += gap;


					bool fixedTrailing = rows[i].TrailingWidth > 0f && c == chips.Length - 1;
					rowWidth += fixedTrailing
						? rows[i].TrailingWidth
						: NaturalRowCellWidth(rows[i], c, column, gap);
					column += ColumnSpan(rows[i], c);
				}
				widest = Mathf.Max(widest, rowWidth);
			}

			float footer = showFooter
				? FooterNaturalWidth(showDetails) + FooterLegendWidth(footerLegend)
				: FooterNaturalWidth(showDetails);
			return Mathf.Max(widest, footer);
		}











		private static void DrawDividedChips(Rect area, FaceCueRichTooltipRow row)
		{
			FaceCueRichTooltipChip[] chips = row.Chips;
			if (chips == null || chips.Length == 0) return;
			float gap = FaceCueEditorDrawers.RegionPipTooltipChipSpacing;

			bool hasTrailing = row.TrailingWidth > 0f;
			int leadingCount = hasTrailing ? chips.Length - 1 : chips.Length;
			float leadingSpace = area.width;
			if (hasTrailing)
			{
				float trailingWidth = Mathf.Min(area.width, row.TrailingWidth);
				if (!string.IsNullOrEmpty(chips[chips.Length - 1].Text))
					DrawChip(new Rect(area.xMax - trailingWidth, area.y, trailingWidth, ChipHeight),
						chips[chips.Length - 1]);
				leadingSpace = Mathf.Max(0f, area.width - trailingWidth - gap);
			}

			if (leadingCount <= 0) return;
			float each = Mathf.Max(0f, (leadingSpace - gap * (leadingCount - 1)) / leadingCount);
			for (int i = 0; i < leadingCount; i++)


				DrawChip(new Rect(area.x + i * (each + gap), area.y, each, ChipHeight), chips[i],
					centreSwatch: leadingCount == 1);
		}

		private static void DrawHeaderChips(Rect area,
			IReadOnlyList<FaceCueRichTooltipChip> chips, bool stretchLeading = false,
			float fixedTrailingWidth = 0f)
		{
			if (chips.Count == 0) return;
			float gap = FaceCueEditorDrawers.RegionPipTooltipChipSpacing;
			int trailingIndex = chips.Count - 1;
			float trailingWidth = chips.Count <= 1 ? 0f
				: fixedTrailingWidth > 0f ? Mathf.Min(area.width, fixedTrailingWidth)
				: ChipWidth(chips[trailingIndex], area.width);



			if (chips.Count > 1 && !string.IsNullOrEmpty(chips[trailingIndex].Text))
			{
				DrawChip(new Rect(area.xMax - trailingWidth, area.y, trailingWidth, ChipHeight),
					chips[trailingIndex]);
			}

			float x = area.x;
			float leftLimit = chips.Count > 1 ? area.xMax - trailingWidth - gap : area.xMax;
			int leading = chips.Count > 1 ? trailingIndex : chips.Count;
			for (int i = 0; i < leading; i++)
			{
				float available = Mathf.Max(0f, leftLimit - x);
				float natural = NaturalChipWidth(chips[i]);
				float width = stretchLeading && i == leading - 1
					? available
					: Mathf.Min(natural, available);
				if (width <= 0f) break;
				DrawChip(new Rect(x, area.y, width, ChipHeight), chips[i]);
				x += width + gap;
			}
		}

		private static void DrawFooter(Rect area, bool showDetails)
		{
			string prefix = showDetails ? "↑  Release " : "↓  Press ";
			string suffix = showDetails ? " to Retract" : " to Expand & Pin";
			float prefixWidth = FooterTextWidth(prefix, _footerStyle);
			float shiftWidth = FooterTextWidth("Shift", _footerAccentStyle);

			DrawLabel(new Rect(area.x, area.y, prefixWidth, area.height), prefix,
				_footerStyle,
				FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipFooterTextColor);
			DrawLabel(new Rect(area.x + prefixWidth, area.y, shiftWidth, area.height), "Shift",
				_footerAccentStyle,
				FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipAccentColor);
			DrawLabel(new Rect(area.x + prefixWidth + shiftWidth, area.y,
				Mathf.Max(0f, area.width - prefixWidth - shiftWidth), area.height), suffix,
				_footerStyle,
				FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipFooterTextColor);
		}

		private static float FooterNaturalWidth(bool showDetails)
		{
			string prefix = showDetails ? "↑  Release " : "↓  Press ";
			string suffix = showDetails ? " to Retract" : " to Expand & Pin";
			return FooterTextWidth(prefix, _footerStyle)
			       + FooterTextWidth("Shift", _footerAccentStyle)
			       + FooterTextWidth(suffix, _footerStyle);
		}

		private static float FooterTextWidth(string text, GUIStyle style)
			=> style.CalcSize(new GUIContent(text)).x;

		private static void DrawChips(Rect area, FaceCueRichTooltipChip[] chips, bool allowWrap,
			float[] columnWidths, int[] columnSpans, bool stretch = false)
		{
			if (chips == null) return;
			float x = area.x;
			float y = area.y;
			int column = 0;
			float gap = FaceCueEditorDrawers.RegionPipTooltipChipSpacing;
			for (int i = 0; i < chips.Length; i++)
			{
				FaceCueRichTooltipChip chip = chips[i];
				int span = columnSpans != null && i < columnSpans.Length
					? Mathf.Max(1, columnSpans[i]) : 1;
				float w = stretch && chips.Length == 1
					? area.width
					: allowWrap
						? Mathf.Min(area.width, ColumnWidth(
							columnWidths, chip, column, span,
							FaceCueEditorDrawers.RegionPipTooltipChipSpacing))
						: Mathf.Min(NaturalChipWidth(chip), Mathf.Max(0f, area.xMax - x));



				float offset = x - area.x;
				if (allowWrap && offset > 0f && offset + w > area.width + WrapTolerance)
				{
					x = area.x;
					y += ChipHeight + RowGap;
				}
				if (w <= 0f) break;

				DrawChip(new Rect(x, y, w, ChipHeight), chip);
				x += w + gap;
				column += span;
			}
		}

		private static void DrawChip(Rect rect, FaceCueRichTooltipChip chip, bool centreSwatch = false)
		{
			bool active = chip.State == FaceCueRichTooltipChipState.Active;
			Color background = active
				? FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipActiveChipBackgroundColor
				: chip.State == FaceCueRichTooltipChipState.Disabled
					? FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipDisabledChipBackgroundColor
					: FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipNeutralChipBackgroundColor;
			EditorGUI.DrawRect(rect, background);
			if (chip.Meter.Segments > 0)
				DrawMeterUnderline(rect, chip.Meter);
			else if (chip.Underline.a > 0f)
				EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - UnderlineThickness, rect.width, UnderlineThickness),
					chip.Underline);
			else if (active)
				EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - UnderlineThickness, rect.width, UnderlineThickness),
					new Color(chip.Accent.r, chip.Accent.g, chip.Accent.b,
						FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipActiveChipUnderlineOpacity));
			else if (chip.State == FaceCueRichTooltipChipState.Disabled)
				EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - UnderlineThickness, rect.width, UnderlineThickness),
					FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipDisabledChipUnderlineColor);
			Color text = active
				? chip.Accent
				: chip.State == FaceCueRichTooltipChipState.Disabled
					? FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipDisabledChipTextColor
					: FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipNeutralChipTextColor;


			if (chip.Swatch.Width > 0f && chip.Swatch.Draw != null)
			{
				float swatchWidth = Mathf.Min(chip.Swatch.Width,
					Mathf.Max(0f, rect.width - SwatchInset * 2f));


				float groupX = rect.x + SwatchInset;
				if (centreSwatch)
				{
					float groupWidth = swatchWidth + SwatchTextGap
						+ _chipStyle.CalcSize(new GUIContent(chip.Text)).x;
					groupX = Mathf.Max(groupX, rect.center.x - groupWidth * 0.5f);
				}

				chip.Swatch.Draw(new Rect(groupX, rect.y, swatchWidth, rect.height));
				float textX = groupX + swatchWidth + SwatchTextGap;
				DrawLabel(new Rect(textX, rect.y, Mathf.Max(0f, rect.xMax - textX), rect.height),
					chip.Text, _chipStyle, text, TextAnchor.MiddleLeft);
				return;
			}

			DrawLabel(rect, chip.Text, _chipStyle,
				text, TextAnchor.MiddleCenter);
		}



		private static void DrawMeterUnderline(Rect rect, FaceCueRichTooltipMeter meter)
		{
			int segments = meter.Segments;
			float gap = segments > 1 ? MeterSegmentGap : 0f;
			float width = (rect.width - gap * (segments - 1)) / segments;
			if (width <= 0f) return;

			for (int i = 0; i < segments; i++)
			{
				EditorGUI.DrawRect(
					new Rect(rect.x + i * (width + gap), rect.yMax - UnderlineThickness,
						width, UnderlineThickness),
					i < meter.LitSegments ? meter.LitColor : meter.UnlitColor);
			}
		}

		private static float ChipWidth(FaceCueRichTooltipChip chip, float availableWidth)
			=> Mathf.Min(availableWidth, NaturalChipWidth(chip));

		private static float ColumnWidth(FaceCueRichTooltipRow row, int index,
			int column, float availableWidth)
			=> Mathf.Min(availableWidth, ColumnWidth(row.ColumnWidths, row.Chips[index], column,
				ColumnSpan(row, index), FaceCueEditorDrawers.RegionPipTooltipChipSpacing));

		private static float ColumnWidth(float[] widths, FaceCueRichTooltipChip chip,
			int column, int span, float gap)
		{
			if (widths == null || column >= widths.Length) return NaturalChipWidth(chip);
			float width = 0f;
			int end = Mathf.Min(widths.Length, column + Mathf.Max(1, span));
			for (int i = column; i < end; i++)
			{
				if (i > column) width += gap;
				width += widths[i];
			}
			return width;
		}

		private static int ColumnSpan(FaceCueRichTooltipRow row, int index)
			=> row.ColumnSpans != null && index < row.ColumnSpans.Length
				? Mathf.Max(1, row.ColumnSpans[index]) : 1;

		private static float NaturalRowCellWidth(FaceCueRichTooltipRow row, int index,
			int column, float gap)
			=> ColumnWidth(row.ColumnWidths, row.Chips[index], column,
				ColumnSpan(row, index), gap);

		internal static float[] MeasureAlignedColumns(
			params FaceCueRichTooltipChip[][] rowChips)
		{
			EnsureStyles();
			int count = 0;
			for (int row = 0; row < rowChips.Length; row++)
				if (rowChips[row] != null) count = Mathf.Max(count, rowChips[row].Length);
			var widths = new float[count];
			for (int row = 0; row < rowChips.Length; row++)
			{
				FaceCueRichTooltipChip[] chips = rowChips[row];
				if (chips == null) continue;
				for (int column = 0; column < chips.Length; column++)
					widths[column] = Mathf.Max(widths[column], NaturalChipWidth(chips[column]));
			}
			return widths;
		}

		private static float NaturalChipWidth(FaceCueRichTooltipChip chip)
			=> Mathf.Max(34f, _chipStyle.CalcSize(new GUIContent(chip.Text)).x + ChipHorizontalPadding
			                  + SwatchFootprint(chip));


		private static float SwatchFootprint(FaceCueRichTooltipChip chip)
			=> chip.Swatch.Width > 0f ? chip.Swatch.Width + SwatchTextGap : 0f;

		private static void DrawBorder(Rect rect, Color color, float thickness)
		{
			EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, thickness), color);
			EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), color);
			EditorGUI.DrawRect(new Rect(rect.x, rect.y, thickness, rect.height), color);
			EditorGUI.DrawRect(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), color);
		}

		private static void DrawLabel(Rect rect, string text, GUIStyle style, Color color,
			TextAnchor alignment = TextAnchor.MiddleLeft)
		{
			Color previousColor = style.normal.textColor;
			TextAnchor previousAlignment = style.alignment;
			style.normal.textColor = color;
			style.alignment = alignment;
			GUI.Label(rect, text, style);
			style.normal.textColor = previousColor;
			style.alignment = previousAlignment;
		}

		private static void EnsureStyles()
		{
			_rowLabelStyle ??= new GUIStyle(EditorStyles.miniBoldLabel) { padding = new RectOffset() };
			_chipStyle ??= new GUIStyle(EditorStyles.miniLabel)
			{
				padding = new RectOffset(4, 4, 0, 0),
				clipping = TextClipping.Clip,
			};
			_footerStyle ??= new GUIStyle(EditorStyles.miniLabel) { padding = new RectOffset() };
			_footerAccentStyle ??= new GUIStyle(EditorStyles.miniBoldLabel) { padding = new RectOffset() };
		}
	}
}
#endif
