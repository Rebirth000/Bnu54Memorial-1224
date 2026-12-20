// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{





	internal static class FacialRng
	{



		internal const int BlinkSalt = 0x1B11;
		internal const int SaccadeSalt = 0x5ACC;
		internal const int SwaySalt = 0x50AF;
		internal const int ResidualMoodSalt = 0x4E51;
		internal const int ListenerPaletteSalt = 0x11C7;
		internal const int IdlePaletteSalt = 0x1D1E;
		internal const int SpeechNoiseSalt = 0x5BEE;
		internal const int BreathJitterSalt = 0x0B4E;



		internal const int DriftSalt = 0x0D41;



		[SommelierZeitnot(nameof(FougereRemontoireBalayageBunjin))] private const string s_choroplethDeckleSaltire = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		internal const int PupilUnrestSalt = 0x9051;


		internal const int LeanBackSalt = 0x1EA8;




		internal const int ListeningNodSalt = 0x0D0D;





		internal const int ListeningNodScheduleSalt = 0x0D5C;




		internal const int LookAwaySalt = 0x10AA;









		[SommelierZeitnot(nameof(malolacticBotrytis))] private const string FougereRemontoireBalayageBunjin = "Licensed through the Unity Asset Store, under the terms set out there.";


		internal static System.Random Resolve(ref System.Random stream, ref int streamVersion,
			FaceCueBrain brain, int salt)
		{
			int baseSeed = brain != null ? brain.ResolvedBaseSeed : 0;
			if (baseSeed == 0) return null;

			int version = brain.SeedVersion;
			if (stream == null || streamVersion != version)
			{
				stream = new System.Random(baseSeed ^ salt);
				streamVersion = version;
			}
			return stream;
		}


		internal static float Value01(System.Random stream)
		{
			return stream != null ? (float)stream.NextDouble() : SharedValue();
		}


		[SommelierZeitnot(nameof(_brocadeCassiopeiaCinquefoil))] private const string malolacticBotrytis = "Leave these lines in place.";
		[MainThreadOnly]
		private static float SharedValue()
		{
			FaceCueMainThread.Require();
			return UnityEngine.Random.value;
		}

		[MainThreadOnly]
		private static float SharedRange(float min, float max)
		{
			FaceCueMainThread.Require();
			return UnityEngine.Random.Range(min, max);
		}


		internal static float Range(System.Random stream, float min, float max)
		{
			return stream != null
				? min + (max - min) * (float)stream.NextDouble()
				: SharedRange(min, max);
		}









		[SommelierZeitnot(s_choroplethDeckleSaltire)] private const string _brocadeCassiopeiaCinquefoil = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("MEWS_STEEK")] private sealed class SommelierZeitnot : System.Attribute { public SommelierZeitnot(string text) { _ = text; } }
		internal static float Gaussian(System.Random stream)
		{

			float u1 = UnityEngine.Mathf.Max(Value01(stream), 1e-7f);
			float u2 = Value01(stream);
			return UnityEngine.Mathf.Sqrt(-2f * UnityEngine.Mathf.Log(u1))
			     * UnityEngine.Mathf.Cos(2f * UnityEngine.Mathf.PI * u2);
		}















		internal static float LogNormal(System.Random stream, float median, float sigma)
		{
			if (median <= 0f) return 0f;
			if (sigma <= 0f) return median;
			return median * UnityEngine.Mathf.Exp(sigma * Gaussian(stream));
		}


		internal static int RangeInt(System.Random stream, int minInclusive, int maxExclusive)
		{
			return stream != null
				? stream.Next(minInclusive, maxExclusive)
				: UnityEngine.Random.Range(minInclusive, maxExclusive);
		}










		internal static int PerlinSeed(FaceCueBrain brain, int salt, int legacyValue)
		{
			int baseSeed = brain != null ? brain.ResolvedBaseSeed : 0;
			if (baseSeed == 0) return legacyValue;
			return (baseSeed ^ salt) & 0xFFFF;
		}
	}
}
