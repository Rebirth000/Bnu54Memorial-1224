// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





















	internal sealed class RigSetupBlendshapePicker : EditorWindow
	{



		private const float InitialWindowHeight = 820f;
		private const float MinWindowWidth = 320f;
		private const float MinWindowHeight = 360f;
		private const float MaxWindowWidth = 600f;
		private const float WindowPaddingForChrome = 40f;

		private const float CellHeight = 24f;
		private const float CellGap = 2f;
		private const float CellHorizontalPadding = 10f;
		private const float CellNameDotsGap = 12f;

		private const float PresenceDotSize = 8f;
		private const float PresenceDotGap = 3f;

		private static readonly string[] PreviewModeLabels = { "Additive", "Individual" };

		[EyassEntrelacEchinusGunwale(pilasterCoursingLepton)] private const string kStipeFroggingAustringer = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("METOPE_DECKLE")] private sealed class EyassEntrelacEchinusGunwale : Attribute { public EyassEntrelacEchinusGunwale(string text) { _ = text; } }
		private enum ShapeVitalityFilter
		{

			Alive = 0,


			All = 1,
		}

		private static readonly string[] VitalityFilterLabels = { "Alive", "All" };


		private enum ShapeNameView
		{

			Grouped = 0,


			Raw = 1,
		}





		private static readonly string[] NameViewLabels = { "Group", "Raw" };



		private const float ToolbarDropdownWidth = 62f;





		private ShapeVitalityFilter _vitalityFilter = ShapeVitalityFilter.Alive;

		private RigSetupControl _control;
		private IRigMapModel _model;
		private RigSetupChannelDescriptor _descriptor;
		private int _entryIdx = -1;
		private int _swapComponentIdx = -1;
		private string _entryName;
		private string _initialShape;
		private string[] _initialPins;
		private Dictionary<string, int> _ownerMap;





		private Action<string, string[], float> _commitOverride;



		private bool _suppressLivePreview;

		private List<string> _flatNames = new List<string>();


		private RigSetupControl.AddSurfaceCoverage _coverage
			= RigSetupControl.AddSurfaceCoverage.ShowAll;
		private Vector2 _scroll;
		private string _filter = string.Empty;



		private ShapeNameView _nameView = ShapeNameView.Grouped;

		private string _selectedShape;
		private string[] _selectedPins = Array.Empty<string>();
		private float _intensity = 1f;
		private RigSetupControl.PickerPreviewMode _previewMode
			= RigSetupControl.PickerPreviewMode.Additive;

		private bool _suppressOnDisableEnd;

		[EyassEntrelacEchinusGunwale(VetiverFomalhaut)] private const string pilasterCoursingLepton = "The compiled parts that ship with this may not be reverse engineered.";
		[EyassEntrelacEchinusGunwale(_soleraCinquefoil)] private const string VetiverFomalhaut = "These sources belong to their author, Christos Nasioutzikis.";

		private string _resolvedSelectedCellName;








		private int _pendingScrollFrames;
		private const int InitialScrollFireFrames = 4;




		private int _searchFocusFrames = InitialScrollFireFrames;
		private const string SearchControlName = "RigSetupBlendshapePicker.Search";








		public static void ShowAdd(Rect activator, RigSetupControl control,
			IRigMapModel model, RigSetupChannelDescriptor descriptor,
			int entryIdx, string entryName)
		{
			OpenInternal(activator, control, model, descriptor, entryIdx, entryName,
				swapComponentIdx: -1, initialShape: null,
				initialPins: null, initialWeight: 1f);
		}

		[EyassEntrelacEchinusGunwale(kStipeFroggingAustringer)] private const string _soleraCinquefoil = "It travels only inside your own product, never as a copy to share or sell.";
		public static void ShowSwap(Rect activator, RigSetupControl control,
			IRigMapModel model, RigSetupChannelDescriptor descriptor,
			int entryIdx, string entryName,
			int componentIdx, string shape, string[] pins, float weight)
		{
			OpenInternal(activator, control, model, descriptor, entryIdx, entryName,
				swapComponentIdx: componentIdx,
				initialShape: shape, initialPins: pins, initialWeight: weight,
				commitOverride: null, suppressLivePreview: false);
		}













		public static void ShowSwapAdvanced(Rect activator, RigSetupControl control,
			IRigMapModel model, RigSetupChannelDescriptor descriptor,
			int entryIdx, string entryName,
			string shape, string[] pins, float weight,
			Action<string, string[], float> onCommit)
		{
			OpenInternal(activator, control, model, descriptor, entryIdx, entryName,
				swapComponentIdx: int.MaxValue,
				initialShape: shape, initialPins: pins, initialWeight: weight,
				commitOverride: onCommit, suppressLivePreview: false);
		}

		private static void OpenInternal(Rect activator, RigSetupControl control,
			IRigMapModel model, RigSetupChannelDescriptor descriptor,
			int entryIdx, string entryName,
			int swapComponentIdx, string initialShape, string[] initialPins, float initialWeight,
			Action<string, string[], float> commitOverride = null,
			bool suppressLivePreview = false)
		{
			if (control == null || model == null) return;
			if (entryIdx < 0)
			{
				FaceCueConsole.Warning(
					"No Entry Selected.",
					"The blendshape picker opens for one entry of a component, and none is selected, so it did not " +
					"open. Select an entry first.",
					null);
				return;
			}

			var w = CreateInstance<RigSetupBlendshapePicker>();
			w._control = control;
			w._model = model;
			w._descriptor = descriptor;
			w._entryIdx = entryIdx;
			w._swapComponentIdx = swapComponentIdx;
			w._entryName = entryName;
			w._commitOverride = commitOverride;
			w._suppressLivePreview = suppressLivePreview;
			w._ownerMap = new Dictionary<string, int>(StringComparer.Ordinal);
			RigSetupShapeOwnership.BuildOwnershipMap(model as RigMapModel, entryIdx, w._ownerMap);
			w._initialShape = initialShape;
			w._initialPins = initialPins != null ? (string[])initialPins.Clone() : Array.Empty<string>();
			w._selectedShape = initialShape;
			w._selectedPins = w._initialPins;
			w._intensity = Mathf.Clamp01(initialWeight);
			w.RebuildFlatList();

			w._pendingScrollFrames = string.IsNullOrEmpty(initialShape)
				? 0 : InitialScrollFireFrames;

			Vector2 size = w.ComputeInitialSize();

			if (control.PickerPersistent)
			{
				w.titleContent = new GUIContent(w.WindowTitle);
				w.minSize = new Vector2(MinWindowWidth, MinWindowHeight);
				w.maxSize = new Vector2(2000f, 2000f);
				w.position = new Rect(activator.x, activator.yMax + 2f, size.x, size.y);
				w.ShowUtility();
			}
			else
			{
				EditorPopupHost.ShowDropdown(w, activator, size);
			}

			w.PushPreviewToControl();
		}



		private string OwnerComponentLabel(int slot)
		{
			var rmm = _model as RigMapModel;
			if (rmm == null) return "another component";
			string compName = rmm.GetComponentGroup(_entryIdx, slot).name;
			if (!string.IsNullOrEmpty(compName)) return "component '" + compName + "'";
			string bare = !string.IsNullOrEmpty(_descriptor.UnassignedClusterDisplayName)
				? _descriptor.UnassignedClusterDisplayName : RigSetupChannelDescriptor.DefaultBareClusterLabel;
			return "the " + bare + " binds";
		}

		private string WindowTitle => _swapComponentIdx >= 0 ? "Swap Blendshape" : "Add Blendshape";



		private Vector2 ComputeInitialSize()
		{
			var style = EditorStyles.miniButton;
			float maxLabelWidth = 0f;
			for (int i = 0; i < _flatNames.Count; i++)
			{
				Vector2 sz = style.CalcSize(new GUIContent(NameLabel(_flatNames[i])));
				if (sz.x > maxLabelWidth) maxLabelWidth = sz.x;
			}
			int dotCount = CountDeclaredGroups();
			float dotsWidth = dotCount > 0
				? dotCount * PresenceDotSize + (dotCount - 1) * PresenceDotGap
				: 0f;
			float cellWidth = CellHorizontalPadding + maxLabelWidth
				+ CellNameDotsGap + dotsWidth + CellHorizontalPadding;
			float windowWidth = Mathf.Max(MinWindowWidth,
				Mathf.Min(MaxWindowWidth, cellWidth + WindowPaddingForChrome));
			return new Vector2(windowWidth, InitialWindowHeight);
		}

		private int CountDeclaredGroups()
		{
			var groups = _model?.GetRendererGroups();
			if (groups == null || groups.Length == 0) return 0;
			int n = 0;
			for (int g = 0; g < groups.Length; g++)
				if (!string.IsNullOrEmpty(groups[g].id)) n++;
			return n;
		}

		private void PushPreviewToControl()
		{
			if (_control == null || _model == null) return;
			if (_suppressLivePreview) return;
			_control.BeginOrUpdatePickerPreview(
				_model,
				_entryIdx,
				_selectedShape,
				_selectedPins ?? Array.Empty<string>(),
				_intensity,
				_previewMode,
				_swapComponentIdx);
		}








		private void RebuildFlatList()
		{
			_flatNames.Clear();
			_coverage = _control != null
				? _control.ResolveAddSurfaceCoverage(_model)
				: RigSetupControl.AddSurfaceCoverage.ShowAll;
			if (_control == null) return;

			if (_nameView == ShapeNameView.Raw)
			{
				var index = _control.AcquireBrainShapeIndexForPicker();
				var seen = new HashSet<string>(StringComparer.Ordinal);
				for (int i = 0; i < index.Count; i++)
				{
					var n = index[i].Name;
					if (string.IsNullOrEmpty(n) || !seen.Add(n)) continue;
					if (!_control.IsShapeAddable(_model, n, _coverage)) continue;
					if (!PassesVitalityFilter(n)) continue;
					_flatNames.Add(n);
				}
			}
			else
			{

				var cores = _control.AcquireBindableNamesForPicker(_model);
				for (int i = 0; i < cores.Count; i++)
				{
					var n = cores[i];
					if (string.IsNullOrEmpty(n)) continue;
					if (!_control.IsShapeAddable(_model, n, _coverage)) continue;
					if (!PassesVitalityFilter(n)) continue;
					_flatNames.Add(n);
				}
			}
		}







		private bool PassesVitalityFilter(string shape)
		{
			if (_vitalityFilter == ShapeVitalityFilter.All) return true;
			if (_control == null || _model == null) return true;

			var states = _control.GetPresenceStatesForShape(_model, shape);
			if (states == null || states.Length == 0) return true;

			for (int i = 0; i < states.Length; i++)
				if (states[i] == RigSetupPresenceState.Alive) return true;

			return false;
		}

		private void OnDisable()
		{
			if (_suppressOnDisableEnd) return;
			_control?.EndPickerPreview();
		}







		private void OnGUI()
		{
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				DrawTitleStrip();
				DrawPreviewModeDropdown();
				DrawSearchSection();
				FaceCueEditorDrawers.HairlineSeparator();
				DrawListSection();
				FaceCueEditorDrawers.HairlineSeparator();
				DrawIntensitySection();
				DrawPinSection();
				DrawSelectedStatusSection();
				FaceCueEditorDrawers.HairlineSeparator();
				DrawFooterButtons();
			}
			finally
			{


				FaceCueEditorDrawers.FlushDeferredTooltip();
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawTitleStrip()
		{
			string subtitle = string.IsNullOrEmpty(_entryName)
				? null : Capitalize(_descriptor.EntryNoun) + ": " + _entryName;
			FaceCueEditorDrawers.Title(WindowTitle, subtitle,
				withLine: true, titleFontSize: 14, titleTopSpacing: 2f);
		}

		private static string Capitalize(string s)
			=> string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);








		private void DrawPreviewModeDropdown()
		{
			float previewLabelW = MeasuredLabelWidth("Preview");
			float driveLabelW = MeasuredLabelWidth("Drive");

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Label("Preview", GUILayout.Width(previewLabelW));
					Rect btnRect = GUILayoutUtility.GetRect(80f, 20f,
						GUILayout.ExpandWidth(true), GUILayout.Height(20f));
					FaceCueEditorDrawers.GutterPicker(btnRect,
						PreviewModeLabels[(int)_previewMode],
						"Additive shows the candidate combined with the existing " + _descriptor.EntryNoun + ". Individual shows the candidate on its own.",
						anchorRect =>
						{
							Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchorRect.position), anchorRect.size);
							var items = new List<RigSetupTextDropdown.Item>();
							for (int i = 0; i < PreviewModeLabels.Length; i++)
							{
								int captured = i;
								items.Add(RigSetupTextDropdown.Item.Pick(
									PreviewModeLabels[i],
									(int)_previewMode == captured,
									() =>
									{
										_previewMode = (RigSetupControl.PickerPreviewMode)captured;
										PushPreviewToControl();
										Repaint();
									}));
							}
							RigSetupTextDropdown.Show(screen, items);
						});

					GUILayout.Space(4f);
					GUILayout.Label("Drive", GUILayout.Width(driveLabelW));
					Rect driveRect = GUILayoutUtility.GetRect(80f, 20f,
						GUILayout.ExpandWidth(true), GUILayout.Height(20f));
					using (new EditorGUI.DisabledScope(true))
					{
						string driveLabel = _control != null
							? _control.RigDriveMode.ToString()
							: "—";
						string driveTooltip = BuildDriveModeTooltip();
						FaceCueEditorDrawers.GutterPicker(driveRect, driveLabel, driveTooltip,
							_ => {  });
					}
				}
			},
			nested: true,
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}





		private static float MeasuredLabelWidth(string text)
		{
			float natural = EditorStyles.label.CalcSize(new GUIContent(text)).x;
			return Mathf.Max(30f, Mathf.Ceil(natural * 1.08f));
		}





		private string BuildDriveModeTooltip()
		{
			if (_control == null) return "Main window not bound.";

			var mode = _control.RigDriveMode;
			string entry = _descriptor.EntryNoun;
			string current = mode == RigSetupRigDriveMode.Off
				? "Off: the main window is not driving the rig."
				: mode == RigSetupRigDriveMode.Drive
					? "Drive: the main window continuously writes the selected " + entry + " to the renderer, so edits you make on the renderer get overwritten."
					: "Mirror: like Drive, and also captures edits you make on the renderer back into the " + entry + ".";

			return
				"Main window's rig drive mode (read-only).\n\n"
				+ current + "\n\n"
				+ "While this picker is open it force-drives the rig with the candidate "
				+ "(blendshape + pin set + intensity) so you can see your pick in context. "
				+ "On Apply or Cancel, the picker stops driving and the main window resumes "
				+ "the mode shown here.\n\n"
				+ "To change this mode, use the drive-mode toggle in the rig-setup window's toolbar.";
		}

		private void DrawSearchSection()
		{



			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					GUI.SetNextControlName(SearchControlName);
					_filter = EditorGUILayout.TextField(_filter ?? string.Empty,
						EditorStyles.toolbarSearchField);



					Rect vitalityRect = GUILayoutUtility.GetRect(ToolbarDropdownWidth, 18f,
						GUILayout.Width(ToolbarDropdownWidth), GUILayout.Height(18f));
					FaceCueEditorDrawers.GutterPicker(vitalityRect,
						VitalityFilterLabels[(int)_vitalityFilter],
						"Alive lists only shapes that move geometry on at least one group's meshes. " +
						"All lists every shape the rig carries, including copies that move nothing.",
						anchorRect =>
						{
							Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchorRect.position),
								anchorRect.size);
							var items = new List<RigSetupTextDropdown.Item>();
							for (int i = 0; i < VitalityFilterLabels.Length; i++)
							{
								int captured = i;
								items.Add(RigSetupTextDropdown.Item.Pick(
									VitalityFilterLabels[i],
									(int)_vitalityFilter == captured,
									() =>
									{
										_vitalityFilter = (ShapeVitalityFilter)captured;
										RebuildFlatList();
										_scroll = Vector2.zero;
										Repaint();
									}));
							}
							RigSetupTextDropdown.Show(screen, items);
						});




					Rect nameViewRect = GUILayoutUtility.GetRect(ToolbarDropdownWidth, 18f,
						GUILayout.Width(ToolbarDropdownWidth), GUILayout.Height(18f));
					FaceCueEditorDrawers.GutterPicker(nameViewRect,
						NameViewLabels[(int)_nameView],
						"Group lists one row per shape, binding every mesh's copy of it at once. " +
						"Raw lists each mesh's copy separately, for a rig that needs them authored apart.",
						anchorRect =>
						{
							Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchorRect.position),
								anchorRect.size);
							var items = new List<RigSetupTextDropdown.Item>();
							for (int i = 0; i < NameViewLabels.Length; i++)
							{
								int captured = i;
								items.Add(RigSetupTextDropdown.Item.Pick(
									NameViewLabels[i],
									(int)_nameView == captured,
									() =>
									{
										_nameView = (ShapeNameView)captured;
										RebuildFlatList();
										_scroll = Vector2.zero;
										Repaint();
									}));
							}
							RigSetupTextDropdown.Show(screen, items);
						});
				}





				if (_searchFocusFrames > 0)
				{
					EditorGUI.FocusTextInControl(SearchControlName);
					_searchFocusFrames--;
					if (_searchFocusFrames > 0) Repaint();
				}
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}





		private void DrawListSection()
		{



			if (_flatNames.Count == 0 && _vitalityFilter == ShapeVitalityFilter.Alive)
			{
				FaceCueEditorDrawers.InfoBox(
					"Nothing here moves geometry on this map's groups. Switch the filter to All to " +
					"see every shape the rig carries, including the copies that move nothing.",
					MessageType.Info);
				return;
			}

			if (_flatNames.Count == 0
				&& _coverage != RigSetupControl.AddSurfaceCoverage.ShowAll)
			{
				DrawCoverageEmptyState();
				return;
			}

			string filter = (_filter ?? string.Empty).Trim();
			bool hasFilter = filter.Length > 0;

			var visible = FilterCells(_flatNames, filter, hasFilter);




			int selectedCellIdx = ResolveSelectedCellIndex(visible);
			_resolvedSelectedCellName = selectedCellIdx >= 0 ? visible[selectedCellIdx] : null;





			if (_pendingScrollFrames > 0 && selectedCellIdx >= 0)
			{
				float targetY = selectedCellIdx * (CellHeight + CellGap);
				_scroll.y = Mathf.Max(0f, targetY - 40f);
				_pendingScrollFrames--;
				if (_pendingScrollFrames > 0) Repaint();
			}
			else if (_pendingScrollFrames > 0)
			{

				_pendingScrollFrames--;
			}

			_scroll = EditorGUILayout.BeginScrollView(_scroll,
				GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
			try
			{
				for (int i = 0; i < visible.Count; i++)
					DrawCell(visible[i]);
			}
			finally
			{
				EditorGUILayout.EndScrollView();
			}
		}




		private void DrawCoverageEmptyState()
		{
			GUILayout.Space(8);
			string msg = _coverage == RigSetupControl.AddSurfaceCoverage.RequireGroupsEmpty
				? "This map has no renderer groups, and \"Require renderer groups\" is on. "
					+ "Add a group to choose which renderers can receive blendshapes."
				: "The current renderer groups don't cover any blendshapes on this rig. "
					+ "Add coverage, or edit the groups in setup.";
			FaceCueEditorDrawers.InfoBox(msg, MessageType.Info);
			GUILayout.Space(6);

			FaceCueEditorDrawers.Button(
				new GUIContent("Add all",
					"Create one group named \"all\" matching every renderer. Resolves "
					+ "identically to a map with no groups, so nothing changes at runtime."),
				() =>
				{
					_control.AddMatchAllRendererGroup(_model);
					RebuildFlatList();
					Repaint();
				},
				width: 0f, height: 24f, verticalGutter: 2f);

			FaceCueEditorDrawers.Button(
				new GUIContent("Open renderer settings",
					"Close the picker and jump to the Renderer Groups setup to declare groups by hand."),
				() =>
				{
					_control.OpenRendererGroupsSettingsAndFlash();
					Close();
				},
				width: 0f, height: 24f, verticalGutter: 2f);

			GUILayout.FlexibleSpace();
		}

		private int ResolveSelectedCellIndex(List<string> visible)
		{
			if (string.IsNullOrEmpty(_selectedShape) || visible == null || visible.Count == 0)
				return -1;
			return visible.IndexOf(_selectedShape);
		}









		private static int FuzzyScore(string source, string pattern)
		{
			if (string.IsNullOrWhiteSpace(pattern)) return 0;
			if (string.IsNullOrEmpty(source)) return int.MaxValue;

			string normalizedSource = NormalizeForSearch(source);
			string lowered = pattern.ToLowerInvariant();

			int total = 0;
			int p = 0;
			while (p < lowered.Length)
			{
				while (p < lowered.Length && char.IsWhiteSpace(lowered[p])) p++;
				if (p >= lowered.Length) break;

				int tokenEnd = p;
				while (tokenEnd < lowered.Length && !char.IsWhiteSpace(lowered[tokenEnd])) tokenEnd++;

				int score = FuzzySubseqScore(normalizedSource, lowered, p, tokenEnd - p);
				if (score == int.MaxValue) return int.MaxValue;
				total += score;

				p = tokenEnd;
			}
			return total;
		}





		private static int FuzzySubseqScore(string source, string pattern,
			int patternStart, int patternLen)
		{
			if (patternLen <= 0) return 0;
			int s = 0;
			int p = patternStart;
			int end = patternStart + patternLen;
			int firstMatch = -1;
			int lastMatch = -1;
			int gaps = 0;
			while (s < source.Length && p < end)
			{
				if (source[s] == pattern[p])
				{
					if (firstMatch < 0) firstMatch = s;
					else gaps += s - lastMatch - 1;
					lastMatch = s;
					p++;
				}
				s++;
			}
			if (p < end) return int.MaxValue;
			return firstMatch * 10 + gaps;
		}





		private static string NormalizeForSearch(string source)
		{
			var sb = new StringBuilder(source.Length + 4);
			bool prevSpace = true;
			for (int i = 0; i < source.Length; i++)
			{
				char c = source[i];
				if (char.IsLetterOrDigit(c))
				{
					if (!prevSpace
						&& char.IsUpper(c)
						&& i > 0
						&& char.IsLower(source[i - 1]))
					{
						sb.Append(' ');
					}
					sb.Append(char.ToLowerInvariant(c));
					prevSpace = false;
				}
				else
				{
					if (!prevSpace)
					{
						sb.Append(' ');
						prevSpace = true;
					}
				}
			}
			return sb.ToString();
		}

		private static List<string> FilterCells(List<string> names, string filter, bool hasFilter)
		{
			if (!hasFilter) return names;
			var scored = new List<(int score, int origIdx, string name)>(names.Count);
			for (int i = 0; i < names.Count; i++)
			{
				int score = FuzzyScore(names[i], filter);
				if (score == int.MaxValue) continue;
				scored.Add((score, i, names[i]));
			}
			scored.Sort((a, b) =>
			{
				int c = a.score.CompareTo(b.score);
				return c != 0 ? c : a.origIdx.CompareTo(b.origIdx);
			});
			var visible = new List<string>(scored.Count);
			for (int i = 0; i < scored.Count; i++) visible.Add(scored[i].name);
			return visible;
		}

		private void DrawCell(string name)
		{
			int ownerSlot = (_ownerMap != null && _ownerMap.TryGetValue(name, out int os))
				? os : RigSetupShapeOwnership.NoOwner;
			bool owned = ownerSlot != RigSetupShapeOwnership.NoOwner;
			bool isAddMode = _swapComponentIdx < 0;



			bool enforce = _control != null && _control.EnforceShapeOwnership;
			bool disabled = RigSetupShapeOwnership.BlocksAuthoring(
				ownerSlot, name, _initialShape ?? string.Empty, enforce);
			bool isSelected = _resolvedSelectedCellName != null
				&& string.Equals(name, _resolvedSelectedCellName, StringComparison.Ordinal);

			Rect row = GUILayoutUtility.GetRect(0f, CellHeight,
				GUILayout.ExpandWidth(true), GUILayout.Height(CellHeight));
			GUILayout.Space(CellGap);

			if (Event.current.type == EventType.Repaint)
			{
				var themer = FaceCueEditorDrawers.Themer;
				if (isSelected)
					EditorGUI.DrawRect(row, themer.ListElementSelectedBackground);
				else if (!disabled && row.Contains(Event.current.mousePosition))
					EditorGUI.DrawRect(row, themer.ListElementBackground);


				Rect labelRect = new Rect(row.x + CellHorizontalPadding, row.y,
					row.width - CellHorizontalPadding * 2f, row.height);
				var labelStyle = CellLabelStyle();
				Color saved = labelStyle.normal.textColor;
				Color tc = themer.TextColor;
				if (disabled) tc.a *= 0.5f;
				labelStyle.normal.textColor = tc;
				GUI.Label(labelRect, NameLabel(name), labelStyle);
				labelStyle.normal.textColor = saved;


				DrawCellPresenceDots(row, name);
			}

			if (!disabled)
				EditorGUIUtility.AddCursorRect(row, MouseCursor.Link);

			string ownerLabel = owned ? OwnerComponentLabel(ownerSlot) : null;
			string tooltip = disabled
				? "Already used by " + ownerLabel + " on this " + _descriptor.EntryNoun
					+ ". One Blendshape Per Component is on. Turn it off in the Settings menu to allow duplicates."
				: owned
					? "Already used by " + ownerLabel + " on this " + _descriptor.EntryNoun + "."
					: name;

			int dotCount = CountDeclaredGroups();
			float stripReserve = dotCount > 0
				? CellHorizontalPadding + CellNameDotsGap
					+ dotCount * PresenceDotSize + (dotCount - 1) * PresenceDotGap
				: 0f;
			GUI.Label(new Rect(row.x, row.y, Mathf.Max(0f, row.width - stripReserve), row.height),
				new GUIContent(string.Empty, tooltip));

			if (!disabled
				&& Event.current.type == EventType.MouseDown
				&& Event.current.button == 0
				&& row.Contains(Event.current.mousePosition))
			{
				_selectedShape = name;



				if (isAddMode) _selectedPins = Array.Empty<string>();
				PushPreviewToControl();
				Event.current.Use();
				Repaint();
			}
		}

		private void DrawCellPresenceDots(Rect row, string name)
		{
			var groups = _model?.GetRendererGroups();
			if (groups == null || groups.Length == 0) return;

			int dotCount = 0;
			for (int g = 0; g < groups.Length; g++)
				if (!string.IsNullOrEmpty(groups[g].id)) dotCount++;
			if (dotCount == 0) return;

			float stripWidth = dotCount * PresenceDotSize + (dotCount - 1) * PresenceDotGap;
			var states = _control.GetPresenceStatesForShape(_model, name);
			Color sharedAccent = _control.AcquireSharedRendererGroupAccent;

			float xRight = row.xMax - CellHorizontalPadding;
			float xLeft = xRight - stripWidth;
			float yCenter = row.y + (row.height - PresenceDotSize) * 0.5f;

			float x = xLeft;
			for (int g = 0; g < groups.Length; g++)
			{
				if (string.IsNullOrEmpty(groups[g].id)) continue;
				RigSetupPresenceState state = g < states.Length ? states[g] : RigSetupPresenceState.Absent;
				Color accent = sharedAccent;
				if (!string.IsNullOrEmpty(groups[g].color)
					&& ResolvedRendererGroups.TryParseColor(groups[g].color, out var parsed))
					accent = parsed;

				Rect dotRect = new Rect(x, yCenter, PresenceDotSize, PresenceDotSize);
				RigSetupDotPainter.Draw(dotRect, _control.PresenceDotStyle(state), accent);



				if (dotRect.Contains(Event.current.mousePosition))
					_control.RequestPresenceDotTooltip(dotRect,
						new Rect(0f, 0f, position.width, position.height), _model, name, g, accent);

				x += PresenceDotSize + PresenceDotGap;
			}
		}

		private string NameLabel(string name)
		{
			bool owned = _ownerMap != null && _ownerMap.ContainsKey(name);
			return owned ? name + "  ✓" : name;
		}

		private static GUIStyle _cellLabelStyle;
		private static GUIStyle CellLabelStyle()
		{
			if (_cellLabelStyle == null)
			{
				_cellLabelStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					fontSize = 12,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			return _cellLabelStyle;
		}





		private void DrawIntensitySection()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{




				float prevLabelWidth = EditorGUIUtility.labelWidth;
				float prevFieldWidth = EditorGUIUtility.fieldWidth;
				EditorGUIUtility.labelWidth = Mathf.Ceil(MeasuredLabelWidth("Intensity") * 1.15f);
				EditorGUIUtility.fieldWidth = 28f;
				try
				{
					FaceCueEditorDrawers.Field<float>(
						"Intensity",
						() => _intensity,
						v =>
						{
							if (Mathf.Approximately(v, _intensity)) return;
							_intensity = Mathf.Clamp01(v);
							_control?.UpdatePickerPreviewWeight(_intensity);
						},
						FieldTier.None,
						tooltip: "Weight committed when you confirm. Updates the live preview as you drag.",
						rangeMin: 0f, rangeMax: 1f);
				}
				finally
				{
					EditorGUIUtility.labelWidth = prevLabelWidth;
					EditorGUIUtility.fieldWidth = prevFieldWidth;
				}
			});
		}

		private void DrawPinSection()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Label("Pin", GUILayout.Width(MeasuredLabelWidth("Pin")));
					string label = FormatPinBadge(_selectedPins);
					Rect btnRect = GUILayoutUtility.GetRect(0f, 22f,
						GUILayout.ExpandWidth(true), GUILayout.Height(22f));



					FaceCueEditorDrawers.Button(btnRect,
						new GUIContent(label,
							"Choose which renderer groups this blendshape binds to. \"Any\" follows the driver's active selection."),
						() => OpenPinDropdown(btnRect),
						horizontalIndent: 0f,
						height: 22f, verticalGutter: 0f);
				}
			});
		}

		private static string FormatPinBadge(string[] pins)
		{
			if (pins == null || pins.Length == 0) return "Any";
			var sb = new StringBuilder();
			for (int i = 0; i < pins.Length; i++)
			{
				if (i > 0) sb.Append(", ");
				sb.Append(pins[i]);
			}
			return sb.ToString();
		}

		private void OpenPinDropdown(Rect anchor)
		{
			if (_control == null || _model == null) return;
			var groups = _model.GetRendererGroups();
			if (groups == null || groups.Length == 0) return;

			var activeIds = _descriptor.GetActiveRendererGroupIds?.Invoke();
			bool useDefaults = activeIds == null || activeIds.Length == 0;
			var activeSet = new HashSet<string>(StringComparer.Ordinal);
			if (!useDefaults)
				for (int i = 0; i < activeIds.Length; i++)
					if (!string.IsNullOrEmpty(activeIds[i])) activeSet.Add(activeIds[i]);

			Color sharedAccent = _control.AcquireSharedRendererGroupAccent;

			var entries = new List<RigSetupMultiPinDropdown.Entry>();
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
				entries.Add(new RigSetupMultiPinDropdown.Entry
				{
					Id = group.id,
					Label = group.id,
					IsActive = isActive,
					AccentColor = accent,
				});
			}
			if (entries.Count == 0) return;

			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			RigSetupMultiPinDropdown.Show(screen, entries, _selectedPins,
				newPins =>
				{
					_selectedPins = newPins ?? Array.Empty<string>();
					PushPreviewToControl();
					Repaint();
				});
		}





		private static GUIStyle _selectedStatusStyle;
		private static GUIStyle SelectedStatusStyle()
		{
			if (_selectedStatusStyle == null)
			{
				_selectedStatusStyle = new GUIStyle(EditorStyles.label)
				{
					alignment = TextAnchor.MiddleLeft,
					fontStyle = FontStyle.Bold,
					fontSize = 12,
					padding = new RectOffset(2, 2, 0, 0),
				};
			}
			return _selectedStatusStyle;
		}

		private void DrawSelectedStatusSection()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				bool hasSelection = !string.IsNullOrEmpty(_selectedShape);
				string text = hasSelection
					? "Selected: " + _selectedShape
						+ "  [" + FormatPinBadge(_selectedPins) + "]"
					: "(Pick a Blendshape)";

				Rect r = GUILayoutUtility.GetRect(
					new GUIContent(text), SelectedStatusStyle(),
					GUILayout.ExpandWidth(true), GUILayout.Height(22f));
				GUI.Label(r, new GUIContent(text,
					hasSelection
						? "Click to scroll the list to the selected blendshape."
						: "Click a blendshape in the list to select it."),
					SelectedStatusStyle());

				if (hasSelection)
				{
					EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);
					if (Event.current.type == EventType.MouseDown && Event.current.button == 0
						&& r.Contains(Event.current.mousePosition))
					{
						_pendingScrollFrames = InitialScrollFireFrames;
						Event.current.Use();
						Repaint();
					}
				}
			});
		}





		private const float FooterButtonsAreaHeight = 40f;
		private const float FooterButtonHeight = 22f;

		private void DrawFooterButtons()
		{
			using (new EditorGUILayout.VerticalScope(GUILayout.Height(FooterButtonsAreaHeight)))
			{
				GUILayout.FlexibleSpace();
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.FlexibleSpace();

					FaceCueEditorDrawers.Button(
						new GUIContent("Cancel", "Discard the selection and close."),
						() => Close(),
						width: 80f, height: FooterButtonHeight, verticalGutter: 0f);

					GUILayout.Space(8f);

					using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(_selectedShape)))
					{
						FaceCueEditorDrawers.Button(
							new GUIContent(ConfirmButtonLabel(),
								"Commit the selection and close."),
							ConfirmAndClose,
							width: 90f, height: FooterButtonHeight, verticalGutter: 0f);
					}

					GUILayout.FlexibleSpace();
				}
				GUILayout.FlexibleSpace();
			}
		}

		private string ConfirmButtonLabel()
		{
			if (_swapComponentIdx < 0) return "Add";
			bool patternUnchanged = string.Equals(_selectedShape, _initialShape, StringComparison.Ordinal);
			return patternUnchanged ? "Apply" : "Swap";
		}

		private void ConfirmAndClose()
		{
			if (_control == null || _model == null || string.IsNullOrEmpty(_selectedShape))
			{
				Close();
				return;
			}

			_suppressOnDisableEnd = true;
			_control.EndPickerPreview();

			string[] pins = _selectedPins ?? Array.Empty<string>();
			if (_commitOverride != null)
				_commitOverride(_selectedShape, pins, _intensity);
			else if (_swapComponentIdx >= 0)
				_model.SwapComponent(_entryIdx, _swapComponentIdx,
					_selectedShape, pins, _intensity, "Swap " + Capitalize(_descriptor.EntryNoun) + " Row");
			else
				_model.AddComponent(_entryIdx, _selectedShape, pins, _intensity);

			Close();
		}
	}
}
#endif
