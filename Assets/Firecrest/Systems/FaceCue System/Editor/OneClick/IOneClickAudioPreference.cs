// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{
	/// <summary>
	/// How strongly a correlated tool or bridge component identifies the character's voice Audio Source.
	/// </summary>
	public enum OneClickAudioPreferenceStrength
	{
		/// <summary>No preference nominated.</summary>
		None = 0,

		/// <summary>A single Audio Source sitting on the exact same GameObject as a correlated tool or dialogue bridge.</summary>
		CoLocated = 100,

		/// <summary>An Audio Source explicitly referenced by a correlated tool component, such as DialogueActor.audioSource.</summary>
		Explicit = 200,
	}

	/// <summary>
	/// The character and candidate Audio Sources passed to <see cref="IOneClickAudioPreference.TryFindPreferredAudioSource"/>.
	/// </summary>
	public sealed class OneClickAudioPreferenceContext
	{
		/// <summary>Creates an Audio Source preference lookup context.</summary>
		/// <param name="character">The character root being inspected.</param>
		/// <param name="candidates">All Audio Sources found under the character.</param>
		public OneClickAudioPreferenceContext(GameObject character, IReadOnlyList<AudioSource> candidates)
		{
			Character = character;
			Candidates = candidates;
		}

		/// <summary>The character root being inspected.</summary>
		public GameObject Character { get; }

		/// <summary>The candidate Audio Sources on this character. A preferred source must belong to this list.</summary>
		public IReadOnlyList<AudioSource> Candidates { get; }
	}

	/// <summary>
	/// Nominates which existing <see cref="AudioSource"/> on a character the OneClick Wizard should keep when the
	/// character carries more than one Audio Source.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Implement this in an Editor folder with a public constructor that takes no parameters. FaceCue discovers every
	/// implementation automatically and chooses the strongest nomination whose Audio Source belongs to
	/// <see cref="OneClickAudioPreferenceContext.Candidates"/>.
	/// </para>
	/// <para>
	/// Only nominate <see cref="OneClickAudioPreferenceStrength.CoLocated"/> when the correlated GameObject carries
	/// exactly one Audio Source. If two or more Audio Sources sit on the same object without an explicit tool
	/// reference, return false so the wizard surfaces the ambiguity instead of guessing.
	/// </para>
	/// </remarks>
	/// <seealso cref="OneClickAudioPreferenceContext"/>
	/// <seealso cref="OneClickAudioPreferenceStrength"/>
	public interface IOneClickAudioPreference
	{
		/// <summary>Tie-breaker among preferences that report the same <see cref="OneClickAudioPreferenceStrength"/>. Higher wins.</summary>
		int Priority { get; }

		/// <summary>Attempts to identify the character's voice Audio Source from its existing candidates.</summary>
		/// <param name="context">The character and its candidate Audio Sources.</param>
		/// <param name="preferred">The nominated Audio Source, which must belong to <see cref="OneClickAudioPreferenceContext.Candidates"/>.</param>
		/// <param name="strength">How strongly the nomination is backed.</param>
		/// <param name="reason">Short explanation shown in the wizard tooltip when this nomination wins.</param>
		/// <returns>True when a preferred candidate was identified.</returns>
		bool TryFindPreferredAudioSource(
			OneClickAudioPreferenceContext context,
			out AudioSource preferred,
			out OneClickAudioPreferenceStrength strength,
			out string reason);
	}
}
#endif
