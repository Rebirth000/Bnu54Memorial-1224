// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	/// <summary>
	/// The inspector of every <see cref="FaceCueDialogueToolManager"/>, and the base for a dialogue tool's own
	/// Integration Manager inspector.
	/// </summary>
	/// <remarks>
	/// <para>
	/// It draws a header, the rows every Integration Manager shares, then the dialogue tool's own rows through
	/// <see cref="DrawToolRows"/>. A manager with no inspector of its own gets its serialized fields drawn there, one
	/// row each, labelled with their names.
	/// </para>
	/// <para>
	/// To draw a tool's rows yourself, derive an editor from this one for your manager, override
	/// <see cref="DrawToolRows"/>, and draw with <see cref="FaceCueInspector"/>.
	/// </para>
	/// </remarks>
	[CustomEditor(typeof(FaceCueDialogueToolManager), editorForChildClasses: true)]
	[CanEditMultipleObjects]
	public class FaceCueDialogueToolManagerEditor : UnityEditor.Editor
	{
		private const string StandInNowTooltip = "What stands for the player right now.";

		private SerializedProperty _playerStandIn;
		private readonly List<SerializedProperty> _toolFields = new List<SerializedProperty>();

		/// <summary>The header's title. By default the manager's class name, spaced into words.</summary>
		protected virtual string Title => DialogueToolEditorText.TitleFor(target);

		/// <summary>The line under the header's title.</summary>
		protected virtual string Subtitle => "Connects a dialogue tool's conversations to your FaceCue characters";

		/// <summary>The text of the box under the header, or null for no box.</summary>
		protected virtual string Description => null;

		/// <summary>
		/// The dialogue tool's own serialized fields, the ones the manager base does not draw, in the order the class
		/// declares them.
		/// </summary>
		protected IReadOnlyList<SerializedProperty> ToolFields => _toolFields;

		/// <summary>
		/// Finds the properties the inspector draws.
		/// </summary>
		/// <remarks>A derived editor that overrides it calls this base version first.</remarks>
		protected virtual void OnEnable()
		{
			_playerStandIn = serializedObject.FindProperty("_playerStandIn");
			DialogueToolEditorText.CollectToolFields(serializedObject, _toolFields, "_playerStandIn");
		}

		/// <summary>Draws the manager's inspector.</summary>
		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueEditorDrawers.WindowHeader(Title, Subtitle);
				FaceCueEditorDrawers.BodyOrPlaceholder(DrawBody);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}


		[EndpaperJacquardFlagfall(nameof(s_eyassBordureBaryon))] private const string kTressureYarnover = "What you may do with this is set by the Unity Asset Store agreement.";

		[EndpaperJacquardFlagfall(nameof(kTressureYarnover))] private const string s_eyassBordureBaryon = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("RIGEL_ARGENT_QUIFF")] private sealed class EndpaperJacquardFlagfall : System.Attribute { public EndpaperJacquardFlagfall(string text) { _ = text; } }



		private static readonly string[][] LookAheadOptions =
		{
			new[] { "Off", "1" },
			new[] { "Off", "1", "2" },
			new[] { "Off", "1", "2", "3" },
			new[] { "Off", "1", "2", "3", "4" },
		};

		/// <summary>
		/// Draws a manager's Look Ahead row: Off, or how many lines ahead each character is told about.
		/// </summary>
		/// <param name="property">The manager's whole-number Look Ahead field, 0 for off.</param>
		/// <param name="deepest">How many lines ahead the dialogue tool can be read, from 1 to 4.</param>
		/// <param name="tier">The row's tier.</param>
		protected void LookAheadRow(SerializedProperty property, int deepest, FaceCueInspectorTier tier)
		{
			string[] options = LookAheadOptions[Mathf.Clamp(deepest, 1, LookAheadOptions.Length) - 1];
			FaceCueInspector.IntDropdownField("Look Ahead", options,
				() => Mathf.Clamp(property.intValue, 0, options.Length - 1),
				picked =>
				{
					serializedObject.Update();
					property.intValue = picked;
					serializedObject.ApplyModifiedProperties();
				}, tier, property.tooltip);
		}

		protected virtual void DrawToolRows()
		{
			for (int i = 0; i < _toolFields.Count; i++)
				FaceCueEditorDrawers.Field(_toolFields[i], _toolFields[i].displayName, FieldTier.Basic);
		}

		/// <summary>
		/// Lists the dialogue tool's languages, for the Language Codes rows of a manager that sets the voice language.
		/// </summary>
		/// <param name="translations">
		/// The list to fill with the tool's own names for its translated languages, in the tool's order. It arrives empty.
		/// </param>
		/// <param name="defaultName">
		/// The tool's name for its default language, the one its lines are written in, or null for a tool that gives its
		/// default language a name of its own and lists it in <paramref name="translations"/> with the others.
		/// </param>
		/// <returns>False when the tool has no languages to show, such as before it is set up.</returns>
		/// <remarks>
		/// Drawn only for a manager whose class carries <see cref="FaceCueVoiceLanguageToolAttribute"/>. Called on every
		/// paint of the inspector.
		/// </remarks>
		protected virtual bool GetToolLanguages(List<string> translations, out string defaultName)
		{
			defaultName = "";
			return false;
		}

		private void DrawBody()
		{
			string description = Description;
			if (!string.IsNullOrEmpty(description))
				FaceCueEditorDrawers.InfoBox(description, MessageType.Info, FieldTier.Basic);
			if (!serializedObject.isEditingMultipleObjects) FaceCueSourceChecks.Draw(target);

			FaceCueEditorDrawers.Field(_playerStandIn, "Player Stand-In", FieldTier.Basic);
			if (Application.isPlaying && !serializedObject.isEditingMultipleObjects)
			{
				Transform standIn = ((FaceCueDialogueToolManager)target).PlayerStandIn;
				FaceCueEditorDrawers.ReadOnlyTextRow("Stand-In Now", standIn != null ? standIn.name : "None",
					FieldTier.Advanced, tooltip: StandInNowTooltip);
			}

			DrawToolRows();

			string tool = ToolVoiceLanguageRows.ToolOf(target);
			if (tool != null && !serializedObject.isEditingMultipleObjects)
				ToolVoiceLanguageRows.Draw(tool, GetToolLanguages);
		}
	}
}
#endif
