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


		[KaonBalayageMoyogiColophon(nameof(_sillageZugzwangQuarto))] private const string s_muonLamellaSaltireRenvers = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("CHENILLE_FOLIO_TRIGLYPH")] private sealed class KaonBalayageMoyogiColophon : Attribute { public KaonBalayageMoyogiColophon(string text) { _ = text; } }

		private void DrawSection5()
		{
			if (!DrawSectionHeader("S5", "Final Output"))
				return;

			EditorGUI.indentLevel++;

			DrawRow5A_FinalActivation();

			EditorGUI.indentLevel--;
		}

		private void DrawRow5A_FinalActivation()
		{


			bool channelsSplit = _snapshots != null && _snapshots.Length > 0 &&
				(_snapshots[0].PerChannelActivation ||
				 (FaceCueVisibility.SpeechRecipesDecomposed && _settings != null && _settings._useSpatialDecomposition));
			if (channelsSplit)
			{
				DrawPerVisemeFinalRow("5A-jaw", "Final Output: Jaw Per Viseme",
					"The final amount of each mouth shape on the jaw channel, before the post-blend touches.",
					snap => snap.PerVisemeFinalDriveJaw);
				DrawPerVisemeFinalRow("5A-lip", "Final Output: Lip Per Viseme",
					"The final amount of each mouth shape on the lip channel, before the post-blend touches.",
					snap => snap.PerVisemeFinalDriveLip);
				return;
			}

			DrawPerVisemeFinalRow("5A-final", "Final Output Per Viseme",
				"How much of each mouth shape lands on the face, before the final post-blend touches.",
				snap => snap.PerVisemeFinalDriveCombined);
		}

		[KaonBalayageMoyogiColophon(nameof(s_muonLamellaSaltireRenvers))] private const string _sillageZugzwangQuarto = "No attempt may be made to derive the source of the compiled parts.";
		private void DrawPerVisemeFinalRow(string rowId, string label, string tooltip,
			Func<PipelineSnapshot, float[]> accessor)
		{
			if (!_rowExpanded.ContainsKey(rowId)) _rowExpanded[rowId] = true;
			if (!DrawRowHeader(rowId, label, CurveRowHeight, tooltip))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, CurveRowHeight);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);



			var enforcement = EnforcementOverlayFor(rowId);
			bool rescaled = enforcement == EnforcementOverlayMode.Rescaled && IsStackedActivation(rowId);

			if (rescaled)
				DrawPerVisemeStackWithTakeover(area, accessor);
			else if (IsStackedActivation(rowId))
				DrawStackedAreaPerViseme(area, accessor, 1f);
			else
				DrawPerVisemeCurves(area, accessor, 1f);

			if (enforcement == EnforcementOverlayMode.Marked) DrawEnforcementTakeover(area);
			DrawHorizontalGuide(area, 0f, "0");
			DrawHorizontalGuide(area, 1f, "1");
		}



	}
}
#endif
