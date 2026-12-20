// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


	internal static class LookShapeMeasure
	{











		internal static Quaternion RigidRotation(List<Vector3> p, List<Vector3> q, out Vector3 pCentre, out Vector3 qCentre,
			out float rmsMm)
		{
			int n = p.Count;
			pCentre = qCentre = Vector3.zero;
			rmsMm = float.NaN;
			if (n < 3 || q.Count != n) return Quaternion.identity;

			double pcx = 0, pcy = 0, pcz = 0, qcx = 0, qcy = 0, qcz = 0;
			for (int i = 0; i < n; i++)
			{
				pcx += p[i].x; pcy += p[i].y; pcz += p[i].z;
				qcx += q[i].x; qcy += q[i].y; qcz += q[i].z;
			}
			pcx /= n; pcy /= n; pcz /= n; qcx /= n; qcy /= n; qcz /= n;

			double sxx = 0, sxy = 0, sxz = 0, syx = 0, syy = 0, syz = 0, szx = 0, szy = 0, szz = 0;
			for (int i = 0; i < n; i++)
			{
				double px = p[i].x - pcx, py = p[i].y - pcy, pz = p[i].z - pcz;
				double qx = q[i].x - qcx, qy = q[i].y - qcy, qz = q[i].z - qcz;
				sxx += px * qx; sxy += px * qy; sxz += px * qz;
				syx += py * qx; syy += py * qy; syz += py * qz;
				szx += pz * qx; szy += pz * qy; szz += pz * qz;
			}
			var m = new double[4, 4]
			{
				{ sxx + syy + szz, syz - szy, szx - sxz, sxy - syx },
				{ syz - szy, sxx - syy - szz, sxy + syx, szx + sxz },
				{ szx - sxz, sxy + syx, -sxx + syy - szz, syz + szy },
				{ sxy - syx, szx + sxz, syz + szy, -sxx - syy + szz },
			};
			var vec = new double[4, 4];
			for (int i = 0; i < 4; i++) vec[i, i] = 1;
			for (int sweep = 0; sweep < 60; sweep++)
			{
				double off = 0;
				for (int a = 0; a < 4; a++)
					for (int b = a + 1; b < 4; b++) off += m[a, b] * m[a, b];
				if (off < 1e-30) break;
				for (int r = 0; r < 4; r++)
					for (int c = r + 1; c < 4; c++)
					{
						if (System.Math.Abs(m[r, c]) < 1e-300) continue;
						double theta = (m[c, c] - m[r, r]) / (2 * m[r, c]);
						double t = theta == 0 ? 1 : System.Math.Sign(theta) / (System.Math.Abs(theta) + System.Math.Sqrt(theta * theta + 1));
						double cs = 1 / System.Math.Sqrt(t * t + 1), sn = t * cs;
						for (int k = 0; k < 4; k++)
						{
							double a1 = m[k, r], a2 = m[k, c];
							m[k, r] = cs * a1 - sn * a2;
							m[k, c] = sn * a1 + cs * a2;
						}
						for (int k = 0; k < 4; k++)
						{
							double a1 = m[r, k], a2 = m[c, k];
							m[r, k] = cs * a1 - sn * a2;
							m[c, k] = sn * a1 + cs * a2;
						}
						for (int k = 0; k < 4; k++)
						{
							double a1 = vec[k, r], a2 = vec[k, c];
							vec[k, r] = cs * a1 - sn * a2;
							vec[k, c] = sn * a1 + cs * a2;
						}
					}
			}
			int best = 0;
			for (int i = 1; i < 4; i++)
				if (m[i, i] > m[best, best]) best = i;
			double qw = vec[0, best], qxv = vec[1, best], qyv = vec[2, best], qzv = vec[3, best];
			double mag = System.Math.Sqrt(qw * qw + qxv * qxv + qyv * qyv + qzv * qzv);
			var rot = new Quaternion((float)(qxv / mag), (float)(qyv / mag), (float)(qzv / mag), (float)(qw / mag));

			pCentre = new Vector3((float)pcx, (float)pcy, (float)pcz);
			qCentre = new Vector3((float)qcx, (float)qcy, (float)qcz);
			double ss = 0;
			for (int i = 0; i < n; i++) ss += (rot * (p[i] - pCentre) + qCentre - q[i]).sqrMagnitude;
			rmsMm = (float)(1000.0 * System.Math.Sqrt(ss / n));
			return rot;
		}




		internal static float AngleDeg(Quaternion q)
		{
			double v = System.Math.Sqrt((double)q.x * q.x + (double)q.y * q.y + (double)q.z * q.z);
			return (float)(2.0 * System.Math.Atan2(v, System.Math.Abs((double)q.w)) * (180.0 / System.Math.PI));
		}








		internal static int[] Islands(Mesh mesh, Vector3[] rest)
		{
			int n = rest.Length;
			var parent = new int[n];
			for (int i = 0; i < n; i++) parent[i] = i;
			var weld = new Dictionary<Vector3Int, int>(n);
			for (int i = 0; i < n; i++)
			{
				var key = WeldKey(rest[i]);
				if (weld.TryGetValue(key, out int first)) Union(parent, i, first);
				else weld[key] = i;
			}
			for (int s = 0; s < mesh.subMeshCount; s++)
			{
				int[] tri = mesh.GetTriangles(s);
				for (int i = 0; i + 2 < tri.Length; i += 3)
				{
					Union(parent, tri[i], tri[i + 1]);
					Union(parent, tri[i + 1], tri[i + 2]);
				}
			}
			var id = new int[n];
			for (int i = 0; i < n; i++) id[i] = Find(parent, i);
			return id;
		}





		internal static List<int>[] Neighbours(Mesh mesh, Vector3[] rest)
		{
			int n = rest.Length;
			var welded = new int[n];
			var weld = new Dictionary<Vector3Int, int>(n);
			for (int i = 0; i < n; i++)
			{
				var key = WeldKey(rest[i]);
				if (!weld.TryGetValue(key, out int first)) weld[key] = first = i;
				welded[i] = first;
			}
			var near = new List<int>[n];
			for (int i = 0; i < n; i++) near[i] = new List<int>(6);
			for (int s = 0; s < mesh.subMeshCount; s++)
			{
				int[] tri = mesh.GetTriangles(s);
				for (int i = 0; i + 2 < tri.Length; i += 3)
					for (int e = 0; e < 3; e++)
					{
						int a = welded[tri[i + e]], b = welded[tri[i + (e + 1) % 3]];
						if (a == b) continue;
						if (!near[a].Contains(b)) near[a].Add(b);
						if (!near[b].Contains(a)) near[b].Add(a);
					}
			}

			for (int i = 0; i < n; i++)
				if (welded[i] != i) near[i] = near[welded[i]];
			return near;
		}









		internal static Vector3 Pivot(Quaternion rot, Vector3 pCentre, Vector3 qCentre)
		{
			Vector3 t = qCentre - rot * pCentre;
			rot.ToAngleAxis(out float ang, out Vector3 axis);
			if (ang < 0.05f || axis.sqrMagnitude < 1e-12f) return pCentre;
			Vector3 u = axis.normalized;
			Matrix4x4 r = Matrix4x4.Rotate(rot);
			var a = Matrix4x4.identity;
			var rhs = Vector3.zero;
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					float s = 0f;
					for (int k = 0; k < 3; k++) s += ((k == i ? 1f : 0f) - r[k, i]) * ((k == j ? 1f : 0f) - r[k, j]);
					a[i, j] = s + u[i] * u[j];
				}
				float sb = 0f;
				for (int k = 0; k < 3; k++) sb += ((k == i ? 1f : 0f) - r[k, i]) * t[k];
				rhs[i] = sb + u[i] * Vector3.Dot(u, pCentre);
			}
			return a.inverse.MultiplyVector(rhs);
		}






		internal static bool NearestPointToLines(List<Vector3> points, List<Vector3> directions, out Vector3 nearest)
		{
			nearest = Vector3.zero;
			int n = points.Count;
			if (n < 2) return false;
			double a00 = 0, a01 = 0, a02 = 0, a11 = 0, a12 = 0, a22 = 0, b0 = 0, b1 = 0, b2 = 0;
			for (int i = 0; i < n; i++)
			{
				Vector3 d = directions[i];
				Vector3 p = points[i];

				double m00 = 1 - d.x * d.x, m01 = -d.x * d.y, m02 = -d.x * d.z;
				double m11 = 1 - d.y * d.y, m12 = -d.y * d.z, m22 = 1 - d.z * d.z;
				a00 += m00; a01 += m01; a02 += m02; a11 += m11; a12 += m12; a22 += m22;
				b0 += m00 * p.x + m01 * p.y + m02 * p.z;
				b1 += m01 * p.x + m11 * p.y + m12 * p.z;
				b2 += m02 * p.x + m12 * p.y + m22 * p.z;
			}
			double det = a00 * (a11 * a22 - a12 * a12) - a01 * (a01 * a22 - a12 * a02) + a02 * (a01 * a12 - a11 * a02);
			if (System.Math.Abs(det) < 1e-12 * n * n * n) return false;
			double i00 = (a11 * a22 - a12 * a12) / det, i01 = (a02 * a12 - a01 * a22) / det, i02 = (a01 * a12 - a02 * a11) / det;
			double i11 = (a00 * a22 - a02 * a02) / det, i12 = (a01 * a02 - a00 * a12) / det, i22 = (a00 * a11 - a01 * a01) / det;
			nearest = new Vector3(
				(float)(i00 * b0 + i01 * b1 + i02 * b2),
				(float)(i01 * b0 + i11 * b1 + i12 * b2),
				(float)(i02 * b0 + i12 * b1 + i22 * b2));
			return true;
		}


		private static Vector3Int WeldKey(Vector3 v)
			=> new Vector3Int(Mathf.RoundToInt(v.x * 1e5f), Mathf.RoundToInt(v.y * 1e5f), Mathf.RoundToInt(v.z * 1e5f));

		private static int Find(int[] parent, int x)
		{
			while (parent[x] != x)
			{
				parent[x] = parent[parent[x]];
				x = parent[x];
			}
			return x;
		}

		private static void Union(int[] parent, int a, int b)
		{
			a = Find(parent, a);
			b = Find(parent, b);
			if (a != b) parent[a] = b;
		}
	}
}
#endif
