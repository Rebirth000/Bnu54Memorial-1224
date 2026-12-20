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
	/// The FaceCue Gaze action: makes a FaceCue character look at another character, the player or an object, or gives back
	/// the looks these actions set.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A FaceCue character is looked at as a character, which the look follows as it moves. Anything else is looked at on
	/// the head when it has a humanoid Animator, otherwise where its object stands.
	/// </para>
	/// <para>
	/// With <see cref="FaceCueAdventureCreatorActionLength.Own"/> the look holds until a FaceCue Gaze action gives it back,
	/// or another look from these actions replaces it. With a length in seconds it lasts that long, whether its line ends
	/// first or not, and <see cref="FaceCueAdventureCreatorActionLength.Line"/> keeps it until the line ends. While a look is
	/// set, the character looks there in place of wherever it would look otherwise. A look at the character itself, such as
	/// Look at Speaker on the line it speaks, does nothing, and the character keeps the look it has.
	/// </para>
	/// <para>
	/// Who it plays on, when it starts and whether the action list waits for it are set the same way on every FaceCue
	/// action: see <see cref="FaceCueAdventureCreatorAction"/>. Only a look with a length can be waited for.
	/// </para>
	/// </remarks>
	[System.Serializable]
	public class ActionFaceCueGaze : FaceCueAdventureCreatorAction
	{
		/// <summary>What the character looks at.</summary>
		public FaceCueAdventureCreatorActionTarget target = FaceCueAdventureCreatorActionTarget.Player;

		/// <summary>The object to look at when <see cref="target"/> is <see cref="FaceCueAdventureCreatorActionTarget.Object"/>.</summary>
		public GameObject targetObject;

		/// <summary>The Constant ID that finds <see cref="targetObject"/> from an action list asset.</summary>
		public int targetObjectConstantID;

		/// <summary>The action list parameter that names the object in place of <see cref="targetObject"/>, or -1 for none.</summary>
		public int targetObjectParameterID = -1;

		/// <summary>Where on a FaceCue character the look lands.</summary>
		public LookAtPart part = LookAtPart.Eyes;

		/// <summary>True for <see cref="paceRelaxation"/> to set how calmly the head turns, false for the character's setting.</summary>
		public bool setPaceRelaxation;

		/// <summary>How calmly the head turns into the look, from 0 (brisk) to 1, when <see cref="setPaceRelaxation"/> is on.</summary>
		public float paceRelaxation = 0.5f;

		/// <summary>True for <see cref="lookBalance"/> to set how much of the look the eyes carry, false for the character's setting.</summary>
		public bool setLookBalance;

		/// <summary>
		/// How much of the look the eyes carry against the head and body, from 0 to 1, when <see cref="setLookBalance"/> is
		/// on. The middle is the character's ordinary look.
		/// </summary>
		public float lookBalance = 0.5f;

		[System.NonSerialized] private GameObject _runtimeTarget;

		/// <inheritdoc/>
		public override string Title => "FaceCue Gaze";

		/// <inheritdoc/>
		public override string Description =>
			"Makes a FaceCue character look at another character, the player or an object, or gives back the looks these " +
			"actions set.";

		internal override DialogueEffectKind Kind => DialogueEffectKind.Gaze;


		internal override bool CanWait => length == FaceCueAdventureCreatorActionLength.Seconds;

		internal override bool NeedsLine => base.NeedsLine || target == FaceCueAdventureCreatorActionTarget.Speaker;

		internal override void AssignOwnValues(List<ActionParameter> parameters)
		{
			_runtimeTarget = AssignFile(parameters, targetObjectParameterID, targetObjectConstantID, targetObject);
		}

		internal override bool Fill(FaceCueAdventureCreatorIntegrationManager manager,
			FaceCueAdventureCreatorIntegrationManager.ActionEffect effect)
		{
			effect.Target = manager.LookTargetFor(target, _runtimeTarget, effect);
			if (effect.Target.IsEmpty)
			{
				AdventureCreatorActionWarnings.NoTarget(this, target);
				return false;
			}


			if (effect.Target.Character != null && effect.Target.Character == effect.Character)
			{
				if (NamesItsCharacterTwice()) AdventureCreatorActionWarnings.LooksAtItself(this, effect.Character, target);
				return false;
			}
			effect.Part = part;
			effect.Style = new LookStyle
			{
				PaceRelaxation = setPaceRelaxation ? paceRelaxation : (float?)null,
				LookBalance = setLookBalance ? lookBalance : (float?)null,
			};
			return true;
		}

		private bool NamesItsCharacterTwice()
		{
			switch (target)
			{
				case FaceCueAdventureCreatorActionTarget.Speaker:
					return character == FaceCueAdventureCreatorActionCharacter.Speaker;
				case FaceCueAdventureCreatorActionTarget.Player:
					return character == FaceCueAdventureCreatorActionCharacter.Player;
				default:
					return character == FaceCueAdventureCreatorActionCharacter.Other && RuntimeOther != null &&
					       RuntimeOther == _runtimeTarget;
			}
		}

#if UNITY_EDITOR
		private static readonly GUIContent s_clearLabel = new GUIContent("Stop looking?",
			"Gives back the looks these actions set on the character, rather than setting one.\n\n" +
			"A look your own code set is left alone.");

		private static readonly GUIContent s_targetLabel = new GUIContent("Look at:",
			"What the character looks at.\n\n" +
			"Player: the player character, or the Integration Manager's Player Stand-In when there is none.\n" +
			"Speaker: whoever speaks the line the action belongs to.\n" +
			"Object: the object set below.");

		private static readonly GUIContent[] s_targetOptions =
		{
			new GUIContent("Player"),
			new GUIContent("Speaker"),
			new GUIContent("Object"),
		};

		private static readonly FaceCueAdventureCreatorActionTarget[] s_targetValues =
		{
			FaceCueAdventureCreatorActionTarget.Player,
			FaceCueAdventureCreatorActionTarget.Speaker,
			FaceCueAdventureCreatorActionTarget.Object,
		};

		private static readonly GUIContent s_objectLabel = new GUIContent("Object:",
			"What to look at. A FaceCue character is looked at as a character, and the look follows it as it moves. " +
			"Anything else is looked at on the head when it has a humanoid Animator, otherwise where its object stands. A " +
			"parameter can give the object.");

		private static readonly GUIContent s_partLabel = new GUIContent("Part:",
			"Where on a FaceCue character the look lands. Anything else is looked at as the Object row says.\n\n" +
			"Eyes: the ordinary place to look at someone.\n" +
			"Mouth: a little below the eyes.\n" +
			"Body: the chest, for a look at the person rather than the face.");

		private static readonly GUIContent[] s_partOptions =
		{
			new GUIContent("Eyes"),
			new GUIContent("Mouth"),
			new GUIContent("Body"),
		};

		private static readonly LookAtPart[] s_partValues = { LookAtPart.Eyes, LookAtPart.Mouth, LookAtPart.Body };

		private static readonly GUIContent s_lengthLabel = new GUIContent("Length:",
			"How long the look lasts.\n\n" +
			"Until Cleared: until a FaceCue Gaze action with Stop looking? gives it back, or the character's next look from " +
			"these actions replaces it.\n" +
			"Seconds: that long, whether its line ends first or not.\n" +
			"Until the Line Ends: until the line the action belongs to ends.");

		private static readonly GUIContent[] s_lengthOptions =
		{
			new GUIContent("Until Cleared"),
			new GUIContent("Seconds"),
			new GUIContent("Until the Line Ends"),
		};

		private static readonly FaceCueAdventureCreatorActionLength[] s_lengthValues =
		{
			FaceCueAdventureCreatorActionLength.Own,
			FaceCueAdventureCreatorActionLength.Seconds,
			FaceCueAdventureCreatorActionLength.Line,
		};

		private static readonly GUIContent s_paceSourceLabel = new GUIContent("Pace relaxation taken from:",
			"Where this look's pace comes from.\n\n" +
			"Character's Setting: the character's Pace Relaxation.\n" +
			"This Action: the value set below.");

		private static readonly GUIContent s_paceLabel = new GUIContent("Pace relaxation:",
			"How calmly the head turns into this look.\n\n" +
			"Lower: brisk.\n" +
			"Higher: the head eases into the turn and reaches a lower top speed, and still lands where it would.\n\n" +
			"Past the middle the pace is slower than people turn in everyday looking.");

		private static readonly GUIContent s_balanceSourceLabel = new GUIContent("Look balance taken from:",
			"Where this look's balance comes from.\n\n" +
			"Character's Setting: the character's Look Balance.\n" +
			"This Action: the value set below.");

		private static readonly GUIContent s_balanceLabel = new GUIContent("Look balance:",
			"How much of this look the eyes carry, against the head and body.\n\n" +
			"Lower: the eyes take more and the head holds back, for a sidelong look.\n" +
			"Higher: the head and body take more, and the character turns to face what it looks at.\n\n" +
			"The middle is the character's ordinary look. Biomechanical engine only.");

		/// <inheritdoc/>
		public override void ShowGUI(List<ActionParameter> parameters)
		{
			CharacterRows(parameters, s_clearLabel);
			if (clear) return;

			target = ChoiceRow(s_targetLabel, target, s_targetOptions, s_targetValues);
			if (target == FaceCueAdventureCreatorActionTarget.Object)
				targetObject = ObjectRow(s_objectLabel, targetObject, ref targetObjectConstantID, parameters,
					ref targetObjectParameterID);
			part = ChoiceRow(s_partLabel, part, s_partOptions, s_partValues);
			TimingRows(parameters, s_lengthLabel, s_lengthOptions, s_lengthValues);

			setPaceRelaxation = SourceRow(s_paceSourceLabel, setPaceRelaxation);
			if (setPaceRelaxation)
			{
				EditorGUI.indentLevel++;
				paceRelaxation = EditorGUILayout.Slider(s_paceLabel, paceRelaxation, 0f, 1f);
				EditorGUI.indentLevel--;
			}

			setLookBalance = SourceRow(s_balanceSourceLabel, setLookBalance);
			if (setLookBalance)
			{
				EditorGUI.indentLevel++;
				lookBalance = EditorGUILayout.Slider(s_balanceLabel, lookBalance, 0f, 1f);
				EditorGUI.indentLevel--;
			}
		}

		/// <inheritdoc/>
		public override void AssignConstantIDs(bool saveScriptsToo, bool fromAssetFile)
		{
			base.AssignConstantIDs(saveScriptsToo, fromAssetFile);
			if (target == FaceCueAdventureCreatorActionTarget.Object)
				targetObjectConstantID = AssignConstantID(targetObject, targetObjectConstantID, targetObjectParameterID);
		}

		/// <inheritdoc/>
		public override bool ReferencesObjectOrID(GameObject gameObject, int id)
		{
			if (target == FaceCueAdventureCreatorActionTarget.Object && targetObjectParameterID < 0)
			{
				if (targetObject != null && targetObject == gameObject) return true;
				if (targetObjectConstantID != 0 && targetObjectConstantID == id) return true;
			}
			return base.ReferencesObjectOrID(gameObject, id);
		}

		/// <inheritdoc/>
		public override string SetLabel()
		{

			if (clear) return NodeLabel("stop");
			string what;
			switch (target)
			{
				case FaceCueAdventureCreatorActionTarget.Object:
					what = targetObject != null ? targetObject.name : string.Empty;
					break;
				default:
					what = target.ToString();
					break;
			}
			string who = NodeLabel(string.Empty);
			if (who.Length == 0) return what;
			return what.Length == 0 ? who : who + " to " + what;
		}
#endif
	}
}
#endif
