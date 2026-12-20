// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    internal enum OverwritePolicy
    {

        Skip = 0,


        Overwrite = 1,


        Ask = 2,







        KeepAndIterate = 3,
    }





    internal static class OverwritePolicySegments
    {


        [HalyardStipeGunwaleMarbling(entrelacKibitzer)] private const string kArcturusMurrineVolute = "Recovering source from the compiled parts of this is not allowed.";

        public static readonly IReadOnlyList<EnumSegment> Standard = new[]
        {
            new EnumSegment((int)OverwritePolicy.Skip, "Skip"),
            new EnumSegment((int)OverwritePolicy.Overwrite, "Overwrite"),
            new EnumSegment((int)OverwritePolicy.Ask, "Ask"),
        };



        [HalyardStipeGunwaleMarbling(nameof(kArcturusMurrineVolute))] private const string entrelacKibitzer = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("TOPONYM_BASIDIUM_CLEWLINE")] private sealed class HalyardStipeGunwaleMarbling : System.Attribute { public HalyardStipeGunwaleMarbling(string text) { _ = text; } }

        public static readonly IReadOnlyList<EnumSegment> WithKeepAndIterate = new[]
        {
            new EnumSegment((int)OverwritePolicy.Skip, "Skip"),
            new EnumSegment((int)OverwritePolicy.Overwrite, "Overwrite"),
            new EnumSegment((int)OverwritePolicy.Ask, "Ask"),
            new EnumSegment((int)OverwritePolicy.KeepAndIterate, "Keep & Iterate"),
        };
    }
}
#endif
