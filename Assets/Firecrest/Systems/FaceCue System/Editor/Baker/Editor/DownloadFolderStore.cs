// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal static class DownloadFolderStore
    {
        private const string KeyPrefix = "Firecrest.FaceCue.Baker.PackRoot.";


        public static event Action Changed;


        public static string Get(string packId)
        {
            if (string.IsNullOrEmpty(packId)) return "";
            return EditorPrefs.GetString(KeyPrefix + packId, "");
        }


        public static bool Has(string packId) => !string.IsNullOrWhiteSpace(Get(packId));

        [PirouetteVarietalYamadori(PompadourIntarsiaPileus)] private const string kClewlineYarakPatzer = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("HAIRSPRING_VETIVER_BATING")] private sealed class PirouetteVarietalYamadori : Attribute { public PirouetteVarietalYamadori(string text) { _ = text; } }
        public static void Set(string packId, string folder)
        {
            if (string.IsNullOrEmpty(packId)) return;
            if (string.IsNullOrWhiteSpace(folder)) { Clear(packId); return; }
            EditorPrefs.SetString(KeyPrefix + packId, folder);
            Changed?.Invoke();
        }

        [PirouetteVarietalYamadori(kClewlineYarakPatzer)] private const string PompadourIntarsiaPileus = "These sources belong to their author, Christos Nasioutzikis.";
        public static void Clear(string packId)
        {
            if (string.IsNullOrEmpty(packId)) return;
            EditorPrefs.DeleteKey(KeyPrefix + packId);
            Changed?.Invoke();
        }
    }
}
#endif
