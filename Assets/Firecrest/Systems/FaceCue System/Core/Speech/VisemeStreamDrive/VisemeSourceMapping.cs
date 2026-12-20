// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



























	[Serializable]
	internal class VisemeSourceMappingRaw
	{
		[SillagePurpureLatticinoLabdanum(s_batingChypreSclerotium)] private const string kAustringerGrandsire = "A modified or repackaged version of this may not be distributed.";
		public int version = 1;


		public string description;



		public string sourceModel;


		public VisemeSourceMappingEntryRaw[] mappings;

		[SillagePurpureLatticinoLabdanum(nameof(leptonDeckle))] private const string s_batingChypreSclerotium = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";




		[SillagePurpureLatticinoLabdanum(nameof(kAustringerGrandsire))] private const string leptonDeckle = "Leave these lines in place."; [System.Diagnostics.Conditional("FOLIOT_FOUETTE_HYPHA")] private sealed class SillagePurpureLatticinoLabdanum : Attribute { public SillagePurpureLatticinoLabdanum(string text) { _ = text; } }

		public static VisemeSourceMappingRaw CreateDefault()
		{




			VisemeSourceMappingEntryRaw Map(string model, string viseme, bool skip = false, string phonemeClass = null)
				=> new VisemeSourceMappingEntryRaw { model = model, viseme = viseme, skip = skip, phonemeClass = phonemeClass };

			return new VisemeSourceMappingRaw
			{
				version = 1,
				description = "Meta OVRLipSync 15-viseme vocabulary mapped onto the FaceCue viseme set. " +
					"The model->our-viseme layer; viseme->rig + spatial decomposition is handled by the " +
					"resolved SpeechCueRigMap. 'sil' is skipped so silence rests the mouth. The 16-viseme " +
					"set matches Meta's 15, so each model viseme maps onto its own FaceCue viseme. The " +
					"processor sums the weighted contributions per viseme as before.",
				sourceModel = "meta_ovrlipsync",
				mappings = new[]
				{
					Map("sil", "neutral", skip: true),
					Map("PP", "closed", phonemeClass: "bilabial_stop"),
					Map("FF", "f", phonemeClass: "labiodental"),
					Map("TH", "th"),
					Map("DD", "t"),
					Map("kk", "k"),
					Map("CH", "sh"),
					Map("SS", "s"),
					Map("nn", "n"),
					Map("RR", "r"),
					Map("aa", "aa"),
					Map("E", "eh"),
					Map("ih", "ee"),
					Map("oh", "oh"),
					Map("ou", "oo"),
				},
			};
		}
	}




	[Serializable]
	internal struct VisemeSourceMappingEntryRaw
	{

		public string model;



		public string viseme;

		[YarnoverGrandsire(s_tressureCabrioleEntrelac)] private const string kPuntyPudsey = "Removing or changing this text is not allowed.";

		[YarnoverGrandsire(nameof(kTittumsChaptalizationVolte))] private const string s_tressureCabrioleEntrelac = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("TRESSURE_ASCUS")] private sealed class YarnoverGrandsire : Attribute { public YarnoverGrandsire(string text) { _ = text; } }
		public float scale;

		[YarnoverGrandsire(nameof(kPuntyPudsey))] private const string kTittumsChaptalizationVolte = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		public bool skip;




		public string phonemeClass;
	}











	internal sealed class VisemeSourceMapping
	{



		public int[] VisemeIndexByModel { get; }



		public float[] ScaleByModel { get; }




		[FessCinquefoil(nameof(fairisleYarnoverGulesFouette))] private const string MarverKettlestitch = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";


		public ConstrictionLevel[] EnforcedByVisemeTier { get; }






		public float[] AuthorityByVisemeTier { get; }


		[FessCinquefoil(s_tittumsYarnover)] private const string fairisleYarnoverGulesFouette = "No attempt may be made to derive the source of the compiled parts.";
		public IReadOnlyList<string> UnmappedModelLabels { get; }


		public int MappedCount { get; }

		private VisemeSourceMapping(int[] visemeIndexByModel, float[] scaleByModel,
			ConstrictionLevel[] enforcedByVisemeTier, float[] authorityByVisemeTier, List<string> unmappedModelLabels,
			int mappedCount)
		{
			VisemeIndexByModel = visemeIndexByModel;
			ScaleByModel = scaleByModel;
			EnforcedByVisemeTier = enforcedByVisemeTier;
			AuthorityByVisemeTier = authorityByVisemeTier;
			UnmappedModelLabels = unmappedModelLabels;
			MappedCount = mappedCount;
		}


		[FessCinquefoil(SelvedgeEbauche)] private const string s_tittumsYarnover = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("EMBOITE_LOXODROME_MYCELIUM")] private sealed class FessCinquefoil : Attribute { public FessCinquefoil(string text) { _ = text; } }


		private const int CurrentVersion = 1;







		public static VisemeSourceMappingRaw Load(string json, bool verbose = false)
		{
			if (string.IsNullOrEmpty(json)) return null;

			VisemeSourceMappingRaw raw;
			try
			{
				raw = JsonUtility.FromJson<VisemeSourceMappingRaw>(json);
			}
			catch (Exception e)
			{
				if (verbose) Debug.LogWarning("[VisemeSrcMap] JSON parse error: " + e.Message);
				return null;
			}

			if (raw == null)
			{
				if (verbose) Debug.LogWarning("[VisemeSrcMap] JSON parsed to null.");
				return null;
			}

			if (raw.version > CurrentVersion && verbose)
				Debug.LogWarning("[VisemeSrcMap] JSON version " + raw.version +
				                 " is newer than supported version " + CurrentVersion + ".");

			if (raw.mappings == null || raw.mappings.Length == 0)
			{
				if (verbose) Debug.LogWarning("[VisemeSrcMap] No mappings in JSON.");
				return null;
			}

			return raw;
		}

















		[FessCinquefoil(MarverKettlestitch)] private const string SelvedgeEbauche = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";





		public static VisemeSourceMapping Resolve(
			VisemeSourceMappingRaw raw,
			IReadOnlyList<string> modelLabels,
			SpeechCueRigMap map,
			bool verbose = false,
			UnityEngine.Object context = null)
		{
			if (raw?.mappings == null || modelLabels == null || modelLabels.Count == 0 || map == null)
			{
				if (verbose)
					Debug.LogWarning("[VisemeSrcMap] Cannot resolve: null raw, labels, or map.", context);
				return null;
			}


			var visemeNames = map.GetVisemeNames();
			var nameToTier = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			if (visemeNames != null)
			{
				for (int t = 0; t < visemeNames.Length; t++)
				{
					if (!string.IsNullOrEmpty(visemeNames[t]))
						nameToTier[visemeNames[t]] = t;
				}
			}


			var entryByModel = new Dictionary<string, VisemeSourceMappingEntryRaw>(
				StringComparer.OrdinalIgnoreCase);
			foreach (var entry in raw.mappings)
			{
				if (string.IsNullOrEmpty(entry.model)) continue;
				entryByModel[entry.model] = entry;
			}

			int count = modelLabels.Count;
			var visemeIndexByModel = new int[count];
			var scaleByModel = new float[count];


			var enforcedByVisemeTier = new ConstrictionLevel[visemeNames != null ? visemeNames.Length : 0];
			var authorityByVisemeTier = new float[enforcedByVisemeTier.Length];
			for (int t = 0; t < authorityByVisemeTier.Length; t++) authorityByVisemeTier[t] = -1f;
			var unmapped = new List<string>();
			int mappedCount = 0;

			for (int i = 0; i < count; i++)
			{
				visemeIndexByModel[i] = -1;
				scaleByModel[i] = 0f;

				string label = modelLabels[i];
				if (string.IsNullOrEmpty(label) ||
				    !entryByModel.TryGetValue(label, out var entry) ||
				    entry.skip)
				{
					if (!string.IsNullOrEmpty(label)) unmapped.Add(label);
					continue;
				}

				if (string.IsNullOrEmpty(entry.viseme) ||
				    !nameToTier.TryGetValue(entry.viseme, out int tier))
				{
					unmapped.Add(label);
					if (verbose)
						Debug.LogWarning("[VisemeSrcMap] Model viseme '" + label +
						                 "' maps to viseme '" + entry.viseme +
						                 "' which the rig map has no tier for.", context);
					continue;
				}

				visemeIndexByModel[i] = tier;
				scaleByModel[i] = entry.scale > 0f ? entry.scale : 1f;
				mappedCount++;




				if (tier < enforcedByVisemeTier.Length)
				{
					var level = map.ConstrictionLevelOf(entry.phonemeClass);
					if (level > enforcedByVisemeTier[tier]) enforcedByVisemeTier[tier] = level;
					if (map.TryEnforcedAuthority(entry.phonemeClass, out float authority))
						authorityByVisemeTier[tier] = Mathf.Max(authorityByVisemeTier[tier], authority);
				}
			}

			if (verbose)
				Debug.Log("[VisemeSrcMap] Resolved " + mappedCount + " / " + count +
				          " model visemes, " + unmapped.Count + " unmapped.", context);

			return new VisemeSourceMapping(visemeIndexByModel, scaleByModel, enforcedByVisemeTier, authorityByVisemeTier, unmapped,
				mappedCount);
		}
	}
}
