// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{



	public partial class SpeechDriver
	{




		[SerializeField]
		private SpeechCueSettings _speechCueSettings = new SpeechCueSettings();




		private readonly SpeechSettingsBlock _settingsBlock = new SpeechSettingsBlock();



		[System.NonSerialized] private readonly SolveStepInputs _stepInputs = new SolveStepInputs();



		private SpeechSettingsBlock FillSettingsBlock()
		{
			_stepInputs.Now = _timeProvider.Now;
			_stepInputs.DeltaTime = _timeProvider.DeltaTime;
			_stepInputs.IsRealtime = _timeProvider.IsRealtime;
			_stepInputs.PrepareYielded = _prepareYielded;
			if (_speechCueSettings == null) return null;
			SpeechSettingsBlockFill.Fill(_speechCueSettings, _settingsBlock);

			_solveHost?.SetAmplitudeAnalysis(_speechCueSettings);
			return _settingsBlock;
		}

		/// <summary>The speech settings used when Speech Mode is Baked Phoneme.</summary>
		public SpeechCueSettings Settings
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings;
			}
		}

		/// <summary>
		/// The delivery style this character carries, or null when none was applied.
		/// </summary>
		/// <remarks>
		/// Resolved from a stored key rather than an object reference, so a style costs one string on the
		/// character and nothing at load time. Returns null rather than a neutral fallback when the key
		/// names no built-in entry, so an unresolved style reads as unresolved.
		/// </remarks>
		/// <seealso cref="ApplyDeliveryProfile(DeliveryProfile, bool)"/>
		public DeliveryProfile DeliveryProfile
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings.DeliveryProfile;
			}
		}

		/// <summary>
		/// Applies one of the shipped delivery styles to this character.
		/// </summary>
		/// <param name="style">Which shipped style to apply.</param>
		/// <param name="immediately">True to bring the style into the line playing now, as <see cref="RefreshSettings"/> does. False lets the settings that wait for a line take effect at the next line.</param>
		/// <remarks>
		/// The overload to reach for. The compiler checks the choice and your editor offers the set,
		/// where the string overload accepts any text and only fails when it runs.
		/// </remarks>
		/// <example>
		/// <code>
		/// brain.Speech.ApplyDeliveryProfile(DeliveryProfileKey.Intimate);
		/// </code>
		/// </example>
		/// <seealso cref="ApplyDeliveryProfile(DeliveryProfile, bool)"/>
		public void ApplyDeliveryProfile(DeliveryProfileKey style, bool immediately = false)

		{
			if (SetAsideApplyDeliveryProfile(style, immediately)) return;
			ApplyDeliveryProfile(DeliveryProfileLibrary.Find(style), immediately);
		}

		/// <summary>
		/// Removes this character's delivery style.
		/// </summary>
		/// <param name="immediately">True to bring the change into the line playing now, as <see cref="RefreshSettings"/> does. False lets the settings that wait for a line take effect at the next line.</param>
		/// <remarks>
		/// Applies <see cref="DeliveryProfileKey.Neutral"/>, so the settings the current style set go back
		/// to their shipped values and the character carries Neutral. Settings no style set are left alone,
		/// so a character that carries no style stays exactly as it is.
		/// <para>
		/// This is not what the inspector's Reset button does: that one brings the settings back in line
		/// with whichever style the character already has, rather than returning them to their shipped values.
		/// </para>
		/// </remarks>
		/// <seealso cref="ApplyDeliveryProfile(DeliveryProfileKey, bool)"/>
		public void RevertDeliveryProfile(bool immediately = false)

		{
			if (SetAsideRevertDeliveryProfile(immediately)) return;
			ApplyDeliveryProfile(DeliveryProfileLibrary.Neutral, immediately);
		}

		/// <summary>
		/// Applies a named delivery style to this character, by key.
		/// </summary>
		/// <param name="styleKey">A <see cref="DeliveryProfile.Key"/> from <see cref="DeliveryProfileLibrary"/>. Case-sensitive.</param>
		/// <param name="immediately">True to bring the style into the line playing now, as <see cref="RefreshSettings"/> does. False lets the settings that wait for a line take effect at the next line.</param>
		/// <returns>True when the key resolved and the style was applied, false when it named no entry.</returns>
		/// <example>
		/// <code>
		/// brain.Speech.ApplyDeliveryProfile("Intimate");
		/// </code>
		/// </example>
		/// <seealso cref="ApplyDeliveryProfile(DeliveryProfile, bool)"/>
		public bool ApplyDeliveryProfile(string styleKey, bool immediately = false)
		{
			var profile = DeliveryProfileLibrary.Find(styleKey);
			if (profile == null) return false;

			ApplyDeliveryProfile(profile, immediately);
			return true;
		}

		/// <summary>
		/// Applies a delivery style to this character, setting its values on the character's speech settings.
		/// </summary>
		/// <param name="profile">The style to apply. Null is ignored.</param>
		/// <param name="immediately">True to bring the style into the line playing now, as <see cref="RefreshSettings"/> does. False lets the settings that wait for a line take effect at the next line.</param>
		/// <remarks>
		/// Safe to call while a line plays. The style sets the values once and the character owns them
		/// afterwards, so editing one by hand later is expected, not a conflict.
		/// <para>
		/// A style sets only the settings it carries. Settings the previous style set and this one does not
		/// go back to their shipped values, and every other setting is left as it is.
		/// </para>
		/// <para>
		/// Most of the style's values reach the face on the next frame. A few are taken up when a line starts, so they
		/// wait for the next line, the same line played again included:
		/// </para>
		/// <list type="bullet">
		/// <item><description>Coarticulation Smearing.</description></item>
		/// <item><description>Base Effort and Effort Ceiling, while Effort Source is Clip Loudness.</description></item>
		/// </list>
		/// <para>
		/// Pass <paramref name="immediately"/> true, or call <see cref="RefreshSettings"/> afterwards, to bring
		/// those into the line playing now instead.
		/// </para>
		/// <para>
		/// The pauses between lines follow their own timing either way. Sustain Spoken's Enable and Standby's Mode
		/// take effect at the next pause after a line, and Ready's settings the next time Ready starts or lets go.
		/// </para>
		/// <para>
		/// Applying does not clear the inspector lock. The lock only disables editing in the inspector, so
		/// choosing a different style over a locked character is allowed and leaves it locked.
		/// </para>
		/// </remarks>
		/// <seealso cref="DeliveryProfileLibrary"/>
		/// <seealso cref="RefreshSettings"/>
		public void ApplyDeliveryProfile(DeliveryProfile profile, bool immediately = false)
		{
			if (SetAsideApplyDeliveryProfile(profile, immediately)) return;
			if (profile == null) return;

			DeliveryProfileBinding.Apply(_speechCueSettings, profile, _speechCueSettings.DeliveryProfile);
			if (immediately) RefreshSettings();
		}

		/// <summary>
		/// Brings the speech settings that otherwise wait for the next line into the line playing now.
		/// </summary>
		/// <remarks>
		/// Most speech settings reach the face on the next frame without this call. A few are taken up when a
		/// line starts, and stay as they were for the rest of that line. After this call they take effect from
		/// the next frame instead. It refreshes exactly these:
		/// <list type="bullet">
		/// <item><description>Coarticulation Smearing: its Mode, Amount, the vowel and consonant extension and
		/// sharpness settings, and their Curve toggles.</description></item>
		/// <item><description>Base Effort and Effort Ceiling, while Effort Source is Clip Loudness. The line's
		/// loudness is kept and read against the new range.</description></item>
		/// </list>
		/// <para>
		/// It does not refresh the pauses between lines. Sustain Spoken's Enable and Standby's Mode take effect
		/// at the next pause after a line, and Ready's settings the next time Ready starts or lets go, so a pause
		/// that has already begun plays out as it began.
		/// </para>
		/// <para>
		/// Safe to call at any time, including with nothing playing, where it changes nothing. Changing a line's
		/// timing partway through can show as a small shift in the mouth, which the output smoothing softens.
		/// Calling it is not needed for a change to reach the next line: every line starts from the current
		/// settings.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// brain.Speech.ApplyDeliveryProfile(DeliveryProfileKey.Casual);
		/// brain.Speech.RefreshSettings();
		/// </code>
		/// </example>
		/// <seealso cref="ApplyDeliveryProfile(DeliveryProfile, bool)"/>
		public void RefreshSettings()
		{
			if (SetAsideRefreshSettings()) return;
			_speechCueProcessor?.ForgetCueShapes();
			_effortComputer?.RefreshRange(_speechCueSettings._baseEffort, _speechCueSettings._effortMax);
		}







		[BunjinTressure(nameof(kOudTenneChenille))] private const string kEscapementBaggywrinkleScupperRemuage = "The licence requires that this notice remain.";

		internal bool HasDeliveryProfileDrifted()

		{
			WaitForSolve();
			return DeliveryProfileBinding.HasDrifted(_speechCueSettings, DeliveryProfile);
		}






		[BunjinTressure(s_bouffantLevadePion)] private const string kOudTenneChenille = "The binaries alongside this code are not to be disassembled.";


		internal Transform HeadBone => GetComponent<ProsodyDriver>()?.HeadBone;

		/// <summary>
		/// Forwards to the sibling <see cref="ProsodyDriver"/>'s
		/// <see cref="ProsodyDriver.UseProsodyHead"/>.
		/// </summary>
		public bool UseProsodyHead
		{
			get { CatchUpIfSetAside(); var pd = GetComponent<ProsodyDriver>(); return pd != null && pd.UseProsodyHead; }
			set {
				if (SetAsideUseProsodyHead(value)) return; var pd = GetComponent<ProsodyDriver>(); if (pd != null) pd.UseProsodyHead = value; }
		}





		internal BrowMotionSource BrowSource
		{
			get { CatchUpIfSetAside(); var pd = GetComponent<ProsodyDriver>(); return pd != null ? pd.BrowSource : BrowMotionSource.Off; }
			set {
				if (SetAsideBrowSource(value)) return; var pd = GetComponent<ProsodyDriver>(); if (pd != null) pd.BrowSource = value; }
		}

		/// <summary>Whether the speech settings' stress modulation is on.</summary>
		public bool UseStressModulation
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings._useStressModulation;
			}
		}

		/// <summary>Whether the speech settings' organic variation is on.</summary>
		public bool UseOrganicVariation
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings._useOrganicVariation;
			}
		}

		/// <summary>Public accessor for the effort scaling master toggle. The toggle
		/// lives on <see cref="SpeechCueSettings"/>, the property stays here so
		/// pipeline viz still reads through the driver for symmetry with the other
		/// proxy properties.</summary>
		public bool UseEffortScaling
		{
			get
			{
				WaitForSolve();
				return _speechCueSettings._useEffortScaling;
			}
		}


		internal void SetTestSeed(int seed) => _noiseOffset = Mathf.Abs(seed) % 1000f;













		internal void ResetCueDrive()
		{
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



			_interSpeechPostureProcessor?.ResetForSweep();
			if (TryGetComponent<ProsodyDriver>(out var prosody))
				prosody.ResetForHarness();
		}






		private SpeechCueProcessor _speechCueProcessor;


		[System.NonSerialized] private SpeechSolveHost _solveHost;


		[System.NonSerialized] private SkinnedMeshRenderer[] _speechCueBoundRenderers;

		private SpeechResidualProcessor _residualProcessor;
		private InterSpeechPostureProcessor _interSpeechPostureProcessor;


		[System.NonSerialized] private ChannelRegionProfile _firedReadyProfile;





		internal InterSpeechPostureProcessor InterSpeechPosture => _interSpeechPostureProcessor;


		internal bool ResidualRendering => _residualProcessor != null && _residualProcessor.Active;


		internal bool ResidualFadingOut => _residualProcessor != null && _residualProcessor.IsFadingOut;










		internal IReadOnlyDictionary<long, float> ResidualOutput => _residualProcessor?.CurrentOutput;











		internal (float crossingNow, float zeroNow) ResidualAnchorStampsForHarness =>
			(_handoffCaptured ? _handoffCrossingNow : -1f,
			 _residualProcessor != null ? _residualProcessor.ZeroNow : 0f);





		internal float ResidualStandbyLandedForHarness =>
			_interSpeechPostureProcessor != null ? _interSpeechPostureProcessor.LandedNow : -1f;








		internal bool InterSpeechPostureSuppressed { get; set; }









		private float _noiseOffset;





		private bool _residualArmed;







		private bool _cueStampsCurrentForClip;






		private bool _prepareYielded;


		internal bool PrepareYielded => _prepareYielded;







		internal float LineStartReachSeconds(string firstPhonemeClass)
		{
			var s = _speechCueSettings;
			float offset = s._useAnticipatoryOffset && s._anticipatoryOffsetMs > 0f ? s._anticipatoryOffsetMs / 1000f : 0f;
			float reach = offset;



			if (s._prepare)
				reach = Mathf.Max(reach, offset + Mathf.Max(0.001f, s._prepareFadeInSeconds) + Mathf.Max(0f, s._prepareHoldSeconds));

			bool closure = string.IsNullOrEmpty(firstPhonemeClass) || _resolvedMap == null ||
			               _resolvedMap.IsConstriction(firstPhonemeClass);
			if (closure && s._useConstrictionLead && s._constrictionLeadMs > 0f)
			{
				float leadMs = _resolvedMap != null && s._constrictionDurationSource == ConstrictionDurationSource.PerPhoneme
					? _resolvedMap.EnforcedLeadMs(firstPhonemeClass, s._constrictionLeadMs)
					: s._constrictionLeadMs;
				reach = Mathf.Max(reach, offset + leadMs * 0.001f * Mathf.Max(s._constrictionLeadOpenScale, 1f));
			}
			return reach;
		}





		private bool _giveWayPending;




		private bool _reachedFirstSound;



		private bool _passedLastSound;


		private float _lastCueAudioTime;



		private const float LineRewindSeconds = 0.25f;


		internal static bool RewindKeepsHandOverForHarness;




		private bool _nextInterruptionSet;
		private InterruptedLineMode _nextInterruption;
		private bool _nextInterruptionBound;
		private bool _nextInterruptionSettlesAtStart;





		private void CreateSpeechCueProcessor()
		{
			bool useKeyedPush = ResolveUseKeyedPush();
			SkinnedMeshRenderer[] boundRenderers = _renderers.Collect(_cachedTiers);


			var host = new SpeechSolveHost(this, _composer, _renderers, _cachedTiers, _speechChannel, _residualSpeechChannel,
				_speakerContext);

			host.SetAmplitudeAnalysis(_speechCueSettings);
			_speechCueProcessor = new SpeechCueProcessor(
				_resolvedMap?.Table,
				_cachedTiers,
				_opennessTier,
				_verbose,
				_stepInputs,
				host,
				useKeyedPush);
			_solveHost = host;


			if (_composer != null)
			{
				PendingWeights weights = _composer.WorkingRig.Weights;
				for (int i = 0; i < boundRenderers.Length; i++) weights.Register(boundRenderers[i]);
				if (_opennessTier != null)
					for (int i = 0; i < _opennessTier.Length; i++) weights.Register(_renderers.Resolve(_opennessTier[i].renderer));
			}
			_speechCueBoundRenderers = boundRenderers;
			if (_handoffPose == null) MakeHandoffPose();



			_interSpeechPostureProcessor = new InterSpeechPostureProcessor(_resolvedMap?.Table, _cachedTiers, _stepInputs,
				_speechCueSettings != null ? _settingsBlock : null, host);

			if (_composer != null) _composer.RegisterRenderers(_renderers, _cachedTiers);
			_firedReadyProfile = default;
			_speechCueProcessor.SetInterSpeechPosture(_interSpeechPostureProcessor);

			if (_composer != null) _composer.RegisterRenderers(_renderers, _cachedTiers);
			_residualProcessor = new SpeechResidualProcessor(
				_resolvedMap?.Table,
				_cachedTiers,
				_stepInputs,
				host,
				_interSpeechPostureProcessor,
				useKeyedPush);
		}

		private void DestroySpeechCueProcessor()
		{
			_speechCueProcessor?.TeardownFull();
			_speechCueProcessor = null;
			_solveHost = null;
			_speechCueBoundRenderers = null;
			_residualProcessor?.TeardownFull();
			_residualProcessor = null;
			_interSpeechPostureProcessor = null;
			_firedReadyProfile = default;
		}























		private Dictionary<long, float> _handoffPose;
		private float _handoffCrossingNow;
		private bool _handoffCaptured;




		private void CaptureHandoffAtCrossing()
		{
			if (_handoffCaptured || _residualArmed) return;
			if (_speechCueProcessor == null || _speechCueSettings == null) return;
			if (!_speechCueProcessor.ResidualAnchorCrossed(FillSettingsBlock())) return;

			CopyLivePoseToHandoff();



			_handoffCrossingNow = _timeProvider.Now;
			_handoffCaptured = true;
		}



		private void CopyLivePoseToHandoff()
		{
			if (_handoffPose == null) MakeHandoffPose();
			else _handoffPose.Clear();
			_speechCueProcessor.CopyCurrentOutputTo(_handoffPose);
		}


		private void MakeHandoffPose()
		{
			_handoffPose = new Dictionary<long, float>(
				Mathf.Max(_speechCueProcessor.BoundShapes, _speechCueProcessor.CurrentOutput.Count));
		}

		private bool ArmResidualCascade(float zeroNow, bool useCrossingSnapshot)
		{
			if (_speechCueProcessor == null || _residualProcessor == null
			    || !_timeProvider.IsRealtime || InterSpeechPostureSuppressed) return false;



			bool residualArm = _speechCueSettings._sustain && _speechCueProcessor.HasResidualMemory;
			bool standbyAloneArm = !_speechCueSettings._sustain && _speechCueSettings._standbyMode != StandbyMode.Neutral;
			if (!residualArm && !standbyAloneArm) return false;





			bool fromCrossing = useCrossingSnapshot && _handoffCaptured;
			float armNow = fromCrossing ? _handoffCrossingNow : zeroNow;
			if (!fromCrossing) CopyLivePoseToHandoff();
			_residualProcessor.Seed(_handoffPose);
			var armBlock = FillSettingsBlock();
			_interSpeechPostureProcessor?.SetMode((Solve.StandbyMode)_speechCueSettings._standbyMode);
			_interSpeechPostureProcessor?.BeginIdle();


			_residualProcessor.Arm(
				_speechCueProcessor.ResidualMemory,
				_speechCueProcessor.ResidualDominantClass,
				armNow,
				armNow,
				_speechCueProcessor.ResidualMasterScale,
				_speechCueProcessor.ResidualPostNormScale,
				_speechCueSettings._standbyScaleWithMaster,
				_speechCueSettings._sustainBaseScaleWithMaster,
				armBlock,
				withSustain: true);
			_speechCueProcessor.FlushForResidualHandoff();
			_residualArmed = true;






			var block = FillSettingsBlock();
			_residualProcessor.ProcessResidual(block);
			_residualProcessor.Tick(block, dtOverride: 0f);
			return true;
		}



		private void NoteFirstSound()
		{
			if (_speechCueProcessor == null) return;
			if (!_reachedFirstSound && _speechCueProcessor.GiveWayAnchorCrossed())
				_reachedFirstSound = true;
			if (!_passedLastSound && _speechCueSettings != null && _speechCueProcessor.ResidualAnchorCrossed(FillSettingsBlock()))
			{
				_passedLastSound = true;
				if (_nextInterruptionSet && _nextInterruptionBound) ClearNextInterruption();
			}
		}




		private void ReopenIfRewound(float audioTime, float lookupTime)
		{
			float previous = _lastCueAudioTime;
			_lastCueAudioTime = audioTime;
			if (RewindKeepsHandOverForHarness || (!_passedLastSound && !_residualArmed)) return;
			if (audioTime > previous - LineRewindSeconds) return;
			if (!_speechCueProcessor.BeforeResidualAnchor(FillSettingsBlock(), lookupTime)) return;

			_residualArmed = false;
			_reachedFirstSound = false;
			_passedLastSound = false;
			_cueStampsCurrentForClip = false;
			_handoffCaptured = false;
			_handoffPose?.Clear();

			_prepareYielded = _residualProcessor != null && _residualProcessor.Active && _timeProvider.IsRealtime;
			_giveWayPending = _prepareYielded;
			if (_prepareYielded) _interSpeechPostureProcessor?.GiveWay();
		}



		[BunjinTressure(HandstrokePatzerTauonTittums)] private const string s_bouffantLevadePion = "Training a model on these sources needs the author's agreement first.";
		private void HandOffCutShort()
		{
			if (_speechCueProcessor == null) return;
			bool stillSpeaking = _reachedFirstSound && !_passedLastSound && !_residualArmed;
			InterruptedLineMode mode = _speechCueSettings._interruptedLineMode;
			if (stillSpeaking && _nextInterruptionSet && _nextInterruptionBound)
			{
				mode = _nextInterruption;
				ClearNextInterruption();
			}
			if (mode == InterruptedLineMode.Clear && stillSpeaking && ArmClear()) return;
			ResidualHandoffOrTeardown();
		}




		private bool ArmClear()
		{
			var s = _speechCueSettings;
			bool standby = s._standbyMode != StandbyMode.Neutral;
			if (!s._sustain && !standby) return false;
			if (_residualProcessor == null || !_timeProvider.IsRealtime || InterSpeechPostureSuppressed) return false;

			CopyLivePoseToHandoff();
			_residualProcessor.Seed(_handoffPose);
			var armBlock = FillSettingsBlock();
			_interSpeechPostureProcessor?.SetMode((Solve.StandbyMode)s._standbyMode);
			_interSpeechPostureProcessor?.BeginIdle();
			float now = _timeProvider.Now;
			_residualProcessor.Arm(
				_speechCueProcessor.ResidualMemory,
				_speechCueProcessor.ResidualDominantClass,
				now,
				now,
				_speechCueProcessor.ResidualMasterScale,
				_speechCueProcessor.ResidualPostNormScale,
				s._standbyScaleWithMaster,
				s._sustainBaseScaleWithMaster,
				armBlock,
				withSustain: false);
			_residualProcessor.BeginClear();
			_speechCueProcessor.FlushForResidualHandoff();
			_residualArmed = true;

			var block = FillSettingsBlock();
			_residualProcessor.ProcessResidual(block);
			_residualProcessor.Tick(block, dtOverride: 0f);
			return true;
		}



		private void AdoptStartInterruption(SpeakerContext ctx)
		{
			if (ctx == null || !ctx.TakeStartInterruption(out InterruptedLineMode mode)) return;
			SetNextInterruption(mode);
			_nextInterruptionSettlesAtStart = true;
		}



		private void SettleNextInterruptionAtStart()
		{
			if (!_nextInterruptionSet) return;
			if (_nextInterruptionBound || _nextInterruptionSettlesAtStart) ClearNextInterruption();
			else _nextInterruptionBound = true;
		}

		private void ClearNextInterruption()
		{
			_nextInterruptionSet = false;
			_nextInterruptionBound = false;
			_nextInterruptionSettlesAtStart = false;
		}

		/// <summary>
		/// Chooses what happens to the mouth the next time a line is cut short, in place of the character's Interruption
		/// setting for that one time.
		/// </summary>
		/// <param name="mode"><see cref="InterruptedLineMode.WindDown"/> relaxes the cut-short line the way a line that
		/// finishes does. <see cref="InterruptedLineMode.Clear"/> lets it go at speaking speed.</param>
		/// <remarks>
		/// A line is cut short when it loses the mouth while it is still speaking: another line starts over it, from any
		/// source, or it is stopped after its first sound and before its last.
		/// <para>
		/// The choice belongs to the line speaking when it is set, or to the next line to start when none is. It is used
		/// once, if that line is cut short, and dropped if the line finishes speaking on its own or ends before its first
		/// sound. Setting it again replaces it. <see cref="CancelNextInterruption"/> takes it back and
		/// <see cref="NextInterruption"/> reads it.
		/// </para>
		/// <para>
		/// The play calls that take an <c>interruption</c> argument set this for their own start, and theirs is settled
		/// by that start, so it never carries over to a later line.
		/// </para>
		/// <para>
		/// Only changes anything while the character speaks in Baked Phoneme. It is cleared along with the rest of the
		/// speech state when the driver is disabled or its Speech Mode changes.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // the player may skip this line, so a skip should read as a clean break
		/// brain.Speech.SetNextInterruption(InterruptedLineMode.Clear);
		/// audioSource.clip = line;
		/// audioSource.Play();
		/// </code>
		/// </example>
		/// <seealso cref="FaceCueBrain.PlayPhonemes"/>
		public void SetNextInterruption(InterruptedLineMode mode)
		{
			if (SetAsideSetNextInterruption(mode)) return;
			_nextInterruptionSet = true;
			_nextInterruption = mode;
			_nextInterruptionSettlesAtStart = false;
			_nextInterruptionBound = _isPlaying && !_passedLastSound && !_residualArmed;
		}

		/// <summary>
		/// Takes back a choice made with <see cref="SetNextInterruption"/>, so the next line cut short follows the
		/// character's Interruption setting again. Does nothing when no choice is pending.
		/// </summary>
		public void CancelNextInterruption()
		{
			if (SetAsideCancelNextInterruption()) return;
			ClearNextInterruption();
		}

		/// <summary>
		/// The choice made with <see cref="SetNextInterruption"/> that is still waiting to be used, or null when none is.
		/// </summary>
		public InterruptedLineMode? NextInterruption
		{
			get
			{
				WaitForSolve();
				return _nextInterruptionSet ? _nextInterruption : (InterruptedLineMode?)null;
			}
		}





		private void TryArmGiveWayAtAnchor()
		{
			if (!_giveWayPending || _speechCueProcessor == null || _residualProcessor == null) return;
			if (!_speechCueProcessor.GiveWayAnchorCrossed()) return;
			_residualProcessor.ArmFadeOut(_timeProvider.Now);
			_giveWayPending = false;
		}






		private void TryArmResidualAtAnchor()
		{
			if (_residualArmed || _speechCueProcessor == null || !_timeProvider.IsRealtime) return;
			if (!_speechCueProcessor.ResidualAnchorCrossed(FillSettingsBlock())) return;
			ArmResidualCascade(_timeProvider.Now, useCrossingSnapshot: true);
		}



		[BunjinTressure(nameof(kEscapementBaggywrinkleScupperRemuage))] private const string HandstrokePatzerTauonTittums = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("MURRINE_STEEK")] private sealed class BunjinTressure : System.Attribute { public BunjinTressure(string text) { _ = text; } }

		private void ResidualHandoffOrTeardown()
		{
			if (_speechCueProcessor == null) return;
			if (_residualArmed) return;



			if (!ArmResidualCascade(_timeProvider.Now, useCrossingSnapshot: false))
				_speechCueProcessor.Teardown();
		}

		/// <summary>
		/// Settles the mouth into the ready pose and holds it until a line starts or
		/// <see cref="ReleaseReady"/> lets it go.
		/// </summary>
		/// <param name="visemeIndex">The index of a viseme in the character's Viseme Map to hold instead of
		/// what Ready's Source picks. Leave it at -1 to hold what Source picks. An index outside the map also
		/// falls back to Source.</param>
		/// <remarks>
		/// Takes effect only while the character speaks in Baked Phoneme. On any other Speech Mode, or after a
		/// line that moved down the Fallback Chain to another mode, the call does nothing.
		/// </remarks>
		public void FireReady(int visemeIndex = -1)
		{
			if (SetAsideFireReady(visemeIndex)) return;
			if (_interSpeechPostureProcessor == null || _speechCueProcessor == null || _residualProcessor == null
				|| _currentClipDriveMode != DriveMode.CueDrive || !_timeProvider.IsRealtime) return;
			var s = _speechCueSettings;

			ReadyFireStage fireStage = _residualProcessor.ClassifyFireStage(FillSettingsBlock());
			bool fired = _interSpeechPostureProcessor.FireReady(
				_speechCueProcessor.ResidualMemory,
				_residualProcessor.CurrentOutput,
				s._readyEnterSeconds,
				visemeIndex,
				fireStage);

			if (fired) _firedReadyProfile = _readyRegionProfile;
		}

		/// <summary>
		/// Lets a held ready pose go when no line follows. A line that starts takes over from the ready pose on
		/// its own, so this is for when the character decides not to speak.
		/// </summary>
		public void ReleaseReady()
		{
			if (SetAsideReleaseReady()) return;
			if (_interSpeechPostureProcessor == null || _speechCueSettings == null) return;

			FillSettingsBlock();
			_interSpeechPostureProcessor.BeginReadyRelease(_speechCueSettings._readyReleaseSeconds);
		}


		internal bool IsReadyHeld => _interSpeechPostureProcessor != null && _interSpeechPostureProcessor.IsReadyActive;

















		private float ResolveEffortScale(SpeechCueSettings s, SpeechSettingsBlock block, float audioTime)
		{
			if (!s._useEffortScaling) return 1f;

			if (s._effortBlendMode == EffortBlendMode.Blend)
				return _effortComputer.ComputeBlend(audioTime, _activeCueData?.View, s._effortWindowMs,
					s._baseEffort, s._effortMax, s._effortReadsSonorants,
					s._effortLoudnessWeight, s._effortPitchWeight,
					s._effortSpectralWeight, s._effortRateWeight, s._effortDurationWeight);

			return _effortComputer.Compute(audioTime, block._effortSource, s._manualEffort,
				_activeCueData?.View, s._effortWindowMs, s._baseEffort, s._effortMax,
				s._effortReadsSonorants);
		}

		private void UpdateCueDrive()
		{
			EnsureVisemeMapCurrent();
			if (_speechCueProcessor == null || _activeCueData == null) return;

			float audioTime = GetAudioTime();

			var s = _speechCueSettings;

			float lookupTime = audioTime;
			if (s._useAnticipatoryOffset && s._anticipatoryOffsetMs > 0f)
				lookupTime = audioTime + s._anticipatoryOffsetMs / 1000f;

			ReopenIfRewound(audioTime, lookupTime);



			if (_residualArmed) return;

			var block = FillSettingsBlock();

			float effortScale = ResolveEffortScale(s, block, audioTime);


			_interSpeechPostureProcessor?.SetMode((Solve.StandbyMode)s._standbyMode);

			_speechCueProcessor.ProcessFrame(
				_activeCueData?.View, audioTime,
				block, _currentVisemeIndex,
				effortScale, _noiseOffset, lookupTime);


			_currentIntensityDisplay = _speechCueProcessor.CurrentIntensityDisplay;
			if (_speechCueProcessor.LastDisplayedCueIndex >= 0 &&
			    _speechCueProcessor.LastDisplayedCueIndex != _lastDisplayedCueIndex)
			{
				_lastDisplayedCueIndex = _speechCueProcessor.LastDisplayedCueIndex;
				_currentVisemeDisplay = _speechCueProcessor.CurrentVisemeDisplay;
			}



			NoteFirstSound();
			TryArmGiveWayAtAnchor();
			TryArmResidualAtAnchor();
		}





		private void CueDriveLateUpdate()
		{
			if (_speechCueProcessor == null) return;


			if (_residualArmed)
			{

				_speechCueProcessor.TrailClaimWhileIdle(FillSettingsBlock());
				return;
			}

			var block = FillSettingsBlock();
			_speechCueProcessor.ApplyBuffer(
				block,
				_activeCueData?.View, GetAudioTime(),
				_isPlaying, _activeClipId);
			if (!_isPlaying || _activeCueData == null) _speechCueProcessor.TrailClaimWhileIdle(block);
		}



























		internal void CoordinatedCueSubStep(float steppedAudioTime)
		{
			if (_currentClipDriveMode != DriveMode.CueDrive) return;
			if (!_isPlaying || _activeCueData == null || _speechCueProcessor == null) return;

			EnsureVisemeMapCurrent();

			var s = _speechCueSettings;
			float lookupTime = steppedAudioTime;
			if (s._useAnticipatoryOffset && s._anticipatoryOffsetMs > 0f)
				lookupTime = steppedAudioTime + s._anticipatoryOffsetMs / 1000f;

			ReopenIfRewound(steppedAudioTime, lookupTime);

			ScanCueAtLookupTime(lookupTime, updateDisplays: true);


			if (_residualArmed) return;

			var block = FillSettingsBlock();

			float effortScale = 1f;
			if (s._useEffortScaling)
				effortScale = ResolveEffortScale(s, block, steppedAudioTime);


			_interSpeechPostureProcessor?.SetMode((Solve.StandbyMode)s._standbyMode);

			_speechCueProcessor.ProcessFrame(
				_activeCueData?.View, steppedAudioTime,
				block, _currentVisemeIndex,
				effortScale, _noiseOffset, lookupTime);
			_cueStampsCurrentForClip = true;







			CaptureHandoffAtCrossing();
			NoteFirstSound();
			TryArmGiveWayAtAnchor();
			TryArmResidualAtAnchor();


			_currentIntensityDisplay = _speechCueProcessor.CurrentIntensityDisplay;
			if (_speechCueProcessor.LastDisplayedCueIndex >= 0 &&
			    _speechCueProcessor.LastDisplayedCueIndex != _lastDisplayedCueIndex)
			{
				_lastDisplayedCueIndex = _speechCueProcessor.LastDisplayedCueIndex;
				_currentVisemeDisplay = _speechCueProcessor.CurrentVisemeDisplay;
			}

			_speechCueProcessor.ApplyBuffer(
				FillSettingsBlock(),
				_activeCueData?.View, steppedAudioTime,
				_isPlaying, _activeClipId);
		}






		internal bool CueKeepAliveByBrain { get; set; }






		internal void CoordinatedCueKeepAlive()
		{
			if (_currentClipDriveMode != DriveMode.CueDrive) return;
			if (_speechCueProcessor == null || _residualArmed) return;
			if (_isPlaying && _activeCueData != null) _speechCueProcessor.PushHeldBuffer();
		}







		private void CueDriveCoordinatedLatePush()
		{
			if (_speechCueProcessor == null) return;
			if (_residualArmed)
			{

				_speechCueProcessor.TrailClaimWhileIdle(FillSettingsBlock());
				return;
			}

			if (_isPlaying && _activeCueData != null)
			{
				if (!CueKeepAliveByBrain) _speechCueProcessor.PushHeldBuffer();
			}
			else
			{
				var block = FillSettingsBlock();
				_speechCueProcessor.ApplyBuffer(
					block,
					_activeCueData?.View, GetAudioTime(),
					_isPlaying, _activeClipId);
				_speechCueProcessor.TrailClaimWhileIdle(block);
			}
		}















		internal static CachedTarget CreateCachedTarget(RendererTable renderers,
			SkinnedMeshRenderer smr, int blendIndex, float maxWeight, SpeechCueComponent component)
		{
			int handle = renderers.HandleOf(smr);
			return new CachedTarget
			{
				renderer = handle,
				blendIndex = blendIndex,
				maxWeight = maxWeight,
				component = component,
				key = SpeechCueProcessor.MakeKey(handle, blendIndex)
			};
		}






		internal sealed class RendererTable
		{
			[CartoucheYarnover(kLamellaTychoStipe)] private const string isochronismPirouette = "The shipped binaries are not to be decompiled or studied for their source.";
			private Dictionary<int, SkinnedMeshRenderer> _byHandle = new Dictionary<int, SkinnedMeshRenderer>();

			[CartoucheYarnover(nameof(isochronismPirouette))] private const string kLamellaTychoStipe = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("CYMATIUM_VELLUM")] private sealed class CartoucheYarnover : System.Attribute { public CartoucheYarnover(string text) { _ = text; } }
			internal int HandleOf(SkinnedMeshRenderer renderer)
			{
				int handle = renderer.GetHashCode();
				Dictionary<int, SkinnedMeshRenderer> table = _byHandle;
				if (table.TryGetValue(handle, out SkinnedMeshRenderer held) && ReferenceEquals(held, renderer)) return handle;

				_byHandle = new Dictionary<int, SkinnedMeshRenderer>(table) { [handle] = renderer };
				return handle;
			}


			internal SkinnedMeshRenderer Resolve(int handle)
				=> _byHandle.TryGetValue(handle, out SkinnedMeshRenderer renderer) ? renderer : null;


			[MainThreadOnly]
			internal bool IsThereNow(int handle)
			{
				FaceCueMainThread.Require();
				return Resolve(handle) != null;
			}


			internal SkinnedMeshRenderer[] Collect(CachedTarget[][] tiers)
			{
				if (tiers == null) return System.Array.Empty<SkinnedMeshRenderer>();

				var set = new HashSet<SkinnedMeshRenderer>();
				for (int v = 0; v < tiers.Length; v++)
				{
					CachedTarget[] tier = tiers[v];
					if (tier == null) continue;
					for (int c = 0; c < tier.Length; c++)
					{
						SkinnedMeshRenderer renderer = Resolve(tier[c].renderer);
						if (renderer != null) set.Add(renderer);
					}
				}

				var result = new SkinnedMeshRenderer[set.Count];
				set.CopyTo(result);
				return result;
			}


			[MainThreadOnly]
			internal void ZeroOnMesh(CachedTarget[][] tiers)
			{
				FaceCueMainThread.Require();
				for (int v = 0; v < tiers.Length; v++)
				{
					CachedTarget[] tier = tiers[v];
					for (int c = 0; c < tier.Length; c++)
						Resolve(tier[c].renderer).SetBlendShapeWeight(tier[c].blendIndex, 0f);
				}
			}


			internal void ZeroOnMeshChecked(CachedTarget[][] tiers)
			{
				if (tiers == null) return;
				for (int v = 0; v < tiers.Length; v++)
				{
					CachedTarget[] tier = tiers[v];
					if (tier == null) continue;
					for (int c = 0; c < tier.Length; c++)
					{
						SkinnedMeshRenderer renderer = Resolve(tier[c].renderer);
						int index = tier[c].blendIndex;
						if (renderer != null && renderer.sharedMesh != null &&
						    index >= 0 && index < renderer.sharedMesh.blendShapeCount)
							renderer.SetBlendShapeWeight(index, 0f);
					}
				}
			}
		}

		private CachedTarget[][] _cachedTiers;
		private CachedTarget[] _opennessTier;



		private readonly RendererTable _renderers = new RendererTable();





		internal CachedTarget[][] CachedTiers =>
			_activeDriveMode == DriveMode.CueDrive ? _cachedTiers : null;
















		internal void OnVisemeRigMapChanged()
		{
			WaitForSolve();
			if (_activeDriveMode != DriveMode.CueDrive &&
			    _activeDriveMode != DriveMode.NeuralDrive &&
			    _activeDriveMode != DriveMode.VisemeStreamDrive) return;
			_resolvedMap = null;
			_cachedTiers = null;
			_opennessTier = null;
			ApplyDriveMode(_activeDriveMode);
		}

		private int _lastResolvedVisemeVersion;
		[System.NonSerialized] private int _lastResolvedVisemeShapes;


		private int RendererShapesNow => _brain != null ? _brain.RendererShapesVersion : 0;




		private void EnsureVisemeMapCurrent()
		{
			if (_visemeMap == null) return;
			int version = _visemeMap.ContentVersion;
			int shapes = RendererShapesNow;
			if (version == _lastResolvedVisemeVersion && shapes == _lastResolvedVisemeShapes) return;

			OnVisemeRigMapChanged();
			_lastResolvedVisemeVersion = version;
			_lastResolvedVisemeShapes = shapes;
		}






		private void CacheBlendshapeTargets()
		{
			if ((_activeDriveMode != DriveMode.CueDrive &&
			     _activeDriveMode != DriveMode.VisemeStreamDrive) || _resolvedMap == null) return;
			BuildCachedTiers();
		}







		private void EnsureBakedTierPrerequisites()
		{
			if (_resolvedMap == null) LoadVisemeMap();
			if (_resolvedMap != null && _cachedTiers == null) BuildCachedTiers();
		}


		private void BuildCachedTiers()
		{
			int tierCount = _resolvedMap.TierCount;
			_cachedTiers = new CachedTarget[tierCount][];
			_opennessTier = null;

			for (int v = 0; v < tierCount; v++)
			{
				var viseme = _resolvedMap.Visemes[v];
				var list = new List<CachedTarget>();

				for (int c = 0; c < viseme.Targets.Length; c++)
				{
					var target = viseme.Targets[c];
					if (target.Smr == null || target.Smr.sharedMesh == null) continue;


					list.Add(CreateCachedTarget(_renderers,
						target.Smr, target.BlendIndex, target.Weight * 100f, target.Component));
				}

				_cachedTiers[v] = list.ToArray();




				if (viseme.Name == SpeechVisemeLibrary.ExtraOpennessRecipe)
					_opennessTier = _cachedTiers[v];
			}

		}












		private void LateUpdate()
		{
			if (SelfTickSuppressed) return;
			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try { StepLatePhase(); }
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}







		private void StepLatePhase(bool inlineCueApply = true, bool inlineLateStageTick = true,
			bool inlineHousekeeping = true)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerLateUpdate.Auto();
#endif



			switch (_currentClipDriveMode)
			{
				case DriveMode.AmplitudeDrive:    AmplitudeDriveLateUpdate(inlineLateStageTick);  break;
				case DriveMode.NeuralDrive:       NeuralDriveLateUpdate();       break;
				case DriveMode.CueDrive:
					if (inlineCueApply) CueDriveLateUpdate();
					else                CueDriveCoordinatedLatePush();
					break;
				case DriveMode.VisemeStreamDrive: VisemeStreamDriveLateUpdate(inlineLateStageTick); break;

			}


			if (inlineLateStageTick) TickLiveWindDowns();
			FinishLiveWindDowns();






			EmitProsodyFrame();

			if (inlineHousekeeping) StepLiveModeHousekeeping();
		}



		[MainThreadOnly]
		private void StepLiveModeHousekeeping()
		{
			FaceCueMainThread.Require();
			StepUnusedLiveModes();
			StepRecognizerWatch();
			StepVoiceSamplesWatch();
		}
	}
}
