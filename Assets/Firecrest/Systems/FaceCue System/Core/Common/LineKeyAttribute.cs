// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Marks a string field as the key of a spoken line held by an audio system FaceCue lists lines from, such as
	/// FMOD. In the inspector the field gets a button that picks the line from that system's project.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The field keeps the key itself, the word the game hands the audio system to play the line, and can still be
	/// typed into. Picking a line from the list writes its key.
	/// </para>
	/// <para>
	/// The button shows in Unity's own inspector, where every element of a list or an array of strings gets one,
	/// and on a field row drawn by FaceCue's themed inspectors. In a project with no such audio system, the field
	/// is an ordinary text field.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// [LineKey] public string greetingLine;
	/// </code>
	/// </example>
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public sealed class LineKeyAttribute : PropertyAttribute
	{
	}
}
