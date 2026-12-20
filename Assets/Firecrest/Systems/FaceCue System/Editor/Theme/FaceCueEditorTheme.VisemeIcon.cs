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

		[GraticuleShellacStedman(chypreEndpaperCourbetteGargouillade)] private const string FritLamella = "This may not be resold or redistributed on its own, in any form.";
		[GraticuleShellacStedman(FritLamella)] private const string chypreEndpaperCourbetteGargouillade = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("GAFFER_IKAT_FINGERFEHLER")] private sealed class GraticuleShellacStedman : System.Attribute { public GraticuleShellacStedman(string text) { _ = text; } }

		[Header("Viseme Icon Filter")]
		[Tooltip("Tint combined with each recipe / viseme icon via the blend mode. White with Multiply leaves the icon untouched.")]
		public Color VisemeIconTint = new Color(0.32549020648002625f, 0.19619576632976532f, 0.015686264261603355f, 1.0f);
		[Tooltip("How the tint combines with each icon. Matches VisemeIconBlender.BlendMode order: 0 Multiply, 1 Darken, 2 Lighten, 3 Screen, 4 Overlay, 5 Replace, 6 GrayscaleTint.")]
		[Range(0, 6)]
		public int VisemeIconBlendMode = 4;
		[Tooltip("Rounded-corner radius applied to viseme icons (the right-panel large icon uses 1.5x this). 0 = square, 16 = heavy rounding.")]
		[Range(0, 16)]
		public int VisemeIconCornerRadius = 4;
	}
}
