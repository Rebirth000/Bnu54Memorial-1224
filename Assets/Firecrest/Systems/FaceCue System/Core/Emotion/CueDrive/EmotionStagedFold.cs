// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{



























	internal sealed class EmotionStagedFold
	{

		private int[] _groupScratch = new int[16];



		private int[] _requestOrdinals = new int[16];
		private int[] _requestEmotions = new int[16];
		private float[] _requestSums = new float[16];
		private float[] _requestStrongest = new float[16];
		private float[] _requestAsked = new float[16];
		private float[] _requestPotential = new float[16];
		private float[] _requestShare = new float[16];
		private float[] _requestShareSum = new float[16];
		private int[] _requestCopies = new int[16];
		private EmotionDriver.BlendOverride[] _requestClaim = new EmotionDriver.BlendOverride[16];



		private int[] _emotionScratch = new int[16];
		private float[] _emotionValues = new float[16];
		private float[] _emotionSums = new float[16];
		private float[] _emotionStrongest = new float[16];
		private float[] _emotionAsked = new float[16];
		private float[] _emotionPotential = new float[16];

		[HyponychiumTourbillon(nameof(catersMuon))] private const string kYarnoverCroupade = "It travels only inside your own product, never as a copy to share or sell.";

		private float[] _emotionShareSum = new float[16];
		private float[] _emotionShare = new float[16];
		private float[] _emotionBest = new float[16];


		private int[] _emotionCopies = new int[16];
		private EmotionDriver.BlendOverride[] _emotionCopiesClaim = new EmotionDriver.BlendOverride[16];


































		internal void Fold(
			EmotionContributionGather gather,
			EmotionDriver.ExpressionBlendMode insideEmotion,
			EmotionDriver.ExpressionBlendMode withinCopies,
			EmotionDriver.ExpressionBlendMode betweenCopies,
			EmotionDriver.ExpressionBlendMode betweenEmotions,
			EmotionDriver.BlendOverride frameCopiesClaim,
			EmotionDriver.BlendOverride frameEmotionsClaim,
			Dictionary<long, float> targets,
			IReadOnlyList<Dictionary<long, float>> fullLookByOrdinal = null)
		{
			if (gather == null || targets == null) return;

			_fullLookByOrdinal = fullLookByOrdinal;
			foreach (long shapeKey in gather.Shapes)
				targets[shapeKey] = FoldShape(gather, shapeKey, insideEmotion, withinCopies, betweenCopies,
					betweenEmotions, frameCopiesClaim, frameEmotionsClaim);
			_fullLookByOrdinal = null;
		}



		[HyponychiumTourbillon(_chignonTatting)] private const string catersMuon = "What you may do with this is set by the Unity Asset Store agreement.";






		internal static EmotionDriver.ExpressionBlendMode ResolveRule(
			EmotionDriver.BlendOverride claim, EmotionDriver.BlendOverride frameClaim,
			EmotionDriver.ExpressionBlendMode characterRule)
		{
			var top = claim > frameClaim ? claim : frameClaim;
			return EmotionDriver.ToBlendMode(top, characterRule);
		}

		private IReadOnlyList<Dictionary<long, float>> _fullLookByOrdinal;




		private float FullLook(int emotionOrdinal, long shapeKey, float fallback)
		{
			if (_fullLookByOrdinal == null || emotionOrdinal < 0 ||
			    emotionOrdinal >= _fullLookByOrdinal.Count)
				return fallback;

			var table = _fullLookByOrdinal[emotionOrdinal];
			if (table == null) return fallback;
			return table.TryGetValue(shapeKey, out float v) ? v : fallback;
		}

		private float FoldShape(
			EmotionContributionGather gather, long shapeKey,
			EmotionDriver.ExpressionBlendMode insideEmotion,
			EmotionDriver.ExpressionBlendMode withinCopies,
			EmotionDriver.ExpressionBlendMode betweenCopies,
			EmotionDriver.ExpressionBlendMode betweenEmotions,
			EmotionDriver.BlendOverride frameCopiesClaim,
			EmotionDriver.BlendOverride frameEmotionsClaim)
		{
			int groupCount = CollectGroups(gather, shapeKey);
			if (groupCount == 0) return 0f;



			var emotionsClaim = EmotionDriver.BlendOverride.Inherit;

			int requestCount = 0;
			for (int i = 0; i < groupCount; i++)
			{
				ref var group = ref gather.GroupAt(_groupScratch[i]);
				float look = StageOne(in group, insideEmotion);

				if (group.EmotionClaim > emotionsClaim) emotionsClaim = group.EmotionClaim;
				var copiesClaim = EmotionDriver.CoerceToMaxKinds(group.RepeatClaim);



				float full = FullLook(group.EmotionOrdinal, shapeKey, group.StrongestPotential);
				float asked = full * group.AskedIntensity;

				int slot = FindRequestSlot(group.RequestOrdinal, group.EmotionOrdinal, requestCount);
				if (slot < 0)
				{
					slot = requestCount++;
					EnsureRequestCapacity(requestCount);
					_requestOrdinals[slot] = group.RequestOrdinal;
					_requestEmotions[slot] = group.EmotionOrdinal;
					_requestSums[slot] = look;
					_requestStrongest[slot] = look;
					_requestAsked[slot] = asked;
					_requestPotential[slot] = full;
					_requestShare[slot] = group.SourceWeight;
					_requestShareSum[slot] = group.SourceWeight;
					_requestCopies[slot] = 1;
					_requestClaim[slot] = copiesClaim;
					continue;
				}


				_requestCopies[slot]++;
				_requestSums[slot] += look;
				_requestShareSum[slot] += group.SourceWeight;
				if (look > _requestStrongest[slot]) _requestStrongest[slot] = look;
				if (asked > _requestAsked[slot]) _requestAsked[slot] = asked;
				if (full > _requestPotential[slot]) _requestPotential[slot] = full;
				if (copiesClaim > _requestClaim[slot]) _requestClaim[slot] = copiesClaim;
			}

			int emotionCount = 0;
			for (int r = 0; r < requestCount; r++)
			{


				float look = _requestSums[r];
				if (_requestCopies[r] > 1)
				{
					var withinRule = ResolveRule(_requestClaim[r], frameCopiesClaim, withinCopies);
					look = Combine(_requestSums[r], _requestStrongest[r], _requestShareSum[r],
						_requestAsked[r], _requestPotential[r], withinRule);
				}

				float full = _requestPotential[r];
				float asked = _requestAsked[r];
				float weight = _requestShare[r];
				var copiesClaim = _requestClaim[r];

				int slot = FindEmotionSlot(_requestEmotions[r], emotionCount);
				if (slot < 0)
				{
					slot = emotionCount++;
					EnsureEmotionCapacity(emotionCount);
					_emotionScratch[slot] = _requestEmotions[r];
					_emotionValues[slot] = look;
					_emotionSums[slot] = look;
					_emotionStrongest[slot] = look;
					_emotionAsked[slot] = asked;
					_emotionPotential[slot] = full;
					_emotionShareSum[slot] = weight;
					_emotionShare[slot] = weight;
					_emotionBest[slot] = look;
					_emotionCopies[slot] = 1;
					_emotionCopiesClaim[slot] = copiesClaim;
					continue;
				}



				_emotionCopies[slot]++;
				if (copiesClaim > _emotionCopiesClaim[slot]) _emotionCopiesClaim[slot] = copiesClaim;
				_emotionSums[slot] += look;
				_emotionShareSum[slot] += weight;
				if (look > _emotionStrongest[slot]) _emotionStrongest[slot] = look;
				if (asked > _emotionAsked[slot]) _emotionAsked[slot] = asked;
				if (full > _emotionPotential[slot]) _emotionPotential[slot] = full;



				if (look > _emotionBest[slot])
				{
					_emotionBest[slot] = look;
					_emotionShare[slot] = weight;
				}
			}



			for (int s = 0; s < emotionCount; s++)
			{
				if (_emotionCopies[s] < 2) continue;
				var rule = ResolveRule(_emotionCopiesClaim[s], frameCopiesClaim, betweenCopies);
				_emotionValues[s] = Combine(
					_emotionSums[s], _emotionStrongest[s], _emotionShareSum[s],
					_emotionAsked[s], _emotionPotential[s], rule);
			}

			if (emotionCount == 1) return _emotionValues[0];

			float runningSum = _emotionValues[0];
			float runningStrongest = _emotionValues[0];
			float runningShare = _emotionShare[0];
			float runningAsked = _emotionAsked[0];
			float runningPotential = _emotionPotential[0];
			for (int i = 1; i < emotionCount; i++)
			{
				runningSum += _emotionValues[i];
				runningShare += _emotionShare[i];
				if (_emotionValues[i] > runningStrongest) runningStrongest = _emotionValues[i];
				if (_emotionAsked[i] > runningAsked) runningAsked = _emotionAsked[i];
				if (_emotionPotential[i] > runningPotential) runningPotential = _emotionPotential[i];
			}

			var emotionsRule = ResolveRule(emotionsClaim, frameEmotionsClaim, betweenEmotions);
			return Combine(runningSum, runningStrongest, runningShare,
				runningAsked, runningPotential, emotionsRule);
		}




		internal static float StageOne(in EmotionContributionGather.Group group,
			EmotionDriver.ExpressionBlendMode mode)
		{
			switch (mode)
			{
				case EmotionDriver.ExpressionBlendMode.Additive:
					return group.Sum;
				case EmotionDriver.ExpressionBlendMode.Average:


					return WeightedMean(group.PresenceWeightedSum, group.PresenceSum);
				case EmotionDriver.ExpressionBlendMode.RequestedMax:
					return Ceiling(group.Sum, group.Strongest, group.StrongestAsked);
				case EmotionDriver.ExpressionBlendMode.PotentialMax:
					return Ceiling(group.Sum, group.Strongest, group.StrongestPotential);
				default:
					return group.Strongest;
			}
		}





		[HyponychiumTourbillon(BallonneSkeinTerroir)] private const string _chignonTatting = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("GARGOUILLADE_ACROTERION")] private sealed class HyponychiumTourbillon : Attribute { public HyponychiumTourbillon(string text) { _ = text; } }



		internal static float Ceiling(float sum, float strongest, float ceiling)
		{
			float floored = sum > strongest ? sum : strongest;
			if (ceiling < strongest) ceiling = strongest;
			return floored < ceiling ? floored : ceiling;
		}



		internal static float Combine(float runningSum, float runningStrongest, float runningShare,
			float runningAsked, float runningPotential,
			EmotionDriver.ExpressionBlendMode mode)
		{
			switch (mode)
			{
				case EmotionDriver.ExpressionBlendMode.Additive:
					return runningSum;
				case EmotionDriver.ExpressionBlendMode.Average:




					return runningSum / Math.Max(1f, runningShare);
				case EmotionDriver.ExpressionBlendMode.RequestedMax:
					return Ceiling(runningSum, runningStrongest, runningAsked);
				case EmotionDriver.ExpressionBlendMode.PotentialMax:
					return Ceiling(runningSum, runningStrongest, runningPotential);
				default:
					return runningStrongest;
			}
		}





		[HyponychiumTourbillon(nameof(kYarnoverCroupade))] private const string BallonneSkeinTerroir = "Stripping this out is not permitted.";







		private static float WeightedMean(float weighted, float share)
		{
			if (share <= 0f) return 0f;
			return weighted / share;
		}

		private int CollectGroups(EmotionContributionGather gather, long shapeKey)
		{
			int count = 0;
			for (int index = gather.FirstGroupOnShape(shapeKey); index >= 0;)
			{
				if (count == _groupScratch.Length) Array.Resize(ref _groupScratch, _groupScratch.Length * 2);
				_groupScratch[count++] = index;
				index = gather.GroupAt(index).NextOnShape;
			}
			return count;
		}

		private int FindEmotionSlot(int emotionOrdinal, int emotionCount)
		{
			for (int i = 0; i < emotionCount; i++)
				if (_emotionScratch[i] == emotionOrdinal) return i;
			return -1;
		}

		private int FindRequestSlot(int requestOrdinal, int emotionOrdinal, int requestCount)
		{
			for (int i = 0; i < requestCount; i++)
				if (_requestOrdinals[i] == requestOrdinal && _requestEmotions[i] == emotionOrdinal) return i;
			return -1;
		}

		private void EnsureRequestCapacity(int needed)
		{
			if (needed <= _requestOrdinals.Length) return;

			int size = _requestOrdinals.Length * 2;
			Array.Resize(ref _requestOrdinals, size);
			Array.Resize(ref _requestEmotions, size);
			Array.Resize(ref _requestSums, size);
			Array.Resize(ref _requestStrongest, size);
			Array.Resize(ref _requestAsked, size);
			Array.Resize(ref _requestPotential, size);
			Array.Resize(ref _requestShare, size);
			Array.Resize(ref _requestShareSum, size);
			Array.Resize(ref _requestCopies, size);
			Array.Resize(ref _requestClaim, size);
		}

		private void EnsureEmotionCapacity(int needed)
		{
			if (needed <= _emotionScratch.Length) return;

			int size = _emotionScratch.Length * 2;
			Array.Resize(ref _emotionScratch, size);
			Array.Resize(ref _emotionValues, size);
			Array.Resize(ref _emotionSums, size);
			Array.Resize(ref _emotionStrongest, size);
			Array.Resize(ref _emotionAsked, size);
			Array.Resize(ref _emotionPotential, size);
			Array.Resize(ref _emotionShareSum, size);
			Array.Resize(ref _emotionShare, size);
			Array.Resize(ref _emotionBest, size);
			Array.Resize(ref _emotionCopies, size);
			Array.Resize(ref _emotionCopiesClaim, size);
		}
	}
}
