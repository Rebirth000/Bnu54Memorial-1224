// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{














	internal sealed class DazGen81Family : DazFacsFamilyBase
	{

		public override string SubFamily => "Genesis 8.1";


		protected override string FamilyId => "daz8.1";


		protected override string DisplayName => "Daz Genesis 8.1 (FACS)";


		protected override EyeSettings EyeGazeSettings() => new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone, commandYawDeg = 30f, commandPitchDownDeg = 18f, commandPitchUpDeg = 13f };




		private static readonly LeafNormalization _normalization = new LeafNormalization
		{
			stripMeshPrefix = true,
			stripSuffixes = new[] { "_div2" },
			ignoreCase = true,
		};


		public override LeafNormalization Normalization => _normalization;




		[LamellaCadge(kRenversToponymClavius)] private const string kMoyogiFoliotClavius = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("FLAGFALL_PINCURL_FESS")] private sealed class LamellaCadge : System.Attribute { public LamellaCadge(string text) { _ = text; } }
		[LamellaCadge(_leptonMezair)] private const string kRenversToponymClavius = "Keeping this statement in place is a condition of the licence.";


		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", pattern = @"Genesis8_1(Female|Male)?\.Shape", defaultOn = true, description = "Face + body carrier mesh." },
			new RendererGroupRaw { id = "eyes", pattern = "Eyelashes|Tear", defaultOn = true, description = "Eyelash + tear meshes. Driven so they track the lids." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Anything else the export adds. Driven so an unexpected mesh is not silently ignored." },
		};


		public override RendererGroupRaw[] RendererGroups => _rendererGroups;

		[LamellaCadge(nameof(kMuonRemontoire))] private const string _leptonMezair = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "facs_", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "_div2", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "Genesis8_1", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "facs_jnt_", weight = 1f },
			},
		};


		public override FamilyFingerprint Fingerprint => _fingerprint;




		protected override BindTemplate JawBind(string id, float weight) => BJnt(id, "JawOpen", weight);


		protected override BindTemplate BlinkBind(string id, float weight) => PJnt(id, "EyeBlink", weight);


		protected override RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("aa", C("jaw", BCtrl("dir.aa.jaw.vAA", "vAA", 1f), BCtrl("dir.aa.jaw.vEH", "vEH", 1f), BCtrl("dir.aa.jaw.vOW", "vOW", 0.4f))),
			R("oh", C("jaw", BCtrl("dir.oh.jaw.vW", "vW", 0.6f), BCtrl("dir.oh.jaw.vOW", "vOW", 1f))),
			R("oo", C("jaw", BCtrl("dir.oo.jaw.vW", "vW", 1f))),
			R("ee", C("jaw", BCtrl("dir.ee.jaw.vEE", "vEE", 0.4f), BCtrl("dir.ee.jaw.vIY", "vIY", 1f))),
			R("eh", C("jaw", BCtrl("dir.eh.jaw.vEE", "vEE", 1f), BCtrl("dir.eh.jaw.vAA", "vAA", 0.8f))),
			R("f", C("jaw", BCtrl("dir.f.jaw.vF", "vF", 1f))),
			R("th", C("jaw", BCtrl("dir.th.jaw.vTH", "vTH", 0.85f))),
			R("t", C("jaw", BCtrl("dir.t.jaw.vT", "vT", 1f), BCtrl("dir.t.jaw.vIY", "vIY", 0.25f))),
			R("n", C("lip", BCtrl("dir.n.lip.v", "vL", 0.5f))),
			R("s", C("jaw", BCtrl("dir.s.jaw.vS", "vS", 1f))),
			R("sh", C("jaw", BCtrl("dir.sh.jaw.vSH", "vSH", 1f))),
			R("closed", C("jaw", BCtrl("dir.closed.jaw.vM", "vM", 0.4f))),
			R("r", C("jaw", BCtrl("dir.r.jaw.vE", "vER", 1f))),
			R("k",
				C("jaw", BCtrl("dir.k.jaw.vAA", "vAA", 0.15f)),
				C("lip", BCtrl("dir.k.lip.vK", "vK", 1f))),
			R("standby", C("jaw", BCtrl("dir.standby.jaw.vAA", "vAA", 0.5f))),
			R("ah", C("jaw", BCtrl("dir.ah.jaw.vAA", "vAA", 1f), BCtrl("dir.ah.jaw.vEH", "vEH", 0.4f), BCtrl("dir.ah.jaw.vOW", "vOW", 0.4f))),
			R("extraOpenness", C("jaw", BCtrl("dir.extraOpenness.jaw.vAA", "vAA", 0.5f))),
			R("extraRounding", C("jaw", BCtrl("dir.extraRounding.jaw.vW", "vW", 0.7f), BCtrl("dir.extraRounding.jaw.vM", "vM", 0.6f))),
			R("neutral"));



		protected override RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("aa",
				C("jaw", JawBind("cmp.aa.jaw.jaw", 0.55f)),
				C("lip", PBs("cmp.aa.lip.mouthLowerDown", "MouthLowerDown", 0.3f), BBs("cmp.aa.lip.mouthPucker", "MouthPucker", 0.2f))),
			R("closed", C("lip", PBs("cmp.closed.lip.mouthPress", "MouthPress", 0.1f), BBs("cmp.closed.lip.mouthRollUpper", "MouthRollUpper", 0.3f), BBs("cmp.closed.lip.mouthRollLower", "MouthRollLower", 0.4f))),
			R("ee",
				C("jaw", JawBind("cmp.ee.jaw.jaw", 0.12f)),
				C("lip", PBs("cmp.ee.lip.mouthLowerDown", "MouthLowerDown", 0.8f), PBs("cmp.ee.lip.mouthDimple", "MouthDimple", 0.5f)),
				C("tongue", BJnt("cmp.ee.tongue.tongueUp", "TongueUp", 1f))),
			R("f",
				C("jaw", JawBind("cmp.f.jaw.jaw", 0.05f)),
				C("lip", BBs("cmp.f.lip.mouthRollLower", "MouthRollLower", 0.7f), BBs("cmp.f.lip.mouthFunnel", "MouthFunnel", 0.4f), PBs("cmp.f.lip.mouthPress", "MouthPress", 0.2f), PBs("cmp.f.lip.mouthDimple", "MouthDimple", 0.2f))),
			R("eh",
				C("jaw", JawBind("cmp.eh.jaw.jaw", 0.3f)),
				C("lip", PBs("cmp.eh.lip.mouthLowerDown", "MouthLowerDown", 0.35f), PBs("cmp.eh.lip.mouthStretch", "MouthStretch", 0.2f), PBs("cmp.eh.lip.mouthDimple", "MouthDimple", 0.2f)),
				C("tongue", BJnt("cmp.eh.tongue.tongueUp", "TongueUp", 0.15f), BBs("cmp.eh.tongue.tongueIn", "TongueIn", 1f))),
			R("k",
				C("jaw", JawBind("cmp.k.jaw.jaw", 0.12f)),
				C("lip", PBs("cmp.k.lip.mouthLowerDown", "MouthLowerDown", 0.3f), PBs("cmp.k.lip.mouthDimple", "MouthDimple", 0.1f)),
				C("tongue", BBs("cmp.k.tongue.tongueTipWide", "TongueTipWide", 1f))),
			R("n",
				C("jaw", JawBind("cmp.n.jaw.jaw", 0.05f), PBs("cmp.n.jaw.noseSneer", "NoseSneer", 0.2f)),
				C("lip", PBs("cmp.n.lip.mouthLowerDown", "MouthLowerDown", 0.25f), PBs("cmp.n.lip.mouthUpperUp", "MouthUpperUp", 0.025f)),
				C("tongue", BJnt("cmp.n.tongue.tongueTipBend", "TongueTipBend", 0.4f), BBs("cmp.n.tongue.tongueTipWide", "TongueTipWide", 1f), BJnt("cmp.n.tongue.tongueUp", "TongueUp", 0.2f), BBs("cmp.n.tongue.tongueOut", "TongueOut", 0.3f))),
			R("oo",
				C("jaw", JawBind("cmp.oo.jaw.jaw", 0.15f)),
				C("lip", BBs("cmp.oo.lip.mouthPucker", "MouthPucker", 0.6f), BBs("cmp.oo.lip.mouthFunnel", "MouthFunnel", 0.4f), BBs("cmp.oo.lip.mouthClose", "MouthClose", 0.1f)),
				C("tongue", BBs("cmp.oo.tongue.tongueIn", "TongueIn", 1f), BJnt("cmp.oo.tongue.tongueUp", "TongueUp", 0.5f))),
			R("oh",
				C("jaw", JawBind("cmp.oh.jaw.jaw", 0.35f)),
				C("lip", BBs("cmp.oh.lip.mouthPucker", "MouthPucker", 0.65f), BBs("cmp.oh.lip.mouthFunnel", "MouthFunnel", 0.55f), BBs("cmp.oh.lip.mouthClose", "MouthClose", 0.15f)),
				C("tongue", BBs("cmp.oh.tongue.tongueIn", "TongueIn", 1f), BJnt("cmp.oh.tongue.tongueUp", "TongueUp", 0.5f))),
			R("r",
				C("jaw", JawBind("cmp.r.jaw.jaw", 0.1f)),
				C("lip", BBs("cmp.r.lip.mouthPucker", "MouthPucker", 0.5f), BBs("cmp.r.lip.mouthFunnel", "MouthFunnel", 0.2f), BBs("cmp.r.lip.mouthClose", "MouthClose", 0.025f)),
				C("tongue", BJnt("cmp.r.tongue.tongueUp", "TongueUp", 1f))),
			R("s",
				C("jaw", JawBind("cmp.s.jaw.jaw", 0.05f)),
				C("lip", PBs("cmp.s.lip.mouthLowerDown", "MouthLowerDown", 0.5f), PBs("cmp.s.lip.mouthDimple", "MouthDimple", 0.8f), PBs("cmp.s.lip.mouthUpperUp", "MouthUpperUp", 0.05f)),
				C("tongue", BJnt("cmp.s.tongue.tongueUp", "TongueUp", 0.05f))),
			R("sh",
				C("jaw", JawBind("cmp.sh.jaw.jaw", 0.025f)),
				C("lip", BBs("cmp.sh.lip.mouthFunnel", "MouthFunnel", 0.55f), PBs("cmp.sh.lip.mouthLowerDown", "MouthLowerDown", 0.55f), BBs("cmp.sh.lip.mouthPucker", "MouthPucker", 0.45f)),
				C("tongue", BBs("cmp.sh.tongue.tongueNarrow", "TongueNarrow", 1f), BJnt("cmp.sh.tongue.tongueUp", "TongueUp", 0.5f))),
			R("t",
				C("jaw", JawBind("cmp.t.jaw.jaw", 0.025f)),
				C("lip", PBs("cmp.t.lip.mouthLowerDown", "MouthLowerDown", 0.5f), PBs("cmp.t.lip.mouthDimple", "MouthDimple", 0.1f), PBs("cmp.t.lip.mouthUpperUp", "MouthUpperUp", 0.05f)),
				C("tongue", BJnt("cmp.t.tongue.tongueTipBend", "TongueTipBend", 0.4f), BBs("cmp.t.tongue.tongueTipWide", "TongueTipWide", 1f), BJnt("cmp.t.tongue.tongueUp", "TongueUp", 0.2f), BBs("cmp.t.tongue.tongueOut", "TongueOut", 0.3f))),
			R("th",
				C("jaw", JawBind("cmp.th.jaw.jaw", 0.15f)),
				C("lip", PBs("cmp.th.lip.mouthLowerDown", "MouthLowerDown", 0.3f), PBs("cmp.th.lip.mouthStretch", "MouthStretch", 0.1f)),
				C("tongue", BBs("cmp.th.tongue.tongueOut", "TongueOut", 0.4f), BJnt("cmp.th.tongue.tongueUp", "TongueUp", 0.1f), BBs("cmp.th.tongue.tongueTipWide", "TongueTipWide", 1f), BJnt("cmp.th.tongue.tongueTipBend", "TongueTipBend", 0.15f))),
			R("standby", C("jaw", JawBind("cmp.standby.jaw.jaw", 0.075f))),
			R("ah",
				C("jaw", JawBind("cmp.ah.jaw.jaw", 0.35f)),
				C("lip", PBs("cmp.ah.lip.mouthLowerDown", "MouthLowerDown", 0.3f), BBs("cmp.ah.lip.mouthPucker", "MouthPucker", 0.1f))),
			R("extraOpenness", C("jaw", JawBind("cmp.extraOpenness.jaw.jaw", 0.125f))),
			R("extraRounding", C("lip", BBs("cmp.extraRounding.lip.mouthPucker", "MouthPucker", 0.5f), BBs("cmp.extraRounding.lip.mouthFunnel", "MouthFunnel", 0.1f))),
			R("neutral"));



		protected override RecipeVariant AmplitudeBands() => new RecipeVariant
		{
			method = "SML",
			label = "Composed",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", BBs("amp.small.funnel", "MouthFunnel", 0.55f))),
				Band("medium", 0.25f, 0.70f, C("jaw", JawBind("amp.medium.jaw", 0.30f), BBs("amp.medium.funnel", "MouthFunnel", 0.40f))),
				Band("large", 0.55f, 1.0f, C("jaw", JawBind("amp.large.jaw", 0.60f))),
			},
		};


		protected override RecipeVariant AmplitudePseudoDirect() => VPseudo("Pseudo-Direct", "Direct",
			Viseme("oo", C("jaw", BCtrl("pvd.oo.jaw.vW", "vW", 1f))),
			Viseme("f", C("jaw", BCtrl("pvd.f.jaw.vF", "vF", 1f))),
			Viseme("t", C("jaw", BCtrl("pvd.t.jaw.vT", "vT", 1f), BCtrl("pvd.t.jaw.vIY", "vIY", 0.25f))),
			Viseme("th", C("jaw", BCtrl("pvd.th.jaw.vTH", "vTH", 0.85f))),
			Viseme("oh", C("jaw", BCtrl("pvd.oh.jaw.vW", "vW", 0.6f), BCtrl("pvd.oh.jaw.vOW", "vOW", 1f))),
			Viseme("ee", C("jaw", BCtrl("pvd.ee.jaw.vEE", "vEE", 0.4f), BCtrl("pvd.ee.jaw.vIY", "vIY", 1f))),
			Viseme("aa", C("jaw", BCtrl("pvd.aa.jaw.vAA", "vAA", 1f), BCtrl("pvd.aa.jaw.vEH", "vEH", 1f), BCtrl("pvd.aa.jaw.vOW", "vOW", 0.4f))));



		protected override RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", JawBind("pvc.oo.jaw.jaw", 0.15f)),
				C("lip", BBs("pvc.oo.lip.mouthPucker", "MouthPucker", 0.6f), BBs("pvc.oo.lip.mouthFunnel", "MouthFunnel", 0.4f), BBs("pvc.oo.lip.mouthClose", "MouthClose", 0.1f)),
				C("tongue", BBs("pvc.oo.tongue.tongueIn", "TongueIn", 1f), BJnt("pvc.oo.tongue.tongueUp", "TongueUp", 0.5f))),
			Viseme("f",
				C("jaw", JawBind("pvc.f.jaw.jaw", 0.05f)),
				C("lip", BBs("pvc.f.lip.mouthRollLower", "MouthRollLower", 0.7f), BBs("pvc.f.lip.mouthFunnel", "MouthFunnel", 0.4f), PBs("pvc.f.lip.mouthPress", "MouthPress", 0.2f), PBs("pvc.f.lip.mouthDimple", "MouthDimple", 0.2f))),
			Viseme("t",
				C("jaw", JawBind("pvc.t.jaw.jaw", 0.025f)),
				C("lip", PBs("pvc.t.lip.mouthLowerDown", "MouthLowerDown", 0.5f), PBs("pvc.t.lip.mouthDimple", "MouthDimple", 0.1f), PBs("pvc.t.lip.mouthUpperUp", "MouthUpperUp", 0.05f)),
				C("tongue", BJnt("pvc.t.tongue.tongueTipBend", "TongueTipBend", 0.4f), BBs("pvc.t.tongue.tongueTipWide", "TongueTipWide", 1f), BJnt("pvc.t.tongue.tongueUp", "TongueUp", 0.2f), BBs("pvc.t.tongue.tongueOut", "TongueOut", 0.3f))),
			Viseme("th",
				C("jaw", JawBind("pvc.th.jaw.jaw", 0.15f)),
				C("lip", PBs("pvc.th.lip.mouthLowerDown", "MouthLowerDown", 0.5f), PBs("pvc.th.lip.mouthUpperUp", "MouthUpperUp", 0.05f), PBs("pvc.th.lip.mouthStretch", "MouthStretch", 0.1f)),
				C("tongue", BBs("pvc.th.tongue.tongueOut", "TongueOut", 0.35f), BJnt("pvc.th.tongue.tongueUp", "TongueUp", 0.2f), BBs("pvc.th.tongue.tongueTipWide", "TongueTipWide", 1f))),
			Viseme("oh",
				C("jaw", JawBind("pvc.oh.jaw.jaw", 0.35f)),
				C("lip", BBs("pvc.oh.lip.mouthPucker", "MouthPucker", 0.65f), BBs("pvc.oh.lip.mouthFunnel", "MouthFunnel", 0.55f), BBs("pvc.oh.lip.mouthClose", "MouthClose", 0.15f)),
				C("tongue", BBs("pvc.oh.tongue.tongueIn", "TongueIn", 1f), BJnt("pvc.oh.tongue.tongueUp", "TongueUp", 0.5f))),
			Viseme("ee",
				C("jaw", JawBind("pvc.ee.jaw.jaw", 0.12f)),
				C("lip", PBs("pvc.ee.lip.mouthLowerDown", "MouthLowerDown", 0.8f), PBs("pvc.ee.lip.mouthDimple", "MouthDimple", 0.5f)),
				C("tongue", BJnt("pvc.ee.tongue.tongueUp", "TongueUp", 1f))),
			Viseme("aa",
				C("jaw", JawBind("pvc.aa.jaw.jaw", 0.55f)),
				C("lip", PBs("pvc.aa.lip.mouthLowerDown", "MouthLowerDown", 0.3f), BBs("pvc.aa.lip.mouthPucker", "MouthPucker", 0.2f))));

		[LamellaCadge(kMoyogiFoliotClavius)] private const string kMuonRemontoire = "These sources belong to their author, Christos Nasioutzikis.";

		protected override RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PBs("ex.soften.smile", "MouthSmile", 0.55f), PBs("ex.soften.brow", "BrowInnerUp", 0.55f), PBs("ex.soften.face.eyeSquint", "EyeSquint", 0.1f))),
			R("browsUp", C("face", PBs("ex.browsUp.inner", "BrowInnerUp", 0.8f), PBs("ex.browsUp.outer", "BrowOuterUp", 0.8f))),
			R("browUpSingle", C("face", BBs("ex.browUpSingle.outer", "BrowOuterUpRight", 1f), BBs("ex.browUpSingle.downL", "BrowDownLeft", 0.8f), BBs("ex.browUpSingle.face.browInnerUp", "BrowInnerUpRight", 0.6f))),
			R("browDown", C("face", PBs("ex.browDown.down", "BrowDown", 0.8f), BCtrl("ex.browDown.face.eyeSquint", "EyeSquint", 0.2f))),
			R("browFurrow", C("face", PBs("ex.browFurrow.furrow", "BrowDown", 1f), PBs("ex.browFurrow.face.browOuterUp", "BrowOuterUp", 1f), BCtrl("ex.browFurrow.face.browDown2", "BrowDown", 1f))),
			R("worry", C("face", PBs("ex.worry.inner", "BrowInnerUp", 1f), PJnt("ex.worry.face.eyeWide", "EyeWide", 0.5f))),
			R("squint", C("face", PBs("ex.squint.eye", "EyeSquint", 1f), PBs("ex.squint.face.cheekSquint", "CheekSquint", 1f), BCtrl("ex.squint.face.eyeSquint2", "EyeSquint", 0.5f))),
			R("eyeWide", C("face", PJnt("ex.eyeWide.wide", "EyeWide", 0.8f))),
			R("cheekSmile", C("face", PBs("ex.cheekSmile.smile", "MouthSmile", 0.7f), PBs("ex.cheekSmile.cheek", "CheekSquint", 0.4f), PBs("ex.cheekSmile.face.cheekPuff", "CheekPuff", 0.2f), PBs("ex.cheekSmile.face.mouthDimple", "MouthDimple", 0.8f))),
			R("cheekPuff", C("face", PBs("ex.cheekPuff.puff", "CheekPuff", 1f))),
			R("nasalFlare", C("face", BBs("ex.nasalFlare.flare", "NasalFlare", 1f))),
			R("sneer", C("face", PBs("ex.sneer.nose", "NoseSneer", 0.8f), BBs("ex.sneer.face.mouthUpperUp", "MouthUpperUpLeft", 0.6f), BBs("ex.sneer.face.mouthLowerDown", "MouthLowerDownLeft", 0.6f))),
			R("frown", C("face", PBs("ex.frown.frown", "MouthFrown", 0.8f), PBs("ex.frown.face.cheekPuff", "CheekPuff", 0.2f), BBs("ex.frown.face.mouthShrugLower", "MouthShrugLower", 0.25f), P("ex.frown.face.mouthStretch", "facs_bs_MouthStretchRight", "facs_bs_MouthStretchLeft", 0.35f))),
			R("smirk", C("face", BBs("ex.smirk.smile", "MouthSmileLeft", 0.8f), BBs("ex.smirk.dimple", "MouthDimpleLeft", 0.5f))),
			R("lipPress", C("face", PBs("ex.lipPress.press", "MouthPress", 0.6f))),
			R("lipRoll", C("face", BBs("ex.lipRoll.upper", "MouthRollUpper", 0.6f), BBs("ex.lipRoll.lower", "MouthRollLower", 0.6f))),
			R("mouthShrug", C("face", BBs("ex.mouthShrug.upper", "MouthShrugUpper", 1f), BBs("ex.mouthShrug.lower", "MouthShrugLower", 0.78484887f), BBs("ex.mouthShrug.face.mouthFrown", "MouthFrownLeft", 1f), PBs("ex.mouthShrug.face.mouthSmile", "MouthSmile", 0.4f), BBs("ex.mouthShrug.face.mouthFunnel", "MouthFunnel", 0.2f), BBs("ex.mouthShrug.face.mouthRollUpper", "MouthRollUpper", 0.45f), BBs("ex.mouthShrug.face.mouth", "MouthRight", 0.2f), BBs("ex.mouthShrug.face.mouthFrown2", "MouthFrownRight", 0.5f))),
			R("grimace", C("face", PBs("ex.grimace.stretch", "MouthStretch", 0.6f), PBs("ex.grimace.lower", "MouthLowerDown", 0.6f), BBs("ex.grimace.face.mouthPucker", "MouthPucker", 0.2f), PBs("ex.grimace.face.mouthUpperUp", "MouthUpperUp", 0.6f), BBs("ex.grimace.face.mouthRollLower", "MouthRollLower", 0.3f), BBs("ex.grimace.face.mouthRollUpper", "MouthRollUpper", 0.2f))),
			R("wince", C("face", PBs("ex.wince.eye", "EyeSquint", 1f), PBs("ex.wince.nose", "NoseSneer", 0.8f), PBs("ex.wince.stretch", "MouthStretch", 0.8f), PBs("ex.wince.face.mouthLowerDown", "MouthLowerDown", 0.7f), PBs("ex.wince.face.mouthPress", "MouthPress", 0.7f), BBs("ex.wince.face.mouthUpperUp", "MouthUpperUpRight", 0.6f), PBs("ex.wince.face.cheekSquint", "CheekSquint", 1f))),
			R("browInnerUp", C("face", BCtrl("ex.browInnerUp.up", "BrowInnerUp", 1f), PBs("ex.browInnerUp.face.browInnerUp2", "BrowInnerUp", 1f))),
			R("eyeSmile", C("face", BCtrl("ex.eyeSmile.raise", "CheekSquint", 1f), BCtrl("ex.eyeSmile.squint", "EyeSquint", 0.6f), PBs("ex.eyeSmile.face.cheekSquint2", "CheekSquint", 0.36f), PBs("ex.eyeSmile.face.eyeSquint2", "EyeSquint", 1f))),
			R("lipRaise", C("face", BCtrl("ex.lipRaise.raise", "MouthUpperUp", 0.6f), PBs("ex.lipRaise.face.mouthUpperUp2", "MouthUpperUp", 0.25151533f), PBs("ex.lipRaise.face.mouthPress", "MouthPress", 0.2f), BBs("ex.lipRaise.face.mouthPucker", "MouthPucker", 0.2f), PBs("ex.lipRaise.face.mouthDimple", "MouthDimple", 0.2f))),
			R("jawSet", C("face", BJnt("ex.jawSet.forward", "JawForward", 0.85f), PBs("ex.jawSet.face.mouthPress", "MouthPress", 0.55f))),
			R("gasp", C("face", JawBind("ex.gasp.open", 0.4f), PBs("ex.gasp.face.mouthLowerDown", "MouthLowerDown", 0.4f))),
			R("pout", C("face", BBs("ex.pout.face.mouthPucker", "MouthPucker", 1f))),
			R("eyeWideSingle", C("face", BJnt("ex.eyeWideSingle.face.eyeWide", "EyeWideRight", 0.8f))));

		protected override RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", PBs("pros.raise.brow.browInnerUp", "BrowInnerUp", 0.5f), PBs("pros.raise.brow.browOuterUp", "BrowOuterUp", 0.1f))),
			R("dip", C("brow", PBs("pros.dip.brow.browDown", "BrowDown", 0.25f))),
			R("furrow", C("brow", PBs("pros.furrow.brow.browDown", "BrowDown", 0.7f))));


		protected override RecipeVariant EyesShapes() => V("Direct", "Direct",
			R("blink", C("Lids", PJnt("e.blink.Lids.eyeBlink", "EyeBlink", 1f))),
			R("squint", C("Squint", PBs("e.squint.Squint.eyeSquint", "EyeSquint", 1f), PBs("e.squint.Squint.cheekSquint", "CheekSquint", 1f))),
			R("look_down", C("LidFollow", PJnt("e.look_down.LidFollow.eyeBlink", "EyeBlink", 0.1f), PJnt("e.look_down.LidFollow.eyeLookDown", "EyeLookDown", 1f))),
			R("look_out",
				C("Brow", PBs("e.look_out.Brow.browOuterUp", "BrowOuterUp", 0.2f)),
				C("LidReflex", PBs("e.look_out.LidReflex.eyeLookOut", "EyeLookOut", 1f))),
			R("look_in",
				C("Brow", PBs("e.look_in.Brow.browInnerUp", "BrowInnerUp", 0.2f)),
				C("LidReflex", PBs("e.look_in.LidReflex.eyeLookIn", "EyeLookIn", 1f))),
			R("look_up",
				C("Brow", PBs("e.look_up.Brow.browInnerUp", "BrowInnerUp", 0.5f), PBs("e.look_up.Brow.browOuterUp", "BrowOuterUp", 0.25f)),
				C("LidFollow", PJnt("e.look_up.LidFollow.eyeLookUp", "EyeLookUp", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));

	}
}
