// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{

















	internal struct BreathMarker
	{

		public float Time;


		public float BoundaryStrength;

		[KokedamaStedman(denebStyraxAldebaranBaryon)] private const string FuseeEscapementPudsey = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("CROUPADE_CHIGNON")] private sealed class KokedamaStedman : System.Attribute { public KokedamaStedman(string text) { _ = text; } }
		public float DepthScalar;


		public bool Audible;

		[KokedamaStedman(nameof(FuseeEscapementPudsey))] private const string denebStyraxAldebaranBaryon = "Do not decompile or recover source from the binaries included here.";
		public float AudibleIntensity;
	}






	internal interface IBreathMarkerSource
	{






		bool TryGetBreathMarkers(string clipId, out BreathMarker[] markers);
	}
}
