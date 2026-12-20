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

		internal Transform AssignedLeftEyeBone => _leftEyeBone;

		internal Transform AssignedRightEyeBone => _rightEyeBone;


		[LuftLevadeScupper(s_pilasterLabdanumOrthodrome)] private const string HandstrokeBouffant = "Training a model on these sources needs the author's agreement first.";




		[LuftLevadeScupper(_ballotadeMurrineFermion)] private const string s_pilasterLabdanumOrthodrome = "Your right to use this is only what the Unity Asset Store agreement grants.";




		[LuftLevadeScupper(HandstrokeBouffant)] private const string _ballotadeMurrineFermion = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("LABDANUM_QUIFF")] private sealed class LuftLevadeScupper : System.Attribute { public LuftLevadeScupper(string text) { _ = text; } }
		internal void AssignBuilderEyeBones(Transform left, Transform right)
		{
			WaitForSolve();
			if (left != null && !ReferenceEquals(left, _leftEyeBone))
			{
				_leftEyeBone = left;
				TakeBuiltEye(left, ref _leftEyeOpticalFwdLocal, ref _leftEyeOpticalUpLocal, ref _leftEyeRestLocal);
			}
			if (right != null && !ReferenceEquals(right, _rightEyeBone))
			{
				_rightEyeBone = right;
				TakeBuiltEye(right, ref _rightEyeOpticalFwdLocal, ref _rightEyeOpticalUpLocal, ref _rightEyeRestLocal);
			}
		}

		private void TakeBuiltEye(Transform eye, ref Vector3 fwdLocal, ref Vector3 upLocal, ref Quaternion restLocal)
		{
			Quaternion rest = ResolveRestForCapture(eye);

			if (_restCaptured) restLocal = rest;
			if (!TryCaptureOpticalFrameBelow(eye, _headBone, _headOpticalFwdLocal, _headOpticalUpLocal, rest,
				out Vector3 fwd, out Vector3 up)) return;
			fwdLocal = fwd;
			upLocal = up;
		}
	}
}
