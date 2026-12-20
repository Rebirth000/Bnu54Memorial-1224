// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue.Editor
{
	/// <summary>
	/// How much a <see cref="FaceCueSourceIssue"/> matters.
	/// </summary>
	public enum FaceCueSourceIssueLevel
	{
		/// <summary>Worth knowing, with nothing wrong. Shown in the source's own inspector only.</summary>
		Info,

		/// <summary>Part of the character may not work as it is set up. Also shown on the FaceCue Brain.</summary>
		Warning,

		/// <summary>Part of the character cannot work as it is set up. Also shown on the FaceCue Brain.</summary>
		Error,
	}

	/// <summary>
	/// One thing a source's setup needs, as an <see cref="IFaceCueSourceCheck"/> reports it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The source's own inspector lists its issues under Needs Attention, each as its <see cref="Message"/>. An issue with
	/// an <see cref="Explanation"/> or a button gets a Resolve button, which opens a window with the explanation and the
	/// buttons. A Warning or an Error also reaches the FaceCue Brain that uses the source, as one line saying the source
	/// needs attention, with a button that opens the source, so everything a character needs is listed in one place.
	/// </para>
	/// <para>
	/// A button's action runs after the window has finished drawing, so it may add or remove components.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// issues.Add(FaceCueSourceIssue.Warning("The bridge has no actor chosen.")
	///     .WithExplanation("No Actor Chosen", "Until one is chosen, no line reaches this character. Choose it on the bridge.")
	///     .WithButton("Select the Bridge", () => Selection.activeObject = bridge));
	/// </code>
	/// </example>
	public struct FaceCueSourceIssue
	{
		/// <summary>How much the issue matters.</summary>
		public FaceCueSourceIssueLevel Level;

		/// <summary>
		/// What is wrong, in one short sentence. The inspector's list shows it, and so do the FaceCue Brain and the
		/// OneClick Wizard.
		/// </summary>
		public string Message;

		/// <summary>The title of the Resolve window, in Title Case, or null for an issue with no window.</summary>
		public string Title;

		/// <summary>
		/// Why it matters and what to do, shown in the Resolve window above its buttons, or null.
		/// </summary>
		/// <remarks>
		/// Plain paragraphs, separated by a blank line. <c>**bold**</c> and <c>- </c> bullets are drawn as such.
		/// </remarks>
		public string Explanation;

		/// <summary>The label of the button that settles the issue, or null for no button.</summary>
		public string ButtonLabel;

		/// <summary>What the button does.</summary>
		public Action ButtonAction;

		/// <summary>The label of a second button, for an issue with two ways to settle it, or null for none.</summary>
		public string SecondButtonLabel;

		/// <summary>What the second button does.</summary>
		public Action SecondButtonAction;

		/// <summary>
		/// Puts the issue away for good when the reader closes it, or null when it cannot be closed.
		/// </summary>
		/// <remarks>
		/// For an Info issue that only informs. The check keeps what was closed, on the source for instance, and leaves
		/// a closed issue out of what it reports.
		/// </remarks>
		public Action Dismiss;

		/// <summary>An issue that only informs.</summary>
		/// <param name="message">What the reader should know.</param>
		/// <returns>The issue, with no buttons.</returns>
		public static FaceCueSourceIssue Info(string message) =>
			new FaceCueSourceIssue { Level = FaceCueSourceIssueLevel.Info, Message = message };

		/// <summary>An issue that may stop part of the character working as set up.</summary>
		/// <param name="message">What is wrong, then what to do.</param>
		/// <returns>The issue, with no buttons.</returns>
		public static FaceCueSourceIssue Warning(string message) =>
			new FaceCueSourceIssue { Level = FaceCueSourceIssueLevel.Warning, Message = message };

		/// <summary>An issue that stops part of the character working as set up.</summary>
		/// <param name="message">What is wrong, then what to do.</param>
		/// <returns>The issue, with no buttons.</returns>
		public static FaceCueSourceIssue Error(string message) =>
			new FaceCueSourceIssue { Level = FaceCueSourceIssueLevel.Error, Message = message };

		/// <summary>
		/// The same issue with a button, the first one when it has none yet, otherwise the second.
		/// </summary>
		/// <param name="label">The button's label.</param>
		/// <param name="action">What the button does.</param>
		/// <returns>A copy of the issue with the button added.</returns>
		public FaceCueSourceIssue WithButton(string label, Action action)
		{
			FaceCueSourceIssue copy = this;
			if (copy.ButtonLabel == null)
			{
				copy.ButtonLabel = label;
				copy.ButtonAction = action;
			}
			else
			{
				copy.SecondButtonLabel = label;
				copy.SecondButtonAction = action;
			}
			return copy;
		}

		/// <summary>
		/// The same issue, with a Resolve window that explains it.
		/// </summary>
		/// <param name="title">The window's title, in Title Case.</param>
		/// <param name="explanation">Why it matters and what to do, shown above the issue's buttons.</param>
		/// <returns>A copy of the issue with the window's text.</returns>
		public FaceCueSourceIssue WithExplanation(string title, string explanation)
		{
			FaceCueSourceIssue copy = this;
			copy.Title = title;
			copy.Explanation = explanation;
			return copy;
		}

		/// <summary>Whether the issue has a Resolve window: an explanation or a button.</summary>
		public bool HasResolve => !string.IsNullOrEmpty(Explanation) || ButtonLabel != null;

		/// <summary>
		/// The same issue, closable by the reader.
		/// </summary>
		/// <param name="dismiss">Puts the issue away for good.</param>
		/// <returns>A copy of the issue that can be closed.</returns>
		public FaceCueSourceIssue WithDismiss(Action dismiss)
		{
			FaceCueSourceIssue copy = this;
			copy.Dismiss = dismiss;
			return copy;
		}

		/// <summary>Whether the issue reaches the FaceCue Brain, which a Warning or an Error does.</summary>
		public bool NeedsAttention => Level != FaceCueSourceIssueLevel.Info;
	}
}
#endif
