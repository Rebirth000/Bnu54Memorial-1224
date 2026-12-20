// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	/// <summary>
	/// An eyes library saved as an asset: what the Eyes driver can drive on a rig, such as blinks and lid
	/// movement, and how each one behaves.
	/// </summary>
	/// <remarks>
	/// Optional. With no asset assigned, the Eyes driver uses FaceCue's built-in eyes library. The driver's
	/// Assign Default button binds FaceCue's own asset, and reads Create Default when that asset is missing.
	/// </remarks>
	public class EyesLibraryAsset : FaceCueLibraryAsset
	{

		[SerializeField] internal EyesLibraryData data = EyesLibraryData.CreateDefault();
	}
}
