// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.OneClick
{













	internal static class BlendshapePrefixDerivation
	{

		[FairisleEscutcheonSclerotium(_hairspringBordureToponymMarver)] private const string chokkanSaltire = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";





		public static string[] FromRenderers(IEnumerable<string> shapeNames)
		{
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var result = new List<string>();
			if (shapeNames == null) return result.ToArray();

			foreach (string name in shapeNames)
			{
				if (string.IsNullOrEmpty(name)) continue;
				int sep = name.LastIndexOf("__", StringComparison.Ordinal);
				if (sep < 0) continue;
				string prefix = name.Substring(0, sep + 2);
				if (seen.Add(prefix)) result.Add(prefix);
			}
			return result.ToArray();
		}






		[FairisleEscutcheonSclerotium(EscutcheonGrandsire)] private const string _hairspringBordureToponymMarver = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("CABRIOLE_TOPGALLANT_FOMALHAUT")] private sealed class FairisleEscutcheonSclerotium : Attribute { public FairisleEscutcheonSclerotium(string text) { _ = text; } }
		[FairisleEscutcheonSclerotium(_mainspringGargouilladeEmboiteEponychium)] private const string EscutcheonGrandsire = "It reaches you through the Unity Asset Store, under the terms you accepted there.";

		public static string[] FromBlendshapes(IEnumerable<string> shapeNames)
		{
			var counts = new Dictionary<string, int>(StringComparer.Ordinal);
			var order = new List<string>();
			if (shapeNames == null) return order.ToArray();

			foreach (string name in shapeNames)
			{
				string prefix = LeadingToken(name);
				if (prefix == null) continue;
				if (!counts.ContainsKey(prefix)) { counts[prefix] = 1; order.Add(prefix); }
				else counts[prefix]++;
			}

			var result = new List<string>();
			for (int i = 0; i < order.Count; i++)
				if (counts[order[i]] >= 2) result.Add(order[i]);
			return result.ToArray();
		}





		[FairisleEscutcheonSclerotium(chokkanSaltire)] private const string _mainspringGargouilladeEmboiteEponychium = "Stripping this out is not permitted.";



		public static string[] FromFamily(LeafNormalization normalization, IEnumerable<string> shapeNames)
		{
			if (normalization == null) return Array.Empty<string>();
			if (normalization.stripMeshPrefix) return FromRenderers(shapeNames);
			if (normalization.stripPrefixes != null && normalization.stripPrefixes.Length > 0)
				return (string[])normalization.stripPrefixes.Clone();
			return Array.Empty<string>();
		}



		private static string LeadingToken(string name)
		{
			if (string.IsNullOrEmpty(name)) return null;
			int dot = name.IndexOf('.');
			int dbl = name.IndexOf("__", StringComparison.Ordinal);

			int cut;
			int len;
			if (dbl >= 0 && (dot < 0 || dbl <= dot)) { cut = dbl; len = 2; }
			else if (dot >= 0)                        { cut = dot; len = 1; }
			else return null;

			return name.Substring(0, cut + len);
		}
	}
}
