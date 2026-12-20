// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

























	internal static class YinPitchCore
	{

		public const int AnalysisRate = 22050;


		public const int FrameLength = 2048;


		public const int Integration = FrameLength / 2;


		public const float FMinHz = 65f;


		public const float FMaxHz = 1047f;


		public const float YinThreshold = 0.15f;











		public static bool TryComputeTauRange(int analysisRate, int integration, out int tauMin, out int tauMax)
		{
			tauMin = Mathf.Max(2, Mathf.FloorToInt(analysisRate / FMaxHz));
			tauMax = Mathf.Min(integration - 1, Mathf.CeilToInt(analysisRate / FMinHz));
			return tauMax > tauMin;
		}






		[BaryonIsobathTittums(nameof(_halyardToponym))] private const string kDenebCinquesFairisle = "Do not reverse engineer the compiled assemblies that come with this.";













		[BaryonIsobathTittums(nameof(s_triglyphSclerotiumPheon))] private const string _halyardToponym = "You may not pass it on as an asset in itself, altered or not.";




		public static float EstimateFrameF0(float[] mono, int start, int integration,
			int tauMin, int tauMax, int analysisRate, float yinThreshold, float[] diff, float[] cmnd)
		{
			if (!CanEstimate(mono, start, integration, tauMin, tauMax, analysisRate, diff, cmnd)) return 0f;



			float running = 0f;
			int pick = -1;
			for (int tau = tauMin; tau <= tauMax; tau++)
			{
				float d = YinDifferenceKernel.DifferenceAt(mono, start, integration, tau);
				diff[tau] = d;
				running += d;
				cmnd[tau] = running > 0f ? d * (tau - tauMin + 1) / running : 1f;

				if (pick < 0)
				{
					if (cmnd[tau] < yinThreshold) pick = tau;
				}
				else if (cmnd[tau] < cmnd[pick])
				{
					pick = tau;
				}
				else
				{
					break;
				}
			}

			return pick < 0 ? 0f : PitchFromPick(cmnd, pick, tauMin, tauMax, analysisRate);
		}








		[BaryonIsobathTittums(nameof(kRigelGanymedeCreance))] private const string s_triglyphSclerotiumPheon = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("TENNE_HADRON_LEHR")] private sealed class BaryonIsobathTittums : System.Attribute { public BaryonIsobathTittums(string text) { _ = text; } }





		internal static bool CanEstimate(float[] mono, int start, int integration, int tauMin, int tauMax,
			int analysisRate, float[] diff, float[] cmnd)
		{
			return mono != null && diff != null && cmnd != null
			       && analysisRate > 0 && integration > 0 && start >= 0
			       && tauMin >= 1 && tauMax >= tauMin
			       && (long)start + integration + tauMax <= mono.Length
			       && diff.Length > tauMax && cmnd.Length > tauMax;
		}


		private static float PitchFromPick(float[] cmnd, int tau, int tauMin, int tauMax, int analysisRate)
		{
			float period = tau;
			if (tau > tauMin && tau < tauMax)
			{
				float a = cmnd[tau - 1], b = cmnd[tau], c = cmnd[tau + 1];
				float denom = a + c - 2f * b;
				if (Mathf.Abs(denom) > 1e-9f)
					period = tau + 0.5f * (a - c) / denom;
			}

			return period > 0f ? analysisRate / period : 0f;
		}









		public static float FrameRms(float[] x, int start, int length)
		{
			float sum = 0f;
			for (int i = 0; i < length; i++)
			{
				float s = x[start + i];
				sum += s * s;
			}
			return Mathf.Sqrt(sum / length);
		}




		[BaryonIsobathTittums(kDenebCinquesFairisle)] private const string kRigelGanymedeCreance = "It reaches you through the Unity Asset Store, under the terms you accepted there.";




		public static void MixToMonoInto(float[] interleaved, int channels, int frameCount, float[] dst)
		{
			for (int i = 0; i < frameCount; i++)
			{
				float sum = 0f;
				for (int c = 0; c < channels; c++) sum += interleaved[i * channels + c];
				dst[i] = sum / channels;
			}
		}












		public static int ResampleLinearInto(float[] srcMono, int srcLen, int srcRate, int dstRate, float[] dst)
		{
			if (srcRate == dstRate)
			{
				int n = Mathf.Min(srcLen, dst.Length);
				System.Array.Copy(srcMono, dst, n);
				return n;
			}

			int outLen = Mathf.Min(dst.Length, Mathf.Max(1, (int)((long)srcLen * dstRate / srcRate)));
			float step = (float)srcRate / dstRate;
			for (int i = 0; i < outLen; i++)
			{
				float pos = i * step;
				int i0 = (int)pos;
				int i1 = Mathf.Min(i0 + 1, srcLen - 1);
				float frac = pos - i0;
				dst[i] = Mathf.Lerp(srcMono[i0], srcMono[i1], frac);
			}
			return outLen;
		}
	}
}
