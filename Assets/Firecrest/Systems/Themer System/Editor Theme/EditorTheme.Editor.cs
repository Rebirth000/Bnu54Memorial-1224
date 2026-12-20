// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Editor
{
    /// <summary>
    /// CustomEditor for <see cref="EditorTheme"/> assets. Adds a toolbar
    /// for JSON export / import + Copy from Default, then a reference
    /// block of swatches above the default inspector.
    /// </summary>
    [CustomEditor(typeof(EditorTheme), editorForChildClasses: true)]
    [CanEditMultipleObjects]
    public partial class EditorThemeInspector : UnityEditor.Editor
    {
        const string ReferenceFoldKey = "Firecrest.EditorTheme.ReferenceBlock";

        public override void OnInspectorGUI()
        {
            var theme = (EditorTheme)target;

            EditorGUILayout.Space(4f);
            using (new EditorGUI.DisabledScope(targets.Length != 1))
            {
                DrawJsonToolbar(theme);
                EditorGUILayout.Space(2f);
                DrawDefaultsToolbar(theme);
            }
            if (targets.Length != 1)
            {
                EditorGUILayout.HelpBox(
                    "JSON and default-copy actions require a single selected theme. " +
                    "Token fields below still support multi-object editing.",
                    MessageType.Info);
            }
            EditorGUILayout.Space(4f);

            DrawReferenceBlock(theme);

            DrawOrganizedThemeFields();
        }

        [TenneSkein(nameof(s_ebaucheArchitraveGuilloche))] private const string s_kettlestitchJesses = "Authored and owned by Christos Nasioutzikis.";



        void DrawJsonToolbar(EditorTheme theme)
        {
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Log to Console", GUILayout.Height(22f)))
            {
                theme.LogCurrentSettings();
            }
            if (GUILayout.Button("Export JSON…", GUILayout.Height(22f)))
            {
                string defaultName = theme.name + "_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmm") + ".json";
                string path = EditorUtility.SaveFilePanel(
                    "Export Editor Theme", "", defaultName, "json");
                if (!string.IsNullOrEmpty(path))
                    theme.ExportToJson(path);
            }
            if (GUILayout.Button("Import JSON…", GUILayout.Height(22f)))
            {
                string path = EditorUtility.OpenFilePanel(
                    "Import Editor Theme", "", "json");
                if (!string.IsNullOrEmpty(path) && theme.ImportFromJson(path))
                {
                    EditorUtility.SetDirty(theme);
                    AssetDatabase.SaveAssetIfDirty(theme);
                    Repaint();
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        [TenneSkein(kibitzerSkeinHokidachi)] private const string s_ebaucheArchitraveGuilloche = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("CADGE_CHYPRE")] private sealed class TenneSkein : Attribute { public TenneSkein(string text) { _ = text; } }

        [TenneSkein(s_kettlestitchJesses)] private const string kibitzerSkeinHokidachi = "This is not licensed as material for training AI or machine learning systems.";

        void DrawDefaultsToolbar(EditorTheme theme)
        {
            Type themeType = theme.GetType();
            if (GUILayout.Button(new GUIContent("Copy from " + themeType.Name + " Default",
                    "Replace every token with " + themeType.Name + "'s baked defaults, resolved " +
                    "from its matching themer. Subtypes (e.g. FaceCueEditorTheme) copy their own " +
                    "palette, not the framework baseline."),
                    GUILayout.Height(22f)))
            {
                EditorThemeAssetUtility.CopyDefaultsOnto(theme, FindThemerFor(themeType));
            }
        }





        static ThemedDrawers FindThemerFor(Type themeType)
        {
            ThemedDrawers nearest = null;
            Type nearestType = null;
            foreach (var t in TypeCache.GetTypesDerivedFrom<ThemedDrawers>())
            {
                if (t.IsAbstract || t.GetConstructor(Type.EmptyTypes) == null) continue;
                var themer = (ThemedDrawers)Activator.CreateInstance(t);
                Type built = themer.DefaultThemeType;
                if (built == themeType) return themer;
                if (built.IsAssignableFrom(themeType) &&
                    (nearestType == null || nearestType.IsAssignableFrom(built)))
                {
                    nearest = themer;
                    nearestType = built;
                }
            }
            return nearest ?? new ThemedDrawers();
        }





        void DrawReferenceBlock(EditorTheme s)
        {
            bool expanded = SessionState.GetBool(ReferenceFoldKey, false);
            expanded = EditorGUILayout.Foldout(expanded,
                "Reference: System Palette", true, EditorStyles.foldoutHeader);
            SessionState.SetBool(ReferenceFoldKey, expanded);

            if (!expanded) return;

            EditorGUILayout.HelpBox(
                "System tokens shared across every primitive. Per-primitive " +
                "blocks below denormalize their own colors. Tune those for " +
                "primitive-specific looks.",
                MessageType.None);

            using (new EditorGUI.IndentLevelScope())
            {
                DrawSwatchRow("HeaderText",            s.HeaderText);
                DrawSwatchRow("BodyText",              s.BodyText);
                DrawSwatchRow("SubtitleText",          s.SubtitleText);
                DrawSwatchRow("SelectedLabel",         s.SelectedLabel);
                DrawSwatchRow("DisabledText",          s.DisabledText);
                DrawSwatchRow("DisabledOverlay",       s.DisabledOverlay);
                DrawSwatchRow("PrefabOverrideStripe",  s.PrefabOverrideStripe);
                DrawSwatchRow("SelectionBorder",       s.SelectionBorder);
                DrawSwatchRow("SplitterBand",          s.SplitterBand);
                DrawSwatchRow("SplitterHandle",        s.SplitterHandle);
                EditorGUILayout.Space(2f);
                DrawSwatchRow("TierNone",              s.TierNone);
                DrawSwatchRow("TierBasic",             s.TierBasic);
                DrawSwatchRow("TierAdvanced",          s.TierAdvanced);
                DrawSwatchRow("TierExpert",            s.TierExpert);
                EditorGUILayout.Space(2f);
                DrawSwatchRow("PanelSurface",          s.PanelSurface);
            }
            EditorGUILayout.Space(4f);
        }

        static void DrawSwatchRow(string name, Color color)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                var swatchRect = GUILayoutUtility.GetRect(48f,
                    EditorGUIUtility.singleLineHeight,
                    GUILayout.Width(48f));
                EditorGUI.DrawRect(swatchRect, color);
                var outline = new Color(0f, 0f, 0f, 0.6f);
                EditorGUI.DrawRect(new Rect(swatchRect.x, swatchRect.y, swatchRect.width, 1f), outline);
                EditorGUI.DrawRect(new Rect(swatchRect.x, swatchRect.yMax - 1f, swatchRect.width, 1f), outline);
                EditorGUI.DrawRect(new Rect(swatchRect.x, swatchRect.y, 1f, swatchRect.height), outline);
                EditorGUI.DrawRect(new Rect(swatchRect.xMax - 1f, swatchRect.y, 1f, swatchRect.height), outline);

                EditorGUILayout.LabelField(name, GUILayout.MinWidth(140f));
                string hex = "#" + ColorUtility.ToHtmlStringRGBA(color);
                EditorGUILayout.SelectableLabel(hex,
                    EditorStyles.label,
                    GUILayout.Height(EditorGUIUtility.singleLineHeight),
                    GUILayout.Width(80f));
            }
        }
    }





    /// <summary>
    /// Helpers shared between the framework's own theme menu items and
    /// project-side menu items (e.g. FaceCue's override-asset creator).
    /// All operations take a <see cref="ThemedDrawers"/> instance whose
    /// <c>BuildDefaults</c> supplies the values. The helpers themselves
    /// are project-agnostic.
    /// </summary>
    public static class EditorThemeAssetUtility
    {
        /// <summary>
        /// If an <see cref="EditorTheme"/> asset already exists at
        /// <paramref name="assetPath"/>, focuses it in the Project window
        /// and returns it. Otherwise creates one populated by
        /// <paramref name="themer"/>'s <see cref="ThemedDrawers.BuildDefaults"/>,
        /// ensuring the parent folders exist.
        /// </summary>
        /// <param name="assetPath">Asset path beginning with "Assets/" (e.g. "Assets/Resources/Systems/EditorTheme.asset").</param>
        /// <param name="themer">Themer whose defaults populate the new asset.</param>
        /// <returns>The existing or freshly-created asset.</returns>
        public static EditorTheme CreateOrFocusAsset(string assetPath, ThemedDrawers themer)
        {
            var existing = AssetDatabase.LoadAssetAtPath<EditorTheme>(assetPath);
            if (existing != null)
            {
                Selection.activeObject = existing;
                EditorGUIUtility.PingObject(existing);
                Debug.Log("[EditorTheme] Asset already exists at " + assetPath, existing);
                return existing;
            }

            EnsureFolder(Path.GetDirectoryName(assetPath).Replace('\\', '/'));

            var asset = themer.BuildDefaults();
            asset.hideFlags = HideFlags.None;
            AssetDatabase.CreateAsset(asset, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
            Debug.Log("[EditorTheme] Created " + assetPath, asset);
            return asset;
        }

        /// <summary>
        /// Copies <paramref name="themer"/>'s defaults onto an existing
        /// asset under an Undo group, dirties + saves, and clears the
        /// drawer style cache so the change repaints immediately.
        /// </summary>
        public static void CopyDefaultsOnto(EditorTheme target, ThemedDrawers themer)
        {
            EditorTheme template = null;
            try
            {
                template = themer.BuildDefaults();
                var json = JsonUtility.ToJson(template);
                Undo.RecordObject(target, "Copy theme defaults");
                JsonUtility.FromJsonOverwrite(json, target);
                EditorUtility.SetDirty(target);
                AssetDatabase.SaveAssetIfDirty(target);
                ThemedPrimitives.ClearDrawerStyleCache();
            }
            finally
            {
                if (template != null) UnityEngine.Object.DestroyImmediate(template);
            }
        }

        /// <summary>
        /// Builds a fresh in-memory theme via <paramref name="themer"/>'s
        /// defaults and writes it as pretty-printed JSON to
        /// <paramref name="filePath"/>.
        /// </summary>
        public static bool ExportDefaultsToJson(string filePath, ThemedDrawers themer)
        {
            EditorTheme template = null;
            try
            {
                template = themer.BuildDefaults();
                var json = JsonUtility.ToJson(template, prettyPrint: true);
                File.WriteAllText(filePath, json);
                Debug.Log("[EditorTheme] Wrote " + filePath);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("[EditorTheme] Failed writing " + filePath + ": " + e.Message);
                return false;
            }
            finally
            {
                if (template != null) UnityEngine.Object.DestroyImmediate(template);
            }
        }

        static void EnsureFolder(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath) || AssetDatabase.IsValidFolder(folderPath)) return;
            var parts = folderPath.Split('/');
            if (parts.Length == 0 || parts[0] != "Assets") return;
            var current = "Assets";
            for (int i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }




}
#endif
