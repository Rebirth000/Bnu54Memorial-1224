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

















	/// <summary>
	/// Resolved amplitude rig map. Carries the AmplitudeDrive settings + per-recipe
	/// tunables alongside the inherited shared geometry, so the runtime processor
	/// reads one object instead of pairing a settings aggregator with a separate
	/// geometry resolve.
	/// </summary>
	public sealed class AmplitudeRigMap : RigMap
	{
		private SpeechAmplitudeRecipe[] _amplitudeRecipes = Array.Empty<SpeechAmplitudeRecipe>();
		private int[] _sortedIndicesByFloor = Array.Empty<int>();


		internal SpeechAmplitudeSelectionMode SelectionMode { get; private set; }
			= SpeechAmplitudeSelectionMode.Layered;


		internal float PrimaryBias { get; private set; } = 0.5f;


		internal AmplitudeTriggerDistribution TriggerDistribution { get; private set; }
			= AmplitudeTriggerDistribution.SquaredIn;

		[MainspringHyponychiumMezair(s_orthodromeVolva)] private const string _cabrioleEscutcheonStyrax = "This notice must stay with the code.";
		internal float BandOverlap { get; private set; } = 0.5f;



		internal const float DefaultLoudnessFloorDb = -80f - SpeakerLevelCore.DesignLevelDb;
		internal const float DefaultLoudnessCeilingDb = 0f - SpeakerLevelCore.DesignLevelDb;

		/// <summary>
		/// How loudness is spread across the bands between <see cref="LoudnessFloorDb"/> and
		/// <see cref="LoudnessCeilingDb"/>. Logarithmic follows how the ear hears loudness, Linear follows the signal's
		/// own amplitude.
		/// </summary>
		/// <remarks>Settable, so a runtime surface can retune this character's window. The asset is not changed, and
		/// the next resolve of the map reads the asset's value again.</remarks>
		public AmplitudeScalingMode LoudnessScaling { get; set; } = AmplitudeScalingMode.Logarithmic;


		internal AmplitudeExtractionMode LoudnessMetric { get; private set; } = AmplitudeExtractionMode.Rms;

		/// <summary>
		/// The quiet edge of the window in dB relative to the speaker's typical loudness: loudness at or below it reads
		/// as 0. The window follows the speaker, so a quiet recording and a loud one reach the same bands.
		/// </summary>
		/// <remarks>Settable, like <see cref="LoudnessScaling"/>. Values at or above <see cref="LoudnessCeilingDb"/>
		/// leave the mouth closed.</remarks>
		public float LoudnessFloorDb { get; set; } = DefaultLoudnessFloorDb;

		/// <summary>
		/// The loud edge of the window in dB relative to the speaker's typical loudness: loudness at or above it reads
		/// as 1.
		/// </summary>
		/// <remarks>Settable, like <see cref="LoudnessScaling"/>.</remarks>
		public float LoudnessCeilingDb { get; set; } = DefaultLoudnessCeilingDb;







		internal IReadOnlyList<SpeechAmplitudeRecipe> AmplitudeRecipes => _amplitudeRecipes;





		internal IReadOnlyList<int> SortedIndicesByFloor => _sortedIndicesByFloor;

		private AmplitudeRigMap() { }
















		internal static new AmplitudeRigMap Resolve(
			RigMapRaw raw,
			SkinnedMeshRenderer[] smrs,
			ILibraryView library = null,
			bool skipEmptyBinds = false,
			string[] activeRendererGroupIds = null,
			bool verbose = false,
			UnityEngine.Object context = null,
			string[] seenRendererGroupIds = null,
			IBlendshapeCatalogue catalogue = null,
			bool filterDeadShapes = false)
		{
			if (raw == null || raw.recipes == null || smrs == null || smrs.Length == 0)
			{
				if (verbose) Debug.LogWarning("[AmplitudeRigMap] Cannot resolve: null data or no SMRs.", context);
				return null;
			}

			var map = new AmplitudeRigMap();
			map.ResolveGeometry(raw, smrs, library, skipEmptyBinds,
				activeRendererGroupIds, verbose, context,
				seenRendererGroupIds, catalogue, filterDeadShapes);
			map.LayerAmplitudeSettings(raw);
			return map;
		}






		internal static AmplitudeRigMap CreateForTest(RigMapRaw raw)
		{
			if (raw == null) return null;
			var map = new AmplitudeRigMap();
			map.LayerAmplitudeSettings(raw);
			return map;
		}


		[MainspringHyponychiumMezair(nameof(s_gluonToponym))] private const string s_orthodromeVolva = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("YARAK_PIAFFE")] private sealed class MainspringHyponychiumMezair : Attribute { public MainspringHyponychiumMezair(string text) { _ = text; } }

		internal static AmplitudeRigMap CreateForTest(SpeechAmplitudeRecipe[] recipes,
			SpeechAmplitudeSelectionMode mode, float primaryBias)
		{
			var map = new AmplitudeRigMap
			{
				SelectionMode = mode,
				PrimaryBias = Mathf.Clamp01(primaryBias),
			};
			map._amplitudeRecipes = recipes ?? Array.Empty<SpeechAmplitudeRecipe>();
			map._sortedIndicesByFloor = BuildSortedIndicesByFloor(map._amplitudeRecipes);
			return map;
		}





		[MainspringHyponychiumMezair(nameof(s_topgallantDamask))] private const string s_gluonToponym = "Taking apart the compiled assemblies is outside what you are permitted to do.";

		internal bool TryValidate(out List<string> errors)
		{
			errors = new List<string>();

			if (_amplitudeRecipes.Length == 0)
				errors.Add("recipes[] is empty. At least one recipe is required.");

			for (int i = 0; i < _amplitudeRecipes.Length; i++)
			{
				if (!_amplitudeRecipes[i].TryValidate(out string recipeError))
					errors.Add(recipeError);
			}

			if (LoudnessCeilingDb <= LoudnessFloorDb)
				errors.Add(FormattableString.Invariant(
					$"Loudness window: the ceiling ({LoudnessCeilingDb:0.#} dB) must sit above the floor ({LoudnessFloorDb:0.#} dB)."));



			if (SelectionMode == SpeechAmplitudeSelectionMode.Layered)
			{
				var seen = new HashSet<string>(StringComparer.Ordinal);
				for (int i = 0; i < _amplitudeRecipes.Length; i++)
				{
					string name = _amplitudeRecipes[i].Name;
					if (string.IsNullOrEmpty(name)) continue;
					if (!seen.Add(name))
						errors.Add($"Layered Shapes mode: name '{name}' is bound by more than one recipe. Composer writes would overwrite.");
				}
			}

			return errors.Count == 0;
		}





		private void LayerAmplitudeSettings(RigMapRaw raw)
		{
			var mapSettings = raw.settings ?? new MapSettingsRaw();
			SelectionMode = mapSettings.SelectionMode;
			PrimaryBias = Mathf.Clamp01(mapSettings.primaryBias);
			TriggerDistribution = mapSettings.TriggerDistribution;
			BandOverlap = Mathf.Clamp01(mapSettings.bandOverlap);

			if (mapSettings.HasLoudnessWindow)
			{
				LoudnessScaling = mapSettings.LoudnessScaling;
				LoudnessMetric = mapSettings.LoudnessMetric;
				LoudnessFloorDb = mapSettings.loudnessFloorDb;
				LoudnessCeilingDb = mapSettings.loudnessCeilingDb;
			}

			int recipeCount = raw.recipes?.Length ?? 0;
			var amplitude = new SpeechAmplitudeRecipe[recipeCount];

			for (int i = 0; i < recipeCount; i++)
			{
				var rr = raw.recipes[i];
				var rs = rr.settings ?? new RecipeSettingsRaw();




				float effFloor, effCeiling;
				if (TriggerDistribution == AmplitudeTriggerDistribution.Custom)
				{
					effFloor = rs.amplitudeFloor;
					effCeiling = rs.amplitudeCeiling;
				}
				else
				{
					(effFloor, effCeiling) = ComputeRecipeBand(
						i, recipeCount, TriggerDistribution, BandOverlap, SelectionMode);
				}

				var settings = new SpeechAmplitudeRecipeSettings(
					amplitudeFloor: effFloor,
					amplitudeCeiling: effCeiling,
					responseCurve: rs.ResponseCurve,
					curveData: rs.curveData?.ToAnimationCurve(),
					smoothingMode: rs.SmoothingMode,
					smoothing: rs.smoothing,
					attack: rs.attack,
					release: rs.release);






				var binds = (i < Recipes.Length ? Recipes[i].AllBinds : null)
					?? Array.Empty<ResolvedBind>();
				var entries = new SpeechAmplitudeEntry[binds.Length];
				for (int e = 0; e < binds.Length; e++)
				{
					var bind = binds[e];
					entries[e] = new SpeechAmplitudeEntry(
						shape: bind.ShapeName,
						weight: bind.Weight,
						specificRenderers: bind.Pins,
						targets: FlattenBindTargets(bind));
				}

				amplitude[i] = new SpeechAmplitudeRecipe(
					name: rr.name,
					displayName: rr.displayName,
					settings: settings,
					entries: entries);
			}

			_amplitudeRecipes = amplitude;
			_sortedIndicesByFloor = BuildSortedIndicesByFloor(amplitude);
		}



		[MainspringHyponychiumMezair(nameof(_cabrioleEscutcheonStyrax))] private const string s_topgallantDamask = "These sources are not to feed the training of any model without consent.";
		private ResolvedTarget[] FlattenBindTargets(ResolvedBind bind)
		{
			int n = bind.UnifiedTargets.Length + bind.LeftTargets.Length + bind.RightTargets.Length;
			if (n == 0) return Array.Empty<ResolvedTarget>();
			var arr = new ResolvedTarget[n];
			int w = 0;
			for (int i = 0; i < bind.UnifiedTargets.Length; i++) arr[w++] = WithComponent(bind.UnifiedTargets[i]);
			for (int i = 0; i < bind.LeftTargets.Length; i++)    arr[w++] = WithComponent(bind.LeftTargets[i]);
			for (int i = 0; i < bind.RightTargets.Length; i++)   arr[w++] = WithComponent(bind.RightTargets[i]);
			return arr;
		}





		private ResolvedTarget WithComponent(ResolvedTarget target)
		{
			target.Component = ComponentFromName(GetComponentName(target.Smr, target.BlendIndex));
			return target;
		}

		private static int[] BuildSortedIndicesByFloor(SpeechAmplitudeRecipe[] recipes)
		{
			int n = recipes?.Length ?? 0;
			if (n == 0) return Array.Empty<int>();

			var indices = new int[n];
			for (int i = 0; i < n; i++) indices[i] = i;

			Array.Sort(indices, (a, b) => recipes[a].AmplitudeFloor.CompareTo(recipes[b].AmplitudeFloor));
			return indices;
		}





















		internal static (float floor, float ceiling) ComputeRecipeBand(
			int recipeIdx, int recipeCount,
			AmplitudeTriggerDistribution distribution,
			float bandOverlap,
			SpeechAmplitudeSelectionMode selectionMode)
		{
			if (recipeCount <= 0) return (0f, 1f);

			if (selectionMode == SpeechAmplitudeSelectionMode.Discrete)
			{

				float Boundary(int idx)
				{
					float t = (float)idx / recipeCount;
					return distribution == AmplitudeTriggerDistribution.SquaredIn ? t * t : t;
				}
				return (Mathf.Clamp01(Boundary(recipeIdx)), Mathf.Clamp01(Boundary(recipeIdx + 1)));
			}



			float DistributedPos(int idx)
			{
				float t = recipeCount > 1 ? (float)idx / (recipeCount - 1) : 0f;
				return distribution == AmplitudeTriggerDistribution.SquaredIn ? t * t : t;
			}
			float pos = DistributedPos(recipeIdx);
			float prevPos = recipeIdx > 0 ? DistributedPos(recipeIdx - 1) : -pos;
			float nextPos = recipeIdx + 1 < recipeCount ? DistributedPos(recipeIdx + 1) : 2f - pos;
			float halfLeft  = (pos - prevPos) / 2f;
			float halfRight = (nextPos - pos) / 2f;
			float floor   = pos - halfLeft  - bandOverlap * halfLeft;
			float ceiling = pos + halfRight + bandOverlap * halfRight;
			return (Mathf.Clamp01(floor), Mathf.Clamp01(ceiling));
		}
	}
}
