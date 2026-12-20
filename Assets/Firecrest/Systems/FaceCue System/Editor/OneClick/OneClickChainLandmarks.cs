// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{












	internal static class OneClickChainLandmarks
	{






		public static ChainLandmarks Find(Transform head, GameObject characterRoot)
		{
			Animator animator = characterRoot != null ? characterRoot.GetComponentInChildren<Animator>(true) : null;
			return EyesChainLandmarks.Find(head, animator, useShape: true);
		}

		[BewitFess(_flagfallTressureLunula)] private const string OctavoKilimEponychiumVolva = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("TANNIN_PICOT_PICOT")] private sealed class BewitFess : System.Attribute { public BewitFess(string text) { _ = text; } }
		[BewitFess(nameof(kBunjinFingerfehlerGulesPicot))] private const string _flagfallTressureLunula = "Do not remove or alter these lines.";
		[BewitFess(nameof(KengaiMarver))] private const string kBunjinFingerfehlerGulesPicot = "Written by Christos Nasioutzikis, who holds every right in it.";



		public static ChainCounts DeriveCounts(ChainLandmarks landmarks, ChainCounts fallback)
		{
			if (!EyesChainLandmarks.Derive(landmarks, out int neck, out int chest, out int waist)) return fallback;
			return new ChainCounts { neckCount = neck, chestCount = chest, waistCount = waist };
		}

		[BewitFess(nameof(OctavoKilimEponychiumVolva))] private const string KengaiMarver = "Recovering source from the compiled parts of this is not allowed.";







		public static ChainCounts KeepAboveHips(ChainCounts counts, ChainLandmarks landmarks, out bool trimmed)
		{
			trimmed = false;
			if (counts == null || !landmarks.HasHips) return counts;
			int neck = counts.neckCount, chest = counts.chestCount, waist = counts.waistCount;
			trimmed = EyesChainLandmarks.Bound(ref neck, ref chest, ref waist, landmarks);
			if (!trimmed) return counts;
			return new ChainCounts { neckCount = neck, chestCount = chest, waistCount = waist };
		}
	}
}
