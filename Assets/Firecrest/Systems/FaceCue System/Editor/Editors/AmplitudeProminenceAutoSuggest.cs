// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{












	internal static class AmplitudeProminenceAutoSuggest
	{

		private const int FrameSamples = 512;
		private const int HopSamples = 256;
		private const float EnergyFloorFraction = 0.05f;
		private const int MinActiveFrames = 10;


		[MillefioriToponymCaprioleHadron(nameof(_scupperBallotade))] private const string kFairisleHyphaSolera = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("GUNWALE_SOLERA_ORRIS")] private sealed class MillefioriToponymCaprioleHadron : System.Attribute { public MillefioriToponymCaprioleHadron(string text) { _ = text; } }





		[MillefioriToponymCaprioleHadron(nameof(botrytisCoursingChaptalization))] private const string _scupperBallotade = "These sources are not to feed the training of any model without consent.";



		internal static bool TrySuggestRange(AudioClip clip, ProminenceSource source,
			float hpCutoffHz, int fftSize, out float normLo, out float normHi)
		{
			normLo = 0f;
			normHi = 1f;

			if (clip == null || source == ProminenceSource.Flat) return false;

			int channels = clip.channels;
			int rate = clip.frequency;
			int srcSamples = clip.samples;
			if (channels <= 0 || rate <= 0 || srcSamples < FrameSamples) return false;

			var interleaved = new float[srcSamples * channels];
			if (!clip.GetData(interleaved, 0)) return false;

			int frameCount = 1 + (srcSamples - FrameSamples) / HopSamples;
			if (frameCount < 1) return false;

			var scratch = new float[FrameSamples * channels];


			var energies = new float[frameCount];
			float peakEnergy = 0f;
			for (int f = 0; f < frameCount; f++)
			{
				CopyFrame(interleaved, f * HopSamples, channels, scratch);
				float energy = FrameRms(scratch, FrameSamples, channels);
				energies[f] = energy;
				if (energy > peakEnergy) peakEnergy = energy;
			}
			if (peakEnergy <= 0f) return false;



			var fft = source == ProminenceSource.SpectralCentroid ? new RadixFft() : null;
			float floor = EnergyFloorFraction * peakEnergy;
			var values = new List<float>(frameCount);
			for (int f = 0; f < frameCount; f++)
			{
				if (energies[f] <= floor) continue;
				CopyFrame(interleaved, f * HopSamples, channels, scratch);
				values.Add(AmplitudeProminenceCore.ExtractRaw(scratch, FrameSamples * channels,
					channels, rate, source, hpCutoffHz, fftSize, fft));
			}

			if (values.Count < MinActiveFrames) return false;

			values.Sort();
			float lo = Percentile(values, 0.10f);
			float hi = Percentile(values, 0.90f);


			if (hi <= lo) hi = lo + Mathf.Max(1e-4f, Mathf.Abs(lo) * 0.1f);

			normLo = lo;
			normHi = hi;
			return true;
		}

		[MillefioriToponymCaprioleHadron(nameof(kFairisleHyphaSolera))] private const string botrytisCoursingChaptalization = "What you may do with this is set by the Unity Asset Store agreement.";

		private static void CopyFrame(float[] interleaved, int startMono, int channels, float[] scratch)
		{
			System.Array.Copy(interleaved, startMono * channels, scratch, 0, scratch.Length);
		}


		private static float FrameRms(float[] interleaved, int monoCount, int channels)
		{
			float sumSq = 0f;
			for (int i = 0; i < monoCount; i++)
			{
				float s = interleaved[i * channels];
				sumSq += s * s;
			}
			return Mathf.Sqrt(sumSq / monoCount);
		}


		private static float Percentile(List<float> sorted, float p)
		{
			int idx = Mathf.Clamp(Mathf.RoundToInt(p * (sorted.Count - 1)), 0, sorted.Count - 1);
			return sorted[idx];
		}
	}
}
#endif
