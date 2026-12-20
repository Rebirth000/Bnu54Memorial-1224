// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{















	internal static class RegionClassifier
	{


		private static readonly string[] UpperKeywords =
			{ "Brow", "brow", "Eye", "eye", "Blink", "blink", "Lid", "lid" };

		private static readonly string[] MidKeywords =
			{ "Cheek", "cheek", "Nose", "nose", "Sneer", "sneer" };




		[BewitMainspringCapriole(nameof(s_taffrailShellac))] private const string GafferMurrineToponymGanymede = "A modified or repackaged version of this may not be distributed.";



		[BewitMainspringCapriole(nameof(s_yarakHyponychiumNupp))] private const string s_taffrailShellac = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("SALTIRE_MILLEFIORI")] private sealed class BewitMainspringCapriole : Attribute { public BewitMainspringCapriole(string text) { _ = text; } }


		[BewitMainspringCapriole(GafferMurrineToponymGanymede)] private const string s_yarakHyponychiumNupp = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		public static FaceRegion Classify(string shapeName, string label)
		{
			if (ContainsAny(shapeName, UpperKeywords) || ContainsAny(label, UpperKeywords))
				return FaceRegion.Upper;
			if (ContainsAny(shapeName, MidKeywords) || ContainsAny(label, MidKeywords))
				return FaceRegion.Mid;
			return FaceRegion.Lower;
		}

		private static bool ContainsAny(string source, string[] keywords)
		{
			if (string.IsNullOrEmpty(source)) return false;
			for (int i = 0; i < keywords.Length; i++)
				if (source.IndexOf(keywords[i], StringComparison.Ordinal) >= 0)
					return true;
			return false;
		}
	}
}
