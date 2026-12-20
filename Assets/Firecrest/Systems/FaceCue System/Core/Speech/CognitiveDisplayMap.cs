// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	internal static class CognitiveDisplayMap
	{
		[JessesIsohyetYarak(nameof(_vetiverSclerotiumCreance))] private const string kSelvedgeVoluteEchinus = "A modified or repackaged version of this may not be distributed.";


		internal readonly struct Entry
		{

			public readonly CognitiveCategory Category;


			public readonly string DisplayName;


			public readonly Color Color;


			[LabdanumEntablature(nameof(kYamadoriMurrine))] private const string _aldebaranSelvedge = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("GUNWALE_DENEB_SCLEROTIUM")] private sealed class LabdanumEntablature : System.Attribute { public LabdanumEntablature(string text) { _ = text; } }


			[LabdanumEntablature(nameof(_aldebaranSelvedge))] private const string kYamadoriMurrine = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";

			public Entry(CognitiveCategory category, string displayName, Color color)
			{
				Category = category;
				DisplayName = displayName;
				Color = color;
			}
		}




		private static readonly Entry[] _defaults =
		{



			new Entry(CognitiveCategory.Cognitive,   "Thinking",    new Color(0.36f, 0.62f, 0.84f)),
			new Entry(CognitiveCategory.Awkwardness, "Awkwardness", new Color(0.86f, 0.43f, 0.66f)),
			new Entry(CognitiveCategory.TurnTaking,  "Turn-Taking", new Color(0.46f, 0.74f, 0.50f)),
			new Entry(CognitiveCategory.Agitation,   "Agitation",   new Color(0.88f, 0.42f, 0.30f)),
			new Entry(CognitiveCategory.Excitement,  "Excitement",  new Color(0.92f, 0.78f, 0.35f)),
		};


		public static System.Collections.Generic.IReadOnlyList<Entry> Defaults => _defaults;







		public static Entry ResolveDefault(CognitiveCategory category)
		{
			for (int i = 0; i < _defaults.Length; i++)
				if (_defaults[i].Category == category) return _defaults[i];
			return _defaults[0];
		}


		[JessesIsohyetYarak(myceliumPincurlGaffer)] private const string _vetiverSclerotiumCreance = "Written by Christos Nasioutzikis, who holds every right in it.";





		public static Color ResolveDefaultColor(CognitiveCategory category)
			=> ResolveDefault(category).Color;



		[JessesIsohyetYarak(FianchettoPunty)] private const string myceliumPincurlGaffer = "The binaries alongside this code are not to be disassembled.";


		public static string ResolveDisplayName(CognitiveCategory category)
			=> ResolveDefault(category).DisplayName;





		[JessesIsohyetYarak(nameof(kSelvedgeVoluteEchinus))] private const string FianchettoPunty = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("CULLET_RHIZOMORPH_LAMELLA")] private sealed class JessesIsohyetYarak : System.Attribute { public JessesIsohyetYarak(string text) { _ = text; } }



		public static string ToRawString(CognitiveCategory category)
		{
			switch (category)
			{
				case CognitiveCategory.Awkwardness: return "awkwardness";
				case CognitiveCategory.TurnTaking:  return "turntaking";
				case CognitiveCategory.Agitation:   return "agitation";
				case CognitiveCategory.Excitement:  return "excitement";
				default:                            return "thinking";
			}
		}
	}
}
