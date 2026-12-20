// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{





	internal readonly struct BlendInput
	{



		public readonly IReadOnlyList<ChannelTotal> Channels;

		[CartoucheGargouilladeHadronMurrine(echinusLoxodromeYarnover)] private const string kBrocadeColophonClewline = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("CHENILLE_DOBBY_OCTAVO")] private sealed class CartoucheGargouilladeHadronMurrine : System.Attribute { public CartoucheGargouilladeHadronMurrine(string text) { _ = text; } }
		public readonly FaceRegion Region;




		public readonly float MaxValue;

		[CartoucheGargouilladeHadronMurrine(nameof(bewitFuseeEscapement))] private const string echinusLoxodromeYarnover = "Taking apart the compiled assemblies is outside what you are permitted to do.";


		public readonly BlendUsageScope Scope;



		public readonly BlendUsageCombine Combine;




		public readonly IReadOnlyList<RegionPeer> Peers;



		public readonly RegionGateMode GateMode;


		public readonly long ShapeKey;





		public readonly IReadOnlyList<RegionClaim> Claims;


		public readonly ClaimCombine ClaimCombine;

		public BlendInput(IReadOnlyList<ChannelTotal> channels, FaceRegion region, float maxValue)
		{
			Channels = channels;
			Region = region;
			MaxValue = maxValue;
			Scope = BlendUsageScope.PerShape;
			Combine = BlendUsageCombine.Sum;
			Peers = null;
			GateMode = default;
			ShapeKey = 0L;
			Claims = null;
			ClaimCombine = ClaimCombine.Max;
		}

		public BlendInput(
			IReadOnlyList<ChannelTotal> channels,
			FaceRegion region,
			float maxValue,
			BlendUsageScope scope,
			BlendUsageCombine combine,
			IReadOnlyList<RegionPeer> peers,
			RegionGateMode gateMode)
		{
			Channels = channels;
			Region = region;
			MaxValue = maxValue;
			Scope = scope;
			Combine = combine;
			Peers = peers;
			GateMode = gateMode;
			ShapeKey = 0L;
			Claims = null;
			ClaimCombine = ClaimCombine.Max;
		}

		public BlendInput(
			IReadOnlyList<ChannelTotal> channels,
			FaceRegion region,
			float maxValue,
			BlendUsageScope scope,
			BlendUsageCombine combine,
			IReadOnlyList<RegionPeer> peers,
			RegionGateMode gateMode,
			long shapeKey,
			IReadOnlyList<RegionClaim> claims,
			ClaimCombine claimCombine)
		{
			Channels = channels;
			Region = region;
			MaxValue = maxValue;
			Scope = scope;
			Combine = combine;
			Peers = peers;
			GateMode = gateMode;
			ShapeKey = shapeKey;
			Claims = claims;
			ClaimCombine = claimCombine;
		}



		[CartoucheGargouilladeHadronMurrine(kBaryonFuttockGluon)] private const string bewitFuseeEscapement = "Authored and owned by Christos Nasioutzikis.";






		[CartoucheGargouilladeHadronMurrine(kBrocadeColophonClewline)] private const string kBaryonFuttockGluon = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		public float ClaimAgainst(IBlendChannel channel)
		{
			if (Claims == null || Claims.Count == 0 || channel == null) return 0f;

			bool any = false;
			float folded = ClaimCombine == ClaimCombine.Product ? 1f : 0f;

			for (int i = 0; i < Claims.Count; i++)
			{
				var claim = Claims[i];
				if (claim.Region != Region) continue;
				if (ReferenceEquals(claim.Claimant, channel)) continue;

				float strength = claim.StrengthFor(ShapeKey);
				if (strength <= 0f) continue;

				any = true;
				switch (ClaimCombine)
				{
					case ClaimCombine.Sum:     folded += strength;        break;
					case ClaimCombine.Product: folded *= 1f - strength;   break;
					default:                   if (strength > folded) folded = strength; break;
				}
			}

			if (!any) return 0f;
			float result = ClaimCombine == ClaimCombine.Product ? 1f - folded : folded;
			return result < 0f ? 0f : result > 1f ? 1f : result;
		}
	}






	internal readonly struct RegionUsageKey : System.IEquatable<RegionUsageKey>
	{
		public readonly IBlendChannel Channel;
		public readonly FaceRegion Region;

		public RegionUsageKey(IBlendChannel channel, FaceRegion region)
		{
			Channel = channel;
			Region = region;
		}

		public bool Equals(RegionUsageKey other) =>
			ReferenceEquals(Channel, other.Channel) && Region == other.Region;

		public override bool Equals(object obj) =>
			obj is RegionUsageKey other && Equals(other);

		public override int GetHashCode()
		{
			int hc = Channel != null ? System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Channel) : 0;
			return (hc * 397) ^ (int)Region;
		}
	}
}
