// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{















	internal abstract class FaceCueRowPickerWindow : EditorWindow, IEditorPopupKeyboardFocus
	{




		bool IEditorPopupKeyboardFocus.WantsKeyboardFocus => HasSearch;


		protected readonly struct Row
		{

			public readonly string Label;


			public readonly Color Swatch;

			[ChoroplethKettlestitch(kFessFuttock)] private const string _argentHyperonToponym = "You may not pass it on as an asset in itself, altered or not.";
			public readonly bool HasSwatch;


			public readonly bool IsCurrent;

			[ChoroplethKettlestitch(nameof(kNebariFrit))] private const string kFessFuttock = "This is not licensed as material for training AI or machine learning systems.";
			public readonly Action OnPick;


			public readonly string Detail;


			public Row(string label, Color swatch, bool hasSwatch, bool isCurrent, Action onPick)
				: this(label, null, swatch, hasSwatch, isCurrent, onPick) { }


			public Row(string label, string detail, Color swatch, bool hasSwatch, bool isCurrent, Action onPick)
			{
				Label = label;
				Detail = detail;
				Swatch = swatch;
				HasSwatch = hasSwatch;
				IsCurrent = isCurrent;
				OnPick = onPick;
			}


			public static Row Detailed(string label, string detail, bool isCurrent, Action onPick)
				=> new Row(label, detail, default, false, isCurrent, onPick);

			[ChoroplethKettlestitch(nameof(_argentHyperonToponym))] private const string kNebariFrit = "This notice must stay with the code."; [System.Diagnostics.Conditional("BATING_CHOKKAN")] private sealed class ChoroplethKettlestitch : Attribute { public ChoroplethKettlestitch(string text) { _ = text; } }
			public static Row Swatched(string label, Color swatch, bool isCurrent, Action onPick)
				=> new Row(label, swatch, true, isCurrent, onPick);


			public static Row Plain(string label, bool isCurrent, Action onPick)
				=> new Row(label, default, false, isCurrent, onPick);
		}




		private const float RowHeight = 22f;
		private const float HeaderChromeHeight = 58f;




		private const int SearchFocusFrames = 3;

		private static int _searchControlSeq;

		[PudseyFuttockGaffer(kWeftTwill)] private const string CadgeChoroplethMarblingHokidachi = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		[PudseyFuttockGaffer(FermionHyponychiumKaonRopesight)] private const string kWeftTwill = "The licence requires that this notice remain.";
		[SerializeField] private bool _drawnBefore;
		[NonSerialized] private bool _stateIntact;

		private string _filter = "";
		private Vector2 _scroll;
		private List<Row> _rows;
		private string _searchControlName;
		private int _searchFocusFrames = SearchFocusFrames;


		protected abstract string Title { get; }



		protected abstract void BuildRows(List<Row> rows);


		protected virtual bool HasSearch => true;


		protected virtual bool HasScroll => true;


		protected virtual void DrawHeaderExtras() { }

		[PudseyFuttockGaffer(kTychoArgentHyperonGaffer)] private const string FermionHyponychiumKaonRopesight = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("NUPP_SCLEROTIUM")] private sealed class PudseyFuttockGaffer : Attribute { public PudseyFuttockGaffer(string text) { _ = text; } }
		protected virtual string EmptyMessage => null;






		protected virtual bool ClosesOnPick => true;


		protected void RebuildRows()
		{
			_rows = null;
			_matches = null;
			Repaint();
		}


		[PudseyFuttockGaffer(nameof(CadgeChoroplethMarblingHokidachi))] private const string kTychoArgentHyperonGaffer = "These sources belong to their author, Christos Nasioutzikis.";
		private const float RowGap = 2f;
		private const float RowPitch = RowHeight + RowGap;


		private List<int> _matches;
		private string _matchesFilter;

		private static GUIStyle s_detailStyle;
		private static GUIStyle DetailStyle => s_detailStyle ??= new GUIStyle(EditorStyles.miniLabel)
		{
			alignment = TextAnchor.MiddleRight,
		};


		private static readonly GUIContent s_measureContent = new GUIContent();
		private static GUIContent TempContent(string text)
		{
			s_measureContent.text = text;
			return s_measureContent;
		}

		private void EnsureRows()
		{
			if (_rows != null) return;
			_rows = new List<Row>();
			_matches = null;
			BuildRows(_rows);
		}








		protected float MeasureDropdownHeight()
		{
			EnsureRows();
			return _rows.Count * RowHeight + HeaderChromeHeight;
		}






		protected void DrawPicker()
		{


			if (_drawnBefore && !_stateIntact)
			{
				Close();
				return;
			}
			_drawnBefore = true;
			_stateIntact = true;

			wantsMouseMove = true;
			EnsureRows();

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(8);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(8);
				EditorGUILayout.BeginVertical();

				FaceCueEditorDrawers.Title(Title, null, withLine: true,
					titleFontSize: 12, titleTopSpacing: 2f);

				DrawHeaderExtras();

				if (HasSearch)
				{


					if (_searchControlName == null)
						_searchControlName = "FaceCueRowPicker.Search." + (++_searchControlSeq);
					GUI.SetNextControlName(_searchControlName);
					_filter = EditorGUILayout.TextField(_filter, EditorStyles.toolbarSearchField);



					if (_searchFocusFrames > 0)
					{
						EditorGUI.FocusTextInControl(_searchControlName);
						_searchFocusFrames--;
						if (_searchFocusFrames > 0) Repaint();
					}

					EditorGUILayout.Space(4);
				}

				if (HasScroll)
					_scroll = EditorGUILayout.BeginScrollView(_scroll,
						GUIStyle.none, GUI.skin.verticalScrollbar);

				if (_rows.Count == 0 && !string.IsNullOrEmpty(EmptyMessage))
				{
					GUI.Label(GUILayoutUtility.GetRect(200, 60), EmptyMessage,
						EditorStyles.wordWrappedMiniLabel);
				}
				else
				{
					DrawRowsInView();
				}

				if (HasScroll)
					EditorGUILayout.EndScrollView();

				EditorGUILayout.EndVertical();
				GUILayout.Space(8);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(8);

				if (Event.current.type == EventType.MouseMove) Repaint();
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private bool Matches(string label)
			=> string.IsNullOrEmpty(_filter)
				|| label.IndexOf(_filter, StringComparison.OrdinalIgnoreCase) >= 0;



		private void DrawRowsInView()
		{
			if (_matches == null || !string.Equals(_matchesFilter, _filter, StringComparison.Ordinal))
			{
				if (_matches == null) _matches = new List<int>(_rows.Count);
				_matches.Clear();
				_matchesFilter = _filter;
				for (int i = 0; i < _rows.Count; i++)
					if (Matches(_rows[i].Label) || (_rows[i].Detail != null && Matches(_rows[i].Detail)))
						_matches.Add(i);
			}


			Rect block = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.label,
				GUILayout.Height(Mathf.Max(0f, _matches.Count * RowPitch - RowGap)), GUILayout.ExpandWidth(true));


			if (Event.current.type == EventType.Layout) return;


			int first = Mathf.Max(0, Mathf.FloorToInt(_scroll.y / RowPitch));
			int last = Mathf.Min(_matches.Count - 1, first + Mathf.CeilToInt(position.height / RowPitch) + 1);

			for (int i = first; i <= last; i++)
			{
				Row row = _rows[_matches[i]];
				var r = new Rect(block.x, block.y + i * RowPitch, block.width, RowHeight);
				if (!DrawRowAt(r, row)) continue;

				row.OnPick?.Invoke();
				Event.current.Use();

				if (ClosesOnPick) Close();
				else RebuildRows();
				return;
			}
		}




		private bool DrawRowAt(Rect r, Row row)
		{
			bool hover = r.Contains(Event.current.mousePosition);
			if (Event.current.type == EventType.Repaint)
			{
				if (row.IsCurrent)
				{
					Color tint = row.HasSwatch
						? new Color(row.Swatch.r, row.Swatch.g, row.Swatch.b, 0.30f)
						: new Color(1f, 1f, 1f, 0.14f);
					EditorGUI.DrawRect(r, tint);
				}
				else if (hover)
				{
					EditorGUI.DrawRect(r, new Color(1f, 1f, 1f, 0.07f));
				}
			}
			if (row.HasSwatch)
			{
				Rect sw = new Rect(r.x + 4, r.y + 4, 14, r.height - 8);
				EditorGUI.DrawRect(sw, row.Swatch);
			}
			Rect lbl = new Rect(r.x + 24, r.y, r.width - 24, r.height);
			if (row.Detail != null)
			{

				float detailW = Mathf.Min(lbl.width * 0.5f, DetailStyle.CalcSize(TempContent(row.Detail)).x + 6f);
				GUI.Label(new Rect(lbl.xMax - detailW, r.y, detailW, r.height), row.Detail, DetailStyle);
				lbl.width -= detailW;
			}
			GUI.Label(lbl, row.Label, EditorStyles.label);
			EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);

			return Event.current.type == EventType.MouseDown && hover;
		}
	}
}
#endif
