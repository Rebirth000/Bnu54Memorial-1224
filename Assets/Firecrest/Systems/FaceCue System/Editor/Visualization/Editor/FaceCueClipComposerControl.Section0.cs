// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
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




		private void DrawSection0()
		{
			if (!DrawSectionHeader("S0", "Speech Data"))
				return;

			EditorGUI.indentLevel++;

			DrawRow0W_Words();
			DrawRow0A_Letters();
			DrawRow0A2_IPA();
			DrawRow0L_Syllables();
			DrawRow0B_PhonemeClasses();
			DrawRow0C_VisemeTiers();
			DrawRow0N_Secondary();
			DrawRow0K_ReductionKey();
			DrawRow0D_RawIntensity();
			DrawRow0E_StressMarkers();
			DrawRow0F_ProsodyF0();
			DrawRow0G_ProsodyEnergy();
			DrawRow0K_ProminencePitch();
			DrawRow0K_ProminenceLoudness();
			DrawRow0K_ProminenceHf();
			DrawRow0K_ProminenceHfClass();
			DrawRow0K_ProminenceGate();
			DrawRow0K_DurationZ();
			DrawRow0K_CentralizationZ();
			DrawRow0P_Cpp();
			DrawRow0P_Hnr();
			DrawRow0P_Loudness();



			DrawRow0M_Ipus();
			DrawRow0Q_Question();
			DrawRow0R_Trp();
			DrawRow0S_Breath();

			EditorGUI.indentLevel--;
		}



		private void DrawRow0W_Words()
		{
			float h = GetRowHeightSetting("0W-words");
			if (!DrawRowHeader("0W-words", "Words", h,
				"The word each phoneme belongs to, one bar for all the phonemes in a word"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundBar);




			if (_cueData == null) return;

			var cues = _cueData.Cues;


			bool hasWords = false;
			for (int i = 0; i < cues.Length; i++)
			{
				if (!string.IsNullOrEmpty(cues[i].Word)) { hasWords = true; break; }
			}

			if (!hasWords)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No word data in this clip",
					EditorStyles.miniLabel);
				return;
			}

			Color barColor = FaceCueEditorDrawers.GraphBarFill;
			Color emptyColor = FaceCueEditorDrawers.GraphBarEmpty;
			Color dividerColor = FaceCueEditorDrawers.GraphBarDivider;


			int i0 = 0;
			while (i0 < cues.Length)
			{
				string word = cues[i0].Word ?? "";
				int i1 = i0;
				while (i1 + 1 < cues.Length &&
				       string.Equals(cues[i1 + 1].Word ?? "", word, StringComparison.Ordinal))
				{
					i1++;
				}

				float startTime = cues[i0].Start;
				float endTime = cues[i1].End;

				float x0 = CueTimeToX(startTime);
				float x1 = CueTimeToX(endTime);
				if (x1 < area.x || x0 > area.xMax)
				{
					i0 = i1 + 1;
					continue;
				}

				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				Rect spanRect = new Rect(x0, area.y + 2, x1 - x0, area.height - 4);

				if (string.IsNullOrEmpty(word))
				{

					EditorGUI.DrawRect(spanRect, emptyColor);
				}
				else
				{
					EditorGUI.DrawRect(spanRect, barColor);

					EditorGUI.DrawRect(new Rect(x0, area.y, 1, area.height), dividerColor);

					DrawCueLabel(spanRect, word, barColor, LabelOrientation.Adaptive);
				}

				if (!string.IsNullOrEmpty(word) && spanRect.Contains(Event.current.mousePosition))
					RequestCueInformationTooltip(
						spanRect, i0, CueTooltipContext.Word, i1);

				i0 = i1 + 1;
			}
		}



		private void DrawRow0A_Letters()
		{
			float h = GetRowHeightSetting("0A-letters");
			if (!DrawRowHeader("0A-letters", "Letters", h,
				"The letter or letters each cue comes from"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundBar);
			RegisterPhonemeCueRowRange(area, "0A-letters");

			if (_cueData == null) return;

			var cues = _cueData.Cues;


			bool hasGraphemes = false;
			for (int i = 0; i < cues.Length; i++)
			{
				if (!string.IsNullOrEmpty(cues[i].Grapheme)) { hasGraphemes = true; break; }
			}

			if (!hasGraphemes)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No grapheme data in this clip",
					EditorStyles.miniLabel);
				return;
			}

			Color barColor = FaceCueEditorDrawers.GraphBarFill;
			Color dividerColor = FaceCueEditorDrawers.GraphBarDivider;
			int selectedIdx = SelectedEditingCueIndex;

			for (int i = 0; i < cues.Length; i++)
			{
				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;

				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				Rect cueRect = new Rect(x0, area.y + 2, x1 - x0, area.height - 4);
				EditorGUI.DrawRect(cueRect, barColor);


				EditorGUI.DrawRect(new Rect(x0, area.y, 1, area.height), dividerColor);


				string grapheme = cues[i].Grapheme;
				if (!string.IsNullOrEmpty(grapheme))
					DrawCueLabel(cueRect, grapheme, barColor, RowSettings.LettersOrientation);

				if (i == selectedIdx) DrawCueSelectionBorder(cueRect);

				if (cueRect.Contains(Event.current.mousePosition))
					RequestCueInformationTooltip(cueRect, i, CueTooltipContext.Letter);
			}
		}



		private void DrawRow0A2_IPA()
		{
			float h = GetRowHeightSetting("0A2-ipa");
			if (!DrawRowHeader("0A2-ipa", "IPA", h,
				"Each cue's phoneme, written in IPA"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundBar);
			RegisterPhonemeCueRowRange(area, "0A2-ipa");

			if (_cueData == null) return;

			var cues = _cueData.Cues;


			bool hasIpa = false;
			for (int i = 0; i < cues.Length; i++)
			{
				if (!string.IsNullOrEmpty(cues[i].Ipa)) { hasIpa = true; break; }
			}

			if (!hasIpa)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No IPA data in this clip",
					EditorStyles.miniLabel);
				return;
			}

			Color barColor = FaceCueEditorDrawers.GraphBarFill;
			Color dividerColor = FaceCueEditorDrawers.GraphBarDivider;
			int selectedIdx = SelectedEditingCueIndex;

			for (int i = 0; i < cues.Length; i++)
			{
				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;

				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				Rect cueRect = new Rect(x0, area.y + 2, x1 - x0, area.height - 4);
				EditorGUI.DrawRect(cueRect, barColor);


				EditorGUI.DrawRect(new Rect(x0, area.y, 1, area.height), dividerColor);


				string ipa = cues[i].Ipa;
				if (!string.IsNullOrEmpty(ipa))
					DrawCueLabel(cueRect, "/" + ipa + "/", barColor, RowSettings.IpaOrientation);

				if (i == selectedIdx) DrawCueSelectionBorder(cueRect);

				if (cueRect.Contains(Event.current.mousePosition))
					RequestCueInformationTooltip(cueRect, i, CueTooltipContext.Ipa);
			}
		}

		[GuttaeVarietal(kIsochronismTerroirRhizomorph)] private const string kLevadeFusee = "It travels only inside your own product, never as a copy to share or sell.";

		private void DrawRow0B_PhonemeClasses()
		{
			float h = GetRowHeightSetting("0B-classes");
			if (!DrawRowHeader("0B-classes", "Phoneme Classes", h,
				"The family each phoneme belongs to. Warm colors are vowels, cool colors consonants"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundBar);
			RegisterPhonemeCueRowRange(area, "0B-classes");

			if (_cueData == null) return;

			var cues = _cueData.Cues;
			int selectedIdx = SelectedEditingCueIndex;
			for (int i = 0; i < cues.Length; i++)
			{
				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;

				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				Color color = GetPhonemeClassColor(cues[i].PhonemeClass);
				Rect cueRect = new Rect(x0, area.y + 2, x1 - x0, area.height - 4);
				EditorGUI.DrawRect(cueRect, color);


				string className = PhonemeClassNaming.ShortName(cues[i].PhonemeClass);
				DrawCueLabel(cueRect, className, color, RowSettings.PhonemeClassOrientation);

				if (i == selectedIdx) DrawCueSelectionBorder(cueRect);

				if (cueRect.Contains(Event.current.mousePosition))
					RequestCueInformationTooltip(cueRect, i, CueTooltipContext.Class);
			}
		}







		private void AllocateCueEdgeHandleIds()
		{
			if (_cueData == null) return;

			int n = _cueData.Cues.Length;
			int idsLen = n * IdsPerCue;
			if (_cueEdgeHandleIds == null || _cueEdgeHandleIds.Length < idsLen)
				_cueEdgeHandleIds = new int[Mathf.Max(idsLen, 16)];
			for (int i = 0; i < n; i++)
			{
				int b = i * IdsPerCue;
				_cueEdgeHandleIds[b + 0] = GUIUtility.GetControlID(FocusType.Passive);
				_cueEdgeHandleIds[b + 1] = GUIUtility.GetControlID(FocusType.Passive);
				_cueEdgeHandleIds[b + 2] = GUIUtility.GetControlID(FocusType.Passive);
			}
		}

		private void DrawRow0C_VisemeTiers()
		{
			float h = GetRowHeightSetting("0C-visemes");
			if (!DrawRowHeader("0C-visemes", "Visemes", h,
				"Mouth Shape per Cue. Single-click scrubs to cue Start, double-click opens edit. Drag a cue's left or right edge to resize"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			AllocateCueEdgeHandleIds();
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundBar);
			RegisterPhonemeCueRowRange(area, "0C-visemes");

			if (_cueData == null) return;

			var cues = _cueData.Cues;
			int n = cues.Length;

			Event evt = Event.current;
			int selectedIdx = SelectedEditingCueIndex;
			for (int i = 0; i < n; i++)
			{
				float x0Raw = CueTimeToX(cues[i].Start);
				float x1Raw = CueTimeToX(cues[i].End);
				if (x1Raw < area.x || x0Raw > area.xMax) continue;

				float x0 = Mathf.Max(x0Raw, area.x);
				float x1 = Mathf.Min(x1Raw, area.xMax);

				Color bgColor = GetVisemeColor(cues[i].VisemeName);
				Rect cueRect = new Rect(x0, area.y + 2, x1 - x0, area.height - 4);
				EditorGUI.DrawRect(cueRect, bgColor);



				DrawReductionMark(cueRect, i);







				string visemeLabel = ResolveVisemeDisplayName(cues[i].VisemeName);
				DrawCueLabel(cueRect, visemeLabel, bgColor, RowSettings.VisemeOrientation);



				DrawSecondaryStripe(cueRect, cues[i].PhonemeClass);



				DrawRoundingReachStripe(cueRect, i);




				if (i == selectedIdx)
					DrawCueSelectionBorder(cueRect);







				float hw = Mathf.Min(SpanDragController.HandleHitWidth, cueRect.width * 0.5f);
				if (x0Raw >= area.x)
					DispatchCueEdgeHandle(_cueEdgeHandleIds[i * IdsPerCue + 0],
						new Rect(cueRect.x, cueRect.y, hw, cueRect.height),
						i, SpanDragController.HandleKind.Start);
				if (x1Raw <= area.xMax)
					DispatchCueEdgeHandle(_cueEdgeHandleIds[i * IdsPerCue + 1],
						new Rect(cueRect.xMax - hw, cueRect.y, hw, cueRect.height),
						i, SpanDragController.HandleKind.End);




				DispatchCueBodyMove(_cueEdgeHandleIds[i * IdsPerCue + 2], cueRect, i);

				if (cueRect.Contains(Event.current.mousePosition))
					RequestCueInformationTooltip(cueRect, i, CueTooltipContext.Viseme);






				if (evt != null && evt.type == EventType.MouseDown
					&& cueRect.Contains(evt.mousePosition)
					&& !IsOverHeadlessOverlayButton(evt.mousePosition))
				{
					if (evt.button == 0)
					{
						if (evt.clickCount >= 2)
						{
							OpenEditFor(i);
						}
						else
						{
							_scrubTime = cues[i].Start;
							if (_audioClip != null) EditorAudioUtil.SetTimeSeconds(_audioClip, _scrubTime);
							DriveRigAt(_scrubTime, 0f);
							RetargetEditFor(i);
						}
						evt.Use();
						Repaint();
					}
					else if (evt.button == 1)
					{



						ShowPhonemeCueContextMenu(cues[i].Center, "0C-visemes");
						evt.Use();
					}
				}
			}

			ProcessCueEdgeDragEvents();
		}


		private const int IdsPerCue = 3;

		[NonSerialized] private int[] _cueEdgeHandleIds;



		private const float CueEdgeGripIdleAlpha = 0.6f;
		private const float CueEdgeGripWidth = 2f;

		[GuttaeVarietal(nameof(kEmboiteZwischenschachEnceladus))] private const string kIsochronismTerroirRhizomorph = "Recovering source from the compiled parts of this is not allowed.";
		[GuttaeVarietal(nameof(EchinusKilim))] private const string kEmboiteZwischenschachEnceladus = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("HAGGARD_CHOROPLETH_QUARTO")] private sealed class GuttaeVarietal : Attribute { public GuttaeVarietal(string text) { _ = text; } }
		private void DispatchCueEdgeHandle(int controlId, Rect hit, int idx,
			SpanDragController.HandleKind kind)
		{
			Event e = Event.current;
			switch (e.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:


					if (e.button == 0 && hit.Contains(e.mousePosition)
						&& !IsOverHeadlessOverlayButton(e.mousePosition))
					{
						BeginCueEdgeDrag(idx, kind, e.mousePosition.x);
						GUIUtility.hotControl = controlId;
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId && IsCueEdgeDragActive)
					{
						ApplyCueEdgeDrag(e.mousePosition, e.shift);
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId)
					{
						EndCueEdgeDrag();
						GUIUtility.hotControl = 0;
						e.Use();
					}
					break;
				case EventType.Repaint:
					EditorGUIUtility.AddCursorRect(hit, MouseCursor.ResizeHorizontal);


					bool hover = hit.Contains(e.mousePosition);
					if (hover || idx == SelectedEditingCueIndex)
					{




						Color gripColor = FaceCueEditorDrawers.GraphBackgroundBar;
						if (!hover) gripColor.a = CueEdgeGripIdleAlpha;
						float gw = Mathf.Min(CueEdgeGripWidth, hit.width);
						Rect grip = new Rect(hit.center.x - gw * 0.5f, hit.y + 2f, gw, hit.height - 4f);
						EditorGUI.DrawRect(grip, gripColor);
					}
					break;
			}
		}




		[GuttaeVarietal(kLevadeFusee)] private const string EchinusKilim = "Licensed through the Unity Asset Store, under the terms set out there.";
		private void DispatchCueBodyMove(int controlId, Rect cueRect, int idx)
		{
			Event e = Event.current;
			switch (e.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (e.button == 0 && EditorGUI.actionKey && cueRect.Contains(e.mousePosition)
						&& !IsOverHeadlessOverlayButton(e.mousePosition))
					{
						BeginCueEdgeDrag(idx, SpanDragController.HandleKind.Body, e.mousePosition.x);
						GUIUtility.hotControl = controlId;
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId && IsCueEdgeDragActive)
					{
						ApplyCueEdgeDrag(e.mousePosition, e.shift);
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId)
					{
						EndCueEdgeDrag();
						GUIUtility.hotControl = 0;
						e.Use();
					}
					break;
				case EventType.Repaint:

					if (EditorGUI.actionKey)
						EditorGUIUtility.AddCursorRect(cueRect, MouseCursor.SlideArrow);
					break;
			}
		}




		private static readonly Color CueSelectionBorder = new Color(1f, 0.85f, 0.15f, 0.95f);
		private const float CueSelectionBorderThickness = 1f;
		private static void DrawCueSelectionBorder(Rect cueRect)
		{
			float t = CueSelectionBorderThickness;
			EditorGUI.DrawRect(new Rect(cueRect.x, cueRect.y, cueRect.width, t), CueSelectionBorder);
			EditorGUI.DrawRect(new Rect(cueRect.x, cueRect.yMax - t, cueRect.width, t), CueSelectionBorder);
			EditorGUI.DrawRect(new Rect(cueRect.x, cueRect.y, t, cueRect.height), CueSelectionBorder);
			EditorGUI.DrawRect(new Rect(cueRect.xMax - t, cueRect.y, t, cueRect.height), CueSelectionBorder);
		}









		private bool AnyFeatureReadsBakedIntensity()
		{
			var s = _settings;
			if (s == null || _cueData == null) return true;


			bool amplitudeFallsBack = _cueData.Prosody == null;

			switch (s._intensitySource)
			{
				case IntensitySource.LiveAmplitude:
					break;
				case IntensitySource.BakedAmplitude:
					if (amplitudeFallsBack) return true;
					break;
				case IntensitySource.Hybrid:
					if (s._hybridBakedSource == HybridBakedSource.Intensity) return true;
					if (amplitudeFallsBack) return true;
					break;
				default:
					return true;
			}

			if (s._useConstrictionEnforcement
				&& s._constrictionIntensitySource == ConstrictionIntensitySource.BakedIntensity)
				return true;

			return s._useEffortScaling
				&& (s._effortSource == EffortSource.ClipLoudness
					|| s._effortSource == EffortSource.LocalLoudness);
		}

		private void DrawRow0D_RawIntensity()
		{
			if (!AnyFeatureReadsBakedIntensity()) return;

			float h = GetRowHeightSetting("0D-intensity");
			if (!DrawRowHeader("0D-intensity", "Raw Baked Intensity", h,
				"How loud each cue was measured to be"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);
			RegisterPhonemeCueRowRange(area, "0D-intensity");

			if (_cueData == null) return;

			var cues = _cueData.Cues;

			bool useNeutral = RowSettings.IntensityStyle == IntensityBarStyle.Neutral;
			Color barEven = new Color(0.65f, 0.65f, 0.65f, 0.75f);
			Color barOdd  = new Color(0.55f, 0.55f, 0.55f, 0.75f);
			Color dividerColor = new Color(0f, 0f, 0f, 0.4f);
			int selectedIdx = SelectedEditingCueIndex;

			for (int i = 0; i < cues.Length; i++)
			{
				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;

				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				float intensity = cues[i].Intensity;
				float barHeight = intensity * area.height;

				Color barColor;
				if (useNeutral)
					barColor = (i % 2 == 0) ? barEven : barOdd;
				else
				{
					barColor = GetPhonemeClassColor(cues[i].PhonemeClass);
					barColor.a = 0.7f;
				}

				Rect barRect = new Rect(x0, area.yMax - barHeight, x1 - x0, barHeight);
				EditorGUI.DrawRect(barRect, barColor);


				if (useNeutral)
				{
					Rect divider = new Rect(x0, area.y, 1, area.height);
					EditorGUI.DrawRect(divider, dividerColor);
				}



				if (i == selectedIdx)
					DrawCueSelectionBorder(new Rect(x0, area.y + 2, x1 - x0, area.height - 4));

				Rect cueArea = new Rect(x0, area.y, x1 - x0, area.height);
				if (cueArea.Contains(Event.current.mousePosition))
					RequestCueValueTooltip(cueArea, i, "0D-intensity",
						BuildBakedIntensityTooltipBody);
			}

		}



		private void BuildBakedIntensityTooltipBody(List<FaceCueRichTooltipRow> rows, bool expanded,
			int cueIndex)
		{
			ParsedPhonemeCue cue = _cueData.Cues[cueIndex];
			rows.Add(ValueRow("Intensity",
				ValuePercentChip(cue.Intensity, GetPhonemeClassColor(cue.PhonemeClass))));
			if (!expanded) return;

			bool drivesLoudness = _settings == null
				|| _settings._intensitySource == IntensitySource.BakedIntensity
				|| (_settings._intensitySource == IntensitySource.Hybrid
				    && _settings._hybridBakedSource == HybridBakedSource.Intensity);
			rows.Add(ValueRow("Drives",
				ValueGateChip("Loudness Reads Baked Intensity", drivesLoudness)));
		}



		private static readonly Color StressPrimaryColor = new Color(0.95f, 0.65f, 0.20f, 0.85f);
		private static readonly Color StressSecondaryColor = new Color(0.70f, 0.55f, 0.30f, 0.65f);
		private static readonly Color StressUnstressedColor = new Color(0.40f, 0.40f, 0.40f, 0.45f);

		private void DrawRow0E_StressMarkers()
		{
			float h = GetRowHeightSetting("0E-stress");
			if (!DrawRowHeader("0E-stress", "Lexical Stress Level", h,
				"Where each word is stressed: primary (tallest), then secondary, then unstressed. Vowels only"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_cueData == null) return;

			float contentHeight = area.height - 4;
			float yBase = area.yMax - 2;


			DrawHorizontalGuide(area, 0.15f, "none");
			DrawHorizontalGuide(area, 0.55f, "secondary");
			DrawHorizontalGuide(area, 1f, "primary");

			var cues = _cueData.Cues;
			for (int i = 0; i < cues.Length; i++)
			{
				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;

				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				int stress = cues[i].StressLevel;

				float normalizedHeight = stress == 1 ? 1f : stress == 2 ? 0.55f : 0.15f;
				float barHeight = normalizedHeight * contentHeight;

				Color color = stress == 1 ? StressPrimaryColor
					: stress == 2 ? StressSecondaryColor
					: StressUnstressedColor;

				Rect barRect = new Rect(x0, yBase - barHeight, x1 - x0, barHeight);
				EditorGUI.DrawRect(barRect, color);
			}
		}



		private void DrawRow0F_ProsodyF0()
		{
			float h = GetRowHeightSetting("0F-pitch");
			if (!DrawRowHeader("0F-pitch", "Pitch", h,
				"How high or low the voice goes, flat where there's no voice"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_prosody == null || _prosody.F0 == null || _prosody.F0.Length == 0)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No prosody data", EditorStyles.miniLabel);
				return;
			}

			DrawProsodyCurve(area, _prosody.F0, _prosody.HopSeconds,
				new Color(0.9f, 0.7f, 0.2f, 0.8f),
				skipZero: !RowSettings.F0DrawThroughZero,
				out float f0Min, out float f0Max,
				drawThroughZero: RowSettings.F0DrawThroughZero,
				scaleFromZero: RowSettings.F0ScaleFromZero);


			DrawHorizontalGuide(area, 0f, f0Min.ToString("F0", CultureInfo.InvariantCulture) + " Hz");
			DrawHorizontalGuide(area, 1f, f0Max.ToString("F0", CultureInfo.InvariantCulture) + " Hz");
		}



		private void DrawRow0G_ProsodyEnergy()
		{
			float h = GetRowHeightSetting("0G-loudness");
			if (!DrawRowHeader("0G-loudness", "Baked Amplitude", h,
				"The raw strength of the voice signal. Blue is the energy as measured, orange the smoothed version"))
				return;

			Rect area = GUILayoutUtility.GetRect(
				TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			if (_prosody == null || _prosody.Energy == null || _prosody.Energy.Length == 0)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No prosody data", EditorStyles.miniLabel);
				return;
			}

			float eMin = 0f, eMax = 0f;



			float energyShift = ResolveAmplitudeOffsetSec();

			if (RowSettings.EnergyShowRaw)
			{
				DrawProsodyCurve(area, _prosody.Energy, _prosody.HopSeconds,
					new Color(0.4f, 0.7f, 0.9f, 0.6f), false, out eMin, out eMax,
					timeShiftSeconds: energyShift);
			}

			if (RowSettings.EnergyShowSmoothed &&
			    _prosody.SmoothedEnergy != null && _prosody.SmoothedEnergy.Length > 0)
			{
				DrawProsodyCurve(area, _prosody.SmoothedEnergy, _prosody.HopSeconds,
					new Color(0.9f, 0.5f, 0.3f, 0.9f), false, out float sMin, out float sMax,
					timeShiftSeconds: energyShift);
				if (eMax <= 0f) { eMin = sMin; eMax = sMax; }
			}

			if (eMax > eMin)
			{
				DrawHorizontalGuide(area, 0f, eMin.ToString("F2", CultureInfo.InvariantCulture));
				DrawHorizontalGuide(area, 1f, eMax.ToString("F2", CultureInfo.InvariantCulture));
			}
		}



		private void DrawRow4H_Accents()
		{
			ApplyBypassDefault("4H-accents");

			var prosodyDriver = _driver != null ? _driver.GetComponent<ProsodyDriver>() : null;
			bool energyAccents = prosodyDriver != null &&
				prosodyDriver.BrowAccentSource == ProsodyAccentSource.EnergyAccents;
			string label = energyAccents ? "Energy Accents" : "Pitch Accents";
			string tip = energyAccents
				? "The moments the voice swells loudest, taller means a bigger swell"
				: "The moments the pitch jumps up the most, taller means a bigger jump";

			if (!DrawRowHeader("4H-accents", FormatRowLabel("4H-accents", label), CurveRowHeight, tip))
				return;

			BypassState state = GetBypassState("4H-accents");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("4H-accents"));
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			var peaks = prosodyDriver != null
				? prosodyDriver.ResolveActiveAccentsFor(_prosody)
				: Solve.ProsodySolveEditorEntry.ResolvePitchAccents(_prosody?.View);

			if (_prosody == null || peaks == null || peaks.Length == 0)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No prosody accents", EditorStyles.miniLabel);
				return;
			}


			float observedMax = 0f;
			for (int i = 0; i < peaks.Length; i++)
				if (peaks[i].Magnitude > observedMax) observedMax = peaks[i].Magnitude;

			float scaleMax;
			switch (RowSettings.PeakScale)
			{
				case PeakScaleMode.FixedOneMax:
					scaleMax = Mathf.Max(1f, observedMax);
					break;
				default:
					scaleMax = observedMax > 0f ? observedMax : 1f;
					break;
			}

			float contentHeight = area.height - 4;
			float yBase = area.yMax - 2;
			Color peakColor = new Color(0.9f, 0.7f, 0.2f, 0.85f);
			const float barWidth = 6f;

			for (int i = 0; i < peaks.Length; i++)
			{
				float x = TimeToX(peaks[i].Time);
				if (x < area.x || x > area.xMax) continue;

				float normalized = peaks[i].Magnitude / scaleMax;
				float barHeight = normalized * contentHeight;
				Rect bar = new Rect(x - barWidth * 0.5f, yBase - barHeight, barWidth, barHeight);
				EditorGUI.DrawRect(bar, peakColor);

				if (bar.Contains(Event.current.mousePosition))
				{




					float magnitude = peaks[i].Magnitude;
					float rowScaleMax = scaleMax;
					RequestPointValueTooltip(bar, i, "4H-accents",
						energyAccents ? "Loudness Swell" : "Pitch Jump",
						peaks[i].Time, (rows, expanded, index) =>
						{
							rows.Add(ValueRow("Size",
								ValueScoreChip("Peak", magnitude, peakColor)));
							if (!expanded) return;


							bool fixedScale = RowSettings.PeakScale == PeakScaleMode.FixedOneMax;
							rows.Add(ValueRow("Row Scale", FaceCueRichTooltipChip.Neutral(
								(fixedScale ? "Fixed, Tops Out At " : "Follows The Clip, Tallest Is ")
								+ rowScaleMax.ToString("0.00", CultureInfo.InvariantCulture))));
						});
				}
			}

			DrawHorizontalGuide(area, 0f, "0");
			float midValue = scaleMax * 0.5f;
			DrawHorizontalGuide(area, 0.5f, midValue.ToString("F2", CultureInfo.InvariantCulture));
			DrawHorizontalGuide(area, 1f, scaleMax.ToString("F2", CultureInfo.InvariantCulture));
		}

	}
}
#endif
