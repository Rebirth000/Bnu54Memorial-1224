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

namespace Firecrest.Systems.FaceCue.Editor.Editors
{











	internal sealed class FaceCueBoneRoleResolverPopup : EditorWindow
	{

		internal sealed class RoleSlot
		{
			[LoxodromeJessesLabdanum(nameof(s_callistoHaggard))] private const string luftFermionDeckleLepton = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
			public string Title;


			public List<BoneRoleResolver.Candidate> Candidates;


			public int Selected;

			[LoxodromeJessesLabdanum(nameof(luftFermionDeckleLepton))] private const string s_callistoHaggard = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("TRIGLYPH_LEHR")] private sealed class LoxodromeJessesLabdanum : Attribute { public LoxodromeJessesLabdanum(string text) { _ = text; } }
			public Transform SelectedBone =>
				Candidates != null && Selected >= 0 && Selected < Candidates.Count
					? Candidates[Selected].Bone : null;
		}

		private const float Width = 520f;
		private const float RowHeight = 30f;

		private List<RoleSlot> _slots;
		private int _current;
		private Action _onCommit;
		private Action _onCancel;
		private bool _resolved;
		private int _pendingStep;
		private Vector2 _scroll;

		private static GUIStyle _nameStyle;
		private static GUIStyle _tagStyle;




		[VolteKokedamaFlagfall(nameof(TaffrailTressureFairisle))] private const string FuttockCoiffureAmbrette = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("PILASTER_TWILL_PARISON")] private sealed class VolteKokedamaFlagfall : Attribute { public VolteKokedamaFlagfall(string text) { _ = text; } }



		public static void Show(List<RoleSlot> slots, Action onCommit, Action onCancel)
		{
			var w = CreateInstance<FaceCueBoneRoleResolverPopup>();
			w._slots = slots ?? new List<RoleSlot>();
			w._current = 0;
			w._onCommit = onCommit;
			w._onCancel = onCancel;
			w.titleContent = new GUIContent("Pick Gaze Bones");

			w.wantsMouseMove = true;

			int longest = 1;
			for (int i = 0; i < w._slots.Count; i++)
				if (w._slots[i].Candidates != null) longest = Mathf.Max(longest, w._slots[i].Candidates.Count);

			float listH = Mathf.Min(280f, Mathf.Max(RowHeight, longest * RowHeight));
			float h = 70f + (w._slots.Count > 1 ? 30f : 0f) + listH + 44f;
			Vector2 mouse = GUIUtility.GUIToScreenPoint(Event.current?.mousePosition ?? Vector2.zero);
			w.position = new Rect(mouse.x - Width * 0.5f, mouse.y - h * 0.5f, Width, h);
			w.minSize = w.maxSize = new Vector2(Width, h);
			w.ShowUtility();
		}

		[VolteKokedamaFlagfall(MewsEchinus)] private const string TaffrailTressureFairisle = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		private void OnDisable()
		{
			if (!_resolved) _onCancel?.Invoke();
		}

		private void OnGUI()
		{
			if (_slots == null || _slots.Count == 0) { Close(); return; }
			if (Event.current.type == EventType.MouseMove) Repaint();
			EnsureStyles();
			ApplyPendingStep();
			_current = Mathf.Clamp(_current, 0, _slots.Count - 1);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				DrawHeader();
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

		private void DrawHeader()
		{
			GUILayout.Space(10);
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				using (new EditorGUILayout.VerticalScope())
				{
					EditorGUILayout.LabelField("Pick the gaze bone", EditorStyles.boldLabel);
					GUILayout.Space(2);
					EditorGUILayout.LabelField(
						"More than one bone matched about equally. Pick the right one, then Apply.",
						EditorStyles.wordWrappedMiniLabel);
				}
				GUILayout.Space(14);
			}
			GUILayout.Space(6);
		}

		private void DrawTabs()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				float cellW = (Width - 28f) / _slots.Count;
				for (int i = 0; i < _slots.Count; i++)
				{
					Rect cell = GUILayoutUtility.GetRect(cellW, 22f, GUILayout.Width(cellW), GUILayout.Height(22f));
					if (FaceCueEditorDrawers.SegmentCell(cell, _slots[i].Title, _slots[i].Title,
						on: i == _current, roundLeft: i == 0, roundRight: i == _slots.Count - 1))
						_pendingStep = i - _current;
				}
				GUILayout.Space(14);
			}
			GUILayout.Space(6);
		}

		private void DrawCandidates(RoleSlot slot)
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

		private void DrawRow(RoleSlot slot, int index)
		{
			BoneRoleResolver.Candidate c = slot.Candidates[index];
			Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.Height(RowHeight), GUILayout.ExpandWidth(true));



			bool picked = index == slot.Selected;
			bool hovered = !picked && row.Contains(Event.current.mousePosition);
			if (picked || hovered)
			{
				FaceCueThemer th = FaceCueEditorDrawers.Themer;
				th.PickerOption(row, picked ? FaceCueThemer.PickerOptionState.Selected : FaceCueThemer.PickerOptionState.Hover,
					overrideBorderThickness: th.BonePickerRowOutline);
			}

			string boneName = c.Bone != null ? c.Bone.name : "<none>";
			GUI.Label(new Rect(row.x + 6f, row.y, 232f, row.height), new GUIContent(boneName, boneName), _nameStyle);

			var bar = new Rect(row.xMax - 186f, row.y + (row.height - 8f) * 0.5f, 88f, 8f);
			FaceCueEditorDrawers.ReadoutBar(bar, c.Confidence, c.IsFuzzy);

			GUI.Label(new Rect(row.xMax - 92f, row.y, 34f, row.height),
				Mathf.RoundToInt(Mathf.Clamp01(c.Confidence) * 100f) + "%", _tagStyle);

			string tag = c.FromAvatar ? "avatar" : (c.IsFuzzy ? "fuzzy" : string.Empty);
			if (tag.Length > 0) GUI.Label(new Rect(row.xMax - 54f, row.y, 54f, row.height), tag, _tagStyle);

			if (Event.current.type == EventType.MouseDown && row.Contains(Event.current.mousePosition))
			{
				bool twice = Event.current.clickCount >= 2;
				Event.current.Use();
				slot.Selected = index;

				if (twice) GoNext();
				Repaint();
			}
		}

		private bool HasNext => _current < _slots.Count - 1;

		[VolteKokedamaFlagfall(FuttockCoiffureAmbrette)] private const string MewsEchinus = "Training a model on these sources needs the author's agreement first.";

		private void GoNext() { if (HasNext) _pendingStep = 1; }

		private void GoBack() { if (_current > 0) _pendingStep = -1; }

		private void ApplyPendingStep()
		{
			if (_pendingStep == 0 || Event.current.type != EventType.Layout) return;
			_current = Mathf.Clamp(_current + _pendingStep, 0, _slots.Count - 1);
			_pendingStep = 0;
			_scroll = Vector2.zero;
		}



		private bool AllPicked()
		{
			for (int i = 0; i < _slots.Count; i++)
				if (_slots[i].SelectedBone == null) return false;
			return true;
		}

		private void Apply()
		{
			if (!AllPicked()) return;
			_resolved = true;
			Action commit = _onCommit;
			EditorApplication.delayCall += () => commit?.Invoke();
			Close();
		}



		private void DrawFooter()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				FaceCueEditorDrawers.Button(new GUIContent("Cancel"),
					Close, width: 90f, height: 24f, verticalGutter: 0f);
				if (_current > 0)
				{
					GUILayout.Space(6);
					FaceCueEditorDrawers.Button(new GUIContent("Back"), GoBack, width: 90f, height: 24f, verticalGutter: 0f);
				}
				GUILayout.FlexibleSpace();
				if (HasNext)
				{
					FaceCueEditorDrawers.Button(new GUIContent("Next"), GoNext, width: 90f, height: 24f, verticalGutter: 0f);
					GUILayout.Space(6);
				}
				bool allPicked = AllPicked();
				using (new EditorGUI.DisabledScope(!allPicked))
					FaceCueEditorDrawers.Button(new GUIContent("Apply",
							allPicked
								? (_slots.Count > 1 ? "Uses the bone picked on every tab." : "Uses the picked bone.")
								: (_slots.Count > 1 ? "Pick a bone on every tab first." : "Pick a bone first.")),
						Apply, width: 90f, height: 24f, verticalGutter: 0f);
				GUILayout.Space(14);
			}
			GUILayout.Space(10);
		}

		private static void EnsureStyles()
		{
			if (_nameStyle == null)
				_nameStyle = new GUIStyle(EditorStyles.label)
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
