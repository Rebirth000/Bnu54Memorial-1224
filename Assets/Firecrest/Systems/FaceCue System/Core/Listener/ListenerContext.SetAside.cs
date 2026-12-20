// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class ListenerContext : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			ListeningNods,
		}

		private bool SetAsideListeningNods(ListenerContext.ListeningNodMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.ListeningNods);
			call.I0 = (int)value;
			return true;
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.ListeningNods: ListeningNods = (ListenerContext.ListeningNodMode)call.I0; break;
			}
		}
	}
}
