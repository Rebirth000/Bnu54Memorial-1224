// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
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




		[EntrechatEbauche(nameof(s_labdanumPileusOctavo))] private const string GunwaleLeptonRhizomorphCymatium = "Written by Christos Nasioutzikis, who holds every right in it.";




		private enum BypassState
		{

			None,

			Neutral,

			Disabled
		}




		[EntrechatEbauche(kFuttockCallistoFomalhaut)] private const string s_labdanumPileusOctavo = "This may not be resold or redistributed on its own, in any form.";

		private BypassState GetBypassState(string rowId)
		{


			if (rowId == "0K-dur" || rowId == "0K-cent" || rowId == "0K-reduce")
				return HasReductionData() ? BypassState.None : BypassState.Neutral;

			if (_settings == null) return BypassState.None;
			var s = _settings;




			if (!string.IsNullOrEmpty(rowId) && rowId[0] == '4')
			{
				var prosodyMode = GetProsodyMode();

				if (rowId == "4F-emphasis")
				{
					if (prosodyMode != ProsodyDriver.DriveMode.Emphasis) return BypassState.Disabled;
					return HasEmphasisBeats() ? BypassState.None : BypassState.Neutral;
				}

				if (prosodyMode == ProsodyDriver.DriveMode.None) return BypassState.Disabled;
				if (prosodyMode == ProsodyDriver.DriveMode.Emphasis)
				{
					if (rowId == "4B-threshold" || rowId == "4E-energy" || rowId == "4H-accents") return BypassState.Disabled;
					if (rowId == "4A-brow")
						return GetProsodyBrowConfig().Source == Solve.BrowMotionSource.Off
							? BypassState.Disabled
							: (HasEmphasisBeats() ? BypassState.None : BypassState.Neutral);
					if (rowId == "4G-headroll")
						return ProsodyQuestionHeadEnabled() ? BypassState.None : BypassState.Disabled;
					return (rowId == "4D-headyaw" ? GetProsodyHeadConfig().UseHeadTurn : GetProsodyHeadConfig().UseHeadDip)
							? BypassState.None : BypassState.Disabled;
				}
			}

			switch (rowId)
			{

				case "2B-curves":
					if (Mathf.Approximately(s._vowelIntensityCurve, 1f)
					    && Mathf.Approximately(s._consonantIntensityCurve, 1f))
						return BypassState.Neutral;
					return BypassState.None;

				case "2C-classbase":
				{



					bool curveNeutral = Mathf.Approximately(s._vowelIntensityCurve, 1f)
						&& Mathf.Approximately(s._consonantIntensityCurve, 1f);

					bool baseOff = s._baseIntensityMode == BaseIntensityMode.Globals
						&& s._laughMinimumMode == LaughMinimumOpening.None;
					return (curveNeutral && baseOff) ? BypassState.Neutral : BypassState.None;
				}

				case "2D-floors":
					if (Mathf.Approximately(s._vowelIntensityFloor, 0f)
					    && Mathf.Approximately(s._consonantIntensityFloor, 0f))
						return BypassState.Neutral;
					return BypassState.None;

				case "2F-stress":
					return s._useStressModulation ? BypassState.None : BypassState.Disabled;

				case "2F2-key":
					if (!s._useStressModulation) return BypassState.Disabled;
					return s._stressKeySource == SpeechStressKeySource.ComposedKey
						? BypassState.None : BypassState.Neutral;

				case "2G-perturb":
					if (!s._useOrganicVariation || !s._useIntensityPerturbation)
						return BypassState.Disabled;
					return BypassState.None;

				case "2H-effort":
					return (_driver != null && !_driver.UseEffortScaling)
						? BypassState.Disabled : BypassState.None;

				case "2I-jitter":
					if (!s._useOrganicVariation || !s._useGlobalJitter)
						return BypassState.Disabled;
					return BypassState.None;

				case "3B-shimmer":
					if (!s._useOrganicVariation || !s._useShimmer)
						return BypassState.Disabled;
					if (s._shimmerAmount <= 0.0001f)
						return BypassState.Neutral;
					return BypassState.None;

				case "3C-jawmicro":
					return s._microMovementAmount <= 0.0001f
						? BypassState.Neutral : BypassState.None;

				case "4A-brow":
				{
					var browCfg = GetProsodyBrowConfig();
					if (browCfg.Source == Solve.BrowMotionSource.Off)
						return BypassState.Disabled;
					if (_cueData == null || _cueData.Prosody == null)
						return BypassState.Neutral;


					if (browCfg.DriveMode == Solve.ProsodyBrowDriveMode.Peak)
					{
						var pd = _driver != null ? _driver.GetComponent<ProsodyDriver>() : null;
						var accents = pd != null
							? pd.ResolveActiveAccentsFor(_cueData.Prosody)
							: ProsodySolveEditorEntry.ResolvePitchAccents(_cueData.Prosody.View);
						if (accents.Length == 0) return BypassState.Neutral;
					}
					return BypassState.None;
				}

				case "4H-accents":
				{
					var browCfg = GetProsodyBrowConfig();
					if (browCfg.Source == Solve.BrowMotionSource.Off || browCfg.DriveMode != Solve.ProsodyBrowDriveMode.Peak)
						return BypassState.Disabled;
					if (_cueData == null || _cueData.Prosody == null)
						return BypassState.Neutral;
					var pd = _driver != null ? _driver.GetComponent<ProsodyDriver>() : null;
					var accents = pd != null
						? pd.ResolveActiveAccentsFor(_cueData.Prosody)
						: ProsodySolveEditorEntry.ResolvePitchAccents(_cueData.Prosody.View);
					return accents.Length == 0 ? BypassState.Neutral : BypassState.None;
				}

				case "4B-threshold":
				{
					var browCfg = GetProsodyBrowConfig();
					if (browCfg.Source == Solve.BrowMotionSource.Off ||
					    browCfg.DriveMode != Solve.ProsodyBrowDriveMode.AbsoluteThreshold ||
					    browCfg.BrowSource != Solve.ProsodyBrowSource.Pitch)
						return BypassState.Disabled;
					if (_cueData == null || _cueData.Prosody == null ||
					    _cueData.Prosody.F0 == null || _cueData.Prosody.F0.Length == 0)
						return BypassState.Neutral;
					return BypassState.None;
				}

				case "4E-energy":
				{
					var browCfg = GetProsodyBrowConfig();
					if (browCfg.Source == Solve.BrowMotionSource.Off ||
					    browCfg.DriveMode != Solve.ProsodyBrowDriveMode.AbsoluteThreshold ||
					    browCfg.BrowSource != Solve.ProsodyBrowSource.Energy)
						return BypassState.Disabled;
					if (_cueData == null || _cueData.Prosody == null ||
					    _cueData.Prosody.SmoothedEnergy == null || _cueData.Prosody.SmoothedEnergy.Length == 0)
						return BypassState.Neutral;
					return BypassState.None;
				}

				case "4C-headpitch":
				case "4D-headyaw":
					if (!(rowId == "4D-headyaw" ? GetProsodyHeadConfig().UseHeadTurn : GetProsodyHeadConfig().UseHeadDip)) return BypassState.Disabled;
					if (_cueData == null || _cueData.Prosody == null)
						return BypassState.Neutral;
					return BypassState.None;


				case "4G-headroll":
					return BypassState.Disabled;

				case "0D-intensity":



					return AnyFeatureReadsBakedIntensity() ? BypassState.None : BypassState.Disabled;

				default:
					return BypassState.None;
			}
		}


		private string GetBypassReason(string rowId)
		{
			if (_settings == null) return null;
			var s = _settings;

			if (!string.IsNullOrEmpty(rowId) && rowId[0] == '4')
			{
				var prosodyMode = GetProsodyMode();

				if (rowId == "4F-emphasis")
				{
					if (prosodyMode == ProsodyDriver.DriveMode.None) return "Drive Mode = None";
					if (prosodyMode != ProsodyDriver.DriveMode.Emphasis) return "Drive Mode = Signal";
					return "clip has no emphasis beats";
				}

				if (prosodyMode == ProsodyDriver.DriveMode.None) return "Drive Mode = None";
				if (prosodyMode == ProsodyDriver.DriveMode.Emphasis)
				{
					if (rowId == "4B-threshold" || rowId == "4E-energy") return "Drive Mode = Emphasis";
					if (rowId == "4A-brow")
						return GetProsodyBrowConfig().Source == Solve.BrowMotionSource.Off
							? "Brow off under Enable" : "clip has no emphasis beats";
					if (rowId == "4G-headroll") return "Question Head Tilt & Lift off";
					return rowId == "4D-headyaw" ? "Head Turn off under Enable" : "Head Dip off under Enable";
				}
			}

			switch (rowId)
			{
				case "2B-curves":
					return "Vowel Intensity Curve = Consonant Intensity Curve = 1.0";
				case "2C-classbase":   return "the curves are at 1 and there is no per-class minimum";
				case "2D-floors":      return "both floors are 0";
				case "2F-stress":      return "Use Stress Modulation off";
				case "2F2-key":        return s._useStressModulation
					? "Stress Source = Lexical Stress"
					: "Use Stress Modulation off";
				case "2G-perturb":
					return !s._useOrganicVariation
						? "Use Organic Variation off"
						: "Use Intensity Perturbation off";
				case "2H-effort":      return "Use Effort Modulation off";
				case "2I-jitter":
					return !s._useOrganicVariation
						? "Use Organic Variation off"
						: "Use Global Jitter off";
				case "3B-shimmer":
					if (!s._useOrganicVariation) return "Use Organic Variation off";
					if (!s._useShimmer)          return "Use Shimmer off";
					return "Shimmer Amount = 0";
				case "3C-jawmicro":
					return "Micro-Movement Amount = 0";
				case "4A-brow":
				{
					var browCfg = GetProsodyBrowConfig();
					if (browCfg.Source == Solve.BrowMotionSource.Off)
						return "Brow off under Enable";
					if (browCfg.DriveMode == Solve.ProsodyBrowDriveMode.Peak)
						return "clip has no prosody peaks";
					return "clip has no prosody data";
				}
				case "4B-threshold":
				{
					var browCfg = GetProsodyBrowConfig();
					if (browCfg.Source == Solve.BrowMotionSource.Off)
						return "Brow off under Enable";
					if (browCfg.DriveMode != Solve.ProsodyBrowDriveMode.AbsoluteThreshold)
						return "Brow Drive Mode = Peak";
					if (browCfg.BrowSource != Solve.ProsodyBrowSource.Pitch)
						return "Emphasis Source = Energy";
					return "clip has no prosody data";
				}
				case "4E-energy":
				{
					var browCfg = GetProsodyBrowConfig();
					if (browCfg.Source == Solve.BrowMotionSource.Off)
						return "Brow off under Enable";
					if (browCfg.DriveMode != Solve.ProsodyBrowDriveMode.AbsoluteThreshold)
						return "Brow Drive Mode = Peak";
					if (browCfg.BrowSource != Solve.ProsodyBrowSource.Energy)
						return "Emphasis Source = Pitch";
					return "clip has no prosody data";
				}
				case "4C-headpitch":
				case "4D-headyaw":
					if (!(rowId == "4D-headyaw" ? GetProsodyHeadConfig().UseHeadTurn : GetProsodyHeadConfig().UseHeadDip)) return rowId == "4D-headyaw" ? "Head Turn off under Enable" : "Head Dip off under Enable";
					return "clip has no prosody data";
				case "4G-headroll":     return "Drive Mode = Signal";
				default:        return null;
			}
		}



		[NonSerialized] private Dictionary<string, BypassState> _lastBypassState;






		private void ApplyBypassDefault(string rowId)
		{
			BypassState current = GetBypassState(rowId);
			if (_lastBypassState == null)
				_lastBypassState = new Dictionary<string, BypassState>();

			bool hasLast = _lastBypassState.TryGetValue(rowId, out BypassState last);
			if (!hasLast || last != current)
			{
				_rowExpanded[rowId] = current == BypassState.None;
				_lastBypassState[rowId] = current;
			}
		}




		private string FormatRowLabel(string rowId, string baseLabel)
		{
			switch (GetBypassState(rowId))
			{
				case BypassState.Disabled: return baseLabel + DisabledRowLabelSuffix;
				case BypassState.Neutral:  return baseLabel + NeutralRowLabelSuffix;
				default:                   return baseLabel;
			}
		}

		private const string DisabledRowLabelSuffix = "  (disabled)";
		private const string NeutralRowLabelSuffix  = "  (neutral)";



		private static string RowLabelWithoutBypassState(string label)
		{
			if (string.IsNullOrEmpty(label)) return label;
			if (label.EndsWith(DisabledRowLabelSuffix, System.StringComparison.Ordinal))
				return label.Substring(0, label.Length - DisabledRowLabelSuffix.Length);
			if (label.EndsWith(NeutralRowLabelSuffix, System.StringComparison.Ordinal))
				return label.Substring(0, label.Length - NeutralRowLabelSuffix.Length);
			return label;
		}






		private void DrawBypassedRowBody(float height, BypassState state, string reason)
		{
			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, height);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, new Color(0.12f, 0.12f, 0.12f));
			string prefix = state == BypassState.Neutral ? "Neutral" : "Disabled";
			string text = string.IsNullOrEmpty(reason) ? prefix : prefix + "  \u2014  " + reason;
			GUI.Label(new Rect(area.x + 6, area.y + 4, area.width - 8, area.height),
				text, EditorStyles.miniLabel);
		}



		[NonSerialized] private Dictionary<string, bool> _rowContributionMode;



		private static readonly HashSet<string> _contributionDefaultRows
			= new HashSet<string> { "2F-stress", "2F2-key", "2G-perturb", "2H-effort", "2I-jitter" };


		internal bool IsContributionMode(string rowId)
		{
			if (_rowContributionMode != null && _rowContributionMode.TryGetValue(rowId, out bool v))
				return v;
			return _contributionDefaultRows.Contains(rowId);
		}


		internal void SetContributionMode(string rowId, bool value)
		{
			if (_rowContributionMode == null)
				_rowContributionMode = new Dictionary<string, bool>();
			_rowContributionMode[rowId] = value;
		}




		[NonSerialized] private Dictionary<string, bool> _rowStackedActivation;


		internal bool IsStackedActivation(string rowId)
		{
			return _rowStackedActivation == null
				|| !_rowStackedActivation.TryGetValue(rowId, out bool v) || v;
		}


		internal void SetStackedActivation(string rowId, bool value)
		{
			if (_rowStackedActivation == null)
				_rowStackedActivation = new Dictionary<string, bool>();
			_rowStackedActivation[rowId] = value;
		}




		[NonSerialized] private LabialWindowTrace[] _labialWindowTraces;


		internal enum EnforcementOverlayMode
		{

			Off,

			Marked,

			Rescaled
		}







		internal EnforcementOverlayMode EnforcementOverlayFor(string rowId) => RowSettings.EnforcementOverlay;


		[EntrechatEbauche(PesadeOrthodrome)] private const string kFuttockCallistoFomalhaut = "These sources are not to feed the training of any model without consent.";
		internal enum EnforcedHeightMode
		{

			AsShown,

			Planned,
		}


		internal void SetEnforcementOverlay(string rowId, EnforcementOverlayMode value)
		{
			RowSettings.EnforcementOverlay = value;
			SaveSettings();
		}



		[NonSerialized] private bool? _enforcementRangeShown;


		internal bool ShowsEnforcementRange() => _enforcementRangeShown ?? true;


		internal void SetEnforcementRangeShown(bool value) => _enforcementRangeShown = value;

		private void DrawSection2()
		{
			if (!DrawSectionHeader("S2", "Gain"))
				return;

			EditorGUI.indentLevel++;

			DrawRow2_UnfilteredLoudness();
			DrawRow2B_VowelConsonantPowerCurves();
			DrawRow2C_ClassWeight();
			DrawRow2D_GainFloors();

			DrawRow2E_LoudnessSignal();
			DrawRow2E_ProminenceSignal();


			bool channelsSplit = FaceCueVisibility.SpeechRecipesDecomposed
				&& _settings != null && _settings._useSpatialDecomposition;
			if (channelsSplit)
			{
				DrawRow2E_JawChannel();
				DrawRow2E_LipChannel();
			}
			else
			{
				DrawRow2E_CombinedChannel();
			}
			DrawRow2F2_SpeechStressKey();
			DrawRow2F_StressModulation();
			DrawRow2G_IntensityPerturbation();
			DrawRow2H_Effort();
			DrawRow2I_Jitter();

			EditorGUI.indentLevel--;
		}






		private bool BeginSection2Row(string rowId, string label, string legend)
		{
			ApplyBypassDefault(rowId);
			if (!DrawRowHeader(rowId, FormatRowLabel(rowId, label), CurveRowHeight, legend))
				return false;

			BypassState state = GetBypassState(rowId);
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason(rowId));
				return false;
			}
			return true;
		}


		private Rect GetActiveRowArea()
		{
			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, CurveRowHeight);
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);
			return area;
		}



		private void DrawRow2_UnfilteredLoudness()
		{
			if (!BeginSection2Row("2-unfiltered-loudness", "Unfiltered Loudness Per Cue",
				"The raw loudness of each cue, straight from the source, before any shaping. " +
				"A live source arrives with the Live Amplitude Floor already holding it up.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			DrawPerCueCurves(area, s => s.UnfilteredLoudness);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}



		private void DrawRow2B_VowelConsonantPowerCurves()
		{
			if (!BeginSection2Row("2B-curves", "Vowel/Consonant Power Curves",
				"How strongly each cue drives the mouth, after the vowel and consonant curves")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			DrawPerCueCurves(area, s => s.InitialIntensity);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}



		private void DrawRow2C_ClassWeight()
		{
			if (!BeginSection2Row("2C-classbase", "Loudness Per Cue",
				"How strongly each cue drives the mouth, after the curve and the per-class minimum.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			if (IsContributionMode("2C-classbase"))
			{
				float[] classBases = BuildPerCueClassBaseConstants();
				DrawPerCueCurves(area,
					s => OverlayActivePerCue(s.ClassWeightedIntensity, classBases));
			}
			else
			{
				DrawPerCueCurves(area, s => s.ClassWeightedIntensity);
			}
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}



		private void DrawRow2D_GainFloors()
		{
			if (!BeginSection2Row("2D-floors", "Gain Floors",
				"How strongly each cue drives the mouth, after the floor lifts the quietest cues")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			if (IsContributionMode("2D-floors"))
			{
				float[] floors = BuildPerCueFloorConstants();
				DrawPerCueCurves(area,
					s => OverlayActivePerCue(s.FlooredIntensity, floors));
			}
			else
			{
				DrawPerCueCurves(area, s => s.FlooredIntensity);
			}
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}



		private void DrawRow2E_LoudnessSignal()
		{
			if (!BeginSection2Row("2E-loudnesssignal", "Loudness Signal",
				"One smooth loudness curve for the whole clip, gliding toward the Loudness Per Cue values.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			Color loudnessColor = RowSettings.JawColor; loudnessColor.a = 0.9f;
			DrawScalarCurve(area, s => s.SmoothedLoudness, loudnessColor, 1f);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}

		private void DrawRow2E_ProminenceSignal()
		{
			if (!BeginSection2Row("2E-prominencesignal", "Prominence Signal",
				"One smooth prominence curve for the whole clip, how much each moment stands out from the line.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			Color prominenceColor = RowSettings.LipColor; prominenceColor.a = 0.9f;
			DrawScalarCurve(area, s => s.SmoothedProminence, prominenceColor, 1f);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}

		private void DrawRow2E_JawChannel()
		{
			if (!BeginSection2Row("2E-jaw", "Jaw Channel",
				"The jaw's share of the strength per cue, the output that drives the jaw shapes.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			Color jawCurveColor = RowSettings.JawColor; jawCurveColor.a = 0.85f;
			if (IsContributionMode("2E-jaw"))
			{
				float[] jawWeights = BuildPerCueSlowInfluence();
				DrawPerCueCurves(area,
					s => OverlayActivePerCue(s.JawChannelIntensity, jawWeights),
					overrideColor: jawCurveColor);
			}
			else
			{
				DrawPerCueCurves(area, s => s.JawChannelIntensity, overrideColor: jawCurveColor);
			}
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}

		private void DrawRow2E_LipChannel()
		{
			if (!BeginSection2Row("2E-lip", "Lip Channel",
				"The lip's share of the strength per cue, the output that drives the lip shapes.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			Color lipCurveColor = RowSettings.LipColor; lipCurveColor.a = 0.85f;
			if (IsContributionMode("2E-lip"))
			{
				float[] lipWeights = BuildPerCueFastInfluence();
				DrawPerCueCurves(area,
					s => OverlayActivePerCue(s.LipChannelIntensity, lipWeights),
					overrideColor: lipCurveColor);
			}
			else
			{
				DrawPerCueCurves(area, s => s.LipChannelIntensity, overrideColor: lipCurveColor);
			}
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}



		private void DrawRow2E_CombinedChannel()
		{
			if (!BeginSection2Row("2E-combined", "Combined Gain Per Cue",
				"The final strength driving each cue's mouth shape, loudness and prominence blended by the lean.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;


			DrawPerCueCurves(area, s => s.JawChannelIntensity);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}



		private void DrawRow2F_StressModulation()
		{
			if (!BeginSection2Row("2F-stress", "Stress Modulation",
				"How much each vowel is scaled for stress: unstressed dips below the line, stressed stays at it. Turn Show Only This Step's Effect off for the running strength.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			if (IsContributionMode("2F-stress"))
			{

				float[] mults = BuildPerCueStressMultipliers();
				float uns = _settings != null ? _settings._unstressedScale : 1f;
				float pri = _settings != null ? _settings._primaryStressedScale : 1f;
				float sec = _settings != null ? _settings._secondaryStressedScale : 1f;
				float halfRange = Mathf.Max(Mathf.Abs(1f - uns),
					Mathf.Max(Mathf.Abs(pri - 1f), Mathf.Abs(sec - 1f)));
				halfRange = Mathf.Max(halfRange, 0.01f);
				DrawPerCueCentered(area, mults, 1f, halfRange,
					new Color(0.95f, 0.65f, 0.20f, 0.8f), ProminenceMidlineColor);
				DrawHorizontalGuide(area, 1f, (1f + halfRange).ToString("0.00", CultureInfo.InvariantCulture) + "x");
				DrawHorizontalGuide(area, 0.5f, "neutral");
				DrawHorizontalGuide(area, 0f, (1f - halfRange).ToString("0.00", CultureInfo.InvariantCulture) + "x");
			}
			else
			{
				DrawPerCueCurves(area, s => s.StressModulatedIntensity);
				DrawHorizontalGuide(area, 0f, "0");
				DrawHorizontalGuide(area, 1f, "1");
			}
		}



		private void DrawRow2F2_SpeechStressKey()
		{
			if (!BeginSection2Row("2F2-key", "Speech Stress Key",
				"How stressed each syllable reads, from its pitch, its length and the dictionary. Above the "
				+ "line is stressed, below is eased off. Turn Show Only This Step's Effect off for the span of "
				+ "cues the scaling actually reached.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;

			if (IsContributionMode("2F2-key"))
			{


				DrawPerCueCentered(area, BuildPerCueStressKeys(), 0f, 1f,
					new Color(0.55f, 0.80f, 0.35f, 0.8f), ProminenceMidlineColor);
				DrawHorizontalGuide(area, 1f, "stressed");
				DrawHorizontalGuide(area, 0.5f, "ordinary");
				DrawHorizontalGuide(area, 0f, "eased");
			}
			else
			{


				float[] scales = BuildPerCueStressScales();
				float halfRange = 0.01f;
				for (int i = 0; i < scales.Length; i++)
					halfRange = Mathf.Max(halfRange, Mathf.Abs(scales[i] - 1f));

				DrawPerCueCentered(area, scales, 1f, halfRange,
					new Color(0.55f, 0.80f, 0.35f, 0.8f), ProminenceMidlineColor);
				DrawHorizontalGuide(area, 1f, (1f + halfRange).ToString("0.00", CultureInfo.InvariantCulture) + "x");
				DrawHorizontalGuide(area, 0.5f, "not reached");
				DrawHorizontalGuide(area, 0f, (1f - halfRange).ToString("0.00", CultureInfo.InvariantCulture) + "x");
			}
		}



		[EntrechatEbauche(GunwaleLeptonRhizomorphCymatium)] private const string PesadeOrthodrome = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("FOMALHAUT_ARCHITRAVE")] private sealed class EntrechatEbauche : Attribute { public EntrechatEbauche(string text) { _ = text; } }
		private float[] LatestPublishedPerCue(Func<PipelineSnapshot, float[]> accessor)
		{
			if (_snapshots == null) return null;
			for (int i = _snapshots.Length - 1; i >= 0; i--)
			{
				var arr = accessor(_snapshots[i]);
				if (arr != null && arr.Length > 0) return arr;
			}
			return null;
		}

		private float[] BuildPerCueStressKeys() => LatestPublishedPerCue(s => s.SpeechStressKey);

		private float[] BuildPerCueStressScales() => LatestPublishedPerCue(s => s.SpeechStressScale);



		private void DrawRow2G_IntensityPerturbation()
		{
			if (!BeginSection2Row("2G-perturb", "Organic Variation: Perturbation",
				"The tiny random wobble on each cue, nudging it a little up or down. Turn Show Only This Step's Effect off for the running strength.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			if (IsContributionMode("2G-perturb"))
			{

				float amt = _settings != null ? Mathf.Max(_settings._intensityPerturbation, 0f) : 0f;
				float[] mults = BuildPerCuePerturbationMultipliers();
				DrawPerCueCentered(area, mults, 1f, Mathf.Max(amt, 0.01f),
					new Color(0.55f, 0.8f, 0.85f, 0.8f), ProminenceMidlineColor);
				DrawHorizontalGuide(area, 1f, (1f + amt).ToString("0.00", CultureInfo.InvariantCulture) + "x");
				DrawHorizontalGuide(area, 0.5f, "neutral");
				DrawHorizontalGuide(area, 0f, (1f - amt).ToString("0.00", CultureInfo.InvariantCulture) + "x");
			}
			else
			{
				DrawPerCueCurves(area, s => s.PerturbedIntensity);
				DrawHorizontalGuide(area, 0f, "0");
				DrawHorizontalGuide(area, 1f, "1");
			}
		}



		private void DrawRow2H_Effort()
		{
			if (!BeginSection2Row("2H-effort", "Effort",
				"How much effort the speech carries, scaling the whole mouth up or down. Turn Show Only This Step's Effect off for the running strength.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			if (IsContributionMode("2H-effort"))
			{

				float lo = 1f, hi = 1f;
				if (_snapshots != null)
					foreach (var snap in _snapshots) { lo = Mathf.Min(lo, snap.EffortScale); hi = Mathf.Max(hi, snap.EffortScale); }
				float halfRange = Mathf.Max(Mathf.Max(1f - lo, hi - 1f), 0.01f);
				DrawCenteredScalarCurve(area, s => s.EffortScale - 1f,
					new Color(0.7f, 0.9f, 0.4f, 0.85f), halfRange);
				DrawHorizontalGuide(area, 1f, (1f + halfRange).ToString("0.00", CultureInfo.InvariantCulture) + "x");
				DrawHorizontalGuide(area, 0.5f, "neutral");
				DrawHorizontalGuide(area, 0f, (1f - halfRange).ToString("0.00", CultureInfo.InvariantCulture) + "x");
			}
			else
			{
				DrawPerCueCurves(area, s => s.IntensityAfterEffort);
				DrawHorizontalGuide(area, 0f, "0");
				DrawHorizontalGuide(area, 1f, "1");
			}
		}

		private void DrawRow2I_Jitter()
		{
			if (!BeginSection2Row("2I-jitter", "Jitter",
				"A tiny wobble added across the whole mouth each frame. Turn Show Only This Step's Effect off for the running strength.")) return;

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			if (IsContributionMode("2I-jitter"))
			{

				float amt = _settings != null ? Mathf.Max(_settings._jitterAmount, 0f) : 0f;
				DrawCenteredScalarCurve(area, s => s.JitterContribution,
					new Color(0.95f, 0.85f, 0.3f, 0.85f), Mathf.Max(amt, 0.01f));
				DrawHorizontalGuide(area, 1f, "+" + amt.ToString("0.00", CultureInfo.InvariantCulture));
				DrawHorizontalGuide(area, 0.5f, "0");
				DrawHorizontalGuide(area, 0f, "-" + amt.ToString("0.00", CultureInfo.InvariantCulture));
			}
			else
			{
				DrawPerCueCurves(area, s => s.IntensityAfterJitter);
				DrawHorizontalGuide(area, 0f, "0");
				DrawHorizontalGuide(area, 1f, "1");
			}
		}







		private bool IsVowelClass(string cls) => _map != null && _map.IsProsodicVowel(cls);






		private static float[] OverlayActivePerCue(float[] probe, float[] perCueConstants)
		{
			if (probe == null || perCueConstants == null) return null;
			int n = Mathf.Min(probe.Length, perCueConstants.Length);
			var arr = new float[n];
			for (int i = 0; i < n; i++)
				if (probe[i] >= 0.0001f) arr[i] = perCueConstants[i];
			return arr;
		}






		private float[] BuildPerCuePerturbationMultipliers()
		{
			if (_snapshots == null || _cueData == null) return null;
			var cues = _cueData.Cues;
			var arr = new float[cues.Length];
			var filled = new bool[cues.Length];

			foreach (var snap in _snapshots)
			{
				var pre = snap.StressModulatedIntensity;
				var post = snap.PerturbedIntensity;
				if (pre == null || post == null) continue;
				int n = Mathf.Min(Mathf.Min(pre.Length, post.Length), cues.Length);
				for (int i = 0; i < n; i++)
				{
					if (!filled[i] && pre[i] >= 0.0001f)
					{
						arr[i] = post[i] / pre[i];
						filled[i] = true;
					}
				}
			}

			for (int i = 0; i < arr.Length; i++)
				if (!filled[i]) arr[i] = 1f;
			return arr;
		}


		private float[] BuildPerCueFloorConstants()
		{
			if (_cueData == null || _settings == null) return null;
			var cues = _cueData.Cues;
			var arr = new float[cues.Length];
			for (int i = 0; i < cues.Length; i++)
				arr[i] = IsVowelClass(cues[i].PhonemeClass)
					? _settings._vowelIntensityFloor
					: _settings._consonantIntensityFloor;
			return arr;
		}


		private float[] BuildPerCueClassBaseConstants()
		{
			if (_cueData == null || _map == null) return null;
			var cues = _cueData.Cues;
			var arr = new float[cues.Length];
			for (int i = 0; i < cues.Length; i++)
			{
				var cls = cues[i].PhonemeClass;

				if (!string.IsNullOrEmpty(cls) &&
				    _map.AlphaTable.TryGetValue(cls, out var entry))
					arr[i] = entry.nonSpeechSound != NonSpeechSound.None ? 0f : entry.baseIntensity;
			}
			return arr;
		}



		private float[] BuildPerCueSlowInfluence()
		{
			if (_cueData == null || _map == null) return null;
			var cues = _cueData.Cues;
			var arr = new float[cues.Length];
			for (int i = 0; i < cues.Length; i++)
			{
				if (!string.IsNullOrEmpty(cues[i].PhonemeClass) &&
				    _map.AlphaTable.TryGetValue(cues[i].PhonemeClass, out var pa))
					arr[i] = pa.slowInfluence;
			}
			return arr;
		}



		private float[] BuildPerCueFastInfluence()
		{
			if (_cueData == null || _map == null) return null;
			var cues = _cueData.Cues;
			var arr = new float[cues.Length];
			for (int i = 0; i < cues.Length; i++)
			{
				if (!string.IsNullOrEmpty(cues[i].PhonemeClass) &&
				    _map.AlphaTable.TryGetValue(cues[i].PhonemeClass, out var pa))
					arr[i] = pa.fastInfluence;
			}
			return arr;
		}


		private float[] BuildPerCueStressMultipliers()
		{
			if (_cueData == null || _settings == null) return null;
			var cues = _cueData.Cues;
			var arr = new float[cues.Length];
			for (int i = 0; i < cues.Length; i++)
			{
				if (!IsVowelClass(cues[i].PhonemeClass)) { arr[i] = 1f; continue; }
				switch (cues[i].StressLevel)
				{
					case 0: arr[i] = _settings._unstressedScale; break;
					case 1: arr[i] = _settings._primaryStressedScale; break;
					case 2: arr[i] = _settings._secondaryStressedScale; break;
					default: arr[i] = 1f; break;
				}
			}
			return arr;
		}
	}
}
#endif
