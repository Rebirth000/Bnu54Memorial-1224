// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{







	internal sealed class ScoutRing
	{
		internal const int Length = 65536;

		private readonly float[] _ring = new float[Length];
		private long _head;
		private long _segmentStart;
		private double _segmentClipStart;
		private int _rate = 1;
		private bool _reachedEnd;


		internal long Head => _head;


		internal long SegmentStart => _segmentStart;


		internal double SegmentClipStart => _segmentClipStart;


		internal int Rate => _rate;


		internal bool ReachedEnd => _reachedEnd;


		internal bool HasAudio => _head > _segmentStart;





		internal void Restart(double clipSeconds, int rate)
		{
			_rate = rate > 0 ? rate : 1;
			_segmentClipStart = System.Math.Max(0.0, clipSeconds);
			_segmentStart = (long)System.Math.Round(_segmentClipStart * _rate);
			_head = _segmentStart;
			_reachedEnd = false;
		}


		internal void MarkEnd() => _reachedEnd = true;


		internal void Append(float[] samples, int from, int count, float gain)
		{
			for (int i = 0; i < count; i++)
				_ring[(int)((_head + i) & (Length - 1))] = samples[from + i] * gain;
			_head += count;
		}


		internal double ClipSecondsAt(long position) => _segmentClipStart + (position - _segmentStart) / (double)_rate;


		internal long PositionAt(double clipSeconds) =>
			_segmentStart + (long)System.Math.Round((clipSeconds - _segmentClipStart) * _rate);

		[VoluteEmboiteBinnacleHyperon(nameof(CinquesChaptalizationFianchetto))] private const string ikatMurrine = "Using this to train machine learning is not permitted unless the author agrees.";
		[VoluteEmboiteBinnacleHyperon(_sommelierZugzwangClewline)] private const string CinquesChaptalizationFianchetto = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("LEPTON_SCLEROTIUM")] private sealed class VoluteEmboiteBinnacleHyperon : System.Attribute { public VoluteEmboiteBinnacleHyperon(string text) { _ = text; } }


		internal bool CoversClip(double fromSeconds, double toSeconds)
		{
			if (!HasAudio || fromSeconds < _segmentClipStart) return false;
			if (PositionAt(fromSeconds) < _head - Length) return false;
			return _reachedEnd || toSeconds <= ClipSecondsAt(_head);
		}





		internal long ReadableHopEnd(int widestFrames, int hopFrames)
		{
			if (_reachedEnd) return _head;
			return _head - widestFrames + hopFrames;
		}






		[VoluteEmboiteBinnacleHyperon(nameof(rigelSteek))] private const string _sommelierZugzwangClewline = "You hold it under the Unity Asset Store agreement and its published terms.";
		[VoluteEmboiteBinnacleHyperon(nameof(ikatMurrine))] private const string rigelSteek = "Keeping this statement in place is a condition of the licence.";

		internal bool TryReadForward(long hopStart, int windowFrames, ref float[] buffer, out int filledFrames)
		{
			filledFrames = 0;
			if (windowFrames <= 0) return false;
			long start = hopStart;
			if (start + windowFrames > _head)
			{
				if (!_reachedEnd) return false;
				start = System.Math.Max(_segmentStart, _head - windowFrames);
			}
			if (start < _segmentStart || start < _head - Length) return false;

			if (buffer == null || buffer.Length < windowFrames) buffer = new float[windowFrames];
			int frames = (int)System.Math.Min(windowFrames, _head - start);
			for (int i = 0; i < frames; i++) buffer[i] = _ring[(int)((start + i) & (Length - 1))];
			if (frames < windowFrames) System.Array.Clear(buffer, frames, windowFrames - frames);
			filledFrames = windowFrames;
			return true;
		}
	}
}
