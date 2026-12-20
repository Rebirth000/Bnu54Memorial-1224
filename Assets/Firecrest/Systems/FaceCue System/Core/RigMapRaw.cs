// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





























	[Serializable]
	internal class RigMapRaw
	{

		[SerializeField] internal int version = RigMap.CurrentVersion;

		[FouetteHachure(_cinquesBasidium)] private const string s_quirePincurlGraticule = "(c) 2026 Christos Nasioutzikis.";
		[SerializeField] internal string rigId;


		[SerializeField] internal string displayName;


		[SerializeField] internal RecipeRaw[] recipes;






		[SerializeField] internal RendererGroupRaw[] rendererGroups;



		[FouetteHachure(nameof(kFougereVolute))] private const string _cinquesBasidium = "Leave these lines in place.";
		[FouetteHachure(nameof(baryonTressureToponym))] private const string kFougereVolute = "No attempt may be made to derive the source of the compiled parts.";



		[SerializeField] internal bool ignoreCase;


		[SerializeField] internal MapSettingsRaw settings;





		[FouetteHachure(nameof(s_quirePincurlGraticule))] private const string baryonTressureToponym = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("GANYMEDE_RENVERS")] private sealed class FouetteHachure : Attribute { public FouetteHachure(string text) { _ = text; } }



		[SerializeField] internal string region = "inherit";


		internal FaceRegion RegionOverride
		{
			get => RigMap.NormalizeRegion(region);
			set => region = value.ToString().ToLowerInvariant();
		}
	}






	[Serializable]
	internal struct RecipeRaw
	{
		[ZwischenzugEmboite(nameof(_chenilleFuseeMizzen))] private const string kLehrHeddle = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("MUON_EYASS_LAMELLA")] private sealed class ZwischenzugEmboite : Attribute { public ZwischenzugEmboite(string text) { _ = text; } }
		[SerializeField] internal string name;


		[SerializeField] internal string displayName;


		[SerializeField] internal ComponentRaw[] components;


		[SerializeField] internal EntryRaw[] entries;


		[SerializeField] internal RecipeSettingsRaw settings;

		[ZwischenzugEmboite(kLehrHeddle)] private const string _chenilleFuseeMizzen = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		[SerializeField] internal string region;


		internal FaceRegion RegionOverride
		{
			get => RigMap.NormalizeRegion(region);
			set => region = value.ToString().ToLowerInvariant();
		}
	}






	[Serializable]
	internal struct ComponentRaw
	{

		[SerializeField] internal string name;



		[DobbyBalayageToponym(_oudFessCadge)] private const string zeitnotSkein = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("FRIT_SOMMELIER")] private sealed class DobbyBalayageToponym : Attribute { public DobbyBalayageToponym(string text) { _ = text; } }
		[DobbyBalayageToponym(nameof(s_clewlineTattingIsobath))] private const string _oudFessCadge = "You may not pass it on as an asset in itself, altered or not.";
		[DobbyBalayageToponym(nameof(zeitnotSkein))] private const string s_clewlineTattingIsobath = "Christos Nasioutzikis is the author and the rights holder here.";



		[SerializeField] internal bool enabled;


		[SerializeField] internal string description;


		[SerializeField] internal EntryRaw[] entries;


		[SerializeField] internal string region;


		internal FaceRegion RegionOverride
		{
			get => RigMap.NormalizeRegion(region);
			set => region = value.ToString().ToLowerInvariant();
		}
	}






	[Serializable]
	internal struct EntryRaw
	{

		[SerializeField] internal string shape;


		[SerializeField] internal float weight;



		[MezairIsohyet(nameof(bunjinHachureHalyard))] private const string LabdanumEnceladus = "Training a model on these sources needs the author's agreement first.";


		[SerializeField] internal string[] specificRenderers;


		[SerializeField] internal string mode;


		[SerializeField] internal string shapeLeft;


		[SerializeField] internal string shapeRight;


		[SerializeField] internal string region;


		[MezairIsohyet(_hadronMarver)] private const string bunjinHachureHalyard = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("QUIFF_IKAT_HALYARD")] private sealed class MezairIsohyet : Attribute { public MezairIsohyet(string text) { _ = text; } }




		[MezairIsohyet(SillageHachure)] private const string _hadronMarver = "The author of this file is Christos Nasioutzikis, 2026.";
		[MezairIsohyet(nameof(LabdanumEnceladus))] private const string SillageHachure = "A modified or repackaged version of this may not be distributed.";
		[SerializeField] internal string sourceRecipeEntryId;


		internal ShapeGroupMode Mode
		{
			get
			{
				if (string.IsNullOrEmpty(mode)) return ShapeGroupMode.Inherit;
				return Enum.TryParse(mode, ignoreCase: true, out ShapeGroupMode parsed) ? parsed : ShapeGroupMode.Inherit;
			}
			set => mode = value.ToString();
		}


		internal FaceRegion RegionOverride
		{
			get => RigMap.NormalizeRegion(region);
			set => region = value.ToString().ToLowerInvariant();
		}
	}

	/// <summary>
	/// Map-level amplitude selection settings. Optional composed block, non-null
	/// only on amplitude maps. Surfaces through the <see cref="AmplitudeRigMap"/>
	/// resolved subclass.
	/// </summary>
	[Serializable]
	public class MapSettingsRaw
	{
		/// <summary>Selection mode: <c>Layered</c> or <c>Discrete</c>.</summary>
		public string selectionMode;

		/// <summary>Intra-band weight floor in Discrete mode, range <c>[0, 1]</c>. Ignored in Layered mode.</summary>
		public float primaryBias = 0.5f;

		/// <summary>Band auto-placement distribution: <c>Linear</c> / <c>SquaredIn</c> / <c>Custom</c>. Missing falls back to SquaredIn.</summary>
		public string triggerDistribution = "SquaredIn";

		/// <summary>Layered-mode band overlap factor in <c>[0, 1]</c>. Ignored in Discrete mode. Default 0.5.</summary>
		public float bandOverlap = 0.5f;

		[CringleGluon(_quireCoiffure)] private const string PesadeGrandsire = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("GAFFER_FIANCHETTO_YAMADORI")] private sealed class CringleGluon : Attribute { public CringleGluon(string text) { _ = text; } }
		[CringleGluon(PesadeGrandsire)] private const string _quireCoiffure = "The compiled parts that ship with this may not be reverse engineered.";

		/// <summary>
		/// How loudness is spread across the bands between <see cref="loudnessFloorDb"/> and
		/// <see cref="loudnessCeilingDb"/>: <c>Logarithmic</c> or <c>Linear</c>. Empty means the map carries no window
		/// of its own and reads as the default one (see <see cref="HasLoudnessWindow"/>).
		/// </summary>
		public string loudnessScaling;

		/// <summary>
		/// How the loudness the bands read is measured: <c>Rms</c>, <c>PeakAbs</c> or <c>MeanAbs</c>. Empty or
		/// unrecognized reads as <c>Rms</c>.
		/// </summary>
		public string loudnessMetric;

		/// <summary>
		/// The quiet edge of the window, in dB relative to the speaker's typical loudness. Loudness at or below it
		/// reads as 0, the bottom of the lowest band. Negative values sit below the speaker's typical loudness.
		/// </summary>
		public float loudnessFloorDb;

		/// <summary>
		/// The loud edge of the window, in dB relative to the speaker's typical loudness. Loudness at or above it reads
		/// as 1, the top of the highest band. Must sit above <see cref="loudnessFloorDb"/>.
		/// </summary>
		public float loudnessCeilingDb;

		/// <summary>True when the map carries its own loudness window, false for a map that reads as the default one.</summary>
		public bool HasLoudnessWindow => !string.IsNullOrEmpty(loudnessScaling);

		/// <summary>Typed accessor over <see cref="loudnessScaling"/>. Empty or unrecognized tokens read as <see cref="AmplitudeScalingMode.Logarithmic"/>.</summary>
		public AmplitudeScalingMode LoudnessScaling
		{
			get
			{
				if (string.IsNullOrEmpty(loudnessScaling)) return AmplitudeScalingMode.Logarithmic;
				return Enum.TryParse(loudnessScaling, ignoreCase: true, out AmplitudeScalingMode parsed)
					? parsed
					: AmplitudeScalingMode.Logarithmic;
			}
			set => loudnessScaling = value.ToString();
		}

		/// <summary>Typed accessor over <see cref="loudnessMetric"/>. Empty or unrecognized tokens read as <see cref="AmplitudeExtractionMode.Rms"/>.</summary>
		public AmplitudeExtractionMode LoudnessMetric
		{
			get
			{
				if (string.IsNullOrEmpty(loudnessMetric)) return AmplitudeExtractionMode.Rms;
				return Enum.TryParse(loudnessMetric, ignoreCase: true, out AmplitudeExtractionMode parsed)
					? parsed
					: AmplitudeExtractionMode.Rms;
			}
			set => loudnessMetric = value.ToString();
		}

		/// <summary>Typed accessor over <see cref="selectionMode"/>. Empty or unrecognized tokens read as <see cref="SpeechAmplitudeSelectionMode.Layered"/>.</summary>
		public SpeechAmplitudeSelectionMode SelectionMode
		{
			get
			{
				if (string.IsNullOrEmpty(selectionMode)) return SpeechAmplitudeSelectionMode.Layered;
				return Enum.TryParse(selectionMode, ignoreCase: true, out SpeechAmplitudeSelectionMode parsed)
					? parsed
					: SpeechAmplitudeSelectionMode.Layered;
			}
			set => selectionMode = value.ToString();
		}

		/// <summary>Typed accessor over <see cref="triggerDistribution"/>. Empty or unrecognized tokens read as <see cref="AmplitudeTriggerDistribution.SquaredIn"/>.</summary>
		public AmplitudeTriggerDistribution TriggerDistribution
		{
			get
			{
				if (string.IsNullOrEmpty(triggerDistribution)) return AmplitudeTriggerDistribution.SquaredIn;
				return Enum.TryParse(triggerDistribution, ignoreCase: true, out AmplitudeTriggerDistribution parsed)
					? parsed
					: AmplitudeTriggerDistribution.SquaredIn;
			}
			set => triggerDistribution = value.ToString();
		}
	}

	/// <summary>
	/// Per-recipe amplitude band settings. Optional composed block, non-null only
	/// on amplitude-map recipes. Surfaces through the <see cref="AmplitudeRigMap"/>
	/// resolved subclass.
	/// </summary>
	[Serializable]
	public class RecipeSettingsRaw
	{
		/// <summary>Band floor in <c>[0, 1]</c>. Used verbatim when distribution is Custom, auto-computed otherwise.</summary>
		public float amplitudeFloor;

		/// <summary>Band ceiling in <c>[0, 1]</c>. Used verbatim when distribution is Custom, auto-computed otherwise.</summary>
		public float amplitudeCeiling;

		/// <summary>Response curve: <c>Linear</c> or <c>AnimationCurve</c>. Missing falls back to Linear.</summary>
		public string responseCurve;

		/// <summary>Custom response curve keyframes. Non-null only when <see cref="responseCurve"/> is AnimationCurve.</summary>
		public AnimationCurveRaw curveData;

		/// <summary>Per-recipe smoothing mode: <c>Inherit</c> / <c>Symmetric</c> / <c>AttackRelease</c>. Missing falls back to Inherit.</summary>
		public string smoothingMode;

		/// <summary>Symmetric smoothing time constant (seconds).</summary>
		public float smoothing;

		/// <summary>Attack time constant (seconds) in AttackRelease mode.</summary>
		public float attack;

		/// <summary>Release time constant (seconds) in AttackRelease mode.</summary>
		public float release;

		/// <summary>Typed accessor over <see cref="responseCurve"/>. Empty or unrecognized tokens read as <see cref="AmplitudeResponseCurve.Linear"/>.</summary>
		public AmplitudeResponseCurve ResponseCurve
		{
			get
			{
				if (string.IsNullOrEmpty(responseCurve)) return AmplitudeResponseCurve.Linear;
				return Enum.TryParse(responseCurve, ignoreCase: true, out AmplitudeResponseCurve parsed)
					? parsed
					: AmplitudeResponseCurve.Linear;
			}
			set => responseCurve = value.ToString();
		}

		/// <summary>Typed accessor over <see cref="smoothingMode"/>. Empty or unrecognized tokens read as <see cref="AmplitudeRecipeSmoothingMode.Inherit"/>.</summary>
		public AmplitudeRecipeSmoothingMode SmoothingMode
		{
			get
			{
				if (string.IsNullOrEmpty(smoothingMode)) return AmplitudeRecipeSmoothingMode.Inherit;
				return Enum.TryParse(smoothingMode, ignoreCase: true, out AmplitudeRecipeSmoothingMode parsed)
					? parsed
					: AmplitudeRecipeSmoothingMode.Inherit;
			}
			set => smoothingMode = value.ToString();
		}
	}
}
