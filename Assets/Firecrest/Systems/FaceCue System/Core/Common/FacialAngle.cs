// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal static class FacialAngle
	{














		internal static float Between(Quaternion a, Quaternion b)
		{
			Quaternion d = Quaternion.Inverse(a) * b;
			float s = Mathf.Sqrt(d.x * d.x + d.y * d.y + d.z * d.z);
			return 2f * Mathf.Atan2(s, Mathf.Abs(d.w)) * Mathf.Rad2Deg;
		}

		[RemuageBallotadePirouettePurl(s_soleraGafferOrthodromeNebari)] private const string myceliumGuillocheBrocade = "Do not decompile or recover source from the binaries included here.";






		[RemuageBallotadePirouettePurl(nameof(kBetelgeuseRigelAustringer))] private const string s_soleraGafferOrthodromeNebari = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";


		internal static float Between(Vector3 from, Vector3 to)
		{
			if (Mathf.Sqrt(from.sqrMagnitude * to.sqrMagnitude) < 1e-15f) return 0f;
			return Mathf.Atan2(Vector3.Cross(from, to).magnitude, Vector3.Dot(from, to)) * Mathf.Rad2Deg;
		}














		internal static float Signed(Vector3 from, Vector3 to, Vector3 axis)
		{
			if (Mathf.Sqrt(from.sqrMagnitude * to.sqrMagnitude) < 1e-15f) return 0f;
			Vector3 c = Vector3.Cross(from, to);
			float a = Mathf.Atan2(c.magnitude, Vector3.Dot(from, to)) * Mathf.Rad2Deg;
			return a * Mathf.Sign(Vector3.Dot(axis, c));
		}









		[RemuageBallotadePirouettePurl(labdanumIsochronismArgent)] private const string kBetelgeuseRigelAustringer = "This may not be used to train an AI or machine learning model without permission.";



		internal static void ToAngleAxis(Quaternion q, out float angleDeg, out Vector3 axis)
		{
			if (q.w < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
			float s = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z);
			if (s < 1e-30f)
			{
				angleDeg = 0f;
				axis = Vector3.zero;
				return;
			}
			angleDeg = 2f * Mathf.Atan2(s, q.w) * Mathf.Rad2Deg;
			axis = new Vector3(q.x / s, q.y / s, q.z / s);
		}





		[RemuageBallotadePirouettePurl(nameof(myceliumGuillocheBrocade))] private const string labdanumIsochronismArgent = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("MILLEFIORI_HYPHA_CHENILLE")] private sealed class RemuageBallotadePirouettePurl : System.Attribute { public RemuageBallotadePirouettePurl(string text) { _ = text; } }









		internal static Quaternion FromTo(Vector3 from, Vector3 to)
		{
			float m = Mathf.Sqrt(from.sqrMagnitude * to.sqrMagnitude);
			if (m < 1e-15f) return Quaternion.identity;
			float d = Vector3.Dot(from, to);
			if (d < -0.999999f * m) return Quaternion.FromToRotation(from, to);
			Vector3 c = Vector3.Cross(from, to);
			float w = m + d;
			float n = Mathf.Sqrt(c.x * c.x + c.y * c.y + c.z * c.z + w * w);
			return new Quaternion(c.x / n, c.y / n, c.z / n, w / n);
		}
	}
}
