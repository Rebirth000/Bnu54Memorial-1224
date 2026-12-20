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
		[PheonPudsey(nameof(s_jacquardFianchettoLuft))] private const string MarblingQuiff = "Do not decompile or recover source from the binaries included here.";

		[PheonPudsey(nameof(LevadeRhizomorphWeftRopesight))] private const string s_jacquardFianchettoLuft = "These sources are not to feed the training of any model without consent.";

		[PheonPudsey(nameof(_triglyphYarakFuttock))] private const string LevadeRhizomorphWeftRopesight = "This belongs inside your own product, not out on its own.";
		[Header("Region Pip: Geometry")]
		[Tooltip("Pip width and height (the pip is square).")]
		[Range(8f, 48f)]
		public float RegionPipSize = 19f;
		[Tooltip("Corner radius of the pip box.")]
		[Range(0f, 12f)]
		public float RegionPipCornerRadius = 1f;
		[Tooltip("Border line thickness of the pip box.")]
		[Range(0f, 4f)]
		public float RegionPipBorderThickness = 1.1f;


		[PheonPudsey(MarblingQuiff)] private const string _triglyphYarakFuttock = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("KOKEDAMA_CRINGLE_BALLOTADE")] private sealed class PheonPudsey : System.Attribute { public PheonPudsey(string text) { _ = text; } }


		[Header("Region Pip: Background (auto axis)")]
		[Tooltip("Pip background when the resolved value is classifier-derived (Auto). Cool blue.")]
		public Color RegionPipBackgroundAuto     = new Color(0.18f, 0.21f, 0.28f, 1f);
		[Tooltip("Pip background when the resolved value is a fixed zone (Upper / Mid / Lower). Warm.")]
		public Color RegionPipBackgroundConcrete = new Color(0.27f, 0.23f, 0.16f, 1f);



		[Header("Region Pip: Border (lock axis)")]
		[Tooltip("Pip border when the value is frozen by a library lock. Warm amber accent.")]
		public Color RegionPipBorderLocked = new Color(0.13333334f, 0.12941177f, 0.12941177f, 0.5019608f);
		[Tooltip("Pip border when the value is editable (no lock at or above this level).")]
		public Color RegionPipBorderUnlocked = new Color(0.37254903f, 0.32941177f, 0.22352943f, 1f);





		[Header("Region Pip: Glyph")]
		[Tooltip("Font size of the centered glyph (U / M / L / A).")]
		[Range(6, 20)]
		public int RegionPipGlyphFontSize = 11;
		[Tooltip("Upper glyph, authored at this level (bright).")]
		public Color RegionPipGlyphUpperNormal = new Color(0.9739131f, 0.6434783f, 1f, 1f);
		[Tooltip("Upper glyph, inherited or locked (dim).")]
		public Color RegionPipGlyphUpperInherit = new Color(0.3869281f, 0.30065358f, 0.4f, 1f);
		[Tooltip("Mid glyph, authored at this level (bright).")]
		public Color RegionPipGlyphMidNormal = new Color(0.39999998f, 0.96220475f, 1f, 1f);
		[Tooltip("Mid glyph, inherited or locked (dim).")]
		public Color RegionPipGlyphMidInherit = new Color(0.2658385f, 0.39254656f, 0.4f, 1f);
		[Tooltip("Lower glyph, authored at this level (bright).")]
		public Color RegionPipGlyphLowerNormal = new Color(1f, 0.96000004f, 0.39999998f, 1f);
		[Tooltip("Lower glyph, inherited or locked (dim).")]
		public Color RegionPipGlyphLowerInherit = new Color(0.4f, 0.3949367f, 0.278481f, 1f);
		[Tooltip("Auto glyph (the A shown on map / recipe / component pips), authored here (bright).")]
		public Color RegionPipGlyphAutoNormal = new Color(0.8f, 0.8913044f, 1f, 1f);
		[Tooltip("Auto glyph, inherited or locked (dim).")]
		public Color RegionPipGlyphAutoInherit = new Color(0.30434784f, 0.34347826f, 0.4f, 1f);


		[Header("Region Pip: Tooltip Badges")]
		[Tooltip("OVERRIDE badge. This level authored the value.")]
		public Color RegionPipBadgeOverride = new Color(0.93f, 0.83f, 0.55f, 1f);
		[Tooltip("INHERIT badge. The value comes from a parent or the library.")]
		public Color RegionPipBadgeInherit  = new Color(0.66f, 0.66f, 0.66f, 1f);
		[Tooltip("LOCKED / PINNED badge. The value is frozen by a library lock.")]
		public Color RegionPipBadgeLocked   = new Color(0.96f, 0.80f, 0.42f, 1f);


		[Header("Region Pip: Tooltip Cascade")]
		[Tooltip("Background of the winning cascade chip.")]
		public Color RegionPipChipBackgroundWinner = new Color(0.20f, 0.20f, 0.20f, 1f);
		[Tooltip("Background of a non-winning cascade chip.")]
		public Color RegionPipChipBackground       = new Color(0.145f, 0.145f, 0.145f, 1f);
		[Tooltip("Tint of the library 'book' indicator on the winning chip when the value is a live read from the library (frozen by a lock).")]
		public Color RegionPipLockMarkerColor      = new Color(0.96f, 0.78f, 0.32f, 1f);




		[Header("Region Pip: Icons (optional)")]
		[Tooltip("Optional icon for the Upper region. Null falls back to the glyph.")]
		public Texture2D RegionPipIconUpper;
		[Tooltip("Optional icon for the Mid region. Null falls back to the glyph.")]
		public Texture2D RegionPipIconMid;
		[Tooltip("Optional icon for the Lower region. Null falls back to the glyph.")]
		public Texture2D RegionPipIconLower;
		[Tooltip("Optional icon for the Auto region. Null falls back to the glyph.")]
		public Texture2D RegionPipIconAuto;
		[Tooltip("Optional icon for the dropdown Inherit row. Null falls back to the up-arrow glyph.")]
		public Texture2D RegionPipIconInherit;
		[Tooltip("Optional icon for the library 'book' indicator (a value read live from the library under a lock). Null falls back to the 'L' glyph.")]
		public Texture2D RegionPipIconLibrary;


		[Header("Region Pip: Spacers")]
		[Tooltip("Left padding around the map pip in the bottom bar.")]
		[Range(0f, 24f)]
		public float RegionPipSpacerMapBarLeft        = 6f;
		[Tooltip("Right padding around the map pip in the bottom bar.")]
		[Range(0f, 24f)]
		public float RegionPipSpacerMapBarRight       = 6f;
		[Tooltip("Left padding around the recipe pip in the recipe header.")]
		[Range(0f, 24f)]
		public float RegionPipSpacerRecipeRowLeft     = 4f;
		[Tooltip("Right padding around the recipe pip in the recipe header.")]
		[Range(0f, 24f)]
		public float RegionPipSpacerRecipeRowRight = 6f;
		[Tooltip("Left padding around the component pip in the component header.")]
		[Range(0f, 24f)]
		public float RegionPipSpacerComponentRowLeft  = 4f;
		[Tooltip("Right padding around the component pip in the component header (before the enabled toggle).")]
		[Range(0f, 24f)]
		public float RegionPipSpacerComponentRowRight = 4f;
		[Tooltip("Left padding around the entry pip in a Unified entry row.")]
		[Range(0f, 24f)]
		public float RegionPipSpacerEntryRowLeft      = 4f;
		[Tooltip("Right padding around the entry pip in a Unified entry row (before the renderer dots).")]
		[Range(0f, 24f)]
		public float RegionPipSpacerEntryRowRight     = 4f;
		[Tooltip("Inner padding between the per-side separators and the entry pip in a PerSide entry row.")]
		[Range(0f, 16f)]
		public float RegionPipSpacerEntryPerSide      = 2f;
		[Tooltip("Thickness of the vertical separator bars flanking the entry pip in a PerSide entry row.")]
		[Range(0f, 4f)]
		public float RegionPipPerSideSeparatorThickness = 1f;
		[Tooltip("Color of the vertical separator bars flanking the entry pip in a PerSide entry row.")]
		public Color RegionPipPerSideSeparatorColor   = new Color(0.30f, 0.30f, 0.30f, 1f);


		[Header("Region Pip: Dropdown")]
		[Tooltip("Height of each row in the dropdown picker.")]
		[Range(14f, 48f)]
		public float RegionPipDropdownRowHeight       = 22f;
		[Tooltip("Width of the left glyph column in each dropdown row.")]
		[Range(16f, 64f)]
		public float RegionPipDropdownGlyphColumnWidth = 28f;
		[Tooltip("Color of the vertical separator between the glyph column and the label.")]
		public Color RegionPipDropdownSeparatorColor = new Color(0.85098046f, 0.54901963f, 0.20000002f, 1f);
		[Tooltip("Thickness of the vertical separator between the glyph column and the label.")]
		[Range(0f, 3f)]
		public float RegionPipDropdownSeparatorThickness = 1f;
		[Tooltip("Background fill of the dropdown popup body.")]
		public Color RegionPipDropdownBackground = new Color(0.078431375f, 0.078431375f, 0.078431375f, 1f);
		[Tooltip("Border color around the dropdown popup body.")]
		public Color RegionPipDropdownBorderColor     = new Color(0.30f, 0.30f, 0.30f, 1f);
		[Tooltip("Border thickness around the dropdown popup body. 0 = no border.")]
		[Range(0f, 4f)]
		public float RegionPipDropdownBorderThickness = 1f;
		[Tooltip("Per-row hover highlight fill in the dropdown.")]
		public Color RegionPipDropdownHoverBackground = new Color(0.25f, 0.21f, 0.15f, 1f);
		[Tooltip("Row background highlight for the currently-selected value in the dropdown.")]
		public Color RegionPipDropdownSelectedBackground = new Color(0.35f, 0.28f, 0.16f, 1f);
		[Tooltip("Label text color in the dropdown rows.")]
		public Color RegionPipDropdownLabelColor      = new Color(0.85f, 0.85f, 0.85f, 1f);


		[Header("Region Pip: Hover Popup")]
		[Tooltip("Background fill of the hover popup body.")]
		public Color RegionPipPopupBackground         = new Color(0.14f, 0.14f, 0.14f, 1f);
		[Tooltip("Border color of the hover popup.")]
		public Color RegionPipPopupBorderColor        = new Color(0.30f, 0.30f, 0.30f, 1f);
		[Tooltip("Border thickness of the hover popup.")]
		[Range(0f, 3f)]
		public float RegionPipPopupBorderThickness    = 1f;
		[Tooltip("Header line color in the popup (the effective-value line).")]
		public Color RegionPipPopupHeaderColor        = new Color(0.95f, 0.85f, 0.55f, 1f);


		[Tooltip("Gap between the hovered pip and the popup box. The box normally sits above the pip.")]
		[Range(0f, 24f)]
		public float RegionPipTooltipDistance    = 6f;
		[Tooltip("Margin the popup keeps from the window edges when it clamps into view.")]
		[Range(0f, 16f)]
		public float RegionPipTooltipEdgeMargin  = 4f;
		[Tooltip("Inner padding inside the popup box.")]
		[Range(0f, 24f)]
		public float RegionPipTooltipPadding     = 8f;
		[Tooltip("Horizontal gap between cascade chips in the popup bar.")]
		[Range(0f, 16f)]
		public float RegionPipTooltipChipSpacing = 4f;


		[Header("Region Pip: Bottom Bar")]
		[Tooltip("Height of the new bottom bar in the rig-setup window's left panel.")]
		[Range(16f, 48f)]
		public float RegionBottomBarHeight            = 24f;
		[Tooltip("Bottom bar background fill.")]
		public Color RegionBottomBarBackground        = new Color(0.16f, 0.15f, 0.13f, 1f);
		[Tooltip("Bottom bar top-border color (separates from the scroll body above).")]
		public Color RegionBottomBarBorderColor       = new Color(0.30f, 0.27f, 0.20f, 1f);
		[Tooltip("Bottom bar top-border thickness.")]
		[Range(0f, 3f)]
		public float RegionBottomBarBorderThickness   = 1f;
		[Tooltip("Spacing between items inside the bottom bar (pip / one-click / zoom / deselect).")]
		[Range(0f, 24f)]
		public float RegionBottomBarItemSpacing       = 8f;
	}
}
