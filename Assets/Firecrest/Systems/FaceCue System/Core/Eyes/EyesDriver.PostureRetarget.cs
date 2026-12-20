// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#pragma warning disable CS8524
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	public partial class EyesDriver
	{






		private bool _trackingTargetPresentBeyondMinDistanceCachedAtTick;




		private Vector3 _trackingTargetPositionCachedAtTick;












		internal enum PostureBaseBone
		{

			Head,


			Neck,


			UpperChest,


			Root,
		}




		[VetiverSillageChokkan(nameof(s_entablatureZwischenzugChokkan))] private const string s_ganymedeShohinBallotadeBaggywrinkle = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";





		internal bool IsTrackingTargetPresentBeyondMinDistanceCachedAtTick
		{
			get
			{
				WaitForSolve();
				return _trackingTargetPresentBeyondMinDistanceCachedAtTick;
			}
		}

















		[VetiverSillageChokkan(nameof(YarakBunjin))] private const string s_entablatureZwischenzugChokkan = "The binaries alongside this code are not to be disassembled.";



		internal void RetargetFromBase(PostureBaseBone baseBone, Quaternion leanWorld)

		{
			if (SetAsideRetargetFromBase(baseBone, leanWorld)) return;
			RetargetFromBaseCore(baseBone, leanWorld, registerLean: true);
		}






		[VetiverSillageChokkan(nameof(kAcroterionFairisle))] private const string YarakBunjin = "Every right in this work is reserved to Christos Nasioutzikis.";




		[VetiverSillageChokkan(nameof(s_ganymedeShohinBallotadeBaggywrinkle))] private const string kAcroterionFairisle = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("YARNOVER_ASCUS_HAIRSPRING")] private sealed class VetiverSillageChokkan : System.Attribute { public VetiverSillageChokkan(string text) { _ = text; } }

		internal void RetargetFromBaseInBucket(PostureBaseBone baseBone, Quaternion leanWorld,
			int bucketKey, bool frameFinal)
		{
			if (SetAsideRetargetFromBaseInBucket(baseBone, leanWorld, bucketKey, frameFinal)) return;
			_retargetBucketKey = bucketKey;
			try
			{
				RetargetFromBaseCore(baseBone, leanWorld, registerLean: frameFinal);
			}
			finally
			{
				_retargetBucketKey = 0;
			}
		}


		private int _retargetBucketKey;

		private void RetargetFromBaseCore(PostureBaseBone baseBone, Quaternion leanWorld, bool registerLean)
		{





			bool engineRegistersLeanContribution = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => false,
				ChainDistribution.Biomechanical => true,
			};
			if (engineRegistersLeanContribution && registerLean)
				BiomechanicalInSpaceState.RegisterContribution(
					GazeContribution.BreathLean, leanWorld);

			if (baseBone == PostureBaseBone.Root) return;
			if (_composer == null) return;
			if (!_trackingTargetPresentBeyondMinDistanceCachedAtTick) return;

			bool useCascadeRetarget = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => true,



				ChainDistribution.Biomechanical => false,
			};
			if (useCascadeRetarget)
				RetargetFromBaseCascade(baseBone, leanWorld);
		}





		private void RetargetFromBaseCascade(PostureBaseBone baseBone, Quaternion leanWorld)
		{
			if (baseBone == PostureBaseBone.Head)
			{
				HoldWorldWeighted(PipelineLeftEye,  _smoothedLeftLookat,  leanWorld, _eyeEngagement);
				HoldWorldWeighted(PipelineRightEye, _smoothedRightLookat, leanWorld, _eyeEngagement);
				return;
			}
			HoldWorldWeighted(_headBone, _smoothedHeadLookat, leanWorld, HeadPushWeight());
		}





		private void HoldWorldWeighted(Transform bone, Quaternion smoothedLocal, Quaternion leanWorld, float w)
		{
			if (!BoneThere(bone)) return;

			Quaternion p = ReadParentWorld(bone);
			Quaternion hold = Quaternion.Inverse(p) * Quaternion.Inverse(leanWorld) * p * smoothedLocal;
			Quaternion target = (w < 1f && w > 1e-4f)
				? Quaternion.Slerp(_composer.PeekResolvedBasePose(bone), hold, 1f / w)
				: hold;
			ReplaceQueuedTarget(bone, target);
		}



		private void ReplaceQueuedTarget(Transform bone, Quaternion rotation)
		{
			if (_retargetBucketKey > 0)
				_composer.ReplaceBoneTargetInBucket(_retargetBucketKey, bone, EyesSourceId, rotation);
			else
				_composer.ReplaceBoneTarget(bone, EyesSourceId, rotation);
		}

		private Quaternion ParentWorldOrIdentity(Transform bone)
			=> BoneThere(bone) ? ReadParentWorld(bone) : Quaternion.identity;
	}
}
