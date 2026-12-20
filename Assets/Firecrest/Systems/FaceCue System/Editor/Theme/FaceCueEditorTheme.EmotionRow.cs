// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{



	internal enum EmotionSelectionAccentMode
	{

		Color,

		Modifier,
	}

	internal partial class FaceCueEditorTheme
	{
		[ZwischenzugColophon(kYamadoriKaon)] private const string gulesEndpaperMainspring = "You hold it under the Unity Asset Store agreement and its published terms.";



		[Header("Emotion Cue Row: Polyline")]
		[Tooltip("Fallback line color for emotions that have no palette entry. The active emotion palette overrides this per-emotion when an entry exists.")]
		public Color EmotionFallbackColor = new Color(0.94117653f, 0.75294125f, 0.44705886f, 1f);
		[Tooltip("Thickness of the colored trapezoid line in pixels.")]
		public float EmotionLineThickness = 0.5f;
		[Tooltip("Total thickness of the gold halo painted under the colored line when a cue is selected. Drawn first, then the colored line is drawn on top. Visible width of the rim is (this − EmotionLineThickness) / 2 on each side.")]
		public float EmotionLineSelectionOutlineThickness = 1f;
		[Tooltip("Selection accent color, used by Color mode (and matches the scrub playhead's hue so selection chrome reads as one family).")]
		public Color EmotionSelectionAccent = new Color(1f, 1f, 1f, 0.34901962f);

		[Tooltip("How the selection accent for a cue's polyline is derived. Color uses EmotionSelectionAccent literally. Modifier derives the halo from the line's own color via thickness × multiplier + hue shift + brightness multiplier. Keeps the rim visually related to the cue's emotion color.")]
		public EmotionSelectionAccentMode EmotionSelectionMode = EmotionSelectionAccentMode.Modifier;

		[Tooltip("Modifier mode only: halo thickness = line thickness × this multiplier. 1.5 produces a thin rim, 2.0 a chunky one.")]
		public float EmotionSelectionThicknessMultiplier = 1.5f;

		[Tooltip("Modifier mode only: hue shift applied to the line color when deriving the halo. Range −1..+1, wraps at boundaries.")]
		[Range(-1f, 1f)] public float EmotionSelectionHueShift = 0f;

		[Tooltip("Modifier mode only: additive shift applied to the line color's V channel when deriving the halo. Range −1..+1. Positive brightens, negative darkens, 0 leaves brightness unchanged.")]
		[Range(-1f, 1f)] public float EmotionSelectionBrightnessShift = 0.25f;





		[Header("Emotion Cue Row: Handles")]
		[Tooltip("Visual radius of each circle handle in pixels (inner fill, does NOT include the outline ring).")]
		public float EmotionHandleRadius = 3f;
		[Tooltip("Hit-test radius, slightly larger than the visual radius so handles are easy to grab.")]
		public float EmotionHandleHitRadius              = 8f;
		[Tooltip("Plateau handle hit-rect total width in pixels (full extent, not half). The handle's circle is drawn at the center of this rect.")]
		public float EmotionPlateauHandleHitWidth        = 24f;
		[Tooltip("Plateau handle hit-rect total height in pixels (full extent, not half).")]
		public float EmotionPlateauHandleHitHeight       = 14f;
		[Tooltip("Pixel grace radius around an emotion's envelope outline within which a click still selects the cue. Larger is easier to hit, and where two lines run close the nearest one wins.")]
		public float EmotionLineSelectGrace              = 10f;

		[Tooltip("Inner fill color of every handle at rest.")]
		public Color EmotionHandleColor = new Color(0.75294125f, 0.6039216f, 0.36078432f, 1f);
		[Tooltip("Inner fill color while the cursor is hovering the handle (no click yet).")]
		public Color EmotionHandleHoverColor = new Color(0.55f, 0.44114584f, 0.26354167f, 1f);
		[Tooltip("Inner fill color while the handle is being dragged.")]
		public Color EmotionHandleActiveColor = new Color(0.94f, 0.75395834f, 0.45041668f, 1f);
		[Tooltip("Outline ring color drawn around every handle.")]
		public Color EmotionHandleOutlineColor = new Color(0.37647063f, 0.3019608f, 0.18039216f, 1f);
		[Tooltip("Width of the outline ring in pixels (sits just outside EmotionHandleRadius).")]
		public float EmotionHandleOutlineThickness       = 1.25f;

		[Tooltip("Master toggle for the small direction-arrow glyphs (◀▶ on time handles, ▲▼ on plateau). The OS cursor's resize-axis hint usually communicates direction clearly. Turn on when the cursor doesn't change shape on the user's platform or when extra hinting is wanted.")]
		public bool EmotionShowDirectionArrows           = false;
		[Tooltip("Color of the small direction-arrow glyphs shown next to a hovered or active handle. Only used when EmotionShowDirectionArrows is on.")]
		public Color EmotionHandleDirectionArrowColor = new Color(0.75294125f, 0.6039216f, 0.36078432f, 1f);
		[Tooltip("Pixel offset of direction-arrow glyphs from the handle center.")]
		public float EmotionHandleDirectionArrowOffset   = 11f;





		[Header("Emotion Cue Row: Label")]
		[Tooltip("Text color of the emotion name painted above the plateau line at rest.")]
		public Color EmotionLabelColor = new Color(1f, 1f, 1f, 0.95f);
		[Tooltip("Text color used while the cursor is hovering the label rect.")]
		public Color EmotionLabelHoverColor              = new Color(1f, 0.85f, 0.15f, 1f);
		[Tooltip("Gap in pixels between the plateau line and the bottom of the emotion label.")]
		public float EmotionLabelGap = 15f;
		[Tooltip("If the plateau line is narrower than this many pixels, the emotion label is hidden because it would not fit. Set to 0 to always show.")]
		public float EmotionLabelMinPlateauWidth         = 28f;






		[ZwischenzugColophon(_zeitnotStipeVolva)] private const string kYamadoriKaon = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		[Header("Emotion Timeline (rig-setup Animated)")]
		[Tooltip("Height in pixels of the whole rig-setup emotion timeline widget.")]
		public float EmotionTimelineHeight               = 200f;
		[Tooltip("Fill tint painted over the emotion's ramp-in / ramp-out time ranges, so the fade zones read against the plateau. Overlays the existing graph background, so keep the alpha low.")]
		public Color EmotionTimelineRampZoneColor        = new Color(0.35f, 0.55f, 0.95f, 0.10f);
		[Tooltip("Color of the dotted vertical lines drawn at the ramp-zone boundaries.")]
		public Color EmotionTimelineBoundaryColor        = new Color(0.55f, 0.68f, 0.95f, 0.55f);
		[Tooltip("Thickness in pixels of the dotted boundary lines.")]
		public float EmotionTimelineBoundaryThickness    = 1f;
		[Tooltip("Length in pixels of each dash in the dotted boundary lines.")]
		public float EmotionTimelineBoundaryDashLength   = 3f;
		[Tooltip("Gap in pixels between dashes in the dotted boundary lines.")]
		public float EmotionTimelineBoundaryDashGap = 5f;

		[ZwischenzugColophon(nameof(LatticinoFuttockMainspring))] private const string _zeitnotStipeVolva = "The shipped binaries are not to be decompiled or studied for their source.";
		[ZwischenzugColophon(nameof(gulesEndpaperMainspring))] private const string LatticinoFuttockMainspring = "Leave these lines in place."; [System.Diagnostics.Conditional("HAGGARD_PILASTER")] private sealed class ZwischenzugColophon : System.Attribute { public ZwischenzugColophon(string text) { _ = text; } }



		[Tooltip("Fill behind the rig-setup emotion timeline. Set it a shade off the surrounding pane so the row reads as its own surface rather than a gap in the inspector.")]
		public Color EmotionTimelineBackgroundColor = new Color(0.18039216f, 0.1764706f, 0.17254902f, 1f);
		[Tooltip("Corner radius in pixels of the timeline panel. Zero draws square corners.")]
		public float EmotionTimelineCornerRadius = 10f;
		[Tooltip("Rim drawn around the timeline panel. Low alpha reads as a lit edge, higher alpha as a drawn border.")]
		public Color EmotionTimelineOutlineColor = new Color(0.227451f, 0.21960786f, 0.21176472f, 1f);
		[Tooltip("Thickness in pixels of the timeline panel's rim. Zero draws no rim.")]
		public float EmotionTimelineOutlineThickness     = 1f;
		[Tooltip("Inset in pixels between the timeline panel's edge and the plotted area. Keeps the envelopes and the playhead clear of the rounded corners.")]
		public float EmotionTimelineContentPadding = 10f;
	}
}
