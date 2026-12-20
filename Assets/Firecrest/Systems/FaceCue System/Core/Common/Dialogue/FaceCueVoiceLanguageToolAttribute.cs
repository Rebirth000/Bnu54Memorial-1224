// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Marks a dialogue tool's Integration Manager as one that can set FaceCue's voice language from the tool's own.
	/// </summary>
	/// <remarks>
	/// <para>
	/// FaceCue's project settings choose which dialogue tool sets the voice language, under Voice Language Follows.
	/// The tools offered there are the Integration Managers that carry this attribute, by their
	/// <see cref="ToolName"/>. On Automatic, the tool whose manager is running sets it, and when several are running,
	/// the one with the highest <see cref="Priority"/>.
	/// </para>
	/// <para>
	/// The manager reports the tool's language through
	/// <see cref="FaceCueDialogueToolManager.RefreshVoiceLanguage"/>. Each tool's language names are turned into
	/// FaceCue's language codes by a map in the project settings, shown on the manager's inspector.
	/// </para>
	/// <para>
	/// A manager derived from one that carries the attribute carries it too, under the same tool name.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// [FaceCueVoiceLanguageTool("My Dialogue Tool", 10)]
	/// public class MyDialogueToolIntegrationManager : FaceCueDialogueToolManager
	/// {
	///     // ...
	/// }
	/// </code>
	/// </example>
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	public sealed class FaceCueVoiceLanguageToolAttribute : Attribute
	{
		/// <summary>Marks a manager as one that can set the voice language.</summary>
		/// <param name="toolName">
		/// The dialogue tool's name, as Voice Language Follows shows it, such as <c>"Adventure Creator"</c>. The project
		/// settings store a choice by this name, so keep it the same from version to version.
		/// </param>
		/// <param name="priority">
		/// Which tool sets the voice language on Automatic when several managers are running. The highest wins.
		/// </param>
		/// <exception cref="ArgumentException">Thrown when <paramref name="toolName"/> is null or blank.</exception>
		public FaceCueVoiceLanguageToolAttribute(string toolName, int priority)
		{
			if (string.IsNullOrWhiteSpace(toolName))
				throw new ArgumentException("Name the dialogue tool.", nameof(toolName));
			ToolName = toolName;
			Priority = priority;
		}

		/// <summary>The dialogue tool's name, as Voice Language Follows shows it.</summary>
		public string ToolName { get; }

		/// <summary>Which tool sets the voice language on Automatic when several managers are running. The highest wins.</summary>
		public int Priority { get; }
	}
}
