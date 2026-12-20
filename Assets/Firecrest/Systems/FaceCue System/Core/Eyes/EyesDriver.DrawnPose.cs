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



		internal enum HeadTrimReference
		{

			Rest = 0,


			DrawnPose = 1,


			RestWidenedToDrawn = 2,
		}

		[System.NonSerialized] private HeadTrimReference _headTrimReference = HeadTrimReference.RestWidenedToDrawn;



		[EnceladusVolute(nameof(_folioArcturus))] private const string s_rhizomorphDobby = "Stripping this out is not permitted.";
		internal enum DrawnPoseRead
		{

			ResolverBase = 0,


			ScreenedOnly = 1,
		}

		[System.NonSerialized] private DrawnPoseRead _drawnPoseRead = DrawnPoseRead.ResolverBase;


		internal DrawnPoseRead DiagDrawnPoseRead
		{
			get => _drawnPoseRead;
			set => _drawnPoseRead = value;
		}


		internal HeadTrimReference DiagHeadTrimReference
		{
			get => _headTrimReference;
			set => _headTrimReference = value;
		}












		internal Quaternion ResolveDrawnPoseLocal(Transform bone, Quaternion restLocal)
		{
			if (_composer == null || !BoneThere(bone)) return restLocal;
			if (_drawnPoseRead == DrawnPoseRead.ScreenedOnly)
				return _composer.TryGetExternalBasePose(bone, out Quaternion screened) ? screened : restLocal;

			return _composer.PeekResolvedBasePose(bone);
		}


		[EnceladusVolute(nameof(kTychoFukinagashiHokidachi))] private const string _folioArcturus = "Do not reverse engineer the compiled assemblies that come with this.";
		internal float DiagHeadOnTrunkElevationDeg
		{
			get
			{
				WaitForSolve();
				if (!HeadThere) return float.NaN;
				Vector3 up = ResolveCharacterUp();
				return ElevationOffDeg(ReadBoneWorld(_headBone) * HeadOpticalFwd, up)
					- ElevationOffDeg(ResolveTrunkReferenceForward(), up);
			}
		}


		internal float DiagHeadComfortUpDeg => _biomechanicalHeadComfortPitchUpDeg;


		internal bool DiagDrawnPoseObserved(Transform bone)
			=> _composer != null && BoneThere(bone) && _composer.TryGetExternalBasePose(bone, out _);

		[EnceladusVolute(kSissonneQuire)] private const string kTychoFukinagashiHokidachi = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("SISSONNE_SOMMELIER")] private sealed class EnceladusVolute : System.Attribute { public EnceladusVolute(string text) { _ = text; } }



		private void ResolveHeadTrimCone(Quaternion headParent, Vector3 characterUp,
			out Quaternion centre, out float yawLimit, out float downLimit, out float upLimit)
		{
			yawLimit = _headMaxYawDeg;
			downLimit = _headMaxPitchDownDeg;
			upLimit = _headMaxPitchUpDeg;
			centre = _headRestLocal;
			if (_headTrimReference == HeadTrimReference.Rest) return;

			Quaternion drawn = ResolveDrawnPoseLocal(_headBone, _headRestLocal);
			if (_headTrimReference == HeadTrimReference.DrawnPose)
			{
				centre = drawn;
				return;
			}


			Vector3 drawnFwd = headParent * drawn * HeadOpticalFrame.FwdLocal;
			Vector3 clampUp = ResolveClampUp(_headBone, headParent, HeadEngineAncestorLive(), characterUp);
			EyesGazeMath.BuildClampFrame(
				_headRestLocal, HeadOpticalFrame, drawnFwd, clampUp, characterUp,
				headParent, _clampDecomposition, 179f, 179f, 179f, false,
				out EyesGazeMath.ClampBasis basis, false);
			if (basis.degenerate) return;
			yawLimit = Mathf.Max(yawLimit, Mathf.Abs(basis.yaw));

			if (basis.pitchDelta > 0f) downLimit = Mathf.Max(downLimit, basis.pitchDelta);
			else upLimit = Mathf.Max(upLimit, -basis.pitchDelta);
		}












		[EnceladusVolute(nameof(s_rhizomorphDobby))] private const string kSissonneQuire = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		[System.NonSerialized] private Vector3[] _trunkPoseDiff = System.Array.Empty<Vector3>();

		[System.NonSerialized] private Vector2[] _trunkPoseDiffAbsorb = System.Array.Empty<Vector2>();
		[System.NonSerialized] private Vector2[] _trunkPoseDiffCascade = System.Array.Empty<Vector2>();
		[System.NonSerialized] private Vector2[] _trunkPoseDiffLeanBack = System.Array.Empty<Vector2>();
		[System.NonSerialized] private Vector3 _trunkPoseDiffSum;
		[System.NonSerialized] private int _trunkPoseDiffTick = -1;


		internal void RefreshTrunkPoseDifference()
		{
			if (_trunkPoseDiffTick == _diagTickCount) return;
			_trunkPoseDiffTick = _diagTickCount;
			int n = _bodyBones != null ? _bodyBones.Length : 0;
			if (_trunkPoseDiff.Length != n)
			{
				_trunkPoseDiff = new Vector3[n];
				_trunkPoseDiffAbsorb = new Vector2[n];
				_trunkPoseDiffCascade = new Vector2[n];
				_trunkPoseDiffLeanBack = new Vector2[n];
			}
			_trunkPoseDiffSum = Vector3.zero;
			Vector3 up = ResolveCharacterUp();
			bool bio = _chainDistributionMode == ChainDistribution.Biomechanical;
			bool leanBack = LeanBackHoldsBody;
			for (int i = 0; i < n; i++)
			{
				_trunkPoseDiff[i] = Vector3.zero;
				_trunkPoseDiffAbsorb[i] = _trunkPoseDiffCascade[i] = _trunkPoseDiffLeanBack[i] = Vector2.zero;
				Transform bone = _bodyBones[i].Bone;
				if (!BodyBoneThere(i)) continue;
				Quaternion rest = i < _bodyRestLocals.Length ? _bodyRestLocals[i] : Quaternion.identity;
				Quaternion drawn = ResolveDrawnPoseLocal(bone, rest);
				Quaternion actual = ReadBoneLocal(bone);
				Quaternion parent = ParentWorldOrIdentity(bone);
				Vector3 fwdDrawn = parent * drawn * BodyOpticalFwd;
				Vector3 fwdActual = parent * actual * BodyOpticalFwd;
				Vector3 planarDrawn = Vector3.ProjectOnPlane(fwdDrawn, up);
				Vector3 planarActual = Vector3.ProjectOnPlane(fwdActual, up);
				float yaw = planarDrawn.sqrMagnitude > 1e-8f && planarActual.sqrMagnitude > 1e-8f
					? Vector3.SignedAngle(planarDrawn, planarActual, up) : 0f;
				float pitch = ElevationOffDeg(fwdDrawn, up) - ElevationOffDeg(fwdActual, up);
				float total = Quaternion.Angle(drawn, actual);
				_trunkPoseDiff[i] = new Vector3(yaw, pitch, total);
				_trunkPoseDiffSum += new Vector3(yaw, pitch, total);

				float w = i < _bodyEngagements.Length ? _bodyEngagements[i] : 0f;
				if (bio) _trunkPoseDiffAbsorb[i] = ResolveTrunkAbsorbBoneShareDeg(i) * w;
				else if (i < _cascadeBodyConsumed.Length) _trunkPoseDiffCascade[i] = _cascadeBodyConsumed[i] * w;
				if (leanBack) _trunkPoseDiffLeanBack[i] = ResolveLeanBackBoneShareDeg(i);
			}
		}


		internal Vector3 DiagTrunkPoseDifference(int bone)
		{
			WaitForSolve();
			RefreshTrunkPoseDifference();
			return bone < _trunkPoseDiff.Length ? _trunkPoseDiff[bone] : Vector3.zero;
		}


		internal Vector3 DiagTrunkPoseDifferenceSum
		{
			get
			{
				WaitForSolve();
				RefreshTrunkPoseDifference();
				return _trunkPoseDiffSum;
			}
		}



		internal Vector2 DiagTrunkPoseDifferenceBySource(int bone, int source)
		{
			WaitForSolve();
			RefreshTrunkPoseDifference();
			if (bone >= _trunkPoseDiff.Length) return Vector2.zero;
			return source switch
			{
				0 => _trunkPoseDiffAbsorb[bone],
				1 => _trunkPoseDiffCascade[bone],
				_ => _trunkPoseDiffLeanBack[bone],
			};
		}
	}
}
