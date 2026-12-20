// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_YARN_SPINNER
#nullable enable
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;
#if FACECUE_YARN_SPINNER_LOCALIZATION
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	/// <summary>
	/// Follows every voiced Yarn Spinner line: plays it where the speaking character's mouth can follow it, settles which
	/// line moves a mouth when two Dialogue Runners voice one character, and tells each character's
	/// <see cref="FaceCueYarnSpinnerBridge"/> its part in the conversation.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Add it once to the scene. Each Dialogue Runner lists a <see cref="FaceCueVoiceOverPresenter"/> in place of Yarn
	/// Spinner's own Voice Over presenter, and each FaceCue character that speaks has a bridge naming it as Yarn Spinner
	/// does, by the name before the colon in a line. When the game runs without a manager, the first bridge makes one with
	/// the default settings and says so in the console.
	/// </para>
	/// <para>
	/// A line names its speaker or names nobody. For a line that names nobody, <see cref="ChosenOptions"/> and
	/// <see cref="OtherUnnamedLines"/> decide whether the player's character speaks it. Naming the speaker is the reliable
	/// way to move the right mouth.
	/// </para>
	/// <para>
	/// While Voice Language Follows picks Yarn Spinner, it also sets <see cref="FaceCueProjectSettings.VoiceLanguage"/> from
	/// the voice locale of each line's runner, so a line whose recordings share one file name in every locale plays the cues
	/// of the locale it is heard in.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueVoiceOverPresenter"/>
	/// <seealso cref="FaceCueYarnSpinnerBridge"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Yarn Spinner Integration Manager")]
	[DisallowMultipleComponent]
	[FaceCueVoiceLanguageTool(ToolName, 8)]
	public partial class FaceCueYarnSpinnerIntegrationManager : FaceCueDialogueToolManager
	{
		private const string Prefix = "yarnspinner";

		internal const string ToolName = "Yarn Spinner";

		[Tooltip("Where a character's lines play.\n\n" +
		         "Yarn Spinner's: on the Voice Over presenter's own Audio Source, as Yarn Spinner plays them. The speaker's " +
		         "mouth follows it for the line.\n" +
		         "Character's Own: on the speaking character's own Audio Source.\n\n" +
		         "A character's bridge can choose for that character.")]
		[SerializeField] private YarnLineAudioSource _linesPlayOn = YarnLineAudioSource.YarnSpinner;

		[Tooltip("What a line does when the character's own Audio Source is already playing the game's own audio.\n\n" +
		         "Play Beside: the line plays on the Voice Over presenter's Audio Source, and the game's audio carries on.\n" +
		         "Take Over: the line takes the character's Audio Source, and the game's audio there stops.\n\n" +
		         "Another Yarn Spinner line already playing there is never cut.")]
		[SerializeField] private YarnWhenBusy _whenBusy = YarnWhenBusy.PlayBeside;

		[Tooltip("Which line moves a character's mouth when two Dialogue Runners voice the character at once.\n\n" +
		         "Newer Line: the line that started last.\n" +
		         "Conversation First: a conversation's line over a bark, then the line that started last.")]
		[SerializeField] private YarnMouthPriority _mouthPriority = YarnMouthPriority.NewerLine;

		[Tooltip("What happens to the line that doesn't move the mouth, when two Dialogue Runners voice one character at once.\n\n" +
		         "Plays On: both lines are heard, as Yarn Spinner plays them.\n" +
		         "Muted: the line isn't heard, and lasts as long as its voice would have.\n" +
		         "Skipped: the line isn't heard, and its voice counts as over at once. A presenter that moves the dialogue " +
		         "on when the voice ends moves it on straight away.")]
		[SerializeField] private YarnOverlappingLine _overlappingLine = YarnOverlappingLine.PlaysOn;

		[Tooltip("Who speaks an option the player chose, when it is voiced and names no speaker.\n\n" +
		         "Go to Player: the player's character takes the voice. That is the Player Stand-In, when it is a FaceCue " +
		         "character.\n" +
		         "Move No Mouth: the voice plays, and no mouth follows it.")]
		[SerializeField] private YarnUnnamedLine _chosenOptions = YarnUnnamedLine.GoToPlayer;

		[Tooltip("Who speaks every other voiced line that names no speaker, such as narration.\n\n" +
		         "Go to Player: the player's character takes the voice.\n" +
		         "Move No Mouth: the voice plays, and no mouth follows it.")]
		[SerializeField] private YarnUnnamedLine _otherUnnamedLines = YarnUnnamedLine.MoveNoMouth;

		[Tooltip("Who counts as taking part in a conversation, besides the characters the line itself names.\n\n" +
		         "Named in the Node: every character a line of the current node names, so a jump to another node brings in " +
		         "that node's characters.\n" +
		         "Who Has Spoken: every character who has spoken in the conversation so far.")]
		[SerializeField] private YarnParticipants _participants = YarnParticipants.NamedInTheNode;

		[Tooltip("While only two characters have spoken in a conversation, each one's lines count as spoken to the other, " +
		         "so the one listening turns to the one speaking.\n\n" +
		         "Yarn Spinner never says whom a line is for, so off, nobody is told they are spoken to.")]
		[SerializeField] private bool _twoPersonConversations = true;

		[Tooltip("While only one character has spoken in a conversation, its lines count as spoken to the player.")]
		[SerializeField] private bool _soleSpeakerTalksToPlayer;


		private const int MaxLookAhead = 1;

		[Tooltip("Tells each character which of its lines may come next, so its cues can be loaded before the line starts.\n\n" +
		         "These are the voiced choices of a menu on screen, when the Dialogue Runner plays the chosen one as a line. \n\nOff, no line is named ahead.")]
		[Range(0, MaxLookAhead)]
		[SerializeField] private int _lookAhead = 1;

		[Tooltip("Tells the speakers their line is no longer voiced once its voice ends or is cut short, while its text " +
		         "is still shown.\n\n" +
		         "Off, a line with a voice counts as voiced until the next line starts.")]
		[SerializeField] private bool _silentOnceVoiceEnds;

		[Tooltip("Takes FaceCue's tags out of every line and choice Yarn Spinner shows the player, Yarn Spinner's own " +
		         "markup and rich text kept.\n\n" +
		         "The FaceCue Voice Over presenter does this as each line arrives, so it goes first in each Dialogue " +
		         "Runner's list of presenters. Off, FaceCue leaves Yarn Spinner's text exactly as it is.")]
		[SerializeField] private bool _cleanShownText = true;

		[Tooltip("Tags in angle brackets that stay in the text the player reads, such as those of a text-animation asset " +
		         "your line presenter uses.\n\n" +
		         "FaceCue's own tags and any other angle-bracket tag that isn't rich text are taken out of every line " +
		         "before it is shown.")]
		[SerializeField] private string[] _keepTags = System.Array.Empty<string>();

		private static readonly List<FaceCueYarnSpinnerIntegrationManager> _enabled =
			new List<FaceCueYarnSpinnerIntegrationManager>();

		private readonly List<FaceCueYarnSpinnerBridge> _bridges = new List<FaceCueYarnSpinnerBridge>();
		private readonly Dictionary<string, FaceCueYarnSpinnerBridge> _bridgeByName =
			new Dictionary<string, FaceCueYarnSpinnerBridge>(System.StringComparer.Ordinal);
		private bool _namesChanged = true;
		private readonly List<FaceCueVoiceOverPresenter> _presenters = new List<FaceCueVoiceOverPresenter>();


		private DialogueRunner? _languageRunner;

		/// <summary>
		/// The Integration Manager answering the scene's Voice Over presenters: the first enabled one in the scene, otherwise
		/// the one a bridge added. Null when none is enabled.
		/// </summary>
		public static FaceCueYarnSpinnerIntegrationManager? Active
		{
			get
			{
				FaceCueYarnSpinnerIntegrationManager? made = null;
				for (int i = 0; i < _enabled.Count; i++)
				{
					FaceCueYarnSpinnerIntegrationManager manager = _enabled[i];
					if (manager == null) continue;
					if (!manager.MadeAtRuntime) return manager;
					if (made == null) made = manager;
				}
				return made;
			}
		}

		/// <summary>
		/// Where a character's lines play, for every character whose bridge leaves it to the manager.
		/// </summary>
		/// <remarks>Read when each line starts.</remarks>
		/// <seealso cref="FaceCueYarnSpinnerBridge.LinesPlayOn"/>
		public YarnLineAudioSource LinesPlayOn
		{
			get => _linesPlayOn;
			set => _linesPlayOn = value;
		}

		/// <summary>
		/// What a line meant for a character's own Audio Source does when that Audio Source is already playing the game's own
		/// audio.
		/// </summary>
		/// <remarks>
		/// Another Yarn Spinner line already playing there is never cut, whatever this says. Read when each line starts.
		/// </remarks>
		public YarnWhenBusy WhenBusy
		{
			get => _whenBusy;
			set => _whenBusy = value;
		}

		/// <summary>
		/// Which line moves a character's mouth when two Dialogue Runners voice the character at once.
		/// </summary>
		/// <remarks>Read when each line starts.</remarks>
		public YarnMouthPriority MouthPriority
		{
			get => _mouthPriority;
			set => _mouthPriority = value;
		}

		/// <summary>
		/// What happens to the line that does not move the mouth, when two Dialogue Runners voice one character at once.
		/// </summary>
		/// <remarks>Read when each line starts.</remarks>
		public YarnOverlappingLine OverlappingLine
		{
			get => _overlappingLine;
			set => _overlappingLine = value;
		}

		/// <summary>
		/// Who speaks an option the player chose, when it is voiced and names no speaker.
		/// </summary>
		/// <remarks>
		/// The player's character is the <see cref="FaceCueDialogueToolManager.PlayerStandIn"/> when it is part of a FaceCue
		/// character. A chosen option reaches the presenters as a line when the Dialogue Runner plays chosen options as lines.
		/// Read when each line starts.
		/// </remarks>
		public YarnUnnamedLine ChosenOptions
		{
			get => _chosenOptions;
			set => _chosenOptions = value;
		}

		/// <summary>
		/// Who speaks every other voiced line that names no speaker, such as narration.
		/// </summary>
		/// <remarks>Read when each line starts.</remarks>
		public YarnUnnamedLine OtherUnnamedLines
		{
			get => _otherUnnamedLines;
			set => _otherUnnamedLines = value;
		}

		/// <summary>
		/// Who counts as taking part in a conversation, besides the characters the line itself names.
		/// </summary>
		/// <remarks>
		/// Read as each line starts. A character takes part only through a bridge whose Yarn Character the line or node names.
		/// Where the node's lines can't be read, such as lines kept in Unity Localization, the characters who have spoken so
		/// far take part instead.
		/// </remarks>
		public YarnParticipants Participants
		{
			get => _participants;
			set => _participants = value;
		}

		/// <summary>
		/// Whether, while only two characters have spoken in a conversation, each one's lines count as spoken to the other.
		/// </summary>
		/// <remarks>
		/// Read from the next line on. A third speaker leaves whom each line is for unknown again.
		/// </remarks>
		public bool TwoPersonConversations
		{
			get => _twoPersonConversations;
			set => _twoPersonConversations = value;
		}

		/// <summary>
		/// Whether, while only one character has spoken in a conversation, its lines count as spoken to the player.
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
		/// How many lines ahead each character is told which of its lines may come next: 0 for off, 1 for the lines that can
		/// come after the current one.
		/// </summary>
		/// <remarks>
		/// Read as a menu is shown. A value outside the range is clamped. The lines named are the menu's voiced choices, each told to the character who will speak
		/// it, when the Dialogue Runner plays a chosen option as a line.
		/// </remarks>
		public int LookAhead
		{
			get => _lookAhead;
			set => _lookAhead = Mathf.Clamp(value, 0, MaxLookAhead);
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
		/// Whether FaceCue takes its tags out of the text the player reads: every line and choice Yarn Spinner shows.
		/// </summary>
		/// <remarks>
		/// Read as each line or set of choices reaches the Dialogue Runner's presenters. While true, each one goes through
		/// <see cref="FaceCueDisplayText.Clean"/>, a <see cref="FaceCueDisplayText.Cleaner"/> of your own included, before
		/// the presenters listed after the FaceCue Voice Over presenter show it. Yarn Spinner's markup stays on the same words,
		/// and rich text stays. A presenter listed ahead of the FaceCue Voice Over presenter shows the line with its tags.
		/// False leaves Yarn Spinner's text exactly as it is.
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
		/// Every other tag in angle brackets that isn't rich text is taken out of the text before it is shown, FaceCue's own
		/// tags among them. Yarn Spinner's own markup, in square brackets, is never touched. Null keeps only rich text. Read
		/// as each line is cleaned.
		/// </remarks>
		public string[] KeepTags
		{
			get => _keepTags;
			set => _keepTags = value ?? System.Array.Empty<string>();
		}

		/// <summary>Whether a bridge made this manager because the scene had none.</summary>
		public bool IsMadeAtRuntime => MadeAtRuntime;

		/// <summary>
		/// Adds a character to the participants of the conversation a Dialogue Runner is running.
		/// </summary>
		/// <param name="runner">The Dialogue Runner whose conversation the character joins.</param>
		/// <param name="character">The character to add.</param>
		/// <remarks>
		/// For someone who takes part without a line in the dialogue, such as a character listening in silence. From now
		/// until the conversation ends, every character in it is told the added one takes part, and the added character is
		/// told about the conversation too. Nothing happens for a runner with no conversation running, which the editor's
		/// Console reports once, for a runner that plays barks, or for a null character.
		/// </remarks>
		/// <seealso cref="RemoveParticipant(DialogueRunner, FaceCueCharacter)"/>
		public void AddParticipant(DialogueRunner runner, FaceCueCharacter character)
		{
			if (character != null) AddParticipant(runner, character.transform);
		}

		/// <summary>
		/// Adds an object to the participants of the conversation a Dialogue Runner is running, for a participant with no
		/// FaceCue Brain.
		/// </summary>
		/// <param name="runner">The Dialogue Runner whose conversation the participant joins.</param>
		/// <param name="participant">The object that stands for the participant.</param>
		/// <remarks>
		/// A character with a FaceCue Yarn Spinner Bridge on the object, above it or below it joins as that character, and
		/// a FaceCue character on the object as itself.
		/// </remarks>
		public void AddParticipant(DialogueRunner runner, Transform participant) =>
			AddToConversation(FindByRunner(runner), participant);

		/// <summary>
		/// Adds a character to the participants of the conversation a FaceCue Voice Over Presenter presents.
		/// </summary>
		/// <param name="presenter">The presenter, in the Dialogue Runner's list of presenters.</param>
		/// <param name="character">The character to add.</param>
		/// <remarks>The same as the Dialogue Runner's form, for code that holds the presenter.</remarks>
		/// <seealso cref="AddParticipant(DialogueRunner, FaceCueCharacter)"/>
		public void AddParticipant(FaceCueVoiceOverPresenter presenter, FaceCueCharacter character)
		{
			if (character != null) AddParticipant(presenter, character.transform);
		}

		/// <summary>
		/// Adds an object to the participants of the conversation a FaceCue Voice Over Presenter presents, for a participant
		/// with no FaceCue Brain.
		/// </summary>
		/// <param name="presenter">The presenter, in the Dialogue Runner's list of presenters.</param>
		/// <param name="participant">The object that stands for the participant.</param>
		public void AddParticipant(FaceCueVoiceOverPresenter presenter, Transform participant) =>
			AddToConversation(presenter != null ? Find(presenter) : null, participant);

		/// <summary>
		/// Removes a character from the participants of the conversation a Dialogue Runner is running.
		/// </summary>
		/// <param name="runner">The Dialogue Runner whose conversation the character leaves.</param>
		/// <param name="character">The character to remove.</param>
		/// <remarks>
		/// The character stops being told about the conversation at once, even one the dialogue has lines for, and the
		/// others stop counting it among the participants. It joins again if it later speaks, is spoken to or is asked to
		/// choose.
		/// </remarks>
		/// <seealso cref="AddParticipant(DialogueRunner, FaceCueCharacter)"/>
		public void RemoveParticipant(DialogueRunner runner, FaceCueCharacter character)
		{
			if (character != null) RemoveParticipant(runner, character.transform);
		}

		/// <summary>
		/// Removes an object from the participants of the conversation a Dialogue Runner is running.
		/// </summary>
		/// <param name="runner">The Dialogue Runner whose conversation the participant leaves.</param>
		/// <param name="participant">The object to remove.</param>
		public void RemoveParticipant(DialogueRunner runner, Transform participant) =>
			RemoveFromConversation(FindByRunner(runner), participant);

		/// <summary>
		/// Removes a character from the participants of the conversation a FaceCue Voice Over Presenter presents.
		/// </summary>
		/// <param name="presenter">The presenter, in the Dialogue Runner's list of presenters.</param>
		/// <param name="character">The character to remove.</param>
		/// <remarks>The same as the Dialogue Runner's form, for code that holds the presenter.</remarks>
		public void RemoveParticipant(FaceCueVoiceOverPresenter presenter, FaceCueCharacter character)
		{
			if (character != null) RemoveParticipant(presenter, character.transform);
		}

		/// <summary>
		/// Removes an object from the participants of the conversation a FaceCue Voice Over Presenter presents.
		/// </summary>
		/// <param name="presenter">The presenter, in the Dialogue Runner's list of presenters.</param>
		/// <param name="participant">The object to remove.</param>
		public void RemoveParticipant(FaceCueVoiceOverPresenter presenter, Transform participant) =>
			RemoveFromConversation(presenter != null ? Find(presenter) : null, participant);

		/// <summary>
		/// The Voice Over presenters that have played a line through this manager, in the order it first heard them.
		/// </summary>
		/// <remarks>
		/// Each presenter belongs to one Dialogue Runner, and says what that runner plays through its
		/// <see cref="FaceCueVoiceOverPresenter.RunnerPlays"/>.
		/// </remarks>
		public IReadOnlyList<FaceCueVoiceOverPresenter> Presenters => _presenters;

		/// <inheritdoc/>
		protected override string ConversationPrefix => Prefix;

		internal static FaceCueYarnSpinnerIntegrationManager MakeDefault(bool forCommand = false)
		{
			return MakeDefaultManager<FaceCueYarnSpinnerIntegrationManager>("FaceCue Yarn Spinner Integration Manager",
				"Yarn Spinner Integration Manager Added With the Default Settings.",
				(forCommand ? "A FaceCue Yarn Spinner command ran" : "A FaceCue Yarn Spinner Bridge started") +
				" with no FaceCue Yarn Spinner Integration Manager in the scene, so one " +
				"was added for it, with the default settings. To choose its settings, add one to the scene.");
		}

		private UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.LoadSceneMode>? _onSceneLoaded;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_enabled.Clear();
			ResetVoiceStatics();
			YarnSpinnerRuntimeChecks.ResetForTests();
		}

		private void OnEnable()
		{
			if (!_enabled.Contains(this)) _enabled.Add(this);
			if (!MadeAtRuntime) StepAsideMadeOnes();
			if (Active == this) FindBridges();
			EnsureCommands(null);
			StartFollowingVoiceLanguage();
			if (_onSceneLoaded == null) _onSceneLoaded = OnSceneLoaded;
			UnityEngine.SceneManagement.SceneManager.sceneLoaded += _onSceneLoaded;
#if FACECUE_YARN_SPINNER_LOCALIZATION
			LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;
#endif
		}


		private void Start()
		{
			if (Active == this) YarnSpinnerRuntimeChecks.WarnRunnersOnYarnsPresenter();
		}

		private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
		{
			if (Active == this) YarnSpinnerRuntimeChecks.WarnRunnersOnYarnsPresenter();
		}

		private void OnDisable()
		{
			UnityEngine.SceneManagement.SceneManager.sceneLoaded -= _onSceneLoaded;
#if FACECUE_YARN_SPINNER_LOCALIZATION
			LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
#endif
			StopFollowingVoiceLanguage();
			ReleaseVoices();
			EndAllConversations();
			EndAllEffects();
			_enabled.Remove(this);
			for (int i = 0; i < _bridges.Count; i++)
				if (_bridges[i] != null) _bridges[i].Detach(this);
			_bridges.Clear();
			_bridgeByName.Clear();
			_presenters.Clear();
			_languageRunner = null;


			FaceCueYarnSpinnerIntegrationManager? next = Active;
			if (next != null && next != this) next.FindBridges();
		}


		private void StepAsideMadeOnes()
		{
			for (int i = _enabled.Count - 1; i >= 0; i--)
			{
				FaceCueYarnSpinnerIntegrationManager made = _enabled[i];
				if (made == null || made == this || !made.MadeAtRuntime) continue;
				made.enabled = false;
				Destroy(made.gameObject);
			}
		}



		internal void Register(FaceCueYarnSpinnerBridge bridge)
		{
			if (bridge == null) return;
			if (!_bridges.Contains(bridge)) _bridges.Add(bridge);
			_namesChanged = true;
			bridge.AttachTo(this);
		}

		internal void Unregister(FaceCueYarnSpinnerBridge bridge)
		{
			if (!_bridges.Remove(bridge)) return;
			_namesChanged = true;
		}

		internal void BridgeNameChanged() => _namesChanged = true;

		private void FindBridges()
		{

#if UNITY_6000_6_OR_NEWER
			var found = FindObjectsByType<FaceCueYarnSpinnerBridge>();
#elif UNITY_2023_1_OR_NEWER
			var found = FindObjectsByType<FaceCueYarnSpinnerBridge>(FindObjectsSortMode.None);
#else
			var found = FindObjectsOfType<FaceCueYarnSpinnerBridge>();
#endif
			for (int i = 0; i < found.Length; i++)
				if (found[i].isActiveAndEnabled) Register(found[i]);
		}


		internal FaceCueYarnSpinnerBridge? BridgeFor(string? yarnName)
		{
			if (string.IsNullOrEmpty(yarnName)) return null;
			if (_namesChanged) RebuildNames();
			return _bridgeByName.TryGetValue(yarnName!, out FaceCueYarnSpinnerBridge bridge) && bridge != null &&
			       bridge.isActiveAndEnabled
				? bridge
				: null;
		}


		internal FaceCueYarnSpinnerBridge? BridgeOf(FaceCueCharacter? character)
		{
			if (character == null) return null;
			for (int i = 0; i < _bridges.Count; i++)
				if (_bridges[i] != null && _bridges[i].isActiveAndEnabled && ReferenceEquals(_bridges[i].Character, character))
					return _bridges[i];
			return null;
		}

		private void RebuildNames()
		{
			_namesChanged = false;
			_bridgeByName.Clear();
			for (int i = 0; i < _bridges.Count; i++)
			{
				FaceCueYarnSpinnerBridge bridge = _bridges[i];
				if (bridge == null || string.IsNullOrEmpty(bridge.YarnCharacter)) continue;
				if (!_bridgeByName.ContainsKey(bridge.YarnCharacter)) _bridgeByName.Add(bridge.YarnCharacter, bridge);
			}
		}

		internal void Heard(FaceCueVoiceOverPresenter presenter)
		{
			if (presenter != null && !_presenters.Contains(presenter)) _presenters.Add(presenter);
		}



		/// <inheritdoc/>
		protected override bool TryGetToolVoiceLanguage(out string language)
		{
			language = "";
			ILineProvider? provider = _languageRunner != null ? _languageRunner.LineProvider : null;
			if (provider == null) return false;

			string? locale = provider is BuiltinLocalisedLineProvider builtIn ? builtIn.AssetLocaleCode : provider.LocaleCode;
			language = locale ?? "";
			return true;
		}

		/// <inheritdoc/>
		/// <remarks>Yarn Spinner's recordings share one file name in every locale, so their names carry no ending.</remarks>
		protected override string LanguageEndingFor(string language) => "";


		private void FollowRunnerLanguage(DialogueRunner? runner)
		{
			if (runner == null) return;
			_languageRunner = runner;
			RefreshVoiceLanguage();
		}



		private void FollowLineLanguage(YarnVoiceLine voice, DialogueRunner? runner, LocalizedLine line)
		{
			if (!SetsVoiceLanguage || runner == null || voice.Silenced || voice.Speaker == null || voice.Clip == null) return;
			voice.Language = YarnClipLocale.FallbackLocale(runner.LineProvider, line, voice.Clip);
			if (voice.Language != null && voice.HoldsMouth) ApplyVoiceLanguage(voice.Language);
		}

#if FACECUE_YARN_SPINNER_LOCALIZATION
		private void OnSelectedLocaleChanged(Locale locale) => RefreshVoiceLanguage();
#endif
	}
}
#endif
