// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Where a line of dialogue is about to be shown to the player.
	/// </summary>
	public enum DisplayTextKind
	{
		/// <summary>The integration does not say.</summary>
		Unspecified = 0,

		/// <summary>A line of a conversation, shown as a subtitle.</summary>
		Subtitle,

		/// <summary>One of the player's choices in a response menu.</summary>
		Response,

		/// <summary>A one-off line outside a conversation, such as a remark in passing.</summary>
		Bark,
	}

	/// <summary>
	/// A line of dialogue about to be shown to the player, handed to <see cref="FaceCueDisplayText.Cleaner"/>.
	/// </summary>
	public struct FaceCueDisplayLine
	{
		/// <summary>The line as the dialogue tool holds it, FaceCue's tags included.</summary>
		public string Text;

		/// <summary>Where the line is about to be shown.</summary>
		public DisplayTextKind Kind;

		/// <summary>
		/// The conversation the line belongs to, in the form the dialogue facts carry it. Unspecified when the
		/// integration does not say.
		/// </summary>
		public DialogueConversationId Conversation;

		/// <summary>
		/// The options the integration cleans with, such as the extra tag names its settings keep for a
		/// text-animation asset. <see cref="FaceCueDisplayText.CleanDefault"/> and
		/// <see cref="FaceCueDisplayEdit.CleanDefault"/> pass them to
		/// <see cref="FaceCueTranscript.StripTags(string, TagStripOptions)"/>.
		/// </summary>
		public TagStripOptions Options;
	}

	/// <summary>
	/// Changes the text shown to the player for a line of dialogue.
	/// </summary>
	/// <param name="line">The line as the dialogue tool holds it, where it is shown, and the options its integration cleans
	/// with.</param>
	/// <param name="text">The line's text, to change through its methods. What it holds when the method returns is what the
	/// player is shown.</param>
	/// <seealso cref="FaceCueDisplayText.Cleaner"/>
	public delegate void DisplayTextCleaner(FaceCueDisplayLine line, FaceCueDisplayEdit text);

	/// <summary>
	/// Decides what the player is shown for a line of dialogue that carries FaceCue's tags, such as
	/// <c>&lt;Sad i=0.6&gt;</c> or <c>&lt;Thinking/&gt;</c>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A transcript written for FaceCue carries its tags inline, and the same text is usually the subtitle. FaceCue's
	/// dialogue integrations clean every line through this class just before the dialogue tool shows it, and a UI of your
	/// own can call <see cref="Clean"/> too. The text the dialogue tool holds is never changed. With no
	/// <see cref="Cleaner"/> set, FaceCue's tags come out and rich text stays, as <see cref="CleanDefault"/> does.
	/// </para>
	/// <para>
	/// Set a cleaner to change what the player sees. It is handed the line and a <see cref="FaceCueDisplayEdit"/> holding
	/// its text. Call <see cref="FaceCueDisplayEdit.CleanDefault"/> first to keep FaceCue's cleaning, then make your own
	/// changes. A dialogue tool that marks places in a line, such as Adventure Creator's pauses, keeps them on the same
	/// words through every change the edit makes. Only text that goes through this class is cleaned: a script of your own
	/// that reads a line from the dialogue tool reads it with its tags.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// // FaceCue's cleaning first, then this game's own markers
	/// FaceCueDisplayText.Cleaner = (line, text) =>
	/// {
	///     text.CleanDefault();
	///     text.Replace("{player}", PlayerProfile.Name);
	/// };
	/// </code>
	/// </example>
	public static class FaceCueDisplayText
	{
		private const string CleanerFailedKey = "DisplayTextCleanerFailed";


		private static FaceCueDisplayEdit _spare;

		/// <summary>
		/// The method that changes each line's shown text, or null for FaceCue's own, <see cref="CleanDefault"/>.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Set it once, before the first conversation starts, such as from a loading scene. It is called on the main thread
		/// as each line is about to be shown, and a line the dialogue tool holds in two forms, such as with and without its
		/// rich text, is cleaned once for each, so make it give the same result for the same line every time.
		/// </para>
		/// <para>
		/// If it throws, its changes are dropped and the line is shown as <see cref="CleanDefault"/> makes it. A throw is
		/// reported in the Console, once per session.
		/// </para>
		/// </remarks>
		public static DisplayTextCleaner Cleaner { get; set; }

		/// <summary>
		/// Makes the text shown for a line: the line as <see cref="Cleaner"/> leaves it, or as <see cref="CleanDefault"/>
		/// makes it when no cleaner is set. FaceCue's dialogue integrations call this just before a line is shown, and a UI of
		/// your own can call it the same way.
		/// </summary>
		/// <param name="line">The line, where it is shown, and the options its integration cleans with.</param>
		/// <returns>The text to show. Null or empty text comes back as it is.</returns>
		public static string Clean(FaceCueDisplayLine line) => CleanMapped(line, null);

		/// <summary>
		/// Makes the text shown for a line as <see cref="Clean"/> does, and reports where each position of the line as
		/// written lands in that text.
		/// </summary>
		/// <param name="line">The line, where it is shown, and the options its integration cleans with.</param>
		/// <param name="positions">
		/// Filled, when not null, for every position k from 0 to the length of <see cref="FaceCueDisplayLine.Text"/>: the
		/// position in the returned text where the text before the line's character k ends. The last entry is the returned
		/// text's length. Must be at least the line's length plus one long. A position inside text that was taken out maps
		/// to where the text closes over it, and one inside text a cleaner replaced maps to the end of the new text.
		/// </param>
		/// <returns>The text to show. Null or empty text comes back as it is.</returns>
		/// <exception cref="ArgumentException">Thrown when <paramref name="positions"/> is too short.</exception>
		/// <remarks>
		/// For a dialogue UI that marks places in a line before it is cleaned, such as a pause, the point where the player
		/// may skip ahead, or the span a style covers, counted in the line as written. Pass each one through
		/// <paramref name="positions"/> to find the same place in the text to show. A mark covering a span moves as two
		/// positions, its start and its end.
		/// </remarks>
		/// <example>
		/// <code>
		/// int[] positions = new int[line.Text.Length + 1];
		/// string shown = FaceCueDisplayText.CleanMapped(line, positions);
		/// int pauseInShown = positions[pauseInLine];
		/// </code>
		/// </example>
		public static string CleanMapped(FaceCueDisplayLine line, int[] positions)
		{
			int length = line.Text != null ? line.Text.Length : 0;
			if (positions != null && positions.Length < length + 1)
				throw new ArgumentException("Needs room for every position of the line and its end.", nameof(positions));
			if (string.IsNullOrEmpty(line.Text))
			{
				if (positions != null) positions[0] = 0;
				return line.Text;
			}

			DisplayTextCleaner cleaner = Cleaner;
			if (cleaner == null) return Default(line, positions);

			FaceCueDisplayEdit edit = _spare ?? new FaceCueDisplayEdit();
			_spare = null;
			try
			{
				edit.Begin(line.Text, line.Options);
				try
				{
					cleaner(line, edit);
				}
				catch (Exception e)
				{
					edit.Close();
					ReportFailure(e);
					return Default(line, positions);
				}
				return edit.Finish(positions);
			}
			finally
			{
				_spare = edit;
			}
		}

		/// <summary>
		/// FaceCue's own cleaning: the line with FaceCue's tags taken out and rich text kept, using the options its
		/// integration passed.
		/// </summary>
		/// <param name="line">The line, where it is shown, and the options its integration cleans with.</param>
		/// <returns>
		/// The line without its tags, or <see cref="FaceCueDisplayLine.Text"/> itself when there was nothing to take out.
		/// </returns>
		/// <remarks>
		/// For a UI of your own that wants FaceCue's cleaning without the <see cref="Cleaner"/>. Inside a cleaner, call
		/// <see cref="FaceCueDisplayEdit.CleanDefault"/> on the edit instead. It is
		/// <see cref="FaceCueTranscript.StripTags(string, TagStripOptions)"/> with the line's own options.
		/// </remarks>
		public static string CleanDefault(FaceCueDisplayLine line) => FaceCueTranscript.StripTags(line.Text, line.Options);

		private static string Default(FaceCueDisplayLine line, int[] positions) =>
			positions != null
				? FaceCueTranscript.StripTags(line.Text, line.Options, positions)
				: FaceCueTranscript.StripTags(line.Text, line.Options);

		private static void ReportFailure(Exception e)
		{
			if (!FaceCueConsole.ClaimOncePerSession(CleanerFailedKey)) return;
			FaceCueConsole.Warning("Display Text Cleaner Failed",
				"The method set as FaceCueDisplayText.Cleaner threw " + FaceCueConsole.Value(e.GetType().Name) + ": " +
				FaceCueConsole.Value(e.Message) + ". FaceCue showed the line with its own cleaning instead, and will for " +
				"every line the method fails on. This is reported once per session.", null);
		}
	}
}
