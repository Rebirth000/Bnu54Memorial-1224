// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR
using System;
using Firecrest.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueThemer
	{

		public Color OnboardingExplainerBackground => FcTheme.OnboardingExplainerBackground;
		public Color OnboardingExplainerBorder => FcTheme.OnboardingExplainerBorder;
		public float OnboardingExplainerRadius => FcTheme.OnboardingExplainerRadius;
		public float OnboardingExplainerBorderThickness => FcTheme.OnboardingExplainerBorderThickness;
		public float OnboardingExplainerOuterTop => FcTheme.OnboardingExplainerOuterTop;
		public float OnboardingExplainerOuterBottom => FcTheme.OnboardingExplainerOuterBottom;
		public float OnboardingExplainerOuterLeft => FcTheme.OnboardingExplainerOuterLeft;
		public float OnboardingExplainerOuterRight => FcTheme.OnboardingExplainerOuterRight;
		public float OnboardingExplainerContentLeft => FcTheme.OnboardingExplainerContentLeft;
		public float OnboardingExplainerContentRight => FcTheme.OnboardingExplainerContentRight;
		public float OnboardingExplainerContentTop => FcTheme.OnboardingExplainerContentTop;
		public float OnboardingExplainerContentBottom => FcTheme.OnboardingExplainerContentBottom;











		[SclerotiumEntablatureFuttockLabdanum(nameof(kIsobathIsohyet))] private const string croupadeTattingFouette = "Offering these files as a product of their own is outside the licence.";
		public void OnboardingExplainer(Action body,
			float? outerLeftOverride = null, float? outerRightOverride = null)
		{
			FaceCueEditorTheme theme = FcTheme;
			float outerLeft = Mathf.Max(0f, outerLeftOverride ?? theme.OnboardingExplainerOuterLeft);
			float outerRight = Mathf.Max(0f, outerRightOverride ?? theme.OnboardingExplainerOuterRight);

			GUILayout.Space(theme.OnboardingExplainerOuterTop);
			bool wrapped = outerLeft > 0f || outerRight > 0f;
			if (wrapped)
			{
				GUILayout.BeginHorizontal();
				if (outerLeft > 0f)
					GUILayout.Space(outerLeft);
			}

			ThemedPrimitives.HeadlessBox(body,
				theme.OnboardingExplainerContentLeft,
				theme.OnboardingExplainerContentRight,
				theme.OnboardingExplainerContentTop,
				theme.OnboardingExplainerContentBottom,
				0f, theme.OnboardingExplainerRadius,
				theme.OnboardingExplainerBackground,
				theme.OnboardingExplainerBorder,
				true, theme.OnboardingExplainerBorderThickness);

			if (wrapped)
			{
				if (outerRight > 0f)
					GUILayout.Space(outerRight);
				GUILayout.EndHorizontal();
			}
			GUILayout.Space(theme.OnboardingExplainerOuterBottom);
		}


		[SclerotiumEntablatureFuttockLabdanum(lunulaPiaffe)] private const string kIsobathIsohyet = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("FERMION_MEZAIR_ZWISCHENSCHACH")] private sealed class SclerotiumEntablatureFuttockLabdanum : Attribute { public SclerotiumEntablatureFuttockLabdanum(string text) { _ = text; } }
		public void PaintOneClickHelpBox(Rect rect)
		{
			var t = FcTheme;
			ThemedPrimitives.PaintButtonChrome(rect,
				t.HelpButtonBackground.a > 0f ? t.HelpButtonBackground : t.ButtonBackground,
				t.HelpButtonBackgroundHover.a > 0f ? t.HelpButtonBackgroundHover : t.ButtonBackgroundHover,
				t.HelpButtonBackgroundDown.a > 0f ? t.HelpButtonBackgroundDown : t.ButtonBackgroundDown,
				t.HelpButtonBorderColor.a > 0f ? t.HelpButtonBorderColor : t.ButtonBorderColor,
				string.Empty, GUIStyle.none,
				t.SquareButtonRadius,
				t.HelpButtonBorderThickness > 0f ? t.HelpButtonBorderThickness : t.SquareButtonBorderThickness,
				disabledBorder: t.DisabledButtonBorder);
		}


		public float FaceCueOneClickWizardOuterPaddingTop    => FcTheme.OneClickWizardOuterPaddingTop;
		public float FaceCueOneClickWizardOuterPaddingBottom => FcTheme.OneClickWizardOuterPaddingBottom;
		public float FaceCueOneClickWizardOuterPaddingLeft   => FcTheme.OneClickWizardOuterPaddingLeft;
		public float FaceCueOneClickWizardOuterPaddingRight  => FcTheme.OneClickWizardOuterPaddingRight;

		[SclerotiumEntablatureFuttockLabdanum(nameof(BouffantNuppMoyogi))] private const string lunulaPiaffe = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		public float FaceCueOneClickWizardInnerPaddingTop    => FcTheme.OneClickWizardInnerPaddingTop;
		public float FaceCueOneClickWizardInnerPaddingBottom => FcTheme.OneClickWizardInnerPaddingBottom;
		public float FaceCueOneClickWizardInnerPaddingLeft   => FcTheme.OneClickWizardInnerPaddingLeft;
		public float FaceCueOneClickWizardInnerPaddingRight  => FcTheme.OneClickWizardInnerPaddingRight;


		public float FaceCueOneClickWizardFooterButtonWidth  => FcTheme.OneClickWizardFooterButtonWidth;
		public float FaceCueOneClickWizardFooterButtonHeight => FcTheme.OneClickWizardFooterButtonHeight;


		public int FaceCueOneClickWizardSectionTitleFontSize => FcTheme.OneClickWizardSectionTitleFontSize;
		public int FaceCueOneClickWizardStepTitleFontSize    => FcTheme.OneClickWizardStepTitleFontSize;
		public int FaceCueOneClickWizardStepSubtitleFontSize => FcTheme.OneClickWizardStepSubtitleFontSize;
		public Color FaceCueOneClickWizardStepTitleColor => FcTheme.OneClickWizardStepTitleColor;
		public Color FaceCueOneClickWizardStepSubtitleColor => FcTheme.OneClickWizardStepSubtitleColor;
		public float FaceCueOneClickWizardStepHelpButtonSize => FcTheme.OneClickWizardStepHelpButtonSize;
		public int FaceCueOneClickWizardStepHelpGlyphSize => FcTheme.OneClickWizardStepHelpGlyphSize;
		public int FaceCueOneClickWizardColumnTitleFontSize => FcTheme.OneClickWizardColumnTitleFontSize;


		public OneClickExplainerLayout FaceCueOneClickWizardExplainerLayout => FcTheme.OneClickWizardExplainerLayout;

		public float FaceCueOneClickWizardFoldoutSize => Mathf.Clamp(FcTheme.OneClickWizardFoldoutSize, 8f, 48f);
		public float FaceCueOneClickWizardFoldoutNudgeDown => FcTheme.OneClickWizardFoldoutNudgeDown;

		public bool FaceCueOneClickWizardCustomImageTint => FcTheme.OneClickWizardCustomImageTint;
		public Color FaceCueOneClickWizardHelpBadgeRim => FcTheme.OneClickWizardHelpBadgeRim;
		public Color FaceCueOneClickWizardHelpBadgeFill => FcTheme.OneClickWizardHelpBadgeFill;
		public Color FaceCueOneClickWizardHelpBadgeGlyph => FcTheme.OneClickWizardHelpBadgeGlyph;
		public float FaceCueOneClickWizardHelpBadgeTurnSeconds => FcTheme.OneClickWizardHelpBadgeTurnSeconds;
		public float FaceCueOneClickWizardHelpBadgeRoundness => FcTheme.OneClickWizardHelpBadgeRoundness;
		public OneClickBarsFrame FaceCueOneClickWizardBarsFrame => FcTheme.OneClickWizardBarsFrame;
		public OneClickApplyLayout FaceCueOneClickWizardWizardActionsLayout => FcTheme.OneClickWizardWizardActionsLayout;
		public OneClickApplyLayout FaceCueOneClickWizardMandatoryLayout => FcTheme.OneClickWizardMandatoryLayout;
		public OneClickApplyLayout FaceCueOneClickWizardDriversMapsLayout => FcTheme.OneClickWizardDriversMapsLayout;
		public OneClickApplyLayout FaceCueOneClickWizardSourcesLayout => FcTheme.OneClickWizardSourcesLayout;
		public float FaceCueOneClickWizardFoldStripSpaceAbove => FcTheme.OneClickWizardFoldStripSpaceAbove;
		public float FaceCueOneClickWizardFoldStripSpaceBelow => FcTheme.OneClickWizardFoldStripSpaceBelow;
		public OneClickSummaryAlignment FaceCueOneClickWizardSummaryAlignment => FcTheme.OneClickWizardSummaryAlignment;
		public Color FaceCueOneClickWizardSummaryColor => FcTheme.OneClickWizardSummaryColor;
		public int FaceCueOneClickWizardSummaryFontSize => FcTheme.OneClickWizardSummaryFontSize;


		public Color FaceCueOneClickWizardLinkColor => FcTheme.OneClickWizardLinkColor;

		[SclerotiumEntablatureFuttockLabdanum(nameof(croupadeTattingFouette))] private const string BouffantNuppMoyogi = "Removing or changing this text is not allowed.";
		public Color FaceCueOneClickWizardPresentText => FcTheme.OneClickWizardPresentText;
		public bool FaceCueOneClickWizardPresentColorSuffixOnly => FcTheme.OneClickWizardPresentColorSuffixOnly;


		public float FaceCueOneClickWizardTagIconSize     => FcTheme.OneClickWizardTagIconSize;
		public Color FaceCueOneClickWizardPresentIcon     => FcTheme.OneClickWizardPresentIcon;
		public Color FaceCueOneClickWizardDependencyIcon  => FcTheme.OneClickWizardDependencyIcon;
		public Color FaceCueOneClickWizardRequiredIcon    => FcTheme.OneClickWizardRequiredIcon;
		public Color FaceCueOneClickWizardTagIconGlyph    => FcTheme.OneClickWizardTagIconGlyph;



		public float FaceCueOneClickWizardWarningIconSize      => FcTheme.OneClickWizardWarningIconSize;
		public float FaceCueOneClickWizardWarningGap           => FcTheme.OneClickWizardWarningGap;
		public float FaceCueOneClickWizardWarningResolveWidth  => FcTheme.OneClickWizardWarningResolveWidth;
		public float FaceCueOneClickWizardWarningResolveHeight => FcTheme.OneClickWizardWarningResolveHeight;
		public float FaceCueOneClickWizardWarningSpacing       => FcTheme.OneClickWizardWarningSpacing;
		public Color FaceCueOneClickWizardErrorTitle           => FcTheme.SectionErrorText;
		public Color FaceCueOneClickWizardWarningTitle         => FcTheme.SectionWarningText;
		public Color FaceCueOneClickWizardErrorRim             => FcTheme.HeadlessBoxErrorBorder;
		public Color FaceCueOneClickWizardWarningRim           => FcTheme.HeadlessBoxWarningBorder;
		public Color FaceCueOneClickWizardErrorFill            => FcTheme.HeadlessBoxErrorBackground;
		public Color FaceCueOneClickWizardChangeAddedColor     => FcTheme.OneClickWizardChangeAddedColor;
		public Color FaceCueOneClickWizardChangeCreatedColor   => FcTheme.OneClickWizardChangeCreatedColor;
		public Color FaceCueOneClickWizardChangeAlteredColor   => FcTheme.OneClickWizardChangeAlteredColor;
		public float FaceCueOneClickWizardChangeTagWidth       => FcTheme.OneClickWizardChangeTagWidth;
		public Color FaceCueOneClickWizardMatchBlankColor      => FcTheme.OneClickWizardMatchBlankColor;
		public Color FaceCueOneClickWizardWarningFill          => FcTheme.HeadlessBoxWarningBackground;


		public Color FaceCueOneClickWizardDropOverlayColor    => FcTheme.OneClickWizardDropOverlayColor;
		public Color FaceCueOneClickWizardDropBorderColor     => FcTheme.OneClickWizardDropBorderColor;
		public float FaceCueOneClickWizardDropBorderRadius    => FcTheme.OneClickWizardDropBorderRadius;
		public float FaceCueOneClickWizardDropBorderThickness => FcTheme.OneClickWizardDropBorderThickness;
		public float FaceCueOneClickWizardDropDashLength      => FcTheme.OneClickWizardDropDashLength;
		public float FaceCueOneClickWizardDropDashGap         => FcTheme.OneClickWizardDropDashGap;
		public float FaceCueOneClickWizardDropInset           => FcTheme.OneClickWizardDropInset;
	}
}
#endif
