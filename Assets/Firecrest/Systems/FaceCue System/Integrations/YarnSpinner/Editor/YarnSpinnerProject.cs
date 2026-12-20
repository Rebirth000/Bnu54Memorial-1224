// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable












#if UNITY_EDITOR && FACECUE_YARN_SPINNER
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor;

using Yarn.Unity;
using Yarn.Unity.Editor;

using YarnLocalization = Yarn.Unity.Localization;

#if FACECUE_YARN_SPINNER_LOCALIZATION
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{

    internal sealed class YarnSpinnerLocale
    {

        internal readonly string Code;



        internal readonly Dictionary<string, string> Texts = new Dictionary<string, string>(StringComparer.Ordinal);


        internal readonly Dictionary<string, string> AudioGuids = new Dictionary<string, string>(StringComparer.Ordinal);

        internal YarnSpinnerLocale(string code)
        {
            Code = code;
        }
    }


    internal static class YarnSpinnerProject
    {

        internal static string? PathOf(YarnProject? project) => project == null ? null : AssetDatabase.GetAssetPath(project);


        internal static string BaseLanguage(YarnProject project)
        {
            string? fromImport = Importer(project)?.ImportData?.baseLanguageName;
            if (!string.IsNullOrEmpty(fromImport)) return fromImport!;
            return project.baseLocalization != null ? project.baseLocalization.name : "en";
        }


        internal static bool UsesUnityLocalization(YarnProject project) => project.localizationType == LocalizationType.Unity;


        internal static void CollectProjects(List<string> into)
        {
            into.Clear();
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(YarnProject)))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.IsNullOrEmpty(path)) into.Add(path);
            }
            into.Sort(StringComparer.Ordinal);
        }

        internal static YarnProjectImporter? Importer(YarnProject project) =>
            AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(project)) as YarnProjectImporter;




        internal static IReadOnlyDictionary<string, IConvertible>? ImportedStartingValues(YarnProject project)
        {
            try
            {
                return project.InitialValues;
            }
            catch (Exception)
            {

                return null;
            }
        }




        internal static void CollectBuiltInLocales(YarnProject project, List<string> into)
        {
            into.Clear();
            string baseLanguage = BaseLanguage(project);
            into.Add(baseLanguage);
            var others = new List<string>();
            foreach (KeyValuePair<string, YarnLocalization> pair in project.localizations)
                if (pair.Value != null && pair.Key != baseLanguage) others.Add(pair.Key);
            others.Sort(StringComparer.Ordinal);
            into.AddRange(others);
        }





        internal static YarnSpinnerLocale? ReadBuiltIn(YarnProject project, string code)
        {
            YarnLocalization? localization = project.localizations.TryGetValue(code, out YarnLocalization found) ? found : null;
            if (localization == null && code == BaseLanguage(project)) localization = project.baseLocalization;
            if (localization == null) return null;

            var locale = new YarnSpinnerLocale(code);
            var serialized = new SerializedObject(localization);
            SerializedProperty? keys = serialized.FindProperty("entries.m_keys");
            SerializedProperty? values = serialized.FindProperty("entries.m_values");
            if (keys == null || values == null) return locale;

            int count = Math.Min(keys.arraySize, values.arraySize);
            for (int i = 0; i < count; i++)
            {
                string id = keys.GetArrayElementAtIndex(i).stringValue;
                SerializedProperty value = values.GetArrayElementAtIndex(i);
                locale.Texts[id] = value.FindPropertyRelative("localizedString")?.stringValue ?? "";

                UnityEngine.Object? direct = value.FindPropertyRelative("localizedAsset")?.objectReferenceValue;
                string? guid = direct != null
                    ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(direct))
                    : value.FindPropertyRelative("localizedAssetReference.m_AssetGUID")?.stringValue;
                if (!string.IsNullOrEmpty(guid)) locale.AudioGuids[id] = guid!;
            }
            return locale;
        }



        private static MethodInfo? _findAssetPaths;
        private static bool _lookedForFindAssetPaths;








        internal static void CollectOutOfDateLines(YarnProject project, YarnSpinnerLocale locale, List<string> changed)
        {
            changed.Clear();
            string? folder = AssetsFolderOf(project, locale.Code);
            if (folder == null || !AssetDatabase.IsValidFolder(folder)) return;
            if (!_lookedForFindAssetPaths)
            {
                _lookedForFindAssetPaths = true;
                Type? utility = typeof(YarnProjectImporter).Assembly.GetType("Yarn.Unity.Editor.YarnProjectUtility");
                _findAssetPaths = utility?.GetMethod("FindAssetPathsForLineIDs", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            }
            if (_findAssetPaths == null) return;

            Dictionary<string, string>? fresh;
            try
            {
                fresh = _findAssetPaths.Invoke(null, new object[] { new List<string>(locale.Texts.Keys), folder, typeof(UnityEngine.Object) })
                    as Dictionary<string, string>;
            }
            catch (Exception)
            {
                return;
            }
            if (fresh == null) return;

            foreach (string id in locale.Texts.Keys)
            {
                string? now = locale.AudioGuids.TryGetValue(id, out string stored) ? stored : null;
                string? then = fresh.TryGetValue(id, out string path) ? AssetDatabase.AssetPathToGUID(path.Replace('\\', '/')) : null;
                if (string.IsNullOrEmpty(now)) now = null;
                if (string.IsNullOrEmpty(then)) then = null;
                if (!string.Equals(now, then, StringComparison.Ordinal)) changed.Add(id);
            }
            changed.Sort(StringComparer.Ordinal);
        }


        internal static string ListOf(List<string> ids, int shown)
        {
            var text = new StringBuilder();
            for (int i = 0; i < ids.Count && i < shown; i++)
            {
                if (i > 0) text.Append(", ");
                text.Append(ids[i].StartsWith("line:", StringComparison.Ordinal) ? ids[i].Substring(5) : ids[i]);
            }
            if (ids.Count > shown) text.Append(" and ").Append(ids.Count - shown).Append(" more");
            return text.ToString();
        }


        internal static void Reimport(YarnProject project)
        {
            string path = AssetDatabase.GetAssetPath(project);
            if (!string.IsNullOrEmpty(path)) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        private static string? AssetsFolderOf(YarnProject project, string code)
        {
            ProjectImportData? data = Importer(project)?.ImportData;
            if (data == null) return null;
            foreach (ProjectImportData.LocalizationEntry entry in data.localizations)
                if (entry.languageID == code && entry.assetsFolder != null) return AssetDatabase.GetAssetPath(entry.assetsFolder);
            return null;
        }

#if FACECUE_YARN_SPINNER_LOCALIZATION



        internal static StringTableCollection? StringTables(YarnProject project) => Importer(project)?.UnityLocalisationStringTableCollection;


        internal static void CollectUnityLocales(YarnProject project, StringTableCollection lines, List<string> into)
        {
            into.Clear();
            var codes = new List<string>();
            foreach (StringTable table in lines.StringTables)
                if (table != null) codes.Add(table.LocaleIdentifier.Code);
            codes.Sort(StringComparer.Ordinal);
            string baseLanguage = BaseLanguage(project);
            int at = codes.IndexOf(baseLanguage);
            if (at > 0)
            {
                codes.RemoveAt(at);
                codes.Insert(0, baseLanguage);
            }
            into.AddRange(codes);
        }


        internal static YarnSpinnerLocale ReadUnity(StringTableCollection lines, AssetTableCollection? voices, string code)
        {
            var locale = new YarnSpinnerLocale(code);
            var id = new LocaleIdentifier(code);
            if (lines.GetTable(id) is StringTable text)
            {
                foreach (SharedTableData.SharedTableEntry shared in lines.SharedData.Entries)
                {
                    UnityEngine.Localization.Tables.StringTableEntry? entry = text.GetEntry(shared.Id);
                    if (entry != null) locale.Texts[shared.Key] = entry.Value ?? "";
                }
            }
            if (voices != null && voices.GetTable(id) is AssetTable audio)
            {
                foreach (SharedTableData.SharedTableEntry shared in voices.SharedData.Entries)
                {
                    AssetTableEntry? entry = audio.GetEntry(shared.Id);
                    if (entry != null && !string.IsNullOrEmpty(entry.Guid)) locale.AudioGuids[shared.Key] = entry.Guid;
                }
            }
            return locale;
        }


        internal static void CollectAssetTables(List<string> into)
        {
            into.Clear();
            foreach (AssetTableCollection collection in LocalizationEditorSettings.GetAssetTableCollections())
                if (collection != null) into.Add(collection.TableCollectionName);
            into.Sort(StringComparer.Ordinal);
        }
#endif
    }
}
#endif
