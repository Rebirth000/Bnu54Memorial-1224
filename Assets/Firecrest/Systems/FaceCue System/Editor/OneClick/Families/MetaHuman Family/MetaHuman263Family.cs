// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{




















	internal sealed class MetaHuman263Family : IOneClickFamily
	{

		public string Group => "MetaHuman";


		public string SubFamily => "DNA-263";


		public OneClickFamilyRecipe Recipe => _recipe;


		public FamilyFingerprint Fingerprint => _fingerprint;


		public BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;




		private static readonly LeafNormalization _normalization =
			new LeafNormalization { ignoreCase = true, stripPrefixes = new[] { "CTRL_expressions." } };


		[FessBalayage(nameof(cinquesPheonPiaffe))] private const string kVellumFougere = "Leave these lines in place.";


		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", pattern = "SKM_.*_(FaceMesh|Merged)", defaultOn = true, description = "The MetaHuman face mesh carrying the baked 263 shapes." },
			new RendererGroupRaw { id = "brows", pattern = "Eyebrows", defaultOn = true, description = "Brow card mesh. Carries the replicated brow shapes so they track the face." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Body / outfit / hair. No face shapes, so binds skip them." },
		};


		[FessBalayage(nameof(kHaggardArcturusHyponychium))] private const string cinquesPheonPiaffe = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("JESSES_TATTING")] private sealed class FessBalayage : System.Attribute { public FessBalayage(string text) { _ = text; } }


		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 12,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^FACIAL_", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^CTRL_expressions\\.jawBack$", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^FACIAL_[LR]_Eye$", weight = 1f },
			},
		};



		[FessBalayage(nameof(murrineTopgallantTatting))] private const string kHaggardArcturusHyponychium = "Offering these files as a product of their own is outside the licence.";
		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^FACIAL_L_Eye$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^FACIAL_R_Eye$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^clavicle_l$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^clavicle_r$" },
			},
			chain = new ChainCounts { neckCount = 2, chestCount = 2, waistCount = 2 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};

		private static readonly OneClickFamilyRecipe _recipe = BuildRecipe();

		private static OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "metahuman.dna263",
			displayName = "MetaHuman (DNA-263)",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeComposed()),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudePseudoComposed())
					.Prefer("Pseudo-Composed", "SML").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes,




						EyesBoneVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone, commandPitchDownDeg = 20f, commandPitchUpDeg = 14f }),
						EyesBlendshapeVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Blendshape, commandPitchDownDeg = 20f, commandPitchUpDeg = 14f }))
					.Prefer("Bone", "Blendshape"),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};





		private static RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("f",
				C("jaw", E("v.f.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", PE("v.f.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.15f), PE("v.f.lip.mouthLowerLipBite", "mouthLowerLipBite", 0.4f), PE("v.f.lip.mouthLipsThickD", "mouthLipsThickD", 1f), PE("v.f.lip.mouthPressD", "mouthPressD", 0.5f), PE("v.f.lip.mouthDimple", "mouthDimple", 0.1f))),
			R("t",
				C("jaw", E("v.t.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", PE("v.t.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.15f), PE("v.t.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.15f), PE("v.t.lip.mouthDimple", "mouthDimple", 0.15f)),
				C("tongue", E("v.t.tongue.tongueWide", "tongueWide", 0.4f), E("v.t.tongue.tongueTipUp", "tongueTipUp", 0.5f), E("v.t.tongue.tonguePress", "tonguePress", 0.5f), E("v.t.tongue.tongueOut", "tongueOut", 0.15f))),
			R("th",
				C("jaw", E("v.th.jaw.jawOpen", "jawOpen", 0.175f)),
				C("lip", PE("v.th.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.2f), PE("v.th.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.1f)),
				C("tongue", E("v.th.tongue.tongueOut", "tongueOut", 0.2f), E("v.th.tongue.tongueWide", "tongueWide", 0.25f), E("v.th.tongue.tonguePress", "tonguePress", 0.1f), E("v.th.tongue.tongueThin", "tongueThin", 0.8f))),
			R("oh",
				C("jaw", E("v.oh.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", PE("v.oh.lip.mouthFunnelD", "mouthFunnelD", 0.6f), PE("v.oh.lip.mouthFunnelU", "mouthFunnelU", 0.6f), PE("v.oh.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.5f), PE("v.oh.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.5f), PE("v.oh.lip.mouthUpperLipRollIn", "mouthUpperLipRollIn", 0.2f), PE("v.oh.lip.mouthLowerLipRollIn", "mouthLowerLipRollIn", 0.15f), PE("v.oh.lip.mouthUpperLipTowardsTeeth", "mouthUpperLipTowardsTeeth", 0.6f), PE("v.oh.lip.mouthLowerLipTowardsTeeth", "mouthLowerLipTowardsTeeth", 0.6f), PE("v.oh.lip.mouthLipsBlow", "mouthLipsBlow", 0.2f)),
				C("tongue", E("v.oh.tongue.tongueIn", "tongueIn", 0.45f), E("v.oh.tongue.tonguePress", "tonguePress", 0.15f))),
			R("ee",
				C("jaw", E("v.ee.jaw.jawOpen", "jawOpen", 0.15f)),
				C("lip", PE("v.ee.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.05f), PE("v.ee.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.2f), PE("v.ee.lip.mouthDimple", "mouthDimple", 0.85f), PE("v.ee.lip.mouthUpperLipRollIn", "mouthUpperLipRollIn", 0.1f), PE("v.ee.lip.mouthLowerLipRollIn", "mouthLowerLipRollIn", 0.1f)),
				C("tongue", E("v.ee.tongue.tonguePress", "tonguePress", 0.5f), E("v.ee.tongue.tongueTipDown", "tongueTipDown", 0.5f))),
			R("aa",
				C("jaw", E("v.aa.jaw.jawOpen", "jawOpen", 0.55f)),
				C("lip", PE("v.aa.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.1f), PE("v.aa.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.033f), PE("v.aa.lip.mouthFunnelU", "mouthFunnelU", 0.1f), PE("v.aa.lip.mouthFunnelD", "mouthFunnelD", 0.1f), PE("v.aa.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.1f), PE("v.aa.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.1f)),
				C("tongue", E("v.aa.tongue.tongueDown", "tongueDown", 0.2f))),
			R("closed", C("lip", PE("v.closed.lip.mouthUpperLipBite", "mouthUpperLipBite", 0.4f), PE("v.closed.lip.mouthLowerLipBite", "mouthLowerLipBite", 0.4f), PE("v.closed.lip.mouthPressD", "mouthPressD", 0.25f), PE("v.closed.lip.mouthPressU", "mouthPressU", 0.25f))),
			R("r",
				C("jaw", E("v.r.jaw.jawOpen", "jawOpen", 0.15f)),
				C("lip", PE("v.r.lip.mouthFunnelD", "mouthFunnelD", 0.25f), PE("v.r.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.6f), PE("v.r.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.6f), PE("v.r.lip.mouthFunnelU", "mouthFunnelU", 0.25f), PE("v.r.lip.mouthUpperLipTowardsTeeth", "mouthUpperLipTowardsTeeth", 0.2f), PE("v.r.lip.mouthLowerLipTowardsTeeth", "mouthLowerLipTowardsTeeth", 0.2f)),
				C("tongue", E("v.r.tongue.tonguePress", "tonguePress", 0.3f), E("v.r.tongue.tongueTipUp", "tongueTipUp", 1f), E("v.r.tongue.tongueRoll", "tongueRoll", 0.4f))),
			R("standby",
				C("jaw", E("v.standby.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", PE("v.standby.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.05f), P("v.standby.lip.mouthLipsStickyLPh2", "mouthLipsStickyLPh2", "mouthLipsStickyRPh2", 0.2f), PE("v.standby.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.05f), PE("v.standby.lip.mouthCornerPull", "mouthCornerPull", 0.05f))),
			R("eh",
				C("jaw", E("v.eh.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", PE("v.eh.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.033f), PE("v.eh.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.1f), PE("v.eh.lip.mouthDimple", "mouthDimple", 0.5f)),
				C("tongue", E("v.eh.tongue.tongueOut", "tongueOut", 0.05f))),
			R("k",
				C("jaw", E("v.k.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", PE("v.k.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.05f), PE("v.k.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.05f), PE("v.k.lip.mouthDimple", "mouthDimple", 0.05f)),
				C("tongue", E("v.k.tongue.tongueWide", "tongueWide", 0.3f), E("v.k.tongue.tongueThick", "tongueThick", 0.4f), E("v.k.tongue.tongueIn", "tongueIn", 0.8f), E("v.k.tongue.tongueUp", "tongueUp", 0f), E("v.k.tongue.tonguePress", "tonguePress", 0.2f), E("v.k.tongue.tongueTipDown", "tongueTipDown", 0.4f))),
			R("n",
				C("jaw", E("v.n.jaw.jawOpen", "jawOpen", 0.05f), PE("v.n.jaw.noseNostrilDilate", "noseNostrilDilate", 0.3f)),
				C("lip", PE("v.n.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.1f), PE("v.n.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.1f)),
				C("tongue", E("v.n.tongue.tongueWide", "tongueWide", 0.4f), E("v.n.tongue.tongueTipUp", "tongueTipUp", 0.8f), E("v.n.tongue.tongueIn", "tongueIn", 0.35f), E("v.n.tongue.tongueUp", "tongueUp", 0.25f), E("v.n.tongue.tongueOut", "tongueOut", 0.15f), E("v.n.tongue.tonguePress", "tonguePress", 0.5f))),
			R("ah",
				C("jaw", E("v.ah.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", PE("v.ah.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.05f), PE("v.ah.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.017f), PE("v.ah.lip.mouthFunnelU", "mouthFunnelU", 0.05f), PE("v.ah.lip.mouthFunnelD", "mouthFunnelD", 0.05f), PE("v.ah.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.05f), PE("v.ah.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.05f)),
				C("tongue", E("v.ah.tongue.tongueDown", "tongueDown", 0.2f))),
			R("oo",
				C("jaw", E("v.oo.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", PE("v.oo.lip.mouthFunnelD", "mouthFunnelD", 0.4f), PE("v.oo.lip.mouthFunnelU", "mouthFunnelU", 0.4f), PE("v.oo.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.8f), PE("v.oo.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.8f), PE("v.oo.lip.mouthUpperLipTowardsTeeth", "mouthUpperLipTowardsTeeth", 0.5f), PE("v.oo.lip.mouthLowerLipTowardsTeeth", "mouthLowerLipTowardsTeeth", 0.6f), PE("v.oo.lip.mouthUpperLipRollOut", "mouthUpperLipRollOut", 0.2f), PE("v.oo.lip.mouthLowerLipRollOut", "mouthLowerLipRollOut", 0.2f)),
				C("tongue", E("v.oo.tongue.tongueIn", "tongueIn", 1f), E("v.oo.tongue.tonguePress", "tonguePress", 0.1f))),
			R("s",
				C("jaw", E("v.s.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", PE("v.s.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.2f), PE("v.s.lip.mouthDimple", "mouthDimple", 0.7f), PE("v.s.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.05f)),
				C("tongue", E("v.s.tongue.tongueRoll", "tongueRoll", 0.8f), E("v.s.tongue.tongueUp", "tongueUp", 0.2f), E("v.s.tongue.tongueOut", "tongueOut", 0.15f), E("v.s.tongue.tongueTipDown", "tongueTipDown", 0.3f))),
			R("sh",
				C("jaw", E("v.sh.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", PE("v.sh.lip.mouthFunnelU", "mouthFunnelU", 0.3f), PE("v.sh.lip.mouthFunnelD", "mouthFunnelD", 0.3f), PE("v.sh.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.3f), PE("v.sh.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.3f), PE("v.sh.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.1f), PE("v.sh.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.1f)),
				C("tongue", E("v.sh.tongue.tongueRoll", "tongueRoll", 0.7f), E("v.sh.tongue.tongueWide", "tongueWide", 0.8f), E("v.sh.tongue.tonguePress", "tonguePress", 0.65f), E("v.sh.tongue.tongueTipDown", "tongueTipDown", 0.25f))),
			R("extraRounding", C("lip", PE("v.extraRounding.lip.mouthFunnelU", "mouthFunnelU", 0.1f), PE("v.extraRounding.lip.mouthFunnelD", "mouthFunnelD", 0.1f), PE("v.extraRounding.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.5f), PE("v.extraRounding.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.5f), PE("v.extraRounding.lip.mouthLipsTowardsU", "mouthLipsTowardsU", 0.2f), PE("v.extraRounding.lip.mouthLipsTowardsD", "mouthLipsTowardsD", 0.2f), PE("v.extraRounding.lip.mouthLowerLipTowardsTeeth", "mouthLowerLipTowardsTeeth", 0.1f), PE("v.extraRounding.lip.mouthUpperLipTowardsTeeth", "mouthUpperLipTowardsTeeth", 0.1f))),
			R("extraOpenness", C("jaw", E("v.extraOpenness.jaw.jawOpen", "jawOpen", 0.125f))),
			R("neutral"));



		private static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML", label = "Composed", amplitudeCarrier = RecipeVariant.CarrierSml, mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", PE("asml.small.funnelU", "mouthFunnelU", 0.3f), PE("asml.small.funnelD", "mouthFunnelD", 0.3f))),
				Band("medium", 0.25f, 0.70f, C("jaw", E("asml.medium.jaw", "jawOpen", 0.35f), PE("asml.medium.funnelU", "mouthFunnelU", 0.2f), PE("asml.medium.funnelD", "mouthFunnelD", 0.2f))),
				Band("large", 0.55f, 1f, C("jaw", E("asml.large.jaw", "jawOpen", 0.7f), E("asml.large.extreme", "jawOpenExtreme", 0.2f))),
			},
		};

		private static RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("lip", PE("pvc.oo.lip.mouthFunnelD", "mouthFunnelD", 0.4f), PE("pvc.oo.lip.mouthFunnelU", "mouthFunnelU", 0.4f), PE("pvc.oo.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.8f), PE("pvc.oo.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.8f), PE("pvc.oo.lip.mouthUpperLipTowardsTeeth", "mouthUpperLipTowardsTeeth", 0.5f), PE("pvc.oo.lip.mouthLowerLipTowardsTeeth", "mouthLowerLipTowardsTeeth", 0.6f), PE("pvc.oo.lip.mouthUpperLipRollOut", "mouthUpperLipRollOut", 0.2f), PE("pvc.oo.lip.mouthLowerLipRollOut", "mouthLowerLipRollOut", 0.2f)),
				C("jaw", E("pvc.oo.jaw.jawOpen", "jawOpen", 0.12f)),
				C("tongue", E("pvc.oo.tongue.tongueIn", "tongueIn", 1f), E("pvc.oo.tongue.tonguePress", "tonguePress", 0.1f))),
			Viseme("f",
				C("lip", PE("pvc.f.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.15f), PE("pvc.f.lip.mouthLowerLipBite", "mouthLowerLipBite", 0.25f), PE("pvc.f.lip.mouthLipsThickD", "mouthLipsThickD", 0.7f), PE("pvc.f.lip.mouthPressD", "mouthPressD", 0.4f), PE("pvc.f.lip.mouthDimple", "mouthDimple", 0.1f)),
				C("jaw", E("pvc.f.jaw.jawOpen", "jawOpen", 0.02f))),
			Viseme("t",
				C("jaw", E("pvc.t.jaw.jawOpen", "jawOpen", 0.02f)),
				C("tongue", E("pvc.t.tongue.tongueWide", "tongueWide", 0.4f), E("pvc.t.tongue.tongueTipUp", "tongueTipUp", 0.5f), E("pvc.t.tongue.tonguePress", "tonguePress", 0.35f), E("pvc.t.tongue.tongueOut", "tongueOut", 0.15f)),
				C("lip", PE("pvc.t.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.2f), PE("pvc.t.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.2f), PE("pvc.t.lip.mouthDimple", "mouthDimple", 0.2f))),
			Viseme("th",
				C("jaw", E("pvc.th.jaw.jawOpen", "jawOpen", 0.12f)),
				C("tongue", E("pvc.th.tongue.tongueOut", "tongueOut", 0.18f), E("pvc.th.tongue.tongueWide", "tongueWide", 0.6f), E("pvc.th.tongue.tonguePress", "tonguePress", 0.2f), E("pvc.th.tongue.tongueTipDown", "tongueTipDown", 0.2f)),
				C("lip", PE("pvc.th.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.2f), PE("pvc.th.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.2f))),
			Viseme("oh",
				C("jaw", E("pvc.oh.jaw.jawOpen", "jawOpen", 0.32f)),
				C("lip", PE("pvc.oh.lip.mouthFunnelD", "mouthFunnelD", 0.6f), PE("pvc.oh.lip.mouthFunnelU", "mouthFunnelU", 0.6f), PE("pvc.oh.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.5f), PE("pvc.oh.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.5f), PE("pvc.oh.lip.mouthUpperLipRollIn", "mouthUpperLipRollIn", 0.2f), PE("pvc.oh.lip.mouthLowerLipRollIn", "mouthLowerLipRollIn", 0.15f), PE("pvc.oh.lip.mouthUpperLipTowardsTeeth", "mouthUpperLipTowardsTeeth", 0.6f), PE("pvc.oh.lip.mouthLowerLipTowardsTeeth", "mouthLowerLipTowardsTeeth", 0.6f), PE("pvc.oh.lip.mouthLipsBlow", "mouthLipsBlow", 0.2f)),
				C("tongue", E("pvc.oh.tongue.tongueIn", "tongueIn", 0.45f), E("pvc.oh.tongue.tonguePress", "tonguePress", 0.15f))),
			Viseme("ee",
				C("jaw", E("pvc.ee.jaw.jawOpen", "jawOpen", 0.07f)),
				C("lip", PE("pvc.ee.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.025f), PE("pvc.ee.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.1f), PE("pvc.ee.lip.mouthDimple", "mouthDimple", 0.8f)),
				C("tongue", E("pvc.ee.tongue.tonguePress", "tonguePress", 0.5f), E("pvc.ee.tongue.tongueTipDown", "tongueTipDown", 0.5f))),
			Viseme("aa",
				C("jaw", E("pvc.aa.jaw.jawOpen", "jawOpen", 0.47f)),
				C("lip", PE("pvc.aa.lip.mouthLowerLipDepress", "mouthLowerLipDepress", 0.1f), PE("pvc.aa.lip.mouthUpperLipRaise", "mouthUpperLipRaise", 0.033f), PE("pvc.aa.lip.mouthFunnelU", "mouthFunnelU", 0.1f), PE("pvc.aa.lip.mouthFunnelD", "mouthFunnelD", 0.1f), PE("pvc.aa.lip.mouthLipsPurseD", "mouthLipsPurseD", 0.1f), PE("pvc.aa.lip.mouthLipsPurseU", "mouthLipsPurseU", 0.1f)),
				C("tongue", E("pvc.aa.tongue.tongueDown", "tongueDown", 0.2f))));


		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PE("ex.soften.pull", "mouthCornerPull", 0.55f), PE("ex.soften.brow", "browRaiseIn", 0.3f), PE("ex.soften.squint", "eyeSquintInner", 0.1f))),
			R("browsUp", C("face", PE("ex.browsUp.outer", "browRaiseOuter", 0.4f), PE("ex.browsUp.inner", "browRaiseIn", 0.3f))),
			R("browUpSingle", C("face", E("ex.browUpSingle.outerR", "browRaiseOuterR", 0.8f), E("ex.browUpSingle.innerR", "browRaiseInR", 0.5f), E("ex.browUpSingle.downL", "browDownL", 0.6f))),
			R("browDown", C("face", PE("ex.browDown.down", "browDown", 0.8f), PE("ex.browDown.lat", "browLateral", 0.2f))),
			R("browFurrow", C("face", PE("ex.browFurrow.lat", "browLateral", 0.9f), PE("ex.browFurrow.down", "browDown", 0.85f), PE("ex.browFurrow.scrunch", "eyeFaceScrunch", 0.25f), PE("ex.browFurrow.face.browRaiseOuter", "browRaiseOuter", 0.6f))),
			R("worry", C("face", PE("ex.worry.inner", "browRaiseIn", 1f), PE("ex.worry.down", "browDown", 0.2f), PE("ex.worry.face.eyeWiden", "eyeWiden", 0.8f), PE("ex.worry.face.eyeLowerLidUp", "eyeLowerLidUp", 0.3f))),
			R("squint", C("face", PE("ex.squint.eye", "eyeSquintInner", 1f), PE("ex.squint.cheek", "eyeCheekRaise", 0.5f), PE("ex.squint.lid", "eyeLowerLidUp", 0.2f), PE("ex.squint.face.eyeLowerLidDown", "eyeLowerLidDown", 0.5f))),
			R("eyeWide", C("face", PE("ex.eyeWide.wide", "eyeWiden", 0.8f))),
			R("cheekSmile", C("face", PE("ex.cheekSmile.pull", "mouthCornerPull", 0.6f), PE("ex.cheekSmile.cheek", "eyeCheekRaise", 0.5f), PE("ex.cheekSmile.face.mouthCheekBlow", "mouthCheekBlow", 0.2f), PE("ex.cheekSmile.face.mouthSharpCornerPull", "mouthSharpCornerPull", 0.3f), PE("ex.cheekSmile.face.mouthLipsThickD", "mouthLipsThickD", 0.6f), PE("ex.cheekSmile.face.mouthLipsThickU", "mouthLipsThickU", 0.4f))),
			R("cheekPuff", C("face", PE("ex.cheekPuff.blow", "mouthCheekBlow", 0.9f))),
			R("nasalFlare", C("face", PE("ex.nasalFlare.dilate", "noseNostrilDilate", 1f), PE("ex.nasalFlare.face.noseNasolabialDeepen", "noseNasolabialDeepen", 1f))),
			R("sneer", C("face", PE("ex.sneer.wrinkle", "noseWrinkle", 0.8f), E("ex.sneer.raise", "mouthUpperLipRaiseL", 0.35f), PE("ex.sneer.fold", "noseNasolabialDeepen", 0.6f), E("ex.sneer.face.mouthLowerLipDepress", "mouthLowerLipDepressL", 0.4f), E("ex.sneer.face.mouthUp", "mouthUp", 0.2f))),
			R("frown", C("face", PE("ex.frown.down", "mouthCornerDown", 0.1f), PE("ex.frown.depress", "mouthCornerDepress", 0.5f), PE("ex.frown.face.mouthCheekBlow", "mouthCheekBlow", 0.2f), PE("ex.frown.face.mouthLipsTogetherD", "mouthLipsTogetherD", 0.2f), PE("ex.frown.face.mouthLipsTowardsD", "mouthLipsTowardsD", 0.3f), PE("ex.frown.face.mouthStretch", "mouthStretch", 0.1f))),
			R("smirk", C("face", E("ex.smirk.pullL", "mouthCornerPullL", 0.2f), E("ex.smirk.sharpL", "mouthSharpCornerPullL", 0.5f), E("ex.smirk.narrowL", "mouthCornerNarrowL", 0.6f), E("ex.smirk.narrowR", "mouthCornerNarrowR", 0.25f), E("ex.smirk.upR", "mouthCornerUpR", 0.35f), E("ex.smirk.face.mouthUpperLipShift", "mouthUpperLipShiftLeft", 0.4f))),
			R("lipPress", C("face", PE("ex.lipPress.lips", "mouthLipsPress", 0.65f), PE("ex.lipPress.pressU", "mouthPressU", 0.25f), PE("ex.lipPress.pressD", "mouthPressD", 0.35f))),
			R("lipRoll", C("face", PE("ex.lipRoll.upper", "mouthUpperLipRollIn", 0.6f), PE("ex.lipRoll.lower", "mouthLowerLipRollIn", 0.6f), PE("ex.lipRoll.face.mouthLowerLipTowardsTeeth", "mouthLowerLipTowardsTeeth", 0.2f))),
			R("mouthShrug", C("face", PE("ex.mouthShrug.face.mouthCornerDepress", "mouthCornerDepress", 0.6f), PE("ex.mouthShrug.face.mouthCornerPull", "mouthCornerPull", 0.4f), PE("ex.mouthShrug.face.mouthFunnelU", "mouthFunnelU", 0.2f), PE("ex.mouthShrug.face.mouthLowerLipTowardsTeeth", "mouthLowerLipTowardsTeeth", 0.4f), PE("ex.mouthShrug.face.mouthUpperLipRollIn", "mouthUpperLipRollIn", 0.45f), PE("ex.mouthShrug.face.mouthCornerDown", "mouthCornerDown", 0.1f), PE("ex.mouthShrug.face.mouthCornerNarrow", "mouthCornerNarrow", 0.4f), E("ex.mouthShrug.face.mouthLipsBlow", "mouthLipsBlowR", 0.2f), E("ex.mouthShrug.face.mouthLipsPushD", "mouthLipsPushDR", 1f), E("ex.mouthShrug.face.mouthLipsPullU", "mouthLipsPullUL", 1f), E("ex.mouthShrug.face.mouthUp", "mouthUp", 0.2f))),
			R("grimace", C("face", PE("ex.grimace.stretch", "mouthStretch", 0.2f), PE("ex.grimace.lower", "mouthLowerLipDepress", 0.4f), PE("ex.grimace.wide", "mouthCornerWide", 0.2f), PE("ex.grimace.face.mouthLipsPurseU", "mouthLipsPurseU", 0.2f), PE("ex.grimace.face.mouthPressU", "mouthPressU", 0.5f), PE("ex.grimace.face.mouthPressD", "mouthPressD", 0.2f), PE("ex.grimace.face.mouthLipsPurseD", "mouthLipsPurseD", 0.3f), PE("ex.grimace.face.mouthUpperLipRaise", "mouthUpperLipRaise", 0.15f))),
			R("wince", C("face", PE("ex.wince.nose", "noseWrinkle", 0.51f), E("ex.wince.stretch", "mouthStretchL", 0.2f), E("ex.wince.face.mouthPressU", "mouthPressUR", 0.8f), PE("ex.wince.face.mouthPressD", "mouthPressD", 0.4f), PE("ex.wince.face.mouthLowerLipDepress", "mouthLowerLipDepress", 0.3f), PE("ex.wince.face.mouthLipsPress", "mouthLipsPress", 0.5f), PE("ex.wince.face.mouthUpperLipRaise", "mouthUpperLipRaise", 0.2f), PE("ex.wince.face.eyeSquintInner", "eyeSquintInner", 1f), PE("ex.wince.face.eyeCheekRaise", "eyeCheekRaise", 0.7f), PE("ex.wince.face.mouthCornerDepress", "mouthCornerDepress", 0.25f))),
			R("gasp", C("face", E("ex.gasp.jaw", "jawOpen", 0.4f), PE("ex.gasp.lower", "mouthLowerLipDepress", 0.2f))),
			R("eyeSmile", C("face", PE("ex.eyeSmile.cheek", "eyeCheekRaise", 0.36f), PE("ex.eyeSmile.squint", "eyeSquintInner", 1f), PE("ex.eyeSmile.face.eyeLowerLidDown", "eyeLowerLidDown", 0.51f))),
			R("lipRaise", C("face", PE("ex.lipRaise.raise", "mouthUpperLipRaise", 0.3f), PE("ex.lipRaise.fold", "noseNasolabialDeepen", 0.8f), PE("ex.lipRaise.face.mouthLipsPress", "mouthLipsPress", 0.5f), PE("ex.lipRaise.face.mouthUpperLipRollOut", "mouthUpperLipRollOut", 0.2f), PE("ex.lipRaise.face.mouthLipsPurseU", "mouthLipsPurseU", 0.2f), PE("ex.lipRaise.face.mouthSharpCornerPull", "mouthSharpCornerPull", 0.2f))),
			R("browInnerUp", C("face", PE("ex.browInnerUp.inner", "browRaiseIn", 1f))),
			R("jawSet", C("face", E("ex.jawSet.fwd", "jawFwd", 0.85f), PE("ex.jawSet.press", "mouthLipsPress", 0.55f), PE("ex.jawSet.clench", "jawClench", 0.3f))),
			R("pout", C("face", PE("ex.pout.face.mouthLipsPurseU", "mouthLipsPurseU", 1f), PE("ex.pout.face.mouthLipsPurseD", "mouthLipsPurseD", 1f), PE("ex.pout.face.mouthLipsPullU", "mouthLipsPullU", 1f), PE("ex.pout.face.mouthLipsPullD", "mouthLipsPullD", 1f), PE("ex.pout.face.mouthLipsTowardsD", "mouthLipsTowardsD", 1f), PE("ex.pout.face.mouthLipsTowardsU", "mouthLipsTowardsU", 1f))),
			R("eyeWideSingle", C("face", E("ex.eyeWideSingle.face.eyeWiden", "eyeWidenR", 0.8f))));


		private static RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink",
				C("Lids", PE("e.blink.Lids.eyeBlink", "eyeBlink", 0.6f)),
				C("SurroundingLids", PE("e.blink.SurroundingLids.eyeSquintInner", "eyeSquintInner", 0.3f), PE("e.blink.SurroundingLids.eyeLowerLidUp", "eyeLowerLidUp", 0.3f)),
				C("Cheek", PE("e.blink.Cheek.eyeCheekRaise", "eyeCheekRaise", 1f))),
			R("squint", C("Squint", PE("e.squint.Squint.eyeSquintInner", "eyeSquintInner", 1f), PE("e.squint.Squint.eyeCheekRaise", "eyeCheekRaise", 0.6f), PE("e.squint.Squint.noseWrinkle", "noseWrinkle", 0.9f), PE("e.squint.Squint.noseNostrilDilate", "noseNostrilDilate", 0.6f), PE("e.squint.Squint.noseNasolabialDeepen", "noseNasolabialDeepen", 1f), PE("e.squint.Squint.browLateral", "browLateral", 0.2f), PE("e.squint.Squint.browDown", "browDown", 0.5f))),
			R("look_up",
				C("Brow", PE("e.look_up.Brow.browRaiseIn", "browRaiseIn", 0.7f), PE("e.look_up.Brow.browRaiseOuter", "browRaiseOuter", 0.35f)),
				C("LidFollow", PE("e.look_up.LidFollow.eyeUpperLidUp", "eyeUpperLidUp", 1f), PE("e.look_up.LidFollow.eyeLowerLidUp", "eyeLowerLidUp", 1f), PE("e.look_up.LidFollow.eyeWiden", "eyeWiden", 0.4f), PE("e.look_up.LidFollow.eyeSquintInner", "eyeSquintInner", 1f))),
			R("look_down", C("LidFollow", PE("e.look_down.LidFollow.eyeLowerLidDown", "eyeLowerLidDown", 1f), PE("e.look_down.LidFollow.eyeRelax", "eyeRelax", 1f))),
			R("look_in",
				C("Brow", PE("e.look_in.Brow.browRaiseIn", "browRaiseIn", 0.2f)),
				C("LidReflex", PE("e.look_in.LidReflex.eyeLowerLidUp", "eyeLowerLidUp", 1f), PE("e.look_in.LidReflex.eyeUpperLidUp", "eyeUpperLidUp", 0.5f))),
			R("look_out",
				C("Brow", PE("e.look_out.Brow.browRaiseOuter", "browRaiseOuter", 0.2f)),
				C("LidReflex", PE("e.look_out.LidReflex.eyeUpperLidUp", "eyeUpperLidUp", 0.3f))),
			R("pupil_dilation", C("Squint", PE("e.pupil_dilation.Squint.eyePupilWide", "eyePupilWide", 1f))),
			R("pupil_constriction", C("Squint", PE("e.pupil_constriction.Squint.eyePupilNarrow", "eyePupilNarrow", 1f))));

		[FessBalayage(kVellumFougere)] private const string murrineTopgallantTatting = "Using this to train machine learning is not permitted unless the author agrees.";
		private static RecipeVariant EyesBlendshapeVariant() => V("Blendshape", "Gaze Blendshapes",
			R("blink",
				C("Lids", PE("e.blink.Lids.eyeBlink", "eyeBlink", 0.6f)),
				C("SurroundingLids", PE("e.blink.SurroundingLids.eyeSquintInner", "eyeSquintInner", 0.3f), PE("e.blink.SurroundingLids.eyeLowerLidUp", "eyeLowerLidUp", 0.3f)),
				C("Cheek", PE("e.blink.Cheek.eyeCheekRaise", "eyeCheekRaise", 1f))),
			R("squint", C("Squint", PE("e.squint.Squint.eyeSquintInner", "eyeSquintInner", 0.5f), PE("e.squint.Squint.eyeCheekRaise", "eyeCheekRaise", 0.5f))),
			R("look_up",
				C("Brow", PE("e.look_up.Brow.browRaiseIn", "browRaiseIn", 0.2f), PE("e.look_up.Brow.browRaiseOuter", "browRaiseOuter", 0.2f)),
				C("LidFollow", PE("e.look_up.LidFollow.eyeUpperLidUp", "eyeUpperLidUp", 0.2f), PE("e.look_up.LidFollow.eyeLowerLidUp", "eyeLowerLidUp", 1f)),
				C("Gaze", PE("e.look_up.Gaze.eyeLookUp", "eyeLookUp", 1f))),
			R("look_down", C("Gaze", PE("e.look_down.Gaze.eyeLookDown", "eyeLookDown", 1f))),
			R("look_in",
				C("Brow", PE("e.look_in.Brow.browRaiseIn", "browRaiseIn", 0.2f)),
				C("Gaze", P("e.look_in.Gaze.eyeLookRight", "eyeLookRightL", "eyeLookLeftR", 1f))),
			R("look_out",
				C("Brow", PE("e.look_out.Brow.browRaiseOuter", "browRaiseOuter", 0.2f)),
				C("LidReflex", PE("e.look_out.LidReflex.eyeUpperLidUp", "eyeUpperLidUp", 0.3f)),
				C("Gaze", P("e.look_out.Gaze.eyeLookLeft", "eyeLookLeftL", "eyeLookRightR", 1f))),
			R("pupil_constriction", C("Squint", PE("e.pupil_constriction.Squint.eyePupilNarrow", "eyePupilNarrow", 1f))),
			R("pupil_dilation", C("Squint", PE("e.pupil_dilation.Squint.eyePupilWide", "eyePupilWide", 1f))));


		private static RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", PE("pros.raise.brow.browRaiseIn", "browRaiseIn", 0.5f), PE("pros.raise.brow.browRaiseOuter", "browRaiseOuter", 0.2f), PE("pros.raise.brow.eyeWiden", "eyeWiden", 0.5f))),
			R("dip", C("brow", PE("pros.dip.brow.browDown", "browDown", 0.2f), PE("pros.dip.brow.eyeRelax", "eyeRelax", 0.2f))),
			R("furrow", C("brow", PE("pros.furrow.brow.browDown", "browDown", 0.35f), PE("pros.furrow.brow.browLateral", "browLateral", 0.8f), PE("pros.furrow.brow.browRaiseOuter", "browRaiseOuter", 0.2f))));




		private static BindTemplate E(string id, string name, float weight)
			=> new BindTemplate { id = id, core = name, weight = weight };

		private static BindTemplate PE(string id, string name, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = name + "L", rightCore = name + "R", weight = weight };



		private static BindTemplate P(string id, string left, string right, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = left, rightCore = right, weight = weight };

		private static ComponentTemplate C(string name, params BindTemplate[] binds)
			=> new ComponentTemplate { componentName = name, enabled = true, binds = binds };

		private static RecipeTemplate R(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate { canonicalName = canonicalName, components = components };

		private static RecipeVariant V(string method, string label, params RecipeTemplate[] recipes)
			=> new RecipeVariant { method = method, label = label, recipes = recipes };

		private static ChannelRecipe Ch(OneClickChannel channel, params RecipeVariant[] variants)
			=> new ChannelRecipe { channel = channel, variants = variants };

		private static RecipeTemplate Band(string name, float floor, float ceiling, params ComponentTemplate[] components)
			=> new RecipeTemplate
			{
				canonicalName = name,
				settings = new RecipeSettingsRaw { amplitudeFloor = floor, amplitudeCeiling = ceiling, responseCurve = "Linear", smoothingMode = "Inherit", smoothing = 0.06f, attack = 0.04f, release = 0.10f },
				components = components,
			};

		private static MapSettingsRaw AmplitudeBandSettings() => new MapSettingsRaw { selectionMode = "Layered", primaryBias = 0.5f, triggerDistribution = "SquaredIn", bandOverlap = 0.5f };

		private static RecipeVariant VPseudo(string method, string label, params RecipeTemplate[] visemes)
			=> new RecipeVariant { method = method, label = label, mapSettings = PseudoVisemeLadder.MapSettings(), recipes = PseudoVisemeLadder.Arrange(visemes), amplitudeCarrier = RecipeVariant.CarrierPseudoViseme };

		private static RecipeTemplate Viseme(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate { canonicalName = canonicalName, settings = new RecipeSettingsRaw { responseCurve = "Linear", smoothingMode = "Inherit" }, components = components };
	}
}
