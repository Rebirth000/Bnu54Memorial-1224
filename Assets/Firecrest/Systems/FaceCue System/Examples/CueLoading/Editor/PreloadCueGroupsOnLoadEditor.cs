// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for PreloadCueGroupsOnLoad. Lists every streamable group of the
// chosen registries in one dropdown, ticked for each group that will load, so picking
// them never means typing a name.

#if UNITY_EDITOR
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Examples.Editor
{
	/// <summary>
	/// Custom editor for <see cref="PreloadCueGroupsOnLoad"/>. Offers the streamable groups of the chosen
	/// registries as a multi-select dropdown and flags a picked group its registry no longer holds.
	/// </summary>
	[CustomEditor(typeof(PreloadCueGroupsOnLoad))]
	public class PreloadCueGroupsOnLoadEditor : UnityEditor.Editor
	{
		private const string FoldKeyPrefix = "FaceCueEditor.PreloadCueGroupsOnLoad.";

		private SerializedProperty _registries;
		private SerializedProperty _groups;
		private SerializedProperty _loadInBackground;
		private FaceCueInspectorList _registriesList;

		// every group the listed registries offer, as the dropdown shows it, with the registry and name behind each
		private readonly List<string> _options = new List<string>();
		private readonly List<PreloadCueGroupsOnLoad.GroupToLoad> _available = new List<PreloadCueGroupsOnLoad.GroupToLoad>();

		private void OnEnable()
		{
			_registries       = serializedObject.FindProperty("_registries");
			_groups           = serializedObject.FindProperty("_groups");
			_loadInBackground = serializedObject.FindProperty("_loadInBackground");
			_registriesList   = new FaceCueInspectorList(serializedObject, _registries, title: null,
				FaceCueInspectorTier.Basic, allowAddRemove: true);
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Preload Cue Groups On Load",
					"Example of loading whole streamable groups before their lines play");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					DrawGroups();
					DrawLoading();
				});
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}

			serializedObject.ApplyModifiedProperties();
		}

		private void DrawGroups()
		{
			FaceCueInspector.Title("Groups", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					bool registriesExpanded = GetFold("Registries", true);
					_registriesList.DoLayoutList("Registries", ref registriesExpanded, nestedBox: true);
					SetFold("Registries", registriesExpanded);

					CollectAvailableGroups();
					FaceCueInspector.MultiSelectDropdownField("Groups To Load", _options, PickedOptions, SetPicked,
						FaceCueInspectorTier.Basic,
						_groups.tooltip + " With more than one registry, each group follows its registry's name.");

					// a group renamed or removed in the Cue Registry window, or a registry taken out of the list above
					var missing = new List<string>();
					for (int i = 0; i < _groups.arraySize; i++)
					{
						var picked = Read(_groups.GetArrayElementAtIndex(i));
						if (IndexOf(picked) < 0)
							missing.Add((picked.Registry != null ? picked.Registry.name : "No registry") + " › " + picked.Group);
					}
					if (missing.Count > 0)
						FaceCueInspector.InfoBox(
							"These picked groups are no longer in the registries above, so they will not load: " +
							string.Join(", ", missing) + ". The next change in Groups To Load clears them.",
							MessageType.Warning);
				}));
		}

		private void DrawLoading()
		{
			FaceCueInspector.Title("Loading", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_loadInBackground, "Load In Background", FaceCueInspectorTier.Basic);
					if (Application.isPlaying)
					{
						var loader = (PreloadCueGroupsOnLoad)target;
						FaceCueInspector.ReadOnlyTextRow("State", loader.IsDone ? "Loaded" : "Loading",
							FaceCueInspectorTier.Basic);
					}
				}));
		}

		// with one registry the groups show by name alone, with several each follows its registry's name
		private void CollectAvailableGroups()
		{
			_options.Clear();
			_available.Clear();

			var registries = new List<FaceCueRegistry>();
			for (int r = 0; r < _registries.arraySize; r++)
				if (_registries.GetArrayElementAtIndex(r).objectReferenceValue is FaceCueRegistry registry &&
				    !registries.Contains(registry))
					registries.Add(registry);

			foreach (var registry in registries)
				foreach (string group in registry.StreamableGroupNames)
				{
					_options.Add(registries.Count > 1 ? registry.name + " › " + group : group);
					_available.Add(new PreloadCueGroupsOnLoad.GroupToLoad { Registry = registry, Group = group });
				}
		}

		private IEnumerable<string> PickedOptions()
		{
			for (int i = 0; i < _groups.arraySize; i++)
			{
				int index = IndexOf(Read(_groups.GetArrayElementAtIndex(i)));
				if (index >= 0) yield return _options[index];
			}
		}

		// called from the open dropdown, outside this inspector's own drawing, so it updates and applies itself
		private void SetPicked(IReadOnlyList<string> selection)
		{
			var picked = new HashSet<string>(selection);
			serializedObject.Update();
			_groups.ClearArray();
			for (int i = 0; i < _options.Count; i++)
			{
				if (!picked.Contains(_options[i])) continue;
				int at = _groups.arraySize;
				_groups.arraySize = at + 1;
				var entry = _groups.GetArrayElementAtIndex(at);
				entry.FindPropertyRelative("Registry").objectReferenceValue = _available[i].Registry;
				entry.FindPropertyRelative("Group").stringValue = _available[i].Group;
			}
			serializedObject.ApplyModifiedProperties();
			Repaint();
		}

		private static PreloadCueGroupsOnLoad.GroupToLoad Read(SerializedProperty entry)
			=> new PreloadCueGroupsOnLoad.GroupToLoad
			{
				Registry = entry.FindPropertyRelative("Registry").objectReferenceValue as FaceCueRegistry,
				Group    = entry.FindPropertyRelative("Group").stringValue,
			};

		private int IndexOf(PreloadCueGroupsOnLoad.GroupToLoad group)
		{
			for (int i = 0; i < _available.Count; i++)
				if (_available[i].Registry == group.Registry && _available[i].Group == group.Group)
					return i;
			return -1;
		}

		private bool GetFold(string sectionKey, bool defaultValue)
			=> FaceCueInspector.GetFold(FaceCueInspector.FoldKey(FoldKeyPrefix, target, ".", sectionKey), defaultValue);

		private void SetFold(string sectionKey, bool expanded)
			=> FaceCueInspector.SetFold(FaceCueInspector.FoldKey(FoldKeyPrefix, target, ".", sectionKey), expanded);
	}
}
#endif
