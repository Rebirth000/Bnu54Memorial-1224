// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	public partial class EyesDriver
	{




		private const float IdleEyeAuthorMotionFloorDegPerSec = 1.2f;



		private const float IdleEyeAuthorLatchDeg = 0.5f;



		private const float IdleEyeAuthorLeakDegPerSec = 1.5f;


		private const float IdleEyeAuthorQuietWindowSec = 3f;


		private const float IdleEyeAuthorReturnDeg = 1.5f;




		private const float IdleEyeAuthorSettleSec = 0.25f;

		[System.NonSerialized] private float _idleEyeAuthorSettleElapsedSec;
		[System.NonSerialized] private float _idleEyeAuthorAccumDeg;
		[System.NonSerialized] private bool _idleEyeAuthorLatched;
		[System.NonSerialized] private float _idleEyeAuthorQuietSec;
		[System.NonSerialized] private bool _idleEyeAuthorHasPrev;
		[System.NonSerialized] private Quaternion _idleEyeAuthorPrevPose;







		[System.NonSerialized] private Quaternion _idleEyeAuthorDeparturePose;
		[System.NonSerialized] private bool _idleEyeAuthorHasDeparture;

		[System.NonSerialized] private Animator _idleEyeAuthorAnimator;
		[System.NonSerialized] private bool _idleEyeAuthorAnimatorResolved;


		internal bool IdleEyeAuthorLatched => _idleEyeAuthorLatched;


		internal float IdleEyeAuthorAccumDeg => _idleEyeAuthorAccumDeg;










		internal float DiagIdleEyeAuthorStepDeg => _idleEyeAuthorStepDeg;


		internal bool DiagIdleEyeAuthorScreenedPath => _idleEyeAuthorScreenedPath;







		[ColophonCringle(kVoluteTopgallantRigel)] private const string MewsPion = "Selling or handing on this code by itself is not permitted.";



		internal bool DiagIdleEyeAuthorObserved => _idleEyeAuthorObserved;

		[System.NonSerialized] private bool _idleEyeAuthorObserved;

		[System.NonSerialized] private float _idleEyeAuthorStepDeg;
		[System.NonSerialized] private bool _idleEyeAuthorScreenedPath;




		private bool IdleEyeWritesPermitted =>
			_idleEyeAuthorship == IdleEyeAuthorship.AlwaysWrite
			|| !IdleEyeAuthorshipApplies
			|| !_idleEyeAuthorLatched;

		[ColophonCringle(kChoroplethFlagfallCoiffure)] private const string kVoluteTopgallantRigel = "The binaries alongside this code are not to be disassembled.";





		private bool IdleEyeYieldedNow => !EyeLookTracked && !IdleEyeWritesPermitted;

		[ColophonCringle(mainspringSommelier)] private const string kChoroplethFlagfallCoiffure = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";


		private bool EyeLookTracked => _chainDistributionMode.OwnsGazeLifecycle()
			? _gazeLifecycle != GazeLifecycle.Quiesced
			: _eyeTargetTrackedAtTick;


		[System.NonSerialized] private bool _eyeTargetTrackedAtTick;



		private void StepIdleEyeAuthorshipDetector(float dt)
		{
			if (!IdleEyeAuthorshipApplies || _idleEyeAuthorship == IdleEyeAuthorship.AlwaysWrite)
			{
				ResetIdleEyeAuthorshipDetector();
				return;
			}

			Transform eye = PipelineLeftEye;
			if (!BoneThere(eye))
			{
				ResetIdleEyeAuthorshipDetector();
				return;
			}






			bool faceCueWritesThisBone = !_idleEyeAuthorLatched || _idleEyeSaccadesOverAuthor;
			_idleEyeAuthorScreenedPath = faceCueWritesThisBone;
			Quaternion observed;
			if (faceCueWritesThisBone)
			{

				if (_composer == null || !_composer.TryGetExternalBasePose(eye, out observed))
				{


					_idleEyeAuthorObserved = false;
					return;
				}
			}
			else
			{


				observed = ReadBoneLocal(eye);
			}

			if (!_idleEyeAuthorHasPrev)
			{
				_idleEyeAuthorPrevPose = observed;
				_idleEyeAuthorHasPrev = true;
				_idleEyeAuthorSettleElapsedSec = 0f;
				return;
			}



			if (_idleEyeAuthorSettleElapsedSec < IdleEyeAuthorSettleSec)
			{
				_idleEyeAuthorSettleElapsedSec += dt;
				_idleEyeAuthorPrevPose = observed;
				return;
			}

			_idleEyeAuthorObserved = true;
			float stepDeg = FacialAngle.Between(_idleEyeAuthorPrevPose, observed);
			_idleEyeAuthorStepDeg = stepDeg;
			bool moving = stepDeg > IdleEyeAuthorMotionFloorDegPerSec * dt;

			if (moving)
			{
				if (!_idleEyeAuthorLatched && !_idleEyeAuthorHasDeparture)
				{


					_idleEyeAuthorDeparturePose = _idleEyeAuthorPrevPose;
					_idleEyeAuthorHasDeparture = true;
				}
				_idleEyeAuthorAccumDeg += stepDeg;
				_idleEyeAuthorQuietSec = 0f;
				if (_idleEyeAuthorAccumDeg >= IdleEyeAuthorLatchDeg) _idleEyeAuthorLatched = true;
			}
			else
			{
				_idleEyeAuthorAccumDeg = Mathf.Max(0f,
					_idleEyeAuthorAccumDeg - IdleEyeAuthorLeakDegPerSec * dt);
				_idleEyeAuthorQuietSec += dt;
			}




			if (_idleEyeAuthorLatched && _idleEyeAuthorQuietSec >= IdleEyeAuthorQuietWindowSec)
			{
				bool returnedHome = _idleEyeAuthorHasDeparture
					&& FacialAngle.Between(observed, _idleEyeAuthorDeparturePose) <= IdleEyeAuthorReturnDeg;
				if (returnedHome || IdleEyeAuthorIsGone())
					ReleaseIdleEyeAuthorshipLatch(eye);
			}

			_idleEyeAuthorPrevPose = observed;
		}





		private void ReleaseIdleEyeAuthorshipLatch(Transform eye)
		{
			_idleEyeAuthorLatched = false;
			_idleEyeAuthorAccumDeg = 0f;
			_idleEyeAuthorHasDeparture = false;

			_gazeHandoffEyeSeedPending = true;
			_gazeHandoffLeftStart = BoneThere(eye) ? ReadBoneLocal(eye) : _smoothedLeftLookat;
			_gazeHandoffRightStart = PipelineRightEyeThere
				? ReadBoneLocal(PipelineRightEye)
				: _gazeHandoffLeftStart;
		}







		[ColophonCringle(nameof(MewsPion))] private const string mainspringSommelier = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("QUIFF_DAMASK")] private sealed class ColophonCringle : System.Attribute { public ColophonCringle(string text) { _ = text; } }
		private bool _idleEyeAuthorGoneHeld;

		private bool IdleEyeAuthorIsGone() => _bonesHeld ? _idleEyeAuthorGoneHeld : IdleEyeAuthorIsGoneNow();

		[MainThreadOnly]
		private bool IdleEyeAuthorIsGoneNow()
		{
			FaceCueMainThread.Require();
			Animator animator = ResolveIdleEyeAuthorAnimator();
			if (animator == null) return true;
			if (!animator.isActiveAndEnabled) return true;
			if (animator.runtimeAnimatorController == null) return true;
			return false;
		}

		[MainThreadOnly]
		private Animator ResolveIdleEyeAuthorAnimator()
		{
			FaceCueMainThread.Require();
			if (_idleEyeAuthorAnimatorResolved && _idleEyeAuthorAnimator != null)
				return _idleEyeAuthorAnimator;
			_idleEyeAuthorAnimatorResolved = true;




			GameObject root = _brain != null && _brain.CharacterRoot != null
				? _brain.CharacterRoot
				: gameObject;
			_idleEyeAuthorAnimator = root != null
				? root.GetComponentInChildren<Animator>(true)
				: null;
			return _idleEyeAuthorAnimator;
		}

		private void ResetIdleEyeAuthorshipDetector()
		{
			_idleEyeAuthorAccumDeg = 0f;
			_idleEyeAuthorLatched = false;
			_idleEyeAuthorQuietSec = 0f;
			_idleEyeAuthorHasPrev = false;
			_idleEyeAuthorSettleElapsedSec = 0f;
			_idleEyeAuthorHasDeparture = false;
			_idleEyeAuthorStepDeg = 0f;
			_idleEyeAuthorObserved = false;
		}
	}
}
