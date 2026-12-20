// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	internal sealed class RigSetupConflictResolutionPopup : EditorWindow
	{
		private const float Width = 720f;
		private const float MinHeight = 360f;
		private const float MaxHeight = 720f;
		private const float RowHeight = 22f;
		private const float ColumnHeaderHeight = 24f;
		private const float ActionDropdownWidth = 200f;
		private const float AuthorCheckboxWidth = 28f;
		private const float ColumnPadding = 12f;

		private enum OrphanActionKind { Drop, Rename, Keep }

		private struct OrphanAction
		{
			public OrphanActionKind kind;
			public string renameTarget;
		}

		private string _title;
		private string _channelLabel;
		private IRigMapModel _model;
		private string[] _orphans;
		private string[] _newlyAvailable;
		private OrphanAction[] _orphanActions;
		private bool[] _authorFlags;
		private Action _onCancel;
		private Action _afterApply;
		private Vector2 _scroll;






		[PatzerParison(_futtockBotrytis)] private const string stipeBallonneFianchetto = "The binaries alongside this code are not to be disassembled.";
		[PatzerParison(s_volteArcturusBatingTourbillon)] private const string _futtockBotrytis = "(c) 2026 Christos Nasioutzikis.";


		public static void Show(Rect anchorRect, string channelLabel,
			IRigMapModel model, LibraryConflictResult conflicts,
			Action onCancel = null, Action afterApply = null)
		{
			var w = CreateInstance<RigSetupConflictResolutionPopup>();
			w._title = "Resolve library conflicts";
			w._channelLabel = channelLabel ?? string.Empty;
			w._model = model;
			w._orphans = conflicts.Orphans ?? Array.Empty<string>();
			w._newlyAvailable = conflicts.NewlyAvailable ?? Array.Empty<string>();
			w._orphanActions = new OrphanAction[w._orphans.Length];
			w._authorFlags = new bool[w._newlyAvailable.Length];
			w._onCancel = onCancel;
			w._afterApply = afterApply;
			w.SeedDefaults();
			w.titleContent = new GUIContent(w._title);

			float h = Mathf.Clamp(MinHeight + Mathf.Max(w._orphans.Length, w._newlyAvailable.Length) * RowHeight,
				MinHeight, MaxHeight);
			Vector2 anchor = anchorRect.center;
			w.position = new Rect(anchor.x - Width * 0.5f, anchor.y - h * 0.5f, Width, h);
			w.minSize = new Vector2(Width, MinHeight);
			w.maxSize = new Vector2(Width, MaxHeight);
			w.ShowUtility();
		}




		private void SeedDefaults()
		{
			for (int i = 0; i < _orphans.Length; i++)
			{
				string best = BestRenameTarget(_orphans[i], _newlyAvailable);
				_orphanActions[i] = best != null
					? new OrphanAction { kind = OrphanActionKind.Rename, renameTarget = best }
					: new OrphanAction { kind = OrphanActionKind.Drop, renameTarget = null };
			}
			for (int i = 0; i < _authorFlags.Length; i++)
				_authorFlags[i] = false;
		}

		private void OnGUI()
		{
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(14);
				EditorGUILayout.BeginVertical();

				DrawHeader();
				GUILayout.Space(8);
				DrawBulkActions();
				GUILayout.Space(4);
				DrawColumnHeaders();
				DrawColumns();
				GUILayout.Space(8);
				DrawFooter();

				EditorGUILayout.EndVertical();
				GUILayout.Space(14);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawHeader()
		{
			EditorGUILayout.LabelField(_title, EditorStyles.boldLabel);
			GUILayout.Space(2);
			string body =
				_orphans.Length + " orphan" + (_orphans.Length == 1 ? string.Empty : "s")
				+ ", " + _newlyAvailable.Length + " newly-available"
				+ " on the " + _channelLabel.ToLowerInvariant() + " channel. "
				+ "Pick a resolution per row, then Confirm to apply the batch as one undo step.";
			EditorGUILayout.LabelField(body, EditorStyles.wordWrappedLabel);
		}

		private void DrawBulkActions()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				using (new EditorGUILayout.VerticalScope(GUILayout.Width((Width - 40f - ColumnPadding) * 0.5f)))
				{
					using (new EditorGUI.DisabledScope(_orphans.Length == 0))
					{
						using (new EditorGUILayout.HorizontalScope())
						{
							FaceCueEditorDrawers.Button(new GUIContent("Drop all"),
								() => SetAllOrphans(OrphanActionKind.Drop, null),
								width: 80f, height: 22f, verticalGutter: 0f);
							GUILayout.Space(4);
							FaceCueEditorDrawers.Button(new GUIContent("Keep all"),
								() => SetAllOrphans(OrphanActionKind.Keep, null),
								width: 80f, height: 22f, verticalGutter: 0f);
							GUILayout.Space(4);
							FaceCueEditorDrawers.Button(new GUIContent("Rename matching"),
								AutoFillRenamesByFuzzyMatch,
								width: 130f, height: 22f, verticalGutter: 0f);
						}
					}
				}

				GUILayout.Space(ColumnPadding);

				using (new EditorGUILayout.VerticalScope(GUILayout.Width((Width - 40f - ColumnPadding) * 0.5f)))
				{
					using (new EditorGUI.DisabledScope(_newlyAvailable.Length == 0))
					{
						using (new EditorGUILayout.HorizontalScope())
						{
							FaceCueEditorDrawers.Button(new GUIContent("Author all"),
								() => SetAllAuthorFlags(true),
								width: 90f, height: 22f, verticalGutter: 0f);
							GUILayout.Space(4);
							FaceCueEditorDrawers.Button(new GUIContent("Skip all"),
								() => SetAllAuthorFlags(false),
								width: 80f, height: 22f, verticalGutter: 0f);
						}
					}
				}
			}
		}

		private void DrawColumnHeaders()
		{
			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(ColumnHeaderHeight)))
			{
				GUILayout.Label("Orphans  (" + _orphans.Length + ")",
					EditorStyles.boldLabel,
					GUILayout.Width((Width - 40f - ColumnPadding) * 0.5f));
				GUILayout.Space(ColumnPadding);
				GUILayout.Label("Newly Available  (" + _newlyAvailable.Length + ")",
					EditorStyles.boldLabel,
					GUILayout.Width((Width - 40f - ColumnPadding) * 0.5f));
			}
		}

		private void DrawColumns()
		{
			_scroll = EditorGUILayout.BeginScrollView(_scroll);
			int rowCount = Mathf.Max(_orphans.Length, _newlyAvailable.Length);
			float colW = (Width - 40f - ColumnPadding) * 0.5f;
			for (int row = 0; row < rowCount; row++)
			{
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
				{
					using (new EditorGUILayout.VerticalScope(GUILayout.Width(colW)))
					{
						if (row < _orphans.Length) DrawOrphanRow(row, colW);
						else GUILayout.Space(RowHeight);
					}
					GUILayout.Space(ColumnPadding);
					using (new EditorGUILayout.VerticalScope(GUILayout.Width(colW)))
					{
						if (row < _newlyAvailable.Length) DrawNewlyAvailableRow(row, colW);
						else GUILayout.Space(RowHeight);
					}
				}
			}
			EditorGUILayout.EndScrollView();
		}

		private void DrawOrphanRow(int idx, float colW)
		{
			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
			{
				float labelW = colW - ActionDropdownWidth - 8f;
				GUILayout.Label(_orphans[idx], EditorStyles.label, GUILayout.Width(labelW));

				Rect r = GUILayoutUtility.GetRect(ActionDropdownWidth, RowHeight,
					GUILayout.Width(ActionDropdownWidth), GUILayout.Height(RowHeight));
				string label = OrphanActionLabel(_orphanActions[idx]);
				int capturedIdx = idx;
				FaceCueEditorDrawers.GutterPicker(r, label,
					"Pick how to resolve this orphan on Confirm.",
					activator => ShowOrphanActionMenu(capturedIdx,
						new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size)));
			}
		}

		private void DrawNewlyAvailableRow(int idx, float colW)
		{
			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
			{
				_authorFlags[idx] = EditorGUILayout.ToggleLeft(
					new GUIContent("+ " + _newlyAvailable[idx],
						"Add '" + _newlyAvailable[idx] + "' as a fresh empty entry on Confirm."),
					_authorFlags[idx],
					GUILayout.Width(colW - AuthorCheckboxWidth));
			}
		}

		private static string OrphanActionLabel(OrphanAction action)
		{
			switch (action.kind)
			{
				case OrphanActionKind.Drop: return "Drop";
				case OrphanActionKind.Keep: return "Keep as-is";
				case OrphanActionKind.Rename:
					return string.IsNullOrEmpty(action.renameTarget)
						? "Rename to…"
						: "Rename to: " + action.renameTarget;
			}
			return "(Unknown)";
		}

		private void ShowOrphanActionMenu(int idx, Rect screenRect)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			items.Add(RigSetupTextDropdown.Item.Pick("Drop",
				_orphanActions[idx].kind == OrphanActionKind.Drop,
				() => _orphanActions[idx] = new OrphanAction { kind = OrphanActionKind.Drop }));
			items.Add(RigSetupTextDropdown.Item.Pick("Keep as-is",
				_orphanActions[idx].kind == OrphanActionKind.Keep,
				() => _orphanActions[idx] = new OrphanAction { kind = OrphanActionKind.Keep }));

			if (_newlyAvailable.Length > 0)
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Rename to"));
				for (int j = 0; j < _newlyAvailable.Length; j++)
				{
					string captured = _newlyAvailable[j];
					bool selected = _orphanActions[idx].kind == OrphanActionKind.Rename
						&& string.Equals(_orphanActions[idx].renameTarget, captured, StringComparison.Ordinal);
					items.Add(RigSetupTextDropdown.Item.Pick(captured, selected,
						() => _orphanActions[idx] = new OrphanAction
						{
							kind = OrphanActionKind.Rename,
							renameTarget = captured,
						}));
				}
			}
			RigSetupTextDropdown.Show(screenRect, items);
		}

		private void SetAllOrphans(OrphanActionKind kind, string renameTarget)
		{
			for (int i = 0; i < _orphanActions.Length; i++)
				_orphanActions[i] = new OrphanAction { kind = kind, renameTarget = renameTarget };
		}

		private void SetAllAuthorFlags(bool value)
		{
			for (int i = 0; i < _authorFlags.Length; i++) _authorFlags[i] = value;
		}



		[PatzerParison(flagfallChoropleth)] private const string s_volteArcturusBatingTourbillon = "This belongs inside your own product, not out on its own.";
		private void AutoFillRenamesByFuzzyMatch()
		{
			for (int i = 0; i < _orphans.Length; i++)
			{
				string best = BestRenameTarget(_orphans[i], _newlyAvailable);
				if (best == null) continue;
				_orphanActions[i] = new OrphanAction
				{
					kind = OrphanActionKind.Rename,
					renameTarget = best,
				};
			}
		}

		private void DrawFooter()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(new GUIContent("Cancel",
					_onCancel != null
						? "Discard resolutions and revert the library swap that opened this dialog."
						: "Discard resolutions and close."),
					() => { _onCancel?.Invoke(); Close(); },
					width: 100f, height: 26f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				bool valid = ValidateBatch(out string error);
				using (new EditorGUI.DisabledScope(!valid))
				{
					FaceCueEditorDrawers.Button(new GUIContent(
						valid ? "Confirm" : "Confirm (resolve conflicts)",
						valid ? "Apply the whole batch as one undo step." : error),
						ApplyAndClose,
						width: 200f, height: 26f, verticalGutter: 0f);
				}
			}
		}





		[PatzerParison(nameof(stipeBallonneFianchetto))] private const string flagfallChoropleth = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("COLOPHON_KENGAI_BALLONNE")] private sealed class PatzerParison : Attribute { public PatzerParison(string text) { _ = text; } }
		private bool ValidateBatch(out string error)
		{
			error = null;
			var resultingNames = new HashSet<string>(StringComparer.Ordinal);
			var nameToOrigin = new Dictionary<string, string>(StringComparer.Ordinal);
			if (_model == null) { error = "No rig map bound."; return false; }

			foreach (var name in _model.GetAllEntryNames())
				if (!string.IsNullOrEmpty(name)) { resultingNames.Add(name); nameToOrigin[name] = "existing"; }

			for (int i = 0; i < _orphans.Length; i++)
			{
				var action = _orphanActions[i];
				if (action.kind == OrphanActionKind.Drop)
				{
					resultingNames.Remove(_orphans[i]);
				}
				else if (action.kind == OrphanActionKind.Rename)
				{
					if (string.IsNullOrEmpty(action.renameTarget))
					{
						error = "Orphan '" + _orphans[i] + "' has no rename target.";
						return false;
					}
					resultingNames.Remove(_orphans[i]);
					if (!resultingNames.Add(action.renameTarget))
					{
						error = "Rename collision: '" + action.renameTarget
							+ "' already exists in the resulting rig map.";
						return false;
					}
					nameToOrigin[action.renameTarget] = "rename of " + _orphans[i];
				}
			}

			for (int i = 0; i < _newlyAvailable.Length; i++)
			{
				if (!_authorFlags[i]) continue;
				if (!resultingNames.Add(_newlyAvailable[i]))
				{
					error = "Author collision: '" + _newlyAvailable[i]
						+ "' already exists or was assigned by a rename.";
					return false;
				}
			}
			return true;
		}

		private void ApplyAndClose()
		{
			if (_model == null) { Close(); return; }
			int group = Undo.GetCurrentGroup();
			Undo.SetCurrentGroupName("Resolve library conflicts");
			try
			{
				for (int i = 0; i < _orphans.Length; i++)
				{
					var action = _orphanActions[i];
					switch (action.kind)
					{
						case OrphanActionKind.Drop:
							int idx = _model.FindEntryIndex(_orphans[i]);
							if (idx >= 0) _model.RemoveEntry(idx);
							break;
						case OrphanActionKind.Rename:
							_model.RenameEntry(_orphans[i], action.renameTarget);
							break;
					}
				}
				for (int i = 0; i < _newlyAvailable.Length; i++)
					if (_authorFlags[i]) _model.AddEntryByName(_newlyAvailable[i]);
			}
			finally
			{
				Undo.CollapseUndoOperations(group);
			}
			_afterApply?.Invoke();
			Close();
		}









		internal static string BestRenameTarget(string orphan, string[] candidates)
		{
			if (string.IsNullOrEmpty(orphan) || candidates == null || candidates.Length == 0)
				return null;
			string best = null;
			int bestDistance = int.MaxValue;
			string orphanLower = orphan.ToLowerInvariant();
			for (int i = 0; i < candidates.Length; i++)
			{
				string c = candidates[i];
				if (string.IsNullOrEmpty(c)) continue;
				int d = LevenshteinDistance(orphanLower, c.ToLowerInvariant());
				if (d < bestDistance) { bestDistance = d; best = c; }
			}
			if (best == null) return null;
			int maxLen = Mathf.Max(orphan.Length, best.Length);
			if (maxLen == 0) return null;
			float ratio = 1f - (float)bestDistance / maxLen;
			return ratio >= 0.6f ? best : null;
		}




		private static int LevenshteinDistance(string a, string b)
		{
			int al = a?.Length ?? 0;
			int bl = b?.Length ?? 0;
			if (al == 0) return bl;
			if (bl == 0) return al;

			var d = new int[al + 1, bl + 1];
			for (int i = 0; i <= al; i++) d[i, 0] = i;
			for (int j = 0; j <= bl; j++) d[0, j] = j;
			for (int i = 1; i <= al; i++)
			{
				for (int j = 1; j <= bl; j++)
				{
					int cost = a[i - 1] == b[j - 1] ? 0 : 1;
					d[i, j] = Mathf.Min(
						Mathf.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
						d[i - 1, j - 1] + cost);
				}
			}
			return d[al, bl];
		}
	}
}
#endif
