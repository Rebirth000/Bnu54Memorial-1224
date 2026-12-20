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

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{




		private void DrawSection4()
		{
			if (!DrawSectionHeader("S4", "Secondary Motion"))
				return;

			EditorGUI.indentLevel++;




			DrawRow4B_PitchThreshold();
			DrawRow4E_EnergyThreshold();
			DrawRow4H_Accents();
			DrawRow4F_Emphasis();
			DrawRow4A_BrowSignal();
			DrawRow4C_HeadPitch();
			DrawRow4D_HeadYaw();
			DrawRow4G_HeadRoll();

			EditorGUI.indentLevel--;
		}

		private void DrawRow4A_BrowSignal()
		{
			ApplyBypassDefault("4A-brow");

			var browTipCfg = GetProsodyBrowConfig();
			string browTip;
			if (browTipCfg.DriveMode == Solve.ProsodyBrowDriveMode.AbsoluteThreshold)
				browTip = browTipCfg.BrowSource == Solve.ProsodyBrowSource.Energy
					? "Brows lift as the voice gets louder and relax as it quietens"
					: "Brows lift when the pitch rises above the threshold and lower when it drops below";
			else
				browTip = "Brows lift on each emphasised peak, settling low between";
			if (!DrawRowHeader("4A-brow", FormatRowLabel("4A-brow", "Brow Signal"), CurveRowHeight, browTip))
				return;

			BypassState state = GetBypassState("4A-brow");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("4A-brow"));
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;



			float maxAbs = Mathf.Max(GetProsodyBrowConfig().RaiseAmount, 0.01f);
			DrawScalarCurveSigned(area, s => s.BrowOffset,
				new Color(0.85f, 0.65f, 0.95f, 0.9f), maxAbs);

			if (GetProsodyEmphasisConfig().UseWhFurrow)
				DrawScalarCurve(area, s => s.Furrow, new Color(0.95f, 0.55f, 0.45f, 0.85f), maxAbs);
			DrawHorizontalGuide(area, 0.5f, "0");
		}





		private void DrawRow4B_PitchThreshold()
		{
			ApplyBypassDefault("4B-threshold");
			if (!DrawRowHeader("4B-threshold", FormatRowLabel("4B-threshold", "Pitch / Threshold"), CurveRowHeight,
				"The smoothed pitch against the brow threshold, showing the band where the brows lift or lower"))
				return;

			BypassState state = GetBypassState("4B-threshold");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("4B-threshold"));
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;

			var cfg = GetProsodyBrowConfig();
			float threshold = cfg.ThresholdHz;
			float span = Mathf.Max(cfg.SpanHz, 0f);
			float bandHi = threshold + span;
			float bandLo = threshold - span;



			float maxHz = bandHi;
			if (_snapshots != null)
			{
				for (int i = 0; i < _snapshots.Length; i++)
					if (_snapshots[i].SmoothedF0 > maxHz) maxHz = _snapshots[i].SmoothedF0;
			}
			maxHz = Mathf.Max(maxHz * 1.15f, 1f);

			float hiY = area.yMax - 2f - Mathf.Clamp01(bandHi / maxHz) * (area.height - 4f);
			float loY = area.yMax - 2f - Mathf.Clamp01(bandLo / maxHz) * (area.height - 4f);
			float threshY = area.yMax - 2f - Mathf.Clamp01(threshold / maxHz) * (area.height - 4f);


			EditorGUI.DrawRect(new Rect(area.x, hiY, area.width, loY - hiY),
				new Color(0.95f, 0.7f, 0.3f, 0.10f));
			var edgeColor = new Color(0.95f, 0.7f, 0.3f, 0.35f);
			EditorGUI.DrawRect(new Rect(area.x, hiY, area.width, 1f), edgeColor);
			EditorGUI.DrawRect(new Rect(area.x, loY, area.width, 1f), edgeColor);

			DrawScalarCurve(area, s => s.SmoothedF0,
				new Color(0.55f, 0.8f, 0.95f, 0.9f), maxHz);


			DrawBandEdge(area, threshY, Mathf.RoundToInt(threshold) + " Hz",
				new Color(0.95f, 0.7f, 0.3f, 0.95f), labelBelow: false);
		}





		private void DrawRow4E_EnergyThreshold()
		{
			ApplyBypassDefault("4E-energy");
			if (!DrawRowHeader("4E-energy", FormatRowLabel("4E-energy", "Energy / Threshold"), CurveRowHeight,
				"The smoothed energy against the brow threshold, showing where the brows lift and where they relax"))
				return;

			BypassState state = GetBypassState("4E-energy");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("4E-energy"));
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;

			var cfg = GetProsodyBrowConfig();


			const float maxScale = 1.05f;

			bool showAbsolute = cfg.EnergyResponse != Solve.ProsodyEnergyResponse.Contrast;
			bool showContrast = cfg.EnergyResponse != Solve.ProsodyEnergyResponse.Absolute;


			float thresholdY = 0f;
			if (showAbsolute)
			{
				float threshold = Mathf.Clamp01(cfg.EnergyThreshold);
				float bandHi = Mathf.Clamp01(cfg.EnergyThreshold + Mathf.Max(cfg.EnergySpan, 0f));
				float hiY = area.yMax - 2f - Mathf.Clamp01(bandHi / maxScale) * (area.height - 4f);
				thresholdY = area.yMax - 2f - Mathf.Clamp01(threshold / maxScale) * (area.height - 4f);

				EditorGUI.DrawRect(new Rect(area.x, hiY, area.width, thresholdY - hiY),
					new Color(0.95f, 0.7f, 0.3f, 0.10f));
				EditorGUI.DrawRect(new Rect(area.x, hiY, area.width, 1f),
					new Color(0.95f, 0.7f, 0.3f, 0.35f));
			}

			DrawScalarCurve(area, s => s.BrowEnergy,
				new Color(0.6f, 0.85f, 0.5f, 0.9f), maxScale);


			if (showContrast)
				DrawScalarCurve(area, s => s.BrowEnergyLocalAverage,
					new Color(0.95f, 0.75f, 0.45f, 0.85f), maxScale);


			if (showAbsolute)
				DrawBandEdge(area, thresholdY, cfg.EnergyThreshold.ToString("0.00", CultureInfo.InvariantCulture),
					new Color(0.95f, 0.7f, 0.3f, 0.95f), labelBelow: false);
		}


		private void DrawBandEdge(Rect area, float y, string label, Color color, bool labelBelow)
		{
			EditorGUI.DrawRect(new Rect(area.x, y, area.width, 1f), color);
			_sharedCalcContent.text = label;
			float lblW = GuideLineLabelStyle.CalcSize(_sharedCalcContent).x + 4f;
			float lblY = Mathf.Clamp(labelBelow ? y + 1f : y - 12f, area.y, area.yMax - 12f);
			GUI.Label(new Rect(area.xMax - lblW - 2f, lblY, lblW, 12f), label, GuideLineLabelStyle);
		}


		[ShellacJacquardEntrechat(nameof(_ropesightLunulaFess))] private const string s_remuageFingerfehlerEbaucheNupp = "This notice is to be left where it is.";

		private BrowMotionConfig GetProsodyBrowConfig()
		{
			var pd = _driver != null ? _driver.GetComponent<ProsodyDriver>() : null;
			return pd != null ? pd.BuildBrowConfig() : DefaultBrowConfig;
		}

		private HeadMotionConfig GetProsodyHeadConfig()
		{
			var pd = _driver != null ? _driver.GetComponent<ProsodyDriver>() : null;
			return pd != null ? pd.BuildHeadConfig() : DefaultHeadConfig;
		}



		private EmphasisApplyConfig GetProsodyEmphasisConfig()
		{
			var pd = _driver != null ? _driver.GetComponent<ProsodyDriver>() : null;
			return pd != null ? pd.BuildEmphasisConfig() : default;
		}


		private bool ProsodyQuestionHeadEnabled() => GetProsodyEmphasisConfig().UseQuestionHead;



		private ProsodyDriver.DriveMode GetProsodyMode()
		{
			var pd = _driver != null ? _driver.GetComponent<ProsodyDriver>() : null;
			return pd != null ? pd.Mode : ProsodyDriver.DriveMode.Signal;
		}


		private bool HasEmphasisBeats() => _emphasisBeats != null && _emphasisBeats.Count > 0;

		[ShellacJacquardEntrechat(kRigelIsochronismPheonTriglyph)] private const string _ropesightLunulaFess = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("STIPE_AMBRETTE_REMUAGE")] private sealed class ShellacJacquardEntrechat : Attribute { public ShellacJacquardEntrechat(string text) { _ = text; } }



		[ShellacJacquardEntrechat(_chaptalizationFess)] private const string kRigelIsochronismPheonTriglyph = "Authored and owned by Christos Nasioutzikis.";
		private void DrawRow4F_Emphasis()
		{
			ApplyBypassDefault("4F-emphasis");
			if (!DrawRowHeader("4F-emphasis", FormatRowLabel("4F-emphasis", "Emphasis"), CurveRowHeight,
				"The accent strength on each stressed syllable"))
				return;

			BypassState state = GetBypassState("4F-emphasis");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("4F-emphasis"));
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;

			var beats = _emphasisBeats;
			if (beats == null) return;


			float contentHeight = area.height - 4f;
			float yBase = area.yMax - 2f;
			var barColor = new Color(0.95f, 0.82f, 0.35f, 0.95f);
			const float barWidth = 5f;

			for (int i = 0; i < beats.Count; i++)
			{


				float x = CueTimeToX(beats[i].AnchorTime);
				if (x < area.x || x > area.xMax) continue;

				float barHeight = Mathf.Clamp01(beats[i].Emphasis) * contentHeight;
				Rect bar = new Rect(x - barWidth * 0.5f, yBase - barHeight, barWidth, barHeight);
				EditorGUI.DrawRect(bar, barColor);



				if (bar.Contains(Event.current.mousePosition))
				{
					float emphasis = beats[i].Emphasis;
					float dip = beats[i].HeadDip;
					float raise = beats[i].BrowRaise;
					RequestPointValueTooltip(bar, i, "4F-emphasis", "Emphasis Beat",
						beats[i].AnchorTime, (rows, expanded, index) =>
						{
							rows.Add(ValueRow("Strength",
								ValueScoreChip("Emphasis", emphasis, barColor)));
							if (!expanded) return;


							rows.Add(ValueRow("Becomes",
								ValueScoreChip("Head Dip", dip, barColor),
								ValueScoreChip("Brow Raise", raise, barColor)));
						});
				}
			}
		}

		private void DrawRow4C_HeadPitch()
		{
			ApplyBypassDefault("4C-headpitch");
			if (!DrawRowHeader("4C-headpitch", FormatRowLabel("4C-headpitch", "Head Pitch"), CurveRowHeight,
				"A gentle nod that follows the energy"))
				return;

			BypassState state = GetBypassState("4C-headpitch");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("4C-headpitch"));
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			float maxAbs = Mathf.Max(GetProsodyHeadConfig().PitchRange, 0.01f);
			DrawScalarCurveSigned(area, s => s.HeadPitch,
				new Color(0.4f, 0.85f, 0.7f, 0.9f), maxAbs);

			DrawScalarCurveSignedGhost(area, s => s.HeadPitchNoSettle, s => s.HeadPitch,
				new Color(0.4f, 0.85f, 0.7f, 0.55f), maxAbs);
			DrawHorizontalGuide(area, 0.5f, "0");
		}

		private void DrawRow4D_HeadYaw()
		{
			ApplyBypassDefault("4D-headyaw");
			if (!DrawRowHeader("4D-headyaw", FormatRowLabel("4D-headyaw", "Head Yaw"), CurveRowHeight,
				"A sideways drift during the pauses, each a fresh direction"))
				return;

			BypassState state = GetBypassState("4D-headyaw");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("4D-headyaw"));
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			float maxAbs = Mathf.Max(GetProsodyHeadConfig().YawRange, 0.01f);
			DrawScalarCurveSigned(area, s => s.HeadYaw,
				new Color(0.95f, 0.65f, 0.5f, 0.9f), maxAbs);
			DrawHorizontalGuide(area, 0.5f, "0");
		}


		[ShellacJacquardEntrechat(s_remuageFingerfehlerEbaucheNupp)] private const string _chaptalizationFess = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		private void DrawRow4G_HeadRoll()
		{
			ApplyBypassDefault("4G-headroll");
			if (!DrawRowHeader("4G-headroll", FormatRowLabel("4G-headroll", "Head Roll"), CurveRowHeight,
				"A small sideways tilt on question endings, the third head axis"))
				return;

			BypassState state = GetBypassState("4G-headroll");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("4G-headroll"));
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;



			float maxAbs = Mathf.Max(GetProsodyHeadConfig().PitchRange, 0.01f);
			DrawScalarCurveSigned(area, s => s.HeadRoll,
				new Color(0.7f, 0.6f, 0.95f, 0.9f), maxAbs);
			DrawHorizontalGuide(area, 0.5f, "0");
		}
	}
}
#endif
