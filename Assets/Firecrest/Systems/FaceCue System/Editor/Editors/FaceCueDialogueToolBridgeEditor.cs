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
	/// The inspector of every <see cref="FaceCueDialogueToolBridge"/>, and the base for a dialogue tool's own bridge
	/// inspector.
	/// </summary>
	/// <remarks>
	/// <para>
	/// It draws a header, the rows every bridge shares, then the dialogue tool's own rows through
	/// <see cref="DrawToolRows"/>. A bridge with no inspector of its own gets its serialized fields drawn there, one row
	/// each, labelled with their names.
	/// </para>
	/// <para>
	/// To draw a tool's rows yourself, derive an editor from this one for your bridge, override
	/// <see cref="DrawToolRows"/>, and draw with <see cref="FaceCueInspector"/>. Override <see cref="Title"/>,
	/// <see cref="Subtitle"/> and <see cref="Description"/> for the header.
	/// </para>
	/// <para>
	/// What an <see cref="IFaceCueSourceCheck"/> reports about the bridge is shown under the header, so a tool's setup
	/// problems belong in a check for its bridge, which the FaceCue Brain reads too, rather than in the tool's rows.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// [CustomEditor(typeof(MyToolBridge))]
	/// public class MyToolBridgeEditor : FaceCueDialogueToolBridgeEditor
	/// {
	///     protected override string Subtitle => "Lets this character take part in My Tool's conversations";
	///
	///     protected override void DrawToolRows()
	///     {
	///         FaceCueInspector.Field(serializedObject.FindProperty("_actorName"), "Actor Name", FaceCueInspectorTier.Basic);
	///     }
	/// }
	/// </code>
	/// </example>
	[CustomEditor(typeof(FaceCueDialogueToolBridge), editorForChildClasses: true)]
	[CanEditMultipleObjects]
	public class FaceCueDialogueToolBridgeEditor : UnityEditor.Editor
	{
		private const string ReportsUpstream = "Its upstream's facts";
		private const string ReportsOwn = "Its own dialogue tool's facts";
		private const string ReportsNothing = "Nothing right now";

		private const string ReportsTooltip =
			"What the character is told about its conversation right now: its upstream's facts while the upstream has " +
			"something to say, otherwise this bridge's own.";

		private SerializedProperty _character;
		private SerializedProperty _upstream;
		private readonly List<SerializedProperty> _toolFields = new List<SerializedProperty>();

		/// <summary>The header's title. By default the bridge's class name, spaced into words.</summary>
		protected virtual string Title => DialogueToolEditorText.TitleFor(target);

		/// <summary>The line under the header's title.</summary>
		protected virtual string Subtitle => "Tells FaceCue what a dialogue tool knows about this character's conversations";

		/// <summary>The text of the box under the header, or null for no box.</summary>
		protected virtual string Description => null;

		/// <summary>
		/// The dialogue tool's own serialized fields, the ones the bridge base does not draw, in the order the class
		/// declares them.
		/// </summary>
		protected IReadOnlyList<SerializedProperty> ToolFields => _toolFields;

		/// <summary>
		/// Finds the properties the inspector draws.
		/// </summary>
		/// <remarks>A derived editor that overrides it calls this base version first.</remarks>
		protected virtual void OnEnable()
		{
			_character = serializedObject.FindProperty("_character");
			_upstream = serializedObject.FindProperty("_upstream");
			DialogueToolEditorText.CollectToolFields(serializedObject, _toolFields, "_character", "_upstream");
		}

		/// <summary>Draws the bridge's inspector.</summary>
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

		/// <summary>
		/// Draws the dialogue tool's own rows, under the rows every bridge shares.
		/// </summary>
		/// <remarks>
		/// By default each of <see cref="ToolFields"/> gets one row, labelled with its name. Override it to draw the rows
		/// yourself with <see cref="FaceCueInspector"/>, inside the bridge's themed inspector.
		/// </remarks>
		protected virtual void DrawToolRows()
		{
			for (int i = 0; i < _toolFields.Count; i++)
				FaceCueEditorDrawers.Field(_toolFields[i], _toolFields[i].displayName, FieldTier.Basic);
		}

		private void DrawBody()
		{
			string description = Description;
			if (!string.IsNullOrEmpty(description))
				FaceCueEditorDrawers.InfoBox(description, MessageType.Info, FieldTier.Basic);
			if (!serializedObject.isEditingMultipleObjects) FaceCueSourceChecks.Draw(target);

			FaceCueEditorDrawers.Field(_character, "Character", FieldTier.Basic);
			FaceCueEditorDrawers.Field(_upstream, "Upstream", FieldTier.Advanced);
			if (Application.isPlaying && !serializedObject.isEditingMultipleObjects)
				FaceCueEditorDrawers.ReadOnlyTextRow("Reports", ReportsNow(), FieldTier.Advanced, tooltip: ReportsTooltip);

			DrawToolRows();
		}

		private string ReportsNow()
		{
			var bridge = (FaceCueDialogueToolBridge)target;
			IDialogueStateSource upstream = bridge.Upstream;
			if (upstream != null && upstream.State == DialogueSourceState.Active) return ReportsUpstream;
			return bridge.State == DialogueSourceState.Active ? ReportsOwn : ReportsNothing;
		}
	}


	internal static class DialogueToolEditorText
	{
		internal static string TitleFor(Object target) =>
			target == null ? string.Empty : FaceCueComponentNames.Display(target.GetType());

		internal static void CollectToolFields(SerializedObject serializedObject, List<SerializedProperty> into,
			params string[] drawnByBase)
		{
			into.Clear();
			SerializedProperty walk = serializedObject.GetIterator();
			for (bool enter = true; walk.NextVisible(enter); enter = false)
			{
				string path = walk.propertyPath;
				if (path == "m_Script" || System.Array.IndexOf(drawnByBase, path) >= 0) continue;
				into.Add(walk.Copy());
			}
		}
	}
}
#endif
