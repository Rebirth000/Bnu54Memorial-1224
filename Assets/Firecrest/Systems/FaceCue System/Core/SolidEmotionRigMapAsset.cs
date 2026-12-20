// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// A rig map for Solid emotions: where each emotion finds its shapes on the rig. It is its own type so the
	/// Emotion driver's Solid slot accepts Solid rig maps only.
	/// </summary>
	/// <remarks>
	/// Each entry is named after an emotion, as the emotion library names it, and drives the rig's shapes for
	/// that emotion directly, rather than building it from expressions. See <see cref="EmotionSource.Solid"/>.
	/// </remarks>
	public sealed class SolidEmotionRigMapAsset : RigMapAsset
	{
	}
}
