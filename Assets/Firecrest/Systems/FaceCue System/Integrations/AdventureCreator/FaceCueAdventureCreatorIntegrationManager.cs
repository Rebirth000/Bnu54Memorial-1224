// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.















#if FACECUE_ADVENTURE_CREATOR
using System.Collections.Generic;
using System.Globalization;
using AC;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	/// <summary>
	/// Who stands for the player in a conversation, when the player's character has no Adventure Creator Bridge.
	/// </summary>
	public enum FaceCueAdventureCreatorPlayerReference
	{
		/// <summary>Adventure Creator's player character, otherwise the Player Stand-In.</summary>
		[InspectorName("Prefer Adventure Creator Player")]
		PreferAdventureCreatorPlayer,

		/// <summary>Always the Player Stand-In.</summary>
		[InspectorName("Prefer Stand-In")]
		PreferStandIn,
	}

	/// <summary>
	/// Follows every Adventure Creator line and conversation menu, takes FaceCue's tags out of the subtitles, and tells each
	/// character's <see cref="FaceCueAdventureCreatorBridge"/> its part: who speaks, the menu and its time limit, and the
	/// lines that may come next.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Add it once per scene, on Adventure Creator's Game Engine object. When the game runs without one, the first bridge or
	/// FaceCue action adds one with the default settings and says so in the console. One added to the scene takes over from it.
	/// </para>
	/// <para>
	/// Every line is either part of a conversation or a bark, a one-off line outside a conversation. Lines between the
	/// FaceCue Begin Conversation and End Conversation actions, or <see cref="BeginConversation"/> and
	/// <see cref="EndConversation"/>, are always one conversation. Elsewhere, three switches decide:
	/// <see cref="CutscenesAreConversations"/> for the lines of a cutscene or a conversation menu, which last as one
	/// conversation until the game returns to normal play; <see cref="BackgroundLinesJoinCutscenes"/> for the lines set to
	/// play in the background during one; and <see cref="GameplayListsAreConversations"/> for the lines played in normal play,
	/// where one running action list, with the lists it starts, is one conversation.
	/// </para>
	/// <para>
	/// The mouth follows each line's audio whatever these say. They decide what the characters are told about the
	/// conversation around the line: who takes part, who waits at a menu, which lines may come next.
	/// </para>
	/// <para>
	/// While Voice Language Follows picks Adventure Creator, it also sets <see cref="FaceCueProjectSettings.VoiceLanguage"/>
	/// from Adventure Creator's voice language, so a line whose recordings share one file name in every language plays the
	/// cues of the language it is heard in. A translated line with no recording of its own, which Adventure Creator plays
	/// in the original language, gets the original's cues.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueAdventureCreatorBridge"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Adventure Creator Integration Manager")]
	[DisallowMultipleComponent]
	[FaceCueVoiceLanguageTool(ToolName, 20)]
	public partial class FaceCueAdventureCreatorIntegrationManager : FaceCueDialogueToolManager
	{
		private const string Prefix = "adventurecreator";

		internal const string ToolName = "Adventure Creator";

		[Tooltip("What the lines of a cutscene or a conversation menu are.\n\n" +
		         "Conversation: one conversation, lasting until the game returns to normal play.\n" +
		         "Barks: one-off lines outside a conversation.\n\n" +
		         "Lines you mark with the FaceCue Begin Conversation and End Conversation actions are a conversation either way.")]
		[SerializeField] private bool _cutscenesAreConversations = true;

		[Tooltip("Lets the lines set to play in the background during a cutscene join its conversation.\n\n" +
		         "Off, they are barks, such as a remark from someone passing by.")]
		[SerializeField] private bool _backgroundLinesJoinCutscenes;

		[Tooltip("What the lines played in normal play are.\n\n" +
		         "Conversation: one conversation for each running action list and the lists it starts. Useful where the player " +
		         "keeps control while characters talk, as in most VR games.\n" +
		         "Barks: one-off lines outside a conversation.\n\n" +
		         "The mouth follows each line either way: this only adds the conversation features, such as who takes part and " +
		         "which lines come next. To mark exactly where a conversation starts and ends, use the FaceCue Begin Conversation " +
		         "and End Conversation actions.")]
		[SerializeField] private bool _gameplayListsAreConversations;


		private const int MaxLookAhead = 1;

		[Tooltip("Tells each character which of its lines may come next in the running action list, so its cues can be " +
		         "loaded before the line starts.\n\n" +
		         "A line past a condition or a conversation menu counts as one of several. The look stops at anything it " +
		         "can't read ahead of the game, such as another action list. \n\nOff, no line is named ahead.")]
		[Range(0, MaxLookAhead)]
		[SerializeField] private int _lookAhead = 1;

		[Tooltip("While only two characters have spoken in a conversation, each one's lines count as spoken to the other, " +
		         "so the one listening turns to the one speaking.\n\n" +
		         "Adventure Creator never says whom a line is for, so off, nobody is told they are spoken to.")]
		[SerializeField] private bool _twoPersonConversations = true;

		[Tooltip("While only one character has spoken in a conversation, its lines count as spoken to the player.")]
		[SerializeField] private bool _soleSpeakerTalksToPlayer;

		[Tooltip("Who stands for the player in a conversation when the player's character has no Adventure Creator Bridge.\n\n" +
		         "Prefer Adventure Creator Player: Adventure Creator's player character, otherwise the Player Stand-In.\n" +
		         "Prefer Stand-In: always the Player Stand-In. Better in first person, where the player is the camera.")]
		[SerializeField] private FaceCueAdventureCreatorPlayerReference _playerReference =
			FaceCueAdventureCreatorPlayerReference.PreferAdventureCreatorPlayer;

		[Tooltip("Takes FaceCue's tags out of the text the player reads: every subtitle and bark Adventure Creator shows, " +
		         "its pauses and rich text kept on the same words.\n\n" +
		         "Off, FaceCue leaves Adventure Creator's text exactly as it is.")]
		[SerializeField] private bool _cleanShownText = true;

		[Tooltip("Tags that stay in the text the player reads, such as the tags of a text-animation asset the subtitles use.\n\n" +
		         "FaceCue's own tags and any other tag that isn't rich text are taken out of every subtitle and bark before it " +
		         "is shown.")]
		[SerializeField] private string[] _keepTags = System.Array.Empty<string>();

		[Tooltip("Who shows a character's Adventure Creator expressions on its face. Each expression plays the character's " +
		         "emotion of the same name.\n\n" +
		         "FaceCue: FaceCue plays them. A Shapeable the character maps its expressions to is switched off while the " +
		         "game runs.\n" +
		         "Adventure Creator: only Adventure Creator's own Shapeable or Animator mapping shows them.\n" +
		         "Both: both move the face. Don't use the two for the same expression on the same line, or they stack.")]
		[SerializeField] private FaceCueAdventureCreatorExpressionOwner _expressions = FaceCueAdventureCreatorExpressionOwner.FaceCue;

		[Tooltip("What plays inside a line whose cues already carry emotion.\n\n" +
		         "Baked: the line's baked emotion alone, timed to the voice.\n" +
		         "Both: the expressions too, timed by Expression Timing. Only for lines baked with expressions ignored, or each one " +
		         "plays twice.")]
		[SerializeField] private FaceCueAdventureCreatorExpressionPreference _expressionPreference =
			FaceCueAdventureCreatorExpressionPreference.Baked;

		[Tooltip("How the expressions inside a line are timed when FaceCue plays them as the line runs: in a line whose cues " +
		         "carry no emotion, and in every line while In Baked Lines is Both.\n\n" +
		         "Planned: set when the line starts, from where each one sits in the text, so each blends into the next the " +
		         "way a baked line's emotions do.\n" +
		         "As Revealed: each starts as the text reaches it, and the one before fades as it arrives.")]
		[SerializeField] private FaceCueAdventureCreatorLineTiming _lineTiming = FaceCueAdventureCreatorLineTiming.Planned;

		private static readonly List<FaceCueAdventureCreatorIntegrationManager> _enabled =
			new List<FaceCueAdventureCreatorIntegrationManager>();

		private bool _subscribed;
		private int _spanCount;
		private int _listCount;
		private int _barkCount;

		private Track _conversation;
		private Track _lastListTrack;
		private Track _menuTrack;
		private DialogueCharacterRef _lastSpeaker;

		private readonly List<FaceCueAdventureCreatorBridge> _bridges = new List<FaceCueAdventureCreatorBridge>();
		private readonly Dictionary<Transform, FaceCueAdventureCreatorBridge> _bridgeByObject =
			new Dictionary<Transform, FaceCueAdventureCreatorBridge>();
		private readonly List<Track> _tracks = new List<Track>();
		private readonly List<Track> _spareTracks = new List<Track>();
		private readonly AdventureCreatorLookAhead _walk = new AdventureCreatorLookAhead();
		private readonly List<FaceCueAdventureCreatorBridge> _nextOwners = new List<FaceCueAdventureCreatorBridge>();
		private readonly Dictionary<long, string> _clipNames = new Dictionary<long, string>();

		private readonly Dictionary<(int, int, int), bool> _translationRecorded = new Dictionary<(int, int, int), bool>();

		private Speech _lineInOriginal;
		private AdventureCreatorExpressions _expressionPlayer;

		internal enum TrackKind
		{

			Span,

			Marked,

			List,

			Menu,
			Bark,
		}


		internal sealed class Track
		{
			internal TrackKind Kind;
			internal DialogueConversationId Id;

			internal Speech Speech;
			internal DialogueCharacterRef LastSpeaker;
			internal readonly List<AC.Char> Speakers = new List<AC.Char>();

			internal readonly List<DialogueCharacterRef> SpeakerRefs = new List<DialogueCharacterRef>();
			internal readonly List<FaceCueAdventureCreatorBridge> Bridges = new List<FaceCueAdventureCreatorBridge>();
			internal readonly List<ActionList> Lists = new List<ActionList>();

			internal readonly DialogueParticipantChanges Changes = new DialogueParticipantChanges();

			internal DialogueVoiceWatch Voice;
			internal FaceCueAdventureCreatorBridge VoiceBridge;
		}

		/// <summary>
		/// The Integration Manager answering Adventure Creator's events: the first enabled one in the scene, otherwise the one
		/// a bridge or a FaceCue action added. Null when none is enabled.
		/// </summary>
		public static FaceCueAdventureCreatorIntegrationManager Active
		{
			get
			{
				FaceCueAdventureCreatorIntegrationManager made = null;
				for (int i = 0; i < _enabled.Count; i++)
				{
					FaceCueAdventureCreatorIntegrationManager manager = _enabled[i];
					if (manager == null) continue;
					if (!manager.MadeAtRuntime) return manager;
					if (made == null) made = manager;
				}
				return made;
			}
		}

		/// <summary>
		/// Whether the lines of a cutscene or a conversation menu are one conversation, lasting until the game returns to
		/// normal play. Off, they are barks.
		/// </summary>
		/// <remarks>
		/// Read when a line starts. Turning it off leaves a conversation already open until the game returns to normal
		/// play. Lines marked with <see cref="BeginConversation"/> are a conversation either way.
		/// </remarks>
		public bool CutscenesAreConversations
		{
			get => _cutscenesAreConversations;
			set => _cutscenesAreConversations = value;
		}

		/// <summary>
		/// Whether the lines set to play in the background during a cutscene join its conversation. Off, they are barks.
		/// </summary>
		/// <remarks>Read only while <see cref="CutscenesAreConversations"/> is on.</remarks>
		public bool BackgroundLinesJoinCutscenes
		{
			get => _backgroundLinesJoinCutscenes;
			set => _backgroundLinesJoinCutscenes = value;
		}

		/// <summary>
		/// Whether the lines played in normal play are conversations, one for each running action list and the lists it
		/// starts. Off, they are barks.
		/// </summary>
		/// <remarks>
		/// A line played in normal play from your own code, with no action list, is a conversation of its own. The mouth
		/// follows each line either way: this decides only what the characters are told about the conversation around it.
		/// </remarks>
		public bool GameplayListsAreConversations
		{
			get => _gameplayListsAreConversations;
			set => _gameplayListsAreConversations = value;
		}

		/// <summary>
		/// How many lines ahead each character is told which of its lines may come next in the running action list: 0 for
		/// off, 1 for the lines that can come after the current one.
		/// </summary>
		/// <remarks>Read when a line starts. A value outside the range is clamped.</remarks>
		public int LookAhead
		{
			get => _lookAhead;
			set => _lookAhead = Mathf.Clamp(value, 0, MaxLookAhead);
		}

		/// <summary>
		/// Whether, while only two characters have spoken in a conversation, each one's lines count as spoken to the other.
		/// </summary>
		/// <remarks>Read from the next line on. A third speaker leaves whom each line is for unknown again.</remarks>
		public bool TwoPersonConversations
		{
			get => _twoPersonConversations;
			set => _twoPersonConversations = value;
		}

		/// <summary>
		/// Who stands for the player in a conversation when the player's character has no Adventure Creator Bridge.
		/// </summary>
		/// <remarks>
		/// Read as each line starts, for the one a sole speaker talks to and the one a conversation menu waits on. A player
		/// character with a bridge of its own is named as itself either way.
		/// </remarks>
		public FaceCueAdventureCreatorPlayerReference PlayerReferenceMode
		{
			get => _playerReference;
			set => _playerReference = value;
		}

		/// <summary>
		/// Whether, while only one character has spoken in a conversation, its lines count as spoken to the player.
		/// </summary>
		/// <remarks>
		/// Read only while <see cref="TwoPersonConversations"/> is on. The player is Adventure Creator's active player
		/// character when the scene has one, otherwise the <see cref="FaceCueDialogueToolManager.PlayerStandIn"/>.
		/// </remarks>
		public bool SoleSpeakerTalksToPlayer
		{
			get => _soleSpeakerTalksToPlayer;
			set => _soleSpeakerTalksToPlayer = value;
		}

		/// <summary>
		/// Whether FaceCue takes its tags out of the text the player reads: every subtitle and bark Adventure Creator shows.
		/// </summary>
		/// <remarks>
		/// Read as each line starts. While true, each line goes through <see cref="FaceCueDisplayText.Clean"/>, a
		/// <see cref="FaceCueDisplayText.Cleaner"/> of your own included, and Adventure Creator's pauses, its continue point
		/// and its rich text stay on the same words. False leaves Adventure Creator's text exactly as it is.
		/// </remarks>
		public bool CleanShownText
		{
			get => _cleanShownText;
			set => _cleanShownText = value;
		}

		/// <summary>
		/// Tag names that stay in the text the player reads, such as the tags of a text-animation asset. Matched without
		/// regard to case.
		/// </summary>
		/// <remarks>
		/// Every other tag that isn't rich text is taken out of subtitles and barks before they are shown, FaceCue's own tags
		/// among them. Null keeps rich text alone. Read as each line starts.
		/// </remarks>
		public string[] KeepTags
		{
			get => _keepTags;
			set => _keepTags = value ?? System.Array.Empty<string>();
		}

		/// <summary>
		/// Makes the text shown for a line the way this manager shows it: with <see cref="CleanShownText"/> on, the line
		/// cleaned through <see cref="FaceCueDisplayText.Clean"/> with the tags <see cref="KeepTags"/> keeps, otherwise the
		/// line as it is.
		/// </summary>
		/// <param name="text">The line as Adventure Creator holds it, FaceCue's tags included.</param>
		/// <param name="kind">Where the line is about to be shown.</param>
		/// <returns>The text to show. Null or empty text comes back as it is.</returns>
		/// <remarks>
		/// For text Adventure Creator never shows itself, such as a backlog or a menu of your own. It follows this manager's
		/// settings whether or not the manager is enabled.
		/// </remarks>
		public string CleanForDisplay(string text, DisplayTextKind kind)
		{
			if (!_cleanShownText || string.IsNullOrEmpty(text)) return text;
			return FaceCueDisplayText.Clean(new FaceCueDisplayLine
			{
				Text = text,
				Kind = kind,
				Options = new TagStripOptions { AlsoKeep = _keepTags },
			});
		}

		/// <summary>
		/// Who shows the characters' Adventure Creator expressions on their faces. A bridge can choose for its own character.
		/// </summary>
		/// <remarks>
		/// Each expression plays the character's emotion of the same name. With
		/// <see cref="FaceCueAdventureCreatorExpressionOwner.FaceCue"/>, a character that maps its expressions to a Shapeable
		/// has that mapping switched off while the game runs, and back on when FaceCue lets go of it. Read at each expression
		/// and each line.
		/// </remarks>
		public FaceCueAdventureCreatorExpressionOwner Expressions
		{
			get => _expressions;
			set => _expressions = value;
		}

		/// <summary>
		/// What plays inside a line whose cues already carry emotion. A bridge can choose for its own character.
		/// </summary>
		/// <remarks>Read as each line starts.</remarks>
		public FaceCueAdventureCreatorExpressionPreference ExpressionPreference
		{
			get => _expressionPreference;
			set => _expressionPreference = value;
		}

		/// <summary>
		/// How the expressions inside a line are timed when FaceCue plays them as the line runs. A bridge can choose for its
		/// own character.
		/// </summary>
		/// <remarks>Read as each line starts. A line whose cues carry the emotion follows <see cref="ExpressionPreference"/>.</remarks>
		public FaceCueAdventureCreatorLineTiming LineTiming
		{
			get => _lineTiming;
			set => _lineTiming = value;
		}

		/// <summary>Whether a bridge made this manager because the scene had none.</summary>
		public bool IsMadeAtRuntime => MadeAtRuntime;

		/// <summary>How many conversations, barks and lone lines the manager is following right now.</summary>
		public int ActiveConversationCount => _tracks.Count;

		/// <inheritdoc/>
		protected override string ConversationPrefix => Prefix;

		/// <summary>
		/// Starts a conversation of your own, which every line joins until <see cref="EndConversation"/>, whatever the game
		/// state.
		/// </summary>
		/// <param name="conversationName">
		/// A name for the conversation, so the same conversation keeps the same value each time it starts. Null or empty
		/// gives it a value of its own.
		/// </param>
		/// <remarks>
		/// A conversation already open, marked or not, ends first. Background lines stay barks. The FaceCue Begin
		/// Conversation action calls this.
		/// </remarks>
		public void BeginConversation(string conversationName = null)
		{
			if (_conversation != null) EndTrack(_conversation);
			DialogueConversationId id = string.IsNullOrEmpty(conversationName)
				? DialogueConversationId.FromTool(Prefix, "conversation:" + (++_spanCount).ToString(CultureInfo.InvariantCulture))
				: GetConversationId(conversationName);
			_conversation = StartTrack(TrackKind.Marked, id);
		}

		/// <summary>
		/// Ends the conversation <see cref="BeginConversation"/> started. Nothing happens when none is open.
		/// </summary>
		/// <remarks>The FaceCue End Conversation action calls this.</remarks>
		public void EndConversation()
		{
			if (_conversation != null && _conversation.Kind == TrackKind.Marked) EndTrack(_conversation);
		}

		/// <summary>
		/// The conversation or bark at <paramref name="index"/> among the ones being followed, and who takes part in it.
		/// </summary>
		/// <param name="index">From 0 to <see cref="ActiveConversationCount"/> minus 1.</param>
		/// <param name="participants">A list to fill with its participants, or null. It is cleared first.</param>
		/// <returns>The conversation's value, as the characters' facts carry it.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is out of range.</exception>
		/// <remarks>
		/// The participants are every character who has spoken in it and the ones added from code, less the ones removed.
		/// For readouts. It searches each one for its character, so call it rather less than once a frame.
		/// </remarks>
		public DialogueConversationId GetActiveConversation(int index, List<DialogueCharacterRef> participants = null)
		{
			Track track = _tracks[index];
			if (participants != null)
			{
				participants.Clear();
				for (int i = 0; i < track.Speakers.Count; i++)
				{
					if (track.Speakers[i] == null) continue;
					DialogueCharacterRef participant = DialogueCharacterRef.Resolve(track.Speakers[i].gameObject);
					if (!track.Changes.IsRemoved(participant)) participants.Add(participant);
				}
				for (int i = 0; i < track.Changes.AddedCount; i++) participants.Add(track.Changes.GetAdded(i));
			}
			return track.Id;
		}

		/// <summary>
		/// Adds a character to the participants of the conversation an action list's lines belong to.
		/// </summary>
		/// <param name="list">The action list, such as the one running the conversation. Null reaches a conversation that
		/// takes every line, one a FaceCue Begin Conversation action opened or a cutscene's.</param>
		/// <param name="character">The character to add.</param>
		/// <remarks>
		/// <para>
		/// For someone who takes part without a line, such as a character listening in silence. From now until the
		/// conversation ends, every character in it is told the added one takes part, and the added character is told
		/// about the conversation too.
		/// </para>
		/// <para>
		/// The conversation is the one the list's lines join now: the one a FaceCue Begin Conversation action opened,
		/// otherwise the cutscene's while the game is out of normal play, otherwise the list's own. A running list whose
		/// first line has not played yet starts its conversation here. Nothing happens when the list's lines join no
		/// conversation, which the editor's Console reports once, or for a null character.
		/// </para>
		/// </remarks>
		/// <seealso cref="RemoveParticipant(ActionList, FaceCueCharacter)"/>
		public void AddParticipant(ActionList list, FaceCueCharacter character)
		{
			if (character != null) AddParticipant(list, character.transform);
		}

		/// <summary>
		/// Adds an object to the participants of the conversation an action list's lines belong to, for a participant with
		/// no FaceCue Brain.
		/// </summary>
		/// <param name="list">The action list. See <see cref="AddParticipant(ActionList, FaceCueCharacter)"/>.</param>
		/// <param name="participant">The object that stands for the participant.</param>
		/// <remarks>
		/// A character with a FaceCue Adventure Creator Bridge on the object, above it or below it joins as that character,
		/// and a FaceCue character on the object as itself.
		/// </remarks>
		public void AddParticipant(ActionList list, Transform participant) => AddToConversation(list, participant);

		/// <summary>
		/// Removes a character from the participants of the conversation an action list's lines belong to.
		/// </summary>
		/// <param name="list">The action list. See <see cref="AddParticipant(ActionList, FaceCueCharacter)"/>.</param>
		/// <param name="character">The character to remove.</param>
		/// <remarks>
		/// The character stops being told about the conversation at once, even one that has spoken in it, and the others
		/// stop counting it among the participants. It joins again if it later speaks, is spoken to or is asked to choose.
		/// </remarks>
		/// <seealso cref="AddParticipant(ActionList, FaceCueCharacter)"/>
		public void RemoveParticipant(ActionList list, FaceCueCharacter character)
		{
			if (character != null) RemoveParticipant(list, character.transform);
		}

		/// <summary>
		/// Removes an object from the participants of the conversation an action list's lines belong to.
		/// </summary>
		/// <param name="list">The action list. See <see cref="AddParticipant(ActionList, FaceCueCharacter)"/>.</param>
		/// <param name="participant">The object to remove.</param>
		public void RemoveParticipant(ActionList list, Transform participant) => RemoveFromConversation(list, participant);

		internal enum MadeFor
		{
			Bridge,
			Action,
		}

		internal static FaceCueAdventureCreatorIntegrationManager MakeDefault(MadeFor madeFor = MadeFor.Bridge)
		{
			return MakeDefaultManager<FaceCueAdventureCreatorIntegrationManager>("FaceCue Adventure Creator Integration Manager",
				"Adventure Creator Integration Manager Added With the Default Settings.",
				(madeFor == MadeFor.Action
					? "A FaceCue action ran with no FaceCue Adventure Creator Integration Manager in the scene, "
					: "A FaceCue Adventure Creator Bridge started with no FaceCue Adventure Creator Integration Manager in the scene, ") +
				"so one was added for it, with the default settings. To choose its settings, add one to the scene's Game Engine.");
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_enabled.Clear();
			AdventureCreatorRuntimeChecks.ResetForTests();
			AdventureCreatorSubtitles.ResetForTests();
		}

		private void OnEnable()
		{
			if (!_enabled.Contains(this)) _enabled.Add(this);
			if (!MadeAtRuntime) StepAsideMadeOnes();
			if (_expressionPlayer == null) _expressionPlayer = new AdventureCreatorExpressions(this);
			if (!_subscribed)
			{
				EventManager.OnCharacterSetExpression += OnCharacterSetExpression;
				EventManager.OnStartSpeech_Alt += OnStartSpeech;
				EventManager.OnStopSpeech_Alt += OnStopSpeech;
				EventManager.OnEnterGameState += OnEnterGameState;
				EventManager.OnStartConversation += OnStartConversation;
				EventManager.OnClickConversation += OnClickConversation;
				EventManager.OnEndConversation += OnEndConversation;
				EventManager.OnBeginActionList += OnBeginActionList;
				EventManager.OnEndActionList += OnEndActionList;
				EventManager.OnChangeLanguage += OnChangeLanguage;
				EventManager.OnChangeVoiceLanguage += OnChangeLanguage;
				EventManager.OnBeforeLoading += OnBeforeLoading;
				_subscribed = true;
			}
			if (Active == this) FindBridges();
			StartFollowingVoiceLanguage();
		}

		private void OnDisable()
		{
			if (_subscribed)
			{
				EventManager.OnCharacterSetExpression -= OnCharacterSetExpression;
				EventManager.OnStartSpeech_Alt -= OnStartSpeech;
				EventManager.OnStopSpeech_Alt -= OnStopSpeech;
				EventManager.OnEnterGameState -= OnEnterGameState;
				EventManager.OnStartConversation -= OnStartConversation;
				EventManager.OnClickConversation -= OnClickConversation;
				EventManager.OnEndConversation -= OnEndConversation;
				EventManager.OnBeginActionList -= OnBeginActionList;
				EventManager.OnEndActionList -= OnEndActionList;
				EventManager.OnChangeLanguage -= OnChangeLanguage;
				EventManager.OnChangeVoiceLanguage -= OnChangeLanguage;
				EventManager.OnBeforeLoading -= OnBeforeLoading;
				_subscribed = false;
			}
			ReleaseAllSpeechAudio();
			EndActionEffects();
			StopFollowingVoiceLanguage();
			_lineInOriginal = null;
			_enabled.Remove(this);
			_expressionPlayer.ForgetAll(_bridges);
			for (int i = _tracks.Count - 1; i >= 0; i--) EndTrack(_tracks[i]);
			for (int i = 0; i < _bridges.Count; i++)
				if (_bridges[i] != null) _bridges[i].Detach(this);
			_bridges.Clear();
			_bridgeByObject.Clear();


			FaceCueAdventureCreatorIntegrationManager next = Active;
			if (next != null && next != this) next.FindBridges();
		}


		private void StepAsideMadeOnes()
		{
			for (int i = _enabled.Count - 1; i >= 0; i--)
			{
				FaceCueAdventureCreatorIntegrationManager made = _enabled[i];
				if (made == null || made == this || !made.MadeAtRuntime) continue;
				made.enabled = false;
				Destroy(made.gameObject);
			}
		}

		internal void Register(FaceCueAdventureCreatorBridge bridge)
		{
			if (bridge == null) return;
			if (!_bridges.Contains(bridge)) _bridges.Add(bridge);
			_bridgeByObject.Clear();
			bridge.AttachTo(this);
		}

		internal void Unregister(FaceCueAdventureCreatorBridge bridge)
		{
			if (!_bridges.Remove(bridge)) return;
			_bridgeByObject.Clear();
			for (int i = 0; i < _tracks.Count; i++) _tracks[i].Bridges.Remove(bridge);
			_expressionPlayer?.Forget(bridge);
		}



		private void OnCharacterSetExpression(AC.Char character, Expression expression)
		{
			if (Active != this) return;
			_expressionPlayer.OnExpression(BridgeFor(character), expression);
		}


		private void Update()
		{
			if (_expressionPlayer != null && _expressionPlayer.Fading) _expressionPlayer.Step();
			UpdateActionEffects();
		}

		internal FaceCueAdventureCreatorExpressionOwner OwnerFor(FaceCueAdventureCreatorBridge bridge)
			=> bridge.ExpressionsOverride == FaceCueAdventureCreatorBridge.ExpressionOwnerChoice.Inherit
				? _expressions
				: (FaceCueAdventureCreatorExpressionOwner)((int)bridge.ExpressionsOverride - 1);

		internal FaceCueAdventureCreatorExpressionPreference PreferenceFor(FaceCueAdventureCreatorBridge bridge)
			=> bridge.ExpressionPreferenceOverride == FaceCueAdventureCreatorBridge.ExpressionPreferenceChoice.Inherit
				? _expressionPreference
				: (FaceCueAdventureCreatorExpressionPreference)((int)bridge.ExpressionPreferenceOverride - 1);

		internal FaceCueAdventureCreatorLineTiming TimingFor(FaceCueAdventureCreatorBridge bridge)
			=> bridge.LineTimingOverride == FaceCueAdventureCreatorBridge.LineTimingChoice.Inherit
				? _lineTiming
				: (FaceCueAdventureCreatorLineTiming)((int)bridge.LineTimingOverride - 1);

		private void FindBridges()
		{

#if UNITY_6000_6_OR_NEWER
			var found = FindObjectsByType<FaceCueAdventureCreatorBridge>();
#elif UNITY_2023_1_OR_NEWER
			var found = FindObjectsByType<FaceCueAdventureCreatorBridge>(FindObjectsSortMode.None);
#else
			var found = FindObjectsOfType<FaceCueAdventureCreatorBridge>();
#endif
			for (int i = 0; i < found.Length; i++)
				if (found[i].isActiveAndEnabled) Register(found[i]);
		}





		/// <inheritdoc/>
		protected override bool TryGetToolVoiceLanguage(out string language)
		{
			language = "";
			if (KickStarter.speechManager == null || KickStarter.runtimeLanguages == null || Options.optionsData == null) return false;
			int voice = Options.GetVoiceLanguage();
			if (voice > 0) language = Options.GetVoiceLanguageName() ?? "";
			return true;
		}

		/// <inheritdoc/>
		protected override bool GetToolTranslations(List<string> translations)
		{
			SpeechManager speech = KickStarter.speechManager;
			if (speech == null) return false;

			if (!speech.translateAudio) return true;
			List<Language> languages = KickStarter.runtimeLanguages != null ? KickStarter.runtimeLanguages.Languages : speech.Languages;
			if (languages == null) return false;
			for (int i = 1; i < languages.Count; i++)
				if (languages[i] != null && !string.IsNullOrEmpty(languages[i].name)) translations.Add(languages[i].name);
			return true;
		}


		private void OnChangeLanguage(int language)
		{
			if (Active == this) RefreshVoiceLanguage();
		}



		private void FollowLineLanguage(Speech speech)
		{
			if (!SetsVoiceLanguage) return;
			if (PlaysOriginalInstead(speech))
			{
				_lineInOriginal = speech;
				ApplyVoiceLanguage("");
				return;
			}
			RefreshVoiceLanguage();
		}


		private bool PlaysOriginalInstead(Speech speech)
		{
			SpeechManager manager = KickStarter.speechManager;
			if (manager == null || !manager.translateAudio || !manager.fallbackAudio || !speech.hasAudio) return false;
			int language = Options.GetVoiceLanguage();
			int lineID = speech.LineID;
			if (language <= 0 || lineID < 0) return false;
			if (manager.referenceSpeechFiles != ReferenceSpeechFiles.ByNamingConvention
			    && manager.referenceSpeechFiles != ReferenceSpeechFiles.ByDirectReference) return false;

			AC.Char speaker = speech.speaker;
			var key = (lineID, language, speaker != null ? speaker.GetInstanceKey() : 0);
			if (!_translationRecorded.TryGetValue(key, out bool recorded))
			{
				recorded = TranslationRecorded(manager, lineID, language, speaker);
				_translationRecorded[key] = recorded;
			}
			return !recorded;
		}

		internal static bool TranslationRecorded(SpeechManager manager, int lineID, int language, AC.Char speaker)
		{
			if (manager.referenceSpeechFiles == ReferenceSpeechFiles.ByDirectReference)
			{
				SpeechLine line = manager.GetLine(lineID);
				return line != null && line.customTranslationAudioClips != null
				       && line.customTranslationAudioClips.Count >= language
				       && line.customTranslationAudioClips[language - 1] != null;
			}

			List<Language> languages = KickStarter.runtimeLanguages != null ? KickStarter.runtimeLanguages.Languages : manager.Languages;
			if (languages == null || language >= languages.Count || languages[language] == null) return false;
			string path = manager.GetAutoAssetPathAndName(lineID, speaker, languages[language].name, false);
			return !string.IsNullOrEmpty(path) && Resources.Load<AudioClip>(path) != null;
		}



		private void OnStartSpeech(Speech speech)
		{
			if (speech == null || Active != this) return;
			FollowLineLanguage(speech);

			AC.Char speakerCharacter = speech.speaker;
			FaceCueAdventureCreatorBridge speakerBridge = BridgeFor(speakerCharacter);
			if (speakerBridge != null && speech.hasAudio)
			{
				if (speakerBridge.FollowSharedVoiceSources) FollowSpeechAudio(speech, speakerBridge, speakerCharacter.speechAudioSource);
				else AdventureCreatorRuntimeChecks.WarnVoiceAwayOnce(speakerBridge, speakerCharacter.speechAudioSource, speech.LineID);
			}

			_walk.Clear();
			_nextOwners.Clear();
			bool fromAction = AdventureCreatorLookAhead.FindPlaying(speech, out ActionList list, out int index);
			BindActionLine(speech, fromAction ? list : null);
			Track track = ConversationFor(speech, fromAction ? list : null);
			CleanShown(speech, track);

			_expressionPlayer.BeginLine(speech, speakerBridge);
			if (track == null)
			{
				StartBark(speech, speakerCharacter, speakerBridge);
				return;
			}

			DialogueCharacterRef speakerRef = ReferenceFor(speakerCharacter, speakerBridge);
			AddSpeaker(track, speakerCharacter, speakerRef);

			track.Changes.Rejoin(speakerRef);
			Raise(track, speakerBridge);

			if (fromAction) _walk.Walk(list.actions, index);
			if (_lookAhead > 0)
			{
				IReadOnlyList<AdventureCreatorLookAhead.NextLine> next = _walk.Found;
				for (int n = 0; n < next.Count; n++)
				{
					FaceCueAdventureCreatorBridge owner = BridgeFor(next[n].Speaker);
					_nextOwners.Add(owner);
					Raise(track, owner);
				}
			}

			bool addressKnown = WhomFor(track, speakerCharacter, out DialogueCharacterRef addresseeRef,
				out FaceCueAdventureCreatorBridge addresseeBridge);
			if (addressKnown) track.Changes.Rejoin(addresseeRef);
			Raise(track, addresseeBridge);

			bool menuNext = _walk.MenuNext;
			DialogueCharacterRef chooserRef = default;
			FaceCueAdventureCreatorBridge chooserBridge = null;
			if (menuNext)
			{
				chooserRef = PlayerReferenceFor(out chooserBridge);
				track.Changes.Rejoin(chooserRef);
				Raise(track, chooserBridge);
			}

			DropRemovedBridges(track);

			var closed = new DialogueResponseMenu { State = DialogueMenuState.Closed };
			for (int i = 0; i < track.Bridges.Count; i++)
			{
				FaceCueAdventureCreatorBridge bridge = track.Bridges[i];
				bool speaks = bridge == speakerBridge;
				bool addressed = addressKnown && bridge == addresseeBridge;

				DialogueConversationBuilder builder = bridge.BeginLine(track);
				builder.Begin(track.Id, DialogueLineKind.Conversation);
				if (TakesPart(track, bridge)) builder.Participating = DialogueYesNo.Yes;

				builder.Speaking = speaks ? DialogueYesNo.Yes : DialogueYesNo.No;
				if (addressKnown) builder.Addressed = addressed ? DialogueYesNo.Yes : DialogueYesNo.No;
				AddParticipants(builder, track);
				builder.AddLineSpeaker(speakerRef);
				if (speaks)
				{
					if (addressKnown) builder.AddAddressee(addresseeRef);
					if (menuNext) builder.AddAwaitingFrom(chooserRef);
					builder.Voicing = speech.hasAudio ? DialogueVoicing.Voiced : DialogueVoicing.Silent;
				}
				if (menuNext && bridge == chooserBridge)
				{
					builder.ExpectedToAnswer = DialogueYesNo.Yes;
					builder.AddAwaitedBy(speakerRef);
				}
				AddNextLines(builder, bridge);
				builder.Menu = closed;
				bridge.EndLine(track, speaks || addressed);
			}
			track.LastSpeaker = speakerRef;
			_lastSpeaker = speakerRef;
			WatchLineVoice(track, speakerBridge);
		}

		private void OnStopSpeech(Speech speech)
		{
			if (speech == null || Active != this) return;
			ReleaseSpeechAudio(speech);
			EndActionLine(speech);
			_expressionPlayer.EndLine(BridgeFor(speech.speaker), speech);
			if (ReferenceEquals(speech, _lineInOriginal))
			{
				_lineInOriginal = null;
				RefreshVoiceLanguage();
			}
			for (int i = _tracks.Count - 1; i >= 0; i--)
			{
				Track track = _tracks[i];
				if ((track.Kind == TrackKind.Bark || track.Kind == TrackKind.List) && ReferenceEquals(track.Speech, speech))
					EndTrack(track);
			}
			EndSpanIfBackToNormal();
		}



		private void EndSpanIfBackToNormal()
		{
			if (_conversation != null && _conversation.Kind == TrackKind.Span && !OutOfNormalPlay()) EndTrack(_conversation);
		}




		private Track ConversationFor(Speech speech, ActionList list)
		{
			if (_conversation != null && _conversation.Kind == TrackKind.Marked) return _conversation;
			if (OutOfNormalPlay())
			{
				if (!_cutscenesAreConversations || (speech.isBackground && !_backgroundLinesJoinCutscenes)) return null;
				return _conversation ?? (_conversation = StartSpan());
			}
			return _gameplayListsAreConversations ? ListConversationFor(speech, list) : null;
		}


		private Track ListConversationFor(Speech speech, ActionList list)
		{
			Track track;
			if (list == null)
			{
				track = StartTrack(TrackKind.List,
					DialogueConversationId.FromTool(Prefix, "line:" + (++_listCount).ToString(CultureInfo.InvariantCulture)));
				track.Speech = speech;
				return _lastListTrack = track;
			}
			for (int i = 0; i < _tracks.Count; i++)
				if (_tracks[i].Kind == TrackKind.List && _tracks[i].Lists.Contains(list)) return _lastListTrack = _tracks[i];
			track = StartTrack(TrackKind.List,
				DialogueConversationId.FromTool(Prefix, "list:" + (++_listCount).ToString(CultureInfo.InvariantCulture)));
			track.Lists.Add(list);
			return _lastListTrack = track;
		}


		private void OnBeginActionList(ActionList child, ActionListAsset asset, int startingIndex, bool isSkipping)
		{
			if (child == null || Active != this) return;
			for (int i = 0; i < _tracks.Count; i++)
			{
				Track track = _tracks[i];
				if (track.Kind != TrackKind.List || track.Lists.Contains(child)) continue;
				for (int l = 0; l < track.Lists.Count; l++)
				{
					if (!AdventureCreatorLookAhead.Starts(track.Lists[l], child, asset)) continue;
					track.Lists.Add(child);
					return;
				}
			}
		}


		private void OnEndActionList(ActionList list, ActionListAsset asset, bool isSkipping)
		{
			if (list == null || Active != this) return;
			EndActionListLines(list);
			for (int i = _tracks.Count - 1; i >= 0; i--)
			{
				Track track = _tracks[i];
				if (track.Kind == TrackKind.List && track.Lists.Remove(list) && track.Lists.Count == 0) EndTrack(track);
			}
		}

		private Track StartSpan() =>
			StartTrack(TrackKind.Span,
				DialogueConversationId.FromTool(Prefix, "span:" + (++_spanCount).ToString(CultureInfo.InvariantCulture)));

		private static bool OutOfNormalPlay() =>
			KickStarter.stateHandler != null && KickStarter.stateHandler.gameState != GameState.Normal;


		private bool WhomFor(Track track, AC.Char speaker, out DialogueCharacterRef addressee,
			out FaceCueAdventureCreatorBridge addresseeBridge)
		{
			addressee = default;
			addresseeBridge = null;
			if (!_twoPersonConversations || speaker == null) return false;

			if (track.Speakers.Count == 2)
			{
				AC.Char other = track.Speakers[0] == speaker ? track.Speakers[1] : track.Speakers[0];
				addresseeBridge = BridgeFor(other);
				addressee = ReferenceFor(other, addresseeBridge);
				return !addressee.IsEmpty;
			}
			if (track.Speakers.Count == 1 && _soleSpeakerTalksToPlayer && !speaker.IsPlayer)
			{
				addressee = PlayerReferenceFor(out addresseeBridge);
				return !addressee.IsEmpty;
			}
			return false;
		}

		private void AddNextLines(DialogueConversationBuilder builder, FaceCueAdventureCreatorBridge bridge)
		{
			if (_lookAhead == 0) return;
			IReadOnlyList<AdventureCreatorLookAhead.NextLine> next = _walk.Found;
			for (int n = 0; n < next.Count && n < _nextOwners.Count; n++)
			{
				if (_nextOwners[n] != bridge) continue;
				builder.AddNextLine(new DialogueNextLine
				{
					ClipName = ClipNameFor(next[n].Action, next[n].Speaker),
					Certainty = next[n].Certainty,
					When = next[n].When,
				});
			}
		}



		private string ClipNameFor(ActionSpeech action, AC.Char speaker)
		{
			SpeechManager speech = KickStarter.speechManager;
			if (action == null || action.lineID < 0 || speech == null) return null;
			int language = Options.GetVoiceLanguage();
			long key = ((long)action.lineID << 16) | (uint)(language & 0xFFFF);
			if (_clipNames.TryGetValue(key, out string kept)) return kept;

			string name = null;
			SpeechLine line = speech.GetLine(action.lineID);
			if (line != null)
			{
				switch (speech.referenceSpeechFiles)
				{
					case ReferenceSpeechFiles.ByDirectReference:
						AudioClip clip = language <= 0
							? line.customAudioClip
							: line.customTranslationAudioClips != null && line.customTranslationAudioClips.Count >= language
								? line.customTranslationAudioClips[language - 1]
								: null;

						if (clip == null && language > 0 && speech.fallbackAudio) clip = line.customAudioClip;
						name = clip != null ? clip.name : null;
						break;
					case ReferenceSpeechFiles.ByAddressable:
						break;
					default:
						name = line.SeparatePlayerAudio() && speaker is Player player ? line.GetFilename(player.name) : line.GetFilename();
						break;
				}
			}
			_clipNames[key] = name;
			return name;
		}


		private void CleanShown(Speech speech, Track track)
		{
			if (!_cleanShownText) return;
			AdventureCreatorSubtitles.Clean(speech, new FaceCueDisplayLine
			{
				Kind = track != null ? DisplayTextKind.Subtitle : DisplayTextKind.Bark,
				Conversation = track != null ? track.Id : default,
				Options = new TagStripOptions { AlsoKeep = _keepTags },
			});
		}



		private void StartBark(Speech speech, AC.Char speaker, FaceCueAdventureCreatorBridge speakerBridge)
		{
			if (speakerBridge == null) return;
			string count = (++_barkCount).ToString(CultureInfo.InvariantCulture);
			Track track = StartTrack(TrackKind.Bark, DialogueConversationId.FromTool(Prefix,
				"bark:" + speech.LineID.ToString(CultureInfo.InvariantCulture) + ":" + count));
			track.Speech = speech;
			DialogueCharacterRef speakerRef = ReferenceFor(speaker, speakerBridge);
			AddSpeaker(track, speaker, speakerRef);
			track.Bridges.Add(speakerBridge);

			DialogueConversationBuilder builder = speakerBridge.BeginLine(track);
			builder.Begin(track.Id, DialogueLineKind.Bark);
			builder.Speaking = DialogueYesNo.Yes;
			builder.AddLineSpeaker(speakerRef);
			builder.Voicing = speech.hasAudio ? DialogueVoicing.Voiced : DialogueVoicing.Silent;
			speakerBridge.EndLine(track, true);
			WatchLineVoice(track, speakerBridge);
		}



		private void OnStartConversation(Conversation conversation)
		{
			if (conversation == null || Active != this) return;


			Track track = _conversation;
			if (track == null && OutOfNormalPlay() && _cutscenesAreConversations) track = _conversation = StartSpan();
			if (track == null && !OutOfNormalPlay() && _gameplayListsAreConversations && _lastListTrack != null
			    && _tracks.Contains(_lastListTrack))
				track = _lastListTrack;
			if (track == null) track = StartTrack(TrackKind.Menu, default);
			_menuTrack = track;

			DialogueCharacterRef chooser = PlayerReferenceFor(out FaceCueAdventureCreatorBridge chooserBridge);
			Raise(track, chooserBridge);
			var menu = new DialogueResponseMenu
			{
				State = DialogueMenuState.Open,
				Following = !track.LastSpeaker.IsEmpty ? track.LastSpeaker : _lastSpeaker,
				Chooser = chooser,
				TimeoutSeconds = conversation.isTimed && conversation.timer > 0f ? conversation.timer : (float?)null,

				TimeoutClock = DialogueClock.GameTime,
			};
			ApplyMenu(track, menu);
		}

		private void OnClickConversation(Conversation conversation, int optionId)
		{
			if (Active == this) CloseMenu();
		}

		private void OnEndConversation(Conversation conversation)
		{
			if (Active != this) return;
			CloseMenu();
			EndSpanIfBackToNormal();
		}

		private void CloseMenu()
		{
			Track track = _menuTrack;
			_menuTrack = null;
			if (track == null || !_tracks.Contains(track)) return;
			if (track.Kind == TrackKind.Menu)
			{
				EndTrack(track);
				return;
			}
			ApplyMenu(track, new DialogueResponseMenu { State = DialogueMenuState.Closed });
		}


		private void ApplyMenu(Track track, DialogueResponseMenu menu)
		{
			for (int i = 0; i < track.Bridges.Count; i++)
			{
				FaceCueAdventureCreatorBridge bridge = track.Bridges[i];
				if (bridge.IsIn(track))
				{
					bridge.Rebuild(track, menu);
					continue;
				}
				DialogueConversationBuilder builder = bridge.BeginLine(track);
				builder.Begin(track.Id, DialogueLineKind.Conversation);
				if (TakesPart(track, bridge)) builder.Participating = DialogueYesNo.Yes;
				AddParticipants(builder, track);
				builder.AddLineSpeaker(track.LastSpeaker);
				builder.Menu = menu;
				bridge.EndLine(track, false);
			}
		}




		private void OnEnterGameState(GameState state)
		{
			if (Active != this || state != GameState.Normal) return;
			if (_conversation != null && _conversation.Kind == TrackKind.Span) EndTrack(_conversation);
		}

		private Track StartTrack(TrackKind kind, DialogueConversationId id)
		{
			Track track;
			if (_spareTracks.Count > 0)
			{
				int last = _spareTracks.Count - 1;
				track = _spareTracks[last];
				_spareTracks.RemoveAt(last);
			}
			else
			{
				track = new Track();
			}
			track.Kind = kind;
			track.Id = id;
			_tracks.Add(track);
			return track;
		}

		private void EndTrack(Track track)
		{
			if (!_tracks.Remove(track)) return;
			StopWatchingLineVoice(track);
			for (int i = 0; i < track.Bridges.Count; i++)
				if (track.Bridges[i] != null) track.Bridges[i].Leave(track);
			if (_conversation == track) _conversation = null;
			if (_menuTrack == track) _menuTrack = null;
			if (_lastListTrack == track) _lastListTrack = null;
			track.Lists.Clear();
			track.Id = default;
			track.Speech = null;
			track.LastSpeaker = default;
			track.Speakers.Clear();
			track.SpeakerRefs.Clear();
			track.Bridges.Clear();
			track.Changes.Clear();
			_spareTracks.Add(track);
		}


		private static void Raise(Track track, FaceCueAdventureCreatorBridge bridge)
		{
			if (bridge == null || track.Bridges.Contains(bridge)) return;
			if (track.Changes.RemovedCount > 0 && track.Changes.IsRemoved(BridgeReference(bridge))) return;
			track.Bridges.Add(bridge);
		}


		private static void DropRemovedBridges(Track track)
		{
			if (track.Changes.RemovedCount == 0) return;
			for (int i = track.Bridges.Count - 1; i >= 0; i--)
			{
				FaceCueAdventureCreatorBridge bridge = track.Bridges[i];
				if (!track.Changes.IsRemoved(BridgeReference(bridge))) continue;
				track.Bridges.RemoveAt(i);
				bridge.Leave(track);
			}
		}

		private static bool TakesPart(Track track, FaceCueAdventureCreatorBridge bridge)
		{
			if (track.Speakers.Contains(bridge.AdventureCreatorCharacter)) return true;
			for (int i = 0; i < track.Changes.AddedCount; i++)
				if (ReferenceEquals(track.Changes.GetAddedBridge(i), bridge)) return true;
			return false;
		}

		private static void AddSpeaker(Track track, AC.Char speaker, in DialogueCharacterRef reference)
		{
			if (speaker == null || track.Speakers.Contains(speaker)) return;
			track.Speakers.Add(speaker);
			track.SpeakerRefs.Add(reference);
		}



		private static void AddParticipants(DialogueConversationBuilder builder, Track track)
		{
			for (int i = 0; i < track.SpeakerRefs.Count; i++)
				if (!track.Changes.IsRemoved(track.SpeakerRefs[i])) builder.AddParticipant(track.SpeakerRefs[i]);
			track.Changes.AddTo(builder);
		}





		private Track ConversationOfList(ActionList list, bool start)
		{
			if (_conversation != null && _conversation.Kind == TrackKind.Marked) return _conversation;
			if (OutOfNormalPlay())
			{
				if (!_cutscenesAreConversations) return null;
				return _conversation ?? (start ? _conversation = StartSpan() : null);
			}
			if (!_gameplayListsAreConversations || list == null) return null;
			for (int i = 0; i < _tracks.Count; i++)
				if (_tracks[i].Kind == TrackKind.List && _tracks[i].Lists.Contains(list)) return _tracks[i];
			if (!start || !list.AreActionsRunning()) return null;
			Track track = StartTrack(TrackKind.List,
				DialogueConversationId.FromTool(Prefix, "list:" + (++_listCount).ToString(CultureInfo.InvariantCulture)));
			track.Lists.Add(list);
			return _lastListTrack = track;
		}

		private void AddToConversation(ActionList list, Transform participant)
		{
			if (participant == null) return;
			Track track = ConversationOfList(list, true);
			if (track == null)
			{
				WarnNoConversationForParticipant(participant, true, "Adventure Creator");
				return;
			}
			DialogueCharacterRef reference = ParticipantReference(participant, out FaceCueAdventureCreatorBridge bridge);
			if (reference.IsEmpty || !track.Changes.Add(reference, bridge)) return;
			Raise(track, bridge);


			DialogueConversationBuilder peer = null;
			for (int i = 0; i < track.Bridges.Count; i++)
			{
				FaceCueAdventureCreatorBridge held = track.Bridges[i];
				DialogueConversationBuilder line = held != bridge ? held.BuilderFor(track) : null;
				if (line == null) continue;
				line.AddParticipant(reference);
				held.Rebuild(track);
				peer ??= line;
			}
			if (peer == null || bridge == null || bridge.IsIn(track)) return;
			bridge.BeginLine(track).BeginListener(peer);
			bridge.EndLine(track, false);
		}

		private void RemoveFromConversation(ActionList list, Transform participant)
		{
			if (participant == null) return;
			Track track = ConversationOfList(list, false);
			if (track == null)
			{
				WarnNoConversationForParticipant(participant, false, "Adventure Creator");
				return;
			}
			DialogueCharacterRef reference = ParticipantReference(participant, out FaceCueAdventureCreatorBridge bridge);
			if (reference.IsEmpty || !track.Changes.Remove(reference)) return;

			for (int i = 0; i < track.Bridges.Count; i++)
			{
				DialogueConversationBuilder told = track.Bridges[i].BuilderFor(track);
				if (told != null && told.NamesInLine(reference)) return;
			}
			if (bridge != null && track.Bridges.Remove(bridge)) bridge.Leave(track);
			for (int i = 0; i < track.Bridges.Count; i++)
			{
				FaceCueAdventureCreatorBridge held = track.Bridges[i];
				DialogueConversationBuilder line = held.BuilderFor(track);
				if (line != null && line.RemoveParticipant(reference)) held.Rebuild(track);
			}
		}


		private static DialogueCharacterRef ParticipantReference(Transform participant, out FaceCueAdventureCreatorBridge bridge)
		{
			bridge = participant.GetComponentInParent<FaceCueAdventureCreatorBridge>();
			if (bridge == null) bridge = participant.GetComponentInChildren<FaceCueAdventureCreatorBridge>();
			return bridge != null ? BridgeReference(bridge) : DialogueCharacterRef.Resolve(participant.gameObject);
		}

		private static DialogueCharacterRef BridgeReference(FaceCueAdventureCreatorBridge bridge) =>
			bridge.Character != null
				? DialogueCharacterRef.Resolve(bridge.Character, bridge.transform)
				: DialogueCharacterRef.Resolve(bridge.gameObject);




		private FaceCueAdventureCreatorBridge BridgeFor(AC.Char character)
		{
			if (character == null) return null;
			Transform target = character.transform;
			if (_bridgeByObject.TryGetValue(target, out FaceCueAdventureCreatorBridge kept) && kept != null && kept.isActiveAndEnabled)
				return kept;
			FaceCueAdventureCreatorBridge found = target.GetComponent<FaceCueAdventureCreatorBridge>();
			if (found == null) found = target.GetComponentInParent<FaceCueAdventureCreatorBridge>();
			if (found == null) found = target.GetComponentInChildren<FaceCueAdventureCreatorBridge>();
			if (found != null && (!found.isActiveAndEnabled || !_bridges.Contains(found))) found = null;
			_bridgeByObject[target] = found;
			return found;
		}


		private static DialogueCharacterRef ReferenceFor(AC.Char character, FaceCueAdventureCreatorBridge bridge)
		{
			if (character == null) return default;
			string name = character.GetName(Options.GetLanguage());
			if (bridge != null) return DialogueCharacterRef.Resolve(bridge.Character, character.transform, name);
			return DialogueCharacterRef.Resolve(character.gameObject, name);
		}



		private DialogueCharacterRef PlayerReferenceFor(out FaceCueAdventureCreatorBridge bridge)
		{
			Player player = KickStarter.player;
			if (player != null)
			{
				bridge = BridgeFor(player);
				if (bridge != null || _playerReference == FaceCueAdventureCreatorPlayerReference.PreferAdventureCreatorPlayer)
					return ReferenceFor(player, bridge);
			}
			bridge = null;
			return PlayerReference;
		}
	}
}
#endif
