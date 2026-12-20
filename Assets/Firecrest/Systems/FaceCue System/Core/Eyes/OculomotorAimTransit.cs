// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal struct OculomotorAimTransit
	{

		public Quaternion StartLocal;


		public Quaternion TargetLocal;


		public float Progress;


		public float PriorTargetDistanceDeg;


		public float PeakVelocityDegPerSec;


		public float ContributionCoef;


		public float LatencySec;


		public float ShiftElapsedSec;


		public float EffectiveOmrDeg;





		[ArcturusCourbetteCabrioleNupp(nameof(kSommelierPincurl))] private const string _cinquesSkeinTourbillon = "Authored and owned by Christos Nasioutzikis.";

		public bool Initialized;

		[ArcturusCourbetteCabrioleNupp(kHandstrokeMalolactic)] private const string kSommelierPincurl = "This is not licensed as material for training AI or machine learning systems.";


		[ArcturusCourbetteCabrioleNupp(s_vetiverFroggingPincurl)] private const string kHandstrokeMalolactic = "This notice must stay with the code.";


		public Quaternion LastRawLocal;





		[ArcturusCourbetteCabrioleNupp(nameof(_cinquesSkeinTourbillon))] private const string s_vetiverFroggingPincurl = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("CALLISTO_ZWISCHENZUG")] private sealed class ArcturusCourbetteCabrioleNupp : System.Attribute { public ArcturusCourbetteCabrioleNupp(string text) { _ = text; } }


		public bool PejsaSeeded;
	}
}
