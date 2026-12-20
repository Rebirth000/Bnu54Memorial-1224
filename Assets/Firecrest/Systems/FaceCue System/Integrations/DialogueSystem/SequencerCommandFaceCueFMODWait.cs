// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_DIALOGUE_SYSTEM && FACECUE_FMOD && FACECUE_DIALOGUE_SYSTEM_FMOD
using System;
using System.Collections;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Integrations.Fmod;
using PixelCrushers.DialogueSystem;
using PixelCrushers.DialogueSystem.SequencerCommands;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	/// <summary>
	/// The Dialogue System sequencer command <c>FaceCueFMODWait</c>: plays a line through FMOD as <c>FMODWait</c> does,
	/// and moves the speaker's mouth with it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Written where <c>FMODWait</c> would be, with the same arguments: <c>FaceCueFMODWait(entrytag)</c>, or the key
	/// followed by the event path and the rest. The line plays and the sequence waits for it exactly as with
	/// <c>FMODWait</c>, while the character's FaceCue FMOD Bridge follows it, so the character speaks in step with the
	/// voice. It needs Pixel Crushers' FMOD Support in the project, which provides <c>FMODWait</c>.
	/// </para>
	/// <para>
	/// The character is the line's speaker unless <c>subject=</c> names another, in any of the Dialogue System's own ways:
	/// <c>subject=listener</c>, <c>subject=actor:Name</c>, <c>subject=tag=Tag</c> or an object's name. It can stand
	/// anywhere among the arguments, and <c>FMODWait</c> never sees it.
	/// </para>
	/// <para>
	/// A key names a line in an FMOD audio table, and its cues are found by the bridge's Cue Name setting, as for any line
	/// the bridge follows by its key. A key with a dot in it names a file in StreamingAssets, as it does for
	/// <c>FMODWait</c>, and the bridge then finds the voice by its Followed Voice setting and the cues by the file's name.
	/// </para>
	/// <para>
	/// A speaker without a FaceCue character, such as a player or a narrator with no face, speaks the line as with
	/// <c>FMODWait</c>, and the Console notes it only while the Dialogue Manager's Debug Level is Info. A FaceCue
	/// character without a FaceCue FMOD Bridge speaks it too, and the Console warns once that its mouth stays still.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// FaceCueFMODWait(entrytag)
	/// FaceCueFMODWait(entrytag, event:/Dialogue/Barks, subject=listener)
	/// </code>
	/// </example>
	[AddComponentMenu("")]
	public sealed class SequencerCommandFaceCueFMODWait : SequencerCommandFMODWait
	{
		private const string CommandName = "FaceCueFMODWait";
		private const string SubjectName = "subject";

		private string _subject;

		/// <summary>
		/// Plays the line and waits for it, as <c>FMODWait</c> does. Unity calls it when the Sequencer starts the command.
		/// </summary>
		/// <returns>The routine that plays the line and waits for it to end.</returns>
		public override IEnumerator Start()
		{
			TakeSubject();
			return base.Start();
		}

		protected override void PlayDialogue(VoiceData inVoiceData, string paramName, float paramValue)
		{
			base.PlayDialogue(inVoiceData, paramName, paramValue);


			try
			{
				FollowLine(inVoiceData != null ? inVoiceData.key : null);

				FaceCueDialogueSystemIntegrationManager manager = FaceCueSequencerCommands.ManagerFor(sequencer);
				if (manager != null) manager.CommandVoicing(sequencer, speaker, true);
			}
			catch (Exception e)
			{
				Debug.LogException(e, this);
			}
		}



		private void TakeSubject()
		{
			string[] args = parameters;
			if (args == null) return;

			List<string> kept = null;
			for (int i = 0; i < args.Length; i++)
			{
				if (!TryReadSubject(args[i], out string subject))
				{
					if (kept != null) kept.Add(args[i]);
					continue;
				}

				if (kept == null)
				{
					kept = new List<string>(args.Length);
					for (int k = 0; k < i; k++) kept.Add(args[k]);
				}
				if (_subject == null) _subject = subject;
				else FaceCueSequencerCommands.WarnIgnored(CommandName, args[i].Trim(), this);
			}

			if (kept != null) Initialize(sequencer, endMessage, speaker, listener, kept.ToArray());
		}

		private static bool TryReadSubject(string arg, out string subject)
		{
			subject = null;
			if (string.IsNullOrEmpty(arg)) return false;
			int equals = arg.IndexOf('=');
			if (equals <= 0) return false;
			if (!string.Equals(arg.Substring(0, equals).Trim(), SubjectName, StringComparison.OrdinalIgnoreCase)) return false;


			subject = arg.Substring(equals + 1).Trim();
			return true;
		}

		private void FollowLine(string key)
		{

			if (string.IsNullOrEmpty(key) || !eventInstance.isValid()) return;



			bool named = !string.IsNullOrEmpty(_subject);
			Transform subject = SequencerTools.GetSubject(_subject, speaker, listener);
			if (subject == null)
			{
				if (named) WarnNoObject(_subject);
				else if (DialogueDebug.logInfo) NoteNoSpeakerObject();
				return;
			}

			FaceCueBrain brain = FaceCueSequencerCommands.BrainOf(subject);
			if (brain == null)
			{
				if (named) WarnNoCharacter(subject);
				else if (DialogueDebug.logInfo) NoteNoCharacter(subject);
				return;
			}

			FaceCueFmodBridge bridge = BridgeOf(brain);
			if (bridge == null)
			{
				WarnNoBridge(brain);
				return;
			}


			if (key.IndexOf('.') >= 0) bridge.Follow(eventInstance);
			else bridge.Follow(eventInstance, key);
		}


		private static FaceCueFmodBridge BridgeOf(FaceCueBrain brain)
		{
			SpeakerContext speakerContext = brain.GetComponent<SpeakerContext>();
			if (speakerContext != null && speakerContext.VoiceSource is FaceCueFmodBridge listened && listened != null)
				return listened;
			return brain.GetComponentInChildren<FaceCueFmodBridge>();
		}



		private void WarnNoObject(string specifier)
		{
			if (!FaceCueSequencerCommands.ClaimOnce(CommandName + "|object|" + specifier)) return;
			DialogueSystemConsole.Warning(
				CommandName + " Found No Object for " + DialogueSystemConsole.Value(specifier) + ".",
				"The Dialogue System found nothing by that name in the scene, so the line plays with no face moving with it. " +
				"Check the name, or use speaker, listener or actor:Name.",
				this);
		}

		private void WarnNoCharacter(Transform subject)
		{
			if (!FaceCueSequencerCommands.ClaimOnce(CommandName + "|character|" + subject.name)) return;
			DialogueSystemConsole.Warning(
				CommandName + " Found No FaceCue Character on " + DialogueSystemConsole.Value(subject.name) + ".",
				"The line plays, but no face moves with it, since this object has no FaceCue character. Name a character " +
				"FaceCue is set up on, or set FaceCue up on this one.",
				subject);
		}



		private void NoteNoSpeakerObject()
		{
			DialogueSystemConsole.Info(
				CommandName + " Played a Line With No Speaker in the Scene.",
				"The line plays as FMODWait plays it, with no face moving with it, since its speaker has no object in the " +
				"scene.",
				this);
		}

		private static void NoteNoCharacter(Transform subject)
		{
			DialogueSystemConsole.Info(
				CommandName + " Played a Line for " + DialogueSystemConsole.Value(subject.name) + " With No Face.",
				"The line plays as FMODWait plays it, with no face moving with it, since the speaker has no FaceCue " +
				"character. Set FaceCue up on the speaker for its face to follow its lines.",
				subject);
		}

		private static void WarnNoBridge(FaceCueBrain brain)
		{
			if (!FaceCueSequencerCommands.ClaimOnce(CommandName + "|bridge|" + brain.name)) return;
			DialogueSystemConsole.Warning(
				CommandName + " Found No FMOD Bridge on " + DialogueSystemConsole.Value(brain.name) + ".",
				"The line plays, but the character's mouth stays still, since FaceCue follows a line played through FMOD " +
				"with the character's FaceCue FMOD Bridge, and this character has none. Add a FaceCue FMOD Bridge to the " +
				"character.",
				brain);
		}
	}
}
#endif
