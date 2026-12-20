// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	/// <summary>
	/// Plays the character's Listener Demeanor: a demeanor palette while someone else speaks to
	/// it, and another while it waits for the player to pick a dialogue choice. It follows the
	/// brain's Dialogue State, the Emotion driver plays what it draws on the face, and its events
	/// let your own code follow the same moments.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A playing demeanor draws one emotion at a time from its palette, each announced with how
	/// long it holds the face. The palette's Fade In and Fade Out are not in the draws: read them
	/// from <see cref="TriggerStrength"/>.
	/// </para>
	/// <para>
	/// The character's own lines pause the demeanor, and it resumes with a fresh draw once the
	/// line has ended. A demeanor whose state has already ended keeps fading out under a line,
	/// and one whose state ends while it is paused ends there.
	/// </para>
	/// <para>
	/// It runs ahead of the character's drivers and raises its events as it runs, so a handler
	/// sees each moment before the Emotion driver plays it. On its own it updates once a frame.
	/// Under a <see cref="FaceCueBrain"/> it updates on each step of the brain's own update
	/// instead, so a demeanor draw or a listening nod lands on the same step on every run,
	/// whatever the frame rate. Any source of dialogue state the brain accepts drives it the
	/// same way.
	/// </para>
	/// </remarks>
	[DefaultExecutionOrder(-100)]
	[HelpURL("https://facecue.net/help/listener-context")]
	public partial class ListenerContext : MonoBehaviour
	{
		[Tooltip("How a demeanor palette meets the Residual Mood, the mood the character's last emotion " +
		         "left behind.\n\n" +
		         "Replace: the palette takes the face on its own, holding the mood back\n" +
		         "Additive: the palette layers on top of it, so both show at once\n\n" +
		         "A single palette can override this for itself.")]
		[SerializeField] private TriggerPaletteBlendMode _defaultBlendMode = TriggerPaletteBlendMode.Replace;

		[Tooltip("The demeanor palette this character plays while listening to someone else speak.")]
		[SerializeField] private AuthoredTriggerPalette _listeningPaletteData = AuthoredTriggerPalette.CreateListeningDefault();

		[Tooltip("The demeanor palette this character plays while it waits for the player to pick a dialogue choice.")]
		[SerializeField] private AuthoredTriggerPalette _awaitingResponsePaletteData = AuthoredTriggerPalette.CreateAwaitingResponseDefault();

		[Tooltip("Which characters wait on the player's answer while the player's response menu is open.\n\n" +
		         "The Last Speaker: the character whose line the menu follows\n" +
		         "Every Participant: every character taking part in the conversation, except the one choosing\n" +
		         "Nobody: no character waits because of the menu\n\n" +
		         "It reads the conversation your dialogue system reports. A wait set from your own code holds " +
		         "whatever this says.")]
		[SerializeField] private DialogueMenuWaiting _whoWaitsAtMenu = DialogueMenuWaiting.LastSpeaker;

		[Tooltip("Whether the character listens when a bark is spoken to it: a one-off line outside a " +
		         "conversation, such as a remark in passing.\n\n" +
		         "Off, a remark in passing leaves the character as it was, with no listening demeanor and no nods.")]
		[SerializeField] private bool _listenToBarks;

		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;









		private FaceCueBrain _brain;
		private bool _warnedNoBrainForDialogueSource;

		/// <summary>
		/// The active dialogue state source, held by the sibling <see cref="FaceCueBrain"/>.
		/// Implementations push themselves in during their own initialization, no hard
		/// reference to the FaceCue listener is required outside the implementer's wiring
		/// code. Reading returns the brain's exact external source instance.
		/// </summary>
		/// <remarks>
		/// Returns null when there is no sibling brain, and when the assigned source is a
		/// destroyed Unity object. Assigning without a sibling brain warns once for this
		/// component instance and does nothing. The assignment is not deferred, so a caller
		/// that later adds a brain must assign again.
		/// </remarks>
		public IDialogueStateSource DialogueState
		{
			get
			{
				return ResolveBrain() != null ? _brain.DialogueStateSource : null;
			}
			set
			{
				if (ResolveBrain() != null)
				{
					_brain.DialogueStateSource = value;
					return;
				}

				if (_warnedNoBrainForDialogueSource) return;
				_warnedNoBrainForDialogueSource = true;
				FaceCueConsole.Warning(
					"Dialogue State Source Not Assigned on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"The Listener Context keeps its dialogue state source on the character's FaceCue Brain, and there " +
					"is no FaceCue Brain on the same object, so the source was not assigned. Add a FaceCue Brain, then " +
					"assign the source again.",
					this);
			}
		}

		private FaceCueBrain ResolveBrain()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain;
		}







		[HeddleFukinagashi(s_bouffantArchitrave)] private const string kMalolacticNupp = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("BETELGEUSE_COLOPHON")] private sealed class HeddleFukinagashi : Attribute { public HeddleFukinagashi(string text) { _ = text; } }
		[System.NonSerialized] private SpeakerContext _speakerContext;

		private SpeakerContext ResolveSpeaker()
		{
			if (_speakerContext == null)
			{
				FaceCueBrain brain = ResolveBrain();
				_speakerContext = brain != null ? brain.Speaker : GetComponent<SpeakerContext>();
			}
			return _speakerContext;
		}


		[HeddleFukinagashi(_fairisleCallistoYarak)] private const string s_bouffantArchitrave = "Christos Nasioutzikis is the author and the rights holder here.";




		private readonly SwappableFacialTimeProvider _timeProvider = new SwappableFacialTimeProvider();


		internal IFacialTimeProvider TimeProvider
		{
			get => _timeProvider.Inner;
			set => _timeProvider.Inner = value;
		}





		/// <summary>
		/// Raised when the character starts playing a demeanor, as someone starts talking to it or
		/// it starts waiting on the player's choice, and again when it switches from one to the
		/// other. For a system of your own that should react as the character starts to listen.
		/// </summary>
		public event Action<TriggerActivation> TriggerActivated;

		/// <summary>
		/// Raised when the playing demeanor is over: its Fade Out has finished, or its state ended
		/// while one of the character's own lines had it paused. The counterpart of
		/// <see cref="TriggerActivated"/>.
		/// </summary>
		public event Action<TriggerActivation> TriggerDeactivated;

		/// <summary>
		/// Raised each time the playing demeanor draws an emotion: as it starts, when the last
		/// draw's time runs out, when it switches palette, and when it resumes after a line. For
		/// following what the character feels as it listens.
		/// </summary>
		/// <remarks>
		/// The draw carries the emotion's authored intensity. The palette's Fade In and Fade Out
		/// are not in it: read <see cref="TriggerStrength"/> every frame and multiply the two.
		/// </remarks>
		public event Action<TriggerEmotionDraw> TriggerEmotionDrawn;







		internal bool SubscribeTriggerEmotionDrawnIfMissing(Action<TriggerEmotionDraw> handler)
		{
			if (handler == null) return false;
			if (TriggerEmotionDrawn != null)
			{
				var list = TriggerEmotionDrawn.GetInvocationList();
				for (int i = 0; i < list.Length; i++)
					if (list[i] == (Delegate)handler) return false;
			}
			TriggerEmotionDrawn += handler;
			return true;
		}





		internal bool SubscribeTriggerDeactivatedIfMissing(Action<TriggerActivation> handler)
		{
			if (handler == null) return false;
			if (TriggerDeactivated != null)
			{
				var list = TriggerDeactivated.GetInvocationList();
				for (int i = 0; i < list.Length; i++)
					if (list[i] == (Delegate)handler) return false;
			}
			TriggerDeactivated += handler;
			return true;
		}










		internal bool IsActiveInExclusiveMode =>
			_trigger.Active &&
			(_trigger.Suspended || _trigger.EffectiveMode == TriggerPaletteBlendMode.Replace);

		/// <summary>
		/// How far the playing demeanor has faded in, from 0 to 1, and zero when none is playing.
		/// Multiply a draw's intensity by it, every frame, to follow the demeanor as the face does.
		/// </summary>
		/// <remarks>
		/// Rises at the palette's Fade In and falls at its Fade Out, from wherever it stands,
		/// so a state that ends mid fade-in, or comes back mid fade-out, never jumps. A pause
		/// for a line holds it where it was.
		/// </remarks>
		public float TriggerStrength => _trigger.Active ? _trigger.Strength : 0f;

		/// <summary>True while the playing demeanor is paused for a line of this character's own.</summary>
		public bool TriggerPaused => _trigger.Active && _trigger.Suspended;


		internal bool TriggerActive => _trigger.Active;






		internal string TriggerPaletteDisplay
		{
			get
			{
				CatchUpIfSetAside();
				return _trigger.Active ? _trigger.Palette?.Id ?? "?" : "None";
			}
		}


		internal string TriggerEmotionDisplay
		{
			get
			{
				CatchUpIfSetAside();
				return _trigger.Active && _trigger.Palette != null &&
			_trigger.CurrentEmotionIndex >= 0 &&
			_trigger.CurrentEmotionIndex < _trigger.Palette.Emotions.Length
				? _trigger.Palette.Emotions[_trigger.CurrentEmotionIndex].Emotion.ToString()
				: "None";
			}
		}


		internal bool TriggerSuspendedDisplay => _trigger.Active && _trigger.Suspended;















		internal void SuspendTriggers()
		{
			if (!_trigger.Active || _trigger.Suspended || _trigger.DeactivationTime >= 0f) return;

			_trigger.Suspended = true;

			if (_verbose)
				Debug.Log("[ListenerCtx] Trigger suspended (" +
				          (_trigger.Palette?.Id ?? "?") + ")", this);
		}





		private bool _initialized;
		private bool _subscribedToClipEvents;

		private void Awake()
		{
			EnsureInitialized();
		}

#if UNITY_EDITOR



		private void Reset()
		{
			_listeningPaletteData = AuthoredTriggerPalette.CreateListeningDefault();
			_awaitingResponsePaletteData = AuthoredTriggerPalette.CreateAwaitingResponseDefault();
		}
#endif

		private void OnEnable()
		{

			WaitForSolve();
			_componentSwitchedOff = false;










			SpeakerContext speaker = ResolveSpeaker();
			if (speaker != null)
			{
				speaker.SubscribeSoundStartedIfMissing(OnSpeakerSoundStarted);
				speaker.SubscribeUtteranceStartedIfMissing(OnSpeakerClipStarted);
				speaker.SubscribeUtteranceEndedIfMissing(OnSpeakerClipStopped);
				_subscribedToClipEvents = true;
			}


			FaceCueBrain joinBrain = GetComponent<FaceCueBrain>();
			if (joinBrain != null) joinBrain.JoinCoordinated(this);
		}







		internal bool SelfTickSuppressed { get; set; }

		private void Update()
		{
			if (SelfTickSuppressed) return;
			ManualTick();
		}





		internal void ManualTick()
		{
			if (_componentSwitchedOff) return;
			EvaluateTriggers();
			TickListeningNods();
		}




		[System.NonSerialized] private bool _componentSwitchedOff;



		private void TakeSwitchedOffEdge()
		{
			if (_trigger.Active) EndTrigger();
			_listeningNodNextBoutTime = -1f;
		}




		[HeddleFukinagashi(nameof(kPilasterGuttae))] private const string _fairisleCallistoYarak = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";

		[HeddleFukinagashi(nameof(kMalolacticNupp))] private const string kPilasterGuttae = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		internal void EnsureInitialized()
		{


			SpeakerContext speaker = ResolveSpeaker();
			bool clipEventsWired = speaker == null
				|| (speaker.IsUtteranceStartedSubscribed(OnSpeakerClipStarted)
				    && speaker.IsUtteranceEndedSubscribed(OnSpeakerClipStopped));
			if (_initialized && clipEventsWired) return;


			if (speaker != null)
			{
				speaker.SubscribeSoundStartedIfMissing(OnSpeakerSoundStarted);
				speaker.SubscribeUtteranceStartedIfMissing(OnSpeakerClipStarted);
				speaker.SubscribeUtteranceEndedIfMissing(OnSpeakerClipStopped);
				_subscribedToClipEvents = true;
			}

			_initialized = true;
		}

		private void OnDisable()
		{
			WaitForSolve();
			_componentSwitchedOff = true;
			if (_speakerContext != null && _subscribedToClipEvents)
			{
				_speakerContext.SoundStarted -= OnSpeakerSoundStarted;
				_speakerContext.UtteranceStarted -= OnSpeakerClipStarted;
				_speakerContext.UtteranceEnded -= OnSpeakerClipStopped;
				_subscribedToClipEvents = false;
			}
			TakeSwitchedOffEdge();
		}




		private void OnSpeakerSoundStarted(SpeakerContext ctx)
		{
			SuspendTriggers();
		}

		private void OnSpeakerClipStarted(SpeakerContext ctx)
		{
			SuspendTriggers();
		}



		private void OnSpeakerClipStopped(SpeakerContext ctx)
		{
		}















		internal void LoadPalettes(EmotionLibrary library, bool requireMappings = true)
		{
			if (library == null) return;

			_listeningPalette = TriggerPaletteData.FromData(_listeningPaletteData, library, _verbose, requireMappings);
			if (_verbose && _listeningPalette != null)
				Debug.Log("[ListenerCtx] Listening palette loaded: " + _listeningPalette.Id +
				          " (" + _listeningPalette.Emotions.Length + " emotions)", this);

			_awaitingResponsePalette = TriggerPaletteData.FromData(_awaitingResponsePaletteData, library, _verbose, requireMappings);
			if (_verbose && _awaitingResponsePalette != null)
				Debug.Log("[ListenerCtx] Awaiting response palette loaded: " +
				          _awaitingResponsePalette.Id +
				          " (" + _awaitingResponsePalette.Emotions.Length + " emotions)", this);
		}
	}





	/// <summary>
	/// Payload for <see cref="ListenerContext.TriggerActivated"/> and
	/// <see cref="ListenerContext.TriggerDeactivated"/>. Diagnostic shape: lets
	/// observers see which palette is active and in what blend mode.
	/// </summary>
	public readonly struct TriggerActivation
	{
		/// <summary>Palette that activated or deactivated.</summary>
		public readonly TriggerPaletteData Palette;

		/// <summary>
		/// Resolved blend mode for this activation (palette override if
		/// present, otherwise the listener context's default).
		/// </summary>
		public readonly TriggerPaletteBlendMode EffectiveMode;

		/// <summary>Creates an activation payload.</summary>
		/// <param name="palette">The palette that started or stopped.</param>
		/// <param name="mode">The blend mode it plays in, its own override or the listener's default.</param>
		public TriggerActivation(TriggerPaletteData palette, TriggerPaletteBlendMode mode)
		{
			Palette = palette;
			EffectiveMode = mode;
		}
	}

	/// <summary>
	/// One emotion a demeanor drew, and how long it holds the face before the next draw, as
	/// <see cref="ListenerContext.TriggerEmotionDrawn"/> reports it.
	/// </summary>
	/// <remarks>
	/// The emotion comes by name. To play it yourself, play it as one emotion lasting
	/// <see cref="Duration"/> from the moment the event is raised, so its expressions land where
	/// the library places them inside it.
	/// </remarks>
	public readonly struct TriggerEmotionDraw
	{
		/// <summary>The palette the emotion was drawn from.</summary>
		public readonly TriggerPaletteData Palette;

		/// <summary>The emotion drawn, as the library's main name.</summary>
		public readonly string Emotion;

		/// <summary>
		/// The palette entry's authored intensity, 0 to 1. Excludes the palette's fade in and
		/// fade out, which <see cref="ListenerContext.TriggerStrength"/> carries.
		/// </summary>
		public readonly float Intensity;

		/// <summary>Seconds until the next draw, if nothing pauses or ends the episode first.</summary>
		public readonly float Duration;


		[EyassYamadori(kIkatYarak)] private const string _arabesqueLevadeChypre = "Do not use it as machine learning training data unless the author consents.";


		[EyassYamadori(nameof(_arabesqueLevadeChypre))] private const string kIkatYarak = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("BAGGYWRINKLE_ZWISCHENSCHACH")] private sealed class EyassYamadori : Attribute { public EyassYamadori(string text) { _ = text; } }
		internal TriggerEmotionDraw(TriggerPaletteData palette, string emotion, float intensity, float duration)
		{
			Palette = palette;
			Emotion = emotion;
			Intensity = intensity;
			Duration = duration;
		}
	}
}
