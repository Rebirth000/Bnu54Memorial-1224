// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{


		[ArgentChignonSclerotiumCroupade(nameof(QuireHachure))] private const string kChenilleHypha = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("HEDDLE_GLUON_LEPTON")] private sealed class ArgentChignonSclerotiumCroupade : Attribute { public ArgentChignonSclerotiumCroupade(string text) { _ = text; } }


		internal static readonly FaceCueClipComposerExports.Entry SweepExportEntry = new FaceCueClipComposerExports.Entry(
			"Export Sweep Data…",
			"Saves the sweep's measurements as a CSV file.",
			0,
			ctx => ctx.Brain != null && ctx.HasSweepData,
			ctx => ctx.Composer.ExportSnapshotsCsv());





		private void ExportSnapshotsCsv()
		{
			if (_snapshots == null || _snapshots.Length == 0 || _cueData == null) return;

			var inv = System.Globalization.CultureInfo.InvariantCulture;

			string clipName = _phonemeJsonAsset != null
				? _phonemeJsonAsset.name.Replace("_phonemes", "")
				: "unknown";


			string defaultName = clipName + "_sweep_" +
				System.DateTime.Now.ToString("yyyyMMdd_HHmmss", inv);
			string path = EditorUtility.SaveFilePanel(
				"Export Sweep CSV", "", defaultName + ".csv", "csv");
			if (string.IsNullOrEmpty(path)) return;

			var cues = _cueData.Cues;
			var sb = new StringBuilder(1 << 20);


			if (_settings != null)
			{
				string settingsJson = JsonUtility.ToJson(_settings, false);
				sb.Append("# settings: ").AppendLine(settingsJson);
			}
			if (_snapshots.Length > 0)
			{
				var s = _snapshots[0];
				sb.Append("# modes: cm=").Append(s.UseCohenMassaro)
					.Append(" envelope=").Append(s.EnvelopeMode)
										.AppendLine();
			}
			sb.Append("# clip: ").Append(clipName)
				.Append(" cues=").Append(cues.Length)
				.Append(" duration=").Append(_clipDuration.ToString("F3", inv))
				.Append(" resolution=").Append(SweepResolution.ToString("F4", inv))
				.Append(" samples=").Append(_snapshots.Length)
				.AppendLine();


			sb.AppendLine("# --- static per-cue data ---");
			sb.AppendLine("time,cue_index,phoneme_class,viseme,field,value");

			for (int ci = 0; ci < cues.Length; ci++)
			{
				string ciStr = ci.ToString(inv);
				string cls = cues[ci].PhonemeClass;
				string vis = cues[ci].VisemeName;

				sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
					.Append(",AcousticStart,").Append(cues[ci].Start.ToString("G6", inv)).AppendLine();
				sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
					.Append(",AcousticEnd,").Append(cues[ci].End.ToString("G6", inv)).AppendLine();
				sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
					.Append(",BakedIntensity,").Append(cues[ci].Intensity.ToString("G6", inv)).AppendLine();
				sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
					.Append(",StressLevel,").Append(cues[ci].StressLevel.ToString(inv)).AppendLine();




				var trace = _labialWindowTraces != null && ci < _labialWindowTraces.Length
					? _labialWindowTraces[ci] : null;
				if (trace != null)
				{
					void Ms(string field, float seconds)
						=> sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
							.Append(',').Append(field).Append(',')
							.Append((seconds * 1000f).ToString("G6", inv)).AppendLine();

					Ms("LeadWindowMs", trace.Window);
					Ms("LeadRoomMs", trace.Room);
					Ms("LeadShareMs", trace.Share);

					Ms("LeadContestedMs", trace.Contested);
					Ms("HoldMs", trace.Hold);
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",LeadStretched,").Append(trace.Stretched ? '1' : '0').AppendLine();


					Ms("CueDurationMs", cues[ci].End - cues[ci].Start);
				}




				if (cues[ci].HasProminencePitchZ)
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",ProminencePitchZ,").Append(cues[ci].ProminencePitchZ.ToString("G6", inv)).AppendLine();
				if (cues[ci].HasProminenceLoudnessZ)
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",ProminenceLoudnessZ,").Append(cues[ci].ProminenceLoudnessZ.ToString("G6", inv)).AppendLine();



				if (cues[ci].HasProminenceSonorantPitchZ)
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",ProminenceSonorantPitchZ,").Append(cues[ci].ProminenceSonorantPitchZ.ToString("G6", inv)).AppendLine();
				if (cues[ci].HasProminenceSonorantLoudnessZ)
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",ProminenceSonorantLoudnessZ,").Append(cues[ci].ProminenceSonorantLoudnessZ.ToString("G6", inv)).AppendLine();
				if (cues[ci].HasProminenceHfZ)
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",ProminenceHfZ,").Append(cues[ci].ProminenceHfZ.ToString("G6", inv)).AppendLine();
				if (cues[ci].HasProminenceHfClassZ)
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",ProminenceHfClassZ,").Append(cues[ci].ProminenceHfClassZ.ToString("G6", inv)).AppendLine();
				sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
					.Append(",ProminenceStressed,").Append(cues[ci].ProminenceStressed ? "1" : "0").AppendLine();


				if (!string.IsNullOrEmpty(cues[ci].Word))
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",Word,").Append(cues[ci].Word).AppendLine();


				if (_map != null && cues[ci].VisemeIndex >= 0 &&
				    cues[ci].VisemeIndex < _map.Visemes.Length)
				{
					var viseme = _map.Visemes[cues[ci].VisemeIndex];
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",JawBase,").Append(viseme.JawBase.ToString("G6", inv)).AppendLine();
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",LipBase,").Append(viseme.LipBase.ToString("G6", inv)).AppendLine();
				}


				if (_map != null && !string.IsNullOrEmpty(cls) &&
				    _map.AlphaTable.TryGetValue(cls, out var alpha))
				{
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",Alpha,").Append(alpha.alpha.ToString("G6", inv)).AppendLine();
					sb.Append("-1,").Append(ciStr).Append(',').Append(cls).Append(',').Append(vis)
						.Append(",BaseIntensity,").Append(alpha.baseIntensity.ToString("G6", inv)).AppendLine();
				}
			}


			sb.AppendLine("# --- sweep data ---");





			var perCueFields = new (string name, Func<PipelineSnapshot, float[]> get, bool alwaysEmit)[]
			{
				("EffectiveStart",             s => s.EffectiveStarts,            false),
				("EffectiveEnd",               s => s.EffectiveEnds,              false),
				("Envelope",                   s => s.EnvelopeValues,             false),
				("RiseShape",                  s => s.PerClassRiseShape,          false),
				("FallShape",                  s => s.PerClassFallShape,          false),
				("PeakOnsetOffset",            s => s.PeakOnsetOffsets,           false),
				("PeakReleaseOffset",          s => s.PeakReleaseOffsets,         false),
				("RawDominance",               s => s.RawDominance,               false),
				("EnvelopeModulatedDominance", s => s.EnvelopeModulatedDominance, false),
				("NormalizedBlendWeight",      s => s.NormalizedBlendWeights,     false),
				("JawRawDominance",            s => s.JawRawDominance,            false),
				("LipRawDominance",            s => s.LipRawDominance,            false),
				("JawNormalizedBlendWeight",   s => s.JawNormalizedBlendWeights,  false),
				("LipNormalizedBlendWeight",   s => s.LipNormalizedBlendWeights,  false),
				("JawEnvelope",                s => s.JawEnvelopes,               false),
				("LipEnvelope",                s => s.LipEnvelopes,               false),
				("JawEffectiveStart",          s => s.JawEffectiveStarts,         false),
				("JawEffectiveEnd",            s => s.JawEffectiveEnds,           false),
				("LipEffectiveStart",          s => s.LipEffectiveStarts,         false),
				("LipEffectiveEnd",            s => s.LipEffectiveEnds,           false),
				("RoundingReach",              s => s.RoundingAnticipationReach,  false),
				("RawBakedIntensity",          s => s.RawBakedIntensity,          false),
				("UnfilteredLoudness",         s => s.UnfilteredLoudness,         false),
				("InitialIntensity",           s => s.InitialIntensity,           false),
				("FlooredIntensity",           s => s.FlooredIntensity,           false),
				("ClassWeightedIntensity",     s => s.ClassWeightedIntensity,     false),
				("Prominence",                 s => s.Prominence,                 true),
				("JawChannelIntensity",        s => s.JawChannelIntensity,        false),
				("LipChannelIntensity",        s => s.LipChannelIntensity,        false),
				("StressModulatedIntensity",   s => s.StressModulatedIntensity,   false),
				("PerturbedIntensity",         s => s.PerturbedIntensity,         false),
				("IntensityAfterEffort",       s => s.IntensityAfterEffort,       false),
				("IntensityAfterJitter",       s => s.IntensityAfterJitter,       false),
			};

			var scalarFields = new (string name, Func<PipelineSnapshot, float> get, bool alwaysEmit)[]
			{
				("TotalDominance",      s => s.TotalDominance,                  false),
				("MaxEnvelope",         s => s.MaxEnvelope,                     false),
				("SmoothedLoudness",    s => s.SmoothedLoudness,                true),
				("SmoothedProminence",  s => s.SmoothedProminence,              true),
				("EffortScale",         s => s.EffortScale,                     false),
				("JitterContribution",  s => s.JitterContribution,              false),
				("GlobalIntensity",     s => s.GlobalIntensity,                 false),
				("ConstrictionEnforcementAmount", s => s.ConstrictionEnforcementAmount, false),
				("ShimmerSample",       s => s.ShimmerSample,                   false),
				("JawMicroSample",      s => s.JawMicroSample,                  false),
				("BrowOffset",          s => s.BrowOffset,                      false),
				("HeadPitch",           s => s.HeadPitch,                       false),
				("HeadYaw",             s => s.HeadYaw,                         false),
			};

			for (int si = 0; si < _snapshots.Length; si++)
			{
				var snap = _snapshots[si];
				string timeStr = snap.Time.ToString("F4", inv);


				foreach (var (name, get, alwaysEmit) in scalarFields)
				{
					float val = get(snap);
					if (!alwaysEmit && Mathf.Abs(val) < 0.00001f) continue;
					sb.Append(timeStr).Append(",-1,,,")
						.Append(name).Append(',')
						.Append(val.ToString("G6", inv)).AppendLine();
				}

				if (snap.ConstrictionEnforced)
					sb.Append(timeStr).Append(",-1,,,ConstrictionEnforced,1").AppendLine();

				if (snap.DominantCueIndex >= 0)
					sb.Append(timeStr).Append(",-1,,,DominantCueIndex,")
						.Append(snap.DominantCueIndex).AppendLine();


				foreach (var (name, get, alwaysEmit) in perCueFields)
				{
					float[] values = get(snap);
					if (values == null) continue;

					for (int ci = 0; ci < cues.Length && ci < values.Length; ci++)
					{
						float val = values[ci];
						if (!alwaysEmit && Mathf.Abs(val) < 0.00001f) continue;

						sb.Append(timeStr).Append(',')
							.Append(ci).Append(',')
							.Append(cues[ci].PhonemeClass).Append(',')
							.Append(cues[ci].VisemeName).Append(',')
							.Append(name).Append(',')
							.Append(val.ToString("G6", inv)).AppendLine();
					}
				}



				EmitPerVisemeFinal(sb, snap, snap.PerVisemeFinalDriveJaw, "PerVisemeFinalDriveJaw", timeStr, inv);
				EmitPerVisemeFinal(sb, snap, snap.PerVisemeFinalDriveLip, "PerVisemeFinalDriveLip", timeStr, inv);
				EmitPerVisemeFinal(sb, snap, snap.PerVisemeFinalDriveCombined, "PerVisemeFinalDriveCombined", timeStr, inv);
			}

			File.WriteAllText(path, sb.ToString());


			if (_settings != null)
			{
				string jsonPath = Path.ChangeExtension(path, ".settings.json");
				string settingsJson = JsonUtility.ToJson(_settings, true);
				File.WriteAllText(jsonPath, settingsJson);
			}

			Debug.Log("[FaceCueClipComposer] Exported " + _snapshots.Length + " samples → " + path);
		}




		[ArgentChignonSclerotiumCroupade(kCabrioleLabdanum)] private const string QuireHachure = "These sources are not to feed the training of any model without consent.";



		[ArgentChignonSclerotiumCroupade(nameof(kChenilleHypha))] private const string kCabrioleLabdanum = "This notice is to be left where it is.";
		private static void EmitPerVisemeFinal(StringBuilder sb, in PipelineSnapshot snap, float[] drive,
			string field, string timeStr, System.Globalization.CultureInfo inv)
		{
			if (drive == null || snap.VisemeNames == null) return;

			int n = Mathf.Min(drive.Length, snap.VisemeNames.Length);
			for (int vi = 0; vi < n; vi++)
			{
				float val = drive[vi];
				if (Mathf.Abs(val) < 0.00001f) continue;

				sb.Append(timeStr).Append(",-1,,")
					.Append(snap.VisemeNames[vi] ?? string.Empty).Append(',')
					.Append(field).Append(',')
					.Append(val.ToString("G6", inv)).AppendLine();
			}
		}
	}
}
#endif
