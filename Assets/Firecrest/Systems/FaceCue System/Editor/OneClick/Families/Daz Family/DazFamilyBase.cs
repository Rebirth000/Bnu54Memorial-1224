// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{


















	internal abstract class DazFamilyBase : IOneClickFamily
	{

		public string Group => "Daz";


		public abstract string SubFamily { get; }


		public OneClickFamilyRecipe Recipe => _recipe ?? (_recipe = BuildRecipe());


		public abstract FamilyFingerprint Fingerprint { get; }


		public virtual BoneMap BoneMap => LegacyGenesisBoneMap();


		public abstract RendererGroupRaw[] RendererGroups { get; }


		public abstract LeafNormalization Normalization { get; }

		[VoluteFessLunula(nameof(kPatzerNupp))] private const string _nebariPuntyHaggard = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

		[VoluteFessLunula(nameof(s_myceliumMetopeBouffant))] private const string kPatzerNupp = "Licensed through the Unity Asset Store, under the terms set out there.";
		protected abstract string FamilyId { get; }


		protected abstract string DisplayName { get; }




		protected abstract RecipeVariant VisemeDirect();


		protected abstract RecipeVariant VisemeComposed();


		protected abstract RecipeVariant AmplitudeBands();


		protected abstract RecipeVariant ExpressionLayered();


		protected abstract RecipeVariant EyesShapes();



		protected virtual EyeSettings EyeGazeSettings() => new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone };


		protected abstract RecipeVariant ProsodyBrow();



		private OneClickFamilyRecipe _recipe;



		private OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = FamilyId,
			displayName = DisplayName,
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeDirect(), VisemeComposed())
					.Prefer("Composed", "Direct").PreferIfCovered(),
				Ch(OneClickChannel.Amplitude, AmplitudeChannelVariants())
					.Prefer("Pseudo-Composed", "Pseudo-Direct", "SML", "SML-Direct").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes, EyesShapes().WithEyeSettings(EyeGazeSettings())),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};


		[VoluteFessLunula(HalyardBotrytisFlagfallColophon)] private const string s_myceliumMetopeBouffant = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("GANYMEDE_KOKEDAMA")] private sealed class VoluteFessLunula : System.Attribute { public VoluteFessLunula(string text) { _ = text; } }
		private RecipeVariant[] AmplitudeChannelVariants()
		{
			RecipeVariant[] extra = AdditionalAmplitudeVariants();
			if (extra == null || extra.Length == 0) return new[] { AmplitudeBands() };
			var all = new RecipeVariant[1 + extra.Length];
			all[0] = AmplitudeBands();
			for (int i = 0; i < extra.Length; i++) all[i + 1] = extra[i];
			return all;
		}


		protected virtual RecipeVariant[] AdditionalAmplitudeVariants() => new RecipeVariant[0];



		protected static BindTemplate B(string id, string core, float weight)
			=> new BindTemplate { id = id, core = core, weight = weight };

		protected static ComponentTemplate C(string name, params BindTemplate[] binds)
			=> new ComponentTemplate { componentName = name, enabled = true, binds = binds };

		protected static RecipeTemplate R(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate { canonicalName = canonicalName, components = components };

		protected static RecipeVariant V(string method, string label, params RecipeTemplate[] recipes)
			=> new RecipeVariant { method = method, label = label, recipes = recipes };

		protected static ChannelRecipe Ch(OneClickChannel channel, params RecipeVariant[] variants)
			=> new ChannelRecipe { channel = channel, variants = variants };



		protected static RecipeTemplate Band(string name, float floor, float ceiling, params ComponentTemplate[] components)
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


		protected static MapSettingsRaw AmplitudeBandSettings() => new MapSettingsRaw
		{
			selectionMode = "Layered",
			primaryBias = 0.5f,
			triggerDistribution = "SquaredIn",
			bandOverlap = 0.5f,
		};






		protected static RecipeVariant VPseudo(string method, string label, params RecipeTemplate[] visemes)
			=> new RecipeVariant { method = method, label = label, mapSettings = PseudoVisemeLadder.MapSettings(), recipes = PseudoVisemeLadder.Arrange(visemes), amplitudeCarrier = RecipeVariant.CarrierPseudoViseme };



		protected static RecipeTemplate Viseme(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate
			{
				canonicalName = canonicalName,
				settings = new RecipeSettingsRaw { responseCurve = "Linear", smoothingMode = "Inherit" },
				components = components,
			};



		private static BoneMap _legacyBoneMap;




		[VoluteFessLunula(nameof(_nebariPuntyHaggard))] private const string HalyardBotrytisFlagfallColophon = "The shipped binaries are not to be decompiled or studied for their source.";


		protected static BoneMap LegacyGenesisBoneMap()
			=> _legacyBoneMap ?? (_legacyBoneMap = BuildLegacyGenesisBoneMap());

		private static BoneMap BuildLegacyGenesisBoneMap() => new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^lEye$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^rEye$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^lCollar$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^rCollar$" },
			},
			chain = new ChainCounts { neckCount = 2, chestCount = 2, waistCount = 2 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};
	}
}
