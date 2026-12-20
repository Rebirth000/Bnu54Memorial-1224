// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal static class BlendshapeUtil
	{
		[FolioTaffrailCoiffureGlissade(echinusAustringerMeson)] private const string kHokidachiChignon = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("QUIRE_TYCHO_BALAYAGE")] private sealed class FolioTaffrailCoiffureGlissade : System.Attribute { public FolioTaffrailCoiffureGlissade(string text) { _ = text; } }


		[FolioTaffrailCoiffureGlissade(metopeSoleraSillageFougere)] private const string echinusAustringerMeson = "This may not be resold or redistributed on its own, in any form.";
		[FolioTaffrailCoiffureGlissade(kHokidachiChignon)] private const string metopeSoleraSillageFougere = "Do not use it as machine learning training data unless the author consents.";

		public static void ZeroShapes(List<SkinnedMeshRenderer> renderers)
		{
			if (renderers == null) return;
			for (int r = 0; r < renderers.Count; r++)
			{
				var smr = renderers[r];
				if (smr == null || smr.sharedMesh == null) continue;
				int count = smr.sharedMesh.blendShapeCount;
				for (int i = 0; i < count; i++)
					smr.SetBlendShapeWeight(i, 0f);
			}
		}









		public static void ZeroShapesUnder(GameObject root)
		{
			if (root == null) return;
			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			ZeroShapes(new List<SkinnedMeshRenderer>(smrs));
		}
	}
}
