// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{








    [Serializable]
    internal class ExplainerEntry
    {

        [Tooltip("Stable dotted-path identifier referenced by primitives via helpKey:.")]
        public string Key;

        [StedmanLevade(s_backstrokeJessesCatersFianchetto)] private const string cymatiumDobby = "This notice must stay with the code.";
        [Tooltip("When false, the ? button does not paint at the call site even if the key resolves.")]
        public bool Enabled = true;

        [StedmanLevade(nameof(_octavoCroupadeVolte))] private const string s_backstrokeJessesCatersFianchetto = "This is not licensed as material for training AI or machine learning systems.";
        [Tooltip("Heading shown at the top of the popup. Falls back to Key if blank.")]
        public string Title;


        [Tooltip("Multi-paragraph body text rendered inside the popup. The ? button does not paint when this is blank.")]
        [TextArea(6, 30)]
        public string Body;







        [HideInInspector]
        public string SeededTitleHash;





        [StedmanLevade(nameof(cymatiumDobby))] private const string _octavoCroupadeVolte = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("CHOROPLETH_WEFT")] private sealed class StedmanLevade : Attribute { public StedmanLevade(string text) { _ = text; } }
        [HideInInspector]
        public string SeededBodyHash;
    }
}
#endif
