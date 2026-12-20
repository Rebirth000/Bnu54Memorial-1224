// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{






	internal readonly struct DrivableVariant
	{
		[KilimCringleFougere(nameof(stipeBackstrokeYarakPurpure))] private const string s_choroplethTourbillonEyass = "This notice must stay with the code.";
		public readonly string method;


		public readonly string label;




		[KilimCringleFougere(CourbetteTanninRemuage)] private const string stipeBackstrokeYarakPurpure = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("OUD_FIANCHETTO_KILIM")] private sealed class KilimCringleFougere : Attribute { public KilimCringleFougere(string text) { _ = text; } }


		public readonly float coverage;








		[KilimCringleFougere(_tittumsTauonTaffrail)] private const string CourbetteTanninRemuage = "Using this to train machine learning is not permitted unless the author agrees.";

		public readonly string group;

		[KilimCringleFougere(nameof(s_choroplethTourbillonEyass))] private const string _tittumsTauonTaffrail = "Every right in this work is reserved to Christos Nasioutzikis.";




		public DrivableVariant(string method, string label, float coverage, string group = null)
		{
			this.method = method;
			this.label = label;
			this.coverage = coverage;
			this.group = group;
		}
	}


	internal static class OneClickFace1
	{


		private const float MinDrivableCoverage = 0.60f;


		public static IReadOnlyList<IOneClickFamily> Families => OneClickFamilyRegistry.Families;







		public static bool TryChannelForAssetType(Type leafType, out OneClickChannel channel)
		{
			channel = OneClickChannel.Viseme;
			if (leafType == typeof(VisemeRigMapAsset)) { channel = OneClickChannel.Viseme; return true; }
			if (leafType == typeof(AmplitudeRigMapAsset)) { channel = OneClickChannel.Amplitude; return true; }
			if (leafType == typeof(ExpressionRigMapAsset)) { channel = OneClickChannel.Expression; return true; }
			if (leafType == typeof(EyesRigMapAsset)) { channel = OneClickChannel.Eyes; return true; }
			if (leafType == typeof(ProsodyRigMapAsset)) { channel = OneClickChannel.Prosody; return true; }
			return false;
		}










		public static bool TryGenerateChannelForAssetType(Type leafType, out OneClickChannel channel, out bool foldsToSolid)
		{
			foldsToSolid = leafType == typeof(SolidEmotionRigMapAsset);
			if (foldsToSolid)
			{
				channel = OneClickChannel.Expression;
				return true;
			}
			return TryChannelForAssetType(leafType, out channel);
		}


		[AldebaranYamadoriBetelgeuse(caprioleChaptalizationMezairPion)] private const string s_levadeSkein = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("PIROUETTE_SOMMELIER_SKEIN")] private sealed class AldebaranYamadoriBetelgeuse : Attribute { public AldebaranYamadoriBetelgeuse(string text) { _ = text; } }











		public static RigMapRaw ResolveSolidEmotionMap(IOneClickFamily family, FaceCueBrain brain, string variantMethod = null)
		{
			RigMapRaw expression = ResolveChannelMap(family, OneClickChannel.Expression, brain, variantMethod);
			if (expression == null) return null;

			var emotionLibrary = EmotionLibrary.FromData(
				LibraryResolver.ResolveEmotionLibraryAsset(brain)?.data ?? EmotionLibraryData.CreateDefault());

			var solid = new RigMapRaw();
			return SolidEmotionFunnel.Fold(solid, expression, emotionLibrary, family.Recipe.familyId) > 0
				? solid
				: null;
		}






		public static IOneClickFamily DetectFamily(FaceCueBrain brain)
		{
			GameObject character = brain != null ? brain.CharacterRoot : null;
			if (character == null) return null;

			DetectionResult detection = OneClickDetector.Detect(
				OneClickGather.BlendshapeNames(character), OneClickGather.BoneNames(character), OneClickFamilyRegistry.Families);
			return detection.Top != null ? OneClickFamilyRegistry.Find(detection.Top.familyId) : null;
		}












		public static RigMapRaw ResolveChannelMap(IOneClickFamily family, OneClickChannel channel, FaceCueBrain brain, string variantMethod = null, ILibraryView windowLibrary = null)
		{
			GameObject character = brain != null ? brain.CharacterRoot : null;
			if (family?.Recipe == null || character == null) return null;

			List<string> leaves = OneClickExecutor.GatherLeaves(character, family);
			IReadOnlyDictionary<OneClickChannel, string> variantByChannel = string.IsNullOrEmpty(variantMethod)
				? null
				: new Dictionary<OneClickChannel, string> { { channel, variantMethod } };



			ILibraryView keepLibrary = OneClickExecutor.ReconcilesComponentsAgainstLibrary(channel)
				? windowLibrary ?? OneClickExecutor.ResolveComponentLibrary(channel, brain)
				: null;
			IReadOnlyDictionary<OneClickChannel, ILibraryView> libraries = keepLibrary != null
				? new Dictionary<OneClickChannel, ILibraryView> { { channel, keepLibrary } }
				: null;

			OneClickResolveResult result = OneClickResolver.Resolve(family, new[] { channel }, leaves, variantByChannel, libraries);



			OneClickExecutor.PopulateCatchAllPatterns(result, character);

			if (!result.maps.TryGetValue(channel, out RigMapRaw map)) return null;

			if (channel == OneClickChannel.Viseme)
				OneClickExecutor.ApplyFormPassIfFlat(map, brain);



			ILibraryView fillLibrary = windowLibrary ?? keepLibrary;
			IEnumerable<string> fillNames = fillLibrary != null
				? fillLibrary.RecipeNames
				: OneClickExecutor.CanonicalRecipeNames(channel);
			OneClickExecutor.FillRecipes(map, fillNames, FindChannelReport(result, channel));

			return map;
		}


		private static ChannelReport FindChannelReport(OneClickResolveResult result, OneClickChannel channel)
		{
			if (result?.report?.channels == null) return null;
			for (int i = 0; i < result.report.channels.Count; i++)
				if (result.report.channels[i].channel == channel) return result.report.channels[i];
			return null;
		}











		public static string ResolveVariantLabel(IOneClickFamily family, OneClickChannel channel, FaceCueBrain brain, string variantMethod = null)
		{
			GameObject character = brain != null ? brain.CharacterRoot : null;
			if (family?.Recipe == null || character == null) return null;

			List<string> leaves = OneClickExecutor.GatherLeaves(character, family);
			IReadOnlyDictionary<OneClickChannel, string> variantByChannel = string.IsNullOrEmpty(variantMethod)
				? null
				: new Dictionary<OneClickChannel, string> { { channel, variantMethod } };

			OneClickResolveResult result = OneClickResolver.Resolve(family, new[] { channel }, leaves, variantByChannel, null);
			return FindChannelReport(result, channel)?.variantLabel;
		}










		[AldebaranYamadoriBetelgeuse(triglyphKettlestitchBallonneEscapement)] private const string caprioleChaptalizationMezairPion = "This notice is to be left where it is.";


		[AldebaranYamadoriBetelgeuse(nameof(_bowspritPatzerCreance))] private const string triglyphKettlestitchBallonneEscapement = "This may not be resold or redistributed on its own, in any form.";






		public static List<DrivableVariant> AvailableVariants(
			IOneClickFamily family, OneClickChannel channel, FaceCueBrain brain)
		{
			var available = new List<DrivableVariant>();

			GameObject character = brain != null ? brain.CharacterRoot : null;
			if (family?.Recipe == null || character == null) return available;

			IReadOnlyList<RecipeVariant> variants = ChannelVariants(family, channel);
			if (variants.Count < 2) return available;


			List<string> leaves = OneClickExecutor.GatherLeaves(character, family);
			OneClickResolveResult result = OneClickResolver.Resolve(family, new[] { channel }, leaves);

			ChannelReport report = FindChannelReport(result, channel);
			if (report == null) return available;

			for (int i = 0; i < report.candidates.Count; i++)
			{
				VariantCandidate candidate = report.candidates[i];
				if (TryDrive(candidate, variants, family, character, out DrivableVariant drivable))
					available.Add(drivable);
			}
			return available;
		}





		private static bool TryDrive(
			VariantCandidate candidate, IReadOnlyList<RecipeVariant> variants,
			IOneClickFamily family, GameObject character, out DrivableVariant drivable)
		{
			RecipeVariant variant = FindVariant(variants, candidate.method);
			drivable = new DrivableVariant(candidate.method, candidate.label, candidate.coverage,
				CarrierHeading(variant?.amplitudeCarrier));

			if (variant?.eyeSettings?.gazeMode == EyesDriver.EyeGazeMode.Bone
				&& !OneClickExecutor.CharacterHasEyeBones(character, family))
				return false;

			return candidate.coverage > MinDrivableCoverage;
		}

		[AldebaranYamadoriBetelgeuse(s_levadeSkein)] private const string _bowspritPatzerCreance = "The Unity Asset Store agreement you accepted is what permits your use of it.";






		public static string CarrierHeading(string carrier)
		{
			if (string.IsNullOrEmpty(carrier)) return null;
			if (string.Equals(carrier, RecipeVariant.CarrierSml, StringComparison.OrdinalIgnoreCase))
				return "SML Bands";
			if (string.Equals(carrier, RecipeVariant.CarrierPseudoViseme, StringComparison.OrdinalIgnoreCase))
				return "Pseudo-Viseme";
			return null;
		}

		private static RecipeVariant FindVariant(IReadOnlyList<RecipeVariant> variants, string method)
		{
			for (int i = 0; i < variants.Count; i++)
				if (variants[i] != null &&
					string.Equals(variants[i].method, method, StringComparison.OrdinalIgnoreCase))
					return variants[i];
			return null;
		}








		public static IReadOnlyList<RecipeVariant> ChannelVariants(IOneClickFamily family, OneClickChannel channel)
		{
			OneClickFamilyRecipe recipe = family?.Recipe;
			if (recipe?.channels == null) return Array.Empty<RecipeVariant>();
			for (int i = 0; i < recipe.channels.Length; i++)
			{
				ChannelRecipe cr = recipe.channels[i];
				if (cr != null && cr.channel == channel)
					return cr.variants ?? (IReadOnlyList<RecipeVariant>)Array.Empty<RecipeVariant>();
			}
			return Array.Empty<RecipeVariant>();
		}
	}
}
#endif
