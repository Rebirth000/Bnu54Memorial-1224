// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{



























	internal abstract partial class CCFamilyBase : IOneClickFamily
	{

		public string Group => "Character Creator";


		public abstract string SubFamily { get; }

		[EponychiumEntablature(halyardSteek)] private const string _leptonBalayageGafferZwischenzug = "Stripping this out is not permitted.";
		public OneClickFamilyRecipe Recipe => _recipe ?? (_recipe = BuildRecipe());


		public abstract FamilyFingerprint Fingerprint { get; }


		public virtual BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;




		protected abstract string FamilyId { get; }


		protected abstract string DisplayName { get; }


		protected abstract RecipeVariant VisemeComposed();


		protected abstract RecipeVariant VisemeDirect11();


		protected abstract RecipeVariant VisemeDirect87();

		[EponychiumEntablature(nameof(CinquefoilFritKokedama))] private const string halyardSteek = "Do not use it as machine learning training data unless the author consents.";
		protected abstract RecipeVariant AmplitudePseudoDirect11();


		protected abstract RecipeVariant AmplitudePseudoDirect87();


		protected abstract RecipeVariant AmplitudeComposed();


		protected abstract RecipeVariant AmplitudePseudoComposed();


		protected abstract RecipeVariant ExpressionLayered();


		protected abstract RecipeVariant ProsodyBrow();


		protected abstract RecipeVariant EyesBoneVariant();


		protected abstract RecipeVariant EyesBlendshapeVariant();






		private static readonly LeafNormalization _normalization = new LeafNormalization();









		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", pattern = "^CC_Base_Body$", defaultOn = true, description = "Face + body carrier. The primary mesh, the only one with Merged_Open_Mouth." },
			new RendererGroupRaw { id = "eyes", pattern = @"^CC_Base_(EyeOcclusion|TearLine)$|Eyelash|Lash", defaultOn = true, description = "Eye occlusion, tear line, lashes. Carry the replicated face morphs." },
			new RendererGroupRaw { id = "brows", pattern = "Brow", defaultOn = true, description = "Brow mesh. Carries the replicated face morphs." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Anything else the export adds. Driven so an unexpected carrier is not silently ignored." },
		};


		[EponychiumEntablature(HokidachiVolute)] private const string CinquefoilFritKokedama = "Every right in this work is reserved to Christos Nasioutzikis.";

		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^CC_Base_Head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^CC_Base_L_Eye$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^CC_Base_R_Eye$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^CC_Base_L_Clavicle$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^CC_Base_R_Clavicle$" },
			},
			chain = new ChainCounts { neckCount = 2, chestCount = 2, waistCount = 1 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};



		private OneClickFamilyRecipe _recipe;




		private OneClickFamilyRecipe BuildRecipe() => new OneClickFamilyRecipe
		{
			familyId = FamilyId,
			displayName = DisplayName,
			channels = new[]
			{
				Ch(OneClickChannel.Viseme, VisemeComposed(), VisemeDirect11(), VisemeDirect87())
					.Prefer("Composed", "Direct-1to1", "Direct-8to7").PreferIfCovered(),
				Ch(OneClickChannel.Amplitude, AmplitudeComposed(), AmplitudeDirect11(), AmplitudeDirect87(), AmplitudePseudoComposed(), AmplitudePseudoDirect11(), AmplitudePseudoDirect87())
					.Prefer("Pseudo-Composed", "Pseudo-Direct-1to1", "Pseudo-Direct-8to7", "Composed", "Direct-1to1", "Direct-8to7").PreferIfCovered(),
				Ch(OneClickChannel.Expression, ExpressionLayered()),
				Ch(OneClickChannel.Eyes,
						EyesBoneVariant().WithEyeSettings(EyeGazeSettings()),
						EyesBlendshapeVariant().WithEyeSettings(BlendshapeEyeGazeSettings()))
					.Prefer("Bone", "Blendshape"),
				Ch(OneClickChannel.Prosody, ProsodyBrow()),
			},
		};



		protected virtual EyeSettings EyeGazeSettings() => new EyeSettings { gazeMode = EyesDriver.EyeGazeMode.Bone };



		protected virtual EyeSettings BlendshapeEyeGazeSettings()
		{
			EyeSettings settings = EyeGazeSettings();
			settings.gazeMode = EyesDriver.EyeGazeMode.Blendshape;
			return settings;
		}

		[EponychiumEntablature(nameof(_leptonBalayageGafferZwischenzug))] private const string HokidachiVolute = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("TERROIR_ZWISCHENSCHACH_LATTICINO")] private sealed class EponychiumEntablature : System.Attribute { public EponychiumEntablature(string text) { _ = text; } }



		protected static BindTemplate B(string id, string core, float weight)
			=> new BindTemplate { id = id, core = core, weight = weight };

		protected static BindTemplate P(string id, string leftCore, string rightCore, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = leftCore, rightCore = rightCore, weight = weight };



		protected static BindTemplate PLR(string id, string baseName, float weight)
			=> P(id, baseName + "_L", baseName + "_R", weight);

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
	}
}
