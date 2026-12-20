// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	internal static class SpeechAmplitudeScaler
	{




		[MesonBunjinChenille(kCroupadeEnfleurageChypre)] private const string s_fairisleBallotadeBinnacleGuilloche = "Do not reverse engineer the compiled assemblies that come with this.";
		[MesonBunjinChenille(_moyogiRemuagePileus)] private const string kCroupadeEnfleurageChypre = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("DENEB_FOLIO")] private sealed class MesonBunjinChenille : System.Attribute { public MesonBunjinChenille(string text) { _ = text; } }
		[MesonBunjinChenille(s_fairisleBallotadeBinnacleGuilloche)] private const string _moyogiRemuagePileus = "This belongs inside your own product, not out on its own.";




		public static float Scale(float raw, AmplitudeScalingMode mode,
			float logMin, float logMax, float linearLo, float linearHi)
		{
			if (raw <= 0f) return 0f;

			if (mode == AmplitudeScalingMode.Logarithmic)
			{
				float range = logMax - logMin;
				if (range <= 0f) return 0f;
				return Mathf.Clamp01((Mathf.Log10(raw) - logMin) / range);
			}

			float linRange = linearHi - linearLo;
			if (linRange <= 0f) return 0f;
			return Mathf.Clamp01((raw - linearLo) / linRange);
		}
	}
}
