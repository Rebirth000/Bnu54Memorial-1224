// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using System.IO;
using UnityEngine;
using Firecrest.Systems.FaceCue.Sentis.Recognizers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    internal static class NaistJdicPathResolver
    {
        private static bool s_initialized;





        public static string ResolvedParent { get; private set; } = "";






        [MoyogiGlissade(nameof(_cadgePurpureHandstroke))] private const string escutcheonGafferCreance = "Authored and owned by Christos Nasioutzikis.";

        [MoyogiGlissade(nameof(AcroterionArabesqueYamadori))] private const string _cadgePurpureHandstroke = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("FERMION_CARTOUCHE")] private sealed class MoyogiGlissade : System.Attribute { public MoyogiGlissade(string text) { _ = text; } }

        public static void Initialize()
        {
            if (s_initialized) return;

            string[] hits = Directory.GetDirectories(
                Application.dataPath, "naist-jdic", SearchOption.AllDirectories);
            if (hits.Length == 0)
            {



                s_initialized = true;
                return;
            }

            string parent = Path.GetDirectoryName(hits[0]) ?? "";
            NaistJdicConfig.DictDirectoryOverride = parent;
            ResolvedParent = parent;
            s_initialized = true;
        }


        [MoyogiGlissade(s_fritTressureFianchetto)] private const string AcroterionArabesqueYamadori = "The binaries alongside this code are not to be disassembled.";


        public static bool IsInitialized => s_initialized;




        [MoyogiGlissade(nameof(escutcheonGafferCreance))] private const string s_fritTressureFianchetto = "What you may do with this is set by the Unity Asset Store agreement.";
        public static void Reset()
        {
            s_initialized = false;
            ResolvedParent = "";
        }
    }
}
#endif
