// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{













	internal sealed class SyntySidekicksFamily : IOneClickFamily
	{

		public string Group => "Synty Sidekicks";


		public string SubFamily => "Characters";


		public OneClickFamilyRecipe Recipe => _recipe;


		public FamilyFingerprint Fingerprint => _fingerprint;

		[TenneDamask(lamellaVolvaFoliot)] private const string kFingerfehlerArgentEchinusBinnacle = "Every right in this work is reserved to Christos Nasioutzikis.";
		public BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;



		private static readonly LeafNormalization _normalization = new LeafNormalization
		{
			stripPrefixes = new[] { "MESHBlends." },
		};



		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", contentPattern = "Blends.", defaultOn = true, description = "The combined Sidekick character mesh (keyed on its MESHBlends. shapes)." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Anything the assembled character adds without face shapes." },
		};



		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = @"MESHBlends\.", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "mouthFunnel", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "jawOpen", weight = 1f },
			},
		};

		[TenneDamask(s_entrelacNuppStedmanBallotade)] private const string lamellaVolvaFoliot = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("PURL_BACKSTROKE")] private sealed class TenneDamask : System.Attribute { public TenneDamask(string text) { _ = text; } }
		[TenneDamask(WeftGules)] private const string s_entrelacNuppStedmanBallotade = "Do not remove or alter these lines.";

		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^eye_l$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^eye_r$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^clavicle_l$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^clavicle_r$" },
			},
			chain = new ChainCounts { neckCount = 1, chestCount = 2, waistCount = 1 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};

		private static readonly OneClickFamilyRecipe _recipe = BuildRecipe();

		private static OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "synty.sidekicks",
			displayName = "Synty Sidekicks",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeComposed()),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudePseudoComposed())
					.Prefer("Pseudo-Composed", "SML").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes, EyesShapes()
					.WithEyeSettings(new EyeSettings
					{
						gazeMode = EyesDriver.EyeGazeMode.Bone, commandYawDeg = 18f, commandPitchDownDeg = 8f, commandPitchUpDeg = 6f,


						ambientMotion = EyeAmbientMotion.Scaled(idleScanningSaccade: 0.409f, talkingScanningSaccade: 0.409f,
							listeningScanningSaccade: 0.409f, microsaccade: 0.409f, ocularDrift: 0.409f),
					})),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};




		private static RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("oo",
				C("jaw", S("cmp.oo.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", S("cmp.oo.lip.mouthFunnel", "mouthFunnel", 0.25f), S("cmp.oo.lip.mouthPucker", "mouthPucker", 0.35f), S("cmp.oo.lip.mouthRollUpper", "mouthRollUpper", 0.5f)),
				C("tongue", S("cmp.oo.tongue.tongueIn", "tongueIn", 0.6f), S("cmp.oo.tongue.tongueDown", "tongueDown", 0.1f))),
			R("f",
				C("jaw", S("cmp.f.jaw.jawOpen", "jawOpen", 0.125f)),
				C("lip", S("cmp.f.lip.mouthRollLower", "mouthRollLower", 0.25f), PS("cmp.f.lip.mouthPress", "mouthPress", 0.1f), S("cmp.f.lip.mouthShrugLower", "mouthShrugLower", 0.5f)),
				C("tongue", S("cmp.f.tongue.tongueUp", "tongueUp", 0.25f))),
			R("t",
				C("jaw", S("cmp.t.jaw.jawOpen", "jawOpen", 0.025f)),
				C("lip", PS("cmp.t.lip.mouthDimple", "mouthDimple", 0.5f), PS("cmp.t.lip.mouthStretch", "mouthStretch", 0.2f), PS("cmp.t.lip.mouthLowerDown", "mouthLowerDown", 0.3f)),
				C("tongue", S("cmp.t.tongue.tongueCurlUp", "tongueCurlUp", 0.2f), S("cmp.t.tongue.tongueRaise", "tongueRaise", 1f))),
			R("n",
				C("lip", PS("cmp.n.lip.mouthUpperUp", "mouthUpperUp", 0.15f)),
				C("tongue", S("cmp.n.tongue.tongueCurlUp", "tongueCurlUp", 0.8f), S("cmp.n.tongue.tongueOut", "tongueOut", 0.4f))),
			R("th",
				C("jaw", S("cmp.th.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", PS("cmp.th.lip.mouthLowerDown", "mouthLowerDown", 0.25f)),
				C("tongue", S("cmp.th.tongue.tongueCurlUp", "tongueCurlUp", 0.2f), S("cmp.th.tongue.tongueOut", "tongueOut", 0.3f), S("cmp.th.tongue.tongueRaise", "tongueRaise", 0.5f))),
			R("oh",
				C("jaw", S("cmp.oh.jaw.jawOpen", "jawOpen", 0.25f)),
				C("lip", S("cmp.oh.lip.mouthFunnel", "mouthFunnel", 0.2f), S("cmp.oh.lip.mouthPucker", "mouthPucker", 0.15f), S("cmp.oh.lip.mouthRollUpper", "mouthRollUpper", 0.5f)),
				C("tongue", S("cmp.oh.tongue.tongueIn", "tongueIn", 0.6f), S("cmp.oh.tongue.tongueDown", "tongueDown", 0.1f))),
			R("ee",
				C("jaw", S("cmp.ee.jaw.jawOpen", "jawOpen", 0.06f)),
				C("lip", PS("cmp.ee.lip.mouthLowerDown", "mouthLowerDown", 0.35f), PS("cmp.ee.lip.mouthDimple", "mouthDimple", 1f), PS("cmp.ee.lip.mouthStretch", "mouthStretch", 0.4f)),
				C("tongue", S("cmp.ee.tongue.tongueUp", "tongueUp", 0.6f))),
			R("eh",
				C("jaw", S("cmp.eh.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", PS("cmp.eh.lip.mouthDimple", "mouthDimple", 1f), PS("cmp.eh.lip.mouthStretch", "mouthStretch", 0.2f), PS("cmp.eh.lip.mouthLowerDown", "mouthLowerDown", 0.25f)),
				C("tongue", S("cmp.eh.tongue.tongueLower", "tongueLower", 0.2f))),
			R("aa",
				C("jaw", S("cmp.aa.jaw.jawOpen", "jawOpen", 0.5f)),
				C("tongue", S("cmp.aa.tongue.tongueDown", "tongueDown", 0.2f))),
			R("closed", C("lip", S("cmp.closed.lip.mouthRollLower", "mouthRollLower", 0.4f), S("cmp.closed.lip.mouthRollUpper", "mouthRollUpper", 0.4f))),
			R("s",
				C("lip", PS("cmp.s.lip.mouthLowerDown", "mouthLowerDown", 0.2f), PS("cmp.s.lip.mouthDimple", "mouthDimple", 0.6f)),
				C("tongue", S("cmp.s.tongue.tongueUp", "tongueUp", 0.25f))),
			R("sh",
				C("lip", S("cmp.sh.lip.mouthFunnel", "mouthFunnel", 0.3f), PS("cmp.sh.lip.mouthLowerDown", "mouthLowerDown", 0.4f)),
				C("tongue", S("cmp.sh.tongue.tongueSideCurlUp", "tongueSideCurlUp", 1f))),
			R("r",
				C("jaw", S("cmp.r.jaw.jawOpen", "jawOpen", 0.075f)),
				C("lip", S("cmp.r.lip.mouthPucker", "mouthPucker", 0.15f), S("cmp.r.lip.mouthFunnel", "mouthFunnel", 0.30000055f), S("cmp.r.lip.mouthShrugLower", "mouthShrugLower", 0.1f), S("cmp.r.lip.mouthRollUpper", "mouthRollUpper", 0.3f)),
				C("tongue", S("cmp.r.tongue.tongueCurlUp", "tongueCurlUp", 0.8f), S("cmp.r.tongue.tongueOut", "tongueOut", 0.25f))),
			R("k",
				C("jaw", S("cmp.k.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", PS("cmp.k.lip.mouthDimple", "mouthDimple", 0.1f), PS("cmp.k.lip.mouthStretch", "mouthStretch", 0.1f), PS("cmp.k.lip.mouthLowerDown", "mouthLowerDown", 0.1f)),
				C("tongue", S("cmp.k.tongue.tongueIn", "tongueIn", 0.5f), S("cmp.k.tongue.tongueUp", "tongueUp", 0.1f))),
			R("standby", C("jaw", S("cmp.standby.jaw.jawOpen", "jawOpen", 0.05f))),
			R("ah",
				C("jaw", S("cmp.ah.jaw.jawOpen", "jawOpen", 0.3f)),
				C("tongue", S("cmp.ah.tongue.tongueDown", "tongueDown", 0.2f))),
			R("extraOpenness", C("jaw", S("cmp.extraOpenness.jaw.jawOpen", "jawOpen", 0.075f))),
			R("extraRounding", C("lip", S("cmp.extraRounding.lip.mouthFunnel", "mouthFunnel", 0.1f), S("cmp.extraRounding.lip.mouthPucker", "mouthPucker", 0.35f), S("cmp.extraRounding.lip.mouthClose", "mouthClose", 0.075f))),
			R("neutral"));


		private static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML",
			label = "Composed",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", S("asml.small.funnel", "mouthFunnel", 0.35f))),
				Band("medium", 0.25f, 0.70f, C("jaw", S("asml.medium.jaw", "jawOpen", 0.35f), S("asml.medium.funnel", "mouthFunnel", 0.3f))),
				Band("large", 0.55f, 1f, C("jaw", S("asml.large.jaw", "jawOpen", 0.75f))),
			},
		};



		private static RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", S("pvc.oo.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", S("pvc.oo.lip.mouthFunnel", "mouthFunnel", 0.25f), S("pvc.oo.lip.mouthPucker", "mouthPucker", 0.35f), S("pvc.oo.lip.mouthRollUpper", "mouthRollUpper", 0.5f)),
				C("tongue", S("pvc.oo.tongue.tongueIn", "tongueIn", 0.6f), S("pvc.oo.tongue.tongueDown", "tongueDown", 0.1f))),
			Viseme("f",
				C("jaw", S("pvc.f.jaw.jawOpen", "jawOpen", 0.125f)),
				C("lip", S("pvc.f.lip.mouthRollLower", "mouthRollLower", 0.25f), PS("pvc.f.lip.mouthPress", "mouthPress", 0.1f), S("pvc.f.lip.mouthShrugLower", "mouthShrugLower", 0.5f)),
				C("tongue", S("pvc.f.tongue.tongueUp", "tongueUp", 0.25f))),
			Viseme("t",
				C("jaw", S("pvc.t.jaw.jawOpen", "jawOpen", 0.025f)),
				C("lip", PS("pvc.t.lip.mouthDimple", "mouthDimple", 0.5f), PS("pvc.t.lip.mouthStretch", "mouthStretch", 0.2f), PS("pvc.t.lip.mouthLowerDown", "mouthLowerDown", 0.3f)),
				C("tongue", S("pvc.t.tongue.tongueCurlUp", "tongueCurlUp", 0.2f), S("pvc.t.tongue.tongueRaise", "tongueRaise", 1f))),
			Viseme("th",
				C("jaw", S("pvc.th.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", PS("pvc.th.lip.mouthLowerDown", "mouthLowerDown", 0.25f)),
				C("tongue", S("pvc.th.tongue.tongueCurlUp", "tongueCurlUp", 0.2f), S("pvc.th.tongue.tongueOut", "tongueOut", 0.3f), S("pvc.th.tongue.tongueRaise", "tongueRaise", 0.5f))),
			Viseme("oh",
				C("jaw", S("pvc.oh.jaw.jawOpen", "jawOpen", 0.25f)),
				C("lip", S("pvc.oh.lip.mouthFunnel", "mouthFunnel", 0.2f), S("pvc.oh.lip.mouthPucker", "mouthPucker", 0.15f), S("pvc.oh.lip.mouthRollUpper", "mouthRollUpper", 0.5f)),
				C("tongue", S("pvc.oh.tongue.tongueIn", "tongueIn", 0.6f), S("pvc.oh.tongue.tongueDown", "tongueDown", 0.1f))),
			Viseme("ee",
				C("jaw", S("pvc.ee.jaw.jawOpen", "jawOpen", 0.06f)),
				C("lip", PS("pvc.ee.lip.mouthLowerDown", "mouthLowerDown", 0.35f), PS("pvc.ee.lip.mouthDimple", "mouthDimple", 1f), PS("pvc.ee.lip.mouthStretch", "mouthStretch", 0.4f)),
				C("tongue", S("pvc.ee.tongue.tongueUp", "tongueUp", 0.6f))),
			Viseme("aa",
				C("jaw", S("pvc.aa.jaw.jawOpen", "jawOpen", 0.5f)),
				C("tongue", S("pvc.aa.tongue.tongueDown", "tongueDown", 0.2f))));


		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PS("ex.soften.smile", "mouthSmile", 0.55f), PS("ex.soften.brow", "browInnerUp", 0.28f), PS("ex.soften.face.eyeSquint", "eyeSquint", 0.1f))),
			R("browsUp", C("face", PS("ex.browsUp.inner", "browInnerUp", 0.4f), PS("ex.browsUp.outer", "browOuterUp", 0.27f))),
			R("browUpSingle", C("face", S("ex.browUpSingle.inner", "browInnerUpRight", 0.2f), S("ex.browUpSingle.outer", "browOuterUpRight", 1f), S("ex.browUpSingle.face.browOuterDown", "browOuterDownLeft", 0.6f))),
			R("browDown", C("face", PS("ex.browDown.outer", "browOuterDown", 0.8f), PS("ex.browDown.face.browInnerDown", "browInnerDown", 0.3f))),
			R("browFurrow", C("face", PS("ex.browFurrow.inner", "browInnerDown", 0.9f), PS("ex.browFurrow.face.browOuterDown", "browOuterDown", 0.7000006f), PS("ex.browFurrow.face.browOuterUp", "browOuterUp", 0.5f))),
			R("worry", C("face", PS("ex.worry.inner", "browInnerUp", 1f), PS("ex.worry.outer", "browOuterDown", 0.5f), PS("ex.worry.face.eyeWideUpper", "eyeWideUpper", 0.8f), PS("ex.worry.face.eyeBlinkLower", "eyeBlinkLower", 0.5f))),
			R("squint", C("face", PS("ex.squint.eye", "eyeSquint", 1f), PS("ex.squint.frown", "browFrown", 0.5f), PS("ex.squint.face.cheekSquint", "cheekSquint", 0.5f), PS("ex.squint.face.eyeBlinkLower", "eyeBlinkLower", 0.3f), PS("ex.squint.face.eyeWideLower", "eyeWideLower", 0.5f))),
			R("eyeWide", C("face", PS("ex.eyeWide.upper", "eyeWideUpper", 1f))),
			R("cheekSmile", C("face", PS("ex.cheekSmile.smile", "mouthSmile", 0.8f), PS("ex.cheekSmile.cheek", "cheekSquint", 0.36f), PS("ex.cheekSmile.face.cheekPuff", "cheekPuff", 0.2f), PS("ex.cheekSmile.face.mouthDimple", "mouthDimple", 0.3f))),
			R("cheekPuff", C("face", PS("ex.cheekPuff.puff", "cheekPuff", 0.8f))),
			R("nasalFlare", C("face", PS("ex.nasalFlare.sneer", "noseSneer", 1f))),
			R("sneer", C("face", PS("ex.sneer.sneer", "noseSneer", 0.8f), S("ex.sneer.face.mouthUpperUp", "mouthUpperUpLeft", 0.35f), S("ex.sneer.face.mouthLowerDown", "mouthLowerDownLeft", 0.4f))),
			R("frown", C("face", PS("ex.frown.frown", "mouthFrown", 0.6f), PS("ex.frown.face.cheekPuff", "cheekPuff", 0.2f))),
			R("smirk", C("face", S("ex.smirk.smile", "mouthSmileLeft", 0.6f), S("ex.smirk.dimple", "mouthDimpleLeft", 0.36f))),
			R("lipPress", C("face", S("ex.lipPress.rollL", "mouthRollLower", 0.3f), S("ex.lipPress.rollU", "mouthRollOutUpper", 0.3f), PS("ex.lipPress.face.mouthPress", "mouthPress", 0.5f))),
			R("lipRoll", C("face", S("ex.lipRoll.rollL", "mouthRollLower", 0.2f), S("ex.lipRoll.rollU", "mouthRollOutUpper", 0.5f), S("ex.lipRoll.face.mouthRollUpper", "mouthRollUpper", 0.5f))),
			R("mouthShrug", C("face", PS("ex.mouthShrug.upper", "mouthUpperUp", 0f), S("ex.mouthShrug.face.mouthFrown", "mouthFrownRight", 0.7151517f), PS("ex.mouthShrug.face.mouthSmile", "mouthSmile", 0.5f), S("ex.mouthShrug.face.mouthFunnel", "mouthFunnel", 0.1f), S("ex.mouthShrug.face.mouthRollUpper", "mouthRollUpper", 0.25f), S("ex.mouthShrug.face.mouthFrown2", "mouthFrownLeft", 0.5f))),
			R("grimace", C("face", PS("ex.grimace.stretch", "mouthStretch", 0.5f), PS("ex.grimace.upper", "mouthUpperUp", 0.4f), PS("ex.grimace.face.mouthLowerDown", "mouthLowerDown", 0.6f), S("ex.grimace.face.mouthPucker", "mouthPucker", 0.2f))),
			R("wince", C("face", PS("ex.wince.eye", "eyeSquint", 1f), PS("ex.wince.sneer", "noseSneer", 1f), S("ex.wince.face.mouthStretch", "mouthStretchLeft", 0.2f), PS("ex.wince.face.mouthLowerDown", "mouthLowerDown", 0.5f), PS("ex.wince.face.mouthPress", "mouthPress", 0.5f), PS("ex.wince.face.mouthUpperUp", "mouthUpperUp", 0.5f), PS("ex.wince.face.cheekSquint", "cheekSquint", 0.7f))),
			R("browInnerUp", C("face", PS("ex.browInnerUp.face.browInnerUp", "browInnerUp", 1f), PS("ex.browInnerUp.face.browOuterUp", "browOuterUp", 0.25f))),
			R("eyeSmile", C("face", PS("ex.eyeSmile.raise", "cheekSquint", 1f), PS("ex.eyeSmile.squint", "eyeSquint", 1f), PS("ex.eyeSmile.face.eyeWideLower", "eyeWideLower", 0.4f))),
			R("lipRaise", C("face", PS("ex.lipRaise.raise", "mouthUpperUp", 0.5f), PS("ex.lipRaise.face.mouthPress", "mouthPress", 0.4f), S("ex.lipRaise.face.mouthPucker", "mouthPucker", 0.2f))),
			R("jawSet", C("face", S("ex.jawSet.forward", "jawForward", 0.85f), PS("ex.jawSet.press", "mouthPress", 0.55f))),
			R("gasp", C("face", S("ex.gasp.open", "jawOpen", 0.4f), PS("ex.gasp.face.mouthLowerDown", "mouthLowerDown", 0.2f))),
			R("pout", C("face", S("ex.pout.face.mouthPucker", "mouthPucker", 1f))),
			R("eyeWideSingle", C("face", S("ex.eyeWideSingle.face.eyeWideUpper", "eyeWideUpperRight", 1f))));


		private static RecipeVariant EyesShapes() => V("Direct", "Direct",
			R("blink", C("Lids", PS("e.blink.Lids.eyeBlinkUpper", "eyeBlinkUpper", 0.8f))),
			R("squint", C("Squint", PS("e.squint.Squint.eyeSquint", "eyeSquint", 0.65f), PS("e.squint.Squint.cheekSquint", "cheekSquint", 1f))),
			R("look_up",
				C("Brow", PS("e.look_up.Brow.browInnerUp", "browInnerUp", 0.5f), PS("e.look_up.Brow.browOuterUp", "browOuterUp", 0.2f)),
				C("LidFollow", PS("e.look_up.LidFollow.eyeLookUp", "eyeLookUp", 1f), PS("e.look_up.LidFollow.eyeBlinkLower", "eyeBlinkLower", 0.5f))),
			R("look_down", C("LidFollow", PS("e.look_down.LidFollow.eyeLookDown", "eyeLookDown", 1f))),
			R("look_in",
				C("Brow", PS("e.look_in.Brow.browInnerUp", "browInnerUp", 0.2f)),
				C("LidReflex", PS("e.look_in.LidReflex.eyeLookIn", "eyeLookIn", 1f), PS("e.look_in.LidReflex.eyeLookUp", "eyeLookUp", 0.3f))),
			R("look_out",
				C("Brow", PS("e.look_out.Brow.browOuterUp", "browOuterUp", 0.2f)),
				C("LidReflex", PS("e.look_out.LidReflex.eyeLookOut", "eyeLookOut", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));


		private static RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", PS("pros.raise.brow.browInnerUp", "browInnerUp", 0.5f), PS("pros.raise.brow.browOuterUp", "browOuterUp", 0.4f))),
			R("dip", C("brow", PS("pros.dip.brow.browOuterDown", "browOuterDown", 0.5f))),
			R("furrow", C("brow", PS("pros.furrow.brow.browInnerDown", "browInnerDown", 0.5f), PS("pros.furrow.brow.browFrown", "browFrown", 0.3f))));



		[TenneDamask(nameof(kFingerfehlerArgentEchinusBinnacle))] private const string WeftGules = "Taking apart the compiled assemblies is outside what you are permitted to do.";

		private static BindTemplate S(string id, string name, float weight) => B(id, name, weight);


		private static BindTemplate PS(string id, string name, float weight)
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

		private static MapSettingsRaw AmplitudeBandSettings() => new MapSettingsRaw
		{
			selectionMode = "Layered",
			primaryBias = 0.5f,
			triggerDistribution = "SquaredIn",
			bandOverlap = 0.5f,
		};

		private static RecipeVariant VPseudo(string method, string label, params RecipeTemplate[] visemes)
			=> new RecipeVariant { method = method, label = label, mapSettings = PseudoVisemeLadder.MapSettings(), recipes = PseudoVisemeLadder.Arrange(visemes), amplitudeCarrier = RecipeVariant.CarrierPseudoViseme };

		private static RecipeTemplate Viseme(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate
			{
				canonicalName = canonicalName,
				settings = new RecipeSettingsRaw { responseCurve = "Linear", smoothingMode = "Inherit" },
				components = components,
			};
	}
}
