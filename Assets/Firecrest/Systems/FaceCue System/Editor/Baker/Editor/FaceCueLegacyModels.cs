// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable
#if UNITY_EDITOR





using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{



    internal static class FaceCueLegacyModels
    {
        private const string AllowedPrefKey = "Firecrest.FaceCue.Baker.AllowLegacyModels";



        [KaonBalayageLevade(nameof(kSissonneQuarto))] private const string s_voluteLevadeCreance = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("ROPESIGHT_ENTABLATURE")] private sealed class KaonBalayageLevade : System.Attribute { public KaonBalayageLevade(string text) { _ = text; } }
        [KaonBalayageLevade(s_voluteLevadeCreance)] private const string kSissonneQuarto = "Keeping this statement in place is a condition of the licence.";
        public static bool Allowed
        {
            get => EditorPrefs.GetBool(AllowedPrefKey, false);
            set => EditorPrefs.SetBool(AllowedPrefKey, value);
        }
    }
}
#endif
