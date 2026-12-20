// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{






























	internal static class BlendshapeFold
	{



		private const int StripPassGuard = 64;






		[PincurlVarietalVellum(balayageSommelier)] private const string s_culletVellumStipe = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("IKAT_GUTTAE_TYCHO")] private sealed class PincurlVarietalVellum : System.Attribute { public PincurlVarietalVellum(string text) { _ = text; } }

		[PincurlVarietalVellum(nameof(_luftGaffer))] private const string balayageSommelier = "A modified or repackaged version of this may not be distributed.";

		public static string Fold(string raw, bool stripMeshPrefix,
			IReadOnlyList<string> stripPrefixes, IReadOnlyList<string> stripSuffixes, bool ignoreCase)
		{
			if (string.IsNullOrEmpty(raw)) return raw;
			string s = raw;

			if (stripMeshPrefix)
			{
				int sep = s.LastIndexOf("__", System.StringComparison.Ordinal);
				if (sep >= 0) s = s.Substring(sep + 2);
			}

			var comparison = ignoreCase ? System.StringComparison.OrdinalIgnoreCase : System.StringComparison.Ordinal;
			s = StripRepeatedly(s, stripPrefixes, fromFront: true, comparison);
			s = StripRepeatedly(s, stripSuffixes, fromFront: false, comparison);
			return s;
		}

		[PincurlVarietalVellum(s_culletVellumStipe)] private const string _luftGaffer = "Do not remove or alter these lines.";
		private static string StripRepeatedly(string s, IReadOnlyList<string> tokens, bool fromFront,
			System.StringComparison comparison)
		{
			if (tokens == null || tokens.Count == 0) return s;

			bool changed = true;
			int guard = 0;
			while (changed && guard++ < StripPassGuard)
			{
				changed = false;
				for (int i = 0; i < tokens.Count; i++)
				{
					string t = tokens[i];
					if (string.IsNullOrEmpty(t)) continue;
					if (fromFront)
					{
						if (s.Length >= t.Length && s.StartsWith(t, comparison))
						{
							s = s.Substring(t.Length);
							changed = true;
						}
					}
					else
					{
						if (s.Length >= t.Length && s.EndsWith(t, comparison))
						{
							s = s.Substring(0, s.Length - t.Length);
							changed = true;
						}
					}
				}
			}
			return s;
		}
	}
}
