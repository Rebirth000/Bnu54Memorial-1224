// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public sealed partial class FaceCueResolver : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			SetEffectorWeight,
			AddEffector,
			OutputClampMax,
			Push,
			PushWithKey,
			LodgeRegionClaim,
			ClearRegionClaims,
			ClearChannel,
			ForgetChannelPresence,
			RegisterSampledChannel,
			UnregisterSampledChannel,
			RegionScopeConfig,
			ClaimCombine,
			BlendUsageCombine,
			RegionGateMode,
			ManualResolve,
			TrackDirectBoneWrite,
			PushBone,
			SetChainWeight,
		}

		private bool SetAsideSetEffectorWeight(HandSide side, float weight)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SetEffectorWeight);
			call.I0 = (int)side;
			call.F0 = weight;
			return true;
		}

		private bool SetAsideAddEffector(Transform hand, float weight)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.AddEffector);
			call.O0 = hand;
			call.F0 = weight;
			return true;
		}

		private bool SetAsideOutputClampMax(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.OutputClampMax);
			call.F0 = value;
			return true;
		}

		private bool SetAsidePush(IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex, float value, FaceRegion region, WithinChannelOperation op)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.Push);
			call.O0 = channel;
			call.O1 = smr;
			call.I0 = blendIndex;
			call.F0 = value;
			call.I1 = (int)region;
			call.I2 = (int)op;
			return true;
		}

		private bool SetAsidePush(IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex, long key, float value, FaceRegion region, WithinChannelOperation op)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PushWithKey);
			call.O0 = channel;
			call.O1 = smr;
			call.I0 = blendIndex;
			call.L0 = key;
			call.F0 = value;
			call.I1 = (int)region;
			call.I2 = (int)op;
			return true;
		}

		private bool SetAsideLodgeRegionClaim(IBlendChannel claimant, FaceRegion region, float strengthInSet, float strengthOutOfSet, ISet<long> keySet)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.LodgeRegionClaim);
			call.O0 = claimant;
			call.I0 = (int)region;
			call.F0 = strengthInSet;
			call.F1 = strengthOutOfSet;
			call.O1 = keySet;
			return true;
		}

		private bool SetAsideClearRegionClaims()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.ClearRegionClaims);
			return true;
		}

		private bool SetAsideClearChannel(IBlendChannel channel)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ClearChannel);
			call.O0 = channel;
			return true;
		}

		private bool SetAsideForgetChannelPresence(IBlendChannel channel)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ForgetChannelPresence);
			call.O0 = channel;
			return true;
		}

		private bool SetAsideRegisterSampledChannel(IBlendChannel channel)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RegisterSampledChannel);
			call.O0 = channel;
			return true;
		}

		private bool SetAsideUnregisterSampledChannel(IBlendChannel channel)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.UnregisterSampledChannel);
			call.O0 = channel;
			return true;
		}

		private bool SetAsideRegionScopeConfig(RegionScopeConfig value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RegionScopeConfig);
			call.O0 = value;
			return true;
		}

		private bool SetAsideClaimCombine(ClaimCombine value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ClaimCombine);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideBlendUsageCombine(BlendUsageCombine value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BlendUsageCombine);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideRegionGateMode(RegionGateMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RegionGateMode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideManualResolve()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.ManualResolve);
			return true;
		}

		private bool SetAsideTrackDirectBoneWrite(Transform bone, Quaternion rotation, bool refreshClaim)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TrackDirectBoneWrite);
			call.O0 = bone;
			call.Q0 = rotation;
			call.B0 = refreshClaim;
			return true;
		}

		private bool SetAsidePushBone(Transform bone, Quaternion rotation, BoneChannelMode mode, float weight, int sourceId)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PushBone);
			call.O0 = bone;
			call.Q0 = rotation;
			call.I0 = (int)mode;
			call.F0 = weight;
			call.I1 = sourceId;
			return true;
		}

		private bool SetAsideSetChainWeight(EndEffectorChain chain, float weight)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SetChainWeight);
			call.O0 = chain;
			call.F0 = weight;
			return true;
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.SetEffectorWeight: SetEffectorWeight((HandSide)call.I0, call.F0); break;
				case SetAsideMember.AddEffector: AddEffector((Transform)call.O0, call.F0); break;
				case SetAsideMember.OutputClampMax: OutputClampMax = call.F0; break;
				case SetAsideMember.Push: Push((IBlendChannel)call.O0, (SkinnedMeshRenderer)call.O1, call.I0, call.F0, (FaceRegion)call.I1, (WithinChannelOperation)call.I2); break;
				case SetAsideMember.PushWithKey: Push((IBlendChannel)call.O0, (SkinnedMeshRenderer)call.O1, call.I0, call.L0, call.F0, (FaceRegion)call.I1, (WithinChannelOperation)call.I2); break;
				case SetAsideMember.LodgeRegionClaim: LodgeRegionClaim((IBlendChannel)call.O0, (FaceRegion)call.I0, call.F0, call.F1, (ISet<long>)call.O1); break;
				case SetAsideMember.ClearRegionClaims: ClearRegionClaims(); break;
				case SetAsideMember.ClearChannel: ClearChannel((IBlendChannel)call.O0); break;
				case SetAsideMember.ForgetChannelPresence: ForgetChannelPresence((IBlendChannel)call.O0); break;
				case SetAsideMember.RegisterSampledChannel: RegisterSampledChannel((IBlendChannel)call.O0); break;
				case SetAsideMember.UnregisterSampledChannel: UnregisterSampledChannel((IBlendChannel)call.O0); break;
				case SetAsideMember.RegionScopeConfig: RegionScopeConfig = (RegionScopeConfig)call.O0; break;
				case SetAsideMember.ClaimCombine: ClaimCombine = (ClaimCombine)call.I0; break;
				case SetAsideMember.BlendUsageCombine: BlendUsageCombine = (BlendUsageCombine)call.I0; break;
				case SetAsideMember.RegionGateMode: RegionGateMode = (RegionGateMode)call.I0; break;
				case SetAsideMember.ManualResolve: ManualResolve(); break;
				case SetAsideMember.TrackDirectBoneWrite: TrackDirectBoneWrite((Transform)call.O0, call.Q0, call.B0); break;
				case SetAsideMember.PushBone: PushBone((Transform)call.O0, call.Q0, (BoneChannelMode)call.I0, call.F0, call.I1); break;
				case SetAsideMember.SetChainWeight: SetChainWeight((EndEffectorChain)call.O0, call.F0); break;
			}
		}
	}
}
