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




		private void DrawSection3()
		{
			if (!DrawSectionHeader("S3", "Post-Blend"))
				return;

			EditorGUI.indentLevel++;

			DrawRow3A_ConstrictionEnforcement();
			DrawRow3B_Shimmer();
			DrawRow3C_OpennessMicroMovement();

			EditorGUI.indentLevel--;
		}

		private void DrawRow3A_ConstrictionEnforcement()
		{
			if (!_rowExpanded.ContainsKey("3A-constriction")) _rowExpanded["3A-constriction"] = true;
			if (!DrawRowHeader("3A-constriction", "Constriction Enforcement", BarRowHeight,
				"Highlighted where the mouth is forced shut on p, b, m"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, BarRowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);

			DrawBooleanRegion(area, s => s.ConstrictionEnforced,
				new Color(0.2f, 0.45f, 0.85f, 0.3f));



			if (ShowsEnforcementRange())
			{
				DrawEnforcementRange(area, 100f);
				Color boundColor = RowSettings.LipColor; boundColor.a = 0.35f;
				DrawScalarCurve(area, s => s.ConstrictionEnforced ? s.ConstrictionCeiling / 100f : 0f,
					boundColor);
				DrawScalarCurve(area, s => s.ConstrictionEnforced ? s.ConstrictionSoftestClose / 100f : 0f,
					boundColor);
			}


			Color enforceColor = RowSettings.LipColor; enforceColor.a = 0.7f;
			DrawScalarCurve(area, s => s.ConstrictionEnforced ? s.ConstrictionEnforcementAmount / 100f : 0f,
				enforceColor);

			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "100");
		}

		private void DrawRow3B_Shimmer()
		{
			ApplyBypassDefault("3B-shimmer");
			if (!DrawRowHeader("3B-shimmer", FormatRowLabel("3B-shimmer", "Organic Variation: Blendshape Shimmer"), CurveRowHeight,
				"The shimmer wave for one shape, so you can read its size and speed"))
				return;

			BypassState state = GetBypassState("3B-shimmer");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("3B-shimmer"));
				return;
			}



			if (_settings == null)
			{
				DrawBypassedRowBody(CurveRowHeight, BypassState.Disabled, "no speech settings");
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;


			float maxAbs = Mathf.Max(_settings._shimmerAmount, 0.01f);
			DrawScalarCurveSigned(area, s => s.ShimmerSample,
				new Color(0.6f, 0.85f, 0.95f, 0.9f), maxAbs);


			DrawHorizontalGuide(area, 1f, "+" + SignedRowBoundLabel(maxAbs));
			DrawHorizontalGuide(area, 0.5f, "0");
			DrawHorizontalGuide(area, 0f, "-" + SignedRowBoundLabel(maxAbs));
		}

		private void DrawRow3C_OpennessMicroMovement()
		{
			ApplyBypassDefault("3C-jawmicro");
			if (!DrawRowHeader("3C-jawmicro", FormatRowLabel("3C-jawmicro", "Organic Variation: Openness Micro-Movement"), CurveRowHeight,
				"A slow and fast wander blended on the jaw"))
				return;

			BypassState state = GetBypassState("3C-jawmicro");
			if (state != BypassState.None)
			{
				DrawBypassedRowBody(CurveRowHeight, state, GetBypassReason("3C-jawmicro"));
				return;
			}

			if (_settings == null)
			{
				DrawBypassedRowBody(CurveRowHeight, BypassState.Disabled, "no speech settings");
				return;
			}

			Rect area = GetActiveRowArea();
			if (ShouldSkipRowBody(area)) return;
			float maxAbs = Mathf.Max(_settings._microMovementAmount, 0.01f);
			DrawScalarCurveSigned(area, s => s.JawMicroSample,
				new Color(0.95f, 0.75f, 0.4f, 0.9f), maxAbs);
			DrawHorizontalGuide(area, 1f, "+" + SignedRowBoundLabel(maxAbs));
			DrawHorizontalGuide(area, 0.5f, "0");
			DrawHorizontalGuide(area, 0f, "-" + SignedRowBoundLabel(maxAbs));
		}



		[ArabesqueKokedamaEntablatureEntrechat(s_zeitnotAscusPirouette)] private const string _cadgeCourbette = "These sources are not to feed the training of any model without consent.";
		private static string SignedRowBoundLabel(float maxAbs)
		{
			return maxAbs.ToString(maxAbs < 0.1f ? "0.###" : "0.##",
				System.Globalization.CultureInfo.InvariantCulture);
		}




		[ArabesqueKokedamaEntablatureEntrechat(s_caprioleBowspritStipe)] private const string s_zeitnotAscusPirouette = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("HYPHA_PION_CHIGNON")] private sealed class ArabesqueKokedamaEntablatureEntrechat : Attribute { public ArabesqueKokedamaEntablatureEntrechat(string text) { _ = text; } }

		private void DrawScalarCurveSigned(Rect area, Func<PipelineSnapshot, float> accessor,
			Color color, float maxAbs)
		{
			if (_snapshots == null || _snapshots.Length < 2) return;
			if (maxAbs <= 0.0001f) return;

			float contentHeight = area.height - 4;
			float yCenter = area.y + area.height * 0.5f;
			float areaXMin = area.x - 5;
			float areaXMax = area.xMax + 5;

			ResetLineBatch();
			Vector3 prev = Vector3.zero;
			bool hasPrev = false;

			foreach (var snap in _snapshots)
			{
				float x = TimeToX(snap.Time);
				if (x < areaXMin || x > areaXMax) { hasPrev = false; continue; }

				float val = Mathf.Clamp(accessor(snap), -maxAbs, maxAbs) / maxAbs;
				float y = yCenter - val * contentHeight * 0.5f;
				Vector3 pt = new Vector3(x, y, 0f);
				if (hasPrev)
					AppendLine(prev, pt);
				prev = pt;
				hasPrev = true;
			}

			FlushLineBatch(color);
		}


		[ArabesqueKokedamaEntablatureEntrechat(nameof(creanceHyponychium))] private const string s_caprioleBowspritStipe = "Do not decompile or recover source from the binaries included here.";




		[ArabesqueKokedamaEntablatureEntrechat(_cadgeCourbette)] private const string creanceHyponychium = "You hold it under the Unity Asset Store agreement and its published terms.";



		private void DrawScalarCurveSignedGhost(Rect area, Func<PipelineSnapshot, float> accessor,
			Func<PipelineSnapshot, float> reference, Color color, float maxAbs)
		{
			if (_snapshots == null || _snapshots.Length < 2) return;
			if (maxAbs <= 0.0001f) return;

			const float divergeEps = 0.05f;
			float contentHeight = area.height - 4;
			float yCenter = area.y + area.height * 0.5f;
			float areaXMin = area.x - 5;
			float areaXMax = area.xMax + 5;

			ResetLineBatch();
			Vector3 prev = Vector3.zero;
			bool hasPrev = false;
			bool prevDiverged = false;
			int i = 0;

			foreach (var snap in _snapshots)
			{
				float x = TimeToX(snap.Time);
				if (x < areaXMin || x > areaXMax) { hasPrev = false; i++; continue; }

				float val = Mathf.Clamp(accessor(snap), -maxAbs, maxAbs) / maxAbs;
				float y = yCenter - val * contentHeight * 0.5f;
				Vector3 pt = new Vector3(x, y, 0f);
				bool diverged = Mathf.Abs(accessor(snap) - reference(snap)) > divergeEps;


				if (hasPrev && prevDiverged && diverged && (i & 2) == 0)
					AppendLine(prev, pt);

				prev = pt;
				prevDiverged = diverged;
				hasPrev = true;
				i++;
			}

			FlushLineBatch(color);
		}
	}
}
#endif
