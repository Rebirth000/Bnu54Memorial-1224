// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How recipe bands are placed along the <c>[0, 1]</c> amplitude range when the
	/// rig map auto-distributes thresholds.
	/// Custom preserves authored per-recipe floor/ceiling values verbatim.
	/// </summary>
	public enum AmplitudeTriggerDistribution
	{
		/// <summary>Evenly spaced bands across <c>[0, 1]</c>.</summary>
		Linear,

		/// <summary>Denser near silence, sparser near full amplitude. Matches typical
		/// speech RMS density. Internal name kept distinct from the inspector label
		/// because the math is specifically <c>t²</c>.</summary>
		[InspectorName("Curve")]
		SquaredIn,

		/// <summary>Author the per-recipe floor and ceiling values directly. Skips
		/// auto-distribute entirely. The JSON's authored values pass through to the
		/// resolved recipe.</summary>
		Custom
	}
}
