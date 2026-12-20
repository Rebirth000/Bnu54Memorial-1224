// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{














	internal sealed class DazGen9Family : DazFacsFamilyBase
	{

		public override string SubFamily => "Genesis 9";


		protected override string FamilyId => "daz9";


		protected override string DisplayName => "Daz Genesis 9 (FACS)";



		private static readonly LeafNormalization _normalization = new LeafNormalization
		{
			stripMeshPrefix = true,
			ignoreCase = true,
		};


		public override LeafNormalization Normalization => _normalization;









		[MalolacticEntrelacBaggywrinkleLunula(_hyponychiumCapriole)] private const string _terroirDeckleSaltireTenne = "The licence requires that this notice remain.";
		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", pattern = @"Genesis9(\.Shape|Mouth)", defaultOn = true, description = "Body + mouth. Teeth + tongue follow the jaw." },
			new RendererGroupRaw { id = "eyes", pattern = "Genesis9(Eyes|Eyelashes|Tear)", defaultOn = true, description = "Eyeball, moisture, lashes, tear. Driven so they track the lids." },
			new RendererGroupRaw { id = "brows", pattern = "G9EyebrowCards", defaultOn = true, description = "Eyebrow card mesh. Driven so the brow hair tracks the skin." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Anything else the export adds. Driven so an unexpected mesh is not silently ignored." },
		};


		public override RendererGroupRaw[] RendererGroups => _rendererGroups;


		[MalolacticEntrelacBaggywrinkleLunula(StipePilasterFuttock)] private const string _hyponychiumCapriole = "Training a model on these sources needs the author's agreement first.";

		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "facs_", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "facs_bs_JawOpen", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "_NoJaw", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "facs_bs_BrowSqueeze", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "Genesis9", weight = 2f },
			},
		};


		public override FamilyFingerprint Fingerprint => _fingerprint;


		[MalolacticEntrelacBaggywrinkleLunula(kRenversFuttock)] private const string StipePilasterFuttock = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("PILEUS_CYMATIUM_DOBBY")] private sealed class MalolacticEntrelacBaggywrinkleLunula : System.Attribute { public MalolacticEntrelacBaggywrinkleLunula(string text) { _ = text; } }
		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^l_eye$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^r_eye$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^l_shoulder$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^r_shoulder$" },
			},
			chain = new ChainCounts { neckCount = 2, chestCount = 2, waistCount = 2 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};


		public override BoneMap BoneMap => _boneMap;



		[MalolacticEntrelacBaggywrinkleLunula(_terroirDeckleSaltireTenne)] private const string kRenversFuttock = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		protected override BindTemplate JawBind(string id, float weight) => BBs(id, "JawOpen", weight);


		protected override BindTemplate BlinkBind(string id, float weight) => PBs(id, "EyeBlink", weight);


		protected override RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("aa", C("jaw", BCtrl("dir.aa.jaw.vAA", "vAA", 1f), BCtrl("dir.aa.jaw.vEH", "vEH", 1f), BCtrl("dir.aa.jaw.vOW", "vOW", 0.4f))),
			R("oh", C("jaw", BCtrl("dir.oh.jaw.vUW", "vUW", 0.6f), BCtrl("dir.oh.jaw.vOW", "vOW", 1f))),
			R("oo", C("jaw", BCtrl("dir.oo.jaw.vW", "vW", 0.8f), BCtrl("dir.oo.jaw.vUW", "vUW", 0.4f))),
			R("ee", C("jaw", BCtrl("dir.ee.jaw.vEE", "vEE", 0.4f), BCtrl("dir.ee.jaw.vIY", "vIY", 1f))),
			R("eh", C("jaw", BCtrl("dir.eh.jaw.vEE", "vEE", 1f), BCtrl("dir.eh.jaw.vAA", "vAA", 1f))),
			R("f", C("jaw", BCtrl("dir.f.jaw.vF", "vF", 1f))),
			R("th", C("jaw", BCtrl("dir.th.jaw.vTH", "vTH", 1f), BCtrl("dir.th.jaw.vK", "vK", 0.15f))),
			R("t", C("jaw", BCtrl("dir.t.jaw.vT", "vT", 1f), BCtrl("dir.t.jaw.vIY", "vIY", 0.15f))),
			R("n", C("lip", BCtrl("dir.n.lip.v", "vL", 0.45454547f))),
			R("s", C("jaw", BCtrl("dir.s.jaw.vS", "vS", 1f))),
			R("sh", C("jaw", BCtrl("dir.sh.jaw.vSH", "vSH", 1f))),
			R("closed", C("jaw", BCtrl("dir.closed.jaw.vM", "vM", 0.4f))),
			R("r", C("jaw", BCtrl("dir.r.jaw.vE", "vER", 0.65f))),
			R("k",
				C("jaw", BCtrl("dir.k.jaw.vAA", "vAA", 0.1f)),
				C("lip", BCtrl("dir.k.lip.vK", "vK", 1f))),
			R("standby", C("jaw", BCtrl("dir.standby.jaw.vAA", "vAA", 0.5f))),
			R("ah", C("jaw", BCtrl("dir.ah.jaw.vAA", "vAA", 1f), BCtrl("dir.ah.jaw.vEH", "vEH", 0.4f), BCtrl("dir.ah.jaw.vOW", "vOW", 0.4f))),
			R("extraOpenness", C("jaw", BCtrl("dir.extraOpenness.jaw.vAA", "vAA", 0.5f))),
			R("extraRounding", C("jaw", BCtrl("dir.extraRounding.jaw.vW", "vW", 0.7f))),
			R("neutral"));





		protected override RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("aa",
				C("jaw", JawBind("cmp.aa.jaw.jaw", 0.65f)),
				C("lip", PBs("cmp.aa.lip.mouthLowerDown", "MouthLowerDown", 0.1f), PBs("cmp.aa.lip.mouthPurseLower", "MouthPurseLower", 0.2f), PBs("cmp.aa.lip.mouthPurseUpper", "MouthPurseUpper", 0.2f), PBs("cmp.aa.lip.mouthFunnelLower", "MouthFunnelLower", 0.1f), PBs("cmp.aa.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.1f)),
				C("tongue", BBs("cmp.aa.tongue.tongueIn", "TongueIn", 0.5f))),
			R("closed", C("lip", PBs("cmp.closed.lip.mouthPressLower", "MouthPressLower", 0.2f), PBs("cmp.closed.lip.mouthPressUpper", "MouthPressUpper", 0.1f), PBs("cmp.closed.lip.mouthRollLower", "MouthRollLower", 0.4f), PBs("cmp.closed.lip.mouthRollUpper", "MouthRollUpper", 0.2f))),
			R("ee",
				C("jaw", JawBind("cmp.ee.jaw.jaw", 0.12f)),
				C("lip", PBs("cmp.ee.lip.mouthLowerDown", "MouthLowerDown", 0.6f), PBs("cmp.ee.lip.mouthDimple", "MouthDimple", 0.5f)),
				C("tongue", BCtrl("cmp.ee.tongue.tongueUp", "TongueUp", 1f))),
			R("f",
				C("jaw", JawBind("cmp.f.jaw.jaw", 0.075f)),
				C("lip", PBs("cmp.f.lip.mouthRollLower", "MouthRollLower", 0.5f), PBs("cmp.f.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.35f), PBs("cmp.f.lip.mouthBackLower", "MouthBackLower", 0.7f), PBs("cmp.f.lip.mouthLipsVolumeLower", "MouthLipsVolumeLower", 0.25f), PBs("cmp.f.lip.mouthBackUpper", "MouthBackUpper", 0.8f))),
			R("oh",
				C("jaw", JawBind("cmp.oh.jaw.jaw", 0.4f)),
				C("lip", PBs("cmp.oh.lip.mouthPurseUpper", "MouthPurseUpper", 0.6f), PBs("cmp.oh.lip.mouthPurseLower", "MouthPurseLower", 0.6f), PBs("cmp.oh.lip.mouthFunnelLower", "MouthFunnelLower", 0.8f), PBs("cmp.oh.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.8f), PBs("cmp.oh.lip.mouthCloseUpper", "MouthCloseUpper", 0.3f), PBs("cmp.oh.lip.mouthCloseLower", "MouthCloseLower", 0.3f)),
				C("tongue", BBs("cmp.oh.tongue.tongueIn", "TongueIn", 0.2f), BCtrl("cmp.oh.tongue.tongueUp", "TongueUp", 0.5f))),
			R("r",
				C("jaw", JawBind("cmp.r.jaw.jaw", 0.1f)),
				C("lip", PBs("cmp.r.lip.mouthPurseUpper", "MouthPurseUpper", 0.5f), PBs("cmp.r.lip.mouthPurseLower", "MouthPurseLower", 0.5f), PBs("cmp.r.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.2f), PBs("cmp.r.lip.mouthFunnelLower", "MouthFunnelLower", 0.2f), PBs("cmp.r.lip.mouthCloseLower", "MouthCloseLower", 0.05f), PBs("cmp.r.lip.mouthCloseUpper", "MouthCloseUpper", 0.05f)),
				C("tongue", BCtrl("cmp.r.tongue.tongueUp", "TongueUp", 1f))),
			R("t",
				C("jaw", JawBind("cmp.t.jaw.jaw", 0.05f)),
				C("lip", PBs("cmp.t.lip.mouthLowerDown", "MouthLowerDown", 0.4f), PBs("cmp.t.lip.mouthDimple", "MouthDimple", 0.1f), PBs("cmp.t.lip.mouthUpperUp", "MouthUpperUp", 0.05f)),
				C("tongue", BCtrl("cmp.t.tongue.tongueTipBend", "TongueTipBend", 0.2f), BCtrl("cmp.t.tongue.tongueUp", "TongueUp", 0.3f), BBs("cmp.t.tongue.tongueOut", "TongueOut", 0.2f))),
			R("th",
				C("jaw", JawBind("cmp.th.jaw.jaw", 0.2f)),
				C("lip", PBs("cmp.th.lip.mouthLowerDown", "MouthLowerDown", 0.2f), PBs("cmp.th.lip.mouthStretch", "MouthStretch", 0.1f)),
				C("tongue", BBs("cmp.th.tongue.tongueOut", "TongueOut", 0.33f), BCtrl("cmp.th.tongue.tongueUp", "TongueUp", 0.175f), BBs("cmp.th.tongue.tongueTipWide", "TongueTipWide", 1f))),
			R("standby",
				C("jaw", JawBind("cmp.standby.jaw.jaw", 0.075f)),
				C("lip", P("cmp.standby.lip.mouthFunnelLower", "facs_bs_MouthFunnelLowerRight", "facs_bs_MouthFunnelLowerLeft", 0.1f), BCtrl("cmp.standby.lip.mouthShrugLower", "MouthShrugLower", 0.075f))),
			R("eh",
				C("jaw", JawBind("cmp.eh.jaw.jaw", 0.4f)),
				C("lip", PBs("cmp.eh.lip.mouthLowerDown", "MouthLowerDown", 0.2f), PBs("cmp.eh.lip.mouthUpperUp", "MouthUpperUp", 0f), PBs("cmp.eh.lip.mouthDimple", "MouthDimple", 0.3f), PBs("cmp.eh.lip.mouthStretch", "MouthStretch", 0.3f)),
				C("tongue", BCtrl("cmp.eh.tongue.tongueUp", "TongueUp", 0.1f))),
			R("k",
				C("jaw", JawBind("cmp.k.jaw.jaw", 0.15f)),
				C("lip", PBs("cmp.k.lip.mouthLowerDown", "MouthLowerDown", 0.15f), PBs("cmp.k.lip.mouthDimple", "MouthDimple", 0.05f)),
				C("tongue", BBs("cmp.k.tongue.tongueTipWide", "TongueTipWide", 0.8f))),
			R("n",
				C("jaw", JawBind("cmp.n.jaw.jaw", 0.025f), PBs("cmp.n.jaw.noseSneer", "NoseSneer", 0.4f)),
				C("lip", PBs("cmp.n.lip.mouthLowerDown", "MouthLowerDown", 0.2f), PBs("cmp.n.lip.mouthDimple", "MouthDimple", 0.05f)),
				C("tongue", BCtrl("cmp.n.tongue.tongueTipBend", "TongueTipBend", 0.2f), BCtrl("cmp.n.tongue.tongueUp", "TongueUp", 0.3f), BBs("cmp.n.tongue.tongueOut", "TongueOut", 0.2f))),
			R("oo",
				C("jaw", JawBind("cmp.oo.jaw.jaw", 0.2f)),
				C("lip", PBs("cmp.oo.lip.mouthPurseUpper", "MouthPurseUpper", 0.675f), PBs("cmp.oo.lip.mouthPurseLower", "MouthPurseLower", 0.675f), PBs("cmp.oo.lip.mouthFunnelLower", "MouthFunnelLower", 0.525f), PBs("cmp.oo.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.525f), PBs("cmp.oo.lip.mouthCloseUpper", "MouthCloseUpper", 0.225f), PBs("cmp.oo.lip.mouthCloseLower", "MouthCloseLower", 0.225f), PBs("cmp.oo.lip.mouthLipsVolumeLower", "MouthLipsVolumeLower", 0.2f), PBs("cmp.oo.lip.mouthLipsVolumeUpper", "MouthLipsVolumeUpper", 0.2f)),
				C("tongue", BBs("cmp.oo.tongue.tongueIn", "TongueIn", 1f), BCtrl("cmp.oo.tongue.tongueUp", "TongueUp", 0.5f))),
			R("s",
				C("jaw", JawBind("cmp.s.jaw.jaw", 0.05f)),
				C("lip", PBs("cmp.s.lip.mouthLowerDown", "MouthLowerDown", 0.5f), PBs("cmp.s.lip.mouthDimple", "MouthDimple", 0.8f), PBs("cmp.s.lip.mouthUpperUp", "MouthUpperUp", 0.05f)),
				C("tongue", BBs("cmp.s.tongue.tongueRoll", "TongueRoll", 0.8f))),
			R("sh",
				C("jaw", JawBind("cmp.sh.jaw.jaw", 0.075f)),
				C("lip", PBs("cmp.sh.lip.mouthFunnelLower", "MouthFunnelLower", 0.5f), PBs("cmp.sh.lip.mouthPurseUpper", "MouthPurseUpper", 0.6f), PBs("cmp.sh.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.4f), PBs("cmp.sh.lip.mouthPurseLower", "MouthPurseLower", 0.4f), PBs("cmp.sh.lip.mouthLowerDown", "MouthLowerDown", 0.4f)),
				C("tongue", BBs("cmp.sh.tongue.tongueRoll", "TongueRoll", 0.7f), BCtrl("cmp.sh.tongue.tongueUp", "TongueUp", 0.4f))),
			R("ah",
				C("jaw", JawBind("cmp.ah.jaw.jaw", 0.4f)),
				C("lip", PBs("cmp.ah.lip.mouthLowerDown", "MouthLowerDown", 0.1f), PBs("cmp.ah.lip.mouthPurseLower", "MouthPurseLower", 0.1f), PBs("cmp.ah.lip.mouthPurseUpper", "MouthPurseUpper", 0.1f), PBs("cmp.ah.lip.mouthFunnelLower", "MouthFunnelLower", 0.05f), PBs("cmp.ah.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.05f)),
				C("tongue", BBs("cmp.ah.tongue.tongueIn", "TongueIn", 0.5f))),
			R("extraOpenness", C("jaw", JawBind("cmp.extraOpenness.jaw.jaw", 0.1f))),
			R("extraRounding", C("lip", PBs("cmp.extraRounding.lip.mouthPurseUpper", "MouthPurseUpper", 0.5f), PBs("cmp.extraRounding.lip.mouthPurseLower", "MouthPurseLower", 0.5f), P("cmp.extraRounding.lip.mouthForwardLower", "facs_bs_MouthForwardLowerRight", "facs_bs_MouthForwardLowerLeft", 0.5f), PBs("cmp.extraRounding.lip.mouthForwardUpper", "MouthForwardUpper", 0.5f), PBs("cmp.extraRounding.lip.mouthFunnelLower", "MouthFunnelLower", 0.1f), PBs("cmp.extraRounding.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.1f), PBs("cmp.extraRounding.lip.mouthCloseLower", "MouthCloseLower", 0.1f), PBs("cmp.extraRounding.lip.mouthCloseUpper", "MouthCloseUpper", 0.1f))),
			R("neutral"));


		protected override RecipeVariant AmplitudeBands() => new RecipeVariant
		{
			method = "SML",
			label = "Composed",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", JawBind("amp.small.jaw", 0.20f))),
				Band("medium", 0.25f, 0.70f, C("jaw", JawBind("amp.medium.jaw", 0.45f))),
				Band("large", 0.55f, 1.0f, C("jaw", BBs("amp.large.jaw", "JawOpenWide", 0.70f))),
			},
		};


		protected override RecipeVariant AmplitudePseudoDirect() => VPseudo("Pseudo-Direct", "Direct",
			Viseme("oo", C("jaw", BCtrl("pvd.oo.jaw.vW", "vW", 0.8f), BCtrl("pvd.oo.jaw.vUW", "vUW", 0.4f))),
			Viseme("f", C("jaw", BCtrl("pvd.f.jaw.vF", "vF", 1f))),
			Viseme("t", C("jaw", BCtrl("pvd.t.jaw.vT", "vT", 1f), BCtrl("pvd.t.jaw.vIY", "vIY", 0.15f))),
			Viseme("th", C("jaw", BCtrl("pvd.th.jaw.vTH", "vTH", 1f), BCtrl("pvd.th.jaw.vK", "vK", 0.15f))),
			Viseme("oh", C("jaw", BCtrl("pvd.oh.jaw.vUW", "vUW", 0.6f), BCtrl("pvd.oh.jaw.vOW", "vOW", 1f))),
			Viseme("ee", C("jaw", BCtrl("pvd.ee.jaw.vEE", "vEE", 0.4f), BCtrl("pvd.ee.jaw.vIY", "vIY", 1f))),
			Viseme("aa", C("jaw", BCtrl("pvd.aa.jaw.vAA", "vAA", 1f), BCtrl("pvd.aa.jaw.vEH", "vEH", 1f), BCtrl("pvd.aa.jaw.vOW", "vOW", 0.4f))));



		protected override RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("oo",
				C("jaw", JawBind("pvc.oo.jaw.jaw", 0.2f)),
				C("lip", PBs("pvc.oo.lip.mouthPurseUpper", "MouthPurseUpper", 0.675f), PBs("pvc.oo.lip.mouthPurseLower", "MouthPurseLower", 0.675f), PBs("pvc.oo.lip.mouthFunnelLower", "MouthFunnelLower", 0.525f), PBs("pvc.oo.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.525f), PBs("pvc.oo.lip.mouthCloseUpper", "MouthCloseUpper", 0.225f), PBs("pvc.oo.lip.mouthCloseLower", "MouthCloseLower", 0.225f), PBs("pvc.oo.lip.mouthLipsVolumeLower", "MouthLipsVolumeLower", 0.2f), PBs("pvc.oo.lip.mouthLipsVolumeUpper", "MouthLipsVolumeUpper", 0.2f)),
				C("tongue", BBs("pvc.oo.tongue.tongueIn", "TongueIn", 1f), BCtrl("pvc.oo.tongue.tongueUp", "TongueUp", 0.5f))),
			Viseme("f",
				C("jaw", JawBind("pvc.f.jaw.jaw", 0.075f)),
				C("lip", PBs("pvc.f.lip.mouthRollLower", "MouthRollLower", 0.5f), PBs("pvc.f.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.35f), PBs("pvc.f.lip.mouthBackLower", "MouthBackLower", 0.7f), PBs("pvc.f.lip.mouthLipsVolumeLower", "MouthLipsVolumeLower", 0.25f), PBs("pvc.f.lip.mouthBackUpper", "MouthBackUpper", 0.8f))),
			Viseme("t",
				C("jaw", JawBind("pvc.t.jaw.jaw", 0.05f)),
				C("lip", PBs("pvc.t.lip.mouthLowerDown", "MouthLowerDown", 0.4f), PBs("pvc.t.lip.mouthDimple", "MouthDimple", 0.1f), PBs("pvc.t.lip.mouthUpperUp", "MouthUpperUp", 0.05f)),
				C("tongue", BCtrl("pvc.t.tongue.tongueTipBend", "TongueTipBend", 0.2f), BCtrl("pvc.t.tongue.tongueUp", "TongueUp", 0.3f), BBs("pvc.t.tongue.tongueOut", "TongueOut", 0.2f))),
			Viseme("th",
				C("jaw", JawBind("pvc.th.jaw.jaw", 0.2f)),
				C("lip", PBs("pvc.th.lip.mouthLowerDown", "MouthLowerDown", 0.4f), PBs("pvc.th.lip.mouthStretch", "MouthStretch", 0.1f), PBs("pvc.th.lip.mouthUpperUp", "MouthUpperUp", 0.05f)),
				C("tongue", BBs("pvc.th.tongue.tongueOut", "TongueOut", 0.35f), BCtrl("pvc.th.tongue.tongueUp", "TongueUp", 0.2f), BBs("pvc.th.tongue.tongueTipWide", "TongueTipWide", 1f))),
			Viseme("oh",
				C("jaw", JawBind("pvc.oh.jaw.jaw", 0.4f)),
				C("lip", PBs("pvc.oh.lip.mouthPurseUpper", "MouthPurseUpper", 0.6f), PBs("pvc.oh.lip.mouthPurseLower", "MouthPurseLower", 0.6f), PBs("pvc.oh.lip.mouthFunnelLower", "MouthFunnelLower", 0.8f), PBs("pvc.oh.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.8f), PBs("pvc.oh.lip.mouthCloseUpper", "MouthCloseUpper", 0.3f), PBs("pvc.oh.lip.mouthCloseLower", "MouthCloseLower", 0.3f)),
				C("tongue", BBs("pvc.oh.tongue.tongueIn", "TongueIn", 1f), BCtrl("pvc.oh.tongue.tongueUp", "TongueUp", 0.5f))),
			Viseme("ee",
				C("jaw", JawBind("pvc.ee.jaw.jaw", 0.12f)),
				C("lip", PBs("pvc.ee.lip.mouthLowerDown", "MouthLowerDown", 0.6f), PBs("pvc.ee.lip.mouthDimple", "MouthDimple", 0.5f)),
				C("tongue", BCtrl("pvc.ee.tongue.tongueUp", "TongueUp", 1f))),
			Viseme("aa",
				C("jaw", JawBind("pvc.aa.jaw.jaw", 0.65f)),
				C("lip", PBs("pvc.aa.lip.mouthLowerDown", "MouthLowerDown", 0.1f), PBs("pvc.aa.lip.mouthPurseLower", "MouthPurseLower", 0.2f), PBs("pvc.aa.lip.mouthPurseUpper", "MouthPurseUpper", 0.2f), PBs("pvc.aa.lip.mouthFunnelLower", "MouthFunnelLower", 0.1f), PBs("pvc.aa.lip.mouthFunnelUpper", "MouthFunnelUpper", 0.1f))));




		protected override RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PBs("ex.soften.smile", "MouthSmile", 0.8f), PBs("ex.soften.brow", "BrowInnerUp", 0.55f), PBs("ex.soften.face.eyeSquint", "EyeSquint", 0.1f))),
			R("browsUp", C("face", PBs("ex.browsUp.inner", "BrowInnerUp", 0.28f), PBs("ex.browsUp.outer", "BrowOuterUp", 0.4f))),
			R("browUpSingle", C("face", BBs("ex.browUpSingle.outer", "BrowOuterUpRight", 0.6f), BBs("ex.browUpSingle.downL", "BrowDownLeft", 0.34f), BBs("ex.browUpSingle.face.browInnerUp", "BrowInnerUpRight", 0.5f))),
			R("browDown", C("face", PBs("ex.browDown.down", "BrowDown", 1f), BCtrl("ex.browDown.face.eyeSquint", "EyeSquint", 0.2f))),
			R("browFurrow", C("face", PBs("ex.browFurrow.furrow", "BrowSqueeze", 0.8f), PBs("ex.browFurrow.face.browDown", "BrowDown", 1f), P("ex.browFurrow.face.facsCtrlEyeFullCompression", "facs_ctrl_EyeFullCompressionLeft", "facs_ctrl_EyeFullCompressionRight", 0.25f), PBs("ex.browFurrow.face.browOuterUp", "BrowOuterUp", 0.25f))),
			R("worry", C("face", PBs("ex.worry.inner", "BrowInnerUp", 1f), P("ex.worry.face.facsCtrlEyeWide", "facs_ctrl_EyeWideLeft", "facs_ctrl_EyeWideRight", 0.4f), PBs("ex.worry.face.eyelidCloseLower", "EyelidCloseLower", 0.2f))),
			R("squint", C("face", PBs("ex.squint.eye", "EyeSquint", 1f), PBs("ex.squint.face.cheekSquint", "CheekSquint", 0.5f), PBs("ex.squint.face.eyelidCloseLower", "EyelidCloseLower", 0.2f), PBs("ex.squint.face.eyelidOpenLower", "EyelidOpenLower", 0.5f))),
			R("eyeWide", C("face", PBs("ex.eyeWide.wide", "EyelidOpenUpper", 0.4f), P("ex.eyeWide.face.facsCtrlEyeWide", "facs_ctrl_EyeWideLeft", "facs_ctrl_EyeWideRight", 0.4f))),
			R("cheekSmile", C("face", PBs("ex.cheekSmile.smile", "MouthSmile", 0.8f), PBs("ex.cheekSmile.cheek", "CheekSquint", 0.4f), PBs("ex.cheekSmile.face.cheekInflate", "CheekInflate", 0.1f), PBs("ex.cheekSmile.face.mouthSmileWiden", "MouthSmileWiden", 0.8f), PBs("ex.cheekSmile.face.mouthCornerMoveUpDown", "MouthCornerMoveUp-Down", 0.4f))),
			R("cheekPuff", C("face", PBs("ex.cheekPuff.puff", "CheekPuff", 0.5f), PBs("ex.cheekPuff.face.cheekInflate", "CheekInflate", 0.2f))),
			R("nasalFlare", C("face", PBs("ex.nasalFlare.flare", "NasalFlare", 1f))),
			R("sneer", C("face", PBs("ex.sneer.nose", "NoseSneer", 0.8f), PBs("ex.sneer.upper", "NoseSneerUpper", 0.4f), BBs("ex.sneer.face.mouthUpperUp", "MouthUpperUpLeft", 0.35f), PBs("ex.sneer.face.nasalCreaseFlex", "NasalCreaseFlex", 0.6f), BBs("ex.sneer.face.mouthLowerDown", "MouthLowerDownLeft", 0.6f))),
			R("frown", C("face", PBs("ex.frown.frown", "MouthFrown", 0.7f), PBs("ex.frown.face.cheekInflate", "CheekInflate", 0.2f), PBs("ex.frown.face.mouthLipsVolumeLower", "MouthLipsVolumeLower", 1f), PBs("ex.frown.face.mouthStretch", "MouthStretch", 0.4f))),
			R("smirk", C("face", BBs("ex.smirk.smile", "MouthSmileLeft", 0.6f), BBs("ex.smirk.dimple", "MouthDimpleLeft", 0.25f), BBs("ex.smirk.face.mouthSmileWiden", "MouthSmileWidenLeft", 0.8f))),
			R("lipPress", C("face", PBs("ex.lipPress.pressU", "MouthPressUpper", 0.8f), PBs("ex.lipPress.pressL", "MouthPressLower", 0.8f))),
			R("lipRoll", C("face", PBs("ex.lipRoll.upper", "MouthRollUpper", 0.2f), PBs("ex.lipRoll.lower", "MouthRollLower", 0.2f))),
			R("mouthShrug", C("face", PBs("ex.mouthShrug.upper", "MouthShrugUpper", 0.8f), PBs("ex.mouthShrug.lower", "MouthShrugLower", 0.4f), BBs("ex.mouthShrug.face.mouthFrown", "MouthFrownLeft", 0.5f), BBs("ex.mouthShrug.face.mouthSmile", "MouthSmileRight", 0.5f), PBs("ex.mouthShrug.face.mouthFunnelUpper", "MouthFunnelUpper", 0.2f), PBs("ex.mouthShrug.face.mouthRollUpper", "MouthRollUpper", 0.45f), PBs("ex.mouthShrug.face.mouthLipsVolumeLower", "MouthLipsVolumeLower", 1f), BBs("ex.mouthShrug.face.mouthPressUpper", "MouthPressUpperLeft", 0.6f), P("ex.mouthShrug.face.facsCtrlMouthForwardBackLower", "facs_ctrl_MouthForward-BackLowerLeft", "facs_ctrl_MouthForward-BackLowerRight", 0.4f))),
			R("grimace", C("face", PBs("ex.grimace.stretch", "MouthStretch", 0.4f), PBs("ex.grimace.lower", "MouthLowerDown", 0.5f), PBs("ex.grimace.face.mouthWiden", "MouthWiden", 0.2f), PBs("ex.grimace.face.mouthPurseUpper", "MouthPurseUpper", 0.4f), PBs("ex.grimace.face.mouthPressUpper", "MouthPressUpper", 0.6f), PBs("ex.grimace.face.mouthPressLower", "MouthPressLower", 0.2f), PBs("ex.grimace.face.mouthPurseLower", "MouthPurseLower", 0.3f), PBs("ex.grimace.face.mouthUpperUp", "MouthUpperUp", 0.2f))),
			R("wince", C("face", PBs("ex.wince.eye", "EyeSquint", 1f), PBs("ex.wince.nose", "NoseSneer", 0.8f), PBs("ex.wince.stretch", "MouthStretch", 0.5f), BBs("ex.wince.face.mouthPressUpper", "MouthPressUpperRight", 0.8f), PBs("ex.wince.face.mouthPressLower", "MouthPressLower", 0.4f), PBs("ex.wince.face.mouthLowerDown", "MouthLowerDown", 0.5484852f), PBs("ex.wince.face.mouthCompressUpper", "MouthCompressUpper", 0.5f), BBs("ex.wince.face.mouthUpperUp", "MouthUpperUpRight", 0.8f), PBs("ex.wince.face.cheekSquint", "CheekSquint", 0.7f), BBs("ex.wince.face.mouthUpperUp2", "MouthUpperUpLeft", 0.2f))),
			R("browInnerUp", C("face", PBs("ex.browInnerUp.up", "BrowInnerUp", 1f))),
			R("eyeSmile", C("face", PBs("ex.eyeSmile.raise", "CheekSquint", 1f), PBs("ex.eyeSmile.squint", "EyeSquint", 1f), PBs("ex.eyeSmile.face.eyelidOpenLower", "EyelidOpenLower", 1f))),
			R("lipRaise", C("face", PBs("ex.lipRaise.raise", "MouthUpperUp", 0.8f), PBs("ex.lipRaise.face.nasalCreaseFlex", "NasalCreaseFlex", 0.8f), PBs("ex.lipRaise.face.mouthCompressUpper", "MouthCompressUpper", 0.2f), PBs("ex.lipRaise.face.mouthPurseUpper", "MouthPurseUpper", 0.2f), PBs("ex.lipRaise.face.mouthSmileWiden", "MouthSmileWiden", 0.4f))),
			R("jawSet", C("face", BBs("ex.jawSet.forward", "JawForward", 0.85f), BCtrl("ex.jawSet.press", "MouthPress", 0.55f), PBs("ex.jawSet.face.mouthCompressUpper", "MouthCompressUpper", 0.55f), PBs("ex.jawSet.face.jawClench", "JawClench", 0.3f))),
			R("gasp", C("face", JawBind("ex.gasp.open", 0.4f), PBs("ex.gasp.face.mouthLowerDown", "MouthLowerDown", 0.2f))),
			R("pout", C("face", PBs("ex.pout.face.mouthPurseUpper", "MouthPurseUpper", 1f), PBs("ex.pout.face.mouthPurseLower", "MouthPurseLower", 1f))),
			R("eyeWideSingle", C("face", BBs("ex.eyeWideSingle.face.eyelidOpenUpper", "EyelidOpenUpperRight", 0.4f), BCtrl("ex.eyeWideSingle.face.eyeWide", "EyeWideRight", 0.4f))));

		protected override RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", PBs("pros.raise.brow.browInnerUp", "BrowInnerUp", 0.5f), PBs("pros.raise.brow.browOuterUp", "BrowOuterUp", 0.1f))),
			R("dip", C("brow", PBs("pros.dip.brow.browDown", "BrowDown", 0.25f))),
			R("furrow", C("brow", PBs("pros.furrow.brow.browSqueeze", "BrowSqueeze", 0.7f))));


		protected override RecipeVariant EyesShapes() => V("Direct", "Direct",
			R("blink",
				C("Lids", PBs("e.blink.Lids.eyeBlink", "EyeBlink", 0.8f)),
				C("SurroundingLids", PBs("e.blink.SurroundingLids.eyeSquint", "EyeSquint", 0.1f), PBs("e.blink.SurroundingLids.eyelidCloseLower", "EyelidCloseLower", 0.1f)),
				C("Cheek", PBs("e.blink.Cheek.cheekSquint", "CheekSquint", 1f))),
			R("squint", C("Squint", PBs("e.squint.Squint.eyeSquint", "EyeSquint", 0.7f), PBs("e.squint.Squint.cheekSquint", "CheekSquint", 1f))),
			R("look_up",
				C("Brow", PBs("e.look_up.Brow.browInnerUp", "BrowInnerUp", 0.5f), PBs("e.look_up.Brow.browOuterUp", "BrowOuterUp", 0.2f)),
				C("LidFollow", PBs("e.look_up.LidFollow.eyeLookUp", "EyeLookUp", 1f))),
			R("look_down", C("LidFollow", PBs("e.look_down.LidFollow.eyeLookDown", "EyeLookDown", 1f))),
			R("look_in",
				C("Brow", PBs("e.look_in.Brow.browInnerUp", "BrowInnerUp", 0.2f)),
				C("LidReflex", PBs("e.look_in.LidReflex.eyeLookIn", "EyeLookIn", 1f))),
			R("look_out",
				C("Brow", PBs("e.look_out.Brow.browOuterUp", "BrowOuterUp", 0.2f)),
				C("LidReflex", PBs("e.look_out.LidReflex.eyeLookOut", "EyeLookOut", 1f))),
			R("pupil_constriction"),
			R("pupil_dilation", C("Squint", BBs("e.pupil_dilation.Squint.eyePupilsDilate", "EyePupilsDilate", 1f))));

	}
}
