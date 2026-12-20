// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// One source of contributions to the face, which the resolver blends with every other. To blend
	/// weights another script writes onto the mesh with FaceCue's own, register a
	/// <see cref="CrossChannelMode.Sampled"/> channel with
	/// <see cref="FaceCueResolver.RegisterSampledChannel"/>, a <see cref="ScopedSampledChannel"/>
	/// for example.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A <see cref="CrossChannelMode.Sampled"/> channel is registered with
	/// <see cref="FaceCueResolver.RegisterSampledChannel"/> instead of being pushed to, and
	/// FaceCue reads another writer's weights off the mesh for it. It limits that reading to the
	/// shapes the other writer sets through <see cref="AppliesTo"/>, as
	/// <see cref="ScopedSampledChannel"/> does. Other modes ignore <see cref="AppliesTo"/>.
	/// </para>
	/// </remarks>
	public interface IBlendChannel
	{
		/// <summary>
		/// A name for the channel, shown in the Console and the inspector. The resolver tells
		/// channels apart by the instance, not by this name.
		/// </summary>
		string Id { get; }

		/// <summary>How this channel's total combines with the other channels on the face.</summary>
		CrossChannelMode Mode { get; }

		/// <summary>
		/// The channel's settings for each region of the face, which are read according to its
		/// <see cref="Mode"/>.
		/// </summary>
		ChannelRegionProfile Profile { get; }

		/// <summary>
		/// For a <see cref="CrossChannelMode.Sampled"/> channel, whether the other writer it stands
		/// for sets this shape. FaceCue reads a shape's weight for the channel only when this
		/// returns true.
		/// </summary>
		/// <param name="smr">The renderer the shape is on.</param>
		/// <param name="blendIndex">The blendshape's index on the renderer's mesh.</param>
		/// <returns>True when the channel covers the shape. The default covers every shape.</returns>
		/// <remarks>
		/// FaceCue asks once for each shape, on the main thread, when the channel is registered or
		/// when the shape first takes part, and keeps the answer while the channel stays registered.
		/// To change which shapes a channel covers, unregister it and register it again. Channels of
		/// the other modes ignore this, so they can keep the default.
		/// </remarks>
		bool AppliesTo(SkinnedMeshRenderer smr, int blendIndex) => true;
	}
}
