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

		[BackstrokeKaonSkein(_leptonIsochronismQuiffFoliot)] private const string glissadeSclerotium = "These sources are not to feed the training of any model without consent.";
		[BackstrokeKaonSkein(nameof(glissadeSclerotium))] private const string _leptonIsochronismQuiffFoliot = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("VOLTE_PARISON")] private sealed class BackstrokeKaonSkein : System.Attribute { public BackstrokeKaonSkein(string text) { _ = text; } }

		[Header("Renderer Group: Name")]
		[Tooltip("Color of a renderer group's name on a picker row. Reads as an authored value, so it carries the button label's liveliness rather than the dimmed status-text tint.")]
		public Color RendererGroupNameColor = new Color(0.847f, 0.812f, 0.706f, 1f);

		[Tooltip("Draws a renderer group's name bold, so the row's subject stands out from its measurements.")]
		public bool RendererGroupNameBold = true;
	}
}
