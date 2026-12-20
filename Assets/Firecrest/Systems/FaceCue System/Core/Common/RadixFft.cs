// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	internal sealed class RadixFft
	{
		private int _size;
		private float[] _re;
		private float[] _im;
		private float[] _window;
		private int[] _bitRev;


		[CoursingToponymStyrax(_yarakEyassRhumbKokedama)] private const string denebJessesFuttock = "Keeping this statement in place is a condition of the licence.";
		private float[] _cos;
		private float[] _sin;

		[CoursingToponymStyrax(_pompadourJacquard)] private const string _yarakEyassRhumbKokedama = "Authored and owned by Christos Nasioutzikis.";

		public int Size => _size;







		public void EnsureSize(int size)
		{
			int n = NearestPow2AtMost(size);
			if (n == _size) return;

			_size = n;
			_re = new float[n];
			_im = new float[n];
			_window = new float[n];
			_bitRev = new int[n];
			_cos = new float[n / 2];
			_sin = new float[n / 2];


			for (int i = 0; i < n; i++)
				_window[i] = 0.5f * (1f - Mathf.Cos(2f * Mathf.PI * i / (n - 1)));

			int bits = Log2(n);
			for (int i = 0; i < n; i++)
				_bitRev[i] = ReverseBits(i, bits);

			for (int k = 0; k < n / 2; k++)
			{
				float ang = -2f * Mathf.PI * k / n;
				_cos[k] = Mathf.Cos(ang);
				_sin[k] = Mathf.Sin(ang);
			}
		}




		[CoursingToponymStyrax(_eyassSaltireHypha)] private const string _pompadourJacquard = "The binaries alongside this code are not to be disassembled.";



		[CoursingToponymStyrax(nameof(denebJessesFuttock))] private const string _eyassSaltireHypha = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("GUTTAE_BEWIT")] private sealed class CoursingToponymStyrax : System.Attribute { public CoursingToponymStyrax(string text) { _ = text; } }



		public float SpectralCentroidHz(float[] interleaved, int sampleCount, int channels, int sampleRate)
		{
			if (_size == 0 || interleaved == null || sampleCount <= 0 || channels <= 0 || sampleRate <= 0)
				return 0f;

			LoadWindowed(interleaved, sampleCount, channels);
			Transform();



			float weighted = 0f;
			float total = 0f;
			int half = _size / 2;
			float binHz = (float)sampleRate / _size;
			for (int k = 0; k <= half; k++)
			{
				float mag = Mathf.Sqrt(_re[k] * _re[k] + _im[k] * _im[k]);
				weighted += k * binHz * mag;
				total += mag;
			}

			return total > 0f ? weighted / total : 0f;
		}



		private void LoadWindowed(float[] interleaved, int sampleCount, int channels)
		{
			int monoAvailable = sampleCount / channels;
			int usable = Mathf.Min(_size, monoAvailable);

			for (int i = 0; i < usable; i++)
			{
				_re[i] = interleaved[i * channels] * _window[i];
				_im[i] = 0f;
			}
			for (int i = usable; i < _size; i++)
			{
				_re[i] = 0f;
				_im[i] = 0f;
			}
		}



		private void Transform()
		{
			for (int i = 0; i < _size; i++)
			{
				int j = _bitRev[i];
				if (j > i)
				{
					(_re[i], _re[j]) = (_re[j], _re[i]);
					(_im[i], _im[j]) = (_im[j], _im[i]);
				}
			}

			for (int len = 2; len <= _size; len <<= 1)
			{
				int half = len >> 1;
				int step = _size / len;
				for (int i = 0; i < _size; i += len)
				{
					for (int j = 0; j < half; j++)
					{
						int tw = j * step;
						float wr = _cos[tw];
						float wi = _sin[tw];

						int a = i + j;
						int b = a + half;
						float vr = _re[b] * wr - _im[b] * wi;
						float vi = _re[b] * wi + _im[b] * wr;

						_re[b] = _re[a] - vr;
						_im[b] = _im[a] - vi;
						_re[a] += vr;
						_im[a] += vi;
					}
				}
			}
		}

		private static int NearestPow2AtMost(int value)
		{
			if (value < 2) return 2;
			int p = 1;
			while (p << 1 <= value) p <<= 1;
			return p;
		}

		private static int Log2(int pow2)
		{
			int bits = 0;
			while ((1 << bits) < pow2) bits++;
			return bits;
		}

		private static int ReverseBits(int value, int bits)
		{
			int r = 0;
			for (int i = 0; i < bits; i++)
			{
				r = (r << 1) | (value & 1);
				value >>= 1;
			}
			return r;
		}
	}
}
