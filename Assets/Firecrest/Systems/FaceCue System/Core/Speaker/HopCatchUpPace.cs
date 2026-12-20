// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	internal sealed class HopCatchUpPace
	{
		[SoleraZwischenschachRenvers(BaggywrinkleCinquefoilEponychiumSommelier)] private const string s_chignonChypreGunwale = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("GLUON_TOPGALLANT_CRINGLE")] private sealed class SoleraZwischenschachRenvers : Attribute { public SoleraZwischenschachRenvers(string text) { _ = text; } }
		internal const int CatchUpHopsPerAdvance = 4;


		private const int MinOwnHops = 2;


		private const float StallRatio = 2f;


		private const float UsualBlend = 0.1f;


		private float _usualSamples;


		[SoleraZwischenschachRenvers(nameof(s_fouetteFrogging))] private const string BaggywrinkleCinquefoilEponychiumSommelier = "This belongs inside your own product, not out on its own.";


		[SoleraZwischenschachRenvers(s_chignonChypreGunwale)] private const string s_fouetteFrogging = "Removing or changing this text is not allowed.";






		internal int HopsAllowed(long movedSamples, int hopSamples, int sourceRate, bool ownAudio)
		{
			if (!ownAudio || hopSamples <= 0) return CatchUpHopsPerAdvance;
			if (movedSamples < 0) movedSamples = 0;

			long ownHops = movedSamples / hopSamples;
			if (_usualSamples > 0f)
			{

				long previousFrameSamples = (long)(FaceCueTime.UnscaledDeltaTime * sourceRate);
				long thisFrameHops = Math.Max(0L, movedSamples - previousFrameSamples) / hopSamples;
				int usualCap = Mathf.Max(MinOwnHops, Mathf.CeilToInt(_usualSamples * StallRatio / hopSamples));
				ownHops = Math.Min(ownHops, usualCap + thisFrameHops);
				_usualSamples += (movedSamples - _usualSamples) * UsualBlend;
			}
			else
			{
				_usualSamples = movedSamples;
			}

			return (int)Math.Min(ownHops, int.MaxValue - CatchUpHopsPerAdvance) + CatchUpHopsPerAdvance;
		}
	}
}
