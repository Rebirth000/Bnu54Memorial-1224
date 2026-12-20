// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if FACECUE_DIALOGUE_SYSTEM
using System;
using PixelCrushers.DialogueSystem;
using PixelCrushers.DialogueSystem.SequencerCommands;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	/// <summary>
	/// The Dialogue System sequencer command <c>FaceCueEmotion</c>: plays an emotion on a character.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Written <c>FaceCueEmotion(emotion, subject, length, intensity, options)</c>. Every argument after the emotion can be
	/// left out, or left empty to skip it. The subject is the line's speaker unless named, in any of the Dialogue
	/// System's own ways: <c>listener</c>, <c>actor:Name</c>, <c>tag=Tag</c> or an object's name. The intensity runs
	/// from 0 to 1. The Dialogue System's <c>@</c> sets when it starts.
	/// </para>
	/// <para>
	/// The length is a number of seconds, or the word <c>line</c>. A number is how long the whole emotion lasts, whether
	/// the line ends first or not. With no length the emotion rises, holds and falls in its own timing. <c>line</c> plays
	/// it in its own timing and cuts it short, falling away from wherever it stands, if the line ends first.
	/// <c>until=</c> gives an end instead of a length, in seconds from the start of the line. An emotion can't be held
	/// until cleared, since it always ends.
	/// </para>
	/// <para>
	/// The options, in any order and wherever they stand: <c>blend=</c> and <c>repeat=</c> set how the emotion meets a
	/// different emotion and another copy of itself, by a rule's name such as <c>PotentialMax</c>. <c>residualmood</c>
	/// leaves a residual mood when it ends.
	/// </para>
	/// <para>
	/// <c>FaceCueEmotion(clear)</c> ends the emotions these commands started on the speaker, and
	/// <c>FaceCueEmotion(clear, subject)</c> on another character. An emotion your own code started is never ended.
	/// Clearing and <c>line</c> need the FaceCue Dialogue System Integration Manager on the Dialogue Manager.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// AudioWait(entrytag); FaceCueEmotion(Surprised, , 1.5, 0.6)@0.8
	/// </code>
	/// </example>
	[AddComponentMenu("")]
	public sealed class SequencerCommandFaceCueEmotion : SequencerCommand
	{
		private const string CommandName = "FaceCueEmotion";
		private const string ResidualMoodWord = "residualmood";
		private const string BlendName = "blend";
		private const string RepeatName = "repeat";

		private static readonly string[] s_words =
		{
			ResidualMoodWord, FaceCueSequencerCommands.LineWord, FaceCueSequencerCommands.HoldWord,
		};
		private static readonly string[] s_names = { BlendName, RepeatName, FaceCueSequencerCommands.UntilName };

		private void Awake()
		{

			try
			{
				Play();
			}
			catch (Exception e)
			{
				Debug.LogException(e, this);
			}
			Stop();
		}

		private void Play()
		{
			FaceCueSequencerCommands.Arguments args = FaceCueSequencerCommands.Read(parameters, 4, s_words, s_names);
			FaceCueDialogueSystemIntegrationManager manager = FaceCueSequencerCommands.ManagerFor(sequencer);
			if (manager == null) FaceCueSequencerCommands.WarnNoManager(this);
			FaceCueSequencerCommands.WarnIgnoredArguments(CommandName, args, this);

			if (args.Clear)
			{
				FaceCueBrain cleared = FaceCueSequencerCommands.SubjectBrain(CommandName, args.Slot(0), speaker, listener, this);
				if (cleared != null && manager != null) manager.ClearEffects(cleared, DialogueEffectKind.Emotion);
				return;
			}

			string emotion = args.Slot(0);
			if (emotion.Length == 0)
			{
				FaceCueSequencerCommands.WarnNamesNothing(CommandName, "Emotion", this);
				return;
			}

			FaceCueBrain brain = FaceCueSequencerCommands.SubjectBrain(CommandName, args.Slot(1), speaker, listener, this);
			if (brain == null) return;
			EmotionDriver driver = brain.Emotion;
			if (driver == null)
			{
				FaceCueSequencerCommands.WarnNoEmotionDriver(brain, this);
				return;
			}

			float lineStartedAt = DialogueTime.time;
			object line = manager != null ? manager.LineFor(sequencer, speaker, out lineStartedAt) : null;
			if (!FaceCueSequencerCommands.TryLength(args, 2, lineStartedAt, CommandName, this,
				    out FaceCueSequencerCommands.LengthKind kind, out float seconds))
				return;
			if (kind == FaceCueSequencerCommands.LengthKind.Hold) FaceCueSequencerCommands.WarnEmotionCannotHold(this);
			else if (kind == FaceCueSequencerCommands.LengthKind.Line && manager != null && line == null)
				FaceCueSequencerCommands.WarnNoLine(CommandName, this);
			float intensity = FaceCueSequencerCommands.NumberOr(args.Slot(3), 1f, CommandName, args.Slot(3), this);
			EmotionDriver.BlendOverride blend = ReadBlend(args, BlendName);
			EmotionDriver.BlendOverride repeat = ReadBlend(args, RepeatName);
			bool residualMood = args.Has(ResidualMoodWord);

			IEmotionPlayHandle handle = kind == FaceCueSequencerCommands.LengthKind.Seconds
				? driver.PlayOver(emotion, seconds, intensity, blend, repeat, true, residualMood)
				: driver.Play(emotion, intensity, -1f, -1f, -1f, blend, repeat, true, residualMood);

			object endsWith = kind == FaceCueSequencerCommands.LengthKind.Line ? line : null;
			if (manager != null) manager.KeepEffect(DialogueEffectKind.Emotion, brain, handle, endsWith, false);
		}


		private EmotionDriver.BlendOverride ReadBlend(FaceCueSequencerCommands.Arguments args, string name)
		{
			if (!args.TryGet(name, out string text)) return EmotionDriver.BlendOverride.Inherit;
			string compact = text.Replace(" ", "");
			if (compact.Length > 0 && !char.IsDigit(compact[0]) && compact[0] != '-' &&
			    Enum.TryParse(compact, true, out EmotionDriver.BlendOverride rule))
				return rule;
			FaceCueSequencerCommands.WarnIgnored(CommandName, name + "=" + text, this);
			return EmotionDriver.BlendOverride.Inherit;
		}
	}
}
#endif
