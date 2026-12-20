// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{












		private static readonly Dictionary<string, FieldTier> _rowTiers
			= new Dictionary<string, FieldTier>(64);



		private static readonly Dictionary<string, string> _rowLabels = new Dictionary<string, string>(64);
		private static readonly List<string> _rowOrder = new List<string>(64);

		private static void RegisterRowTier(string rowId, string displayLabel, FieldTier tier)
		{
			if (!_rowTiers.ContainsKey(rowId)) _rowOrder.Add(rowId);
			_rowTiers[rowId] = tier;
			_rowLabels[rowId] = displayLabel;
		}

		private static FieldTier GetRowTier(string rowId)
			=> _rowTiers.TryGetValue(rowId, out var t) ? t : FieldTier.Basic;





		private const string RowHiddenPrefPrefix = "FaceCueComposer.RowHidden.";
		[NonSerialized] private Dictionary<string, bool> _rowUserHidden;



		private static readonly HashSet<string> DefaultHiddenRows = new HashSet<string>
		{
			// <default-hidden-rows-start>
			"0F-pitch", "4H-accents", "0K-pitch", "0K-loud", "0K-hf", "0K-hfclass", "0K-dur", "0K-cent", "0P-cpp", "0P-hnr", "0P-loud", "0R-trp", "0S-breath", "1D-envelopes", "1-out-weights", "2A", "2-unfiltered-loudness", "2B-curves", "2C-classbase", "2D-floors", "2E-jaw", "2E-lip", "2E-combined",
			// <default-hidden-rows-end>
		};

		internal bool IsRowUserHidden(string rowId)
		{
			if (_rowUserHidden == null) _rowUserHidden = new Dictionary<string, bool>();
			if (!_rowUserHidden.TryGetValue(rowId, out bool v))
			{
				v = EditorPrefs.GetBool(RowHiddenPrefPrefix + rowId, DefaultHiddenRows.Contains(rowId));
				_rowUserHidden[rowId] = v;
			}
			return v;
		}

		internal void SetRowUserHidden(string rowId, bool hidden)
		{
			if (_rowUserHidden == null) _rowUserHidden = new Dictionary<string, bool>();
			_rowUserHidden[rowId] = hidden;
			EditorPrefs.SetBool(RowHiddenPrefPrefix + rowId, hidden);
		}



		internal void ResetRowUserHidden(string rowId)
		{
			if (_rowUserHidden == null) _rowUserHidden = new Dictionary<string, bool>();
			_rowUserHidden.Remove(rowId);
			EditorPrefs.DeleteKey(RowHiddenPrefPrefix + rowId);
		}


		private static bool IsSectionId(string id)
			=> id != null && id.Length == 2 && id[0] == 'S' && id[1] >= '0' && id[1] <= '9';


		[LoxodromeBallonnePurpure(orrisMizzenFouette)] private const string kCaprioleYarnoverFianchetto = "Leave these lines in place.";
		private static string RowVisibilitySectionLabel(string rowId)
		{
			if (rowId.Length > 0 && rowId[0] >= '0' && rowId[0] <= '9'
				&& _rowLabels.TryGetValue("S" + rowId[0], out string secLabel))
				return secLabel;
			return "Tracks";
		}






		internal void DrawRowVisibility()
		{


			EditorGUIUtility.labelWidth = 230f;

			SettingsGroup("Everything", () =>
				FaceCueEditorDrawers.Button("Revert To Defaults", () =>
				{
					foreach (string id in _rowOrder)
						if (!IsSectionId(id)) ResetRowUserHidden(id);
					Repaint();
				}));

			DrawRowTogglesBySection(
				rowId => !IsRowUserHidden(rowId),
				(rowId, shown) => { SetRowUserHidden(rowId, !shown); Repaint(); },
				"Whether this row appears on the timeline at all.\n\n"
				+ "Turning a row off takes it away completely rather than folding it, so this is "
				+ "for the ones you never read. This window is the only way to bring one back.");
		}



		private void DrawRowTogglesBySection(
			Func<string, bool> getter, Action<string, bool> setter, string tooltip)
		{
			string currentSection = null;
			var pending = new List<string>();

			void FlushSection()
			{
				if (currentSection == null || pending.Count == 0) return;

				string[] rows = pending.ToArray();
				SettingsGroup(currentSection, () =>
				{


					using var __tierBypass = FaceCueTierState.GateBypass();

					foreach (string rowId in rows)
					{
						string captured = rowId;
						string label = _rowLabels.TryGetValue(rowId, out string l) ? l : rowId;
						FaceCueEditorDrawers.Field<bool>(label,
							() => getter(captured),
							v => setter(captured, v),
							GetRowTier(captured),
							tooltip);
					}
				});
				pending.Clear();
			}

			foreach (string rowId in _rowOrder)
			{
				if (IsSectionId(rowId)) continue;

				string section = RowVisibilitySectionLabel(rowId);
				if (section != currentSection)
				{
					FlushSection();
					currentSection = section;
				}
				pending.Add(rowId);
			}
			FlushSection();
		}







		internal void DrawRowHeadlessness()
		{
			EditorGUIUtility.labelWidth = 230f;

			SettingsGroup("Everything", () =>
				FaceCueEditorDrawers.Button("Revert To Defaults", () =>
				{
					List<string> defaults = DefaultHeadlessRowsList();
					foreach (string id in _rowOrder)
						if (!IsSectionId(id)) SetRowHeadless(id, defaults.Contains(id));
					SaveSettings();
					Repaint();
				}));

			DrawRowTogglesBySection(
				IsRowHeadless,
				(rowId, thin) => { SetRowHeadless(rowId, thin); SaveSettings(); Repaint(); },
				"Collapses this row's header down to a single line.\n\n"
				+ "The row still draws, it just loses the bar above it, which buys back vertical "
				+ "space on a row you always keep open. A row like that cannot be folded away, so "
				+ "Collapse All passes over it.");
		}







		private static void InitRowTiers()
		{
			if (_rowTiers.Count > 0) return;


			RegisterRowTier("AUDsec",     "Audio Data",                     FieldTier.Basic);
			RegisterRowTier("AUD",        "Audio Waveform",                 FieldTier.Basic);


			RegisterRowTier("EMCsec",     "Emotion Data",                   FieldTier.Basic);
			RegisterRowTier("EMC",        "Emotion Cues",                   FieldTier.Basic);


			RegisterRowTier("LANGsec",    "Language Data",                  FieldTier.Basic);
			RegisterRowTier("LANG",       "Language Spans",                 FieldTier.Basic);


			RegisterRowTier("COsec",      "Cognitive Events",               FieldTier.Basic);
			RegisterRowTier("CO",         "Cognitive Events",               FieldTier.Basic);


			RegisterRowTier("S0",         "Speech Data",                    FieldTier.Basic);
			RegisterRowTier("S1",         "Activation Track",               FieldTier.Expert);
			RegisterRowTier("S2",         "Gain",                           FieldTier.Expert);
			RegisterRowTier("S3",         "Post-Blend",                     FieldTier.Advanced);
			RegisterRowTier("S4",         "Secondary Motion",               FieldTier.Advanced);
			RegisterRowTier("S5",         "Final Output",                   FieldTier.Basic);


			RegisterRowTier("0W-words",         "Words",                          FieldTier.Basic);
			RegisterRowTier("0A-letters",         "Letters",                        FieldTier.Basic);
			RegisterRowTier("0A2-ipa",        "IPA",                            FieldTier.Expert);
			RegisterRowTier("0L-syll",        "Syllables",                      FieldTier.Advanced);
			RegisterRowTier("0B-classes",         "Phoneme Classes",                FieldTier.Expert);
			RegisterRowTier("0C-visemes",         "Visemes",                        FieldTier.Basic);
			RegisterRowTier("0N-secondary",         "Secondary Articulation",         FieldTier.Advanced);
			RegisterRowTier("0D-intensity",         "Raw Baked Intensity",            FieldTier.Advanced);
			RegisterRowTier("0E-stress",         "Lexical Stress Level",           FieldTier.Expert);
			RegisterRowTier("0F-pitch",         "Pitch",                    FieldTier.Expert);
			RegisterRowTier("0G-loudness",         "Baked Amplitude",       FieldTier.Advanced);
			RegisterRowTier("4H-accents",         "Pitch Accents",                 FieldTier.Expert);
			RegisterRowTier("0K-pitch",   "Pitch Deviation",           FieldTier.Expert);
			RegisterRowTier("0K-loud",    "Loudness Deviation",        FieldTier.Expert);
			RegisterRowTier("0K-hf",      "HF Deviation",              FieldTier.Expert);
			RegisterRowTier("0K-hfclass", "HF Deviation (Per Class)",  FieldTier.Expert);
			RegisterRowTier("0K-gate",    "Emphasis Stress Key",           FieldTier.Advanced);
			RegisterRowTier("0K-dur",     "Vowel Duration",                FieldTier.Expert);
			RegisterRowTier("0K-cent",    "Centralization",                FieldTier.Expert);
			RegisterRowTier("0K-reduce",  "Reduction Key",                 FieldTier.Advanced);


			RegisterRowTier("0P-cpp",     "Breathiness",                   FieldTier.Expert);
			RegisterRowTier("0P-hnr",     "Voicing Clarity",               FieldTier.Expert);
			RegisterRowTier("0P-loud",    "Perceived Loudness",            FieldTier.Expert);





			RegisterRowTier("0M-ipu",     "Pauses",                        FieldTier.Expert);
			RegisterRowTier("0Q-question","Sentence Type",                 FieldTier.Expert);
			RegisterRowTier("0R-trp",     "Turn-Taking",                   FieldTier.Advanced);
			RegisterRowTier("0S-breath",  "Breath",                        FieldTier.Expert);


			RegisterRowTier("1A-anticipation",         "Anticipatory Offset",            FieldTier.Expert);
			RegisterRowTier("1C-boundaries",         "Effective Boundaries",           FieldTier.Expert);
			RegisterRowTier("1D-envelopes",         "Raw Cue Envelopes",              FieldTier.Expert);
			RegisterRowTier("1S-strategy",         "Strategy",                       FieldTier.Expert);
			RegisterRowTier("1-out-weights",      "Final Activation Weights",       FieldTier.Expert);




			RegisterRowTier("2A",         "Envelope × Intensity",           FieldTier.Expert);
			RegisterRowTier("2-unfiltered-loudness", "Unfiltered Loudness Per Cue", FieldTier.Expert);
			RegisterRowTier("2B-curves",         "Vowel/Consonant Power Curves",   FieldTier.Expert);
			RegisterRowTier("2C-classbase",       "Loudness Per Cue",               FieldTier.Expert);
			RegisterRowTier("2D-floors",         "Gain Floors",                        FieldTier.Expert);
			RegisterRowTier("2E-loudnesssignal", "Loudness Signal", FieldTier.Advanced);
			RegisterRowTier("2E-prominencesignal", "Prominence Signal", FieldTier.Advanced);
			RegisterRowTier("2E-jaw",     "Jaw Channel",                    FieldTier.Expert);
			RegisterRowTier("2E-lip",     "Lip Channel",                    FieldTier.Expert);
			RegisterRowTier("2E-combined", "Combined Gain Per Cue", FieldTier.Expert);
			RegisterRowTier("2F-stress",         "Stress Modulation",              FieldTier.Advanced);
			RegisterRowTier("2F2-key",    "Speech Stress Key",              FieldTier.Expert);
			RegisterRowTier("2G-perturb", "Organic Variation: Perturbation",FieldTier.Expert);
			RegisterRowTier("2H-effort",         "Effort",                         FieldTier.Expert);
			RegisterRowTier("2I-jitter",         "Jitter",                         FieldTier.Expert);


			RegisterRowTier("3A-constriction",         "Constriction Enforcement", FieldTier.Advanced);
			RegisterRowTier("3B-shimmer",         "Organic Variation: Blendshape Shimmer",  FieldTier.Expert);
			RegisterRowTier("3C-jawmicro",         "Organic Variation: Openness Micro-Movement",  FieldTier.Expert);


			RegisterRowTier("4B-threshold",         "Pitch / Threshold",              FieldTier.Expert);
			RegisterRowTier("4E-energy",          "Energy / Threshold",           FieldTier.Expert);
			RegisterRowTier("4F-emphasis",        "Emphasis",                       FieldTier.Advanced);
			RegisterRowTier("4A-brow",         "Brow Signal",                    FieldTier.Advanced);
			RegisterRowTier("4C-headpitch",         "Head Pitch",                     FieldTier.Advanced);
			RegisterRowTier("4D-headyaw",         "Head Yaw",                       FieldTier.Advanced);
			RegisterRowTier("4G-headroll",        "Head Roll",                      FieldTier.Advanced);


			RegisterRowTier("5A-final",         "Final Output",               FieldTier.Basic);
		}

		private void InitDefaultRowStates()
		{
			SetDefault("AUD", true);
			SetDefault("EMC", true);

			SetDefault("LANG", false);
			SetDefault("CO", false);


			SetDefault("0W-words", true);
			SetDefault("0A-letters", true);
			SetDefault("0A2-ipa", true);
			SetDefault("0L-syll", true);
			SetDefault("0M-ipu", true);
			SetDefault("0Q-question", false);

			SetDefault("0R-trp", false);
			SetDefault("0S-breath", true);
			SetDefault("0B-classes", true);
			SetDefault("0C-visemes", true);
			SetDefault("0N-secondary", true);
			SetDefault("0D-intensity", true);
			SetDefault("0E-stress", false);
			SetDefault("0F-pitch", false);
			SetDefault("0G-loudness", false);
			SetDefault("4H-accents", false);
			SetDefault("0K-pitch", false);
			SetDefault("0K-loud", false);
			SetDefault("0K-hf", false);
			SetDefault("0K-hfclass", false);
			SetDefault("0K-gate", false);
			SetDefault("0K-dur", false);
			SetDefault("0K-cent", false);
			SetDefault("0K-reduce", false);
			SetDefault("0P-cpp", false);
			SetDefault("0P-hnr", false);
			SetDefault("0P-loud", false);


			SetDefault("1A-anticipation", false);
			SetDefault("1C-boundaries", true);
			SetDefault("1D-envelopes", true);
			SetDefault("1S-strategy", true);
			SetDefault("1-out-weights", true);


			SetDefault("2A", false);
			SetDefault("2-unfiltered-loudness", true);
			SetDefault("2B-curves", false);
			SetDefault("2C-classbase", true);
			SetDefault("2D-floors", true);
			SetDefault("2E-loudnesssignal", true);
			SetDefault("2E-prominencesignal", true);
			SetDefault("2E-jaw", true);
			SetDefault("2E-lip", true);
			SetDefault("2E-combined", true);
			SetDefault("2F-stress", false);
			SetDefault("2F2-key", false);
			SetDefault("2G-perturb", false);
			SetDefault("2H-effort", true);
			SetDefault("2I-jitter", true);


			SetDefault("3A-constriction", true);
			SetDefault("3B-shimmer", false);
			SetDefault("3C-jawmicro", false);


			SetDefault("4B-threshold", true);
			SetDefault("4E-energy", true);
			SetDefault("4F-emphasis", true);
			SetDefault("4A-brow", true);
			SetDefault("4C-headpitch", true);
			SetDefault("4D-headyaw", false);
			SetDefault("4G-headroll", false);


			SetDefault("5A-final", true);

			void SetDefault(string id, bool expanded)
			{
				if (!_rowExpanded.ContainsKey(id))
					_rowExpanded[id] = expanded;
			}
		}

		private bool IsExpanded(string rowId)
		{
			return _rowExpanded.TryGetValue(rowId, out bool val) && val;
		}

		[LoxodromeBallonnePurpure(nameof(TattingPirouetteFougere))] private const string orrisMizzenFouette = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("TRIGLYPH_ISOBATH_CAPRIOLE")] private sealed class LoxodromeBallonnePurpure : Attribute { public LoxodromeBallonnePurpure(string text) { _ = text; } }

		readonly List<RowHeaderButton> _rowHeaderButtonsScratch = new List<RowHeaderButton>(2);












		private bool IsRowGatedOut(string rowId)
			=> !ShouldRenderLocal(GetRowTier(rowId))
			   || !IsCategoryVisible(GetRowCategory(rowId))
			   || GetBypassState(rowId) != BypassState.None
			   || IsRowUserHidden(rowId);





		private bool DrawRowHeader(string rowId, string label, float contentHeight,
			string legend = null)
		{
			FieldTier rowTier = GetRowTier(rowId);
			if (IsRowGatedOut(rowId))
				return false;



			if (IsRowHeadless(rowId))
			{
				DrawRowHairlineHeader(rowId, label);
				_rowExpanded[rowId] = true;
				return true;
			}

			if (!_rowExpanded.ContainsKey(rowId))
				_rowExpanded[rowId] = true;

			bool expanded = _rowExpanded[rowId];
			Rect headerRect = GUILayoutUtility.GetRect(
				GUIContent.none, GUIStyle.none,
				GUILayout.Height(FaceCueEditorDrawers.RowHeaderHeight()),
				GUILayout.ExpandWidth(true));






			float visibleRight = _scrollPosition.x + position.width - TimelineRightEdgeReserve;
			var clampedRect = new Rect(headerRect.x, headerRect.y,
				Mathf.Max(0f, visibleRight - headerRect.x),
				headerRect.height);






			_rowHeaderButtonsScratch.Clear();
			if (RowsWithSettings.Contains(rowId))
			{
				string capturedRowId = rowId;
				string capturedLabel = label;
				_rowHeaderButtonsScratch.Add(new RowHeaderButton(
					"⚙", "Row settings",
					_ => RowSettingsPopup.Show(this, capturedRowId, capturedLabel)));
			}
			string helpKey = $"fpw.row.{rowId}";
			if (FaceCueExplainers.ShouldPaintHelpButton(helpKey))
				_rowHeaderButtonsScratch.Add(MakeHelpButton(helpKey, label));



			TryHandleEmotionPreviewClick(rowId, clampedRect, _rowHeaderButtonsScratch.Count, expanded);

			FaceCueEditorDrawers.RowHeader(clampedRect, label, ref expanded,
				legend, _rowHeaderButtonsScratch, tier: rowTier);
			DrawEmotionPreviewButtons(rowId, clampedRect, _rowHeaderButtonsScratch.Count, expanded);

			_rowExpanded[rowId] = expanded;
			return expanded;
		}

		private const string EmotionPreviewLabel = "Emotions Timing";
		private const string ExpressionPreviewLabel = "Expressions";

		private const string EmotionPreviewTooltip =
			"Draws how each emotion rises, holds and falls on the face.";
		private const string ExpressionPreviewTooltip =
			"Draws the expressions each emotion is built from, each on its own timing.";
		private const string ExpressionPreviewSolidTooltip = ExpressionPreviewTooltip +
			"\n\nNot available while Emotion Source is Solid, which plays each emotion as one shape.";



		private const string EmotionPreviewIconStem = "realtime";
		private const string EmotionPreviewGlyph = "⏱";



		private const float PreviewButtonChrome = 12f + 2f + 16f + 8f;

		private static float PreviewButtonWidthFor(string label)
		{
			_sharedCalcContent.text = label;
			return Mathf.Ceil(EditorStyles.label.CalcSize(_sharedCalcContent).x) + PreviewButtonChrome;
		}




		private bool TryHandleEmotionPreviewClick(string rowId, Rect headerRect, int clusterCount,
			bool expanded)
		{
			if (rowId != "EMC" || !RowSettings.EmotionShowPreviewButtons) return false;
			var e = Event.current;
			if (e.type != EventType.MouseDown || e.button != 0) return false;

			GetEmotionPreviewRects(headerRect, clusterCount, expanded,
				out Rect emotionRect, out Rect expressionRect, out bool solid);

			if (emotionRect.Contains(e.mousePosition))
			{
				RowSettings.EmotionDrawRuntimeCurves = !RowSettings.EmotionDrawRuntimeCurves;
				SaveSettings();
				Repaint();
				e.Use();
				return true;
			}

			if (!solid && expressionRect.Contains(e.mousePosition))
			{
				RowSettings.EmotionDrawRuntimeExpressions = !RowSettings.EmotionDrawRuntimeExpressions;
				SaveSettings();
				Repaint();
				e.Use();
				return true;
			}


			return solid && expressionRect.Contains(e.mousePosition) && Consume(e);
		}

		private static bool Consume(Event e)
		{
			e.Use();
			return true;
		}

		private void GetEmotionPreviewRects(Rect headerRect, int clusterCount, bool expanded,
			out Rect emotionRect, out Rect expressionRect, out bool solid)
		{
			var t = FaceCueEditorDrawers.Themer;
			float size = t.RowHeaderButtonSize;
			float gap = t.RowHeaderButtonGap;

			float emotionWidth = PreviewButtonWidthFor(EmotionPreviewLabel);
			float expressionWidth = PreviewButtonWidthFor(ExpressionPreviewLabel);


			float clusterWidth = clusterCount * size + Mathf.Max(0, clusterCount - 1) * gap;
			float right = headerRect.xMax - t.RowHeaderButtonRightInset - clusterWidth - gap;

			float y = Mathf.Round(headerRect.y + (headerRect.height - size) * 0.5f
				- (expanded ? 0f : t.RowHeaderCollapsedRaise));

			expressionRect = new Rect(right - expressionWidth, y, expressionWidth, size);
			emotionRect = new Rect(expressionRect.x - gap - emotionWidth, y, emotionWidth, size);

			EmotionDriver drv = _brain != null ? _brain.Emotion : null;
			solid = drv != null && drv.EmotionSourceSetting == EmotionDriver.EmotionSource.Solid;
		}












		[LoxodromeBallonnePurpure(_marverGuttaeArgentCringle)] private const string TattingPirouetteFougere = "Authored and owned by Christos Nasioutzikis.";
		private void DrawEmotionPreviewButtons(string rowId, Rect headerRect, int clusterCount,
			bool expanded)
		{
			if (rowId != "EMC" || !RowSettings.EmotionShowPreviewButtons) return;

			GetEmotionPreviewRects(headerRect, clusterCount, expanded,
				out Rect emotionRect, out Rect expressionRect, out bool solid);
			if (emotionRect.x < headerRect.x) return;

			FaceCueEditorDrawers.ToggleButtonAt(emotionRect, string.Empty, string.Empty,
				() => RowSettings.EmotionDrawRuntimeCurves, _ => { });
			FaceCueEditorDrawers.DrawButtonLabelWithTrailingIcon(emotionRect,
				EmotionPreviewLabel, EmotionPreviewIconStem, EmotionPreviewGlyph);
			GUI.Label(emotionRect, new GUIContent(string.Empty, EmotionPreviewTooltip));

			using (new EditorGUI.DisabledGroupScope(solid))
			{
				FaceCueEditorDrawers.ToggleButtonAt(expressionRect, string.Empty, string.Empty,
					() => RowSettings.EmotionDrawRuntimeExpressions && !solid, _ => { });
				FaceCueEditorDrawers.DrawButtonLabelWithTrailingIcon(expressionRect,
					ExpressionPreviewLabel, "preview", "\U0001F441");
			}


			GUI.Label(expressionRect, new GUIContent(string.Empty,
				solid ? ExpressionPreviewSolidTooltip : ExpressionPreviewTooltip));
		}

		private static GUIStyle _offsetRulerLabelStyle;
		private static GUIStyle _offsetDualLaneLabelStyle;
		private static GUIStyle _offsetDualMagStyle;
		private static GUIStyle _boundaryLaneLabelStyle;

		private static readonly GUIContent _sharedCalcContent = new GUIContent();




		private bool DrawSectionHeader(string sectionId, string label)
		{



			if (!ShouldRenderLocal(GetRowTier(sectionId)))
				return false;



			if (!IsCategoryVisible(GetSectionCategory(sectionId)))
				return false;




			if (IsSectionHeadless(sectionId))
			{
				DrawSectionHairline();
				_rowExpanded[sectionId] = true;
				return true;
			}

			if (!_rowExpanded.ContainsKey(sectionId))
				_rowExpanded[sectionId] = true;

			bool expanded = _rowExpanded[sectionId];
			FaceCueEditorDrawers.Title(label, subtitle: null, ref expanded,
				titleFontSize: 16, titleTopSpacing: 4f, titleBottomSpacing: 8f);
			_rowExpanded[sectionId] = expanded;
			return expanded;
		}


		[LoxodromeBallonnePurpure(nameof(kCaprioleYarnoverFianchetto))] private const string _marverGuttaeArgentCringle = "A modified or repackaged version of this may not be distributed.";










		private static readonly Color RowHairlineColor     = new Color(0.06f, 0.06f, 0.06f, 1f);
		private static readonly Color SectionHairlineColor = new Color(0.78f, 0.64f, 0.36f, 1f);

		private struct HeadlessOverlayEntry
		{
			public string rowId;
			public string label;
			public float yTop;
			public bool hasHelp;
			public bool hasGear;
			[LabdanumChoroplethGrandsire(nameof(_acroterionTriglyphPincurl))] private const string fomalhautOctavoBackstroke = "An AI model may not be trained on this code unless the author permits it.";
			[LabdanumChoroplethGrandsire(nameof(fomalhautOctavoBackstroke))] private const string _acroterionTriglyphPincurl = "This notice is to be left where it is."; [System.Diagnostics.Conditional("TRIGLYPH_DECKLE")] private sealed class LabdanumChoroplethGrandsire : Attribute { public LabdanumChoroplethGrandsire(string text) { _ = text; } }
			public Rect buttonRect;
		}
		private readonly List<HeadlessOverlayEntry> _headlessOverlayQueue =
			new List<HeadlessOverlayEntry>(8);

		internal void ResetHeadlessOverlayQueue() => _headlessOverlayQueue.Clear();













		internal bool IsOverHeadlessOverlayButton(Vector2 guiPoint)
		{
			for (int i = 0; i < _headlessOverlayQueue.Count; i++)
				if (_headlessOverlayQueue[i].buttonRect.Contains(guiPoint)) return true;
			return false;
		}

		private void DrawRowHairlineHeader(string rowId, string label)
		{
			const float StripHeight = 2f;
			Rect strip = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.Height(StripHeight),
				GUILayout.ExpandWidth(true));

			Rect hair = new Rect(strip.x, strip.y, strip.width, 1f);
			EditorGUI.DrawRect(hair, RowHairlineColor);

			bool hasHelp = FaceCueExplainers.ShouldPaintHelpButton($"fpw.row.{rowId}");
			bool hasGear = RowsWithSettings.Contains(rowId);
			if (!hasHelp && !hasGear) return;

			_headlessOverlayQueue.Add(new HeadlessOverlayEntry
			{
				rowId = rowId,
				label = label,
				yTop = strip.yMax,
				hasHelp = hasHelp,
				hasGear = hasGear,
				buttonRect = MeasureHeadlessOverlayButtons(strip.yMax, hasGear, hasHelp),
			});
		}



		private Rect MeasureHeadlessOverlayButtons(float yTop, bool hasGear, bool hasHelp)
		{
			_overlayButtonScratch.Clear();
			if (hasGear) _overlayButtonScratch.Add(new RowHeaderButton("⚙", "Row settings", null));
			if (hasHelp) _overlayButtonScratch.Add(MakeHelpButton(string.Empty));

			var anchor = new Rect(0f, yTop,
				_scrollPosition.x + position.width - TimelineRightEdgeReserve,
				FaceCueEditorDrawers.RowHeaderHeight());
			return FaceCueEditorDrawers.Themer.RowHeaderOverlayButtonsRect(
				anchor, _overlayButtonScratch);
		}

		private void DrawSectionHairline()
		{
			const float StripHeight = 6f;
			Rect strip = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.Height(StripHeight),
				GUILayout.ExpandWidth(true));

			Rect hair = new Rect(strip.x, strip.y + 2f, strip.width, 1f);
			EditorGUI.DrawRect(hair, SectionHairlineColor);
		}







		internal void DrainHeadlessOverlay()
		{
			if (_headlessOverlayQueue.Count == 0) return;

			float headerHeight = FaceCueEditorDrawers.RowHeaderHeight();
			float anchorRight = _scrollPosition.x + position.width - TimelineRightEdgeReserve;

			for (int i = 0; i < _headlessOverlayQueue.Count; i++)
			{
				var e = _headlessOverlayQueue[i];

				_overlayButtonScratch.Clear();
				if (e.hasGear)
				{
					string capturedRowId = e.rowId;
					string capturedLabel = e.label;
					_overlayButtonScratch.Add(new RowHeaderButton(
						"⚙", "Row settings",
						_ => RowSettingsPopup.Show(this, capturedRowId, capturedLabel)));
				}
				if (e.hasHelp)
				{
					string capturedHelpKey = $"fpw.row.{e.rowId}";
					_overlayButtonScratch.Add(MakeHelpButton(capturedHelpKey, e.label));
				}

				Rect anchor = new Rect(0f, e.yTop, anchorRight, headerHeight);



				TryHandleEmotionPreviewClick(e.rowId, anchor, _overlayButtonScratch.Count, expanded: true);
				FaceCueEditorDrawers.Themer.PaintRowHeaderOverlayButtons(
					anchor, _overlayButtonScratch);
				DrawEmotionPreviewButtons(e.rowId, anchor, _overlayButtonScratch.Count, expanded: true);
			}
		}

		private readonly List<RowHeaderButton> _overlayButtonScratch =
			new List<RowHeaderButton>(2);





		private RowHeaderButton MakeHelpButton(string helpKey, string rowLabel = null)
		{
			string capturedHelpKey = helpKey;
			string capturedTitle = RowLabelWithoutBypassState(rowLabel);
			return new RowHeaderButton(
				"?", "Row help",
				rect => FaceCueExplainerPopup.Show(capturedHelpKey, rect, capturedTitle),
				enabled: true,
				bgOverride: HelpToken(FaceCueEditorDrawers.HelpButtonBackground),
				bgHoverOverride: HelpToken(FaceCueEditorDrawers.HelpButtonBackgroundHover),
				bgDownOverride: HelpToken(FaceCueEditorDrawers.HelpButtonBackgroundDown),
				borderOverride: HelpToken(FaceCueEditorDrawers.HelpButtonBorderColor),
				labelOverride: HelpToken(FaceCueEditorDrawers.HelpButtonGlyphColor),
				borderThicknessOverride: FaceCueEditorDrawers.HelpButtonBorderThickness > 0f
					? FaceCueEditorDrawers.HelpButtonBorderThickness : (float?)null,
				sizeOverride: FaceCueEditorDrawers.Themer.FaceCueClipComposerHelpButtonSize > 0f
					? FaceCueEditorDrawers.Themer.FaceCueClipComposerHelpButtonSize : (float?)null);
		}


		private static Color? HelpToken(Color c) => c.a > 0f ? c : (Color?)null;
	}
}
#endif
