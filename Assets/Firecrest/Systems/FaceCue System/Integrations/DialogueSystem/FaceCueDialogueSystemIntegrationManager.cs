// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if FACECUE_DIALOGUE_SYSTEM
using System.Collections.Generic;
using System.Globalization;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using CharacterInfo = PixelCrushers.DialogueSystem.CharacterInfo;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	/// <summary>
	/// Who stands for the player in a conversation, when the player's character has no Dialogue System Bridge.
	/// </summary>
	public enum FaceCueDialogueSystemPlayerReference
	{
		/// <summary>The object carrying the player's Dialogue Actor, otherwise the Player Stand-In.</summary>
		[InspectorName("Prefer Dialogue Actor")]
		PreferDialogueActor,

		/// <summary>Always the Player Stand-In.</summary>
		[InspectorName("Prefer Stand-In")]
		PreferStandIn,
	}

	/// <summary>
	/// Follows every Dialogue System conversation and tells each character's <see cref="FaceCueDialogueSystemBridge"/>
	/// its part in it: who speaks to whom, whose answer is awaited, the response menu, and the lines that may come next.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Add it to the Dialogue Manager, the object carrying the Dialogue System Controller, once per game. Each character
	/// taking part needs a bridge. Characters without one are still named in the others' facts, by their objects.
	/// </para>
	/// <para>
	/// A conversation's participants are every actor who speaks or is spoken to in it and in the conversations it links
	/// to, found when it starts, plus anyone who speaks or is spoken to later. Every character in the conversation is told
	/// them, in its facts' <see cref="DialogueConversation.Participants"/>. Add or remove one yourself with
	/// <see cref="AddParticipant(ActiveConversationRecord, FaceCueCharacter)"/> and
	/// <see cref="RemoveParticipant(ActiveConversationRecord, FaceCueCharacter)"/>.
	/// </para>
	/// <para>
	/// While Voice Language Follows picks the Dialogue System, it also sets <see cref="FaceCueProjectSettings.VoiceLanguage"/>
	/// from the Dialogue System's language, and <see cref="FaceCueLineNames.LanguageEnding"/> to the Dialogue System's own
	/// name for it, so the cues FaceCue loads ahead are the ones for the files a localised line plays.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueDialogueSystemBridge"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Dialogue System Integration Manager")]
	[DisallowMultipleComponent]
	[FaceCueVoiceLanguageTool(ToolName, 10)]
	public partial class FaceCueDialogueSystemIntegrationManager : FaceCueDialogueToolManager
	{

		internal const string ToolName = "Dialogue System";


		private const int MinLookAhead = 0;
		private const int DefaultLookAhead = 1;
		private const int MaxLookAhead = 4;


		private const int MaxLinkedConversations = 64;

		[Tooltip("Who stands for the player in a conversation when the player's character has no Dialogue System Bridge.\n\n" +
		         "Prefer Dialogue Actor: the player's Dialogue Actor, otherwise the Player Stand-In.\n" +
		         "Prefer Stand-In: always the Player Stand-In. Better in first person, where the player is the camera.")]
		[SerializeField] private FaceCueDialogueSystemPlayerReference _playerReference =
			FaceCueDialogueSystemPlayerReference.PreferDialogueActor;

		[Tooltip("How far ahead in the conversation the characters are told which lines may come.\n\n" +
		         "Lower: only the lines that can come straight after this one.\n" +
		         "Higher: lines further along each branch too, which may never play.\n" +
		         "Off: no line is named ahead.")]
		[Range(MinLookAhead, MaxLookAhead)]
		[SerializeField] private int _lookAhead = DefaultLookAhead;

		private DialogueSystemController _controller;
		private bool _subscribed;
		private System.Action<string> _voiceLanguageChanged;
		private System.Action _loadStarted;
		private int _barkCount;
		private bool _made;


		private static bool _saidMade;

		private readonly List<FaceCueDialogueSystemBridge> _bridges = new List<FaceCueDialogueSystemBridge>();
		private readonly Dictionary<Transform, FaceCueDialogueSystemBridge> _bridgeByObject =
			new Dictionary<Transform, FaceCueDialogueSystemBridge>();
		private readonly List<Track> _tracks = new List<Track>();
		private readonly List<Track> _spareTracks = new List<Track>();
		private readonly Dictionary<DialogueEntry, string> _entrytags = new Dictionary<DialogueEntry, string>();

		private readonly List<NextLine> _nextLines = new List<NextLine>();
		private readonly List<DialogueEntry> _frontier = new List<DialogueEntry>();
		private readonly List<DialogueEntry> _nextFrontier = new List<DialogueEntry>();
		private readonly HashSet<DialogueEntry> _seenEntries = new HashSet<DialogueEntry>();
		private readonly List<int> _conversationQueue = new List<int>();
		private readonly HashSet<int> _seenConversations = new HashSet<int>();
		private readonly HashSet<int> _actorIds = new HashSet<int>();

		private readonly List<AudioCheck> _audioChecks = new List<AudioCheck>();
		private readonly HashSet<(Object, Object)> _warnedPairs = new HashSet<(Object, Object)>();
		private readonly HashSet<string> _warnedActors = new HashSet<string>();


		private sealed class Track
		{
			internal ActiveConversationRecord Record;
			internal DialogueConversationId Id;

			internal DialogueConversationId BaseId;
			internal int Number;
			internal bool IsBark;
			internal Transform BarkSpeaker;
			internal DialogueCharacterRef LastSpeaker;
			internal float LineStartedAt;
			internal CharacterInfo LineSpeaker;
			internal CharacterInfo LineListener;
			internal readonly List<Transform> Participants = new List<Transform>();

			internal readonly List<DialogueCharacterRef> ParticipantRefs = new List<DialogueCharacterRef>();
			internal readonly List<FaceCueDialogueSystemBridge> Bridges = new List<FaceCueDialogueSystemBridge>();

			internal readonly DialogueParticipantChanges Changes = new DialogueParticipantChanges();

			internal DialogueVoiceWatch Voice;
			internal FaceCueDialogueSystemBridge VoiceBridge;
		}

		private struct NextLine
		{
			internal FaceCueDialogueSystemBridge Owner;
			internal DialogueNextLine Line;
		}

		private struct AudioCheck
		{
			internal FaceCueDialogueSystemBridge Bridge;
			internal Transform Speaker;
			internal string Entrytag;
			internal int Frame;
		}

		/// <summary>
		/// Who stands for the player in a conversation when the player's character has no Dialogue System Bridge.
		/// </summary>
		public FaceCueDialogueSystemPlayerReference PlayerReferenceMode
		{
			get => _playerReference;
			set => _playerReference = value;
		}

		/// <summary>
		/// How many lines ahead the characters are told which lines may come, from 0 (off) to 4.
		/// </summary>
		/// <remarks>
		/// 1 names the lines that can come straight after the current one, as the Dialogue System has evaluated them. Each
		/// step past 1 follows the conversation's links one line further without evaluating their conditions, so those
		/// lines may never play. Lines past the first are for a game's own use: FaceCue preloads only the lines that are
		/// certain or one of several. 0 names none. A value outside the range is clamped.
		/// </remarks>
		public int LookAhead
		{
			get => _lookAhead;
			set => _lookAhead = Mathf.Clamp(value, MinLookAhead, MaxLookAhead);
		}

		/// <summary>How many conversations and barks the manager is following right now.</summary>
		public int ActiveConversationCount => _tracks.Count;

		/// <summary>Whether a bridge added this manager because the Dialogue Manager had none.</summary>
		/// <remarks>
		/// A <see cref="FaceCueDialogueSystemBridge"/> that starts while the scene's Dialogue Manager has no Integration
		/// Manager adds one to it, with the default settings, so its character still follows its conversations. To choose
		/// the settings, add the Integration Manager to the Dialogue Manager yourself.
		/// </remarks>
		public bool IsMadeAtRuntime => _made;

		/// <inheritdoc/>
		protected override string ConversationPrefix => "dialoguesystem";

		/// <summary>
		/// The conversation or bark at <paramref name="index"/> among the ones being followed, and who takes part in it.
		/// </summary>
		/// <param name="index">From 0 to <see cref="ActiveConversationCount"/> minus 1.</param>
		/// <param name="participants">A list to fill with its participants, or null. It is cleared first.</param>
		/// <returns>The conversation's value, as the characters' facts carry it.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is out of range.</exception>
		/// <remarks>For readouts. It searches each participant for its character, so call it rather less than once a frame.</remarks>
		public DialogueConversationId GetActiveConversation(int index, List<DialogueCharacterRef> participants = null)
		{
			Track track = _tracks[index];
			if (participants != null)
			{
				participants.Clear();
				for (int i = 0; i < track.Participants.Count; i++)
					if (track.Participants[i] != null) participants.Add(DialogueCharacterRef.Resolve(track.Participants[i].gameObject));
			}
			return track.Id;
		}

		/// <summary>
		/// Adds a character to a running conversation's participants.
		/// </summary>
		/// <param name="conversation">The conversation, as the Dialogue System holds it, such as
		/// <c>DialogueManager.instance.activeConversation</c>.</param>
		/// <param name="character">The character to add.</param>
		/// <remarks>
		/// For someone who takes part without a line in the dialogue, such as a character listening in silence. From now until
		/// the conversation ends, every character in it is told the added one takes part, and the added character is told
		/// about the conversation too. Nothing happens for a conversation that is not running, which the editor's Console
		/// reports once, or for a null character.
		/// </remarks>
		public void AddParticipant(ActiveConversationRecord conversation, FaceCueCharacter character)
		{
			if (character != null) AddParticipant(conversation, character.transform);
		}

		/// <summary>
		/// Adds an object to a running conversation's participants, for a character with no FaceCue Brain.
		/// </summary>
		/// <param name="conversation">The conversation, as the Dialogue System holds it.</param>
		/// <param name="participant">The object that stands for the participant.</param>
		/// <remarks>A FaceCue character on the object, above it or below it is added as that character.</remarks>
		public void AddParticipant(ActiveConversationRecord conversation, Transform participant)
		{
			if (participant == null) return;
			if (conversation == null || !conversation.isConversationActive)
			{
				WarnNoConversationForParticipant(participant, true, "Dialogue System");
				return;
			}
			Track track = TrackFor(conversation) ?? StartTrack(conversation);
			FaceCueDialogueSystemBridge bridge = BridgeFor(participant);
			DialogueCharacterRef reference = ReferenceFor(participant, null, bridge);
			track.Changes.Add(reference, bridge);
			Raise(track, participant, bridge, reference);
			JoinLine(track, bridge, reference);
		}

		/// <summary>
		/// Removes a character from a running conversation's participants.
		/// </summary>
		/// <param name="conversation">The conversation, as the Dialogue System holds it.</param>
		/// <param name="character">The character to remove.</param>
		/// <remarks>
		/// The character stops being told about the conversation at once, even one the dialogue has lines for, and the
		/// others stop counting it among the participants. It joins again if it later speaks, is spoken to or is asked to
		/// choose.
		/// </remarks>
		public void RemoveParticipant(ActiveConversationRecord conversation, FaceCueCharacter character)
		{
			if (character != null) RemoveParticipant(conversation, character.transform);
		}

		/// <summary>
		/// Removes an object from a running conversation's participants.
		/// </summary>
		/// <param name="conversation">The conversation, as the Dialogue System holds it.</param>
		/// <param name="participant">The object to remove.</param>
		public void RemoveParticipant(ActiveConversationRecord conversation, Transform participant)
		{
			if (participant == null) return;
			Track track = conversation != null ? TrackFor(conversation) : null;
			if (track == null)
			{
				WarnNoConversationForParticipant(participant, false, "Dialogue System");
				return;
			}
			int index = track.Participants.IndexOf(participant);
			FaceCueDialogueSystemBridge bridge = BridgeFor(participant);
			DialogueCharacterRef reference = index >= 0 ? track.ParticipantRefs[index] : ReferenceFor(participant, null, bridge);
			if (reference.IsEmpty) return;
			track.Changes.Remove(reference);

			for (int i = 0; i < track.Bridges.Count; i++)
			{
				DialogueConversationBuilder told = track.Bridges[i] != null ? track.Bridges[i].BuilderFor(track) : null;
				if (told != null && told.NamesInLine(reference)) return;
			}
			if (index >= 0)
			{
				track.Participants.RemoveAt(index);
				track.ParticipantRefs.RemoveAt(index);
			}
			if (bridge != null && track.Bridges.Remove(bridge)) bridge.Leave(track);
			LeaveLine(track, reference);
		}


		private static void JoinLine(Track track, FaceCueDialogueSystemBridge joining, in DialogueCharacterRef reference)
		{
			DialogueConversationBuilder peer = null;
			for (int i = 0; i < track.Bridges.Count; i++)
			{
				FaceCueDialogueSystemBridge bridge = track.Bridges[i];
				DialogueConversationBuilder line = bridge != joining ? bridge.BuilderFor(track) : null;
				if (line == null) continue;
				line.AddParticipant(reference);
				bridge.Rebuild(track);
				peer ??= line;
			}
			if (peer == null || joining == null || joining.IsIn(track)) return;
			joining.BeginLine(track).BeginListener(peer);
			joining.EndLine(track, false);
		}

		private static void LeaveLine(Track track, in DialogueCharacterRef reference)
		{
			if (reference.IsEmpty) return;
			for (int i = 0; i < track.Bridges.Count; i++)
			{
				FaceCueDialogueSystemBridge bridge = track.Bridges[i];
				DialogueConversationBuilder line = bridge.BuilderFor(track);
				if (line != null && line.RemoveParticipant(reference)) bridge.Rebuild(track);
			}
		}

		private void Awake()
		{
			_controller = GetComponent<DialogueSystemController>();
		}

		private void OnEnable()
		{
			if (_controller == null) _controller = GetComponent<DialogueSystemController>();
			if (_controller != null && !_subscribed)
			{
				_controller.conversationLinePrepared += OnConversationLinePrepared;
				_controller.conversationResponseMenuPrepared += OnResponseMenuPrepared;
				_controller.conversationEnded += OnConversationEnded;
				_controller.stoppingAllConversations += OnStoppingAllConversations;
				_subscribed = true;
			}
			FindBridges();
			ApplyLanguageTakeover();
			_voiceLanguageChanged ??= OnVoiceLanguageChanged;
			PixelCrushers.UILocalizationManager.languageChanged += _voiceLanguageChanged;
			_loadStarted ??= OnLoadStarted;
			PixelCrushers.SaveSystem.loadStarted += _loadStarted;
			StartFollowingVoiceLanguage();
		}

		/// <inheritdoc/>
		protected override bool TryGetToolVoiceLanguage(out string language)
		{
			language = PixelCrushers.DialogueSystem.Localization.language ?? "";
			return true;
		}

		/// <inheritdoc/>
		protected override bool GetToolTranslations(List<string> translations)
		{
			DialogueDatabase database = _controller != null ? _controller.initialDatabase : null;
			if (database == null) return false;
			AddLocalizations(database, translations);
			return true;
		}



		private static void AddLocalizations(DialogueDatabase database, List<string> codes)
		{
			var seen = new HashSet<string>(codes, System.StringComparer.Ordinal);
			foreach (Conversation conversation in database.conversations)
			{
				foreach (DialogueEntry entry in conversation.dialogueEntries)
				{
					if (entry.id == 0 || entry.isGroup || entry.fields == null) continue;
					foreach (Field field in entry.fields)
					{
						if (field.type != FieldType.Localization || string.IsNullOrEmpty(field.title)) continue;
						if (field.title.Contains(" ") || string.IsNullOrEmpty(field.value)) continue;
						if (seen.Add(field.title)) codes.Add(field.title);
					}
				}
			}
		}


		private void OnVoiceLanguageChanged(string language) => ApplyVoiceLanguage(language);

		private void OnDisable()
		{
			PixelCrushers.UILocalizationManager.languageChanged -= _voiceLanguageChanged;
			if (_loadStarted != null) PixelCrushers.SaveSystem.loadStarted -= _loadStarted;
			StopFollowingVoiceLanguage();
			if (_controller != null && _subscribed)
			{
				_controller.conversationLinePrepared -= OnConversationLinePrepared;
				_controller.conversationResponseMenuPrepared -= OnResponseMenuPrepared;
				_controller.conversationEnded -= OnConversationEnded;
				_controller.stoppingAllConversations -= OnStoppingAllConversations;
			}
			_subscribed = false;
			ApplyLanguageTakeover();
			for (int i = _tracks.Count - 1; i >= 0; i--) EndTrack(i);
			ReleaseSharedVoices();
			_audioChecks.Clear();
			EndAllEffects();
			_barkLines.Clear();
		}

		private void Update()
		{
			for (int i = _tracks.Count - 1; i >= 0; i--)
			{
				Track track = _tracks[i];
				if (!track.IsBark && (track.Record == null || !track.Record.isConversationActive)) EndTrack(i);
			}
			if (_audioChecks.Count > 0) RunAudioChecks();
			if (_barkLines.Count > 0) DropBarkLinesOfDestroyedSpeakers();
			UpdateKeptEffects();
		}

		internal void Register(FaceCueDialogueSystemBridge bridge)
		{
			if (bridge == null || _bridges.Contains(bridge)) return;
			_bridges.Add(bridge);
			_bridgeByObject.Clear();
		}

		internal void Unregister(FaceCueDialogueSystemBridge bridge)
		{
			if (!_bridges.Remove(bridge)) return;
			_bridgeByObject.Clear();
			for (int i = 0; i < _tracks.Count; i++) _tracks[i].Bridges.Remove(bridge);
		}

		private void FindBridges()
		{

#if UNITY_6000_6_OR_NEWER
			var found = FindObjectsByType<FaceCueDialogueSystemBridge>();
#elif UNITY_2023_1_OR_NEWER
			var found = FindObjectsByType<FaceCueDialogueSystemBridge>(FindObjectsSortMode.None);
#else
			var found = FindObjectsOfType<FaceCueDialogueSystemBridge>();
#endif
			for (int i = 0; i < found.Length; i++) Register(found[i]);
		}



		internal static FaceCueDialogueSystemIntegrationManager AddDefault(DialogueSystemController controller,
			bool forCommand = false)
		{
			if (controller == null) return null;
			var manager = controller.gameObject.AddComponent<FaceCueDialogueSystemIntegrationManager>();
			if (manager == null) return null;
			manager._made = true;
			if (_saidMade) return manager;
			_saidMade = true;
			DialogueSystemConsole.Warning("Dialogue System Integration Manager Added With the Default Settings.",
				(forCommand ? "A FaceCue sequencer command ran" : "A FaceCue Dialogue System Bridge started") +
				" with no FaceCue Dialogue System Integration Manager on the " +
				"Dialogue Manager " + DialogueSystemConsole.Value(controller.name) + ", so one was added to it, with the " +
				"default settings. To choose its settings, add one to the Dialogue Manager in your scene.", manager);
			return manager;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics() => _saidMade = false;

		/// <summary>
		/// Ends every emotion, thought and look FaceCue's sequencer commands started, held ones included.
		/// </summary>
		/// <remarks>
		/// The manager calls it itself when Pixel Crushers' Save System starts loading a saved game. Call it yourself before
		/// your own save system loads one, so nothing a command held from before the load stays on a face.
		/// </remarks>
		/// <seealso cref="FaceCueDialogueToolManager.ClearEffects(FaceCueBrain, DialogueEffectKind)"/>
		public void ClearEffects() => EndAllEffects();


		private void OnLoadStarted()
		{
			if (isActiveAndEnabled) EndAllEffects();
		}



		private void OnConversationLinePrepared(Subtitle subtitle)
		{
			ActiveConversationRecord record = subtitle != null ? subtitle.activeConversationRecord : null;
			if (record == null) return;
			RefreshVoiceLanguage();
			Track track = TrackFor(record) ?? StartTrack(record);

			EndLineEffects(track);
			track.LineStartedAt = DialogueTime.time;
			track.LineSpeaker = subtitle.speakerInfo;
			track.LineListener = subtitle.listenerInfo;

			Transform speaker = subtitle.speakerInfo != null ? subtitle.speakerInfo.transform : null;
			Transform listener = subtitle.listenerInfo != null ? subtitle.listenerInfo.transform : null;
			FaceCueDialogueSystemBridge speakerBridge = BridgeFor(speaker);
			FaceCueDialogueSystemBridge listenerBridge = BridgeFor(listener);
			DialogueCharacterRef speakerRef = ReferenceFor(speaker, subtitle.speakerInfo, speakerBridge);
			DialogueCharacterRef listenerRef = ReferenceFor(listener, subtitle.listenerInfo, listenerBridge);
			Raise(track, speaker, speakerBridge, speakerRef);
			Raise(track, listener, listenerBridge, listenerRef);

			track.Changes.Rejoin(speakerRef);
			track.Changes.Rejoin(listenerRef);

			ConversationState state = record.conversationController != null ? record.conversationController.currentState : null;
			bool menuNext = state != null && !state.HasNPCResponse && state.HasPCResponses && !state.HasPCAutoResponse;
			bool replyNext = IsReplyByListener(state, subtitle.dialogueEntry);

			FaceCueDialogueSystemBridge chooserBridge = null;
			DialogueCharacterRef chooserRef = default;
			if (menuNext)
			{
				chooserRef = ChooserFor(record, FirstEnabledDestination(state.pcResponses)?.ActorID ?? -1, out chooserBridge);
				if (chooserBridge != null) Raise(track, chooserBridge.transform, chooserBridge, chooserRef);
				track.Changes.Rejoin(chooserRef);
			}
			DropRemoved(track);

			CollectNextLines(record, state);

			var closed = new DialogueResponseMenu { State = DialogueMenuState.Closed };
			for (int i = 0; i < track.Bridges.Count; i++)
			{
				FaceCueDialogueSystemBridge bridge = track.Bridges[i];
				bool speaks = bridge == speakerBridge;
				bool addressed = bridge == listenerBridge;

				DialogueConversationBuilder builder = bridge.BeginLine(track);
				builder.Begin(track.Id, DialogueLineKind.Conversation);
				builder.Participating = DialogueYesNo.Yes;

				builder.Speaking = speaks ? DialogueYesNo.Yes : DialogueYesNo.No;
				builder.Addressed = addressed ? DialogueYesNo.Yes : DialogueYesNo.No;
				AddParticipants(builder, track);
				builder.AddLineSpeaker(speakerRef);
				if (speaks)
				{
					builder.AddAddressee(listenerRef);
					if (menuNext) builder.AddAwaitingFrom(chooserRef);
					if (replyNext) builder.AddAwaitingFrom(listenerRef);

					builder.Voicing = DialogueVoicing.Unspecified;
				}
				if ((menuNext && bridge == chooserBridge) || (replyNext && addressed))
				{
					builder.ExpectedToAnswer = DialogueYesNo.Yes;
					builder.AddAwaitedBy(speakerRef);
				}
				for (int n = 0; n < _nextLines.Count; n++)
					if (_nextLines[n].Owner == bridge) builder.AddNextLine(_nextLines[n].Line);
				builder.Menu = closed;
				bridge.EndLine(track, speaks || addressed);
			}
			track.LastSpeaker = speakerRef;
			WatchLineVoice(track, speakerBridge);
			OpenPendingVoice(track, speakerBridge, speaker, subtitle.entrytag);

			if (speakerBridge != null)
			{
				CheckIdentity(record, subtitle.speakerInfo, speaker, speakerBridge);
				_audioChecks.Add(new AudioCheck
				{
					Bridge = speakerBridge, Speaker = speaker, Entrytag = subtitle.entrytag, Frame = Time.frameCount,
				});
			}
		}


		private static bool IsReplyByListener(ConversationState state, DialogueEntry entry)
		{
			if (state == null || entry == null || !state.HasNPCResponse) return false;
			Response next = state.FirstNPCResponse;
			if (next == null || next.destinationEntry == null) return false;
			return entry.ConversantID != entry.ActorID && next.destinationEntry.ActorID == entry.ConversantID;
		}

		private static DialogueEntry FirstEnabledDestination(Response[] responses)
		{
			if (responses == null) return null;
			for (int i = 0; i < responses.Length; i++)
				if (responses[i] != null && responses[i].enabled && responses[i].destinationEntry != null)
					return responses[i].destinationEntry;
			return null;
		}




		private void OnResponseMenuPrepared(Response[] responses)
		{
			Track track = TrackForMenu(responses);
			if (track == null) return;

			ConversationView view = track.Record.conversationView;
			float timeout = view != null && view.displaySettings != null ? view.displaySettings.GetResponseTimeout() : 0f;
			DialogueCharacterRef chooser = ChooserFor(track.Record, FirstEnabledDestination(responses)?.ActorID ?? -1, out _);
			var menu = new DialogueResponseMenu
			{
				State = DialogueMenuState.Open,
				Following = track.LastSpeaker,
				Chooser = chooser,
				TimeoutSeconds = timeout > 0f ? timeout : (float?)null,
				TimeoutClock = ClockNow(),
			};
			for (int i = 0; i < track.Bridges.Count; i++) track.Bridges[i].Rebuild(track, menu);
		}

		private Track TrackForMenu(Response[] responses)
		{
			for (int i = 0; i < _tracks.Count; i++)
			{
				Track track = _tracks[i];
				ConversationState state = track.Record != null && track.Record.conversationController != null
					? track.Record.conversationController.currentState
					: null;
				if (state != null && ReferenceEquals(state.pcResponses, responses)) return track;
			}
			return DialogueManager.hasInstance ? TrackFor(DialogueManager.instance.activeConversation) : null;
		}

		private static DialogueClock ClockNow()
		{
			switch (DialogueTime.mode)
			{
				case DialogueTime.TimeMode.Realtime: return DialogueClock.RealTime;
				case DialogueTime.TimeMode.Gameplay: return DialogueClock.GameTime;
				default: return DialogueClock.Unspecified;
			}
		}





		private void OnBarkLine(Subtitle subtitle)
		{
			if (subtitle == null || !isActiveAndEnabled) return;
			RefreshVoiceLanguage();
			Transform speaker = subtitle.speakerInfo != null ? subtitle.speakerInfo.transform : null;
			StartBarkLine(speaker);
			Transform target = subtitle.listenerInfo != null ? subtitle.listenerInfo.transform : null;
			if (target == speaker) target = null;
			FaceCueDialogueSystemBridge speakerBridge = BridgeFor(speaker);
			FaceCueDialogueSystemBridge targetBridge = BridgeFor(target);
			if (speakerBridge == null && targetBridge == null)
			{
				CleanBark(subtitle, default);
				return;
			}

			EndBark(speaker);
			Track track = TakeTrack();
			track.IsBark = true;
			track.BarkSpeaker = speaker;
			track.Id = DialogueConversationId.FromTool(ConversationPrefix, BarkKey(subtitle.dialogueEntry));
			CleanBark(subtitle, track.Id);
			_tracks.Add(track);

			DialogueCharacterRef speakerRef = ReferenceFor(speaker, subtitle.speakerInfo, speakerBridge);
			DialogueCharacterRef targetRef = ReferenceFor(target, subtitle.listenerInfo, targetBridge);
			Raise(track, speaker, null, speakerRef);
			Raise(track, target, null, targetRef);
			if (speakerBridge != null)
			{
				track.Bridges.Add(speakerBridge);
				DialogueConversationBuilder builder = speakerBridge.BeginLine(track);
				builder.Begin(track.Id, DialogueLineKind.Bark);
				builder.Speaking = DialogueYesNo.Yes;
				AddParticipants(builder, track);
				builder.AddLineSpeaker(speakerRef);
				builder.AddAddressee(targetRef);
				builder.Voicing = DialogueVoicing.Unspecified;
				speakerBridge.EndLine(track, true);
			}
			if (targetBridge != null && targetBridge != speakerBridge)
			{
				track.Bridges.Add(targetBridge);
				DialogueConversationBuilder builder = targetBridge.BeginLine(track);
				builder.Begin(track.Id, DialogueLineKind.Bark);
				builder.Addressed = DialogueYesNo.Yes;
				AddParticipants(builder, track);
				builder.AddLineSpeaker(speakerRef);
				targetBridge.EndLine(track, true);
			}
			WatchLineVoice(track, speakerBridge);
			OpenPendingVoice(track, speakerBridge, speaker, subtitle.entrytag);
		}


		private void OnBarkEnd(Transform actor)
		{
			if (isActiveAndEnabled) EndBark(actor);
			EndBarkLine(actor);
		}

		private void EndBark(Transform speaker)
		{
			for (int i = _tracks.Count - 1; i >= 0; i--)
				if (_tracks[i].IsBark && _tracks[i].BarkSpeaker == speaker) EndTrack(i);
		}



		private string BarkKey(DialogueEntry entry)
		{
			string count = (++_barkCount).ToString(CultureInfo.InvariantCulture);
			if (entry == null || entry.conversationID <= 0) return "bark:text:" + count;
			return "bark:" + entry.conversationID.ToString(CultureInfo.InvariantCulture) + ":" +
			       entry.id.ToString(CultureInfo.InvariantCulture) + ":" + count;
		}



		private void OnConversationEnded(Transform actor) => EndStoppedConversations();

		private void OnStoppingAllConversations()
		{
			for (int i = _tracks.Count - 1; i >= 0; i--)
				if (!_tracks[i].IsBark) EndTrack(i);
		}

		private void EndStoppedConversations()
		{
			for (int i = _tracks.Count - 1; i >= 0; i--)
			{
				Track track = _tracks[i];
				if (!track.IsBark && (track.Record == null || !track.Record.isConversationActive)) EndTrack(i);
			}
		}

		private Track TrackFor(ActiveConversationRecord record)
		{
			if (record == null) return null;
			for (int i = 0; i < _tracks.Count; i++)
				if (!_tracks[i].IsBark && ReferenceEquals(_tracks[i].Record, record)) return _tracks[i];
			return null;
		}



		private Track StartTrack(ActiveConversationRecord record)
		{
			Track track = TakeTrack();
			track.Record = record;
			DialogueDatabase database = DialogueManager.masterDatabase;
			Conversation start = StartingConversation(record);
			track.BaseId = start != null ? GetConversationId(start.id) : GetConversationId(record.conversationTitle);

			int number = 1;
			while (NumberTaken(track, number)) number++;
			track.Number = number;
			track.Id = number == 1
				? track.BaseId
				: GetConversationId((start != null ? start.id.ToString(CultureInfo.InvariantCulture) : record.conversationTitle) +
				                    "#" + number.ToString(CultureInfo.InvariantCulture));
			_tracks.Add(track);
			if (start == null || record.conversationModel == null) return track;

			_actorIds.Clear();
			_seenConversations.Clear();
			_conversationQueue.Clear();
			_conversationQueue.Add(start.id);
			_seenConversations.Add(start.id);
			for (int q = 0; q < _conversationQueue.Count && q < MaxLinkedConversations; q++)
			{
				Conversation conversation = database.GetConversation(_conversationQueue[q]);
				if (conversation == null) continue;
				List<DialogueEntry> entries = conversation.dialogueEntries;
				for (int e = 0; e < entries.Count; e++)
				{
					DialogueEntry entry = entries[e];
					_actorIds.Add(entry.ActorID);
					_actorIds.Add(entry.ConversantID);
					List<Link> links = entry.outgoingLinks;
					for (int l = 0; l < links.Count; l++)
					{
						int destination = links[l].destinationConversationID;
						if (destination != conversation.id && _seenConversations.Add(destination)) _conversationQueue.Add(destination);
					}
				}
			}
			foreach (int actorId in _actorIds)
			{
				if (database.GetActor(actorId) == null) continue;
				CharacterInfo info = record.conversationModel.GetCharacterInfo(actorId);
				Transform participant = info != null ? info.transform : null;
				FaceCueDialogueSystemBridge bridge = BridgeFor(participant);
				Raise(track, participant, bridge, ReferenceFor(participant, info, bridge));
			}
			return track;
		}

		private bool NumberTaken(Track track, int number)
		{
			for (int i = 0; i < _tracks.Count; i++)
			{
				Track other = _tracks[i];
				if (other != track && !other.IsBark && other.Number == number && other.BaseId.Equals(track.BaseId)) return true;
			}
			return false;
		}

		private Track TakeTrack()
		{
			if (_spareTracks.Count == 0) return new Track();
			int last = _spareTracks.Count - 1;
			Track track = _spareTracks[last];
			_spareTracks.RemoveAt(last);
			return track;
		}

		private void EndTrack(int index)
		{
			Track track = _tracks[index];
			_tracks.RemoveAt(index);
			StopWatchingLineVoice(track);
			ClosePendingVoice(track);
			EndLineEffects(track);
			for (int i = 0; i < track.Bridges.Count; i++)
				if (track.Bridges[i] != null) track.Bridges[i].Leave(track);
			track.Record = null;
			track.Id = default;
			track.BaseId = default;
			track.Number = 0;
			track.IsBark = false;
			track.BarkSpeaker = null;
			track.LastSpeaker = default;
			track.LineSpeaker = null;
			track.LineListener = null;
			track.Participants.Clear();
			track.ParticipantRefs.Clear();
			track.Bridges.Clear();
			track.Changes.Clear();
			_spareTracks.Add(track);
		}


		private static void Raise(Track track, Transform participant, FaceCueDialogueSystemBridge bridge,
			in DialogueCharacterRef reference)
		{
			if (participant != null && !track.Participants.Contains(participant))
			{
				track.Participants.Add(participant);
				track.ParticipantRefs.Add(reference);
			}
			if (bridge != null && !track.Bridges.Contains(bridge)) track.Bridges.Add(bridge);
		}


		private void DropRemoved(Track track)
		{
			for (int r = 0; r < track.Changes.RemovedCount; r++)
			{
				DialogueCharacterRef removed = track.Changes.GetRemoved(r);
				for (int i = track.ParticipantRefs.Count - 1; i >= 0; i--)
				{
					if (!SameOne(track.ParticipantRefs[i], removed)) continue;
					FaceCueDialogueSystemBridge bridge = BridgeFor(track.Participants[i]);
					track.Participants.RemoveAt(i);
					track.ParticipantRefs.RemoveAt(i);
					if (bridge != null && track.Bridges.Remove(bridge)) bridge.Leave(track);
				}
			}
		}


		private static bool SameOne(in DialogueCharacterRef a, in DialogueCharacterRef b)
		{
			if (a.Character != null || b.Character != null) return ReferenceEquals(a.Character, b.Character);
			return a.Transform == b.Transform;
		}

		private static void AddParticipants(DialogueConversationBuilder builder, Track track)
		{
			for (int i = 0; i < track.ParticipantRefs.Count; i++) builder.AddParticipant(track.ParticipantRefs[i]);
		}




		private FaceCueDialogueSystemBridge BridgeFor(Transform target)
		{
			if (target == null) return null;
			if (_bridgeByObject.TryGetValue(target, out FaceCueDialogueSystemBridge kept) && kept != null && kept.isActiveAndEnabled)
				return kept;
			FaceCueDialogueSystemBridge found = target.GetComponent<FaceCueDialogueSystemBridge>();
			if (found == null) found = target.GetComponentInParent<FaceCueDialogueSystemBridge>();
			if (found == null) found = target.GetComponentInChildren<FaceCueDialogueSystemBridge>();
			if (found != null && !found.isActiveAndEnabled) found = null;
			_bridgeByObject[target] = found;
			return found;
		}


		private DialogueCharacterRef ChooserFor(ActiveConversationRecord record, int actorId, out FaceCueDialogueSystemBridge bridge)
		{
			CharacterInfo info = record != null && record.conversationModel != null && actorId >= 0
				? record.conversationModel.GetCharacterInfo(actorId)
				: null;
			Transform target = info != null ? info.transform : null;
			bridge = BridgeFor(target);
			return info != null ? ReferenceFor(target, info, bridge) : PlayerReference;
		}

		private FaceCueDialogueSystemBridge BridgeForActor(ActiveConversationRecord record, int actorId)
		{
			if (record == null || record.conversationModel == null || actorId < 0) return null;
			CharacterInfo info = record.conversationModel.GetCharacterInfo(actorId);
			return info != null ? BridgeFor(info.transform) : null;
		}



		private DialogueCharacterRef ReferenceFor(Transform target, CharacterInfo info, FaceCueDialogueSystemBridge bridge)
		{
			string name = info != null ? info.nameInDatabase : null;
			if (bridge != null) return DialogueCharacterRef.Resolve(bridge.Character, target, name);
			if (info != null && info.isPlayer) return PlayerReferenceFor(target, name);
			return target != null ? DialogueCharacterRef.Resolve(target.gameObject, name) : default;
		}

		private DialogueCharacterRef PlayerReferenceFor(Transform target, string name)
		{
			if (_playerReference == FaceCueDialogueSystemPlayerReference.PreferDialogueActor && target != null)
			{
				DialogueActor actor = DialogueActor.GetDialogueActorComponent(target);
				if (actor != null) return DialogueCharacterRef.Resolve(actor.gameObject, name);
			}
			return PlayerReference;
		}





		private void CollectNextLines(ActiveConversationRecord record, ConversationState state)
		{
			_nextLines.Clear();
			_frontier.Clear();
			_seenEntries.Clear();
			if (state == null || _lookAhead == 0) return;

			bool random = record.conversationController != null && record.conversationController.randomizeNextEntry;
			if (state.HasNPCResponse && state.npcResponses != null)
			{
				for (int i = 0; i < state.npcResponses.Length; i++)
				{
					Response response = state.npcResponses[i];
					if (response == null || !response.enabled || response.destinationEntry == null) continue;
					AddNextLine(record, response.destinationEntry,
						random ? DialogueLineCertainty.OneOfSeveral : DialogueLineCertainty.Certain, DialogueLineTiming.AfterCurrentLine);

					if (!random) break;
				}
			}
			else if (state.pcResponses != null)
			{
				for (int i = 0; i < state.pcResponses.Length; i++)
				{
					Response response = state.pcResponses[i];
					if (response == null || !response.enabled || response.destinationEntry == null) continue;
					AddNextLine(record, response.destinationEntry, DialogueLineCertainty.OneOfSeveral, DialogueLineTiming.AfterCurrentLine);
				}
			}

			DialogueDatabase database = DialogueManager.masterDatabase;
			for (int depth = 2; depth <= _lookAhead && database != null && _frontier.Count > 0; depth++)
			{
				_nextFrontier.Clear();
				for (int f = 0; f < _frontier.Count; f++)
				{
					List<Link> links = _frontier[f].outgoingLinks;
					for (int l = 0; l < links.Count; l++)
					{
						DialogueEntry destination = database.GetDialogueEntry(links[l]);
						if (destination == null || _seenEntries.Contains(destination)) continue;
						_nextFrontier.Add(destination);
					}
				}
				_frontier.Clear();
				for (int n = 0; n < _nextFrontier.Count; n++)
					AddNextLine(record, _nextFrontier[n], DialogueLineCertainty.Possible, DialogueLineTiming.Later);
			}
		}

		private void AddNextLine(ActiveConversationRecord record, DialogueEntry entry, DialogueLineCertainty certainty,
			DialogueLineTiming when)
		{
			if (!_seenEntries.Add(entry)) return;
			_frontier.Add(entry);

			if (entry.isGroup) return;
			FaceCueDialogueSystemBridge owner = BridgeForActor(record, entry.ActorID);
			if (owner == null) return;
			_nextLines.Add(new NextLine
			{
				Owner = owner,
				Line = new DialogueNextLine { ClipName = EntrytagFor(record, entry), Certainty = certainty, When = when },
			});
		}


		private string EntrytagFor(ActiveConversationRecord record, DialogueEntry entry)
		{
			if (_entrytags.TryGetValue(entry, out string kept)) return kept;
			DialogueDatabase database = DialogueManager.masterDatabase;
			Conversation conversation = database != null ? database.GetConversation(entry.conversationID) : null;
			string entrytag = conversation != null && record.conversationModel != null
				? database.GetEntrytag(conversation, entry, record.conversationModel.entrytagFormat)
				: null;
			_entrytags[entry] = entrytag;
			return entrytag;
		}



		private void CheckIdentity(ActiveConversationRecord record, CharacterInfo info, Transform speaker,
			FaceCueDialogueSystemBridge bridge)
		{
			string spokenAs = info != null ? info.nameInDatabase : null;
			if (string.IsNullOrEmpty(spokenAs)) return;

			string setUpAs = bridge.ActorName;
			if (!string.IsNullOrEmpty(setUpAs) && setUpAs != spokenAs && _warnedPairs.Add((bridge, null)))
				DialogueSystemConsole.Warning(
					"Character " + DialogueSystemConsole.Value(CharacterName(bridge)) + " Speaks as Actor " +
					DialogueSystemConsole.Value(spokenAs) + " but Is Set Up as " + DialogueSystemConsole.Value(setUpAs) + ".",
					"The Dialogue System gave this character a line as " + DialogueSystemConsole.Value(spokenAs) +
					", and its bridge names it " + DialogueSystemConsole.Value(setUpAs) + ". FaceCue follows the line as the " +
					"Dialogue System sees it. Set the bridge's actor to match.",
					bridge);


			if (speaker == record.actor || speaker == record.conversant || _warnedActors.Contains(spokenAs)) return;
			int claims = 0;
			for (int i = 0; i < _bridges.Count; i++)
				if (_bridges[i] != null && _bridges[i].isActiveAndEnabled && _bridges[i].ActorName == spokenAs) claims++;
			if (claims < 2) return;
			_warnedActors.Add(spokenAs);
			DialogueSystemConsole.Warning(
				"Actor " + DialogueSystemConsole.Value(spokenAs) + " Played by Several FaceCue Characters.",
				"The Dialogue System gave this line to " + DialogueSystemConsole.Value(CharacterName(bridge)) +
				", the last to register as " + DialogueSystemConsole.Value(spokenAs) + ". To choose which one speaks, pass " +
				"that character to the conversation, or give its trigger an actor override.",
				bridge);
		}


		private void RunAudioChecks()
		{
			int frame = Time.frameCount;
			for (int i = _audioChecks.Count - 1; i >= 0; i--)
			{
				AudioCheck check = _audioChecks[i];
				if (check.Frame >= frame) continue;
				_audioChecks.RemoveAt(i);
				if (check.Bridge == null || check.Speaker == null) continue;

				AudioSource played = SequencerAudioSource(check.Speaker);
				FaceCueCharacter character = check.Bridge.Character;

				if (character != null && FaceCueVoiceFollow.GetFollowed(character) != null) continue;
				AudioSource followed = character != null && character.Speaker != null ? character.Speaker.AudioSource : null;
				if (played == null || played == followed || !played.isPlaying || !_warnedPairs.Add((check.Bridge, played)))
					continue;
				DialogueSystemConsole.Warning(
					"Line " + DialogueSystemConsole.Value(check.Entrytag) + " for Character " +
					DialogueSystemConsole.Value(CharacterName(check.Bridge)) + " Plays Away From FaceCue's Audio Source.",
					"The Dialogue System plays it on " + DialogueSystemConsole.Value(played.name) + ", but FaceCue follows " +
					DialogueSystemConsole.Value(followed != null ? followed.name : null) + " on this character, so the mouth " +
					"stays still. Play the character's lines on the Audio Source FaceCue follows.",
					check.Bridge);
			}
		}



		private static AudioSource SequencerAudioSource(Transform subject)
		{
			if (subject == null) return null;
			DialogueActor actor = subject.GetComponent<DialogueActor>();
			if (actor != null && actor.audioSource != null) return actor.audioSource;
			return subject.GetComponentInChildren<AudioSource>();
		}

		private static string CharacterName(FaceCueDialogueSystemBridge bridge) =>
			bridge.Character != null ? bridge.Character.name : bridge.name;
	}
}
#endif
