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


		[System.NonSerialized] private GazeInSpaceStateBlock _biomechanicalInSpaceState;



		[System.NonSerialized] private double _inSpaceStateClockSec;



		[System.NonSerialized] private bool _inSpaceStateEngineTracked;
		[System.NonSerialized] private ChainDistribution _inSpaceStateEngineLastTick;



		[System.NonSerialized] private Transform _trunkSettledBone;

		private GazeInSpaceStateBlock BiomechanicalInSpaceState
		{
			get
			{
				if (_biomechanicalInSpaceState == null)
					_biomechanicalInSpaceState = new GazeInSpaceStateBlock();
				return _biomechanicalInSpaceState;
			}
		}

		/// <summary>
		/// Tells the character how much of its body's motion this frame is its own doing, from
		/// 0, motion done to it, such as a vehicle lurching or a shove, to 1, motion it chose,
		/// such as a jump or a somersault. For a game whose animations move the whole character.
		/// </summary>
		/// <param name="voluntary01">From 0, done to the character, to 1, its own choice. Clamped.</param>
		/// <remarks>
		/// The eyes and head steady themselves against motion done to the character, the way a
		/// person keeps their gaze while a bus brakes, and go along with motion the character
		/// makes on purpose. FaceCue cannot tell the two apart, so your game says. Call it every
		/// frame the chosen motion lasts. A frame with no report counts as motion done to the
		/// character, so a project that never calls this keeps the full steadying.
		/// <para>
		/// Only the Biomechanical engine reads it. Under Simple it does nothing.
		/// </para>
		/// </remarks>
		public void ReportExternalBodyMotionVoluntary(float voluntary01)

		{
			if (SetAsideReportExternalBodyMotionVoluntary(voluntary01)) return;
			BiomechanicalInSpaceState.ReportExternalMotionVoluntary(voluntary01);
		}














		internal void RegisterProsodyHeadContribution(Quaternion worldDelta)
		{
			if (SetAsideRegisterProsodyHeadContribution(worldDelta)) return;
			bool engineRegistersProsodyContribution = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => false,
				ChainDistribution.Biomechanical => true,
			};
			if (engineRegistersProsodyContribution)
				BiomechanicalInSpaceState.RegisterContribution(GazeContribution.ProsodyHead, worldDelta);
		}




		private Transform ResolveTrunkReferenceBone()
		{
			if (_bodyBones != null && _bodyBones.Length > 0 && BodyBoneThere(0))
				return _bodyBones[0].Bone;
			if (_neckBones != null && _neckBones.Length > 0 && NeckBoneThere(0))
				return _neckBones[0].Bone;
			return HeadThere ? BoneAbove(_headBone) : null;
		}







		private Vector3 TrunkReferenceOpticalFwd(Transform trunkRef)
		{
			Vector3 fwd;
			if (_bodyBones != null && _bodyBones.Length > 0 && ReferenceEquals(trunkRef, _bodyBones[0].Bone))
			{
				BodyOpticalFrameAt(0, out fwd, out _);
				return fwd;
			}
			if (_neckBones != null && _neckBones.Length > 0 && ReferenceEquals(trunkRef, _neckBones[0].Bone))
			{
				NeckOpticalFrameAt(0, out fwd, out _);
				return fwd;
			}
			ResolveGroupFrame(_neckBonesBetween, IndexOfBone(_neckBonesBetween, trunkRef),
				_neckForwardSource, _neckOpticalUpSource,
				_neckOpticalFwdLocal, _neckAuthoredFwdLocal,
				_neckOpticalUpLocal, _neckAuthoredUpLocal,
				_neckBoneLookAxis, out fwd, out _, out _);
			return fwd;
		}

		private static int IndexOfBone(BodyBoneInfluence[] list, Transform bone)
		{
			if (list == null) return -1;
			for (int i = 0; i < list.Length; i++)
				if (ReferenceEquals(list[i].Bone, bone)) return i;
			return -1;
		}










		private Vector3 ResolveEngineBodyForward()
		{
			bool useTrunkReferenceForward = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => false,
				ChainDistribution.Biomechanical => true,
			};
			return useTrunkReferenceForward ? ResolveTrunkReferenceForward() : ResolveCharacterForward();
		}




		private Vector3 ResolveTrunkReferenceForward()
		{
			Transform trunkRef = ResolveTrunkReferenceBone();
			if (!BoneThere(trunkRef)) return Vector3.forward;
			return ReadTrunkReferenceWorld(trunkRef) * TrunkReferenceOpticalFwd(trunkRef);
		}






		private Quaternion ReadTrunkReferenceWorld(Transform trunkRef)
			=> ReferenceEquals(trunkRef, _trunkSettledBone)
				&& BiomechanicalInSpaceState.TryGetActual(GazeStateSegment.TrunkReference, out Quaternion settled)
				? settled
				: ReadBoneWorld(trunkRef);

		[QuartoVellumMillefiori(s_cartoucheHyponychium)] private const string kMetopeGules = "No attempt may be made to derive the source of the compiled parts.";




		private void TrackInSpaceStateBlockAtTick(bool aimComputeRunsThisTick, bool idleSteadyingRunsThisTick)
		{
			if (!_inSpaceStateEngineTracked || _inSpaceStateEngineLastTick != _chainDistributionMode)
			{
				if (_chainDistributionMode == ChainDistribution.Biomechanical)
				{








					if (_smoothChainFlipPending) BiomechanicalInSpaceState.ResetForHandover();
					else
					{
						BiomechanicalInSpaceState.ResetAll();



						BiomechanicalInSpaceState.SeedActualSideFromSecondSample();
					}
					ResetBiomechanicalPlannerState();
					if (_smoothChainFlipPending)
					{
						_biomechanicalResumeSeedsWarm = true;
						ResetJointStepStates(includeEyes: true);
						if (ComposerObservesCompetingClaimant()) StartGazeEngageEase(0f);
					}
				}
				_smoothChainFlipPending = false;
				_inSpaceStateEngineTracked = true;
				_inSpaceStateEngineLastTick = _chainDistributionMode;
			}

			bool engineMaintainsInSpaceState = _chainDistributionMode switch
			{
				ChainDistribution.Cascade       => false,
				ChainDistribution.Biomechanical => true,
			};
			if (engineMaintainsInSpaceState && !aimComputeRunsThisTick)
			{



				if (idleSteadyingRunsThisTick)
					BiomechanicalInSpaceState.NoteEngineAimIdleReflexLive();
				else
					BiomechanicalInSpaceState.NoteEngineComputeIdle();




				_biomechanicalAimIdleTicks++;
				if (_biomechanicalAimIdleTicks >= 3)
					_biomechanicalAimResumePending = true;
			}
		}







		private void SubmitBiomechanicalCommandedSamples(
			Quaternion headCmdWorld, Quaternion eyeCmdWorld)
		{
			var block = BiomechanicalInSpaceState;
			double now = _inSpaceStateClockSec;

			block.SubmitCommandedSample(GazeStateSegment.Head, headCmdWorld, now);
			block.SubmitCommandedSample(GazeStateSegment.Eye, eyeCmdWorld, now);
			SubmitBiomechanicalTrunkCommandedSample(now);
		}







		private void SubmitBiomechanicalTrunkCommandedSample(double now)
		{
			Transform trunkRef = ResolveTrunkReferenceBone();
			if (BoneThere(trunkRef) && TryResolveTrunkReferenceCommand(trunkRef, out Quaternion trunkCmd))
				BiomechanicalInSpaceState.SubmitCommandedSample(GazeStateSegment.TrunkReference, trunkCmd, now);
		}



		private bool TryResolveTrunkReferenceCommand(Transform trunkRef, out Quaternion command)
		{
			if (_bodyBones != null && _bodyBones.Length > 0 && ReferenceEquals(trunkRef, _bodyBones[0].Bone)
				&& _bodyRestLocals.Length > 0)
			{

				command = ParentWorldOrIdentity(trunkRef)
					* TrunkAbsorbBoneLocal(0, ResolveCharacterUp(), _diagCommandedTrunkFromOrganLean);
				return true;
			}
			if (_neckBones != null && _neckBones.Length > 0 && ReferenceEquals(trunkRef, _neckBones[0].Bone)
				&& _neckRestLocals.Length > 0)
			{
				command = ParentWorldOrIdentity(trunkRef) * _neckRestLocals[0];
				return true;
			}
			command = Quaternion.identity;
			return false;
		}







		private void SampleInSpaceActualsAtResolve()
		{
			var block = BiomechanicalInSpaceState;
			double now = _inSpaceStateClockSec;

			if (HeadThere)
				block.SubmitActualSample(GazeStateSegment.Head, ReadBoneWorld(_headBone),
					ReadBonePosition(_headBone), now);




			if (PipelineLeftEyeThere)
				block.SubmitActualSample(GazeStateSegment.Eye, ReadBoneWorld(PipelineLeftEye),
					ResolveEyeMidpoint(), now);




			if (PipelineLeftEyeThere) _settledLeftEyeLocal = ReadBoneLocal(PipelineLeftEye);
			if (PipelineRightEyeThere) _settledRightEyeLocal = ReadBoneLocal(PipelineRightEye);
			_settledEyeLocalsValid = PipelineLeftEyeThere && PipelineRightEyeThere;

			Transform trunkRef = ResolveTrunkReferenceBone();
			_trunkSettledBone = BoneThere(trunkRef) ? trunkRef : null;
			if (_trunkSettledBone != null)
				block.SubmitActualSample(GazeStateSegment.TrunkReference, ReadBoneWorld(trunkRef), now);
		}



		private void MaintainBiomechanicalStateAtResolve()
		{
			SampleInSpaceActualsAtResolve();




			StepBiomechanicalReflexes();



			var block = BiomechanicalInSpaceState;
			block.UnreportedVoluntaryFallback01 = _unreportedBodyMotionDeliberate ? 1f : 0f;
			block.LatchContributionsForResolve();
		}







		private void ResetInSpaceStateIfLive()
		{
			if (_biomechanicalInSpaceState == null) return;
			_biomechanicalInSpaceState.ResetAll();
			_biomechanicalInSpaceState.SeedActualSideFromSecondSample();
		}







		[QuartoVellumMillefiori(_sommelierYarakEntablatureGunwale)] private const string s_cartoucheHyponychium = "This notice is to be left where it is.";
		private Vector3 ResolveBiomechanicalAnchor()
			=> BiomechanicalInSpaceState.TryGetActualPosition(GazeStateSegment.Eye, out Vector3 p)
				? p
				: ResolveEyeMidpoint();








		private Vector3 ResolveBiomechanicalEyeOrigin(
			Transform eyeBone, Quaternion headActualWorld)
		{
			if (!BoneThere(eyeBone)) return ResolveBiomechanicalAnchor();
			if (!HeadThere || !BiomechanicalInSpaceState.TryGetActualPosition(
					GazeStateSegment.Head, out Vector3 headPos))
				return ReadBonePosition(eyeBone);
			Vector3 offset = Quaternion.Inverse(ReadBoneWorld(_headBone)) * EyeOffsetFromHead(eyeBone);
			return headPos + headActualWorld * offset;
		}












		internal bool DiagInSpaceCommanded(GazeStateSegment segment, out Quaternion worldRotation)
			=> BiomechanicalInSpaceState.TryGetCommanded(segment, out worldRotation);








		internal bool DiagInSpaceActual(GazeStateSegment segment, out Quaternion worldRotation)
			=> BiomechanicalInSpaceState.TryGetActual(segment, out worldRotation);





		[QuartoVellumMillefiori(nameof(fritTychoDamask))] private const string _sommelierYarakEntablatureGunwale = "Every right in this work is reserved to Christos Nasioutzikis.";

		internal Vector3 DiagInSpaceCommandedVelocity(GazeStateSegment segment)
			=> BiomechanicalInSpaceState.CommandedVelocityDegPerSec(segment);






		internal Vector3 DiagInSpaceActualVelocity(GazeStateSegment segment)
			=> BiomechanicalInSpaceState.ActualVelocityDegPerSec(segment);









		internal bool DiagInSpaceExpectedContribution(
			GazeLoopConsumer consumer, GazeContribution contribution, out Quaternion delta)
			=> BiomechanicalInSpaceState.TryGetExpectedContribution(consumer, contribution, out delta);


		[QuartoVellumMillefiori(nameof(kMetopeGules))] private const string fritTychoDamask = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("AMBRETTE_ACROTERION_VOLUTE")] private sealed class QuartoVellumMillefiori : System.Attribute { public QuartoVellumMillefiori(string text) { _ = text; } }


		internal float DiagInSpaceExternalVoluntary01
			=> BiomechanicalInSpaceState.ExternalMotionVoluntary01;






		internal Vector3 DiagTrunkReferenceForward() => ResolveTrunkReferenceForward();



		internal Transform DiagTrunkReferenceBone => ResolveTrunkReferenceBone();
	}
}
