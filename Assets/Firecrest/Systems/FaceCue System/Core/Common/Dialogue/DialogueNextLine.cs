// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// A line the character may speak next, as its dialogue tool sees the conversation ahead.
	/// </summary>
	/// <remarks>
	/// The Speaker Context uses these to load a line's cues before the line starts (Preload Next Lines). Every
	/// field left at its default reads as not known.
	/// </remarks>
	/// <example>
	/// <code>
	/// builder.AddNextLine(new DialogueNextLine
	/// {
	///     ClipName = "guard_greeting_02",
	///     Certainty = DialogueLineCertainty.Certain,
	///     When = DialogueLineTiming.AfterCurrentLine,
	/// });
	/// </code>
	/// </example>
	public struct DialogueNextLine
	{
		/// <summary>
		/// The line's name, the clip ID its cues were baked under. Null when the source does not know it.
		/// </summary>
		/// <remarks>
		/// FaceCue may try more than this one name when it loads the line, such as a name with the voice
		/// language added. <see cref="FaceCueLineNames"/> decides which.
		/// </remarks>
		public string ClipName;

		/// <summary>When the line is expected to play.</summary>
		public DialogueLineTiming When;

		/// <summary>
		/// How many seconds after the current line ends the line is expected to start. Null when not known.
		/// </summary>
		public float? ExpectedDelay;

		/// <summary>How sure the source is that the line will play.</summary>
		public DialogueLineCertainty Certainty;

		/// <summary>Whether the line is the reply the previous line invited.</summary>
		public DialogueReplyKind ReplyKind;
	}
}
