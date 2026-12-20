// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_NANINOVEL
using System.Collections.Generic;
using Naninovel;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	/// <summary>
	/// Follows every Naninovel line: moves each speaker's mouth onto the voice wherever Naninovel plays it, makes sure each
	/// voice finds its cues in every build, takes FaceCue's tags out of the text the player reads, and tells each
	/// character's <see cref="FaceCueNaninovelBridge"/> its part in the conversation.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Add it once, to the scene that starts Naninovel. When the game runs without one, the first bridge makes one with the
	/// default settings and says so in the console. One added to the scene takes over from it.
	/// </para>
	/// <para>
	/// A voice belongs to the authors of the line it is played for. A voice a script plays with the voice command belongs
	/// to the author it names, and one with no author goes to the next line's authors while
	/// <see cref="VoicesWithoutAuthorGoToNextLine"/> is on. To make a voice your own code plays follow a character, name
	/// its author first with <see cref="SetVoiceAuthor"/>.
	/// </para>
	/// <para>
	/// While Voice Language Follows picks Naninovel, it also sets <see cref="FaceCueProjectSettings.VoiceLanguage"/> from
	/// Naninovel's voice locale, so a line whose recordings share one name in every locale plays the cues of the locale it
	/// is heard in. A line with no recording in the voice locale, which Naninovel plays in the source locale, gets the
	/// source locale's cues.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueNaninovelBridge"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Naninovel Integration Manager")]
	[DisallowMultipleComponent]
	[FaceCueVoiceLanguageTool(ToolName, 5)]
	public partial class FaceCueNaninovelIntegrationManager : FaceCueDialogueToolManager
	{
		private const string Prefix = "naninovel";

		internal const string ToolName = "Naninovel";

		[Tooltip("What happens to a voice a script plays with no author.\n\n" +
		         "Go to Next Speaker: the characters who speak the next line take the voice, while it is still playing when " +
		         "that line starts.\n" +
		         "Move No Mouth: the voice plays, and no mouth follows it.\n\n" +
		         "Give the voice command an author to say exactly who speaks it.")]
		[SerializeField] private bool _voicesWithoutAuthorGoToNextLine = true;

		[Tooltip("What the lines a script plays outside dialogue mode are.\n\n" +
		         "Barks: each line is a bark, a one-off line outside a conversation, such as a remark in passing.\n" +
		         "Conversation: the lines are one conversation, lasting while that script plays.\n\n" +
		         "In dialogue mode every line belongs to its conversation either way.")]
		[SerializeField] private bool _linesOutsideDialogueAreBarks;


		private const int MaxLookAhead = 1;

		[Tooltip("Tells each character which of its lines may come next in the script being played, so its cues can be " +
		         "loaded before the line starts.\n\n" +
		         "A line past a choice or a condition counts as one that may come. The look stops at anything it can't read " +
		         "ahead of the game, such as another script or a command your project adds. \n\nOff, no line is named ahead.")]
		[Range(0, MaxLookAhead)]
		[SerializeField] private int _lookAhead = 1;

		[Tooltip("While only two characters have spoken in a conversation, each one's lines count as spoken to the other, " +
		         "so the one listening turns to the one speaking.\n\n" +
		         "Naninovel never says whom a line is for, so off, nobody is told they are spoken to.")]
		[SerializeField] private bool _twoPersonConversations = true;

		[Tooltip("While only one character has spoken in a conversation, its lines count as spoken to the player.")]
		[SerializeField] private bool _soleSpeakerTalksToPlayer;

		[Tooltip("Tells the speakers their line is no longer voiced once its voice ends or is cut short, while its text " +
		         "is still shown.\n\n" +
		         "Off, a line with a voice counts as voiced until the next line starts.")]
		[SerializeField] private bool _silentOnceVoiceEnds;

		[Tooltip("How long a voice that a command or your code names has to start playing, in seconds. A voice that hasn't " +
		         "started by then isn't followed, so no mouth moves with it.\n\n" +
		         "Raise it when your game loads a line's voice before playing it.")]
		[Range(0f, 10f)]
		[SerializeField] private float _voiceStartWait = DefaultVoiceStartWait;

		[Tooltip("Takes FaceCue's tags out of every text Naninovel shows the player: its printers, choices and backlog, " +
		         "Naninovel's own tags and rich text kept.\n\n" +
		         "Off, FaceCue leaves Naninovel's text exactly as it is.")]
		[SerializeField] private bool _cleanShownText = true;

		[Tooltip("Tags that stay in the text the player reads, such as the tags of a text-animation asset the printers use.\n\n" +
		         "FaceCue's own tags and any other tag that isn't rich text or Naninovel's own are taken out of every text " +
		         "before it is shown.")]
		[SerializeField] private string[] _keepTags = System.Array.Empty<string>();

		private static readonly List<FaceCueNaninovelIntegrationManager> _enabled =
			new List<FaceCueNaninovelIntegrationManager>();

		private bool _hooked;
		private bool _waitingForEngine;
		private IAudioManager _audio;
		private ITextPrinterManager _printers;
		private ICharacterManager _characters;
		private IScriptPlayer _player;
		private ILocalizationManager _l10n;

		private readonly List<FaceCueNaninovelBridge> _bridges = new List<FaceCueNaninovelBridge>();
		private readonly Dictionary<string, FaceCueNaninovelBridge> _bridgeByActor =
			new Dictionary<string, FaceCueNaninovelBridge>(System.StringComparer.Ordinal);
		private readonly List<ICharacterActor> _actors = new List<ICharacterActor>();


		private string[] _keptTags;
		private string[] _keptTagsFrom;

		/// <summary>
		/// The Integration Manager answering Naninovel's events: the first enabled one in the scene, otherwise the one a
		/// bridge or a FaceCue command added. Null when none is enabled.
		/// </summary>
		public static FaceCueNaninovelIntegrationManager Active
		{
			get
			{
				FaceCueNaninovelIntegrationManager made = null;
				for (int i = 0; i < _enabled.Count; i++)
				{
					FaceCueNaninovelIntegrationManager manager = _enabled[i];
					if (manager == null) continue;
					if (!manager.MadeAtRuntime) return manager;
					if (made == null) made = manager;
				}
				return made;
			}
		}

		/// <summary>
		/// Whether a voice a script plays with no author goes to the characters who speak the next line, while it is still
		/// playing when that line starts.
		/// </summary>
		/// <remarks>Read as each line starts. A voice command that names an author is followed by that author either way.</remarks>
		public bool VoicesWithoutAuthorGoToNextLine
		{
			get => _voicesWithoutAuthorGoToNextLine;
			set => _voicesWithoutAuthorGoToNextLine = value;
		}

		/// <summary>
		/// Whether each line a script plays outside dialogue mode is a bark, a one-off line outside a conversation. Off,
		/// those lines are one conversation for as long as their script plays.
		/// </summary>
		/// <remarks>
		/// Read when a line starts. Lines played in dialogue mode belong to dialogue mode's conversation either way.
		/// </remarks>
		public bool LinesOutsideDialogueAreBarks
		{
			get => _linesOutsideDialogueAreBarks;
			set => _linesOutsideDialogueAreBarks = value;
		}

		/// <summary>
		/// How many lines ahead each character is told which of its lines may come next in the script being played: 0 for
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
		/// <remarks>
		/// Read from the next line on. A third speaker leaves whom each line is for unknown again, and so does a line two
		/// characters speak together.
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
		/// How long a voice that a voice command or your own code names has to start playing, in seconds of real time. A voice
		/// that hasn't started by then isn't followed, and no mouth moves with it.
		/// </summary>
		/// <remarks>
		/// Read as each such voice is named. A print's own voice is followed as the print starts and needs no wait. Raise it for a
		/// game that loads a line's voice before playing it. Negative values are taken as zero.
		/// </remarks>
		public float VoiceStartWait
		{
			get => _voiceStartWait;
			set => _voiceStartWait = Mathf.Max(0f, value);
		}

		/// <summary>
		/// Whether FaceCue takes its tags out of the text the player reads: every text Naninovel shows.
		/// </summary>
		/// <remarks>
		/// Read each time Naninovel shows a text. While true, each text goes through <see cref="FaceCueDisplayText.Clean"/>,
		/// a <see cref="FaceCueDisplayText.Cleaner"/> of your own included, and Naninovel's own tags and rich text stay. False
		/// leaves Naninovel's text exactly as it is. The lines are handed to a cleaner with their kind and conversation
		/// unspecified, since Naninovel does not say where a text is shown.
		/// </remarks>
		public bool CleanShownText
		{
			get => _cleanShownText;
			set => _cleanShownText = value;
		}

		/// <summary>
		/// Makes the text shown for a line the way this manager shows it: with <see cref="CleanShownText"/> on, the line
		/// cleaned through <see cref="FaceCueDisplayText.Clean"/> with the tags <see cref="KeepTags"/> keeps, otherwise the
		/// line as it is.
		/// </summary>
		/// <param name="text">The line as Naninovel holds it, FaceCue's tags included.</param>
		/// <param name="kind">Where the line is about to be shown.</param>
		/// <returns>The text to show. Null or empty text comes back as it is.</returns>
		/// <remarks>
		/// For text Naninovel never shows itself, such as a backlog or a dialogue UI of your own. It follows this manager's
		/// settings whether or not the manager is enabled.
		/// </remarks>
		/// <example>
		/// <code>
		/// FaceCueNaninovelIntegrationManager manager = FaceCueNaninovelIntegrationManager.Active;
		/// if (manager != null)
		///     backlogText.text = manager.CleanForDisplay(entryText, DisplayTextKind.Subtitle);
		/// </code>
		/// </example>
		public string CleanForDisplay(string text, DisplayTextKind kind) => CleanText(text, this, kind);

		/// <summary>
		/// Tag names that stay in the text the player reads, such as the tags of a text-animation asset. Matched without
		/// regard to case.
		/// </summary>
		/// <remarks>
		/// Every other tag that isn't rich text or one of Naninovel's own is taken out of the text before it is shown,
		/// FaceCue's own tags among them. Null keeps only those. Read each time Naninovel shows a text.
		/// </remarks>
		public string[] KeepTags
		{
			get => _keepTags;
			set => _keepTags = value ?? System.Array.Empty<string>();
		}

		/// <summary>Whether a bridge made this manager because the scene had none.</summary>
		public bool IsMadeAtRuntime => MadeAtRuntime;

		/// <summary>
		/// Adds a character to the participants of the conversation FaceCue is following.
		/// </summary>
		/// <param name="character">The character to add.</param>
		/// <remarks>
		/// For someone who takes part without a line and without being on stage, such as a character listening from off
		/// screen. From now until the conversation ends, every character in it is told the added one takes part, and the
		/// added character is told about the conversation too. FaceCue follows one Naninovel conversation at a time, the
		/// one the lines being printed belong to. Nothing happens while no conversation is running, which the editor's
		/// Console reports once, during a bark, or for a null character.
		/// </remarks>
		/// <seealso cref="RemoveParticipant(FaceCueCharacter)"/>
		public void AddParticipant(FaceCueCharacter character)
		{
			if (character != null) AddParticipant(character.transform);
		}

		/// <summary>
		/// Adds an object to the participants of the conversation FaceCue is following, for a participant with no FaceCue
		/// Brain.
		/// </summary>
		/// <param name="participant">The object that stands for the participant.</param>
		/// <remarks>
		/// A character with a FaceCue Naninovel Bridge on the object, above it or below it joins as that character, and a
		/// FaceCue character on the object as itself.
		/// </remarks>
		public void AddParticipant(Transform participant) => AddToConversation(participant);

		/// <summary>
		/// Removes a character from the participants of the conversation FaceCue is following.
		/// </summary>
		/// <param name="character">The character to remove.</param>
		/// <remarks>
		/// The character stops being told about the conversation at once, even one on stage or one the lines name, and the
		/// others stop counting it among the participants. It joins again if it later speaks, is spoken to or is asked to
		/// choose.
		/// </remarks>
		/// <seealso cref="AddParticipant(FaceCueCharacter)"/>
		public void RemoveParticipant(FaceCueCharacter character)
		{
			if (character != null) RemoveParticipant(character.transform);
		}

		/// <summary>
		/// Removes an object from the participants of the conversation FaceCue is following.
		/// </summary>
		/// <param name="participant">The object to remove.</param>
		public void RemoveParticipant(Transform participant) => RemoveFromConversation(participant);

		/// <inheritdoc/>
		protected override string ConversationPrefix => Prefix;

		internal static FaceCueNaninovelIntegrationManager MakeDefault(bool forCommand = false)
		{
			return MakeDefaultManager<FaceCueNaninovelIntegrationManager>("FaceCue Naninovel Integration Manager",
				"Naninovel Integration Manager Added With the Default Settings.",
				(forCommand ? "A FaceCue Naninovel command ran" : "A FaceCue Naninovel Bridge started") +
				" with no FaceCue Naninovel Integration Manager in the scene, so one was " +
				"added for it, with the default settings. To choose its settings, add one to the scene that starts Naninovel.");
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_enabled.Clear();
			NaninovelRuntimeChecks.ResetForTests();
		}

		private void OnEnable()
		{
			if (!_enabled.Contains(this)) _enabled.Add(this);
			if (!MadeAtRuntime) StepAsideMadeOnes();
			if (Active == this) FindBridges();
			Engine.OnDestroyed += OnEngineDestroyed;
			if (Engine.Initialized) Hook();
			else
			{
				_waitingForEngine = true;
				Engine.OnInitializationFinished += OnEngineReady;
			}
			StartFollowingVoiceLanguage();
		}

		private void OnDisable()
		{
			if (_waitingForEngine)
			{
				_waitingForEngine = false;
				Engine.OnInitializationFinished -= OnEngineReady;
			}
			Engine.OnDestroyed -= OnEngineDestroyed;
			Unhook(true);
			EndCommandEffects();
			StopFollowingVoiceLanguage();
			_enabled.Remove(this);
			for (int i = 0; i < _bridges.Count; i++)
				if (_bridges[i] != null) _bridges[i].Detach(this);
			_bridges.Clear();
			_bridgeByActor.Clear();


			FaceCueNaninovelIntegrationManager next = Active;
			if (next != null && next != this) next.FindBridges();
		}


		private void StepAsideMadeOnes()
		{
			for (int i = _enabled.Count - 1; i >= 0; i--)
			{
				FaceCueNaninovelIntegrationManager made = _enabled[i];
				if (made == null || made == this || !made.MadeAtRuntime) continue;
				made.enabled = false;
				Destroy(made.gameObject);
			}
		}

		private void OnEngineReady()
		{
			_waitingForEngine = false;
			Engine.OnInitializationFinished -= OnEngineReady;
			Hook();
		}


		private void OnEngineDestroyed()
		{
			Unhook(true);
			if (!isActiveAndEnabled || _waitingForEngine) return;
			_waitingForEngine = true;
			Engine.OnInitializationFinished += OnEngineReady;
		}

		private void Hook()
		{
			if (_hooked) return;
			_audio = Engine.GetService<IAudioManager>();
			_printers = Engine.GetService<ITextPrinterManager>();
			_characters = Engine.GetService<ICharacterManager>();
			_player = Engine.GetService<IScriptPlayer>();
			_l10n = Engine.GetService<ILocalizationManager>();
			if (_audio == null || _printers == null || _characters == null || _player == null) return;

			_hooked = true;
			_printers.OnPrintStarted += OnPrintStarted;
			_characters.OnActorAdded += OnActorChanged;
			_characters.OnActorRemoved += OnActorChanged;
			HookVoices();
			HookFacts();
			HookCommands();
			RefreshVoiceLanguage();
		}

		private void Unhook(bool releaseNow)
		{
			if (!_hooked) return;
			_hooked = false;
			UnhookCommands();
			UnhookFacts();
			UnhookVoices(releaseNow);
			if (_printers != null) _printers.OnPrintStarted -= OnPrintStarted;
			if (_characters != null)
			{
				_characters.OnActorAdded -= OnActorChanged;
				_characters.OnActorRemoved -= OnActorChanged;
			}
			_audio = null;
			_printers = null;
			_characters = null;
			_player = null;
			_l10n = null;
			_bridgeByActor.Clear();
		}



		internal void Register(FaceCueNaninovelBridge bridge)
		{
			if (bridge == null) return;
			if (!_bridges.Contains(bridge)) _bridges.Add(bridge);
			_bridgeByActor.Clear();
			bridge.AttachTo(this);
		}

		internal void Unregister(FaceCueNaninovelBridge bridge)
		{
			if (!_bridges.Remove(bridge)) return;
			_bridgeByActor.Clear();
		}

		private void FindBridges()
		{

#if UNITY_6000_6_OR_NEWER
			var found = FindObjectsByType<FaceCueNaninovelBridge>();
#elif UNITY_2023_1_OR_NEWER
			var found = FindObjectsByType<FaceCueNaninovelBridge>(FindObjectsSortMode.None);
#else
			var found = FindObjectsOfType<FaceCueNaninovelBridge>();
#endif
			for (int i = 0; i < found.Length; i++)
				if (found[i].isActiveAndEnabled) Register(found[i]);
		}


		private void OnActorChanged(string actorId) => _bridgeByActor.Clear();



		internal FaceCueNaninovelBridge BridgeFor(string actorId)
		{
			if (string.IsNullOrEmpty(actorId) || _characters == null) return null;
			if (_bridgeByActor.TryGetValue(actorId, out FaceCueNaninovelBridge kept))
			{
				if (kept == null || kept.isActiveAndEnabled) return kept;
			}

			FaceCueNaninovelBridge found = null;
			IActor actor = _characters.GetActor(actorId);
			GameObject root = actor is MonoBehaviourActor<CharacterMetadata> placed ? placed.GameObject
				: actor is Component component ? component.gameObject : null;
			if (root != null)
			{
				found = root.GetComponentInChildren<FaceCueNaninovelBridge>();
				if (found != null && !_bridges.Contains(found)) found = null;
			}
			_bridgeByActor[actorId] = found;
			return found;
		}


		private FaceCueNaninovelBridge BridgeOf(FaceCueCharacter character)
		{
			if (character == null) return null;
			for (int i = 0; i < _bridges.Count; i++)
				if (_bridges[i] != null && _bridges[i].isActiveAndEnabled && ReferenceEquals(_bridges[i].Character, character))
					return _bridges[i];
			return null;
		}


		private void CollectVisible(List<FaceCueNaninovelBridge> into)
		{
			_actors.Clear();
			_characters.CollectActors(_actors);
			for (int i = 0; i < _actors.Count; i++)
			{
				ICharacterActor actor = _actors[i];
				if (actor == null || !actor.Visible) continue;
				FaceCueNaninovelBridge bridge = BridgeFor(actor.Id);
				if (bridge != null && !into.Contains(bridge)) into.Add(bridge);
			}
			_actors.Clear();
		}



		internal static string CleanText(string text) => CleanText(text, Active, default);


		internal static string CleanText(string text, FaceCueNaninovelIntegrationManager manager, DisplayTextKind kind = default)
		{
			if (string.IsNullOrEmpty(text)) return text;
			if (manager != null && !manager._cleanShownText) return text;
			return FaceCueDisplayText.Clean(new FaceCueDisplayLine
			{
				Text = text,
				Kind = kind,
				Options = new TagStripOptions { AlsoKeep = manager != null ? manager.KeptTags : NaninovelText.DisplayTagNames },
			});
		}

		private string[] KeptTags
		{
			get
			{
				if (_keptTags != null && ReferenceEquals(_keptTagsFrom, _keepTags)) return _keptTags;
				string[] user = _keepTags ?? System.Array.Empty<string>();
				var kept = new string[NaninovelText.DisplayTagNames.Length + user.Length];
				NaninovelText.DisplayTagNames.CopyTo(kept, 0);
				user.CopyTo(kept, NaninovelText.DisplayTagNames.Length);
				_keptTags = kept;
				_keptTagsFrom = _keepTags;
				return kept;
			}
		}



		/// <inheritdoc/>
		protected override bool TryGetToolVoiceLanguage(out string language)
		{
			language = "";
			if (_audio == null) return false;

			string locale = _audio.VoiceLocale;
			if (string.IsNullOrEmpty(locale) && _l10n != null) locale = _l10n.SelectedLocale;
			language = locale ?? "";
			return true;
		}

		/// <inheritdoc/>
		/// <remarks>Naninovel's recordings share one name in every locale, so their names carry no ending.</remarks>
		protected override string LanguageEndingFor(string language) => "";
	}
}
#endif
