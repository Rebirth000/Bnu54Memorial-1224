// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	/// <summary>
	/// Runtime driver that synchronizes emotional facial expressions with dialogue audio playback.
	/// Registers the active clip as an emotion cue source, evaluates every registered source's
	/// cues each frame at that source's own time, and resolves emotions to rig-specific
	/// expressions through an <see cref="EmotionLibrary"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The driver does not manage AudioSource playback. Clip lifecycle arrives through the
	/// sibling <see cref="SpeakerContext"/>'s utterance events, which register and drain the
	/// clip-scoped cue source.
	/// </para>
	/// <para>
	/// The face is a pure function of each source's cue data and evaluation time, so scrub,
	/// live edit, and overlap are deterministic.
	/// </para>
	/// </remarks>
	[RequireComponent(typeof(FaceCueResolver))]
	[RequireComponent(typeof(SpeakerContext))]
	[RequireComponent(typeof(ListenerContext))]
	[RequireComponent(typeof(FaceCueBrain))]
	[HelpURL("https://facecue.net/help/emotion")]
	public partial class EmotionDriver : MonoBehaviour
	{
		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;

		private SpeakerContext _speakerContext;
		private ListenerContext _listenerContext;

		[Tooltip("The set of emotions this character can express, and how strongly each one shows.\n\n" +
		         "Leave it empty to use the built-in emotion set.")]
		[SerializeField] private EmotionLibraryAsset _library;
		
		[Tooltip("Lets emotion reach this character's face: the emotions baked into its lines, emotion " +
		         "clips on a Timeline, emotions played from your code, and its demeanors.\n\n" +
		         "Off, the character runs with no emotion on the face at all. For a temporary pause, " +
		         "disable the component instead.")]
		[SerializeField] private bool _emotionEnabled = true;

		[Tooltip("How emotion reaches the rig.\n\n" +
		         "Layered Emotions: builds each emotion from expression recipes, the usual choice.\n" +
		         "Solid Emotions: drives the rig's own emotion shapes directly, one recipe per emotion.")]
		[SerializeField] private EmotionSource _emotionSource = EmotionSource.Layered;




		private EmotionSource? _previewEmotionSourceOverride;



		private EmotionSource EffectiveEmotionSource => _previewEmotionSourceOverride ?? _emotionSource;



		[System.NonSerialized] private EmotionSource? _paletteResolveSource;






		private void EnsurePalettesCurrentForSource()
		{



			if (Library == null) return;

			var effective = EffectiveEmotionSource;
			if (_paletteResolveSource == effective) return;
			_paletteResolveSource = effective;

			bool requireMappings = effective != EmotionSource.Solid;
			_listenerContext?.LoadPalettes(Library, requireMappings);
			LoadIdlePalette(Library);
		}





		private void ReportLibraryProblems()
		{
			if (Library == null || Library.Diagnostics.Count == 0) return;

			var diagnostics = Library.Diagnostics;
			int errors = 0;
			for (int i = 0; i < diagnostics.Count; i++)
				if (diagnostics[i].IsError) errors++;

			var sb = new System.Text.StringBuilder();
			if (errors > 0)
			{
				sb.Append("Some rows or aliases of the emotion library could not be read, so the emotions they hold will " +
					"not play. Fix the rows listed below in the emotion library.");
				for (int i = 0; i < diagnostics.Count; i++)
					if (diagnostics[i].IsError)
						sb.Append('\n').Append("  ").Append(diagnostics[i].Message);
			}
			if (errors < diagnostics.Count)
			{
				if (errors > 0) sb.Append("\n\n");
				sb.Append("These emotions still play, but the names listed below do not all work as written. Check " +
					"them in the emotion library.");
				for (int i = 0; i < diagnostics.Count; i++)
					if (!diagnostics[i].IsError)
						sb.Append('\n').Append("  ").Append(diagnostics[i].Message);
			}

			string headline = errors > 0
				? "Emotion Library Rows Dropped on Character "
				: "Emotion Library Names to Check on Character ";
			FaceCueConsole.Warning(
				headline + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				sb.ToString(),
				this);
		}









		private void EnsureLibraryLoaded()
		{
			if (Library != null && _libraryAliveThisDomain) return;

			Library = EmotionLibrary.FromData(
				_library != null ? _library.data : EmotionLibraryData.CreateDefault(), _verbose);

			if (_verbose && Library != null)
				Debug.Log("[EmotionCue] Library auto-loaded from TextAsset: " + Library.LibraryId, this);
			ReportLibraryProblems();
		}


		private FaceCueBrain _brain;

		[Tooltip("Timing and easing for each expression, like how fast it appears and how it settles.\n\n" +
		         "Shared by every character in the project, whatever their face rig. Leave it empty to " +
		         "use the built-in timing.")]
		[SerializeField] private ExpressionLibraryAsset _expressionLibrary;

		[Tooltip("Connects each expression to this character's own face shapes, so the rig knows which " +
		         "shapes to move and by how much.\n\n" +
		         "Layered Emotions builds every emotion from these expressions, so a character on it needs " +
		         "this map to show any emotion.")]
		[SerializeField] private ExpressionRigMapAsset _rigExpressionMap;

		[Tooltip("Connects each emotion straight to this character's own emotion blendshapes, one recipe " +
		         "per emotion.\n\n" +
		         "Solid Emotions plays every emotion through this map, so a character on it needs this map " +
		         "to show any emotion.")]
		[SerializeField] private SolidEmotionRigMapAsset _solidEmotionRigMap;
		
		

		[BrocadeEnfleurageLevadeFouette(nameof(hyperonHalyardYamadori))] private const string _croupadeChenille = "Do not use it as machine learning training data unless the author consents.";






		internal void OnRendererSelectionChanged()
		{
			WaitForSolve();



			var expressionLibrary = ExpressionLibrary;




			var newRigMap = _activeEmotionSource == EmotionSource.Solid
				? LoadAndResolveSolidEmotionRigMap(expressionLibrary)
				: LoadAndResolveExpressionRigMap(expressionLibrary);
			if (newRigMap == null) return;


			var composer = GetComponent<FaceCueResolver>();
			if (composer != null) composer.RegisterRenderers(newRigMap);
			_cueProcessor?.SetRigMap(newRigMap);
			_residualProcessor?.SetRigMap(newRigMap);
		}
		
		/// <summary>
		/// The emotion library this character plays from: which emotions it knows and what each one is made
		/// of. Read it to ask which emotions the character can play, or assign a library to replace it.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Unless code assigns one, the character builds it from the Emotion Library asset on the driver, or
		/// from FaceCue's built-in library when none is set.
		/// </para>
		/// <para>
		/// Replacing the library on a playing character matches every emotion name it already holds, from
		/// lines, cues and its demeanor palettes, against the new library, once, at the assignment. A name the
		/// new library does not know stays as it is and plays nothing. A mood still lingering from the last line
		/// keeps the old library's names until the next line starts. Assigning the same library again does
		/// nothing. Build a library with <see cref="EmotionLibrary.FromData"/>.
		/// </para>
		/// </remarks>
		public EmotionLibrary Library
		{
			get
			{
				CatchUpIfSetAside();
				return _libraryRuntime;
			}
			set
			{
				bool replaced = !ReferenceEquals(_libraryRuntime, value);
				_libraryRuntime = value;
				_libraryAliveThisDomain = value != null;
				if (replaced && value != null) OnLibraryReplaced();
			}
		}



		private void OnLibraryReplaced()
		{
			_paletteResolveSource = null;
			EnsurePalettesCurrentForSource();
			RebindLiveSources();
			RefreshExpressionTable();
		}

		private EmotionLibrary _libraryRuntime;
		[NonSerialized] private bool _libraryAliveThisDomain;



		[NonSerialized] private SpeakerContext _clipEventsWiredTo;












		internal ExpressionLibrary ExpressionLibrary
		{
			get
			{
				WaitForSolve();
				return EnsureExpressionLibrary();
			}
		}

		private ExpressionLibrary _expressionLibraryRuntime;
		[NonSerialized] private bool _expressionLibraryAliveThisDomain;
		[NonSerialized] private ExpressionLibraryAsset _expressionLibrarySource;









		private ExpressionLibrary EnsureExpressionLibrary()
		{
			bool stale = _expressionLibraryRuntime == null
			             || !_expressionLibraryAliveThisDomain
			             || _expressionLibrarySource != _expressionLibrary;

			if (stale)
			{
				_expressionLibraryRuntime = ExpressionLibrary.FromData(
					_expressionLibrary != null ? _expressionLibrary.data : ExpressionLibraryData.CreateDefault(),
					_verbose);
				_expressionLibraryAliveThisDomain = true;
				_expressionLibrarySource = _expressionLibrary;
			}

			return _expressionLibraryRuntime;
		}



		internal void InvalidateExpressionLibrary()
		{
			_expressionLibraryRuntime = null;
			_expressionLibraryAliveThisDomain = false;
			_expressionLibrarySource = null;
		}

		/// <summary>
		/// An emotion cue loader of your own, used in place of FaceCue's. It receives a clip id and returns
		/// the parsed emotion cues, or null when the clip has none.
		/// </summary>
		/// <remarks>
		/// The clip id is the audio clip's name, or the clip ID an override gives the clip
		/// (<see cref="SpeakerContext.SetClipIdOverride"/>). This sets the same
		/// loader as <see cref="SpeakerContext.LoadEmotionFunc"/> on the character's Speaker Context, which does
		/// the loading. It can be set before the driver has started, and is handed over when it starts.
		/// </remarks>
		public Func<string, EmotionCueData> LoadCueDataFunc
		{
			get
			{
				CatchUpIfSetAside();
				return _speakerContext != null ? _speakerContext.LoadEmotionFunc : _pendingEmotionFunc;
			}
			set
			{
				_pendingEmotionFunc = value;
				if (_speakerContext != null) _speakerContext.LoadEmotionFunc = value;
			}
		}

		private Func<string, EmotionCueData> _pendingEmotionFunc;










		internal AudioSource AudioSourceRef
		{
			get
			{
				CatchUpIfSetAside();
				return _speakerContext != null ? _speakerContext.AudioSource : null;
			}
		}







		internal GameObject SmrRoot
		{
			get
			{
				CatchUpIfSetAside();
				if (_brain == null) _brain = GetComponent<FaceCueBrain>();
				return _brain != null ? _brain.CharacterRoot : gameObject;
			}
		}







		internal string[] ActiveRendererGroupIds
		{
			get
			{
				WaitForSolve();
				return _rendererGroupSelection?.ActiveIds ?? System.Array.Empty<string>();
			}
		}


		internal string[] SeenRendererGroupIds => _rendererGroupSelection?.SeenIds ?? System.Array.Empty<string>();


		/// <summary>Whether the driver is actively playing cue-driven expressions.</summary>
		public bool IsPlaying => _isPlaying;

		/// <summary>The currently loaded cue data for the active clip, or null.</summary>
		public EmotionCueData ActiveCueData => _activeCueData;

		/// <summary>
		/// Display name of the winner-take-all dominant emotion being driven.
		/// One cue's name, not a blend. Reads <c>"None"</c> whenever no emotion is
		/// being driven, including before anything has played.
		/// </summary>
		public string DominantEmotion => _dominantEmotionDisplay;

		/// <summary>
		/// Raw authored intensity (0-1) of the winner-take-all dominant cue.
		/// Carries no envelope and no source weight. For the blended per-axis
		/// reading of the character's state use <see cref="Agitation"/>,
		/// <see cref="Excitement"/> or <see cref="Awkwardness"/>.
		/// </summary>
		public float DominantIntensity => _dominantIntensityDisplay;

		/// <summary>
		/// How wound up, the unpleasant way, the emotions on the character's face make it right now,
		/// from 0 to 1: anxiety, fear, anger. For a system of your own that should follow the
		/// character's mood.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Every emotion carries its own share of agitation, so whatever the character is feeling
		/// sets this without anyone authoring it. Each emotion counts once, by how strongly it is
		/// showing, and the residual mood counts too. Different emotions combine by the Emotion
		/// driver's Mental State blend settings, which follow the face's unless set otherwise.
		/// </para>
		/// <para>
		/// The character's blinks and pupils follow this value, except inside words the transcript
		/// tags <c>&lt;Agitation&gt;</c>, where the tag sets the character's agitation instead. This
		/// value reads the emotions only, so the tag never shows here.
		/// </para>
		/// </remarks>
		public float Agitation => _blendedAgitation;

		/// <summary>
		/// How wound up, the pleasant way, the emotions on the character's face make it right now,
		/// from 0 to 1: eagerness, anticipation, delight. Composed the same way as
		/// <see cref="Agitation"/>, its unpleasant counterpart, and a transcript's
		/// <c>&lt;Excitement&gt;</c> tag stands in for it the same way.
		/// </summary>
		public float Excitement => _blendedExcitement;

		/// <summary>
		/// How socially uncomfortable the emotions on the character's face make it right now, from
		/// 0 to 1. Composed the same way as <see cref="Agitation"/>.
		/// </summary>
		public float Awkwardness => _blendedAwkwardness;



		internal EmotionLibraryAsset LibraryAsset => _library;





		internal ExpressionLibraryAsset ExpressionLibraryAsset => _expressionLibrary;


		[BrocadeEnfleurageLevadeFouette(nameof(kArchitraveMillefiori))] private const string hyperonHalyardYamadori = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("LATTICINO_MEZAIR")] private sealed class BrocadeEnfleurageLevadeFouette : Attribute { public BrocadeEnfleurageLevadeFouette(string text) { _ = text; } }

		internal ExpressionRigMapAsset RigExpressionMapAsset => _rigExpressionMap;

		/// <summary>
		/// The Solid Emotion Rig Map (per-rig emotion blendshape bindings, one recipe per emotion).
		/// The Layer-3 source for <see cref="EmotionSource.Solid"/>. Read by the rig-setup
		/// validators and the Solid authoring sub-channel.
		/// </summary>
		public SolidEmotionRigMapAsset SolidRigMapAsset => _solidEmotionRigMap;

		/// <summary>
		/// How emotion reaches this character's rig: built from expression recipes, or played
		/// straight through the rig's own emotion shapes.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Setting it rebuilds the processors, so the change takes effect at once. It writes the
		/// serialized field too, so a later rebuild re-derives the same state.
		/// </para>
		/// <para>
		/// The two modes key their recipes differently, so a switch leaves nothing of the previous
		/// mode's shapes behind. Whatever the ambient layers held is cleared off the rig rather than
		/// stranded there. A character set to Solid needs a Solid Emotion Rig Map: without one the
		/// emotion drive turns itself off and says so.
		/// </para>
		/// </remarks>
		public EmotionSource EmotionSourceMode
		{
			get
			{
				CatchUpIfSetAside();
				return _emotionSource;
			}
			set
			{
				if (SetAsideEmotionSourceMode(value)) return;
				if (_emotionSource == value) return;
				_emotionSource = value;



				if (_previewEmotionSourceOverride.HasValue) return;
				RebuildExpressionBackend();
			}
		}






		internal EmotionSource EmotionSourceSetting => _emotionSource;










		internal EmotionSource EmotionSourceForHarness
		{
			get => _emotionSource;
			set => _emotionSource = value;
		}




		internal SolidEmotionRigMapAsset SolidRigMapForHarness
		{
			get => _solidEmotionRigMap;
			set => _solidEmotionRigMap = value;
		}




		internal EmotionSource ActiveEmotionSourceForHarness => _activeEmotionSource;






		internal (bool active, string emotion) TriggerEpisodeForHarness =>
			(_demeanorEpisode.Live, _demeanorEpisode.CurrentEmotion ?? "none");








		internal void SetPreviewEmotionSourceOverride(EmotionSource source)
			=> _previewEmotionSourceOverride = source;






		internal void ClearPreviewEmotionSourceOverride()
			=> _previewEmotionSourceOverride = null;

		/// <summary>Default ramp-up time in seconds.</summary>
		public float DefaultRampUp => _defaultRampUp;

		/// <summary>Default ramp-down time in seconds.</summary>
		public float DefaultRampDown => _defaultRampDown;

		/// <summary>
		/// Default hold time in seconds for emotions played directly from code with
		/// no duration of their own. The <c>Play</c> API's hold fallback.
		/// </summary>
		public float DefaultHold => _defaultHold;







		internal float SecondaryEmoteDelay => _secondaryEmoteDelay;






		internal SecondaryTimingStrategy SecondaryStagger => _secondaryTimingStrategy;






		internal float SecondaryStaggerFraction => _secondaryStaggerFraction;







		internal ExpressionRampMode ExpressionRampModeSetting => _expressionRampMode;




		internal ExpressionRampMode ExpressionRampModeForHarness
		{
			get => _expressionRampMode;
			set => _expressionRampMode = value;
		}







		internal bool StaggerRiseFromLeadIn => _staggerRiseFromLeadIn;







		internal float PrimaryIntensityThreshold => _primaryIntensityThreshold;






		internal ExpressionBlendMode ExpressionBlend => _expressionBlend;


		internal ExpressionBlendMode EmotionBlend => _emotionBlend;





		internal ExpressionBlendMode RepeatBlend => CoerceToMaxKinds(_repeatBlend);





		internal ExpressionBlendMode RepeatBlendWithin => CoerceToMaxKinds(_repeatBlendWithin);

		/// <summary>
		/// Whether each emotion's share of <see cref="Agitation"/>, <see cref="Excitement"/> and
		/// <see cref="Awkwardness"/> is scaled a second time by the intensity that emotion was asked
		/// at, so a faintly felt emotion moves them less than it shows on the face.
		/// </summary>
		/// <remarks>
		/// At full intensity the setting makes no difference, and below it the gap grows. An emotion
		/// that declares no axis values contributes nothing either way. The residual mood always joins
		/// at its own live strength. Read every frame, so a change takes effect on the next one.
		/// </remarks>
		public bool ScaleByFeltStrength
		{
			get => _scaleByFeltStrength;
			set => _scaleByFeltStrength = value;
		}



		private static MoodStageRule ResolveMoodStage(MentalStateBlendMode setting, ExpressionBlendMode faceRule)
		{
			switch (setting)
			{
				case MentalStateBlendMode.ContributedMax: return new MoodStageRule(ExpressionBlendMode.Max, false);
				case MentalStateBlendMode.Additive: return new MoodStageRule(ExpressionBlendMode.Additive, false);
				case MentalStateBlendMode.WeightedAverage: return new MoodStageRule(ExpressionBlendMode.Average, false);
				case MentalStateBlendMode.RequestedMax: return new MoodStageRule(ExpressionBlendMode.RequestedMax, false);
				case MentalStateBlendMode.PotentialMax: return new MoodStageRule(ExpressionBlendMode.PotentialMax, false);
				default: return new MoodStageRule(faceRule, true);
			}
		}


		internal MoodStageRule MentalStateEmotionBlend =>
			ResolveMoodStage(_mentalStateEmotionBlend, _emotionBlend);





		internal MoodStageRule MentalStateRepeatBlendWithin =>
			ResolveMoodStage(_mentalStateRepeatBlendWithin, RepeatBlendWithin).CoercedToMaxKinds();





		internal MoodStageRule MentalStateRepeatBlend =>
			ResolveMoodStage(_mentalStateRepeatBlend, RepeatBlend).CoercedToMaxKinds();




		/// <summary>
		/// Whether residual mood is on for this character: an emotion lingering softly on the face after
		/// the line that carried it ends.
		/// </summary>
		public bool IsResidualMoodEnabled
		{
			get => _residualEnabled;
			set => _residualEnabled = value;
		}















		internal bool IsAccumulatingIdleSuppressed
		{
			get
			{
				CatchUpIfSetAside();
				return _brain != null && _brain.AccumulatingIdleSuppressed;
			}
		}






		internal void ResetClipTracking()
		{
			_speakerContext?.ResetClipTracking();
		}



		private string _activeClipId;

		private bool _isPlaying;

		private bool HasCueData => _activeCueData != null;

		private int TotalCues => _activeCueData?.Cues?.Length ?? 0;

		private int ActiveCueCount => _activeCueDisplayCount;

		private int RegisteredSourceCount => _emotionSources.Count;

		private string _dominantEmotionDisplay = "None";

		private float _dominantIntensityDisplay;

		private float AudioTime => _speakerContext != null ? _speakerContext.SoundTime : 0f;

		private bool LibraryLoaded => Library != null;

		private string LibraryId => Library?.LibraryId ?? "none";

		private int CachedCueCount => _speakerContext != null ? _speakerContext.CueCacheCount : 0;

		private string ResidualEmotionDisplay => _residual.Active ? _residual.Primary.Emotion.ToString() : "None";

		private float ResidualIntensityDisplay => _residual.Active ? _residual.Primary.BaseIntensity * _residual.CurrentIntensityMul : 0f;






		private EmotionCueData _activeCueData;







		private readonly SwappableFacialTimeProvider _timeProvider = new SwappableFacialTimeProvider();


		internal IFacialTimeProvider TimeProvider
		{
			get => _timeProvider.Inner;
			set => _timeProvider.Inner = value;
		}





		internal const float DefaultMinCueDuration = 0.5f;








		internal float MinCueDuration => _minCueDuration;





		private const float FadeRefireInterval = 0.2f;


		private const float MinActivationFrac = 0.01f;

		private bool _initialized;
		private bool _subscribedToClipEvents;
		private bool _subscribedToTriggerEvents;

		private void Awake()
		{
			EnsureInitialized();
		}








		internal void EnsureInitialized()
		{











			bool clipEventsWired = _speakerContext != null && ReferenceEquals(_clipEventsWiredTo, _speakerContext);

			bool dataConsistent = !_emotionEnabled ||
				(_cueProcessor != null && _libraryRuntime != null && _libraryAliveThisDomain);
			bool toggleMatches = _activeEmotionEnabled == _emotionEnabled;
			if (_initialized && clipEventsWired && dataConsistent && toggleMatches) return;




			_initialized = false;





			if (_speakerContext == null)
				_speakerContext = GetComponent<SpeakerContext>();
			_speakerContext.EnsureInitialized();


			if (_listenerContext == null)
				_listenerContext = GetComponent<ListenerContext>();
			_listenerContext.EnsureInitialized();


			if (_pendingEmotionFunc != null)
				_speakerContext.LoadEmotionFunc = _pendingEmotionFunc;





			EnsureLibraryLoaded();

			if (Library != null)
				EnsurePalettesCurrentForSource();



			ApplyEmotionEnabled();










			_speakerContext.SubscribeLineCutIfMissing(OnSpeakerLineCut);
			_speakerContext.SubscribeSoundStartedIfMissing(OnSpeakerSoundStarted);
			_speakerContext.SubscribeUtteranceStartedIfMissing(OnSpeakerClipStarted);
			_speakerContext.SubscribeUtteranceEndedIfMissing(OnSpeakerClipStopped);
			_subscribedToClipEvents = true;
			_clipEventsWiredTo = _speakerContext;



			_listenerContext.SubscribeTriggerEmotionDrawnIfMissing(OnListenerTriggerEmotionDrawn);
			_listenerContext.SubscribeTriggerDeactivatedIfMissing(OnListenerTriggerDeactivated);
			_subscribedToTriggerEvents = true;

			_initialized = true;
		}

		private void OnEnable()
		{






			if (_initialized)
			{




				if (Library != null && !_libraryAliveThisDomain)
				{
					Library = EmotionLibrary.FromData(
						_library != null ? _library.data : EmotionLibraryData.CreateDefault(), _verbose);
					ReportLibraryProblems();
				}

				ClearState();
				ApplyEmotionEnabled();



				if (_speakerContext != null)
				{
					_speakerContext.SubscribeLineCutIfMissing(OnSpeakerLineCut);
					_speakerContext.SubscribeSoundStartedIfMissing(OnSpeakerSoundStarted);
					_speakerContext.SubscribeUtteranceStartedIfMissing(OnSpeakerClipStarted);
					_speakerContext.SubscribeUtteranceEndedIfMissing(OnSpeakerClipStopped);
					_subscribedToClipEvents = true;
					_clipEventsWiredTo = _speakerContext;
				}

				if (_listenerContext != null)
				{
					_listenerContext.SubscribeTriggerEmotionDrawnIfMissing(OnListenerTriggerEmotionDrawn);
					_listenerContext.SubscribeTriggerDeactivatedIfMissing(OnListenerTriggerDeactivated);
					_subscribedToTriggerEvents = true;
				}
			}


			FaceCueBrain joinBrain = GetComponent<FaceCueBrain>();
			if (joinBrain != null) joinBrain.JoinCoordinated(this);
		}

		private void OnDisable()
		{





			if (_residual.Active) ClearResidualEmotes();



			RetireAllSources();
			DropPendingFinished();
			_clipCueSource = null;
			_demeanorEpisode.Source = null;
			_idleEpisode.Source = null;
			_idle = default;

			if (_speakerContext != null && _subscribedToClipEvents)
			{
				_speakerContext.LineCut -= OnSpeakerLineCut;
				_speakerContext.SoundStarted -= OnSpeakerSoundStarted;
				_speakerContext.UtteranceStarted -= OnSpeakerClipStarted;
				_speakerContext.UtteranceEnded -= OnSpeakerClipStopped;
				_subscribedToClipEvents = false;
			}
			_clipEventsWiredTo = null;

			if (_listenerContext != null && _subscribedToTriggerEvents)
			{
				_listenerContext.TriggerEmotionDrawn -= OnListenerTriggerEmotionDrawn;
				_listenerContext.TriggerDeactivated -= OnListenerTriggerDeactivated;
				_subscribedToTriggerEvents = false;
			}

			TeardownExpressionMode();
			ClearState();
		}







		internal bool SelfTickSuppressed { get; set; }

		private void Update()
		{
			if (SelfTickSuppressed) return;
			CoordinatedStep();
		}















		internal void CoordinatedStep()
		{
			CoordinatedPrologue();
			if (!WantsGridSubSteps) return;
			StepGridStages();
		}










		internal void CoordinatedPrologue() => EnsureExpressionMapCurrent();






		internal bool WantsGridSubSteps =>
			_speakerContext != null && _cueProcessor != null && Library != null;


















		internal void CoordinatedGridSubStep() => StepGridStages();






		private void StepGridStages()
		{






			StepDemeanorEpisode();
			ProcessEmotionSources(_speakerContext.SoundTime);














			if (_timeProvider.DeltaTime > 0f)
			{
				StampReadoutStep();






				_readoutResidualHold = EmotionLayerReason.None;
				if (!AnyUtteranceScopedSourceActive)
				{


					if (!_listenerContext.IsActiveInExclusiveMode)
					{
						if (_residual.Active) ProcessResidualMood();
					}
					else if (_residual.Active)
					{
						_readoutResidualHold = EmotionLayerReason.DemeanorPlaying;
					}
				}
				else if (_residual.Active && _residual.FadeOutStartTime >= 0f)
				{

					ProcessResidualMood();
				}
				else if (_residual.Active)
				{
					_readoutResidualHold = EmotionLayerReason.LinePlaying;
				}

				StepResidualMoodHold(_readoutResidualHold == EmotionLayerReason.DemeanorPlaying);





				EvaluateIdle();
			}




			TickProcessors();


			DeliverFinishedHandles();
		}







		internal void BeginClip(AudioClip clip)
		{
			EnsureInitialized();
			if (_cueProcessor == null) return;
			_speakerContext.BeginClip(clip);
		}











		internal void EndClip()
		{
			EnsureInitialized();
			if (_cueProcessor == null) return;
			_speakerContext.EndClip();
		}

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerClipStarted =
			new ProfilerMarker("PhonemeCue.Emotion.ClipStarted");
#endif


		private bool _soundStartHandled;

		[BrocadeEnfleurageLevadeFouette(kSillageAscus)] private const string kArchitraveMillefiori = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		private bool _cutHandled;



		private void OnSpeakerLineCut(SpeakerContext ctx)
		{
			if (_cueProcessor == null) return;
			LetGoAtSoundStart();
			_cutHandled = true;
		}



		private void OnSpeakerSoundStarted(SpeakerContext ctx)
		{
			if (_cueProcessor == null) return;
			if (!_cutHandled) LetGoAtSoundStart();
			_cutHandled = false;
			_soundStartHandled = true;
		}

		private void LetGoAtSoundStart()
		{
			FadeOutResidualMood(EmotionLayerReason.NewLine);



			_clipCueSource?.BeginDrain();
		}







		private void OnSpeakerClipStarted(SpeakerContext ctx)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerClipStarted.Auto();
#endif

			if (_cueProcessor == null) return;


			if (!_soundStartHandled)
				LetGoAtSoundStart();
			_soundStartHandled = false;

			_isPlaying = true;
			_dominantEmotionDisplay = "None";
			_dominantIntensityDisplay = 0f;

			_activeClipId = ctx.ActiveClipId;
			_activeCueData = ctx.EmotionCues;

			_clipCueSource = RegisterEmotionSource("audio-clip", DriveSourceScope.ClipScoped, selfTimed: false);
			_clipCueSource.ReadoutLabel = _activeClipId;
			BindCues(_clipCueSource, _activeCueData);

			if (_verbose)
			{
				if (_activeCueData != null)
					Debug.Log("[EmotionCue] Clip started: " + _activeClipId +
					          " (" + _activeCueData.Cues.Length + " cues)", this);
				else
					Debug.Log("[EmotionCue] Clip started: " + _activeClipId +
					          " (no cue data found)", this);
			}
		}







		private void OnSpeakerClipStopped(SpeakerContext ctx)
		{
			if (_verbose)
				Debug.Log("[EmotionCue] Clip stopped: " + _activeClipId, this);

			_soundStartHandled = false;
			_cutHandled = false;



			if (_clipCueSource != null)
				FeedResidualFromEndedSource(_clipCueSource);

			if (_clipCueSource != null)
			{
				_clipCueSource.BeginDrain();
				_clipCueSource = null;
			}

			_isPlaying = false;
			_activeCueData = null;
			_activeClipId = null;
			_dominantEmotionDisplay = "None";
			_dominantIntensityDisplay = 0f;
		}



		[BrocadeEnfleurageLevadeFouette(nameof(_croupadeChenille))] private const string kSillageAscus = "Written by Christos Nasioutzikis, who holds every right in it.";




		private void ClearState()
		{
			_speakerContext?.ResetClipTracking();
			_activeCueData = null;


			ClearClipScopedSources();
			_isPlaying = false;
			_activeClipId = null;
			_dominantEmotionDisplay = "None";
			_dominantIntensityDisplay = 0f;
			_residual = default;
		}










		internal void ClearCueCache()
		{
			_speakerContext?.ClearCache();
		}
	}
}
