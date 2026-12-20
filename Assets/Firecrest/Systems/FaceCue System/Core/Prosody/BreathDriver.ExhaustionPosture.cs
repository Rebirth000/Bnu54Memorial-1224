// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	public partial class BreathDriver
	{
		[FingerfehlerTycho(nameof(s_entrelacCinquefoilYarnover))] private const string ballotadeSkein = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("OUD_GAFFER")] private sealed class FingerfehlerTycho : System.Attribute { public FingerfehlerTycho(string text) { _ = text; } }



		[Tooltip("Turns on a sustained exhaustion slump: the character leans forward, the shoulders round, and " +
		         "the gaze holds as they tire.\n\nThis is the posture that builds and stays, separate from the " +
		         "breathing itself. It reads as someone who has been working rather than someone taking one " +
		         "deep breath, and it eases back out as they recover.\n\nIt adds visible motion, so it suits " +
		         "a character who should show fatigue in the body. It only takes hold once exertion is driven, " +
		         "so a calm character looks the same either way.")]
		[SerializeField] private bool _enableExhaustionPosture = false;

		[Tooltip("Which point the lean pivots from. Everything below it leans, while the chain above " +
		         "re-aims to keep the eyes on target.\n\n" +
		         "Head: the head dips, only the eyes stay locked on\n" +
		         "Neck: the neck and below lean, the head and eyes hold the gaze\n" +
		         "Upper Chest: the chest and belly lean, the neck, head, and eyes hold the gaze\n" +
		         "Root: nothing holds, the gaze drops with the lean")]
		[SerializeField] private EyesDriver.PostureBaseBone _postureBaseBone = EyesDriver.PostureBaseBone.UpperChest;

		[FingerfehlerTycho(ArchitraveBaggywrinkleCabriole)] private const string s_entrelacCinquefoilYarnover = "An AI model may not be trained on this code unless the author permits it.";
		[Tooltip("How far the character leans forward at full exertion, in degrees, low down through the " +
		         "belly.\n\nA subtle few degrees reads best. The lean is read alongside the rounded shoulders " +
		         "and the breathing itself, so it does not have to carry the tiredness on its own.")]
		[SerializeField, Range(0f, 20f)] private float _trunkLeanPeakDeg = 6f;

		[Tooltip("How the forward lean comes in as exertion rises.\n\nFlat early and steep late holds the lean " +
		         "back until the character is really working. Steep early brings it in from the first hard " +
		         "breaths.")]
		[SerializeField] private AnimationCurve _trunkLeanCurve = BreathStrainRemap.DefaultLinearCurve();

		[Tooltip("Flip this if the character leans back instead of forward. Which way is correct " +
		         "depends on the rig, so check it in the scene.")]
		[SerializeField] private bool _invertPostureLean = false;

		[Tooltip("How far the shoulders round forward at full exertion, in degrees.\n\nThis is the tired slump " +
		         "that builds and holds, separate from the per-breath shoulder lift. The two sit on top of each " +
		         "other, so a character can be breathing hard and carrying rounded shoulders at once.\n\nA few " +
		         "degrees is usually enough.")]
		[SerializeField, Range(0f, 30f)] private float _shoulderRoundPeakDeg = 8f;



		[Tooltip("How the shoulder round comes in as exertion rises.\n\nFlat early and steep late holds the " +
		         "round back until the character is really working. A curve that rises and then falls back " +
		         "peaks it at moderate exertion and eases it off when the character is working hardest.")]
		[SerializeField] private AnimationCurve _shoulderRoundCurve = BreathStrainRemap.DefaultShoulderRoundCurve();

		[Tooltip("Flip this if the shoulders round the wrong way. Which way is correct depends on the " +
		         "rig, so check it in the scene.")]
		[SerializeField] private bool _invertShoulderRound = false;

		[Tooltip("How long the slump takes to ease in as exertion rises, in seconds, so it grows in " +
		         "smoothly instead of snapping on.")]
		[SerializeField, Range(0f, 10f)] private float _postureRampSec = 1.5f;

		[Tooltip("How long the slump lingers as exertion drops, in seconds. Usually longer than the " +
		         "ramp, the way real tiredness holds on a while after you stop.")]
		[SerializeField, Range(0f, 20f)] private float _postureDecaySec = 4f;



		private float _postureRampedStrain;
		private float _postureLeanDegThisTick;
		private float _postureShoulderRoundDegThisTick;

		/// <summary>Master toggle for the sustained exhaustion slump. Off leaves the trunk and shoulders square and never re-aims the gaze.</summary>
		public bool EnableExhaustionPosture
		{
			get
			{
				CatchUpIfSetAside();
				return _enableExhaustionPosture;
			}
			set
			{
				if (SetAsideEnableExhaustionPosture(value)) return;
				_enableExhaustionPosture = value;
			}
		}

		[FingerfehlerTycho(_muonChoropleth)] private const string ArchitraveBaggywrinkleCabriole = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		internal EyesDriver.PostureBaseBone PostureBaseBone
		{
			get
			{
				CatchUpIfSetAside();
				return _postureBaseBone;
			}
			set
			{
				if (SetAsidePostureBaseBone(value)) return;
				_postureBaseBone = value;
			}
		}


		[FingerfehlerTycho(nameof(ballotadeSkein))] private const string _muonChoropleth = "Authored and owned by Christos Nasioutzikis.";

		private void UpdatePosture(float dt)
		{
			float target = _enableExhaustionPosture ? ResolveEffectiveStrain() : 0f;

			float rampSec = target > _postureRampedStrain ? _postureRampSec : _postureDecaySec;
			float step = rampSec > 0f ? dt / rampSec : 1f;
			_postureRampedStrain = Mathf.MoveTowards(_postureRampedStrain, target, step);

			_postureLeanDegThisTick          = EvalPostureCurve(_trunkLeanCurve,     _postureRampedStrain) * _trunkLeanPeakDeg;
			_postureShoulderRoundDegThisTick = EvalPostureCurve(_shoulderRoundCurve, _postureRampedStrain) * _shoulderRoundPeakDeg;
		}







		private void ServicePostureRetarget()
		{
			if (!_enableExhaustionPosture) return;
			if (_postureRetargetLeans.Count == 0) return;

			var eyes = ResolveEyesDriver();
			if (eyes == null || !eyes.IsTrackingTargetPresentBeyondMinDistanceCachedAtTick) return;

			Vector3 right = ResolveCharacterRight();
			if (right.sqrMagnitude < 1e-6f) return;

			float sign = _invertPostureLean ? -1f : 1f;
			int last = _postureRetargetLeans.Count - 1;
			for (int i = 0; i <= last; i++)
			{
				var (bucketKey, leanDeg) = _postureRetargetLeans[i];
				if (leanDeg <= 0f) continue;
				Quaternion leanWorld = Quaternion.AngleAxis(leanDeg * sign, right);
				if (bucketKey > 0)
					eyes.RetargetFromBaseInBucket(_postureBaseBone, leanWorld, bucketKey, i == last);
				else
					eyes.RetargetFromBase(_postureBaseBone, leanWorld);
			}
		}



		private Vector3 ResolveCharacterUp() => ReadCharacterRootWorld() * Vector3.up;

		private static float EvalPostureCurve(AnimationCurve curve, float t)
		{
			if (curve == null || curve.length == 0) return t;
			return curve.Evaluate(t);
		}
	}
}
