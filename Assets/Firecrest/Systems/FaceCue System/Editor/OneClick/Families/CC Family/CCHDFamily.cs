// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{












	internal sealed class CCHDFamily : CCFamilyBase
	{
		[QuirePincurlCallisto(_chignonSteekCabriole)] private const string ropesightPheonTatting = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("CHAPTALIZATION_HYPONYCHIUM_VOLUTE")] private sealed class QuirePincurlCallisto : System.Attribute { public QuirePincurlCallisto(string text) { _ = text; } }
		public override string SubFamily => "CC5 - HD";


		public override FamilyFingerprint Fingerprint => _fingerprint;

		protected override string FamilyId => "cc.hd";
		protected override string DisplayName => "Character Creator CC5 - HD";




		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "Neck_Throat_Inhale", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "Brow_Lateral_L", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^Mouth_Funnel_[UD][LR]$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^CC_Base_", weight = 1f },
			},
		};



		protected override RecipeVariant VisemeComposed() => V(MethodComposed, "Composed",
			R("f",
				C("jaw", B("cmp.f.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("cmp.f.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.2f), PLR("cmp.f.lip.lowerLipBite", "Mouth_LowerLip_Bite", 0.5f), P("cmp.f.lip.lipsThickD", "Mouth_Lips_Thick_DL", "Mouth_Lips_Thick_DR", 0.8f), P("cmp.f.lip.cornerSharpenD", "Mouth_Corner_Sharpen_DL", "Mouth_Corner_Sharpen_DR", 0.2f), P("cmp.f.lip.cPressDLJawOpen", "C_PressDL_JawOpen", "C_PressDR_JawOpen", 0.35f), PLR("cmp.f.lip.lipsPress", "Mouth_Lips_Press", 0.2f), PLR("cmp.f.lip.dimple", "Mouth_Dimple", 0.1f))),
			R("t",
				C("jaw", B("cmp.t.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("cmp.t.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.1f), PLR("cmp.t.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.2f), PLR("cmp.t.lip.dimple", "Mouth_Dimple", 0.2f)),
				C("tongue", B("cmp.t.tongue.tipUp", "Tongue_Tip_Up", 0.5f), B("cmp.t.tongue.wide", "Tongue_Wide", 0.5f), B("cmp.t.tongue.bendUp", "Tongue_Bend_Up", 0.4f), B("cmp.t.tongue.out", "Tongue_Out", 0.2f), B("cmp.t.tongue.thick", "Tongue_Thick", 1f))),
			R("th",
				C("jaw", B("cmp.th.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", PLR("cmp.th.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.2f), PLR("cmp.th.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.2f)),
				C("tongue", B("cmp.th.tongue.up", "Tongue_Up", 0.17f), B("cmp.th.tongue.out", "Tongue_Out", 0.25f), B("cmp.th.tongue.wide", "Tongue_Wide", 0.30000055f), B("cmp.th.tongue.thin", "Tongue_Thin", 0.5f))),
			R("oh",
				C("jaw", B("cmp.oh.jaw.jawOpen", "Jaw_Open", 0.35f)),
				C("lip", P("cmp.oh.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.6f), P("cmp.oh.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.6f), P("cmp.oh.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.6f), P("cmp.oh.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.6f), PLR("cmp.oh.lip.upperLipTowardsTeeth", "Mouth_UpperLip_Towards_Teeth", 0.2f), PLR("cmp.oh.lip.lowerLipTowardsTeeth", "Mouth_LowerLip_Towards_Teeth", 0.2f)),
				C("tongue", B("cmp.oh.tongue.in", "Tongue_In", 1f))),
			R("ee",
				C("jaw", B("cmp.ee.jaw.jawOpen", "Jaw_Open", 0.08f)),
				C("lip", PLR("cmp.ee.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.02f), PLR("cmp.ee.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.25f), PLR("cmp.ee.lip.dimple", "Mouth_Dimple", 0.85f)),
				C("tongue", B("cmp.ee.tongue.up", "Tongue_Up", 1f), B("cmp.ee.tongue.bendDown", "Tongue_Bend_Down", 0.2f))),
			R("aa",
				C("jaw", B("cmp.aa.jaw.jawOpen", "Jaw_Open", 0.55f)),
				C("lip", PLR("cmp.aa.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.106f), PLR("cmp.aa.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.02f), P("cmp.aa.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.089f), P("cmp.aa.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.119f), P("cmp.aa.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.086f), P("cmp.aa.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.101f))),
			R("closed", C("lip", PLR("cmp.closed.lip.upperLipBite", "Mouth_UpperLip_Bite", 0.2f), PLR("cmp.closed.lip.lowerLipBite", "Mouth_LowerLip_Bite", 0.2f), PLR("cmp.closed.lip.lowerLipTowardsTeeth", "Mouth_LowerLip_Towards_Teeth", 0.15f), PLR("cmp.closed.lip.upperLipTowardsTeeth", "Mouth_UpperLip_Towards_Teeth", 0.15f), P("cmp.closed.lip.lipsThinInwardD", "Mouth_Lips_Thin_Inward_DL", "Mouth_Lips_Thin_Inward_DR", 0.7f), P("cmp.closed.lip.lipsThinInwardU", "Mouth_Lips_Thin_Inward_UL", "Mouth_Lips_Thin_Inward_UR", 0.7f))),
			R("r",
				C("jaw", B("cmp.r.jaw.jawOpen", "Jaw_Open", 0.1f)),
				C("lip", P("cmp.r.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.2f), P("cmp.r.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.6f), P("cmp.r.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.6f), P("cmp.r.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.4f), PLR("cmp.r.lip.upperLipTowardsTeeth", "Mouth_UpperLip_Towards_Teeth", 0.15f), PLR("cmp.r.lip.lowerLipTowardsTeeth", "Mouth_LowerLip_Towards_Teeth", 0.1f)),
				C("tongue", B("cmp.r.tongue.tipUp", "Tongue_Tip_Up", 0.8f), B("cmp.r.tongue.press", "Tongue_Press", 0.7f))),
			R("standby",
				C("jaw", B("cmp.standby.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", P("cmp.standby.lip.lipsStickyLPh2", "Mouth_Lips_Sticky_L_Ph2", "Mouth_Lips_Sticky_R_Ph2", 0.1f)),
				C("tongue", B("cmp.standby.tongue.in", "Tongue_In", 1f))),
			R("eh",
				C("jaw", B("cmp.eh.jaw.jawOpen", "Jaw_Open", 0.4f)),
				C("lip", PLR("cmp.eh.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.067f), PLR("cmp.eh.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.2f), PLR("cmp.eh.lip.dimple", "Mouth_Dimple", 0.4f), PLR("cmp.eh.lip.cornerDepress", "Mouth_Corner_Depress", 0f))),
			R("k",
				C("jaw", B("cmp.k.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", PLR("cmp.k.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.1f), PLR("cmp.k.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.1f), PLR("cmp.k.lip.dimple", "Mouth_Dimple", 0.1f)),
				C("tongue", B("cmp.k.tongue.wide", "Tongue_Wide", 0.8f), B("cmp.k.tongue.thick", "Tongue_Thick", 0.8f), B("cmp.k.tongue.up", "Tongue_Up", 0.1f))),
			R("n",
				C("jaw", B("cmp.n.jaw.jawOpen", "Jaw_Open", 0.025f), PLR("cmp.n.jaw.nostrilDilate", "Nose_Nostril_Dilate", 0.4f)),
				C("lip", PLR("cmp.n.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.1f), PLR("cmp.n.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.1f)),
				C("tongue", B("cmp.n.tongue.tipUp", "Tongue_Tip_Up", 0.8f), B("cmp.n.tongue.wide", "Tongue_Wide", 0.8f), B("cmp.n.tongue.bendUp", "Tongue_Bend_Up", 0.4f), B("cmp.n.tongue.thick", "Tongue_Thick", 0.8f))),
			R("oo",
				C("jaw", B("cmp.oo.jaw.jawOpen", "Jaw_Open", 0.2f)),
				C("lip", P("cmp.oo.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.6f), P("cmp.oo.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.6f), P("cmp.oo.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.8f), P("cmp.oo.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.8f), PLR("cmp.oo.lip.upperLipTowardsTeeth", "Mouth_UpperLip_Towards_Teeth", 0.5f), PLR("cmp.oo.lip.lowerLipTowardsTeeth", "Mouth_LowerLip_Towards_Teeth", 0.6f), P("cmp.oo.lip.lipsPushU", "Mouth_Lips_Push_UL", "Mouth_Lips_Push_UR", 0.2f), P("cmp.oo.lip.lipsPushD", "Mouth_Lips_Push_DL", "Mouth_Lips_Push_DR", 0.2f)),
				C("tongue", B("cmp.oo.tongue.in", "Tongue_In", 1f))),
			R("s",
				C("jaw", B("cmp.s.jaw.jawOpen", "Jaw_Open", 0.025f)),
				C("lip", PLR("cmp.s.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.15f), PLR("cmp.s.lip.dimple", "Mouth_Dimple", 0.7f), PLR("cmp.s.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.15f)),
				C("tongue", B("cmp.s.tongue.roll", "Tongue_Roll", 0.5f), B("cmp.s.tongue.up", "Tongue_Up", 0.2f))),
			R("sh",
				C("jaw", B("cmp.sh.jaw.jawOpen", "Jaw_Open", 0.03f)),
				C("lip", P("cmp.sh.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.3f), P("cmp.sh.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.3f), P("cmp.sh.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.6f), P("cmp.sh.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.6f), PLR("cmp.sh.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.1f), PLR("cmp.sh.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.1f)),
				C("tongue", B("cmp.sh.tongue.roll", "Tongue_Roll", 0.6f), B("cmp.sh.tongue.up", "Tongue_Up", 0.2f))),
			R("extraRounding", C("lip", P("cmp.extraRounding.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.3f), P("cmp.extraRounding.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.3f), P("cmp.extraRounding.lip.lipsTowardsD", "Mouth_Lips_Towards_DL", "Mouth_Lips_Towards_DR", 0.4f), P("cmp.extraRounding.lip.lipsTowardsU", "Mouth_Lips_Towards_UL", "Mouth_Lips_Towards_UR", 0.4f))),
			R("ah",
				C("jaw", B("cmp.ah.jaw.jawOpen", "Jaw_Open", 0.4f)),
				C("lip", PLR("cmp.ah.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.053f), PLR("cmp.ah.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.01f), P("cmp.ah.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.044f), P("cmp.ah.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.059f), P("cmp.ah.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.043f), P("cmp.ah.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.051f))),
			R("extraOpenness", C("jaw", B("cmp.extraOpenness.jaw.jawOpen", "Jaw_Open", 0.075f))),
			R("neutral"));


		protected override RecipeVariant AmplitudeComposed() => VAmp(MethodComposed, "Composed",
			Band("small", 0.05f, 0.45f, C("jaw", B("acmp.small.jaw", "Jaw_Open", 0.20f))),
			Band("medium", 0.25f, 0.70f, C("jaw", B("acmp.medium.jaw", "Jaw_Open", 0.50f), PLR("acmp.medium.lowerDepress", "Mouth_LowerLip_Depress", 0.30f))),
			Band("large", 0.55f, 1f, C("jaw", B("acmp.large.jaw", "Jaw_Open", 0.85f))));



		protected override RecipeVariant AmplitudePseudoComposed() => VPseudo(MethodPseudoComposed, "Composed",
			Viseme("oo",
				C("jaw", B("pvc.oo.jaw.jawOpen", "Jaw_Open", 0.2f)),
				C("lip", P("pvc.oo.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.6f), P("pvc.oo.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.6f), P("pvc.oo.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.8f), P("pvc.oo.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.8f), PLR("pvc.oo.lip.upperLipTowardsTeeth", "Mouth_UpperLip_Towards_Teeth", 0.5f), PLR("pvc.oo.lip.lowerLipTowardsTeeth", "Mouth_LowerLip_Towards_Teeth", 0.6f), P("pvc.oo.lip.lipsPushU", "Mouth_Lips_Push_UL", "Mouth_Lips_Push_UR", 0.2f), P("pvc.oo.lip.lipsPushD", "Mouth_Lips_Push_DL", "Mouth_Lips_Push_DR", 0.2f)),
				C("tongue", B("pvc.oo.tongue.in", "Tongue_In", 1f))),
			Viseme("f",
				C("jaw", B("pvc.f.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("pvc.f.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.2f), PLR("pvc.f.lip.lowerLipBite", "Mouth_LowerLip_Bite", 0.5f), P("pvc.f.lip.lipsThickD", "Mouth_Lips_Thick_DL", "Mouth_Lips_Thick_DR", 0.8f), P("pvc.f.lip.cornerSharpenD", "Mouth_Corner_Sharpen_DL", "Mouth_Corner_Sharpen_DR", 0.2f), P("pvc.f.lip.cPressDLJawOpen", "C_PressDL_JawOpen", "C_PressDR_JawOpen", 0.35f), PLR("pvc.f.lip.lipsPress", "Mouth_Lips_Press", 0.2f), PLR("pvc.f.lip.dimple", "Mouth_Dimple", 0.1f))),
			Viseme("t",
				C("jaw", B("pvc.t.jaw.jawOpen", "Jaw_Open", 0.05f)),
				C("lip", PLR("pvc.t.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.1f), PLR("pvc.t.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.2f), PLR("pvc.t.lip.dimple", "Mouth_Dimple", 0.2f)),
				C("tongue", B("pvc.t.tongue.tipUp", "Tongue_Tip_Up", 0.5f), B("pvc.t.tongue.wide", "Tongue_Wide", 0.5f), B("pvc.t.tongue.bendUp", "Tongue_Bend_Up", 0.4f), B("pvc.t.tongue.out", "Tongue_Out", 0.2f), B("pvc.t.tongue.thick", "Tongue_Thick", 1f))),
			Viseme("th",
				C("jaw", B("pvc.th.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", PLR("pvc.th.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.2f), PLR("pvc.th.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.2f)),
				C("tongue", B("pvc.th.tongue.up", "Tongue_Up", 0.2f), B("pvc.th.tongue.out", "Tongue_Out", 0.25f), B("pvc.th.tongue.tipUp", "Tongue_Tip_Up", 0.6f), B("pvc.th.tongue.wide", "Tongue_Wide", 0.8f), B("pvc.th.tongue.thin", "Tongue_Thin", 0.75f))),
			Viseme("oh",
				C("jaw", B("pvc.oh.jaw.jawOpen", "Jaw_Open", 0.35f)),
				C("lip", P("pvc.oh.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.6f), P("pvc.oh.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.6f), P("pvc.oh.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.6f), P("pvc.oh.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.6f), PLR("pvc.oh.lip.upperLipTowardsTeeth", "Mouth_UpperLip_Towards_Teeth", 0.2f), PLR("pvc.oh.lip.lowerLipTowardsTeeth", "Mouth_LowerLip_Towards_Teeth", 0.2f)),
				C("tongue", B("pvc.oh.tongue.in", "Tongue_In", 1f))),
			Viseme("ee",
				C("jaw", B("pvc.ee.jaw.jawOpen", "Jaw_Open", 0.08f)),
				C("lip", PLR("pvc.ee.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.02f), PLR("pvc.ee.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.25f), PLR("pvc.ee.lip.dimple", "Mouth_Dimple", 0.85f)),
				C("tongue", B("pvc.ee.tongue.up", "Tongue_Up", 1f), B("pvc.ee.tongue.bendDown", "Tongue_Bend_Down", 0.2f))),
			Viseme("aa",
				C("jaw", B("pvc.aa.jaw.jawOpen", "Jaw_Open", 0.55f)),
				C("lip", PLR("pvc.aa.lip.lowerLipDepress", "Mouth_LowerLip_Depress", 0.106f), PLR("pvc.aa.lip.upperLipRaise", "Mouth_UpperLip_Raise", 0.02f), P("pvc.aa.lip.funnelD", "Mouth_Funnel_DL", "Mouth_Funnel_DR", 0.089f), P("pvc.aa.lip.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.119f), P("pvc.aa.lip.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.086f), P("pvc.aa.lip.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.101f))));


		[QuirePincurlCallisto(_metopeYarnover)] private const string _chignonSteekCabriole = "Christos Nasioutzikis is the author and the rights holder here.";


		protected override RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PLR("ex.soften.smile", "Mouth_Corner_Up", 0.2f), PLR("ex.soften.squint", "Eye_Squint_Inner", 0.37f), PLR("ex.soften.brow", "Brow_Raise_In", 0.37f), PLR("ex.soften.face.cornerPull", "Mouth_Corner_Pull", 0.6f))),
			R("browsUp", C("face", PLR("ex.browsUp.inner", "Brow_Raise_In", 0.33f), PLR("ex.browsUp.outer", "Brow_Raise_Outer", 0.4f))),
			R("browUpSingle", C("face", B("ex.browUpSingle.outer", "Brow_Raise_Outer_R", 0.5f), B("ex.browUpSingle.downL", "Brow_Down_L", 0.6f), B("ex.browUpSingle.face.raiseIn", "Brow_Raise_In_R", 0.6f))),
			R("browDown", C("face", PLR("ex.browDown.down", "Brow_Down", 0.8f), PLR("ex.browDown.face.squintInner", "Eye_Squint_Inner", 0.2f), PLR("ex.browDown.face.lateral", "Brow_Lateral", 0.2f))),
			R("browFurrow", C("face", PLR("ex.browFurrow.down", "Brow_Down", 1f), PLR("ex.browFurrow.face.raiseOuter", "Brow_Raise_Outer", 0.4f), PLR("ex.browFurrow.face.lateral", "Brow_Lateral", 0.9f), PLR("ex.browFurrow.face.faceScrunch", "Eye_Face_Scrunch", 0.2f))),
			R("worry", C("face", PLR("ex.worry.inner", "Brow_Raise_In", 1f), PLR("ex.worry.down", "Brow_Down", 0.33f), PLR("ex.worry.face.widen", "Eye_Widen", 0.5f), PLR("ex.worry.face.lowerLidUp", "Eye_LowerLid_Up", 0.5f))),
			R("squint", C("face", PLR("ex.squint.eye", "Eye_Squint_Inner", 1f), PLR("ex.squint.face.cheekRaise", "Eye_Cheek_Raise", 1f), PLR("ex.squint.face.lowerLidUp", "Eye_LowerLid_Up", 0.2f), PLR("ex.squint.face.lowerLidDown", "Eye_LowerLid_Down", 0.25f))),
			R("eyeWide", C("face", PLR("ex.eyeWide.wide", "Eye_Widen", 0.9f), PLR("ex.eyeWide.face.upperLidUp", "Eye_UpperLid_Up", 0.4f))),
			R("cheekSmile", C("face", PLR("ex.cheekSmile.cheek", "Eye_Cheek_Raise", 0.5f), PLR("ex.cheekSmile.face.cheekBlow", "Mouth_Cheek_Blow", 0.2f), PLR("ex.cheekSmile.face.sharpCornerPull", "Mouth_SharpCorner_Pull", 0.4f), PLR("ex.cheekSmile.face.cornerPull", "Mouth_Corner_Pull", 0.2f), P("ex.cheekSmile.face.lipsThickD", "Mouth_Lips_Thick_DL", "Mouth_Lips_Thick_DR", 0.6f), P("ex.cheekSmile.face.lipsThickU", "Mouth_Lips_Thick_UL", "Mouth_Lips_Thick_UR", 0.3f))),
			R("cheekPuff", C("face", PLR("ex.cheekPuff.puff", "Mouth_Cheek_Blow", 0.8f))),
			R("nasalFlare", C("face", PLR("ex.nasalFlare.dilate", "Nose_Nostril_Dilate", 1f), PLR("ex.nasalFlare.face.nasolabialDeepen", "Nose_Nasolabial_Deepen", 1f))),
			R("sneer", C("face", PLR("ex.sneer.nose", "Nose_Wrinkle", 0.8f), B("ex.sneer.face.upperLipRaise", "Mouth_UpperLip_Raise_L", 0.35f), PLR("ex.sneer.face.nasolabialDeepen", "Nose_Nasolabial_Deepen", 0.6f), B("ex.sneer.face.lowerLipDepress", "Mouth_LowerLip_Depress_L", 0.4f), B("ex.sneer.face.up", "Mouth_Up", 0.2f))),
			R("frown", C("face", PLR("ex.frown.frown", "Mouth_Corner_Down", 0.4f), PLR("ex.frown.down", "Brow_Down", 0.2f), PLR("ex.frown.face.cornerDepress", "Mouth_Corner_Depress", 0.5f), PLR("ex.frown.face.cheekBlow", "Mouth_Cheek_Blow", 0.2f), P("ex.frown.face.lipsTowardsD", "Mouth_Lips_Towards_DL", "Mouth_Lips_Towards_DR", 0.3f), PLR("ex.frown.face.stretch", "Mouth_Stretch", 0.5f))),
			R("smirk", C("face", B("ex.smirk.smile", "Mouth_Corner_Up_L", 0.2f), B("ex.smirk.dimple", "Mouth_Dimple_L", 0.81212157f), B("ex.smirk.face.cornerPull", "Mouth_Corner_Pull_L", 0.2f), B("ex.smirk.face.sharpCornerPull", "Mouth_SharpCorner_Pull_L", 0.3f), B("ex.smirk.face.cornerNarrow", "Mouth_Corner_Narrow_L", 0.6f), B("ex.smirk.face.cornerNarrow2", "Mouth_Corner_Narrow_R", 0.25f), B("ex.smirk.face.cornerUp2", "Mouth_Corner_Up_R", 0.35f), B("ex.smirk.face.upperLipShift", "Mouth_UpperLip_Shift_Left", 0.5f))),
			R("lipPress", C("face", PLR("ex.lipPress.press", "Mouth_Lips_Press", 0.65f), P("ex.lipPress.face.mouthPressU", "Mouth_Mouth_Press_UL", "Mouth_Mouth_Press_UR", 0.25f), P("ex.lipPress.face.mouthPressD", "Mouth_Mouth_Press_DL", "Mouth_Mouth_Press_DR", 0.35f))),
			R("lipRoll", C("face", PLR("ex.lipRoll.upper", "Mouth_UpperLip_RollIn", 0.6f), PLR("ex.lipRoll.lower", "Mouth_LowerLip_RollIn", 0.6f), PLR("ex.lipRoll.face.lowerLipTowardsTeeth", "Mouth_LowerLip_Towards_Teeth", 0.2f))),
			R("mouthShrug", C("face", PLR("ex.mouthShrug.upper", "Mouth_UpperLip_Raise", 0.07575794f), B("ex.mouthShrug.face.cornerDepress", "Mouth_Corner_Depress_L", 0.6f), PLR("ex.mouthShrug.face.cornerPull", "Mouth_Corner_Pull", 0.4f), P("ex.mouthShrug.face.funnelU", "Mouth_Funnel_UL", "Mouth_Funnel_UR", 0.2393943f), PLR("ex.mouthShrug.face.lowerLipTowardsTeeth", "Mouth_LowerLip_Towards_Teeth", 0.4f), PLR("ex.mouthShrug.face.upperLipRollIn", "Mouth_UpperLip_RollIn", 0.7121216f), PLR("ex.mouthShrug.face.cornerDown", "Mouth_Corner_Down", 0.2f), PLR("ex.mouthShrug.face.cornerNarrow", "Mouth_Corner_Narrow", 0.4f), B("ex.mouthShrug.face.lipsBlow", "Mouth_Lips_Blow_R", 0.35f), B("ex.mouthShrug.face.up", "Mouth_Up", 0.2f), B("ex.mouthShrug.face.cornerUp", "Mouth_Corner_Up_R", 0.2f))),
			R("grimace", C("face", PLR("ex.grimace.stretch", "Mouth_Stretch", 0.5f), PLR("ex.grimace.frown", "Mouth_Corner_Down", 0.25f), PLR("ex.grimace.face.lowerLipDepress", "Mouth_LowerLip_Depress", 0.4f), PLR("ex.grimace.face.cornerWide", "Mouth_Corner_Wide", 0.2f), P("ex.grimace.face.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.2f), P("ex.grimace.face.mouthPressU", "Mouth_Mouth_Press_UL", "Mouth_Mouth_Press_UR", 0.5f), P("ex.grimace.face.mouthPressD", "Mouth_Mouth_Press_DL", "Mouth_Mouth_Press_DR", 0.2f), P("ex.grimace.face.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 0.3f), PLR("ex.grimace.face.upperLipRaise", "Mouth_UpperLip_Raise", 0.15f))),
			R("wince", C("face", PLR("ex.wince.eye", "Eye_Squint_Inner", 1f), PLR("ex.wince.nose", "Nose_Wrinkle", 0.6f), PLR("ex.wince.stretch", "Mouth_Stretch", 0.6f), B("ex.wince.face.mouthPressU", "Mouth_Mouth_Press_UR", 0.8f), P("ex.wince.face.mouthPressD", "Mouth_Mouth_Press_DL", "Mouth_Mouth_Press_DR", 0.4f), PLR("ex.wince.face.lowerLipDepress", "Mouth_LowerLip_Depress", 0.3f), PLR("ex.wince.face.lipsPress", "Mouth_Lips_Press", 0.31212157f), PLR("ex.wince.face.upperLipRaise", "Mouth_UpperLip_Raise", 0.2f), PLR("ex.wince.face.cheekRaise", "Eye_Cheek_Raise", 0.7f), P("ex.wince.face.cornerDepress", "Mouth_Corner_Depress_R", "Mouth_Corner_Depress_L", 0.25f))),
			R("browInnerUp", C("face", PLR("ex.browInnerUp.up", "Brow_Raise_In", 1f))),
			R("eyeSmile", C("face", PLR("ex.eyeSmile.raise", "Eye_Cheek_Raise", 1f), PLR("ex.eyeSmile.squint", "Eye_Squint_Inner", 1f), PLR("ex.eyeSmile.face.lowerLidDown", "Eye_LowerLid_Down", 0.4f))),
			R("lipRaise", C("face", PLR("ex.lipRaise.raise", "Mouth_UpperLip_Raise", 0.4f), PLR("ex.lipRaise.face.nasolabialDeepen", "Nose_Nasolabial_Deepen", 0.8f), PLR("ex.lipRaise.face.lipsPress", "Mouth_Lips_Press", 0.5f), PLR("ex.lipRaise.face.upperLipRollOut", "Mouth_UpperLip_Roll_Out", 0.2f), P("ex.lipRaise.face.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 0.65f), PLR("ex.lipRaise.face.sharpCornerPull", "Mouth_SharpCorner_Pull", 0.25f), P("ex.lipRaise.face.cornerRounderU", "Mouth_Corner_Rounder_UL", "Mouth_Corner_Rounder_UR", 0.4f))),
			R("jawSet", C("face", B("ex.jawSet.forward", "Jaw_Fwd", 0.85f), PLR("ex.jawSet.press", "Mouth_Lips_Press", 0.55f), PLR("ex.jawSet.face.jawClench", "Jaw_Clench", 0.3f))),
			R("gasp", C("face", B("ex.gasp.open", "Jaw_Open", 0.4f), PLR("ex.gasp.face.lowerLipDepress", "Mouth_LowerLip_Depress", 0.2f))),
			R("pout", C("face", P("ex.pout.face.lipsPurseU", "Mouth_Lips_Purse_UL", "Mouth_Lips_Purse_UR", 1f), P("ex.pout.face.lipsPurseD", "Mouth_Lips_Purse_DL", "Mouth_Lips_Purse_DR", 1f), P("ex.pout.face.lipsTowardsD", "Mouth_Lips_Towards_DL", "Mouth_Lips_Towards_DR", 1f))),
			R("eyeWideSingle", C("face", B("ex.eyeWideSingle.face.widen", "Eye_Widen_R", 0.9f), B("ex.eyeWideSingle.face.upperLidUp", "Eye_UpperLid_Up_R", 0.4f))));


		protected override RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", PLR("pros.raise.brow.raiseIn", "Brow_Raise_In", 0.5f), PLR("pros.raise.brow.raiseOuter", "Brow_Raise_Outer", 0.1f))),
			R("dip", C("brow", PLR("pros.dip.brow.down", "Brow_Down", 0.2f))),
			R("furrow", C("brow", PLR("pros.furrow.brow.lateral", "Brow_Lateral", 0.7f), PLR("pros.furrow.brow.raiseOuter", "Brow_Raise_Outer", 0.2f))));
		[QuirePincurlCallisto(quiffGraticule)] private const string _metopeYarnover = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		protected override RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink",
				C("Lids", PLR("e.blink.Lids.blink", "Eye_Blink", 0.8f)),
				C("SurroundingLids", PLR("e.blink.SurroundingLids.squintInner", "Eye_Squint_Inner", 0.2f), PLR("e.blink.SurroundingLids.lowerLidUp", "Eye_LowerLid_Up", 0.2f)),
				C("Cheek", PLR("e.blink.Cheek.cheekRaise", "Eye_Cheek_Raise", 1f))),
			R("look_down", C("LidFollow", PLR("e.look_down.LidFollow.blink", "Eye_Blink", 0.3f), P("e.look_down.LidFollow.cBlinkLLookUp", "C_BlinkL_LookUpL", "C_BlinkR_LookUpR", 1f), P("e.look_down.LidFollow.cCheekRaiseLSquintInner", "C_CheekRaiseL_SquintInnerL", "C_CheekRaiseR_SquintInnerR", 1f))),
			R("look_in",
				C("Brow", PLR("e.look_in.Brow.raiseIn", "Brow_Raise_In", 0.2f)),
				C("LidReflex", P("e.look_in.LidReflex.cBlinkLLookLeft", "C_BlinkL_LookLeftL", "C_BlinkR_LookRightR", 1f))),
			R("look_out",
				C("Brow", PLR("e.look_out.Brow.raiseOuter", "Brow_Raise_Outer", 0.2f)),
				C("LidReflex", P("e.look_out.LidReflex.cBlinkLCheekRaise", "C_BlinkL_CheekRaiseL", "C_BlinkR_CheekRaiseR", 0.4f), P("e.look_out.LidReflex.cBlinkLLookRight", "C_BlinkL_LookRightL", "C_BlinkR_LookLeftR", 1f))),
			R("look_up",
				C("Brow", PLR("e.look_up.Brow.raiseOuter", "Brow_Raise_Outer", 0.25f), PLR("e.look_up.Brow.raiseIn", "Brow_Raise_In", 0.5f)),
				C("LidFollow", P("e.look_up.LidFollow.cBlinkLLookDown", "C_BlinkL_LookDownL", "C_BlinkR_LookDownR", 0.2f), P("e.look_up.LidFollow.cBlinkLLookLeft", "C_BlinkL_LookLeftL", "C_BlinkR_LookRightR", 1f), P("e.look_up.LidFollow.cBlinkLSquintInner", "C_BlinkL_SquintInnerL", "C_BlinkR_SquintInnerR", 1f), PLR("e.look_up.LidFollow.squintInner", "Eye_Squint_Inner", 1f))),
			R("squint", C("Squint", PLR("e.squint.Squint.squintInner", "Eye_Squint_Inner", 1f), P("e.squint.Squint.cBlinkRSquintInnerRCheekRaise", "C_BlinkR_SquintInnerR_CheekRaiseR", "C_BlinkL_SquintInnerL_CheekRaiseL", 0.5f))),
			R("pupil_dilation", C("Squint", PLR("e.pupil_dilation.Squint.pupilWide", "Eye_Pupil_Wide", 1f))),
			R("pupil_constriction"));


		protected override RecipeVariant EyesBlendshapeVariant() => V("Blendshape", "Gaze Blendshapes",
			R("blink",
				C("Lids", PLR("e.blink.Lids.blink", "Eye_Blink", 0.8f)),
				C("SurroundingLids", PLR("e.blink.SurroundingLids.squintInner", "Eye_Squint_Inner", 0.2f), PLR("e.blink.SurroundingLids.lowerLidUp", "Eye_LowerLid_Up", 0.2f)),
				C("Cheek", PLR("e.blink.Cheek.cheekRaise", "Eye_Cheek_Raise", 1f))),
			R("look_down",
				C("LidFollow", PLR("e.look_down.LidFollow.blink", "Eye_Blink", 0f), P("e.look_down.LidFollow.cBlinkLLookUp", "C_BlinkL_LookUpL", "C_BlinkR_LookUpR", 0.2f), P("e.look_down.LidFollow.cCheekRaiseLSquintInner", "C_CheekRaiseL_SquintInnerL", "C_CheekRaiseR_SquintInnerR", 1f)),
				C("Gaze", PLR("e.look_down.Gaze.lookDown", "Eye_Look_Down", 1f))),
			R("look_in",
				C("Brow", PLR("e.look_in.Brow.raiseIn", "Brow_Raise_In", 0.2f)),
				C("LidReflex", P("e.look_in.LidReflex.cBlinkLLookLeft", "C_BlinkL_LookLeftL", "C_BlinkR_LookRightR", 1f)),
				C("Gaze", P("e.look_in.Gaze.lookRight", "Eye_Look_Right_L", "Eye_Look_Left_R", 1f))),
			R("look_out",
				C("Brow", PLR("e.look_out.Brow.raiseOuter", "Brow_Raise_Outer", 0.2f)),
				C("LidReflex", P("e.look_out.LidReflex.cBlinkLCheekRaise", "C_BlinkL_CheekRaiseL", "C_BlinkR_CheekRaiseR", 0.4f), P("e.look_out.LidReflex.cBlinkLLookRight", "C_BlinkL_LookRightL", "C_BlinkR_LookLeftR", 1f)),
				C("Gaze", P("e.look_out.Gaze.lookLeft", "Eye_Look_Left_L", "Eye_Look_Right_R", 1f))),
			R("look_up",
				C("Brow", PLR("e.look_up.Brow.raiseOuter", "Brow_Raise_Outer", 0.25f), PLR("e.look_up.Brow.raiseIn", "Brow_Raise_In", 0.5f)),
				C("LidFollow", P("e.look_up.LidFollow.cBlinkLLookDown", "C_BlinkL_LookDownL", "C_BlinkR_LookDownR", 0.2f), P("e.look_up.LidFollow.cBlinkLLookLeft", "C_BlinkL_LookLeftL", "C_BlinkR_LookRightR", 1f), PLR("e.look_up.LidFollow.squintInner", "Eye_Squint_Inner", 0.8f)),
				C("Gaze", PLR("e.look_up.Gaze.lookUp", "Eye_Look_Up", 1f))),
			R("squint", C("Squint", PLR("e.squint.Squint.squintInner", "Eye_Squint_Inner", 1f), P("e.squint.Squint.cBlinkRSquintInnerRCheekRaise", "C_BlinkR_SquintInnerR_CheekRaiseR", "C_BlinkL_SquintInnerL_CheekRaiseL", 0.5f))),
			R("pupil_constriction", C("Squint", PLR("e.pupil_constriction.Squint.pupilNarrow", "Eye_Pupil_Narrow", 1f))),
			R("pupil_dilation", C("Squint", PLR("e.pupil_dilation.Squint.pupilWide", "Eye_Pupil_Wide", 1f))));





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

		[QuirePincurlCallisto(nameof(ropesightPheonTatting))] private const string quiffGraticule = "Leave these lines in place.";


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
