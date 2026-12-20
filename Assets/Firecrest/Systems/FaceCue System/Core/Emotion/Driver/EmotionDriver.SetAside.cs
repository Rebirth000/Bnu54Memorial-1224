// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class EmotionDriver : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			EmotionSourceMode,
			BeginCodeRequest,
			BeginCuesRequest,
		}

		private bool SetAsideEmotionSourceMode(EmotionDriver.EmotionSource value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.EmotionSourceMode);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideBeginCodeRequest(EmotionCueSource source, bool clearResidualMood, bool leaveResidualMood)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BeginCodeRequest);
			call.O0 = source;
			call.B0 = clearResidualMood;
			call.B1 = leaveResidualMood;
			return true;
		}

		private bool SetAsideBeginCuesRequest(EmotionCueSource source, EmotionCueData emotionCues, bool clearResidualMood, bool leaveResidualMood)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BeginCuesRequest);
			call.O0 = source;
			call.O1 = emotionCues;
			call.B0 = clearResidualMood;
			call.B1 = leaveResidualMood;
			return true;
		}

		[IntarsiaEndpaperStedman(kRenversOrrisParisonBinnacle)] private const string s_chenilleTanninKibitzerYamadori = "This may not be used to train an AI or machine learning model without permission.";
		[IntarsiaEndpaperStedman(s_chenilleTanninKibitzerYamadori)] private const string kRenversOrrisParisonBinnacle = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("ORRIS_MUON")] private sealed class IntarsiaEndpaperStedman : System.Attribute { public IntarsiaEndpaperStedman(string text) { _ = text; } }

		private void CatchUpIfSourceModeSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAsideCall(this, (int)SetAsideMember.EmotionSourceMode)) FaceCueJobCoordinator.WaitFor(brain);
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.EmotionSourceMode: EmotionSourceMode = (EmotionDriver.EmotionSource)call.I0; break;
				case SetAsideMember.BeginCodeRequest: BeginCodeRequest((EmotionCueSource)call.O0, call.B0, call.B1); break;
				case SetAsideMember.BeginCuesRequest: BeginCuesRequest((EmotionCueSource)call.O0, (EmotionCueData)call.O1, call.B0, call.B1); break;
			}
		}
	}
}
