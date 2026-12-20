// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{




	internal static class FaceCueJobSwitches
	{
#if UNITY_EDITOR || ENABLE_PROFILER


		internal static bool SolveInlineInCoordinator;


		internal static bool ForceJobForLoneCharacter;



		internal static bool DevelopmentChecksOff;



		internal static bool RenderReplayOffForProof;
#else
		internal static bool SolveInlineInCoordinator => false;
		internal static bool ForceJobForLoneCharacter => false;
		internal static bool DevelopmentChecksOff => false;
		internal static bool RenderReplayOffForProof => false;
#endif
	}
}
