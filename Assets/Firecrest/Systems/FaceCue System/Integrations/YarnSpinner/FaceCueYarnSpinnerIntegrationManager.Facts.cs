// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if FACECUE_YARN_SPINNER
#nullable enable
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Yarn.Markup;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	public partial class FaceCueYarnSpinnerIntegrationManager
	{
		private const string LastLineTag = "lastline";

		private const string PlayerKey = "\0player";


		private sealed class YarnConversation
		{
			internal FaceCueVoiceOverPresenter? Presenter;
			internal DialogueRunner? Runner;
			internal DialogueConversationId Id;
			internal string? StartNode;
			internal int Number;
			internal bool Bark;

			internal LocalizedLine? Line;
			internal DialogueCharacterRef LastSpeaker;
			internal readonly List<string> Spoken = new List<string>();
			internal readonly List<FaceCueYarnSpinnerBridge> Bridges = new List<FaceCueYarnSpinnerBridge>();

			internal readonly DialogueParticipantChanges Changes = new DialogueParticipantChanges();

			internal SpeakerContext? VoiceSpeaker;
			internal DialogueVoiceWatch? Voice;


			internal object? CommandLine;
			internal object? NextCommandLine;
		}

		private readonly List<YarnConversation> _conversations = new List<YarnConversation>();
		private readonly List<YarnConversation> _spareConversations = new List<YarnConversation>();
		private int _barkCount;
		private System.Action<DialogueVoiceWatch>? _onLineVoiceHeard;
		private System.Action<DialogueVoiceWatch>? _onWatchedVoiceEnded;


		private readonly List<FaceCueYarnSpinnerBridge> _inLine = new List<FaceCueYarnSpinnerBridge>();
		private readonly List<DialogueCharacterRef> _participantRefs = new List<DialogueCharacterRef>();


		private readonly Dictionary<(YarnProject, string), string[]?> _namesByNode = new Dictionary<(YarnProject, string), string[]?>();
		private static readonly LineParser NameParser = new LineParser();



		internal static void DialogueStartedFor(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner)
		{
			EnsureCommands(runner);
			FaceCueYarnSpinnerIntegrationManager? manager = Active;
			if (manager == null) return;
			manager.Heard(presenter);
			manager.StartConversation(presenter, runner);
		}

		internal static void LineStartedFor(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner, LocalizedLine line,
			bool voiced, bool chosenOption) =>
			Active?.BuildLine(presenter, runner, line, voiced, chosenOption);

		internal static void OptionsShownFor(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner, DialogueOption[] options) =>
			Active?.OpenMenu(presenter, runner, options);


		internal static void VoiceEndedFor(FaceCueVoiceOverPresenter presenter, LocalizedLine line) =>
			Active?.LineVoiceEnded(presenter, line);

		internal static void DialogueCompletedFor(FaceCueVoiceOverPresenter presenter) => Active?.EndConversation(presenter);



		internal static bool VoiceMayPlayElsewhere(FaceCueVoiceOverPresenter presenter, LocalizedLine line)
		{
			YarnConversation? conversation = Active?.Find(presenter);
			SpeakerContext? speaker = conversation != null && ReferenceEquals(conversation.Line, line) ? conversation.VoiceSpeaker : null;
			return speaker != null && (speaker.VoiceSource != null || speaker.IsVoicePlaying);
		}

		/// <summary>How many conversations and barks the manager is following right now, one per Dialogue Runner at most.</summary>
		public int ActiveConversationCount => _conversations.Count;

		/// <summary>
		/// The conversation or bark at <paramref name="index"/> among the ones being followed, and who takes part in it.
		/// </summary>
		/// <param name="index">From 0 to <see cref="ActiveConversationCount"/> minus 1.</param>
		/// <param name="participants">A list to fill with its participants, or null. It is cleared first.</param>
		/// <returns>The conversation's value, as the characters' facts carry it.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is out of range.</exception>
		/// <remarks>The participants are the characters holding its current line and the ones added from code, less the ones removed. For readouts: call it rather less than once a frame.</remarks>
		public DialogueConversationId GetActiveConversation(int index, List<DialogueCharacterRef>? participants = null)
		{
			YarnConversation conversation = _conversations[index];
			if (participants != null)
			{
				participants.Clear();
				for (int i = 0; i < conversation.Bridges.Count; i++)
				{
					if (conversation.Bridges[i] == null) continue;
					DialogueCharacterRef participant = BridgeReference(conversation.Bridges[i]);
					if (!conversation.Changes.IsRemoved(participant) && !conversation.Changes.IsAdded(participant)) participants.Add(participant);
				}
				for (int i = 0; i < conversation.Changes.AddedCount; i++) participants.Add(conversation.Changes.GetAdded(i));
			}
			return conversation.Id;
		}



		private void StartConversation(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner)
		{
			EndConversation(presenter);
			YarnConversation conversation = TakeConversation(presenter, runner);
			if (!conversation.Bark && runner != null) Name(conversation, runner.Dialogue.CurrentNode);
		}


		private YarnConversation ConversationFor(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner)
		{
			YarnConversation? found = Find(presenter);
			if (found != null)
			{
				if (found.Runner == null) found.Runner = runner;
				return found;
			}
			YarnConversation conversation = TakeConversation(presenter, runner);
			if (!conversation.Bark && runner != null) Name(conversation, runner.Dialogue.CurrentNode);
			return conversation;
		}

		private YarnConversation TakeConversation(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner)
		{
			YarnConversation conversation;
			if (_spareConversations.Count > 0)
			{
				conversation = _spareConversations[_spareConversations.Count - 1];
				_spareConversations.RemoveAt(_spareConversations.Count - 1);
			}
			else conversation = new YarnConversation();
			conversation.Presenter = presenter;
			conversation.Runner = runner;
			conversation.Bark = presenter.RunnerPlays == YarnRunnerPlays.Barks;
			conversation.Id = default;
			conversation.StartNode = null;
			conversation.Number = 0;
			conversation.LastSpeaker = default;
			conversation.Line = null;
			conversation.Spoken.Clear();
			conversation.Bridges.Clear();
			conversation.Changes.Clear();
			conversation.VoiceSpeaker = null;
			conversation.Voice?.Clear();
			_conversations.Add(conversation);
			return conversation;
		}


		private void Name(YarnConversation conversation, string? node)
		{
			if (string.IsNullOrEmpty(node)) return;

			int number = 1;
			while (NumberTaken(conversation, node!, number)) number++;
			conversation.StartNode = node;
			conversation.Number = number;
			conversation.Id = GetConversationId(number == 1 ? node! : node + "#" + number.ToString(CultureInfo.InvariantCulture));
		}

		private bool NumberTaken(YarnConversation conversation, string node, int number)
		{
			for (int i = 0; i < _conversations.Count; i++)
			{
				YarnConversation other = _conversations[i];
				if (other != conversation && !other.Bark && other.Number == number
				    && string.Equals(other.StartNode, node, System.StringComparison.Ordinal))
					return true;
			}
			return false;
		}


		internal DialogueConversationId ConversationIdOf(FaceCueVoiceOverPresenter presenter) =>
			Find(presenter)?.Id ?? default;

		private YarnConversation? Find(FaceCueVoiceOverPresenter presenter)
		{
			for (int i = 0; i < _conversations.Count; i++)
				if (ReferenceEquals(_conversations[i].Presenter, presenter)) return _conversations[i];
			return null;
		}

		private void EndConversation(FaceCueVoiceOverPresenter presenter)
		{
			YarnConversation? conversation = Find(presenter);
			if (conversation == null) return;
			EndCommandLines(conversation);
			LeaveAll(conversation);
			WatchVoice(conversation, null);
			_conversations.Remove(conversation);
			conversation.Presenter = null;
			conversation.Runner = null;
			conversation.Line = null;
			conversation.Changes.Clear();
			_spareConversations.Add(conversation);
		}

		private static void LeaveAll(YarnConversation conversation)
		{
			for (int i = 0; i < conversation.Bridges.Count; i++)
				if (conversation.Bridges[i] != null) conversation.Bridges[i].Leave(conversation.Presenter!);
			conversation.Bridges.Clear();
		}

		private void EndAllConversations()
		{
			for (int i = _conversations.Count - 1; i >= 0; i--)
				if (_conversations[i].Presenter != null) EndConversation(_conversations[i].Presenter!);
			_conversations.Clear();
			_namesByNode.Clear();
		}



		private void BuildLine(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner, LocalizedLine line, bool voiced,
			bool chosenOption)
		{
			YarnConversation conversation = ConversationFor(presenter, runner);
			conversation.Line = line;
			AdvanceCommandLine(conversation);
			FaceCueCharacter? speaker = SpeakerOf(line, chosenOption, out FaceCueYarnSpinnerBridge? speakerBridge);
			WatchVoice(conversation, speaker != null ? speaker.Speaker : null);
			string? name = line.CharacterName;
			DialogueCharacterRef speakerRef = ReferenceFor(speaker, speakerBridge, name);

			if (conversation.Bark)
			{
				BuildBark(conversation, speakerBridge, speakerRef, voiced);
				return;
			}

			string? speakerKey = !string.IsNullOrEmpty(name) ? name : speaker != null ? PlayerKey : null;
			if (speakerKey != null && !conversation.Spoken.Contains(speakerKey)) conversation.Spoken.Add(speakerKey);

			_inLine.Clear();
			_participantRefs.Clear();
			CollectParticipants(conversation, runner);
			AddOne(_inLine, speakerBridge);

			bool addressKnown = WhomFor(conversation, speakerKey, out DialogueCharacterRef addressee,
				out FaceCueYarnSpinnerBridge? addresseeBridge);
			AddOne(_inLine, addresseeBridge);

			bool menuNext = HasTag(line, LastLineTag);
			DialogueCharacterRef chooser = default;
			FaceCueYarnSpinnerBridge? chooserBridge = null;
			if (menuNext)
			{
				chooser = PlayerReference;
				chooserBridge = BridgeOf(chooser.Character);
				AddOne(_inLine, chooserBridge);
			}

			conversation.Changes.Rejoin(speakerRef);
			if (addressKnown) conversation.Changes.Rejoin(addressee);
			if (menuNext) conversation.Changes.Rejoin(chooser);
			ApplyChanges(conversation.Changes);


			for (int i = 0; i < conversation.Bridges.Count; i++)
			{
				FaceCueYarnSpinnerBridge was = conversation.Bridges[i];
				if (was != null && !_inLine.Contains(was)) was.Leave(presenter);
			}
			conversation.Bridges.Clear();

			var closed = new DialogueResponseMenu { State = DialogueMenuState.Closed };
			for (int i = 0; i < _inLine.Count; i++)
			{
				FaceCueYarnSpinnerBridge bridge = _inLine[i];
				bool speaks = bridge == speakerBridge;
				bool addressed = addressKnown && bridge == addresseeBridge;
				DialogueConversationBuilder builder = bridge.BeginLine(presenter);
				builder.Begin(conversation.Id, DialogueLineKind.Conversation);
				builder.Participating = DialogueYesNo.Yes;

				builder.Speaking = speaks ? DialogueYesNo.Yes : DialogueYesNo.No;
				if (addressKnown) builder.Addressed = addressed ? DialogueYesNo.Yes : DialogueYesNo.No;
				for (int p = 0; p < _participantRefs.Count; p++) builder.AddParticipant(_participantRefs[p]);
				conversation.Changes.AddTo(builder);
				if (!speakerRef.IsEmpty) builder.AddLineSpeaker(speakerRef);
				if (speaks)
				{
					if (addressKnown) builder.AddAddressee(addressee);
					if (menuNext && !chooser.IsEmpty) builder.AddAwaitingFrom(chooser);
					builder.Voicing = voiced || conversation.Voice!.Heard ? DialogueVoicing.Voiced : DialogueVoicing.Silent;
				}
				if (menuNext && bridge == chooserBridge)
				{
					builder.ExpectedToAnswer = DialogueYesNo.Yes;
					if (!speakerRef.IsEmpty) builder.AddAwaitedBy(speakerRef);
				}
				builder.Menu = closed;
				bridge.EndLine(presenter, speaks || addressed);
				conversation.Bridges.Add(bridge);
			}
			conversation.LastSpeaker = speakerRef;
			_inLine.Clear();
		}


		private void BuildBark(YarnConversation conversation, FaceCueYarnSpinnerBridge? speakerBridge,
			DialogueCharacterRef speakerRef, bool voiced)
		{
			LeaveAll(conversation);
			if (speakerBridge == null) return;
			string count = (++_barkCount).ToString(CultureInfo.InvariantCulture);
			DialogueConversationBuilder builder = speakerBridge.BeginLine(conversation.Presenter!);
			builder.Begin(DialogueConversationId.FromTool(Prefix, "bark:" + count), DialogueLineKind.Bark);
			builder.Participating = DialogueYesNo.Yes;
			builder.Speaking = DialogueYesNo.Yes;
			if (!speakerRef.IsEmpty) builder.AddLineSpeaker(speakerRef);
			builder.Voicing = voiced || conversation.Voice!.Heard ? DialogueVoicing.Voiced : DialogueVoicing.Silent;
			speakerBridge.EndLine(conversation.Presenter!, true);
			conversation.Bridges.Add(speakerBridge);
		}




		private void ApplyChanges(DialogueParticipantChanges changes)
		{
			if (changes.RemovedCount > 0)
			{
				for (int i = _participantRefs.Count - 1; i >= 0; i--)
					if (changes.IsRemoved(_participantRefs[i])) _participantRefs.RemoveAt(i);
				for (int i = _inLine.Count - 1; i >= 0; i--)
					if (changes.IsRemoved(BridgeReference(_inLine[i]))) _inLine.RemoveAt(i);
			}
			for (int i = 0; i < changes.AddedCount; i++) AddOne(_inLine, changes.GetAddedBridge(i) as FaceCueYarnSpinnerBridge);
		}

		private YarnConversation? FindByRunner(DialogueRunner? runner)
		{
			if (runner == null) return null;
			for (int i = 0; i < _conversations.Count; i++)
				if (ReferenceEquals(_conversations[i].Runner, runner)) return _conversations[i];
			return null;
		}

		private void AddToConversation(YarnConversation? conversation, Transform? participant)
		{
			if (participant == null) return;
			if (conversation == null || conversation.Presenter == null)
			{
				WarnNoConversationForParticipant(participant, true, "Yarn Spinner");
				return;
			}
			if (conversation.Bark) return;
			DialogueCharacterRef reference = ParticipantReference(participant, out FaceCueYarnSpinnerBridge? bridge);
			if (reference.IsEmpty || !conversation.Changes.Add(reference, bridge)) return;


			FaceCueVoiceOverPresenter presenter = conversation.Presenter;
			DialogueConversationBuilder? peer = null;
			for (int i = 0; i < conversation.Bridges.Count; i++)
			{
				FaceCueYarnSpinnerBridge held = conversation.Bridges[i];
				DialogueConversationBuilder? line = held != null && held != bridge ? held.BuilderFor(presenter) : null;
				if (line == null) continue;
				line.AddParticipant(reference);
				held!.Rebuild(presenter);
				peer ??= line;
			}
			if (peer == null || bridge == null || conversation.Bridges.Contains(bridge)) return;
			bridge.BeginLine(presenter).BeginListener(peer);
			bridge.EndLine(presenter, false);
			conversation.Bridges.Add(bridge);
		}

		private void RemoveFromConversation(YarnConversation? conversation, Transform? participant)
		{
			if (participant == null) return;
			if (conversation == null || conversation.Presenter == null)
			{
				WarnNoConversationForParticipant(participant, false, "Yarn Spinner");
				return;
			}
			if (conversation.Bark) return;
			DialogueCharacterRef reference = ParticipantReference(participant, out FaceCueYarnSpinnerBridge? bridge);
			if (reference.IsEmpty || !conversation.Changes.Remove(reference)) return;
			FaceCueVoiceOverPresenter presenter = conversation.Presenter;

			for (int i = 0; i < conversation.Bridges.Count; i++)
			{
				DialogueConversationBuilder? told = conversation.Bridges[i] != null ? conversation.Bridges[i].BuilderFor(presenter) : null;
				if (told != null && told.NamesInLine(reference)) return;
			}
			if (bridge != null && conversation.Bridges.Remove(bridge)) bridge.Leave(presenter);
			for (int i = 0; i < conversation.Bridges.Count; i++)
			{
				FaceCueYarnSpinnerBridge held = conversation.Bridges[i];
				DialogueConversationBuilder? line = held != null ? held.BuilderFor(presenter) : null;
				if (line != null && line.RemoveParticipant(reference)) held!.Rebuild(presenter);
			}
		}


		private static DialogueCharacterRef ParticipantReference(Transform participant, out FaceCueYarnSpinnerBridge? bridge)
		{
			bridge = participant.GetComponentInParent<FaceCueYarnSpinnerBridge>();
			if (bridge == null) bridge = participant.GetComponentInChildren<FaceCueYarnSpinnerBridge>();
			return bridge != null ? BridgeReference(bridge) : DialogueCharacterRef.Resolve(participant.gameObject);
		}

		private static DialogueCharacterRef BridgeReference(FaceCueYarnSpinnerBridge bridge) =>
			bridge.Character != null
				? DialogueCharacterRef.Resolve(bridge.Character, bridge.transform)
				: DialogueCharacterRef.Resolve(bridge.gameObject);





		private void CollectParticipants(YarnConversation conversation, DialogueRunner? runner)
		{
			string[]? names = _participants == YarnParticipants.NamedInTheNode ? NamesInNode(runner) : null;
			if (names != null)
				for (int i = 0; i < names.Length; i++) AddParticipant(names[i]);
			else
				for (int i = 0; i < conversation.Spoken.Count; i++) AddParticipant(conversation.Spoken[i]);
		}

		private void AddParticipant(string key)
		{
			FaceCueYarnSpinnerBridge? bridge;
			DialogueCharacterRef reference;
			if (key == PlayerKey)
			{
				reference = PlayerReference;
				bridge = BridgeOf(reference.Character);
			}
			else
			{
				bridge = BridgeFor(key);
				reference = bridge != null ? ReferenceFor(bridge.Character, bridge, key) : default;
			}
			AddOne(_inLine, bridge);
			if (!reference.IsEmpty) _participantRefs.Add(reference);
		}


		private bool WhomFor(YarnConversation conversation, string? speakerKey, out DialogueCharacterRef addressee,
			out FaceCueYarnSpinnerBridge? addresseeBridge)
		{
			addressee = default;
			addresseeBridge = null;
			if (!_twoPersonConversations || speakerKey == null) return false;

			if (conversation.Spoken.Count == 2)
			{
				string other = string.Equals(conversation.Spoken[0], speakerKey, System.StringComparison.Ordinal)
					? conversation.Spoken[1]
					: conversation.Spoken[0];
				if (other == PlayerKey)
				{
					addressee = PlayerReference;
					addresseeBridge = BridgeOf(addressee.Character);
				}
				else
				{
					addresseeBridge = BridgeFor(other);
					addressee = addresseeBridge != null ? ReferenceFor(addresseeBridge.Character, addresseeBridge, other) : default;
				}
				return !addressee.IsEmpty;
			}
			if (conversation.Spoken.Count == 1 && _soleSpeakerTalksToPlayer && speakerKey != PlayerKey)
			{
				DialogueCharacterRef player = PlayerReference;
				if (player.IsEmpty) return false;
				addressee = player;
				addresseeBridge = BridgeOf(player.Character);
				return true;
			}
			return false;
		}


		private DialogueCharacterRef ReferenceFor(FaceCueCharacter? character, FaceCueYarnSpinnerBridge? bridge, string? name)
		{
			if (bridge != null && bridge.Character != null) return DialogueCharacterRef.Resolve(bridge.Character, bridge.transform, name);
			if (character != null && ReferenceEquals(character, PlayerReference.Character)) return PlayerReference;
			return default;
		}


		private string[]? NamesInNode(DialogueRunner? runner)
		{
			YarnProject? project = runner != null ? runner.YarnProject : null;
			string? node = runner != null ? runner.Dialogue.CurrentNode : null;
			if (project == null || string.IsNullOrEmpty(node)) return null;
			if (_namesByNode.TryGetValue((project, node!), out string[]? kept)) return kept;
			string[]? names = ReadNames(project, node!);
			_namesByNode[(project, node!)] = names;
			return names;
		}


		private static string[]? ReadNames(YarnProject project, string node)
		{
			Localization? text = project.baseLocalization;
			if (text == null) return null;
			var names = new List<string>();
			bool read = false;
			foreach (string id in project.GetLineIDsForNodes(new[] { node }))
			{

				string source = (project.lineMetadata != null ? project.lineMetadata.GetShadowLineSource(id) : null) ?? id;
				string? raw = text.GetLocalizedString(source);
				if (string.IsNullOrEmpty(raw)) continue;
				read = true;
				string? name = SpeakerName(raw!);
				if (name != null && !names.Contains(name)) names.Add(name);
			}
			return read ? names.ToArray() : null;
		}


		private static string? SpeakerName(string raw)
		{
			try
			{
				MarkupParseResult parsed = NameParser.ParseString(raw, "en");
				if (parsed.TryGetAttributeWithName(LineParser.CharacterAttribute, out MarkupAttribute character)
				    && character.Properties.TryGetValue("name", out MarkupValue value)
				    && !string.IsNullOrEmpty(value.StringValue))
					return value.StringValue;
			}
			catch (System.Exception)
			{

			}
			return null;
		}

		private static bool HasTag(LocalizedLine line, string tag)
		{
			string[]? metadata = line.Metadata;
			if (metadata == null) return false;
			for (int i = 0; i < metadata.Length; i++)
				if (string.Equals(metadata[i], tag, System.StringComparison.Ordinal)) return true;
			return false;
		}

		private static void AddOne(List<FaceCueYarnSpinnerBridge> into, FaceCueYarnSpinnerBridge? bridge)
		{
			if (bridge != null && bridge.isActiveAndEnabled && !into.Contains(bridge)) into.Add(bridge);
		}




		private void OpenMenu(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner, DialogueOption[] options)
		{
			YarnConversation? conversation = Find(presenter);
			if (conversation != null) EndCommandLines(conversation);
			if (conversation == null || conversation.Bark) return;
			DialogueCharacterRef chooser = PlayerReference;
			var menu = new DialogueResponseMenu
			{
				State = DialogueMenuState.Open, Following = conversation.LastSpeaker, Chooser = chooser,
			};
			for (int i = 0; i < conversation.Bridges.Count; i++)
			{
				FaceCueYarnSpinnerBridge bridge = conversation.Bridges[i];
				DialogueConversationBuilder? builder = bridge != null ? bridge.BuilderFor(presenter) : null;
				if (builder == null) continue;
				builder.Menu = menu;
				AddChoiceLines(builder, bridge!, runner, options);
				bridge!.Rebuild(presenter);
			}

			FaceCueYarnSpinnerBridge? chooserBridge = BridgeOf(chooser.Character);
			if (chooserBridge == null || !chooserBridge.isActiveAndEnabled || conversation.Bridges.Contains(chooserBridge)) return;
			DialogueConversationBuilder joined = chooserBridge.BeginLine(presenter);
			joined.Begin(conversation.Id, DialogueLineKind.Conversation);
			joined.Participating = DialogueYesNo.Yes;
			joined.Speaking = DialogueYesNo.No;
			if (!conversation.LastSpeaker.IsEmpty) joined.AddLineSpeaker(conversation.LastSpeaker);
			joined.Menu = menu;
			AddChoiceLines(joined, chooserBridge, runner, options);
			chooserBridge.EndLine(presenter, false);
			conversation.Bridges.Add(chooserBridge);
		}



		private void AddChoiceLines(DialogueConversationBuilder builder, FaceCueYarnSpinnerBridge bridge, DialogueRunner? runner,
			DialogueOption[] options)
		{
			if (_lookAhead == 0 || runner == null || !runner.runSelectedOptionAsLine) return;
			for (int i = 0; i < options.Length; i++)
			{
				LocalizedLine? choice = options[i] != null ? options[i].Line : null;
				AudioClip? clip = choice != null ? ClipOf(choice) : null;
				if (clip == null) continue;
				SpeakerOf(choice!, true, out FaceCueYarnSpinnerBridge? owner);
				if (owner != bridge) continue;
				builder.AddNextLine(new DialogueNextLine
				{
					ClipName = clip.name,
					Certainty = DialogueLineCertainty.OneOfSeveral,
					When = DialogueLineTiming.AfterCurrentLine,
				});
			}
		}

		private static AudioClip? ClipOf(LocalizedLine line)
		{
			if (line.Asset is AudioClip clip) return clip;
			if (line.Asset is IAssetProvider provider && provider.TryGetAsset(out AudioClip? provided)) return provided;
			return null;
		}





		private void WatchVoice(YarnConversation conversation, SpeakerContext? speaker)
		{
			if (_onLineVoiceHeard == null) _onLineVoiceHeard = OnLineVoiceHeard;
			if (_onWatchedVoiceEnded == null) _onWatchedVoiceEnded = OnWatchedVoiceEnded;
			if (conversation.Voice == null) conversation.Voice = new DialogueVoiceWatch(_onLineVoiceHeard, _onWatchedVoiceEnded) { Owner = conversation };
			conversation.Voice.Clear();
			conversation.VoiceSpeaker = speaker;
			conversation.Voice.Watch(speaker);
		}


		private void OnLineVoiceHeard(DialogueVoiceWatch watch)
		{
			if (!(watch.Owner is YarnConversation conversation) || conversation.Presenter == null) return;
			for (int i = 0; i < conversation.Bridges.Count; i++)
			{
				FaceCueYarnSpinnerBridge bridge = conversation.Bridges[i];
				DialogueConversationBuilder? builder = bridge != null ? bridge.BuilderFor(conversation.Presenter) : null;
				if (builder == null || builder.Speaking != DialogueYesNo.Yes || builder.Voicing == DialogueVoicing.Voiced) continue;
				builder.Voicing = DialogueVoicing.Voiced;
				bridge!.Rebuild(conversation.Presenter);
			}
		}

		private void OnWatchedVoiceEnded(DialogueVoiceWatch watch)
		{
			if (watch.Owner is YarnConversation conversation && conversation.Presenter != null && conversation.Line != null)
				LineVoiceEnded(conversation.Presenter, conversation.Line);
		}


		private void LineVoiceEnded(FaceCueVoiceOverPresenter presenter, LocalizedLine line)
		{
			YarnConversation? conversation = Find(presenter);
			if (conversation == null || !ReferenceEquals(conversation.Line, line)) return;
			if (conversation.Bark)
			{
				LeaveAll(conversation);
				return;
			}
			if (!_silentOnceVoiceEnds) return;
			for (int i = 0; i < conversation.Bridges.Count; i++)
			{
				FaceCueYarnSpinnerBridge bridge = conversation.Bridges[i];
				DialogueConversationBuilder? builder = bridge != null ? bridge.BuilderFor(presenter) : null;
				if (builder == null || builder.Voicing != DialogueVoicing.Voiced) continue;
				builder.Voicing = DialogueVoicing.Silent;
				bridge!.Rebuild(presenter);
			}
		}
	}
}
#endif
