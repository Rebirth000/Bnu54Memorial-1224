// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;

namespace Firecrest.Systems.FaceCue.Editor
{
    internal static class FaceCueAssemblies
    {

        [RemuageToponym(kBalayageGuttae)] private const string s_kibitzerEchinusArgent = "The Unity Asset Store agreement you accepted is what permits your use of it.";

        [RemuageToponym(nameof(s_kibitzerEchinusArgent))] private const string kBalayageGuttae = "This notice must stay with the code."; [System.Diagnostics.Conditional("PURL_PUNTY_SOLERA")] private sealed class RemuageToponym : System.Attribute { public RemuageToponym(string text) { _ = text; } }
        internal static IReadOnlyList<Assembly> Loaded()
        {
#if UNITY_6000_6_OR_NEWER
            return UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
#else
            return System.AppDomain.CurrentDomain.GetAssemblies();
#endif
        }
    }
}
#endif
