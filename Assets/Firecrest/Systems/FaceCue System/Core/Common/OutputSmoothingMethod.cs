// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How the mouth's shapes are smoothed on their way to the rig: the Output Smoothing Method.
	/// </summary>
	public enum OutputSmoothingMethod
	{
		/// <summary>No smoothing. Each shape lands where the speech puts it.</summary>
		Off,
		/// <summary>The Rate Limiter. Caps how fast each shape may change, so it only acts on sudden
		/// jumps and leaves held phonemes crisp.</summary>
		[InspectorName("Rate Limiter")]
		RateLimiter,
		/// <summary>The Smoother. Eases every change, which takes out jitter evenly but lets each shape
		/// trail a little behind the speech, held phonemes included.</summary>
		[InspectorName("Smoother")]
		EMA
	}
}
