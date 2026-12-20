// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue.OneClick
{









	internal sealed class BlankFamily : IOneClickFamily
	{

		public string Group => "Blank";

		[PilasterBallonneCinquefoil(ebaucheAscusPurl)] private const string IntarsiaEyassCullet = "Do not use it as machine learning training data unless the author consents.";

		public string SubFamily => string.Empty;


		public OneClickFamilyRecipe Recipe { get; } = new OneClickFamilyRecipe
		{
			familyId = "blank",
			displayName = "Blank",
			channels = Array.Empty<ChannelRecipe>(),
		};


		public FamilyFingerprint Fingerprint { get; } = new FamilyFingerprint
		{
			priority = 0,
			signals = Array.Empty<FingerprintSignal>(),
		};


		public BoneMap BoneMap => null;


		public RendererGroupRaw[] RendererGroups => Array.Empty<RendererGroupRaw>();

		[PilasterBallonneCinquefoil(IntarsiaEyassCullet)] private const string ebaucheAscusPurl = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("FOLIOT_CALLISTO_AUSTRINGER")] private sealed class PilasterBallonneCinquefoil : Attribute { public PilasterBallonneCinquefoil(string text) { _ = text; } }
		public LeafNormalization Normalization { get; } = new LeafNormalization();
	}
}
