// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for PreloadAddressableCuesOnLoad. Lists the project's Addressables
// labels in one dropdown, ticked for each label that will load, so picking them never
// means typing a name.

#if UNITY_EDITOR && FACECUE_ADDRESSABLES
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Examples.Editor
{
	/// <summary>
	/// Custom editor for <see cref="PreloadAddressableCuesOnLoad"/>. Offers the project's Addressables labels as a
	/// multi-select dropdown and flags a picked label the project no longer has.
	/// </summary>
	[CustomEditor(typeof(PreloadAddressableCuesOnLoad))]
	public class PreloadAddressableCuesOnLoadEditor : UnityEditor.Editor
	{
		private SerializedProperty _labels;

		// the project's labels, read again only when the Addressables settings change
		private readonly List<string> _options = new List<string>();
		private bool _optionsStale = true;

		private void OnEnable()
		{
			_labels = serializedObject.FindProperty("_labels");
			AddressableAssetSettings.OnModificationGlobal += OnSettingsChanged;
		}

		private void OnDisable()
		{
			AddressableAssetSettings.OnModificationGlobal -= OnSettingsChanged;
		}

		private void OnSettingsChanged(AddressableAssetSettings settings, AddressableAssetSettings.ModificationEvent change, object data)
		{
			_optionsStale = true;
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Preload Addressable Cues On Load",
					"Example of loading the cue files of Addressables lines before they play");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					DrawLabels();
					DrawState();
				});
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}

			serializedObject.ApplyModifiedProperties();
		}

		private void DrawLabels()
		{
			FaceCueInspector.Title("Labels", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					RefreshOptions();
					FaceCueInspector.MultiSelectDropdownField("Labels To Load", _options, PickedOptions, SetPicked,
						FaceCueInspectorTier.Basic, _labels.tooltip);

					// a label renamed or removed in the Addressables Groups window
					var missing = new List<string>();
					for (int i = 0; i < _labels.arraySize; i++)
					{
						string picked = _labels.GetArrayElementAtIndex(i).stringValue;
						if (!_options.Contains(picked)) missing.Add(picked);
					}
					if (missing.Count > 0)
						FaceCueInspector.InfoBox(
							"These picked labels are no longer in the project, so nothing loads for them: " +
							string.Join(", ", missing) + ". The next change in Labels To Load clears them.",
							MessageType.Warning);
				}));
		}

		private void DrawState()
		{
			if (!Application.isPlaying) return;
			FaceCueInspector.Title("Loading", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					var loader = (PreloadAddressableCuesOnLoad)target;
					FaceCueInspector.ReadOnlyTextRow("State", loader.IsDone ? "Loaded" : "Loading",
						FaceCueInspectorTier.Basic);
				}));
		}

		private void RefreshOptions()
		{
			if (!_optionsStale) return;
			_optionsStale = false;
			_options.Clear();
			var settings = AddressableAssetSettingsDefaultObject.Settings;
			if (settings != null) _options.AddRange(settings.GetLabels());
		}

		private IEnumerable<string> PickedOptions()
		{
			for (int i = 0; i < _labels.arraySize; i++)
			{
				string picked = _labels.GetArrayElementAtIndex(i).stringValue;
				if (_options.Contains(picked)) yield return picked;
			}
		}

		// called from the open dropdown, outside this inspector's own drawing, so it updates and applies itself
		private void SetPicked(IReadOnlyList<string> selection)
		{
			var picked = new HashSet<string>(selection);
			serializedObject.Update();
			_labels.ClearArray();
			for (int i = 0; i < _options.Count; i++)
			{
				if (!picked.Contains(_options[i])) continue;
				int at = _labels.arraySize;
				_labels.arraySize = at + 1;
				_labels.GetArrayElementAtIndex(at).stringValue = _options[i];
			}
			serializedObject.ApplyModifiedProperties();
			Repaint();
		}
	}
}
#endif
