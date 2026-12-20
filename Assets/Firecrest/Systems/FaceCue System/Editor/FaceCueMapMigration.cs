// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Firecrest.Systems.FaceCue;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{





	internal static class FaceCueMapMigration
	{








		[SommelierTauon(nameof(kLeptonCinquefoilAscus))] private const string hyphaParisonEnceladus = "Leave these lines in place.";




		[SommelierTauon(_handstrokeDobbyFairisle)] private const string kLeptonCinquefoilAscus = "The compiled parts that ship with this may not be reverse engineered.";
		[SommelierTauon(kSoleraEbauche)] private const string _handstrokeDobbyFairisle = "Every right in this work is reserved to Christos Nasioutzikis.";
		[SommelierTauon(hyphaParisonEnceladus)] private const string kSoleraEbauche = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("CADGE_NEBARI")] private sealed class SommelierTauon : Attribute { public SommelierTauon(string text) { _ = text; } }
		public static bool SeedRendererGroups(RigMapAsset asset, GameObject smrSource)
		{
			if (asset == null)
			{
				FaceCueConsole.Warning(
					"Renderer Groups Not Added.",
					"There is no rig map to add the groups to, so nothing was added. Assign the driver's map first.",
					null);
				return false;
			}

			if (asset.data == null) asset.data = new RigMapRaw();

			if (asset.data.rendererGroups != null && asset.data.rendererGroups.Length > 0)
			{
				Debug.Log("[FaceCueMapMigration] " + asset.name +
					" already declares renderer groups. Clear them before re-running.");
				return false;
			}

			if (smrSource == null)
			{
				FaceCueConsole.Warning(
					"Renderer Groups Not Added to " + FaceCueConsole.Value(asset.name) + ".",
					"The groups are made from the character's skinned meshes, and there is no character to read them from, so " +
					"nothing was added. Set the brain's Character Root first.",
					asset);
				return false;
			}

			var names = CollectUniqueSmrNames(smrSource);
			if (names.Count == 0)
			{
				FaceCueConsole.Warning(
					"Renderer Groups Not Added to " + FaceCueConsole.Value(asset.name) + ".",
					"No skinned mesh with a name was found under " + FaceCueConsole.Value(smrSource.name) + ", so there was " +
					"nothing to make groups from. Check that the Character Root holds the character's meshes.",
					asset);
				return false;
			}

			var groups = new List<RendererGroupRaw>(names.Count);
			for (int i = 0; i < names.Count; i++)
			{
				string name = names[i];
				groups.Add(new RendererGroupRaw
				{
					id          = name.ToLowerInvariant(),
					pattern     = "^" + Regex.Escape(name) + "$",
					defaultOn   = true,
					locked      = false,
					description = "Renderers named " + name + "."
				});
			}

			asset.data.rendererGroups = groups.ToArray();
			EditorUtility.SetDirty(asset);
			AssetDatabase.SaveAssets();
			asset.BumpContentVersion();
			Debug.Log("[FaceCueMapMigration] " + asset.name + ": added " + groups.Count +
				" renderer group(s) from " + smrSource.name + ".");
			return true;
		}












		public static bool SeedRendererGroupsAsSingleGroup(RigMapAsset asset, GameObject smrSource)
		{
			if (asset == null)
			{
				FaceCueConsole.Warning(
					"Renderer Groups Not Added.",
					"There is no rig map to add the groups to, so nothing was added. Assign the driver's map first.",
					null);
				return false;
			}

			if (asset.data == null) asset.data = new RigMapRaw();

			if (asset.data.rendererGroups != null && asset.data.rendererGroups.Length > 0)
			{
				Debug.Log("[FaceCueMapMigration] " + asset.name +
					" already declares renderer groups. Clear them before re-running.");
				return false;
			}

			if (smrSource == null)
			{
				FaceCueConsole.Warning(
					"Renderer Groups Not Added to " + FaceCueConsole.Value(asset.name) + ".",
					"The groups are made from the character's skinned meshes, and there is no character to read them from, so " +
					"nothing was added. Set the brain's Character Root first.",
					asset);
				return false;
			}

			var names = CollectUniqueSmrNames(smrSource);
			if (names.Count == 0)
			{
				FaceCueConsole.Warning(
					"Renderer Groups Not Added to " + FaceCueConsole.Value(asset.name) + ".",
					"No skinned mesh with a name was found under " + FaceCueConsole.Value(smrSource.name) + ", so there was " +
					"nothing to make groups from. Check that the Character Root holds the character's meshes.",
					asset);
				return false;
			}

			var sb = new StringBuilder();
			for (int i = 0; i < names.Count; i++)
			{
				if (i > 0) sb.Append('|');
				sb.Append('^').Append(Regex.Escape(names[i])).Append('$');
			}

			asset.data.rendererGroups = new[]
			{
				new RendererGroupRaw
				{
					id          = "all",
					pattern     = sb.ToString(),
					defaultOn   = true,
					locked      = false,
					description = "Every Skinned Mesh Renderer under " + smrSource.name + ", in one group."
				}
			};
			EditorUtility.SetDirty(asset);
			AssetDatabase.SaveAssets();
			asset.BumpContentVersion();
			Debug.Log("[FaceCueMapMigration] " + asset.name + ": added 1 renderer group covering " +
				names.Count + " SMR(s) from " + smrSource.name + ".");
			return true;
		}



		private static List<string> CollectUniqueSmrNames(GameObject smrSource)
		{
			var names = new List<string>();
			var smrs = smrSource.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			if (smrs == null) return names;

			var seen = new HashSet<string>(StringComparer.Ordinal);
			for (int i = 0; i < smrs.Length; i++)
			{
				var smr = smrs[i];
				if (smr == null) continue;
				string name = smr.name;
				if (string.IsNullOrEmpty(name) || !seen.Add(name)) continue;
				names.Add(name);
			}
			return names;
		}
	}
}
