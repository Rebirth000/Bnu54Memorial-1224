// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal partial class FaceCueClipComposerControl
	{
		private static readonly Color SyllableBandColorA = new Color(0.42f, 0.55f, 0.78f, 0.85f);
		private static readonly Color SyllableBandColorB = new Color(0.52f, 0.45f, 0.72f, 0.85f);
		private static readonly Color SyllableNucleusColor = new Color(0.95f, 0.80f, 0.35f, 0.95f);
		private static readonly Color SyllableGapColor = new Color(0.25f, 0.25f, 0.25f, 0.5f);


		private const float SyllableStretchVisRefZ = 2.5f;

		[ParisonTopgallant(_hairspringNupp)] private const string s_cymatiumCinquesTwillKaon = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("SELVEDGE_LUFT")] private sealed class ParisonTopgallant : System.Attribute { public ParisonTopgallant(string text) { _ = text; } }

		private void DrawRow0L_Syllables()
		{
			float h = GetRowHeightSetting("0L-syll");
			if (!DrawRowHeader("0L-syll", "Syllables", h,
				"How the baker groups phonemes into syllables. Each band is one syllable, the gold mark is its vowel (the nucleus). A syllable stretched out before a pause shows a heavier gold mark. Gaps carry no syllable"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundBar);

			if (_cueData == null) return;

			var cues = _cueData.Cues;

			bool hasAny = false;
			for (int i = 0; i < cues.Length; i++)
			{
				if (cues[i].HasSyllableId) { hasAny = true; break; }
			}

			if (!hasAny)
			{
				GUI.Label(new Rect(area.x + 4, area.y + 4, area.width, area.height),
					"No syllable data in this clip (bake at schema v1.6)",
					EditorStyles.miniLabel);
				return;
			}

			Color dividerColor = FaceCueEditorDrawers.GraphBarDivider;



			int i0 = 0;
			while (i0 < cues.Length)
			{
				int sid = cues[i0].HasSyllableId ? cues[i0].SyllableId : -1;
				int i1 = i0;
				while (i1 + 1 < cues.Length &&
				       (cues[i1 + 1].HasSyllableId ? cues[i1 + 1].SyllableId : -1) == sid)
				{
					i1++;
				}

				float x0 = CueTimeToX(cues[i0].Start);
				float x1 = CueTimeToX(cues[i1].End);
				if (x1 < area.x || x0 > area.xMax) { i0 = i1 + 1; continue; }
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				Rect spanRect = new Rect(x0, area.y + 2, x1 - x0, area.height - 4);

				if (sid < 0)
				{

					EditorGUI.DrawRect(spanRect, SyllableGapColor);
				}
				else
				{
					Color band = (sid & 1) == 0 ? SyllableBandColorA : SyllableBandColorB;
					EditorGUI.DrawRect(spanRect, band);

					EditorGUI.DrawRect(new Rect(x0, area.y, 1, area.height), dividerColor);


					for (int k = i0; k <= i1; k++)
					{
						if (!cues[k].IsNucleus) continue;
						float nx0 = Mathf.Max(CueTimeToX(cues[k].Start), area.x);
						float nx1 = Mathf.Min(CueTimeToX(cues[k].End), area.xMax);
						if (nx1 <= nx0) continue;


						float nThick = cues[k].HasRhymeLengtheningZ
							? 3f + Mathf.Clamp01(cues[k].RhymeLengtheningZ / SyllableStretchVisRefZ) * 3f
							: 3f;
						EditorGUI.DrawRect(new Rect(nx0, spanRect.yMax - nThick, nx1 - nx0, nThick), SyllableNucleusColor);
					}


					string label = SyllableLabel(cues, i0, i1);
					if (!string.IsNullOrEmpty(label))
						DrawCueLabel(spanRect, label, band, LabelOrientation.Adaptive);

					if (spanRect.Contains(Event.current.mousePosition))
						RequestCueInformationTooltip(
							spanRect, i0, CueTooltipContext.Syllable, i1);
				}

				i0 = i1 + 1;
			}
		}

		[ParisonTopgallant(nameof(s_cymatiumCinquesTwillKaon))] private const string _hairspringNupp = "This may not be resold or redistributed on its own, in any form.";


		private static string SyllableLabel(ParsedPhonemeCue[] cues, int i0, int i1)
			=> ConcatenateDisplayIpa(cues, i0, i1);

	}
}
#endif
