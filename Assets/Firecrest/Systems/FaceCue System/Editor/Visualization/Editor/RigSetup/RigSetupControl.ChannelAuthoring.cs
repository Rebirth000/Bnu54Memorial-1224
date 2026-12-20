// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{












		internal static readonly Color SharedRendererGroupAccent =
			new Color(0.85f, 0.55f, 0.20f, 1f);







		internal List<SkinnedMeshRenderer> AllSmrsForBrain()
		{
			var result = new List<SkinnedMeshRenderer>();
			if (_brain == null) return result;
			var root = _brain.CharacterRoot;
			if (root == null) return result;
			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			for (int i = 0; i < smrs.Length; i++)
				if (smrs[i] != null) result.Add(smrs[i]);
			return result;
		}







		internal List<string> ListSmrsMatchingPattern(string pattern)
		{
			var result = new List<string>();
			if (string.IsNullOrEmpty(pattern)) return result;
			Regex rx;
			try { rx = new Regex(pattern, RegexOptions.IgnoreCase); }
			catch { return result; }

			var smrs = AllSmrsForBrain();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			for (int i = 0; i < smrs.Count; i++)
			{
				if (smrs[i] == null) continue;
				string n = smrs[i].name;
				if (string.IsNullOrEmpty(n)) continue;
				if (!rx.IsMatch(n)) continue;
				if (seen.Add(n)) result.Add(n);
			}
			return result;
		}

		internal List<string> ListDetectedUncoveredSmrs(IRigMapModel model)
		{
			var smrs = AllSmrsForBrain();
			var groups = model?.GetRendererGroups();
			var compiled = new List<Regex>();
			if (groups != null)
			{
				for (int g = 0; g < groups.Length; g++)
				{
					if (string.IsNullOrEmpty(groups[g].pattern)) continue;
					try { compiled.Add(new Regex(groups[g].pattern, RegexOptions.IgnoreCase)); }
					catch {  }
				}
			}

			var result = new List<string>();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			for (int i = 0; i < smrs.Count; i++)
			{
				string name = smrs[i].name;
				if (string.IsNullOrEmpty(name)) continue;
				if (!seen.Add(name)) continue;

				bool covered = false;
				for (int r = 0; r < compiled.Count; r++)
				{
					if (compiled[r].IsMatch(name)) { covered = true; break; }
				}
				if (!covered) result.Add(name);
			}
			return result;
		}







		internal int FindGroupIndexById(IRigMapModel model, string id)
			=> model?.FindRendererGroupIndex(id) ?? -1;

		internal void RenameRendererGroup(IRigMapModel model, int idx, string newId)
		{
			if (model == null) return;
			var groups = model.GetRendererGroups();
			if (idx < 0 || idx >= groups.Length) return;

			string oldId = groups[idx].id ?? string.Empty;
			model.RenameRendererGroup(idx, newId);



			var refreshed = model.GetRendererGroups();
			if (idx < 0 || idx >= refreshed.Length) return;
			string finalId = refreshed[idx].id ?? string.Empty;

			if (string.Equals(_groupEditorSelectedId, oldId, StringComparison.Ordinal))
				_groupEditorSelectedId = finalId;
		}

		internal void RemoveRendererGroup(IRigMapModel model, int idx)
		{
			if (model == null) return;
			var groups = model.GetRendererGroups();
			if (idx < 0 || idx >= groups.Length) return;

			string removedId = groups[idx].id ?? string.Empty;
			int pinReferences = model.CountPinReferences(removedId);
			if (pinReferences > 0)
			{
				FaceCueEditorDrawers.ShowConfirmDialog(
					"Remove Renderer Group",
					"Group '" + removedId + "' is referenced by " + pinReferences
						+ " component pin" + (pinReferences == 1 ? "" : "s")
						+ ". Removing it will strip those pins. Continue?",
					"Remove", "Cancel",
					() => RemoveRendererGroupConfirmed(model, idx, removedId),
					destructive: true);
				return;
			}

			RemoveRendererGroupConfirmed(model, idx, removedId);
		}

		private void RemoveRendererGroupConfirmed(IRigMapModel model, int idx, string removedId)
		{
			if (model == null) return;
			model.RemoveRendererGroup(idx);

			var refreshed = model.GetRendererGroups();
			if (string.Equals(_groupEditorSelectedId, removedId, StringComparison.Ordinal))
				_groupEditorSelectedId = refreshed.Length > 0 ? refreshed[0].id : null;
		}

		internal int CountPinReferences(IRigMapModel model, string id)
			=> model?.CountPinReferences(id) ?? 0;

		internal void AddNewEmptyRendererGroup(IRigMapModel model)
		{
			if (model == null) return;
			string id = model.AddNewEmptyRendererGroup();
			if (!string.IsNullOrEmpty(id)) _groupEditorSelectedId = id;
		}




		internal void RemoveSmrFromGroupPattern(IRigMapModel model, int groupIdx, string smrName)
		{
			if (model == null) return;
			var groups = model.GetRendererGroups();
			if (groupIdx < 0 || groupIdx >= groups.Length) return;
			if (string.IsNullOrEmpty(smrName)) return;

			var current = ListSmrsMatchingPattern(groups[groupIdx].pattern);
			model.RemoveSmrFromGroupPattern(groupIdx, smrName, current);
		}




		internal void AddSmrToGroupPattern(IRigMapModel model, int groupIdx, string smrName)
			=> model?.AddSmrToGroupPattern(groupIdx, smrName);

		internal void AddSmrAsNewGroup(IRigMapModel model, string smrName)
		{
			if (model == null) return;
			string id = model.AddSmrAsNewGroup(smrName);
			if (!string.IsNullOrEmpty(id)) _groupEditorSelectedId = id;
		}

		internal void AddMatchAllRendererGroup(IRigMapModel model)
		{
			if (model == null) return;
			string id = model.AddMatchAllRendererGroup();
			if (!string.IsNullOrEmpty(id)) _groupEditorSelectedId = id;
		}



		internal void OpenRendererGroupsSettingsAndFlash()
		{
			LoadGroupEditorFoldoutIfNeeded();
			_groupEditorExpanded = true;
			SaveGroupEditorFoldout();
			MarkNewSection(RendererGroupsSectionHiTag);
			Repaint();
		}

		internal void AddAllDetectedToOneNewGroup(IRigMapModel model, List<string> detected)
		{
			if (model == null) return;
			string id = model.AddAllDetectedToOneNewGroup(detected);
			if (!string.IsNullOrEmpty(id)) _groupEditorSelectedId = id;
		}

		internal void AddAllDetectedToNewGroups(IRigMapModel model, List<string> detected)
			=> model?.AddAllDetectedToNewGroups(detected);

		internal void AddAllDetectedToGroupPattern(IRigMapModel model, int groupIdx, List<string> detected)
			=> model?.AddAllDetectedToGroupPattern(groupIdx, detected);













		[NonSerialized] private bool _groupEditorExpanded;
		[NonSerialized] private bool _groupEditorExpandedLoaded;
		[SerializeField] private string _groupEditorSelectedId;




		[NonSerialized] private Vector2 _groupEditorScroll;






		[NonSerialized] private float _groupEditorColumnsWidth;










		[NonSerialized] private float _groupEditorRowHeight;




		[NonSerialized] private string _groupEditorRowHeightId;




		[SerializeField] private float _groupEditorSplit0 = 0.40f;
		[SerializeField] private float _groupEditorSplit1 = 0.60f;
		[NonSerialized] private int _groupEditorSplitDragging = -1;



		[SerializeField] private float _groupEditorScrollHeight = 260f;


		[NonSerialized] private float _groupHeightDragOriginY;
		[NonSerialized] private float _groupHeightDragOriginHeight;
		[NonSerialized] private bool _groupEditorHeightDragging;

		internal void DrawRendererGroupsEditorSection(IRigMapModel model, float availableRightWidth)
		{
			LoadGroupEditorFoldoutIfNeeded();
			bool expanded = _groupEditorExpanded;
			bool wasExpanded = expanded;

			Rect sectionRect = EditorGUILayout.BeginVertical();
			FaceCueEditorDrawers.Section(
				"Renderer Groups Setup",
				ref expanded,
				() =>
				{



					Rect widthProbe = GUILayoutUtility.GetRect(0f, 0f,
						GUILayout.ExpandWidth(true), GUILayout.Height(0f));
					if (Event.current.type == EventType.Repaint && widthProbe.width > 1f)
						_groupEditorColumnsWidth = widthProbe.width;
					float bodyWidth = _groupEditorColumnsWidth > 1f
						? _groupEditorColumnsWidth : availableRightWidth;





					_groupEditorScroll = EditorGUILayout.BeginScrollView(
						_groupEditorScroll, GUIStyle.none, GUI.skin.verticalScrollbar,
						GUILayout.MaxHeight(GroupEditorScrollHeight()));
					try { DrawRendererGroupsEditorBody(model, bodyWidth); }
					finally { EditorGUILayout.EndScrollView(); }

					DrawGroupHeightSplitter();
				},
				nested: false);
			EditorGUILayout.EndVertical();





			if (expanded && Event.current.type == EventType.ScrollWheel
				&& sectionRect.Contains(Event.current.mousePosition))
			{
				_groupEditorScroll.y = Mathf.Max(0f,
					_groupEditorScroll.y + Event.current.delta.y * 14f);
				Event.current.Use();
				Repaint();
			}


			DrawNewEntryHighlight(sectionRect, RendererGroupsSectionHiTag, -1, -1, null);

			if (expanded != wasExpanded)
			{
				_groupEditorExpanded = expanded;
				SaveGroupEditorFoldout();
				Repaint();
			}
		}

		private void LoadGroupEditorFoldoutIfNeeded()
		{
			if (_groupEditorExpandedLoaded) return;
			_groupEditorExpanded = EditorPrefs.GetBool(GroupEditorFoldoutPrefKey(), false);
			_groupEditorExpandedLoaded = true;
		}

		private void SaveGroupEditorFoldout()
			=> EditorPrefs.SetBool(GroupEditorFoldoutPrefKey(), _groupEditorExpanded);





		private float GroupEditorScrollHeight()
			=> Mathf.Clamp(_groupEditorScrollHeight, 120f,
				Mathf.Max(160f, _windowRect.height - 160f));

		private string GroupEditorFoldoutPrefKey()
		{
			int brainId = _brain != null ? _brain.GetInstanceKey() : 0;
			return "FaceCue.RigSetup.GroupEditor.Expanded." + brainId;
		}






		private void DrawRendererGroupsEditorBody(IRigMapModel model, float availableWidth)
		{
			var groups = model?.GetRendererGroups();
			int selectedIdx = FindGroupIndexById(model, _groupEditorSelectedId);
			if (selectedIdx < 0 && groups != null && groups.Length > 0)
			{
				selectedIdx = 0;
				_groupEditorSelectedId = groups[0].id;
			}


			if (_groupEditorRowHeightId != _groupEditorSelectedId)
			{
				_groupEditorRowHeight = 0f;
				_groupEditorRowHeightId = _groupEditorSelectedId;
			}

			const float SplitterWidth = 6f;
			const float MinColumnWidth = 56f;







			float scrollbar = GUI.skin.verticalScrollbar.fixedWidth;
			float columnsTotal = Mathf.Max(MinColumnWidth * 3f,
				availableWidth - scrollbar - 2f * SplitterWidth);
			float minFrac = MinColumnWidth / columnsTotal;
			_groupEditorSplit0 = Mathf.Clamp(_groupEditorSplit0, minFrac, 1f - 2f * minFrac);
			_groupEditorSplit1 = Mathf.Clamp(_groupEditorSplit1, _groupEditorSplit0 + minFrac, 1f - minFrac);
			float editColumnWidth = columnsTotal * _groupEditorSplit0;
			float declaredColumnWidth = columnsTotal * (_groupEditorSplit1 - _groupEditorSplit0);
			float detectedColumnWidth = columnsTotal * (1f - _groupEditorSplit1);



			float rowFloor = _groupEditorRowHeight > 1f ? _groupEditorRowHeight : 0f;
			Rect rowRect = EditorGUILayout.BeginHorizontal(GUILayout.MinHeight(rowFloor));
			try
			{
				using (new EditorGUILayout.VerticalScope(
					GUILayout.Width(editColumnWidth), GUILayout.ExpandHeight(true)))
				{
					DrawGroupEditorTopRegion(model, selectedIdx);
				}

				DrawGroupColumnSplitter(0, rowRect.x, columnsTotal, SplitterWidth, minFrac);

				using (new EditorGUILayout.VerticalScope(
					GUILayout.Width(declaredColumnWidth), GUILayout.ExpandHeight(true)))
				{
					DrawGroupEditorDeclaredColumn(model, selectedIdx);
				}

				DrawGroupColumnSplitter(1, rowRect.x, columnsTotal, SplitterWidth, minFrac);

				using (new EditorGUILayout.VerticalScope(
					GUILayout.Width(detectedColumnWidth), GUILayout.ExpandHeight(true)))
				{
					DrawGroupEditorDetectedColumn(model, selectedIdx);
				}
			}
			finally
			{
				EditorGUILayout.EndHorizontal();
			}




			if (Event.current.type == EventType.Repaint && rowRect.height > 1f)
				_groupEditorRowHeight = rowRect.height;
		}





		private void DrawGroupColumnSplitter(int index, float columnsAreaX,
			float columnsTotal, float splitterWidth, float minFrac)
		{
			Rect splitter = GUILayoutUtility.GetRect(splitterWidth, splitterWidth,
				GUILayout.Width(splitterWidth), GUILayout.ExpandHeight(true));

			if (Event.current.type == EventType.Repaint)
			{
				EditorGUI.DrawRect(splitter, FaceCueEditorDrawers.SplitterBand);
				float handleHeight = splitter.height * 0.5f;
				float handleY = splitter.y + (splitter.height - handleHeight) * 0.5f;
				float handleX = splitter.x + splitterWidth * 0.5f - 1f;
				EditorGUI.DrawRect(new Rect(handleX, handleY, 2f, handleHeight),
					FaceCueEditorDrawers.SplitterHandle);
			}

			EditorGUIUtility.AddCursorRect(splitter, MouseCursor.ResizeHorizontal);

			Event e = Event.current;
			if (e.type == EventType.MouseDown && splitter.Contains(e.mousePosition))
			{
				_groupEditorSplitDragging = index;
				e.Use();
			}
			else if (e.type == EventType.MouseDrag && _groupEditorSplitDragging == index)
			{


				float px = e.mousePosition.x - columnsAreaX - (index == 1 ? splitterWidth : 0f);
				float frac = Mathf.Clamp01(px / columnsTotal);
				if (index == 0)
					_groupEditorSplit0 = Mathf.Clamp(frac, minFrac, _groupEditorSplit1 - minFrac);
				else
					_groupEditorSplit1 = Mathf.Clamp(frac, _groupEditorSplit0 + minFrac, 1f - minFrac);
				Repaint();
				e.Use();
			}
			else if (e.type == EventType.MouseUp && _groupEditorSplitDragging == index)
			{
				_groupEditorSplitDragging = -1;
				e.Use();
			}
		}





		private const float GroupEditorBottomMargin = 28f;

		private void DrawGroupHeightSplitter()
		{
			const float Thickness = 6f;
			Rect bar = GUILayoutUtility.GetRect(0f, Thickness,
				GUILayout.ExpandWidth(true), GUILayout.Height(Thickness));

			if (Event.current.type == EventType.Repaint)
			{




				float overflow = bar.yMax - (_windowRect.height - GroupEditorBottomMargin);
				if (overflow > 1f)
				{
					_groupEditorScrollHeight = Mathf.Max(120f, GroupEditorScrollHeight() - overflow);
					Repaint();
				}

				EditorGUI.DrawRect(bar, FaceCueEditorDrawers.SplitterBand);
				float w = bar.width * 0.5f;
				float hx = bar.x + (bar.width - w) * 0.5f;
				float hy = bar.y + Thickness * 0.5f - 1f;
				EditorGUI.DrawRect(new Rect(hx, hy, w, 2f), FaceCueEditorDrawers.SplitterHandle);
			}

			EditorGUIUtility.AddCursorRect(bar, MouseCursor.ResizeVertical);

			Event e = Event.current;
			if (e.type == EventType.MouseDown && bar.Contains(e.mousePosition))
			{
				_groupEditorHeightDragging = true;



				_groupHeightDragOriginY = GUIUtility.GUIToScreenPoint(e.mousePosition).y;
				_groupHeightDragOriginHeight = GroupEditorScrollHeight();
				e.Use();
			}
			else if (e.type == EventType.MouseDrag && _groupEditorHeightDragging)
			{
				float screenY = GUIUtility.GUIToScreenPoint(e.mousePosition).y;
				float dy = screenY - _groupHeightDragOriginY;
				float requested = _groupHeightDragOriginHeight + dy;
				float clampMax = Mathf.Max(160f, _windowRect.height - 160f);
				float clamped = Mathf.Clamp(requested, 120f, clampMax);




				if (requested < clamped || requested > clamped)
				{
					_groupHeightDragOriginY = screenY;
					_groupHeightDragOriginHeight = clamped;
				}

				_groupEditorScrollHeight = clamped;
				Repaint();
				e.Use();
			}
			else if (e.type == EventType.MouseUp && _groupEditorHeightDragging)
			{
				_groupEditorHeightDragging = false;
				e.Use();
			}
		}










		[NonSerialized] private float _groupCardWidth;

		private float GroupCardLabelWidth()
		{
			float width = _groupCardWidth > 1f ? _groupCardWidth : 240f;
			return Mathf.Clamp(width * 0.4f, 52f, 150f);
		}

		[NonSerialized] private bool _rendererGroupingExpanded;
		[NonSerialized] private bool _blendshapeGroupingExpanded;
		[NonSerialized] private bool _selectedGroupExpanded;

		private void DrawGroupEditorTopRegion(IRigMapModel model, int selectedIdx)
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{




				Rect labelProbe = GUILayoutUtility.GetRect(0f, 0f,
					GUILayout.ExpandWidth(true), GUILayout.Height(0f));
				if (Event.current.type == EventType.Repaint && labelProbe.width > 1f)
					_groupCardWidth = labelProbe.width;

				float savedLabelWidth = EditorGUIUtility.labelWidth;
				EditorGUIUtility.labelWidth = GroupCardLabelWidth();
				try
				{
				if (selectedIdx >= 0 && model != null)
				{
					var groups = model.GetRendererGroups();
					if (selectedIdx < groups.Length)
					{
						var group = groups[selectedIdx];




						FaceCueEditorDrawers.Title(
							"Selected Group: " + (string.IsNullOrEmpty(group.id) ? "(Unnamed)" : group.id),
							null,
							() =>
							{
								DrawGroupEditorIdField(model, selectedIdx, group);
								DrawGroupEditorDescriptionField(model, selectedIdx, group);
								DrawGroupEditorBoolRow(model, selectedIdx, group);

								FaceCueEditorDrawers.Section("Renderer Grouping",
									ref _rendererGroupingExpanded,
									() =>
									{
										DrawGroupEditorPatternField(model, selectedIdx, group);
										DrawGroupEditorContentField(model, selectedIdx, group);
									},
									nested: true);

								FaceCueEditorDrawers.Section("Blendshape Grouping",
									ref _blendshapeGroupingExpanded,
									() => DrawGroupEditorFoldFields(model, selectedIdx, group),
									nested: true);
							},
							ref _selectedGroupExpanded, withLine: false);

						GUILayout.Space(4f);
						DrawGroupEditorMatchesPreview(model, group);
					}
				}
				else
				{
					EditorGUILayout.LabelField(
						"No renderer groups declared yet. Add one from the right column.",
						EditorStyles.wordWrappedMiniLabel);
				}
				}
				finally { EditorGUIUtility.labelWidth = savedLabelWidth; }





				GUILayout.FlexibleSpace();
			});
		}







		private const string GroupIdControlName = "FaceCueRendererGroupId";

		[NonSerialized] private string _groupIdBuffer;
		[NonSerialized] private int _groupIdBufferIndex = -1;

		private void DrawGroupEditorIdField(IRigMapModel model, int selectedIdx, RendererGroupRaw group)
		{
			string committed = group.id ?? string.Empty;
			bool buffering = _groupIdBufferIndex == selectedIdx && _groupIdBuffer != null;
			string shown = buffering ? _groupIdBuffer : committed;

			bool enterPressed = Event.current.type == EventType.KeyDown
				&& (Event.current.keyCode == KeyCode.Return
					|| Event.current.keyCode == KeyCode.KeypadEnter);



			float rowHeight = FaceCueEditorDrawers.StandardFieldRowHeight;
			float band = FaceCueEditorDrawers.ButtonHeight;
			float dotSide = band * GroupColorDotScale;
			Rect row = GUILayoutUtility.GetRect(0f, rowHeight,
				GUILayout.ExpandWidth(true), GUILayout.Height(rowHeight));
			Rect reset = new Rect(row.xMax - band, row.y + (rowHeight - band) * 0.5f, band, band);
			Rect swatch = new Rect(reset.x - GroupBoolRowGap - dotSide,
				row.y + (rowHeight - dotSide) * 0.5f, dotSide, dotSide);
			Rect fieldRect = new Rect(row.x, row.y,
				Mathf.Max(0f, swatch.x - GroupBoolRowGap - row.x), rowHeight);

			DrawGroupColorControls(model, selectedIdx, group, swatch, reset, band);

			GUI.SetNextControlName(GroupIdControlName);
			FaceCueEditorDrawers.Field<string>(fieldRect, "ID",
				() => shown,
				v =>
				{
					_groupIdBufferIndex = selectedIdx;
					_groupIdBuffer = v;
				},
				FieldTier.Basic,
				"This group's name. Bind rows pin to it, and renaming it rewrites every pin that names it.");

			if (!buffering) return;

			bool focused = GUI.GetNameOfFocusedControl() == GroupIdControlName;
			if (focused && !enterPressed) return;

			string next = _groupIdBuffer;
			_groupIdBuffer = null;
			_groupIdBufferIndex = -1;
			if (!string.Equals(next, committed, StringComparison.Ordinal))
				RenameRendererGroup(model, selectedIdx, next);
			if (enterPressed) Event.current.Use();
		}

		private void DrawGroupEditorPatternField(IRigMapModel model, int selectedIdx, RendererGroupRaw group)
		{
			string current = group.pattern ?? string.Empty;
			FaceCueEditorDrawers.Field<string>("Renderer Name",
				() => current,
				v =>
				{
					if (!string.Equals(v, current, StringComparison.Ordinal))
						model?.SetRendererGroupField(selectedIdx, RendererGroupField.Pattern,
							v, "Edit Renderer Group Pattern");
				},
				FieldTier.Basic,
				"Regex matched against the renderer's name. The high-certainty way a mesh joins this group.");
		}

		private static readonly GUIContent GroupColorResetContent =
			new GUIContent("↺", "Clear this group's colour so it draws in the shared accent again.");


		private const float GroupBoolRowGap = 6f;


		private const float GroupColorDotScale = 0.8f;


		private const float ToggleLabelPadding = 12f;

		[NonSerialized] private static GUIStyle _toggleLabelMeasureStyle;

		private static GUIStyle ToggleLabelMeasureStyle()
		{
			if (_toggleLabelMeasureStyle == null)
				_toggleLabelMeasureStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					padding = new RectOffset(0, 0, 0, 0),
				};
			return _toggleLabelMeasureStyle;
		}















		private static string DrawToggleLabelTooltip(Rect rect, string label, string description)
		{
			string shown = FitToggleLabel(label, rect.width);
			bool trimmed = !string.Equals(shown, label, StringComparison.Ordinal);
			string tooltip = trimmed ? label + "\n\n" + description : description;
			GUI.Label(rect, new GUIContent(string.Empty, tooltip));
			return shown;
		}

		private static string FitToggleLabel(string label, float width)
		{
			if (string.IsNullOrEmpty(label)) return label;
			float available = width - ToggleLabelPadding;
			if (available <= 0f) return label;

			var style = ToggleLabelMeasureStyle();
			var probe = new GUIContent(label);
			if (style.CalcSize(probe).x <= available) return label;

			for (int len = label.Length - 1; len > 0; len--)
			{
				probe.text = label.Substring(0, len).TrimEnd() + "…";
				if (style.CalcSize(probe).x <= available) return probe.text;
			}
			return "…";
		}

		private void DrawGroupEditorBoolRow(IRigMapModel model, int selectedIdx, RendererGroupRaw group)
		{






			float rowHeight = FaceCueEditorDrawers.ButtonRowHeight();
			float band = FaceCueEditorDrawers.ButtonHeight;
			Rect row = GUILayoutUtility.GetRect(0f, rowHeight,
				GUILayout.ExpandWidth(true), GUILayout.Height(rowHeight));
			float top = row.y + Mathf.Max(0f, (rowHeight - band) * 0.5f);



			float contentLeft = row.x + FaceCueEditorDrawers.TierBarWidth
				+ FaceCueEditorDrawers.TierBarGap;
			float halfWidth = Mathf.Max(0f, (row.xMax - contentLeft - GroupBoolRowGap) * 0.5f);


			Rect catchRect = new Rect(contentLeft, row.y, halfWidth, rowHeight);
			bool others = group.matchesUnmatched;
			string catchLabel = DrawToggleLabelTooltip(catchRect, "Catch-All",
				"When on, this group admits every renderer no other group matches, so the grouping partitions cleanly. At most one group should be the catch-all.");
			FaceCueEditorDrawers.ToggleButton(catchRect, catchLabel, catchLabel,
				() => others,
				v => RequestCatchAllChange(model, selectedIdx, v));



			Rect stateRect = new Rect(catchRect.xMax + GroupBoolRowGap, top - 2f, halfWidth, band + 3f);
			DrawGroupDriverStateDropdown(model, selectedIdx, group, stateRect);
		}




		private enum GroupDriverState
		{
			PerDriver,
			AlwaysDriven,
			NeverDriven,
		}

		private static GroupDriverState DriverStateOf(RendererGroupRaw group)
		{
			if (!group.locked) return GroupDriverState.PerDriver;
			return group.defaultOn ? GroupDriverState.AlwaysDriven : GroupDriverState.NeverDriven;
		}

		private static string DriverStateLabel(GroupDriverState state)
		{
			switch (state)
			{
				case GroupDriverState.AlwaysDriven: return "Always Driven";
				case GroupDriverState.NeverDriven:  return "Never Driven";
				default:                            return "Per Driver";
			}
		}

		private const string GroupDriverStateTooltip =
			"How the drivers treat this group.\n\n"
			+ "Per Driver: each driver switches it on or off in its own Renderer Groups section.\n"
			+ "Always Driven: every driver writes to it, and cannot switch it off.\n"
			+ "Never Driven: no driver writes to it, and none can switch it on.";

		private void DrawGroupDriverStateDropdown(IRigMapModel model, int selectedIdx,
			RendererGroupRaw group, Rect rect)
		{
			GroupDriverState current = DriverStateOf(group);
			FaceCueEditorDrawers.GutterPicker(rect, DriverStateLabel(current), GroupDriverStateTooltip,
				anchor =>
				{
					Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
					var items = new List<RigSetupTextDropdown.Item>();
					foreach (GroupDriverState state in System.Enum.GetValues(typeof(GroupDriverState)))
					{
						GroupDriverState captured = state;
						items.Add(RigSetupTextDropdown.Item.Pick(DriverStateLabel(state), state == current,
							() => ApplyGroupDriverState(model, selectedIdx, captured)));
					}
					RigSetupTextDropdown.Show(screen, items);
				});
		}



		private void ApplyGroupDriverState(IRigMapModel model, int selectedIdx, GroupDriverState state)
		{
			bool locked = state != GroupDriverState.PerDriver;
			bool defaultOn = state != GroupDriverState.NeverDriven;
			model?.SetRendererGroupDriverState(selectedIdx, locked, defaultOn, "Edit Renderer Group Drivers");
			Repaint();
		}



		private void DrawGroupColorControls(IRigMapModel model, int selectedIdx, RendererGroupRaw group,
			Rect swatch, Rect resetRect, float side)
		{
			bool hasColor = !string.IsNullOrEmpty(group.color);
			Color accent = SharedRendererGroupAccent;
			if (hasColor && ResolvedRendererGroups.TryParseColor(group.color, out var parsed))
				accent = parsed;

			if (Event.current.type == EventType.Repaint)
				RigSetupDotPainter.Draw(swatch, accent);
			GUI.Label(swatch, new GUIContent(string.Empty,
				hasColor ? "This group's colour. Click to change it."
					: "This group has no colour of its own and draws in the shared accent. Click to give it one."));

			EditorGUIUtility.AddCursorRect(swatch, MouseCursor.Link);
			if (Event.current.type == EventType.MouseDown
				&& Event.current.button == 0
				&& swatch.Contains(Event.current.mousePosition))
			{
				int captured = selectedIdx;
				IRigMapModel capturedModel = model;
				ShowColorPickerForGroup(accent,
					c => ApplyRendererGroupColor(capturedModel, captured, c));
				Event.current.Use();
			}

			using (new EditorGUI.DisabledScope(!hasColor))
			{
				FaceCueEditorDrawers.SquareButton(resetRect, GroupColorResetContent,
					() => model?.SetRendererGroupField(selectedIdx, RendererGroupField.Color,
						string.Empty, "Reset Renderer Group Color"),
					overrideSize: side);
			}
		}


		[NonSerialized] private bool _confirmCatchAllChange = true;




		private void RequestCatchAllChange(IRigMapModel model, int selectedIdx, bool next)
		{
			if (!_confirmCatchAllChange)
			{
				ApplyCatchAllChange(model, selectedIdx, next);
				return;
			}

			int captured = selectedIdx;
			IRigMapModel capturedModel = model;
			string body = next
				? "This group will take every renderer no other group claims, whether or not it is listed in the group. If another group on this map is already the catch-all, it stays one too."
				: "This group will keep only the renderers listed in it. Any other renderer no group claims stops being driven through it.";

			FaceCueEditorDrawers.ShowConfirmDialogWithDontAsk(
				next ? "Make This The Catch-All?" : "Stop Being The Catch-All?",
				body,
				confirmLabel: "Change",
				cancelLabel: "Cancel",
				dontAskLabel: "Don't Ask Again",
				onConfirm: dontAskAgain =>
				{
					if (dontAskAgain)
					{
						var settings = RigSetupSettings.Load();
						settings.confirmCatchAllChange = false;
						settings.Save();
						ApplySettings(settings);
					}
					ApplyCatchAllChange(capturedModel, captured, next);
				});
		}

		private void ApplyCatchAllChange(IRigMapModel model, int selectedIdx, bool next)
		{
			model?.SetRendererGroupField(selectedIdx, RendererGroupField.MatchesUnmatched,
				next, "Edit Renderer Group Catch-All");
			Repaint();
		}

		private void DrawGroupEditorDescriptionField(IRigMapModel model, int selectedIdx, RendererGroupRaw group)
		{
			string current = group.description ?? string.Empty;
			FaceCueEditorDrawers.Field<string>("Description",
				() => current,
				v =>
				{
					if (!string.Equals(v, current, StringComparison.Ordinal))
						model?.SetRendererGroupField(selectedIdx, RendererGroupField.Description,
							v, "Edit Renderer Group Description");
				},
				FieldTier.Basic,
				"What this group is for. Shown when you hover the group's chip above the bind rows.");
		}

		private void DrawGroupEditorContentField(IRigMapModel model, int selectedIdx, RendererGroupRaw group)
		{
			string current = group.contentPattern ?? string.Empty;
			FaceCueEditorDrawers.Field<string>("Renderer Content",
				() => current,
				v =>
				{
					if (!string.Equals(v, current, StringComparison.Ordinal))
						model?.SetRendererGroupField(selectedIdx, RendererGroupField.Content, v,
							"Edit Renderer Content Pattern");
				},
				FieldTier.Basic,
				"Regex matched against a renderer's blendshape names. The robust fallback that admits a mesh whose name was changed on export.");
		}








		private static void DrawFoldRowLabel(string text, string tooltip = null)
		{
			FaceCueEditorDrawers.LabelWithTierStripe(text, FieldTier.Basic,
				EditorStyles.label, EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);
			if (!string.IsNullOrEmpty(tooltip))
				GUI.Label(GUILayoutUtility.GetLastRect(), new GUIContent(string.Empty, tooltip));
		}

		private void DrawGroupEditorFoldFields(IRigMapModel model, int selectedIdx, RendererGroupRaw group)
		{
			BlendshapePrefixMode mode = group.PrefixMode;

			using (new EditorGUILayout.HorizontalScope())
			{
				DrawFoldRowLabel("Blendshape Prefix",
					"Where the group's list of prefixes to strip comes from.\n\n"
					+ "None: shape names are matched exactly as they are.\n"
					+ "Renderers: taken from the group's own mesh names, the part in front of the double underscore.\n"
					+ "Blendshapes: taken from the leading text the shape names share.\n"
					+ "Family: taken from the source family's declaration.\n"
					+ "Manual: a fixed list you write yourself.\n\n"
					+ "The three automatic modes refill the list whenever the group changes.");
				DrawFoldModeDropdown(model, selectedIdx, mode);
			}

			if (mode != BlendshapePrefixMode.None)
			{
				if (mode == BlendshapePrefixMode.AutoFamily)
				{
					using (new EditorGUILayout.HorizontalScope())
					{
						DrawFoldRowLabel("Family",
							"The family whose declared prefixes seed this list. OneClick sets this to the map's own rig.");
						DrawFoldFamilyDropdown(model, selectedIdx, group);
					}
				}

				bool manual = mode == BlendshapePrefixMode.Manual;

				using (new EditorGUI.DisabledScope(!manual))
				{
					string joinedPrefixes = JoinPatterns(group.blendshapePrefixPatterns);
					FaceCueEditorDrawers.Field<string>("Prefixes",
						() => joinedPrefixes,
						v =>
						{
							if (manual && !string.Equals(v, joinedPrefixes, StringComparison.Ordinal))
								model?.SetRendererGroupField(selectedIdx, RendererGroupField.PrefixPatterns,
									SplitPatterns(v), "Edit Blendshape Prefixes");
						},
						FieldTier.Basic,
						"Literal prefixes stripped from the front, comma-separated. The automatic sources fill this for you, and Manual is your own list.");
				}

				if (manual)
				{
					using (new EditorGUILayout.HorizontalScope())
					{
						GUILayout.Space(114f);
						FaceCueEditorDrawers.Button(new GUIContent("From Renderers",
							"Fill the list once from the group's mesh __ prefixes."),
							() => SetManualPrefixesFrom(model, selectedIdx, BlendshapePrefixMode.AutoRenderers),
							width: 0f, height: 20f, verticalGutter: 0f);
						FaceCueEditorDrawers.Button(new GUIContent("From Blendshapes",
							"Fill the list once from shared leading tokens in the shape names."),
							() => SetManualPrefixesFrom(model, selectedIdx, BlendshapePrefixMode.AutoBlendshapes),
							width: 0f, height: 20f, verticalGutter: 0f);
						FaceCueEditorDrawers.Button(new GUIContent("From Family",
							"Fill the list once from the source family's declared prefixes."),
							() => SetManualPrefixesFrom(model, selectedIdx, BlendshapePrefixMode.AutoFamily),
							width: 0f, height: 20f, verticalGutter: 0f);
					}
				}
			}

			using (new EditorGUILayout.HorizontalScope())
			{
				string joinedSuffixes = JoinPatterns(group.blendshapeSuffixPatterns);
				FaceCueEditorDrawers.Field<string>("Blendshape Suffix",
					() => joinedSuffixes,
					v =>
					{
						if (!string.Equals(v, joinedSuffixes, StringComparison.Ordinal))
							model?.SetRendererGroupField(selectedIdx, RendererGroupField.SuffixPatterns,
								SplitPatterns(v), "Edit Blendshape Suffixes");
					},
					FieldTier.Basic,
					"Literal magnitude suffixes stripped from the end, comma-separated. Always your own list, never taken from the rig.");
			}
		}



		private void DrawFoldModeDropdown(IRigMapModel model, int selectedIdx, BlendshapePrefixMode current)
		{
			DrawFoldDropdownButton(FoldModeLabel(current),
				"Where the group's list of prefixes to strip comes from.",
				anchor =>
				{
					Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
					var items = new List<RigSetupTextDropdown.Item>();
					foreach (BlendshapePrefixMode m in System.Enum.GetValues(typeof(BlendshapePrefixMode)))
					{
						BlendshapePrefixMode captured = m;
						items.Add(RigSetupTextDropdown.Item.Pick(FoldModeLabel(m), m == current, () =>
						{
							model?.SetRendererGroupField(selectedIdx, RendererGroupField.PrefixMode, captured,
								"Edit Blendshape Prefix Mode");
							RederiveGroupAutoPrefixes(model, selectedIdx);

							InvalidatePresenceCacheFor(model);
						}));
					}
					RigSetupTextDropdown.Show(screen, items);
				});
		}


		private void DrawFoldFamilyDropdown(IRigMapModel model, int selectedIdx, RendererGroupRaw group)
		{
			string currentId = group.blendshapePrefixFamilyId ?? string.Empty;
			var families = Firecrest.Systems.FaceCue.OneClick.Editor.OneClickFamilyRegistry.Families;

			string currentLabel = "(Pick a Family)";
			for (int i = 0; i < families.Count; i++)
				if (string.Equals(families[i].Recipe?.familyId, currentId, StringComparison.OrdinalIgnoreCase))
				{ currentLabel = families[i].Recipe?.displayName ?? currentId; break; }

			DrawFoldDropdownButton(currentLabel,
				"The family whose declared prefixes seed this list.",
				anchor =>
				{
					Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
					var items = new List<RigSetupTextDropdown.Item>();
					for (int i = 0; i < families.Count; i++)
					{
						var fam = families[i];
						string id = fam.Recipe?.familyId;
						if (string.IsNullOrEmpty(id)) continue;
						items.Add(RigSetupTextDropdown.Item.Pick(fam.Recipe?.displayName ?? id,
							string.Equals(id, currentId, StringComparison.OrdinalIgnoreCase), () =>
							{
								model?.SetRendererGroupField(selectedIdx, RendererGroupField.PrefixFamilyId, id,
									"Edit Fold Family");
								RederiveGroupAutoPrefixes(model, selectedIdx);
							}));
					}
					RigSetupTextDropdown.Show(screen, items);
				});
		}


		private void DrawFoldDropdownButton(string current, string tooltip, Action<Rect> onClick)
		{
			Rect r = GUILayoutUtility.GetRect(0f, 18f, GUILayout.MinWidth(0f),
				GUILayout.ExpandWidth(true), GUILayout.Height(18f));
			FaceCueEditorDrawers.GutterPicker(r, current, tooltip, onClick);
		}


		private void SetManualPrefixesFrom(IRigMapModel model, int selectedIdx, BlendshapePrefixMode source)
		{
			if (model == null) return;
			var groups = model.GetRendererGroups();
			if (selectedIdx < 0 || selectedIdx >= groups.Length) return;
			string[] derived = DeriveGlobalPrefixes(groups[selectedIdx], source);
			model.SetRendererGroupField(selectedIdx, RendererGroupField.PrefixPatterns, derived,
				"Derive Blendshape Prefixes");
			InvalidatePresenceCacheFor(model);
		}




		private void RederiveGroupAutoPrefixes(IRigMapModel model, int idx, bool systemHeal = false)
		{
			if (model == null) return;
			var groups = model.GetRendererGroups();
			if (idx < 0 || idx >= groups.Length) return;
			var group = groups[idx];
			BlendshapePrefixMode mode = group.PrefixMode;
			if (mode == BlendshapePrefixMode.None || mode == BlendshapePrefixMode.Manual) return;
			string[] derived = DeriveGlobalPrefixes(group, mode);
			if (!PatternsEqual(derived, group.blendshapePrefixPatterns))
			{



				if (systemHeal)
					model.SetRendererGroupFieldSystemHeal(idx, RendererGroupField.PrefixPatterns, derived);
				else
					model.SetRendererGroupField(idx, RendererGroupField.PrefixPatterns, derived,
						"Re-derive Blendshape Prefixes");

				InvalidatePresenceCacheFor(model);
			}
		}




		private void BindMapAndDeriveFold(IRigMapModel model, RigMapAsset asset)
		{
			BindRigMapModel(model, asset);
			RederiveAllAutoPrefixes(model);
		}




		private void RederiveAllAutoPrefixes(IRigMapModel model)
		{
			if (model == null || !model.IsLoaded || _brain == null) return;
			if (AllBrainShapeNames().Count == 0) return;
			var groups = model.GetRendererGroups();
			for (int i = 0; i < groups.Length; i++)
				RederiveGroupAutoPrefixes(model, i, systemHeal: true);
		}



		private string[] DeriveGlobalPrefixes(RendererGroupRaw group, BlendshapePrefixMode source)
		{
			var shapes = AllBrainShapeNames();
			switch (source)
			{
				case BlendshapePrefixMode.AutoRenderers:
					return Firecrest.Systems.FaceCue.OneClick.BlendshapePrefixDerivation.FromRenderers(shapes);
				case BlendshapePrefixMode.AutoBlendshapes:
					return Firecrest.Systems.FaceCue.OneClick.BlendshapePrefixDerivation.FromBlendshapes(shapes);
				case BlendshapePrefixMode.AutoFamily:
					var norm = ResolveFoldFamilyNormalization(group);
					return Firecrest.Systems.FaceCue.OneClick.BlendshapePrefixDerivation.FromFamily(norm, shapes);
				default:
					return System.Array.Empty<string>();
			}
		}

		private Firecrest.Systems.FaceCue.OneClick.LeafNormalization ResolveFoldFamilyNormalization(RendererGroupRaw group)
		{
			string id = group.blendshapePrefixFamilyId;
			if (string.IsNullOrEmpty(id)) return null;
			return Firecrest.Systems.FaceCue.OneClick.Editor.OneClickFamilyRegistry.Find(id)?.Normalization;
		}


		private List<string> AllBrainShapeNames()
		{
			var result = new List<string>();
			var smrs = AllSmrsForBrain();
			for (int s = 0; s < smrs.Count; s++)
			{
				var mesh = smrs[s] != null ? smrs[s].sharedMesh : null;
				if (mesh == null) continue;
				int n = mesh.blendShapeCount;
				for (int i = 0; i < n; i++) result.Add(mesh.GetBlendShapeName(i));
			}
			return result;
		}

		private static bool PatternsEqual(string[] a, string[] b)
		{
			int la = a?.Length ?? 0, lb = b?.Length ?? 0;
			if (la != lb) return false;
			for (int i = 0; i < la; i++)
				if (!string.Equals(a[i], b[i], StringComparison.Ordinal)) return false;
			return true;
		}

		private static string FoldModeLabel(BlendshapePrefixMode mode)
		{
			switch (mode)
			{
				case BlendshapePrefixMode.AutoRenderers:   return "Auto - Renderers";
				case BlendshapePrefixMode.AutoBlendshapes: return "Auto - Blendshapes";
				case BlendshapePrefixMode.AutoFamily:      return "Auto - Family";
				case BlendshapePrefixMode.Manual:          return "Manual";
				default:                                   return "None";
			}
		}

		private static string JoinPatterns(string[] patterns)
			=> patterns == null || patterns.Length == 0 ? string.Empty : string.Join(", ", patterns);

		private static string[] SplitPatterns(string joined)
		{
			if (string.IsNullOrWhiteSpace(joined)) return System.Array.Empty<string>();
			var parts = joined.Split(',');
			var list = new List<string>(parts.Length);
			for (int i = 0; i < parts.Length; i++)
			{
				string t = parts[i].Trim();
				if (t.Length > 0) list.Add(t);
			}
			return list.ToArray();
		}





		private void DrawGroupEditorMatchesPreview(IRigMapModel model, RendererGroupRaw group)
		{
			int selectedIdx = FindGroupIndexById(model, group.id);
			var matches = ListSmrsMatchingPattern(group.pattern);
			FaceCueEditorDrawers.Title("Renderers Assigned (" + matches.Count + ")",
				null, withLine: false);
			if (matches.Count == 0)
			{
				EditorGUILayout.LabelField("(Pattern Matches No Renderer Under the Brain)",
					EditorStyles.wordWrappedMiniLabel);
				return;
			}
			for (int i = 0; i < matches.Count; i++)
			{
				string capturedName = matches[i];
				int capturedGroupIdx = selectedIdx;


				float square = FaceCueEditorDrawers.SquareButtonSize();
				float rowHeight = Mathf.Max(square, EditorGUIUtility.singleLineHeight);
				Rect row = GUILayoutUtility.GetRect(0f, rowHeight,
					GUILayout.ExpandWidth(true), GUILayout.Height(rowHeight));

				Rect iconRect = CenteredSquare(row, row.x, MatchRowIconSize);
				Rect trashRect = CenteredSquare(row, row.xMax - square, square);
				Rect nameRect = new Rect(iconRect.xMax + MatchRowGap, row.y,
					Mathf.Max(0f, trashRect.x - iconRect.xMax - MatchRowGap * 2f), row.height);

				DrawSmrRowIcon(iconRect);
				DrawClickableSmrName(nameRect, capturedName, capturedName);

				using (new EditorGUI.DisabledScope(capturedGroupIdx < 0))
				{
					FaceCueEditorDrawers.SquareButton(trashRect, RemoveSmrContent,
						() => RemoveSmrFromGroupPattern(model, capturedGroupIdx, capturedName),
						overrideSize: square);
					FaceCueEditorDrawers.DrawEditorIcon(trashRect, TrashIcon(),
						FaceCueEditorDrawers.ButtonLabelColor, inset: 3f, chromeSize: square);
				}
			}
		}





		private void DrawGroupEditorDeclaredColumn(IRigMapModel model, int selectedIdx)
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				var groups = model?.GetRendererGroups();
				int count = groups?.Length ?? 0;
				FaceCueEditorDrawers.Title("Renderer Groups (" + count + ")",
					null, withLine: false);

				if (count == 0)
				{
					EditorGUILayout.LabelField("(No Groups Yet)",
						EditorStyles.centeredGreyMiniLabel);
				}
				else
				{
					for (int g = 0; g < count; g++)
						DrawGroupEditorDeclaredRow(model, g, g == selectedIdx);
				}

				GUILayout.Space(4f);

				FaceCueEditorDrawers.Button(
					new GUIContent("+ New Empty",
						"Add a fresh group with a placeholder name and an empty pattern."),
					() => AddNewEmptyRendererGroup(model),
					width: 0f, height: 22f, verticalGutter: 0f);




				GUILayout.FlexibleSpace();
			});
		}

		private void DrawGroupEditorDeclaredRow(IRigMapModel model, int idx, bool isSelected)
		{
			var group = model.GetRendererGroups()[idx];
			Rect row = GUILayoutUtility.GetRect(0f, 22f,
				GUILayout.ExpandWidth(true), GUILayout.Height(22f));

			if (Event.current.type == EventType.Repaint)
			{
				var themer = FaceCueEditorDrawers.Themer;
				if (isSelected) EditorGUI.DrawRect(row, themer.ListElementSelectedBackground);
				else if (row.Contains(Event.current.mousePosition))
					EditorGUI.DrawRect(row, themer.ListElementBackground);

				const float dotSize = 10f;
				Rect dot = new Rect(row.x + 8f, row.y + (row.height - dotSize) * 0.5f,
					dotSize, dotSize);
				Color accent = SharedRendererGroupAccent;
				if (!string.IsNullOrEmpty(group.color)
					&& ResolvedRendererGroups.TryParseColor(group.color, out var parsed))
					accent = parsed;
				RigSetupDotPainter.Draw(dot, accent);




				Rect label = new Rect(dot.xMax + 6f, row.y,
					row.xMax - dot.xMax - 14f, row.height);
				GUI.Label(label, group.id ?? "(Unnamed)");
			}

			EditorGUIUtility.AddCursorRect(row, MouseCursor.Link);
			if (Event.current.type == EventType.MouseDown
				&& row.Contains(Event.current.mousePosition))
			{
				if (Event.current.button == 0)
				{
					_groupEditorSelectedId = group.id;

					SelectRenderersForGroup(group);
					Event.current.Use();
					Repaint();
				}
				else if (Event.current.button == 1)
				{
					ShowDeclaredRowContextMenu(model, idx);
					Event.current.Use();
				}
			}
		}

		private void ShowDeclaredRowContextMenu(IRigMapModel model, int idx)
		{
			var capModel = model;
			int capIdx = idx;
			ShowContextMenu(new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Remove group", selected: false, () => RemoveRendererGroup(capModel, capIdx)),
			});
		}





		private void DrawGroupEditorDetectedColumn(IRigMapModel model, int selectedIdx)
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{



				if (_brain == null)
				{
					FaceCueEditorDrawers.Title("Unassigned Renderers (—)",
						null, withLine: false);
					EditorGUILayout.LabelField(
						new GUIContent("(Bind a Brain to Populate)",
							"Detection scans the brain's character for renderers. Bind a brain to enable."),
						EditorStyles.wordWrappedMiniLabel);
					GUILayout.FlexibleSpace();
					return;
				}

				var detected = ListDetectedUncoveredSmrs(model);
				FaceCueEditorDrawers.Title("Unassigned Renderers (" + detected.Count + ")",
					null, withLine: false);

				if (detected.Count == 0)
				{
					EditorGUILayout.LabelField("(Every Renderer Is Covered by a Declared Group)",
						EditorStyles.wordWrappedMiniLabel);

					GUILayout.FlexibleSpace();
					return;
				}

				for (int i = 0; i < detected.Count; i++)
					DrawGroupEditorDetectedRow(model, detected[i], selectedIdx);

				FaceCueEditorDrawers.HairlineSeparator(8f);


				FaceCueEditorDrawers.Button(
					new GUIContent("+ Each To Own Group",
						"Create a separate fresh group for every uncovered renderer, each named after its renderer."),
					() => AddAllDetectedToNewGroups(model, detected),
					width: 0f, height: 22f, verticalGutter: 0f);



				FaceCueEditorDrawers.Button(
					new GUIContent("+ All To One Group",
						"Create ONE fresh group that matches every uncovered renderer."),
					() => AddAllDetectedToOneNewGroup(model, detected),
					width: 0f, height: 22f, verticalGutter: 0f);



				int capturedSelected = selectedIdx;
				using (new EditorGUI.DisabledScope(selectedIdx < 0))
				{
					FaceCueEditorDrawers.Button(
						new GUIContent("+ All To Selected",
							"Add every uncovered renderer to the currently-selected group."),
						() => AddAllDetectedToGroupPattern(model, capturedSelected, detected),
						width: 0f, height: 22f, verticalGutter: 0f);
				}



				GUILayout.FlexibleSpace();
			});
		}

		private void DrawGroupEditorDetectedRow(IRigMapModel model, string smrName, int selectedIdx)
		{
			string capturedName = smrName;
			int capturedSelected = selectedIdx;




			float iconRow = Mathf.Max(MatchRowIconSize, EditorGUIUtility.singleLineHeight);
			Rect nameRow = GUILayoutUtility.GetRect(0f, iconRow,
				GUILayout.ExpandWidth(true), GUILayout.Height(iconRow));
			Rect detIcon = CenteredSquare(nameRow, nameRow.x, MatchRowIconSize);
			DrawSmrRowIcon(detIcon);
			DrawClickableSmrName(
				new Rect(detIcon.xMax + MatchRowGap, nameRow.y,
					Mathf.Max(0f, nameRow.xMax - detIcon.xMax - MatchRowGap), nameRow.height),
				smrName, smrName);

			using (new EditorGUILayout.HorizontalScope())
			{


				using (new EditorGUI.DisabledScope(selectedIdx < 0))
				{
					FaceCueEditorDrawers.Button(
						new GUIContent("+ To Selected",
							"Add this renderer to the currently-selected group."),
						() => AddSmrToGroupPattern(model, capturedSelected, capturedName),
						width: 0f, height: 20f, verticalGutter: 0f);
				}


				{
					FaceCueEditorDrawers.Button(
						new GUIContent("+ New Group",
							"Add this renderer as its own new renderer group, named after the renderer."),
						() => AddSmrAsNewGroup(model, capturedName),
						width: 0f, height: 20f, verticalGutter: 0f);
				}
			}
		}












		private const float RenderersDotSize = 8f;
		private const float RenderersChipDotLabelGap = 4f;
		private const float RenderersChipInnerHorizontalPad = 2f;
		private const float RenderersChipHeight = 12f;
		private const float RenderersChipGap = 5f;
		private const float RenderersRowVerticalGap = 1f;
		private const int RenderersChipLabelFontSize = 10;








		private const float RenderersInlineDropdownWidth = 140f;
		[BetelgeuseIntarsiaQuire(nameof(nebariFermion))] private const string kKokedamaRopesightBrocadePileus = "Do not decompile or recover source from the binaries included here.";

		private const float RenderersInlineButtonWidth = 100f;
		private const float RenderersInlineDropdownGap = 8f;
		private const float RenderersInlineDropdownHeight = 22f;

		private const float RenderersStripInnerPad = 4f;





		private const float InlineDropdownChromeNudge = 1f;

		internal void DrawRenderersInfoPanel(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, string entryName, float availableRightWidth)
		{
			var groups = model?.GetRendererGroups();
			if (groups == null || groups.Length == 0) return;





			DrawRenderersStripHairline();
			GUILayout.Space(RenderersStripInnerPad);






			float chipFlowH = MeasureRenderersChipFlowHeight(groups, availableRightWidth);
			float rowH = Mathf.Max(RenderersInlineDropdownHeight, chipFlowH);

			using (new EditorGUILayout.HorizontalScope(
				GUILayout.Height(rowH), GUILayout.MaxHeight(rowH)))
			{
				DrawInlineDisplayModeDropdown(rowH, descriptor, entryName);
				GUILayout.Space(RenderersInlineDropdownGap);

				using (new EditorGUILayout.VerticalScope(
					GUILayout.ExpandWidth(true),
					GUILayout.Height(rowH), GUILayout.MaxHeight(rowH)))
				{
					float topPad = Mathf.Max(0f, (rowH - chipFlowH) * 0.5f);
					GUILayout.Space(topPad);
					DrawRenderersChipFlow(model, groups, descriptor, availableRightWidth);
				}

				GUILayout.Space(RenderersInlineDropdownGap);
				DrawInlineDriveModeDropdown(rowH, descriptor, entryName);
			}

			GUILayout.Space(RenderersStripInnerPad);
			DrawRenderersStripHairline();
		}





		internal bool IsBlendshapeDisplayModeLockedToDiscrete(
			RigSetupChannelDescriptor descriptor, string entryName)
		{
			var library = descriptor.LibraryView;
			if (library == null) return false;
			if (string.IsNullOrEmpty(entryName)) return false;
			return library.TryGetRecipeShape(entryName, out var shape)
				&& shape == RecipeShape.ComponentsOnly;
		}





		internal RigSetupBlendshapeDisplayMode EffectiveBlendshapeDisplayMode(
			RigSetupChannelDescriptor descriptor, string entryName)
		{
			return IsBlendshapeDisplayModeLockedToDiscrete(descriptor, entryName)
				? RigSetupBlendshapeDisplayMode.Discrete
				: BlendshapeDisplayMode;
		}






		internal bool IsRigDriveMirrorLocked(
			RigSetupChannelDescriptor descriptor, string entryName)
		{
			return IsBlendshapeDisplayModeLockedToDiscrete(descriptor, entryName);
		}




		internal RigSetupRigDriveMode EffectiveRigDriveMode(
			RigSetupChannelDescriptor descriptor, string entryName)
		{
			return RigDriveMode == RigSetupRigDriveMode.Mirror
				&& IsRigDriveMirrorLocked(descriptor, entryName)
					? RigSetupRigDriveMode.Drive
					: RigDriveMode;
		}

		private void DrawRenderersStripHairline()
		{
			Rect r = GUILayoutUtility.GetRect(0f, 1f,
				GUILayout.ExpandWidth(true), GUILayout.Height(1f));
			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(r, FaceCueEditorDrawers.TitleHairlineColor);
		}

		private void DrawInlineDisplayModeDropdown(float rowH,
			RigSetupChannelDescriptor descriptor, string entryName)
		{
			if (IsInComponentAllBlendshapes(entryName))
			{
				DrawComponentAllBlendshapesBackButton(rowH);
				return;
			}

			bool locked = IsBlendshapeDisplayModeLockedToDiscrete(descriptor, entryName);
			using (new EditorGUI.DisabledScope(_brain == null || locked))
			{
				int modeIdx = locked ? 0 : Mathf.Clamp(_blendshapeDisplayMode, 0, 1);
				string label = modeIdx == 0 ? "Discrete" : "All Sliders";
				string tooltip = locked
					? "Locked to Discrete. Recipes with library-declared components have no All Sliders view."
					: "How the right pane lists shapes.\n\n"
					  + "Discrete: a row per component, add shapes through the picker.\n"
					  + "All Sliders: every blendshape as a slider, where setting a weight to 0 removes it.";
				DrawVerticallyCenteredDropdown(rowH, label, tooltip, ShowDisplayModeMenu);
			}
		}

		private void DrawInlineDriveModeDropdown(float rowH,
			RigSetupChannelDescriptor descriptor, string entryName)
		{
			bool lockMirror = IsRigDriveMirrorLocked(descriptor, entryName);
			bool lockToDrive = IsAuthorDriveAnimatedActive;
			bool composerHoldsSlot = RigWriteCoordinator.Current != null
				&& !ReferenceEquals(RigWriteCoordinator.Current, this);
			bool previewsBlocked = PreviewsBlocked;
			using (new EditorGUI.DisabledScope(_brain == null || lockToDrive || composerHoldsSlot || previewsBlocked))
			{
				int effectiveIdx = lockToDrive
					? (int)RigSetupRigDriveMode.Drive
					: Mathf.Clamp((int)EffectiveRigDriveMode(descriptor, entryName), 0, 2);
				string label = effectiveIdx == 0 ? "Off" : effectiveIdx == 1 ? "Drive" : "Mirror";
				string tooltip = "How this channel writes to the rig.\n\n"
					+ "Off: do nothing.\n"
					+ "Drive: continuously write the authored values onto the renderer.\n"
					+ "Mirror: drive, and also capture edits you make on the renderer back into the entry."
					+ (lockMirror
						? "\n\nMirror is hidden on recipes with library-declared components, where it can't tell which component a captured edit belongs to. Use Drive and edit through the picker."
						: "")
					+ (lockToDrive
						? "\n\nLocked while Author Drive's Animated playback is running, since it owns the recipe's blendshapes during the sweep. Flip Author Drive back to Hold or stop the playback to regain access."
						: "")
					+ (composerHoldsSlot
						? "\n\nYielded to another tool currently driving the rig (e.g. the clip composer preview). Stop the other tool to resume Drive."
						: "")
					+ (previewsBlocked
						? "\n\nLocked while a Timeline or Animation window preview is running. Turn off Preview in that window to drive here again."
						: "");
				DrawVerticallyCenteredDropdown(rowH, label, tooltip,
					anchor => ShowDriveModeMenu(anchor, lockMirror));
			}
		}

		private void DrawVerticallyCenteredDropdown(float rowH, string label, string tooltip,
			Action<Rect> onClick)
		{
			Rect slot = GUILayoutUtility.GetRect(
				RenderersInlineDropdownWidth, rowH,
				GUILayout.Width(RenderersInlineDropdownWidth),
				GUILayout.Height(rowH));
			float yOffset = (rowH - RenderersInlineDropdownHeight) * 0.5f - InlineDropdownChromeNudge;
			Rect picker = new Rect(slot.x, slot.y + yOffset,
				RenderersInlineDropdownWidth, RenderersInlineDropdownHeight);
			FaceCueEditorDrawers.GutterPicker(picker, label, tooltip, onClick);
		}







		private float DrawPreviewBarNumberField(float rowH, string label, string tooltip,
			float value, float gap, float labelWidth, float fieldWidth, out bool changed)
		{




			float slotWidth = gap + labelWidth + gap + fieldWidth;
			Rect slot = GUILayoutUtility.GetRect(
				slotWidth, rowH,
				GUILayout.Width(slotWidth),
				GUILayout.Height(rowH));

			float yOffset = (rowH - RenderersInlineDropdownHeight) * 0.5f - InlineDropdownChromeNudge;

			Rect labelRect = new Rect(slot.x + gap, slot.y + yOffset,
				labelWidth, RenderersInlineDropdownHeight);
			Rect fieldRect = new Rect(slot.x + gap + labelWidth + gap, slot.y + yOffset,
				fieldWidth, RenderersInlineDropdownHeight);

			bool enabled = GUI.enabled;

			if (_previewBarFieldLabelStyle == null)
			{



				_previewBarFieldLabelStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			_previewBarFieldLabelStyle.fontSize = FaceCueEditorDrawers.GutterPickerLabelFontSize;
			_previewBarFieldLabelStyle.normal.textColor = enabled
				? FaceCueEditorDrawers.GutterPickerLabel
				: FaceCueEditorDrawers.DisabledText;

			GUI.Label(labelRect, new GUIContent(label, tooltip), _previewBarFieldLabelStyle);





			Rect chrome = new Rect(fieldRect.x, fieldRect.y + 2f,
				fieldRect.width, Mathf.Max(0f, fieldRect.height - 3f));

			if (Event.current.type == EventType.Repaint)
			{
				int radius = Mathf.Max(0, FaceCueEditorDrawers.GutterPickerCornerRadius);
				FaceCueRoundedRect.DrawRoundedRect(chrome,
					FaceCueEditorDrawers.GutterPickerBackground, radius);

				float thickness = FaceCueEditorDrawers.GutterPickerBorderThickness;
				Color border = FaceCueEditorDrawers.GutterPickerBorder;
				if (thickness > 0f && border.a > 0f)
				{
					FaceCueRoundedRect.DrawRoundedRect(chrome, border, radius);
					Rect inner = new Rect(chrome.x + thickness, chrome.y + thickness,
						chrome.width - 2f * thickness, chrome.height - 2f * thickness);
					FaceCueRoundedRect.DrawRoundedRect(inner,
						FaceCueEditorDrawers.GutterPickerBackground,
						Mathf.Max(0, radius - Mathf.RoundToInt(thickness)));
				}
			}



			if (_previewBarNumberFieldStyle == null)
			{
				_previewBarNumberFieldStyle = new GUIStyle(EditorStyles.numberField)
				{
					alignment = TextAnchor.MiddleCenter,
					border = new RectOffset(0, 0, 0, 0),
					margin = new RectOffset(0, 0, 0, 0),
					padding = new RectOffset(2, 2, 0, 0),
				};
				_previewBarNumberFieldStyle.normal.background = null;
				_previewBarNumberFieldStyle.hover.background = null;
				_previewBarNumberFieldStyle.active.background = null;
				_previewBarNumberFieldStyle.focused.background = null;
			}
			_previewBarNumberFieldStyle.fontSize = FaceCueEditorDrawers.GutterPickerLabelFontSize;

			Color text = enabled
				? FaceCueEditorDrawers.GutterPickerLabel
				: FaceCueEditorDrawers.DisabledText;
			_previewBarNumberFieldStyle.normal.textColor = text;
			_previewBarNumberFieldStyle.hover.textColor = text;
			_previewBarNumberFieldStyle.active.textColor = text;
			_previewBarNumberFieldStyle.focused.textColor = text;

			EditorGUI.BeginChangeCheck();
			float next = EditorGUI.FloatField(chrome, value, _previewBarNumberFieldStyle);
			changed = EditorGUI.EndChangeCheck();
			return next;
		}

		private static GUIStyle _previewBarFieldLabelStyle;
		private static GUIStyle _previewBarNumberFieldStyle;

		private float MeasureRenderersChipFlowHeight(RendererGroupRaw[] groups, float availableRightWidth)
		{
			float chromeReservation = 32f
				+ 2f * (RenderersInlineDropdownWidth + RenderersInlineDropdownGap);
			float available = Mathf.Max(120f, availableRightWidth - chromeReservation);

			var labelStyle = RenderersChipLabelStyle();
			int rowCount = 0;
			float rowWidth = 0f;
			for (int g = 0; g < groups.Length; g++)
			{
				if (string.IsNullOrEmpty(groups[g].id)) continue;
				float labelW = labelStyle.CalcSize(new GUIContent(groups[g].id)).x;
				float chipW = RenderersChipInnerHorizontalPad
					+ RenderersDotSize + RenderersChipDotLabelGap
					+ labelW + RenderersChipInnerHorizontalPad;
				if (rowCount == 0)
				{
					rowCount = 1;
					rowWidth = chipW;
				}
				else
				{
					float prospective = rowWidth + RenderersChipGap + chipW;
					if (prospective <= available)
					{
						rowWidth = prospective;
					}
					else
					{
						rowCount++;
						rowWidth = chipW;
					}
				}
			}
			if (rowCount == 0) return 0f;
			return rowCount * RenderersChipHeight
				+ Mathf.Max(0, rowCount - 1) * RenderersRowVerticalGap;
		}

		private void DrawRenderersChipFlow(IRigMapModel model, RendererGroupRaw[] groups,
			RigSetupChannelDescriptor descriptor, float availableRightWidth)
		{




			float chromeReservation = 32f
				+ 2f * (RenderersInlineDropdownWidth + RenderersInlineDropdownGap);
			float available = Mathf.Max(120f, availableRightWidth - chromeReservation);

			var activeIds = descriptor.GetActiveRendererGroupIds?.Invoke();
			bool useDefaults = activeIds == null || activeIds.Length == 0;
			var activeSet = new HashSet<string>(StringComparer.Ordinal);
			if (!useDefaults)
				for (int i = 0; i < activeIds.Length; i++)
					if (!string.IsNullOrEmpty(activeIds[i])) activeSet.Add(activeIds[i]);

			var labelStyle = RenderersChipLabelStyle();
			var measured = new List<(int idx, float width)>();
			for (int g = 0; g < groups.Length; g++)
			{
				if (string.IsNullOrEmpty(groups[g].id)) continue;
				float labelW = labelStyle.CalcSize(new GUIContent(groups[g].id)).x;
				float chipW = RenderersChipInnerHorizontalPad
					+ RenderersDotSize + RenderersChipDotLabelGap
					+ labelW + RenderersChipInnerHorizontalPad;
				measured.Add((g, chipW));
			}
			if (measured.Count == 0) return;


			var rows = new List<List<(int idx, float width)>>();
			var current = new List<(int idx, float width)>();
			float currentRowWidth = 0f;
			for (int i = 0; i < measured.Count; i++)
			{
				float chipW = measured[i].width;
				float prospective = current.Count == 0
					? chipW
					: currentRowWidth + RenderersChipGap + chipW;
				if (prospective <= available || current.Count == 0)
				{
					if (current.Count > 0) currentRowWidth += RenderersChipGap;
					current.Add(measured[i]);
					currentRowWidth += chipW;
				}
				else
				{
					rows.Add(current);
					current = new List<(int idx, float width)> { measured[i] };
					currentRowWidth = chipW;
				}
			}
			if (current.Count > 0) rows.Add(current);

			for (int r = 0; r < rows.Count; r++)
			{
				if (r > 0) GUILayout.Space(RenderersRowVerticalGap);
				DrawRenderersChipRow(model, descriptor, groups, rows[r], available, useDefaults, activeSet);
			}
		}

		private void DrawRenderersChipRow(IRigMapModel model, RigSetupChannelDescriptor descriptor,
			RendererGroupRaw[] groups, List<(int idx, float width)> row, float available,
			bool useDefaults, HashSet<string> activeSet)
		{
			using (new EditorGUILayout.HorizontalScope())
			{



				GUILayout.FlexibleSpace();
				for (int i = 0; i < row.Count; i++)
				{
					DrawRenderersChip(model, descriptor, groups, row[i].idx, row[i].width, useDefaults, activeSet);
					GUILayout.FlexibleSpace();
				}
			}
		}

		private void DrawRenderersChip(IRigMapModel model, RigSetupChannelDescriptor descriptor,
			RendererGroupRaw[] groups, int groupIdx, float chipWidth,
			bool useDefaults, HashSet<string> activeSet)
		{
			var group = groups[groupIdx];
			bool isActive = group.locked
				? group.defaultOn
				: (useDefaults ? group.defaultOn : activeSet.Contains(group.id));

			Color accent = SharedRendererGroupAccent;
			if (!string.IsNullOrEmpty(group.color)
				&& ResolvedRendererGroups.TryParseColor(group.color, out var parsed))
				accent = parsed;

			var vitality = GetRendererGroupVitality(model);
			RigSetupPresenceState groupState = groupIdx < vitality.Length
				? vitality[groupIdx]
				: RigSetupPresenceState.Unassigned;

			Rect chipRect = GUILayoutUtility.GetRect(chipWidth, RenderersChipHeight,
				GUILayout.Width(chipWidth), GUILayout.Height(RenderersChipHeight));

			Rect dotRect = new Rect(
				chipRect.x + RenderersChipInnerHorizontalPad,
				chipRect.y + (chipRect.height - RenderersDotSize) * 0.5f,
				RenderersDotSize, RenderersDotSize);
			Rect labelRect = new Rect(
				dotRect.xMax + RenderersChipDotLabelGap,
				chipRect.y,
				chipRect.xMax - RenderersChipInnerHorizontalPad - dotRect.xMax - RenderersChipDotLabelGap,
				chipRect.height);

			if (Event.current.type == EventType.Repaint)
			{


				Color shown = accent;
				if (!isActive) shown.a *= 0.45f;
				RigSetupDotPainter.Draw(dotRect, PresenceDotStyle(groupState), shown);

				var labelStyle = RenderersChipLabelStyle();
				Color saved = labelStyle.normal.textColor;
				Color textColor = FaceCueEditorDrawers.Themer.TextColor;

				textColor = Color.Lerp(textColor, Color.white, 0.15f);
				if (!isActive) textColor.a *= 0.55f;
				labelStyle.normal.textColor = textColor;
				GUI.Label(labelRect, group.id, labelStyle);
				labelStyle.normal.textColor = saved;
			}


			if (Event.current.type == EventType.Repaint
				&& chipRect.Contains(Event.current.mousePosition))
				RequestRendererGroupChipTooltip(chipRect, _windowRect, model, groupIdx, accent,
					isActive, descriptor.ChannelLabel);






			EditorGUIUtility.AddCursorRect(dotRect, MouseCursor.Link);
			if (Event.current.type == EventType.MouseDown
				&& Event.current.button == 0
				&& dotRect.Contains(Event.current.mousePosition))
			{
				int captured = groupIdx;
				IRigMapModel capturedModel = model;
				ShowColorPickerForGroup(accent,
					c => ApplyRendererGroupColor(capturedModel, captured, c));
				Event.current.Use();
			}





			EditorGUIUtility.AddCursorRect(labelRect, MouseCursor.Link);
			if (Event.current.type == EventType.MouseDown
				&& Event.current.button == 0
				&& labelRect.Contains(Event.current.mousePosition))
			{
				SelectRenderersForGroup(group);
				Event.current.Use();
			}
		}

		private void SelectRenderersForGroup(RendererGroupRaw group)
		{
			if (string.IsNullOrEmpty(group.pattern)) return;
			Regex rx;
			try { rx = new Regex(group.pattern, RegexOptions.IgnoreCase); }
			catch { return; }

			var smrs = AllSmrsForBrain();
			var matched = new List<UnityEngine.Object>();
			for (int i = 0; i < smrs.Count; i++)
			{
				if (smrs[i] == null) continue;
				if (!rx.IsMatch(smrs[i].name)) continue;
				matched.Add(smrs[i].gameObject);
			}
			if (matched.Count == 0) return;
			Selection.objects = matched.ToArray();
			EditorGUIUtility.PingObject(matched[0]);
		}



		private void SelectRenderersByName(string smrName)
		{
			if (string.IsNullOrEmpty(smrName)) return;
			var smrs = AllSmrsForBrain();
			var matched = new List<UnityEngine.Object>();
			for (int i = 0; i < smrs.Count; i++)
			{
				if (smrs[i] == null) continue;
				if (!string.Equals(smrs[i].name, smrName, StringComparison.Ordinal)) continue;
				matched.Add(smrs[i].gameObject);
			}
			if (matched.Count == 0) return;
			Selection.objects = matched.ToArray();
			EditorGUIUtility.PingObject(matched[0]);
		}





		private const float MatchRowIconSize = 16f;
		private const float MatchRowGap = 4f;


		private static Rect CenteredSquare(Rect row, float x, float side)
			=> new Rect(x, row.y + (row.height - side) * 0.5f, side, side);

		[NonSerialized] private static GUIStyle _matchRowNameStyle;

		private static GUIStyle MatchRowNameStyle()
		{
			if (_matchRowNameStyle == null)
				_matchRowNameStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					alignment = TextAnchor.MiddleLeft,
					padding = new RectOffset(0, 0, 0, 0),
				};
			return _matchRowNameStyle;
		}

		private static readonly GUIContent RemoveSmrContent = new GUIContent(string.Empty,
			"Remove this renderer from the group. The pattern is rewritten to match only the renderers that remain.");

		[NonSerialized] private static Texture _smrRowIcon;
		[NonSerialized] private static Texture2D _trashIcon;
		[NonSerialized] private static bool _matchRowIconsResolved;

		private static void ResolveMatchRowIcons()
		{
			if (_matchRowIconsResolved) return;
			_matchRowIconsResolved = true;
			_smrRowIcon = EditorGUIUtility.IconContent("SkinnedMeshRenderer Icon")?.image;
			_trashIcon = EditorGUIUtility.IconContent("TreeEditor.Trash")?.image as Texture2D;
		}

		private static Texture2D TrashIcon()
		{
			ResolveMatchRowIcons();
			return _trashIcon;
		}

		private static void DrawSmrRowIcon(Rect slot)
		{
			ResolveMatchRowIcons();
			if (_smrRowIcon == null || Event.current.type != EventType.Repaint) return;
			GUI.DrawTexture(slot, _smrRowIcon, ScaleMode.ScaleToFit);
		}



		private void DrawClickableSmrName(Rect rect, string display, string smrName)
		{
			GUI.Label(rect, new GUIContent(display, "Select this renderer in the Hierarchy"),
				MatchRowNameStyle());

			EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);
			if (Event.current.type == EventType.MouseDown
				&& Event.current.button == 0
				&& rect.Contains(Event.current.mousePosition))
			{
				SelectRenderersByName(smrName);
				Event.current.Use();
			}
		}

		private void DrawClickableSmrName(string display, string smrName, GUIStyle style)
		{
			EditorGUILayout.LabelField(
				new GUIContent(display, "Select this renderer in the Hierarchy"),
				style, GUILayout.MinWidth(0f), GUILayout.ExpandWidth(true));

			Rect r = GUILayoutUtility.GetLastRect();
			EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);
			if (Event.current.type == EventType.MouseDown
				&& Event.current.button == 0
				&& r.Contains(Event.current.mousePosition))
			{
				SelectRenderersByName(smrName);
				Event.current.Use();
			}
		}

		private void ApplyRendererGroupColor(IRigMapModel model, int groupIdx, Color color)
		{
			if (model == null || !model.IsLoaded) return;
			var groups = model.GetRendererGroups();
			if (groupIdx < 0 || groupIdx >= groups.Length) return;

			string hex = ResolvedRendererGroups.FormatColor(color);
			if (string.Equals(groups[groupIdx].color, hex, StringComparison.Ordinal)) return;

			model.SetRendererGroupField(groupIdx, RendererGroupField.Color, hex,
				"Edit Renderer Group Color");
		}

		[NonSerialized] private GUIStyle _renderersChipLabelStyle;
		private GUIStyle RenderersChipLabelStyle()
		{
			if (_renderersChipLabelStyle == null)
			{
				_renderersChipLabelStyle = new GUIStyle(EditorStyles.boldLabel)
				{
					alignment = TextAnchor.MiddleLeft,
					fontSize = RenderersChipLabelFontSize,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			return _renderersChipLabelStyle;
		}





		[NonSerialized] private static System.Reflection.MethodInfo _colorPickerShow;
		[NonSerialized] private static bool _colorPickerShowResolved;
		[NonSerialized] private static int _colorPickerShowArgCount;

		private static void ShowColorPickerForGroup(Color initial, Action<Color> onChanged)
		{
			if (!_colorPickerShowResolved)
			{
				_colorPickerShowResolved = true;
				try
				{
					var asm = typeof(UnityEditor.EditorWindow).Assembly;
					var pickerType = asm.GetType("UnityEditor.ColorPicker");
					if (pickerType != null)
					{



						foreach (var m in pickerType.GetMethods(
							System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
						{
							if (m.Name != "Show") continue;
							var ps = m.GetParameters();
							if (ps.Length < 4 || ps[0].ParameterType != typeof(Action<Color>)) continue;
							if (ps[1].ParameterType != typeof(Color)) continue;
							_colorPickerShow = m;
							_colorPickerShowArgCount = ps.Length;
							break;
						}
					}
				}
				catch { _colorPickerShow = null; }
			}
			if (_colorPickerShow == null) return;
			try
			{

				var args = new object[_colorPickerShowArgCount];
				args[0] = onChanged;
				args[1] = initial;
				args[2] = true;
				args[3] = false;
				for (int i = 4; i < args.Length; i++) args[i] = false;
				_colorPickerShow.Invoke(null, args);
			}
			catch {  }
		}




		private const float UnifiedToPerSideToggleWidth = 22f;







		private void DrawUnifiedToPerSideToggle(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int flatComponentIdx)
		{
			var rmm = model as RigMapModel;
			if (rmm == null || !rmm.IsLoaded) return;
			if (recipeIdx < 0 || recipeIdx >= rmm.EntryCount) return;

			string recipeName = rmm.GetEntryName(recipeIdx);
			if (string.IsNullOrEmpty(recipeName)) return;

			if (descriptor.LibraryView == null) return;



			if (!rmm.TryResolveFlatComponent(recipeIdx, flatComponentIdx, out int compIdx, out _)
				|| ResolveEffectiveModeLock(descriptor.LibraryView, recipeName, rmm, recipeIdx, compIdx)
					!= RecipeModeLock.Unlocked) return;
			if (rmm.IsEntryPerSideAtFlat(recipeIdx, flatComponentIdx)) return;

			int capRecipe = recipeIdx;
			int capFlat = flatComponentIdx;
			RigMapModel capModel = rmm;

			Rect toggleRect = GUILayoutUtility.GetRect(
				UnifiedToPerSideToggleWidth, UnifiedToPerSideToggleWidth,
				GUILayout.Width(UnifiedToPerSideToggleWidth),
				GUILayout.Height(UnifiedToPerSideToggleWidth));



			FaceCueEditorDrawers.SquareButton(toggleRect,
				new GUIContent(string.Empty,
					"Flip this entry to per-side. The current pattern carries over to the " +
					"left side, and the right side starts empty for you to author."),
				() =>
				{



					EditorApplication.delayCall += () =>
					{
						capModel.SetEntryModeAtFlat(capRecipe, capFlat, perSide: true);
						Repaint();
					};
				},
				overrideSize: UnifiedToPerSideToggleWidth,
				verticalGutter: 0f);
			FaceCueEditorDrawers.DrawEditorIcon(toggleRect,
				FaceCueEditorDrawers.LoadEditorIcon("per-side"),
				FaceCueEditorDrawers.ButtonLabelColor,
				chromeSize: UnifiedToPerSideToggleWidth);

			GUILayout.Space(4f);
		}










		internal void DrawComponentRowEditable(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, string entryName, int componentIdx)
		{






			var rigMapModelForPip = model as RigMapModel;
			int capRecipeForPip = entryIdx;
			int capFlatCompForPip = componentIdx;
			if (model == null) return;
			var comp = model.GetComponent(entryIdx, componentIdx);
			int capturedComponent = componentIdx;
			int capturedEntry = entryIdx;
			var capturedShape = comp.Shape;
			string[] capturedPinsForPicker = comp.Pins != null && comp.Pins.Length > 0
				? comp.Pins : Array.Empty<string>();
			float capturedWeight = comp.Weight;
			IRigMapModel capturedModel = model;
			RigSetupChannelDescriptor capturedDescriptor = descriptor;
			string capturedEntryName = entryName;
			string undoLabel = "Edit " + CapitalizeEntryNoun(descriptor) + " Weight";

			Rect hiTop = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(SpeechRowElementHeight)))
				{


					if (rigMapModelForPip != null
						&& rigMapModelForPip.TryResolveFlatComponent(capturedEntry, capturedComponent,
							out int rehomeSlot, out int rehomeEntry))
						DrawBindRehomeHandle(rigMapModelForPip, capturedDescriptor, capturedEntry,
							capturedEntryName, rehomeSlot, rehomeEntry, capturedShape,
							SpeechRowElementHeight);



					DrawUnifiedToPerSideToggle(capturedModel, capturedDescriptor, capturedEntry, capturedComponent);






					Rect pencilRect = GUILayoutUtility.GetRect(
						SpeechRowActionButtonSize, SpeechRowActionButtonSize,
						GUILayout.Width(SpeechRowActionButtonSize),
						GUILayout.Height(SpeechRowActionButtonSize));
					using (new EditorGUI.DisabledScope(_brain == null))
					{
						FaceCueEditorDrawers.SquareButton(pencilRect,
							new GUIContent("✎",
								_brain == null
									? "Bind a brain to enumerate blendshapes for the picker."
									: "Swap this blendshape via the picker."),
							() =>
							{
								Rect screen = new Rect(GUIUtility.GUIToScreenPoint(pencilRect.position), pencilRect.size);
								RigSetupBlendshapePicker.ShowSwap(screen, this,
									capturedModel, capturedDescriptor,
									capturedEntry, capturedEntryName,
									capturedComponent,
									capturedShape, capturedPinsForPicker, capturedWeight);
							},
							overrideSize: SpeechRowActionButtonSize,
							verticalGutter: 0f);
					}

					GUILayout.Space(4f);





					bool emptyShape = string.IsNullOrEmpty(comp.Shape);
					string rowLabel = emptyShape
						? (string.IsNullOrEmpty(comp.Label) ? "(Unmapped)" : comp.Label + " (Unmapped)")
						: comp.Shape;
					string rowTooltip = emptyShape
						? (string.IsNullOrEmpty(comp.Label)
							? "No blendshape bound. Click ✎ to bind a blendshape."
							: comp.Label + ": no blendshape bound. Click ✎ to bind a blendshape.")
						: "Blendshape name. Resolved against active renderer groups by exact match.";
					var rowLabelStyle = SpeechPatternLabelStyle;
					Color savedRowLabelColor = rowLabelStyle.normal.textColor;
					FontStyle savedRowLabelFont = rowLabelStyle.fontStyle;
					if (emptyShape)
					{

						rowLabelStyle.normal.textColor = FaceCueEditorDrawers.Themer.FaceCueUnassignedHighlight;
						rowLabelStyle.fontStyle = FontStyle.Bold;
					}
					EditorGUILayout.LabelField(
						new GUIContent(rowLabel, rowTooltip),
						rowLabelStyle,
						GUILayout.MinWidth(SpeechRowPatternLabelMinWidth),
						GUILayout.ExpandWidth(true),
						GUILayout.Height(SpeechRowElementHeight));
					rowLabelStyle.normal.textColor = savedRowLabelColor;
					rowLabelStyle.fontStyle = savedRowLabelFont;









					DrawComponentRowPresenceDots(model,
						model.GetComponentShapes(capturedEntry, capturedComponent));

					GUILayout.Space(6f);

					DrawComponentRowPinDropdown(model, descriptor, capturedEntry, capturedComponent,
						comp.Pins, comp.Shape);







					if (rigMapModelForPip == null)
						GUILayout.Space(8f);






					if (rigMapModelForPip != null)
					{
						float pipSize = FaceCueEditorDrawers.RegionPipSize;
						float padL = FaceCueEditorDrawers.RegionPipSpacerEntryRowLeft;
						float padR = FaceCueEditorDrawers.RegionPipSpacerEntryRowRight;
						GUILayout.Space(padL);
						Rect slot = GUILayoutUtility.GetRect(pipSize, SpeechRowElementHeight,
							GUILayout.Width(pipSize), GUILayout.Height(SpeechRowElementHeight));
						Rect pipRect = new Rect(slot.x,
							slot.y + (slot.height - pipSize) * 0.5f,
							pipSize, pipSize);
						DrawEntryRegionPipAtFlat(pipRect, rigMapModelForPip,
							capRecipeForPip, capFlatCompForPip);
						GUILayout.Space(padR);
					}




					int entry = capturedEntry;
					int component = capturedComponent;
					IRigMapModel weightModel = capturedModel;
					string weightLabel = undoLabel;
					Rect sliderRect = GUILayoutUtility.GetRect(
						SpeechRowSliderWidth, SpeechRowElementHeight,
						GUILayout.Width(SpeechRowSliderWidth),
						GUILayout.Height(SpeechRowElementHeight));
					float prevLabelWidth = EditorGUIUtility.labelWidth;
					EditorGUIUtility.labelWidth = SpeechRowWeightLabelWidth;
					try
					{
						if (rigMapModelForPip != null
						    && rigMapModelForPip.TryResolveFlatComponent(entry, component, out int pinSlot, out _)
						    && TryGetRowPinnedWeight(capturedDescriptor.LibraryView, rigMapModelForPip, entry, pinSlot,
							    out float pinnedWeight))
							DrawPinnedWeight(sliderRect, pinnedWeight);
						else
							FaceCueEditorDrawers.Field<float>(sliderRect,
								"Weight",
								() => weightModel.GetComponent(entry, component).Weight,
								v => EditRowWeightDuringDrag(weightModel, entry, component, v, weightLabel),
								FieldTier.None,
								tooltip: "Weight applied to this blendshape when the entry is active.",
								rangeMin: 0f, rangeMax: 1f,
								sliderValueWidthOverride: SpeechRowWeightValueWidth);
					}
					finally
					{
						EditorGUIUtility.labelWidth = prevLabelWidth;
					}

					GUILayout.Space(4f);


					Rect trashRect = GUILayoutUtility.GetRect(
						SpeechRowActionButtonSize, SpeechRowActionButtonSize,
						GUILayout.Width(SpeechRowActionButtonSize),
						GUILayout.Height(SpeechRowActionButtonSize));
					FaceCueEditorDrawers.SquareButton(trashRect,
						new GUIContent("✖", "Remove this blendshape mapping."),
						() =>
						{
							capturedModel?.RemoveComponent(capturedEntry, capturedComponent);
							GUIUtility.ExitGUI();
						},
						overrideSize: SpeechRowActionButtonSize,
						verticalGutter: 0f);
				}
			});

			Rect hiBot = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			Rect rowRect = new Rect(hiTop.x, hiTop.y, hiTop.width, hiBot.y - hiTop.y);


			if (string.IsNullOrEmpty(capturedShape) && Event.current.type == EventType.Repaint)
			{
				float uRadius = FaceCueEditorDrawers.Themer.FaceCueNewEntryHighlightRadius;
				DrawRoundedRectOutline(rowRect, FaceCueEditorDrawers.Themer.FaceCueUnassignedHighlight, 2f,
					new Vector4(uRadius, uRadius, uRadius, uRadius));
			}

			if (rigMapModelForPip != null
				&& rigMapModelForPip.TryResolveFlatComponent(capRecipeForPip, capFlatCompForPip,
					out int hiSlot, out int hiEntry))
			{
				DrawNewEntryHighlight(rowRect, capturedEntryName, hiSlot, hiEntry, capturedShape);
				HandleEntryRowContextClick(rowRect, rigMapModelForPip, capturedDescriptor,
					capRecipeForPip, capturedEntryName, hiSlot, hiEntry);
				DrawCutSourceOverlay(rowRect, rigMapModelForPip, capRecipeForPip, hiSlot, hiEntry);
			}
		}





		internal void DrawComponentRowPresenceDots(IRigMapModel model, string pattern)
			=> DrawComponentRowPresenceDots(model,
				string.IsNullOrEmpty(pattern) ? Array.Empty<string>() : new[] { pattern });



		internal void DrawComponentRowPresenceDots(IRigMapModel model, IReadOnlyList<string> shapes)
		{
			var groups = model?.GetRendererGroups();
			if (groups == null || groups.Length == 0) return;



			int dotCount = 0;
			for (int g = 0; g < groups.Length; g++)
				if (!string.IsNullOrEmpty(groups[g].id)) dotCount++;
			if (dotCount == 0) return;



			var states = GetPresenceStatesForShapes(model, shapes);


			string tooltipShape = string.Empty;
			if (shapes != null)
				for (int s2 = 0; s2 < shapes.Count; s2++)
					if (!string.IsNullOrEmpty(shapes[s2])) { tooltipShape = shapes[s2]; break; }

			float totalWidth = dotCount * SpeechRowPresenceDotSize
				+ (dotCount - 1) * SpeechRowPresenceDotGap;
			Rect strip = GUILayoutUtility.GetRect(totalWidth, SpeechRowElementHeight,
				GUILayout.Width(totalWidth), GUILayout.Height(SpeechRowElementHeight));

			float yCenter = strip.y + (strip.height - SpeechRowPresenceDotSize) * 0.5f;
			float x = strip.x;
			for (int g = 0; g < groups.Length; g++)
			{
				var group = groups[g];
				if (string.IsNullOrEmpty(group.id)) continue;

				RigSetupPresenceState state = g < states.Length ? states[g] : RigSetupPresenceState.Absent;
				Rect dotRect = new Rect(x, yCenter,
					SpeechRowPresenceDotSize, SpeechRowPresenceDotSize);

				if (Event.current.type == EventType.Repaint)
				{
					Color accent = SharedRendererGroupAccent;
					if (!string.IsNullOrEmpty(group.color)
						&& ResolvedRendererGroups.TryParseColor(group.color, out var parsed))
						accent = parsed;
					RigSetupDotPainter.Draw(dotRect, PresenceDotStyle(state), accent);



					if (dotRect.Contains(Event.current.mousePosition))
						RequestPresenceDotTooltip(dotRect, _windowRect, model, tooltipShape, g, accent);
				}

				x += SpeechRowPresenceDotSize + SpeechRowPresenceDotGap;
			}
		}





		internal void DrawComponentRowPinDropdown(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, int componentIdx,
			string[] currentPins, string pattern)
		{
			string badge = ComputePinBadgeText(model, descriptor, currentPins, pattern);
			string tooltip = ComputePinBadgeTooltip(model, descriptor, currentPins, pattern);




			bool pinnable = CountDeclaredRendererGroups(model) > 1;
			if (!pinnable)
				tooltip = "Renderer pin. Declare two or more renderer groups to target specific renderers.";

			Rect rect = GUILayoutUtility.GetRect(
				SpeechRowPinColumnMinWidth, SpeechRowElementHeight,
				GUILayout.Width(SpeechRowPinColumnWidth),
				GUILayout.Height(SpeechRowElementHeight));

			int capturedEntry = entryIdx;
			int capturedComponent = componentIdx;
			IRigMapModel capturedModel = model;
			RigSetupChannelDescriptor capturedDescriptor = descriptor;
			string capturedPattern = pattern;
			using (new EditorGUI.DisabledScope(!pinnable))
			{
				FaceCueEditorDrawers.Button(rect,
					new GUIContent(badge, tooltip),
					() => OpenPinDropdownAt(capturedModel, capturedDescriptor, rect, capturedEntry, capturedComponent, capturedPattern),
					horizontalIndent: 0f,
					height: SpeechRowElementHeight, verticalGutter: 0f);
			}
		}

		private static int CountDeclaredRendererGroups(IRigMapModel model)
		{
			var groups = model?.GetRendererGroups();
			if (groups == null) return 0;
			int n = 0;
			for (int i = 0; i < groups.Length; i++)
				if (!string.IsNullOrEmpty(groups[i].id)) n++;
			return n;
		}

		private void OpenPinDropdownAt(IRigMapModel model, RigSetupChannelDescriptor descriptor,
			Rect anchor, int entryIdx, int componentIdx, string pattern)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			var entries = BuildPinDropdownEntries(model, descriptor, pattern);
			if (entries.Count == 0) return;

			string[] current = model.GetComponent(entryIdx, componentIdx).Pins;
			int capturedEntry = entryIdx;
			int capturedComponent = componentIdx;
			IRigMapModel capturedModel = model;
			RigSetupMultiPinDropdown.Show(screen, entries, current,
				newPins => capturedModel?.SetComponentPins(capturedEntry, capturedComponent, newPins));
		}





		private List<RigSetupMultiPinDropdown.Entry> BuildPinDropdownEntries(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, string pattern)
		{
			var result = new List<RigSetupMultiPinDropdown.Entry>();
			var groups = model?.GetRendererGroups();
			if (groups == null || groups.Length == 0) return result;

			var activeIds = descriptor.GetActiveRendererGroupIds?.Invoke();
			bool useDefaults = activeIds == null || activeIds.Length == 0;
			var activeSet = new HashSet<string>(StringComparer.Ordinal);
			if (!useDefaults)
				for (int i = 0; i < activeIds.Length; i++)
					if (!string.IsNullOrEmpty(activeIds[i])) activeSet.Add(activeIds[i]);

			Color sharedAccent = SharedRendererGroupAccent;

			var states = GetPresenceStatesForShape(model, pattern);

			for (int g = 0; g < groups.Length; g++)
			{
				var group = groups[g];
				if (string.IsNullOrEmpty(group.id)) continue;

				bool isActive = group.locked
					? group.defaultOn
					: (useDefaults ? group.defaultOn : activeSet.Contains(group.id));

				Color accent = sharedAccent;
				if (!string.IsNullOrEmpty(group.color)
					&& ResolvedRendererGroups.TryParseColor(group.color, out var parsed))
					accent = parsed;

				result.Add(new RigSetupMultiPinDropdown.Entry
				{
					Id = group.id,
					Label = group.id,
					IsActive = isActive,
					AccentColor = accent,
					DotStyle = PresenceDotStyle(g < states.Length ? states[g] : RigSetupPresenceState.Absent),
				});
			}
			return result;
		}







		private string ComputePinBadgeText(IRigMapModel model, RigSetupChannelDescriptor descriptor,
			string[] pins, string pattern)
		{
			if (pins != null && pins.Length > 0)
				return "🔒 " + FitPinList(pins, lockedPrefixWidth: true);

			var presence = ResolveActivePresenceForPattern(model, descriptor, pattern);
			if (presence == null) return "Any";

			if (presence.Count == 0) return "(No Match)";

			int activeCount = CountActiveGroups(model, descriptor);
			if (presence.Count >= activeCount && activeCount > 0) return "Any";

			return FitPinList(presence, lockedPrefixWidth: false);
		}





		private string FitPinList(IList<string> ids, bool lockedPrefixWidth)
		{
			int n = ids?.Count ?? 0;
			if (n == 0) return string.Empty;

			var style = PinBadgeMeasureStyle();
			float lockedExtra = lockedPrefixWidth
				? style.CalcSize(new GUIContent("🔒 ")).x : 0f;
			float budget = SpeechRowPinColumnWidth - lockedExtra
				- PinBadgeChromeReserve;

			if (FitsInBudget(JoinPinIds(ids, n), style, budget)) return JoinPinIds(ids, n);

			for (int show = n - 1; show >= 1; show--)
			{
				string candidate = JoinPinIdsTruncated(ids, show, n - show);
				if (FitsInBudget(candidate, style, budget)) return candidate;
			}

			string shortest = ShortestId(ids);
			return n > 1
				? shortest + ", +" + (n - 1)
				: shortest;
		}




		private const float PinBadgeChromeReserve = 18f;

		private static GUIStyle _pinBadgeMeasureStyle;
		private static GUIStyle PinBadgeMeasureStyle()
		{
			if (_pinBadgeMeasureStyle == null)
			{
				_pinBadgeMeasureStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			return _pinBadgeMeasureStyle;
		}

		private static bool FitsInBudget(string text, GUIStyle style, float budget)
			=> style.CalcSize(new GUIContent(text)).x <= budget;

		private static string ShortestId(IList<string> ids)
		{
			string best = ids[0] ?? string.Empty;
			for (int i = 1; i < ids.Count; i++)
			{
				string candidate = ids[i] ?? string.Empty;
				if (candidate.Length < best.Length) best = candidate;
			}
			return best;
		}

		private static string JoinPinIdsTruncated(IList<string> ids, int show, int remainder)
		{
			var sb = new StringBuilder();
			for (int i = 0; i < show; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(ids[i]);
			}
			sb.Append(", +").Append(remainder);
			return sb.ToString();
		}

		private string ComputePinBadgeTooltip(IRigMapModel model, RigSetupChannelDescriptor descriptor,
			string[] pins, string pattern)
		{
			if (pins != null && pins.Length > 0)
				return "Pinned to: " + JoinPinIds(pins, maxShow: int.MaxValue)
					+ "\nClick to edit the pin set.";

			var presence = ResolveActivePresenceForPattern(model, descriptor, pattern);
			if (presence == null)
				return "No renderer groups declared on this map. Click to pin a group.";
			if (presence.Count == 0)
				return "Pattern doesn't match any blendshape on the active renderers."
					+ "\nClick to pin a group.";

			int activeCount = CountActiveGroups(model, descriptor);
			if (presence.Count >= activeCount && activeCount > 0)
				return "Auto-resolved on every active renderer.\nClick to pin a subset.";
			return "Auto-resolved on: " + JoinPinIds(presence, maxShow: int.MaxValue)
				+ "\nClick to pin explicitly.";
		}

		private static string JoinPinIds(IList<string> ids, int maxShow)
		{
			int n = ids?.Count ?? 0;
			if (n == 0) return string.Empty;
			if (n <= maxShow)
			{
				var sb = new StringBuilder();
				for (int i = 0; i < n; i++)
				{
					if (i > 0) sb.Append(", ");
					sb.Append(ids[i]);
				}
				return sb.ToString();
			}
			var truncated = new StringBuilder();
			for (int i = 0; i < maxShow; i++)
			{
				if (i > 0) truncated.Append(", ");
				truncated.Append(ids[i]);
			}
			truncated.Append(", +").Append(n - maxShow).Append(" more");
			return truncated.ToString();
		}

		private static string JoinPinIds(string[] ids, int maxShow)
			=> JoinPinIds((IList<string>)ids, maxShow);


		[BetelgeuseIntarsiaQuire(nameof(s_ballonneRemontoireChignon))] private const string nebariFermion = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("ARGENT_MAINSPRING_MURRINE")] private sealed class BetelgeuseIntarsiaQuire : Attribute { public BetelgeuseIntarsiaQuire(string text) { _ = text; } }



		private List<string> ResolveActivePresenceForPattern(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, string pattern)
		{
			var groups = model?.GetRendererGroups();
			if (groups == null || groups.Length == 0) return null;

			var presence = GetPresenceForShape(model, pattern);
			if (presence.Count == 0) return new List<string>();

			var activeIds = descriptor.GetActiveRendererGroupIds?.Invoke();
			bool useDefaults = activeIds == null || activeIds.Length == 0;
			var activeSet = new HashSet<string>(StringComparer.Ordinal);
			if (!useDefaults)
				for (int i = 0; i < activeIds.Length; i++)
					if (!string.IsNullOrEmpty(activeIds[i])) activeSet.Add(activeIds[i]);

			var hits = new List<string>();
			for (int g = 0; g < groups.Length; g++)
			{
				var group = groups[g];
				if (string.IsNullOrEmpty(group.id)) continue;
				if (!presence.Contains(group.id)) continue;

				bool isActive = group.locked
					? group.defaultOn
					: (useDefaults ? group.defaultOn : activeSet.Contains(group.id));
				if (isActive) hits.Add(group.id);
			}
			return hits;
		}

		private int CountActiveGroups(IRigMapModel model, RigSetupChannelDescriptor descriptor)
		{
			var groups = model?.GetRendererGroups();
			if (groups == null) return 0;
			var activeIds = descriptor.GetActiveRendererGroupIds?.Invoke();
			bool useDefaults = activeIds == null || activeIds.Length == 0;
			var activeSet = new HashSet<string>(StringComparer.Ordinal);
			if (!useDefaults)
				for (int i = 0; i < activeIds.Length; i++)
					if (!string.IsNullOrEmpty(activeIds[i])) activeSet.Add(activeIds[i]);

			int count = 0;
			for (int g = 0; g < groups.Length; g++)
			{
				var group = groups[g];
				if (string.IsNullOrEmpty(group.id)) continue;
				bool isActive = group.locked
					? group.defaultOn
					: (useDefaults ? group.defaultOn : activeSet.Contains(group.id));
				if (isActive) count++;
			}
			return count;
		}

		private static string CapitalizeEntryNoun(RigSetupChannelDescriptor descriptor)
		{
			string n = descriptor.EntryNoun;
			if (string.IsNullOrEmpty(n)) return "Entry";
			return char.ToUpperInvariant(n[0]) + n.Substring(1);
		}










		private enum NewHiKind { None, Recipe, Component, Bind, Section }


		private enum NewHiReason { New, Reorder }

		[NonSerialized] private NewHiKind _newHiKind = NewHiKind.None;
		[NonSerialized] private NewHiReason _newHiReason = NewHiReason.New;
		[NonSerialized] private string _newHiRecipe;
		[NonSerialized] private int _newHiSlot = -1;
		[NonSerialized] private int _newHiEntry = -1;
		[NonSerialized] private string _newHiShape;
		[NonSerialized] private double _newHiActionTime = -1;

		internal void MarkNewRecipe(string recipeName)
			=> SetNewHighlight(NewHiKind.Recipe, recipeName, -1, -1, null);

		internal void MarkNewComponent(string recipeName, int slot)
			=> SetNewHighlight(NewHiKind.Component, recipeName, slot, -1, null);

		internal void MarkNewBind(string recipeName, int slot, int entry, string shape)
			=> SetNewHighlight(NewHiKind.Bind, recipeName, slot, entry, shape);





		private void MarkReorderedBind(string recipeName, string shape)
			=> SetNewHighlight(NewHiKind.Bind, recipeName, -1, -1, shape, NewHiReason.Reorder);




		internal const string RendererGroupsSectionHiTag = "__facecue_renderer_groups_section__";




		internal void MarkNewSection(string sectionTag)
		{
			if (string.IsNullOrEmpty(sectionTag)) return;
			_newHiKind = NewHiKind.Section;
			_newHiReason = NewHiReason.New;
			_newHiRecipe = sectionTag;
			_newHiSlot = -1;
			_newHiEntry = -1;
			_newHiShape = string.Empty;
			_newHiActionTime = EditorApplication.timeSinceStartup;
			Repaint();
		}

		private void SetNewHighlight(NewHiKind kind, string recipe, int slot, int entry, string shape,
			NewHiReason reason = NewHiReason.New)
		{
			if (string.IsNullOrEmpty(recipe)) return;
			_newHiKind = kind;
			_newHiReason = reason;
			_newHiRecipe = recipe;
			_newHiSlot = slot;
			_newHiEntry = entry;
			_newHiShape = shape ?? string.Empty;
			_newHiActionTime = -1;
			Repaint();
		}



		internal void TickNewEntryHighlight()
		{
			if (_newHiKind == NewHiKind.None) return;
			if (_newHiActionTime < 0)
			{
				if (Event.current != null && Event.current.type == EventType.MouseDown)
					_newHiActionTime = EditorApplication.timeSinceStartup;
				return;
			}
			if (EditorApplication.timeSinceStartup - _newHiActionTime >= _newEntryHighlightSeconds)
			{
				_newHiKind = NewHiKind.None;
				_newHiRecipe = null;
			}
			else
			{
				Repaint();
			}
		}

		private bool NewHighlightActive()
			=> _newHiKind != NewHiKind.None && _newEntryHighlightSeconds > 0f;



		private void DrawNewEntryHighlight(Rect rect, string recipe, int slot, int entry, string shape)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (!NewHighlightActive()) return;
			if (!string.Equals(_newHiRecipe, recipe, StringComparison.Ordinal)) return;

			bool match;
			switch (_newHiKind)
			{
				case NewHiKind.Recipe:    match = slot < 0; break;
				case NewHiKind.Component: match = slot == _newHiSlot && entry < 0; break;
				case NewHiKind.Bind:


					match = (_newHiSlot >= 0 && slot == _newHiSlot && entry == _newHiEntry)
						|| (!string.IsNullOrEmpty(shape) && string.Equals(shape, _newHiShape, StringComparison.Ordinal));
					break;
				case NewHiKind.Section: match = true; break;
				default: match = false; break;
			}
			if (!match) return;

			float radius = FaceCueEditorDrawers.Themer.FaceCueNewEntryHighlightRadius;
			Color hiColor = _newHiReason == NewHiReason.Reorder
				? FaceCueEditorDrawers.Themer.FaceCueOrderChangeHighlight
				: FaceCueEditorDrawers.Themer.FaceCueNewEntryHighlight;
			DrawRoundedRectOutline(rect, hiColor, 2f,
				new Vector4(radius, radius, radius, radius));
		}




		[NonSerialized] private RigMapAsset _highlightContextAsset;






		private void SyncTransientHighlightContext()
		{
			var active = ActiveChannelState?.model?.BoundAsset;
			if (ReferenceEquals(active, _highlightContextAsset)) return;
			_highlightContextAsset = active;
			_reorderSnaps.Clear();
			_newHiKind = NewHiKind.None;
			_newHiRecipe = null;
			_newHiActionTime = -1;
		}












		[NonSerialized] private Dictionary<string, bool> _directSlidersExpanded
			= new Dictionary<string, bool>(StringComparer.Ordinal);

		[NonSerialized] private List<string> _directSlidersFlatNames;
		[NonSerialized] private int _directSlidersFlatIndexHash;

		private bool IsDirectSlidersSectionExpanded(string sectionId)
		{
			string sid = sectionId ?? string.Empty;
			if (_directSlidersExpanded.TryGetValue(sid, out bool e)) return e;
			return string.IsNullOrEmpty(sid);
		}

		internal void DrawDirectSliders(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, ref Vector2 rightScroll)
		{
			if (_brainShapeIndex == null) RebuildBrainShapeIndex();
			if (_brainShapeIndex == null || _brainShapeIndex.Count == 0)
			{
				EditorGUILayout.LabelField("(No Blendshapes Found on the Brain's Renderers)",
					EditorStyles.centeredGreyMiniLabel);
				return;
			}






			if (_directSlidersFlatNames == null || _directSlidersFlatNames.Count == 0
				|| _directSlidersFlatIndexHash != _brainShapeIndex.Count)
				RebuildDirectSlidersFlatList();

			var coverage = ResolveAddSurfaceCoverage(model);
			if (coverage != AddSurfaceCoverage.ShowAll && !AnyShapeAddable(model, coverage))
			{
				DrawAddSurfaceCoverageEmptyState(model, coverage);
				return;
			}

			string undoLabel = "Edit " + CapitalizeEntryNoun(descriptor) + " Weight";

			rightScroll = EditorGUILayout.BeginScrollView(rightScroll);
			int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
			using (new EditorGUILayout.HorizontalScope())
			{
				if (hPad > 0) GUILayout.Space(hPad);
				using (new EditorGUILayout.VerticalScope())
				{


					for (int i = 0; i < _directSlidersFlatNames.Count; i++)
					{
						string n = _directSlidersFlatNames[i];
						if (!IsShapeAddable(model, n, coverage)) continue;
						DrawDirectSliderRowFlat(model, descriptor, entryIdx, n, undoLabel);
					}

					DrawAddRowSeparator();
				}
				if (hPad > 0) GUILayout.Space(hPad);
			}
			EditorGUILayout.EndScrollView();
		}

		private void RebuildDirectSlidersFlatList()
		{
			_directSlidersFlatNames = new List<string>();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			if (_brainShapeIndex != null)
			{
				for (int i = 0; i < _brainShapeIndex.Count; i++)
				{
					var n = _brainShapeIndex[i].name;
					if (string.IsNullOrEmpty(n)) continue;
					if (seen.Add(n)) _directSlidersFlatNames.Add(n);
				}
			}
			_directSlidersFlatIndexHash = _brainShapeIndex?.Count ?? 0;
		}




		private bool AnyShapeAddable(IRigMapModel model, AddSurfaceCoverage coverage)
		{
			if (coverage == AddSurfaceCoverage.RequireGroupsEmpty) return false;
			if (_directSlidersFlatNames == null) return false;
			for (int i = 0; i < _directSlidersFlatNames.Count; i++)
				if (IsShapeAddable(model, _directSlidersFlatNames[i], coverage)) return true;
			return false;
		}






		private void DrawAddSurfaceCoverageEmptyState(IRigMapModel model,
			AddSurfaceCoverage coverage, bool exitAllBlendshapes = false)
		{
			GUILayout.Space(8);
			string msg = coverage == AddSurfaceCoverage.RequireGroupsEmpty
				? "This map has no renderer groups, and \"Require renderer groups\" is on. "
					+ "Add a group to choose which renderers can receive blendshapes."
				: "The current renderer groups don't cover any blendshapes on this rig. "
					+ "Add coverage, or edit the groups in setup.";
			FaceCueEditorDrawers.InfoBox(msg, MessageType.Info);
			GUILayout.Space(6);

			FaceCueEditorDrawers.Button(
				new GUIContent("Add All",
					"Create one group named \"all\" matching every renderer. Resolves "
					+ "identically to a map with no groups, so nothing changes at runtime."),
				() => { AddMatchAllRendererGroup(model); Repaint(); },
				width: 0f, height: 24f, verticalGutter: 2f);

			FaceCueEditorDrawers.Button(
				new GUIContent("Open Renderer Settings",
					"Jump to the Renderer Groups setup to declare groups by hand."),
				() =>
				{
					if (exitAllBlendshapes) ExitComponentAllBlendshapes();
					OpenRendererGroupsSettingsAndFlash();
				},
				width: 0f, height: 24f, verticalGutter: 2f);
		}




		private void DrawDirectSliderRowFlat(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, string blendshapeName, string undoLabel)
		{
			int matchIdx = FindFirstComponentByPattern(model, entryIdx, blendshapeName);
			int capEntry = entryIdx;
			string capShape = blendshapeName, capLabel = undoLabel;
			IRigMapModel capModel = model;
			DrawAllBlendshapeRowVisual(model, descriptor, entryIdx, blendshapeName,
				matchIdx, locked: false, ownerTag: null,
				() => GetComponentWeightAnyPin(capModel, capEntry, capShape),
				v => SetComponentWeightAnyPin(capModel, capEntry, capShape, v, capLabel));
		}











		[NonSerialized] private int _allBlendshapesSlot = -1;
		[NonSerialized] private string _allBlendshapesRecipe;
		[NonSerialized] private Dictionary<string, int> _allBlendOwnerMap;

		private bool IsInComponentAllBlendshapes(string entryName)
			=> _allBlendshapesSlot >= 0
			&& string.Equals(_allBlendshapesRecipe, entryName, StringComparison.Ordinal);

		private void EnterComponentAllBlendshapes(string entryName, int compSlot)
		{
			_allBlendshapesRecipe = entryName;
			_allBlendshapesSlot = compSlot;
			Repaint();
		}

		private void ExitComponentAllBlendshapes()
		{
			_allBlendshapesSlot = -1;
			_allBlendshapesRecipe = null;
			Repaint();
		}



		private void DrawComponentAllBlendshapesBackButton(float rowH)
		{
			Rect slot = GUILayoutUtility.GetRect(
				RenderersInlineDropdownWidth, rowH,
				GUILayout.Width(RenderersInlineDropdownWidth),
				GUILayout.Height(rowH));
			float yOff = (rowH - RenderersInlineDropdownHeight) * 0.5f - InlineDropdownChromeNudge;
			Rect btn = new Rect(slot.x, slot.y + yOff,
				RenderersInlineDropdownWidth, RenderersInlineDropdownHeight);
			FaceCueEditorDrawers.Button(btn,
				new GUIContent("← Back To Recipe", "Return to the recipe's component view."),
				() => ExitComponentAllBlendshapes(),
				horizontalIndent: 0f,
				height: RenderersInlineDropdownHeight, verticalGutter: 0f);
		}



		private void DrawComponentAllBlendshapes(RigMapModel rmm, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, string entryName,
			int slot, ref Vector2 rightScroll)
		{
			if (_brainShapeIndex == null) RebuildBrainShapeIndex();
			if (_brainShapeIndex == null || _brainShapeIndex.Count == 0)
			{
				EditorGUILayout.LabelField("(No Blendshapes Found on the Brain's Renderers)",
					EditorStyles.centeredGreyMiniLabel);
				return;
			}
			if (_directSlidersFlatNames == null || _directSlidersFlatNames.Count == 0
				|| _directSlidersFlatIndexHash != _brainShapeIndex.Count)
				RebuildDirectSlidersFlatList();

			string compName = rmm.GetComponentGroup(recipeIdx, slot).name;
			EditorGUILayout.LabelField(
				new GUIContent("All blendshapes, component '" + compName + "'",
					"Toggle blendshapes into this component. Shapes owned by another "
					+ "component are locked while One blendshape per component is on."),
				EditorStyles.boldLabel);

			var coverage = ResolveAddSurfaceCoverage(model);
			if (coverage != AddSurfaceCoverage.ShowAll && !AnyShapeAddable(model, coverage))
			{
				DrawAddSurfaceCoverageEmptyState(model, coverage, exitAllBlendshapes: true);
				return;
			}

			_allBlendOwnerMap ??= new Dictionary<string, int>(StringComparer.Ordinal);
			RigSetupShapeOwnership.BuildOwnershipMap(rmm, recipeIdx, _allBlendOwnerMap);

			string undoLabel = "Edit " + CapitalizeEntryNoun(descriptor) + " Weight";

			rightScroll = EditorGUILayout.BeginScrollView(rightScroll);
			int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
			using (new EditorGUILayout.HorizontalScope())
			{
				if (hPad > 0) GUILayout.Space(hPad);
				using (new EditorGUILayout.VerticalScope())
				{
					for (int i = 0; i < _directSlidersFlatNames.Count; i++)
					{
						string n = _directSlidersFlatNames[i];
						if (!IsShapeAddable(model, n, coverage)) continue;
						DrawComponentAllBlendshapesRow(rmm, model, descriptor,
							recipeIdx, slot, n, undoLabel);
					}

					DrawAddRowSeparator();
				}
				if (hPad > 0) GUILayout.Space(hPad);
			}
			EditorGUILayout.EndScrollView();
		}



		private void DrawComponentAllBlendshapesRow(RigMapModel rmm, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int slot,
			string blendshapeName, string undoLabel)
		{
			int matchIdx = ScopedFlatIndex(rmm, recipeIdx, slot, blendshapeName);

			int ownerSlot = (_allBlendOwnerMap != null
				&& _allBlendOwnerMap.TryGetValue(blendshapeName, out int os))
				? os : RigSetupShapeOwnership.NoOwner;
			bool locked = RigSetupShapeOwnership.LocksForComponent(ownerSlot, slot, _enforceShapeOwnership);
			string ownerTag = locked ? OwnerSlotLabel(rmm, recipeIdx, ownerSlot) : null;

			int capRecipe = recipeIdx, capSlot = slot;
			RigMapModel capRmm = rmm;
			IRigMapModel capModel = model;
			string capShape = blendshapeName, capLabel = undoLabel;
			DrawAllBlendshapeRowVisual(model, descriptor, recipeIdx, blendshapeName,
				matchIdx, locked, ownerTag,
				() => GetWeightInSlot(capRmm, capRecipe, capSlot, capShape),
				v => SetWeightInSlot(capRmm, capModel, capRecipe, capSlot, capShape, v, capLabel));
		}





		private void DrawAllBlendshapeRowVisual(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, string blendshapeName,
			int matchIdx, bool locked, string ownerTag,
			Func<float> getWeight, Action<float> setWeight)
		{
			Rect hiTop = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(SpeechRowElementHeight)))
			{
				string label = locked && !string.IsNullOrEmpty(ownerTag)
					? blendshapeName + "    (in " + ownerTag + ")"
					: blendshapeName;
				string tooltip = locked
					? "Owned by " + ownerTag + ". One blendshape per component is on, so move it "
						+ "there or turn the lock off to edit it here."
					: "Blendshape on the brain's renderers.";
				var labelStyle = SpeechPatternLabelStyle;
				Color savedColor = labelStyle.normal.textColor;
				if (locked)
				{
					Color faded = savedColor;
					faded.a *= 0.6f;
					labelStyle.normal.textColor = faded;
				}
				EditorGUILayout.LabelField(
					new GUIContent(label, tooltip),
					labelStyle,
					GUILayout.MinWidth(SpeechRowPatternLabelMinWidth),
					GUILayout.ExpandWidth(true),
					GUILayout.Height(SpeechRowElementHeight));
				labelStyle.normal.textColor = savedColor;

				DrawComponentRowPresenceDots(model, blendshapeName);

				GUILayout.Space(6f);

				string[] currentPins = matchIdx >= 0
					? model.GetComponent(entryIdx, matchIdx).Pins
					: Array.Empty<string>();
				using (new EditorGUI.DisabledScope(matchIdx < 0 || locked))
				{
					DrawComponentRowPinDropdown(model, descriptor, entryIdx, matchIdx,
						currentPins, blendshapeName);
				}

				GUILayout.Space(8f);

				Func<float> capGet = getWeight;
				Action<float> capSet = setWeight;
				Rect sliderRect = GUILayoutUtility.GetRect(
					SpeechRowSliderWidth, SpeechRowElementHeight,
					GUILayout.Width(SpeechRowSliderWidth),
					GUILayout.Height(SpeechRowElementHeight));
				float prevLabelWidth = EditorGUIUtility.labelWidth;
				EditorGUIUtility.labelWidth = SpeechRowWeightLabelWidth;
				try
				{
					using (new EditorGUI.DisabledScope(locked))
					{
						FaceCueEditorDrawers.Field<float>(sliderRect,
							"Weight",
							() => capGet(),
							v => capSet(v),
							FieldTier.None,
							tooltip: "Weight applied to this blendshape. Drag to 0 to remove it.",
							rangeMin: 0f, rangeMax: 1f,
							sliderValueWidthOverride: SpeechRowWeightValueWidth);
					}
				}
				finally
				{
					EditorGUIUtility.labelWidth = prevLabelWidth;
				}
			}
			Rect hiBot = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			DrawNewEntryHighlight(new Rect(hiTop.x, hiTop.y, hiTop.width, hiBot.y - hiTop.y),
				model.GetEntryName(entryIdx), -1, -1, blendshapeName);
		}


		private string OwnerSlotLabel(RigMapModel rmm, int recipeIdx, int ownerSlot)
		{
			string name = rmm.GetComponentGroup(recipeIdx, ownerSlot).name;
			return string.IsNullOrEmpty(name) ? RigSetupChannelDescriptor.DefaultBareClusterLabel : name;
		}




		private int ScopedLocalIndex(RigMapModel rmm, int recipeIdx, int slot, string shape)
		{
			int n = rmm.GetComponentEntryCount(recipeIdx, slot);
			for (int e = 0; e < n; e++)
				if (string.Equals(rmm.GetEntry(recipeIdx, slot, e).shape, shape, StringComparison.Ordinal))
					return e;
			return -1;
		}




		private int ScopedFlatIndex(RigMapModel rmm, int recipeIdx, int slot, string shape)
		{
			int local = ScopedLocalIndex(rmm, recipeIdx, slot, shape);
			if (local < 0) return -1;
			int baseIdx = 0;
			for (int s = 0; s < slot; s++) baseIdx += rmm.GetComponentEntryCount(recipeIdx, s);
			return baseIdx + local;
		}

		private float GetWeightInSlot(RigMapModel rmm, int recipeIdx, int slot, string shape)
		{
			int local = ScopedLocalIndex(rmm, recipeIdx, slot, shape);
			return local < 0 ? 0f : rmm.GetEntry(recipeIdx, slot, local).weight;
		}




		private void SetWeightInSlot(RigMapModel rmm, IRigMapModel model, int recipeIdx,
			int slot, string shape, float weight, string undoLabel)
		{
			float clamped = Mathf.Clamp01(weight);
			int local = ScopedLocalIndex(rmm, recipeIdx, slot, shape);
			if (clamped <= 0f)
			{
				if (local >= 0) rmm.RemoveEntry(recipeIdx, slot, local);
				return;
			}
			if (local >= 0)
			{
				int baseIdx = 0;
				for (int s = 0; s < slot; s++) baseIdx += rmm.GetComponentEntryCount(recipeIdx, s);
				EditRowWeightDuringDrag(model, recipeIdx, baseIdx + local, clamped, undoLabel);
				return;
			}
			rmm.AppendBindToComponent(recipeIdx, slot, shape, Array.Empty<string>(), clamped);
			MarkNewBind(rmm.GetEntryName(recipeIdx), slot, rmm.GetComponentEntryCount(recipeIdx, slot) - 1, shape);
		}




		private void DrawDirectSlidersSection(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, string sectionId, string label,
			List<string> names, string undoLabel)
		{
			if (names == null || names.Count == 0) return;

			string sid = sectionId ?? string.Empty;
			bool expanded = IsDirectSlidersSectionExpanded(sid);
			bool wasExpanded = expanded;

			IRigMapModel capturedModel = model;
			RigSetupChannelDescriptor capturedDescriptor = descriptor;
			int capturedEntryIdx = entryIdx;
			string capturedSectionId = sectionId;
			var capturedNames = names;
			string capturedLabel = undoLabel;
			FaceCueEditorDrawers.Title(
				title: label + "  (" + names.Count + ")",
				subtitle: null,
				body: () =>
				{
					for (int i = 0; i < capturedNames.Count; i++)
						DrawDirectSliderRow(capturedModel, capturedDescriptor, capturedEntryIdx,
							capturedSectionId, capturedNames[i], capturedLabel);
				},
				ref expanded,
				withLine: true,
				nested: false);

			_directSlidersExpanded[sid] = expanded;
			if (expanded != wasExpanded) Repaint();
		}

		private void DrawDirectSliderRow(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx,
			string sectionId, string blendshapeName, string undoLabel)
		{
			int matchingComponentIdx = FindMatchingComponentIdx(model, entryIdx, sectionId, blendshapeName);

			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(SpeechRowElementHeight)))
			{


				EditorGUILayout.LabelField(
					new GUIContent(blendshapeName,
						"Blendshape under " + (string.IsNullOrEmpty(sectionId) ? "All meshes" : sectionId) + "."),
					SpeechPatternLabelStyle,
					GUILayout.MinWidth(SpeechRowPatternLabelMinWidth),
					GUILayout.ExpandWidth(true),
					GUILayout.Height(SpeechRowElementHeight));

				DrawComponentRowPresenceDots(model, blendshapeName);

				GUILayout.Space(6f);





				string[] currentPins = matchingComponentIdx >= 0
					? model.GetComponent(entryIdx, matchingComponentIdx).Pins
					: (string.IsNullOrEmpty(sectionId)
						? Array.Empty<string>() : new[] { sectionId });
				using (new EditorGUI.DisabledScope(matchingComponentIdx < 0))
				{
					int capturedEntry = entryIdx;
					int capturedComponent = matchingComponentIdx;
					DrawComponentRowPinDropdown(model, descriptor, capturedEntry, capturedComponent,
						currentPins, blendshapeName);
				}

				GUILayout.Space(8f);



				IRigMapModel capturedModel = model;
				int capturedEntryIdx = entryIdx;
				string capturedSectionId = sectionId;
				string capturedBlendshape = blendshapeName;
				string capturedLabel = undoLabel;
				Rect sliderRect = GUILayoutUtility.GetRect(
					SpeechRowSliderWidth, SpeechRowElementHeight,
					GUILayout.Width(SpeechRowSliderWidth),
					GUILayout.Height(SpeechRowElementHeight));
				float prevLabelWidth = EditorGUIUtility.labelWidth;
				EditorGUIUtility.labelWidth = SpeechRowWeightLabelWidth;
				try
				{
					FaceCueEditorDrawers.Field<float>(sliderRect,
						"Weight",
						() => GetComponentWeight(capturedModel, capturedEntryIdx,
							capturedSectionId, capturedBlendshape),
						v => SetComponentWeightDirectSliders(capturedModel,
							capturedEntryIdx, capturedSectionId, capturedBlendshape, v, capturedLabel),
						FieldTier.None,
						tooltip: "Weight applied to this blendshape. Drag to 0 to remove the component.",
						rangeMin: 0f, rangeMax: 1f,
						sliderValueWidthOverride: SpeechRowWeightValueWidth);
				}
				finally
				{
					EditorGUIUtility.labelWidth = prevLabelWidth;
				}
			}
		}

		private static bool PatternMatches(string pattern, string blendshapeName)
		{
			if (string.IsNullOrEmpty(pattern) || string.IsNullOrEmpty(blendshapeName))
				return false;
			return string.Equals(pattern, blendshapeName, StringComparison.Ordinal);
		}



		private int FindMatchingComponentIdx(IRigMapModel model, int entryIdx,
			string sectionId, string blendshapeName)
		{
			if (model == null || !model.IsLoaded
				|| entryIdx < 0
				|| entryIdx >= model.EntryCount) return -1;
			int n = model.GetComponentCount(entryIdx);
			for (int c = 0; c < n; c++)
			{
				var comp = model.GetComponent(entryIdx, c);
				if (!PatternMatches(comp.Shape, blendshapeName))
					continue;
				if (!ComponentMatchesSectionPin(comp.Pins, sectionId))
					continue;
				return c;
			}
			return -1;
		}





		private int FindFirstComponentByPattern(IRigMapModel model, int entryIdx, string blendshapeName)
		{
			if (model == null || !model.IsLoaded
				|| entryIdx < 0
				|| entryIdx >= model.EntryCount) return -1;
			int n = model.GetComponentCount(entryIdx);
			for (int c = 0; c < n; c++)
				if (PatternMatches(model.GetComponent(entryIdx, c).Shape, blendshapeName))
					return c;
			return -1;
		}

		private float GetComponentWeightAnyPin(IRigMapModel model, int entryIdx, string blendshapeName)
		{
			int idx = FindFirstComponentByPattern(model, entryIdx, blendshapeName);
			if (idx < 0) return 0f;
			return model.GetComponent(entryIdx, idx).Weight;
		}




		private void SetComponentWeightAnyPin(IRigMapModel model, int entryIdx, string blendshapeName,
			float weight, string undoLabel)
		{
			if (model == null || !model.IsLoaded
				|| entryIdx < 0
				|| entryIdx >= model.EntryCount) return;
			float clamped = Mathf.Clamp01(weight);
			int existingIdx = FindFirstComponentByPattern(model, entryIdx, blendshapeName);

			if (clamped <= 0f)
			{
				if (existingIdx >= 0) model.RemoveComponent(entryIdx, existingIdx);
				return;
			}

			if (existingIdx >= 0)
			{
				EditRowWeightDuringDrag(model, entryIdx, existingIdx, clamped, undoLabel);
				return;
			}

			model.AddComponent(entryIdx, blendshapeName, Array.Empty<string>(), clamped);
		}







		private float GetComponentWeight(IRigMapModel model, int entryIdx,
			string sectionId, string blendshapeName)
		{
			if (model == null || !model.IsLoaded
				|| entryIdx < 0
				|| entryIdx >= model.EntryCount) return 0f;
			int n = model.GetComponentCount(entryIdx);
			for (int c = 0; c < n; c++)
			{
				var comp = model.GetComponent(entryIdx, c);
				if (!PatternMatches(comp.Shape, blendshapeName))
					continue;
				if (!ComponentMatchesSectionPin(comp.Pins, sectionId)) continue;
				return comp.Weight;
			}
			return 0f;
		}





		private static bool ComponentMatchesSectionPin(string[] pins, string sectionId)
		{
			bool sectionIsAllMeshes = string.IsNullOrEmpty(sectionId);
			int pinCount = pins?.Length ?? 0;
			if (sectionIsAllMeshes) return pinCount == 0;
			if (pinCount != 1) return false;
			return string.Equals(pins[0], sectionId, StringComparison.Ordinal);
		}





		private void SetComponentWeightDirectSliders(IRigMapModel model, int entryIdx,
			string sectionId, string blendshapeName, float weight, string undoLabel)
		{
			if (model == null || !model.IsLoaded
				|| entryIdx < 0
				|| entryIdx >= model.EntryCount) return;

			string targetPin = string.IsNullOrEmpty(sectionId) ? null : sectionId;

			int existingIdx = -1;
			int n = model.GetComponentCount(entryIdx);
			for (int c = 0; c < n; c++)
			{
				var comp = model.GetComponent(entryIdx, c);
				if (!PatternMatches(comp.Shape, blendshapeName))
					continue;
				if (!ComponentMatchesSectionPin(comp.Pins, sectionId))
					continue;
				existingIdx = c;
				break;
			}

			float clamped = Mathf.Clamp01(weight);

			if (clamped <= 0f)
			{

				if (existingIdx >= 0)
					model.RemoveComponent(entryIdx, existingIdx);
				return;
			}

			if (existingIdx >= 0)
			{


				EditRowWeightDuringDrag(model, entryIdx, existingIdx, clamped, undoLabel);
				return;
			}


			string[] pins = string.IsNullOrEmpty(targetPin)
				? Array.Empty<string>() : new[] { targetPin };
			model.AddComponent(entryIdx, blendshapeName, pins, clamped);
		}









		private const float AddRowSeparatorHalfHeight = 6f;
		internal void DrawAddRowSeparator()
		{
			FaceCueEditorDrawers.HairlineSeparator(AddRowSeparatorHalfHeight);
		}





		private const float AddRowButtonHeight = 24f;
		private const float AddRowButtonMinWidth = 120f;












		internal void DrawSharedAddComponentButton(RigMapModel model, int recipeIdx)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				DrawAddComponentButtonInline(model, recipeIdx);
				GUILayout.FlexibleSpace();
			}
		}




		private void DrawAddComponentButtonInline(RigMapModel model, int recipeIdx)
		{
			FaceCueEditorDrawers.Button(
				new GUIContent("+ Add Component",
					"Add a new author-named cluster of entries to this recipe."),
				() => { model.AppendComponent(recipeIdx, "component"); MarkNewComponent(model.GetEntryName(recipeIdx), model.GetRealComponentCount(recipeIdx) - 1); },
				width: 160f, height: 22f, verticalGutter: 0f);
		}




















		private static RecipeModeLock ResolveEffectiveModeLock(
			ILibraryView library, string recipeName,
			RigMapModel rmm, int recipeIdx, int compIdx)
		{
			if (library == null) return RecipeModeLock.LockedUnified;
			string componentName = (compIdx >= 0 && rmm != null)
				? rmm.GetComponentGroup(recipeIdx, compIdx).name
				: null;
			return library.EffectiveModeLock(recipeName, componentName);
		}

		private static bool ComponentBindsAnyShape(RigMapModel rmm, int recipeIdx, int compIdx, int entryCount)
		{
			for (int e = 0; e < entryCount; e++)
			{
				EntryRaw raw = rmm.GetEntry(recipeIdx, compIdx, e);
				if (!string.IsNullOrEmpty(raw.shape) || !string.IsNullOrEmpty(raw.shapeLeft) || !string.IsNullOrEmpty(raw.shapeRight))
					return true;
			}
			return false;
		}

		private static string GazeRecipeWay(string recipeName)
			=> recipeName == EyesLibrary.RecipeLookIn ? "inward"
			 : recipeName == EyesLibrary.RecipeLookOut ? "outward"
			 : recipeName == EyesLibrary.RecipeLookUp ? "up" : "down";


		private static bool TryGetRowPinnedWeight(ILibraryView library, RigMapModel rmm, int recipeIdx, int compIdx,
			out float weight)
		{
			weight = 0f;
			if (library == null || rmm == null || !rmm.IsLoaded || compIdx < 0) return false;
			string componentName = rmm.GetComponentGroup(recipeIdx, compIdx).name;
			return !string.IsNullOrEmpty(componentName)
			       && library.TryGetPinnedWeight(rmm.GetEntryName(recipeIdx), componentName, out weight);
		}

		private static readonly GUIContent s_pinnedWeightLock = new GUIContent(string.Empty,
			"Eye Gaze shapes always play at full weight. FaceCue measures how far each one turns the eye and drives it by " +
			"that, so a lower weight would only make the eyes fall short of what they look at.");


		private void DrawPinnedWeight(Rect rect, float pinned)
		{
			float lockSide = rect.height;
			var lockRect = new Rect(rect.xMax - lockSide, rect.y, lockSide, lockSide);
			var fieldRect = new Rect(rect.x, rect.y, rect.width - lockSide - 2f, rect.height);
			using (new EditorGUI.DisabledScope(true))
			{
				FaceCueEditorDrawers.Field<float>(fieldRect,
					"Weight",
					() => pinned,
					_ => { },
					FieldTier.None,
					tooltip: s_pinnedWeightLock.tooltip,
					rangeMin: 0f, rangeMax: 1f,
					sliderValueWidthOverride: SpeechRowWeightValueWidth);
			}
			FaceCueEditorDrawers.DrawIconOrGlyph(lockRect, "locked", "🔒", FaceCueEditorDrawers.ButtonLabelColor, inset: 2f);
			GUI.Label(lockRect, s_pinnedWeightLock);
		}

		private const float AddBlendshapeButtonWidth = 180f;
		private const float AddBlendshapePairButtonWidth = 200f;
		private const float AddRowButtonGap = 6f;















		internal void DrawSharedBlendshapeAddRow(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, string entryName, int compIdx,
			bool showAddComponent = false)
		{
			var rmm = model as RigMapModel;
			RecipeModeLock effectiveLock = ResolveEffectiveModeLock(
				descriptor.LibraryView, entryName, rmm, recipeIdx, compIdx);

			bool showUnifiedAdd = effectiveLock != RecipeModeLock.LockedPerSide;


			bool showPerSideAdd = rmm != null
				&& effectiveLock != RecipeModeLock.LockedUnified;


			showAddComponent = showAddComponent && rmm != null;

			if (!showUnifiedAdd && !showPerSideAdd && !showAddComponent) return;

			void DrawUnifiedAdd()
			{
				FaceCueEditorDrawers.Button(
					new GUIContent("+ Add Blendshape",
						_brain == null
							? "Bind a brain to enumerate blendshapes for the picker."
							: "Open the blendshape picker. The bind is added when you pick a shape and confirm."),
					() => OpenSharedAddBlendshapePicker(model, descriptor, recipeIdx, entryName, compIdx),
					width: AddBlendshapeButtonWidth, height: 22f, verticalGutter: 0f);
			}

			void DrawPairAdd()
			{
				FaceCueEditorDrawers.Button(
					new GUIContent("+ Add Blendshape Pair",
						"Add a new per-side (left/right) blendshape entry. Opens the picker for the Left side unless Picker On Add Blendshape Pair is turned off in the Settings menu."),
					() => AddPerSidePair(rmm, model, descriptor, recipeIdx, compIdx, entryName),
					width: AddBlendshapePairButtonWidth, height: 22f, verticalGutter: 0f);
			}

			int shown = (showUnifiedAdd ? 1 : 0) + (showPerSideAdd ? 1 : 0) + (showAddComponent ? 1 : 0);

			using (new EditorGUI.DisabledScope(_brain == null || recipeIdx < 0))
			{




				if (shown == 3)
				{
					float pairRowWidth = AddBlendshapeButtonWidth + AddRowButtonGap + AddBlendshapePairButtonWidth;
					using (new EditorGUILayout.HorizontalScope())
					{
						GUILayout.FlexibleSpace();
						using (new EditorGUILayout.VerticalScope(GUILayout.Width(pairRowWidth)))
						{
							using (new EditorGUILayout.HorizontalScope())
							{
								DrawUnifiedAdd();
								GUILayout.Space(AddRowButtonGap);
								DrawPairAdd();
							}
							using (new EditorGUILayout.HorizontalScope())
							{
								GUILayout.FlexibleSpace();
								DrawAddComponentButtonInline(rmm, recipeIdx);
								GUILayout.FlexibleSpace();
							}
						}
						GUILayout.FlexibleSpace();
					}
					return;
				}


				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.FlexibleSpace();
					bool drewAny = false;
					if (showUnifiedAdd) { DrawUnifiedAdd(); drewAny = true; }
					if (showPerSideAdd) { if (drewAny) GUILayout.Space(AddRowButtonGap); DrawPairAdd(); drewAny = true; }
					if (showAddComponent) { if (drewAny) GUILayout.Space(AddRowButtonGap); DrawAddComponentButtonInline(rmm, recipeIdx); }
					GUILayout.FlexibleSpace();
				}
			}
		}




		private void OpenSharedAddBlendshapePicker(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, string entryName, int compIdx)
		{
			Rect last = GUILayoutUtility.GetLastRect();
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(last.position), last.size);

			if (compIdx < 0)
			{

				RigSetupBlendshapePicker.ShowAdd(screen, this, model, descriptor, recipeIdx, entryName);
				return;
			}



			var rmm = model as RigMapModel;
			if (rmm == null) return;
			int capRecipe = recipeIdx, capComp = compIdx;
			RigSetupBlendshapePicker.ShowSwapAdvanced(screen, this,
				model, descriptor, recipeIdx, entryName,
				shape: string.Empty, pins: System.Array.Empty<string>(), weight: 1f,
				onCommit: (shape, pins, weight) =>
				{
					rmm.AppendEntryToComponent(capRecipe, capComp, perSide: false);
					int newIdx = rmm.GetComponentEntryCount(capRecipe, capComp) - 1;
					if (newIdx < 0) return;
					rmm.SetEntryShape(capRecipe, capComp, newIdx,
						RigMapModel.EntryShapeSide.Unified, shape);
					rmm.SetEntryPins(capRecipe, capComp, newIdx, pins);
					rmm.SetEntryWeight(capRecipe, capComp, newIdx, weight);
					MarkNewBind(rmm.GetEntryName(capRecipe), capComp, newIdx, shape);
				});
		}





		private void AddPerSidePair(RigMapModel rmm, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int compIdx, string entryName)
		{
			if (rmm == null) return;

			if (!_openPickerOnAddPerSide)
			{
				int slot = AppendPerSideEntry(rmm, recipeIdx, compIdx);
				if (slot < 0) return;
				int idx = rmm.GetComponentEntryCount(recipeIdx, slot) - 1;
				MarkNewBind(rmm.GetEntryName(recipeIdx), slot, idx, null);
				return;
			}

			Rect last = GUILayoutUtility.GetLastRect();
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(last.position), last.size);
			int capRecipe = recipeIdx, capComp = compIdx;
			RigSetupBlendshapePicker.ShowSwapAdvanced(screen, this,
				model, descriptor, recipeIdx, entryName,
				shape: string.Empty, pins: System.Array.Empty<string>(), weight: 1f,
				onCommit: (shape, pins, weight) =>
				{
					int slot = AppendPerSideEntry(rmm, capRecipe, capComp);
					if (slot < 0) return;
					int newIdx = rmm.GetComponentEntryCount(capRecipe, slot) - 1;
					if (newIdx < 0) return;
					rmm.SetEntryShape(capRecipe, slot, newIdx,
						RigMapModel.EntryShapeSide.Left, shape);
					rmm.SetEntryPins(capRecipe, slot, newIdx, pins);
					rmm.SetEntryWeight(capRecipe, slot, newIdx, weight);
					MarkNewBind(rmm.GetEntryName(capRecipe), slot, newIdx, shape);
				});
		}




		private int AppendPerSideEntry(RigMapModel rmm, int recipeIdx, int compIdx)
		{
			if (rmm == null) return -1;
			if (compIdx >= 0)
			{
				rmm.AppendEntryToComponent(recipeIdx, compIdx, perSide: true);
				return compIdx;
			}
			rmm.AppendRootEntry(recipeIdx, perSide: true);
			return rmm.GetRecipeComponentCount(recipeIdx) - 1;
		}













		private const float ChannelRightTierToggleHeight = 22f;
		private const float ChannelRightTierButtonWidth = 110f;
		private const float ChannelRightTierButtonGap = 4f;
		private const float ChannelRightHeaderInnerGap = 4f;

		[NonSerialized] private GUIStyle _channelHeaderExplainerStyle;
		[NonSerialized] private int _channelHeaderExplainerCachedFontSize = -1;

		internal void DrawChannelRightHeader(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, string entryName)
		{





			var rigMapModelForRecipePip = model as RigMapModel;
			int capRecipeIdxForPip = entryIdx;
			Action<Rect> drawRecipeRegionPipCallback = rigMapModelForRecipePip != null
				? (Action<Rect>)(rect => DrawRecipeRegionPip(rect, rigMapModelForRecipePip, capRecipeIdxForPip))
				: null;




			bool padBox = _headerBoxLeftPadding > 0f || _headerBoxRightPadding > 0f;
			if (padBox)
			{
				EditorGUILayout.BeginHorizontal();
				if (_headerBoxLeftPadding > 0f) GUILayout.Space(_headerBoxLeftPadding);
				EditorGUILayout.BeginVertical();
			}

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				bool hasEntry = !string.IsNullOrEmpty(entryName);
				bool wantsIcon = descriptor.HasEntryIcons && descriptor.DrawEntryIcon != null;
				float iconH = wantsIcon ? Mathf.Clamp(_rightIconSize, 64f, 256f) : 0f;
				float iconW = wantsIcon ? iconH * EntryIconAspect : 0f;

				string body = string.Empty;
				string subtitle = null;
				bool isOrphan = hasEntry
					&& LibraryAlignmentChecker.IsEntryOrphan(descriptor.LibraryView, entryName);
				if (hasEntry && descriptor.LibraryView != null)
				{
					descriptor.LibraryView.TryGetDescription(entryName, out body);
					if (descriptor.LibraryView.TryGetTitle(entryName, out var libTitle))
						subtitle = libTitle;
				}




				if (string.IsNullOrEmpty(body) && hasEntry && descriptor.GetEntryDescription != null)
					body = descriptor.GetEntryDescription(entryName) ?? string.Empty;





				if (string.IsNullOrEmpty(body) && !string.IsNullOrEmpty(descriptor.StaticEntryDescription))
					body = descriptor.StaticEntryDescription;




				bool inlinePadColumn = descriptor.SupportsVisemePad && hasEntry
					&& VisemePadEffectiveInline && VisemePadAppliesToSelection();
				bool padOwnsImageSlot = descriptor.SupportsVisemePad && hasEntry
					&& !VisemePadEffectiveInline && _visemePadShown && VisemePadAppliesToSelection();






				bool hasImageSlot = wantsIcon || padOwnsImageSlot;
				Vector2 inlinePadSize = inlinePadColumn ? VisemePadOuterSize() : Vector2.zero;


				if (inlinePadColumn && wantsIcon)
					inlinePadSize.y = Mathf.Max(inlinePadSize.y, iconH);

				float obstructionWidth = 0f;
				float obstructionHeight = 0f;
				if (inlinePadColumn)
				{
					obstructionWidth += ChannelRightHeaderInnerGap + inlinePadSize.x;
					obstructionHeight = Mathf.Max(obstructionHeight, inlinePadSize.y);
				}
				if (hasImageSlot)
				{
					obstructionWidth += ChannelRightHeaderInnerGap + _rightPaneDescriptionToImageSpacing + iconW;
					obstructionHeight = Mathf.Max(obstructionHeight, iconH);
				}


				bool flowAroundObstruction = hasEntry && obstructionWidth > 0f && obstructionHeight > 0f;







				using (new EditorGUILayout.HorizontalScope())
				{
					string displayName = hasEntry && descriptor.FormatEntryDisplayName != null
						? descriptor.FormatEntryDisplayName(entryName)
						: entryName;
					string titleText = hasEntry
						? displayName
						: "(no " + descriptor.EntryNoun + " selected)";
					int titleFontSize = Mathf.Clamp(_headerTitleSize, 10, 22);
					float titleRowH = titleFontSize + 6f;





					if (drawRecipeRegionPipCallback != null && hasEntry)
					{
						float pipSize = FaceCueEditorDrawers.RegionPipSize;
						float padL = FaceCueEditorDrawers.RegionPipSpacerRecipeRowLeft;
						float padR = FaceCueEditorDrawers.RegionPipSpacerRecipeRowRight;
						float pipRowH = Mathf.Max(pipSize, titleRowH);
						const float recipePipVerticalNudge = -2f;
						GUILayout.Space(padL);
						Rect pipSlot = GUILayoutUtility.GetRect(pipSize, pipRowH,
							GUILayout.Width(pipSize), GUILayout.Height(pipRowH));
						Rect pipRect = new Rect(pipSlot.x,
							pipSlot.y + (pipSlot.height - pipSize) * 0.5f + recipePipVerticalNudge,
							pipSize, pipSize);
						drawRecipeRegionPipCallback(pipRect);
						GUILayout.Space(padR);
					}






					var titleStyle = RecipeHeaderTitleStyle(titleFontSize);
					var titleContent = new GUIContent(titleText);
					float titleW = titleStyle.CalcSize(titleContent).x + 2f;
					Rect titleRect = GUILayoutUtility.GetRect(titleW, titleRowH,
						GUILayout.Width(titleW), GUILayout.Height(titleRowH));
					GUI.Label(titleRect, titleContent, titleStyle);

					GUILayout.FlexibleSpace();




					if (padOwnsImageSlot)
						DrawSpeechVisemePadTitleBox(iconW);
					else if (descriptor.TierCount > 0)
						DrawHeaderTierToggle(descriptor.TierCount);





					if (hasEntry && descriptor.GetEntryImageRoles != null)
					{
						var roles = descriptor.GetEntryImageRoles(entryName);
						if (roles != null && roles.Count > 1)
						{
							if (descriptor.TierCount > 0) GUILayout.Space(ChannelRightTierButtonGap);
							DrawHeaderImageRoleToggle(descriptor, roles);
						}
					}

				}

				if (_rightPaneTitleToHairlineSpacing > 0f)
					GUILayout.Space(_rightPaneTitleToHairlineSpacing);


				Rect hairlineRect = GUILayoutUtility.GetRect(
					GUIContent.none, GUIStyle.none,
					GUILayout.ExpandWidth(true), GUILayout.Height(1f));
				if (Event.current.type == EventType.Repaint)
					EditorGUI.DrawRect(hairlineRect, FaceCueEditorDrawers.TitleHairlineColor);

				GUILayout.Space(ChannelRightHeaderInnerGap + _rightPaneHairlineToSubtitleSpacing);



				Rect rowTopProbe = GUILayoutUtility.GetRect(
					GUIContent.none, GUIStyle.none,
					GUILayout.ExpandWidth(true), GUILayout.Height(0f));





				using (new EditorGUILayout.HorizontalScope())
				{
					if (_headerDescriptionLeftPadding > 0f)
						GUILayout.Space(_headerDescriptionLeftPadding);

					using (new EditorGUILayout.VerticalScope(GUILayout.ExpandWidth(true)))
					{
						if (hasEntry && !string.IsNullOrEmpty(subtitle))
						{
							EditorGUILayout.LabelField(subtitle, EnsureChannelSubtitleStyle());
							GUILayout.Space(2f + _rightPaneSubtitleToDescriptionSpacing);
						}
						if (hasEntry)
							DrawChannelSetupGuidance(descriptor,
								obstructionWidth, obstructionHeight, flowAroundObstruction, rowTopProbe);
						if (isOrphan)
						{
							DrawOrphanWarningBox(descriptor, entryName);
						}
						else if (!string.IsNullOrEmpty(body))
						{
							DrawFlowedBody(_descriptionFlowGeometry, EnsureChannelExplainerStyle(), body,
								obstructionWidth, obstructionHeight, flowAroundObstruction, rowTopProbe,
								leftInset: 0f, rightGutter: _descriptionRightGutter);



							if (_descriptionBottomGutter > 0f)
								GUILayout.Space(_descriptionBottomGutter);
						}
					}

					if (_headerDescriptionRightPadding > 0f)
						GUILayout.Space(_headerDescriptionRightPadding);



					if (inlinePadColumn)
					{
						GUILayout.Space(ChannelRightHeaderInnerGap);
						Vector2 padSize = inlinePadSize;
						using (new EditorGUILayout.VerticalScope(GUILayout.Width(padSize.x)))
						{
							Rect padRect = GUILayoutUtility.GetRect(padSize.x, padSize.y,
								GUILayout.Width(padSize.x), GUILayout.Height(padSize.y));
							using (new EditorGUI.DisabledScope(PreviewsBlocked))
								DrawVisemePadBox(padRect, VisemePadBodyHeightForOuter(padSize.y),
									withSwap: false, withLayoutToggle: VisemePadHasLayoutToggle && !VisemePadIsFlat);
						}
					}




					if (padOwnsImageSlot)
					{
						GUILayout.Space(ChannelRightHeaderInnerGap + _rightPaneDescriptionToImageSpacing);
						using (new EditorGUILayout.VerticalScope(GUILayout.Width(iconW)))
						{
							Rect boxRect = GUILayoutUtility.GetRect(iconW, iconH,
								GUILayout.Width(iconW), GUILayout.Height(iconH));


							Action<Rect> drawVisemeIcon = null;
							if (_visemePadIconDisplay != RigSetupVisemePadIconDisplay.None
								&& descriptor.DrawEntryIcon != null)
							{
								int variantIdx = descriptor.GetSelectedImageRoleIndex != null
									? descriptor.GetSelectedImageRoleIndex()
									: _speechRightTierIndex;
								string visemeName = entryName;
								drawVisemeIcon = r => descriptor.DrawEntryIcon(visemeName, variantIdx, r);
							}
							using (new EditorGUI.DisabledScope(PreviewsBlocked))
								DrawVisemePadBox(boxRect, VisemePadBodyHeightForOuter(iconH),
									withSwap: true, withLayoutToggle: VisemePadHasLayoutToggle,
									drawVisemeIcon: drawVisemeIcon);
						}
					}
					else if (wantsIcon)
					{
						GUILayout.Space(ChannelRightHeaderInnerGap + _rightPaneDescriptionToImageSpacing);

						using (new EditorGUILayout.VerticalScope(GUILayout.Width(iconW)))
						{
							Rect iconRect = GUILayoutUtility.GetRect(iconW, iconH,
								GUILayout.Width(iconW), GUILayout.Height(iconH));

							if (hasEntry)
							{



								int variantIdx = descriptor.GetSelectedImageRoleIndex != null
									? descriptor.GetSelectedImageRoleIndex()
									: _speechRightTierIndex;
								descriptor.DrawEntryIcon(entryName, variantIdx, iconRect);
								if (isOrphan)
									DrawOrphanIconOverlay(iconRect);




								if (descriptor.SupportsVisemePad && !VisemePadEffectiveInline
									&& VisemePadAppliesToSelection())
									DrawSpeechIconSwapOverlay(iconRect);
							}
							else
							{
								EditorGUI.DrawRect(iconRect, FaceCueEditorDrawers.Themer.ListElementBackground);
							}
						}
					}
				}







				descriptor.DrawInsideHeaderBox?.Invoke(entryIdx, entryName);
			});

			if (padBox)
			{
				EditorGUILayout.EndVertical();
				if (_headerBoxRightPadding > 0f) GUILayout.Space(_headerBoxRightPadding);
				EditorGUILayout.EndHorizontal();
			}
		}















		private sealed class FlowSlotGeometry
		{
			public float RowWidth;
			public float OffsetX;
			public float OffsetY;


			public bool Measured => RowWidth > 1f;
		}

		[NonSerialized] private readonly FlowSlotGeometry _descriptionFlowGeometry = new FlowSlotGeometry();
		[NonSerialized] private readonly FlowSlotGeometry _guidanceFlowGeometry = new FlowSlotGeometry();





























		private void DrawFlowedBody(FlowSlotGeometry geometry, GUIStyle style, string body,
			float obstructionWidth, float obstructionHeight, bool flowAround, Rect rowTopProbe,
			float leftInset, float rightGutter)
		{
			if (!flowAround || !geometry.Measured)
			{
				DrawPlainBody(body, style, leftInset);
				if (flowAround)
					CaptureFlowGeometry(geometry, rowTopProbe, GUILayoutUtility.GetLastRect());
				return;
			}

			var flow = BuildFlow(body, style, geometry.RowWidth, geometry.OffsetX, geometry.OffsetY,
				obstructionWidth, obstructionHeight, rightGutter, out float wideW);
			if (flow.Height <= 0f)
			{
				DrawPlainBody(body, style, leftInset);
				return;
			}

			Rect slot = ReserveFlowSlot(flow.Height, leftInset);







			if (Event.current.type == EventType.Repaint)
			{
				var resolved = BuildFlow(body, style, rowTopProbe.width,
					slot.x - rowTopProbe.x, slot.y - rowTopProbe.y,
					obstructionWidth, obstructionHeight, rightGutter, out float resolvedWideW);
				if (resolved.Height > 0f)
				{
					flow = resolved;
					wideW = resolvedWideW;
				}
			}




			FlowText.Draw(new Rect(slot.x, slot.y, wideW, flow.Height), flow, style);

			CaptureFlowGeometry(geometry, rowTopProbe, slot);
		}



		private FlowTextLayout BuildFlow(string body, GUIStyle style,
			float rowWidth, float offsetX, float offsetY,
			float obstructionWidth, float obstructionHeight, float rightGutter, out float wideW)
		{
			float spanW = rowWidth - offsetX - _headerDescriptionRightPadding;
			float narrowW = spanW - obstructionWidth - _descriptionImageGutter;
			wideW = spanW - rightGutter;




			float clearedHeight = Mathf.Max(0f,
				obstructionHeight + _descriptionImageGutter - offsetY);

			return FlowText.Layout(body, style, narrowW, clearedHeight, wideW,
				_descriptionJustified ? FlowTextAlignment.Justified : FlowTextAlignment.Left);
		}




		private Rect ReserveFlowSlot(float height, float leftInset)
		{
			Rect slot = GUILayoutUtility.GetRect(1f, height,
				GUILayout.Height(height), GUILayout.ExpandWidth(true));
			return leftInset > 0f
				? new Rect(slot.x + leftInset, slot.y,
					Mathf.Max(1f, slot.width - leftInset), slot.height)
				: slot;
		}



		private void DrawPlainBody(string body, GUIStyle style, float leftInset)
		{
			if (leftInset <= 0f)
			{
				EditorGUILayout.LabelField(new GUIContent(body), style);
				return;
			}

			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(leftInset);
				EditorGUILayout.LabelField(new GUIContent(body), style);
			}
		}



		private void CaptureFlowGeometry(FlowSlotGeometry geometry, Rect rowTopProbe, Rect slot)
		{
			if (Event.current == null || Event.current.type != EventType.Repaint) return;

			float rowWidth = rowTopProbe.width;
			float offsetX = slot.x - rowTopProbe.x;
			float offsetY = slot.y - rowTopProbe.y;

			bool moved = Mathf.Abs(rowWidth - geometry.RowWidth) > 0.5f
				|| Mathf.Abs(offsetX - geometry.OffsetX) > 0.5f
				|| Mathf.Abs(offsetY - geometry.OffsetY) > 0.5f;
			if (!moved) return;

			geometry.RowWidth = rowWidth;
			geometry.OffsetX = offsetX;
			geometry.OffsetY = offsetY;
			Repaint();
		}

		private void DrawHeaderImageRoleToggle(RigSetupChannelDescriptor descriptor,
			IReadOnlyList<string> roles)
		{
			int current = descriptor.GetSelectedImageRoleIndex?.Invoke() ?? 0;
			current = Mathf.Clamp(current, 0, roles.Count - 1);
			for (int i = 0; i < roles.Count; i++)
			{
				int captured = i;
				string label = CapitalizeFirst(roles[i] ?? string.Empty);
				FaceCueEditorDrawers.ToggleButton(
					onLabel: label,
					offLabel: label,
					getter: () => current == captured,
					setter: v =>
					{
						if (!v) return;
						descriptor.SetSelectedImageRoleIndex?.Invoke(captured);
						Repaint();
					},
					width: ChannelRightTierButtonWidth,
					height: ChannelRightTierToggleHeight,
					verticalGutter: 0f);
				if (i < roles.Count - 1) GUILayout.Space(ChannelRightTierButtonGap);
			}
		}

		private static string CapitalizeFirst(string s)
			=> string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);

		private void DrawHeaderTierToggle(int tierCount)
		{




			for (int i = 0; i < tierCount; i++)
			{
				int captured = i;
				FaceCueEditorDrawers.ToggleButton(
					onLabel: TierTable[i].label,
					offLabel: TierTable[i].label,
					getter: () => _speechRightTierIndex == captured,
					setter: v => { if (v) SetRightTierIndex(captured); },
					width: ChannelRightTierButtonWidth,
					height: ChannelRightTierToggleHeight,
					verticalGutter: 0f);
				if (i < tierCount - 1) GUILayout.Space(ChannelRightTierButtonGap);
			}
		}










		private void SetRightTierIndex(int tierIndex)
		{
			_speechRightTierIndex = tierIndex;

			var settings = RigSetupSettings.Load();
			settings.speechRightTierIndex = tierIndex;
			settings.Save();

			Repaint();
		}




		private const string SetupGuidancePrefPrefix = "Firecrest.FaceCue.RigSetup.SetupGuidance.";


























		private void DrawChannelSetupGuidance(RigSetupChannelDescriptor descriptor,
			float obstructionWidth, float obstructionHeight, bool flowAround, Rect rowTopProbe)
		{
			if (string.IsNullOrEmpty(descriptor.SetupGuidanceTitle)
				|| string.IsNullOrEmpty(descriptor.SetupGuidanceBody))
				return;





			string prefKey = SetupGuidancePrefPrefix + descriptor.Channel
				+ "." + descriptor.SetupGuidanceTitle;
			bool expanded = EditorPrefs.GetBool(prefKey, false);
			bool wasExpanded = expanded;

			FaceCueEditorDrawers.Title(
				descriptor.SetupGuidanceTitle,
				subtitle: null,
				body: () =>
				{
					DrawFlowedBody(_guidanceFlowGeometry, EnsureGuidanceExplainerStyle(),
						descriptor.SetupGuidanceBody,
						obstructionWidth, obstructionHeight, flowAround, rowTopProbe,
						leftInset: _setupGuidanceInset, rightGutter: _setupGuidanceRightGutter);
					DrawGuidanceClosingRule(rowTopProbe);
				},
				ref expanded,
				nested: true,
				cullKey: prefKey);


			if (expanded != wasExpanded)
				EditorPrefs.SetBool(prefKey, expanded);

			GUILayout.Space(2f + _rightPaneSubtitleToDescriptionSpacing);
		}

		private const float SetupGuidanceRuleSpaceAbove = 8f;
		private const float SetupGuidanceRuleSpaceBelow = 4f;





		private void DrawGuidanceClosingRule(Rect rowTopProbe)
		{
			GUILayout.Space(SetupGuidanceRuleSpaceAbove);

			Rect slot = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
				GUILayout.ExpandWidth(true), GUILayout.Height(1f));

			if (Event.current.type == EventType.Repaint)
			{
				float left = slot.x + _setupGuidanceInset;
				float right = rowTopProbe.xMax
					- _headerDescriptionRightPadding - _setupGuidanceRightGutter;
				EditorGUI.DrawRect(new Rect(left, slot.y, Mathf.Max(1f, right - left), 1f),
					FaceCueEditorDrawers.TitleHairlineColor);
			}

			GUILayout.Space(SetupGuidanceRuleSpaceBelow);
		}






		private GUIStyle EnsureChannelExplainerStyle()
		{
			int size = Mathf.Clamp(_explainerTextSize, 9, 16);
			if (_channelHeaderExplainerStyle == null
				|| _channelHeaderExplainerCachedFontSize != size)
			{
				_channelHeaderExplainerStyle = new GUIStyle(EditorStyles.label)
				{
					fontSize = size,
					wordWrap = true,
					richText = true,
					alignment = TextAnchor.UpperLeft,
				};
				_channelHeaderExplainerCachedFontSize = size;
			}
			return _channelHeaderExplainerStyle;
		}

		[NonSerialized] private GUIStyle _guidanceExplainerStyle;
		[NonSerialized] private int _guidanceExplainerCachedFontSize = -1;
		[NonSerialized] private Color _guidanceExplainerCachedColor;





		private GUIStyle EnsureGuidanceExplainerStyle()
		{
			int size = Mathf.Clamp(_explainerTextSize, 9, 16);
			if (_guidanceExplainerStyle == null
				|| _guidanceExplainerCachedFontSize != size
				|| _guidanceExplainerCachedColor != _setupGuidanceTextColor)
			{
				_guidanceExplainerStyle = new GUIStyle(EditorStyles.label)
				{
					fontSize = size,
					wordWrap = true,
					richText = true,
					alignment = TextAnchor.UpperLeft,
				};


				FlowText.ApplyUniformTextColor(_guidanceExplainerStyle, _setupGuidanceTextColor);
				_guidanceExplainerCachedFontSize = size;
				_guidanceExplainerCachedColor = _setupGuidanceTextColor;
			}
			return _guidanceExplainerStyle;
		}



		[NonSerialized] private GUIStyle _channelHeaderSubtitleStyle;
		private GUIStyle EnsureChannelSubtitleStyle()
		{
			if (_channelHeaderSubtitleStyle == null)
			{
				_channelHeaderSubtitleStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					fontStyle = FontStyle.Italic,
					alignment = TextAnchor.MiddleLeft,
					padding = new RectOffset(2, 2, 0, 0),
				};
			}
			return _channelHeaderSubtitleStyle;
		}






		[NonSerialized] private GUIStyle _recipeHeaderTitleStyle;
		[NonSerialized] private int _recipeHeaderTitleCachedFontSize = -1;
		private GUIStyle RecipeHeaderTitleStyle(int fontSize)
		{
			if (_recipeHeaderTitleStyle == null || _recipeHeaderTitleCachedFontSize != fontSize)
			{
				_recipeHeaderTitleStyle = new GUIStyle(EditorStyles.boldLabel)
				{
					alignment = TextAnchor.MiddleLeft,
					fontSize = fontSize,
					padding = new RectOffset(0, 0, 0, 0),
				};
				_recipeHeaderTitleCachedFontSize = fontSize;
			}
			_recipeHeaderTitleStyle.normal.textColor = FaceCueEditorDrawers.HeaderText;
			return _recipeHeaderTitleStyle;
		}
















		private const float BaseLeftRowIconHeight = 24f;



		internal const float EntryIconAspect = 1.78f;
		private const float LeftRowIndent = 10f;
		private const float LeftRowVerticalPadding = 4f;
		private const float LeftRowLabelPadding = 8f;

		private const float LeftChromeRowHeight = 18f;


		[NonSerialized] private GUIStyle _leftRowLabelStyle;
		[NonSerialized] private int _leftRowLabelCachedFontSize = -1;

		private void RebuildLeftStylesIfNeeded()
		{
			int labelSize = Mathf.Clamp(_leftLabelFontSize, 9, 20);
			if (_leftRowLabelStyle == null || _leftRowLabelCachedFontSize != labelSize)
			{
				_leftRowLabelStyle = new GUIStyle(EditorStyles.label)
				{
					fontSize = labelSize,
					alignment = TextAnchor.MiddleCenter,
					padding = new RectOffset(0, 0, 0, 0),
				};
				_leftRowLabelCachedFontSize = labelSize;
			}
		}

		internal void DrawChannelLeftPicker(RigSetupChannelDescriptor descriptor,
			ChannelState channelState)
		{
			if (channelState == null) return;
			RebuildLeftStylesIfNeeded();



			const float zoom = 1f;



			var orphanSet = BuildOrphanSet(channelState.conflicts.Orphans);

			using (new EditorGUILayout.VerticalScope())
			{


				DrawChannelTopChrome(descriptor);




				channelState.leftScroll = EditorGUILayout.BeginScrollView(channelState.leftScroll,
					GUILayout.ExpandHeight(true));




				if (channelState.conflicts.HasNewlyAvailable)
					DrawChannelNewlyAvailableSection(channelState);

				bool anyEntries = false;
				var flat = descriptor.GetFlatEntries?.Invoke();
				var library = descriptor.LibraryView;
				bool grouped = library != null && library.Groups.Count > 0
					&& flat != null && flat.Count > 0;
				if (grouped)
				{



					var buckets = BuildRecipesByLibraryGroups(flat, library);
					for (int g = 0; g < buckets.Count; g++)
					{
						if (buckets[g].recipes.Count == 0) continue;
						anyEntries = true;
						DrawChannelGroupFoldout(descriptor, channelState,
							buckets[g].groupName, buckets[g].displayName,
							buckets[g].recipes, zoom, orphanSet);
					}
				}
				else if (flat != null && flat.Count > 0)
				{
					anyEntries = true;
					for (int i = 0; i < flat.Count; i++)
						DrawChannelLeftRow(descriptor, channelState, flat[i], zoom,
							orphanSet.Contains(flat[i]));
				}

				if (!anyEntries && !string.IsNullOrEmpty(descriptor.EmptyEntriesHint))
				{
					GUILayout.Space(8f);
					EditorGUILayout.LabelField(descriptor.EmptyEntriesHint,
						EditorStyles.centeredGreyMiniLabel);
				}

				if (descriptor.EnableEntryAdd && descriptor.RequestAddEntry != null)
				{
					GUILayout.Space(6f);
					var capturedRequest = descriptor.RequestAddEntry;
					using (new EditorGUILayout.HorizontalScope())
					{
						GUILayout.FlexibleSpace();
						using (new EditorGUILayout.VerticalScope(GUILayout.Width(140f)))
						{
							FaceCueEditorDrawers.Button(
								new GUIContent("+ Add " + (descriptor.EntryNoun ?? "Entry"),
									"Append a new entry. It gets a channel-specific name you can rename in the right-pane editor."),
								() =>
								{
									capturedRequest.Invoke();
									Repaint();
								},
								height: 20f);
						}
						GUILayout.FlexibleSpace();
					}
				}




				Rect emptyRect = GUILayoutUtility.GetRect(0f, 0f,
					GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
				if (Event.current.type == EventType.MouseDown
					&& Event.current.button == 0
					&& emptyRect.Contains(Event.current.mousePosition))
				{
					DeselectAndClearShapes();
					Event.current.Use();
				}




				RigSetupListReorderHandle.DrawDragOverlay();

				EditorGUILayout.EndScrollView();




				DrawChannelBottomChrome();
			}
		}

		private static HashSet<string> BuildOrphanSet(string[] orphans)
		{
			if (orphans == null || orphans.Length == 0)
				return new HashSet<string>(StringComparer.Ordinal);
			var s = new HashSet<string>(StringComparer.Ordinal);
			for (int i = 0; i < orphans.Length; i++)
				if (!string.IsNullOrEmpty(orphans[i])) s.Add(orphans[i]);
			return s;
		}






		private const float LeftChromeInsidePaddingTop = 0f;
		private const float LeftChromeRowGap = 2f;
		private const float LeftChromeInsidePaddingBeforeDeselect = 8f;
		private const float LeftChromeInsidePaddingBottom = 0f;



		private void DrawChannelTopChrome(RigSetupChannelDescriptor descriptor)
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				GUILayout.Space(LeftChromeInsidePaddingTop);
				DrawOneClickDropdown();
				GUILayout.Space(LeftChromeInsidePaddingBottom);
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}

		private void DrawChannelBottomChrome()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				GUILayout.Space(LeftChromeInsidePaddingTop);

				Rect deselectRect = GUILayoutUtility.GetRect(
					0f, LeftChromeRowHeight,
					GUILayout.ExpandWidth(true),
					GUILayout.Height(LeftChromeRowHeight));
				FaceCueEditorDrawers.Button(deselectRect,
					new GUIContent("Deselect & Clear",
						"Clear the current selection on every channel and zero every blendshape "
						+ "on the brain. Safe to click with nothing selected, it zeros the rig either way."),
					DeselectAndClearShapes,
					horizontalIndent: 0f,
					height: LeftChromeRowHeight, verticalGutter: 0f);

				GUILayout.Space(LeftChromeInsidePaddingBottom);
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}





		private static List<(string groupName, string displayName, List<string> recipes)>
			BuildRecipesByLibraryGroups(List<string> present, ILibraryView library)
		{
			var result = new List<(string, string, List<string>)>();
			if (present == null || present.Count == 0 || library == null) return result;

			var remaining = new HashSet<string>(present, StringComparer.Ordinal);
			var groups = library.Groups;
			for (int g = 0; g < groups.Count; g++)
			{
				var grp = groups[g];
				var members = new List<string>();
				for (int m = 0; m < grp.RecipeNames.Count; m++)
					if (remaining.Remove(grp.RecipeNames[m])) members.Add(grp.RecipeNames[m]);
				if (members.Count > 0)
					result.Add((grp.Name, grp.DisplayName, members));
			}

			if (remaining.Count > 0)
			{
				var leftover = new List<string>(remaining);
				leftover.Sort(StringComparer.Ordinal);
				result.Add((UngroupedGroupKey, "Ungrouped", leftover));
			}
			return result;
		}


		private const string UngroupedGroupKey = "(ungrouped)";





		private bool GetChannelGroupFoldout(RigSetupChannel channel, string groupName)
			=> EditorPrefs.GetBool(ChannelGroupFoldoutKey(channel, groupName), defaultValue: true);

		private void SetChannelGroupFoldout(RigSetupChannel channel, string groupName, bool expanded)
			=> EditorPrefs.SetBool(ChannelGroupFoldoutKey(channel, groupName), expanded);

		private string ChannelGroupFoldoutKey(RigSetupChannel channel, string groupName)
		{
			int brainId = _brain != null ? _brain.GetInstanceKey() : 0;
			return $"Firecrest.FaceCue.RigSetup.{channel}.Foldout.{brainId}.{groupName}";
		}

		private void DrawChannelGroupFoldout(RigSetupChannelDescriptor descriptor,
			ChannelState channelState, string groupName, string displayName,
			List<string> entries, float zoom, HashSet<string> orphanSet)
		{
			bool expanded = GetChannelGroupFoldout(descriptor.Channel, groupName);
			bool prevExpanded = expanded;
			string display = string.IsNullOrEmpty(displayName) ? groupName : displayName;

			FaceCueEditorDrawers.Title(
				title: display + "  (" + entries.Count + ")",
				subtitle: null,
				body: () =>
				{
					for (int i = 0; i < entries.Count; i++)
						DrawChannelLeftRow(descriptor, channelState, entries[i], zoom,
							orphanSet.Contains(entries[i]));
				},
				ref expanded,
				withLine: true,
				nested: false);

			if (expanded != prevExpanded)
			{
				SetChannelGroupFoldout(descriptor.Channel, groupName, expanded);
				Repaint();
			}
		}





		private const float LeftRowOrphanLeadingGlyphWidth = 18f;
		private static readonly Color OrphanLabelColor = new Color(0.95f, 0.78f, 0.20f, 1f);
		private static readonly Color OrphanIconOverlayFade = new Color(0f, 0f, 0f, 0.45f);

		[NonSerialized] private static GUIStyle _orphanGlyphStyle;
		private static GUIStyle OrphanGlyphStyle()
		{
			if (_orphanGlyphStyle == null)
			{
				_orphanGlyphStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = 14,
					normal = { textColor = OrphanLabelColor },
				};
			}
			return _orphanGlyphStyle;
		}

		[NonSerialized] private static GUIStyle _orphanOverlayGlyphStyle;
		private static GUIStyle OrphanOverlayGlyphStyle(int fontSize)
		{
			if (_orphanOverlayGlyphStyle == null)
			{
				_orphanOverlayGlyphStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleCenter,
					fontStyle = FontStyle.Bold,
					normal = { textColor = OrphanLabelColor },
				};
			}
			_orphanOverlayGlyphStyle.fontSize = fontSize;
			return _orphanOverlayGlyphStyle;
		}





		private static void DrawOrphanWarningBox(RigSetupChannelDescriptor descriptor,
			string entryName)
		{
			string impact = !string.IsNullOrEmpty(descriptor.OrphanRuntimeImpactText)
				? descriptor.OrphanRuntimeImpactText
				: "Runtime is unaffected. The library only shapes what this window offers you.";
			string text =
				"'" + entryName + "' is not declared by the active "
					+ descriptor.ChannelLabel.ToLowerInvariant() + " library.\n\n"
				+ impact + "\n\n"
				+ "Right-click the entry in the picker to Drop / Rename / Keep.";
			EditorGUILayout.HelpBox(text, MessageType.Warning);
		}




		internal static void DrawOrphanIconOverlay(Rect iconRect)
		{
			if (Event.current.type != EventType.Repaint) return;
			EditorGUI.DrawRect(iconRect, OrphanIconOverlayFade);
			int fontSize = Mathf.Clamp(Mathf.RoundToInt(iconRect.height * 0.55f), 12, 36);
			GUI.Label(iconRect, "⚠", OrphanOverlayGlyphStyle(fontSize));
		}

		private void DrawChannelLeftRow(RigSetupChannelDescriptor descriptor,
			ChannelState channelState, string entryName, float zoom, bool isOrphan)
		{
			bool wantsIcon = descriptor.HasEntryIcons && descriptor.DrawEntryIcon != null;
			bool needsLeadingGlyph = isOrphan && !wantsIcon;
			float iconScale = Mathf.Clamp(_leftIconScale, 0.5f, 3f);
			float iconH = wantsIcon ? BaseLeftRowIconHeight * zoom * iconScale : 0f;
			float iconW = wantsIcon ? iconH * EntryIconAspect : 0f;
			float fontH = (_leftRowLabelStyle?.lineHeight ?? 14f) + 2f;
			float rowH = Mathf.Max(iconH, fontH) + LeftRowVerticalPadding * 2f;




			bool drawReorder = descriptor.EnableEntryReorder;
			bool drawRemove = descriptor.EnableEntryRemove;
			const float MicroBtnW = 20f;
			const float MicroBtnGap = 2f;
			const float DragHandleW = 18f;
			float buttonsW = drawRemove ? MicroBtnW + MicroBtnGap : 0f;
			float handleW = drawReorder ? DragHandleW : 0f;

			Rect row = GUILayoutUtility.GetRect(0f, rowH, GUILayout.ExpandWidth(true));
			Rect buttonsArea = buttonsW > 0f
				? new Rect(row.xMax - buttonsW, row.y, buttonsW, rowH)
				: Rect.zero;
			Rect handleArea = handleW > 0f
				? new Rect(row.x, row.y, handleW, rowH)
				: Rect.zero;



			int currentRowIdx = drawReorder && channelState.model != null
				? channelState.model.FindEntryIndex(entryName)
				: -1;
			int listCount = drawReorder && channelState.model != null
				? channelState.model.EntryCount
				: 0;
			bool isDragSource = drawReorder
				&& RigSetupListReorderHandle.IsRowBeingDragged(currentRowIdx);

			bool isSelected = string.Equals(channelState.selectedEntry, entryName,
				StringComparison.Ordinal);
			bool isHover = Event.current.type == EventType.Repaint
				&& row.Contains(Event.current.mousePosition);

			if (Event.current.type == EventType.MouseDown
				&& row.Contains(Event.current.mousePosition)
				&& !buttonsArea.Contains(Event.current.mousePosition)
				&& !handleArea.Contains(Event.current.mousePosition))
			{
				if (Event.current.button == 0)
				{
					channelState.selectedEntry = entryName;
					Event.current.Use();
					Repaint();
				}
				else if (Event.current.button == 1)
				{
					if (isOrphan) ShowOrphanContextMenu(channelState, entryName);
						else ShowRecipeContextMenu(channelState, descriptor, entryName);
					Event.current.Use();
				}
			}



			Color savedAlpha = GUI.color;
			try
			{
				if (isDragSource)
				{
					Color c = savedAlpha;
					c.a *= 0.5f;
					GUI.color = c;
				}

				var themer = FaceCueEditorDrawers.Themer;
				if (isSelected)
					EditorGUI.DrawRect(row, themer.ListElementSelectedBackground);
				else if (isHover)
				{

					Color hoverColor = _rowHoverTint.a > 0f
						? _rowHoverTint
						: themer.ListElementBackground;
					EditorGUI.DrawRect(row, hoverColor);
				}
				DrawNewEntryHighlight(row, entryName, -1, -1, null);

				string orphanTooltip = isOrphan
					? "Entry '" + entryName + "' is not in the active library. "
						+ "Right-click to Drop / Rename / Keep."
					: null;

				float labelX;
				if (wantsIcon)
				{
					Rect iconRect = new Rect(
						row.x + handleW + LeftRowIndent,
						row.y + (rowH - iconH) * 0.5f,
						iconW, iconH);
					int tierIdx = descriptor.GetLeftTierIndex?.Invoke() ?? 0;
					descriptor.DrawEntryIcon(entryName, tierIdx, iconRect);
					if (isOrphan)
						DrawOrphanIconOverlay(iconRect);
					labelX = iconRect.xMax + LeftRowLabelPadding;
				}
				else if (needsLeadingGlyph)
				{
					Rect glyphRect = new Rect(row.x + handleW + LeftRowIndent, row.y,
						LeftRowOrphanLeadingGlyphWidth, rowH);
					GUI.Label(glyphRect, new GUIContent("⚠", orphanTooltip),
						OrphanGlyphStyle());
					labelX = glyphRect.xMax + LeftRowLabelPadding;
				}
				else
				{
					labelX = row.x + handleW + LeftRowIndent;
				}

				float labelW = Mathf.Max(0f, row.xMax - labelX - LeftRowLabelPadding - buttonsW);
				Rect label = new Rect(labelX, row.y, labelW, rowH);
				var style = _leftRowLabelStyle;
				Color saved = style.normal.textColor;
				if (isOrphan)
					style.normal.textColor = OrphanLabelColor;
				else if (isSelected)
					style.normal.textColor = themer.PickerOptionLabelColor(
						FaceCueThemer.PickerOptionState.Selected);
				else
					style.normal.textColor = themer.TextColor;
				string display = descriptor.FormatEntryDisplayName != null
					? descriptor.FormatEntryDisplayName(entryName)
					: entryName;
				GUI.Label(label, new GUIContent(display, orphanTooltip), style);
				style.normal.textColor = saved;



				if (descriptor.SupportsRestAndClosureMarkers)
				{
					DrawSpeechRestMarker(channelState, entryName, label);
					DrawSpeechClosureMarker(channelState, entryName, label);
				}
			}
			finally
			{
				GUI.color = savedAlpha;
			}



			if (drawReorder && channelState.model != null && currentRowIdx >= 0)
			{
				IRigMapModel capturedModel = channelState.model;
				RigSetupListReorderHandle.Draw(handleArea, row, currentRowIdx, listCount, rowH,
					(from, to) =>
					{
						capturedModel.MoveEntry(from, to);
						Repaint();
					});
			}

			if (buttonsW > 0f && channelState.model != null)
				DrawChannelLeftRowManageButtons(channelState, entryName,
					buttonsArea, MicroBtnW, MicroBtnGap);
		}




		private void DrawChannelLeftRowManageButtons(ChannelState channelState,
			string entryName, Rect area, float btnW, float gap)
		{
			int idx = channelState.model.FindEntryIndex(entryName);
			float x = area.x + gap;
			float btnY = area.y + (area.height - btnW) * 0.5f;
			int capturedIdx = idx;
			IRigMapModel capturedModel = channelState.model;
			ChannelState capturedState = channelState;
			string capturedEntry = entryName;

			FaceCueEditorDrawers.SquareButton(
				new Rect(x, btnY, btnW, btnW),
				new GUIContent("✖", "Remove entry."),
				() =>
				{
					if (string.Equals(capturedState.selectedEntry, capturedEntry, StringComparison.Ordinal))
						capturedState.selectedEntry = null;
					capturedModel.RemoveEntry(capturedIdx);
					Repaint();
				},
				overrideSize: btnW);
		}







		internal void DrawRigSetupEntryIconRounded(Rect rect, Texture2D tex)
		{
			if (rect.width < 1f || rect.height < 1f) return;
			if (tex == null)
			{


				DrawEmptyIconSlot(rect, VisemeIconCornerRadius * 1.5f);
				return;
			}
			DrawRoundedCroppedTexture(rect, tex,
				VisemeIconCornerRadius * 1.5f,
				VisemeIconTint, VisemeIconBlendMode);
		}



		internal static void DrawEmptyIconSlot(Rect rect, float radius)
		{
			if (rect.width < 1f || rect.height < 1f) return;
			Color fill = FaceCueEditorDrawers.Themer.ListElementBackground;
			if (radius > 0f)
				GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true,
					0f, fill, Vector4.zero, new Vector4(radius, radius, radius, radius));
			else
				EditorGUI.DrawRect(rect, fill);
		}





		internal static string TitleCaseEntryName(string raw)
		{
			if (string.IsNullOrEmpty(raw)) return raw;
			var sb = new System.Text.StringBuilder(raw.Length + 4);
			bool atTokenStart = true;
			for (int i = 0; i < raw.Length; i++)
			{
				char c = raw[i];
				if (c == '_' || c == '-' || c == ' ')
				{
					if (sb.Length > 0 && sb[sb.Length - 1] != ' ') sb.Append(' ');
					atTokenStart = true;
					continue;
				}
				bool prevLower = i > 0 && char.IsLower(raw[i - 1]);
				bool curUpper = char.IsUpper(c);
				if (prevLower && curUpper)
				{
					sb.Append(' ');
					atTokenStart = true;
				}
				if (atTokenStart)
				{
					sb.Append(char.ToUpperInvariant(c));
					atTokenStart = false;
				}
				else
				{
					sb.Append(c);
				}
			}
			return sb.ToString();
		}









		internal static Func<string, string> LibraryDisplayName(
			Func<ILibraryView> library, Func<string, string> fallback)
		{
			return raw =>
			{
				if (string.IsNullOrEmpty(raw)) return raw;

				ILibraryView view = library?.Invoke();
				if (view != null && view.TryGetDisplayName(raw, out string authored))
					return authored;

				return fallback != null ? fallback(raw) : raw;
			};
		}



		private void ShowOrphanContextMenu(ChannelState channelState, string orphanName)
		{
			var capState = channelState;
			string capOrphan = orphanName;

			var items = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Drop", selected: false, () =>
				{
					int idx = capState.model?.FindEntryIndex(capOrphan) ?? -1;
					if (idx >= 0) capState.model.RemoveEntry(idx);
				}),
			};

			var newly = channelState.conflicts.NewlyAvailable;
			if (newly != null && newly.Length > 0)
			{
				var renameChildren = new List<RigSetupTextDropdown.Item>(newly.Length);
				for (int i = 0; i < newly.Length; i++)
				{
					string capturedNew = newly[i];
					renameChildren.Add(RigSetupTextDropdown.Item.Pick(capturedNew, selected: false,
						() => capState.model?.RenameEntry(capOrphan, capturedNew)));
				}
				items.Add(RigSetupTextDropdown.Item.Submenu("Rename to", renameChildren));
			}
			else
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Rename to (No Newly-Available Entries)"));
			}

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			items.Add(RigSetupTextDropdown.Item.Pick("Keep as-is", selected: false, () => { }));
			ShowContextMenu(items);
		}




		private void DrawChannelNewlyAvailableSection(ChannelState channelState)
		{
			var newly = channelState.conflicts.NewlyAvailable;
			if (newly == null || newly.Length == 0) return;

			bool expanded = channelState.newlyAvailableExpanded;
			bool prevExpanded = expanded;

			FaceCueEditorDrawers.Title(
				title: "Newly Available  (" + newly.Length + ")",
				subtitle: "Library entries not yet authored on this rig map. "
					+ "Click + to add a fresh entry under that name.",
				body: () =>
				{
					for (int i = 0; i < newly.Length; i++)
						DrawChannelNewlyAvailableRow(channelState, newly[i]);
				},
				ref expanded,
				withLine: true,
				nested: false);

			if (expanded != prevExpanded)
			{
				channelState.newlyAvailableExpanded = expanded;
				Repaint();
			}

			GUILayout.Space(4f);
		}



		private const float LeftNewlyAvailableRowHeight = 22f;
		[NonSerialized] private static GUIStyle _newlyAvailableLabelStyle;
		private static GUIStyle NewlyAvailableLabelStyle()
		{
			if (_newlyAvailableLabelStyle == null)
			{
				_newlyAvailableLabelStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					fontStyle = FontStyle.Italic,
					normal = { textColor = new Color(0.65f, 0.65f, 0.65f, 1f) },
				};
			}
			return _newlyAvailableLabelStyle;
		}

		private void DrawChannelNewlyAvailableRow(ChannelState channelState, string entryName)
		{
			Rect row = GUILayoutUtility.GetRect(0f, LeftNewlyAvailableRowHeight,
				GUILayout.ExpandWidth(true),
				GUILayout.Height(LeftNewlyAvailableRowHeight));


			const float buttonSize = 20f;
			Rect labelRect = new Rect(row.x + LeftRowIndent, row.y,
				Mathf.Max(0f, row.width - LeftRowIndent - buttonSize - LeftRowLabelPadding * 2f),
				row.height);
			Rect buttonRect = new Rect(row.xMax - buttonSize - LeftRowLabelPadding * 0.5f,
				row.y + (row.height - buttonSize) * 0.5f, buttonSize, buttonSize);

			GUI.Label(labelRect, entryName, NewlyAvailableLabelStyle());

			string captured = entryName;
			FaceCueEditorDrawers.SquareButton(buttonRect,
				new GUIContent("+",
					"Add '" + entryName + "' as a fresh entry on this rig map."),
				() => { channelState.model?.AddEntryByName(captured); MarkNewRecipe(captured); },
				overrideSize: buttonSize);
		}











		internal void DrawChannelMissingMapHint(string message)
		{
			GUILayout.FlexibleSpace();
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				EditorGUILayout.LabelField(message,
					EditorStyles.centeredGreyMiniLabel,
					GUILayout.Width(360));
				GUILayout.FlexibleSpace();
			}
			GUILayout.FlexibleSpace();
		}






		internal void DrawChannelSplitter(Rect leftPaneRect, ref float leftFraction,
			ref bool splitterDragging, float splitMinLeft, float splitMinRight, float splitterWidth)
		{
			Rect splitter = GUILayoutUtility.GetRect(
				splitterWidth, splitterWidth,
				GUILayout.Width(splitterWidth),
				GUILayout.ExpandHeight(true));

			EditorGUI.DrawRect(splitter, FaceCueEditorDrawers.SplitterBand);

			float handleHeight = splitter.height * 0.5f;
			float handleY = splitter.y + (splitter.height - handleHeight) * 0.5f;
			float handleX = splitter.x + (splitterWidth * 0.5f) - 1f;
			EditorGUI.DrawRect(
				new Rect(handleX, handleY, 2f, handleHeight),
				FaceCueEditorDrawers.SplitterHandle);

			EditorGUIUtility.AddCursorRect(splitter, MouseCursor.ResizeHorizontal);

			float winW = _windowRect.width;
			float maxLeft = Mathf.Max(splitMinLeft, winW - splitMinRight);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && splitter.Contains(e.mousePosition))
			{
				splitterDragging = true;
				e.Use();
			}
			else if (e.type == EventType.MouseDrag && splitterDragging)
			{
				float newLeftPx = Mathf.Clamp(
					e.mousePosition.x - leftPaneRect.x,
					splitMinLeft, maxLeft);
				leftFraction = newLeftPx / winW;
				Repaint();
				e.Use();
			}
			else if (e.type == EventType.MouseUp && splitterDragging)
			{
				splitterDragging = false;
				e.Use();
			}
		}




		[NonSerialized] private float _leftPaneMeasuredWidth;

		[BetelgeuseIntarsiaQuire(nebariTwillCatersIntarsia)] private const string s_ballonneRemontoireChignon = "This notice is to be left where it is.";



		internal void DrawChannelBody(
			ref float leftFraction, ref bool splitterDragging,
			Action leftPicker, Action<float> rightEditor,
			bool mapBound, string missingHint,
			float splitMinLeft, float splitMinRight, float splitterWidth)
		{
			float winW = _windowRect.width;
			float maxLeft = Mathf.Max(splitMinLeft, winW - splitMinRight);
			float leftWidth = Mathf.Round(winW * leftFraction);
			leftWidth = Mathf.Clamp(leftWidth, splitMinLeft, maxLeft);



			float leftLaidOut = Mathf.Max(leftWidth, _leftPaneMeasuredWidth);
			float availableRight = Mathf.Max(120f, winW - leftLaidOut - splitterWidth);

			EditorGUILayout.BeginHorizontal();
			try
			{
				EditorGUILayout.BeginVertical(GUILayout.Width(leftWidth));
				try
				{
#if FACECUE_PROFILERMARKERS
					using var _m = s_MarkerLeftPicker.Auto();
#endif
					leftPicker?.Invoke();
				}
				finally { EditorGUILayout.EndVertical(); }

				Rect leftPaneRect = GUILayoutUtility.GetLastRect();
				if (Event.current.type == EventType.Repaint)
					_leftPaneMeasuredWidth = leftPaneRect.width;

				DrawChannelSplitter(leftPaneRect, ref leftFraction, ref splitterDragging,
					splitMinLeft, splitMinRight, splitterWidth);

				EditorGUILayout.BeginVertical();
				try
				{
#if FACECUE_PROFILERMARKERS
					using var _m = s_MarkerRightEditor.Auto();
#endif


					if (mapBound) rightEditor?.Invoke(availableRight);
					else DrawChannelMissingMapHint(missingHint);
				}
				finally { EditorGUILayout.EndVertical(); }
			}
			finally { EditorGUILayout.EndHorizontal(); }
		}






		internal int[] ComputeRendererOrderedComponentIndices(IRigMapModel model, int entryIdx)
		{
			if (model == null || !model.IsLoaded
				|| entryIdx < 0
				|| entryIdx >= model.EntryCount)
				return Array.Empty<int>();

			int n = model.GetComponentCount(entryIdx);
			if (n == 0) return Array.Empty<int>();

			if (_brainShapeIndex == null) RebuildBrainShapeIndex();

			var pairs = new (int idx, int sortKey, int stable)[n];
			var shapeByStable = new string[n];
			for (int i = 0; i < n; i++)
			{



				var shapes = model.GetComponentShapes(entryIdx, i);
				string shape = shapes.Count > 0 ? shapes[0] : string.Empty;
				shapeByStable[i] = shape;
				pairs[i] = (i, RendererShapeSortKey(shape), i);
			}

			Array.Sort(pairs, (a, b) =>
			{
				int c = a.sortKey.CompareTo(b.sortKey);
				return c != 0 ? c : a.stable.CompareTo(b.stable);
			});

			var result = new int[n];
			for (int i = 0; i < n; i++) result[i] = pairs[i].idx;

			string recipeName = model.GetEntryName(entryIdx);
			DetectClusterReorder("comp:" + recipeName, recipeName, shapeByStable, result);
			return result;
		}








		private int RendererShapeSortKey(string shape)
		{
			if (string.IsNullOrEmpty(shape) || _brainShapeIndex == null) return int.MaxValue;
			for (int j = 0; j < _brainShapeIndex.Count; j++)
				if (string.Equals(_brainShapeIndex[j].name, shape, StringComparison.Ordinal))
					return j;
			return int.MaxValue;
		}








		private int[] ComputeRendererOrderedEntryIndices(
			IRigMapModel model, int recipeIdx, int flatBase, int entryCount)
		{
			if (entryCount <= 0) return Array.Empty<int>();
			if (_brainShapeIndex == null) RebuildBrainShapeIndex();

			var pairs = new (int e, int sortKey, int stable)[entryCount];
			var shapeByStable = new string[entryCount];
			for (int e = 0; e < entryCount; e++)
			{
				var shapes = model.GetComponentShapes(recipeIdx, flatBase + e);
				string shape = shapes.Count > 0 ? shapes[0] : string.Empty;
				shapeByStable[e] = shape;
				pairs[e] = (e, RendererShapeSortKey(shape), e);
			}

			Array.Sort(pairs, (a, b) =>
			{
				int c = a.sortKey.CompareTo(b.sortKey);
				return c != 0 ? c : a.stable.CompareTo(b.stable);
			});

			var result = new int[entryCount];
			for (int i = 0; i < entryCount; i++) result[i] = pairs[i].e;

			string recipeName = model.GetEntryName(recipeIdx);
			DetectClusterReorder("entry:" + recipeName + ":" + flatBase, recipeName, shapeByStable, result);
			return result;
		}













		private sealed class ReorderSnap
		{
			public string[] shapes;
			public int[] pos;
		}

		[NonSerialized] private Dictionary<string, ReorderSnap> _reorderSnaps
			= new Dictionary<string, ReorderSnap>(StringComparer.Ordinal);



		private void DetectClusterReorder(string clusterKey, string recipeName,
			string[] shapeByStable, int[] displayOrder)
		{
			int n = displayOrder.Length;
			if (n == 0 || shapeByStable.Length != n) return;

			var pos = new int[n];
			for (int p = 0; p < n; p++) pos[displayOrder[p]] = p;

			if (_reorderSnaps.TryGetValue(clusterKey, out ReorderSnap prev)
				&& prev.shapes.Length == n)
			{
				for (int s = 0; s < n; s++)
				{
					bool shapeChanged = !string.Equals(prev.shapes[s], shapeByStable[s], StringComparison.Ordinal);
					if (shapeChanged && prev.pos[s] != pos[s])
					{
						if (!string.IsNullOrEmpty(shapeByStable[s]))
							MarkReorderedBind(recipeName, shapeByStable[s]);
						break;
					}
				}
			}

			_reorderSnaps[clusterKey] = new ReorderSnap
			{
				shapes = (string[])shapeByStable.Clone(),
				pos = pos,
			};
		}










		internal void DrawRecipeBody(IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, string entryName,
			float availableRight, ref Vector2 rightScroll)
		{
			if (string.IsNullOrEmpty(entryName))
			{
				DrawChannelEmptySelectionOverlay(descriptor);
				return;
			}

			var rigMapModel = model as RigMapModel;
			bool loaded = rigMapModel != null && rigMapModel.IsLoaded;
			bool hasSelection = loaded && entryIdx >= 0;








			if (hasSelection)
				descriptor.ReconcilePerPaint?.Invoke(entryIdx, entryName);

			DrawChannelRightHeader(model, descriptor, entryIdx, entryName);

			if (_rightPaneHeaderToRenderersSpacing > 0f)
				GUILayout.Space(_rightPaneHeaderToRenderersSpacing);

			descriptor.DrawPerEntrySettings?.Invoke(entryIdx, entryName);


			bool showPreviewBar = hasSelection
				&& descriptor.DrawPreviewActionBar != null
				&& descriptor.LibraryView != null
				&& descriptor.LibraryView.TryGetShowsPreviewBar(entryName, out bool sb) && sb;
			if (showPreviewBar && _authorDriveAboveRenderers)
			{
				descriptor.DrawPreviewActionBar(entryIdx, entryName);
				if (_rightPaneRenderersToAuthorDriveSpacing > 0f)
					GUILayout.Space(_rightPaneRenderersToAuthorDriveSpacing);
			}


			int rightPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
			using (new EditorGUILayout.HorizontalScope())
			{
				if (rightPad > 0) GUILayout.Space(rightPad);
				using (new EditorGUILayout.VerticalScope())
				{
					DrawRendererGroupsEditorSection(model, availableRight);
					DrawRenderersInfoPanel(model, descriptor, entryName, availableRight);
				}
				if (rightPad > 0) GUILayout.Space(rightPad);
			}


			if (showPreviewBar && !_authorDriveAboveRenderers)
			{
				if (_rightPaneRenderersToAuthorDriveSpacing > 0f)
					GUILayout.Space(_rightPaneRenderersToAuthorDriveSpacing);
				descriptor.DrawPreviewActionBar(entryIdx, entryName);
			}

			string emptyEntryHint = "This " + descriptor.EntryNoun + " has no map entry yet.";


			if (EffectiveBlendshapeDisplayMode(descriptor, entryName)
				== RigSetupBlendshapeDisplayMode.DirectSliders)
			{
				if (entryIdx < 0)
				{
					EditorGUILayout.LabelField(emptyEntryHint, EditorStyles.centeredGreyMiniLabel);
					return;
				}
				DrawDirectSliders(model, descriptor, entryIdx, ref rightScroll);
				return;
			}



			if (entryIdx < 0)
			{
				EditorGUILayout.LabelField(emptyEntryHint, EditorStyles.centeredGreyMiniLabel);
				DrawSharedBlendshapeAddRow(model, descriptor, entryIdx, entryName, compIdx: -1);
				return;
			}






			if (loaded && IsInComponentAllBlendshapes(entryName)
				&& rigMapModel.IsRealComponent(entryIdx, _allBlendshapesSlot))
			{
				DrawComponentAllBlendshapes(rigMapModel, model, descriptor,
					entryIdx, entryName, _allBlendshapesSlot, ref rightScroll);
				return;
			}

			bool hasRealComponents = loaded
				&& rigMapModel.GetRecipeComponentCount(entryIdx) > 0
				&& rigMapModel.IsRealComponent(entryIdx, 0);
			if (hasRealComponents)
				DrawChannelClusterRows(rigMapModel, model, descriptor,
					entryIdx, entryName, ref rightScroll);
			else
				DrawChannelFlatRows(rigMapModel, model, descriptor,
					entryIdx, entryName, ref rightScroll);
		}






		private void DrawChannelClusterRows(RigMapModel rigMapModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, string entryName,
			ref Vector2 rightScroll)
		{
			int compCount = rigMapModel.GetRecipeComponentCount(entryIdx);
			if (compCount == 0)
			{
				EditorGUILayout.LabelField("(No Blendshape Mappings)",
					EditorStyles.centeredGreyMiniLabel);
				return;
			}



			bool addComponentsAllowed = RecipeShapeAdmitsComponents(descriptor, entryName)
				&& RecipeAddPolicyAllowsComponents(descriptor, entryName);

			rightScroll = EditorGUILayout.BeginScrollView(rightScroll);
			try
			{
				int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
				using (new EditorGUILayout.HorizontalScope())
				{
					if (hPad > 0) GUILayout.Space(hPad);
					using (new EditorGUILayout.VerticalScope())
					{
						int realCount = rigMapModel.GetRealComponentCount(entryIdx);
						bool hasBare = compCount > realCount;



						RigSetupBindRehomeDrag.BeginPass();

						int flatIdx = 0;
						for (int c = 0; c < realCount; c++)
						{
							if (c == 0)
							{
								if (_rightPaneAuthorDriveToFirstClusterSpacing > 0f)
									GUILayout.Space(_rightPaneAuthorDriveToFirstClusterSpacing);
							}
							else if (_rightPaneClusterToClusterSpacing > 0f)
							{
								GUILayout.Space(_rightPaneClusterToClusterSpacing);
							}
							int entryCount = rigMapModel.GetComponentEntryCount(entryIdx, c);
							int capC = c;
							Rect zClusterTop = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
							flatIdx = DrawChannelComponentGroup(rigMapModel, model, descriptor,
								entryIdx, entryName, c, flatIdx, entryCount,
								drawAddBind: () => DrawSharedBlendshapeAddRow(
									rigMapModel, descriptor, entryIdx, entryName, capC));
							RegisterRehomeZone(rigMapModel, entryIdx, zClusterTop, capC);
							Rect zHiBot = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
							DrawNewEntryHighlight(new Rect(zClusterTop.x, zClusterTop.y, zClusterTop.width,
								zHiBot.y - zClusterTop.y), entryName, capC, -1, null);
							HandleClusterPasteContextClick(
								new Rect(zClusterTop.x, zClusterTop.y, zClusterTop.width, zHiBot.y - zClusterTop.y),
								rigMapModel, descriptor, entryIdx, entryName, capC);
						}



						if (hasBare)
						{
							int bareSlot = realCount;
							int bareCount = rigMapModel.GetComponentEntryCount(entryIdx, bareSlot);
							Rect zBareTop = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
							DrawBareBindsFlatSection(rigMapModel, model, descriptor,
								entryIdx, entryName, bareSlot, flatIdx, bareCount);
							RegisterRehomeZone(rigMapModel, entryIdx, zBareTop, bareSlot);
							Rect zBareBot = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
							HandleClusterPasteContextClick(
								new Rect(zBareTop.x, zBareTop.y, zBareTop.width, zBareBot.y - zBareTop.y),
								rigMapModel, descriptor, entryIdx, entryName, bareSlot);
						}
						else
						{
							DrawBareUnassignDropReveal(rigMapModel, descriptor, entryIdx, entryName, realCount);
						}

						if (addComponentsAllowed)
						{
							if (_rightPaneLastClusterToFooterSpacing > 0f)
								GUILayout.Space(_rightPaneLastClusterToFooterSpacing);
							DrawAddRowSeparator();
							DrawSharedAddComponentButton(rigMapModel, entryIdx);
						}




						if (RecipeAllowsBare(descriptor, entryName))
						{
							Rect bareZone = GUILayoutUtility.GetRect(0f, BarePasteZoneHeight,
								GUILayout.ExpandWidth(true), GUILayout.Height(BarePasteZoneHeight));
							HandleClusterPasteContextClick(bareZone, rigMapModel, descriptor,
								entryIdx, entryName, realCount);
						}

						RigSetupBindRehomeDrag.DrawOverlayAndResolve(
							(recipe, fromSlot, fromEntry, toSlot) =>
								rigMapModel.MoveBindBetweenClusters(recipe, fromSlot, fromEntry, toSlot));
					}

					if (RigSetupBindRehomeDrag.IsActive) Repaint();
					if (hPad > 0) GUILayout.Space(hPad);
				}
			}
			finally
			{
				EditorGUILayout.EndScrollView();
			}
		}






		[BetelgeuseIntarsiaQuire(kKokedamaRopesightBrocadePileus)] private const string nebariTwillCatersIntarsia = "You hold it under the Unity Asset Store agreement and its published terms.";
		private void DrawBareBindsFlatSection(RigMapModel rigMapModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, string entryName,
			int bareSlot, int flatBase, int bareCount)
		{
			if (bareCount <= 0) return;

			if (_rightPaneClusterToClusterSpacing > 0f)
				GUILayout.Space(_rightPaneClusterToClusterSpacing);
			DrawBareSectionDivider(descriptor);

			int[] order = ComputeRendererOrderedEntryIndices(model, recipeIdx, flatBase, bareCount);
			for (int i = 0; i < order.Length; i++)
			{
				int rowFlatIdx = flatBase + order[i];
				if (rigMapModel.IsEntryPerSideAtFlat(recipeIdx, rowFlatIdx)
					&& rigMapModel.TryResolveFlatComponent(recipeIdx, rowFlatIdx,
						out int comp, out int entry))
					DrawPerSideEntryRow(rigMapModel, model, descriptor,
						recipeIdx, comp, entry, rowFlatIdx, entryName);
				else
					DrawComponentRowEditable(model, descriptor, recipeIdx, entryName, rowFlatIdx);
			}

			DrawAddRowSeparator();
			DrawSharedBlendshapeAddRow(rigMapModel, descriptor, recipeIdx, entryName, bareSlot);
		}




		private void DrawBareSectionDivider(RigSetupChannelDescriptor descriptor)
		{
			string label = string.IsNullOrEmpty(descriptor.UnassignedClusterDisplayName)
				? RigSetupChannelDescriptor.DefaultBareClusterLabel : descriptor.UnassignedClusterDisplayName;

			using (new EditorGUILayout.HorizontalScope())
			{
				var content = new GUIContent(label,
					"Recipe-root binds not assigned to a named component. "
					+ "Drag a row onto a component block to assign it.");
				float labelW = EditorStyles.miniBoldLabel.CalcSize(content).x + 6f;
				Rect labelRect = GUILayoutUtility.GetRect(labelW, 16f,
					GUILayout.Width(labelW), GUILayout.Height(16f));
				GUI.Label(labelRect, content, EditorStyles.miniBoldLabel);

				Rect lineSlot = GUILayoutUtility.GetRect(0f, 16f,
					GUILayout.ExpandWidth(true), GUILayout.Height(16f));
				if (Event.current.type == EventType.Repaint)
				{
					Rect line = new Rect(lineSlot.x, lineSlot.y + 7.5f, lineSlot.width, 1f);
					EditorGUI.DrawRect(line, FaceCueEditorDrawers.TitleHairlineColor);
				}
			}
		}

		private const float RehomeHandleWidth = 10f;





		private void DrawBindRehomeHandle(RigMapModel rmm, RigSetupChannelDescriptor descriptor,
			int recipeIdx, string entryName, int slot, int entry, string bindLabel, float rowHeight)
		{
			if (rmm == null) return;
			int realCount = rmm.GetRealComponentCount(recipeIdx);
			if (realCount <= 0) return;

			bool canRehome = realCount >= 2 || RecipeAllowsBare(descriptor, entryName);
			if (!canRehome) return;

			Rect handleRect = GUILayoutUtility.GetRect(
				RehomeHandleWidth, rowHeight,
				GUILayout.Width(RehomeHandleWidth),
				GUILayout.Height(rowHeight));
			RigSetupBindRehomeDrag.DrawSourceHandle(handleRect, recipeIdx, slot, entry, bindLabel, canRehome);
			GUILayout.Space(2f);
		}



		private void RegisterRehomeZone(RigMapModel rmm, int recipeIdx, Rect top, int slot)
		{
			Rect bot = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			RigSetupBindRehomeDrag.RegisterDropZone(
				new Rect(top.x, top.y, top.width, bot.y - top.y), slot,
				IsRehomeTargetValid(rmm, recipeIdx, slot));
		}





		private bool IsRehomeTargetValid(RigMapModel rmm, int recipeIdx, int targetSlot)
		{
			if (!RigSetupBindRehomeDrag.IsActive || !_enforceShapeOwnership || rmm == null) return true;
			int srcSlot = RigSetupBindRehomeDrag.ActiveSourceSlot;
			if (targetSlot == srcSlot) return true;
			var e = rmm.GetEntry(recipeIdx, srcSlot, RigSetupBindRehomeDrag.ActiveSourceEntry);
			return !(RehomeShapeConflicts(rmm, recipeIdx, targetSlot, e.shape)
				|| RehomeShapeConflicts(rmm, recipeIdx, targetSlot, e.shapeLeft)
				|| RehomeShapeConflicts(rmm, recipeIdx, targetSlot, e.shapeRight));
		}

		private static bool RehomeShapeConflicts(RigMapModel rmm, int recipeIdx, int slot, string shape)
			=> !string.IsNullOrEmpty(shape)
			&& RigSetupShapeOwnership.ComponentHasShape(rmm, recipeIdx, slot, shape);





		private void DrawBareUnassignDropReveal(RigMapModel rmm, RigSetupChannelDescriptor descriptor,
			int recipeIdx, string entryName, int realCount)
		{
			if (!RigSetupBindRehomeDrag.LayoutActive) return;
			if (RigSetupBindRehomeDrag.ActiveSourceSlot >= realCount) return;
			if (!RecipeAllowsBare(descriptor, entryName)) return;

			if (_rightPaneClusterToClusterSpacing > 0f)
				GUILayout.Space(_rightPaneClusterToClusterSpacing);

			Rect top = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			Rect strip = GUILayoutUtility.GetRect(0f, 26f,
				GUILayout.ExpandWidth(true), GUILayout.Height(26f));
			if (Event.current.type == EventType.Repaint)
			{
				EditorGUI.DrawRect(strip, new Color(0.95f, 0.78f, 0.20f, 0.06f));
				GUI.Label(strip, new GUIContent("Drop here to move out",
					"Move this bind out of its component to the recipe-root binds."),
					EditorStyles.centeredGreyMiniLabel);
			}
			RegisterRehomeZone(rmm, recipeIdx, top, realCount);
		}





		private static bool RecipeShapeAdmitsComponents(RigSetupChannelDescriptor descriptor, string entryName)
		{
			var lib = descriptor.LibraryView;
			if (lib == null) return false;
			var shape = lib.EffectiveShape(entryName);
			return shape == RecipeShape.ComponentsOnly || shape == RecipeShape.EntriesOrComponents;
		}




		private static bool RecipeAddPolicyAllowsComponents(RigSetupChannelDescriptor descriptor, string entryName)
		{
			var lib = descriptor.LibraryView;
			if (lib == null) return true;
			var policy = lib.EffectiveAddPolicy(entryName);
			return policy == RecipeAddPolicy.Open || policy == RecipeAddPolicy.ClosedToNewEntries;
		}








		private void DrawChannelFlatRows(RigMapModel rigMapModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int entryIdx, string entryName,
			ref Vector2 rightScroll)
		{


			bool showAddComp = RecipeShapeAdmitsComponents(descriptor, entryName)
				&& RecipeAddPolicyAllowsComponents(descriptor, entryName);

			if (model.GetComponentCount(entryIdx) == 0)
			{
				EditorGUILayout.LabelField("(No Blendshape Mappings)",
					EditorStyles.centeredGreyMiniLabel);
				DrawSharedBlendshapeAddRow(model, descriptor, entryIdx, entryName,
					compIdx: -1, showAddComponent: showAddComp);
				return;
			}

			rightScroll = EditorGUILayout.BeginScrollView(rightScroll);
			try
			{
				int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
				using (new EditorGUILayout.HorizontalScope())
				{
					if (hPad > 0) GUILayout.Space(hPad);
					using (new EditorGUILayout.VerticalScope())
					{
						if (_rightPaneAuthorDriveToFirstClusterSpacing > 0f)
							GUILayout.Space(_rightPaneAuthorDriveToFirstClusterSpacing);




						int[] ordered = ComputeRendererOrderedComponentIndices(model, entryIdx);
						for (int s = 0; s < ordered.Length; s++)
						{
							int flatIdx = ordered[s];
							if (rigMapModel != null
								&& rigMapModel.IsEntryPerSideAtFlat(entryIdx, flatIdx)
								&& rigMapModel.TryResolveFlatComponent(entryIdx, flatIdx,
									out int comp, out int entry))
								DrawPerSideEntryRow(rigMapModel, model, descriptor,
									entryIdx, comp, entry, flatIdx, entryName);
							else
								DrawComponentRowEditable(model, descriptor, entryIdx, entryName, flatIdx);
						}

						if (_rightPaneLastClusterToFooterSpacing > 0f)
							GUILayout.Space(_rightPaneLastClusterToFooterSpacing);
						DrawAddRowSeparator();
						DrawSharedBlendshapeAddRow(model, descriptor, entryIdx, entryName,
							compIdx: -1, showAddComponent: showAddComp);
					}
					if (hPad > 0) GUILayout.Space(hPad);
				}
			}
			finally
			{
				EditorGUILayout.EndScrollView();
			}
		}













































		internal void DrawPreviewActionBar(string previewLabel, string buttonTooltip,
			bool isActive, bool buttonDisabled, string overrideButtonLabel,
			int modeIndex, string[] modeChoices,
			Action<int> onModeChanged, Action onClick,
			string secondaryLabel = null, string secondaryTooltip = null,
			bool secondaryDisabled = false, Action onSecondaryClick = null,
			bool secondaryActive = false,
			string iconStem = null, string glyph = null,
			string secondaryIconStem = null, string secondaryGlyph = null,
			bool buttonAsToggle = false, bool secondaryAsToggle = false,
			bool reserveSecondarySlot = false,
			Action<List<RigSetupTextDropdown.Item>> modeMenuExtras = null,
			bool showPrimaryButton = true,
			Action<float> beforeModeDropdown = null,
			float availableWidth = -1f,
			float beforeModeDropdownWidth = 0f)
		{
			if (_authorDriveTopHairlineEnabled)
				DrawClippedHairline(_authorDriveHairlineSideClip);
			GUILayout.Space(RenderersStripInnerPad);

			float rowH = RenderersInlineDropdownHeight;




			bool hasSecondary = !string.IsNullOrEmpty(secondaryLabel);
			int fullSlots = 2 + ((reserveSecondarySlot || hasSecondary) ? 1 : 0);
			bool collapseEmptySlots = availableWidth > 0f
				&& availableWidth < PreviewActionBarContentWidth(previewLabel, fullSlots) + beforeModeDropdownWidth;
			bool holdSecondarySlot = hasSecondary || (reserveSecondarySlot && !collapseEmptySlots);
			bool holdPrimarySlot = showPrimaryButton || !collapseEmptySlots;
			int heldSlots = 1 + (holdPrimarySlot ? 1 : 0) + (holdSecondarySlot ? 1 : 0);
			float extraPad = PreviewBarInnerPadding(availableWidth,
				PreviewActionBarContentWidth(previewLabel, heldSlots) + beforeModeDropdownWidth);
			using (new EditorGUILayout.HorizontalScope(
				GUILayout.Height(rowH), GUILayout.MaxHeight(rowH)))
			{
				GUILayout.Space(RenderersInlineDropdownGap + extraPad);

				DrawPreviewBarLabel(previewLabel, rowH);

				GUILayout.FlexibleSpace();

				beforeModeDropdown?.Invoke(rowH);

				if (modeChoices != null && modeChoices.Length > 0)
				{
					int safeIdx = Mathf.Clamp(modeIndex, 0, modeChoices.Length - 1);
					string current = modeChoices[safeIdx];
					int captured = safeIdx;
					string[] choices = modeChoices;
					Action<int> setter = onModeChanged;
					DrawVerticallyCenteredDropdown(rowH, current,
						"How the preview moves while you view a recipe.\n\n" +
						"Edge: holds the recipe at full strength the whole time it is in view.\n" +
						"Animated: sweeps the strength up and down on Play, and stays still on Stop.",
						anchorRect =>
						{
							Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchorRect.position), anchorRect.size);
							var items = new List<RigSetupTextDropdown.Item>();
							for (int i = 0; i < choices.Length; i++)
							{
								int idx = i;
								items.Add(RigSetupTextDropdown.Item.Pick(
									choices[i],
									captured == idx,
									() => setter?.Invoke(idx)));
							}





							modeMenuExtras?.Invoke(items);

							RigSetupTextDropdown.Show(screen, items);
						});
				}


				if (holdPrimarySlot || holdSecondarySlot)
					GUILayout.Space(RenderersInlineDropdownGap);

				float triggerY = (rowH - RenderersInlineDropdownHeight) * 0.5f - InlineDropdownChromeNudge;










				if (holdSecondarySlot)
				{
					Rect secondarySlot = GUILayoutUtility.GetRect(
						RenderersInlineButtonWidth, rowH,
						GUILayout.Width(RenderersInlineButtonWidth),
						GUILayout.Height(rowH));

					if (!string.IsNullOrEmpty(secondaryLabel))
					{
						Rect secondaryRect = new Rect(secondarySlot.x, secondarySlot.y + triggerY,
							RenderersInlineButtonWidth, RenderersInlineDropdownHeight);
						DrawPreviewBarButton(secondaryRect, secondaryLabel, secondaryTooltip,
							secondaryIconStem, secondaryGlyph, secondaryActive, secondaryDisabled,
							onSecondaryClick, asToggle: secondaryAsToggle);
					}

					GUILayout.Space(RenderersInlineDropdownGap);
				}




				Rect triggerSlot = holdPrimarySlot
					? GUILayoutUtility.GetRect(
						RenderersInlineButtonWidth, rowH,
						GUILayout.Width(RenderersInlineButtonWidth),
						GUILayout.Height(rowH))
					: default;

				if (showPrimaryButton)
				{
					Rect triggerRect = new Rect(triggerSlot.x, triggerSlot.y + triggerY,
						RenderersInlineButtonWidth, RenderersInlineDropdownHeight);



					string buttonLabel = !string.IsNullOrEmpty(overrideButtonLabel)
						? overrideButtonLabel
						: (isActive ? "■ Stop" : "▶ Play");

					DrawPreviewBarButton(triggerRect, buttonLabel, buttonTooltip,
						iconStem, glyph, isActive, buttonDisabled, onClick, asToggle: buttonAsToggle);
				}

				GUILayout.Space(RenderersInlineDropdownGap + extraPad);
			}

			GUILayout.Space(RenderersStripInnerPad);
			if (_authorDriveBottomHairlineEnabled)
				DrawClippedHairline(_authorDriveHairlineSideClip);
		}







		private static void DrawPreviewBarButton(Rect rect, string label, string tooltip,
			string iconStem, string glyph, bool active, bool disabled, Action onClick,
			bool asToggle = false)
		{
			bool hasIcon = !string.IsNullOrEmpty(iconStem) || !string.IsNullOrEmpty(glyph);
			string chromeLabel = hasIcon ? string.Empty : label;

			using (new EditorGUI.DisabledScope(disabled))
			{
				if (asToggle)
				{
					FaceCueEditorDrawers.ToggleButton(rect, chromeLabel, chromeLabel,
						() => active, _ => onClick?.Invoke(), horizontalIndent: 0f);
				}
				else
				{
					Color prevBg = GUI.backgroundColor;
					if (active) GUI.backgroundColor = new Color(0.5f, 0.85f, 0.4f, 1f);
					FaceCueEditorDrawers.Button(rect,
						new GUIContent(chromeLabel, tooltip),
						() => onClick?.Invoke(),
						horizontalIndent: 0f,
						height: rect.height, verticalGutter: 0f);
					GUI.backgroundColor = prevBg;
				}
			}

			if (hasIcon)
				FaceCueEditorDrawers.DrawButtonLabelWithTrailingIcon(rect, label, iconStem, glyph);
		}





		private void DrawClippedHairline(float sideClip)
		{
			float clip = Mathf.Max(0f, sideClip);
			using (new EditorGUILayout.HorizontalScope())
			{
				if (clip > 0f) GUILayout.Space(clip);
				Rect line = GUILayoutUtility.GetRect(0f, 1f,
					GUILayout.ExpandWidth(true), GUILayout.Height(1f));
				if (Event.current.type == EventType.Repaint)
					EditorGUI.DrawRect(line, FaceCueEditorDrawers.TitleHairlineColor);
				if (clip > 0f) GUILayout.Space(clip);
			}
		}

		private static GUIStyle _previewBarLabelStyle;
		private static void EnsurePreviewBarLabelStyle()
		{
			if (_previewBarLabelStyle != null) return;





			_previewBarLabelStyle = new GUIStyle(EditorStyles.boldLabel)
			{
				alignment = TextAnchor.MiddleLeft,
				padding = new RectOffset(2, 2, 0, 0),
				contentOffset = new Vector2(0f, -1f),
			};
		}



		private static float PreviewBarLabelWidth(string text)
		{
			EnsurePreviewBarLabelStyle();
			return _previewBarLabelStyle.CalcSize(new GUIContent(text)).x + 4f;
		}






		private float PreviewActionBarContentWidth(string previewLabel, int slotCount)
		{
			int buttons = Mathf.Max(0, slotCount - 1);
			return 2f * RenderersInlineDropdownGap + PreviewBarLabelWidth(previewLabel)
				+ RenderersInlineDropdownWidth + buttons * (RenderersInlineButtonWidth + RenderersInlineDropdownGap);
		}





		private float PreviewBarInnerPadding(float availableWidth, float contentWidth)
		{
			if (availableWidth <= 0f) return _authorDriveBarInnerPadding;
			return Mathf.Clamp((availableWidth - contentWidth) * 0.5f, 0f, _authorDriveBarInnerPadding);
		}

		private static void DrawPreviewBarLabel(string text, float rowH)
		{
			EnsurePreviewBarLabelStyle();
			Color prev = _previewBarLabelStyle.normal.textColor;
			_previewBarLabelStyle.normal.textColor = FaceCueEditorDrawers.TextColor;
			var content = new GUIContent(text);
			float labelW = _previewBarLabelStyle.CalcSize(content).x + 4f;





			Rect slot = GUILayoutUtility.GetRect(labelW, rowH,
				GUILayout.Width(labelW), GUILayout.Height(rowH));
			GUI.Label(slot, content, _previewBarLabelStyle);
			_previewBarLabelStyle.normal.textColor = prev;
		}















		internal void DrawComponentClusterSection(string cacheKey,
			string clusterName, int entryCount,
			bool enabled, ref bool expanded,
			Action<string> renameCallback,
			Action<bool> setEnabledCallback,
			Action removeCallback,
			Action body,
			bool isLocked = false,
			Action<Rect> drawRegionPipCallback = null,
			Action onAllBlendshapes = null,
			string allBlendshapesDisabledTip = null,
			string componentHelpText = null,
			string duplicateWarning = null,
			string heldReason = null,
			bool heldEnabled = false)
		{


			FaceCueClusterCard.DrawSection(cacheKey, clusterName, entryCount,
				enabled, ref expanded, renameCallback, setEnabledCallback, removeCallback,
				body, true, isLocked, drawRegionPipCallback,
				onAllBlendshapes, allBlendshapesDisabledTip,
				headerHelpText: componentHelpText,
				duplicateWarning: duplicateWarning,
				heldReason: heldReason,
				heldEnabled: heldEnabled);
		}




		private static void DrawRoundedRectOutline(Rect rect, Color color,
			float thickness, Vector4 corners)
		{
			GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill,
				true, 0f, color, new Vector4(thickness, thickness, thickness, thickness),
				corners);
		}




		[NonSerialized] private bool _playUnlocked;



		private void DrawPlayModeLockedOverlay()
		{
			bool pressed = FaceCueEditorDrawers.DrawPlayModeLockedOverlay(
				"Locked While You're In Play Mode",
				"The Face Rig Designer is for shaping your character's expressions in Edit "
				+ "Mode. While the game is playing, the live performance is animating the "
				+ "face, so the controls here are locked.",
				"Press the Lock to Edit Anyway",
				"Pressing the lock lets you edit during play for this session. Most of it "
				+ "works, but changes can show up in unexpected ways while the performance "
				+ "is running. The lock returns the next time you enter Play Mode.");
			if (pressed)
			{
				_playUnlocked = true;
				Repaint();
			}
		}





		private void DrawChannelEmptySelectionOverlay(RigSetupChannelDescriptor descriptor)
		{
			string noun = string.IsNullOrEmpty(descriptor.EntryNoun) ? "recipe" : descriptor.EntryNoun;
			string plural = string.IsNullOrEmpty(descriptor.EntryNounPlural) ? noun + "s" : descriptor.EntryNounPlural;
			string primary = "Select a " + noun + " from the left to begin.";
			string secondary = "The picker shows the canonical " + plural + " for this channel.";

			GUILayout.FlexibleSpace();
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				using (new EditorGUILayout.VerticalScope(GUILayout.Width(360f)))
				{
					EditorGUILayout.LabelField(primary, EditorStyles.centeredGreyMiniLabel);
					EditorGUILayout.Space(4);
					EditorGUILayout.LabelField(secondary, EditorStyles.centeredGreyMiniLabel);
				}
				GUILayout.FlexibleSpace();
			}
			GUILayout.FlexibleSpace();
		}













		internal int DrawComponentClusterGroup(
			string entryName, int compIdx, int flatIdx, int entryCount,
			Dictionary<string, bool> foldouts,
			string componentName, bool componentEnabled, bool isLocked,
			Action<string> renameCallback, Action<bool> setEnabledCallback, Action removeCallback,
			Action<int, int> drawEntryRow, Action drawAddBind,
			Action<Rect> drawRegionPipCallback = null,
			int[] entryOrder = null,
			Action onAllBlendshapes = null,
			string allBlendshapesDisabledTip = null,
			string componentHelpText = null,
			string duplicateWarning = null,
			string heldReason = null,
			bool heldEnabled = false,
			string heldOffWarning = null)
		{
			string foldKey = entryName + ":" + compIdx;
			bool expanded = true;
			if (foldouts != null && foldouts.TryGetValue(foldKey, out bool stored))
				expanded = stored;

			int rowsStart = flatIdx;
			int rowsCount = entryCount;
			var capDrawRow = drawEntryRow;
			var capAddBind = drawAddBind;
			var capEntryOrder = entryOrder;
			string capHeldOffWarning = heldOffWarning;

			DrawComponentClusterSection(
				cacheKey: foldKey,
				componentName, entryCount, componentEnabled, ref expanded,
				renameCallback, setEnabledCallback, removeCallback,
				body: () =>
				{

					if (!string.IsNullOrEmpty(capHeldOffWarning))
						FaceCueEditorDrawers.InfoBox(capHeldOffWarning, MessageType.Warning);





					if (capEntryOrder != null)
					{
						for (int i = 0; i < capEntryOrder.Length; i++)
						{
							int e = capEntryOrder[i];
							capDrawRow(e, rowsStart + e);
						}
					}
					else
					{
						for (int e = 0; e < rowsCount; e++)
							capDrawRow(e, rowsStart + e);
					}
					DrawAddRowSeparator();
					capAddBind?.Invoke();
				},
				isLocked: isLocked,
				drawRegionPipCallback: drawRegionPipCallback,
				onAllBlendshapes: onAllBlendshapes,
				allBlendshapesDisabledTip: allBlendshapesDisabledTip,
				componentHelpText: componentHelpText,
				duplicateWarning: duplicateWarning,
				heldReason: heldReason,
				heldEnabled: heldEnabled);

			if (foldouts != null) foldouts[foldKey] = expanded;
			return flatIdx + entryCount;
		}




		private readonly Dictionary<string, bool> _sharedComponentFoldoutsFallback =
			new Dictionary<string, bool>(StringComparer.Ordinal);






		private int DrawChannelComponentGroup(
			RigMapModel rigMapModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor,
			int recipeIdx, string entryName, int compIdx, int flatIdx, int entryCount,
			Action drawAddBind)
		{
			var grp = rigMapModel.GetComponentGroup(recipeIdx, compIdx);
			bool isUnassigned = string.IsNullOrEmpty(grp.name);
			string displayName = isUnassigned
				? (string.IsNullOrEmpty(descriptor.UnassignedClusterDisplayName)
					? RigSetupChannelDescriptor.DefaultBareClusterLabel : descriptor.UnassignedClusterDisplayName)
				: ResolveComponentDisplayLabel(descriptor.LibraryView, entryName, grp.name);
			bool isLocked = isUnassigned
				|| IsClusterLockedFromLibrary(descriptor.LibraryView, entryName, grp.name);

			string componentHelpText = isUnassigned
				? null
				: ResolveComponentDescription(descriptor.LibraryView, entryName, grp.name);



			string duplicateWarning = !isUnassigned && rigMapModel.IsComponentNameDuplicated(recipeIdx, compIdx)
				? "Another component in this recipe has the same name. Component names must be unique, rename one."
				: null;





			bool isGazeCard = !isUnassigned
				&& descriptor.Channel == RigSetupChannel.Eyes
				&& string.Equals(grp.name, EyesLibrary.ComponentGaze, StringComparison.Ordinal)
				&& _brain != null && _brain.Eyes != null;
			bool gazeHeldOff = isGazeCard && _brain.Eyes.CurrentEyeGazeMode == EyesDriver.EyeGazeMode.Bone;
			bool gazeHeldOn = isGazeCard && _brain.Eyes.CurrentEyeGazeMode == EyesDriver.EyeGazeMode.Blendshape;
			string heldReason = gazeHeldOff
				? "Held off while Eye Gaze is on Bone. The eye bones turn the eyes."
				: gazeHeldOn
					? "Held on while Eye Gaze is on Blendshape. These shapes turn the eyes."
					: null;
			string heldOffWarning = gazeHeldOff && entryCount > 0
				? "Eye Gaze is on Bone, so the eye bones turn the eyes and these shapes stay off. "
					+ "They play when Eye Gaze is on Blendshape."
				: null;



			if (gazeHeldOn && !ComponentBindsAnyShape(rigMapModel, recipeIdx, compIdx, entryCount))
				heldOffWarning = "Eye Gaze is on Blendshape and this component binds no shapes, so the eyes don't turn "
					+ GazeRecipeWay(entryName) + ". Bind the shapes that turn the eyes themselves, not the lids.";




			RecipeModeLock compModeLock = isUnassigned
				? RecipeModeLock.Inherit
				: ResolveEffectiveModeLock(descriptor.LibraryView, entryName, rigMapModel, recipeIdx, compIdx);
			bool canAllBlendshapes = !isUnassigned && compModeLock != RecipeModeLock.LockedPerSide;
			bool perSideAllBlendshapes = !isUnassigned && compModeLock == RecipeModeLock.LockedPerSide;

			var foldouts = descriptor.ComponentFoldouts ?? _sharedComponentFoldoutsFallback;

			int capRecipe = recipeIdx, capComp = compIdx;
			var capModel = rigMapModel;
			IRigMapModel capRig = model;
			RigSetupChannelDescriptor capDesc = descriptor;
			string capName = entryName;

			return DrawComponentClusterGroup(
				entryName, compIdx, flatIdx, entryCount,
				foldouts,
				displayName, grp.enabled, isLocked,
				renameCallback:     name => capModel.SetComponentName(capRecipe, capComp, name),
				setEnabledCallback: b    => capModel.SetComponentEnabled(capRecipe, capComp, b),
				removeCallback:     ()   => capModel.RemoveComponent(capRecipe, capComp),



				drawEntryRow: (e, rowIdx) =>
				{
					var rawEntry = capModel.GetEntry(capRecipe, capComp, e);
					if (rawEntry.Mode == ShapeGroupMode.PerSide)
						DrawPerSideEntryRow(capModel, capRig, capDesc,
							capRecipe, capComp, e, rowIdx, capName);
					else
						DrawComponentRowEditable(capRig, capDesc, capRecipe, capName, rowIdx);
				},
				drawAddBind: drawAddBind,
				drawRegionPipCallback: rect =>
					DrawComponentRegionPip(rect, capModel, capRecipe, capComp),


				entryOrder: ComputeRendererOrderedEntryIndices(model, recipeIdx, flatIdx, entryCount),
				onAllBlendshapes: canAllBlendshapes
					? (Action)(() => EnterComponentAllBlendshapes(entryName, compIdx))
					: null,
				allBlendshapesDisabledTip: perSideAllBlendshapes
					? "Per-side component. The all-blendshapes list authors unified shapes only; "
						+ "bind each side with the row's pencil in the component view."
					: null,
				componentHelpText: componentHelpText,
				duplicateWarning: duplicateWarning,
				heldReason: heldReason,
				heldEnabled: gazeHeldOn,
				heldOffWarning: heldOffWarning);
		}







		private static bool IsClusterLockedFromLibrary(
			ILibraryView library, string recipeName, string componentName)
		{
			if (library == null || string.IsNullOrEmpty(componentName)) return false;
			if (!library.TryGetLockedComponents(recipeName, out var locked) || locked == null)
				return false;
			for (int i = 0; i < locked.Count; i++)
				if (string.Equals(locked[i].Name, componentName, StringComparison.Ordinal))
					return true;
			return false;
		}






		private static string ResolveComponentDescription(
			ILibraryView library, string recipeName, string componentName)
		{
			if (library == null || string.IsNullOrEmpty(componentName)) return null;
			if (!library.TryGetLockedComponents(recipeName, out var locked) || locked == null)
				return null;
			for (int i = 0; i < locked.Count; i++)
				if (string.Equals(locked[i].Name, componentName, StringComparison.Ordinal))
					return locked[i].Description;
			return null;
		}











		private static string ResolveComponentDisplayLabel(
			ILibraryView library, string recipeName, string componentName)
		{
			if (library == null || string.IsNullOrEmpty(componentName)) return componentName;
			if (!library.TryGetLockedComponents(recipeName, out var locked) || locked == null)
				return componentName;
			for (int i = 0; i < locked.Count; i++)
			{
				if (!string.Equals(locked[i].Name, componentName, StringComparison.Ordinal))
					continue;
				string title = locked[i].Title;
				bool distinct = !string.IsNullOrEmpty(title)
					&& !string.Equals(title, componentName, StringComparison.Ordinal);
				return distinct ? title : componentName;
			}
			return componentName;
		}
	}
}
#endif
