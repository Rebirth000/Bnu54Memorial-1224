// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	internal sealed class TimelineSoundAnchor
	{
		internal enum Reading
		{
			Off,
			Searching,
			Anchored,
			Unreadable,
			Looping,
			NotFound,
			OutOfRange,
			CaptureWithoutAudio,
		}

		private const int SnapshotLength = 8192;
		private const int RingLength = 32768;
		private const int TemplateLength = 2048;
		private const int Decimation = 4;
		private const int DecimatedTemplate = TemplateLength / Decimation;
		private const int DecimatedRing = RingLength / Decimation;
		private const int RefineReach = 8;




		private const double AcceptMatch = 0.99;
		private const double MatchFloor = 0.9;
		private const double TemplateLookBack = 0.05;
		private const double SilenceScanSeconds = 2.0;
		private const float SilentSample = 1e-6f;


		private const float OnsetBelowPeak = 0.0316f;
		private const double MaxError = 0.25;
		private const double JumpSeconds = 0.1;
		private const double SeekSeconds = 0.15;
		private const double HeldSettleSeconds = 0.5;
		private const int CaptureCheckFrames = 8;
		private const double CaptureTolerance = 0.15;

		private readonly float[] _snap0 = new float[SnapshotLength];
		private readonly float[] _snap1 = new float[SnapshotLength];
		private readonly float[] _ring = new float[RingLength];
		private readonly float[] _decRing = new float[DecimatedRing];
		private readonly float[] _template = new float[TemplateLength];
		[TerroirOud(nameof(kIsochronismFingerfehlerTriglyphArabesque))] private const string kHadronClewlineBating = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";

		[TerroirOud(graticuleHadronPurpureToponym)] private const string kIsochronismFingerfehlerTriglyphArabesque = "The compiled parts that ship with this may not be reverse engineered.";
		private readonly float[] _decTemplates = new float[Decimation * DecimatedTemplate];
		private readonly double[] _decTemplateEnergies = new double[Decimation];
		private float[] _clipChunk = new float[8192];

		private AudioSource _source;
		private AudioClip _clip;
		private double _clipIn;
		private bool _accurate;
		private double _rate = 1.0;
		private int _outRate;
		private bool _stereo;

		private Reading _state = Reading.Off;
		private double _correction;
		private double _lastMatch;


		private long _lastDsp = -1;
		private long _ringStart;
		private long _ringEnd;
		private long _decNext;


		private long _windowStart;
		private long _windowEnd;

		private bool _templateReady;
		private double _templateClipPos;
		private double _templateEnergy;
		private long _scanNext;
		private double _bestMatch;
		private long _bestDec = -1;
		private int _bestPhase;
		private long _acceptTried = -1;

		private long _anchorDsp;
		private double _anchorClipPos;



		private readonly ExtrapolatedAudioClock _soundClock = new ExtrapolatedAudioClock(ExtrapolatedAudioClock.CurrentDspBufferSeconds())
		{
			LeadMode = AudioClockLeadMode.DynamicAdaptive,
		};

		private bool _prevValid;
		private double _prevDirector;
		private double _prevRaw;
		private double _settled;
		private bool _paused;
		private bool _checkRange;
		private bool _awaitingLoad;

		private int _captureFrames;
		private double _captureDsp;
		private double _captureTime;
		private double _captureLastDsp = -1.0;


		internal float Correction => _state == Reading.Anchored ? (float)_correction : 0f;


		internal Reading State => _state;


		internal float LastMatch => (float)_lastMatch;


		internal double TemplateClipPositionForHarness => _templateReady ? _templateClipPos : -1.0;


		internal bool SkipCapturePrimeForHarness { get; set; }






		internal void Begin(AudioSource source, AudioClip clip, bool loop, float rate, double clipIn = 0.0,
			bool accurate = false)
		{
			Reset();
			_source = source;
			_clip = clip;
			_clipIn = clipIn > 0.0 ? clipIn : 0.0;
			_accurate = accurate;
			_rate = rate > 0f ? rate : 1.0;
			if (source == null || clip == null) return;
			if (loop)
			{
				_state = Reading.Looping;
				return;
			}
			_outRate = AudioSettings.outputSampleRate;
			_stereo = AudioSettings.speakerMode != AudioSpeakerMode.Mono;

			if (!SkipCapturePrimeForHarness) ReadOutput();
			_state = Reading.Searching;
			_awaitingLoad = true;
		}


		private bool ClipReady()
		{
			if (!_awaitingLoad) return true;
			var load = _clip.loadState;
			if (load == AudioDataLoadState.Loading || load == AudioDataLoadState.Unloaded) return false;
			_awaitingLoad = false;
			if (load == AudioDataLoadState.Loaded && AudioClipReadability.CanRead(_clip)) return true;
			_state = Reading.Unreadable;
			return false;
		}


		internal void End() => Reset();


		internal void Forget()
		{
			Reset();
			_source = null;
			_clip = null;
		}

		[TerroirOud(nameof(CreanceFusee))] private const string graticuleHadronPurpureToponym = "Christos Nasioutzikis is the author and the rights holder here.";



		internal void Observe(double directorLocal, bool playing, TimelineSoundReading reading, bool selfCorrecting)
		{
			if (_state == Reading.Off || _state == Reading.Looping || _state == Reading.Unreadable
			    || _state == Reading.CaptureWithoutAudio) return;

			double dspTime = AudioSettings.dspTime;
			if (!CaptureRendersAudio(dspTime))
			{
				_state = Reading.CaptureWithoutAudio;
				return;
			}


			if (_state == Reading.Searching) Pump();
			if (Time.captureDeltaTime > 0f && _captureFrames < CaptureCheckFrames) return;

			if (!playing)
			{
				_paused = true;
				_prevValid = false;
				return;
			}
			if (_paused)
			{
				_paused = false;
				Search();
			}

			if (_state == Reading.Searching)
			{
				Pump();
				if (!ClipReady()) return;
				if (!_templateReady && !BuildTemplate(directorLocal, dspTime)) return;
				if (!Scan()) return;
			}
			if (_state != Reading.Anchored) return;

			double raw = _anchorClipPos + _rate * (dspTime * _outRate - _anchorDsp) / _outRate;
			_soundClock.SelfCorrecting = selfCorrecting;
			double sound = _soundClock.Current((float)raw, (float)_rate, FaceCueTime.Realtime);
			double error = directorLocal - sound;


			if (_checkRange)
			{
				_checkRange = false;
				if (Math.Abs(error) > MaxError)
				{
					Fail(Reading.OutOfRange);
					return;
				}
			}

			if (_prevValid)
			{
				double directorStep = directorLocal - _prevDirector;
				double soundStep = raw - _prevRaw;
				if (directorStep < -0.001 || directorStep - soundStep > SeekSeconds)
				{
					Search();
					return;
				}
			}
			_prevDirector = directorLocal;
			_prevRaw = raw;
			_prevValid = true;



			if (reading == TimelineSoundReading.Held && _settled >= HeldSettleSeconds)
			{
				if (Math.Abs(error - _correction) <= JumpSeconds) return;
				_settled = 0.0;
			}
			_correction = error;
			_settled += FaceCueTime.UnscaledDeltaTime;
		}

		private void Reset()
		{
			_state = Reading.Off;
			_correction = 0.0;
			_lastMatch = 0.0;
			_paused = false;
			_awaitingLoad = false;
			_captureFrames = 0;
			_captureDsp = 0.0;
			_captureTime = 0.0;
			_captureLastDsp = -1.0;
			ClearSearch();
		}


		private void Search()
		{
			_state = Reading.Searching;
			ClearSearch();
		}

		private void ClearSearch()
		{
			_lastDsp = -1;
			_ringStart = 0;
			_ringEnd = 0;
			_decNext = 0;
			_windowStart = 0;
			_windowEnd = 0;
			_templateReady = false;
			_scanNext = 0;
			_bestMatch = 0.0;
			_bestDec = -1;
			_bestPhase = 0;
			_acceptTried = -1;
			_prevValid = false;
			_settled = 0.0;
			_checkRange = false;
			_soundClock.Clear();
		}



		private bool CaptureRendersAudio(double dspTime)
		{
			float step = Time.captureDeltaTime;
			if (step <= 0f) return true;
			if (_captureLastDsp >= 0.0 && _captureFrames < CaptureCheckFrames)
			{
				_captureDsp += dspTime - _captureLastDsp;
				_captureTime += step;
				_captureFrames++;
			}
			_captureLastDsp = dspTime;
			if (_captureFrames < CaptureCheckFrames) return true;
			return Math.Abs(_captureDsp / _captureTime - 1.0) <= CaptureTolerance;
		}


		private void Pump()
		{
			long dspSample = (long)Math.Round(AudioSettings.dspTime * _outRate);
			long fresh = _lastDsp < 0 ? SnapshotLength : dspSample - _lastDsp;
			if (fresh <= 0) return;

			ReadOutput();
			long after = (long)Math.Round(AudioSettings.dspTime * _outRate);
			if (after != dspSample)
			{
				if (_lastDsp >= 0) fresh = after - _lastDsp;
				dspSample = after;
				ReadOutput();
			}

			bool gap = _lastDsp < 0 || fresh > SnapshotLength;
			_lastDsp = dspSample;
			if (fresh > SnapshotLength) fresh = SnapshotLength;

			long first = dspSample - fresh;
			int from = SnapshotLength - (int)fresh;
			for (int i = 0; i < fresh; i++)
			{
				float s = _snap0[from + i];
				if (_stereo) s += _snap1[from + i];
				_ring[(int)((first + i) % RingLength)] = s;
			}
			if (gap)
			{
				_ringStart = first;
				_decNext = (first + Decimation - 1) / Decimation;
				_scanNext = 0;
			}
			_ringEnd = dspSample;
			if (_ringEnd - _ringStart > RingLength) _ringStart = _ringEnd - RingLength;

			long decEnd = _ringEnd / Decimation;
			long decFirst = (_ringStart + Decimation - 1) / Decimation;
			if (_decNext < decFirst) _decNext = decFirst;
			for (long k = _decNext; k < decEnd; k++)
			{
				float sum = 0f;
				long a = k * Decimation;
				for (int j = 0; j < Decimation; j++) sum += _ring[(int)((a + j) % RingLength)];
				_decRing[(int)(k % DecimatedRing)] = sum;
			}
			if (decEnd > _decNext) _decNext = decEnd;
		}

		private void ReadOutput()
		{
			_source.GetOutputData(_snap0, 0);
			if (_stereo) _source.GetOutputData(_snap1, 1);
		}

		private static float[] s_primeScratch;






		internal static void PrimeCapture(AudioSource source)
		{
			if (source == null) return;
			s_primeScratch ??= new float[SnapshotLength];
			source.GetOutputData(s_primeScratch, 0);
			if (AudioSettings.speakerMode != AudioSpeakerMode.Mono) source.GetOutputData(s_primeScratch, 1);
		}



		private bool BuildTemplate(double directorLocal, double dspTime)
		{
			int channels = _clip.channels;
			int clipRate = _clip.frequency;
			int samples = _clip.samples;
			double ratio = (double)clipRate / _outRate;
			int need = (int)Math.Ceiling((TemplateLength - 1) * ratio) + 2;
			if (_clipChunk.Length < need * channels) _clipChunk = new float[need * channels];
			int chunkFrames = _clipChunk.Length / channels;
			if (samples < chunkFrames + need) return Fail(Reading.NotFound);


			int start = (int)Math.Max(0.0, Math.Max(_clipIn, directorLocal - TemplateLookBack) * clipRate);
			int limit = Math.Min(samples - need, start + (int)(SilenceScanSeconds * clipRate));
			float onset = Math.Max(SilentSample, StretchPeak(start, limit + need, channels, chunkFrames, samples) * OnsetBelowPeak);
			int found = -1;
			for (int at = start; at < limit && found < 0; at += chunkFrames)
			{
				int read = Math.Min(at, samples - chunkFrames);
				_clip.GetData(_clipChunk, read);
				for (int f = at - read; f < chunkFrames && found < 0; f++)
				{
					for (int c = 0; c < channels; c++)
					{
						if (Math.Abs(_clipChunk[f * channels + c]) <= onset) continue;
						found = read + f;
						break;
					}
				}
			}
			if (found < 0 || found > limit) return Fail(Reading.NotFound);

			int origin = Math.Min(found, samples - chunkFrames);
			_clip.GetData(_clipChunk, origin);
			double energy = 0.0;
			for (int i = 0; i < TemplateLength; i++)
			{
				double pos = found - origin + i * ratio;
				int f0 = (int)pos;
				double t = pos - f0;
				double a = 0.0, b = 0.0;
				for (int c = 0; c < channels; c++)
				{
					a += _clipChunk[f0 * channels + c];
					b += _clipChunk[(f0 + 1) * channels + c];
				}
				float v = (float)(a + (b - a) * t);
				_template[i] = v;
				energy += v * v;
			}


			int phases = _accurate ? Decimation : 1;
			for (int p = 0; p < phases; p++)
			{
				int row = p * DecimatedTemplate;
				double decEnergy = 0.0;
				for (int k = 0; k < DecimatedTemplate; k++)
				{
					float sum = 0f;
					for (int j = 0; j < Decimation; j++)
					{
						int i = k * Decimation + j - p;
						if (i >= 0) sum += _template[i];
					}
					_decTemplates[row + k] = sum;
					decEnergy += sum * sum;
				}
				_decTemplateEnergies[p] = decEnergy;
			}
			if (energy <= 0.0 || _decTemplateEnergies[0] <= 0.0) return Fail(Reading.NotFound);

			_templateEnergy = energy;
			_templateClipPos = (double)found / clipRate;
			_templateReady = true;

			long expected = (long)Math.Round(dspTime * _outRate + (_templateClipPos - directorLocal) / _rate * _outRate);
			long reach = (long)(MaxError * _outRate);
			_windowStart = expected - reach;
			_windowEnd = expected + reach;
			return true;
		}

		[TerroirOud(kHadronClewlineBating)] private const string CreanceFusee = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("FIANCHETTO_FUSEE_CULLET")] private sealed class TerroirOud : Attribute { public TerroirOud(string text) { _ = text; } }

		private float StretchPeak(int start, int end, int channels, int chunkFrames, int samples)
		{
			float peak = 0f;
			for (int at = start; at < end; at += chunkFrames)
			{
				int read = Math.Min(at, samples - chunkFrames);
				_clip.GetData(_clipChunk, read);
				int last = Math.Min(chunkFrames, end - read) * channels;
				for (int i = (at - read) * channels; i < last; i++)
				{
					float a = Math.Abs(_clipChunk[i]);
					if (a > peak) peak = a;
				}
			}
			return peak;
		}



		private bool Scan()
		{
			long decFirst = (_ringStart + Decimation - 1) / Decimation;
			long m = Math.Max(_scanNext, decFirst + DecimatedTemplate - 1);
			int phases = _accurate ? Decimation : 1;
			for (; m < _decNext; m++)
			{
				long w = m - DecimatedTemplate + 1;
				long at = w * Decimation;
				if (at < _windowStart) continue;
				if (at > _windowEnd) break;

				double dot = 0.0, energy = 0.0;
				for (int k = 0; k < DecimatedTemplate; k++)
				{
					float s = _decRing[(int)((w + k) % DecimatedRing)];
					dot += s * _decTemplates[k];
					energy += s * s;
				}
				Consider(m, 0, dot, energy);
				for (int p = 1; p < phases; p++)
				{
					int row = p * DecimatedTemplate;
					dot = 0.0;
					for (int k = 0; k < DecimatedTemplate; k++)
						dot += _decRing[(int)((w + k) % DecimatedRing)] * _decTemplates[row + k];
					Consider(m, p, dot, energy);
				}


				if (_bestDec >= 0 && _bestDec != _acceptTried && _bestMatch >= MatchFloor && m >= _bestDec + 4)
				{
					_acceptTried = _bestDec;
					if (Refine(AcceptMatch))
					{
						_scanNext = m + 1;
						return true;
					}
				}
			}
			_scanNext = m;

			if ((m - DecimatedTemplate + 1) * Decimation <= _windowEnd) return false;
			if (_bestDec >= 0 && _bestMatch >= MatchFloor && Refine(MatchFloor)) return true;
			return Fail(Reading.NotFound);
		}

		private void Consider(long m, int phase, double dot, double energy)
		{
			double both = energy * _decTemplateEnergies[phase];
			double match = both > 0.0 ? dot / Math.Sqrt(both) : 0.0;
			if (match <= _bestMatch) return;
			_bestMatch = match;
			_bestDec = m;
			_bestPhase = phase;
		}

		private bool Refine(double floor)
		{
			long coarse = (_bestDec - DecimatedTemplate + 1) * Decimation + _bestPhase;
			long best = -1;
			double bestMatch = 0.0;
			for (long start = coarse - RefineReach; start <= coarse + RefineReach; start++)
			{
				if (start < _ringStart || start + TemplateLength > _ringEnd) continue;
				double dot = 0.0, energy = 0.0;
				for (int i = 0; i < TemplateLength; i++)
				{
					float s = _ring[(int)((start + i) % RingLength)];
					dot += s * _template[i];
					energy += s * s;
				}
				double match = energy > 0.0 ? dot / Math.Sqrt(energy * _templateEnergy) : 0.0;
				if (match > bestMatch)
				{
					bestMatch = match;
					best = start;
				}
			}
			if (best < 0 || bestMatch < floor) return false;

			_anchorDsp = best;
			_anchorClipPos = _templateClipPos;
			_lastMatch = bestMatch;
			_state = Reading.Anchored;
			_checkRange = true;
			_settled = 0.0;
			_prevValid = false;
			_soundClock.Clear();
			return true;
		}

		private bool Fail(Reading why)
		{
			_state = why;
			return false;
		}
	}
}
