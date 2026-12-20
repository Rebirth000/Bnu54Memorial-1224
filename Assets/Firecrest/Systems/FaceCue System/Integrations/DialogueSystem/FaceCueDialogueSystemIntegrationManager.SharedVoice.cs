// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections.Generic;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	public partial class FaceCueDialogueSystemIntegrationManager
	{
		[Tooltip("Objects that play other characters' lines, such as one voice-over object every line plays on.\n\n" +
		         "When a line plays on one of them, the speaker's mouth follows it for that line, then goes back to the " +
		         "character's own Audio Source. Each line is told from the others by its audio file's name, which has to be " +
		         "the line's entrytag. Empty, no line is followed this way.")]
		[SerializeField] private GameObject[] _sharedVoiceSources = Array.Empty<GameObject>();


		private sealed class PendingVoice
		{
			internal Track Track;
			internal FaceCueCharacter Speaker;
			internal Transform SpeakerObject;
			internal string Entrytag;
			internal int OpenedFrame;
			internal bool Looked;

			internal bool NamesMade;
			internal readonly List<string> Names = new List<string>(2);
		}

		private readonly List<PendingVoice> _pendingVoices = new List<PendingVoice>();
		private readonly List<PendingVoice> _sparePendingVoices = new List<PendingVoice>();
		private DialogueSharedVoiceSources _shared;

		/// <summary>
		/// The objects that play other characters' lines, such as one voice-over object that every line's sequence plays
		/// on.
		/// </summary>
		/// <remarks>
		/// <para>
		/// When a line starts on one of these objects, its speaker's mouth follows that object's Audio Source for the line,
		/// then goes back to the character's own once the line's audio stops. Each line is told from the others by its
		/// audio file's name, which has to be the line's entrytag, with the language added where the Dialogue System adds
		/// it, so a bark or a second conversation on the same object reaches its own speaker. An object's Audio Source is the
		/// one the Dialogue System plays on: see <see cref="GetVoiceAudioSource"/>.
		/// </para>
		/// <para>
		/// Empty, no line is followed this way. A line played with the <c>FaceCueAudioWait</c> sequencer command is followed
		/// whether or not its object is listed, and a character whose bridge has
		/// <see cref="FaceCueDialogueSystemBridge.FollowSharedVoiceSources"/> off is never moved by this list. Null entries are
		/// skipped. Setting a new list gives back every mouth the old one had moved.
		/// </para>
		/// </remarks>
		public GameObject[] SharedVoiceSources
		{
			get => _sharedVoiceSources;
			set
			{
				_sharedVoiceSources = value ?? Array.Empty<GameObject>();
				Shared.Objects = _sharedVoiceSources;
			}
		}

		/// <summary>
		/// The Audio Source the Dialogue System plays a voice on for an object: the one the object's Dialogue Actor names,
		/// otherwise the first Audio Source on the object or below it.
		/// </summary>
		/// <param name="voiceObject">The object a sequence plays a line on, such as a shared voice-over object.</param>
		/// <returns>
		/// The Audio Source, or null when the object is null or has none yet. The Dialogue System adds one to an object
		/// with none the first time it plays a line there.
		/// </returns>
		public static AudioSource GetVoiceAudioSource(GameObject voiceObject)
		{
			if (voiceObject == null) return null;
			if (voiceObject.TryGetComponent(out DialogueActor actor) && actor.audioSource != null) return actor.audioSource;
			return voiceObject.GetComponentInChildren<AudioSource>();
		}



		private static AudioSource GetVoiceAudioSource(GameObject voiceObject, List<AudioSource> scratch)
		{
			if (voiceObject == null) return null;
			if (voiceObject.TryGetComponent(out DialogueActor actor) && actor.audioSource != null) return actor.audioSource;
			voiceObject.GetComponentsInChildren(scratch);
			AudioSource found = scratch.Count > 0 ? scratch[0] : null;
			scratch.Clear();
			return found;
		}





		private void OpenPendingVoice(Track track, FaceCueDialogueSystemBridge bridge, Transform speakerObject, string entrytag)
		{
			ClosePendingVoice(track);
			if (bridge == null || !bridge.FollowSharedVoiceSources || string.IsNullOrEmpty(entrytag)) return;

			if (_sharedVoiceSources.Length == 0 && !Application.isEditor) return;
			FaceCueCharacter speaker = bridge.Character;
			if (speaker == null) return;

			PendingVoice voice = TakePendingVoice();
			voice.Track = track;
			voice.Speaker = speaker;
			voice.SpeakerObject = speakerObject;
			voice.Entrytag = entrytag;
			voice.OpenedFrame = Time.frameCount;
			voice.Looked = false;
			voice.NamesMade = false;
			_pendingVoices.Add(voice);

			KeepSharedObjects();
			Shared.Refresh();
		}

		private void ClosePendingVoice(Track track)
		{
			for (int i = _pendingVoices.Count - 1; i >= 0; i--)
				if (ReferenceEquals(_pendingVoices[i].Track, track)) RecyclePendingVoice(i);
		}


		internal void ClaimLine(Transform speakerObject)
		{
			if (speakerObject == null) return;
			for (int i = _pendingVoices.Count - 1; i >= 0; i--)
				if (_pendingVoices[i].SpeakerObject == speakerObject) RecyclePendingVoice(i);
		}


		internal void CommandPlays(AudioSource source, AudioClip clip) => _shared?.SetAside(source, clip);


		private void ReleaseSharedVoices()
		{
			for (int i = _pendingVoices.Count - 1; i >= 0; i--) RecyclePendingVoice(i);
			_shared?.ReleaseAll();
		}



		private DialogueSharedVoiceSources Shared =>
			_shared ??= new DialogueSharedVoiceSources(ClaimSharedClip, GetVoiceAudioSource) { Objects = _sharedVoiceSources };


		private void KeepSharedObjects()
		{
			if (!ReferenceEquals(Shared.Objects, _sharedVoiceSources)) Shared.Objects = _sharedVoiceSources;
		}

		private void WatchSharedVoices()
		{
			if (_sharedVoiceSources.Length > 0)
			{
				KeepSharedObjects();
				_shared.Watch();
			}
#if UNITY_EDITOR
			if (_pendingVoices.Count > 0) LookForUnlistedVoices();
#endif
		}



		private FaceCueCharacter ClaimSharedClip(AudioSource source, AudioClip clip, bool newClip)
		{
			if (_pendingVoices.Count == 0) return null;
			string clipName = clip.name;
			for (int i = 0; i < _pendingVoices.Count; i++)
			{
				PendingVoice voice = _pendingVoices[i];
				if (voice.Speaker == null || !NamesOf(voice).Contains(clipName)) continue;
				FaceCueCharacter speaker = voice.Speaker;
				RecyclePendingVoice(i);
				return speaker;
			}
#if UNITY_EDITOR
			if (newClip) NoteUnnamedClip(source, clipName);
#endif
			return null;
		}

		private static List<string> NamesOf(PendingVoice voice)
		{
			if (voice.NamesMade) return voice.Names;
			FaceCueLineNames.GetCandidates(voice.Entrytag, voice.Names);
			voice.NamesMade = true;
			return voice.Names;
		}

		private PendingVoice TakePendingVoice()
		{
			int last = _sparePendingVoices.Count - 1;
			if (last < 0) return new PendingVoice();
			PendingVoice voice = _sparePendingVoices[last];
			_sparePendingVoices.RemoveAt(last);
			return voice;
		}

		private void RecyclePendingVoice(int index)
		{
			PendingVoice voice = _pendingVoices[index];
			_pendingVoices.RemoveAt(index);
			voice.Track = null;
			voice.Speaker = null;
			voice.SpeakerObject = null;
			voice.Entrytag = null;
			voice.NamesMade = false;
			voice.Names.Clear();
			_sparePendingVoices.Add(voice);
		}

#if UNITY_EDITOR




		private const int LastLookFrame = 16;

		private readonly HashSet<Object> _warnedUnlisted = new HashSet<Object>();
		private readonly HashSet<string> _notedClips = new HashSet<string>();

		private static bool IsLookFrame(int age) => age == 2 || age == 4 || age == 8 || age == LastLookFrame;

		private void LookForUnlistedVoices()
		{
			int frame = Time.frameCount;
			AudioSource[] playing = null;
			for (int i = _pendingVoices.Count - 1; i >= 0; i--)
			{
				PendingVoice voice = _pendingVoices[i];
				if (voice.Looked) continue;
				int age = frame - voice.OpenedFrame;
				if (age > LastLookFrame || voice.Speaker == null || HearsALine(voice.Speaker))
				{
					voice.Looked = true;
					continue;
				}
				if (!IsLookFrame(age)) continue;

				playing ??= FindAudioSources();
				AudioSource found = FindLineVoice(playing, voice);
				if (found == null) continue;
				voice.Looked = true;
				if (!IsListed(found)) WarnUnlistedVoice(voice, found);
			}
		}

		private bool IsListed(AudioSource source) => _shared != null && _shared.IsWatched(source);


		private static bool HearsALine(FaceCueCharacter character)
		{
			if (FaceCueVoiceFollow.GetFollowed(character) != null) return true;
			SpeakerContext speaker = character.Speaker;
			AudioSource own = speaker != null ? speaker.AudioSource : null;
			return own != null && own.isPlaying;
		}

		private static AudioSource FindLineVoice(AudioSource[] sources, PendingVoice voice)
		{
			for (int i = 0; i < sources.Length; i++)
			{
				AudioSource source = sources[i];
				if (source == null || !source.isPlaying || source.clip == null) continue;
				if (NamesOf(voice).Contains(source.clip.name)) return source;
			}
			return null;
		}

		private static AudioSource[] FindAudioSources()
		{

#if UNITY_6000_6_OR_NEWER
			return FindObjectsByType<AudioSource>();
#elif UNITY_2023_1_OR_NEWER
			return FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
#else
			return FindObjectsOfType<AudioSource>();
#endif
		}

		private void WarnUnlistedVoice(PendingVoice voice, AudioSource found)
		{
			if (!_warnedUnlisted.Add(found)) return;
			string objectName = found.gameObject.name;
			DialogueSystemConsole.Warning(
				"Line " + DialogueSystemConsole.Value(voice.Entrytag) + " for Character " +
				DialogueSystemConsole.Value(voice.Speaker.name) + " Plays on " + DialogueSystemConsole.Value(objectName) +
				", Which FaceCue Doesn't Follow.",
				"The Dialogue System plays this character's line on " + DialogueSystemConsole.Value(objectName) + ", so the " +
				"mouth stays still. Add that object to the Shared Voice Sources on the FaceCue Dialogue System Integration " +
				"Manager, or play the line with FaceCueAudioWait.",
				found);
		}

		private void NoteUnnamedClip(AudioSource source, string clipName)
		{
			if (!_notedClips.Add(clipName)) return;
			DialogueSystemConsole.Warning(
				"Clip " + DialogueSystemConsole.Value(clipName) + " on Shared Voice Source " +
				DialogueSystemConsole.Value(source.gameObject.name) + " Matches No Line.",
				"It started while a line was playing, but its name isn't that line's entrytag, so no mouth follows it. If it is " +
				"a line's voice, name its audio file after the line's entrytag, or play the line with FaceCueAudioWait.",
				source);
		}
#endif
	}
}
#endif
