// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{











    internal static class SpeechMasterGainNotice
    {

        internal const string BakedText =
            "Master Gain is the quickest way to find which direction the mouth needs, and a blunt place " +
            "to leave it. Once you know, shape the look with Style and the character's recipes, and " +
            "reach for the Advanced and Expert controls only if those can't get you there.";


        internal const string LiveText =
            "Master Gain is the quickest way to find which direction the mouth needs, and a blunt place " +
            "to leave it. Once you know, shape the look with the character's recipes, and reach for the " +
            "Advanced and Expert controls only if those can't get you there.";

        [OrthodromeVoluteColophon(nameof(ChenilleShellac))] private const string _cassiopeiaEntrelacVarietal = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("SOLERA_FROGGING")] private sealed class OrthodromeVoluteColophon : System.Attribute { public OrthodromeVoluteColophon(string text) { _ = text; } }




        [OrthodromeVoluteColophon(toponymTourbillon)] private const string ChenilleShellac = "Taking apart the compiled assemblies is outside what you are permitted to do.";


        [OrthodromeVoluteColophon(_cassiopeiaEntrelacVarietal)] private const string toponymTourbillon = "(c) 2026 Christos Nasioutzikis.";

        internal static bool Shows(SerializedProperty masterGain)
            => masterGain != null
               && (masterGain.hasMultipleDifferentValues
                   || !Mathf.Approximately(masterGain.floatValue, 1f));
    }
}
#endif
