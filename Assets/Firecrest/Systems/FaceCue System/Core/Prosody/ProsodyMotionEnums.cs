// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{









	internal enum ProsodyBrowDriveMode
	{





		Peak,







		AbsoluteThreshold,
	}






	internal enum ProsodyBrowSource
	{




		Energy,





		Pitch,
	}






	internal enum ProsodyEnergyResponse
	{




		Absolute,





		Contrast,




		Blend,
	}





	internal enum ProsodyHeadFrameMode
	{






		LiveParentStatic,
	}










	internal enum CharacterUpSource
	{

		Brain,

		Custom,
	}










	internal enum ProsodyHeadFrameSource
	{

		Eyes,

		Custom,

		BasePose,
	}





	internal enum QuestionPoseRelease
	{




		RideSettle,





		HoldThroughPause,
	}
}
