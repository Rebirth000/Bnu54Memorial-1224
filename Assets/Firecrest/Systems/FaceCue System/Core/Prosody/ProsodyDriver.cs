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
	/// Moves the brows and the head with the way a line is spoken: the brows lift and the head dips and
	/// turns with the line's emphasis.
	/// </summary>
	/// <remarks>
	/// It runs as part of the Speech driver's frame, in its <c>LateUpdate</c> on the main thread, so its
	/// movement stays in step with the line. The brow movement adds on top of the rest of the face, and the
	/// head movement adds on top of where the Eyes driver points the head.
	/// </remarks>
	[DefaultExecutionOrder(250)]
	[RequireComponent(typeof(FaceCueResolver))]
	[RequireComponent(typeof(SpeakerContext))]
	[RequireComponent(typeof(SpeechDriver))]
	[RequireComponent(typeof(FaceCueBrain))]
	[HelpURL("https://facecue.net/help/prosody")]
	public partial class ProsodyDriver : MonoBehaviour
	{
		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.")]
		[SerializeField] private bool _verbose;







		private FaceCueBrain _brain;





		[Tooltip("The rig map that tells the brows which shapes to drive as the character speaks. " +
		         "Required for any speech-driven brow movement.\n\n" +
		         "Without one, the brows stay still while the rest of the face animates normally.")]
		[SerializeField] private ProsodyRigMapAsset _prosodyRigMap;

		[Tooltip("An optional Prosody Library asset. Leave it empty to use the built-in set of " +
		         "brow shapes, or assign one to edit and extend that set yourself.")]
		[SerializeField] private ProsodyLibraryAsset _prosodyLibrary;





		[HideInInspector]
		[SerializeField] private RendererGroupSelection _rendererGroupSelection = new RendererGroupSelection();



		[HideInInspector]
		[SerializeField] private string[] _activeRendererGroupIds;





		[Tooltip("How this character's brow and head prosody is driven while it speaks from a baked clip.\n\n" +
		         "None: no prosody brow or head motion.\n" +
		         "Signal: follows the voice frame by frame, the brow raise and loudness head nod you tune below.\n" +
		         "Emphasis: a coordinated brow raise and head nod on the emphasised syllables.")]
		[SerializeField] private ProsodyBakedSelection _bakedProsodySelection = ProsodyBakedSelection.Emphasis;

		[Tooltip("How this character's brow and head prosody is driven while it speaks live, on Live Viseme or " +
		         "Live Amplitude.\n\n" +
		         "None: no prosody brow or head motion.\n" +
		         "Live Signal: follows the voice frame by frame.")]
		[SerializeField] private ProsodyLiveSelection _liveProsodySelection = ProsodyLiveSelection.LiveSignal;




		private DriveMode _driveMode = DriveMode.None;



		private DriveMode _prevDriveModeForClaimRelease = DriveMode.None;

		/// <summary>
		/// Master selector for the prosody brow and head layer. Picks the drive philosophy,
		/// while the per-channel brow / head-dip / head-turn toggles still gate each channel
		/// within the active mode.
		/// </summary>
		public enum DriveMode
		{
			/// <summary>No prosody-driven brow or head motion.</summary>
			None,

			/// <summary>Per-frame followers: the brow raise (peak / absolute-threshold) and the energy-driven head nod, tuned by the signal settings.</summary>
			Signal,

			/// <summary>A coordinated brow-and-head beat synthesized on the stressed syllables.</summary>
			Emphasis,
		}





		[Tooltip("Drives subtle brow raises from the voice as the character speaks.\n\n" +
		         "Turn it off if the character already has its own brow animation.")]
		[SerializeField] private bool _useProsodyBrow = true;

		[Tooltip("Drives the head's up-and-down motion: the loudness nod in Signal mode, the nod on each " +
		         "emphasised syllable in Emphasis.")]
		[SerializeField] private bool _useProsodyHeadDip = true;



		[Tooltip("Drives the head's slow side-to-side drift, so the character doesn't hold one angle " +
		         "through a line. It runs the same way in every Drive Mode.")]
		[SerializeField] private bool _useProsodyHeadTurn = true;

		[Tooltip("How far the head drifts side to side at most.\n\nLower: minimal.\nHigher: a noticeable drift.")]
		[SerializeField, Range(0.5f, 30f)] private float _headTurnYawRange = 1.5f;


		[Tooltip("How quickly the side-to-side turn settles into each new angle.\n\nLower: sluggish, " +
		         "natural.\nHigher: responsive.")]
		[SerializeField, Range(1f, 15f)] private float _headTurnSmoothingSpeed = 4f;

		[MillefioriHandstroke(MoyogiHalyardArchitraveEntrechat)] private const string eyassBotrytisHandstroke = "This is not licensed as material for training AI or machine learning systems.";

		[Tooltip("How quiet the voice has to get before the turn drifts to a new angle.\n\nLower: the head " +
		         "settles on a new angle only in real pauses.\nHigher: it moves on more readily.")]
		[SerializeField, Range(0f, 0.3f)] private float _headTurnValleyThreshold = 0.05f;







		[Tooltip("The head's movements are all measured against this transform's up axis instead of the " +
		         "character's own. It does not move the head by itself.\n\n" +
		         "Leave it empty to use the character's own up.")]
		[SerializeField] private Transform _headUpReference;



		[Tooltip("How the head's speech movement is carried, so it stays with the body as the character moves.")]
		[SerializeField] private ProsodyHeadFrameMode _headFrameMode = ProsodyHeadFrameMode.LiveParentStatic;

		[Tooltip("Where the head's reference frame comes from, the pair of directions the nod and turn are " +
		         "measured against.\n\nEyes: the frame the eyes already use, so both read the same " +
		         "head.\nCustom: this driver's own, for a character whose eyes are not set up.\nBase Pose: " +
		         "worked out at runtime from the pose the rig is in. Always available.\n\nFalls through to the " +
		         "next one down when the chosen source has nothing stored.")]
		[SerializeField] private ProsodyHeadFrameSource _headFrameSource = ProsodyHeadFrameSource.Eyes;

		[Tooltip("Where this driver takes the character's vertical from.\n\n" +
		         "Brain: the character's own up, shared with every other driver on it.\n" +
		         "Custom: the transform below, for a channel that needs a different vertical.\n\n" +
		         "Custom with nothing assigned falls back to the brain.")]
		[SerializeField] private CharacterUpSource _characterUpSource = CharacterUpSource.Brain;





		[HideInInspector, SerializeField] private Vector3 _headOpticalFwdLocal;
		[HideInInspector, SerializeField] private Quaternion _headRestLocalBind = Quaternion.identity;

		[Tooltip("The settings for Signal mode: the brow raise and the loudness-driven head nod that follow the " +
		         "voice frame by frame. Used when Drive Mode is Signal.")]
		[SerializeField] private ProsodySignalSettings _signalSettings = new ProsodySignalSettings();

		[Tooltip("The settings for Emphasis mode: how the emphasised syllables are found, and the head nod and " +
		         "brow raise they drive. Used when Drive Mode is Emphasis.")]
		[SerializeField] private ProsodyEmphasisSettings _emphasisSettings = new ProsodyEmphasisSettings();















		[Tooltip("Scales the brow motion separately for the upper, middle, and lower face, " +
		         "so you can ease it off in an area another system already drives.")]
		[SerializeField]
		private ChannelRegionProfile _prosodyRegionProfile = new ChannelRegionProfile
		{
			Mode          = CrossChannelMode.Additive,
			UpperAdditive = 1.0f,
			MidAdditive   = 1.0f,
			LowerAdditive = 1.0f,
		};






#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerProsodyFrame =
			new ProfilerMarker("PhonemeCue.Prosody.OnProsodyFrame");
		private static readonly ProfilerMarker s_MarkerHead =
			new ProfilerMarker("PhonemeCue.Prosody.UpdateHeadMotion");





		private static readonly ProfilerMarker s_MarkerBuildEmphasisConfig =
			new ProfilerMarker("PhonemeCue.Prosody.BuildEmphasisConfig");
		private static readonly ProfilerMarker s_MarkerEnsureMotion =
			new ProfilerMarker("PhonemeCue.Prosody.EnsureMotion");
#endif





		private FaceCueResolver _composer;
		private SpeakerContext _speakerContext;
		private SpeechDriver _speechDriver;
		private IBlendChannel _prosodyChannel;
		private ProsodyMotion _prosodyMotion;

		[NonSerialized] private SpeechSolveHost _prosodyHost;

		private Transform _prosodyHeadBone;
		private readonly List<EmphasisBeat> _emphasisBeats = new List<EmphasisBeat>();
		private readonly List<SettleEvent> _settleEvents = new List<SettleEvent>();
		private readonly List<QuestionPoseEvent> _questionEvents = new List<QuestionPoseEvent>();

		private readonly List<int> _emphasisNucleiScratch = new List<int>();
		private readonly List<int> _emphasisWindowScratch = new List<int>(8);
		private object _lastBrowBindingKey;
		private bool _initialized;

		[NonSerialized] private bool _speechLibraryOff;
		private bool _subscribedToClipEvents;
		private bool _subscribedToProsodyFrame;






		internal Transform HeadBone
		{
			get
			{
				WaitForSolve();
				return _prosodyMotion != null ? _prosodyHeadBone : null;
			}
		}



		internal DriveMode Mode => ResolveEffectiveDriveMode(SpeechDriver.DriveMode.CueDrive);

		/// <summary>
		/// Master switch for prosody head motion. Settable at runtime.
		/// </summary>
		public bool UseProsodyHead
		{
			get
			{
				CatchUpIfSetAside();
				return _useProsodyHeadDip || _useProsodyHeadTurn;
			}
			set {
				if (SetAsideUseProsodyHead(value)) return; _useProsodyHeadDip = value; _useProsodyHeadTurn = value; }
		}

		/// <summary>
		/// Master switch for prosody brow motion. Settable at runtime.
		/// </summary>
		public bool UseProsodyBrow
		{
			get
			{
				CatchUpIfSetAside();
				return _useProsodyBrow;
			}
			set
			{
				if (SetAsideUseProsodyBrow(value)) return;
				_useProsodyBrow = value;
			}
		}





		internal BrowMotionSource BrowSource
		{
			get
			{
				CatchUpIfSetAside();
				return _useProsodyBrow ? BrowMotionSource.Procedural : BrowMotionSource.Off;
			}
			set
			{
				if (SetAsideBrowSource(value)) return;
				_useProsodyBrow = value != BrowMotionSource.Off;
			}
		}







		internal ProsodyMotion ProsodyMotion => _prosodyMotion;



		internal ProsodyRigMapAsset ProsodyRigMapAsset
		{
			get
			{
				WaitForSolve();
				return _prosodyRigMap;
			}
		}


		internal ProsodyLibraryAsset ProsodyLibraryAsset => _prosodyLibrary;


		internal string[] ActiveRendererGroupIds
		{
			get
			{
				WaitForSolve();
				return _rendererGroupSelection?.ActiveIds ?? System.Array.Empty<string>();
			}
		}


		internal string[] SeenRendererGroupIds => _rendererGroupSelection?.SeenIds ?? System.Array.Empty<string>();



		private static bool HoldsRestDip(BrowRestDipMode mode) =>
			mode == BrowRestDipMode.WhileSpeaking || mode == BrowRestDipMode.Always;






		internal BrowMotionConfig BuildBrowConfig() => new BrowMotionConfig
		{
			Source         = (Solve.BrowMotionSource)(_useProsodyBrow ? BrowMotionSource.Procedural : BrowMotionSource.Off),
			DriveMode      = (Solve.ProsodyBrowDriveMode)_signalSettings._browDriveMode,
			BrowSource     = (Solve.ProsodyBrowSource)_signalSettings._browSource,
			EnergyResponse = (Solve.ProsodyEnergyResponse)_signalSettings._browEnergyResponse,
			RaiseAmount    = _signalSettings._browRaiseAmount,
			AnticipationMs = _signalSettings._browAnticipationMs,
			AttackMs       = _signalSettings._browAttackMs,
			DecayMs        = _signalSettings._browDecayMs,
			RestDip        = HoldsRestDip(_signalSettings._browRestDipMode) ? _signalSettings._browRestDip : 0f,
			RestDipAlways  = _signalSettings._browRestDipMode == BrowRestDipMode.Always,
			Rebound        = _signalSettings._browRestDipMode == BrowRestDipMode.Rebound ? _signalSettings._browReboundAmount : 0f,
			ThresholdHz    = _signalSettings._browF0ThresholdHz,
			SpanHz         = _signalSettings._browF0SpanHz,
			SmoothingSeconds = _signalSettings._browF0SmoothingMs / 1000f,
			EnergyThreshold = _signalSettings._browEnergyThreshold,
			EnergySpan   = _signalSettings._browEnergySpan,
			EnergyContrastWindowMs = _signalSettings._browEnergyContrastWindowMs,
			EnergyContrastSensitivity = _signalSettings._browEnergyContrastSensitivity,
			EnergyBlendMix = _signalSettings._browEnergyBlendMix,
			EnergyFollowMs = _signalSettings._browEnergyFollowMs,
		};







		internal HeadMotionConfig BuildHeadConfig() => BuildHeadConfig(1f, 1f);







		internal HeadMotionConfig BuildHeadConfig(ProsodySnapshot snapshot)
			=> BuildHeadConfig(snapshot.HeadPitchAmplitudeScale, snapshot.HeadYawAmplitudeScale);

		private HeadMotionConfig BuildHeadConfig(float ampPitch, float ampYaw)
		{
			float scale = ResolveProsodyHeadScale();
			return new HeadMotionConfig
			{
				UseHeadDip     = _useProsodyHeadDip,
				UseHeadTurn    = _useProsodyHeadTurn,
				PitchRange     = _signalSettings._headPitchRange * scale * ampPitch,
				YawRange       = _headTurnYawRange * scale * ampYaw,
				NodSmoothingSpeed = _signalSettings._headSmoothingSpeed,
				TurnSmoothingSpeed = _headTurnSmoothingSpeed,
				ValleyThreshold = _headTurnValleyThreshold,
				Frame          = BuildHeadFrameConfig(),
			};
		}



		internal EmphasisApplyConfig BuildEmphasisConfig()
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerBuildEmphasisConfig.Auto();
#endif
			float scale = ResolveProsodyHeadScale();
			return new EmphasisApplyConfig
			{
				HeadMaxDipDegrees = _emphasisSettings._headMaxDipDegrees * scale,
				HeadAttackSeconds = _emphasisSettings._headAttackMs / 1000f,
				HeadDecaySeconds = _emphasisSettings._headDecayMs / 1000f,
				SettleTargetDial = _emphasisSettings._settleTargetDial,
				BrowMaxRaise = _emphasisSettings._browMaxRaise,
				BrowLeadSeconds = _emphasisSettings._browLeadMs / 1000f,
				BrowAttackSeconds = _emphasisSettings._browAttackMs / 1000f,
				BrowDecaySeconds = _emphasisSettings._browDecayMs / 1000f,
				BrowRestDip = HoldsRestDip(_emphasisSettings._browRestDip),
				BrowRestDipAlways = _emphasisSettings._browRestDip == BrowRestDipMode.Always,
				BrowRebound = _emphasisSettings._browRestDip == BrowRestDipMode.Rebound ? _emphasisSettings._browReboundAmount : 0f,
				BrowRestDipAmount = _emphasisSettings._browRestDipAmount,
				BrowTopMotion = (Solve.BrowTopMotion)_emphasisSettings._browTopMotion,
				YawRange = _headTurnYawRange,
				YawSmoothingSpeed = _headTurnSmoothingSpeed,
				YawValleyThreshold = _headTurnValleyThreshold,
				UseHeadDip = _useProsodyHeadDip,
				UseHeadTurn = _useProsodyHeadTurn,
				HeadSpringFeel = _emphasisSettings._headSpringFeel,
				BrowSpringFeel = _emphasisSettings._browSpringFeel,
				HeadSpringSpeed = _emphasisSettings._headSpringSpeed,
				HeadSpringDamping = _emphasisSettings._headSpringDamping,
				BrowSpringSpeed = _emphasisSettings._browSpringSpeed,
				BrowSpringDamping = _emphasisSettings._browSpringDamping,
				UseQuestionHead = _emphasisSettings._useQuestionHead,
				QuestionChinLiftDegrees = _emphasisSettings._questionChinLiftDegrees * scale,
				QuestionHeadTiltDegrees = _emphasisSettings._questionHeadTiltDegrees * scale,
				QuestionRelease = (Solve.QuestionPoseRelease)_emphasisSettings._questionRelease,
				UseQuestionBrow = _emphasisSettings._useQuestionBrow,
				QuestionBrowRaise = _emphasisSettings._questionBrowRaise,
				QuestionBrowAsymmetric = _emphasisSettings._questionBrowAsymmetric,
				QuestionBrowAsymRaisedFactor = _emphasisSettings._questionBrowAsymRaisedFactor,
				QuestionBrowAsymOtherFactor = _emphasisSettings._questionBrowAsymOtherFactor,
				QuestionBrowRollCoordinate = _emphasisSettings._questionBrowRollCoordinate,
				UseWhFurrow = _emphasisSettings._useWhFurrow,
				WhFurrowMax = _emphasisSettings._whFurrowMax,
				WhFurrowSuppressionK = _emphasisSettings._whFurrowSuppressionK,
				Frame = BuildHeadFrameConfig(),
			};
		}





		private ProsodyHeadFrameConfig BuildHeadFrameConfig()
		{
			ResolveHeadFrameSource(out Vector3 capturedFwd, out Quaternion capturedRest);
			return new ProsodyHeadFrameConfig
			{
				UpWorld = ResolveProsodyHeadUp().ToSolve(),
				CharacterFwdWorld = ResolveProsodyCharacterForward().ToSolve(),
				Mode = (Solve.ProsodyHeadFrameMode)_headFrameMode,
				CapturedOpticalFwdLocal = capturedFwd.ToSolve(),
				CapturedRestLocalBind = capturedRest.ToSolve(),
				BasePoseSelected = _headFrameSource == ProsodyHeadFrameSource.BasePose,
			};
		}








		private ProsodyHeadFrameSource ResolveHeadFrameSource(
			out Vector3 fwdLocal, out Quaternion restLocal)
		{
			if (_headFrameSource != ProsodyHeadFrameSource.BasePose)
			{
				bool eyesFirst = _headFrameSource == ProsodyHeadFrameSource.Eyes;
				if (eyesFirst && TryEyesHeadFrame(out fwdLocal, out restLocal))
					return ProsodyHeadFrameSource.Eyes;
				if (TryCustomHeadFrame(out fwdLocal, out restLocal))
					return ProsodyHeadFrameSource.Custom;
				if (!eyesFirst && TryEyesHeadFrame(out fwdLocal, out restLocal))
					return ProsodyHeadFrameSource.Eyes;
			}

			fwdLocal = Vector3.zero;
			restLocal = Quaternion.identity;
			return ProsodyHeadFrameSource.BasePose;
		}







		internal ProsodyHeadFrameSource ResolvedHeadFrameForDisplay(out Vector3 fwdLocal)
			=> ResolveHeadFrameSource(out fwdLocal, out _);



		private bool TryEyesHeadFrame(out Vector3 fwdLocal, out Quaternion restLocal)
		{
			EyesDriver eyes = ResolveEyesDriver();
			if (eyes != null && eyes.HeadOpticalFwdLocal.sqrMagnitude > 1e-8f)
			{
				fwdLocal = eyes.HeadOpticalFwdLocal;
				restLocal = eyes.HeadRestLocal;
				return true;
			}

			fwdLocal = Vector3.zero;
			restLocal = Quaternion.identity;
			return false;
		}

		private bool TryCustomHeadFrame(out Vector3 fwdLocal, out Quaternion restLocal)
		{
			if (_headOpticalFwdLocal.sqrMagnitude > 1e-8f)
			{
				fwdLocal = _headOpticalFwdLocal;
				restLocal = _headRestLocalBind;
				return true;
			}

			fwdLocal = Vector3.zero;
			restLocal = Quaternion.identity;
			return false;
		}




		private Transform ProsodyCharacterFrame
		{
			get
			{
				if (_brain == null) LookUpBrain();
				return _brain != null ? _brain.CharacterFrame : OwnTransformNow();
			}
		}




		private Vector3 ResolveProsodyHeadUp()
		{
			if (_characterUpSource == CharacterUpSource.Custom && HeadUpReferenceThere)
				return ReadReferenceWorld(_headUpReference) * Vector3.up;

			if (_brain == null) LookUpBrain();
			return _brain != null ? _brain.CharacterUp : ReadReferenceWorld(ProsodyCharacterFrame) * Vector3.up;
		}




		internal CharacterUpSource ResolvedCharacterUpForDisplay(out bool assigned)
		{
			assigned = _characterUpSource == CharacterUpSource.Custom && _headUpReference != null;
			return assigned ? CharacterUpSource.Custom : CharacterUpSource.Brain;
		}


		private Vector3 ResolveProsodyCharacterForward() => ReadReferenceWorld(ProsodyCharacterFrame) * Vector3.forward;


		private Quaternion ReadReferenceWorld(Transform reference)
			=> _composer != null ? _composer.ReadBoneWorldRotation(reference) : RotationNow(reference);

		[MainThreadOnly]
		private static Quaternion RotationNow(Transform reference)
		{
			FaceCueMainThread.Require();
			return reference.rotation;
		}

		[MainThreadOnly]
		private Transform OwnTransformNow()
		{
			FaceCueMainThread.Require();
			return transform;
		}



		private bool _referencesHeld;
		private bool _headUpReferenceThereHeld;

		[MainThreadOnly]
		internal void CoordinatedFront()
		{
			FaceCueMainThread.Require();
			_headUpReferenceThereHeld = HeadUpReferenceThereNow();
			_referencesHeld = true;
		}

		internal void ReleaseFront() => _referencesHeld = false;

		private bool HeadUpReferenceThere => _referencesHeld ? _headUpReferenceThereHeld : HeadUpReferenceThereNow();

		[MainThreadOnly]
		private bool HeadUpReferenceThereNow()
		{
			FaceCueMainThread.Require();
			return _headUpReference != null;
		}








		internal void ResolveEmphasisBeats()
		{
			if (SetAsideResolveEmphasisBeats()) return;
			_emphasisBeats.Clear();
			_settleEvents.Clear();
			_questionEvents.Clear();
			var cueData = _speakerContext != null ? _speakerContext.PhonemeCues : null;
			if (cueData == null || _speechLibraryOff) return;
			ProsodyEmphasisBlock block = FillEmphasisBlock();
			EmphasisBeatResolver.Resolve(cueData.Cues, cueData.View.Prosody, block, _emphasisBeats,
				_emphasisNucleiScratch, _emphasisWindowScratch);
			SettleResolver.Resolve(cueData.View.IpuBoundaries, cueData.IpuHasBreath, block, _settleEvents);
			QuestionPoseResolver.Resolve(cueData.View.IpuBoundaries, cueData.IpuHasQuestion, block, _questionEvents);
		}



		private readonly ProsodyEmphasisBlock _emphasisBlock = new ProsodyEmphasisBlock();


		private ProsodyEmphasisBlock FillEmphasisBlock()
		{
			if (_emphasisSettings == null) return null;
			ProsodyEmphasisBlockFill.Fill(_emphasisSettings, _emphasisBlock);
			return _emphasisBlock;
		}



		private PhonemeCueData _lastResolvedBeatsCueData;





		private void EnsureEmphasisBeats()
		{
			var cueData = _speakerContext != null ? _speakerContext.PhonemeCues : null;
			if (ReferenceEquals(cueData, _lastResolvedBeatsCueData)) return;
			_lastResolvedBeatsCueData = cueData;
			ResolveEmphasisBeats();
		}





		private ProsodyPeak[] _activeAccentPeaks = System.Array.Empty<ProsodyPeak>();
		private int _activeAccentCount;

		private readonly List<ProsodyPeak> _accentPeakScratch = new List<ProsodyPeak>();


		private object _accentDetector;


		[NonSerialized] private SpeechSolveHost _accentHost;
		private ProsodyContourView _lastResolvedAccentProsody;
		private ProsodyAccentSource _lastResolvedAccentSource;
		private float _lastResolvedAccentProminence;
		private float _lastResolvedAccentSpacing;


		[MillefioriHandstroke(s_piaffeOrthodromeMainspring)] private const string MoyogiHalyardArchitraveEntrechat = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("LEVADE_DECKLE")] private sealed class MillefioriHandstroke : Attribute { public MillefioriHandstroke(string text) { _ = text; } }






		private ProsodyPeakRingBuffer _liveAccentBuffer;
		private ProsodyAccentSource _lastLiveAccentSource;
		private bool _liveAccentSourceSeeded;






		private ProsodyPeak[] ResolveFrameAccents(ProsodySnapshot snapshot, out int count)
		{
			if (snapshot.Prosody == null)
			{
				ProsodyPeak[] live = ResolveLiveAccents(snapshot);
				count = live.Length;
				return live;
			}
			EnsureActiveAccents(snapshot.Prosody);
			count = _activeAccentCount;
			return _activeAccentPeaks;
		}






		private ProsodyPeak[] ResolveLiveAccents(ProsodySnapshot snapshot)
		{
			if (_liveAccentBuffer == null) _liveAccentBuffer = new ProsodyPeakRingBuffer(capacity: 64);

			var floor = _speakerContext != null ? _speakerContext.AnalysisFloor : null;
			if (floor == null) return _liveAccentBuffer.Slice();

			var source = _signalSettings._browAccentSource;
			if (!_liveAccentSourceSeeded || source != _lastLiveAccentSource)
			{
				_liveAccentSourceSeeded = true;
				_lastLiveAccentSource = source;
				_liveAccentBuffer.Clear();
				floor.ResetAccentDetectors();
			}

			floor.ConfigureAccentDetection(source, _signalSettings);

			if (floor.IsServing)
			{
				floor.DrainAccentsInto(_liveAccentBuffer);
			}
			else
			{
				float value = source == ProsodyAccentSource.PitchAccents ? snapshot.LiveF0 : snapshot.Energy;
				if (floor.TryDetectAccentFrame(value, snapshot.AudioTime, out var peak))
					_liveAccentBuffer.Push(peak);
			}

			return _liveAccentBuffer.Slice();
		}




		private void ResetLiveAccentState()
		{
			if (_speakerContext != null && _speakerContext.HasAnalysisFloor)
				_speakerContext.AnalysisFloor.ResetAccentDetectors();
			_liveAccentBuffer?.Clear();
		}




		private void EnsureActiveAccents(ProsodyContourView prosody)
		{
			var source = _signalSettings._browAccentSource;
			float prominence = _signalSettings.PeakProminenceThreshold;
			float spacing = _signalSettings.PeakMinSpacingMs;

			if (ReferenceEquals(prosody, _lastResolvedAccentProsody)
			    && source == _lastResolvedAccentSource
			    && prominence == _lastResolvedAccentProminence
			    && spacing == _lastResolvedAccentSpacing)
				return;

			_lastResolvedAccentProsody = prosody;
			_lastResolvedAccentSource = source;
			_lastResolvedAccentProminence = prominence;
			_lastResolvedAccentSpacing = spacing;
			AccentPeakResolver.CollectActiveAccents(prosody, (Solve.ProsodyAccentSource)source, _signalSettings, _accentPeakScratch,
				_prosodyHost, ref _accentDetector);
			_activeAccentCount = _accentPeakScratch.Count;
			if (_activeAccentPeaks.Length < _activeAccentCount) _activeAccentPeaks = new ProsodyPeak[_activeAccentCount];
			_accentPeakScratch.CopyTo(_activeAccentPeaks);
		}






		internal void ResolveEmphasisBeatsFor(PhonemeCueData cueData, List<EmphasisBeat> outBeats) =>
			EmphasisBeatResolver.Resolve(cueData?.Cues, cueData?.View.Prosody, FillEmphasisBlock(), outBeats);






		internal void ResolveSettleEventsFor(PhonemeCueData cueData, List<SettleEvent> outEvents) =>
			SettleResolver.Resolve(cueData?.View.IpuBoundaries, cueData != null && cueData.IpuHasBreath, FillEmphasisBlock(),
				outEvents);





		internal void ResolveQuestionPoseEventsFor(PhonemeCueData cueData, List<QuestionPoseEvent> outEvents) =>
			QuestionPoseResolver.Resolve(cueData?.View.IpuBoundaries, cueData != null && cueData.IpuHasQuestion,
				FillEmphasisBlock(), outEvents);






		internal ProsodyPeak[] ResolveActiveAccentsFor(ProsodyData prosody) =>
			AccentPeakResolver.ResolveActiveAccents(prosody?.View, (Solve.ProsodyAccentSource)_signalSettings._browAccentSource,
				_signalSettings, AccentHost());

		[MainThreadOnly]
		private SpeechSolveHost AccentHost() => _accentHost ?? (_accentHost = SpeechSolveHost.ForProsody(null, null, null, null, -1));


		internal ProsodyAccentSource BrowAccentSource => _signalSettings._browAccentSource;





		private EyesDriver _eyesDriverCached;
		private bool _eyesDriverResolved;



		internal bool SetupPending
		{
			get
			{

				if (!DriverInitGate.IsInitialized(_initialized, _prosodyChannel) || !_subscribedToProsodyFrame) return false;
				if (_speechLibraryOff) return false;

				if (_speechDriver == null) return false;
				DriveMode mode = ResolveEffectiveDriveMode(_speechDriver.CurrentClipDriveMode);
				if (mode == DriveMode.None) return false;

				if (ProsodyMapResolvePending) return true;
				if (_prosodyMotion == null || !BuildCurrentBindingKey().Equals(_lastBrowBindingKey)) return true;


				return _prosodyMotion.HeadFrameFallbackPending && HeadChannelOn(mode) && !HasCapturedHeadFrame();
			}
		}


		private bool HeadChannelOn(DriveMode mode)
			=> _useProsodyHeadDip || _useProsodyHeadTurn || (mode == DriveMode.Emphasis && _emphasisSettings._useQuestionHead);


		private bool HasCapturedHeadFrame()
		{
			ResolveHeadFrameSource(out Vector3 fwdLocal, out _);
			return fwdLocal.sqrMagnitude > 1e-8f;
		}


		private EyesDriver ResolveEyesDriver()
		{
			if (!_eyesDriverResolved) LookUpEyesDriver();
			return _eyesDriverCached;
		}


		[MainThreadOnly]
		private void LookUpEyesDriver()
		{
			FaceCueMainThread.Require();
			_eyesDriverCached = GetComponent<EyesDriver>();
			_eyesDriverResolved = true;
		}

		[MainThreadOnly]
		private void LookUpBrain()
		{
			FaceCueMainThread.Require();
			_brain = GetComponent<FaceCueBrain>();
		}

		private float ResolveProsodyHeadScale()
		{
			EyesDriver eyes = ResolveEyesDriver();
			return eyes != null ? eyes.ProsodyAttenuatorScale : 1f;
		}




		private void OnProsodyHeadDeltaPushed(Quaternion worldDelta)
		{
			EyesDriver eyes = ResolveEyesDriver();
			if (eyes != null) eyes.RegisterProsodyHeadContribution(worldDelta);
		}





		internal event Action<Quaternion> HeadDeltaPushed;



		private Quaternion ForwardHeadPush()
		{
			if (!_prosodyMotion.TakeHeadPush(out SolveQuaternion solveDelta, out SolveQuaternion solveWorldDelta))
				return Quaternion.identity;
			Quaternion delta = solveDelta.ToUnity();
			Quaternion worldDelta = solveWorldDelta.ToUnity();
			_prosodyHost.PushHead(delta);
			OnProsodyHeadDeltaPushed(worldDelta);
			HeadDeltaPushed?.Invoke(worldDelta);
			return delta;
		}


		private void AfterSignalHeadStep()
		{
			Quaternion pushedDelta = ForwardHeadPush();
#if UNITY_EDITOR
			RecordHeadProbe(pushedDelta);
#endif
		}

#if UNITY_EDITOR

		private void RecordHeadProbe(Quaternion pushedDelta)
		{
			IProsodyHeadStepSource steps = ProsodyHeadProbeBridge.StepSource;
			if (steps == null || !steps.TakeStep(_prosodyMotion)) return;
			IProsodyHeadProbe probe = ProsodyHeadProbeBridge.Active;
			if (probe == null) return;
			var sample = new ProsodyHeadUpstreamSample { HeadBone = _prosodyHeadBone, PushedQuat = pushedDelta };
			steps.Fill(_prosodyMotion, ref sample);
			probe.RecordUpstream(in sample);
		}
#endif





		private void Awake() => EnsureInitialized();











		internal void EnsureInitialized()
		{
			if (DriverInitGate.IsInitialized(_initialized, _prosodyChannel)) return;
			InitializeDriver();
		}


		[MainThreadOnly]
		private void InitializeDriver()
		{
			FaceCueMainThread.Require();
			_speechLibraryOff = !SolveHandshakeGate.Matches;
			if (_speechLibraryOff) SolveHandshakeGate.ReportOnce(this);

			if (_composer == null)        _composer       = GetComponent<FaceCueResolver>();
			if (_speakerContext == null)  _speakerContext = GetComponent<SpeakerContext>();
			if (_speechDriver == null)    _speechDriver   = GetComponent<SpeechDriver>();





			_prosodyRegionProfile.Mode = CrossChannelMode.Additive;

			if (_prosodyChannel == null)
				_prosodyChannel = new BlendChannel(
					"prosody", () => _prosodyRegionProfile);






			if (_speakerContext != null)
			{
				_speakerContext.SubscribeUtteranceStartedIfMissing(OnSpeakerClipStarted);
				_speakerContext.SubscribeUtteranceEndedIfMissing(OnSpeakerClipStopped);
				_subscribedToClipEvents = true;
			}

			if (_speechDriver != null)
			{
				_speechDriver.SubscribeProsodyFrameEmittedIfMissing(OnProsodyFrame);
				_subscribedToProsodyFrame = true;
			}

			_initialized = true;
		}

		private void OnEnable() => EnsureInitialized();

		private void OnDisable()
		{
			if (_speakerContext != null && _subscribedToClipEvents)
			{
				_speakerContext.UtteranceStarted -= OnSpeakerClipStarted;
				_speakerContext.UtteranceEnded -= OnSpeakerClipStopped;
				_subscribedToClipEvents = false;
			}

			if (_speechDriver != null && _subscribedToProsodyFrame)
			{
				_speechDriver.ProsodyFrameEmittedInPass -= OnProsodyFrame;
				_speechDriver.SetProsodyEnergyDemand(false);
				_speechDriver.SetProsodyF0Demand(false);
				_subscribedToProsodyFrame = false;
			}

			if (_composer != null && _prosodyChannel != null)
				_composer.ClearChannel(_prosodyChannel);

			_prosodyMotion?.ResetState();
			ResetLiveAccentState();
			_prosodyMotion = null;
			_prosodyHost = null;
			_lastBrowBindingKey = null;



			_initialized = false;
		}




		internal void ResetForSweep()
		{
			if (_composer != null && _prosodyChannel != null)
				_composer.ClearChannel(_prosodyChannel);
			_prosodyMotion?.ResetState();
			ResetLiveAccentState();
		}

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerClipStarted =
			new ProfilerMarker("PhonemeCue.Prosody.ClipStarted");
#endif

		private void OnSpeakerClipStarted(SpeakerContext ctx)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerClipStarted.Auto();
#endif



			EnsureProsodyMotion();
			_prosodyMotion?.ResetMissingProsodyWarning();
			_prosodyMotion?.ResetBrowEnvelope();
			_prosodyMotion?.ResetEmphasisSprings();
			ResolveEmphasisBeats();
		}










		private bool _drainActive;
		private float _drainAnchorT;
		private float _drainElapsed;
		private float _drainMaxBellEnd;
		private ProsodyContourView _drainProsody;
		private string _drainClipId;
		private SpeechDriver.DriveMode _drainSourceMode;
		private ProsodyPeak[] _drainAccents = System.Array.Empty<ProsodyPeak>();

		[MillefioriHandstroke(nameof(glissadeMesonRigel))] private const string s_piaffeOrthodromeMainspring = "It travels only inside your own product, never as a copy to share or sell.";
		private ProsodyPeak[] _drainAccentScratch = System.Array.Empty<ProsodyPeak>();
		private readonly List<EmphasisBeat> _drainBeats = new List<EmphasisBeat>();
		private readonly List<SettleEvent> _drainSettles = new List<SettleEvent>();
		private readonly List<QuestionPoseEvent> _drainQuestions = new List<QuestionPoseEvent>();
		private bool _hasLastPlaying;
		private ProsodySnapshot _lastPlayingSnapshot;
		private float _lastConsumedT;
		private bool _hasLastConsumedT;


		private const float DrainMaxSeconds = 3f;
		private const float DrainQuiescentEpsilon = 0.01f;

		private void OnSpeakerClipStopped(SpeakerContext ctx)
		{



			if (_hasLastPlaying && _prosodyMotion != null && _driveMode != DriveMode.None)
				ArmDrain();
			else if (_prosodyMotion != null)



				_prosodyHost.ReleaseHeadClaim();
			else if (_composer != null && _prosodyChannel != null)
				_composer.ClearChannel(_prosodyChannel);

			ResetLiveAccentState();
		}

		private void ArmDrain()
		{
			var last = _lastPlayingSnapshot;
			_drainActive = true;
			_drainAnchorT = last.AudioTime;
			_drainElapsed = 0f;
			_drainProsody = last.Prosody;
			_drainClipId = last.ClipId;
			_drainSourceMode = (SpeechDriver.DriveMode)last.SourceMode;





			_drainMaxBellEnd = _drainAnchorT;
			_drainAccents = System.Array.Empty<ProsodyPeak>();
			_drainBeats.Clear();
			_drainSettles.Clear();
			_drainQuestions.Clear();

			if (_driveMode == DriveMode.Emphasis)
			{
				var cfg = BuildEmphasisConfig();

				for (int i = 0; i < _emphasisBeats.Count; i++)
				{
					var beat = _emphasisBeats[i];
					float bottom = beat.AnchorTime - beat.HeadLeadSeconds;
					float onset = Mathf.Min(bottom - cfg.HeadAttackSeconds,
						beat.AnchorTime - cfg.BrowLeadSeconds - cfg.BrowAttackSeconds);
					if (onset > _drainAnchorT) continue;
					_drainBeats.Add(beat);
					float browTopEnd = beat.AnchorTime - cfg.BrowLeadSeconds + beat.BrowTopSeconds;
					float end = Mathf.Max(bottom + cfg.HeadDecaySeconds,
						browTopEnd + cfg.BrowDecaySeconds + beat.BrowFallExtraSeconds);
					if (cfg.BrowRebound > 0f)
						end = Mathf.Max(end, ProsodyMotion.ReboundEnd(ProsodyMotion.ReboundPeak(beat, cfg.BrowLeadSeconds),
							cfg.BrowDecaySeconds));
					if (end > _drainMaxBellEnd) _drainMaxBellEnd = end;
				}

				for (int i = 0; i < _settleEvents.Count; i++)
					if (_settleEvents[i].EaseStartTime <= _drainAnchorT) _drainSettles.Add(_settleEvents[i]);

				for (int i = 0; i < _questionEvents.Count; i++)
				{
					var q = _questionEvents[i];
					if (q.EaseStartTime > _drainAnchorT) continue;
					_drainQuestions.Add(q);

					if (q.ReleaseEndTime > _drainMaxBellEnd) _drainMaxBellEnd = q.ReleaseEndTime;
				}
			}

			if (_driveMode == DriveMode.Signal && _useProsodyBrow && last.Prosody != null)
			{
				var cfg = BuildBrowConfig();
				var all = ResolveFrameAccents(last, out int allCount);
				float anticipation = cfg.AnticipationMs / 1000f;
				float attack = cfg.AttackMs / 1000f;
				float decay = cfg.DecayMs / 1000f;

				int kept = 0;
				for (int i = 0; i < allCount; i++)
					if (all[i].Time - anticipation <= _drainAnchorT) kept++;



				if (kept > 0)
				{
					if (_drainAccentScratch.Length < kept)
						_drainAccentScratch = new ProsodyPeak[kept];
					int w = 0;
					for (int i = 0; i < allCount; i++)
					{
						if (all[i].Time - anticipation > _drainAnchorT) continue;
						_drainAccentScratch[w++] = all[i];
						float bellEnd = cfg.Rebound > 0f
							? ProsodyMotion.ReboundEnd(all[i].Time - anticipation + attack, decay)
							: all[i].Time - anticipation + attack + decay;
						if (bellEnd > _drainMaxBellEnd) _drainMaxBellEnd = bellEnd;
					}
					for (int i = w; i < _drainAccentScratch.Length; i++)
						_drainAccentScratch[i] = default;
					_drainAccents = _drainAccentScratch;
				}
			}
		}





		private void RunDrainFrame(ProsodySnapshot idle)
		{
			bool stepped = idle.WallStepDt > 0f;
			int advances = stepped ? idle.WallSteps : 1;
			if (stepped && advances == 0 && CoordinatedRestUnstepped) return;
			float stepDt = stepped ? idle.WallStepDt : idle.DeltaTime;
			int iterations = Mathf.Max(1, advances);

			var map = ResolveWallStepMap(stepped, advances);
			for (int i = 0; i < iterations; i++)
			{
				bool final = map == null ? i == iterations - 1 : map.IsBucketFinal(i);
				float dt = i < advances ? stepDt : 0f;
				_drainElapsed += dt;
				float t = _drainAnchorT + _drainElapsed;
				float energy = _drainProsody != null ? _drainProsody.SampleSmoothedEnergy(t) : 0f;
				var sub = new ProsodySnapshot(t, dt, true, _drainProsody != null, _drainClipId,
					(int)_drainSourceMode, energy, _drainProsody, wallDtCap: idle.WallDtCap);
				if (map != null && _composer != null) map.StampStep(_composer, i);
				ApplyOneStep(sub, _drainAccents, _drainAccents.Length, final, drain: true);
			}
			if (map != null && _composer != null) map.StampFrame(_composer);

			_lastConsumedT = _drainAnchorT + _drainElapsed;

			bool bellsDone = _drainAnchorT + _drainElapsed > _drainMaxBellEnd;
			if (_drainElapsed >= DrainMaxSeconds ||
				(bellsDone && _prosodyMotion.IsVisuallyQuiescent(DrainQuiescentEpsilon)))
				EndDrain(cancelled: false);
		}




		private void EndDrain(bool cancelled)
		{
			_drainActive = false;
			_drainProsody = null;
			_drainAccents = System.Array.Empty<ProsodyPeak>();
			_drainBeats.Clear();
			_drainSettles.Clear();
			_drainQuestions.Clear();
			if (cancelled && _composer != null && _prosodyChannel != null)
				_composer.ClearChannel(_prosodyChannel);
		}






		internal bool DrainActiveForHarness => _drainActive;



		internal ProsodyMotion MotionForHarness => _prosodyMotion;





		internal void TestConsumeProsodyFrame(ProsodySnapshot snapshot) => OnProsodyFrame(snapshot);


		internal void TestNotifyClipStopped() => OnSpeakerClipStopped(null);



		internal (ProsodyBakedSelection baked, ProsodyLiveSelection live) SelectionForHarness
		{
			get => (_bakedProsodySelection, _liveProsodySelection);
			set { _bakedProsodySelection = value.baked; _liveProsodySelection = value.live; }
		}




		internal ProsodyEmphasisSettings EmphasisSettingsForHarness => _emphasisSettings;






		internal void ForceEmphasisEventsForHarness(EmphasisBeat[] beats,
			SettleEvent[] settles, QuestionPoseEvent[] questions)
		{
			_emphasisBeats.Clear();
			_settleEvents.Clear();
			_questionEvents.Clear();
			if (beats != null) _emphasisBeats.AddRange(beats);
			if (settles != null) _settleEvents.AddRange(settles);
			if (questions != null) _questionEvents.AddRange(questions);
			_lastResolvedBeatsCueData = _speakerContext != null ? _speakerContext.PhonemeCues : null;
		}








		private struct BrowBindingKey : IEquatable<BrowBindingKey>
		{
			public RigMapAsset RigMap;
			public int RendererGroupHash;

			public bool Equals(BrowBindingKey other) =>
				RigMap == other.RigMap &&
				RendererGroupHash == other.RendererGroupHash;

			public override bool Equals(object obj) => obj is BrowBindingKey o && Equals(o);
			public override int GetHashCode() => 0;
		}

		private BrowBindingKey BuildCurrentBindingKey()
		{

			int hash = 17;
			hash = HashIds(hash, _rendererGroupSelection?.ActiveIds);
			hash = HashIds(hash, _rendererGroupSelection?.SeenIds);
			return new BrowBindingKey
			{
				RigMap = _prosodyRigMap,
				RendererGroupHash = hash,
			};
		}

		private static int HashIds(int hash, string[] ids)
		{
			if (ids == null) return hash;
			for (int i = 0; i < ids.Length; i++)
				hash = (hash * 31) + (ids[i]?.GetHashCode() ?? 0);
			return hash;
		}




		private Dictionary<string, ResolvedTarget[]> ResolveBrowTargets()
		{
			var targets = new Dictionary<string, ResolvedTarget[]>(StringComparer.Ordinal);

			var resolved = LoadAndResolveProsodyRigMap();
			if (resolved == null) return targets;

			foreach (var recipe in resolved.Recipes)
			{
				targets[recipe.Name] = recipe.AllTargets;


				if (string.Equals(recipe.Name, ShapeRaiseName, StringComparison.Ordinal))
					AddPerSideRaiseTargets(recipe, targets);
			}

			return targets;
		}

		private const string ShapeRaiseName = "raise";





		private static void AddPerSideRaiseTargets(ResolvedRecipe raise, Dictionary<string, ResolvedTarget[]> targets)
		{
			var left = new List<ResolvedTarget>();
			var right = new List<ResolvedTarget>();

			foreach (var bind in raise.AllBinds)
			{
				left.AddRange(bind.LeftTargets);
				right.AddRange(bind.RightTargets);

				char side = LabelSide(bind.ShapeName);
				if (side == 'L') left.AddRange(bind.UnifiedTargets);
				else if (side == 'R') right.AddRange(bind.UnifiedTargets);
			}

			if (left.Count > 0 && right.Count > 0)
			{
				targets[ProsodyMotion.ShapeRaiseLeft] = left.ToArray();
				targets[ProsodyMotion.ShapeRaiseRight] = right.ToArray();
			}
		}



		private static char LabelSide(string label)
		{
			if (string.IsNullOrEmpty(label)) return '\0';
			char last = char.ToUpperInvariant(label[label.Length - 1]);
			return last == 'L' || last == 'R' ? last : '\0';
		}





		private void EnsureProsodyMotion()
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerEnsureMotion.Auto();
#endif
			EnsureInitialized();
			if (_speechLibraryOff) return;
			EnsureProsodyMapCurrent();

			var key = BuildCurrentBindingKey();
			if (_prosodyMotion != null && key.Equals(_lastBrowBindingKey))
				return;
			BuildProsodyMotion(key);
		}



		[MainThreadOnly]
		private void BuildProsodyMotion(BrowBindingKey key)
		{
			FaceCueMainThread.Require();
			var browTargets = ResolveBrowTargets();

			ResolveEyesDriver();

			GameObject smrRoot = ResolveSmrRoot();
			Transform headBoneOverride = BrainHeadBone;

			if (_composer != null)
				foreach (var bound in browTargets) _composer.RegisterRenderers(bound.Value);
			Transform headBone = FindHeadBone(smrRoot, headBoneOverride);


			int headBoneIndex = _composer != null ? _composer.BoneIndexOf(headBone, false) : -1;

			_prosodyHeadBone = headBone;
			_prosodyHost = SpeechSolveHost.ForProsody(this, _composer, _prosodyChannel, headBone, headBoneIndex);
			_prosodyMotion = new ProsodyMotion(
				BrowTargetsByRendererId(browTargets),
				_prosodyHost);
			_lastBrowBindingKey = key;
		}



		private Transform FindHeadBone(GameObject smrRoot, Transform headBoneOverride)
		{
			if (headBoneOverride != null)
			{
				if (_verbose)
					Debug.Log("[Prosody] Head bone (override): " + headBoneOverride.name, this);
				return headBoneOverride;
			}

			var root = smrRoot != null ? smrRoot : gameObject;

			Transform head = ProsodyHeadFrameRig.DetectHeadBone(root);

			if (head != null)
			{
				if (_verbose)
					Debug.Log("[Prosody] Head bone found: " + head.name, this);
			}
			else if (_verbose)
			{
				Debug.LogWarning("[Prosody] Could not find head bone for prosody head motion.", this);
			}
			return head;
		}




		private static Dictionary<string, ProsodyBrowTarget[]> BrowTargetsByRendererId(
			Dictionary<string, ResolvedTarget[]> resolved)
		{
			var byShape = new Dictionary<string, ProsodyBrowTarget[]>(StringComparer.Ordinal);
			foreach (var shape in resolved)
			{
				ResolvedTarget[] targets = shape.Value;
				if (targets == null)
				{
					byShape[shape.Key] = null;
					continue;
				}
				var handles = new ProsodyBrowTarget[targets.Length];
				for (int i = 0; i < targets.Length; i++)
				{
					handles[i] = new ProsodyBrowTarget
					{
						Smr = targets[i].Smr is null ? 0 : targets[i].Smr.GetHashCode(),
						BlendIndex = targets[i].BlendIndex,
						Weight = targets[i].Weight,
						Region = targets[i].Region,
					};
				}
				byShape[shape.Key] = handles;
			}
			return byShape;
		}




		private GameObject ResolveSmrRoot()
		{
			if (_brain == null) LookUpBrain();
			if (_brain != null && _brain.CharacterRoot != null) return _brain.CharacterRoot;
			if (_speechDriver != null && _speechDriver.SmrRoot != null)
				return _speechDriver.SmrRoot;
			return gameObject;
		}




		private Transform BrainHeadBone
		{
			get
			{
				if (_brain == null) LookUpBrain();
				return _brain != null ? _brain.HeadBone : null;
			}
		}












		internal void RecaptureHeadFrame()
		{
			if (SetAsideRecaptureHeadFrame()) return;
			EnsureInitialized();

			Transform head = BrainHeadBone != null
				? BrainHeadBone
				: ProsodyHeadFrameRig.DetectHeadBone(ResolveSmrRoot());
			if (head == null)
			{
				FaceCueConsole.Warning(
					"Head Frame Not Recaptured on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"Recapturing the head frame reads the head bone's pose, and the brain has no Head Bone and none " +
					"could be found, so nothing was recaptured. Assign the brain's Head Bone.",
					this);
				return;
			}

			EyesDriver eyes = ResolveEyesDriver();
			Quaternion restLocal = ProsodyHeadFrameRig.ResolveRestForCapture(head, eyes != null ? eyes.RestPoseSource : null);
			Quaternion parentWorld = head.parent != null ? head.parent.rotation : Quaternion.identity;
			_headRestLocalBind = restLocal;
			_headOpticalFwdLocal = ProsodyHeadFrameMath.CaptureOpticalFwdLocal(
				(parentWorld * restLocal).ToSolve(), ResolveProsodyCharacterForward().ToSolve()).ToUnity();

			if (_verbose)
				Debug.Log("[Prosody] Head frame recaptured on " + head.name +
				          " (opticalFwd=" + _headOpticalFwdLocal + ").", this);
		}












		internal const bool LiveF0Implemented = true;








		internal static bool IsLiveSpeechMode(SpeechDriver.DriveMode speechMode) =>
			speechMode == SpeechDriver.DriveMode.AmplitudeDrive ||
			speechMode == SpeechDriver.DriveMode.VisemeStreamDrive;











		internal static DriveMode ResolveEffectiveDriveMode(SpeechDriver.DriveMode speechMode,
			ProsodyBakedSelection baked, ProsodyLiveSelection live)
		{
			if (IsLiveSpeechMode(speechMode))
				return live == ProsodyLiveSelection.LiveSignal ? DriveMode.Signal : DriveMode.None;

			switch (speechMode)
			{
				case SpeechDriver.DriveMode.CueDrive:
				case SpeechDriver.DriveMode.NeuralDrive:
					switch (baked)
					{
						case ProsodyBakedSelection.BakedSignal: return DriveMode.Signal;
						case ProsodyBakedSelection.Emphasis:    return DriveMode.Emphasis;
						default:                                return DriveMode.None;
					}
				default:
					return DriveMode.None;
			}
		}


		private DriveMode ResolveEffectiveDriveMode(SpeechDriver.DriveMode speechMode) =>
			ResolveEffectiveDriveMode(speechMode, _bakedProsodySelection, _liveProsodySelection);







		private void PushExtractionDemand(bool liveSpeech)
		{
			if (_speechDriver == null) return;
			_speechDriver.SetProsodyEnergyDemand(_driveMode != DriveMode.None);
			_speechDriver.SetProsodyF0Demand(
				liveSpeech && _driveMode == DriveMode.Signal && _useProsodyBrow && LivePitchSourceSelected());
		}




		private bool LivePitchSourceSelected()
		{
			return _signalSettings._browDriveMode == ProsodyBrowDriveMode.Peak
				? _signalSettings._browAccentSource == ProsodyAccentSource.PitchAccents
				: _signalSettings._browSource == ProsodyBrowSource.Pitch;
		}







		internal bool CoordinatedMasked { get; set; }



		[MillefioriHandstroke(eyassBotrytisHandstroke)] private const string glissadeMesonRigel = "Do not decompile or recover source from the binaries included here.";





		internal bool CoordinatedRestUnstepped { get; set; }






		internal FaceCueBrain.CoordinatedWallStepMap CoordinatedWallStepMap { get; set; }



		private FaceCueBrain.CoordinatedWallStepMap ResolveWallStepMap(bool stepped, int advances)
		{
			var map = CoordinatedWallStepMap;
			return stepped && advances > 0 && map != null && map.Steps == advances ? map : null;
		}







		private void OnProsodyFrame(ProsodySnapshot snapshot)
		{
			if (CoordinatedMasked) return;

#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerProsodyFrame.Auto();
#endif

			_driveMode = ResolveEffectiveDriveMode((SpeechDriver.DriveMode)snapshot.SourceMode);
			PushExtractionDemand(IsLiveSpeechMode((SpeechDriver.DriveMode)snapshot.SourceMode));




			if (_prevDriveModeForClaimRelease != DriveMode.None && _driveMode == DriveMode.None
				&& _prosodyMotion != null)
				_prosodyHost.ReleaseHeadClaim();
			_prevDriveModeForClaimRelease = _driveMode;

			if (_driveMode == DriveMode.None) return;

			EnsureProsodyMotion();
			if (_prosodyMotion == null) return;

			SyncLiveFloorRef();

			if (snapshot.IsPlaying)
			{


				if (_drainActive) EndDrain(cancelled: true);
				_lastPlayingSnapshot = snapshot;
				_hasLastPlaying = true;
				RunProsodyFrame(snapshot);
				return;
			}

			if (_drainActive)
			{
				RunDrainFrame(snapshot);
				return;
			}

			RunProsodyFrame(snapshot);
		}






		private void SyncLiveFloorRef()
		{
			LiveAnalysisFloor floor = null;
			if (_speakerContext != null && _speakerContext.HasAnalysisFloor)
			{
				var candidate = _speakerContext.AnalysisFloor;
				if (candidate.IsServing) floor = candidate;
			}
			_prosodyHost.LiveFloor = floor;
			_prosodyMotion.LiveFloorServing = floor != null;
			_prosodyMotion.LiveFloorIsMicLeg = floor != null && _speakerContext.IsMicBacked;
		}






		private void RunProsodyFrame(ProsodySnapshot snapshot)
		{
			bool stepped = snapshot.WallStepDt > 0f;
			int advances = stepped ? snapshot.WallSteps : 1;
			if (stepped && advances == 0 && CoordinatedRestUnstepped) return;
			float stepDt = stepped ? snapshot.WallStepDt : snapshot.DeltaTime;
			int iterations = Mathf.Max(1, advances);



			float fromT = _hasLastConsumedT && snapshot.AudioTime >= _lastConsumedT
				? _lastConsumedT
				: snapshot.AudioTime;

			int accentCount = 0;
			ProsodyPeak[] accents = _driveMode == DriveMode.Signal ? ResolveFrameAccents(snapshot, out accentCount) : null;




			var subStepFloor = _prosodyMotion.LiveFloorIsMicLeg ? null : _prosodyHost.LiveFloor;

			var map = ResolveWallStepMap(stepped, advances);
			for (int i = 0; i < iterations; i++)
			{

				bool final = map == null ? i == iterations - 1 : map.IsBucketFinal(i);

				float dt = i < advances ? stepDt : 0f;
				float t = Mathf.Lerp(fromT, snapshot.AudioTime, (float)(i + 1) / iterations);
				if (map != null && _composer != null) map.StampStep(_composer, i);
				ApplyOneStep(BuildSubStepSnapshot(snapshot, t, dt, subStepFloor), accents, accentCount, final, drain: false);
			}
			if (map != null && _composer != null) map.StampFrame(_composer);

			_lastConsumedT = snapshot.AudioTime;
			_hasLastConsumedT = true;
		}





		private static ProsodySnapshot BuildSubStepSnapshot(in ProsodySnapshot frame, float t, float dt,
			LiveAnalysisFloor liveFloor)
		{
			float energy;
			if (frame.Prosody != null) energy = frame.Prosody.SampleSmoothedEnergy(t);
			else if (liveFloor != null) energy = liveFloor.EnergyAtTime(t);
			else energy = frame.Energy;
			return new ProsodySnapshot(t, dt, frame.IsPlaying, frame.HasProsodyData, frame.ClipId,
				frame.SourceMode, energy, frame.Prosody,
				frame.HeadPitchAmplitudeScale, frame.HeadYawAmplitudeScale, frame.LiveF0,
				wallDtCap: frame.WallDtCap);
		}




		private void ApplyOneStep(in ProsodySnapshot sub, ProsodyPeak[] accents, int accentCount, bool final, bool drain)
		{






			var headSub = drain
				? new ProsodySnapshot(sub.AudioTime, sub.DeltaTime, false, sub.HasProsodyData,
					sub.ClipId, sub.SourceMode, sub.Energy, sub.Prosody,
					sub.HeadPitchAmplitudeScale, sub.HeadYawAmplitudeScale, sub.LiveF0,
					wallDtCap: sub.WallDtCap)
				: sub;

			_prosodyMotion.SetComposerWriteSuppression(!final);
			try
			{

				_prosodyMotion.StepRestDip(sub.IsPlaying && !drain, sub.DeltaTime);
				_prosodyMotion.WarnWhenNothingToFollow(sub, _driveMode == DriveMode.Emphasis, _useProsodyBrow,
					_useProsodyHeadDip, _useProsodyHeadTurn, drain);

				if (_driveMode == DriveMode.Emphasis)
				{




					IReadOnlyList<EmphasisBeat> beats = drain ? _drainBeats : _emphasisBeats;
					IReadOnlyList<SettleEvent> settles = drain ? _drainSettles : _settleEvents;
					IReadOnlyList<QuestionPoseEvent> questions = drain ? _drainQuestions : _questionEvents;
					var emphasisCfg = BuildEmphasisConfig();
					if (_useProsodyBrow)
						_prosodyMotion.ApplyEmphasisBrow(beats, questions, emphasisCfg, sub);
					if (_useProsodyHeadDip || _useProsodyHeadTurn || _emphasisSettings._useQuestionHead)
					{
#if FACECUE_PROFILERMARKERS
						using (s_MarkerHead.Auto())
#endif
						{
							_prosodyMotion.UpdateEmphasisHead(beats, settles, questions,
								emphasisCfg, headSub, _prosodyHost.ReadHeadPose(final), headSub.WallDtCap);
							ForwardHeadPush();
						}
					}
					return;
				}

				_prosodyMotion.ApplyBrowMotion(BuildBrowConfig(), sub, accents, accentCount);

#if FACECUE_PROFILERMARKERS
				using (s_MarkerHead.Auto())
#endif
				{


					_prosodyMotion.UpdateHeadMotion(BuildHeadConfig(headSub), headSub, _prosodyHost.ReadHeadPose(final),
						headSub.WallDtCap);
					AfterSignalHeadStep();
				}
			}
			finally
			{
				_prosodyMotion.SetComposerWriteSuppression(false);
			}
		}






		internal void ManualBrowApplyTick(float audioTime)
		{
			EnsureInitialized();
			if (_speechDriver == null) return;
			_driveMode = ResolveEffectiveDriveMode(_speechDriver.CurrentClipDriveMode);
			if (_driveMode == DriveMode.None) return;
			EnsureProsodyMotion();
			if (_prosodyMotion == null) return;

			SyncLiveFloorRef();

			var snapshot = _speechDriver.BuildProsodySnapshotForHarness(audioTime);
			_prosodyMotion.StepRestDip(snapshot.IsPlaying, snapshot.DeltaTime);
			if (_driveMode == DriveMode.Emphasis)
			{
				if (_useProsodyBrow)
				{
					EnsureEmphasisBeats();
					_prosodyMotion.ApplyEmphasisBrow(_emphasisBeats, _questionEvents, BuildEmphasisConfig(), snapshot);
				}
			}
			else
			{
				ProsodyPeak[] accents = ResolveFrameAccents(snapshot, out int accentCount);
				_prosodyMotion.ApplyBrowMotion(BuildBrowConfig(), snapshot, accents, accentCount);
			}
		}








		internal void ManualHeadMotionTick(bool resolveAfter = true)
		{
			EnsureInitialized();
			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try { TickHeadMotionOnce(resolveAfter); }
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}

		private void TickHeadMotionOnce(bool resolveAfter)
		{
			if (_speechDriver == null) return;
			EnsureProsodyMotion();
			_driveMode = ResolveEffectiveDriveMode(_speechDriver.CurrentClipDriveMode);
			if (_prosodyMotion != null && _driveMode != DriveMode.None)
			{
				SyncLiveFloorRef();
				float audioTime = _speakerContext != null ? _speakerContext.SoundTime : 0f;
				var snapshot = _speechDriver.BuildProsodySnapshotForHarness(audioTime);
#if FACECUE_PROFILERMARKERS
				using (s_MarkerHead.Auto())
#endif
				{
					if (_driveMode == DriveMode.Emphasis)
					{
						if (_useProsodyHeadDip || _useProsodyHeadTurn || _emphasisSettings._useQuestionHead)
						{
							EnsureEmphasisBeats();
							_prosodyMotion.UpdateEmphasisHead(_emphasisBeats, _settleEvents, _questionEvents,
								BuildEmphasisConfig(), snapshot, _prosodyHost.ReadHeadPose(true), snapshot.DeltaTime);
							ForwardHeadPush();
						}
					}
					else
					{
						_prosodyMotion.UpdateHeadMotion(BuildHeadConfig(snapshot), snapshot, _prosodyHost.ReadHeadPose(true));
						AfterSignalHeadStep();
					}
				}
			}
			if (resolveAfter) _composer?.ManualResolve();
		}





		internal ProsodySignalSettings SignalSettingsForHarness => _signalSettings;





		internal void ResetForHarness()
		{
			EnsureInitialized();
			if (_composer != null && _prosodyChannel != null)
				_composer.ClearChannel(_prosodyChannel);
			_prosodyMotion?.ResetState();
		}










		internal void OnRendererSelectionChanged()
		{
			WaitForSolve();

			_lastBrowBindingKey = null;
		}







		internal void OnProsodyRigMapChanged()
		{
			WaitForSolve();
			_lastBrowBindingKey = null;
		}

		private int _lastResolvedProsodyVersion;
		[NonSerialized] private int _lastResolvedProsodyShapes;




		private bool ProsodyMapResolvePending
			=> _prosodyRigMap != null && (_prosodyRigMap.ContentVersion != _lastResolvedProsodyVersion
			                              || (_brain != null ? _brain.RendererShapesVersion : 0) != _lastResolvedProsodyShapes);

		private void EnsureProsodyMapCurrent()
		{
			if (_prosodyRigMap == null) return;
			int version = _prosodyRigMap.ContentVersion;
			int shapes = _brain != null ? _brain.RendererShapesVersion : 0;
			if (version == _lastResolvedProsodyVersion && shapes == _lastResolvedProsodyShapes) return;
			_lastResolvedProsodyVersion = version;
			_lastResolvedProsodyShapes = shapes;
			OnProsodyRigMapChanged();
		}
	}
}
