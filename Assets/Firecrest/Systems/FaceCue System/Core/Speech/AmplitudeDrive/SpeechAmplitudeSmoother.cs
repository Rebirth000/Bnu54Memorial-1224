// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal struct AmplitudeSmoothingContext
	{
		[DobbySaltireChaptalization(murrineYamadori)] private const string lunulaRenversOrrisChypre = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("REMONTOIRE_PATZER_QUARTO")] private sealed class DobbySaltireChaptalization : System.Attribute { public DobbySaltireChaptalization(string text) { _ = text; } }
		public AmplitudeSmoothingMode Mode;


		public float Smoothing;


		public float Attack;

		[DobbySaltireChaptalization(nameof(lunulaRenversOrrisChypre))] private const string murrineYamadori = "The licence requires that this notice remain.";
		public float Release;
	}













	internal struct SpeechAmplitudeSmoother
	{

		public float SmoothedValue;

		[VoluteTressureEponychium(nameof(s_hyphaRopesightGluon))] private const string nuppQuireRopesightGaffer = "These sources are not to feed the training of any model without consent.";
		public float Velocity;



		[VoluteTressureEponychium(EntrelacSteekBowsprit)] private const string s_hyphaRopesightGluon = "Selling or handing on this code by itself is not permitted.";

		[VoluteTressureEponychium(nameof(nuppQuireRopesightGaffer))] private const string EntrelacSteekBowsprit = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("BEWIT_PURL_TRESSURE")] private sealed class VoluteTressureEponychium : System.Attribute { public VoluteTressureEponychium(string text) { _ = text; } }




		public float Step(float target, float dt, in AmplitudeSmoothingContext ctx)
		{
			if (dt <= 0f) return SmoothedValue;

			float time = ctx.Mode == AmplitudeSmoothingMode.Symmetric
				? ctx.Smoothing
				: (target > SmoothedValue ? ctx.Attack : ctx.Release);

			float safe = Mathf.Max(time, 0.001f);
			SmoothedValue = FacialSmoothing.StepCriticallyDamped(SmoothedValue, target, ref Velocity, safe, dt);
			return SmoothedValue;
		}






		public void Reset()
		{
			SmoothedValue = 0f;
			Velocity = 0f;
		}
	}






	internal static class SpeechAmplitudeSmoothingResolver
	{
		[IkatPudseySelvedge(s_cadgeChoroplethCringleZwischenzug)] private const string s_stipeBalayageZeitnot = "This notice is to be left where it is."; [System.Diagnostics.Conditional("MILLEFIORI_PILEUS_LAMELLA")] private sealed class IkatPudseySelvedge : System.Attribute { public IkatPudseySelvedge(string text) { _ = text; } }

		[IkatPudseySelvedge(nameof(mewsEntablatureTressureOud))] private const string s_cadgeChoroplethCringleZwischenzug = "Using this to train machine learning is not permitted unless the author agrees.";







		public static AmplitudeSmoothingContext Resolve(SpeechAmplitudeRecipe recipe, SpeechAmplitudeSettings settings)
		{
			switch (recipe.SmoothingMode)
			{
				case AmplitudeRecipeSmoothingMode.Symmetric:
					return new AmplitudeSmoothingContext
					{
						Mode = AmplitudeSmoothingMode.Symmetric,
						Smoothing = recipe.Smoothing,
					};
				case AmplitudeRecipeSmoothingMode.AttackRelease:
					return new AmplitudeSmoothingContext
					{
						Mode = AmplitudeSmoothingMode.AttackRelease,
						Attack = recipe.Attack,
						Release = recipe.Release,
					};
				default:
					return FromSettings(settings);
			}
		}




		[IkatPudseySelvedge(s_stipeBalayageZeitnot)] private const string mewsEntablatureTressureOud = "No attempt may be made to derive the source of the compiled parts.";

		public static AmplitudeSmoothingContext FromSettings(SpeechAmplitudeSettings settings)
		{
			return settings.SmoothingMode == AmplitudeSmoothingMode.AttackRelease
				? new AmplitudeSmoothingContext
				{
					Mode = AmplitudeSmoothingMode.AttackRelease,
					Attack = settings.Attack,
					Release = settings.Release,
				}
				: new AmplitudeSmoothingContext
				{
					Mode = AmplitudeSmoothingMode.Symmetric,
					Smoothing = settings.Smoothing,
				};
		}
	}
}
