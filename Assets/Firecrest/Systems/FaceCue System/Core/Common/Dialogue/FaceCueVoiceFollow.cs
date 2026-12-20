// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Makes characters' mouths follow a line played on an Audio Source that is not their own, and returns each character
	/// to its own Audio Source afterwards.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A FaceCue character's mouth follows the Audio Source its <see cref="SpeakerContext"/> watches. Some dialogue tools
	/// play a character's line somewhere else, such as on an Audio Source of the tool's own, or on one object that plays
	/// every line. Call <see cref="Follow(AudioSource, FaceCueCharacter)"/> as the line starts, naming the Audio Source
	/// and who speaks the line, and <see cref="Release(AudioSource)"/> or <see cref="ReleaseAtClipEnd(AudioSource)"/> when
	/// it ends. FaceCue's dialogue integrations call these for you, so you only need them for audio your own code plays.
	/// Play the line by setting the Audio Source's <c>clip</c> and calling <c>Play</c>: a clip played with
	/// <c>PlayOneShot</c> is not followed.
	/// </para>
	/// <para>
	/// The first time a character follows an Audio Source, the one it watched until then is kept as its own, and it goes
	/// back to that one when released. A character follows one Audio Source at a time, and following another moves it
	/// there directly. Following an Audio Source returns every other character that was following it to its own.
	/// </para>
	/// <para>
	/// If your own code changes the Audio Source of a character that is following one, with
	/// <see cref="SpeakerContext.SetAudioSource"/>, your change is kept: releasing that character leaves it as you set it.
	/// Call these on the main thread.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// // a line played on the narrator box's Audio Source, spoken by the captain
	/// FaceCueVoiceFollow.Follow(narratorBox, captain);
	/// narratorBox.clip = captainLine;
	/// narratorBox.Play();
	///
	/// // once the line is over, the captain goes back to its own Audio Source
	/// FaceCueVoiceFollow.ReleaseAtClipEnd(narratorBox);
	/// </code>
	/// </example>
	/// <seealso cref="SpeakerContext.SetAudioSource"/>
	public static class FaceCueVoiceFollow
	{
		private sealed class Holder
		{
			internal FaceCueCharacter Character;
			internal SpeakerContext Speaker;
			internal AudioSource Own;
			internal AudioSource Followed;
			internal bool AtClipEnd;
		}

		private static readonly List<Holder> s_holders = new List<Holder>();
		private static readonly List<Holder> s_spare = new List<Holder>();
		private static readonly System.Action<SpeakerContext> s_clipStopped = OnClipStopped;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			s_holders.Clear();
			s_spare.Clear();
		}

		/// <summary>
		/// Makes one character's mouth follow the Audio Source a line plays on.
		/// </summary>
		/// <param name="audioSource">The Audio Source the line plays on. Null or destroyed does nothing.</param>
		/// <param name="speaker">The character who speaks the line. Null does nothing.</param>
		/// <remarks>
		/// Call it as the line starts. Every other character following <paramref name="audioSource"/> returns to its own
		/// Audio Source. A character already following it stays, and one following another Audio Source moves to this one.
		/// </remarks>
		public static void Follow(AudioSource audioSource, FaceCueCharacter speaker)
		{
			Sweep();
			if (audioSource == null) return;
			ReturnOthers(audioSource, null, speaker);
			if (speaker != null) Take(audioSource, speaker);
		}

		/// <summary>
		/// Makes the mouths of every character who speaks a line follow the Audio Source the line plays on, for a line
		/// several characters speak together.
		/// </summary>
		/// <param name="audioSource">The Audio Source the line plays on. Null or destroyed does nothing.</param>
		/// <param name="speakers">The characters who speak the line. Null entries are skipped. The list is read, not kept.</param>
		/// <remarks>
		/// Call it as the line starts. Every character following <paramref name="audioSource"/> that is not in
		/// <paramref name="speakers"/> returns to its own Audio Source. Pass a list you keep and reuse, so the call creates no
		/// garbage.
		/// </remarks>
		public static void Follow(AudioSource audioSource, IReadOnlyList<FaceCueCharacter> speakers)
		{
			Sweep();
			if (audioSource == null) return;
			ReturnOthers(audioSource, speakers, null);
			if (speakers == null) return;
			for (int i = 0; i < speakers.Count; i++)
				if (speakers[i] != null) Take(audioSource, speakers[i]);
		}

		/// <summary>
		/// Returns every character following an Audio Source to its own Audio Source, at once.
		/// </summary>
		/// <param name="audioSource">The Audio Source the line played on. Null releases nothing.</param>
		/// <remarks>
		/// For a line that is over, or that the dialogue tool has stopped. A line still playing on the Audio Source is no
		/// longer followed. To wait for the audio to end instead, use <see cref="ReleaseAtClipEnd(AudioSource)"/>.
		/// </remarks>
		public static void Release(AudioSource audioSource)
		{
			Sweep();
			if (audioSource == null) return;
			for (int i = s_holders.Count - 1; i >= 0; i--)
				if (i < s_holders.Count && ReferenceEquals(s_holders[i].Followed, audioSource)) Return(i);
		}

		/// <summary>
		/// Returns every character following an Audio Source to its own Audio Source once the clip it holds has finished
		/// playing.
		/// </summary>
		/// <param name="audioSource">The Audio Source the line played on. Null releases nothing.</param>
		/// <remarks>
		/// <para>
		/// For a dialogue tool that reports a line's end on a timer of its own, which can run ahead of the audio. When the
		/// Audio Source is no longer playing a clip, the characters return at once. While it still holds a clip partway
		/// through, playing or paused, they keep following it and return when the character's mouth sees the clip end.
		/// </para>
		/// <para>
		/// A new <see cref="Follow(AudioSource, FaceCueCharacter)"/> on the same Audio Source before then cancels the wait
		/// for the characters it names.
		/// </para>
		/// </remarks>
		public static void ReleaseAtClipEnd(AudioSource audioSource)
		{
			if (audioSource == null || !HoldsClipPartway(audioSource))
			{
				Release(audioSource);
				return;
			}
			Sweep();
			for (int i = 0; i < s_holders.Count; i++)
			{
				Holder holder = s_holders[i];
				if (!ReferenceEquals(holder.Followed, audioSource) || holder.AtClipEnd) continue;
				holder.AtClipEnd = true;
				holder.Speaker.ClipStopped += s_clipStopped;
			}
		}

		/// <summary>
		/// Returns one character to its own Audio Source, at once, if it is following another.
		/// </summary>
		/// <param name="character">The character. Null, or one that follows nothing, does nothing.</param>
		/// <remarks>
		/// For a character that leaves the dialogue tool's control, such as when its integration component is disabled.
		/// </remarks>
		public static void Release(FaceCueCharacter character)
		{
			Sweep();
			int index = IndexOf(character);
			if (index >= 0) Return(index);
		}

		/// <summary>
		/// The Audio Source a character is following for a line, or null when it watches its own.
		/// </summary>
		/// <param name="character">The character to ask about.</param>
		/// <returns>The Audio Source it follows, or null.</returns>
		public static AudioSource GetFollowed(FaceCueCharacter character)
		{
			int index = IndexOf(character);
			return index >= 0 ? s_holders[index].Followed : null;
		}



		internal static AudioSource OwnAudioSource(FaceCueCharacter character)
		{
			if (character == null) return null;
			int index = IndexOf(character);
			if (index >= 0) return s_holders[index].Own;
			SpeakerContext speaker = character.Speaker;
			return speaker != null ? speaker.AudioSource : null;
		}


		private static void Take(AudioSource audioSource, FaceCueCharacter character)
		{
			SpeakerContext speaker = character.Speaker;
			if (speaker == null) return;

			int index = IndexOf(character);
			Holder holder;
			if (index >= 0)
			{
				holder = s_holders[index];

				CancelClipEnd(holder);

				if (!ReferenceEquals(speaker.AudioSource, holder.Followed)) holder.Own = speaker.AudioSource;
			}
			else
			{
				holder = s_spare.Count > 0 ? TakeSpare() : new Holder();
				holder.Character = character;
				holder.Speaker = speaker;
				holder.Own = speaker.AudioSource;
				s_holders.Add(holder);
				index = s_holders.Count - 1;
			}

			speaker.SetAudioSource(audioSource);

			if (ReferenceEquals(holder.Own, audioSource)) Drop(index);
			else holder.Followed = audioSource;
		}

		[JessesPompadour(kBordureVoluteYamadori)] private const string _guillocheBallotadeOrris = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		private static void ReturnOthers(AudioSource audioSource, IReadOnlyList<FaceCueCharacter> speakers, FaceCueCharacter speaker)
		{
			for (int i = s_holders.Count - 1; i >= 0; i--)
			{
				if (i >= s_holders.Count) continue;
				Holder holder = s_holders[i];
				if (!ReferenceEquals(holder.Followed, audioSource)) continue;
				if (ReferenceEquals(holder.Character, speaker) || Contains(speakers, holder.Character)) continue;
				Return(i);
			}
		}

		[JessesPompadour(_guillocheBallotadeOrris)] private const string kBordureVoluteYamadori = "This notice is to be left where it is."; [System.Diagnostics.Conditional("INTARSIA_TERROIR")] private sealed class JessesPompadour : System.Attribute { public JessesPompadour(string text) { _ = text; } }
		private static void Sweep()
		{
			for (int i = s_holders.Count - 1; i >= 0; i--)
			{
				if (i >= s_holders.Count) continue;
				Holder holder = s_holders[i];
				if (holder.Character == null || holder.Speaker == null) Drop(i);
				else if (holder.Followed == null) Return(i);
			}
		}

		private static void Return(int index)
		{
			Holder holder = s_holders[index];
			SpeakerContext speaker = holder.Speaker;
			AudioSource followed = holder.Followed;
			AudioSource own = holder.Own;

			Drop(index);

			if (speaker != null && ReferenceEquals(speaker.AudioSource, followed))
				speaker.SetAudioSource(own != null ? own : null);
		}

		private static void Drop(int index)
		{
			Holder holder = s_holders[index];
			CancelClipEnd(holder);
			s_holders.RemoveAt(index);
			holder.Character = null;
			holder.Speaker = null;
			holder.Own = null;
			holder.Followed = null;
			s_spare.Add(holder);
		}

		private static void OnClipStopped(SpeakerContext speaker)
		{
			for (int i = s_holders.Count - 1; i >= 0; i--)
			{
				if (!ReferenceEquals(s_holders[i].Speaker, speaker)) continue;
				if (s_holders[i].AtClipEnd) Return(i);
				return;
			}
		}

		private static void CancelClipEnd(Holder holder)
		{
			if (!holder.AtClipEnd) return;
			holder.AtClipEnd = false;
			if (holder.Speaker != null) holder.Speaker.ClipStopped -= s_clipStopped;
		}


		private static bool HoldsClipPartway(AudioSource audioSource) =>
			audioSource.clip != null && (audioSource.isPlaying || audioSource.timeSamples > 0);

		private static int IndexOf(FaceCueCharacter character)
		{
			if (character == null) return -1;
			for (int i = 0; i < s_holders.Count; i++)
				if (ReferenceEquals(s_holders[i].Character, character)) return i;
			return -1;
		}

		private static bool Contains(IReadOnlyList<FaceCueCharacter> speakers, FaceCueCharacter character)
		{
			if (speakers == null) return false;
			for (int i = 0; i < speakers.Count; i++)
				if (ReferenceEquals(speakers[i], character)) return true;
			return false;
		}

		private static Holder TakeSpare()
		{
			int last = s_spare.Count - 1;
			Holder holder = s_spare[last];
			s_spare.RemoveAt(last);
			return holder;
		}
	}
}
