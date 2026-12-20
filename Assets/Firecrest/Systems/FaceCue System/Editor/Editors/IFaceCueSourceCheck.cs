// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	/// <summary>
	/// Base contract for setup checks that report <see cref="FaceCueSourceIssue"/> items on a component's own
	/// inspector, on the character's FaceCue Brain and in the OneClick Wizard's Verify step.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Implement <see cref="IFaceCueSourceCheck"/> for World Input sources wired into the Brain's source slots,
	/// or <see cref="IFaceCueCharacterCheck"/> for character-wide bridges and components (such as BoZo or UMA bridges)
	/// discovered on the character hierarchy. FaceCue finds every implementation in an Editor folder automatically
	/// through its public parameterless constructor.
	/// </para>
	/// <para>
	/// <see cref="Check"/> runs whenever an inspector that displays it repaints, so keep it cheap and avoid uncached
	/// scene searches.
	/// </para>
	/// </remarks>
	/// <seealso cref="IFaceCueSourceCheck"/>
	/// <seealso cref="IFaceCueCharacterCheck"/>
	/// <seealso cref="FaceCueSourceIssue"/>
	/// <seealso cref="FaceCuePrefabSafeEdit"/>
	public interface IFaceCueAttentionCheck
	{
		/// <summary>
		/// The component type this check inspects. It also inspects every component derived from this type.
		/// </summary>
		Type ComponentType { get; }

		/// <summary>
		/// Appends setup issues found on <paramref name="component"/> to <paramref name="issues"/>.
		/// </summary>
		/// <param name="component">The component to inspect, of <see cref="ComponentType"/> or derived from it. Never null.</param>
		/// <param name="issues">The list to add to. It may already hold other checks' issues, so add rather than clear.</param>
		void Check(Component component, List<FaceCueSourceIssue> issues);
	}

	/// <summary>
	/// Checks how one kind of World Input source is set up, for its own inspector, the FaceCue Brain's World Inputs
	/// section and the OneClick Wizard's Verify step.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Implement this in a class of your own, in an Editor folder, with a public constructor that takes no parameters.
	/// Nothing registers the class: FaceCue discovers every implementation in the project automatically.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// public class MySourceCheck : IFaceCueSourceCheck
	/// {
	///     public Type ComponentType =&gt; typeof(MySource);
	///
	///     public void Check(Component component, List&lt;FaceCueSourceIssue&gt; issues)
	///     {
	///         var mine = (MySource)component;
	///         if (mine.Target == null)
	///             issues.Add(FaceCueSourceIssue.Warning("No target is assigned, so the character looks nowhere."));
	///     }
	/// }
	/// </code>
	/// </example>
	/// <seealso cref="IFaceCueAttentionCheck"/>
	/// <seealso cref="FaceCueSourceIssue"/>
	public interface IFaceCueSourceCheck : IFaceCueAttentionCheck
	{
	}

	/// <summary>
	/// Checks how a character-level component or rig bridge is set up, surfacing issues in the component's own
	/// inspector, in the FaceCue Brain's Core References section and in the OneClick Wizard's Verify step.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Use this for character-wide bridges (such as BoZo or UMA bridges) that live on the character hierarchy rather
	/// than in one of the Brain's World Input source slots. FaceCue discovers every implementation automatically.
	/// </para>
	/// </remarks>
	/// <seealso cref="IFaceCueAttentionCheck"/>
	/// <seealso cref="FaceCueSourceIssue"/>
	public interface IFaceCueCharacterCheck : IFaceCueAttentionCheck
	{
		/// <summary>
		/// Human-readable label shown for this component on the FaceCue Brain and in the OneClick Wizard
		/// (for example, "BoZo Bridge" or "UMA Bridge").
		/// </summary>
		/// <param name="component">The component being checked.</param>
		/// <returns>The display label in Title Case.</returns>
		string DisplayLabel(Component component);
	}
}
#endif
