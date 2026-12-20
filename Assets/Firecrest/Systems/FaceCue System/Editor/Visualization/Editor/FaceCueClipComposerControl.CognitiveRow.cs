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













		private const string CognitiveRowId = "CO";
		private const string CognitiveSectionId = "COsec";
		private const float CognitiveRowVerticalInsetPx = 2f;

		[YarnoverZwischenschachDamask(ascusArchitrave)] private const string FuseePompadourPesade = "Keeping this statement in place is a condition of the licence.";
		private const float CognitiveMinHitWidth = 10f;



		[System.NonSerialized] private int[] _cognitiveHandleIds;
		private const int IdsPerCognitiveEvent = 3;

		internal void DrawSection_COData()
		{
			if (!DrawSectionHeader(CognitiveSectionId, "Cognitive Events")) return;
			EditorGUI.indentLevel++;
			DrawCognitiveRow();
			EditorGUI.indentLevel--;
		}



		[YarnoverZwischenschachDamask(nameof(kArabesqueCoursingBewit))] private const string ascusArchitrave = "Christos Nasioutzikis is the author and the rights holder here.";
		private void AllocateCognitiveHandleIds()
		{
			if (_phonemeJsonAsset == null) return;

			ParsedCognitiveEvent[] events = _cueData?.CognitiveEvents;
			int n = events?.Length ?? 0;
			if (n <= 0) return;

			int idsLen = n * IdsPerCognitiveEvent;
			if (_cognitiveHandleIds == null || _cognitiveHandleIds.Length < idsLen)
				_cognitiveHandleIds = new int[Mathf.Max(idsLen, 16)];
			for (int i = 0; i < n; i++)
			{
				int b = i * IdsPerCognitiveEvent;
				_cognitiveHandleIds[b + 0] = GUIUtility.GetControlID(FocusType.Passive);
				_cognitiveHandleIds[b + 1] = GUIUtility.GetControlID(FocusType.Passive);
				_cognitiveHandleIds[b + 2] = GUIUtility.GetControlID(FocusType.Passive);
			}
		}

		private void DrawCognitiveRow()
		{
			float h = GetRowHeightSetting(CognitiveRowId);
			if (!DrawRowHeader(CognitiveRowId, "Cognitive Events", h,
				"Moments where something is going on inside the character, each a line at its moment with a block behind it for how long it lasts. " +
				"Right-click to add an event. Drag the line or the block to retime."))
				return;

			float requestedWidth = TimelineWidth + TimelineLabelWidth;
			Rect area = GUILayoutUtility.GetRect(
				requestedWidth, h,
				GUILayout.Width(requestedWidth),
				GUILayout.ExpandWidth(false));
			AllocateCognitiveHandleIds();
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			Rect gutter = new Rect(area.x, area.y, TimelineLabelWidth, area.height);
			Rect body = new Rect(
				area.x + TimelineLabelWidth, area.y,
				Mathf.Min(area.width - TimelineLabelWidth, TimelineWidth),
				area.height);

			Rect inner = new Rect(body.x, body.y + CognitiveRowVerticalInsetPx,
				body.width, body.height - CognitiveRowVerticalInsetPx * 2f);

			DrawCognitiveAddDefaultPicker(gutter);

			if (_phonemeJsonAsset == null)
			{
				DrawCognitiveRowMessage(body, "No clip JSON loaded.");
				return;
			}

			ParsedCognitiveEvent[] events = _cueData?.CognitiveEvents;
			int n = events?.Length ?? 0;

			if (n > 0)
			{
				for (int i = 0; i < n; i++)
				{
					ParsedCognitiveEvent ev = events[i];
					float xT = TimeToX(ev.T);
					float xEnd = CognitiveEventEndX(ev, xT);
					Rect spanRect = ComputeCognitiveBodyRect(xT, xEnd, inner);
					if (spanRect.xMax < inner.x - 1f || spanRect.x > inner.xMax + 1f) continue;

					int b = i * IdsPerCognitiveEvent;



					DispatchAndDrawCognitiveHandle(_cognitiveHandleIds[b + 0], xT,
						inner, i, SpanDragController.HandleKind.Start);

					if (!ev.IsPoint)
						DispatchAndDrawCognitiveHandle(_cognitiveHandleIds[b + 1], xEnd,
							inner, i, SpanDragController.HandleKind.End);
					DispatchCognitiveBody(_cognitiveHandleIds[b + 2], spanRect, inner, i, ev);
				}
			}

			HandleCognitiveRowEmptyAreaInput(body);

			ProcessCognitiveDragEvents();
		}



		private float CognitiveEventEndX(in ParsedCognitiveEvent ev, float xT)
			=> !ev.IsPoint && ev.DurationEstimateS > 0f ? TimeToX(ev.T + ev.DurationEstimateS) : xT;




		private Rect ComputeCognitiveBodyRect(float xT, float xEnd, Rect inner)
		{
			float left = xT;
			float right = Mathf.Max(xEnd, xT);
			if (right - left < CognitiveMinHitWidth)
			{
				float pad = (CognitiveMinHitWidth - (right - left)) * 0.5f;
				left -= pad;
				right += pad;
			}
			return Rect.MinMaxRect(
				Mathf.Max(inner.x, left),
				inner.y,
				Mathf.Min(inner.xMax, right),
				inner.yMax);
		}





		private static GUIStyle _cognitiveGutterPickerStyle;
		private static GUIStyle _cognitiveGutterArrowStyle;




		private void DrawCognitiveAddDefaultPicker(Rect gutter)
		{
			Rect inset = new Rect(gutter.x + 2f, gutter.y + 2f,
				gutter.width - 4f, gutter.height - 4f);

			CognitiveCategory current = RowSettings.CognitiveAddDefaultCategory;
			Color swatch = ResolveCognitiveColor(current);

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
				var arrowStyle = _cognitiveGutterArrowStyle ??= new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 6,
					normal = { textColor = new Color(1f, 1f, 1f, 0.85f) },
				};
				FaceCueEditorDrawers.DrawArrow(arrowRect, ThemedPrimitives.ArrowDirection.Down, arrowStyle);

				string label = CognitiveDisplayMap.ResolveDisplayName(current);
				Rect labelRect = new Rect(
					arrowRect.xMax + ArrowToLabelGap, inset.y,
					inset.xMax - arrowRect.xMax - ArrowToLabelGap - TrailingPad,
					inset.height);
				var labelStyle = _cognitiveGutterPickerStyle ??= new GUIStyle(EditorStyles.miniLabel)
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



				FaceCueCognitivePicker.Show(screenRect, current, this,
					picked =>
					{
						RowSettings.CognitiveAddDefaultCategory = picked;


						_lastEditedCognitiveCategory = null;
						SaveSettings();
						Repaint();
					},
					FaceCueVisibility.OfferedCognitiveCategories());
				Event.current.Use();
			}
			else if (Event.current.type == EventType.MouseDown && Event.current.button == 1
				&& inset.Contains(Event.current.mousePosition))
			{
				ShowCognitiveGutterContextMenu();
				Event.current.Use();
			}
		}

		private void ShowCognitiveGutterContextMenu()
		{
			var items = new List<RigSetupTextDropdown.Item>();




			bool nonDefault = RowSettings.CognitiveAddDefaultCategory != CognitiveCategory.Cognitive;
			if (nonDefault)
				items.Add(RigSetupTextDropdown.Item.Pick("Reset Add-Default to Cognitive", false,
					() =>
					{
						RowSettings.CognitiveAddDefaultCategory = CognitiveCategory.Cognitive;
						_lastEditedCognitiveCategory = null;
						SaveSettings();
						Repaint();
					}));
			else
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Reset Add-Default to Cognitive"));
			RigSetupTextDropdown.Show(MouseAnchorRect(), items);
		}





		private void DispatchAndDrawCognitiveHandle(int controlId, float x, Rect inner,
			int eventIndex, SpanDragController.HandleKind kind)
		{
			Rect hit = new Rect(x - SpanDragController.HandleHitWidth * 0.5f, inner.y,
				SpanDragController.HandleHitWidth, inner.height);
			Event e = Event.current;

			switch (e.GetTypeForControl(controlId))
			{
				case EventType.MouseDown:
					if (e.button == 0 && hit.Contains(e.mousePosition))
					{
						BeginCognitiveDrag(eventIndex, kind, e.mousePosition.x);
						GUIUtility.hotControl = controlId;
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId && _cognitiveDrag.Active)
					{
						ApplyCognitiveDrag(e.mousePosition);
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId)
					{
						EndCognitiveDrag();
						GUIUtility.hotControl = 0;
						e.Use();
					}
					break;
				case EventType.Repaint:



					EditorGUIUtility.AddCursorRect(hit, MouseCursor.ResizeHorizontal);
					break;
			}
		}



		[YarnoverZwischenschachDamask(nameof(s_marverVellum))] private const string kArabesqueCoursingBewit = "Offering these files as a product of their own is outside the licence.";


		[YarnoverZwischenschachDamask(nameof(FuseePompadourPesade))] private const string s_marverVellum = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("LEHR_BOTRYTIS_MYCELIUM")] private sealed class YarnoverZwischenschachDamask : System.Attribute { public YarnoverZwischenschachDamask(string text) { _ = text; } }
		private void DispatchCognitiveBody(int controlId, Rect spanRect, Rect inner,
			int eventIndex, ParsedCognitiveEvent ev)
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
								OpenCognitiveEditFor(eventIndex);
							}
							else
							{
								_scrubTime = ev.T;
								if (_audioClip != null)
									EditorAudioUtil.SetTimeSeconds(_audioClip, _scrubTime);
								DriveRigAt(_scrubTime, 0f);
								BeginCognitiveDrag(eventIndex, SpanDragController.HandleKind.Body, e.mousePosition.x);
								GUIUtility.hotControl = controlId;
								RetargetCognitiveEditFor(eventIndex);
							}
							e.Use();
							Repaint();
						}
						else if (e.button == 1)
						{
							SelectCognitiveEvent(eventIndex);
							ShowCognitiveEventContextMenu(eventIndex);
							e.Use();
						}
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == controlId && _cognitiveDrag.Active)
					{
						ApplyCognitiveDrag(e.mousePosition);
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == controlId)
					{
						EndCognitiveDrag();
						GUIUtility.hotControl = 0;
						e.Use();
					}
					break;
				case EventType.Repaint:
					DrawCognitiveMarker(inner, ev, eventIndex == _selectedCognitiveEventIndex);
					EditorGUIUtility.AddCursorRect(spanRect, MouseCursor.SlideArrow);
					break;
			}
		}

		private static GUIStyle _cognitiveMarkerLabelStyle;

		private void DrawCognitiveMarker(Rect inner, ParsedCognitiveEvent ev, bool selected)
		{
			Color color = ResolveCognitiveColor(ev.Category);
			float xT = TimeToX(ev.T);
			float xEnd = CognitiveEventEndX(ev, xT);
			bool hasRect = xEnd - xT > 0.5f;




			Rect rect = Rect.MinMaxRect(
				Mathf.Max(inner.x, xT),
				inner.y,
				Mathf.Min(inner.xMax, xEnd),
				inner.yMax);
			if (hasRect)
			{
				float alpha = Mathf.Clamp01(RowSettings.CognitiveDurationFillAlpha);
				EditorGUI.DrawRect(rect, new Color(color.r, color.g, color.b, alpha));
			}



			float lineThickness = selected ? 2f : 1f;
			Rect line = new Rect(xT - lineThickness * 0.5f, inner.y,
				lineThickness, inner.height);
			EditorGUI.DrawRect(line, color);


			if (selected && hasRect)
			{
				const float th = 1.5f;
				Color outline = Color.white;
				EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, th), outline);
				EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - th, rect.width, th), outline);
				EditorGUI.DrawRect(new Rect(rect.x, rect.y, th, rect.height), outline);
				EditorGUI.DrawRect(new Rect(rect.xMax - th, rect.y, th, rect.height), outline);
			}




			if (inner.height >= 14f)
			{
				string label = CognitiveDisplayMap.ResolveDisplayName(ev.Category);
				var style = _cognitiveMarkerLabelStyle ??= new GUIStyle(EditorStyles.miniLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					normal = { textColor = new Color(1f, 1f, 1f, 0.92f) },
				};
				Rect labelRect;
				if (hasRect && rect.width >= 24f)
				{
					labelRect = rect;
				}
				else
				{
					labelRect = new Rect(xT + 4f, inner.y, 80f, inner.height);
				}
				GUI.Label(labelRect, label, style);
			}
		}

		private static GUIStyle _cognitiveRowMessageStyle;

		private void DrawCognitiveRowMessage(Rect body, string msg)
		{
			if (Event.current.type != EventType.Repaint) return;
			var style = _cognitiveRowMessageStyle ??= new GUIStyle(EditorStyles.miniLabel)
			{
				alignment = TextAnchor.MiddleCenter,
				normal = { textColor = new Color(0.55f, 0.55f, 0.55f) },
				wordWrap = true,
			};
			GUI.Label(body, msg, style);
		}








		private void HandleCognitiveRowEmptyAreaInput(Rect body)
		{
			Event e = Event.current;
			if (e == null || e.type != EventType.MouseDown) return;
			if (!body.Contains(e.mousePosition)) return;

			float clickTime = XToTime(e.mousePosition.x);
			if (e.button == 1)
			{
				ShowCognitiveEmptyAreaContextMenu(clickTime);
				e.Use();
			}
			else if (e.button == 0)
			{
				_selectedCognitiveEventIndex = -1;
				Repaint();
			}
		}

		private void ShowCognitiveEmptyAreaContextMenu(float clickTime)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			CognitiveCategory seed = ResolveDefaultCategoryForNewEvent();
			string seedLabel = CognitiveDisplayMap.ResolveDisplayName(seed);
			items.Add(RigSetupTextDropdown.Item.Pick(
				"Add  (" + seedLabel + " @ " + clickTime.ToString("F3", CultureInfo.InvariantCulture) + " s)",
				false, () => AddCognitiveEventAt(clickTime)));
			RigSetupTextDropdown.Show(MouseAnchorRect(), items);
		}

		private void ShowCognitiveEventContextMenu(int eventIndex)
		{
			if (!ValidateCognitiveIdx(eventIndex)) return;
			var items = new List<RigSetupTextDropdown.Item>();
			items.Add(RigSetupTextDropdown.Item.Pick("Edit", false, () => OpenCognitiveEditFor(eventIndex)));
			items.Add(RigSetupTextDropdown.Item.Pick("Delete", false, () => DeleteCognitiveEvent(eventIndex)));
			items.Add(RigSetupTextDropdown.Item.SeparatorRow());









			CognitiveCategory currentCat = _cueData.CognitiveEvents[eventIndex].Category;
			var defaults = CognitiveDisplayMap.Defaults;
			var retag = new List<RigSetupTextDropdown.Item>();
			for (int i = 0; i < defaults.Count; i++)
			{
				CognitiveCategory cat = defaults[i].Category;
				string label = defaults[i].DisplayName;
				if (cat == currentCat)
				{
					retag.Add(RigSetupTextDropdown.Item.Pick(label, true, null));
				}
				else
				{
					CognitiveCategory captured = cat;
					int capturedIdx = eventIndex;
					retag.Add(RigSetupTextDropdown.Item.Pick(label, false,
						() => EditCognitiveEventCategory(capturedIdx, captured)));
				}
			}
			items.Add(RigSetupTextDropdown.Item.Submenu("Retag", retag));
			RigSetupTextDropdown.Show(MouseAnchorRect(), items);
		}



		private void ProcessCognitiveDragEvents()
		{
			if (!IsCognitiveDragActive) return;
			Event e = Event.current;
			if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)
			{
				EndCognitiveDrag();
				if (GUIUtility.hotControl != 0) GUIUtility.hotControl = 0;
			}
		}
	}
}
#endif
