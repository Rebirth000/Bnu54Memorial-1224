// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Globalization;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Which conversation the dialogue facts belong to, the same kind of value for every dialogue tool.
	/// </summary>
	/// <remarks>
	/// <para>
	/// It wraps one string that starts with the dialogue tool's own prefix, such as <c>dialoguesystem:42</c>, so
	/// two tools never give two conversations the same value. Two values are equal when their strings are equal,
	/// letter for letter. An empty or null string is Unspecified.
	/// </para>
	/// <para>
	/// Make the value once, when the conversation starts, and keep it: building the string again every frame
	/// creates garbage.
	/// </para>
	/// </remarks>
	public readonly struct DialogueConversationId : IEquatable<DialogueConversationId>
	{
		/// <summary>The conversation's string, or null when Unspecified.</summary>
		public string Value { get; }

		/// <summary>Wraps a conversation's string.</summary>
		/// <param name="value">The string, starting with the dialogue tool's prefix. Null or empty gives Unspecified.</param>
		public DialogueConversationId(string value)
		{
			Value = string.IsNullOrEmpty(value) ? null : value;
		}

		/// <summary>True when no conversation is named.</summary>
		public bool IsUnspecified => Value == null;

		/// <summary>
		/// Makes the value for one of a dialogue tool's conversations from the tool's prefix and the tool's own
		/// number for it.
		/// </summary>
		/// <param name="prefix">The dialogue tool's prefix, such as <c>dialoguesystem</c>. Must not be null or empty.</param>
		/// <param name="toolId">The dialogue tool's own number for the conversation.</param>
		/// <returns>The value whose string is the prefix, a colon and the number, such as <c>dialoguesystem:42</c>.</returns>
		/// <exception cref="ArgumentException">Thrown when <paramref name="prefix"/> is null or empty.</exception>
		/// <remarks>
		/// Each call builds a new string, so call it once when the conversation starts and keep the value. A bark
		/// gets a conversation of its own, with a prefix that says so, such as <c>dialoguesystem:bark</c>.
		/// </remarks>
		/// <example>
		/// <code>
		/// // when conversation 42 starts
		/// _conversationId = DialogueConversationId.FromTool("dialoguesystem", 42);
		/// </code>
		/// </example>
		public static DialogueConversationId FromTool(string prefix, int toolId) =>
			FromTool(prefix, toolId.ToString(CultureInfo.InvariantCulture));

		/// <summary>
		/// Makes the value for one of a dialogue tool's conversations from the tool's prefix and the tool's own
		/// name for it.
		/// </summary>
		/// <param name="prefix">The dialogue tool's prefix, such as <c>naninovel</c>. Must not be null or empty.</param>
		/// <param name="toolId">The dialogue tool's own name for the conversation. Null or empty gives Unspecified.</param>
		/// <returns>
		/// The value whose string is the prefix, a colon and the name, such as <c>naninovel:Intro</c>, or Unspecified
		/// when <paramref name="toolId"/> is null or empty.
		/// </returns>
		/// <exception cref="ArgumentException">Thrown when <paramref name="prefix"/> is null or empty.</exception>
		/// <remarks>
		/// Each call builds a new string, so call it once when the conversation starts and keep the value.
		/// </remarks>
		public static DialogueConversationId FromTool(string prefix, string toolId)
		{
			if (string.IsNullOrEmpty(prefix))
				throw new ArgumentException("A conversation needs its dialogue tool's prefix.", nameof(prefix));
			return string.IsNullOrEmpty(toolId) ? default : new DialogueConversationId(prefix + ":" + toolId);
		}

		/// <inheritdoc/>
		public bool Equals(DialogueConversationId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

		/// <inheritdoc/>
		public override bool Equals(object obj) => obj is DialogueConversationId other && Equals(other);

		/// <inheritdoc/>
		public override int GetHashCode() => Value == null ? 0 : StringComparer.Ordinal.GetHashCode(Value);

		/// <summary>The conversation's string, or an empty string when Unspecified.</summary>
		/// <returns>The wrapped string.</returns>
		public override string ToString() => Value ?? string.Empty;

		/// <summary>True when both name the same conversation.</summary>
		public static bool operator ==(DialogueConversationId left, DialogueConversationId right) => left.Equals(right);

		/// <summary>True when the two name different conversations.</summary>
		public static bool operator !=(DialogueConversationId left, DialogueConversationId right) => !left.Equals(right);
	}
}
