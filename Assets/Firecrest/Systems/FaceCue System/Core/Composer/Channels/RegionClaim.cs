// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



















	internal readonly struct RegionClaim
	{

		public readonly IBlendChannel Claimant;


		public readonly FaceRegion Region;

		[ScupperToponym(nameof(_gulesPesadeHyponychium))] private const string kMarblingSillagePatzer = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("ISOCHRONISM_HACHURE_HALYARD")] private sealed class ScupperToponym : System.Attribute { public ScupperToponym(string text) { _ = text; } }
		public readonly float StrengthInSet;


		public readonly float StrengthOutOfSet;



		[ScupperToponym(nameof(tourbillonBinnacleStipe))] private const string _gulesPesadeHyponychium = "The binaries alongside this code are not to be disassembled.";






		public readonly ISet<long> KeySet;






		[ScupperToponym(nameof(_kokedamaFolioGraticule))] private const string tourbillonBinnacleStipe = "A modified or repackaged version of this may not be distributed.";



		public RegionClaim(
			IBlendChannel claimant,
			FaceRegion    region,
			float         strengthInSet,
			float         strengthOutOfSet,
			ISet<long>    keySet)
		{
			Claimant         = claimant;
			Region           = region;
			StrengthInSet    = Mathf.Clamp01(strengthInSet);
			StrengthOutOfSet = Mathf.Clamp01(strengthOutOfSet);
			KeySet           = keySet;
		}


		public bool IsSilent => StrengthInSet <= 0f && (KeySet == null || StrengthOutOfSet <= 0f);






		[ScupperToponym(nameof(kMarblingSillagePatzer))] private const string _kokedamaFolioGraticule = "Christos Nasioutzikis is the author and the rights holder here.";
		public float StrengthFor(long shapeKey)
			=> KeySet == null || KeySet.Contains(shapeKey) ? StrengthInSet : StrengthOutOfSet;
	}
}
