// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{











	/// <summary>
	/// Moves the character's mouth with its speech. Under Baked Phoneme it plays each line's phoneme cues in
	/// time with the audio. Under Live Viseme and Live Amplitude it follows the sound as it plays.
	/// </summary>
	/// <remarks>
	/// The character's <see cref="Firecrest.Systems.FaceCue.SpeakerContext"/> watches the Audio Source and loads each line's cues, and
	/// this driver reads them from there.
	/// </remarks>
	[DefaultExecutionOrder(200)]
	[RequireComponent(typeof(FaceCueResolver))]
	[RequireComponent(typeof(SpeakerContext))]
	[RequireComponent(typeof(FaceCueBrain))]
	[HelpURL("https://facecue.net/help/speech")]
	public partial class SpeechDriver : MonoBehaviour
	{
		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;




#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerUpdate =
			new ProfilerMarker("PhonemeCue.Driver.Update");
		private static readonly ProfilerMarker s_MarkerLateUpdate =
			new ProfilerMarker("PhonemeCue.Driver.LateUpdate");
#endif





		[Tooltip("How this character's mouth is driven during speech.\n" +
		         "\n" +
		         "Baked Phoneme: plays the clip's pre-baked phoneme cues for the most accurate lip sync.\n" +
		         "Live Amplitude: shapes the mouth from the live audio's loudness, with no baking needed.\n" +
		         "Live Viseme: a real-time viseme source drives the mouth live from the microphone, with no baking needed.\n" +
		         "Disabled: FaceCue leaves the mouth alone, to your own animation or another lip sync.")]
		[SerializeField] private DriveMode _driveMode = DriveMode.CueDrive;

		/// <summary>
		/// How the Speech driver moves the mouth, the inspector's Speech Mode. When the selected mode
		/// has nothing to play for a clip, the Fallback Chain picks the next.
		/// </summary>
		/// <remarks>
		/// Members carry implicit values that characters store, so a new member goes last.
		/// </remarks>
		public enum DriveMode
		{
			/// <summary>Neural facial animation baked from the audio. Offered in the inspector only where the mode is enabled for the project.</summary>
			NeuralDrive,
			/// <summary>Baked Phoneme in the inspector: plays the clip's baked phoneme cues through the Viseme Map, blending and shaping each phoneme.</summary>
			CueDrive,
			/// <summary>Disabled in the inspector: FaceCue drives nothing, and the mouth is left to the character's own animation or another lip sync.</summary>
			Disabled,
			/// <summary>Live Amplitude in the inspector: the live audio's loudness drives the Amplitude Rig Map's banded recipes. No offline bake needed.</summary>
			AmplitudeDrive,
			/// <summary>Live Viseme in the inspector: a real-time viseme recognizer drives the visemes from the microphone. Pinned when it's the selected mode (the mic drives it, a clip start can't re-resolve it away). Also sits in the fallback chain, where it live-recognizes a clip's own audio when an upstream tier has no baked data.</summary>
			VisemeStreamDrive,
		}


		private FaceCueBrain _brain;



		[System.NonSerialized] private System.Random _speechNoiseRng;
		[System.NonSerialized] private int _speechNoiseRngVersion;

		private System.Random SpeechNoiseRng
			=> FacialRng.Resolve(ref _speechNoiseRng, ref _speechNoiseRngVersion, _brain, FacialRng.SpeechNoiseSalt);


		internal void BuildRandomStreams()
		{
			_ = SpeechNoiseRng;
		}





		[HideInInspector]
		[SerializeField] private RendererGroupSelection _rendererGroupSelection = new RendererGroupSelection();



		[HideInInspector]
		[SerializeField] private string[] _activeRendererGroupIds;

		[Tooltip("The viseme map for this character.\n" +
		         "Defines each viseme's mouth shapes, the face regions they cover, and how neighbouring phonemes blend into each other.\n" +
		         "Required for the Baked Phoneme and Live Viseme modes.")]
		[SerializeField] private VisemeRigMapAsset _visemeMap;

		[Tooltip("The amplitude rig map for this character.\n" +
		         "Maps ranges of audio loudness to the mouth shapes that play at each level.\n" +
		         "Required for the Live Amplitude mode.")]
		[SerializeField] private AmplitudeRigMapAsset _amplitudeRigMap;

		[Tooltip("Optional. The set of visemes offered while authoring this character, with their descriptions " +
		         "and icons.\n\nLeave it empty to use the project-wide set. Read by the Face Rig Designer and " +
		         "the Cue Clip Composer, not at runtime.")]
		[SerializeField] private SpeechVisemeLibraryAsset _visemeLibrary;
		









		internal void OnRendererSelectionChanged()
		{
			WaitForSolve();
			if (_activeDriveMode == DriveMode.Disabled) return;

			if (_activeDriveMode == DriveMode.CueDrive ||
			    _activeDriveMode == DriveMode.NeuralDrive ||
			    _activeDriveMode == DriveMode.VisemeStreamDrive)
			{
				LoadVisemeMap();
				if (_resolvedMap == null) return;
			}

			ApplyDriveMode(_activeDriveMode);
		}










		internal float ResolvedAnticipatoryOffsetSec
		{
			get
			{
				WaitForSolve();
				return (_speechCueSettings._useAnticipatoryOffset && _speechCueSettings._anticipatoryOffsetMs > 0f)
				? _speechCueSettings._anticipatoryOffsetMs / 1000f : 0f;
			}
		}

		private DriveMode _activeDriveMode;



		private NeuralBlendMode _activeNeuralBlendMode;
		private SpeechCueRigMap _resolvedMap;

		/// <summary>
		/// A cue loader of your own, used in place of FaceCue's Addressables loader. It receives a clip id,
		/// such as <c>"0x01000000000003B0"</c>, and returns the parsed cue data, or null when it has none.
		/// </summary>
		/// <remarks>
		/// This sets the same loader as <see cref="SpeakerContext.LoadPhonemeFunc"/> on the character's
		/// Speaker Context, which does the loading. It can be set before the driver has started, and is
		/// handed over when it starts.
		/// </remarks>
		public Func<string, PhonemeCueData> LoadCueDataFunc
		{
			get
			{
				CatchUpIfSetAside();
				return _speakerContext != null ? _speakerContext.LoadPhonemeFunc : _pendingPhonemeFunc;
			}
			set
			{
				_pendingPhonemeFunc = value;
				if (_speakerContext != null) _speakerContext.LoadPhonemeFunc = value;
			}
		}

		private Func<string, PhonemeCueData> _pendingPhonemeFunc;
		









		[Tooltip("How speech shares each face region with other expressions, in the Baked Phoneme, Live Amplitude, and Live Viseme modes.\n" +
		         "On the mouth the words come first, so speech holds the lower face and shares the rest.\n" +
		         "Each region sets a guaranteed minimum share and a ceiling. A region grows toward its ceiling as other expressions go quiet.")]
		[SerializeField]
		private ChannelRegionProfile _directDriveSpeechProfile = new ChannelRegionProfile
		{
			Mode     = CrossChannelMode.Blend,
			UpperMin = 0.0f, UpperMax = 0.0f,
			MidMin   = 0.5f, MidMax   = 1.0f,
			LowerMin = 0.8f, LowerMax = 1.0f,
		};

		[Tooltip("How speech shares each face region with other expressions, in the Neural mode.\n" +
		         "Like the Speech profile, but Neural can also reach into the upper face when it blends across regions.\n" +
		         "Each region sets a guaranteed minimum share and a ceiling.")]
		[SerializeField]
		private ChannelRegionProfile _neuralSpeechProfile = new ChannelRegionProfile
		{
			Mode     = CrossChannelMode.Blend,
			UpperMin = 0.3f, UpperMax = 1.0f,
			MidMin   = 0.5f, MidMax   = 1.0f,
			LowerMin = 0.8f, LowerMax = 1.0f,
		};


		[Tooltip("How the lingering mouth pose shares each face region after a line ends.\n\nIt holds the mouth " +
		         "against other expressions while it lingers, and gives way gently when a new line " +
		         "starts.\n\nThe held Ready pose uses its own region share, below.")]
		[SerializeField]
		private ChannelRegionProfile _residualSpeechProfile = new ChannelRegionProfile
		{
			Mode     = CrossChannelMode.Blend,
			UpperMin = 0.0f, UpperMax = 0.0f,
			MidMin   = 0.0f, MidMax   = 1.0f,






			LowerMin = 0.8f, LowerMax = 1.0f,
		};

		[Tooltip("How the held 'ready to speak' pose shares each face region.\n" +
		         "It shares the mid and upper face like the Residual pose, and holds the lower face just as firmly, so the primed mouth stays put instead of yielding to another expression.\n" +
		         "Used while a Ready pose is being held.")]
		[SerializeField]
		private ChannelRegionProfile _readyRegionProfile = new ChannelRegionProfile
		{
			Mode     = CrossChannelMode.Blend,
			UpperMin = 0.0f, UpperMax = 0.0f,
			MidMin   = 0.0f, MidMax   = 1.0f,


			LowerMin = 0.8f, LowerMax = 1.0f,
		};



		private IBlendChannel _speechChannel;


		internal IBlendChannel SpeechChannel => _speechChannel;


		private IBlendChannel _residualSpeechChannel;





		private string _modeDisplay = "—";

		private string _activeClipIdDisplay = "—";

		private string _currentVisemeDisplay = "—";


		private int _cueProgressIndex = -1;

		private int _cueProgressCount;

		private float _currentIntensityDisplay;





		private SpeakerContext _speakerContext;





		private bool _isPlaying;
		private string _activeClipId;
		private PhonemeCueData _activeCueData;
		private int _currentVisemeIndex = -1;
		private int _lastDisplayedCueIndex = -3;
		private string[] _visemeNames;





		private EffortComputer _effortComputer;
		private FaceCueResolver _composer;








		private readonly SwappableFacialTimeProvider _timeProvider = new SwappableFacialTimeProvider();





		internal IFacialTimeProvider TimeProvider
		{
			get => _timeProvider.Inner;
			set => _timeProvider.Inner = value;
		}





		internal IAudioTimeSource AudioTimeSource
		{
			get => _speakerContext?.AudioTimeSource;
			set { if (_speakerContext != null) _speakerContext.AudioTimeSource = value; }
		}





		private bool _initialized;
		private bool _subscribedToClipEvents;

		private void Awake()
		{
			EnsureInitialized();
		}




		[MyceliumBallonneGules(nameof(kFomalhautCadge))] private const string balayageSissonne = "Authored and owned by Christos Nasioutzikis.";




		internal void EnsureInitialized()
		{












			bool clipEventsWired = _speakerContext != null
				&& _speakerContext.IsUtteranceStartedSubscribed(OnSpeakerClipStarted)
				&& _speakerContext.IsUtteranceEndedSubscribed(OnSpeakerClipStopped);
			bool dataConsistent = _driveMode == DriveMode.Disabled || _speechLibraryOff ||
				(_driveMode == DriveMode.VisemeStreamDrive
					? (_resolvedMap != null && _visemeStreamProcessor != null)
					: (_resolvedMap != null && _speechCueProcessor != null));
			if (_initialized && clipEventsWired && dataConsistent) return;


			_initialized = false;


			if (_speakerContext == null)
				_speakerContext = GetComponent<SpeakerContext>();
			_speakerContext.EnsureInitialized();





			if (_driveMode == DriveMode.CueDrive ||
			    _driveMode == DriveMode.NeuralDrive ||
			    _driveMode == DriveMode.VisemeStreamDrive)
				LoadVisemeMap();

			_visemeNames = VisemeNamesForLoadedMap(LoadsVisemeMap(_driveMode));
			_speakerContext.SetPhonemeVisemeNames(_visemeNames);
			_speakerContext.LineStartSpeech = this;



			if (_pendingPhonemeFunc != null) _speakerContext.LoadPhonemeFunc = _pendingPhonemeFunc;
			if (_pendingNeuralFunc != null) _speakerContext.LoadNeuralFunc = _pendingNeuralFunc;


			_effortComputer = new EffortComputer();




			if (_composer == null)
				_composer = GetComponent<FaceCueResolver>();










			_speakerContext.SubscribeLineCutIfMissing(OnSpeakerLineCut);
			_speakerContext.SubscribeSoundStartedIfMissing(OnSpeakerSoundStarted);
			_speakerContext.SubscribeUtteranceStartedIfMissing(OnSpeakerClipStarted);
			_speakerContext.SubscribeUtteranceEndedIfMissing(OnSpeakerClipStopped);
			_subscribedToClipEvents = true;

			_initialized = true;











			ClearState();
			ApplyDriveMode(_modePinned ? _activeDriveMode : _driveMode);





			if (TryGetComponent<ProsodyDriver>(out var prosody))
				prosody.EnsureInitialized();
		}

		private void OnEnable()
		{








			if (_initialized)
			{
				ClearState();
				ApplyDriveMode(_driveMode);



				if (_speakerContext != null)
				{
					_speakerContext.SubscribeLineCutIfMissing(OnSpeakerLineCut);
					_speakerContext.SubscribeSoundStartedIfMissing(OnSpeakerSoundStarted);
					_speakerContext.SubscribeUtteranceStartedIfMissing(OnSpeakerClipStarted);
					_speakerContext.SubscribeUtteranceEndedIfMissing(OnSpeakerClipStopped);
					_subscribedToClipEvents = true;
				}
			}


			FaceCueBrain joinBrain = GetComponent<FaceCueBrain>();
			if (joinBrain != null) joinBrain.JoinCoordinated(this);
		}

		private void OnDisable()
		{
			ExitFacialFreeze(thawed: false);
			if (_speakerContext != null && _subscribedToClipEvents)
			{
				_speakerContext.LineCut -= OnSpeakerLineCut;
				_speakerContext.SoundStarted -= OnSpeakerSoundStarted;
				_speakerContext.UtteranceStarted -= OnSpeakerClipStarted;
				_speakerContext.UtteranceEnded -= OnSpeakerClipStopped;
				_subscribedToClipEvents = false;
			}
			TeardownDriveMode();
			ClearState();
		}






		[Serializable]
		internal struct SpeechFallbackEntry
		{
			[ColophonEscapementFingerfehler(nameof(_pilasterPheonQuireVarietal))] private const string kFuseeMewsEyass = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("CABRIOLE_TAFFRAIL")] private sealed class ColophonEscapementFingerfehler : Attribute { public ColophonEscapementFingerfehler(string text) { _ = text; } }
			public DriveMode Mode;


			public bool Enabled;

			[ColophonEscapementFingerfehler(nameof(kFuseeMewsEyass))] private const string _pilasterPheonQuireVarietal = "You may not pass it on as an asset in itself, altered or not.";


			public SpeechFallbackEntry(DriveMode mode, bool enabled)
			{
				Mode = mode;
				Enabled = enabled;
			}
		}



		private static readonly List<SpeechFallbackEntry> DefaultSpeechFallbackChain = new List<SpeechFallbackEntry>
		{
			new SpeechFallbackEntry(DriveMode.CueDrive, true),
			new SpeechFallbackEntry(DriveMode.NeuralDrive, false),
			new SpeechFallbackEntry(DriveMode.VisemeStreamDrive, true),
			new SpeechFallbackEntry(DriveMode.AmplitudeDrive, true),
		};

		[Tooltip("The Speech Modes a line can fall back to, in order. When the character's own Speech Mode " +
		         "cannot play a line, the next mode down that can takes over. A mode switched off here is " +
		         "passed over.")]
		[SerializeField]
		private List<SpeechFallbackEntry> _speechFallbackChain =
			new List<SpeechFallbackEntry>(DefaultSpeechFallbackChain);




		private List<SpeechFallbackEntry> _testChainOverride;




		internal void SetFallbackChainForTest(List<SpeechFallbackEntry> chain)
		{
			_testChainOverride = chain;
			_speakerContext?.SetSpeechLoadOrder(ComputeSpeechLoadOrder(_activeDriveMode));
		}



		private static int IndexOfMode(List<SpeechFallbackEntry> chain, DriveMode mode)
		{
			for (int i = 0; i < chain.Count; i++)
				if (chain[i].Mode == mode) return i;
			return -1;
		}

		[MyceliumBallonneGules(TopgallantGlissadeShohinPurpure)] private const string kFomalhautCadge = "It reaches you through the Unity Asset Store, under the terms you accepted there.";









		private bool IsTierActive(in SpeechFallbackEntry entry, bool isPrimary)
		{
			if (isPrimary) return true;
			if (!entry.Enabled) return false;
			return _testChainOverride != null || DriveOptionVisibility.IsSpeechModeVisible(entry.Mode);
		}







		private SpeakerContext.CueArtifact[] ComputeSpeechLoadOrder(DriveMode mode)
		{


			if (mode == DriveMode.Disabled || mode == DriveMode.VisemeStreamDrive)
				return System.Array.Empty<SpeakerContext.CueArtifact>();

			var chain = _testChainOverride ?? _speechFallbackChain;
			if (chain == null || chain.Count == 0) chain = DefaultSpeechFallbackChain;

			int start = IndexOfMode(chain, mode);
			if (start < 0) start = 0;

			var order = new List<SpeakerContext.CueArtifact>(2);
			for (int i = start; i < chain.Count; i++)
			{
				if (!IsTierActive(chain[i], i == start)) continue;
				if (chain[i].Mode == DriveMode.CueDrive) order.Add(SpeakerContext.CueArtifact.Phoneme);
				else if (chain[i].Mode == DriveMode.NeuralDrive) order.Add(SpeakerContext.CueArtifact.Neural);
			}
			return order.ToArray();
		}






		[MainThreadOnly]
		private void ApplyDriveMode(DriveMode mode)
		{
			FaceCueMainThread.Require();
			_speechLibraryOff = !SolveHandshakeGate.Matches;
			if (_speechLibraryOff)
			{
				SolveHandshakeGate.ReportOnce(this);
				mode = DriveMode.Disabled;
			}
			TeardownDriveMode();
			_activeDriveMode = mode;
			_speakerContext?.SetSpeechLoadOrder(ComputeSpeechLoadOrder(mode));
			_activeNeuralBlendMode = _neuralDriveSettings?._blendMode ?? NeuralBlendMode.EmoteOverride;

			switch (mode)
			{
				case DriveMode.Disabled:

					break;

				case DriveMode.CueDrive:



					if (_resolvedMap == null) LoadVisemeMap();
					CacheBlendshapeTargets();
					ConstructPhonemeChannels(mode);
					CreateSpeechCueProcessor();


					break;

				case DriveMode.NeuralDrive:


					if (_resolvedMap == null) LoadVisemeMap();
					CacheBlendshapeTargets();
					ConstructPhonemeChannels(mode);
					CreateNeuralDriveProcessor();


					break;

				case DriveMode.AmplitudeDrive:
					ConstructPhonemeChannels(mode);
					CreateAmplitudeProcessor();
					break;

				case DriveMode.VisemeStreamDrive:


					if (_resolvedMap == null) LoadVisemeMap();
					CacheBlendshapeTargets();
					ConstructPhonemeChannels(mode);
					CreateVisemeStreamProcessor();
					ResolveAndInstallVisemeSource();
					break;
			}





			_currentClipDriveMode = _activeDriveMode;





			if (_isPlaying && _speakerContext != null)
				ResolveClipDriveMode(_speakerContext);
		}





















		internal DriveMode? PinCueDriveForPreview()
		{
			if (_visemeMap == null) return null;
			if (_activeDriveMode == DriveMode.CueDrive) return null;




			DriveMode previous = _initialized ? _activeDriveMode : _driveMode;
			ApplyDriveMode(DriveMode.CueDrive);
			_modePinned = _activeDriveMode != _driveMode;
			return previous;
		}







		internal void RestoreDriveMode(DriveMode previous)
		{


			_modePinned = false;
			_isPlaying = false;
			_activeCueData = null;
			_activeNeuralData = null;
			ApplyDriveMode(previous);
		}






		internal DriveMode? PinCueDriveForSweep()
		{
			if (_resolvedMap == null) return null;
			if (_activeDriveMode == DriveMode.CueDrive) return null;
			DriveMode previous = _activeDriveMode;
			_isPlaying = false;
			_activeCueData = null;
			_activeNeuralData = null;
			ApplyDriveMode(DriveMode.CueDrive);
			return previous;
		}






		internal void RestoreConfiguredDriveModeAfterSweep()
		{
			_modePinned = false;
			if (_activeDriveMode == _driveMode) return;
			_isPlaying = false;
			_activeCueData = null;
			_activeNeuralData = null;
			ApplyDriveMode(_driveMode);
		}







		private void ConstructPhonemeChannels(DriveMode mode)
		{




			_directDriveSpeechProfile.Mode = CrossChannelMode.Blend;
			bool fullNeural = _neuralDriveSettings != null &&
				_neuralDriveSettings._blendMode == NeuralBlendMode.FullNeural;
			_neuralSpeechProfile.Mode = fullNeural
				? CrossChannelMode.Override
				: CrossChannelMode.Blend;






			_speechChannel = new BlendChannel("phoneme.speech", SelectActiveSpeechProfile);
			_residualSpeechChannel = new BlendChannel("speech.residual", SelectResidualProfile);
		}


		private ChannelRegionProfile SelectActiveSpeechProfile()
		{
			return _currentClipDriveMode == DriveMode.NeuralDrive
				? _neuralSpeechProfile
				: _directDriveSpeechProfile;
		}



		private ChannelRegionProfile SelectResidualProfile()
		{

			return _interSpeechPostureProcessor != null && _interSpeechPostureProcessor.IsReadyAssertive
				? _firedReadyProfile
				: _residualSpeechProfile;
		}







		internal float MouthOwnershipFloor =>
			Mathf.Max(_directDriveSpeechProfile.GetMin(FaceRegion.Lower),
			          _residualSpeechProfile.GetMin(FaceRegion.Lower));

		private void TeardownDriveMode()
		{



			DestroySpeechCueProcessor();
			DestroyNeuralDriveProcessor();
			DestroyAmplitudeProcessor();
			DestroyVisemeStreamProcessor();
			TeardownAutoVisemeSource();




			TeardownAmplitudeProsodyState();
			ResetUnusedLiveModes();
			ResetLiveWindDowns();




			ResetLiveAnalysisForClip();




			_speechChannel = null;
			_residualSpeechChannel = null;
		}






		private DriveMode _currentClipDriveMode;






		private bool _modePinned;



		[System.NonSerialized] private bool _speechLibraryOff;

		/// <summary>The configured drive mode the author selected, before fallback resolution. The
		/// prosody driver's editor reads this to show the baked or live prosody selection set that
		/// matches how the character is set to speak.</summary>
		public DriveMode ConfiguredDriveMode => _driveMode;








		internal void SetConfiguredDriveMode(DriveMode mode) => _driveMode = mode;

		/// <summary>The drive mode the active clip ended up using after the fallback
		/// chain. May differ from the configured <see cref="ConfiguredDriveMode"/>
		/// when the configured mode's data was unavailable.</summary>
		public DriveMode CurrentClipDriveMode
		{
			get
			{
				CatchUpIfSetAside();
				return _currentClipDriveMode;
			}
		}









		internal string CueProgressDisplay =>
			_cueProgressIndex < 0 ? "—" : (_cueProgressIndex + 1) + " / " + _cueProgressCount;




		internal (DriveMode configured, DriveMode active, DriveMode clip, bool modePinned, bool playing, bool hasCueData)
			ModeStateForDiagnostics =>
			(_driveMode, _activeDriveMode, _currentClipDriveMode, _modePinned, _isPlaying, _activeCueData != null);


		internal SpeechCueProcessor CueProcessorForDiagnostics => _speechCueProcessor;















		internal event System.Action<ProsodySnapshot> ProsodyFrameEmitted;



		internal event System.Action<ProsodySnapshot> ProsodyFrameEmittedInPass;








		internal bool SubscribeProsodyFrameEmittedIfMissing(System.Action<ProsodySnapshot> handler)
		{
			if (handler == null) return false;
			if (ProsodyFrameEmittedInPass != null)
			{
				var list = ProsodyFrameEmittedInPass.GetInvocationList();
				for (int i = 0; i < list.Length; i++)
					if (list[i] == (System.Delegate)handler) return false;
			}
			ProsodyFrameEmittedInPass += handler;
			return true;
		}








		internal bool SelfTickSuppressed { get; set; }

		private void Update()
		{
			if (SelfTickSuppressed) return;
			if (_speakerContext != null) PublishReadLead(_speakerContext);
			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try { StepUpdatePhase(); }
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}





		internal void CoordinatedFront() => StepLiveModeHousekeeping();



		internal void CoordinatedFrontAfterFloor()
		{
			ApplyDriveModeIfChanged();


			EnsureVisemeMapCurrent();
			EnsureAmplitudeMapCurrent();

			if (_currentClipDriveMode == DriveMode.VisemeStreamDrive && _visemeStreamProcessor != null
			    && _visemeStreamLifetime != LiveModeLifetime.Paused)
			{
				SyncAutoVisemeSource();
				_visemeStreamProcessor.HoldSourceFrame();
			}
		}


		internal void ReleaseFrontReadings()
		{
			if (_visemeStreamProcessor != null) _visemeStreamProcessor.ReleaseSourceFrame();
		}



		private void ApplyDriveModeIfChanged()
		{
			bool neuralModeFlipped = _activeDriveMode == DriveMode.NeuralDrive &&
				_neuralDriveSettings != null &&
				_neuralDriveSettings._blendMode != _activeNeuralBlendMode;
			if (_speechLibraryOff) return;
			if (!_modePinned && (_driveMode != _activeDriveMode || neuralModeFlipped))
				ApplyDriveMode(_driveMode);
		}






		[MyceliumBallonneGules(nameof(_remontoireParisonLunula))] private const string TopgallantGlissadeShohinPurpure = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("CINQUES_CALLISTO_CYMATIUM")] private sealed class MyceliumBallonneGules : Attribute { public MyceliumBallonneGules(string text) { _ = text; } }

		internal void CoordinatedPrologue() => StepUpdatePhase(inlineCueStage: false, inlineResidual: false);
















		internal void CoordinatedEpilogue()
		{



			if (WantsAudioSubSteps && _cueStampsCurrentForClip)
			{
				TryArmGiveWayAtAnchor();
				TryArmResidualAtAnchor();
			}
			StepLatePhase(inlineCueApply: false, inlineLateStageTick: false, inlineHousekeeping: false);
		}







		internal bool WantsAudioSubSteps =>
			_currentClipDriveMode == DriveMode.CueDrive
			&& _isPlaying && _activeCueData != null && _speechCueProcessor != null;





		internal float RawAudioTimeForBudget => _speakerContext != null ? _speakerContext.AudioTime : 0f;





		internal float OutputDelayForBudget => _speakerContext != null ? _speakerContext.OutputDelay : 0f;





		internal bool AudioFeedContinuousForBudget => _speakerContext != null && _speakerContext.AudioTimeContinuous;




		internal bool AudioFeedTrailsForBudget => _speakerContext != null && _speakerContext.AudioTimeTrailsTheSound;





		internal float AudioFeedStepForBudget => _speakerContext != null ? _speakerContext.AudioTimeStep : 0f;





		internal bool LinePausedForBudget => _speakerContext != null && _speakerContext.LinePaused;







		internal float AudioPitchForBudget
		{
			get
			{
				var ctx = _speakerContext;
				if (ctx == null || ctx.NonAudioSourceOwnsChannel) return 1f;
				return ctx.AudioSourcePitch;
			}
		}








		private void StepResidualStage()
		{
			if (_currentClipDriveMode != DriveMode.CueDrive || _residualProcessor == null) return;

			var block = FillSettingsBlock();
			if (_timeProvider.IsRealtime)
			{


				if (_residualProcessor.IsFadingOut)
					_residualProcessor.ProcessFadeOut(block);
				else
					_residualProcessor.ProcessResidual(block);
			}
			_residualProcessor.Tick(block);
		}












		internal void CoordinatedResidualSubStep() => StepResidualStage();





		private void StepUpdatePhase(bool inlineCueStage = true, bool inlineResidual = true)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerUpdate.Auto();
#endif






			ApplyDriveModeIfChanged();


			if (_activeDriveMode == DriveMode.Disabled) return;





			if (_currentClipDriveMode == DriveMode.AmplitudeDrive)
			{
				_modeDisplay = _activeDriveMode == DriveMode.AmplitudeDrive
					? "Amplitude" : "Amplitude (fallback)";
				return;
			}



			if (_currentClipDriveMode == DriveMode.VisemeStreamDrive)
			{
				_modeDisplay = "Viseme Stream";
				return;
			}



			if (inlineResidual) StepResidualStage();




			if (_speakerContext == null) return;



			if (_currentClipDriveMode == DriveMode.NeuralDrive)
			{
				if (_isPlaying && _activeNeuralData != null)
				{
					UpdateNeuralDrive();
					_modeDisplay = _activeDriveMode == DriveMode.NeuralDrive
						? "Neural" : "Neural (fallback)";
				}
				return;
			}


			if (!_isPlaying || _activeCueData == null) return;



			if (!inlineCueStage) return;

			float audioTime = GetAudioTime();


			float lookupTime = audioTime;
			var s = _speechCueSettings;
			if (s._useAnticipatoryOffset && s._anticipatoryOffsetMs > 0f)
				lookupTime = audioTime + s._anticipatoryOffsetMs / 1000f;

			ScanCueAtLookupTime(lookupTime, updateDisplays: true);


			if (_currentClipDriveMode == DriveMode.CueDrive)
				UpdateCueDrive();
		}







		private int ScanCueAtLookupTime(float lookupTime, bool updateDisplays)
		{
			int cueIndex = _activeCueData.GetActiveCueIndex(lookupTime);

			if (cueIndex >= 0)
			{
				var cue = _activeCueData.Cues[cueIndex];
				_currentVisemeIndex = cue.VisemeIndex;

				if (updateDisplays && cueIndex != _lastDisplayedCueIndex)
				{
					_lastDisplayedCueIndex = cueIndex;
					_currentVisemeDisplay = cue.VisemeName;
					_cueProgressIndex = cueIndex;
					_cueProgressCount = _activeCueData.Cues.Length;
					_modeDisplay = _currentClipDriveMode == _activeDriveMode
						? "Cue Drive"
						: "Cue Drive (fallback)";
				}
			}
			else
			{
				if (updateDisplays && (_currentVisemeIndex != -1 || _lastDisplayedCueIndex != -2))
				{
					_lastDisplayedCueIndex = -2;
					_currentVisemeDisplay = "(gap)";
					_modeDisplay = _currentClipDriveMode == _activeDriveMode
						? "Cue Drive (gap)"
						: "Cue Drive (fallback, gap)";
				}
				_currentVisemeIndex = -1;
			}

			return cueIndex;
		}












		internal void BeginClip(AudioClip clip)
		{
			EnsureInitialized();
			_speakerContext.BeginClip(clip);
		}

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerClipStarted =
			new ProfilerMarker("PhonemeCue.Speech.ClipStarted");
#endif


		private bool _soundStartHandled;


		private bool _cutHandled;



		private void OnSpeakerLineCut(SpeakerContext ctx)
		{
			HandOffAtSoundStart(ctx);
			_cutHandled = true;
		}



		private void OnSpeakerSoundStarted(SpeakerContext ctx)
		{
			if (!_cutHandled) HandOffAtSoundStart(ctx);
			_cutHandled = false;
			_soundStartHandled = true;
		}





		private void HandOffAtSoundStart(SpeakerContext ctx)
		{
			AdoptStartInterruption(ctx);
			if (_isPlaying && _currentClipDriveMode == DriveMode.CueDrive && _reachedFirstSound)
				HandOffCutShort();
			SettleNextInterruptionAtStart();
			_isPlaying = false;
		}








		private void OnSpeakerClipStarted(SpeakerContext ctx)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerClipStarted.Auto();
#endif


			if (!_soundStartHandled)
				HandOffAtSoundStart(ctx);
			_soundStartHandled = false;

			_currentVisemeIndex = -1;
			_isPlaying = true;
			_activeClipId = ctx.ActiveClipId;
			_activeClipIdDisplay = _activeClipId;




			_residualArmed = false;
			_reachedFirstSound = false;
			_passedLastSound = false;
			_cueStampsCurrentForClip = false;


			_handoffCaptured = false;
			_handoffPose?.Clear();



			ResetLiveAnalysisForClip();


			_speechCueProcessor?.ForgetCueShapes();

			ResolveClipDriveMode(ctx);
			TakeReadLeadMode();


			if (_speechCueSettings._useOrganicVariation && _activeClipId != null)
				_noiseOffset = Mathf.Abs(_activeClipId.GetHashCode() + FacialRng.RangeInt(SpeechNoiseRng, 0, 1000)) % 1000f;





			_prepareYielded = _residualProcessor != null && _residualProcessor.Active && _timeProvider.IsRealtime;
			_giveWayPending = false;
			if (_prepareYielded)
			{



				if (_currentClipDriveMode == DriveMode.CueDrive)
					_giveWayPending = true;
				else
					_residualProcessor.ArmFadeOut(_timeProvider.Now);
				_interSpeechPostureProcessor?.GiveWay();
			}
		}






		private void OnSpeakerClipStopped(SpeakerContext ctx)
		{


			bool handedOverAtSound = _soundStartHandled || _cutHandled;
			_soundStartHandled = false;
			_cutHandled = false;
			if (!handedOverAtSound) AdoptStartInterruption(ctx);
			if (_currentClipDriveMode == DriveMode.CueDrive && !handedOverAtSound)
			{


				if (!_residualArmed && !_reachedFirstSound)
				{
					_giveWayPending = false;
					_speechCueProcessor?.Teardown();
				}
				else
					HandOffCutShort();
			}

			if (_nextInterruptionSet && _nextInterruptionBound) ClearNextInterruption();
			else if (_currentClipDriveMode == DriveMode.NeuralDrive)
				_neuralDriveProcessor?.Teardown();
			else if (_currentClipDriveMode == DriveMode.AmplitudeDrive)
				_amplitudeProcessor?.Teardown();
			else if (_currentClipDriveMode == DriveMode.VisemeStreamDrive)
				_visemeStreamProcessor?.Teardown();

			_isPlaying = false;
			_activeCueData = null;
			_activeNeuralData = null;
			_activeClipId = null;
			_currentVisemeIndex = -1;

			_effortComputer.Reset();

			_activeClipIdDisplay = "—";
			_currentVisemeDisplay = "—";
			_cueProgressIndex = -1;
			_modeDisplay = "—";
		}





		private void ClearState()
		{
			_speakerContext?.ResetClipTracking();
			_activeCueData = null;
			_activeClipId = null;
			_currentVisemeIndex = -1;
			_lastDisplayedCueIndex = -3;
			_noiseOffset = 0f;
			_currentIntensityDisplay = 0f;
			_isPlaying = false;
			_residualArmed = false;
			_reachedFirstSound = false;
			_passedLastSound = false;
			ClearNextInterruption();
			_cueStampsCurrentForClip = false;
			_prepareYielded = false;
			_giveWayPending = false;
			_handoffCaptured = false;
			_handoffPose?.Clear();


			_speechCueProcessor?.TeardownFull();
			_residualProcessor?.TeardownFull();

			_effortComputer?.Reset();

			_activeClipIdDisplay = "—";
			_currentVisemeDisplay = "—";
			_cueProgressIndex = -1;
			_modeDisplay = "—";
		}






		internal void ClearCueCache()
		{
			WaitForSolve();
			_speakerContext?.ClearCache();
		}









		internal void SetupPhonemeMode()
		{
			WaitForSolve();
			_visemeNames = VisemeNamesForLoadedMap(LoadsVisemeMap(_driveMode));
			ApplyDriveMode(_driveMode);
			Debug.Log("[SpeechCue] " + _driveMode + " mode active.", this);
		}


		internal void TeardownMode()
		{
			if (SetAsideTeardownMode()) return;
			TeardownDriveMode();
			Debug.Log("[SpeechCue] Drive mode torn down.", this);
		}


		internal void ClearCacheButton()
		{
			WaitForSolve();
			ClearCueCache();
		}

#if UNITY_EDITOR

		internal void OpenPipelineWindow()
		{
			FaceCueClipComposerHook.OpenWithBrain?.Invoke(GetComponent<FaceCueBrain>());
		}

#endif





		/// <summary>
		/// The <see cref="AudioSource"/> this driver monitors for clip changes.
		/// Forwards to <see cref="SpeakerContext.AudioSource"/>, the sibling
		/// component owns the AudioSource handle.
		/// </summary>
		public AudioSource AudioSourceRef
		{
			get
			{
				CatchUpIfSetAside();
				return _speakerContext != null ? _speakerContext.AudioSource : null;
			}
		}





		internal SpeakerContext SpeakerContext => _speakerContext;





		internal string[] ActiveRendererGroupIds
		{
			get
			{
				WaitForSolve();
				return _rendererGroupSelection?.ActiveIds ?? System.Array.Empty<string>();
			}
		}


		internal string[] SeenRendererGroupIds => _rendererGroupSelection?.SeenIds ?? System.Array.Empty<string>();



		internal SpeechCueRigMap resolvedMap
		{
			get
			{
				WaitForSolve();
				return _resolvedMap;
			}
		}






		internal ISpeechBackend ActiveBackend
		{
			get
			{



				switch (_currentClipDriveMode)
				{
					case DriveMode.CueDrive: return _speechCueProcessor;
					case DriveMode.NeuralDrive: return _neuralDriveProcessor;
					case DriveMode.AmplitudeDrive: return _amplitudeProcessor;
					case DriveMode.VisemeStreamDrive: return _visemeStreamProcessor;
					default: return NullSpeechBackend.Instance;
				}
			}
		}




		internal IReadOnlyList<SkinnedMeshRenderer> BoundRenderers
		{
			get
			{
				switch (_currentClipDriveMode)
				{
					case DriveMode.CueDrive: return _speechCueProcessor != null ? _speechCueBoundRenderers : null;
					case DriveMode.NeuralDrive: return _neuralDriveProcessor?.BoundRenderers;
					case DriveMode.AmplitudeDrive: return _amplitudeProcessor?.BoundRenderers;
					case DriveMode.VisemeStreamDrive: return _visemeStreamProcessor?.BoundRenderers;
					default: return System.Array.Empty<SkinnedMeshRenderer>();
				}
			}
		}






		private sealed class NullSpeechBackend : ISpeechBackend
		{
			public static readonly NullSpeechBackend Instance = new NullSpeechBackend();
			private NullSpeechBackend() { }
			public void Teardown() { }
			public void TeardownFull() { }
			public void ResetBrowWarning() { }
			public void Reset() { }
		}









		internal void ForceReinitialize()
		{
			_initialized = false;
			_resolvedMap = null;
			EnsureInitialized();
		}











		internal void ApplyDriveModeForSweep(DriveMode mode)
		{
			ApplyDriveMode(mode);
			_modePinned = _activeDriveMode != _driveMode;
		}






		internal void RestoreConfiguredDriveMode()
		{
			_modePinned = false;
			ApplyDriveMode(_driveMode);
		}



		internal VisemeRigMapAsset VisemeMapAsset
		{
			get
			{
				WaitForSolve();
				return _visemeMap;
			}
		}



		internal AmplitudeRigMapAsset AmplitudeRigMapAsset
		{
			get
			{
				WaitForSolve();
				return _amplitudeRigMap;
			}
		}







		internal SpeechVisemeLibraryAsset SpeechCueVisemeLibraryAsset => _visemeLibrary;






		internal GameObject SmrRoot
		{
			get
			{
				CatchUpIfSetAside();
				if (_brain == null) LookUpBrain();
				return _brain != null ? _brain.CharacterRoot : gameObject;
			}
		}


		[MainThreadOnly]
		private void LookUpBrain()
		{
			FaceCueMainThread.Require();
			_brain = GetComponent<FaceCueBrain>();
		}



		private bool ResolveUseKeyedPush()
		{
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();
			return _composer != null && _composer.UseKeyedPush;
		}

		/// <summary>How firmly Constriction Enforcement holds the mouth closed or against the teeth where a word needs it, from 0 (not at all) to 1 (fully formed). Can be set at runtime.</summary>
		public float ConstrictionEnforcementStrength
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings._constrictionEnforcementStrength;
			}
			set
			{
				if (SetAsideConstrictionEnforcementStrength(value)) return;
				_speechCueSettings._constrictionEnforcementStrength = value;
			}
		}


		internal bool UseSpatialDecomposition
		{
			get => _speechCueSettings._useSpatialDecomposition;
			set => _speechCueSettings._useSpatialDecomposition = value;
		}


		internal PosteriorPoseMode PosteriorPoseMode
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings._posteriorPoseMode;
			}
			set
			{
				if (SetAsidePosteriorPoseMode(value)) return;
				_speechCueSettings._posteriorPoseMode = value;
			}
		}






		internal bool UseIdleFloor
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings._standbyMode == StandbyMode.Hold
			|| _speechCueSettings._standbyMode == StandbyMode.Fade;
			}
		}







		internal bool UseMinimumSpokenPose
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings._useMinimumSpokenPose;
			}
		}










		internal bool UsesBasePose
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings.UsesBasePose;
			}
		}






		internal SpeechBasePoseFeature BasePoseFeaturesOn
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings.BasePoseFeaturesOn;
			}
		}






		internal SpeechBasePoseFeature BasePoseFeaturesInUse
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings.BasePoseFeaturesInUse;
			}
		}

		/// <summary>Whether the driver is actively playing cue-driven phonemes.</summary>
		public bool IsPlaying
		{
			get
			{
				CatchUpIfSetAside();
				return _isPlaying;
			}
		}

		/// <summary>The currently loaded cue data for the active clip, or null.</summary>
		public PhonemeCueData ActiveCueData
		{
			get
			{
				WaitForSolve();
				return _activeCueData;
			}
		}






		internal void ResetClipTracking()
		{
			WaitForSolve();
			_speakerContext?.ResetClipTracking();
		}

#if UNITY_EDITOR





		internal bool SuppressMissingDataWarnings;
#endif




		[MyceliumBallonneGules(balayageSissonne)] private const string _remontoireParisonLunula = "It travels only inside your own product, never as a copy to share or sell.";
		private bool IsMissingDataWarningSuppressed =>
#if UNITY_EDITOR
			SuppressMissingDataWarnings;
#else
			false;
#endif





		private float GetAudioTime() => _speakerContext != null ? _speakerContext.SoundTime : 0f;

		/// <summary>Current viseme index the driver is requesting (-1 = gap/none).</summary>
		public int CurrentVisemeIndex
		{
			get
			{
				WaitForSolve();
				return _currentVisemeIndex;
			}
		}

		/// <summary>
		/// The name of the viseme the mouth is making now, for display. <c>"(gap)"</c> between two cues, and an
		/// em dash when nothing is playing.
		/// </summary>
		public string CurrentVisemeName
		{
			get
			{
				WaitForSolve();
				return _currentVisemeDisplay;
			}
		}

		/// <summary>Whether the driver is actively playing cue data.</summary>
		public bool IsPlayingCues
		{
			get
			{
				WaitForSolve();
				return _isPlaying && _activeCueData != null;
			}
		}
	}
}
