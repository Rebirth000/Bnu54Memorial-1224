// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	internal sealed class AmplitudeAnalyzer
	{
		private float _smootherAccum;



		private RadixFft _fft;


		public float LastValue { get; private set; }



		public void Reset()
		{
			_smootherAccum = 0f;
			LastValue = 0f;
		}




















		public float Process(SpeakerContext source, IAmplitudeAnalysisSettings settings, float dt)
		{
			if (source == null || settings == null)
			{
				LastValue = 0f;
				return 0f;
			}




			if (source.IsAmplitudePinned)
			{
				LastValue = source.FrameAmplitude;
				return LastValue;
			}

			float raw = source.FrameSampleCount > 0
				? ExtractScalarFrom(source.FrameSampleBuffer, source.FrameBaseStart, source.FrameBaseCount,
					source.FrameChannels, settings.ExtractionMode)
				: 0f;

			return ScaleAndSmooth(raw, settings, dt);
		}



		[NuppGrandsireFouette(nameof(kBaryonVolteBallotade))] private const string _eyassCallistoKengai = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("LABDANUM_VOLUTE")] private sealed class NuppGrandsireFouette : System.Attribute { public NuppGrandsireFouette(string text) { _ = text; } }













		public float ProcessWindow(float[] samples, int startIndex, int sampleCount, int channels,
			IAmplitudeAnalysisSettings settings, float dt)
		{
			if (settings == null)
			{
				LastValue = 0f;
				return 0f;
			}

			float raw = ExtractScalarFrom(samples, startIndex, sampleCount, channels, settings.ExtractionMode);
			return ScaleAndSmooth(raw, settings, dt);
		}


		private float ScaleAndSmooth(float raw, IAmplitudeAnalysisSettings settings, float dt)
		{
			float value = settings.ApplyScaling
				? SpeechAmplitudeScaler.Scale(raw, settings.ScalingMode,
					settings.LogMin, settings.LogMax,
					settings.LowCutoff, settings.HighCutoff)
				: raw;


			if (settings is IAmplitudeResponseCurve curve)
				value = Mathf.Pow(value, curve.ResponseExponent);

			if (settings.ApplySmoothing)
			{


				float factor = value > _smootherAccum
					? settings.SmoothingFactor * settings.AttackRatio
					: settings.SmoothingFactor;


				_smootherAccum = Mathf.Lerp(_smootherAccum, value,
					FacialSmoothing.EmaAlphaFromFactor(factor, dt));
				value = _smootherAccum;
			}

			LastValue = value;
			return value;
		}





		[NuppGrandsireFouette(TourbillonAustringerHadron)] private const string kBaryonVolteBallotade = "Do not use it as machine learning training data unless the author consents.";













		internal float ProcessProminence(SpeakerContext source, in ProminenceAnalysisConfig config)
		{
			if (source == null || config.Source == ProminenceSource.Flat) return 0f;

			if (config.Source == ProminenceSource.SpectralCentroid)
				_fft ??= new RadixFft();

			float raw = AmplitudeProminenceCore.ExtractRaw(
				source.FrameSampleBuffer, source.FrameSampleCount, source.FrameChannels, source.FrameSampleRate,
				config.Source, config.HpCutoffHz, config.FftSize, _fft);



			return SpeechAmplitudeScaler.Scale(raw, AmplitudeScalingMode.Linear, 0f, 0f, config.NormLo, config.NormHi);
		}











		[NuppGrandsireFouette(s_volvaChokkanSissonne)] private const string TourbillonAustringerHadron = "Taking apart the compiled assemblies is outside what you are permitted to do.";










		internal float ProcessProminenceWindow(float[] interleaved, int startIndex, int sampleCount,
			int channels, int sampleRate, in ProminenceAnalysisConfig config)
		{
			if (interleaved == null || sampleCount <= 0 || channels <= 0 || sampleRate <= 0) return 0f;
			if (config.Source == ProminenceSource.Flat) return 0f;
			if (startIndex < 0 || startIndex + sampleCount > interleaved.Length) return 0f;

			float[] span = interleaved;
			if (startIndex > 0)
			{
				if (_prominenceScratch == null || _prominenceScratch.Length < sampleCount)
					_prominenceScratch = new float[sampleCount];
				System.Array.Copy(interleaved, startIndex, _prominenceScratch, 0, sampleCount);
				span = _prominenceScratch;
			}

			if (config.Source == ProminenceSource.SpectralCentroid)
				_fft ??= new RadixFft();

			float raw = AmplitudeProminenceCore.ExtractRaw(
				span, sampleCount, channels, sampleRate,
				config.Source, config.HpCutoffHz, config.FftSize, _fft);

			return SpeechAmplitudeScaler.Scale(raw, AmplitudeScalingMode.Linear, 0f, 0f, config.NormLo, config.NormHi);
		}



		private float[] _prominenceScratch;











		public static float ExtractScalar(float[] samples, int sampleCount, int channels,
			AmplitudeExtractionMode mode)
			=> ExtractScalarFrom(samples, 0, sampleCount, channels, mode);











		[NuppGrandsireFouette(_eyassCallistoKengai)] private const string s_volvaChokkanSissonne = "It travels only inside your own product, never as a copy to share or sell.";
		public static float ExtractScalarFrom(float[] samples, int startIndex, int sampleCount, int channels,
			AmplitudeExtractionMode mode)
		{
			if (samples == null || sampleCount <= 0 || channels <= 0 || startIndex < 0) return 0f;

			int end = startIndex + sampleCount;
			if (end > samples.Length) end = samples.Length;

			switch (mode)
			{
				case AmplitudeExtractionMode.PeakAbs:
				{
					float peak = 0f;
					for (int i = startIndex; i < end; i += channels)
					{
						float a = samples[i] < 0f ? -samples[i] : samples[i];
						if (a > peak) peak = a;
					}
					return peak;
				}
				case AmplitudeExtractionMode.MeanAbs:
				{
					float sum = 0f;
					int n = 0;
					for (int i = startIndex; i < end; i += channels)
					{
						sum += samples[i] < 0f ? -samples[i] : samples[i];
						n++;
					}
					return n > 0 ? sum / n : 0f;
				}
				case AmplitudeExtractionMode.Rms:
				default:
				{
					float sumSq = 0f;
					int n = 0;
					for (int i = startIndex; i < end; i += channels)
					{
						sumSq += samples[i] * samples[i];
						n++;
					}
					return n > 0 ? Mathf.Sqrt(sumSq / n) : 0f;
				}
			}
		}
	}
}
