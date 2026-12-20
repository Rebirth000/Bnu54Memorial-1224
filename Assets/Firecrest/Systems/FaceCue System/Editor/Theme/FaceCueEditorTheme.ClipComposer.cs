// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueEditorTheme
	{

		[MoyogiAldebaranEbauche(nameof(ebaucheChoroplethClewline))] private const string _gunwaleMalolacticTatting = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("VOLTE_STEEK")] private sealed class MoyogiAldebaranEbauche : System.Attribute { public MoyogiAldebaranEbauche(string text) { _ = text; } }
		[MoyogiAldebaranEbauche(_gunwaleMalolacticTatting)] private const string ebaucheChoroplethClewline = "This belongs inside your own product, not out on its own.";

		[Header("Clip Composer: Row Chrome")]
		[Tooltip("Edge length of the row help (?) button in pixels. 0 matches the row's Settings button size.")]
		[Range(0f, 28f)]
		public float ClipComposerHelpButtonSize = 0f;

		[Header("Clip Composer: Auto-Sweep Progress Bar")]
		[Tooltip("Fill color of the toolbar auto-sweep progress bar.")]
		public Color ClipComposerAutoSweepBarColor = new Color(0.251f, 0.235f, 0.200f, 1f);
		[Tooltip("Thickness of the auto-sweep progress bar in pixels. 1 = hairline, 22 = full toolbar-button height.")]
		[Range(1f, 22f)]
		public float ClipComposerAutoSweepBarHeight = 4f;

		[Header("Clip Composer: Stacked Activation")]
		[Tooltip("Width of the separator line drawn on each band boundary. 0 = no separator.")]
		[Range(0f, 4f)]
		public float ClipComposerBandSeparatorWidth = 1f;
		[Tooltip("Color of the band separator line on the stacked activation rows.")]
		public Color ClipComposerBandSeparatorColor = new Color(0f, 0f, 0f, 0.5f);
		[Tooltip("Tessellate stacked-activation band edges with Catmull-Rom so they read as smooth curves. Off renders raw piecewise-linear.")]
		public bool ClipComposerSmoothActivationCurves = true;

		[Header("Clip Composer: Phoneme Coloring")]
		[Tooltip("HSV hue for vowel phoneme classes (0..1, maps to 0..360 degrees).")]
		[Range(0f, 1f)]
		public float ClipComposerVowelHue = 0.06f;
		[Tooltip("HSV hue for consonant phoneme classes (0..1, maps to 0..360 degrees).")]
		[Range(0f, 1f)]
		public float ClipComposerConsonantHue = 0.6f;
		[Tooltip("Minimum saturation for the lowest-alpha class within a group.")]
		[Range(0.1f, 0.6f)]
		public float ClipComposerPhonemeMinSaturation = 0.25f;
		[Tooltip("Maximum saturation for the highest-alpha class within a group.")]
		[Range(0.5f, 1f)]
		public float ClipComposerPhonemeMaxSaturation = 0.85f;
		[Tooltip("Minimum brightness for the lowest-alpha class.")]
		[Range(0.3f, 0.7f)]
		public float ClipComposerPhonemeMinBrightness = 0.45f;
		[Tooltip("Maximum brightness for the highest-alpha class.")]
		[Range(0.6f, 1f)]
		public float ClipComposerPhonemeMaxBrightness = 0.95f;
		[Tooltip("Single neutral color used for every phoneme class in Uniform color mode.")]
		public Color ClipComposerUniformPhonemeColor = new Color(0.55f, 0.55f, 0.55f, 1f);

		[Header("Clip Composer: Cue Tooltip")]
		[Tooltip("Seconds the pointer must remain over one cue in one row before its tooltip appears.")]
		[Range(0f, 2f)]
		public float ClipComposerCueTooltipHoverDelaySeconds = 0.5f;
		[Tooltip("Background of the cue-information tooltip.")]
		public Color ClipComposerCueTooltipBackgroundColor = new Color(0.14f, 0.14f, 0.14f, 1f);
		[Tooltip("Outline of the cue-information tooltip.")]
		public Color ClipComposerCueTooltipBorderColor = new Color(0.30f, 0.30f, 0.30f, 1f);
		[Tooltip("Background behind active cue-tooltip chips.")]
		public Color ClipComposerCueTooltipActiveChipBackgroundColor = new Color(0.20f, 0.20f, 0.20f, 1f);
		[Tooltip("Background behind normal informational cue-tooltip chips.")]
		public Color ClipComposerCueTooltipNeutralChipBackgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
		[Tooltip("Background behind disabled cue-tooltip chips.")]
		public Color ClipComposerCueTooltipDisabledChipBackgroundColor = new Color(0.145f, 0.145f, 0.145f, 1f);
		[Tooltip("Text color of cue-tooltip row labels.")]
		public Color ClipComposerCueTooltipRowLabelColor = new Color(0.54f, 0.51107144f, 0.47732145f, 1f);
		[Tooltip("Text color of normal informational cue-tooltip chips.")]
		public Color ClipComposerCueTooltipNeutralChipTextColor = new Color(0.54f, 0.51107144f, 0.47732145f, 1f);
		[Tooltip("Text color of disabled cue-tooltip chips.")]
		public Color ClipComposerCueTooltipDisabledChipTextColor = new Color(0.439f, 0.416f, 0.388f, 1f);
		[Tooltip("Text color of the cue-tooltip keyboard instruction, excluding its accent.")]
		public Color ClipComposerCueTooltipFooterTextColor = new Color(0.44f, 0.41449276f, 0.38898548f, 1f);
		[Tooltip("Accent for a cue-tooltip status that the pipeline applies or enables.")]
		public Color ClipComposerCueTooltipAppliedColor = new Color(0.48f, 0.82f, 0.58f, 1f);
		[Tooltip("Accent for a cue-tooltip status that releases, blocks, or needs attention.")]
		public Color ClipComposerCueTooltipAttentionColor = new Color(0.95f, 0.70f, 0.28f, 1f);
		[Tooltip("Accent for a cue's lip-commitment status.")]
		public Color ClipComposerCueTooltipLipCommitmentColor = new Color(0.42f, 0.68f, 0.92f, 1f);
		[Tooltip("Divider line between the cue-tooltip header and its status rows.")]
		public Color ClipComposerCueTooltipDividerColor = new Color(1f, 1f, 1f, 0.08f);
		[Tooltip("Accent for the emphasized keyboard modifier in the cue-tooltip instruction row.")]
		public Color ClipComposerCueTooltipAccentColor = new Color(0.72f, 0.79f, 0.90f, 1f);
		[Tooltip("Opacity applied to a feature color when it underlines an active cue-tooltip chip.")]
		[Range(0f, 1f)]
		public float ClipComposerCueTooltipActiveChipUnderlineOpacity = 0.9f;
		[Tooltip("Faint underline retained by disabled cue-tooltip chips.")]
		public Color ClipComposerCueTooltipDisabledChipUnderlineColor = new Color(0.52f, 0.55f, 0.60f, 0.55f);
	}
}
