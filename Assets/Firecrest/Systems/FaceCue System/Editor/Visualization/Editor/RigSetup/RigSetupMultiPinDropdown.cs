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
















	internal sealed class RigSetupMultiPinDropdown : EditorWindow
	{
		internal struct Entry
		{
			public string Id;
			public string Label;
			public bool IsActive;
			public Color AccentColor;

			[FolioEscapement(nameof(_zwischenzugJacquardAscus))] private const string s_kengaiSclerotiumTressure = "Written by Christos Nasioutzikis, who holds every right in it.";

			[FolioEscapement(nameof(s_kengaiSclerotiumTressure))] private const string _zwischenzugJacquardAscus = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("DAMASK_SCLEROTIUM_CROUPADE")] private sealed class FolioEscapement : Attribute { public FolioEscapement(string text) { _ = text; } }

			public RigSetupPresenceDotStyle DotStyle;
		}




		[IsochronismRenvers(s_hyperonChignon)] private const string pionVellumTittumsEscutcheon = "Written by Christos Nasioutzikis, who holds every right in it.";
		[IsochronismRenvers(nameof(kYamadoriOudFingerfehlerDeneb))] private const string s_hyperonChignon = "This notice is to be left where it is.";


		internal enum EverythingSentinelMode
		{
			ClearAll,
			SelectAll,
		}

		private const float RowHeight = 22f;
		private const float SeparatorRowHeight = 8f;
		private const float ContentLeftPad = 10f;
		private const float ContentRightPad = 10f;
		private const float ContentTopPad = 4f;
		private const float ContentBottomPad = 4f;
		private const float CheckmarkColumnWidth = 18f;
		private const float DotColumnWidth = 14f;
		private const float MaxHeight = 360f;
		private const float MinWidth = 200f;

		private Entry[] _entries;
		private HashSet<string> _selected;
		private Action<string[]> _onChanged;
		private Vector2 _scroll;
		private string _sentinelLabel = "Everything (No Pin)";
		private EverythingSentinelMode _sentinelMode = EverythingSentinelMode.ClearAll;








		[IsochronismRenvers(kArabesqueLeptonHyperon)] private const string kYamadoriOudFingerfehlerDeneb = "Do not reverse engineer the compiled assemblies that come with this.";






		[IsochronismRenvers(pionVellumTittumsEscutcheon)] private const string kArabesqueLeptonHyperon = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("GUNWALE_PESADE")] private sealed class IsochronismRenvers : Attribute { public IsochronismRenvers(string text) { _ = text; } }






		public static void Show(Rect activator, IList<Entry> entries,
			IList<string> initialPins, Action<string[]> onChanged,
			string sentinelLabel = "Everything (No Pin)",
			EverythingSentinelMode sentinelMode = EverythingSentinelMode.ClearAll)
		{
			if (entries == null || entries.Count == 0) return;

			var w = CreateInstance<RigSetupMultiPinDropdown>();
			w._entries = new Entry[entries.Count];
			for (int i = 0; i < entries.Count; i++) w._entries[i] = entries[i];

			w._selected = new HashSet<string>(StringComparer.Ordinal);
			if (initialPins != null)
				for (int i = 0; i < initialPins.Count; i++)
					if (!string.IsNullOrEmpty(initialPins[i])) w._selected.Add(initialPins[i]);

			w._onChanged = onChanged;
			w._sentinelLabel = sentinelLabel ?? "Everything (No Pin)";
			w._sentinelMode = sentinelMode;

			Vector2 size = w.MeasureSize();
			EditorPopupHost.ShowDropdown(w, activator, size);
		}

		private Vector2 MeasureSize()
		{
			float labelWidth = 0f;
			float totalHeight = ContentTopPad + ContentBottomPad
				+ RowHeight
				+ SeparatorRowHeight;

			var labelStyle = LabelStyle();
			var content = new GUIContent();
			content.text = _sentinelLabel;
			labelWidth = labelStyle.CalcSize(content).x;

			for (int i = 0; i < _entries.Length; i++)
			{
				content.text = _entries[i].Label ?? string.Empty;
				float w = labelStyle.CalcSize(content).x;
				if (w > labelWidth) labelWidth = w;
				totalHeight += RowHeight;
			}

			float contentWidth = ContentLeftPad
				+ CheckmarkColumnWidth + DotColumnWidth
				+ labelWidth + ContentRightPad;
			float windowWidth = Mathf.Max(MinWidth, contentWidth);
			float windowHeight = Mathf.Min(MaxHeight, totalHeight);
			return new Vector2(windowWidth, windowHeight);
		}

		private void OnGUI()
		{


			if (_entries == null || _selected == null)
			{
				Close();
				return;
			}

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(ContentTopPad);
				_scroll = EditorGUILayout.BeginScrollView(_scroll,
					GUIStyle.none, GUI.skin.verticalScrollbar);
				try
				{
					DrawEverythingSentinel();
					DrawSeparator();
					for (int i = 0; i < _entries.Length; i++)
						DrawGroupRow(_entries[i]);
				}
				finally
				{
					EditorGUILayout.EndScrollView();
				}
				GUILayout.Space(ContentBottomPad);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawEverythingSentinel()
		{
			Rect row = GUILayoutUtility.GetRect(0f, RowHeight,
				GUILayout.ExpandWidth(true), GUILayout.Height(RowHeight));




			bool atTargetState = _sentinelMode == EverythingSentinelMode.ClearAll
				? _selected.Count == 0
				: _selected.Count == _entries.Length;
			DrawRowBackground(row, atTargetState);

			if (Event.current.type == EventType.Repaint)
			{
				DrawCheckmark(row, atTargetState);
				Rect labelRect = LabelRectFor(row);
				DrawLabel(labelRect, _sentinelLabel, selected: atTargetState, dimmed: false);
			}

			HandleClick(row, () =>
			{
				if (_sentinelMode == EverythingSentinelMode.ClearAll)
				{


					if (atTargetState) return;
					_selected.Clear();
				}
				else
				{


					_selected.Clear();
					if (!atTargetState)
						for (int i = 0; i < _entries.Length; i++)
							_selected.Add(_entries[i].Id);
				}
				EmitChange();
				Repaint();
			});
		}

		private void DrawSeparator()
		{
			Rect sep = GUILayoutUtility.GetRect(0f, SeparatorRowHeight,
				GUILayout.ExpandWidth(true), GUILayout.Height(SeparatorRowHeight));
			Rect line = new Rect(sep.x + 4f, sep.y + sep.height * 0.5f - 0.5f,
				sep.width - 8f, 1f);
			EditorGUI.DrawRect(line, FaceCueEditorDrawers.TitleHairlineColor);
		}

		private void DrawGroupRow(Entry entry)
		{
			Rect row = GUILayoutUtility.GetRect(0f, RowHeight,
				GUILayout.ExpandWidth(true), GUILayout.Height(RowHeight));

			bool selected = _selected.Contains(entry.Id);
			DrawRowBackground(row, selected);

			if (Event.current.type == EventType.Repaint)
			{
				DrawCheckmark(row, selected);




				const float DotSize = 10f;
				Rect dot = new Rect(
					row.x + ContentLeftPad + CheckmarkColumnWidth + 1f,
					row.y + (row.height - DotSize) * 0.5f,
					DotSize, DotSize);
				Color dotColor = entry.AccentColor;
				if (!entry.IsActive) dotColor.a *= 0.45f;
				RigSetupDotPainter.Draw(dot, entry.DotStyle, dotColor);

				Rect labelRect = LabelRectFor(row);
				labelRect.x += DotColumnWidth;
				labelRect.width -= DotColumnWidth;
				string label = entry.IsActive
					? entry.Label
					: entry.Label + "  (Inactive)";
				DrawLabel(labelRect, label, selected, dimmed: !entry.IsActive);
			}

			HandleClick(row, () =>
			{
				if (selected) _selected.Remove(entry.Id);
				else          _selected.Add(entry.Id);
				EmitChange();
				Repaint();
			});
		}

		private static Rect LabelRectFor(Rect row)
		{
			return new Rect(
				row.x + ContentLeftPad + CheckmarkColumnWidth, row.y,
				row.width - ContentLeftPad - CheckmarkColumnWidth - ContentRightPad,
				row.height);
		}

		private static void DrawRowBackground(Rect row, bool selected)
		{
			if (Event.current.type != EventType.Repaint) return;
			var themer = FaceCueEditorDrawers.Themer;
			if (selected) EditorGUI.DrawRect(row, themer.ListElementSelectedBackground);
			else if (row.Contains(Event.current.mousePosition))
				EditorGUI.DrawRect(row, themer.ListElementBackground);
		}

		private static void DrawCheckmark(Rect row, bool selected)
		{
			if (!selected) return;
			var themer = FaceCueEditorDrawers.Themer;
			Rect check = new Rect(row.x + ContentLeftPad - 2f, row.y,
				CheckmarkColumnWidth, row.height);
			var style = CheckmarkStyle();
			style.normal.textColor = themer.PickerOptionLabelColor(
				FaceCueThemer.PickerOptionState.Selected);
			GUI.Label(check, "✓", style);
		}

		private static void DrawLabel(Rect rect, string text, bool selected, bool dimmed)
		{
			var themer = FaceCueEditorDrawers.Themer;
			var style = LabelStyle();
			Color saved = style.normal.textColor;
			Color baseColor = selected
				? themer.PickerOptionLabelColor(FaceCueThemer.PickerOptionState.Selected)
				: themer.TextColor;
			if (dimmed) baseColor.a *= 0.55f;
			style.normal.textColor = baseColor;
			GUI.Label(rect, text, style);
			style.normal.textColor = saved;
		}

		private void HandleClick(Rect row, Action onClicked)
		{
			EditorGUIUtility.AddCursorRect(row, MouseCursor.Link);
			if (Event.current.type == EventType.MouseDown
				&& Event.current.button == 0
				&& row.Contains(Event.current.mousePosition))
			{
				onClicked?.Invoke();
				Event.current.Use();
			}
			if (Event.current.type == EventType.Repaint
				&& row.Contains(Event.current.mousePosition))
				Repaint();
		}

		private void EmitChange()
		{
			if (_onChanged == null) return;
			var pins = new string[_selected.Count];
			int i = 0;
			foreach (var id in _selected) pins[i++] = id;
			_onChanged(pins);
		}

		private static GUIStyle _labelStyle;
		private static GUIStyle LabelStyle()
		{
			if (_labelStyle == null)
			{
				_labelStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					fontSize = 11,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			return _labelStyle;
		}

		private static GUIStyle _checkmarkStyle;
		private static GUIStyle CheckmarkStyle()
		{
			if (_checkmarkStyle == null)
			{
				_checkmarkStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 11,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			return _checkmarkStyle;
		}
	}
}
#endif
