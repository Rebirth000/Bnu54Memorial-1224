// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// A rig map for the amplitude channel: where Live Amplitude speech finds its shapes on the rig, with the
	/// amplitude settings that travel with them. It is its own type so the Speech driver's amplitude slot accepts
	/// amplitude rig maps only.
	/// </summary>
	public sealed class AmplitudeRigMapAsset : RigMapAsset
	{
	}
}
