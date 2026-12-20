// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	public partial class EyesDriver
	{




























		internal bool AutoSetupChainBones(int neckCount, int chestCount, int waistCount)
		{
			WaitForSolve();
			if (!HeadThere)
			{
				FaceCueConsole.Warning(
					"Bone Chain Not Set Up on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"Auto Setup builds the neck and body chain upward from the head bone, and none is assigned, so " +
					"nothing was set up. Assign the brain's Head Bone first.",
					this);
				return false;
			}
			if (_headBone.parent == null)
			{
				FaceCueConsole.Warning(
					"Bone Chain Not Set Up on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"Auto Setup builds the neck and body chain from the bones above the head bone, " +
					FaceCueConsole.Value(_headBone.name) + ", and it has none, so nothing was set up. Check that the " +
					"Head Bone is the character's head and not the top of the hierarchy.",
					this);
				return false;
			}

			int requestedNeck  = Mathf.Max(0, neckCount);
			int requestedChest = Mathf.Max(0, chestCount);
			int requestedWaist = Mathf.Max(0, waistCount);


			if (_autoSetupStopAboveHips)
			{
				ChainLandmarks landmarks = EyesChainLandmarks.Find(_headBone, ResolveCharacterAnimatorForChain(),
					useShape: true);
				if (EyesChainLandmarks.Bound(ref requestedNeck, ref requestedChest, ref requestedWaist, landmarks))
				{
					_autoSetupNeckCount = requestedNeck;
					_autoSetupChestCount = requestedChest;
					_autoSetupWaistCount = requestedWaist;
				}
			}
			int requestedBody  = requestedChest + requestedWaist;

			var collected = new List<Transform>();
			Transform current = _headBone.parent;
			while (current != null && collected.Count < requestedNeck + requestedBody)
			{
				collected.Add(current);
				current = current.parent;
			}

			int actualNeck  = Mathf.Min(requestedNeck, collected.Count);
			int remaining   = Mathf.Max(0, collected.Count - actualNeck);
			int actualChest = Mathf.Min(requestedChest, remaining);
			int actualWaist = Mathf.Min(requestedWaist, Mathf.Max(0, remaining - actualChest));
			int actualBody  = actualChest + actualWaist;

			ChainDistributionPreset preset = _autoSetupChainPreset;



			ChainShareSeed shareSeed = ChainShareForPreset(preset);
			_headChainShareYaw       = shareSeed.HeadYaw;
			_headChainSharePitchDown = shareSeed.HeadPitchDown;
			_headChainSharePitchUp   = shareSeed.HeadPitchUp;
			_headChainShareRoll      = shareSeed.HeadRoll;








			ChainBudget budget = BudgetForPreset(preset);
			float cervicalYaw       = _autoSetupCervicalYawDeg;
			float cervicalPitchDown = _autoSetupCervicalPitchDownDeg;
			float cervicalPitchUp   = _autoSetupCervicalPitchUpDeg;




			_headMaxYawDeg       = actualNeck == 0 ? cervicalYaw       : cervicalYaw       * budget.HeadFractionYaw;
			_headMaxPitchDownDeg = actualNeck == 0 ? cervicalPitchDown : cervicalPitchDown * budget.HeadFractionPitchDown;
			_headMaxPitchUpDeg   = actualNeck == 0 ? cervicalPitchUp   : cervicalPitchUp   * budget.HeadFractionPitchUp;
			float neckBudgetYaw       = cervicalYaw       - _headMaxYawDeg;
			float neckBudgetPitchDown = cervicalPitchDown - _headMaxPitchDownDeg;
			float neckBudgetPitchUp   = cervicalPitchUp   - _headMaxPitchUpDeg;

			_neckBones = new BodyBoneInfluence[actualNeck];
			for (int i = 0; i < actualNeck; i++)
				_neckBones[i] = BuildPresetNeckInfluence(
					collected[i], i, actualNeck, neckBudgetYaw,
					neckBudgetPitchDown, neckBudgetPitchUp);





			_bodyBones = new BodyBoneInfluence[actualBody];
			for (int i = 0; i < actualBody; i++)
			{
				bool isWaist = i >= actualChest;
				var influence = BuildPresetBodyInfluence(
					collected[actualNeck + i], i, actualChest, actualWaist);
				influence.IsWaistSegment = isWaist;
				_bodyBones[i] = influence;
			}

			ResizeChainStateBuffers();
			_restCaptured = false;


			ResolveEngineAncestors();




			if (!CharacterUpReferenceThere)
			{
				if (_brain == null) _brain = GetComponent<FaceCueBrain>();
				if (_brain != null && _brain.CharacterRoot != null)
					_characterUpReference = _brain.CharacterRoot.transform;
			}




			DetectChainLookAxes();

			var sb = new System.Text.StringBuilder();
			sb.Append("Set up upward from the head bone ").Append(FaceCueConsole.Value(_headBone.name)).Append(":");
			sb.Append("\n  Necks (").Append(actualNeck).Append("):");
			for (int i = 0; i < actualNeck; i++) sb.Append("\n    [").Append(i).Append("] ").Append(_neckBones[i].Bone.name);
			sb.Append("\n  Chest (").Append(actualChest).Append("):");
			for (int i = 0; i < actualChest; i++) sb.Append("\n    [").Append(i).Append("] ").Append(_bodyBones[i].Bone.name);
			sb.Append("\n  Waist (").Append(actualWaist).Append(", trunk-tagged):");
			for (int i = 0; i < actualWaist; i++) sb.Append("\n    [").Append(actualChest + i).Append("] ").Append(_bodyBones[actualChest + i].Bone.name);

			if (actualNeck < requestedNeck || actualChest < requestedChest || actualWaist < requestedWaist)
			{
				FaceCueConsole.Warning(
					"Bone Chain Shorter Than Asked on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"Auto Setup asked for " + FaceCueConsole.Value(requestedNeck) + " neck, " +
					FaceCueConsole.Value(requestedChest) + " chest and " + FaceCueConsole.Value(requestedWaist) +
					" waist bones above the head, and the rig has fewer, so it set up the bones listed below. Check that " +
					"they match the character's neck and spine.\n\n" + sb,
					this);
			}
			else
			{
				Debug.Log("[FaceCue] Bone Chain Set Up on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) +
					".\n\n" + sb, this);
			}
			return true;
		}

















		internal void RebuildFromCurrentPose()
		{
			if (SetAsideRebuildFromCurrentPose()) return;

			_restCaptured = false;
			CaptureRestPosesIfNeeded();
		}
























		internal void DetectChainLookAxes()
		{
			WaitForSolve();
			Vector3 reference = ResolveDetectionReference();

			if (HeadThere)
				_headBoneLookAxis = DetectLookAxisForBone(BindWorldRotation(_headBone), reference);

			if (_neckBones != null && _neckBones.Length > 0)
				_neckBoneLookAxis = VoteLookAxisForGroup(_neckBones, reference);

			if (_bodyBones != null && _bodyBones.Length > 0)
				_bodyBoneLookAxis = VoteLookAxisForGroup(_bodyBones, reference);




			Transform eyeProbe = LeftEyeThere ? _leftEyeBone : _rightEyeBone;
			if (eyeProbe != null)
				_eyeBoneLookAxis = DetectLookAxisForBone(BindWorldRotation(eyeProbe), reference);

			CaptureChainOpticalForwards(reference, ResolveCharacterUp());


			DetectChainUpSources();

			Debug.Log("[EyesDriver/AutoSetup] Detected look axes: head=" +
				_headBoneLookAxis + ", neck=" + _neckBoneLookAxis +
				", body=" + _bodyBoneLookAxis + ", eye=" + _eyeBoneLookAxis +
				". Verify with the harness gizmo aim lines.", this);
		}




		private Vector3 ResolveDetectionReference() => ResolveCharacterForward();





















		internal void RecaptureOpticalForwards()

		{
			if (SetAsideRecaptureOpticalForwards()) return;
			CaptureChainOpticalForwards(ResolveDetectionReference(), ResolveCharacterUp());
		}

















		private void DetectChainUpSources()
		{
			ResolveEngineAncestors();

			_leftEyeUpSource  = EyeClampUpSource.Detected;
			_rightEyeUpSource = EyeClampUpSource.Detected;
			_headUpSource     = EyeClampUpSource.Detected;
			_neckUpSource     = EyeClampUpSource.Detected;
			_bodyUpSource     = EyeClampUpSource.Detected;



			string degraded = DegradedDetectedGroups();
			Debug.Log("[EyesDriver/AutoSetup] Clamp up sources set to Detected for every group."
				+ (degraded.Length > 0
					? " No measured up on the ancestor of: " + degraded
					+ ", so those degrade to the bone-axis frame until a detect captures one."
					: " Every group's ancestor carries a measured up."), this);
		}


		private string DegradedDetectedGroups()
		{
			var sb = new StringBuilder();
			AppendIfDegraded(sb, "left eye", _leftEyeBone);
			AppendIfDegraded(sb, "right eye", _rightEyeBone);
			AppendIfDegraded(sb, "head", _headBone);
			if (_neckBones != null && _neckBones.Length > 0) AppendIfDegraded(sb, "neck", _neckBones[0].Bone);
			if (_bodyBones != null && _bodyBones.Length > 0) AppendIfDegraded(sb, "body", _bodyBones[0].Bone);
			return sb.ToString();
		}

		private void AppendIfDegraded(StringBuilder sb, string label, Transform bone)
		{


			if (bone == null || TryAncestorOpticalUp(bone, out _, out bool hasAncestor) || !hasAncestor) return;
			if (sb.Length > 0) sb.Append(", ");
			sb.Append(label);
		}











		internal bool DetectEyeBonesFromHead()
		{
			WaitForSolve();
			EnsureInitialized();
			if (!HeadThere && _brain != null) _headBone = _brain.HeadBone;
			if (!HeadThere)
			{
				FaceCueConsole.Warning(
					"Eye Bones Not Detected on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"The eye bones are searched for under the head bone, and none is assigned, so nothing was searched. " +
					"Assign the brain's Head Bone first.",
					this);
				return false;
			}

			var root = _brain != null ? _brain.CharacterRoot : gameObject;
			bool any = TryDetectEyeBones(root, _headBone, out Transform left, out Transform right);

			if (left != null)  _leftEyeBone  = left;
			if (right != null) _rightEyeBone = right;

			if (any)
			{
				Debug.Log("[EyesDriver/DetectEyes] Found left=" +
					(LeftEyeThere ? _leftEyeBone.name : "<none>") + ", right=" +
					(RightEyeThere ? _rightEyeBone.name : "<none>"), this);
			}
			else
			{
				FaceCueConsole.Warning(
					"Eye Bones Not Found on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"No bone under the head bone, " + FaceCueConsole.Value(_headBone.name) + ", reads as an eye, so the " +
					"eye bones are left as they were and gaze turns to the look shapes. Assign the eye bones by hand in the " +
					"Eyes driver's Setup if the character has them.",
					this);
			}



			_eyeGazeMode = any ? EyeGazeMode.Bone : EyeGazeMode.Blendshape;
			return any;
		}







		[FlagfallChignonTriglyphChenille(s_batingTanninEscapementMarver)] private const string rigelMyceliumMeson = "Stripping this out is not permitted.";


		internal static List<BoneRoleResolver.Candidate> RankEyeBones(
			GameObject root, Transform headBone, BoneRoleResolver.BoneSide side)
		{
			Transform avatarBone = null;
			var animator = root != null ? root.GetComponentInChildren<Animator>(true) : null;
			if (animator != null && animator.avatar != null && animator.avatar.isHuman)
				avatarBone = animator.GetBoneTransform(
					side == BoneRoleResolver.BoneSide.Left ? HumanBodyBones.LeftEye : HumanBodyBones.RightEye);

			Transform[] scope = headBone != null
				? headBone.GetComponentsInChildren<Transform>(true)
				: System.Array.Empty<Transform>();

			return BoneRoleResolver.Resolve(scope, BoneRoleResolver.EyeCore, side, avatarBone);
		}

















		internal static bool TryDetectEyeBones(GameObject root, Transform headBone, out Transform left, out Transform right)
		{
			BoneRoleResolver.TryGetConfident(RankEyeBones(root, headBone, BoneRoleResolver.BoneSide.Left), out left);
			BoneRoleResolver.TryGetConfident(RankEyeBones(root, headBone, BoneRoleResolver.BoneSide.Right), out right);
			return left != null || right != null;
		}








		[FlagfallChignonTriglyphChenille(kGanymedeFuseeZeitnot)] private const string s_batingTanninEscapementMarver = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("CHENILLE_CRINGLE_KETTLESTITCH")] private sealed class FlagfallChignonTriglyphChenille : System.Attribute { public FlagfallChignonTriglyphChenille(string text) { _ = text; } }

		private static LookAxis DetectLookAxisForBone(Quaternion boneWorld, Vector3 referenceFwd)
		{
			LookAxis best = LookAxis.PositiveZ;
			float bestDot = -2f;
			Vector3 refN = referenceFwd.normalized;
			var axes = new[] {
				LookAxis.PositiveZ, LookAxis.NegativeZ,
				LookAxis.PositiveY, LookAxis.NegativeY,
				LookAxis.PositiveX, LookAxis.NegativeX,
			};
			foreach (var axis in axes)
			{
				Vector3 axisLocal = AxisToLocalVector(axis);
				Vector3 worldFwd = boneWorld * axisLocal;
				float dot = Vector3.Dot(worldFwd.normalized, refN);
				if (dot > bestDot) { bestDot = dot; best = axis; }
			}
			return best;
		}

		private LookAxis VoteLookAxisForGroup(BodyBoneInfluence[] list, Vector3 referenceFwd)
		{
			if (list == null || list.Length == 0) return LookAxis.PositiveZ;
			var votes = new int[6];
			for (int i = 0; i < list.Length; i++)
			{
				if (list[i].Bone == null) continue;
				votes[(int)DetectLookAxisForBone(BindWorldRotation(list[i].Bone), referenceFwd)]++;
			}
			int bestIdx = 0;
			int bestVotes = votes[0];
			for (int i = 1; i < votes.Length; i++)
				if (votes[i] > bestVotes) { bestVotes = votes[i]; bestIdx = i; }
			return (LookAxis)bestIdx;
		}





		private const float CaptureReferenceSkewWarnDeg = 15f;





		private void CaptureChainOpticalForwards(Vector3 referenceFwd, Vector3 referenceUp)
		{
			WarnOnSkewedCaptureReferences(referenceFwd, referenceUp);

			CaptureSlotFrame(_leftEyeBone, referenceFwd, referenceUp,
				ref _leftEyeOpticalFwdLocal, ref _leftEyeOpticalUpLocal);
			CaptureSlotFrame(_rightEyeBone, referenceFwd, referenceUp,
				ref _rightEyeOpticalFwdLocal, ref _rightEyeOpticalUpLocal);
			CaptureSlotFrame(_headBone, referenceFwd, referenceUp,
				ref _headOpticalFwdLocal, ref _headOpticalUpLocal);

			CaptureGroupFrames(_neckBones, referenceFwd, referenceUp,
				ref _neckOpticalFwdLocal, ref _neckOpticalUpLocal);
			CaptureGroupFrames(_bodyBones, referenceFwd, referenceUp,
				ref _bodyOpticalFwdLocal, ref _bodyOpticalUpLocal);

			CaptureBonesBetween(referenceFwd, referenceUp);
			MeasureLeanBackApex();

			_boneFrameFingerprint = ComputeBoneFrameFingerprint();
		}




		private void CaptureBindPose(ref BodyBoneInfluence entry)
		{
			Transform bone = entry.Bone;
			bool resolves = bone != null && (HasDrivenGazeBoneAtOrAbove(bone)
				? TryResolveRestForCapture(bone, out _)
				: AboveChainResolves(bone));
			if (resolves)
			{
				entry.BindRotationLocal = BindLevelRotation(bone);
				entry.BindPositionLocal = BindLevelPosition(bone);
			}
			else
			{
				entry.BindRotationLocal = default;
				entry.BindPositionLocal = default;
			}
		}






		[FlagfallChignonTriglyphChenille(nameof(_emboiteHyponychiumCringle))] private const string kGanymedeFuseeZeitnot = "You may not pass it on as an asset in itself, altered or not.";
		private void CaptureBonesBetween(Vector3 referenceFwd, Vector3 referenceUp)
		{
			var neck = new List<BodyBoneInfluence>();
			var body = new List<BodyBoneInfluence>();
			var eyes = new List<BodyBoneInfluence>();

			if (HeadThere)
			{
				var path = new List<Transform>();
				int lastNeck = -1, firstBody = -1, topDriven = -1;

				for (Transform t = _headBone.parent; t != null; t = t.parent)
				{
					int index = path.Count;
					if (IsListedBone(_neckBones, t)) { lastNeck = index; topDriven = index; }
					else if (IsListedBone(_bodyBones, t)) { if (firstBody < 0) firstBody = index; topDriven = index; }
					path.Add(t);
				}

				if (topDriven < 0)
				{
					if (path.Count > 0) neck.Add(MeasureBoneBetween(path[0], referenceFwd, referenceUp));
				}
				else
				{
					int cervicalEnd = lastNeck >= 0 ? lastNeck : firstBody;
					for (int i = 0; i < topDriven; i++)
					{
						Transform t = path[i];
						if (IsListedBone(_neckBones, t) || IsListedBone(_bodyBones, t)) continue;
						(i < cervicalEnd ? neck : body).Add(MeasureBoneBetween(t, referenceFwd, referenceUp));
					}
				}

				AddEyeBonesBetween(eyes, _leftEyeBone, referenceFwd, referenceUp);
				AddEyeBonesBetween(eyes, _rightEyeBone, referenceFwd, referenceUp);
			}

			_neckBonesBetween = neck.ToArray();
			_bodyBonesBetween = body.ToArray();
			_eyeBonesBetween = eyes.ToArray();
			_bonesBetweenCaptured = true;
		}

		private void AddEyeBonesBetween(List<BodyBoneInfluence> into, Transform eye,
			Vector3 referenceFwd, Vector3 referenceUp)
		{
			if (eye == null || !eye.IsChildOf(_headBone)) return;
			for (Transform t = eye.parent; t != null && !ReferenceEquals(t, _headBone); t = t.parent)
			{
				bool already = false;
				for (int i = 0; i < into.Count; i++)
					if (ReferenceEquals(into[i].Bone, t)) { already = true; break; }
				if (!already) into.Add(MeasureBoneBetween(t, referenceFwd, referenceUp));
			}
		}

		private BodyBoneInfluence MeasureBoneBetween(Transform bone, Vector3 referenceFwd, Vector3 referenceUp)
		{
			var entry = new BodyBoneInfluence { Bone = bone };
			TryCaptureOpticalFrame(bone, referenceFwd, referenceUp, out entry.OpticalFwdLocal, out entry.OpticalUpLocal);
			CaptureBindPose(ref entry);
			return entry;
		}

		private static bool IsListedBone(BodyBoneInfluence[] list, Transform bone)
		{
			if (list == null) return false;
			for (int i = 0; i < list.Length; i++)
				if (ReferenceEquals(list[i].Bone, bone)) return true;
			return false;
		}





		private void MeasureLeanBackApex()
		{
			_leanBackApexMeasuredBone = null;
			_leanBackApexMeasuredLocal = Vector3.zero;

			Transform trunkRef = ResolveTrunkReferenceBone();
			if (!BoneThere(trunkRef) || !HeadThere) return;

			Vector3 apex;
			if (LeftEyeThere && RightEyeThere)
			{
				if (!TryBindPointInFrame(_leftEyeBone, trunkRef, out Vector3 left)
					|| !TryBindPointInFrame(_rightEyeBone, trunkRef, out Vector3 right)) return;
				apex = 0.5f * (left + right);
			}
			else if (!TryBindPointInFrame(_headBone, trunkRef, out apex)) return;

			_leanBackApexMeasuredBone = trunkRef;
			_leanBackApexMeasuredLocal = apex;
		}


		private bool TryBindPointInFrame(Transform bone, Transform frame, out Vector3 point)
		{
			point = Vector3.zero;
			for (Transform t = bone; t != null; t = t.parent)
			{
				if (ReferenceEquals(t, frame)) return true;
				point = BindLevelPosition(t) + BindLevelRotation(t) * Vector3.Scale(t.localScale, point);
			}
			return false;
		}













		[MainThreadOnly]
		internal void CaptureMissingBoneFrames()
		{
			FaceCueMainThread.Require();
			Vector3 referenceFwd = ResolveDetectionReference();
			Vector3 referenceUp = ResolveCharacterUp();

			FillSlotFrame(_leftEyeBone, referenceFwd, referenceUp, ref _leftEyeOpticalFwdLocal, ref _leftEyeOpticalUpLocal);
			FillSlotFrame(_rightEyeBone, referenceFwd, referenceUp, ref _rightEyeOpticalFwdLocal, ref _rightEyeOpticalUpLocal);
			FillSlotFrame(_headBone, referenceFwd, referenceUp, ref _headOpticalFwdLocal, ref _headOpticalUpLocal);
			FillGroupFrames(_neckBones, referenceFwd, referenceUp, ref _neckOpticalFwdLocal, ref _neckOpticalUpLocal);
			FillGroupFrames(_bodyBones, referenceFwd, referenceUp, ref _bodyOpticalFwdLocal, ref _bodyOpticalUpLocal);

			if (!_bonesBetweenCaptured) CaptureBonesBetween(referenceFwd, referenceUp);
			if (_leanBackApexMeasuredBone == null) MeasureLeanBackApex();
		}

		private void FillSlotFrame(Transform bone, Vector3 referenceFwd, Vector3 referenceUp,
			ref Vector3 fwdLocal, ref Vector3 upLocal)
		{
			if (bone == null || fwdLocal.sqrMagnitude > 1e-8f) return;
			if (TryCaptureOpticalFrame(bone, referenceFwd, referenceUp, out Vector3 fwd, out Vector3 up))
			{
				fwdLocal = fwd;
				upLocal = up;
			}
		}

		private void FillGroupFrames(BodyBoneInfluence[] list, Vector3 referenceFwd, Vector3 referenceUp,
			ref Vector3 groupFwd, ref Vector3 groupUp)
		{
			if (list == null) return;

			bool groupMissing = groupFwd.sqrMagnitude <= 1e-8f;
			for (int i = 0; i < list.Length; i++)
			{
				if (list[i].Bone == null) continue;

				if (list[i].OpticalFwdLocal.sqrMagnitude <= 1e-8f
					&& TryCaptureOpticalFrame(list[i].Bone, referenceFwd, referenceUp, out Vector3 fwd, out Vector3 up))
				{
					list[i].OpticalFwdLocal = fwd;
					list[i].OpticalUpLocal = up;
				}
				if (BindRotationMissing(list[i].BindRotationLocal)) CaptureBindPose(ref list[i]);


				if (groupMissing && list[i].OpticalFwdLocal.sqrMagnitude > 1e-8f)
				{
					groupFwd = list[i].OpticalFwdLocal;
					groupUp = list[i].OpticalUpLocal;
					groupMissing = false;
				}
			}
		}

		private static bool BindRotationMissing(Quaternion q) => q.x == 0f && q.y == 0f && q.z == 0f && q.w == 0f;
















		internal string ComputeBoneFrameFingerprint()
		{
			var sb = new StringBuilder(256);
			int wired = 0;

			wired += AppendBoneFingerprint(sb, "L", _leftEyeBone);
			wired += AppendBoneFingerprint(sb, "R", _rightEyeBone);
			wired += AppendBoneFingerprint(sb, "H", _headBone);
			wired += AppendGroupFingerprint(sb, "N", _neckBones);
			wired += AppendGroupFingerprint(sb, "B", _bodyBones);

			return wired == 0 ? string.Empty : Fnv1aHex(sb.ToString());
		}

		private int AppendGroupFingerprint(StringBuilder sb, string tag, BodyBoneInfluence[] list)
		{
			if (list == null) return 0;

			int wired = 0;
			for (int i = 0; i < list.Length; i++)
				wired += AppendBoneFingerprint(sb, tag + i.ToString(CultureInfo.InvariantCulture), list[i].Bone);
			return wired;
		}

		private int AppendBoneFingerprint(StringBuilder sb, string tag, Transform bone)
		{
			if (bone == null) return 0;

			sb.Append(tag).Append(':').Append(bone.name).Append('=');



			if (TryResolveRestForCapture(bone, out Quaternion rest))
				sb.Append(rest.x.ToString("F4", CultureInfo.InvariantCulture)).Append(',')
					.Append(rest.y.ToString("F4", CultureInfo.InvariantCulture)).Append(',')
					.Append(rest.z.ToString("F4", CultureInfo.InvariantCulture)).Append(',')
					.Append(rest.w.ToString("F4", CultureInfo.InvariantCulture));
			else
				sb.Append("norest");

			sb.Append(';');
			return 1;
		}





		internal bool HasCapturedBoneFrames => !string.IsNullOrEmpty(_boneFrameFingerprint);







		internal string BoneFrameFingerprint => _boneFrameFingerprint;







		internal bool BoneFrameFingerprintMatches()
			=> !HasCapturedBoneFrames
				|| string.Equals(_boneFrameFingerprint, ComputeBoneFrameFingerprint(), System.StringComparison.Ordinal);



















		internal bool TryFindUncapturedBoneFrame(out string slot)
		{
			slot = string.Empty;

			if (IsUncaptured(_leftEyeBone, StoredBoxFor(_leftEyeForwardSource,
				_leftEyeOpticalFwdLocal, _leftEyeAuthoredFwdLocal))) slot = "Left Eye";
			else if (IsUncaptured(_rightEyeBone, StoredBoxFor(_rightEyeForwardSource,
				_rightEyeOpticalFwdLocal, _rightEyeAuthoredFwdLocal))) slot = "Right Eye";
			else if (IsUncaptured(_headBone, StoredBoxFor(_headForwardSource,
				_headOpticalFwdLocal, _headAuthoredFwdLocal))) slot = "Head";
			else if (IsGroupUncaptured(_neckBones, _neckForwardSource, StoredBoxFor(_neckForwardSource,
				_neckOpticalFwdLocal, _neckAuthoredFwdLocal), "Neck", ref slot)) { }
			else IsGroupUncaptured(_bodyBones, _bodyForwardSource, StoredBoxFor(_bodyForwardSource,
				_bodyOpticalFwdLocal, _bodyAuthoredFwdLocal), "Body", ref slot);

			return !string.IsNullOrEmpty(slot);
		}

		private static bool IsGroupUncaptured(BodyBoneInfluence[] list, EyeForwardSource fwdSource,
			Vector3 groupFwd, string label, ref string slot)
		{
			if (list == null) return false;

			for (int i = 0; i < list.Length; i++)
			{
				if (list[i].Bone == null) continue;

				Vector3 entryFwd = StoredBoxFor(fwdSource,
					list[i].OpticalFwdLocal, list[i].AuthoredFwdLocal);
				Vector3 resolvedRung = entryFwd.sqrMagnitude > 1e-8f ? entryFwd : groupFwd;
				if (resolvedRung.sqrMagnitude > 1e-8f) continue;

				slot = label + " " + i.ToString(CultureInfo.InvariantCulture);
				return true;
			}

			return false;
		}

		private static bool IsUncaptured(Transform bone, Vector3 storedFwd)
			=> bone != null && storedFwd.sqrMagnitude <= 1e-8f;















		internal bool TryFindDegenerateBoneFrame(out string slot)
		{
			slot = string.Empty;
			if (!HasCapturedBoneFrames) return false;



			if (IsFrameDegenerate(_leftEyeBone, StoredBoxFor(_leftEyeOpticalUpSource,
				_leftEyeOpticalUpLocal, _leftEyeAuthoredUpLocal), LeftEyeOpticalFwd)) slot = "Left Eye";
			else if (IsFrameDegenerate(_rightEyeBone, StoredBoxFor(_rightEyeOpticalUpSource,
				_rightEyeOpticalUpLocal, _rightEyeAuthoredUpLocal), RightEyeOpticalFwd)) slot = "Right Eye";
			else if (IsFrameDegenerate(_headBone, StoredBoxFor(_headOpticalUpSource,
				_headOpticalUpLocal, _headAuthoredUpLocal), HeadOpticalFwd)) slot = "Head";
			else slot = FirstDegenerateGroupSlot();

			return !string.IsNullOrEmpty(slot);
		}

		private string FirstDegenerateGroupSlot()
		{
			if (_neckBones != null)
				for (int i = 0; i < _neckBones.Length; i++)
				{
					NeckOpticalFrameAt(i, out Vector3 fwd, out _);
					Vector3 storedUp = StoredBoxFor(_neckOpticalUpSource,
						_neckBones[i].OpticalUpLocal, _neckBones[i].AuthoredUpLocal);
					if (IsFrameDegenerate(_neckBones[i].Bone, storedUp, fwd))
						return "Neck " + i.ToString(CultureInfo.InvariantCulture);
				}

			if (_bodyBones != null)
				for (int i = 0; i < _bodyBones.Length; i++)
				{
					BodyOpticalFrameAt(i, out Vector3 fwd, out _);
					Vector3 storedUp = StoredBoxFor(_bodyOpticalUpSource,
						_bodyBones[i].OpticalUpLocal, _bodyBones[i].AuthoredUpLocal);
					if (IsFrameDegenerate(_bodyBones[i].Bone, storedUp, fwd))
						return "Body " + i.ToString(CultureInfo.InvariantCulture);
				}

			return string.Empty;
		}


		private static bool IsFrameDegenerate(Transform bone, Vector3 storedUp, Vector3 resolvedFwd)
		{
			if (bone == null) return false;
			if (storedUp.sqrMagnitude <= 1e-8f) return true;

			Vector3 squared = storedUp - Vector3.Dot(storedUp, resolvedFwd) * resolvedFwd;
			return squared.sqrMagnitude <= 1e-4f;
		}




		private static string Fnv1aHex(string s)
		{
			ulong hash = 14695981039346656037UL;
			for (int i = 0; i < s.Length; i++)
			{
				hash ^= s[i];
				hash *= 1099511628211UL;
			}
			return hash.ToString("x16", CultureInfo.InvariantCulture);
		}










		private void CaptureSlotFrame(Transform bone, Vector3 referenceFwd, Vector3 referenceUp,
			ref Vector3 fwdLocal, ref Vector3 upLocal)
		{
			if (bone == null) return;

			TryCaptureOpticalFrame(bone, referenceFwd, referenceUp, out Vector3 fwd, out Vector3 up);
			fwdLocal = fwd;
			upLocal = up;
		}

		private void CaptureGroupFrames(BodyBoneInfluence[] list,
			Vector3 referenceFwd, Vector3 referenceUp,
			ref Vector3 groupFwd, ref Vector3 groupUp)
		{
			if (list == null) return;

			bool haveRepresentative = false;

			for (int i = 0; i < list.Length; i++)
			{
				if (list[i].Bone == null) continue;

				TryCaptureOpticalFrame(list[i].Bone, referenceFwd, referenceUp,
					out Vector3 fwd, out Vector3 up);
				list[i].OpticalFwdLocal = fwd;
				list[i].OpticalUpLocal = up;
				CaptureBindPose(ref list[i]);

				if (haveRepresentative) continue;



				groupFwd = fwd;
				groupUp = up;
				haveRepresentative = true;
			}
		}



















		private bool TryCaptureOpticalFrame(Transform bone, Vector3 referenceFwd, Vector3 referenceUp,
			out Vector3 fwdLocal, out Vector3 upLocal)
		{
			fwdLocal = Vector3.zero;
			upLocal = Vector3.zero;

			if (bone == null || referenceFwd.sqrMagnitude < 1e-8f) return false;
			if (!TryResolveRestForCapture(bone, out Quaternion restLocal)) return false;

			return TryFrameFromBind(BindWorldRotation(bone.parent), restLocal, referenceFwd, referenceUp,
				out fwdLocal, out upLocal);
		}



















		private bool TryCaptureOpticalFrameBelow(Transform bone, Transform measured, Vector3 measuredFwdLocal,
			Vector3 measuredUpLocal, Quaternion restLocal, out Vector3 fwdLocal, out Vector3 upLocal)
		{
			fwdLocal = Vector3.zero;
			upLocal = Vector3.zero;

			if (bone == null || measured == null || ReferenceEquals(bone, measured) || !bone.IsChildOf(measured)
				|| measuredFwdLocal.sqrMagnitude < 1e-8f) return false;

			return TryFrameFromBind(BindRotationBelow(bone.parent, measured), restLocal, measuredFwdLocal, measuredUpLocal,
				out fwdLocal, out upLocal);
		}



		private static bool TryFrameFromBind(Quaternion parentBind, Quaternion restLocal, Vector3 referenceFwd,
			Vector3 referenceUp, out Vector3 fwdLocal, out Vector3 upLocal)
		{
			fwdLocal = Vector3.zero;
			upLocal = Vector3.zero;

			Quaternion toLocal = Quaternion.Inverse(parentBind * restLocal);

			Vector3 fwd = toLocal * referenceFwd.normalized;
			if (fwd.sqrMagnitude <= 1e-8f) return false;
			fwdLocal = fwd.normalized;



			if (referenceUp.sqrMagnitude > 1e-8f)
				upLocal = toLocal * referenceUp.normalized;

			return true;
		}



		private Vector3 CaptureOpticalFwd(Transform bone, Vector3 referenceFwd)
		{
			TryCaptureOpticalFrame(bone, referenceFwd, Vector3.zero, out Vector3 fwd, out _);
			return fwd;
		}






		private void WarnOnSkewedCaptureReferences(Vector3 referenceFwd, Vector3 referenceUp)
		{
			if (referenceFwd.sqrMagnitude < 1e-8f || referenceUp.sqrMagnitude < 1e-8f) return;

			float skewDeg = Mathf.Abs(90f - Vector3.Angle(referenceFwd, referenceUp));
			if (skewDeg < CaptureReferenceSkewWarnDeg) return;

			FaceCueConsole.Warning(
				"Character Up Reference Tilted on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The Character Up Reference sits " + FaceCueConsole.Value(Mathf.RoundToInt(skewDeg)) + " degrees off " +
				"square with the way the character faces, so every up direction Auto Setup records carries that tilt. " +
				"Check the Character Up Reference and the rotation of the object the Eyes driver is on.",
				this);
		}

		private static Transform FirstNonNullBone(BodyBoneInfluence[] list)
		{
			if (list == null) return null;
			for (int i = 0; i < list.Length; i++)
				if (list[i].Bone != null) return list[i].Bone;
			return null;
		}












		private Quaternion BindWorldRotation(Transform bone)
		{
			if (bone == null) return Quaternion.identity;

			Transform anchor = BindAnchorFor(bone);
			return anchor.rotation * BindRotationBelow(bone, anchor);
		}


		private Quaternion BindRotationBelow(Transform bone, Transform anchor)
		{
			Quaternion composed = Quaternion.identity;
			for (Transform t = bone; t != null && !ReferenceEquals(t, anchor); t = t.parent)
				composed = BindLevelRotation(t) * composed;
			return composed;
		}







		private Quaternion BindLevelRotation(Transform t)
			=> HasDrivenGazeBoneAtOrAbove(t) ? BindLocalRotation(t) : AboveChainRotation(t);

		private Vector3 BindLevelPosition(Transform t)
			=> HasDrivenGazeBoneAtOrAbove(t) ? BindLocalPosition(t) : AboveChainPosition(t);

		private Quaternion AboveChainRotation(Transform t)
			=> BoneRestUtil.TryResolveModelRest(t, _restPoseSource, allowAvatar: false, out Quaternion rest, out _, out _)
				? rest : t.localRotation;

		private Vector3 AboveChainPosition(Transform t)
			=> BoneRestUtil.TryResolveModelRest(t, _restPoseSource, allowAvatar: false, out _, out Vector3 rest, out _)
				? rest : t.localPosition;



		private bool HasDrivenGazeBoneAtOrAbove(Transform bone)
		{
			for (Transform t = bone; t != null; t = t.parent)
				if (ReferenceEquals(t, _headBone) || ReferenceEquals(t, _leftEyeBone) || ReferenceEquals(t, _rightEyeBone)
					|| IsListedBone(_neckBones, t) || IsListedBone(_bodyBones, t))
					return true;
			return false;
		}



		private Transform BindAnchorFor(Transform bone)
		{
			Transform frame = CharacterFrame;
			if (frame != null && bone.IsChildOf(frame)) return frame;

			Transform top = bone;
			while (top.parent != null) top = top.parent;
			return top;
		}









		private Quaternion BindLocalRotation(Transform bone)
			=> TryResolveRestForCapture(bone, out Quaternion rest) ? rest : bone.localRotation;


		private Vector3 BindLocalPosition(Transform bone)
			=> TryResolveRestPositionForCapture(bone, out Vector3 rest) ? rest : bone.localPosition;















		internal bool BindChainRestsResolve(Transform bone)
		{
			if (bone == null) return true;

			Transform anchor = BindAnchorFor(bone);
			for (Transform t = bone; t != null && !ReferenceEquals(t, anchor); t = t.parent)
				if (HasDrivenGazeBoneAtOrAbove(t) ? !TryResolveRestForCapture(t, out _) : !AboveChainResolves(t)) return false;

			return true;
		}


		private bool AboveChainResolves(Transform t)
		{
#if UNITY_EDITOR
			return BoneRestUtil.ModelSourceFor(t, _restPoseSource, out _) != null;
#else
			return t != null;
#endif
		}




		internal BodyBoneInfluence[] BonesBetween(DrivenBoneSlot slot) => slot switch
		{
			DrivenBoneSlot.Neck     => _neckBonesBetween ?? System.Array.Empty<BodyBoneInfluence>(),
			DrivenBoneSlot.Body     => _bodyBonesBetween ?? System.Array.Empty<BodyBoneInfluence>(),
			DrivenBoneSlot.LeftEye  => _eyeBonesBetween ?? System.Array.Empty<BodyBoneInfluence>(),
			DrivenBoneSlot.RightEye => _eyeBonesBetween ?? System.Array.Empty<BodyBoneInfluence>(),
			_                       => System.Array.Empty<BodyBoneInfluence>(),
		};


		internal bool BonesBetweenCaptured => _bonesBetweenCaptured;


		internal enum DrivenBoneSlot
		{

			LeftEye,

			RightEye,

			Head,

			Neck,

			Body,
		}













		internal Vector3 DetectOpticalForwardForSlot(DrivenBoneSlot slot)
		{
			WaitForSolve();
			DetectOpticalFrameForSlot(slot, out Vector3 fwd, out _);
			return fwd;
		}



















		internal void DetectOpticalFrameForSlot(DrivenBoneSlot slot, out Vector3 fwdLocal, out Vector3 upLocal)

		{
			WaitForSolve();
			TryCaptureOpticalFrame(BoneForSlot(slot), ResolveDetectionReference(), ResolveCharacterUp(),
				out fwdLocal, out upLocal);
		}

		private Transform BoneForSlot(DrivenBoneSlot slot)
		{
			return slot switch
			{
				DrivenBoneSlot.LeftEye  => _leftEyeBone,
				DrivenBoneSlot.RightEye => _rightEyeBone,
				DrivenBoneSlot.Head     => _headBone,
				DrivenBoneSlot.Neck     => FirstNonNullBone(_neckBones),
				DrivenBoneSlot.Body     => FirstNonNullBone(_bodyBones),
				_                       => null,
			};
		}











		internal Vector3 ResolveForwardForSlot(DrivenBoneSlot slot, EyeForwardSource source, Vector3 capturedOpticalFwd)
		{
			LookAxis axis = slot switch
			{
				DrivenBoneSlot.LeftEye  => _eyeBoneLookAxis,
				DrivenBoneSlot.RightEye => _eyeBoneLookAxis,
				DrivenBoneSlot.Head     => _headBoneLookAxis,
				DrivenBoneSlot.Neck     => _neckBoneLookAxis,
				DrivenBoneSlot.Body     => _bodyBoneLookAxis,
				_                       => LookAxis.PositiveZ,
			};
			return ResolveForward(source, capturedOpticalFwd, axis);
		}

















		internal Vector3 ResolveUpForSlot(DrivenBoneSlot slot, EyeForwardSource fwdSource,
			EyeUpSource upSource, Vector3 capturedOpticalFwd, Vector3 capturedUp)
			=> ResolveUp(upSource, capturedUp,
				ResolveForwardForSlot(slot, fwdSource, capturedOpticalFwd));



























		private const float CervicalHeadShareYaw       = 0.65f;
		private const float CervicalHeadSharePitchDown = 0.25f;
		private const float CervicalHeadSharePitchUp   = 0.25f;

		private readonly struct ChainBudget
		{
			public readonly float HeadFractionYaw;
			public readonly float HeadFractionPitchDown;
			public readonly float HeadFractionPitchUp;

			public ChainBudget(float headBias)
			{




				HeadFractionYaw       = Mathf.Clamp(CervicalHeadShareYaw * headBias, 0.05f, 0.90f);
				HeadFractionPitchDown = Mathf.Clamp(CervicalHeadSharePitchDown * headBias, 0.05f, 0.90f);
				HeadFractionPitchUp   = Mathf.Clamp(CervicalHeadSharePitchUp * headBias, 0.05f, 0.90f);
			}
		}

		private static ChainBudget BudgetForPreset(ChainDistributionPreset preset)
		{
			switch (preset)
			{

				case ChainDistributionPreset.Natural:   return new ChainBudget(1.00f);

				case ChainDistributionPreset.HeadHeavy:  return new ChainBudget(1.33f);

				case ChainDistributionPreset.BodyHeavy:  return new ChainBudget(0.83f);
				default:                                 return new ChainBudget(1.00f);
			}
		}




		private static float TaperedShare(float budget, int index, int count)
		{
			if (count <= 0) return 0f;
			int sumWeights = count * (count + 1) / 2;
			int weight     = count - index;
			return budget * weight / sumWeights;
		}





		private static float EvenShare(float budget, int count)
			=> count <= 0 ? 0f : budget / count;





		private static BodyBoneInfluence BuildPresetNeckInfluence(
			Transform bone, int index, int neckCount,
			float neckBudgetYaw, float neckBudgetPitchDown, float neckBudgetPitchUp)
		{
			return new BodyBoneInfluence
			{
				Bone            = bone,
				MaxYawDeg       = TaperedShare(neckBudgetYaw, index, neckCount),
				MaxPitchDownDeg = EvenShare(neckBudgetPitchDown, neckCount),
				MaxPitchUpDeg   = EvenShare(neckBudgetPitchUp, neckCount),
			};
		}





		private const float TrunkUpperThoracicTwistDeg = 13.0f;
		private const float TrunkLowerThoracicTwistDeg = 21.9f;
		private const float TrunkLumbarTwistDeg        = 8.35f;
		private const float TrunkUpperThoracicFlexionDeg = 4.2f;
		private const float TrunkLowerThoracicFlexionDeg = 14.9f;
		private const float TrunkLumbarFlexionDeg        = 55.4f;
		private const float TrunkUpperThoracicExtensionDeg = 10.1f;
		private const float TrunkLowerThoracicExtensionDeg = 5.4f;
		private const float TrunkLumbarExtensionDeg        = 23.4f;






		[FlagfallChignonTriglyphChenille(nameof(rigelMyceliumMeson))] private const string _emboiteHyponychiumCringle = "Training a model on these sources needs the author's agreement first.";
		private static BodyBoneInfluence BuildPresetBodyInfluence(
			Transform bone, int index, int chestCount, int waistCount)
		{
			return new BodyBoneInfluence
			{
				Bone            = bone,
				MaxYawDeg       = TrunkRegionShare(index, chestCount, waistCount,
					TrunkUpperThoracicTwistDeg, TrunkLowerThoracicTwistDeg, TrunkLumbarTwistDeg),
				MaxPitchDownDeg = TrunkRegionShare(index, chestCount, waistCount,
					TrunkUpperThoracicFlexionDeg, TrunkLowerThoracicFlexionDeg, TrunkLumbarFlexionDeg),
				MaxPitchUpDeg   = TrunkRegionShare(index, chestCount, waistCount,
					TrunkUpperThoracicExtensionDeg, TrunkLowerThoracicExtensionDeg, TrunkLumbarExtensionDeg),
			};
		}


		private static float TrunkRegionShare(int index, int chestCount, int waistCount,
			float upperThoracic, float lowerThoracic, float lumbar)
		{
			float from, span;
			if (chestCount > 0 && waistCount > 0)
			{
				bool chest = index < chestCount;
				span = chest ? 2f / chestCount : 1f / waistCount;
				from = chest ? index * span : 2f + (index - chestCount) * span;
			}
			else
			{
				span = 3f / (chestCount + waistCount);
				from = index * span;
			}
			float to = from + span;
			return RegionOverlap(from, to, 0) * upperThoracic
				+ RegionOverlap(from, to, 1) * lowerThoracic
				+ RegionOverlap(from, to, 2) * lumbar;
		}


		private static float RegionOverlap(float from, float to, int region)
			=> Mathf.Max(0f, Mathf.Min(to, region + 1f) - Mathf.Max(from, region));





		private readonly struct ChainShareSeed
		{
			public readonly float HeadYaw;
			public readonly float HeadPitchDown;
			public readonly float HeadPitchUp;
			public readonly float HeadRoll;

			public ChainShareSeed(float headYaw, float headPitchDown, float headPitchUp, float headRoll)
			{
				HeadYaw       = headYaw;
				HeadPitchDown = headPitchDown;
				HeadPitchUp   = headPitchUp;
				HeadRoll      = headRoll;
			}
		}





		private static ChainShareSeed ChainShareForPreset(ChainDistributionPreset preset)
		{
			return new ChainShareSeed(0.77f, 0.26f, 0.36f, 0.12f);
		}

		/// <summary>Auto-setup hint: how many parents above the head bone count as necks.</summary>
		public int AutoSetupNeckCount
		{
			get => _autoSetupNeckCount;
			set => _autoSetupNeckCount = Mathf.Max(0, value);
		}

		/// <summary>Auto-setup hint: chest-level body bones. Populated with IsWaistSegment = false.</summary>
		public int AutoSetupChestCount
		{
			get => _autoSetupChestCount;
			set => _autoSetupChestCount = Mathf.Max(0, value);
		}

		/// <summary>Auto-setup hint: lumbar / waist bones. Populated with IsWaistSegment = true, the trunk's driving segment.</summary>
		public int AutoSetupWaistCount
		{
			get => _autoSetupWaistCount;
			set => _autoSetupWaistCount = Mathf.Max(0, value);
		}


		internal int AutoSetupBodyCount => _autoSetupChestCount + _autoSetupWaistCount;


		internal bool AutoSetupStopAboveHips
		{
			get => _autoSetupStopAboveHips;
			set => _autoSetupStopAboveHips = value;
		}



		private Animator ResolveCharacterAnimatorForChain()
		{
			Animator a = HeadThere ? _headBone.GetComponentInParent<Animator>() : null;
			return a != null ? a : GetComponentInParent<Animator>();
		}

		/// <summary>Chain distribution template applied when the auto-setup populate runs.</summary>
		public ChainDistributionPreset AutoSetupChainPreset
		{
			get => _autoSetupChainPreset;
			set => _autoSetupChainPreset = value;
		}

		[SerializeField, HideInInspector]
		private bool _intermediateParentNoticeDismissed;






		internal bool IntermediateParentNoticeDismissed
		{
			get => _intermediateParentNoticeDismissed;
			set => _intermediateParentNoticeDismissed = value;
		}





		private readonly Dictionary<Transform, Transform> _engineAncestors = new Dictionary<Transform, Transform>();













		internal void ResolveEngineAncestors()
		{
			_engineAncestors.Clear();
			_warnedEyeFrameFallback = false;

			int nn = _neckBones != null ? _neckBones.Length : 0;
			int n  = _bodyBones != null ? _bodyBones.Length : 0;

			Transform headAncestor = nn > 0 ? _neckBones[0].Bone : (n > 0 ? _bodyBones[0].Bone : null);
			if (HeadThere) _engineAncestors[_headBone] = headAncestor;

			if (_leftEyeBone  != null) _engineAncestors[_leftEyeBone]  = _headBone;
			if (RightEyeThere) _engineAncestors[_rightEyeBone] = _headBone;

			for (int i = 0; i < nn; i++)
			{
				Transform ancestor = i < nn - 1 ? _neckBones[i + 1].Bone : (n > 0 ? _bodyBones[0].Bone : null);
				if (NeckBoneThere(i)) _engineAncestors[_neckBones[i].Bone] = ancestor;
			}
			for (int i = 0; i < n; i++)
			{
				Transform ancestor = i < n - 1 ? _bodyBones[i + 1].Bone : null;
				if (BodyBoneThere(i)) _engineAncestors[_bodyBones[i].Bone] = ancestor;
			}
		}







		internal Transform EngineAncestorFor(Transform bone)
			=> bone != null && _engineAncestors.TryGetValue(bone, out Transform ancestor) ? ancestor : null;

#if UNITY_EDITOR






		internal bool GazeHasIntermediateParent()
		{
			if (EyeUnderIntermediateParent(_leftEyeBone)) return true;
			if (EyeUnderIntermediateParent(_rightEyeBone)) return true;

			int nn = _neckBones != null ? _neckBones.Length : 0;
			int n  = _bodyBones != null ? _bodyBones.Length : 0;

			for (int i = 0; i < n; i++)
			{
				Transform ancestor = i < n - 1 ? _bodyBones[i + 1].Bone : null;
				if (BoneSkipsDrivenAncestor(_bodyBones[i].Bone, ancestor)) return true;
			}
			for (int i = 0; i < nn; i++)
			{
				Transform ancestor = i < nn - 1 ? _neckBones[i + 1].Bone : (n > 0 ? _bodyBones[0].Bone : null);
				if (BoneSkipsDrivenAncestor(_neckBones[i].Bone, ancestor)) return true;
			}
			Transform headAncestor = nn > 0 ? _neckBones[0].Bone : (n > 0 ? _bodyBones[0].Bone : null);
			if (BoneSkipsDrivenAncestor(_headBone, headAncestor)) return true;

			return false;
		}




		internal bool SlotHasIntermediateParent(DrivenBoneSlot slot)
		{
			int nn = _neckBones != null ? _neckBones.Length : 0;
			int n  = _bodyBones != null ? _bodyBones.Length : 0;
			switch (slot)
			{
				case DrivenBoneSlot.LeftEye:  return EyeUnderIntermediateParent(_leftEyeBone);
				case DrivenBoneSlot.RightEye: return EyeUnderIntermediateParent(_rightEyeBone);
				case DrivenBoneSlot.Head:
					return BoneSkipsDrivenAncestor(_headBone,
						nn > 0 ? _neckBones[0].Bone : (n > 0 ? _bodyBones[0].Bone : null));
				case DrivenBoneSlot.Neck:
					for (int i = 0; i < nn; i++)
						if (BoneSkipsDrivenAncestor(_neckBones[i].Bone,
							i < nn - 1 ? _neckBones[i + 1].Bone : (n > 0 ? _bodyBones[0].Bone : null)))
							return true;
					return false;
				case DrivenBoneSlot.Body:
					for (int i = 0; i < n; i++)
						if (BoneSkipsDrivenAncestor(_bodyBones[i].Bone,
							i < n - 1 ? _bodyBones[i + 1].Bone : null))
							return true;
					return false;
				default: return false;
			}
		}


		private bool EyeUnderIntermediateParent(Transform eye)
			=> eye != null && HeadThere && !ReferenceEquals(eye.parent, _headBone);



		private static bool BoneSkipsDrivenAncestor(Transform bone, Transform drivenAncestor)
			=> bone != null && drivenAncestor != null && bone.parent != drivenAncestor;
#endif
	}
}
