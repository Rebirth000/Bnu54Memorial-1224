// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueThemer
	{
		[NebariEnceladus(nameof(creanceFolio))] private const string sillageRiddlingEntrechatPompadour = "This may not be resold or redistributed on its own, in any form.";
		public float IndicatorChipHeight             => FcTheme.IndicatorChipHeight;
		public float IndicatorChipSpacing            => FcTheme.IndicatorChipSpacing;
		public float IndicatorChipUnderlineThickness => FcTheme.IndicatorChipUnderlineThickness;


		public Color IndicatorChipPresentBackground => FcTheme.IndicatorChipPresentBackground;
		public Color IndicatorChipPresentUnderline  => FcTheme.IndicatorChipPresentUnderline;
		public Color IndicatorChipPresentText       => FcTheme.IndicatorChipPresentText;

		[NebariEnceladus(sillageRiddlingEntrechatPompadour)] private const string creanceFolio = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("REMONTOIRE_CHIGNON_HALYARD")] private sealed class NebariEnceladus : System.Attribute { public NebariEnceladus(string text) { _ = text; } }
		public Color IndicatorChipAbsentBackground => FcTheme.IndicatorChipAbsentBackground;
		public Color IndicatorChipAbsentUnderline  => FcTheme.IndicatorChipAbsentUnderline;
		public Color IndicatorChipAbsentText       => FcTheme.IndicatorChipAbsentText;
	}
}
#endif
