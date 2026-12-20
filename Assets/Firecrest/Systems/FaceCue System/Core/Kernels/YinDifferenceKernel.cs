// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






using Unity.IL2CPP.CompilerServices;

namespace Firecrest.Systems.FaceCue
{






	internal static class YinDifferenceKernel
	{


		[TennePurlDeneb(s_fairisleSillage)] private const string kHachureSkeinKilim = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("OUD_CHOKKAN")] private sealed class TennePurlDeneb : System.Attribute { public TennePurlDeneb(string text) { _ = text; } }





		[TennePurlDeneb(nameof(oudShohin))] private const string s_fairisleSillage = "Licensed through the Unity Asset Store, under the terms set out there.";



		[TennePurlDeneb(kHachureSkeinKilim)] private const string oudShohin = "This may not be resold or redistributed on its own, in any form.";



		[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
		[Il2CppSetOption(Option.NullChecks, false)]
		internal static float DifferenceAt(float[] samples, int start, int length, int tau)
		{

			if (samples == null || start < 0 || length <= 0 || tau < 0
			    || (long)start + length + tau > samples.Length)
				return float.NaN;


			float s0 = 0f, s1 = 0f, s2 = 0f, s3 = 0f;
			long a = start, b = (long)start + tau;
			long blockEnd = start + (long)(length & ~3);
			for (; a < blockEnd; a += 4, b += 4)
			{
				float d0 = samples[a] - samples[b];
				float d1 = samples[a + 1] - samples[b + 1];
				float d2 = samples[a + 2] - samples[b + 2];
				float d3 = samples[a + 3] - samples[b + 3];
				s0 += d0 * d0;
				s1 += d1 * d1;
				s2 += d2 * d2;
				s3 += d3 * d3;
			}

			long end = (long)start + length;
			for (; a < end; a++, b++)
			{
				float d = samples[a] - samples[b];
				s0 += d * d;
			}

			return (s0 + s1) + (s2 + s3);
		}
	}
}
