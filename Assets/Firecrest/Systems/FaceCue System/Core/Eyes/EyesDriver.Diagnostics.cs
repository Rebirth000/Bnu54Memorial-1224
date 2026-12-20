// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class EyesDriver
	{









		internal void OnRendererSelectionChanged()
		{
			WaitForSolve();
			ResolveRigMap();
		}






		internal void OnEyesRigMapChanged()
		{
			WaitForSolve();
			ResolveRigMap();
		}

		private int _lastResolvedEyesVersion;
		[NonSerialized] private int _lastResolvedEyesShapes;


		private int RendererShapesNow => _brain != null ? _brain.RendererShapesVersion : 0;







		private const int EyesResolveEagerAttempts = 60;
		private const int EyesResolveBackoffTicks = 300;

		private int _eyesResolveAttempts;
		private bool _warnedEyesResolveStalled;






		internal bool EyesMapResolvePending
			=> _eyesRigMap != null && (_eyesRigMap.ContentVersion != _lastResolvedEyesVersion
			                           || RendererShapesNow != _lastResolvedEyesShapes || _resolvedRigMap == null);

		private void EnsureEyesMapCurrent()
		{
			if (_eyesRigMap == null) return;

			int version = _eyesRigMap.ContentVersion;
			int shapes = RendererShapesNow;
			if (version != _lastResolvedEyesVersion || shapes != _lastResolvedEyesShapes)
			{
				_lastResolvedEyesVersion = version;
				_lastResolvedEyesShapes = shapes;
				_eyesResolveAttempts = 0;
				_warnedEyesResolveStalled = false;
				OnEyesRigMapChanged();
				return;
			}

			if (_resolvedRigMap != null)
			{
				_eyesResolveAttempts = 0;
				return;
			}

			if (ShouldRetryEyesResolve()) OnEyesRigMapChanged();
		}




		private bool ShouldRetryEyesResolve()
		{
			_eyesResolveAttempts++;
			if (_eyesResolveAttempts <= EyesResolveEagerAttempts) return true;

			bool retry = (_eyesResolveAttempts - EyesResolveEagerAttempts) % EyesResolveBackoffTicks == 0;


			if (!_warnedEyesResolveStalled && (retry || _eyesResolveAttempts == EyesResolveEagerAttempts + 1) && !FaceStillComing())
			{
				_warnedEyesResolveStalled = true;
				WarnEyesResolveStalled();
			}

			return retry;
		}


		internal static bool WarnsWhileFaceComingForHarness;

		private bool FaceStillComing()
		{
			if (WarnsWhileFaceComingForHarness) return false;
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain != null && _brain.FaceComing;
		}


		[MainThreadOnly]
		private void WarnEyesResolveStalled()
		{
			FaceCueMainThread.Require();
			FaceCueConsole.Warning(
				"Eyes Rig Map " + FaceCueConsole.Value(_eyesRigMap.name) + " Finds Nothing to Move on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The map still matches no blendshape after " + FaceCueConsole.Value(EyesResolveEagerAttempts) +
				" tries, so blinks, lid follow, squint and brows stay still. Usually the character has no skinned " +
				"meshes under its Character Root, or the map could not be read. FaceCue keeps trying every " +
				FaceCueConsole.Value(EyesResolveBackoffTicks) + " frames.",
				this);
		}

		[AscusClavius(nameof(_kilimLunulaSillage))] private const string s_escutcheonCringleGafferKilim = "This belongs inside your own product, not out on its own.";
		internal string[] ActiveRendererGroupIds
		{
			get
			{
				WaitForSolve();
				return _rendererGroupSelection?.ActiveIds ?? System.Array.Empty<string>();
			}
		}


		internal string[] SeenRendererGroupIds => _rendererGroupSelection?.SeenIds ?? System.Array.Empty<string>();



		internal EyesRigMapAsset EyesRigMapAsset
		{
			get
			{
				WaitForSolve();
				return _eyesRigMap;
			}
		}


		internal EyesLibraryAsset EyesLibraryAsset => _eyesLibrary;


		internal RigMap ResolvedRigMap
		{
			get
			{
				WaitForSolve();
				return _resolvedRigMap;
			}
		}


















		internal Transform GetChestBone()
		{
			WaitForSolve();
			if (_bodyBones == null) return null;

			for (int i = 0; i < _bodyBones.Length; i++)
			{
				if (!_bodyBones[i].IsWaistSegment && BodyBoneThere(i))
					return _bodyBones[i].Bone;
			}

			for (int i = 0; i < _bodyBones.Length; i++)
				if (BodyBoneThere(i)) return _bodyBones[i].Bone;

			return null;
		}

















		internal void GetChestBones(int maxCount, List<Transform> results)
		{
			WaitForSolve();
			if (results == null) return;
			results.Clear();
			if (_bodyBones == null || maxCount < 1) return;

			for (int i = 0; i < _bodyBones.Length && results.Count < maxCount; i++)
			{
				if (!_bodyBones[i].IsWaistSegment && BodyBoneThere(i))
					results.Add(_bodyBones[i].Bone);
			}


			if (results.Count == 0)
			{
				for (int i = 0; i < _bodyBones.Length && results.Count < maxCount; i++)
					if (BodyBoneThere(i)) results.Add(_bodyBones[i].Bone);
			}
		}


















		internal void GetTrunkBones(int maxCount, List<Transform> results)
		{
			WaitForSolve();
			if (results == null) return;
			results.Clear();
			if (_bodyBones == null || maxCount < 1) return;

			for (int i = 0; i < _bodyBones.Length && results.Count < maxCount; i++)
			{
				if (_bodyBones[i].IsWaistSegment && BodyBoneThere(i))
					results.Add(_bodyBones[i].Bone);
			}
		}





		[MainThreadOnly]
		private void ResolveRigMap()
		{
			FaceCueMainThread.Require();
			_resolvedRigMap = null;



			_keyRegions.Clear();
			_keySmrs.Clear();
			_lidBuffer.Clear();
			_squintBuffer.Clear();
			_pupilBuffer.Clear();
			_browBuffer.Clear();
			_lidTargets.Clear();
			_squintTargets.Clear();
			_pupilTargets.Clear();
			_browTargets.Clear();

			_resolvedRigMap = LoadAndResolveEyesRigMap();
			ReserveForRigMap();
		}



		private void ReserveForRigMap()
		{
			int shapes = _resolvedRigMap != null ? _resolvedRigMap.CountShapes() : 0;
			if (shapes <= _rigMapShapesReserved) return;
			_rigMapShapesReserved = shapes;

			_lidBuffer.Reserve(shapes);
			_squintBuffer.Reserve(shapes);
			_pupilBuffer.Reserve(shapes);
			_browBuffer.Reserve(shapes);
			_lidTargets = new Dictionary<long, float>(shapes);
			_squintTargets = new Dictionary<long, float>(shapes);
			_pupilTargets = new Dictionary<long, float>(shapes);
			_browTargets = new Dictionary<long, float>(shapes);
			_keyRegions = new Dictionary<long, FaceRegion>(shapes);
			_keySmrs = new Dictionary<long, SkinnedMeshRenderer>(shapes);
		}















		internal bool IsDriverOrLifecycleActive
		{
			get
			{
				WaitForSolve();
				return _driverActive || _gazeLifecycle != GazeLifecycle.Quiesced;
			}
		}






		internal GazeLifecycle CurrentGazeLifecycle
		{
			get
			{
				WaitForSolve();
				return _gazeLifecycle;
			}
		}

		/// <summary>
		/// Whole-driver mode. Active permits target and configured idle behavior.
		/// Disabled stops all behavior owned by this driver.
		/// </summary>
		public LookAtMode Mode
		{
			get
			{
				CatchUpIfSetAside();
				return _mode;
			}
			set
			{
				if (SetAsideMode(value)) return;
				_mode = value;
			}
		}

		/// <summary>
		/// The character's look target source, the same as
		/// <see cref="FaceCueBrain.LookTargetSource"/>. Reading and assigning both go through
		/// the FaceCue Brain.
		/// </summary>
		/// <remarks>
		/// Null when the character has no FaceCue Brain. Assigning without one does nothing
		/// and warns once in the Console.
		/// </remarks>
		public ILookTargetSource LookTargetSource
		{
			get
			{
				WaitForSolve();
				return ResolveBrainForSources() != null ? _brain.LookTargetSource : null;
			}
			set
			{
				if (SetAsideLookTargetSource(value)) return;
				if (ResolveBrainForSources() != null)
				{
					_brain.LookTargetSource = value;
					return;
				}

				if (_warnedNoBrainForLookSource) return;
				_warnedNoBrainForLookSource = true;
				FaceCueConsole.Warning(
					"Look Target Source Not Assigned on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"The Eyes driver hands its look target source to the FaceCue Brain on the same GameObject, " +
					"and there is none, so the source was dropped. Add a FaceCue Brain, then assign the source " +
					"again, on the brain or here.",
					this);
			}
		}

		private bool _warnedNoBrainForLookSource;



		private FaceCueBrain ResolveBrainForSources()
		{
			if (_brain == null) LookUpBrain();
			return _brain;
		}


		[MainThreadOnly]
		private void LookUpBrain()
		{
			FaceCueMainThread.Require();
			_brain = GetComponent<FaceCueBrain>();
		}



		private Transform CurrentLookTargetOrNull()
		{
			return ResolveBrainForSources() != null ? _brain.CurrentLookTarget : null;
		}

		/// <summary>Left eye bone (or null if unassigned).</summary>
		public Transform LeftEyeBone
		{
			get
			{
				CatchUpIfSetAside();
				return _leftEyeBone;
			}
		}

		/// <summary>Right eye bone (or null if unassigned).</summary>
		public Transform RightEyeBone
		{
			get
			{
				CatchUpIfSetAside();
				return _rightEyeBone;
			}
		}

		/// <summary>Head bone (or null if unassigned).</summary>
		public Transform HeadBone
		{
			get
			{
				CatchUpIfSetAside();
				return _headBone;
			}
		}



		internal Transform BodyBone => _bodyBones != null && _bodyBones.Length > 0
			? _bodyBones[0].Bone : null;


		internal BodyBoneInfluence[] BodyBones
		{
			get
			{
				WaitForSolve();
				return _bodyBones;
			}
		}


		internal BodyBoneInfluence[] NeckBones
		{
			get
			{
				WaitForSolve();
				return _neckBones;
			}
		}



		internal bool IsSetupBone(Transform bone)
		{
			if (bone == null) return false;
			if (ReferenceEquals(bone, PipelineLeftEye) || ReferenceEquals(bone, PipelineRightEye)
				|| ReferenceEquals(bone, _headBone)) return true;
			return InChain(_neckBones, bone) || InChain(_bodyBones, bone);
		}

		private static bool InChain(BodyBoneInfluence[] chain, Transform bone)
		{
			if (chain == null) return false;
			for (int i = 0; i < chain.Length; i++)
				if (ReferenceEquals(chain[i].Bone, bone)) return true;
			return false;
		}



		internal Quaternion NeckRestLocalAt(int i)
		{
			CaptureRestOnFirstRead();
			return i >= 0 && i < _neckRestLocals.Length ? _neckRestLocals[i] : Quaternion.identity;
		}


		internal Quaternion HeadRestLocalForHarness => _headRestLocal;







		internal float DiagHeadRollOfLocalDeg(Quaternion local)
			=> EyesGazeMath.SignedTwistDeg(local, _headRestLocal, HeadOpticalFwd);





		internal float DiagHeadRollOfDeltaDeg(Quaternion delta)
			=> EyesGazeMath.SignedTwistDeg(delta, Quaternion.identity, HeadOpticalFwd);


		internal Vector3 DiagCharacterUp => ResolveCharacterUp();



















		internal Vector3 DiagRightingHeadUpLocal => _rightingHeadUpLocal;


		internal bool DiagRightingHeadUpResolved => _rightingHeadUpResolved;








		internal void SetNeckChainForHarness(BodyBoneInfluence[] necks)
		{
			_neckBones = necks ?? System.Array.Empty<BodyBoneInfluence>();
			ResizeChainStateBuffers();
			_restCaptured = false;
			CaptureRestPosesIfNeeded();
		}


		internal float HeadChainShareYawForHarness => _headChainShareYaw;


		internal float HeadChainSharePitchDownForHarness => _headChainSharePitchDown;


		internal float HeadChainSharePitchUpForHarness => _headChainSharePitchUp;


		internal struct RestLatchState
		{
			public Quaternion LeftEye;
			public Quaternion RightEye;
			public Quaternion Head;
			public Quaternion[] Necks;
			public Quaternion[] Bodies;
			public bool Captured;
		}







		internal RestLatchState CaptureRestLatchForHarness() => new RestLatchState
		{
			LeftEye  = _leftEyeRestLocal,
			RightEye = _rightEyeRestLocal,
			Head     = _headRestLocal,
			Necks    = (Quaternion[])_neckRestLocals.Clone(),
			Bodies   = (Quaternion[])_bodyRestLocals.Clone(),
			Captured = _restCaptured,
		};


		internal void RestoreRestLatchForHarness(RestLatchState state)
		{
			_leftEyeRestLocal  = state.LeftEye;
			_rightEyeRestLocal = state.RightEye;
			_headRestLocal     = state.Head;
			_neckRestLocals    = (Quaternion[])(state.Necks ?? System.Array.Empty<Quaternion>()).Clone();
			_bodyRestLocals    = (Quaternion[])(state.Bodies ?? System.Array.Empty<Quaternion>()).Clone();
			_restCaptured      = state.Captured;
		}





		internal Quaternion[] SmoothedNeckLookats => _smoothedNeckLookats;





		internal Quaternion[] SmoothedBodyLookats => _smoothedBodyLookats;







		internal string BuildLookatSettingsSnapshot()
		{
			WaitForSolve();
			string OnOff(bool b) => b ? "on" : "off";
			return
				$"engine={_chainDistributionMode}\n" +
				$"convergence={_eyeConvergenceMode}\n" +
				$"scanningSaccades={OnOff(_scanningSaccadesEnabled)}\n" +
				$"idleHeadSway={OnOff(_idleHeadSwayEnabled)}\n" +
				FormattableString.Invariant($"swaySuspendOnGazeShift={OnOff(_swaySuspendOnGazeShift)} suspendMs={_swayGazeShiftSuspendMs:F0} reengageMs={_swayGazeShiftSuspensionMs:F0} releaseFactor={_swaySuspendReleaseFactor:F2}\n") +
				$"outputConditioning={OnOff(_outputConditioningEnabled)}\n" +
				$"smootherMode={_smootherMode}\n" +
				$"rateLimit={OnOff(_rateLimitEnabled)}\n" +
				$"clampDecomposition={_clampDecomposition}\n" +
				FormattableString.Invariant($"righting idleMode={_idleLevelingMode} cascadeAimEn={OnOff(_cascadeTrackingRightingEnabled)} gain={_rightingColumnGain:F2} easeMs={_rightingEaseMs:F0} smooth={OnOff(_rightingSmoothingEnabled)} smoothMs={_rightingSmoothingMs:F0} gazeUp={_rightingGazeUpBiasDeg:F1} frac={_rightingFraction:F2} headVertDev={_rightingHeadVerticalDeviationDeg:F1}\n") +
				FormattableString.Invariant($"minTargetDistance={_minTargetDistance:F2}");
		}

		/// <summary>
		/// Which gaze engine moves the head, necks and body: Biomechanical or Simple, as the
		/// inspector shows them.
		/// </summary>
		/// <remarks>
		/// Assigning it switches at once: a look in progress stops, every bone goes back to the
		/// animation, and the new engine starts from nothing on its next update, which shows
		/// while the character is looking at something. To switch mid-look without that jump,
		/// use <see cref="SwitchChainDistributionSmoothly"/>.
		/// </remarks>
		public ChainDistribution ChainDistributionMode
		{
			get
			{
				CatchUpIfSetAside();
				return _chainDistributionMode;
			}
			set
			{
				if (SetAsideChainDistributionMode(value)) return;
				_chainDistributionMode = value;
				_smoothChainFlipPending = false;
			}
		}

		/// <summary>
		/// Switches the gaze engine without a jump: the head, necks and eyes keep their pose
		/// across the switch and glide to where the new engine would put them. For changing
		/// engines while the character is looking at something.
		/// </summary>
		/// <param name="mode">The engine to switch to. Asking for the engine already in use does nothing.</param>
		/// <remarks>
		/// The switch happens on the Eyes driver's next update. If another system is moving the
		/// same bones at that moment, the new engine fades in from nothing instead, as it does
		/// after <see cref="ReleaseGazeImmediate"/>, so the two never fight. Assigning
		/// <see cref="ChainDistributionMode"/> directly is the immediate switch, and cancels a
		/// smooth one still waiting.
		/// </remarks>
		public void SwitchChainDistributionSmoothly(ChainDistribution mode)
		{
			if (SetAsideSwitchChainDistributionSmoothly(mode)) return;
			if (mode == _chainDistributionMode) return;
			_smoothChainFlipPending = true;
			_chainDistributionMode = mode;
		}









		internal float NeckCervicalPushWeight(int i) => NeckPushWeight(i);





		internal ClampDecomposition ClampDecompositionMode
		{
			get
			{
				CatchUpIfSetAside();
				return _clampDecomposition;
			}
			set
			{
				if (SetAsideClampDecompositionMode(value)) return;
				_clampDecomposition = value;
			}
		}







		internal bool ClampFrameDiagnosticsEnabled
		{
			get => _clampFrameDiagnosticsEnabled;
			set
			{

				if (value) _clampFrameDiags.Clear();
				_clampFrameDiagnosticsEnabled = value;
			}
		}








		internal bool TryGetClampFrameDiag(Transform bone, out ClampFrameDiag diag)
			=> _clampFrameDiags.TryGetValue(bone, out diag);




		internal float TrimEyeYawLimitDeg
		{
			get
			{
				CatchUpIfSetAside();
				return ResolveEngineEyeYawLimitDeg();
			}
		}

		/// <summary>Eyes Alive scanning saccade subsystem on/off. Settable at runtime. Engine-agnostic.</summary>
		public bool ScanningSaccadesEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _scanningSaccadesEnabled;
			}
			set
			{
				if (SetAsideScanningSaccadesEnabled(value)) return;
				_scanningSaccadesEnabled = value;
			}
		}


		internal bool BlinkShapesEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _blinkShapesEnabled;
			}
			set
			{
				if (SetAsideBlinkShapesEnabled(value)) return;
				_blinkShapesEnabled = value;
			}
		}


		internal ScanningSaccadeSettings ScanningSaccade
		{
			get
			{
				CatchUpIfSetAside();
				return _scanningSaccade;
			}
			set
			{
				if (SetAsideScanningSaccade(value)) return;
				_scanningSaccade = value;
			}
		}

		/// <summary>Microsaccade subsystem on/off. Settable at runtime.</summary>
		public bool MicrosaccadesEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _microsaccadesEnabled;
			}
			set
			{
				if (SetAsideMicrosaccadesEnabled(value)) return;
				_microsaccadesEnabled = value;
			}
		}

		/// <summary>How far a microsaccade travels, in degrees. Settable at runtime.</summary>
		/// <remarks>
		/// Applies with the Simple engine, and with the Biomechanical engine while the eyes have no look target.
		/// With the Biomechanical engine and a look target, a microsaccade is as large as
		/// <see cref="DriftAmplitudeDeg"/>.
		/// </remarks>
		public float MicrosaccadeMagnitudeDeg
		{
			get
			{
				CatchUpIfSetAside();
				return _microsaccadeMagnitudeDeg;
			}
			set
			{
				if (SetAsideMicrosaccadeMagnitudeDeg(value)) return;
				_microsaccadeMagnitudeDeg = value;
			}
		}

		/// <summary>Mean wait between microsaccades in seconds. Settable at runtime.</summary>
		public float MicrosaccadeMeanIntervalSec
		{
			get
			{
				CatchUpIfSetAside();
				return _microsaccadeMeanIntervalSec;
			}
			set
			{
				if (SetAsideMicrosaccadeMeanIntervalSec(value)) return;
				_microsaccadeMeanIntervalSec = value;
			}
		}

		/// <summary>Ocular drift subsystem on/off. Settable at runtime.</summary>
		public bool OcularDriftEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _ocularDriftEnabled;
			}
			set
			{
				if (SetAsideOcularDriftEnabled(value)) return;
				_ocularDriftEnabled = value;
			}
		}


		internal BiomechanicalComfortPolicy ComfortPolicy
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalComfortPolicy;
			}
			set
			{
				if (SetAsideComfortPolicy(value)) return;
				_biomechanicalComfortPolicy = value;
			}
		}

		/// <summary>
		/// The look size at which the head joins, per direction: sideways, going down, going up.
		/// </summary>
		/// <remarks>
		/// The start decision reads whichever of the three matches the axis and the direction of
		/// travel. The saccade classifier and the launch burst read the widest of the three, so
		/// raising every figure moves what counts as a gaze shift and raising one alone does not.
		/// Settable at runtime.
		/// </remarks>
		public Vector3 BiomechanicalStartThresholdsDeg
		{
			get
			{
				CatchUpIfSetAside();
				return new Vector3(_biomechanicalStartThresholdYawDeg,
				_biomechanicalStartThresholdGoingDownDeg,
				_biomechanicalStartThresholdGoingUpDeg);
			}
			set
			{
				if (SetAsideBiomechanicalStartThresholdsDeg(value)) return;
				_biomechanicalStartThresholdYawDeg = Mathf.Max(0f, value.x);
				_biomechanicalStartThresholdGoingDownDeg = Mathf.Max(0f, value.y);
				_biomechanicalStartThresholdGoingUpDeg = Mathf.Max(0f, value.z);
			}
		}

		/// <summary>The recruitment knee's drive slope. Settable at runtime. Zero removes the knee from the head drive entirely, leaving the sustained command as the only author.</summary>
		public float BiomechanicalRecruitmentGain
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalRecruitmentGain;
			}
			set
			{
				if (SetAsideBiomechanicalRecruitmentGain(value)) return;
				_biomechanicalRecruitmentGain = value;
			}
		}


		internal bool BiomechanicalPinSustainZero
		{
			get
			{
				CatchUpIfSetAside();
				return DebugPinSustainZero;
			}
			set
			{
				if (SetAsideBiomechanicalPinSustainZero(value)) return;
				DebugPinSustainZero = value;
			}
		}














		internal bool BiomechanicalCaptureKneeInput
		{
			get
			{
				CatchUpIfSetAside();
				return DebugCaptureKneeInput;
			}
			set
			{
				if (SetAsideBiomechanicalCaptureKneeInput(value)) return;
				DebugCaptureKneeInput = value;
			}
		}






		internal Vector2 DiagBiomechanicalKneeInputDeg
			=> new Vector2(_biomechanicalLastKneeInputAz, _biomechanicalLastKneeInputEl);










		internal bool DiagBiomechanicalKneeInputTwinValid => _biomechanicalKneeInputTwinValid;







		internal Vector2 DiagBiomechanicalKneeInputSwayFreeDeg
			=> new Vector2(_biomechanicalLastKneeInputCmdAz, _biomechanicalLastKneeInputCmdEl);






		internal int DiagBiomechanicalNonFiniteRecoveries => _biomechanicalNonFiniteRecoveries;


		internal string DiagBiomechanicalLastNonFiniteField => _biomechanicalLastNonFiniteField;


		internal int DiagInSpaceNonFiniteRejections
			=> _biomechanicalInSpaceState != null ? _biomechanicalInSpaceState.NonFiniteRejections : 0;


		internal Vector2 DiagBiomechanicalHeadAimDeg
			=> _biomechanicalHeadPlantAz == null || _biomechanicalHeadPlantEl == null
				? Vector2.zero
				: new Vector2(_biomechanicalHeadPlantAz.AngleDeg, _biomechanicalHeadPlantEl.AngleDeg);








		internal Vector2 DiagBiomechanicalHeadBoneDeg
			=> new Vector2(_biomechanicalDiagHeadBoneAz, _biomechanicalDiagHeadBoneEl);

















		internal Vector2 DiagHeadBoneDeg
			=> _chainDistributionMode switch
			{
				ChainDistribution.Biomechanical => DiagBiomechanicalHeadBoneDeg,
				ChainDistribution.Cascade => _cascadeHeadConsumed,
				_ => Vector2.zero,
			};











		internal Vector3 DiagCervicalBudgetDeg
		{
			get
			{
				ResolveBiomechanicalCervicalEnvelope(out float az, out float down, out float up);
				return new Vector3(az, down, up);
			}
		}




















		internal float DiagCervicalArticulationDeg(List<float> perBone)
		{
			perBone?.Clear();
			float total = 0f;

			if (HeadThere)
			{
				float a = FacialAngle.Between(_headRestLocal, _headBone.localRotation);
				perBone?.Add(a);
				total += a;
			}

			for (int i = 0; i < _neckBones.Length; i++)
			{
				Transform bone = _neckBones[i].Bone;
				if (!BoneThere(bone) || i >= _neckRestLocals.Length) continue;
				float a = FacialAngle.Between(_neckRestLocals[i], bone.localRotation);
				perBone?.Add(a);
				total += a;
			}

			return total;
		}


		internal string DiagHeadBoneSource
			=> _chainDistributionMode switch
			{
				ChainDistribution.Biomechanical => "post-clamp head share",
				ChainDistribution.Cascade => "post-clamp head consumed",
				_ => "not published by this engine",
			};


		internal Vector2 DiagBiomechanicalEyeAimDeg
			=> _biomechanicalEyePlantAz == null || _biomechanicalEyePlantEl == null
				? Vector2.zero
				: new Vector2(_biomechanicalEyePlantAz.AngleDeg, _biomechanicalEyePlantEl.AngleDeg);


		internal Vector2 DiagBiomechanicalDemandDeg
			=> new Vector2(_biomechanicalDiagDemandAz, _biomechanicalDiagDemandEl);







		internal Vector2 DiagBiomechanicalKneeEdgeDeg
			=> new Vector2(_biomechanicalDiagKneeEdges.ThresholdAzDeg,
				_biomechanicalDiagKneeEdges.ThresholdElDeg);


		internal bool DiagBiomechanicalInboundAz => _biomechanicalDiagInboundAz;


		internal bool DiagBiomechanicalInboundEl => _biomechanicalDiagInboundEl;


		internal Vector2 DiagBiomechanicalHandoffBlend
			=> new Vector2(_biomechanicalHandoffBlendAz, _biomechanicalHandoffBlendEl);


		internal Vector2 DiagBiomechanicalLandingEndpointDeg
			=> new Vector2(_biomechanicalDiagLandAz, _biomechanicalDiagLandEl);








		internal float DiagBiomechanicalGazeErrorRateDegPerSec => _biomechanicalLastErrRateDegPerSec;















		internal float DiagBiomechanicalTargetMotionDegPerSec => _biomechanicalTargetMotionDegPerSec;










		internal Vector2 DiagBiomechanicalTargetMotionSplitDegPerSec
			=> new Vector2(_biomechanicalTargetMotionAzDegPerSec, _biomechanicalTargetMotionElDegPerSec);




		internal float DiagBiomechanicalTargetMotionRawDegPerSec => _biomechanicalTargetMotionRawDegPerSec;






		internal float DiagBiomechanicalGazeErrorRateSignedDegPerSec
			=> _biomechanicalLastErrRateSignedDegPerSec;


		internal bool DiagBiomechanicalTargetBelievedStill => BiomechanicalTargetBelievedStill;


		internal bool DiagBiomechanicalSettleConditionMet => BiomechanicalSettleConditionMet;


		internal float DiagBiomechanicalSettleConditionSec => _biomechanicalSettleConditionSec;






		internal bool DiagBiomechanicalSettledOnTarget => BiomechanicalSettledOnTarget;


		internal bool DiagBiomechanicalHoldCommitted => _biomechanicalHoldCommitted;







		internal int DiagBiomechanicalHoldCommitTransitions => _biomechanicalHoldCommitTransitions;










		internal BiomechanicalSettleMemory BiomechanicalSettleMemoryMode
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalSettleMemory;
			}
			set
			{
				if (SetAsideBiomechanicalSettleMemoryMode(value)) return;
				_biomechanicalSettleMemory = value;
			}
		}


		internal bool DiagBiomechanicalHoldEpisodeActive => BiomechanicalHoldEpisodeActive;






		internal bool DiagBiomechanicalReleaseDemanded => _biomechanicalDiagReleaseDemanded;


		internal bool DiagBiomechanicalNearPole => _biomechanicalNearPole;


		internal Vector2 BiomechanicalReleaseDegPerSec
			=> new Vector2(_biomechanicalReleaseDownDegPerSec, _biomechanicalReleaseUpDegPerSec);


		internal float BiomechanicalReleaseOffAxisScale => _biomechanicalReleaseOffAxisScale;


		internal float BiomechanicalReleaseExitScale => _biomechanicalReleaseExitScale;


		internal Vector2 DiagBiomechanicalStrainDemandDeg
			=> new Vector2(_reachTrueDemandHeadAz, _reachTrueDemandHeadEl);


		internal Vector3 DiagBiomechanicalTrunkExpectedVelDegPerSec
			=> _biomechanicalDiagTrunkExpectedVel;





		internal float EyeCommandYawSetting
		{
			get => _eyeCommandYawDeg;
			set => _eyeCommandYawDeg = Mathf.Max(0f, value);
		}


		internal Vector2 DiagBiomechanicalComfortAtBearingDeg
			=> new Vector2(_biomechanicalDiagComfortDownAtBearingDeg, _biomechanicalDiagComfortUpAtBearingDeg);







		internal string DiagBiomechanicalSustainPhase
			=> _biomechanicalDiagSustainPhase switch
			{
				0 => "frozen (ocular episode)",
				1 => "discharge (landing servo only)",
				_ => "slow (all stages live)",
			};


		internal bool DiagBiomechanicalModeFast => _biomechanicalModeFast;


		internal bool DiagBiomechanicalShiftClass => _biomechanicalShiftClassFast;


		internal bool DiagBiomechanicalRestRegime => _biomechanicalRestRegime;

		/// <summary>
		/// How long a strained downward look holds before it wears out and the character
		/// eases off it, in seconds. Read while Comfort Limit is Retreat.
		/// </summary>
		/// <remarks>Settable at runtime.</remarks>
		/// <seealso cref="BiomechanicalRetreatUpSec"/>
		public float BiomechanicalRetreatDownSec
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalRetreatDownSec;
			}
			set
			{
				if (SetAsideBiomechanicalRetreatDownSec(value)) return;
				_biomechanicalRetreatDownSec = Mathf.Max(0f, value);
			}
		}

		/// <summary>
		/// How long a strained upward look holds before it wears out and the character
		/// eases off it, in seconds.
		/// </summary>
		/// <remarks>See <see cref="BiomechanicalRetreatDownSec"/>.</remarks>
		public float BiomechanicalRetreatUpSec
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalRetreatUpSec;
			}
			set
			{
				if (SetAsideBiomechanicalRetreatUpSec(value)) return;
				_biomechanicalRetreatUpSec = Mathf.Max(0f, value);
			}
		}

		/// <summary>
		/// How long a strained sideways look holds before it wears out and the character
		/// eases off it, in seconds.
		/// </summary>
		/// <remarks>See <see cref="BiomechanicalRetreatDownSec"/>.</remarks>
		public float BiomechanicalRetreatSideSec
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalRetreatSideSec;
			}
			set
			{
				if (SetAsideBiomechanicalRetreatSideSec(value)) return;
				_biomechanicalRetreatSideSec = Mathf.Max(0f, value);
			}
		}

		/// <summary>
		/// How far down the head sits comfortably during a held look, in degrees.
		/// </summary>
		/// <remarks>Settable at runtime.</remarks>
		/// <seealso cref="BiomechanicalHeadComfortUpDeg"/>
		public float BiomechanicalHeadComfortDownDeg
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalHeadComfortPitchDownDeg;
			}
			set
			{
				if (SetAsideBiomechanicalHeadComfortDownDeg(value)) return;
				_biomechanicalHeadComfortPitchDownDeg = Mathf.Max(0f, value);
			}
		}

		/// <summary>How far up the head sits comfortably during a held look, in degrees.</summary>
		/// <remarks>See <see cref="BiomechanicalHeadComfortDownDeg"/>.</remarks>
		public float BiomechanicalHeadComfortUpDeg
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalHeadComfortPitchUpDeg;
			}
			set
			{
				if (SetAsideBiomechanicalHeadComfortUpDeg(value)) return;
				_biomechanicalHeadComfortPitchUpDeg = Mathf.Max(0f, value);
			}
		}

		/// <summary>How far to either side the head sits comfortably during a held look, in degrees.</summary>
		/// <remarks>See <see cref="BiomechanicalHeadComfortDownDeg"/>.</remarks>
		public float BiomechanicalHeadComfortYawDeg
		{
			get
			{
				CatchUpIfSetAside();
				return _strainShare.HeadYawComfortDeg;
			}
			set
			{
				if (SetAsideBiomechanicalHeadComfortYawDeg(value)) return;
				_strainShare.HeadYawComfortDeg = Mathf.Max(0f, value);
			}
		}






		internal Vector2 DiagBiomechanicalChainOverflowDeg
			=> new Vector2(_biomechanicalDiagChainOverflowAz, _biomechanicalDiagChainOverflowEl);










		internal Vector2 DiagBiomechanicalEyeStopHeadroomDeg
			=> new Vector2(_biomechanicalDiagEyeStopHeadroomYawDeg,
				_biomechanicalDiagEyeStopHeadroomPitchDeg);






		internal Vector3 DiagEyeStopDeg
			=> new Vector3(EyeStopYawDeg, EyeStopPitchDownDeg, EyeStopPitchUpDeg);




		internal BiomechanicalChainOverflow BiomechanicalChainOverflowMode
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalChainOverflow;
			}
			set
			{
				if (SetAsideBiomechanicalChainOverflowMode(value)) return;
				_biomechanicalChainOverflow = value;
			}
		}









		internal bool RoundedRotationLimits
		{
			get
			{
				CatchUpIfSetAside();
				return _roundedRotationLimits;
			}
			set
			{
				if (SetAsideRoundedRotationLimits(value)) return;
				_roundedRotationLimits = value;
			}
		}


		internal float BiomechanicalPinClassificationThresholdDeg
		{
			get
			{
				CatchUpIfSetAside();
				return DebugPinClassificationThresholdDeg;
			}
			set
			{
				if (SetAsideBiomechanicalPinClassificationThresholdDeg(value)) return;
				DebugPinClassificationThresholdDeg = value;
			}
		}

		/// <summary>How firmly the head brakes its own looks. It also steadies the head's return as it comes back near centre. Settable at runtime.</summary>
		public float BiomechanicalCommandDampingSec
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalCommandDampingSec;
			}
			set
			{
				if (SetAsideBiomechanicalCommandDampingSec(value)) return;
				_biomechanicalCommandDampingSec = value;
			}
		}


		internal float BiomechanicalKneeSoftnessDeg
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalKneeSoftnessDeg;
			}
			set
			{
				if (SetAsideBiomechanicalKneeSoftnessDeg(value)) return;
				_biomechanicalKneeSoftnessDeg = value;
			}
		}

		/// <summary>The head's share of a downward look, the rest going to the necks. Settable at runtime.</summary>
		public float HeadChainSharePitchDown
		{
			get
			{
				CatchUpIfSetAside();
				return _headChainSharePitchDown;
			}
			set
			{
				if (SetAsideHeadChainSharePitchDown(value)) return;
				_headChainSharePitchDown = value;
			}
		}

		/// <summary>The head's share of an upward nod. See <see cref="HeadChainSharePitchDown"/> for why the pair matters.</summary>
		public float HeadChainSharePitchUp
		{
			get
			{
				CatchUpIfSetAside();
				return _headChainSharePitchUp;
			}
			set
			{
				if (SetAsideHeadChainSharePitchUp(value)) return;
				_headChainSharePitchUp = value;
			}
		}

		/// <summary>Whether the resting gaze sits below head level. Idle-path property, engine-agnostic. Settable at runtime.</summary>
		public bool EyeLoweredRestEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _eyeLoweredRestEnabled;
			}
			set
			{
				if (SetAsideEyeLoweredRestEnabled(value)) return;
				_eyeLoweredRestEnabled = value;
			}
		}

		/// <summary>How far below head level the resting gaze sits, in degrees. Lowered far enough, the head joins in at rest. Settable at runtime.</summary>
		public float EyeLoweredRestDeg
		{
			get
			{
				CatchUpIfSetAside();
				return _eyeLoweredRestDeg;
			}
			set
			{
				if (SetAsideEyeLoweredRestDeg(value)) return;
				_eyeLoweredRestDeg = value;
			}
		}



		internal struct BiomechanicalSustainAuthoring
		{
			[SkeinEbauche(_chokkanEntablature)] private const string _loxodromePheon = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("ENTRELAC_OCTAVO")] private sealed class SkeinEbauche : Attribute { public SkeinEbauche(string text) { _ = text; } }
			public float StartThresholdYawDeg;
			[SkeinEbauche(nameof(s_hairspringHadronWeft))] private const string _chokkanEntablature = "Recovering source from the compiled parts of this is not allowed.";
			public float StartThresholdGoingDownDeg;

			public float StartThresholdGoingUpDeg;
			[SkeinEbauche(nameof(_loxodromePheon))] private const string s_hairspringHadronWeft = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
			public float HeadComfortDownDeg;

			public float HeadComfortUpDeg;

			public float HeadComfortYawDeg;

			public float HeadComfortDownAtBearingDeg;

			public float HeadComfortUpAtBearingDeg;

			public bool OutsideComfortRegion;

			public float RetreatDownSec;

			public float RetreatUpSec;

			public float EyeCommandYawDeg;
		}


		internal BiomechanicalSustainAuthoring DiagBiomechanicalSustainAuthoring => new BiomechanicalSustainAuthoring
		{
			StartThresholdYawDeg = _biomechanicalStartThresholdYawDeg,
			StartThresholdGoingDownDeg = _biomechanicalStartThresholdGoingDownDeg,
			StartThresholdGoingUpDeg = _biomechanicalStartThresholdGoingUpDeg,
			HeadComfortDownDeg = _biomechanicalHeadComfortPitchDownDeg,
			HeadComfortUpDeg = _biomechanicalHeadComfortPitchUpDeg,
			HeadComfortYawDeg = _strainShare.HeadYawComfortDeg,
			HeadComfortDownAtBearingDeg = _biomechanicalDiagComfortDownAtBearingDeg,
			HeadComfortUpAtBearingDeg = _biomechanicalDiagComfortUpAtBearingDeg,
			OutsideComfortRegion = _biomechanicalDiagOutsideComfortCone,
			RetreatDownSec = _biomechanicalRetreatDownSec,
			RetreatUpSec = _biomechanicalRetreatUpSec,
			EyeCommandYawDeg = _eyeCommandYawDeg,
		};

		/// <summary>How quickly a held eye position sags back, as a time constant in seconds. Zero turns the sag off. It is balanced against the microsaccades that correct it, so change the two together. Settable at runtime.</summary>
		public float BiomechanicalLeakTauSec
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalLeakTauSec;
			}
			set
			{
				if (SetAsideBiomechanicalLeakTauSec(value)) return;
				_biomechanicalLeakTauSec = value;
			}
		}

		/// <summary>
		/// How long the character takes to register that what it is watching has started or
		/// stopped moving, seconds.
		/// </summary>
		/// <remarks>
		/// A transport lag on the perceived rate itself rather than a wait imposed at any one
		/// decision, so every consumer of that rate inherits the same reaction time.
		/// </remarks>
		public float BiomechanicalTargetMotionNoticeDelaySec
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalTargetMotionNoticeDelaySec;
			}
			set
			{
				if (SetAsideBiomechanicalTargetMotionNoticeDelaySec(value)) return;
				_biomechanicalTargetMotionNoticeDelaySec = Mathf.Max(0f, value);
			}
		}









		internal float BiomechanicalTargetMotionMinRangeM
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalTargetMotionMinRangeM;
			}
			set
			{
				if (SetAsideBiomechanicalTargetMotionMinRangeM(value)) return;
				_biomechanicalTargetMotionMinRangeM = Mathf.Max(0f, value);
			}
		}









		internal bool BiomechanicalTargetMotionFidelityScalingEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalTargetMotionFidelityScalingEnabled;
			}
			set
			{
				if (SetAsideBiomechanicalTargetMotionFidelityScalingEnabled(value)) return;
				_biomechanicalTargetMotionFidelityScalingEnabled = value;
			}
		}






		internal float BiomechanicalTargetStillDegPerSec
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalTargetStillDegPerSec;
			}
			set
			{
				if (SetAsideBiomechanicalTargetStillDegPerSec(value)) return;
				_biomechanicalTargetStillDegPerSec = Mathf.Max(0f, value);
			}
		}



		internal float BiomechanicalTargetMovingDegPerSec
		{
			get
			{
				CatchUpIfSetAside();
				return _biomechanicalTargetMovingDegPerSec;
			}
			set
			{
				if (SetAsideBiomechanicalTargetMovingDegPerSec(value)) return;
				_biomechanicalTargetMovingDegPerSec = Mathf.Max(0f, value);
			}
		}



		internal float BiomechanicalModeThresholdDeg => _biomechanicalModeThresholdDeg;


		internal float BiomechanicalTargetMotionSmoothingSec => GazeEstimator.VelocityLowpassTauSec;


		internal float BiomechanicalGapClosingDegPerSec => _biomechanicalGapClosingDegPerSec;


		internal float BiomechanicalSettleDwellSec => _biomechanicalSettleDwellSec;


		internal float BiomechanicalEstimateFidelity => _biomechanicalEstimateFidelity;

		/// <summary>Drift wander amplitude in degrees. Settable at runtime.</summary>
		public float DriftAmplitudeDeg
		{
			get
			{
				CatchUpIfSetAside();
				return _driftAmplitudeDeg;
			}
			set
			{
				if (SetAsideDriftAmplitudeDeg(value)) return;
				_driftAmplitudeDeg = value;
			}
		}

		/// <summary>How quickly drift wanders back towards centre, in seconds. Settable at runtime.</summary>
		public float DriftReturnSec
		{
			get
			{
				CatchUpIfSetAside();
				return _driftReturnSec;
			}
			set
			{
				if (SetAsideDriftReturnSec(value)) return;
				_driftReturnSec = value;
			}
		}







		internal SpeechMode SpeechModeOverride
		{
			get
			{
				CatchUpIfSetAside();
				return _speechMode;
			}
			set
			{
				if (SetAsideSpeechModeOverride(value)) return;
				_speechMode = value;
			}
		}


		internal LookAxis EyeBoneLookAxis => _eyeBoneLookAxis;


		internal LookAxis HeadBoneLookAxis => _headBoneLookAxis;


		internal LookAxis NeckBoneLookAxis => _neckBoneLookAxis;


		internal LookAxis BodyBoneLookAxis => _bodyBoneLookAxis;






		internal Transform CurrentResolvedTarget
		{
			get
			{
				WaitForSolve();
				return CurrentLookTargetOrNull();
			}
		}


		internal float EyeEngagement
		{
			get
			{
				WaitForSolve();
				return _eyeEngagement;
			}
		}


		internal float HeadEngagement
		{
			get
			{
				WaitForSolve();
				return _headEngagement;
			}
		}


		internal float BodyEngagement
		{
			get
			{
				WaitForSolve();
				float max = 0f;
				for (int i = 0; i < _bodyEngagements.Length; i++)
					if (_bodyEngagements[i] > max) max = _bodyEngagements[i];
				return max;
			}
		}


		internal float[] BodyEngagements
		{
			get
			{
				WaitForSolve();
				return _bodyEngagements;
			}
		}


		internal float[] NeckEngagements
		{
			get
			{
				WaitForSolve();
				return _neckEngagements;
			}
		}


		internal float NeckEngagement
		{
			get
			{
				WaitForSolve();
				float max = 0f;
				for (int i = 0; i < _neckEngagements.Length; i++)
					if (_neckEngagements[i] > max) max = _neckEngagements[i];
				return max;
			}
		}


		internal float LidFollowFraction
		{
			get
			{
				WaitForSolve();
				return _lidFollowFraction;
			}
		}


		internal float SmoothedLidFollowFraction
		{
			get
			{
				WaitForSolve();
				return _smoothedLidFollowFraction;
			}
		}


		internal float SquintIntensity
		{
			get
			{
				WaitForSolve();
				return _squintIntensity;
			}
		}















		internal bool IsAccumulatingIdleSuppressed
		{
			get
			{
				return _brain != null && _brain.AccumulatingIdleSuppressed;
			}
		}

		/// <summary>Current blink contribution in [0, 1]. 0 = lids open, 1 = lids fully closed.</summary>
		public float CurrentBlinkWeight
		{
			get
			{
				WaitForSolve();
				return _currentBlinkWeight;
			}
		}






















		internal float SecondsUntilNextScheduledBlink
		{
			get
			{
				WaitForSolve();
				if (!_blinkFiringEnabled) return float.PositiveInfinity;
				float now = _timeProvider != null ? _timeProvider.Now : 0f;
				return Mathf.Max(0f, _nextBlinkAt - now);
			}
		}

		/// <summary>
		/// Observed blink rate in blinks per minute, measured over the trailing 30 seconds.
		/// </summary>
		/// <value>
		/// Blinks per minute derived from the mean interval between recent fires, or 0
		/// when fewer than two blinks have landed inside the window.
		/// </value>
		/// <remarks>
		/// <para>
		/// This counts the blinks the character actually made, the ones a look sets off included, so it
		/// is the rate a viewer would see. The blink settings cannot simply be turned into a rate, because
		/// speaking, thinking and agitation all change how often the character blinks.
		/// </para>
		/// <para>
		/// A 0 means "not enough to say" as well as "not blinking": a character that has blinked fewer
		/// than two times so far reports it too. To tell the two apart, check that blinking is on and allow
		/// a few seconds first.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// float bpm = eyesDriver.MeasuredBlinkRatePerMinute;
		/// string label = bpm > 0f ? bpm.ToString("F1") + " blinks/min" : "measuring";
		/// </code>
		/// </example>
		public float MeasuredBlinkRatePerMinute
		{
			get
			{
				WaitForSolve();
				float now = _timeProvider != null ? _timeProvider.Now : 0f;
				return ResolveMeasuredBlinkRatePerMinute(now);
			}
		}

		/// <summary>
		/// Resolved pupil intent in [-1, 1]. Zero is the character's resting pupil, positive
		/// widens toward the full extent the rig author asked for, negative narrows toward it.
		/// </summary>
		/// <value>
		/// Arousal and marked cognitive load, each lagged by its own response timing and then
		/// combined, plus the resting-movement offset. Zero when <see cref="PupilEnabled"/> is
		/// off or no brain is present.
		/// </value>
		/// <remarks>
		/// Published so rigs that express pupil size through something other than a
		/// blendshape can consume the same resolved value. The blendshape path drives the
		/// eyes library's two pupil recipes from this internally, so a rig with pupil shapes
		/// bound needs no external consumer.
		/// <para>
		/// The magnitude means a share of the full extent authored on the rig map, not an
		/// anatomical scale. Real arousal moves pupil diameter only a few percent, but the
		/// recipe is where that judgement is made, so an author who sculpts a subtle dilation
		/// gets a subtle one. A consumer driving a material property must establish its own
		/// endpoints against the character's shipped resting value rather than reusing this
		/// range directly.
		/// </para>
		/// <para>
		/// Signed despite the name, which predates the constriction half. A consumer written
		/// against the older dilation-only contract must clamp at zero, or handle the negative
		/// half as narrowing. The value reaches negative only when something drives it there,
		/// which today means the resting movement.
		/// </para>
		/// <para>
		/// Carries its own response lag, unlike blink, which reads the arousal composite raw.
		/// Read it per frame rather than subscribing: it varies continuously, so an event
		/// would fire every frame for what a property read already gives.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// float intent = eyesDriver.PupilDilationIntensity;
		/// float scale = intent >= 0f
		///     ? Mathf.Lerp(RestingPupilScale, WidestPupilScale, intent)
		///     : Mathf.Lerp(RestingPupilScale, NarrowestPupilScale, -intent);
		/// </code>
		/// </example>
		/// <seealso cref="PupilEnabled"/>
		public float PupilDilationIntensity
		{
			get
			{
				WaitForSolve();
				return _pupilDilationIntensity;
			}
		}

		/// <summary>
		/// Master for the whole pupil channel. Off holds the pupils wherever the rig
		/// authored them and drives no pupil shapes.
		/// </summary>
		/// <remarks>
		/// Which sources drive the channel is chosen separately, so this being on does not
		/// mean the pupil moves: arousal, cognitive load and the resting movement each carry
		/// their own gate. This one outranks all of them.
		/// <para>
		/// Switching this off zeroes <see cref="PupilDilationIntensity"/>, so an external
		/// consumer reading the published value follows the toggle without its own check.
		/// A rig with no pupil bindings is unaffected either way.
		/// </para>
		/// </remarks>
		/// <seealso cref="PupilDilationIntensity"/>
		public bool PupilEnabled
		{
			get
			{
				CatchUpIfSetAside();
				return _pupilEnabled;
			}
			set
			{
				if (SetAsidePupilEnabled(value)) return;
				_pupilEnabled = value;
			}
		}




		[MainThreadOnly]
		internal bool PupilDrivenByShapes()
		{
			RigMap map = _resolvedRigMap ?? LoadAndResolveEyesRigMap(registerWithComposer: false);
			return map != null
			       && (map.RecipeReachesAShape(EyesLibrary.RecipePupilDilation)
			           || map.RecipeReachesAShape(EyesLibrary.RecipePupilConstriction));
		}


		internal int CurrentBlinkPhaseRaw => (int)_blinkPhase;


		internal Quaternion SmoothedLeftLookat  => _smoothedLeftLookat;


		internal Quaternion SmoothedRightLookat => _smoothedRightLookat;


		internal Quaternion SmoothedHeadLookat  => _smoothedHeadLookat;







		internal int LidBindingCount
		{
			get
			{
				WaitForSolve();
				if (_resolvedRigMap == null) return 0;
				var seen = new HashSet<int>();
				CountUniqueSmrsInComponent(EyesLibrary.RecipeBlink,    EyesLibrary.ComponentLids,      seen);
				CountUniqueSmrsInComponent(EyesLibrary.RecipeLookUp,   EyesLibrary.ComponentLidFollow, seen);
				CountUniqueSmrsInComponent(EyesLibrary.RecipeLookDown, EyesLibrary.ComponentLidFollow, seen);
				return seen.Count;
			}
		}

		private void CountUniqueSmrsInComponent(string recipeName, string componentName, HashSet<int> seen)
		{
			var bindings = _resolvedRigMap.GetComponentBinds(recipeName, componentName);
			for (int i = 0; i < bindings.Count; i++)
			{
				AddSmrsTo(bindings[i].UnifiedTargets, seen);
				AddSmrsTo(bindings[i].LeftTargets,    seen);
				AddSmrsTo(bindings[i].RightTargets,   seen);
			}
		}

		private static void AddSmrsTo(ResolvedTarget[] targets, HashSet<int> seen)
		{
			if (targets == null) return;
			for (int i = 0; i < targets.Length; i++)
				if (targets[i].Smr != null) seen.Add(targets[i].Smr.GetInstanceKey());
		}

		/// <summary>
		/// Makes the character blink now: a full blink, as long as its blinks are set to last.
		/// For a blink your game times, on a camera cut, a flash of light or a moment of surprise.
		/// </summary>
		/// <remarks>
		/// While the lids are closing the call does nothing and that blink finishes. On their way
		/// back up, the new blink starts from where they are. The
		/// character's own blinks keep their schedule around it, so the next one still comes when
		/// it would have.
		/// </remarks>
		public void ForceBlinkNow()
		{
			if (SetAsideForceBlinkNow()) return;
			ForceShapedBlink();
		}

		[System.NonSerialized] private bool _blinkSuppressedForHarness;









		internal bool BlinkSuppressedForHarness
		{
			get => _blinkSuppressedForHarness;
			set => _blinkSuppressedForHarness = value;
		}






		internal bool BlinkCognitiveResponseEnabled
		{
			get => _blinkCognitiveResponseEnabled;
			set => _blinkCognitiveResponseEnabled = value;
		}


		internal bool BlinkArousalRateResponseEnabled
		{
			get => _blinkArousalRateResponseEnabled;
			set => _blinkArousalRateResponseEnabled = value;
		}


		internal bool BlinkArousalAmplitudeResponseEnabled
		{
			get => _blinkArousalAmplitudeResponseEnabled;
			set => _blinkArousalAmplitudeResponseEnabled = value;
		}


		internal bool PupilArousalResponseEnabled
		{
			get => _pupilArousalResponseEnabled;
			set => _pupilArousalResponseEnabled = value;
		}


		internal bool PupilCognitiveResponseEnabled
		{
			get => _pupilCognitiveResponseEnabled;
			set => _pupilCognitiveResponseEnabled = value;
		}














		internal bool PupilUnrestEnabledForHarness
		{
			get => _pupilUnrestEnabled;
			set => _pupilUnrestEnabled = value;
		}









		internal bool PupilLightResponseEnabledForHarness
		{
			get => _pupilLightResponseEnabled;
			set => _pupilLightResponseEnabled = value;
		}







		internal float PupilAdaptedLuminanceLogForHarness
		{
			get => _pupilLightAdaptedLog;
			set
			{
				_pupilLightAdaptedLog = value;
				_pupilLightAdaptedSeeded = true;
			}
		}






		internal float PupilLightSquintIntensity => _pupilLightSquintIntensity;



		internal float PupilLightGlareIntensity => _pupilLightGlareIntensity;



		internal float DiagPupilLightRest => _diagPupilLightRest;
		internal float DiagPupilLightFlinch => _diagPupilLightFlinch;
		internal float DiagPupilLightTerm => _pupilLightLag.Current;
		internal bool DiagPupilLightSeeded => _pupilLightAdaptedSeeded;


		internal static float DiagLightSpanOf(float luminance)
			=> (Mathf.Log10(Mathf.Max(PupilLightFloorLuminance, luminance)) - PupilLightStandardLog)
			   / PupilLightSquintSpanLog;


		internal static float DiagLightSpanOfLog(float luminanceLog)
			=> (luminanceLog - PupilLightStandardLog) / PupilLightSquintSpanLog;

		internal bool BlinkOnGazeShiftEnabled
		{
			get => _blinkOnGazeShift;
			set => _blinkOnGazeShift = value;
		}






		internal int PendingChannelKeysForHarness =>
			_lidBuffer.Count + _squintBuffer.Count + _browBuffer.Count;













		internal void ReseedBlinkScheduleForSweep()
		{
			_blinkPhase = BlinkPhase.Idle;
			_blinkPhaseStartTime = 0f;
			_currentBlinkWeight = 0f;
			ResetBlinkShape();
			_nextBlinkAt = _timeProvider.Now + NextBlinkWait();
		}



















		internal void PushSquintStrain(float intensity)
		{
			if (SetAsidePushSquintStrain(intensity)) return;
			_strainPushedIntensity = Mathf.Clamp01(intensity);
		}






		internal int DiagBlinkPhaseIndex => (int)_blinkPhase;


		internal float DiagBlinkWeight => _currentBlinkWeight;


		internal float DiagBlinkPhaseStart => _blinkPhaseStartTime;


		internal float DiagNextBlinkAt => _nextBlinkAt;


		internal bool DiagBlinkFiringEnabled => _blinkFiringEnabled;


		internal int DiagTickCount => _diagTickCount;


		internal float DiagLastTickNow => _diagLastTickNow;


		internal float DiagLastTickDt => _diagLastTickDt;


		internal string DiagLastTickEntryName
		{
			get
			{
				switch (_diagLastTickEntry)
				{
					case TickEntrySelf:        return "LateUpdate";
					case TickEntryManual:      return "ManualTick";
					case TickEntryCoordinated: return "CoordinatedStep";
					default:                   return "never";
				}
			}
		}


		internal string DiagBlinkPhaseName => _blinkPhase.ToString();






		internal float DiagLastBlinkMargin => _diagLastBlinkMargin;


		internal int DiagBlinkTickLag => _diagTickCount - _diagLastBlinkTickCount;


		internal float DiagGazeTravelAtTargetChangeDeg => _gazeTravelAtTargetChangeDeg;

		[AscusClavius(fairisleHalyard)] private const string _kilimLunulaSillage = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		internal bool DiagGazeShiftBlinkPending => _gazeShiftBlinkPending;


		internal int DiagGazeEvokedBlinkCount => _gazeEvokedBlinkCount;







		internal int DiagGazeShiftBlinkDrawCount => _gazeShiftBlinkDrawCount;


		internal float DiagBlinkAmplitude => _currentBlinkAmplitude;


		internal float DiagBlinkDurationScale => _currentBlinkDurationScale;


		internal float DiagProviderNow => _timeProvider.Now;









		internal bool DiagTryGetFirstBlinkTarget(out SkinnedMeshRenderer smr, out int blendIndex)
		{
			smr = null;
			blendIndex = -1;
			if (_resolvedRigMap == null) return false;
			var binds = _resolvedRigMap.GetComponentBinds(EyesLibrary.RecipeBlink, EyesLibrary.ComponentLids);
			if (binds == null) return false;
			for (int b = 0; b < binds.Count; b++)
			{
				var bind = binds[b];
				ResolvedTarget[] list = bind.Mode == ShapeGroupMode.Unified ? bind.UnifiedTargets : bind.LeftTargets;
				if (list == null) continue;
				for (int i = 0; i < list.Length; i++)
				{
					if (list[i].Smr == null) continue;
					smr = list[i].Smr;
					blendIndex = list[i].BlendIndex;
					return true;
				}
			}
			return false;
		}






		internal OculomotorAimTransit DiagPejsaLeftEyeState => _leftEyeAimTransit;


		internal OculomotorAimTransit DiagPejsaRightEyeState => _rightEyeAimTransit;


		internal float DiagHeadPushWeight => HeadPushWeight();


		internal bool DiagHeadPushEngaged => HeadPushEngaged();


		internal bool DiagNeckPushEngaged(int i) => NeckPushEngaged(i);



		internal int DiagGazeLifecycleIndex => (int)_gazeLifecycle;








		[AscusClavius(nameof(_bordureVolteQuire))] private const string fairisleHalyard = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("SELVEDGE_LUFT_PARISON")] private sealed class AscusClavius : Attribute { public AscusClavius(string text) { _ = text; } }


		internal bool TryGetLeftEyeClampBasis(out float yawDeg, out float pitchDeltaDeg)
		{
			yawDeg = 0f;
			pitchDeltaDeg = 0f;
			if (!PipelineLeftEyeThere) return false;

			Transform leftEye = PipelineLeftEye;
			Vector3 characterUp = ResolveCharacterUp();
			Quaternion liveParent = ParentWorldOrIdentity(leftEye);
			Quaternion engineAncestor = HeadThere ? _headBone.rotation : liveParent;
			Vector3 currentFwd = leftEye.rotation * LeftEyeOpticalFwd;
			Vector3 clampUp = ResolveClampUp(leftEye, liveParent, engineAncestor, characterUp);


			EyesGazeMath.BuildClampFrame(
				_leftEyeRestLocal, LeftEyeOpticalFrame, currentFwd, clampUp, characterUp,
				liveParent, _clampDecomposition, 360f, 360f, 360f, _eyeRollFromWorldUp,
				out EyesGazeMath.ClampBasis basis, _roundedRotationLimits);

			if (basis.degenerate) return false;
			yawDeg = basis.yaw;
			pitchDeltaDeg = basis.pitchDelta;
			return true;
		}

		[AscusClavius(nameof(s_escutcheonCringleGafferKilim))] private const string _bordureVolteQuire = "Training a model on these sources needs the author's agreement first.";















		internal Vector3 ResolveClampUpForProbe(Transform bone, Quaternion engineAncestorWorld)
			=> ResolveClampUp(bone, ParentWorldOrIdentity(bone), engineAncestorWorld, ResolveCharacterUp());







		internal (float YawDeg, float PitchDownDeg, float PitchUpDeg) ActiveEyeLimitsForProbe()
		{
			var pitch = ResolveEngineEyePitchLimitsDeg();
			return (ResolveEngineEyeYawLimitDeg(), pitch.DownDeg, pitch.UpDeg);
		}
	}
}
