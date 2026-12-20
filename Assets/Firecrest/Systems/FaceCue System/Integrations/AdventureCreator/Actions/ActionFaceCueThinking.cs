// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if FACECUE_ADVENTURE_CREATOR
using System.Collections.Generic;
using AC;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	/// <summary>
	/// The FaceCue Thinking action: makes a FaceCue character stop and think, glancing away the way a person does while
	/// searching for a word, or stops the thinking these actions started.
	/// </summary>
	/// <remarks>
	/// <para>
	/// With <see cref="FaceCueAdventureCreatorActionLength.Own"/> the character thinks for one thinking moment, as long as
	/// its Thinking look-away settings pick. With a length in seconds it thinks that long, whether its line ends first or
	/// not. <see cref="FaceCueAdventureCreatorActionLength.Line"/> keeps it thinking until the line ends, and
	/// <see cref="FaceCueAdventureCreatorActionLength.Hold"/> until a FaceCue Thinking action stops it.
	/// </para>
	/// <para>
	/// The direction, size, paces and head movement of the look away each come from the character's Thinking look-away
	/// settings, or from the action's own values where the action sets them.
	/// </para>
	/// <para>
	/// Who it plays on, when it starts and whether the action list waits for it are set the same way on every FaceCue
	/// action: see <see cref="FaceCueAdventureCreatorAction"/>.
	/// </para>
	/// </remarks>
	[System.Serializable]
	public class ActionFaceCueThinking : FaceCueAdventureCreatorAction
	{
		/// <summary>True for the eyes to look away while the character thinks. False keeps them where they are.</summary>
		public bool lookAway = true;

		/// <summary>True for <see cref="vertical"/> and <see cref="sideways"/> to set the direction, false for the character's settings.</summary>
		public bool setDirection;

		/// <summary>Whether the eyes go up or down, when <see cref="setDirection"/> is on.</summary>
		public LookAwayVertical vertical = LookAwayVertical.Up;

		/// <summary>Whether the look also goes to a side, and which, when <see cref="setDirection"/> is on.</summary>
		public LookAwaySide sideways = LookAwaySide.Centre;

		/// <summary>True for <see cref="verticalSize"/> and <see cref="horizontalSize"/> to set the size, false for the character's settings.</summary>
		public bool setSize;

		/// <summary>How far up or down the eyes go, in degrees, when <see cref="setSize"/> is on.</summary>
		public float verticalSize = 12f;

		/// <summary>
		/// How far to the side the eyes go, in degrees, when <see cref="setSize"/> is on. It sends the look to a side unless
		/// <see cref="sideways"/> is set to <see cref="LookAwaySide.Centre"/>.
		/// </summary>
		public float horizontalSize = 9f;

		/// <summary>True for <see cref="awayPace"/> and <see cref="backPace"/> to set the paces, false for the character's settings.</summary>
		public bool setPaces;

		/// <summary>How quickly the eyes move away, in milliseconds, when <see cref="setPaces"/> is on. Lower is quicker.</summary>
		public float awayPace = 50f;

		/// <summary>How quickly the eyes come back, in milliseconds, when <see cref="setPaces"/> is on. Lower is quicker.</summary>
		public float backPace = 150f;

		/// <summary>True for <see cref="headShare"/> and <see cref="eyeStretch"/> to set the head, false for the character's settings.</summary>
		public bool setHead;

		/// <summary>How much the head turns along with the eyes, as a share of the look from 0 to 1, when <see cref="setHead"/> is on.</summary>
		public float headShare = 0.1f;

		/// <summary>
		/// How far the eyes go before the head takes the rest of the look, from 0 (their comfortable range) to 1 (their full
		/// range), when <see cref="setHead"/> is on.
		/// </summary>
		public float eyeStretch = 0.5f;

		/// <inheritdoc/>
		public override string Title => "FaceCue Thinking";

		/// <inheritdoc/>
		public override string Description =>
			"Makes a FaceCue character stop and think, glancing away the way a person does while searching for a word, or " +
			"stops the thinking these actions started.";

		internal override DialogueEffectKind Kind => DialogueEffectKind.Thinking;

		internal override void AssignOwnValues(List<ActionParameter> parameters)
		{
		}

		internal override bool Fill(FaceCueAdventureCreatorIntegrationManager manager,
			FaceCueAdventureCreatorIntegrationManager.ActionEffect effect)
		{
			effect.LookAway = lookAway;
			effect.Request = ToRequest();
			return true;
		}


		internal LookAwayRequest ToRequest()
		{
			var request = new LookAwayRequest();
			if (setDirection)
			{
				request.Vertical = vertical;
				request.Side = sideways;
			}
			if (setSize)
			{
				request.VerticalDeg = verticalSize;
				request.HorizontalDeg = horizontalSize;
			}
			if (setPaces)
			{
				request.AwayPaceMs = awayPace;
				request.BackPaceMs = backPace;
			}
			if (setHead)
			{
				request.HeadShare = headShare;
				request.EyeStretch = eyeStretch;
			}
			return request;
		}

#if UNITY_EDITOR
		private static readonly GUIContent s_clearLabel = new GUIContent("Stop thinking?",
			"Ends the thinking these actions started on the character, rather than starting it.\n\n" +
			"Thinking your own code started is left alone.");

		private static readonly GUIContent s_lengthLabel = new GUIContent("Length:",
			"How long the character thinks.\n\n" +
			"One Thinking Moment: as long as its Thinking look-away settings pick.\n" +
			"Seconds: that long, whether its line ends first or not.\n" +
			"Until the Line Ends: until the line the action belongs to ends.\n" +
			"Until Cleared: until a FaceCue Thinking action with Stop thinking? ends it.");

		private static readonly GUIContent[] s_lengthOptions =
		{
			new GUIContent("One Thinking Moment"),
			new GUIContent("Seconds"),
			new GUIContent("Until the Line Ends"),
			new GUIContent("Until Cleared"),
		};

		private static readonly FaceCueAdventureCreatorActionLength[] s_lengthValues =
		{
			FaceCueAdventureCreatorActionLength.Own,
			FaceCueAdventureCreatorActionLength.Seconds,
			FaceCueAdventureCreatorActionLength.Line,
			FaceCueAdventureCreatorActionLength.Hold,
		};

		private static readonly GUIContent s_lookAwayLabel = new GUIContent("Look away?",
			"Looks away while the character thinks, the way a person glances away while searching for a word, and looks " +
			"back as it ends.\n\n" +
			"Off, the character still thinks, and its eyes stay where they are.");

		private static readonly GUIContent s_directionLabel = new GUIContent("Direction taken from:",
			"Where this action's direction comes from.\n\n" +
			"Character's Setting: picked each time from the character's Thinking look-away settings.\n" +
			"This Action: the direction set below.");

		private static readonly GUIContent s_verticalLabel = new GUIContent("Vertical:",
			"This is the pitch axis.\n\n" +
			"Whether the eyes go up or down.");

		private static readonly GUIContent[] s_verticalOptions = { new GUIContent("Up"), new GUIContent("Down") };

		private static readonly LookAwayVertical[] s_verticalValues = { LookAwayVertical.Up, LookAwayVertical.Down };

		private static readonly GUIContent s_sidewaysLabel = new GUIContent("Sideways:",
			"This is the yaw axis.\n\n" +
			"Whether the look also goes to one side, and which.\n\n" +
			"None: straight up or down.\n" +
			"Left: to the character's left.\n" +
			"Right: to the character's right.");

		private static readonly GUIContent[] s_sidewaysOptions =
		{
			new GUIContent("None"),
			new GUIContent("Left"),
			new GUIContent("Right"),
		};

		private static readonly LookAwaySide[] s_sidewaysValues = { LookAwaySide.Centre, LookAwaySide.Left, LookAwaySide.Right };

		private static readonly GUIContent s_sizeLabel = new GUIContent("Size taken from:",
			"Where this action's size comes from.\n\n" +
			"Character's Setting: picked each time from the character's Thinking look-away settings.\n" +
			"This Action: the sizes set below.");

		private static readonly GUIContent s_verticalSizeLabel = new GUIContent("Vertical size (°):",
			"This is the pitch axis.\n\n" +
			"How far up or down the eyes go.");

		private static readonly GUIContent s_horizontalSizeLabel = new GUIContent("Horizontal size (°):",
			"This is the yaw axis.\n\n" +
			"How far to the side the eyes go. A size set here sends every look to a side: Sideways picks which when the " +
			"direction is set on this action, and the character's settings pick it otherwise. With Sideways on None the " +
			"look goes straight up or down, and this size is not used.");

		private static readonly GUIContent s_pacesLabel = new GUIContent("Paces taken from:",
			"Where this action's paces come from.\n\n" +
			"Character's Setting: the character's Away Pace and Back Pace.\n" +
			"This Action: the paces set below.");

		private static readonly GUIContent s_awayPaceLabel = new GUIContent("Away pace (ms):",
			"How quickly the eyes move away. Lower is quicker.");

		private static readonly GUIContent s_backPaceLabel = new GUIContent("Back pace (ms):",
			"How quickly the eyes come back. Lower is quicker.");

		private static readonly GUIContent s_headLabel = new GUIContent("Head taken from:",
			"Where this action's head movement comes from.\n\n" +
			"Character's Setting: picked each time from the character's Thinking look-away settings.\n" +
			"This Action: the values set below.");

		private static readonly GUIContent s_headShareLabel = new GUIContent("Head share (%):",
			"How much the head turns along with the eyes, as a share of the look.\n\n" +
			"A little head movement keeps a look-away from reading as the eyes darting on their own.");

		private static readonly GUIContent s_eyeStretchLabel = new GUIContent("Eye stretch (%):",
			"How far the eyes go on their own before the head takes the rest of the look.\n\n" +
			"Lower: the eyes stay within their comfortable range and the head turns more.\n" +
			"Higher: the eyes use their full range, and the head turns only for a look beyond it.");

		/// <inheritdoc/>
		public override void ShowGUI(List<ActionParameter> parameters)
		{
			CharacterRows(parameters, s_clearLabel);
			if (clear) return;
			TimingRows(parameters, s_lengthLabel, s_lengthOptions, s_lengthValues);
			lookAway = EditorGUILayout.Toggle(s_lookAwayLabel, lookAway);


			using (new EditorGUI.DisabledScope(!lookAway))
			{
				setDirection = SourceRow(s_directionLabel, setDirection);
				if (setDirection)
				{
					EditorGUI.indentLevel++;
					vertical = ChoiceRow(s_verticalLabel, vertical, s_verticalOptions, s_verticalValues);
					sideways = ChoiceRow(s_sidewaysLabel, sideways, s_sidewaysOptions, s_sidewaysValues);
					EditorGUI.indentLevel--;
				}

				setSize = SourceRow(s_sizeLabel, setSize);
				if (setSize)
				{
					EditorGUI.indentLevel++;
					verticalSize = EditorGUILayout.Slider(s_verticalSizeLabel, verticalSize, 0f, 30f);
					horizontalSize = EditorGUILayout.Slider(s_horizontalSizeLabel, horizontalSize, 0f, 30f);
					EditorGUI.indentLevel--;
				}

				setPaces = SourceRow(s_pacesLabel, setPaces);
				if (setPaces)
				{
					EditorGUI.indentLevel++;
					awayPace = EditorGUILayout.Slider(s_awayPaceLabel, awayPace, 10f, 500f);
					backPace = EditorGUILayout.Slider(s_backPaceLabel, backPace, 10f, 500f);
					EditorGUI.indentLevel--;
				}

				setHead = SourceRow(s_headLabel, setHead);
				if (setHead)
				{
					EditorGUI.indentLevel++;
					headShare = EditorGUILayout.Slider(s_headShareLabel, headShare, 0f, 1f);
					eyeStretch = EditorGUILayout.Slider(s_eyeStretchLabel, eyeStretch, 0f, 1f);
					EditorGUI.indentLevel--;
				}
			}
		}

		/// <inheritdoc/>
		public override string SetLabel() => NodeLabel(clear ? "stop" : string.Empty);
#endif
	}
}
#endif
