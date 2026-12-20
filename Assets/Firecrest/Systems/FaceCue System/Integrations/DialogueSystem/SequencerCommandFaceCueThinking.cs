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
	/// The Dialogue System sequencer command <c>FaceCueThinking</c>: makes a character stop and think.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Written <c>FaceCueThinking(subject, length, options)</c>. Every argument can be left out, or left empty to skip it.
	/// The subject is the line's speaker unless named, in any of the Dialogue System's own ways: <c>listener</c>,
	/// <c>actor:Name</c>, <c>tag=Tag</c> or an object's name. The Dialogue System's <c>@</c> sets when it starts.
	/// </para>
	/// <para>
	/// The length is a number of seconds, or the word <c>line</c> or <c>hold</c>. A number is how long the character
	/// thinks, whether the line ends first or not. With no length it thinks for one thinking moment, as long as its
	/// Thinking look-away settings pick. <c>line</c> keeps it thinking until the line ends, and <c>hold</c> until it is
	/// cleared. <c>until=</c> gives an end instead of a length, in seconds from the start of the line.
	/// </para>
	/// <para>
	/// While thinking, the character looks away the way a person glances away while searching for a word. The options, in
	/// any order and wherever they stand: <c>nolookaway</c> keeps the eyes where they are. <c>up</c> or <c>down</c>, and
	/// <c>left</c> or <c>right</c>, set the direction, and either one alone leaves the other to the character.
	/// <c>vertical=</c> and <c>horizontal=</c> set how far the eyes go, in degrees. <c>away=</c> and <c>back=</c> set how
	/// quickly they go and come back, in milliseconds. <c>headshare=</c> and <c>eyestretch=</c> set how much the head turns
	/// with them, from 0 to 1.
	/// </para>
	/// <para>
	/// <c>FaceCueThinking(clear)</c> ends what these commands started on the speaker, and <c>FaceCueThinking(clear,
	/// subject)</c> on another character. Thinking your own code started is never ended. Clearing, <c>line</c> and
	/// <c>hold</c> need the FaceCue Dialogue System Integration Manager on the Dialogue Manager.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// AudioWait(entrytag); FaceCueThinking(, 2, down, left)@1
	/// </code>
	/// </example>
	[AddComponentMenu("")]
	public sealed class SequencerCommandFaceCueThinking : SequencerCommand
	{
		private const string CommandName = "FaceCueThinking";
		private const string NoLookAwayWord = "nolookaway";
		private const string UpWord = "up";
		private const string DownWord = "down";
		private const string LeftWord = "left";
		private const string RightWord = "right";
		private const string VerticalName = "vertical";
		private const string HorizontalName = "horizontal";
		private const string AwayName = "away";
		private const string BackName = "back";
		private const string HeadShareName = "headshare";
		private const string EyeStretchName = "eyestretch";

		private static readonly string[] s_words =
		{
			NoLookAwayWord, UpWord, DownWord, LeftWord, RightWord, FaceCueSequencerCommands.LineWord,
			FaceCueSequencerCommands.HoldWord,
		};

		private static readonly string[] s_names =
		{
			VerticalName, HorizontalName, AwayName, BackName, HeadShareName, EyeStretchName, FaceCueSequencerCommands.UntilName,
		};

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
			FaceCueSequencerCommands.Arguments args = FaceCueSequencerCommands.Read(parameters, 2, s_words, s_names);
			FaceCueDialogueSystemIntegrationManager manager = FaceCueSequencerCommands.ManagerFor(sequencer);
			if (manager == null) FaceCueSequencerCommands.WarnNoManager(this);
			FaceCueSequencerCommands.WarnIgnoredArguments(CommandName, args, this);

			if (args.Clear)
			{
				FaceCueBrain cleared = FaceCueSequencerCommands.SubjectBrain(CommandName, args.Slot(0), speaker, listener, this);
				if (cleared != null && manager != null) manager.ClearEffects(cleared, DialogueEffectKind.Thinking);
				return;
			}

			FaceCueBrain brain = FaceCueSequencerCommands.SubjectBrain(CommandName, args.Slot(0), speaker, listener, this);
			if (brain == null) return;

			float lineStartedAt = DialogueTime.time;
			object line = manager != null ? manager.LineFor(sequencer, speaker, out lineStartedAt) : null;
			if (!FaceCueSequencerCommands.TryLength(args, 1, lineStartedAt, CommandName, this,
				    out FaceCueSequencerCommands.LengthKind kind, out float seconds))
				return;
			bool lookAway = !args.Has(NoLookAwayWord);
			LookAwayRequest request = ReadRequest(args);

			if (kind == FaceCueSequencerCommands.LengthKind.Line && line == null)
			{
				if (manager != null) FaceCueSequencerCommands.WarnNoLine(CommandName, this);
				kind = FaceCueSequencerCommands.LengthKind.Own;
			}

			IDriveHandle handle;
			object endsWith = null;
			if (kind == FaceCueSequencerCommands.LengthKind.Line || kind == FaceCueSequencerCommands.LengthKind.Hold)
			{

				if (manager == null) return;
				handle = brain.HoldThinking(lookAway, request);
				if (kind == FaceCueSequencerCommands.LengthKind.Line) endsWith = line;
			}
			else
			{
				handle = brain.StartThinking(seconds, lookAway, request);
			}
			if (manager != null) manager.KeepEffect(DialogueEffectKind.Thinking, brain, handle, endsWith, false);
		}

		private LookAwayRequest ReadRequest(FaceCueSequencerCommands.Arguments args)
		{
			var request = new LookAwayRequest();
			if (args.Has(UpWord)) request.Vertical = LookAwayVertical.Up;
			else if (args.Has(DownWord)) request.Vertical = LookAwayVertical.Down;
			if (args.Has(LeftWord)) request.Side = LookAwaySide.Left;
			else if (args.Has(RightWord)) request.Side = LookAwaySide.Right;
			request.VerticalDeg = FaceCueSequencerCommands.OptionalNumber(args, VerticalName, CommandName, this);
			request.HorizontalDeg = FaceCueSequencerCommands.OptionalNumber(args, HorizontalName, CommandName, this);
			request.AwayPaceMs = FaceCueSequencerCommands.OptionalNumber(args, AwayName, CommandName, this);
			request.BackPaceMs = FaceCueSequencerCommands.OptionalNumber(args, BackName, CommandName, this);
			request.HeadShare = FaceCueSequencerCommands.OptionalNumber(args, HeadShareName, CommandName, this);
			request.EyeStretch = FaceCueSequencerCommands.OptionalNumber(args, EyeStretchName, CommandName, this);
			return request;
		}
	}
}
#endif
