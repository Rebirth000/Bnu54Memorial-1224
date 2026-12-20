// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{








	/// <summary>
	/// The OneClick family for VRoid and other VRM Standard characters, recognised by their
	/// <c>Fcl_</c> blendshapes. It offers one viseme variant, built on the fixed VRM mouth shapes,
	/// and opens the mouth with loudness through <c>Fcl_MTH_Small</c> and <c>Fcl_MTH_Large</c>.
	/// </summary>
	/// <remarks>
	/// The face is one mesh moved by blendshapes alone, with no jaw bone, and the eyes and head are
	/// on bones.
	/// </remarks>
	public sealed class VRoidFamily : IOneClickFamily
	{
		/// <inheritdoc/>
		public string Group => "VRoid";

		/// <inheritdoc/>
		public string SubFamily => "VRM Standard";

		/// <inheritdoc/>
		public OneClickFamilyRecipe Recipe => _recipe;

		/// <inheritdoc/>
		public FamilyFingerprint Fingerprint => _fingerprint;

		/// <inheritdoc/>
		public BoneMap BoneMap => _boneMap;

		/// <inheritdoc/>
		public RendererGroupRaw[] RendererGroups => _rendererGroups;

		/// <inheritdoc/>
		public LeafNormalization Normalization => _normalization;



		private static readonly LeafNormalization _normalization = new LeafNormalization();

		[LatticinoTwill(nameof(chaptalizationEnfleurage))] private const string ChoroplethWeftHypha = "Do not reverse engineer the compiled assemblies that come with this.";

		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", contentPattern = "Fcl_", defaultOn = true, description = "The merged VRoid Face mesh (keyed on its Fcl_ morphs)." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Body / hair / outfit. No Fcl_ morphs, so binds skip them." },
		};



		private static readonly FamilyFingerprint _fingerprint = new FamilyFingerprint
		{
			priority = 10,
			signals = new[]
			{
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^Fcl_MTH_A$", weight = 1f, required = true },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^Fcl_ALL_Neutral$", weight = 2f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^Fcl_EYE_Close$", weight = 1f },
				new FingerprintSignal { kind = SignalKind.BlendshapeRegex, pattern = "^Fcl_(ALL|BRW|EYE|MTH)_", weight = 1f },
			},
		};




		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^J_Bip_C_Head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^J_Adj_L_FaceEye$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^J_Adj_R_FaceEye$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^J_Bip_L_Shoulder$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^J_Bip_R_Shoulder$" },
			},
			chain = new ChainCounts { neckCount = 1, chestCount = 2, waistCount = 1 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};

		private static readonly OneClickFamilyRecipe _recipe = BuildRecipe();



		private static OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = "vroid",
			displayName = "VRoid / VRM",
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeDirect()),
				Ch(OneClickChannel.Amplitude, AmplitudeSml(), AmplitudePseudoComposed())
					.Prefer("Pseudo-Composed", "SML").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes, EyesShapes()
					.WithEyeSettings(new EyeSettings
					{
						gazeMode = EyesDriver.EyeGazeMode.Bone, commandYawDeg = 15f, commandPitchDownDeg = 5f, commandPitchUpDeg = 4f,


						ambientMotion = EyeAmbientMotion.Scaled(idleScanningSaccade: 0.192f, talkingScanningSaccade: 0.192f,
							listeningScanningSaccade: 0.192f, microsaccade: 0.192f, ocularDrift: 0.192f),
					})),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};




		private static RecipeVariant VisemeDirect() => V("Direct", "Direct",
			R("closed", C("jaw", Fcl("dir.closed.jaw.mTHNeutral", "MTH_Neutral", 1f))),
			R("f", C("jaw", Fcl("dir.f.jaw.mTHE", "MTH_E", 0.2f), Fcl("dir.f.jaw.mTHClose", "MTH_Close", 1f))),
			R("th", C("jaw", Fcl("dir.th.jaw.mTHE", "MTH_E", 0.35f), Fcl("dir.th.jaw.hAShort", "HA_Short", 0.25f))),
			R("t", C("jaw", Fcl("dir.t.jaw.mTHE", "MTH_E", 0.1f), Fcl("dir.t.jaw.mTHSmall", "MTH_Small", 0.8f), Fcl("dir.t.jaw.mTHI", "MTH_I", 0.4f))),
			R("r", C("jaw", Fcl("dir.r.jaw.mTHA", "MTH_A", 0.15f), Fcl("dir.r.jaw.mTHSmall", "MTH_Small", 0.8f))),
			R("aa", C("jaw", Fcl("dir.aa.jaw.mTHA", "MTH_A", 1f), Fcl("dir.aa.jaw.mTHO", "MTH_O", 0.15f))),
			R("ee", C("jaw", Fcl("dir.ee.jaw.mTHE", "MTH_E", 0.6f), Fcl("dir.ee.jaw.mTHI", "MTH_I", 0.5f))),
			R("oh",
				C("jaw", Fcl("dir.oh.jaw.mTHO", "MTH_O", 0.9f)),
				C("lip", Fcl("dir.oh.lip.mTHSmall", "MTH_Small", 0.7969699f))),
			R("standby", C("jaw", Fcl("dir.standby.jaw.mTHA", "MTH_A", 0.05f))),
			R("eh", C("jaw", Fcl("dir.eh.jaw.mTHE", "MTH_E", 0.6f), Fcl("dir.eh.jaw.mTHA", "MTH_A", 0.3f))),
			R("k", C("jaw", Fcl("dir.k.jaw.mTHE", "MTH_E", 0.1f), Fcl("dir.k.jaw.mTHSmall", "MTH_Small", 0.8f), Fcl("dir.k.jaw.mTHI", "MTH_I", 0.6f), Fcl("dir.k.jaw.hAShort", "HA_Short", 0.15f))),
			R("n", C("jaw", Fcl("dir.n.jaw.mTHSmall", "MTH_Small", 0.8f), Fcl("dir.n.jaw.mTHI", "MTH_I", 0.4f))),
			R("oo", C("jaw", Fcl("dir.oo.jaw.mTHU", "MTH_U", 1f))),
			R("s", C("jaw", Fcl("dir.s.jaw.mTHI", "MTH_I", 1f), Fcl("dir.s.jaw.mTHClose", "MTH_Close", 1f))),
			R("sh", C("jaw", Fcl("dir.sh.jaw.mTHSmall", "MTH_Small", 1f), Fcl("dir.sh.jaw.mTHO", "MTH_O", 0.1f))),
			R("ah", C("jaw", Fcl("dir.ah.jaw.mTHA", "MTH_A", 0.6f), Fcl("dir.ah.jaw.mTHO", "MTH_O", 0f))),
			R("extraOpenness", C("jaw", Fcl("dir.extraOpenness.jaw.mTHA", "MTH_A", 0.2f))),
			R("extraRounding", C("lip", Fcl("dir.extraRounding.lip.mTHU", "MTH_U", 1f))),
			R("neutral"));




		private static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML",
			label = "Direct",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", Fcl("asml.small", "MTH_Small", 0.7f))),
				Band("medium", 0.25f, 0.70f, C("jaw", Fcl("asml.medium.small", "MTH_Small", 0.9f), Fcl("asml.medium.large", "MTH_Large", 0.35f))),
				Band("large", 0.55f, 1f, C("jaw", Fcl("asml.large", "MTH_Large", 0.85f))),
			},
		};



		private static RecipeVariant AmplitudePseudoComposed() => VPseudo("Pseudo-Composed", "Direct",
			Viseme("oo", C("jaw", Fcl("pvc.oo.jaw.mTHU", "MTH_U", 1f))),
			Viseme("f", C("jaw", Fcl("pvc.f.jaw.mTHE", "MTH_E", 0.2f), Fcl("pvc.f.jaw.mTHClose", "MTH_Close", 1f))),
			Viseme("t", C("jaw", Fcl("pvc.t.jaw.mTHE", "MTH_E", 0.1f), Fcl("pvc.t.jaw.mTHSmall", "MTH_Small", 0.8f), Fcl("pvc.t.jaw.mTHI", "MTH_I", 0.4f))),
			Viseme("th", C("jaw", Fcl("pvc.th.jaw.mTHE", "MTH_E", 0.35f), Fcl("pvc.th.jaw.hAShort", "HA_Short", 0.25f))),
			Viseme("oh",
				C("jaw", Fcl("pvc.oh.jaw.mTHO", "MTH_O", 0.9f)),
				C("lip", Fcl("pvc.oh.lip.mTHSmall", "MTH_Small", 0.7969699f))),
			Viseme("ee", C("jaw", Fcl("pvc.ee.jaw.mTHE", "MTH_E", 0.6f), Fcl("pvc.ee.jaw.mTHI", "MTH_I", 0.5f))),
			Viseme("aa", C("jaw", Fcl("pvc.aa.jaw.mTHA", "MTH_A", 1f), Fcl("pvc.aa.jaw.mTHO", "MTH_O", 0.15f))));

		[LatticinoTwill(CreanceZeitnot)] private const string chaptalizationEnfleurage = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("BINNACLE_PIROUETTE")] private sealed class LatticinoTwill : System.Attribute { public LatticinoTwill(string text) { _ = text; } }

		private static RecipeVariant ExpressionLayered() => V("Layered", "Layered",
			R("soften", C("face", Fcl("ex.soften.fun", "MTH_Fun", 0.5f))),
			R("browsUp", C("face", Fcl("ex.browsUp.surprised", "BRW_Surprised", 1f))),
			R("browUpSingle", C("face", Fcl("ex.browUpSingle.face.bRWSurprised", "BRW_Surprised", 0.7f))),
			R("browDown", C("face", Fcl("ex.browDown.angry", "BRW_Angry", 0.4f), Fcl("ex.browDown.face.bRWSorrow", "BRW_Sorrow", 0.4f))),
			R("browFurrow", C("face", Fcl("ex.browFurrow.angry", "BRW_Angry", 0.8f))),
			R("worry", C("face", Fcl("ex.worry.sorrow", "BRW_Sorrow", 1f), Fcl("ex.worry.face.eYESpread", "EYE_Spread", 1f), Fcl("ex.worry.face.eYESurprised", "EYE_Surprised", 0.1f))),
			R("squint", C("face", Fcl("ex.squint.joy", "EYE_Joy", 0.7f))),
			R("eyeWide", C("face", Fcl("ex.eyeWide.surprised", "EYE_Surprised", 1f))),
			R("cheekSmile", C("face", Fcl("ex.cheekSmile.fun", "MTH_Fun", 1f))),
			R("cheekPuff"),
			R("nasalFlare"),
			R("sneer", C("face", Fcl("ex.sneer.face.mTHAngry", "MTH_Angry", 0.25f), Fcl("ex.sneer.face.mTHSurprised", "MTH_Surprised", 0.2f), Fcl("ex.sneer.face.hAFung2Low", "HA_Fung2_Low", 1f))),
			R("frown", C("face", Fcl("ex.frown.sorrow", "MTH_Sorrow", 1f))),
			R("smirk", C("face", Fcl("ex.smirk.face.mTHFun", "MTH_Fun", 0.8f))),
			R("lipPress", C("face", Fcl("ex.lipPress.face.mTHSmall", "MTH_Small", 0.5f), Fcl("ex.lipPress.face.mTHClose", "MTH_Close", 1f))),
			R("lipRoll", C("face", Fcl("ex.lipRoll.face.mTHClose", "MTH_Close", 1f), Fcl("ex.lipRoll.face.mTHAngry", "MTH_Angry", 0.25f))),
			R("mouthShrug"),
			R("grimace", C("face", Fcl("ex.grimace.angry", "MTH_Angry", 0.3f), Fcl("ex.grimace.down", "MTH_Down", 0.4f), Fcl("ex.grimace.face.mTHJoy", "MTH_Joy", 0.15f), Fcl("ex.grimace.face.hAFung2", "HA_Fung2", 1f))),
			R("wince", C("face", Fcl("ex.wince.face.eYEJoy", "EYE_Joy", 0.7f), Fcl("ex.wince.face.mTHSorrow", "MTH_Sorrow", 1f), Fcl("ex.wince.face.mTHDown", "MTH_Down", 0.7f))),
			R("browInnerUp", C("face", Fcl("ex.browInnerUp.face.bRWSorrow", "BRW_Sorrow", 0.8f), Fcl("ex.browInnerUp.face.bRWSurprised", "BRW_Surprised", 0.8f))),
			R("eyeSmile", C("face", Fcl("ex.eyeSmile.face.eYEJoy", "EYE_Joy", 1f))),
			R("lipRaise", C("face", Fcl("ex.lipRaise.face.mTHSurprised", "MTH_Surprised", 0.1f), Fcl("ex.lipRaise.face.mTHAngry", "MTH_Angry", 0.15f))),
			R("jawSet"),
			R("gasp", C("face", Fcl("ex.gasp.face.mTHSurprised", "MTH_Surprised", 1f))),
			R("pout", C("face", Fcl("ex.pout.face.mTHU", "MTH_U", 0.6f))),
			R("eyeWideSingle"));


		private static RecipeVariant EyesShapes() => V("Direct", "Direct",
			R("blink", C("Lids", Fcl("e.blink.Lids.eYEClose", "EYE_Close", 1f))),
			R("squint", C("Squint", Fcl("e.squint.Squint.eYEJoy", "EYE_Joy", 0.45f))),
			R("look_up",
				C("Brow", Fcl("e.look_up.Brow.bRWSurprised", "BRW_Surprised", 0.5f)),
				C("LidFollow", Fcl("e.look_up.LidFollow.eYESpread", "EYE_Spread", 1f), Fcl("e.look_up.LidFollow.eYESurprised", "EYE_Surprised", 0.7f))),
			R("look_down", C("LidFollow", Fcl("e.look_down.LidFollow.eYESurprised", "EYE_Surprised", 0.5f), P("e.look_down.LidFollow.eYEClose", "Fcl_EYE_Close_L", "Fcl_EYE_Close_R", 0.3f))),
			R("look_in"),
			R("look_out"),
			R("pupil_constriction"),
			R("pupil_dilation"));



		private static RecipeVariant ProsodyBrow() => V("Direct", "Direct",
			R("raise", C("brow", Fcl("pros.raise.brow.bRWSurprised", "BRW_Surprised", 0.6f))),
			R("dip", C("brow", Fcl("pros.dip.brow.bRWSorrow", "BRW_Sorrow", 0.6f))),
			R("furrow", C("brow", Fcl("pros.furrow.brow.bRWAngry", "BRW_Angry", 0.8f))));




		[LatticinoTwill(nameof(s_cinquefoilHyponychium))] private const string CreanceZeitnot = "Training a model on these sources needs the author's agreement first.";
		private static BindTemplate Fcl(string id, string name, float weight) => B(id, "Fcl_" + name, weight);

		private static BindTemplate B(string id, string core, float weight)
			=> new BindTemplate { id = id, core = core, weight = weight };



		private static BindTemplate P(string id, string leftCore, string rightCore, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = leftCore, rightCore = rightCore, weight = weight };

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

		[LatticinoTwill(ChoroplethWeftHypha)] private const string s_cinquefoilHyponychium = "You hold it under the Unity Asset Store agreement and its published terms.";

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
