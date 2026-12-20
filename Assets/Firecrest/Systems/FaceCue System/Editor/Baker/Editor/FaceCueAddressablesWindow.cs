// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if FACECUE_ADDRESSABLES && UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{
    /// <summary>
    /// Themed editor window for assigning a bake's outputs to Addressable groups,
    /// one column per output category with an independent target group.
    /// </summary>
    public class FaceCueAddressablesWindow : EditorWindow
    {
        private const string FaceCueGroupName = "FaceCue Cues";



        private sealed class Category
        {
            public string ToggleLabel;
            public List<string> Paths = new List<string>();
            public bool Available;
            public bool Include;
            public int GroupIndex;
        }

        private Category[] _categories;
        private bool _simplify = true;
        private bool _recursive = true;

        private AddressableAssetSettings _settings;
        private List<AddressableAssetGroup> _groups;
        private string[] _groupNames;


        private readonly HashSet<string> _assignedAddresses = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>
        /// Opens the window for a single bake's outputs. A category is disabled
        /// when its file is absent (commonly the emotion sidecar).
        /// </summary>
        public static void ShowForSingle(string audioPath, string phonemePath, string emotionPath)
        {
            var window = GetWindow<FaceCueAddressablesWindow>(true, "Add Bake Outputs to Addressables", true);
            window.minSize = new Vector2(560, 250);
            window._categories = new[]
            {
                MakeCategory("Add AudioClip(s)", Single(audioPath), defaultInclude: false),
                MakeCategory("Add Speech Cues", Single(phonemePath), defaultInclude: true),
                MakeCategory("Add Emotion Cues", Single(emotionPath), defaultInclude: true),
            };
            window.InitGroups();
            window.ShowUtility();
        }

        /// <summary>
        /// Opens the window for a batch output folder, sorting its files into the
        /// three categories by name (audio extensions, *_phonemes.json, *_emotions.json).
        /// </summary>
        /// <param name="folderPath">Folder holding the bake outputs.</param>
        /// <param name="includeSubfolders">True to read the folders inside <paramref name="folderPath"/> too, for a batch that read subfolders.</param>
        public static void ShowForFolder(string folderPath, bool includeSubfolders = false)
        {
            var window = GetWindow<FaceCueAddressablesWindow>(true, "Add Bake Outputs to Addressables", true);
            window.minSize = new Vector2(560, 250);

            string folder = folderPath?.Replace('\\', '/');
            window._categories = new[]
            {
                MakeCategory("Add AudioClip(s)", Glob(folder, includeSubfolders, IsAudio), defaultInclude: false),
                MakeCategory("Add Speech Cues", Glob(folder, includeSubfolders, p => p.EndsWith("_phonemes.json", StringComparison.OrdinalIgnoreCase)), defaultInclude: true),
                MakeCategory("Add Emotion Cues", Glob(folder, includeSubfolders, p => p.EndsWith("_emotions.json", StringComparison.OrdinalIgnoreCase)), defaultInclude: true),
            };
            window.InitGroups();
            window.ShowUtility();
        }

        private static List<string> Single(string path)
            => string.IsNullOrEmpty(path) ? new List<string>() : new List<string> { path };

        private static bool IsAudio(string p)
            => p.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)
            || p.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase)
            || p.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase)
            || p.EndsWith(".flac", StringComparison.OrdinalIgnoreCase);

        private static List<string> Glob(string folder, bool includeSubfolders, Func<string, bool> match)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                return result;
            }

            foreach (string file in FolderListing.AllFiles(folder, includeSubfolders))
            {
                string normalized = file.Replace('\\', '/');
                if (!normalized.EndsWith(".meta", StringComparison.OrdinalIgnoreCase) && match(normalized))
                {
                    result.Add(normalized);
                }
            }
            return result;
        }

        private static Category MakeCategory(string toggleLabel, List<string> paths, bool defaultInclude)
        {
            bool available = paths.Count > 0;
            return new Category
            {
                ToggleLabel = toggleLabel,
                Paths = paths,
                Available = available,
                Include = available && defaultInclude,
            };
        }

        private void InitGroups()
        {
            _settings = AddressableAssetSettingsDefaultObject.Settings;
            if (_settings == null)
            {
                return;
            }

            _groups = _settings.groups.Where(g => g != null).ToList();
            _groupNames = _groups.Select(g => g.Name).ToArray();

            int faceCueIdx = _groups.FindIndex(g => g.Name == FaceCueGroupName);
            int defaultIdx = faceCueIdx >= 0 ? faceCueIdx : 0;
            foreach (Category category in _categories)
            {
                category.GroupIndex = defaultIdx;
            }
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

                if (_settings == null)
                {
                    FaceCueEditorDrawers.HeadlessBox(() =>
                        FaceCueEditorDrawers.InfoBox(
                            "Addressable Settings not found. Initialize Addressables first, from " +
                            "Window > Asset Management > Addressables > Groups.",
                            MessageType.Warning));
                }
                else
                {
                    DrawCategoryColumns();
                    GUILayout.Space(8);
                    DrawGlobalToggles();
                    GUILayout.FlexibleSpace();
                    DrawFooter();
                }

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

        private void DrawCategoryColumns()
        {
            float columnWidth = (position.width - 24f - 12f) / _categories.Length;
            EditorGUILayout.BeginHorizontal();
            for (int i = 0; i < _categories.Length; i++)
            {
                if (i > 0)
                {
                    GUILayout.Space(6);
                }
                DrawCategoryColumn(_categories[i], columnWidth);
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawCategoryColumn(Category category, float width)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(width));
            FaceCueEditorDrawers.HeadlessBox(() =>
            {
                int count = ResolvableCount(category);
                string label = category.ToggleLabel + (category.Available ? "  (" + count + ")" : "  (none)");

                using (new EditorGUI.DisabledScope(!category.Available))
                {
                    FaceCueEditorDrawers.ToggleButton(
                        onLabel: label, offLabel: label,
                        getter: () => category.Include,
                        setter: v => { if (category.Available) category.Include = v; },
                        height: 22f, verticalGutter: 0f);
                }

                EditorGUILayout.Space(4);

                using (new EditorGUI.DisabledScope(!category.Available || !category.Include))
                {
                    if (_groupNames != null && _groupNames.Length > 0)
                    {




                        float prevLabelWidth = EditorGUIUtility.labelWidth;
                        EditorGUIUtility.labelWidth = 1f;
                        FaceCueEditorDrawers.IntDropdownField(
                            string.Empty, _groupNames,
                            () => category.GroupIndex,
                            idx => category.GroupIndex = idx,
                            FieldTier.Basic,
                            "Target Addressable group for this category.");
                        EditorGUIUtility.labelWidth = prevLabelWidth;
                    }

                    if (_groups != null && !_groups.Any(g => g.Name == FaceCueGroupName))
                    {
                        EditorGUILayout.Space(2);
                        FaceCueEditorDrawers.Button(
                            new GUIContent("Create \"" + FaceCueGroupName + "\" group"),
                            () => CreateFaceCueGroup(category), height: 20f, verticalGutter: 0f);
                    }
                }
            });
            EditorGUILayout.EndVertical();
        }

        private void DrawGlobalToggles()
        {
            FaceCueEditorDrawers.HeadlessBox(() =>
            {
                const string simplifyLabel = "Simplify addresses to clip-id keys  (e.g. greeting_phonemes)";
                FaceCueEditorDrawers.ToggleButton(
                    onLabel: simplifyLabel, offLabel: simplifyLabel,
                    getter: () => _simplify, setter: v => _simplify = v,
                    height: 22f, verticalGutter: 0f);

                EditorGUILayout.Space(4);

                const string recursiveLabel = "Expand folder inputs into individual entries";
                FaceCueEditorDrawers.ToggleButton(
                    onLabel: recursiveLabel, offLabel: recursiveLabel,
                    getter: () => _recursive, setter: v => _recursive = v,
                    height: 22f, verticalGutter: 0f);
            });
        }

        private void DrawFooter()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                FaceCueEditorDrawers.Button(new GUIContent("Cancel"), Close,
                    width: 80f, height: 22f, verticalGutter: 0f);
                GUILayout.FlexibleSpace();
                FaceCueEditorDrawers.Button(new GUIContent("Apply"), Apply,
                    width: 80f, height: 22f, verticalGutter: 0f);
            }
        }


        private int ResolvableCount(Category category)
            => category.Paths.Count(p => ToProjectRelativeAssetPath(p) != null);

        private void CreateFaceCueGroup(Category category)
        {
            AddressableAssetGroup group = _settings.FindGroup(FaceCueGroupName);
            if (group == null)
            {
                group = _settings.CreateGroup(
                    FaceCueGroupName, setAsDefaultGroup: false, readOnly: false, postEvent: true,
                    schemasToCopy: null,
                    types: new[] { typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema) });
            }

            InitGroups();
            int idx = _groups.FindIndex(g => g.Name == FaceCueGroupName);
            if (idx >= 0)
            {
                category.GroupIndex = idx;
            }
        }

        private void Apply()
        {
            if (_groups == null || _groups.Count == 0)
            {
                FaceCueEditorDrawers.ShowInfoDialog("No Groups",
                    "Create an Addressable group before applying.");
                return;
            }

            int total = 0;
            foreach (Category category in _categories)
            {
                if (!category.Available || !category.Include ||
                    category.GroupIndex < 0 || category.GroupIndex >= _groups.Count)
                {
                    continue;
                }

                total += AssignCategory(category, _groups[category.GroupIndex]);
            }

            if (total == 0)
            {
                FaceCueEditorDrawers.ShowInfoDialog("Nothing Assigned",
                    "None of the selected outputs are assets under the project's Assets/ " +
                    "folder. Addressables can only track assets inside the project.");
                return;
            }

            _settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, null, true, true);
            AssetDatabase.SaveAssets();
            Debug.Log("<color=cyan>FaceCue Addressables:</color> assigned " + total + " asset(s).");
            WarnSharedLanguages();
            Close();
        }


        private void WarnSharedLanguages()
        {
            var duplicates = CueAddressablesLanguages.FindDuplicates(_assignedAddresses);
            _assignedAddresses.Clear();
            if (duplicates.Count == 0) return;

            var first = duplicates[0];
            string language = CueLanguages.IsMarked(first.Language)
                ? "in " + CueLanguages.DisplayName(first.Language)
                : "with no language marked";
            string lead = duplicates.Count == 1
                ? "Address '" + first.Address + "' now holds " + first.Paths.Count + " cue files " + language + "."
                : duplicates.Count + " addresses now hold more than one cue file in one language, such as '" +
                  first.Address + "' " + language + ".";
            FaceCueEditorDrawers.ShowInfoDialog("Some Cue Files Share a Language",
                lead + " A line plays only the first of them by its path. Remove the extra files from Addressables, " +
                "so each clip has one cue file per language.");
        }

        private int AssignCategory(Category category, AddressableAssetGroup group)
        {
            var assetPaths = new List<string>();
            foreach (string source in category.Paths)
            {
                CollectAssetPaths(source, assetPaths);
            }

            Undo.RecordObject(_settings, "FaceCue Addressable Assignment");

            int count = 0;
            foreach (string assetPath in assetPaths.Distinct())
            {
                string guid = AssetDatabase.AssetPathToGUID(assetPath);
                if (string.IsNullOrEmpty(guid))
                {
                    continue;
                }

                AddressableAssetEntry entry = _settings.CreateOrMoveEntry(guid, group);
                if (entry == null)
                {
                    continue;
                }

                if (_simplify)
                {
                    entry.SetAddress(Path.GetFileNameWithoutExtension(assetPath));
                }


                CueAddressablesLanguages.Apply(entry);
                if (CueAddressablesLanguages.IsCueFile(assetPath)) _assignedAddresses.Add(entry.address);
                count++;
            }
            return count;
        }



        private void CollectAssetPaths(string source, List<string> into)
        {
            string projectRelative = ToProjectRelativeAssetPath(source);
            if (projectRelative == null)
            {
                return;
            }

            if (AssetDatabase.IsValidFolder(projectRelative))
            {
                if (!_recursive)
                {
                    into.Add(projectRelative);
                    return;
                }

                foreach (string guid in AssetDatabase.FindAssets(string.Empty, new[] { projectRelative }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (!AssetDatabase.IsValidFolder(path))
                    {
                        into.Add(path);
                    }
                }
            }
            else
            {
                into.Add(projectRelative);
            }
        }



        private static string ToProjectRelativeAssetPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            string normalized = path.Replace('\\', '/');
            if (normalized.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase) || normalized == "Assets")
            {
                return normalized;
            }

            string assetsRoot = Application.dataPath.Replace('\\', '/');
            if (normalized.StartsWith(assetsRoot, StringComparison.OrdinalIgnoreCase))
            {
                return "Assets" + normalized.Substring(assetsRoot.Length);
            }

            return null;
        }
    }
}
#endif
