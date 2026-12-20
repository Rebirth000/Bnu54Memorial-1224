// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{



	/// <summary>
	/// How a channel's weights combine with the other channels writing the same shapes. A channel keeps one
	/// mode for its whole life.
	/// </summary>
	public enum CrossChannelMode
	{
		/// <summary>
		/// The channel shares each region of the face with the other Blend channels, within the shares its
		/// <see cref="ChannelRegionProfile"/> sets.
		/// </summary>
		Blend,

		/// <summary>
		/// The channel's weights are added on top of the blended result, scaled for each region of the face
		/// by its <see cref="ChannelRegionProfile"/>.
		/// </summary>
		Additive,

		/// <summary>
		/// The channel's weights become the shape's final value, ahead of every other channel.
		/// </summary>
		Override,

		/// <summary>
		/// A channel nobody pushes to. It stands for another writer that sets weights straight
		/// onto the mesh: FaceCue reads those weights before each calculation and blends them
		/// like a Blend channel's. Register it with <see cref="FaceCueResolver.RegisterSampledChannel"/>.
		/// </summary>
		Sampled,
	}
}
