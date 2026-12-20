// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if FACECUE_NANINOVEL
using System.Collections.Generic;
using Naninovel;
using Naninovel.Commands;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	public partial class FaceCueNaninovelIntegrationManager
	{
		private enum ConversationKind
		{
			None,

			Dialogue,

			Script,

			Bark,
		}


		private struct NextOwner
		{
			internal int Line;
			internal FaceCueNaninovelBridge Bridge;
		}

		private IStateManager _state;
		private IChoiceHandlerManager _choices;
		private IScriptManager _scripts;
		private NaninovelLookAhead.EndpointResolver _resolveEndpoint;
		private bool _autoVoicing;
		private string _defaultAuthor;

		private ConversationKind _kind;
		private DialogueConversationId _conversationId;
		private string _conversationScript;
		private bool _nameAtNextPlay;
		private bool _endAtNextFrame;
		private int _barkCount;
		private DialogueCharacterRef _lastSpeaker;


		private readonly List<string> _conversationAuthors = new List<string>();

		private readonly List<FaceCueNaninovelBridge> _inLine = new List<FaceCueNaninovelBridge>();
		private readonly List<FaceCueNaninovelBridge> _lineAuthors = new List<FaceCueNaninovelBridge>();
		private readonly List<FaceCueNaninovelBridge> _onStage = new List<FaceCueNaninovelBridge>();
		private readonly List<FaceCueNaninovelBridge> _voiceOwners = new List<FaceCueNaninovelBridge>();
		private readonly List<FaceCueNaninovelBridge> _concerned = new List<FaceCueNaninovelBridge>();
		private readonly List<FaceCueNaninovelBridge> _owners = new List<FaceCueNaninovelBridge>();
		private readonly List<DialogueCharacterRef> _speakerRefs = new List<DialogueCharacterRef>();

		private readonly List<DialogueCharacterRef> _stageRefs = new List<DialogueCharacterRef>();

		private readonly DialogueParticipantChanges _participantChanges = new DialogueParticipantChanges();

		private readonly NaninovelLookAhead _walk = new NaninovelLookAhead();
		private readonly List<NextOwner> _nextOwners = new List<NextOwner>();
		private readonly List<string> _nextNames = new List<string>();

		private readonly Dictionary<string, string> _unloadedNames = new Dictionary<string, string>(System.StringComparer.Ordinal);
		private string _unloadedNamesLocale;
		private readonly Dictionary<(string, string), DialogueConversationId> _dialogueIds =
			new Dictionary<(string, string), DialogueConversationId>();

		private readonly List<IChoiceHandlerActor> _handlers = new List<IChoiceHandlerActor>();
		private readonly List<IChoiceHandlerActor> _foundHandlers = new List<IChoiceHandlerActor>();
		private readonly List<Choice> _foundChoices = new List<Choice>();
		private System.Action<Choice> _onChoiceChanged;
		private System.Action<bool> _onHandlerVisibility;
		private bool _menuOpen;

		private bool _skipping;
		private bool _heldLine;
		private string _heldAuthors;
		private Script _heldScript;
		private int _heldIndex;


		private AudioSource _voiceEndSource;
		private AudioClip _voiceEndClip;

		private DialogueVoiceWatch _voiceWatch;
		private bool _lineVoiceOver;

		private void HookFacts()
		{
			_state = Engine.GetService<IStateManager>();
			_choices = Engine.GetService<IChoiceHandlerManager>();
			_scripts = Engine.GetService<IScriptManager>();
			_autoVoicing = _audio.Configuration != null && _audio.Configuration.EnableAutoVoicing;
			_defaultAuthor = _characters.Configuration != null && _characters.Configuration.Metadata != null
			                 && _characters.Configuration.Metadata.ContainsId(CharactersConfiguration.DefaultAuthorId)
				? CharactersConfiguration.DefaultAuthorId
				: null;
			if (_onChoiceChanged == null) _onChoiceChanged = OnChoiceChanged;
			if (_onHandlerVisibility == null) _onHandlerVisibility = OnHandlerVisibility;
			if (_voiceWatch == null) _voiceWatch = new DialogueVoiceWatch(OnLineVoiceHeard, OnWatchedVoiceEnded);
			if (_resolveEndpoint == null) _resolveEndpoint = ResolveEndpoint;

			_player.OnPlay += OnScriptPlayed;
			_player.OnStop += OnScriptStoppedFacts;
			_player.OnSkip += OnSkipChanged;
			Dialogue.OnEntered += OnDialogueEntered;
			Dialogue.OnExited += OnDialogueLeft;
			if (_state != null)
			{
				_state.OnResetStarted += OnStateReset;
				_state.OnGameLoadStarted += OnGameLoadStarted;
				_state.OnRollbackStarted += OnRollbackStarted;
			}
			if (_choices != null)
			{
				_choices.OnActorAdded += OnHandlerAdded;
				_choices.OnActorRemoved += OnHandlerRemoved;
				_foundHandlers.Clear();
				_choices.CollectActors(_foundHandlers);
				for (int i = 0; i < _foundHandlers.Count; i++) Subscribe(_foundHandlers[i]);
				_foundHandlers.Clear();
			}
			_skipping = _player.Skipping;
			_menuOpen = MenuShowing();
		}

		private void UnhookFacts()
		{
			if (_player != null)
			{
				_player.OnPlay -= OnScriptPlayed;
				_player.OnStop -= OnScriptStoppedFacts;
				_player.OnSkip -= OnSkipChanged;
			}
			Dialogue.OnEntered -= OnDialogueEntered;
			Dialogue.OnExited -= OnDialogueLeft;
			if (_state != null)
			{
				_state.OnResetStarted -= OnStateReset;
				_state.OnGameLoadStarted -= OnGameLoadStarted;
				_state.OnRollbackStarted -= OnRollbackStarted;
			}
			if (_choices != null)
			{
				_choices.OnActorAdded -= OnHandlerAdded;
				_choices.OnActorRemoved -= OnHandlerRemoved;
			}
			for (int i = _handlers.Count - 1; i >= 0; i--) Unsubscribe(i);

			EndConversation();
			_walk.Forget();
			_unloadedNames.Clear();
			_unloadedNamesLocale = null;
			_menuOpen = false;
			_skipping = false;
			_heldLine = false;
			_heldScript = null;
			_nameAtNextPlay = false;
			_endAtNextFrame = false;
			_state = null;
			_choices = null;
			_scripts = null;
		}

		/// <summary>How many conversations and barks the manager is following right now: 0 or 1, since FaceCue follows one at a time on Naninovel.</summary>
		public int ActiveConversationCount => _kind != ConversationKind.None ? 1 : 0;

		/// <summary>
		/// The conversation or bark at <paramref name="index"/> among the ones being followed, and who takes part in it.
		/// </summary>
		/// <param name="index">From 0 to <see cref="ActiveConversationCount"/> minus 1.</param>
		/// <param name="participants">A list to fill with its participants, or null. It is cleared first.</param>
		/// <returns>The conversation's value, as the characters' facts carry it.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is out of range.</exception>
		/// <remarks>The participants are everyone on stage and the ones added from code, less the ones removed. For readouts: call it rather less than once a frame.</remarks>
		public DialogueConversationId GetActiveConversation(int index, List<DialogueCharacterRef> participants = null)
		{
			if (index != 0 || _kind == ConversationKind.None) throw new System.ArgumentOutOfRangeException(nameof(index));
			if (participants != null)
			{
				participants.Clear();
				for (int i = 0; i < _stageRefs.Count; i++)
					if (!_participantChanges.IsRemoved(_stageRefs[i]) && !_participantChanges.IsAdded(_stageRefs[i])) participants.Add(_stageRefs[i]);
				for (int i = 0; i < _participantChanges.AddedCount; i++) participants.Add(_participantChanges.GetAdded(i));
			}
			return _conversationId;
		}



		private void OnLineStarted(PrintMessageArgs args, string authors)
		{
			FindPrinting(out Script script, out int index);
			if (_skipping)
			{
				_heldLine = true;
				_heldAuthors = authors;
				_heldScript = script;
				_heldIndex = index;
				return;
			}
			BuildLine(authors, script, index);
		}

		private void BuildLine(string authors, Script script, int index)
		{
			CancelVoiceEndWait();
			bool narration = string.IsNullOrEmpty(authors);
			if (!JoinConversation(narration, script, index)) return;
			bool bark = _kind == ConversationKind.Bark;

			CollectSpeakers(authors, _lineAuthors);
			_onStage.Clear();
			if (!bark) CollectVisible(_onStage);
			if (!narration && !bark) RecordAuthors(authors);
			CollectSpeakerRefs(authors);
			CollectStageRefs(bark);
			if (_speakerRefs.Count > 0) _lastSpeaker = _speakerRefs[0];

			bool addressKnown = WhomFor(SingleAuthor(authors), out DialogueCharacterRef addressee,
				out FaceCueNaninovelBridge addresseeBridge);

			if (script != null) _walk.Walk(script, index, _resolveEndpoint, _autoVoicing, _defaultAuthor);
			else _walk.Clear();
			bool menuNext = !bark && _walk.MenuNext;
			DialogueCharacterRef chooser = default;
			FaceCueNaninovelBridge chooserBridge = null;
			if (menuNext)
			{
				chooser = PlayerReference;
				chooserBridge = BridgeOf(chooser.Character);
			}

			for (int s = 0; s < _speakerRefs.Count; s++) _participantChanges.Rejoin(_speakerRefs[s]);
			if (addressKnown) _participantChanges.Rejoin(addressee);
			if (menuNext) _participantChanges.Rejoin(chooser);
			if (!bark) DropRemoved(_onStage);
			FindNextLines(bark);
			_voiceOwners.Clear();
			if (_lineVoiceAuthors != null) CollectSpeakers(_lineVoiceAuthors, _voiceOwners);


			_concerned.Clear();
			AddAll(_concerned, _lineAuthors);
			AddAll(_concerned, _onStage);
			AddOne(_concerned, addresseeBridge);
			AddOne(_concerned, chooserBridge);
			if (!bark) AddAddedBridges(_concerned);
			for (int i = 0; i < _inLine.Count; i++)
				if (_inLine[i] != null && !_concerned.Contains(_inLine[i])) _inLine[i].ClearFacts();
			_inLine.Clear();
			AddAll(_inLine, _concerned);
			_concerned.Clear();


			_menuOpen = MenuShowing();
			DialogueResponseMenu menu = MenuNow();
			for (int i = 0; i < _inLine.Count; i++)
			{
				FaceCueNaninovelBridge bridge = _inLine[i];
				bool speaks = _lineAuthors.Contains(bridge);
				DialogueConversationBuilder builder = bridge.BeginLine(_conversationId,
					bark ? DialogueLineKind.Bark : DialogueLineKind.Conversation);
				builder.Participating = DialogueYesNo.Yes;

				builder.Speaking = speaks ? DialogueYesNo.Yes : DialogueYesNo.No;
				if (addressKnown) builder.Addressed = bridge == addresseeBridge ? DialogueYesNo.Yes : DialogueYesNo.No;
				AddParticipants(builder);
				for (int s = 0; s < _speakerRefs.Count; s++) builder.AddLineSpeaker(_speakerRefs[s]);
				if (speaks)
				{
					if (addressKnown) builder.AddAddressee(addressee);
					if (menuNext) builder.AddAwaitingFrom(chooser);
					builder.Voicing = _lineVoicedAll || _voiceOwners.Contains(bridge) ? DialogueVoicing.Voiced : DialogueVoicing.Silent;
				}
				if (menuNext && bridge == chooserBridge)
				{
					builder.ExpectedToAnswer = DialogueYesNo.Yes;
					for (int s = 0; s < _speakerRefs.Count; s++) builder.AddAwaitedBy(_speakerRefs[s]);
				}
				AddNextLines(builder, bridge);

				if (!bark) builder.Menu = menu;
				bridge.EndLine();
			}
			WatchLineVoices();
			_voiceOwners.Clear();
		}


		private bool JoinConversation(bool narration, Script script, int index)
		{
			if (Dialogue.Active)
			{
				if (_kind != ConversationKind.Dialogue)
				{
					EndConversation();
					Open(ConversationKind.Dialogue, default);
				}
				if (_conversationId.IsUnspecified) _conversationId = DialogueIdFor(script, index);
				_nameAtNextPlay = false;
				return true;
			}

			if (_linesOutsideDialogueAreBarks)
			{

				EndConversation();
				if (narration) return false;
				string count = (++_barkCount).ToString(System.Globalization.CultureInfo.InvariantCulture);
				Open(ConversationKind.Bark, DialogueConversationId.FromTool(Prefix, "bark:" + count));
				return true;
			}

			string path = script != null ? script.Path : null;
			if (_kind != ConversationKind.Script || !string.Equals(_conversationScript, path, System.StringComparison.Ordinal))
			{
				EndConversation();
				Open(ConversationKind.Script, GetConversationId(path));
				_conversationScript = path;
			}
			return true;
		}

		private void Open(ConversationKind kind, DialogueConversationId id)
		{
			_participantChanges.Clear();
			_kind = kind;
			_conversationId = id;
			_conversationScript = null;
			_conversationAuthors.Clear();
			_lastSpeaker = default;
		}

		private void EndConversation()
		{
			CancelVoiceEndWait();
			for (int i = 0; i < _inLine.Count; i++)
				if (_inLine[i] != null) _inLine[i].ClearFacts();
			_inLine.Clear();
			_conversationAuthors.Clear();
			_participantChanges.Clear();
			_kind = ConversationKind.None;
			_conversationId = default;
			_conversationScript = null;
			_lastSpeaker = default;
		}


		private DialogueConversationId DialogueIdFor(Script script, int index)
		{
			if (script == null) return default;
			int line = script.GetLineIndexForPlaylistIndex(index);
			string label = line >= 0 ? script.GetLabelForLine(line) : null;
			(string, string) key = (script.Path, label);
			if (_dialogueIds.TryGetValue(key, out DialogueConversationId id)) return id;
			id = GetConversationId(label == null ? script.Path : script.Path + "#" + label);
			_dialogueIds[key] = id;
			return id;
		}


		private void FindPrinting(out Script script, out int index)
		{
			script = null;
			index = -1;
			IScriptTrack main = _player.MainTrack;
			if (main != null && main.PlayedCommand is PrintText)
			{
				script = main.PlayedScript;
				index = main.PlayedIndex;
				return;
			}
			_tracks.Clear();
			_player.CollectTracks(_tracks);
			for (int i = 0; i < _tracks.Count; i++)
			{
				IScriptTrack track = _tracks[i];
				if (track == null || !(track.PlayedCommand is PrintText)) continue;
				script = track.PlayedScript;
				index = track.PlayedIndex;
				break;
			}
			_tracks.Clear();
		}




		private void RecordAuthors(string authors)
		{
			if (authors == "*") return;
			string[] ids = AuthorIds(authors);
			for (int i = 0; i < ids.Length; i++)
				if (!string.IsNullOrEmpty(ids[i]) && !_conversationAuthors.Contains(ids[i])) _conversationAuthors.Add(ids[i]);
		}


		private string SingleAuthor(string authors)
		{
			if (string.IsNullOrEmpty(authors) || authors == "*") return null;
			string[] ids = AuthorIds(authors);
			return ids.Length == 1 && !string.IsNullOrEmpty(ids[0]) ? ids[0] : null;
		}

		private void CollectSpeakerRefs(string authors)
		{
			_speakerRefs.Clear();
			if (string.IsNullOrEmpty(authors)) return;
			if (authors == "*")
			{

				_actors.Clear();
				_characters.CollectActors(_actors);
				for (int i = 0; i < _actors.Count; i++)
				{
					if (_actors[i] == null || !_actors[i].Visible) continue;
					DialogueCharacterRef reference = ReferenceFor(_actors[i].Id, BridgeFor(_actors[i].Id));
					if (!reference.IsEmpty) _speakerRefs.Add(reference);
				}
				_actors.Clear();
				return;
			}
			string[] ids = AuthorIds(authors);
			for (int i = 0; i < ids.Length; i++)
			{
				DialogueCharacterRef reference = ReferenceFor(ids[i], BridgeFor(ids[i]));
				if (!reference.IsEmpty) _speakerRefs.Add(reference);
			}
		}


		private void CollectStageRefs(bool bark)
		{
			_stageRefs.Clear();
			if (bark || _characters == null) return;
			_actors.Clear();
			_characters.CollectActors(_actors);
			for (int i = 0; i < _actors.Count; i++)
			{
				if (_actors[i] == null || !_actors[i].Visible) continue;
				DialogueCharacterRef reference = ReferenceFor(_actors[i].Id, BridgeFor(_actors[i].Id));
				if (!reference.IsEmpty) _stageRefs.Add(reference);
			}
			_actors.Clear();
		}


		private bool WhomFor(string author, out DialogueCharacterRef addressee, out FaceCueNaninovelBridge addresseeBridge)
		{
			addressee = default;
			addresseeBridge = null;
			if (!_twoPersonConversations || author == null || _kind == ConversationKind.Bark) return false;

			if (_conversationAuthors.Count == 2)
			{
				string other = string.Equals(_conversationAuthors[0], author, System.StringComparison.Ordinal)
					? _conversationAuthors[1]
					: _conversationAuthors[0];
				addresseeBridge = BridgeFor(other);
				addressee = ReferenceFor(other, addresseeBridge);
				return !addressee.IsEmpty;
			}
			if (_conversationAuthors.Count == 1 && _soleSpeakerTalksToPlayer)
			{
				DialogueCharacterRef player = PlayerReference;
				FaceCueNaninovelBridge speaker = BridgeFor(author);
				if (player.IsEmpty || (speaker != null && player.Is(speaker.Character))) return false;
				addressee = player;
				addresseeBridge = BridgeOf(player.Character);
				return true;
			}
			return false;
		}


		private DialogueCharacterRef ReferenceFor(string actorId, FaceCueNaninovelBridge bridge)
		{
			if (bridge != null && bridge.Character != null)
				return DialogueCharacterRef.Resolve(bridge.Character, bridge.transform, actorId);
			IActor actor = _characters != null && !string.IsNullOrEmpty(actorId) ? _characters.GetActor(actorId) : null;
			GameObject root = actor is MonoBehaviourActor<CharacterMetadata> placed ? placed.GameObject
				: actor is Component component ? component.gameObject : null;
			return root != null ? DialogueCharacterRef.Resolve(root, actorId) : default;
		}

		private static void AddAll(List<FaceCueNaninovelBridge> into, List<FaceCueNaninovelBridge> from)
		{
			for (int i = 0; i < from.Count; i++) AddOne(into, from[i]);
		}

		private static void AddOne(List<FaceCueNaninovelBridge> into, FaceCueNaninovelBridge bridge)
		{
			if (bridge != null && bridge.isActiveAndEnabled && !into.Contains(bridge)) into.Add(bridge);
		}




		private bool ResolveEndpoint(string path, string hostScriptPath, out string scriptPath, out string label)
		{
			scriptPath = null;
			label = null;
			if (_scripts == null || !_scripts.TryResolveEndpoint(path, hostScriptPath, out Endpoint endpoint)) return false;
			scriptPath = endpoint.ScriptPath;
			label = endpoint.Label;
			return true;
		}

		private void FindNextLines(bool bark)
		{
			_nextOwners.Clear();
			_nextNames.Clear();
			if (_lookAhead == 0 || bark) return;
			IReadOnlyList<NaninovelLookAhead.NextLine> found = _walk.Found;
			for (int n = 0; n < found.Count; n++)
			{
				_nextNames.Add(CueNameFor(found[n].VoicePath));
				CollectSpeakers(found[n].Authors, _owners);
				for (int o = 0; o < _owners.Count; o++) _nextOwners.Add(new NextOwner { Line = n, Bridge = _owners[o] });
			}
			_owners.Clear();
		}

		private void AddNextLines(DialogueConversationBuilder builder, FaceCueNaninovelBridge bridge)
		{
			IReadOnlyList<NaninovelLookAhead.NextLine> found = _walk.Found;
			for (int i = 0; i < _nextOwners.Count; i++)
			{
				if (_nextOwners[i].Bridge != bridge) continue;
				int line = _nextOwners[i].Line;
				builder.AddNextLine(new DialogueNextLine
				{
					ClipName = _nextNames[line],
					Certainty = found[line].Certainty,
					When = found[line].When,
				});
			}
		}



		private string CueNameFor(string voicePath)
		{
			if (string.IsNullOrEmpty(voicePath)) return null;
			if (_voiceLoader != null)
			{
				Resource<AudioClip> loaded = _voiceLoader.GetLoaded(voicePath);
				if (loaded != null && loaded.Object != null && _cueNames.TryGetValue(loaded.Object, out string kept)) return kept;
			}
			FaceCueNaninovelVoiceNames table = FaceCueNaninovelVoiceNames.Current;
			if (table == null) return null;

			TryGetToolVoiceLanguage(out string locale);
			if (!string.Equals(locale, _unloadedNamesLocale, System.StringComparison.Ordinal))
			{
				_unloadedNames.Clear();
				_unloadedNamesLocale = locale;
			}
			if (_unloadedNames.TryGetValue(voicePath, out string name)) return name;

			name = null;
			if (!string.IsNullOrEmpty(locale) && _l10n != null && !_l10n.IsSourceLocale(locale) && !string.IsNullOrEmpty(_localizationPrefix))
				table.TryGetName(_localizationPrefix + "/" + locale + "/" + _voicePrefix + "/" + voicePath, out name);
			if (name == null) table.TryGetName(_voicePrefix + "/" + voicePath, out name);
			if (name == null) name = voicePath.Replace('/', '.');
			_unloadedNames[voicePath] = name;
			return name;
		}



		private void OnHandlerAdded(string handlerId)
		{
			if (_choices != null) Subscribe(_choices.GetActor(handlerId));
		}

		private void OnHandlerRemoved(string handlerId)
		{
			for (int i = _handlers.Count - 1; i >= 0; i--)
				if (_handlers[i] == null || string.Equals(_handlers[i].Id, handlerId, System.StringComparison.Ordinal))
					Unsubscribe(i);
			RefreshMenu();
		}

		private void Subscribe(IChoiceHandlerActor handler)
		{
			if (handler == null || _handlers.Contains(handler)) return;
			_handlers.Add(handler);
			handler.OnChoiceAdded += _onChoiceChanged;
			handler.OnChoiceRemoved += _onChoiceChanged;
			handler.OnChoiceHandled += _onChoiceChanged;
			handler.OnVisibilityChanged += _onHandlerVisibility;
		}

		private void Unsubscribe(int index)
		{
			IChoiceHandlerActor handler = _handlers[index];
			_handlers.RemoveAt(index);
			if (handler == null) return;
			handler.OnChoiceAdded -= _onChoiceChanged;
			handler.OnChoiceRemoved -= _onChoiceChanged;
			handler.OnChoiceHandled -= _onChoiceChanged;
			handler.OnVisibilityChanged -= _onHandlerVisibility;
		}

		private void OnChoiceChanged(Choice choice) => RefreshMenu();

		private void OnHandlerVisibility(bool visible) => RefreshMenu();

		private void RefreshMenu()
		{
			if (Active != this) return;
			bool open = MenuShowing();
			if (open == _menuOpen) return;
			_menuOpen = open;
			ApplyMenu();
		}


		private bool MenuShowing()
		{
			for (int i = 0; i < _handlers.Count; i++)
				if (_handlers[i] != null && _handlers[i].Visible && ChoiceCount(_handlers[i]) > 0) return true;
			return false;
		}


		private bool ChoicesWaiting()
		{
			for (int i = 0; i < _handlers.Count; i++)
				if (_handlers[i] != null && ChoiceCount(_handlers[i]) > 0) return true;
			return false;
		}

		private int ChoiceCount(IChoiceHandlerActor handler)
		{
			_foundChoices.Clear();
			handler.CollectChoices(_foundChoices);
			int count = _foundChoices.Count;
			_foundChoices.Clear();
			return count;
		}


		private DialogueResponseMenu MenuNow() =>
			_menuOpen
				? new DialogueResponseMenu { State = DialogueMenuState.Open, Following = _lastSpeaker, Chooser = PlayerReference }
				: new DialogueResponseMenu { State = DialogueMenuState.Closed };


		private void ApplyMenu()
		{
			if (_kind == ConversationKind.None || _kind == ConversationKind.Bark) return;
			DialogueResponseMenu menu = MenuNow();
			for (int i = 0; i < _inLine.Count; i++)
			{
				FaceCueNaninovelBridge bridge = _inLine[i];
				if (bridge == null || !bridge.IsActive) continue;
				bridge.LineBuilder.Menu = menu;
				bridge.RebuildLine();
			}
			if (!_menuOpen) return;
			FaceCueNaninovelBridge chooser = BridgeOf(menu.Chooser.Character);
			if (chooser == null || _inLine.Contains(chooser)) return;
			DialogueConversationBuilder builder = chooser.BeginLine(_conversationId, DialogueLineKind.Conversation);
			builder.Participating = DialogueYesNo.Yes;
			builder.Speaking = DialogueYesNo.No;
			AddParticipants(builder);
			builder.AddLineSpeaker(_lastSpeaker);
			builder.Menu = menu;
			chooser.EndLine();
			_inLine.Add(chooser);
		}




		private void AddParticipants(DialogueConversationBuilder builder)
		{
			for (int p = 0; p < _stageRefs.Count; p++)
				if (!_participantChanges.IsRemoved(_stageRefs[p])) builder.AddParticipant(_stageRefs[p]);
			_participantChanges.AddTo(builder);
		}

		private void DropRemoved(List<FaceCueNaninovelBridge> bridges)
		{
			if (_participantChanges.RemovedCount == 0) return;
			for (int i = bridges.Count - 1; i >= 0; i--)
				if (bridges[i] != null && _participantChanges.IsRemoved(BridgeReference(bridges[i]))) bridges.RemoveAt(i);
		}

		private void AddAddedBridges(List<FaceCueNaninovelBridge> into)
		{
			for (int i = 0; i < _participantChanges.AddedCount; i++)
				AddOne(into, _participantChanges.GetAddedBridge(i) as FaceCueNaninovelBridge);
		}

		private void AddToConversation(Transform participant)
		{
			if (participant == null) return;
			if (_kind == ConversationKind.None)
			{
				WarnNoConversationForParticipant(participant, true, "Naninovel");
				return;
			}
			if (_kind == ConversationKind.Bark) return;
			DialogueCharacterRef reference = ParticipantReference(participant, out FaceCueNaninovelBridge bridge);
			if (reference.IsEmpty || !_participantChanges.Add(reference, bridge)) return;


			DialogueConversationBuilder peer = null;
			for (int i = 0; i < _inLine.Count; i++)
			{
				FaceCueNaninovelBridge held = _inLine[i];
				if (held == null || held == bridge || !held.IsActive) continue;
				held.LineBuilder.AddParticipant(reference);
				held.RebuildLine();
				peer ??= held.LineBuilder;
			}
			if (peer == null || bridge == null || _inLine.Contains(bridge)) return;
			bridge.BeginLine(_conversationId, DialogueLineKind.Conversation).BeginListener(peer);
			bridge.EndLine();
			_inLine.Add(bridge);
		}

		private void RemoveFromConversation(Transform participant)
		{
			if (participant == null) return;
			if (_kind == ConversationKind.None)
			{
				WarnNoConversationForParticipant(participant, false, "Naninovel");
				return;
			}
			if (_kind == ConversationKind.Bark) return;
			DialogueCharacterRef reference = ParticipantReference(participant, out FaceCueNaninovelBridge bridge);
			if (reference.IsEmpty || !_participantChanges.Remove(reference)) return;

			for (int i = 0; i < _inLine.Count; i++)
				if (_inLine[i] != null && _inLine[i].IsActive && _inLine[i].LineBuilder.NamesInLine(reference)) return;
			if (bridge != null && _inLine.Remove(bridge)) bridge.ClearFacts();
			for (int i = 0; i < _inLine.Count; i++)
			{
				FaceCueNaninovelBridge held = _inLine[i];
				if (held == null || !held.IsActive || !held.LineBuilder.RemoveParticipant(reference)) continue;
				held.RebuildLine();
			}
		}


		private static DialogueCharacterRef ParticipantReference(Transform participant, out FaceCueNaninovelBridge bridge)
		{
			bridge = participant.GetComponentInParent<FaceCueNaninovelBridge>();
			if (bridge == null) bridge = participant.GetComponentInChildren<FaceCueNaninovelBridge>();
			return bridge != null ? BridgeReference(bridge) : DialogueCharacterRef.Resolve(participant.gameObject);
		}

		private static DialogueCharacterRef BridgeReference(FaceCueNaninovelBridge bridge) =>
			bridge.Character != null
				? DialogueCharacterRef.Resolve(bridge.Character, bridge.transform)
				: DialogueCharacterRef.Resolve(bridge.gameObject);





		private void OnLineVoiceStopped(AudioSource source)
		{
			if (!_silentOnceVoiceEnds && _kind != ConversationKind.Bark) return;
			StopWaitingOnSource();
			if (source != null && source.clip != null && (source.isPlaying || source.timeSamples > 0))
			{
				_voiceEndSource = source;
				_voiceEndClip = source.clip;
				return;
			}
			LineVoiceEnded();
		}


		private void WaitForVoiceEnd()
		{
			AudioSource source = _voiceEndSource;
			if (source == null && _voiceEndClip == null) return;
			if (source != null && ReferenceEquals(source.clip, _voiceEndClip) && (source.isPlaying || source.timeSamples > 0)) return;
			StopWaitingOnSource();
			LineVoiceEnded();
		}

		private void StopWaitingOnSource()
		{
			_voiceEndSource = null;
			_voiceEndClip = null;
		}



		private void WatchLineVoices()
		{
			if (_voiceWatch == null) return;
			for (int i = 0; i < _lineAuthors.Count; i++) WatchVoiceOf(_lineAuthors[i]);
			for (int i = 0; i < _voiceOwners.Count; i++) WatchVoiceOf(_voiceOwners[i]);
			if (_voiceWatch.Heard) MarkAuthorsVoiced();
		}

		private void WatchVoiceOf(FaceCueNaninovelBridge bridge)
		{
			FaceCueCharacter character = bridge != null ? bridge.Character : null;
			_voiceWatch.Watch(character != null ? character.Speaker : null);
		}


		private void OnLineVoiceHeard(DialogueVoiceWatch watch) => MarkAuthorsVoiced();

		private void MarkAuthorsVoiced()
		{
			for (int i = 0; i < _lineAuthors.Count; i++)
			{
				FaceCueNaninovelBridge bridge = _lineAuthors[i];
				if (bridge == null || !bridge.IsActive || bridge.LineBuilder.Voicing == DialogueVoicing.Voiced) continue;
				bridge.LineBuilder.Voicing = DialogueVoicing.Voiced;
				bridge.RebuildLine();
			}
		}

		private void OnWatchedVoiceEnded(DialogueVoiceWatch watch)
		{
			if (_silentOnceVoiceEnds || _kind == ConversationKind.Bark) LineVoiceEnded();
		}

		private void CancelVoiceEndWait()
		{
			StopWaitingOnSource();
			_voiceWatch?.Clear();
			_lineVoiceOver = false;
		}


		private void LineVoiceEnded()
		{
			if (_lineVoiceOver) return;
			_lineVoiceOver = true;
			if (_kind == ConversationKind.Bark)
			{
				EndConversation();
				return;
			}
			if (!_silentOnceVoiceEnds) return;
			for (int i = 0; i < _inLine.Count; i++)
			{
				FaceCueNaninovelBridge bridge = _inLine[i];
				if (bridge == null || !bridge.IsActive || bridge.LineBuilder.Voicing != DialogueVoicing.Voiced) continue;
				bridge.LineBuilder.Voicing = DialogueVoicing.Silent;
				bridge.RebuildLine();
			}
		}




		private void OnDialogueEntered()
		{
			if (Active != this) return;
			EndConversation();
			Open(ConversationKind.Dialogue, default);
			_nameAtNextPlay = true;
		}

		private void OnScriptPlayed(IScriptTrack track)
		{
			if (Active != this || track == null || !ReferenceEquals(track, _player.MainTrack)) return;
			_endAtNextFrame = false;
			if (!_nameAtNextPlay) return;
			_nameAtNextPlay = false;
			if (_kind == ConversationKind.Dialogue && _conversationId.IsUnspecified)
				_conversationId = DialogueIdFor(track.PlayedScript, track.PlayedIndex);
		}

		private void OnDialogueLeft()
		{
			if (Active != this) return;
			_nameAtNextPlay = false;
			if (_kind != ConversationKind.Dialogue) return;
			EndConversation();
			EndCommandLines();
		}



		private void OnScriptStoppedFacts(IScriptTrack track)
		{
			if (Active != this || track == null || !ReferenceEquals(track, _player.MainTrack)) return;
			if (_state != null && _state.RollbackInProgress) return;
			if (_kind == ConversationKind.Bark || (_kind == ConversationKind.Script && !ChoicesWaiting())) _endAtNextFrame = true;
		}

		private void OnRollbackStarted() => _endAtNextFrame = false;


		private void EndIfStillStopped()
		{
			if (!_endAtNextFrame) return;
			_endAtNextFrame = false;
			if (Active != this || _player == null || _player.MainTrack.Playing) return;
			if (_state != null && _state.RollbackInProgress) return;
			EndConversation();
			EndCommandLines();
		}

		private void OnStateReset()
		{
			if (Active != this) return;
			EndConversation();
			EndCommandLines();
		}

		private void OnGameLoadStarted(GameSaveLoadArgs args)
		{
			if (Active != this) return;
			EndConversation();
			EndCommandLines();
		}


		private void OnSkipChanged(bool skipping)
		{
			if (Active != this) return;
			_skipping = skipping;
			if (skipping || !_heldLine) return;
			_heldLine = false;
			Script script = _heldScript;
			_heldScript = null;
			BuildLine(_heldAuthors, script, _heldIndex);
		}
	}
}
#endif
