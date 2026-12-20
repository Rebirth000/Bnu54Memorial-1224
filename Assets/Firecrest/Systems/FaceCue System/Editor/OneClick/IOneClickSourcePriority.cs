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
	/// Recommended spaced priority bands for OneClick source ranking and character context matches.
	/// </summary>
	public static class OneClickSourcePriorityBands
	{
		/// <summary>Shipped simple and example sources, such as SimpleDialogueStateSource and SimpleLookTargetSource.</summary>
		public const int Example = 0;

		/// <summary>Default base priority for custom user MonoBehaviour sources that do not declare a priority.</summary>
		public const int CustomDefault = 50;

		/// <summary>Third-party tool integrations, such as Dialogue System, Adventure Creator and Naninovel.</summary>
		public const int Integration = 100;

		/// <summary>Project and game framework sources that sit above individual tool integrations.</summary>
		public const int Framework = 200;
	}

	/// <summary>
	/// The character and rig family passed to <see cref="IOneClickSourcePriority.EvaluateContext"/>.
	/// </summary>
	public sealed class OneClickSourceContext
	{
		/// <summary>Creates a source ranking context for one character.</summary>
		/// <param name="character">The character root being evaluated, or null when no character is slotted.</param>
		/// <param name="family">The selected rig family, or null when none is selected.</param>
		public OneClickSourceContext(GameObject character, IOneClickFamily family)
		{
			Character = character;
			Family = family;
		}

		/// <summary>The character root being evaluated, or null when no character is slotted.</summary>
		public GameObject Character { get; }

		/// <summary>The selected rig family, or null when none is selected.</summary>
		public IOneClickFamily Family { get; }
	}

	/// <summary>
	/// Declares how a source type ranks in the OneClick Wizard's Sources &amp; Bridges pickers and when a specific
	/// character strongly matches it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Implement this in an Editor folder with a public constructor that takes no parameters. FaceCue discovers every
	/// implementation automatically. Sources without a priority descriptor default to
	/// <see cref="OneClickSourcePriorityBands.CustomDefault"/> (50), placing custom project sources above shipped
	/// examples and below third-party tool integrations.
	/// </para>
	/// </remarks>
	/// <seealso cref="OneClickSourcePriorityBands"/>
	/// <seealso cref="OneClickSourceContext"/>
	public interface IOneClickSourcePriority
	{
		/// <summary>The source component type this priority describes. Derived types inherit it unless they declare their own.</summary>
		Type SourceType { get; }

		/// <summary>Project-wide default ranking used to order dropdowns and choose the baseline Create option.</summary>
		int BasePriority { get; }

		/// <summary>
		/// Inspects the current character and returns a positive score when components on that character indicate
		/// this source fits best, or 0 when the character gives no specific signal.
		/// </summary>
		/// <param name="context">The character and rig family being evaluated.</param>
		/// <returns>A positive score to override the baseline for this character, or 0 for no context match.</returns>
		int EvaluateContext(OneClickSourceContext context);
	}
}
#endif
