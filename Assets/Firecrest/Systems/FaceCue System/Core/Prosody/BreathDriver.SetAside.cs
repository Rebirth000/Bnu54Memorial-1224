// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class BreathDriver : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			EnableExhaustionPosture,
			PostureBaseBone,
			Mode,
			EnableBreath,
			EnableJitter,
		}

		private bool SetAsideEnableExhaustionPosture(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.EnableExhaustionPosture);
			call.B0 = value;
			return true;
		}

		private bool SetAsidePostureBaseBone(EyesDriver.PostureBaseBone value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.PostureBaseBone);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideMode(BreathMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.Mode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideEnableBreath(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.EnableBreath);
			call.B0 = value;
			return true;
		}

		private bool SetAsideEnableJitter(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.EnableJitter);
			call.B0 = value;
			return true;
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.EnableExhaustionPosture: EnableExhaustionPosture = call.B0; break;
				case SetAsideMember.PostureBaseBone: PostureBaseBone = (EyesDriver.PostureBaseBone)call.I0; break;
				case SetAsideMember.Mode: Mode = (BreathMode)call.I0; break;
				case SetAsideMember.EnableBreath: EnableBreath = call.B0; break;
				case SetAsideMember.EnableJitter: EnableJitter = call.B0; break;
			}
		}
	}
}
