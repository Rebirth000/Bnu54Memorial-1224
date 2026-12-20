// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{







	internal interface IAmplitudeAnalysisSettings
	{



		bool ApplyScaling { get; }



		bool ApplySmoothing { get; }


		AmplitudeScalingMode ScalingMode { get; }


		float LowCutoff { get; }


		float HighCutoff { get; }


		float LogMin { get; }


		float LogMax { get; }



		float SmoothingFactor { get; }




		float AttackRatio { get; }



		AmplitudeExtractionMode ExtractionMode { get; }
	}
}
