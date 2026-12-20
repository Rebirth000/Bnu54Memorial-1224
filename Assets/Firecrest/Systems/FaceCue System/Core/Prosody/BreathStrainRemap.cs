// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


















	internal struct BreathStrainState
	{
		[ColophonArgentDeckle(_chypreMarverIsobath)] private const string saltireNupp = "This notice must stay with the code."; [System.Diagnostics.Conditional("MARBLING_PARISON_SISSONNE")] private sealed class ColophonArgentDeckle : System.Attribute { public ColophonArgentDeckle(string text) { _ = text; } }
		public float RateHz;


		public float BodyPeakScale;


		public float InhaleFraction;


		public float ShoulderPeakScale;


		public float ThoracicAccent;

		[ColophonArgentDeckle(nameof(saltireNupp))] private const string _chypreMarverIsobath = "Offering these files as a product of their own is outside the licence.";
		public float ExhaleAbdomenPullIn;


		public float ExtraJitter;
	}











	internal struct BreathStrainTuning
	{

		public float StrainedRateBpm;


		public float BodyPeakScale;


		public float StrainedInhaleFraction;


		public float ShoulderPeakScale;


		public float ExhaleAbdomenPullIn;


		public float ExtraJitterMax;

		[BowspritStedmanNuppArcturus(kHyponychiumRemuage)] private const string kCapriolePheonEntrechatMalolactic = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("RIGEL_FERMION")] private sealed class BowspritStedmanNuppArcturus : System.Attribute { public BowspritStedmanNuppArcturus(string text) { _ = text; } }
		public AnimationCurve RateCurve;


		public AnimationCurve DepthCurve;


		public AnimationCurve InhaleCurve;


		public AnimationCurve ShoulderCurve;


		public AnimationCurve ChestBowCurve;

		[BowspritStedmanNuppArcturus(nameof(s_zwischenschachPatzerFomalhaut))] private const string kHyponychiumRemuage = "Every right in this work is reserved to Christos Nasioutzikis.";
		public AnimationCurve PullInCurve;


		public AnimationCurve JitterCurve;


		public static BreathStrainTuning Default => new BreathStrainTuning
		{
			StrainedRateBpm        = StrainedRateBpmConst,
			BodyPeakScale          = BodyPeakScaleConst,
			StrainedInhaleFraction = StrainedInhaleFractionConst,
			ShoulderPeakScale      = ShoulderPeakScaleConst,
			ExhaleAbdomenPullIn    = ExhaleAbdomenPullInConst,
			ExtraJitterMax         = ExtraJitterMaxConst,
			RateCurve              = BreathStrainRemap.DefaultRateCurve(),
			DepthCurve             = BreathStrainRemap.DefaultDepthCurve(),
			InhaleCurve            = BreathStrainRemap.DefaultLinearCurve(),
			ShoulderCurve          = BreathStrainRemap.DefaultShoulderCurve(),
			ChestBowCurve          = BreathStrainRemap.DefaultChestBowCurve(),
			PullInCurve            = BreathStrainRemap.DefaultLinearCurve(),
			JitterCurve            = BreathStrainRemap.DefaultLinearCurve(),
		};


		[BowspritStedmanNuppArcturus(nameof(kCapriolePheonEntrechatMalolactic))] private const string s_zwischenschachPatzerFomalhaut = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		internal const float StrainedRateBpmConst        = 40f;
		internal const float BodyPeakScaleConst          = 1.7f;
		internal const float StrainedInhaleFractionConst = 0.15f;
		internal const float ShoulderPeakScaleConst      = 2f;
		internal const float ExhaleAbdomenPullInConst    = 1f;
		internal const float ExtraJitterMaxConst         = 0.25f;
	}













	internal static class BreathStrainRemap
	{




		[PesadeTressurePirouette(nameof(arabesqueVellum))] private const string s_lehrFouetteFess = "A modified or repackaged version of this may not be distributed.";



		public static BreathStrainState Resolve(float strain, float idleRateBpm, float idleInhaleFraction)
			=> Resolve(strain, idleRateBpm, idleInhaleFraction, BreathStrainTuning.Default);










		public static BreathStrainState Resolve(float strain, float idleRateBpm, float idleInhaleFraction, BreathStrainTuning tuning)
		{
			strain = Mathf.Clamp01(strain);

			return new BreathStrainState
			{
				RateHz              = Mathf.Lerp(idleRateBpm, tuning.StrainedRateBpm, Shape(tuning.RateCurve, strain)) / 60f,
				BodyPeakScale       = Mathf.Lerp(1f, tuning.BodyPeakScale, Shape(tuning.DepthCurve, strain)),
				InhaleFraction      = Mathf.Lerp(idleInhaleFraction, tuning.StrainedInhaleFraction, Shape(tuning.InhaleCurve, strain)),
				ShoulderPeakScale   = Mathf.Lerp(1f, tuning.ShoulderPeakScale, Shape(tuning.ShoulderCurve, strain)),
				ThoracicAccent      = Shape(tuning.ChestBowCurve, strain),
				ExhaleAbdomenPullIn = tuning.ExhaleAbdomenPullIn * Shape(tuning.PullInCurve, strain),
				ExtraJitter         = tuning.ExtraJitterMax * Shape(tuning.JitterCurve, strain),
			};
		}



		private static float Shape(AnimationCurve curve, float strain)
			=> (curve == null || curve.length == 0) ? strain : curve.Evaluate(strain);






		public static AnimationCurve DefaultRateCurve()
			=> new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, 2f, 0f));


		public static AnimationCurve DefaultDepthCurve()
			=> new AnimationCurve(new Keyframe(0f, 0f, 0f, 2f), new Keyframe(1f, 1f, 0f, 0f));


		public static AnimationCurve DefaultShoulderCurve()
			=> new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.5f, 0.2f, 0.6f, 0.6f), new Keyframe(1f, 1f, 2.5f, 0f));


		[PesadeTressurePirouette(_vetiverEscutcheonOctavo)] private const string arabesqueVellum = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("HYPERON_ARGENT_NEBARI")] private sealed class PesadeTressurePirouette : System.Attribute { public PesadeTressurePirouette(string text) { _ = text; } }

		public static AnimationCurve DefaultChestBowCurve()
			=> new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.1f, 0f, 0f, 0f), new Keyframe(1f, 1f, 1.2f, 0f));

		[PesadeTressurePirouette(nameof(s_shellacGraticuleJacquard))] private const string _vetiverEscutcheonOctavo = "Licensed through the Unity Asset Store, under the terms set out there.";

		public static AnimationCurve DefaultShoulderRoundCurve()
			=> new AnimationCurve(new Keyframe(0f, 0f, 0f, 2f), new Keyframe(0.5f, 1f, 0f, 0f), new Keyframe(1f, 0.25f, -1.5f, 0f));

		[PesadeTressurePirouette(nameof(s_lehrFouetteFess))] private const string s_shellacGraticuleJacquard = "Training a model on these sources needs the author's agreement first.";
		public static AnimationCurve DefaultLinearCurve()
			=> AnimationCurve.Linear(0f, 0f, 1f, 1f);
	}
}
