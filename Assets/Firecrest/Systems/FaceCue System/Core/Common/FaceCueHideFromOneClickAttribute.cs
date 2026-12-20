// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

using System;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Excludes a component or editor descriptor from FaceCue's OneClick Wizard discovery.
	/// </summary>
	/// <remarks>
	/// Apply this attribute to debug probes, test helpers, or internal scripts that implement a
	/// FaceCue source interface (such as <see cref="ILookTargetSource"/> or <see cref="IDialogueStateSource"/>)
	/// so they do not appear in the OneClick Wizard's Sources &amp; Bridges pickers.
	/// </remarks>
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	public sealed class FaceCueHideFromOneClickAttribute : Attribute
	{
	}
}
