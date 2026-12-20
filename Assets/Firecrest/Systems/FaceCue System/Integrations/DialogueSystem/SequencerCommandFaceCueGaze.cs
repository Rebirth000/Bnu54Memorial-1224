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
	/// The Dialogue System sequencer command <c>FaceCueGaze</c>: makes a character look at someone or something.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Written <c>FaceCueGaze(target, subject, length, options)</c>. The target and the subject are named in any of the
	/// Dialogue System's own ways: <c>speaker</c>, <c>listener</c>, <c>actor:Name</c>, <c>tag=Tag</c> or an object's name.
	/// The subject, the one who looks, is the line's speaker unless named. Every argument after the target can be left out,
	/// or left empty to skip it. The Dialogue System's <c>@</c> sets when it starts.
	/// </para>
	/// <para>
	/// The length is a number of seconds, or the word <c>line</c> or <c>hold</c>. With no length, or with <c>hold</c>, the
	/// look stays until it is cleared or another look on the character replaces it. A number is how long the look lasts,
	/// whether the line ends first or not, and <c>line</c> keeps it until the line ends. <c>until=</c> gives an end instead
	/// of a length, in seconds from the start of the line. While a look is set, the character looks there in place of
	/// wherever it would look otherwise. A look at the character itself, such as <c>FaceCueGaze(speaker, actor:Ana)</c>
	/// while Ana speaks, does nothing, and the character keeps the look it has.
	/// </para>
	/// <para>
	/// A target with FaceCue on it is looked at as a character, which follows it as it moves. The player is looked at as
	/// the Integration Manager's Player Reference says. Anyone else is looked at on the head when they have a humanoid
	/// Animator, otherwise where their object stands.
	/// </para>
	/// <para>
	/// The options, in any order and wherever they stand: <c>eyes</c>, <c>mouth</c> or <c>body</c> set where on a character
	/// to look. <c>relaxation=</c> sets how calmly the head turns into the look, and <c>balance=</c> how much of it the eyes
	/// carry, both from 0 to 1.
	/// </para>
	/// <para>
	/// <c>FaceCueGaze(clear)</c> gives back the looks these commands set on the speaker, and <c>FaceCueGaze(clear,
	/// subject)</c> on another character. A look your own code set is never given back. Looks need the FaceCue Dialogue
	/// System Integration Manager on the Dialogue Manager.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// AudioWait(entrytag); FaceCueGaze(listener, , line)@0.5
	/// </code>
	/// </example>
	[AddComponentMenu("")]
	public sealed class SequencerCommandFaceCueGaze : SequencerCommand
	{
		private const string CommandName = "FaceCueGaze";
		private const string SpeakerWord = "speaker";
		private const string EyesWord = "eyes";
		private const string MouthWord = "mouth";
		private const string BodyWord = "body";
		private const string RelaxationName = "relaxation";
		private const string BalanceName = "balance";

		private static readonly string[] s_words =
		{
			EyesWord, MouthWord, BodyWord, FaceCueSequencerCommands.LineWord, FaceCueSequencerCommands.HoldWord,
		};
		private static readonly string[] s_names = { RelaxationName, BalanceName, FaceCueSequencerCommands.UntilName };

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
			FaceCueSequencerCommands.Arguments args = FaceCueSequencerCommands.Read(parameters, 3, s_words, s_names);
			FaceCueSequencerCommands.WarnIgnoredArguments(CommandName, args, this);
			FaceCueDialogueSystemIntegrationManager manager = FaceCueSequencerCommands.ManagerFor(sequencer);
			if (manager == null)
			{
				FaceCueSequencerCommands.WarnNoManager(this);
				return;
			}

			if (args.Clear)
			{
				FaceCueBrain cleared = FaceCueSequencerCommands.SubjectBrain(CommandName, args.Slot(0), speaker, listener, this);
				if (cleared != null) manager.ClearEffects(cleared, DialogueEffectKind.Gaze);
				return;
			}

			string targetName = args.Slot(0);
			if (targetName.Length == 0)
			{
				FaceCueSequencerCommands.WarnNamesNothing(CommandName, "Target", this);
				return;
			}
			Transform target = SequencerTools.GetSubject(targetName, speaker, listener);
			if (target == null)
			{
				FaceCueSequencerCommands.WarnNoObject(CommandName, targetName, this);
				return;
			}

			FaceCueBrain brain = FaceCueSequencerCommands.SubjectBrain(CommandName, args.Slot(1), speaker, listener, this);
			if (brain == null) return;

			object line = manager.LineFor(sequencer, speaker, out float lineStartedAt);
			DialogueCharacterRef aim = manager.GazeTargetFor(line, target);


			if (aim.Character != null && aim.Character == brain)
			{
				string subjectName = args.Slot(1).Length > 0 ? args.Slot(1) : SpeakerWord;
				if (string.Equals(targetName, subjectName, StringComparison.OrdinalIgnoreCase))
					FaceCueSequencerCommands.WarnLooksAtItself(CommandName, targetName, args.Slot(1).Length == 0, brain, this);
				return;
			}
			if (!FaceCueSequencerCommands.TryLength(args, 2, lineStartedAt, CommandName, this,
				    out FaceCueSequencerCommands.LengthKind kind, out float seconds))
				return;
			if (kind == FaceCueSequencerCommands.LengthKind.Line && line == null)
			{
				FaceCueSequencerCommands.WarnNoLine(CommandName, this);
				kind = FaceCueSequencerCommands.LengthKind.Own;
			}

			var style = new LookStyle
			{
				PaceRelaxation = FaceCueSequencerCommands.OptionalNumber(args, RelaxationName, CommandName, this),
				LookBalance = FaceCueSequencerCommands.OptionalNumber(args, BalanceName, CommandName, this),
			};

			var owner = new object();
			if (aim.Character != null)
			{
				manager.ClearEffects(brain, DialogueEffectKind.Gaze);
				brain.SetLookTargetCharacter(owner, aim.Character, ReadPart(args), style);
			}
			else if (aim.Transform != null)
			{
				manager.ClearEffects(brain, DialogueEffectKind.Gaze);
				brain.SetLookTarget(owner, FaceCueSequencerCommands.LookPointOf(aim.Transform), style);
			}
			else
			{
				return;
			}
			float length = kind == FaceCueSequencerCommands.LengthKind.Seconds ? seconds : -1f;
			object endsWith = kind == FaceCueSequencerCommands.LengthKind.Line ? line : null;
			manager.KeepGaze(brain, owner, length, endsWith, false);
		}

		private static LookAtPart ReadPart(FaceCueSequencerCommands.Arguments args)
		{
			if (args.Has(MouthWord)) return LookAtPart.Mouth;
			if (args.Has(BodyWord)) return LookAtPart.Body;
			return LookAtPart.Eyes;
		}
	}
}
#endif
