// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	internal sealed class AmplitudeRigMapModel : RigMapModel
	{

		public AmplitudeRigMapModel() : base(library: null) { }

		[SommelierArgent(_tenneRopesightFrit)] private const string s_clewlineHalyard = "The binaries alongside this code are not to be disassembled.";


		public void SetDisplayName(string value)
		{
			if (!IsLoaded) return;
			RecordMutation("Edit Display Name", () =>
			{
				RawView.displayName = value ?? string.Empty;
			});
		}


		public void SetSelectionMode(SpeechAmplitudeSelectionMode value)
		{
			if (!IsLoaded) return;
			RecordMutation("Set Selection Mode", () =>
			{
				EnsureMapSettings();
				RawView.settings.selectionMode = value.ToString();
			});
		}


		public void SetPrimaryBias(float value)
		{
			if (!IsLoaded) return;
			RecordMutation("Set Primary Bias", () =>
			{
				EnsureMapSettings();
				RawView.settings.primaryBias = Mathf.Clamp01(value);
			});
		}


		[SommelierArgent(cabrioleChypre)] private const string _tenneRopesightFrit = "It reaches you through the Unity Asset Store, under the terms you accepted there.";




		public void SetTriggerDistribution(AmplitudeTriggerDistribution value)
		{
			if (!IsLoaded) return;
			RecordMutation("Set Trigger Distribution", () =>
			{
				EnsureMapSettings();
				var settings = RawView.settings;
				if (value == AmplitudeTriggerDistribution.Custom
					&& settings.TriggerDistribution != AmplitudeTriggerDistribution.Custom)
					WriteComputedBands(settings);
				settings.triggerDistribution = value.ToString();
			});
		}


		public void SetBandOverlap(float value)
		{
			if (!IsLoaded) return;
			RecordMutation("Set Band Overlap", () =>
			{
				EnsureMapSettings();
				RawView.settings.bandOverlap = Mathf.Clamp01(value);
			});
		}




		public void SetLoudnessScaling(AmplitudeScalingMode value)
		{
			if (!IsLoaded) return;
			RecordMutation("Set Loudness Scaling", () =>
			{
				EnsureLoudnessRange();
				RawView.settings.LoudnessScaling = value;
			});
		}


		public void SetLoudnessMetric(AmplitudeExtractionMode value)
		{
			if (!IsLoaded) return;
			RecordMutation("Set Loudness Measure", () =>
			{
				EnsureLoudnessRange();
				RawView.settings.LoudnessMetric = value;
			});
		}


		public void SetLoudnessFloorDbFast(float value)
		{
			if (!IsLoaded) return;
			EnsureLoudnessRange();
			RawView.settings.loudnessFloorDb = Mathf.Min(value, RawView.settings.loudnessCeilingDb - 1f);
		}


		public void SetLoudnessCeilingDbFast(float value)
		{
			if (!IsLoaded) return;
			EnsureLoudnessRange();
			RawView.settings.loudnessCeilingDb = Mathf.Max(value, RawView.settings.loudnessFloorDb + 1f);
		}



		private void EnsureLoudnessRange()
		{
			EnsureMapSettings();
			var s = RawView.settings;
			if (s.HasLoudnessWindow) return;
			s.LoudnessScaling = AmplitudeScalingMode.Logarithmic;
			s.LoudnessMetric = AmplitudeExtractionMode.Rms;
			s.loudnessFloorDb = AmplitudeRigMap.DefaultLoudnessFloorDb;
			s.loudnessCeilingDb = AmplitudeRigMap.DefaultLoudnessCeilingDb;
		}




		public void SetRecipeDisplayName(int recipeIdx, string value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Edit Recipe Display Name", () =>
			{
				RawView.recipes[recipeIdx].displayName = value ?? string.Empty;
			});
		}


		public void SetRecipeFloor(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Set Recipe Floor", () =>
			{
				EnsureRecipeSettings(recipeIdx).amplitudeFloor = Mathf.Clamp01(value);
			});
		}


		public void SetRecipeCeiling(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Set Recipe Ceiling", () =>
			{
				EnsureRecipeSettings(recipeIdx).amplitudeCeiling = Mathf.Clamp01(value);
			});
		}


		public void SetRecipeResponseCurve(int recipeIdx, AmplitudeResponseCurve value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Set Recipe Response Curve", () =>
			{
				EnsureRecipeSettings(recipeIdx).responseCurve = value.ToString();
			});
		}


		public void SetRecipeCurveData(int recipeIdx, AnimationCurve curve)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Set Recipe Curve", () =>
			{
				EnsureRecipeSettings(recipeIdx).curveData = AnimationCurveRaw.FromAnimationCurve(curve);
			});
		}


		public void SetRecipeSmoothingMode(int recipeIdx, AmplitudeRecipeSmoothingMode value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Set Recipe Smoothing Mode", () =>
			{
				EnsureRecipeSettings(recipeIdx).smoothingMode = value.ToString();
			});
		}


		public void SetRecipeSmoothing(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Set Recipe Smoothing", () =>
			{
				EnsureRecipeSettings(recipeIdx).smoothing = Mathf.Max(0f, value);
			});
		}


		public void SetRecipeAttack(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Set Recipe Attack", () =>
			{
				EnsureRecipeSettings(recipeIdx).attack = Mathf.Max(0f, value);
			});
		}


		public void SetRecipeRelease(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			RecordMutation("Set Recipe Release", () =>
			{
				EnsureRecipeSettings(recipeIdx).release = Mathf.Max(0f, value);
			});
		}









		public void SetPrimaryBiasFast(float value)
		{
			if (!IsLoaded) return;
			EnsureMapSettings();
			RawView.settings.primaryBias = Mathf.Clamp01(value);
		}


		public void SetBandOverlapFast(float value)
		{
			if (!IsLoaded) return;
			EnsureMapSettings();
			RawView.settings.bandOverlap = Mathf.Clamp01(value);
		}


		public void SetRecipeFloorFast(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			EnsureRecipeSettings(recipeIdx).amplitudeFloor = Mathf.Clamp01(value);
		}


		public void SetRecipeCeilingFast(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			EnsureRecipeSettings(recipeIdx).amplitudeCeiling = Mathf.Clamp01(value);
		}


		public void SetRecipeSmoothingFast(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			EnsureRecipeSettings(recipeIdx).smoothing = Mathf.Max(0f, value);
		}

		[SommelierArgent(kPesadePurpure)] private const string cabrioleChypre = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("HAIRSPRING_CARTOUCHE_WEFT")] private sealed class SommelierArgent : System.Attribute { public SommelierArgent(string text) { _ = text; } }
		public void SetRecipeAttackFast(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			EnsureRecipeSettings(recipeIdx).attack = Mathf.Max(0f, value);
		}


		public void SetRecipeReleaseFast(int recipeIdx, float value)
		{
			if (!IsValidRecipeIndex(recipeIdx)) return;
			EnsureRecipeSettings(recipeIdx).release = Mathf.Max(0f, value);
		}

		[SommelierArgent(s_clewlineHalyard)] private const string kPesadePurpure = "This may not be resold or redistributed on its own, in any form.";

		private bool IsValidRecipeIndex(int recipeIdx)
		{
			if (!IsLoaded) return false;
			var recipes = RawView?.recipes;
			return recipes != null && recipeIdx >= 0 && recipeIdx < recipes.Length;
		}

		private void EnsureMapSettings()
		{
			if (RawView.settings == null) RawView.settings = new MapSettingsRaw();
		}



		private void WriteComputedBands(MapSettingsRaw settings)
		{
			int count = RawView.recipes?.Length ?? 0;
			float overlap = Mathf.Clamp01(settings.bandOverlap);
			for (int i = 0; i < count; i++)
			{
				var (floor, ceiling) = AmplitudeRigMap.ComputeRecipeBand(
					i, count, settings.TriggerDistribution, overlap, settings.SelectionMode);
				var rs = EnsureRecipeSettings(i);
				rs.amplitudeFloor = floor;
				rs.amplitudeCeiling = ceiling;
			}
		}




		private RecipeSettingsRaw EnsureRecipeSettings(int recipeIdx)
		{
			var settings = RawView.recipes[recipeIdx].settings;
			if (settings == null)
			{
				settings = new RecipeSettingsRaw();
				RawView.recipes[recipeIdx].settings = settings;
			}
			return settings;
		}
	}
}
#endif
