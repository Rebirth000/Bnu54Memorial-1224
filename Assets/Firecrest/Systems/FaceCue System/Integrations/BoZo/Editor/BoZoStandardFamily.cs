// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{











	internal sealed class BoZoStandardFamily : BoZoFamilyBase
	{

		public override string SubFamily => "Standard";


		public override FamilyFingerprint Fingerprint => _fingerprint;


		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = @"(^|\.)Expression_LipsA$", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = @"(^|\.)Expression_Mouth_Press_L$", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = @"(^|\.)Expression_Mouth_TongueUp$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^eyeRoot_l$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^headStylized$", weight = 1f },
			},
		};

		protected override OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "bozo.standard",
			displayName = "BoZo Standard",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeDirect()),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudePseudoDirect())
					.Prefer("Pseudo-Direct", "SML").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes, EyesDirect().WithEyeSettings(StandardEyes())),
				Ch(OneClickChannel.Prosody, ProsodyDirect()),
			},
		};


		private static EyeSettings StandardEyes() => EyesWithinLimits(30f, 25f, 18f);


		private static RecipeVariant EyesDirect() => V("Direct", "Direct",
			R("blink", C("Lids", Pair("e.blink.Lids.eyesUpperClosed", "Eyes_UpperClosed", 1f))),
			R("squint", C("Squint", Pair("e.squint.Squint.eyesLowerClosed", "Eyes_LowerClosed", 0.3f), Pair("e.squint.Squint.eyesUpperClosed", "Eyes_UpperClosed", 0.2f))),
			R("look_up",
				C("Brow", Pair("e.look_up.Brow.browsRaised", "Brows_Raised", 0.2f)),
				C("LidFollow", Pair("e.look_up.LidFollow.eyesUpperOpen", "Eyes_UpperOpen", 0.7f), Pair("e.look_up.LidFollow.eyesLowerClosed", "Eyes_LowerClosed", 0.2f))),
			R("look_down", C("LidFollow", Pair("e.look_down.LidFollow.eyesUpperClosed", "Eyes_UpperClosed", 0.3f), Pair("e.look_down.LidFollow.eyesLowerOpen", "Eyes_LowerOpen", 1f))),
			R("look_in", C("LidReflex", Pair("e.look_in.LidReflex.eyesUpperOpen", "Eyes_UpperOpen", 0.4f))),
			R("look_out"),
			R("pupil_constriction"),
			R("pupil_dilation"));


		private static RecipeVariant ProsodyDirect() => V("Direct", "Direct",
			R("raise", C("brow", Pair("pros.raise.brow.browsRaised", "Brows_Raised", 0.6f))),
			R("dip", C("brow", Pair("pros.dip.brow.browsSad", "Brows_Sad", 0.6f))),
			R("furrow", C("brow", Pair("pros.furrow.brow.angry", "Brow_Angry", 0.8f))));


		private static RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("closed", C("lip", Pair("dir.closed.lip.press", "Mouth_Press", 0.5f))),
			R("f", C("lip", Pair("dir.f.lip.press", "Mouth_Press", 0.6f), Ex("dir.f.lip.lipsI", "LipsI", 0.4f))),
			R("th",
				C("jaw", Ex("dir.th.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", Ex("dir.th.lip.lipsE", "LipsE", 1f)),
				C("tongue", Ex("dir.th.tongue.tongueExtend", "TongueExtend", 0.3f), Ex("dir.th.tongue.tongueUp", "Mouth_TongueUp", 0.25f))),
			R("t",
				C("lip", Ex("dir.t.lip.lipsI", "LipsI", 0.5f)),
				C("tongue", Ex("dir.t.tongue.tongueUp", "Mouth_TongueUp", 0.5f))),
			R("n",
				C("lip", Ex("dir.n.lip.lipsI", "LipsI", 0.25f)),
				C("tongue", Ex("dir.n.tongue.tongueUp", "Mouth_TongueUp", 0.62727326f))),
			R("s", C("lip", Ex("dir.s.lip.lipsI", "LipsI", 0.3f))),
			R("sh", C("lip", Ex("dir.sh.lip.lipsU", "LipsU", 0.6f), Ex("dir.sh.lip.lipsO", "LipsO", 0.6f))),
			R("r",
				C("jaw", Ex("dir.r.jaw.jawOpen", "Jaw_Open", 0.050065897f)),
				C("lip", Ex("dir.r.lip.lipsU", "LipsU", 0.2f), Pair("dir.r.lip.pucker", "Mouth_Pucker", 1f), Ex("dir.r.lip.lipsE", "LipsE", 0.5f))),
			R("k",
				C("jaw", Ex("dir.k.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", Ex("dir.k.lip.lipsE", "LipsE", 0.3f))),
			R("aa",
				C("jaw", Ex("dir.aa.jaw.jawOpen", "Jaw_Open", 0.4f)),
				C("lip", Ex("dir.aa.lip.lipsA", "LipsA", 0.7f))),
			R("ee", C("lip", Pair("dir.ee.lip.wide", "Mouth_Wide", 0.3f), Ex("dir.ee.lip.lipsI", "LipsI", 0.125f), Ex("dir.ee.lip.lipsE", "LipsE", 1f))),
			R("eh",
				C("jaw", Ex("dir.eh.jaw.jawOpen", "Jaw_Open", 0.25f)),
				C("lip", Ex("dir.eh.lip.lipsE", "LipsE", 1f), B("dir.eh.lip.shapeMouthWide", "Shape_MouthWide", 1f))),
			R("oh",
				C("jaw", Ex("dir.oh.jaw.jawOpen", "Jaw_Open", 0.25f)),
				C("lip", Pair("dir.oh.lip.oh", "Mouth_Oh", 0.35f), Ex("dir.oh.lip.lipsO", "LipsO", 1f))),
			R("oo",
				C("jaw", Ex("dir.oo.jaw.jawOpen", "Jaw_Open", 0.15f)),
				C("lip", Ex("dir.oo.lip.lipsU", "LipsU", 0.6f), Pair("dir.oo.lip.pucker", "Mouth_Pucker", 1f))),
			R("standby", C("jaw", Ex("dir.standby.jaw.lipsA", "LipsA", 0.05f))),
			R("ah",
				C("jaw", Ex("dir.ah.jaw.jawOpen", "Jaw_Open", 0.3f)),
				C("lip", Ex("dir.ah.lip.lipsA", "LipsA", 0.7f))),
			R("extraOpenness", C("jaw", Ex("dir.extraOpenness.jaw.jawOpen", "Jaw_Open", 0.1f))),
			R("extraRounding", C("lip", Pair("dir.extraRounding.lip.pucker", "Mouth_Pucker", 0.7f))),
			R("neutral"));


		private static RecipeVariant AmplitudePseudoDirect() => VPseudo("Pseudo-Direct", "Direct",
			Viseme("oo", C("lip", Ex("pvd.oo.lip.lipsU", "LipsU", 1f), Pair("pvd.oo.lip.pucker", "Mouth_Pucker", 0.4f))),
			Viseme("f", C("lip", Pair("pvd.f.lip.press", "Mouth_Press", 0.4f), Ex("pvd.f.lip.lipsI", "LipsI", 0.3f))),
			Viseme("t", C("jaw", Ex("pvd.t.jaw.lipsI", "LipsI", 0.4f), Ex("pvd.t.jaw.tongueUp", "Mouth_TongueUp", 0.5f))),
			Viseme("th", C("jaw", Ex("pvd.th.jaw.lipsE", "LipsE", 0.4f), Ex("pvd.th.jaw.tongueExtend", "TongueExtend", 0.3f))),
			Viseme("oh", C("jaw", Ex("pvd.oh.jaw.lipsO", "LipsO", 0.9f))),
			Viseme("ee", C("jaw", Ex("pvd.ee.jaw.lipsI", "LipsI", 0.8f))),
			Viseme("aa", C("jaw", Ex("pvd.aa.jaw.lipsA", "LipsA", 1f), Ex("pvd.aa.jaw.jawOpen", "Jaw_Open", 0.5f))));



		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", Pair("ex.soften.mouthHappy", "Mouth_Happy", 0.4f))),
			R("browsUp", C("face", Pair("ex.browsUp.browsRaised", "Brows_Raised", 1f))),
			R("browUpSingle", C("face", Ex("ex.browUpSingle.browsRaisedL", "Brows_Raised_L", 0.8f))),
			R("browDown", C("face", Pair("ex.browDown.browsLowered", "Brows_Lowered", 1f))),
			R("browFurrow", C("face", Pair("ex.browFurrow.browAngry", "Brow_Angry", 1f))),
			R("worry", C("face", Pair("ex.worry.browsSad", "Brows_Sad", 1f))),
			R("squint", C("face", Pair("ex.squint.eyesLowerClosed", "Eyes_LowerClosed", 0.5f))),
			R("eyeWide", C("face", Pair("ex.eyeWide.eyesUpperOpen", "Eyes_UpperOpen", 1f), Pair("ex.eyeWide.eyesLowerOpen", "Eyes_LowerOpen", 0.3f))),
			R("cheekSmile", C("face", Pair("ex.cheekSmile.mouthHappy", "Mouth_Happy", 1f))),
			R("cheekPuff"),
			R("nasalFlare"),
			R("sneer", C("face", Pair("ex.sneer.mouthGrimace", "Mouth_Grimace", 0.4f))),
			R("frown", C("face", Pair("ex.frown.mouthSad", "Mouth_Sad", 1f))),
			R("smirk", C("face", Ex("ex.smirk.mouthHappyL", "Mouth_Happy_L", 0.8f))),
			R("lipPress", C("face", Pair("ex.lipPress.mouthPress", "Mouth_Press", 1f))),
			R("lipRoll", C("face", Pair("ex.lipRoll.mouthPress", "Mouth_Press", 0.6f))),
			R("mouthShrug", C("face", Pair("ex.mouthShrug.mouthSad", "Mouth_Sad", 0.4f), Pair("ex.mouthShrug.mouthPress", "Mouth_Press", 0.3f))),
			R("grimace", C("face", Pair("ex.grimace.mouthGrimace", "Mouth_Grimace", 1f))),
			R("wince", C("face", Pair("ex.wince.eyesLowerClosed", "Eyes_LowerClosed", 0.6f), Pair("ex.wince.mouthGrimace", "Mouth_Grimace", 0.5f))),
			R("browInnerUp", C("face", Pair("ex.browInnerUp.browsSad", "Brows_Sad", 0.8f))),
			R("eyeSmile", C("face", Pair("ex.eyeSmile.eyesLowerClosed", "Eyes_LowerClosed", 0.8f))),
			R("lipRaise", C("face", Pair("ex.lipRaise.mouthGrimace", "Mouth_Grimace", 0.3f))),
			R("jawSet"),
			R("gasp", C("face", Ex("ex.gasp.jawOpen", "Jaw_Open", 0.5f), Pair("ex.gasp.mouthOh", "Mouth_Oh", 0.5f))),
			R("pout", C("face", Pair("ex.pout.mouthPucker", "Mouth_Pucker", 0.8f))),
			R("eyeWideSingle", C("face", Ex("ex.eyeWideSingle.eyesUpperOpenL", "Eyes_UpperOpen_L", 1f))));
	}
}
