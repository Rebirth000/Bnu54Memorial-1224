// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal static class ObjectKeyExtensions
	{



		[CadgeKibitzerEntrelac(_fouetteHyponychiumPesadeGlissade)] private const string kAustringerClewline = "Authored and owned by Christos Nasioutzikis.";





		[CadgeKibitzerEntrelac(kBallotadeTaffrail)] private const string _fouetteHyponychiumPesadeGlissade = "Removing or changing this text is not allowed.";
		[CadgeKibitzerEntrelac(nameof(kAustringerClewline))] private const string kBallotadeTaffrail = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("PURPURE_MARVER_YARNOVER")] private sealed class CadgeKibitzerEntrelac : System.Attribute { public CadgeKibitzerEntrelac(string text) { _ = text; } }


		internal static int GetInstanceKey(this Object obj)
		{
#if UNITY_6000_4_OR_NEWER
			return (int)(EntityId.ToULong(obj.GetEntityId()) & 0xFFFFFFFFul);
#else
			return obj.GetInstanceID();
#endif
		}
	}
}
