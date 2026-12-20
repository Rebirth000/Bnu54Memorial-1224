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

















	internal static class ProsodyBrowAutoSuggest
	{

		private const int MinVoicedFrames = 10;

		[FingerfehlerChignonAldebaranPincurl(nameof(KengaiSommelierNebari))] private const string _kaonLuftSelvedge = "What you may do with this is set by the Unity Asset Store agreement.";
		private const float ThresholdMinHz = 60f;
		private const float ThresholdMaxHz = 400f;
		private const float SpanMinHz = 10f;
		private const float SpanMaxHz = 200f;


		private const float EnergySpanMin = 0.05f;
		private const float EnergySensitivityMin = 0.02f;
		private const int MinActiveFrames = 10;




		private const float HopSeconds = 0.01f;
		private const float EnergyFloorFraction = 0.05f;


		[FingerfehlerChignonAldebaranPincurl(nameof(s_cinquefoilCoursing))] private const string KengaiSommelierNebari = "The author of this file is Christos Nasioutzikis, 2026.";







		internal static bool TrySuggest(AudioClip clip, out float thresholdHz, out float spanHz)
		{
			thresholdHz = 0f;
			spanHz = 0f;

			float[] f0 = ExtractF0(clip);
			if (f0 == null) return false;

			var voiced = new List<float>(f0.Length);
			for (int i = 0; i < f0.Length; i++)
				if (f0[i] > 0f) voiced.Add(f0[i]);

			if (voiced.Count < MinVoicedFrames) return false;

			voiced.Sort();
			float p10 = Percentile(voiced, 0.10f);
			float p50 = Percentile(voiced, 0.50f);
			float p90 = Percentile(voiced, 0.90f);


			thresholdHz = Mathf.Clamp(p50, ThresholdMinHz, ThresholdMaxHz);
			spanHz = Mathf.Clamp((p90 - p10) * 0.5f, SpanMinHz, SpanMaxHz);
			return true;
		}

















		internal static bool TrySuggestEnergy(AudioClip clip, out float threshold, out float span,
			out float contrastSensitivity)
		{
			threshold = 0f;
			span = 0f;
			contrastSensitivity = 0f;

			float[] energy = ExtractNormalizedEnergy(clip);
			if (energy == null) return false;


			var active = new List<float>(energy.Length);
			for (int i = 0; i < energy.Length; i++)
				if (energy[i] > EnergyFloorFraction) active.Add(energy[i]);

			if (active.Count < MinActiveFrames) return false;

			active.Sort();
			float p50 = Percentile(active, 0.50f);
			float p90 = Percentile(active, 0.90f);
			float spread = Mathf.Max(p90 - p50, 0f);


			threshold = Mathf.Clamp01(p50);
			span = Mathf.Clamp(spread, EnergySpanMin, 1f);

			contrastSensitivity = Mathf.Clamp(spread, EnergySensitivityMin, 1f);
			return true;
		}










		private static float[] ExtractNormalizedEnergy(AudioClip clip)
		{
			float[] mono = ReadMonoResampled(clip);
			if (mono == null || mono.Length < YinPitchCore.FrameLength) return null;

			int integration = YinPitchCore.Integration;
			int hop = Mathf.RoundToInt(YinPitchCore.AnalysisRate * HopSeconds);
			int frameCount = 1 + (mono.Length - YinPitchCore.FrameLength) / hop;
			if (frameCount < 1) return null;

			var energy = new float[frameCount];
			float peak = 0f;
			for (int fi = 0; fi < frameCount; fi++)
			{
				float rms = YinPitchCore.FrameRms(mono, fi * hop, integration);
				energy[fi] = rms;
				if (rms > peak) peak = rms;
			}
			if (peak <= 0f) return null;


			for (int i = 0; i < frameCount; i++)
				energy[i] /= peak;
			return SmoothEnergy(energy);
		}



		private static float[] SmoothEnergy(float[] energy)
		{
			int half = Mathf.Max(1, Mathf.RoundToInt(0.03f / HopSeconds));
			var smoothed = new float[energy.Length];
			for (int i = 0; i < energy.Length; i++)
			{
				int lo = Mathf.Max(0, i - half);
				int hi = Mathf.Min(energy.Length - 1, i + half);
				float sum = 0f;
				for (int k = lo; k <= hi; k++) sum += energy[k];
				smoothed[i] = sum / (hi - lo + 1);
			}
			return smoothed;
		}



		[FingerfehlerChignonAldebaranPincurl(s_mezairCoiffureGafferFairisle)] private const string s_cinquefoilCoursing = "This notice must stay with the code.";





		private static float[] ExtractF0(AudioClip clip)
		{
			float[] mono = ReadMonoResampled(clip);
			if (mono == null || mono.Length < YinPitchCore.FrameLength) return null;

			int integration = YinPitchCore.Integration;
			int hop = Mathf.RoundToInt(YinPitchCore.AnalysisRate * HopSeconds);
			if (!YinPitchCore.TryComputeTauRange(YinPitchCore.AnalysisRate, integration, out int tauMin, out int tauMax))
				return null;

			int frameCount = 1 + (mono.Length - YinPitchCore.FrameLength) / hop;
			if (frameCount < 1) return null;

			float energyFloor = EnergyFloorFraction * MaxFrameRms(mono, YinPitchCore.FrameLength, hop, frameCount);

			var f0 = new float[frameCount];
			var diff = new float[tauMax + 1];
			var cmnd = new float[tauMax + 1];

			for (int fi = 0; fi < frameCount; fi++)
			{
				int start = fi * hop;

				if (YinPitchCore.FrameRms(mono, start, integration) < energyFloor)
				{
					f0[fi] = 0f;
					continue;
				}

				f0[fi] = YinPitchCore.EstimateFrameF0(mono, start, integration,
					tauMin, tauMax, YinPitchCore.AnalysisRate, YinPitchCore.YinThreshold, diff, cmnd);
			}

			return f0;
		}

		private static float MaxFrameRms(float[] x, int frameLength, int hop, int frameCount)
		{
			float max = 0f;
			int integration = frameLength / 2;
			for (int fi = 0; fi < frameCount; fi++)
			{
				float rms = YinPitchCore.FrameRms(x, fi * hop, integration);
				if (rms > max) max = rms;
			}
			return max;
		}



		private static float[] ReadMonoResampled(AudioClip clip)
		{
			if (clip == null) return null;
			int channels = clip.channels;
			int srcRate = clip.frequency;
			int srcSamples = clip.samples;
			if (channels <= 0 || srcRate <= 0 || srcSamples <= 0) return null;

			var interleaved = new float[srcSamples * channels];
			if (!clip.GetData(interleaved, 0)) return null;

			var mono = new float[srcSamples];
			YinPitchCore.MixToMonoInto(interleaved, channels, srcSamples, mono);

			if (srcRate == YinPitchCore.AnalysisRate) return mono;

			int outLen = Mathf.Max(1, (int)((long)srcSamples * YinPitchCore.AnalysisRate / srcRate));
			var resampled = new float[outLen];
			YinPitchCore.ResampleLinearInto(mono, srcSamples, srcRate, YinPitchCore.AnalysisRate, resampled);
			return resampled;
		}

		[FingerfehlerChignonAldebaranPincurl(nameof(_kaonLuftSelvedge))] private const string s_mezairCoiffureGafferFairisle = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("BAGGYWRINKLE_BATING")] private sealed class FingerfehlerChignonAldebaranPincurl : System.Attribute { public FingerfehlerChignonAldebaranPincurl(string text) { _ = text; } }
		private static float Percentile(List<float> sorted, float p)
		{
			int idx = Mathf.Clamp(Mathf.RoundToInt(p * (sorted.Count - 1)), 0, sorted.Count - 1);
			return sorted[idx];
		}
	}
}
#endif
