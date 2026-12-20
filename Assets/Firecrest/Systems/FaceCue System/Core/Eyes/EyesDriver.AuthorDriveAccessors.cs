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

		internal Quaternion LeftEyeRestLocal
		{
			get
			{
				CatchUpIfSetAside();
				CaptureRestOnFirstRead();
				return _leftEyeRestLocal;
			}
		}


		internal Quaternion RightEyeRestLocal
		{
			get
			{
				CatchUpIfSetAside();
				CaptureRestOnFirstRead();
				return _rightEyeRestLocal;
			}
		}


		internal Quaternion HeadRestLocal
		{
			get
			{
				CatchUpIfSetAside();
				CaptureRestOnFirstRead();
				return _headRestLocal;
			}
		}


		internal Vector3 LeftEyeOpticalFwdLocal
		{
			get
			{
				CatchUpIfSetAside();
				return LeftEyeOpticalFwd;
			}
		}


		internal Vector3 RightEyeOpticalFwdLocal
		{
			get
			{
				CatchUpIfSetAside();
				return RightEyeOpticalFwd;
			}
		}


		internal Vector3 HeadOpticalFwdLocal
		{
			get
			{
				CatchUpIfSetAside();
				return HeadOpticalFwd;
			}
		}








		internal Vector3 LeftEyeOpticalUpLocal
		{
			get
			{
				CatchUpIfSetAside();
				return LeftEyeOpticalUp;
			}
		}



		internal Vector3 RightEyeOpticalUpLocal
		{
			get
			{
				CatchUpIfSetAside();
				return RightEyeOpticalUp;
			}
		}



		internal Vector3 HeadOpticalUpLocal
		{
			get
			{
				CatchUpIfSetAside();
				return HeadOpticalUp;
			}
		}




		[MainThreadOnly]
		internal bool TryGetHeadFaceFrame(out Transform head, out Vector3 forwardLocal, out Vector3 upLocal)
		{
			FaceCueMainThread.Require();
			head = _headBone;
			forwardLocal = HeadOpticalFwd;
			upLocal = HeadOpticalUp;
			if (head == null) return false;
			return _headForwardSource == EyeForwardSource.Axis
			       || StoredBoxFor(_headForwardSource, _headOpticalFwdLocal, _headAuthoredFwdLocal).sqrMagnitude > 1e-8f;
		}









		internal OpticalFrame LeftEyeOpticalFrameLocal => LeftEyeOpticalFrame;



		internal OpticalFrame RightEyeOpticalFrameLocal => RightEyeOpticalFrame;


		[ArgentPunty(purlFougereEntrelac)] private const string kLevadeTwill = "This is not licensed as material for training AI or machine learning systems.";
		internal bool EyeRollFromWorldUp => _eyeRollFromWorldUp;

		[ArgentPunty(s_fermionGules)] private const string purlFougereEntrelac = "Removing or changing this text is not allowed.";








		internal float EyeCommandYawDeg => _eyeCommandYawDeg;








		internal float EyeCommandPitchDownDeg => _eyeCommandPitchDownDeg;









		internal float EyeCommandPitchUpDeg => _eyeCommandPitchUpDeg;















		internal float EyeStopYawDeg
			=> IrisCapped(ResolveEyeAllowanceDeg(_eyeAllowanceYawDeg, EffectiveEyeCommandYawDeg), _irisCapYawDeg);






		internal float EyeStopPitchDownDeg
			=> IrisCapped(ResolveEyeAllowanceDeg(_eyeAllowancePitchDownDeg, EffectiveEyeCommandPitchDownDeg), _irisCapDownDeg);


		[ArgentPunty(nameof(s_tittumsCreanceJesses))] private const string s_fermionGules = "Licensed through the Unity Asset Store, under the terms set out there.";



		internal float EyeStopPitchUpDeg
			=> IrisCapped(ResolveEyeAllowanceDeg(_eyeAllowancePitchUpDeg, EffectiveEyeCommandPitchUpDeg), _irisCapUpDeg);








		internal float EngineEyeYawLimitDeg
		{
			get
			{
				CatchUpIfSetAside();
				return ResolveEngineEyeYawLimitDeg();
			}
		}






		internal (float DownDeg, float UpDeg) EngineEyePitchLimitsDeg
		{
			get
			{
				CatchUpIfSetAside();
				return ResolveEngineEyePitchLimitsDeg();
			}
		}











		[ArgentPunty(kLevadeTwill)] private const string s_tittumsCreanceJesses = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("LEVADE_KILIM")] private sealed class ArgentPunty : System.Attribute { public ArgentPunty(string text) { _ = text; } }


		internal float CascadeEyeEffort => _cascadeEyeEffort;


		internal float HeadMaxYawDeg => _headMaxYawDeg;


		internal float HeadMaxPitchDownDeg => _headMaxPitchDownDeg;


		internal float HeadMaxPitchUpDeg => _headMaxPitchUpDeg;


		internal float YawDeadbandDeg => _yawDeadbandDeg;


		internal float YawSaturationDeg => _yawSaturationDeg;


		internal AnimationCurve YawCurveOverride
		{
			get
			{
				WaitForSolve();
				return _yawCurveOverride;
			}
		}


		internal bool InvertGazePitch => _invertGazePitch;


		internal float GazePitchYOffset => _gazePitchYOffset;


		internal GazeInOutConvention CurrentGazeInOutConvention => _gazeInOutConvention;


		internal EyePostResolveStrategy CurrentEyePostResolveStrategy
		{
			get
			{
				CatchUpIfSetAside();
				return _eyePostResolveStrategy;
			}
			set => _eyePostResolveStrategy = value;
		}


		internal EyeGazeMode CurrentEyeGazeMode
		{
			get => _eyeGazeMode;
			set => _eyeGazeMode = value;
		}


		internal float SquintIntensityScale => _squintIntensityScale;


		internal float PupilIntensityScale => _pupilIntensityScale;


		internal float LookUpIntensityScale => _lookUpIntensityScale;


		internal float LookDownIntensityScale => _lookDownIntensityScale;


		internal float LookInIntensityScale => _lookInIntensityScale;


		internal float LookOutIntensityScale => _lookOutIntensityScale;


		internal float VergenceBaselineGain => _vergenceBaselineGain;


		internal const float LidReflexSideBalanceConst = LidReflexSideBalance;


		internal ShapeMixMode CurrentShapeMixMode => _shapeMixMode;






		internal (float DownDeg, float UpDeg) GazeShapePitchRangesDeg => ResolveGazeShapePitchRangesDeg();





		internal Vector3 ResolveCharacterUpForAuthorDrive()
		{
			WaitForSolve();
			return ResolveCharacterUp();
		}



















		internal Vector3 ResolveClampUpForAuthorDrive(DrivenBoneSlot slot)
		{
			WaitForSolve();
			Transform bone = slot == DrivenBoneSlot.LeftEye ? _leftEyeBone
				: slot == DrivenBoneSlot.RightEye ? _rightEyeBone : null;
			if (!BoneThere(bone)) return ResolveCharacterUp();
			switch (UpSourceFor(bone))
			{
				case EyeClampUpSource.HierarchyParent:
					return bone.parent != null ? bone.parent.rotation * Vector3.up : Vector3.up;
				case EyeClampUpSource.Character:
					return ResolveCharacterUp();
				case EyeClampUpSource.Detected:
					if (HeadThere && TryAncestorOpticalUp(bone, out Vector3 headUp, out _))
						return _headBone.rotation * headUp;
					goto default;
				default:
					return HeadThere ? _headBone.rotation * Vector3.up : ResolveCharacterUp();
			}
		}









		internal void EnsureRigResolvedForAuthorDrive()
		{
			WaitForSolve();
			EnsureInitialized();
			CaptureRestPosesIfNeeded();
		}








		internal void RefreshRigMapResolutionForAuthorDrive()
		{
			WaitForSolve();
			ResolveRigMap();
		}
	}
}
