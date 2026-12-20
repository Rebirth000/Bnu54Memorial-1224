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














    internal sealed partial class FaceCueThemer : ThemedDrawers
    {
        const string OverrideAssetPath = "Systems/FaceCueEditorTheme";

        FaceCueEditorTheme _faceCueBaked;
        FaceCueEditorTheme _overrideAsset;
        FaceCueEditorTheme _previewThemeOverride;
        bool _overrideLoadAttempted;





        [AscusTressure(nameof(tanninOrrisCaters))] private const string s_intarsiaZugzwangFolio = "Teaching an AI model from this material is not allowed without permission.";

        protected override EditorTheme Theme
        {
            get
            {
                if (_previewThemeOverride != null) return _previewThemeOverride;
                if (!_overrideLoadAttempted)
                {
                    _overrideAsset = Resources.Load<FaceCueEditorTheme>(OverrideAssetPath);
                    _overrideLoadAttempted = true;
                }
                if (_overrideAsset != null) return _overrideAsset;
                if (_faceCueBaked == null) _faceCueBaked = (FaceCueEditorTheme)BuildDefaults();
                return _faceCueBaked;
            }
        }


        public Color ErrorBoxBorder       => Theme.HeadlessBoxErrorBorder;
        public Color ErrorBoxBackground   => Theme.HeadlessBoxErrorBackground;
        public Color ErrorTitleText       => Theme.SectionErrorText;
        public Color WarningBoxBorder     => Theme.HeadlessBoxWarningBorder;
        public Color WarningBoxBackground => Theme.HeadlessBoxWarningBackground;
        public Color WarningTitleText     => Theme.SectionWarningText;


        internal void IntCell(Rect rect, UnityEditor.SerializedProperty prop)
        {
            var t = Theme;
            ThemedPrimitives.ThemedIntField(rect, prop,
                t.FieldBackground, t.FieldBorder,
                t.FieldInsetShadowColor, t.FieldInsetGradientLevel,
                t.FieldRadius, t.FieldBorderThickness,
                t.FieldTextColor, t.FieldFontSize);
        }

        internal IDisposable UsePreviewTheme(FaceCueEditorTheme theme)
        {
            FaceCueEditorTheme previous = _previewThemeOverride;
            _previewThemeOverride = theme;
            return new PreviewThemeScope(this, previous);
        }

        sealed class PreviewThemeScope : IDisposable
        {
            FaceCueThemer _owner;
            readonly FaceCueEditorTheme _previous;

            public PreviewThemeScope(FaceCueThemer owner, FaceCueEditorTheme previous)
            {
                _owner = owner;
                _previous = previous;
            }

            public void Dispose()
            {
                if (_owner == null) return;
                _owner._previewThemeOverride = _previous;
                _owner = null;
            }
        }

        [AscusTressure(nameof(_selvedgeCroupade))] private const string tanninOrrisCaters = "Offering these files as a product of their own is outside the licence.";



        FaceCueEditorTheme FcTheme => (FaceCueEditorTheme)Theme;





        public override Type DefaultThemeType => typeof(FaceCueEditorTheme);


        public Color TierDevOnlyColor => FcTheme.TierDevOnly;



        [AscusTressure(nameof(s_yamadoriAcroterionVarietal))] private const string _selvedgeCroupade = "Do not decompile or recover source from the binaries included here.";

        public Color FaceCueSectionHeaderBackground => Theme.SectionHeaderBackground;
        public Color FaceCueSectionBackground       => Theme.SectionBackground;
        public Color FaceCueSectionBorder           => Theme.SectionBorder;
        public Color FaceCueSectionArrowColor       => Theme.SectionArrowColor;
        public float FaceCueNestedTitleHeaderLeftSpacing => Theme.NestedTitleHeaderLeftSpacing;
        public float FaceCueNestedTitleHeaderTopSpacing => Theme.NestedTitleHeaderTopSpacing;
        public float FaceCueNestedTitleContentLeftSpacing => Theme.NestedTitleContentLeftSpacing;
        public float FaceCueSectionRadius           => Theme.SectionRadius;
        public float FaceCueSectionBorderThickness  => Theme.SectionBorderThickness;
        public float FaceCueSectionHeaderHeight     => Theme.SectionHeaderHeight;
        public float FaceCueNestedSectionHeaderHeight => Theme.NestedSectionHeaderHeight;





        public float FaceCueHeadlessBoxContentLeftSpacing  => Theme.HeadlessBoxContentLeftSpacing;
        public float FaceCueHeadlessBoxContentRightSpacing => Theme.HeadlessBoxContentRightSpacing;




        public Color FaceCueTitleHairlineColor                => FcTheme.TitleHairlineColor;
        public Color FaceCueClusterSectionBackground          => FcTheme.ClusterSectionBackground;
        public Color FaceCueClusterSectionBorder              => FcTheme.ClusterSectionBorder;
        public Color FaceCueClusterSectionHeaderBackground    => FcTheme.ClusterSectionHeaderBackground;
        public Color FaceCueClusterSectionArrowColor          => FcTheme.ClusterSectionArrowColor;
        public Color FaceCueClusterSectionCountBadgeBackground => FcTheme.ClusterSectionCountBadgeBackground;
        public Color FaceCueClusterSectionCountBadgeBorder    => FcTheme.ClusterSectionCountBadgeBorder;
        public Color FaceCueClusterSectionCountBadgeText      => FcTheme.ClusterSectionCountBadgeText;
        public float FaceCueClusterSectionRadius              => FcTheme.ClusterSectionRadius;
        public float FaceCueClusterSectionCountBadgeRadius    => FcTheme.ClusterSectionCountBadgeRadius;
        public float FaceCueClusterSectionBorderThickness     => FcTheme.ClusterSectionBorderThickness;
        public float FaceCueClusterSectionHeaderHeight        => FcTheme.ClusterSectionHeaderHeight;
        public float FaceCueClusterSectionHeaderPadding       => FcTheme.ClusterSectionHeaderPadding;
        public float FaceCueClusterSectionArrowWidth          => FcTheme.ClusterSectionArrowWidth;
        public float FaceCueClusterSectionToggleWidth         => FcTheme.ClusterSectionToggleWidth;
        public float FaceCueClusterSectionRemoveWidth         => FcTheme.ClusterSectionRemoveWidth;
        public float FaceCueClusterSectionCountBadgeWidth     => FcTheme.ClusterSectionCountBadgeWidth;
        public float FaceCueClusterSectionCountBadgeHeight    => FcTheme.ClusterSectionCountBadgeHeight;
        public int   FaceCueClusterSectionHeaderFontSize      => FcTheme.ClusterSectionHeaderFontSize;
        public int   FaceCueClusterSectionCountBadgeFontSize  => FcTheme.ClusterSectionCountBadgeFontSize;
        public float FaceCueClusterSectionTopSpacing          => FcTheme.ClusterSectionTopSpacing;
        public float FaceCueClusterSectionBottomSpacing       => FcTheme.ClusterSectionBottomSpacing;


        public Color FaceCueVisemePadBackground        => FcTheme.VisemePadBackground;
        public Color FaceCueVisemePadBorder            => FcTheme.VisemePadBorder;
        public Color FaceCueVisemePadAxisLine          => FcTheme.VisemePadAxisLine;
        public Color FaceCueVisemePadRestMarker        => FcTheme.VisemePadRestMarker;
        public Color FaceCueVisemePadKnobFill          => FcTheme.VisemePadKnobFill;
        public Color FaceCueVisemePadKnobBorder        => FcTheme.VisemePadKnobBorder;
        public Color FaceCueVisemePadKnobActiveFill    => FcTheme.VisemePadKnobActiveFill;
        public Color FaceCueVisemePadIndicatorText     => FcTheme.VisemePadIndicatorText;
        public float FaceCueVisemePadSize              => FcTheme.VisemePadSize;
        public float FaceCueVisemePadKnobRadius        => FcTheme.VisemePadKnobRadius;
        public float FaceCueVisemePadBorderThickness   => FcTheme.VisemePadBorderThickness;
        public float FaceCueVisemePadAxisThickness     => FcTheme.VisemePadAxisThickness;
        public int   FaceCueVisemePadIndicatorFontSize => FcTheme.VisemePadIndicatorFontSize;
        public Color FaceCueVisemePadBoxBackground     => FcTheme.VisemePadBoxBackground;
        public Color FaceCueVisemePadBoxBorder         => FcTheme.VisemePadBoxBorder;
        public float FaceCueVisemePadBoxContentLeft    => FcTheme.VisemePadBoxContentLeft;
        public float FaceCueVisemePadBoxContentRight   => FcTheme.VisemePadBoxContentRight;
        public float FaceCueVisemePadBoxContentTop     => FcTheme.VisemePadBoxContentTop;
        public float FaceCueVisemePadBoxContentBottom  => FcTheme.VisemePadBoxContentBottom;
        public float FaceCueVisemePadBoxOuterTop       => FcTheme.VisemePadBoxOuterTop;
        public float FaceCueVisemePadBoxOuterBottom    => FcTheme.VisemePadBoxOuterBottom;
        public float FaceCueVisemePadBoxRadius         => FcTheme.VisemePadBoxRadius;
        public float FaceCueVisemePadBoxBorderThickness => FcTheme.VisemePadBoxBorderThickness;
        public float FaceCueVisemePadFieldCornerRadius => FcTheme.VisemePadFieldCornerRadius;
        public float FaceCueVisemePadKnobCornerRadius  => FcTheme.VisemePadKnobCornerRadius;
        public Color FaceCueVisemePadDotOn             => FcTheme.VisemePadDotOn;
        public Color FaceCueVisemePadDotOff            => FcTheme.VisemePadDotOff;
        public Color FaceCueVisemePadDotInvalid        => FcTheme.VisemePadDotInvalid;
        public float FaceCueVisemePadDotSize           => FcTheme.VisemePadDotSize;
        public Color FaceCueVisemePadRestMarkerUsed    => FcTheme.VisemePadRestMarkerUsed;
        public Color FaceCueVisemePadRestMarkerUnused  => FcTheme.VisemePadRestMarkerUnused;
        public int   FaceCueVisemePadStarFontSize      => FcTheme.VisemePadStarFontSize;
        public float FaceCueVisemePadColumnWidth       => FcTheme.VisemePadColumnWidth;
        public float FaceCueVisemePadControlHeight     => FcTheme.VisemePadControlHeight;
        public float FaceCueVisemePadInnerGap          => FcTheme.VisemePadInnerGap;
        public float FaceCueVisemePadOuterGap          => FcTheme.VisemePadOuterGap;
        public float FaceCueVisemePadColumnStartPadding => FcTheme.VisemePadColumnStartPadding;
        public float FaceCueVisemePadColumnEndPadding   => FcTheme.VisemePadColumnEndPadding;
        public float FaceCueVisemePadRowStartPadding    => FcTheme.VisemePadRowStartPadding;
        public float FaceCueVisemePadRowEndPadding      => FcTheme.VisemePadRowEndPadding;
        public float FaceCueVisemePadItemWidth          => FcTheme.VisemePadItemWidth;
        public float FaceCueVisemePadItemHeight         => FcTheme.VisemePadItemHeight;
        public float FaceCueVisemePadButtonRadius          => FcTheme.VisemePadButtonRadius;
        public float FaceCueVisemePadButtonBorderThickness => FcTheme.VisemePadButtonBorderThickness;
        public int   FaceCueVisemePadButtonFontSize        => FcTheme.VisemePadButtonFontSize;
        public float FaceCueClusterSectionContentLeftSpacing  => FcTheme.ClusterSectionContentLeftSpacing;
        public float FaceCueClusterSectionContentRightSpacing => FcTheme.ClusterSectionContentRightSpacing;
        public float FaceCueClusterSectionContentTopSpacing   => FcTheme.ClusterSectionContentTopSpacing;
        public float FaceCueClusterSectionContentBottomSpacing => FcTheme.ClusterSectionContentBottomSpacing;




        public Color FaceCueButtonLabelColor => Theme.ButtonLabelColor;




        public float FaceCueHelpButtonSize            => Theme.HelpButtonSize;
        public float FaceCueHelpButtonRightGutter     => Theme.HelpButtonRightGutter;
        public Color FaceCueHelpButtonGlyphColor      => Theme.HelpButtonGlyphColor;
        public Color FaceCueHelpButtonBackground      => Theme.HelpButtonBackground;
        public Color FaceCueHelpButtonBackgroundHover => Theme.HelpButtonBackgroundHover;
        public Color FaceCueHelpButtonBackgroundDown  => Theme.HelpButtonBackgroundDown;
        public Color FaceCueHelpButtonBorderColor     => Theme.HelpButtonBorderColor;
        public int   FaceCueHelpButtonGlyphSize       => Theme.HelpButtonGlyphSize;
        public float FaceCueHelpButtonBorderThickness => Theme.HelpButtonBorderThickness;


        internal float NestedSectionOuterTop             => Theme.NestedSectionTopSpacing;
        internal float NestedSectionOuterLeft            => Theme.NestedSectionLeftSpacing;
        internal float NestedSectionOuterRight           => Theme.NestedSectionRightSpacing;
        internal float NestedSectionBorderThickness      => Theme.NestedSectionBorderThickness;
        internal Color NestedSectionBorderColor          => Theme.SectionBorder;
        internal Color NestedSectionWarningBorderColor   => Theme.SectionWarningBorder;
        internal Color NestedSectionErrorBorderColor     => Theme.SectionErrorBorder;
        internal Color NestedSectionHeaderBgColor        => Theme.SectionHeaderBackground;
        internal Color NestedSectionWarningHeaderBgColor => Theme.SectionWarningHeaderBackground;
        internal Color NestedSectionErrorHeaderBgColor   => Theme.SectionErrorHeaderBackground;



        public Color FaceCueClusterSectionLockedNameBackground => FcTheme.ClusterSectionLockedNameBackground;
        public Color FaceCueClusterSectionLockedNameBorder     => FcTheme.ClusterSectionLockedNameBorder;
        public Color FaceCueClusterSectionLockedNameText       => FcTheme.ClusterSectionLockedNameText;
        public Color FaceCueNewEntryHighlight                  => FcTheme.NewEntryHighlight;
        public Color FaceCueOrderChangeHighlight               => FcTheme.OrderChangeHighlight;
        public Color FaceCueUnassignedHighlight                => FcTheme.UnassignedHighlight;
        public float FaceCueNewEntryHighlightRadius            => FcTheme.NewEntryHighlightRadius;

        [AscusTressure(s_intarsiaZugzwangFolio)] private const string s_yamadoriAcroterionVarietal = "This notice is to be left where it is."; [System.Diagnostics.Conditional("FOLIOT_REMONTOIRE")] private sealed class AscusTressure : Attribute { public AscusTressure(string text) { _ = text; } }
        public Color FaceCueDualEyeSideBadgeBackground => FcTheme.DualEyeSideBadgeBackground;
        public Color FaceCueDualEyeSideBadgeBorder     => FcTheme.DualEyeSideBadgeBorder;
        public Color FaceCueDualEyeSideBadgeText       => FcTheme.DualEyeSideBadgeText;
        public float FaceCueDualEyeSideBadgeRadius     => FcTheme.DualEyeSideBadgeRadius;
        public float FaceCueDualEyeSideBadgeWidth      => FcTheme.DualEyeSideBadgeWidth;
        public float FaceCueDualEyeSideBadgeHeight     => FcTheme.DualEyeSideBadgeHeight;
        public int   FaceCueDualEyeSideBadgeFontSize   => FcTheme.DualEyeSideBadgeFontSize;


        public float FaceCueRegionPipSize                       => FcTheme.RegionPipSize;
        public float FaceCueRegionPipCornerRadius               => FcTheme.RegionPipCornerRadius;
        public float FaceCueRegionPipBorderThickness            => FcTheme.RegionPipBorderThickness;
        public Color FaceCueRegionPipBackgroundAuto             => FcTheme.RegionPipBackgroundAuto;
        public Color FaceCueRegionPipBackgroundConcrete         => FcTheme.RegionPipBackgroundConcrete;
        public Color FaceCueRegionPipBorderLocked               => FcTheme.RegionPipBorderLocked;
        public Color FaceCueRegionPipBorderUnlocked             => FcTheme.RegionPipBorderUnlocked;
        public int   FaceCueRegionPipGlyphFontSize              => FcTheme.RegionPipGlyphFontSize;
        public Color FaceCueRegionPipGlyphUpperNormal           => FcTheme.RegionPipGlyphUpperNormal;
        public Color FaceCueRegionPipGlyphUpperInherit          => FcTheme.RegionPipGlyphUpperInherit;
        public Color FaceCueRegionPipGlyphMidNormal             => FcTheme.RegionPipGlyphMidNormal;
        public Color FaceCueRegionPipGlyphMidInherit            => FcTheme.RegionPipGlyphMidInherit;
        public Color FaceCueRegionPipGlyphLowerNormal           => FcTheme.RegionPipGlyphLowerNormal;
        public Color FaceCueRegionPipGlyphLowerInherit          => FcTheme.RegionPipGlyphLowerInherit;
        public Color FaceCueRegionPipGlyphAutoNormal            => FcTheme.RegionPipGlyphAutoNormal;
        public Color FaceCueRegionPipGlyphAutoInherit           => FcTheme.RegionPipGlyphAutoInherit;
        public Color FaceCueRegionPipBadgeOverride              => FcTheme.RegionPipBadgeOverride;
        public Color FaceCueRegionPipBadgeInherit               => FcTheme.RegionPipBadgeInherit;
        public Color FaceCueRegionPipBadgeLocked                => FcTheme.RegionPipBadgeLocked;
        public Color FaceCueRegionPipChipBackgroundWinner       => FcTheme.RegionPipChipBackgroundWinner;
        public Color FaceCueRegionPipChipBackground             => FcTheme.RegionPipChipBackground;
        public Color FaceCueRegionPipLockMarkerColor            => FcTheme.RegionPipLockMarkerColor;
        public Texture2D FaceCueRegionPipIconUpper              => FcTheme.RegionPipIconUpper;
        public Texture2D FaceCueRegionPipIconMid                => FcTheme.RegionPipIconMid;
        public Texture2D FaceCueRegionPipIconLower              => FcTheme.RegionPipIconLower;
        public Texture2D FaceCueRegionPipIconAuto               => FcTheme.RegionPipIconAuto;
        public Texture2D FaceCueRegionPipIconInherit            => FcTheme.RegionPipIconInherit;
        public Texture2D FaceCueRegionPipIconLibrary            => FcTheme.RegionPipIconLibrary;
        public float FaceCueRegionPipSpacerMapBarLeft           => FcTheme.RegionPipSpacerMapBarLeft;
        public float FaceCueRegionPipSpacerMapBarRight          => FcTheme.RegionPipSpacerMapBarRight;
        public float FaceCueRegionPipSpacerRecipeRowLeft        => FcTheme.RegionPipSpacerRecipeRowLeft;
        public float FaceCueRegionPipSpacerRecipeRowRight       => FcTheme.RegionPipSpacerRecipeRowRight;
        public float FaceCueRegionPipSpacerComponentRowLeft     => FcTheme.RegionPipSpacerComponentRowLeft;
        public float FaceCueRegionPipSpacerComponentRowRight    => FcTheme.RegionPipSpacerComponentRowRight;
        public float FaceCueRegionPipSpacerEntryRowLeft         => FcTheme.RegionPipSpacerEntryRowLeft;
        public float FaceCueRegionPipSpacerEntryRowRight        => FcTheme.RegionPipSpacerEntryRowRight;
        public float FaceCueRegionPipSpacerEntryPerSide         => FcTheme.RegionPipSpacerEntryPerSide;
        public float FaceCueRegionPipPerSideSeparatorThickness  => FcTheme.RegionPipPerSideSeparatorThickness;
        public Color FaceCueRegionPipPerSideSeparatorColor      => FcTheme.RegionPipPerSideSeparatorColor;
        public float FaceCueRegionPipDropdownRowHeight          => FcTheme.RegionPipDropdownRowHeight;
        public float FaceCueRegionPipDropdownGlyphColumnWidth   => FcTheme.RegionPipDropdownGlyphColumnWidth;
        public Color FaceCueRegionPipDropdownSeparatorColor     => FcTheme.RegionPipDropdownSeparatorColor;
        public float FaceCueRegionPipDropdownSeparatorThickness => FcTheme.RegionPipDropdownSeparatorThickness;
        public Color FaceCueRegionPipDropdownBackground         => FcTheme.RegionPipDropdownBackground;
        public Color FaceCueRegionPipDropdownBorderColor        => FcTheme.RegionPipDropdownBorderColor;
        public float FaceCueRegionPipDropdownBorderThickness    => FcTheme.RegionPipDropdownBorderThickness;
        public Color FaceCueRegionPipDropdownHoverBackground    => FcTheme.RegionPipDropdownHoverBackground;
        public Color FaceCueRegionPipDropdownSelectedBackground => FcTheme.RegionPipDropdownSelectedBackground;
        public Color FaceCueRegionPipDropdownLabelColor         => FcTheme.RegionPipDropdownLabelColor;
        public Color FaceCueRegionPipPopupBackground            => FcTheme.RegionPipPopupBackground;
        public Color FaceCueRegionPipPopupBorderColor           => FcTheme.RegionPipPopupBorderColor;
        public float FaceCueRegionPipPopupBorderThickness       => FcTheme.RegionPipPopupBorderThickness;
        public Color FaceCueRegionPipPopupHeaderColor           => FcTheme.RegionPipPopupHeaderColor;
        public float FaceCueRegionPipTooltipDistance            => FcTheme.RegionPipTooltipDistance;
        public float FaceCueRegionPipTooltipEdgeMargin          => FcTheme.RegionPipTooltipEdgeMargin;
        public float FaceCueRegionPipTooltipPadding             => FcTheme.RegionPipTooltipPadding;
        public float FaceCueRegionPipTooltipChipSpacing         => FcTheme.RegionPipTooltipChipSpacing;
        public float FaceCueRegionBottomBarHeight               => FcTheme.RegionBottomBarHeight;
        public Color FaceCueRegionBottomBarBackground           => FcTheme.RegionBottomBarBackground;
        public Color FaceCueRegionBottomBarBorderColor          => FcTheme.RegionBottomBarBorderColor;
        public float FaceCueRegionBottomBarBorderThickness      => FcTheme.RegionBottomBarBorderThickness;
        public float FaceCueRegionBottomBarItemSpacing          => FcTheme.RegionBottomBarItemSpacing;


        public override void InvalidateThemeCache()
        {
            _overrideAsset = null;
            _overrideLoadAttempted = false;
            _faceCueBaked = null;
            base.InvalidateThemeCache();
        }








        protected override void PaintHelpButton(Rect headerRow, float rightInset, string helpKey)
            => FaceCueExplainerButton.PaintLate(headerRow, helpKey, rightInset);


        protected override void TryHandleHelpClickAtRect(Rect headerRow, float rightInset, string helpKey)
            => FaceCueExplainerButton.TryHandleClickAtRect(headerRow, rightInset, helpKey);
    }
}
#endif
