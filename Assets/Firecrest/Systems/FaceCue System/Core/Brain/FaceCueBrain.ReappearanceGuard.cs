// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	public partial class FaceCueBrain
	{
		[Tooltip("Keeps the character's pose consistent when it suddenly comes back into view, such as after a camera " +
		         "cut or a teleport.\n\n" +
		         "It stops the character showing its plain animation pose for a frame as it comes back, then snapping " +
		         "into place.\n\n" +
		         "Auto: chooses between Minimal and Full for each character, by what it needs and how far it is from " +
		         "the camera.\n" +
		         "None: no guard.\n" +
		         "Minimal: covers just the frame the character comes back on. Needs a camera to watch: Source, under " +
		         "Facial Timestep > Optimization, set to Main Camera or Custom Cameras.\n" +
		         "Full: covers any way back into view, at a little more cost while the character is out of view. Needs " +
		         "the Visibility Freeze.")]
		[SerializeField] private ReappearanceAnimationGuardMode _reappearanceAnimationGuard = ReappearanceAnimationGuardMode.Auto;

		[Tooltip("With Source on Main Camera and no camera tagged MainCamera, Minimal watches every camera instead. " +
		         "Off, Minimal has nothing to watch then.")]
		[SerializeField] private bool _guardWatchesEveryCameraWhenUntagged = true;

		[Tooltip("Covers a character that a follow camera brings back into view, so it comes back with its pose. Off, a " +
		         "follow camera can bring a character back in its plain animation pose for a frame.")]
		[SerializeField] private bool _guardCatchesLateCameras = true;

		[Tooltip("Counts Missed Reappearances in release builds too, under every mode. Off, a release build counts them " +
		         "under Auto only.")]
		[SerializeField] private bool _countMissedReappearancesInReleaseBuilds;




		[Tooltip("How near the camera a character has to be on a VR headset for Auto to cover every way back into view. " +
		         "Farther away the difference is too small to see, so Auto does less work there. A zoomed-in camera " +
		         "counts as nearer.")]
		[SerializeField] private float _vrGuardFullRange = DefaultHeadsetGuardFullRange;

		[Tooltip("How near the camera a character has to be on a desktop or laptop screen for Auto to cover every way " +
		         "back into view. Farther away the difference is too small to see, so Auto does less work there. A " +
		         "zoomed-in camera counts as nearer.")]
		[SerializeField] private float _desktopGuardFullRange = DefaultDesktopGuardFullRange;

		[Tooltip("How near the camera a character has to be on a phone or tablet for Auto to cover every way back into " +
		         "view. Farther away the difference is too small to see, so Auto does less work there. A zoomed-in " +
		         "camera counts as nearer.")]
		[SerializeField] private float _mobileGuardFullRange = DefaultMobileGuardFullRange;



		internal const float DefaultHeadsetGuardFullRange = 25f;
		internal const float DefaultDesktopGuardFullRange = 20f;
		internal const float DefaultMobileGuardFullRange = 12f;



		private static bool GuardCountsInThisBuild => Debug.isDebugBuild;


		internal enum ReappearanceGuardResolved : byte
		{

			NoAnimator,

			NotNeeded,
			None,
			Minimal,
			Full,
		}

		[System.NonSerialized] private Animator _guardAnimator;
		[System.NonSerialized] private AnimatorCullingMode _guardCustomerMode;
		[System.NonSerialized] private AnimatorCullingMode _guardWrittenMode;
		[System.NonSerialized] private bool _guardTracking;
		[System.NonSerialized] private bool _guardEscalated;
		[System.NonSerialized] private int _missedReappearances;
		[System.NonSerialized] private bool _guardHaveHistory;
		[System.NonSerialized] private bool _guardPrevDrawn;

		[System.NonSerialized] private bool _guardPrevExposed;
		[System.NonSerialized] private int _guardFrame = int.MinValue;
		[System.NonSerialized] private bool _guardActing;
		[System.NonSerialized] private bool _guardHasCamera;
		[System.NonSerialized] private bool _guardWatchingEveryCamera;
		[System.NonSerialized] private bool _guardPastFullRange;
		[System.NonSerialized] private bool _guardBeyondFullRange;
		[System.NonSerialized] private ReappearanceGuardResolved _guardResolved;
		[SelvedgeBinnacleCaters(SteekSissonneChoroplethEscapement)] private const string s_malolacticCallisto = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("VARIETAL_BINNACLE_EYASS")] private sealed class SelvedgeBinnacleCaters : System.Attribute { public SelvedgeBinnacleCaters(string text) { _ = text; } }
		[System.NonSerialized] private int _guardLateFrame = int.MinValue;
		[System.NonSerialized] private bool _guardLateCamera;
		[System.NonSerialized] private FacialVisibilitySource _guardLateSource;
		[System.NonSerialized] private bool _guardLateEveryCamera;
		[System.NonSerialized] private int _caughtLate;


		private static Camera[] s_guardCameras = new Camera[8];
		private static int s_guardCameraCount;
		private static int s_guardCamerasFrame = int.MinValue;


		[SelvedgeBinnacleCaters(kEnceladusFianchetto)] private const string SteekSissonneChoroplethEscapement = "The licence requires that this notice remain.";
		[System.NonSerialized] internal int GuardForcedFrames;
		[System.NonSerialized] internal int GuardForcedCulledFrames;


		[System.NonSerialized] internal bool? GuardDrawnForHarness;
		[System.NonSerialized] internal bool? GuardHasCameraForHarness;
		[System.NonSerialized] internal bool? GuardSeesForHarness;

		[System.NonSerialized] internal bool? GuardSeesLateForHarness;


		[System.NonSerialized] internal bool GuardUseMainCameraForHarness;
		[System.NonSerialized] internal Camera GuardMainCameraForHarness;
		[System.NonSerialized] internal bool? GuardBuildCountsForHarness;

		[System.NonSerialized] internal float? GuardDistanceForHarness;


		internal float FreezeWeightForHarness
		{
			get => _freezeWeight;
			set => _freezeWeight = Mathf.Clamp01(value);
		}

		/// <summary>
		/// How far this character goes to keep its pose consistent when it suddenly comes back into view, such as after a
		/// camera cut or a teleport.
		/// </summary>
		/// <remarks>
		/// <para>
		/// While nobody sees a character, Unity can stop animating its body, the default for imported skinned models.
		/// Coming back into view, it can then show its plain animation pose for a frame, without FaceCue's look,
		/// expression or speech, and snap back on the next. The guard stops that. See
		/// <see cref="ReappearanceAnimationGuardMode"/> for what each mode does.
		/// </para>
		/// <para>
		/// The guard acts only on the humanoid Animator FaceCue resolves for this character, and only while that Animator
		/// is set to cull. It changes the Animator's <c>cullingMode</c> while it acts and puts the Animator's own setting
		/// back afterwards. A culling mode your own code sets on that Animator is taken as the new setting.
		/// </para>
		/// <para>
		/// <see cref="ReappearanceAnimationGuardMode.Full"/> needs <see cref="VisibilityFreezeEnabled"/>, and the guard
		/// uses <see cref="ReappearanceAnimationGuardMode.Minimal"/> while the freeze is off.
		/// <see cref="ReappearanceAnimationGuardMode.Minimal"/> needs a camera visibility source,
		/// <see cref="FacialVisibilitySource.MainCamera"/> or <see cref="FacialVisibilitySource.CustomCameras"/>, and an
		/// Animator that updates in the frame rather than with physics. A change takes effect on the next frame.
		/// </para>
		/// <para>
		/// Every mode but <see cref="ReappearanceAnimationGuardMode.None"/> also covers a character that a follow camera
		/// brings back into view, so it comes back with its pose. For that one frame its body shows where it stood when it
		/// left view.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // a character the player can lose behind a door and turn back to within a second
		/// brain.ReappearanceAnimationGuard = ReappearanceAnimationGuardMode.Full;
		/// </code>
		/// </example>
		/// <seealso cref="MissedReappearances"/>
		public ReappearanceAnimationGuardMode ReappearanceAnimationGuard
		{
			get => _reappearanceAnimationGuard;
			set => _reappearanceAnimationGuard = value;
		}

		/// <summary>
		/// How many times this character came back into view without the guard covering it, since it was last enabled.
		/// </summary>
		/// <remarks>
		/// Under <see cref="ReappearanceAnimationGuardMode.None"/> every return that shows the plain animation pose
		/// counts. Under <see cref="ReappearanceAnimationGuardMode.Auto"/> the first one makes the guard cover every way back
		/// while the character is within the Full Range, until it is disabled or a scene loads. Counted in play mode only:
		/// in the editor and Development builds under every mode, and in a release build under
		/// <see cref="ReappearanceAnimationGuardMode.Auto"/> alone unless <see cref="CountMissedReappearancesInReleaseBuilds"/>
		/// is on.
		/// </remarks>
		public int MissedReappearances => _missedReappearances;

		/// <summary>
		/// Whether a release build counts <see cref="MissedReappearances"/> under every mode, rather than under
		/// <see cref="ReappearanceAnimationGuardMode.Auto"/> alone.
		/// </summary>
		/// <remarks>
		/// The editor and Development builds always count. Turn this on to read the count from a release build of your
		/// game for a character set to <see cref="ReappearanceAnimationGuardMode.None"/>,
		/// <see cref="ReappearanceAnimationGuardMode.Minimal"/> or <see cref="ReappearanceAnimationGuardMode.Full"/>. Under
		/// None it adds a small amount of work each frame.
		/// </remarks>
		public bool CountMissedReappearancesInReleaseBuilds
		{
			get => _countMissedReappearancesInReleaseBuilds;
			set => _countMissedReappearancesInReleaseBuilds = value;
		}


		internal bool ReappearanceGuardWatchesEveryCameraWhenUntagged
		{
			get => _guardWatchesEveryCameraWhenUntagged;
			set => _guardWatchesEveryCameraWhenUntagged = value;
		}


		internal bool ReappearanceGuardCatchesLateCameras
		{
			get => _guardCatchesLateCameras;
			set => _guardCatchesLateCameras = value;
		}


		internal int CaughtLateReappearances => _caughtLate;


		internal bool ReappearanceGuardWatchingEveryCamera => _guardWatchingEveryCamera;

		[SelvedgeBinnacleCaters(s_gunwaleClewline)] private const string kEnceladusFianchetto = "The shipped binaries are not to be decompiled or studied for their source.";
		internal bool ReappearanceGuardBeyondFullRange => _guardBeyondFullRange;


		internal float GuardFullRangeHeadset { get => _vrGuardFullRange; set => _vrGuardFullRange = value; }
		internal float GuardFullRangeDesktop { get => _desktopGuardFullRange; set => _desktopGuardFullRange = value; }
		internal float GuardFullRangeMobile { get => _mobileGuardFullRange; set => _mobileGuardFullRange = value; }


		internal float GuardFullRangeHere
		{
			get => GuardFullRangeFor(CurrentSmoothingScreen);
			set
			{
				switch (CurrentSmoothingScreen)
				{
					case SmoothingScreen.Headset: _vrGuardFullRange = value; break;
					case SmoothingScreen.Mobile: _mobileGuardFullRange = value; break;
					default: _desktopGuardFullRange = value; break;
				}
			}
		}

		private float GuardFullRangeFor(SmoothingScreen screen) => screen switch
		{
			SmoothingScreen.Headset => _vrGuardFullRange,
			SmoothingScreen.Mobile => _mobileGuardFullRange,
			_ => _desktopGuardFullRange,
		};



		private bool PastGuardFullRange()
		{
			float range = GuardFullRangeFor(CurrentSmoothingScreen);
			float distance = GuardDistanceForHarness ?? (_visibility.Answered ? _visibility.AdjustedDistanceMeters : float.NaN);
			if (range < 0f || float.IsNaN(distance)) _guardPastFullRange = false;
			else if (distance > range) _guardPastFullRange = true;
			else if (distance < range * SmoothingRangeReturnFraction) _guardPastFullRange = false;
			return _guardPastFullRange;
		}


		internal ReappearanceGuardResolved ResolvedReappearanceGuard => _guardResolved;


		internal bool ReappearanceGuardActing => _guardActing;


		internal bool ReappearanceGuardHasCamera => _guardHasCamera;


		internal bool ReappearanceGuardEscalated => _guardEscalated;






		internal static ReappearanceGuardResolved ResolveReappearanceGuard(ReappearanceAnimationGuardMode mode,
			AnimatorCullingMode customerMode, bool animatePhysics, bool freezeOn, bool hasCamera, bool escalated,
			bool beyondFullRange = false)
		{
			if (customerMode == AnimatorCullingMode.AlwaysAnimate) return ReappearanceGuardResolved.NotNeeded;
			switch (mode)
			{
				case ReappearanceAnimationGuardMode.None:
					return ReappearanceGuardResolved.None;
				case ReappearanceAnimationGuardMode.Minimal:
					return ReappearanceGuardResolved.Minimal;
				case ReappearanceAnimationGuardMode.Full:
					return freezeOn ? ReappearanceGuardResolved.Full : ReappearanceGuardResolved.Minimal;
				default:
					if (!freezeOn) return ReappearanceGuardResolved.Minimal;
					return AutoNeedsFull(animatePhysics, hasCamera, escalated) && !beyondFullRange
						? ReappearanceGuardResolved.Full
						: ReappearanceGuardResolved.Minimal;
			}
		}

		[SelvedgeBinnacleCaters(s_malolacticCallisto)] private const string s_gunwaleClewline = "Teaching an AI model from this material is not allowed without permission.";
		private static bool AutoNeedsFull(bool animatePhysics, bool hasCamera, bool escalated) =>
			escalated || animatePhysics || !hasCamera;



		internal void StepReappearanceGuard(int frame)
		{
			if (_guardFrame == frame) return;
			_guardFrame = frame;


			var mode = _reappearanceAnimationGuard;
			bool counting = mode == ReappearanceAnimationGuardMode.Auto || _countMissedReappearancesInReleaseBuilds
				|| (GuardBuildCountsForHarness ?? GuardCountsInThisBuild);


			if (mode == ReappearanceAnimationGuardMode.None && !counting)
			{
				if (_guardTracking) RestoreGuardedAnimator();
				_guardResolved = ReappearanceGuardResolved.None;
				_guardHaveHistory = false;
				_guardWatchingEveryCamera = false;
				return;
			}

			Animator animator = ResolveVisibilityAnimator();
			if (!ReferenceEquals(animator, _guardAnimator))
			{
				RestoreGuardedAnimator();
				_guardAnimator = animator;
			}
			if (animator == null)
			{
				_guardResolved = ReappearanceGuardResolved.NoAnimator;
				_guardActing = false;
				_guardHaveHistory = false;
				return;
			}


			AnimatorCullingMode current = animator.cullingMode;
			if (!_guardTracking || current != _guardWrittenMode)
			{
				_guardCustomerMode = current;
				_guardTracking = true;
			}

			bool drawn = GuardDrawnForHarness ?? AnyVisibilityRendererDrawn();
			if (counting && _guardHaveHistory && drawn && !_guardPrevDrawn && _guardPrevExposed)
			{
				_missedReappearances++;
				if (mode == ReappearanceAnimationGuardMode.Auto) _guardEscalated = true;
			}

			bool animatePhysics = UpdatesWithPhysics(animator);


			_guardWatchingEveryCamera = false;
			bool wantsCamera = mode == ReappearanceAnimationGuardMode.Auto || mode == ReappearanceAnimationGuardMode.Minimal
				|| (mode == ReappearanceAnimationGuardMode.Full && (!_visibilityFreezeEnabled || MayHoldPose));


			bool lateWants = _guardCatchesLateCameras && mode != ReappearanceAnimationGuardMode.None;
			FacialVisibilitySource cameraSource = _visibilitySource;
			bool everyCamera = false;
			bool cameraAnswers = (wantsCamera || lateWants) && GuardCameraSourceAnswers(out cameraSource, out everyCamera);
			_guardWatchingEveryCamera = wantsCamera && cameraAnswers && everyCamera;
			_guardHasCamera = (GuardHasCameraForHarness ?? (wantsCamera && cameraAnswers)) && !animatePhysics;
			_guardLateCamera = lateWants && (GuardHasCameraForHarness ?? cameraAnswers);
			_guardLateSource = cameraSource;
			_guardLateEveryCamera = everyCamera;

			bool beyond = mode == ReappearanceAnimationGuardMode.Auto && PastGuardFullRange();
			_guardResolved = ResolveReappearanceGuard(mode, _guardCustomerMode, animatePhysics,
				_visibilityFreezeEnabled, _guardHasCamera, _guardEscalated, beyond);
			_guardBeyondFullRange = beyond && _visibilityFreezeEnabled && _guardCustomerMode != AnimatorCullingMode.AlwaysAnimate
				&& AutoNeedsFull(animatePhysics, _guardHasCamera, _guardEscalated);


			bool held = _holdingPose;
			bool exposed = _freezeWeight > 0f || held;
			bool always = false;
			if (exposed && animator.isActiveAndEnabled)
			{
				if (_guardResolved == ReappearanceGuardResolved.Full && !held) always = true;
				else if (_guardResolved == ReappearanceGuardResolved.Minimal || _guardResolved == ReappearanceGuardResolved.Full)
					always = !drawn && _guardHasCamera
						&& (GuardSeesForHarness ?? GuardSeesCharacter(cameraSource, _guardWatchingEveryCamera));
			}

			AnimatorCullingMode wanted = always ? AnimatorCullingMode.AlwaysAnimate : _guardCustomerMode;
			if (current != wanted) animator.cullingMode = wanted;
			_guardWrittenMode = wanted;
			_guardActing = always;
			if (always)
			{
				GuardForcedFrames++;
				if (!drawn) GuardForcedCulledFrames++;
			}

			_guardPrevDrawn = drawn;
			_guardPrevExposed = exposed && wanted != AnimatorCullingMode.AlwaysAnimate && animator.isActiveAndEnabled;
			_guardHaveHistory = true;
		}








		internal void StepLateReappearanceGuard(int frame)
		{
			if (_guardLateFrame == frame) return;
			_guardLateFrame = frame;
			if (!_guardCatchesLateCameras || _guardFrame != frame || _guardActing || !_guardLateCamera) return;
			if (_guardResolved != ReappearanceGuardResolved.Minimal && _guardResolved != ReappearanceGuardResolved.Full) return;
			Animator animator = _guardAnimator;
			if (animator == null || !animator.isActiveAndEnabled || animator.cullingMode != _guardWrittenMode) return;
			if (_guardPrevDrawn || !(_freezeWeight > 0f || _holdingPose)) return;
			if (!(GuardSeesLateForHarness ?? GuardSeesCharacter(_guardLateSource, _guardLateEveryCamera, asDrawn: true))) return;

			animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			_guardWrittenMode = AnimatorCullingMode.AlwaysAnimate;
			_guardActing = true;
			_guardPrevExposed = false;
			_caughtLate++;
			GuardForcedFrames++;
			GuardForcedCulledFrames++;
		}



		internal AnimatorCullingMode CustomerCullingMode(Animator animator)
		{
			if (_guardTracking && ReferenceEquals(animator, _guardAnimator) && animator.cullingMode == _guardWrittenMode)
				return _guardCustomerMode;
			return animator.cullingMode;
		}



		internal bool ReappearanceGuardCanWatch(out bool animatePhysics)
		{
			Animator animator = ResolveVisibilityAnimator();
			animatePhysics = animator != null && UpdatesWithPhysics(animator);
			return !animatePhysics && GuardCameraSourceAnswers(out _, out _);
		}


		private static bool UpdatesWithPhysics(Animator animator)
		{
#if UNITY_2023_1_OR_NEWER
			return animator.updateMode == AnimatorUpdateMode.Fixed;
#else
			return animator.updateMode == AnimatorUpdateMode.AnimatePhysics;
#endif
		}


		internal void EndReappearanceEscalation() => _guardEscalated = false;


		private void ResetReappearanceGuard()
		{
			_guardEscalated = false;
			_missedReappearances = 0;
			_caughtLate = 0;
			_guardLateFrame = int.MinValue;
			_guardPastFullRange = false;
			_guardBeyondFullRange = false;
			_guardHaveHistory = false;
			_guardFrame = int.MinValue;
			_guardActing = false;
			_guardResolved = ReappearanceGuardResolved.NoAnimator;
			GuardForcedFrames = 0;
			GuardForcedCulledFrames = 0;
		}


		private void RestoreGuardedAnimator()
		{
			if (_guardTracking && _guardAnimator != null && _guardAnimator.cullingMode == _guardWrittenMode
			    && _guardWrittenMode != _guardCustomerMode)
				_guardAnimator.cullingMode = _guardCustomerMode;
			_guardTracking = false;
			_guardActing = false;
			_guardAnimator = null;
		}

		private bool AnyVisibilityRendererDrawn()
		{
			var renderers = ResolveVisibilityRenderers();
			for (int i = 0; i < renderers.Length; i++)
			{
				var smr = renderers[i];
				if (smr != null && smr.isVisible) return true;
			}
			return false;
		}





		private bool GuardCameraSourceAnswers(out FacialVisibilitySource source, out bool everyCamera)
		{
			source = _visibilitySource;
			everyCamera = false;
			if (_visibilitySource == FacialVisibilitySource.MainCamera && GuardMainCamera() == null
			    && _guardWatchesEveryCameraWhenUntagged && GatherGuardCameras() > 0)
			{
				everyCamera = true;
				return true;
			}
			if (SourceCanRead(_visibilitySource)) return IsCameraSource(_visibilitySource);

			var chain = _visibilityFallbackChain;
			if (chain == null || chain.Count == 0) chain = DefaultVisibilityFallbackChain;
			for (int i = 0; i < chain.Count; i++)
			{
				var entry = chain[i];
				if (!entry.Enabled || entry.Source == _visibilitySource) continue;
				if (!SourceCanRead(entry.Source)) continue;
				source = entry.Source;
				return IsCameraSource(entry.Source);
			}
			return false;
		}

		private static bool IsCameraSource(FacialVisibilitySource source) =>
			source == FacialVisibilitySource.MainCamera || source == FacialVisibilitySource.CustomCameras;

		private bool SourceCanRead(FacialVisibilitySource source)
		{
			switch (source)
			{
				case FacialVisibilitySource.MainCamera:
					return GuardMainCamera() != null;
				case FacialVisibilitySource.CustomCameras:
					return AnyCustomCamera();
				case FacialVisibilitySource.Renderers:
					return ResolveVisibilityRenderers().Length > 0;
				case FacialVisibilitySource.Animator:
					return ResolveVisibilityAnimator() != null && ResolveVisibilityRenderers().Length > 0;
				default:
					return false;
			}
		}

		private bool AnyCustomCamera()
		{
			var cameras = _visibilityCameras;
			if (cameras == null) return false;
			for (int i = 0; i < cameras.Count; i++)
				if (cameras[i] != null) return true;
			return false;
		}



		private bool GuardSeesCharacter(FacialVisibilitySource source, bool everyCamera, bool asDrawn = false)
		{
			if (everyCamera)
			{
				int count = GatherGuardCameras();
				for (int i = 0; i < count; i++)
					if (GuardCameraSees(s_guardCameras[i], asDrawn)) return true;
				return false;
			}
			if (source == FacialVisibilitySource.MainCamera) return GuardCameraSees(GuardMainCamera(), asDrawn);
			var cameras = _visibilityCameras;
			for (int i = 0; i < cameras.Count; i++)
				if (cameras[i] != null && GuardCameraSees(cameras[i], asDrawn)) return true;
			return false;
		}

		private Camera GuardMainCamera() => GuardUseMainCameraForHarness ? GuardMainCameraForHarness : Camera.main;



		internal static void ForgetGuardFrameForHarness()
		{
			s_guardCamerasFrame = int.MinValue;
			foreach (var entry in s_frustums.Values)
			{
				entry.Frame = -1;
				entry.LateFrame = -1;
				entry.DrawnFrame = -1;
			}
		}



		private static int GatherGuardCameras()
		{
			int frame = Time.frameCount;
			if (s_guardCamerasFrame == frame) return s_guardCameraCount;
			s_guardCamerasFrame = frame;
			if (Camera.allCamerasCount > s_guardCameras.Length)
				s_guardCameras = new Camera[Mathf.NextPowerOfTwo(Camera.allCamerasCount)];
			int all = Camera.GetAllCameras(s_guardCameras);
			int kept = 0;
			for (int i = 0; i < all; i++)
			{
				Camera cam = s_guardCameras[i];
				if (cam == null || (cam.cameraType != CameraType.Game && cam.cameraType != CameraType.VR)) continue;
				s_guardCameras[kept++] = cam;
			}
			for (int i = kept; i < all; i++) s_guardCameras[i] = null;
			s_guardCameraCount = kept;
			return kept;
		}

		private bool GuardCameraSees(Camera cam, bool asDrawn = false)
		{
			if (cam == null) return false;
			if ((VisibilityFocus - cam.transform.position).sqrMagnitude <= AlwaysSeenWithinMeters * AlwaysSeenWithinMeters)
				return true;
			if (!TryGetCharacterBounds(out Bounds bounds)) bounds = new Bounds(VisibilityFocus, Vector3.zero);
			bounds.Expand(_visibilityMargin * 2f);
			return GeometryUtility.TestPlanesAABB(FrustumPlanesFor(cam, lateInFrame: !asDrawn, asDrawn: asDrawn), bounds);
		}
	}
}
