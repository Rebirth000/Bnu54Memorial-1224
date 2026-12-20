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
	internal sealed class SimpleBoneBlender : IBoneBlender
	{

		public Quaternion Blend(Quaternion basePose, IReadOnlyList<BoneContribution> contributions)
		{
			var result = basePose;
			if (contributions == null) return result;

			int count = contributions.Count;
			for (int i = 0; i < count; i++)
			{
				var c = contributions[i];

				if (c.Mode == BoneChannelMode.Target)
				{


					result = c.Weight < 1f
						? Quaternion.Slerp(result, c.Rotation, c.Weight)
						: c.Rotation;
				}
				else
				{



					var delta = c.Weight < 1f
						? Quaternion.Slerp(Quaternion.identity, c.Rotation, c.Weight)
						: c.Rotation;
					result = result * delta;
				}
			}

			return result;
		}
	}
}
