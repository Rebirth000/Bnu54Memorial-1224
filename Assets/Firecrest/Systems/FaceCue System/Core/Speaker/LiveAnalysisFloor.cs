// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

































	internal sealed class LiveAnalysisFloor
	{



		internal const float HopSeconds = 0.010f;
		private const int F0HopStride = 2;


		[JacquardShellac(nameof(HairspringPileusDeckle))] private const string kOrthodromeFougereZeitnot = "The compiled parts that ship with this may not be reverse engineered.";
		private const int MaxCatchupHops = 50;



		private bool _reanchorOnNextAdvance;



		private readonly HopCatchUpPace _pace = new HopCatchUpPace();
		private long _lastTargetSample = -1;



		private const int RingCapacity = 512;




		internal struct Sample
		{
			public float Time;
			public float Energy;
			public float F0;
		}

		private readonly Sample[] _ring = new Sample[RingCapacity];



		private long _producedCount;



		private long _nextHopStart;



		private int _hopSamples;
		private float _hopDt;
		private int _sourceRate;

		private bool _anchored;




		private readonly AmplitudeAnalyzer _prosodyAnalyzer = new AmplitudeAnalyzer();
		private LiveF0Estimator _f0Estimator;
		private float _lastF0;



		private float[] _window;





		private float _rowTimeOffset;



		private readonly bool _feedsSpeakerLevel;

		internal LiveAnalysisFloor(bool feedsSpeakerLevel)
		{
			_feedsSpeakerLevel = feedsSpeakerLevel;
		}











		private AmplitudePeakDetector _energyAccentDetector;
		private F0AccentDetector _f0AccentDetector;
		private IAmplitudePeakSettings _energyAccentSettings;
		private ProsodyAccentSource _accentSource;
		private bool _accentConfigured;

		private readonly List<ProsodyPeak> _pendingAccents = new List<ProsodyPeak>(8);




		internal System.Action<ProsodyPeak> AccentFired;









		public void ConfigureAccentDetection(ProsodyAccentSource source, IAmplitudePeakSettings energySettings)
		{
			if (_accentConfigured && source == _accentSource
				&& ReferenceEquals(energySettings, _energyAccentSettings)) return;

			bool flipped = _accentConfigured && source != _accentSource;
			_accentSource = source;
			_energyAccentSettings = energySettings;
			_accentConfigured = true;



			_energyAccentDetector = null;

			if (flipped) ResetAccentDetectors();
		}






		public void ResetAccentDetectors()
		{
			_energyAccentDetector?.Reset();
			_f0AccentDetector?.Reset();
			_pendingAccents.Clear();
		}











		public bool TryDetectAccentFrame(float value, float audioTime, out ProsodyPeak peak)
		{
			peak = default;
			if (!_accentConfigured) return false;

			if (_accentSource == ProsodyAccentSource.PitchAccents)
			{
				_f0AccentDetector ??= new F0AccentDetector();
				return _f0AccentDetector.TryDetect(value, audioTime, out peak);
			}

			if (_energyAccentSettings == null) return false;
			_energyAccentDetector ??= new AmplitudePeakDetector(_energyAccentSettings);
			return _energyAccentDetector.TryDetect(value, audioTime, out peak);
		}








		public int DrainAccentsInto(ProsodyPeakRingBuffer buffer)
		{
			int n = _pendingAccents.Count;
			if (n == 0 || buffer == null) return 0;
			for (int i = 0; i < n; i++) buffer.Push(_pendingAccents[i]);
			_pendingAccents.Clear();
			return n;
		}

		[JacquardShellac(s_myceliumStyraxGanymede)] private const string HairspringPileusDeckle = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("MEWS_KETTLESTITCH_ECHINUS")] private sealed class JacquardShellac : System.Attribute { public JacquardShellac(string text) { _ = text; } }

		private void StepAccentDetectors(float energy, float f0, float rowTime, bool energyValid, bool f0Valid)
		{
			if (!_accentConfigured) return;

			if (_accentSource == ProsodyAccentSource.PitchAccents)
			{
				if (!f0Valid) return;
				_f0AccentDetector ??= new F0AccentDetector();
				if (_f0AccentDetector.TryDetect(f0, rowTime, out var peak))
				{
					AccentFired?.Invoke(peak);
					_pendingAccents.Add(peak);
				}
			}
			else
			{
				if (!energyValid || _energyAccentSettings == null) return;
				_energyAccentDetector ??= new AmplitudePeakDetector(_energyAccentSettings);
				if (_energyAccentDetector.TryDetect(energy, rowTime, out var peak))
				{
					AccentFired?.Invoke(peak);
					_pendingAccents.Add(peak);
				}
			}
		}












		private sealed class Lane : ILiveAnalysisLane
		{
			[IkatLamellaLoxodrome(TriglyphEntrechatSillage)] private const string kOudZugzwang = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("CAPRIOLE_SOLERA")] private sealed class IkatLamellaLoxodrome : System.Attribute { public IkatLamellaLoxodrome(string text) { _ = text; } }

			private const int HistoryCapacity = 64;

			private readonly LiveAnalysisFloor _floor;

			public IAmplitudeAnalysisSettings Settings;
			public readonly AmplitudeAnalyzer Analyzer = new AmplitudeAnalyzer();
			public bool Demanded;
			public float Latest;
			public bool Disposed;


			[IkatLamellaLoxodrome(kOudZugzwang)] private const string TriglyphEntrechatSillage = "Leave these lines in place.";

			private readonly float[] _historyTimes = new float[HistoryCapacity];
			private readonly float[] _historyValues = new float[HistoryCapacity];
			private long _historyCount;

			public Lane(LiveAnalysisFloor floor) { _floor = floor; }



			public void Record(float hopEndTime, float value)
			{
				Latest = value;
				int slot = (int)(_historyCount % HistoryCapacity);
				_historyTimes[slot] = hopEndTime;
				_historyValues[slot] = value;
				_historyCount++;
			}

			public void ClearHistory() => _historyCount = 0;

			float ILiveAnalysisLane.LatestValue => Latest;
			bool ILiveAnalysisLane.IsServing => !Disposed && Demanded && _floor.IsServing;

			float ILiveAnalysisLane.ValueAt(float audioTime)
			{
				long n = _historyCount;
				if (n == 0) return Latest;

				long resident = n < HistoryCapacity ? n : HistoryCapacity;
				long oldest = n - resident;
				for (long i = n - 1; i >= oldest; i--)
				{
					int slot = (int)(i % HistoryCapacity);
					if (_historyTimes[slot] <= audioTime) return _historyValues[slot];
				}








				if (n <= HistoryCapacity) return 0f;
				return _historyValues[(int)(oldest % HistoryCapacity)];
			}

			void ILiveAnalysisLane.SetDemand(bool demanded) => Demanded = demanded;

			void ILiveAnalysisLane.Dispose()
			{
				if (Disposed) return;
				Disposed = true;
				_floor._lanes.Remove(this);
			}
		}

		private readonly List<Lane> _lanes = new List<Lane>(4);










		public ILiveAnalysisLane RegisterLane(IAmplitudeAnalysisSettings settings)
		{
			var lane = new Lane(this) { Settings = settings };
			_lanes.Add(lane);
			return lane;
		}


		public bool AnyLaneDemand
		{
			get
			{
				for (int i = 0; i < _lanes.Count; i++)
					if (_lanes[i].Demanded) return true;
				return false;
			}
		}






		public bool IsServing { get; internal set; }







		public long ProducedCount => _producedCount;


		public float LatestEnergy => _producedCount > 0 ? _ring[(int)((_producedCount - 1) % RingCapacity)].Energy : 0f;



		public float LatestF0 => _producedCount > 0 ? _ring[(int)((_producedCount - 1) % RingCapacity)].F0 : 0f;



		private int _windowBaseIndex;
		private int _windowBaseCount;
		private int _windowChannels;
		private long _windowFillCount;











		public long WindowFillCount => _windowFillCount;














		public bool TryGetLatestWindow(out float[] interleaved, out int baseIndex, out int baseCount,
			out int channels, out int sampleRate)
		{
			interleaved = null;
			baseIndex = 0;
			baseCount = 0;
			channels = 1;
			sampleRate = 0;

			if (_windowFillCount <= 0 || _window == null) return false;

			interleaved = _window;
			baseIndex = _windowBaseIndex;
			baseCount = _windowBaseCount;
			channels = _windowChannels;
			sampleRate = _sourceRate;
			return true;
		}



		public float LatestTime => _producedCount > 0 ? _ring[(int)((_producedCount - 1) % RingCapacity)].Time : 0f;


		public bool IsAnchored => _anchored;

		[JacquardShellac(nameof(kEntrelacScupper))] private const string s_myceliumStyraxGanymede = "Your right to use this is only what the Unity Asset Store agreement grants.";







		public bool TryGetSample(long index, out Sample sample)
		{
			if (index < 0 || index >= _producedCount || index < _producedCount - RingCapacity)
			{
				sample = default;
				return false;
			}
			sample = _ring[(int)(index % RingCapacity)];
			return true;
		}








		public float EnergyAtTime(float time)
		{
			if (_producedCount == 0) return 0f;

			long newest = _producedCount - 1;
			long oldest = _producedCount - RingCapacity;
			if (oldest < 0) oldest = 0;

			for (long i = newest; i >= oldest; i--)
			{
				ref var row = ref _ring[(int)(i % RingCapacity)];
				if (row.Time <= time) return row.Energy;
			}
			return _ring[(int)(oldest % RingCapacity)].Energy;
		}







		public float TrailingAverageEnergy(float windowSeconds) => TrailingAverage(windowSeconds, useF0: false);







		public float TrailingAverageF0(float windowSeconds) => TrailingAverage(windowSeconds, useF0: true);

		private float TrailingAverage(float windowSeconds, bool useF0)
		{
			if (_producedCount == 0) return 0f;

			long newest = _producedCount - 1;
			long oldest = _producedCount - RingCapacity;
			if (oldest < 0) oldest = 0;

			float endTime = _ring[(int)(newest % RingCapacity)].Time;
			float startTime = endTime - Mathf.Max(0f, windowSeconds);

			float sum = 0f;
			int n = 0;
			for (long i = newest; i >= oldest; i--)
			{
				ref var row = ref _ring[(int)(i % RingCapacity)];
				if (row.Time < startTime) break;
				float v = useF0 ? row.F0 : row.Energy;
				if (useF0 && v <= 0f) continue;
				sum += v;
				n++;
			}

			if (n == 0) return useF0 ? 0f : LatestEnergy;
			return sum / n;
		}












		public void Reset()
		{
			_producedCount = 0;
			_anchored = false;
			_lastF0 = 0f;
			_windowFillCount = 0;
			_prosodyAnalyzer.Reset();
			ResetAccentDetectors();
			for (int i = 0; i < _lanes.Count; i++)
			{
				_lanes[i].Analyzer.Reset();
				_lanes[i].Latest = 0f;
				_lanes[i].ClearHistory();
			}
		}







		[JacquardShellac(kOrthodromeFougereZeitnot)] private const string kEntrelacScupper = "Every right in this work is reserved to Christos Nasioutzikis.";
















		internal void ReanchorOnNextAdvance()
		{
			_reanchorOnNextAdvance = true;
		}

		public void Advance(SpeakerContext context, IAmplitudeAnalysisSettings prosodySettings,
			long targetSample, int sourceRate, bool wantsEnergy, bool wantsF0,
			float rowTimeOffsetSeconds = 0f)
		{
			if (context == null || prosodySettings == null || sourceRate <= 0) return;

			_rowTimeOffset = rowTimeOffsetSeconds;




			if (!_anchored || sourceRate != _sourceRate || _reanchorOnNextAdvance)
			{
				_reanchorOnNextAdvance = false;
				AnchorAt(targetSample, sourceRate);
				return;
			}





			if (targetSample < _nextHopStart - _hopSamples)
			{
				AnchorAt(targetSample, sourceRate);
				return;
			}

			long backlogHops = (targetSample - _nextHopStart) / _hopSamples;




			if (backlogHops > MaxCatchupHops)
			{
				AnchorAt(targetSample, sourceRate);
				return;
			}


			int allowedHops = _pace.HopsAllowed(targetSample - _lastTargetSample, _hopSamples, sourceRate, _lastTargetSample >= 0);
			_lastTargetSample = targetSample;
			if (backlogHops <= 0) return;

			for (int produced = 0; produced < allowedHops && _nextHopStart + _hopSamples <= targetSample; produced++)
			{
				ProduceHop(context, prosodySettings, wantsEnergy, wantsF0);
				_nextHopStart += _hopSamples;
			}
		}






		private void AnchorAt(long positionSample, int sourceRate)
		{
			_sourceRate = sourceRate;
			_hopSamples = Mathf.Max(1, Mathf.RoundToInt(sourceRate * HopSeconds));
			_hopDt = _hopSamples / (float)sourceRate;
			_nextHopStart = (positionSample / _hopSamples) * _hopSamples;
			if (_nextHopStart < 0) _nextHopStart = 0;
			_anchored = true;

			_lastTargetSample = positionSample;
		}




		private void ProduceHop(SpeakerContext context, IAmplitudeAnalysisSettings prosodySettings,
			bool wantsEnergy, bool wantsF0)
		{
			long hopIndex = _nextHopStart / _hopSamples;
			float hopEndTime = (_nextHopStart + _hopSamples) / (float)_sourceRate + _rowTimeOffset;
			bool f0Hop = wantsF0 && (hopIndex % F0HopStride == 0);

			float energy = 0f;
			float f0 = _lastF0;

			if (context.IsAmplitudePinned)
			{


				float pinned = context.FrameAmplitude;
				if (wantsEnergy) energy = pinned;
				if (wantsF0) f0 = context.IsF0Pinned ? context.PinnedF0 : 0f;
				for (int i = 0; i < _lanes.Count; i++)
					if (_lanes[i].Demanded) _lanes[i].Record(hopEndTime, pinned);
			}
			else
			{
				int windowFrames = f0Hop && !context.IsF0Pinned
					? Mathf.Max(context.AnalysisWindowFrames, LiveF0Estimator.RequiredWindowSamples(_sourceRate))
					: context.AnalysisWindowFrames;

				if (!context.TryReadAnalysisWindow(_nextHopStart, _hopSamples, windowFrames,
					ref _window, out int filledFrames, out int channels, out int baseStartFrame))
				{



					if (wantsEnergy)
						energy = _prosodyAnalyzer.ProcessWindow(null, 0, 0, 1, prosodySettings, _hopDt);
					for (int i = 0; i < _lanes.Count; i++)
					{
						var lane = _lanes[i];
						if (lane.Demanded)
							lane.Record(hopEndTime, lane.Analyzer.ProcessWindow(null, 0, 0, 1, lane.Settings, _hopDt));
					}
					if (_feedsSpeakerLevel && context.WantsLevelHops) context.StepLevelHop(hopEndTime, 0f, _hopDt);
					StepAccentDetectors(energy, f0, hopEndTime, energyValid: wantsEnergy, f0Valid: false);
					PublishRow(hopEndTime, energy, f0);
					return;
				}




				int baseFrames = Mathf.Min(filledFrames - baseStartFrame, context.AnalysisWindowFrames);
				int baseIndex = baseStartFrame * channels;
				int baseCount = baseFrames * channels;




				_windowBaseIndex = baseIndex;
				_windowBaseCount = baseCount;
				_windowChannels = channels;
				_windowFillCount++;

				if (wantsEnergy)
					energy = _prosodyAnalyzer.ProcessWindow(_window, baseIndex, baseCount, channels,
						prosodySettings, _hopDt);

				for (int i = 0; i < _lanes.Count; i++)
				{
					var lane = _lanes[i];
					if (lane.Demanded)
						lane.Record(hopEndTime, lane.Analyzer.ProcessWindow(_window, baseIndex, baseCount, channels,
							lane.Settings, _hopDt));
				}

				if (_feedsSpeakerLevel && context.WantsLevelHops)
					context.StepLevelHop(hopEndTime, SpeakerLevelCore.WindowRms(_window, baseIndex, baseFrames, channels), _hopDt);

				if (f0Hop)
				{
					if (context.IsF0Pinned)
					{
						f0 = context.PinnedF0;
					}
					else
					{
						_f0Estimator ??= new LiveF0Estimator();
						f0 = _f0Estimator.Process(_window, filledFrames * channels, channels, _sourceRate);
					}
				}
			}

			if (f0Hop || context.IsAmplitudePinned) _lastF0 = f0;
			StepAccentDetectors(energy, f0, hopEndTime, energyValid: wantsEnergy, f0Valid: f0Hop || (context.IsAmplitudePinned && wantsF0));
			PublishRow(hopEndTime, energy, f0);
		}

		private void PublishRow(float time, float energy, float f0)
		{
			ref var row = ref _ring[(int)(_producedCount % RingCapacity)];
			row.Time = time;
			row.Energy = energy;
			row.F0 = f0;
			_producedCount++;
		}
	}







	internal interface ILiveAnalysisLane
	{

		float LatestValue { get; }










		float ValueAt(float audioTime);




		bool IsServing { get; }



		void SetDemand(bool demanded);


		void Dispose();
	}
}
