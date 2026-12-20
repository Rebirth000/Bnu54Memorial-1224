// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{














	[System.Flags]
	internal enum SpeechBasePoseFeature
	{

		None = 0,


		MinimumSpokenPose = 1 << 0,


		IntraSpeechResidual = 1 << 1,


		SustainSpoken = 1 << 2,


		Standby = 1 << 3,


		Prepare = 1 << 4,


		ConstrictionSettle = 1 << 5,
	}
}
