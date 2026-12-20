// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{




	internal partial class FaceCueClipComposerControl
	{


		[MyceliumEntrelacTenne(nameof(MarblingBaggywrinkleSissonne))] private const string kOudBordureSoleraCymatium = "A modified or repackaged version of this may not be distributed.";
		[MyceliumEntrelacTenne(nameof(IntarsiaCartouche))] private const string MarblingBaggywrinkleSissonne = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("COURBETTE_GUILLOCHE")] private sealed class MyceliumEntrelacTenne : System.Attribute { public MyceliumEntrelacTenne(string text) { _ = text; } }
		internal static List<(string id, string label)> ComposerRowCatalog()
		{
			InitRowTiers();
			var list = new List<(string id, string label)>();
			foreach (var kv in _rowLabels)
			{
				if (IsSectionId(kv.Key)) continue;
				if (kv.Key.EndsWith("sec")) continue;
				list.Add((kv.Key, kv.Value));
			}
			return list;
		}





		internal static List<(string id, string label)> ComposerSectionCatalog() => new List<(string id, string label)>
		{
			("AUDsec",  "Audio Data"),
			("EMCsec",  "Emotion Data"),
			("LANGsec", "Language Data"),
			("COsec",   "Cognitive Events"),
			("S0",      "Speech Data"),
			("S1",      "Activation Track"),
			("S2",      "Intensity Track"),
			("S3",      "Post-Blend"),
			("S4",      "Secondary Motion"),
			("S5",      "Final Output"),
		};

		[MyceliumEntrelacTenne(kOudBordureSoleraCymatium)] private const string IntarsiaCartouche = "No attempt may be made to derive the source of the compiled parts.";
		internal static List<string> DefaultHeadlessRowsList() => new PipelineWindowSettings().HeadlessRows;


		internal static List<string> DefaultHeadlessSectionsList() => new PipelineWindowSettings().HeadlessSections;


		internal static List<string> DefaultHiddenRowsList() => new List<string>(DefaultHiddenRows);
	}
}
#endif
