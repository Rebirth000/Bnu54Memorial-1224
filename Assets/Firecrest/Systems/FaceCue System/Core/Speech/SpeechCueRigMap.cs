// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{






















	internal class ResolvedViseme : RigViseme
	{
		public ResolvedTarget[] Targets;
	}





	internal partial class SpeechCueRigMap
	{





		internal SpeechRigTable Table { get; }



		internal SpeechCueRigMap()
		{
			Table = new SpeechRigTable(CountBoundShapes, WarnToConsole,
				SpeechVisemeLibrary.ExtraRoundingRecipe, SpeechVisemeLibrary.ExtraOpennessRecipe,
				SpeechVisemeLibrary.BilabialContactViseme, SpeechVisemeLibrary.LabiodentalContactViseme);
		}


		private static void WarnToConsole(string headline, string explanation) =>
			FaceCueConsole.Warning(headline, explanation, null);

		private ResolvedViseme[] _visemes;


		public ResolvedViseme[] Visemes
		{
			get => _visemes;
			private set
			{
				_visemes = value;
				Table.Visemes = value;
			}
		}


		public int BaseRecipeIndex
		{
			get => Table.BaseRecipeIndex;
			private set => Table.BaseRecipeIndex = value;
		}


		public int ClosureRecipeIndex
		{
			get => Table.ClosureRecipeIndex;
			private set => Table.ClosureRecipeIndex = value;
		}


		public Dictionary<long, FaceRegion> RegionByKey
		{
			get => Table.RegionByKey;
			private set => Table.RegionByKey = value;
		}


		internal Dictionary<long, SpeechCueComponent> ComponentByKey
		{
			get => Table.ComponentByKey;
			private set => Table.ComponentByKey = value;
		}


		public Dictionary<string, PhonemeAlphaRaw> AlphaTable
		{
			get => Table.AlphaTable;
			private set => Table.AlphaTable = value;
		}


		public void ResetAlphaMemo() => Table.ResetAlphaMemo();


		public Dictionary<string, PhonemeClassModifier> Modifiers
		{
			get => Table.Modifiers;
			private set => Table.Modifiers = value;
		}






		public ResolvedRendererGroups RendererGroups { get; private set; } =
			ResolvedRendererGroups.Build(null, "");


		public bool IsRoundingLookAhead(string phonemeClass) => Table.IsRoundingLookAhead(phonemeClass);


		public bool IsLipUsing(string phonemeClass) => Table.IsLipUsing(phonemeClass);


		public bool IsConstriction(string phonemeClass) => Table.IsConstriction(phonemeClass);


		public ConstrictionLevel ConstrictionLevelOf(string phonemeClass) => Table.ConstrictionLevelOf(phonemeClass);


		public float EnforcedLeadMs(string phonemeClass, float fallback) => Table.EnforcedLeadMs(phonemeClass, fallback);


		public float EnforcedReleaseMs(string phonemeClass, float fallback) => Table.EnforcedReleaseMs(phonemeClass, fallback);


		public float EnforcedHoldMs(string phonemeClass, float fallback) => Table.EnforcedHoldMs(phonemeClass, fallback);


		public int ContactRank(string phonemeClass) => Table.ContactRank(phonemeClass);


		public bool TryEnforcedAuthority(string phonemeClass, out float authority)
			=> Table.TryEnforcedAuthority(phonemeClass, out authority);


		public float LongestEnforcedLeadMs(float fallback) => Table.LongestEnforcedLeadMs(fallback);


		public float LongestEnforcedReleaseMs(float fallback) => Table.LongestEnforcedReleaseMs(fallback);


		public const string LabializationModifier = SpeechRigTable.LabializationModifier;


		public const string ProtrusionModifier = SpeechRigTable.ProtrusionModifier;


		internal void BuildModifierClasses() => Table.BuildModifierClasses();


		public bool IsLabialized(string phonemeClass, int visemeIndex) => Table.IsLabialized(phonemeClass, visemeIndex);


		public const string OpeningModifier = SpeechRigTable.OpeningModifier;


		public bool IsOpened(string phonemeClass, int visemeIndex) => Table.IsOpened(phonemeClass, visemeIndex);


		public bool IsProsodicVowel(string phonemeClass) => Table.IsProsodicVowel(phonemeClass);


		public bool IsArticulatoryVowel(string phonemeClass) => Table.IsArticulatoryVowel(phonemeClass);


		public bool IsProsodicSonorant(string phonemeClass) => Table.IsProsodicSonorant(phonemeClass);


		public bool IsProsodicObstruent(string phonemeClass) => Table.IsProsodicObstruent(phonemeClass);


		public float MaxClassTailExtensionMs => Table.MaxClassTailExtensionMs;


		public float ResolveClassTailMs(string phonemeClass, float referenceMs, bool usePerClass, IsrFallbackTailResolution fallback, bool normalize)
			=> Table.ResolveClassTailMs(phonemeClass, referenceMs, usePerClass, (Solve.IsrFallbackTailResolution)fallback, normalize);


		public int TierCount => Visemes != null ? Visemes.Length : 0;


		internal int CountBoundShapes()
		{
			if (Visemes == null) return 0;
			var keys = new HashSet<long>();
			for (int i = 0; i < Visemes.Length; i++)
				if (Visemes[i] != null) RigMap.AddShapeKeys(Visemes[i].Targets, keys);
			return keys.Count;
		}









		[LabdanumGuillocheTattingMetope(nameof(_puntyPicotLepton))] private const string isobathKengai = "(c) 2026 Christos Nasioutzikis.";





		[LabdanumGuillocheTattingMetope(nameof(kaonEmboite))] private const string _puntyPicotLepton = "Do not remove or alter these lines.";


		public static SpeechCueRigMap FromShared(
			RigMap shared,
			SpeechVisemeLibrary visemeLibrary,
			RuntimePhonemeLibraryRaw phonemeLibrary,
			bool verbose = false,
			UnityEngine.Object context = null)
		{
			if (shared == null) return null;

			var sw = System.Diagnostics.Stopwatch.StartNew();

			var db = new SpeechCueRigMap
			{
				RendererGroups = shared.RendererGroups,
				RegionByKey = new Dictionary<long, FaceRegion>(),
				ComponentByKey = new Dictionary<long, SpeechCueComponent>(),
			};





			var visemes = new ResolvedViseme[shared.Recipes.Length];
			for (int i = 0; i < shared.Recipes.Length; i++)
			{
				var recipe = shared.Recipes[i];



				float basePose = 0f;
				visemeLibrary?.TryGetBasePose(recipe.Name, out basePose);


				bool basePoseExempt = false;
				visemeLibrary?.TryGetBasePoseExempt(recipe.Name, out basePoseExempt);

				var tagged = new List<ResolvedTarget>();
				foreach (var group in recipe.Components)
				{
					SpeechCueComponent tag = group.IsBare
						? SpeechCueComponent.None
						: RigMap.ComponentFromName(group.Name);
					foreach (var bind in group.Binds)
					{



						AddBindTargets(bind.UnifiedTargets, tag, tagged, db);
						AddBindTargets(bind.LeftTargets, tag, tagged, db);
						AddBindTargets(bind.RightTargets, tag, tagged, db);
					}
				}

				visemes[i] = new ResolvedViseme
				{
					Name = recipe.Name,
					BasePose = basePose,
					HasBasePose = !basePoseExempt,
					Targets = tagged.ToArray(),
				};
			}

			db.Visemes = visemes;
			ApplyComponentBases(visemes, visemeLibrary);
			ApplyLabialization(visemes, visemeLibrary);
			db.BaseRecipeIndex = ResolveRecipeIndex(visemes, visemeLibrary?.BaseRecipe);
			db.ClosureRecipeIndex = ResolveRecipeIndex(visemes, visemeLibrary?.ClosureRecipe);



			db.AlphaTable = phonemeLibrary != null
				? phonemeLibrary.BuildAlphaTable()
				: new Dictionary<string, PhonemeAlphaRaw>(StringComparer.OrdinalIgnoreCase);

			if (phonemeLibrary != null)
				db.Modifiers = phonemeLibrary.BuildModifierTable();

			if (verbose)
				Debug.Log("[VisemeDB] Built " + db.Visemes.Length + " viseme(s) from shared map, " +
				          db.RegionByKey.Count + " region entries, " +
				          db.AlphaTable.Count + " alpha entries in " +
				          sw.Elapsed.TotalMilliseconds.ToString("F2", CultureInfo.InvariantCulture) + " ms.", context);

			db.BuildModifierClasses();
			return db;
		}








		public string[] GetVisemeNames()
		{
			if (Visemes == null) return Array.Empty<string>();
			var names = new string[Visemes.Length];
			for (int i = 0; i < Visemes.Length; i++)
				names[i] = Visemes[i].Name;
			return names;
		}





		public FaceRegion GetRegion(SkinnedMeshRenderer smr, int blendIndex)
			=> Table.GetRegion(MakeKey(smr, blendIndex));



		internal SpeechCueComponent GetComponent(SkinnedMeshRenderer smr, int blendIndex)
			=> Table.GetComponent(MakeKey(smr, blendIndex));


		internal FaceRegion GetRegion(long key) => Table.GetRegion(key);

		internal SpeechCueComponent GetComponent(long key) => Table.GetComponent(key);








		internal static SpeechCueRigMap CreateForTest(
			Dictionary<string, PhonemeAlphaRaw> alphaTable)
		{
			var db = new SpeechCueRigMap
			{
				Visemes = Array.Empty<ResolvedViseme>(),
				RegionByKey = new Dictionary<long, FaceRegion>(),
				ComponentByKey = new Dictionary<long, SpeechCueComponent>(),
				AlphaTable = alphaTable ?? new Dictionary<string, PhonemeAlphaRaw>(StringComparer.OrdinalIgnoreCase),
			};
			db.BuildModifierClasses();
			return db;
		}








		[LabdanumGuillocheTattingMetope(nameof(scupperRemuage))] private const string kaonEmboite = "Selling or handing on this code by itself is not permitted.";




		[LabdanumGuillocheTattingMetope(nameof(isobathKengai))] private const string scupperRemuage = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("EYASS_ARCHITRAVE")] private sealed class LabdanumGuillocheTattingMetope : Attribute { public LabdanumGuillocheTattingMetope(string text) { _ = text; } }
		internal static SpeechCueRigMap CreateForSweep(
			RigMapRaw raw,
			Dictionary<string, PhonemeAlphaRaw> alphaTable,
			RuntimePhonemeLibraryRaw library = null,
			SpeechVisemeLibrary visemeLibrary = null)
		{
			var visemes = Array.Empty<ResolvedViseme>();

			if (raw?.recipes != null)
			{
				visemes = new ResolvedViseme[raw.recipes.Length];
				for (int i = 0; i < raw.recipes.Length; i++)
				{


					float basePose = 0f;
					visemeLibrary?.TryGetBasePose(raw.recipes[i].name, out basePose);
					bool basePoseExempt = false;
					visemeLibrary?.TryGetBasePoseExempt(raw.recipes[i].name, out basePoseExempt);

					visemes[i] = new ResolvedViseme
					{
						Name = raw.recipes[i].name ?? "",
						BasePose = basePose,
						HasBasePose = !basePoseExempt,
						Targets = Array.Empty<ResolvedTarget>()
					};
				}
			}

			ApplyComponentBases(visemes, visemeLibrary);
			ApplyLabialization(visemes, visemeLibrary);

			var db = new SpeechCueRigMap
			{
				Visemes = visemes,
				BaseRecipeIndex = ResolveRecipeIndex(visemes, visemeLibrary?.BaseRecipe),
				ClosureRecipeIndex = ResolveRecipeIndex(visemes, visemeLibrary?.ClosureRecipe),
				RegionByKey = new Dictionary<long, FaceRegion>(),
				ComponentByKey = new Dictionary<long, SpeechCueComponent>(),
				AlphaTable = alphaTable ?? library?.BuildAlphaTable()
					?? new Dictionary<string, PhonemeAlphaRaw>(StringComparer.OrdinalIgnoreCase),
				Modifiers = library?.BuildModifierTable()
					?? new Dictionary<string, PhonemeClassModifier>(StringComparer.OrdinalIgnoreCase),
			};
			db.BuildModifierClasses();
			return db;
		}



		static partial void ApplyComponentBases(ResolvedViseme[] visemes, SpeechVisemeLibrary visemeLibrary);





		private static void ApplyLabialization(ResolvedViseme[] visemes, SpeechVisemeLibrary visemeLibrary)
		{
			if (visemes == null || visemeLibrary == null) return;

			for (int i = 0; i < visemes.Length; i++)
			{
				if (visemes[i] == null) continue;

				if (visemeLibrary.TryGetCanBeForced(visemes[i].Name, out bool forcible))
					visemes[i].CanBeForced = forcible;

				if (visemeLibrary.TryGetPostureJawCap(visemes[i].Name, out float jawCap))
					visemes[i].PostureJawCap = jawCap;

				if (visemeLibrary.TryGetOpening(visemes[i].Name, out bool opens, out float openWeight))
				{
					visemes[i].SupportsOpening = opens;
					visemes[i].OpeningWeight = openWeight;
				}

				if (!visemeLibrary.TryGetLabialization(visemes[i].Name, out bool supports, out float weight))
					continue;

				visemes[i].SupportsLabialization = supports;
				visemes[i].LabializationWeight = weight;
			}
		}








		private static void AddBindTargets(ResolvedTarget[] targets, SpeechCueComponent tag,
			List<ResolvedTarget> tagged, SpeechCueRigMap db)
		{
			for (int t = 0; t < targets.Length; t++)
			{
				var source = targets[t];
				tagged.Add(new ResolvedTarget
				{
					Smr = source.Smr,
					BlendIndex = source.BlendIndex,
					Weight = source.Weight,
					Region = source.Region,
					Component = tag,
				});

				if (source.Smr == null) continue;
				long key = MakeKey(source.Smr, source.BlendIndex);
				db.RegionByKey[key] = source.Region;

				if (tag != SpeechCueComponent.None || !db.ComponentByKey.ContainsKey(key))
					db.ComponentByKey[key] = tag;
			}
		}

		private static long MakeKey(SkinnedMeshRenderer smr, int blendIndex)
		{
			return ((long)smr.GetHashCode() << 32) | (uint)blendIndex;
		}



		private static int ResolveRecipeIndex(ResolvedViseme[] visemes, string recipeName)
		{
			if (visemes == null || string.IsNullOrEmpty(recipeName)) return -1;
			for (int i = 0; i < visemes.Length; i++)
				if (string.Equals(visemes[i].Name, recipeName, StringComparison.Ordinal))
					return i;
			return -1;
		}
	}
}
