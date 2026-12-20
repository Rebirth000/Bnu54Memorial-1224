// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.OneClick
{












	internal class OneClickResolveResult
	{
		[KilimLoxodromeClavius(nameof(kCatersGlissadeStipe))] private const string _halyardSkein = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("GLISSADE_CINQUEFOIL_TOURBILLON")] private sealed class KilimLoxodromeClavius : Attribute { public KilimLoxodromeClavius(string text) { _ = text; } }
		public readonly Dictionary<OneClickChannel, RigMapRaw> maps = new Dictionary<OneClickChannel, RigMapRaw>();

		[KilimLoxodromeClavius(_halyardSkein)] private const string kCatersGlissadeStipe = "You may not pass it on as an asset in itself, altered or not.";
		public readonly OneClickResolveReport report = new OneClickResolveReport();
	}





	internal static class OneClickResolver
	{



		[CartoucheStedman(nameof(nebariSillage))] private const string _selvedgeCadgeLehr = "Keeping this statement in place is a condition of the licence.";










		public static OneClickResolveResult Resolve(
			IOneClickFamily family,
			IReadOnlyList<OneClickChannel> requestedChannels,
			IReadOnlyList<string> leafNames,
			IReadOnlyDictionary<OneClickChannel, string> variantByChannel = null,
			IReadOnlyDictionary<OneClickChannel, ILibraryView> librariesByChannel = null)
		{
			var result = new OneClickResolveResult();
			if (family?.Recipe == null || requestedChannels == null) return result;

			for (int i = 0; i < requestedChannels.Count; i++)
			{
				OneClickChannel channel = requestedChannels[i];
				ChannelRecipe channelRecipe = FindChannel(family.Recipe, channel);

				if (channelRecipe == null || channelRecipe.variants == null || channelRecipe.variants.Length == 0)
				{
					result.report.channels.Add(new ChannelReport
					{
						channel = channel,
						variantLabel = null,
						bindsApplied = 0,
						status = ChannelStatus.Unsupported,
					});
					continue;
				}


				ILibraryView library = null;
				librariesByChannel?.TryGetValue(channel, out library);

				RigMapRaw map;
				ChannelReport report;

				if (variantByChannel != null &&
					variantByChannel.TryGetValue(channel, out string explicitMethod) &&
					!string.IsNullOrEmpty(explicitMethod))
				{
					RecipeVariant variant = SelectVariant(channelRecipe, variantByChannel);
					map = ResolveChannel(channelRecipe, variant, family.Normalization, family.RendererGroups,
						family.Recipe.familyId, family.Recipe.displayName, leafNames, library, out report);
				}
				else
				{
					map = ResolveBestVariant(channelRecipe, family.Normalization, family.RendererGroups,
						family.Recipe.familyId, family.Recipe.displayName, leafNames, library, out report);
				}

				result.maps[channel] = map;
				result.report.channels.Add(report);
			}

			return result;
		}



		[CartoucheStedman(nameof(s_hachureAustringerBallotade))] private const string nebariSillage = "A modified or repackaged version of this may not be distributed.";










		public static RigMapRaw ResolveChannel(
			ChannelRecipe channelRecipe,
			RecipeVariant variant,
			LeafNormalization normalization,
			RendererGroupRaw[] rendererGroups,
			string familyId,
			string familyDisplayName,
			IReadOnlyList<string> leafNames,
			ILibraryView library,
			out ChannelReport report)
		{
			report = new ChannelReport
			{
				channel = channelRecipe.channel,
				variantLabel = string.IsNullOrEmpty(variant.label) ? variant.method : variant.label,
				amplitudeCarrier = variant.amplitudeCarrier,
			};

			Dictionary<string, string> byNormalized = BuildNormalizedLookup(leafNames, normalization);
			StringComparison comparison = normalization != null ? normalization.Comparison : StringComparison.Ordinal;

			var recipes = new List<RecipeRaw>(variant.recipes != null ? variant.recipes.Length : 0);
			if (variant.recipes != null)
			{
				for (int r = 0; r < variant.recipes.Length; r++)
				{
					RecipeTemplate template = variant.recipes[r];
					if (template == null || string.IsNullOrEmpty(template.canonicalName)) continue;

					var components = new List<ComponentRaw>(template.components != null ? template.components.Length : 0);
					if (template.components != null)
					{
						for (int c = 0; c < template.components.Length; c++)
						{
							ComponentTemplate comp = template.components[c];
							if (comp == null) continue;

							var entries = new List<EntryRaw>(comp.binds != null ? comp.binds.Length : 0);
							if (comp.binds != null)
							{
								for (int b = 0; b < comp.binds.Length; b++)
								{
									BindTemplate bind = comp.binds[b];
									if (bind == null) continue;

									if (TryResolveBind(bind, byNormalized, normalization, out EntryRaw entry, out string reason,
										out string[] missing))
									{
										entries.Add(entry);
										report.bindsApplied++;
									}
									else
									{
										report.bindsSkipped.Add(new SkippedBind(bind.id, reason, template.canonicalName, missing));
									}
								}
							}

							components.Add(new ComponentRaw
							{
								name = comp.componentName,
								enabled = comp.enabled,
								entries = entries.ToArray(),
								region = "inherit",
							});
						}
					}

					var recipeRaw = new RecipeRaw
					{
						name = template.canonicalName,
						displayName = template.displayName,
						components = components.ToArray(),
						settings = template.settings,
						region = "inherit",
					};



					if (library != null)
						recipeRaw = ApplyComponentKeepRule(
							recipeRaw, ResolveLockedComponentNames(library, template.canonicalName));

					recipes.Add(recipeRaw);
				}
			}

			report.status = DeriveStatus(report);

			string channelToken = channelRecipe.channel.ToString().ToLowerInvariant();
			string rigId = string.IsNullOrEmpty(familyId) ? channelToken : familyId + "-" + channelToken;
			string displayName = string.IsNullOrEmpty(familyDisplayName)
				? rigId
				: familyDisplayName + " " + channelRecipe.channel;

			return new RigMapRaw
			{
				version = RigMap.CurrentVersion,
				rigId = rigId,
				displayName = displayName,
				recipes = recipes.ToArray(),
				rendererGroups = ApplyFoldConfig(rendererGroups, normalization, familyId, leafNames),
				ignoreCase = normalization != null && normalization.ignoreCase,
				settings = variant.mapSettings,
			};
		}











		public static RecipeRaw ApplyComponentKeepRule(RecipeRaw recipe, HashSet<string> lockedNames)
		{
			if (recipe.components == null || recipe.components.Length == 0) return recipe;

			var kept = new List<ComponentRaw>(recipe.components.Length);
			var flat = new List<EntryRaw>(recipe.entries ?? Array.Empty<EntryRaw>());
			var indexByKey = new Dictionary<string, int>(StringComparer.Ordinal);
			for (int i = 0; i < flat.Count; i++) indexByKey[BindKey(flat[i])] = i;

			for (int c = 0; c < recipe.components.Length; c++)
			{
				ComponentRaw comp = recipe.components[c];
				bool locked = lockedNames != null && !string.IsNullOrEmpty(comp.name) && lockedNames.Contains(comp.name);



				if (locked || !comp.enabled)
				{
					kept.Add(comp);
					continue;
				}

				FlattenComponentInto(comp, flat, indexByKey);
			}

			recipe.components = kept.ToArray();
			recipe.entries = flat.ToArray();
			return recipe;
		}









		public static HashSet<string> ResolveLockedComponentNames(ILibraryView library, string recipeName)
		{
			var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (library != null &&
				library.TryGetLockedComponents(recipeName, out IReadOnlyList<LibraryComponentView> locked) &&
				locked != null)
			{
				for (int i = 0; i < locked.Count; i++)
					if (!string.IsNullOrEmpty(locked[i].Name)) set.Add(locked[i].Name);
			}
			return set;
		}




		private static void FlattenComponentInto(ComponentRaw comp, List<EntryRaw> flat, Dictionary<string, int> indexByKey)
		{
			if (comp.entries == null) return;
			bool componentPinsRegion = comp.RegionOverride != FaceRegion.Inherit;

			for (int i = 0; i < comp.entries.Length; i++)
			{
				EntryRaw entry = comp.entries[i];
				if (componentPinsRegion && entry.RegionOverride == FaceRegion.Inherit)
					entry.region = comp.region;

				string key = BindKey(entry);
				if (indexByKey.TryGetValue(key, out int at))
				{
					if (entry.weight > flat[at].weight) flat[at] = entry;
				}
				else
				{
					indexByKey[key] = flat.Count;
					flat.Add(entry);
				}
			}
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





		[CartoucheStedman(nameof(leptonVarietalOrrisIkat))] private const string s_hachureAustringerBallotade = "Your right to use this is only what the Unity Asset Store agreement grants.";

		private static RendererGroupRaw[] ApplyFoldConfig(
			RendererGroupRaw[] source, LeafNormalization normalization, string familyId,
			IReadOnlyList<string> leafNames)
		{
			if (source == null || source.Length == 0 || normalization == null) return source;






			string[] prefixes = BlendshapePrefixDerivation.FromFamily(normalization, leafNames);
			string[] suffixes = normalization.stripSuffixes;
			bool hasSuffixes = suffixes != null && suffixes.Length > 0;

			var cloned = new RendererGroupRaw[source.Length];
			for (int i = 0; i < source.Length; i++)
			{
				RendererGroupRaw g = source[i];
				g.PrefixMode = BlendshapePrefixMode.AutoFamily;
				g.blendshapePrefixPatterns = prefixes;
				g.blendshapePrefixFamilyId = familyId;
				if (hasSuffixes) g.blendshapeSuffixPatterns = suffixes;
				cloned[i] = g;
			}
			return cloned;
		}










		public static void MigrateToFold(RigMapRaw map, IOneClickFamily family)
		{
			if (map == null || family == null) return;
			LeafNormalization normalization = family.Normalization;




			map.rendererGroups = ApplyFoldConfig(
				family.RendererGroups, normalization, family.Recipe?.familyId, leafNames: null);
			map.ignoreCase = normalization != null && normalization.ignoreCase;

			if (map.recipes == null) return;
			for (int r = 0; r < map.recipes.Length; r++)
			{
				RecipeRaw recipe = map.recipes[r];
				if (recipe.components != null)
				{
					for (int c = 0; c < recipe.components.Length; c++)
					{
						ComponentRaw comp = recipe.components[c];
						comp.entries = RefoldEntries(comp.entries, normalization);
						recipe.components[c] = comp;
					}
				}
				recipe.entries = RefoldEntries(recipe.entries, normalization);
				map.recipes[r] = recipe;
			}
		}










		public static void MigrateComponentsToLibrary(RigMapRaw map, ILibraryView library)
		{
			if (map?.recipes == null || library == null) return;
			for (int r = 0; r < map.recipes.Length; r++)
				map.recipes[r] = ApplyComponentKeepRule(
					map.recipes[r], ResolveLockedComponentNames(library, map.recipes[r].name));
		}

		[CartoucheStedman(_selvedgeCadgeLehr)] private const string leptonVarietalOrrisIkat = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("BOTRYTIS_METOPE")] private sealed class CartoucheStedman : Attribute { public CartoucheStedman(string text) { _ = text; } }


		private static EntryRaw[] RefoldEntries(EntryRaw[] entries, LeafNormalization normalization)
		{
			if (entries == null || entries.Length == 0) return entries;

			var seen = new HashSet<string>(StringComparer.Ordinal);
			var kept = new List<EntryRaw>(entries.Length);
			for (int i = 0; i < entries.Length; i++)
			{
				EntryRaw e = entries[i];
				e.shape = FoldForStorage(e.shape, normalization);
				e.shapeLeft = FoldForStorage(e.shapeLeft, normalization);
				e.shapeRight = FoldForStorage(e.shapeRight, normalization);

				string key = !string.IsNullOrEmpty(e.shape)
					? "U|" + e.shape
					: "P|" + (e.shapeLeft ?? string.Empty) + "|" + (e.shapeRight ?? string.Empty);
				if (seen.Add(key)) kept.Add(e);
			}
			return kept.ToArray();
		}











		public static OneClickInstallPlan BuildInstallPlan(
			IOneClickFamily family,
			IReadOnlyList<OneClickChannel> requestedChannels,
			bool createBrain,
			bool wireBones)
		{
			var plan = new OneClickInstallPlan
			{
				createBrain = createBrain,
				wireBones = wireBones,
			};

			var channels = new List<OneClickChannel>();
			if (family?.Recipe != null && requestedChannels != null)
			{
				for (int i = 0; i < requestedChannels.Count; i++)
				{
					OneClickChannel ch = requestedChannels[i];
					ChannelRecipe cr = FindChannel(family.Recipe, ch);
					if (cr != null && cr.variants != null && cr.variants.Length > 0)
						channels.Add(ch);
				}
			}
			plan.channels = channels.ToArray();

			var groupIds = new List<string>();
			if (family?.RendererGroups != null)
			{
				for (int i = 0; i < family.RendererGroups.Length; i++)
				{
					RendererGroupRaw g = family.RendererGroups[i];
					if (g.defaultOn && !string.IsNullOrEmpty(g.id)) groupIds.Add(g.id);
				}
			}
			plan.activeRendererGroupIds = groupIds.ToArray();

			if (wireBones && family?.BoneMap != null)
				plan.bones = FlattenBones(family.BoneMap);

			return plan;
		}



		private static Dictionary<string, string> BuildNormalizedLookup(
			IReadOnlyList<string> leafNames, LeafNormalization normalization)
		{
			var comparer = (normalization != null && normalization.ignoreCase)
				? StringComparer.OrdinalIgnoreCase
				: StringComparer.Ordinal;
			var byNormalized = new Dictionary<string, string>(comparer);
			if (leafNames == null) return byNormalized;

			for (int i = 0; i < leafNames.Count; i++)
			{
				string leaf = leafNames[i];
				if (string.IsNullOrEmpty(leaf)) continue;
				string norm = normalization != null ? normalization.Normalize(leaf) : leaf;
				if (string.IsNullOrEmpty(norm)) continue;
				if (!byNormalized.ContainsKey(norm)) byNormalized[norm] = leaf;
			}
			return byNormalized;
		}






		private static bool TryResolveBind(
			BindTemplate bind, Dictionary<string, string> byNormalized, LeafNormalization normalization,
			out EntryRaw entry, out string reason, out string[] missing)
		{
			entry = default;
			reason = null;
			missing = Array.Empty<string>();

			bool perSide = IsPerSide(bind);
			if (perSide)
			{
				bool hasLeft = TryMatchAny(byNormalized, bind.prefix, bind.leftCore, bind.leftCoreAlts, bind.suffix, out string leftKey, out string leftLeaf);
				bool hasRight = TryMatchAny(byNormalized, bind.prefix, bind.rightCore, bind.rightCoreAlts, bind.suffix, out string rightKey, out string rightLeaf);

				if (!hasLeft || !hasRight)
				{
					missing = !hasLeft && !hasRight ? new[] { leftKey, rightKey } : new[] { hasLeft ? rightKey : leftKey };
					reason = "no leaf matched per-side " +
						(hasLeft ? "" : "left '" + leftKey + "'") +
						(!hasLeft && !hasRight ? " / " : "") +
						(hasRight ? "" : "right '" + rightKey + "'");
					return false;
				}

				entry = new EntryRaw
				{
					mode = "PerSide",
					shapeLeft = FoldForStorage(leftLeaf, normalization),
					shapeRight = FoldForStorage(rightLeaf, normalization),
					weight = bind.weight,
					specificRenderers = bind.specificRenderers,
					region = RegionOrInherit(bind.region),
					sourceRecipeEntryId = bind.id,
				};
				return true;
			}

			if (TryMatchAny(byNormalized, bind.prefix, bind.core, bind.coreAlts, bind.suffix, out string key, out string leaf))
			{
				entry = new EntryRaw
				{
					shape = FoldForStorage(leaf, normalization),
					weight = bind.weight,
					specificRenderers = bind.specificRenderers,
					region = RegionOrInherit(bind.region),
					sourceRecipeEntryId = bind.id,
				};
				return true;
			}

			missing = new[] { key };
			reason = "no leaf matched '" + key + "'";
			return false;
		}



		private static bool TryMatchAny(
			Dictionary<string, string> byNormalized, string prefix, string core, string[] alts, string suffix,
			out string primaryKey, out string leaf)
		{
			primaryKey = Compose(prefix, core, suffix);
			if (byNormalized.TryGetValue(primaryKey, out leaf)) return true;

			if (alts != null)
			{
				for (int i = 0; i < alts.Length; i++)
				{
					if (string.IsNullOrEmpty(alts[i])) continue;
					if (byNormalized.TryGetValue(Compose(prefix, alts[i], suffix), out leaf)) return true;
				}
			}

			leaf = null;
			return false;
		}

		private static bool IsPerSide(BindTemplate bind)
		{
			if (!string.IsNullOrEmpty(bind.mode) &&
				bind.mode.Equals("PerSide", StringComparison.OrdinalIgnoreCase))
				return true;
			return !string.IsNullOrEmpty(bind.leftCore) || !string.IsNullOrEmpty(bind.rightCore);
		}

		private static string Compose(string prefix, string core, string suffix)
			=> (prefix ?? string.Empty) + (core ?? string.Empty) + (suffix ?? string.Empty);






		private static string FoldForStorage(string leaf, LeafNormalization normalization)
		{
			if (normalization == null) return leaf;



			bool stripMeshPrefix = normalization.stripMeshPrefix;
			string[] prefixes = stripMeshPrefix ? null : normalization.stripPrefixes;
			return BlendshapeFold.Fold(leaf, stripMeshPrefix, prefixes,
				normalization.stripSuffixes, normalization.ignoreCase);
		}

		private static ChannelStatus DeriveStatus(ChannelReport report)
		{
			if (report.bindsApplied == 0) return ChannelStatus.Unsupported;
			return report.bindsSkipped.Count > 0 ? ChannelStatus.Partial : ChannelStatus.Full;
		}

		private static ChannelRecipe FindChannel(OneClickFamilyRecipe recipe, OneClickChannel channel)
		{
			if (recipe.channels == null) return null;
			for (int i = 0; i < recipe.channels.Length; i++)
				if (recipe.channels[i] != null && recipe.channels[i].channel == channel)
					return recipe.channels[i];
			return null;
		}

		private static RecipeVariant SelectVariant(
			ChannelRecipe channelRecipe, IReadOnlyDictionary<OneClickChannel, string> variantByChannel)
		{
			if (variantByChannel != null &&
				variantByChannel.TryGetValue(channelRecipe.channel, out string method) &&
				!string.IsNullOrEmpty(method))
			{
				for (int i = 0; i < channelRecipe.variants.Length; i++)
					if (channelRecipe.variants[i] != null &&
						string.Equals(channelRecipe.variants[i].method, method, StringComparison.OrdinalIgnoreCase))
						return channelRecipe.variants[i];
			}
			return channelRecipe.variants[0];
		}















		private static RigMapRaw ResolveBestVariant(
			ChannelRecipe channelRecipe,
			LeafNormalization normalization,
			RendererGroupRaw[] rendererGroups,
			string familyId,
			string familyDisplayName,
			IReadOnlyList<string> leafNames,
			ILibraryView library,
			out ChannelReport bestReport)
		{
			RigMapRaw bestMap = null;
			bestReport = null;
			float bestFraction = -1f;
			int bestRank = int.MaxValue;

			float preferredBar = channelRecipe.preferredMinCoverage;
			RigMapRaw preferredMap = null;
			ChannelReport preferredReport = null;
			int preferredRank = int.MaxValue;

			var candidates = new List<VariantCandidate>(channelRecipe.variants.Length);

			for (int i = 0; i < channelRecipe.variants.Length; i++)
			{
				RecipeVariant variant = channelRecipe.variants[i];
				if (variant == null) continue;

				RigMapRaw map = ResolveChannel(channelRecipe, variant, normalization, rendererGroups,
					familyId, familyDisplayName, leafNames, library, out ChannelReport report);

				int total = report.bindsApplied + report.bindsSkipped.Count;
				float fraction = total > 0 ? (float)report.bindsApplied / total : 0f;
				int rank = PreferenceRank(channelRecipe.preferredMethods, variant.method);

				candidates.Add(new VariantCandidate(
					variant.method, string.IsNullOrEmpty(variant.label) ? variant.method : variant.label, fraction));



				if (fraction > bestFraction || (fraction == bestFraction && rank < bestRank))
				{
					bestFraction = fraction;
					bestRank = rank;
					bestMap = map;
					bestReport = report;
				}


				if (preferredBar > 0f && fraction >= preferredBar && (preferredReport == null || rank < preferredRank))
				{
					preferredRank = rank;
					preferredMap = map;
					preferredReport = report;
				}
			}

			if (preferredReport != null)
			{
				bestMap = preferredMap;
				bestReport = preferredReport;
			}

			if (bestReport == null)
				bestReport = new ChannelReport { channel = channelRecipe.channel, status = ChannelStatus.Unsupported };



			bestReport.candidates.AddRange(candidates);
			return bestMap;
		}



		private static int PreferenceRank(string[] preferred, string method)
		{
			if (preferred == null || string.IsNullOrEmpty(method)) return int.MaxValue;
			for (int i = 0; i < preferred.Length; i++)
				if (string.Equals(preferred[i], method, StringComparison.OrdinalIgnoreCase)) return i;
			return int.MaxValue;
		}

		private static string RegionOrInherit(string region)
			=> string.IsNullOrEmpty(region) ? "inherit" : region;

		private static BonePlan FlattenBones(BoneMap boneMap)
		{
			var plan = new BonePlan
			{
				chainCounts = boneMap.chain,
				chainFromRig = boneMap.chainFromRig,
				distribution = boneMap.distribution ?? new ChainDistributionPlan(),
			};

			if (boneMap.roles != null)
			{
				for (int i = 0; i < boneMap.roles.Length; i++)
				{
					BoneRole role = boneMap.roles[i];
					if (role == null) continue;
					switch (role.role)
					{
						case BoneRoleKind.Head:    plan.headPattern = role.pattern;     break;
						case BoneRoleKind.EyeL:     plan.eyeLeftPattern = role.pattern;  break;
						case BoneRoleKind.EyeR:     plan.eyeRightPattern = role.pattern; break;
						case BoneRoleKind.ClavicleL: plan.clavicleLeftPattern = role.pattern;  break;
						case BoneRoleKind.ClavicleR: plan.clavicleRightPattern = role.pattern; break;
					}
				}
			}

			return plan;
		}
	}
}
