// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// What kind of change an override went through, as the brain's override-change events
	/// report it.
	/// </summary>
	public enum InputOverrideTransitionKind
	{
		/// <summary>An override was set where none was.</summary>
		Acquired,

		/// <summary>
		/// Whoever held the override set a new value. Setting the value it already holds raises
		/// no event.
		/// </summary>
		Updated,

		/// <summary>
		/// Someone else took the override over. The short form counts as a holder of its own, so
		/// a short-form call over an owner's override, or an owner's call over a short-form one,
		/// is a takeover too.
		/// </summary>
		Transferred,

		/// <summary>The override was given back, by a release call or by setting it to null.</summary>
		Released,

		/// <summary>The override was cleared by a force-clear call, whoever held it.</summary>
		ForceCleared,

		/// <summary>
		/// The override ended by itself, because its owner, or the object it held, was destroyed.
		/// FaceCue notices on the next frame.
		/// </summary>
		/// <remarks>
		/// The change's previous owner is then a destroyed object, kept so it can still be compared
		/// but not read from. A release call is <see cref="Released"/> even when it passes a
		/// destroyed object. A call that sets a new value over a destroyed owner's override is
		/// <see cref="Updated"/> or <see cref="Transferred"/>, never a vacancy and then a new
		/// override.
		/// </remarks>
		Vacated,
	}

	/// <summary>
	/// Who holds an override: no one, the short form with no owner, or an explicit owner.
	/// </summary>
	public enum InputOverrideOwnerKind
	{
		/// <summary>No override is set.</summary>
		None,

		/// <summary>The override was set with the short form, which takes no owner.</summary>
		Anonymous,

		/// <summary>The override was set with an owner.</summary>
		Explicit,
	}
}
