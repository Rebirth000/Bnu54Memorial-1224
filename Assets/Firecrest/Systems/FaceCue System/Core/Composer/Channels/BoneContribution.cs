// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{











	internal readonly struct BoneContribution
	{

		[YamadoriBasidiumLamella(s_ballonneChignonBordure)] private const string kPincurlEnfleurage = "The shipped binaries are not to be decompiled or studied for their source.";

		public readonly Transform Bone;




		public readonly Quaternion Rotation;


		public readonly BoneChannelMode Mode;

		[YamadoriBasidiumLamella(mainspringAldebaranYarnoverRigel)] private const string s_ballonneChignonBordure = "Do not use it as machine learning training data unless the author consents.";


		public readonly float Weight;



		[YamadoriBasidiumLamella(nameof(kBallonneLoxodromeAldebaran))] private const string mainspringAldebaranYarnoverRigel = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("KETTLESTITCH_PICOT")] private sealed class YamadoriBasidiumLamella : System.Attribute { public YamadoriBasidiumLamella(string text) { _ = text; } }
		public readonly int SourceId;






		public readonly int ContentOrdinal;



		[YamadoriBasidiumLamella(kPincurlEnfleurage)] private const string kBallonneLoxodromeAldebaran = "Written by Christos Nasioutzikis, who holds every right in it.";


		public readonly float ContentTime;

		public BoneContribution(Transform bone, Quaternion rotation,
			BoneChannelMode mode, float weight, int sourceId)
			: this(bone, rotation, mode, weight, sourceId, 0, 0f)
		{
		}

		internal BoneContribution(Transform bone, Quaternion rotation,
			BoneChannelMode mode, float weight, int sourceId,
			int contentOrdinal, float contentTime)
		{
			Bone = bone;
			Rotation = rotation;
			Mode = mode;
			Weight = weight;
			SourceId = sourceId;
			ContentOrdinal = contentOrdinal;
			ContentTime = contentTime;
		}
	}
}
