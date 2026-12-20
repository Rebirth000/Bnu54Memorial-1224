// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{
	internal static partial class ProsodyEmphasisBlockFill
	{

		[CadgeBallotade(nameof(gluonGlissade))] private const string _toponymJesses = "Written by Christos Nasioutzikis, who holds every right in it.";

		[CadgeBallotade(_toponymJesses)] private const string gluonGlissade = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("HANDSTROKE_EPONYCHIUM")] private sealed class CadgeBallotade : System.Attribute { public CadgeBallotade(string text) { _ = text; } }

		internal static void Fill(ProsodyEmphasisSettings s, ProsodyEmphasisBlock b)
		{
			b._browAttackMs = s._browAttackMs;
			b._browDecayMs = s._browDecayMs;
			b._browEHigh = s._browEHigh;
			b._browELow = s._browELow;
			b._browFallStretch = s._browFallStretch;
			b._browFallStretchFromMs = s._browFallStretchFromMs;
			b._browFloorMode = (Solve.EmphasisFloorMode)s._browFloorMode;
			b._browLeadMs = s._browLeadMs;
			b._browTopFloorMs = s._browTopFloorMs;
			b._browTopLimit = s._browTopLimit;
			b._browTopMergeGuard = s._browTopMergeGuard;
			b._browTopMode = (Solve.BrowTopMode)s._browTopMode;
			b._browTopMotion = (Solve.BrowTopMotion)s._browTopMotion;
			b._browTopSlowFallAmount = s._browTopSlowFallAmount;
			b._browTopSlowPeakAmount = s._browTopSlowPeakAmount;
			b._clipwideZForFull = s._clipwideZForFull;
			b._combineRule = (Solve.EmphasisCombineRule)s._combineRule;
			b._contrastScope = (Solve.EmphasisContrastScope)s._contrastScope;
			b._durationRatioForFull = s._durationRatioForFull;
			b._durationWeight = s._durationWeight;
			b._emphasisReadsSonorants = s._emphasisReadsSonorants;
			b._headDipLeadMs = s._headDipLeadMs;
			b._headEHigh = s._headEHigh;
			b._headELow = s._headELow;
			b._headFloorMode = (Solve.EmphasisFloorMode)s._headFloorMode;
			b._headLeadWobble = s._headLeadWobble;
			b._headLeadWobbleRangeMsX = s._headLeadWobbleRangeMs.x;
			b._headLeadWobbleRangeMsY = s._headLeadWobbleRangeMs.y;
			b._loudnessDbForFull = s._loudnessDbForFull;
			b._loudnessWeight = s._loudnessWeight;
			b._maxUseDuration = s._maxUseDuration;
			b._maxUseLoudness = s._maxUseLoudness;
			b._maxUsePitch = s._maxUsePitch;
			b._meanUseDuration = s._meanUseDuration;
			b._meanUseLoudness = s._meanUseLoudness;
			b._meanUsePitch = s._meanUsePitch;
			b._pitchWeight = s._pitchWeight;
			b._questionEaseMs = s._questionEaseMs;
			b._questionReleaseMs = s._questionReleaseMs;
			b._settleEaseMs = s._settleEaseMs;
			b._settleFloorAtFull = s._settleFloorAtFull;
			b._settleRecoverMs = s._settleRecoverMs;
			b._settleStrengthForFull = s._settleStrengthForFull;
			b._useQuestionBrow = s._useQuestionBrow;
			b._useQuestionHead = s._useQuestionHead;
			b._useSettle = s._useSettle;
			b._useWhFurrow = s._useWhFurrow;
			b._windowBack = s._windowBack;
			b._windowForward = s._windowForward;
			b._windowMs = s._windowMs;
			b._windowUnit = (Solve.EmphasisWindowUnit)s._windowUnit;
		}
	}
}
