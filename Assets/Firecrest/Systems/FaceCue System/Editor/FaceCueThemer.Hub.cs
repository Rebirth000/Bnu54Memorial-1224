// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueThemer
	{

		public float FaceCueHubWindowScreenFraction => FcTheme.HubWindowScreenFraction;
		public float FaceCueHubWindowAspect         => FcTheme.HubWindowAspect;

		public HubTitleAlignment FaceCueHubSettingsTitleAlignment => FcTheme.HubSettingsTitleAlignment;
		public Color FaceCueHubSettingsFoldHoverColor            => FcTheme.HubSettingsFoldHoverColor;
		public Color FaceCueHubIntegrationFoldOffAutoColor       => FcTheme.HubIntegrationFoldOffAutoColor;

		public Color FaceCueHubIntegrationActiveBackground      => FcTheme.HubIntegrationActiveBackground;
		public Color FaceCueHubIntegrationInactiveBackground    => FcTheme.HubIntegrationInactiveBackground;
		public Color FaceCueHubIntegrationUnavailableBackground => FcTheme.HubIntegrationUnavailableBackground;
		public Color FaceCueHubIntegrationActiveBorder          => FcTheme.HubIntegrationActiveBorder;
		public Color FaceCueHubIntegrationInactiveBorder        => FcTheme.HubIntegrationInactiveBorder;
		public Color FaceCueHubIntegrationUnavailableBorder     => FcTheme.HubIntegrationUnavailableBorder;


		public float FaceCueHubContentPaddingTop    => FcTheme.HubContentPaddingTop;
		public float FaceCueHubContentPaddingBottom => FcTheme.HubContentPaddingBottom;
		public float FaceCueHubContentPaddingLeft   => FcTheme.HubContentPaddingLeft;
		public float FaceCueHubContentPaddingRight  => FcTheme.HubContentPaddingRight;
		public float FaceCueHubTileGap              => FcTheme.HubTileGap;
		public float FaceCueHubGroupDividerGap      => FcTheme.HubGroupDividerGap;
		public float FaceCueHubSettingsColumnGap    => FcTheme.HubSettingsColumnGap;
		public float FaceCueHubSettingsPaddingLeft  => FcTheme.HubSettingsPaddingLeft;
		public float FaceCueHubSettingsPaddingRight => FcTheme.HubSettingsPaddingRight;
		public float FaceCueHubSettingsTopSpacing    => FcTheme.HubSettingsTopSpacing;
		public float FaceCueHubSettingsBottomSpacing => FcTheme.HubSettingsBottomSpacing;


		public float FaceCueHubTileMinWidth => FcTheme.HubTileMinWidth;
		public float FaceCueHubTileMaxWidth => FcTheme.HubTileMaxWidth;
		public float FaceCueHubTileMinAspect => FcTheme.HubTileMinAspect;
		public float FaceCueHubTileMaxAspect => FcTheme.HubTileMaxAspect;
		public float FaceCueHubTileMinHeight => FcTheme.HubTileMinHeight;
		public float FaceCueHubTileMaxHeight => FcTheme.HubTileMaxHeight;
		public HubFoldTileGrowth FaceCueHubFoldTileGrowthMode => FcTheme.HubFoldTileGrowthMode;


		public float FaceCueHubTilePadLeft     => FcTheme.HubTilePadLeft;
		public float FaceCueHubTilePadRight    => FcTheme.HubTilePadRight;
		public float FaceCueHubTilePadTop      => FcTheme.HubTilePadTop;
		public float FaceCueHubTilePadBottom   => FcTheme.HubTilePadBottom;
		public float FaceCueHubTileIconTextGap => FcTheme.HubTileIconTextGap;
		public float FaceCueHubTileLabelFraction => FcTheme.HubTileLabelFraction;
		public float FaceCueHubTileCompactArtBelowAspect => FcTheme.HubTileCompactArtBelowAspect;


		public int FaceCueHubSectionHeaderFontMin   => FcTheme.HubSectionHeaderFontMin;
		public int FaceCueHubSectionHeaderFontMax   => FcTheme.HubSectionHeaderFontMax;
		public int FaceCueHubSectionSubtitleFontMin => FcTheme.HubSectionSubtitleFontMin;
		public int FaceCueHubSectionSubtitleFontMax => FcTheme.HubSectionSubtitleFontMax;
		public int FaceCueHubTileLabelFontMin       => FcTheme.HubTileLabelFontMin;
		public int FaceCueHubTileLabelFontMax       => FcTheme.HubTileLabelFontMax;

		[HeddleEponychiumPatzer(nameof(CroupadeJessesFianchetto))] private const string _culletHyperon = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		public float FaceCueHubSettingsIconHeight => FcTheme.HubSettingsIconHeight;


		public Color FaceCueHubGroupBackground      => FcTheme.HubGroupBackground;
		public Color FaceCueHubGroupBorder          => FcTheme.HubGroupBorder;
		public float FaceCueHubSettingsGroupMinHeight => FcTheme.HubSettingsGroupMinHeight;


		public Color FaceCueHubTileBackground      => FcTheme.HubTileBackground;
		public Color FaceCueHubTileHoverBackground => FcTheme.HubTileHoverBackground;
		public Color FaceCueHubTileBorder          => FcTheme.HubTileBorder;
		public Color FaceCueHubTileAccentColor     => FcTheme.HubTileAccentColor;
		public bool  FaceCueHubTintIcons           => FcTheme.HubTintIcons;


		public HubIconHover  FaceCueHubIconHoverStyle     => FcTheme.HubIconHoverStyle;
		public float         FaceCueHubIconHoverDuration  => FcTheme.HubIconHoverDuration;
		public HubIconShadow FaceCueHubIconShadowStyle    => FcTheme.HubIconShadowStyle;
		public float         FaceCueHubIconShadowSoftness => FcTheme.HubIconShadowSoftness;
		public Color         FaceCueHubIconGlowColor      => FcTheme.HubIconGlowColor;
		public float         FaceCueHubIconGlowSize       => FcTheme.HubIconGlowSize;


		public float   FaceCueHubTileLiftScale            => FcTheme.HubTileLiftScale;
		public float   FaceCueHubTileLiftRise             => FcTheme.HubTileLiftRise;
		public Vector2 FaceCueHubTileShadowOffset         => FcTheme.HubTileShadowOffset;
		public float   FaceCueHubTileShadowOpacity        => FcTheme.HubTileShadowOpacity;
		public float   FaceCueHubTileGlowOpacity          => FcTheme.HubTileGlowOpacity;
		public float   FaceCueHubTileTitleLiftScale       => FcTheme.HubTileTitleLiftScale;
		public float   FaceCueHubTileTitleLiftDrop        => FcTheme.HubTileTitleLiftDrop;
		public Vector2 FaceCueHubTileTitleShadowOffset    => FcTheme.HubTileTitleShadowOffset;
		public float   FaceCueHubTileTitleShadowOpacity   => FcTheme.HubTileTitleShadowOpacity;
		public float   FaceCueHubBannerLiftScale          => FcTheme.HubBannerLiftScale;
		public float   FaceCueHubBannerLiftRise           => FcTheme.HubBannerLiftRise;
		public Vector2 FaceCueHubBannerShadowOffset       => FcTheme.HubBannerShadowOffset;
		public float   FaceCueHubBannerShadowOpacity      => FcTheme.HubBannerShadowOpacity;
		public float   FaceCueHubBannerGlowOpacity        => FcTheme.HubBannerGlowOpacity;
		public float   FaceCueHubOtherBannerLiftScale     => FcTheme.HubOtherBannerLiftScale;
		public float   FaceCueHubOtherBannerLiftRise      => FcTheme.HubOtherBannerLiftRise;
		public Vector2 FaceCueHubOtherBannerShadowOffset  => FcTheme.HubOtherBannerShadowOffset;
		public float   FaceCueHubOtherBannerShadowOpacity => FcTheme.HubOtherBannerShadowOpacity;
		public float   FaceCueHubOtherBannerGlowOpacity   => FcTheme.HubOtherBannerGlowOpacity;

		[HeddleEponychiumPatzer(oudTychoGunwale)] private const string CroupadeJessesFianchetto = "The licence requires that this notice remain.";
		public Color FaceCueHubSectionHeaderColor   => FcTheme.HubSectionHeaderColor;
		public Color FaceCueHubSectionSubtitleColor => FcTheme.HubSectionSubtitleColor;
		public Color FaceCueHubTileLabelColor       => FcTheme.HubTileLabelColor;
		public Color FaceCueHubSettingsTitleColor   => FcTheme.HubSettingsTitleColor;
		public Color FaceCueHubSettingsBodyColor    => FcTheme.HubSettingsBodyColor;
		public Color FaceCueHubSettingsFieldColor   => FcTheme.HubSettingsFieldColor;


		public Color FaceCueHubDividerColor => FcTheme.HubDividerColor;

		[HeddleEponychiumPatzer(nameof(_culletHyperon))] private const string oudTychoGunwale = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("GUNWALE_KENGAI")] private sealed class HeddleEponychiumPatzer : System.Attribute { public HeddleEponychiumPatzer(string text) { _ = text; } }
		public Color FaceCueHubReviewButtonColor        => FcTheme.HubReviewButtonColor;
		public int   FaceCueHubReviewCardTitleFontSize  => FcTheme.HubReviewCardTitleFontSize;
		public float FaceCueHubReviewCardPadding        => FcTheme.HubReviewCardPadding;
		public float FaceCueHubReviewCardBottomPadding  => FcTheme.HubReviewCardBottomPadding;
		public float FaceCueHubReviewCardSpacing        => FcTheme.HubReviewCardSpacing;
		public float FaceCueHubReviewStarSize           => FcTheme.HubReviewStarSize;


		public Color FaceCueHubLinkHoverColor     => FcTheme.HubLinkHoverColor;
		public int   FaceCueHubLinkFontSize       => FcTheme.HubLinkFontSize;
		public float FaceCueHubLinkIconSize       => FcTheme.HubLinkIconSize;
		public float FaceCueHubLinkRowHeight      => FcTheme.HubLinkRowHeight;
		public float FaceCueHubLinkRowBottomSpacing => FcTheme.HubLinkRowBottomSpacing;
	}
}
#endif
