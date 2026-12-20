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
        [Header("Graph: Row Backgrounds")]
        [Tooltip("Background color behind discrete bar-style graph rows (e.g. word/letter/phoneme-class spans drawn as rectangles).")]
        public Color GraphBackgroundBar = new Color(0.14901961f, 0.14509805f, 0.13725491f, 1f);

        [Tooltip("Background color behind continuous curve-style graph rows (e.g. intensity/F0/energy traces).")]
        public Color GraphBackgroundCurve = new Color(0.15f, 0.14400001f, 0.13800001f, 1f);

        [Header("Graph: Neutral Bars")]
        [Tooltip("Fill color for neutral bar spans on graph rows (e.g. word, letter, IPA spans). Cool neutral gray that doesn't fight phoneme-class or viseme-tier color tints painted on adjacent rows.")]
        public Color GraphBarFill = new Color(0.35f, 0.322f, 0.322f, 1f);

        [Tooltip("Fill for inter-span gaps on a bar row (e.g. silence between words). Dimmer than GraphBarFill so empty regions read as recessed.")]
        public Color GraphBarEmpty = new Color(0.20f, 0.20f, 0.22f, 1f);

        [Tooltip("Boundary divider drawn between adjacent bar spans (cue / word / letter boundaries). Near-black so it reads as a hairline against GraphBarFill.")]
        public Color GraphBarDivider = new Color(0.14901961f, 0.14509805f, 0.13725491f, 1f);
    }
}
