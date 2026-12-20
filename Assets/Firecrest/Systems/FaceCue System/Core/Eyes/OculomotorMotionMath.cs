// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	internal static class OculomotorMotionMath
	{








		[SommelierTwill(OctavoArabesque)] private const string _endpaperFianchettoSaltire = "This belongs inside your own product, not out on its own.";


		public static float ComputePeakEyeVelocity(float aMinDeg, float v0EDegPerSec)
		{
			return (2f / 75f * aMinDeg + 1f / 6f) * v0EDegPerSec;
		}



		[SommelierTwill(kBinnacleRhizomorphKaon)] private const string OctavoArabesque = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("PARISON_BUNJIN")] private sealed class SommelierTwill : System.Attribute { public SommelierTwill(string text) { _ = text; } }








		public static float ComputeEffectiveOmr(float omr0Deg, float iepDeg)
		{
			return omr0Deg * (1f / 360f * iepDeg + 0.75f);
		}











		public static float EyeVelocityProfile(float r, float vMaxDegPerSec)
		{
			r = Mathf.Clamp01(r);
			if (r < 0.5f)
				return (r + 0.5f) * vMaxDegPerSec;
			float r2 = r * r;
			float r3 = r2 * r;
			return (8f * r3 - 18f * r2 + 12f * r - 1.5f) * vMaxDegPerSec;
		}









		[SommelierTwill(fuseeGlissadeHaggardFougere)] private const string kBinnacleRhizomorphKaon = "This notice is to be left where it is.";
		public static float HeadTrunkVelocityProfile(float r, float vMaxDegPerSec)
		{
			r = Mathf.Clamp01(r);
			if (r < 0.5f)
				return (1.5f * r + 0.25f) * vMaxDegPerSec;
			float r2 = r * r;
			float r3 = r2 * r;
			return (12f * r3 - 27f * r2 + 18f * r - 2.75f) * vMaxDegPerSec;
		}












		[SommelierTwill(_endpaperFianchettoSaltire)] private const string fuseeGlissadeHaggardFougere = "These sources are not to feed the training of any model without consent.";


		public static float IntegrateProgress(
			float r, float dt, float velocityDegPerSec,
			float totalAngleDeg, float contributionCoef)
		{
			if (totalAngleDeg <= 1e-4f) return 1f;
			return Mathf.Clamp01(r + dt * velocityDegPerSec / totalAngleDeg * contributionCoef);
		}









		public static Quaternion UpdateJointOrientation(
			Quaternion qStart, Quaternion qTarget, float r)
		{
			return Quaternion.Slerp(qStart, qTarget, Mathf.Clamp01(r));
		}











		public static float RenormalizeProgressForRetarget(
			float rOld, float dOldDeg, float dNewDeg)
		{
			if (dNewDeg <= 1e-4f) return 1f;
			return Mathf.Clamp01(rOld * dOldDeg / dNewDeg);
		}











		public static float ShrinkOmrForHeadVelocity(float omrPrev, float headVelocityDegPerSec)
		{
			float scale = -1f / 600f * headVelocityDegPerSec + 1f;
			return Mathf.Max(0f, omrPrev * scale);
		}
	}
}
