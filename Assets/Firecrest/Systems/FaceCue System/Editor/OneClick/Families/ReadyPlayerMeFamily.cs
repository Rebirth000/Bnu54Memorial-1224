// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{

















	internal sealed class ReadyPlayerMeFamily : IOneClickFamily
	{

		public string Group => "Ready Player Me";


		public string SubFamily => "Avatars";


		public OneClickFamilyRecipe Recipe => _recipe;

		[EbaucheGlissadeCourbetteMetope(ArcturusCourbetteYamadori)] private const string RemontoireVarietal = "Written by Christos Nasioutzikis, who holds every right in it.";
		public FamilyFingerprint Fingerprint => _fingerprint;


		public BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;



		private static readonly LeafNormalization _normalization = new LeafNormalization();





		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "head", pattern = "^(Wolf3D_Head|Wolf3D_Avatar)$", defaultOn = true, description = "Face skin, the primary morph carrier." },
			new RendererGroupRaw { id = "teeth", pattern = "^Wolf3D_Teeth$", defaultOn = true, description = "Teeth. Carry the replicated morphs so they track the jaw." },
			new RendererGroupRaw { id = "eyes", pattern = "^Eye(Left|Right)$", defaultOn = true, description = "Eye meshes. Carry the replicated morphs so lids track the face." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Body / outfit / hair. No face morphs, so binds skip them." },
		};




		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^viseme_aa$", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^eyesClosed$", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^mouthSmile$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^RightEye$", weight = 1f },
			},
		};


		[EbaucheGlissadeCourbetteMetope(nameof(_remuageFairislePurl))] private const string ArcturusCourbetteYamadori = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("CHENILLE_TERROIR")] private sealed class EbaucheGlissadeCourbetteMetope : System.Attribute { public EbaucheGlissadeCourbetteMetope(string text) { _ = text; } }
		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^Head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^LeftEye$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^RightEye$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^LeftShoulder$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^RightShoulder$" },
			},
			chain = new ChainCounts { neckCount = 1, chestCount = 2, waistCount = 1 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};

		private static readonly OneClickFamilyRecipe _recipe = BuildRecipe();




		private static OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "readyplayerme",
			displayName = "Ready Player Me",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeDirect(), VisemeComposed())
					.Prefer("Composed", "Direct").PreferIfCovered(),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudeSmlDirect(), AmplitudePseudoDirect(), AmplitudePseudoComposed())
					.Prefer("Pseudo-Composed", "Pseudo-Direct", "SML", "SML-Direct").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes,
						EyesBoneVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone, commandYawDeg = 28f, commandPitchDownDeg = 20f, commandPitchUpDeg = 14f, ambientMotion = AmbientMotion() }),

						EyesBlendshapeVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Blendshape, commandYawDeg = 23f, commandPitchDownDeg = 20f, commandPitchUpDeg = 14f, ambientMotion = AmbientMotion() }))
					.Prefer("Bone", "Blendshape"),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};



		private static EyeAmbientMotion AmbientMotion() => EyeAmbientMotion.Scaled(idleScanningSaccade: 0.662f,
			talkingScanningSaccade: 0.662f, listeningScanningSaccade: 0.662f, microsaccade: 0.662f, ocularDrift: 0.662f);




		private static RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("closed", C("lip", Vis("dir.closed.lip.pP", "PP", 0.7f))),
			R("f", C("jaw", Vis("dir.f.jaw.fF", "FF", 1f))),
			R("th", C("lip", Vis("dir.th.lip.tH", "TH", 1f))),
			R("t", C("lip", Vis("dir.t.lip.dD", "DD", 0.4f))),
			R("n", C("lip", Vis("dir.n.lip.nn", "nn", 0.25f))),
			R("s", C("lip", Vis("dir.s.lip.sS", "SS", 0.8f))),
			R("sh", C("lip", Vis("dir.sh.lip.cH", "CH", 0.75f))),
			R("r", C("lip", Vis("dir.r.lip.r", "RR", 0.65f))),
			R("aa", C("jaw", Vis("dir.aa.jaw.aa", "aa", 1f))),
			R("ee", C("jaw", Vis("dir.ee.jaw.i", "I", 0.65f))),
			R("eh", C("jaw", Vis("dir.eh.jaw.e", "E", 0.8f), Vis("dir.eh.jaw.aa", "aa", 0.2f))),
			R("oh", C("jaw", Vis("dir.oh.jaw.u", "U", 0.3f), Vis("dir.oh.jaw.o", "O", 0.5f))),
			R("oo", C("jaw", Vis("dir.oo.jaw.u", "U", 0.9f))),
			R("k", C("lip", Vis("dir.k.lip.kk", "kk", 0.5f))),
			R("standby", C("lip", Vis("dir.standby.lip.u", "U", 0.2f))),
			R("ah", C("jaw", Vis("dir.ah.jaw.aa", "aa", 0.6f))),
			R("extraOpenness", C("jaw", Vis("dir.extraOpenness.jaw.aa", "aa", 0.2f))),
			R("extraRounding", C("jaw", Vis("dir.extraRounding.jaw.u", "U", 0.5f))),
			R("neutral"));


		[EbaucheGlissadeCourbetteMetope(nameof(pileusFouette))] private const string _remuageFairislePurl = "The binaries alongside this code are not to be disassembled.";
		private static RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("closed", C("lip", Ak("cmp.closed.lip.mouthClose", "mouthClose", 0.1f))),
			R("f",
				C("jaw", Ak("cmp.f.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", Ak("cmp.f.lip.mouthRollLower", "mouthRollLower", 1f), Ak("cmp.f.lip.mouthFunnel", "mouthFunnel", 0.1f), PAk("cmp.f.lip.mouthDimple", "mouthDimple", 0.15f), Ak("cmp.f.lip.mouthShrugLower", "mouthShrugLower", 0.05f))),
			R("th",
				C("jaw", Ak("cmp.th.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", PAk("cmp.th.lip.mouthLowerDown", "mouthLowerDown", 0.4f), PAk("cmp.th.lip.mouthUpperUp", "mouthUpperUp", 0.3f))),
			R("t", C("lip", PAk("cmp.t.lip.mouthLowerDown", "mouthLowerDown", 0.5f), PAk("cmp.t.lip.mouthUpperUp", "mouthUpperUp", 0.2f), PAk("cmp.t.lip.mouthDimple", "mouthDimple", 0.15f))),
			R("n",
				C("jaw", PAk("cmp.n.jaw.noseSneer", "noseSneer", 0.2f)),
				C("lip", PAk("cmp.n.lip.mouthLowerDown", "mouthLowerDown", 0.05f), PAk("cmp.n.lip.mouthUpperUp", "mouthUpperUp", 0.2f))),
			R("s", C("lip", PAk("cmp.s.lip.mouthDimple", "mouthDimple", 0.35f), PAk("cmp.s.lip.mouthLowerDown", "mouthLowerDown", 0.5f))),
			R("sh", C("lip", Ak("cmp.sh.lip.mouthFunnel", "mouthFunnel", 0.5f), Ak("cmp.sh.lip.mouthPucker", "mouthPucker", 0.55f), PAk("cmp.sh.lip.mouthLowerDown", "mouthLowerDown", 0.35f), PAk("cmp.sh.lip.mouthUpperUp", "mouthUpperUp", 0.1f))),
			R("r",
				C("lip", Ak("cmp.r.lip.mouthPucker", "mouthPucker", 0.15f), Ak("cmp.r.lip.mouthFunnel", "mouthFunnel", 0.35f)),
				C("tongue", Ak("cmp.r.tongue.tongueOut", "tongueOut", 0.2f))),
			R("aa",
				C("jaw", Ak("cmp.aa.jaw.jawOpen", "jawOpen", 0.5f)),
				C("lip", Ak("cmp.aa.lip.mouthFunnel", "mouthFunnel", 0.15f))),
			R("ee", C("lip", PAk("cmp.ee.lip.mouthLowerDown", "mouthLowerDown", 0.6f), Ak("cmp.ee.lip.mouthShrugUpper", "mouthShrugUpper", 0.1f), PAk("cmp.ee.lip.mouthDimple", "mouthDimple", 0.25f))),
			R("eh",
				C("jaw", Ak("cmp.eh.jaw.jawOpen", "jawOpen", 0.25f)),
				C("lip", PAk("cmp.eh.lip.mouthLowerDown", "mouthLowerDown", 0.3f), Ak("cmp.eh.lip.mouthShrugUpper", "mouthShrugUpper", 0.1f), PAk("cmp.eh.lip.mouthStretch", "mouthStretch", 0.2f))),
			R("oh",
				C("jaw", Ak("cmp.oh.jaw.jawOpen", "jawOpen", 0.25f)),
				C("lip", Ak("cmp.oh.lip.mouthFunnel", "mouthFunnel", 0.4f), Ak("cmp.oh.lip.mouthPucker", "mouthPucker", 0.55f), Ak("cmp.oh.lip.mouthClose", "mouthClose", 0.05f))),
			R("oo",
				C("jaw", Ak("cmp.oo.jaw.jawOpen", "jawOpen", 0.075f)),
				C("lip", Ak("cmp.oo.lip.mouthFunnel", "mouthFunnel", 0.3f), Ak("cmp.oo.lip.mouthPucker", "mouthPucker", 0.8f), Ak("cmp.oo.lip.mouthClose", "mouthClose", 0.1f))),
			R("k",
				C("jaw", Ak("cmp.k.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", PAk("cmp.k.lip.mouthLowerDown", "mouthLowerDown", 0.3f), PAk("cmp.k.lip.mouthUpperUp", "mouthUpperUp", 0.1f)),
				C("tongue", Ak("cmp.k.tongue.tongueOut", "tongueOut", 0.5f))),
			R("standby", C("jaw", Ak("cmp.standby.jaw.mouthOpen", "mouthOpen", 0.2f))),
			R("ah",
				C("jaw", Ak("cmp.ah.jaw.jawOpen", "jawOpen", 0.25f)),
				C("lip", Ak("cmp.ah.lip.mouthFunnel", "mouthFunnel", 0.2f))),
			R("extraOpenness", C("jaw", Ak("cmp.extraOpenness.jaw.jawOpen", "jawOpen", 0.075f))),
			R("extraRounding", C("lip", Ak("cmp.extraRounding.lip.mouthFunnel", "mouthFunnel", 0.1f), Ak("cmp.extraRounding.lip.mouthPucker", "mouthPucker", 0.5f), Ak("cmp.extraRounding.lip.mouthShrugLower", "mouthShrugLower", 0.1f), Ak("cmp.extraRounding.lip.mouthClose", "mouthClose", 0.05f))),
			R("neutral"));


		private static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML",
			label = "Composed",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", Ak("asml.small.funnel", "mouthFunnel", 0.35f))),
				Band("medium", 0.25f, 0.70f, C("jaw", Ak("asml.medium.jaw", "jawOpen", 0.35f), Ak("asml.medium.funnel", "mouthFunnel", 0.3f))),
				Band("large", 0.55f, 1f, C("jaw", Ak("asml.large.jaw", "jawOpen", 0.75f))),
			},
		};


		private static RecipeVariant AmplitudeSmlDirect() => new RecipeVariant
		{
			method = "SML-Direct",
			label = "Direct",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", Vis("asmld.small.aa", "aa", 0.35f))),
				Band("medium", 0.25f, 0.70f, C("jaw", Vis("asmld.medium.aa", "aa", 0.6f))),
				Band("large", 0.55f, 1f, C("jaw", Vis("asmld.large.aa", "aa", 0.9f))),
			},
		};


		private static RecipeVariant AmplitudePseudoDirect() => VPseudo("Pseudo-Direct", "Direct",
			Viseme("oo", C("jaw", Vis("pvd.oo.jaw.u", "U", 1f))),
			Viseme("f", C("jaw", Vis("pvd.f.jaw.fF", "FF", 1f))),
			Viseme("t", C("lip", Vis("pvd.t.lip.nn", "nn", 0.8f))),
			Viseme("th", C("lip", Vis("pvd.th.lip.tH", "TH", 1f))),
			Viseme("oh", C("jaw", Vis("pvd.oh.jaw.u", "U", 1f), Vis("pvd.oh.jaw.o", "O", 0.2f))),
			Viseme("ee", C("jaw", Vis("pvd.ee.jaw.i", "I", 1f))),
			Viseme("aa", C("jaw", Vis("pvd.aa.jaw.aa", "aa", 1f))));


		private static RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", Ak("pvc.oo.jaw.jawOpen", "jawOpen", 0.075f)),
				C("lip", Ak("pvc.oo.lip.mouthFunnel", "mouthFunnel", 0.3f), Ak("pvc.oo.lip.mouthPucker", "mouthPucker", 0.8f), Ak("pvc.oo.lip.mouthClose", "mouthClose", 0.1f))),
			Viseme("f",
				C("jaw", Ak("pvc.f.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", Ak("pvc.f.lip.mouthRollLower", "mouthRollLower", 1f), Ak("pvc.f.lip.mouthFunnel", "mouthFunnel", 0.1f), PAk("pvc.f.lip.mouthDimple", "mouthDimple", 0.15f), Ak("pvc.f.lip.mouthShrugLower", "mouthShrugLower", 0.05f))),
			Viseme("t", C("lip", PAk("pvc.t.lip.mouthLowerDown", "mouthLowerDown", 0.5f), PAk("pvc.t.lip.mouthUpperUp", "mouthUpperUp", 0.2f), PAk("pvc.t.lip.mouthDimple", "mouthDimple", 0.15f))),
			Viseme("th",
				C("jaw", Ak("pvc.th.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", PAk("pvc.th.lip.mouthLowerDown", "mouthLowerDown", 0.4f), PAk("pvc.th.lip.mouthUpperUp", "mouthUpperUp", 0.3f))),
			Viseme("oh",
				C("jaw", Ak("pvc.oh.jaw.jawOpen", "jawOpen", 0.25f)),
				C("lip", Ak("pvc.oh.lip.mouthFunnel", "mouthFunnel", 0.4f), Ak("pvc.oh.lip.mouthPucker", "mouthPucker", 0.55f), Ak("pvc.oh.lip.mouthClose", "mouthClose", 0.05f))),
			Viseme("ee", C("lip", PAk("pvc.ee.lip.mouthLowerDown", "mouthLowerDown", 0.6f), Ak("pvc.ee.lip.mouthShrugUpper", "mouthShrugUpper", 0.1f), PAk("pvc.ee.lip.mouthDimple", "mouthDimple", 0.25f))),
			Viseme("aa",
				C("jaw", Ak("pvc.aa.jaw.jawOpen", "jawOpen", 0.5f)),
				C("lip", Ak("pvc.aa.lip.mouthFunnel", "mouthFunnel", 0.15f))));

		[EbaucheGlissadeCourbetteMetope(nameof(RemontoireVarietal))] private const string pileusFouette = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PAk("ex.soften.smile", "mouthSmile", 0.2f), Ak("ex.soften.brow", "browInnerUp", 0.28f), PAk("ex.soften.face.eyeSquint", "eyeSquint", 0.1f))),
			R("browsUp", C("face", Ak("ex.browsUp.inner", "browInnerUp", 0.6f), PAk("ex.browsUp.outer", "browOuterUp", 0.6f))),
			R("browUpSingle", C("face", Ak("ex.browUpSingle.outer", "browOuterUpRight", 0.8f), Ak("ex.browUpSingle.downL", "browDownLeft", 1f), Ak("ex.browUpSingle.face.browInnerUp", "browInnerUp", 0.25f))),
			R("browDown", C("face", PAk("ex.browDown.down", "browDown", 0.25f))),
			R("browFurrow", C("face", PAk("ex.browFurrow.down", "browDown", 0.9f), Ak("ex.browFurrow.inner", "browInnerUp", 0.1f), PAk("ex.browFurrow.face.browOuterUp", "browOuterUp", 0.6f))),
			R("worry", C("face", Ak("ex.worry.inner", "browInnerUp", 1f), PAk("ex.worry.down", "browDown", 0.4f), PAk("ex.worry.face.eyeWide", "eyeWide", 0.8f))),
			R("squint", C("face", PAk("ex.squint.eye", "eyeSquint", 1f), PAk("ex.squint.down", "browDown", 0.4f), PAk("ex.squint.face.cheekSquint", "cheekSquint", 0.5f), Ak("ex.squint.face.eyesClosed", "eyesClosed", 0.5f))),
			R("eyeWide", C("face", PAk("ex.eyeWide.wide", "eyeWide", 0.9f))),
			R("cheekSmile", C("face", PAk("ex.cheekSmile.smile", "mouthSmile", 0.5f), PAk("ex.cheekSmile.cheek", "cheekSquint", 0.36f), Ak("ex.cheekSmile.face.cheekPuff", "cheekPuff", 0.2f))),
			R("cheekPuff", C("face", Ak("ex.cheekPuff.puff", "cheekPuff", 0.9f))),
			R("nasalFlare", C("face", PAk("ex.nasalFlare.sneer", "noseSneer", 1f))),
			R("sneer", C("face", PAk("ex.sneer.sneer", "noseSneer", 1f), Ak("ex.sneer.face.mouthUpperUp", "mouthUpperUpLeft", 0.6f), Ak("ex.sneer.face.mouthLowerDown", "mouthLowerDownLeft", 0.3f))),
			R("frown", C("face", PAk("ex.frown.frown", "mouthFrown", 0.4f), Ak("ex.frown.face.cheekPuff", "cheekPuff", 0.2f), Ak("ex.frown.face.mouthShrugLower", "mouthShrugLower", 0.7f))),
			R("smirk", C("face", Ak("ex.smirk.smile", "mouthSmileLeft", 0.5f), Ak("ex.smirk.dimple", "mouthDimpleLeft", 0.2f), Ak("ex.smirk.face.mouth", "mouthLeft", 0.3f))),
			R("lipPress", C("face", PAk("ex.lipPress.press", "mouthPress", 0.4f), Ak("ex.lipPress.face.mouthRollLower", "mouthRollLower", 0.6f), Ak("ex.lipPress.face.mouthRollUpper", "mouthRollUpper", 0.1f))),
			R("lipRoll", C("face", Ak("ex.lipRoll.face.mouthRollLower", "mouthRollLower", 0.8f), Ak("ex.lipRoll.face.mouthRollUpper", "mouthRollUpper", 0.2f))),
			R("mouthShrug", C("face", Ak("ex.mouthShrug.upper", "mouthShrugUpper", 0.5f), Ak("ex.mouthShrug.lower", "mouthShrugLower", 1f), Ak("ex.mouthShrug.face.mouthFrown", "mouthFrownRight", 1f), PAk("ex.mouthShrug.face.mouthSmile", "mouthSmile", 0.4f), Ak("ex.mouthShrug.face.mouthFunnel", "mouthFunnel", 0.1f), Ak("ex.mouthShrug.face.mouthRollUpper", "mouthRollUpper", 0.2f), Ak("ex.mouthShrug.face.mouth", "mouthRight", 0.25f))),
			R("grimace", C("face", PAk("ex.grimace.stretch", "mouthStretch", 0.6f), PAk("ex.grimace.lower", "mouthLowerDown", 0.6f), Ak("ex.grimace.face.mouthPucker", "mouthPucker", 0.6f), PAk("ex.grimace.face.mouthUpperUp", "mouthUpperUp", 0.6f))),
			R("wince", C("face", PAk("ex.wince.eye", "eyeSquint", 1f), PAk("ex.wince.sneer", "noseSneer", 0.75f), PAk("ex.wince.stretch", "mouthStretch", 0.7f), PAk("ex.wince.face.mouthPress", "mouthPress", 0.6f), Ak("ex.wince.face.mouthUpperUp", "mouthUpperUpRight", 0.7f), PAk("ex.wince.face.cheekSquint", "cheekSquint", 0.7f), PAk("ex.wince.face.mouthLowerDown", "mouthLowerDown", 0.6f))),
			R("browInnerUp", C("face", Ak("ex.browInnerUp.up", "browInnerUp", 1f))),
			R("eyeSmile", C("face", PAk("ex.eyeSmile.raise", "cheekSquint", 1f), PAk("ex.eyeSmile.squint", "eyeSquint", 1f), Ak("ex.eyeSmile.face.eyesClosed", "eyesClosed", 0.5f))),
			R("lipRaise", C("face", PAk("ex.lipRaise.raise", "mouthUpperUp", 0.8f), PAk("ex.lipRaise.face.mouthPress", "mouthPress", 0.5f), Ak("ex.lipRaise.face.mouthPucker", "mouthPucker", 0.4f), PAk("ex.lipRaise.face.mouthDimple", "mouthDimple", 0.2f))),
			R("jawSet", C("face", Ak("ex.jawSet.forward", "jawForward", 0.85f), PAk("ex.jawSet.press", "mouthPress", 0.55f))),
			R("gasp", C("face", Ak("ex.gasp.open", "jawOpen", 0.4f), PAk("ex.gasp.face.mouthLowerDown", "mouthLowerDown", 0.2f))),
			R("pout", C("face", Ak("ex.pout.face.mouthPucker", "mouthPucker", 1f))),
			R("eyeWideSingle", C("face", Ak("ex.eyeWideSingle.face.eyeWide", "eyeWideRight", 0.9f))));


		private static RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink", C("Lids", PAk("e.blink.Lids.eyeBlink", "eyeBlink", 1f), Ak("e.blink.Lids.eyesClosed", "eyesClosed", 0.2f))),
			R("squint", C("Squint", PAk("e.squint.Squint.eyeSquint", "eyeSquint", 1f), PAk("e.squint.Squint.cheekSquint", "cheekSquint", 1f))),
			R("look_up", C("Brow", PAk("e.look_up.Brow.browOuterUp", "browOuterUp", 0.25f), Ak("e.look_up.Brow.browInnerUp", "browInnerUp", 0.2f))),
			R("look_down"),
			R("look_in"),
			R("look_out", C("Brow", PAk("e.look_out.Brow.browOuterUp", "browOuterUp", 0.2f))),
			R("pupil_constriction"),
			R("pupil_dilation"));


		private static RecipeVariant EyesBlendshapeVariant() => V("Blendshape", "Gaze Blendshapes",
			R("blink", C("Lids", PAk("e.blink.Lids.eyeBlink", "eyeBlink", 1f), Ak("e.blink.Lids.eyesClosed", "eyesClosed", 0.2f))),
			R("squint", C("Squint", PAk("e.squint.Squint.eyeSquint", "eyeSquint", 1f), PAk("e.squint.Squint.cheekSquint", "cheekSquint", 1f))),
			R("look_up",
				C("Brow", PAk("e.look_up.Brow.browOuterUp", "browOuterUp", 0.25f), Ak("e.look_up.Brow.browInnerUp", "browInnerUp", 0.2f)),
				C("Gaze", PAk("e.look_up.Gaze.eyeLookUp", "eyeLookUp", 1f))),
			R("look_down", C("Gaze", PAk("e.look_down.Gaze.eyeLookDown", "eyeLookDown", 1f))),
			R("look_in", C("Gaze", PAk("e.look_in.Gaze.eyeLookIn", "eyeLookIn", 1f))),
			R("look_out",
				C("Brow", PAk("e.look_out.Brow.browOuterUp", "browOuterUp", 0.2f)),
				C("Gaze", PAk("e.look_out.Gaze.eyeLookOut", "eyeLookOut", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));


		private static RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", Ak("pros.raise.brow.browInnerUp", "browInnerUp", 0.5f), PAk("pros.raise.brow.browOuterUp", "browOuterUp", 0.2f))),
			R("dip"),
			R("furrow", C("brow", PAk("pros.furrow.brow.browDown", "browDown", 0.6f), Ak("pros.furrow.brow.browInnerUp", "browInnerUp", 0.3f))));




		private static BindTemplate Vis(string id, string code, float weight) => B(id, "viseme_" + code, weight);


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
