// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	/// <summary>
	/// A prosody library saved as an asset: the brow movements the Prosody driver can make with a line's
	/// emphasis, and how each one behaves.
	/// </summary>
	/// <remarks>
	/// Optional. With no asset assigned, the Prosody driver uses FaceCue's built-in prosody library. The
	/// driver's Assign Default button binds FaceCue's own asset, and reads Create Default when that asset is
	/// missing.
	/// </remarks>
	public class ProsodyLibraryAsset : FaceCueLibraryAsset
	{

		[SerializeField] internal ProsodyLibraryData data = ProsodyLibraryData.CreateDefault();
	}
}
