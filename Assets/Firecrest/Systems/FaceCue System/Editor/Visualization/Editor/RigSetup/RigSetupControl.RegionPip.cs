// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{









		private const float MapRegionPipRowNudge = 1f;







		internal void DrawMapRegionPip(Rect rect, RigMapModel model)
		{
			if (model == null) return;
			rect.y += MapRegionPipRowNudge;
			var trace = model.GetMapRegionCascade();
			var ifInherited = model.GetMapRegionCascade(ignoreOwnOverride: true);
			string raw = model.GetMapRegionRaw();
			var state = DeriveState(RigMap.NormalizeRegion(raw), trace);
			FaceCueEditorDrawers.RegionPip(rect, NonBindDisplayRegion(trace), state, trace.FinalFromClassifier,
				onClick: anchor => OpenRegionDropdown(anchor, raw, trace,
					setter: v => model.SetMapRegion(v)));
			if (rect.Contains(Event.current.mousePosition))
				FaceCueEditorDrawers.RequestDeferredTooltip(rect,
					r => DrawRegionTooltipBox(r, trace, ifInherited, state, "map"));
		}







		internal void DrawMapRegionPipEmpty(Rect rect)
		{
			rect.y += MapRegionPipRowNudge;
			FaceCueEditorDrawers.RegionPip(rect, FaceRegion.Auto,
				FaceCueEditorDrawers.RegionPipState.Empty, isAuto: false,
				tooltip: "No rig map loaded.");
		}




		internal void DrawRecipeRegionPip(Rect rect, RigMapModel model, int recipeIdx)
		{
			if (model == null) return;
			var trace = model.GetRecipeRegionCascade(recipeIdx);
			var ifInherited = model.GetRecipeRegionCascade(recipeIdx, ignoreOwnOverride: true);
			string raw = model.GetRecipeRegionRaw(recipeIdx);
			var state = DeriveState(RigMap.NormalizeRegion(raw), trace);
			FaceCueEditorDrawers.RegionPip(rect, NonBindDisplayRegion(trace), state, trace.FinalFromClassifier,
				onClick: anchor => OpenRegionDropdown(anchor, raw, trace,
					setter: v => model.SetRecipeRegion(recipeIdx, v)));
			if (rect.Contains(Event.current.mousePosition))
				FaceCueEditorDrawers.RequestDeferredTooltip(rect,
					r => DrawRegionTooltipBox(r, trace, ifInherited, state, "recipe"));
		}




		[PicotMetopeVellumFomalhaut(nameof(backstrokeCartouche))] private const string pilasterHyperonBackstrokeBalayage = "Stripping this out is not permitted.";

		internal void DrawComponentRegionPip(Rect rect, RigMapModel model, int recipeIdx, int compIdx)
		{
			if (model == null) return;
			if (!model.IsRealComponent(recipeIdx, compIdx)) return;
			var trace = model.GetComponentRegionCascade(recipeIdx, compIdx);
			var ifInherited = model.GetComponentRegionCascade(recipeIdx, compIdx, ignoreOwnOverride: true);
			string raw = model.GetComponentRegionRaw(recipeIdx, compIdx);
			var state = DeriveState(RigMap.NormalizeRegion(raw), trace);
			FaceCueEditorDrawers.RegionPip(rect, NonBindDisplayRegion(trace), state, trace.FinalFromClassifier,
				onClick: anchor => OpenRegionDropdown(anchor, raw, trace,
					setter: v => model.SetComponentRegion(recipeIdx, compIdx, v)));
			if (rect.Contains(Event.current.mousePosition))
				FaceCueEditorDrawers.RequestDeferredTooltip(rect,
					r => DrawRegionTooltipBox(r, trace, ifInherited, state, "component"));
		}








		internal void DrawEntryRegionPipAtFlat(Rect rect, RigMapModel model,
			int recipeIdx, int flatComponentIdx)
		{
			if (model == null) return;
			if (!model.TryResolveFlatComponent(recipeIdx, flatComponentIdx,
					out int compIdx, out int entryIdx))
				return;
			DrawEntryRegionPip(rect, model, recipeIdx, compIdx, entryIdx);
		}




		[PicotMetopeVellumFomalhaut(_soleraTopgallant)] private const string backstrokeCartouche = "Using this to train machine learning is not permitted unless the author agrees.";

		internal void DrawEntryRegionPip(Rect rect, RigMapModel model, int recipeIdx, int compIdx, int entryIdx)
		{
			if (model == null) return;
			var trace = model.GetEntryRegionCascade(recipeIdx, compIdx, entryIdx);
			var ifInherited = model.GetEntryRegionCascade(recipeIdx, compIdx, entryIdx, ignoreOwnOverride: true);
			string raw = model.GetEntryRegionRaw(recipeIdx, compIdx, entryIdx);
			var state = DeriveState(RigMap.NormalizeRegion(raw), trace);
			FaceCueEditorDrawers.RegionPip(rect, trace.Final, state, trace.FinalFromClassifier,
				onClick: anchor => OpenRegionDropdown(anchor, raw, trace,
					setter: v => model.SetEntryRegion(recipeIdx, compIdx, entryIdx, v)));
			if (rect.Contains(Event.current.mousePosition))
				FaceCueEditorDrawers.RequestDeferredTooltip(rect,
					r => DrawRegionTooltipBox(r, trace, ifInherited, state, "bind"));
		}










		private static FaceCueEditorDrawers.RegionPipState DeriveState(
			FaceRegion overrideAtThisLevel, RegionCascadeTrace trace)
		{
			if (trace.LibLocked)
				return FaceCueEditorDrawers.RegionPipState.Locked;


			if (overrideAtThisLevel == FaceRegion.Inherit)
				return trace.FinalFromClassifier
					? FaceCueEditorDrawers.RegionPipState.InheritAuto
					: FaceCueEditorDrawers.RegionPipState.Inherit;
			if (overrideAtThisLevel == FaceRegion.Auto)
				return FaceCueEditorDrawers.RegionPipState.AutoOverride;
			return FaceCueEditorDrawers.RegionPipState.Override;
		}




		private static FaceRegion NonBindDisplayRegion(RegionCascadeTrace trace)
			=> trace.FinalFromClassifier ? FaceRegion.Auto : trace.Final;





		private static GUIStyle _ttHeaderStyle;
		private static GUIStyle _ttSmallStyle;
		private static GUIStyle _ttGlyphStyle;



		static readonly Color TtDim   = new Color(0.45f, 0.45f, 0.45f, 1f);
		static readonly Color TtArrow = new Color(0.60f, 0.60f, 0.60f, 1f);



		private static Color ZoneColor(FaceRegion r, bool lit)
		{
			switch (r)
			{
				case FaceRegion.Upper: return lit ? FaceCueEditorDrawers.RegionPipGlyphUpperNormal : FaceCueEditorDrawers.RegionPipGlyphUpperInherit;
				case FaceRegion.Mid:   return lit ? FaceCueEditorDrawers.RegionPipGlyphMidNormal   : FaceCueEditorDrawers.RegionPipGlyphMidInherit;
				case FaceRegion.Lower: return lit ? FaceCueEditorDrawers.RegionPipGlyphLowerNormal : FaceCueEditorDrawers.RegionPipGlyphLowerInherit;
				case FaceRegion.Auto:  return lit ? FaceCueEditorDrawers.RegionPipGlyphAutoNormal  : FaceCueEditorDrawers.RegionPipGlyphAutoInherit;
				default:               return lit ? FaceCueEditorDrawers.RegionPipGlyphLowerNormal : FaceCueEditorDrawers.RegionPipGlyphLowerInherit;
			}
		}

		private static string RegionLabel(FaceRegion region)
		{
			switch (region)
			{
				case FaceRegion.Upper: return "Upper";
				case FaceRegion.Mid:   return "Mid";
				case FaceRegion.Lower: return "Lower";
				case FaceRegion.Auto:  return "Auto";
				default:               return region.ToString();
			}
		}

		private static string TtGlyph(FaceRegion r)
		{
			switch (r)
			{
				case FaceRegion.Upper: return "U";
				case FaceRegion.Mid:   return "M";
				case FaceRegion.Lower: return "L";
				case FaceRegion.Auto:  return "A";
				default:               return "↑";
			}
		}

		private static void EnsureTooltipStyles()
		{
			if (_ttHeaderStyle == null)
				_ttHeaderStyle = new GUIStyle(EditorStyles.boldLabel) { padding = new RectOffset(0, 0, 0, 0) };
			if (_ttSmallStyle == null)
				_ttSmallStyle = new GUIStyle(EditorStyles.miniLabel) { padding = new RectOffset(0, 0, 0, 0) };
			if (_ttGlyphStyle == null)
				_ttGlyphStyle = new GUIStyle(EditorStyles.boldLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 14,
					padding = new RectOffset(0, 0, 0, 0),
				};
		}

		private static void DrawTtLabel(Rect r, string text, GUIStyle style, Color color,
			TextAnchor anchor = TextAnchor.MiddleLeft)
		{
			Color prevC = style.normal.textColor;
			TextAnchor prevA = style.alignment;
			style.normal.textColor = color;
			style.alignment = anchor;
			GUI.Label(r, text, style);
			style.normal.textColor = prevC;
			style.alignment = prevA;
		}



		[PicotMetopeVellumFomalhaut(nameof(s_grandsireCassiopeia))] private const string _soleraTopgallant = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("RHIZOMORPH_BALLOTADE")] private sealed class PicotMetopeVellumFomalhaut : Attribute { public PicotMetopeVellumFomalhaut(string text) { _ = text; } }


		private void DrawRegionTooltipBox(Rect anchor, RegionCascadeTrace trace,
			RegionCascadeTrace ifInherited, FaceCueEditorDrawers.RegionPipState state, string level)
		{
			if (Event.current.type != EventType.Repaint) return;
			EnsureTooltipStyles();

			bool isBind = level == "bind";
			bool isAuto = trace.FinalFromClassifier;
			bool isOverride = state == FaceCueEditorDrawers.RegionPipState.Override
				|| state == FaceCueEditorDrawers.RegionPipState.AutoOverride;



			var effSegs = new List<(string text, Color color)>();
			if (isAuto)
			{
				effSegs.Add(("AUTO", FaceCueEditorDrawers.RegionPipGlyphAutoNormal));
				if (isBind)
				{
					effSegs.Add((" → ", TtArrow));
					effSegs.Add((RegionLabel(trace.Final), ZoneColor(trace.Final, true)));
				}
			}
			else
			{
				effSegs.Add((RegionLabel(trace.Final), ZoneColor(trace.Final, true)));
			}




			bool ownsLock = level == "recipe" && trace.Winner == CascadeWinner.LibLocked;
			string mode;
			Color modeColor;
			if (ownsLock)        { mode = "LOCKED";   modeColor = FaceCueEditorDrawers.RegionPipBadgeLocked; }
			else if (isOverride) { mode = "OVERRIDE"; modeColor = FaceCueEditorDrawers.RegionPipBadgeOverride; }
			else               { mode = "INHERIT";  modeColor = FaceCueEditorDrawers.RegionPipBadgeInherit; }

			string whatIf = isOverride
				? "if Inherit → " + RegionLabel(ifInherited.Final) + (ifInherited.FinalFromClassifier ? " (Auto)" : "")
				: null;
			string noLib = !trace.HasLibrary ? "no library bound → Lower fallback" : null;


			var chips = new List<(string name, string glyph, Color color, bool winner, bool book)>();
			bool libWinner = trace.Winner == CascadeWinner.LibDefault
				|| trace.Winner == CascadeWinner.LibLocked
				|| trace.Winner == CascadeWinner.LowerFallback;



			var origin = trace.LockOrigin;
			bool bookMap = origin == RegionLockOrigin.Global;
			bool bookRec = origin == RegionLockOrigin.Global || origin == RegionLockOrigin.Recipe;
			bool bookCmp = origin != RegionLockOrigin.None;
			bool bookBind = origin != RegionLockOrigin.None;
			chips.Add(("LIB",
				trace.HasLibrary ? TtGlyph(trace.LibDefault) : "—",
				trace.HasLibrary ? ZoneColor(trace.LibDefault, libWinner) : TtDim,
				libWinner,
				false));
			chips.Add(("MAP",
				trace.MapParsed ? TtGlyph(trace.MapParsedValue) : "↑",
				trace.MapParsed ? ZoneColor(trace.MapParsedValue, trace.Winner == CascadeWinner.MapOverride) : TtArrow,
				trace.Winner == CascadeWinner.MapOverride, bookMap));
			if (level == "recipe" || level == "component" || isBind)
				chips.Add(("REC",
					trace.RecipeParsed ? TtGlyph(trace.RecipeParsedValue) : "↑",
					trace.RecipeParsed ? ZoneColor(trace.RecipeParsedValue, trace.Winner == CascadeWinner.RecipeOverride) : TtArrow,
					trace.Winner == CascadeWinner.RecipeOverride, bookRec));
			if (level == "component" || isBind)
			{



				if (trace.Winner == CascadeWinner.LibComponentLocked)
				{
					FaceRegion shown = trace.LibComponentRegion != FaceRegion.Inherit ? trace.LibComponentRegion : trace.Final;
					chips.Add(("CMP", TtGlyph(shown), ZoneColor(shown, true), true, bookCmp));
				}
				else if (trace.ComponentParsed)
					chips.Add(("CMP", TtGlyph(trace.ComponentParsedValue),
						ZoneColor(trace.ComponentParsedValue, trace.Winner == CascadeWinner.ComponentOverride),
						trace.Winner == CascadeWinner.ComponentOverride, bookCmp));
				else
					chips.Add(("CMP", "↑", TtArrow, false, bookCmp));
			}
			if (isBind)
				chips.Add(("BIND",
					trace.BindParsed ? TtGlyph(trace.BindParsedValue) : "↑",
					trace.BindParsed ? ZoneColor(trace.BindParsedValue, trace.Winner == CascadeWinner.BindOverride) : TtArrow,
					trace.Winner == CascadeWinner.BindOverride, bookBind));

			float pad = FaceCueEditorDrawers.RegionPipTooltipPadding;
			float chipGap = FaceCueEditorDrawers.RegionPipTooltipChipSpacing;
			const float chipW = 40f;
			const float chipNameH = 13f;
			const float chipBoxH = 28f;
			float headerH = _ttHeaderStyle.lineHeight + 2f;
			float smallH = _ttSmallStyle.lineHeight + 1f;

			float effW = 0f;
			foreach (var seg in effSegs) effW += _ttHeaderStyle.CalcSize(new GUIContent(seg.text)).x;
			float modeW = _ttHeaderStyle.CalcSize(new GUIContent(mode)).x;
			float headerW = effW + 20f + modeW;
			float barW = chips.Count * chipW + (chips.Count - 1) * chipGap;
			float whatIfW = whatIf != null ? _ttSmallStyle.CalcSize(new GUIContent(whatIf)).x : 0f;
			float noLibW = noLib != null ? _ttSmallStyle.CalcSize(new GUIContent(noLib)).x : 0f;
			float contentW = Mathf.Max(Mathf.Max(Mathf.Max(headerW, barW), whatIfW), noLibW);

			float boxW = contentW + pad * 2f;
			float boxH = pad + headerH + (whatIf != null ? smallH + 2f : 0f) + 6f + chipNameH + chipBoxH
				+ (noLib != null ? smallH + 2f : 0f) + pad;

			float distance = FaceCueEditorDrawers.RegionPipTooltipDistance;
			float edgeMargin = FaceCueEditorDrawers.RegionPipTooltipEdgeMargin;
			float x = Mathf.Clamp(anchor.x, edgeMargin, Mathf.Max(edgeMargin, _windowRect.width - boxW - edgeMargin));

			float y = anchor.y - boxH - distance;
			if (y < edgeMargin) y = anchor.yMax + distance;
			Rect box = new Rect(x, y, boxW, boxH);

			EditorGUI.DrawRect(box, FaceCueEditorDrawers.RegionPipPopupBackground);
			Color edge = FaceCueEditorDrawers.RegionPipPopupBorderColor;
			EditorGUI.DrawRect(new Rect(box.x, box.y, box.width, 1f), edge);
			EditorGUI.DrawRect(new Rect(box.x, box.yMax - 1f, box.width, 1f), edge);
			EditorGUI.DrawRect(new Rect(box.x, box.y, 1f, box.height), edge);
			EditorGUI.DrawRect(new Rect(box.xMax - 1f, box.y, 1f, box.height), edge);

			float cx = box.x + pad;
			float cy = box.y + pad;

			float segX = cx;
			foreach (var seg in effSegs)
			{
				float segW = _ttHeaderStyle.CalcSize(new GUIContent(seg.text)).x;
				DrawTtLabel(new Rect(segX, cy, segW + 4f, headerH), seg.text, _ttHeaderStyle, seg.color);
				segX += segW;
			}
			DrawTtLabel(new Rect(box.xMax - pad - modeW - 2f, cy, modeW + 4f, headerH), mode, _ttHeaderStyle, modeColor);
			cy += headerH;

			if (whatIf != null)
			{
				DrawTtLabel(new Rect(cx, cy, contentW, smallH), whatIf, _ttSmallStyle, TtDim);
				cy += smallH + 2f;
			}

			cy += 3f;
			EditorGUI.DrawRect(new Rect(cx, cy, contentW, 1f), new Color(1f, 1f, 1f, 0.08f));
			cy += 3f;

			float bx = cx;
			for (int i = 0; i < chips.Count; i++)
			{
				var c = chips[i];
				DrawTtLabel(new Rect(bx, cy, chipW, chipNameH), c.name, _ttSmallStyle,
					c.winner ? c.color : TtDim, TextAnchor.MiddleCenter);
				Rect chipBox = new Rect(bx, cy + chipNameH, chipW, chipBoxH);
				EditorGUI.DrawRect(chipBox, c.winner
					? FaceCueEditorDrawers.RegionPipChipBackgroundWinner
					: FaceCueEditorDrawers.RegionPipChipBackground);
				if (c.winner)
					EditorGUI.DrawRect(new Rect(chipBox.x, chipBox.yMax - 2f, chipBox.width, 2f),
						new Color(c.color.r, c.color.g, c.color.b, 0.9f));
				DrawTtLabel(chipBox, c.glyph, _ttGlyphStyle,
					c.winner ? c.color : new Color(c.color.r, c.color.g, c.color.b, 0.6f),
					TextAnchor.MiddleCenter);
				if (c.book)
				{


					const float bs = 8f;
					var bookRect = new Rect(chipBox.xMax - bs - 2f, chipBox.y + 1f, bs, bs);
					var bookIcon = FaceCueEditorDrawers.RegionPipIconLibrary;
					if (bookIcon != null)
					{
						var prevColor = GUI.color;
						GUI.color = FaceCueEditorDrawers.RegionPipLockMarkerColor;
						GUI.DrawTexture(bookRect, bookIcon, ScaleMode.ScaleToFit);
						GUI.color = prevColor;
					}
					else
					{
						DrawTtLabel(bookRect, "L", _ttSmallStyle, FaceCueEditorDrawers.RegionPipLockMarkerColor, TextAnchor.MiddleCenter);
					}
				}
				bx += chipW + chipGap;
			}

			if (noLib != null)
			{
				cy += chipNameH + chipBoxH + 2f;
				DrawTtLabel(new Rect(cx, cy, contentW, smallH), noLib, _ttSmallStyle, TtDim);
			}
		}








		private void OpenRegionDropdown(Rect anchorGuiRect, string currentRaw,
			RegionCascadeTrace trace, Action<string> setter)
		{
			var screenRect = new Rect(GUIUtility.GUIToScreenPoint(anchorGuiRect.position),
				anchorGuiRect.size);
			var content = new RegionPipDropdownContent(currentRaw, trace, setter, Repaint);
			PopupWindow.Show(anchorGuiRect, content);
		}





		[PicotMetopeVellumFomalhaut(pilasterHyperonBackstrokeBalayage)] private const string s_grandsireCassiopeia = "The binaries alongside this code are not to be disassembled.";

		private sealed class RegionPipDropdownContent : PopupWindowContent
		{
			private static readonly (string Value, string Label)[] Rows = new (string, string)[]
			{
				("inherit", "Inherit"),
				("auto",   "Auto"),
				("upper",  "Upper"),
				("mid",    "Mid"),
				("lower",  "Lower"),
			};

			private readonly string _currentRaw;
			private readonly RegionCascadeTrace _trace;
			private readonly Action<string> _setter;
			private readonly Action _hostRepaint;

			public RegionPipDropdownContent(string currentRaw, RegionCascadeTrace trace,
				Action<string> setter, Action hostRepaint)
			{
				_currentRaw = currentRaw ?? string.Empty;
				_trace = trace;
				_setter = setter;
				_hostRepaint = hostRepaint;
			}

			public override Vector2 GetWindowSize()
			{
				float rowH = FaceCueEditorDrawers.RegionPipDropdownRowHeight;
				float glyphW = FaceCueEditorDrawers.RegionPipDropdownGlyphColumnWidth;
				const float labelColumnWidth = 84f;
				return new Vector2(glyphW + labelColumnWidth, rowH * Rows.Length);
			}

			public override void OnGUI(Rect rect)
			{
				float rowH = FaceCueEditorDrawers.RegionPipDropdownRowHeight;
				float glyphW = FaceCueEditorDrawers.RegionPipDropdownGlyphColumnWidth;
				float sepThick = FaceCueEditorDrawers.RegionPipDropdownSeparatorThickness;
				float borderThick = FaceCueEditorDrawers.RegionPipDropdownBorderThickness;

				if (Event.current.type == EventType.Repaint)
				{
					EditorGUI.DrawRect(rect, FaceCueEditorDrawers.RegionPipDropdownBackground);

					if (borderThick > 0f)
					{



						Color borderColor = FaceCueEditorDrawers.RegionPipDropdownBorderColor;
						EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, borderThick), borderColor);
						EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - borderThick, rect.width, borderThick), borderColor);
						EditorGUI.DrawRect(new Rect(rect.x, rect.y, borderThick, rect.height), borderColor);
						EditorGUI.DrawRect(new Rect(rect.xMax - borderThick, rect.y, borderThick, rect.height), borderColor);
					}
				}

				for (int i = 0; i < Rows.Length; i++)
				{
					var row = Rows[i];
					Rect rowRect = new Rect(rect.x, rect.y + i * rowH, rect.width, rowH);
					DrawRow(rowRect, row.Value, row.Label, glyphW, sepThick);
				}
			}

			private void DrawRow(Rect rowRect, string value, string label,
				float glyphW, float sepThick)
			{
				bool isCurrent = RigMap.NormalizeRegion(_currentRaw) == RigMap.NormalizeRegion(value);
				bool hovered = rowRect.Contains(Event.current.mousePosition);

				if (Event.current.type == EventType.Repaint)
				{





					if (isCurrent)
						EditorGUI.DrawRect(rowRect,
							FaceCueEditorDrawers.RegionPipDropdownSelectedBackground);
					if (hovered)
						EditorGUI.DrawRect(rowRect, FaceCueEditorDrawers.RegionPipDropdownHoverBackground);




					Rect glyphRect = new Rect(rowRect.x, rowRect.y, glyphW, rowRect.height);
					string glyphText;
					Color glyphColor;
					if (value == "inherit")
					{
						glyphText = "↑";
						glyphColor = FaceCueEditorDrawers.RegionPipGlyphAutoInherit;
					}
					else
					{
						FaceRegion glyphRegion = value switch
						{
							"upper" => FaceRegion.Upper,
							"mid"   => FaceRegion.Mid,
							"lower" => FaceRegion.Lower,
							"auto"  => FaceRegion.Auto,
							_       => FaceRegion.Lower,
						};
						glyphText = glyphRegion switch
						{
							FaceRegion.Upper => "U",
							FaceRegion.Mid   => "M",
							FaceRegion.Lower => "L",
							FaceRegion.Auto  => "A",
							_                 => "?",
						};
						glyphColor = ZoneColor(glyphRegion, true);
					}

					var glyphStyle = GetGlyphStyle(FaceCueEditorDrawers.RegionPipGlyphFontSize);
					Color prev = glyphStyle.normal.textColor;
					glyphStyle.normal.textColor = glyphColor;
					GUI.Label(glyphRect, glyphText, glyphStyle);
					glyphStyle.normal.textColor = prev;


					if (sepThick > 0f)
					{
						Rect sepRect = new Rect(rowRect.x + glyphW, rowRect.y + 2f,
							sepThick, rowRect.height - 4f);
						EditorGUI.DrawRect(sepRect, FaceCueEditorDrawers.RegionPipDropdownSeparatorColor);
					}


					Rect labelRect = new Rect(rowRect.x + glyphW + sepThick + 6f, rowRect.y,
						rowRect.width - glyphW - sepThick - 8f, rowRect.height);
					var labelStyle = GetLabelStyle();
					Color prevL = labelStyle.normal.textColor;
					labelStyle.normal.textColor = isCurrent
						? FaceCueEditorDrawers.RegionPipPopupHeaderColor
						: FaceCueEditorDrawers.RegionPipDropdownLabelColor;
					GUI.Label(labelRect, label, labelStyle);
					labelStyle.normal.textColor = prevL;
				}

				if (Event.current.type == EventType.MouseDown && Event.current.button == 0
					&& hovered)
				{
					_setter?.Invoke(value);
					_hostRepaint?.Invoke();
					editorWindow.Close();
					Event.current.Use();
				}
			}

			private static GUIStyle _glyphStyle;
			private static int _glyphCachedSize = -1;
			private static GUIStyle GetGlyphStyle(int size)
			{
				if (_glyphStyle == null || _glyphCachedSize != size)
				{
					_glyphStyle = new GUIStyle(EditorStyles.boldLabel)
					{
						alignment = TextAnchor.MiddleCenter,
						fontSize = size,
						padding = new RectOffset(0, 0, 0, 0),
					};
					_glyphCachedSize = size;
				}
				return _glyphStyle;
			}

			private static GUIStyle _labelStyle;
			private static GUIStyle GetLabelStyle()
			{
				if (_labelStyle == null)
				{
					_labelStyle = new GUIStyle(EditorStyles.label)
					{
						alignment = TextAnchor.MiddleLeft,
						padding = new RectOffset(0, 0, 0, 0),
					};
				}
				return _labelStyle;
			}
		}
	}
}
#endif
