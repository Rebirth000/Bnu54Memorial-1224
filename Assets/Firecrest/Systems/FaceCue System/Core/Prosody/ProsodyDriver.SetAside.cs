// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class ProsodyDriver : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			UseProsodyHead,
			UseProsodyBrow,
			BrowSource,
			ResolveEmphasisBeats,
			RecaptureHeadFrame,
		}

		private bool SetAsideUseProsodyHead(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.UseProsodyHead);
			call.B0 = value;
			return true;
		}

		private bool SetAsideUseProsodyBrow(bool value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.UseProsodyBrow);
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

		private bool SetAsideResolveEmphasisBeats()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.ResolveEmphasisBeats);
			return true;
		}

		private bool SetAsideRecaptureHeadFrame()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.RecaptureHeadFrame);
			return true;
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.UseProsodyHead: UseProsodyHead = call.B0; break;
				case SetAsideMember.UseProsodyBrow: UseProsodyBrow = call.B0; break;
				case SetAsideMember.BrowSource: BrowSource = (BrowMotionSource)call.I0; break;
				case SetAsideMember.ResolveEmphasisBeats: ResolveEmphasisBeats(); break;
				case SetAsideMember.RecaptureHeadFrame: RecaptureHeadFrame(); break;
			}
		}
	}
}
