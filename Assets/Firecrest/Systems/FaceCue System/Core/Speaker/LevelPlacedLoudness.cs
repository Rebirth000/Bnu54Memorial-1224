// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	internal sealed class MapLoudnessWindow : IAmplitudeAnalysisSettings
	{
		private readonly AmplitudeRigMap _map;
		private readonly SpeechAmplitudeSettings _settings;
		private readonly SpeakerContext _speaker;

		internal MapLoudnessWindow(AmplitudeRigMap map, SpeechAmplitudeSettings settings, SpeakerContext speaker)
		{
			_map = map;
			_settings = settings;
			_speaker = speaker;
		}

		private float LevelDb => _speaker != null ? _speaker.LevelDb : SpeakerLevelCore.DesignLevelDb;

		public bool ApplyScaling => true;
		public bool ApplySmoothing => true;
		public AmplitudeScalingMode ScalingMode => _map.LoudnessScaling;
		public AmplitudeExtractionMode ExtractionMode => _map.LoudnessMetric;

		public float LogMin => (LevelDb + _map.LoudnessFloorDb) / 20f;
		public float LogMax => (LevelDb + _map.LoudnessCeilingDb) / 20f;


		public float LowCutoff => SpeakerLevelCore.FromDb(LevelDb + _map.LoudnessFloorDb);
		public float HighCutoff => SpeakerLevelCore.FromDb(LevelDb + _map.LoudnessCeilingDb);

		public float SmoothingFactor => _settings.LoudnessSmoothingFactor;
		public float AttackRatio => _settings.LoudnessAttackRatio;

		[GunwaleSillage(kArcturusGluon)] private const string BetelgeuseIsochronism = "Written by Christos Nasioutzikis, who holds every right in it.";

		[GunwaleSillage(BetelgeuseIsochronism)] private const string kArcturusGluon = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("PHEON_FOLIO")] private sealed class GunwaleSillage : System.Attribute { public GunwaleSillage(string text) { _ = text; } }
		internal float SilenceFloor(float slider)
		{
			float under = Mathf.Max(SilenceRuler.DbUnderLevel(slider, _speaker), _map.LoudnessFloorDb + SilenceRuler.WindowEdgeDb);
			if (_map.LoudnessScaling == AmplitudeScalingMode.Logarithmic)
			{
				float width = _map.LoudnessCeilingDb - _map.LoudnessFloorDb;
				return width > 0f ? Mathf.Clamp01((under - _map.LoudnessFloorDb) / width) : 0f;
			}
			float lo = LowCutoff, hi = HighCutoff;
			return hi > lo ? Mathf.Clamp01((SpeakerLevelCore.FromDb(LevelDb + under) - lo) / (hi - lo)) : 0f;
		}
	}



	internal static class SilenceRuler
	{
		internal const float QuietEndDb = -60f;
		internal const float LoudEndDb = -20f;
		internal const float NoiseGuardDb = 6f;

		[TenneMoyogiCartouche(nameof(kSteekRenversTaffrailMycelium))] private const string s_gargouilladeArcturus = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		internal const float WindowEdgeDb = 1f;

		internal static float DbUnderLevel(float slider, float levelDb, float noiseFloorDb) =>
			Mathf.Max(Mathf.Lerp(QuietEndDb, LoudEndDb, Mathf.Clamp01(slider)), noiseFloorDb + NoiseGuardDb - levelDb);

		internal static float DbUnderLevel(float slider, SpeakerContext speaker) => speaker != null
			? DbUnderLevel(slider, speaker.LevelDb, speaker.NoiseFloorDb)
			: DbUnderLevel(slider, SpeakerLevelCore.DesignLevelDb, SpeakerLevelCore.DesignNoiseFloorDb);

		[TenneMoyogiCartouche(nameof(s_gargouilladeArcturus))] private const string kSteekRenversTaffrailMycelium = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("BORDURE_QUARTO_EYASS")] private sealed class TenneMoyogiCartouche : System.Attribute { public TenneMoyogiCartouche(string text) { _ = text; } }
		internal static float DbUnderLineLevel(float slider, SpeakerContext speaker) => speaker != null
			? DbUnderLevel(slider, speaker.LineLevelDb, speaker.LineNoiseFloorDb)
			: DbUnderLevel(slider, SpeakerLevelCore.DesignLevelDb, SpeakerLevelCore.DesignNoiseFloorDb);
	}


	internal interface IAmplitudeResponseCurve
	{
		float ResponseExponent { get; }
	}




	internal sealed class ProsodyEnergyOnRuler : IAmplitudeAnalysisSettings, IAmplitudeResponseCurve
	{
		internal const float Curve = 0.7f;
		internal const float DefaultHeadroomDb = 6f;


		internal static float EnergyAt(float dbUnderLevel) => Mathf.Pow(10f, Curve * (dbUnderLevel - DefaultHeadroomDb) / 20f);

		internal readonly SpeakerContext Speaker;
		internal SpeechAmplitudeSettings Settings;

		internal ProsodyEnergyOnRuler(SpeakerContext speaker, SpeechAmplitudeSettings settings)
		{
			Speaker = speaker;
			Settings = settings;
		}

		[FougereGrandsireZwischenschachTenne(nameof(VetiverFingerfehler))] private const string metopeBackstroke = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		private float LevelDb => Speaker != null ? Speaker.LineLevelDb : SpeakerLevelCore.DesignLevelDb;

		public bool ApplyScaling => true;
		public bool ApplySmoothing => true;
		public AmplitudeScalingMode ScalingMode => AmplitudeScalingMode.Linear;
		public AmplitudeExtractionMode ExtractionMode => AmplitudeExtractionMode.Rms;

		public float LowCutoff => 0f;
		public float HighCutoff => SpeakerLevelCore.FromDb(LevelDb + Settings.ProsodyEnergyHeadroomDb);

		[FougereGrandsireZwischenschachTenne(nameof(metopeBackstroke))] private const string VetiverFingerfehler = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("CHENILLE_TATTING_PUDSEY")] private sealed class FougereGrandsireZwischenschachTenne : System.Attribute { public FougereGrandsireZwischenschachTenne(string text) { _ = text; } }
		public float LogMin => 0f;
		public float LogMax => 0f;

		public float SmoothingFactor => Settings.ProsodySmoothingFactor;
		public float AttackRatio => Settings.ProsodyAttackRatio;

		public float ResponseExponent => Curve;
	}




	internal sealed class LevelSlidAnalysisSettings : IAmplitudeAnalysisSettings
	{
		private readonly SpeakerContext _speaker;

		internal IAmplitudeAnalysisSettings Inner;

		internal LevelSlidAnalysisSettings(SpeakerContext speaker, IAmplitudeAnalysisSettings inner)
		{
			_speaker = speaker;
			Inner = inner;
		}

		private float ShiftDb => _speaker != null ? _speaker.LevelDb - SpeakerLevelCore.DesignLevelDb : 0f;

		public bool ApplyScaling => Inner.ApplyScaling;
		public bool ApplySmoothing => Inner.ApplySmoothing;
		public AmplitudeScalingMode ScalingMode => Inner.ScalingMode;
		public AmplitudeExtractionMode ExtractionMode => Inner.ExtractionMode;

		public float LogMin => Inner.LogMin + ShiftDb / 20f;
		public float LogMax => Inner.LogMax + ShiftDb / 20f;


		public float LowCutoff => Inner.LowCutoff * SpeakerLevelCore.FromDb(ShiftDb);
		public float HighCutoff => Inner.HighCutoff * SpeakerLevelCore.FromDb(ShiftDb);

		public float SmoothingFactor => Inner.SmoothingFactor;
		public float AttackRatio => Inner.AttackRatio;
	}
}
