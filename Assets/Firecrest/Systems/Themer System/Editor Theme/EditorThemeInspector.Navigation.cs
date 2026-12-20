// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Editor
{
    public partial class EditorThemeInspector
    {
        const string CommonRoot = "Common";
        const string DefaultProductRoot = "Project";

        static readonly string[] CommonAreas =
        {
            "Foundations",
            "Containers",
            "Controls",
            "Window Chrome",
            "Visualization and Feedback",
            "Collections and Overrides",
            "Other",
        };

        static readonly string[] FaceCueAreas =
        {
            "Rig Designer",
            "Clip Composer",
            "Hub",
            "OneClick Wizard",
            "Cue Registry",
            "Shared",
            "Other",
        };

        static readonly List<string> EmptyFamilies = new List<string>();

        static readonly string[] ContainerVariantOrder =
        {
            "Shared",
            "Top-level",
            "Nested",
            "State Overrides",
        };

        readonly List<ThemePropertyMetadata> _themeProperties = new List<ThemePropertyMetadata>();
        readonly Dictionary<string, List<string>> _familiesByArea =
            new Dictionary<string, List<string>>();
        string _themeSearch = string.Empty;
        string[] _themeSearchTerms = Array.Empty<string>();
        string _productRoot = DefaultProductRoot;

        /// <summary>Sets the inspector up: its list of theme fields and its live previews. An override calls the base.</summary>
        protected virtual void OnEnable()
        {
            BuildThemePropertyCatalog();
            InitializeThemePreview();
        }

        /// <summary>Releases the objects behind the live previews. An override calls the base.</summary>
        protected virtual void OnDisable()
        {
            DisposeThemePreview();
        }

        void DrawOrganizedThemeFields()
        {
            if (_themeProperties.Count == 0)
                BuildThemePropertyCatalog();

            serializedObject.Update();
            DrawScriptReference();
            DrawThemeSearchToolbar();

            string[] searchTerms = _themeSearchTerms;
            int matchCount = CountMatches(searchTerms);
            bool isSearching = searchTerms.Length > 0;

            DrawRoot(CommonRoot, CommonAreas, searchTerms, isSearching);
            if (HasRoot(_productRoot))
                DrawRoot(_productRoot, FaceCueAreas, searchTerms, isSearching);

            if (isSearching && matchCount == 0)
                EditorGUILayout.HelpBox("No theme tokens match this search.", MessageType.Info);

            serializedObject.ApplyModifiedProperties();
        }

        void DrawScriptReference()
        {
            SerializedProperty script = serializedObject.FindProperty("m_Script");
            if (script == null) return;

            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(script);
            EditorGUILayout.Space(2f);
        }

        void DrawThemeSearchToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                string nextSearch = GUILayout.TextField(_themeSearch ?? string.Empty,
                    EditorStyles.toolbarSearchField, GUILayout.ExpandWidth(true));
                if (!string.Equals(nextSearch, _themeSearch, StringComparison.Ordinal))
                {
                    _themeSearch = nextSearch;
                    _themeSearchTerms = GetSearchTerms(_themeSearch);
                    Repaint();
                }

                if (!string.IsNullOrEmpty(_themeSearch) &&
                    GUILayout.Button(new GUIContent("X", "Clear search"),
                        EditorStyles.toolbarButton, GUILayout.Width(22f)))
                {
                    _themeSearch = string.Empty;
                    _themeSearchTerms = Array.Empty<string>();
                    GUI.FocusControl(null);
                }

                if (GUILayout.Button("Expand All", EditorStyles.toolbarButton, GUILayout.Width(72f)))
                    SetAllFoldStates(true);
                if (GUILayout.Button("Collapse All", EditorStyles.toolbarButton, GUILayout.Width(78f)))
                    SetAllFoldStates(false);
            }

            if (!string.IsNullOrWhiteSpace(_themeSearch))
            {
                EditorGUILayout.LabelField(
                    CountMatches(_themeSearchTerms) + " matching tokens",
                    EditorStyles.miniLabel);
            }
            EditorGUILayout.Space(2f);
        }

        void DrawRoot(string root, string[] areas, string[] searchTerms, bool isSearching)
        {
            int rootMatches = CountMatches(root, null, searchTerms);
            if (isSearching && rootMatches == 0) return;

            bool expanded = isSearching || GetFoldState(root, null, true);
            string label = isSearching ? root + " (" + rootMatches + ")" : root;
            bool nextExpanded = EditorGUILayout.Foldout(expanded, label, true, EditorStyles.foldoutHeader);
            if (!isSearching && nextExpanded != expanded)
                SetFoldState(root, null, nextExpanded);
            if (!nextExpanded) return;

            using (new EditorGUI.IndentLevelScope())
            {
                for (int i = 0; i < areas.Length; i++)
                    DrawArea(root, areas[i], searchTerms, isSearching);
            }
            EditorGUILayout.Space(3f);
        }

        void DrawArea(string root, string area, string[] searchTerms, bool isSearching)
        {
            int areaMatches = CountMatches(root, area, searchTerms);
            if (areaMatches == 0) return;

            bool expanded = isSearching || GetFoldState(root, area, false);
            string label = area + " (" + areaMatches + ")";
            bool nextExpanded = EditorGUILayout.Foldout(expanded, label, true);
            if (!isSearching && nextExpanded != expanded)
                SetFoldState(root, area, nextExpanded);
            if (!nextExpanded) return;

            if (area == "Other")
            {
                EditorGUILayout.HelpBox(
                    "These tokens use a header the theme inspector does not recognize yet. " +
                    "They remain editable here until that header is assigned to an area.",
                    MessageType.Warning);
            }

            using (new EditorGUI.IndentLevelScope())
            {
                List<string> families = GetFamilies(root, area);
                for (int i = 0; i < families.Count; i++)
                    DrawFamily(root, area, families[i], searchTerms, isSearching);
            }
            EditorGUILayout.Space(2f);
        }

        void DrawFamily(string root, string area, string family, string[] searchTerms, bool isSearching)
        {
            int familyMatches = CountMatches(root, area, family, searchTerms);
            if (familyMatches == 0) return;

            bool expanded = isSearching || GetFamilyFoldState(root, area, family, false);
            string label = family + " (" + familyMatches + ")";
            bool nextExpanded = EditorGUILayout.Foldout(expanded, label, true);
            if (!isSearching && nextExpanded != expanded)
                SetFamilyFoldState(root, area, family, nextExpanded);
            if (!nextExpanded) return;

            using (new EditorGUI.IndentLevelScope())
            {
                if (!isSearching)
                    DrawFamilyPreview(root, family);

                if (UsesContainerVariantHierarchy(family))
                    DrawFamilyVariants(root, area, family, searchTerms, isSearching);
                else
                    DrawFamilyProperties(root, area, family, null, searchTerms, isSearching);
            }
            EditorGUILayout.Space(1f);
        }

        void DrawFamilyVariants(string root, string area, string family,
            string[] searchTerms, bool isSearching)
        {
            for (int i = 0; i < ContainerVariantOrder.Length; i++)
            {
                string variant = ContainerVariantOrder[i];
                int matches = CountVariantMatches(root, area, family, variant, searchTerms);
                if (matches == 0) continue;

                bool expanded = isSearching || GetVariantFoldState(
                    root, area, family, variant, variant == "Shared");
                string label = variant + " (" + matches + ")";
                bool nextExpanded = EditorGUILayout.Foldout(expanded, label, true);
                if (!isSearching && nextExpanded != expanded)
                    SetVariantFoldState(root, area, family, variant, nextExpanded);
                if (!nextExpanded) continue;

                using (new EditorGUI.IndentLevelScope())
                {
                    DrawFamilyProperties(root, area, family, variant,
                        searchTerms, isSearching);
                }
            }
        }

        void DrawFamilyProperties(string root, string area, string family,
            string variant, string[] searchTerms, bool isSearching)
        {
            string lastSearchHeader = null;
            for (int i = 0; i < _themeProperties.Count; i++)
            {
                ThemePropertyMetadata metadata = _themeProperties[i];
                if (metadata.Root != root || metadata.Area != area ||
                    metadata.Family != family || !Matches(metadata, searchTerms) ||
                    (variant != null && ResolveContainerVariant(family, metadata.Header) != variant))
                {
                    continue;
                }

                SerializedProperty property = serializedObject.FindProperty(metadata.PropertyPath);
                if (property == null || !ShouldShowHostingFallback(property)) continue;

                if (isSearching && !metadata.OwnsHeader &&
                    !string.Equals(lastSearchHeader, metadata.Header, StringComparison.Ordinal))
                {
                    EditorGUILayout.LabelField(metadata.Header, EditorStyles.boldLabel);
                }

                EditorGUILayout.PropertyField(property, includeChildren: true);
                lastSearchHeader = metadata.Header;
            }
        }

        bool ShouldShowHostingFallback(SerializedProperty property)
        {
            if (property.name == nameof(EditorTheme.DropdownWindowFallback))
            {
                SerializedProperty mode = serializedObject.FindProperty(
                    nameof(EditorTheme.DropdownWindowMode));
                return mode != null && mode.enumValueIndex ==
                    (int)EditorDropdownWindowMode.NonFocusingPopupExperimental;
            }

            if (property.name == nameof(EditorTheme.TooltipWindowFallback))
            {
                SerializedProperty mode = serializedObject.FindProperty(
                    nameof(EditorTheme.TooltipWindowMode));
                return mode != null && mode.enumValueIndex ==
                    (int)EditorTooltipWindowMode.NonFocusingPopupExperimental;
            }

            return true;
        }

        static bool UsesContainerVariantHierarchy(string family)
            => family == "Title" || family == "Section";

        static string ResolveContainerVariant(string family, string header)
        {
            if (!UsesContainerVariantHierarchy(family) || string.IsNullOrEmpty(header))
                return null;

            string prefix = family + ": ";
            if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return "Shared";

            string remainder = header.Substring(prefix.Length);
            int separator = remainder.IndexOf(": ", StringComparison.Ordinal);
            return separator >= 0 ? remainder.Substring(0, separator) : remainder;
        }

        void BuildThemePropertyCatalog()
        {
            _themeProperties.Clear();
            _familiesByArea.Clear();
            if (serializedObject == null || target == null) return;

            Type targetType = target.GetType();
            _productRoot = ResolveProductRoot(targetType);
            string currentHeader = "Other";
            SerializedProperty iterator = serializedObject.GetIterator();
            bool enterChildren = true;
            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (iterator.propertyPath == "m_Script") continue;

                FieldInfo field = FindField(targetType, iterator.name);
                HeaderAttribute headerAttribute = GetHeader(field);
                bool ownsHeader = headerAttribute != null;
                if (ownsHeader)
                    currentHeader = headerAttribute.header;

                bool declaredCommon = field == null || field.DeclaringType == typeof(EditorTheme);
                bool productOwned = targetType != typeof(EditorTheme) &&
                    IsProductOwnedCoreHeader(currentHeader);
                bool routeAsCommon = declaredCommon && !productOwned;
                string root = routeAsCommon ? CommonRoot : _productRoot;
                string area = routeAsCommon
                    ? ResolveCommonArea(currentHeader)
                    : ResolveFaceCueArea(currentHeader);
                string family = routeAsCommon
                    ? ResolveCommonFamily(currentHeader, area)
                    : ResolveFaceCueFamily(currentHeader, area);

                _themeProperties.Add(new ThemePropertyMetadata(
                    iterator.propertyPath,
                    iterator.displayName,
                    iterator.tooltip,
                    currentHeader,
                    root,
                    area,
                    family,
                    ownsHeader));
                AddFamily(root, area, family);
            }
        }

        void AddFamily(string root, string area, string family)
        {
            string key = GetAreaKey(root, area);
            if (!_familiesByArea.TryGetValue(key, out List<string> families))
            {
                families = new List<string>();
                _familiesByArea.Add(key, families);
            }
            if (!families.Contains(family))
                families.Add(family);
        }

        static FieldInfo FindField(Type type, string fieldName)
        {
            while (type != null && typeof(EditorTheme).IsAssignableFrom(type))
            {
                FieldInfo field = type.GetField(fieldName,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly);
                if (field != null) return field;
                type = type.BaseType;
            }
            return null;
        }

        static HeaderAttribute GetHeader(FieldInfo field)
        {
            if (field == null) return null;
            object[] attributes = field.GetCustomAttributes(typeof(HeaderAttribute), inherit: true);
            return attributes.Length > 0 ? (HeaderAttribute)attributes[0] : null;
        }

        static string ResolveCommonArea(string header)
        {
            if (StartsWithAny(header, "System", "Panel Surface"))
                return "Foundations";
            if (StartsWithAny(header, "Window Header"))
                return "Window Chrome";
            if (StartsWithAny(header, "Title", "Section", "Headless Box",
                    "Content Card", "Foldout Arrow", "Composite Foldout"))
            {
                return "Containers";
            }
            if (StartsWithAny(header, "Option Toggle Button", "Gutter Picker", "Tier Indicators",
                    "Row Metrics", "Rows + Tier Bar",
                    "Field", "Object Field", "Checkbox", "Slider", "Popup", "Button",
                    "Square Button", "Bare Button", "Help Button", "Toggle Button", "Segmented Row"))
            {
                return "Controls";
            }
            if (StartsWithAny(header, "Progress Bar", "Split Bar", "Info Box", "Vector Field"))
                return "Visualization and Feedback";
            if (StartsWithAny(header, "Prefab Override"))
                return "Collections and Overrides";
            return "Other";
        }

        static string ResolveFaceCueArea(string header)
        {
            if (StartsWithAny(header, "Rig Designer", "Cluster Section", "Dual-Eye Side Badge",
                    "Region Pip", "Viseme Preview Pad", "Emotion Timeline"))
            {
                return "Rig Designer";
            }
            if (StartsWithAny(header, "Clip Composer", "Emotion Cue Row", "Row Header"))
                return "Clip Composer";
            if (StartsWithAny(header, "FaceCue Hub"))
                return "Hub";
            if (StartsWithAny(header, "OneClick Wizard"))
                return "OneClick Wizard";
            if (StartsWithAny(header, "Onboarding Explainer", "Content Card"))
                return "OneClick Wizard";
            if (StartsWithAny(header, "Cue Registry Entry Row"))
                return "Cue Registry";
            if (StartsWithAny(header, "Picker", "Viseme Icon Filter", "Gutter Picker", "Graph",
                    "Reorderable List", "Indicator Chip"))
                return "Shared";
            return "Other";
        }

        static bool IsProductOwnedCoreHeader(string header)
        {
            return StartsWithAny(header, "Content Card", "Gutter Picker");
        }

        static string ResolveCommonFamily(string header, string area)
        {
            if (area == "Foundations")
                return StartsWithAny(header, "Panel Surface") ? "Panel Surface" : "System";
            if (area == "Window Chrome")
                return "Window Header";
            if (area == "Containers")
            {
                return FirstMatchingPrefix(header, "Headless Box", "Content Card",
                    "Title", "Section", "Foldout Arrow", "Composite Foldout");
            }
            if (area == "Controls")
            {
                return FirstMatchingPrefix(header, "Option Toggle Button", "Tier Indicators",
                    "Row Metrics", "Rows + Tier Bar",
                    "Object Field", "Square Button", "Bare Button", "Help Button", "Toggle Button",
                    "Segmented Row", "Gutter Picker", "Checkbox", "Slider", "Popup",
                    "Button", "Field");
            }
            if (area == "Visualization and Feedback")
                return FirstMatchingPrefix(header, "Progress Bar", "Info Box", "Vector Field");
            if (area == "Collections and Overrides")
                return FirstMatchingPrefix(header, "Prefab Override");
            return header;
        }

        static string ResolveFaceCueFamily(string header, string area)
        {
            if (area == "Rig Designer")
            {
                if (StartsWithAny(header, "Region Pip: Geometry")) return "Region Pip: Geometry";
                if (StartsWithAny(header, "Region Pip: Background", "Region Pip: Border",
                        "Region Pip: Glyph", "Region Pip: Icons"))
                {
                    return "Region Pip: Appearance";
                }
                if (StartsWithAny(header, "Region Pip: Tooltip", "Region Pip: Hover Popup"))
                    return "Region Pip: Tooltips";
                if (StartsWithAny(header, "Region Pip: Spacers")) return "Region Pip: Spacing";
                if (StartsWithAny(header, "Region Pip: Dropdown", "Region Pip: Bottom Bar"))
                    return "Region Pip: Controls";

                return FirstMatchingPrefix(header, "Rig Designer", "Cluster Section",
                    "Dual-Eye Side Badge", "Viseme Preview Pad", "Emotion Timeline", "Region Pip");
            }
            if (area == "Clip Composer")
            {
                if (StartsWithAny(header, "Row Header")) return "Row Headers";
                if (StartsWithAny(header, "Clip Composer: Row Chrome",
                        "Clip Composer: Auto-Sweep Progress Bar"))
                {
                    return "Chrome and Toolbar";
                }
                if (StartsWithAny(header, "Clip Composer: Stacked Activation")) return "Activation";
                if (StartsWithAny(header, "Clip Composer: Phoneme Coloring")) return "Phonemes";
                if (StartsWithAny(header, "Clip Composer: Cue Tooltip")) return "Tooltips";
                return "Emotion Rows";
            }
            if (area == "Hub")
            {
                if (StartsWithAny(header, "FaceCue Hub: Window", "FaceCue Hub: Layout Spacing",
                        "FaceCue Hub: Tile Size", "FaceCue Hub: Tile Internal Layout"))
                {
                    return "Layout";
                }
                if (StartsWithAny(header, "FaceCue Hub: Section Titles", "FaceCue Hub: Fonts",
                        "FaceCue Hub: Text Colors"))
                {
                    return "Typography";
                }
                if (StartsWithAny(header, "FaceCue Hub: Integration Status", "FaceCue Hub: Settings Icons"))
                    return "Status and Icons";
                return "Chrome";
            }
            if (area == "OneClick Wizard")
            {
                if (StartsWithAny(header, "Onboarding Explainer")) return "Onboarding Explainer";
                if (StartsWithAny(header, "Content Card")) return "Content Card";
                if (StartsWithAny(header, "OneClick Wizard: Outer Spacing",
                        "OneClick Wizard: Inner")) return "Layout";
                if (StartsWithAny(header, "OneClick Wizard: Footer Buttons")) return "Actions";
                if (StartsWithAny(header, "OneClick Wizard: Title Fonts")) return "Typography";
                return "Specialized UI";
            }
            if (area == "Cue Registry") return "Entry Rows";
            if (area == "Shared")
            {
                if (StartsWithAny(header, "Reorderable List")) return "Reorderable List";
                if (StartsWithAny(header, "Graph")) return "Graph Visualization";
                if (StartsWithAny(header, "Gutter Picker")) return "Gutter Picker and Dropdown";
                if (StartsWithAny(header, "Picker: Activator")) return "Picker Activator";
                if (StartsWithAny(header, "Picker: Panel")) return "Picker Panel";
                if (StartsWithAny(header, "Picker: Option")) return "Picker Options";
                return FirstMatchingPrefix(header, "Viseme Icon Filter", "Picker");
            }
            return header;
        }

        static string FirstMatchingPrefix(string value, params string[] prefixes)
        {
            for (int i = 0; i < prefixes.Length; i++)
            {
                if (value.StartsWith(prefixes[i], StringComparison.OrdinalIgnoreCase))
                    return prefixes[i];
            }
            return value;
        }

        static string ResolveProductRoot(Type targetType)
        {
            if (targetType == typeof(EditorTheme)) return DefaultProductRoot;

            const string suffix = "EditorTheme";
            string typeName = targetType.Name;
            if (typeName.EndsWith(suffix, StringComparison.Ordinal) && typeName.Length > suffix.Length)
                return typeName.Substring(0, typeName.Length - suffix.Length);
            return typeName;
        }

        static bool StartsWithAny(string value, params string[] prefixes)
        {
            if (string.IsNullOrEmpty(value)) return false;
            for (int i = 0; i < prefixes.Length; i++)
            {
                if (value.StartsWith(prefixes[i], StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        bool HasRoot(string root)
        {
            for (int i = 0; i < _themeProperties.Count; i++)
            {
                if (_themeProperties[i].Root == root) return true;
            }
            return false;
        }

        int CountMatches(string[] searchTerms)
        {
            int count = 0;
            for (int i = 0; i < _themeProperties.Count; i++)
            {
                if (Matches(_themeProperties[i], searchTerms)) count++;
            }
            return count;
        }

        int CountMatches(string root, string area, string[] searchTerms)
        {
            int count = 0;
            for (int i = 0; i < _themeProperties.Count; i++)
            {
                ThemePropertyMetadata metadata = _themeProperties[i];
                if (metadata.Root != root || (area != null && metadata.Area != area)) continue;
                if (Matches(metadata, searchTerms)) count++;
            }
            return count;
        }

        int CountMatches(string root, string area, string family, string[] searchTerms)
        {
            int count = 0;
            for (int i = 0; i < _themeProperties.Count; i++)
            {
                ThemePropertyMetadata metadata = _themeProperties[i];
                if (metadata.Root != root || metadata.Area != area || metadata.Family != family) continue;
                if (Matches(metadata, searchTerms)) count++;
            }
            return count;
        }

        int CountVariantMatches(string root, string area, string family,
            string variant, string[] searchTerms)
        {
            int count = 0;
            for (int i = 0; i < _themeProperties.Count; i++)
            {
                ThemePropertyMetadata metadata = _themeProperties[i];
                if (metadata.Root != root || metadata.Area != area ||
                    metadata.Family != family ||
                    ResolveContainerVariant(family, metadata.Header) != variant)
                {
                    continue;
                }
                if (Matches(metadata, searchTerms)) count++;
            }
            return count;
        }

        List<string> GetFamilies(string root, string area)
        {
            return _familiesByArea.TryGetValue(GetAreaKey(root, area), out List<string> families)
                ? families
                : EmptyFamilies;
        }

        static string GetAreaKey(string root, string area)
        {
            return root + "\n" + area;
        }

        static bool Matches(ThemePropertyMetadata metadata, string[] searchTerms)
        {
            for (int i = 0; i < searchTerms.Length; i++)
            {
                string term = searchTerms[i];
                if (!Contains(metadata.DisplayName, term) &&
                    !Contains(metadata.PropertyPath, term) &&
                    !Contains(metadata.Tooltip, term) &&
                    !Contains(metadata.Header, term) &&
                    !Contains(metadata.Root, term) &&
                    !Contains(metadata.Area, term) &&
                    !Contains(metadata.Family, term))
                {
                    return false;
                }
            }
            return true;
        }

        static bool Contains(string value, string term)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static string[] GetSearchTerms(string search)
        {
            return string.IsNullOrWhiteSpace(search)
                ? Array.Empty<string>()
                : search.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        }

        bool GetFoldState(string root, string area, bool defaultValue)
        {
            return SessionState.GetBool(GetFoldKey(root, area), defaultValue);
        }

        void SetFoldState(string root, string area, bool expanded)
        {
            SessionState.SetBool(GetFoldKey(root, area), expanded);
        }

        bool GetFamilyFoldState(string root, string area, string family, bool defaultValue)
        {
            return SessionState.GetBool(GetFoldKey(root, area) + "." + family, defaultValue);
        }

        void SetFamilyFoldState(string root, string area, string family, bool expanded)
        {
            SessionState.SetBool(GetFoldKey(root, area) + "." + family, expanded);
        }

        bool GetVariantFoldState(string root, string area, string family,
            string variant, bool defaultValue)
        {
            return SessionState.GetBool(
                GetFoldKey(root, area) + "." + family + "." + variant,
                defaultValue);
        }

        void SetVariantFoldState(string root, string area, string family,
            string variant, bool expanded)
        {
            SessionState.SetBool(
                GetFoldKey(root, area) + "." + family + "." + variant,
                expanded);
        }

        string GetFoldKey(string root, string area)
        {
            string typeName = target != null ? target.GetType().FullName : typeof(EditorTheme).FullName;
            return "Firecrest.EditorTheme.Groups." + typeName + "." + root + "." + (area ?? "Root");
        }

        void SetAllFoldStates(bool expanded)
        {
            SetFoldState(CommonRoot, null, expanded);
            for (int i = 0; i < CommonAreas.Length; i++)
                SetFoldState(CommonRoot, CommonAreas[i], expanded);

            SetFoldState(_productRoot, null, expanded);
            for (int i = 0; i < FaceCueAreas.Length; i++)
                SetFoldState(_productRoot, FaceCueAreas[i], expanded);

            for (int i = 0; i < _themeProperties.Count; i++)
            {
                ThemePropertyMetadata metadata = _themeProperties[i];
                SetFamilyFoldState(metadata.Root, metadata.Area, metadata.Family, expanded);
                if (!UsesContainerVariantHierarchy(metadata.Family)) continue;
                for (int variantIndex = 0;
                    variantIndex < ContainerVariantOrder.Length;
                    variantIndex++)
                {
                    SetVariantFoldState(metadata.Root, metadata.Area, metadata.Family,
                        ContainerVariantOrder[variantIndex], expanded);
                }
            }
        }

        sealed class ThemePropertyMetadata
        {
            public readonly string PropertyPath;
            public readonly string DisplayName;
            public readonly string Tooltip;
            public readonly string Header;
            public readonly string Root;
            public readonly string Area;
            public readonly string Family;
            public readonly bool OwnsHeader;

            public ThemePropertyMetadata(string propertyPath, string displayName, string tooltip,
                string header, string root, string area, string family, bool ownsHeader)
            {
                PropertyPath = propertyPath;
                DisplayName = displayName;
                Tooltip = tooltip;
                Header = header;
                Root = root;
                Area = area;
                Family = family;
                OwnsHeader = ownsHeader;
            }
        }
    }
}
#endif
