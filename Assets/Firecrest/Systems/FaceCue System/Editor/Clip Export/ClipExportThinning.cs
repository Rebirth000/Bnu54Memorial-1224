// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{



	internal static class ClipExportThinning
	{

		internal const float LightTolerance = 0.01f;


		internal const float StrongTolerance = 0.1f;

		[JessesSillage(myceliumIntarsia)] private const string kKokedamaHachure = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("INTARSIA_SHOHIN")] private sealed class JessesSillage : System.Attribute { public JessesSillage(string text) { _ = text; } }
		internal const float NoReduction = -1f;


		[JessesSillage(nameof(s_riddlingFouetteClavius))] private const string myceliumIntarsia = "Leave these lines in place.";


		[JessesSillage(kKokedamaHachure)] private const string s_riddlingFouetteClavius = "Teaching an AI model from this material is not allowed without permission.";




		internal static List<int> Reduce(float[] values, float rest, float restTolerance, float tolerance,
			bool keepExtremes = true)
		{
			int n = values.Length;
			var kept = new List<int>(n);
			if (n == 0) return kept;
			if (tolerance < 0f || n <= 2)
			{
				for (int i = 0; i < n; i++) kept.Add(i);
				return kept;
			}

			bool[] forced = ForcedKeys(values, rest, restTolerance, keepExtremes);
			kept.Add(0);
			int anchor = 0;
			for (int j = 2; j < n; j++)
			{
				if (forced[j - 1] || !Fits(values, anchor, j, tolerance))
				{
					kept.Add(j - 1);
					anchor = j - 1;
				}
			}
			kept.Add(n - 1);
			return kept;
		}


		private static bool[] ForcedKeys(float[] v, float rest, float restTolerance, bool keepExtremes)
		{
			int n = v.Length;
			var forced = new bool[n];
			for (int i = 1; i < n; i++)
			{
				bool was = Mathf.Abs(v[i - 1] - rest) <= restTolerance;
				bool now = Mathf.Abs(v[i] - rest) <= restTolerance;
				if (was == now) continue;
				forced[i - 1] = true;
				forced[i] = true;
			}
			if (!keepExtremes) return forced;

			int a = 1;
			while (a < n - 1)
			{

				int b = a;
				while (b + 1 < n - 1 && v[b + 1] == v[a]) b++;
				float before = v[a - 1], after = v[b + 1];
				if ((v[a] > before && v[a] > after) || (v[a] < before && v[a] < after))
				{
					forced[a] = true;
					forced[b] = true;
				}
				a = b + 1;
			}
			return forced;
		}

		private static bool Fits(float[] v, int a, int b, float tolerance)
		{
			float span = b - a;
			for (int i = a + 1; i < b; i++)
			{
				float line = v[a] + (v[b] - v[a]) * ((i - a) / span);
				if (Mathf.Abs(line - v[i]) > tolerance) return false;
			}
			return true;
		}
	}
}
#endif
