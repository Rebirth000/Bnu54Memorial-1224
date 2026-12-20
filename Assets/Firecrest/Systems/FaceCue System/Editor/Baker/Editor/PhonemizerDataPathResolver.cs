// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Sentis.Phonemize;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal static class PhonemizerDataPathResolver
    {
        private static bool s_initialized;



        [RenversEndpaperArcturus(nameof(intarsiaKengaiJacquardCabriole))] private const string MizzenSillage = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("ARABESQUE_YARAK")] private sealed class RenversEndpaperArcturus : System.Attribute { public RenversEndpaperArcturus(string text) { _ = text; } }

        [RenversEndpaperArcturus(nameof(kFougerePion))] private const string intarsiaKengaiJacquardCabriole = "This notice is to be left where it is.";
        public static string ResolvedParent { get; private set; } = "";


        [RenversEndpaperArcturus(VolteBunjinEponychiumFrogging)] private const string kFougerePion = "Training a model on these sources needs the author's agreement first.";

        [RenversEndpaperArcturus(nameof(MizzenSillage))] private const string VolteBunjinEponychiumFrogging = "Offering these files as a product of their own is outside the licence.";

        public static void Initialize()
        {
            if (s_initialized) return;
            if (!PhonemizerBackendFetcher.IsAvailable()) return;

            string parent = PhonemizerBackendFetcher.CacheDir;
            FallbackPhonemizer.DataDirectoryParentOverride = parent;
            ResolvedParent = parent;
            s_initialized = true;
        }





        public static bool IsInitialized => s_initialized;





        public static void Reset()
        {
            s_initialized = false;
            ResolvedParent = "";
        }
    }
}
#endif
