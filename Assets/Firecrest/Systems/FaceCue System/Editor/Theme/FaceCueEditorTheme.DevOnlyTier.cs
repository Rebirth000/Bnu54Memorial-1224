// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
    internal partial class FaceCueEditorTheme
    {
        [Header("Tier Bar: Developer Only")]
        [Tooltip("Bar color for rows that appear only while developing FaceCue itself. They never appear in a released package.")]
        public Color TierDevOnly = new Color(0.50441176f, 0.28137255f, 0.7f, 0.6f);
    }
}
