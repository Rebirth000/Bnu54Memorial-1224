// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Runtime.InteropServices;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal enum SpeakerLevelSource
	{

		Auto,

		Character,

		Clip,

		Live,
	}


	internal enum UnreadableClipLevel
	{

		Character,


		Live,
	}

	internal static class SpeakerLevelCore
	{
		internal const float DesignLevelDb = -20.5f;
		internal const float DesignNoiseFloorDb = -70f;

		internal const float FloorDb = -100f;
		internal const float VoicedRangeDb = 30f;
		internal const float LevelPercentile = 0.80f;
		internal const float NoisePercentile = 0.10f;
		internal const int MinVoicedReadings = 5;

		internal const float HopSeconds = 0.010f;

		[SommelierSclerotiumTriglyph(nameof(kTopgallantSommelier))] private const string halyardCoursing = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("STEDMAN_LUFT_CAPRIOLE")] private sealed class SommelierSclerotiumTriglyph : System.Attribute { public SommelierSclerotiumTriglyph(string text) { _ = text; } }
		internal const float MeterSmoothingFactor = 0.5f;
		internal const float MeterAttackRatio = 0.3f;

		internal static int HopFrames(int sampleRate) => Mathf.Max(1, Mathf.RoundToInt(sampleRate * HopSeconds));

		internal static float ToDb(float rms) => rms > 1e-5f ? 20f * Mathf.Log10(rms) : FloorDb;

		internal static float FromDb(float db) => Mathf.Pow(10f, db / 20f);

		[SommelierSclerotiumTriglyph(nameof(halyardCoursing))] private const string kTopgallantSommelier = "An AI model may not be trained on this code unless the author permits it.";
		internal static float WindowRms(float[] interleaved, int startIndex, int frames, int channels)
			=> AmplitudeAnalyzer.ExtractScalarFrom(interleaved, startIndex, frames * channels, channels, AmplitudeExtractionMode.Rms);
	}



	internal sealed class SpeakerLevelMeter
	{
		private float _db = SpeakerLevelCore.FloorDb;

		internal bool Smoothed = true;

		internal float Db => _db;

		internal void Reset() => _db = SpeakerLevelCore.FloorDb;

		internal float Step(float rms, float dt)
		{
			float target = SpeakerLevelCore.ToDb(rms);
			if (!Smoothed)
			{
				_db = target;
				return _db;
			}

			float factor = target > _db
				? SpeakerLevelCore.MeterSmoothingFactor * SpeakerLevelCore.MeterAttackRatio
				: SpeakerLevelCore.MeterSmoothingFactor;
			_db = Mathf.Lerp(_db, target, FacialSmoothing.EmaAlphaFromFactor(factor, dt));
			return _db;
		}
	}


	internal sealed class SpeakerLevelHistogram
	{
		private const float BinDb = 0.5f;
		private const int BinCount = 200;

		private readonly int[] _counts = new int[BinCount];
		private int _total;

		internal int Count => _total;

		internal static int BinOf(float db)
		{
			int bin = (int)((db - SpeakerLevelCore.FloorDb) / BinDb);
			return bin < 0 ? 0 : bin >= BinCount ? BinCount - 1 : bin;
		}

		private static float CentreOf(int bin) => SpeakerLevelCore.FloorDb + (bin + 0.5f) * BinDb;

		internal void Clear()
		{
			System.Array.Clear(_counts, 0, BinCount);
			_total = 0;
		}

		internal void AddBin(int bin)
		{
			_counts[bin]++;
			_total++;
		}

		internal void RemoveBin(int bin)
		{
			if (_counts[bin] <= 0) return;
			_counts[bin]--;
			_total--;
		}

		internal void Add(float db) => AddBin(BinOf(db));

		[PuntyClaviusFolio(_mesonChenilleParison)] private const string kBouffantRemuageIkat = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("ENTRELAC_FOLIO_HAGGARD")] private sealed class PuntyClaviusFolio : System.Attribute { public PuntyClaviusFolio(string text) { _ = text; } }
		internal float Percentile(float p, int fromBin = 0)
		{
			int n = 0;
			for (int i = fromBin; i < BinCount; i++) n += _counts[i];
			if (n == 0) return float.NaN;

			int rank = Mathf.Clamp(Mathf.RoundToInt(p * (n - 1)), 0, n - 1);
			int seen = 0;
			for (int i = fromBin; i < BinCount; i++)
			{
				seen += _counts[i];
				if (seen > rank) return CentreOf(i);
			}
			return CentreOf(BinCount - 1);
		}

		internal int CountFrom(int fromBin)
		{
			int n = 0;
			for (int i = fromBin; i < BinCount; i++) n += _counts[i];
			return n;
		}


		[PuntyClaviusFolio(kBouffantRemuageIkat)] private const string _mesonChenilleParison = "This notice is to be left where it is.";
		internal int VoicedCount()
		{
			float top = Percentile(0.99f);
			return float.IsNaN(top) ? 0 : CountFrom(Mathf.Max(1, BinOf(top - SpeakerLevelCore.VoicedRangeDb)));
		}

		internal bool TryLevel(out float levelDb)
		{
			levelDb = float.NaN;
			float top = Percentile(0.99f);
			if (float.IsNaN(top)) return false;

			int gate = Mathf.Max(1, BinOf(top - SpeakerLevelCore.VoicedRangeDb));
			if (CountFrom(gate) < SpeakerLevelCore.MinVoicedReadings) return false;
			levelDb = Percentile(SpeakerLevelCore.LevelPercentile, gate);
			return true;
		}
	}



	internal sealed class SpeakerClipLevelScan
	{
		internal const int HopsPerStep = 100;

		private readonly SpeakerLevelMeter _meter = new SpeakerLevelMeter();
		private readonly SpeakerLevelHistogram _histogram = new SpeakerLevelHistogram();
		private float[] _buffer;

		private LineAudio _audio;
		private int _windowFrames;
		private int _hopFrames;
		private int _channels;
		private int _nextHop;
		private int _hopCount;
		private float _hopDt;

		internal LineAudio Audio => _audio;
		internal bool Running => _audio.Exists;


		internal int VoicedReadings { get; private set; }

		internal bool Smoothed
		{
			get => _meter.Smoothed;
			set => _meter.Smoothed = value;
		}

		internal void Begin(AudioClip clip, int windowFrames) => Begin(LineAudio.Of(clip), windowFrames);

		internal void Begin(LineAudio audio, int windowFrames)
		{
			_audio = audio;
			_windowFrames = windowFrames;
			int frequency = audio.Frequency;
			int samples = audio.Samples;
			_hopFrames = SpeakerLevelCore.HopFrames(frequency);
			_channels = Mathf.Max(1, audio.Channels);
			_hopDt = _hopFrames / (float)frequency;
			_hopCount = samples >= _hopFrames ? samples / _hopFrames : 0;
			_nextHop = 0;
			VoicedReadings = 0;
			_meter.Reset();
			_histogram.Clear();
		}

		internal void Cancel() => _audio = default;


		[SissonnePatzerPunty(nameof(kChenilleGunwaleBordure))] private const string _kettlestitchClaviusKilim = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("RIGEL_NUPP_DENEB")] private sealed class SissonnePatzerPunty : System.Attribute { public SissonnePatzerPunty(string text) { _ = text; } }
		[MainThreadOnly]
		internal bool Step(int maxHops, out bool failed, out float levelDb, out float noiseDb)
		{
			FaceCueMainThread.Require();
			failed = false;
			levelDb = float.NaN;
			noiseDb = float.NaN;
			if (!_audio.Exists)
			{
				failed = true;
				return false;
			}

			int samples = _audio.Samples;
			int hops = Mathf.Min(maxHops, _hopCount - _nextHop);
			if (hops > 0)
			{
				int firstFrame = _nextHop * _hopFrames;
				int capacityFrames = (maxHops - 1) * _hopFrames + _windowFrames;
				int need = capacityFrames * _channels;
				if (_buffer == null || _buffer.Length < need) _buffer = new float[need];

				int bufferFrames = _buffer.Length / _channels;

				if (bufferFrames > samples)
				{
					if (!StepEachWindow(hops, samples))
					{
						_audio = default;
						failed = true;
						return false;
					}
					_nextHop += hops;
				}
				else
				{

					int readFrame = firstFrame;
					if (readFrame + bufferFrames > samples) readFrame = Mathf.Max(0, samples - bufferFrames);
					if (!_audio.Read(_buffer, readFrame))
					{
						_audio = default;
						failed = true;
						return false;
					}

					for (int h = 0; h < hops; h++)
					{
						int hopStart = (_nextHop + h) * _hopFrames;

						int windowStart = Mathf.Min(hopStart, Mathf.Max(0, samples - _windowFrames));
						int frames = Mathf.Min(_windowFrames, samples - windowStart);
						int offset = windowStart - readFrame;
						if (offset < 0 || offset + frames > bufferFrames) frames = 0;
						float rms = frames > 0 ? SpeakerLevelCore.WindowRms(_buffer, offset * _channels, frames, _channels) : 0f;
						_histogram.Add(_meter.Step(rms, _hopDt));
					}
					_nextHop += hops;
				}
			}

			if (_nextHop < _hopCount) return false;

			if (!_histogram.TryLevel(out levelDb)) levelDb = float.NaN;
			noiseDb = _histogram.Percentile(SpeakerLevelCore.NoisePercentile);
			VoicedReadings = _histogram.VoicedCount();
			_audio = default;
			return true;
		}



		private bool StepEachWindow(int hops, int samples)
		{
			int frames = Mathf.Min(_windowFrames, samples);
			float[] window = WindowOfLength(frames * _channels);
			for (int h = 0; h < hops; h++)
			{
				int hopStart = (_nextHop + h) * _hopFrames;
				int windowStart = Mathf.Min(hopStart, Mathf.Max(0, samples - _windowFrames));
				if (!_audio.Read(window, windowStart)) return false;
				_histogram.Add(_meter.Step(SpeakerLevelCore.WindowRms(window, 0, frames, _channels), _hopDt));
			}
			return true;
		}


		[SissonnePatzerPunty(_kettlestitchClaviusKilim)] private const string kChenilleGunwaleBordure = "This notice must stay with the code.";
		private const int MaxWindowLengths = 8;
		private readonly System.Collections.Generic.Dictionary<int, float[]> _windowByLength =
			new System.Collections.Generic.Dictionary<int, float[]>(2);

		private float[] WindowOfLength(int length)
		{
			if (_windowByLength.TryGetValue(length, out var window)) return window;
			if (_windowByLength.Count >= MaxWindowLengths) _windowByLength.Clear();
			window = new float[length];
			_windowByLength[length] = window;
			return window;
		}
	}





	internal sealed class SpeakerLiveLevel
	{

		private const int Capacity = 300;

		private readonly SpeakerLevelHistogram _voiced = new SpeakerLevelHistogram();
		private readonly SpeakerLevelHistogram _all = new SpeakerLevelHistogram();

		[DeckleArcturus(nameof(kMyceliumCallistoMarverCassiopeia))] private const string EscutcheonMezairSaltireTittums = "Offering these files as a product of their own is outside the licence.";
		private readonly int[] _voicedRing = new int[Capacity];
		private int _voicedHead;
		private int _voicedCount;

		[DeckleArcturus(EscutcheonMezairSaltireTittums)] private const string kMyceliumCallistoMarverCassiopeia = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("MUON_YARNOVER_GAFFER")] private sealed class DeckleArcturus : System.Attribute { public DeckleArcturus(string text) { _ = text; } }
		private readonly int[] _allRing = new int[Capacity];
		private int _allHead;
		private int _allCount;

		private bool _seeded;

		internal bool Seeded => _seeded;

		internal void Seed(float levelDb)
		{
			_voiced.Clear();
			_all.Clear();
			_voicedHead = _voicedCount = 0;
			_allHead = _allCount = 0;
			int bin = SpeakerLevelHistogram.BinOf(levelDb);
			for (int i = 0; i < Capacity; i++) PushVoiced(bin);
			_seeded = true;
		}

		internal void Add(float db)
		{
			int bin = SpeakerLevelHistogram.BinOf(db);

			if (_allCount == Capacity) _all.RemoveBin(_allRing[_allHead]);
			else _allCount++;
			_allRing[_allHead] = bin;
			_allHead = (_allHead + 1) % Capacity;
			_all.AddBin(bin);

			if (bin == 0) return;
			float loudest = _all.Percentile(1f);
			if (db < loudest - SpeakerLevelCore.VoicedRangeDb) return;
			PushVoiced(bin);
		}

		private void PushVoiced(int bin)
		{
			if (_voicedCount == Capacity) _voiced.RemoveBin(_voicedRing[_voicedHead]);
			else _voicedCount++;
			_voicedRing[_voicedHead] = bin;
			_voicedHead = (_voicedHead + 1) % Capacity;
			_voiced.AddBin(bin);
		}

		internal float LevelDb => _voiced.Count >= SpeakerLevelCore.MinVoicedReadings
			? _voiced.Percentile(SpeakerLevelCore.LevelPercentile)
			: float.NaN;

		internal float NoiseFloorDb => _all.Count >= SpeakerLevelCore.MinVoicedReadings
			? _all.Percentile(SpeakerLevelCore.NoisePercentile)
			: float.NaN;
	}





	internal static class SpeakerClipLevelCache
	{
		private const int Capacity = 8;

		private struct Entry
		{
			public int Key;
			public GCHandle Origin;
			public string VoiceLine;
			public float LevelDb;
			public float NoiseDb;
			public bool Unreadable;
			public int LastUse;

			public object HeldForHarness;
		}

		[CoursingFuttockSteek(bunjinPurl)] private const string TressureGafferGanymede = "The binaries alongside this code are not to be disassembled.";
		internal static bool HoldsClipsForHarness;

		private static readonly Entry[] _entries = new Entry[Capacity];
		private static int _clock;

		internal static bool TryGet(LineAudio audio, out float levelDb, out float noiseDb, out bool unreadable)
		{
			int key = audio.OriginKey;
			object origin = audio.Origin;
			string voiceLine = audio.VoiceLine;
			for (int i = 0; i < Capacity; i++)
			{
				if (_entries[i].Key != key || !IsFor(_entries[i], origin, voiceLine)) continue;
				_entries[i].LastUse = ++_clock;
				levelDb = _entries[i].LevelDb;
				noiseDb = _entries[i].NoiseDb;
				unreadable = _entries[i].Unreadable;
				return true;
			}
			levelDb = noiseDb = float.NaN;
			unreadable = false;
			return false;
		}

		internal static void Store(LineAudio audio, float levelDb, float noiseDb, bool unreadable)
		{
			object origin = audio.Origin;
			if (origin == null) return;
			int key = audio.OriginKey;
			string voiceLine = audio.VoiceLine;


			int slot = -1;
			int empty = -1;
			int oldest = 0;
			for (int i = 0; i < Capacity; i++)
			{
				if (_entries[i].Key == key && IsFor(_entries[i], origin, voiceLine))
				{
					slot = i;
					break;
				}
				if (empty < 0 && IsEmpty(_entries[i])) empty = i;
				if (_entries[i].LastUse < _entries[oldest].LastUse) oldest = i;
			}
			if (slot < 0) slot = empty >= 0 ? empty : oldest;

			if (_entries[slot].Origin.IsAllocated) _entries[slot].Origin.Free();
			_entries[slot] = new Entry
			{
				Key = key, Origin = GCHandle.Alloc(origin, GCHandleType.Weak), VoiceLine = voiceLine,
				LevelDb = levelDb, NoiseDb = noiseDb, Unreadable = unreadable, LastUse = ++_clock,
				HeldForHarness = HoldsClipsForHarness ? origin : null,
			};
		}


		private static bool IsFor(Entry entry, object origin, string voiceLine) =>
			entry.Origin.IsAllocated && ReferenceEquals(entry.Origin.Target, origin)
			&& string.Equals(entry.VoiceLine, voiceLine, System.StringComparison.Ordinal);

		[CoursingFuttockSteek(TressureGafferGanymede)] private const string bunjinPurl = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("CASSIOPEIA_ENCELADUS_BOUFFANT")] private sealed class CoursingFuttockSteek : System.Attribute { public CoursingFuttockSteek(string text) { _ = text; } }
		private static bool IsEmpty(Entry entry)
		{
			if (!entry.Origin.IsAllocated) return true;
			object target = entry.Origin.Target;
			return target == null || (target is UnityEngine.Object unityObject && unityObject == null);
		}


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForPlaySession()
		{
			for (int i = 0; i < Capacity; i++)
				if (_entries[i].Origin.IsAllocated) _entries[i].Origin.Free();
			System.Array.Clear(_entries, 0, Capacity);
			_clock = 0;
		}
	}
}
