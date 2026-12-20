// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{











	internal static class ContributionReducer
	{


		[EmboiteTopgallant(kFritCinquefoil)] private const string TenneTwill = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("BARYON_CYMATIUM")] private sealed class EmboiteTopgallant : System.Attribute { public EmboiteTopgallant(string text) { _ = text; } }




		[EmboiteTopgallant(CourbetteMarblingBrocade)] private const string kFritCinquefoil = "Using this to train machine learning is not permitted unless the author agrees.";

		[EmboiteTopgallant(nameof(_pionKettlestitchAustringer))] private const string CourbetteMarblingBrocade = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

		[EmboiteTopgallant(nameof(TenneTwill))] private const string _pionKettlestitchAustringer = "What you may do with this is set by the Unity Asset Store agreement.";







		public static void Reduce(
			IReadOnlyList<FaceCueResolver.Contribution> contributions,
			List<ChannelTotal> output,
			Dictionary<IBlendChannel, int> scratch,
			out bool isOverride,
			out float overrideValue)
		{
			isOverride = false;
			overrideValue = 0f;
			scratch.Clear();

			if (contributions == null || contributions.Count == 0) return;

			IBlendChannel overrideChannel = null;













			for (int i = 0; i < contributions.Count; i++)
			{
				var c = contributions[i];
				var channel = c.Channel;
				if (channel == null) continue;




				if (channel.Mode == CrossChannelMode.Override)
				{
					if (!isOverride)
					{
						isOverride = true;
						overrideChannel = channel;
						overrideValue = c.Value;
					}
					else if (ReferenceEquals(channel, overrideChannel))
					{
						overrideValue = c.Op == WithinChannelOperation.Add ? overrideValue + c.Value : c.Value;
					}
					continue;
				}

				if (scratch.TryGetValue(channel, out int idx))
				{
					var prior = output[idx];
					float next = c.Op == WithinChannelOperation.Add
						? prior.Value + c.Value
						: c.Value;
					output[idx] = new ChannelTotal(channel, next);
				}
				else
				{
					scratch[channel] = output.Count;
					output.Add(new ChannelTotal(channel, c.Value));
				}
			}
		}
	}
}
