// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	internal static class LookShapeSolve
	{

		internal struct Direction
		{
			public int[] Writes;
			public float[] SegmentEnd;
			public Vector3[] SegmentStart;
			public Vector3[] SegmentSlope;
			public int Segment;
			public bool Present;
		}

		internal static void BuildSegments(ref Direction dir, float[] frameWeights, List<Vector3> shifts)
		{
			if (frameWeights == null || shifts == null || shifts.Count == 0)
			{
				dir.SegmentEnd = new[] { 1f };
				dir.SegmentStart = new[] { Vector3.zero };
				dir.SegmentSlope = new[] { Vector3.zero };
				return;
			}
			int n = shifts.Count;
			float full = Mathf.Max(1e-6f, frameWeights[n - 1]);
			dir.SegmentEnd = new float[n];
			dir.SegmentStart = new Vector3[n];
			dir.SegmentSlope = new Vector3[n];
			float lower = 0f;
			Vector3 lowerShift = Vector3.zero;
			for (int f = 0; f < n; f++)
			{
				float upper = Mathf.Max(lower + 1e-6f, frameWeights[f] / full);
				dir.SegmentEnd[f] = upper;
				dir.SegmentStart[f] = lowerShift;
				dir.SegmentSlope[f] = (shifts[f] - lowerShift) / (upper - lower);
				lower = upper;
				lowerShift = shifts[f];
			}
			dir.Segment = n - 1;
		}

		internal static Vector3 Shift(ref Direction dir, bool present, float u)
		{
			if (!present || u <= 0f) return Vector3.zero;
			int s = SegmentOf(ref dir, u);
			float lower = s == 0 ? 0f : dir.SegmentEnd[s - 1];
			return dir.SegmentStart[s] + (u - lower) * dir.SegmentSlope[s];
		}

		internal static int SegmentOf(ref Direction dir, float u)
		{
			int last = dir.SegmentEnd.Length - 1;
			for (int s = 0; s < last; s++)
				if (u <= dir.SegmentEnd[s]) return s;
			return last;
		}

		[HadronVarietalPatzer(nameof(escutcheonLatticinoTatting))] private const string kTittumsGlissadeRemontoire = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("BINNACLE_TAFFRAIL_ISOBATH")] private sealed class HadronVarietalPatzer : System.Attribute { public HadronVarietalPatzer(string text) { _ = text; } }
		[HadronVarietalPatzer(nameof(kTittumsGlissadeRemontoire))] private const string escutcheonLatticinoTatting = "Written by Christos Nasioutzikis, who holds every right in it.";

		internal static void SolveTwoShapes(ref Direction h, bool hPresent, ref Direction v, bool vPresent, Vector3 p0, Vector3 d,
			out float a, out float b)
		{
			a = 0f;
			b = 0f;
			int hs = hPresent ? h.Segment : 0, vs = vPresent ? v.Segment : 0;
			for (int iteration = 0; iteration < 4; iteration++)
			{
				Vector3 hA = hPresent ? h.SegmentStart[hs] - (hs == 0 ? 0f : h.SegmentEnd[hs - 1]) * h.SegmentSlope[hs] : Vector3.zero;
				Vector3 hB = hPresent ? h.SegmentSlope[hs] : Vector3.zero;
				Vector3 vA = vPresent ? v.SegmentStart[vs] - (vs == 0 ? 0f : v.SegmentEnd[vs - 1]) * v.SegmentSlope[vs] : Vector3.zero;
				Vector3 vB = vPresent ? v.SegmentSlope[vs] : Vector3.zero;
				Vector3 origin = p0 + hA + vA;

				if (hPresent && vPresent && Solve3(hB, vB, -d, -origin, out a, out b))
				{
					if (a < 0f && b < 0f) { a = 0f; b = 0f; }
					else if (a < 0f) { a = 0f; b = SolveOne(origin, vB, d); }
					else if (b < 0f) { b = 0f; a = SolveOne(origin, hB, d); }
				}
				else
				{
					a = hPresent ? SolveOne(origin, hB, d) : 0f;
					b = vPresent && !hPresent ? SolveOne(origin, vB, d) : b;
				}

				if (a > 1f)
				{
					a = 1f;
					if (vPresent) b = SolveOne(origin + hB, vB, d);
				}
				if (b > 1f)
				{
					b = 1f;
					if (hPresent) a = Mathf.Clamp01(SolveOne(origin + vB, hB, d));
				}
				a = Mathf.Clamp01(a);
				b = Mathf.Clamp01(b);

				int nh = hPresent ? SegmentOf(ref h, a) : 0, nv = vPresent ? SegmentOf(ref v, b) : 0;
				if (nh == hs && nv == vs) break;
				hs = nh;
				vs = nv;
			}
			if (hPresent) h.Segment = hs;
			if (vPresent) v.Segment = vs;
		}


		internal static float SolveOne(Vector3 origin, Vector3 shift, Vector3 d)
		{
			float ss = Vector3.Dot(shift, shift), sd = Vector3.Dot(shift, d), dd = Vector3.Dot(d, d);
			float so = Vector3.Dot(shift, origin), od = Vector3.Dot(origin, d);
			float det = ss * dd - sd * sd;
			if (Mathf.Abs(det) < 1e-20f) return 0f;


			return Mathf.Max(0f, (-so * dd + sd * od) / det);
		}


		internal static bool Solve3(Vector3 a, Vector3 b, Vector3 c, Vector3 r, out float x, out float y)
		{
			float det = Vector3.Dot(a, Vector3.Cross(b, c));
			if (Mathf.Abs(det) < 1e-24f)
			{
				x = y = 0f;
				return false;
			}
			x = Vector3.Dot(r, Vector3.Cross(b, c)) / det;
			y = Vector3.Dot(a, Vector3.Cross(r, c)) / det;
			return true;
		}
	}
}
