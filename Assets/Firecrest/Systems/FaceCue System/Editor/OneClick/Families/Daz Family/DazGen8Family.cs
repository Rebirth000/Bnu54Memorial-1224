// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{










	internal sealed class DazGen8Family : DazEctrlFamilyBase
	{

		public override string SubFamily => "Genesis 8";


		protected override string FamilyId => "daz8";


		protected override string DisplayName => "Daz Genesis 8 (eCTRL)";


		protected override EyeSettings EyeGazeSettings() => new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone, commandYawDeg = 30f, commandPitchDownDeg = 15f, commandPitchUpDeg = 11f };



		public override LeafNormalization Normalization => EctrlNorm;



		[DenebClewlineTatting(chignonHalyard)] private const string FolioPincurlMyceliumBrocade = "Do not reverse engineer the compiled assemblies that come with this.";

		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", pattern = @"Genesis8(Female|Male)?\.Shape", contentPattern = "(e?CTRL|VSM|PHM)", defaultOn = true, description = "Face + body carrier mesh (name, or any mesh carrying eCTRL / VSM / PHM shapes)." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Anything else the export adds." },
		};


		public override RendererGroupRaw[] RendererGroups => _rendererGroups;






		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "(eCTRL|VSM)", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "Genesis8(Female|Male)", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "eCTRLMouthClosed", weight = 2f },
			},
		};


		public override FamilyFingerprint Fingerprint => _fingerprint;
		[DenebClewlineTatting(kPatzerFermion)] private const string chignonHalyard = "Do not remove or alter these lines.";
		protected override RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("aa", C("jaw", EC("dir.aa.jaw.vAA", "vAA", 1f), EC("dir.aa.jaw.vEH", "vEH", 1f))),
			R("oh", C("jaw", EC("dir.oh.jaw.vOW", "vOW", 1f), EC("dir.oh.jaw.vUW", "vUW", 0.6f))),
			R("ee", C("jaw", EC("dir.ee.jaw.vEE", "vEE", 0.5f), EC("dir.ee.jaw.vIY", "vIY", 1f), EC("dir.ee.jaw.vIH", "vIH", 0.2f))),
			R("f", C("jaw", EC("dir.f.jaw.vF", "vF", 1f))),
			R("th",
				C("jaw", EC("dir.th.jaw.vTH", "vTH", 1f)),
				C("lip", EC("dir.th.lip.vK", "vK", 1f))),
			R("t",
				C("jaw", EC("dir.t.jaw.vEH", "vEH", 0.2f)),
				C("lip", EC("dir.t.lip.vT", "vT", 1f))),
			R("closed", C("lip", EC("dir.closed.lip.vM", "vM", 1f))),
			R("r", C("jaw", EC("dir.r.jaw.vE", "vER", 0.7f), EC("dir.r.jaw.v", "vL", 0.4f))),
			R("standby", C("lip", EC("dir.standby.lip.vSH", "vSH", 0.4f))),
			R("eh", C("jaw", EC("dir.eh.jaw.vEH", "vEH", 0.6f), EC("dir.eh.jaw.vIH", "vIH", 1f))),
			R("k",
				C("jaw", EC("dir.k.jaw.vEH", "vEH", 0.6f)),
				C("lip", EC("dir.k.lip.vK", "vK", 0.45f))),
			R("n", C("lip", EC("dir.n.lip.vT", "vT", 0.6f))),
			R("oo", C("jaw", EC("dir.oo.jaw.vW", "vW", 0.55f), EC("dir.oo.jaw.vUW", "vUW", 0.5f))),
			R("s", C("jaw", EC("dir.s.jaw.vS", "vS", 1f))),
			R("sh",
				C("jaw", EC("dir.sh.jaw.vSH", "vSH", 1f)),
				C("lip", EC("dir.sh.lip.vK", "vK", 0.5f))),
			R("ah", C("jaw", EC("dir.ah.jaw.vAA", "vAA", 1f), EC("dir.ah.jaw.vEH", "vEH", 0.3f))),
			R("extraOpenness", C("jaw", EC("dir.extraOpenness.jaw.vAA", "vAA", 0.4f))),
			R("extraRounding", C("jaw", EC("dir.extraRounding.jaw.vW", "vW", 0.7f))),
			R("neutral"));


		protected override RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("aa",
				C("jaw", Jaw("cmp.aa.jaw.jaw", 0.65f)),
				C("lip", EC("cmp.aa.lip.lipsPuckerWide", "LipsPuckerWide", 0.2f), PE("cmp.aa.lip.lipBottomOutIn", "LipBottomOut-In", 0.4f)),
				C("tongue", EC("cmp.aa.tongue.tongueUpDown", "TongueUp-Down", 1f))),
			R("oh",
				C("jaw", Jaw("cmp.oh.jaw.jaw", 0.35f)),
				C("lip", EC("cmp.oh.lip.lipsPuckerWide", "LipsPuckerWide", 0.7f), PE("cmp.oh.lip.mouthNarrow", "MouthNarrow", 0.5f), EC("cmp.oh.lip.lipsPucker", "LipsPucker", 0.35f)),
				C("tongue", EC("cmp.oh.tongue.tongueInOut", "TongueIn-Out", 1f), EC("cmp.oh.tongue.tongueBendTip", "TongueBendTip", 1f))),
			R("ee",
				C("jaw", Jaw("cmp.ee.jaw.jaw", 0.15f)),
				C("lip", EC("cmp.ee.lip.mouthBareTeeth", "MouthBareTeeth", 0.25f), PE("cmp.ee.lip.lipBottomOutIn", "LipBottomOut-In", 0.4f), PE("cmp.ee.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.25f)),
				C("tongue", EC("cmp.ee.tongue.tongueRaiseLower", "TongueRaise-Lower", 1f))),
			R("f",
				C("jaw", Jaw("cmp.f.jaw.jaw", 0.05f)),
				C("lip", EC("cmp.f.lip.lipsPressed", "LipsPressed", 1f), PE("cmp.f.lip.lipTopOutIn", "LipTopOut-In", 0.4f), EC("cmp.f.lip.lipsPartCenter", "LipsPartCenter", 0.5f))),
			R("th",
				C("jaw", Jaw("cmp.th.jaw.jaw", 0.2f)),
				C("lip", EC("cmp.th.lip.mouthBareTeeth", "MouthBareTeeth", 0.2f), PE("cmp.th.lip.mouthWide", "MouthWide", 0.1f)),
				C("tongue", EC("cmp.th.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.2f))),
			R("t",
				C("jaw", Jaw("cmp.t.jaw.jaw", 0.025f)),
				C("lip", EC("cmp.t.lip.mouthBareTeeth", "MouthBareTeeth", 0.2f), PE("cmp.t.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.1f)),
				C("tongue", EC("cmp.t.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.8f), EC("cmp.t.tongue.tongueInOut", "TongueIn-Out", 0.2f))),
			R("closed", C("lip", EC("cmp.closed.lip.lipsPressed", "LipsPressed", 1f))),
			R("r",
				C("jaw", Jaw("cmp.r.jaw.jaw", 0.05f)),
				C("lip", EC("cmp.r.lip.lipsPuckerWide", "LipsPuckerWide", 0.7f), EC("cmp.r.lip.mouthFrown", "MouthFrown", 0.2f), EC("cmp.r.lip.mouthClosed", "MouthClosed", 0.15f)),
				C("tongue", EC("cmp.r.tongue.tongueCurl", "TongueCurl", 1f), EC("cmp.r.tongue.tongueRaiseLower", "TongueRaise-Lower", 1f))),
			R("standby", C("jaw", Jaw("cmp.standby.jaw.jaw", 0.1f))),
			R("eh",
				C("jaw", Jaw("cmp.eh.jaw.jaw", 0.4f)),
				C("lip", EC("cmp.eh.lip.mouthBareTeeth", "MouthBareTeeth", 0.25f), PE("cmp.eh.lip.lipBottomOutIn", "LipBottomOut-In", 0.2f), PE("cmp.eh.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.2f), PE("cmp.eh.lip.mouthWide", "MouthWide", 0.3f)),
				C("tongue", EC("cmp.eh.tongue.tongueBendTip", "TongueBendTip", 1f))),
			R("k",
				C("jaw", Jaw("cmp.k.jaw.jaw", 0.25f)),
				C("lip", EC("cmp.k.lip.mouthBareTeeth", "MouthBareTeeth", 0.1f), PE("cmp.k.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.1f)),
				C("tongue", EC("cmp.k.tongue.tongueUpDown", "TongueUp-Down", 0.8f))),
			R("n",
				C("jaw", EC("cmp.n.jaw.nostrilsFlex", "NostrilsFlex", 0.4f)),
				C("lip", EC("cmp.n.lip.mouthBareTeeth", "MouthBareTeeth", 0.15f)),
				C("tongue", EC("cmp.n.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.8f), EC("cmp.n.tongue.tongueInOut", "TongueIn-Out", 0.2f))),
			R("oo",
				C("jaw", Jaw("cmp.oo.jaw.jaw", 0.2f)),
				C("lip", EC("cmp.oo.lip.lipsPucker", "LipsPucker", 1f), PE("cmp.oo.lip.mouthNarrow", "MouthNarrow", 0.7f), EC("cmp.oo.lip.lipsPartCenter", "LipsPartCenter", 0.25f)),
				C("tongue", EC("cmp.oo.tongue.tongueInOut", "TongueIn-Out", 1f), EC("cmp.oo.tongue.tongueBendTip", "TongueBendTip", 1f))),
			R("s",
				C("jaw", Jaw("cmp.s.jaw.jaw", 0.05f)),
				C("lip", EC("cmp.s.lip.mouthBareTeeth", "MouthBareTeeth", 0.05f), EC("cmp.s.lip.lipsPressed", "LipsPressed", 0.1f), EC("cmp.s.lip.lipsPart", "LipsPart", 1f), PE("cmp.s.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.15f)),
				C("tongue", EC("cmp.s.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.3f))),
			R("sh",
				C("jaw", Jaw("cmp.sh.jaw.jaw", 0.075f)),
				C("lip", EC("cmp.sh.lip.mouthBareTeeth", "MouthBareTeeth", 0.25f), PE("cmp.sh.lip.mouthNarrow", "MouthNarrow", 0.6f), EC("cmp.sh.lip.lipsPuckerWide", "LipsPuckerWide", 0.6f)),
				C("tongue", EC("cmp.sh.tongue.tongueRaiseLower", "TongueRaise-Lower", 1f))),
			R("ah",
				C("jaw", Jaw("cmp.ah.jaw.jaw", 0.445f)),
				C("lip", EC("cmp.ah.lip.lipsPuckerWide", "LipsPuckerWide", 0.2f), PE("cmp.ah.lip.lipBottomOutIn", "LipBottomOut-In", 0.4f)),
				C("tongue", EC("cmp.ah.tongue.tongueUpDown", "TongueUp-Down", 1f))),
			R("extraOpenness", C("jaw", Jaw("cmp.extraOpenness.jaw.jaw", 0.15f))),
			R("extraRounding", C("lip", EC("cmp.extraRounding.lip.lipsPucker", "LipsPucker", 0.5f), PE("cmp.extraRounding.lip.mouthNarrow", "MouthNarrow", 0.5f), EC("cmp.extraRounding.lip.mouthOpenLipsClose", "MouthOpenLipsClose", 0.05f))),
			R("neutral"));


		protected override RecipeVariant AmplitudePseudoDirect() => VPseudo("Pseudo-Direct", "Direct",
			Viseme("oo", C("jaw", EC("pvd.oo.jaw.vW", "vW", 0.55f), EC("pvd.oo.jaw.vUW", "vUW", 0.5f))),
			Viseme("f", C("jaw", EC("pvd.f.jaw.vF", "vF", 1f))),
			Viseme("t",
				C("jaw", EC("pvd.t.jaw.vEH", "vEH", 0.2f)),
				C("lip", EC("pvd.t.lip.vT", "vT", 1f))),
			Viseme("th",
				C("jaw", EC("pvd.th.jaw.vTH", "vTH", 1f)),
				C("lip", EC("pvd.th.lip.vK", "vK", 1f))),
			Viseme("oh", C("jaw", EC("pvd.oh.jaw.vOW", "vOW", 1f), EC("pvd.oh.jaw.vUW", "vUW", 0.6f))),
			Viseme("ee", C("jaw", EC("pvd.ee.jaw.vEE", "vEE", 0.5f), EC("pvd.ee.jaw.vIY", "vIY", 1f), EC("pvd.ee.jaw.vIH", "vIH", 0.2f))),
			Viseme("aa", C("jaw", EC("pvd.aa.jaw.vAA", "vAA", 1f), EC("pvd.aa.jaw.vEH", "vEH", 1f))));


		protected override RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", Jaw("pvc.oo.jaw.jaw", 0.2f)),
				C("lip", EC("pvc.oo.lip.lipsPucker", "LipsPucker", 1f), PE("pvc.oo.lip.mouthNarrow", "MouthNarrow", 0.7f), EC("pvc.oo.lip.lipsPartCenter", "LipsPartCenter", 0.25f)),
				C("tongue", EC("pvc.oo.tongue.tongueInOut", "TongueIn-Out", 1f), EC("pvc.oo.tongue.tongueBendTip", "TongueBendTip", 1f))),
			Viseme("f",
				C("jaw", Jaw("pvc.f.jaw.jaw", 0.05f)),
				C("lip", EC("pvc.f.lip.lipsPressed", "LipsPressed", 1f), PE("pvc.f.lip.lipTopOutIn", "LipTopOut-In", 0.4f), EC("pvc.f.lip.lipsPartCenter", "LipsPartCenter", 0.5f))),
			Viseme("t",
				C("jaw", Jaw("pvc.t.jaw.jaw", 0.025f)),
				C("lip", EC("pvc.t.lip.mouthBareTeeth", "MouthBareTeeth", 0.2f), PE("pvc.t.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.1f)),
				C("tongue", EC("pvc.t.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.8f), EC("pvc.t.tongue.tongueInOut", "TongueIn-Out", 0.2f))),
			Viseme("th",
				C("jaw", Jaw("pvc.th.jaw.jaw", 0.2f)),
				C("lip", EC("pvc.th.lip.mouthBareTeeth", "MouthBareTeeth", 0.2f), PE("pvc.th.lip.mouthWide", "MouthWide", 0.1f)),
				C("tongue", EC("pvc.th.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.2f))),
			Viseme("oh",
				C("jaw", Jaw("pvc.oh.jaw.jaw", 0.35f)),
				C("lip", EC("pvc.oh.lip.lipsPuckerWide", "LipsPuckerWide", 0.7f), PE("pvc.oh.lip.mouthNarrow", "MouthNarrow", 0.5f), EC("pvc.oh.lip.lipsPucker", "LipsPucker", 0.35f)),
				C("tongue", EC("pvc.oh.tongue.tongueInOut", "TongueIn-Out", 1f), EC("pvc.oh.tongue.tongueBendTip", "TongueBendTip", 1f))),
			Viseme("ee",
				C("jaw", Jaw("pvc.ee.jaw.jaw", 0.15f)),
				C("lip", EC("pvc.ee.lip.mouthBareTeeth", "MouthBareTeeth", 0.25f), PE("pvc.ee.lip.lipBottomOutIn", "LipBottomOut-In", 0.4f), PE("pvc.ee.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.25f)),
				C("tongue", EC("pvc.ee.tongue.tongueRaiseLower", "TongueRaise-Lower", 1f))),
			Viseme("aa",
				C("jaw", Jaw("pvc.aa.jaw.jaw", 0.65f)),
				C("lip", EC("pvc.aa.lip.lipsPuckerWide", "LipsPuckerWide", 0.2f), PE("pvc.aa.lip.lipBottomOutIn", "LipBottomOut-In", 0.4f)),
				C("tongue", EC("pvc.aa.tongue.tongueUpDown", "TongueUp-Down", 1f))));



		[DenebClewlineTatting(nameof(s_graticuleBallotadeMainspring))] private const string kPatzerFermion = "You hold it under the Unity Asset Store agreement and its published terms.";
		protected override RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PE("ex.soften.squint", "EyesSquint", 0.11f), PE("ex.soften.cheek", "CheekEyeFlex", 0.44f), PE("ex.soften.smile", "MouthSmileSimple", 0.28f), PE("ex.soften.brow", "BrowInnerUp-Down", 0.55f))),
			R("browsUp", C("face", PE("ex.browsUp.outer", "BrowOuterUp-Down", 1f), PE("ex.browsUp.inner", "BrowInnerUp-Down", 1f))),
			R("browUpSingle", C("face", EC("ex.browUpSingle.outer", "BrowOuterUp-DownR", 1f), EC("ex.browUpSingle.sqz", "BrowSqueezeL", 1f), EC("ex.browUpSingle.squint", "EyesSquintL", 0.35f), EC("ex.browUpSingle.face.browInnerUpDown", "BrowInnerUp-DownR", 0.5f))),
			R("browDown", C("face", PE("ex.browDown.squint", "EyesSquint", 0.8f), PE("ex.browDown.sqz", "BrowSqueeze", 1f))),
			R("browFurrow", C("face", PE("ex.browFurrow.sqz", "BrowSqueeze", 1f), PE("ex.browFurrow.face.browOuterUpDown", "BrowOuterUp-Down", 1f))),
			R("worry", C("face", PE("ex.worry.squint", "EyesSquint", 0.25f), PE("ex.worry.inner", "BrowInnerUp-Down", 1f), PE("ex.worry.face.browSqueeze", "BrowSqueeze", 1f), PE("ex.worry.face.eyesWiden", "EyesWiden", 1f))),
			R("squint", C("face", PE("ex.squint.eye", "EyesSquint", 0.83f), PE("ex.squint.sqz", "BrowSqueeze", 1f), PE("ex.squint.cheek", "CheekEyeFlex", 1f), PE("ex.squint.face.eyesClosed", "EyesClosed", 0.25f), PE("ex.squint.face.eyelidsLowerUpDown", "EyelidsLowerUpDown", 1f))),
			R("eyeWide", C("face", PE("ex.eyeWide.wide", "EyesWiden", 1f), PE("ex.eyeWide.outer", "BrowOuterUp-Down", 0.4f), PE("ex.eyeWide.inner", "BrowInnerUp-Down", 0.36f), PE("ex.eyeWide.face.eyelidsUpperUp", "EyelidsUpperUp", 1f))),
			R("cheekSmile", C("face", PE("ex.cheekSmile.smile", "MouthSmileSimple", 1f), PE("ex.cheekSmile.cheek", "CheekEyeFlex", 0.3f), PE("ex.cheekSmile.squint", "EyesSquint", 0.3f), PE("ex.cheekSmile.brow", "BrowInnerUp-Down", 0.6f), Jaw("ex.cheekSmile.jaw", 0.15f), PE("ex.cheekSmile.face.cheeksBalloon", "CheeksBalloon", 0.2f), EC("ex.cheekSmile.face.mouthSmile", "MouthSmile", 1f))),
			R("cheekPuff", C("face", PE("ex.cheekPuff.balloon", "CheeksBalloon", 0.6f))),
			R("nasalFlare", C("face", EC("ex.nasalFlare.flex", "NostrilsFlex", 1f))),
			R("sneer", C("face", EC("ex.sneer.scrunch", "NoseScrunch", 0.8f), EC("ex.sneer.wrinkle", "NoseWrinkle", 0.8f), EC("ex.sneer.lip", "LipTopUp-DownL", 1f), EC("ex.sneer.face.lipBottomOutIn", "LipBottomOut-InL", 0.7f))),
			R("frown", C("face", EC("ex.frown.frown", "MouthFrown", 0.6f), PE("ex.frown.brow", "BrowInnerUp-Down", 0.4f), PE("ex.frown.face.cheeksBalloon", "CheeksBalloon", 0.2f), EC("ex.frown.face.lipsPucker", "LipsPucker", 0.25f))),
			R("smirk", C("face", EC("ex.smirk.smile", "MouthSmileSimpleL", 1f), EC("ex.smirk.cheek", "CheekEyeFlexL", 0.45757613f), EC("ex.smirk.brow", "BrowOuterUp-DownR", 0.6f), EC("ex.smirk.squint", "EyesSquintL", 0.12f), EC("ex.smirk.face.mouthSmile", "MouthSmile", 0.5f), EC("ex.smirk.face.mouthNarrow", "MouthNarrowL", 0.6f), EC("ex.smirk.face.mouthNarrow2", "MouthNarrowR", 0.25f), EC("ex.smirk.face.mouthCornerUpDown", "MouthCornerUp-DownL", 0.5f))),
			R("lipPress", C("face", EC("ex.lipPress.press", "LipsPressed", 0.9f))),
			R("lipRoll", C("face", EC("ex.lipRoll.press", "LipsPressed", 0.8f))),
			R("mouthShrug", C("face", EC("ex.mouthShrug.face.mouthFrown", "MouthFrown", 1f), PE("ex.mouthShrug.face.mouthSmileSimple", "MouthSmileSimple", 0.4f), PE("ex.mouthShrug.face.mouthNarrow", "MouthNarrow", 0.4f), EC("ex.mouthShrug.face.mouthSideSide", "MouthSide-SideR", 0.25f), EC("ex.mouthShrug.face.mouthCornerUpDown", "MouthCornerUp-DownL", 0.5f))),
			R("grimace", C("face", PE("ex.grimace.squint", "EyesSquint", 0.15f), EC("ex.grimace.wrinkle", "NoseWrinkle", 0.45f), EC("ex.grimace.teeth", "MouthBareTeeth", 0.6f), PE("ex.grimace.wide", "MouthWide", 0.2f), EC("ex.grimace.face.lipsPucker", "LipsPucker", 0.2f), PE("ex.grimace.face.lipTopUpDown", "LipTopUp-Down", 0.2f))),
			R("wince", C("face", PE("ex.wince.squint", "EyesSquint", 0.56f), PE("ex.wince.sqz", "BrowSqueeze", 1f), PE("ex.wince.brow", "BrowInnerUp-Down", 0.2f), EC("ex.wince.wrinkle", "NoseWrinkle", 1f), EC("ex.wince.face.lipsPressed", "LipsPressed", 0.8f), EC("ex.wince.face.lipTopUpDown", "LipTopUp-DownR", 0.8f), PE("ex.wince.face.cheekEyeFlex", "CheekEyeFlex", 1f), PE("ex.wince.face.eyelidsLowerUpDown", "EyelidsLowerUpDown", 1f), PE("ex.wince.face.eyesClosed", "EyesClosed", 0.25f), EC("ex.wince.face.mouthBareTeeth", "MouthBareTeeth", 0.3f))),
			R("browInnerUp", C("face", PE("ex.browInnerUp.face.browInnerUpDown", "BrowInnerUp-Down", 1f), PE("ex.browInnerUp.face.browUpDown", "BrowUp-Down", 1f))),
			R("eyeSmile", C("face", PE("ex.eyeSmile.squint", "EyesSquint", 0.2f), PE("ex.eyeSmile.face.cheekEyeFlex", "CheekEyeFlex", 1f), PE("ex.eyeSmile.face.eyelidsLowerUpDown", "EyelidsLowerUpDown", 1f), PE("ex.eyeSmile.face.eyesRelax", "EyesRelax", 1f), PE("ex.eyeSmile.face.eyesClosed", "EyesClosed", 0.25f))),
			R("lipRaise", C("face", PE("ex.lipRaise.face.lipTopUpDown", "LipTopUp-Down", 0.4f), EC("ex.lipRaise.face.lipsPressed", "LipsPressed", 0.7f), PE("ex.lipRaise.face.lipTopOutIn", "LipTopOut-In", 0.5f), EC("ex.lipRaise.face.lipsPucker", "LipsPucker", 0.4f), EC("ex.lipRaise.face.mouthSmile", "MouthSmile", 0.4f), EC("ex.lipRaise.face.mouthBareTeeth", "MouthBareTeeth", 0.2f))),
			R("jawSet", C("face", EC("ex.jawSet.forward", "JawOut-In", 0.85f), EC("ex.jawSet.press", "LipsPressed", 0.2f))),
			R("gasp", C("face", Jaw("ex.gasp.open", 0.4f), PE("ex.gasp.face.lipBottomOutIn", "LipBottomOut-In", 0.4f))),
			R("pout", C("face", EC("ex.pout.face.lipsPucker", "LipsPucker", 1f))),
			R("eyeWideSingle", C("face", EC("ex.eyeWideSingle.face.eyesWiden", "EyesWidenR", 1f), EC("ex.eyeWideSingle.face.eyelidsUpperUp", "EyelidsUpperUpR", 1f))));

		[DenebClewlineTatting(nameof(FolioPincurlMyceliumBrocade))] private const string s_graticuleBallotadeMainspring = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("YAMADORI_ROPESIGHT_LUNULA")] private sealed class DenebClewlineTatting : System.Attribute { public DenebClewlineTatting(string text) { _ = text; } }
		protected override RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", PE("pros.raise.brow.browInnerUpDown", "BrowInnerUp-Down", 0.5f), PE("pros.raise.brow.browOuterUpDown", "BrowOuterUp-Down", 0.1f))),
			R("furrow", C("brow", PE("pros.furrow.brow.browSqueeze", "BrowSqueeze", 0.7f))),
			R("dip", C("brow", PE("pros.dip.brow.browSqueeze", "BrowSqueeze", 0.25f))));


		protected override RecipeVariant EyesShapes() => V("Direct", "Direct",
			R("blink", C("Lids", PE("e.blink.Lids.eyesClosed", "EyesClosed", 1f))),
			R("squint", C("Squint", PE("e.squint.Squint.eyesSquint", "EyesSquint", 1f), PE("e.squint.Squint.cheekEyeFlex", "CheekEyeFlex", 0.7f), PE("e.squint.Squint.browSqueeze", "BrowSqueeze", 0.6f), PE("e.squint.Squint.eyelidsLowerUpDown", "EyelidsLowerUpDown", 1f))),
			R("look_down", C("LidFollow", PE("e.look_down.LidFollow.eyesWiden", "EyesWiden", 1f), PE("e.look_down.LidFollow.eyesRelax", "EyesRelax", 1f))),
			R("look_out",
				C("Brow", PE("e.look_out.Brow.browOuterUpDown", "BrowOuterUp-Down", 0.2f)),
				C("LidReflex", PE("e.look_out.LidReflex.eyelidsUpperUp", "EyelidsUpperUp", 1f), PE("e.look_out.LidReflex.eyesWiden", "EyesWiden", 1f))),
			R("look_in",
				C("Brow", PE("e.look_in.Brow.browInnerUpDown", "BrowInnerUp-Down", 0.2f)),
				C("LidReflex", PE("e.look_in.LidReflex.eyelidsUpperUp", "EyelidsUpperUp", 1f), PE("e.look_in.LidReflex.eyesWiden", "EyesWiden", 1f))),
			R("look_up",
				C("Brow", PE("e.look_up.Brow.browUpDown", "BrowUp-Down", 1f)),
				C("LidFollow", PE("e.look_up.LidFollow.eyelidsLowerUpDown", "EyelidsLowerUpDown", 1f), PE("e.look_up.LidFollow.eyelidsUpperUp", "EyelidsUpperUp", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));

	}
}
