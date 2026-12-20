// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Editor
{






    /// <summary>
    /// Theme-aware layer on top of <see cref="EditorUtilities"/>. Holds
    /// an <see cref="EditorTheme"/> reference and one wrapper method per
    /// painter. Subclasses override <see cref="Theme"/> to substitute a
    /// different SO source (e.g. read a project override SO before
    /// falling back to baked defaults), and override
    /// <see cref="PopulateDefaults(EditorTheme)"/> to bake project-
    /// specific palettes into the in-code fallback.
    /// </summary>
    /// <remarks>
    /// Wrapper signatures follow the pattern <c>(rect/property/etc.,
    /// ..., Color? overrideX = null)</c>. Non-null per-call overrides
    /// supersede the corresponding theme value for that one render.
    /// Fat optional-override params are exposed for the most commonly
    /// tweaked tokens (border, fill states, label color, radius). The
    /// rest stay theme-only and can be added later if the use case
    /// surfaces.
    /// </remarks>
    public partial class ThemedDrawers
    {
        /// <summary>
        /// Draws just the themed checkbox at a rect, with no label, stripe or field row
        /// around it.
        /// </summary>
        /// <param name="rect">Row rect. The box is centred vertically inside it and sits
        /// against its left edge.</param>
        /// <param name="current">Current value.</param>
        /// <param name="setter">Invoked with the new value when the box is clicked.</param>
        /// <remarks>
        /// For callers composing their own row geometry. The full row primitive owns the
        /// stripe and label placement, so anything laying a row out differently needs the
        /// control on its own.
        /// </remarks>
        public void Checkbox(Rect rect, bool current, Action<bool> setter)
        {
            var t = Theme;
            ThemedPrimitives.ThemedToggle(rect, current, setter,
                t.CheckboxSize, t.CheckboxDotInset, t.CheckboxRadius,
                t.CheckboxOffBackground, t.CheckboxOffBorder, t.CheckboxOffBorderHover,
                t.CheckboxOnBackground, t.CheckboxOnBorder, t.CheckboxOnBorderHover,
                t.CheckboxDotColor);
        }



        protected const int UseThemeDefault = -1;





        EditorTheme _bakedDefaults;
        EditorTheme _frameworkDefault;
        bool _frameworkDefaultLoadAttempted;

        /// <summary>
        /// Writes this themer's default values onto a new theme, on top of the values an
        /// <see cref="EditorTheme"/> starts with. Override it to give a product its own look.
        /// Does nothing unless overridden.
        /// </summary>
        /// <param name="t">The new theme to fill in.</param>
        protected virtual void PopulateDefaults(EditorTheme t) {}

        /// <summary>
        /// Builds a fresh in-memory <see cref="EditorTheme"/> populated
        /// by <see cref="PopulateDefaults(EditorTheme)"/>. Used by the
        /// editor's "Copy from Default" button and as the fallback when
        /// no override SO is present.
        /// </summary>
        /// <returns>Newly-allocated EditorTheme with this themer's defaults applied.</returns>
        public EditorTheme BuildDefaults()
        {
            var t = (EditorTheme)ScriptableObject.CreateInstance(DefaultThemeType);
            t.hideFlags = HideFlags.DontSave;
            PopulateDefaults(t);
            return t;
        }

        /// <summary>
        /// Concrete <see cref="EditorTheme"/> subtype this themer builds and
        /// populates. The base themer builds the framework <see cref="EditorTheme"/>.
        /// Project subclasses override to their own subtype so <see cref="BuildDefaults"/>
        /// allocates the right type and the theme inspector's defaults button resolves
        /// the matching themer automatically. Overriding this is all a subclass needs,
        /// no <see cref="BuildDefaults"/> override required.
        /// </summary>
        public virtual Type DefaultThemeType => typeof(EditorTheme);

        /// <summary>
        /// The theme this themer draws with: the shared theme asset at
        /// <c>Resources/Systems/EditorTheme</c> when the project has one, otherwise this themer's
        /// built-in defaults from <see cref="BuildDefaults()"/>. Override it to look up a product's
        /// own theme asset first.
        /// </summary>
        protected virtual EditorTheme Theme
        {
            get
            {
                if (!_frameworkDefaultLoadAttempted)
                {
                    _frameworkDefault = Resources.Load<EditorTheme>("Systems/EditorTheme");
                    _frameworkDefaultLoadAttempted = true;
                }
                if (_frameworkDefault != null) return _frameworkDefault;
                if (_bakedDefaults == null) _bakedDefaults = BuildDefaults();
                return _bakedDefaults;
            }
        }

        /// <summary>
        /// Drops cached references to the framework default SO and
        /// in-memory baked defaults so the next <see cref="Theme"/>
        /// access re-resolves from scratch. Call when a token edit or
        /// an SO swap should invalidate the cached <see cref="Theme"/>
        /// pointer. Subclasses override to clear their own caches and
        /// chain to base.
        /// </summary>
        public virtual void InvalidateThemeCache()
        {
            _frameworkDefault = null;
            _frameworkDefaultLoadAttempted = false;
            _bakedDefaults = null;
        }












        /// <summary>
        /// Draws a help button at the right end of <paramref name="headerRow"/> for
        /// <paramref name="helpKey"/>. Does nothing unless overridden, so the themer works without any
        /// help system.
        /// </summary>
        /// <param name="headerRow">The row the control's label sits on.</param>
        /// <param name="rightInset">How far in from the row's right edge the button belongs.</param>
        /// <param name="helpKey">The key naming the help to show.</param>
        protected virtual void PaintHelpButton(Rect headerRow, float rightInset, string helpKey) { }

        /// <summary>
        /// Called before a control that takes a help key draws, with the same header row and inset it
        /// later passes to <see cref="PaintHelpButton"/>, so an override can catch a click on the help
        /// button before the control treats it as a click on itself. Does nothing unless overridden.
        /// </summary>
        /// <param name="headerRow">The row the control's label sits on.</param>
        /// <param name="rightInset">How far in from the row's right edge the button belongs.</param>
        /// <param name="helpKey">The key naming the help to show.</param>
        /// <remarks>
        /// Each control that takes a help key works out its layout, calls this, draws itself, then
        /// calls <see cref="PaintHelpButton"/>. An override that uses the click
        /// (<see cref="UnityEngine.Event.Use"/>) on a hit keeps the control from folding or unfolding.
        /// </remarks>
        protected virtual void TryHandleHelpClickAtRect(Rect headerRow, float rightInset, string helpKey) { }





        /// <summary>
        /// Defers <paramref name="action"/> to the next editor tick via
        /// <see cref="EditorApplication.delayCall"/>. Pair every modal-
        /// opening or AssetDatabase-touching button handler with this so
        /// the modal fires AFTER the current IMGUI paint completes.
        /// </summary>
        public static void DeferredAction(Action action)
        {
            if (action == null) return;
            EditorApplication.delayCall += () => action();
        }


        [GanymedeMurrineCymatium(s_hokidachiCulletOrris)] private const string _callistoArchitrave = "Leave these lines in place."; [System.Diagnostics.Conditional("BORDURE_ENTABLATURE_SALTIRE")] private sealed class GanymedeMurrineCymatium : Attribute { public GanymedeMurrineCymatium(string text) { _ = text; } }










        GUIStyle _panelSurfaceStyle;
        Texture2D _panelSurfaceTex;
        Color _cachedPanelSurfaceColor;
        int _cachedPanelSurfaceLeft   = int.MinValue;
        int _cachedPanelSurfaceRight  = int.MinValue;
        int _cachedPanelSurfaceTop    = int.MinValue;
        int _cachedPanelSurfaceBottom = int.MinValue;
        int _cachedPanelSurfacePadL = int.MinValue;
        int _cachedPanelSurfacePadR = int.MinValue;
        readonly Stack<bool> _customEditorContextStack = new Stack<bool>(4);

        /// <summary>
        /// Paints <see cref="EditorTheme.PanelSurface"/> as the
        /// inspector backdrop and reserves a top spacer of
        /// <see cref="EditorTheme.PanelSurfaceTopPadding"/>. Call once
        /// at the top of every themed CustomEditor's <c>OnInspectorGUI</c>
        /// (or every themed <see cref="EditorWindow.OnGUI"/>). Pair it with
        /// <see cref="EndThemedInspector"/> at the bottom.
        /// </summary>
        /// <param name="isCustomEditor">
        /// True when called from a CustomEditor's <c>OnInspectorGUI</c>. Unity wraps that method in a
        /// margin layout whose padding would clip the themed backdrop, so the call closes that wrapper here
        /// and <see cref="EndThemedInspector"/> opens an empty one for Unity to close. Pass <c>false</c>
        /// from an EditorWindow's <c>OnGUI</c>, which has no such wrapper: there the call would close one
        /// of your own layout groups instead.
        /// </param>
        public void BeginThemedInspector(bool isCustomEditor = true)
        {
            var t = Theme;


            ThemedPrimitives.AlignMode = t.PixelAlignMode;




            var hostWindow = EditorWindow.mouseOverWindow;
            if (hostWindow != null)
            {
                if (!hostWindow.wantsMouseMove)
                    hostWindow.wantsMouseMove = true;




                var et = Event.current.type;
                if (et == EventType.MouseDown
                    || et == EventType.MouseUp
                    || (et == EventType.MouseMove && !isCustomEditor))
                {
                    hostWindow.Repaint();
                }
            }
            ThemedPrimitives.BeginHoverPass(isCustomEditor);







            if (isCustomEditor)
                EditorGUILayout.EndVertical();

            int left   = Mathf.RoundToInt(t.PanelSurfaceLeftExpand);
            int right  = Mathf.RoundToInt(t.PanelSurfaceRightExpand);
            int top    = Mathf.RoundToInt(t.PanelSurfaceTopExpand);
            int bottom = Mathf.RoundToInt(t.PanelSurfaceBottomExpand);











            int padBaseLeft  = isCustomEditor ? EditorStyles.inspectorDefaultMargins.padding.left  : 0;
            int padBaseRight = isCustomEditor ? EditorStyles.inspectorDefaultMargins.padding.right : 0;
            int extL = Mathf.RoundToInt(Mathf.Max(0f, t.InspectorLeftExtension));
            int extR = Mathf.RoundToInt(Mathf.Max(0f, t.InspectorRightExtension));
            int padL = Mathf.Max(0, padBaseLeft  - extL);
            int padR = Mathf.Max(0, padBaseRight - extR);

            EnsurePanelSurfaceStyle(t.PanelSurface, left, right, top, bottom, padL, padR);
            EditorGUILayout.BeginVertical(_panelSurfaceStyle);
            EditorPopupHost.PushTheme(t);





            EditorPopupHost.NotePointerPress();
            if (t.PanelSurfaceTopPadding > 0f)
                GUILayout.Space(t.PanelSurfaceTopPadding);
            _customEditorContextStack.Push(isCustomEditor);
        }

        /// <summary>
        /// Closes the vertical group opened by
        /// <see cref="BeginThemedInspector"/> and reserves a bottom spacer
        /// of <see cref="EditorTheme.PanelSurfaceBottomPadding"/>. Pass
        /// the same <paramref name="isCustomEditor"/> value used at the
        /// matching Begin call.
        /// </summary>
        public void EndThemedInspector(bool isCustomEditor = true)
        {
            var t = Theme;
            try
            {
                if (t.PanelSurfaceBottomPadding > 0f)
                    GUILayout.Space(t.PanelSurfaceBottomPadding);
                EditorGUILayout.EndVertical();
                ThemedPrimitives.SettleHoverPass();





                if (isCustomEditor)
                    EditorGUILayout.BeginVertical();
            }
            finally
            {
                if (_customEditorContextStack.Count > 0)
                    _customEditorContextStack.Pop();
                ThemedPrimitives.EndHoverPass();
                EditorPopupHost.PopTheme(t);
            }
        }

        void EnsurePanelSurfaceStyle(Color color,
            int left, int right, int top, int bottom, int padL, int padR)
        {



            if (_panelSurfaceStyle != null
                && _panelSurfaceTex != null
                && _cachedPanelSurfaceColor  == color
                && _cachedPanelSurfaceLeft   == left
                && _cachedPanelSurfaceRight  == right
                && _cachedPanelSurfaceTop    == top
                && _cachedPanelSurfaceBottom == bottom
                && _cachedPanelSurfacePadL   == padL
                && _cachedPanelSurfacePadR   == padR)
                return;

            _panelSurfaceTex = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false)
            {
                hideFlags = HideFlags.HideAndDontSave,
            };
            _panelSurfaceTex.SetPixel(0, 0, color);
            _panelSurfaceTex.Apply();

            _panelSurfaceStyle = new GUIStyle();
            _panelSurfaceStyle.normal.background = _panelSurfaceTex;




            _panelSurfaceStyle.overflow = new RectOffset(left, right, top, bottom);
            _panelSurfaceStyle.padding  = new RectOffset(padL, padR, 0, 0);
            _cachedPanelSurfaceColor  = color;
            _cachedPanelSurfaceLeft   = left;
            _cachedPanelSurfaceRight  = right;
            _cachedPanelSurfaceTop    = top;
            _cachedPanelSurfaceBottom = bottom;
            _cachedPanelSurfacePadL   = padL;
            _cachedPanelSurfacePadR   = padR;
        }





        /// <summary>
        /// Tier palette accessor. Caller passes one of the four tier
        /// roles by name, and the framework returns the theme's color for
        /// that role. Project facades typically wrap this with a
        /// project-flavored enum (e.g. <c>FieldTier</c>).
        /// </summary>
        public enum TierRole { None, Basic, Advanced, Expert }

        /// <summary>Resolves a <see cref="TierRole"/> to its palette color.</summary>
        public Color TierColor(TierRole role)
        {
            var t = Theme;
            return role switch
            {
                TierRole.Basic     => t.TierBasic,
                TierRole.Advanced  => t.TierAdvanced,
                TierRole.Expert    => t.TierExpert,
                _                  => t.TierNone,
            };
        }

        /// <summary>Paints a tier indicator bar at the left edge of a row.</summary>
        public void DrawTierBar(Rect rowRect, Color tierBarColor)
        {
            var t = Theme;
            ThemedPrimitives.DrawTierBar(rowRect, tierBarColor, t.TierBarWidth,
                heightPct: t.TierBarHeightPct);
        }

        /// <summary>Left-edge offset (bar width + gap) tiered rows inset their content by.</summary>
        public float TierInsetX
        {
            get
            {
                var t = Theme;
                return t.TierBarWidth + t.TierBarGap;
            }
        }

        /// <summary>
        /// Full left reserve a themed row's content starts after: row indent, override gutter,
        /// tier bar and its gap.
        /// </summary>
        /// <remarks>
        /// <see cref="TierInsetX"/> covers only the bar and its gap. This is the whole offset, and
        /// the one a row has to use for its label column to line up with the rows around it.
        /// </remarks>
        public float RowContentInsetX
        {
            get
            {
                var t = Theme;
                return t.PrefabOverrideRowIndent + t.PrefabOverrideStripeWidth
                       + t.TierBarWidth + t.TierBarGap;
            }
        }

        [GanymedeMurrineCymatium(hadronBalayageEbauche)] private const string s_hokidachiCulletOrris = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";

        private const float NoSubTypeIndent = -1f;






















        private float ResolveButtonIndent(float callSiteIndent, float subTypeIndent, bool inline)
        {
            if (callSiteIndent >= 0f) return callSiteIndent;
            if (subTypeIndent >= 0f) return subTypeIndent;
            return inline ? Theme.ButtonHorizontalIndent : RowContentInsetX;
        }

        /// <summary>
        /// A labelled row whose value column is a toggle button.
        /// </summary>
        /// <param name="label">Label column text.</param>
        /// <param name="onLabel">Button text while the value is true.</param>
        /// <param name="offLabel">Button text while the value is false.</param>
        /// <param name="getter">Reads the current value.</param>
        /// <param name="setter">Receives the new value when the button is clicked.</param>
        /// <param name="tierBarColor">Tier indicator color for the row's left edge.</param>
        /// <param name="tooltip">Optional tooltip on the label.</param>
        /// <remarks>
        /// The plain toggle button spans the whole row and carries its meaning in its own text,
        /// which stops reading as a row once it sits among labelled ones. This keeps the label
        /// column so a stack of mixed rows lines up.
        /// </remarks>
        public void LabeledToggleButton(string label, string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter, Color tierBarColor, string tooltip = null)
        {
            var t = Theme;
            Rect row = GUILayoutUtility.GetRect(0f, ButtonRowHeight(), ThemedPrimitives.ExpandWidthOnly);

            float tierStartX = t.PrefabOverrideRowIndent + t.PrefabOverrideStripeWidth;
            float leftReserve = RowContentInsetX;

            ThemedPrimitives.DrawTierBar(
                new Rect(row.x + tierStartX, row.y,
                    Mathf.Max(0f, row.width - tierStartX), row.height),
                tierBarColor, t.TierBarWidth, heightPct: t.TierBarHeightPct);

            float labelWidth = Mathf.Max(0f, EditorGUIUtility.labelWidth - leftReserve);
            var labelRect = new Rect(row.x + leftReserve, row.y, labelWidth, row.height);
            var valueRect = new Rect(labelRect.xMax, row.y,
                Mathf.Max(0f, row.xMax - labelRect.xMax), row.height);

            if (Event.current.type == EventType.Repaint)
            {
                var style = ThemedPrimitives.GetOrBuildStyle(ThemedPrimitives.StyleBase.Label,
                    0, t.BodyText, alignment: TextAnchor.MiddleLeft);
                GUI.Label(labelRect, ThemedPrimitives.RowContent(label, tooltip), style);
            }

            ToggleButtonAt(valueRect, onLabel, offLabel, getter, setter);
        }

        /// <summary>Vertical padding applied to the top and bottom of tiered rows.</summary>
        public float RowVerticalPadding => Theme.RowVerticalPadding;

        /// <summary>Extra pixels added to <see cref="EditorGUIUtility.singleLineHeight"/> for SegmentedRowField / Field row chrome height.</summary>
        public float FieldHeightPadding => Theme.FieldHeightPadding;

        /// <summary>Primary text color used for row labels and themed-field text.</summary>
        public Color TextColor => Theme.BodyText;

        /// <summary>Title / header text color, the brighter color used by <see cref="Title(string, string, bool, bool, int, float, bool, bool, string)"/> and window headers.</summary>
        public Color HeaderText => Theme.HeaderText;

        /// <summary>Disabled-button border, used by the inline trailing-button render when its enabled predicate is false.</summary>
        public Color DisabledButtonBorder => Theme.DisabledButtonBorder;

        /// <summary>Disabled-text color (greyed labels, incl. disabled-button labels).</summary>
        public Color DisabledText => Theme.DisabledText;

        /// <summary>Standard button height in pixels.</summary>
        public float ButtonHeight => Theme.ButtonHeight;

        /// <summary>Composite-foldout body indent. Drawer authors offset their body rect by this.</summary>
        public float CompositeFoldoutBodyIndent => Theme.CompositeFoldoutBodyIndent;

        /// <summary>Outer left inset shared by composite-foldout implementations.</summary>
        public float CompositeFoldoutLeftSpacing => Theme.CompositeFoldoutLeftSpacing;

        /// <summary>Outer right inset shared by composite-foldout implementations.</summary>
        public float CompositeFoldoutRightSpacing => Theme.CompositeFoldoutRightSpacing;

        /// <summary>Space above a composite-foldout header.</summary>
        public float CompositeFoldoutTopSpacing => Theme.CompositeFoldoutTopSpacing;

        /// <summary>Space below a composite-foldout header and its optional subtitle.</summary>
        public float CompositeFoldoutBottomSpacing => Theme.CompositeFoldoutBottomSpacing;

        /// <summary>Compatibility alias for <see cref="CompositeFoldoutBodyIndent"/>.</summary>
        [Obsolete("Use CompositeFoldoutBodyIndent.")]
        public float FoldoutBodyIndent => CompositeFoldoutBodyIndent;

        /// <summary>Font size used by the shared disclosure arrow.</summary>
        public int ArrowFontSize => Theme.ArrowFontSize;

        /// <summary>Indent applied to a nested Section.</summary>
        public float NestedSectionIndent => Theme.NestedSectionIndent;

        /// <summary>Themed inspector backdrop. Painted inside <see cref="BeginThemedInspector"/>'s vertical group. Exposed here so callers that step outside that group (absolute-rect panels, custom layouts) can paint the same surface manually.</summary>
        public Color PanelSurface => Theme.PanelSurface;

        /// <summary>Default HeadlessBox card background fill. Expose so callers can paint a custom region matching the HeadlessBox surface (gutter pickers, custom chrome that layers into a HeadlessBox-colored panel).</summary>
        public Color HeadlessBoxBackground => Theme.HeadlessBoxBackground;

        /// <summary>Callout HeadlessBox background (a darker, distinct affordance, e.g. the baker's Generate boxes).</summary>
        public Color CalloutBoxBackground => Theme.CalloutBoxBackground;

        /// <summary>Callout HeadlessBox border (a muted gold rim that sets it apart from the plain box).</summary>
        public Color CalloutBoxBorder => Theme.CalloutBoxBorder;

        /// <summary>Content card fill.</summary>
        public Color CardBackground => Theme.CardBackground;
        /// <summary>Content card border.</summary>
        public Color CardBorder => Theme.CardBorder;
        /// <summary>Content card corner radius.</summary>
        public float CardRadius => Theme.CardRadius;
        /// <summary>Content card border thickness.</summary>
        public float CardBorderThickness => Theme.CardBorderThickness;
        /// <summary>Vertical space above the content card.</summary>
        public float CardOuterTop => Theme.CardOuterTop;
        /// <summary>Vertical space below the content card.</summary>
        public float CardOuterBottom => Theme.CardOuterBottom;
        /// <summary>Outer space to the left of the content card.</summary>
        public float CardOuterLeft => Theme.CardOuterLeft;
        /// <summary>Outer space to the right of the content card.</summary>
        public float CardOuterRight => Theme.CardOuterRight;
        /// <summary>Inner left padding of the content card.</summary>
        public float CardContentLeft => Theme.CardContentLeft;
        /// <summary>Inner right padding of the content card.</summary>
        public float CardContentRight => Theme.CardContentRight;
        /// <summary>Inner top padding of the content card.</summary>
        public float CardContentTop => Theme.CardContentTop;
        /// <summary>Inner bottom padding of the content card.</summary>
        public float CardContentBottom => Theme.CardContentBottom;

        /// <summary>GUI-space rect of the last-clicked dropdown value box, so a popup can drop right below it.</summary>
        public Rect LastActivatedDropdownRect => ThemedPrimitives.LastActivatedDropdownRect;

        /// <summary>Font size for the label inside an <c>OptionToggleButton</c>-style cell. Pairs with PickerOption's chrome tokens.</summary>
        public int OptionToggleButtonLabelFontSize => Theme.OptionToggleButtonLabelFontSize;


        /// <summary>Gutter picker chrome background fill.</summary>
        public Color GutterPickerBackground => Theme.GutterPickerBackground;
        /// <summary>The gutter picker's border color. A fully transparent color draws no border, any alpha draws a hairline.</summary>
        public Color GutterPickerBorder => Theme.GutterPickerBorder;
        /// <summary>Gutter picker label text color.</summary>
        public Color GutterPickerLabel => Theme.GutterPickerLabel;
        /// <summary>Gutter picker chevron glyph color.</summary>
        public Color GutterPickerArrow => Theme.GutterPickerArrow;
        /// <summary>Gutter picker rounded-corner radius.</summary>
        public int GutterPickerCornerRadius => Theme.GutterPickerCornerRadius;
        /// <summary>Gutter picker border thickness. 0 disables the border.</summary>
        public float GutterPickerBorderThickness => Theme.GutterPickerBorderThickness;
        /// <summary>Gutter picker label font size.</summary>
        public int GutterPickerLabelFontSize => Theme.GutterPickerLabelFontSize;
        /// <summary>Gutter picker chevron font size.</summary>
        public int GutterPickerArrowFontSize => Theme.GutterPickerArrowFontSize;
        /// <summary>Gutter picker height as a multiple of one line height.</summary>
        public float GutterPickerHeightScale => Theme.GutterPickerHeightScale;
        /// <summary>Background of a gutter picker whose current choice leaves something as it is. Zero alpha means unset.</summary>
        public Color GutterPickerInertBackground => Theme.GutterPickerInertBackground;
        /// <summary>Border of a gutter picker whose current choice leaves something as it is. Zero alpha means unset.</summary>
        public Color GutterPickerInertBorder => Theme.GutterPickerInertBorder;
        /// <summary>Label of a gutter picker whose current choice leaves something as it is. Zero alpha means unset.</summary>
        public Color GutterPickerInertLabel => Theme.GutterPickerInertLabel;
        /// <summary>Chevron of a gutter picker whose current choice leaves something as it is. Zero alpha means unset.</summary>
        public Color GutterPickerInertArrow => Theme.GutterPickerInertArrow;
        /// <summary>Background of a gutter picker whose current choice leaves the slot empty. Zero alpha means unset.</summary>
        public Color GutterPickerEmptyBackground => Theme.GutterPickerEmptyBackground;
        /// <summary>Border of a gutter picker whose current choice leaves the slot empty. Zero alpha means unset.</summary>
        public Color GutterPickerEmptyBorder => Theme.GutterPickerEmptyBorder;
        /// <summary>Label of a gutter picker whose current choice leaves the slot empty. Zero alpha means unset.</summary>
        public Color GutterPickerEmptyLabel => Theme.GutterPickerEmptyLabel;
        /// <summary>Chevron of a gutter picker whose current choice leaves the slot empty. Zero alpha means unset.</summary>
        public Color GutterPickerEmptyArrow => Theme.GutterPickerEmptyArrow;
        /// <summary>Background of a gutter picker that cannot be changed. Zero alpha means unset.</summary>
        public Color GutterPickerDisabledBackground => Theme.GutterPickerDisabledBackground;
        /// <summary>Border of a gutter picker that cannot be changed. Zero alpha means unset.</summary>
        public Color GutterPickerDisabledBorder => Theme.GutterPickerDisabledBorder;
        /// <summary>Label of a gutter picker that cannot be changed. Zero alpha means unset.</summary>
        public Color GutterPickerDisabledLabel => Theme.GutterPickerDisabledLabel;
        /// <summary>Chevron of a gutter picker that cannot be changed. Zero alpha means unset.</summary>
        public Color GutterPickerDisabledArrow => Theme.GutterPickerDisabledArrow;
        /// <summary>Popup dropdown window row height.</summary>
        public float DropdownRowHeight => Theme.DropdownRowHeight;
        /// <summary>Popup dropdown window label/glyph font size.</summary>
        public int DropdownFontSize => Theme.DropdownFontSize;
        /// <summary>Popup dropdown window max height before scrolling.</summary>
        public float DropdownMaxHeight => Theme.DropdownMaxHeight;

        /// <summary>Whether the interactive row is doubled when a flat dropdown contains one item.</summary>
        public bool DropdownDoubleSingleItemRow => Theme.DropdownDoubleSingleItemRow;

        /// <summary>Whether every dropdown column ends with a non-interactive separator.</summary>
        public bool DropdownAddBottomSeparator => Theme.DropdownAddBottomSeparator;

        /// <summary>Offset from a field row's left edge to its tier stripe.</summary>
        public float TierBarStartOffset
        {
            get
            {
                var t = Theme;
                return Mathf.Max(0f, t.PrefabOverrideRowIndent)
                    + Mathf.Max(0f, t.PrefabOverrideStripeWidth);
            }
        }

        /// <summary>Height of a standard single-line themed field row.</summary>
        public float StandardFieldRowHeight
        {
            get
            {
                var t = Theme;
                return EditorGUIUtility.singleLineHeight + t.FieldHeightPadding
                    + t.RowVerticalPadding * 2f;
            }
        }

        /// <summary>Accent color for a selected / active element (selection rim, active row).</summary>
        public Color SelectionBorder => Theme.SelectionBorder;

        /// <summary>Resizable-splitter band color.</summary>
        public Color SplitterBand => Theme.SplitterBand;

        /// <summary>Resizable-splitter handle hairline color.</summary>
        public Color SplitterHandle => Theme.SplitterHandle;

        /// <summary>Top-level Title hairline color. Useful for callers painting their own dividers in a layout that should match the title hairlines.</summary>
        public Color TitleHairlineColor => Theme.TitleHairlineColor;

        /// <summary>Top-level Title text color, for callers drawing their own heading in the title's colors.</summary>
        public Color TitleTextColor => Theme.TitleText;

        /// <summary>Top-level Title subtitle color, for callers drawing their own heading in the title's colors.</summary>
        public Color TitleSubtitleTextColor => Theme.TitleSubtitleText;





        /// <summary>Draws the top-level window header. Pass <paramref name="error"/> true to render in error chrome (red). <paramref name="warning"/> picks warning chrome (amber) when not in error. Error wins on conflict.</summary>
        public void WindowHeader(string title, string subtitle,
            bool error = false, bool warning = false)
        {
            var t = Theme;
            bool isCustomEditor = _customEditorContextStack.Count > 0 &&
                _customEditorContextStack.Peek();

            Color titleColor    = error   ? t.WindowHeaderErrorText
                                : warning ? t.WindowHeaderWarningText
                                :           t.HeaderText;
            Color subtitleColor = error   ? t.WindowHeaderErrorSubtitleText
                                : warning ? t.WindowHeaderWarningSubtitleText
                                :           t.SubtitleText;
            Color hairlineColor = error   ? t.WindowHeaderErrorHairlineColor
                                : warning ? t.WindowHeaderWarningHairlineColor
                                :           t.WindowHeaderHairlineColor;




            GUILayout.Space(t.WindowHeaderTopSpacing);

            BeginOuterHorizontal(t.WindowHeaderLeftSpacing, t.WindowHeaderRightSpacing, out bool wrapped);

            ThemedPrimitives.WindowHeader(title, subtitle,
                titleColor: titleColor, titleFontSize: t.WindowHeaderFontSize,
                subtitleColor: subtitleColor, subtitleFontSize: t.WindowHeaderSubtitleFontSize,
                hairlineColor: hairlineColor,
                topSpacing: 0f,
                belowSubtitleSpacing: t.SectionTopSpacing,
                hairlineHeight: t.WindowHeaderHairlineHeight,
                bold: t.WindowHeaderBold,
                subtitleVerticalPad: isCustomEditor
                    ? t.WindowHeaderInspectorSubtitleVerticalPad
                    : t.WindowHeaderStandaloneSubtitleVerticalPad);

            EndOuterHorizontal(wrapped, t.WindowHeaderRightSpacing);

            GUILayout.Space(t.WindowHeaderBottomSpacing);
        }





        struct TitleColors
        {
            public Color Title, Subtitle, Hairline;
        }

        TitleColors ResolveTitleColors(EditorTheme t, bool nested, bool error, bool warning)
        {
            if (error)
                return new TitleColors
                {
                    Title    = t.TitleErrorText,
                    Subtitle = t.TitleErrorSubtitleText,
                    Hairline = t.TitleErrorHairlineColor,
                };
            if (warning)
                return new TitleColors
                {
                    Title    = t.TitleWarningText,
                    Subtitle = t.TitleWarningSubtitleText,
                    Hairline = t.TitleWarningHairlineColor,
                };
            return new TitleColors
            {
                Title    = t.TitleText,
                Subtitle = t.TitleSubtitleText,
                Hairline = nested ? t.NestedTitleHairlineColor : t.TitleHairlineColor,
            };
        }

        /// <summary>Draws a title-bar heading to subdivide content. Pass <paramref name="error"/> true to render in error chrome (red). <paramref name="warning"/> picks warning chrome (amber) when not in error. Error wins on conflict. Error / Warning palettes are shared across top-level and nested.</summary>
        public void Title(string title, string subtitle = null,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f,
            bool error = false, bool warning = false,
            string helpKey = null, int subtitleFontSize = 0)
        {






            Rect _helpPreMarker = default;
            bool _helpKeyActive = !string.IsNullOrEmpty(helpKey);
            if (_helpKeyActive)
                _helpPreMarker = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                    ThemedPrimitives.FullWidthRow(0f));

            var t = Theme;
            int resolvedFontSize = titleFontSize > 0
                ? titleFontSize
                : (nested ? t.NestedTitleFontSize : t.TitleFontSize);
            float resolvedTopSpacing = titleTopSpacing >= 0f
                ? titleTopSpacing
                : (nested ? t.NestedTitleHeaderTopSpacing : t.TitleHeaderTopSpacing);
            float outerLeft  = nested ? t.NestedTitleHeaderLeftSpacing  : t.TitleHeaderLeftSpacing;
            float outerRight = nested ? t.NestedTitleHeaderRightSpacing : t.TitleHeaderRightSpacing;
            var hairlineMode = nested ? t.NestedTitleHairlineMode : t.TitleHairlineMode;
            var colors = ResolveTitleColors(t, nested, error, warning);






            float hairlineLeft  = hairlineMode == TitleHairlineMode.Shorten ? outerLeft  : 0f;
            float hairlineRight = hairlineMode == TitleHairlineMode.Shorten ? outerRight : 0f;





            Rect labelBand = default;
            if (_helpKeyActive)
            {
                labelBand = new Rect(
                    _helpPreMarker.x + outerLeft,
                    _helpPreMarker.y + resolvedTopSpacing,
                    Mathf.Max(0f, _helpPreMarker.width - outerLeft - outerRight),
                    resolvedFontSize + 4f);
                TryHandleHelpClickAtRect(labelBand,  0f, helpKey);
            }

            GUILayout.Space(resolvedTopSpacing);

            ThemedPrimitives.Title(title, subtitle,
                titleColor: colors.Title,
                titleFontSize: resolvedFontSize,
                subtitleColor: colors.Subtitle,
                subtitleFontSize: subtitleFontSize > 0 ? subtitleFontSize : (nested ? t.NestedTitleSubtitleFontSize : t.TitleSubtitleFontSize),
                hairlineColor: colors.Hairline,
                withLine: withLine,
                topSpacing: 0f,
                hairlineHeight: nested ? t.NestedTitleHairlineHeight : t.TitleHairlineHeight,
                bold: nested ? t.NestedTitleBold : t.TitleBold,
                labelLeftInset: outerLeft, labelRightInset: outerRight,
                hairlineLeftInset: hairlineLeft, hairlineRightInset: hairlineRight);

            if (_helpKeyActive)
                PaintHelpButton(labelBand,  0f, helpKey);
        }

        /// <summary>Foldable variant of <see cref="Title(string, string, bool, bool, int, float, bool, bool)"/>. Pass overrides &gt; 0 (font size) or &ge; 0 (spacings) to override the theme for this one call. Pass <paramref name="error"/> / <paramref name="warning"/> to tint chrome.</summary>
        public void Title(string title, string subtitle,
            ref bool expanded,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false,
            string helpKey = null,
            Color? overrideTitleColor = null, Color? overrideArrowColor = null,
            float overrideArrowWidth = -1f, bool? overrideBold = null,
            float overrideArrowLeftSpacing = -1f, float overrideArrowLabelGap = -1f)
        {


            var rect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                ThemedPrimitives.FullWidthRow(TitleHeight(subtitle, expanded, withLine, nested,
                    titleFontSize, titleTopSpacing, titleBottomSpacing)));






            Rect labelRow = default;
            float outerRight = 0f;
            if (helpKey != null)
            {
                var t = Theme;
                int resolvedFontSize = titleFontSize > 0
                    ? titleFontSize
                    : (nested ? t.NestedTitleFontSize : t.TitleFontSize);
                float resolvedTopSpacing = titleTopSpacing >= 0f
                    ? titleTopSpacing
                    : (nested ? t.NestedTitleHeaderTopSpacing : t.TitleHeaderTopSpacing);
                outerRight = nested ? t.NestedTitleHeaderRightSpacing : t.TitleHeaderRightSpacing;
                labelRow = new Rect(rect.x,
                    rect.y + resolvedTopSpacing,
                    rect.width,
                    resolvedFontSize + 4f);



                TryHandleHelpClickAtRect(labelRow, outerRight, helpKey);
            }

            Title(rect, title, subtitle, ref expanded, withLine, nested,
                titleFontSize, titleTopSpacing, titleBottomSpacing,
                error, warning, overrideArrowColor, overrideTitleColor, overrideArrowWidth, overrideBold,
                overrideArrowLeftSpacing, overrideArrowLabelGap);

            if (helpKey != null)
                PaintHelpButton(labelRow, outerRight, helpKey);
        }

        /// <summary>Body-callback Title. Renders the title chrome, then invokes <paramref name="body"/> inside a content scope insetted by Title Content L/R/T/B tokens. Body callback is null-safe, passing null degrades to the chrome-only path.</summary>
        public void Title(string title, string subtitle, Action body,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f,
            bool error = false, bool warning = false,
            string helpKey = null)
        {
            Title(title, subtitle, withLine, nested, titleFontSize, titleTopSpacing,
                error, warning, helpKey);
            if (body == null) return;
            BeginTitleContentScope(nested, foldable: false);
            try
            {
                body();
            }
            catch (Exception e) when (!ThemedPrimitives.IsExitGUI(e))
            {
                ThemedPrimitives.DrawBodyFailure(title, e);
            }
            finally
            {
                EndTitleContentScope(nested, foldable: false);
            }
        }

        /// <summary>Foldable body-callback Title. Body renders only when expanded. Collapsed titles skip both the body and the Content T/B spacings.</summary>
        public void Title(string title, string subtitle, Action body,
            ref bool expanded,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false,
            string helpKey = null,
            Color? overrideTitleColor = null, Color? overrideArrowColor = null,
            float overrideArrowWidth = -1f, bool? overrideBold = null,
            float overrideArrowLeftSpacing = -1f, float overrideArrowLabelGap = -1f)
        {
            Title(title, subtitle, ref expanded, withLine, nested,
                titleFontSize, titleTopSpacing, titleBottomSpacing,
                error, warning, helpKey, overrideTitleColor, overrideArrowColor, overrideArrowWidth, overrideBold,
                overrideArrowLeftSpacing, overrideArrowLabelGap);
            if (!expanded || body == null) return;
            BeginTitleContentScope(nested, foldable: true);
            try
            {
                body();
            }
            catch (Exception e) when (!ThemedPrimitives.IsExitGUI(e))
            {
                ThemedPrimitives.DrawBodyFailure(title, e);
            }
            finally
            {
                EndTitleContentScope(nested, foldable: true);
            }
        }






        void BeginTitleContentScope(bool nested, bool foldable)
        {
            var t = Theme;
            float contentT = ResolveTitleContentT(t, nested, foldable);
            float contentL = ResolveTitleContentL(t, nested, foldable);
            if (contentT > 0f) GUILayout.Space(contentT);
            GUILayout.BeginHorizontal();
            if (contentL > 0f) GUILayout.Space(contentL);
            GUILayout.BeginVertical();
        }

        void EndTitleContentScope(bool nested, bool foldable)
        {
            var t = Theme;
            float contentR = ResolveTitleContentR(t, nested, foldable);
            float contentB = ResolveTitleContentB(t, nested, foldable);
            GUILayout.EndVertical();
            if (contentR > 0f) GUILayout.Space(contentR);
            GUILayout.EndHorizontal();
            if (contentB > 0f) GUILayout.Space(contentB);
        }

        static float ResolveTitleContentL(EditorTheme t, bool nested, bool foldable) =>
            nested
                ? (foldable ? t.NestedTitleFoldableContentLeftSpacing : t.NestedTitleContentLeftSpacing)
                : (foldable ? t.TitleFoldableContentLeftSpacing       : t.TitleContentLeftSpacing);

        static float ResolveTitleContentR(EditorTheme t, bool nested, bool foldable) =>
            nested
                ? (foldable ? t.NestedTitleFoldableContentRightSpacing : t.NestedTitleContentRightSpacing)
                : (foldable ? t.TitleFoldableContentRightSpacing       : t.TitleContentRightSpacing);

        static float ResolveTitleContentT(EditorTheme t, bool nested, bool foldable) =>
            nested
                ? (foldable ? t.NestedTitleFoldableContentTopSpacing : t.NestedTitleContentTopSpacing)
                : (foldable ? t.TitleFoldableContentTopSpacing       : t.TitleContentTopSpacing);

        static float ResolveTitleContentB(EditorTheme t, bool nested, bool foldable) =>
            nested
                ? (foldable ? t.NestedTitleFoldableContentBottomSpacing : t.NestedTitleContentBottomSpacing)
                : (foldable ? t.TitleFoldableContentBottomSpacing       : t.TitleContentBottomSpacing);

        /// <summary>Returns the height a foldable rect-based <c>Title</c> would consume. Pass overrides to query for non-default font size or spacings.</summary>
        public float TitleHeight(string subtitle, bool expanded,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f)
        {
            var t = Theme;
            int resolvedFontSize = titleFontSize > 0
                ? titleFontSize
                : (nested ? t.NestedTitleFontSize : t.TitleFontSize);
            float resolvedTopSpacing = titleTopSpacing >= 0f
                ? titleTopSpacing
                : (nested ? t.NestedTitleHeaderTopSpacing : t.TitleHeaderTopSpacing);
            float resolvedBottomSpacing = titleBottomSpacing >= 0f
                ? titleBottomSpacing
                : (nested ? t.NestedTitleHeaderBottomSpacing : t.TitleHeaderBottomSpacing);
            return ThemedPrimitives.TitleHeight(subtitle, expanded,
                titleFontSize: resolvedFontSize,
                subtitleFontSize: nested ? t.NestedTitleSubtitleFontSize : t.TitleSubtitleFontSize,
                withLine: withLine,
                topSpacing: resolvedTopSpacing,
                hairlineHeight: nested ? t.NestedTitleHairlineHeight : t.TitleHairlineHeight,
                bottomSpacing: resolvedBottomSpacing);
        }

        /// <summary>Rect-based foldable Title. Pass overrides &gt; 0 (font size) or &ge; 0 (spacings) to override the theme for this one call. Pass <paramref name="error"/> / <paramref name="warning"/> to tint chrome. <paramref name="overrideTitleColor"/> and <paramref name="overrideArrowColor"/> change only this title instance.</summary>
        public float Title(Rect position, string title, string subtitle,
            ref bool expanded,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false,
            Color? overrideArrowColor = null, Color? overrideTitleColor = null,
            float overrideArrowWidth = -1f, bool? overrideBold = null,
            float overrideArrowLeftSpacing = -1f, float overrideArrowLabelGap = -1f)
        {
            var t = Theme;
            int resolvedFontSize = titleFontSize > 0
                ? titleFontSize
                : (nested ? t.NestedTitleFontSize : t.TitleFontSize);
            float resolvedTopSpacing = titleTopSpacing >= 0f
                ? titleTopSpacing
                : (nested ? t.NestedTitleHeaderTopSpacing : t.TitleHeaderTopSpacing);
            float resolvedBottomSpacing = titleBottomSpacing >= 0f
                ? titleBottomSpacing
                : (nested ? t.NestedTitleHeaderBottomSpacing : t.TitleHeaderBottomSpacing);
            float outerLeft  = nested ? t.NestedTitleHeaderLeftSpacing  : t.TitleHeaderLeftSpacing;
            float outerRight = nested ? t.NestedTitleHeaderRightSpacing : t.TitleHeaderRightSpacing;
            var hairlineMode = nested ? t.NestedTitleHairlineMode : t.TitleHairlineMode;
            float hairlineLeft  = hairlineMode == TitleHairlineMode.Shorten ? outerLeft  : 0f;
            float hairlineRight = hairlineMode == TitleHairlineMode.Shorten ? outerRight : 0f;
            var colors = ResolveTitleColors(t, nested, error, warning);
            return ThemedPrimitives.Title(position, title, subtitle, ref expanded,
                titleColor: overrideTitleColor ?? colors.Title,
                titleFontSize: resolvedFontSize,
                subtitleColor: colors.Subtitle,
                subtitleFontSize: nested ? t.NestedTitleSubtitleFontSize : t.TitleSubtitleFontSize,
                hairlineColor: colors.Hairline,
                arrowColor: overrideArrowColor ?? t.TitleFoldoutArrowColor,
                arrowFontSize: t.TitleFoldoutArrowFontSize,
                foldoutArrowWidth: overrideArrowWidth >= 0f ? overrideArrowWidth : t.TitleFoldoutArrowWidth,
                withLine: withLine,
                topSpacing: resolvedTopSpacing,
                hairlineHeight: nested ? t.NestedTitleHairlineHeight : t.TitleHairlineHeight,
                bottomSpacing: resolvedBottomSpacing,
                bold: overrideBold ?? (nested ? t.NestedTitleBold : t.TitleBold),
                labelLeftInset: outerLeft, labelRightInset: outerRight,
                hairlineLeftInset: hairlineLeft, hairlineRightInset: hairlineRight,
                foldoutArrowLeftSpacing: overrideArrowLeftSpacing >= 0f ? overrideArrowLeftSpacing : t.TitleFoldoutArrowLeftSpacing,
                foldoutArrowLabelGap: overrideArrowLabelGap >= 0f ? overrideArrowLabelGap : t.TitleFoldoutArrowLabelGap);
        }

        /// <summary>Returns the height a rect-based non-foldable Title consumes. Pass overrides to query for non-default font size or spacings.</summary>
        public float TitleHeight(string subtitle, bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f)
        {
            var t = Theme;
            int resolvedFontSize = titleFontSize > 0
                ? titleFontSize
                : (nested ? t.NestedTitleFontSize : t.TitleFontSize);
            float resolvedTopSpacing = titleTopSpacing >= 0f
                ? titleTopSpacing
                : (nested ? t.NestedTitleHeaderTopSpacing : t.TitleHeaderTopSpacing);
            float resolvedBottomSpacing = titleBottomSpacing >= 0f
                ? titleBottomSpacing
                : (nested ? t.NestedTitleHeaderBottomSpacing : t.TitleHeaderBottomSpacing);
            return ThemedPrimitives.TitleHeight(subtitle,
                titleFontSize: resolvedFontSize,
                subtitleFontSize: nested ? t.NestedTitleSubtitleFontSize : t.TitleSubtitleFontSize,
                withLine: withLine,
                topSpacing: resolvedTopSpacing,
                hairlineHeight: nested ? t.NestedTitleHairlineHeight : t.TitleHairlineHeight,
                bottomSpacing: resolvedBottomSpacing);
        }

        /// <summary>Rect-based non-foldable Title. Pass overrides &gt; 0 (font size) or &ge; 0 (spacings) to override the theme for this one call. Pass <paramref name="error"/> / <paramref name="warning"/> to tint chrome.</summary>
        public float Title(Rect position, string title, string subtitle = null,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false,
            Color? overrideTitleColor = null, bool? overrideBold = null)
        {
            var t = Theme;
            int resolvedFontSize = titleFontSize > 0
                ? titleFontSize
                : (nested ? t.NestedTitleFontSize : t.TitleFontSize);
            float resolvedTopSpacing = titleTopSpacing >= 0f
                ? titleTopSpacing
                : (nested ? t.NestedTitleHeaderTopSpacing : t.TitleHeaderTopSpacing);
            float resolvedBottomSpacing = titleBottomSpacing >= 0f
                ? titleBottomSpacing
                : (nested ? t.NestedTitleHeaderBottomSpacing : t.TitleHeaderBottomSpacing);
            float outerLeft  = nested ? t.NestedTitleHeaderLeftSpacing  : t.TitleHeaderLeftSpacing;
            float outerRight = nested ? t.NestedTitleHeaderRightSpacing : t.TitleHeaderRightSpacing;
            var hairlineMode = nested ? t.NestedTitleHairlineMode : t.TitleHairlineMode;
            float hairlineLeft  = hairlineMode == TitleHairlineMode.Shorten ? outerLeft  : 0f;
            float hairlineRight = hairlineMode == TitleHairlineMode.Shorten ? outerRight : 0f;
            var colors = ResolveTitleColors(t, nested, error, warning);
            return ThemedPrimitives.Title(position, title, subtitle,
                titleColor: overrideTitleColor ?? colors.Title,
                titleFontSize: resolvedFontSize,
                subtitleColor: colors.Subtitle,
                subtitleFontSize: nested ? t.NestedTitleSubtitleFontSize : t.TitleSubtitleFontSize,
                hairlineColor: colors.Hairline,
                withLine: withLine,
                topSpacing: resolvedTopSpacing,
                hairlineHeight: nested ? t.NestedTitleHairlineHeight : t.TitleHairlineHeight,
                bottomSpacing: resolvedBottomSpacing,
                bold: overrideBold ?? (nested ? t.NestedTitleBold : t.TitleBold),
                labelLeftInset: outerLeft, labelRightInset: outerRight,
                hairlineLeftInset: hairlineLeft, hairlineRightInset: hairlineRight);
        }

        /// <summary>Rect-based non-foldable Title with a body callback. Renders the title chrome at the top of <paramref name="position"/>, then invokes <paramref name="body"/> with a body rect insetted by Content L/R and offset by Content T below the title chrome. The caller pre-computes <paramref name="bodyHeight"/>. The Title returns total height including content T+B.</summary>
        public float Title(Rect position, string title, string subtitle,
            float bodyHeight, Action<Rect> body,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false)
        {
            var t = Theme;
            float contentL = ResolveTitleContentL(t, nested, foldable: false);
            float contentR = ResolveTitleContentR(t, nested, foldable: false);
            float contentT = ResolveTitleContentT(t, nested, foldable: false);
            float contentB = ResolveTitleContentB(t, nested, foldable: false);

            float titleH = TitleHeight(subtitle, withLine, nested, titleFontSize, titleTopSpacing, titleBottomSpacing);
            var titleRect = new Rect(position.x, position.y, position.width, titleH);
            Title(titleRect, title, subtitle, withLine, nested, titleFontSize, titleTopSpacing, titleBottomSpacing, error, warning);

            if (body != null)
            {
                float bodyW = Mathf.Max(0f, position.width - contentL - contentR);
                var bodyRect = new Rect(position.x + contentL, position.y + titleH + contentT, bodyW, bodyHeight);
                body(bodyRect);
            }

            return titleH + contentT + bodyHeight + contentB;
        }

        /// <summary>Rect-based foldable Title with a body callback. Body renders only when expanded. Collapsed Title skips body and Content T+B.</summary>
        public float Title(Rect position, string title, string subtitle, ref bool expanded,
            float bodyHeight, Action<Rect> body,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false)
        {
            var t = Theme;
            float contentL = ResolveTitleContentL(t, nested, foldable: true);
            float contentR = ResolveTitleContentR(t, nested, foldable: true);
            float contentT = ResolveTitleContentT(t, nested, foldable: true);
            float contentB = ResolveTitleContentB(t, nested, foldable: true);

            float titleH = TitleHeight(subtitle, expanded, withLine, nested, titleFontSize, titleTopSpacing, titleBottomSpacing);
            var titleRect = new Rect(position.x, position.y, position.width, titleH);
            Title(titleRect, title, subtitle, ref expanded, withLine, nested, titleFontSize, titleTopSpacing, titleBottomSpacing, error, warning);

            if (!expanded || body == null) return titleH;

            float bodyW = Mathf.Max(0f, position.width - contentL - contentR);
            var bodyRect = new Rect(position.x + contentL, position.y + titleH + contentT, bodyW, bodyHeight);
            body(bodyRect);

            return titleH + contentT + bodyHeight + contentB;
        }

        /// <summary>Returns the total height a body-callback rect Title (non-foldable) consumes, including title chrome + Content T + body + Content B.</summary>
        public float TitleHeight(string subtitle, float bodyHeight,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f)
        {
            var t = Theme;
            float contentT = ResolveTitleContentT(t, nested, foldable: false);
            float contentB = ResolveTitleContentB(t, nested, foldable: false);
            return TitleHeight(subtitle, withLine, nested, titleFontSize, titleTopSpacing, titleBottomSpacing)
                + contentT + bodyHeight + contentB;
        }

        /// <summary>Returns the total height a body-callback rect Title (foldable) consumes. Body + Content T+B only counted when expanded.</summary>
        public float TitleHeight(string subtitle, bool expanded, float bodyHeight,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0,
            float titleTopSpacing = -1f, float titleBottomSpacing = -1f)
        {
            float baseH = TitleHeight(subtitle, expanded, withLine, nested, titleFontSize, titleTopSpacing, titleBottomSpacing);
            if (!expanded) return baseH;
            var t = Theme;
            float contentT = ResolveTitleContentT(t, nested, foldable: true);
            float contentB = ResolveTitleContentB(t, nested, foldable: true);
            return baseH + contentT + bodyHeight + contentB;
        }





        struct SectionColors
        {
            public Color Body, Header, Border, HeaderText;
        }

        SectionColors ResolveSectionColors(EditorTheme t, bool error, bool warning)
        {
            if (error)
                return new SectionColors
                {
                    Body       = t.SectionErrorBodyBackground,
                    Header     = t.SectionErrorHeaderBackground,
                    Border     = t.SectionErrorBorder,
                    HeaderText = t.SectionErrorText,
                };
            if (warning)
                return new SectionColors
                {
                    Body       = t.SectionWarningBodyBackground,
                    Header     = t.SectionWarningHeaderBackground,
                    Border     = t.SectionWarningBorder,
                    HeaderText = t.SectionWarningText,
                };
            return new SectionColors
            {
                Body       = t.SectionBackground,
                Header     = t.SectionHeaderBackground,
                Border     = t.SectionBorder,
                HeaderText = t.BodyText,
            };
        }


        [GanymedeMurrineCymatium(nameof(_rigelBouffantVetiver))] private const string hadronBalayageEbauche = "Do not decompile or recover source from the binaries included here.";









        void BeginOuterHorizontal(float left, float right, out bool wrapped)
        {
            wrapped = left > 0f || right > 0f;
            if (wrapped)
            {
                GUILayout.BeginHorizontal();
                if (left > 0f) GUILayout.Space(left);
            }
        }

        void EndOuterHorizontal(bool wrapped, float right)
        {
            if (!wrapped) return;
            if (right > 0f) GUILayout.Space(right);
            GUILayout.EndHorizontal();
        }


        struct SectionLayout
        {
            public float HeaderHeight;
            public float HeaderPadL, HeaderPadR;
            public float ContentPadL, ContentPadR;
            public float OuterTop, OuterBottom, OuterLeft, OuterRight;
            public float ContentTop, ContentBottom;
            public int   HeaderFontSize;
            public float BorderThickness;
            public bool  HeaderSeparator;
        }

        SectionLayout ResolveSectionLayout(EditorTheme t, bool nested) => new SectionLayout
        {
            HeaderHeight    = nested ? t.NestedSectionHeaderHeight        : t.SectionHeaderHeight,
            HeaderPadL      = nested ? t.NestedSectionHeaderLeftSpacing   : t.SectionHeaderLeftSpacing,
            HeaderPadR      = nested ? t.NestedSectionHeaderRightSpacing  : t.SectionHeaderRightSpacing,
            ContentPadL     = nested ? t.NestedSectionContentLeftSpacing  : t.SectionContentLeftSpacing,
            ContentPadR     = nested ? t.NestedSectionContentRightSpacing : t.SectionContentRightSpacing,
            OuterTop        = nested ? t.NestedSectionTopSpacing          : t.SectionTopSpacing,
            OuterBottom     = nested ? t.NestedSectionBottomSpacing       : t.SectionBottomSpacing,
            OuterLeft       = nested ? t.NestedSectionLeftSpacing         : t.SectionLeftSpacing,
            OuterRight      = nested ? t.NestedSectionRightSpacing        : t.SectionRightSpacing,
            ContentTop      = nested ? t.NestedSectionContentTopSpacing    : t.SectionContentTopSpacing,
            ContentBottom   = nested ? t.NestedSectionContentBottomSpacing : t.SectionContentBottomSpacing,
            HeaderFontSize  = nested ? t.NestedSectionHeaderFontSize      : t.SectionHeaderFontSize,
            BorderThickness = nested ? t.NestedSectionBorderThickness     : t.SectionBorderThickness,
            HeaderSeparator = nested ? t.NestedSectionHeaderSeparator     : t.SectionHeaderSeparator,
        };

        /// <summary>Foldable section card. Pass <paramref name="error"/> true to render the card in its themed validation-error chrome. <paramref name="warning"/> picks the warning chrome when not in error. Error wins on conflict.</summary>
        public void Section(string title, ref bool expanded, Action body,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false,
            string helpKey = null)
        {
            var t = Theme;
            var L = ResolveSectionLayout(t, nested);
            var colors = ResolveSectionColors(t, error, warning);





            Rect _helpPreMarker = default;
            bool _helpKeyActive = !string.IsNullOrEmpty(helpKey);
            if (_helpKeyActive)
                _helpPreMarker = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                    ThemedPrimitives.FullWidthRow(0f));





            Rect headerBand = default;
            if (_helpKeyActive)
            {
                headerBand = new Rect(
                    _helpPreMarker.x + L.OuterLeft,
                    _helpPreMarker.y + L.OuterTop,
                    Mathf.Max(0f, _helpPreMarker.width - L.OuterLeft - L.OuterRight),
                    L.HeaderHeight);
                TryHandleHelpClickAtRect(headerBand, L.HeaderPadR, helpKey);
            }





            GUILayout.Space(L.OuterTop);

            BeginOuterHorizontal(L.OuterLeft, L.OuterRight, out bool wrapped);

            ThemedPrimitives.Section(title, ref expanded, body,
                L.HeaderHeight,
                L.HeaderPadL, L.HeaderPadR,
                L.ContentPadL, L.ContentPadR,
                 0f,
                radius: t.SectionRadius,
                bgColor: colors.Body,
                borderColor: colors.Border,
                headerBandColor: colors.Header,
                headerLabelColor: colors.HeaderText,
                headerLabelFontSize: L.HeaderFontSize,
                arrowColor: t.SectionArrowColor,
                arrowFontSize: t.ArrowFontSize,
                outlined: outlined,
                foldedGutter: ResolveGutter(foldedGutter, nested, t),
                foldoutArrowWidth: t.FoldoutArrowWidth,
                contentTopSpacing: L.ContentTop,
                contentBottomSpacing: L.ContentBottom,
                bottomSpacing: 0f,
                borderThickness: L.BorderThickness,
                drawHeaderSeparator: L.HeaderSeparator);

            EndOuterHorizontal(wrapped, L.OuterRight);

            if (_helpKeyActive)
                PaintHelpButton(headerBand, L.HeaderPadR, helpKey);

            GUILayout.Space(L.OuterBottom);
        }

        /// <summary>Section with a caller-painted body callback. Pass <paramref name="error"/> true to render the card in its themed validation-error chrome. <paramref name="warning"/> picks the warning chrome when not in error. Error wins on conflict.</summary>
        public void CustomSection(string title, ref bool expanded,
            Action<Rect> paintBody,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false,
            string helpKey = null)
        {
            var t = Theme;
            var L = ResolveSectionLayout(t, nested);
            var colors = ResolveSectionColors(t, error, warning);


            Rect _helpPreMarker = default;
            bool _helpKeyActive = !string.IsNullOrEmpty(helpKey);
            if (_helpKeyActive)
                _helpPreMarker = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                    ThemedPrimitives.FullWidthRow(0f));




            Rect headerBand = default;
            if (_helpKeyActive)
            {
                headerBand = new Rect(
                    _helpPreMarker.x + L.OuterLeft,
                    _helpPreMarker.y + L.OuterTop,
                    Mathf.Max(0f, _helpPreMarker.width - L.OuterLeft - L.OuterRight),
                    L.HeaderHeight);
                TryHandleHelpClickAtRect(headerBand, L.HeaderPadR, helpKey);
            }

            GUILayout.Space(L.OuterTop);

            BeginOuterHorizontal(L.OuterLeft, L.OuterRight, out bool wrapped);

            ThemedPrimitives.CustomSection(title, ref expanded, paintBody,
                L.HeaderHeight,
                L.HeaderPadL, L.HeaderPadR,
                L.ContentPadL, L.ContentPadR,
                 0f,
                radius: t.SectionRadius,
                bgColor: colors.Body,
                borderColor: colors.Border,
                headerBandColor: colors.Header,
                headerLabelColor: colors.HeaderText,
                headerLabelFontSize: L.HeaderFontSize,
                arrowColor: t.SectionArrowColor,
                arrowFontSize: t.ArrowFontSize,
                bodyMinHeight: t.ButtonHeight,
                outlined: outlined,
                foldedGutter: ResolveGutter(foldedGutter, nested, t),
                foldoutArrowWidth: t.FoldoutArrowWidth,
                contentTopSpacing: L.ContentTop,
                contentBottomSpacing: L.ContentBottom,
                bottomSpacing: 0f,
                borderThickness: L.BorderThickness,
                drawHeaderSeparator: L.HeaderSeparator);

            EndOuterHorizontal(wrapped, L.OuterRight);

            if (_helpKeyActive)
                PaintHelpButton(headerBand, L.HeaderPadR, helpKey);

            GUILayout.Space(L.OuterBottom);
        }

        static float ResolveGutter(float? explicitValue, bool nested, EditorTheme t)
        {
            if (explicitValue.HasValue) return explicitValue.Value;
            if (nested)
                return t.NestedSectionGutterEnabled ? t.NestedSectionGutterHeight : 0f;
            return t.SectionGutterEnabled ? t.SectionGutterHeight : 0f;
        }

        /// <summary>Returns the height a rect-based foldable Section consumes.</summary>
        public float SectionHeight(bool expanded, float bodyHeight,
            bool nested = false, float? foldedGutter = null)
        {
            var t = Theme;
            var L = ResolveSectionLayout(t, nested);
            return ThemedPrimitives.SectionHeight(expanded, bodyHeight,
                L.HeaderHeight, L.OuterTop,
                ResolveGutter(foldedGutter, nested, t),
                L.OuterBottom, L.ContentTop, L.ContentBottom,
                outlined: true,
                borderThickness: L.BorderThickness);
        }

        /// <summary>Rect-based foldable Section. Pass <paramref name="error"/> true to render the card in its themed validation-error chrome. <paramref name="warning"/> picks the warning chrome when not in error. Error wins on conflict. A non-empty <paramref name="helpKey"/> adds the help button to the header, as the layout Section does.</summary>
        public float Section(Rect position, string title, ref bool expanded,
            float bodyHeight, Action<Rect> body,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false,
            string helpKey = null)
        {
            var t = Theme;
            var L = ResolveSectionLayout(t, nested);
            var colors = ResolveSectionColors(t, error, warning);


            bool helpKeyActive = !string.IsNullOrEmpty(helpKey);
            var headerBand = new Rect(position.x, position.y + L.OuterTop, position.width, L.HeaderHeight);
            if (helpKeyActive)
                TryHandleHelpClickAtRect(headerBand, L.HeaderPadR, helpKey);

            float consumed = ThemedPrimitives.Section(position, title, ref expanded,
                bodyHeight, body,
                L.HeaderHeight,
                L.HeaderPadL, L.HeaderPadR,
                L.ContentPadL, L.ContentPadR,
                L.OuterTop,
                radius: t.SectionRadius,
                bgColor: colors.Body,
                borderColor: colors.Border,
                headerBandColor: colors.Header,
                headerLabelColor: colors.HeaderText,
                headerLabelFontSize: L.HeaderFontSize,
                arrowColor: t.SectionArrowColor,
                arrowFontSize: t.ArrowFontSize,
                outlined: outlined,
                foldedGutter: ResolveGutter(foldedGutter, nested, t),
                foldoutArrowWidth: t.FoldoutArrowWidth,
                bottomSpacing: L.OuterBottom,
                contentTopSpacing: L.ContentTop,
                contentBottomSpacing: L.ContentBottom,
                borderThickness: L.BorderThickness,
                drawHeaderSeparator: L.HeaderSeparator);

            if (helpKeyActive)
                PaintHelpButton(headerBand, L.HeaderPadR, helpKey);

            return consumed;
        }

        /// <summary>Rect-based <see cref="CustomSection(string, ref bool, Action{Rect}, bool, bool, float?, bool, bool)"/>.</summary>
        public float CustomSection(Rect position, string title, ref bool expanded,
            float bodyHeight, Action<Rect> paintBody,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false)
        {
            return Section(position, title, ref expanded,
                bodyHeight, paintBody, nested, outlined, foldedGutter, error, warning);
        }

        /// <summary>
        /// Renders a property through its CustomPropertyDrawer using an
        /// explicitly-reserved rect, avoiding GUILayout indent stacking.
        /// </summary>
        public void DrawerPropertyField(SerializedProperty prop, GUIContent label)
        {
            float height = EditorGUI.GetPropertyHeight(prop, label, includeChildren: true);
            var rect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none, ThemedPrimitives.FullWidthRow(height));
            EditorGUI.PropertyField(rect, prop, label, includeChildren: true);
        }

        /// <summary>Headerless rounded card cluster of rows. Pass <paramref name="overrideBackground"/> or <paramref name="overrideBorder"/> non-null to supersede the theme's color for this one call. Pass <paramref name="error"/> true to render the box in its themed validation-error chrome. <paramref name="warning"/> picks the warning chrome when not in error. Error wins on conflict. <paramref name="overrideOuterTop"/> supersedes the space above the box, which zero closes so the box can sit flush under whatever the caller drew above it.</summary>
        public void HeadlessBox(Action body,
            bool nested = false, bool outlined = true,
            Color? overrideBackground = null, Color? overrideBorder = null,
            bool error = false, bool warning = false,
            float? overrideContentX = null,
            Action<Rect> overlay = null,
            float? overrideOuterTop = null)
        {
            var t = Theme;
            float contentL      = overrideContentX ?? (nested ? t.NestedHeadlessBoxContentLeftSpacing : t.HeadlessBoxContentLeftSpacing);
            float contentTop    = nested ? t.NestedHeadlessBoxContentTopSpacing    : t.HeadlessBoxContentTopSpacing;
            float contentBottom = nested ? t.NestedHeadlessBoxContentBottomSpacing : t.HeadlessBoxContentBottomSpacing;
            float outerTop      = overrideOuterTop
                                  ?? (nested ? t.NestedHeadlessBoxTopSpacing       : t.HeadlessBoxTopSpacing);
            float outerBottom   = nested ? t.NestedHeadlessBoxBottomSpacing        : t.HeadlessBoxBottomSpacing;
            float outerLeft     = nested ? t.NestedHeadlessBoxLeftSpacing          : t.HeadlessBoxLeftSpacing;
            float outerRight    = nested ? t.NestedHeadlessBoxRightSpacing         : t.HeadlessBoxRightSpacing;

            Color bg = error   ? t.HeadlessBoxErrorBackground
                     : warning ? t.HeadlessBoxWarningBackground
                     :           t.HeadlessBoxBackground;
            Color border = error   ? t.HeadlessBoxErrorBorder
                         : warning ? t.HeadlessBoxWarningBorder
                         :           t.HeadlessBoxBorder;




            GUILayout.Space(outerTop);

            BeginOuterHorizontal(outerLeft, outerRight, out bool wrapped);

            ThemedPrimitives.HeadlessBox(body,
                contentL, contentTop, contentBottom,  0f,
                radius: t.HeadlessBoxRadius,
                bgColor: overrideBackground ?? bg,
                borderColor: overrideBorder ?? border,
                outlined: outlined,
                borderThickness: t.HeadlessBoxBorderThickness,
                overlay: overlay);

            EndOuterHorizontal(wrapped, outerRight);

            GUILayout.Space(outerBottom);
        }

        /// <summary>Returns the height a rect-based HeadlessBox consumes.</summary>
        public float HeadlessBoxHeight(float bodyHeight, bool nested = false)
        {
            var t = Theme;
            float contentTop    = nested ? t.NestedHeadlessBoxContentTopSpacing    : t.HeadlessBoxContentTopSpacing;
            float contentBottom = nested ? t.NestedHeadlessBoxContentBottomSpacing : t.HeadlessBoxContentBottomSpacing;
            float outerSpacing  = nested ? t.NestedHeadlessBoxTopSpacing           : t.HeadlessBoxTopSpacing;
            float bottomSpacing = nested ? t.NestedHeadlessBoxBottomSpacing        : t.HeadlessBoxBottomSpacing;
            return ThemedPrimitives.HeadlessBoxHeight(bodyHeight, contentTop, contentBottom, outerSpacing, bottomSpacing,
                outlined: true,
                borderThickness: t.HeadlessBoxBorderThickness);
        }

        /// <summary>Rect-based HeadlessBox. Pass <paramref name="overrideBackground"/> or <paramref name="overrideBorder"/> non-null to supersede the theme's color for this one call. The <paramref name="overrideContentX"/> / <paramref name="overrideContentTop"/> / <paramref name="overrideContentBottom"/> / <paramref name="overrideOuterSpacing"/> / <paramref name="overrideBottomSpacing"/> params likewise supersede the theme's padding for this one call when non-null. Pass <paramref name="error"/> true to render the box in its themed validation-error chrome. <paramref name="warning"/> picks the warning chrome when not in error. Error wins on conflict.</summary>
        /// <param name="position">Outer rect to lay the box into.</param>
        /// <param name="bodyHeight">Height of the body content the callback paints.</param>
        /// <param name="body">Receives the padded inner rect.</param>
        /// <param name="nested">True selects the nested padding token set.</param>
        /// <param name="outlined">False paints a fill-only box with no border rim.</param>
        /// <param name="overrideBackground">Per-call fill color, or null for the theme value.</param>
        /// <param name="overrideBorder">Per-call border color, or null for the theme value.</param>
        /// <param name="overrideContentX">Per-call inner horizontal padding (both sides), or null for the theme value.</param>
        /// <param name="overrideContentTop">Per-call inner top padding, or null for the theme value.</param>
        /// <param name="overrideContentBottom">Per-call inner bottom padding, or null for the theme value.</param>
        /// <param name="overrideOuterSpacing">Per-call outer top margin, or null for the theme value.</param>
        /// <param name="overrideBottomSpacing">Per-call outer bottom margin, or null for the theme value.</param>
        /// <param name="error">Render in error chrome.</param>
        /// <param name="warning">Render in warning chrome when not in error.</param>
        /// <returns>Total height consumed.</returns>
        public float HeadlessBox(Rect position, float bodyHeight, Action<Rect> body,
            bool nested = false, bool outlined = true,
            Color? overrideBackground = null, Color? overrideBorder = null,
            float? overrideContentX = null, float? overrideContentTop = null,
            float? overrideContentBottom = null, float? overrideOuterSpacing = null,
            float? overrideBottomSpacing = null, float? overrideRadius = null,
            float? overrideBorderThickness = null,
            bool error = false, bool warning = false,
            Action<Rect> overlay = null)
        {
            var t = Theme;
            float contentL      = overrideContentX      ?? (nested ? t.NestedHeadlessBoxContentLeftSpacing   : t.HeadlessBoxContentLeftSpacing);
            float contentTop    = overrideContentTop     ?? (nested ? t.NestedHeadlessBoxContentTopSpacing    : t.HeadlessBoxContentTopSpacing);
            float contentBottom = overrideContentBottom  ?? (nested ? t.NestedHeadlessBoxContentBottomSpacing : t.HeadlessBoxContentBottomSpacing);
            float outerSpacing  = overrideOuterSpacing   ?? (nested ? t.NestedHeadlessBoxTopSpacing           : t.HeadlessBoxTopSpacing);
            float bottomSpacing = overrideBottomSpacing  ?? (nested ? t.NestedHeadlessBoxBottomSpacing        : t.HeadlessBoxBottomSpacing);

            Color bg = error   ? t.HeadlessBoxErrorBackground
                     : warning ? t.HeadlessBoxWarningBackground
                     :           t.HeadlessBoxBackground;
            Color border = error   ? t.HeadlessBoxErrorBorder
                         : warning ? t.HeadlessBoxWarningBorder
                         :           t.HeadlessBoxBorder;

            return ThemedPrimitives.HeadlessBox(position, bodyHeight, body,
                contentL, contentTop, contentBottom, outerSpacing,
                radius: overrideRadius ?? t.HeadlessBoxRadius,
                bgColor: overrideBackground ?? bg,
                borderColor: overrideBorder ?? border,
                outlined: outlined,
                bottomSpacing: bottomSpacing,
                borderThickness: overrideBorderThickness ?? t.HeadlessBoxBorderThickness,
                overlay: overlay);
        }





        /// <summary>Themed field row routed by property type.</summary>
        public void Field(SerializedProperty prop, string label, Color tierBarColor)
        {
            var rect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none, ThemedPrimitives.FullWidthRow(FieldHeight(prop)));
            Field(rect, prop, label, tierBarColor);
        }

        /// <summary>Returns the row height for a rect-based Field.</summary>
        public float FieldHeight(SerializedProperty prop)
        {
            var t = Theme;
            return ThemedPrimitives.FieldRowHeight(prop,
                t.FieldHeightPadding, t.RowVerticalPadding);
        }

        /// <summary>Rect-based Field with optional suffix label.</summary>
        public float Field(Rect position, SerializedProperty prop,
            string label, Color tierBarColor, string suffix = null,
            TextAnchor numberAlignment = TextAnchor.MiddleLeft)
        {
            var t = Theme;
            return ThemedPrimitives.Field(position, prop, label, suffix,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                fieldBgColor: t.FieldBackground, fieldBorderColor: t.FieldBorder,
                fieldInsetShadowColor: t.FieldInsetShadowColor,
                fieldInsetGradientLevel: t.FieldInsetGradientLevel,
                fieldRadius: t.FieldRadius,
                fieldBorderThickness: t.FieldBorderThickness,
                fieldTextColor: t.FieldTextColor, fieldFontSize: t.FieldFontSize,
                subctrlBg: t.PopupBackground, subctrlBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                checkboxSize: t.CheckboxSize,
                checkboxRadius: t.CheckboxRadius,
                checkboxDotInset: t.CheckboxDotInset,
                checkboxOffBg: t.CheckboxOffBackground,
                checkboxOffBorder: t.CheckboxOffBorder,
                checkboxOffBorderHover: t.CheckboxOffBorderHover,
                checkboxOnBg: t.CheckboxOnBackground,
                checkboxOnBorder: t.CheckboxOnBorder,
                checkboxOnBorderHover: t.CheckboxOnBorderHover,
                checkboxDotColor: t.CheckboxDotColor,
                selectionBorder: t.SelectionBorder,
                sliderTrackHeight: t.SliderTrackHeight,
                sliderHandleSize: t.SliderHandleSize,
                sliderValueWidth: t.SliderValueWidth,
                sliderValueGap: t.SliderValueGap,
                sliderFloatDecimals: t.SliderFloatDecimals,
                sliderTrackColor: t.SliderTrackColor,
                sliderFillColor: t.SliderFillColor,
                sliderInsetShadowColor: t.SliderInsetShadowColor,
                sliderHandleBorder: t.SliderHandleBorder,
                sliderHandleFill: t.SliderHandleFill,
                vectorAxisLabelWidth: t.VectorAxisLabelWidth,
                vectorComponentGap: t.VectorComponentGap,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                suffixColor: t.SubtitleText,
                objectFieldBgColor: t.ObjectFieldBackground,
                objectFieldBorderColor: t.ObjectFieldBorder,
                objectFieldRadius: t.ObjectFieldRadius,
                objectFieldBorderThickness: t.ObjectFieldBorderThickness,
                objectFieldSuppressNativeChrome: t.ObjectFieldSuppressNativeChrome,
                disabledLabelColor: t.DisabledText,
                disabledOverlayColor: t.DisabledOverlay,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                selectedLabelColor: t.SelectedLabel,
                popupBorderThickness: t.PopupBorderThickness,
                checkboxBorderThickness: t.CheckboxBorderThickness,
                numberAlignment: numberAlignment);
        }

        /// <summary>Enum as a segmented toggle row.</summary>
        public void SegmentedRowField(SerializedProperty enumProp,
            string label, Color tierBarColor)
        {
            var t = Theme;
            ThemedPrimitives.SegmentedRowField(enumProp, label,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0);
        }

        /// <summary>
        /// Enum segmented-row picker with caller-supplied display order.
        /// Project facades typically wrap this with a project-flavored
        /// segment struct (e.g. <c>EnumSegment</c>) and convert before
        /// calling.
        /// </summary>
        public void SegmentedRowField(SerializedProperty enumProp,
            string label, Color tierBarColor,
            IReadOnlyList<(int ordinal, string label)> segments)
        {
            var t = Theme;
            ThemedPrimitives.SegmentedRowField(enumProp, label,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0,
                segments: segments);
        }

        /// <summary>Returns the row height for a rect-based SegmentedRowField.</summary>
        public float SegmentedRowFieldHeight()
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowFieldHeight(
                t.FieldHeightPadding, t.RowVerticalPadding);
        }

        /// <summary>Rect-based SegmentedRowField.</summary>
        public float SegmentedRowField(Rect position,
            SerializedProperty enumProp, string label, Color tierBarColor)
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowField(position, enumProp, label,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0);
        }

        /// <summary>Int-indexed segmented row (string[] options), SP path.</summary>
        public void SegmentedRowField(SerializedProperty intProp,
            string label, IReadOnlyList<string> options, Color tierBarColor)
        {
            var t = Theme;
            ThemedPrimitives.SegmentedRowField(intProp, label, options,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0);
        }

        /// <summary>Rect-based int-indexed segmented row (string[] options), SP path.</summary>
        public float SegmentedRowField(Rect position,
            SerializedProperty intProp, string label,
            IReadOnlyList<string> options, Color tierBarColor)
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowField(position, intProp, label, options,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0);
        }

        /// <summary>Bool-backed two-segment row, SP path. <paramref name="trueIndex"/> is the option index storing <c>true</c>.</summary>
        public void SegmentedRowField(SerializedProperty boolProp, string label,
            IReadOnlyList<string> options, int trueIndex, Color tierBarColor,
            string tooltip = null)
        {
            var t = Theme;
            float rowHeight = ThemedPrimitives.SegmentedRowFieldHeight(
                t.FieldHeightPadding, t.RowVerticalPadding);
            var position = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                ThemedPrimitives.FullWidthRow(rowHeight));
            SegmentedRowField(position, boolProp, label, options, trueIndex, tierBarColor, tooltip);
        }

        /// <summary>Rect-based bool-backed two-segment row, SP path. <paramref name="trueIndex"/> is the option index storing <c>true</c>.</summary>
        public float SegmentedRowField(Rect position,
            SerializedProperty boolProp, string label,
            IReadOnlyList<string> options, int trueIndex, Color tierBarColor,
            string tooltip = null)
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowField(position, boolProp, label, options, trueIndex,
                tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0,
                tooltipOverride: tooltip);
        }

        /// <summary>Rect-based enum segmented row with caller-supplied display order, SP path.</summary>
        public float SegmentedRowField(Rect position,
            SerializedProperty enumProp, string label, Color tierBarColor,
            IReadOnlyList<(int ordinal, string label)> segments)
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowField(position, enumProp, label,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0,
                segments: segments);
        }

        /// <summary>String-valued dropdown field.</summary>
        public void DropdownField(SerializedProperty prop, string label,
            IReadOnlyList<string> options, Color tierBarColor)
        {
            var t = Theme;
            ThemedPrimitives.DropdownField(prop, label, options,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor,
                arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>
        /// Enum dropdown with caller-supplied segment subset. Project
        /// facades convert their wrapper struct to the (int, string)
        /// tuple list before calling.
        /// </summary>
        public void EnumDropdownField(SerializedProperty enumProp, string label,
            IReadOnlyList<(int ordinal, string label)> segments, Color tierBarColor)
        {
            var t = Theme;
            ThemedPrimitives.EnumDropdownField(enumProp, label, segments,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor,
                arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>Int-indexed dropdown row.</summary>
        public void IntDropdownField(SerializedProperty prop, string label,
            IReadOnlyList<string> options, Color tierBarColor)
        {
            var t = Theme;
            ThemedPrimitives.IndexDropdownField(prop, label, options,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor,
                arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>Returns the row height for a rect-based DropdownField.</summary>
        public float DropdownFieldHeight()
        {
            return ThemedPrimitives.DropdownFieldHeight(Theme.RowVerticalPadding);
        }

        /// <summary>Rect-based DropdownField.</summary>
        public float DropdownField(Rect position, SerializedProperty prop,
            string label, IReadOnlyList<string> options, Color tierBarColor)
            => DropdownField(position, prop, label, options, tierBarColor, null);

        /// <summary>Rect-based DropdownField that shows a label for each entry in place of the value it saves.</summary>
        /// <param name="position">Row rect.</param>
        /// <param name="prop">The string property the picked value is written to.</param>
        /// <param name="label">Row label.</param>
        /// <param name="options">The values written to <paramref name="prop"/>, one per entry.</param>
        /// <param name="tierBarColor">Tier bar colour for the row.</param>
        /// <param name="displayLabels">
        /// Text shown for each entry, in the same order as <paramref name="options"/>. Null, or a list of a
        /// different length, shows the values themselves.
        /// </param>
        /// <returns>Height consumed.</returns>
        public float DropdownField(Rect position, SerializedProperty prop,
            string label, IReadOnlyList<string> options, Color tierBarColor,
            IReadOnlyList<string> displayLabels)
        {
            var t = Theme;
            return ThemedPrimitives.DropdownField(position, prop, label, options,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor,
                arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness,
                displayLabels: displayLabels);
        }

        /// <summary>Rect-based EnumDropdownField. Shares row chrome with <see cref="DropdownField(Rect, SerializedProperty, string, IReadOnlyList{string}, Color)"/>, so callers can use <see cref="DropdownFieldHeight"/> for the height query.</summary>
        public float EnumDropdownField(Rect position,
            SerializedProperty enumProp, string label,
            IReadOnlyList<(int ordinal, string label)> segments, Color tierBarColor)
        {
            var t = Theme;
            return ThemedPrimitives.EnumDropdownField(position, enumProp, label, segments,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor,
                arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>Read-only status row.</summary>
        /// <param name="grayed">
        /// False keeps the row at full contrast. Use it when the row carries a real value the
        /// user chose rather than inspector status text, which is what the grayed default reads as.
        /// </param>
        public void ReadOnlyTextRow(string label, string value, Color tierBarColor,
            TextAnchor valueAlignment = TextAnchor.MiddleLeft, bool grayed = true)
        {
            var t = Theme;
            ThemedPrimitives.ReadOnlyTextRow(label, value,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                valueColor: t.SubtitleText,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                valueAlignment: valueAlignment,
                grayed: grayed);
        }

        /// <summary>Returns the row height for a rect-based ReadOnlyTextRow.</summary>
        public float ReadOnlyTextRowHeight()
        {
            return ThemedPrimitives.ReadOnlyTextRowHeight(Theme.RowVerticalPadding);
        }

        /// <summary>Rect-based ReadOnlyTextRow.</summary>
        public float ReadOnlyTextRow(Rect position,
            string label, string value, Color tierBarColor)
        {
            var t = Theme;
            return ThemedPrimitives.ReadOnlyTextRow(position, label, value,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                valueColor: t.SubtitleText,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent);
        }

        /// <summary>Rect-based read-only row whose value column the caller paints.</summary>
        /// <param name="grayed">False keeps the row at full contrast, for a real value rather than status text.</param>
        public float ReadOnlyPaintedValueRow(Rect position,
            string label, Action<Rect> paintValue, Color tierBarColor, bool grayed = true)
        {
            var t = Theme;
            return ThemedPrimitives.ReadOnlyPaintedValueRow(position, label, paintValue,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                grayed: grayed);
        }

        /// <summary>
        /// Paints the canonical composite-foldout disclosure header. Optional
        /// overrides are local to this call and fall back to the shared
        /// Composite Foldout theme tokens.
        /// </summary>
        public bool CompositeFoldoutHeader(Rect position, string title, bool expanded,
            bool error = false, bool warning = false,
            Color? overrideLabelColor = null, Color? overrideArrowColor = null,
            int overrideLabelFontSize = -1, int overrideArrowFontSize = -1,
            float overrideArrowWidth = -1f, float overrideArrowLeftSpacing = -1f,
            float overrideArrowLabelGap = -1f, bool? overrideBold = null)
        {
            var t = Theme;
            position = CompositeFoldoutContentRect(position, t);
            Color labelColor = overrideLabelColor
                ?? ResolveCompositeFoldoutLabelColor(t, error, warning);
            Color arrowColor = overrideArrowColor
                ?? ResolveCompositeFoldoutArrowColor(t, error, warning);

            return ThemedPrimitives.DisclosureHeader(position, title, expanded,
                labelColor,
                overrideLabelFontSize >= 0 ? overrideLabelFontSize : t.CompositeFoldoutLabelFontSize,
                overrideBold == true ? FontStyle.Bold : FontStyle.Normal,
                arrowColor,
                overrideArrowFontSize >= 0 ? overrideArrowFontSize : t.CompositeFoldoutArrowFontSize,
                overrideArrowWidth >= 0f ? overrideArrowWidth : t.CompositeFoldoutArrowWidth,
                overrideArrowLeftSpacing >= 0f ? overrideArrowLeftSpacing : t.CompositeFoldoutArrowLeftSpacing,
                overrideArrowLabelGap >= 0f ? overrideArrowLabelGap : t.CompositeFoldoutArrowLabelGap);
        }

        static Color ResolveCompositeFoldoutLabelColor(EditorTheme theme,
            bool error, bool warning)
            => error ? theme.CompositeFoldoutErrorText
                : warning ? theme.CompositeFoldoutWarningText
                : theme.CompositeFoldoutLabelColor;

        static Color ResolveCompositeFoldoutArrowColor(EditorTheme theme,
            bool error, bool warning)
            => error ? theme.CompositeFoldoutErrorArrowColor
                : warning ? theme.CompositeFoldoutWarningArrowColor
                : theme.CompositeFoldoutArrowColor;

        static Rect CompositeFoldoutContentRect(Rect position, EditorTheme theme)
        {
            float left = Mathf.Max(0f, theme.CompositeFoldoutLeftSpacing);
            float right = Mathf.Max(0f, theme.CompositeFoldoutRightSpacing);
            position.x += left;
            position.width = Mathf.Max(0f, position.width - left - right);
            return position;
        }

        /// <summary>Leaf-chrome foldout row for a nested serialized class or struct. Pass <paramref name="error"/> / <paramref name="warning"/> to tint the label + arrow (error wins on conflict).</summary>
        public void CompositeFoldout(SerializedProperty prop,
            string title, string subtitle, ref bool expanded,
            Color tierBarColor, bool withLine = true,
            bool error = false, bool warning = false,
            string helpKey = null,
            Color? overrideLabelColor = null, Color? overrideArrowColor = null,
            int overrideLabelFontSize = -1, int overrideArrowFontSize = -1,
            float overrideArrowWidth = -1f, float overrideArrowLeftSpacing = -1f,
            float overrideArrowLabelGap = -1f)
        {
            var t = Theme;
            var rect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                ThemedPrimitives.FullWidthRow(CompositeFoldoutHeight(subtitle, expanded, withLine)));
            Rect contentRect = CompositeFoldoutContentRect(rect, t);




            if (helpKey != null)
                TryHandleHelpClickAtRect(contentRect,  0f, helpKey);

            CompositeFoldout(rect, prop, title, subtitle, ref expanded, tierBarColor, withLine,
                error, warning, overrideLabelColor, overrideArrowColor,
                overrideLabelFontSize, overrideArrowFontSize, overrideArrowWidth,
                overrideArrowLeftSpacing, overrideArrowLabelGap);

            if (helpKey != null)
                PaintHelpButton(contentRect,  0f, helpKey);
        }

        /// <summary>Returns the height a rect-based composite foldout consumes.</summary>
        public float CompositeFoldoutHeight(string subtitle, bool expanded, bool withLine = true)
        {
            var t = Theme;
            return ThemedPrimitives.CompositeFoldoutHeight(subtitle, expanded, withLine,
                subtitleFontSize: t.NestedTitleSubtitleFontSize,
                hairlineHeight: t.NestedTitleHairlineHeight,
                fieldHeightPad: t.FieldHeightPadding,
                rowVerticalPadding: t.RowVerticalPadding,
                topSpacing: t.CompositeFoldoutTopSpacing,
                bottomSpacing: t.CompositeFoldoutBottomSpacing);
        }

        /// <summary>Rect-based composite foldout. Pass <paramref name="error"/> / <paramref name="warning"/> to tint the label + arrow (error wins on conflict).</summary>
        public float CompositeFoldout(Rect position, SerializedProperty prop,
            string title, string subtitle, ref bool expanded,
            Color tierBarColor, bool withLine = true,
            bool error = false, bool warning = false,
            Color? overrideLabelColor = null, Color? overrideArrowColor = null,
            int overrideLabelFontSize = -1, int overrideArrowFontSize = -1,
            float overrideArrowWidth = -1f, float overrideArrowLeftSpacing = -1f,
            float overrideArrowLabelGap = -1f)
        {
            var t = Theme;
            Rect contentPosition = CompositeFoldoutContentRect(position, t);

            Color labelColor = overrideLabelColor
                ?? ResolveCompositeFoldoutLabelColor(t, error, warning);
            Color arrowColor = overrideArrowColor
                ?? ResolveCompositeFoldoutArrowColor(t, error, warning);





            float predictedHeight = CompositeFoldoutHeight(subtitle, expanded, withLine);
            var earlyHitRect = new Rect(contentPosition.x, contentPosition.y,
                contentPosition.width, predictedHeight);
            EditorPropertyContextMenu.Handle(earlyHitRect, prop);

            float consumed = ThemedPrimitives.CompositeFoldout(contentPosition, prop, title, subtitle, ref expanded,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: labelColor,
                labelFontSize: overrideLabelFontSize >= 0
                    ? overrideLabelFontSize : t.CompositeFoldoutLabelFontSize,
                subtitleColor: t.SubtitleText,
                subtitleFontSize: t.NestedTitleSubtitleFontSize,
                hairlineColor: t.NestedTitleHairlineColor,
                hairlineHeight: t.NestedTitleHairlineHeight,
                arrowColor: arrowColor,
                arrowFontSize: overrideArrowFontSize >= 0
                    ? overrideArrowFontSize : t.CompositeFoldoutArrowFontSize,
                foldoutArrowWidth: overrideArrowWidth >= 0f
                    ? overrideArrowWidth : t.CompositeFoldoutArrowWidth,
                foldoutArrowLeftSpacing: overrideArrowLeftSpacing >= 0f
                    ? overrideArrowLeftSpacing : t.CompositeFoldoutArrowLeftSpacing,
                foldoutArrowLabelGap: overrideArrowLabelGap >= 0f
                    ? overrideArrowLabelGap : t.CompositeFoldoutArrowLabelGap,
                prefabOverrideColor: t.PrefabOverrideStripe,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct: t.PrefabOverrideStripeHeightPct,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledLabelColor: t.DisabledText,
                selectedLabelColor: t.SelectedLabel,
                withLine: withLine,
                topSpacing: t.CompositeFoldoutTopSpacing,
                bottomSpacing: t.CompositeFoldoutBottomSpacing);

            return consumed;
        }

        /// <summary>Compatibility alias for <see cref="CompositeFoldout(SerializedProperty,string,string,ref bool,Color,bool,bool,bool,string)"/>.</summary>
        [Obsolete("Use CompositeFoldout.")]
        public void Foldout(SerializedProperty prop, string title, string subtitle,
            ref bool expanded, Color tierBarColor, bool withLine = true,
            bool error = false, bool warning = false, string helpKey = null)
            => CompositeFoldout(prop, title, subtitle, ref expanded, tierBarColor,
                withLine, error, warning, helpKey);

        /// <summary>Compatibility alias for <see cref="CompositeFoldoutHeight"/>.</summary>
        [Obsolete("Use CompositeFoldoutHeight.")]
        public float FoldoutHeight(string subtitle, bool expanded, bool withLine = true)
            => CompositeFoldoutHeight(subtitle, expanded, withLine);

        /// <summary>Compatibility alias for the rect-based <see cref="CompositeFoldout(Rect,SerializedProperty,string,string,ref bool,Color,bool,bool,bool)"/>.</summary>
        [Obsolete("Use CompositeFoldout.")]
        public float Foldout(Rect position, SerializedProperty prop, string title,
            string subtitle, ref bool expanded, Color tierBarColor,
            bool withLine = true, bool error = false, bool warning = false)
            => CompositeFoldout(position, prop, title, subtitle, ref expanded,
                tierBarColor, withLine, error, warning);





        /// <summary>
        /// Themed flat button. Per-call overrides (border, fill states,
        /// label color, radius, border thickness) supersede the
        /// corresponding theme value when non-null. Use case: a Delete
        /// button rendered with a red rim without forcing a project-wide
        /// theme change, pass <c>overrideBorder: Color.red</c>.
        /// </summary>
        public void Button(string label, Action onClick,
            int radius = UseThemeDefault, float horizontalIndent = -1f,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            float? overrideBorderThickness = null,
            Color? overrideDisabledBorder = null)
        {
            var t = Theme;
            int resolvedRadius = radius == UseThemeDefault ? t.ButtonRadius : radius;
            float resolvedIndent = ResolveButtonIndent(horizontalIndent, NoSubTypeIndent, inline: false);

            ThemedPrimitives.Button(label, onClick,
                height: t.ButtonHeight,
                radius: resolvedRadius,
                borderThickness: overrideBorderThickness ?? t.ButtonBorderThickness,
                bgColor: overrideNormalBg ?? t.ButtonBackground,
                bgHoverColor: overrideHoverBg ?? t.ButtonBackgroundHover,
                bgDownColor: overrideDownBg ?? t.ButtonBackgroundDown,
                borderColor: overrideBorder ?? t.ButtonBorderColor,
                labelColor: overrideLabelColor ?? t.ButtonLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: overrideDisabledBorder ?? t.DisabledButtonBorder,
                verticalGutter: t.ButtonVerticalGutter,
                horizontalIndent: resolvedIndent);
        }

        /// <summary>Returns the height a button row consumes including the gutter.</summary>
        public float ButtonRowHeight()
        {
            var t = Theme;
            return t.ButtonHeight + t.ButtonVerticalGutter * 2f;
        }

        /// <summary>
        /// Themed square button (inline icon action: undo / refresh / "..." / etc.).
        /// Width = height = <c>SquareButtonSize</c>. Reuses the standard Button
        /// color tokens. Layout variant: allocates a square via <c>GUILayoutUtility.GetRect</c>.
        /// </summary>
        public void SquareButton(GUIContent content, Action onClick,
            float? overrideSize = null,
            int? overrideRadius = null,
            float? overrideBorderThickness = null,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            Color? overrideDisabledBorder = null,
            float verticalGutter = 0f,
            int? overrideLabelFontSize = null)
        {
            var t = Theme;
            ThemedPrimitives.SquareButton(content, onClick,
                size: overrideSize ?? t.SquareButtonSize,
                radius: overrideRadius ?? t.SquareButtonRadius,
                borderThickness: overrideBorderThickness ?? t.SquareButtonBorderThickness,
                bgColor: overrideNormalBg ?? t.ButtonBackground,
                bgHoverColor: overrideHoverBg ?? t.ButtonBackgroundHover,
                bgDownColor: overrideDownBg ?? t.ButtonBackgroundDown,
                borderColor: overrideBorder ?? t.ButtonBorderColor,
                labelColor: overrideLabelColor ?? t.ButtonLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: overrideDisabledBorder ?? t.DisabledButtonBorder,
                verticalGutter: verticalGutter,
                labelFontSize: overrideLabelFontSize ?? 0);
        }

        /// <summary>Rect-based themed square button. Anchors size×size at <paramref name="position"/>.x/.y (offset vertically by <paramref name="verticalGutter"/>).</summary>
        public float SquareButton(Rect position, GUIContent content, Action onClick,
            float? overrideSize = null,
            int? overrideRadius = null,
            float? overrideBorderThickness = null,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            Color? overrideDisabledBorder = null,
            float verticalGutter = 0f,
            int? overrideLabelFontSize = null)
        {
            var t = Theme;
            return ThemedPrimitives.SquareButton(position, content, onClick,
                size: overrideSize ?? t.SquareButtonSize,
                radius: overrideRadius ?? t.SquareButtonRadius,
                borderThickness: overrideBorderThickness ?? t.SquareButtonBorderThickness,
                bgColor: overrideNormalBg ?? t.ButtonBackground,
                bgHoverColor: overrideHoverBg ?? t.ButtonBackgroundHover,
                bgDownColor: overrideDownBg ?? t.ButtonBackgroundDown,
                borderColor: overrideBorder ?? t.ButtonBorderColor,
                labelColor: overrideLabelColor ?? t.ButtonLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: overrideDisabledBorder ?? t.DisabledButtonBorder,
                verticalGutter: verticalGutter,
                labelFontSize: overrideLabelFontSize ?? 0);
        }

        /// <summary>Returns the side length of a SquareButton from the theme.</summary>
        public float SquareButtonSize()
        {
            var t = Theme;
            return t.SquareButtonSize;
        }

        /// <summary>Rect-based borderless icon/text button whose interaction state changes the icon color.</summary>
        public float BareButton(Rect position, GUIContent content, Action onClick,
            float? overrideSize = null, Color? overrideNormalIconColor = null,
            Color? overrideHoverIconColor = null, Color? overrideDownIconColor = null,
            Color? overrideDisabledIconColor = null, float? overrideIconScale = null,
            int? overrideLabelFontSize = null, float? overrideVerticalOffset = null)
        {
            var t = Theme;
            return ThemedPrimitives.BareButton(position, content, onClick,
                size: overrideSize ?? t.SquareButtonSize,
                normalIconColor: overrideNormalIconColor ?? t.BareButtonIconColor,
                hoverIconColor: overrideHoverIconColor ?? t.BareButtonIconColorHover,
                downIconColor: overrideDownIconColor ?? t.BareButtonIconColorDown,
                disabledIconColor: overrideDisabledIconColor ?? t.BareButtonIconColorDisabled,
                iconScale: overrideIconScale ?? t.BareButtonIconScale,
                labelFontSize: overrideLabelFontSize ?? 0,
                verticalOffset: overrideVerticalOffset ?? t.BareButtonIconVerticalOffset);
        }

        /// <summary>Resolves the current state color for a bare-button icon overlay.</summary>
        public Color BareButtonIconColorFor(Rect position)
        {
            var t = Theme;
            if (!GUI.enabled) return t.BareButtonIconColorDisabled;
            bool hovered = ThemedPrimitives.IsHovered(position);
            if (!hovered) return t.BareButtonIconColor;
            return GUIUtility.hotControl != 0
                ? t.BareButtonIconColorDown
                : t.BareButtonIconColorHover;
        }

        /// <summary>Rect-based Button with per-call overrides.</summary>
        public float Button(Rect position, string label, Action onClick,
            int radius = -1, float horizontalIndent = -1f,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            float? overrideBorderThickness = null,
            Color? overrideDisabledBorder = null)
        {
            var t = Theme;
            int resolvedRadius = radius < 0 ? t.ButtonRadius : radius;
            float resolvedIndent = ResolveButtonIndent(horizontalIndent, NoSubTypeIndent, inline: true);

            return ThemedPrimitives.Button(position, label, onClick,
                height: t.ButtonHeight,
                radius: resolvedRadius,
                borderThickness: overrideBorderThickness ?? t.ButtonBorderThickness,
                bgColor: overrideNormalBg ?? t.ButtonBackground,
                bgHoverColor: overrideHoverBg ?? t.ButtonBackgroundHover,
                bgDownColor: overrideDownBg ?? t.ButtonBackgroundDown,
                borderColor: overrideBorder ?? t.ButtonBorderColor,
                labelColor: overrideLabelColor ?? t.ButtonLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: overrideDisabledBorder ?? t.DisabledButtonBorder,
                verticalGutter: t.ButtonVerticalGutter,
                horizontalIndent: resolvedIndent);
        }

        /// <summary>Boolean-prop dynamic-label toggle button.</summary>
        public void ToggleButton(SerializedProperty prop,
            string onLabel, string offLabel, float horizontalIndent = -1f,
            Color? overrideOffBorder = null,
            Color? overrideOnBorder = null,
            Color? overrideOnLabelColor = null)
        {
            var t = Theme;
            float resolvedIndent = ResolveButtonIndent(
                horizontalIndent, t.ToggleButtonHorizontalIndent, inline: false);
            ThemedPrimitives.ToggleButton(prop, onLabel, offLabel,
                height: t.ButtonHeight,
                radius: t.ButtonRadius,
                borderThickness: t.ButtonBorderThickness,
                offBg: t.ToggleOffBackground,
                offBgHover: t.ToggleOffBackgroundHover,
                offBgDown: t.ToggleOffBackgroundDown,
                offBorder: overrideOffBorder ?? t.ToggleOffBorder,
                offLabelColor: t.ToggleOffLabelColor,
                onBg: t.ToggleOnBackground,
                onBgHover: t.ToggleOnBackgroundHover,
                onBgDown: t.ToggleOnBackgroundDown,
                onBorder: overrideOnBorder ?? t.ToggleOnBorder,
                onLabelColor: overrideOnLabelColor ?? t.ToggleOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                overrideReplaceBorder: t.PrefabOverrideButtonReplaceBorder,
                overrideTopStripe: t.PrefabOverrideButtonTopStripe,
                overrideBottomStripe: t.PrefabOverrideButtonBottomStripe,
                overrideStripeThickness: t.PrefabOverrideButtonStripeThickness,
                overrideStripeWidthPct: t.PrefabOverrideButtonStripeWidthPct,
                verticalGutter: t.ButtonVerticalGutter,
                horizontalIndent: resolvedIndent);
        }

        /// <summary>Action-backed toggle for NonSerialized state. <paramref name="width"/> &gt; 0 makes it a fixed-pixel inline button. <paramref name="height"/> &gt; 0 overrides theme height. <paramref name="verticalGutter"/> &ge; 0 overrides theme gutter.</summary>
        public void ToggleButton(string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter, float horizontalIndent = -1f,
            Color? overrideOffBorder = null,
            Color? overrideOnBorder = null,
            Color? overrideOnLabelColor = null,
            float width = 0f, float height = -1f,
            float verticalGutter = -1f)
        {
            var t = Theme;
            float resolvedIndent = ResolveButtonIndent(
                horizontalIndent, t.ToggleButtonHorizontalIndent, inline: width > 0f);
            float resolvedHeight = height > 0f ? height : t.ButtonHeight;
            float resolvedGutter = verticalGutter >= 0f ? verticalGutter : t.ButtonVerticalGutter;
            ThemedPrimitives.ToggleButton(onLabel, offLabel, getter, setter,
                height: resolvedHeight,
                radius: t.ButtonRadius,
                borderThickness: t.ButtonBorderThickness,
                offBg: t.ToggleOffBackground,
                offBgHover: t.ToggleOffBackgroundHover,
                offBgDown: t.ToggleOffBackgroundDown,
                offBorder: overrideOffBorder ?? t.ToggleOffBorder,
                offLabelColor: t.ToggleOffLabelColor,
                onBg: t.ToggleOnBackground,
                onBgHover: t.ToggleOnBackgroundHover,
                onBgDown: t.ToggleOnBackgroundDown,
                onBorder: overrideOnBorder ?? t.ToggleOnBorder,
                onLabelColor: overrideOnLabelColor ?? t.ToggleOnLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                verticalGutter: resolvedGutter,
                horizontalIndent: resolvedIndent,
                width: width);
        }

        /// <summary>Rect-based prop-backed toggle.</summary>
        public void ToggleButtonAt(Rect rect, SerializedProperty prop,
            string onLabel, string offLabel, float horizontalIndent = -1f)
        {
            var t = Theme;
            float resolvedIndent = ResolveButtonIndent(
                horizontalIndent, t.ToggleButtonHorizontalIndent, inline: true);
            ThemedPrimitives.ToggleButtonAt(rect, prop, onLabel, offLabel,
                radius: t.ButtonRadius,
                borderThickness: t.ButtonBorderThickness,
                offBg: t.ToggleOffBackground,
                offBgHover: t.ToggleOffBackgroundHover,
                offBgDown: t.ToggleOffBackgroundDown,
                offBorder: t.ToggleOffBorder,
                offLabelColor: t.ToggleOffLabelColor,
                onBg: t.ToggleOnBackground,
                onBgHover: t.ToggleOnBackgroundHover,
                onBgDown: t.ToggleOnBackgroundDown,
                onBorder: t.ToggleOnBorder,
                onLabelColor: t.ToggleOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                overrideReplaceBorder: t.PrefabOverrideButtonReplaceBorder,
                overrideTopStripe: t.PrefabOverrideButtonTopStripe,
                overrideBottomStripe: t.PrefabOverrideButtonBottomStripe,
                overrideStripeThickness: t.PrefabOverrideButtonStripeThickness,
                overrideStripeWidthPct: t.PrefabOverrideButtonStripeWidthPct,
                verticalGutter: t.ButtonVerticalGutter,
                horizontalIndent: resolvedIndent);
        }

        /// <summary>Rect-based action-backed toggle.</summary>
        public void ToggleButtonAt(Rect rect,
            string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter, float horizontalIndent = -1f)
        {
            var t = Theme;
            float resolvedIndent = ResolveButtonIndent(
                horizontalIndent, t.ToggleButtonHorizontalIndent, inline: true);
            ThemedPrimitives.ToggleButtonAt(rect, onLabel, offLabel, getter, setter,
                radius: t.ButtonRadius,
                borderThickness: t.ButtonBorderThickness,
                offBg: t.ToggleOffBackground,
                offBgHover: t.ToggleOffBackgroundHover,
                offBgDown: t.ToggleOffBackgroundDown,
                offBorder: t.ToggleOffBorder,
                offLabelColor: t.ToggleOffLabelColor,
                onBg: t.ToggleOnBackground,
                onBgHover: t.ToggleOnBackgroundHover,
                onBgDown: t.ToggleOnBackgroundDown,
                onBorder: t.ToggleOnBorder,
                onLabelColor: t.ToggleOnLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                verticalGutter: t.ButtonVerticalGutter,
                horizontalIndent: resolvedIndent);
        }

        /// <summary>Rect-based prop-backed toggle returning consumed height.</summary>
        public float ToggleButton(Rect position, SerializedProperty prop,
            string onLabel, string offLabel, float horizontalIndent = -1f)
        {
            var t = Theme;
            float resolvedIndent = ResolveButtonIndent(
                horizontalIndent, t.ToggleButtonHorizontalIndent, inline: true);
            return ThemedPrimitives.ToggleButton(position, prop, onLabel, offLabel,
                height: t.ButtonHeight,
                radius: t.ButtonRadius,
                borderThickness: t.ButtonBorderThickness,
                offBg: t.ToggleOffBackground,
                offBgHover: t.ToggleOffBackgroundHover,
                offBgDown: t.ToggleOffBackgroundDown,
                offBorder: t.ToggleOffBorder,
                offLabelColor: t.ToggleOffLabelColor,
                onBg: t.ToggleOnBackground,
                onBgHover: t.ToggleOnBackgroundHover,
                onBgDown: t.ToggleOnBackgroundDown,
                onBorder: t.ToggleOnBorder,
                onLabelColor: t.ToggleOnLabelColor,
                prefabOverrideColor: t.PrefabOverrideStripe,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                overrideReplaceBorder: t.PrefabOverrideButtonReplaceBorder,
                overrideTopStripe: t.PrefabOverrideButtonTopStripe,
                overrideBottomStripe: t.PrefabOverrideButtonBottomStripe,
                overrideStripeThickness: t.PrefabOverrideButtonStripeThickness,
                overrideStripeWidthPct: t.PrefabOverrideButtonStripeWidthPct,
                verticalGutter: t.ButtonVerticalGutter,
                horizontalIndent: resolvedIndent);
        }

        /// <summary>Rect-based action-backed toggle returning consumed height.</summary>
        public float ToggleButton(Rect position,
            string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter, float horizontalIndent = -1f)
        {
            var t = Theme;
            float resolvedIndent = ResolveButtonIndent(
                horizontalIndent, t.ToggleButtonHorizontalIndent, inline: true);
            return ThemedPrimitives.ToggleButton(position, onLabel, offLabel, getter, setter,
                height: t.ButtonHeight,
                radius: t.ButtonRadius,
                borderThickness: t.ButtonBorderThickness,
                offBg: t.ToggleOffBackground,
                offBgHover: t.ToggleOffBackgroundHover,
                offBgDown: t.ToggleOffBackgroundDown,
                offBorder: t.ToggleOffBorder,
                offLabelColor: t.ToggleOffLabelColor,
                onBg: t.ToggleOnBackground,
                onBgHover: t.ToggleOnBackgroundHover,
                onBgDown: t.ToggleOnBackgroundDown,
                onBorder: t.ToggleOnBorder,
                onLabelColor: t.ToggleOnLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                verticalGutter: t.ButtonVerticalGutter,
                horizontalIndent: resolvedIndent);
        }

        GUIStyle _segmentCellStyle;
        int _segmentCellStyleSize = int.MinValue;

        /// <summary>
        /// A single segmented-toggle cell using the shared <c>Segment</c> chrome
        /// (the same look as <see cref="SegmentedRowField(string, IReadOnlyList{string}, System.Func{int}, System.Action{int}, Color, string, string)"/>),
        /// painted at <paramref name="rect"/> with no row label or tier bar. Pull
        /// adjacent cells together with <paramref name="roundLeft"/> /
        /// <paramref name="roundRight"/> so shared edges stay square. Returns true on
        /// a left-click inside the rect. Honors <see cref="GUI.enabled"/>.
        /// </summary>
        /// <param name="rect">Cell rect.</param>
        /// <param name="label">Centered label text.</param>
        /// <param name="tooltip">Hover tooltip, or null.</param>
        /// <param name="on">True paints the selected (on) chrome variant.</param>
        /// <param name="roundLeft">Round the left corners (leftmost cell of a group).</param>
        /// <param name="roundRight">Round the right corners (rightmost cell of a group).</param>
        /// <param name="radius">Corner radius override. Null uses the theme's segment radius.</param>
        /// <param name="borderThickness">Border thickness override. Null uses the theme's segment thickness.</param>
        /// <param name="fontSize">Label font size override. Null uses the segment font size.</param>
        /// <returns>True on click.</returns>
        public bool SegmentCell(Rect rect, string label, string tooltip, bool on,
            bool roundLeft = true, bool roundRight = true,
            float? radius = null, float? borderThickness = null, int? fontSize = null)
        {
            var t = Theme;
            float r  = Mathf.Max(0f, radius ?? t.SegmentRadius);
            float bt = Mathf.Max(0f, borderThickness ?? t.SegmentBorderThickness);
            float tl = roundLeft ? r : 0f, bl = roundLeft ? r : 0f;
            float tr = roundRight ? r : 0f, br = roundRight ? r : 0f;

            Color bg     = on ? t.SegmentOnBackground      : t.SegmentOffBackground;
            Color bgHov  = on ? t.SegmentOnBackgroundHover : t.SegmentOffBackgroundHover;
            Color bgDown = on ? t.SegmentOnBackgroundDown  : t.SegmentOffBackgroundDown;
            Color border = on ? t.SegmentOnBorder          : t.SegmentOffBorder;
            Color lab    = on ? t.SegmentOnLabelColor      : t.SegmentOffLabelColor;

            int size = Mathf.Clamp(fontSize ?? OptionToggleButtonLabelFontSize, 6, 32);
            if (_segmentCellStyle == null || _segmentCellStyleSize != size)
            {
                _segmentCellStyle = new GUIStyle(EditorStyles.miniLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = false,
                    fontSize = size,
                    padding = new RectOffset(0, 0, 0, 0),
                };
                _segmentCellStyleSize = size;
            }
            _segmentCellStyle.normal.textColor = lab;

            ThemedPrimitives.PaintSegmentChrome(rect, bg, bgHov, bgDown, border,
                label, _segmentCellStyle, tl, tr, br, bl, bt, t.DisabledButtonBorder);

            if (!string.IsNullOrEmpty(tooltip) && Event.current.type == EventType.Repaint)
                GUI.Label(rect, ThemedPrimitives.RowContent(string.Empty, tooltip), GUIStyle.none);

            bool clicked = GUI.enabled
                && Event.current.type == EventType.MouseDown
                && Event.current.button == 0
                && rect.Contains(Event.current.mousePosition);
            if (clicked) Event.current.Use();
            return clicked;
        }



        [GanymedeMurrineCymatium(_callistoArchitrave)] private const string _rigelBouffantVetiver = "(c) 2026 Christos Nasioutzikis.";

        /// <summary>Debossed progress bar with optional centered overlay label.</summary>
        public void ProgressBar(float value, string overrideLabel = null)
        {
            var t = Theme;
            ThemedPrimitives.ProgressBar(value, overrideLabel,
                height: t.ProgressHeight,
                trackColor: t.ProgressTrack,
                trackBorderColor: t.ProgressTrackBorder,
                fillColor: t.ProgressFill,
                insetShadowColor: t.ProgressInsetShadow,
                insetLightColor: t.ProgressInsetLight,
                labelColor: t.ProgressLabelColor, labelFontSize: 0,
                borderThickness: t.ProgressTrackBorderThickness);
        }

        /// <summary>Returns the height a rect-based ProgressBar consumes.</summary>
        public float ProgressBarHeight()
        {
            return ThemedPrimitives.ProgressBarHeight(Theme.ProgressHeight);
        }

        /// <summary>Rect-based ProgressBar.</summary>
        public float ProgressBar(Rect position, float value,
            string overrideLabel = null)
        {
            var t = Theme;
            return ThemedPrimitives.ProgressBar(position, value, overrideLabel,
                height: t.ProgressHeight,
                trackColor: t.ProgressTrack,
                trackBorderColor: t.ProgressTrackBorder,
                fillColor: t.ProgressFill,
                insetShadowColor: t.ProgressInsetShadow,
                insetLightColor: t.ProgressInsetLight,
                labelColor: t.ProgressLabelColor, labelFontSize: 0,
                borderThickness: t.ProgressTrackBorderThickness);
        }





        /// <summary>Two-fill bar with a label over each share and an optional caption.</summary>
        /// <param name="fraction">Share of the track given to the positive fill, clamped to 0..1.</param>
        /// <param name="positiveLabel">Text over the positive fill.</param>
        /// <param name="negativeLabel">Text over the negative fill.</param>
        /// <param name="prefixLabel">Optional caption before the track. Null gives the track the full row.</param>
        /// <returns>The row rect the bar drew into, for callers anchoring other chrome to it.</returns>
        /// <param name="tierBarColor">Tier indicator color for the row's left edge.</param>
        /// <param name="trailingWidth">Width held back at the right for a control the caller draws.</param>
        public Rect SplitBar(float fraction, string positiveLabel, string negativeLabel,
            string prefixLabel, Color tierBarColor, float trailingWidth = 0f)
        {
            var t = Theme;
            return ThemedPrimitives.SplitBar(fraction, positiveLabel, negativeLabel,



                prefixLabel,
                prefixLabel == null ? 0f : Mathf.Max(0f, EditorGUIUtility.labelWidth - RowContentInsetX),
                t.SplitBarPrefixColor,
                t.SplitBarPrefixGap, t.SplitBarPrefixFontSize,
                tierBarColor, t.TierBarWidth, t.TierBarHeightPct, t.TierBarGap,
                t.PrefabOverrideStripeWidth, t.PrefabOverrideRowIndent,
                trailingWidth,
                height: t.SplitBarHeight,
                trackColor: t.SplitBarTrack,
                trackBorderColor: t.SplitBarTrackBorder,
                leftFillColor: t.SplitBarPositiveFill,
                rightFillColor: t.SplitBarNegativeFill,
                insetShadowColor: t.SplitBarInsetShadow,
                insetLightColor: t.SplitBarInsetLight,
                labelColor: t.SplitBarLabelColor, labelFontSize: t.SplitBarLabelFontSize,
                borderThickness: t.SplitBarTrackBorderThickness,
                cornerRadius: t.SplitBarCornerRadius,
                labelPaddingLeft: t.SplitBarLabelPaddingLeft,
                labelPaddingRight: t.SplitBarLabelPaddingRight,
                fillPaddingLeft: t.SplitBarFillPaddingLeft,
                fillPaddingRight: t.SplitBarFillPaddingRight,
                fillPaddingTop: t.SplitBarFillPaddingTop,
                fillPaddingBottom: t.SplitBarFillPaddingBottom);
        }

        /// <summary>
        /// Three-fill bar: the favourable share, a borderline middle share, and the share to be
        /// reduced, each with its own label and an optional caption.
        /// </summary>
        /// <param name="positiveShare">Relative weight of the positive fill.</param>
        /// <param name="weakShare">Relative weight of the middle fill. Zero draws a plain two-fill bar.</param>
        /// <param name="negativeShare">Relative weight of the negative fill.</param>
        /// <param name="positiveLabel">Text over the positive fill.</param>
        /// <param name="weakLabel">Full text over the middle fill.</param>
        /// <param name="weakShortLabel">Stand-in used when the middle fill is too narrow for the full text.</param>
        /// <param name="negativeLabel">Text over the negative fill.</param>
        /// <param name="prefixLabel">Optional caption before the track. Null gives the track the full row.</param>
        /// <param name="tierBarColor">Tier indicator colour for the row's left edge.</param>
        /// <param name="trailingWidth">Width held back at the right for a control the caller draws.</param>
        /// <returns>The row rect the bar drew into, for callers anchoring other chrome to it.</returns>
        /// <remarks>
        /// The shares are relative, so callers pass raw counts rather than normalising first. A
        /// zero middle share collapses to the same geometry a two-fill bar draws, which is what
        /// keeps a rig with nothing borderline looking exactly as it did.
        /// </remarks>
        public Rect WeakSplitBar(
            float positiveShare, float weakShare, float negativeShare,
            string positiveLabel, string weakLabel, string weakShortLabel, string negativeLabel,
            string prefixLabel, Color tierBarColor, float trailingWidth = 0f)
        {
            var t = Theme;



            _weakBarFills[0] = new ThemedPrimitives.BarFill(positiveShare, t.SplitBarPositiveFill, positiveLabel);
            _weakBarFills[1] = new ThemedPrimitives.BarFill(weakShare, t.SplitBarWeakFill, weakLabel, weakShortLabel);
            _weakBarFills[2] = new ThemedPrimitives.BarFill(negativeShare, t.SplitBarNegativeFill, negativeLabel);

            return ThemedPrimitives.MultiBar(_weakBarFills,
                prefixLabel,
                prefixLabel == null ? 0f : Mathf.Max(0f, EditorGUIUtility.labelWidth - RowContentInsetX),
                t.SplitBarPrefixColor,
                t.SplitBarPrefixGap, t.SplitBarPrefixFontSize,
                tierBarColor, t.TierBarWidth, t.TierBarHeightPct, t.TierBarGap,
                t.PrefabOverrideStripeWidth, t.PrefabOverrideRowIndent,
                trailingWidth,
                height: t.SplitBarHeight,
                trackColor: t.SplitBarTrack,
                trackBorderColor: t.SplitBarTrackBorder,
                insetShadowColor: t.SplitBarInsetShadow,
                insetLightColor: t.SplitBarInsetLight,
                labelColor: t.SplitBarLabelColor, labelFontSize: t.SplitBarLabelFontSize,
                borderThickness: t.SplitBarTrackBorderThickness,
                cornerRadius: t.SplitBarCornerRadius,
                labelPaddingLeft: t.SplitBarLabelPaddingLeft,
                labelPaddingRight: t.SplitBarLabelPaddingRight,
                fillPaddingLeft: t.SplitBarFillPaddingLeft,
                fillPaddingRight: t.SplitBarFillPaddingRight,
                fillPaddingTop: t.SplitBarFillPaddingTop,
                fillPaddingBottom: t.SplitBarFillPaddingBottom);
        }

        private readonly ThemedPrimitives.BarFill[] _weakBarFills = new ThemedPrimitives.BarFill[3];

        /// <summary>Returns the height a rect-based <see cref="SplitBar(Rect,float,string,string)"/> consumes.</summary>
        public float SplitBarHeight() => ThemedPrimitives.SplitBarHeight(Theme.SplitBarHeight);

        /// <summary>Rect-based two-fill bar.</summary>
        /// <param name="position">Row rect to draw into.</param>
        /// <param name="fraction">Share of the track given to the positive fill.</param>
        /// <param name="positiveLabel">Text over the positive fill.</param>
        /// <param name="negativeLabel">Text over the negative fill.</param>
        /// <returns>Height consumed.</returns>
        public float SplitBar(Rect position, float fraction,
            string positiveLabel, string negativeLabel)
        {
            var t = Theme;
            return ThemedPrimitives.SplitBar(position, fraction, positiveLabel, negativeLabel,
                height: t.SplitBarHeight,
                trackColor: t.SplitBarTrack,
                trackBorderColor: t.SplitBarTrackBorder,
                leftFillColor: t.SplitBarPositiveFill,
                rightFillColor: t.SplitBarNegativeFill,
                insetShadowColor: t.SplitBarInsetShadow,
                insetLightColor: t.SplitBarInsetLight,
                labelColor: t.SplitBarLabelColor, labelFontSize: t.SplitBarLabelFontSize,
                borderThickness: t.SplitBarTrackBorderThickness,
                cornerRadius: t.SplitBarCornerRadius,
                labelPaddingLeft: t.SplitBarLabelPaddingLeft,
                labelPaddingRight: t.SplitBarLabelPaddingRight,
                fillPaddingLeft: t.SplitBarFillPaddingLeft,
                fillPaddingRight: t.SplitBarFillPaddingRight,
                fillPaddingTop: t.SplitBarFillPaddingTop,
                fillPaddingBottom: t.SplitBarFillPaddingBottom);
        }

        /// <summary>Themed info box: icon + wrapped text inside a bordered card.</summary>
        public void InfoBox(string text, MessageType type) => InfoBox(text, type, null);

        /// <summary>Themed info box with an optional close control inside it.</summary>
        /// <param name="text">Body text.</param>
        /// <param name="type">MessageType for icon / tint.</param>
        /// <param name="onDismiss">Invoked when the close control is clicked. Null draws no control.</param>
        public void InfoBox(string text, MessageType type, Action onDismiss)
        {
            var t = Theme;
            ThemedPrimitives.InfoBox(text, type,
                iconSize: t.InfoIconSize,
                iconPadX: t.InfoIconPaddingX,
                iconTextGap: t.InfoIconTextGap,
                vPad: t.InfoVerticalPadding,
                bgColor: t.InfoBoxBackground,
                borderColor: t.InfoBoxBorder,
                radius: t.InfoRadius,
                textColor: t.InfoBoxText,
                textFontSize: t.InfoBoxFontSize,
                topSpacing: t.InfoBoxTopSpacing,
                bottomSpacing: t.InfoBoxBottomSpacing,
                horizontalIndent: t.InfoBoxHorizontalIndent,
                alignment: t.InfoBoxAlignment,
                borderThickness: t.InfoBoxBorderThickness,
                onDismiss: onDismiss);
        }

        /// <summary>Themed info box with a caller-drawn control at its right edge.</summary>
        /// <param name="text">Body text. Wraps short of the control's column.</param>
        /// <param name="type">MessageType for icon / tint.</param>
        /// <param name="trailingWidth">Width of the control's column.</param>
        /// <param name="drawTrailing">Draws the control into a column spanning the box's full height, on every event.</param>
        public void InfoBox(string text, MessageType type, float trailingWidth, Action<Rect> drawTrailing)
        {
            var t = Theme;
            ThemedPrimitives.InfoBox(text, type,
                iconSize: t.InfoIconSize,
                iconPadX: t.InfoIconPaddingX,
                iconTextGap: t.InfoIconTextGap,
                vPad: t.InfoVerticalPadding,
                bgColor: t.InfoBoxBackground,
                borderColor: t.InfoBoxBorder,
                radius: t.InfoRadius,
                textColor: t.InfoBoxText,
                textFontSize: t.InfoBoxFontSize,
                topSpacing: t.InfoBoxTopSpacing,
                bottomSpacing: t.InfoBoxBottomSpacing,
                horizontalIndent: t.InfoBoxHorizontalIndent,
                alignment: t.InfoBoxAlignment,
                borderThickness: t.InfoBoxBorderThickness,
                trailingWidth: trailingWidth,
                drawTrailing: drawTrailing);
        }

        /// <summary>
        /// Themed info box carrying a caller-supplied icon and an optional accent border.
        /// </summary>
        /// <param name="text">Body text.</param>
        /// <param name="icon">Glyph shown in the icon column. Null falls back to no icon.</param>
        /// <param name="overrideBorder">Border color. Null keeps the theme's own.</param>
        /// <remarks>
        /// For a box whose subject has its own visual language, where one of the three console
        /// severities would say the wrong thing. The accent border ties it to the control it
        /// belongs to rather than to a severity.
        /// </remarks>
        public void InfoBox(string text, Texture icon, Color? overrideBorder = null)
        {
            var t = Theme;
            ThemedPrimitives.InfoBox(text, MessageType.None,
                iconSize: t.InfoIconSize,
                iconPadX: t.InfoIconPaddingX,
                iconTextGap: t.InfoIconTextGap,
                vPad: t.InfoVerticalPadding,
                bgColor: t.InfoBoxBackground,
                borderColor: overrideBorder ?? t.InfoBoxBorder,
                radius: t.InfoRadius,
                textColor: t.InfoBoxText,
                textFontSize: t.InfoBoxFontSize,
                topSpacing: t.InfoBoxTopSpacing,
                bottomSpacing: t.InfoBoxBottomSpacing,
                horizontalIndent: t.InfoBoxHorizontalIndent,
                alignment: t.InfoBoxAlignment,
                borderThickness: t.InfoBoxBorderThickness,
                overrideIcon: icon);
        }

        /// <summary>The prefab-override accent color, for chrome that wants to read as prefab-related.</summary>
        public Color PrefabOverrideAccent => Theme.PrefabOverrideStripe;

        /// <summary>
        /// Paints the prefab-override top and bottom stripes across a control's rect.
        /// </summary>
        /// <param name="rect">The control's chrome rect.</param>
        /// <remarks>
        /// The same decoration the themed toggle uses for an overridden property, reused so a
        /// button that writes a prefab reads as prefab-related without inventing a second visual
        /// language for the same idea. Honours the theme's stripe toggles, thickness and width.
        /// </remarks>
        public void PrefabOverrideAccentStripes(Rect rect)
        {
            if (Event.current.type != EventType.Repaint) return;

            var t = Theme;
            float thickness = t.PrefabOverrideButtonStripeThickness;
            if (thickness <= 0f) return;

            float width = rect.width * Mathf.Clamp01(t.PrefabOverrideButtonStripeWidthPct);
            if (width <= 0f) return;

            float x = rect.x + (rect.width - width) * 0.5f;
            Color color = t.PrefabOverrideStripe;

            if (t.PrefabOverrideButtonTopStripe)
                EditorGUI.DrawRect(new Rect(x, rect.y, width, thickness), color);
            if (t.PrefabOverrideButtonBottomStripe)
                EditorGUI.DrawRect(new Rect(x, rect.yMax - thickness, width, thickness), color);
        }

        /// <summary>Returns the height a rect-based InfoBox would consume at the given width.</summary>
        public float InfoBoxHeight(string text, float availableWidth)
        {
            var t = Theme;
            return ThemedPrimitives.InfoBoxHeight(text, availableWidth,
                iconSize: t.InfoIconSize,
                iconPadX: t.InfoIconPaddingX,
                iconTextGap: t.InfoIconTextGap,
                vPad: t.InfoVerticalPadding,
                textFontSize: t.InfoBoxFontSize,
                topSpacing: t.InfoBoxTopSpacing,
                bottomSpacing: t.InfoBoxBottomSpacing);
        }

        /// <summary>Rect-based InfoBox.</summary>
        public float InfoBox(Rect position, string text, MessageType type)
        {
            var t = Theme;
            return ThemedPrimitives.InfoBox(position, text, type,
                iconSize: t.InfoIconSize,
                iconPadX: t.InfoIconPaddingX,
                iconTextGap: t.InfoIconTextGap,
                vPad: t.InfoVerticalPadding,
                bgColor: t.InfoBoxBackground,
                borderColor: t.InfoBoxBorder,
                radius: t.InfoRadius,
                textColor: t.InfoBoxText,
                textFontSize: t.InfoBoxFontSize,
                topSpacing: t.InfoBoxTopSpacing,
                bottomSpacing: t.InfoBoxBottomSpacing,
                horizontalIndent: t.InfoBoxHorizontalIndent,
                alignment: t.InfoBoxAlignment,
                borderThickness: t.InfoBoxBorderThickness);
        }








        /// <summary>POCO Field: typed value/setter for non-SerializedObject state.</summary>
        public float Field<T>(string label,
            Func<T> getter, Action<T> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null, string suffix = null,
            float? rangeMin = null, float? rangeMax = null)
        {
            var t = Theme;
            return ThemedPrimitives.Field<T>(label, getter, setter,
                tooltip, selectionKey, suffix,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                fieldBgColor: t.FieldBackground, fieldBorderColor: t.FieldBorder,
                fieldInsetShadowColor: t.FieldInsetShadowColor,
                fieldInsetGradientLevel: t.FieldInsetGradientLevel,
                fieldRadius: t.FieldRadius, fieldBorderThickness: t.FieldBorderThickness,
                fieldTextColor: t.FieldTextColor, fieldFontSize: t.FieldFontSize,
                checkboxSize: t.CheckboxSize,
                checkboxRadius: t.CheckboxRadius,
                checkboxDotInset: t.CheckboxDotInset,
                checkboxOffBg: t.CheckboxOffBackground,
                checkboxOffBorder: t.CheckboxOffBorder,
                checkboxOffBorderHover: t.CheckboxOffBorderHover,
                checkboxOnBg: t.CheckboxOnBackground,
                checkboxOnBorder: t.CheckboxOnBorder,
                checkboxOnBorderHover: t.CheckboxOnBorderHover,
                checkboxDotColor: t.CheckboxDotColor,
                selectionBorder: t.SelectionBorder,
                objectFieldBgColor: t.ObjectFieldBackground,
                objectFieldBorderColor: t.ObjectFieldBorder,
                objectFieldRadius: t.ObjectFieldRadius,
                objectFieldBorderThickness: t.ObjectFieldBorderThickness,
                objectFieldSuppressNativeChrome: t.ObjectFieldSuppressNativeChrome,
                suffixColor: t.SubtitleText,
                disabledLabelColor: t.DisabledText,
                disabledOverlayColor: t.DisabledOverlay,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                selectedLabelColor: t.SelectedLabel,
                checkboxBorderThickness: t.CheckboxBorderThickness,
                rangeMin: rangeMin, rangeMax: rangeMax,
                sliderTrackHeight: t.SliderTrackHeight,
                sliderHandleSize: t.SliderHandleSize,
                sliderValueWidth: t.SliderValueWidth,
                sliderValueGap: t.SliderValueGap,
                sliderFloatDecimals: t.SliderFloatDecimals,
                sliderTrackColor: t.SliderTrackColor,
                sliderFillColor: t.SliderFillColor,
                sliderInsetShadowColor: t.SliderInsetShadowColor,
                sliderHandleBorder: t.SliderHandleBorder,
                sliderHandleFill: t.SliderHandleFill);
        }

        /// <summary>Rect-based POCO Field.</summary>
        public float Field<T>(Rect position, string label,
            Func<T> getter, Action<T> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null, string suffix = null,
            float? rangeMin = null, float? rangeMax = null,
            float? sliderValueWidthOverride = null,
            float? labelWidthOverride = null)
        {
            var t = Theme;
            return ThemedPrimitives.Field<T>(position, label, getter, setter,
                tooltip, selectionKey, suffix,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                fieldBgColor: t.FieldBackground, fieldBorderColor: t.FieldBorder,
                fieldInsetShadowColor: t.FieldInsetShadowColor,
                fieldInsetGradientLevel: t.FieldInsetGradientLevel,
                fieldRadius: t.FieldRadius, fieldBorderThickness: t.FieldBorderThickness,
                fieldTextColor: t.FieldTextColor, fieldFontSize: t.FieldFontSize,
                checkboxSize: t.CheckboxSize,
                checkboxRadius: t.CheckboxRadius,
                checkboxDotInset: t.CheckboxDotInset,
                checkboxOffBg: t.CheckboxOffBackground,
                checkboxOffBorder: t.CheckboxOffBorder,
                checkboxOffBorderHover: t.CheckboxOffBorderHover,
                checkboxOnBg: t.CheckboxOnBackground,
                checkboxOnBorder: t.CheckboxOnBorder,
                checkboxOnBorderHover: t.CheckboxOnBorderHover,
                checkboxDotColor: t.CheckboxDotColor,
                selectionBorder: t.SelectionBorder,
                objectFieldBgColor: t.ObjectFieldBackground,
                objectFieldBorderColor: t.ObjectFieldBorder,
                objectFieldRadius: t.ObjectFieldRadius,
                objectFieldBorderThickness: t.ObjectFieldBorderThickness,
                objectFieldSuppressNativeChrome: t.ObjectFieldSuppressNativeChrome,
                suffixColor: t.SubtitleText,
                disabledLabelColor: t.DisabledText,
                disabledOverlayColor: t.DisabledOverlay,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                selectedLabelColor: t.SelectedLabel,
                checkboxBorderThickness: t.CheckboxBorderThickness,
                rangeMin: rangeMin, rangeMax: rangeMax,
                sliderTrackHeight: t.SliderTrackHeight,
                sliderHandleSize: t.SliderHandleSize,
                sliderValueWidth: sliderValueWidthOverride ?? t.SliderValueWidth,
                sliderValueGap: t.SliderValueGap,
                sliderFloatDecimals: t.SliderFloatDecimals,
                sliderTrackColor: t.SliderTrackColor,
                sliderFillColor: t.SliderFillColor,
                sliderInsetShadowColor: t.SliderInsetShadowColor,
                sliderHandleBorder: t.SliderHandleBorder,
                sliderHandleFill: t.SliderHandleFill,
                labelWidthOverride: labelWidthOverride);
        }

        /// <summary>Returns the body (text area only) height of a fixed-rows TextAreaField under the active theme.</summary>
        public float TextAreaFieldBodyHeight(int rows)
            => ThemedPrimitives.TextAreaFieldBodyHeight(rows, Theme.FieldFontSize, null);

        /// <summary>Returns the full row height (body + padding) of a fixed-rows TextAreaField under the active theme.</summary>
        public float TextAreaFieldHeight(int rows)
            => ThemedPrimitives.TextAreaFieldHeight(rows, Theme.RowVerticalPadding,
                Theme.FieldFontSize, null);

        /// <summary>POCO multi-line text area row at a fixed <paramref name="rows"/>-line height. Pair with a Title for the section heading.</summary>
        public float TextAreaField(string current, Action<string> setter,
            Color tierBarColor, int rows = 4)
        {
            var t = Theme;
            return ThemedPrimitives.TextAreaField(current, setter, rows,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldBgColor: t.FieldBackground, fieldBorderColor: t.FieldBorder,
                fieldInsetShadowColor: t.FieldInsetShadowColor,
                fieldInsetGradientLevel: t.FieldInsetGradientLevel,
                fieldRadius: t.FieldRadius, fieldBorderThickness: t.FieldBorderThickness,
                fieldTextColor: t.FieldTextColor, fieldFontSize: t.FieldFontSize,
                selectionBorder: t.SelectionBorder,
                disabledOverlayColor: t.DisabledOverlay);
        }

        /// <summary>Rect-based POCO multi-line text area row at a fixed <paramref name="rows"/>-line height.</summary>
        public float TextAreaField(Rect position, string current, Action<string> setter,
            Color tierBarColor, int rows = 4)
        {
            var t = Theme;
            return ThemedPrimitives.TextAreaField(position, current, setter, rows,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldBgColor: t.FieldBackground, fieldBorderColor: t.FieldBorder,
                fieldInsetShadowColor: t.FieldInsetShadowColor,
                fieldInsetGradientLevel: t.FieldInsetGradientLevel,
                fieldRadius: t.FieldRadius, fieldBorderThickness: t.FieldBorderThickness,
                fieldTextColor: t.FieldTextColor, fieldFontSize: t.FieldFontSize,
                selectionBorder: t.SelectionBorder,
                disabledOverlayColor: t.DisabledOverlay);
        }

        /// <summary>POCO field row with an inline trailing button (browse, clear, reset, etc.). When <paramref name="trailingButtonEnabled"/> returns false the trailing button paints in its disabled style and swallows clicks.</summary>
        /// <param name="invalid">
        /// True when the current value is one the tool cannot use, which rims the field in the
        /// theme's field error color.
        /// </param>
        public float FieldWithButton<T>(string label,
            Func<T> getter, Action<T> setter,
            GUIContent buttonContent, Action buttonAction, Color tierBarColor,
            string tooltip = null, string selectionKey = null, string suffix = null,
            float buttonWidth = 30f, float buttonGap = 4f,
            Func<bool> trailingButtonEnabled = null,
            bool useSquareButton = false,
            bool folderDropEnabled = false,
            System.Type dualAssetType = null,
            bool invalid = false,
            ThemedDualModes dualModes = null)
        {
            var t = Theme;




            float resolvedButtonWidth = useSquareButton ? t.SquareButtonSize : buttonWidth;
            int   resolvedButtonRadius = useSquareButton ? t.SquareButtonRadius : t.ButtonRadius;
            float resolvedButtonBorderThickness = useSquareButton ? t.SquareButtonBorderThickness : t.ButtonBorderThickness;
            return ThemedPrimitives.FieldWithButton<T>(label, getter, setter,
                buttonContent, buttonAction,
                tooltip, selectionKey, suffix,
                resolvedButtonWidth, buttonGap,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                fieldBgColor: t.FieldBackground, fieldBorderColor: t.FieldBorder,
                fieldInsetShadowColor: t.FieldInsetShadowColor,
                fieldInsetGradientLevel: t.FieldInsetGradientLevel,
                fieldRadius: t.FieldRadius, fieldBorderThickness: t.FieldBorderThickness,
                fieldTextColor: t.FieldTextColor, fieldFontSize: t.FieldFontSize,
                checkboxSize: t.CheckboxSize,
                checkboxRadius: t.CheckboxRadius,
                checkboxDotInset: t.CheckboxDotInset,
                checkboxOffBg: t.CheckboxOffBackground,
                checkboxOffBorder: t.CheckboxOffBorder,
                checkboxOffBorderHover: t.CheckboxOffBorderHover,
                checkboxOnBg: t.CheckboxOnBackground,
                checkboxOnBorder: t.CheckboxOnBorder,
                checkboxOnBorderHover: t.CheckboxOnBorderHover,
                checkboxDotColor: t.CheckboxDotColor,
                selectionBorder: t.SelectionBorder,
                objectFieldBgColor: t.ObjectFieldBackground,
                objectFieldBorderColor: t.ObjectFieldBorder,
                objectFieldRadius: t.ObjectFieldRadius,
                objectFieldBorderThickness: t.ObjectFieldBorderThickness,
                objectFieldSuppressNativeChrome: t.ObjectFieldSuppressNativeChrome,
                suffixColor: t.SubtitleText,
                disabledLabelColor: t.DisabledText,
                disabledOverlayColor: t.DisabledOverlay,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                selectedLabelColor: t.SelectedLabel,
                buttonRadius: resolvedButtonRadius,
                buttonBorderThickness: resolvedButtonBorderThickness,
                buttonBg: t.ButtonBackground,
                buttonBgHover: t.ButtonBackgroundHover,
                buttonBgDown: t.ButtonBackgroundDown,
                buttonBorder: t.ButtonBorderColor,
                buttonLabelColor: t.ButtonLabelColor,
                buttonDisabledBorder: t.DisabledButtonBorder,
                checkboxBorderThickness: t.CheckboxBorderThickness,
                trailingButtonEnabled: trailingButtonEnabled,
                squareTrailing: useSquareButton,
                folderDropEnabled: folderDropEnabled,
                dualAssetType: dualAssetType,
                invalidBorder: invalid ? t.FieldErrorBorder : (Color?)null,
                dualModes: dualModes);
        }

        /// <summary>Rect-based POCO field row with an inline trailing button.</summary>
        /// <param name="invalid">
        /// True when the current value is one the tool cannot use, which rims the field in the
        /// theme's field error color.
        /// </param>
        public float FieldWithButton<T>(Rect position, string label,
            Func<T> getter, Action<T> setter,
            GUIContent buttonContent, Action buttonAction, Color tierBarColor,
            string tooltip = null, string selectionKey = null, string suffix = null,
            float buttonWidth = 30f, float buttonGap = 4f,
            Func<bool> trailingButtonEnabled = null,
            bool useSquareButton = false,
            bool folderDropEnabled = false,
            System.Type dualAssetType = null,
            bool invalid = false,
            ThemedDualModes dualModes = null)
        {
            var t = Theme;
            float resolvedButtonWidth = useSquareButton ? t.SquareButtonSize : buttonWidth;
            int resolvedButtonRadius = useSquareButton ? t.SquareButtonRadius : t.ButtonRadius;
            float resolvedButtonBorderThickness = useSquareButton
                ? t.SquareButtonBorderThickness
                : t.ButtonBorderThickness;
            return ThemedPrimitives.FieldWithButton<T>(position, label, getter, setter,
                buttonContent, buttonAction,
                tooltip, selectionKey, suffix,
                resolvedButtonWidth, buttonGap,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                fieldBgColor: t.FieldBackground, fieldBorderColor: t.FieldBorder,
                fieldInsetShadowColor: t.FieldInsetShadowColor,
                fieldInsetGradientLevel: t.FieldInsetGradientLevel,
                fieldRadius: t.FieldRadius, fieldBorderThickness: t.FieldBorderThickness,
                fieldTextColor: t.FieldTextColor, fieldFontSize: t.FieldFontSize,
                checkboxSize: t.CheckboxSize,
                checkboxRadius: t.CheckboxRadius,
                checkboxDotInset: t.CheckboxDotInset,
                checkboxOffBg: t.CheckboxOffBackground,
                checkboxOffBorder: t.CheckboxOffBorder,
                checkboxOffBorderHover: t.CheckboxOffBorderHover,
                checkboxOnBg: t.CheckboxOnBackground,
                checkboxOnBorder: t.CheckboxOnBorder,
                checkboxOnBorderHover: t.CheckboxOnBorderHover,
                checkboxDotColor: t.CheckboxDotColor,
                selectionBorder: t.SelectionBorder,
                objectFieldBgColor: t.ObjectFieldBackground,
                objectFieldBorderColor: t.ObjectFieldBorder,
                objectFieldRadius: t.ObjectFieldRadius,
                objectFieldBorderThickness: t.ObjectFieldBorderThickness,
                objectFieldSuppressNativeChrome: t.ObjectFieldSuppressNativeChrome,
                suffixColor: t.SubtitleText,
                disabledLabelColor: t.DisabledText,
                disabledOverlayColor: t.DisabledOverlay,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                selectedLabelColor: t.SelectedLabel,
                buttonRadius: resolvedButtonRadius,
                buttonBorderThickness: resolvedButtonBorderThickness,
                buttonBg: t.ButtonBackground,
                buttonBgHover: t.ButtonBackgroundHover,
                buttonBgDown: t.ButtonBackgroundDown,
                buttonBorder: t.ButtonBorderColor,
                buttonLabelColor: t.ButtonLabelColor,
                buttonDisabledBorder: t.DisabledButtonBorder,
                checkboxBorderThickness: t.CheckboxBorderThickness,
                trailingButtonEnabled: trailingButtonEnabled,
                squareTrailing: useSquareButton,
                folderDropEnabled: folderDropEnabled,
                dualAssetType: dualAssetType,
                invalidBorder: invalid ? t.FieldErrorBorder : (Color?)null,
                dualModes: dualModes);
        }

        /// <summary>POCO string-valued dropdown.</summary>
        public float DropdownField(string label, IReadOnlyList<string> options,
            Func<string> getter, Action<string> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null)
        {
            var t = Theme;
            return ThemedPrimitives.DropdownField(label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>Rect-based POCO string-valued dropdown.</summary>
        public float DropdownField(Rect position, string label, IReadOnlyList<string> options,
            Func<string> getter, Action<string> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null)
        {
            var t = Theme;
            return ThemedPrimitives.DropdownField(position, label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>POCO int-indexed dropdown (state is the picked option's index). <paramref name="fieldHeightPad"/> &gt; 0 bumps chrome height for visual rhythm with SegmentedRowField rows.</summary>
        public float IntDropdownField(string label, IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null,
            float fieldHeightPad = 0f)
        {
            var t = Theme;
            return ThemedPrimitives.IndexDropdownField(label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness,
                fieldHeightPad: fieldHeightPad);
        }

        /// <summary>
        /// A regular themed dropdown whose click opens a caller-supplied popup
        /// (e.g. a searchable picker) instead of a built-in list. The shown
        /// value is <paramref name="valueText"/>. Clicking invokes <paramref name="onOpen"/>.
        /// </summary>
        public float DropdownButtonField(string label, string valueText, Action onOpen,
            Color tierBarColor, string tooltip = null, string selectionKey = null,
            float fieldHeightPad = 0f)
        {
            var t = Theme;
            return ThemedPrimitives.DropdownButtonField(label, valueText, onOpen,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness,
                fieldHeightPad: fieldHeightPad);
        }

        /// <summary>
        /// The regular themed dropdown box on its own, at a rect, for a surface that lays out its own rects
        /// and opens its own popup. Shows <paramref name="valueText"/>. A click invokes <paramref name="onOpen"/>,
        /// and <see cref="LastActivatedDropdownRect"/> then holds the rect for the popup to anchor under.
        /// </summary>
        public void DropdownButton(Rect fieldRect, string valueText, Action onOpen)
        {
            var t = Theme;
            ThemedPrimitives.DropdownButton(fieldRect, valueText, onOpen,
                t.PopupBorder, t.PopupBackground, t.PopupRadius, t.PopupBorderThickness,
                t.PopupLabelColor, t.PopupArrowColor, t.ArrowFontSize);
        }

        /// <summary>
        /// Opens the regular themed dropdown's option list under a control that draws itself, such as an icon
        /// button. The list is the one every themed dropdown opens.
        /// </summary>
        /// <param name="buttonRectInGUI">GUI-space rect of the control the list drops from.</param>
        /// <param name="options">The option labels.</param>
        /// <param name="currentIndex">Index of the option shown as current.</param>
        /// <param name="onSelect">Invoked with the picked option's index.</param>
        public void ShowDropdownList(Rect buttonRectInGUI, string[] options, int currentIndex, Action<int> onSelect)
        {
            var t = Theme;
            ThemedPrimitives.ThemedPopupWindow.Show(buttonRectInGUI, options, currentIndex,
                t.PopupWindowBackground, t.PopupBorder,
                t.PopupBackgroundHover, t.PopupSelectionBackground,
                t.PopupLabelColor, 0, t.PopupRadius, null, onSelect);
        }

        /// <summary>Rect-based POCO int-indexed dropdown. <paramref name="fieldHeightPad"/> &gt; 0 bumps chrome height for visual rhythm with SegmentedRowField rows.</summary>
        public float IntDropdownField(Rect position, string label, IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null,
            float fieldHeightPad = 0f)
        {
            var t = Theme;
            return ThemedPrimitives.IndexDropdownField(position, label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness,
                fieldHeightPad: fieldHeightPad);
        }

        /// <summary>Runtime-typed POCO enum dropdown, GUILayout flow.</summary>
        public float EnumDropdownField(string label, Type enumType,
            IReadOnlyList<(int ordinal, string label)> segments,
            Func<Enum> getter, Action<Enum> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null)
        {
            var t = Theme;
            return ThemedPrimitives.EnumDropdownField(label, enumType, segments, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>Runtime-typed POCO enum dropdown, Rect-based.</summary>
        public float EnumDropdownField(Rect position, string label, Type enumType,
            IReadOnlyList<(int ordinal, string label)> segments,
            Func<Enum> getter, Action<Enum> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null)
        {
            var t = Theme;
            return ThemedPrimitives.EnumDropdownField(position, label, enumType, segments, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>POCO typed enum dropdown.</summary>
        public float EnumDropdownField<TEnum>(string label,
            IReadOnlyList<(int ordinal, string label)> segments,
            Func<TEnum> getter, Action<TEnum> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null)
            where TEnum : struct, Enum
        {
            var t = Theme;
            return ThemedPrimitives.EnumDropdownField<TEnum>(label, segments, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>Rect-based POCO typed enum dropdown.</summary>
        public float EnumDropdownField<TEnum>(Rect position, string label,
            IReadOnlyList<(int ordinal, string label)> segments,
            Func<TEnum> getter, Action<TEnum> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null)
            where TEnum : struct, Enum
        {
            var t = Theme;
            return ThemedPrimitives.EnumDropdownField<TEnum>(position, label, segments, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                popupBg: t.PopupBackground, popupBorder: t.PopupBorder,
                popupRadius: t.PopupRadius,
                popupLabelColor: t.PopupLabelColor,
                arrowColor: t.PopupArrowColor, arrowFontSize: t.ArrowFontSize,
                popupWindowBg: t.PopupWindowBackground,
                popupWindowBorder: t.PopupBorder,
                popupHoverColor: t.PopupBackgroundHover,
                popupSelectionColor: t.PopupSelectionBackground,
                selectionBorder: t.SelectionBorder,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                popupBorderThickness: t.PopupBorderThickness);
        }

        /// <summary>POCO typed enum segmented row.</summary>
        public float SegmentedRowField<TEnum>(string label,
            Func<TEnum> getter, Action<TEnum> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null,
            IReadOnlyList<(int ordinal, string label)> segments = null)
            where TEnum : struct, Enum
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowField<TEnum>(label, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0,
                segments: segments);
        }

        /// <summary>Rect-based POCO typed enum segmented row.</summary>
        public float SegmentedRowField<TEnum>(Rect position, string label,
            Func<TEnum> getter, Action<TEnum> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null,
            IReadOnlyList<(int ordinal, string label)> segments = null)
            where TEnum : struct, Enum
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowField<TEnum>(position, label, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0,
                segments: segments);
        }

        /// <summary>POCO int-indexed segmented row (string[] options).</summary>
        public float SegmentedRowField(string label,
            IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null,
            bool reserveOverrideGutter = false)
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowField(label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0,
                reserveOverrideGutter: reserveOverrideGutter);
        }

        /// <summary>
        /// Rect-based POCO int-indexed segmented row (string[] options). Set
        /// <paramref name="reserveOverrideGutter"/> when the row sits in the same
        /// column as SerializedProperty rows, so its tier bar lands on their left
        /// edge instead of flush against the row. Leave it off in standalone
        /// windows, where no property rows exist to line up with.
        /// </summary>
        public float SegmentedRowField(Rect position, string label,
            IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter, Color tierBarColor,
            string tooltip = null, string selectionKey = null,
            bool reserveOverrideGutter = false)
        {
            var t = Theme;
            return ThemedPrimitives.SegmentedRowField(position, label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor: tierBarColor,
                tierBarWidth: t.TierBarWidth,
                tierBarHeightPct: t.TierBarHeightPct,
                tierBarGap: t.TierBarGap,
                rowVerticalPadding: t.RowVerticalPadding,
                fieldHeightPad: t.FieldHeightPadding,
                labelColor: t.BodyText, labelFontSize: 0,
                segmentRadius: t.SegmentRadius,
                segmentBorderThickness: t.SegmentBorderThickness,
                offBg: t.SegmentOffBackground, offBgHover: t.SegmentOffBackgroundHover,
                offBgDown: t.SegmentOffBackgroundDown, offBorder: t.SegmentOffBorder,
                offLabelColor: t.SegmentOffLabelColor,
                onBg: t.SegmentOnBackground, onBgHover: t.SegmentOnBackgroundHover,
                onBgDown: t.SegmentOnBackgroundDown, onBorder: t.SegmentOnBorder,
                onLabelColor: t.SegmentOnLabelColor,
                prefabOverrideStripeWidth: t.PrefabOverrideStripeWidth,
                prefabOverrideStripeGap: t.PrefabOverrideStripeGap,
                prefabOverrideRowIndent: t.PrefabOverrideRowIndent,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: t.DisabledButtonBorder,
                selectionBorder: t.SelectionBorder,
                selectedLabelColor: t.SelectedLabel,
                disabledLabelColor: t.DisabledText,
                segmentLabelFontSize: 0,
                reserveOverrideGutter: reserveOverrideGutter);
        }

        /// <summary>Tooltip-bearing GUILayout button. <paramref name="width"/> &gt; 0 makes it a fixed-pixel inline button. <paramref name="height"/> &gt; 0 overrides the theme's <c>ButtonHeight</c>. <paramref name="verticalGutter"/> &ge; 0 overrides the theme's gutter (set 0 to make reserved row height equal to <paramref name="height"/>).</summary>
        public void Button(GUIContent content, Action onClick,
            int radius = UseThemeDefault, float horizontalIndent = -1f,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            float? overrideBorderThickness = null,
            Color? overrideDisabledBorder = null,
            float width = 0f, float height = -1f,
            float verticalGutter = -1f)
        {
            var t = Theme;
            int resolvedRadius = radius == UseThemeDefault ? t.ButtonRadius : radius;
            float resolvedIndent = ResolveButtonIndent(horizontalIndent, NoSubTypeIndent, inline: true);
            float resolvedHeight = height > 0f ? height : t.ButtonHeight;
            float resolvedGutter = verticalGutter >= 0f ? verticalGutter : t.ButtonVerticalGutter;

            ThemedPrimitives.Button(content, onClick,
                height: resolvedHeight,
                radius: resolvedRadius,
                borderThickness: overrideBorderThickness ?? t.ButtonBorderThickness,
                bgColor: overrideNormalBg ?? t.ButtonBackground,
                bgHoverColor: overrideHoverBg ?? t.ButtonBackgroundHover,
                bgDownColor: overrideDownBg ?? t.ButtonBackgroundDown,
                borderColor: overrideBorder ?? t.ButtonBorderColor,
                labelColor: overrideLabelColor ?? t.ButtonLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: overrideDisabledBorder ?? t.DisabledButtonBorder,
                verticalGutter: resolvedGutter,
                horizontalIndent: resolvedIndent,
                width: width);
        }

        /// <summary>Rect-based tooltip-bearing button.</summary>
        public float Button(Rect position, GUIContent content, Action onClick,
            int radius = -1, float horizontalIndent = -1f,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            float? overrideBorderThickness = null,
            Color? overrideDisabledBorder = null,
            float height = -1f, float verticalGutter = -1f)
        {
            var t = Theme;
            int resolvedRadius = radius < 0 ? t.ButtonRadius : radius;
            float resolvedIndent = ResolveButtonIndent(horizontalIndent, NoSubTypeIndent, inline: true);





            float resolvedHeight = height > 0f ? height : position.height;
            float resolvedGutter = verticalGutter >= 0f ? verticalGutter : 0f;

            return ThemedPrimitives.Button(position, content, onClick,
                height: resolvedHeight,
                radius: resolvedRadius,
                borderThickness: overrideBorderThickness ?? t.ButtonBorderThickness,
                bgColor: overrideNormalBg ?? t.ButtonBackground,
                bgHoverColor: overrideHoverBg ?? t.ButtonBackgroundHover,
                bgDownColor: overrideDownBg ?? t.ButtonBackgroundDown,
                borderColor: overrideBorder ?? t.ButtonBorderColor,
                labelColor: overrideLabelColor ?? t.ButtonLabelColor,
                disabledOverlayColor: t.DisabledOverlay,
                disabledBorderColor: overrideDisabledBorder ?? t.DisabledButtonBorder,
                verticalGutter: resolvedGutter,
                horizontalIndent: resolvedIndent);
        }
    }
}
#endif
