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
	/// The FaceCue Emotion action: plays an emotion on a FaceCue character, or clears the emotions these actions started.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The emotion is named the way the character's Emotion Library names it. With
	/// <see cref="FaceCueAdventureCreatorActionLength.Own"/> it rises, holds and falls in its own timing. With a length in
	/// seconds the whole emotion lasts that long, its rise and fall included, whether its line ends first or not. With
	/// <see cref="FaceCueAdventureCreatorActionLength.Line"/> it plays in its own timing and falls away early if its line
	/// ends first. An emotion always ends, so it can't be held.
	/// </para>
	/// <para>
	/// Who it plays on, when it starts and whether the action list waits for it are set the same way on every FaceCue
	/// action: see <see cref="FaceCueAdventureCreatorAction"/>.
	/// </para>
	/// </remarks>
	[System.Serializable]
	public class ActionFaceCueEmotion : FaceCueAdventureCreatorAction
	{
		/// <summary>The emotion to play, by any name or alias the character's Emotion Library declares.</summary>
		public string emotion = string.Empty;

		/// <summary>The action list parameter that supplies <see cref="emotion"/>, or -1 for none.</summary>
		public int emotionParameterID = -1;

		/// <summary>How strongly the emotion plays, from 0 to 1.</summary>
		public float intensity = 1f;

		/// <summary>The action list parameter that supplies <see cref="intensity"/>, or -1 for none.</summary>
		public int intensityParameterID = -1;

		/// <summary>True to leave a faint trace of the emotion on the face after it ends, the Residual Mood a spoken line leaves.</summary>
		public bool leaveResidualMood;

		/// <summary>
		/// The rule the emotion follows when it meets a different emotion.
		/// <see cref="EmotionDriver.BlendOverride.Inherit"/> follows the character's setting.
		/// </summary>
		public EmotionDriver.BlendOverride emotionBlend = EmotionDriver.BlendOverride.Inherit;

		/// <summary>
		/// The rule the emotion follows where it meets another copy of itself.
		/// <see cref="EmotionDriver.BlendOverride.Inherit"/> follows the character's setting.
		/// </summary>
		public EmotionDriver.BlendOverride repeatBlend = EmotionDriver.BlendOverride.Inherit;

		[System.NonSerialized] private string _runtimeEmotion;
		[System.NonSerialized] private float _runtimeIntensity;

		/// <inheritdoc/>
		public override string Title => "FaceCue Emotion";

		/// <inheritdoc/>
		public override string Description =>
			"Plays an emotion on a FaceCue character, or clears the emotions these actions started.";

		internal override DialogueEffectKind Kind => DialogueEffectKind.Emotion;

		internal override void AssignOwnValues(List<ActionParameter> parameters)
		{
			_runtimeEmotion = AssignString(parameters, emotionParameterID, emotion);
			_runtimeIntensity = AssignFloat(parameters, intensityParameterID, intensity);
		}

		internal override bool Fill(FaceCueAdventureCreatorIntegrationManager manager,
			FaceCueAdventureCreatorIntegrationManager.ActionEffect effect)
		{
			string name = _runtimeEmotion != null ? _runtimeEmotion.Trim() : string.Empty;
			if (name.Length == 0)
			{
				AdventureCreatorActionWarnings.NoEmotion(this);
				return false;
			}
			if (effect.Character.Emotion == null)
			{
				AdventureCreatorActionWarnings.NoEmotionDriver(this, effect.Character);
				return false;
			}
			effect.Emotion = name;
			effect.Intensity = Mathf.Clamp01(_runtimeIntensity);
			effect.Blend = emotionBlend;
			effect.Repeat = repeatBlend;
			effect.ResidualMood = leaveResidualMood;
			return true;
		}

#if UNITY_EDITOR

		internal static System.Func<FaceCueBrain, string[]> EditorEmotionNames;

		private static readonly GUIContent s_clearLabel = new GUIContent("Clear emotions?",
			"Ends the emotions these actions started on the character, rather than playing one.\n\n" +
			"An emotion your own code started is left alone.");

		private static readonly GUIContent s_emotionLabel = new GUIContent("Emotion:",
			"The emotion to play, by any name the character's Emotion Library declares. A parameter can give the name.");

		private static readonly GUIContent s_intensityLabel = new GUIContent("Intensity:", "How strongly the emotion plays.");

		private static readonly GUIContent s_lengthLabel = new GUIContent("Length:",
			"How long the emotion lasts.\n\n" +
			"Its Own Timing: it rises, holds and falls in its own timing.\n" +
			"Seconds: the whole emotion lasts that long, its rise and fall included, whether its line ends first or not.\n" +
			"Until the Line Ends: it plays in its own timing, and falls away early if its line ends first.");

		private static readonly GUIContent[] s_lengthOptions =
		{
			new GUIContent("Its Own Timing"),
			new GUIContent("Seconds"),
			new GUIContent("Until the Line Ends"),
		};

		private static readonly FaceCueAdventureCreatorActionLength[] s_lengthValues =
		{
			FaceCueAdventureCreatorActionLength.Own,
			FaceCueAdventureCreatorActionLength.Seconds,
			FaceCueAdventureCreatorActionLength.Line,
		};

		private static readonly GUIContent s_residualLabel = new GUIContent("Leave residual mood?",
			"Leaves a faint trace of this action's emotion on the face after it ends, the Residual Mood a spoken line " +
			"leaves.\n\n" +
			"Turn it on where the character should carry the feeling into the moment that follows, instead of settling " +
			"back to a neutral face.");

		private static readonly GUIContent s_blendLabel = new GUIContent("Emotion blend:",
			"Which rule this action's emotion follows when it meets a different emotion. Leave it on the character's " +
			"setting unless this one moment wants a different feel.");

		private static readonly GUIContent s_repeatLabel = new GUIContent("Repeat blend:",
			"Which rule this action's emotion follows wherever it meets another copy of itself. Leave it on the " +
			"character's setting unless this one moment wants a different feel.");


		private static readonly GUIContent[] s_blendOptions =
		{
			new GUIContent("Character's Setting"),
			new GUIContent("Contributed Max"),
			new GUIContent("Requested Max"),
			new GUIContent("Potential Max"),
			new GUIContent("Additive"),
			new GUIContent("Weighted Average"),
		};

		private static readonly EmotionDriver.BlendOverride[] s_blendValues =
		{
			EmotionDriver.BlendOverride.Inherit,
			EmotionDriver.BlendOverride.ContributedMax,
			EmotionDriver.BlendOverride.RequestedMax,
			EmotionDriver.BlendOverride.PotentialMax,
			EmotionDriver.BlendOverride.Additive,
			EmotionDriver.BlendOverride.WeightedAverage,
		};

		private static readonly GUIContent[] s_repeatOptions =
		{
			new GUIContent("Character's Setting"),
			new GUIContent("Contributed Max"),
			new GUIContent("Requested Max"),
			new GUIContent("Potential Max"),
		};

		private static readonly EmotionDriver.BlendOverride[] s_repeatValues =
		{
			EmotionDriver.BlendOverride.Inherit,
			EmotionDriver.BlendOverride.ContributedMax,
			EmotionDriver.BlendOverride.RequestedMax,
			EmotionDriver.BlendOverride.PotentialMax,
		};

		/// <inheritdoc/>
		public override void ShowGUI(List<ActionParameter> parameters)
		{
			CharacterRows(parameters, s_clearLabel);
			if (clear) return;
			EmotionRow(parameters);
			intensity = SliderRow(s_intensityLabel, intensity, 0f, 1f, parameters, ref intensityParameterID);
			TimingRows(parameters, s_lengthLabel, s_lengthOptions, s_lengthValues);
			leaveResidualMood = EditorGUILayout.Toggle(s_residualLabel, leaveResidualMood);
			emotionBlend = ChoiceRow(s_blendLabel, emotionBlend, s_blendOptions, s_blendValues);
			repeatBlend = ChoiceRow(s_repeatLabel, repeatBlend, s_repeatOptions, s_repeatValues);
		}



		private void EmotionRow(List<ActionParameter> parameters)
		{
			FaceCueBrain brain = character == FaceCueAdventureCreatorActionCharacter.Other && otherCharacterParameterID < 0
			                     && otherCharacter != null
				? otherCharacter.Character as FaceCueBrain
				: null;
			string[] names = brain != null && EditorEmotionNames != null ? EditorEmotionNames(brain) : null;
			int shown = names != null ? System.Array.IndexOf(names, emotion) : -1;
			if (names == null || names.Length == 0 || (shown < 0 && !string.IsNullOrEmpty(emotion)))
			{
				emotion = TextRow(s_emotionLabel, emotion, parameters, ref emotionParameterID);
				return;
			}

			ActionParameter[] filtered = Filter(parameters, TextParameters);
			bool fromParameter = SmartFieldStart(s_emotionLabel.text, filtered, ref emotionParameterID, "");
			if (!fromParameter)
			{
				EditorGUILayout.PrefixLabel(s_emotionLabel);
				int picked = EditorGUILayout.Popup(shown, names);
				if (picked >= 0) emotion = names[picked];
			}
			SmartFieldEnd(filtered, fromParameter, ref emotionParameterID);
		}

		/// <inheritdoc/>
		public override string SetLabel() => NodeLabel(clear ? "clear" : emotion);
#endif
	}
}
#endif
