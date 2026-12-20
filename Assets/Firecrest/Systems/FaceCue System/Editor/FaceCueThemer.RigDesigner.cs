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

		public float FaceCueRigDesignerLeftPanelFraction => FcTheme.RigDesignerLeftPanelFraction;
		public float FaceCueRigDesignerLeftZoom          => FcTheme.RigDesignerLeftZoom;
		public float FaceCueRigDesignerLeftIconScale     => FcTheme.RigDesignerLeftIconScale;
		public int   FaceCueRigDesignerLeftLabelFontSize => FcTheme.RigDesignerLeftLabelFontSize;


		public float FaceCueRigDesignerRightIconSize       => FcTheme.RigDesignerRightIconSize;
		public int   FaceCueRigDesignerHeaderTitleSize     => FcTheme.RigDesignerHeaderTitleSize;
		public int   FaceCueRigDesignerExplainerTextSize   => FcTheme.RigDesignerExplainerTextSize;
		public int   FaceCueRigDesignerRowHorizontalPadding => FcTheme.RigDesignerRowHorizontalPadding;
		public int   FaceCueRigDesignerRecipeSettingsPadding => FcTheme.RigDesignerRecipeSettingsPadding;
		public int   FaceCueRigDesignerWeightValueWidth    => FcTheme.RigDesignerWeightValueWidth;
		public Color FaceCueRigDesignerRowHoverTint        => FcTheme.RigDesignerRowHoverTint;


		public float FaceCueRigDesignerNewEntryHighlightSeconds => FcTheme.RigDesignerNewEntryHighlightSeconds;


		public Color   FaceCueRigDesignerCameraPipColor        => FcTheme.RigDesignerCameraPipColor;
		public Color   FaceCueRigDesignerCameraPipWaitingColor => FcTheme.RigDesignerCameraPipWaitingColor;
		public Vector2 FaceCueRigDesignerCameraPipOffset       => FcTheme.RigDesignerCameraPipOffset;
		public float   FaceCueRigDesignerCameraPipSize         => FcTheme.RigDesignerCameraPipSize;


		public float FaceCueRigDesignerAuthorDriveBarInnerPadding  => FcTheme.RigDesignerAuthorDriveBarInnerPadding;
		public float FaceCueRigDesignerAuthorDriveHairlineSideClip => FcTheme.RigDesignerAuthorDriveHairlineSideClip;
		public bool  FaceCueRigDesignerAuthorDriveAboveRenderers   => FcTheme.RigDesignerAuthorDriveAboveRenderers;
		public int   FaceCueRigDesignerVisemePadPlacementMode      => FcTheme.RigDesignerVisemePadPlacementMode;
		public int   FaceCueRigDesignerVisemePadIconDisplay        => FcTheme.RigDesignerVisemePadIconDisplay;
		public Color FaceCueRigDesignerVisemePadIconTint           => FcTheme.RigDesignerVisemePadIconTint;
		public bool  FaceCueRigDesignerAuthorDriveTopHairline      => FcTheme.RigDesignerAuthorDriveTopHairline;
		public bool  FaceCueRigDesignerAuthorDriveBottomHairline   => FcTheme.RigDesignerAuthorDriveBottomHairline;


		public float FaceCueRigDesignerSpacingTitleToHairline      => FcTheme.RigDesignerSpacingTitleToHairline;
		public float FaceCueRigDesignerSpacingHairlineToSubtitle   => FcTheme.RigDesignerSpacingHairlineToSubtitle;
		public float FaceCueRigDesignerSpacingSubtitleToDescription => FcTheme.RigDesignerSpacingSubtitleToDescription;
		public float FaceCueRigDesignerSpacingDescriptionToImage   => FcTheme.RigDesignerSpacingDescriptionToImage;
		public float FaceCueRigDesignerHeaderDescriptionLeftPad    => FcTheme.RigDesignerHeaderDescriptionLeftPad;
		public float FaceCueRigDesignerHeaderDescriptionRightPad   => FcTheme.RigDesignerHeaderDescriptionRightPad;
		public float FaceCueRigDesignerHeaderBoxLeftPad            => FcTheme.RigDesignerHeaderBoxLeftPad;
		public float FaceCueRigDesignerHeaderBoxRightPad           => FcTheme.RigDesignerHeaderBoxRightPad;


		public Color FaceCueRigDesignerSetupGuidanceTextColor   => FcTheme.RigDesignerSetupGuidanceTextColor;
		public float FaceCueRigDesignerSetupGuidanceInset       => FcTheme.RigDesignerSetupGuidanceInset;
		public float FaceCueRigDesignerSetupGuidanceRightGutter => FcTheme.RigDesignerSetupGuidanceRightGutter;


		public bool  FaceCueRigDesignerDescriptionJustified   => FcTheme.RigDesignerDescriptionJustified;
		public float FaceCueRigDesignerDescriptionImageGutter => FcTheme.RigDesignerDescriptionImageGutter;
		public float FaceCueRigDesignerDescriptionRightGutter  => FcTheme.RigDesignerDescriptionRightGutter;
		public float FaceCueRigDesignerDescriptionBottomGutter => FcTheme.RigDesignerDescriptionBottomGutter;

		[ZugzwangCinquefoil(nameof(kGlissadeEntrelac))] private const string _fingerfehlerDeckleCringlePurl = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		public float FaceCueRigDesignerPreviewBarPadLeft  => FcTheme.RigDesignerPreviewBarPadLeft;
		public float FaceCueRigDesignerPreviewBarPadRight => FcTheme.RigDesignerPreviewBarPadRight;


		public bool  FaceCueRigDesignerDualEyeSideRowsHorizontal     => FcTheme.RigDesignerDualEyeSideRowsHorizontal;
		public float FaceCueRigDesignerDualEyeStackedSideRowSpacing  => FcTheme.RigDesignerDualEyeStackedSideRowSpacing;
		public float FaceCueRigDesignerDualEyeDividerSpaceAbove      => FcTheme.RigDesignerDualEyeDividerSpaceAbove;
		public float FaceCueRigDesignerDualEyeDividerSpaceBelow      => FcTheme.RigDesignerDualEyeDividerSpaceBelow;
		public float FaceCueRigDesignerSpacingHeaderToRenderers      => FcTheme.RigDesignerSpacingHeaderToRenderers;
		public float FaceCueRigDesignerSpacingRenderersToAuthorDrive => FcTheme.RigDesignerSpacingRenderersToAuthorDrive;
		public float FaceCueRigDesignerSpacingAuthorDriveToFirstCluster => FcTheme.RigDesignerSpacingAuthorDriveToFirstCluster;
		public float FaceCueRigDesignerSpacingClusterToCluster      => FcTheme.RigDesignerSpacingClusterToCluster;
		public float FaceCueRigDesignerSpacingLastClusterToFooter   => FcTheme.RigDesignerSpacingLastClusterToFooter;


		public Color FaceCueRigDesignerAxisAgitationFill  => FcTheme.RigDesignerAxisAgitationFill;
		public Color FaceCueRigDesignerAxisExcitementFill => FcTheme.RigDesignerAxisExcitementFill;
		public Color FaceCueRigDesignerAxisArousalFill    => FcTheme.RigDesignerAxisArousalFill;


		public Color FaceCueRigDesignerEmotionShareFill        => FcTheme.RigDesignerEmotionShareFill;
		public Color FaceCueRigDesignerEmotionShareOutline     => FcTheme.RigDesignerEmotionShareOutline;
		public int   FaceCueRigDesignerEmotionShareRadius      => FcTheme.RigDesignerEmotionShareRadius;
		public Color FaceCueRigDesignerEmotionIntensityFill    => FcTheme.RigDesignerEmotionIntensityFill;
		public Color FaceCueRigDesignerEmotionIntensityOutline => FcTheme.RigDesignerEmotionIntensityOutline;
		public int   FaceCueRigDesignerEmotionIntensityRadius  => FcTheme.RigDesignerEmotionIntensityRadius;



		[ZugzwangCinquefoil(PuntyGraticule)] private const string kGlissadeEntrelac = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("COURSING_SOMMELIER")] private sealed class ZugzwangCinquefoil : System.Attribute { public ZugzwangCinquefoil(string text) { _ = text; } }

		[ZugzwangCinquefoil(nameof(BaggywrinkleMillefioriVetiverKilim))] private const string PuntyGraticule = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

		[ZugzwangCinquefoil(nameof(_fingerfehlerDeckleCringlePurl))] private const string BaggywrinkleMillefioriVetiverKilim = "The compiled parts that ship with this may not be reverse engineered.";



		public float ProgressBar(Rect position, float value, string overrideLabel, Color fillColor)
		{
			var t = Theme;
			return ThemedPrimitives.ProgressBar(position, value, overrideLabel,
				height: t.ProgressHeight,
				trackColor: t.ProgressTrack,
				trackBorderColor: t.ProgressTrackBorder,
				fillColor: fillColor,
				insetShadowColor: t.ProgressInsetShadow,
				insetLightColor: t.ProgressInsetLight,
				labelColor: t.ProgressLabelColor, labelFontSize: 0,
				borderThickness: t.ProgressTrackBorderThickness);
		}
	}
}
#endif
