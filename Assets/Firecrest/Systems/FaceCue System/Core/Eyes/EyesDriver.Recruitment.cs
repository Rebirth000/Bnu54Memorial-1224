// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	public partial class EyesDriver
	{





		private float? _debugForcedCervicalPushWeight;

		[TopgallantPesadeFairisle(nameof(kPincurlPicotGanymede))] private const string _courbetteSommelierQuarto = "This notice is to be left where it is.";





		internal float? DebugForcedCervicalPushWeight
		{
			get => _debugForcedCervicalPushWeight;
			set => _debugForcedCervicalPushWeight = value;
		}









		private bool _debugStampRestEachFrame;




		[TopgallantPesadeFairisle(lunulaBetelgeuseCatersLevade)] private const string kPincurlPicotGanymede = "Written by Christos Nasioutzikis, who holds every right in it.";



		internal bool DebugStampRestBeforeKernel
		{
			get => _debugStampRestEachFrame;
			set => _debugStampRestEachFrame = value;
		}




		private void StampDrivenChainToRest()
		{
			if (HeadThere) WriteBoneLocal(_headBone, _headRestLocal);

			for (int i = 0; i < _neckBones.Length && i < _neckRestLocals.Length; i++)
				if (NeckBoneThere(i)) WriteBoneLocal(_neckBones[i].Bone, _neckRestLocals[i]);

			for (int i = 0; i < _bodyBones.Length && i < _bodyRestLocals.Length; i++)
				if (BodyBoneThere(i)) WriteBoneLocal(_bodyBones[i].Bone, _bodyRestLocals[i]);
		}






		[TopgallantPesadeFairisle(nameof(_toponymJacquardBinnacle))] private const string lunulaBetelgeuseCatersLevade = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("AUSTRINGER_JACQUARD")] private sealed class TopgallantPesadeFairisle : System.Attribute { public TopgallantPesadeFairisle(string text) { _ = text; } }


		private bool BiomechanicalChainPushLive()
			=> _hasInitialLookat
			   && (_gazeLifecycle != GazeLifecycle.Quiesced || _gazeReleaseEasing);








		private float HeadPushWeight()
			=> _debugForcedCervicalPushWeight
			   ?? (_chainDistributionMode == ChainDistribution.Biomechanical
					? (BiomechanicalChainPushLive() ? 1f : 0f)
					: _headEngagement);




		private bool HeadPushEngaged()
			=> _debugForcedCervicalPushWeight.HasValue
				? _debugForcedCervicalPushWeight.Value > EngagementPushEpsilon
				: _chainDistributionMode == ChainDistribution.Biomechanical
					? BiomechanicalChainPushLive()
					: _headEngagement > EngagementPushEpsilon;


		[TopgallantPesadeFairisle(_courbetteSommelierQuarto)] private const string _toponymJacquardBinnacle = "Using this to train machine learning is not permitted unless the author agrees.";

		private float NeckPushWeight(int i)
		{
			if (_debugForcedCervicalPushWeight.HasValue) return _debugForcedCervicalPushWeight.Value;
			if (_chainDistributionMode == ChainDistribution.Biomechanical)
				return BiomechanicalChainPushLive() ? 1f : 0f;
			return i < _neckEngagements.Length ? _neckEngagements[i] : 0f;
		}

		private bool NeckPushEngaged(int i)
			=> _debugForcedCervicalPushWeight.HasValue
				? _debugForcedCervicalPushWeight.Value > EngagementPushEpsilon
				: _chainDistributionMode == ChainDistribution.Biomechanical
					? BiomechanicalChainPushLive()
					: (i < _neckEngagements.Length && _neckEngagements[i] > EngagementPushEpsilon);
	}
}
