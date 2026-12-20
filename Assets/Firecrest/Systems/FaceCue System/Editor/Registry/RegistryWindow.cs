// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{










	internal sealed partial class RegistryWindow : EditorWindow
	{
		[SerializeField] private FaceCueRegistry _registry;
		[SerializeField] private Vector2 _scroll;
		[SerializeField] private string _search;
		[SerializeField] private RegistryLanguageFilter _languageFilter;

		private RegistryModel _model;
		private FaceCueFieldHighlight _flash;



		private string _activeSearch;


		private RegistryLanguageFilter _activeLanguageFilter;


		private bool FilterActive => _activeSearch != null || _activeLanguageFilter != RegistryLanguageFilter.All;






		private bool _autoValidate = true;


		[BalayageSaltireEntrechat(kOrthodromeQuiff)] private const string s_kaonTauonEntrelacPesade = "This belongs inside your own product, not out on its own.";

		private int _cuesUnderResources;
		private bool _cuesUnderResourcesDirty = true;




		private const string DefaultRegistryResourcesKey = "FaceCue/DefaultCueRegistry";

		[MenuItem("Tools/FaceCue/Cue Registry", priority = 22)]
		internal static RegistryWindow Open()
		{
			var window = GetWindow<RegistryWindow>("Cue Registry");
			window.minSize = new Vector2(560, 380);
			return window;
		}








		internal static RegistryWindow Open(FaceCueRegistry registry)
		{
			var window = Open();
			if (registry != null) window.SetRegistry(registry);
			return window;
		}

		private void OnEnable()
		{
			titleContent = new GUIContent("Cue Registry");
			_flash = new FaceCueFieldHighlight(Repaint);
			_autoValidate = RegistryWindowSettings.AutoValidate;
			if (_registry == null) _registry = ResolveDefaultRegistry();
			EditorApplication.projectChanged += OnProjectChanged;
			CueRegistryLanguages.Changed += OnLanguagesChanged;
			RebuildModel();
			ScheduleInformCheck();
		}

		private void OnFocus()
		{


			RecomputeAddressableDups();
			ApplySettings();


			RefreshLineSources();
		}





		private void OnProjectChanged()
		{
			InvalidateRowFindings();
			InvalidateMissingCues();
			InvalidateResourceCount();
			InvalidateVisibleRows();
			Repaint();
		}

		private void OnDisable()
		{


			EditorApplication.projectChanged -= OnProjectChanged;
			CueRegistryLanguages.Changed -= OnLanguagesChanged;
			_model?.UnsubscribeUndo();
			CancelInformCheck();
		}

		private void OnDestroy()
		{

			PruneNullEntries();
			_model?.UnsubscribeUndo();
			ForgetInformedRegistry();
		}

		private void RebuildModel()
		{
			_model?.UnsubscribeUndo();
			if (_registry == null)
			{
				_model = null;
				return;
			}
			_model = new RegistryModel(_registry);
			_model.DataMutated += RecomputeAddressableDups;
			_model.DataMutated += InvalidateMissingCues;
			_model.DataMutated += InvalidateRowFindings;
			_model.DataMutated += InvalidateResourceCount;
			_model.DataMutated += InvalidateVisibleRows;
			_model.DataMutated += Repaint;
			_model.UndoRedoApplied += InvalidateMissingCues;
			_model.UndoRedoApplied += InvalidateRowFindings;
			_model.UndoRedoApplied += InvalidateResourceCount;
			_model.UndoRedoApplied += InvalidateVisibleRows;
			_model.UndoRedoApplied += Repaint;
			_model.SubscribeUndo();
			RecomputeAddressableDups();
			InvalidateMissingCues();
			InvalidateRowFindings();
			InvalidateResourceCount();
			InvalidateVisibleRows();



			ClearRowAnchors();



			var opened = _registry;
			FaceCueEditorTick.Once(() => RefreshLanguagesOf(opened));
		}

		private void RefreshLanguagesOf(FaceCueRegistry registry)
		{
			if (this == null || registry == null || registry != _registry) return;
			if (CueRegistryLanguages.Refresh(registry) == 0) return;
			InvalidateRowFindings();
			InvalidateVisibleRows();
			Repaint();
		}

		private void SetRegistry(FaceCueRegistry registry)
		{
			if (_registry == registry) return;
			PruneNullEntries();
			_selected.Clear();
			_registry = registry;
			RebuildModel();
			CloseInformPopups();
			ScheduleInformCheck();
			Repaint();
		}



		private static FaceCueRegistry ResolveDefaultRegistry()
			=> RegistryEditorShared.ResolveDefaultRegistry();

		private void OnGUI()
		{


			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height),
					FaceCueEditorDrawers.PanelSurface);


			if (Event.current.type == EventType.DragUpdated || Event.current.type == EventType.DragExited)
				_dropHoverKey = null;

			_flash.Tick();

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				FaceCueEditorDrawers.WindowHeader("Cue Registry",
					"Organize the cue files your characters play, and check they are set up to load");

				DrawTopBar();

				if (_registry == null)
				{

					GUILayout.FlexibleSpace();
					using (new EditorGUILayout.HorizontalScope())
					{
						GUILayout.FlexibleSpace();
						using (new EditorGUILayout.VerticalScope(GUILayout.Width(380f)))
							FaceCueEditorDrawers.InfoBox(
								"No cue registry is assigned. Use the Registry dropdown to create the shared " +
								"one, saved under Resources/FaceCue/, or assign one above.",
								MessageType.Info);
						GUILayout.FlexibleSpace();
					}
					GUILayout.FlexibleSpace();
					return;
				}

				ResolveFilters();
				EnsureRowFindings();
				DrawSearchBar();

				DrawRegistryLevelIssues();



				RigSetupBindRehomeDrag.BeginPass();

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				DrawGroups();
				RigSetupBindRehomeDrag.DrawOverlayAndResolve(OnRehomeDrop);
				EditorGUILayout.EndScrollView();
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}





		private const float TopBarHeight = 22f;
		private const float TopBarLabelWidth = 56f;
		private const float TopBarFieldMin = 140f;
		private const float TopBarFieldMax = 320f;
		private const float TopBarDropdownWidth = 96f;
		private const float TopBarGearWidth = 28f;


		[BalayageSaltireEntrechat(LatticinoIkatFuttock)] private const string kOrthodromeQuiff = "This notice must stay with the code.";
		private void DrawTopBar()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(TopBarHeight)))
				{


					Rect actRect = GUILayoutUtility.GetRect(TopBarDropdownWidth, TopBarHeight,
						GUILayout.Width(TopBarDropdownWidth), GUILayout.Height(TopBarHeight));
					string actLabel = _selected.Count > 0 ? "Actions (" + _selected.Count + ")" : "Actions";
					FaceCueEditorDrawers.GutterPicker(actRect, actLabel,
						"Bulk actions on the selected entries.", activator => ShowActionMenu(activator));

					GUILayout.FlexibleSpace();

					Rect ddRect = GUILayoutUtility.GetRect(TopBarDropdownWidth, TopBarHeight,
						GUILayout.Width(TopBarDropdownWidth), GUILayout.Height(TopBarHeight));
					FaceCueEditorDrawers.GutterPicker(ddRect, "Registry", "Registry actions.",
						activator => ShowRegistryDropdown(activator));

					GUILayout.Space(6f);

					Rect fr = GUILayoutUtility.GetRect(TopBarFieldMin, TopBarHeight,
						GUILayout.MinWidth(TopBarFieldMin), GUILayout.MaxWidth(TopBarFieldMax),
						GUILayout.Height(TopBarHeight));
					Rect fieldRect = new Rect(fr.x,
						fr.y + (fr.height - EditorGUIUtility.singleLineHeight) * 0.5f,
						fr.width, EditorGUIUtility.singleLineHeight);
					using (var change = new EditorGUI.ChangeCheckScope())
					{
						var picked = (FaceCueRegistry)EditorGUI.ObjectField(
							fieldRect, _registry, typeof(FaceCueRegistry), false);
						if (change.changed) SetRegistry(picked);
					}

					GUILayout.Space(6f);
					DrawTopBarSeparator();
					Rect gearRect = GUILayoutUtility.GetRect(TopBarGearWidth, TopBarHeight,
						GUILayout.Width(TopBarGearWidth), GUILayout.Height(TopBarHeight));
					Rect gearScreen = new Rect(GUIUtility.GUIToScreenPoint(gearRect.position), gearRect.size);
					FaceCueEditorDrawers.Button(gearRect, new GUIContent("⚙", "Registry settings."),
						() => RegistrySettingsPopup.Show(gearScreen, ApplySettings),
						horizontalIndent: 0f, height: TopBarHeight, verticalGutter: 0f);
				}
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}





		private const string SearchControlName = "FaceCueRegistry.Search";
		private const float SearchCountWidth = 90f;

		private static GUIStyle s_searchCountStyle;
		private static GUIStyle SearchCountStyle => s_searchCountStyle ??= new GUIStyle(EditorStyles.miniLabel)
		{
			alignment = TextAnchor.MiddleRight,
		};




		private void DrawSearchBar()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(TopBarHeight)))
				{






					Rect fr = GUILayoutUtility.GetRect(TopBarFieldMin, TopBarHeight,
						GUILayout.ExpandWidth(true), GUILayout.Height(TopBarHeight));
					float fieldHeight = EditorStyles.toolbarSearchField.fixedHeight > 0f
						? EditorStyles.toolbarSearchField.fixedHeight
						: EditorGUIUtility.singleLineHeight;
					Rect fieldRect = new Rect(fr.x, fr.y + (fr.height - fieldHeight) * 0.5f, fr.width, fieldHeight);

					GUI.SetNextControlName(SearchControlName);
					_search = EditorGUI.TextField(fieldRect, _search ?? string.Empty,
						EditorStyles.toolbarSearchField);


					if (_languageCounts.OffersAny)
					{
						GUILayout.Space(6f);
						Rect pickerRect = GUILayoutUtility.GetRect(LanguageFilterWidth, TopBarHeight,
							GUILayout.Width(LanguageFilterWidth), GUILayout.Height(TopBarHeight));



						pickerRect.height -= 1f;
						DrawLanguageFilterPicker(pickerRect);
					}



					if (FilterActive)
					{
						CountEntries(out int visible, out int total);
						GUILayout.Space(6f);
						Rect countRect = GUILayoutUtility.GetRect(SearchCountWidth, TopBarHeight,
							GUILayout.Width(SearchCountWidth), GUILayout.Height(TopBarHeight));
						GUI.Label(countRect, visible + " of " + total, SearchCountStyle);
					}
				}



				var e = Event.current;
				if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape
					&& GUI.GetNameOfFocusedControl() == SearchControlName)
				{
					_search = string.Empty;
					GUIUtility.keyboardControl = 0;
					e.Use();
					Repaint();
				}
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}



		private void CountEntries(out int visible, out int total)
		{
			visible = 0;
			total = 0;
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				total += slot.group.Entries.Length;
				visible += VisibleRows(slot.key).Count;
			}
		}

		private void DrawTopBarSeparator()
		{
			Rect r = GUILayoutUtility.GetRect(1f, TopBarHeight, GUILayout.Width(1f), GUILayout.Height(TopBarHeight));
			if (Event.current.type == EventType.Repaint)
			{
				Rect line = new Rect(r.x, r.y + 3f, 1f, Mathf.Max(0f, r.height - 6f));
				EditorGUI.DrawRect(line, FaceCueEditorDrawers.TitleHairlineColor);
			}
			GUILayout.Space(4f);
		}


		private void ShowRegistryDropdown(Rect activator)
		{
			var items = new List<RigSetupTextDropdown.Item>();


			items.Add(ResolveDefaultRegistry() == null
				? RigSetupTextDropdown.Item.Pick("Create Global Registry", false, CreateGlobalRegistry)
				: RigSetupTextDropdown.Item.DisabledHint("Create Global Registry"));
			items.Add(RigSetupTextDropdown.Item.Pick("Create Custom Registry…", false, CreateCustomRegistry));
			items.Add(RigSetupTextDropdown.Item.SeparatorRow());

			if (_registry != null)
			{
				items.Add(RigSetupTextDropdown.Item.Pick("Rebuild Index", false, () => _model?.RebuildIndex()));
				items.Add(RigSetupTextDropdown.Item.Pick("Validate", false, () => ValidateRegistry(null)));
				var shown = _registry;
				items.Add(RigSetupTextDropdown.Item.Pick("Language Report", false, () => RegistryLanguageReport.Show(this, shown)));



				items.Add(RigSetupTextDropdown.Item.Pick("Auto-Validate", _autoValidate, ToggleAutoValidate));



				int orphans = CollectOrphans(null).Count;
				items.Add(orphans > 0
					? RigSetupTextDropdown.Item.Pick("Remove Orphans (" + orphans + ")", false,
						() => RemoveOrphansInteractive(null, null))
					: RigSetupTextDropdown.Item.DisabledHint("Remove Orphans"));
			}
			else
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Rebuild Index"));
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Validate"));
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Language Report"));
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Remove Orphans"));
			}

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());


			items.Add(_registry != null
				? RigSetupTextDropdown.Item.Pick("Import Last Bake", false, ImportLastBake)
				: RigSetupTextDropdown.Item.DisabledHint("Import Last Bake"));

			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, items);
		}




		private void ImportLastBake()
		{
			string cached = EditorPrefs.GetString(Baker.PhonemeCueBakerWindow.EditorPrefsOutputDirKey, string.Empty);
			string folder = !string.IsNullOrEmpty(cached) && Directory.Exists(cached)
				? cached
				: EditorUtility.OpenFolderPanel("Pick a bake output folder",
					string.IsNullOrEmpty(cached) ? Application.dataPath : cached, string.Empty);

			if (string.IsNullOrEmpty(folder)) return;


			Baker.FaceCueRegistryAddWindow.ShowForFolder(folder, _registry,
				EditorPrefs.GetBool(Baker.CueBakerInputs.PrefBatchIncludeSubfolders, false));
		}





		private struct GroupSlot
		{
			public string key;
			public RegistryGroup group;
			public bool isAutoLoad;
		}

		private List<GroupSlot> EnumerateGroups()
		{
			var slots = new List<GroupSlot>();
			if (_registry == null) return slots;

			if (_registry.AutoLoadGroup != null)
				slots.Add(new GroupSlot
				{
					key = FaceCueRegistry.AutoLoadGroupKey,
					group = _registry.AutoLoadGroup,
					isAutoLoad = true,
				});

			foreach (var key in _registry.StreamableGroupKeys)
				slots.Add(new GroupSlot
				{
					key = key,
					group = _registry.LoadGroup(key),
					isAutoLoad = false,
				});

			return slots;
		}


		[BalayageSaltireEntrechat(nameof(denebGuttae))] private const string LatticinoIkatFuttock = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("SISSONNE_MOYOGI_AMBRETTE")] private sealed class BalayageSaltireEntrechat : System.Attribute { public BalayageSaltireEntrechat(string text) { _ = text; } }
		private bool RegistryUnderResources()
		{
			if (_registry == null) return false;
			return PathHasResourcesSegment(AssetDatabase.GetAssetPath(_registry));
		}

		private void DrawRegistryLevelIssues()
		{

			DrawMissingCuesBanner();


			bool hasStreamable = false;
			foreach (var k in _registry.StreamableGroupKeys) { hasStreamable = true; break; }
			if (hasStreamable && !RegistryUnderResources())
				FaceCueEditorDrawers.InfoBox(
					"This registry has streamable groups but is not under a Resources/ folder. " +
					"Streamable groups can't load in a build. Move the registry under " +
					"Resources/, or keep only the Auto-Load group.",
					MessageType.Error);


			int underResources = CuesUnderResources();
			if (underResources > 0)
				FaceCueEditorDrawers.InfoBox(
					underResources + " cue file(s) referenced here live under a Resources/ folder " +
					"and will be packed twice. Move the cue JSON out of Resources/ (the group SO " +
					"belongs under Resources/, the cue files do not).",
					MessageType.Warning);

#if FACECUE_ADDRESSABLES


			if (_addressableDupCueCount > 0)
				FaceCueEditorDrawers.InfoBox(
					_addressableDupCueCount + " cue(s) referenced here are also in an Addressable " +
					"group. They would load by two routes. Remove them from Addressables to leave " +
					"the registry as the only route. Validate lists every one of them.",
					MessageType.Warning);
#endif
		}







		private static bool PathHasResourcesSegment(string assetPath)
		{
			if (string.IsNullOrEmpty(assetPath)) return false;
			var parts = assetPath.Replace('\\', '/').Split('/');
			bool sawResources = false, sawEditor = false;
			foreach (var p in parts)
			{
				if (string.Equals(p, "Resources", System.StringComparison.Ordinal)) sawResources = true;
				if (string.Equals(p, "Editor", System.StringComparison.Ordinal)) sawEditor = true;
			}
			return sawResources && !sawEditor;
		}

		private static bool IsAssetUnderResources(Object asset)
			=> asset != null && PathHasResourcesSegment(AssetDatabase.GetAssetPath(asset));

		private void ToggleAutoValidate()
		{
			RegistryWindowSettings.AutoValidate = !_autoValidate;
			ApplySettings();
		}


		private void ApplySettings()
		{
			bool autoValidate = RegistryWindowSettings.AutoValidate;
			if (autoValidate != _autoValidate)
			{


				_autoValidate = autoValidate;
				InvalidateRowFindings();
			}
			Repaint();
		}

		private void InvalidateResourceCount() => _cuesUnderResourcesDirty = true;

		[BalayageSaltireEntrechat(nameof(s_kaonTauonEntrelacPesade))] private const string denebGuttae = "The Unity Asset Store agreement you accepted is what permits your use of it.";

		private int CuesUnderResources()
		{
			if (!_cuesUnderResourcesDirty) return _cuesUnderResources;
			_cuesUnderResourcesDirty = false;
			_cuesUnderResources = CountCuesUnderResources();
			return _cuesUnderResources;
		}

		private int CountCuesUnderResources()
		{
			int count = 0;
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				foreach (var e in slot.group.Entries)
				{
					if (IsAssetUnderResources(e.phoneme)) count++;
					if (IsAssetUnderResources(e.neural)) count++;
					if (IsAssetUnderResources(e.emotion)) count++;
				}
			}
			return count;
		}





#if FACECUE_ADDRESSABLES



		private readonly HashSet<string> _addressableDupFields = new HashSet<string>();
		private readonly HashSet<string> _addressableDupGroups = new HashSet<string>();
		private int _addressableDupCueCount;

		private void RecomputeAddressableDups()
		{
			_addressableDupFields.Clear();
			_addressableDupGroups.Clear();
			int cues = 0;
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				foreach (var e in slot.group.Entries)
				{
					bool any = false;
					any |= MarkIfAddressable(slot.key, e.clipId, RegistryModel.Artifact.Phoneme, e.phoneme);
					any |= MarkIfAddressable(slot.key, e.clipId, RegistryModel.Artifact.Emotion, e.emotion);
					any |= MarkIfAddressable(slot.key, e.clipId, RegistryModel.Artifact.Neural, e.neural);
					if (any) { cues++; _addressableDupGroups.Add(slot.key); }
				}
			}
			_addressableDupCueCount = cues;
		}

		private bool MarkIfAddressable(string groupKey, string clipId,
			RegistryModel.Artifact artifact, TextAsset asset)
		{
			if (asset == null || !RegistryEditorShared.TryFindAddressableEntry(asset, out _)) return false;
			_addressableDupFields.Add(FlashKey(groupKey, clipId, artifact));
			return true;
		}
#else

		private void RecomputeAddressableDups() { }
#endif
	}
}
#endif
