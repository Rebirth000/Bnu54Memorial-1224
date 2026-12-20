// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{











	public partial class FaceCueBrain
	{
		private const float EyesAboveHeadShare = 0.045f;
		private const float EyesAheadOfHeadShare = 0.05f;
		private const float EyeSpacingShare = 0.04f;
		private const float MouthBelowEyesSpacings = 1.1f;
		private const float ChestHeightShare = 0.77f;


		private const float MinimumStature = 0.3f;
		private const float FallbackStature = 1.6f;

		private const int PartCount = 3;

		[IsochronismStyraxEnfleurage(_pirouetteHyperon)] private const string _colophonLatticino = "This notice is to be left where it is.";
		[NonSerialized] private Transform[] _partStandIns;
		[NonSerialized] private bool _hasPartStandIns;
		[NonSerialized] private Action _placePartStandInsAction;

		[IsochronismStyraxEnfleurage(nameof(_colophonLatticino))] private const string _pirouetteHyperon = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("EPONYCHIUM_MARBLING")] private sealed class IsochronismStyraxEnfleurage : Attribute { public IsochronismStyraxEnfleurage(string text) { _ = text; } }
		[NonSerialized] private EyesDriver _lookPointsEyes;
		[NonSerialized] private Transform _lookPointsHead;
		[NonSerialized] private Transform _lookPointsLeftEye;
		[NonSerialized] private Transform _lookPointsRightEye;
		[NonSerialized] private Transform _lookPointsChest;
		[NonSerialized] private Transform _lookPointsFrame;
		[NonSerialized] private Vector3 _lookPointsHeadDown;
		[NonSerialized] private Vector3 _lookPointsHeadForward;
		[NonSerialized] private float _lookPointsStature;
		[NonSerialized] private bool _lookPointsCached;

		private static readonly Vector3[] s_headAxes =
		{
			Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back,
		};

		/// <inheritdoc/>
		[MainThreadOnly]
		public override Transform GetLookAtPartTransform(LookAtPart part)
		{
			FaceCueMainThread.Require();
			int index = PartIndex(part);
			if (_partStandIns == null) _partStandIns = new Transform[PartCount];
			Transform standIn = _partStandIns[index];
			return standIn != null ? standIn : MakePartStandIn(part, index);
		}

		/// <inheritdoc/>
		[MainThreadOnly]
		public override Vector3 GetLookAtPartPosition(LookAtPart part) => GetLookAtPartTransform(part).position;

		private static int PartIndex(LookAtPart part)
		{
			int index = (int)part;
			if (index < 0 || index >= PartCount)
				throw new ArgumentOutOfRangeException(nameof(part), part, "Not a part FaceCue keeps a point on.");
			return index;
		}

		[MainThreadOnly]
		private Transform MakePartStandIn(LookAtPart part, int index)
		{
			FaceCueMainThread.Require();
			var go = new GameObject("FaceCue " + part + " Point (" + FaceCueConsole.CharacterName(this) + ")");
			go.hideFlags = HideFlags.HideAndDontSave;
			Transform standIn = go.transform;
			_partStandIns[index] = standIn;
			_hasPartStandIns = true;
			HookPartStandInPlacement(Resolver);

			standIn.position = ResolveLookPoint(part);
			return standIn;
		}


		private void HookPartStandInPlacement(FaceCueResolver resolver)
		{
			if (resolver == null) return;
			if (_placePartStandInsAction == null) _placePartStandInsAction = PlacePartStandIns;
			resolver.WorkingRig.BeforeEvents = _placePartStandInsAction;
		}


		[MainThreadOnly]
		internal void PlacePartStandIns()
		{
			if (!_hasPartStandIns) return;
			FaceCueMainThread.Require();
			for (int i = 0; i < PartCount; i++)
			{
				Transform standIn = _partStandIns[i];
				if (standIn != null) standIn.position = ResolveLookPoint((LookAtPart)i);
			}
		}

		[MainThreadOnly]
		private void DestroyPartStandIns()
		{
			FaceCueMainThread.Require();
			_hasPartStandIns = false;
			_lookPointsCached = false;
			if (_partStandIns == null) return;
			for (int i = 0; i < PartCount; i++)
			{
				Transform standIn = _partStandIns[i];
				_partStandIns[i] = null;
				if (standIn != null) DestroyImmediate(standIn.gameObject);
			}
		}



		[MainThreadOnly]
		private void CacheLookPoints()
		{
			FaceCueMainThread.Require();
			_lookPointsCached = true;
			_lookPointsHead = HeadBone;
			_lookPointsFrame = CharacterFrame;
			_lookPointsLeftEye = null;
			_lookPointsRightEye = null;
			_lookPointsChest = null;


			EyesDriver eyes = _eyesDriver != null || _siblingsHeld ? _eyesDriver : Eyes;
			_lookPointsEyes = eyes;

			Transform leftEye = eyes != null ? eyes.GazeLeftEye : null;
			Transform rightEye = eyes != null ? eyes.GazeRightEye : null;
			if (leftEye != null && rightEye != null)
			{
				_lookPointsLeftEye = leftEye;
				_lookPointsRightEye = rightEye;
			}

			var animator = CharacterRoot.GetComponentInChildren<Animator>(true);
			if (animator != null && animator.avatar != null && animator.avatar.isHuman)
			{
				_lookPointsChest = animator.GetBoneTransform(HumanBodyBones.UpperChest);
				if (_lookPointsChest == null) _lookPointsChest = animator.GetBoneTransform(HumanBodyBones.Chest);
				if (_lookPointsChest == null) _lookPointsChest = animator.GetBoneTransform(HumanBodyBones.Spine);
			}

			Vector3 up = _lookPointsFrame.up;
			Transform head = _lookPointsHead != null ? _lookPointsHead : transform;
			float stature = Vector3.Dot(head.position - _lookPointsFrame.position, up);
			_lookPointsStature = stature >= MinimumStature ? stature : FallbackStature;




			int down = NearestHeadAxis(head.rotation, -up, -1);
			int forward = NearestHeadAxis(head.rotation, _lookPointsFrame.forward, down);
			_lookPointsHeadDown = s_headAxes[down];
			_lookPointsHeadForward = s_headAxes[forward];
		}

		private static int NearestHeadAxis(Quaternion rotation, Vector3 direction, int exclude)
		{
			int best = 0;
			float bestDot = float.NegativeInfinity;
			for (int i = 0; i < s_headAxes.Length; i++)
			{

				if (exclude >= 0 && i / 2 == exclude / 2) continue;
				float dot = Vector3.Dot(rotation * s_headAxes[i], direction);
				if (dot > bestDot)
				{
					bestDot = dot;
					best = i;
				}
			}
			return best;
		}

		[MainThreadOnly]
		private Vector3 ResolveLookPoint(LookAtPart part)
		{
			FaceCueMainThread.Require();

			bool eyeGone = _lookPointsLeftEye is not null && _lookPointsLeftEye == null;
			if (!_lookPointsCached || _lookPointsFrame == null || !ReferenceEquals(_lookPointsHead, HeadBone) || eyeGone)
				CacheLookPoints();

			Transform head = _lookPointsHead != null ? _lookPointsHead : transform;
			Vector3 headPosition = head.position;
			Quaternion headRotation = head.rotation;


			Vector3 downLocal = _lookPointsHeadDown;
			Vector3 forwardLocal = _lookPointsHeadForward;
			EyesDriver eyes = _lookPointsEyes;
			if (eyes != null && eyes.TryGetHeadFaceFrame(out Transform measuredHead, out Vector3 fwd, out Vector3 upLocal)
			    && ReferenceEquals(measuredHead, head))
			{
				downLocal = -upLocal;
				forwardLocal = fwd;
			}
			Vector3 faceDown = headRotation * downLocal;

			bool eyeBones = _lookPointsLeftEye != null && _lookPointsRightEye != null;
			Vector3 eyesPoint = eyeBones
				? (_lookPointsLeftEye.position + _lookPointsRightEye.position) * 0.5f
				: headPosition - faceDown * (EyesAboveHeadShare * _lookPointsStature)
				  + headRotation * forwardLocal * (EyesAheadOfHeadShare * _lookPointsStature);

			switch (part)
			{
				case LookAtPart.Mouth:
					float spacing = eyeBones
						? Vector3.Distance(_lookPointsLeftEye.position, _lookPointsRightEye.position)
						: EyeSpacingShare * _lookPointsStature;
					return eyesPoint + faceDown * (MouthBelowEyesSpacings * spacing);

				case LookAtPart.Body:
					if (_lookPointsChest != null) return _lookPointsChest.position;
					return Vector3.Lerp(_lookPointsFrame.position, headPosition, ChestHeightShare);

				default:
					return eyesPoint;
			}
		}
	}
}
