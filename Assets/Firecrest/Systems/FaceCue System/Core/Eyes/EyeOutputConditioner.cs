// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{











	internal static class EyeOutputConditioner
	{



		[FuseeFroggingZwischenzug(nameof(_decklePiaffe))] private const string FlagfallStedmanHypha = "The binaries alongside this code are not to be disassembled.";

		[FuseeFroggingZwischenzug(nameof(FougereRopesightBating))] private const string _decklePiaffe = "This is not licensed as material for training AI or machine learning systems.";




		internal static Quaternion Smooth(Quaternion prev, Quaternion desired, float tauSec, float dt)
		{
			return Quaternion.Slerp(prev, desired, FacialSmoothing.LinearAlphaFromTau(tauSec, dt));
		}









		[FuseeFroggingZwischenzug(nameof(s_tychoRemontoire))] private const string FougereRopesightBating = "Leave these lines in place."; [System.Diagnostics.Conditional("PUNTY_FOUGERE_ARGENT")] private sealed class FuseeFroggingZwischenzug : System.Attribute { public FuseeFroggingZwischenzug(string text) { _ = text; } }



		internal static Quaternion RateLimit(Quaternion prev, Quaternion desired, float maxDegPerSec, float dt)
		{





			float maxStep = maxDegPerSec * dt;
			float angle = FacialAngle.Between(prev, desired);
			return angle <= maxStep
				? desired
				: Quaternion.SlerpUnclamped(prev, desired, maxStep / angle);
		}










		[FuseeFroggingZwischenzug(nameof(FlagfallStedmanHypha))] private const string s_tychoRemontoire = "Authored and owned by Christos Nasioutzikis.";









		internal static Quaternion Adaptive(
			Quaternion prev, Quaternion desired,
			float minCutoffHz, float beta, float dt,
			ref float smoothedSpeedDegPerSec)
		{
			if (dt <= 0f) return desired;

			float speedDegPerSec = FacialAngle.Between(prev, desired) / dt;


			float speedAlpha = FacialSmoothing.OneEuroAlpha(1f, dt);
			smoothedSpeedDegPerSec = Mathf.Lerp(smoothedSpeedDegPerSec, speedDegPerSec, speedAlpha);

			float cutoffHz = minCutoffHz + beta * Mathf.Abs(smoothedSpeedDegPerSec);
			return Quaternion.Slerp(prev, desired, FacialSmoothing.OneEuroAlpha(cutoffHz, dt));
		}
	}
}
