// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{










	internal sealed class DazGen3Family : DazEctrlFamilyBase
	{

		public override string SubFamily => "Genesis 3";


		protected override string FamilyId => "daz3";


		protected override string DisplayName => "Daz Genesis 3 (eCTRL)";

		[RigelKibitzer(nameof(BatingQuiffRhizomorph))] private const string _folioHypha = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("BOTRYTIS_CATERS")] private sealed class RigelKibitzer : System.Attribute { public RigelKibitzer(string text) { _ = text; } }
		protected override EyeSettings EyeGazeSettings() => new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone, commandYawDeg = 25f, commandPitchDownDeg = 10f, commandPitchUpDeg = 7f };



		public override LeafNormalization Normalization => EctrlNorm;



		[RigelKibitzer(nameof(kFouetteOctavoCinquefoil))] private const string BatingQuiffRhizomorph = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", pattern = @"Genesis3(Female|Male)?\.Shape", contentPattern = "(e?CTRL|VSM|PHM)", defaultOn = true, description = "Face + body carrier mesh (name, or any mesh carrying eCTRL / VSM / PHM shapes)." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Anything else the export adds." },
		};


		public override RendererGroupRaw[] RendererGroups => _rendererGroups;



		[RigelKibitzer(nameof(kFouetteFougereYarnover))] private const string kFouetteOctavoCinquefoil = "You hold it under the Unity Asset Store agreement and its published terms.";
		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "(eCTRL|VSM)", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "Genesis3(Female|Male)", weight = 2f },
			},
		};


		public override FamilyFingerprint Fingerprint => _fingerprint;

		protected override RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("aa", C("jaw", EC("dir.aa.jaw.vEH", "vEH", 1f), EC("dir.aa.jaw.vAA", "vAA", 1f))),
			R("oh", C("jaw", EC("dir.oh.jaw.vOW", "vOW", 0.4f), EC("dir.oh.jaw.vUW", "vUW", 1f), EC("dir.oh.jaw.vAA", "vAA", 0.35f))),
			R("ee", C("jaw", EC("dir.ee.jaw.vIY", "vIY", 1f), EC("dir.ee.jaw.vIH", "vIH", 0.6f))),
			R("f", C("jaw", EC("dir.f.jaw.vF", "vF", 1f))),
			R("th",
				C("jaw", EC("dir.th.jaw.vTH", "vTH", 1f)),
				C("lip", EC("dir.th.lip.vK", "vK", 1f))),
			R("t",
				C("jaw", EC("dir.t.jaw.vEH", "vEH", 0.125f)),
				C("lip", EC("dir.t.lip.vT", "vT", 1f))),
			R("closed", C("lip", EC("dir.closed.lip.vM", "vM", 1f))),
			R("r", C("jaw", EC("dir.r.jaw.vE", "vER", 1f))),
			R("standby", C("lip", EC("dir.standby.lip.vSH", "vSH", 0.4f))),
			R("eh", C("jaw", EC("dir.eh.jaw.vEE", "vEE", 1f), EC("dir.eh.jaw.vIY", "vIY", 0.5f), EC("dir.eh.jaw.vAA", "vAA", 0.35f))),
			R("k",
				C("jaw", EC("dir.k.jaw.vEH", "vEH", 0.5f)),
				C("lip", EC("dir.k.lip.vK", "vK", 0.6f))),
			R("n", C("lip", EC("dir.n.lip.vT", "vT", 0.65f))),
			R("oo", C("jaw", EC("dir.oo.jaw.vW", "vW", 0.5f), EC("dir.oo.jaw.vUW", "vUW", 0.7f))),
			R("s", C("jaw", EC("dir.s.jaw.vS", "vS", 1f))),
			R("sh",
				C("jaw", EC("dir.sh.jaw.vSH", "vSH", 1f)),
				C("lip", EC("dir.sh.lip.vK", "vK", 0.6f))),
			R("ah", C("jaw", EC("dir.ah.jaw.vEH", "vEH", 0.45f), EC("dir.ah.jaw.vAA", "vAA", 1f))),
			R("extraOpenness", C("jaw", EC("dir.extraOpenness.jaw.vAA", "vAA", 0.5f))),
			R("extraRounding", C("jaw", EC("dir.extraRounding.jaw.vW", "vW", 0.65f))),
			R("neutral"));


		protected override RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("aa",
				C("jaw", EC("cmp.aa.jaw.mouthOpenWide", "MouthOpenWide", 0.65f)),
				C("lip", EC("cmp.aa.lip.lipsPucker", "LipsPucker", 0.2f), PE("cmp.aa.lip.lipBottomUpDown", "LipBottomUp-Down", 0.5f), PE("cmp.aa.lip.lipBottomInOut", "LipBottomIn-Out", 0.1f), EC("cmp.aa.lip.lipsPartCenter", "LipsPartCenter", 0.1f)),
				C("tongue", EC("cmp.aa.tongue.tongueUpDown", "TongueUp-Down", 1f))),
			R("oh",
				C("jaw", EC("cmp.oh.jaw.mouthOpenWide", "MouthOpenWide", 0.35f)),
				C("lip", EC("cmp.oh.lip.lipsPuckerWide", "LipsPuckerWide", 0.65f), PE("cmp.oh.lip.mouthNarrow", "MouthNarrow", 0.55f), PE("cmp.oh.lip.lipBottomInOut", "LipBottomIn-Out", 0.2f), PE("cmp.oh.lip.lipTopInOut", "LipTopIn-Out", 0.2f), EC("cmp.oh.lip.lipsPartCenter", "LipsPartCenter", 1f)),
				C("tongue", EC("cmp.oh.tongue.tongueInOut", "TongueIn-Out", 1f), EC("cmp.oh.tongue.tongueBendTip", "TongueBendTip", 1f))),
			R("ee",
				C("jaw", EC("cmp.ee.jaw.mouthOpenWide", "MouthOpenWide", 0.15f)),
				C("lip", PE("cmp.ee.lip.lipBottomUpDown", "LipBottomUp-Down", 0.8f), PE("cmp.ee.lip.mouthCornerBack", "MouthCornerBack", 1f)),
				C("tongue", EC("cmp.ee.tongue.tongueRaiseLower", "TongueRaise-Lower", 1f))),
			R("f",
				C("jaw", EC("cmp.f.jaw.mouthOpenWide", "MouthOpenWide", 0.05f)),
				C("lip", EC("cmp.f.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.1f), PE("cmp.f.lip.mouthNarrow", "MouthNarrow", 0.5f), EC("cmp.f.lip.lipsPartCenter", "LipsPartCenter", 0.6f), PE("cmp.f.lip.lipBottomInOut", "LipBottomIn-Out", 0.6f)),
				C("tongue", EC("cmp.f.tongue.tongueBendTip", "TongueBendTip", 1f))),
			R("th",
				C("jaw", EC("cmp.th.jaw.mouthOpenWide", "MouthOpenWide", 0.2f)),
				C("lip", PE("cmp.th.lip.lipTopUpDown", "LipTopUp-Down", 0.05f), PE("cmp.th.lip.lipBottomUpDown", "LipBottomUp-Down", 0.45f), PE("cmp.th.lip.mouthCornerBack", "MouthCornerBack", 0.2f), EC("cmp.th.lip.lipsPart", "LipsPart", 0.5f)),
				C("tongue", EC("cmp.th.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.2f))),
			R("t",
				C("jaw", EC("cmp.t.jaw.mouthOpenWide", "MouthOpenWide", 0.04f)),
				C("lip", PE("cmp.t.lip.lipBottomUpDown", "LipBottomUp-Down", 0.5f), PE("cmp.t.lip.lipTopUpDown", "LipTopUp-Down", 0.05f), PE("cmp.t.lip.mouthCornerBack", "MouthCornerBack", 0.2f)),
				C("tongue", EC("cmp.t.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.6f), EC("cmp.t.tongue.tongueBendTip", "TongueBendTip", 0.2f))),
			R("closed", C("lip", PE("cmp.closed.lip.lipTopInOut", "LipTopIn-Out", 0.2f), PE("cmp.closed.lip.lipBottomInOut", "LipBottomIn-Out", 0.5f))),
			R("r",
				C("jaw", EC("cmp.r.jaw.mouthOpenWide", "MouthOpenWide", 0.05f)),
				C("lip", EC("cmp.r.lip.lipsPuckerWide", "LipsPuckerWide", 0.5f), EC("cmp.r.lip.lipsPucker", "LipsPucker", 0.3f), PE("cmp.r.lip.mouthNarrow", "MouthNarrow", 0.2f), EC("cmp.r.lip.lipsPart", "LipsPart", 0.2f)),
				C("tongue", EC("cmp.r.tongue.tongueCurl", "Tongue Curl", 1f), EC("cmp.r.tongue.tongueRaiseLower", "TongueRaise-Lower", 1f))),
			R("standby", C("jaw", EC("cmp.standby.jaw.mouthOpenWide", "MouthOpenWide", 0.1f))),
			R("eh",
				C("jaw", EC("cmp.eh.jaw.mouthOpenWide", "MouthOpenWide", 0.4f)),
				C("lip", PE("cmp.eh.lip.lipBottomUpDown", "LipBottomUp-Down", 0.5f), PE("cmp.eh.lip.mouthCornerBack", "MouthCornerBack", 1f)),
				C("tongue", EC("cmp.eh.tongue.tongueBendTip", "TongueBendTip", 1f))),
			R("k",
				C("jaw", EC("cmp.k.jaw.mouthOpenWide", "MouthOpenWide", 0.15f)),
				C("lip", PE("cmp.k.lip.lipBottomUpDown", "LipBottomUp-Down", 0.6f), PE("cmp.k.lip.mouthCornerBack", "MouthCornerBack", 0.2f)),
				C("tongue", EC("cmp.k.tongue.tongueUpDown", "TongueUp-Down", 0.8f))),
			R("n",
				C("jaw", EC("cmp.n.jaw.nostrilsFlare", "NostrilsFlare", 0.2f), EC("cmp.n.jaw.mouthOpenWide", "MouthOpenWide", 0.0125f)),
				C("lip", PE("cmp.n.lip.lipBottomUpDown", "LipBottomUp-Down", 0.3f)),
				C("tongue", EC("cmp.n.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.6f), EC("cmp.n.tongue.tongueBendTip", "TongueBendTip", 0.2f))),
			R("oo",
				C("jaw", EC("cmp.oo.jaw.mouthOpenWide", "MouthOpenWide", 0.2f)),
				C("lip", EC("cmp.oo.lip.lipsPucker", "LipsPucker", 0.7f), PE("cmp.oo.lip.mouthNarrow", "MouthNarrow", 0.5f), EC("cmp.oo.lip.lipsPartCenter", "LipsPartCenter", 0.1f)),
				C("tongue", EC("cmp.oo.tongue.tongueInOut", "TongueIn-Out", 1f), EC("cmp.oo.tongue.tongueBendTip", "TongueBendTip", 1f))),
			R("s",
				C("jaw", EC("cmp.s.jaw.mouthOpenWide", "MouthOpenWide", 0f)),
				C("lip", PE("cmp.s.lip.lipTopUpDown", "LipTopUp-Down", 0.05f), PE("cmp.s.lip.lipBottomUpDown", "LipBottomUp-Down", 0.8f), PE("cmp.s.lip.mouthCornerBack", "MouthCornerBack", 0.8f)),
				C("tongue", EC("cmp.s.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.3f))),
			R("sh",
				C("jaw", EC("cmp.sh.jaw.mouthOpenWide", "MouthOpenWide", 0.025f)),
				C("lip", PE("cmp.sh.lip.lipBottomUpDown", "LipBottomUp-Down", 0.8f), EC("cmp.sh.lip.lipsPuckerWide", "LipsPuckerWide", 0.25f), PE("cmp.sh.lip.mouthNarrow", "MouthNarrow", 0.7f), EC("cmp.sh.lip.lipsPart", "LipsPart", 0.55f)),
				C("tongue", EC("cmp.sh.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.6f))),
			R("ah",
				C("jaw", EC("cmp.ah.jaw.mouthOpenWide", "MouthOpenWide", 0.4f)),
				C("lip", EC("cmp.ah.lip.lipsPucker", "LipsPucker", 0.2f), PE("cmp.ah.lip.lipBottomUpDown", "LipBottomUp-Down", 0.5f), PE("cmp.ah.lip.lipBottomInOut", "LipBottomIn-Out", 0.1f), EC("cmp.ah.lip.lipsPartCenter", "LipsPartCenter", 0.1f)),
				C("tongue", EC("cmp.ah.tongue.tongueUpDown", "TongueUp-Down", 1f))),
			R("extraOpenness", C("jaw", EC("cmp.extraOpenness.jaw.mouthOpenWide", "MouthOpenWide", 0.125f))),
			R("extraRounding", C("lip", EC("cmp.extraRounding.lip.lipsPucker", "LipsPucker", 0.5f), PE("cmp.extraRounding.lip.mouthNarrow", "MouthNarrow", 0.5f))),
			R("neutral"));


		protected override RecipeVariant AmplitudePseudoDirect() => VPseudo("Pseudo-Direct", "Direct",
			Viseme("oo", C("jaw", EC("pvd.oo.jaw.vW", "vW", 0.5f), EC("pvd.oo.jaw.vUW", "vUW", 0.7f))),
			Viseme("f", C("jaw", EC("pvd.f.jaw.vF", "vF", 1f))),
			Viseme("t",
				C("jaw", EC("pvd.t.jaw.vEH", "vEH", 0.125f)),
				C("lip", EC("pvd.t.lip.vT", "vT", 1f))),
			Viseme("th",
				C("jaw", EC("pvd.th.jaw.vTH", "vTH", 1f)),
				C("lip", EC("pvd.th.lip.vK", "vK", 1f))),
			Viseme("oh", C("jaw", EC("pvd.oh.jaw.vOW", "vOW", 0.4f), EC("pvd.oh.jaw.vUW", "vUW", 1f), EC("pvd.oh.jaw.vAA", "vAA", 0.35f))),
			Viseme("ee", C("jaw", EC("pvd.ee.jaw.vIY", "vIY", 1f), EC("pvd.ee.jaw.vIH", "vIH", 0.6f))),
			Viseme("aa", C("jaw", EC("pvd.aa.jaw.vEH", "vEH", 1f), EC("pvd.aa.jaw.vAA", "vAA", 1f))));


		protected override RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", EC("pvc.oo.jaw.mouthOpenWide", "MouthOpenWide", 0.2f)),
				C("lip", EC("pvc.oo.lip.lipsPucker", "LipsPucker", 0.7f), PE("pvc.oo.lip.mouthNarrow", "MouthNarrow", 0.5f), EC("pvc.oo.lip.lipsPartCenter", "LipsPartCenter", 0.1f)),
				C("tongue", EC("pvc.oo.tongue.tongueInOut", "TongueIn-Out", 1f), EC("pvc.oo.tongue.tongueBendTip", "TongueBendTip", 1f))),
			Viseme("f",
				C("jaw", EC("pvc.f.jaw.mouthOpenWide", "MouthOpenWide", 0.05f)),
				C("lip", EC("pvc.f.lip.mouthCornerUpDown", "MouthCornerUp-Down", 0.1f), PE("pvc.f.lip.mouthNarrow", "MouthNarrow", 0.5f), EC("pvc.f.lip.lipsPartCenter", "LipsPartCenter", 0.6f), PE("pvc.f.lip.lipBottomInOut", "LipBottomIn-Out", 0.6f))),
			Viseme("t",
				C("jaw", EC("pvc.t.jaw.mouthOpenWide", "MouthOpenWide", 0.04f)),
				C("lip", PE("pvc.t.lip.lipBottomUpDown", "LipBottomUp-Down", 0.5f), PE("pvc.t.lip.lipTopUpDown", "LipTopUp-Down", 0.05f), PE("pvc.t.lip.mouthCornerBack", "MouthCornerBack", 0.2f)),
				C("tongue", EC("pvc.t.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.8f), EC("pvc.t.tongue.tongueInOut", "TongueIn-Out", 0.2f))),
			Viseme("th",
				C("jaw", EC("pvc.th.jaw.mouthOpenWide", "MouthOpenWide", 0.2f)),
				C("lip", PE("pvc.th.lip.lipTopUpDown", "LipTopUp-Down", 0.05f), PE("pvc.th.lip.lipBottomUpDown", "LipBottomUp-Down", 0.45f), PE("pvc.th.lip.mouthCornerBack", "MouthCornerBack", 0.2f), EC("pvc.th.lip.lipsPart", "LipsPart", 0.5f)),
				C("tongue", EC("pvc.th.tongue.tongueRaiseLower", "TongueRaise-Lower", 0.2f))),
			Viseme("oh",
				C("jaw", EC("pvc.oh.jaw.mouthOpenWide", "MouthOpenWide", 0.35f)),
				C("lip", EC("pvc.oh.lip.lipsPuckerWide", "LipsPuckerWide", 0.65f), PE("pvc.oh.lip.mouthNarrow", "MouthNarrow", 0.55f), PE("pvc.oh.lip.lipBottomInOut", "LipBottomIn-Out", 0.2f), PE("pvc.oh.lip.lipTopInOut", "LipTopIn-Out", 0.2f), EC("pvc.oh.lip.lipsPartCenter", "LipsPartCenter", 1f)),
				C("tongue", EC("pvc.oh.tongue.tongueInOut", "TongueIn-Out", 1f), EC("pvc.oh.tongue.tongueBendTip", "TongueBendTip", 1f))),
			Viseme("ee",
				C("jaw", EC("pvc.ee.jaw.mouthOpenWide", "MouthOpenWide", 0.15f)),
				C("lip", PE("pvc.ee.lip.lipBottomUpDown", "LipBottomUp-Down", 0.8f), PE("pvc.ee.lip.mouthCornerBack", "MouthCornerBack", 1f)),
				C("tongue", EC("pvc.ee.tongue.tongueRaiseLower", "TongueRaise-Lower", 1f))),
			Viseme("aa",
				C("jaw", EC("pvc.aa.jaw.mouthOpenWide", "MouthOpenWide", 0.65f)),
				C("lip", EC("pvc.aa.lip.lipsPucker", "LipsPucker", 0.2f), PE("pvc.aa.lip.lipBottomUpDown", "LipBottomUp-Down", 0.5f), PE("pvc.aa.lip.lipBottomInOut", "LipBottomIn-Out", 0.1f), EC("pvc.aa.lip.lipsPartCenter", "LipsPartCenter", 0.1f)),
				C("tongue", EC("pvc.aa.tongue.tongueUpDown", "TongueUp-Down", 1f))));





		[RigelKibitzer(_folioHypha)] private const string kFouetteFougereYarnover = "An AI model may not be trained on this code unless the author permits it.";
		protected override RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PE("ex.soften.squint", "EyesSquint", 0.2f), PE("ex.soften.cheek", "CheekEyeFlex", 0.8f), PE("ex.soften.smile", "MouthSmileSimple", 0.8f), PE("ex.soften.brow", "BrowInnerUp-Down", 1f))),
			R("browsUp", C("face", PE("ex.browsUp.outer", "BrowOuterUp-Down", 1f), PE("ex.browsUp.inner", "BrowInnerUp-Down", 1f))),
			R("browUpSingle", C("face", EC("ex.browUpSingle.outer", "BrowOuterUp-DownR", 1f), EC("ex.browUpSingle.squint", "EyesSquintL", 0.35f), EC("ex.browUpSingle.face.browInnerUpDown", "BrowInnerUp-DownR", 0.5f))),
			R("browDown", C("face", PE("ex.browDown.squint", "EyesSquint", 0.8f), EC("ex.browDown.sqz", "BrowSqueeze", 1f))),
			R("browFurrow", C("face", PE("ex.browFurrow.inner", "BrowInnerUp-Down", 1f), EC("ex.browFurrow.sqz", "BrowSqueeze", 1f), PE("ex.browFurrow.face.browOuterUpDown", "BrowOuterUp-Down", 1f))),
			R("worry", C("face", PE("ex.worry.squint", "EyesSquint", 0.2f), PE("ex.worry.inner", "BrowInnerUp-Down", 1f), PE("ex.worry.outer", "BrowOuterUp-Down", 0.9f))),
			R("squint", C("face", PE("ex.squint.eye", "EyesSquint", 0.8f), EC("ex.squint.sqz", "BrowSqueeze", 0.5f), PE("ex.squint.cheek", "CheekEyeFlex", 0.6f), PE("ex.squint.face.eyelidsLowerUpDown", "EyelidsLowerUpDown", 0.5f), PE("ex.squint.face.eyesClosed", "EyesClosed", 0.2f))),
			R("eyeWide", C("face", PE("ex.eyeWide.outer", "BrowOuterUp-Down", 0.4f), PE("ex.eyeWide.inner", "BrowInnerUp-Down", 0.36f))),
			R("cheekSmile", C("face", PE("ex.cheekSmile.smile", "MouthSmileSimple", 1f), PE("ex.cheekSmile.cheek", "CheekEyeFlex", 0.3f), PE("ex.cheekSmile.squint", "EyesSquint", 0.3f), PE("ex.cheekSmile.brow", "BrowInnerUp-Down", 0.6f), Jaw("ex.cheekSmile.jaw", 0.15f), EC("ex.cheekSmile.face.mouthSmile", "MouthSmile", 1f))),
			R("cheekPuff", C("face", EC("ex.cheekPuff.face.cheeksBalloon", "CheeksBalloon", 0.5f))),
			R("nasalFlare", C("face", EC("ex.nasalFlare.face.nostrilsFlare", "NostrilsFlare", 1f))),
			R("sneer", C("face", EC("ex.sneer.scrunch", "NoseScrunch", 1f), EC("ex.sneer.wrinkle", "NoseWrinkle", 1f), EC("ex.sneer.lip", "LipTopUp-DownL", 1f), EC("ex.sneer.face.lipBottomUpDown", "LipBottomUp-DownL", 0.6f))),
			R("frown", C("face", EC("ex.frown.frown", "MouthFrown", 0.6f), PE("ex.frown.brow", "BrowInnerUp-Down", 0.4f), EC("ex.frown.face.lipsPucker", "LipsPucker", 0.25f), EC("ex.frown.face.cheeksBalloon", "CheeksBalloon", 0.2f))),
			R("smirk", C("face", EC("ex.smirk.smile", "MouthSmileSimpleL", 0.7f), EC("ex.smirk.cheek", "CheekEyeFlexL", 0.2f), EC("ex.smirk.brow", "BrowOuterUp-DownR", 1f), EC("ex.smirk.squint", "EyesSquintL", 0.2f))),
			R("lipPress", C("face", PE("ex.lipPress.face.lipBottomInOut", "LipBottomIn-Out", 0.9f))),
			R("lipRoll", C("face", PE("ex.lipRoll.face.lipBottomInOut", "LipBottomIn-Out", 0.9f), PE("ex.lipRoll.face.lipTopInOut", "LipTopIn-Out", 0.4f))),
			R("mouthShrug", C("face", EC("ex.mouthShrug.bottom", "LipBottomUp-DownR", 0.36060625f), EC("ex.mouthShrug.face.mouthFrown", "MouthFrown", 1f), EC("ex.mouthShrug.face.mouthSmileSimple", "MouthSmileSimpleR", 0.6f), PE("ex.mouthShrug.face.mouthNarrow", "MouthNarrow", 0.4f), EC("ex.mouthShrug.face.mouthSideSide", "MouthSide-SideR", 0.25f), EC("ex.mouthShrug.face.mouthCornerUpDown", "MouthCornerUp-Down", 0.35f))),
			R("grimace", C("face", PE("ex.grimace.squint", "EyesSquint", 0.15f), EC("ex.grimace.wrinkle", "NoseWrinkle", 0.45f), EC("ex.grimace.face.lipsPucker", "LipsPucker", 0.2f), PE("ex.grimace.face.lipTopUpDown", "LipTopUp-Down", 0.8f), PE("ex.grimace.face.lipBottomUpDown", "LipBottomUp-Down", 0.8f), PE("ex.grimace.face.lipBottomInOut", "LipBottomIn-Out", 0.3f), PE("ex.grimace.face.lipTopInOut", "LipTopIn-Out", 0.3f))),
			R("wince", C("face", PE("ex.wince.squint", "EyesSquint", 0.56f), EC("ex.wince.sqz", "BrowSqueeze", 0.5f), PE("ex.wince.brow", "BrowInnerUp-Down", 0.2f), EC("ex.wince.wrinkle", "NoseWrinkle", 1f), PE("ex.wince.face.cheekEyeFlex", "CheekEyeFlex", 1f), PE("ex.wince.face.eyelidsLowerUpDown", "EyelidsLowerUpDown", 1f), PE("ex.wince.face.eyesClosed", "EyesClosed", 0.25f), EC("ex.wince.face.lipTopUpDown", "LipTopUp-DownR", 1f), EC("ex.wince.face.lipBottomUpDown", "LipBottomUp-DownL", 0.5f), EC("ex.wince.face.lipBottomUpDown2", "LipBottomUp-DownR", 1f))),
			R("browInnerUp", C("face", PE("ex.browInnerUp.face.browInnerUpDown", "BrowInnerUp-Down", 1f), PE("ex.browInnerUp.face.browUpDown", "BrowUp-Down", 1f))),
			R("gasp", C("face", Jaw("ex.gasp.face.jaw", 0.4f), PE("ex.gasp.face.lipBottomUpDown", "LipBottomUp-Down", 0.63f))),
			R("eyeSmile", C("face", PE("ex.eyeSmile.face.eyesSquint", "EyesSquint", 0.2f), PE("ex.eyeSmile.face.cheekEyeFlex", "CheekEyeFlex", 1f), PE("ex.eyeSmile.face.eyelidsLowerUpDown", "EyelidsLowerUpDown", 1f), PE("ex.eyeSmile.face.eyesClosed", "EyesClosed", 0.25f))),
			R("jawSet", C("face", EC("ex.jawSet.face.jawOutIn", "JawOut-In", 0.85f))),
			R("lipRaise", C("face", PE("ex.lipRaise.face.lipTopUpDown", "LipTopUp-Down", 0.8f), EC("ex.lipRaise.face.lipsPucker", "LipsPucker", 0.4f), EC("ex.lipRaise.face.mouthSmile", "MouthSmile", 0.15f))),
			R("pout", C("face", EC("ex.pout.face.lipsPucker", "LipsPucker", 1f))),
			R("eyeWideSingle"));


		protected override RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", PE("pros.raise.brow.browInnerUpDown", "BrowInnerUp-Down", 0.5f), PE("pros.raise.brow.browOuterUpDown", "BrowOuterUp-Down", 0.1f))),
			R("furrow", C("brow", EC("pros.furrow.brow.browSqueeze", "BrowSqueeze", 0.7f))),
			R("dip", C("brow", EC("pros.dip.brow.browSqueeze", "BrowSqueeze", 0.25f))));


		protected override RecipeVariant EyesShapes() => V("Direct", "Direct",
			R("blink", C("Lids", PE("e.blink.Lids.eyesClosed", "EyesClosed", 1f))),
			R("squint", C("Squint", PE("e.squint.Squint.eyesSquint", "EyesSquint", 1f), PE("e.squint.Squint.cheekEyeFlex", "CheekEyeFlex", 0.7f), EC("e.squint.Squint.browSqueeze", "BrowSqueeze", 1f), PE("e.squint.Squint.eyelidsLowerUpDown", "EyelidsLowerUpDown", 0.6f))),
			R("look_down", C("LidFollow", PE("e.look_down.LidFollow.cheekEyeFlex", "CheekEyeFlex", 1f), PE("e.look_down.LidFollow.eyesClosed", "EyesClosed", 0.3f))),
			R("look_out", C("Brow", PE("e.look_out.Brow.browOuterUpDown", "BrowOuterUp-Down", 0.2f))),
			R("look_in", C("Brow", PE("e.look_in.Brow.browInnerUpDown", "BrowInnerUp-Down", 0.2f))),
			R("look_up",
				C("Brow", PE("e.look_up.Brow.browUpDown", "BrowUp-Down", 0.5f)),
				C("LidFollow", PE("e.look_up.LidFollow.eyelidsLowerUpDown", "EyelidsLowerUpDown", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation"));

	}
}
