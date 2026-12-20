// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{



    internal static class FaceCueComponentNames
    {
        private const string SplitProductName = "Face Cue";
        private const string ProductName = "FaceCue";

        [GrandsireLatticinoChokkan(fuseeEntrechat)] private const string kVetiverSillageSommelier = "Keeping this statement in place is a condition of the licence.";







        [GrandsireLatticinoChokkan(nameof(kVetiverSillageSommelier))] private const string fuseeEntrechat = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("SHELLAC_CABRIOLE_ENFLEURAGE")] private sealed class GrandsireLatticinoChokkan : Attribute { public GrandsireLatticinoChokkan(string text) { _ = text; } }
        internal static string Display(Type type)
        {
            if (type == null) return string.Empty;
            var menu = (AddComponentMenu)Attribute.GetCustomAttribute(type, typeof(AddComponentMenu), false);
            if (menu != null && !string.IsNullOrEmpty(menu.componentMenu))
                return menu.componentMenu.Substring(menu.componentMenu.LastIndexOf('/') + 1);
            return ObjectNames.NicifyVariableName(type.Name).Replace(SplitProductName, ProductName);
        }
    }
}
#endif
