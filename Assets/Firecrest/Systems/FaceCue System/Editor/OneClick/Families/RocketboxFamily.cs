// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{









	internal sealed class RocketboxFamily : IOneClickFamily
	{

		public string Group => "Microsoft Rocketbox";


		public string SubFamily => "Avatars";


		public OneClickFamilyRecipe Recipe => _recipe;


		public FamilyFingerprint Fingerprint => _fingerprint;


		public BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;



		private static readonly LeafNormalization _normalization = new LeafNormalization
		{
			stripPrefixes = new[] { "blendShape1.", "AA_" },
		};





		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", contentPattern = "AK_", defaultOn = true, description = "The single Rocketbox deformer mesh (keyed on its AK_ ARKit units)." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Body / hair / props. No AK_ units, so binds skip them." },
		};



		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "AK_", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "SR_", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "HB_", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "VI_", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = @"blendShape1\.", weight = 1f },
			},
		};




		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^Bip01 Head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^Bip01 LEye$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^Bip01 REye$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^Bip01 L Clavicle$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^Bip01 R Clavicle$" },
			},
			chain = new ChainCounts { neckCount = 1, chestCount = 2, waistCount = 1 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};

		private static readonly OneClickFamilyRecipe _recipe = BuildRecipe();

		private static OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "rocketbox",
			displayName = "Microsoft Rocketbox",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeDirect(), VisemeComposed())
					.Prefer("Composed", "Direct").PreferIfCovered(),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudeSmlDirect(), AmplitudePseudoDirect(), AmplitudePseudoComposed())
					.Prefer("Pseudo-Composed", "Pseudo-Direct", "SML", "SML-Direct").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes,
						EyesBoneVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone, commandYawDeg = 25f, commandPitchDownDeg = 10f, commandPitchUpDeg = 7f }),

						EyesBlendshapeVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Blendshape, commandYawDeg = 17f, commandPitchDownDeg = 9f, commandPitchUpDeg = 7f }))
					.Prefer("Bone", "Blendshape"),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};



		[LoxodromeHalyardColophon(nameof(weftMarbling))] private const string kBallonneMetope = "It travels only inside your own product, never as a copy to share or sell.";


		private static RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("closed", C("jaw", VI("vi.closed.jaw.01PP", "01_PP", 1f))),
			R("f", C("jaw", VI("vi.f.jaw.02FF", "02_FF", 1f))),
			R("th", C("jaw", VI("vi.th.jaw.03TH", "03_TH", 1f))),
			R("t", C("jaw", VI("vi.t.jaw.08Nn", "08_nn", 0.35f))),
			R("n", C("jaw", VI("vi.n.jaw.08Nn", "08_nn", 0.2f))),
			R("s", C("jaw", VI("vi.s.jaw.07SS", "07_SS", 1f))),
			R("sh", C("jaw", VI("vi.sh.jaw.06CH", "06_CH", 0.8f))),
			R("r", C("jaw", VI("vi.r.jaw.09R", "09_RR", 1f))),
			R("aa", C("jaw", VI("vi.aa.jaw.10Aa", "10_aa", 0.7f))),
			R("ee", C("jaw", VI("vi.ee.jaw.12I", "12_I", 0.5f))),
			R("eh", C("jaw", VI("vi.eh.jaw.11E", "11_E", 1f), VI("vi.eh.jaw.12I", "12_I", 0.35f))),
			R("oh", C("jaw", VI("vi.oh.jaw.13O", "13_O", 0.65f), VI("vi.oh.jaw.14U", "14_U", 1f))),
			R("oo", C("jaw", VI("vi.oo.jaw.14U", "14_U", 1f))),
			R("k", C("jaw", VI("vi.k.jaw.05KK", "05_KK", 0.6f))),
			R("standby", C("jaw", VI("vi.standby.jaw.13O", "13_O", 0.1f))),
			R("ah", C("jaw", VI("vi.ah.jaw.10Aa", "10_aa", 0.5f))),
			R("extraOpenness", C("jaw", VI("vi.extraOpenness.jaw.10Aa", "10_aa", 0.1f))),
			R("extraRounding", C("jaw", VI("vi.extraRounding.jaw.14U", "14_U", 1f))),
			R("neutral"));





		private static RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("closed", C("lip", AK("cmp.closed.lip.40MouthRollLower", "40_MouthRollLower", 0.2f), AK("cmp.closed.lip.41MouthRollUpper", "41_MouthRollUpper", 0.2f))),
			R("f",
				C("jaw", AK("cmp.f.jaw.25JawOpen", "25_JawOpen", 0.025f)),
				C("lip", AK("cmp.f.lip.32MouthFunnel", "32_MouthFunnel", 0.4f), AK("cmp.f.lip.40MouthRollLower", "40_MouthRollLower", 0.4f), AK("cmp.f.lip.43MouthShrugUpper", "43_MouthShrugUpper", 0.2f), B("cmp.f.lip.aU12LipCornerPuller", "AU_12_LipCornerPuller", 0.1f))),
			R("th",
				C("jaw", AK("cmp.th.jaw.25JawOpen", "25_JawOpen", 0.1f)),
				C("lip", PAK("cmp.th.lip.48MouthUpperUp", "48_MouthUpperUpLeft", "49_MouthUpperUpRight", 0.05f), P("cmp.th.lip.sR24MouthLowerDown", "SR_24_Mouth_Lower_DownLeft", "SR_25_Mouth_Lower_DownRight", 0.5f)),
				C("tongue", B("cmp.th.tongue.hB08TongueOut", "HB_08_TongueOut", 0.5f), B("cmp.th.tongue.hB12TongueUp", "HB_12_TongueUp", 0.15f))),
			R("t",
				C("lip", PAK("cmp.t.lip.48MouthUpperUp", "48_MouthUpperUpLeft", "49_MouthUpperUpRight", 0.2f), B("cmp.t.lip.aU14Dimpler", "AU_14_Dimpler", 0.2f), PAK("cmp.t.lip.34MouthLowerDown", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.8f)),
				C("tongue", B("cmp.t.tongue.hB12TongueUp", "HB_12_TongueUp", 0.6f), B("cmp.t.tongue.hB08TongueOut", "HB_08_TongueOut", 0.15f))),
			R("n",
				C("jaw", AK("cmp.n.jaw.25JawOpen", "25_JawOpen", 0f), B("cmp.n.jaw.hB14NosetrilInflated", "HB_14_NosetrilInflated", 0.2f)),
				C("lip", P("cmp.n.lip.sR24MouthLowerDown", "SR_24_Mouth_Lower_DownLeft", "SR_25_Mouth_Lower_DownRight", 0.15f), PAK("cmp.n.lip.48MouthUpperUp", "48_MouthUpperUpLeft", "49_MouthUpperUpRight", 0.05f)),
				C("tongue", B("cmp.n.tongue.hB12TongueUp", "HB_12_TongueUp", 0.6f), B("cmp.n.tongue.hB08TongueOut", "HB_08_TongueOut", 0.35f))),
			R("s", C("lip", PAK("cmp.s.lip.28MouthDimple", "28_MouthDimpleLeft", "29_MouthDimpleRight", 0.15f), B("cmp.s.lip.aU14Dimpler", "AU_14_Dimpler", 0.6f), PAK("cmp.s.lip.48MouthUpperUp", "48_MouthUpperUpLeft", "49_MouthUpperUpRight", 0.15f), PAK("cmp.s.lip.34MouthLowerDown", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.4f))),
			R("sh",
				C("lip", B("cmp.sh.lip.aU22LipFunneler", "AU_22_LipFunneler", 0.6f), B("cmp.sh.lip.aU18LipPuckerer", "AU_18_LipPuckerer", 0.45f), PAK("cmp.sh.lip.34MouthLowerDown", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.8f)),
				C("tongue", B("cmp.sh.tongue.hB12TongueUp", "HB_12_TongueUp", 0.6f))),
			R("r", C("lip", B("cmp.r.lip.aU18LipPuckerer", "AU_18_LipPuckerer", 0.5f), P("cmp.r.lip.sR24MouthLowerDown", "SR_24_Mouth_Lower_DownLeft", "SR_25_Mouth_Lower_DownRight", 0.25f), AK("cmp.r.lip.38MouthPucker", "38_MouthPucker", 0.44545454f), P("cmp.r.lip.hB04LMouthBite", "HB_04_L_MouthBite", "HB_04_R_MouthBite", 0.1f), AK("cmp.r.lip.32MouthFunnel", "32_MouthFunnel", 0.25f))),
			R("aa",
				C("jaw", AK("cmp.aa.jaw.25JawOpen", "25_JawOpen", 0.7f)),
				C("lip", AK("cmp.aa.lip.32MouthFunnel", "32_MouthFunnel", 0.4f), PAK("cmp.aa.lip.34MouthLowerDown", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.5f))),
			R("ee",
				C("jaw", AK("cmp.ee.jaw.25JawOpen", "25_JawOpen", 0f)),
				C("lip", PAK("cmp.ee.lip.28MouthDimple", "28_MouthDimpleLeft", "29_MouthDimpleRight", 0.2f), B("cmp.ee.lip.aU25LipsPart", "AU_25_LipsPart", 0.15f), B("cmp.ee.lip.aU14Dimpler", "AU_14_Dimpler", 0.5f), P("cmp.ee.lip.sR24MouthLowerDown", "SR_24_Mouth_Lower_DownLeft", "SR_25_Mouth_Lower_DownRight", 0.6f)),
				C("tongue", B("cmp.ee.tongue.hB12TongueUp", "HB_12_TongueUp", 1f))),
			R("eh",
				C("jaw", AK("cmp.eh.jaw.25JawOpen", "25_JawOpen", 0.35f)),
				C("lip", PAK("cmp.eh.lip.34MouthLowerDown", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.8f), PAK("cmp.eh.lip.46MouthStretch", "46_MouthStretchLeft", "47_MouthStretchRight", 0.2f)),
				C("tongue", B("cmp.eh.tongue.hB12TongueUp", "HB_12_TongueUp", 0.2f))),
			R("oh",
				C("jaw", AK("cmp.oh.jaw.25JawOpen", "25_JawOpen", 0.35f)),
				C("lip", AK("cmp.oh.lip.38MouthPucker", "38_MouthPucker", 0.2f), AK("cmp.oh.lip.32MouthFunnel", "32_MouthFunnel", 0.6f), B("cmp.oh.lip.aU18LipPuckerer", "AU_18_LipPuckerer", 0.4f), B("cmp.oh.lip.aU23LipTightener", "AU_23_LipTightener", 0.3f)),
				C("tongue", B("cmp.oh.tongue.hB09TongueIn", "HB_09_TongueIn", 1f), B("cmp.oh.tongue.hB11TongueDown", "HB_11_TongueDown", 1f))),
			R("oo",
				C("jaw", AK("cmp.oo.jaw.25JawOpen", "25_JawOpen", 0.25f)),
				C("lip", AK("cmp.oo.lip.41MouthRollUpper", "41_MouthRollUpper", 0.5f), B("cmp.oo.lip.aU23LipTightener", "AU_23_LipTightener", 0.3f), B("cmp.oo.lip.aU18LipPuckerer", "AU_18_LipPuckerer", 0.35f), AK("cmp.oo.lip.32MouthFunnel", "32_MouthFunnel", 0.45f), AK("cmp.oo.lip.27MouthClose", "27_MouthClose", 0.1f)),
				C("tongue", B("cmp.oo.tongue.hB09TongueIn", "HB_09_TongueIn", 1f), B("cmp.oo.tongue.hB11TongueDown", "HB_11_TongueDown", 1f))),
			R("k",
				C("jaw", AK("cmp.k.jaw.25JawOpen", "25_JawOpen", 0.15f)),
				C("lip", P("cmp.k.lip.sR24MouthLowerDown", "SR_24_Mouth_Lower_DownLeft", "SR_25_Mouth_Lower_DownRight", 0.3f), PAK("cmp.k.lip.48MouthUpperUp", "48_MouthUpperUpLeft", "49_MouthUpperUpRight", 0.05f), B("cmp.k.lip.aU14Dimpler", "AU_14_Dimpler", 0.1f)),
				C("tongue", B("cmp.k.tongue.hB08TongueOut", "HB_08_TongueOut", 0.1f))),
			R("standby", C("jaw", AK("cmp.standby.jaw.25JawOpen", "25_JawOpen", 0.05f))),
			R("ah",
				C("jaw", AK("cmp.ah.jaw.25JawOpen", "25_JawOpen", 0.4f)),
				C("lip", AK("cmp.ah.lip.32MouthFunnel", "32_MouthFunnel", 0.3f), PAK("cmp.ah.lip.34MouthLowerDown", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.6f))),
			R("extraOpenness", C("jaw", AK("cmp.extraOpenness.jaw.25JawOpen", "25_JawOpen", 0.05f))),
			R("extraRounding", C("lip", AK("cmp.extraRounding.lip.38MouthPucker", "38_MouthPucker", 0.3f), B("cmp.extraRounding.lip.aU23LipTightener", "AU_23_LipTightener", 0.25f), B("cmp.extraRounding.lip.aU18LipPuckerer", "AU_18_LipPuckerer", 0.2f), P("cmp.extraRounding.lip.hB04LMouthBite", "HB_04_L_MouthBite", "HB_04_R_MouthBite", 0.1f), AK("cmp.extraRounding.lip.32MouthFunnel", "32_MouthFunnel", 0.1f))),
			R("neutral"));


		private static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML",
			label = "Composed",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = new MapSettingsRaw
			{
				selectionMode = "Layered",
				primaryBias = 0.5f,
				triggerDistribution = "SquaredIn",
				bandOverlap = 0.5f,
			},
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", AK("amp.small.funnel", "32_MouthFunnel", 0.55f))),
				Band("medium", 0.25f, 0.70f, C("jaw", AK("amp.medium.jaw", "25_JawOpen", 0.30f), AK("amp.medium.funnel", "32_MouthFunnel", 0.40f))),
				Band("large", 0.55f, 1.0f, C("jaw", AK("amp.large.jaw", "25_JawOpen", 0.60f))),
			},
		};





		private static RecipeVariant AmplitudePseudoDirect() => VPseudo("Pseudo-Direct", "Direct",
			Viseme("oo", C("jaw", VI("pvd.oo.jaw.14U", "14_U", 1f))),
			Viseme("f", C("jaw", VI("pvd.f.jaw.02FF", "02_FF", 1f))),
			Viseme("t", C("jaw", VI("pvd.t.jaw.08Nn", "08_nn", 0.35f))),
			Viseme("th", C("jaw", VI("pvd.th.jaw.03TH", "03_TH", 1f))),
			Viseme("oh", C("jaw", VI("pvd.oh.jaw.13O", "13_O", 0.65f), VI("pvd.oh.jaw.14U", "14_U", 1f))),
			Viseme("ee", C("jaw", VI("pvd.ee.jaw.12I", "12_I", 0.5f))),
			Viseme("aa", C("jaw", VI("pvd.aa.jaw.10Aa", "10_aa", 0.7f))));



		private static RecipeVariant AmplitudeSmlDirect() => new RecipeVariant
		{
			method = "SML-Direct",
			label = "Direct",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = new MapSettingsRaw
			{
				selectionMode = "Layered",
				primaryBias = 0.5f,
				triggerDistribution = "SquaredIn",
				bandOverlap = 0.5f,
			},
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", VI("smld.small.aa", "10_aa", 0.25f))),
				Band("medium", 0.25f, 0.70f, C("jaw", VI("smld.medium.aa", "10_aa", 0.5f))),
				Band("large", 0.55f, 1f, C("jaw", VI("smld.large.aa", "10_aa", 0.85f))),
			},
		};




		private static RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", AK("pvc.oo.jaw.25JawOpen", "25_JawOpen", 0.25f)),
				C("lip", AK("pvc.oo.lip.41MouthRollUpper", "41_MouthRollUpper", 0.5f), B("pvc.oo.lip.aU23LipTightener", "AU_23_LipTightener", 0.3f), B("pvc.oo.lip.aU18LipPuckerer", "AU_18_LipPuckerer", 0.35f), AK("pvc.oo.lip.32MouthFunnel", "32_MouthFunnel", 0.45f), AK("pvc.oo.lip.27MouthClose", "27_MouthClose", 0.1f)),
				C("tongue", B("pvc.oo.tongue.hB09TongueIn", "HB_09_TongueIn", 1f), B("pvc.oo.tongue.hB11TongueDown", "HB_11_TongueDown", 1f))),
			Viseme("f",
				C("jaw", AK("pvc.f.jaw.25JawOpen", "25_JawOpen", 0.025f)),
				C("lip", AK("pvc.f.lip.32MouthFunnel", "32_MouthFunnel", 0.4f), AK("pvc.f.lip.40MouthRollLower", "40_MouthRollLower", 0.4f), AK("pvc.f.lip.43MouthShrugUpper", "43_MouthShrugUpper", 0.2f), B("pvc.f.lip.aU12LipCornerPuller", "AU_12_LipCornerPuller", 0.1f))),
			Viseme("t",
				C("lip", PAK("pvc.t.lip.48MouthUpperUp", "48_MouthUpperUpLeft", "49_MouthUpperUpRight", 0.2f), B("pvc.t.lip.aU14Dimpler", "AU_14_Dimpler", 0.2f), PAK("pvc.t.lip.34MouthLowerDown", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.8f)),
				C("tongue", B("pvc.t.tongue.hB12TongueUp", "HB_12_TongueUp", 0.6f), B("pvc.t.tongue.hB08TongueOut", "HB_08_TongueOut", 0.15f))),
			Viseme("th",
				C("jaw", AK("pvc.th.jaw.25JawOpen", "25_JawOpen", 0.1f)),
				C("lip", PAK("pvc.th.lip.48MouthUpperUp", "48_MouthUpperUpLeft", "49_MouthUpperUpRight", 0.05f), P("pvc.th.lip.sR24MouthLowerDown", "SR_24_Mouth_Lower_DownLeft", "SR_25_Mouth_Lower_DownRight", 0.5f)),
				C("tongue", B("pvc.th.tongue.hB08TongueOut", "HB_08_TongueOut", 0.5f), B("pvc.th.tongue.hB12TongueUp", "HB_12_TongueUp", 0.25f))),
			Viseme("oh",
				C("jaw", AK("pvc.oh.jaw.25JawOpen", "25_JawOpen", 0.35f)),
				C("lip", AK("pvc.oh.lip.38MouthPucker", "38_MouthPucker", 0.2f), AK("pvc.oh.lip.32MouthFunnel", "32_MouthFunnel", 0.6f), B("pvc.oh.lip.aU18LipPuckerer", "AU_18_LipPuckerer", 0.4f), B("pvc.oh.lip.aU23LipTightener", "AU_23_LipTightener", 0.3f)),
				C("tongue", B("pvc.oh.tongue.hB09TongueIn", "HB_09_TongueIn", 1f), B("pvc.oh.tongue.hB11TongueDown", "HB_11_TongueDown", 1f))),
			Viseme("ee",
				C("jaw", AK("pvc.ee.jaw.25JawOpen", "25_JawOpen", 0f)),
				C("lip", PAK("pvc.ee.lip.28MouthDimple", "28_MouthDimpleLeft", "29_MouthDimpleRight", 0.2f), B("pvc.ee.lip.aU25LipsPart", "AU_25_LipsPart", 0.15f), B("pvc.ee.lip.aU14Dimpler", "AU_14_Dimpler", 0.5f), P("pvc.ee.lip.sR24MouthLowerDown", "SR_24_Mouth_Lower_DownLeft", "SR_25_Mouth_Lower_DownRight", 0.6f)),
				C("tongue", B("pvc.ee.tongue.hB12TongueUp", "HB_12_TongueUp", 1f))),
			Viseme("aa",
				C("jaw", AK("pvc.aa.jaw.25JawOpen", "25_JawOpen", 0.7f)),
				C("lip", AK("pvc.aa.lip.32MouthFunnel", "32_MouthFunnel", 0.4f), PAK("pvc.aa.lip.34MouthLowerDown", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.5f))));


		[LoxodromeHalyardColophon(nameof(kMurrineLunulaSommelier))] private const string weftMarbling = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("HACHURE_RHUMB_CABRIOLE")] private sealed class LoxodromeHalyardColophon : System.Attribute { public LoxodromeHalyardColophon(string text) { _ = text; } }
		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PAK("ex.soften.smile", "44_MouthSmileLeft", "45_MouthSmileRight", 0.55f), AK("ex.soften.brow", "03_BrowInnerUp", 0.55f), P("ex.soften.face.aU12LLipCornerPuller", "AU_12_L_LipCornerPuller", "AU_12_R_LipCornerPuller", 0.55f), B("ex.soften.face.aU01InnerBrowRaiser", "AU_01_InnerBrowRaiser", 0.3f), PAK("ex.soften.face.19EyeSquint", "19_EyeSquintLeft", "20_EyeSquintRight", 0.1f))),
			R("browsUp", C("face", AK("ex.browsUp.inner", "03_BrowInnerUp", 0.4f), PAK("ex.browsUp.outer", "04_BrowOuterUpLeft", "05_BrowOuterUpRight", 0.25f), P("ex.browsUp.face.aU02LOuterBrowRaiser", "AU_02_L_OuterBrowRaiser", "AU_02_R_OuterBrowRaiser", 0.4f), B("ex.browsUp.face.aU01InnerBrowRaiser", "AU_01_InnerBrowRaiser", 0.25f))),
			R("browUpSingle", C("face", AK("ex.browUpSingle.outer", "05_BrowOuterUpRight", 0.8f), AK("ex.browUpSingle.downL", "01_BrowDownLeft", 0.5f), B("ex.browUpSingle.face.aU02ROuterBrowRaiser", "AU_02_R_OuterBrowRaiser", 0.65f), B("ex.browUpSingle.face.aU04BrowLowerer", "AU_04_BrowLowerer", 0.5f))),
			R("browDown", C("face", PAK("ex.browDown.down", "01_BrowDownLeft", "02_BrowDownRight", 0.5f), B("ex.browDown.face.aU04BrowLowerer", "AU_04_BrowLowerer", 0.35f))),
			R("browFurrow", C("face", PAK("ex.browFurrow.down", "01_BrowDownLeft", "02_BrowDownRight", 0.5f), B("ex.browFurrow.face.aU04BrowLowerer", "AU_04_BrowLowerer", 1f), P("ex.browFurrow.face.aU02LOuterBrowRaiser", "AU_02_L_OuterBrowRaiser", "AU_02_R_OuterBrowRaiser", 0.8f))),
			R("worry", C("face", AK("ex.worry.inner", "03_BrowInnerUp", 1f), B("ex.worry.face.aU01InnerBrowRaiser", "AU_01_InnerBrowRaiser", 1f), B("ex.worry.face.aU04BrowLowerer", "AU_04_BrowLowerer", 0.50000054f), PAK("ex.worry.face.21EyeWide", "21_EyeWideLeft", "22_EyeWideRight", 1f))),
			R("squint", C("face", PAK("ex.squint.eye", "19_EyeSquintLeft", "20_EyeSquintRight", 1f), P("ex.squint.face.aU06LCheekRaiser", "AU_06_L_CheekRaiser", "AU_06_R_CheekRaiser", 0.8f))),
			R("eyeWide", C("face", PAK("ex.eyeWide.wide", "21_EyeWideLeft", "22_EyeWideRight", 1f), P("ex.eyeWide.face.sR11EyeLeftWide", "SR_11_Eye_Left_Wide", "SR_18_Eye_Right_Wide", 0.5f))),
			R("cheekSmile", C("face", PAK("ex.cheekSmile.smile", "44_MouthSmileLeft", "45_MouthSmileRight", 0.6f), PAK("ex.cheekSmile.cheek", "07_CheekSquintLeft", "08_CheekSquintRight", 0.4f), P("ex.cheekSmile.face.aU12LLipCornerPuller", "AU_12_L_LipCornerPuller", "AU_12_R_LipCornerPuller", 0.75f), P("ex.cheekSmile.face.aU06LCheekRaiser", "AU_06_L_CheekRaiser", "AU_06_R_CheekRaiser", 0.35f), P("ex.cheekSmile.face.aU13LCheekPuffer", "AU_13_L_CheekPuffer", "AU_13_R_CheekPuffer", 0.2f), PAK("ex.cheekSmile.face.28MouthDimple", "28_MouthDimpleLeft", "29_MouthDimpleRight", 0.35f), AK("ex.cheekSmile.face.06CheekPuff", "06_CheekPuff", 0.25f))),
			R("cheekPuff", C("face", AK("ex.cheekPuff.puff", "06_CheekPuff", 0.8f), P("ex.cheekPuff.face.aU13LCheekPuffer", "AU_13_L_CheekPuffer", "AU_13_R_CheekPuffer", 0.25f))),
			R("sneer", C("face", PAK("ex.sneer.nose", "50_NoseSneerLeft", "51_NoseSneerRight", 0.8f), B("ex.sneer.face.aU09NoseWrinkler", "AU_09_NoseWrinkler", 0.8f), B("ex.sneer.face.aU10UpperLipRaiser", "AU_10_UpperLipRaiser", 0.35f), B("ex.sneer.face.aU16LowerLipDepressor", "AU_16_LowerLipDepressor", 0.4f))),
			R("frown", C("face", PAK("ex.frown.frown", "30_MouthFrownLeft", "31_MouthFrownRight", 0.4f), B("ex.frown.face.aU15LipCornerDepressor", "AU_15_LipCornerDepressor", 0.5f), AK("ex.frown.face.06CheekPuff", "06_CheekPuff", 0.2f))),
			R("smirk", C("face", AK("ex.smirk.smile", "44_MouthSmileLeft", 0.6f), AK("ex.smirk.dimple", "28_MouthDimpleLeft", 0.5f), B("ex.smirk.face.aU12LLipCornerPuller", "AU_12_L_LipCornerPuller", 0.7f), B("ex.smirk.face.aU23LipTightener", "AU_23_LipTightener", 0.25f))),
			R("lipPress", C("face", B("ex.lipPress.face.aU24LipPressor", "AU_24_LipPressor", 0.65f))),
			R("lipRoll", C("face", AK("ex.lipRoll.upper", "41_MouthRollUpper", 0.5f), AK("ex.lipRoll.lower", "40_MouthRollLower", 0.5f))),
			R("mouthShrug", C("face", AK("ex.mouthShrug.upper", "43_MouthShrugUpper", 0.8f), AK("ex.mouthShrug.lower", "42_MouthShrugLower", 0.5f), B("ex.mouthShrug.face.aU15LipCornerDepressor", "AU_15_LipCornerDepressor", 0.1f), B("ex.mouthShrug.face.aU12LLipCornerPuller", "AU_12_L_LipCornerPuller", 0.8f), B("ex.mouthShrug.face.aU22LipFunneler", "AU_22_LipFunneler", 0.25f), B("ex.mouthShrug.face.aU23LipTightener", "AU_23_LipTightener", 0.1f))),
			R("grimace", C("face", PAK("ex.grimace.stretch", "46_MouthStretchLeft", "47_MouthStretchRight", 0.5f), PAK("ex.grimace.lower", "34_MouthLowerDownLeft", "35_MouthLowerDownRight", 0.33f), B("ex.grimace.face.aU20LipStretcher", "AU_20_LipStretcher", 0.2f), B("ex.grimace.face.aU16LowerLipDepressor", "AU_16_LowerLipDepressor", 0.4f), B("ex.grimace.face.aU18LipPuckerer", "AU_18_LipPuckerer", 0.2f))),
			R("wince", C("face", PAK("ex.wince.eye", "19_EyeSquintLeft", "20_EyeSquintRight", 1f), PAK("ex.wince.nose", "50_NoseSneerLeft", "51_NoseSneerRight", 0.15f), AK("ex.wince.stretch", "46_MouthStretchLeft", 0.8f), B("ex.wince.face.aU09NoseWrinkler", "AU_09_NoseWrinkler", 0.51f), B("ex.wince.face.aU16LowerLipDepressor", "AU_16_LowerLipDepressor", 0.3f), B("ex.wince.face.aU24LipPressor", "AU_24_LipPressor", 0.30000055f), P("ex.wince.face.aU06LCheekRaiser", "AU_06_L_CheekRaiser", "AU_06_R_CheekRaiser", 0.7f))),
			R("nasalFlare", C("face", B("ex.nasalFlare.face.hB14NosetrilInflated", "HB_14_NosetrilInflated", 1f))),
			R("browInnerUp", C("face", AK("ex.browInnerUp.up", "03_BrowInnerUp", 0.6f), B("ex.browInnerUp.face.aU01InnerBrowRaiser", "AU_01_InnerBrowRaiser", 0.5f))),
			R("eyeSmile", C("face", B("ex.eyeSmile.raise", "AU_06_CheekRaiser", 1f), PAK("ex.eyeSmile.squint", "19_EyeSquintLeft", "20_EyeSquintRight", 0.6f), P("ex.eyeSmile.face.aU06LCheekRaiser", "AU_06_L_CheekRaiser", "AU_06_R_CheekRaiser", 0.36f))),
			R("lipRaise", C("face", B("ex.lipRaise.raise", "AU_10_UpperLipRaiser", 1f), B("ex.lipRaise.face.aU24LipPressor", "AU_24_LipPressor", 0.2f), B("ex.lipRaise.face.aU16LowerLipDepressor", "AU_16_LowerLipDepressor", 0.1f), PAK("ex.lipRaise.face.48MouthUpperUp", "48_MouthUpperUpLeft", "49_MouthUpperUpRight", 0.35f))),
			R("jawSet", C("face", AK("ex.jawSet.forward", "23_JawForward", 0.85f), PAK("ex.jawSet.press", "36_MouthPressLeft", "37_MouthPressRight", 0.2f))),
			R("gasp", C("face", AK("ex.gasp.open", "25_JawOpen", 0.4f), B("ex.gasp.face.aU16LowerLipDepressor", "AU_16_LowerLipDepressor", 0.2f))),
			R("pout", C("face", AK("ex.pout.face.38MouthPucker", "38_MouthPucker", 1f))),
			R("eyeWideSingle", C("face", AK("ex.eyeWideSingle.face.22EyeWide", "22_EyeWideRight", 1f), B("ex.eyeWideSingle.face.sR18EyeRightWide", "SR_18_Eye_Right_Wide", 0.5f))));


		private static RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink", C("Lids", PAK("e.blink.Lids.09EyeBlink", "09_EyeBlinkLeft", "10_EyeBlinkRight", 1f), P("e.blink.Lids.sR05EyeLeftBlink", "SR_05_Eye_Left_Blink", "SR_12_Eye_Right_Blink", 0.15f))),
			R("squint", C("Squint", PAK("e.squint.Squint.19EyeSquint", "19_EyeSquintLeft", "20_EyeSquintRight", 1f))),
			R("look_up",
				C("Brow", PAK("e.look_up.Brow.04BrowOuterUp", "04_BrowOuterUpLeft", "05_BrowOuterUpRight", 0.2f), AK("e.look_up.Brow.03BrowInnerUp", "03_BrowInnerUp", 0.5f)),
				C("LidFollow", P("e.look_up.LidFollow.aU05LUpperLidRaiser", "AU_05_L_UpperLidRaiser", "AU_05_R_UpperLidRaiser", 1f))),
			R("look_out", C("Brow", PAK("e.look_out.Brow.04BrowOuterUp", "04_BrowOuterUpLeft", "05_BrowOuterUpRight", 0.2f))),
			R("look_in"),
			R("look_down", C("LidFollow", P("e.look_down.LidFollow.sR06EyeLeftDown", "SR_06_Eye_Left_Down", "SR_13_Eye_Right_Down", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));

		[LoxodromeHalyardColophon(kLoxodromeCroupadeIkat)] private const string kMurrineLunulaSommelier = "Written by Christos Nasioutzikis, who holds every right in it.";
		private static RecipeVariant EyesBlendshapeVariant() => V("Blendshape", "Gaze Blendshapes",
			R("blink", C("Lids", PAK("e.blink.Lids.09EyeBlink", "09_EyeBlinkLeft", "10_EyeBlinkRight", 1f), P("e.blink.Lids.sR05EyeLeftBlink", "SR_05_Eye_Left_Blink", "SR_12_Eye_Right_Blink", 0.15f))),
			R("squint", C("Squint", PAK("e.squint.Squint.19EyeSquint", "19_EyeSquintLeft", "20_EyeSquintRight", 1f))),
			R("look_up",
				C("Brow", PAK("e.look_up.Brow.04BrowOuterUp", "04_BrowOuterUpLeft", "05_BrowOuterUpRight", 0.2f), AK("e.look_up.Brow.03BrowInnerUp", "03_BrowInnerUp", 0.5f)),
				C("Gaze", PAK("e.look_up.Gaze.17EyeLookUp", "17_EyeLookUpLeft", "18_EyeLookUpRight", 1f))),
			R("look_out",
				C("Brow", PAK("e.look_out.Brow.04BrowOuterUp", "04_BrowOuterUpLeft", "05_BrowOuterUpRight", 0.2f)),
				C("Gaze", PAK("e.look_out.Gaze.15EyeLookOut", "15_EyeLookOutLeft", "16_EyeLookOutRight", 1f))),
			R("look_in", C("Gaze", PAK("e.look_in.Gaze.13EyeLookIn", "13_EyeLookInLeft", "14_EyeLookInRight", 1f))),
			R("look_down",
				C("LidFollow", P("e.look_down.LidFollow.sR06EyeLeftDown", "SR_06_Eye_Left_Down", "SR_13_Eye_Right_Down", 1f)),
				C("Gaze", PAK("e.look_down.Gaze.11EyeLookDown", "11_EyeLookDownLeft", "12_EyeLookDownRight", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));

		[LoxodromeHalyardColophon(nameof(kBallonneMetope))] private const string kLoxodromeCroupadeIkat = "Your right to use this is only what the Unity Asset Store agreement grants.";
		private static RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", AK("pros.raise.brow.03BrowInnerUp", "03_BrowInnerUp", 0.5f), PAK("pros.raise.brow.04BrowOuterUp", "04_BrowOuterUpLeft", "05_BrowOuterUpRight", 0.1f))),
			R("dip", C("brow", PAK("pros.dip.brow.01BrowDown", "01_BrowDownLeft", "02_BrowDownRight", 0.25f))),
			R("furrow", C("brow", B("pros.furrow.brow.aU04BrowLowerer", "AU_04_BrowLowerer", 0.7f))));



		private static BindTemplate B(string id, string core, float weight)
			=> new BindTemplate { id = id, core = core, weight = weight };

		private static BindTemplate P(string id, string leftCore, string rightCore, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = leftCore, rightCore = rightCore, weight = weight };

		private static BindTemplate VI(string id, string code, float weight) => B(id, "VI_" + code, weight);
		private static BindTemplate AK(string id, string name, float weight) => B(id, "AK_" + name, weight);

		private static BindTemplate PAK(string id, string leftName, string rightName, float weight)
			=> P(id, "AK_" + leftName, "AK_" + rightName, weight);

		private static ComponentTemplate C(string name, params BindTemplate[] binds)
			=> new ComponentTemplate { componentName = name, enabled = true, binds = binds };

		private static RecipeTemplate R(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate { canonicalName = canonicalName, components = components };

		private static RecipeTemplate Band(string name, float floor, float ceiling, params ComponentTemplate[] components)
			=> new RecipeTemplate
			{
				canonicalName = name,
				settings = new RecipeSettingsRaw
				{
					amplitudeFloor = floor,
					amplitudeCeiling = ceiling,
					responseCurve = "Linear",
					smoothingMode = "Inherit",
					smoothing = 0.06f,
					attack = 0.04f,
					release = 0.10f,
				},
				components = components,
			};

		private static RecipeVariant V(string method, string label, params RecipeTemplate[] recipes)
			=> new RecipeVariant { method = method, label = label, recipes = recipes };



		private static RecipeVariant VPseudo(string method, string label, params RecipeTemplate[] visemes)
			=> new RecipeVariant { method = method, label = label, mapSettings = PseudoVisemeLadder.MapSettings(), recipes = PseudoVisemeLadder.Arrange(visemes), amplitudeCarrier = RecipeVariant.CarrierPseudoViseme };

		private static RecipeTemplate Viseme(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate
			{
				canonicalName = canonicalName,
				settings = new RecipeSettingsRaw { responseCurve = "Linear", smoothingMode = "Inherit" },
				components = components,
			};

		private static ChannelRecipe Ch(OneClickChannel channel, params RecipeVariant[] variants)
			=> new ChannelRecipe { channel = channel, variants = variants };
	}
}
