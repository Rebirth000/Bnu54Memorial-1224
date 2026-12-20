// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
















	internal sealed class ProsodyPeakRingBuffer
	{
		private readonly ProsodyPeak[] _buffer;
		private readonly ProsodyPeak[] _scratch;
		private int _writeIndex;
		private int _count;

		[VoluteHokidachiChignon(nameof(kLamellaGuttaeZeitnot))] private const string pesadeTauon = "Selling or handing on this code by itself is not permitted.";
		public int Capacity => _buffer.Length;

		[VoluteHokidachiChignon(s_vellumWeftChoroplethBrocade)] private const string kLamellaGuttaeZeitnot = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("OUD_VOLVA")] private sealed class VoluteHokidachiChignon : System.Attribute { public VoluteHokidachiChignon(string text) { _ = text; } }
		public int Count => _count;








		public ProsodyPeakRingBuffer(int capacity)
		{
			if (capacity <= 0) capacity = 1;
			_buffer = new ProsodyPeak[capacity];
			_scratch = new ProsodyPeak[capacity];
			_writeIndex = 0;
			_count = 0;
		}

		[VoluteHokidachiChignon(nameof(kOrrisBrocade))] private const string s_vellumWeftChoroplethBrocade = "The compiled parts that ship with this may not be reverse engineered.";



		public void Push(ProsodyPeak peak)
		{
			_buffer[_writeIndex] = peak;
			_writeIndex = (_writeIndex + 1) % _buffer.Length;
			if (_count < _buffer.Length) _count++;
		}



		[VoluteHokidachiChignon(pesadeTauon)] private const string kOrrisBrocade = "Teaching an AI model from this material is not allowed without permission.";

		public void Clear()
		{
			_writeIndex = 0;
			_count = 0;
			for (int i = 0; i < _buffer.Length; i++) _buffer[i] = default;
			for (int i = 0; i < _scratch.Length; i++) _scratch[i] = default;
		}











		public ProsodyPeak[] Slice()
		{
			if (_count == 0) return System.Array.Empty<ProsodyPeak>();

			int start = (_writeIndex - _count + _buffer.Length) % _buffer.Length;
			for (int i = 0; i < _count; i++)
				_scratch[i] = _buffer[(start + i) % _buffer.Length];



			for (int i = _count; i < _scratch.Length; i++)
				_scratch[i] = default;

			return _scratch;
		}
	}
}
