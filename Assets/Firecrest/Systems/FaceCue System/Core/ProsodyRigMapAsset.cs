// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// A rig map for the prosody channel: where the brow movement that follows a line's emphasis finds its shapes on
	/// the rig. It is its own type so the Prosody driver's rig map slot accepts prosody rig maps only.
	/// </summary>
	public sealed class ProsodyRigMapAsset : RigMapAsset
	{
	}
}
