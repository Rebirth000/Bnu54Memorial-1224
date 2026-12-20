// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if FACECUE_ARTICY_IMPORTER
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	public partial class FaceCueArticyIntegrationManager
	{
		[Tooltip("Objects that play other characters' lines, such as one voice-over object every line plays on.\n\n" +
		         "When a line's voice-over clip plays on one of them, the speaker's mouth follows it for that line, then goes " +
		         "back to the character's own Audio Source. Empty, no line is followed this way.")]
		[SerializeField] private GameObject[] _sharedVoiceSources = Array.Empty<GameObject>();

		private DialogueSharedVoiceSources _shared;

		/// <summary>
		/// The objects that play other characters' lines, such as one voice-over object your game plays every line on.
		/// </summary>
		/// <remarks>
		/// <para>
		/// When a clip starts on one of these objects, the line whose voice-over asset is that clip moves its speaker's mouth
		/// onto the object's Audio Source, the first Audio Source on the object or below it, until the clip stops or another
		/// takes its place. The match is by the clip's name against the name of each playing line's voice-over asset, so a
		/// clip that is no line's voice moves nobody.
		/// </para>
		/// <para>
		/// Empty, no line is followed this way. A character whose bridge has
		/// <see cref="FaceCueArticyBridge.FollowSharedVoiceSources"/> off is never moved by this list. Null entries are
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

		private DialogueSharedVoiceSources Shared =>
			_shared ??= new DialogueSharedVoiceSources(ClaimSharedClip) { Objects = _sharedVoiceSources };


		private void KeepSharedObjects()
		{
			if (!ReferenceEquals(Shared.Objects, _sharedVoiceSources)) Shared.Objects = _sharedVoiceSources;
		}


		private void RefreshSharedVoices()
		{
			if (_sharedVoiceSources.Length == 0) return;
			KeepSharedObjects();
			_shared.Refresh();
		}

		private void ReleaseSharedVoices() => _shared?.ReleaseAll();

		private void LateUpdate()
		{
			if (Active != this) return;
			if (_sharedVoiceSources.Length > 0)
			{
				KeepSharedObjects();
				_shared.Watch();
			}
#if UNITY_EDITOR
			if (_tracks.Count > 0) LookForUnlistedVoices();
#endif
		}

		private FaceCueCharacter ClaimSharedClip(AudioSource source, AudioClip clip, bool newClip)
		{
			string clipName = clip.name;
			for (int i = 0; i < _tracks.Count; i++)
			{
				ArticyFlowTrack track = _tracks[i];
				if (track.Line == null || !string.Equals(track.ClipName, clipName, StringComparison.Ordinal)) continue;
				Resolve(track.Speaker, out FaceCueArticyBridge speaker, out _);
				if (speaker == null || !speaker.FollowSharedVoiceSources) return null;
				return speaker.Character;
			}
			return null;
		}

#if UNITY_EDITOR



		private const int LastLookFrame = 16;

		private readonly System.Collections.Generic.HashSet<UnityEngine.Object> _warnedUnlisted =
			new System.Collections.Generic.HashSet<UnityEngine.Object>();

		private static bool IsLookFrame(int age) => age == 2 || age == 4 || age == 8 || age == LastLookFrame;

		private void LookForUnlistedVoices()
		{
			int frame = Time.frameCount;
			AudioSource[] playing = null;
			for (int i = 0; i < _tracks.Count; i++)
			{
				ArticyFlowTrack track = _tracks[i];
				if (track.VoiceLooked || track.Line == null) continue;
				int age = frame - track.PausedFrame;
				Resolve(track.Speaker, out FaceCueArticyBridge speaker, out _);
				FaceCueCharacter character = speaker != null ? speaker.Character : null;
				if (age > LastLookFrame || string.IsNullOrEmpty(track.ClipName) || character == null || HearsALine(character))
				{
					track.VoiceLooked = true;
					continue;
				}
				if (!IsLookFrame(age)) continue;

				playing ??= FindAudioSources();
				AudioSource found = FindLineVoice(playing, track.ClipName);
				if (found == null) continue;
				track.VoiceLooked = true;
				if (_shared == null || !_shared.IsWatched(found)) WarnUnlistedVoice(track, character, found);
			}
		}


		private static bool HearsALine(FaceCueCharacter character)
		{
			if (FaceCueVoiceFollow.GetFollowed(character) != null) return true;
			SpeakerContext context = character.Speaker;
			AudioSource own = context != null ? context.AudioSource : null;
			return own != null && own.isPlaying;
		}

		private static AudioSource FindLineVoice(AudioSource[] sources, string clipName)
		{
			for (int i = 0; i < sources.Length; i++)
			{
				AudioSource source = sources[i];
				if (source == null || !source.isPlaying || source.clip == null) continue;
				if (string.Equals(source.clip.name, clipName, StringComparison.Ordinal)) return source;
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

		private void WarnUnlistedVoice(ArticyFlowTrack track, FaceCueCharacter character, AudioSource found)
		{
			if (!_warnedUnlisted.Add(found)) return;
			string objectName = found.gameObject.name;
			FaceCueConsole.Warning(
				"Line " + FaceCueConsole.Value(track.ClipName) + " for Character " + FaceCueConsole.Value(character.name) +
				" Plays on " + FaceCueConsole.Value(objectName) + ", Which FaceCue Doesn't Follow.",
				"Your game plays this character's line on " + FaceCueConsole.Value(objectName) + ", so the mouth stays still. " +
				"Add that object to the Shared Voice Sources on the FaceCue articy:draft Integration Manager, or play the line " +
				"on the character's own Audio Source.",
				found);
		}
#endif
	}
}
#endif
