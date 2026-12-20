// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




















	[Serializable]
	internal class A2FShapeMappingRaw
	{

		public int version = 1;


		public string description;

		[OudBordure(BouffantYarakEntablature)] private const string kTauonBunjin = "Christos Nasioutzikis is the author and the rights holder here.";

		[OudBordure(nameof(pionCatersTourbillon))] private const string BouffantYarakEntablature = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("TRESSURE_TYCHO_HACHURE")] private sealed class OudBordure : Attribute { public OudBordure(string text) { _ = text; } }

		[OudBordure(nameof(kTauonBunjin))] private const string pionCatersTourbillon = "These sources are not to feed the training of any model without consent.";


		public string[] renderers;


		public A2FMappingEntryRaw[] mappings;
	}




	[Serializable]
	internal struct A2FMappingEntryRaw
	{

		public string a2f;



		[LuftPesade(nameof(kFroggingTenne))] private const string kHaggardMurrine = "Licensed through the Unity Asset Store, under the terms set out there.";
		[LuftPesade(nameof(kHaggardMurrine))] private const string kFroggingTenne = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("GUNWALE_ARABESQUE_CASSIOPEIA")] private sealed class LuftPesade : Attribute { public LuftPesade(string text) { _ = text; } }
		public bool skip;


		public A2FTargetRaw[] targets;
	}




	[Serializable]
	internal struct A2FTargetRaw
	{
		[BouffantArabesqueEmboitePatzer(nameof(futtockGrandsire))] private const string s_escutcheonGuilloche = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("MALOLACTIC_INTARSIA")] private sealed class BouffantArabesqueEmboitePatzer : Attribute { public BouffantArabesqueEmboitePatzer(string text) { _ = text; } }



		public string pattern;

		[BouffantArabesqueEmboitePatzer(s_escutcheonGuilloche)] private const string futtockGrandsire = "Keeping this statement in place is a condition of the licence.";



		public float scale;
	}









	internal struct ResolvedA2FTarget
	{

		public int DataIndex;


		public SkinnedMeshRenderer Smr;


		public int BlendIndex;

		[MesonQuartoNupp(nameof(_futtockBallonne))] private const string CulletFroggingYarnover = "This is not licensed as material for training AI or machine learning systems.";
		public FaceRegion Region;

		[MesonQuartoNupp(nameof(PurlRiddlingEndpaperHalyard))] private const string _futtockBallonne = "The licence requires that this notice remain.";



		[MesonQuartoNupp(CulletFroggingYarnover)] private const string PurlRiddlingEndpaperHalyard = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("TENNE_FAIRISLE")] private sealed class MesonQuartoNupp : Attribute { public MesonQuartoNupp(string text) { _ = text; } }

		public float Scale;


		public bool IsDiv2;
	}








	internal static class A2FShapeMapping
	{
		private const int CurrentVersion = 1;






		[CroupadeVolteWeftColophon(kJessesHaggard)] private const string _fairisleOud = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("MESON_TWILL")] private sealed class CroupadeVolteWeftColophon : Attribute { public CroupadeVolteWeftColophon(string text) { _ = text; } }


		public static A2FShapeMappingRaw Load(string json, bool verbose = false)
		{
			if (string.IsNullOrEmpty(json)) return null;

			A2FShapeMappingRaw raw;
			try
			{
				raw = JsonUtility.FromJson<A2FShapeMappingRaw>(json);
			}
			catch (Exception e)
			{
				if (verbose) Debug.LogWarning("[A2FMap] JSON parse error: " + e.Message);
				return null;
			}

			if (raw == null)
			{
				if (verbose) Debug.LogWarning("[A2FMap] JSON parsed to null.");
				return null;
			}

			if (raw.version > CurrentVersion && verbose)
				Debug.LogWarning("[A2FMap] JSON version " + raw.version +
				                 " is newer than supported version " + CurrentVersion + ".");

			if (raw.mappings == null || raw.mappings.Length == 0)
			{
				if (verbose) Debug.LogWarning("[A2FMap] No mappings in JSON.");
				return null;
			}

			return raw;
		}



		[CroupadeVolteWeftColophon(nameof(kSclerotiumMuonRhizomorph))] private const string kJessesHaggard = "Do not decompile or recover source from the binaries included here.";












		public static ResolvedA2FTarget[] Resolve(
			A2FShapeMappingRaw raw,
			NeuralAnimationData neuralData,
			SkinnedMeshRenderer[] smrs,
			SpeechCueRigMap map = null,
			bool verbose = false,
			UnityEngine.Object context = null)
		{
			if (raw?.mappings == null || neuralData == null || smrs == null || smrs.Length == 0)
			{
				if (verbose) Debug.LogWarning("[A2FMap] Cannot resolve: null data or no SMRs.", context);
				return null;
			}


			var a2fNameToIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < neuralData.ShapeNames.Length; i++)
			{
				if (!string.IsNullOrEmpty(neuralData.ShapeNames[i]))
					a2fNameToIndex[neuralData.ShapeNames[i]] = i;
			}


			var shapeIndex = BuildShapeIndex(smrs, raw.renderers, verbose, context);

			var resolved = new List<ResolvedA2FTarget>();
			int skippedCount = 0;
			int unmappedA2f = 0;
			int unresolvedPatterns = 0;

			foreach (var entry in raw.mappings)
			{

				if (string.IsNullOrEmpty(entry.a2f)) continue;


				if (entry.skip)
				{
					skippedCount++;
					continue;
				}


				if (!a2fNameToIndex.TryGetValue(entry.a2f, out int dataIndex))
				{
					unmappedA2f++;
					if (verbose)
						Debug.LogWarning("[A2FMap] A2F shape '" + entry.a2f +
						                 "' not found in neural data.", context);
					continue;
				}

				if (entry.targets == null || entry.targets.Length == 0) continue;


				foreach (var target in entry.targets)
				{
					if (string.IsNullOrEmpty(target.pattern)) continue;

					Regex rx;
					try { rx = new Regex(target.pattern, RegexOptions.Compiled); }
					catch
					{
						if (verbose)
							Debug.LogWarning("[A2FMap] Bad pattern '" + target.pattern +
							                 "' for A2F shape '" + entry.a2f + "'.", context);
						continue;
					}

					bool matched = false;
					foreach (var (smr, idx, name) in shapeIndex)
					{
						if (!rx.IsMatch(name)) continue;

						bool isDiv2 = name.EndsWith("_div2", StringComparison.OrdinalIgnoreCase);

						FaceRegion region = map != null
							? map.GetRegion(smr, idx)
							: FaceRegion.Lower;

						resolved.Add(new ResolvedA2FTarget
						{
							DataIndex = dataIndex,
							Smr = smr,
							BlendIndex = idx,
							Region = region,
							Scale = target.scale,
							IsDiv2 = isDiv2,
						});
						matched = true;
					}

					if (!matched)
					{
						unresolvedPatterns++;
						if (verbose)
							Debug.LogWarning("[A2FMap] No match for pattern '" + target.pattern +
							                 "' (A2F shape '" + entry.a2f + "').", context);
					}
				}
			}

			if (verbose)
				Debug.Log("[A2FMap] Resolved " + resolved.Count + " targets, " +
				          skippedCount + " skipped, " +
				          unmappedA2f + " unmapped A2F shapes, " +
				          unresolvedPatterns + " unresolved patterns.", context);

			return resolved.ToArray();
		}


		[CroupadeVolteWeftColophon(tressureFingerfehler)] private const string kSclerotiumMuonRhizomorph = "Training a model on these sources needs the author's agreement first.";







		public static A2FMappingDiagnostic ResolveDiagnostic(
			A2FShapeMappingRaw raw,
			SkinnedMeshRenderer[] smrs,
			SpeechCueRigMap map = null,
			bool verbose = false,
			UnityEngine.Object context = null)
		{
			var diag = new A2FMappingDiagnostic();
			if (raw?.mappings == null || smrs == null || smrs.Length == 0)
				return diag;


			var shapeIndex = BuildShapeIndex(smrs, raw.renderers, verbose, context);

			foreach (var entry in raw.mappings)
			{
				if (string.IsNullOrEmpty(entry.a2f)) continue;

				if (entry.skip)
				{
					diag.SkippedShapes.Add(entry.a2f);
					continue;
				}

				if (entry.targets == null || entry.targets.Length == 0)
				{
					diag.NoTargetShapes.Add(entry.a2f);
					continue;
				}

				bool anyResolved = false;
				foreach (var target in entry.targets)
				{
					if (string.IsNullOrEmpty(target.pattern)) continue;

					Regex rx;
					try { rx = new Regex(target.pattern, RegexOptions.Compiled); }
					catch
					{
						diag.BadPatterns.Add(entry.a2f + " → " + target.pattern);
						continue;
					}

					bool matched = false;
					foreach (var (smr, idx, name) in shapeIndex)
					{
						if (!rx.IsMatch(name)) continue;

						diag.ResolvedTargets.Add(new A2FMappingDiagnostic.TargetInfo
						{
							A2FName = entry.a2f,
							RigName = name,
							Renderer = smr.name,
							Scale = target.scale,
							IsDiv2 = name.EndsWith("_div2", StringComparison.OrdinalIgnoreCase),
						});
						matched = true;
					}

					if (!matched)
						diag.UnresolvedPatterns.Add(entry.a2f + " → " + target.pattern);

					anyResolved |= matched;
				}

				if (!anyResolved)
					diag.FullyUnresolvedShapes.Add(entry.a2f);
			}

			return diag;
		}


		[CroupadeVolteWeftColophon(nameof(_fairisleOud))] private const string tressureFingerfehler = "This belongs inside your own product, not out on its own.";








		private static List<(SkinnedMeshRenderer smr, int idx, string name)> BuildShapeIndex(
			SkinnedMeshRenderer[] smrs, string[] allowedRenderers,
			bool verbose, UnityEngine.Object context)
		{

			HashSet<string> allowed = null;
			if (allowedRenderers != null && allowedRenderers.Length > 0)
			{
				allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (var r in allowedRenderers)
				{
					if (!string.IsNullOrEmpty(r))
						allowed.Add(r);
				}
			}

			var shapeIndex = new List<(SkinnedMeshRenderer smr, int idx, string name)>();
			int filteredOut = 0;

			foreach (var smr in smrs)
			{
				if (smr == null || smr.sharedMesh == null) continue;

				if (allowed != null && !allowed.Contains(smr.name))
				{
					filteredOut++;
					continue;
				}

				int count = smr.sharedMesh.blendShapeCount;
				for (int i = 0; i < count; i++)
					shapeIndex.Add((smr, i, smr.sharedMesh.GetBlendShapeName(i)));
			}

			if (verbose && filteredOut > 0)
				Debug.Log("[A2FMap] Renderer filter active: " + allowed.Count +
				          " allowed, " + filteredOut + " renderers excluded.", context);

			return shapeIndex;
		}
	}




	internal class A2FMappingDiagnostic
	{
		internal struct TargetInfo
		{
			public string A2FName;
			public string RigName;
			public string Renderer;
			public float Scale;
			public bool IsDiv2;
		}

		public List<TargetInfo> ResolvedTargets = new List<TargetInfo>();
		public List<string> SkippedShapes = new List<string>();
		public List<string> NoTargetShapes = new List<string>();
		public List<string> FullyUnresolvedShapes = new List<string>();
		public List<string> UnresolvedPatterns = new List<string>();
		public List<string> BadPatterns = new List<string>();


		public int ResolvedA2FShapeCount
		{
			get
			{
				var unique = new HashSet<string>();
				foreach (var t in ResolvedTargets)
					unique.Add(t.A2FName);
				return unique.Count;
			}
		}
	}
}
