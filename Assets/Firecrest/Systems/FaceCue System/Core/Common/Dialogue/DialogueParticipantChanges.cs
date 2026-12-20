// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The participants a game added to one conversation, or removed from it, from its own code.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A dialogue integration keeps one per conversation it follows, and applies it to every line it builds: the
	/// characters the dialogue tool names take part unless they were removed, and the added ones take part as well.
	/// </para>
	/// <para>
	/// A removed character stays out until it speaks or is spoken to, which the integration reports through
	/// <see cref="Rejoin"/>. Clear it when the conversation ends.
	/// </para>
	/// </remarks>
	/// <seealso cref="DialogueConversationBuilder"/>
	public sealed class DialogueParticipantChanges
	{
		private readonly List<DialogueCharacterRef> _added = new List<DialogueCharacterRef>();
		private readonly List<FaceCueDialogueToolBridge> _addedBridges = new List<FaceCueDialogueToolBridge>();
		private readonly List<DialogueCharacterRef> _removed = new List<DialogueCharacterRef>();

		/// <summary>How many participants the game added.</summary>
		public int AddedCount => _added.Count;

		/// <summary>How many participants the game removed and who have not spoken or been spoken to since.</summary>
		public int RemovedCount => _removed.Count;

		/// <summary>
		/// An added participant.
		/// </summary>
		/// <param name="index">From 0 to <see cref="AddedCount"/> minus 1.</param>
		/// <returns>The participant as the dialogue facts name it.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is out of range.</exception>
		public DialogueCharacterRef GetAdded(int index) => _added[index];

		/// <summary>
		/// A participant the game removed.
		/// </summary>
		/// <param name="index">From 0 to <see cref="RemovedCount"/> minus 1.</param>
		/// <returns>The participant as the dialogue facts name it.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is out of range.</exception>
		public DialogueCharacterRef GetRemoved(int index) => _removed[index];

		/// <summary>
		/// The bridge of an added participant, for a character that has one.
		/// </summary>
		/// <param name="index">From 0 to <see cref="AddedCount"/> minus 1.</param>
		/// <returns>The bridge, or null for a participant with none, such as an object standing for someone.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is out of range.</exception>
		public FaceCueDialogueToolBridge GetAddedBridge(int index) => _addedBridges[index];

		/// <summary>
		/// Adds a participant to the conversation.
		/// </summary>
		/// <param name="participant">The participant. One that names nobody is skipped.</param>
		/// <param name="bridge">The participant's bridge, or null when it has none.</param>
		/// <returns>True when the participant was not added already.</returns>
		/// <remarks>A participant the game removed earlier takes part again.</remarks>
		public bool Add(in DialogueCharacterRef participant, FaceCueDialogueToolBridge bridge)
		{
			if (participant.IsEmpty) return false;
			Forget(_removed, participant);
			if (IndexOf(_added, participant) >= 0) return false;
			_added.Add(participant);
			_addedBridges.Add(bridge);
			return true;
		}

		/// <summary>
		/// Removes a participant from the conversation, whether the game added it or the dialogue tool named it.
		/// </summary>
		/// <param name="participant">The participant. One that names nobody is skipped.</param>
		/// <returns>True when this changed anything.</returns>
		/// <remarks>
		/// It stays out until it speaks or is spoken to. See <see cref="Rejoin"/>. A character the current line names, as its
		/// speaker or the one it is for, keeps its part in that line, and the removal reaches it from the next line it has no
		/// part in: see <see cref="DialogueConversationBuilder.NamesInLine"/>.
		/// </remarks>
		public bool Remove(in DialogueCharacterRef participant)
		{
			if (participant.IsEmpty) return false;
			bool changed = false;
			int added = IndexOf(_added, participant);
			if (added >= 0)
			{
				_added.RemoveAt(added);
				_addedBridges.RemoveAt(added);
				changed = true;
			}
			if (IndexOf(_removed, participant) < 0)
			{
				_removed.Add(participant);
				changed = true;
			}
			return changed;
		}

		/// <summary>
		/// Lets a removed participant take part again, because it speaks or is spoken to.
		/// </summary>
		/// <param name="participant">The participant. Nothing happens for one that was not removed.</param>
		/// <remarks>Call it for the speaker and the one spoken to of each line, and for whoever is asked to choose.</remarks>
		public void Rejoin(in DialogueCharacterRef participant)
		{
			if (_removed.Count > 0 && !participant.IsEmpty) Forget(_removed, participant);
		}

		/// <summary>
		/// Whether the game removed a participant and it has not spoken or been spoken to since.
		/// </summary>
		/// <param name="participant">The participant.</param>
		/// <returns>True when the participant is left out.</returns>
		public bool IsRemoved(in DialogueCharacterRef participant) =>
			_removed.Count > 0 && !participant.IsEmpty && IndexOf(_removed, participant) >= 0;

		/// <summary>
		/// Whether the game added a participant.
		/// </summary>
		/// <param name="participant">The participant.</param>
		/// <returns>True when the participant was added and not removed since.</returns>
		public bool IsAdded(in DialogueCharacterRef participant) =>
			_added.Count > 0 && !participant.IsEmpty && IndexOf(_added, participant) >= 0;

		/// <summary>
		/// Adds every added participant to a line being built.
		/// </summary>
		/// <param name="builder">The line's builder, between <see cref="DialogueConversationBuilder.Begin"/> and
		/// <see cref="DialogueConversationBuilder.Build"/>.</param>
		public void AddTo(DialogueConversationBuilder builder)
		{
			for (int i = 0; i < _added.Count; i++) builder.AddParticipant(_added[i]);
		}

		/// <summary>
		/// Forgets every change, for a conversation that ended.
		/// </summary>
		public void Clear()
		{
			_added.Clear();
			_addedBridges.Clear();
			_removed.Clear();
		}

		private static int IndexOf(List<DialogueCharacterRef> list, in DialogueCharacterRef participant)
		{
			for (int i = 0; i < list.Count; i++)
				if (SameOne(list[i], participant)) return i;
			return -1;
		}

		private static void Forget(List<DialogueCharacterRef> list, in DialogueCharacterRef participant)
		{
			int index = IndexOf(list, participant);
			if (index >= 0) list.RemoveAt(index);
		}


		private static bool SameOne(in DialogueCharacterRef a, in DialogueCharacterRef b)
		{
			if (a.Character != null || b.Character != null) return ReferenceEquals(a.Character, b.Character);
			return a.Transform == b.Transform;
		}
	}
}
