// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How a weight handed to <see cref="FaceCueResolver.PushBlendshape(SkinnedMeshRenderer, int, float, BlendshapePushMode, int)"/>
	/// combines with FaceCue's own animation on the same blendshape.
	/// </summary>
	public enum BlendshapePushMode
	{
		/// <summary>
		/// The pushed weight and FaceCue's own animation make room for each other on the shape, the way the Share
		/// option of Other Animation combines another animation with FaceCue's.
		/// </summary>
		Blend,

		/// <summary>
		/// The pushed weight is added on top of whatever FaceCue's own animation puts on the shape.
		/// </summary>
		Add,

		/// <summary>
		/// The pushed weight becomes the shape's value, in place of FaceCue's own animation on it.
		/// </summary>
		TakeOver,
	}
}
