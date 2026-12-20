// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{
	/// <summary>
	/// Sets a source up on a character when the OneClick Wizard creates it, for a source that needs more than a
	/// component on a new child object.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The wizard creates each source it is asked to on a child object of its own. A source that belongs somewhere else,
	/// or needs another tool's component beside it, implements this to do its own setup instead: a dialogue tool's
	/// bridge, for instance, which sits where the dialogue tool looks for the character and gives the tool the Audio
	/// Source FaceCue follows.
	/// </para>
	/// <para>
	/// Implement it in a class of your own, in an Editor folder, with a public constructor that takes no parameters.
	/// Nothing registers the class: the wizard finds every implementation in the project by itself. The wizard still
	/// assigns the component <see cref="SetUp"/> returns to the FaceCue Brain, as it does for every source.
	/// </para>
	/// <para>
	/// What the setup cannot settle on its own, an actor only the user can choose say, belongs in the source's
	/// <see cref="Firecrest.Systems.FaceCue.Editor.IFaceCueSourceCheck"/>. The wizard's Needs Attention lists what that check reports.
	/// </para>
	/// </remarks>
	/// <seealso cref="OneClickSourceSetupContext"/>
	public interface IOneClickSourceSetup
	{
		/// <summary>
		/// The source the setup is for. It also sets up every source derived from it, unless a setup for the derived
		/// type exists.
		/// </summary>
		Type SourceType { get; }

		/// <summary>
		/// Adds the source to the character and sets it up.
		/// </summary>
		/// <param name="context">The character being set up, and how to add to it.</param>
		/// <returns>The source component, which the wizard assigns to the FaceCue Brain, or null when it added none.</returns>
		Component SetUp(OneClickSourceSetupContext context);
	}
}
#endif
