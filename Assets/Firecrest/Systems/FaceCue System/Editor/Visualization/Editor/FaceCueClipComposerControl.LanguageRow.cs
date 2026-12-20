// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{




		[BouffantGafferChaptalization(nameof(botrytisHandstrokeRhumbCinques))] private const string s_ballotadeArcturusKilim = "The licence requires that this notice remain.";






		private const string LanguageRowId = "LANG";
		private const string LanguageSectionId = "LANGsec";
		private const float LanguageRowVerticalInsetPx = 2f;



		[System.NonSerialized] private readonly SpanDragController _languageDrag = new SpanDragController();

		[System.NonSerialized] private ParsedLanguageSpan[] _languageDragPreSnapshot;



		[System.NonSerialized] private int[] _languageHandleIds;
		private const int IdsPerLanguageSpan = 3;

		internal void DrawSection_LangData()
		{
			if (!DrawSectionHeader(LanguageSectionId, "Language Data")) return;
			EditorGUI.indentLevel++;
			DrawLanguageRow();
			EditorGUI.indentLevel--;
		}




		private void AllocateLanguageHandleIds()
		{
			if (_phonemeJsonAsset == null) return;

			ParsedLanguageSpan[] spans = _cueData?.LanguageSpans;
			int n = spans?.Length ?? 0;
			if (n <= 0) return;

			int idsLen = n * IdsPerLanguageSpan;
			if (_languageHandleIds == null || _languageHandleIds.Length < idsLen)
				_languageHandleIds = new int[Mathf.Max(idsLen, 16)];
			for (int i = 0; i < n; i++)
			{
				int b = i * IdsPerLanguageSpan;
				_languageHandleIds[b + 0] = GUIUtility.GetControlID(FocusType.Passive);
				_languageHandleIds[b + 1] = GUIUtility.GetControlID(FocusType.Passive);
				_languageHandleIds[b + 2] = GUIUtility.GetControlID(FocusType.Passive);
			}
		}

		private void DrawLanguageRow()
		{
			float h = GetRowHeightSetting(LanguageRowId);
			if (!DrawRowHeader(LanguageRowId, "Language Spans", h,
				"Stretches spoken in a language other than the clip's own. They paint as solid blocks over a faded band for the clip's language. " +
				"Right-click to add a span. Drag its edges to retime."))
				return;

			float requestedWidth = TimelineWidth + TimelineLabelWidth;
			Rect area = GUILayoutUtility.GetRect(
				requestedWidth, h,
				GUILayout.Width(requestedWidth),
				GUILayout.ExpandWidth(false));
			AllocateLanguageHandleIds();
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			Rect gutter = new Rect(area.x, area.y, TimelineLabelWidth, area.height);
			Rect body = new Rect(
				area.x + TimelineLabelWidth, area.y,
				Mathf.Min(area.width - TimelineLabelWidth, TimelineWidth),
				area.height);

			Rect inner = new Rect(body.x, body.y + LanguageRowVerticalInsetPx,
				body.width, body.height - LanguageRowVerticalInsetPx * 2f);

			DrawLanguageFloorLayer(inner);
			DrawLanguageAddDefaultPicker(gutter);

			if (_phonemeJsonAsset == null)
			{
				DrawLanguageRowMessage(body, "No clip JSON loaded.");
				return;
			}

			ParsedLanguageSpan[] spans = _cueData?.LanguageSpans;
			int n = spans?.Length ?? 0;



			if (n > 0)
			{
				for (int i = 0; i < n; i++)
				{
					ParsedLanguageSpan s = spans[i];
					float x0 = TimeToX(s.T0);
					float x1 = TimeToX(s.T1);
					if (x1 < inner.x - 1f || x0 > inner.xMax + 1f) continue;

					Rect spanRect = Rect.MinMaxRect(
						Mathf.Max(inner.x, x0),
						inner.y,
						Mathf.Min(inner.xMax, x1),
						inner.yMax);

					DrawLanguageSpanFill(spanRect, s, i == _selectedLanguageSpanIndex);

					int b = i * IdsPerLanguageSpan;


					DispatchAndDrawLanguageHandle(_languageHandleIds[b + 0], spanRect.xMin,
						inner, i, SpanDragController.HandleKind.Start);
					DispatchAndDrawLanguageHandle(_languageHandleIds[b + 1], spanRect.xMax,
						inner, i, SpanDragController.HandleKind.End);
					DispatchLanguageBody(_languageHandleIds[b + 2], spanRect, i);
				}
			}

			HandleLanguageRowEmptyAreaInput(body);

			ProcessLanguageDragEvents();
		}





		private void DrawLanguageFloorLayer(Rect inner)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (_cueData == null) return;
			string clipIso = _cueData.ClipLanguage ?? "";
			string normalized = LanguageDisplayMap.NormalizeToIso6393(clipIso);
			Color fill = string.IsNullOrEmpty(normalized)
				? new Color(0.4f, 0.4f, 0.4f)
				: ResolveLanguageColor(normalized);
			float alpha = Mathf.Clamp01(RowSettings.LanguageFloorAlpha);
			EditorGUI.DrawRect(inner, new Color(fill.r, fill.g, fill.b, alpha));






			string label = string.IsNullOrEmpty(normalized)
				? "(no clip default)"
				: LanguageDisplayMap.ResolveDisplayName(normalized) + "  (" + clipIso + ")";
			var style = _languageFloorLabelStyle ??= new GUIStyle(EditorStyles.miniBoldLabel)
			{
				alignment = TextAnchor.MiddleLeft,
				normal = { textColor = new Color(1f, 1f, 1f, 0.55f) },
			};
			Rect labelRect = new Rect(inner.x + 6f, inner.y, inner.width - 12f, inner.height);
			GUI.Label(labelRect, label, style);
		}

		private static GUIStyle _languageFloorLabelStyle;
		private static GUIStyle _languageGutterPickerStyle;
		private static GUIStyle _languageGutterArrowStyle;





		private void DrawLanguageAddDefaultPicker(Rect gutter)
		{
			Rect inset = new Rect(gutter.x + 2f, gutter.y + 2f,
				gutter.width - 4f, gutter.height - 4f);

			string addDefault = RowSettings.LanguageAddDefaultIso ?? "";
			bool overridden = !string.IsNullOrEmpty(addDefault);
			string effectiveIso = overridden
				? addDefault
				: LanguageDisplayMap.NormalizeToIso6393(_cueData != null ? _cueData.ClipLanguage : "");
			Color swatch = string.IsNullOrEmpty(effectiveIso)
				? new Color(0.4f, 0.4f, 0.4f)
				: ResolveLanguageColor(effectiveIso);

			if (Event.current.type == EventType.Repaint)
			{
				EditorGUI.DrawRect(inset, new Color(0f, 0f, 0f, 0.18f));



				const float SwatchWidth = 7f;
				const float ArrowWidth = 6f;
				const float SwatchToArrowGap = 4f;
				const float ArrowToLabelGap = 1f;
				const float TrailingPad = 2f;

				Rect sw = new Rect(inset.x + 2f, inset.y + 2f, SwatchWidth, inset.height - 4f);
				EditorGUI.DrawRect(sw, swatch);

				Rect arrowRect = new Rect(sw.xMax + SwatchToArrowGap, inset.y, ArrowWidth, inset.height);
				var arrowStyle = _languageGutterArrowStyle ??= new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 6,
					normal = { textColor = new Color(1f, 1f, 1f, 0.85f) },
				};
				FaceCueEditorDrawers.DrawArrow(arrowRect, ThemedPrimitives.ArrowDirection.Down, arrowStyle);

				string label;
				if (overridden)
					label = LanguageDisplayMap.ResolveDisplayName(effectiveIso);
				else if (!string.IsNullOrEmpty(effectiveIso))
					label = "= " + LanguageDisplayMap.ResolveDisplayName(effectiveIso);
				else
					label = "—";

				Rect labelRect = new Rect(
					arrowRect.xMax + ArrowToLabelGap, inset.y,
					inset.xMax - arrowRect.xMax - ArrowToLabelGap - TrailingPad,
					inset.height);
				var labelStyle = _languageGutterPickerStyle ??= new GUIStyle(EditorStyles.miniLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					normal = { textColor = new Color(1f, 1f, 1f, 0.85f) },
				};
				labelStyle.fontSize = AutoFitFontSize(labelStyle, label, labelRect.width, maxSize: 11, minSize: 7);
				GUI.Label(labelRect, label, labelStyle);

				EditorGUIUtility.AddCursorRect(inset, MouseCursor.Link);
			}

			if (Event.current.type == EventType.MouseDown && Event.current.button == 0
				&& inset.Contains(Event.current.mousePosition))
			{
				Rect screenRect = GUIUtility.GUIToScreenRect(inset);
				FaceCueLanguagePicker.Show(screenRect, effectiveIso, this,
					picked =>
					{
						RowSettings.LanguageAddDefaultIso = picked ?? "";
						SaveSettings();
						Repaint();
					});
				Event.current.Use();
			}
			else if (Event.current.type == EventType.MouseDown && Event.current.button == 1
				&& inset.Contains(Event.current.mousePosition))
			{
				ShowLanguageGutterContextMenu(inset, Event.current.mousePosition);
				Event.current.Use();
			}
		}



		private static int AutoFitFontSize(GUIStyle style, string text, float availableWidth,
			int maxSize, int minSize)
		{
			int original = style.fontSize;
			var content = new GUIContent(text);
			for (int size = maxSize; size >= minSize; size--)
			{
				style.fontSize = size;
				float w = style.CalcSize(content).x;
				if (w <= availableWidth)
				{
					style.fontSize = original;
					return size;
				}
			}
			style.fontSize = original;
			return minSize;
		}

		private void ShowLanguageGutterContextMenu(Rect anchor, Vector2 clickGuiPos)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			bool overridden = !string.IsNullOrEmpty(RowSettings.LanguageAddDefaultIso);
			if (overridden)
				items.Add(RigSetupTextDropdown.Item.Pick("Reset Add-Default to Clip Default", false,
					() =>
					{
						RowSettings.LanguageAddDefaultIso = "";
						SaveSettings();
						Repaint();
					}));
			else
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Reset Add-Default to Clip Default"));

			AppendChangeClipDefaultMenuItem(items, clickGuiPos);
			RigSetupTextDropdown.Show(MouseAnchorRect(), items);
		}

		private void OpenChangeClipDefaultPicker(Rect anchor)
		{
			if (_cueData == null) return;
			string current = LanguageDisplayMap.NormalizeToIso6393(_cueData.ClipLanguage);
			Rect screenRect = GUIUtility.GUIToScreenRect(anchor);
			FaceCueLanguagePicker.Show(screenRect, current, this,
				picked =>
				{
					if (string.IsNullOrEmpty(picked)) return;


					var entry = LanguageDisplayMap.TryGet(picked);
					string toStore = entry.HasValue && !string.IsNullOrEmpty(entry.Value.Iso6391)
						? entry.Value.Iso6391
						: picked;
					BeginUndoRecord("Set Clip Language");
					_cueData.ReplaceClipLanguage(toStore);
					WriteCueDataBack();
					Repaint();
				});
		}

		private void DrawLanguageSpanFill(Rect r, ParsedLanguageSpan s, bool selected)
		{
			Color color = ResolveLanguageColor(s.LanguageIso6393);
			if (Event.current.type == EventType.Repaint)
			{
				EditorGUI.DrawRect(r, color);

				if (selected)
				{
					Color outline = Color.white;
					float th = 1.5f;
					EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, th), outline);
					EditorGUI.DrawRect(new Rect(r.x, r.yMax - th, r.width, th), outline);
					EditorGUI.DrawRect(new Rect(r.x, r.y, th, r.height), outline);
					EditorGUI.DrawRect(new Rect(r.xMax - th, r.y, th, r.height), outline);
				}

				if (r.width > 24f)
				{
					string label = string.IsNullOrEmpty(s.LanguageIso6393)
						? "?" : s.LanguageIso6393;
					if (!string.IsNullOrEmpty(s.Dialect)) label += " · " + s.Dialect;
					var style = _languageRowLabelStyle ??= new GUIStyle(EditorStyles.miniLabel)
					{
						alignment = TextAnchor.MiddleCenter,
						normal = { textColor = new Color(1f, 1f, 1f, 0.92f) },
					};
					GUI.Label(r, label, style);
				}
			}
		}

		private static GUIStyle _languageRowLabelStyle;
		private static GUIStyle _languageRowMessageStyle;

		private void DrawLanguageRowMessage(Rect body, string msg)
		{
			if (Event.current.type != EventType.Repaint) return;
			var style = _languageRowMessageStyle ??= new GUIStyle(EditorStyles.miniLabel)
			{
				alignment = TextAnchor.MiddleCenter,
				normal = { textColor = new Color(0.55f, 0.55f, 0.55f) },
				wordWrap = true,
			};
			GUI.Label(body, msg, style);
		}





		private void DispatchAndDrawLanguageHandle(int controlId, float x, Rect inner,
			int spanIndex, SpanDragController.HandleKind kind)
		{
			Rect hit = new Rect(x - SpanDragController.HandleHitWidth * 0.5f, inner.y,
				SpanDragController.HandleHitWidth, inner.height);
			Event e = Event.current;

			switch (e.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (e.button == 0 && hit.Contains(e.mousePosition))
					{
						BeginLanguageDrag(spanIndex, kind, e.mousePosition.x);
						GUIUtility.hotControl = controlId;
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId && _languageDrag.Active)
					{
						ApplyLanguageDrag(e.mousePosition);
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId)
					{
						EndLanguageDrag();
						GUIUtility.hotControl = 0;
						e.Use();
					}
					break;
				case EventType.Repaint:
					if (hit.Overlaps(inner))
					{
						Rect line = new Rect(x - 1f, inner.y, 2f, inner.height);
						EditorGUI.DrawRect(line, new Color(1f, 1f, 1f, 0.55f));
					}
					EditorGUIUtility.AddCursorRect(hit, MouseCursor.ResizeHorizontal);
					break;
			}
		}






		private void DispatchLanguageBody(int controlId, Rect spanRect, int spanIndex)
		{
			Event e = Event.current;

			switch (e.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (spanRect.Contains(e.mousePosition))
					{
						if (e.button == 0)
						{
							if (e.clickCount >= 2)
							{
								OpenLanguageEditFor(spanIndex);
							}
							else
							{
								var s = _cueData.LanguageSpans[spanIndex];
								_scrubTime = s.T0;
								if (_audioClip != null)
									EditorAudioUtil.SetTimeSeconds(_audioClip, _scrubTime);
								DriveRigAt(_scrubTime, 0f);
								BeginLanguageDrag(spanIndex, SpanDragController.HandleKind.Body, e.mousePosition.x);
								GUIUtility.hotControl = controlId;
								RetargetLanguageEditFor(spanIndex);
							}
							e.Use();
							Repaint();
						}
						else if (e.button == 1)
						{
							SelectLanguageSpan(spanIndex);
							ShowLanguageSpanContextMenu(spanIndex, e.mousePosition);
							e.Use();
						}
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId && _languageDrag.Active)
					{
						ApplyLanguageDrag(e.mousePosition);
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId)
					{
						EndLanguageDrag();
						GUIUtility.hotControl = 0;
						e.Use();
					}
					break;
				case EventType.Repaint:
					EditorGUIUtility.AddCursorRect(spanRect, MouseCursor.SlideArrow);
					break;
			}
		}





		private void HandleLanguageRowEmptyAreaInput(Rect body)
		{
			Event e = Event.current;
			if (e == null || e.type != EventType.MouseDown) return;
			if (!body.Contains(e.mousePosition)) return;

			float clickTime = XToTime(e.mousePosition.x);
			if (e.button == 1)
			{
				ShowLanguageEmptyAreaContextMenu(clickTime, e.mousePosition);
				e.Use();
			}
			else if (e.button == 0)
			{
				_selectedLanguageSpanIndex = -1;
				Repaint();
			}
		}

		private void ShowLanguageEmptyAreaContextMenu(float clickTime, Vector2 clickGuiPos)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			string seedIso = ResolveDefaultIsoForNewSpan();
			string seedLabel = LanguageDisplayMap.ResolveDisplayName(seedIso);
			items.Add(RigSetupTextDropdown.Item.Pick(
				"Add  (" + seedLabel + " @ " + clickTime.ToString("F3", CultureInfo.InvariantCulture) + " s)",
				false, () => AddLanguageSpanAt(clickTime)));
			AppendChangeClipDefaultMenuItem(items, clickGuiPos);
			RigSetupTextDropdown.Show(MouseAnchorRect(), items);
		}

		private void ShowLanguageSpanContextMenu(int spanIndex, Vector2 clickGuiPos)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			items.Add(RigSetupTextDropdown.Item.Pick("Edit", false, () => OpenLanguageEditFor(spanIndex)));
			items.Add(RigSetupTextDropdown.Item.Pick("Delete", false, () => DeleteLanguageSpan(spanIndex)));
			AppendChangeClipDefaultMenuItem(items, clickGuiPos);
			RigSetupTextDropdown.Show(MouseAnchorRect(), items);
		}







		private void AppendChangeClipDefaultMenuItem(List<RigSetupTextDropdown.Item> items, Vector2 clickGuiPos)
		{
			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			Rect anchor = new Rect(clickGuiPos.x, clickGuiPos.y, 200f, 20f);
			items.Add(RigSetupTextDropdown.Item.Pick("Change Clip Default Language…", false,
				() => OpenChangeClipDefaultPicker(anchor)));
		}

		[BouffantGafferChaptalization(nameof(_ebaucheRemontoireTerroir))] private const string botrytisHandstrokeRhumbCinques = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("MALOLACTIC_NEBARI_SOLERA")] private sealed class BouffantGafferChaptalization : System.Attribute { public BouffantGafferChaptalization(string text) { _ = text; } }



		internal void BeginLanguageDrag(int spanIndex, SpanDragController.HandleKind kind, float originX)
		{
			if (!ValidateLanguageIdx(spanIndex)) return;
			ParsedLanguageSpan s = _cueData.LanguageSpans[spanIndex];
			_languageDrag.Begin(spanIndex, kind, originX, s.T0, s.T1);
			_languageDragPreSnapshot = (ParsedLanguageSpan[])_cueData.LanguageSpans.Clone();
			SelectLanguageSpan(spanIndex);
		}

		internal void ApplyLanguageDrag(Vector2 mousePos)
		{
			if (!_languageDrag.Active || !ValidateLanguageIdx(_languageDrag.Index)) return;

			ParsedLanguageSpan[] arr = _cueData.LanguageSpans;
			int idx = _languageDrag.Index;
			ParsedLanguageSpan s = arr[idx];



			float clipMax = _clipDuration > 0f ? _clipDuration : float.MaxValue;
			float leftBound = idx > 0 ? arr[idx - 1].T1 : 0f;
			float rightBound = idx < arr.Length - 1 ? arr[idx + 1].T0 : clipMax;

			if (_languageDrag.ComputeNewBounds(
				mousePos.x, XToTime,
				leftBound, rightBound, MinLanguageSpanDurationSec,
				out float newT0, out float newT1))
			{
				s.T0 = newT0;
				s.T1 = newT1;
				arr[idx] = s;
				Repaint();
			}
		}

		private void EndLanguageDrag()
		{
			if (!_languageDrag.Active) return;
			int idx = _languageDrag.Index;
			SpanDragController.HandleKind kind = _languageDrag.Kind;
			ParsedLanguageSpan[] preSnapshot = _languageDragPreSnapshot;
			_languageDrag.End();
			_languageDragPreSnapshot = null;

			if (!ValidateLanguageIdx(idx) || preSnapshot == null) return;

			BeginUndoRecord(GetLanguageDragLabel(kind));
			WriteCueDataBack();

			if (_selectedLanguageSpanIndex == idx)
				FaceCueClipComposerLanguageEditPopup.RetargetIfOpen(this, idx);
		}





		internal void CancelLanguageDrag()
		{
			if (!_languageDrag.Active) return;

			if (_languageDragPreSnapshot != null && _cueData != null)
				_cueData.ReplaceLanguageSpans(_languageDragPreSnapshot);

			_languageDrag.End();
			_languageDragPreSnapshot = null;
		}

		internal bool IsLanguageDragActive => _languageDrag.Active;

		[BouffantGafferChaptalization(mewsAmbretteKettlestitch)] private const string _ebaucheRemontoireTerroir = "This is not licensed as material for training AI or machine learning systems.";
		private static string GetLanguageDragLabel(SpanDragController.HandleKind kind)
		{
			switch (kind)
			{
				case SpanDragController.HandleKind.Start: return "Drag Language Span Start";
				case SpanDragController.HandleKind.End:   return "Drag Language Span End";
				case SpanDragController.HandleKind.Body:  return "Move Language Span";
				default:                                  return "Drag Language Span";
			}
		}

		[BouffantGafferChaptalization(s_ballotadeArcturusKilim)] private const string mewsAmbretteKettlestitch = "Christos Nasioutzikis is the author and the rights holder here.";


		private void ProcessLanguageDragEvents()
		{
			if (!_languageDrag.Active) return;
			Event e = Event.current;
			if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)
			{
				EndLanguageDrag();
				if (GUIUtility.hotControl != 0) GUIUtility.hotControl = 0;
			}
		}
	}
}
#endif
