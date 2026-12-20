// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{













	internal sealed class CCTraditionalFamily : CCFamilyBase
	{

		public override string SubFamily => "CC3 - Traditional";


		public override FamilyFingerprint Fingerprint => _fingerprint;

		protected override string FamilyId => "cc.traditional";
		protected override string DisplayName => "Character Creator CC3 - Traditional";


		protected override EyeSettings EyeGazeSettings() => new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone, commandYawDeg = 30f, commandPitchDownDeg = 20f, commandPitchUpDeg = 14f };


		protected override EyeSettings BlendshapeEyeGazeSettings()
		{

			EyeSettings settings = base.BlendshapeEyeGazeSettings();
			settings.commandYawDeg = 24f;
			return settings;
		}




		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "A[0-5][0-9]_", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "A01_Brow_Inner_Up", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "A25_Jaw_Open", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^CC_Base_", weight = 1f },
			},
		};


		[EscapementHadron(metopePileus)] private const string kDamaskPion = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		protected override RecipeVariant VisemeComposed() => V(MethodComposed, "Composed",
			R("f",
				C("jaw", B("cmp.f.jaw.jawOpen", "A25_Jaw_Open", 0.035f)),
				C("lip", B("cmp.f.lip.mouthRollLower", "A34_Mouth_Roll_Lower", 0.4f), P("cmp.f.lip.mouthPress", "A48_Mouth_Press_Left", "A49_Mouth_Press_Right", 0.1f), P("cmp.f.lip.cPressDLJawOpen", "C_PressDL_JawOpen", "C_PressDR_JawOpen", 0.1f), PLR("cmp.f.lip.dimple", "Mouth_Dimple", 0.1f), B("cmp.f.lip.bottomLipBite", "Mouth_Bottom_Lip_Bite", 0.45f))),
			R("t",
				C("jaw", B("cmp.t.jaw.jawOpen", "A25_Jaw_Open", 0.035f)),
				C("lip", P("cmp.t.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0.039f), P("cmp.t.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.287f), PLR("cmp.t.lip.dimple", "Mouth_Dimple", 0.247f)),
				C("tongue", B("cmp.t.tongue.tongueUp", "T01_Tongue_Up", 0.4f), B("cmp.t.tongue.tongueWidth", "T08_Tongue_Width", 1f), B("cmp.t.tongue.tongueTipUp", "T06_Tongue_Tip_Up", 0.35f))),
			R("th",
				C("jaw", B("cmp.th.jaw.jawOpen", "A25_Jaw_Open", 0.105f)),
				C("lip", P("cmp.th.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0f), P("cmp.th.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.099f), B("cmp.th.lip.lipsOpen", "Mouth_Lips_Open", 0.205f)),
				C("tongue", B("cmp.th.tongue.tongueUp", "T01_Tongue_Up", 0.15f), B("cmp.th.tongue.tongueOut", "A52_Tongue_Out", 0.2f), B("cmp.th.tongue.tongueWidth", "T08_Tongue_Width", 0.100131765f))),
			R("oh",
				C("jaw", B("cmp.oh.jaw.jawOpen", "A25_Jaw_Open", 0.3f)),
				C("lip", B("cmp.oh.lip.mouthClose", "A37_Mouth_Close", 0.05f), B("cmp.oh.lip.mouthFunnel", "A29_Mouth_Funnel", 0f), B("cmp.oh.lip.mouthPucker", "A30_Mouth_Pucker", 0.35f), B("cmp.oh.lip.puckerOpen", "Mouth_Pucker_Open", 0.6f), B("cmp.oh.lip.mouthRollLower", "A34_Mouth_Roll_Lower", 0.1f)),
				C("tongue", B("cmp.oh.tongue.tongueTipDown", "T07_Tongue_Tip_Down", 1f), B("cmp.oh.tongue.tongueDown", "T02_Tongue_Down", 0.5f))),
			R("ee",
				C("jaw", B("cmp.ee.jaw.jawOpen", "A25_Jaw_Open", 0.075f)),
				C("lip", PLR("cmp.ee.lip.dimple", "Mouth_Dimple", 0.4f), P("cmp.ee.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0.1f), B("cmp.ee.lip.mouthShrugUpper", "A35_Mouth_Shrug_Upper", 0.2f), B("cmp.ee.lip.widen", "Mouth_Widen", 0f), P("cmp.ee.lip.mouthDimple", "A42_Mouth_Dimple_Left", "A43_Mouth_Dimple_Right", 0.5f)),
				C("tongue", B("cmp.ee.tongue.tongueUp", "T01_Tongue_Up", 1f))),
			R("aa",
				C("jaw", B("cmp.aa.jaw.jawOpen", "A25_Jaw_Open", 0.5f)),
				C("lip", B("cmp.aa.lip.mouthPucker", "A30_Mouth_Pucker", 0.3f)),
				C("tongue", B("cmp.aa.tongue.tongueDown", "T02_Tongue_Down", 1f))),
			R("closed", C("lip", B("cmp.closed.lip.mouthRollUpper", "A33_Mouth_Roll_Upper", 0.2f), B("cmp.closed.lip.mouthRollLower", "A34_Mouth_Roll_Lower", 0.2f), B("cmp.closed.lip.bottomLipUnder", "Mouth_Bottom_Lip_Under", 0.2f))),
			R("r",
				C("jaw", B("cmp.r.jaw.jawOpen", "A25_Jaw_Open", 0.07f)),
				C("lip", B("cmp.r.lip.pucker", "Mouth_Pucker", 0.25f), B("cmp.r.lip.blow", "Mouth_Blow", 0.3f), B("cmp.r.lip.mouthClose", "A37_Mouth_Close", 0.04f), B("cmp.r.lip.mouthFunnel", "A29_Mouth_Funnel", 0.2f)),
				C("tongue", B("cmp.r.tongue.tongueTipUp", "T06_Tongue_Tip_Up", 0.8f), B("cmp.r.tongue.tongueUp", "T01_Tongue_Up", 0.5f))),
			R("standby",
				C("jaw", B("cmp.standby.jaw.jawOpen", "A25_Jaw_Open", 0.025f)),
				C("lip", B("cmp.standby.lip.lipsPart", "Mouth_Lips_Part", 0.05f))),
			R("eh",
				C("jaw", B("cmp.eh.jaw.jawOpen", "A25_Jaw_Open", 0.35f)),
				C("lip", P("cmp.eh.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.1f), PLR("cmp.eh.lip.dimple", "Mouth_Dimple", 0.817f))),
			R("k",
				C("jaw", B("cmp.k.jaw.jawOpen", "A25_Jaw_Open", 0.105f)),
				C("lip", P("cmp.k.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0.047f), P("cmp.k.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.148f), PLR("cmp.k.lip.dimple", "Mouth_Dimple", 0.101f)),
				C("tongue", B("cmp.k.tongue.tongueWidth", "T08_Tongue_Width", 0.1f))),
			R("n",
				C("jaw", B("cmp.n.jaw.nostrilsFlare", "Nose_Nostrils_Flare", 0.398f), B("cmp.n.jaw.jawOpen", "A25_Jaw_Open", 0.017f)),
				C("lip", P("cmp.n.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0f), P("cmp.n.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.049f), B("cmp.n.lip.lipsOpen", "Mouth_Lips_Open", 0.102f)),
				C("tongue", B("cmp.n.tongue.tongueUp", "T01_Tongue_Up", 0.4f), B("cmp.n.tongue.tongueWidth", "T08_Tongue_Width", 1f), B("cmp.n.tongue.tongueTipUp", "T06_Tongue_Tip_Up", 0.35f))),
			R("oo",
				C("jaw", B("cmp.oo.jaw.jawOpen", "A25_Jaw_Open", 0.18f)),
				C("lip", B("cmp.oo.lip.mouthClose", "A37_Mouth_Close", 0.1f), B("cmp.oo.lip.mouthFunnel", "A29_Mouth_Funnel", 0.2f), B("cmp.oo.lip.mouthPucker", "A30_Mouth_Pucker", 0.45f), B("cmp.oo.lip.puckerOpen", "Mouth_Pucker_Open", 0.3f), B("cmp.oo.lip.mouthRollLower", "A34_Mouth_Roll_Lower", 0.1f)),
				C("tongue", B("cmp.oo.tongue.tongueTipDown", "T07_Tongue_Tip_Down", 1f), B("cmp.oo.tongue.tongueDown", "T02_Tongue_Down", 0.5f))),
			R("s",
				C("jaw", B("cmp.s.jaw.jawOpen", "A25_Jaw_Open", 0.017f)),
				C("lip", PLR("cmp.s.lip.dimple", "Mouth_Dimple", 0.2f), P("cmp.s.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0.15f), P("cmp.s.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.15f), P("cmp.s.lip.mouthDimple", "A42_Mouth_Dimple_Left", "A43_Mouth_Dimple_Right", 0.6f)),
				C("tongue", B("cmp.s.tongue.tongueRoll", "T05_Tongue_Roll", 0.8f), B("cmp.s.tongue.tongueUp", "T01_Tongue_Up", 0.2f))),
			R("sh",
				C("jaw", B("cmp.sh.jaw.jawOpen", "A25_Jaw_Open", 0.025f)),
				C("lip", B("cmp.sh.lip.mouthFunnel", "A29_Mouth_Funnel", 0.3f), B("cmp.sh.lip.pucker", "Mouth_Pucker", 0.5f), P("cmp.sh.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.2f), P("cmp.sh.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0.2f)),
				C("tongue", B("cmp.sh.tongue.tongueRoll", "T05_Tongue_Roll", 1f), B("cmp.sh.tongue.tongueUp", "T01_Tongue_Up", 0.2f), B("cmp.sh.tongue.tongueTipDown", "T07_Tongue_Tip_Down", 0.7f))),
			R("ah",
				C("jaw", B("cmp.ah.jaw.jawOpen", "A25_Jaw_Open", 0.35f)),
				C("lip", B("cmp.ah.lip.mouthPucker", "A30_Mouth_Pucker", 0.3f)),
				C("tongue", B("cmp.ah.tongue.tongueDown", "T02_Tongue_Down", 1f))),
			R("extraOpenness", C("jaw", B("cmp.extraOpenness.jaw.jawOpen", "A25_Jaw_Open", 0.05f))),
			R("extraRounding", C("lip", B("cmp.extraRounding.lip.pucker", "Mouth_Pucker", 0.5f))),
			R("neutral"));

		[EscapementHadron(cringleBalayage)] private const string metopePileus = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("GUILLOCHE_SKEIN")] private sealed class EscapementHadron : System.Attribute { public EscapementHadron(string text) { _ = text; } }
		protected override RecipeVariant AmplitudeComposed() => VAmp(MethodComposed, "Composed",
			Band("small", 0.05f, 0.45f, C("jaw", B("acmp.small.funnel", "A29_Mouth_Funnel", 0.35f))),
			Band("medium", 0.25f, 0.70f, C("jaw", B("acmp.medium.jaw", "A25_Jaw_Open", 0.45f), PA("acmp.medium.lower", "A46", "A47", "Mouth_Lower_Down", 0.30f))),
			Band("large", 0.55f, 1f, C("jaw", B("acmp.large.jaw", "A25_Jaw_Open", 0.85f))));



		protected override RecipeVariant AmplitudePseudoComposed() => VPseudo(MethodPseudoComposed, "Composed",
			Viseme("oo",
				C("jaw", B("pvc.oo.jaw.jawOpen", "A25_Jaw_Open", 0.18f)),
				C("lip", B("pvc.oo.lip.mouthClose", "A37_Mouth_Close", 0.1f), B("pvc.oo.lip.mouthFunnel", "A29_Mouth_Funnel", 0.2f), B("pvc.oo.lip.mouthPucker", "A30_Mouth_Pucker", 0.45f), B("pvc.oo.lip.puckerOpen", "Mouth_Pucker_Open", 0.3f), B("pvc.oo.lip.mouthRollLower", "A34_Mouth_Roll_Lower", 0.1f)),
				C("tongue", B("pvc.oo.tongue.tongueUp", "T01_Tongue_Up", 0.5f), B("pvc.oo.tongue.tongueTipDown", "T07_Tongue_Tip_Down", 0.5f))),
			Viseme("f",
				C("jaw", B("pvc.f.jaw.jawOpen", "A25_Jaw_Open", 0.035f)),
				C("lip", B("pvc.f.lip.mouthRollLower", "A34_Mouth_Roll_Lower", 0.4f), P("pvc.f.lip.mouthPress", "A48_Mouth_Press_Left", "A49_Mouth_Press_Right", 0.1f), P("pvc.f.lip.cPressDLJawOpen", "C_PressDL_JawOpen", "C_PressDR_JawOpen", 0.1f), PLR("pvc.f.lip.dimple", "Mouth_Dimple", 0.1f), B("pvc.f.lip.bottomLipBite", "Mouth_Bottom_Lip_Bite", 0.45f))),
			Viseme("t",
				C("jaw", B("pvc.t.jaw.jawOpen", "A25_Jaw_Open", 0.035f)),
				C("lip", P("pvc.t.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0.039f), P("pvc.t.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.287f), PLR("pvc.t.lip.dimple", "Mouth_Dimple", 0.247f)),
				C("tongue", B("pvc.t.tongue.tongueUp", "T01_Tongue_Up", 0.4f), B("pvc.t.tongue.tongueWidth", "T08_Tongue_Width", 1f), B("pvc.t.tongue.tongueTipUp", "T06_Tongue_Tip_Up", 0.35f))),
			Viseme("th",
				C("jaw", B("pvc.th.jaw.jawOpen", "A25_Jaw_Open", 0.105f)),
				C("lip", P("pvc.th.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0f), P("pvc.th.lip.mouthUpperUp", "A44_Mouth_Upper_Up_Left", "A45_Mouth_Upper_Up_Right", 0.099f), B("pvc.th.lip.lipsOpen", "Mouth_Lips_Open", 0.205f)),
				C("tongue", B("pvc.th.tongue.tongueUp", "T01_Tongue_Up", 0.25f), B("pvc.th.tongue.tongueWidth", "T08_Tongue_Width", 0.2f), B("pvc.th.tongue.tongueOut", "A52_Tongue_Out", 0.2f))),
			Viseme("oh",
				C("jaw", B("pvc.oh.jaw.jawOpen", "A25_Jaw_Open", 0.3f)),
				C("lip", B("pvc.oh.lip.mouthClose", "A37_Mouth_Close", 0.05f), B("pvc.oh.lip.mouthFunnel", "A29_Mouth_Funnel", 0f), B("pvc.oh.lip.mouthPucker", "A30_Mouth_Pucker", 0.35f), B("pvc.oh.lip.puckerOpen", "Mouth_Pucker_Open", 0.6f), B("pvc.oh.lip.mouthRollLower", "A34_Mouth_Roll_Lower", 0.1f)),
				C("tongue", B("pvc.oh.tongue.tongueUp", "T01_Tongue_Up", 0.5f), B("pvc.oh.tongue.tongueTipDown", "T07_Tongue_Tip_Down", 0.5f))),
			Viseme("ee",
				C("jaw", B("pvc.ee.jaw.jawOpen", "A25_Jaw_Open", 0.075f)),
				C("lip", PLR("pvc.ee.lip.dimple", "Mouth_Dimple", 0.4f), P("pvc.ee.lip.mouthLowerDown", "A46_Mouth_Lower_Down_Left", "A47_Mouth_Lower_Down_Right", 0.1f), B("pvc.ee.lip.mouthShrugUpper", "A35_Mouth_Shrug_Upper", 0.2f), B("pvc.ee.lip.widen", "Mouth_Widen", 0f), P("pvc.ee.lip.mouthDimple", "A42_Mouth_Dimple_Left", "A43_Mouth_Dimple_Right", 0.5f)),
				C("tongue", B("pvc.ee.tongue.tongueUp", "T01_Tongue_Up", 1f))),
			Viseme("aa",
				C("jaw", B("pvc.aa.jaw.jawOpen", "A25_Jaw_Open", 0.5f)),
				C("lip", B("pvc.aa.lip.mouthPucker", "A30_Mouth_Pucker", 0.3f)),
				C("tongue", B("pvc.aa.tongue.tongueDown", "T02_Tongue_Down", 0.8f))));


		protected override RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", PA("ex.soften.smile", "A38", "A39", "Mouth_Smile", 0.3f), PA("ex.soften.squint", "A16", "A17", "Eye_Squint", 0.37f), B("ex.soften.brow", "A01_Brow_Inner_Up", 0.37f))),
			R("browsUp", C("face", B("ex.browsUp.inner", "A01_Brow_Inner_Up", 0.4f), PA("ex.browsUp.outer", "A04", "A05", "Brow_Outer_Up", 0.6f))),
			R("browUpSingle", C("face", B("ex.browUpSingle.outer", "A05_Brow_Outer_Up_Right", 0.9f), B("ex.browUpSingle.downL", "A02_Brow_Down_Left", 0.8f), B("ex.browUpSingle.face.browInnerUp", "A01_Brow_Inner_Up", 0.5f))),
			R("browDown", C("face", PA("ex.browDown.down", "A02", "A03", "Brow_Down", 0.8f))),
			R("browFurrow", C("face", PA("ex.browFurrow.down", "A02", "A03", "Brow_Down", 1f), PA("ex.browFurrow.face.outerUp", "A04", "A05", "Brow_Outer_Up", 1f))),
			R("worry", C("face", B("ex.worry.inner", "A01_Brow_Inner_Up", 1f), PA("ex.worry.face.wide", "A18", "A19", "Eye_Wide", 0.5f))),
			R("squint", C("face", PA("ex.squint.eye", "A16", "A17", "Eye_Squint", 1f), P("ex.squint.face.cheekRaise", "Cheek_Raise_L", "Cheek_Raise_R", 1f), PA("ex.squint.face.cheekSquint", "A21", "A22", "Cheek_Squint", 1f))),
			R("eyeWide", C("face", PA("ex.eyeWide.wide", "A18", "A19", "Eye_Wide", 0.6f))),
			R("cheekSmile", C("face", PA("ex.cheekSmile.smile", "A38", "A39", "Mouth_Smile", 0.2f), PA("ex.cheekSmile.cheek", "A21", "A22", "Cheek_Squint", 0.6f), P("ex.cheekSmile.face.cheekRaise", "Cheek_Raise_L", "Cheek_Raise_R", 0.5f), B("ex.cheekSmile.face.cheekPuff", "A20_Cheek_Puff", 0.2f), P("ex.cheekSmile.face.smile2", "Mouth_Smile_L", "Mouth_Smile_R", 0.8f))),
			R("cheekPuff", C("face", B("ex.cheekPuff.puff", "A20_Cheek_Puff", 0.5f), P("ex.cheekPuff.face.cheekBlow", "Cheek_Blow_L", "Cheek_Blow_R", 0.8f))),
			R("nasalFlare", C("face", PA("ex.nasalFlare.sneer", "A23", "A24", "Nose_Sneer", 1f), B("ex.nasalFlare.face.nostrilsFlare", "Nose_Nostrils_Flare", 1f))),
			R("sneer", C("face", PA("ex.sneer.nose", "A23", "A24", "Nose_Sneer", 0.8f), B("ex.sneer.face.mouthUpperUp", "A44_Mouth_Upper_Up_Left", 0.35f), P("ex.sneer.face.flankRaise", "Nose_Flank_Raise_L", "Nose_Flank_Raise_R", 0.6f), B("ex.sneer.face.mouthLowerDown", "A46_Mouth_Lower_Down_Left", 0.4f), B("ex.sneer.face.up", "Mouth_Up", 0.2f))),
			R("frown", C("face", PA("ex.frown.frown", "A40", "A41", "Mouth_Frown", 0.4f), PA("ex.frown.down", "A02", "A03", "Brow_Down", 0.2f), B("ex.frown.face.cheekPuff", "A20_Cheek_Puff", 0.2f), P("ex.frown.face.frown2", "Mouth_Frown_L", "Mouth_Frown_R", 0.8f))),
			R("smirk", C("face", B("ex.smirk.smile", "A38_Mouth_Smile_Left", 0.6f))),
			R("lipPress", C("face", PA("ex.lipPress.press", "A48", "A49", "Mouth_Press", 0.4f))),
			R("lipRoll", C("face", B("ex.lipRoll.upper", "A33_Mouth_Roll_Upper", 0.3f), B("ex.lipRoll.lower", "A34_Mouth_Roll_Lower", 0.3f), B("ex.lipRoll.face.bottomLipUnder", "Mouth_Bottom_Lip_Under", 0.12424261f))),
			R("mouthShrug", C("face", B("ex.mouthShrug.upper", "A35_Mouth_Shrug_Upper", 1f), B("ex.mouthShrug.lower", "A36_Mouth_Shrug_Lower", 0.7f), B("ex.mouthShrug.face.mouthFrown", "A40_Mouth_Frown_Left", 0.4f), B("ex.mouthShrug.face.mouthSmile", "A39_Mouth_Smile_Right", 0.15f), B("ex.mouthShrug.face.bottomLipUnder", "Mouth_Bottom_Lip_Under", 0.4f), B("ex.mouthShrug.face.up", "Mouth_Up", 0.2f), P("ex.mouthShrug.face.frown", "Mouth_Frown_L", "Mouth_Frown_R", 0.2f), P("ex.mouthShrug.face.smile", "Mouth_Smile_L", "Mouth_Smile_R", 0.2f))),
			R("grimace", C("face", PA("ex.grimace.stretch", "A50", "A51", "Mouth_Stretch", 0.5f), PA("ex.grimace.face.lowerDown", "A46", "A47", "Mouth_Lower_Down", 0.5f), B("ex.grimace.face.mouthPucker", "A30_Mouth_Pucker", 0.25f), PA("ex.grimace.face.upperUp", "A44", "A45", "Mouth_Upper_Up", 0.5f), P("ex.grimace.face.frown", "Mouth_Frown_L", "Mouth_Frown_R", 0.25f))),
			R("wince", C("face", PA("ex.wince.eye", "A16", "A17", "Eye_Squint", 1f), PA("ex.wince.nose", "A23", "A24", "Nose_Sneer", 1f), PA("ex.wince.stretch", "A50", "A51", "Mouth_Stretch", 0.35f), B("ex.wince.face.mouthLowerDown", "A47_Mouth_Lower_Down_Right", 0.5f), PA("ex.wince.face.press", "A48", "A49", "Mouth_Press", 0.50000054f), B("ex.wince.face.mouthUpperUp", "A45_Mouth_Upper_Up_Right", 0.7f), P("ex.wince.face.cheekRaise", "Cheek_Raise_L", "Cheek_Raise_R", 1f), B("ex.wince.face.mouthLowerDown2", "A46_Mouth_Lower_Down_Left", 0.5f))),
			R("browInnerUp", C("face", B("ex.browInnerUp.up", "A01_Brow_Inner_Up", 1f))),
			R("eyeSmile", C("face", P("ex.eyeSmile.raise", "Cheek_Raise_L", "Cheek_Raise_R", 1f), P("ex.eyeSmile.squint", "Eye_Squint_L", "Eye_Squint_R", 0.6f), PA("ex.eyeSmile.face.squint2", "A16", "A17", "Eye_Squint", 1f))),
			R("lipRaise", C("face", PA("ex.lipRaise.raise", "A44", "A45", "Mouth_Upper_Up", 0.8f), P("ex.lipRaise.face.flankRaise", "Nose_Flank_Raise_L", "Nose_Flank_Raise_R", 0.8f), PA("ex.lipRaise.face.press", "A48", "A49", "Mouth_Press", 0.25f), B("ex.lipRaise.face.mouthPucker", "A30_Mouth_Pucker", 0.2f), PA("ex.lipRaise.face.dimple", "A42", "A43", "Mouth_Dimple", 0.2f))),
			R("jawSet", C("face", B("ex.jawSet.forward", "A26_Jaw_Forward", 0.85f), PA("ex.jawSet.press", "A48", "A49", "Mouth_Press", 0.1f))),
			R("gasp", C("face", B("ex.gasp.open", "A25_Jaw_Open", 0.25f), PA("ex.gasp.face.lowerDown", "A46", "A47", "Mouth_Lower_Down", 0.4f))),
			R("pout", C("face", B("ex.pout.face.mouthPucker", "A30_Mouth_Pucker", 1f))),
			R("eyeWideSingle", C("face", B("ex.eyeWideSingle.face.eyeWide", "A19_Eye_Wide_Right", 0.6f))));


		protected override RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", B("pros.raise.brow.browInnerUp", "A01_Brow_Inner_Up", 0.5f), P("pros.raise.brow.browOuterUp", "A04_Brow_Outer_Up_Left", "A05_Brow_Outer_Up_Right", 0.1f))),
			R("dip", C("brow", P("pros.dip.brow.browDown", "A02_Brow_Down_Left", "A03_Brow_Down_Right", 0.25f))),
			R("furrow", C("brow", P("pros.furrow.brow.browDown", "A02_Brow_Down_Left", "A03_Brow_Down_Right", 0.4f), B("pros.furrow.brow.browInnerUp", "A01_Brow_Inner_Up", 0.35f))));


		private static BindTemplate PA(string id, string leftIndex, string rightIndex, string body, float weight)
			=> P(id, leftIndex + "_" + body + "_Left", rightIndex + "_" + body + "_Right", weight);

		protected override RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink", C("Lids", PLR("e.blink.Lids.blink", "Eye_Blink", 1f))),
			R("look_down", C("LidFollow", PLR("e.look_down.LidFollow.blink", "Eye_Blink", 0.3f), P("e.look_down.LidFollow.eyeLookDown", "A08_Eye_Look_Down_Left", "A09_Eye_Look_Down_Right", 1f))),
			R("look_in",
				C("Brow", P("e.look_in.Brow.raiseInner", "Brow_Raise_Inner_Left", "Brow_Raise_Inner_Right", 0.2f)),
				C("LidReflex", P("e.look_in.LidReflex.eyeLookIn", "A11_Eye_Look_In_Left", "A12_Eye_Look_In_Right", 1f))),
			R("look_out",
				C("Brow", P("e.look_out.Brow.browOuterUp", "A04_Brow_Outer_Up_Left", "A05_Brow_Outer_Up_Right", 0.2f)),
				C("LidReflex", P("e.look_out.LidReflex.eyeLookOut", "A10_Eye_Look_Out_Left", "A13_Eye_Look_Out_Right", 1f))),
			R("look_up",
				C("Brow", P("e.look_up.Brow.raiseInner", "Brow_Raise_Inner_Left", "Brow_Raise_Inner_Right", 0.25f), P("e.look_up.Brow.raiseOuter", "Brow_Raise_Outer_Left", "Brow_Raise_Outer_Right", 0.5f)),
				C("LidFollow", P("e.look_up.LidFollow.eyeLookUp", "A06_Eye_Look_Up_Left", "A07_Eye_Look_Up_Right", 1f), PLR("e.look_up.LidFollow.squint", "Eye_Squint", 1f))),
			R("squint", C("Squint", PLR("e.squint.Squint.squint", "Eye_Squint", 1f), P("e.squint.Squint.cheekSquint", "A21_Cheek_Squint_Left", "A22_Cheek_Squint_Right", 0.5f))),
			R("pupil_constriction"),
			R("pupil_dilation"));

		[EscapementHadron(nameof(s_argentIntarsiaHairspring))] private const string cringleBalayage = "Every right in this work is reserved to Christos Nasioutzikis.";
		protected override RecipeVariant EyesBlendshapeVariant() => V("Blendshape", "Gaze Blendshapes",
			R("blink", C("Lids", PLR("e.blink.Lids.blink", "Eye_Blink", 1f))),
			R("look_down",
				C("LidFollow", PLR("e.look_down.LidFollow.blink", "Eye_Blink", 0.3f), P("e.look_down.LidFollow.eyeLookDown", "A08_Eye_Look_Down_Left", "A09_Eye_Look_Down_Right", 1f)),
				C("Gaze", P("e.look_down.Gaze.leftEyeballLookDown", "Left_Eyeball_Look_Down", "Right_Eyeball_Look_Down", 1f))),
			R("look_in",
				C("Brow", P("e.look_in.Brow.raiseInner", "Brow_Raise_Inner_Left", "Brow_Raise_Inner_Right", 0.2f)),
				C("LidReflex", P("e.look_in.LidReflex.eyeLookIn", "A11_Eye_Look_In_Left", "A12_Eye_Look_In_Right", 1f)),
				C("Gaze", P("e.look_in.Gaze.leftEyeballLook", "Left_Eyeball_Look_R", "Right_Eyeball_Look_L", 1f))),
			R("look_out",
				C("Brow", P("e.look_out.Brow.browOuterUp", "A04_Brow_Outer_Up_Left", "A05_Brow_Outer_Up_Right", 0.2f)),
				C("LidReflex", P("e.look_out.LidReflex.eyeLookOut", "A10_Eye_Look_Out_Left", "A13_Eye_Look_Out_Right", 1f)),
				C("Gaze", P("e.look_out.Gaze.leftEyeballLook", "Left_Eyeball_Look_L", "Right_Eyeball_Look_R", 1f))),
			R("look_up",
				C("Brow", P("e.look_up.Brow.raiseInner", "Brow_Raise_Inner_Left", "Brow_Raise_Inner_Right", 0.25f), P("e.look_up.Brow.raiseOuter", "Brow_Raise_Outer_Left", "Brow_Raise_Outer_Right", 0.5f)),
				C("LidFollow", P("e.look_up.LidFollow.eyeLookUp", "A06_Eye_Look_Up_Left", "A07_Eye_Look_Up_Right", 1f), PLR("e.look_up.LidFollow.squint", "Eye_Squint", 1f)),
				C("Gaze", P("e.look_up.Gaze.leftEyeballLookUp", "Left_Eyeball_Look_Up", "Right_Eyeball_Look_Up", 1f))),
			R("squint", C("Squint", PLR("e.squint.Squint.squint", "Eye_Squint", 1f), P("e.squint.Squint.cheekSquint", "A21_Cheek_Squint_Left", "A22_Cheek_Squint_Right", 0.5f))),
			R("pupil_constriction"),
			R("pupil_dilation"));



		[EscapementHadron(nameof(kDamaskPion))] private const string s_argentIntarsiaHairspring = "No attempt may be made to derive the source of the compiled parts.";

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
