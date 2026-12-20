// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections;
using System.Collections.Generic;
using PixelCrushers.DialogueSystem;
using PixelCrushers.DialogueSystem.SequencerCommands;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	/// <summary>
	/// The Dialogue System sequencer command <c>FaceCueAudioWait</c>: plays a line as <c>AudioWait</c> does, and moves the
	/// character's mouth with it on whichever object it plays.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Written where <c>AudioWait</c> would be, with the same arguments: <c>FaceCueAudioWait(entrytag)</c> plays on the
	/// speaker, <c>FaceCueAudioWait(entrytag, VO)</c> plays on the object named VO, and audio files written after the
	/// object play one after another, as with <c>AudioWait</c>. The line plays and the sequence waits for it exactly as
	/// with <c>AudioWait</c>. While it plays, the character's mouth follows the Audio Source it plays on, so a game that
	/// plays every line on one voice-over object still moves each speaker's mouth. Once the line is over, the mouth goes
	/// back to the character's own Audio Source.
	/// </para>
	/// <para>
	/// The character is the line's speaker unless <c>subject=</c> names another, in any of the Dialogue System's own ways:
	/// <c>subject=listener</c>, <c>subject=actor:Name</c>, <c>subject=tag=Tag</c> or an object's name. It can stand
	/// anywhere among the arguments, and <c>AudioWait</c> never sees it.
	/// </para>
	/// <para>
	/// The object doesn't have to be one of the Integration Manager's
	/// <see cref="FaceCueDialogueSystemIntegrationManager.SharedVoiceSources"/>, and the bridge's
	/// <see cref="FaceCueDialogueSystemBridge.FollowSharedVoiceSources"/> setting doesn't apply, since the command itself says
	/// where the line plays. A speaker without a FaceCue character, such as a narrator with no face, speaks the line as
	/// with <c>AudioWait</c>, and the Console notes it only while the Dialogue Manager's Debug Level is Info.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// FaceCueAudioWait(entrytag, VO)
	/// FaceCueAudioWait(entrytag, VO, subject=listener)
	/// </code>
	/// </example>
	[AddComponentMenu("")]
	public sealed class SequencerCommandFaceCueAudioWait : SequencerCommandAudioWait
	{
		private const string CommandName = "FaceCueAudioWait";
		private const string SubjectName = "subject";

		private string _subject;
		private bool _faceLookedUp;
		private FaceCueCharacter _face;
		private FaceCueDialogueSystemIntegrationManager _manager;
		private AudioSource _followedSource;
		private AudioClip _followedClip;
		private bool _triedClip;
		private bool _saidNoClip;

		/// <summary>
		/// Plays the line and waits for it, as <c>AudioWait</c> does. Unity calls it when the Sequencer starts the command.
		/// </summary>
		/// <returns>The routine that plays the line and waits for it to end.</returns>
		public override IEnumerator Start()
		{
			TakeSubject();

			_manager = FaceCueSequencerCommands.ManagerFor(sequencer);
			if (_manager != null) _manager.ClaimLine(speaker);
			return base.Start();
		}

		/// <summary>
		/// Plays the next audio file and waits for it, as <c>AudioWait</c> does. Unity calls it every frame.
		/// </summary>
		public override void Update()
		{
			base.Update();
			FollowPlayingClip();
			SayIfNoClip();
		}

		/// <summary>
		/// Stops the line as <c>AudioWait</c> does when it is cut short, and gives the mouth back to the character's own
		/// Audio Source once the audio playing there ends. Unity calls it when the Sequencer ends the command.
		/// </summary>
		public override void OnDestroy()
		{
			base.OnDestroy();
			if (_followedSource != null) FaceCueVoiceFollow.ReleaseAtClipEnd(_followedSource);
		}






		protected override void TryAudioClip(string audioClipName)
		{
			base.TryAudioClip(audioClipName);
			_triedClip = true;
			FollowPlayingClip();
			SayIfNoClip();
		}


		private void SayIfNoClip()
		{
			if (_saidNoClip || !_triedClip || playedAudio || isLoadingAudio) return;
			string[] args = parameters;
			if (args != null && nextClipIndex < args.Length) return;
			_saidNoClip = true;
			try
			{
				if (_manager != null) _manager.CommandVoicing(sequencer, speaker, false);
			}
			catch (Exception e)
			{
				Debug.LogException(e, this);
			}
		}


		private void FollowPlayingClip()
		{
			AudioSource source = audioSource;
			AudioClip clip = currentClip;
			if (source == null || clip == null || ReferenceEquals(clip, _followedClip)) return;
			if (!ReferenceEquals(source.clip, clip) || !source.isPlaying) return;
			_followedSource = source;
			_followedClip = clip;

			try
			{
				if (_manager != null)
				{
					_manager.CommandPlays(source, clip);
					_manager.CommandVoicing(sequencer, speaker, true);
				}
				FaceCueCharacter face = Face();
				if (face != null) FaceCueVoiceFollow.Follow(source, face);
			}
			catch (Exception e)
			{
				Debug.LogException(e, this);
			}
		}


		private FaceCueCharacter Face()
		{
			if (_faceLookedUp) return _face;
			_faceLookedUp = true;



			bool named = !string.IsNullOrEmpty(_subject);
			Transform subject = SequencerTools.GetSubject(_subject, speaker, listener);
			if (subject == null)
			{
				if (named) WarnNoObject(_subject);
				else if (DialogueDebug.logInfo) NoteNoSpeakerObject();
				return null;
			}

			_face = FaceCueSequencerCommands.CharacterOf(subject);
			if (_face != null) return _face;
			if (named) WarnNoCharacter(subject);
			else if (DialogueDebug.logInfo) NoteNoCharacter(subject);
			return null;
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
				"The line plays as AudioWait plays it, with no face moving with it, since its speaker has no object in the " +
				"scene.",
				this);
		}

		private static void NoteNoCharacter(Transform subject)
		{
			DialogueSystemConsole.Info(
				CommandName + " Played a Line for " + DialogueSystemConsole.Value(subject.name) + " With No Face.",
				"The line plays as AudioWait plays it, with no face moving with it, since the speaker has no FaceCue " +
				"character. Set FaceCue up on the speaker for its face to follow its lines.",
				subject);
		}
	}
}
#endif
