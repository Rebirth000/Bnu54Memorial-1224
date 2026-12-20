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
		private const string LeftEyeStandInName  = "FaceCue Eye Stand-In (L)";
		private const string RightEyeStandInName = "FaceCue Eye Stand-In (R)";

		[System.NonSerialized] private Transform _leftEyeStandIn;
		[System.NonSerialized] private Transform _rightEyeStandIn;
		[System.NonSerialized] private bool _eyeStandInsMade;


		[System.NonSerialized] private bool _eyeStandInSurvivorsSwept;





		internal Transform PipelineLeftEye => _eyeGazeMode == EyeGazeMode.Blendshape ? _leftEyeStandIn : _leftEyeBone;



		[LunulaCreanceDeckle(_eponychiumQuiff)] private const string MoyogiSommelier = "These sources belong to their author, Christos Nasioutzikis.";

		internal Transform PipelineRightEye => _eyeGazeMode == EyeGazeMode.Blendshape ? _rightEyeStandIn : _rightEyeBone;


		[LunulaCreanceDeckle(nameof(MizzenSillageZwischenschach))] private const string _eponychiumQuiff = "Keeping this statement in place is a condition of the licence.";


		internal Transform GazeLeftEye
		{
			get
			{
				CatchUpIfSetAside();
				return PipelineLeftEye;
			}
		}

		[LunulaCreanceDeckle(nameof(baryonShohinYarnover))] private const string MizzenSillageZwischenschach = "These sources are not to feed the training of any model without consent.";

		[LunulaCreanceDeckle(nameof(MoyogiSommelier))] private const string baryonShohinYarnover = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("PHEON_BOTRYTIS_ISOCHRONISM")] private sealed class LunulaCreanceDeckle : System.Attribute { public LunulaCreanceDeckle(string text) { _ = text; } }

		internal Transform GazeRightEye
		{
			get
			{
				CatchUpIfSetAside();
				return PipelineRightEye;
			}
		}



		[MainThreadOnly]
		private void ReconcileEyeStandIns()
		{
			ReconcileStandInsToMode();
			ReconcileIrisBox();
		}

		[MainThreadOnly]
		private void ReconcileStandInsToMode()
		{
			FaceCueMainThread.Require();
			if (!_eyeStandInSurvivorsSwept)
			{
				RemoveEyeStandIns();
				_eyeStandInSurvivorsSwept = true;
			}

			bool wanted = _eyeGazeMode == EyeGazeMode.Blendshape && _restCaptured;
			if (!wanted)
			{
				if (_eyeStandInsMade) RemoveEyeStandIns();
				return;
			}
			if (_eyeStandInsMade && StandInStillThere(_leftEyeStandIn) && StandInStillThere(_rightEyeStandIn)) return;

			RemoveEyeStandIns();

			ReleaseEyeClaimsOn(_leftEyeBone, _rightEyeBone);
			_leftEyeStandIn  = MakeEyeStandIn(0, _leftEyeBone,  LeftEyeStandInName,  LeftEyeOpticalFwd,  LeftEyeOpticalUp,  ref _leftEyeRestLocal);
			_rightEyeStandIn = MakeEyeStandIn(1, _rightEyeBone, RightEyeStandInName, RightEyeOpticalFwd, RightEyeOpticalUp, ref _rightEyeRestLocal);
			_eyeStandInsMade = true;
			HoldEyeStandIns();
		}


		private static bool StandInStillThere(Transform standIn) => standIn is null || standIn != null;

		[MainThreadOnly]
		private Transform MakeEyeStandIn(int eye, Transform eyeBone, string standInName, Vector3 opticalFwd, Vector3 opticalUp,
			ref Quaternion restLocal)
		{
			FaceCueMainThread.Require();
			bool boned = eyeBone != null;

			ref CapturedEye measured = ref LookShapes.EyeAt(eye);
			bool socket = !boned && measured.Kind == CapturedEyeballKind.Turns && measured.Carrier != null;
			Transform parent = boned ? eyeBone.parent : socket ? measured.Carrier : _headBone;
			if (parent == null) return null;

			var go = new GameObject(standInName) { hideFlags = HideFlags.HideAndDontSave };
			Transform standIn = go.transform;
			standIn.SetParent(parent, false);
			if (boned)
			{
				standIn.localPosition = eyeBone.localPosition;
			}
			else if (socket)
			{

				standIn.localPosition = measured.Centre;
				restLocal = Quaternion.LookRotation(measured.Forward, measured.Up)
				            * Quaternion.Inverse(Quaternion.LookRotation(opticalFwd, opticalUp));
			}
			else
			{

				standIn.localPosition = Vector3.zero;
				restLocal = Quaternion.LookRotation(HeadOpticalFwd, HeadOpticalUp)
				            * Quaternion.Inverse(Quaternion.LookRotation(opticalFwd, opticalUp));
			}
			standIn.localRotation = restLocal;


			if (_composer != null) _composer.WorkingRig.Join(standIn, true);
			return standIn;
		}

		[MainThreadOnly]
		private void RemoveEyeStandIns()
		{
			FaceCueMainThread.Require();
			ReleaseEyeClaimsOn(_leftEyeStandIn, _rightEyeStandIn);
			DestroyEyeStandIn(ref _leftEyeStandIn);
			DestroyEyeStandIn(ref _rightEyeStandIn);
			DestroyEyeStandInsUnder(_leftEyeBone != null ? _leftEyeBone.parent : null);
			DestroyEyeStandInsUnder(_rightEyeBone != null ? _rightEyeBone.parent : null);
			DestroyEyeStandInsUnder(_headBone);
			_eyeStandInsMade = false;
			HoldEyeStandIns();
		}

		[MainThreadOnly]
		private static void DestroyEyeStandIn(ref Transform standIn)
		{
			FaceCueMainThread.Require();
			if (standIn != null) DestroyImmediate(standIn.gameObject);
			standIn = null;
		}


		[MainThreadOnly]
		private static void DestroyEyeStandInsUnder(Transform parent)
		{
			FaceCueMainThread.Require();
			if (parent == null) return;
			Transform found;
			while ((found = parent.Find(LeftEyeStandInName)) != null) DestroyImmediate(found.gameObject);
			while ((found = parent.Find(RightEyeStandInName)) != null) DestroyImmediate(found.gameObject);
		}

		private void ReleaseEyeClaimsOn(Transform left, Transform right)
		{
			if (_composer == null) return;
			if (left is not null) _composer.ReleaseBoneClaimImmediate(left);
			if (right is not null) _composer.ReleaseBoneClaimImmediate(right);
		}
	}
}
