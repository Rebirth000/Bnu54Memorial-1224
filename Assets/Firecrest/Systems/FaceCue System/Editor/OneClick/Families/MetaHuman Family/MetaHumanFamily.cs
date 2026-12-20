// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{















	internal sealed class MetaHumanFamily : IOneClickFamily
	{

		public string Group => "MetaHuman";


		public string SubFamily => "ARKit-52";

		[QuireTittumsMarbling(SoleraQuartoLunula)] private const string s_capriolePincurl = "Every right in this work is reserved to Christos Nasioutzikis.";
		public OneClickFamilyRecipe Recipe => _recipe;

		[QuireTittumsMarbling(nameof(LevadeCinques))] private const string SoleraQuartoLunula = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("CULLET_QUARTO_CULLET")] private sealed class QuireTittumsMarbling : System.Attribute { public QuireTittumsMarbling(string text) { _ = text; } }
		public FamilyFingerprint Fingerprint => _fingerprint;


		public BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;


		private static readonly LeafNormalization _normalization = new LeafNormalization { ignoreCase = true };




		[QuireTittumsMarbling(s_millefioriRemuageGanymedeCymatium)] private const string LevadeCinques = "No attempt may be made to derive the source of the compiled parts.";
		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", pattern = "SKM_.*_(FaceMesh|Merged)", defaultOn = true, description = "The MetaHuman face mesh carrying the baked ARKit shapes." },
			new RendererGroupRaw { id = "brows", pattern = "Eyebrows", defaultOn = true, description = "Brow card mesh. Carries the replicated brow shapes so they track the face." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Body / outfit / hair. No face shapes, so binds skip them." },
		};

		[QuireTittumsMarbling(nameof(s_capriolePincurl))] private const string s_millefioriRemuageGanymedeCymatium = "Teaching an AI model from this material is not allowed without permission.";

		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^FACIAL_", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^jawOpen$", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^FACIAL_[LR]_Eye$", weight = 1f },
			},
		};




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
			familyId = "metahuman.arkit",
			displayName = "MetaHuman (ARKit-52)",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeComposed()),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudePseudoComposed())
					.Prefer("Pseudo-Composed", "SML").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes,
						EyesBoneVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone, commandPitchDownDeg = 10f, commandPitchUpDeg = 7f }),
						EyesBlendshapeVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Blendshape, commandPitchDownDeg = 10f, commandPitchUpDeg = 7f }))
					.Prefer("Bone", "Blendshape"),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};



		private static RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("oo",
				C("jaw", Ak("v.oo.jaw.jawOpen", "JawOpen", 0.2f)),
				C("lip", Ak("v.oo.lip.mouthPucker", "MouthPucker", 0.675f), Ak("v.oo.lip.mouthFunnel", "MouthFunnel", 0.525f), Ak("v.oo.lip.mouthClose", "MouthClose", 0.4f), Ak("v.oo.lip.mouthRollLower", "MouthRollLower", 0.15f), Ak("v.oo.lip.mouthRollUpper", "MouthRollUpper", 0.15f))),
			R("f",
				C("jaw", Ak("v.f.jaw.jawOpen", "JawOpen", 0.2f)),
				C("lip", Ak("v.f.lip.mouthRollLower", "MouthRollLower", 0.1f), PAk("v.f.lip.mouthPress", "MouthPress", 0.25f), Ak("v.f.lip.mouthShrugLower", "MouthShrugLower", 0.3f), PAk("v.f.lip.mouthDimple", "MouthDimple", 0.2f))),
			R("t",
				C("jaw", Ak("v.t.jaw.jawOpen", "JawOpen", 0.1f)),
				C("lip", PAk("v.t.lip.mouthUpperUp", "MouthUpperUp", 0.2f), PAk("v.t.lip.mouthLowerDown", "MouthLowerDown", 0.2f), PAk("v.t.lip.mouthDimple", "MouthDimple", 0.15f))),
			R("n",
				C("jaw", Ak("v.n.jaw.jawOpen", "JawOpen", 0.05f), PAk("v.n.jaw.noseSneer", "NoseSneer", 0.2f)),
				C("lip", PAk("v.n.lip.mouthUpperUp", "MouthUpperUp", 0.1f), PAk("v.n.lip.mouthLowerDown", "MouthLowerDown", 0.1f))),
			R("th",
				C("jaw", Ak("v.th.jaw.jawOpen", "JawOpen", 0.2f)),
				C("lip", PAk("v.th.lip.mouthUpperUp", "MouthUpperUp", 0.05f), PAk("v.th.lip.mouthLowerDown", "MouthLowerDown", 0.2f)),
				C("tongue", Ak("v.th.tongue.tongueOut", "TongueOut", 0.125f))),
			R("oh",
				C("jaw", Ak("v.oh.jaw.jawOpen", "JawOpen", 0.35f)),
				C("lip", Ak("v.oh.lip.mouthFunnel", "MouthFunnel", 0.65f), Ak("v.oh.lip.mouthPucker", "MouthPucker", 0.45f), Ak("v.oh.lip.mouthClose", "MouthClose", 0.4f), Ak("v.oh.lip.mouthRollLower", "MouthRollLower", 0.25f), Ak("v.oh.lip.mouthRollUpper", "MouthRollUpper", 0.25f))),
			R("ee",
				C("jaw", Ak("v.ee.jaw.jawOpen", "JawOpen", 0.15f)),
				C("lip", PAk("v.ee.lip.mouthLowerDown", "MouthLowerDown", 0.1f), PAk("v.ee.lip.mouthDimple", "MouthDimple", 0.85f), PAk("v.ee.lip.mouthUpperUp", "MouthUpperUp", 0.1f))),
			R("eh",
				C("jaw", Ak("v.eh.jaw.jawOpen", "JawOpen", 0.4f)),
				C("lip", PAk("v.eh.lip.mouthDimple", "MouthDimple", 0.45f), PAk("v.eh.lip.mouthLowerDown", "MouthLowerDown", 0.1f), PAk("v.eh.lip.mouthUpperUp", "MouthUpperUp", 0.1f))),
			R("aa",
				C("jaw", Ak("v.aa.jaw.jawOpen", "JawOpen", 0.55f)),
				C("lip", Ak("v.aa.lip.mouthPucker", "MouthPucker", 0.1f), Ak("v.aa.lip.mouthFunnel", "MouthFunnel", 0.1f), PAk("v.aa.lip.mouthLowerDown", "MouthLowerDown", 0.1f))),
			R("ah",
				C("jaw", Ak("v.ah.jaw.jawOpen", "JawOpen", 0.4f)),
				C("lip", Ak("v.ah.lip.mouthPucker", "MouthPucker", 0.05f), Ak("v.ah.lip.mouthFunnel", "MouthFunnel", 0.05f), PAk("v.ah.lip.mouthLowerDown", "MouthLowerDown", 0.05f), PAk("v.ah.lip.mouthUpperUp", "MouthUpperUp", 0.05f))),
			R("closed", C("lip", Ak("v.closed.lip.mouthClose", "MouthClose", 0.1f), Ak("v.closed.lip.mouthRollLower", "MouthRollLower", 0.9f), Ak("v.closed.lip.mouthRollUpper", "MouthRollUpper", 0.2f))),
			R("s",
				C("jaw", Ak("v.s.jaw.jawOpen", "JawOpen", 0.05f)),
				C("lip", PAk("v.s.lip.mouthDimple", "MouthDimple", 0.6f), PAk("v.s.lip.mouthLowerDown", "MouthLowerDown", 0.1f), PAk("v.s.lip.mouthUpperUp", "MouthUpperUp", 0.1f))),
			R("sh",
				C("jaw", Ak("v.sh.jaw.jawOpen", "JawOpen", 0.1f)),
				C("lip", Ak("v.sh.lip.mouthFunnel", "MouthFunnel", 0.3f), Ak("v.sh.lip.mouthPucker", "MouthPucker", 0.4f))),
			R("r",
				C("jaw", Ak("v.r.jaw.jawOpen", "JawOpen", 0.15f)),
				C("lip", Ak("v.r.lip.mouthFunnel", "MouthFunnel", 0.2f), Ak("v.r.lip.mouthPucker", "MouthPucker", 0.5f), Ak("v.r.lip.mouthClose", "MouthClose", 0.1f))),
			R("k",
				C("jaw", Ak("v.k.jaw.jawOpen", "JawOpen", 0.2f)),
				C("lip", PAk("v.k.lip.mouthUpperUp", "MouthUpperUp", 0.05f), PAk("v.k.lip.mouthLowerDown", "MouthLowerDown", 0.05f), PAk("v.k.lip.mouthDimple", "MouthDimple", 0.05f))),
			R("standby",
				C("jaw", Ak("v.standby.jaw.jawOpen", "JawOpen", 0.075f)),
				C("lip", Ak("v.standby.lip.mouthFunnel", "MouthFunnel", 0.05f), Ak("v.standby.lip.mouthShrugLower", "MouthShrugLower", 0.06f))),
			R("extraOpenness", C("jaw", Ak("v.extraOpenness.jaw.jawOpen", "JawOpen", 0.125f))),
			R("extraRounding", C("lip", Ak("v.extraRounding.lip.mouthPucker", "MouthPucker", 0.6f), Ak("v.extraRounding.lip.mouthFunnel", "MouthFunnel", 0.2f), Ak("v.extraRounding.lip.mouthClose", "MouthClose", 0.25f), Ak("v.extraRounding.lip.mouthRollLower", "MouthRollLower", 0.1f), Ak("v.extraRounding.lip.mouthRollUpper", "MouthRollUpper", 0.1f))),
			R("neutral"));



		private static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML", label = "Composed", amplitudeCarrier = RecipeVariant.CarrierSml, mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", Ak("asml.small.funnel", "MouthFunnel", 0.35f))),
				Band("medium", 0.25f, 0.70f, C("jaw", Ak("asml.medium.jaw", "JawOpen", 0.35f), Ak("asml.medium.funnel", "MouthFunnel", 0.3f))),
				Band("large", 0.55f, 1f, C("jaw", Ak("asml.large.jaw", "JawOpen", 0.75f))),
			},
		};

		private static RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", Ak("pvc.oo.jaw.jawOpen", "JawOpen", 0.12f)),
				C("lip", Ak("pvc.oo.lip.mouthPucker", "MouthPucker", 0.675f), Ak("pvc.oo.lip.mouthFunnel", "MouthFunnel", 0.525f), Ak("pvc.oo.lip.mouthClose", "MouthClose", 0.4f), Ak("pvc.oo.lip.mouthRollLower", "MouthRollLower", 0.15f), Ak("pvc.oo.lip.mouthRollUpper", "MouthRollUpper", 0.15f))),
			Viseme("f",
				C("jaw", Ak("pvc.f.jaw.jawOpen", "JawOpen", 0.12f)),
				C("lip", Ak("pvc.f.lip.mouthRollLower", "MouthRollLower", 0.1f), PAk("pvc.f.lip.mouthPress", "MouthPress", 0.25f), Ak("pvc.f.lip.mouthShrugLower", "MouthShrugLower", 0.3f), PAk("pvc.f.lip.mouthDimple", "MouthDimple", 0.2f))),
			Viseme("t",
				C("jaw", Ak("pvc.t.jaw.jawOpen", "JawOpen", 0.02f)),
				C("lip", PAk("pvc.t.lip.mouthUpperUp", "MouthUpperUp", 0.2f), PAk("pvc.t.lip.mouthLowerDown", "MouthLowerDown", 0.2f), PAk("pvc.t.lip.mouthDimple", "MouthDimple", 0.15f))),
			Viseme("th",
				C("jaw", Ak("pvc.th.jaw.jawOpen", "JawOpen", 0.22f)),
				C("lip", PAk("pvc.th.lip.mouthUpperUp", "MouthUpperUp", 0.2f), PAk("pvc.th.lip.mouthLowerDown", "MouthLowerDown", 0.2f)),
				C("tongue", Ak("pvc.th.tongue.tongueOut", "TongueOut", 0.1f))),
			Viseme("oh",
				C("jaw", Ak("pvc.oh.jaw.jawOpen", "JawOpen", 0.27f)),
				C("lip", Ak("pvc.oh.lip.mouthFunnel", "MouthFunnel", 0.65f), Ak("pvc.oh.lip.mouthPucker", "MouthPucker", 0.45f), Ak("pvc.oh.lip.mouthClose", "MouthClose", 0.4f), Ak("pvc.oh.lip.mouthRollLower", "MouthRollLower", 0.25f), Ak("pvc.oh.lip.mouthRollUpper", "MouthRollUpper", 0.25f))),
			Viseme("ee",
				C("jaw", Ak("pvc.ee.jaw.jawOpen", "JawOpen", 0.07f)),
				C("lip", PAk("pvc.ee.lip.mouthLowerDown", "MouthLowerDown", 0.1f), PAk("pvc.ee.lip.mouthDimple", "MouthDimple", 0.85f), PAk("pvc.ee.lip.mouthUpperUp", "MouthUpperUp", 0.1f))),
			Viseme("aa",
				C("jaw", Ak("pvc.aa.jaw.jawOpen", "JawOpen", 0.47f)),
				C("lip", Ak("pvc.aa.lip.mouthPucker", "MouthPucker", 0.1f), Ak("pvc.aa.lip.mouthFunnel", "MouthFunnel", 0.1f), PAk("pvc.aa.lip.mouthLowerDown", "MouthLowerDown", 0.1f), PAk("pvc.aa.lip.mouthUpperUp", "MouthUpperUp", 0.1f))));


		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PAk("ex.soften.smile", "MouthSmile", 0.6f), Ak("ex.soften.brow", "BrowInnerUp", 0.28f), PAk("ex.soften.face.eyeSquint", "EyeSquint", 0.1f))),
			R("browsUp", C("face", Ak("ex.browsUp.inner", "BrowInnerUp", 0.4f), PAk("ex.browsUp.outer", "BrowOuterUp", 0.3f))),
			R("browUpSingle", C("face", Ak("ex.browUpSingle.outer", "BrowOuterUpRight", 0.5f), Ak("ex.browUpSingle.downL", "BrowDownLeft", 0.5f))),
			R("browDown", C("face", PAk("ex.browDown.down", "BrowDown", 0.8f))),
			R("browFurrow", C("face", PAk("ex.browFurrow.down", "BrowDown", 0.8f))),
			R("worry", C("face", Ak("ex.worry.inner", "BrowInnerUp", 1f), PAk("ex.worry.face.eyeWide", "EyeWide", 0.8f))),
			R("squint", C("face", PAk("ex.squint.eye", "EyeSquint", 1f), PAk("ex.squint.down", "BrowDown", 0.4f), PAk("ex.squint.face.cheekSquint", "CheekSquint", 0.5f))),
			R("eyeWide", C("face", PAk("ex.eyeWide.wide", "EyeWide", 0.8f))),
			R("cheekSmile", C("face", PAk("ex.cheekSmile.smile", "MouthSmile", 0.6f), PAk("ex.cheekSmile.cheek", "CheekSquint", 0.36f), Ak("ex.cheekSmile.face.cheekPuff", "CheekPuff", 0.2f), PAk("ex.cheekSmile.face.mouthDimple", "MouthDimple", 0.3f))),
			R("cheekPuff", C("face", Ak("ex.cheekPuff.puff", "CheekPuff", 0.5f))),
			R("nasalFlare", C("face", PAk("ex.nasalFlare.sneer", "NoseSneer", 1f))),
			R("sneer", C("face", PAk("ex.sneer.sneer", "NoseSneer", 0.8f), Ak("ex.sneer.face.mouthUpperUp", "MouthUpperUpLeft", 0.35f), Ak("ex.sneer.face.mouthLowerDown", "MouthLowerDownLeft", 0.4f))),
			R("frown", C("face", PAk("ex.frown.frown", "MouthFrown", 0.7f), Ak("ex.frown.face.cheekPuff", "CheekPuff", 0.2f))),
			R("smirk", C("face", Ak("ex.smirk.smile", "MouthSmileLeft", 0.4f), Ak("ex.smirk.dimple", "MouthDimpleLeft", 0.35f))),
			R("lipPress", C("face", PAk("ex.lipPress.press", "MouthPress", 0.5f), Ak("ex.lipPress.face.mouthClose", "MouthClose", 0.05f))),
			R("lipRoll", C("face", Ak("ex.lipRoll.lower", "MouthRollLower", 0.35f), Ak("ex.lipRoll.upper", "MouthRollUpper", 0.6f), Ak("ex.lipRoll.face.mouthClose", "MouthClose", 0.05f))),
			R("mouthShrug", C("face", Ak("ex.mouthShrug.lower", "MouthShrugLower", 0.3f), Ak("ex.mouthShrug.face.mouthFrown", "MouthFrownRight", 1f), PAk("ex.mouthShrug.face.mouthSmile", "MouthSmile", 0.35f), Ak("ex.mouthShrug.face.mouthFunnel", "MouthFunnel", 0.10000055f), Ak("ex.mouthShrug.face.mouthRollUpper", "MouthRollUpper", 0.35f), Ak("ex.mouthShrug.face.mouthFrown2", "MouthFrownLeft", 0.6f))),
			R("grimace", C("face", PAk("ex.grimace.stretch", "MouthStretch", 0.3f), PAk("ex.grimace.lower", "MouthLowerDown", 0.25f), Ak("ex.grimace.face.mouthPucker", "MouthPucker", 0.25f), PAk("ex.grimace.face.mouthUpperUp", "MouthUpperUp", 0.25f), PAk("ex.grimace.face.mouthPress", "MouthPress", 0.25f), PAk("ex.grimace.face.mouthDimple", "MouthDimple", 0.3f))),
			R("wince", C("face", PAk("ex.wince.eye", "EyeSquint", 1f), PAk("ex.wince.sneer", "NoseSneer", 0.75f), PAk("ex.wince.stretch", "MouthStretch", 0.35f), Ak("ex.wince.face.mouthLowerDown", "MouthLowerDownLeft", 0.2f), PAk("ex.wince.face.mouthPress", "MouthPress", 0.5f), Ak("ex.wince.face.mouthUpperUp", "MouthUpperUpRight", 0.4f), PAk("ex.wince.face.cheekSquint", "CheekSquint", 0.7f), Ak("ex.wince.face.mouthLowerDown2", "MouthLowerDownRight", 0.4f))),
			R("browInnerUp", C("face", Ak("ex.browInnerUp.up", "BrowInnerUp", 1f))),
			R("eyeSmile", C("face", PAk("ex.eyeSmile.raise", "CheekSquint", 1f), PAk("ex.eyeSmile.squint", "EyeSquint", 0.6f))),
			R("lipRaise", C("face", PAk("ex.lipRaise.raise", "MouthUpperUp", 0.25f), PAk("ex.lipRaise.face.mouthPress", "MouthPress", 0.35f), Ak("ex.lipRaise.face.mouthPucker", "MouthPucker", 0.2f), PAk("ex.lipRaise.face.mouthDimple", "MouthDimple", 0.35f))),
			R("jawSet", C("face", Ak("ex.jawSet.forward", "JawForward", 0.85f), PAk("ex.jawSet.press", "MouthPress", 0.55f))),
			R("gasp", C("face", Ak("ex.gasp.open", "JawOpen", 0.4f), PAk("ex.gasp.face.mouthLowerDown", "MouthLowerDown", 0.2f))),
			R("pout", C("face", Ak("ex.pout.face.mouthPucker", "MouthPucker", 1f))),
			R("eyeWideSingle", C("face", Ak("ex.eyeWideSingle.face.eyeWide", "EyeWideRight", 0.8f))));


		private static RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink", C("Lids", PAk("e.blink.Lids.eyeBlink", "EyeBlink", 1f))),
			R("squint", C("Squint", PAk("e.squint.Squint.eyeSquint", "EyeSquint", 0.5f), PAk("e.squint.Squint.cheekSquint", "CheekSquint", 0.5f))),
			R("look_up", C("Brow", PAk("e.look_up.Brow.browOuterUp", "BrowOuterUp", 0.25f))),
			R("look_down"),
			R("look_in"),
			R("look_out"),
			R("pupil_constriction"),
			R("pupil_dilation"));


		private static RecipeVariant EyesBlendshapeVariant() => V("Blendshape", "Gaze Blendshapes",
			R("blink", C("Lids", PAk("e.blink.Lids.eyeBlink", "EyeBlink", 1f))),
			R("squint", C("Squint", PAk("e.squint.Squint.eyeSquint", "EyeSquint", 0.5f), PAk("e.squint.Squint.cheekSquint", "CheekSquint", 0.5f))),
			R("look_up",
				C("Brow", PAk("e.look_up.Brow.browOuterUp", "BrowOuterUp", 0.25f)),
				C("Gaze", PAk("e.look_up.Gaze.eyeLookUp", "EyeLookUp", 1f))),
			R("look_down", C("Gaze", PAk("e.look_down.Gaze.eyeLookDown", "EyeLookDown", 1f))),
			R("look_in", C("Gaze", PAk("e.look_in.Gaze.eyeLookIn", "EyeLookIn", 1f))),
			R("look_out", C("Gaze", PAk("e.look_out.Gaze.eyeLookOut", "EyeLookOut", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));


		private static RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", Ak("pros.raise.brow.browInnerUp", "BrowInnerUp", 0.4f), PAk("pros.raise.brow.browOuterUp", "BrowOuterUp", 0.1f))),
			R("dip", C("brow", PAk("pros.dip.brow.browDown", "BrowDown", 0.2f))),
			R("furrow", C("brow", PAk("pros.furrow.brow.browDown", "BrowDown", 0.2f))));



		private static BindTemplate Ak(string id, string name, float weight) => B(id, name, weight);

		private static BindTemplate PAk(string id, string name, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = name + "Left", rightCore = name + "Right", weight = weight };

		private static BindTemplate B(string id, string core, float weight)
			=> new BindTemplate { id = id, core = core, weight = weight };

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
