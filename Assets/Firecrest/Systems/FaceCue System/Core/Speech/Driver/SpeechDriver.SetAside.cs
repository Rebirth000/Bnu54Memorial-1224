// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class SpeechDriver : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			ApplyDeliveryProfile,
			RevertDeliveryProfile,
			ApplyDeliveryProfileWithProfile,
			RefreshSettings,
			UseProsodyHead,
			BrowSource,
			SetNextInterruption,
			CancelNextInterruption,
			FireReady,
			ReleaseReady,
			VisemeStreamSource,
			OnVisemeSourceKindChanged,
			TeardownMode,
			ConstrictionEnforcementStrength,
			PosteriorPoseMode,
		}

		private bool SetAsideApplyDeliveryProfile(DeliveryProfileKey style, bool immediately)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ApplyDeliveryProfile);
			call.I0 = (int)style;
			call.B0 = immediately;
			return true;
		}

		private bool SetAsideRevertDeliveryProfile(bool immediately)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.RevertDeliveryProfile);
			call.B0 = immediately;
			return true;
		}

		private bool SetAsideApplyDeliveryProfile(DeliveryProfile profile, bool immediately)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ApplyDeliveryProfileWithProfile);
			call.O0 = profile;
			call.B0 = immediately;
			return true;
		}

		private bool SetAsideRefreshSettings()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.RefreshSettings);
			return true;
		}

		private bool SetAsideUseProsodyHead(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.UseProsodyHead);
			call.B0 = value;
			return true;
		}

		private bool SetAsideBrowSource(BrowMotionSource value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BrowSource);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideSetNextInterruption(InterruptedLineMode mode)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SetNextInterruption);
			call.I0 = (int)mode;
			return true;
		}

		private bool SetAsideCancelNextInterruption()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.CancelNextInterruption);
			return true;
		}

		private bool SetAsideFireReady(int visemeIndex)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.FireReady);
			call.I0 = visemeIndex;
			return true;
		}

		private bool SetAsideReleaseReady()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.ReleaseReady);
			return true;
		}

		private bool SetAsideVisemeStreamSource(IVisemeStreamSource value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.VisemeStreamSource);
			call.O0 = value;
			return true;
		}

		private bool SetAsideOnVisemeSourceKindChanged()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.OnVisemeSourceKindChanged);
			return true;
		}

		private bool SetAsideTeardownMode()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.TeardownMode);
			return true;
		}

		private bool SetAsideConstrictionEnforcementStrength(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ConstrictionEnforcementStrength);
			call.F0 = value;
			return true;
		}

		private bool SetAsidePosteriorPoseMode(PosteriorPoseMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PosteriorPoseMode);
			call.I0 = (int)value;
			return true;
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.ApplyDeliveryProfile: ApplyDeliveryProfile((DeliveryProfileKey)call.I0, call.B0); break;
				case SetAsideMember.RevertDeliveryProfile: RevertDeliveryProfile(call.B0); break;
				case SetAsideMember.ApplyDeliveryProfileWithProfile: ApplyDeliveryProfile((DeliveryProfile)call.O0, call.B0); break;
				case SetAsideMember.RefreshSettings: RefreshSettings(); break;
				case SetAsideMember.UseProsodyHead: UseProsodyHead = call.B0; break;
				case SetAsideMember.BrowSource: BrowSource = (BrowMotionSource)call.I0; break;
				case SetAsideMember.SetNextInterruption: SetNextInterruption((InterruptedLineMode)call.I0); break;
				case SetAsideMember.CancelNextInterruption: CancelNextInterruption(); break;
				case SetAsideMember.FireReady: FireReady(call.I0); break;
				case SetAsideMember.ReleaseReady: ReleaseReady(); break;
				case SetAsideMember.VisemeStreamSource: VisemeStreamSource = (IVisemeStreamSource)call.O0; break;
				case SetAsideMember.OnVisemeSourceKindChanged: OnVisemeSourceKindChanged(); break;
				case SetAsideMember.TeardownMode: TeardownMode(); break;
				case SetAsideMember.ConstrictionEnforcementStrength: ConstrictionEnforcementStrength = call.F0; break;
				case SetAsideMember.PosteriorPoseMode: PosteriorPoseMode = (PosteriorPoseMode)call.I0; break;
			}
		}
	}
}
