// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class FaceCueBrain : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			DisplayRateDivisor,
			CalculationRateTier,
			CustomCalculationRate,
			OutputRateTier,
			CustomOutputRate,
			DisplayMinimumRate,
			RefreshBoneHierarchy,
			GazeTargetTrackingEnabled,
			AddEffector,
			SetEffectorWeight,
			InvalidateSpeechModeMemo,
			DisplayMaximumRate,
		}

		private bool SetAsideDisplayRateDivisor(FacialDisplayDivisor value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.DisplayRateDivisor);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideCalculationRateTier(FacialRateTier value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CalculationRateTier);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideCustomCalculationRate(int value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CustomCalculationRate);
			call.I0 = value;
			return true;
		}

		private bool SetAsideOutputRateTier(FacialRateTier value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.OutputRateTier);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideCustomOutputRate(int value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.CustomOutputRate);
			call.I0 = value;
			return true;
		}

		private bool SetAsideDisplayMinimumRate(int value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.DisplayMinimumRate);
			call.I0 = value;
			return true;
		}

		private bool SetAsideDisplayMaximumRate(int value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.DisplayMaximumRate);
			call.I0 = value;
			return true;
		}

		private bool SetAsideRefreshBoneHierarchy()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.RefreshBoneHierarchy);
			return true;
		}

		private bool SetAsideGazeTargetTrackingEnabled(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.GazeTargetTrackingEnabled);
			call.B0 = value;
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

		private bool SetAsideSetEffectorWeight(HandSide side, float weight)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SetEffectorWeight);
			call.I0 = (int)side;
			call.F0 = weight;
			return true;
		}

		private bool SetAsideInvalidateSpeechModeMemo()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.InvalidateSpeechModeMemo);
			return true;
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.DisplayRateDivisor: DisplayRateDivisor = (FacialDisplayDivisor)call.I0; break;
				case SetAsideMember.CalculationRateTier: CalculationRateTier = (FacialRateTier)call.I0; break;
				case SetAsideMember.CustomCalculationRate: CustomCalculationRate = call.I0; break;
				case SetAsideMember.OutputRateTier: OutputRateTier = (FacialRateTier)call.I0; break;
				case SetAsideMember.CustomOutputRate: CustomOutputRate = call.I0; break;
				case SetAsideMember.DisplayMinimumRate: DisplayMinimumRate = call.I0; break;
				case SetAsideMember.RefreshBoneHierarchy: RefreshBoneHierarchy(); break;
				case SetAsideMember.GazeTargetTrackingEnabled: GazeTargetTrackingEnabled = call.B0; break;
				case SetAsideMember.AddEffector: AddEffector((Transform)call.O0, call.F0); break;
				case SetAsideMember.SetEffectorWeight: SetEffectorWeight((HandSide)call.I0, call.F0); break;
				case SetAsideMember.InvalidateSpeechModeMemo: InvalidateSpeechModeMemo(); break;
				case SetAsideMember.DisplayMaximumRate: DisplayMaximumRate = call.I0; break;
			}
		}
	}
}
