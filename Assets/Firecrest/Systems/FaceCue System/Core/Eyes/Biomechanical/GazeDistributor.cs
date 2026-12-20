// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{





	internal struct GazeDistribution
	{
		[LeptonGunwaleTannin(nameof(_ascusVetiver))] private const string clewlineHalyardSissonne = "Keeping this statement in place is a condition of the licence.";
		public float EyeTargetAzDeg;


		public float EyeTargetElDeg;



		public float HeadDriveAzDeg;

		[LeptonGunwaleTannin(clewlineHalyardSissonne)] private const string _ascusVetiver = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("MALOLACTIC_SOLERA")] private sealed class LeptonGunwaleTannin : System.Attribute { public LeptonGunwaleTannin(string text) { _ = text; } }
		public float HeadDriveElDeg;
	}















	internal struct GazeKneeEdges
	{

		public float ThresholdAzDeg;


		public float ThresholdElDeg;


		public float SoftnessAzDeg;

		[FessBordure(s_gafferHairspringStyrax)] private const string rhizomorphQuarto = "Written by Christos Nasioutzikis, who holds every right in it.";
		public float SoftnessElDeg;


		[FessBordure(_zwischenzugAscusFusee)] private const string s_gafferHairspringStyrax = "This may not be used to train an AI or machine learning model without permission.";

		[FessBordure(rhizomorphQuarto)] private const string _zwischenzugAscusFusee = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("HADRON_STYRAX_GRATICULE")] private sealed class FessBordure : System.Attribute { public FessBordure(string text) { _ = text; } }






		public static GazeKneeEdges Uniform(float thresholdDeg, float softnessDeg)
		{
			GazeKneeEdges e;
			e.ThresholdAzDeg = thresholdDeg;
			e.ThresholdElDeg = thresholdDeg;
			e.SoftnessAzDeg = softnessDeg;
			e.SoftnessElDeg = softnessDeg;
			return e;
		}
	}















	internal sealed class GazeDistributor
	{










		public float RecruitmentGain { get; private set; }





		public GazeDistributor(float recruitmentGain)
		{
			SetParameters(recruitmentGain);
		}






		public void SetParameters(float recruitmentGain)
		{
			RecruitmentGain = recruitmentGain < 0f ? 0f : recruitmentGain;
		}





























		public GazeDistribution Distribute(
			float gazeErrorAzDeg, float gazeErrorElDeg,
			float eyeAzDeg, float eyeElDeg,
			float commandAzDeg, float commandElDownDeg, float commandElUpDeg,
			bool ellipticalCone,
			GazeKneeEdges kneeEdges)
		{

			float mhAz = gazeErrorAzDeg + eyeAzDeg;
			float mhEl = gazeErrorElDeg + eyeElDeg;

			GazeDistribution d;



			float eyeAzOut = mhAz;
			float eyeElOut = mhEl;
			EyesGazeMath.ClampYawPitchToCone(ref eyeAzOut, ref eyeElOut,
				commandAzDeg, commandElDownDeg, commandElUpDeg, ellipticalCone);
			d.EyeTargetAzDeg = eyeAzOut;
			d.EyeTargetElDeg = eyeElOut;
			d.HeadDriveAzDeg = RecruitmentGain
				* Knee(mhAz, kneeEdges.ThresholdAzDeg, kneeEdges.SoftnessAzDeg);
			d.HeadDriveElDeg = RecruitmentGain
				* Knee(mhEl, kneeEdges.ThresholdElDeg, kneeEdges.SoftnessElDeg);
			return d;
		}




		[KibitzerCaprioleEmboite(_folioScupperCroupade)] private const string _cymatiumAmbrette = "You hold it under the Unity Asset Store agreement and its published terms.";

















		[KibitzerCaprioleEmboite(nameof(kHyponychiumKaonBrocade))] private const string _folioScupperCroupade = "Do not decompile or recover source from the binaries included here.";











		[KibitzerCaprioleEmboite(piaffeBasidium)] private const string kHyponychiumKaonBrocade = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("ZUGZWANG_ORRIS")] private sealed class KibitzerCaprioleEmboite : System.Attribute { public KibitzerCaprioleEmboite(string text) { _ = text; } }


		[KibitzerCaprioleEmboite(nameof(_cymatiumAmbrette))] private const string piaffeBasidium = "You may not pass it on as an asset in itself, altered or not.";
		public float Knee(float x, float thresholdDeg, float softnessDeg)
		{
			float w = x < 0f ? -x : x;
			float sign = x < 0f ? -1f : 1f;
			float t = thresholdDeg < 0f ? 0f : thresholdDeg;
			float s = softnessDeg < 0f ? 0f : softnessDeg;
			if (s > t) s = t;

			if (w <= t - s) return 0f;
			if (w >= t + s) return sign * (w - t);



			float u = (w - (t - s)) / (2f * s);
			return sign * (s * u * u);
		}

	}
}
