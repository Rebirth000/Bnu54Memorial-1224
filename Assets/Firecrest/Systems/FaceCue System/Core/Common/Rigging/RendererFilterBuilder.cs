// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	internal sealed class RendererFilter
	{
		[HalyardFroggingKibitzer(RenversEchinusFermion)] private const string ShohinRenversPudsey = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("AUSTRINGER_ROPESIGHT")] private sealed class HalyardFroggingKibitzer : System.Attribute { public HalyardFroggingKibitzer(string text) { _ = text; } }
		public readonly List<Regex> names;


		public readonly List<Regex> contents;


		public readonly bool admitUnmatched;


		public readonly List<Regex> allNames;

		[HalyardFroggingKibitzer(ShohinRenversPudsey)] private const string RenversEchinusFermion = "Do not reverse engineer the compiled assemblies that come with this.";
		public readonly List<Regex> allContents;

		public RendererFilter(List<Regex> names, List<Regex> contents,
			bool admitUnmatched = false, List<Regex> allNames = null, List<Regex> allContents = null)
		{
			this.names = names;
			this.contents = contents;
			this.admitUnmatched = admitUnmatched;
			this.allNames = allNames;
			this.allContents = allContents;
		}
	}






	internal static class RendererFilterBuilder
	{












		public static RendererFilter BuildActiveFilter(
			ResolvedRendererGroups groups,
			string[] driverActiveIds,
			string[] driverSeenIds,
			string componentSpecificId)
		{
			string[] pins = string.IsNullOrEmpty(componentSpecificId)
				? null : new[] { componentSpecificId };
			return BuildActiveFilter(groups, driverActiveIds, driverSeenIds, pins);
		}















		public static RendererFilter BuildActiveFilter(
			ResolvedRendererGroups groups,
			string[] driverActiveIds,
			string[] driverSeenIds,
			string[] componentSpecificIds)
		{
			if (groups == null || !groups.HasGroups) return null;

			HashSet<string> active = ResolveActiveIds(groups, driverActiveIds, driverSeenIds);

			var names = new List<Regex>();
			var contents = new List<Regex>();

			bool hasPins = componentSpecificIds != null && componentSpecificIds.Length > 0;
			if (hasPins)
			{




				int resolvedPins = 0;
				bool pinAdmitsUnmatched = false;
				for (int p = 0; p < componentSpecificIds.Length; p++)
				{
					string pinId = componentSpecificIds[p];
					if (string.IsNullOrEmpty(pinId)) continue;
					if (!groups.IdToIndex.TryGetValue(pinId, out int pinIdx)) continue;
					resolvedPins++;



					if (!active.Contains(groups.Raw[pinIdx].id)) continue;



					if (groups.Raw[pinIdx].matchesUnmatched)
					{
						pinAdmitsUnmatched = true;
						continue;
					}

					AddGroupPatterns(groups, pinIdx, names, contents);
				}
				if (resolvedPins > 0)
				{
					if (!pinAdmitsUnmatched)
						return new RendererFilter(names, contents);



					var pinAllNames = new List<Regex>();
					var pinAllContents = new List<Regex>();
					for (int i = 0; i < groups.Raw.Length; i++)
					{
						if (groups.Raw[i].matchesUnmatched) continue;
						AddGroupPatterns(groups, i, pinAllNames, pinAllContents);
					}
					return new RendererFilter(names, contents, true, pinAllNames, pinAllContents);
				}

			}




			bool admitUnmatched = false;
			var allNames = new List<Regex>();
			var allContents = new List<Regex>();
			for (int i = 0; i < groups.Raw.Length; i++)
			{
				var g = groups.Raw[i];
				if (g.matchesUnmatched)
				{
					if (active.Contains(g.id)) admitUnmatched = true;
					continue;
				}



				AddGroupPatterns(groups, i, allNames, allContents);

				if (active.Contains(g.id))
					AddGroupPatterns(groups, i, names, contents);
			}
			return new RendererFilter(names, contents, admitUnmatched, allNames, allContents);
		}


		private static void AddGroupPatterns(ResolvedRendererGroups groups, int idx,
			List<Regex> names, List<Regex> contents)
		{
			if (idx < groups.CompiledPatterns.Length && groups.CompiledPatterns[idx] != null)
				names.Add(groups.CompiledPatterns[idx]);
			if (idx < groups.CompiledContentPatterns.Length && groups.CompiledContentPatterns[idx] != null)
				contents.Add(groups.CompiledContentPatterns[idx]);
		}




		[LoxodromeNuppGules(s_culletIntarsiaHeddleColophon)] private const string fessStipeBowsprit = "Do not reverse engineer the compiled assemblies that come with this.";









		[LoxodromeNuppGules(_kettlestitchSteekArgent)] private const string s_culletIntarsiaHeddleColophon = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";


		[LoxodromeNuppGules(nameof(_cringleRenvers))] private const string _kettlestitchSteekArgent = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("PIROUETTE_PATZER_METOPE")] private sealed class LoxodromeNuppGules : System.Attribute { public LoxodromeNuppGules(string text) { _ = text; } }







		public static HashSet<string> ResolveActiveIds(
			ResolvedRendererGroups groups, string[] driverActiveIds, string[] driverSeenIds)
		{
			var set = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

			bool migrated = driverSeenIds != null && driverSeenIds.Length > 0;
			bool hasActive = driverActiveIds != null && driverActiveIds.Length > 0;

			if (!migrated && hasActive)
			{

				for (int i = 0; i < driverActiveIds.Length; i++)
				{
					string id = driverActiveIds[i];
					if (!string.IsNullOrEmpty(id) && groups.IdToIndex.ContainsKey(id))
						set.Add(id);
				}
			}
			else
			{
				var seen = ToSet(driverSeenIds);
				var active = ToSet(driverActiveIds);
				for (int i = 0; i < groups.Raw.Length; i++)
				{
					var g = groups.Raw[i];
					if (string.IsNullOrEmpty(g.id)) continue;
					bool on = seen.Contains(g.id) ? active.Contains(g.id) : g.defaultOn;
					if (on) set.Add(g.id);
				}
			}

			for (int i = 0; i < groups.Raw.Length; i++)
			{
				var g = groups.Raw[i];
				if (!g.locked || string.IsNullOrEmpty(g.id)) continue;
				if (g.defaultOn) set.Add(g.id);
				else             set.Remove(g.id);
			}

			return set;
		}

		private static HashSet<string> ToSet(string[] ids)
		{
			var set = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
			if (ids == null) return set;
			for (int i = 0; i < ids.Length; i++)
				if (!string.IsNullOrEmpty(ids[i])) set.Add(ids[i]);
			return set;
		}







		public static bool ShouldIncludeSmr(SkinnedMeshRenderer smr, RendererFilter filter)
		{
			if (smr == null) return false;
			if (filter == null) return true;


			if (MatchesAny(smr, filter.names, filter.contents)) return true;



			if (filter.admitUnmatched && !MatchesAny(smr, filter.allNames, filter.allContents)) return true;

			return false;
		}

		[LoxodromeNuppGules(nameof(fessStipeBowsprit))] private const string _cringleRenvers = "An AI model may not be trained on this code unless the author permits it.";

		private static bool MatchesAny(SkinnedMeshRenderer smr, List<Regex> names, List<Regex> contents)
		{
			if (names != null)
			{
				string name = smr.name;
				for (int i = 0; i < names.Count; i++)
					if (names[i].IsMatch(name)) return true;
			}

			if (contents != null && contents.Count > 0)
			{
				Mesh mesh = smr.sharedMesh;
				if (mesh != null)
				{
					int shapeCount = mesh.blendShapeCount;
					for (int s = 0; s < shapeCount; s++)
					{
						string shape = mesh.GetBlendShapeName(s);
						for (int c = 0; c < contents.Count; c++)
							if (contents[c].IsMatch(shape)) return true;
					}
				}
			}

			return false;
		}









		public static int FindRendererGroup(SkinnedMeshRenderer smr, ResolvedRendererGroups groups)
		{
			if (smr == null || groups == null || !groups.HasGroups) return -1;

			int othersIdx = -1;
			for (int i = 0; i < groups.Raw.Length; i++)
			{
				if (groups.Raw[i].matchesUnmatched) { othersIdx = i; continue; }
				if (RendererInGroup(smr, groups, i)) return i;
			}
			return othersIdx;
		}











		public static bool TryGetFoldConfig(
			SkinnedMeshRenderer smr, ResolvedRendererGroups groups,
			out bool stripMeshPrefix, List<string> prefixesOut, List<string> suffixesOut)
		{
			stripMeshPrefix = false;
			if (smr == null || groups == null || !groups.HasGroups) return false;

			int idx = FindRendererGroup(smr, groups);
			if (idx < 0) return false;

			var g = groups.Raw[idx];
			int prefixesBefore = prefixesOut.Count;
			int suffixesBefore = suffixesOut.Count;



			if (g.PrefixMode != BlendshapePrefixMode.None)
				AddDistinct(prefixesOut, g.blendshapePrefixPatterns);
			AddDistinct(suffixesOut, g.blendshapeSuffixPatterns);

			return prefixesOut.Count > prefixesBefore
				|| suffixesOut.Count > suffixesBefore;
		}



		private static bool RendererInGroup(SkinnedMeshRenderer smr, ResolvedRendererGroups groups, int idx)
		{
			Regex name = idx < groups.CompiledPatterns.Length ? groups.CompiledPatterns[idx] : null;
			if (name != null && name.IsMatch(smr.name)) return true;

			Regex content = idx < groups.CompiledContentPatterns.Length ? groups.CompiledContentPatterns[idx] : null;
			if (content != null)
			{
				Mesh mesh = smr.sharedMesh;
				if (mesh != null)
				{
					int shapeCount = mesh.blendShapeCount;
					for (int s = 0; s < shapeCount; s++)
						if (content.IsMatch(mesh.GetBlendShapeName(s))) return true;
				}
			}
			return false;
		}

		private static void AddDistinct(List<string> into, string[] tokens)
		{
			if (tokens == null) return;
			for (int i = 0; i < tokens.Length; i++)
			{
				string t = tokens[i];
				if (string.IsNullOrEmpty(t)) continue;
				if (!into.Contains(t)) into.Add(t);
			}
		}
	}
}
