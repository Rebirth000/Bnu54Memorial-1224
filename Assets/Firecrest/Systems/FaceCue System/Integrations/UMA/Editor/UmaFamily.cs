// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Integrations.Uma;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{













	internal sealed class UmaFamily : IOneClickFamily, IOneClickPrerequisite
	{

		public string Group => "UMA";


		public string SubFamily => "UMA 3";


		public OneClickFamilyRecipe Recipe => _recipe;


		public FamilyFingerprint Fingerprint => _fingerprint;


		public BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;


		private static readonly LeafNormalization _normalization = new LeafNormalization();



		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", pattern = "^FaceCue UMA Face$", defaultOn = true, description = "The face the FaceCue UMA Bridge gives the character. It carries the face shapes, so the performance plays here." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Anything else the character comes with." },
		};




		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 20,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^LeftEyeGlobe$", weight = 2f, required = true },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^HeadAdjust$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^MandibleAdjust$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BoneRegex, pattern = "^LowerBackBelly$", weight = 1f },
			},
		};



		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^Head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^LeftEyeGlobe$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^RightEyeGlobe$" },
			},
			chain = new ChainCounts { neckCount = 1, chestCount = 2, waistCount = 1 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};

		private static readonly OneClickFamilyRecipe _recipe = BuildRecipe();



		private static OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "uma",
			displayName = "UMA",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeDirect(), VisemeComposed())
					.Prefer("Composed", "Direct").PreferIfCovered(),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudeSmlDirect(), AmplitudePseudoDirect(), AmplitudePseudoComposed())
					.Prefer("Pseudo-Composed", "Pseudo-Direct", "SML", "SML-Direct").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes,
						EyesBoneVariant().WithEyeSettings(new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone }))
					.Prefer("Bone"),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};



		private static RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("closed", C("lip", Vis("dir.closed.lip.pP", "PP", 1f))),
			R("f", C("jaw", Vis("dir.f.jaw.fF", "FF", 1f))),
			R("th", C("lip", Vis("dir.th.lip.tH", "TH", 0.8f))),
			R("t", C("lip", Vis("dir.t.lip.dD", "DD", 0.45f))),
			R("n", C("lip", Vis("dir.n.lip.nn", "nn", 0.2f))),
			R("s", C("lip", Vis("dir.s.lip.sS", "SS", 0.65f))),
			R("sh", C("lip", Vis("dir.sh.lip.cH", "CH", 1f))),
			R("r", C("lip", Vis("dir.r.lip.r", "RR", 0.7f))),
			R("aa", C("jaw", Vis("dir.aa.jaw.aa", "aa", 1f))),
			R("ee", C("jaw", Vis("dir.ee.jaw.i", "I", 0.65f))),
			R("eh", C("jaw", Vis("dir.eh.jaw.e", "E", 0.8f), Vis("dir.eh.jaw.aa", "aa", 0.2f))),
			R("oh", C("jaw", Vis("dir.oh.jaw.u", "U", 0.7f), Vis("dir.oh.jaw.o", "O", 0.7f))),
			R("oo", C("jaw", Vis("dir.oo.jaw.u", "U", 1f))),
			R("k", C("lip", Vis("dir.k.lip.kk", "kk", 0.65f))),
			R("standby", C("lip", Vis("dir.standby.lip.u", "U", 0.2f))),
			R("ah", C("jaw", Vis("dir.ah.jaw.aa", "aa", 0.6f))),
			R("extraOpenness", C("jaw", Vis("dir.extraOpenness.jaw.aa", "aa", 0.2f))),
			R("extraRounding", C("jaw", Vis("dir.extraRounding.jaw.u", "U", 0.2f))),
			R("neutral"));

		private static RecipeVariant VisemeComposed() => V("Composed", "Composed",
			R("closed", C("lip", P("cmp.closed.lip.leftLowerLipUp", "leftLowerLipUp", "rightLowerLipUp", 0.4f), P("cmp.closed.lip.leftUpperLipDown", "leftUpperLipDown", "rightUpperLipDown", 0.4f))),
			R("f",
				C("jaw", B("cmp.f.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", P("cmp.f.lip.leftLowerLipUp", "leftLowerLipUp", "rightLowerLipUp", 0.4f))),
			R("th",
				C("jaw", B("cmp.th.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", P("cmp.th.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.25f)),
				C("tongue", B("cmp.th.tongue.tongueOut", "tongueOut", 0.35f), B("cmp.th.tongue.tongueDown", "tongueDown", 0.25f))),
			R("t", C("lip", P("cmp.t.lip.leftUpperLipUp", "leftUpperLipUp", "rightUpperLipUp", 0.05f), P("cmp.t.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.2f))),
			R("n",
				C("jaw", B("cmp.n.jaw.noseSneer", "noseSneer", 0.2f)),
				C("lip", P("cmp.n.lip.leftUpperLipUp", "leftUpperLipUp", "rightUpperLipUp", 0.2f), P("cmp.n.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.05f))),
			R("s", C("jaw", B("cmp.s.jaw.jawOpen", "jawOpen", 0.1f))),
			R("sh", C("lip", P("cmp.sh.lip.leftUpperLipUp", "leftUpperLipUp", "rightUpperLipUp", 0.2f), P("cmp.sh.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.35f), B("cmp.sh.lip.mouthNarrow", "mouthNarrow", 0.6f))),
			R("r",
				C("jaw", B("cmp.r.jaw.jawOpen", "jawOpen", 0.15f)),
				C("lip", B("cmp.r.lip.mouthNarrow", "mouthNarrow", 0.8f), P("cmp.r.lip.leftUpperLipDown", "leftUpperLipDown", "rightUpperLipDown", 0.5f)),
				C("tongue", B("cmp.r.tongue.tongueOut", "tongueOut", 0.2f))),
			R("aa",
				C("jaw", B("cmp.aa.jaw.jawOpen", "jawOpen", 0.5f)),
				C("lip", B("cmp.aa.lip.mouthNarrow", "mouthNarrow", 0.4f))),
			R("ee",
				C("jaw", B("cmp.ee.jaw.jawOpen", "jawOpen", 0.15f)),
				C("lip", P("cmp.ee.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.2f))),
			R("eh",
				C("jaw", B("cmp.eh.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", P("cmp.eh.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.2f))),
			R("oh",
				C("jaw", B("cmp.oh.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", B("cmp.oh.lip.mouthNarrow", "mouthNarrow", 1f))),
			R("oo",
				C("jaw", B("cmp.oo.jaw.jawOpen", "jawOpen", 0.10000055f)),
				C("lip", B("cmp.oo.lip.mouthNarrow", "mouthNarrow", 1f), P("cmp.oo.lip.leftUpperLipDown", "leftUpperLipDown", "rightUpperLipDown", 0.5f))),
			R("k",
				C("jaw", B("cmp.k.jaw.jawOpen", "jawOpen", 0.15f)),
				C("lip", P("cmp.k.lip.leftUpperLipUp", "leftUpperLipUp", "rightUpperLipUp", 0.1f), P("cmp.k.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.05f)),
				C("tongue", B("cmp.k.tongue.tongueUp", "tongueUp", 0.5f))),
			R("standby", C("jaw", B("cmp.standby.jaw.jawOpen", "jawOpen", 0.05f))),
			R("ah",
				C("jaw", B("cmp.ah.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", B("cmp.ah.lip.mouthNarrow", "mouthNarrow", 0.4f))),
			R("extraOpenness", C("jaw", B("cmp.extraOpenness.jaw.jawOpen", "jawOpen", 0.15f))),
			R("extraRounding", C("lip", B("cmp.extraRounding.lip.mouthNarrow", "mouthNarrow", 0.4f), B("cmp.extraRounding.lip.leftUpperLipDown", "leftUpperLipDown", 0.7f))),
			R("neutral"));



		private static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML",
			label = "Composed",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", B("asml.small.narrow", "mouthNarrow", 0.35f))),
				Band("medium", 0.25f, 0.70f, C("jaw", B("asml.medium.jaw", "jawOpen", 0.35f), B("asml.medium.narrow", "mouthNarrow", 0.3f))),
				Band("large", 0.55f, 1f, C("jaw", B("asml.large.jaw", "jawOpen", 0.75f))),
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
			Viseme("aa", C("jaw", Vis("pvd.aa.jaw.aa", "aa", 1f))),
			Viseme("f", C("jaw", Vis("pvd.f.jaw.fF", "FF", 1f))),
			Viseme("th", C("lip", Vis("pvd.th.lip.tH", "TH", 0.8f))),
			Viseme("t", C("lip", Vis("pvd.t.lip.dD", "DD", 0.45f))),
			Viseme("oo", C("jaw", Vis("pvd.oo.jaw.u", "U", 1f))),
			Viseme("ee", C("jaw", Vis("pvd.ee.jaw.i", "I", 0.65f))),
			Viseme("oh", C("jaw", Vis("pvd.oh.jaw.u", "U", 0.7f), Vis("pvd.oh.jaw.o", "O", 0.7f))));


		private static RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Composed",
			Viseme("aa",
				C("jaw", B("pvc.aa.jaw.jawOpen", "jawOpen", 0.7f)),
				C("lip", B("pvc.aa.lip.mouthNarrow", "mouthNarrow", 0.15f))),
			Viseme("f",
				C("jaw", B("pvc.f.jaw.jawOpen", "jawOpen", 0.05f)),
				C("lip", P("pvc.f.lip.leftLowerLipUp", "leftLowerLipUp", "rightLowerLipUp", 0.4f))),
			Viseme("th",
				C("jaw", B("pvc.th.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", P("pvc.th.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.25f)),
				C("tongue", B("pvc.th.tongue.tongueOut", "tongueOut", 0.35f), B("pvc.th.tongue.tongueDown", "tongueDown", 0.25f))),
			Viseme("t", C("lip", P("pvc.t.lip.leftUpperLipUp", "leftUpperLipUp", "rightUpperLipUp", 0.05f), P("pvc.t.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.2f))),
			Viseme("oo",
				C("jaw", B("pvc.oo.jaw.jawOpen", "jawOpen", 0.2f)),
				C("lip", B("pvc.oo.lip.mouthNarrow", "mouthNarrow", 1f), P("pvc.oo.lip.leftUpperLipDown", "leftUpperLipDown", "rightUpperLipDown", 0.2f), P("pvc.oo.lip.leftLowerLipUp", "leftLowerLipUp", "rightLowerLipUp", 0.2f))),
			Viseme("ee",
				C("jaw", B("pvc.ee.jaw.jawOpen", "jawOpen", 0.1f)),
				C("lip", P("pvc.ee.lip.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.3f), P("pvc.ee.lip.leftUpperLipUp", "leftUpperLipUp", "rightUpperLipUp", 0.1f))),
			Viseme("oh",
				C("jaw", B("pvc.oh.jaw.jawOpen", "jawOpen", 0.4f)),
				C("lip", B("pvc.oh.lip.mouthNarrow", "mouthNarrow", 1f))));

		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", P("ex.soften.squint", "leftEyeClose", "rightEyeClose", 0.06f), P("ex.soften.cheek", "leftCheekSquint", "rightCheekSquint", 0.8f), P("ex.soften.smile", "leftMouthSmile", "rightMouthSmile", 0.8f), B("ex.soften.brow", "midBrowUp", 1f))),
			R("browsUp", C("face", P("ex.browsUp.outer", "leftBrowUp", "rightBrowUp", 1f), B("ex.browsUp.inner", "midBrowUp", 1f))),
			R("browUpSingle", C("face", B("ex.browUpSingle.outer", "rightBrowUp", 1f), B("ex.browUpSingle.squint", "leftEyeClose", 0.105f), B("ex.browUpSingle.face.midBrowUp", "midBrowUp", 0.25f))),
			R("browDown", C("face", P("ex.browDown.squint", "leftEyeClose", "rightEyeClose", 0.24f), B("ex.browDown.sqz", "browsIn", 1f), P("ex.browDown.face.leftBrowDown", "leftBrowDown", "rightBrowDown", 0.6f), B("ex.browDown.face.midBrowDown", "midBrowDown", 0.4f))),
			R("browFurrow", C("face", B("ex.browFurrow.inner", "midBrowUp", 1f), B("ex.browFurrow.sqz", "browsIn", 1f), P("ex.browFurrow.face.leftBrowUp", "leftBrowUp", "rightBrowUp", 1f))),
			R("worry", C("face", P("ex.worry.squint", "leftEyeClose", "rightEyeClose", 0.06f), B("ex.worry.inner", "midBrowUp", 1f), P("ex.worry.outer", "leftBrowUp", "rightBrowUp", 0.9f))),
			R("squint", C("face", P("ex.squint.eye", "leftEyeClose", "rightEyeClose", 0.54f), B("ex.squint.sqz", "browsIn", 0.5f), P("ex.squint.cheek", "leftCheekSquint", "rightCheekSquint", 0.6f))),
			R("eyeWide", C("face", P("ex.eyeWide.outer", "leftBrowUp", "rightBrowUp", 0.4f), B("ex.eyeWide.inner", "midBrowUp", 0.36f), P("ex.eyeWide.face.leftEyeOpen", "leftEyeOpen", "rightEyeOpen", 0.6f))),
			R("cheekSmile", C("face", P("ex.cheekSmile.smile", "leftMouthSmile", "rightMouthSmile", 1f), P("ex.cheekSmile.cheek", "leftCheekSquint", "rightCheekSquint", 0.3f), P("ex.cheekSmile.squint", "leftEyeClose", "rightEyeClose", 0.09f), B("ex.cheekSmile.brow", "midBrowUp", 0.6f), B("ex.cheekSmile.jaw", "jawOpen", 0.15f))),
			R("cheekPuff", C("face", P("ex.cheekPuff.face.leftCheekPuff", "leftCheekPuff", "rightCheekPuff", 0.5f))),
			R("nasalFlare", C("face", B("ex.nasalFlare.face.noseSneer", "noseSneer", 0.4f))),
			R("sneer", C("face", B("ex.sneer.scrunch", "noseSneer", 1f), B("ex.sneer.lip", "leftUpperLipUp", 1f), B("ex.sneer.face.leftLowerLipDown", "leftLowerLipDown", 0.6f))),
			R("frown", C("face", P("ex.frown.frown", "leftMouthFrown", "rightMouthFrown", 0.6f), B("ex.frown.brow", "midBrowUp", 0.4f), B("ex.frown.face.mouthNarrow", "mouthNarrow", 0.25f), P("ex.frown.face.leftCheekPuff", "leftCheekPuff", "rightCheekPuff", 0.2f))),
			R("smirk", C("face", B("ex.smirk.smile", "leftMouthSmile", 0.7f), B("ex.smirk.cheek", "leftCheekSquint", 0.2f), B("ex.smirk.brow", "rightBrowUp", 1f), B("ex.smirk.squint", "leftEyeClose", 0.06f))),
			R("lipPress", C("face", P("ex.lipPress.face.leftLowerLipUp", "leftLowerLipUp", "rightLowerLipUp", 0.6f), P("ex.lipPress.face.leftUpperLipDown", "leftUpperLipDown", "rightUpperLipDown", 0.4f))),
			R("lipRoll", C("face", P("ex.lipRoll.face.leftLowerLipUp", "leftLowerLipUp", "rightLowerLipUp", 0.5f), P("ex.lipRoll.face.leftUpperLipDown", "leftUpperLipDown", "rightUpperLipDown", 0.3f))),
			R("mouthShrug", C("face", B("ex.mouthShrug.bottom", "rightLowerLipUp", 0.361f), P("ex.mouthShrug.face.leftMouthFrown", "leftMouthFrown", "rightMouthFrown", 1f), B("ex.mouthShrug.face.rightMouthSmile", "rightMouthSmile", 0.6f), B("ex.mouthShrug.face.mouthNarrow", "mouthNarrow", 0.4f), B("ex.mouthShrug.face.mouth", "mouthRight", 0.25f), B("ex.mouthShrug.face.mouthUp", "mouthUp", 0.35f))),
			R("grimace", C("face", P("ex.grimace.squint", "leftEyeClose", "rightEyeClose", 0.045f), B("ex.grimace.wrinkle", "noseSneer", 0.45f), B("ex.grimace.face.mouthNarrow", "mouthNarrow", 0.2f), P("ex.grimace.face.leftUpperLipUp", "leftUpperLipUp", "rightUpperLipUp", 0.8f), P("ex.grimace.face.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.8f))),
			R("wince", C("face", P("ex.wince.squint", "leftEyeClose", "rightEyeClose", 0.618f), B("ex.wince.sqz", "browsIn", 0.5f), B("ex.wince.brow", "midBrowUp", 0.2f), B("ex.wince.wrinkle", "noseSneer", 1f), P("ex.wince.face.leftCheekSquint", "leftCheekSquint", "rightCheekSquint", 1f), B("ex.wince.face.rightUpperLipUp", "rightUpperLipUp", 1f), B("ex.wince.face.leftLowerLipDown", "leftLowerLipDown", 0.5f), B("ex.wince.face.rightLowerLipDown", "rightLowerLipDown", 1f))),
			R("browInnerUp", C("face", B("ex.browInnerUp.face.midBrowUp", "midBrowUp", 1f), P("ex.browInnerUp.face.leftBrowUp", "leftBrowUp", "rightBrowUp", 1f))),
			R("gasp", C("face", B("ex.gasp.face.jawOpen", "jawOpen", 0.4f), P("ex.gasp.face.leftLowerLipDown", "leftLowerLipDown", "rightLowerLipDown", 0.63f))),
			R("eyeSmile", C("face", P("ex.eyeSmile.face.leftEyeClose", "leftEyeClose", "rightEyeClose", 0.51f), P("ex.eyeSmile.face.leftCheekSquint", "leftCheekSquint", "rightCheekSquint", 1f))),
			R("jawSet", C("face", B("ex.jawSet.face.jawForward", "jawForward", 0.85f))),
			R("lipRaise", C("face", P("ex.lipRaise.face.leftUpperLipUp", "leftUpperLipUp", "rightUpperLipUp", 0.8f), B("ex.lipRaise.face.mouthNarrow", "mouthNarrow", 0.4f), P("ex.lipRaise.face.leftMouthSmile", "leftMouthSmile", "rightMouthSmile", 0.15f))),
			R("pout", C("face", B("ex.pout.face.mouthNarrow", "mouthNarrow", 1f))),
			R("eyeWideSingle", C("face", B("ex.eyeWideSingle.face.rightEyeOpen", "rightEyeOpen", 0.9f), B("ex.eyeWideSingle.face.rightBrowUp", "rightBrowUp", 0.4f))));

		private static RecipeVariant EyesBoneVariant() => V("Bone", "Eye Bones",
			R("blink", C("Lids", P("e.blink.Lids.leftEyeClose", "leftEyeClose", "rightEyeClose", 1f))),
			R("squint", C("Squint", P("e.squint.Squint.leftEyeClose", "leftEyeClose", "rightEyeClose", 0.42f), P("e.squint.Squint.leftCheekSquint", "leftCheekSquint", "rightCheekSquint", 0.7f), B("e.squint.Squint.browsIn", "browsIn", 1f))),
			R("look_down", C("LidFollow", P("e.look_down.LidFollow.leftCheekSquint", "leftCheekSquint", "rightCheekSquint", 1f), P("e.look_down.LidFollow.leftEyeClose", "leftEyeClose", "rightEyeClose", 0.3f))),
			R("look_out", C("Brow", P("e.look_out.Brow.leftBrowUp", "leftBrowUp", "rightBrowUp", 0.2f))),
			R("look_in", C("Brow", B("e.look_in.Brow.midBrowUp", "midBrowUp", 0.2f))),
			R("look_up",
				C("Brow", P("e.look_up.Brow.leftBrowUp", "leftBrowUp", "rightBrowUp", 0.5f)),
				C("LidFollow", P("e.look_up.LidFollow.leftEyeOpen", "leftEyeOpen", "rightEyeOpen", 0.4f))),
			R("pupil_constriction"),
			R("pupil_dilation"));

		private static RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", B("pros.raise.brow.midBrowUp", "midBrowUp", 0.5f), P("pros.raise.brow.leftBrowUp", "leftBrowUp", "rightBrowUp", 0.1f))),
			R("furrow", C("brow", B("pros.furrow.brow.browsIn", "browsIn", 0.7f))),
			R("dip", C("brow", B("pros.dip.brow.browsIn", "browsIn", 0.25f))));




		public string PrerequisiteName => "UMA Bridge";


		public string PrerequisiteTooltip =>
			"Gives this UMA character the face shapes FaceCue drives, and passes their values to UMA's expression " +
			"player. UMA characters always need it.";


		public OneClickPrerequisiteState Check(GameObject character, out string message)
		{
			message = null;
			if (character == null)
			{
				message = "No character is slotted.";
				return OneClickPrerequisiteState.Blocked;
			}
#if FACECUE_UMA


			if (EditorUtility.IsPersistent(character) ||
			    (character.scene.IsValid() && EditorSceneManager.IsPreviewScene(character.scene)
			     && PrefabStageUtility.GetPrefabStage(character) == null))
			{
				message = "Place this UMA character in a scene, or open its prefab in Prefab Mode, to set it up.";
				return OneClickPrerequisiteState.Blocked;
			}

			GameObject host = FaceCueUmaBridge.FindAvatarHost(character);
			if (host == null)
			{
				message = "No UMA avatar was found on this character, so the UMA Bridge has nothing to attach to.";
				return OneClickPrerequisiteState.Blocked;
			}

			FaceCueUmaBridge bridge = host.GetComponent<FaceCueUmaBridge>();
			if (bridge == null)
			{
				message = "UMA characters need the UMA Bridge, which gives them the face shapes FaceCue drives. Add it " +
				          "to see how this character can be set up.";
				return OneClickPrerequisiteState.Missing;
			}
			if (!bridge.enabled)
			{
				message = "The UMA Bridge on this character is switched off, so FaceCue can't drive this character's face. " +
				          "Turn it on to see how this character can be set up.";
				return OneClickPrerequisiteState.Blocked;
			}
			if (!bridge.HasFace)
			{
				message = "The UMA Bridge is on this character but found no UMA expression group to build a face from. " +
				          "Give the character's race an expression group, or set Expression Group Override on its Dynamic " +
				          "Expression Player.";
				return OneClickPrerequisiteState.Blocked;
			}
			return OneClickPrerequisiteState.Ready;
#else
			message = "The UMA 3 integration is off in this project, so the UMA Bridge can't build the character's face. " +
			          "Once UMA 3 is installed, refresh FaceCue's integrations, which recompiles the project, then slot the " +
			          "character again.";
			return OneClickPrerequisiteState.Blocked;
#endif
		}


		public string ActionLabel(GameObject character, OneClickPrerequisiteState state)
		{
			if (state == OneClickPrerequisiteState.Ready) return null;
#if FACECUE_UMA
			if (character == null) return null;
			if (state == OneClickPrerequisiteState.Missing) return "Add UMA Bridge";
			if (IsPersistentOrNonStagePreview(character)) return null;

			GameObject host = FaceCueUmaBridge.FindAvatarHost(character);
			if (host == null) return null;
			FaceCueUmaBridge bridge = host.GetComponent<FaceCueUmaBridge>();
			if (bridge == null) return null;
			if (!bridge.enabled) return "Enable UMA Bridge";
			if (!bridge.HasFace) return "Select UMA Bridge";
			return null;
#else
			return state == OneClickPrerequisiteState.Blocked ? "Refresh Integrations" : null;
#endif
		}


		public bool Act(GameObject character, OneClickPrerequisiteState state, bool recordUndo)
		{
			if (state == OneClickPrerequisiteState.Ready) return false;
#if FACECUE_UMA
			if (character == null || IsPersistentOrNonStagePreview(character)) return false;
			GameObject host = FaceCueUmaBridge.FindAvatarHost(character);
			if (host == null) return false;

			if (state == OneClickPrerequisiteState.Missing)
			{
				if (host.GetComponent<FaceCueUmaBridge>() != null) return false;

				if (recordUndo) Undo.AddComponent<FaceCueUmaBridge>(host);
				else host.AddComponent<FaceCueUmaBridge>();
				return true;
			}

			FaceCueUmaBridge bridge = host.GetComponent<FaceCueUmaBridge>();
			if (bridge == null) return false;
			if (!bridge.enabled)
			{
				if (recordUndo) Undo.RecordObject(bridge, "Enable UMA Bridge");
				bridge.enabled = true;
				EditorUtility.SetDirty(bridge);
				return true;
			}
			if (!bridge.HasFace)
			{
				Selection.activeObject = bridge;
				EditorGUIUtility.PingObject(bridge);
				return false;
			}
			return false;
#else
			FaceCueDefineProvider.Refresh();
			return true;
#endif
		}

#if FACECUE_UMA
		private static bool IsPersistentOrNonStagePreview(GameObject character)
		{
			return EditorUtility.IsPersistent(character) ||
			       (character.scene.IsValid() && EditorSceneManager.IsPreviewScene(character.scene)
			        && PrefabStageUtility.GetPrefabStage(character) == null);
		}
#endif


		public void AfterInstall(GameObject character)
		{
#if FACECUE_UMA
			GameObject host = FaceCueUmaBridge.FindAvatarHost(character);
			FaceCueUmaBridge bridge = host != null ? host.GetComponent<FaceCueUmaBridge>() : null;

			if (bridge != null) bridge.RegisterFace();
#endif
		}




		private static BindTemplate Vis(string id, string code, float weight) => B(id, "viseme_" + code, weight);

		private static BindTemplate B(string id, string core, float weight)
			=> new BindTemplate { id = id, core = core, weight = weight };


		private static BindTemplate P(string id, string left, string right, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = left, rightCore = right, weight = weight };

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
