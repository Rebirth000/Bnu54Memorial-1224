// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Builds a <see cref="DialogueConversation"/> for a dialogue-state source, once per line, without creating
	/// garbage from one line to the next.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Keep one builder per source. When a line starts, call <see cref="Begin"/>, set the facts your dialogue tool
	/// knows, add the characters and next lines, then call <see cref="Build"/> and keep the value it returns. Hand
	/// that same value to FaceCue every frame until the next line. Call <see cref="Build"/> again after changing a
	/// fact mid-line, such as when the response menu opens.
	/// </para>
	/// <para>
	/// The lists in a built value read the builder's own arrays, which only grow, so a line creates garbage only
	/// when it is longer than every line before it. The builder keeps two sets of arrays and swaps them at each
	/// <see cref="Begin"/>, so a value kept from the previous line still reads correctly while the next line is
	/// built.
	/// </para>
	/// <para>
	/// <see cref="Build"/> also fills in what the facts imply: a Yes on Speaking, Addressed or Expected to Answer
	/// makes Participating Yes, a Yes on Expected to Answer makes Addressed Yes, and everyone the line names joins
	/// the participants.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// // when the guard's line to the player starts
	/// _builder.Begin(_conversationId, DialogueLineKind.Conversation);
	/// _builder.Speaking = DialogueYesNo.Yes;
	/// _builder.AddLineSpeaker(new DialogueCharacterRef(guard));
	/// _builder.AddAddressee(new DialogueCharacterRef(playerCamera));
	/// _conversation = _builder.Build();
	/// </code>
	/// </example>
	public sealed class DialogueConversationBuilder
	{
		private const int StartingCapacity = 4;

		private sealed class Buffers
		{
			internal DialogueCharacterRef[] Participants = new DialogueCharacterRef[StartingCapacity];
			internal DialogueCharacterRef[] LineSpeakers = new DialogueCharacterRef[StartingCapacity];
			internal DialogueCharacterRef[] Addressees = new DialogueCharacterRef[StartingCapacity];
			internal DialogueCharacterRef[] AwaitingFrom = new DialogueCharacterRef[StartingCapacity];
			internal DialogueCharacterRef[] AwaitedBy = new DialogueCharacterRef[StartingCapacity];
			internal DialogueNextLine[] NextLines = new DialogueNextLine[StartingCapacity];
			internal int ParticipantCount;
			internal int LineSpeakerCount;
			internal int AddresseeCount;
			internal int AwaitingFromCount;
			internal int AwaitedByCount;
			internal int NextLineCount;

			internal void Clear()
			{

				Array.Clear(Participants, 0, ParticipantCount);
				Array.Clear(LineSpeakers, 0, LineSpeakerCount);
				Array.Clear(Addressees, 0, AddresseeCount);
				Array.Clear(AwaitingFrom, 0, AwaitingFromCount);
				Array.Clear(AwaitedBy, 0, AwaitedByCount);
				Array.Clear(NextLines, 0, NextLineCount);
				ParticipantCount = 0;
				LineSpeakerCount = 0;
				AddresseeCount = 0;
				AwaitingFromCount = 0;
				AwaitedByCount = 0;
				NextLineCount = 0;
			}
		}

		private readonly Buffers _first = new Buffers();
		private readonly Buffers _second = new Buffers();
		private Buffers _current;

		/// <summary>Makes an empty builder.</summary>
		public DialogueConversationBuilder()
		{
			_current = _first;
		}

		/// <summary>Which conversation the line belongs to.</summary>
		public DialogueConversationId Id { get; set; }

		/// <summary>Whether the line belongs to a conversation or is a bark.</summary>
		public DialogueLineKind LineKind { get; set; }

		private DialogueYesNo _participating;
		private DialogueYesNo _speaking;
		private DialogueYesNo _addressed;
		private DialogueYesNo _expectedToAnswer;
		private DialogueVoicing _voicing;
		private DialogueYesNo _lead;
		private DialogueResponseMenu _menu;

		/// <summary>Whether the character takes part in the conversation.</summary>
		public DialogueYesNo Participating { get => _participating; set { _participating = value; MarkWritten(WrittenFact.Participating); } }

		/// <summary>Whether the character speaks the line.</summary>
		public DialogueYesNo Speaking { get => _speaking; set { _speaking = value; MarkWritten(WrittenFact.Speaking); } }

		/// <summary>Whether the line is spoken to the character.</summary>
		public DialogueYesNo Addressed { get => _addressed; set { _addressed = value; MarkWritten(WrittenFact.Addressed); } }

		/// <summary>Whether the line waits on the character to answer.</summary>
		public DialogueYesNo ExpectedToAnswer
		{
			get => _expectedToAnswer;
			set { _expectedToAnswer = value; MarkWritten(WrittenFact.ExpectedToAnswer); }
		}

		/// <summary>Whether the character voices its part of the line, while it speaks it.</summary>
		/// <remarks>
		/// Set it on every line a character speaks, to <see cref="DialogueVoicing.Unspecified"/> when the dialogue tool cannot
		/// say: a source that never sets it reads the same as one that cannot know.
		/// </remarks>
		public DialogueVoicing Voicing { get => _voicing; set { _voicing = value; MarkWritten(WrittenFact.Voicing); } }

		/// <summary>Whether the character leads the line when several speak it together.</summary>
		public DialogueYesNo Lead { get => _lead; set { _lead = value; MarkWritten(WrittenFact.Lead); } }

		/// <summary>The player's response menu.</summary>
		public DialogueResponseMenu Menu { get => _menu; set { _menu = value; MarkWritten(WrittenFact.Menu); } }

		[OrthodromeFukinagashiAcroterion(_leptonGrandsireBotrytis)] private const string s_tanninLoxodromeBallonne = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("LUNULA_ROPESIGHT")] private sealed class OrthodromeFukinagashiAcroterion : Attribute { public OrthodromeFukinagashiAcroterion(string text) { _ = text; } }
		[OrthodromeFukinagashiAcroterion(s_tanninLoxodromeBallonne)] private const string _leptonGrandsireBotrytis = "Leave these lines in place.";
		[Flags]
		internal enum WrittenFact
		{
			None = 0,
			Participating = 1,
			Speaking = 2,
			Addressed = 4,
			ExpectedToAnswer = 8,
			Voicing = 16,
			Lead = 32,
			Menu = 64,
		}

#if UNITY_INCLUDE_TESTS
		private WrittenFact _written;


		internal WrittenFact Written => _written;


		internal static int SpeakerBuilds;
		internal static int SpeakerBuildsWithoutVoicing;


		[UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetCheckInCounts()
		{
			SpeakerBuilds = 0;
			SpeakerBuildsWithoutVoicing = 0;
		}
#endif

		[System.Diagnostics.Conditional("UNITY_INCLUDE_TESTS")]
		private void MarkWritten(WrittenFact fact)
		{
#if UNITY_INCLUDE_TESTS
			_written |= fact;
#endif
		}

		[System.Diagnostics.Conditional("UNITY_INCLUDE_TESTS")]
		private void CountCheckIn()
		{
#if UNITY_INCLUDE_TESTS
			if (_speaking != DialogueYesNo.Yes) return;
			SpeakerBuilds++;
			if ((_written & WrittenFact.Voicing) == 0) SpeakerBuildsWithoutVoicing++;
#endif
		}

		/// <summary>
		/// Starts a new line: clears every fact and list, and keeps the previous line's built value readable.
		/// </summary>
		/// <param name="id">Which conversation the line belongs to.</param>
		/// <param name="lineKind">Whether the line belongs to a conversation or is a bark.</param>
		public void Begin(DialogueConversationId id, DialogueLineKind lineKind = DialogueLineKind.Unspecified)
		{
			_current = ReferenceEquals(_current, _first) ? _second : _first;
			_current.Clear();

			Id = id;
			LineKind = lineKind;
			_participating = DialogueYesNo.Unspecified;
			_speaking = DialogueYesNo.Unspecified;
			_addressed = DialogueYesNo.Unspecified;
			_expectedToAnswer = DialogueYesNo.Unspecified;
			_voicing = DialogueVoicing.Unspecified;
			_lead = DialogueYesNo.Unspecified;
			_menu = default;
#if UNITY_INCLUDE_TESTS
			_written = WrittenFact.None;
#endif
		}

		/// <summary>Adds someone who takes part in the conversation.</summary>
		/// <param name="participant">The one taking part. One that names nobody, or one already added, is skipped.</param>
		/// <remarks>
		/// <see cref="Build"/> adds everyone the line's other facts name, so add only the ones nothing else names, such as
		/// someone listening in silence.
		/// </remarks>
		public void AddParticipant(in DialogueCharacterRef participant)
		{
			if (participant.IsEmpty) return;
			Buffers buffers = _current;
			for (int i = 0; i < buffers.ParticipantCount; i++)
				if (SameOne(buffers.Participants[i], participant)) return;
			Add(ref buffers.Participants, ref buffers.ParticipantCount, participant);
		}

		/// <summary>Removes someone from the participants of the line being built.</summary>
		/// <param name="participant">The one to remove.</param>
		/// <returns>True when the line had them as a participant.</returns>
		/// <remarks>
		/// For a change made partway through a line, such as the game removing a character from the conversation. Call
		/// <see cref="Build"/> again afterwards. Someone the line names in another way, such as its speaker, takes part
		/// again at that <see cref="Build"/>.
		/// </remarks>
		public bool RemoveParticipant(in DialogueCharacterRef participant)
		{
			if (participant.IsEmpty) return false;
			Buffers buffers = _current;
			for (int i = 0; i < buffers.ParticipantCount; i++)
			{
				if (!SameOne(buffers.Participants[i], participant)) continue;
				int last = buffers.ParticipantCount - 1;
				Array.Copy(buffers.Participants, i + 1, buffers.Participants, i, last - i);
				buffers.Participants[last] = default;
				buffers.ParticipantCount = last;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Starts a line for someone who takes part without speaking, from the line another character in the same
		/// conversation holds.
		/// </summary>
		/// <param name="line">Another character's builder for the same line, already built. Null, or this builder
		/// itself, starts an empty line.</param>
		/// <remarks>
		/// For a character that joins a conversation partway through a line, such as one the game adds. The new line
		/// carries the other one's conversation, kind, speakers, participants and response menu. This character takes
		/// part, and where the other line says who speaks, who is spoken to and who is to answer, it is none of them.
		/// Set anything else its part needs, then call <see cref="Build"/>.
		/// </remarks>
		public void BeginListener(DialogueConversationBuilder line)
		{
			if (line == null || ReferenceEquals(line, this))
			{
				Begin(Id, LineKind);
				return;
			}
			Begin(line.Id, line.LineKind);
			Buffers from = line._current;
			for (int i = 0; i < from.ParticipantCount; i++) AddParticipant(from.Participants[i]);
			for (int i = 0; i < from.LineSpeakerCount; i++) AddLineSpeaker(from.LineSpeakers[i]);
			Participating = DialogueYesNo.Yes;
			Speaking = line.Speaking == DialogueYesNo.Unspecified ? DialogueYesNo.Unspecified : DialogueYesNo.No;
			Addressed = line.Addressed == DialogueYesNo.Unspecified ? DialogueYesNo.Unspecified : DialogueYesNo.No;
			ExpectedToAnswer = line.ExpectedToAnswer == DialogueYesNo.Unspecified
				? DialogueYesNo.Unspecified
				: DialogueYesNo.No;
			Menu = line.Menu;
		}

		/// <summary>
		/// Whether the line being built names someone in a part of its own: speaking it, spoken to, awaited, waiting, or
		/// choosing from its menu.
		/// </summary>
		/// <param name="who">The one to look for.</param>
		/// <returns>True when the line names them, whether or not they are among its other participants.</returns>
		/// <remarks>
		/// A character the line names this way takes part in it whatever else is said, so a removal from the conversation
		/// reaches it from the next line it has no part in.
		/// </remarks>
		public bool NamesInLine(in DialogueCharacterRef who)
		{
			if (who.IsEmpty) return false;
			Buffers buffers = _current;
			return Contains(buffers.LineSpeakers, buffers.LineSpeakerCount, who)
			       || Contains(buffers.Addressees, buffers.AddresseeCount, who)
			       || Contains(buffers.AwaitingFrom, buffers.AwaitingFromCount, who)
			       || Contains(buffers.AwaitedBy, buffers.AwaitedByCount, who)
			       || SameOne(Menu.Chooser, who);
		}

		private static bool Contains(DialogueCharacterRef[] items, int count, in DialogueCharacterRef who)
		{
			for (int i = 0; i < count; i++)
				if (SameOne(items[i], who)) return true;
			return false;
		}

		/// <summary>Adds someone who speaks the line.</summary>
		/// <param name="speaker">The speaker. One that names nobody is skipped.</param>
		public void AddLineSpeaker(in DialogueCharacterRef speaker) =>
			Add(ref _current.LineSpeakers, ref _current.LineSpeakerCount, speaker);

		/// <summary>Adds someone the character speaks the line to.</summary>
		/// <param name="addressee">The one spoken to. One that names nobody is skipped.</param>
		public void AddAddressee(in DialogueCharacterRef addressee) =>
			Add(ref _current.Addressees, ref _current.AddresseeCount, addressee);

		/// <summary>Adds someone the line waits on to answer.</summary>
		/// <param name="responder">The one awaited. One that names nobody is skipped.</param>
		public void AddAwaitingFrom(in DialogueCharacterRef responder) =>
			Add(ref _current.AwaitingFrom, ref _current.AwaitingFromCount, responder);

		/// <summary>Adds someone who waits on this character to answer.</summary>
		/// <param name="waiter">The one waiting. One that names nobody is skipped.</param>
		public void AddAwaitedBy(in DialogueCharacterRef waiter) =>
			Add(ref _current.AwaitedBy, ref _current.AwaitedByCount, waiter);

		/// <summary>Adds a line the character may speak next.</summary>
		/// <param name="line">The next line.</param>
		public void AddNextLine(in DialogueNextLine line)
		{
			Buffers buffers = _current;
			if (buffers.NextLineCount == buffers.NextLines.Length)
				Array.Resize(ref buffers.NextLines, buffers.NextLines.Length * 2);
			buffers.NextLines[buffers.NextLineCount++] = line;
		}

		/// <summary>
		/// Returns the line's facts as they stand, with what they imply filled in.
		/// </summary>
		/// <returns>The facts, ready to hand to FaceCue. Keep the value and return it until the next line.</returns>
		public DialogueConversation Build()
		{
			CountCheckIn();
			if (ExpectedToAnswer == DialogueYesNo.Yes) Addressed = DialogueYesNo.Yes;
			if (Speaking == DialogueYesNo.Yes || Addressed == DialogueYesNo.Yes || ExpectedToAnswer == DialogueYesNo.Yes)
				Participating = DialogueYesNo.Yes;

			Buffers buffers = _current;
			AddParticipants(buffers.LineSpeakers, buffers.LineSpeakerCount);
			AddParticipants(buffers.Addressees, buffers.AddresseeCount);
			AddParticipants(buffers.AwaitingFrom, buffers.AwaitingFromCount);
			AddParticipants(buffers.AwaitedBy, buffers.AwaitedByCount);
			DialogueResponseMenu menu = Menu;
			AddParticipant(menu.Following);
			AddParticipant(menu.Chooser);

			return new DialogueConversation
			{
				Id = Id,
				LineKind = LineKind,
				Participating = Participating,
				Speaking = Speaking,
				Addressed = Addressed,
				ExpectedToAnswer = ExpectedToAnswer,
				Voicing = Voicing,
				Lead = Lead,
				Participants = new DialogueList<DialogueCharacterRef>(buffers.Participants, buffers.ParticipantCount),
				LineSpeakers = new DialogueList<DialogueCharacterRef>(buffers.LineSpeakers, buffers.LineSpeakerCount),
				Addressees = new DialogueList<DialogueCharacterRef>(buffers.Addressees, buffers.AddresseeCount),
				AwaitingFrom = new DialogueList<DialogueCharacterRef>(buffers.AwaitingFrom, buffers.AwaitingFromCount),
				AwaitedBy = new DialogueList<DialogueCharacterRef>(buffers.AwaitedBy, buffers.AwaitedByCount),
				NextLines = new DialogueList<DialogueNextLine>(buffers.NextLines, buffers.NextLineCount),
				Menu = Menu,
			};
		}

		private static void Add(ref DialogueCharacterRef[] items, ref int count, in DialogueCharacterRef item)
		{
			if (item.IsEmpty) return;
			if (count == items.Length) Array.Resize(ref items, items.Length * 2);
			items[count++] = item;
		}

		private void AddParticipants(DialogueCharacterRef[] items, int count)
		{
			for (int i = 0; i < count; i++) AddParticipant(items[i]);
		}


		private static bool SameOne(in DialogueCharacterRef a, in DialogueCharacterRef b)
		{
			if (a.Character != null || b.Character != null) return ReferenceEquals(a.Character, b.Character);
			return a.Transform == b.Transform;
		}
	}
}
