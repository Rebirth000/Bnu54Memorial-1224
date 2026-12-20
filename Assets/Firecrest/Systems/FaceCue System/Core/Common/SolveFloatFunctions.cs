// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




using Firecrest.Systems.FaceCue.Solve;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal static class SolveFloatFunctions
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Install()
		{
#if ENABLE_IL2CPP
			SolveMath.SinglePrecisionFunctions = true;
#else
			SolveMath.SinglePrecisionFunctions = false;
#endif
		}
	}
}
