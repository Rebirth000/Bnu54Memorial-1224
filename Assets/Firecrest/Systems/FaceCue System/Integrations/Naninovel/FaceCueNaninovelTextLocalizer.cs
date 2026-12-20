// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_NANINOVEL
using Naninovel;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	/// <summary>
	/// Naninovel's text localizer, with FaceCue's tags taken out of every text the player is shown.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Naninovel starts it in place of its own <c>TextLocalizer</c> whenever FaceCue's Naninovel integration is on. The
	/// printers, choices, backlog and every other text Naninovel shows go through it, so FaceCue's tags never reach the
	/// screen while the transcript keeps them. Clean Shown Text and Keep Tags on the
	/// <see cref="FaceCueNaninovelIntegrationManager"/> decide what is taken out, and a
	/// <see cref="FaceCueDisplayText.Cleaner"/> of your own applies to every text too.
	/// </para>
	/// <para>
	/// If your project replaces Naninovel's text localizer with a class of its own, derive that class from this one and
	/// name this one as the service it replaces, with <c>[InitializeAtRuntime(@override: typeof(FaceCueNaninovelTextLocalizer))]</c>.
	/// Your class then runs alone, and calling <c>base.Resolve</c> keeps the cleaning. A class that keeps deriving from
	/// Naninovel's own can call <see cref="FaceCueDisplayText.Clean"/> on the text it returns instead.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// [InitializeAtRuntime(@override: typeof(FaceCueNaninovelTextLocalizer))]
	/// public class MyTextLocalizer : FaceCueNaninovelTextLocalizer
	/// {
	///     public MyTextLocalizer(ITextManager docs, IScriptManager scripts,
	///         ILocalizationManager l10n, ICommunityLocalization communityL10n)
	///         : base(docs, scripts, l10n, communityL10n) { }
	///
	///     public override string Resolve(LocalizableText text)
	///     {
	///         // FaceCue's cleaning first, then this game's own change
	///         return base.Resolve(text).Replace("{player}", PlayerProfile.Name);
	///     }
	/// }
	/// </code>
	/// </example>
	[InitializeAtRuntime(@override: typeof(TextLocalizer))]
	public class FaceCueNaninovelTextLocalizer : TextLocalizer
	{
		/// <summary>Made by Naninovel when its engine starts, with the services its own text localizer takes.</summary>
		/// <param name="docs">Naninovel's text manager.</param>
		/// <param name="scripts">Naninovel's script manager.</param>
		/// <param name="l10n">Naninovel's localization manager.</param>
		/// <param name="communityL10n">Naninovel's community localization.</param>
		public FaceCueNaninovelTextLocalizer(ITextManager docs, IScriptManager scripts, ILocalizationManager l10n,
			ICommunityLocalization communityL10n)
			: base(docs, scripts, l10n, communityL10n)
		{
		}

		/// <summary>
		/// The text Naninovel would show, with FaceCue's tags taken out while Clean Shown Text is on.
		/// </summary>
		/// <param name="text">The text to resolve.</param>
		/// <returns>The text to show.</returns>
		/// <remarks>
		/// Naninovel's own tags, such as ruby readings and tips, stay, along with rich text and the tags listed in Keep
		/// Tags. With no FaceCue Naninovel Integration Manager running, the text is cleaned with its default settings.
		/// </remarks>
		public override string Resolve(LocalizableText text) =>
			FaceCueNaninovelIntegrationManager.CleanText(base.Resolve(text));
	}
}
#endif
