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

		[CoiffureFomalhautGunwalePilaster(EchinusBouffantGanymedeAscus)] private const string kFuseeMainspringVolteCapriole = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("BALAYAGE_CALLISTO")] private sealed class CoiffureFomalhautGunwalePilaster : System.Attribute { public CoiffureFomalhautGunwalePilaster(string text) { _ = text; } }


		[Header("Rig Designer: Left Panel")]
		[Tooltip("Initial fraction of the window taken by the left picker panel. The divider stays user-draggable.")]
		[Range(0.05f, 0.55f)]
		public float RigDesignerLeftPanelFraction = 0.18000000715255737f;
		[Tooltip("Initial zoom for the viseme picker on new windows.")]
		[Range(0.6f, 2.5f)]
		public float RigDesignerLeftZoom = 1.0f;
		[Tooltip("Multiplier applied to the left-panel icon on top of the zoom.")]
		[Range(0.5f, 3f)]
		public float RigDesignerLeftIconScale = 1.2000000476837158f;
		[Tooltip("Base font size for viseme labels in the left panel. Zoom multiplies on top.")]
		[Range(9, 20)]
		public int RigDesignerLeftLabelFontSize = 15;

		[Header("Rig Designer: Right Panel")]
		[Tooltip("Size of the big preview icon at the top of the right column, in pixels.")]
		[Range(64f, 256f)]
		public float RigDesignerRightIconSize = 190.0f;
		[Tooltip("Font size for the entry-name header title at the top of the right pane.")]
		[Range(10, 22)]
		public int RigDesignerHeaderTitleSize = 22;
		[Tooltip("Font size for the right-pane recipe description text.")]
		[Range(9, 16)]
		public int RigDesignerExplainerTextSize = 12;
		[Tooltip("Horizontal padding on the left + right of the per-blendshape row list. 0 = rows hug the pane edges.")]
		[Range(0, 32)]
		public int RigDesignerRowHorizontalPadding = 15;
		[Tooltip("Horizontal padding on the Recipe Settings section inside the channel right header. Detached from the row padding.")]
		[Range(0, 32)]
		public int RigDesignerRecipeSettingsPadding = 0;
		[Tooltip("Width of the numeric value field at the trailing edge of the row weight slider, in pixels.")]
		[Range(30, 120)]
		public int RigDesignerWeightValueWidth = 40;
		[Tooltip("Hover-row tint for the left picker.")]
		public Color RigDesignerRowHoverTint = new Color(0.4745098352432251f, 0.41568630933761599f, 0.250980406999588f, 1.0f);

		[Header("Rig Designer: Authoring")]
		[Tooltip("Seconds a just-created entry keeps its highlight outline after the first interaction. 0 = highlight off.")]
		[Range(0f, 10f)]
		public float RigDesignerNewEntryHighlightSeconds = 3.0f;
		[Tooltip("Outline color used for a newly created rig-authoring entry.")]
		public Color NewEntryHighlight = new Color(0.30f, 0.58f, 0.95f, 0.90f);
		[Tooltip("Outline color used after a rig-authoring entry is reordered.")]
		public Color OrderChangeHighlight = new Color(0.62f, 0.45f, 0.92f, 0.90f);
		[Tooltip("Outline and label color used for an unassigned rig-authoring entry.")]
		public Color UnassignedHighlight = new Color(0.95f, 0.78f, 0.40f, 0.95f);
		[Tooltip("Corner radius of rig-authoring entry highlight outlines.")]
		[Range(0f, 20f)]
		public float NewEntryHighlightRadius = 4f;

		[Header("Rig Designer: Camera Button")]
		[Tooltip("Badge color on the toolbar's camera button while a camera is on the character's face.")]
		public Color RigDesignerCameraPipColor = new Color(0.8773585f, 0.26565742f, 0.18623178f, 1f);
		[Tooltip("Badge color while the camera is held but parked, because nothing here has a face to aim at yet.")]
		public Color RigDesignerCameraPipWaitingColor = new Color(0.78039217f, 0.6006426f, 0.29803923f, 0.5f);
		[Tooltip("Badge offset from the button's top-right corner, as a fraction of the button's width and height. Positive X walks it left and positive Y walks it down, so 0,0 sits flush in the corner. Negative pushes it back out past the corner, which draws fine.")]
		public Vector2 RigDesignerCameraPipOffset = new Vector2(-0.075f, -0.1f);
		[Tooltip("Badge diameter as a fraction of the button's height, so it tracks the button rather than a pixel size.")]
		[Range(0f, 0.6f)]
		public float RigDesignerCameraPipSize = 0.35f;

		[Header("Rig Designer: Author Drive (Eyes)")]
		[Tooltip("Left + right inner padding on the Author Drive bar, independent of the renderers strip.")]
		[Range(0f, 200f)]
		public float RigDesignerAuthorDriveBarInnerPadding = 160.0f;
		[Tooltip("Symmetric horizontal clip on both Author Drive hairlines. They shrink toward the bar center while contents keep full width.")]
		[Range(0f, 200f)]
		public float RigDesignerAuthorDriveHairlineSideClip = 120.0f;
		[Tooltip("When on, the Author Drive bar paints above the renderer-groups editor instead of below the active-renderers strip.")]
		public bool RigDesignerAuthorDriveAboveRenderers = false;
		[Tooltip("Speech (jaw, lip) pad placement. 0 = Swap (shares the icon region), 1 = Side (own column), 2 = Both (swap + runtime toggle).")]
		[Range(0, 2)]
		public int RigDesignerVisemePadPlacementMode = 2;
		[Tooltip("Viseme icon shown behind the pad's grid in the icon region. 0 = None, 1 = Under, 2 = Inside.")]
		[Range(0, 2)]
		public int RigDesignerVisemePadIconDisplay = 1;
		[Tooltip("Tint painted over the in-grid viseme icon (Under / Inside modes). Transparent leaves it untouched.")]
		public Color RigDesignerVisemePadIconTint = new Color(0.20000000298023225f, 0.18156681954860688f, 0.15576037764549256f, 0.800000011920929f);
		[Tooltip("Paint the hairline above the Author Drive bar.")]
		public bool RigDesignerAuthorDriveTopHairline = false;
		[Tooltip("Paint the hairline below the Author Drive bar.")]
		public bool RigDesignerAuthorDriveBottomHairline = true;

		[Header("Rig Designer: Right-Pane Spacing")]
		[Tooltip("Vertical gap below the right-pane title and above the hairline divider.")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingTitleToHairline = 0.0f;
		[Tooltip("Vertical gap below the hairline and above the subtitle line.")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingHairlineToSubtitle = 0.0f;
		[Tooltip("Vertical gap below the subtitle and above the description text.")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingSubtitleToDescription = 0.0f;
		[Tooltip("Vertical gap between the description body and the image column on its right.")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingDescriptionToImage = 0.0f;
		[Tooltip("Horizontal pad on the LEFT of the description column in the right-pane header.")]
		[Range(0f, 40f)]
		public float RigDesignerHeaderDescriptionLeftPad = 3f;
		[Tooltip("Horizontal pad on the RIGHT of the description column in the right-pane header.")]
		[Range(0f, 40f)]
		public float RigDesignerHeaderDescriptionRightPad = 0.0f;
		[Tooltip("Horizontal pad on the LEFT of the entire right-pane header card.")]
		[Range(0f, 40f)]
		public float RigDesignerHeaderBoxLeftPad = 0.0f;
		[Tooltip("Horizontal pad on the RIGHT of the entire right-pane header card.")]
		[Range(0f, 40f)]
		public float RigDesignerHeaderBoxRightPad = 0.0f;

		[Header("Rig Designer: Setup Guidance")]
		[Tooltip("Body text color for the setup-guidance block. Warmer than the per-entry description on purpose: the two sit in the same column and read as the same kind of text otherwise, where one is advice about the whole set and the other is about the one recipe in front of you.")]
		public Color RigDesignerSetupGuidanceTextColor = new Color(0.70980394f, 0.6509804f, 0.48235297f, 1f);
		[Tooltip("Indent of the right-pane setup-guidance body (\"How to Set Up the Visemes\" on Speech), so it can sit apart from the per-entry description below it. 0 lines the two up.")]
		[Range(0f, 40f)]
		public float RigDesignerSetupGuidanceInset = 0.0f;
		[Tooltip("Clear space held at the right edge of the guidance body's full-width lines, below the image.")]
		[Range(0f, 40f)]
		public float RigDesignerSetupGuidanceRightGutter = 23f;

		[Header("Rig Designer: Description Flow")]
		[Tooltip("Justify the right-pane description, so it flows to a hard right edge. Off leaves it ragged.")]
		public bool RigDesignerDescriptionJustified = true;
		[Tooltip("Clear space held between the description and the entry image beside it. Justified text reaches this edge on every line, where ragged text rarely did, so it wants more room than the old layout left.")]
		[Range(0f, 40f)]
		public float RigDesignerDescriptionImageGutter = 10.0f;
		[Tooltip("Clear space held at the right edge of the description's full-width lines, below the image.")]
		[Range(0f, 40f)]
		public float RigDesignerDescriptionRightGutter = 8.0f;
		[Tooltip("Clear space below the last line of the description, before the bottom edge of the header card.")]
		[Range(0f, 40f)]
		public float RigDesignerDescriptionBottomGutter = 4.0f;

		[Header("Rig Designer: Preview Bar")]
		[Tooltip("Left indent of the secondary-articulation preview bar above the Speech right editor (Preview Rounded / Preview Opened, or Preview On Shape). Detached from the blendshape row padding so the bar can sit tighter than the rows below it.")]
		[Range(0f, 40f)]
		public float RigDesignerPreviewBarPadLeft = 15.0f;
		[Tooltip("Right indent of the same bar. The controls pack to the left, so this only bites once they fill the width.")]
		[Range(0f, 40f)]
		public float RigDesignerPreviewBarPadRight = 15.0f;

		[Header("Rig Designer: Per-Side Entry (Eyes)")]
		[Tooltip("When on, the L and R side rows paint side-by-side as two equal columns. Off stacks them vertically.")]
		public bool RigDesignerDualEyeSideRowsHorizontal = true;
		[Tooltip("Vertical gap between the L and R side rows when stacked. Ignored in horizontal-split mode.")]
		[Range(0f, 40f)]
		public float RigDesignerDualEyeStackedSideRowSpacing = 3.0f;
		[Tooltip("Vertical gap between the strip header and the divider hairline on per-side entries.")]
		[Range(0f, 40f)]
		public float RigDesignerDualEyeDividerSpaceAbove = 6.0f;
		[Tooltip("Vertical gap between the divider hairline and the first side row on per-side entries.")]
		[Range(0f, 40f)]
		public float RigDesignerDualEyeDividerSpaceBelow = 6.0f;
		[Tooltip("Vertical gap below the right-pane header card and above the renderers strip.")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingHeaderToRenderers = 0.0f;
		[Tooltip("Vertical gap between the renderers strip and the Author Drive bar (Eyes-only).")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingRenderersToAuthorDrive = 0.0f;
		[Tooltip("Vertical gap between the Author Drive bar and the first cluster section (Eyes-only).")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingAuthorDriveToFirstCluster = 0.0f;
		[Tooltip("Additional vertical gap between adjacent cluster sections, on top of each cluster's own spacing.")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingClusterToCluster = 0.0f;
		[Tooltip("Vertical gap below the last cluster section and above the footer add-button row.")]
		[Range(0f, 40f)]
		public float RigDesignerSpacingLastClusterToFooter = 0.0f;


		[CoiffureFomalhautGunwalePilaster(kFuseeMainspringVolteCapriole)] private const string EchinusBouffantGanymedeAscus = "Keeping this statement in place is a condition of the licence.";
		[Header("Rig Designer: Mental State")]
		[Tooltip("Fill of the Agitation bar on the Emotion tab's Mental State readout.")]
		public Color RigDesignerAxisAgitationFill = new Color(0.4f, 0.09777777f, 0.08f, 1f);
		[Tooltip("Fill of the Excitement bar on the Emotion tab's Mental State readout.")]
		public Color RigDesignerAxisExcitementFill = new Color(0.4f, 0.29333335f, 0.08f, 1f);
		[Tooltip("Fill of the Arousal bar on the Emotion tab's Mental State readout.")]
		public Color RigDesignerAxisArousalFill = new Color(0.4f, 0.08f, 0.36327866f, 1f);

		[Header("Rig Designer: Emotion Preview")]
		[Tooltip("Fill of each expression's share bar under a whole emotion's Peak preview.")]
		public Color RigDesignerEmotionShareFill = new Color(0.7f, 0.63f, 0.42f, 1f);
		[Tooltip("One pixel outline around each expression's share bar. Transparent draws none.")]
		public Color RigDesignerEmotionShareOutline = new Color(0.06f, 0.06f, 0.06f, 1f);
		[Tooltip("Corner radius of each expression's share bar, its track and fill alike.")]
		[Range(0, 6)]
		public int RigDesignerEmotionShareRadius = 1;
		[Tooltip("Fill of the Intensity slider on the Emotion Preview bar. Drawn dimmed while an Animated preview waits for the slider to be released.")]
		public Color RigDesignerEmotionIntensityFill = new Color(0.95f, 0.73625f, 0.09500002f, 1f);
		[Tooltip("One pixel outline around the Intensity slider. Transparent draws none.")]
		public Color RigDesignerEmotionIntensityOutline = new Color(0.47058827f, 0.4156863f, 0.2509804f, 1f);
		[Tooltip("Corner radius of the Intensity slider, its track and fill alike.")]
		[Range(0, 6)]
		public int RigDesignerEmotionIntensityRadius = 6;
	}
}
