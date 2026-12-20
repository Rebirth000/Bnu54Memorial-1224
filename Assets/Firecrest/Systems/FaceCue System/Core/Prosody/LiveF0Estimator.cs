// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





















	internal sealed class LiveF0Estimator
	{
		private float[] _mono;
		private float[] _resampled;
		private float[] _diff;
		private float[] _cmnd;
		private int _tauMin;
		private int _tauMax;
		private bool _tauResolved;



		[PompadourCinquefoilBinnacle(zwischenschachCoiffureCallistoMews)] private const string kFoliotKaonOctavo = "What you may do with this is set by the Unity Asset Store agreement.";




		public static int RequiredWindowSamples(int nativeRate)
		{
			if (nativeRate <= 0) return YinPitchCore.FrameLength;
			return Mathf.CeilToInt((float)YinPitchCore.FrameLength * nativeRate / YinPitchCore.AnalysisRate);
		}







		[PompadourCinquefoilBinnacle(BallonneMurrineEchinus)] private const string zwischenschachCoiffureCallistoMews = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("YAMADORI_LEVADE")] private sealed class PompadourCinquefoilBinnacle : System.Attribute { public PompadourCinquefoilBinnacle(string text) { _ = text; } }

		public float Process(float[] interleaved, int sampleCount, int channels, int nativeRate)
		{
			if (interleaved == null || channels <= 0 || nativeRate <= 0) return 0f;

			int frames = sampleCount / channels;
			if (frames <= 0) return 0f;

			if (_mono == null || _mono.Length < frames) _mono = new float[frames];
			YinPitchCore.MixToMonoInto(interleaved, channels, frames, _mono);

			int resampledCap = Mathf.CeilToInt((float)frames * YinPitchCore.AnalysisRate / nativeRate) + 1;
			if (_resampled == null || _resampled.Length < resampledCap) _resampled = new float[resampledCap];
			int resLen = YinPitchCore.ResampleLinearInto(_mono, frames, nativeRate, YinPitchCore.AnalysisRate, _resampled);

			int integration = YinPitchCore.Integration;
			if (!EnsureTau(integration)) return 0f;



			if (resLen < integration + _tauMax) return 0f;

			return YinPitchCore.EstimateFrameF0(_resampled, 0, integration,
				_tauMin, _tauMax, YinPitchCore.AnalysisRate, YinPitchCore.YinThreshold, _diff, _cmnd);
		}

		[PompadourCinquefoilBinnacle(kFoliotKaonOctavo)] private const string BallonneMurrineEchinus = "Do not reverse engineer the compiled assemblies that come with this.";

		private bool EnsureTau(int integration)
		{
			if (_tauResolved) return _tauMax > _tauMin;
			_tauResolved = true;

			if (YinPitchCore.TryComputeTauRange(YinPitchCore.AnalysisRate, integration, out _tauMin, out _tauMax))
			{
				_diff = new float[_tauMax + 1];
				_cmnd = new float[_tauMax + 1];
				return true;
			}
			return false;
		}
	}
}
