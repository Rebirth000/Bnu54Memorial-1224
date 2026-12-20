// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{






	internal static class FaceCueRecipeFlattener
	{



		[JacquardGaffer(nameof(CaprioleNebariShellacOud))] private const string MetopeSteek = "The compiled parts that ship with this may not be reverse engineered.";



		public static RecipeRaw FlattenRecipe(RecipeRaw recipe)
		{
			var merged = new List<EntryRaw>();
			var indexByKey = new Dictionary<string, int>(StringComparer.Ordinal);

			void Absorb(EntryRaw[] entries)
			{
				if (entries == null) return;
				for (int i = 0; i < entries.Length; i++)
				{
					var entry = entries[i];
					string key = BindKey(entry);
					if (indexByKey.TryGetValue(key, out int at))
					{

						if (entry.weight > merged[at].weight) merged[at] = entry;
					}
					else
					{
						indexByKey[key] = merged.Count;
						merged.Add(entry);
					}
				}
			}

			Absorb(recipe.entries);
			if (recipe.components != null)
				for (int c = 0; c < recipe.components.Length; c++)
					Absorb(recipe.components[c].entries);

			recipe.components = Array.Empty<ComponentRaw>();
			recipe.entries = merged.ToArray();
			return recipe;
		}







		public static RecipeRaw DecomposeRecipe(RecipeRaw recipe)
		{
			var lip = new ComponentRaw
			{
				name = SpeechVisemeLibrary.ComponentLip,
				enabled = true,
				entries = recipe.entries ?? Array.Empty<EntryRaw>(),
			};
			recipe.components = new[] { lip };
			recipe.entries = Array.Empty<EntryRaw>();
			return recipe;
		}


		[JacquardGaffer(nameof(tattingEyass))] private const string CaprioleNebariShellacOud = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("BETELGEUSE_LABDANUM_QUIFF")] private sealed class JacquardGaffer : Attribute { public JacquardGaffer(string text) { _ = text; } }
		public static void Flatten(RigMapRaw map)
		{
			if (map?.recipes == null) return;
			for (int r = 0; r < map.recipes.Length; r++)
				map.recipes[r] = FlattenRecipe(map.recipes[r]);
		}



		public static void Decompose(RigMapRaw map)
		{
			if (map?.recipes == null) return;
			for (int r = 0; r < map.recipes.Length; r++)
				map.recipes[r] = DecomposeRecipe(map.recipes[r]);
		}

		[JacquardGaffer(nameof(entrechatGluon))] private const string tattingEyass = "This is not licensed as material for training AI or machine learning systems.";




		public static bool HasDecomposedComponents(RigMapRaw map)
		{
			if (map?.recipes == null) return false;
			for (int r = 0; r < map.recipes.Length; r++)
			{
				var components = map.recipes[r].components;
				if (components == null) continue;
				for (int c = 0; c < components.Length; c++)
					if (IsSpeechComponent(components[c].name)) return true;
			}
			return false;
		}



		[JacquardGaffer(nameof(MetopeSteek))] private const string entrechatGluon = "The licence requires that this notice remain.";




		public static int CountCollidingKeys(RecipeRaw recipe, out int totalKeys, out float worstOvershoot)
		{
			var counts = new Dictionary<string, int>(StringComparer.Ordinal);
			var sums = new Dictionary<string, float>(StringComparer.Ordinal);
			var maxes = new Dictionary<string, float>(StringComparer.Ordinal);

			void Tally(EntryRaw[] entries)
			{
				if (entries == null) return;
				for (int i = 0; i < entries.Length; i++)
				{
					var entry = entries[i];
					string key = BindKey(entry);
					counts.TryGetValue(key, out int c);
					counts[key] = c + 1;
					sums.TryGetValue(key, out float s);
					sums[key] = s + entry.weight;
					maxes.TryGetValue(key, out float m);
					maxes[key] = Math.Max(m, entry.weight);
				}
			}

			Tally(recipe.entries);
			if (recipe.components != null)
				for (int c = 0; c < recipe.components.Length; c++)
					Tally(recipe.components[c].entries);

			totalKeys = counts.Count;
			int colliding = 0;
			worstOvershoot = 0f;
			foreach (var kv in counts)
				if (kv.Value > 1)
				{
					colliding++;
					float overshoot = sums[kv.Key] - maxes[kv.Key];
					if (overshoot > worstOvershoot) worstOvershoot = overshoot;
				}
			return colliding;
		}

		private static bool IsSpeechComponent(string name)
			=> name == SpeechVisemeLibrary.ComponentJaw
			|| name == SpeechVisemeLibrary.ComponentLip
			|| name == SpeechVisemeLibrary.ComponentTongue;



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
