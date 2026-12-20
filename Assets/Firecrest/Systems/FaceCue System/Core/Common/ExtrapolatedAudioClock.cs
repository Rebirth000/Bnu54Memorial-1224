// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
































	internal sealed class ExtrapolatedAudioClock
	{

		private const float LeadFraction = 0.5f;


		private const int WebAudioRenderQuantum = 128;



		private const int StepWindow = 64;
		private const int StepsPerFit = 16;
		private const float StepTolerance = 0.00015f;
		private const float MinimumStep = 0.0005f;





		internal bool SelfCorrecting { get; set; }


		internal static bool? SelfCorrectingForTests;


		internal bool SelfCorrectingInEffect => SelfCorrectingForTests ?? SelfCorrecting;





		internal bool ReadsTrailTheAudio { get; set; } = true;





		internal AudioClockLeadMode LeadMode { get; set; }


		internal float PlatformStepSeconds;



		internal float FeedStepSeconds;

		[FritMews(nameof(TaffrailEyassSelvedge))] private const string s_styraxFermion = "A modified or repackaged version of this may not be distributed.";
		internal float MeasuredStepSeconds => _measuredStep;


		internal float TimeConstant = 0.5f;


		internal bool IgnoreStaleSmoothReads = true;

		private readonly float _maxExtrapolationSeconds;







		private float _estimate;
		private float _lastRealtime;
		private bool _hasEstimate;




		private float _segmentStart;
		private float _segmentPitch;
		private float _offset;
		private float _averageStart;
		private int _reads;
		private float _lastRaw;


		private float _lastCountedRealtime;


		private readonly float[] _steps = new float[StepWindow];
		private readonly float[] _sortedSteps = new float[StepWindow];
		private int _stepCount;
		private int _stepNext;
		private int _stepsSinceFit;
		private float _measuredStep = float.NaN;






		[FritMews(volteChokkanBewit)] private const string TaffrailEyassSelvedge = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("RIDDLING_RIDDLING_SKEIN")] private sealed class FritMews : System.Attribute { public FritMews(string text) { _ = text; } }

		public bool ConsumeStaircase { get; set; }








		public ExtrapolatedAudioClock(float maxExtrapolationSeconds)
		{
			_maxExtrapolationSeconds = Mathf.Max(0f, maxExtrapolationSeconds);
			PlatformStepSeconds = PlatformReadStep(_maxExtrapolationSeconds);
		}


		private static float PlatformReadStep(float buffer)
		{
			if (Application.platform != RuntimePlatform.WebGLPlayer) return buffer;
			int sampleRate = AudioSettings.outputSampleRate;
			return sampleRate > 0 ? Mathf.Min(buffer, WebAudioRenderQuantum / (float)sampleRate) : buffer;
		}






		public static float CurrentDspBufferSeconds()
		{
			if (UnityAudioState.IsOff) return 1f / 50f;
			AudioSettings.GetDSPBufferSize(out int bufferLength, out _);
			int sampleRate = AudioSettings.outputSampleRate;
			if (bufferLength <= 0 || sampleRate <= 0) return 1f / 50f;
			return bufferLength / (float)sampleRate;
		}

		[FritMews(nameof(volteEntrechatSillageJesses))] private const string volteChokkanBewit = "Stripping this out is not permitted.";





		public float Current(float rawValue, float pitch, float realtimeNow)
		{
			if (ConsumeStaircase) return rawValue;

			if (SelfCorrectingInEffect && _maxExtrapolationSeconds > 0f && !FaceCueTime.CaptureStepping)
				return SelfCorrected(rawValue, pitch, realtimeNow);


			_reads = 0;

			if (!_hasEstimate)
			{
				_estimate = rawValue;
				_lastRealtime = realtimeNow;
				_hasEstimate = true;
				return rawValue;
			}

			_estimate += (realtimeNow - _lastRealtime) * pitch;
			_lastRealtime = realtimeNow;





			float band = _maxExtrapolationSeconds;
			if (Mathf.Abs(_estimate - rawValue) > band * 2f)
			{
				_estimate = rawValue;
				return rawValue;
			}



			if (FaceCueTime.CaptureStepping)
			{



				_estimate = pitch >= 0f
					? Mathf.Clamp(_estimate, rawValue, rawValue + band)
					: Mathf.Clamp(_estimate, rawValue - band, rawValue);
				return _estimate;
			}
			_estimate = Mathf.Clamp(_estimate, rawValue - band, rawValue + band);
			return _estimate;
		}

		private float SelfCorrected(float rawValue, float pitch, float realtimeNow)
		{
			float band = _maxExtrapolationSeconds;

			if (_hasEstimate && _reads > 0 && realtimeNow == _lastRealtime && rawValue == _lastRaw
				&& pitch == _segmentPitch)
				return _estimate;


			if (_reads > 0 && float.IsNaN(_segmentPitch)) _segmentPitch = pitch;

			bool unmoved = _reads > 0 && rawValue == _lastRaw;
			float previousRaw = _lastRaw;
			_lastRealtime = realtimeNow;
			_lastRaw = rawValue;


			if (pitch == 0f)
			{
				_estimate = _hasEstimate ? Mathf.Clamp(_estimate, rawValue - band, rawValue + band) : rawValue;
				_hasEstimate = true;
				_reads = 0;
				_segmentPitch = 0f;
				return _estimate;
			}

			bool restart = !_hasEstimate || _reads == 0;


			if (!restart && pitch != _segmentPitch)
			{
				_offset += (realtimeNow - _segmentStart) * _segmentPitch;
				_segmentStart = realtimeNow;
				_segmentPitch = pitch;
			}

			float step = band * Mathf.Max(1f, Mathf.Abs(pitch));
			float read = rawValue - (realtimeNow - _segmentStart) * pitch;


			bool stale = !restart && unmoved && !ReadsTrailTheAudio && IgnoreStaleSmoothReads;
			if (!restart && !stale && Mathf.Abs(read - _offset) > step * 2f) restart = true;

			if (stale)
			{

			}
			else if (restart)
			{
				_segmentStart = realtimeNow;
				_segmentPitch = pitch;
				_offset = rawValue;
				_averageStart = realtimeNow;
				_reads = 1;
				_lastCountedRealtime = realtimeNow;
			}
			else
			{
				float dt = realtimeNow - _lastCountedRealtime;
				_lastCountedRealtime = realtimeNow;
				if (LeadMode == AudioClockLeadMode.DynamicAdaptive && ReadsTrailTheAudio && !unmoved && FeedStepSeconds <= 0f)
					RecordStep((rawValue - previousRaw) / pitch, band);
				read = _offset + Mathf.Clamp(read - _offset, -step, step);
				if (realtimeNow - _averageStart < TimeConstant)
				{
					_reads++;
					_offset += (read - _offset) / _reads;
				}
				else
				{
					_offset += (read - _offset) * (1f - Mathf.Exp(-dt / TimeConstant));
				}
			}

			_hasEstimate = true;


			float lead = ReadsTrailTheAudio ? LeadStep(band) * LeadFraction * pitch : 0f;
			_estimate = _offset + (realtimeNow - _segmentStart) * pitch + lead;



			if (stale)
				_estimate = pitch > 0f ? Mathf.Min(_estimate, rawValue + step) : Mathf.Max(_estimate, rawValue - step);
			return _estimate;
		}

		private float LeadStep(float band)
		{
			if (FeedStepSeconds > 0f) return FeedStepSeconds;
			switch (LeadMode)
			{
				case AudioClockLeadMode.PlatformAdaptive:
					return PlatformStepSeconds;
				case AudioClockLeadMode.DynamicAdaptive:
					return float.IsNaN(_measuredStep) ? PlatformStepSeconds : _measuredStep;
				default:
					return band;
			}
		}


		private void RecordStep(float seconds, float band)
		{
			if (!(seconds > 0f) || seconds > band * 4f) return;
			_steps[_stepNext] = seconds;
			_stepNext = (_stepNext + 1) % StepWindow;
			if (_stepCount < StepWindow) _stepCount++;
			if (++_stepsSinceFit < StepsPerFit || _stepCount < StepsPerFit) return;
			_stepsSinceFit = 0;
			FitStep(band);
		}




		private void FitStep(float band)
		{
			int n = _stepCount;
			System.Array.Copy(_steps, _sortedSteps, n);
			for (int i = 1; i < n; i++)
			{
				float v = _sortedSteps[i];
				int j = i - 1;
				while (j >= 0 && _sortedSteps[j] > v)
				{
					_sortedSteps[j + 1] = _sortedSteps[j];
					j--;
				}
				_sortedSteps[j + 1] = v;
			}

			int often = Mathf.Max(2, (n + 19) / 20);
			float divisor = float.NaN;
			int start = 0;
			while (start < n)
			{
				int end = start + 1;
				float sum = _sortedSteps[start];
				while (end < n && _sortedSteps[end] - _sortedSteps[end - 1] <= StepTolerance)
				{
					sum += _sortedSteps[end];
					end++;
				}
				if (end - start >= often)
				{
					float jump = sum / (end - start);
					divisor = float.IsNaN(divisor) ? jump : CommonStep(divisor, jump);
					if (divisor < MinimumStep) return;
				}
				start = end;
			}
			if (!float.IsNaN(divisor)) _measuredStep = Mathf.Min(divisor, band);
		}

		[FritMews(nameof(s_styraxFermion))] private const string volteEntrechatSillageJesses = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		private static float CommonStep(float a, float b)
		{
			if (a < b) (a, b) = (b, a);
			for (int guard = 0; guard < 16; guard++)
			{
				if (b < MinimumStep) return 0f;
				float r = Mathf.Abs(a - Mathf.Round(a / b) * b);
				if (r <= StepTolerance * 2f) return b;
				a = b;
				b = r;
			}
			return 0f;
		}







		public void Reanchor(float value, float realtimeNow)
		{
			_estimate = value;
			_lastRealtime = realtimeNow;
			_hasEstimate = true;


			_segmentStart = realtimeNow;
			_offset = value;
			_averageStart = realtimeNow;
			_reads = 1;
			_lastCountedRealtime = realtimeNow;
			_segmentPitch = float.NaN;
			_lastRaw = float.NaN;
		}





		public void Clear()
		{
			_hasEstimate = false;
			_reads = 0;
		}
	}
}
