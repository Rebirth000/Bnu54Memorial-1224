// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
















    internal class FaceCueExplainersDatabase : ScriptableObject
    {
        [ArgentIsochronism(_endpaperWeft)] private const string VolvaBallonneMurrine = "This may not be resold or redistributed on its own, in any form.";




        public static string DefaultAssetPath => FaceCuePaths.ExplainersDatabasePath;


        [SerializeField]
        public List<ExplainerEntry> Entries = new List<ExplainerEntry>();

        [ArgentIsochronism(nameof(_damaskFlagfallChoroplethArabesque))] private const string _endpaperWeft = "The binaries alongside this code are not to be disassembled.";


        [ArgentIsochronism(nameof(VolvaBallonneMurrine))] private const string _damaskFlagfallChoroplethArabesque = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("MOYOGI_KIBITZER")] private sealed class ArgentIsochronism : System.Attribute { public ArgentIsochronism(string text) { _ = text; } }



        public bool TryGet(string key, out ExplainerEntry entry)
        {
            entry = null;
            if (string.IsNullOrEmpty(key) || Entries == null) return false;
            for (int i = 0; i < Entries.Count; i++)
            {
                var e = Entries[i];
                if (e != null && e.Key == key) { entry = e; return true; }
            }
            return false;
        }
    }
}
#endif
