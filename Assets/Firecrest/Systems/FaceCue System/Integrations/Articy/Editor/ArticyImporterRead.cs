// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable












#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;

using Articy.Unity;
using Articy.Unity.Interfaces;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{

    internal sealed class ArticyImporterRead
    {
        private readonly List<ArticyImporterLink> _links = new List<ArticyImporterLink>();
        private readonly List<string> _languages = new List<string>();
        private readonly List<string> _languageLabels = new List<string>();
        private string _fingerprint = "";


        internal IReadOnlyList<string> Languages => _languages;


        internal IReadOnlyList<string> LanguageLabels => _languageLabels;


        internal string? Problem { get; private set; }


        internal int PackagesNotRead { get; private set; }


        internal int WalkCount { get; private set; }


        internal void RefreshLanguages()
        {
            _languages.Clear();
            _languageLabels.Clear();
            Problem = FindImport(out _, out _);
            if (Problem != null) return;

            foreach (ArticyLanguage language in ArticyDatabase.Localization.Languages)
            {
                if (language == null || !language.IsVoiceOver) continue;
                _languages.Add(language.CultureName);
                _languageLabels.Add(string.IsNullOrEmpty(language.LanguageName)
                    ? language.CultureName
                    : language.LanguageName + " (" + language.CultureName + ")");
            }
            if (_languages.Count == 0)
                Problem = "The articy project marks no language as voice-over. Mark one in articy:draft's language settings, " +
                    "then export again.";
        }






        internal void CollectLinks(List<ArticyImporterLink> into)
        {
            into.Clear();
            RefreshLanguages();
            if (Problem != null) return;

            FindImport(out string content, out string databaseFolder);
            string fingerprint = Fingerprint(content, databaseFolder);
            if (!string.Equals(fingerprint, _fingerprint, StringComparison.Ordinal))
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    Problem = "Leave Play mode to read articy's lines. Reading them sets articy's language, which in Play mode is " +
                        "the running game's.";
                    return;
                }
                Walk(content);
                _fingerprint = fingerprint;
            }

            foreach (ArticyImporterLink link in _links)
                into.Add(link.WithGuid(File.Exists(link.AudioPath) ? AssetDatabase.AssetPathToGUID(link.AudioPath) : null));
        }


        internal static string? ContentFolder() => FindImport(out string content, out _) == null ? content : null;


        internal static bool LoadsThroughAddressables()
        {
            string? content = ContentFolder();
            ArticyRuntimeSettings? settings = content == null ? null
                : AssetDatabase.LoadAssetAtPath<ArticyRuntimeSettings>(content + "/Resources/ArticyRuntimeSettings.asset");
            return settings != null && settings.UseAddressables;
        }


        internal static string CurrentLanguage() => ArticyDatabase.Localization.Language?.CultureName ?? "";



        internal static void SetCurrentLanguage(string culture)
        {
            ArticyLocalizationManager localization = ArticyDatabase.Localization;
            bool wasDirty = EditorUtility.IsDirty(localization);
            localization.SetLanguage(culture);
            if (!wasDirty) EditorUtility.ClearDirty(localization);
        }


        internal static bool DatabaseFlaggedUnsaved()
        {
            ArticyLocalizationManager localization = ArticyDatabase.Localization;
            UnityEngine.Object? database = AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GetAssetPath(localization));
            return EditorUtility.IsDirty(localization) || (database != null && EditorUtility.IsDirty(database));
        }





        private static string? FindImport(out string content, out string databaseFolder)
        {
            content = "";
            databaseFolder = "";
            string settings = FirstAssetOfType("ArticyRuntimeSettings");
            string database = FirstAssetOfType("ArticyDatabase");
            if (settings.Length > 0 && database.Length > 0 && !ArticyDatabase.IsDatabaseAvailable()) LoadDatabase();
            if (settings.Length == 0 || database.Length == 0 || !ArticyDatabase.IsDatabaseAvailable())
                return "The project has no articy:draft data. Export from articy:draft into this Unity project, then look again.";

            content = Parent(Parent(settings));
            databaseFolder = Parent(database);
            return null;
        }



        private static void LoadDatabase()
        {
            try
            {
                _ = ArticyDatabase.Localization;
            }
            catch (Exception)
            {

            }
        }

        private static string FirstAssetOfType(string typeName)
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeName);
            return guids.Length == 0 ? "" : AssetDatabase.GUIDToAssetPath(guids[0]);
        }

        private static string Parent(string path)
        {
            int cut = path.LastIndexOf('/');
            return cut > 0 ? path.Substring(0, cut) : "";
        }


        private static string Fingerprint(string content, string databaseFolder)
        {
            var key = new StringBuilder(content).Append('|');
            ArticyRuntimeSettings? settings = AssetDatabase.LoadAssetAtPath<ArticyRuntimeSettings>(
                content + "/Resources/ArticyRuntimeSettings.asset");
            if (settings != null) key.Append(settings.UseAddressables).Append(settings.AutomaticallyResolveStrings).Append('|');
            foreach (string guid in AssetDatabase.FindAssets("", new[] { databaseFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Parent(path) != databaseFolder) continue;
                key.Append(path).Append('=').Append(AssetDatabase.GetAssetDependencyHash(path).ToString()).Append('|');
            }
            return key.ToString();
        }



        private void Walk(string content)
        {
            WalkCount++;
            _links.Clear();
            ArticyRuntimeSettings? settings = AssetDatabase.LoadAssetAtPath<ArticyRuntimeSettings>(
                content + "/Resources/ArticyRuntimeSettings.asset");
            bool addressables = settings != null && settings.UseAddressables;
            bool resolving = settings == null || settings.AutomaticallyResolveStrings;
            string assetRoot = addressables ? content + "/" : content + "/Resources/";

            PackagesNotRead = 0;
            var loaded = new HashSet<ulong>();
            foreach (ArticyPackage package in ArticyDatabase.LoadedPackages)
                if (package != null) loaded.Add(package.PackageId);
            foreach (ArticyPackageDefinition definition in ArticyDatabase.Packages)
                if (definition != null && !loaded.Contains(definition.PackageId)) PackagesNotRead++;

            ArticyLocalizationManager localization = ArticyDatabase.Localization;
            UnityEngine.Object? database = AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GetAssetPath(localization));
            ArticyLanguage? original = localization.Language;
            bool wasDirty = EditorUtility.IsDirty(localization);
            bool databaseWasDirty = database != null && EditorUtility.IsDirty(database);
            try
            {
                foreach (ArticyLanguage language in localization.Languages)
                {
                    if (language == null || !language.IsVoiceOver) continue;
                    localization.SetLanguage(language);
                    foreach (ArticyObject item in ArticyDatabase.Objects)
                    {
                        if (!(item is IObjectWithLocalizableText owner)) continue;
                        ArticyMultiLanguageString? text = owner.Text;
                        if (text == null || text.VOAssetRef == null || !text.VOAssetRef.HasReference) continue;
                        string? reference = (text.VOAssetRef.GetObject() as IAsset)?.AssetRefPath;
                        if (string.IsNullOrEmpty(reference)) continue;

                        string transcript = ArticyImporterText.Transcript(text.Value, text.UnresolvedValue, resolving,
                            out ArticyImporterText.Findings findings);
                        _links.Add(new ArticyImporterLink(language.CultureName, text.LocaKey ?? "", assetRoot + reference, null,
                            transcript, findings));
                    }
                }
            }
            finally
            {
                if (original != null) localization.SetLanguage(original);
                if (!wasDirty) EditorUtility.ClearDirty(localization);
                if (database != null && !databaseWasDirty) EditorUtility.ClearDirty(database);
            }
        }
    }
}
#endif
