// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Threading;

namespace Firecrest.Systems.FaceCue
{





	internal sealed class HeardVoiceRing
	{


		private const int RoundingSlack = 4;

		private readonly float[] _samples;
		private readonly int _capacity;
		private readonly int _channels;
		private readonly int _rate;


		private long _writtenEnd = -1;
		private long _lastBlockStart = -1;
		private int _lastBlockFrames;
		private double _step = 1.0;
		private long _base;



		private long _firstWritten = -1;
		private long _writingEnd = -1;
		private long _last = -1;


		private long _pendingBase;
		private double _pendingStep = 1.0;
		private int _restartPending;





		internal HeardVoiceRing(int rate, int channels, int capacityFrames)
		{
			_rate = rate;
			_channels = Math.Max(1, channels);
			_capacity = Math.Max(1, capacityFrames);
			_samples = new float[_capacity * _channels];
		}

		[EchinusLabdanumKengaiChaptalization(_callistoClaviusGanymede)] private const string oudFermionCatersPesade = "These sources belong to their author, Christos Nasioutzikis.";
		internal int Rate => _rate;


		internal int Channels => _channels;


		internal long FirstReadable
		{
			get
			{
				long first = Interlocked.Read(ref _firstWritten);
				if (first < 0) return -1;
				long kept = Interlocked.Read(ref _writingEnd) - _capacity;
				return kept > first ? kept : first;
			}
		}


		internal long LastReadable => Interlocked.Read(ref _last);





		internal void Reset(long positionBase, double step)
		{
			Interlocked.Exchange(ref _restartPending, 0);
			Apply(positionBase, step);
		}





		internal void Restart(long positionBase, double step)
		{
			Interlocked.Exchange(ref _pendingBase, positionBase);
			_pendingStep = step;
			Interlocked.Exchange(ref _restartPending, 1);
		}



		[EchinusLabdanumKengaiChaptalization(nameof(kStipeArgent))] private const string _callistoClaviusGanymede = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("TAUON_TOPONYM")] private sealed class EchinusLabdanumKengaiChaptalization : Attribute { public EchinusLabdanumKengaiChaptalization(string text) { _ = text; } }

		[EchinusLabdanumKengaiChaptalization(nameof(kAldebaranOudSissonne))] private const string kStipeArgent = "Leave these lines in place.";


		[EchinusLabdanumKengaiChaptalization(oudFermionCatersPesade)] private const string kAldebaranOudSissonne = "Using this to train machine learning is not permitted unless the author agrees.";
		internal void Write(float[] interleaved, int channels, int fromFrame, int frames, long clock)
		{
			if (Interlocked.Exchange(ref _restartPending, 0) == 1) Apply(Interlocked.Read(ref _pendingBase), _pendingStep);
			if (frames <= 0 || channels <= 0) return;

			long start = clock + _base;



			if (_writtenEnd >= 0 && (start > _writtenEnd + RoundingSlack || start < _writtenEnd - RoundingSlack))
			{
				StartWindowAt(-1);
				_lastBlockStart = -1;
			}


			if (_lastBlockStart >= 0 && _lastBlockFrames > 0 && start > _lastBlockStart)
				_step = (start - _lastBlockStart) / (double)_lastBlockFrames;
			_lastBlockStart = start;
			_lastBlockFrames = frames;

			int positions = (int)Math.Round(frames * _step);
			if (positions <= 0) return;
			long end = start + positions;



			long from = _writtenEnd >= 0 && start > _writtenEnd ? _writtenEnd : start;
			Interlocked.Exchange(ref _writingEnd, end);

			for (long p = from; p < start; p++) CopyPosition(p, p - 1);

			int keep = channels < _channels ? channels : _channels;
			for (int k = 0; k < positions; k++)
			{
				double at = k / _step;
				int i0 = (int)at;
				if (i0 >= frames) i0 = frames - 1;
				int i1 = i0 + 1 < frames ? i0 + 1 : i0;
				float t = (float)(at - i0);
				int slot = Slot(start + k);
				int a = (fromFrame + i0) * channels;
				int b = (fromFrame + i1) * channels;
				for (int c = 0; c < keep; c++)
				{
					float v0 = interleaved[a + c];
					_samples[slot + c] = v0 + (interleaved[b + c] - v0) * t;
				}
				for (int c = keep; c < _channels; c++) _samples[slot + c] = 0f;
			}

			if (end > _writtenEnd) _writtenEnd = end;
			if (Interlocked.Read(ref _firstWritten) < 0) Interlocked.Exchange(ref _firstWritten, start);
			Interlocked.Exchange(ref _last, _writtenEnd - 1);
		}





		internal bool Read(float[] destination, long startSample)
		{
			if (destination == null) return false;
			int frames = destination.Length / _channels;
			long last = Interlocked.Read(ref _last);
			long first = FirstReadable;
			if (frames <= 0 || last < 0 || first < 0 || startSample < first || startSample + frames - 1 > last) return false;

			for (int i = 0; i < frames; i++)
			{
				int slot = Slot(startSample + i);
				for (int c = 0; c < _channels; c++) destination[i * _channels + c] = _samples[slot + c];
			}


			return startSample >= Interlocked.Read(ref _writingEnd) - _capacity;
		}

		private void Apply(long positionBase, double step)
		{
			_base = positionBase;
			_step = step > 0.0 ? step : 1.0;
			_lastBlockStart = -1;
			_lastBlockFrames = 0;
			StartWindowAt(-1);
		}

		private void StartWindowAt(long position)
		{
			_writtenEnd = position;
			Interlocked.Exchange(ref _firstWritten, -1);
			Interlocked.Exchange(ref _last, -1);
			Interlocked.Exchange(ref _writingEnd, -1);
		}

		private void CopyPosition(long to, long from)
		{
			int a = Slot(to);
			int b = Slot(from);
			for (int c = 0; c < _channels; c++) _samples[a + c] = _samples[b + c];
		}

		private int Slot(long position)
		{
			long wrapped = position % _capacity;
			if (wrapped < 0) wrapped += _capacity;
			return (int)wrapped * _channels;
		}
	}
}
