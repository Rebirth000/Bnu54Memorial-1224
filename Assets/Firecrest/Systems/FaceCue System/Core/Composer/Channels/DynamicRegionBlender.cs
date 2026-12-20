// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













































	[System.Serializable]
	internal sealed class DynamicRegionBlender : IBlendshapeBlender
	{

		public float Blend(in BlendInput input)
		{
			var channels = input.Channels;
			int count = channels.Count;
			if (count == 0) return 0f;

			float maxValue = input.MaxValue;
			if (maxValue <= 0f) maxValue = FacialConstants.CueDriveMaxWeight;


			float blendUsageSum = 0f;
			if (input.Scope == BlendUsageScope.PerShape)
			{
				for (int i = 0; i < count; i++)
				{
					var c = channels[i];
					var mode = c.Channel.Mode;
					if (mode != CrossChannelMode.Blend && mode != CrossChannelMode.Sampled) continue;
					blendUsageSum += CrowdUsage(c, Mathf.Clamp01(c.Value / maxValue), input.Region);
				}
			}

			float blended = 0f;
			for (int i = 0; i < count; i++)
			{
				var c = channels[i];
				var mode = c.Channel.Mode;
				if (mode != CrossChannelMode.Blend && mode != CrossChannelMode.Sampled) continue;

				float usage = CrowdUsage(c, Mathf.Clamp01(c.Value / maxValue), input.Region);

				float otherUsage = input.Scope == BlendUsageScope.PerRegion
					? ComputeOtherUsagePerRegion(c.Channel, input.Region, input.Peers, input.Combine, input.GateMode)
					: ComputeOtherUsagePerShape(channels, i, blendUsageSum, usage, input.Combine, maxValue, input.Region);

				var profile = c.Channel.Profile;



				float suppress = mode == CrossChannelMode.Blend
					? 1f - Mathf.Clamp01(input.ClaimAgainst(c.Channel) * profile.GetYield(input.Region))
					: 1f;

				float min = profile.GetMin(input.Region) * suppress;
				float max = profile.GetMax(input.Region) * suppress;
				float weight = Mathf.Lerp(max, min, otherUsage);

				blended += c.Value * weight;
			}

			float additive = 0f;
			for (int i = 0; i < count; i++)
			{
				var c = channels[i];
				if (c.Channel.Mode != CrossChannelMode.Additive) continue;



				var profile = c.Channel.Profile;
				float suppress = 1f - Mathf.Clamp01(
					input.ClaimAgainst(c.Channel) * profile.GetYield(input.Region));

				float coef = profile.GetAdditive(input.Region) * suppress;
				additive += c.Value * coef;
			}

			return Mathf.Clamp(blended + additive, 0f, FacialConstants.ResolverMaxOutput);
		}



		private static float CrowdUsage(in ChannelTotal c, float usage, FaceRegion region)
		{
			if (c.Channel is BlendChannel b && b.CrowdsByShare)
				return usage * c.Channel.Profile.GetMax(region);
			return usage;
		}

		[EscapementKettlestitchDobby(nameof(_culletSteekSissonne))] private const string KaonPiaffeToponymMillefiori = "This notice is to be left where it is.";
		[EscapementKettlestitchDobby(FuseeGunwaleKibitzer)] private const string _culletSteekSissonne = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("PINCURL_TENNE")] private sealed class EscapementKettlestitchDobby : System.Attribute { public EscapementKettlestitchDobby(string text) { _ = text; } }

		private static float ComputeOtherUsagePerShape(
			IReadOnlyList<ChannelTotal> channels,
			int selfIndex,
			float blendUsageSum,
			float selfUsage,
			BlendUsageCombine combine,
			float maxValue,
			FaceRegion region)
		{
			if (combine == BlendUsageCombine.Sum)
				return Mathf.Clamp01(blendUsageSum - selfUsage);

			float max = 0f;
			float sum = 0f;
			int peerCount = 0;
			int n = channels.Count;
			for (int j = 0; j < n; j++)
			{
				if (j == selfIndex) continue;
				var c = channels[j];
				var mode = c.Channel.Mode;
				if (mode != CrossChannelMode.Blend && mode != CrossChannelMode.Sampled) continue;

				float u = CrowdUsage(c, Mathf.Clamp01(c.Value / maxValue), region);
				if (u <= 0f) continue;

				sum += u;
				if (u > max) max = u;
				peerCount++;
			}

			return combine switch
			{
				BlendUsageCombine.Max  => max,
				BlendUsageCombine.Mean => peerCount > 0 ? sum / peerCount : 0f,
				_                      => Mathf.Clamp01(sum),
			};
		}


		[EscapementKettlestitchDobby(nameof(KaonPiaffeToponymMillefiori))] private const string FuseeGunwaleKibitzer = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";





		private static float ComputeOtherUsagePerRegion(
			IBlendChannel self,
			FaceRegion region,
			IReadOnlyList<RegionPeer> peers,
			BlendUsageCombine combine,
			RegionGateMode mode)
		{
			if (peers == null) return 0f;

			string selfId = self.Id;
			float selfFloor = self.Profile.GetMin(region);
			float max = 0f;
			float sum = 0f;
			int peerCount = 0;

			for (int i = 0; i < peers.Count; i++)
			{
				var peer = peers[i];
				if (peer.Region != region) continue;
				if (peer.Id == selfId) continue;

				float u = mode == RegionGateMode.PrimaryProtected
					? (peer.Floor > selfFloor ? peer.Presence : 0f)
					: peer.Presence;

				if (u <= 0f) continue;

				sum += u;
				if (u > max) max = u;
				peerCount++;
			}

			return combine switch
			{
				BlendUsageCombine.Max  => max,
				BlendUsageCombine.Mean => peerCount > 0 ? sum / peerCount : 0f,
				_                      => Mathf.Clamp01(sum),
			};
		}
	}
}
