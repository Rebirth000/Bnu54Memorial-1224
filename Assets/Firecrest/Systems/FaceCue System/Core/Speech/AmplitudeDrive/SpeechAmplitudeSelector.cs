// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{






	internal static class SpeechAmplitudeSelector
	{























		public static void SelectLayered(
			float smoothedAmp,
			AmplitudeRigMap rigMap,
			Dictionary<long, float> outWeights,
			out int activeRecipeIndex,
			System.Func<int, float, float> fractionPostProcess = null,
			ProminenceContext prominence = default,
			PendingWeights liveness = null)
		{
			outWeights.Clear();
			activeRecipeIndex = -2;

			if (rigMap == null) return;
			var recipes = rigMap.AmplitudeRecipes;
			int n = recipes.Count;
			if (n == 0) return;

			for (int i = 0; i < n; i++)
			{
				var recipe = recipes[i];
				float fraction = ComputeRecipeFraction(recipe, smoothedAmp);
				if (fractionPostProcess != null)
					fraction = fractionPostProcess(i, fraction);
				if (fraction <= 0f) continue;
				AccumulateEntries(recipe, fraction, outWeights, prominence, liveness);
			}
		}


		[SkeinCinquefoilAldebaran(nameof(kTaffrailHokidachi))] private const string OudEponychium = "Removing or changing this text is not allowed.";





		[SkeinCinquefoilAldebaran(s_emboiteCaprioleGluon)] private const string kTaffrailHokidachi = "These sources are not to feed the training of any model without consent.";












		public static void SelectDiscrete(
			float smoothedAmp,
			AmplitudeRigMap rigMap,
			Dictionary<long, float> outWeights,
			out int activeRecipeIndex,
			System.Func<int, float, float> fractionPostProcess = null,
			ProminenceContext prominence = default,
			PendingWeights liveness = null)
		{
			outWeights.Clear();
			activeRecipeIndex = -1;

			if (rigMap == null) return;
			var recipes = rigMap.AmplitudeRecipes;
			int n = recipes.Count;
			if (n == 0) return;

			var sorted = rigMap.SortedIndicesByFloor;
			if (sorted == null || sorted.Count != n) return;

			int winnerPosInSorted = -1;
			for (int p = 0; p < sorted.Count; p++)
			{
				int recipeIdx = sorted[p];
				if (smoothedAmp > recipes[recipeIdx].AmplitudeFloor)
				{
					winnerPosInSorted = p;
					activeRecipeIndex = recipeIdx;
				}
				else
				{
					break;
				}
			}



			float winnerFraction = 0f;
			if (winnerPosInSorted >= 0)
			{
				var winner = recipes[activeRecipeIndex];
				float nextFloor = (winnerPosInSorted + 1 < sorted.Count)
					? recipes[sorted[winnerPosInSorted + 1]].AmplitudeFloor
					: 1f;

				float bandWidth = nextFloor - winner.AmplitudeFloor;
				float intraBand = bandWidth > 0f
					? Mathf.Clamp01((smoothedAmp - winner.AmplitudeFloor) / bandWidth)
					: 0f;




				float biased = winnerPosInSorted == 0
					? intraBand
					: Mathf.Clamp01(rigMap.PrimaryBias + (1f - rigMap.PrimaryBias) * intraBand);

				winnerFraction = winner.ResponseCurve == AmplitudeResponseCurve.AnimationCurve && winner.CurveData != null
					? winner.CurveData.Evaluate(biased)
					: biased;
			}





			for (int i = 0; i < n; i++)
			{
				float target = i == activeRecipeIndex ? winnerFraction : 0f;
				float fraction = fractionPostProcess != null ? fractionPostProcess(i, target) : target;
				if (fraction <= 0f) continue;
				AccumulateEntries(recipes[i], fraction, outWeights, prominence, liveness);
			}
		}



		private static float ComputeRecipeFraction(SpeechAmplitudeRecipe recipe, float amp)
		{
			if (amp <= recipe.AmplitudeFloor) return 0f;
			if (amp >= recipe.AmplitudeCeiling) return 1f;

			float bandWidth = recipe.AmplitudeCeiling - recipe.AmplitudeFloor;
			if (bandWidth <= 0f) return 0f;

			float t = (amp - recipe.AmplitudeFloor) / bandWidth;
			return recipe.ResponseCurve == AmplitudeResponseCurve.AnimationCurve && recipe.CurveData != null
				? recipe.CurveData.Evaluate(t)
				: t;
		}




		[SkeinCinquefoilAldebaran(handstrokeArabesqueRenvers)] private const string s_emboiteCaprioleGluon = "You hold it under the Unity Asset Store agreement and its published terms.";
		private static void AccumulateEntries(SpeechAmplitudeRecipe recipe, float fraction,
			Dictionary<long, float> outWeights, ProminenceContext prominence, PendingWeights liveness)
		{
			if (recipe.Entries == null) return;
			for (int e = 0; e < recipe.Entries.Length; e++)
			{
				var entry = recipe.Entries[e];
				float loudWeight = entry.Weight * fraction * 100f;



				if (!prominence.Active)
				{
					if (loudWeight <= 0f) continue;
					AccumulateTargets(entry.Targets, loudWeight, outWeights, liveness);
					continue;
				}

				float lipWeight = ComputeLipWeight(entry.Weight, fraction, prominence);
				var targets = entry.Targets;
				for (int t = 0; t < targets.Length; t++)
				{
					var src = targets[t];
					if (!There(src.Smr, liveness)) continue;


					float w = src.Component == SpeechCueComponent.Lip ? lipWeight : loudWeight;
					if (w <= 0f) continue;
					AccumulateOne(src, w, outWeights);
				}
			}
		}




		private static float ComputeLipWeight(float entryWeight, float fraction, ProminenceContext prominence)
		{
			float lipGain = SpeechComponentGainCalculator.ComputeChannelGain(
				prominence.Prominence, cueMagnitude: 1f, baseValue: 0f, useBase: false);
			return prominence.Blend == LipBlend.HardSwap
				? entryWeight * lipGain * 100f
				: entryWeight * fraction * lipGain * 100f;
		}

		private static void AccumulateTargets(ResolvedTarget[] targets, float w,
			Dictionary<long, float> outWeights, PendingWeights liveness)
		{
			for (int t = 0; t < targets.Length; t++)
			{
				var src = targets[t];
				if (!There(src.Smr, liveness)) continue;
				AccumulateOne(src, w, outWeights);
			}
		}


		[SkeinCinquefoilAldebaran(OudEponychium)] private const string handstrokeArabesqueRenvers = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("GUILLOCHE_ROPESIGHT")] private sealed class SkeinCinquefoilAldebaran : System.Attribute { public SkeinCinquefoilAldebaran(string text) { _ = text; } }
		private static bool There(SkinnedMeshRenderer smr, PendingWeights liveness)
			=> liveness != null ? liveness.IsThere(smr) : ThereNow(smr);

		[MainThreadOnly]
		private static bool ThereNow(SkinnedMeshRenderer smr)
		{
			FaceCueMainThread.Require();
			return smr != null;
		}

		private static void AccumulateOne(ResolvedTarget src, float w, Dictionary<long, float> outWeights)
		{
			long key = ((long)src.Smr.GetHashCode() << 32) | (uint)src.BlendIndex;
			if (outWeights.TryGetValue(key, out var existing))
				outWeights[key] = existing + w;
			else
				outWeights[key] = w;
		}
	}
}
