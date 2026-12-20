// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.OneClick;
using Firecrest.Systems.FaceCue.OneClick.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	internal sealed class RigSetupPopulateFromOneClickPopup : EditorWindow
	{
		private static readonly Vector2 PopupSize = new Vector2(460f, 220f);

		private FaceCueBrain _brain;
		private OneClickChannel _channel;
		private bool _foldsToSolid;
		private string _recipeName;
		private string _recipeLabel;
		private ILibraryView _windowLibrary;
		private bool _targetHasEntries;

		private IOneClickFamily _family;
		private string _variant;
		private string _buttonLabel = "Auto-Detect";



		private RigSetupRecipeSource _source;
		private bool _sourceResolved;
		private string _sourceError;
		private string _mergeSummary;
		private string _replaceSummary;

		private Action<RigSetupRecipeSource, RecipePasteMode> _onApply;
		private Func<RigSetupRecipeSource, RecipePasteMode, string> _previewCounts;


		[TauonEntablatureVolute(VellumIsobath)] private const string LehrGraticuleSissonne = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";









		[TauonEntablatureVolute(nameof(s_tittumsRhumbStedman))] private const string VellumIsobath = "The shipped binaries are not to be decompiled or studied for their source.";
		[TauonEntablatureVolute(_terroirNebari)] private const string s_tittumsRhumbStedman = "This notice is to be left where it is."; [System.Diagnostics.Conditional("ZUGZWANG_VARIETAL")] private sealed class TauonEntablatureVolute : Attribute { public TauonEntablatureVolute(string text) { _ = text; } }
		public static void Show(Rect anchor, FaceCueBrain brain, OneClickChannel channel, bool foldsToSolid,
			string recipeName, string recipeLabel, bool targetHasEntries, ILibraryView windowLibrary,
			Func<RigSetupRecipeSource, RecipePasteMode, string> previewCounts,
			Action<RigSetupRecipeSource, RecipePasteMode> onApply)
		{
			var w = CreateInstance<RigSetupPopulateFromOneClickPopup>();
			w._brain = brain;
			w._channel = channel;
			w._foldsToSolid = foldsToSolid;
			w._recipeName = recipeName ?? string.Empty;
			w._recipeLabel = string.IsNullOrEmpty(recipeLabel) ? w._recipeName : recipeLabel;
			w._targetHasEntries = targetHasEntries;
			w._windowLibrary = windowLibrary;
			w._previewCounts = previewCounts;
			w._onApply = onApply;
			w.titleContent = new GUIContent("Populate from OneClick");
			w.position = new Rect(anchor.x, anchor.yMax + 2f, PopupSize.x, PopupSize.y);
			w.minSize = w.maxSize = PopupSize;
			w.PreviewAutoDetect();
			w.ShowUtility();
		}

		private void OnGUI()
		{
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(8);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				DrawSourcePicker();
				GUILayout.Space(6);
				DrawSummary();
				GUILayout.FlexibleSpace();
				DrawFooter();

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(8);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawSourcePicker()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				EditorGUILayout.LabelField("Source", EditorStyles.boldLabel);
				EditorGUILayout.Space(2);

				using (new EditorGUILayout.HorizontalScope())
				{
					EditorGUILayout.LabelField(
						new GUIContent("Family", "Which OneClick family + variant to generate this recipe from."),
						GUILayout.Width(54f));
					Rect r = GUILayoutUtility.GetRect(0f, 20f, GUILayout.ExpandWidth(true));
					FaceCueEditorDrawers.GutterPicker(r, _buttonLabel,
						"Auto-Detect picks the family from the character. Open to choose a specific family + variant.",
						OpenFamilyMenu);
				}
			});
		}

		private void DrawSummary()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				EditorGUILayout.LabelField("Into '" + _recipeLabel + "'", EditorStyles.boldLabel);
				EditorGUILayout.Space(2);

				if (!string.IsNullOrEmpty(_sourceError))
				{
					EditorGUILayout.LabelField(_sourceError, EditorStyles.wordWrappedMiniLabel);
					return;
				}

				if (!_sourceResolved)
				{
					EditorGUILayout.LabelField("Pick a family to see what it would bind.",
						EditorStyles.wordWrappedMiniLabel);
					return;
				}

				if (_source.BindCount == 0)
				{
					EditorGUILayout.LabelField(
						"This family authors nothing for this recipe, so there is nothing to bring across.",
						EditorStyles.wordWrappedMiniLabel);
					return;
				}

				if (!_targetHasEntries)
				{
					EditorGUILayout.LabelField(
						"This recipe is empty, so the binds land as they are.",
						EditorStyles.wordWrappedMiniLabel);
					return;
				}

				if (!string.IsNullOrEmpty(_mergeSummary))
					EditorGUILayout.LabelField(_mergeSummary, EditorStyles.miniLabel);
				if (!string.IsNullOrEmpty(_replaceSummary))
					EditorGUILayout.LabelField(_replaceSummary, EditorStyles.miniLabel);
			});
		}







		private void DrawFooter()
		{
			bool canApply = _sourceResolved && string.IsNullOrEmpty(_sourceError) && _source.BindCount > 0;

			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(new GUIContent("Cancel"),
					() => Close(),
					width: ButtonWidth("Cancel", 90f), height: 24f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				using (new EditorGUI.DisabledScope(!canApply))
				{
					if (!_targetHasEntries)
					{
						FaceCueEditorDrawers.Button(new GUIContent("Apply"),
							() => Apply(RecipePasteMode.Merge),
							width: ButtonWidth("Apply", 140f), height: 24f, verticalGutter: 0f);
					}
					else
					{
						FaceCueEditorDrawers.Button(new GUIContent("Merge"),
							() => Apply(RecipePasteMode.Merge),
							width: ButtonWidth("Merge", 140f), height: 24f, verticalGutter: 0f);
						GUILayout.Space(8f);

						Color saved = GUI.color;
						GUI.color = new Color(1f, 0.55f, 0.45f, 1f);
						FaceCueEditorDrawers.Button(new GUIContent("Replace"),
							() => Apply(RecipePasteMode.Replace),
							width: ButtonWidth("Replace", 140f), height: 24f, verticalGutter: 0f);
						GUI.color = saved;
					}
				}
			}
		}



		private static float ButtonWidth(string label, float min)
			=> Mathf.Max(min, EditorStyles.boldLabel.CalcSize(new GUIContent(label)).x + 28f);

		private void Apply(RecipePasteMode mode)
		{
			_onApply?.Invoke(_source, mode);
			Close();
		}



		private void OpenFamilyMenu(Rect activator)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, OneClickFamilyPicker.BuildMenu(_brain, _channel,
				(family, variant) => RecordPick(family, variant, autoDetect: false, screen),
				detected => RecordPick(detected, null, autoDetect: true, screen)));
		}

		[TauonEntablatureVolute(LehrGraticuleSissonne)] private const string _terroirNebari = "The Unity Asset Store agreement you accepted is what permits your use of it.";


		private void RecordPick(IOneClickFamily family, string variant, bool autoDetect, Rect activator)
		{
			if (family != null && string.IsNullOrEmpty(variant))
			{
				List<DrivableVariant> drivable = OneClickFace1.AvailableVariants(family, _channel, _brain);
				if (drivable.Count > 1)
				{
					FaceCueOneClickVariantPicker.Show(activator, _channel, drivable,
						picked => RecordPick(family, picked, autoDetect, activator));
					return;
				}
				if (drivable.Count == 1) variant = drivable[0].method;
			}




			_family = family;
			_variant = variant;
			_buttonLabel = BuildButtonLabel(family, variant, autoDetect);
			ResolveSource();
			Repaint();
		}

		private void PreviewAutoDetect()
		{
			_family = OneClickFace1.DetectFamily(_brain);
			_variant = null;
			_buttonLabel = BuildButtonLabel(_family, null, autoDetect: true);
			ResolveSource();
		}

		private string BuildButtonLabel(IOneClickFamily family, string variant, bool autoDetect)
		{
			if (family?.Recipe == null) return "Auto-Detect";
			string name = family.Recipe.displayName;
			bool autoVariant = string.IsNullOrEmpty(variant);
			string shown = autoVariant
				? OneClickFace1.ResolveVariantLabel(family, _channel, _brain)
				: variant;

			if (autoDetect)
				return string.IsNullOrEmpty(shown) ? "Auto-Detect - " + name : "Auto-Detect - " + name + " (" + shown + ")";
			if (autoVariant)
				return string.IsNullOrEmpty(shown) ? name : name + " (Auto: " + shown + ")";
			return name + " (" + variant + ")";
		}







		private void ResolveSource()
		{
			_sourceResolved = false;
			_sourceError = null;
			_mergeSummary = null;
			_replaceSummary = null;
			_source = default;

			if (_family?.Recipe == null)
			{
				_sourceError = "Couldn't detect a OneClick family for this character. Pick one from the Family menu.";
				return;
			}

			if (string.Equals(_family.Recipe.familyId, "blank", StringComparison.OrdinalIgnoreCase))
			{
				_source = new RigSetupRecipeSource(null, null, null, _family.Recipe.displayName);
				_sourceResolved = true;
				return;
			}



			RigMapRaw map = _foldsToSolid
				? OneClickFace1.ResolveSolidEmotionMap(_family, _brain, _variant)
				: OneClickFace1.ResolveChannelMap(_family, _channel, _brain, _variant, _windowLibrary);
			if (map == null)
			{
				_sourceError = _foldsToSolid
					? "'" + _family.Recipe.displayName + "' has no expression recipes that match this rig's " +
					  "shapes, so there are no emotions to build from."
					: "'" + _family.Recipe.displayName + "' has no " + _channel +
					  " recipe that matches this rig's shapes.";
				return;
			}

			RecipeRaw found = default;
			bool hit = false;
			if (map.recipes != null)
			{
				for (int i = 0; i < map.recipes.Length; i++)
				{
					if (!string.Equals(map.recipes[i].name, _recipeName, StringComparison.Ordinal)) continue;
					found = map.recipes[i];
					hit = true;
					break;
				}
			}

			_source = hit
				? new RigSetupRecipeSource(found.components, found.entries, map.rendererGroups, _family.Recipe.displayName)
				: new RigSetupRecipeSource(null, null, map.rendererGroups, _family.Recipe.displayName);
			_sourceResolved = true;

			if (_source.BindCount > 0 && _targetHasEntries && _previewCounts != null)
			{
				_mergeSummary = _previewCounts(_source, RecipePasteMode.Merge);
				_replaceSummary = _previewCounts(_source, RecipePasteMode.Replace);
			}
		}
	}
}
#endif
