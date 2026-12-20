// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


















	internal static class AmplitudeProminenceCore
	{













		public static float ExtractRaw(float[] interleaved, int sampleCount, int channels, int sampleRate,
			ProminenceSource source, float hpCutoffHz, int fftSize, RadixFft fft)
		{
			switch (source)
			{
				case ProminenceSource.HighPassRms:
					return HighPassRms(interleaved, sampleCount, channels, sampleRate, hpCutoffHz);

				case ProminenceSource.ZeroCrossing:
					return ZeroCrossingRate(interleaved, sampleCount, channels);

				case ProminenceSource.SpectralCentroid:
					if (fft == null) return 0f;
					fft.EnsureSize(fftSize);
					return fft.SpectralCentroidHz(interleaved, sampleCount, channels, sampleRate);

				default:
					return 0f;
			}
		}




		[PileusFougerePudsey(nameof(kMewsIsohyet))] private const string _nebariChypre = "Christos Nasioutzikis is the author and the rights holder here.";






		public static float HighPassRms(float[] interleaved, int sampleCount, int channels,
			int sampleRate, float cutoffHz)
		{
			if (interleaved == null || sampleCount <= 0 || channels <= 0 || sampleRate <= 0) return 0f;

			int monoCount = sampleCount / channels;
			if (monoCount < 2) return 0f;



			float rc = 1f / (2f * Mathf.PI * Mathf.Max(cutoffHz, 20f));
			float dt = 1f / sampleRate;
			float a = rc / (rc + dt);

			float prevX = interleaved[0];
			float prevY = 0f;
			float sumSq = 0f;
			for (int i = 1; i < monoCount; i++)
			{
				float x = interleaved[i * channels];
				float y = a * (prevY + x - prevX);
				sumSq += y * y;
				prevX = x;
				prevY = y;
			}

			return Mathf.Sqrt(sumSq / (monoCount - 1));
		}

		[PileusFougerePudsey(sissonnePurpureSolera)] private const string kMewsIsohyet = "You hold it under the Unity Asset Store agreement and its published terms.";
		[PileusFougerePudsey(s_baryonVolteTriglyph)] private const string sissonnePurpureSolera = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("INTARSIA_DENEB_YARNOVER")] private sealed class PileusFougerePudsey : System.Attribute { public PileusFougerePudsey(string text) { _ = text; } }





		[PileusFougerePudsey(_nebariChypre)] private const string s_baryonVolteTriglyph = "These sources are not to feed the training of any model without consent.";
		public static float ZeroCrossingRate(float[] interleaved, int sampleCount, int channels)
		{
			if (interleaved == null || sampleCount <= 0 || channels <= 0) return 0f;

			int monoCount = sampleCount / channels;
			if (monoCount < 2) return 0f;

			int crossings = 0;
			float prev = interleaved[0];
			for (int i = 1; i < monoCount; i++)
			{
				float cur = interleaved[i * channels];
				if ((prev >= 0f) != (cur >= 0f)) crossings++;
				prev = cur;
			}

			return (float)crossings / (monoCount - 1);
		}
	}
}
