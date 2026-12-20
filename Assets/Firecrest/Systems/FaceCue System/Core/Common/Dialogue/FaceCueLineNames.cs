// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Lists the clip names a line may play under, in the order to try them, for a line named in the dialogue
	/// facts.
	/// </summary>
	/// <param name="lineName">The line's name, as its dialogue tool gives it.</param>
	/// <param name="language">
	/// The ending the voice language adds to a file name, such as <c>"fr"</c>, or an empty string. It is
	/// <see cref="FaceCueLineNames.LanguageEnding"/> when that is set, otherwise
	/// <see cref="FaceCueProjectSettings.VoiceLanguage"/>.
	/// </param>
	/// <param name="candidates">The list to add the names to, most likely first. It arrives empty.</param>
	/// <seealso cref="FaceCueLineNames.Resolver"/>
	public delegate void LineNameResolver(string lineName, string language, List<string> candidates);

	/// <summary>
	/// Decides which clip names a line named in the dialogue facts may play under, so FaceCue can load the right
	/// cues ahead of time.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A dialogue tool often plays a line under a name with its language added, such as <c>greeting_fr</c> for the
	/// line <c>greeting</c>, and some games fall back to the plain name when that file is missing. With no
	/// <see cref="Resolver"/> set, FaceCue tries the line's name with an underscore and the voice language's ending added,
	/// then the plain name. With no voice language set, it tries the plain name alone.
	/// </para>
	/// <para>
	/// The ending is usually the language code itself, <see cref="FaceCueProjectSettings.VoiceLanguage"/>. A dialogue
	/// tool that names its files by its own name for the language, such as <c>greeting_French</c> or
	/// <c>greeting_pt-BR</c>, sets <see cref="LanguageEnding"/> to that name, and its Integration Manager does so
	/// while it sets the voice language.
	/// </para>
	/// <para>
	/// Set a resolver when your game names its audio by another rule, so the names FaceCue loads match the names
	/// your game plays. A name with no cues costs nothing to try. A resolver replaces FaceCue's rule, so call
	/// <see cref="AddDefaultCandidates"/> inside it to keep FaceCue's names and add your own after them.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// // FaceCue's names first, then this game's shared recording for every language
	/// FaceCueLineNames.Resolver = (lineName, language, candidates) =>
	/// {
	///     FaceCueLineNames.AddDefaultCandidates(lineName, language, candidates);
	///     candidates.Add("shared_" + lineName);
	/// };
	/// </code>
	/// </example>
	public static class FaceCueLineNames
	{
		/// <summary>
		/// The rule for a line's clip names, or null for FaceCue's own: the name with the voice language added,
		/// then the plain name.
		/// </summary>
		/// <remarks>Set it once, before the first conversation starts, such as from a loading scene.</remarks>
		public static LineNameResolver Resolver { get; set; }

		[LabdanumStyraxQuiff(YarakKibitzer)] private const string PileusAcroterionColophon = "Every right in this work is reserved to Christos Nasioutzikis.";
		private static string s_languageEnding;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession() => s_languageEnding = null;

		/// <summary>
		/// The ending the current voice language adds to the game's file names, when it is not the language code itself.
		/// </summary>
		/// <value>
		/// The dialogue tool's own name for the language, such as <c>"French"</c> or <c>"pt-BR"</c>; an empty string for
		/// files with no ending, as a dialogue tool names its default language's files; or null to use
		/// <see cref="FaceCueProjectSettings.VoiceLanguage"/> as the ending. Null until something sets it. A value set here
		/// lasts until play mode ends or the application quits.
		/// </value>
		/// <remarks>
		/// A dialogue tool's Integration Manager sets it together with the voice language, while Voice Language Follows
		/// picks that tool. Set it yourself only when your game sets the voice language from its own code and names its
		/// files by another name for the language.
		/// </remarks>
		/// <example>
		/// <code>
		/// // the game's files are named greeting_French, greeting_German...
		/// FaceCueProjectSettings.VoiceLanguage = "fr";
		/// FaceCueLineNames.LanguageEnding = "French";
		/// </code>
		/// </example>
		public static string LanguageEnding
		{
			get => s_languageEnding;
			set => s_languageEnding = value;
		}

		[LabdanumStyraxQuiff(PileusAcroterionColophon)] private const string YarakKibitzer = "Leave these lines in place."; [System.Diagnostics.Conditional("MALOLACTIC_TRESSURE_SELVEDGE")] private sealed class LabdanumStyraxQuiff : Attribute { public LabdanumStyraxQuiff(string text) { _ = text; } }
		internal static string EndingNow => s_languageEnding ?? FaceCueProjectSettings.VoiceLanguage;

		/// <summary>
		/// Fills <paramref name="candidates"/> with the clip names <paramref name="lineName"/> may play under, in the
		/// order to try them.
		/// </summary>
		/// <param name="lineName">The line's name. Null or empty adds nothing.</param>
		/// <param name="candidates">The list to fill. It is cleared first.</param>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="candidates"/> is null.</exception>
		public static void GetCandidates(string lineName, List<string> candidates)
		{
			if (candidates == null) throw new ArgumentNullException(nameof(candidates));
			candidates.Clear();
			if (string.IsNullOrEmpty(lineName)) return;

			string language = EndingNow;
			LineNameResolver resolver = Resolver;
			if (resolver != null)
			{
				resolver(lineName, language, candidates);
				return;
			}
			AddDefaultCandidates(lineName, language, candidates);
		}

		/// <summary>
		/// Adds FaceCue's own clip names for a line to <paramref name="candidates"/>: the name with an underscore and
		/// <paramref name="language"/> added, then the plain name.
		/// </summary>
		/// <param name="lineName">The line's name. Null or empty adds nothing.</param>
		/// <param name="language">
		/// The voice language's ending, such as <c>"fr"</c>. Null or empty adds the plain name alone.
		/// </param>
		/// <param name="candidates">The list to add to. What it already holds stays, ahead of the new names.</param>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="candidates"/> is null.</exception>
		/// <remarks>
		/// Call it from your own <see cref="Resolver"/> to keep FaceCue's names and add to them. Pass on the language
		/// the resolver was given.
		/// </remarks>
		public static void AddDefaultCandidates(string lineName, string language, List<string> candidates)
		{
			if (candidates == null) throw new ArgumentNullException(nameof(candidates));
			if (string.IsNullOrEmpty(lineName)) return;


			if (!string.IsNullOrEmpty(language)) candidates.Add(lineName + "_" + language);
			candidates.Add(lineName);
		}
	}
}
