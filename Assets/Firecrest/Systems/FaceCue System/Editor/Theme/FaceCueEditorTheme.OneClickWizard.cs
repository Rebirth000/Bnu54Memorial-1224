// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

	internal enum OneClickExplainerLayout { Below = 0, Above = 1, Foldout = 2, FoldoutHelp = 3, Hidden = 4, FoldoutHelpBox = 5, CustomImage = 6 }


	internal enum OneClickBarsFrame { Plain, Boxed }


	internal enum OneClickApplyLayout { Static = 0, Folding = 1 }


	internal enum OneClickSummaryAlignment { Left = 0, Center = 1, Right = 2 }

	internal partial class FaceCueEditorTheme
	{
		[Header("Onboarding Explainer: Chrome")]
		[Tooltip("Body fill of an onboarding explainer box. A calm, welcoming tint distinct from the action callouts.")]
		public Color OnboardingExplainerBackground = new Color(0.11999999731779099f, 0.10838709771633148f, 0.09290322661399841f, 1f);
		[Tooltip("Border rim of an onboarding explainer box. A soft blue, friendly rather than alerting.")]
		public Color OnboardingExplainerBorder = new Color(0.20000000298023224f, 0.15294118225574493f, 0.029411757364869118f, 1f);
		[Tooltip("Corner radius of the onboarding explainer card.")]
		[Range(0f, 20f)]
		public float OnboardingExplainerRadius = 5f;
		[Tooltip("Border thickness of the onboarding explainer card.")]
		[Range(1f, 4f)]
		public float OnboardingExplainerBorderThickness = 1f;

		[Header("Onboarding Explainer: Outer Spacing")]
		[Tooltip("Vertical space above the explainer box.")]
		[Range(0f, 40f)]
		public float OnboardingExplainerOuterTop = 3f;
		[Tooltip("Vertical space below the explainer box.")]
		[Range(0f, 40f)]
		public float OnboardingExplainerOuterBottom = 3f;
		[Tooltip("Outer space to the LEFT of the explainer box, between the parent column and the box.")]
		[Range(0f, 40f)]
		public float OnboardingExplainerOuterLeft = 30f;
		[Tooltip("Outer space to the RIGHT of the explainer box, between the box and the parent's right edge.")]
		[Range(0f, 40f)]
		public float OnboardingExplainerOuterRight = 30f;

		[Header("Onboarding Explainer: Content Padding")]
		[Tooltip("Inner inset between the left edge of the card and the text column.")]
		[Range(0f, 30f)]
		public float OnboardingExplainerContentLeft = 6f;
		[Tooltip("Inner inset between the text column and the right edge of the card.")]
		[Range(0f, 30f)]
		public float OnboardingExplainerContentRight = 6f;
		[Tooltip("Inner inset between the top edge of the card and the first line of text.")]
		[Range(0f, 30f)]
		public float OnboardingExplainerContentTop = 3f;
		[Tooltip("Inner inset between the last line of text and the bottom edge of the card.")]
		[Range(0f, 30f)]
		public float OnboardingExplainerContentBottom = 3f;





		[Header("OneClick Wizard: Outer Spacing")]
		[Tooltip("Gap below the window title before the step strip.")]
		[Range(0f, 64f)]
		public float OneClickWizardOuterPaddingTop = 20f;
		[Tooltip("Gap below the footer buttons to the window's bottom edge.")]
		[Range(0f, 64f)]
		public float OneClickWizardOuterPaddingBottom = 4f;
		[Tooltip("Left inset applied to all wizard content.")]
		[Range(0f, 64f)]
		public float OneClickWizardOuterPaddingLeft = 20f;
		[Tooltip("Right inset applied to all wizard content.")]
		[Range(0f, 64f)]
		public float OneClickWizardOuterPaddingRight = 20f;

		[Header("OneClick Wizard: Inner (step body) Spacing")]
		[Tooltip("Gap below a step's title before its controls.")]
		[Range(0f, 64f)]
		public float OneClickWizardInnerPaddingTop = 10f;
		[Tooltip("Gap below the step body, above the footer buttons.")]
		[Range(0f, 64f)]
		public float OneClickWizardInnerPaddingBottom = 10f;
		[Tooltip("Left inset for a step's body, inside the outer inset.")]
		[Range(0f, 48f)]
		public float OneClickWizardInnerPaddingLeft = 10f;
		[Tooltip("Right inset for a step's body, inside the outer inset.")]
		[Range(0f, 48f)]
		public float OneClickWizardInnerPaddingRight = 10f;

		[Header("OneClick Wizard: Footer Buttons")]
		[Tooltip("Width of the Back / Next buttons.")]
		[Range(60f, 280f)]
		public float OneClickWizardFooterButtonWidth = 150f;
		[Tooltip("Height of the Back / Next buttons.")]
		[Range(20f, 72f)]
		public float OneClickWizardFooterButtonHeight = 30f;

		[Header("OneClick Wizard: Title Fonts")]
		[Tooltip("Font size of the lineless section titles in the wizard (Rig Families, Real Speech, and the like). The SML / Pseudo-Viseme sub-labels are exempt.")]
		[Range(8, 24)]
		public int OneClickWizardSectionTitleFontSize = 13;
		[Tooltip("Font size of a step's top title (Drop Your Character In, Confirm The Family Is Right, and so on).")]
		[Range(8, 28)]
		public int OneClickWizardStepTitleFontSize = 20;
		[Tooltip("Colour of a step's top title. Fully transparent uses the theme's title colour.")]
		public Color OneClickWizardStepTitleColor = new Color(0f, 0f, 0f, 0f);
		[Tooltip("Font size of a step's instruction line, centred under the top title.")]
		[Range(8, 20)]
		public int OneClickWizardStepSubtitleFontSize = 15;
		[Tooltip("Colour of a step's instruction line. Fully transparent uses the theme's subtitle colour.")]
		public Color OneClickWizardStepSubtitleColor = new Color(0f, 0f, 0f, 0f);
		[Tooltip("Size of the ? help button beside a step's top title.")]
		[Range(12f, 40f)]
		public float OneClickWizardStepHelpButtonSize = 22f;
		[Tooltip("Size of the ? inside the help button beside a step's top title.")]
		[Range(8, 28)]
		public int OneClickWizardStepHelpGlyphSize = 14;
		[Tooltip("Font size of the Channel Drivers and Channel Maps titles on the Apply step, above the rows' names and " +
			"below the section titles.")]
		[Range(8, 24)]
		public int OneClickWizardColumnTitleFontSize = 12;

		[Header("OneClick Wizard: Layout Experiments")]
		[Tooltip("How each detect section's onboarding copy sits against its bars: Below the bars (data first), " +
			"Above them, Foldout (folded by default, click the title to reveal), FoldoutHelp (a foldout with a " +
			"? affordance), FoldoutHelpBox (? and arrow inside one box), CustomImage (state-specific artwork), or Hidden.")]
		public OneClickExplainerLayout OneClickWizardExplainerLayout = OneClickExplainerLayout.Foldout;
		[Tooltip("Height of the explainer foldout control in GUI points, shared by Foldout, Foldout Help, Foldout Help Box, " +
			"and Custom Image. The help box widens to fit its arrow, and images retain their aspect ratio.")]
		[Range(8f, 48f)]
		public float OneClickWizardFoldoutSize = 14f;
		[Tooltip("How far the explainer foldout control sits below the centre of its title row, in GUI points, so it lines " +
			"up with the title's capitals rather than its full line. Moves only the control, not the row or the spacing.")]
		[Range(-6f, 6f)]
		public float OneClickWizardFoldoutNudgeDown = 2f;
		[Tooltip("Tint the Custom Image help badge's rim and ? with the section-arrow colour. Off uses the three badge " +
			"colours below.")]
		public bool OneClickWizardCustomImageTint;
		[Tooltip("Rim of the Custom Image help badge.")]
		public Color OneClickWizardHelpBadgeRim = new Color(0.733f, 0.561f, 0.110f, 1f);
		[Tooltip("Fill of the Custom Image help badge.")]
		public Color OneClickWizardHelpBadgeFill = new Color(0.165f, 0.149f, 0.125f, 1f);
		[Tooltip("The ? inside the Custom Image help badge.")]
		public Color OneClickWizardHelpBadgeGlyph = new Color(0.733f, 0.561f, 0.110f, 1f);
		[Tooltip("How round the Custom Image help badge's body is: 1 a full circle, 0 a rounded square. Its point keeps " +
			"its shape either way.")]
		[Range(0f, 1f)]
		public float OneClickWizardHelpBadgeRoundness = 1f;
		[Tooltip("How long the Custom Image help badge takes to turn when its section folds or unfolds, in seconds. 0 " +
			"turns it at once.")]
		[Range(0f, 1f)]
		public float OneClickWizardHelpBadgeTurnSeconds = 0.15f;
		[Tooltip("Whether the detected bars sit in their own framed box, level with the explainer box (Boxed), " +
			"or plain and unframed (Plain).")]
		public OneClickBarsFrame OneClickWizardBarsFrame = OneClickBarsFrame.Boxed;

		[Header("OneClick Wizard: Apply Step Boxes")]
		[Tooltip("Wizard Actions on the Apply step: Static (every control open) or Folding (a short summary, with Show " +
			"Options under it).")]
		public OneClickApplyLayout OneClickWizardWizardActionsLayout = OneClickApplyLayout.Folding;
		[Tooltip("Mandatory Components on the Apply step: Static or Folding.")]
		public OneClickApplyLayout OneClickWizardMandatoryLayout = OneClickApplyLayout.Folding;
		[Tooltip("Channel Drivers & Maps on the Apply step: Static or Folding.")]
		public OneClickApplyLayout OneClickWizardDriversMapsLayout = OneClickApplyLayout.Folding;
		[Tooltip("Sources & Bridges on the Apply step: Static or Folding.")]
		public OneClickApplyLayout OneClickWizardSourcesLayout = OneClickApplyLayout.Folding;
		[Tooltip("Space between a folding box and its Show Options strip.")]
		[Range(-10f, 20f)]
		public float OneClickWizardFoldStripSpaceAbove = 0f;
		[Tooltip("Space below the Show Options strip, before the next box.")]
		[Range(0f, 20f)]
		public float OneClickWizardFoldStripSpaceBelow = 3f;
		[Tooltip("Which way a folding box's summary text leans.")]
		public OneClickSummaryAlignment OneClickWizardSummaryAlignment = OneClickSummaryAlignment.Center;
		[Tooltip("Colour of a folding box's summary text. Fully transparent uses the ordinary label colour.")]
		public Color OneClickWizardSummaryColor = new Color(0f, 0f, 0f, 0f);
		[Tooltip("Font size of a folding box's summary text.")]
		[Range(8, 20)]
		public int OneClickWizardSummaryFontSize = 12;

		[Header("OneClick Wizard: Driver-to-Map Links")]
		[Tooltip("Base colour of the elbow lines drawn from a driver toggle to the maps it backs. The " +
			"apply step fades this back for drivers that will not be installed. Default is the warm accent " +
			"that already carries the section arrows and title hairlines, so the lines read as chrome, not data.")]
		public Color OneClickWizardLinkColor = new Color(0.753f, 0.604f, 0.361f, 0.85f);

		[Header("OneClick Wizard: What the Character Has")]
		[Tooltip("Text colour for something the character already has: the names on the Apply step's rows it already has, and " +
			"the created assets listed on Verify. One colour for both, so it reads as \"exists on this character\" " +
			"wherever it appears.")]
		public Color OneClickWizardPresentText = new Color(0.81568635f, 0.75294125f, 0.5647059f, 1f);

		[Tooltip("On, only the present tag beside a row's picker takes the present colour and the name keeps the " +
			"ordinary label colour. Off, the name is coloured too.")]
		public bool OneClickWizardPresentColorSuffixOnly = true;

		[Header("OneClick Wizard: Row Tags")]
		[Tooltip("Size of the small tags at the end of an Apply step row: present, added for another driver, and comes " +
			"with every driver.")]
		[Range(8f, 24f)]
		public float OneClickWizardTagIconSize = 12f;

		[Tooltip("The present tag, a check in a circle, on a row the character already has.")]
		public Color OneClickWizardPresentIcon = new Color(0.81568635f, 0.75294125f, 0.5647059f, 1f);

		[Tooltip("The link tag, on a driver turned on because another driver needs it.")]
		public Color OneClickWizardDependencyIcon = new Color(0.753f, 0.604f, 0.361f, 1f);

		[Tooltip("The lock tag, on what comes with every driver and is not a choice of its own.")]
		public Color OneClickWizardRequiredIcon = new Color(0.62f, 0.62f, 0.62f, 1f);

		[Tooltip("The colour cut into the tags: the present tag's check and the lock's keyhole.")]
		public Color OneClickWizardTagIconGlyph = new Color(0.16f, 0.16f, 0.16f, 1f);



		[SommelierFessEmboite(nameof(GlissadeEmboite))] private const string kPionArabesque = "Written by Christos Nasioutzikis, who holds every right in it.";

		[Header("OneClick Wizard: Verify Warnings")]
		[Tooltip("Size of the icon at the left of each warning on the Verify step.")]
		[Range(12f, 48f)]
		public float OneClickWizardWarningIconSize = 32f;
		[Tooltip("Space between a warning's icon and its text, and between its text and its Resolve button.")]
		[Range(0f, 24f)]
		public float OneClickWizardWarningGap = 10f;
		[Tooltip("Width of a warning's Resolve button.")]
		[Range(50f, 160f)]
		public float OneClickWizardWarningResolveWidth = 90f;
		[Tooltip("Height of a warning's Resolve button.")]
		[Range(16f, 36f)]
		public float OneClickWizardWarningResolveHeight = 24f;
		[Tooltip("Space between one warning and the next.")]
		[Range(0f, 16f)]
		public float OneClickWizardWarningSpacing = 4f;



		[SommelierFessEmboite(s_ballonneKengaiIkat)] private const string GlissadeEmboite = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("TRESSURE_RHUMB_EBAUCHE")] private sealed class SommelierFessEmboite : System.Attribute { public SommelierFessEmboite(string text) { _ = text; } }

		[Header("OneClick Wizard: What Got Applied")]
		[Tooltip("The Added tag, on what Apply put on the character. The documentation's release notes use the same green for Added.")]
		public Color OneClickWizardChangeAddedColor = new Color(0.3608f, 0.7216f, 0.3608f, 1f);
		[Tooltip("The Created tag, on a map Apply made. The release notes' blue, so a new map reads apart from a new component.")]
		public Color OneClickWizardChangeCreatedColor = new Color(0.4510f, 0.6353f, 0.9020f, 1f);
		[Tooltip("The Changed, Rewritten and Reset tags, on what was already there and got the wizard's version. The release notes' gold for Changed.")]
		public Color OneClickWizardChangeAlteredColor = new Color(0.7529f, 0.6039f, 0.3608f, 1f);
		[Tooltip("The Blank match on a rig map Apply wrote empty, for you to fill in. Near white, since a blank map is not a fault.")]
		public Color OneClickWizardMatchBlankColor = new Color(0.86f, 0.85f, 0.82f, 1f);
		[Tooltip("Width of the tag column, in GUI points, so every line's text starts at one edge.")]
		[Range(40f, 140f)]
		public float OneClickWizardChangeTagWidth = 82f;

		[SommelierFessEmboite(nameof(kPionArabesque))] private const string s_ballonneKengaiIkat = "No attempt may be made to derive the source of the compiled parts.";



		[Header("OneClick Wizard: Drag-to-Assign Overlay")]
		[Tooltip("Fill drawn over the whole window while a character is dragged onto it. The button-background " +
			"grey at low alpha, so the step behind stays readable.")]
		public Color OneClickWizardDropOverlayColor = new Color(0.34901962f, 0.32941177f, 0.30980393f, 0.2f);
		[Tooltip("Colour of the dashed drop-zone border and its prompt text.")]
		public Color OneClickWizardDropBorderColor = new Color(0.749f, 0.706f, 0.659f, 0.9f);
		[Tooltip("Corner radius of the dashed drop-zone box.")]
		[Range(0f, 40f)]
		public float OneClickWizardDropBorderRadius = 12f;
		[Tooltip("Line thickness of the dashed drop-zone border.")]
		[Range(1f, 8f)]
		public float OneClickWizardDropBorderThickness = 2f;
		[Tooltip("Length of each dash on the drop-zone border.")]
		[Range(1f, 32f)]
		public float OneClickWizardDropDashLength = 6f;
		[Tooltip("Gap between dashes on the drop-zone border.")]
		[Range(1f, 32f)]
		public float OneClickWizardDropDashGap = 4f;
		[Tooltip("Inset of the dashed drop-zone box from the window edges.")]
		[Range(0f, 64f)]
		public float OneClickWizardDropInset = 16f;
	}
}
