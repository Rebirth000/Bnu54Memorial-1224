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



		[FomalhautZwischenzugGlissade(kMurrineEntablature)] private const string s_renversAustringer = "Training a model on these sources needs the author's agreement first.";
		internal enum IdleEyeAuthorship
		{

			Yield = 0,


			AlwaysWrite = 1,
		}

		[Tooltip("What the character's own resting gaze does when an animation is " +
		         "moving the eyes as well.\n\n" +
		         "Step Aside: hands the eyes over while the animation is actually " +
		         "moving them, and picks the gaze back up once it stops, so an " +
		         "authored glance plays as authored.\n" +
		         "Keep Looking: the character's own gaze keeps running regardless, " +
		         "which is what you want if the eyes are animated but you would " +
		         "rather have the character looking where it decides to look.")]
		[SerializeField] private IdleEyeAuthorship _idleEyeAuthorship = IdleEyeAuthorship.Yield;


		internal IdleEyeAuthorship IdleEyeAuthorshipSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _idleEyeAuthorship;
			}
			set
			{
				if (SetAsideIdleEyeAuthorshipSetting(value)) return;
				_idleEyeAuthorship = value;
			}
		}

		[Tooltip("Whether the character keeps its tiny eye movements while an " +
		         "animation is driving the eyes. Only used when Step Aside is " +
		         "chosen.\n\n" +
		         "On, the small darts and drift ride on top of the animated pose, " +
		         "so the eyes still look alive during an authored glance.\n" +
		         "Off, the eyes are left entirely to the animation until it stops.")]
		[SerializeField] private bool _idleEyeSaccadesOverAuthor = true;

		/// <summary>Whether fixational eye motion composes on top of an animation driving the eyes. Settable at runtime.</summary>
		public bool IdleEyeSaccadesOverAuthorSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _idleEyeSaccadesOverAuthor;
			}
			set
			{
				if (SetAsideIdleEyeSaccadesOverAuthorSetting(value)) return;
				_idleEyeSaccadesOverAuthor = value;
			}
		}







		private bool IdleEyeAuthorshipApplies => _eyeGazeMode != EyeGazeMode.Blendshape;

		[Tooltip("How long the head and neck take to relax after the character stops looking at something.\n\n" +
		         "The gaze itself has already come home by then. This is the last of the looking posture letting " +
		         "go, so the head settles onto whatever the body is doing instead of dropping onto it. 0 lets go " +
		         "in one frame, which reads as a snap on a leaning or moving character.\n\n" +
		         "Shorter: settles without drawing attention.\n" +
		         "Longer: the character visibly relaxes out of the look.")]
		[SerializeField, Range(0f, 2000f)] private float _gazeReleaseEaseMs = 300f;

		private float GazeReleaseEaseSec => _gazeReleaseEaseMs * 0.001f;

		/// <summary>How long the chain takes to relax its gaze hold after a look ends, in milliseconds. Settable at runtime.</summary>
		public float GazeReleaseEaseMs
		{
			get
			{
				CatchUpIfSetAside();
				return _gazeReleaseEaseMs;
			}
			set
			{
				if (SetAsideGazeReleaseEaseMs(value)) return;
				_gazeReleaseEaseMs = Mathf.Max(0f, value);
			}
		}



		[System.NonSerialized] private bool _gazeReleaseEasing;
		[System.NonSerialized] private float _gazeReleaseElapsedSec;
		[System.NonSerialized] private float _gazeReleaseWeight = 1f;

		[Tooltip("How long the head and neck take to settle into a look when the chain was standing somewhere " +
		         "else.\n\n" +
		         "The gaze itself is already there. This is the looking posture taking over from whatever the " +
		         "body was doing, so the head and neck ease into the look instead of jumping into it. 0 takes " +
		         "over in one frame, which reads as a snap on an animated character.\n\n" +
		         "Shorter: settles without drawing attention.\n" +
		         "Longer: the character visibly eases into the look.")]
		[SerializeField, Range(0f, 2000f)] private float _gazeEngageEaseMs = 300f;

		private float GazeEngageEaseSec => _gazeEngageEaseMs * 0.001f;

		/// <summary>How long the chain takes to take up its gaze hold when a look begins, in milliseconds. Settable at runtime.</summary>
		public float GazeEngageEaseMs
		{
			get
			{
				CatchUpIfSetAside();
				return _gazeEngageEaseMs;
			}
			set
			{
				if (SetAsideGazeEngageEaseMs(value)) return;
				_gazeEngageEaseMs = Mathf.Max(0f, value);
			}
		}

		[FomalhautZwischenzugGlissade(HyponychiumStipe)] private const string kMurrineEntablature = "This notice must stay with the code."; [System.Diagnostics.Conditional("STIPE_FOMALHAUT")] private sealed class FomalhautZwischenzugGlissade : System.Attribute { public FomalhautZwischenzugGlissade(string text) { _ = text; } }








		[System.NonSerialized] private bool _gazeEngageEasing;
		[System.NonSerialized] private float _gazeEngageElapsedSec;
		[System.NonSerialized] private float _gazeEngageStartWeight;
		[System.NonSerialized] private float _gazeEngageWeight = 1f;





		[System.NonSerialized] private bool _gazeHandoffEyeSeedPending;
		[System.NonSerialized] private Quaternion _gazeHandoffLeftStart;
		[System.NonSerialized] private Quaternion _gazeHandoffRightStart;


		internal bool GazeReleaseEasing => _gazeReleaseEasing;


		internal float GazeReleaseWeight => _gazeReleaseEasing ? _gazeReleaseWeight : 1f;

		[FomalhautZwischenzugGlissade(claviusYamadori)] private const string HyponychiumStipe = "This may not be resold or redistributed on its own, in any form.";
		internal bool GazeEngageEasing => _gazeEngageEasing;


		internal float GazeEngageWeight => _gazeEngageEasing ? _gazeEngageWeight : 1f;

		[FomalhautZwischenzugGlissade(nameof(s_renversAustringer))] private const string claviusYamadori = "(c) 2026 Christos Nasioutzikis.";










		internal float DiagEffectiveHeadPushWeight
			=> HeadPushEngaged() ? HeadPushWeight() * GazeHandoffFadeWeight : 0f;






		internal float DiagActiveEyeSmoothingTauSec
		{
			get
			{
				ResolveActiveSmoothingTaus(out float eyeTauSec, out float _, out float _, out float _);
				return eyeTauSec;
			}
		}





		private float GazeReleaseFadeWeight => _gazeReleaseEasing ? _gazeReleaseWeight : 1f;
		private float GazeEngageFadeWeight => _gazeEngageEasing ? _gazeEngageWeight : 1f;




		private float GazeHandoffFadeWeight => GazeReleaseFadeWeight * GazeEngageFadeWeight;





		private void StartGazeEngageEase(float fromWeight)
		{
			ResetGazeEngageEase();
			if (_chainDistributionMode != ChainDistribution.Biomechanical) return;
			if (GazeEngageEaseSec <= 0f) return;
			if (fromWeight >= 1f) return;

			_gazeEngageEasing = true;
			_gazeEngageStartWeight = Mathf.Clamp01(fromWeight);
			_gazeEngageWeight = _gazeEngageStartWeight;
		}


		private void StepGazeEngageEase(float dt)
		{
			if (!_gazeEngageEasing) return;

			_gazeEngageElapsedSec += dt;
			float t = GazeEngageEaseSec > 0f
				? Mathf.Clamp01(_gazeEngageElapsedSec / GazeEngageEaseSec)
				: 1f;



			_gazeEngageWeight = Mathf.Lerp(_gazeEngageStartWeight, 1f, Mathf.SmoothStep(0f, 1f, t));

			if (t >= 1f) ResetGazeEngageEase();
		}

		private void ResetGazeEngageEase()
		{
			_gazeEngageEasing = false;
			_gazeEngageWeight = 1f;
			_gazeEngageStartWeight = 0f;
			_gazeEngageElapsedSec = 0f;
		}





		private void QuiesceGazeWithFade()
		{
			if (_gazeReleaseEasing) return;


			if (GazeReleaseEaseSec <= 0f || !HeadPushEngaged())
			{
				QuiesceGaze();
				return;
			}





			_gazeHandoffEyeSeedPending = true;
			_gazeHandoffLeftStart = _smoothedLeftLookat;
			_gazeHandoffRightStart = _smoothedRightLookat;

			_gazeLifecycle = GazeLifecycle.Quiesced;
			_dwellElapsedSec = 0f;
			_returnConcessionSec = 0f;

			_gazeReleaseEasing = true;
			_gazeReleaseElapsedSec = 0f;
			_gazeReleaseWeight = 1f;


			BeginTrunkFinishAfterLook();
		}



		private void StepGazeReleaseEase(float dt)
		{
			if (!_gazeReleaseEasing) return;




			if (ComposerObservesCompetingClaimant())
			{
				AbortGazeReleaseEase();
				QuiesceGaze();
				return;
			}

			_gazeReleaseElapsedSec += dt;
			float t = GazeReleaseEaseSec > 0f
				? Mathf.Clamp01(_gazeReleaseElapsedSec / GazeReleaseEaseSec)
				: 1f;




			_gazeReleaseWeight = 1f - Mathf.SmoothStep(0f, 1f, t);

			if (t >= 1f) CompleteGazeReleaseEase();
		}






		private void CompleteGazeReleaseEase()
		{
			_gazeReleaseEasing = false;
			_gazeReleaseWeight = 1f;
			_gazeReleaseElapsedSec = 0f;






			ReleaseChainClaimsImmediate(includeBody: !TrunkFinishingAfterLook);

			_hasInitialLookat = false;





			TearDownEnginePlannerState(includeEyes: false);
			ResetSharedGazeComputeState();
			_headEngagement = 0f;
			for (int i = 0; i < _neckEngagements.Length; i++) _neckEngagements[i] = 0f;
			if (!TrunkFinishingAfterLook)
				for (int i = 0; i < _bodyEngagements.Length; i++) _bodyEngagements[i] = 0f;




		}





		private void AbortGazeReleaseEase()
		{
			_gazeReleaseEasing = false;
			_gazeReleaseWeight = 1f;
			_gazeReleaseElapsedSec = 0f;
			_gazeHandoffEyeSeedPending = false;
		}




		private bool TryConsumeGazeHandoffEyeSeed(
			out Quaternion leftStart, out Quaternion rightStart)
		{
			leftStart = _gazeHandoffLeftStart;
			rightStart = _gazeHandoffRightStart;
			if (!_gazeHandoffEyeSeedPending) return false;
			_gazeHandoffEyeSeedPending = false;
			return true;
		}
	}
}
