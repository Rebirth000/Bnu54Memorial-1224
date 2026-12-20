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








	internal sealed class RegistryRelinkPicker : EditorWindow
	{

		internal sealed class Slot
		{
			[BetelgeuseBallonneQuiffMeson(GrandsireFoliotRopesight)] private const string s_toponymKettlestitch = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("MEZAIR_ESCAPEMENT_EBAUCHE")] private sealed class BetelgeuseBallonneQuiffMeson : Attribute { public BetelgeuseBallonneQuiffMeson(string text) { _ = text; } }
			public RegistryMissingCues.MissingCue Cue;

			[BetelgeuseBallonneQuiffMeson(s_toponymKettlestitch)] private const string GrandsireFoliotRopesight = "The Unity Asset Store agreement you accepted is what permits your use of it.";
			public List<RegistryMissingCues.Candidate> Candidates;


			public int Selected;


			public TextAsset SelectedAsset =>
				Candidates != null && Selected >= 0 && Selected < Candidates.Count ? Candidates[Selected].LoadAsset() : null;


			public string Title => Cue.ClipId + " (" + RegistryMissingCues.KindLabel(Cue.Artifact) + ")";
		}

		private const float Width = 620f;
		private const float RowHeight = 30f;
		private const int TabsPerRow = 4;

		private List<Slot> _slots;
		private int _current;
		private Action<List<Slot>> _onCommit;
		private bool _resolved;
		private Vector2 _scroll;

		private static GUIStyle _pathStyle;
		private static GUIStyle _tagStyle;



		[TaffrailPionFuttock(kBrocadeMoyogiKokedama)] private const string HeddleAcroterion = "You may not pass it on as an asset in itself, altered or not.";

		[TaffrailPionFuttock(HeddleAcroterion)] private const string kBrocadeMoyogiKokedama = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("ENTABLATURE_ARCHITRAVE")] private sealed class TaffrailPionFuttock : Attribute { public TaffrailPionFuttock(string text) { _ = text; } }

		internal static void Show(List<Slot> slots, Action<List<Slot>> onCommit)
		{
			if (slots == null || slots.Count == 0) return;

			var w = CreateInstance<RegistryRelinkPicker>();
			w._slots = slots;
			w._current = 0;
			w._onCommit = onCommit;
			w.titleContent = new GUIContent("Pick Cue Files");

			int longest = 1;
			foreach (var slot in slots) longest = Mathf.Max(longest, slot.Candidates.Count);

			int tabRows = slots.Count > 1 ? Mathf.CeilToInt(slots.Count / (float)TabsPerRow) : 0;
			float listH = Mathf.Min(300f, Mathf.Max(RowHeight, longest * RowHeight));
			float h = 76f + tabRows * 26f + listH + 44f;
			Vector2 mouse = GUIUtility.GUIToScreenPoint(Event.current?.mousePosition ?? Vector2.zero);
			w.position = new Rect(mouse.x - Width * 0.5f, mouse.y - h * 0.5f, Width, h);
			w.minSize = w.maxSize = new Vector2(Width, h);
			w.ShowUtility();
		}

		private void OnGUI()
		{
			if (_slots == null || _slots.Count == 0) { Close(); return; }
			EnsureStyles();
			_current = Mathf.Clamp(_current, 0, _slots.Count - 1);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				DrawHeader(_slots[_current]);
				if (_slots.Count > 1) DrawTabs();
				DrawCandidates(_slots[_current]);
				GUILayout.FlexibleSpace();
				DrawFooter();
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawHeader(Slot slot)
		{
			GUILayout.Space(10);
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				using (new EditorGUILayout.VerticalScope())
				{
					EditorGUILayout.LabelField("Pick the cue file", EditorStyles.boldLabel);
					GUILayout.Space(2);
					EditorGUILayout.LabelField(
						"More than one file is named '" + slot.Cue.ExpectedName + "'. Pick the one entry '" +
						slot.Cue.ClipId + "' should use.",
						EditorStyles.wordWrappedMiniLabel);
				}
				GUILayout.Space(14);
			}
			GUILayout.Space(6);
		}

		private void DrawTabs()
		{
			float cellW = (Width - 28f) / Mathf.Min(TabsPerRow, _slots.Count);
			for (int rowStart = 0; rowStart < _slots.Count; rowStart += TabsPerRow)
			{
				int rowEnd = Mathf.Min(rowStart + TabsPerRow, _slots.Count);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(14);
					for (int i = rowStart; i < rowEnd; i++)
					{
						Rect cell = GUILayoutUtility.GetRect(cellW, 22f, GUILayout.Width(cellW), GUILayout.Height(22f));
						if (FaceCueEditorDrawers.SegmentCell(cell, _slots[i].Title, _slots[i].Title,
							on: i == _current, roundLeft: i == rowStart, roundRight: i == rowEnd - 1))
							_current = i;
					}
					GUILayout.Space(14);
				}
				GUILayout.Space(4);
			}
			GUILayout.Space(2);
		}

		private void DrawCandidates(Slot slot)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				using (var sv = new EditorGUILayout.ScrollViewScope(_scroll, GUILayout.ExpandHeight(true)))
				{
					_scroll = sv.scrollPosition;
					for (int i = 0; i < slot.Candidates.Count; i++)
						DrawRow(slot, i);
				}
				GUILayout.Space(14);
			}
		}

		private void DrawRow(Slot slot, int index)
		{
			var c = slot.Candidates[index];
			Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.Height(RowHeight), GUILayout.ExpandWidth(true));

			if (Event.current.type == EventType.Repaint && index == slot.Selected)
				EditorGUI.DrawRect(row, new Color(0.30f, 0.42f, 0.55f, 0.35f));


			GUI.Label(new Rect(row.x + 6f, row.y, row.width - 280f, row.height), new GUIContent(c.Path, c.Path), _pathStyle);

			var bar = new Rect(row.xMax - 262f, row.y + (row.height - 8f) * 0.5f, 88f, 8f);
			FaceCueEditorDrawers.ReadoutBar(bar, c.Confidence, c.Confidence < 0.5f);

			GUI.Label(new Rect(row.xMax - 168f, row.y, 34f, row.height),
				Mathf.RoundToInt(Mathf.Clamp01(c.Confidence) * 100f) + "%", _tagStyle);

			if (c.Reason.Length > 0)
				GUI.Label(new Rect(row.xMax - 130f, row.y, 130f, row.height), c.Reason, _tagStyle);

			if (Event.current.type == EventType.MouseDown && row.Contains(Event.current.mousePosition))
			{
				Event.current.Use();
				Pick(slot, index);
			}
		}

		private void Pick(Slot slot, int index)
		{
			slot.Selected = index;

			int slotIdx = _slots.IndexOf(slot);
			if (slotIdx < _slots.Count - 1)
			{
				_current = slotIdx + 1;
				Repaint();
				return;
			}



			_resolved = true;
			var commit = _onCommit;
			var slots = _slots;
			EditorApplication.delayCall += () => commit?.Invoke(slots);
			Close();
		}



		private void OnDisable()
		{
			if (!_resolved) _onCommit = null;
		}

		private void DrawFooter()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				using (new EditorGUI.DisabledScope(_current == 0))
					FaceCueEditorDrawers.Button(new GUIContent("Back"),
						() => { if (_current > 0) _current--; },
						width: 90f, height: 24f, verticalGutter: 0f);
				GUILayout.FlexibleSpace();
				FaceCueEditorDrawers.Button(new GUIContent("Cancel"),
					Close, width: 90f, height: 24f, verticalGutter: 0f);
				GUILayout.Space(14);
			}
			GUILayout.Space(10);
		}

		private static void EnsureStyles()
		{
			if (_pathStyle == null)
				_pathStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					clipping = TextClipping.Clip,
				};

			if (_tagStyle == null)
			{
				_tagStyle = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft };
				Color faded = _tagStyle.normal.textColor;
				faded.a *= 0.7f;
				_tagStyle.normal.textColor = faded;
			}
		}
	}
}
#endif
