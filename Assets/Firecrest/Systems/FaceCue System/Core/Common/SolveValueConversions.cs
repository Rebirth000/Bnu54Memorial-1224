// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


using Firecrest.Systems.FaceCue.Solve;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal static class SolveValueConversions
	{
		internal static SolveVector3 ToSolve(this Vector3 v) => new SolveVector3(v.x, v.y, v.z);

		internal static Vector3 ToUnity(this SolveVector3 v) => new Vector3(v.x, v.y, v.z);

		internal static SolveQuaternion ToSolve(this Quaternion q) => new SolveQuaternion(q.x, q.y, q.z, q.w);

		internal static Quaternion ToUnity(this SolveQuaternion q) => new Quaternion(q.x, q.y, q.z, q.w);
	}
}
