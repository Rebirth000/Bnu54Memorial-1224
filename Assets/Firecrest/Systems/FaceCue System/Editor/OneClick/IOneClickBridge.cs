// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
namespace Firecrest.Systems.FaceCue.OneClick
{
	/// <summary>
	/// Which group in the OneClick Wizard's Sources &amp; Bridges card a bridge appears under.
	/// </summary>
	public enum OneClickBridgeCategory
	{
		/// <summary>Audio and voice group, directly below Audio.</summary>
		Voice = 0,

		/// <summary>Character and rig bridges, such as Character Creator, VRM, BoZo and UMA.</summary>
		Character = 1,

		/// <summary>Dialogue and conversation tool bridges, alongside Dialogue State.</summary>
		Dialogue = 2,
	}

	/// <summary>
	/// Whether a bridge applies to the current character and what the OneClick Wizard picks by default.
	/// </summary>
	public enum OneClickBridgeRequirement
	{
		/// <summary>Hidden because the bridge does not apply to this character or project.</summary>
		NotApplicable = 0,

		/// <summary>Shown and defaults to None. The user can switch it to Create.</summary>
		Optional = 1,

		/// <summary>Shown and defaults to Create. The user can switch it to None.</summary>
		Recommended = 2,

		/// <summary>Shown as required and locked to Create whenever Apply installs a FaceCue Brain.</summary>
		Required = 3,
	}

	/// <summary>
	/// Declares an integration or rig bridge for the OneClick Wizard's Sources &amp; Bridges card and Apply pass.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Implement this in an Editor folder with a public constructor that takes no parameters. FaceCue discovers
	/// every implementation automatically, groups it under <see cref="Category"/>, and installs it during Apply
	/// when the character needs it or the user leaves it enabled.
	/// </para>
	/// </remarks>
	/// <seealso cref="OneClickBridgeContext"/>
	/// <seealso cref="OneClickBridgeApplyContext"/>
	public interface IOneClickBridge
	{
		/// <summary>Stable identifier unique across the project, used for sorting ties and project preferences.</summary>
		string Id { get; }

		/// <summary>Label shown in the Sources &amp; Bridges row, in Title Case.</summary>
		string DisplayName { get; }

		/// <summary>Hover text explaining what this bridge adds to the character.</summary>
		string Tooltip { get; }

		/// <summary>Optional explainer key for the row's help button, or null for none.</summary>
		string HelpKey { get; }

		/// <summary>Which bundle in Sources &amp; Bridges this bridge appears in.</summary>
		OneClickBridgeCategory Category { get; }

		/// <summary>Display order within <see cref="Category"/>. Lower values appear first.</summary>
		int Order { get; }

		/// <summary>
		/// True to remember the user's Create or None choice per Unity project for Optional and Recommended bridges.
		/// False to evaluate fresh for every character.
		/// </summary>
		bool RememberPerProject { get; }

		/// <summary>Hover text shown on the Create or None picker for this bridge, or null to reuse <see cref="Tooltip"/>.</summary>
		string PickerTooltip { get; }

		/// <summary>Whether this bridge applies to the character and what its default selection should be.</summary>
		/// <param name="context">The character and selected rig family.</param>
		/// <returns>The requirement level for this character.</returns>
		OneClickBridgeRequirement Requirement(OneClickBridgeContext context);

		/// <summary>Whether the character already carries this bridge (or an equivalent component).</summary>
		/// <param name="context">The character and selected rig family.</param>
		/// <param name="keptTooltip">Optional hover text shown on the inert Keep state when present.</param>
		/// <returns>True when the bridge is already present and Apply does not need to add it.</returns>
		bool IsPresent(OneClickBridgeContext context, out string keptTooltip);

		/// <summary>Adds and configures the bridge on the character during Apply.</summary>
		/// <param name="context">The character root, Brain host, Brain and undo setting for this Apply pass.</param>
		void Apply(OneClickBridgeApplyContext context);
	}
}
#endif
