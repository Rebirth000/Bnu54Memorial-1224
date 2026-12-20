// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable






#if UNITY_EDITOR && FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using System.IO;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
    internal static class NaninovelVoiceNamesBuildPass
    {


        internal static int Write()
        {
            string? dir = FaceCuePaths.CanonicalResourcesDir;
            if (string.IsNullOrEmpty(dir)) return -1;
            string path = dir + "/" + FaceCueNaninovelVoiceNames.FileName;

            var reader = new NaninovelProjectReader();
            var registrations = new List<KeyValuePair<string, string>>();
            reader.CollectRegistrations(registrations);
            Collect(registrations, reader.VoicePrefix, reader.LocalizationPrefix, out string[] paths, out string[] names);

            if (AssetDatabase.LoadAssetAtPath<FaceCueNaninovelVoiceNames>(path) != null) AssetDatabase.DeleteAsset(path);
            EnsureFolder(dir!);
            var list = ScriptableObject.CreateInstance<FaceCueNaninovelVoiceNames>();
            list.SetContents(paths, names);
            AssetDatabase.CreateAsset(list, path);
            AssetDatabase.SaveAssets();
            return paths.Length;
        }


        internal static void Delete()
        {
            string? dir = FaceCuePaths.CanonicalResourcesDir;
            if (string.IsNullOrEmpty(dir)) return;
            string path = dir + "/" + FaceCueNaninovelVoiceNames.FileName;
            if (AssetDatabase.LoadAssetAtPath<FaceCueNaninovelVoiceNames>(path) != null) AssetDatabase.DeleteAsset(path);
        }










        internal static void Collect(IReadOnlyList<KeyValuePair<string, string>> registrations, string voicePrefix,
            string localizationPrefix, out string[] paths, out string[] names)
        {
            var rows = new List<KeyValuePair<string, string>>();
            for (int i = 0; i < registrations.Count; i++)
            {
                string fullPath = registrations[i].Key;
                if (!FaceCueNaninovelVoiceNames.TrySplit(fullPath, voicePrefix, localizationPrefix, out _, out _)) continue;
                string name = Path.GetFileNameWithoutExtension(registrations[i].Value);
                if (string.IsNullOrEmpty(name)) continue;
                rows.Add(new KeyValuePair<string, string>(fullPath, name));
            }
            rows.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));

            paths = new string[rows.Count];
            names = new string[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                paths[i] = rows[i].Key;
                names[i] = rows[i].Value;
            }
        }


        private static void EnsureFolder(string path)
        {
            if (string.IsNullOrEmpty(path) || AssetDatabase.IsValidFolder(path)) return;
            int split = path.LastIndexOf('/');
            if (split < 0) return;
            EnsureFolder(path.Substring(0, split));
            AssetDatabase.CreateFolder(path.Substring(0, split), Path.GetFileName(path));
        }
    }


    internal sealed class NaninovelVoiceNamesBuildTrigger : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {

        public int callbackOrder => 0;



        public void OnPreprocessBuild(BuildReport report)
        {
            NaninovelVoiceNamesBuildPass.Write();
        }



        public void OnPostprocessBuild(BuildReport report)
        {
            NaninovelVoiceNamesBuildPass.Delete();
        }
    }
}
#endif
