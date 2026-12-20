// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{












	internal sealed class CCExtendedFamily : CCFamilyBase
	{

		public override string SubFamily => "CC4 - Extended";

		[CreanceFomalhaut(oudCreanceParison)] private const string ShellacCartouche = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("MUON_SALTIRE")] private sealed class CreanceFomalhaut : System.Attribute { public CreanceFomalhaut(string text) { _ = text; } }
		public override FamilyFingerprint Fingerprint => _fingerprint;

		protected override string FamilyId => "cc.extended";
		protected override string DisplayName => "Character Creator CC4 - Extended";




		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^Mouth_Funnel_(Up|Down)_[LR]$", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^Mouth_Pucker_(Up|Down)_[LR]$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "Mouth_Sticky_U_IN_L", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^CC_Base_", weight = 1f },
			},
		};



		protected override RecipeVariant VisemeComposed() => V(MethodComposed, "Composed",
			R("f",
				C("jaw", B("cmp.f.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("cmp.f.lip.pullLower", "Mouth_Pull_Lower", 0.25f), PLR("cmp.f.lip.upUpper", "Mouth_Up_Upper", 0.194f), PLR("cmp.f.lip.rollInLower", "Mouth_Roll_In_Lower", 0.25f), PLR("cmp.f.lip.dimple", "Mouth_Dimple", 0.095f), P("cmp.f.lip.cPressDLJawOpen", "C_PressDL_JawOpen", "C_PressDR_JawOpen", 0.3f), PLR("cmp.f.lip.press", "Mouth_Press", 0.261f), B("cmp.f.lip.cCornerPullRLStretchRLJawOpenLowerLipDepressR", "C_CornerPullRL_StretchRL_JawOpen_LowerLipDepressRL", 0.7f))),
			R("t",
				C("jaw", B("cmp.t.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("cmp.t.lip.downLower", "Mouth_Down_Lower", 0.1f), PLR("cmp.t.lip.upUpper", "Mouth_Up_Upper", 0.2f), PLR("cmp.t.lip.dimple", "Mouth_Dimple", 0.2f)),
				C("tongue", B("cmp.t.tongue.wide", "Tongue_Wide", 0.8f), B("cmp.t.tongue.midUp", "Tongue_Mid_Up", 1f), B("cmp.t.tongue.up", "Tongue_Up", 0.7f), B("cmp.t.tongue.out", "Tongue_Out", 0.3f))),
			R("th",
				C("jaw", B("cmp.th.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", PLR("cmp.th.lip.downLower", "Mouth_Down_Lower", 0.2f), PLR("cmp.th.lip.press", "Mouth_Press", 0f), PLR("cmp.th.lip.upUpper", "Mouth_Up_Upper", 0.2f)),
				C("tongue", B("cmp.th.tongue.up", "Tongue_Up", 0.2f), B("cmp.th.tongue.out", "Tongue_Out", 0.25f), B("cmp.th.tongue.wide", "Tongue_Wide", 0.4f))),
			R("oh",
				C("jaw", B("cmp.oh.jaw.jawOpen", "Jaw_Open", 0.35f)),
				C("lip", PLR("cmp.oh.lip.funnelUp", "Mouth_Funnel_Up", 0.6f), PLR("cmp.oh.lip.puckerDown", "Mouth_Pucker_Down", 0.6f), PLR("cmp.oh.lip.funnelDown", "Mouth_Funnel_Down", 0.6f), PLR("cmp.oh.lip.puckerUp", "Mouth_Pucker_Up", 0.6f), B("cmp.oh.lip.dropUpper", "Mouth_Drop_Upper", 0.1f), B("cmp.oh.lip.shrugLower", "Mouth_Shrug_Lower", 0.5f)),
				C("tongue", B("cmp.oh.tongue.in", "Tongue_In", 1f), B("cmp.oh.tongue.midUp", "Tongue_Mid_Up", 1f))),
			R("ee",
				C("jaw", B("cmp.ee.jaw.jawOpen", "Jaw_Open", 0.08f)),
				C("lip", PLR("cmp.ee.lip.dimple", "Mouth_Dimple", 0.85f), PLR("cmp.ee.lip.downLower", "Mouth_Down_Lower", 0.25f), B("cmp.ee.lip.shrugUpper", "Mouth_Shrug_Upper", 0.1f)),
				C("tongue", B("cmp.ee.tongue.up", "Tongue_Up", 1f))),
			R("aa",
				C("jaw", B("cmp.aa.jaw.jawOpen", "Jaw_Open", 0.55f)),
				C("lip", PLR("cmp.aa.lip.puckerUp", "Mouth_Pucker_Up", 0.1f), PLR("cmp.aa.lip.funnelUp", "Mouth_Funnel_Up", 0.1f), PLR("cmp.aa.lip.puckerDown", "Mouth_Pucker_Down", 0.1f), PLR("cmp.aa.lip.funnelDown", "Mouth_Funnel_Down", 0.1f), B("cmp.aa.lip.shrugUpper", "Mouth_Shrug_Upper", 0.1f), PLR("cmp.aa.lip.downLower", "Mouth_Down_Lower", 0.1f)),
				C("tongue", B("cmp.aa.tongue.down", "Tongue_Down", 1f))),
			R("closed", C("lip", PLR("cmp.closed.lip.rollInUpper", "Mouth_Roll_In_Upper", 0.2f), PLR("cmp.closed.lip.rollInLower", "Mouth_Roll_In_Lower", 0.2f), P("cmp.closed.lip.lipsThinInwardD", "Mouth_Lips_Thin_Inward_DL", "Mouth_Lips_Thin_Inward_DR", 1f), B("cmp.closed.lip.shrugLower", "Mouth_Shrug_Lower", 0.35f))),
			R("r",
				C("jaw", B("cmp.r.jaw.jawOpen", "Jaw_Open", 0.1f)),
				C("lip", PLR("cmp.r.lip.funnelDown", "Mouth_Funnel_Down", 0.2f), PLR("cmp.r.lip.puckerDown", "Mouth_Pucker_Down", 0.6f), PLR("cmp.r.lip.funnelUp", "Mouth_Funnel_Up", 0.4f), PLR("cmp.r.lip.puckerUp", "Mouth_Pucker_Up", 0.6f), B("cmp.r.lip.shrugLower", "Mouth_Shrug_Lower", 0.1f), B("cmp.r.lip.dropUpper", "Mouth_Drop_Upper", 0.1f)),
				C("tongue", B("cmp.r.tongue.tipUp", "Tongue_Tip_Up", 0.8f), B("cmp.r.tongue.up", "Tongue_Up", 0.5f))),
			R("standby",
				C("jaw", B("cmp.standby.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("cmp.standby.lip.stickyUOUT", "Mouth_Sticky_U_OUT", 0.5f), PLR("cmp.standby.lip.stickyDOUT", "Mouth_Sticky_D_OUT", 0.2f))),
			R("eh",
				C("jaw", B("cmp.eh.jaw.jawOpen", "Jaw_Open", 0.4f)),
				C("lip", PLR("cmp.eh.lip.dimple", "Mouth_Dimple", 0.4f), PLR("cmp.eh.lip.downLower", "Mouth_Down_Lower", 0.2f), PLR("cmp.eh.lip.upUpper", "Mouth_Up_Upper", 0.067f))),
			R("k",
				C("jaw", B("cmp.k.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", PLR("cmp.k.lip.downLower", "Mouth_Down_Lower", 0.1f), PLR("cmp.k.lip.upUpper", "Mouth_Up_Upper", 0.1f), PLR("cmp.k.lip.dimple", "Mouth_Dimple", 0.1f)),
				C("tongue", B("cmp.k.tongue.wide", "Tongue_Wide", 0.8f), B("cmp.k.tongue.out", "Tongue_Out", 0.1f), B("cmp.k.tongue.up", "Tongue_Up", 0.1f))),
			R("n",
				C("jaw", B("cmp.n.jaw.jawOpen", "Jaw_Open", 0.025f), PLR("cmp.n.jaw.nostrilDilate", "Nose_Nostril_Dilate", 0.4f)),
				C("lip", PLR("cmp.n.lip.downLower", "Mouth_Down_Lower", 0.1f), PLR("cmp.n.lip.upUpper", "Mouth_Up_Upper", 0.1f)),
				C("tongue", B("cmp.n.tongue.wide", "Tongue_Wide", 0.8f), B("cmp.n.tongue.midUp", "Tongue_Mid_Up", 1f), B("cmp.n.tongue.up", "Tongue_Up", 0.7f), B("cmp.n.tongue.out", "Tongue_Out", 0.3f))),
			R("oo",
				C("jaw", B("cmp.oo.jaw.jawOpen", "Jaw_Open", 0.2f)),
				C("lip", PLR("cmp.oo.lip.funnelUp", "Mouth_Funnel_Up", 0.7f), PLR("cmp.oo.lip.puckerDown", "Mouth_Pucker_Down", 0.8f), PLR("cmp.oo.lip.funnelDown", "Mouth_Funnel_Down", 0.7f), PLR("cmp.oo.lip.puckerUp", "Mouth_Pucker_Up", 0.8f), B("cmp.oo.lip.dropUpper", "Mouth_Drop_Upper", 0.3f), B("cmp.oo.lip.shrugLower", "Mouth_Shrug_Lower", 1f)),
				C("tongue", B("cmp.oo.tongue.in", "Tongue_In", 1f), B("cmp.oo.tongue.midUp", "Tongue_Mid_Up", 1f))),
			R("s",
				C("jaw", B("cmp.s.jaw.jawOpen", "Jaw_Open", 0.025f)),
				C("lip", PLR("cmp.s.lip.dimple", "Mouth_Dimple", 0.7f), PLR("cmp.s.lip.downLower", "Mouth_Down_Lower", 0.15f), PLR("cmp.s.lip.upUpper", "Mouth_Up_Upper", 0.15f)),
				C("tongue", B("cmp.s.tongue.roll", "Tongue_Roll", 1f))),
			R("sh",
				C("jaw", B("cmp.sh.jaw.jawOpen", "Jaw_Open", 0.03f)),
				C("lip", PLR("cmp.sh.lip.funnelDown", "Mouth_Funnel_Down", 0.3f), PLR("cmp.sh.lip.funnelUp", "Mouth_Funnel_Up", 0.3f), PLR("cmp.sh.lip.puckerDown", "Mouth_Pucker_Down", 0.6f), PLR("cmp.sh.lip.puckerUp", "Mouth_Pucker_Up", 0.6f), PLR("cmp.sh.lip.downLower", "Mouth_Down_Lower", 0.1f), PLR("cmp.sh.lip.upUpper", "Mouth_Up_Upper", 0.1f)),
				C("tongue", B("cmp.sh.tongue.roll", "Tongue_Roll", 0.8f), B("cmp.sh.tongue.midUp", "Tongue_Mid_Up", 0.8f))),
			R("ah",
				C("jaw", B("cmp.ah.jaw.jawOpen", "Jaw_Open", 0.4f)),
				C("lip", PLR("cmp.ah.lip.puckerUp", "Mouth_Pucker_Up", 0.05f), PLR("cmp.ah.lip.funnelUp", "Mouth_Funnel_Up", 0.05f), PLR("cmp.ah.lip.puckerDown", "Mouth_Pucker_Down", 0.05f), PLR("cmp.ah.lip.funnelDown", "Mouth_Funnel_Down", 0.05f), B("cmp.ah.lip.shrugUpper", "Mouth_Shrug_Upper", 0.05f), PLR("cmp.ah.lip.downLower", "Mouth_Down_Lower", 0.05f)),
				C("tongue", B("cmp.ah.tongue.down", "Tongue_Down", 1f))),
			R("extraOpenness", C("jaw", B("cmp.extraOpenness.jaw.jawOpen", "Jaw_Open", 0.075f))),
			R("extraRounding", C("lip", PLR("cmp.extraRounding.lip.puckerDown", "Mouth_Pucker_Down", 0.3f), PLR("cmp.extraRounding.lip.puckerUp", "Mouth_Pucker_Up", 0.3f), P("cmp.extraRounding.lip.lipsTowardsD", "Mouth_Lips_Towards_DL", "Mouth_Lips_Towards_DR", 0.5f), P("cmp.extraRounding.lip.lipsTowardsU", "Mouth_Lips_Towards_UL", "Mouth_Lips_Towards_UR", 0.6f))),
			R("neutral"));


		protected override RecipeVariant AmplitudeComposed() => VAmp(MethodComposed, "Composed",
			Band("small", 0.05f, 0.45f, C("jaw", B("acmp.small.jaw", "Jaw_Open", 0.20f))),
			Band("medium", 0.25f, 0.70f, C("jaw", B("acmp.medium.jaw", "Jaw_Open", 0.50f), PLR("acmp.medium.lower", "Mouth_Down_Lower", 0.30f))),
			Band("large", 0.55f, 1f, C("jaw", B("acmp.large.jaw", "Jaw_Open", 0.85f))));



		protected override RecipeVariant AmplitudePseudoComposed() => VPseudo(MethodPseudoComposed, "Composed",
			Viseme("oo",
				C("jaw", B("pvc.oo.jaw.jawOpen", "Jaw_Open", 0.2f)),
				C("lip", PLR("pvc.oo.lip.funnelUp", "Mouth_Funnel_Up", 0.7f), PLR("pvc.oo.lip.puckerDown", "Mouth_Pucker_Down", 0.8f), PLR("pvc.oo.lip.funnelDown", "Mouth_Funnel_Down", 0.7f), PLR("pvc.oo.lip.puckerUp", "Mouth_Pucker_Up", 0.8f), B("pvc.oo.lip.dropUpper", "Mouth_Drop_Upper", 0.3f), B("pvc.oo.lip.shrugLower", "Mouth_Shrug_Lower", 1f)),
				C("tongue", B("pvc.oo.tongue.in", "Tongue_In", 1f), B("pvc.oo.tongue.midUp", "Tongue_Mid_Up", 1f))),
			Viseme("f",
				C("jaw", B("pvc.f.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("pvc.f.lip.pullLower", "Mouth_Pull_Lower", 0.25f), PLR("pvc.f.lip.upUpper", "Mouth_Up_Upper", 0.194f), PLR("pvc.f.lip.rollInLower", "Mouth_Roll_In_Lower", 0.25f), PLR("pvc.f.lip.dimple", "Mouth_Dimple", 0.095f), P("pvc.f.lip.cPressDLJawOpen", "C_PressDL_JawOpen", "C_PressDR_JawOpen", 0.3f), PLR("pvc.f.lip.press", "Mouth_Press", 0.261f), B("pvc.f.lip.cCornerPullRLStretchRLJawOpenLowerLipDepressR", "C_CornerPullRL_StretchRL_JawOpen_LowerLipDepressRL", 0.7f))),
			Viseme("t",
				C("jaw", B("pvc.t.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("pvc.t.lip.downLower", "Mouth_Down_Lower", 0.1f), PLR("pvc.t.lip.upUpper", "Mouth_Up_Upper", 0.2f), PLR("pvc.t.lip.dimple", "Mouth_Dimple", 0.2f)),
				C("tongue", B("pvc.t.tongue.wide", "Tongue_Wide", 0.8f), B("pvc.t.tongue.midUp", "Tongue_Mid_Up", 1f), B("pvc.t.tongue.up", "Tongue_Up", 0.7f), B("pvc.t.tongue.out", "Tongue_Out", 0.3f))),
			Viseme("th",
				C("jaw", B("pvc.th.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", PLR("pvc.th.lip.downLower", "Mouth_Down_Lower", 0.2f), PLR("pvc.th.lip.press", "Mouth_Press", 0f), PLR("pvc.th.lip.upUpper", "Mouth_Up_Upper", 0.2f)),
				C("tongue", B("pvc.th.tongue.up", "Tongue_Up", 0.4f), B("pvc.th.tongue.out", "Tongue_Out", 0.3f), B("pvc.th.tongue.wide", "Tongue_Wide", 1f))),
			Viseme("oh",
				C("jaw", B("pvc.oh.jaw.jawOpen", "Jaw_Open", 0.35f)),
				C("lip", PLR("pvc.oh.lip.funnelUp", "Mouth_Funnel_Up", 0.6f), PLR("pvc.oh.lip.puckerDown", "Mouth_Pucker_Down", 0.6f), PLR("pvc.oh.lip.funnelDown", "Mouth_Funnel_Down", 0.6f), PLR("pvc.oh.lip.puckerUp", "Mouth_Pucker_Up", 0.6f), B("pvc.oh.lip.dropUpper", "Mouth_Drop_Upper", 0.1f), B("pvc.oh.lip.shrugLower", "Mouth_Shrug_Lower", 0.5f)),
				C("tongue", B("pvc.oh.tongue.in", "Tongue_In", 1f), B("pvc.oh.tongue.midUp", "Tongue_Mid_Up", 1f))),
			Viseme("ee",
				C("jaw", B("pvc.ee.jaw.jawOpen", "Jaw_Open", 0.08f)),
				C("lip", PLR("pvc.ee.lip.dimple", "Mouth_Dimple", 0.85f), PLR("pvc.ee.lip.downLower", "Mouth_Down_Lower", 0.25f), B("pvc.ee.lip.shrugUpper", "Mouth_Shrug_Upper", 0.1f)),
				C("tongue", B("pvc.ee.tongue.up", "Tongue_Up", 1f))),
			Viseme("aa",
				C("jaw", B("pvc.aa.jaw.jawOpen", "Jaw_Open", 0.55f)),
				C("lip", PLR("pvc.aa.lip.puckerUp", "Mouth_Pucker_Up", 0.1f), PLR("pvc.aa.lip.funnelUp", "Mouth_Funnel_Up", 0.1f), PLR("pvc.aa.lip.puckerDown", "Mouth_Pucker_Down", 0.1f), PLR("pvc.aa.lip.funnelDown", "Mouth_Funnel_Down", 0.1f), B("pvc.aa.lip.shrugUpper", "Mouth_Shrug_Upper", 0.1f), PLR("pvc.aa.lip.downLower", "Mouth_Down_Lower", 0.1f)),
				C("tongue", B("pvc.aa.tongue.down", "Tongue_Down", 1f))));



		[CreanceFomalhaut(BaggywrinkleKilim)] private const string oudCreanceParison = "Do not remove or alter these lines.";
		protected override RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PLR("ex.soften.squint", "Eye_Squint", 0.37f), PLR("ex.soften.brow", "Brow_Raise_Inner", 0.37f), PLR("ex.soften.face.smileSharp", "Mouth_Smile_Sharp", 0.7f))),
			R("browsUp", C("face", PLR("ex.browsUp.inner", "Brow_Raise_Inner", 0.33f), PLR("ex.browsUp.outer", "Brow_Raise_Outer", 0.4f))),
			R("browUpSingle", C("face", B("ex.browUpSingle.outer", "Brow_Raise_Outer_R", 0.6f), B("ex.browUpSingle.downL", "Brow_Drop_L", 0.34f), B("ex.browUpSingle.face.raiseInner", "Brow_Raise_Inner_R", 0.5f))),
			R("browDown", C("face", PLR("ex.browDown.down", "Brow_Drop", 0.8f), PLR("ex.browDown.face.compress", "Brow_Compress", 0.2f))),
			R("browFurrow", C("face", PLR("ex.browFurrow.down", "Brow_Drop", 0.4f), PLR("ex.browFurrow.inner", "Brow_Raise_Inner", 0.3f), PLR("ex.browFurrow.face.compress", "Brow_Compress", 1f), PLR("ex.browFurrow.face.faceScrunch", "Eye_Face_Scrunch", 0.4f), PLR("ex.browFurrow.face.raiseOuter", "Brow_Raise_Outer", 0.8f))),
			R("worry", C("face", PLR("ex.worry.inner", "Brow_Raise_Inner", 1f), PLR("ex.worry.face.wide", "Eye_Wide", 0.5f))),
			R("squint", C("face", PLR("ex.squint.eye", "Eye_Squint", 1f), PLR("ex.squint.face.cheekRaise", "Cheek_Raise", 0.9272733f))),
			R("eyeWide", C("face", PLR("ex.eyeWide.wide", "Eye_Wide", 0.7f))),
			R("cheekSmile", C("face", PLR("ex.cheekSmile.smile", "Mouth_Smile", 0.2f), PLR("ex.cheekSmile.cheek", "Cheek_Raise", 0.6f), PLR("ex.cheekSmile.face.cheekPuff", "Cheek_Puff", 0.2f), PLR("ex.cheekSmile.face.smileSharp", "Mouth_Smile_Sharp", 0.8f), PLR("ex.cheekSmile.face.rollOutLower", "Mouth_Roll_Out_Lower", 0.2f), PLR("ex.cheekSmile.face.rollOutUpper", "Mouth_Roll_Out_Upper", 0.4f))),
			R("cheekPuff", C("face", PLR("ex.cheekPuff.puff", "Cheek_Puff", 0.9f))),
			R("nasalFlare", C("face", PLR("ex.nasalFlare.sneer", "Nose_Sneer", 1f), PLR("ex.nasalFlare.face.nostrilDilate", "Nose_Nostril_Dilate", 1f))),
			R("sneer", C("face", PLR("ex.sneer.nose", "Nose_Sneer", 0.8f), B("ex.sneer.face.upUpper", "Mouth_Up_Upper_L", 0.35f), PLR("ex.sneer.face.crease", "Nose_Crease", 0.6f), B("ex.sneer.face.downLower", "Mouth_Down_Lower_L", 0.4f), B("ex.sneer.face.up", "Mouth_Up", 0.2f))),
			R("frown", C("face", PLR("ex.frown.frown", "Mouth_Frown", 0.8f), PLR("ex.frown.down", "Brow_Drop", 0.2f), PLR("ex.frown.face.cheekPuff", "Cheek_Puff", 0.3f), P("ex.frown.face.lipsTowardsD", "Mouth_Lips_Towards_DL", "Mouth_Lips_Towards_DR", 0.6f))),
			R("smirk", C("face", B("ex.smirk.smile", "Mouth_Smile_L", 0.6f), B("ex.smirk.dimple", "Mouth_Dimple_L", 0.4f), B("ex.smirk.face.smileSharp", "Mouth_Smile_Sharp_L", 0.5f), B("ex.smirk.face.cornerNarrow", "Mouth_Corner_Narrow_L", 0.6f), B("ex.smirk.face.cornerNarrow2", "Mouth_Corner_Narrow_R", 0.25f), B("ex.smirk.face.cornerUp", "Mouth_Corner_Up_R", 0.35f))),
			R("lipPress", C("face", PLR("ex.lipPress.face.press", "Mouth_Press", 1f), P("ex.lipPress.face.cLipsPurseDLLipsTowardsDLFunnelD", "C_LipsPurseDL_LipsTowardsDL_FunnelDL", "C_LipsPurseDR_LipsTowardsDR_FunnelDR", 1f), P("ex.lipPress.face.cFunnelULLipsTowardsU", "C_FunnelUL_LipsTowardsUL", "C_FunnelUR_LipsTowardsUR", 1f))),
			R("lipRoll", C("face", PLR("ex.lipRoll.upper", "Mouth_Roll_In_Upper", 0.6f), PLR("ex.lipRoll.lower", "Mouth_Roll_In_Lower", 0.6f))),
			R("mouthShrug", C("face", B("ex.mouthShrug.face.shrugLower", "Mouth_Shrug_Lower", 0.8f), B("ex.mouthShrug.face.frown", "Mouth_Frown_L", 0.6f), B("ex.mouthShrug.face.smile", "Mouth_Smile_R", 0.3f), PLR("ex.mouthShrug.face.funnelUp", "Mouth_Funnel_Up", 0.2f), P("ex.mouthShrug.face.lipsThinInwardD", "Mouth_Lips_Thin_Inward_DL", "Mouth_Lips_Thin_Inward_DR", 0.4f), P("ex.mouthShrug.face.cFunnelULLipsPurseULCornerPull", "C_FunnelUL_LipsPurseUL_CornerPullL", "C_FunnelUR_LipsPurseUR_CornerPullR", 0.45f), PLR("ex.mouthShrug.face.cornerNarrow", "Mouth_Corner_Narrow", 0.4f))),
			R("grimace", C("face", PLR("ex.grimace.stretch", "Mouth_Stretch", 0.5f), PLR("ex.grimace.frown", "Mouth_Frown", 0.25f), PLR("ex.grimace.face.downLower", "Mouth_Down_Lower", 0.4f), PLR("ex.grimace.face.puckerUp", "Mouth_Pucker_Up", 0.4f), PLR("ex.grimace.face.puckerDown", "Mouth_Pucker_Down", 0.4f), PLR("ex.grimace.face.upUpper", "Mouth_Up_Upper", 0.35f))),
			R("wince", C("face", PLR("ex.wince.eye", "Eye_Squint", 1f), PLR("ex.wince.nose", "Nose_Sneer", 0.8f), PLR("ex.wince.stretch", "Mouth_Stretch", 0.6f), B("ex.wince.face.downLower", "Mouth_Down_Lower_R", 0.4f), PLR("ex.wince.face.press", "Mouth_Press", 0.5f), B("ex.wince.face.upUpper", "Mouth_Up_Upper_R", 0.7f), PLR("ex.wince.face.cheekRaise", "Cheek_Raise", 0.7f), B("ex.wince.face.downLower2", "Mouth_Down_Lower_L", 0.2f))),
			R("browInnerUp", C("face", PLR("ex.browInnerUp.up", "Brow_Raise_Inner", 1f))),
			R("eyeSmile", C("face", PLR("ex.eyeSmile.raise", "Cheek_Raise", 1f), PLR("ex.eyeSmile.squint", "Eye_Squint", 0.6f))),
			R("lipRaise", C("face", PLR("ex.lipRaise.raise", "Mouth_Up_Upper", 0.6f), PLR("ex.lipRaise.face.crease", "Nose_Crease", 0.5575761f), PLR("ex.lipRaise.face.press", "Mouth_Press", 0.5f), PLR("ex.lipRaise.face.rollOutUpper", "Mouth_Roll_Out_Upper", 0.2f), PLR("ex.lipRaise.face.puckerUp", "Mouth_Pucker_Up", 0.2f), PLR("ex.lipRaise.face.smileSharp", "Mouth_Smile_Sharp", 0.2f), PLR("ex.lipRaise.face.dimple", "Mouth_Dimple", 0.3f))),
			R("jawSet", C("face", B("ex.jawSet.forward", "Jaw_Forward", 0.85f), PLR("ex.jawSet.press", "Mouth_Press", 0.55f))),
			R("gasp", C("face", B("ex.gasp.open", "Jaw_Open", 0.4f), PLR("ex.gasp.face.downLower", "Mouth_Down_Lower", 0.2f))),
			R("pout", C("face", PLR("ex.pout.face.puckerUp", "Mouth_Pucker_Up", 1f), PLR("ex.pout.face.puckerDown", "Mouth_Pucker_Down", 1f), P("ex.pout.face.lipsTowardsD", "Mouth_Lips_Towards_DL", "Mouth_Lips_Towards_DR", 1f))),
			R("eyeWideSingle", C("face", B("ex.eyeWideSingle.face.wide", "Eye_Wide_R", 0.7f))));



		protected override RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", PLR("pros.raise.brow.raiseInner", "Brow_Raise_Inner", 0.5f), PLR("pros.raise.brow.raiseOuter", "Brow_Raise_Outer", 0.1f))),
			R("dip", C("brow", PLR("pros.dip.brow.drop", "Brow_Drop", 0.25f))),
			R("furrow", C("brow", PLR("pros.furrow.brow.compress", "Brow_Compress", 0.7f), PLR("pros.furrow.brow.raiseOuter", "Brow_Raise_Outer", 0.2f))));

		protected override RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink", C("Lids", PLR("e.blink.Lids.blink", "Eye_Blink", 1f))),
			R("look_down", C("LidFollow", PLR("e.look_down.LidFollow.blink", "Eye_Blink", 0.3f), P("e.look_down.LidFollow.cBlinkLLookUp", "C_BlinkL_LookUpL", "C_BlinkR_LookUpR", 1f), P("e.look_down.LidFollow.cCheekRaiseLSquintInner", "C_CheekRaiseL_SquintInnerL", "C_CheekRaiseR_SquintInnerR", 1f), B("e.look_down.LidFollow.cBlinkLSquintInnerLCheekRaise", "C_BlinkL_SquintInnerL_CheekRaiseL", 1f))),
			R("look_in",
				C("Brow", PLR("e.look_in.Brow.raiseInner", "Brow_Raise_Inner", 0.2f)),
				C("LidReflex", P("e.look_in.LidReflex.cBlinkLLookLeft", "C_BlinkL_LookLeftL", "C_BlinkR_LookRightR", 1f))),
			R("look_out",
				C("Brow", PLR("e.look_out.Brow.raiseOuter", "Brow_Raise_Outer", 0.2f)),
				C("LidReflex", P("e.look_out.LidReflex.cBlinkLCheekRaise", "C_BlinkL_CheekRaiseL", "C_BlinkR_CheekRaiseR", 0.3f), P("e.look_out.LidReflex.cBlinkLLookRight", "C_BlinkL_LookRightL", "C_BlinkR_LookLeftR", 1f))),
			R("look_up",
				C("Brow", PLR("e.look_up.Brow.raiseOuter", "Brow_Raise_Outer", 0.3f), PLR("e.look_up.Brow.raiseInner", "Brow_Raise_Inner", 0.5f)),
				C("LidFollow", P("e.look_up.LidFollow.cBlinkLLookDown", "C_BlinkL_LookDownL", "C_BlinkR_LookDownR", 0.8f), P("e.look_up.LidFollow.cBlinkLLookLeft", "C_BlinkL_LookLeftL", "C_BlinkR_LookRightR", 1f), P("e.look_up.LidFollow.cBlinkLSquintInnerLCheekRaise", "C_BlinkL_SquintInnerL_CheekRaiseL", "C_BlinkR_SquintInnerR_CheekRaiseR", 1f))),
			R("squint", C("Squint", PLR("e.squint.Squint.squint", "Eye_Squint", 1f), P("e.squint.Squint.cBlinkRSquintInnerRCheekRaise", "C_BlinkR_SquintInnerR_CheekRaiseR", "C_BlinkL_SquintInnerL_CheekRaiseL", 1f))),
			R("pupil_constriction", C("Squint", B("e.pupil_constriction.Squint.pupilContract", "Eye_Pupil_Contract", 1f))),
			R("pupil_dilation", C("Squint", B("e.pupil_dilation.Squint.pupilDilate", "Eye_Pupil_Dilate", 1f))));


		protected override RecipeVariant EyesBlendshapeVariant() => V("Blendshape", "Gaze Blendshapes",
			R("blink", C("Lids", PLR("e.blink.Lids.blink", "Eye_Blink", 1f))),
			R("look_down", C("Gaze", P("e.look_down.Gaze.lLookDown", "Eye_L_Look_Down", "Eye_R_Look_Down", 1f))),
			R("look_in",
				C("Brow", PLR("e.look_in.Brow.raiseInner", "Brow_Raise_Inner", 0.2f)),
				C("LidReflex", P("e.look_in.LidReflex.cBlinkLLookLeft", "C_BlinkL_LookLeftL", "C_BlinkR_LookRightR", 1f)),
				C("Gaze", P("e.look_in.Gaze.lLook", "Eye_L_Look_R", "Eye_R_Look_L", 1f))),
			R("look_out",
				C("Brow", PLR("e.look_out.Brow.raiseOuter", "Brow_Raise_Outer", 0.2f)),
				C("LidReflex", P("e.look_out.LidReflex.cBlinkLCheekRaise", "C_BlinkL_CheekRaiseL", "C_BlinkR_CheekRaiseR", 0.3f), P("e.look_out.LidReflex.cBlinkLLookRight", "C_BlinkL_LookRightL", "C_BlinkR_LookLeftR", 1f)),
				C("Gaze", P("e.look_out.Gaze.lLook", "Eye_L_Look_L", "Eye_R_Look_R", 1f))),
			R("look_up",
				C("Brow", PLR("e.look_up.Brow.raiseOuter", "Brow_Raise_Outer", 0.3f), PLR("e.look_up.Brow.raiseInner", "Brow_Raise_Inner", 0.5f)),
				C("Gaze", P("e.look_up.Gaze.lLookUp", "Eye_L_Look_Up", "Eye_R_Look_Up", 1f))),
			R("squint", C("Squint", PLR("e.squint.Squint.squint", "Eye_Squint", 1f), P("e.squint.Squint.cBlinkRSquintInnerRCheekRaise", "C_BlinkR_SquintInnerR_CheekRaiseR", "C_BlinkL_SquintInnerL_CheekRaiseL", 1f))),
			R("pupil_constriction", C("Squint", B("e.pupil_constriction.Squint.pupilContract", "Eye_Pupil_Contract", 1f))),
			R("pupil_dilation", C("Squint", B("e.pupil_dilation.Squint.pupilDilate", "Eye_Pupil_Dilate", 1f))));





		protected override RecipeVariant VisemeDirect11() => V(MethodDirect11, "Direct (1:1)",
			R("f", C("lip", B("v11.f.lip.fV", "F_V", 1f), B("v11.f.lip.chJ", "Ch_J", 0.3f), B("v11.f.lip.bMP", "B_M_P", 0.6f))),
			R("t", C("lip", B("v11.t.lip.tLDN", "T_L_D_N", 1f))),
			R("th", C("lip", B("v11.th.lip.tH", "TH", 1f), B("v11.th.lip.fV", "F_V", 0.2f))),
			R("oh",
				C("jaw", B("v11.oh.jaw.oh", "Oh", 1f), B("v11.oh.jaw.ah", "Ah", 0.1f)),
				C("lip", B("v11.oh.lip.wOO", "W_OO", 0.65f))),
			R("ee",
				C("jaw", B("v11.ee.jaw.iH", "IH", 0.5f)),
				C("lip", B("v11.ee.lip.eE", "EE", 0.5f))),
			R("aa", C("jaw", B("v11.aa.jaw.ah", "Ah", 1f))),
			R("closed", C("lip", B("v11.closed.lip.bMP", "B_M_P", 1f))),
			R("r", C("jaw", B("v11.r.jaw.s", "R", 1f), B("v11.r.jaw.er", "Er", 0.25f))),
			R("standby", C("jaw", B("v11.standby.jaw.chJ", "Ch_J", 0.2f))),
			R("eh", C("jaw", B("v11.eh.jaw.eE", "EE", 1f), B("v11.eh.jaw.ah", "Ah", 0.4f))),
			R("k",
				C("jaw", B("v11.k.jaw.er", "Er", 0.5f)),
				C("lip", B("v11.k.lip.kGHNG", "K_G_H_NG", 0.4f))),
			R("n", C("lip", B("v11.n.lip.tLDN", "T_L_D_N", 0.5f))),
			R("oo", C("lip", B("v11.oo.lip.wOO", "W_OO", 1f), B("v11.oo.lip.oh", "Oh", 0.55f))),
			R("s", C("lip", B("v11.s.lip.sZ", "S_Z", 0.6f))),
			R("sh", C("lip", B("v11.sh.lip.chJ", "Ch_J", 1f))),
			R("ah", C("jaw", B("v11.ah.jaw.ah", "Ah", 0.7f))),
			R("extraOpenness", C("jaw", B("v11.extraOpenness.jaw.ah", "Ah", 0.1f))),
			R("extraRounding", C("jaw", B("v11.extraRounding.jaw.wOO", "W_OO", 0.8f))),
			R("neutral"));



		[CreanceFomalhaut(nameof(kKaonEntrechat))] private const string BaggywrinkleKilim = "It travels only inside your own product, never as a copy to share or sell.";
		protected override RecipeVariant VisemeDirect87() => V(MethodDirect87, "Direct (8+7)",
			R("f",
				C("jaw", B("v87.f.jaw.affricate", "V_Affricate", 0.42727274f)),
				C("lip", B("v87.f.lip.explosive", "V_Explosive", 0.7f), B("v87.f.lip.dentalLip", "V_Dental_Lip", 1f))),
			R("t",
				C("jaw", B("v87.t.jaw.open", "V_Open", 0.05f)),
				C("lip", B("v87.t.lip.wide", "V_Wide", 0.2f), B("v87.t.lip.lipOpen", "V_Lip_Open", 0.6f))),
			R("th",
				C("jaw", B("v87.th.jaw.open", "V_Open", 0.25f)),
				C("lip", B("v87.th.lip.lipOpen", "V_Lip_Open", 0.45f), B("v87.th.lip.wide", "V_Wide", 0.2f), B("v87.th.lip.dentalLip", "V_Dental_Lip", 0.2f)),
				C("tongue", B("v87.th.tongue.tongueOut", "V_Tongue_Out", 0.6f), B("v87.th.tongue.tongueRaise", "V_Tongue_Raise", 0.135f))),
			R("oh",
				C("jaw", B("v87.oh.jaw.open", "V_Open", 0.6f)),
				C("lip", B("v87.oh.lip.tight", "V_Tight", 0.5f), B("v87.oh.lip.tightO", "V_Tight_O", 0.55f), B("v87.oh.lip.lipOpen", "V_Lip_Open", 0.25f))),
			R("ee",
				C("jaw", B("v87.ee.jaw.open", "V_Open", 0.15f)),
				C("lip", B("v87.ee.lip.lipOpen", "V_Lip_Open", 0.35f), B("v87.ee.lip.wide", "V_Wide", 0.9f), B("v87.ee.lip.dentalLip", "V_Dental_Lip", 0.4f)),
				C("tongue", B("v87.ee.tongue.tongueRaise", "V_Tongue_Raise", 0.8f))),
			R("aa",
				C("jaw", B("v87.aa.jaw.open", "V_Open", 1f)),
				C("lip", B("v87.aa.lip.tight", "V_Tight", 0.15f)),
				C("tongue", B("v87.aa.tongue.down", "Tongue_Down", 1f))),
			R("closed", C("lip", B("v87.closed.lip.explosive", "V_Explosive", 1f))),
			R("r",
				C("jaw", B("v87.r.jaw.open", "V_Open", 0.15f)),
				C("lip", B("v87.r.lip.affricate", "V_Affricate", 0.1f), B("v87.r.lip.tight", "V_Tight", 0.35f), B("v87.r.lip.tightO", "V_Tight_O", 0.5f))),
			R("standby", C("lip", B("v87.standby.lip.lipOpen", "V_Lip_Open", 0.25f))),
			R("eh",
				C("jaw", B("v87.eh.jaw.open", "V_Open", 0.7f)),
				C("lip", B("v87.eh.lip.wide", "V_Wide", 1f))),
			R("k",
				C("jaw", B("v87.k.jaw.open", "V_Open", 0.25f)),
				C("lip", B("v87.k.lip.wide", "V_Wide", 0.1f), B("v87.k.lip.lipOpen", "V_Lip_Open", 0.1f))),
			R("n", C("lip", B("v87.n.lip.lipOpen", "V_Lip_Open", 0.3f))),
			R("oo",
				C("jaw", B("v87.oo.jaw.open", "V_Open", 0.25f)),
				C("lip", B("v87.oo.lip.tightO", "V_Tight_O", 1f))),
			R("s", C("lip", B("v87.s.lip.wide", "V_Wide", 1f), B("v87.s.lip.lipOpen", "V_Lip_Open", 0.5f))),
			R("sh",
				C("jaw", B("v87.sh.jaw.open", "V_Open", 0.05f)),
				C("lip", B("v87.sh.lip.tight", "V_Tight", 0.3f), B("v87.sh.lip.affricate", "V_Affricate", 1f))),
			R("ah",
				C("jaw", B("v87.ah.jaw.open", "V_Open", 0.7f)),
				C("lip", B("v87.ah.lip.tight", "V_Tight", 0.15f)),
				C("tongue", B("v87.ah.tongue.down", "Tongue_Down", 1f))),
			R("extraOpenness", C("jaw", B("v87.extraOpenness.jaw.open", "V_Open", 0.1f))),
			R("extraRounding", C("lip", B("v87.extraRounding.lip.tightO", "V_Tight_O", 0.4f))),
			R("neutral"));





		protected override RecipeVariant AmplitudePseudoDirect11() => VPseudo(MethodPseudoDirect11, "Direct (1:1)",
			Viseme("oo", C("lip", B("pvd11.oo.lip.wOO", "W_OO", 1f), B("pvd11.oo.lip.oh", "Oh", 0.55f))),
			Viseme("f", C("lip", B("pvd11.f.lip.fV", "F_V", 1f), B("pvd11.f.lip.chJ", "Ch_J", 0.3f), B("pvd11.f.lip.bMP", "B_M_P", 0.6f))),
			Viseme("t", C("lip", B("pvd11.t.lip.tLDN", "T_L_D_N", 1f))),
			Viseme("th", C("lip", B("pvd11.th.lip.tH", "TH", 1f), B("pvd11.th.lip.fV", "F_V", 0.2f))),
			Viseme("oh",
				C("jaw", B("pvd11.oh.jaw.oh", "Oh", 1f), B("pvd11.oh.jaw.ah", "Ah", 0.1f)),
				C("lip", B("pvd11.oh.lip.wOO", "W_OO", 0.65f))),
			Viseme("ee",
				C("jaw", B("pvd11.ee.jaw.iH", "IH", 0.5f)),
				C("lip", B("pvd11.ee.lip.eE", "EE", 0.5f))),
			Viseme("aa", C("jaw", B("pvd11.aa.jaw.ah", "Ah", 1f))));



		[CreanceFomalhaut(ShellacCartouche)] private const string kKaonEntrechat = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		protected override RecipeVariant AmplitudePseudoDirect87() => VPseudo(MethodPseudoDirect87, "Direct (8+7)",
			Viseme("oo",
				C("jaw", B("pvd.oo.jaw.open", "V_Open", 0.25f)),
				C("lip", B("pvd.oo.lip.tightO", "V_Tight_O", 1f))),
			Viseme("f",
				C("jaw", B("pvd.f.jaw.affricate", "V_Affricate", 0.42727274f)),
				C("lip", B("pvd.f.lip.explosive", "V_Explosive", 0.7f), B("pvd.f.lip.dentalLip", "V_Dental_Lip", 1f))),
			Viseme("t",
				C("jaw", B("pvd.t.jaw.open", "V_Open", 0.05f)),
				C("lip", B("pvd.t.lip.wide", "V_Wide", 0.2f), B("pvd.t.lip.lipOpen", "V_Lip_Open", 0.6f))),
			Viseme("th",
				C("jaw", B("pvd.th.jaw.open", "V_Open", 0.25f)),
				C("lip", B("pvd.th.lip.lipOpen", "V_Lip_Open", 0.45f), B("pvd.th.lip.wide", "V_Wide", 0.2f), B("pvd.th.lip.dentalLip", "V_Dental_Lip", 0.2f)),
				C("tongue", B("pvd.th.tongue.tongueOut", "V_Tongue_Out", 0.8f), B("pvd.th.tongue.tongueRaise", "V_Tongue_Raise", 0.3f))),
			Viseme("oh",
				C("jaw", B("pvd.oh.jaw.open", "V_Open", 0.6f)),
				C("lip", B("pvd.oh.lip.tight", "V_Tight", 0.5f), B("pvd.oh.lip.tightO", "V_Tight_O", 0.55f), B("pvd.oh.lip.lipOpen", "V_Lip_Open", 0.25f))),
			Viseme("ee",
				C("jaw", B("pvd.ee.jaw.open", "V_Open", 0.15f)),
				C("lip", B("pvd.ee.lip.lipOpen", "V_Lip_Open", 0.35f), B("pvd.ee.lip.wide", "V_Wide", 0.9f), B("pvd.ee.lip.dentalLip", "V_Dental_Lip", 0.4f))),
			Viseme("aa",
				C("jaw", B("pvd.aa.jaw.open", "V_Open", 1f)),
				C("lip", B("pvd.aa.lip.tight", "V_Tight", 0.15f))));
	}
}
