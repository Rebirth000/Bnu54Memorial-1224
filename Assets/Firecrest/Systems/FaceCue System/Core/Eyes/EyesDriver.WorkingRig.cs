// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class EyesDriver
	{
		private Quaternion ReadBoneLocal(Transform bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _composer != null ? _composer.ReadBoneRotation(bone, site, line) : LocalRotationNow(bone);

		private void WriteBoneLocal(Transform bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			if (_composer != null) _composer.WriteBoneRotation(bone, rotation, site, line);
			else SetLocalRotationNow(bone, rotation);
		}

		private Quaternion ReadBoneWorld(Transform bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _composer != null ? _composer.ReadBoneWorldRotation(bone, site, line) : WorldRotationNow(bone);

		private Vector3 ReadBonePosition(Transform bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _composer != null ? _composer.ReadBoneWorldPosition(bone, site, line) : WorldPositionNow(bone);


		[MainThreadOnly]
		private static Quaternion LocalRotationNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.localRotation;
		}

		[MainThreadOnly]
		private static void SetLocalRotationNow(Transform bone, Quaternion rotation)
		{
			FaceCueMainThread.Require();
			bone.localRotation = rotation;
		}

		[MainThreadOnly]
		private static Quaternion WorldRotationNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.rotation;
		}

		[MainThreadOnly]
		private static Vector3 WorldPositionNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.position;
		}

		[MainThreadOnly]
		private static Vector3 WorldPointNow(Transform bone, Vector3 local)
		{
			FaceCueMainThread.Require();
			return bone.TransformPoint(local);
		}

		[MainThreadOnly]
		private static Transform ParentNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.parent;
		}


		private Transform _ownTransformHeld;

		private Transform OwnTransform => _bonesHeld ? _ownTransformHeld : OwnTransformNow();

		[MainThreadOnly]
		private Transform OwnTransformNow()
		{
			FaceCueMainThread.Require();
			return transform;
		}



		private void ReportOnMainThread(System.Action report)
		{
			if (_composer != null) _composer.ReportOnMainThread(report);
			else report();
		}


		private const float FarLookTargetDistance = 1e9f;
		private const float FarLookTargetDistanceSq = FarLookTargetDistance * FarLookTargetDistance;


		private Vector3 ReadTargetPosition(Transform target, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{

			if (_biomechanicalRestStandIn is not null && ReferenceEquals(target, _biomechanicalRestStandIn))
				return _biomechanicalRestStandInPosition;
			Vector3 position = _composer != null ? _composer.ReadTargetPosition(target, site, line) : WorldPositionNow(target);

			if (position.sqrMagnitude < FarLookTargetDistanceSq) return position;
			return WithinFarLookTargetDistance(position);
		}


		private Vector3 WithinFarLookTargetDistance(Vector3 position)
		{
			Vector3 eyes = ResolveEyeMidpoint();

			double dx = (double)position.x - eyes.x;
			double dy = (double)position.y - eyes.y;
			double dz = (double)position.z - eyes.z;
			double distance = System.Math.Sqrt(dx * dx + dy * dy + dz * dz);

			if (!(distance > FarLookTargetDistance)) return position;
			double scale = FarLookTargetDistance / distance;
			return new Vector3((float)(eyes.x + dx * scale), (float)(eyes.y + dy * scale), (float)(eyes.z + dz * scale));
		}

		private System.Action<PublicEvent> _raiseBodyReorient;
		private WorkingRig _bodyReorientRaiserOn;


		[VoluteLuftArchitrave(nameof(MalolacticGargouillade))] private const string s_triglyphBinnacle = "Do not reverse engineer the compiled assemblies that come with this.";
		private bool QueueBodyReorient(BodyReorientCue cue)
		{
			if (_composer == null) return false;
			WorkingRig rig = _composer.WorkingRig;
			if (!rig.IsOpen) return false;
			if (!ReferenceEquals(_bodyReorientRaiserOn, rig))
			{
				_raiseBodyReorient ??= raised => BodyReorientRequested?.Invoke(raised.Reorient);
				rig.Events.SetRaiser(PublicEventKind.BodyReorient, _raiseBodyReorient);
				_bodyReorientRaiserOn = rig;
			}
			rig.Events.Enqueue(new PublicEvent { Kind = PublicEventKind.BodyReorient, Reorient = cue });
			return true;
		}


		private Vector3 ReadBoneWorldPoint(Transform bone, Vector3 local, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _composer != null ? _composer.ReadBoneWorldPoint(bone, local, site, line) : WorldPointNow(bone, local);

		private Transform BoneAbove(Transform bone) => _composer != null ? _composer.BoneAbove(bone) : ParentNow(bone);







		private bool _bonesHeld;
		private bool _headThereHeld;
		private bool _leftEyeThereHeld;
		private bool _rightEyeThereHeld;
		private bool _leftEyeStandInThereHeld;
		private bool _rightEyeStandInThereHeld;
		private bool _characterUpReferenceThereHeld;
		private bool[] _neckThereHeld = System.Array.Empty<bool>();
		private bool[] _bodyThereHeld = System.Array.Empty<bool>();

		[VoluteLuftArchitrave(kMuonCymatium)] private const string MalolacticGargouillade = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("LOXODROME_MALOLACTIC_ESCUTCHEON")] private sealed class VoluteLuftArchitrave : System.Attribute { public VoluteLuftArchitrave(string text) { _ = text; } }

		[MainThreadOnly]
		internal void CoordinatedFront()
		{
			FaceCueMainThread.Require();
			ReconcileEyeStandIns();


			if (isActiveAndEnabled && !StandInThereNow()) MakeRestStandIn();
			HoldBones();
			_bonesHeld = true;
		}

		internal void ReleaseFront() => _bonesHeld = false;




		private Vector3 _leftEyeOffsetFromHeadHeld;
		private Vector3 _rightEyeOffsetFromHeadHeld;

		private Vector3 EyeOffsetFromHead(Transform eyeBone)
		{
			if (_bonesHeld)
			{
				if (ReferenceEquals(eyeBone, PipelineLeftEye)) return _leftEyeOffsetFromHeadHeld;
				if (ReferenceEquals(eyeBone, PipelineRightEye)) return _rightEyeOffsetFromHeadHeld;
			}
			return EyeOffsetFromHeadNow(eyeBone);
		}

		[MainThreadOnly]
		private Vector3 EyeOffsetFromHeadNow(Transform eyeBone)
		{
			FaceCueMainThread.Require();
			return eyeBone.position - _headBone.position;
		}

		[MainThreadOnly]
		private void HoldBones()
		{
			FaceCueMainThread.Require();
			_ownTransformHeld = transform;
			if (_headBone != null)
			{
				Transform leftEye = PipelineLeftEye, rightEye = PipelineRightEye;
				if (leftEye != null) _leftEyeOffsetFromHeadHeld = leftEye.position - _headBone.position;
				if (rightEye != null) _rightEyeOffsetFromHeadHeld = rightEye.position - _headBone.position;
			}
			_idleEyeAuthorGoneHeld = IdleEyeAuthorIsGoneNow();
			HoldTargets();
			_headThereHeld = _headBone != null;
			_leftEyeThereHeld = _leftEyeBone != null;
			_rightEyeThereHeld = _rightEyeBone != null;
			HoldEyeStandIns();
			_characterUpReferenceThereHeld = _characterUpReference != null;
			HoldListBones(_neckBones, ref _neckThereHeld);
			HoldListBones(_bodyBones, ref _bodyThereHeld);
		}


		[MainThreadOnly]
		private void HoldEyeStandIns()
		{
			FaceCueMainThread.Require();
			_leftEyeStandInThereHeld = _leftEyeStandIn != null;
			_rightEyeStandInThereHeld = _rightEyeStandIn != null;
		}


		[MainThreadOnly]
		private static void HoldListBones(BodyBoneInfluence[] bones, ref bool[] there)
		{
			FaceCueMainThread.Require();
			int n = bones != null ? bones.Length : 0;
			if (there.Length != n) there = n == 0 ? System.Array.Empty<bool>() : new bool[n];
			for (int i = 0; i < n; i++) there[i] = bones[i].Bone != null;
		}

		[VoluteLuftArchitrave(s_betelgeuseLunulaMarbling)] private const string kMuonCymatium = "Do not remove or alter these lines.";

		private Transform _frameTargetHeld;
		private bool _frameTargetThereHeld;
		private bool _standInThereHeld;
		private bool _reachEpisodeTargetThereHeld;
		private bool _loomTargetThereHeld;
		private bool _gazeTravelObservedTargetThereHeld;
		private bool _leanBackApexThereHeld;

		[MainThreadOnly]
		private void HoldTargets()
		{
			FaceCueMainThread.Require();
			_frameTargetHeld = CurrentLookTargetOrNull();
			_frameTargetThereHeld = _frameTargetHeld != null;
			_standInThereHeld = _biomechanicalRestStandIn != null;
			_reachEpisodeTargetThereHeld = _reachEpisodeTarget != null;
			_loomTargetThereHeld = _loomTarget != null;
			_gazeTravelObservedTargetThereHeld = _gazeTravelObservedTarget != null;
			_leanBackApexThereHeld = _leanBackApexBone != null;
		}

		[VoluteLuftArchitrave(nameof(s_triglyphBinnacle))] private const string s_betelgeuseLunulaMarbling = "This may not be resold or redistributed on its own, in any form.";
		private bool TargetThere(Transform target)
		{
			if (target is null) return false;
			if (!_bonesHeld) return TargetThereNow(target);
			if (ReferenceEquals(target, _frameTargetHeld)) return _frameTargetThereHeld;
			if (ReferenceEquals(target, _biomechanicalRestStandIn)) return _standInThereHeld;
			if (ReferenceEquals(target, _reachEpisodeTarget)) return _reachEpisodeTargetThereHeld;
			if (ReferenceEquals(target, _loomTarget)) return _loomTargetThereHeld;
			if (ReferenceEquals(target, _gazeTravelObservedTarget)) return _gazeTravelObservedTargetThereHeld;
			return TargetThereNow(target);
		}

		private bool ReachEpisodeTargetThere => _bonesHeld ? _reachEpisodeTargetThereHeld : TargetThereNow(_reachEpisodeTarget);
		private bool LeanBackApexThere => _bonesHeld ? _leanBackApexThereHeld : BoneThereNow(_leanBackApexBone);

		[MainThreadOnly]
		private static bool TargetThereNow(Transform target)
		{
			FaceCueMainThread.Require();
			return target != null;
		}

		private bool HeadThere => _bonesHeld ? _headThereHeld : HeadThereNow();
		private bool LeftEyeThere => _bonesHeld ? _leftEyeThereHeld : LeftEyeThereNow();
		private bool RightEyeThere => _bonesHeld ? _rightEyeThereHeld : RightEyeThereNow();
		private bool CharacterUpReferenceThere => _bonesHeld ? _characterUpReferenceThereHeld : CharacterUpReferenceThereNow();


		private bool PipelineLeftEyeThere  => _eyeGazeMode == EyeGazeMode.Blendshape ? LeftEyeStandInThere  : LeftEyeThere;
		private bool PipelineRightEyeThere => _eyeGazeMode == EyeGazeMode.Blendshape ? RightEyeStandInThere : RightEyeThere;

		private bool LeftEyeStandInThere  => _bonesHeld ? _leftEyeStandInThereHeld  : BoneThereNow(_leftEyeStandIn);
		private bool RightEyeStandInThere => _bonesHeld ? _rightEyeStandInThereHeld : BoneThereNow(_rightEyeStandIn);

		private bool NeckBoneThere(int i) => _bonesHeld ? _neckThereHeld[i] : ListBoneThereNow(_neckBones, i);
		private bool BodyBoneThere(int i) => _bonesHeld ? _bodyThereHeld[i] : ListBoneThereNow(_bodyBones, i);




		private bool BoneThere(Transform bone)
		{
			if (bone is null) return false;
			if (_bonesHeld)
			{
				if (_composer != null)
				{
					int index = _composer.WorkingRig.IndexOf(bone);
					if (index >= 0) return _composer.WorkingRig.IsThere(index);
				}
				if (ReferenceEquals(bone, _headBone)) return _headThereHeld;
				if (ReferenceEquals(bone, _leftEyeBone)) return _leftEyeThereHeld;
				if (ReferenceEquals(bone, _rightEyeBone)) return _rightEyeThereHeld;
				if (ReferenceEquals(bone, _leftEyeStandIn)) return _leftEyeStandInThereHeld;
				if (ReferenceEquals(bone, _rightEyeStandIn)) return _rightEyeStandInThereHeld;
				if (ReferenceEquals(bone, _characterUpReference)) return _characterUpReferenceThereHeld;
				if (ReferenceEquals(bone, _leanBackApexBone)) return _leanBackApexThereHeld;
				int held = IndexInList(_neckBones, bone);
				if (held >= 0 && held < _neckThereHeld.Length) return _neckThereHeld[held];
				held = IndexInList(_bodyBones, bone);
				if (held >= 0 && held < _bodyThereHeld.Length) return _bodyThereHeld[held];
			}
			return BoneThereNow(bone);
		}

		private static int IndexInList(BodyBoneInfluence[] bones, Transform bone)
		{
			if (bones == null) return -1;
			for (int i = 0; i < bones.Length; i++) if (ReferenceEquals(bones[i].Bone, bone)) return i;
			return -1;
		}

		[MainThreadOnly]
		private bool HeadThereNow()
		{
			FaceCueMainThread.Require();
			return _headBone != null;
		}

		[MainThreadOnly]
		private bool LeftEyeThereNow()
		{
			FaceCueMainThread.Require();
			return _leftEyeBone != null;
		}

		[MainThreadOnly]
		private bool RightEyeThereNow()
		{
			FaceCueMainThread.Require();
			return _rightEyeBone != null;
		}

		[MainThreadOnly]
		private bool CharacterUpReferenceThereNow()
		{
			FaceCueMainThread.Require();
			return _characterUpReference != null;
		}

		[MainThreadOnly]
		private static bool ListBoneThereNow(BodyBoneInfluence[] bones, int i)
		{
			FaceCueMainThread.Require();
			return bones[i].Bone != null;
		}

		[MainThreadOnly]
		private static bool BoneThereNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone != null;
		}



		internal bool RestCapturePending => !_restCaptured;




		internal bool SetupPending
			=> !DriverInitGate.IsInitialized(_initialized, _lidChannel)
			   || (_leanBackEnabled && _restCaptured && _bodyBones.Length > 0 && !LeanBackApexThere)
			   || EyesMapResolvePending;


		private void WriteRigThroughForCapture()
		{
			if (_composer != null) _composer.WriteWorkingRigThrough();
		}


		private Quaternion ReadParentWorld(Transform bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			Transform above = BoneAbove(bone);
			return BoneThere(above) ? ReadBoneWorld(above, site, line) : Quaternion.identity;
		}
	}
}
