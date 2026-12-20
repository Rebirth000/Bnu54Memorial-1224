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







	internal sealed class RigSetupNewMapPopup : EditorWindow
	{

		public enum TemplateKind
		{
			Blank,
			DuplicateOfCurrent,
			ImportedJson,
			FromOneClick,
		}





		public readonly struct Result
		{
			public readonly TemplateKind Template;
			public readonly RigMapAsset Asset;
			public readonly string Path;

			public Result(TemplateKind template, RigMapAsset asset, string path)
			{
				Template = template;
				Asset = asset;
				Path = path;
			}
		}

		private static readonly Vector2 PopupSize = new Vector2(440f, 284f);

		private TemplateKind _template = TemplateKind.Blank;
		private string _filename = "untitled_visemes.asset";
		private string _folder = "Assets";
		private Func<RigMapRaw> _cloneSourceData;
		private Func<RigMapRaw> _importedData;
		private string _importedLabel = "From imported JSON";
		private string _importedTooltip = "Build the map from the JSON file you just picked.";
		private bool _allowDuplicate;
		private Action<Result> _onConfirm;
		private Type _assetType = typeof(RigMapAsset);



		private FaceCueBrain _oneClickBrain;
		private OneClickChannel _oneClickChannel;
		private bool _oneClickAvailable;

		private bool _oneClickFoldsToSolid;
		private IOneClickFamily _oneClickFamily;
		private string _oneClickVariant;
		private string _oneClickButtonLabel = "Auto-Detect";

		[TaffrailVolva(nameof(s_glissadeStipe))] private const string s_betelgeuseMoyogiChignon = "Do not reverse engineer the compiled assemblies that come with this.";




		[TaffrailVolva(nameof(ZwischenzugTittums))] private const string s_glissadeStipe = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("BEWIT_BINNACLE")] private sealed class TaffrailVolva : Attribute { public TaffrailVolva(string text) { _ = text; } }



		[TaffrailVolva(escapementBordure)] private const string ZwischenzugTittums = "Using this to train machine learning is not permitted unless the author agrees.";





		[TaffrailVolva(nameof(s_betelgeuseMoyogiChignon))] private const string escapementBordure = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		public static void Show(Rect anchor, Type assetType,
			string defaultFilename, string defaultFolder,
			bool allowDuplicate, Func<RigMapRaw> cloneSourceData,
			Action<Result> onConfirm, Func<RigMapRaw> importedData = null,
			string mapTypeLabel = null, string importedLabel = null, string importedTooltip = null,
			FaceCueBrain oneClickBrain = null)
		{
			var w = CreateInstance<RigSetupNewMapPopup>();
			w._assetType = assetType ?? typeof(RigMapAsset);
			w._filename = string.IsNullOrEmpty(defaultFilename) ? "untitled_visemes.asset" : defaultFilename;
			w._folder = string.IsNullOrEmpty(defaultFolder) ? "Assets" : defaultFolder;
			w._allowDuplicate = allowDuplicate;
			w._cloneSourceData = cloneSourceData;
			w._importedData = importedData;
			if (!string.IsNullOrEmpty(importedLabel)) w._importedLabel = importedLabel;
			if (!string.IsNullOrEmpty(importedTooltip)) w._importedTooltip = importedTooltip;
			w._onConfirm = onConfirm;
			w.SetupOneClick(oneClickBrain);

			w._template = importedData != null ? TemplateKind.ImportedJson : TemplateKind.Blank;
			string typeLabel = string.IsNullOrEmpty(mapTypeLabel)
				? "Rig Map"
				: System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(mapTypeLabel);
			w.titleContent = new GUIContent("New " + typeLabel);
			w.position = new Rect(anchor.x, anchor.yMax + 2f, PopupSize.x, PopupSize.y);
			w.minSize = w.maxSize = PopupSize;
			w.ShowUtility();
		}



		private void SetupOneClick(FaceCueBrain brain)
		{
			_oneClickBrain = brain;
			_oneClickAvailable = brain != null
				&& brain.CharacterRoot != null
				&& OneClickFace1.TryGenerateChannelForAssetType(_assetType, out _oneClickChannel, out _oneClickFoldsToSolid);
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

				DrawTemplatePicker();
				GUILayout.Space(6);
				DrawFileForm();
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

		private void DrawTemplatePicker()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				EditorGUILayout.LabelField("Template", EditorStyles.boldLabel);
				EditorGUILayout.Space(2);

				bool importMode = _importedData != null;

				if (importMode)
				{
					DrawTemplateRow(TemplateKind.ImportedJson, _importedLabel, _importedTooltip, enabled: true);
				}

				DrawTemplateRow(TemplateKind.Blank, "Blank",
					"No visemes and no renderer groups. Fastest fresh start.", enabled: true);



				if (!importMode)
				{
					DrawTemplateRow(TemplateKind.DuplicateOfCurrent, "Duplicate of current source",
						_allowDuplicate
							? "Clone the rig map the window is currently authoring against."
							: "No source is currently loaded, nothing to duplicate.",
						enabled: _allowDuplicate);
				}




				if (!importMode && _oneClickAvailable)
				{
					DrawTemplateRow(TemplateKind.FromOneClick, "From OneClick",
						"Generate this channel's map from a OneClick family, auto-detected from the character, or pick one.",
						enabled: true);

					if (_template == TemplateKind.FromOneClick)
					{
						using (new EditorGUILayout.HorizontalScope())
						{
							GUILayout.Space(20f);
							EditorGUILayout.LabelField(
								new GUIContent("Family", "Which OneClick family + variant to generate from."),
								GUILayout.Width(54f));
							Rect r = GUILayoutUtility.GetRect(0f, 20f, GUILayout.ExpandWidth(true));
							FaceCueEditorDrawers.GutterPicker(r, _oneClickButtonLabel,
								"Auto-Detect picks the family from the character. Open to choose a specific family + variant.",
								OpenOneClickFamilyMenu);
						}
					}
				}
			});
		}


		private void OpenOneClickFamilyMenu(Rect activator)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, OneClickFamilyPicker.BuildMenu(_oneClickBrain, _oneClickChannel,
				(family, variant) => RecordOneClickPick(family, variant, autoDetect: false, screen),
				detected => RecordOneClickPick(detected, null, autoDetect: true, screen)));
		}






		private void RecordOneClickPick(IOneClickFamily family, string variant, bool autoDetect, Rect activator)
		{
			if (family != null && string.IsNullOrEmpty(variant))
			{
				List<DrivableVariant> drivable =
					OneClickFace1.AvailableVariants(family, _oneClickChannel, _oneClickBrain);
				if (drivable.Count > 1)
				{
					FaceCueOneClickVariantPicker.Show(activator, _oneClickChannel, drivable,
						picked => RecordOneClickPick(family, picked, autoDetect, activator));
					return;
				}
				if (drivable.Count == 1) variant = drivable[0].method;
			}




			_oneClickFamily = autoDetect ? null : family;
			_oneClickVariant = variant;
			_oneClickButtonLabel = BuildOneClickButtonLabel(family, variant, autoDetect);
			Repaint();
		}





		private string BuildOneClickButtonLabel(IOneClickFamily family, string variant, bool autoDetect)
		{
			if (family == null || family.Recipe == null) return "Auto-Detect";
			string name = family.Recipe.displayName;
			bool autoVariant = string.IsNullOrEmpty(variant);
			string shown = autoVariant
				? OneClickFace1.ResolveVariantLabel(family, _oneClickChannel, _oneClickBrain)
				: variant;

			if (autoDetect)
				return string.IsNullOrEmpty(shown) ? "Auto-Detect - " + name : "Auto-Detect - " + name + " (" + shown + ")";
			if (autoVariant)
				return string.IsNullOrEmpty(shown) ? name : name + " (Auto: " + shown + ")";
			return name + " (" + variant + ")";
		}




		private void PreviewAutoDetect()
		{
			_oneClickFamily = null;
			_oneClickVariant = null;
			_oneClickButtonLabel = BuildOneClickButtonLabel(OneClickFace1.DetectFamily(_oneClickBrain), null, autoDetect: true);
		}

		private void DrawTemplateRow(TemplateKind kind, string label, string tooltip, bool enabled)
		{
			using (new EditorGUI.DisabledScope(!enabled))
			{
				bool isSelected = _template == kind;
				bool next = GUILayout.Toggle(isSelected,
					new GUIContent(label, tooltip),
					EditorStyles.radioButton);
				if (next && !isSelected)
				{
					_template = kind;
					if (kind == TemplateKind.FromOneClick) PreviewAutoDetect();
				}
			}
		}

		private void DrawFileForm()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				EditorGUILayout.LabelField("Destination", EditorStyles.boldLabel);
				EditorGUILayout.Space(2);

				_filename = EditorGUILayout.TextField(
					new GUIContent("Filename", "Name for the new asset (auto-numbered if it collides)."),
					_filename);

				using (new EditorGUILayout.HorizontalScope())
				{
					_folder = EditorGUILayout.TextField(
						new GUIContent("Folder", "Project-relative folder. Browse to pick visually."),
						_folder);
					if (GUILayout.Button("Browse…", GUILayout.Width(70f)))
					{
						string picked = EditorUtility.OpenFolderPanel("Pick destination folder", _folder, "");
						if (!string.IsNullOrEmpty(picked))
						{
							string projectRel = ToProjectRelative(picked);
							if (!string.IsNullOrEmpty(projectRel)) _folder = projectRel;
						}
					}
				}
			});
		}

		private void DrawFooter()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(new GUIContent("Cancel"),
					() => Close(),
					width: 80f, height: 22f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				FaceCueEditorDrawers.Button(new GUIContent("Create"),
					OnClickCreate,
					width: 80f, height: 22f, verticalGutter: 0f);
			}
		}

		private void OnClickCreate()
		{
			if (string.IsNullOrEmpty(_filename) || string.IsNullOrEmpty(_folder))
			{
				FaceCueEditorDrawers.ShowInfoDialog("Missing fields",
					"Filename and folder are both required.");
				return;
			}

			string normalizedFilename = _filename.EndsWith(".asset", StringComparison.OrdinalIgnoreCase)
				? _filename
				: _filename + ".asset";

			string folder = _folder.Replace('\\', '/');
			if (!folder.StartsWith("Assets", StringComparison.Ordinal))
			{
				FaceCueEditorDrawers.ShowInfoDialog("Folder must be inside the project",
					"Pick a folder under Assets/.");
				return;
			}

			string desired = folder.TrimEnd('/') + "/" + normalizedFilename;
			string finalPath = AssetDatabase.GenerateUniqueAssetPath(desired);

			RigMapRaw data;
			if (_template == TemplateKind.FromOneClick)
			{

				data = ResolveOneClickData();
				if (data == null) return;
			}
			else
			{
				data =
					_template == TemplateKind.DuplicateOfCurrent && _cloneSourceData != null ? _cloneSourceData() :
					_template == TemplateKind.ImportedJson && _importedData != null ? _importedData() :
					null;
				if (data == null) data = new RigMapRaw();
			}

			RigMapAsset asset;
			try
			{
				asset = (RigMapAsset)CreateInstance(_assetType);
				asset.data = data;
				AssetDatabase.CreateAsset(asset, finalPath);
				AssetDatabase.SaveAssets();
				asset.BumpContentVersion();
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"New Rig Map Not Created.",
					"The map could not be saved at " + FaceCueConsole.Value(finalPath) + ", so nothing was created. " +
					"Check that the folder can be written to. The error said: " + FaceCueConsole.Value(e.Message),
					null);
				return;
			}

			_onConfirm?.Invoke(new Result(_template, asset, finalPath));
			Close();
		}



		private RigMapRaw ResolveOneClickData()
		{
			IOneClickFamily family = _oneClickFamily ?? OneClickFace1.DetectFamily(_oneClickBrain);
			if (family?.Recipe == null)
			{
				FaceCueEditorDrawers.ShowInfoDialog("No OneClick family",
					"Couldn't auto-detect a OneClick family for this character. Pick one from the Family menu.");
				return null;
			}

			bool isBlank = string.Equals(family.Recipe.familyId, "blank", StringComparison.OrdinalIgnoreCase);
			RigMapRaw map = isBlank
				? new RigMapRaw()
				: _oneClickFoldsToSolid
					? OneClickFace1.ResolveSolidEmotionMap(family, _oneClickBrain, _oneClickVariant)
					: OneClickFace1.ResolveChannelMap(family, _oneClickChannel, _oneClickBrain, _oneClickVariant);

			if (map == null)
			{
				FaceCueEditorDrawers.ShowInfoDialog("Channel not supported",
					_oneClickFoldsToSolid
						? "'" + family.Recipe.displayName + "' has no expression recipes that match this rig's " +
						  "shapes, so there are no emotions to build a Solid map from."
						: "'" + family.Recipe.displayName + "' has no " + _oneClickChannel +
						  " recipe that matches this rig's shapes.");
				return null;
			}
			return map;
		}

		private static string ToProjectRelative(string absolute)
		{
			string projectRoot = System.IO.Path.GetDirectoryName(Application.dataPath);
			if (string.IsNullOrEmpty(projectRoot)) return null;
			projectRoot = projectRoot.Replace('\\', '/');
			absolute = absolute.Replace('\\', '/');
			if (!absolute.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase)) return null;
			string rel = absolute.Substring(projectRoot.Length).TrimStart('/');
			return rel;
		}
	}
}
#endif
