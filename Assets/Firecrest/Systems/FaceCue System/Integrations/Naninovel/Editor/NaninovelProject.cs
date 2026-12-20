// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR && FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using global::Naninovel;
using AudioConfiguration = global::Naninovel.AudioConfiguration;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{

    internal interface INaninovelProject
    {

        string SourceLocale { get; }


        string VoicePrefix { get; }


        string LocalizationPrefix { get; }


        string TextPrefix { get; }


        char RecordSeparator { get; }


        IReadOnlyList<CustomVariablePredefine> PredefinedVariables { get; }


        void CollectLocales(ICollection<string> into);


        void CollectRegisteredPaths(string assetGuid, ICollection<string> into);


        Script? LoadScript(string scriptPath);


        string? LoadDocument(string resourcePath);


        CharacterMetadata? Character(string characterId);
    }


    internal sealed class NaninovelProjectReader : INaninovelProject
    {
        private readonly AudioConfiguration _audio;
        private readonly LocalizationConfiguration _localization;
        private readonly ManagedTextConfiguration _text;
        private readonly CustomVariablesConfiguration _variables;
        private readonly CharactersConfiguration _characters;

        internal NaninovelProjectReader()
        {
            _audio = Configuration.GetOrDefault<AudioConfiguration>();
            _localization = Configuration.GetOrDefault<LocalizationConfiguration>();
            _text = Configuration.GetOrDefault<ManagedTextConfiguration>();
            _variables = Configuration.GetOrDefault<CustomVariablesConfiguration>();
            _characters = Configuration.GetOrDefault<CharactersConfiguration>();
        }

        public string SourceLocale => _localization.SourceLocale ?? "";

        public string VoicePrefix => _audio.VoiceLoader.PathPrefix ?? AudioConfiguration.DefaultVoicePathPrefix;

        public string LocalizationPrefix =>
            _localization.Loader.PathPrefix ?? LocalizationConfiguration.DefaultLocalizationPathPrefix;

        public string TextPrefix => _text.Loader.PathPrefix ?? ManagedTextConfiguration.DefaultPathPrefix;

        public char RecordSeparator =>
            string.IsNullOrEmpty(_localization.RecordSeparator) ? '|' : _localization.RecordSeparator[0];

        public IReadOnlyList<CustomVariablePredefine> PredefinedVariables =>
            (IReadOnlyList<CustomVariablePredefine>?)_variables.PredefinedVariables ?? Array.Empty<CustomVariablePredefine>();

        public void CollectLocales(ICollection<string> into)
        {
            string prefix = LocalizationPrefix + "/";
            using (Assets.Rent(out List<Asset> assets))
            {
                foreach (Asset asset in assets) AddLocale(asset.FullPath, prefix, into);
            }
            foreach (string path in ProjectResourcePaths()) AddLocale(path, prefix, into);
        }

        public void CollectRegisteredPaths(string assetGuid, ICollection<string> into)
        {
            if (string.IsNullOrEmpty(assetGuid)) return;
            using (Assets.RentWithGuid(assetGuid, out List<Asset> assets))
            {
                foreach (Asset asset in assets) into.Add(asset.FullPath);
            }
        }


        internal void CollectRegistrations(ICollection<KeyValuePair<string, string>> into)
        {
            using (Assets.Rent(out List<Asset> assets))
            {
                foreach (Asset asset in assets)
                {
                    string assetPath = AssetDatabase.GUIDToAssetPath(asset.Guid);
                    if (!string.IsNullOrEmpty(asset.FullPath) && !string.IsNullOrEmpty(assetPath))
                        into.Add(new KeyValuePair<string, string>(asset.FullPath, assetPath));
                }
            }
        }

        public Script? LoadScript(string scriptPath)
        {
            string? guid = ScriptAssets.GetGuid(scriptPath);
            if (string.IsNullOrEmpty(guid)) return null;
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            return string.IsNullOrEmpty(assetPath) ? null : AssetDatabase.LoadAssetAtPath<Script>(assetPath);
        }


        public string? LoadDocument(string resourcePath)
        {
            Asset? registered = Assets.Get(resourcePath);
            if (registered != null)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(registered.Guid);
                TextAsset? asset = string.IsNullOrEmpty(assetPath) ? null : AssetDatabase.LoadAssetAtPath<TextAsset>(assetPath);
                if (asset != null) return asset.text;
            }
            TextAsset? local = Resources.Load<TextAsset>("Naninovel/" + resourcePath);
            return local != null ? local.text : null;
        }

        public CharacterMetadata? Character(string characterId)
        {
            if (string.IsNullOrEmpty(characterId) || !_characters.ActorMetadataMap.ContainsId(characterId)) return null;
            return _characters.GetMetadataOrDefault(characterId);
        }


        private static IReadOnlyList<string> ProjectResourcePaths()
        {
            ProjectResources resources = ProjectResources.Collect();
            var paths = new List<string>(resources.Paths);
            UnityEngine.Object.DestroyImmediate(resources);
            return paths;
        }

        private static void AddLocale(string fullPath, string prefix, ICollection<string> into)
        {
            if (string.IsNullOrEmpty(fullPath) || !fullPath.StartsWith(prefix, StringComparison.Ordinal)) return;
            int end = fullPath.IndexOf('/', prefix.Length);
            if (end <= prefix.Length) return;
            string locale = fullPath.Substring(prefix.Length, end - prefix.Length);
            if (!into.Contains(locale)) into.Add(locale);
        }
    }
}
#endif
