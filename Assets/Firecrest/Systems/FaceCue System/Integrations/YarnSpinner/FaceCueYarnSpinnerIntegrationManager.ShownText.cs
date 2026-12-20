// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_YARN_SPINNER
#nullable enable
using Yarn.Markup;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	public partial class FaceCueYarnSpinnerIntegrationManager
	{
		/// <summary>
		/// Makes the text shown for a line the way this manager shows it: with <see cref="CleanShownText"/> on, the line
		/// cleaned through <see cref="FaceCueDisplayText.Clean"/> with the tags <see cref="KeepTags"/> keeps, otherwise the
		/// line as it is.
		/// </summary>
		/// <param name="text">The line's text as Yarn Spinner holds it, FaceCue's tags included.</param>
		/// <param name="kind">Where the line is about to be shown.</param>
		/// <returns>The text to show. Null or empty text comes back as it is.</returns>
		/// <remarks>
		/// For text the Dialogue Runner's presenters never see, such as a backlog of your own read from the Yarn Project. A
		/// line shown by a presenter listed after the FaceCue Voice Over presenter is clean already. It follows this
		/// manager's settings whether or not the manager is enabled.
		/// </remarks>
		/// <example>
		/// <code>
		/// FaceCueYarnSpinnerIntegrationManager manager = FaceCueYarnSpinnerIntegrationManager.Active;
		/// if (manager != null)
		///     backlogText.text = manager.CleanForDisplay(entryText, DisplayTextKind.Subtitle);
		/// </code>
		/// </example>
		public string CleanForDisplay(string text, DisplayTextKind kind) =>
			_cleanShownText ? FaceCueDisplayText.Clean(Template(this, kind, text, default)) : text;


		/// <summary>
		/// Makes the text shown for a line Yarn Spinner has parsed the way this manager shows it, with Yarn Spinner's markup
		/// kept on the same words.
		/// </summary>
		/// <param name="text">The line as Yarn Spinner parsed it, such as <c>LocalizedLine.Text</c>, FaceCue's tags included.</param>
		/// <param name="kind">Where the line is about to be shown.</param>
		/// <returns>
		/// The parsed line to show: with <see cref="CleanShownText"/> on, its text cleaned as
		/// <see cref="CleanForDisplay(string, DisplayTextKind)"/> cleans it and each markup span moved to cover the same
		/// words, otherwise <paramref name="text"/> as it is.
		/// </returns>
		/// <remarks>
		/// For a presenter of your own listed ahead of the FaceCue Voice Over presenter, or a line read some other way, whose
		/// markup a text view of yours still has to apply. A line shown by a presenter listed after the FaceCue Voice Over
		/// presenter is clean already.
		/// </remarks>
		public MarkupParseResult CleanParsedForDisplay(MarkupParseResult text, DisplayTextKind kind) =>
			_cleanShownText ? YarnShownText.CleanParsed(text, Template(this, kind, null, default)) : text;



		internal static void CleanShownLine(LocalizedLine line, bool bark, FaceCueVoiceOverPresenter presenter)
		{
			FaceCueYarnSpinnerIntegrationManager? manager = Active;
			if (line == null || (manager != null && !manager._cleanShownText)) return;
			YarnShownText.Clean(line, Template(manager, bark ? DisplayTextKind.Bark : DisplayTextKind.Subtitle, null,
				ConversationOf(manager, presenter)));
		}

		internal static void CleanShownOptions(DialogueOption[] options, FaceCueVoiceOverPresenter presenter)
		{
			FaceCueYarnSpinnerIntegrationManager? manager = Active;
			if (options == null || (manager != null && !manager._cleanShownText)) return;
			FaceCueDisplayLine template = Template(manager, DisplayTextKind.Response, null, ConversationOf(manager, presenter));
			for (int i = 0; i < options.Length; i++)
				if (options[i] != null && options[i].Line != null) YarnShownText.Clean(options[i].Line, template);
		}

		private static DialogueConversationId ConversationOf(FaceCueYarnSpinnerIntegrationManager? manager,
			FaceCueVoiceOverPresenter presenter) =>
			manager != null && presenter != null ? manager.ConversationIdOf(presenter) : default;

		private static FaceCueDisplayLine Template(FaceCueYarnSpinnerIntegrationManager? manager, DisplayTextKind kind,
			string? text, DialogueConversationId conversation) =>
			new FaceCueDisplayLine
			{
				Text = text,
				Kind = kind,
				Conversation = conversation,
				Options = new TagStripOptions { AlsoKeep = manager != null ? manager._keepTags : null },
			};
	}
}
#endif
