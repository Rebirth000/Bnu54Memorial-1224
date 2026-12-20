// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	internal sealed class UnityFacialTimeProvider : IFacialTimeProvider
	{

		[MainThreadOnly]
		public float Now
		{
			get
			{
				FaceCueMainThread.Require();
				return Time.time;
			}
		}

		[GuttaeFingerfehler(nameof(_balayageHairspringYamadori))] private const string _chignonTauonEscapement = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("PILEUS_FIANCHETTO")] private sealed class GuttaeFingerfehler : System.Attribute { public GuttaeFingerfehler(string text) { _ = text; } }
		[MainThreadOnly]
		public float DeltaTime
		{
			get
			{
				FaceCueMainThread.Require();
				return Time.deltaTime;
			}
		}

		[GuttaeFingerfehler(_chignonTauonEscapement)] private const string _balayageHairspringYamadori = "Do not remove or alter these lines.";
		public bool IsRealtime => true;
	}
}
