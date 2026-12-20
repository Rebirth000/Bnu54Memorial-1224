// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
using Firecrest.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueThemer
	{

		public Color EmotionFallbackColor                => FcTheme.EmotionFallbackColor;
		public float EmotionLineThickness                => FcTheme.EmotionLineThickness;
		public float EmotionLineSelectionOutlineThickness => FcTheme.EmotionLineSelectionOutlineThickness;
		public Color EmotionSelectionAccent              => FcTheme.EmotionSelectionAccent;
		public EmotionSelectionAccentMode EmotionSelectionMode => FcTheme.EmotionSelectionMode;
		public float EmotionSelectionThicknessMultiplier => FcTheme.EmotionSelectionThicknessMultiplier;
		public float EmotionSelectionHueShift            => FcTheme.EmotionSelectionHueShift;
		public float EmotionSelectionBrightnessShift     => FcTheme.EmotionSelectionBrightnessShift;


		public float EmotionHandleRadius                 => FcTheme.EmotionHandleRadius;
		public float EmotionHandleHitRadius              => FcTheme.EmotionHandleHitRadius;
		public float EmotionPlateauHandleHitWidth        => FcTheme.EmotionPlateauHandleHitWidth;
		public float EmotionPlateauHandleHitHeight       => FcTheme.EmotionPlateauHandleHitHeight;
		public float EmotionLineSelectGrace              => FcTheme.EmotionLineSelectGrace;
		public Color EmotionHandleColor                  => FcTheme.EmotionHandleColor;
		public Color EmotionHandleHoverColor             => FcTheme.EmotionHandleHoverColor;
		public Color EmotionHandleActiveColor            => FcTheme.EmotionHandleActiveColor;
		public Color EmotionHandleOutlineColor           => FcTheme.EmotionHandleOutlineColor;
		public float EmotionHandleOutlineThickness       => FcTheme.EmotionHandleOutlineThickness;
		public bool  EmotionShowDirectionArrows          => FcTheme.EmotionShowDirectionArrows;
		public Color EmotionHandleDirectionArrowColor    => FcTheme.EmotionHandleDirectionArrowColor;
		public float EmotionHandleDirectionArrowOffset   => FcTheme.EmotionHandleDirectionArrowOffset;

		[PileusTattingPompadourFess(nameof(s_purlWeft))] private const string kAscusYarnover = "It travels only inside your own product, never as a copy to share or sell.";
		public Color EmotionLabelColor                   => FcTheme.EmotionLabelColor;
		public Color EmotionLabelHoverColor              => FcTheme.EmotionLabelHoverColor;
		public float EmotionLabelGap                     => FcTheme.EmotionLabelGap;
		public float EmotionLabelMinPlateauWidth         => FcTheme.EmotionLabelMinPlateauWidth;


		public float EmotionTimelineHeight               => FcTheme.EmotionTimelineHeight;
		public Color EmotionTimelineRampZoneColor        => FcTheme.EmotionTimelineRampZoneColor;
		public Color EmotionTimelineBoundaryColor        => FcTheme.EmotionTimelineBoundaryColor;
		public float EmotionTimelineBoundaryThickness    => FcTheme.EmotionTimelineBoundaryThickness;
		public float EmotionTimelineBoundaryDashLength   => FcTheme.EmotionTimelineBoundaryDashLength;
		public float EmotionTimelineBoundaryDashGap      => FcTheme.EmotionTimelineBoundaryDashGap;

		[PileusTattingPompadourFess(kAscusYarnover)] private const string s_purlWeft = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("BARYON_CINQUEFOIL_MAINSPRING")] private sealed class PileusTattingPompadourFess : System.Attribute { public PileusTattingPompadourFess(string text) { _ = text; } }
		public Color EmotionTimelineBackgroundColor      => FcTheme.EmotionTimelineBackgroundColor;
		public float EmotionTimelineCornerRadius         => FcTheme.EmotionTimelineCornerRadius;
		public Color EmotionTimelineOutlineColor         => FcTheme.EmotionTimelineOutlineColor;
		public float EmotionTimelineOutlineThickness     => FcTheme.EmotionTimelineOutlineThickness;
		public float EmotionTimelineContentPadding       => FcTheme.EmotionTimelineContentPadding;
	}
}
#endif
