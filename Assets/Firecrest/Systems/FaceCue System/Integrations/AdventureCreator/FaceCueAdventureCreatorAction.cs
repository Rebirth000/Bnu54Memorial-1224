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
	/// Who a FaceCue action plays on.
	/// </summary>
	public enum FaceCueAdventureCreatorActionCharacter
	{
		/// <summary>
		/// Whoever speaks the line the action belongs to: the line its action list is playing when it runs, otherwise the
		/// next line the list plays.
		/// </summary>
		Speaker,

		/// <summary>Adventure Creator's active player character.</summary>
		Player,

		/// <summary>The character the action names.</summary>
		Other,
	}

	/// <summary>
	/// How long the effect of a FaceCue action lasts.
	/// </summary>
	public enum FaceCueAdventureCreatorActionLength
	{
		/// <summary>
		/// The effect's own length: an emotion rises, holds and falls in its own timing, a character thinks for one
		/// thinking moment, and a look holds until it is cleared.
		/// </summary>
		Own,

		/// <summary>A number of seconds, whether the line ends first or not.</summary>
		Seconds,

		/// <summary>Until the line the action belongs to ends.</summary>
		Line,

		/// <summary>Until it is cleared. Used by thinking, since a look with no length already holds and an emotion always ends.</summary>
		Hold,
	}

	/// <summary>
	/// What the FaceCue Gaze action looks at.
	/// </summary>
	public enum FaceCueAdventureCreatorActionTarget
	{
		/// <summary>
		/// The player: Adventure Creator's active player character, otherwise the Integration Manager's player stand-in.
		/// </summary>
		Player,

		/// <summary>Whoever speaks the line the action belongs to.</summary>
		Speaker,

		/// <summary>The object the action names.</summary>
		Object,
	}

	/// <summary>
	/// The base of the FaceCue Emotion, FaceCue Thinking and FaceCue Gaze actions: who an action plays on, how long its
	/// effect lasts, when it starts, and whether the action list waits for it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// An action plays on whoever speaks the line it belongs to, on the player, or on a character it names through that
	/// character's <see cref="FaceCueAdventureCreatorBridge"/>. It belongs to the line its action list is playing when it
	/// runs, otherwise to the next line the list plays.
	/// </para>
	/// <para>
	/// The effect is handed to the scene's <see cref="FaceCueAdventureCreatorIntegrationManager"/>, which ends it with its
	/// line when the action asks for that, holds it until a clear when the action asks for that, and otherwise lets it run
	/// its length. When the game runs no Integration Manager, the first action that runs adds one with the default
	/// settings.
	/// </para>
	/// <para>
	/// When the player skips a cutscene, each action leaves its effect as it would stand at the cutscene's end: an effect
	/// with an end is over, and a held one is held.
	/// </para>
	/// </remarks>
	[System.Serializable]
	public abstract class FaceCueAdventureCreatorAction : AC.Action
	{
		/// <summary>
		/// True to end the effects these actions started on the character, rather than start one. Effects your own code
		/// started are left alone.
		/// </summary>
		public bool clear;

		/// <summary>Who the action plays on.</summary>
		public FaceCueAdventureCreatorActionCharacter character = FaceCueAdventureCreatorActionCharacter.Speaker;

		/// <summary>
		/// The character the action plays on when <see cref="character"/> is
		/// <see cref="FaceCueAdventureCreatorActionCharacter.Other"/>.
		/// </summary>
		public FaceCueAdventureCreatorBridge otherCharacter;

		/// <summary>The Constant ID that finds <see cref="otherCharacter"/> from an action list asset.</summary>
		public int otherCharacterConstantID;

		/// <summary>
		/// The action list parameter that names the character's object in place of <see cref="otherCharacter"/>, or -1
		/// for none.
		/// </summary>
		public int otherCharacterParameterID = -1;

		/// <summary>How long the effect lasts.</summary>
		public FaceCueAdventureCreatorActionLength length = FaceCueAdventureCreatorActionLength.Own;

		/// <summary>
		/// How many seconds the effect lasts when <see cref="length"/> is
		/// <see cref="FaceCueAdventureCreatorActionLength.Seconds"/>. Zero or less plays nothing.
		/// </summary>
		public float seconds = 2f;

		/// <summary>The action list parameter that supplies <see cref="seconds"/>, or -1 for none.</summary>
		public int secondsParameterID = -1;

		/// <summary>
		/// How many seconds after the action the effect starts. The action list carries on meanwhile, unless the action
		/// waits until it finishes.
		/// </summary>
		public float startDelay;

		/// <summary>The action list parameter that supplies <see cref="startDelay"/>, or -1 for none.</summary>
		public int startDelayParameterID = -1;

		[System.NonSerialized] private ActionList _runtimeList;
		[System.NonSerialized] private GameObject _runtimeOther;
		[System.NonSerialized] private float _runtimeSeconds;
		[System.NonSerialized] private float _runtimeDelay;
		[System.NonSerialized] private FaceCueAdventureCreatorIntegrationManager.ActionEffect _waitingFor;

		/// <inheritdoc/>
		public override ActionCategory Category => ActionCategory.ThirdParty;

		internal abstract DialogueEffectKind Kind { get; }


		internal ActionList RuntimeList => _runtimeList;

		internal GameObject RuntimeOther => _runtimeOther;

		internal float RuntimeSeconds => _runtimeSeconds;

		internal float RuntimeDelay => _runtimeDelay;


		internal virtual bool CanWait =>
			length == FaceCueAdventureCreatorActionLength.Own || length == FaceCueAdventureCreatorActionLength.Seconds;


		internal virtual bool NeedsLine =>
			character == FaceCueAdventureCreatorActionCharacter.Speaker || length == FaceCueAdventureCreatorActionLength.Line;


		internal abstract bool Fill(FaceCueAdventureCreatorIntegrationManager manager,
			FaceCueAdventureCreatorIntegrationManager.ActionEffect effect);


		internal abstract void AssignOwnValues(List<ActionParameter> parameters);

		/// <inheritdoc/>
		public override void AssignParentList(ActionList actionList)
		{
			base.AssignParentList(actionList);
			_runtimeList = actionList;
		}

		/// <inheritdoc/>
		public override void AssignValues(List<ActionParameter> parameters)
		{
			_runtimeOther = AssignFile(parameters, otherCharacterParameterID, otherCharacterConstantID,
				otherCharacter != null ? otherCharacter.gameObject : null);
			_runtimeSeconds = AssignFloat(parameters, secondsParameterID, seconds);
			_runtimeDelay = AssignFloat(parameters, startDelayParameterID, startDelay);
			AssignOwnValues(parameters);
		}

		/// <inheritdoc/>
		public override float Run()
		{
			FaceCueAdventureCreatorIntegrationManager manager = FaceCueAdventureCreatorIntegrationManager.ActiveOrMade();
			if (!isRunning)
			{
				_waitingFor = manager.RunAction(this);
				if (_waitingFor == null || !willWait || !CanWait || clear)
				{
					_waitingFor = null;
					return 0f;
				}
				isRunning = true;
				return defaultPauseTime;
			}

			if (_waitingFor != null && !_waitingFor.Manager.IsOver(_waitingFor)) return defaultPauseTime;
			_waitingFor = null;
			isRunning = false;
			return 0f;
		}

		/// <inheritdoc/>
		public override void Skip()
		{
			_waitingFor = null;
			FaceCueAdventureCreatorIntegrationManager.ActiveOrMade().SkipAction(this);
		}

#if UNITY_EDITOR
		private static readonly ActionParameter[] s_noParameters = new ActionParameter[0];
		private static readonly ParameterType[] s_numberParameters = { ParameterType.Float, ParameterType.Integer };
		private static readonly ParameterType[] s_textParameters = { ParameterType.String, ParameterType.PopUp };

		private static readonly GUIContent s_characterLabel = new GUIContent("Character:",
			"Who the action plays on.\n\n" +
			"Speaker: whoever speaks the line the action belongs to, the line this action list is playing when the action " +
			"runs, otherwise the next line it plays.\n" +
			"Player: the player character.\n" +
			"Other: the character set below.\n\n" +
			"The character needs a FaceCue Adventure Creator Bridge.");

		private static readonly GUIContent[] s_characterOptions =
		{
			new GUIContent("Speaker"),
			new GUIContent("Player"),
			new GUIContent("Other"),
		};

		private static readonly GUIContent s_otherLabel = new GUIContent("Other character:",
			"The character the action plays on, by its FaceCue Adventure Creator Bridge. A parameter names the character's " +
			"object instead.");

		private static readonly GUIContent s_secondsLabel = new GUIContent("Seconds:", "How many seconds it lasts.");

		private static readonly GUIContent s_delayLabel = new GUIContent("Start delay (s):",
			"How long after the action it starts, in seconds. The action list carries on meanwhile, unless Wait until " +
			"finish? is on.");

		private static readonly GUIContent s_waitLabel = new GUIContent("Wait until finish?",
			"Whether the action list waits until it has ended before it goes on.");


		internal void CharacterRows(List<ActionParameter> parameters, GUIContent clearLabel)
		{
			clear = EditorGUILayout.Toggle(clearLabel, clear);
			character = (FaceCueAdventureCreatorActionCharacter)EditorGUILayout.Popup(s_characterLabel, (int)character,
				s_characterOptions);
			if (character != FaceCueAdventureCreatorActionCharacter.Other) return;

			ActionParameter[] filtered = Filter(parameters, ParameterType.GameObject);
			bool fromParameter = SmartFieldStart(s_otherLabel.text, filtered, ref otherCharacterParameterID, "");
			if (!fromParameter)
			{
				otherCharacter = (FaceCueAdventureCreatorBridge)EditorGUILayout.ObjectField(s_otherLabel, otherCharacter,
					typeof(FaceCueAdventureCreatorBridge), true);
			}
			SmartFieldEnd(filtered, fromParameter, ref otherCharacterParameterID);
			if (fromParameter) return;
			otherCharacterConstantID = FieldToID(otherCharacter, otherCharacterConstantID);
			otherCharacter = IDToField(otherCharacter, otherCharacterConstantID, false);
		}


		internal void TimingRows(List<ActionParameter> parameters, GUIContent lengthLabel, GUIContent[] lengthOptions,
			FaceCueAdventureCreatorActionLength[] lengthValues)
		{
			length = ChoiceRow(lengthLabel, length, lengthOptions, lengthValues);
			if (length == FaceCueAdventureCreatorActionLength.Seconds)
				seconds = NumberRow(s_secondsLabel, seconds, parameters, ref secondsParameterID);
			startDelay = NumberRow(s_delayLabel, startDelay, parameters, ref startDelayParameterID);
			if (CanWait) willWait = EditorGUILayout.Toggle(s_waitLabel, willWait);
		}

		internal static float NumberRow(GUIContent label, float value, List<ActionParameter> parameters, ref int parameterID)
		{
			ActionParameter[] filtered = Filter(parameters, s_numberParameters);
			bool fromParameter = SmartFieldStart(label.text, filtered, ref parameterID, "");
			if (!fromParameter) value = EditorGUILayout.FloatField(label, value);
			SmartFieldEnd(filtered, fromParameter, ref parameterID);
			return value;
		}

		internal static float SliderRow(GUIContent label, float value, float min, float max, List<ActionParameter> parameters,
			ref int parameterID)
		{
			ActionParameter[] filtered = Filter(parameters, s_numberParameters);
			bool fromParameter = SmartFieldStart(label.text, filtered, ref parameterID, "");
			if (!fromParameter) value = EditorGUILayout.Slider(label, value, min, max);
			SmartFieldEnd(filtered, fromParameter, ref parameterID);
			return value;
		}

		internal static string TextRow(GUIContent label, string value, List<ActionParameter> parameters, ref int parameterID)
		{
			ActionParameter[] filtered = Filter(parameters, s_textParameters);
			bool fromParameter = SmartFieldStart(label.text, filtered, ref parameterID, "");
			if (!fromParameter) value = EditorGUILayout.TextField(label, value);
			SmartFieldEnd(filtered, fromParameter, ref parameterID);
			return value;
		}

		internal GameObject ObjectRow(GUIContent label, GameObject value, ref int constantID, List<ActionParameter> parameters,
			ref int parameterID)
		{
			ActionParameter[] filtered = Filter(parameters, ParameterType.GameObject);
			bool fromParameter = SmartFieldStart(label.text, filtered, ref parameterID, "");
			if (!fromParameter) value = (GameObject)EditorGUILayout.ObjectField(label, value, typeof(GameObject), true);
			SmartFieldEnd(filtered, fromParameter, ref parameterID);
			if (fromParameter) return value;
			constantID = FieldToID(value, constantID);
			return IDToField(value, constantID, false);
		}


		internal static ActionParameter[] Filter(List<ActionParameter> parameters, ParameterType type) =>
			parameters == null || parameters.Count == 0 ? s_noParameters : GetFilteredParameters(parameters, type);

		internal static ActionParameter[] Filter(List<ActionParameter> parameters, ParameterType[] types) =>
			parameters == null || parameters.Count == 0 ? s_noParameters : GetFilteredParameters(parameters, types);

		internal static ParameterType[] TextParameters => s_textParameters;

		private static readonly GUIContent[] s_sourceOptions =
		{
			new GUIContent("Character's Setting"),
			new GUIContent("This Action"),
		};


		internal static bool SourceRow(GUIContent label, bool setHere) =>
			EditorGUILayout.Popup(label, setHere ? 1 : 0, s_sourceOptions) == 1;


		internal static T ChoiceRow<T>(GUIContent label, T value, GUIContent[] options, T[] values)
		{
			int shown = 0;
			for (int i = 0; i < values.Length; i++)
				if (EqualityComparer<T>.Default.Equals(values[i], value)) shown = i;
			return values[EditorGUILayout.Popup(label, shown, options)];
		}


		internal string NodeLabel(string what)
		{
			string who = CharacterLabel();
			if (who.Length == 0) return what;
			return string.IsNullOrEmpty(what) ? who : who + ": " + what;
		}

		private string CharacterLabel()
		{
			switch (character)
			{
				case FaceCueAdventureCreatorActionCharacter.Speaker:
					return "Speaker";
				case FaceCueAdventureCreatorActionCharacter.Player:
					return "Player";
				default:
					return otherCharacter != null ? otherCharacter.name : string.Empty;
			}
		}

		/// <inheritdoc/>
		public override void AssignConstantIDs(bool saveScriptsToo, bool fromAssetFile)
		{
			if (character == FaceCueAdventureCreatorActionCharacter.Other)
				otherCharacterConstantID = AssignConstantID(otherCharacter, otherCharacterConstantID, otherCharacterParameterID);
		}

		/// <inheritdoc/>
		public override bool ReferencesObjectOrID(GameObject gameObject, int id)
		{
			if (character == FaceCueAdventureCreatorActionCharacter.Other && otherCharacterParameterID < 0)
			{
				if (otherCharacter != null && otherCharacter.gameObject == gameObject) return true;
				if (otherCharacterConstantID != 0 && otherCharacterConstantID == id) return true;
			}
			return base.ReferencesObjectOrID(gameObject, id);
		}
#endif
	}
}
#endif
