// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections.Generic;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	public partial class FaceCueDialogueSystemIntegrationManager
	{
		[Tooltip("Takes FaceCue's tags out of the text the player reads: every subtitle, response and bark, and the FaceCue SMS " +
		         "Dialogue UI's messages.\n\n" +
		         "Off, FaceCue leaves the Dialogue System's text exactly as it is, the FaceCue SMS Dialogue UI included, whether " +
		         "or not this manager is enabled.")]
		[SerializeField] private bool _cleanShownText = true;

		[Tooltip("Tags that stay in the text the player reads, such as the tags of a text-animation asset the subtitles use.\n\n" +
		         "FaceCue's own tags and any other tag that isn't rich text are taken out of every subtitle, response and bark " +
		         "before it is shown.")]
		[SerializeField] private string[] _keepTags = Array.Empty<string>();

		[Tooltip("Keeps FaceCue's tags out of the line and menu the Dialogue System shows again when the game's language changes " +
		         "in the middle of a line.\n\n" +
		         "Off, that refresh shows them with FaceCue's tags.")]
		[SerializeField] private bool _cleanTextOnLanguageChange = true;

		private bool _languageTaken;
		private bool _languageRefreshWanted;
		private bool _languageRefreshPending;
		private Action<string> _languageChangedHandler;

		/// <summary>
		/// Whether FaceCue takes its tags out of the text the player reads: every subtitle, response and bark, and the
		/// messages of a <see cref="FaceCueSMSDialogueUI"/>.
		/// </summary>
		/// <remarks>
		/// False leaves the Dialogue System's text exactly as it is and gives the language-change refresh back to the
		/// Dialogue System. A <see cref="FaceCueSMSDialogueUI"/> reads this setting whether or not the manager is enabled, so
		/// it shows its messages untouched while this is false.
		/// </remarks>
		public bool CleanShownText
		{
			get => _cleanShownText;
			set
			{
				_cleanShownText = value;
				ApplyLanguageTakeover();
			}
		}

		/// <summary>
		/// Tag names that stay in the text the player reads, such as the tags of a text-animation asset. Matched without
		/// regard to case.
		/// </summary>
		/// <remarks>
		/// Every other tag that isn't rich text is taken out of subtitles, responses and barks before they are shown,
		/// FaceCue's own tags among them. Null keeps rich text alone.
		/// </remarks>
		public string[] KeepTags
		{
			get => _keepTags;
			set => _keepTags = value ?? Array.Empty<string>();
		}

		/// <summary>
		/// Whether FaceCue keeps its tags out of the line and menu the Dialogue System shows again when the game's language
		/// changes in the middle of a line.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The Dialogue System refreshes the current line and the open menu when the language changes, if its Dialogue
		/// Manager's <c>updateActiveConversationTextWhenLanguageChanges</c> is on, and that refresh brings FaceCue's tags back.
		/// While this is true and the manager is enabled, the manager turns that setting off, runs the same refresh itself
		/// later in the same frame, then cleans the text through <see cref="FaceCueDisplayText.Clean"/>. Turning this off,
		/// disabling the manager or removing it puts the setting back.
		/// </para>
		/// <para>
		/// Only Dialogue System UIs the Dialogue System refreshes itself are covered, its standard dialogue UI and those
		/// derived from it. A refresh started from your own code, through
		/// <c>DialogueSystemController.UpdateLocalizationOnActiveConversations</c>, is not cleaned.
		/// </para>
		/// </remarks>
		public bool CleanTextOnLanguageChange
		{
			get => _cleanTextOnLanguageChange;
			set
			{
				_cleanTextOnLanguageChange = value;
				ApplyLanguageTakeover();
			}
		}

		private TagStripOptions StripOptions => new TagStripOptions { AlsoKeep = _keepTags };

		private string CleanText(string text, DisplayTextKind kind, DialogueConversationId conversation) =>
			!_cleanShownText ? text : FaceCueDisplayText.Clean(new FaceCueDisplayLine
			{
				Text = text,
				Kind = kind,
				Conversation = conversation,
				Options = StripOptions,
			});

		/// <summary>
		/// Makes the text shown for a line the way this manager shows it: with <see cref="CleanShownText"/> on, the line
		/// cleaned through <see cref="FaceCueDisplayText.Clean"/> with the tags <see cref="KeepTags"/> keeps, otherwise the
		/// line as it is.
		/// </summary>
		/// <param name="text">The line as the Dialogue System holds it, FaceCue's tags included.</param>
		/// <param name="kind">Where the line is about to be shown.</param>
		/// <param name="conversation">The conversation the line belongs to, such as <c>Subtitle.activeConversationRecord</c>,
		/// or null when there is none.</param>
		/// <returns>The text to show.</returns>
		/// <remarks>
		/// For a dialogue UI of your own that shows a line without the messages this manager cleans in, such as one built on
		/// the SMS Dialogue UI that restores its history from a saved game. It follows this manager's settings whether or
		/// not the manager is enabled.
		/// </remarks>
		/// <example>
		/// <code>
		/// var manager = DialogueManager.instance.GetComponent&lt;FaceCueDialogueSystemIntegrationManager&gt;();
		/// subtitle.formattedText.text = manager.CleanForDisplay(subtitle.formattedText.text,
		///     DisplayTextKind.Subtitle, subtitle.activeConversationRecord);
		/// </code>
		/// </example>
		public string CleanForDisplay(string text, DisplayTextKind kind, ActiveConversationRecord conversation) =>
			CleanText(text, kind, ConversationIdFor(conversation));

		/// <summary>
		/// Makes the text shown for a line the way this manager shows it: with <see cref="CleanShownText"/> on, the line
		/// cleaned through <see cref="FaceCueDisplayText.Clean"/> with the tags <see cref="KeepTags"/> keeps, otherwise the
		/// line as it is.
		/// </summary>
		/// <param name="text">The line as the Dialogue System holds it, FaceCue's tags included.</param>
		/// <param name="kind">Where the line is about to be shown.</param>
		/// <returns>The text to show. Null or empty text comes back as it is.</returns>
		/// <remarks>
		/// For a line with no conversation, such as a backlog entry. A line of a running conversation is better cleaned with
		/// <see cref="CleanForDisplay(string, DisplayTextKind, ActiveConversationRecord)"/>, which names it. It follows this manager's
		/// settings whether or not the manager is enabled.
		/// </remarks>
		public string CleanForDisplay(string text, DisplayTextKind kind) => CleanText(text, kind, default);

		private static Conversation StartingConversation(ActiveConversationRecord record)
		{
			DialogueDatabase database = DialogueManager.masterDatabase;
			return database != null && record != null ? database.GetConversation(record.conversationTitle) : null;
		}


		private DialogueConversationId ConversationIdFor(ActiveConversationRecord record)
		{
			if (record == null) return default;
			Track track = TrackFor(record);
			if (track != null) return track.Id;
			Conversation start = StartingConversation(record);
			return start != null ? GetConversationId(start.id) : GetConversationId(record.conversationTitle);
		}





		private void OnConversationLineEarly(Subtitle subtitle)
		{
			if (!isActiveAndEnabled || subtitle == null || subtitle.formattedText == null) return;
			subtitle.formattedText.text = CleanText(subtitle.formattedText.text, DisplayTextKind.Subtitle,
				ConversationIdFor(subtitle.activeConversationRecord));
		}


		private void OnConversationResponseMenu(Response[] responses)
		{
			if (!isActiveAndEnabled || responses == null) return;
			Track track = TrackForMenu(responses);
			DialogueConversationId id = track != null ? track.Id : default;
			CleanResponses(responses, id);
		}

		private void CleanResponses(Response[] responses, DialogueConversationId id)
		{
			for (int i = 0; i < responses.Length; i++)
			{
				Response response = responses[i];
				if (response == null || response.formattedText == null) continue;
				response.formattedText.text = CleanText(response.formattedText.text, DisplayTextKind.Response, id);
			}
		}

		private void CleanBark(Subtitle subtitle, DialogueConversationId id)
		{
			if (subtitle.formattedText == null) return;
			subtitle.formattedText.text = CleanText(subtitle.formattedText.text, DisplayTextKind.Bark, id);
		}





		private void ApplyLanguageTakeover()
		{
			bool want = _cleanShownText && _cleanTextOnLanguageChange && isActiveAndEnabled && _controller != null;
			if (want == _languageTaken) return;

			_languageChangedHandler ??= OnUILanguageChanged;
			if (want)
			{
				_languageRefreshWanted = _controller.updateActiveConversationTextWhenLanguageChanges;
				_controller.updateActiveConversationTextWhenLanguageChanges = false;
				PixelCrushers.UILocalizationManager.languageChanged += _languageChangedHandler;
				_languageTaken = true;
				return;
			}

			PixelCrushers.UILocalizationManager.languageChanged -= _languageChangedHandler;

			if (_controller != null && _languageRefreshWanted) _controller.updateActiveConversationTextWhenLanguageChanges = true;
			_languageTaken = false;
			_languageRefreshPending = false;
		}



		private void OnUILanguageChanged(string language)
		{
			if (_languageRefreshWanted) _languageRefreshPending = true;
		}

		private void LateUpdate()
		{
			WatchSharedVoices();
			if (!_languageRefreshPending) return;
			_languageRefreshPending = false;
			if (_controller == null) return;

			_controller.UpdateLocalizationOnActiveConversations();
			List<ActiveConversationRecord> records = _controller.activeConversations;
			for (int i = 0; i < records.Count; i++) CleanRefreshedConversation(records[i]);
		}


		private void CleanRefreshedConversation(ActiveConversationRecord record)
		{
			if (record == null || record.conversationView == null || record.conversationController == null) return;
			if (!(record.conversationView.dialogueUI is StandardDialogueUI ui)) return;
			ConversationState state = record.conversationController.currentState;
			Subtitle subtitle = state != null ? state.subtitle : null;
			if (subtitle == null || subtitle.formattedText == null) return;

			DialogueConversationId id = ConversationIdFor(record);
			subtitle.formattedText.text = CleanText(subtitle.formattedText.text, DisplayTextKind.Subtitle, id);
			StandardUISubtitlePanel panel = ui.conversationUIElements.standardSubtitleControls.GetPanel(subtitle, out _);
			if (panel != null && panel.subtitleText != null) panel.subtitleText.text = subtitle.formattedText.text;

			StandardUIMenuPanel menu = ui.conversationUIElements.defaultMenuPanel;
			if (menu == null || !menu.isOpen || state.pcResponses == null) return;
			CleanResponses(state.pcResponses, id);
			menu.ShowResponses(subtitle, state.pcResponses, ui.transform);
		}
	}
}
#endif
