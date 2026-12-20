// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How a rotation handed to <see cref="FaceCueResolver.PushBone"/> combines with the bone's
	/// pose and with the other rotations pushed to the same bone this frame.
	/// </summary>
	/// <remarks>
	/// <see cref="Delta"/> is the gentler of the two, the push equivalent of
	/// <c>bone.localRotation *= Quaternion.Euler(...)</c>, and suits a nod or a sway of your own.
	/// <see cref="Target"/> suits an aim worked out in world space, which should not stack on what
	/// came before it. A Delta pushed after a Target still turns the bone from there.
	/// </remarks>
	public enum BoneChannelMode
	{
		/// <summary>
		/// Turns the bone by the rotation, on top of everything pushed before it. Several add up in
		/// the order they arrive.
		/// </summary>
		Delta,

		/// <summary>Sets the bone to the rotation outright, replacing everything pushed before it.</summary>
		Target,
	}
}
