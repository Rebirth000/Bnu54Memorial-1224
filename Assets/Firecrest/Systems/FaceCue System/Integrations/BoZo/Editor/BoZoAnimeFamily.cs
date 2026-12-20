// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{












	internal sealed class BoZoAnimeFamily : BoZoFamilyBase
	{

		public override string SubFamily => "Anime";


		public override FamilyFingerprint Fingerprint => _fingerprint;


		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = @"(^|\.)Expression_LipsA$", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = @"(^|\.)Expression_BigSmile$", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = @"(^|\.)Expression_KittyMouth$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^eyeRoot_l$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^headAnime$", weight = 1f },
			},
		};

		protected override OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "bozo.anime",
			displayName = "BoZo Anime",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeDirect()),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudePseudoDirect())
					.Prefer("Pseudo-Direct", "SML").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes, EyesDirect().WithEyeSettings(AnimeEyes())),
				Ch(OneClickChannel.Prosody, ProsodyDirect()),
			},
		};


		private static RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("closed"),
			R("f", C("lip", Ex("dir.f.lip.lipsI", "LipsI", 0.2f))),
			R("th",
				C("lip", Ex("dir.th.lip.lipsE", "LipsE", 1f)),
				C("tongue", Ex("dir.th.tongue.tongueExtend", "TongueExtend", 0.2f))),
			R("t", C("lip", Ex("dir.t.lip.lipsI", "LipsI", 0.15f), Ex("dir.t.lip.lipsE", "LipsE", 0.6f))),
			R("n", C("lip", Ex("dir.n.lip.lipsE", "LipsE", 0.5f))),
			R("s", C("lip", Ex("dir.s.lip.lipsE", "LipsE", 1f), B("dir.s.lip.shapeMouthWidth", "Shape_MouthWidth", 0.5f))),
			R("sh", C("lip", Pair("dir.sh.lip.pucker", "Mouth_Pucker", 0.5f), Ex("dir.sh.lip.lipsE", "LipsE", 1f), Ex("dir.sh.lip.lipsU", "LipsU", 0.11594204f))),
			R("r", C("lip", Ex("dir.r.lip.lipsU", "LipsU", 0.2f), Pair("dir.r.lip.pucker", "Mouth_Pucker", 1f), Ex("dir.r.lip.lipsE", "LipsE", 1f))),
			R("k", C("lip", Ex("dir.k.lip.lipsI", "LipsI", 0.3f), Ex("dir.k.lip.lipsE", "LipsE", 0.6f))),
			R("aa",
				C("jaw", Ex("dir.aa.jaw.jawOpen", "Jaw_Open", 0.5f)),
				C("lip", Ex("dir.aa.lip.lipsA", "LipsA", 1f))),
			R("ee", C("lip", Pair("dir.ee.lip.wide", "Mouth_Wide", 0.6f), Ex("dir.ee.lip.lipsI", "LipsI", 0.125f), Ex("dir.ee.lip.lipsE", "LipsE", 1f))),
			R("eh",
				C("jaw", Ex("dir.eh.jaw.jawOpen", "Jaw_Open", 0.25f)),
				C("lip", Ex("dir.eh.lip.lipsE", "LipsE", 1f), B("dir.eh.lip.shapeMouthWidth", "Shape_MouthWidth", 0.6f))),
			R("oh",
				C("jaw", Ex("dir.oh.jaw.jawOpen", "Jaw_Open", 0.2303034f)),
				C("lip", Ex("dir.oh.lip.lipsO", "LipsO", 1f), Pair("dir.oh.lip.pucker", "Mouth_Pucker", 0.35f))),
			R("oo", C("lip", Ex("dir.oo.lip.lipsU", "LipsU", 1f), Pair("dir.oo.lip.pucker", "Mouth_Pucker", 1f), Ex("dir.oo.lip.lipsO", "LipsO", 0.6f))),
			R("standby", C("jaw", Ex("dir.standby.jaw.lipsA", "LipsA", 0.05f))),
			R("ah",
				C("jaw", Ex("dir.ah.jaw.jawOpen", "Jaw_Open", 0.3f)),
				C("lip", Ex("dir.ah.lip.lipsA", "LipsA", 0.6f))),
			R("extraOpenness", C("jaw", Ex("dir.extraOpenness.jaw.jawOpen", "Jaw_Open", 0.05f))),
			R("extraRounding", C("lip", Pair("dir.extraRounding.lip.pucker", "Mouth_Pucker", 1f))),
			R("neutral"));


		private static RecipeVariant AmplitudePseudoDirect() => VPseudo("Pseudo-Direct", "Direct",
			Viseme("oo", C("lip", Ex("pvd.oo.lip.lipsU", "LipsU", 1f), Pair("pvd.oo.lip.pucker", "Mouth_Pucker", 0.4f))),
			Viseme("f", C("jaw", Ex("pvd.f.jaw.lipsI", "LipsI", 0.3f))),
			Viseme("t", C("jaw", Ex("pvd.t.jaw.lipsI", "LipsI", 0.5f))),
			Viseme("th", C("jaw", Ex("pvd.th.jaw.lipsE", "LipsE", 0.4f), Ex("pvd.th.jaw.tongueExtend", "TongueExtend", 0.3f))),
			Viseme("oh", C("jaw", Ex("pvd.oh.jaw.lipsO", "LipsO", 0.9f))),
			Viseme("ee", C("jaw", Ex("pvd.ee.jaw.lipsI", "LipsI", 0.8f))),
			Viseme("aa", C("jaw", Ex("pvd.aa.jaw.lipsA", "LipsA", 1f), Ex("pvd.aa.jaw.jawOpen", "Jaw_Open", 0.5f))));


		private static EyeSettings AnimeEyes() => EyesWithinLimits(20f, 20f, 18f, saccadeTrim: 0.8f);


		private static RecipeVariant EyesDirect() => V("Direct", "Direct",
			R("blink", C("Lids", Pair("e.blink.Lids.eyesUpperClosed", "Eyes_UpperClosed", 1f))),
			R("squint", C("Squint", Pair("e.squint.Squint.eyesLowerClosed", "Eyes_LowerClosed", 1f), Pair("e.squint.Squint.eyesLowerClosedUp", "Eyes_LowerClosedUp", 0.15019763f))),
			R("look_up",
				C("Brow", Pair("e.look_up.Brow.browsRaised", "Brows_Raised", 0.2f)),
				C("LidFollow", Pair("e.look_up.LidFollow.eyesUpperOpen", "Eyes_UpperOpen", 1f), Pair("e.look_up.LidFollow.eyesLowerClosed", "Eyes_LowerClosed", 1f))),
			R("look_down", C("LidFollow", Pair("e.look_down.LidFollow.eyesLowerOpen", "Eyes_LowerOpen", 1f))),
			R("look_in"),
			R("look_out"),
			R("pupil_constriction"),
			R("pupil_dilation"));


		private static RecipeVariant ProsodyDirect() => V("Direct", "Direct",
			R("raise", C("brow", Pair("pros.raise.brow.browsRaised", "Brows_Raised", 0.6f))),
			R("dip", C("brow", Pair("pros.dip.brow.browsSad", "Brows_Sad", 0.6f))),
			R("furrow", C("brow", Pair("pros.furrow.brow.browsAngry", "Brows_Angry", 0.8f))));



		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", Pair("ex.soften.mouthHappy", "Mouth_Happy", 0.4f))),
			R("browsUp", C("face", Pair("ex.browsUp.browsRaised", "Brows_Raised", 1f))),
			R("browUpSingle", C("face", Ex("ex.browUpSingle.browsRaisedL", "Brows_Raised_L", 0.8f))),
			R("browDown", C("face", Pair("ex.browDown.browsLowered", "Brows_Lowered", 1f))),
			R("browFurrow", C("face", Pair("ex.browFurrow.browsAngry", "Brows_Angry", 1f))),
			R("worry", C("face", Pair("ex.worry.browsSad", "Brows_Sad", 1f))),
			R("squint", C("face", Pair("ex.squint.eyesLowerClosed", "Eyes_LowerClosed", 0.5f))),
			R("eyeWide", C("face", Pair("ex.eyeWide.eyesUpperOpen", "Eyes_UpperOpen", 1f), Pair("ex.eyeWide.eyesLowerOpen", "Eyes_LowerOpen", 0.3f))),
			R("cheekSmile", C("face", Ex("ex.cheekSmile.bigSmile", "BigSmile", 0.6f))),
			R("cheekPuff"),
			R("nasalFlare"),
			R("sneer", C("face", Pair("ex.sneer.mouthGrimace", "Mouth_Grimace", 0.4f))),
			R("frown", C("face", Pair("ex.frown.mouthSad", "Mouth_Sad", 1f))),
			R("smirk", C("face", Ex("ex.smirk.mouthHappyL", "Mouth_Happy_L", 0.8f))),
			R("lipPress"),
			R("lipRoll"),
			R("mouthShrug", C("face", Pair("ex.mouthShrug.mouthSad", "Mouth_Sad", 0.4f))),
			R("grimace", C("face", Pair("ex.grimace.mouthGrimace", "Mouth_Grimace", 1f))),
			R("wince", C("face", Pair("ex.wince.eyesLowerClosed", "Eyes_LowerClosed", 0.6f), Pair("ex.wince.mouthGrimace", "Mouth_Grimace", 0.5f))),
			R("browInnerUp", C("face", Pair("ex.browInnerUp.browsSad", "Brows_Sad", 0.8f))),
			R("eyeSmile", C("face", Pair("ex.eyeSmile.eyesLowerClosed", "Eyes_LowerClosed", 0.8f))),
			R("lipRaise", C("face", Pair("ex.lipRaise.mouthGrimace", "Mouth_Grimace", 0.3f))),
			R("jawSet"),
			R("gasp", C("face", Ex("ex.gasp.surprisedMouth", "SurpriesedMouth", 1f))),
			R("pout", C("face", Pair("ex.pout.mouthPucker", "Mouth_Pucker", 0.8f))),
			R("eyeWideSingle", C("face", Ex("ex.eyeWideSingle.eyesUpperOpenL", "Eyes_UpperOpen_L", 1f))));
	}
}
