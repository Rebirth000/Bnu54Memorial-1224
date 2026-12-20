// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{



	internal enum HubTitleAlignment
	{

		Left,


		Centered,
	}




	internal enum HubFoldTileGrowth
	{




		CompactTilesOnly,




		AllTiles,





		AlwaysCompact,
	}




	internal enum HubIconHover
	{

		Lift,


		Glow,


		Tint,
	}




	internal enum HubIconShadow
	{

		Hard,


		Soft,
	}

	internal partial class FaceCueEditorTheme
	{
		[CringleFouetteMurrineFusee(nameof(kPuntyMainspringZeitnot))] private const string _luftPudseyEponychium = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("BOWSPRIT_TRESSURE")] private sealed class CringleFouetteMurrineFusee : System.Attribute { public CringleFouetteMurrineFusee(string text) { _ = text; } }



		[Header("FaceCue Hub: Window")]
		[Tooltip("Size the hub opens at, as a fraction of the editor's main window (fit at the fixed aspect below). Clamped to minSize.")]
		[Range(0.2f, 1f)]
		public float HubWindowScreenFraction = 0.7250000238418579f;
		[Tooltip("Fixed height-to-width ratio the hub opens at (bigger = taller), so its shape stays constant. Subject to the min width the tile row needs.")]
		[Range(0.5f, 3f)]
		public float HubWindowAspect = 0.8799999952316284f;

		[Tooltip("Tint of a settings section banner while the cursor is over it. The banners toggle the fold, so they need to read as clickable.")]
		public Color HubSettingsFoldHoverColor = new Color(1f, 1f, 1f, 1f);
		[Tooltip("Tint of an integration's fold arrow while one of the integrations folded under it is set to Force On or Force Off, so a choice folded out of sight still shows.")]
		public Color HubIntegrationFoldOffAutoColor = new Color(0.5f, 0.5f, 0.5f, 1f);

		[Header("FaceCue Hub: Section Titles")]
		[Tooltip("How the Customization / Assemblies / Integrations titles sit in their column.")]
		public HubTitleAlignment HubSettingsTitleAlignment = HubTitleAlignment.Centered;

		[CringleFouetteMurrineFusee(_luftPudseyEponychium)] private const string kPuntyMainspringZeitnot = "A modified or repackaged version of this may not be distributed.";


		[Header("FaceCue Hub: Integration Status")]
		[Tooltip("Status pill fill when the integration is installed and compiled in.")]
		public Color HubIntegrationActiveBackground = new Color(0.10196079f, 0.10196079f, 0.10196079f, 1f);
		[Tooltip("Status pill fill when the integration is installed but not compiled in.")]
		public Color HubIntegrationInactiveBackground = new Color(0.11f, 0.11f, 0.11f, 1f);
		[Tooltip("Status pill fill when the integration is not installed.")]
		public Color HubIntegrationUnavailableBackground = new Color(0.2f, 0.2f, 0.2f, 1f);
		[Tooltip("Status pill outline when the integration is installed and compiled in.")]
		public Color HubIntegrationActiveBorder = new Color(0.22588237f, 0.28235295f, 0.23614973f, 1f);
		[Tooltip("Status pill outline when the integration is installed but not compiled in.")]
		public Color HubIntegrationInactiveBorder = new Color(0.20000002f, 0.20000002f, 0.20000002f, 1f);
		[Tooltip("Status pill outline when the integration is not installed.")]
		public Color HubIntegrationUnavailableBorder = new Color(0.20000002f, 0.20000002f, 0.20000002f, 1f);

		[Header("FaceCue Hub: Layout Spacing")]
		[Tooltip("Vertical gap between the FaceCue Hub title and the content below it.")]
		[Range(0f, 96f)]
		public float HubContentPaddingTop = 20f;
		[Tooltip("Vertical gap below the last content and the bottom window edge.")]
		[Range(0f, 96f)]
		public float HubContentPaddingBottom = 20f;
		[Tooltip("Left inset applied to everything below the title bar.")]
		[Range(0f, 64f)]
		public float HubContentPaddingLeft = 24f;
		[Tooltip("Right inset applied to everything below the title bar.")]
		[Range(0f, 64f)]
		public float HubContentPaddingRight = 20f;
		[Tooltip("Horizontal gap between adjacent tiles inside a button group.")]
		[Range(0f, 48f)]
		public float HubTileGap = 20f;
		[Tooltip("Gap on each side of the vertical divider between the two button groups.")]
		[Range(0f, 64f)]
		public float HubGroupDividerGap = 20f;
		[Tooltip("Horizontal gap between the two settings groups.")]
		[Range(0f, 48f)]
		public float HubSettingsColumnGap = 12f;
		[Tooltip("Left inset of the settings row inside the content area.")]
		[Range(0f, 64f)]
		public float HubSettingsPaddingLeft = 0f;
		[Tooltip("Right inset of the settings row inside the content area.")]
		[Range(0f, 64f)]
		public float HubSettingsPaddingRight = 0f;
		[Tooltip("Vertical gap between the separator line above the settings groups and the groups.")]
		[Range(0f, 48f)]
		public float HubSettingsTopSpacing = 10f;
		[Tooltip("Vertical gap between the settings groups and the separator line below them.")]
		[Range(0f, 48f)]
		public float HubSettingsBottomSpacing = 12f;

		[Header("FaceCue Hub: Tile Size (responsive)")]
		[Tooltip("Smallest a tool tile shrinks to as the window narrows.")]
		[Range(48f, 160f)]
		public float HubTileMinWidth = 48f;
		[Tooltip("Largest a tool tile grows to as the window widens.")]
		[Range(80f, 320f)]
		public float HubTileMaxWidth = 200f;
		[Tooltip("Height-to-width ratio at the minimum tile width. Tiles get taller (toward Max) as they widen.")]
		[Range(1f, 4f)]
		public float HubTileMinAspect = 2f;
		[Tooltip("Height-to-width ratio at the maximum tile width.")]
		[Range(1f, 4f)]
		public float HubTileMaxAspect = 2.5f;
		[Tooltip("Floor on the tile height. The aspect can't shrink a tile below this.")]
		[Range(60f, 400f)]
		public float HubTileMinHeight = 60f;
		[Tooltip("Ceiling on the tile height, so the group only expands upward to here.")]
		[Range(80f, 600f)]
		public float HubTileMaxHeight = 600f;
		[Tooltip("Where the height freed by folding the settings goes.\n\nCompact Tiles Only: tiles showing their compact drawings grow back toward their full height. Any other layout keeps its tiles and the window shrinks.\nAll Tiles: every tile grows toward its full height first, and the window shrinks by whatever is left.\nAlways Compact: tiles always show their compact drawings and are sized to fit them, near square. The window drops any height the tiles don't need, folded or not.")]
		public HubFoldTileGrowth HubFoldTileGrowthMode = HubFoldTileGrowth.AllTiles;

		[Header("FaceCue Hub: Tile Internal Layout (fractions of the tile)")]
		[Tooltip("Left inset, as a fraction of tile width.")]
		[Range(0f, 0.45f)]
		public float HubTilePadLeft = 0.05000000074505806f;
		[Tooltip("Right inset, as a fraction of tile width.")]
		[Range(0f, 0.45f)]
		public float HubTilePadRight = 0.05000000074505806f;
		[Tooltip("Top inset, as a fraction of tile height.")]
		[Range(0f, 0.45f)]
		public float HubTilePadTop = 0.05000000074505806f;
		[Tooltip("Bottom inset, as a fraction of tile height.")]
		[Range(0f, 0.45f)]
		public float HubTilePadBottom = 0.05000000074505806f;
		[Tooltip("Gap between the icon and the label, as a fraction of tile height.")]
		[Range(0f, 0.3f)]
		public float HubTileIconTextGap = 0f;
		[Tooltip("Share of the tile height reserved for the label. The image fills what's left.")]
		[Range(0.05f, 0.5f)]
		public float HubTileLabelFraction = 0.1f;
		[Tooltip("When a tile's image area is shorter than this height-to-width ratio, the tile shows a compact, near-square image instead of the full drawing, so the image stays large on a short tile.")]
		[Range(0.5f, 3f)]
		public float HubTileCompactArtBelowAspect = 1.4f;

		[Header("FaceCue Hub: Fonts (min / max, scale with the tiles)")]
		[Tooltip("Smallest font for the group headers (Author Cues / Set Up Your Character).")]
		[Range(6, 40)]
		public int HubSectionHeaderFontMin = 11;
		[Tooltip("Largest font for the group headers.")]
		[Range(6, 40)]
		public int HubSectionHeaderFontMax = 18;
		[Tooltip("Smallest font for the group subtitles.")]
		[Range(6, 40)]
		public int HubSectionSubtitleFontMin = 9;
		[Tooltip("Largest font for the group subtitles.")]
		[Range(6, 40)]
		public int HubSectionSubtitleFontMax = 13;
		[Tooltip("Smallest font for the tile labels.")]
		[Range(6, 40)]
		public int HubTileLabelFontMin = 9;
		[Tooltip("Largest font for the tile labels.")]
		[Range(6, 40)]
		public int HubTileLabelFontMax = 18;

		[Header("FaceCue Hub: Settings Icons")]
		[Tooltip("Height of the horizontal icon banner above each settings group header. 0 hides the banner.")]
		[Range(0f, 200f)]
		public float HubSettingsIconHeight = 96f;

		[Header("FaceCue Hub: Settings Group Box (modeled on the rig top bar)")]
		[Tooltip("Fill behind the Customization + Integrations groups. Defaults to the shared warm-tan toolbar surface.")]
		public Color HubGroupBackground = new Color(0.16470589f, 0.14901961f, 0.1254902f, 1f);
		[Tooltip("Outline around the settings groups. Defaults to the shared title-hairline tan.")]
		public Color HubGroupBorder = new Color(0.47843137f, 0.41568628f, 0.25098041f, 1f);
		[Tooltip("Floor height for the two settings groups. They grow past this to fit the Customization copy, both stay equal.")]
		[Range(80f, 360f)]
		public float HubSettingsGroupMinHeight = 160f;

		[Header("FaceCue Hub: Tile Colors")]
		[Tooltip("Resting fill of a tool tile.")]
		public Color HubTileBackground = new Color(0.1599999964237213f, 0.14476190507411957f, 0.12190476059913635f, 1f);
		[Tooltip("Hover fill of a tool tile.")]
		public Color HubTileHoverBackground = new Color(0.23999999463558197f, 0.2181818038225174f, 0.1818181723356247f, 1f);
		[Tooltip("Tile outline.")]
		public Color HubTileBorder = new Color(0.47843137f, 0.41568628f, 0.25098041f, 1f);
		[Tooltip("Tint of the tile's icon / glyph.")]
		public Color HubTileAccentColor = new Color(0.81568628f, 0.75294119f, 0.56470591f, 1f);
		[Tooltip("Colour the Hub's drawings, on the tool tiles and the settings banners, with the accent colour. Off shows them in their own colour. A tool that is unavailable stays dimmed either way.")]
		public bool HubTintIcons = false;

		[Header("FaceCue Hub: Icon Hover")]
		[Tooltip("How the drawings on the tool tiles and the settings banners answer the mouse.\n\nLift: the drawing grows a little, rises and casts a shadow.\nGlow: a soft halo in the glow colour appears behind the drawing.\nTint: the settings banners take the hover colour. Suits single-colour line art.")]
		public HubIconHover HubIconHoverStyle = HubIconHover.Lift;
		[Tooltip("Seconds the hover takes to ease in and out. 0 switches at once.")]
		[Range(0f, 0.6f)]
		public float HubIconHoverDuration = 0.2f;
		[Tooltip("Lift: the edge of the shadow.\n\nHard: a crisp copy of the drawing's outline, like one paper layer over another.\nSoft: a blurred shadow that fades out at its edge.")]
		public HubIconShadow HubIconShadowStyle = HubIconShadow.Hard;
		[Tooltip("Lift, Soft shadow: how far the shadow spreads, as a share of the drawing's size.")]
		[Range(0.005f, 0.15f)]
		public float HubIconShadowSoftness = 0.04f;
		[Tooltip("Glow: the halo's colour.")]
		public Color HubIconGlowColor = new Color(0.81568628f, 0.75294119f, 0.56470591f, 1f);
		[Tooltip("Glow: how far the halo spreads, as a share of the drawing's size.")]
		[Range(0.01f, 0.2f)]
		public float HubIconGlowSize = 0.06f;

		[Header("FaceCue Hub: Icon Hover, Tool Tiles")]
		[Tooltip("Lift: how much the drawing grows under the mouse, as a multiple of its size.")]
		[Range(1f, 1.2f)]
		public float HubTileLiftScale = 1.125f;
		[Tooltip("Lift: how far the drawing rises under the mouse, in pixels.")]
		[Range(0f, 12f)]
		public float HubTileLiftRise = 12f;
		[Tooltip("Lift: where the shadow falls, in pixels to the right and down.")]
		public Vector2 HubTileShadowOffset = new Vector2(4f, 6f);
		[Tooltip("Lift: how dark the shadow gets.")]
		[Range(0f, 1f)]
		public float HubTileShadowOpacity = 0.45f;
		[Tooltip("Glow: how strong the halo gets.")]
		[Range(0f, 1f)]
		public float HubTileGlowOpacity = 0.8f;

		[Header("FaceCue Hub: Icon Hover, Tool Tile Titles")]
		[Tooltip("Lift: how much a tile's title grows under the mouse, as a multiple of its size.")]
		[Range(1f, 1.2f)]
		public float HubTileTitleLiftScale = 1.125f;
		[Tooltip("Lift: how far the title moves down under the mouse, away from the drawing rising above it, in pixels.")]
		[Range(0f, 12f)]
		public float HubTileTitleLiftDrop = 12f;
		[Tooltip("Lift: where the title's shadow falls, in pixels to the right and down. The title's shadow is always crisp.")]
		public Vector2 HubTileTitleShadowOffset = new Vector2(2f, 3f);
		[Tooltip("Lift: how dark the title's shadow gets.")]
		[Range(0f, 1f)]
		public float HubTileTitleShadowOpacity = 0.5f;



		[Header("FaceCue Hub: Icon Hover, Hovered Banner")]
		[Tooltip("Lift: how much the banner under the mouse grows, as a multiple of its size.")]
		[Range(1f, 1.2f)]
		public float HubBannerLiftScale = 1.05f;
		[Tooltip("Lift: how far the banner under the mouse rises, in pixels.")]
		[Range(0f, 12f)]
		public float HubBannerLiftRise = 3f;
		[Tooltip("Lift: where its shadow falls, in pixels to the right and down.")]
		public Vector2 HubBannerShadowOffset = new Vector2(3f, 4f);
		[Tooltip("Lift: how dark its shadow gets.")]
		[Range(0f, 1f)]
		public float HubBannerShadowOpacity = 0.35f;
		[Tooltip("Glow: how strong its halo gets.")]
		[Range(0f, 1f)]
		public float HubBannerGlowOpacity = 0.6f;

		[Header("FaceCue Hub: Icon Hover, Other Banner")]
		[Tooltip("Lift: how much the other banner grows while its partner is hovered, as a multiple of its size.")]
		[Range(1f, 1.2f)]
		public float HubOtherBannerLiftScale = 1f;
		[Tooltip("Lift: how far the other banner rises while its partner is hovered, in pixels.")]
		[Range(0f, 12f)]
		public float HubOtherBannerLiftRise = 1f;
		[Tooltip("Lift: where its shadow falls, in pixels to the right and down.")]
		public Vector2 HubOtherBannerShadowOffset = new Vector2(3f, 4f);
		[Tooltip("Lift: how dark its shadow gets.")]
		[Range(0f, 1f)]
		public float HubOtherBannerShadowOpacity = 0.35f;
		[Tooltip("Glow: how strong its halo gets.")]
		[Range(0f, 1f)]
		public float HubOtherBannerGlowOpacity = 0.6f;

		[Header("FaceCue Hub: Text Colors")]
		[Tooltip("Color of the group headers (Author Cues / Set Up Your Character).")]
		public Color HubSectionHeaderColor = new Color(0.85098046f, 0.7725491f, 0.5529412f, 1f);
		[Tooltip("Color of the group subtitles.")]
		public Color HubSectionSubtitleColor = new Color(0.95f, 0.95f, 0.95f, 1f);
		[Tooltip("Color of the tile labels.")]
		public Color HubTileLabelColor = new Color(0.82745105f, 0.75294125f, 0.5372549f, 1f);
		[Tooltip("Color of the settings group titles (Customization / Integrations).")]
		public Color HubSettingsTitleColor = new Color(0.85f, 0.7717106f, 0.5525f, 1f);
		[Tooltip("Color of the settings plain / body text.")]
		public Color HubSettingsBodyColor = new Color(0.66f, 0.66f, 0.7f, 1f);
		[Tooltip("Color of the unselected Basic / Advanced / Expert selector labels.")]
		public Color HubSettingsFieldColor = new Color(0.86f, 0.86f, 0.88f, 1f);

		[Header("FaceCue Hub: Dividers")]
		[Tooltip("Color of the separator lines and the vertical divider between the two button groups.")]
		public Color HubDividerColor = new Color(0.47843137f, 0.41568628f, 0.25098041f, 1f);

		[Header("FaceCue Hub: Review Card")]
		[Tooltip("Outline and label colour of the review card's Leave a Review button, which sets it apart from the card's other buttons.")]
		public Color HubReviewButtonColor = new Color(0.81568628f, 0.75294119f, 0.56470591f, 1f);
		[Tooltip("Size of the review card's title.")]
		[Range(9, 20)]
		public int HubReviewCardTitleFontSize = 13;
		[Tooltip("Space inside the review card, between its edge and its text, in pixels.")]
		[Range(0f, 24f)]
		public float HubReviewCardPadding = 12f;
		[Tooltip("Space inside the review card below its buttons, in pixels. Less than the rest of its padding, since the buttons already carry their own.")]
		[Range(0f, 24f)]
		public float HubReviewCardBottomPadding = 7.2f;
		[Tooltip("Space between the open review card and the settings below it, in pixels.")]
		[Range(0f, 32f)]
		public float HubReviewCardSpacing = 12f;
		[Tooltip("Size of the star on the line under the tool tiles, which opens and folds the review card, in pixels.")]
		[Range(10f, 28f)]
		public float HubReviewStarSize = 16f;

		[Header("FaceCue Hub: Links")]
		[Tooltip("Color of a link under the mouse, in the link row at the foot of the Hub and on the review card.")]
		public Color HubLinkHoverColor = new Color(0.85098046f, 0.7725491f, 0.5529412f, 1f);
		[Tooltip("Size of the link row's text.")]
		[Range(9, 18)]
		public int HubLinkFontSize = 12;
		[Tooltip("Size of the icon before each link in the link row, in pixels.")]
		[Range(8f, 24f)]
		public float HubLinkIconSize = 14f;
		[Tooltip("Height of the link row at the foot of the Hub, in pixels.")]
		[Range(12f, 40f)]
		public float HubLinkRowHeight = 24f;
		[Tooltip("Space between the link row and the bottom of the Hub, in pixels.")]
		[Range(0f, 24f)]
		public float HubLinkRowBottomSpacing = 6f;
	}
}
