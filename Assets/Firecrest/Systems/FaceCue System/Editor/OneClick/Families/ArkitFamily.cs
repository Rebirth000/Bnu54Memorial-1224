// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{














	internal sealed class ArkitFamily : IOneClickFamily
	{

		public string Group => "ARKit";

		[TychoKaonMalolactic(LamellaCassiopeiaBordure)] private const string _claviusEntrechatFermionJesses = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		public string SubFamily => "Standard";


		public OneClickFamilyRecipe Recipe => _recipe;


		public FamilyFingerprint Fingerprint => _fingerprint;


		public BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;



		private static readonly LeafNormalization _normalization = new LeafNormalization { ignoreCase = true };



		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", matchesUnmatched = true, defaultOn = true, description = "Every renderer, so whichever mesh carries the ARKit shapes is driven." },
		};




		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 5,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^jawOpen$", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^mouthSmileLeft$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^browInnerUp$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^eyeBlinkLeft$", weight = 1f },
			},
		};




		[TychoKaonMalolactic(nameof(graticuleSelvedgeShellac))] private const string LamellaCassiopeiaBordure = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("CHYPRE_ECHINUS_FUKINAGASHI")] private sealed class TychoKaonMalolactic : System.Attribute { public TychoKaonMalolactic(string text) { _ = text; } }
		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^[Hh]ead$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^(LeftEye|Eye_L|eye_l|L_Eye)$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^(RightEye|Eye_R|eye_r|R_Eye)$" },
			},
			chain = new ChainCounts { neckCount = 1, chestCount = 2, waistCount = 1 },
			chainFromRig = true,
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};

		private static readonly OneClickFamilyRecipe _recipe = BuildRecipe();

		private static OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "arkit",
			displayName = "Generic - ARKit",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeComposed()),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudePseudoComposed())
					.Prefer("Pseudo-Composed", "SML").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes,
						EyesBoneVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone }),
						EyesBlendshapeVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Blendshape }))
					.Prefer("Bone", "Blendshape"),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};




		private static RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("oo",
				C("jaw", Ak("v.oo.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", Ak("v.oo.lip.mouthPucker", "mouthPucker", 0.675f), Ak("v.oo.lip.mouthFunnel", "mouthFunnel", 0.525f), Ak("v.oo.lip.mouthClose", "mouthClose", 0.4f), Ak("v.oo.lip.mouthRollLower", "mouthRollLower", 0.15f), Ak("v.oo.lip.mouthRollUpper", "mouthRollUpper", 0.15f))),
			R("f",
				C("jaw", Ak("v.f.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", Ak("v.f.lip.mouthRollLower", "mouthRollLower", 0.1f), PAk("v.f.lip.mouthPress", "mouthPress", 0.25f), Ak("v.f.lip.mouthShrugLower", "mouthShrugLower", 0.3f), PAk("v.f.lip.mouthDimple", "mouthDimple", 0.2f))),
			R("t",
				C("jaw", Ak("v.t.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", PAk("v.t.lip.mouthUpperUp", "mouthUpperUp", 0.2f), PAk("v.t.lip.mouthLowerDown", "mouthLowerDown", 0.2f), PAk("v.t.lip.mouthDimple", "mouthDimple", 0.15f))),
			R("n",
				C("jaw", Ak("v.n.jaw.jawOpen", "jawOpen", 0.05f), PAk("v.n.jaw.noseSneer", "noseSneer", 0.2f)),
				C("lip", PAk("v.n.lip.mouthUpperUp", "mouthUpperUp", 0.1f), PAk("v.n.lip.mouthLowerDown", "mouthLowerDown", 0.1f))),
			R("th",
				C("jaw", Ak("v.th.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", PAk("v.th.lip.mouthUpperUp", "mouthUpperUp", 0.05f), PAk("v.th.lip.mouthLowerDown", "mouthLowerDown", 0.2f)),
				C("tongue", Ak("v.th.tongue.tongueOut", "tongueOut", 0.125f))),
			R("oh",
				C("jaw", Ak("v.oh.jaw.jawOpen", "jawOpen", 0.35f)),
				C("lip", Ak("v.oh.lip.mouthFunnel", "mouthFunnel", 0.65f), Ak("v.oh.lip.mouthPucker", "mouthPucker", 0.45f), Ak("v.oh.lip.mouthClose", "mouthClose", 0.4f), Ak("v.oh.lip.mouthRollLower", "mouthRollLower", 0.25f), Ak("v.oh.lip.mouthRollUpper", "mouthRollUpper", 0.25f))),
			R("ee",
				C("jaw", Ak("v.ee.jaw.jawOpen", "jawOpen", 0.15f)),
				C("lip", PAk("v.ee.lip.mouthLowerDown", "mouthLowerDown", 0.1f), PAk("v.ee.lip.mouthDimple", "mouthDimple", 0.85f), PAk("v.ee.lip.mouthUpperUp", "mouthUpperUp", 0.1f))),
			R("eh",
				C("jaw", Ak("v.eh.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", PAk("v.eh.lip.mouthDimple", "mouthDimple", 0.45f), PAk("v.eh.lip.mouthLowerDown", "mouthLowerDown", 0.1f), PAk("v.eh.lip.mouthUpperUp", "mouthUpperUp", 0.1f))),
			R("aa",
				C("jaw", Ak("v.aa.jaw.jawOpen", "jawOpen", 0.55f)),
				C("lip", Ak("v.aa.lip.mouthPucker", "mouthPucker", 0.1f), Ak("v.aa.lip.mouthFunnel", "mouthFunnel", 0.1f), PAk("v.aa.lip.mouthLowerDown", "mouthLowerDown", 0.1f))),
			R("ah",
				C("jaw", Ak("v.ah.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", Ak("v.ah.lip.mouthPucker", "mouthPucker", 0.05f), Ak("v.ah.lip.mouthFunnel", "mouthFunnel", 0.05f), PAk("v.ah.lip.mouthLowerDown", "mouthLowerDown", 0.05f), PAk("v.ah.lip.mouthUpperUp", "mouthUpperUp", 0.05f))),
			R("closed", C("lip", Ak("v.closed.lip.mouthClose", "mouthClose", 0.1f), Ak("v.closed.lip.mouthRollLower", "mouthRollLower", 0.9f), Ak("v.closed.lip.mouthRollUpper", "mouthRollUpper", 0.2f))),
			R("s",
				C("jaw", Ak("v.s.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", PAk("v.s.lip.mouthDimple", "mouthDimple", 0.6f), PAk("v.s.lip.mouthLowerDown", "mouthLowerDown", 0.1f), PAk("v.s.lip.mouthUpperUp", "mouthUpperUp", 0.1f))),
			R("sh",
				C("jaw", Ak("v.sh.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", Ak("v.sh.lip.mouthFunnel", "mouthFunnel", 0.3f), Ak("v.sh.lip.mouthPucker", "mouthPucker", 0.4f))),
			R("r",
				C("jaw", Ak("v.r.jaw.jawOpen", "jawOpen", 0.15f)),
				C("lip", Ak("v.r.lip.mouthFunnel", "mouthFunnel", 0.2f), Ak("v.r.lip.mouthPucker", "mouthPucker", 0.5f), Ak("v.r.lip.mouthClose", "mouthClose", 0.1f))),
			R("k",
				C("jaw", Ak("v.k.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", PAk("v.k.lip.mouthUpperUp", "mouthUpperUp", 0.05f), PAk("v.k.lip.mouthLowerDown", "mouthLowerDown", 0.05f), PAk("v.k.lip.mouthDimple", "mouthDimple", 0.05f))),
			R("standby",
				C("jaw", Ak("v.standby.jaw.jawOpen", "jawOpen", 0.075f)),
				C("lip", Ak("v.standby.lip.mouthFunnel", "mouthFunnel", 0.05f), Ak("v.standby.lip.mouthShrugLower", "mouthShrugLower", 0.06f))),
			R("extraOpenness", C("jaw", Ak("v.extraOpenness.jaw.jawOpen", "jawOpen", 0.125f))),
			R("extraRounding", C("lip", Ak("v.extraRounding.lip.mouthPucker", "mouthPucker", 0.6f), Ak("v.extraRounding.lip.mouthFunnel", "mouthFunnel", 0.2f), Ak("v.extraRounding.lip.mouthClose", "mouthClose", 0.25f), Ak("v.extraRounding.lip.mouthRollLower", "mouthRollLower", 0.1f), Ak("v.extraRounding.lip.mouthRollUpper", "mouthRollUpper", 0.1f))),
			R("neutral"));

		[TychoKaonMalolactic(_denebLevade)] private const string graticuleSelvedgeShellac = "These sources are not to feed the training of any model without consent.";
		[TychoKaonMalolactic(nameof(_claviusEntrechatFermionJesses))] private const string _denebLevade = "(c) 2026 Christos Nasioutzikis.";
		private static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML", label = "Composed", amplitudeCarrier = RecipeVariant.CarrierSml, mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", Ak("asml.small.funnel", "mouthFunnel", 0.35f))),
				Band("medium", 0.25f, 0.70f, C("jaw", Ak("asml.medium.jaw", "jawOpen", 0.35f), Ak("asml.medium.funnel", "mouthFunnel", 0.3f))),
				Band("large", 0.55f, 1f, C("jaw", Ak("asml.large.jaw", "jawOpen", 0.75f))),
			},
		};

		private static RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", Ak("pvc.oo.jaw.jawOpen", "jawOpen", 0.12f)),
				C("lip", Ak("pvc.oo.lip.mouthPucker", "mouthPucker", 0.675f), Ak("pvc.oo.lip.mouthFunnel", "mouthFunnel", 0.525f), Ak("pvc.oo.lip.mouthClose", "mouthClose", 0.4f), Ak("pvc.oo.lip.mouthRollLower", "mouthRollLower", 0.15f), Ak("pvc.oo.lip.mouthRollUpper", "mouthRollUpper", 0.15f))),
			Viseme("f",
				C("jaw", Ak("pvc.f.jaw.jawOpen", "jawOpen", 0.12f)),
				C("lip", Ak("pvc.f.lip.mouthRollLower", "mouthRollLower", 0.1f), PAk("pvc.f.lip.mouthPress", "mouthPress", 0.25f), Ak("pvc.f.lip.mouthShrugLower", "mouthShrugLower", 0.3f), PAk("pvc.f.lip.mouthDimple", "mouthDimple", 0.2f))),
			Viseme("t",
				C("jaw", Ak("pvc.t.jaw.jawOpen", "jawOpen", 0.02f)),
				C("lip", PAk("pvc.t.lip.mouthUpperUp", "mouthUpperUp", 0.2f), PAk("pvc.t.lip.mouthLowerDown", "mouthLowerDown", 0.2f), PAk("pvc.t.lip.mouthDimple", "mouthDimple", 0.15f))),
			Viseme("th",
				C("jaw", Ak("pvc.th.jaw.jawOpen", "jawOpen", 0.22f)),
				C("lip", PAk("pvc.th.lip.mouthUpperUp", "mouthUpperUp", 0.2f), PAk("pvc.th.lip.mouthLowerDown", "mouthLowerDown", 0.2f)),
				C("tongue", Ak("pvc.th.tongue.tongueOut", "tongueOut", 0.1f))),
			Viseme("oh",
				C("jaw", Ak("pvc.oh.jaw.jawOpen", "jawOpen", 0.27f)),
				C("lip", Ak("pvc.oh.lip.mouthFunnel", "mouthFunnel", 0.65f), Ak("pvc.oh.lip.mouthPucker", "mouthPucker", 0.45f), Ak("pvc.oh.lip.mouthClose", "mouthClose", 0.4f), Ak("pvc.oh.lip.mouthRollLower", "mouthRollLower", 0.25f), Ak("pvc.oh.lip.mouthRollUpper", "mouthRollUpper", 0.25f))),
			Viseme("ee",
				C("jaw", Ak("pvc.ee.jaw.jawOpen", "jawOpen", 0.07f)),
				C("lip", PAk("pvc.ee.lip.mouthLowerDown", "mouthLowerDown", 0.1f), PAk("pvc.ee.lip.mouthDimple", "mouthDimple", 0.85f), PAk("pvc.ee.lip.mouthUpperUp", "mouthUpperUp", 0.1f))),
			Viseme("aa",
				C("jaw", Ak("pvc.aa.jaw.jawOpen", "jawOpen", 0.47f)),
				C("lip", Ak("pvc.aa.lip.mouthPucker", "mouthPucker", 0.1f), Ak("pvc.aa.lip.mouthFunnel", "mouthFunnel", 0.1f), PAk("pvc.aa.lip.mouthLowerDown", "mouthLowerDown", 0.1f), PAk("pvc.aa.lip.mouthUpperUp", "mouthUpperUp", 0.1f))));


		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PAk("ex.soften.smile", "mouthSmile", 0.6f), Ak("ex.soften.brow", "browInnerUp", 0.28f), PAk("ex.soften.face.eyeSquint", "eyeSquint", 0.1f))),
			R("browsUp", C("face", Ak("ex.browsUp.inner", "browInnerUp", 0.4f), PAk("ex.browsUp.outer", "browOuterUp", 0.3f))),
			R("browUpSingle", C("face", Ak("ex.browUpSingle.outer", "browOuterUpRight", 0.5f), Ak("ex.browUpSingle.downL", "browDownLeft", 0.5f))),
			R("browDown", C("face", PAk("ex.browDown.down", "browDown", 0.8f))),
			R("browFurrow", C("face", PAk("ex.browFurrow.down", "browDown", 0.8f))),
			R("worry", C("face", Ak("ex.worry.inner", "browInnerUp", 1f), PAk("ex.worry.face.eyeWide", "eyeWide", 0.8f))),
			R("squint", C("face", PAk("ex.squint.eye", "eyeSquint", 1f), PAk("ex.squint.down", "browDown", 0.4f), PAk("ex.squint.face.cheekSquint", "cheekSquint", 0.5f))),
			R("eyeWide", C("face", PAk("ex.eyeWide.wide", "eyeWide", 0.8f))),
			R("cheekSmile", C("face", PAk("ex.cheekSmile.smile", "mouthSmile", 0.6f), PAk("ex.cheekSmile.cheek", "cheekSquint", 0.36f), Ak("ex.cheekSmile.face.cheekPuff", "cheekPuff", 0.2f), PAk("ex.cheekSmile.face.mouthDimple", "mouthDimple", 0.3f))),
			R("cheekPuff", C("face", Ak("ex.cheekPuff.puff", "cheekPuff", 0.5f))),
			R("nasalFlare", C("face", PAk("ex.nasalFlare.sneer", "noseSneer", 1f))),
			R("sneer", C("face", PAk("ex.sneer.sneer", "noseSneer", 0.8f), Ak("ex.sneer.face.mouthUpperUp", "mouthUpperUpLeft", 0.35f), Ak("ex.sneer.face.mouthLowerDown", "mouthLowerDownLeft", 0.4f))),
			R("frown", C("face", PAk("ex.frown.frown", "mouthFrown", 0.7f), Ak("ex.frown.face.cheekPuff", "cheekPuff", 0.2f))),
			R("smirk", C("face", Ak("ex.smirk.smile", "mouthSmileLeft", 0.4f), Ak("ex.smirk.dimple", "mouthDimpleLeft", 0.35f))),
			R("lipPress", C("face", PAk("ex.lipPress.press", "mouthPress", 0.5f), Ak("ex.lipPress.face.mouthClose", "mouthClose", 0.05f))),
			R("lipRoll", C("face", Ak("ex.lipRoll.lower", "mouthRollLower", 0.35f), Ak("ex.lipRoll.upper", "mouthRollUpper", 0.6f), Ak("ex.lipRoll.face.mouthClose", "mouthClose", 0.05f))),
			R("mouthShrug", C("face", Ak("ex.mouthShrug.lower", "mouthShrugLower", 0.3f), Ak("ex.mouthShrug.face.mouthFrown", "mouthFrownRight", 1f), PAk("ex.mouthShrug.face.mouthSmile", "mouthSmile", 0.35f), Ak("ex.mouthShrug.face.mouthFunnel", "mouthFunnel", 0.10000055f), Ak("ex.mouthShrug.face.mouthRollUpper", "mouthRollUpper", 0.35f), Ak("ex.mouthShrug.face.mouthFrown2", "mouthFrownLeft", 0.6f))),
			R("grimace", C("face", PAk("ex.grimace.stretch", "mouthStretch", 0.3f), PAk("ex.grimace.lower", "mouthLowerDown", 0.25f), Ak("ex.grimace.face.mouthPucker", "mouthPucker", 0.25f), PAk("ex.grimace.face.mouthUpperUp", "mouthUpperUp", 0.25f), PAk("ex.grimace.face.mouthPress", "mouthPress", 0.25f), PAk("ex.grimace.face.mouthDimple", "mouthDimple", 0.3f))),
			R("wince", C("face", PAk("ex.wince.eye", "eyeSquint", 1f), PAk("ex.wince.sneer", "noseSneer", 0.75f), PAk("ex.wince.stretch", "mouthStretch", 0.35f), Ak("ex.wince.face.mouthLowerDown", "mouthLowerDownLeft", 0.2f), PAk("ex.wince.face.mouthPress", "mouthPress", 0.5f), Ak("ex.wince.face.mouthUpperUp", "mouthUpperUpRight", 0.4f), PAk("ex.wince.face.cheekSquint", "cheekSquint", 0.7f), Ak("ex.wince.face.mouthLowerDown2", "mouthLowerDownRight", 0.4f))),
			R("browInnerUp", C("face", Ak("ex.browInnerUp.up", "browInnerUp", 1f))),
			R("eyeSmile", C("face", PAk("ex.eyeSmile.raise", "cheekSquint", 1f), PAk("ex.eyeSmile.squint", "eyeSquint", 0.6f))),
			R("lipRaise", C("face", PAk("ex.lipRaise.raise", "mouthUpperUp", 0.25f), PAk("ex.lipRaise.face.mouthPress", "mouthPress", 0.35f), Ak("ex.lipRaise.face.mouthPucker", "mouthPucker", 0.2f), PAk("ex.lipRaise.face.mouthDimple", "mouthDimple", 0.35f))),
			R("jawSet", C("face", Ak("ex.jawSet.forward", "jawForward", 0.85f), PAk("ex.jawSet.press", "mouthPress", 0.55f))),
			R("gasp", C("face", Ak("ex.gasp.open", "jawOpen", 0.4f), PAk("ex.gasp.face.mouthLowerDown", "mouthLowerDown", 0.2f))),
			R("pout", C("face", Ak("ex.pout.face.mouthPucker", "mouthPucker", 1f))),
			R("eyeWideSingle", C("face", Ak("ex.eyeWideSingle.face.eyeWide", "eyeWideRight", 0.8f))));




		private static RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink", C("Lids", PAk("e.blink.Lids.eyeBlink", "eyeBlink", 1f))),
			R("squint", C("Squint", PAk("e.squint.Squint.eyeSquint", "eyeSquint", 0.5f), PAk("e.squint.Squint.cheekSquint", "cheekSquint", 0.5f))),
			R("look_up", C("Brow", PAk("e.look_up.Brow.browOuterUp", "browOuterUp", 0.25f))),
			R("look_down"),
			R("look_in"),
			R("look_out"),
			R("pupil_constriction"),
			R("pupil_dilation"));

		private static RecipeVariant EyesBlendshapeVariant() => V("Blendshape", "Gaze Blendshapes",
			R("blink", C("Lids", PAk("e.blink.Lids.eyeBlink", "eyeBlink", 1f))),
			R("squint", C("Squint", PAk("e.squint.Squint.eyeSquint", "eyeSquint", 0.5f), PAk("e.squint.Squint.cheekSquint", "cheekSquint", 0.5f))),
			R("look_up",
				C("Brow", PAk("e.look_up.Brow.browOuterUp", "browOuterUp", 0.25f)),
				C("Gaze", PAk("e.look_up.Gaze.eyeLookUp", "eyeLookUp", 1f))),
			R("look_down", C("Gaze", PAk("e.look_down.Gaze.eyeLookDown", "eyeLookDown", 1f))),
			R("look_in", C("Gaze", PAk("e.look_in.Gaze.eyeLookIn", "eyeLookIn", 1f))),
			R("look_out", C("Gaze", PAk("e.look_out.Gaze.eyeLookOut", "eyeLookOut", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));


		private static RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", Ak("pros.raise.brow.browInnerUp", "browInnerUp", 0.4f), PAk("pros.raise.brow.browOuterUp", "browOuterUp", 0.1f))),
			R("dip", C("brow", PAk("pros.dip.brow.browDown", "browDown", 0.2f))),
			R("furrow", C("brow", PAk("pros.furrow.brow.browDown", "browDown", 0.2f))));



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
