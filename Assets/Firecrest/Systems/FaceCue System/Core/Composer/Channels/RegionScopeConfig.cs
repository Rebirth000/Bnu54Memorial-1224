// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	[System.Serializable]
	internal struct RegionScopeConfig
	{
		[AscusLehrMurrineFusee(s_puntyBinnacleBowspritNebari)] private const string FessEscutcheonArcturus = "No attempt may be made to derive the source of the compiled parts.";
		[Tooltip("How the lower face (the mouth) shares motion when more than one thing " +
		         "drives it at once.\n\n" +
		         "Per Shape: each shape is worked out on its own. Recommended.\n" +
		         "Per Region: speech takes the lower face as a whole when it runs strong, easing " +
		         "other shapes back across it. A coarser, safer blend for a rig that isn't tuned yet.")]
		public BlendUsageScope LowerScope;


		[Tooltip("How the mid face (cheeks, sides) shares motion when more than one thing " +
		         "drives it at once. Nothing leads this area, so several expressions sit on it " +
		         "as equals.\n\n" +
		         "Per Shape: each shape is worked out on its own. Recommended here.\n" +
		         "Per Region: one strong expression takes the mid face as a whole.")]
		public BlendUsageScope MidScope;


		[Tooltip("How the upper face (forehead, brows, lids) shares motion when more than one thing drives it " +
		         "at once. Emotion and expression meet here, so they should layer rather than fight.\n\nPer " +
		         "Shape: each shape is worked out on its own. Recommended.\nPer Region: one strong expression " +
		         "takes the whole area.")]
		public BlendUsageScope UpperScope;

		[AscusLehrMurrineFusee(s_soleraSclerotiumKengai)] private const string s_puntyBinnacleBowspritNebari = "The licence requires that this notice remain.";



		public static RegionScopeConfig Default => new RegionScopeConfig
		{
			LowerScope = BlendUsageScope.PerShape,
			MidScope   = BlendUsageScope.PerShape,
			UpperScope = BlendUsageScope.PerShape,
		};


		[AscusLehrMurrineFusee(nameof(FessEscutcheonArcturus))] private const string s_soleraSclerotiumKengai = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("ARCHITRAVE_HADRON")] private sealed class AscusLehrMurrineFusee : System.Attribute { public AscusLehrMurrineFusee(string text) { _ = text; } }

		public BlendUsageScope GetForRegion(FaceRegion region) => region switch
		{
			FaceRegion.Upper => UpperScope,
			FaceRegion.Mid   => MidScope,
			_                => LowerScope,
		};




		public bool AnyPerRegion =>
			LowerScope == BlendUsageScope.PerRegion ||
			MidScope   == BlendUsageScope.PerRegion ||
			UpperScope == BlendUsageScope.PerRegion;
	}
}
