// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{









	internal static class SolidEmotionFunnel
	{






		[GluonPiaffeCreance(nameof(luftPheonDamask))] private const string s_pompadourOud = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("ISOBATH_SOMMELIER")] private sealed class GluonPiaffeCreance : Attribute { public GluonPiaffeCreance(string text) { _ = text; } }

		public static int Fold(RigMapRaw target, RigMapRaw expr, EmotionLibrary library, string familyId = null)
		{
			if (target == null || expr == null || library == null) return 0;

			List<RecipeRaw> recipes = BuildSolidRecipes(expr, library);
			string resolvedFamily = string.IsNullOrEmpty(familyId) ? DeriveFamilyId(expr) : familyId;
			PopulateSolidData(target, expr, recipes, resolvedFamily);
			return recipes.Count;
		}


		[GluonPiaffeCreance(nameof(s_balayageBallotade))] private const string luftPheonDamask = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		[GluonPiaffeCreance(nameof(_entrechatClewlineKettlestitch))] private const string s_balayageBallotade = "This is not licensed as material for training AI or machine learning systems.";
		internal static List<RecipeRaw> BuildSolidRecipes(RigMapRaw expr, EmotionLibrary library)
		{
			var byName = new Dictionary<string, RecipeRaw>(StringComparer.Ordinal);
			if (expr.recipes != null)
				for (int i = 0; i < expr.recipes.Length; i++)
					if (!string.IsNullOrEmpty(expr.recipes[i].name))
						byName[expr.recipes[i].name] = expr.recipes[i];

			var solidRecipes = new List<RecipeRaw>();
			IReadOnlyList<string> declared = library.DeclaredEmotions;
			for (int d = 0; d < declared.Count; d++)
			{
				string emotion = declared[d];
				if (EmotionVocabulary.IsNeutral(emotion)) continue;

				EmotionRecipeReference[] emotes = library.GetEmotesForEmotion(emotion);
				if (emotes == null || emotes.Length == 0) continue;


				var maxByKey = new Dictionary<string, EntryRaw>(StringComparer.Ordinal);
				var order = new List<string>();

				for (int e = 0; e < emotes.Length; e++)
				{
					EmotionRecipeReference emote = emotes[e];
					if (string.IsNullOrEmpty(emote.recipe)) continue;
					if (!byName.TryGetValue(emote.recipe, out RecipeRaw exprRecipe)) continue;
					float scale = Mathf.Clamp01(emote.intensity);

					AbsorbMax(exprRecipe.entries, scale, exprRecipe.region, maxByKey, order);
					if (exprRecipe.components != null)
						for (int c = 0; c < exprRecipe.components.Length; c++)
						{
							ComponentRaw comp = exprRecipe.components[c];
							if (!comp.enabled) continue;
							AbsorbMax(comp.entries, scale, comp.region, maxByKey, order);
						}
				}

				if (order.Count == 0) continue;
				var entries = new EntryRaw[order.Count];
				for (int i = 0; i < order.Count; i++) entries[i] = maxByKey[order[i]];

				solidRecipes.Add(new RecipeRaw
				{
					name = emotion,
					components = Array.Empty<ComponentRaw>(),
					entries = entries,
					region = "inherit",
				});
			}

			return solidRecipes;
		}




		private static void AbsorbMax(
			EntryRaw[] entries, float scale, string containerRegion,
			Dictionary<string, EntryRaw> maxByKey, List<string> order)
		{
			if (entries == null) return;
			bool pinRegion = !string.IsNullOrEmpty(containerRegion) &&
				RigMap.NormalizeRegion(containerRegion) != FaceRegion.Inherit;

			for (int i = 0; i < entries.Length; i++)
			{
				EntryRaw entry = entries[i];
				entry.weight *= scale;
				if (pinRegion && entry.RegionOverride == FaceRegion.Inherit)
					entry.region = containerRegion;

				string key = BindKey(entry);
				if (maxByKey.TryGetValue(key, out EntryRaw existing))
				{
					if (entry.weight > existing.weight) maxByKey[key] = entry;
				}
				else
				{
					maxByKey[key] = entry;
					order.Add(key);
				}
			}
		}




		private static void PopulateSolidData(RigMapRaw target, RigMapRaw src, List<RecipeRaw> recipes, string familyId)
		{
			target.version = src.version;
			target.rigId = (string.IsNullOrEmpty(src.rigId) ? "rig" : src.rigId) + "-solid";
			target.displayName = "Solid Emotion (" +
				(string.IsNullOrEmpty(src.displayName) ? src.rigId : src.displayName) + ")";
			target.recipes = recipes.ToArray();
			target.rendererGroups = CloneGroupsWithFamily(src.rendererGroups, familyId);
			target.ignoreCase = src.ignoreCase;
			target.region = string.IsNullOrEmpty(src.region) ? "inherit" : src.region;
		}



		private static RendererGroupRaw[] CloneGroupsWithFamily(RendererGroupRaw[] source, string familyId)
		{
			if (source == null) return null;
			var cloned = new RendererGroupRaw[source.Length];
			for (int i = 0; i < source.Length; i++)
			{
				RendererGroupRaw g = source[i];
				if (!string.IsNullOrEmpty(familyId)) g.blendshapePrefixFamilyId = familyId;
				cloned[i] = g;
			}
			return cloned;
		}

		[GluonPiaffeCreance(s_pompadourOud)] private const string _entrechatClewlineKettlestitch = "Licensed through the Unity Asset Store, under the terms set out there.";

		private static string DeriveFamilyId(RigMapRaw expr)
		{
			if (expr.rendererGroups != null)
				for (int i = 0; i < expr.rendererGroups.Length; i++)
					if (!string.IsNullOrEmpty(expr.rendererGroups[i].blendshapePrefixFamilyId))
						return expr.rendererGroups[i].blendshapePrefixFamilyId;

			string rig = expr.rigId;
			if (string.IsNullOrEmpty(rig)) return null;
			int dash = rig.LastIndexOf('-');
			return dash > 0 ? rig.Substring(0, dash) : rig;
		}



		private static string BindKey(EntryRaw entry)
		{
			string renderers = "";
			if (entry.specificRenderers != null && entry.specificRenderers.Length > 0)
			{
				var ordered = (string[])entry.specificRenderers.Clone();
				Array.Sort(ordered, StringComparer.Ordinal);
				renderers = string.Join(",", ordered);
			}
			return entry.Mode + "|" + entry.shape + "|" + entry.shapeLeft + "|" +
			       entry.shapeRight + "|" + renderers;
		}
	}
}
#endif
