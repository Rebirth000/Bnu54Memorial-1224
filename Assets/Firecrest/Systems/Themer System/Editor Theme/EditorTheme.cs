// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








using System.Globalization;
using UnityEngine;
using UnityEngine.Serialization;

namespace Firecrest.Editor
{
    /// <summary>
    /// Horizontal alignment of the icon + text block inside a themed
    /// info box. When text is long enough to wrap, alignment falls
    /// back to Left so the wrap uses the full available width.
    /// </summary>
    public enum InfoBoxAlignment
    {
        /// <summary>Anchor the icon + text block to the left edge.</summary>
        Left,
        /// <summary>Center the icon + text block in the box.</summary>
        Center,
        /// <summary>Anchor the icon + text block to the right edge.</summary>
        Right,
    }

    /// <summary>
    /// How themed chrome is snapped to whole device pixels. Ordered as a fallback chain, so each mode
    /// falls back to the one after it when it cannot produce a trustworthy result.
    /// </summary>
    public enum PixelAlignMode
    {
        /// <summary>
        /// Snaps in the view's own window space at the view's scale. Falls back to
        /// <see cref="Guard"/> when that conversion is unavailable or returns a result a snap
        /// could not produce.
        /// </summary>
        CustomScaling,
        /// <summary>
        /// Snaps through screen space and keeps the unsnapped rect whenever the result lands further
        /// from it than a snap could move an edge.
        /// </summary>
        Guard,
        /// <summary>Draws every rect exactly where it was laid out, with no snapping.</summary>
        None,
    }

    /// <summary>
    /// Controls how a Title's hairline responds to the title's
    /// header-spacing L/R values. The label always responds to L/R
    /// (left = label inset on the left, right = label inset on the right).
    /// The question is what the hairline does about it.
    /// </summary>
    public enum TitleHairlineMode
    {
        /// <summary>Hairline anchors at the parent's left edge (ignoring HeaderLeftSpacing) and trims its right end by HeaderRightSpacing. The line "shortens" when R is set. L only shifts the label.</summary>
        Shorten,
        /// <summary>Hairline always spans the parent's full width, ignoring both HeaderLeftSpacing and HeaderRightSpacing. Only the label moves.</summary>
        FullWidth,
    }

    /// <summary>How interactive picker and dropdown windows are hosted by editor primitives.</summary>
    public enum EditorDropdownWindowMode
    {
        /// <summary>Use Unity's supported dropdown API, including its normal focus and dismissal behavior.</summary>
        UnityDefault = 0,

        /// <summary>Use Unity's internal popup path without taking keyboard focus, falling back to UnityDefault.</summary>
        NonFocusingPopupExperimental = 1,
    }

    /// <summary>Safe host used when the experimental dropdown path is unavailable.</summary>
    public enum EditorDropdownWindowFallback
    {
        /// <summary>Use Unity's supported dropdown host and its native dismissal behavior.</summary>
        UnityDropdown = 0,

        /// <summary>Use a focused popup window with shared outside-click dismissal.</summary>
        FocusedPopup = 1,
    }

    /// <summary>How passive informational tooltip windows are hosted by editor primitives.</summary>
    public enum EditorTooltipWindowMode
    {
        /// <summary>Draw inside the owning editor surface without creating a native window.</summary>
        Contained = 0,

        /// <summary>Use Unity's supported floating popup, which can take keyboard focus.</summary>
        FloatingPopup = 1,

        /// <summary>Use Unity's internal popup path without taking focus, falling back to Contained.</summary>
        NonFocusingPopupExperimental = 2,
    }

    /// <summary>Safe host used when the experimental tooltip path is unavailable.</summary>
    public enum EditorTooltipWindowFallback
    {
        /// <summary>Draw inside the owning editor surface.</summary>
        Contained = 0,

        /// <summary>Use Unity's supported floating popup, which can take keyboard focus.</summary>
        FloatingPopup = 1,
    }

    /// <summary>
    /// ScriptableObject token bag consumed by <see cref="ThemedDrawers"/>
    /// and its subclasses. Holds every palette / dimension / typography
    /// value the themed primitives need to render.
    /// </summary>
    /// <remarks>
    /// Live-editable as an asset at any path. The canonical framework
    /// default lives at <c>Assets/Resources/Systems/EditorTheme.asset</c>
    /// so <see cref="ThemedDrawers.Theme"/> can load it via
    /// <see cref="Resources.Load{T}(string)"/>. The type is intentionally
    /// not <c>#if UNITY_EDITOR</c>-guarded so the asset participates in
    /// player builds when projects ship its <c>.asset</c> file. Field
    /// initializers represent neutral, Unity-like defaults, and project
    /// override SOs (or in-code <c>PopulateDefaults</c> overrides on a
    /// subclassed themer) supply project-specific palettes on top of
    /// these baseline values.
    ///
    /// Field organization:
    ///   • System block: text roles, state colors, prefab-override
    ///     stripe, tier bar palette. Cross-primitive tokens.
    ///   • Per-primitive blocks: every other token lives inside the
    ///     block of the primitive that consumes it. Container primitives
    ///     (Title, Section, Headless Box, Window Header) split their
    ///     tokens into <c>Shared</c> (used by both top-level and nested
    ///     variants), <c>Top-level</c> + <c>Nested</c> (mirrored sets
    ///     where each variant carries its own value), <c>Error</c>, and
    ///     <c>Warning</c> (color overrides applied when the primitive
    ///     renders in a validation-error or validation-warning state).
    ///     Title shares its Error / Warning palette across top-level and
    ///     nested.
    ///   • Sub-grouping: each variant's tokens are further split via
    ///     indented Unity <c>[Header]</c> attributes into Chrome (visual
    ///     constants), Header / Text (typography), Outer Spacing
    ///     (Left / Right / Top / Bottom), Header Padding, Content Padding,
    ///     Gutter, and Indent (nested only). Order is consistent across
    ///     primitives, with sub-blocks omitted when n/a.
    /// </remarks>
    [CreateAssetMenu(menuName = "Firecrest/Editor Theme", fileName = "EditorTheme")]
    public partial class EditorTheme : ScriptableObject
    {




        [Header("System: Text + State")]
        [Tooltip("Primary headline text used by WindowHeader and other generic headings.")]
        public Color HeaderText = new Color(0.8156863f, 0.7529412f, 0.5647059f, 1f);

        [Tooltip("Primary body text: Section header label, Field labels, Foldout labels, ProgressBar labels, Button labels, Popup labels.")]
        [FormerlySerializedAs("Text")]
        public Color BodyText               = new Color(0.80f, 0.80f, 0.80f, 1f);

        [Tooltip("Secondary / muted text used by WindowHeader, hints, and other generic content.")]
        [FormerlySerializedAs("TextSecondary")]
        public Color SubtitleText = new Color(0.5411765f, 0.52156866f, 0.49803922f, 1f);

        [Tooltip("Label text color when the row's underlying control currently has keyboard focus (i.e. the user clicked / selected it for editing).")]
        public Color SelectedLabel = new Color(0.4509804f, 0.63419116f, 0.9019608f, 1f);

        [Tooltip("Text color when a control is disabled.")]
        public Color DisabledText = new Color(0.4392157f, 0.41568628f, 0.3882353f, 1f);

        [Tooltip("Translucent gray overlay painted over a row when it is inside an EditorGUI.DisabledScope.")]
        public Color DisabledOverlay        = new Color(0.15f, 0.15f, 0.15f, 0.35f);

        [Tooltip("Stripe (and replacement border) shown when a prop overrides its prefab source. System affordance, consistent across all primitives.")]
        public Color PrefabOverrideStripe = new Color(0.16f, 0.4068573f, 0.8f, 1f);

        [Tooltip("Universal border color shown on the active / selected / pressed state of any interactive element (checkbox click-down, toggle press, focused field).")]
        public Color SelectionBorder = new Color(0.346875f, 0.440625f, 0.6f, 1f);

        [Tooltip("Resizable-splitter band color. Default is a subtle light gray. Project themes can swap to e.g. SelectionBorder for a more visible accent.")]
        public Color SplitterBand = new Color(0.55f, 0.55f, 0.55f, 0f);

        [Tooltip("Resizable-splitter handle indicator color (the short hairline at the splitter's center). Defaults to a slightly darker gray than SplitterBand.")]
        public Color SplitterHandle = new Color(0.5882353f, 0.5372549f, 0.40000004f, 1f);


        [ZeitnotMurrineSommelier(SaltireHypha)] private const string _cabrioleBinnacleFouette = "You hold it under the Unity Asset Store agreement and its published terms.";


        [Header("System: Tier Bar Palette")]
        [Tooltip("FieldTier.None: default uncategorized bar color.")]
        public Color TierNone = new Color(0.5754717f, 0.56189924f, 0.56189924f, 1f);

        [Tooltip("FieldTier.Basic: product-facing knobs.")]
        public Color TierBasic = new Color(0.2901961f, 0.56078434f, 0.3372549f, 0.34901962f);

        [Tooltip("FieldTier.Advanced: tuning-only knobs.")]
        public Color TierAdvanced = new Color(0.7529412f, 0.627451f, 0.2901961f, 0.34901962f);

        [Tooltip("FieldTier.Expert: debug / diagnostic fields.")]
        [FormerlySerializedAs("TierDeveloper")]
        public Color TierExpert = new Color(0.72156864f, 0.3137255f, 0.3137255f, 0.34901962f);

        [ZeitnotMurrineSommelier(s_taffrailRemontoireMezair)] private const string SaltireHypha = "This notice is to be left where it is.";



        [Header("System: Layout")]
        [Tooltip("Pixels to extend the themed inspector body outward past Unity's default LEFT inspector " +
                 "margin. CustomEditor-only. EditorWindow paint paths are unaffected. Mechanism: " +
                 "BeginThemedInspector closes Unity's inspectorDefaultMargins wrapper (EndVertical " +
                 "trick) so the panel surface lays out at full inspector width, then applies a positive " +
                 "left padding equal to (Unity-default-left-margin minus this value), clamped at 0. " +
                 "0 = visually identical to before this knob existed (~18 px gutter). >=18 = flush " +
                 "with inspector left edge.")]
        [Range(0f, 20f)]
        [FormerlySerializedAs("InspectorHorizontalExtension")]
        public float InspectorLeftExtension = 16f;

        [Tooltip("Pixels to extend the themed inspector body outward past Unity's default RIGHT " +
                 "inspector margin. CustomEditor-only. EditorWindow paint paths are unaffected. " +
                 "Same mechanism as InspectorLeftExtension but on the right side. Unity's default " +
                 "right inspector margin is small (~4 px), so this knob saturates quickly. " +
                 "0 = visually identical to before this knob existed. >=4 = flush with inspector " +
                 "right edge / scrollbar gutter.")]
        [Range(0f, 20f)]
        public float InspectorRightExtension = 0f;

        [Header("System: Pixel Alignment")]
        [Tooltip("How rounded chrome and 1px edges are snapped to whole device pixels. Each mode falls " +
                 "back to the next when it cannot produce a trustworthy result.\n" +
                 "Custom Scaling: snaps in the view's own window space, and falls back to Guard.\n" +
                 "Guard: snaps through screen space and keeps the unsnapped rect whenever the result " +
                 "lands further away than a snap could. That round trip misbehaves on a desktop whose " +
                 "monitors use different scale factors.\n" +
                 "None: no snapping.")]
        public PixelAlignMode PixelAlignMode = PixelAlignMode.CustomScaling;





        [Header("Panel Surface")]
        [Tooltip("Outermost panel surface behind all themed chrome. Painted full-width as the inspector backdrop.")]
        public Color PanelSurface = new Color(0.078431375f, 0.078431375f, 0.078431375f, 1f);

        [Tooltip("Pixels the panel surface overflows the inspector on the LEFT.")]
        [Range(0f, 30f)]
        [FormerlySerializedAs("PanelSurfaceHorizontalExpand")]
        public float PanelSurfaceLeftExpand = 20f;

        [Tooltip("Pixels the panel surface overflows the inspector on the RIGHT.")]
        [Range(0f, 30f)]
        public float PanelSurfaceRightExpand = 5f;

        [Tooltip("Pixels the panel surface overflows above the inspector content (UP).")]
        [Range(0f, 30f)]
        [FormerlySerializedAs("PanelSurfaceVerticalExpand")]
        public float PanelSurfaceTopExpand = 4f;

        [Tooltip("Pixels the panel surface overflows below the inspector content (DOWN).")]
        [Range(0f, 30f)]
        public float PanelSurfaceBottomExpand = 7f;

        [Tooltip("In-flow vertical breathing room ABOVE the first content row, painted in PanelSurface color (inside the panel rect).")]
        [Range(0f, 24f)]
        public float PanelSurfaceTopPadding    = 0f;

        [Tooltip("In-flow vertical breathing room BELOW the last content row, painted in PanelSurface color (inside the panel rect).")]
        [Range(0f, 24f)]
        public float PanelSurfaceBottomPadding = 0f;





        [Header("Window Header: Chrome")]
        [Tooltip("Hairline rule color drawn beneath the window title.")]
        public Color WindowHeaderHairlineColor = new Color(0.73f, 0.6342623f, 0.38295084f, 1f);

        [Tooltip("Thickness of the hairline below the WindowHeader.")]
        [Range(1f, 4f)]
        public float WindowHeaderHairlineHeight = 1f;

        [Tooltip("Render WindowHeader title text in bold.")]
        public bool WindowHeaderBold            = true;

        [Header("Window Header: Text")]
        [Tooltip("Title font size for the top-level WindowHeader.")]
        [Range(12, 32)]
        public int WindowHeaderFontSize = 24;

        [Tooltip("Subtitle font size for the WindowHeader.")]
        [Range(6, 20)]
        public int WindowHeaderSubtitleFontSize = 11;

        [Header("Window Header: Outer Spacing")]
        [Tooltip("Outer space to the LEFT of the WindowHeader (label + hairline).")]
        [Range(0f, 40f)]
        public float WindowHeaderLeftSpacing    = 0f;

        [Tooltip("Outer space to the RIGHT of the WindowHeader.")]
        [Range(0f, 40f)]
        public float WindowHeaderRightSpacing   = 0f;

        [Tooltip("Vertical space above the WindowHeader.")]
        [Range(0f, 30f)]
        public float WindowHeaderTopSpacing     = 0f;

        [Tooltip("Vertical space below the WindowHeader (after the hairline).")]
        [Range(0f, 30f)]
        public float WindowHeaderBottomSpacing  = 0f;

        [Header("Window Header: Standalone Host")]
        [Tooltip("Extra vertical pad on the subtitle row when hosted outside a CustomEditor inspector. " +
            "Negatives claw back IMGUI's singleLineHeight floor, which reserves ~18 px even when the wrapped subtitle is shorter.")]
        [Range(-18f, 30f)]
        [FormerlySerializedAs("WindowHeaderSubtitleVerticalPad")]
        public float WindowHeaderStandaloneSubtitleVerticalPad = 0f;

        [Header("Window Header: Inspector Host")]
        [Tooltip("Extra vertical pad on the subtitle row when hosted in a CustomEditor inspector.")]
        [Range(-18f, 30f)]
        public float WindowHeaderInspectorSubtitleVerticalPad = 0f;

        [Header("Window Header: Error")]
        [Tooltip("WindowHeader title color when the window reports a validation error.")]
        public Color WindowHeaderErrorText          = new Color(0.95f, 0.45f, 0.45f, 1f);

        [Tooltip("WindowHeader subtitle color when the window reports a validation error.")]
        public Color WindowHeaderErrorSubtitleText  = new Color(0.78f, 0.45f, 0.45f, 1f);

        [Tooltip("WindowHeader hairline color when the window reports a validation error.")]
        public Color WindowHeaderErrorHairlineColor = new Color(0.65f, 0.30f, 0.30f, 1f);

        [Header("Window Header: Warning")]
        [Tooltip("WindowHeader title color when the window reports a validation warning.")]
        public Color WindowHeaderWarningText          = new Color(0.95f, 0.78f, 0.40f, 1f);
        [Tooltip("WindowHeader subtitle color when the window reports a validation warning.")]
        public Color WindowHeaderWarningSubtitleText  = new Color(0.80f, 0.66f, 0.34f, 1f);

        [Tooltip("WindowHeader hairline color when the window reports a validation warning.")]
        public Color WindowHeaderWarningHairlineColor = new Color(0.70f, 0.55f, 0.25f, 1f);





        [Header("Title: Shared: Default Text")]
        [Tooltip("Default title text color shared by top-level and nested Titles.")]
        public Color TitleText = new Color(0.8156863f, 0.7529412f, 0.5647059f, 1f);

        [Tooltip("Default subtitle text color shared by top-level and nested Titles.")]
        public Color TitleSubtitleText = new Color(0.5411765f, 0.52156866f, 0.49803922f, 1f);

        [Header("Title: Shared: Foldable Arrow")]
        [Tooltip("Arrow color shared by top-level and nested foldable Titles.")]
        public Color TitleFoldoutArrowColor = new Color(0.7529412f, 0.6039216f, 0.36078432f, 1f);

        [Tooltip("Arrow glyph font size shared by top-level and nested foldable Titles.")]
        [Range(8, 16)]
        public int TitleFoldoutArrowFontSize   = 10;

        [Tooltip("Width reserved for the arrow shared by top-level and nested foldable Titles.")]
        [Range(8f, 24f)]
        public float TitleFoldoutArrowWidth    = 14f;

        [Tooltip("Space before the arrow shared by top-level and nested foldable Titles.")]
        [Range(0f, 20f)]
        public float TitleFoldoutArrowLeftSpacing = 2f;

        [Tooltip("Gap between the arrow and label shared by top-level and nested foldable Titles.")]
        [Range(0f, 20f)]
        public float TitleFoldoutArrowLabelGap = 2f;





        [Header("Title: Top-level: Chrome")]
        [Tooltip("Hairline rule color drawn beneath the title.")]
        public Color TitleHairlineColor = new Color(0.47843137f, 0.41568628f, 0.2509804f, 1f);

        [Tooltip("Thickness of the hairline below a top-level Title.")]
        [Range(1f, 4f)]
        public float TitleHairlineHeight        = 1f;

        [Tooltip("How the top-level Title's hairline responds to header L/R spacing. Shorten = line anchors at parent_left, trims by R. FullWidth = line spans parent edge-to-edge, ignores L/R.")]
        public TitleHairlineMode TitleHairlineMode = TitleHairlineMode.FullWidth;

        [Tooltip("Render top-level Title text in bold.")]
        public bool TitleBold                   = true;

        [Header("Title: Top-level: Text")]
        [Tooltip("Title text font size for a top-level Title (not inside another group).")]
        [Range(10, 30)]
        public int TitleFontSize                = 12;

        [Tooltip("Subtitle text font size for a top-level Title.")]
        [Range(6, 20)]
        [FormerlySerializedAs("SubtitleFontSize")]
        public int TitleSubtitleFontSize        = 8;

        [Header("Title: Top-level: Header Spacing")]
        [Tooltip("Header LEFT spacing for a top-level Title (label inset from parent_left). Hairline behavior depends on TitleHairlineMode.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("TitleLeftSpacing")]
        public float TitleHeaderLeftSpacing = 3f;

        [Tooltip("Header RIGHT spacing for a top-level Title (label inset from parent_right). Hairline behavior depends on TitleHairlineMode.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("TitleRightSpacing")]
        public float TitleHeaderRightSpacing    = 0f;

        [Tooltip("Header TOP spacing for a top-level Title (vertical space above the label).")]
        [Range(0f, 20f)]
        [FormerlySerializedAs("TitleTopSpacing")]
        public float TitleHeaderTopSpacing      = 4f;

        [Tooltip("Header BOTTOM spacing for a top-level Title (vertical space below the hairline, before any content).")]
        [Range(0f, 20f)]
        [FormerlySerializedAs("TitleBottomSpacing")]
        public float TitleHeaderBottomSpacing   = 0f;

        [Header("Title: Top-level: Content Spacing (non-foldable)")]
        [Tooltip("Content LEFT inset for content rendered inside a top-level non-foldable Title's body callback. Indents body rows from parent_left. Only meaningful for body-taking Title overloads.")]
        [Range(0f, 40f)]
        public float TitleContentLeftSpacing    = 0f;

        [Tooltip("Content RIGHT inset for content rendered inside a top-level non-foldable Title's body callback. Indents body rows from parent_right. Only meaningful for body-taking Title overloads.")]
        [Range(0f, 40f)]
        public float TitleContentRightSpacing   = 0f;

        [Tooltip("Content TOP spacing between a top-level non-foldable Title's hairline and the first body row. Only meaningful for body-taking Title overloads.")]
        [Range(0f, 30f)]
        public float TitleContentTopSpacing     = 0f;

        [Tooltip("Content BOTTOM spacing below a top-level non-foldable Title's body, before the next sibling. Only meaningful for body-taking Title overloads.")]
        [Range(0f, 30f)]
        public float TitleContentBottomSpacing  = 0f;

        [Header("Title: Top-level: Content Spacing (foldable)")]
        [Tooltip("Content LEFT inset for content rendered inside a top-level foldable Title's body callback. Body renders only when expanded.")]
        [Range(0f, 40f)]
        public float TitleFoldableContentLeftSpacing    = 0f;

        [Tooltip("Content RIGHT inset for content rendered inside a top-level foldable Title's body callback. Body renders only when expanded.")]
        [Range(0f, 40f)]
        public float TitleFoldableContentRightSpacing   = 0f;

        [Tooltip("Content TOP spacing between a top-level foldable Title's hairline and the first body row. Body renders only when expanded.")]
        [Range(0f, 30f)]
        public float TitleFoldableContentTopSpacing     = 0f;

        [Tooltip("Content BOTTOM spacing below a top-level foldable Title's body, before the next sibling. Body renders only when expanded.")]
        [Range(0f, 30f)]
        public float TitleFoldableContentBottomSpacing  = 0f;





        [Header("Title: Nested: Chrome")]
        [Tooltip("Hairline rule color drawn beneath a nested title.")]
        public Color NestedTitleHairlineColor = new Color(0.47843137f, 0.41568628f, 0.2509804f, 1f);

        [Tooltip("Thickness of the hairline below a nested Title.")]
        [Range(1f, 4f)]
        public float NestedTitleHairlineHeight  = 1f;

        [Tooltip("How the nested Title's hairline responds to header L/R spacing. Shorten = line anchors at parent_left, trims by R. FullWidth = line spans parent edge-to-edge, ignores L/R.")]
        public TitleHairlineMode NestedTitleHairlineMode = TitleHairlineMode.Shorten;

        [Tooltip("Render nested Title text in bold.")]
        public bool NestedTitleBold             = true;

        [Header("Title: Nested: Text")]
        [Tooltip("Title text font size for a nested Title (inside a section or another title).")]
        [Range(8, 24)]
        public int NestedTitleFontSize = 11;

        [Tooltip("Subtitle text font size for a nested Title.")]
        [Range(6, 18)]
        [FormerlySerializedAs("NestedSubtitleFontSize")]
        public int NestedTitleSubtitleFontSize  = 9;

        [Header("Title: Nested: Header Spacing")]
        [Tooltip("Header LEFT spacing for a nested Title (label inset from parent_left). Hairline behavior depends on NestedTitleHairlineMode.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("NestedTitleLeftSpacing")]
        public float NestedTitleHeaderLeftSpacing = 6f;

        [Tooltip("Header RIGHT spacing for a nested Title (label inset from parent_right). Hairline behavior depends on NestedTitleHairlineMode.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("NestedTitleRightSpacing")]
        public float NestedTitleHeaderRightSpacing = 0f;

        [Tooltip("Header TOP spacing for a nested Title (vertical space above the label).")]
        [Range(0f, 15f)]
        [FormerlySerializedAs("NestedTitleTopSpacing")]
        public float NestedTitleHeaderTopSpacing = 2.5f;

        [Tooltip("Header BOTTOM spacing for a nested Title (vertical space below the hairline, before any content).")]
        [Range(0f, 15f)]
        [FormerlySerializedAs("NestedTitleBottomSpacing")]
        public float NestedTitleHeaderBottomSpacing = 2.5f;

        [Header("Title: Nested: Content Spacing (non-foldable)")]
        [Tooltip("Content LEFT inset for content rendered inside a nested non-foldable Title's body callback. Only meaningful for body-taking Title overloads.")]
        [Range(0f, 40f)]
        public float NestedTitleContentLeftSpacing = 10f;

        [Tooltip("Content RIGHT inset for content rendered inside a nested non-foldable Title's body callback. Only meaningful for body-taking Title overloads.")]
        [Range(0f, 40f)]
        public float NestedTitleContentRightSpacing  = 0f;

        [Tooltip("Content TOP spacing between a nested non-foldable Title's hairline and the first body row. Only meaningful for body-taking Title overloads.")]
        [Range(0f, 20f)]
        public float NestedTitleContentTopSpacing    = 0f;

        [Tooltip("Content BOTTOM spacing below a nested non-foldable Title's body, before the next sibling. Only meaningful for body-taking Title overloads.")]
        [Range(0f, 20f)]
        public float NestedTitleContentBottomSpacing = 0f;

        [Header("Title: Nested: Content Spacing (foldable)")]
        [Tooltip("Content LEFT inset for content rendered inside a nested foldable Title's body callback. Body renders only when expanded.")]
        [Range(0f, 40f)]
        public float NestedTitleFoldableContentLeftSpacing = 15f;

        [Tooltip("Content RIGHT inset for content rendered inside a nested foldable Title's body callback. Body renders only when expanded.")]
        [Range(0f, 40f)]
        public float NestedTitleFoldableContentRightSpacing  = 0f;

        [Tooltip("Content TOP spacing between a nested foldable Title's hairline and the first body row. Body renders only when expanded.")]
        [Range(0f, 20f)]
        public float NestedTitleFoldableContentTopSpacing    = 0f;

        [Tooltip("Content BOTTOM spacing below a nested foldable Title's body, before the next sibling. Body renders only when expanded.")]
        [Range(0f, 20f)]
        public float NestedTitleFoldableContentBottomSpacing = 0f;





        [Header("Title: State Overrides: Error")]
        [Tooltip("Title label color when the title's owning group reports a validation error. Shared by top-level and nested Title.")]
        public Color TitleErrorText             = new Color(0.95f, 0.45f, 0.45f, 1f);

        [Tooltip("Title subtitle color when the title's owning group reports a validation error. Shared by top-level and nested Title.")]
        public Color TitleErrorSubtitleText     = new Color(0.78f, 0.45f, 0.45f, 1f);

        [Tooltip("Hairline color below a title when its owning group reports a validation error. Shared by top-level and nested Title.")]
        public Color TitleErrorHairlineColor    = new Color(0.65f, 0.30f, 0.30f, 1f);





        [Header("Title: State Overrides: Warning")]
        [Tooltip("Title label color when the title's owning group reports a validation warning. Shared by top-level and nested Title.")]
        public Color TitleWarningText             = new Color(0.95f, 0.78f, 0.40f, 1f);

        [Tooltip("Title subtitle color when the title's owning group reports a validation warning. Shared by top-level and nested Title.")]
        public Color TitleWarningSubtitleText     = new Color(0.80f, 0.66f, 0.34f, 1f);

        [Tooltip("Hairline color below a title when its owning group reports a validation warning. Shared by top-level and nested Title.")]
        public Color TitleWarningHairlineColor    = new Color(0.70f, 0.55f, 0.25f, 1f);





        [Header("Section: Shared: Surface and Shape")]
        [Tooltip("Lighter body fill inside a foldable section card.")]
        [FormerlySerializedAs("SectionBg")]
        public Color SectionBackground = new Color(0.15686275f, 0.15294118f, 0.14901961f, 1f);

        [Tooltip("Rim color around a foldable section card when outlined.")]
        public Color SectionBorder = new Color(0.22745098f, 0.21960784f, 0.21176471f, 1f);

        [Tooltip("Darker band behind a section header row.")]
        [FormerlySerializedAs("SectionHeaderBg")]
        public Color SectionHeaderBackground = new Color(0.11764706f, 0.11372549f, 0.10980392f, 1f);

        [Tooltip("Color of the foldout arrow glyph in section headers.")]
        public Color SectionArrowColor = new Color(0.75294125f, 0.6039216f, 0.36078432f, 1f);

        [Tooltip("Corner radius of a foldable section card. Shared across top-level and nested.")]
        [Range(0f, 20f)]
        public float SectionRadius              = 5f;





        [Header("Section: Top-level: Chrome")]
        [Tooltip("Border thickness of a top-level section card.")]
        [Range(1f, 4f)]
        public float SectionBorderThickness = 1.5f;

        [Tooltip("When true, draws a horizontal border strip beneath the header band of a top-level section so the dark band is rimmed on its bottom edge as well as its sides. Only paints when the section is expanded (or has a folded gutter).")]
        public bool SectionHeaderSeparator      = true;

        [Header("Section: Top-level: Header")]
        [Tooltip("Header band height for a top-level section.")]
        [Range(16f, 48f)]
        public float SectionHeaderHeight = 22f;

        [Tooltip("Header label font size for a top-level section.")]
        [Range(8, 24)]
        public int SectionHeaderFontSize        = 12;

        [Header("Section: Top-level: Outer Spacing")]
        [Tooltip("Outer space to the LEFT of the section card, between the parent group's content column and this card.")]
        [Range(0f, 40f)]
        public float SectionLeftSpacing          = 0f;

        [Tooltip("Outer space to the RIGHT of the section card, between the card's right edge and the parent group's right edge.")]
        [Range(0f, 40f)]
        public float SectionRightSpacing         = 0f;

        [Tooltip("Vertical space above a top-level section card.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("SectionSpacing")]
        public float SectionTopSpacing = 2.5f;

        [Tooltip("Vertical space below a top-level section card.")]
        [Range(0f, 40f)]
        public float SectionBottomSpacing = 2.5f;

        [Header("Section: Top-level: Header Padding")]
        [Tooltip("Horizontal inset between the left edge of the card and the start of the header label / arrow.")]
        [Range(0f, 40f)]
        public float SectionHeaderLeftSpacing    = 6f;

        [Tooltip("Horizontal inset between the right edge of the card and any right-pinned header content.")]
        [Range(0f, 40f)]
        public float SectionHeaderRightSpacing = 3f;

        [Header("Section: Top-level: Content Padding")]
        [Tooltip("Horizontal inset between the left edge of the card and the body content column.")]
        [Range(0f, 40f)]
        public float SectionContentLeftSpacing   = 6f;

        [Tooltip("Horizontal inset between the body content column and the right edge of the card.")]
        [Range(0f, 40f)]
        public float SectionContentRightSpacing  = 6f;

        [Tooltip("Extra vertical space between a top-level section's header band and the first row of body content.")]
        [Range(0f, 30f)]
        public float SectionContentTopSpacing    = 4f;

        [Tooltip("Extra vertical space between a top-level section's last body row and the card's bottom edge.")]
        [Range(0f, 30f)]
        public float SectionContentBottomSpacing = 4f;

        [Header("Section: Top-level: Gutter")]
        [Tooltip("When true, collapsed top-level sections reveal a lighter gutter strip below the header band.")]
        public bool SectionGutterEnabled         = true;

        [Tooltip("Height of the folded gutter strip for a top-level section.")]
        [Range(0f, 20f)]
        public float SectionGutterHeight         = 4f;





        [Header("Section: Nested: Chrome")]
        [Tooltip("Border thickness of a nested section card.")]
        [Range(1f, 4f)]
        public float NestedSectionBorderThickness = 1f;

        [Tooltip("When true, draws a horizontal border strip beneath the header band of a nested section.")]
        public bool NestedSectionHeaderSeparator  = true;

        [Header("Section: Nested: Header")]
        [Tooltip("Header band height for a nested section.")]
        [Range(12f, 40f)]
        public float NestedSectionHeaderHeight    = 22f;

        [Tooltip("Header label font size for a nested section.")]
        [Range(8, 20)]
        public int NestedSectionHeaderFontSize = 12;

        [Header("Section: Nested: Outer Spacing")]
        [Tooltip("Outer space to the LEFT of a nested section card, between the parent group's content column and this card.")]
        [Range(0f, 40f)]
        public float NestedSectionLeftSpacing = 4f;

        [Tooltip("Outer space to the RIGHT of a nested section card, between the card's right edge and the parent group's right edge.")]
        [Range(0f, 40f)]
        public float NestedSectionRightSpacing        = 0f;

        [Tooltip("Vertical space above a nested section card.")]
        [Range(0f, 30f)]
        [FormerlySerializedAs("NestedSectionSpacing")]
        public float NestedSectionTopSpacing = 2.5f;

        [Tooltip("Vertical space below a nested section card.")]
        [Range(0f, 30f)]
        public float NestedSectionBottomSpacing = 2.5f;

        [Header("Section: Nested: Header Padding")]
        [Tooltip("Horizontal inset between the left edge of the nested card and the start of the header label / arrow.")]
        [Range(0f, 40f)]
        public float NestedSectionHeaderLeftSpacing = 14f;

        [Tooltip("Horizontal inset between the right edge of the nested card and any right-pinned header content.")]
        [Range(0f, 40f)]
        public float NestedSectionHeaderRightSpacing = 6f;

        [Header("Section: Nested: Content Padding")]
        [Tooltip("Horizontal inset between the left edge of the nested card and the body content column.")]
        [Range(0f, 40f)]
        public float NestedSectionContentLeftSpacing = 6f;

        [Tooltip("Horizontal inset between the body content column and the right edge of the nested card.")]
        [Range(0f, 40f)]
        public float NestedSectionContentRightSpacing = 6f;

        [Tooltip("Extra vertical space between a nested section's header band and the first row of body content.")]
        [Range(0f, 20f)]
        public float NestedSectionContentTopSpacing = 4f;

        [Tooltip("Extra vertical space between a nested section's last body row and the card's bottom edge.")]
        [Range(0f, 20f)]
        public float NestedSectionContentBottomSpacing = 4f;

        [Header("Section: Nested: Gutter")]
        [Tooltip("When true, collapsed nested sections reveal a lighter gutter strip below the header band.")]
        public bool NestedSectionGutterEnabled        = true;

        [Tooltip("Height of the folded gutter strip for a nested section.")]
        [Range(0f, 15f)]
        public float NestedSectionGutterHeight        = 4f;

        [Header("Section: Nested: Indent")]
        [Tooltip("Left-edge indent applied to a nested Section relative to its parent group's content column.")]
        [Range(0f, 40f)]
        public float NestedSectionIndent              = 12f;






        [Header("Section: State Overrides: Error")]
        [Tooltip("Body fill of a section card whose contents report a validation error. Subtle red tint by default.")]
        public Color SectionErrorBodyBackground   = new Color(0.21f, 0.13f, 0.13f, 1f);

        [Tooltip("Header band fill of a section card whose contents report a validation error. More pronounced red than the body.")]
        public Color SectionErrorHeaderBackground = new Color(0.27f, 0.10f, 0.10f, 1f);

        [Tooltip("Border rim around a section card whose contents report a validation error.")]
        public Color SectionErrorBorder           = new Color(0.65f, 0.30f, 0.30f, 1f);

        [Tooltip("Header label color when the section reports a validation error.")]
        public Color SectionErrorText             = new Color(0.95f, 0.45f, 0.45f, 1f);





        [Header("Section: State Overrides: Warning")]
        [Tooltip("Body fill of a section card whose contents report a validation warning. Subtle amber tint by default.")]
        public Color SectionWarningBodyBackground   = new Color(0.20f, 0.16f, 0.10f, 1f);

        [Tooltip("Header band fill of a section card whose contents report a validation warning. More pronounced amber than the body.")]
        public Color SectionWarningHeaderBackground = new Color(0.27f, 0.20f, 0.08f, 1f);

        [Tooltip("Border rim around a section card whose contents report a validation warning.")]
        public Color SectionWarningBorder           = new Color(0.70f, 0.55f, 0.25f, 1f);

        [Tooltip("Header label color when the section reports a validation warning.")]
        public Color SectionWarningText             = new Color(0.95f, 0.78f, 0.40f, 1f);










        [Header("Option Toggle Button")]
        [Tooltip("Font size for the label inside an option toggle button cell. Combines with PickerOption's existing padding / chrome tokens.")]
        [Range(8, 22)]
        public int OptionToggleButtonLabelFontSize = 11;










        [Header("Gutter Picker")]
        [Tooltip("Background fill behind the gutter picker chrome. Defaults to a translucent black so the picker reads as a darker card layered on a warmer surrounding chrome.")]
        public Color GutterPickerBackground = new Color(0.19607845f, 0.16470589f, 0.11764707f, 1f);

        [Tooltip("Border color around the gutter picker chrome. Transparent by default. Set non-zero alpha to draw a hairline outline.")]
        public Color GutterPickerBorder = new Color(0.37254903f, 0.32941177f, 0.22352943f, 1f);

        [Tooltip("Label text color inside the gutter picker chrome.")]
        public Color GutterPickerLabel = new Color(0.7960785f, 0.73333335f, 0.54901963f, 1f);

        [Tooltip("Chevron arrow glyph color inside the gutter picker chrome.")]
        public Color GutterPickerArrow = new Color(0.75294125f, 0.6039216f, 0.36078432f, 1f);

        [Tooltip("Corner radius of the gutter picker's rounded-rect chrome.")]
        [Range(0, 12)]
        public int GutterPickerCornerRadius = 0;

        [Tooltip("Border thickness of the gutter picker chrome. 0 disables the border.")]
        [Range(0f, 4f)]
        public float GutterPickerBorderThickness = 2f;

        [Tooltip("Font size of the gutter picker's label. Bump it up if the picker reads too small.")]
        [Range(8, 18)]
        public int GutterPickerLabelFontSize     = 11;

        [Tooltip("Font size of the gutter picker's trailing chevron.")]
        [Range(6, 16)]
        public int GutterPickerArrowFontSize     = 8;

        [Tooltip("Gutter picker height as a multiple of one line. The Show In / Add To pickers use this.")]
        [Range(1f, 3f)]
        public float GutterPickerHeightScale = 1.25f;






        [Tooltip("Background of a gutter picker whose current choice leaves something as it is, such as Keep. Zero alpha falls back to Gutter Picker Background.")]
        public Color GutterPickerInertBackground = new Color(0.14509805f, 0.12725098f, 0.10048039f, 1f);

        [Tooltip("Border of a gutter picker whose current choice leaves something as it is. Zero alpha falls back to Gutter Picker Border.")]
        public Color GutterPickerInertBorder = new Color(0.2784314f, 0.25481272f, 0.19281374f, 1f);

        [Tooltip("Label of a gutter picker whose current choice leaves something as it is. Zero alpha falls back to Gutter Picker Label.")]
        public Color GutterPickerInertLabel = new Color(0.6f, 0.56438303f, 0.46050003f, 1f);

        [Tooltip("Chevron of a gutter picker whose current choice leaves something as it is. Zero alpha falls back to Gutter Picker Arrow.")]
        public Color GutterPickerInertArrow = new Color(0.7529412f, 0.6039216f, 0.36078432f, 1f);

        [Tooltip("Background of a gutter picker whose current choice leaves the slot empty, such as None. Zero alpha falls back to Gutter Picker Background.")]
        public Color GutterPickerEmptyBackground = new Color(0.19607843f, 0.18039216f, 0.15686275f, 1f);

        [Tooltip("Border of a gutter picker whose current choice leaves the slot empty. Zero alpha falls back to Gutter Picker Border.")]
        public Color GutterPickerEmptyBorder = new Color(0.37254903f, 0.3509804f, 0.29803923f, 1f);

        [Tooltip("Label of a gutter picker whose current choice leaves the slot empty. Zero alpha falls back to Gutter Picker Label.")]
        public Color GutterPickerEmptyLabel = new Color(0.79607844f, 0.76474077f, 0.6726863f, 1f);

        [Tooltip("Chevron of a gutter picker whose current choice leaves the slot empty. Zero alpha falls back to Gutter Picker Arrow.")]
        public Color GutterPickerEmptyArrow = new Color(0.7529412f, 0.6039216f, 0.36078432f, 1f);

        [Tooltip("Background of a gutter picker that cannot be changed. Zero alpha falls back to Gutter Picker Background.")]
        public Color GutterPickerDisabledBackground = new Color(0f, 0f, 0f, 0f);

        [Tooltip("Border of a gutter picker that cannot be changed. Zero alpha falls back to Gutter Picker Border.")]
        public Color GutterPickerDisabledBorder = new Color(0f, 0f, 0f, 0f);

        [Tooltip("Label of a gutter picker that cannot be changed. Zero alpha falls back to Disabled Text.")]
        public Color GutterPickerDisabledLabel = new Color(0f, 0f, 0f, 0f);

        [Tooltip("Chevron of a gutter picker that cannot be changed. Zero alpha falls back to Disabled Text.")]
        public Color GutterPickerDisabledArrow = new Color(0f, 0f, 0f, 0f);

        [Tooltip("Row height of the popup dropdown window (RigSetupTextDropdown, the Show In / tool menus).")]
        [Range(16f, 40f)]
        public float DropdownRowHeight           = 22f;

        [Tooltip("Label / glyph font size in the popup dropdown window.")]
        [Range(8, 18)]
        public int DropdownFontSize              = 12;

        [Tooltip("Maximum height of the popup dropdown window before it scrolls.")]
        [Range(120f, 800f)]
        public float DropdownMaxHeight           = 420f;

        [FormerlySerializedAs("DropdownCenterSingleItem")]
        [Tooltip("Doubles the interactive row height when a flat dropdown contains exactly one item. Does not affect multi-item menus or submenu columns.")]
        public bool DropdownDoubleSingleItemRow = true;

        [FormerlySerializedAs("DropdownFrameSingleItemWithSeparators")]
        [FormerlySerializedAs("DropdownAddSingleItemSeparatorRow")]
        [Tooltip("Replaces bottom padding with an 8px separator band on every dropdown column, including single-item menus and submenu columns.")]
        public bool DropdownAddBottomSeparator = true;





        [Header("Headless Box: Shared")]
        [Tooltip("Body fill color of a headless box.")]
        public Color HeadlessBoxBackground = new Color(0.18f, 0.17608696f, 0.17217392f, 1f);

        [Tooltip("Border rim around a headless box when outlined.")]
        public Color HeadlessBoxBorder = new Color(0.22745098f, 0.21960784f, 0.21176471f, 1f);

        [Tooltip("Body fill of a 'callout' headless box (the baker's Generate boxes). Darker than the normal box so it reads as a distinct affordance.")]
        public Color CalloutBoxBackground       = new Color(0.105f, 0.105f, 0.105f, 1f);

        [Tooltip("Border rim of a 'callout' headless box. A muted gold, distinct from the gray box rim but not as loud as a warning.")]
        public Color CalloutBoxBorder           = new Color(0.42f, 0.37f, 0.22f, 1f);

        [Tooltip("Corner radius of a headless box card. Shared across top-level and nested.")]
        [Range(0f, 20f)]
        public float HeadlessBoxRadius = 4f;

        [Tooltip("Border thickness of a headless box card. Shared across top-level and nested.")]
        [Range(1f, 4f)]
        public float HeadlessBoxBorderThickness = 1.05f;





        [Header("Headless Box: Top-level: Outer Spacing")]
        [Tooltip("Outer space to the LEFT of the headless box, between the parent group's content column and this box.")]
        [Range(0f, 40f)]
        public float HeadlessBoxLeftSpacing          = 0f;

        [Tooltip("Outer space to the RIGHT of the headless box, between the box's right edge and the parent group's right edge.")]
        [Range(0f, 40f)]
        public float HeadlessBoxRightSpacing         = 0f;

        [Tooltip("Vertical space above a top-level headless box.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("HeadlessBoxSpacing")]
        public float HeadlessBoxTopSpacing = 2.5f;

        [Tooltip("Vertical space below a top-level headless box.")]
        [Range(0f, 40f)]
        public float HeadlessBoxBottomSpacing = 2.5f;

        [Header("Headless Box: Top-level: Content Padding")]
        [Tooltip("Horizontal inset between the left edge of the card and the body content column.")]
        [Range(0f, 40f)]
        public float HeadlessBoxContentLeftSpacing = 6f;

        [Tooltip("Horizontal inset between the body content column and the right edge of the card.")]
        [Range(0f, 40f)]
        public float HeadlessBoxContentRightSpacing = 6f;

        [Tooltip("Vertical inset between the top edge of the card and the first row of body content.")]
        [Range(0f, 30f)]
        public float HeadlessBoxContentTopSpacing    = 5f;

        [Tooltip("Vertical inset between the last body row and the bottom edge of the card.")]
        [Range(0f, 30f)]
        public float HeadlessBoxContentBottomSpacing = 5f;





        [Header("Headless Box: Nested: Outer Spacing")]
        [Tooltip("Outer space to the LEFT of a nested headless box, between the parent group's content column and this box.")]
        [Range(0f, 30f)]
        public float NestedHeadlessBoxLeftSpacing          = 0f;

        [Tooltip("Outer space to the RIGHT of a nested headless box, between the box's right edge and the parent group's right edge.")]
        [Range(0f, 30f)]
        public float NestedHeadlessBoxRightSpacing         = 0f;

        [Tooltip("Vertical space above a nested headless box.")]
        [Range(0f, 30f)]
        [FormerlySerializedAs("NestedHeadlessBoxSpacing")]
        public float NestedHeadlessBoxTopSpacing = 2.5f;

        [Tooltip("Vertical space below a nested headless box.")]
        [Range(0f, 30f)]
        public float NestedHeadlessBoxBottomSpacing = 2.5f;

        [Header("Headless Box: Nested: Content Padding")]
        [Tooltip("Horizontal inset between the left edge of the nested card and the body content column.")]
        [Range(0f, 30f)]
        public float NestedHeadlessBoxContentLeftSpacing = 6f;

        [Tooltip("Horizontal inset between the body content column and the right edge of the nested card.")]
        [Range(0f, 30f)]
        public float NestedHeadlessBoxContentRightSpacing = 6f;

        [Tooltip("Vertical inset between the top edge of the nested card and the first row of body content.")]
        [Range(0f, 30f)]
        public float NestedHeadlessBoxContentTopSpacing = 5f;

        [Tooltip("Vertical inset between the last body row and the bottom edge of the nested card.")]
        [Range(0f, 30f)]
        public float NestedHeadlessBoxContentBottomSpacing = 5f;





        [Header("Headless Box: Error")]
        [Tooltip("Body fill of a headless box reporting a validation error. Subtle red tint by default.")]
        public Color HeadlessBoxErrorBackground = new Color(0.21f, 0.13f, 0.13f, 1f);

        [Tooltip("Border rim around a headless box reporting a validation error.")]
        public Color HeadlessBoxErrorBorder     = new Color(0.65f, 0.30f, 0.30f, 1f);





        [Header("Headless Box: Warning")]
        [Tooltip("Body fill of a headless box reporting a validation warning. Subtle amber tint by default.")]
        public Color HeadlessBoxWarningBackground = new Color(0.20f, 0.16f, 0.10f, 1f);

        [Tooltip("Border rim around a headless box reporting a validation warning.")]
        public Color HeadlessBoxWarningBorder     = new Color(0.70f, 0.55f, 0.25f, 1f);








        [Header("Content Card: Chrome")]
        [Tooltip("Body fill of the content card.")]
        [FormerlySerializedAs("DetectBarsBoxBackground")]
        public Color CardBackground    = new Color(0.11764706671237946f, 0.11372549831867218f, 0.1098039299249649f, 1f);

        [Tooltip("Border rim of the content card.")]
        [FormerlySerializedAs("DetectBarsBoxBorder")]
        public Color CardBorder        = new Color(0.4705882668495178f, 0.41568630933761597f, 0.250980406999588f, 1f);

        [Tooltip("Corner radius of the content card.")]
        [Range(0f, 20f)]
        [FormerlySerializedAs("DetectBarsBoxRadius")]
        public float CardRadius        = 5f;

        [Tooltip("Border thickness of the content card.")]
        [Range(1f, 4f)]
        [FormerlySerializedAs("DetectBarsBoxBorderThickness")]
        public float CardBorderThickness = 1f;

        [Header("Content Card: Outer Spacing")]
        [Tooltip("Vertical space above the content card.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("DetectBarsBoxOuterTop")]
        public float CardOuterTop      = 3f;

        [Tooltip("Vertical space below the content card.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("DetectBarsBoxOuterBottom")]
        public float CardOuterBottom   = 3f;

        [Tooltip("Outer space to the LEFT of the content card.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("DetectBarsBoxOuterLeft")]
        public float CardOuterLeft     = 8f;

        [Tooltip("Outer space to the RIGHT of the content card.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("DetectBarsBoxOuterRight")]
        public float CardOuterRight    = 8f;

        [Header("Content Card: Content Padding")]
        [Tooltip("Inner inset between the left edge of the card and its content.")]
        [Range(0f, 30f)]
        [FormerlySerializedAs("DetectBarsBoxContentLeft")]
        public float CardContentLeft   = 10f;

        [Tooltip("Inner inset between the content and the right edge of the card.")]
        [Range(0f, 30f)]
        [FormerlySerializedAs("DetectBarsBoxContentRight")]
        public float CardContentRight  = 10f;

        [Tooltip("Inner inset between the top edge of the card and its content.")]
        [Range(0f, 30f)]
        [FormerlySerializedAs("DetectBarsBoxContentTop")]
        public float CardContentTop    = 8f;

        [Tooltip("Inner inset between the content and the bottom edge of the card.")]
        [Range(0f, 30f)]
        [FormerlySerializedAs("DetectBarsBoxContentBottom")]
        public float CardContentBottom = 8f;





        [Header("Composite Foldout: Header")]
        [Tooltip("Default label color shared by every composite foldout implementation.")]
        public Color CompositeFoldoutLabelColor = new Color(0.80f, 0.80f, 0.80f, 1f);

        [Tooltip("Default label font size. 0 uses Unity's regular label size.")]
        [Range(0, 24)]
        public int CompositeFoldoutLabelFontSize = 0;

        [Tooltip("Default disclosure-arrow color shared by every composite foldout implementation.")]
        public Color CompositeFoldoutArrowColor = new Color(0.533f, 0.533f, 0.533f, 1f);

        [Tooltip("Default disclosure-arrow font size.")]
        [Range(8, 16)]
        public int CompositeFoldoutArrowFontSize = 10;

        [Tooltip("Width reserved for the composite foldout's disclosure-arrow glyph.")]
        [Range(4f, 24f)]
        public float CompositeFoldoutArrowWidth = 14f;

        [Tooltip("Space before the composite foldout's disclosure-arrow glyph.")]
        [Range(0f, 20f)]
        public float CompositeFoldoutArrowLeftSpacing = 0f;

        [Tooltip("Space between the composite foldout's disclosure arrow and label.")]
        [Range(0f, 20f)]
        public float CompositeFoldoutArrowLabelGap = 4f;

        [Header("Composite Foldout: Outer Spacing")]
        [Tooltip("Outer space to the LEFT of a composite foldout row (label + body).")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("FoldoutLeftSpacing")]
        public float CompositeFoldoutLeftSpacing = 5f;

        [Tooltip("Outer space to the RIGHT of a composite foldout row.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("FoldoutRightSpacing")]
        public float CompositeFoldoutRightSpacing = 5f;

        [Tooltip("Vertical space above a composite foldout row.")]
        [Range(0f, 20f)]
        [FormerlySerializedAs("FoldoutTopSpacing")]
        public float CompositeFoldoutTopSpacing = 2f;

        [Tooltip("Vertical space below a composite foldout header.")]
        [Range(0f, 20f)]
        [FormerlySerializedAs("FoldoutBottomSpacing")]
        public float CompositeFoldoutBottomSpacing = 2.19f;

        [Header("Composite Foldout: Body")]
        [Tooltip("Left-edge indent applied to the composite property's children when expanded.")]
        [Range(0f, 40f)]
        [FormerlySerializedAs("FoldoutBodyIndent")]
        public float CompositeFoldoutBodyIndent = 15f;

        [Header("Composite Foldout: State Overrides")]
        [Tooltip("Composite foldout label color when its owning group reports a validation error.")]
        [FormerlySerializedAs("FoldoutErrorText")]
        public Color CompositeFoldoutErrorText = new Color(0.95f, 0.45f, 0.45f, 1f);

        [Tooltip("Composite foldout arrow color when its owning group reports a validation error.")]
        [FormerlySerializedAs("FoldoutErrorArrowColor")]
        public Color CompositeFoldoutErrorArrowColor = new Color(0.95f, 0.45f, 0.45f, 1f);

        [Header("Composite Foldout: Warning")]
        [Tooltip("Composite foldout label color when its owning group reports a validation warning.")]
        [FormerlySerializedAs("FoldoutWarningText")]
        public Color CompositeFoldoutWarningText = new Color(0.95f, 0.78f, 0.40f, 1f);

        [Tooltip("Composite foldout arrow color when its owning group reports a validation warning.")]
        [FormerlySerializedAs("FoldoutWarningArrowColor")]
        public Color CompositeFoldoutWarningArrowColor = new Color(0.95f, 0.78f, 0.40f, 1f);

        /// <summary>Compatibility alias for <see cref="CompositeFoldoutLeftSpacing"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutLeftSpacing.")]
        public float FoldoutLeftSpacing { get => CompositeFoldoutLeftSpacing; set => CompositeFoldoutLeftSpacing = value; }
        /// <summary>Compatibility alias for <see cref="CompositeFoldoutRightSpacing"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutRightSpacing.")]
        public float FoldoutRightSpacing { get => CompositeFoldoutRightSpacing; set => CompositeFoldoutRightSpacing = value; }
        /// <summary>Compatibility alias for <see cref="CompositeFoldoutTopSpacing"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutTopSpacing.")]
        public float FoldoutTopSpacing { get => CompositeFoldoutTopSpacing; set => CompositeFoldoutTopSpacing = value; }
        /// <summary>Compatibility alias for <see cref="CompositeFoldoutBottomSpacing"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutBottomSpacing.")]
        public float FoldoutBottomSpacing { get => CompositeFoldoutBottomSpacing; set => CompositeFoldoutBottomSpacing = value; }
        /// <summary>Compatibility alias for <see cref="CompositeFoldoutBodyIndent"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutBodyIndent.")]
        public float FoldoutBodyIndent { get => CompositeFoldoutBodyIndent; set => CompositeFoldoutBodyIndent = value; }
        /// <summary>Compatibility alias for <see cref="CompositeFoldoutErrorText"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutErrorText.")]
        public Color FoldoutErrorText { get => CompositeFoldoutErrorText; set => CompositeFoldoutErrorText = value; }
        /// <summary>Compatibility alias for <see cref="CompositeFoldoutErrorArrowColor"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutErrorArrowColor.")]
        public Color FoldoutErrorArrowColor { get => CompositeFoldoutErrorArrowColor; set => CompositeFoldoutErrorArrowColor = value; }
        /// <summary>Compatibility alias for <see cref="CompositeFoldoutWarningText"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutWarningText.")]
        public Color FoldoutWarningText { get => CompositeFoldoutWarningText; set => CompositeFoldoutWarningText = value; }
        /// <summary>Compatibility alias for <see cref="CompositeFoldoutWarningArrowColor"/>.</summary>
        [System.Obsolete("Use CompositeFoldoutWarningArrowColor.")]
        public Color FoldoutWarningArrowColor { get => CompositeFoldoutWarningArrowColor; set => CompositeFoldoutWarningArrowColor = value; }





        [Header("Tier Indicators")]
        [Tooltip("Width of the left-edge tier indicator bar on a field row.")]
        [Range(1f, 10f)]
        public float TierBarWidth               = 3f;

        [Tooltip("Tier bar height as a fraction of the row height. 1 = full height.")]
        [Range(0.1f, 1f)]
        public float TierBarHeightPct           = 1f;

        [Tooltip("Gap between the tier bar and the label column.")]
        [Range(0f, 20f)]
        public float TierBarGap                 = 6f;

        [Header("Row Metrics")]
        [Tooltip("Vertical padding at top and bottom of a tiered row.")]
        [Range(0f, 10f)]
        public float RowVerticalPadding         = 2f;

        [Tooltip("Extra pixels added to single-line height for field control rects.")]
        [Range(0f, 10f)]
        [FormerlySerializedAs("FieldHeightPad")]
        public float FieldHeightPadding         = 2f;

        [Header("Foldout Arrow: Shared Geometry")]
        [Tooltip("Color of the disclosure arrow shared by foldable controls.")]
        public Color FoldoutArrowColor = new Color(0.75294125f, 0.6039216f, 0.36078432f, 1f);

        [Tooltip("Width reserved for the shared disclosure arrow glyph.")]
        [Range(8f, 24f)]
        public float FoldoutArrowWidth          = 14f;

        [Tooltip("Font size of the foldout arrow glyph.")]
        [Range(8, 16)]
        public int ArrowFontSize                = 10;





        [Header("Field: Colors")]
        [Tooltip("Dark fill inside themed input fields.")]
        [FormerlySerializedAs("FieldBg")]
        public Color FieldBackground = new Color(0.11764707f, 0.1137255f, 0.10980393f, 1f);

        [Tooltip("Border rim around themed input fields.")]
        public Color FieldBorder = new Color(0.09411766f, 0.10196079f, 0.09411766f, 1f);

        [Tooltip("Border rim around a themed input field holding a value the tool cannot use. Matches the red a section card shows for an error.")]
        public Color FieldErrorBorder           = new Color(0.65f, 0.30f, 0.30f, 1f);

        [Tooltip("Label color for a Field row (the left column text).")]
        public Color FieldLabelColor = new Color(0.9019608f, 0.9019608f, 0.9019608f, 1f);

        [Tooltip("Value text color inside a themed input field.")]
        public Color FieldTextColor = new Color(0.6627451f, 0.6039216f, 0.44705886f, 1f);

        [Tooltip("Inner shadow color of themed field chrome. Single color painted as a symmetric top + bottom gradient.")]
        public Color FieldInsetShadowColor      = new Color(0f, 0f, 0f, 0f);

        [Tooltip("Strength of the inner shadow gradient. 0 = no shadow. 1 = full configured depth.")]
        [Range(0f, 1f)]
        public float FieldInsetGradientLevel    = 0.2f;

        [Header("Field: Dimensions")]
        [Tooltip("Corner radius of themed field chrome.")]
        [Range(0f, 10f)]
        public float FieldRadius = 2f;

        [Tooltip("Border thickness of themed field chrome.")]
        [Range(1f, 3f)]
        public float FieldBorderThickness = 1.5f;

        [Tooltip("Font size of text inside themed input fields.")]
        [Range(8, 16)]
        public int FieldFontSize = 12;





        [Header("Object Field: Colors")]
        [Tooltip("Background fill of a themed object-reference field.")]
        public Color ObjectFieldBackground = new Color(0.47450984f, 0.4156863f, 0.2509804f, 1f);

        [Tooltip("Border rim around a themed object-reference field.")]
        public Color ObjectFieldBorder = new Color(0.75294125f, 0.6039216f, 0.36078432f, 0f);

        [Tooltip("Text color for the referenced object's display name.")]
        public Color ObjectFieldTextColor = new Color(0.9019608f, 0.9019608f, 0.9019608f, 1f);

        [Tooltip("Text color when no object is currently assigned (shows 'None ({Type})').")]
        public Color ObjectFieldEmptyTextColor = new Color(0.5411765f, 0.52156866f, 0.49803922f, 1f);

        [Header("Object Field: Dimensions")]
        [Tooltip("Corner radius of themed object-reference field chrome.")]
        [Range(0f, 10f)]
        public float ObjectFieldRadius          = 5f;

        [Tooltip("Border thickness of themed object-reference field chrome.")]
        [Range(1f, 3f)]
        public float ObjectFieldBorderThickness = 1.5f;

        [Tooltip("When true, Unity's built-in objectField sprite + corner rounding is suppressed so the themed chrome reads cleanly.")]
        public bool ObjectFieldSuppressNativeChrome = false;





        [Header("Checkbox: Off-state Colors")]
        [Tooltip("Off-state fill of the checkbox box.")]
        public Color CheckboxOffBackground = new Color(0.22745098f, 0.21960784f, 0.21176471f, 1f);

        [Tooltip("Off-state idle border rim of the checkbox box.")]
        public Color CheckboxOffBorder = new Color(0.12f, 0.12f, 0.114f, 1f);

        [Tooltip("Off-state hover border rim. Painted while the cursor is over the checkbox box.")]
        public Color CheckboxOffBorderHover = new Color(0.47450984f, 0.4156863f, 0.2509804f, 0.4f);

        [Header("Checkbox: On-state Colors")]
        [Tooltip("On-state fill of the checkbox box.")]
        public Color CheckboxOnBackground = new Color(0.19607843f, 0.16470589f, 0.11764706f, 1f);

        [Tooltip("On-state idle border rim of the checkbox box.")]
        public Color CheckboxOnBorder = new Color(0.478f, 0.416f, 0.251f, 0.4f);

        [Tooltip("On-state hover border rim. Painted while the cursor is over the checkbox box.")]
        public Color CheckboxOnBorderHover = new Color(0.121568635f, 0.121568635f, 0.1137255f, 1f);

        [Tooltip("Filled dot color when the checkbox is on.")]
        public Color CheckboxDotColor = new Color(0.8156863f, 0.7529412f, 0.5647059f, 1f);

        [Header("Checkbox: Dimensions")]
        [Tooltip("Side length of the themed checkbox square.")]
        [Range(8f, 24f)]
        public float CheckboxSize                 = 16f;

        [Tooltip("Corner radius of the checkbox box. 0 = sharp corners.")]
        [Range(0f, 10f)]
        public float CheckboxRadius = 4f;

        [Tooltip("Inset of the filled dot inside an on-state checkbox.")]
        [Range(1f, 6f)]
        public float CheckboxDotInset             = 4f;

        [Tooltip("Border thickness of the checkbox box.")]
        [Range(1f, 3f)]
        public float CheckboxBorderThickness      = 1f;





        [Header("Slider: Colors")]
        [Tooltip("Track base color (unfilled portion).")]
        public Color SliderTrackColor = new Color(0.043137256f, 0.039215688f, 0.03529412f, 1f);

        [Tooltip("Fill color of the filled portion of the track.")]
        public Color SliderFillColor = new Color(0.42352942f, 0.36862746f, 0.28235295f, 1f);

        [Tooltip("Top-edge inset shadow color of the slider track.")]
        public Color SliderInsetShadowColor     = new Color(0f, 0f, 0f, 0.55f);

        [Tooltip("Border rim color of the slider's circular handle.")]
        public Color SliderHandleBorder = new Color(0.375f, 0.30078125f, 0.1796875f, 1f);

        [Tooltip("Inner fill color of the slider's circular handle.")]
        public Color SliderHandleFill = new Color(0.7529412f, 0.6026144f, 0.36078432f, 1f);

        [Header("Slider: Dimensions")]
        [Tooltip("Height of the slider track.")]
        [Range(2f, 10f)]
        public float SliderTrackHeight = 2f;

        [Tooltip("Side length of the circular slider handle.")]
        [Range(6f, 20f)]
        public float SliderHandleSize           = 12f;

        [Tooltip("Width of the numeric value field next to the slider.")]
        [Range(30f, 120f)]
        public float SliderValueWidth           = 60f;

        [Tooltip("Gap between the slider track and the numeric value field.")]
        [Range(0f, 20f)]
        public float SliderValueGap             = 6f;

        [Tooltip("Decimal places shown in the slider's float value field.")]
        [Range(0, 6)]
        public int SliderFloatDecimals          = 3;





        [Header("Popup: Colors")]
        [Tooltip("Normal fill of a themed popup / dropdown header.")]
        [FormerlySerializedAs("SubctrlBg")]
        [FormerlySerializedAs("SubcontrolBackground")]
        public Color PopupBackground = new Color(0.22745098f, 0.21960784f, 0.21176471f, 1f);

        [Tooltip("Hover fill of a themed popup / dropdown header.")]
        [FormerlySerializedAs("SubctrlBgHover")]
        [FormerlySerializedAs("SubcontrolBackgroundHover")]
        public Color PopupBackgroundHover = new Color(0.28235295f, 0.27450982f, 0.26666668f, 1f);

        [Tooltip("Down (active-click) fill of a themed popup / dropdown header.")]
        [FormerlySerializedAs("SubctrlBgDown")]
        [FormerlySerializedAs("SubcontrolBackgroundDown")]
        public Color PopupBackgroundDown = new Color(0.17254902f, 0.16470589f, 0.15686275f, 1f);

        [Tooltip("Border rim of a themed popup / dropdown header.")]
        [FormerlySerializedAs("SubctrlBorder")]
        [FormerlySerializedAs("SubcontrolBorder")]
        public Color PopupBorder = new Color(0.11f, 0.11f, 0.11f, 1f);

        [Tooltip("Label color of a themed popup / dropdown header.")]
        public Color PopupLabelColor = new Color(0.9019608f, 0.9019608f, 0.9019608f, 1f);

        [Tooltip("Arrow glyph color of a themed popup / dropdown header.")]
        public Color PopupArrowColor = new Color(0.5411765f, 0.52156866f, 0.49803922f, 1f);

        [Tooltip("Highlight fill for the selected row inside an open dropdown window.")]
        [FormerlySerializedAs("SelectionBg")]
        [FormerlySerializedAs("SelectionBackground")]
        public Color PopupSelectionBackground = new Color(0.41568628f, 0.3529412f, 0.2901961f, 1f);

        [Tooltip("Body fill of the open dropdown popup window (the overlay that appears on click). Distinct from the closed Popup header chrome and the Field input fill.")]
        public Color PopupWindowBackground      = new Color(0.122f, 0.122f, 0.122f, 1f);

        [Header("Popup: Window Hosting")]
        [Tooltip("How picker and dropdown windows open. Unity Default preserves supported keyboard focus and outside-click dismissal. The experimental mode avoids taking focus and uses the configured fallback if Unity changes an internal API.")]
        public EditorDropdownWindowMode DropdownWindowMode = EditorDropdownWindowMode.NonFocusingPopupExperimental;

        [Tooltip("Safe host used if the experimental non-focusing dropdown API or its shared dismissal hook is unavailable.")]
        public EditorDropdownWindowFallback DropdownWindowFallback =
            EditorDropdownWindowFallback.UnityDropdown;

        [Tooltip("How passive informational tooltips open. The experimental mode crosses editor-window boundaries without taking focus and uses the configured fallback if Unity changes its internal API.")]
        public EditorTooltipWindowMode TooltipWindowMode =
            EditorTooltipWindowMode.NonFocusingPopupExperimental;

        [Tooltip("Safe host used if the experimental non-focusing tooltip API is unavailable.")]
        public EditorTooltipWindowFallback TooltipWindowFallback =
            EditorTooltipWindowFallback.Contained;

        [Header("Popup: Dimensions")]
        [Tooltip("Corner radius of themed popup chrome.")]
        [Range(0f, 8f)]
        public float PopupRadius                = 3f;

        [Tooltip("Border thickness of themed popup / dropdown chrome.")]
        [Range(1f, 3f)]
        public float PopupBorderThickness       = 1f;





        [Header("Button: Colors")]
        [Tooltip("Normal fill of a themed button.")]
        public Color ButtonBackground = new Color(0.28f, 0.2632f, 0.2464f, 1f);

        [Tooltip("Hover fill of a themed button.")]
        public Color ButtonBackgroundHover = new Color(0.35f, 0.33028167f, 0.31056336f, 1f);

        [Tooltip("Down (active-click) fill of a themed button.")]
        public Color ButtonBackgroundDown = new Color(0.1f, 0.09140625f, 0.06875f, 1f);

        [Tooltip("Border rim of a themed button.")]
        public Color ButtonBorderColor = new Color(0.135f, 0.12825f, 0.12825f, 1f);

        [Tooltip("Label color of a themed button.")]
        public Color ButtonLabelColor = new Color(0.73f, 0.67112905f, 0.5062904f, 1f);

        [Tooltip("Border color drawn on button chrome while GUI.enabled is false.")]
        public Color DisabledButtonBorder = new Color(0.18f, 0.1747059f, 0.1747059f, 1f);

        [Header("Button: Dimensions")]
        [Tooltip("Button height.")]
        [Range(14f, 36f)]
        public float ButtonHeight = 21f;

        [Tooltip("Default button corner radius.")]
        [Range(0, 16)]
        public int ButtonRadius = 3;

        [Tooltip("Button border thickness.")]
        [Range(1f, 3f)]
        [FormerlySerializedAs("ButtonBorder")]
        public float ButtonBorderThickness      = 1.3f;

        [Tooltip("Blank pixels above and below each button row.")]
        [Range(0f, 8f)]
        public float ButtonVerticalGutter       = 1.5f;

        [Tooltip("Blank pixels on the left and right sides of each button, inside the reserved rect. Every button sub-type falls back to this when it has no indent of its own.")]
        [Range(0f, 16f)]
        public float ButtonHorizontalIndent = 0f;

        [Tooltip("Side indent for toggle buttons specifically. -1 inherits Button Horizontal Indent. Set it to hold toggles at a different indent from plain buttons without splitting the two everywhere they are drawn.")]
        [Range(-1f, 16f)]
        public float ToggleButtonHorizontalIndent = -1f;


        [ZeitnotMurrineSommelier(nameof(tattingTauon))] private const string s_taffrailRemontoireMezair = "These sources belong to their author, Christos Nasioutzikis.";






        [Header("Square Button: Dimensions")]
        [Tooltip("Width and height of a square button in pixels. Used by RowHeader trailing buttons and inline icon actions (undo / refresh / '...' / etc.).")]
        [Range(12f, 32f)]
        public float SquareButtonSize           = 18f;

        [Tooltip("Corner radius of a square button. Independent from ButtonRadius so square buttons can be tuned tighter or rounder than full-width buttons.")]
        [Range(0, 16)]
        public int SquareButtonRadius           = 4;

        [Tooltip("Border thickness of a square button. Independent from ButtonBorderThickness so square buttons can carry a thinner rim.")]
        [Range(1f, 3f)]
        public float SquareButtonBorderThickness = 1.3f;

        [Header("Bare Button: Dimensions")]
        [Tooltip("Relative size of the icon glyph inside a bare button. Values above 1 compensate for font metrics so the visible glyph can fill the button. The button size still controls its hit area.")]
        [Range(0.5f, 2f)]
        public float BareButtonIconScale = 1.8f;

        [Tooltip("Vertical correction applied to the bare-button icon glyph. Negative values move the visible glyph upward without moving the button hit area.")]
        [Range(-4f, 4f)]
        public float BareButtonIconVerticalOffset = 0f;

        [Header("Bare Button: Colors")]
        [Tooltip("Normal icon color of a borderless, backgroundless button.")]
        public Color BareButtonIconColor = new Color(0.38f, 0.3568293f, 0.285f, 1f);

        [Tooltip("Hover icon color of a borderless, backgroundless button.")]
        public Color BareButtonIconColorHover = new Color(0.7294118f, 0.67058825f, 0.5058824f, 1f);

        [Tooltip("Pressed icon color of a borderless, backgroundless button.")]
        public Color BareButtonIconColorDown = new Color(0.35f, 0.31666666f, 0.26666668f, 1f);

        [Tooltip("Disabled icon color of a borderless, backgroundless button.")]
        public Color BareButtonIconColorDisabled = new Color(0.44f, 0.42f, 0.39f, 1f);








        [ZeitnotMurrineSommelier(nameof(_cabrioleBinnacleFouette))] private const string tattingTauon = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("COURSING_LOXODROME")] private sealed class ZeitnotMurrineSommelier : System.Attribute { public ZeitnotMurrineSommelier(string text) { _ = text; } }

        [Header("Help Button: Dimensions")]
        [Tooltip("Width and height of the ? help button in pixels. 0 falls back to the painter's built-in size.")]
        [Range(0f, 32f)]
        public float HelpButtonSize = 14f;

        [Tooltip("Font size of the ? glyph inside the button. 0 lets the button auto-size the glyph.")]
        [Range(0, 24)]
        public int HelpButtonGlyphSize = 12;

        [Tooltip("Gap between the ? help button and the chrome's right edge inset. 0 falls back to the painter's built-in gutter.")]
        [Range(0f, 32f)]
        public float HelpButtonRightGutter       = 4f;

        [Tooltip("Border thickness of the ? help button. 0 falls back to the generic square-button border thickness.")]
        [Range(0f, 3f)]
        public float HelpButtonBorderThickness   = 0f;

        [Header("Help Button: Colors")]
        [Tooltip("Glyph (?) color. Zero alpha falls back to the generic button label color.")]
        public Color HelpButtonGlyphColor = new Color(0.73333335f, 0.56078434f, 0.10980393f, 1f);

        [Tooltip("Normal-state fill. Zero alpha falls back to the generic button background.")]
        public Color HelpButtonBackground = new Color(0.16470589f, 0.14901961f, 0.1254902f, 1f);

        [Tooltip("Hover-state fill. Zero alpha falls back to the generic button hover background.")]
        public Color HelpButtonBackgroundHover = new Color(0.3f, 0.252f, 0.18f, 1f);

        [Tooltip("Down-state fill. Zero alpha falls back to the generic button down background.")]
        public Color HelpButtonBackgroundDown = new Color(0.08f, 0.07238095f, 0.06095238f, 1f);

        [Tooltip("Border rim. Zero alpha falls back to the generic button border.")]
        public Color HelpButtonBorderColor = new Color(0.4f, 0.30588236f, 0.059893038f, 1f);





        [Header("Toggle Button: Off-state Colors")]
        [Tooltip("Off-state normal fill.")]
        public Color ToggleOffBackground = new Color(0.22745098f, 0.21960784f, 0.21176471f, 1f);

        [Tooltip("Off-state hover fill.")]
        public Color ToggleOffBackgroundHover = new Color(0.28235295f, 0.27450982f, 0.26666668f, 1f);

        [Tooltip("Off-state down fill.")]
        public Color ToggleOffBackgroundDown = new Color(0.17254902f, 0.16470589f, 0.15686275f, 1f);

        [Tooltip("Off-state border rim.")]
        public Color ToggleOffBorder = new Color(0.3137255f, 0.30588236f, 0.29803923f, 1f);

        [Tooltip("Off-state label color.")]
        public Color ToggleOffLabelColor = new Color(0.5411765f, 0.52156866f, 0.49803922f, 1f);

        [Header("Toggle Button: On-state Colors")]
        [Tooltip("On-state normal fill.")]
        [FormerlySerializedAs("AccentBgOn")]
        [FormerlySerializedAs("AccentBackgroundOn")]
        public Color ToggleOnBackground = new Color(0.19607843f, 0.16470589f, 0.11764706f, 1f);

        [Tooltip("On-state hover fill.")]
        [FormerlySerializedAs("AccentBgOnHover")]
        [FormerlySerializedAs("AccentBackgroundOnHover")]
        public Color ToggleOnBackgroundHover = new Color(0.23529412f, 0.20392157f, 0.15686275f, 1f);

        [Tooltip("On-state down fill.")]
        [FormerlySerializedAs("AccentBgOnDown")]
        [FormerlySerializedAs("AccentBackgroundOnDown")]
        public Color ToggleOnBackgroundDown = new Color(0.16470589f, 0.13333334f, 0.08627451f, 1f);

        [Tooltip("On-state border rim.")]
        [FormerlySerializedAs("AccentBorder")]
        public Color ToggleOnBorder = new Color(0.47450984f, 0.41568628f, 0.2509804f, 1f);

        [Tooltip("On-state label color.")]
        [FormerlySerializedAs("AccentTextOn")]
        public Color ToggleOnLabelColor = new Color(0.8156863f, 0.7529412f, 0.5647059f, 1f);





        [Header("Segmented Row: Off-state Colors")]
        [Tooltip("Off-segment normal fill.")]
        public Color SegmentOffBackground = new Color(0.22745098f, 0.21960784f, 0.21176471f, 1f);

        [Tooltip("Off-segment hover fill.")]
        public Color SegmentOffBackgroundHover = new Color(0.28235295f, 0.27450982f, 0.26666668f, 1f);

        [Tooltip("Off-segment down fill.")]
        public Color SegmentOffBackgroundDown = new Color(0.17254902f, 0.16470589f, 0.15686275f, 1f);

        [Tooltip("Off-segment border rim.")]
        public Color SegmentOffBorder = new Color(0.3137255f, 0.30588236f, 0.29803923f, 1f);

        [Tooltip("Off-segment label color.")]
        public Color SegmentOffLabelColor = new Color(0.5411765f, 0.52156866f, 0.49803922f, 1f);

        [Header("Segmented Row: On-state Colors")]
        [Tooltip("On-segment normal fill.")]
        public Color SegmentOnBackground = new Color(0.19607843f, 0.16470589f, 0.11764706f, 1f);

        [Tooltip("On-segment hover fill.")]
        public Color SegmentOnBackgroundHover = new Color(0.23529412f, 0.20392157f, 0.15686275f, 1f);

        [Tooltip("On-segment down fill.")]
        public Color SegmentOnBackgroundDown = new Color(0.16470589f, 0.13333334f, 0.08627451f, 1f);

        [Tooltip("On-segment border rim.")]
        public Color SegmentOnBorder = new Color(0.47843137f, 0.41568628f, 0.2509804f, 1f);

        [Tooltip("On-segment label color.")]
        public Color SegmentOnLabelColor = new Color(0.8156863f, 0.7529412f, 0.5647059f, 1f);

        [Header("Segmented Row: Dimensions")]
        [Tooltip("Corner radius of the outermost corners of a segmented row group.")]
        [Range(0, 16)]
        public int SegmentRadius                = 3;

        [Tooltip("Border thickness of segment chrome.")]
        [Range(1f, 3f)]
        public float SegmentBorderThickness     = 1f;





        [Header("Progress Bar: Colors")]
        [Tooltip("Dark track base of a progress bar.")]
        public Color ProgressTrack = new Color(0.043137256f, 0.039215688f, 0.03529412f, 1f);

        [Tooltip("1px rim around the progress track.")]
        public Color ProgressTrackBorder = new Color(0.16470589f, 0.15686275f, 0.14901961f, 1f);

        [Tooltip("Fill color inside the progress track.")]
        public Color ProgressFill = new Color(0.42352942f, 0.36862746f, 0.28235295f, 1f);

        [Tooltip("Top-edge inset shadow of the progress track.")]
        public Color ProgressInsetShadow        = new Color(0f, 0f, 0f, 0.55f);

        [Tooltip("Bottom-edge inset light reflection.")]
        public Color ProgressInsetLight         = new Color(1f, 1f, 1f, 0.03f);

        [Tooltip("Label text color drawn over the progress bar.")]
        public Color ProgressLabelColor = new Color(0.9019608f, 0.9019608f, 0.9019608f, 1f);

        [Header("Progress Bar: Dimensions")]
        [Tooltip("Progress bar height.")]
        [Range(10f, 36f)]
        public float ProgressHeight             = 18f;

        [Tooltip("Border thickness of the progress bar track rim.")]
        [Range(1f, 3f)]
        public float ProgressTrackBorderThickness = 1f;








        [Header("Split Bar: Colors")]
        [Tooltip("Dark track base behind both fills.")]
        public Color SplitBarTrack = new Color(0f, 0f, 0f, 1f);

        [Tooltip("1px rim around the split bar track.")]
        public Color SplitBarTrackBorder = new Color(0f, 0f, 0f, 1f);

        [Tooltip("Left-hand fill, the favourable share.")]
        public Color SplitBarPositiveFill = new Color(0.14177215f, 0.2f, 0.14936708f, 1f);

        [Tooltip("Right-hand fill, the share to be reduced.")]
        public Color SplitBarNegativeFill = new Color(0.18f, 0.10440001f, 0.10440001f, 1f);

        [Tooltip("Middle fill on a bar carrying a third, borderline share. Sits between the other two so it reads as neither good nor bad.")]
        public Color SplitBarWeakFill = new Color(0.32f, 0.2697143f, 0.16f, 1f);

        [Tooltip("Top-edge inset shadow of the split bar track.")]
        public Color SplitBarInsetShadow        = new Color(0f, 0f, 0f, 0.55f);

        [Tooltip("Bottom-edge inset light reflection.")]
        public Color SplitBarInsetLight         = new Color(1f, 1f, 1f, 0.03f);

        [Tooltip("Label text drawn over either fill, so it has to read against both.")]
        public Color SplitBarLabelColor = new Color(0.6f, 0.544f, 0.39000002f, 1f);

        [Tooltip("Caption drawn to the left of the track.")]
        public Color SplitBarPrefixColor        = new Color(0.75f, 0.75f, 0.75f, 1f);

        [Header("Split Bar: Dimensions")]
        [Tooltip("Split bar height.")]
        [Range(10f, 36f)]
        public float SplitBarHeight = 19f;

        [Tooltip("Border thickness of the split bar track rim.")]
        [Range(0f, 6f)]
        public float SplitBarTrackBorderThickness = 0f;

        [Tooltip("Corner radius of the track. Zero draws crisp square corners.")]
        [Range(0f, 16f)]
        public float SplitBarCornerRadius = 5f;

        [Header("Split Bar: Caption")]
        [Tooltip("Gap between the caption and the start of the track, so the two never touch.")]
        [Range(0f, 24f)]
        public float SplitBarPrefixGap = 0f;

        [Tooltip("Caption font size. Sized apart from the in-bar labels, since the caption sits outside the track and reads as a row label. Zero uses the inherited style size.")]
        [Range(0, 24)]
        public int SplitBarPrefixFontSize       = 0;

        [Header("Split Bar: Labels")]
        [Tooltip("Gap between the track's left edge and the left label.")]
        [Range(0f, 32f)]
        public float SplitBarLabelPaddingLeft = 11f;

        [Tooltip("Gap between the right label and the track's right edge.")]
        [Range(0f, 32f)]
        public float SplitBarLabelPaddingRight = 11f;

        [Tooltip("Label font size. Zero uses the inherited style size.")]
        [Range(0, 24)]
        public int SplitBarLabelFontSize = 11;

        [Header("Split Bar: Fill Insets")]
        [Tooltip("Inset between the track's left edge and the fills.")]
        [Range(0f, 12f)]
        public float SplitBarFillPaddingLeft = 2f;

        [Tooltip("Inset between the fills and the track's right edge.")]
        [Range(0f, 12f)]
        public float SplitBarFillPaddingRight = 2f;

        [Tooltip("Inset above the fills.")]
        [Range(0f, 12f)]
        public float SplitBarFillPaddingTop = 2f;

        [Tooltip("Inset below the fills.")]
        [Range(0f, 12f)]
        public float SplitBarFillPaddingBottom = 2f;





        [Header("Info Box: Colors")]
        [Tooltip("Body fill color of an info box.")]
        [FormerlySerializedAs("InfoBoxBg")]
        public Color InfoBoxBackground = new Color(0.2f, 0.19259259f, 0.1851852f, 1f);

        [Tooltip("Border color of an info box.")]
        public Color InfoBoxBorder = new Color(0.09433961f, 0.08877713f, 0.083214656f, 1f);

        [Tooltip("Body text color of an info box.")]
        public Color InfoBoxText = new Color(0.7f, 0.6873303f, 0.67149323f, 1f);

        [Header("Info Box: Dimensions")]
        [Tooltip("Icon side length inside an info box.")]
        [Range(10f, 24f)]
        public float InfoIconSize = 15f;

        [Tooltip("Horizontal padding on each side of the icon column.")]
        [Range(2f, 20f)]
        [FormerlySerializedAs("InfoIconPadX")]
        public float InfoIconPaddingX = 5f;

        [Tooltip("Gap between the icon and the text column.")]
        [Range(2f, 20f)]
        public float InfoIconTextGap = 4f;

        [Tooltip("Vertical padding inside the info box.")]
        [Range(2f, 16f)]
        [FormerlySerializedAs("InfoVPad")]
        public float InfoVerticalPadding = 4f;

        [Tooltip("Corner radius of the info box.")]
        [Range(0f, 10f)]
        public float InfoRadius                 = 3f;

        [Tooltip("Border thickness of info box chrome.")]
        [Range(1f, 4f)]
        public float InfoBoxBorderThickness     = 1f;

        [Tooltip("Vertical space above an info box.")]
        [Range(0f, 20f)]
        public float InfoBoxTopSpacing          = 4f;

        [Tooltip("Vertical space below an info box.")]
        [Range(0f, 20f)]
        public float InfoBoxBottomSpacing       = 4f;

        [Tooltip("Horizontal indent applied to each side of an info box.")]
        [Range(0f, 30f)]
        public float InfoBoxHorizontalIndent    = 10f;

        [Tooltip("Body text font size for an info box.")]
        [Range(8, 18)]
        public int InfoBoxFontSize = 9;

        [Tooltip("Horizontal alignment of the icon + text block inside an info box.")]
        public InfoBoxAlignment InfoBoxAlignment = InfoBoxAlignment.Center;





        [Header("Vector Field")]
        [Tooltip("Width reserved for the per-component axis label (X/Y/Z/W) on a themed vector field.")]
        [Range(8f, 30f)]
        public float VectorAxisLabelWidth       = 14f;

        [Tooltip("Gap between adjacent vector component fields.")]
        [Range(0f, 20f)]
        public float VectorComponentGap         = 4f;





        [Header("Prefab Override")]
        [Tooltip("Width of the prefab override stripe drawn at the left edge of tier-bar rows. Space is always reserved so layout does not shift on override. 0 disables.")]
        [Range(0f, 8f)]
        public float PrefabOverrideStripeWidth = 1.76f;

        [Tooltip("Override stripe height as a fraction of the row height. 1 = full height.")]
        [Range(0.1f, 1f)]
        public float PrefabOverrideStripeHeightPct = 1f;

        [Tooltip("Blank gap between the override stripe and the tier bar.")]
        [Range(0f, 8f)]
        [FormerlySerializedAs("PrefabOverrideLeftMargin")]
        public float PrefabOverrideStripeGap = 2f;

        [Tooltip("Shifts the whole row (stripe + tier + content) right by N pixels.")]
        [Range(0f, 8f)]
        public float PrefabOverrideRowIndent = 0f;

        [Tooltip("When true, a prop-backed button's border is replaced with the prefab override color while the prop overrides its prefab source.")]
        public bool PrefabOverrideButtonReplaceBorder = false;

        [Tooltip("Draw an override stripe ABOVE a prop-backed button when its prop overrides its prefab source.")]
        public bool PrefabOverrideButtonTopStripe = true;

        [Tooltip("Draw an override stripe BELOW a prop-backed button when its prop overrides its prefab source.")]
        public bool PrefabOverrideButtonBottomStripe = true;

        [Tooltip("Thickness of the override top / bottom stripes.")]
        [Range(0f, 4f)]
        public float PrefabOverrideButtonStripeThickness = 1f;

        [Tooltip("Width of the override stripes as a fraction of the button's own width.")]
        [Range(0f, 1f)]
        public float PrefabOverrideButtonStripeWidthPct = 0.4f;





        private void OnValidate()
        {



            #if UNITY_EDITOR
            ThemedPrimitives.ClearDrawerStyleCache();
            #endif
        }





        /// <summary>
        /// Parses a six-digit hex color string. Runtime-safe variant
        /// usable from non-editor code (e.g. <see cref="EditorTheme"/>
        /// field initializers, themer <c>PopulateDefaults</c> overrides).
        /// </summary>
        /// <param name="hex">String like "#rrggbb" or "rrggbb".</param>
        /// <returns>Opaque color matching the parsed RGB bytes.</returns>
        public static Color HexColor(string hex)
        {
            hex = hex.TrimStart('#');
            byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
            byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
            byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
            return new Color32(r, g, b, 255);
        }





        /// <summary>
        /// Dumps the full token set as pretty-printed JSON to the Unity console.
        /// Handy for snapshotting a configuration for a bug report or for
        /// sharing a tuning across projects.
        /// </summary>
        public void LogCurrentSettings()
        {
            Debug.Log("[EditorTheme] Current tokens:\n" +
                      JsonUtility.ToJson(this, prettyPrint: true), this);
        }

        /// <summary>
        /// Writes this theme to a JSON file at <paramref name="path"/>, which
        /// <see cref="ImportFromJson"/> reads back.
        /// </summary>
        /// <param name="path">Absolute file path. Parent directory must exist.</param>
        /// <returns>True if written successfully.</returns>
        public bool ExportToJson(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            try
            {
                var json = JsonUtility.ToJson(this, prettyPrint: true);
                System.IO.File.WriteAllText(path, json);
                Debug.Log("[EditorTheme] Exported to " + path, this);
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogError("[EditorTheme] Export failed: " + e.Message, this);
                return false;
            }
        }

        /// <summary>
        /// Reads a theme from the JSON file at <paramref name="path"/> into this one, replacing every
        /// value. The file's field names must match this theme's, as a file written by
        /// <see cref="ExportToJson"/> does.
        /// </summary>
        /// <param name="path">Absolute file path to a JSON file.</param>
        /// <returns>True if the file loaded and applied.</returns>
        public bool ImportFromJson(string path)
        {
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return false;
            try
            {
                var json = System.IO.File.ReadAllText(path);
                JsonUtility.FromJsonOverwrite(json, this);
                #if UNITY_EDITOR
                ThemedPrimitives.ClearDrawerStyleCache();
                #endif
                Debug.Log("[EditorTheme] Imported from " + path, this);
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogError("[EditorTheme] Import failed: " + e.Message, this);
                return false;
            }
        }
    }
}
