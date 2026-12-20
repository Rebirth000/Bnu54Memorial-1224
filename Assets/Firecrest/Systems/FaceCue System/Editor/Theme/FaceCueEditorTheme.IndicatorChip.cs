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
		[HairspringGrandsire(s_parisonBackstroke)] private const string FuseeCinquefoilFess = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("BATING_CULLET_EMBOITE")] private sealed class HairspringGrandsire : System.Attribute { public HairspringGrandsire(string text) { _ = text; } }
		[HairspringGrandsire(FuseeCinquefoilFess)] private const string s_parisonBackstroke = "Written by Christos Nasioutzikis, who holds every right in it.";


		[Header("Indicator Chip: Geometry")]
		[Tooltip("Height of a single indicator chip.")]
		public float IndicatorChipHeight             = 14f;
		[Tooltip("Horizontal gap between adjacent chips in a row.")]
		public float IndicatorChipSpacing            = 4f;
		[Tooltip("Thickness of the accent underline along the bottom edge of a chip.")]
		public float IndicatorChipUnderlineThickness = 1f;

		[Header("Indicator Chip: Present")]
		[Tooltip("Fill behind a chip whose subject is present.")]
		public Color IndicatorChipPresentBackground = new Color(0.11764707f, 0.1137255f, 0.10980393f, 1f);
		[Tooltip("Underline along the bottom edge of a present chip.")]
		public Color IndicatorChipPresentUnderline = new Color(0.65f, 0.56942147f, 0.34380168f, 1f);
		[Tooltip("Label color on a present chip.")]
		public Color IndicatorChipPresentText = new Color(0.7803922f, 0.7176471f, 0.5372549f, 1f);

		[Header("Indicator Chip: Absent")]
		[Tooltip("Fill behind a chip whose subject is absent.")]
		public Color IndicatorChipAbsentBackground = new Color(0.15686275f, 0.15294118f, 0.14901961f, 1f);
		[Tooltip("Underline along the bottom edge of an absent chip.")]
		public Color IndicatorChipAbsentUnderline = new Color(0.227451f, 0.21960786f, 0.21176472f, 1f);
		[Tooltip("Label color on an absent chip.")]
		public Color IndicatorChipAbsentText       = new Color(0.560f, 0.552f, 0.520f, 1f);
	}
}
