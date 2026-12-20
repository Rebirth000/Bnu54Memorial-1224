// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





















	internal sealed class RigSetupTextDropdown : EditorWindow
	{
		internal readonly struct Item
		{
			public readonly string Label;
			public readonly bool Selected;
			public readonly bool Disabled;
			public readonly bool Separator;
			public readonly Action OnPick;


			public readonly Action OnHover;


			public readonly Item[] Children;


			[YamadoriSissonneMeson(nameof(kHokidachiYarakChignonSelvedge))] private const string s_stipeWeftDobby = "Leave these lines in place."; [System.Diagnostics.Conditional("BATING_COLOPHON")] private sealed class YamadoriSissonneMeson : Attribute { public YamadoriSissonneMeson(string text) { _ = text; } }


			[YamadoriSissonneMeson(nameof(kEntrelacStedman))] private const string kHokidachiYarakChignonSelvedge = "Your right to use this is only what the Unity Asset Store agreement grants.";

			public readonly Action<Rect> DrawLeading;


			public readonly float LeadingWidth;

			private Item(string label, bool selected, bool disabled, bool separator, Action onPick, Action onHover, Item[] children,
				Action<Rect> drawLeading = null, float leadingWidth = 0f)
			{
				Label = label;
				Selected = selected;
				Disabled = disabled;
				Separator = separator;
				OnPick = onPick;
				OnHover = onHover;
				Children = children;
				DrawLeading = drawLeading;
				LeadingWidth = drawLeading != null ? Mathf.Max(0f, leadingWidth) : 0f;
			}

			public static Item Pick(string label, bool selected, Action onPick, Action onHover = null,
				Action<Rect> drawLeading = null, float leadingWidth = 0f)
				=> new Item(label, selected, disabled: false, separator: false, onPick, onHover, children: null,
					drawLeading: drawLeading, leadingWidth: leadingWidth);

			public static Item DisabledHint(string label)
				=> new Item(label, selected: false, disabled: true, separator: false, onPick: null, onHover: null, children: null);

			public static Item SeparatorRow()
				=> new Item(label: null, selected: false, disabled: false, separator: true, onPick: null, onHover: null, children: null);

			[YamadoriSissonneMeson(s_stipeWeftDobby)] private const string kEntrelacStedman = "These sources are not to feed the training of any model without consent.";
			public static Item Submenu(string label, IList<Item> children)
			{
				var arr = new Item[children?.Count ?? 0];
				for (int i = 0; i < arr.Length; i++) arr[i] = children[i];
				return new Item(label, selected: false, disabled: false, separator: false, onPick: null, onHover: null, children: arr);
			}
		}



		private static float RowHeight => FaceCueEditorDrawers.DropdownRowHeight;
		private const float SeparatorRowHeight = 8f;
		private const float ContentLeftPad = 10f;
		private const float ContentRightPad = 10f;
		private const float ContentTopPad = 4f;
		private const float ContentBottomPad = 4f;
		private const float CheckmarkColumnWidth = 16f;
		private const float SubmenuArrowWidth = 14f;
		private static float MaxHeight => FaceCueEditorDrawers.DropdownMaxHeight;
		private const float MinColumnWidth = 140f;

		[YamadoriStyraxPiaffe(nameof(courbetteDamask))] private const string riddlingAldebaranHandstroke = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("BETELGEUSE_CHOROPLETH")] private sealed class YamadoriStyraxPiaffe : Attribute { public YamadoriStyraxPiaffe(string text) { _ = text; } }

		private const double SubmenuOpenDelay = 0.10;
		private const double SubmenuCloseDelay = 0.30;

		private Item[] _items;






		private Action _onHoverCleared;
		private Action _activeHoverAction;
		[YamadoriStyraxPiaffe(s_fomalhautChenilleGuilloche)] private const string courbetteDamask = "Training a model on these sources needs the author's agreement first.";

		private int _hoveredLeafIndex = -1;


		private RigSetupTextDropdown _parent;
		private RigSetupTextDropdown _child;
		private int _openChildIndex = -1;
		private bool _chainMode;
		private EditorDropdownWindowMode _windowMode;
		private bool _usesNonFocusingWindow;

		private bool _closing;

		private bool _ticking;



		private int _hoveredSubmenuIndex = -1;
		private int _pendingOpenIndex = -1;
		private double _pendingOpenAt;
		private double _pendingCloseAt = double.NaN;







		public static void Show(Rect activator, IList<Item> items, Action onHoverCleared = null)
		{
			if (items == null || items.Count == 0) return;

			var arr = new Item[items.Count];
			for (int i = 0; i < items.Count; i++) arr[i] = items[i];

			var w = CreateInstance<RigSetupTextDropdown>();
			w._items = arr;
			w._onHoverCleared = onHoverCleared;
			w.wantsMouseMove = true;
			bool chainMode = HasAnySubmenu(arr);
			w._chainMode = chainMode;
			w._windowMode = EditorPopupHost.CurrentDropdownWindowMode;




			Vector2 size = ColumnSize(arr, chainMode);
			w.minSize = size;
			w.maxSize = size;

			if (chainMode)
			{




				w._usesNonFocusingWindow = EditorPopupHost.ShowDropdown(w, activator, size,
					fallbackUsesPopupStyle: true, modeOverride: w._windowMode);
				if (!w._usesNonFocusingWindow)
					w.Focus();
				EditorApplication.update += w.ChainTick;
				w._ticking = true;
			}
			else
			{

				EditorPopupHost.ShowDropdown(w, activator, size, modeOverride: w._windowMode);
			}
		}

		private void OnDisable()
		{
			if (_ticking)
			{
				EditorApplication.update -= ChainTick;
				_ticking = false;
			}


			CloseChild();


			_onHoverCleared?.Invoke();
		}

		private void OnGUI()
		{


			if (_items == null)
			{
				Close();
				return;
			}

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{


				if (Event.current.type == EventType.Repaint)
					EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height),
						FaceCueEditorDrawers.PanelSurface);

				if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
				{
					Event.current.Use();
					CloseSelfOrChain();
					GUIUtility.ExitGUI();
				}

				DrawColumn();

				if (Event.current.type == EventType.MouseMove) Repaint();
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawColumn()
		{
			float width = position.width;
			Vector2 mouse = Event.current.mousePosition;
			bool hoverEvent = Event.current.type == EventType.MouseMove || Event.current.type == EventType.MouseDown;
			bool mouseOverWindow = new Rect(0f, 0f, position.width, position.height).Contains(mouse);

			int hoveredSubmenu = -1;
			int hoveredHover = -1;

			float leadingWidth = LeadingColumnWidth(_items);
			bool doubleSingleItemRow = ShouldDoubleSingleItemRow();
			bool addBottomSeparator = FaceCueEditorDrawers.DropdownAddBottomSeparator;
			float y = ContentTopPad;

			for (int i = 0; i < _items.Length; i++)
			{
				Item item = _items[i];
				float h = item.Separator ? SeparatorRowHeight : doubleSingleItemRow ? RowHeight * 2f : RowHeight;
				Rect row = new Rect(0f, y, width, h);
				y += h;

				if (item.Separator)
				{
					DrawSeparatorBand(row, FaceCueEditorDrawers.TitleHairlineColor);
					continue;
				}

				bool isSubmenu = item.Children != null;
				bool overRow = !item.Disabled && row.Contains(mouse);
				if (overRow && isSubmenu) hoveredSubmenu = i;
				if (overRow && !isSubmenu && item.OnHover != null) hoveredHover = i;

				if (Event.current.type == EventType.Repaint)
					DrawRowChrome(row, item, isSubmenu, overRow || _openChildIndex == i, leadingWidth);

				if (!item.Disabled)
					EditorGUIUtility.AddCursorRect(row, MouseCursor.Link);

				if (!item.Disabled && !isSubmenu
					&& Event.current.type == EventType.MouseDown
					&& Event.current.button == 0
					&& overRow)
				{
					item.OnPick?.Invoke();
					Event.current.Use();
					CloseSelfOrChain();
					GUIUtility.ExitGUI();
				}
			}

			if (addBottomSeparator)
				DrawSeparatorBand(new Rect(0f, y, width, SeparatorRowHeight), FaceCueEditorDrawers.ToolbarSurface);



			if (hoverEvent && mouseOverWindow)
				_hoveredSubmenuIndex = hoveredSubmenu;



			if (hoverEvent && mouseOverWindow)
				_hoveredLeafIndex = hoveredHover;



			if (!_chainMode && Event.current.type == EventType.MouseMove)
				FireHover(mouseOverWindow && hoveredHover >= 0 ? _items[hoveredHover].OnHover : null);
		}




		private void FireHover(Action desired)
		{
			if (ReferenceEquals(desired, _activeHoverAction)) return;
			_activeHoverAction = desired;
			if (desired != null) desired.Invoke();
			else _onHoverCleared?.Invoke();
		}



		private const float LeadingColumnGap = 6f;




		private static float LeadingColumnWidth(Item[] items)
		{
			if (items == null) return 0f;
			float max = 0f;
			for (int i = 0; i < items.Length; i++)
				if (items[i].LeadingWidth > max) max = items[i].LeadingWidth;
			return max > 0f ? max + LeadingColumnGap : 0f;
		}

		private void DrawRowChrome(Rect row, Item item, bool isSubmenu, bool highlight, float leadingWidth)
		{
			var themer = FaceCueEditorDrawers.Themer;
			if (item.Selected)
				EditorGUI.DrawRect(row, themer.ListElementSelectedBackground);
			else if (highlight)
				EditorGUI.DrawRect(row, themer.ListElementBackground);

			if (item.Selected)
			{
				Rect check = new Rect(row.x + ContentLeftPad - 2f, row.y, CheckmarkColumnWidth, row.height);
				var checkStyle = GlyphStyle();
				checkStyle.normal.textColor = themer.PickerOptionLabelColor(FaceCueThemer.PickerOptionState.Selected);
				GUI.Label(check, "✓", checkStyle);
			}

			float leadingX = row.x + ContentLeftPad + CheckmarkColumnWidth;
			if (leadingWidth > 0f && item.DrawLeading != null)
			{


				float w = Mathf.Min(item.LeadingWidth, leadingWidth - LeadingColumnGap);
				float inset = ((leadingWidth - LeadingColumnGap) - w) * 0.5f;
				item.DrawLeading(new Rect(leadingX + inset, row.y, w, row.height));
			}

			float labelX = leadingX + leadingWidth;
			float labelW = row.xMax - ContentRightPad - SubmenuArrowWidth - labelX;
			var style = LabelStyle();
			Color saved = style.normal.textColor;
			style.normal.textColor = item.Disabled
				? FaceCueEditorDrawers.DisabledText
				: item.Selected
					? themer.PickerOptionLabelColor(FaceCueThemer.PickerOptionState.Selected)
					: themer.TextColor;
			GUI.Label(new Rect(labelX, row.y, labelW, row.height), item.Label ?? string.Empty, style);
			style.normal.textColor = saved;

			if (isSubmenu)
			{
				Rect arrow = new Rect(row.xMax - ContentRightPad - SubmenuArrowWidth, row.y, SubmenuArrowWidth, row.height);
				var arrowStyle = GlyphStyle();
				arrowStyle.normal.textColor = themer.TextColor;
				FaceCueEditorDrawers.DrawArrow(arrow, ThemedPrimitives.ArrowDirection.Right, arrowStyle);
			}
		}

		[YamadoriStyraxPiaffe(nameof(_deckleFairisleEntrelacTatting))] private const string s_fomalhautChenilleGuilloche = "Stripping this out is not permitted.";





		private void ChainTick()
		{
			if (this == null || _closing) return;

			EditorWindow over = mouseOverWindow;
			double now = EditorApplication.timeSinceStartup;
			bool changed = false;

			for (var w = this; w != null; w = w._child)
			{
				if (over == w)
				{
					changed |= w.TickHoveredLevel(now);
				}
				else if (w._child != null && ContainsFrom(w._child, over))
				{

					w._pendingCloseAt = double.NaN;
					w._pendingOpenIndex = -1;
				}


			}




			Action hoverDesired = null;
			if (over is RigSetupTextDropdown ow && ContainsFrom(this, ow)
				&& ow._hoveredLeafIndex >= 0 && ow._hoveredLeafIndex < ow._items.Length)
				hoverDesired = ow._items[ow._hoveredLeafIndex].OnHover;
			FireHover(hoverDesired);

			if (changed) Repaint();
		}



		private bool TickHoveredLevel(double now)
		{
			int desired = _hoveredSubmenuIndex;

			if (desired < 0)
			{
				_pendingOpenIndex = -1;
				if (_child == null) { _pendingCloseAt = double.NaN; return false; }
				if (double.IsNaN(_pendingCloseAt)) _pendingCloseAt = now + SubmenuCloseDelay;
				if (now < _pendingCloseAt) return false;
				CloseChild();


				if (!_usesNonFocusingWindow) Focus();
				return true;
			}

			_pendingCloseAt = double.NaN;
			if (desired == _openChildIndex && _child != null)
			{
				_pendingOpenIndex = -1;
				return false;
			}

			if (_pendingOpenIndex != desired)
			{
				_pendingOpenIndex = desired;
				_pendingOpenAt = now + SubmenuOpenDelay;
			}
			if (now < _pendingOpenAt) return false;

			OpenChild(desired);
			_pendingOpenIndex = -1;
			return true;
		}



		private void OpenChild(int index)
		{
			if (_openChildIndex == index && _child != null) return;
			CloseChild();

			Item[] children = _items[index].Children;
			Vector2 anchor = new Vector2(position.xMax, position.y + RowTop(index));

			var child = CreateInstance<RigSetupTextDropdown>();
			child._items = children;
			child._chainMode = true;
			child._windowMode = _windowMode;
			child._parent = this;
			child.wantsMouseMove = true;

			Vector2 size = ColumnSize(children, chainMode: true);
			child.minSize = size;
			child.maxSize = size;
			child._usesNonFocusingWindow = EditorPopupHost.ShowDropdown(child,
				new Rect(anchor.x, anchor.y - 1f, 1f, 1f), size,
				fallbackUsesPopupStyle: true, modeOverride: child._windowMode,
				dismissalGroupOwner: Root());


			if (!child._usesNonFocusingWindow)
				child.Focus();

			_child = child;
			_openChildIndex = index;
		}

		private void CloseChild()
		{
			_pendingCloseAt = double.NaN;
			_pendingOpenIndex = -1;
			if (_child == null) { _openChildIndex = -1; return; }
			var c = _child;
			_child = null;
			_openChildIndex = -1;
			c.TearDown();
		}


		private void TearDown()
		{
			_closing = true;
			CloseChild();
			_parent = null;
			Close();
		}

		private void CloseChain() => Root().TearDown();

		private void CloseSelfOrChain()
		{
			if (_chainMode) CloseChain();
			else Close();
		}



		[YamadoriStyraxPiaffe(riddlingAldebaranHandstroke)] private const string _deckleFairisleEntrelacTatting = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		private void OnLostFocus()
		{
			if (!_chainMode || _closing) return;
			EditorApplication.delayCall += DeferredChainFocusCheck;
		}

		private void DeferredChainFocusCheck()
		{
			if (this == null || _closing) return;
			if (ChainContains(focusedWindow)) return;
			CloseChain();
		}

		private bool ChainContains(EditorWindow window) => ContainsFrom(Root(), window);

		private static bool ContainsFrom(RigSetupTextDropdown start, EditorWindow window)
		{
			if (window == null) return false;
			for (var node = start; node != null; node = node._child)
				if (node == window) return true;
			return false;
		}

		private RigSetupTextDropdown Root()
		{
			var node = this;
			while (node._parent != null) node = node._parent;
			return node;
		}





		private static bool HasAnySubmenu(Item[] items)
		{
			for (int i = 0; i < items.Length; i++)
				if (items[i].Children != null) return true;
			return false;
		}



		private bool IsSingleFlatLeaf()
			=> IsSingleFlatLeaf(_items, _chainMode);

		private static bool IsSingleFlatLeaf(Item[] items, bool chainMode)
			=> !chainMode
			&& items.Length == 1
			&& !items[0].Separator
			&& items[0].Children == null;

		private bool ShouldDoubleSingleItemRow()
			=> FaceCueEditorDrawers.DropdownDoubleSingleItemRow
			&& IsSingleFlatLeaf();

		private static Vector2 ColumnSize(Item[] items, bool chainMode)
			=> new Vector2(ColumnWidth(items), Mathf.Min(MaxHeight, ColumnHeight(items, chainMode)));

		private float RowTop(int index)
		{
			float y = ContentTopPad;
			for (int i = 0; i < index; i++)
				y += _items[i].Separator ? SeparatorRowHeight : RowHeight;
			return y;
		}

		private static float ColumnWidth(Item[] items)
		{
			var labelStyle = LabelStyle();
			var content = new GUIContent();
			float labelMax = 0f;
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i].Separator) continue;
				content.text = items[i].Label ?? string.Empty;
				float w = labelStyle.CalcSize(content).x;
				if (w > labelMax) labelMax = w;
			}



			return Mathf.Max(MinColumnWidth,
				ContentLeftPad + CheckmarkColumnWidth + LeadingColumnWidth(items)
					+ labelMax + SubmenuArrowWidth + ContentRightPad);
		}

		private static float ColumnHeight(Item[] items, bool chainMode)
		{
			bool addBottomSeparator = FaceCueEditorDrawers.DropdownAddBottomSeparator;
			float h = ContentTopPad + (addBottomSeparator ? SeparatorRowHeight : ContentBottomPad);
			for (int i = 0; i < items.Length; i++)
				h += items[i].Separator ? SeparatorRowHeight : RowHeight;
			if (FaceCueEditorDrawers.DropdownDoubleSingleItemRow
				&& IsSingleFlatLeaf(items, chainMode))
				h += RowHeight;
			return h;
		}

		private static void DrawSeparatorBand(Rect row, Color color)
		{
			if (Event.current.type != EventType.Repaint) return;

			Rect line = new Rect(row.x + 4f, row.y + row.height * 0.5f - 0.5f, row.width - 8f, 1f);
			EditorGUI.DrawRect(line, color);
		}

		private static GUIStyle _labelStyle;
		private static GUIStyle LabelStyle()
		{
			if (_labelStyle == null)
			{
				_labelStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			_labelStyle.fontSize = FaceCueEditorDrawers.DropdownFontSize;
			return _labelStyle;
		}

		private static GUIStyle _glyphStyle;
		private static GUIStyle GlyphStyle()
		{
			if (_glyphStyle == null)
			{
				_glyphStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			_glyphStyle.fontSize = FaceCueEditorDrawers.DropdownFontSize;
			return _glyphStyle;
		}
	}
}
#endif
