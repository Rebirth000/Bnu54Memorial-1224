// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Globalization;
using Unity.Profiling;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	public partial class FaceCueBrain
	{
#if FACECUE_PROFILERMARKERS


		private static readonly ProfilerMarker s_MarkerUClock = new ProfilerMarker("FaceCue.Brain.U.Clock");
		private static readonly ProfilerMarker s_MarkerUSpeaker = new ProfilerMarker("FaceCue.Brain.U.Speaker");
		private static readonly ProfilerMarker s_MarkerUListener = new ProfilerMarker("FaceCue.Brain.U.Listener");
		private static readonly ProfilerMarker s_MarkerUEmotion = new ProfilerMarker("FaceCue.Brain.U.Emotion");
		private static readonly ProfilerMarker s_MarkerLDisplayStep = new ProfilerMarker("FaceCue.Brain.L.DisplayStep");
		private static readonly ProfilerMarker s_MarkerLSnapshotBases = new ProfilerMarker("FaceCue.Brain.L.SnapshotBases");
		private static readonly ProfilerMarker s_MarkerLAnimatorInterp = new ProfilerMarker("FaceCue.Brain.L.AnimatorInterp");
		private static readonly ProfilerMarker s_MarkerLEyes = new ProfilerMarker("FaceCue.Brain.L.Eyes");
		private static readonly ProfilerMarker s_MarkerLSpeech = new ProfilerMarker("FaceCue.Brain.L.Speech");
		private static readonly ProfilerMarker s_MarkerLResolve = new ProfilerMarker("FaceCue.Brain.L.Resolve");
		private static readonly ProfilerMarker s_MarkerLDisplay = new ProfilerMarker("FaceCue.Brain.L.Display");
		private static readonly ProfilerMarker s_MarkerLComposeHeld = new ProfilerMarker("FaceCue.Brain.L.ComposeHeld");
		private static readonly ProfilerMarker s_MarkerLSpeechMap = new ProfilerMarker("FaceCue.Brain.L.Speech.Map");
		private static readonly ProfilerMarker s_MarkerLSpeechFloor = new ProfilerMarker("FaceCue.Brain.L.Speech.Floor");
		private static readonly ProfilerMarker s_MarkerLSpeechPrologue = new ProfilerMarker("FaceCue.Brain.L.Speech.Prologue");
		private static readonly ProfilerMarker s_MarkerLSpeechResidual = new ProfilerMarker("FaceCue.Brain.L.Speech.Residual");
		private static readonly ProfilerMarker s_MarkerLSpeechAudioSteps = new ProfilerMarker("FaceCue.Brain.L.Speech.AudioSteps");
		private static readonly ProfilerMarker s_MarkerLSpeechEpilogue = new ProfilerMarker("FaceCue.Brain.L.Speech.Epilogue");
		private static readonly ProfilerMarker s_MarkerLSpeechLateStages = new ProfilerMarker("FaceCue.Brain.L.Speech.LateStages");



		private static readonly ProfilerMarker s_MarkerLResolveCapture = new ProfilerMarker("FaceCue.Brain.L.Resolve.Capture");
		private static readonly ProfilerMarker s_MarkerLResolveCommitDeltas = new ProfilerMarker("FaceCue.Brain.L.Resolve.CommitDeltas");
		private static readonly ProfilerMarker s_MarkerLDisplayBlend = new ProfilerMarker("FaceCue.Brain.L.Display.Blend");
		private static readonly ProfilerMarker s_MarkerLDisplayLayer = new ProfilerMarker("FaceCue.Brain.L.Display.Layer");


		private static readonly ProfilerMarker s_MarkerRootUpdate = new ProfilerMarker("FaceCue.Brain.Root.Update");
		private static readonly ProfilerMarker s_MarkerRootLate = new ProfilerMarker("FaceCue.Brain.Root.Late");
#endif







		[Tooltip("Runs this character's whole facial simulation on one shared clock, so the face looks the same " +
		         "at any frame rate.\n\nThe switch is here for compatibility, and there is normally no reason " +
		         "to turn it off.")]
		[SerializeField] private bool _coordinatedMode = true;



		[Tooltip("Where this character's facial work runs.\n\nThe face looks the same whichever is picked.\n\n" +
		         "Auto: FaceCue picks.\nMain Thread: everything inside the character's own LateUpdate, in the order the " +
		         "characters update in.\nWorker Threads: the face is worked out on worker threads, in parallel with the main " +
		         "thread, and Apply At says where in the frame the result is written.")]
		[SerializeField] private FacialSolveThreads _solveThreads = FacialSolveThreads.Auto;

		[Tooltip("Where in the frame this character's result is written, when the character is calculated on worker threads." +
		         "\n\nThe face looks the same whichever is picked. The later values give the worker threads longer to " +
		         "finish, so more of the work stays off the main thread, and make the rig final later in the frame for a " +
		         "script that reads it.\n\n" +
		         "Auto: FaceCue picks.\nAt Character LateUpdate: written in the character's own LateUpdate.\n" +
		         "After Every LateUpdate: written once the project's other late updates have run. Also where At " +
		         "PostLateUpdate lands when the engine's loop cannot carry its step.\n" +
		         "At PostLateUpdate: written early in Unity's PostLateUpdate phase, just before the engine prepares its " +
		         "meshes for drawing.")]
		[SerializeField] private FacialApplyAt _applyAt = FacialApplyAt.Auto;


		[Tooltip("Makes FaceCue's last write of the frame land at one moment on every setting but Before Skinning, in the editor " +
		         "and in a built game alike, so the editor draws what a built game draws.\n\n" +
		         "This matters when another script moves one of this character's bones after FaceCue writes it. FaceCue puts its " +
		         "own pose back on that bone at the same moment as At PostLateUpdate, and the character's OnPostApply comes right " +
		         "after. Off, on Main Thread, At Character LateUpdate and After Every LateUpdate, it does so at Unity's " +
		         "onBeforeRender, which a built game reaches before drawing the frame and the editor after it, so the editor can " +
		         "show that script's pose.")]
		[SerializeField] private bool _protectConsistentWriteTiming = true;



		[Tooltip("When this character reads where its look target is.\n\n" +
		         "Auto: FaceCue picks.\nSampled: the target is read where it was drawn on the previous frame, after " +
		         "everything in the scene has moved. Every character sees the same positions, whatever order they update " +
		         "in, and a moving target trails the look by one frame, though a new look starts from where its target " +
		         "stands.\nLive: the target is read as it stands when this " +
		         "character's facial update begins. A frame fresher, and where that is depends on the script order and on " +
		         "the Solve Schedule.")]
		[SerializeField] private LookTargetTiming _lookTargetTiming = LookTargetTiming.Auto;

		[Tooltip("When this character reads where its look target is, for a target that is one of another FaceCue " +
		         "character's bones: its eye, say, or its head.\n\n" +
		         "A look set with SetLookTargetCharacter, or by a look target source that names a character, always reads " +
		         "where that character was drawn on the previous frame, whichever value is picked here.\n\n" +
		         "Auto: FaceCue picks.\nSampled: the bone is read where that character was drawn on the previous frame, " +
		         "so the look lands where its face is.\nLive: the bone is read before the other character has been " +
		         "calculated for the frame. Kept for compatibility.")]
		[SerializeField] private LookTargetTiming _characterLookTargetTiming = LookTargetTiming.Auto;

		[Tooltip("At PostLateUpdate and Before Skinning, or with Protect Consistent Write Timing on. How the losses of FaceCue's step in the player loop are counted toward the fall-back, " +
		         "which comes at the third loss. Per Scene starts the count afresh on every scene load, and " +
		         "gives the step back after a fall-back. Per Session counts for the whole run. Retry After a Minute tries the step " +
		         "again a minute after a fall-back. One value for the whole project: the last character to start sets it. A " +
		         "developer setting while it is measured.")]
		[SerializeField] private FacialStepLossScope _stepLossScope = FacialStepLossScope.Scene;

		[Tooltip("Reports, once, when another script moves one of this character's bones behind FaceCue's update, or asks " +
		         "FaceCue for the face before it is finished. Either can happen only on a schedule that applies late in " +
		         "the frame. Off, the counts still show here and nothing is written to the Console.")]
		[SerializeField] private bool _reportConflicts = true;


		[SerializeField, HideInInspector] private List<string> _dismissedWiringFindings = new List<string>();

		[Tooltip("How many times per second the facial simulation advances.\n\n" +
		         "Higher is more precise during fast speech, at a small performance cost. This is a " +
		         "quality dial, the look stays consistent across frame rates either way.")]
		[SerializeField] private FacialRateTier _calculationRateTier = FacialRateTier.Hz60;

		[Tooltip("A custom simulation rate, in steps per second.")]
		[SerializeField] private int _customCalculationRate = 120;



		[Tooltip("How many times per second the finished face is written to the character.\n\nNever exceeds the " +
		         "Calculation Rate. On screens slower than this rate the face writes at the screen's own pace " +
		         "instead.\n\nDisplay: writes on a fixed number of the game's own frames, chosen by the " +
		         "Display Divisor, so the motion lands evenly whatever the game's frame rate is.")]
		[SerializeField] private FacialRateTier _outputRateTier = FacialRateTier.Hz60;

		[Tooltip("A custom output rate, in writes per second.")]
		[SerializeField] private int _customOutputRate = 60;

		[Tooltip("With the Output Rate on Display, how many of the game's frames each write " +
		         "spans.\n\n" +
		         "Full writes every frame, Half every second frame, Quarter every fourth, as far as Rate " +
		         "Range allows. Each write lands exactly on a frame, which reads steadier than a fixed " +
		         "rate the frames cannot divide.")]
		[SerializeField] private FacialDisplayDivisor _displayRateDivisor = FacialDisplayDivisor.Full;




		[Tooltip("With the Output Rate on Display, the slowest and fastest the character is written, in writes per " +
		         "second.\n\nDisplay follows the game's own frame rate, so a very slow or very fast game would carry " +
		         "the character with it. Below the range the character is written on more of the frames, above it on " +
		         "fewer, until the rate fits. A game slower than the lowest is followed frame by frame.")]
		[SerializeField] private int _displayRateMinimum = DefaultDisplayRateMinimum;

		[Tooltip("The fastest end of Rate Range, in writes per second.")]
		[SerializeField] private int _displayRateMaximum = DefaultDisplayRateMaximum;



		[Tooltip("How the character keeps time when frames are generated between the ones the game renders.\n\n" +
		         "The generated frames FaceCue recognises are the ones a standalone headset makes, such as Application " +
		         "SpaceWarp on a Quest.\n\n" +
		         "Auto: the choice recommended for the platform.\n" +
		         "Rendered Frames Only: the character is written once for each rendered frame, and the generated " +
		         "frames carry it in between. Less work, and no delay.\n" +
		         "Keep Rate & Smooth: the character keeps its Output Rate and is smoothed onto the rendered frames. A " +
		         "touch smoother, and a little later on screen.")]
		[SerializeField] private GeneratedFramesMode _generatedFrames = GeneratedFramesMode.Auto;

		[PatzerArcturusPompadour(nameof(octavoParison))] private const string s_arcturusHypha = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("NUPP_IKAT_HOKIDACHI")] private sealed class PatzerArcturusPompadour : System.Attribute { public PatzerArcturusPompadour(string text) { _ = text; } }
		[Tooltip("How the character keeps time when the game's frames arrive slower than the character is written, and " +
		         "unevenly, so some frames carry one write and others two.\n\n" +
		         "Auto: the choice recommended for the platform.\n" +
		         "Keep Rate & Smooth: the character keeps its rate and is smoothed onto the frames. Even, and a little " +
		         "later on screen.\n" +
		         "Lower Rate & Smooth: the character is written less often, as far as the frames need, and smoothed onto " +
		         "them. Even, a little later on screen, and less work.\n" +
		         "Off: the character keeps its rate unsmoothed, so its motion can step unevenly.")]
		[SerializeField] private FrameDropsMode _frameDrops = FrameDropsMode.Auto;

		[Tooltip("Applies the Generated Frames choice also where the game's own frame-rate setting is below the " +
		         "Output Rate with no frames generated: a target frame rate, or vSync on every second refresh. Off, " +
		         "those frames are left to the Output Rate.")]
		[SerializeField] private bool _applyToFrameCaps;



		[Tooltip("How often the character is calculated when Clock Adaptation or a Rate Table cell changes how often " +
		         "it is written.\n\n" +
		         "Retain: calculated as often as the Calculation Rate says, whatever the writes do.\n" +
		         "Match: calculated once for each write.\n" +
		         "Scale: keeps the Calculation Rate's proportion to the Output Rate, so calculating twice per write " +
		         "stays twice per write.")]
		[SerializeField] private CalculationOnAdaptedRate _calculationOnAdaptedRate = CalculationOnAdaptedRate.Scale;



		[Tooltip("Smooths the character between output writes on screens that run ahead of the output rate.\n\nWhile " +
		         "smoothing is on the character trails the newest write by one output interval, so choose Off where " +
		         "that delay matters more than the smoothness.\n\nAuto: smooths while the screen outpaces the output " +
		         "rate, within the rules under Smoothing Adaptation and the Rate Table.\nOn: always smooths, whatever " +
		         "the screen, the distance or the Rate Table.\nOff: never smooths, the character holds each write until " +
		         "the next.")]
		[SerializeField] private DisplaySmoothingMode _displaySmoothingMode = DisplaySmoothingMode.Auto;




		[Tooltip("How Auto treats a connected VR headset, standalone or running from a PC.\n\nUntil Measured: " +
		         "smoothing stays on until the screen's pace has been read, then Auto decides as usual.\nAlways: " +
		         "smoothing stays on while a headset is connected, at any distance and in every Rate Table cell, at " +
		         "the usual cost of one interval's delay.\nIgnore: the headset gets no special treatment.")]
		[SerializeField] private VrSmoothingRule _vrSmoothingRule = VrSmoothingRule.UntilMeasured;






		[Tooltip("How far from the camera a character is still smoothed on a VR headset. Farther away its steps are " +
		         "too small to show, so the smoothing's work is skipped. VR Headsets set to Always keeps smoothing on " +
		         "at any distance.")]
		[SerializeField] private float _vrSmoothingRange = DefaultHeadsetSmoothingRange;

		[Tooltip("How far from the camera a character is still smoothed on a desktop or laptop screen. Farther away " +
		         "its steps are too small to show, so the smoothing's work is skipped. The distance counts a zoomed-in " +
		         "camera as nearer.")]
		[SerializeField] private float _desktopSmoothingRange = DefaultDesktopSmoothingRange;

		[Tooltip("How far from the camera a character is still smoothed on a phone or tablet. Farther away its steps " +
		         "are too small to show, so the smoothing's work is skipped. The distance counts a zoomed-in camera as " +
		         "nearer.")]
		[SerializeField] private float _mobileSmoothingRange = DefaultMobileSmoothingRange;



		internal const float DefaultHeadsetSmoothingRange = 10f;
		internal const float DefaultDesktopSmoothingRange = 15f;
		internal const float DefaultMobileSmoothingRange = 8f;
		internal const float SmoothingRangeWarningShare = 0.8f;

		internal static float DefaultSmoothingRangeFor(SmoothingScreen screen) => screen switch
		{
			SmoothingScreen.Headset => DefaultHeadsetSmoothingRange,
			SmoothingScreen.Mobile => DefaultMobileSmoothingRange,
			_ => DefaultDesktopSmoothingRange,
		};


		internal static bool SmoothingRangeShowsSteps(SmoothingScreen screen, float range) =>
			range >= 0f && range < DefaultSmoothingRangeFor(screen) * SmoothingRangeWarningShare - SmoothingRangeLineTolerance;


		private const float SmoothingRangeLineTolerance = 1e-3f;


		internal static float NearestDefaultSmoothingRange =>
			Mathf.Min(DefaultHeadsetSmoothingRange, Mathf.Min(DefaultDesktopSmoothingRange, DefaultMobileSmoothingRange));

		[PatzerArcturusPompadour(nameof(s_isochronismHyphaBordureCroupade))] private const string octavoParison = "You may not pass it on as an asset in itself, altered or not.";

		[Tooltip("Rests the eyes, head motion and breathing on frames where nothing has moved on, instead of " +
		         "re-sending the pose they already wrote.\n\nThe face holds that pose either way.")]
		[SerializeField] private bool _holdBetweenSteps = true;

		[Tooltip("Stops this character's face entirely while on: nothing is simulated, nothing is " +
		         "written, and its clock stands still.\n\n" +
		         "For a character that is off screen or too far away to read. The face first eases onto " +
		         "the body's own pose over the Freeze Blend, and when it is turned off again it picks up exactly " +
		         "where it stopped, since no time passed for it. The body's own animation keeps playing underneath.")]
		[SerializeField] private bool _frozen;



		[Tooltip("How long the character takes to settle into a freeze and to come back out of it.\n\n" +
		         "Fading to rest, the face fades onto the body's own pose over this time, and back off it when it " +
		         "thaws. Holding its pose, the character eases from the held pose back into its live one over this " +
		         "time.\n\n0 makes both happen in a single frame.")]
		[SerializeField, Range(0f, 2000f)] private float _freezeBlendMs = 300f;





		[Tooltip("Restarts the face's step timing when it thaws, instead of carrying on from where it stopped.")]
		[SerializeField] private bool _thawResetClocks = true;

		[Tooltip("Starts the display smoothing again from the pose on screen when the face thaws.")]
		[SerializeField] private bool _thawReanchorDisplayBlend = true;

		[Tooltip("Starts the eyes' and head's look again from wherever the body left the head when the face thaws, " +
		         "easing into it rather than taking it up where it was.")]
		[SerializeField] private bool _thawRestartEyeLook = true;

		[Tooltip("Starts the smoothing of the animation underneath again from where the animation is when the face thaws, " +
		         "instead of gliding on from where it was when the face froze.")]
		[SerializeField] private bool _thawReseedBaseSmoothing = true;



		[System.NonSerialized] private float _freezeWeight = 1f;



		[System.NonSerialized] private bool _frozenPass;
		[System.NonSerialized] private bool _wasFrozenPass;



		[Tooltip("How this character keeps time with its voice between the audio's own updates.\n\n" +
		         "Smoothed: moves on steadily from each update.\n" +
		         "Self-Correcting: moves on steadily and keeps settling onto the voice, so every line meets it the same way.\n" +
		         "Raw: follows the updates as they come. For troubleshooting a platform where the mouth timing looks wrong.")]
		[SerializeField] private AudioClockMode _audioClockMode = AudioClockMode.SelfCorrecting;


		[Tooltip("How the Self-Correcting audio clock lines the mouth up with the voice, on platforms whose audio keeps " +
		         "time differently.\n\nAlways On: one correction everywhere. Right in an installed player, early in a " +
		         "browser.\nPlatform-Adaptive: the correction for the platform the game is running on.\n" +
		         "Dynamic-Adaptive: the correction this device needs, learned while the character speaks.")]
		[SerializeField] private AudioClockLeadMode _audioClockLead = AudioClockLeadMode.DynamicAdaptive;




		[Tooltip("What this character's mouth keeps time with on a line played from a Timeline.\n\n" +
		         "The sound a Timeline plays can start a little apart from the Timeline's own time, by a different amount on " +
		         "each line and more so in a recording. Following the sound has every line meet its voice the same way, in " +
		         "play and in a recording.\n\n" +
		         "Sound: the line's audio as it is actually played, or the Timeline's time where the audio can't be read.\n" +
		         "Timeline: the Timeline's own time.\n\n" +
		         "A Phoneme Cues track can keep the Timeline's time for its own lines with its Follow the Sound switch.\n\n" +
		         "A line an FMOD Event Track plays keeps the Timeline's time in a fixed-rate recording under either " +
		         "choice, since FMOD's sound does not move with the recording.")]
		[SerializeField] private TimelineSoundFollow _timelineSoundFollow = TimelineSoundFollow.Sound;


		internal TimelineSoundFollow TimelineSoundFollowSetting => _timelineSoundFollow;

		[Tooltip("How a Timeline line keeps up with its sound once it has found it.\n\n" +
		         "Held: settles on the sound as the line starts and keeps that, catching up after a long stall.\n" +
		         "Tracked: keeps following the sound throughout the line.")]
		[SerializeField] private TimelineSoundReading _timelineSoundReading = TimelineSoundReading.Held;





		[Tooltip("How thoroughly a Timeline line's sound is looked for during play.\n\n" +
		         "Quick: less work as each line starts. A line that opens on a breath or a hiss, such as a word starting " +
		         "with h, s or f, can keep the Timeline's own time.\n" +
		         "Accurate: finds the sound of every line, for a little more work as each line starts.")]
		[SerializeField] private TimelineSoundSearch _timelineSoundSearchInPlay = TimelineSoundSearch.Quick;

		[Tooltip("How thoroughly a Timeline line's sound is looked for in a recording made a frame at a time, such as " +
		         "the Unity Recorder's.\n\n" +
		         "Quick: less work as each line starts. A line that opens on a breath or a hiss, such as a word starting " +
		         "with h, s or f, can keep the Timeline's own time.\n" +
		         "Accurate: finds the sound of every line, for a little more work as each line starts.")]
		[SerializeField] private TimelineSoundSearch _timelineSoundSearchInRecordings = TimelineSoundSearch.Accurate;



		[Tooltip("Keeps the memory a Phoneme track uses to find its line's sound on this character, ready for the next " +
		         "Timeline.\n\n" +
		         "Off, that memory is released as each Timeline ends and taken again when the next one starts. Turn it off " +
		         "only if a line keeps time with its sound differently after an earlier Timeline has played.")]
		[SerializeField] private bool _keepTimelineSoundBuffers = true;

		[Tooltip("How this character's organic randomness is seeded, the blinks, saccades, sway and mood " +
		         "shifts.\n\nShared: one stream across the project.\nUnique: its own stream, so identical " +
		         "characters don't blink in step.\nCustom: the seed below, for the same motion run to run.")]
		[SerializeField] private FacialSeedMode _seedMode = FacialSeedMode.Unique;

		[Tooltip("The seed used in Custom mode. Any non-zero value. Two characters sharing a value draw the " +
		         "same randomness, so identical characters blink and sway in step.")]
		[SerializeField] private int _seed = 12345;



		private const int MaxCustomRate = 244;




		internal const int MinCustomRate = 3;







		internal const float MaxWallCarrySeconds = 0.5f;


		internal const int MostWallStepsPerFrame = (int)(MaxWallCarrySeconds * MaxCustomRate) + 1;





		private readonly CoordinatedFacialTimeProvider _coordinatedClock = new CoordinatedFacialTimeProvider();
		private readonly FacialDisplaySmoothing _displaySmoothing = new FacialDisplaySmoothing();
		private System.Action<long, float> _replaceHeldCapture;


		internal FacialDisplaySmoothing DisplaySmoothingForProbe => _displaySmoothing;

		private bool _coordinatedActive;

		private bool _shapeBucketsSized;
		private int _boundShapeCount;
		private float _wallBudget;
		private int _wallStepsThisFrame;
		private float _wallStepEpoch;




		private float _lastCalcDelta;
		private int _passCounter;
		private int _speechModePassStamp = -1;
		private float _outputBudget;
		private float _frameDt;
		private int _simStepIndex;


		private int _audioStepOrdinal;



		private int _audioPairOffset;
		private bool _audioPairLatched;
		private int _audioStepsThisFrame;
		private bool _mouthFollowsTicks;

		internal static bool MouthFollowsTicksAtEqualRates = true;


		internal static readonly float AudioStepLeadSeconds = 0.003f;


		internal static readonly float AudioPhaseToleranceSeconds = 0.002f;
		private int _outputTicksThisFrame;




		private int _outputTickCounter;
		private int _frameBucketBase;


		private const int HitchContentCapTicks = 4;

		internal const int MostResolvesPerFrame = HitchContentCapTicks;


		private bool _hitchCapEngaged;



		private float _frameOutputDelta;
		private bool _spiralClamped;




		private readonly StepLockedTicks _stepTicks = new StepLockedTicks();
		private bool _ticksLockedToSteps;




		[System.NonSerialized] private bool _keepPhaseOnRateChange = true;




		internal static float MaxKeptCarrySteps = 2f;




		[System.NonSerialized] private bool _resolveShownTicksOnly = true;





		[System.NonSerialized] private bool _steadyLockedWalk = true;

		internal bool SteadyLockedWalkForHarness
		{
			get => _steadyLockedWalk;
			set => _steadyLockedWalk = value;
		}

		internal bool KeepPhaseOnRateChangeForHarness
		{
			get => _keepPhaseOnRateChange;
			set => _keepPhaseOnRateChange = value;
		}

		internal bool ResolveShownTicksOnlyForHarness
		{
			get => _resolveShownTicksOnly;
			set => _resolveShownTicksOnly = value;
		}









		private float _smoothedFrameDt;



		private float _signalElapsed;
		private bool _smoothingEngaged;
		private float _smoothingStrength;

		private float _blendTrailScale = 1f;
		private int _smoothingEngageCount;
		private int _smoothingDisengageCount;





		private float _frameRateOverride = float.NaN;



		private const float SmoothingSignalTau = 0.5f;





















		private const float SmoothingEngageMargin = 1.15f;
		private const float SmoothingDisengageMargin = 1.05f;




		private const float SmoothingRampSeconds = 0.4f;



		private const float SmoothingRangeReturnFraction = 0.9f;
		private bool _pastSmoothingRange;


		private static int s_screenFrame = -1;
		private static SmoothingScreen s_screen;




		private const float MinSignalFrameDt = 1e-4f;







		private ExtrapolatedAudioClock _audioClock;
		private float _steppedAudioTime;
		private bool _hasAudioAnchor;
		private float _audioWallOffset;



		private float _realtimeOverride = float.NaN;


		private readonly CoordinatedWallStepMap _wallStepMap = new CoordinatedWallStepMap();





		private float _harnessFrameDt = float.NaN;
		private float _harnessRealtime;





		private IFacialTimeProvider _displacedSpeechProvider;
		private IFacialTimeProvider _displacedEmotionProvider;
		private IFacialTimeProvider _displacedEyesProvider;
		private IFacialTimeProvider _displacedListenerProvider;
		private IFacialTimeProvider _displacedResolverProvider;



		private IFacialTimeProvider _displacedDetectionProvider;















		[System.NonSerialized] internal bool StepSpeech = true;






		[System.NonSerialized] internal bool StepProsody = true;






		[System.NonSerialized] internal bool StepBreath = true;


		[System.NonSerialized] internal bool StepEmotion = true;


		[System.NonSerialized] internal bool StepEyes = true;


		[System.NonSerialized] internal bool StepListener = true;



		private const float MaxAudioCatchupSeconds = 0.25f;




		private const float MaxAudioLagSeconds = 0.1f;





		internal bool CoordinatedActive => _coordinatedActive;







		internal bool CoordinatedConfigured => _coordinatedMode;






		internal int SimStepIndex => _simStepIndex;







		[System.NonSerialized] private int _resolvedBaseSeed;
		[System.NonSerialized] private bool _baseSeedResolved;
		[System.NonSerialized] private int _seedVersion;








		internal int ResolvedBaseSeed
		{
			get
			{
				if (!_baseSeedResolved)
				{
					_resolvedBaseSeed = ResolveBaseSeed();
					_baseSeedResolved = true;
				}
				return _resolvedBaseSeed;
			}
		}





		internal int SeedVersion => _seedVersion;

		private int ResolveBaseSeed()
		{
			switch (_seedMode)
			{
				case FacialSeedMode.Unique:
				{




					int h = GetHashCode() * -1521134295;
					return h != 0 ? h : 1;
				}
				case FacialSeedMode.Custom:
					return _seed != 0 ? _seed : 1;
				default:
					return 0;
			}
		}






		internal void ForceSeedForHarness(FacialSeedMode mode, int seed)
		{
			_seedMode = mode;
			_seed = seed;
			_baseSeedResolved = false;
			_seedVersion++;
		}


		internal (FacialSeedMode mode, int seed) CaptureSeedConfig() => (_seedMode, _seed);







		internal bool IsOutputFrame => _outputTicksThisFrame > 0;


		internal int OutputTicksForHarness => _outputTicksThisFrame;






		private bool RestUnstepped => _holdBetweenSteps
			&& _wallStepsThisFrame == 0 && _outputTicksThisFrame == 0;






		internal bool ConsumeSpiralClampFlag()
		{
			bool clamped = _spiralClamped;
			_spiralClamped = false;
			return clamped;
		}






		internal bool ConsumeStaircaseFallback => _audioClockMode == AudioClockMode.Raw;

		private bool SelfCorrectingAudioClock => _audioClockMode == AudioClockMode.SelfCorrecting;





		/// <summary>
		/// The active calculation rate in steps per second, after tier and custom
		/// resolution.
		/// </summary>
		public int ResolvedCalculationRate
		{
			get
			{
				WaitForSolve();





				if (_calculationRateTier == FacialRateTier.MatchDisplay) WarnCalculationTierMisuse();


				if (PanelLocked || ClockAdapted) return Mathf.RoundToInt(1f / CalcDelta);

				return ResolveCalculationRate(_calculationRateTier, _customCalculationRate,
					_outputRateTier, _customOutputRate);
			}
		}

















		internal static int ResolveCalculationRate(FacialRateTier calcTier, int calcCustomRate,
			FacialRateTier outputTier, int outputCustomRate)
		{
			if (calcTier == FacialRateTier.MatchOutput && outputTier != FacialRateTier.MatchDisplay)
				return ResolveRate(outputTier, outputCustomRate);

			return ResolveRate(calcTier, calcCustomRate);
		}

		/// <summary>
		/// The active output rate in writes per second. Structurally clamped to the
		/// calculation rate, whatever the serialized fields say. Rounded when the output
		/// dial follows the screen. <see cref="ResolvedOutputRateHz"/> carries the exact value.
		/// </summary>
		public int ResolvedOutputRate
		{
			get
			{
				WaitForSolve();
				return _outputRateTier == FacialRateTier.MatchDisplay || ClockAdapted
				? Mathf.RoundToInt(ResolvedOutputRateHz)
				: ResolveOutputRate(_outputRateTier, _customOutputRate, ResolvedCalculationRate);
			}
		}

		/// <summary>
		/// The active output rate in writes per second, exact. Differs from
		/// <see cref="ResolvedOutputRate"/> only when the output dial follows the screen and
		/// the screen's refresh does not divide evenly (a quarter of 90 Hz is 22.5).
		/// </summary>
		public float ResolvedOutputRateHz
		{
			get
			{
				WaitForSolve();
				return 1f / OutputDelta;
			}
		}

		/// <summary>
		/// The active calculation rate in steps per second, exact. See
		/// <see cref="ResolvedOutputRateHz"/> for when this differs from the rounded form.
		/// </summary>
		public float ResolvedCalculationRateHz
		{
			get
			{
				WaitForSolve();
				return 1f / CalcDelta;
			}
		}

		/// <summary>
		/// With the output dial on <see cref="FacialRateTier.MatchDisplay"/>, how many of the
		/// screen's frames each write spans. Ignored on every other output tier.
		/// </summary>
		public FacialDisplayDivisor DisplayRateDivisor
		{
			get
			{
				CatchUpIfSetAside();
				return _displayRateDivisor;
			}
			set
			{
				if (SetAsideDisplayRateDivisor(value)) return;
				_displayRateDivisor = value;
			}
		}





		internal int RenderedFramesPerScreenFrame => _renderedFrames;

		/// <summary>
		/// The calculation rate preset this character runs on. Setting it takes effect on the next step, and
		/// walks the output tier down with it when the new rate cannot support the one already set.
		/// </summary>
		/// <remarks>
		/// <see cref="FacialRateTier.Custom"/> reads the serialized custom calculation rate rather than a
		/// rate of its own, so setting the tier to Custom without having authored that rate leaves the
		/// character on whatever it already held. <see cref="FacialRateTier.MatchDisplay"/> is an
		/// output-only tier and is not valid here.
		/// </remarks>
		/// <seealso cref="ResolvedCalculationRate"/>
		/// <seealso cref="OutputRateTier"/>
		public FacialRateTier CalculationRateTier
		{
			get
			{
				CatchUpIfSetAside();
				return _calculationRateTier;
			}
			set
			{
				if (SetAsideCalculationRateTier(value)) return;



				if (value == FacialRateTier.MatchDisplay)
				{
					FaceCueConsole.Warning(
						"Calculation Rate Not Changed on Character " +
						FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
						FaceCueConsole.Value("Display") + " only applies to the Output Rate, since the " +
						"calculation has no display of its own to match, so the Calculation Rate is left as it " +
						"was. Pick one of the Calculation Rate's own options.",
						this);
					return;
				}

				if (_calculationRateTier == value) return;
				_calculationRateTier = value;


				ClampRateConfig();
			}
		}

		/// <summary>
		/// The custom calculation rate in steps per second, read only while
		/// <see cref="CalculationRateTier"/> is <see cref="FacialRateTier.Custom"/>. Clamped to [3, 244]: below
		/// 3 Hz a period outruns the budget carry and the face would never step.
		/// </summary>
		public int CustomCalculationRate
		{
			get
			{
				CatchUpIfSetAside();
				return _customCalculationRate;
			}
			set
			{
				if (SetAsideCustomCalculationRate(value)) return;
				int clamped = Mathf.Clamp(value, MinCustomRate, MaxCustomRate);
				if (_customCalculationRate == clamped) return;
				_customCalculationRate = clamped;
				ClampRateConfig();
			}
		}

		/// <summary>
		/// The output rate preset this character writes at. Asking for an output rate above the calculation
		/// rate raises the calculation rate to meet it, rather than refusing the request and quietly writing
		/// slower than asked.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The raise is deliberate and matches the inspector: the two dials are one setting with two halves,
		/// and a caller asking the face to write at 120 means it, so the half that has to move is the one
		/// that was not just set. Raising the calculation rate costs simulation time, so read
		/// <see cref="ResolvedCalculationRate"/> back if that matters.
		/// </para>
		/// <para>
		/// <see cref="FacialRateTier.MatchDisplay"/> is valid here and is not a fixed frequency: it follows
		/// the screen's refresh rate, one write every <see cref="DisplayRateDivisor"/> frames, and moves the
		/// calculation dial onto <see cref="FacialRateTier.MatchOutput"/> so the face is built on the same
		/// beat. It never outruns the calculation rate, so a calculation preset set afterwards caps it
		/// rather than being raised by it.
		/// </para>
		/// </remarks>
		/// <seealso cref="ResolvedOutputRate"/>
		/// <seealso cref="CalculationRateTier"/>
		public FacialRateTier OutputRateTier
		{
			get
			{
				CatchUpIfSetAside();
				return _outputRateTier;
			}
			set
			{
				if (SetAsideOutputRateTier(value)) return;
				if (value == FacialRateTier.MatchOutput)
				{
					FaceCueConsole.Warning(
						"Output Rate Not Changed on Character " +
						FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
						FaceCueConsole.Value("Output") + " only applies to the Calculation Rate, where it means " +
						"calculating as often as the face is shown, so the Output Rate is left as it was. Pick one of " +
						"the Output Rate's own options.",
						this);
					return;
				}

				if (_outputRateTier == value) return;
				_outputRateTier = value;




				if (value == FacialRateTier.MatchDisplay)
				{
					_calculationRateTier = FacialRateTier.MatchOutput;
					ClampRateConfig();
					return;
				}

				(_calculationRateTier, _customCalculationRate) = RaiseCalculationToOutput(
					_calculationRateTier, _customCalculationRate, _outputRateTier, _customOutputRate);

				ClampRateConfig();
			}
		}

		/// <summary>
		/// The custom output rate in writes per second, read only while <see cref="OutputRateTier"/> is
		/// <see cref="FacialRateTier.Custom"/>. Clamped to [3, 244], and raises the calculation rate to meet
		/// it the same way <see cref="OutputRateTier"/> does.
		/// </summary>
		public int CustomOutputRate
		{
			get
			{
				CatchUpIfSetAside();
				return _customOutputRate;
			}
			set
			{
				if (SetAsideCustomOutputRate(value)) return;
				int clamped = Mathf.Clamp(value, MinCustomRate, MaxCustomRate);
				if (_customOutputRate == clamped) return;
				_customOutputRate = clamped;

				(_calculationRateTier, _customCalculationRate) = RaiseCalculationToOutput(
					_calculationRateTier, _customCalculationRate, _outputRateTier, _customOutputRate);

				ClampRateConfig();
			}
		}










		private bool ClockAdapted => _appliedCellValid || _realFrameLock || _frameDropsHz > 0f
			|| (_outputRateTier == FacialRateTier.MatchDisplay && _renderedFrames > 1);


		private CalculationOnAdaptedRate EffectiveCalculationOnAdaptedRate =>
			_appliedCellValid && _rateTableCalculation != RateTableCalculation.Inherit
				? (CalculationOnAdaptedRate)((int)_rateTableCalculation - 1)
				: _calculationOnAdaptedRate;


		private int ConfiguredCalculationHz => ResolveRate(_calculationRateTier, _customCalculationRate);



		private float ConfiguredOutputHz
		{
			get
			{
				bool held = _appliedCellValid && _authoredRatesHeld;
				var tier = held ? _authoredOutputTier : _outputRateTier;
				float hz = tier == FacialRateTier.MatchDisplay
					? 1f / DisplayPeriod((held ? _authoredDivisor : _displayRateDivisor).Frames(), 1, _displayRateMinimum,
						out _, out _)
					: ResolveRate(tier, held ? _authoredOutputCustom : _customOutputRate);
				return _calculationRateTier == FacialRateTier.MatchOutput ? hz : Mathf.Min(hz, ConfiguredCalculationHz);
			}
		}



		private bool CalculationLandsOnOutput(bool adapted)
		{
			if (_calculationRateTier == FacialRateTier.MatchOutput) return true;
			if (!adapted) return false;
			var policy = EffectiveCalculationOnAdaptedRate;
			return policy == CalculationOnAdaptedRate.Match
				|| (policy == CalculationOnAdaptedRate.Scale
					&& ConfiguredCalculationHz <= ConfiguredOutputHz + MinimumRateEpsilon);
		}


		private float CalculationDeltaFor(float outputDelta, bool adapted)
		{
			if (CalculationLandsOnOutput(adapted)) return outputDelta;
			int calculation = ConfiguredCalculationHz;
			if (!adapted || EffectiveCalculationOnAdaptedRate == CalculationOnAdaptedRate.Retain) return 1f / calculation;


			float proportion = calculation / ConfiguredOutputHz;
			return Mathf.Max(outputDelta / proportion, 1f / MaxCustomRate);
		}



		private float AdaptedOutputDelta => _frameDropsHz > 0f ? 1f / _frameDropsHz
			: _outputRateTier == FacialRateTier.MatchDisplay || _realFrameLock ? PanelOutputDelta
			: 1f / ResolveRate(_outputRateTier, _customOutputRate);



		private float RateInForceDelta => _outputRateTier == FacialRateTier.MatchDisplay
			? DisplayPeriod(_displayRateDivisor.Frames(), 1, LiveDisplayMinimum, out _, out _)
			: 1f / ResolveRate(_outputRateTier, _customOutputRate);


		private int LiveDisplayMinimum => _appliedCellValid ? _tableDisplayMinimum : _displayRateMinimum;

		internal float CalcDelta => CalculationDeltaFor(AdaptedOutputDelta, ClockAdapted);



		private float OutputDelta => Mathf.Max(AdaptedOutputDelta, CalcDelta);



		[PatzerArcturusPompadour(nameof(s_coursingMalolactic))] private const string s_isochronismHyphaBordureCroupade = "You hold it under the Unity Asset Store agreement and its published terms.";
		private bool PanelLocked => _frameDropsHz <= 0f && (_realFrameLock
			|| (_outputRateTier == FacialRateTier.MatchDisplay && CalculationLandsOnOutput(ClockAdapted)));


		internal enum DisplayPeriodDecision
		{

			Divisor,


			MinimumRaisedDivisor,


			MaximumLoweredDivisor,


			MaximumRate,


			RenderedFrames
		}

		[System.NonSerialized] private DisplayPeriodDecision _displayPeriodDecision;
		[System.NonSerialized] private int _displayPeriodFrames = 1;


		internal DisplayPeriodDecision DisplayPeriodDecidedBy
		{
			get
			{
				WaitForSolve();
				return _displayPeriodDecision;
			}
		}


		internal int DisplayPeriodFrames
		{
			get
			{
				WaitForSolve();
				return _displayPeriodFrames;
			}
		}

		internal const int DefaultDisplayRateMinimum = 30;
		internal const int DefaultDisplayRateMaximum = 120;

		/// <summary>
		/// With the output dial on <see cref="FacialRateTier.MatchDisplay"/>, the slowest the character is written, in
		/// writes per second. The lower end of the inspector's Rate Range.
		/// </summary>
		/// <remarks>
		/// Display follows the game's own frame rate. A share of it under this rate is exchanged for the next finer share
		/// that clears it, so the writes stay on whole frames, and a game running slower than this is written once per
		/// rendered frame, never faster. Zero removes the lower end. Clamped to [0, 244]. Raising it past
		/// <see cref="DisplayMaximumRate"/> raises that too.
		/// </remarks>
		public int DisplayMinimumRate
		{
			get
			{
				CatchUpIfSetAside();
				return _displayRateMinimum;
			}
			set
			{
				if (SetAsideDisplayMinimumRate(value)) return;
				_displayRateMinimum = Mathf.Clamp(value, 0, MaxCustomRate);
				if (_displayRateMaximum > 0 && _displayRateMaximum < _displayRateMinimum)
					_displayRateMaximum = _displayRateMinimum;
			}
		}

		/// <summary>
		/// With the output dial on <see cref="FacialRateTier.MatchDisplay"/>, the fastest the character is written, in
		/// writes per second. The upper end of the inspector's Rate Range.
		/// </summary>
		/// <remarks>
		/// A share of the game's frame rate over this rate is exchanged for the next coarser share under it. A game with
		/// no frame grid to share, running uncapped with vSync off, is written at exactly this rate instead. Zero removes
		/// the upper end. Clamped to [0, 244]. Lowering it under <see cref="DisplayMinimumRate"/> lowers that too.
		/// </remarks>
		public int DisplayMaximumRate
		{
			get
			{
				CatchUpIfSetAside();
				return _displayRateMaximum;
			}
			set
			{
				if (SetAsideDisplayMaximumRate(value)) return;
				_displayRateMaximum = Mathf.Clamp(value, 0, MaxCustomRate);
				if (_displayRateMaximum > 0 && _displayRateMinimum > _displayRateMaximum)
					_displayRateMinimum = _displayRateMaximum;
			}
		}


		private const float MinimumRateEpsilon = 1e-3f;


		private const int MostDisplayPeriodFrames = 64;







		private float PanelOutputDelta
		{
			get
			{
				int rendered = Mathf.Max(1, _renderedFrames);

				if (_outputRateTier != FacialRateTier.MatchDisplay)
				{
					_displayPeriodDecision = DisplayPeriodDecision.RenderedFrames;
					_displayPeriodFrames = rendered;
					return rendered / EffectivePanelHz;
				}

				return DisplayPeriod(EffectiveDisplayFrames, rendered, LiveDisplayMinimum,
					out _displayPeriodDecision, out _displayPeriodFrames);
			}
		}


		private float DisplayPeriod(int frames, int rendered, int minimum, out DisplayPeriodDecision decision,
			out int periodFrames)
		{
			float hz = EffectivePanelHz;
			int maximum = _displayRateMaximum;

			if (minimum > 0 && hz / frames < minimum - MinimumRateEpsilon)
			{


				int candidate = frames;
				while (candidate > rendered)
				{
					int finer = ((candidate / 2 + rendered - 1) / rendered) * rendered;
					if (finer >= candidate) finer = rendered;
					candidate = Mathf.Max(finer, rendered);
					if (hz / candidate >= minimum - MinimumRateEpsilon) break;
				}
				decision = candidate < frames
					? DisplayPeriodDecision.MinimumRaisedDivisor
					: DisplayPeriodDecision.Divisor;
				periodFrames = candidate;
				return candidate / hz;
			}

			if (maximum > 0 && hz / frames > maximum + MinimumRateEpsilon)
			{
				if (!EffectiveFrameRateHasGrid)
				{
					decision = DisplayPeriodDecision.MaximumRate;
					periodFrames = 0;
					return 1f / maximum;
				}


				int candidate = frames;
				while (hz / candidate > maximum + MinimumRateEpsilon && candidate < MostDisplayPeriodFrames)
					candidate *= 2;
				decision = DisplayPeriodDecision.MaximumLoweredDivisor;
				periodFrames = candidate;
				return candidate / hz;
			}

			decision = DisplayPeriodDecision.Divisor;
			periodFrames = frames;
			return frames / hz;
		}

		private float EffectivePanelHz =>
			float.IsNaN(_panelRefreshOverride) ? (_siblingsHeld ? _panelHzHeld : PanelRefreshHz) : _panelRefreshOverride;

		private int EffectiveGeneratedFrames =>
			_generatedFramesOverride > 0 ? _generatedFramesOverride
			: _siblingsHeld ? _generatedFramesHeld : GeneratedFramesPerRenderedFrame;

		private bool EffectiveFrameRateHasGrid =>
			_frameRateHasGridOverride >= 0 ? _frameRateHasGridOverride == 1
			: _siblingsHeld ? _frameRateHasGridHeld : FrameRateHasGrid;

		private bool EffectiveFrameRateIsCap =>
			_frameRateIsCapOverride >= 0 ? _frameRateIsCapOverride == 1
			: _siblingsHeld ? _frameRateIsCapHeld : FrameRateIsCap;


		[System.NonSerialized] private int _generatedFramesHeld = 1;
		[System.NonSerialized] private bool _frameRateHasGridHeld = true;
		[System.NonSerialized] private bool _frameRateIsCapHeld;


		private GeneratedFramesMode ResolvedGeneratedFrames => _generatedFrames == GeneratedFramesMode.KeepRateAndSmooth
			? GeneratedFramesMode.KeepRateAndSmooth
			: GeneratedFramesMode.RenderedFramesOnly;



		[System.NonSerialized] private bool _realFrameLock;

		[System.NonSerialized] private int _lastGeneratedFrames = 1;




		private const float AdaptedRateFloorHz = 30f;


		internal enum ClockAdaptationRow
		{

			None,


			RenderedFramesOnly,


			KeepRateAndSmooth,


			FrameDrops
		}


		[System.NonSerialized] private ClockAdaptationRow _clockRow;


		internal ClockAdaptationRow ClockAdaptedBy => _clockRow;





		private void AdaptClock()
		{
			int generated = EffectiveGeneratedFrames;
			bool renderedOnly = ResolvedGeneratedFrames == GeneratedFramesMode.RenderedFramesOnly;

			if (generated != _lastGeneratedFrames)
			{
				ReseedRenderRateSignal(generated / EffectivePanelHz);
				_lastGeneratedFrames = generated;
			}



			if (generated > 1 && !renderedOnly)
			{
				_renderedFrames = 1;
				_realFrameLock = false;
				_frameDropsHz = 0f;
				ClearFrameDrops();
				_clockRow = ClockAdaptationRow.KeepRateAndSmooth;
				return;
			}



			if (_frameDropsHolding && ResolvedFrameDrops == FrameDropsArm.Off) ClearFrameDrops();
			if (_frameDropsHolding)
			{
				_renderedFrames = 1;
				_realFrameLock = false;
				SettleFrameDrops(generated, renderedOnly);
				_clockRow = ClockAdaptationRow.FrameDrops;
				return;
			}
			_frameDropsHz = 0f;

			_renderedFrames = generated > 1 && renderedOnly ? generated : 1;
			_realFrameLock = renderedOnly && RealFramesBelowOutput(generated);
			_clockRow = _realFrameLock || (generated > 1 && _outputRateTier == FacialRateTier.MatchDisplay)
				? ClockAdaptationRow.RenderedFramesOnly
				: ClockAdaptationRow.None;
		}


		private bool ClockRowSmooths =>
			_clockRow == ClockAdaptationRow.KeepRateAndSmooth || _clockRow == ClockAdaptationRow.FrameDrops;




		private bool RealFramesBelowOutput(int generated)
		{
			if (_frozen || _outputRateTier == FacialRateTier.MatchDisplay) return false;
			if (generated <= 1 && !(_applyToFrameCaps && EffectiveFrameRateIsCap)) return false;

			float real = EffectivePanelHz / Mathf.Max(1, generated);
			if (real < AdaptedRateFloorHz) return false;


			if (_appliedCellValid) return RateInForceHz >= real - MinimumRateEpsilon;

			int calc = ResolveCalculationRate(_calculationRateTier, _customCalculationRate, _outputRateTier, _customOutputRate);
			int output = ResolveOutputRate(_outputRateTier, _customOutputRate, calc);
			return output >= real - MinimumRateEpsilon;
		}



		[System.NonSerialized] private int _renderedFrames = 1;

		private const float RenderedFramesBand = 0.15f;


		private const float GridCompareEpsilon = 1e-6f;




		private int EffectiveDisplayFrames
		{
			get
			{
				int frames = _displayRateDivisor.Frames();
				int rendered = _renderedFrames;
				return rendered <= 1 ? frames : ((frames + rendered - 1) / rendered) * rendered;
			}
		}



		private float RenderedFrameDelta => _renderedFrames / EffectivePanelHz;


		[System.NonSerialized] private float _gridDrift;

		[System.NonSerialized] private float _steadyWalkFrame;


		private const float GridDriftPayback = 0.1f;
		private const float GridDriftPaybackLimit = 0.05f;




		private bool CompositorPacesFrames =>
			(EffectiveGeneratedFrames > 1 || s_lastXrReading > 1f) && Time.timeScale == 1f;







		private float SteadyLockedFrame(float renderDt, float panelFrame)
		{
			if (_steadyWalkFrame != panelFrame)
			{
				_gridDrift = 0.5f * panelFrame - Mathf.Repeat(_wallBudget, panelFrame);
				_steadyWalkFrame = panelFrame;
			}

			int slots = Mathf.RoundToInt(renderDt / panelFrame);
			if (slots < 1) return renderDt;

			float counted = slots * panelFrame;
			_gridDrift += renderDt - counted;

			float limit = GridDriftPaybackLimit * panelFrame;
			float pay = Mathf.Abs(_gridDrift) >= panelFrame
				? (int)(_gridDrift / panelFrame) * panelFrame
				: Mathf.Clamp(_gridDrift * GridDriftPayback, -limit, limit);
			_gridDrift -= pay;
			return counted + pay;
		}


		[System.NonSerialized] private float _panelRefreshOverride = float.NaN;





		internal float PanelRefreshHzForHarness
		{
			get => _panelRefreshOverride;
			set => _panelRefreshOverride = value;
		}


		[System.NonSerialized] private int _generatedFramesOverride;
		[System.NonSerialized] private int _frameRateHasGridOverride = -1;
		[System.NonSerialized] private int _frameRateIsCapOverride = -1;


		internal int GeneratedFramesForHarness
		{
			get => _generatedFramesOverride;
			set => _generatedFramesOverride = value;
		}


		internal int FrameRateHasGridForHarness
		{
			get => _frameRateHasGridOverride;
			set => _frameRateHasGridOverride = value;
		}


		internal int FrameRateIsCapForHarness
		{
			get => _frameRateIsCapOverride;
			set => _frameRateIsCapOverride = value;
		}


		internal bool RealFrameLockForHarness => _realFrameLock;


		internal GeneratedFramesMode GeneratedFramesModeForHarness
		{
			get => _generatedFrames;
			set => _generatedFrames = value;
		}


		internal CalculationOnAdaptedRate CalculationOnAdaptedRateForHarness
		{
			get => _calculationOnAdaptedRate;
			set => _calculationOnAdaptedRate = value;
		}


		internal float ConfiguredOutputRateHz
		{
			get
			{
				WaitForSolve();
				return ConfiguredOutputHz;
			}
		}


		internal int ConfiguredCalculationRate =>
			_calculationRateTier == FacialRateTier.MatchOutput ? 0 : ConfiguredCalculationHz;


		internal bool ApplyToFrameCapsForHarness
		{
			get => _applyToFrameCaps;
			set => _applyToFrameCaps = value;
		}

		private const float FallbackPanelHz = 60f;

		private const float MobileDefaultFrameRate = 30f;

		private const int MostGeneratedFrames = 4;
		private static float s_panelHz = FallbackPanelHz;
		private static int s_generatedFrames = 1;
		private static bool s_frameRateHasGrid = true;
		private static bool s_frameRateIsCap = true;
		private static int s_panelHzFrame = -1;
		private static readonly System.Collections.Generic.List<UnityEngine.XR.XRDisplaySubsystem> s_displays =
			new System.Collections.Generic.List<UnityEngine.XR.XRDisplaySubsystem>();








		[MainThreadOnly]
		internal static float PanelRefreshHz
		{
			get
			{
				RefreshFrameReadings();
				return s_panelHz;
			}
		}


		[MainThreadOnly]
		internal static int GeneratedFramesPerRenderedFrame
		{
			get
			{
				RefreshFrameReadings();
				return s_generatedFrames;
			}
		}


		[MainThreadOnly]
		internal static bool FrameRateHasGrid
		{
			get
			{
				RefreshFrameReadings();
				return s_frameRateHasGrid;
			}
		}





		[MainThreadOnly]
		internal static bool FrameRateIsCap
		{
			get
			{
				RefreshFrameReadings();
				return s_frameRateIsCap;
			}
		}

		private static void RefreshFrameReadings()
		{
			FaceCueMainThread.Require();
			if (Time.frameCount == s_panelHzFrame) return;
			s_panelHzFrame = Time.frameCount;

			float xr = XrDisplayRefresh();
			float screen = ScreenRefresh();
			float hz;
			int generated = 1;
			bool grid = true;
			bool cap = true;

			if (xr > 1f)
			{



				if (Application.platform == RuntimePlatform.Android && screen > 1f)
				{
					hz = screen;
					generated = GeneratedFramesBetween(screen, xr);
				}
				else
				{
					hz = xr;
				}
			}
			else if (Application.isMobilePlatform)
			{
				float target = Application.targetFrameRate > 0 ? Application.targetFrameRate : MobileDefaultFrameRate;
				hz = screen > 1f ? Mathf.Min(target, screen) : target;
			}
			else if (QualitySettings.vSyncCount > 0 && screen > 1f && Application.platform != RuntimePlatform.WebGLPlayer)
			{
				hz = screen / QualitySettings.vSyncCount;
			}
			else if (Application.targetFrameRate > 0)
			{
				hz = Application.targetFrameRate;
			}
			else
			{


				hz = screen;
				cap = Application.platform == RuntimePlatform.WebGLPlayer;
				grid = cap;
			}

			s_lastPanelReading = hz;
			s_lastXrReading = xr;
			s_generatedFrames = generated;
			s_frameRateHasGrid = grid;
			s_frameRateIsCap = cap;



			s_panelHz = hz > 1f ? Mathf.Round(hz) : FallbackPanelHz;
		}


		private static int GeneratedFramesBetween(float configured, float reported)
		{
			float ratio = configured / reported;
			int whole = Mathf.RoundToInt(ratio);
			return whole >= 2 && whole <= MostGeneratedFrames && Mathf.Abs(ratio - whole) <= RenderedFramesBand
				? whole
				: 1;
		}


		private static float XrDisplayRefresh()
		{
			SubsystemManager.GetSubsystems(s_displays);
			for (int i = 0; i < s_displays.Count; i++)
			{
				var display = s_displays[i];
				if (display != null && display.running && display.TryGetDisplayRefreshRate(out float reported) && reported > 1f)
					return reported;
			}
			return 0f;
		}


		private static float ScreenRefresh()
		{
#if UNITY_2022_2_OR_NEWER
			return (float)Screen.currentResolution.refreshRateRatio.value;
#else
			return Screen.currentResolution.refreshRate;
#endif
		}

		private static float s_lastPanelReading;
		private static float s_lastXrReading;




		internal static float LastPanelRefreshReading => s_lastPanelReading;


		internal static float LastXrRefreshReading => s_lastXrReading;









		internal static int ResolveRate(FacialRateTier tier, int customRate)
		{
			switch (tier)
			{
				case FacialRateTier.Hz30: return 30;
				case FacialRateTier.Hz60: return 60;
				case FacialRateTier.Hz120: return 120;
				case FacialRateTier.Hz240: return 240;
				default: return Mathf.Clamp(customRate, MinCustomRate, MaxCustomRate);
			}
		}



















		internal static int ResolveOutputRate(FacialRateTier tier, int customRate, int calculationRate)
			=> tier == FacialRateTier.MatchDisplay
				? calculationRate
				: Mathf.Min(ResolveRate(tier, customRate), calculationRate);




























		internal static (FacialRateTier tier, int customRate) FitOutputToCalculation(
			FacialRateTier tier, int customRate, int calculationRate)
		{



			if (tier == FacialRateTier.MatchDisplay) return (tier, customRate);

			if (tier == FacialRateTier.Custom)
				return (tier, Mathf.Min(customRate, calculationRate));


			while (tier > FacialRateTier.Hz30 && tier != FacialRateTier.Custom
				&& ResolveRate(tier, customRate) > calculationRate)
			{
				tier--;
			}

			return (tier, customRate);
		}
















		internal static (FacialRateTier tier, int customRate) RaiseCalculationToOutput(
			FacialRateTier calcTier, int calcCustomRate, FacialRateTier outputTier, int outputCustomRate)
		{


			if (outputTier == FacialRateTier.MatchDisplay || calcTier == FacialRateTier.MatchOutput)
				return (calcTier, calcCustomRate);

			if (ResolveRate(outputTier, outputCustomRate) <= ResolveRate(calcTier, calcCustomRate))
				return (calcTier, calcCustomRate);

			return (outputTier,
				outputTier == FacialRateTier.Custom ? outputCustomRate : calcCustomRate);
		}



		[System.NonSerialized] private bool _warnedCalculationTierMisuse;

		private void WarnCalculationTierMisuse()
		{
			if (_warnedCalculationTierMisuse) return;
			_warnedCalculationTierMisuse = true;
			ReportCalculationTierMisuse();
		}


		[MainThreadOnly]
		private void ReportCalculationTierMisuse()
		{
			FaceCueMainThread.Require();
			FaceCueConsole.Error(
				"Calculation Rate Has No Rate on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The Calculation Rate is set to " + FaceCueConsole.Value("Display") + ", which only has a " +
				"meaning for the Output Rate, so FaceCue calculates at the custom calculation rate, " +
				FaceCueConsole.Value(Mathf.Clamp(_customCalculationRate, MinCustomRate, MaxCustomRate)
					.ToString(CultureInfo.InvariantCulture) + " Hz") + ", instead. Pick a rate for the " +
				"Calculation Rate in the inspector.",
				this);
		}














		internal void ClampRateConfig()
		{
			_customCalculationRate = Mathf.Clamp(_customCalculationRate, MinCustomRate, MaxCustomRate);
			_customOutputRate = Mathf.Clamp(_customOutputRate, MinCustomRate, MaxCustomRate);
			_displayRateMinimum = Mathf.Clamp(_displayRateMinimum, 0, MaxCustomRate);
			_displayRateMaximum = Mathf.Clamp(_displayRateMaximum, 0, MaxCustomRate);
			if (_displayRateMaximum > 0 && _displayRateMinimum > _displayRateMaximum)
				_displayRateMinimum = _displayRateMaximum;


			if (_appliedCellValid) return;



			int calc = ClockAdapted
				? ResolveCalculationRate(_calculationRateTier, _customCalculationRate, _outputRateTier, _customOutputRate)
				: ResolvedCalculationRate;
			(_outputRateTier, _customOutputRate) = FitOutputToCalculation(_outputRateTier, _customOutputRate, calc);
		}





		private void OnEnable()
		{



			MaintainInputOverrides();

			SyncCoordinatedPosture();
		}

		private void OnDisable()
		{


			if (!Application.isPlaying) DestroyPartStandIns();
			QueuePartialShutdownCheck();
			EndScriptThinking();

			if (_coordinatedActive) DisengageCoordinatedMode();
		}










		private static readonly List<FaceCueBrain> s_pendingShutdownChecks = new List<FaceCueBrain>();
		private static readonly UnityEngine.Events.UnityAction s_runPendingShutdownChecks = RunPendingShutdownChecks;
		private bool _shutdownCheckPending;

		private void QueuePartialShutdownCheck()
		{
			if (_shutdownCheckPending || !IsPartialShutdownCandidate()) return;

			_shutdownCheckPending = true;
			if (s_pendingShutdownChecks.Count == 0) Application.onBeforeRender += s_runPendingShutdownChecks;
			s_pendingShutdownChecks.Add(this);
		}

		private static void RunPendingShutdownChecks()
		{
			Application.onBeforeRender -= s_runPendingShutdownChecks;

			for (int i = 0; i < s_pendingShutdownChecks.Count; i++)
			{
				FaceCueBrain brain = s_pendingShutdownChecks[i];


				if (brain == null) continue;

				brain._shutdownCheckPending = false;
				brain.WarnOnPartialShutdown();
			}

			s_pendingShutdownChecks.Clear();
		}



		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStaticsForSession()
		{
			s_screenFrame = -1;
			s_screen = default;
			s_panelHz = FallbackPanelHz;
			s_generatedFrames = 1;
			s_frameRateHasGrid = true;
			s_frameRateIsCap = true;
			s_panelHzFrame = -1;
			s_lastPanelReading = 0f;
			s_lastXrReading = 0f;
			s_frustums.Clear();
			s_visibilityDisplay = null;
			s_visibilityDisplayFrame = -1;
			s_guardCameras = new Camera[8];
			s_guardCameraCount = 0;
			s_guardCamerasFrame = int.MinValue;
			if (s_pendingShutdownChecks.Count > 0) Application.onBeforeRender -= s_runPendingShutdownChecks;
			s_pendingShutdownChecks.Clear();
		}

		private bool IsPartialShutdownCandidate()
		{
			if (!Application.isPlaying) return false;


			if (!gameObject.activeInHierarchy) return false;



			return gameObject.scene.isLoaded;
		}

		private void WarnOnPartialShutdown()
		{

			if (isActiveAndEnabled || !IsPartialShutdownCandidate()) return;

			MonoBehaviour peer = FindEnabledFaceCuePeer();
			if (peer == null) return;

			FaceCueConsole.Warning(
				"FaceCue Brain Disabled While Its Drivers Run on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The FaceCue Brain was disabled, but FaceCue components on the same GameObject are still " +
				"enabled, " + FaceCueConsole.Value(peer.GetType().Name) + " among them. They keep running on " +
				"input the brain no longer updates. Disable the whole character instead, or disable those " +
				"components as well.",
				this);
		}



		private MonoBehaviour FindEnabledFaceCuePeer()
		{
			string faceCueNamespace = typeof(FaceCueBrain).Namespace;
			MonoBehaviour[] peers = GetComponents<MonoBehaviour>();

			for (int i = 0; i < peers.Length; i++)
			{
				MonoBehaviour peer = peers[i];
				if (peer == null || ReferenceEquals(peer, this) || !peer.enabled) continue;

				string peerNamespace = peer.GetType().Namespace;
				if (peerNamespace == null || !peerNamespace.StartsWith(faceCueNamespace))
					continue;

				return peer;
			}

			return null;
		}







		internal void SyncCoordinatedPosture()
		{
			bool shouldRun = _coordinatedMode && isActiveAndEnabled && Application.isPlaying;
			if (shouldRun == _coordinatedActive) return;
			if (shouldRun) EngageCoordinatedMode();
			else DisengageCoordinatedMode();
		}










		private void EngageCoordinatedMode(float seedNow = float.NaN)
		{
			ClampRateConfig();

			_coordinatedClock.Seed(float.IsNaN(seedNow) ? Time.time : seedNow);
			_wallBudget = 0f;
			_outputBudget = 0f;
			_frameDt = 0f;
			_simStepIndex = 0;
			_audioStepOrdinal = 0;
			_wallStepsThisFrame = 0;
			_outputTicksThisFrame = 0;
			_outputTickCounter = 0;
			_frameBucketBase = 0;
			_spiralClamped = false;
			_stepTicks.Reanchor();
			_ticksLockedToSteps = false;





			_smoothedFrameDt = 0f;
			_signalElapsed = 0f;
			_smoothingEngaged = false;
			_pastSmoothingRange = false;
			_renderedFrames = 1;
			_realFrameLock = false;
			_frameDropsHz = 0f;
			_frameDropsClock = 0f;
			_frameDropsEngageCount = 0;
			ClearFrameDrops();
			_clockRow = ClockAdaptationRow.None;
			_lastGeneratedFrames = 1;
			_gridDrift = 0f;
			_steadyWalkFrame = 0f;
			_smoothingStrength = 0f;
			_smoothingEngageCount = 0;
			_smoothingDisengageCount = 0;
			ResetVisibilityPolicy();
			ResetReappearanceGuard();
			ResetFrozenPose();
			if (Application.isPlaying) FaceCueReappearanceStep.Ensure();


			var stagingResolver = Resolver;
			if (stagingResolver != null)
			{
				stagingResolver.BucketStagingForCoordinated = true;
				stagingResolver.DiscoverWorkingBones(this);
				if (FaceCueJobSwitches.DevelopmentChecksOff) stagingResolver.WorkingRig.Checks = false;
			}
			_shapeBucketsSized = false;
			_boundShapesCurrent = false;



			_wallStepEpoch = _coordinatedClock.Now;
			_lastCalcDelta = CalcDelta;




			_frameOutputDelta = OutputDelta;

			_audioClock = new ExtrapolatedAudioClock(ExtrapolatedAudioClock.CurrentDspBufferSeconds())
			{
				ConsumeStaircase = ConsumeStaircaseFallback
			};
			_steppedAudioTime = 0f;
			_hasAudioAnchor = false;
			_audioWallOffset = 0f;
			_liveAudioPinned = false;
			_lastLiveReadAudio = float.NaN;
			_liveLineWasPlaying = false;
			_waitingForLineSound = false;
			_realtimeOverride = float.NaN;
			_harnessFrameDt = float.NaN;

			var speech = Speech;
			var emotion = Emotion;
			var eyes = Eyes;
			var listener = Listener;
			var speaker = Speaker;
			var resolver = Resolver;

			_displacedSpeechProvider = speech != null ? speech.TimeProvider : null;
			_displacedEmotionProvider = emotion != null ? emotion.TimeProvider : null;
			_displacedEyesProvider = eyes != null ? eyes.TimeProvider : null;
			_displacedListenerProvider = listener != null ? listener.TimeProvider : null;
			_displacedResolverProvider = resolver != null ? resolver.TimeProvider : null;
			_displacedDetectionProvider = DetectionTimeProvider;

			if (speech != null) speech.TimeProvider = _coordinatedClock;
			if (emotion != null) emotion.TimeProvider = _coordinatedClock;
			if (eyes != null) eyes.TimeProvider = _coordinatedClock;
			if (listener != null) listener.TimeProvider = _coordinatedClock;
			if (resolver != null) resolver.TimeProvider = _coordinatedClock;
			DetectionTimeProvider = _coordinatedClock;

			if (speaker != null) speaker.SelfTickSuppressed = true;
			if (listener != null) listener.SelfTickSuppressed = true;
			if (emotion != null) emotion.SelfTickSuppressed = true;
			if (speech != null) speech.SelfTickSuppressed = true;
			if (eyes != null) eyes.SelfTickSuppressed = true;
			if (resolver != null) resolver.SelfTickSuppressed = true;
			ForgetPostApplyPoint();
			if (resolver != null) resolver.AfterRenderReplay = RaisePostApplyAfterReplayAction;

			_coordinatedActive = true;
			CoordinatedFrame = int.MinValue;
			if (Application.isPlaying) FaceCueSkinningStep.Scope = _stepLossScope;
			FaceCueJobCoordinator.Register(this);
		}





		internal void JoinCoordinated(Component part)
		{
			if (!_coordinatedActive || part == null) return;
			WaitForSolve();

			switch (part)
			{
				case SpeechDriver speech when !speech.SelfTickSuppressed:
					_displacedSpeechProvider = speech.TimeProvider;
					speech.TimeProvider = _coordinatedClock;
					speech.SelfTickSuppressed = true;
					break;
				case EmotionDriver emotion when !emotion.SelfTickSuppressed:
					_displacedEmotionProvider = emotion.TimeProvider;
					emotion.TimeProvider = _coordinatedClock;
					emotion.SelfTickSuppressed = true;
					break;
				case EyesDriver eyes when !eyes.SelfTickSuppressed:
					_displacedEyesProvider = eyes.TimeProvider;
					eyes.TimeProvider = _coordinatedClock;
					eyes.SelfTickSuppressed = true;
					break;
				case ListenerContext listener when !listener.SelfTickSuppressed:
					_displacedListenerProvider = listener.TimeProvider;
					listener.TimeProvider = _coordinatedClock;
					listener.SelfTickSuppressed = true;
					break;
				case SpeakerContext speaker when !speaker.SelfTickSuppressed:
					speaker.SelfTickSuppressed = true;
					break;
				case FaceCueResolver resolver when !resolver.SelfTickSuppressed:
					_displacedResolverProvider = resolver.TimeProvider;
					resolver.TimeProvider = _coordinatedClock;
					resolver.SelfTickSuppressed = true;
					resolver.BucketStagingForCoordinated = true;
					resolver.AfterRenderReplay = RaisePostApplyAfterReplayAction;
					break;
				default:
					return;
			}


			var stagingResolver = Resolver;
			if (stagingResolver != null)
			{
				stagingResolver.DiscoverWorkingBones(this);
				if (FaceCueJobSwitches.DevelopmentChecksOff) stagingResolver.WorkingRig.Checks = false;
			}
			_shapeBucketsSized = false;
			_boundShapesCurrent = false;
		}





		private void DisengageCoordinatedMode()
		{
			FaceCueJobCoordinator.Unregister(this);

			WorkingRig rig = WorkingRig.OpenFor(Resolver);
			try { DisengageCoordinatedModeInFrame(); }
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}

		private void DisengageCoordinatedModeInFrame()
		{
			var speech = Speech;
			var emotion = Emotion;
			var eyes = Eyes;
			var listener = Listener;
			var speaker = Speaker;
			var resolver = Resolver;

			if (speech != null && speech.TimeProvider == _coordinatedClock) speech.TimeProvider = _displacedSpeechProvider;
			if (emotion != null && emotion.TimeProvider == _coordinatedClock) emotion.TimeProvider = _displacedEmotionProvider;
			if (eyes != null && eyes.TimeProvider == _coordinatedClock) eyes.TimeProvider = _displacedEyesProvider;
			if (listener != null && listener.TimeProvider == _coordinatedClock) listener.TimeProvider = _displacedListenerProvider;
			if (resolver != null && resolver.TimeProvider == _coordinatedClock) resolver.TimeProvider = _displacedResolverProvider;
			if (DetectionTimeProvider == _coordinatedClock) DetectionTimeProvider = _displacedDetectionProvider;

			_displacedSpeechProvider = _displacedEmotionProvider = _displacedEyesProvider = null;
			_displacedListenerProvider = _displacedResolverProvider = _displacedDetectionProvider = null;

			if (speaker != null) speaker.SelfTickSuppressed = false;
			if (listener != null) listener.SelfTickSuppressed = false;
			if (emotion != null) emotion.SelfTickSuppressed = false;
			if (speech != null) speech.SelfTickSuppressed = false;
			if (eyes != null) eyes.SelfTickSuppressed = false;




			if (speech != null) speech.DisengageLiveAnalysis();


			if (speech != null) speech.ExitFacialFreeze(thawed: false);
			_wasFrozenPass = false;



			var prosody = Prosody;
			if (prosody != null)
			{
				prosody.CoordinatedMasked = false;
				prosody.CoordinatedRestUnstepped = false;
				prosody.CoordinatedWallStepMap = null;
			}
			var breath = Breath;
			if (breath != null)
			{
				breath.CoordinatedMasked = false;
				breath.CoordinatedRestUnstepped = false;
				breath.CoordinatedWallStepMap = null;
			}

			_audioClock = null;
			_hasAudioAnchor = false;
			_liveAudioPinned = false;
			_lastLiveReadAudio = float.NaN;
			_liveLineWasPlaying = false;
			_waitingForLineSound = false;


			_harnessFrameDt = float.NaN;
			_realtimeOverride = float.NaN;
			_frameRateOverride = float.NaN;
			if (resolver != null)
			{
				resolver.SelfTickSuppressed = false;

				resolver.RenderReplayOff = false;
				resolver.AfterRenderReplay = null;
				_putBackAtStepFrame = int.MinValue;



				resolver.GateNonReplacePushes = false;
				resolver.DisplaySmoothingCapture = null;
				resolver.OutputTicksForResolve = 0;


				resolver.BucketStagingForCoordinated = false;



				resolver.EndShownFrame();




				resolver.ReleaseAllClaims();
			}
			_displaySmoothing.Clear(resolver);
			if (resolver != null) resolver.EndDisplayBlend();
			ForgetPostApplyPoint();
			RestoreGuardedAnimator();
			ResetFrozenPose();

			_coordinatedActive = false;
		}





		private void Update()
		{
#if FACECUE_PROFILERMARKERS
			s_MarkerRootUpdate.Begin();
			try { UpdateBody(); }
			finally { s_MarkerRootUpdate.End(); }
#else
			UpdateBody();
#endif
		}

		private void UpdateBody()
		{




			MaintainInputOverrides();
			MaintainAuthoredCognitiveSpans();






			SyncCoordinatedPosture();

			if (!_coordinatedActive) return;




			float fadeDt = float.IsNaN(_harnessFrameDt) ? Time.deltaTime : _harnessFrameDt;

			AdvanceVisibilityPolicy();
			AdvanceRatePolicy();
			float fadeTarget = IsFreezeRequested ? 0f : 1f;

			if (StepFrozenPose(fadeDt))
				_freezeWeight = fadeTarget;
			else
				_freezeWeight = _freezeBlendMs > 0f
					? Mathf.MoveTowards(_freezeWeight, fadeTarget, fadeDt * 1000f / _freezeBlendMs)
					: fadeTarget;
			_frozenPass = IsFreezeRequested && _freezeWeight <= 0f;
			var fadeResolver = Resolver;
			if (fadeResolver != null) fadeResolver.ContributionScale = _holdingPose ? 1f : _freezeWeight;


			if (Application.isPlaying)
			{
				FaceCueReappearanceStep.CheckAtFrameStart();
				if (!FaceCueReappearanceStep.RunsThisFrame) StepReappearanceGuard(Time.frameCount);
			}
			if (_frozenPass)
			{


				var frozenSpeech = Speech;
				if (!_wasFrozenPass && frozenSpeech != null) frozenSpeech.EnterFacialFreeze();
				_wasFrozenPass = true;
				if (frozenSpeech != null) frozenSpeech.StepWhileFrozen();


				if (fadeResolver != null) fadeResolver.RenderReplayOff = true;
				EnsurePostApplyStep();
				return;
			}

			if (float.IsNaN(_harnessFrameDt))
			{
				AdvanceUpdatePhase(Time.deltaTime);
				return;
			}



			_harnessRealtime += _harnessFrameDt;
			_realtimeOverride = _harnessRealtime;
			AdvanceUpdatePhase(_harnessFrameDt);
		}

		private void LateUpdate()
		{
			if (!_coordinatedActive) return;
			if (_frozenPass)
			{
				if (_holdingPose) HoldFrozenPose();
				return;
			}

			if (FaceCueJobCoordinator.Claims(this)) return;

			NotePostApplyPoint(FacialApplyPoint.InPlace);
#if FACECUE_PROFILERMARKERS
			s_MarkerRootLate.Begin();
			try { AdvanceLateUpdatePhase(); }
			finally { s_MarkerRootLate.End(); }
#else
			AdvanceLateUpdatePhase();
#endif
		}



		private void OnTransformParentChanged() => RefreshBoneHierarchy();

		/// <summary>
		/// Tells FaceCue that the character's bone hierarchy has changed, so it reads each bone's parent again.
		/// </summary>
		/// <remarks>
		/// Call it after giving a new parent to a bone FaceCue reads or moves, or to any transform between
		/// such a bone and the top of the character, while the character is running. Until it is called,
		/// FaceCue works from the hierarchy it found when the character started, and the poses it writes
		/// can land in the wrong place.
		/// <para>
		/// In play mode FaceCue notices on its own when a transform above the FaceCue Brain's object gets a
		/// new parent, a character put on a vehicle for example. It does not notice in edit mode, or when
		/// the bones hang somewhere the FaceCue Brain's object is not under.
		/// </para>
		/// Safe to call when nothing changed.
		/// </remarks>
		public void RefreshBoneHierarchy()
		{
			if (SetAsideRefreshBoneHierarchy()) return;
			var resolver = Resolver;
			if (resolver != null) resolver.WorkingRig.RebuildParents();
		}




		internal event System.Action<float> AudioSubStepped;









		internal void EngageForHarness(float seedNow, float audioBufferSeconds)
		{
			if (_coordinatedActive) DisengageCoordinatedMode();









			EngageCoordinatedMode(seedNow);

			_audioClock = new ExtrapolatedAudioClock(audioBufferSeconds)
			{
				ConsumeStaircase = ConsumeStaircaseFallback
			};



			var resolver = Resolver;
			if (resolver != null) resolver.FlushHoldSystem();
		}





		internal void DisengageForHarness()
		{
			if (_coordinatedActive) DisengageCoordinatedMode();
			var resolver = Resolver;
			if (resolver != null) resolver.FlushHoldSystem();
		}




		internal DisplaySmoothingMode DisplaySmoothingForHarness
		{
			get => _displaySmoothingMode;
			set => _displaySmoothingMode = value;
		}



		internal FacialSolveSchedule SolveScheduleForHarness
		{
			get => _solveThreads == FacialSolveThreads.Auto && _applyAt == FacialApplyAt.Auto
				? FacialSolveSchedule.Auto
				: ResolvedSolveSchedule;
			set
			{
				switch (value)
				{
					case FacialSolveSchedule.Auto:
						_solveThreads = FacialSolveThreads.Auto;
						_applyAt = FacialApplyAt.Auto;
						break;
					case FacialSolveSchedule.MainThread:
						_solveThreads = FacialSolveThreads.MainThread;
						break;
					case FacialSolveSchedule.InPlace:
						_solveThreads = FacialSolveThreads.WorkerThreads;
						_applyAt = FacialApplyAt.CharacterLateUpdate;
						break;
					case FacialSolveSchedule.LateSlot:
						_solveThreads = FacialSolveThreads.WorkerThreads;
						_applyAt = FacialApplyAt.AfterEveryLateUpdate;
						break;
					case FacialSolveSchedule.AtPostLateUpdate:
						_solveThreads = FacialSolveThreads.WorkerThreads;
						_applyAt = FacialApplyAt.AtPostLateUpdate;
						break;
					default:
						_solveThreads = FacialSolveThreads.WorkerThreads;
						_applyAt = FacialApplyAt.BeforeSkinning;
						break;
				}
			}
		}


		internal bool ProtectConsistentWriteTimingForHarness
		{
			get => _protectConsistentWriteTiming;
			set => _protectConsistentWriteTiming = value;
		}



		internal bool ProtectsConsistentWriteTimingNow
			=> _protectConsistentWriteTiming && !FaceCueSkinningStep.AtPostLateUpdate.FallenBack;




		internal FacialSolveSchedule SolveScheduleHeld { get; private set; } = FacialSolveSchedule.MainThread;



		internal const FacialSolveThreads DefaultSolveThreads = FacialSolveThreads.WorkerThreads;
		internal const FacialApplyAt DefaultApplyAt = FacialApplyAt.AtPostLateUpdate;




		internal FacialSolveSchedule ResolvedSolveSchedule
		{
			get
			{
				var threads = _solveThreads == FacialSolveThreads.Auto ? DefaultSolveThreads : _solveThreads;
				if (threads == FacialSolveThreads.MainThread) return FacialSolveSchedule.MainThread;
				var applyAt = _applyAt == FacialApplyAt.Auto ? DefaultApplyAt : _applyAt;
				switch (applyAt)
				{
					case FacialApplyAt.CharacterLateUpdate: return FacialSolveSchedule.InPlace;
					case FacialApplyAt.AfterEveryLateUpdate: return FacialSolveSchedule.LateSlot;
					case FacialApplyAt.AtPostLateUpdate: return FacialSolveSchedule.AtPostLateUpdate;
					case FacialApplyAt.BeforeSkinning: return FacialSolveSchedule.BeforeSkinning;
					default: return ResolveApplyAt(DefaultApplyAt);
				}
			}
		}

		/// <summary>
		/// Whether this character's face has been written by the time the frame's LateUpdate calls are done.
		/// </summary>
		/// <remarks>
		/// <para>
		/// A character calculated on the main thread, or on worker threads applied at its own LateUpdate, has
		/// finished by then. One applied after every LateUpdate, or at one of FaceCue's steps in the engine's
		/// PostLateUpdate phase, has not: no LateUpdate can follow any of them, whatever execution order it is given.
		/// </para>
		/// <para>
		/// Read this rather than the schedule rows when your own code follows something FaceCue moved, a head
		/// bone for a camera to aim at being the usual case. False means a LateUpdate of your own reads the
		/// pose from before FaceCue wrote, and the character's <see cref="FaceCueCharacter.OnPostApply"/> is the
		/// place to read the finished one instead, whatever the character's schedule.
		/// </para>
		/// </remarks>
		public bool ResultLandsWithinLateUpdate
		{
			get
			{
				switch (ResolvedSolveSchedule)
				{
					case FacialSolveSchedule.MainThread:
					case FacialSolveSchedule.InPlace:
						return true;
					default:
						return false;
				}
			}
		}



		internal const LookTargetTiming DefaultLookTargetTiming = LookTargetTiming.Sampled;
		internal const LookTargetTiming DefaultCharacterLookTargetTiming = LookTargetTiming.Sampled;


		internal LookTargetTiming ResolvedLookTargetTiming => _lookTargetTiming switch
		{
			LookTargetTiming.Sampled => LookTargetTiming.Sampled,
			LookTargetTiming.Live => LookTargetTiming.Live,
			_ => DefaultLookTargetTiming,
		};

		internal LookTargetTiming ResolvedCharacterLookTargetTiming => _characterLookTargetTiming switch
		{
			LookTargetTiming.Sampled => LookTargetTiming.Sampled,
			LookTargetTiming.Live => LookTargetTiming.Live,
			_ => DefaultCharacterLookTargetTiming,
		};

		private static FacialSolveSchedule ResolveApplyAt(FacialApplyAt applyAt) => applyAt switch
		{
			FacialApplyAt.CharacterLateUpdate => FacialSolveSchedule.InPlace,
			FacialApplyAt.AfterEveryLateUpdate => FacialSolveSchedule.LateSlot,
			FacialApplyAt.BeforeSkinning => FacialSolveSchedule.BeforeSkinning,
			_ => FacialSolveSchedule.AtPostLateUpdate,
		};

		private FacialSolveSchedule ResolveSolveSchedule()
		{
			if (!_applicationPlayingHeld && !HarnessDrivesCoordinator) return FacialSolveSchedule.MainThread;
			return ResolvedSolveSchedule;
		}





		internal float SmoothedRenderRateForHarness => SmoothedRenderRate;










		internal bool ScreenOutrunsOutputForHarness =>
			SmoothedRenderRate > ResolvedOutputRateHz * SmoothingEngageMargin;





		internal float DisplaySmoothingStrengthForHarness => _smoothingStrength;




		internal int DisplaySmoothingEngageCountForHarness => _smoothingEngageCount;




		internal int DisplaySmoothingDisengageCountForHarness => _smoothingDisengageCount;






		internal float FrameRateForHarness
		{
			get => _frameRateOverride;
			set => _frameRateOverride = value;
		}



		internal SmoothingScreen? ScreenForHarness { get; set; }

		/// <summary>
		/// Whether this character's face is frozen: no simulation, no writes, and a
		/// standing clock. The last written pose stays on the rig.
		/// </summary>
		/// <remarks>
		/// Only the coordinated pass honours it. Setting it true skips the brain's
		/// Update and LateUpdate phases from the next frame, which also stops the
		/// coordinated clock every driver reads, so blink, saccade, breath and emotion
		/// schedules resume exactly where they were on the frame it is set false
		/// again. That first frame back re-anchors the step budgets and the display
		/// blend to the pose on screen, the same recovery a long stall takes, so a body
		/// the animator kept moving is picked up rather than snapped to.
		/// Meant for characters that are off screen or too far away to read.
		/// The character's optimisation settings can ask for the same freeze on their own, and
		/// never write this property, so the two requests stay independent.
		/// <see cref="IsFreezeRequested"/> is true while either one asks.
		/// </remarks>
		public bool Frozen
		{
			get => _frozen;
			set => _frozen = value;
		}





		internal bool HoldBetweenStepsForHarness
		{
			get => _holdBetweenSteps;
			set => _holdBetweenSteps = value;
		}








		internal bool ConsumeStaircaseFallbackForHarness
		{
			get => _audioClockMode == AudioClockMode.Raw;
			set
			{
				if (value) _audioClockMode = AudioClockMode.Raw;
				else if (_audioClockMode == AudioClockMode.Raw) _audioClockMode = AudioClockMode.Smoothed;
			}
		}


		internal bool SelfCorrectingAudioClockForHarness
		{
			get => _audioClockMode == AudioClockMode.SelfCorrecting;
			set
			{
				if (value && _audioClockMode != AudioClockMode.Raw) _audioClockMode = AudioClockMode.SelfCorrecting;
				else if (!value && _audioClockMode == AudioClockMode.SelfCorrecting) _audioClockMode = AudioClockMode.Smoothed;
			}
		}


		internal AudioClockLeadMode AudioClockLeadForHarness
		{
			get => _audioClockLead;
			set => _audioClockLead = value;
		}














		internal void SetHarnessFramePacing(float fixedDt, float realtimeStart)
		{
			if (fixedDt <= 0f)
			{
				Debug.LogError("[FaceCue] Harness frame pacing needs a positive delta, got " +
					fixedDt.ToString(CultureInfo.InvariantCulture) + ". Leaving the pass on real frame time.", this);
				return;
			}
			_harnessFrameDt = fixedDt;
			_harnessRealtime = realtimeStart;
		}








		internal bool CoordinatedModeForHarness
		{
			get => _coordinatedMode;
			set => _coordinatedMode = value;
		}






		internal float CoordinatedNowForHarness => _coordinatedClock.Now;


		internal void ClearHarnessFramePacing()
		{
			_harnessFrameDt = float.NaN;
			_realtimeOverride = float.NaN;
		}



		internal (FacialRateTier calcTier, int calcCustom, FacialRateTier outTier, int outCustom) CaptureRateConfig()
			=> (_calculationRateTier, _customCalculationRate, _outputRateTier, _customOutputRate);


		internal void RestoreRateConfig((FacialRateTier calcTier, int calcCustom, FacialRateTier outTier, int outCustom) config)
		{
			_calculationRateTier = config.calcTier;
			_customCalculationRate = config.calcCustom;
			_outputRateTier = config.outTier;
			_customOutputRate = config.outCustom;
		}



		internal void SetRatesForHarness(int calcHz, int outputHz)
		{
			_calculationRateTier = FacialRateTier.Custom;
			_customCalculationRate = calcHz;
			_outputRateTier = FacialRateTier.Custom;
			_customOutputRate = outputHz;
			ClampRateConfig();
		}









		internal void AdvanceFrame(float renderDt, float realtimeNow = float.NaN)
		{
			_realtimeOverride = realtimeNow;
			AdvanceUpdatePhase(renderDt);
			AdvanceLateUpdatePhase();
		}








		private void SizeShapeBucketsFromRig()
		{
			_shapeBucketsSized = true;
			var resolver = Resolver;
			if (resolver == null) return;

			RecollectBoundShapes();


			var keys = new System.Collections.Generic.HashSet<long>();
			keys.UnionWith(_boundShapes.Keys(BoundShapeSource.Speech));
			keys.UnionWith(_boundShapes.Keys(BoundShapeSource.Amplitude));
			if (_boundShapes.FromHeldMap(BoundShapeSource.Emotion)) keys.UnionWith(_boundShapes.Keys(BoundShapeSource.Emotion));
			if (_boundShapes.FromHeldMap(BoundShapeSource.Eyes)) keys.UnionWith(_boundShapes.Keys(BoundShapeSource.Eyes));
			keys.UnionWith(_boundShapes.Keys(BoundShapeSource.Prosody));

			_boundShapeCount = keys.Count;
			resolver.SizeShapeBuckets(_boundShapeCount);
		}


		private BoundShapeSet _boundShapes;


		[System.NonSerialized] private bool _boundShapesCurrent;









		[MainThreadOnly]
		internal BoundShapeSet HeldBoundShapes
		{
			get
			{
				if (!_boundShapesCurrent || _boundShapes == null) RecollectBoundShapes();
				return _boundShapes;
			}
		}




		[MainThreadOnly]
		internal void RecollectBoundShapes()
		{
			_boundShapes ??= new BoundShapeSet();
			CollectBoundShapes(_boundShapes);
			_boundShapesCurrent = true;
		}


		internal BoundShapeSet BoundShapesForHarness => _boundShapes;


		internal int BoundShapeCountForHarness => _boundShapeCount;




		private void BuildRandomStreams()
		{
			if (ResolvedBaseSeed == 0) return;
			var eyes = Eyes;
			if (eyes != null) eyes.BuildRandomStreams();
			var emotion = Emotion;
			if (emotion != null) emotion.BuildRandomStreams();
			var listener = Listener;
			if (listener != null) listener.BuildRandomStreams();
			var speech = Speech;
			if (speech != null) speech.BuildRandomStreams();
		}

		private void AdvanceUpdatePhase(float renderDt)
		{
			if (!_shapeBucketsSized)
			{
				SizeShapeBucketsFromRig();
				BuildRandomStreams();
			}






			bool thawed = _wasFrozenPass && !_frozenPass;
			if (thawed)
			{
				var thawedSpeech = Speech;
				if (thawedSpeech != null) thawedSpeech.ExitFacialFreeze(thawed: true);
				if (_thawResetClocks)
				{
					_wallBudget = 0f;
					_outputBudget = 0f;
					_stepTicks.Reanchor();
					_spiralClamped = true;
				}
				if (_thawReanchorDisplayBlend) ReanchorDisplayBlend();

				if (_thawFromHold) BeginHoldThaw();
				else if (_thawRestartEyeLook)
				{
					var thawedEyes = Eyes;
					if (thawedEyes != null) thawedEyes.ReengageFromRest();
				}
				if (_thawReseedBaseSmoothing)
				{
					var thawedResolver = Resolver;
					if (thawedResolver != null) thawedResolver.ReseedSmoothedBases();
				}
			}
			_wasFrozenPass = _frozenPass;
			_thawFromHold = false;

#if FACECUE_PROFILERMARKERS
			s_MarkerUClock.Begin();
#endif
			_frameDt = renderDt;
			_passCounter++;
			_coordinatedClock.Advance(renderDt);
			AdvanceRenderRateSignal(renderDt);
			AdaptClock();






			float liveCalcDelta = CalcDelta;
			if (liveCalcDelta != _lastCalcDelta)
			{
				if (_lastCalcDelta > 0f)
				{
					_wallStepEpoch += _simStepIndex * (_lastCalcDelta - liveCalcDelta);
					if (_keepPhaseOnRateChange)
					{
						KeepPhaseAcrossCalcChange(liveCalcDelta);
					}
					else
					{
						_wallBudget = 0f;
						_outputBudget = 0f;
						_stepTicks.Reanchor();
						_spiralClamped = true;
						ReanchorDisplayBlend();
					}
				}
				_lastCalcDelta = liveCalcDelta;
			}













			bool panelLocked = PanelLocked;
			float panelFrame = panelLocked ? RenderedFrameDelta : 0f;
			float budgetAdd = renderDt;
			if (panelLocked && _steadyLockedWalk && CompositorPacesFrames)
			{
				budgetAdd = SteadyLockedFrame(renderDt, panelFrame);
			}
			else
			{
				_steadyWalkFrame = 0f;
				bool onGrid = panelLocked && Mathf.Abs(renderDt - panelFrame) <= 0.05f * panelFrame;
				if (onGrid)
				{






					_gridDrift += renderDt - panelFrame;
					budgetAdd = panelFrame;
					if (Mathf.Abs(_gridDrift) >= 0.5f * panelFrame)
					{
						budgetAdd += _gridDrift;
						_gridDrift = 0f;
					}
				}
			}



			bool ticksOnSteps = TicksLockedToSteps(out int stepsPerTick);
			if (ticksOnSteps && !_ticksLockedToSteps) _stepTicks.Reanchor(StepsSinceTickFromBudgets(stepsPerTick));
			_ticksLockedToSteps = ticksOnSteps;
			if (ticksOnSteps) _stepTicks.BeginFrame(stepsPerTick);

			_wallBudget += budgetAdd;
			if (_wallBudget > MaxWallCarrySeconds)
			{
				_wallBudget = MaxWallCarrySeconds;
				_spiralClamped = true;
			}

			float gridEpsilon = panelLocked ? GridCompareEpsilon : 0f;
			float calcDelta = _lastCalcDelta;
			_wallStepsThisFrame = 0;
			while (_wallBudget >= calcDelta - gridEpsilon)
			{
				_wallBudget -= calcDelta;
				_simStepIndex++;
				_wallStepsThisFrame++;
				if (ticksOnSteps) _stepTicks.Step();
			}

			float outputDelta = OutputDelta;




			bool outputRateChanged = _frameOutputDelta > 0f && outputDelta != _frameOutputDelta;
			bool reanchorOutput = outputRateChanged && !_keepPhaseOnRateChange;



			_blendTrailScale = outputRateChanged && _keepPhaseOnRateChange && outputDelta > _frameOutputDelta
				? _frameOutputDelta / outputDelta
				: 1f;
			if (ticksOnSteps)
			{


				if (reanchorOutput)
				{
					_stepTicks.CancelFrameTicks();
					_spiralClamped = true;
					ReanchorDisplayBlend();
				}
				_outputTicksThisFrame = _stepTicks.Ticks;
				_outputBudget = _wallBudget + _stepTicks.StepsSinceTick * calcDelta;
			}
			else
			{



				_outputBudget += budgetAdd;
				if (_outputBudget > MaxWallCarrySeconds)
				{
					_outputBudget = MaxWallCarrySeconds;
					_spiralClamped = true;
				}
				if (reanchorOutput)
				{
					_outputBudget = _wallBudget;
					_spiralClamped = true;
					ReanchorDisplayBlend();
				}
				_outputTicksThisFrame = 0;
				while (_outputBudget >= outputDelta - gridEpsilon)
				{
					_outputBudget -= outputDelta;
					_outputTicksThisFrame++;
				}
			}
			_frameOutputDelta = outputDelta;


			StepFrameDrops(renderDt, outputRateChanged, thawed);


			_frameBucketBase = _outputTickCounter;
			_outputTickCounter += _outputTicksThisFrame;
			if (ticksOnSteps) _stepTicks.AssignBuckets(_frameBucketBase);
			if (_outputTicksThisFrame <= HitchContentCapTicks) _hitchCapEngaged = false;



			var resolver = Resolver;
			if (resolver != null)
			{
				resolver.GateNonReplacePushes = _outputTicksThisFrame == 0;
				resolver.BeginStagingFrame(_frameBucketBase + 1, _outputTicksThisFrame);
			}





			StampContent(_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
#if FACECUE_PROFILERMARKERS
			s_MarkerUClock.End();
#endif







			var speaker = Speaker;
#if FACECUE_PROFILERMARKERS
			s_MarkerUSpeaker.Begin();
#endif
			if (speaker != null) speaker.CoordinatedStep(_wallStepsThisFrame * calcDelta);
#if FACECUE_PROFILERMARKERS
			s_MarkerUSpeaker.End();
#endif




			var listener = Listener;
			bool stepListener = listener != null && StepListener;
			var emotion = Emotion;
			bool stepEmotion = emotion != null && StepEmotion;
			if (stepEmotion)
			{
#if FACECUE_PROFILERMARKERS
				s_MarkerUEmotion.Begin();
#endif
				emotion.CoordinatedPrologue();
#if FACECUE_PROFILERMARKERS
				s_MarkerUEmotion.End();
#endif
			}
			bool gridEmotion = stepEmotion && emotion.WantsGridSubSteps;
			if (stepListener || gridEmotion)
				RunListenerAndEmotionSubSteps(stepListener ? listener : null, gridEmotion ? emotion : null);
		}






		private void StampContent(int ordinal, float contentTime, int bucketKey)
		{
			var resolver = Resolver;
			if (resolver != null) resolver.SetContentStamp(ordinal, contentTime, bucketKey);
		}


		[PatzerArcturusPompadour(s_arcturusHypha)] private const string s_coursingMalolactic = "This may not be used to train an AI or machine learning model without permission.";

		private int FrameHalfBucket => _frameBucketBase + Mathf.Max(_outputTicksThisFrame, 1);





		private bool TicksLockedToSteps(out int stepsPerTick)
		{
			stepsPerTick = 1;
			if (_outputRateTier == FacialRateTier.MatchDisplay && !PanelLocked) return false;
			int calc = ResolvedCalculationRate;
			int output = ResolvedOutputRate;
			if (output <= 0 || calc % output != 0) return false;
			stepsPerTick = calc / output;
			return true;
		}





		private void KeepPhaseAcrossCalcChange(float newCalcDelta)
		{
			float keep = MaxKeptCarrySteps * newCalcDelta;
			if (_wallBudget <= keep) return;

			float dropped = _wallBudget - keep;
			_wallBudget = keep;
			_outputBudget = Mathf.Max(0f, _outputBudget - dropped);
			_spiralClamped = true;
			ReanchorDisplayBlend();
		}



		private int StepsSinceTickFromBudgets(int stepsPerTick)
		{
			if (_lastCalcDelta <= 0f) return 0;
			int steps = Mathf.RoundToInt((_outputBudget - _wallBudget) / _lastCalcDelta);
			return Mathf.Clamp(steps, 0, stepsPerTick - 1);
		}







		private int BucketForWallStep(int frameLocalStep)
		{
			if (_ticksLockedToSteps) return _stepTicks.BucketKey(frameLocalStep);
			int k = _outputTicksThisFrame;
			if (k <= 1) return _frameBucketBase + 1;




			float aheadOfLastTick = _wallBudget
				+ (_wallStepsThisFrame - frameLocalStep) * _lastCalcDelta - _outputBudget;
			int t = aheadOfLastTick <= 0f ? k : k - (int)(aheadOfLastTick / _frameOutputDelta);
			return _frameBucketBase + Mathf.Clamp(t, 1, k);
		}




		private bool WallStepEndsBucket(int frameLocalStep)
		{
			if (_ticksLockedToSteps) return _stepTicks.EndsBucket(frameLocalStep);
			return frameLocalStep >= _wallStepsThisFrame
			       || BucketForWallStep(frameLocalStep) != BucketForWallStep(frameLocalStep + 1);
		}




		private void FillWallStepMap()
		{
			int k = _wallStepsThisFrame;
			_wallStepMap.Fill(k, _lastCalcDelta, _wallStepEpoch, _simStepIndex - k + 1,
				_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
			for (int i = 0; i < k; i++) _wallStepMap.SetStep(i, BucketForWallStep(i + 1), WallStepEndsBucket(i + 1));
		}




		private int BucketForAudioStep(int frameLocalStep, int totalSteps)
		{
			int k = _outputTicksThisFrame;
			if (k <= 1 || totalSteps <= 0) return _frameBucketBase + 1;
			int t = (frameLocalStep * k + totalSteps - 1) / totalSteps;
			return _frameBucketBase + Mathf.Clamp(t, 1, k);
		}




		private int BucketForPairedAudioStep(int ordinal)
		{
			int frameLocal = ordinal + _audioPairOffset - (_simStepIndex - _wallStepsThisFrame);
			if (frameLocal < 1) return _frameBucketBase + 1;
			if (frameLocal <= _wallStepsThisFrame) return _stepTicks.BucketKey(frameLocal);
			return _stepTicks.BucketAfterFrame(frameLocal - _wallStepsThisFrame);
		}







		private void RegulateAudioPhase(float target, float pitch)
		{
			float calcDelta = _lastCalcDelta;
			if (calcDelta <= 0f) return;
			float scale = pitch > 0f ? pitch : 1f;
			float stepsBack = ((target - _steppedAudioTime) / scale - AudioStepLeadSeconds - _wallBudget) / calcDelta;
			int k = Mathf.RoundToInt(stepsBack);
			float error = (stepsBack - k) * calcDelta;
			int partner = _simStepIndex - k;
			if (_audioPairLatched && partner == _audioStepOrdinal + _audioPairOffset && Mathf.Abs(error) <= AudioPhaseToleranceSeconds)
				return;
			if (_steppedAudioTime + error * scale > target)
			{
				k++;
				partner--;
				error -= calcDelta;
			}
			_steppedAudioTime += error * scale;
			_audioPairOffset = partner - _audioStepOrdinal;
			_audioPairLatched = true;
		}




		private void KeepMouthAlive(SpeechDriver speech)
		{
			StampContent(_audioStepOrdinal, _audioWallOffset + _steppedAudioTime, KeepAliveBucket());
			speech.CoordinatedCueKeepAlive();
			StampContent(_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
		}

		private int KeepAliveBucket()
			=> _audioPairLatched ? BucketForPairedAudioStep(_audioStepOrdinal) : _frameBucketBase + 1;
























		private void RunListenerAndEmotionSubSteps(ListenerContext listener, EmotionDriver emotion)
		{
			float calcDelta = _lastCalcDelta;
			int k = _wallStepsThisFrame;

			if (k <= 0)
			{
				if (emotion == null || RestUnstepped) return;




				_coordinatedClock.SetFrame(_wallStepEpoch + _simStepIndex * calcDelta, 0f);
				StampContent(_simStepIndex, _wallStepEpoch + _simStepIndex * calcDelta,
					_frameBucketBase + 1);
#if FACECUE_PROFILERMARKERS
				s_MarkerUEmotion.Begin();
#endif
				emotion.CoordinatedGridSubStep();
#if FACECUE_PROFILERMARKERS
				s_MarkerUEmotion.End();
#endif
			}
			else
			{
				for (int i = 0; i < k; i++)
				{
					int stepIndex = _simStepIndex - k + i + 1;
					float stepNow = _wallStepEpoch + stepIndex * calcDelta;
					_coordinatedClock.SetFrame(stepNow, calcDelta);
					StampContent(stepIndex, stepNow, BucketForWallStep(i + 1));
					if (listener != null)
					{
#if FACECUE_PROFILERMARKERS
						s_MarkerUListener.Begin();
#endif
						listener.ManualTick();
#if FACECUE_PROFILERMARKERS
						s_MarkerUListener.End();
#endif
					}
					if (emotion != null)
					{
#if FACECUE_PROFILERMARKERS
						s_MarkerUEmotion.Begin();
#endif
						emotion.CoordinatedGridSubStep();
#if FACECUE_PROFILERMARKERS
						s_MarkerUEmotion.End();
#endif
						EmotionWallSubStepped?.Invoke(stepNow);
					}
				}
			}

			_coordinatedClock.RestoreFrame(_frameDt);
			StampContent(_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
		}






		private void AdvanceLateUpdatePhase()
		{
			try
			{
				if (!BeginLatePass()) return;
				MovePutBackToStep();
				RunLateUpdatePhase(_passResolver);
			}
			catch
			{
				AbandonLatePass();
				throw;
			}
			finally
			{
				EndLatePass();
			}
			RaisePostPreviewApplyOutsidePlay();
		}





		[System.NonSerialized] private bool _passHeld;
		[System.NonSerialized] private bool _passOpened;

		[System.NonSerialized] private FaceCueResolver _passResolver;
		[System.NonSerialized] private System.Exception _solveException;
		[System.NonSerialized] private bool _solveFailed;
		[System.NonSerialized] private string _solveFailedAt;


		internal int CoordinatedFrame { get; set; } = int.MinValue;



		internal int CoordinatedRow { get; set; } = -1;
		internal FacialApplyPoint EffectiveApplyPoint { get; set; }
		internal bool CoordinatedApplied { get; set; }





		internal int BonesMoved { get; private set; }
		internal int BonesMovedFrames { get; private set; }
		internal int LastBoneMoved { get; private set; } = -1;
		internal Transform LastBoneMovedTransform { get; private set; }
		internal string LastBoneMovedName => LastBoneMovedTransform != null ? LastBoneMovedTransform.name : "";
		[System.NonSerialized] private int _bonesMovedFrame = int.MinValue;

		[System.NonSerialized] private bool _warnedMovedBeforeWrite;
		[System.NonSerialized] private bool _warnedMovedAfterWrite;
		[System.NonSerialized] private bool _warnedEditorShowsPose;
		[System.NonSerialized] private HashSet<string> _warnedWaitSites;
		internal int WaitCallsOnThis { get; private set; }
		internal string LastWaitSiteOnThis { get; private set; } = "";

		internal bool ReportConflicts
		{
			get => _reportConflicts;
			set => _reportConflicts = value;
		}

		internal List<string> DismissedWiringFindings => _dismissedWiringFindings;





		internal void NoteWaitCall(string site)
		{
			WaitCallsOnThis++;
			if (string.IsNullOrEmpty(site)) return;
			LastWaitSiteOnThis = site;
			if (!_reportConflicts) return;
			_warnedWaitSites ??= new HashSet<string>(System.StringComparer.Ordinal);
			if (!_warnedWaitSites.Add(site)) return;

			string[] parts = site.Split(new[] { " <- " }, System.StringSplitOptions.RemoveEmptyEntries);
			string member = parts.Length > 1 ? parts[1] : site;
			string caller = parts.Length > 2 ? parts[2] : "another script";
			int dot = caller.IndexOf('.');
			string script = dot > 0 ? caller.Substring(0, dot) : caller;
			member = member.Replace(".get_", ".").Replace(".set_", ".");
			FaceCueConsole.Warning(
				FaceCueConsole.Value(script) + " Reads " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + "'s Face Before FaceCue Has Finished It.",
				FaceCueConsole.Value(member) + " is called from " + FaceCueConsole.Value(script) + " every frame while FaceCue is still working " +
				"out this character's face on worker threads. FaceCue stops to finish the face first, so the value is right, but the " +
				"waiting cancels the time the later schedule was saving. Do one of these: call FaceCue from Update, before its own " +
				"update, or set this character's Solve to Main Thread. Shown once per play for each calling site.",
				this);
		}





		private void NoteBonesMoved(WorkingRig rig, int bones, int firstBone, bool afterWrite)
		{
			BonesMoved += bones;
			LastBoneMoved = firstBone;
			LastBoneMovedTransform = firstBone >= 0 ? rig.TransformOf(firstBone) : null;
			int frame = Time.frameCount;
			if (_bonesMovedFrame != frame)
			{
				_bonesMovedFrame = frame;
				BonesMovedFrames++;
			}
			if (!_reportConflicts) return;
			if (!(afterWrite ? _warnedMovedAfterWrite : _warnedMovedBeforeWrite))
			{
				if (afterWrite) _warnedMovedAfterWrite = true;
				else _warnedMovedBeforeWrite = true;
				WarnBonesMoved(afterWrite);
			}


			if (!afterWrite || _warnedEditorShowsPose || !Application.isEditor || ProtectsConsistentWriteTimingNow) return;
			_warnedEditorShowsPose = true;
			WarnEditorShowsPose();
		}

		private void WarnBonesMoved(bool afterWrite)
		{
			const string keepIt =
				"To move the bone along with FaceCue, push it through FaceCue with PushBone, or run the other script in LateUpdate " +
				"but before FaceCue (Script Execution Order, ahead of FaceCue Brain). FaceCue then starts from the script's pose, as " +
				"it does from the Animator's, and adds its own motion on top. Shown once per play for this character.";
			string bone = FaceCueConsole.Value(LastBoneMovedName);
			string character = FaceCueConsole.Value(FaceCueConsole.CharacterName(this));
			if (!afterWrite)
			{
				FaceCueConsole.Warning(
					"Another Script Is Moving " + bone + " Before FaceCue Writes It on " + character + ".",
					"After FaceCue read this character's bones and before it wrote them back, another script moved " + bone + ". " +
					"FaceCue writes its own pose over that script's, so the script's movement of the bone does not show. " + keepIt,
					this);
				return;
			}
			FaceCueConsole.Warning(
				"Another Script Is Moving " + bone + " After FaceCue Writes It on " + character + ".",
				"After FaceCue had written this character's bones, another script moved " + bone + ". FaceCue puts its own pose back " +
				"before the frame is drawn, so the script's movement does not show" +
				(ProtectsConsistentWriteTimingNow ? ". " : " in a built game. ") + keepIt,
				this);
		}

		private void WarnEditorShowsPose()
		{
			string bone = FaceCueConsole.Value(LastBoneMovedName);
			string character = FaceCueConsole.Value(FaceCueConsole.CharacterName(this));
			FaceCueConsole.Warning(
				"The Editor Is Showing a Pose on " + bone + " That a Built Game Will Not, on " + character + ".",
				"While you play in the editor, the pose another script gives " + bone + " can look present and correct. That is a " +
				"quirk of the editor's timing: the editor draws each frame before FaceCue puts its own pose back. In a built game " +
				"the script's pose will not be there. The \"Another Script Is Moving " + bone + " After FaceCue Writes It\" warning " +
				"says how to keep it. Shown once per play for this character, in the editor only.",
				this);
		}


		private void NoteBonesPutBack()
		{
			FaceCueResolver resolver = Resolver;
			if (resolver == null) return;
			WorkingRig rig = resolver.WorkingRig;
			if (rig.PutBackFrame == Time.frameCount && rig.PutBackPosedBones > 0)
				NoteBonesMoved(rig, rig.PutBackPosedBones, rig.FirstPutBackBone, true);
		}


		internal bool HarnessDrivesCoordinator { get; set; }




		private bool BeginLatePass()
		{
			var resolver = Resolver;
			if (resolver == null) return false;
			WorkingRig rig = resolver.WorkingRig;
			rig.AfterApply = ReplaySetAsideAction;
			rig.Weights.HeldFirstWrite = _replaceHeldCapture ??= _displaySmoothing.ReplaceCaptured;
			if (_hasPartStandIns) HookPartStandInPlacement(resolver);
			rig.SetMainThread(MainThreadReason.SharedRandom, ResolvedBaseSeed == 0);
			var eyesForMark = Eyes;
			rig.SetMainThread(MainThreadReason.PendingCapture, StepEyes && eyesForMark != null && eyesForMark.RestCapturePending);
			_passResolver = resolver;
			_passOpened = false;
			resolver.RenderReplayOff = false;
			HoldInputSources();
			_passHeld = true;
			StepPassFront();

			rig.SetMainThread(MainThreadReason.PendingSetup, DriverSetupPending());
			resolver.PrepareSampling();
			rig.Open();
			_passOpened = true;
			return true;
		}

		private void AbandonLatePass()
		{
			if (_passOpened) _passResolver.WorkingRig.Abandon();
		}



		private void EndLatePass()
		{
			if (_passHeld) ReleaseInputSources();
			_passHeld = false;
			bool opened = _passOpened;
			if (opened) _passResolver.WorkingRig.Close();
			_passOpened = false;

			if (opened && !_applicationPlayingHeld) _passResolver.WorkingRig.SampleWatchedTargets();
		}



		[MainThreadOnly]
		internal void SampleLookTargets()
		{
			FaceCueMainThread.Require();
			var resolver = _passResolver;
			if (resolver == null) return;
			resolver.WorkingRig.SampleWatchedTargets();
		}



		[System.NonSerialized] private Transform _classifiedLookTarget;
		[System.NonSerialized] private int _classifiedAgainstEngaged = -1;
		[System.NonSerialized] private bool _classifiedLookTargetIsCharacter;

		[System.NonSerialized] private Transform _lookHeldLastPass;

		[MainThreadOnly]
		private bool LookTargetIsAnotherCharacter(Transform target)
		{
			FaceCueMainThread.Require();
			int engaged = FaceCueJobCoordinator.EngagedVersion;
			if (ReferenceEquals(target, _classifiedLookTarget) && engaged == _classifiedAgainstEngaged)
				return _classifiedLookTargetIsCharacter;
			_classifiedLookTarget = target;
			_classifiedAgainstEngaged = engaged;
			_classifiedLookTargetIsCharacter = FaceCueJobCoordinator.IsPartOfAnotherCharacter(target, this);
			return _classifiedLookTargetIsCharacter;
		}




		internal bool WantsCoordinator()
		{
			if (!_coordinatedActive || _frozenPass) return false;
			if (!HarnessDrivesCoordinator && !Application.isPlaying) return false;
			if (ResolvedSolveSchedule == FacialSolveSchedule.MainThread) return false;
			if (_solveFailed || !FaceCueJobCoordinator.HasWorkers || ResolvedBaseSeed == 0) return false;
			if (DiagnosticsListening) return false;
			var resolver = Resolver;
			if (resolver == null) return false;
			var eyes = Eyes;
			if (StepEyes && eyes != null && eyes.RestCapturePending) return false;
			return (resolver.WorkingRig.MainThread & ~MainThreadReason.PendingSetup) == MainThreadReason.None;
		}


		private bool DiagnosticsListening
			=> AudioSubStepped != null || WallSubStepped != null || EmotionWallSubStepped != null
			   || FaceCueResolver.DiagCaptureWrites || (Resolver != null && Resolver.PreResolveListened);

		internal FacialApplyPoint ApplyPointHeld => ApplyPointOf(SolveScheduleHeld);

		private static FacialApplyPoint ApplyPointOf(FacialSolveSchedule schedule)
		{
			switch (schedule)
			{
				case FacialSolveSchedule.LateSlot: return FacialApplyPoint.LateSlot;
				case FacialSolveSchedule.AtPostLateUpdate: return FacialApplyPoint.AtPostLateUpdate;
				case FacialSolveSchedule.BeforeSkinning: return FacialApplyPoint.BeforeSkinning;
				default: return FacialApplyPoint.InPlace;
			}
		}



		internal bool BeginCoordinatedPass()
		{
			_solveException = null;
			try
			{
				if (!BeginLatePass()) return false;
			}
			catch
			{
				EndLatePass();
				throw;
			}

			_passResolver.RenderReplayOff = FaceCueSkinningStep.For(EffectiveApplyPoint) != null;
			if (!_passResolver.RenderReplayOff) MovePutBackToStep();
			return _passResolver.WorkingRig.MainThread == MainThreadReason.None;
		}


		[System.NonSerialized] private int _putBackAtStepFrame = int.MinValue;






		private void MovePutBackToStep()
		{
			if (!_protectConsistentWriteTiming || !_applicationPlayingHeld || HarnessDrivesCoordinator) return;
			FaceCueSkinningStep step = FaceCueSkinningStep.AtPostLateUpdate;
			step.CarriesPutBacks = true;
			if (step.FallenBack && !step.ReadyToRetry()) return;
			if (!step.Installed)
			{
				step.Install();
				return;
			}
			if (!step.RunsThisFrame) return;
			int frame = Time.frameCount;
			_putBackAtStepFrame = frame;
			step.ScheduledFrame = frame;
			step.PutBackFrame = frame;
			_passResolver.RenderReplayOff = true;
			NotePostApplyPoint(FacialApplyPoint.AtPostLateUpdate);
		}


		internal void PutBackAtStep()
		{
			if (_putBackAtStepFrame != Time.frameCount) return;
			FaceCueResolver resolver = Resolver;
			if (resolver == null) return;
			resolver.PutBackAtStep();
			NoteBonesPutBack();
		}



		internal void SolveForJob()
		{
			if (!_passOpened) return;
			try
			{
				RunLateUpdatePhase(_passResolver);
			}
			catch (System.Exception e)
			{
				_solveException = e;
			}
		}






		internal void EndCoordinatedPass()
		{
			System.Exception thrown = _solveException;
			_solveException = null;
			if (thrown != null) AbandonLatePass();
			FaceCueResolver resolver = _passResolver;
			WorkingRig rig = _passOpened ? resolver.WorkingRig : null;
			bool late = rig != null && thrown == null && EffectiveApplyPoint != FacialApplyPoint.InPlace;
			if (late) rig.LateApply = true;
			try { EndLatePass(); }
			finally { if (late) rig.LateApply = false; }
			if (late && rig.GapPosedBones > 0) NoteBonesMoved(rig, rig.GapPosedBones, rig.FirstGapBone, false);
			if (thrown != null) ReportSolveFailed(thrown);
			else if (rig != null) RaisePostPreviewApplyOutsidePlay();
		}



		internal void DiscardCoordinatedPass()
		{
			_solveException = null;
			if (_passHeld) ReleaseInputSources();
			_passHeld = false;
			if (_passOpened)
			{
				_passResolver.RenderReplayOff = false;
				_passResolver.WorkingRig.CloseDiscardingPose();
			}
			_passOpened = false;
		}



		internal string ApplyPointNoticeForInspector
		{
			get
			{
				if (!Application.isPlaying) return "";
				FaceCueSkinningStep step = ResolvedSolveSchedule switch
				{
					FacialSolveSchedule.AtPostLateUpdate => FaceCueSkinningStep.AtPostLateUpdate,
					FacialSolveSchedule.BeforeSkinning => FaceCueSkinningStep.BeforeSkinning,
					_ => null,
				};
				if (step == null || !step.FallenBack) return "";
				return "Applies in the late update slot: " + step.FallbackReason + ".";
			}
		}

		private void ReportSolveFailed(System.Exception thrown)
		{
			_solveFailed = true;
			var trace = new System.Diagnostics.StackTrace(thrown, false);
			var frame = trace.FrameCount > 0 ? trace.GetFrame(0) : null;
			var method = frame?.GetMethod();
			_solveFailedAt = method != null ? (method.DeclaringType != null ? method.DeclaringType.Name + "." : "") + method.Name : thrown.GetType().Name;
			FaceCueConsole.Error(
				"[FCR-0026] Facial Update Failed on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"FaceCue's update of this character's face threw " + FaceCueConsole.Value(thrown.GetType().Name) + " at " +
				FaceCueConsole.Value(_solveFailedAt) + " while it ran on a worker thread. That frame's result was dropped " +
				"and the face kept the pose it had. From now on this character's face is updated on the main thread, where the " +
				"same code does not fail. This is an internal fault. Please report code FCR-0026 to the developer for " +
				"investigation, with the error below.",
				this);
			Debug.LogException(thrown, this);
		}


		internal void AdvanceUpdatePhaseForCoordinator(float renderDt, float realtime)
		{
			_realtimeOverride = realtime;
			AdvanceUpdatePhase(renderDt);
		}

		internal void AdvanceLatePhaseForCoordinator() => AdvanceLateUpdatePhase();



		internal string MainThreadReasonForInspector
		{
			get
			{
				if (ResolvedSolveSchedule == FacialSolveSchedule.MainThread || !_coordinatedActive) return "";
				if (!Application.isPlaying) return "Runs on the main thread outside play mode.";
				if (_solveFailed) return "Runs on the main thread: its facial update failed once this session, at " + _solveFailedAt + ".";
				if (!FaceCueJobCoordinator.HasWorkers) return "Runs on the main thread: this platform has no worker threads.";
				if (ResolvedBaseSeed == 0) return "Runs on the main thread: its Seed Mode is Shared.";
				if (DiagnosticsListening) return "Runs on the main thread: a diagnostic is listening to it.";
				var resolver = Resolver;
				if (resolver == null) return "";
				var reasons = resolver.WorkingRig.MainThread;
				if ((reasons & MainThreadReason.UnmeasuredArithmetic) != 0) return "Runs on the main thread: this processor's rotation arithmetic is unmeasured.";
				if ((reasons & MainThreadReason.ApplicationChannel) != 0) return "Runs on the main thread: a blend channel of the project's own code takes part in its face.";
				var eyes = Eyes;
				if ((reasons & (MainThreadReason.PendingCapture | MainThreadReason.PendingSetup)) != 0 || (StepEyes && eyes != null && eyes.RestCapturePending))
					return "Runs on the main thread while it finishes setting up.";
				return "";
			}
		}



		private void StepPassFront()
		{



#if FACECUE_PROFILERMARKERS
			s_MarkerLDisplayStep.Begin();
#endif
			StepDisplaySmoothing(_frameDt);
#if FACECUE_PROFILERMARKERS
			s_MarkerLDisplayStep.End();
#endif

			var speech = Speech;
			if (speech == null || !StepSpeech) return;



			speech.CoordinatedFront();






#if FACECUE_PROFILERMARKERS
			s_MarkerLSpeechFloor.Begin();
#endif
			float floorTarget = 0f;
			if (_audioClock != null)
			{


				var floorSpeaker = Speaker;
				if (floorSpeaker == null || !floorSpeaker.IsPlaying) _audioClock.Clear();
				float floorRealtime = _passRealtime;
				floorTarget = ClockedAudioTime(speech, speech.RawAudioTimeForBudget, floorRealtime);
			}



			floorTarget = UpdateLiveAudioPin(speech, floorTarget);
			float lastSubStepAudio = floorTarget;
			if (_liveAudioPinned)
			{
				lastSubStepAudio = _pinnedLiveAudio;
			}
			else if (_hasAudioAnchor)
			{
				float mapped = _wallStepEpoch + _simStepIndex * _lastCalcDelta - _audioWallOffset;
				if (mapped <= floorTarget + MaxAudioLagSeconds) lastSubStepAudio = Mathf.Max(mapped, floorTarget);
			}
			speech.AdvanceLiveAnalysisFloor(floorTarget, lastSubStepAudio);
#if FACECUE_PROFILERMARKERS
			s_MarkerLSpeechFloor.End();
#endif


			speech.CoordinatedFrontAfterFloor();
		}



		private void HoldInputSources()
		{
			HoldSiblings();
			var resolver = Resolver;
			if (resolver != null)
			{
				resolver.HoldAnimatorReadings();
				resolver.HoldEndEffectors();
			}


			_passRealtime = float.IsNaN(_realtimeOverride) ? FaceCueTime.Realtime : _realtimeOverride;
			var speaker = Speaker;
			if (speaker != null)
			{
				speaker.SelfCorrectingAudioClock = SelfCorrectingAudioClock;
				speaker.TimelineSoundFollow = _timelineSoundFollow;
				speaker.TimelineSoundReading = _timelineSoundReading;
				speaker.TimelineSoundSearchInPlay = _timelineSoundSearchInPlay;
				speaker.TimelineSoundSearchInRecordings = _timelineSoundSearchInRecordings;
				speaker.KeepsSoundBuffers = _keepTimelineSoundBuffers;
				speaker.HoldAudioReadings();
			}

			EnsureInputSourcesLoaded();
			_lookTargetOverrideSource.Hold();
			_dialogueStateOverrideSource.Hold();
			_strainOverrideSource.Hold();
			_lightOverrideSource.Hold();





			Transform look = _lookTargetOverrideSource.CurrentTarget;

			if (StepEyes && _eyesDriver != null && look != null && !LookTargetPositionUsable(look))
			{
				_lookTargetOverrideSource.DropHeldTarget();
				look = null;
			}
			if (StepEyes && _eyesDriver != null && resolver != null && look != null)
			{
				bool sampled = !(_lookTargetOverrideSource.CurrentTargetCharacter is null)
				               || (LookTargetIsAnotherCharacter(look) ? ResolvedCharacterLookTargetTiming : ResolvedLookTargetTiming)
				               == LookTargetTiming.Sampled;



				bool plainTarget = _lookTargetOverrideSource.CurrentTargetCharacter is null && !LookTargetIsAnotherCharacter(look);
				resolver.WorkingRig.Watch(look, sampled, plainTarget && !ReferenceEquals(look, _lookHeldLastPass));
			}

			if (StepEyes) _lookHeldLastPass = look;


			if (StepEyes && _eyesDriver != null) _eyesDriver.CoordinatedFront();


			if (StepSpeech && StepBreath && _breathDriver != null) _breathDriver.CoordinatedFront();


			if (StepSpeech && StepProsody && _prosodyDriver != null) _prosodyDriver.CoordinatedFront();
		}

		private float _passRealtime;


		private Transform _lookTargetReportedWithoutPosition;



		[MainThreadOnly]
		private bool LookTargetPositionUsable(Transform look)
		{
			FaceCueMainThread.Require();
			Vector3 position = look.position;
			if (float.IsFinite(position.x) && float.IsFinite(position.y) && float.IsFinite(position.z)) return true;
			if (!ReferenceEquals(look, _lookTargetReportedWithoutPosition))
			{
				_lookTargetReportedWithoutPosition = look;
				FaceCueConsole.Warning(
					"Look Target " + FaceCueConsole.Value(look.name) + " Has No Position on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"Its position in the scene is not a number, so the character ignores it, and its eyes rest as they do " +
					"with no target until it has one. This usually comes from an object above it scaled far too large. " +
					"Check the scale of the target and of the objects above it.",
					look);
			}
			return false;
		}



		private void HoldSiblings()
		{
			_siblingsHeld = false;
			if (_speakerContext == null) _speakerContext = GetComponent<SpeakerContext>();
			if (_listenerContext == null) _listenerContext = GetComponent<ListenerContext>();
			_ = Speech;
			_ = Emotion;
			_ = Eyes;
			_ = Prosody;
			_ = Breath;
			FaceCueResolver resolver = Resolver;
			_characterFrameHeld = CharacterFrame;
			_characterRootHeld = ResolveCharacterRootNow();
			_applicationPlayingHeld = ApplicationPlayingNow();
			_panelHzHeld = PanelRefreshHz;
			_generatedFramesHeld = GeneratedFramesPerRenderedFrame;
			_frameRateHasGridHeld = FrameRateHasGrid;
			_frameRateIsCapHeld = FrameRateIsCap;
			Transform upReference = _characterUpReference != null ? _characterUpReference : _characterFrameHeld;
			_characterUpBoneHeld = resolver != null ? resolver.WorkingRig.Join(upReference, false) : -1;
			SolveScheduleHeld = ResolveSolveSchedule();
			_siblingsHeld = true;
		}


		private bool DriverSetupPending()
		{
			var eyes = Eyes;
			if (StepEyes && eyes != null && eyes.SetupPending) return true;

			if (!StepSpeech) return false;
			var prosody = Prosody;
			if (StepProsody && prosody != null && prosody.SetupPending) return true;
			var breath = Breath;
			return StepBreath && breath != null && breath.HoldSetupPending();
		}

		private void ReleaseInputSources()
		{
			_siblingsHeld = false;
			var resolver = Resolver;
			if (resolver != null)
			{
				resolver.ReleaseAnimatorReadings();
				resolver.ReleaseEndEffectors();
			}
			var speaker = Speaker;
			if (speaker != null) speaker.ReleaseAudioReadings();
			var speech = Speech;
			if (speech != null) speech.ReleaseFrontReadings();

			if (_breathDriver != null) _breathDriver.ReleaseSetupCheck();
			if (_prosodyDriver != null) _prosodyDriver.ReleaseFront();
			if (_eyesDriver != null) _eyesDriver.ReleaseFront();
			_lookTargetOverrideSource.Release();
			_dialogueStateOverrideSource.Release();
			_strainOverrideSource.Release();
			_lightOverrideSource.Release();
		}

		private void RunLateUpdatePhase(FaceCueResolver resolver)
		{





#if FACECUE_PROFILERMARKERS
			s_MarkerLSnapshotBases.Begin();
#endif
			resolver.SnapshotReplayBases();
#if FACECUE_PROFILERMARKERS
			s_MarkerLSnapshotBases.End();
#endif


#if FACECUE_PROFILERMARKERS
			s_MarkerLAnimatorInterp.Begin();
#endif
			bool interpWrote = resolver.ApplyAnimatorInterpBeforeKernel();
#if FACECUE_PROFILERMARKERS
			s_MarkerLAnimatorInterp.End();
#endif








#if FACECUE_PROFILERMARKERS
			s_MarkerLSnapshotBases.Begin();
#endif
			if (interpWrote || !resolver.SkipIdleSecondAnimationCapture) resolver.SnapshotReplayBases();
#if FACECUE_PROFILERMARKERS
			s_MarkerLSnapshotBases.End();
#endif
















			bool restUnstepped = RestUnstepped;

#if FACECUE_PROFILERMARKERS
			s_MarkerLEyes.Begin();
#endif
			var eyes = Eyes;
			if (eyes != null && StepEyes)
			{
				int k = _wallStepsThisFrame;
				if (k <= 0)
				{
					if (!restUnstepped)
					{
						_coordinatedClock.SetFrame(_wallStepEpoch + _simStepIndex * _lastCalcDelta, 0f);
						StampContent(_simStepIndex, _wallStepEpoch + _simStepIndex * _lastCalcDelta,
							_frameBucketBase + 1);
						eyes.CoordinatedStep(0f);
						_coordinatedClock.RestoreFrame(_frameDt);
						StampContent(_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
					}
				}
				else
				{
					bool priorGate = resolver.GateNonReplacePushes;
					float calcDelta = _lastCalcDelta;
					for (int i = 0; i < k; i++)
					{


						resolver.GateNonReplacePushes = priorGate || !WallStepEndsBucket(i + 1);
						int stepIndex = _simStepIndex - k + i + 1;
						float stepNow = _wallStepEpoch + stepIndex * calcDelta;
						_coordinatedClock.SetFrame(stepNow, calcDelta);
						StampContent(stepIndex, stepNow, BucketForWallStep(i + 1));
						eyes.CoordinatedStep(calcDelta);
					}
					resolver.GateNonReplacePushes = priorGate;
					_coordinatedClock.RestoreFrame(_frameDt);
					StampContent(_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
				}
			}

#if FACECUE_PROFILERMARKERS
			s_MarkerLEyes.End();
#endif









#if FACECUE_PROFILERMARKERS
			s_MarkerLSpeech.Begin();
#endif
			var speech = Speech;
			if (speech != null && StepSpeech)
			{


#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechMap.Begin();
#endif
				FillWallStepMap();
#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechMap.End();
#endif
				var prosody = Prosody;
				if (prosody != null)
				{
					prosody.CoordinatedMasked = !StepProsody;
					prosody.CoordinatedRestUnstepped = restUnstepped;
					prosody.CoordinatedWallStepMap = _wallStepMap;
				}
				var breath = Breath;
				if (breath != null)
				{
					breath.CoordinatedMasked = !StepBreath;
					breath.CoordinatedRestUnstepped = restUnstepped;
					breath.CoordinatedWallStepMap = _wallStepMap;
				}



				speech.SetWallStepInfo(_wallStepsThisFrame, _lastCalcDelta);

#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechPrologue.Begin();
#endif
				speech.CoordinatedPrologue();
#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechPrologue.End();
#endif




#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechResidual.Begin();
#endif
				if (speech.WantsResidualSubSteps) RunResidualSubSteps(speech);
#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechResidual.End();
#endif

#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechAudioSteps.Begin();
#endif
				_mouthFollowsTicks = _ticksLockedToSteps
					&& (_stepTicks.StepsPerTick > 1 || MouthFollowsTicksAtEqualRates);
				RunAudioSubSteps(speech);
				speech.CueKeepAliveByBrain = _mouthFollowsTicks;
				if (_mouthFollowsTicks && _audioStepsThisFrame == 0) KeepMouthAlive(speech);
#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechAudioSteps.End();
#endif




				speech.SetLiveAudioMapForFrame(_audioWallOffset, _hasAudioAnchor || _liveAudioPinned,
					_liveAudioPinned ? _pinnedLiveAudio : float.NaN);

#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechEpilogue.Begin();
#endif
				speech.CoordinatedEpilogue();
#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechEpilogue.End();
#endif





#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechLateStages.Begin();
#endif
				if (speech.WantsLateStageSubSteps) RunLateStageSubSteps(speech);
#if FACECUE_PROFILERMARKERS
				s_MarkerLSpeechLateStages.End();
#endif
			}
#if FACECUE_PROFILERMARKERS
			s_MarkerLSpeech.End();
#endif










#if FACECUE_PROFILERMARKERS
			s_MarkerLResolve.Begin();
#endif
			bool smoothingOn = _smoothingStrength > 0f;
			if (_outputTicksThisFrame > 0)
			{
				int k = _outputTicksThisFrame;
				resolver.OutputTickDelta = _frameOutputDelta;
				if (k == 1)
				{
					_coordinatedClock.RestoreFrame(_frameOutputDelta);
					if (smoothingOn)
					{
#if FACECUE_PROFILERMARKERS
						s_MarkerLResolveCapture.Begin();
#endif
						_displaySmoothing.BeginCapture();
						resolver.DisplaySmoothingCapture = _displaySmoothing.CaptureBuffer;
#if FACECUE_PROFILERMARKERS
						s_MarkerLResolveCapture.End();
#endif
					}





					try
					{
						resolver.OutputTicksForResolve = 1;
						resolver.BeginBucketResolve(_frameBucketBase + 1);
						resolver.ManualResolve();
					}
					finally
					{
						resolver.OutputTicksForResolve = 0;
						resolver.EndBucketResolve();
					}
					if (smoothingOn)
					{
#if FACECUE_PROFILERMARKERS
						s_MarkerLResolveCapture.Begin();
#endif
						resolver.DisplaySmoothingCapture = null;
						_displaySmoothing.EndCapture(resolver);
						_displaySmoothing.FinalizeDeparted(resolver);
#if FACECUE_PROFILERMARKERS
						s_MarkerLResolveCapture.End();
						s_MarkerLResolveCommitDeltas.Begin();
#endif
						resolver.CommitDisplayDeltas();
#if FACECUE_PROFILERMARKERS
						s_MarkerLResolveCommitDeltas.End();
#endif
					}
				}
				else
				{






					try
					{
						int firstTick = 1;




						int kept = _resolveShownTicksOnly ? (smoothingOn ? 2 : 1) : 2;
						int resolveCap = _resolveShownTicksOnly ? kept : HitchContentCapTicks;
						if (k > resolveCap)
						{
							int skipped = k - kept;
							resolver.AdvanceGateHeldTicks(_frameOutputDelta, skipped);
							resolver.DiscardStagedBuckets(_frameBucketBase + 1, skipped,
								_frameBucketBase + skipped + 1);
							firstTick = skipped + 1;
							if (k > HitchContentCapTicks && !_hitchCapEngaged)
							{
								_hitchCapEngaged = true;






								if (_verbose)
									Debug.Log("[FaceCue] Hitch cap engaged: " + k +
									          " output ticks in one frame, content resolved on the last " + kept +
									          ", gate and timers advanced all " + k + ".", this);
							}
						}
						resolver.BeginCompositeFrameCapture(_frameBucketBase + firstTick,
							k - firstTick + 1);
						bool firstSurviving = true;
						for (int t = firstTick; t <= k; t++)
						{



							float clockDt = firstSurviving && firstTick > 1
								? firstTick * _frameOutputDelta
								: _frameOutputDelta;
							_coordinatedClock.RestoreFrame(clockDt);
							if (smoothingOn)
							{
#if FACECUE_PROFILERMARKERS
								s_MarkerLResolveCapture.Begin();
#endif
								_displaySmoothing.BeginCapture();
								resolver.DisplaySmoothingCapture = _displaySmoothing.CaptureBuffer;
#if FACECUE_PROFILERMARKERS
								s_MarkerLResolveCapture.End();
#endif
							}
							try
							{
								resolver.OutputTicksForResolve = 1;
								resolver.BeginBucketResolve(_frameBucketBase + t);
								resolver.ManualResolve();
							}
							finally
							{
								resolver.OutputTicksForResolve = 0;
								resolver.EndBucketResolve();
							}
							if (smoothingOn)
							{
#if FACECUE_PROFILERMARKERS
								s_MarkerLResolveCapture.Begin();
#endif
								resolver.DisplaySmoothingCapture = null;
								_displaySmoothing.EndCapture(resolver);
								_displaySmoothing.FinalizeDeparted(resolver);
#if FACECUE_PROFILERMARKERS
								s_MarkerLResolveCapture.End();
								s_MarkerLResolveCommitDeltas.Begin();
#endif
								resolver.CommitDisplayDeltas();
#if FACECUE_PROFILERMARKERS
								s_MarkerLResolveCommitDeltas.End();
#endif
							}
							firstSurviving = false;
						}
					}
					finally
					{
						resolver.EndCompositeFrame();
					}
				}




				StampContent(_simStepIndex, _coordinatedClock.Now, _outputTickCounter + 1);
				_coordinatedClock.RestoreFrame(_frameDt);
			}
#if FACECUE_PROFILERMARKERS
			s_MarkerLResolve.End();
#endif


















#if FACECUE_PROFILERMARKERS
			s_MarkerLDisplay.Begin();
#endif
			if (_smoothingStrength > 0f)
			{
				float alpha = _smoothingStrength >= 1f
					? _outputBudget / _frameOutputDelta
					: Mathf.Lerp(1f, _outputBudget / _frameOutputDelta, _smoothingStrength);
#if FACECUE_PROFILERMARKERS
				s_MarkerLDisplayBlend.Begin();
#endif
				resolver.BeginDisplayBlendFrame(alpha);
#if FACECUE_PROFILERMARKERS
				s_MarkerLDisplayBlend.End();
				s_MarkerLDisplayLayer.Begin();
#endif
				_displaySmoothing.Display(resolver, alpha);
#if FACECUE_PROFILERMARKERS
				s_MarkerLDisplayLayer.End();
#endif
			}
			else
			{

#if FACECUE_PROFILERMARKERS
				s_MarkerLDisplayLayer.Begin();
#endif
				_displaySmoothing.Clear(resolver);
#if FACECUE_PROFILERMARKERS
				s_MarkerLDisplayLayer.End();
				s_MarkerLDisplayBlend.Begin();
#endif
				resolver.EndDisplayBlend();
#if FACECUE_PROFILERMARKERS
				s_MarkerLDisplayBlend.End();
#endif
			}
#if FACECUE_PROFILERMARKERS
			s_MarkerLDisplay.End();
#endif











#if FACECUE_PROFILERMARKERS
			s_MarkerLComposeHeld.Begin();
#endif
			resolver.ComposeHeldBoneWritesFromPass();
#if FACECUE_PROFILERMARKERS
			s_MarkerLComposeHeld.End();
#endif



			resolver.EndShownFrame();
		}




		private void AdvanceRenderRateSignal(float renderDt)
		{




			if (!(renderDt >= MinSignalFrameDt)) return;



			if (_smoothedFrameDt <= 0f)
			{
				_smoothedFrameDt = renderDt;
				return;
			}

			float weight = 1f - Mathf.Exp(-renderDt / SmoothingSignalTau);
			_smoothedFrameDt += (renderDt - _smoothedFrameDt) * weight;
			_signalElapsed += renderDt;
		}




		private void ReseedRenderRateSignal(float frameDt)
		{
			if (_smoothedFrameDt <= 0f || !(frameDt >= MinSignalFrameDt)) return;
			_smoothedFrameDt = frameDt;
		}




		private bool SignalSettled => _smoothedFrameDt > 0f && _signalElapsed >= SmoothingSignalTau;



		private float SmoothedRenderRate =>
			!float.IsNaN(_frameRateOverride) ? _frameRateOverride
			: _smoothedFrameDt > 0f ? 1f / _smoothedFrameDt
			: 0f;










		private void StepDisplaySmoothing(float renderDt)
		{
			if (_displaySmoothingMode == DisplaySmoothingMode.On)
			{
				_smoothingStrength = 1f;
				return;
			}
			if (_displaySmoothingMode == DisplaySmoothingMode.Off)
			{
				_smoothingStrength = 0f;
				return;
			}



			int generated = EffectiveGeneratedFrames;
			bool seamKnows = generated > 1 || (_applyToFrameCaps && EffectiveFrameRateIsCap);
			float rate = !float.IsNaN(_frameRateOverride) || !seamKnows
				? SmoothedRenderRate
				: EffectivePanelHz / generated;
			float output = ResolvedOutputRateHz;

			var screen = CurrentSmoothingScreen;
			bool headset = screen == SmoothingScreen.Headset;


			bool pastRange = PastSmoothingRange(screen);

			if (headset && _vrSmoothingRule == VrSmoothingRule.Always)
				EngageSmoothing();
			else if (CellSmoothingOff || pastRange)
				ReleaseSmoothing();

			else if (ClockRowSmooths)
				EngageSmoothing();


			else if ((headset && _vrSmoothingRule == VrSmoothingRule.UntilMeasured && !SignalSettled)
			         || rate > output * SmoothingEngageMargin)
				EngageSmoothing();
			else if (rate < output * SmoothingDisengageMargin)
				ReleaseSmoothing();



			float target = _smoothingEngaged ? 1f : 0f;




			if (_blendTrailScale < 1f && !_smoothingEngaged)
				_smoothingStrength *= _blendTrailScale;
			_blendTrailScale = 1f;
			_smoothingStrength = Mathf.MoveTowards(_smoothingStrength, target,
				renderDt / SmoothingRampSeconds);
		}

		private void EngageSmoothing()
		{
			if (_smoothingEngaged) return;
			_smoothingEngaged = true;
			_smoothingEngageCount++;
		}

		private void ReleaseSmoothing()
		{
			if (!_smoothingEngaged) return;
			_smoothingEngaged = false;
			_smoothingDisengageCount++;
		}



		private SmoothingScreen CurrentSmoothingScreen
		{
			get
			{
				if (ScreenForHarness.HasValue) return ScreenForHarness.Value;
				int frame = Time.frameCount;
				if (frame != s_screenFrame)
				{
					s_screenFrame = frame;
					s_screen = UnityEngine.XR.XRSettings.isDeviceActive ? SmoothingScreen.Headset
						: Application.isMobilePlatform ? SmoothingScreen.Mobile
						: SmoothingScreen.Desktop;
				}
				return s_screen;
			}
		}

		private float SmoothingRangeFor(SmoothingScreen screen) => screen switch
		{
			SmoothingScreen.Headset => _vrSmoothingRange,
			SmoothingScreen.Mobile => _mobileSmoothingRange,
			_ => _desktopSmoothingRange,
		};



		private bool SmoothingRangeReadsDistance =>
			_displaySmoothingMode == DisplaySmoothingMode.Auto && SmoothingRangeFor(CurrentSmoothingScreen) >= 0f;


		private bool PastSmoothingRange(SmoothingScreen screen)
		{
			float range = SmoothingRangeFor(screen);
			float distance = _visibility.Answered ? _visibility.AdjustedDistanceMeters : float.NaN;
			if (range < 0f || float.IsNaN(distance)) _pastSmoothingRange = false;
			else if (distance > range) _pastSmoothingRange = true;
			else if (distance < range * SmoothingRangeReturnFraction) _pastSmoothingRange = false;
			return _pastSmoothingRange;
		}




		private void ReanchorDisplayBlend()
		{
			var resolver = Resolver;
			_displaySmoothing.ReanchorToDisplayed(resolver);
			if (resolver != null) resolver.ReanchorDisplayDeltas();
		}















		private void RunLateStageSubSteps(SpeechDriver speech)
		{
			float calcDelta = _lastCalcDelta;
			int k = _wallStepsThisFrame;


			bool held = speech.HoldsPausedLine;

			if (k <= 0)
			{
				if (RestUnstepped) return;

				_coordinatedClock.SetFrame(_wallStepEpoch + _simStepIndex * calcDelta, 0f);
				StampContent(_simStepIndex, _wallStepEpoch + _simStepIndex * calcDelta,
					_frameBucketBase + 1);
				if (held) speech.CoordinatedLateStageRepublish();
				else speech.CoordinatedLateStageSubStep();
			}
			else
			{
				for (int i = 0; i < k; i++)
				{
					int stepIndex = _simStepIndex - k + i + 1;
					float stepNow = _wallStepEpoch + stepIndex * calcDelta;
					_coordinatedClock.SetFrame(stepNow, calcDelta);
					StampContent(stepIndex, stepNow, BucketForWallStep(i + 1));
					WallSubStepping?.Invoke(stepNow);
					if (held) speech.CoordinatedLateStageRepublish();
					else speech.CoordinatedLateStageSubStep();
					WallSubStepped?.Invoke(stepNow);
				}
			}


			if (!_liveAudioPinned)
			{
				_lastLiveReadAudio = _hasAudioAnchor
					? _wallStepEpoch + _simStepIndex * calcDelta - _audioWallOffset
					: float.NaN;
			}

			_coordinatedClock.RestoreFrame(_frameDt);
			StampContent(_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
		}




		private void RunResidualSubSteps(SpeechDriver speech)
		{
			float calcDelta = _lastCalcDelta;
			int k = _wallStepsThisFrame;

			if (k <= 0)
			{
				if (RestUnstepped) return;

				_coordinatedClock.SetFrame(_wallStepEpoch + _simStepIndex * calcDelta, 0f);
				StampContent(_simStepIndex, _wallStepEpoch + _simStepIndex * calcDelta,
					_frameBucketBase + 1);
				speech.CoordinatedResidualSubStep();
			}
			else
			{
				for (int i = 0; i < k; i++)
				{
					int stepIndex = _simStepIndex - k + i + 1;
					float stepNow = _wallStepEpoch + stepIndex * calcDelta;
					_coordinatedClock.SetFrame(stepNow, calcDelta);
					StampContent(stepIndex, stepNow, BucketForWallStep(i + 1));
					WallSubStepping?.Invoke(stepNow);
					speech.CoordinatedResidualSubStep();
					WallSubStepped?.Invoke(stepNow);
				}
			}

			_coordinatedClock.RestoreFrame(_frameDt);
			StampContent(_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
		}










		internal event System.Action<float> WallSubStepped;








		internal event System.Action<float> WallSubStepping;



















		internal event System.Action<float> EmotionWallSubStepped;









		private void RunAudioSubSteps(SpeechDriver speech)
		{
			_audioStepsThisFrame = 0;
			bool spiralClamped = ConsumeSpiralClampFlag();



			var speaker = Speaker;
			bool sourceSwapped = speaker != null && speaker.ConsumeSourceSwapFlag();

			if (_audioClock == null) return;

			if (!speech.WantsAudioSubSteps)
			{
				_audioPairLatched = false;





				if (speech.WantsLateStageSubSteps)
				{
					MaintainLiveAudioAnchor(speech, spiralClamped, sourceSwapped);
				}
				else
				{



					if (sourceSwapped) _audioClock.Clear();
					_hasAudioAnchor = false;
				}
				return;
			}

			float realtime = _passRealtime;
			float pitch = speech.AudioPitchForBudget;
			float target = ClockedAudioTime(speech, speech.RawAudioTimeForBudget, realtime);

			float frameNow = _coordinatedClock.Now;

			if (!_hasAudioAnchor || spiralClamped || sourceSwapped || target < _steppedAudioTime
				|| target - _steppedAudioTime > MaxAudioCatchupSeconds
				|| frameNow - _audioWallOffset - target > MaxAudioLagSeconds)
			{
				_steppedAudioTime = target;
				_hasAudioAnchor = true;


				_audioWallOffset = frameNow - target;


				_audioPairLatched = false;
				if (_mouthFollowsTicks) RegulateAudioPhase(target, pitch);
				return;
			}

			float calcDelta = _lastCalcDelta;
			if (_mouthFollowsTicks) RegulateAudioPhase(target, pitch);
			else _audioPairLatched = false;





			int totalSteps = 0;
			float probe = _steppedAudioTime;
			while (target - probe >= calcDelta)
			{
				probe += calcDelta;
				totalSteps++;
			}

			int stepOfFrame = 0;
			while (target - _steppedAudioTime >= calcDelta)
			{
				_steppedAudioTime += calcDelta;
				_audioStepOrdinal++;
				stepOfFrame++;
				_coordinatedClock.SetFrame(_audioWallOffset + _steppedAudioTime, calcDelta);
				StampContent(_audioStepOrdinal, _audioWallOffset + _steppedAudioTime,
					_mouthFollowsTicks
						? BucketForPairedAudioStep(_audioStepOrdinal)
						: BucketForAudioStep(stepOfFrame, totalSteps));
				speech.CoordinatedCueSubStep(_steppedAudioTime);
				AudioSubStepped?.Invoke(_steppedAudioTime);
			}
			_audioStepsThisFrame = stepOfFrame;

			_coordinatedClock.RestoreFrame(_frameDt);
			StampContent(_simStepIndex, _coordinatedClock.Now, FrameHalfBucket);
		}









		private void MaintainLiveAudioAnchor(SpeechDriver speech, bool spiralClamped, bool sourceSwapped)
		{


			if (sourceSwapped) _audioClock.Clear();




			var speaker = Speaker;
			if (speaker == null || !speaker.IsPlaying)
			{
				_hasAudioAnchor = false;
				return;
			}


			if (_liveAudioPinned) return;

			float realtime = _passRealtime;
			float target = ClockedAudioTime(speech, speech.RawAudioTimeForBudget, realtime);
			float frameNow = _coordinatedClock.Now;

			if (!_hasAudioAnchor || spiralClamped || sourceSwapped || target < _steppedAudioTime
				|| target - _steppedAudioTime > MaxAudioCatchupSeconds
				|| frameNow - _audioWallOffset - target > MaxAudioLagSeconds)
			{
				_steppedAudioTime = target;
				_hasAudioAnchor = true;
				_audioWallOffset = frameNow - target;
				return;
			}

			float calcDelta = _lastCalcDelta;
			while (target - _steppedAudioTime >= calcDelta)
				_steppedAudioTime += calcDelta;
		}




		private bool _liveAudioPinned;
		private float _pinnedLiveAudio;






		private float ClockedAudioTime(SpeechDriver speech, float raw, float realtime)
		{
			float outputDelay = speech.OutputDelayForBudget;
			if (speech.AudioFeedContinuousForBudget)
			{
				_audioClock.Clear();
				return raw - outputDelay;
			}
			_audioClock.SelfCorrecting = SelfCorrectingAudioClock;
			float pitch = speech.AudioPitchForBudget;
			if (_audioClock.SelfCorrectingInEffect)
			{


				_audioClock.ReadsTrailTheAudio = speech.AudioFeedTrailsForBudget;
				_audioClock.FeedStepSeconds = speech.AudioFeedStepForBudget;
				_audioClock.LeadMode = _audioClockLead;
				if (speech.LinePausedForBudget) pitch = 0f;
			}
			return _audioClock.Current(raw, pitch, realtime) - outputDelay;
		}


		private float _lastLiveReadAudio = float.NaN;

		private void PinLiveAudioRead(float audioSeconds)
		{
			_liveAudioPinned = true;
			_pinnedLiveAudio = audioSeconds;
		}

		private void ReleaseLiveAudioPin()
		{
			if (!_liveAudioPinned) return;
			_liveAudioPinned = false;
			_hasAudioAnchor = false;
		}



		private bool _liveLineWasPlaying;
		private bool _waitingForLineSound;
		private float _lineStartRawAudio;
		private float _previousSoundCheckRealtime;





		private float UpdateLiveAudioPin(SpeechDriver speech, float clockAudioSeconds)
		{
			float lastLook = _previousSoundCheckRealtime;
			bool soundStarted = UpdateLineSoundWait(speech, out float raw);

			if (speech.PinsPausedLine)
			{
				if (!_liveAudioPinned)
					PinLiveAudioRead(!float.IsNaN(_lastLiveReadAudio) ? _lastLiveReadAudio : clockAudioSeconds);
				return clockAudioSeconds;
			}

			if (_waitingForLineSound && speech.WantsLateStageSubSteps)
			{
				PinLiveAudioRead(clockAudioSeconds);
				return clockAudioSeconds;
			}




			if (soundStarted && speech.WantsLateStageSubSteps && _audioClock != null)
			{
				_audioClock.Reanchor(raw, lastLook);
				clockAudioSeconds = ClockedAudioTime(speech, raw, _passRealtime);
			}

			ReleaseLiveAudioPin();
			return clockAudioSeconds;
		}



		private bool UpdateLineSoundWait(SpeechDriver speech, out float raw)
		{
			var speaker = Speaker;
			bool playing = speaker != null && speaker.IsPlaying;
			raw = speech.RawAudioTimeForBudget;
			bool started = false;

			if (playing && !_liveLineWasPlaying)
			{
				_waitingForLineSound = true;
				_lineStartRawAudio = raw;
			}
			else if (_waitingForLineSound && (!playing || raw != _lineStartRawAudio))
			{
				_waitingForLineSound = false;
				started = playing;
			}

			_liveLineWasPlaying = playing;
			_previousSoundCheckRealtime = _passRealtime;
			return started;
		}











		internal bool TryGetAudioTimeAtWall(float wallNow, out float audioTime)
		{
			audioTime = _liveAudioPinned ? _pinnedLiveAudio : wallNow - _audioWallOffset;
			return _hasAudioAnchor || _liveAudioPinned;
		}











		internal sealed class CoordinatedWallStepMap
		{
			private int[] _bucketKeys = new int[16];
			private bool[] _final = new bool[16];
			private float _stepDt;
			private float _epoch;
			private int _firstOrdinal;
			private int _frameOrdinal;
			private float _frameTime;
			private int _frameBucket;


			public int Steps { get; private set; }

			internal void Fill(int steps, float stepDt, float epoch, int firstOrdinal,
				int frameOrdinal, float frameTime, int frameBucket)
			{
				if (_bucketKeys.Length < steps)
				{
					_bucketKeys = new int[Mathf.Max(steps, _bucketKeys.Length * 2)];
					_final = new bool[_bucketKeys.Length];
				}
				Steps = steps;
				_stepDt = stepDt;
				_epoch = epoch;
				_firstOrdinal = firstOrdinal;
				_frameOrdinal = frameOrdinal;
				_frameTime = frameTime;
				_frameBucket = frameBucket;
			}

			internal void SetStep(int step, int bucketKey, bool final)
			{
				_bucketKeys[step] = bucketKey;
				_final[step] = final;
			}




			public int BucketKey(int step) => _bucketKeys[step];




			[MurrineBatingPurl(_intarsiaOrthodromeChenille)] private const string bordureCinquesNupp = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("METOPE_TOURBILLON")] private sealed class MurrineBatingPurl : System.Attribute { public MurrineBatingPurl(string text) { _ = text; } }



			[MurrineBatingPurl(nameof(kCulletAscusHalyard))] private const string _intarsiaOrthodromeChenille = "Every right in this work is reserved to Christos Nasioutzikis.";

			public bool IsBucketFinal(int step) => _final[step];

			[MurrineBatingPurl(nameof(SkeinRhizomorph))] private const string kCulletAscusHalyard = "This belongs inside your own product, not out on its own.";






			public void StampStep(FaceCueResolver resolver, int step)
			{
				int ordinal = _firstOrdinal + step;
				resolver.SetContentStamp(ordinal, _epoch + ordinal * _stepDt, _bucketKeys[step]);
			}


			[MurrineBatingPurl(nameof(bordureCinquesNupp))] private const string SkeinRhizomorph = "Your right to use this is only what the Unity Asset Store agreement grants.";
			public void StampFrame(FaceCueResolver resolver)
				=> resolver.SetContentStamp(_frameOrdinal, _frameTime, _frameBucket);
		}











		internal sealed class StepLockedTicks
		{
			private int[] _bucketKeys = new int[128];
			private bool[] _endsBucket = new bool[128];
			private int _stepsPerTick = 1;
			private int _stepsSinceTick;
			private int _steps;
			private int _frameBucketBase;


			internal int Ticks { get; private set; }


			internal int StepsPerTick => _stepsPerTick;


			internal int StepsSinceTick => _stepsSinceTick;



			internal void Reanchor(int stepsSinceTick = 0) => _stepsSinceTick = Mathf.Max(0, stepsSinceTick);



			internal void BeginFrame(int stepsPerTick)
			{
				_stepsPerTick = Mathf.Max(1, stepsPerTick);
				_steps = 0;
				Ticks = 0;
			}



			internal bool Step()
			{
				if (_steps == _endsBucket.Length)
				{
					System.Array.Resize(ref _endsBucket, _endsBucket.Length * 2);
					System.Array.Resize(ref _bucketKeys, _endsBucket.Length);
				}
				bool tick = ++_stepsSinceTick >= _stepsPerTick;
				if (tick)
				{
					_stepsSinceTick = 0;
					Ticks++;
				}
				_endsBucket[_steps++] = tick;
				return tick;
			}

			[QuirePurpure(nameof(s_styraxFritShohin))] private const string TressurePicotYarnover = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
			[QuirePurpure(kMarblingClewlineHaggard)] private const string s_styraxFritShohin = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("MARBLING_FERMION")] private sealed class QuirePurpure : System.Attribute { public QuirePurpure(string text) { _ = text; } }

			[QuirePurpure(nameof(kSommelierFukinagashiFrogging))] private const string kMarblingClewlineHaggard = "The shipped binaries are not to be decompiled or studied for their source.";
			internal void CancelFrameTicks()
			{
				for (int i = 0; i < _steps; i++) _endsBucket[i] = false;
				Ticks = 0;
				_stepsSinceTick = 0;
			}



			internal void AssignBuckets(int frameBucketBase)
			{
				_frameBucketBase = frameBucketBase;
				int bucket = frameBucketBase + 1;
				for (int i = 0; i < _steps; i++)
				{
					_bucketKeys[i] = bucket;
					if (_endsBucket[i]) bucket++;
				}
			}




			internal int BucketKey(int frameLocalStep) => _bucketKeys[frameLocalStep - 1];



			[QuirePurpure(TressurePicotYarnover)] private const string kSommelierFukinagashiFrogging = "Using this to train machine learning is not permitted unless the author agrees.";
			internal bool EndsBucket(int frameLocalStep) => _endsBucket[frameLocalStep - 1];




			internal int BucketAfterFrame(int stepsAhead)
				=> _frameBucketBase + Ticks + (_stepsSinceTick + stepsAhead + _stepsPerTick - 1) / _stepsPerTick;
		}
	}
}
