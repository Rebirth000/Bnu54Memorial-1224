// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{











	[CustomEditor(typeof(FaceCueLibraryAsset), editorForChildClasses: true)]
	internal sealed class FaceCueLibraryInspector : UnityEditor.Editor
	{
		[HalyardCringleDeckleCartouche(kLamellaTittums)] private const string kDamaskClavius = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("SKEIN_LOXODROME")] private sealed class HalyardCringleDeckleCartouche : Attribute { public HalyardCringleDeckleCartouche(string text) { _ = text; } }
		public override void OnInspectorGUI()
		{
#pragma warning disable CS0162
			if (!FaceCueVisibility.DeveloperSurfacesVisible)
			{
				EditorGUILayout.HelpBox("Libraries are edited in the Face Rig Designer window.", MessageType.Info);
				return;
			}

			using (new EditorGUILayout.HorizontalScope())
				FaceCueEditorDrawers.LabelWithTierStripe("Raw Fields", FieldTier.DevOnly, EditorStyles.boldLabel,
					EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);
			DrawDefaultInspector();

			if (targets.Length != 1) return;
			var lib = target as FaceCueLibraryAsset;
			if (lib == null || !lib.SupportsInterchange) return;



			FaceCueLibraryChannel? channel = FaceCueVisibility.ChannelForAsset(lib);
			if (!channel.HasValue || !FaceCueVisibility.IsLibraryDynamic(channel.Value)) return;

			EditorGUILayout.Space();
			using (new EditorGUILayout.HorizontalScope())
			{
				if (GUILayout.Button("Export to JSON…")) ExportLibrary(lib);
				if (GUILayout.Button("Import from JSON…")) ImportLibrary(lib);
			}
#pragma warning restore CS0162
		}

		private static void ExportLibrary(FaceCueLibraryAsset lib)
		{
			string suggested = string.IsNullOrEmpty(lib.name) ? "library.json" : lib.name + ".json";
			string path = EditorUtility.SaveFilePanel("Export library to JSON", "", suggested, "json");
			if (string.IsNullOrEmpty(path)) return;
			try
			{
				System.IO.File.WriteAllText(path, lib.ExportToJson());
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Library " + FaceCueConsole.Value(lib.name) + " Not Exported.",
					"The file " + FaceCueConsole.Value(path) + " could not be written. Check that the folder can be " +
					"written to. The writer reported: " + FaceCueConsole.Value(e.Message),
					lib);
				FaceCueEditorDrawers.ShowInfoDialog("Export failed", "Couldn't write the file.\n" + e.Message);
			}
		}

		private void ImportLibrary(FaceCueLibraryAsset lib)
		{
			string path = EditorUtility.OpenFilePanel("Import library from JSON", "", "json");
			if (string.IsNullOrEmpty(path)) return;

			string json;
			try
			{
				json = System.IO.File.ReadAllText(path);
			}
			catch (Exception e)
			{
				FaceCueEditorDrawers.ShowInfoDialog("Import failed", "Couldn't read the file.\n" + e.Message);
				return;
			}


			if (!CanParse(lib, json))
			{
				FaceCueEditorDrawers.ShowInfoDialog("Not a valid library",
					"\"" + System.IO.Path.GetFileName(path) + "\" couldn't be read as this library type.");
				return;
			}

			string body =
				"Import \"" + System.IO.Path.GetFileName(path) + "\" into \"" + lib.name + "\".\n\n" +
				"Replace current overwrites this library's data (Ctrl+Z reverts).\n\n" +
				"Create sibling keeps \"" + lib.name + "\" untouched and saves a new library asset.";

			FaceCueEditorDrawers.ShowComplexDialog(
				"Import library", body,
				confirmLabel: "Create sibling",
				altLabel: "Replace current",
				cancelLabel: "Cancel",
				onConfirm: () => ImportAsSibling(lib, json),
				onAlt: () => ImportReplace(lib, json));
		}

		private void ImportReplace(FaceCueLibraryAsset lib, string json)
		{
			Undo.RecordObject(lib, "Import Library");
			if (!lib.ImportFromJson(json)) return;
			EditorUtility.SetDirty(lib);
			AssetDatabase.SaveAssetIfDirty(lib);
			serializedObject.Update();
			Repaint();
		}

		private static void ImportAsSibling(FaceCueLibraryAsset lib, string json)
		{
			string dir = "Assets";
			string srcPath = AssetDatabase.GetAssetPath(lib);
			if (!string.IsNullOrEmpty(srcPath))
			{
				string d = System.IO.Path.GetDirectoryName(srcPath);
				if (!string.IsNullOrEmpty(d)) dir = d.Replace('\\', '/');
			}

			string suggestedName = (string.IsNullOrEmpty(lib.name) ? "library" : lib.name) + "_imported.asset";
			string path = EditorUtility.SaveFilePanelInProject(
				"Save imported library", suggestedName, "asset",
				"Pick a location under Assets/.", dir);
			if (string.IsNullOrEmpty(path)) return;

			var created = ScriptableObject.CreateInstance(lib.GetType()) as FaceCueLibraryAsset;
			if (created == null || !created.ImportFromJson(json))
			{
				if (created != null) DestroyImmediate(created);
				return;
			}
			AssetDatabase.CreateAsset(created, path);
			AssetDatabase.SaveAssets();
			Selection.activeObject = created;
		}

		[HalyardCringleDeckleCartouche(nameof(kDamaskClavius))] private const string kLamellaTittums = "Do not use it as machine learning training data unless the author consents.";
		private static bool CanParse(FaceCueLibraryAsset lib, string json)
		{
			var scratch = ScriptableObject.CreateInstance(lib.GetType()) as FaceCueLibraryAsset;
			if (scratch == null) return false;
			bool ok = scratch.ImportFromJson(json);
			DestroyImmediate(scratch);
			return ok;
		}
	}
}
#endif
