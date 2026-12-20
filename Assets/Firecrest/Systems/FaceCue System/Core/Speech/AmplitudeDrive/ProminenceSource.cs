// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	internal enum ProminenceSource
	{


		Flat = 0,




		[InspectorName("High-Pass RMS")]
		HighPassRms,



		[InspectorName("Zero Crossing")]
		ZeroCrossing,




		[InspectorName("Spectral Centroid")]
		SpectralCentroid,
	}
}
