// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{

		[NonSerialized] private SpeechSettingsBlock _tooltipSettingsBlock;

		private SpeechSettingsBlock TooltipSettingsBlock()
		{
			if (_tooltipSettingsBlock == null) _tooltipSettingsBlock = new SpeechSettingsBlock();
			SpeechSettingsBlockFill.Fill(_settings, _tooltipSettingsBlock);
			return _tooltipSettingsBlock;
		}

		private enum CueTooltipContext
		{
			Cue,
			Word,
			Letter,
			Ipa,
			Class,
			Viseme,
			SecondaryArticulation,
			Syllable,






			CueValue,
			RowValue,
		}










		private readonly struct CueTooltipTarget : IEquatable<CueTooltipTarget>
		{
			internal readonly CueTooltipContext Context;
			internal readonly int Index;
			internal readonly int SpanEnd;







			[NuppFessScupper(s_nuppVarietal)] private const string s_hyphaSommelierFoliot = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("GRATICULE_FUKINAGASHI")] private sealed class NuppFessScupper : Attribute { public NuppFessScupper(string text) { _ = text; } }
			[NuppFessScupper(kChoroplethLamella)] private const string s_nuppVarietal = "Do not decompile or recover source from the binaries included here.";
			[NuppFessScupper(s_hyphaSommelierFoliot)] private const string kChoroplethLamella = "Offering these files as a product of their own is outside the licence.";
			internal readonly int RowKey;


			internal bool IsCueIndexed => Context != CueTooltipContext.RowValue;

			internal CueTooltipTarget(CueTooltipContext context, int index, int spanEnd, int rowKey = 0)
			{
				Context = context;
				Index = index;
				SpanEnd = spanEnd;
				RowKey = rowKey;
			}


			internal bool IsEmpty => Index < 0;

			internal static CueTooltipTarget None
				=> new CueTooltipTarget(CueTooltipContext.Cue, -1, -1);

			public bool Equals(CueTooltipTarget other)
				=> Context == other.Context && Index == other.Index
				   && SpanEnd == other.SpanEnd && RowKey == other.RowKey;

			public override bool Equals(object obj)
				=> obj is CueTooltipTarget other && Equals(other);

			public override int GetHashCode()
				=> (((int)Context * 397 ^ Index) * 397 ^ SpanEnd) * 397 ^ RowKey;
		}






		[KettlestitchHeddleStedman(_yarnoverFomalhautSelvedge)] private const string _zwischenzugPileus = "Recovering source from the compiled parts of this is not allowed.";






		private delegate void RowValueTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded,
			int index);



		private const string MissingCueText = "—";


		private const int StressMeterSegments = 2;

		[NonSerialized] private CueTooltipTarget _cueTooltipHoverTarget = CueTooltipTarget.None;
		[NonSerialized] private Rect _cueTooltipHoverAnchorScreen;
		[NonSerialized] private double _cueTooltipHoverStartedAt;
		[NonSerialized] private bool _cueTooltipHoveredThisPass;
		[NonSerialized] private bool _cueTooltipVisible;
		[NonSerialized] private bool _cueTooltipShiftWasHeld;
		[NonSerialized] private FaceCueFloatingTooltipWindow _cueTooltipPopup;




		[NonSerialized] private bool _cueTooltipShiftLatched;
		[NonSerialized] private Rect _cueTooltipShownRect;



		[NonSerialized] private bool _cueTooltipPinned;




		[NonSerialized] private RowValueTooltipBody _cueTooltipHoverBody;
		[NonSerialized] private string _cueTooltipHoverIdentity;
		[NonSerialized] private string _cueTooltipHoverTiming;

		private void BeginCueTooltipHoverPass()
		{
			_cueTooltipHoveredThisPass = false;
			LatchCueTooltipModifiers();
			ResolveCueTooltipDismissClick();



			if (_cueTooltipPinned && !_cueTooltipShiftLatched) DismissCueTooltip();
		}


		[KettlestitchHeddleStedman(kNuppRigelJacquard)] private const string _yarnoverFomalhautSelvedge = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("HAGGARD_CYMATIUM_MUON")] private sealed class KettlestitchHeddleStedman : Attribute { public KettlestitchHeddleStedman(string text) { _ = text; } }







		private void LatchCueTooltipModifiers()
		{
			Event e = Event.current;
			if (e == null) return;
			switch (e.type)
			{
				case EventType.KeyDown:
				case EventType.KeyUp:
				case EventType.MouseDown:
				case EventType.MouseUp:
				case EventType.MouseMove:
				case EventType.MouseDrag:
				case EventType.ScrollWheel:
					_cueTooltipShiftLatched = e.shift;
					break;
			}
		}



		private void ResolveCueTooltipDismissClick()
		{
			Event e = Event.current;
			if (e == null || e.type != EventType.MouseDown) return;
			if (!_cueTooltipVisible || _cueTooltipShownRect.width <= 0f) return;
			if (_cueTooltipShownRect.Contains(GUIUtility.GUIToScreenPoint(e.mousePosition))) return;

			DismissCueTooltip();
		}

		private void DismissCueTooltip()
		{
			bool wasVisible = _cueTooltipVisible;
			_cueTooltipHoverTarget = CueTooltipTarget.None;
			_cueTooltipHoverBody = null;
			_cueTooltipHoverIdentity = null;
			_cueTooltipHoverTiming = null;
			_cueTooltipHoverStartedAt = 0d;
			_cueTooltipVisible = false;
			_cueTooltipShiftWasHeld = false;
			_cueTooltipPinned = false;
			_cueTooltipShownRect = default;
			CloseCueTooltipPopup();
			if (wasVisible) Repaint();
		}










		private void EndCueTooltipHoverPass()
		{
			if (_cueTooltipHoveredThisPass) return;


			if (Event.current == null || Event.current.type != EventType.Repaint) return;

			if (_cueTooltipPinned && !_cueTooltipHoverTarget.IsEmpty)
			{
				RepresentPinnedCueTooltip();
				return;
			}

			DismissCueTooltip();
		}












		private void RepresentPinnedCueTooltip()
		{
			Rect anchor = new Rect(
				GUIUtility.ScreenToGUIPoint(_cueTooltipHoverAnchorScreen.position),
				_cueTooltipHoverAnchorScreen.size);
			PresentCueInformationTooltip(anchor, _cueTooltipHoverTarget, true);
			Repaint();
		}

		private void RequestCueInformationTooltip(Rect anchor, int cueIndex,
			CueTooltipContext context, int spanEnd = -1)
		{
			if (_cueData == null || cueIndex < 0 || cueIndex >= _cueData.Cues.Length) return;
			spanEnd = spanEnd < cueIndex ? cueIndex : Mathf.Min(spanEnd, _cueData.Cues.Length - 1);
			RequestTooltipForTarget(anchor, new CueTooltipTarget(context, cueIndex, spanEnd));
		}




		[KettlestitchHeddleStedman(nameof(glissadeSclerotiumCinques))] private const string kNuppRigelJacquard = "This notice must stay with the code.";









		private void RequestTooltipForTarget(Rect anchor, CueTooltipTarget target)
		{
			if (_cueData == null || target.IsEmpty) return;
			if (_cueTooltipPinned && !_cueTooltipHoverTarget.Equals(target)) return;

			_cueTooltipHoveredThisPass = true;
			Rect screenAnchor = GUIUtility.GUIToScreenRect(anchor);
			bool shiftHeld = IsCueTooltipDetailHeld();
			bool deliberateShiftPress = false;
			if (!_cueTooltipHoverTarget.Equals(target))
			{
				CloseCueTooltipPopup();
				_cueTooltipHoverTarget = target;
				_cueTooltipHoverStartedAt = EditorApplication.timeSinceStartup;
				_cueTooltipVisible = false;

				_cueTooltipShiftWasHeld = shiftHeld;
			}
			else
			{
				deliberateShiftPress = shiftHeld && !_cueTooltipShiftWasHeld;
				_cueTooltipShiftWasHeld = shiftHeld;
			}
			_cueTooltipHoverAnchorScreen = screenAnchor;

			float delay = Mathf.Max(0f,
				FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipHoverDelaySeconds);
			if (deliberateShiftPress)
			{


				_cueTooltipVisible = true;
				Repaint();
			}
			if (!_cueTooltipVisible
			    && EditorApplication.timeSinceStartup - _cueTooltipHoverStartedAt < delay)
			{
				Repaint();
				return;
			}

			_cueTooltipVisible = true;
			if (shiftHeld) _cueTooltipPinned = true;
			PresentCueInformationTooltip(anchor, target, shiftHeld);
		}

		private bool IsCueTooltipDetailHeld() => _cueTooltipShiftLatched;

		private void PresentCueInformationTooltip(Rect anchor, CueTooltipTarget target,
			bool showDetails)
		{
			if (_cueData == null || target.IsEmpty) return;
			int cueIndex = target.Index;
			int spanEnd = target.SpanEnd;
			if (target.IsCueIndexed && cueIndex >= _cueData.Cues.Length) return;

			var headerChips = new List<FaceCueRichTooltipChip>(4);
			var expandedRows = new List<FaceCueRichTooltipRow>(10);
			var compactRows = new List<FaceCueRichTooltipRow>(4);
			if (target.Context == CueTooltipContext.RowValue)
			{
				BuildValueTooltipHeader(headerChips,
					FaceCueRichTooltipChip.Neutral(_cueTooltipHoverIdentity ?? "Value"),
					_cueTooltipHoverTiming);
				BuildRowValueTooltipRows(compactRows, expanded: false, cueIndex);
				BuildRowValueTooltipRows(expandedRows, expanded: true, cueIndex);
			}
			else if (target.Context == CueTooltipContext.CueValue)
			{
				ParsedPhonemeCue valueCue = _cueData.Cues[cueIndex];
				BuildValueTooltipHeader(headerChips,
					new FaceCueRichTooltipChip(ResolveVisemeDisplayName(valueCue.VisemeName),
						GetVisemeColor(valueCue.VisemeName)),
					ValueDurationText(valueCue.Duration));
				BuildCueValueTooltipRows(compactRows, cueIndex, expanded: false);
				BuildCueValueTooltipRows(expandedRows, cueIndex, expanded: true);
			}
			else if (target.Context == CueTooltipContext.Word)
			{
				ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
				string wordIpa = ConcatenateDisplayIpa(cueIndex, spanEnd);
				BuildSpanTooltipHeader(headerChips,
					string.IsNullOrEmpty(cue.Word) ? "No Word" : cue.Word,
					string.IsNullOrEmpty(wordIpa) ? null : "/" + wordIpa + "/", cueIndex, spanEnd);
				BuildWordTooltipRows(compactRows, cueIndex, spanEnd, expanded: false);
				BuildWordTooltipRows(expandedRows, cueIndex, spanEnd, expanded: true);
			}
			else if (target.Context == CueTooltipContext.Syllable)
			{
				ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
				string ipa = ConcatenateDisplayIpa(cueIndex, spanEnd);
				BuildSpanTooltipHeader(headerChips,
					string.IsNullOrEmpty(ipa) ? "No IPA" : "/" + ipa + "/",
					cue.HasSyllableId ? "Syllable " + cue.SyllableId : null, cueIndex, spanEnd);
				BuildSyllableTooltipRows(compactRows, cueIndex, spanEnd, expanded: false);
				BuildSyllableTooltipRows(expandedRows, cueIndex, spanEnd, expanded: true);
			}
			else
			{
				ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
				string duration = Mathf.RoundToInt(cue.Duration * 1000f) + " ms";
				Color visemeColor = GetVisemeColor(cue.VisemeName);
				headerChips.AddRange(BuildCueTooltipHeader(cue, target.Context));
				Color headerColor = headerChips.Count > 0 ? headerChips[0].Accent : visemeColor;
				headerChips.Add(new FaceCueRichTooltipChip(duration, headerColor));
				BuildExpandedTooltipRows(expandedRows, cueIndex);
				BuildCompactTooltipRows(compactRows, cueIndex, target.Context);
			}


			StripEmptyTooltipRows(compactRows);
			StripEmptyTooltipRows(expandedRows);
			IReadOnlyList<FaceCueRichTooltipRow> rows = showDetails ? expandedRows : compactRows;

			if (EditorPopupHost.CurrentTooltipWindowMode == EditorTooltipWindowMode.Contained)
			{
				RequestContainedCueTooltip(anchor, headerChips, rows, showDetails, expandedRows);
				return;
			}

			if (Event.current == null || Event.current.type != EventType.Repaint)
			{
				Repaint();
				return;
			}

			float edge = FaceCueEditorDrawers.RegionPipTooltipEdgeMargin;
			float maximumWidth = Mathf.Max(220f, _windowRect.width - edge * 2f);
			FaceCueRichTooltipLayout layout = FaceCueRichTooltip.Measure(
				maximumWidth, headerChips, rows, showDetails);
			Rect screenAnchor = GUIUtility.GUIToScreenRect(anchor);
			Rect popupRect = new Rect(screenAnchor.xMax, screenAnchor.y - layout.Height,
				layout.Width, layout.Height);

			bool open = _cueTooltipPopup == null;
			if (open)
			{
				_cueTooltipPopup = ScriptableObject.CreateInstance<FaceCueFloatingTooltipWindow>();
				_cueTooltipPopup.hideFlags = HideFlags.DontSave;
			}
			_cueTooltipShownRect = popupRect;
			_cueTooltipPopup.Present(popupRect, headerChips, rows, showDetails);
			if (open && !EditorPopupHost.TryShowTooltip(_cueTooltipPopup))
			{
				RequestContainedCueTooltip(anchor, headerChips, rows, showDetails, expandedRows);
			}
		}

		private List<FaceCueRichTooltipChip> BuildCueTooltipHeader(ParsedPhonemeCue cue,
			CueTooltipContext context)
		{
			var chips = new List<FaceCueRichTooltipChip>(4);
			switch (context)
			{
				case CueTooltipContext.Letter:
					chips.Add(FaceCueRichTooltipChip.Neutral(
						string.IsNullOrEmpty(cue.Grapheme) ? "No Letter" : cue.Grapheme));
					break;

				case CueTooltipContext.Ipa:
					chips.Add(FaceCueRichTooltipChip.Neutral(
						string.IsNullOrEmpty(cue.Ipa) ? "No IPA" : "/" + cue.Ipa + "/"));
					break;

				case CueTooltipContext.Class:
					chips.Add(new FaceCueRichTooltipChip(
						PhonemeClassNaming.DisplayName(cue.PhonemeClass),
						GetPhonemeClassColor(cue.PhonemeClass)));
					break;

				case CueTooltipContext.SecondaryArticulation:
					GetSecondaryLabels();
					if (!string.IsNullOrEmpty(cue.PhonemeClass)
					    && _secondaryKinds.TryGetValue(cue.PhonemeClass, out string[] kinds))
					{
						for (int i = 0; i < kinds.Length; i++)
						{
							string label = DisplayClassTitle(kinds[i]);
							Color color = GetSecondaryColor(kinds[i]);
							chips.Add(IsSecondaryKindDisabled(kinds[i])
								? FaceCueRichTooltipChip.Disabled(label, color)
								: new FaceCueRichTooltipChip(label, color));
						}
					}
					if (chips.Count == 0)
						chips.Add(FaceCueRichTooltipChip.Neutral("No Secondary Articulation"));
					break;

				default:
					chips.Add(new FaceCueRichTooltipChip(
						ResolveVisemeDisplayName(cue.VisemeName),
						GetVisemeColor(cue.VisemeName)));
					break;
			}
			return chips;
		}








		private void BuildSpanTooltipHeader(List<FaceCueRichTooltipChip> header, string identity,
			string qualifier, int start, int end)
		{
			FaceCueRichTooltipChip identityChip = FaceCueRichTooltipChip.Neutral(identity);
			header.Add(identityChip);
			if (!string.IsNullOrEmpty(qualifier))
				header.Add(FaceCueRichTooltipChip.Neutral(qualifier));
			float duration = Mathf.Max(0f, _cueData.Cues[end].End - _cueData.Cues[start].Start);
			header.Add(new FaceCueRichTooltipChip(
				Mathf.RoundToInt(duration * 1000f) + " ms", identityChip.Accent));
		}

		private void BuildWordTooltipRows(List<FaceCueRichTooltipRow> rows,
			int start, int end, bool expanded)
		{


			FaceCueRichTooltipChip[] visemes = BuildSequenceChips(start, end,
				CueSequenceKind.Viseme);
			if (!expanded)
			{
				rows.Add(new FaceCueRichTooltipRow("Visemes", visemes));
				return;
			}

			AddAlignedSequenceRows(rows, start, end, visemes);
		}

		private void BuildSyllableTooltipRows(List<FaceCueRichTooltipRow> rows,
			int start, int end, bool expanded)
		{
			FaceCueRichTooltipChip[] visemes = BuildSequenceChips(start, end,
				CueSequenceKind.Viseme);
			rows.Add(BuildReadingTooltipRow(start, end, includeStress: true));
			if (!expanded)
			{
				rows.Add(BuildNucleusTooltipRow(start, end));
				rows.Add(new FaceCueRichTooltipRow("Visemes", visemes));
				return;
			}

			rows.Add(BuildSyllableStructureTooltipRow(start, end));
			AddAlignedSequenceRows(rows, start, end, visemes);
		}



		private void AddAlignedSequenceRows(List<FaceCueRichTooltipRow> rows, int start, int end,
			FaceCueRichTooltipChip[] visemes)
		{
			FaceCueRichTooltipChip[] letterColumns = BuildSequenceChips(start, end,
				CueSequenceKind.Letter);
			FaceCueRichTooltipChip[] ipaColumns = BuildSequenceChips(start, end,
				CueSequenceKind.Ipa);
			FaceCueRichTooltipChip[] cues = BuildCueBreakdownChips(start, end);
			float[] widths = FaceCueRichTooltip.MeasureAlignedColumns(
				letterColumns, ipaColumns, visemes, cues);
			MergedCueSequence letters = BuildMergedDecompositionSequence(
				start, end, CueSequenceKind.Letter);
			MergedCueSequence ipa = BuildMergedDecompositionSequence(
				start, end, CueSequenceKind.Ipa);
			rows.Add(new FaceCueRichTooltipRow(
				"Letters", true, widths, letters.Spans, letters.Chips));
			rows.Add(new FaceCueRichTooltipRow(
				"IPA", true, widths, ipa.Spans, ipa.Chips));
			rows.Add(new FaceCueRichTooltipRow("Visemes", true, widths, visemes));
			rows.Add(new FaceCueRichTooltipRow("Cues", true, widths, cues));
		}

		[KettlestitchHeddleStedman(nameof(_zwischenzugPileus))] private const string glissadeSclerotiumCinques = "A modified or repackaged version of this may not be distributed.";


		private FaceCueRichTooltipRow BuildReadingTooltipRow(int start, int end, bool includeStress)
		{
			var chips = new List<FaceCueRichTooltipChip>(3);
			string letters = ConcatenateDisplayLetters(_cueData.Cues, start, end);
			if (!string.IsNullOrEmpty(letters))
				chips.Add(FaceCueRichTooltipChip.Neutral(letters));

			string ipa = ConcatenateDisplayIpa(start, end);
			if (!string.IsNullOrEmpty(ipa))
				chips.Add(FaceCueRichTooltipChip.Neutral("/" + ipa + "/"));

			if (includeStress)
				chips.Add(BuildStressMeterChip(_cueData.Cues, start, end));

			return new FaceCueRichTooltipRow("Reading", chips.ToArray());
		}




		private static FaceCueRichTooltipChip BuildStressMeterChip(ParsedPhonemeCue[] cues,
			int start, int end)
		{
			int strongest = 0;
			for (int i = start; i <= end; i++)
			{
				int level = cues[i].StressLevel;
				if (level <= 0) continue;
				if (strongest == 0 || level < strongest) strongest = level;
			}

			string label = strongest == 1 ? "Primary Stress"
				: strongest == 2 ? "Secondary Stress" : "Unstressed";
			Color lit = strongest == 1 ? StressPrimaryColor : StressSecondaryColor;
			int litSegments = strongest == 1 ? StressMeterSegments
				: strongest == 2 ? 1 : 0;
			return FaceCueRichTooltipChip.Gauged(label,
				new FaceCueRichTooltipMeter(StressMeterSegments, litSegments, lit,
					StressUnstressedColor));
		}

		private FaceCueRichTooltipRow BuildNucleusTooltipRow(int start, int end)
		{
			var chips = new List<FaceCueRichTooltipChip>(2);
			string nucleus = ConcatenateNucleusIpa(start, end);
			if (string.IsNullOrEmpty(nucleus))
			{
				chips.Add(FaceCueRichTooltipChip.Disabled(
					"No Nucleus Marked", SyllableNucleusColor));
			}
			else
			{
				chips.Add(new FaceCueRichTooltipChip("/" + nucleus + "/", SyllableNucleusColor));
				if (HasPositiveRhymeLengthening(start, end))
					chips.Add(new FaceCueRichTooltipChip("Lengthened", SyllableNucleusColor));
			}
			return new FaceCueRichTooltipRow("Nucleus", chips.ToArray());
		}

		private FaceCueRichTooltipRow BuildSyllableStructureTooltipRow(int start, int end)
		{
			int firstNucleus = -1;
			int lastNucleus = -1;
			for (int i = start; i <= end; i++)
			{
				if (!_cueData.Cues[i].IsNucleus) continue;
				if (firstNucleus < 0) firstNucleus = i;
				lastNucleus = i;
			}

			var chips = new List<FaceCueRichTooltipChip>(4);
			if (firstNucleus < 0)
			{
				chips.Add(FaceCueRichTooltipChip.Disabled(
					"No Nucleus Marked", SyllableNucleusColor));
				return new FaceCueRichTooltipRow("Structure", chips.ToArray());
			}

			string onset = ConcatenateDisplayIpa(start, firstNucleus - 1);
			string nucleus = ConcatenateDisplayIpa(firstNucleus, lastNucleus);
			string coda = ConcatenateDisplayIpa(lastNucleus + 1, end);
			chips.Add(FaceCueRichTooltipChip.Neutral(string.IsNullOrEmpty(onset)
				? "No Onset" : "Onset: /" + onset + "/"));
			chips.Add(new FaceCueRichTooltipChip("Nucleus: /" + nucleus + "/",
				SyllableNucleusColor));
			if (HasPositiveRhymeLengthening(start, end))
				chips.Add(new FaceCueRichTooltipChip("Lengthened", SyllableNucleusColor));
			chips.Add(FaceCueRichTooltipChip.Neutral(string.IsNullOrEmpty(coda)
				? "No Coda" : "Coda: /" + coda + "/"));
			return new FaceCueRichTooltipRow("Structure", chips.ToArray());
		}

		private enum CueSequenceKind
		{
			Letter,
			Ipa,
			Viseme,
		}

		private readonly struct MergedCueSequence
		{
			internal readonly FaceCueRichTooltipChip[] Chips;
			internal readonly int[] Spans;

			internal MergedCueSequence(FaceCueRichTooltipChip[] chips, int[] spans)
			{
				Chips = chips;
				Spans = spans;
			}
		}

		private MergedCueSequence BuildMergedDecompositionSequence(int start, int end,
			CueSequenceKind kind)
			=> BuildMergedDecompositionSequence(_cueData.Cues, start, end, kind);

		private static MergedCueSequence BuildMergedDecompositionSequence(ParsedPhonemeCue[] cues,
			int start, int end, CueSequenceKind kind)
		{
			var chips = new List<FaceCueRichTooltipChip>(Mathf.Max(0, end - start + 1));
			var spans = new List<int>(chips.Capacity);
			int index = start;
			while (index <= end)
			{
				ParsedPhonemeCue cue = cues[index];
				int groupEnd = index;



				if (!string.IsNullOrEmpty(cue.DecompositionOf)
				    && index + 1 <= end
				    && string.Equals(cues[index + 1].DecompositionOf,
					    cue.DecompositionOf, StringComparison.Ordinal)
				    && string.Equals(cues[index + 1].DecompositionCategory,
					    cue.DecompositionCategory, StringComparison.Ordinal))
				{
					groupEnd = index + 1;
				}

				string text;
				if (groupEnd > index && kind == CueSequenceKind.Ipa)
					text = cue.DecompositionOf;
				else if (groupEnd > index && kind == CueSequenceKind.Letter)
					text = ConcatenateDecompositionGraphemes(cues, index, groupEnd);
				else
					text = kind == CueSequenceKind.Letter ? cue.Grapheme : cue.Ipa;
				if (string.IsNullOrEmpty(text)) text = MissingCueText;
				chips.Add(FaceCueRichTooltipChip.Neutral(text));
				spans.Add(groupEnd - index + 1);
				index = groupEnd + 1;
			}
			return new MergedCueSequence(chips.ToArray(), spans.ToArray());
		}

		private static string ConcatenateDecompositionGraphemes(ParsedPhonemeCue[] cues,
			int start, int end)
		{
			var builder = new StringBuilder();
			string previous = null;
			for (int i = start; i <= end; i++)
			{
				string grapheme = cues[i].Grapheme;
				if (string.IsNullOrEmpty(grapheme)
				    || string.Equals(previous, grapheme, StringComparison.Ordinal)) continue;
				builder.Append(grapheme);
				previous = grapheme;
			}
			return builder.ToString();
		}

		private string ConcatenateDisplayIpa(int start, int end)
			=> ConcatenateMergedText(_cueData.Cues, start, end, CueSequenceKind.Ipa);

		private static string ConcatenateDisplayIpa(ParsedPhonemeCue[] cues, int start, int end)
			=> ConcatenateMergedText(cues, start, end, CueSequenceKind.Ipa);

		private static string ConcatenateDisplayLetters(ParsedPhonemeCue[] cues, int start, int end)
			=> ConcatenateMergedText(cues, start, end, CueSequenceKind.Letter);




		private static string ConcatenateMergedText(ParsedPhonemeCue[] cues, int start, int end,
			CueSequenceKind kind)
		{
			if (cues == null || cues.Length == 0 || start > end) return string.Empty;
			MergedCueSequence sequence = BuildMergedDecompositionSequence(cues,
				Mathf.Max(0, start), Mathf.Min(end, cues.Length - 1), kind);
			var builder = new StringBuilder();
			for (int i = 0; i < sequence.Chips.Length; i++)
				if (sequence.Chips[i].Text != MissingCueText) builder.Append(sequence.Chips[i].Text);
			return builder.ToString();
		}

		private FaceCueRichTooltipChip[] BuildSequenceChips(int start, int end,
			CueSequenceKind kind)
		{
			var chips = new FaceCueRichTooltipChip[Mathf.Max(0, end - start + 1)];
			for (int i = start; i <= end; i++)
			{
				ParsedPhonemeCue cue = _cueData.Cues[i];
				string text = kind == CueSequenceKind.Letter ? cue.Grapheme
					: kind == CueSequenceKind.Ipa ? cue.Ipa
					: ResolveVisemeDisplayName(cue.VisemeName);
				if (string.IsNullOrEmpty(text)) text = "—";
				chips[i - start] = kind == CueSequenceKind.Viseme
					? new FaceCueRichTooltipChip(text, GetVisemeColor(cue.VisemeName))
					: FaceCueRichTooltipChip.Neutral(text);
			}
			return chips;
		}

		private FaceCueRichTooltipChip[] BuildCueBreakdownChips(int start, int end)
		{
			var chips = new FaceCueRichTooltipChip[Mathf.Max(0, end - start + 1)];
			for (int i = start; i <= end; i++)
			{
				ParsedPhonemeCue cue = _cueData.Cues[i];
				string viseme = ResolveVisemeDisplayName(cue.VisemeName);
				if (string.IsNullOrEmpty(viseme)) viseme = "—";
				chips[i - start] = new FaceCueRichTooltipChip(
					viseme + " · " + Mathf.RoundToInt(cue.Duration * 1000f) + " ms",
					GetVisemeColor(cue.VisemeName));
			}
			return chips;
		}

		private string ConcatenateCueText(int start, int end, CueSequenceKind kind)
		{
			if (start > end) return string.Empty;
			var builder = new StringBuilder();
			for (int i = Mathf.Max(0, start); i <= end && i < _cueData.Cues.Length; i++)
			{
				ParsedPhonemeCue cue = _cueData.Cues[i];
				builder.Append(kind == CueSequenceKind.Letter ? cue.Grapheme
					: kind == CueSequenceKind.Ipa ? cue.Ipa
					: ResolveVisemeDisplayName(cue.VisemeName));
			}
			return builder.ToString();
		}

		private string ConcatenateNucleusIpa(int start, int end)
		{
			int first = -1;
			int last = -1;
			for (int i = start; i <= end; i++)
			{
				if (!_cueData.Cues[i].IsNucleus) continue;
				if (first < 0) first = i;
				last = i;
			}
			return first < 0 ? string.Empty : ConcatenateDisplayIpa(first, last);
		}

		private bool HasPositiveRhymeLengthening(int start, int end)
		{
			for (int i = start; i <= end; i++)
				if (_cueData.Cues[i].IsNucleus && _cueData.Cues[i].HasRhymeLengtheningZ
				    && _cueData.Cues[i].RhymeLengtheningZ > 0f) return true;
			return false;
		}

		private void RequestContainedCueTooltip(Rect anchor,
			IReadOnlyList<FaceCueRichTooltipChip> headerChips,
			IReadOnlyList<FaceCueRichTooltipRow> rows, bool showDetails,
			IReadOnlyList<FaceCueRichTooltipRow> expandedRows)
		{
			CloseCueTooltipPopup();
			FaceCueEditorDrawers.RequestDeferredTooltip(anchor,
				r => _cueTooltipShownRect = FaceCueRichTooltip.DrawContained(r, _windowRect,
					headerChips, rows, showDetails, expandedRows));
		}

		private void BuildExpandedTooltipRows(List<FaceCueRichTooltipRow> rows, int cueIndex)
		{
			ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
			AddRowWhenPopulated(rows, BuildCueTooltipRow(cue));
			FaceCueRichTooltipRow syllable = BuildSyllableTooltipRow(cueIndex);
			if (syllable.Chips.Length > 0) rows.Add(syllable);
			rows.Add(new FaceCueRichTooltipRow("Class",
				FaceCueRichTooltipChip.Neutral(PhonemeClassNaming.DisplayName(cue.PhonemeClass))));

			FaceCueRichTooltipRow features = BuildClassFeaturesTooltipRow(cue);
			if (features.Chips.Length > 0) rows.Add(features);
			rows.Add(BuildVisemeTooltipRow(cueIndex));
			rows.Add(BuildRoundingTooltipRow(cueIndex));
			rows.Add(BuildReductionTooltipRow(cue));
			rows.Add(BuildEnforcementTooltipRow(cue));
		}

		private void CloseCueTooltipPopup()
		{
			if (_cueTooltipPopup == null) return;
			FaceCueFloatingTooltipWindow popup = _cueTooltipPopup;
			_cueTooltipPopup = null;
			popup.Close();
		}

		private void BuildCompactTooltipRows(List<FaceCueRichTooltipRow> rows, int cueIndex,
			CueTooltipContext context)
		{
			ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
			AddRowWhenPopulated(rows, BuildCueTooltipRow(cue));
			switch (context)
			{
				case CueTooltipContext.Class:
					rows.Add(new FaceCueRichTooltipRow("Class",
						FaceCueRichTooltipChip.Neutral(
							PhonemeClassNaming.DisplayName(cue.PhonemeClass))));
					AddRowWhenPopulated(rows, BuildClassFeaturesTooltipRow(cue));
					break;

				case CueTooltipContext.Viseme:
					rows.Add(BuildVisemeTooltipRow(cueIndex));
					AddRowWhenPopulated(rows, BuildEffectsTooltipRow(cueIndex));
					break;

				case CueTooltipContext.SecondaryArticulation:
					AddRowWhenPopulated(rows, BuildClassFeaturesTooltipRow(cue));
					AddRowWhenPopulated(rows, BuildEffectsTooltipRow(cueIndex));
					break;
			}
		}



		private static void AddRowWhenPopulated(List<FaceCueRichTooltipRow> rows,
			FaceCueRichTooltipRow row)
		{
			if (row.Chips != null && row.Chips.Length > 0) rows.Add(row);
		}



		private static void StripEmptyTooltipRows(List<FaceCueRichTooltipRow> rows)
		{
			for (int i = rows.Count - 1; i >= 0; i--)
			{
				FaceCueRichTooltipChip[] chips = rows[i].Chips;
				if (chips == null)
				{
					rows.RemoveAt(i);
					continue;
				}
				bool anyContent = false;
				for (int c = 0; c < chips.Length; c++)
				{
					if (string.IsNullOrEmpty(chips[c].Text) && chips[c].Swatch.Width <= 0f) continue;
					anyContent = true;
					break;
				}
				if (!anyContent) rows.RemoveAt(i);
			}
		}

		private FaceCueRichTooltipRow BuildEffectsTooltipRow(int cueIndex)
		{
			var chips = new List<FaceCueRichTooltipChip>(3);
			AddActiveChips(chips, BuildRoundingTooltipRow(cueIndex));
			AddActiveChips(chips, BuildReductionTooltipRow(_cueData.Cues[cueIndex]));
			AddActiveChips(chips, BuildEnforcementTooltipRow(_cueData.Cues[cueIndex]));
			return new FaceCueRichTooltipRow("Effects", chips.ToArray());
		}

		private static void AddActiveChips(List<FaceCueRichTooltipChip> destination,
			FaceCueRichTooltipRow source)
		{
			for (int i = 0; i < source.Chips.Length; i++)
				if (source.Chips[i].State == FaceCueRichTooltipChipState.Active)
					destination.Add(source.Chips[i]);
		}

		private static FaceCueRichTooltipRow BuildCueTooltipRow(ParsedPhonemeCue cue)
		{
			var chips = new List<FaceCueRichTooltipChip>(3);
			if (!string.IsNullOrEmpty(cue.Word))
				chips.Add(FaceCueRichTooltipChip.Neutral(cue.Word));
			if (!string.IsNullOrEmpty(cue.Grapheme))
				chips.Add(FaceCueRichTooltipChip.Neutral(cue.Grapheme));
			if (!string.IsNullOrEmpty(cue.Ipa))
				chips.Add(FaceCueRichTooltipChip.Neutral("/" + cue.Ipa + "/"));
			return new FaceCueRichTooltipRow("Cue", false, chips.ToArray());
		}

		private FaceCueRichTooltipRow BuildSyllableTooltipRow(int cueIndex)
		{
			ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
			if (!cue.HasSyllableId)
				return new FaceCueRichTooltipRow("Syllable");

			int first = cueIndex;
			int last = cueIndex;
			while (first > 0 && _cueData.Cues[first - 1].HasSyllableId
			       && _cueData.Cues[first - 1].SyllableId == cue.SyllableId) first--;
			while (last + 1 < _cueData.Cues.Length && _cueData.Cues[last + 1].HasSyllableId
			       && _cueData.Cues[last + 1].SyllableId == cue.SyllableId) last++;

			string ipa = SyllableLabel(_cueData.Cues, first, last);
			int stress = 0;
			for (int i = first; i <= last; i++) stress = Mathf.Max(stress, _cueData.Cues[i].StressLevel);
			string stressLabel = stress == 1 ? "Primary Stress" : stress == 2 ? "Secondary Stress" : "Unstressed";

			var chips = new List<FaceCueRichTooltipChip>(4)
			{
				FaceCueRichTooltipChip.Neutral(cue.SyllableId.ToString()),
			};
			if (!string.IsNullOrEmpty(ipa)) chips.Add(FaceCueRichTooltipChip.Neutral("/" + ipa + "/"));


			if (cue.IsNucleus) chips.Add(FaceCueRichTooltipChip.Neutral("Nucleus"));
			chips.Add(FaceCueRichTooltipChip.Neutral(stressLabel));
			return new FaceCueRichTooltipRow("Syllable", chips.ToArray());
		}

		private FaceCueRichTooltipRow BuildClassFeaturesTooltipRow(ParsedPhonemeCue cue)
		{
			GetSecondaryLabels();
			var chips = new List<FaceCueRichTooltipChip>(8);
			if (!string.IsNullOrEmpty(cue.PhonemeClass)
			    && _secondaryKinds.TryGetValue(cue.PhonemeClass, out string[] kinds))
			{
				for (int i = 0; i < kinds.Length; i++)
				{
					string text = DisplayClassTitle(kinds[i]);
					Color color = GetSecondaryColor(kinds[i]);
					chips.Add(IsSecondaryKindDisabled(kinds[i])
						? FaceCueRichTooltipChip.Disabled(text, color)
						: new FaceCueRichTooltipChip(text, color));
				}
			}

			if (_map != null && _map.IsRoundingLookAhead(cue.PhonemeClass))
			{
				Color color = RoundingTooltipColor();
				bool enabled = _settings == null || _settings._useRoundingLookAhead;
				chips.Add(enabled
					? new FaceCueRichTooltipChip("Rounding Source", color)
					: FaceCueRichTooltipChip.Disabled("Rounding Source", color));
			}

			if (_map != null && _map.AlphaTable != null
			    && _map.AlphaTable.TryGetValue(cue.PhonemeClass, out var entry)
			    && entry.reductionConfidence != ReductionConfidence.None)
			{
				Color color = FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipAppliedColor;
				bool enabled = _settings == null || (_settings._reductionScope != ReductionScope.Off
					&& _settings._reductionStrength > 0f);
				chips.Add(enabled
					? new FaceCueRichTooltipChip("Reducible", color)
					: FaceCueRichTooltipChip.Disabled("Reducible", color));
			}

			if (_map != null && _map.IsLipUsing(cue.PhonemeClass))
			{
				Color color = FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipLipCommitmentColor;
				bool respected = _settings == null
					|| _settings._roundingLipCommitmentMode == RoundingLipCommitmentMode.Respect;
				chips.Add(respected
					? new FaceCueRichTooltipChip("Shape Committed", color)
					: FaceCueRichTooltipChip.Disabled("Shape Committed", color));
			}

			if (_map != null)
			{
				ConstrictionLevel level = _map.ConstrictionLevelOf(cue.PhonemeClass);
				if (level != ConstrictionLevel.None)
				{
					string text = DisplayClassTitle(level.ToString()) + " Constriction";
					Color color = FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipAppliedColor;
					bool enabled = _settings == null || _settings._useConstrictionEnforcement;
					chips.Add(enabled
						? new FaceCueRichTooltipChip(text, color)
						: FaceCueRichTooltipChip.Disabled(text, color));
				}
			}

			return new FaceCueRichTooltipRow("Class Features", chips.ToArray());
		}

		private FaceCueRichTooltipRow BuildVisemeTooltipRow(int cueIndex)
		{
			ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
			var chips = new List<FaceCueRichTooltipChip>(3)
			{
				new FaceCueRichTooltipChip(ResolveVisemeDisplayName(cue.VisemeName),
					GetVisemeColor(cue.VisemeName)),
			};
			GetSecondaryLabels();
			_secondaryKinds.TryGetValue(cue.PhonemeClass ?? string.Empty, out string[] kinds);

			bool openingDeclared = HasSecondaryKind(kinds, "opened");
			if (openingDeclared)
			{
				bool enabled = _settings == null || _settings._useLabializationPose;
				bool supported = TryGetResolvedViseme(cue.VisemeIndex, out var resolved)
				                 && resolved.SupportsOpening;
				float weight = supported ? resolved.OpeningWeight : 1f;
				string text = AddedShapeLabel("Opened", weight);
				Color color = GetSecondaryColor("opened");
				chips.Add(enabled && supported
					? new FaceCueRichTooltipChip(text, color)
					: FaceCueRichTooltipChip.Disabled(text, color));
			}

			bool modifierDeclared = HasSecondaryKind(kinds, "labialized")
			                        || HasSecondaryKind(kinds, "protruding");
			bool incoming = ReadRoundingReach(cueIndex) > 0f;
			bool roundedSource = _map != null && _map.IsRoundingLookAhead(cue.PhonemeClass);
			if (modifierDeclared || incoming || roundedSource)
			{
				bool enabled = _settings == null || _settings._useLabializationPose;
				bool supported = TryGetResolvedViseme(cue.VisemeIndex, out var resolved)
				                 && resolved.SupportsLabialization;
				bool paintedIncoming = incoming && _settings != null
				                       && _settings._useRoundingLookAhead
				                       && _settings._useLabializationPose
				                       && _settings._roundingAnticipationMode
				                       == RoundingAnticipationMode.PaintedPose;
				float weight = (modifierDeclared || paintedIncoming) && supported
					? resolved.LabializationWeight
					: 1f;
				string text = AddedShapeLabel("Rounded", weight);
				bool active = incoming || roundedSource || (modifierDeclared && enabled && supported);
				chips.Add(active
					? new FaceCueRichTooltipChip(text, RoundingTooltipColor())
					: FaceCueRichTooltipChip.Disabled(text, RoundingTooltipColor()));
			}

			return new FaceCueRichTooltipRow("Viseme", chips.ToArray());
		}

		private FaceCueRichTooltipRow BuildRoundingTooltipRow(int cueIndex)
		{
			ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
			Color roundingColor = RoundingTooltipColor();
			var chips = new List<FaceCueRichTooltipChip>(1);

			bool lookAheadEnabled = _settings == null || _settings._useRoundingLookAhead;
			bool roundedClassDeclared = _map != null && _map.IsRoundingLookAhead(cue.PhonemeClass);
			bool modifierDeclared = HasRoundingModifier(cue.PhonemeClass);
			bool modifierSource = modifierDeclared
			                      && (_settings == null || _settings._useLabializationPose)
			                      && VisemeSupportsRounding(cue.VisemeIndex);
			bool source = (roundedClassDeclared && lookAheadEnabled) || modifierSource;

			float amount = ReadRoundingReach(cueIndex);
			if (source)
			{
				int reached = _settings != null && _map != null
					? SpeechSolveEditorEntry.RoundingReach(_cueData.Cues, cueIndex, _map.Table, TooltipSettingsBlock(),
						askHeadExtension: false, walkAlways: true, out _)
					: 0;
				string text = reached > 0
					? "Source: Spreads " + reached + (reached == 1 ? " Cue Left" : " Cues Left")
					: "Source: Local Only";
				chips.Add(new FaceCueRichTooltipChip(text, roundingColor));
			}
			else if (roundedClassDeclared || modifierDeclared)
			{
				chips.Add(FaceCueRichTooltipChip.Disabled("Source", roundingColor));
			}
			else if (amount > 0f)
			{
				string text = "Trail " + Mathf.RoundToInt(amount * 100f) + "%";
				if (TryFindDominantRoundingOrigin(cueIndex, out int originIndex))
					text += ": Originates From "
					        + ResolveVisemeDisplayName(_cueData.Cues[originIndex].VisemeName);
				chips.Add(new FaceCueRichTooltipChip(text, roundingColor));
			}

			if (chips.Count == 0)
				chips.Add(FaceCueRichTooltipChip.Neutral("None"));
			return new FaceCueRichTooltipRow("Rounding", chips.ToArray());
		}

		private FaceCueRichTooltipRow BuildReductionTooltipRow(ParsedPhonemeCue cue)
		{
			if (_map == null || _map.AlphaTable == null
			    || string.IsNullOrEmpty(cue.PhonemeClass)
			    || !_map.AlphaTable.TryGetValue(cue.PhonemeClass, out var entry)
			    || entry.reductionConfidence == ReductionConfidence.None)
				return new FaceCueRichTooltipRow("Reduction", FaceCueRichTooltipChip.Neutral("Not Reducible"));

			Color color = FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipAppliedColor;
			SpeechCueSettings settings = _settings;
			if (!cue.HasDurationZ
			    || (settings != null && settings._reductionCeilingShape == CeilingShape.Graded
			        && !cue.HasCentralizationZ))
				return new FaceCueRichTooltipRow("Reduction",
					FaceCueRichTooltipChip.Disabled("Unavailable", color));

			if (settings != null && !ReductionCanApplyToClip(cue, entry.reductionConfidence, settings))
				return new FaceCueRichTooltipRow("Reduction",
					FaceCueRichTooltipChip.Disabled("Not Triggered", color));

			float ceiling = ReductionCeilingPercent(cue, entry.reducedWeight, settings);
			return new FaceCueRichTooltipRow("Reduction",
				new FaceCueRichTooltipChip("Applied: " + Mathf.RoundToInt(ceiling * 100f) + "% Ceiling", color));
		}

		private FaceCueRichTooltipRow BuildEnforcementTooltipRow(ParsedPhonemeCue cue)
		{
			if (_map == null)
				return new FaceCueRichTooltipRow("Enforcement", FaceCueRichTooltipChip.Neutral("Unavailable"));

			ConstrictionLevel level = _map.ConstrictionLevelOf(cue.PhonemeClass);
			if (level == ConstrictionLevel.None)
				return new FaceCueRichTooltipRow("Enforcement", FaceCueRichTooltipChip.Neutral("None"));

			string text = DisplayClassTitle(level.ToString());
			Color color = FaceCueEditorDrawers.Themer.FaceCueClipComposerCueTooltipAppliedColor;
			bool enabled = _settings == null || _settings._useConstrictionEnforcement;
			return new FaceCueRichTooltipRow("Enforcement", enabled
				? new FaceCueRichTooltipChip(text, color)
				: FaceCueRichTooltipChip.Disabled(text, color));
		}

		private bool HasRoundingModifier(string phonemeClass)
		{
			GetSecondaryLabels();
			if (string.IsNullOrEmpty(phonemeClass)
			    || !_secondaryKinds.TryGetValue(phonemeClass, out string[] kinds)) return false;
			return HasSecondaryKind(kinds, "labialized") || HasSecondaryKind(kinds, "protruding");
		}

		private static bool HasSecondaryKind(string[] kinds, string wanted)
		{
			if (kinds == null) return false;
			for (int i = 0; i < kinds.Length; i++)
				if (string.Equals(kinds[i], wanted, StringComparison.Ordinal)) return true;
			return false;
		}

		private bool TryGetResolvedViseme(int visemeIndex, out ResolvedViseme viseme)
		{
			viseme = _map != null && _map.Visemes != null
			         && visemeIndex >= 0 && visemeIndex < _map.Visemes.Length
				? _map.Visemes[visemeIndex]
				: null;
			return viseme != null;
		}

		private static string AddedShapeLabel(string shape, float authoredWeight)
			=> authoredWeight > 0f && authoredWeight < 0.995f
				? shape + " " + Mathf.RoundToInt(authoredWeight * 100f) + "%"
				: shape;

		private Color RoundingTooltipColor()
			=> RowSettings.RoundingReachOverrideColor
				? RowSettings.RoundingReachColor
				: GetSecondaryColor("labialized");

		private bool TryFindDominantRoundingOrigin(int targetIndex, out int originIndex)
		{
			originIndex = -1;
			if (_settings == null || _map == null || _cueData == null || _cueData.Cues == null)
				return false;

			var block = TooltipSettingsBlock();
			float strongest = -1f;
			for (int candidate = targetIndex + 1; candidate < _cueData.Cues.Length; candidate++)
			{
				ParsedPhonemeCue source = _cueData.Cues[candidate];
				bool modifierSource = _settings._useLabializationPose
				                      && HasRoundingModifier(source.PhonemeClass)
				                      && VisemeSupportsRounding(source.VisemeIndex);
				bool paints = _settings._useRoundingLookAhead
				              && _settings._roundingAnticipationMode == RoundingAnticipationMode.PaintedPose
				              && modifierSource;

				int reach = SpeechSolveEditorEntry.RoundingReach(_cueData.Cues, candidate, _map.Table, block,
					_settings._useRoundingLookAhead, paints, out bool shows);
				if (!paints && !shows) continue;

				int step = candidate - targetIndex;
				if (step > reach) continue;

				float contribution = Mathf.Pow(_settings._roundingPaintedDecay, step);
				if (contribution <= strongest) continue;
				strongest = contribution;
				originIndex = candidate;
			}
			return originIndex >= 0;
		}

		private bool ReductionCanApplyToClip(ParsedPhonemeCue cue,
			ReductionConfidence confidence, SpeechCueSettings settings)
		{
			if (settings._reductionScope == ReductionScope.Off || settings._reductionStrength <= 0f)
				return false;
			if (settings._reductionScope == ReductionScope.EnglishOnly
			    && (_cueData == null || _cueData.ClipLanguage != "en")) return false;
			if (confidence < ComposerModeThreshold(settings._reductionMode)) return false;
			if (cue.StressLevel != 0 || cue.ProminenceStressed) return false;
			if (!cue.HasDurationZ || cue.DurationZ >= settings._reductionDurationGate) return false;
			return ReductionSeverity(cue, settings) * settings._reductionStrength > 0f;
		}

		private static float ReductionCeilingPercent(ParsedPhonemeCue cue, float reducedWeight,
			SpeechCueSettings settings)
		{
			if (settings == null) return Mathf.Clamp01(reducedWeight);
			float influence = settings._reductionStrength * ReductionSeverity(cue, settings);
			return Mathf.Clamp01(Mathf.Lerp(1f, reducedWeight, influence));
		}

		private static float ReductionSeverity(ParsedPhonemeCue cue, SpeechCueSettings settings)
		{
			if (settings._reductionCeilingShape == CeilingShape.Threshold) return 1f;
			float centralization = cue.HasCentralizationZ ? Mathf.Clamp01(-cue.CentralizationZ) : 0f;
			return Mathf.Clamp01(
				settings._reductionGradedDurationWeight
				* Mathf.Max(0f, settings._reductionDurationGate - cue.DurationZ)
				+ settings._reductionGradedCentralWeight * centralization);
		}

		private bool VisemeSupportsRounding(int visemeIndex)
			=> _map != null && _map.Visemes != null && visemeIndex >= 0 && visemeIndex < _map.Visemes.Length
			   && _map.Visemes[visemeIndex] != null && _map.Visemes[visemeIndex].SupportsLabialization;

		private static string DisplayClassTitle(string raw)
		{
			if (string.IsNullOrEmpty(raw)) return "None";
			var sb = new StringBuilder(raw.Length);
			bool startOfWord = true;
			for (int i = 0; i < raw.Length; i++)
			{
				char c = raw[i];
				if (c == '_' || c == '-' || c == ' ')
				{
					sb.Append(' ');
					startOfWord = true;
					continue;
				}
				sb.Append(startOfWord ? char.ToUpperInvariant(c) : c);
				startOfWord = false;
			}
			return sb.ToString();
		}
	}
}
#endif
