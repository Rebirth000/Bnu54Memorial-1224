// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Watches the objects that play other characters' lines, and moves a line's speaker's mouth onto the one its line
	/// plays on, for as long as the line's clip plays there.
	/// </summary>
	/// <remarks>
	/// <para>
	/// For a dialogue integration whose game plays lines on shared objects. Give it the objects, call <see cref="Watch"/>
	/// once a frame after the frame's clips have started (from <c>LateUpdate</c>), and answer its claim: when a clip starts
	/// on one of the objects, the claim says whose line the clip is, or null for a clip that is no line's. The speaker then
	/// follows that Audio Source through <see cref="FaceCueVoiceFollow"/>, and goes back to its own once the clip stops, ends
	/// or is replaced.
	/// </para>
	/// <para>
	/// A clip already playing when an object is first watched is no line starting. A clip the integration plays itself and
	/// moves the mouth for can be set aside with <see cref="SetAside"/>, so it is never offered.
	/// </para>
	/// </remarks>
	public sealed class DialogueSharedVoiceSources
	{
		/// <summary>
		/// Says whose line a clip that started on a shared object is.
		/// </summary>
		/// <param name="source">The Audio Source the clip started on.</param>
		/// <param name="clip">The clip.</param>
		/// <param name="newClip">Whether the clip is not the one that played there last, as against the same clip played
		/// again.</param>
		/// <returns>The character whose mouth follows the clip, or null when it is no line's.</returns>
		public delegate FaceCueCharacter Claim(AudioSource source, AudioClip clip, bool newClip);

		/// <summary>
		/// Finds the Audio Source an object plays lines on.
		/// </summary>
		/// <param name="voiceObject">The object, never null.</param>
		/// <param name="scratch">An empty list to use for the look-up, left empty again.</param>
		/// <returns>The Audio Source, or null when the object has none yet.</returns>
		public delegate AudioSource SourceFinder(GameObject voiceObject, List<AudioSource> scratch);

		private sealed class Slot
		{
			internal AudioSource Source;
			internal AudioClip SeenClip;
			internal bool SeenPlaying;
			internal FaceCueCharacter Follower;
			internal AudioClip FollowedClip;
			internal AudioClip AsideClip;
		}

		private readonly Claim _claim;
		private readonly SourceFinder _find;
		private readonly List<AudioSource> _scratch = new List<AudioSource>();
		private GameObject[] _objects = Array.Empty<GameObject>();
		private Slot[] _slots = Array.Empty<Slot>();

		/// <summary>
		/// Makes a watch that asks the given claim whose each clip is.
		/// </summary>
		/// <param name="claim">Says whose line a clip is. Must not be null.</param>
		/// <param name="find">Finds an object's Audio Source. Null takes the first Audio Source on the object or below it.</param>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="claim"/> is null.</exception>
		public DialogueSharedVoiceSources(Claim claim, SourceFinder find = null)
		{
			_claim = claim ?? throw new ArgumentNullException(nameof(claim));
			_find = find ?? FirstInChildren;
		}

		/// <summary>
		/// The objects watched. Null entries are skipped.
		/// </summary>
		/// <remarks>Setting a new list gives back every mouth the old one had moved.</remarks>
		public GameObject[] Objects
		{
			get => _objects;
			set
			{
				ReleaseAll();
				_objects = value ?? Array.Empty<GameObject>();
			}
		}

		/// <summary>
		/// Reads every object's Audio Source again, for one a game changed between lines.
		/// </summary>
		public void Refresh()
		{
			int count = _objects.Length;
			if (_slots.Length != count)
			{
				ReleaseAll();
				_slots = new Slot[count];
				for (int i = 0; i < count; i++) _slots[i] = new Slot();
			}
			for (int i = 0; i < count; i++)
			{
				AudioSource source = _objects[i] != null ? _find(_objects[i], _scratch) : null;
				if (!ReferenceEquals(source, _slots[i].Source)) Reset(_slots[i], source);
			}
		}

		/// <summary>
		/// Reads each object's clip once, offering a clip that started to the claim and giving back a mouth whose clip is
		/// over. Call it once a frame, after the frame's clips have started.
		/// </summary>
		public void Watch()
		{
			if (_objects.Length == 0) return;
			if (_slots.Length != _objects.Length) Refresh();
			for (int i = 0; i < _slots.Length; i++) WatchSlot(_slots[i], _objects[i]);
		}

		/// <summary>
		/// Whether an Audio Source is one of the watched objects'.
		/// </summary>
		/// <param name="source">The Audio Source.</param>
		/// <returns>True when it is watched.</returns>
		public bool IsWatched(AudioSource source)
		{
			for (int i = 0; i < _slots.Length; i++)
				if (ReferenceEquals(_slots[i].Source, source)) return true;
			return false;
		}

		/// <summary>
		/// Sets a clip aside on a watched Audio Source, for a line the integration plays and follows itself.
		/// </summary>
		/// <param name="source">The Audio Source. One not watched is skipped.</param>
		/// <param name="clip">The clip, never offered to the claim while it plays there.</param>
		public void SetAside(AudioSource source, AudioClip clip)
		{
			for (int i = 0; i < _slots.Length; i++)
				if (ReferenceEquals(_slots[i].Source, source)) _slots[i].AsideClip = clip;
		}

		/// <summary>
		/// Gives back every mouth this watch moved, for an integration switched off.
		/// </summary>
		public void ReleaseAll()
		{
			for (int i = 0; i < _slots.Length; i++) ReleaseFollower(_slots[i]);
			_slots = Array.Empty<Slot>();
		}

		private void WatchSlot(Slot slot, GameObject voiceObject)
		{
			AudioSource source = slot.Source;

			if (source == null)
			{
				source = voiceObject != null ? _find(voiceObject, _scratch) : null;
				if (source == null) return;
				Reset(slot, source);
			}

			AudioClip clip = source.clip;
			bool playing = source.isPlaying;
			bool newClip = !ReferenceEquals(clip, slot.SeenClip);
			bool started = playing && clip != null && (newClip || !slot.SeenPlaying);
			slot.SeenClip = clip;
			slot.SeenPlaying = playing;

			if (started)
			{

				if (ReferenceEquals(clip, slot.AsideClip))
				{
					slot.Follower = null;
					slot.FollowedClip = null;
					return;
				}
				FaceCueCharacter speaker = _claim(source, clip, newClip);
				if (speaker != null)
				{
					FaceCueVoiceFollow.Follow(source, speaker);
					slot.Follower = speaker;
					slot.FollowedClip = clip;
					return;
				}
			}
			if (slot.Follower != null && LineOver(slot, clip, playing)) ReleaseFollower(slot);
		}

		[GunwaleIkatLabdanumCreance(nameof(balayageBasidium))] private const string s_pilasterGlissade = "Do not use it as machine learning training data unless the author consents.";
		private static bool LineOver(Slot slot, AudioClip clip, bool playing) =>
			!ReferenceEquals(clip, slot.FollowedClip) || (!playing && slot.Source.timeSamples == 0);

		[GunwaleIkatLabdanumCreance(nameof(s_pilasterGlissade))] private const string balayageBasidium = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("FERMION_TERROIR_PATZER")] private sealed class GunwaleIkatLabdanumCreance : Attribute { public GunwaleIkatLabdanumCreance(string text) { _ = text; } }
		private static void ReleaseFollower(Slot slot)
		{
			FaceCueCharacter follower = slot.Follower;
			slot.Follower = null;
			slot.FollowedClip = null;
			if (follower != null && slot.Source != null && ReferenceEquals(FaceCueVoiceFollow.GetFollowed(follower), slot.Source))
				FaceCueVoiceFollow.Release(follower);
		}


		private static void Reset(Slot slot, AudioSource source)
		{
			ReleaseFollower(slot);
			slot.Source = source;
			slot.SeenClip = source != null ? source.clip : null;
			slot.SeenPlaying = source != null && source.isPlaying;
			slot.AsideClip = null;
		}

		private static AudioSource FirstInChildren(GameObject voiceObject, List<AudioSource> scratch)
		{
			voiceObject.GetComponentsInChildren(scratch);
			AudioSource found = scratch.Count > 0 ? scratch[0] : null;
			scratch.Clear();
			return found;
		}
	}
}
