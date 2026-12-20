// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_ARTICY_IMPORTER
using System.Collections.Generic;
using Articy.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	/// <summary>
	/// What tells FaceCue that the player is about to choose the next line of an articy:draft dialogue.
	/// </summary>
	/// <seealso cref="FaceCueArticyIntegrationManager.ChoicesAre"/>
	public enum FaceCueArticyChoices
	{
		/// <summary>A line that can come next carries Menu Text, the text articy:draft gives a choice button.</summary>
		LinesWithMenuText = 0,

		/// <summary>More than one line can come next.</summary>
		SeveralBranches = 1,

		/// <summary>
		/// Only <see cref="FaceCueArticyIntegrationManager.OpenMenu"/> and
		/// <see cref="FaceCueArticyIntegrationManager.CloseMenu"/> say when the choices are shown.
		/// </summary>
		SetByCode = 2,
	}

	/// <summary>
	/// Who stands for the player, when the player's character has no FaceCue Articy Bridge.
	/// </summary>
	/// <seealso cref="FaceCueArticyIntegrationManager.PlayerReferenceMode"/>
	public enum FaceCueArticyPlayerReference
	{
		/// <summary>The object whose Articy Reference names the player's entity, otherwise the Player Stand-In.</summary>
		[InspectorName("Prefer Articy Reference")]
		PreferArticyReference = 0,

		/// <summary>Always the Player Stand-In.</summary>
		[InspectorName("Prefer Stand-In")]
		PreferStandIn = 1,
	}

	/// <summary>
	/// Follows every articy:draft flow player in the scene and tells each character's <see cref="FaceCueArticyBridge"/> its
	/// part in the conversation: who speaks, whom a line is for, which lines may come next and when the player is choosing.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Add it once, to the scene that runs articy:draft's flow players. When the game runs without one, the first bridge makes
	/// one with the default settings and says so in the console. One added to the scene takes over from it.
	/// </para>
	/// <para>
	/// It follows every flow player in the loaded scenes, switched off or not, and those a scene loaded later brings, or only
	/// those in <see cref="FlowPlayers"/>. A flow player your code creates later is followed once it is passed to
	/// <see cref="AddFlowPlayer"/>. It listens beside your own callbacks and changes nothing in the flow.
	/// </para>
	/// <para>
	/// A conversation's participants are every character its dialogue has lines for. Every character in the conversation is
	/// told them, in its facts' <see cref="DialogueConversation.Participants"/>. Add or remove one yourself with
	/// <see cref="AddParticipant(ArticyFlowPlayer, FaceCueCharacter)"/> and
	/// <see cref="RemoveParticipant(ArticyFlowPlayer, FaceCueCharacter)"/>.
	/// </para>
	/// <para>
	/// articy:draft never says that a conversation is over. A conversation ends once the voice of a line with no line after it
	/// ends, when its flow player is disabled or starts somewhere else, or when you call <see cref="EndConversation"/>.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueArticyBridge"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Articy Integration Manager")]
	[DisallowMultipleComponent]
	[FaceCueVoiceLanguageTool(ToolName, 9)]
	public partial class FaceCueArticyIntegrationManager : FaceCueDialogueToolManager
	{

		private const string Prefix = "articy";

		internal const string ToolName = "articy:draft";


		private const int MinLookAhead = 0;
		private const int DefaultLookAhead = 1;
		private const int MaxLookAhead = 4;

		[Tooltip("The articy:draft entity that stands for the player.\n\n" +
		         "Its lines are the player's, and a line spoken to it is spoken to the player, so the characters listening turn " +
		         "to the Player Stand-In. Leave it empty when the player has no entity in articy:draft.")]
		[SerializeField] private ArticyRef _playerEntity = new ArticyRef();

		[Tooltip("Who stands for the player in a conversation when the player's character has no FaceCue Articy Bridge.\n\n" +
		         "Prefer Articy Reference: the object whose Articy Reference names the Player Entity, otherwise the Player " +
		         "Stand-In.\n" +
		         "Prefer Stand-In: always the Player Stand-In. Better in first person, where the player is the camera.")]
		[SerializeField] private FaceCueArticyPlayerReference _playerReference = FaceCueArticyPlayerReference.PreferArticyReference;

		[Tooltip("The articy:draft flow players FaceCue follows.\n\n" +
		         "Leave it empty to follow every flow player in the loaded scenes, switched off or not, and those a scene loaded " +
		         "later brings. A flow player your scripts create later is followed once they add it.")]
		[SerializeField] private List<ArticyFlowPlayer> _flowPlayers = new List<ArticyFlowPlayer>();

		[Tooltip("Flow players whose lines are barks: one-off lines outside a conversation, such as a remark in passing.\n\n" +
		         "Each of their lines stands on its own. A flow player listed here is followed even when Flow Players leaves " +
		         "it out.")]
		[SerializeField] private List<ArticyFlowPlayer> _barkFlowPlayers = new List<ArticyFlowPlayer>();

		[Tooltip("What tells FaceCue that the player is about to choose the next line. The character who spoke then waits " +
		         "for the player's answer, once its line has been spoken.\n\n" +
		         "Lines With Menu Text: a line that can come next carries Menu Text, the text articy:draft gives a choice " +
		         "button.\n" +
		         "Several Branches: more than one line can come next.\n" +
		         "Set By Code: only your scripts say when the choices are shown.")]
		[SerializeField] private FaceCueArticyChoices _choicesAre = FaceCueArticyChoices.LinesWithMenuText;

		[Tooltip("How far ahead in the conversation the characters are told which lines may come.\n\n" +
		         "Lower: only the lines that can come straight after this one.\n" +
		         "Higher: lines further along each branch too, which may never play.\n" +
		         "Off: no line is named ahead.")]
		[Range(MinLookAhead, MaxLookAhead)]
		[SerializeField] private int _lookAhead = DefaultLookAhead;

		[Tooltip("When a dialogue has lines for exactly two characters, each one's lines count as spoken to the other, so " +
		         "the one listening turns to the one speaking.\n\n" +
		         "articy:draft never says whom a line is for, so off, nobody is told they are spoken to.")]
		[SerializeField] private bool _twoPersonConversations = true;

		[Tooltip("When a dialogue has lines for only one character, its lines count as spoken to the player.")]
		[SerializeField] private bool _soleSpeakerTalksToPlayer;

		[Tooltip("Tells the speakers their line is no longer voiced once its voice ends or is cut short, while its text " +
		         "is still shown.\n\n" +
		         "Off, a line with a voice counts as voiced until the next line starts.")]
		[SerializeField] private bool _silentOnceVoiceEnds;

		[Tooltip("How long a voiced line's voice has to start, in seconds. A voice that hasn't started by then is taken as one " +
		         "FaceCue can't hear, played somewhere else or not at all, and the line counts as spoken: its choices show, and a " +
		         "last line ends its conversation.\n\n" +
		         "Raise it when your game loads a line's voice before playing it.")]
		[Range(0f, 5f)]
		[SerializeField] private float _voiceStartWait = DefaultVoiceStartWait;

		[Tooltip("Takes FaceCue's tags out of the text articy:draft's Loca Caretakers show the player, rich text kept.\n\n" +
		         "Text your own scripts show is left as it is. Off, FaceCue leaves the caretakers' text exactly as it is.")]
		[SerializeField] private bool _cleanShownText = true;

		[Tooltip("Tags that stay in the text the player reads, such as the tags of a text-animation asset.\n\n" +
		         "FaceCue's own tags and any other tag that isn't rich text are taken out of the text before it is shown.")]
		[SerializeField] private string[] _keepTags = System.Array.Empty<string>();

		private static readonly List<FaceCueArticyIntegrationManager> _enabled = new List<FaceCueArticyIntegrationManager>();

		private bool _started;
		private readonly List<FaceCueArticyBridge> _bridges = new List<FaceCueArticyBridge>();
		private readonly Dictionary<ulong, FaceCueArticyBridge> _bridgeByEntity = new Dictionary<ulong, FaceCueArticyBridge>();
		private readonly Dictionary<ulong, ArticyReference> _sceneTags = new Dictionary<ulong, ArticyReference>();
		private bool _sceneTagsRead;
		private readonly List<ArticyFlowTrack> _tracks = new List<ArticyFlowTrack>();
		private readonly ArticyFlowReader _reader = new ArticyFlowReader();
		private System.Action<SpeakerContext> _onVoiceStarted;
		private System.Action<SpeakerContext> _onVoiceStopped;
		private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> _onSceneLoaded;

		/// <summary>
		/// The Integration Manager answering the flow players: the first enabled one in the scene, otherwise the one a bridge
		/// added. Null when none is enabled.
		/// </summary>
		public static FaceCueArticyIntegrationManager Active
		{
			get
			{
				FaceCueArticyIntegrationManager made = null;
				for (int i = 0; i < _enabled.Count; i++)
				{
					FaceCueArticyIntegrationManager manager = _enabled[i];
					if (manager == null) continue;
					if (!manager.MadeAtRuntime) return manager;
					if (made == null) made = manager;
				}
				return made;
			}
		}

		/// <summary>
		/// The articy:draft entity that stands for the player: its lines are the player's, and a line spoken to it is spoken
		/// to the player.
		/// </summary>
		/// <remarks>
		/// The player is the <see cref="FaceCueDialogueToolManager.PlayerStandIn"/>, or the FaceCue character whose bridge
		/// names this entity. Read when a line starts.
		/// </remarks>
		public ArticyRef PlayerEntity
		{
			get => _playerEntity;
			set
			{
				_playerEntity = value;
				ForgetBridgeLookups();
			}
		}

		/// <summary>
		/// Who stands for the player, when the player's character has no FaceCue Articy Bridge.
		/// </summary>
		/// <remarks>Read when a line starts.</remarks>
		public FaceCueArticyPlayerReference PlayerReferenceMode
		{
			get => _playerReference;
			set => _playerReference = value;
		}

		/// <summary>
		/// The flow players followed from the start, or empty to follow every flow player in the loaded scenes.
		/// </summary>
		/// <remarks>
		/// Read when the manager starts and when it is enabled again. While it is empty, the flow players a scene loaded later
		/// brings are followed too, and switched-off ones are followed from the start. To follow a flow player your code creates
		/// while the game runs, call <see cref="AddFlowPlayer"/>.
		/// </remarks>
		public IReadOnlyList<ArticyFlowPlayer> FlowPlayers => _flowPlayers;

		/// <summary>What tells FaceCue that the player is about to choose the next line.</summary>
		/// <remarks>
		/// Read when a flow player pauses on a line, and again when its branches change. The choices count as shown once the
		/// line before them has been spoken, or straight away for a line with no voice. <see cref="OpenMenu"/> and
		/// <see cref="CloseMenu"/> say otherwise for the line they are called on.
		/// </remarks>
		public FaceCueArticyChoices ChoicesAre
		{
			get => _choicesAre;
			set => _choicesAre = value;
		}

		/// <summary>
		/// How many lines ahead the characters are told which lines may come, from 0 (off) to 4.
		/// </summary>
		/// <remarks>
		/// 1 names the lines that can come straight after the current one, as articy:draft has evaluated them. Each step past
		/// 1 follows the flow's connections one line further without evaluating their conditions, so those lines may never
		/// play. Lines past the first are for a game's own use: FaceCue preloads only the lines that are certain or one of
		/// several. 0 names none. A value outside the range is clamped.
		/// </remarks>
		public int LookAhead
		{
			get => _lookAhead;
			set => _lookAhead = Mathf.Clamp(value, MinLookAhead, MaxLookAhead);
		}

		/// <summary>
		/// Whether, in a dialogue with lines for exactly two characters, each one's lines count as spoken to the other.
		/// </summary>
		/// <remarks>
		/// Read when a line starts. In a dialogue with lines for three characters or more, whom a line is for stays unknown.
		/// </remarks>
		public bool TwoPersonConversations
		{
			get => _twoPersonConversations;
			set => _twoPersonConversations = value;
		}

		/// <summary>
		/// Whether, in a dialogue with lines for only one character, its lines count as spoken to the player.
		/// </summary>
		/// <remarks>
		/// Read only while <see cref="TwoPersonConversations"/> is on. The player is the
		/// <see cref="FaceCueDialogueToolManager.PlayerStandIn"/>.
		/// </remarks>
		public bool SoleSpeakerTalksToPlayer
		{
			get => _soleSpeakerTalksToPlayer;
			set => _soleSpeakerTalksToPlayer = value;
		}

		/// <summary>
		/// Whether a line's speakers are told it is no longer voiced once its voice ends or is cut short, while its text is
		/// still shown. Off, a line with a voice counts as voiced until the next line starts.
		/// </summary>
		/// <remarks>Read when a line's voice ends.</remarks>
		public bool SilentOnceVoiceEnds
		{
			get => _silentOnceVoiceEnds;
			set => _silentOnceVoiceEnds = value;
		}

		/// <summary>
		/// How long a voiced line's voice has to start, in seconds of real time. A voice that hasn't started by then is taken as
		/// one FaceCue can't hear, and the line counts as spoken.
		/// </summary>
		/// <remarks>
		/// Read as each line starts. A voice still loading on the speaker's Audio Source, or playing on its voice source, is waited
		/// for past this. Raise it for a game that loads a line's voice before playing it. Negative values are taken as zero.
		/// </remarks>
		public float VoiceStartWait
		{
			get => _voiceStartWait;
			set => _voiceStartWait = Mathf.Max(0f, value);
		}

		/// <summary>
		/// Whether FaceCue takes its tags out of the text articy:draft's Loca Caretakers show the player.
		/// </summary>
		/// <remarks>
		/// While true, each text a caretaker shows goes through <see cref="FaceCueDisplayText.Clean"/>, a
		/// <see cref="FaceCueDisplayText.Cleaner"/> of your own included, and rich text stays. A caretaker with an assignment
		/// method of its own, and text your scripts show themselves, are left as they are: pass that text through
		/// <see cref="FaceCueDisplayText.Clean"/> before showing it.
		/// </remarks>
		public bool CleanShownText
		{
			get => _cleanShownText;
			set
			{
				_cleanShownText = value;
				KeepCaretakersHooked();
			}
		}

		/// <summary>
		/// Tag names that stay in the text the player reads, such as the tags of a text-animation asset. Matched without
		/// regard to case.
		/// </summary>
		/// <remarks>
		/// Every other tag that isn't rich text is taken out of the text before it is shown, FaceCue's own tags among them.
		/// Null keeps only rich text. Read each time a caretaker shows a text.
		/// </remarks>
		public string[] KeepTags
		{
			get => _keepTags;
			set => _keepTags = value ?? System.Array.Empty<string>();
		}

		/// <summary>Whether a bridge made this manager because the scene had none.</summary>
		public bool IsMadeAtRuntime => MadeAtRuntime;

		/// <inheritdoc/>
		protected override string ConversationPrefix => Prefix;



		/// <summary>
		/// Starts following a flow player, such as one created after the scene started.
		/// </summary>
		/// <param name="flowPlayer">The flow player to follow. Null does nothing.</param>
		/// <remarks>
		/// A flow player already followed is left as it is. When it is already paused on a line, that line's facts are built
		/// at once. A switched-off flow player is followed from when it is switched on.
		/// </remarks>
		/// <seealso cref="RemoveFlowPlayer"/>
		public void AddFlowPlayer(ArticyFlowPlayer flowPlayer)
		{
			if (flowPlayer == null || TrackOf(flowPlayer) != null) return;
			var track = new ArticyFlowTrack(flowPlayer, this);
			_tracks.Add(track);
			Listen(track);


			if (flowPlayer.gameObject.activeInHierarchy && flowPlayer.PausedOn != null) OnFlowPlayerPaused(track, flowPlayer.PausedOn);
		}

		/// <summary>
		/// Stops following a flow player, and ends the conversation it was in.
		/// </summary>
		/// <param name="flowPlayer">The flow player to let go of. Null, or one not followed, does nothing.</param>
		public void RemoveFlowPlayer(ArticyFlowPlayer flowPlayer)
		{
			ArticyFlowTrack track = TrackOf(flowPlayer);
			if (track == null) return;
			EndConversation(track);
			StopListening(track);
			_tracks.Remove(track);
		}

		/// <summary>
		/// Makes a flow player's lines barks: one-off lines outside a conversation, such as a remark in passing.
		/// </summary>
		/// <param name="flowPlayer">The flow player. Null does nothing.</param>
		/// <remarks>Takes effect from its next line. The flow player is followed, if it was not already.</remarks>
		/// <seealso cref="RemoveBarkFlowPlayer"/>
		/// <seealso cref="IsBarkFlowPlayer"/>
		public void AddBarkFlowPlayer(ArticyFlowPlayer flowPlayer)
		{
			if (flowPlayer == null) return;
			if (!_barkFlowPlayers.Contains(flowPlayer)) _barkFlowPlayers.Add(flowPlayer);
			if (_started) AddFlowPlayer(flowPlayer);
		}

		/// <summary>
		/// Makes a flow player's lines belong to the conversation they start again, rather than barks.
		/// </summary>
		/// <param name="flowPlayer">The flow player. Null does nothing.</param>
		/// <remarks>Takes effect from its next line. The flow player is still followed.</remarks>
		public void RemoveBarkFlowPlayer(ArticyFlowPlayer flowPlayer)
		{
			if (flowPlayer != null) _barkFlowPlayers.Remove(flowPlayer);
		}

		/// <summary>Whether a flow player's lines are barks.</summary>
		/// <param name="flowPlayer">The flow player.</param>
		/// <returns>True when it is in the bark list, false otherwise and for null.</returns>
		public bool IsBarkFlowPlayer(ArticyFlowPlayer flowPlayer) =>
			flowPlayer != null && _barkFlowPlayers.Contains(flowPlayer);

		/// <summary>
		/// Ends the conversation a flow player is in, such as when the game closes its dialogue without reaching the flow's
		/// end.
		/// </summary>
		/// <param name="flowPlayer">The flow player. Null, or one not followed, does nothing.</param>
		/// <remarks>
		/// The characters stop being told about it at once. The flow player's next line starts a new conversation.
		/// </remarks>
		public void EndConversation(ArticyFlowPlayer flowPlayer)
		{
			ArticyFlowTrack track = TrackOf(flowPlayer);
			if (track != null) EndConversation(track);
		}

		/// <summary>
		/// Tells FaceCue that the player's choices are shown now, after the line a flow player is paused on.
		/// </summary>
		/// <param name="flowPlayer">The flow player whose choices are shown. Null, or one not followed, does nothing.</param>
		/// <remarks>
		/// For a game that shows its choices at another moment than FaceCue would count them as shown, or that decides itself
		/// when a line is followed by choices. It holds until the flow player moves to its next line, whatever
		/// <see cref="ChoicesAre"/> says.
		/// </remarks>
		/// <seealso cref="CloseMenu"/>
		public void OpenMenu(ArticyFlowPlayer flowPlayer) => CallMenu(TrackOf(flowPlayer), true);

		/// <summary>
		/// Tells FaceCue that no choices are shown after the line a flow player is paused on, or that they were closed.
		/// </summary>
		/// <param name="flowPlayer">The flow player. Null, or one not followed, does nothing.</param>
		/// <remarks>It holds until the flow player moves to its next line, whatever <see cref="ChoicesAre"/> says.</remarks>
		/// <seealso cref="OpenMenu"/>
		public void CloseMenu(ArticyFlowPlayer flowPlayer) => CallMenu(TrackOf(flowPlayer), false);

		/// <summary>
		/// Adds a character to the participants of the conversation a flow player is in.
		/// </summary>
		/// <param name="flowPlayer">The flow player whose conversation the character joins.</param>
		/// <param name="character">The character to add.</param>
		/// <remarks>
		/// For someone who takes part without a line in the dialogue, such as a character listening in silence. From now until the
		/// conversation ends, every character in it is told the added one takes part, and the added character is told about the
		/// conversation too. Nothing happens for a flow player that is not in a conversation or plays barks, or for a null
		/// character.
		/// </remarks>
		/// <seealso cref="RemoveParticipant(ArticyFlowPlayer, FaceCueCharacter)"/>
		public void AddParticipant(ArticyFlowPlayer flowPlayer, FaceCueCharacter character)
		{
			if (character != null) AddParticipant(flowPlayer, character.transform);
		}

		/// <summary>
		/// Adds an object to the participants of the conversation a flow player is in, for a participant with no FaceCue Brain.
		/// </summary>
		/// <param name="flowPlayer">The flow player whose conversation the participant joins.</param>
		/// <param name="participant">The object that stands for the participant.</param>
		/// <remarks>
		/// A character with a FaceCue Articy Bridge on the object, above it or below it joins as that character, and a FaceCue
		/// character on the object as itself.
		/// </remarks>
		public void AddParticipant(ArticyFlowPlayer flowPlayer, Transform participant) => JoinConversation(TrackOf(flowPlayer), participant);

		/// <summary>
		/// Removes a character from the participants of the conversation a flow player is in.
		/// </summary>
		/// <param name="flowPlayer">The flow player whose conversation the character leaves.</param>
		/// <param name="character">The character to remove.</param>
		/// <remarks>
		/// The character stops being told about the conversation at once, even one the dialogue has lines for. It joins again if
		/// it later speaks or is spoken to.
		/// </remarks>
		/// <seealso cref="AddParticipant(ArticyFlowPlayer, FaceCueCharacter)"/>
		public void RemoveParticipant(ArticyFlowPlayer flowPlayer, FaceCueCharacter character)
		{
			if (character != null) RemoveParticipant(flowPlayer, character.transform);
		}

		/// <summary>
		/// Removes an object from the participants of the conversation a flow player is in.
		/// </summary>
		/// <param name="flowPlayer">The flow player whose conversation the participant leaves.</param>
		/// <param name="participant">The object to remove.</param>
		public void RemoveParticipant(ArticyFlowPlayer flowPlayer, Transform participant) => LeaveConversation(TrackOf(flowPlayer), participant);



		internal static FaceCueArticyIntegrationManager MakeDefault()
		{
			return MakeDefaultManager<FaceCueArticyIntegrationManager>("FaceCue Articy Integration Manager",
				"Articy Integration Manager Added With the Default Settings.",
				"A FaceCue Articy Bridge started with no FaceCue Articy Integration Manager in the scene, so one was added for " +
				"it, with the default settings. To choose its settings, add one to the scene that runs your flow players.");
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics() => _enabled.Clear();

		private void OnEnable()
		{
			if (!_enabled.Contains(this)) _enabled.Add(this);
			if (!MadeAtRuntime) StepAsideMadeOnes();
			if (Active == this) FindBridges();
			if (_onVoiceStarted == null) _onVoiceStarted = OnVoiceStarted;
			if (_onVoiceStopped == null) _onVoiceStopped = OnVoiceStopped;
			if (_onSceneLoaded == null) _onSceneLoaded = OnSceneLoaded;
			SceneManager.sceneLoaded += _onSceneLoaded;
			HookLanguage();
			StartFollowingVoiceLanguage();
			KeepCaretakersHooked();
			if (_started) FollowFlowPlayers();
		}


		private void Start()
		{
			_started = true;
			if (isActiveAndEnabled) FollowFlowPlayers();
		}

		private void OnDisable()
		{
			for (int i = _tracks.Count - 1; i >= 0; i--)
			{
				EndConversation(_tracks[i]);
				StopListening(_tracks[i]);
			}
			_tracks.Clear();
			ReleaseSharedVoices();
			UnhookCaretakers();
			UnhookLanguage();
			StopFollowingVoiceLanguage();
			if (_onSceneLoaded != null) SceneManager.sceneLoaded -= _onSceneLoaded;
			_enabled.Remove(this);
			for (int i = 0; i < _bridges.Count; i++)
				if (_bridges[i] != null) _bridges[i].Detach(this);
			_bridges.Clear();
			ForgetBridgeLookups();
			_reader.Forget();


			FaceCueArticyIntegrationManager next = Active;
			if (next == null || next == this) return;
			next.FindBridges();
			if (next._started) next.FollowFlowPlayers();
		}


		private void StepAsideMadeOnes()
		{
			for (int i = _enabled.Count - 1; i >= 0; i--)
			{
				FaceCueArticyIntegrationManager made = _enabled[i];
				if (made == null || made == this || !made.MadeAtRuntime) continue;
				made.enabled = false;
				Destroy(made.gameObject);
			}
		}

		private void FollowFlowPlayers()
		{
			if (Active != this) return;
			if (_flowPlayers.Count > 0)
			{
				for (int i = 0; i < _flowPlayers.Count; i++) AddFlowPlayer(_flowPlayers[i]);
			}
			else
			{


#if UNITY_6000_6_OR_NEWER
				var found = FindObjectsByType<ArticyFlowPlayer>(FindObjectsInactive.Include);
#elif UNITY_2023_1_OR_NEWER
				var found = FindObjectsByType<ArticyFlowPlayer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
				var found = FindObjectsOfType<ArticyFlowPlayer>(true);
#endif
				for (int i = 0; i < found.Length; i++) AddFlowPlayer(found[i]);
			}
			for (int i = 0; i < _barkFlowPlayers.Count; i++) AddFlowPlayer(_barkFlowPlayers[i]);
		}



		private void Listen(ArticyFlowTrack track)
		{
			ArticyFlowPlayer flowPlayer = track.FlowPlayer;
			if (track.Listener == null) track.Listener = flowPlayer.GetComponent<FaceCueArticyFlowListener>();
			if (track.Listener != null)
			{
				track.Listener.Follow(this, track);
				return;
			}

			flowPlayer.onFlowPlayerPaused -= track.OnPaused;
			flowPlayer.onBranchesUpdated -= track.OnBranches;
			flowPlayer.onFlowPlayerPaused += track.OnPaused;
			flowPlayer.onBranchesUpdated += track.OnBranches;
		}

		private static void StopListening(ArticyFlowTrack track)
		{
			if (track.Listener != null)
			{
				track.Listener.Follow(null, null);
				track.Listener = null;
			}
			ArticyFlowPlayer flowPlayer = track.FlowPlayer;
			if (flowPlayer == null) return;
			flowPlayer.onFlowPlayerPaused -= track.OnPaused;
			flowPlayer.onBranchesUpdated -= track.OnBranches;
		}

		private ArticyFlowTrack TrackOf(ArticyFlowPlayer flowPlayer)
		{
			if (flowPlayer == null) return null;
			for (int i = 0; i < _tracks.Count; i++)
				if (_tracks[i].FlowPlayer == flowPlayer) return _tracks[i];
			return null;
		}

		private void Update()
		{
			for (int i = _tracks.Count - 1; i >= 0; i--)
			{
				ArticyFlowTrack track = _tracks[i];
				ArticyFlowPlayer flowPlayer = track.FlowPlayer;
				if (flowPlayer == null)
				{
					EndConversation(track);
					_tracks.RemoveAt(i);
					continue;
				}
				if (!flowPlayer.isActiveAndEnabled)
				{
					if (track.InConversation) EndConversation(track);
					continue;
				}
				CheckPausedLine(track, flowPlayer);
				WaitForLine(track);
			}
		}


		private void CheckPausedLine(ArticyFlowTrack track, ArticyFlowPlayer flowPlayer)
		{
			IFlowObject paused = flowPlayer.PausedOn;
			if (ReferenceEquals(paused, track.LastPaused)) return;

			if (!ArticyFlowReader.IsLine(paused))
			{
				track.LastPaused = paused;
				if (track.InConversation && ArticyFlowReader.DialogueOf(paused as ArticyObject) == null) EndConversation(track);
				return;
			}

			if (!track.WarnedMissedPause)
			{
				track.WarnedMissedPause = true;
				FaceCueConsole.Warning(
					"Articy Flow Player Line Not Heard.",
					"The flow player " + FaceCueConsole.Value(flowPlayer.name) + " moved to a line without telling FaceCue, so " +
					"FaceCue only learned of it a frame later. " + (track.Listener != null
						? "Its FaceCue Articy Flow Listener was added after the flow player started, and articy only calls the " +
						  "callbacks a flow player has when it starts. Add the listener in the editor, with the flow player."
						: "A script probably assigned its onFlowPlayerPaused or onBranchesUpdated with = instead of +=, which " +
						  "drops every other listener. Add your own listeners with +=, or add a FaceCue Articy Flow Listener to " +
						  "the flow player in the editor."),
					flowPlayer);
			}
			Listen(track);
			OnFlowPlayerPaused(track, paused);
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			_sceneTags.Clear();
			_sceneTagsRead = false;

			if (_flowPlayers.Count == 0 && _started) FollowFlowPlayers();
		}



		internal void Register(FaceCueArticyBridge bridge)
		{
			if (bridge == null) return;
			if (!_bridges.Contains(bridge)) _bridges.Add(bridge);
			ForgetBridgeLookups();
			bridge.AttachTo(this);
		}

		internal void Unregister(FaceCueArticyBridge bridge)
		{
			for (int i = 0; i < _tracks.Count; i++) _tracks[i].InLine.Remove(bridge);
			if (_bridges.Remove(bridge)) ForgetBridgeLookups();
		}

		internal void ForgetBridgeLookups()
		{
			_bridgeByEntity.Clear();
			_sceneTags.Clear();
			_sceneTagsRead = false;
		}

		private void FindBridges()
		{

#if UNITY_6000_6_OR_NEWER
			var found = FindObjectsByType<FaceCueArticyBridge>();
#elif UNITY_2023_1_OR_NEWER
			var found = FindObjectsByType<FaceCueArticyBridge>(FindObjectsSortMode.None);
#else
			var found = FindObjectsOfType<FaceCueArticyBridge>();
#endif
			for (int i = 0; i < found.Length; i++)
				if (found[i].isActiveAndEnabled) Register(found[i]);
		}

		private ulong PlayerEntityId => _playerEntity != null && _playerEntity.HasReference ? _playerEntity.id : 0;

		internal FaceCueArticyBridge BridgeForEntity(ulong entity)
		{
			if (entity == 0) return null;
			if (_bridgeByEntity.TryGetValue(entity, out FaceCueArticyBridge kept) && (kept == null || kept.isActiveAndEnabled))
				return kept;

			FaceCueArticyBridge found = null;
			for (int i = 0; i < _bridges.Count; i++)
			{
				if (_bridges[i] == null || !_bridges[i].isActiveAndEnabled || _bridges[i].EntityId != entity) continue;
				found = _bridges[i];
				break;
			}
			_bridgeByEntity[entity] = found;
			return found;
		}


		private FaceCueArticyBridge BridgeOf(FaceCueCharacter character)
		{
			if (character == null) return null;
			for (int i = 0; i < _bridges.Count; i++)
				if (_bridges[i] != null && _bridges[i].isActiveAndEnabled && ReferenceEquals(_bridges[i].Character, character))
					return _bridges[i];
			return null;
		}


		private ArticyReference SceneTagFor(ulong entity)
		{
			if (!_sceneTagsRead)
			{
				_sceneTagsRead = true;
#if UNITY_6000_6_OR_NEWER
				var found = FindObjectsByType<ArticyReference>();
#elif UNITY_2023_1_OR_NEWER
				var found = FindObjectsByType<ArticyReference>(FindObjectsSortMode.None);
#else
				var found = FindObjectsOfType<ArticyReference>();
#endif
				for (int i = 0; i < found.Length; i++)
				{
					ArticyRef reference = found[i].reference;
					if (reference != null && reference.HasReference && !_sceneTags.ContainsKey(reference.id))
						_sceneTags.Add(reference.id, found[i]);
				}
			}
			return _sceneTags.TryGetValue(entity, out ArticyReference tag) && tag != null ? tag : null;
		}
	}
}
#endif
