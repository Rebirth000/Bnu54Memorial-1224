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

namespace Firecrest.Systems.FaceCue.Editor
{
    /// <summary>
    /// The inspector tier a row belongs to. FaceCue's inspectors show Basic rows always, and Advanced
    /// and Expert rows only while the matching toggle under the inspector's header is on.
    /// </summary>
    /// <remarks>
    /// The Advanced and Expert toggles appear once those tiers are made available in the FaceCue Hub.
    /// Until then their rows stay hidden.
    /// </remarks>
    public enum FaceCueInspectorTier
    {
        /// <summary>Always shown. For the settings most users need.</summary>
        Basic,

        /// <summary>Shown while the Advanced toggle is on. For settings reached for deliberately.</summary>
        Advanced,

        /// <summary>Shown while the Expert toggle is on. For settings most users should never need.</summary>
        Expert,
    }

    /// <summary>
    /// Draws custom inspectors in FaceCue's own style: the window header with its tier toggles, titled
    /// groups, foldable sections, rounded boxes and themed rows that hide or show with the inspector's
    /// tier toggles.
    /// </summary>
    /// <remarks>
    /// Every inspector drawn with these calls opens with <see cref="BeginThemedInspector(UnityEngine.Object, bool)"/> and closes
    /// with <see cref="EndThemedInspector"/>, with the rows drawn between them. Most calls lay themselves
    /// out the way <c>EditorGUILayout</c> does. The calls that take a <see cref="Rect"/> draw into that
    /// rect and return the height they used, for a <c>PropertyDrawer</c> or any rect-based layout. The
    /// layout calls must not be used inside <c>PropertyDrawer.OnGUI</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// public override void OnInspectorGUI()
    /// {
    ///     serializedObject.Update();
    ///     FaceCueInspector.BeginThemedInspector(target, cull: false);
    ///     try
    ///     {
    ///         FaceCueInspector.WindowHeader("My Source", "Feeds a FaceCue character");
    ///         FaceCueInspector.BodyOrPlaceholder(() =>
    ///         {
    ///             FaceCueInspector.Title("References", null, () =>
    ///                 FaceCueInspector.HeadlessBox(() =>
    ///                     FaceCueInspector.Field(_target, "Target", FaceCueInspectorTier.Basic)));
    ///         });
    ///     }
    ///     finally
    ///     {
    ///         FaceCueInspector.EndThemedInspector();
    ///     }
    ///     serializedObject.ApplyModifiedProperties();
    /// }
    /// </code>
    /// </example>
    public static class FaceCueInspector
    {
        /// <summary>
        /// Opens a themed component inspector. Call it at the start of <c>OnInspectorGUI</c> and pair it
        /// with <see cref="EndThemedInspector"/>, ideally in a <c>try</c> / <c>finally</c>.
        /// </summary>
        /// <param name="owner">The inspected object, usually the editor's <c>target</c>. Keeps this inspector's
        /// folds, and its Collapse All and Expand All buttons, apart from other inspectors shown beside it.
        /// Must not be null.</param>
        /// <param name="cull">True lets sections scrolled out of view skip their drawing, which keeps a long
        /// inspector responsive. Pass false for a short inspector.</param>
        /// <remarks>
        /// The tier toggles and the Collapse All and Expand All buttons appear under the header drawn by
        /// <see cref="WindowHeader"/>.
        /// </remarks>
        public static void BeginThemedInspector(UnityEngine.Object owner, bool cull = true)
            => BeginThemedInspector(owner.GetInstanceKey(), cull);

        /// <summary>
        /// Opens a themed component inspector identified by a number instead of the inspected object. Behaves
        /// the same as <see cref="BeginThemedInspector(UnityEngine.Object, bool)"/>, which is the usual call.
        /// </summary>
        /// <param name="ownerId">A number unique to the inspected object among the inspectors shown at the same
        /// time. Keeps this inspector's folds, and its Collapse All and Expand All buttons, apart from the
        /// others.</param>
        /// <param name="cull">True lets sections scrolled out of view skip their drawing, which keeps a long
        /// inspector responsive. Pass false for a short inspector.</param>
        public static void BeginThemedInspector(int ownerId, bool cull = true)
            => FaceCueEditorDrawers.BeginThemedInspector(ownerId, isCustomEditor: true, cull: cull);

        /// <summary>
        /// Closes the themed inspector opened by <see cref="BeginThemedInspector(UnityEngine.Object, bool)"/>.
        /// </summary>
        public static void EndThemedInspector()
            => FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: true);

        /// <summary>
        /// Draws the inspector's header: its title, a one-line subtitle, and under them the tier toggles and
        /// the Collapse All and Expand All buttons.
        /// </summary>
        /// <param name="title">The header's title, usually the component's name.</param>
        /// <param name="subtitle">A short line under the title saying what the component is for. Null for none.</param>
        public static void WindowHeader(string title, string subtitle)
            => FaceCueEditorDrawers.WindowHeader(title, subtitle);

        /// <summary>
        /// True when the inspected component's foldout is open in the Inspector window.
        /// </summary>
        /// <param name="target">The inspected component.</param>
        /// <returns>True when its foldout is open, false when it is closed or <paramref name="target"/> is null.</returns>
        /// <remarks>
        /// Use it in <c>RequiresConstantRepaint</c>, so an inspector that shows live values stops repainting
        /// while nobody can see them.
        /// </remarks>
        public static bool IsComponentExpanded(UnityEngine.Object target)
            => FaceCueEditorDrawers.IsComponentExpanded(target);

        /// <summary>
        /// Draws the inspector's body, and a short note in its place when the current tier toggles leave
        /// nothing in it to show.
        /// </summary>
        /// <param name="body">Draws every section of the inspector.</param>
        public static void BodyOrPlaceholder(Action body)
            => FaceCueEditorDrawers.BodyOrPlaceholder(body);

        /// <summary>
        /// Draws a titled group: a heading with an optional subtitle, then <paramref name="body"/> under it.
        /// </summary>
        /// <param name="title">The group's heading.</param>
        /// <param name="subtitle">A short line under the heading. Null for none.</param>
        /// <param name="body">Draws the group's contents, usually one or more <see cref="HeadlessBox"/> calls.</param>
        /// <param name="gateOn">A tier for the whole group. While that tier's toggle is off, the heading is
        /// hidden along with its contents. Null keeps the heading always shown.</param>
        public static void Title(string title, string subtitle, Action body, FaceCueInspectorTier? gateOn = null)
            => FaceCueEditorDrawers.Title(title, subtitle, body, gateOn: ToFieldTier(gateOn));

        /// <summary>
        /// Draws a foldable section: a header the user clicks to open or close, and <paramref name="body"/>
        /// while it is open.
        /// </summary>
        /// <param name="title">The section's header text.</param>
        /// <param name="expanded">Whether the section is open. Read it from <see cref="GetFold"/> before the
        /// call and write it back with <see cref="SetFold"/> after, so the section remembers its state and
        /// answers Collapse All and Expand All.</param>
        /// <param name="body">Draws the section's contents.</param>
        /// <param name="gateOn">A tier for the whole section. While that tier's toggle is off, the section,
        /// header included, is hidden. Null keeps it always shown.</param>
        public static void Section(string title, ref bool expanded, Action body, FaceCueInspectorTier? gateOn = null)
            => FaceCueEditorDrawers.Section(title, ref expanded, body, gateOn: ToFieldTier(gateOn));

        /// <summary>
        /// Draws a rounded box without a header, holding a block of rows.
        /// </summary>
        /// <param name="body">Draws the rows inside the box.</param>
        /// <param name="gateOn">A tier for the whole box. While that tier's toggle is off, the box is hidden.
        /// Null keeps it always shown.</param>
        public static void HeadlessBox(Action body, FaceCueInspectorTier? gateOn = null)
            => FaceCueEditorDrawers.HeadlessBox(body, gateOn: ToFieldTier(gateOn));

        /// <summary>
        /// Draws a message box with an icon, shown at every tier.
        /// </summary>
        /// <param name="text">The message.</param>
        /// <param name="type">Which icon to show: info, warning or error.</param>
        public static void InfoBox(string text, MessageType type)
            => FaceCueEditorDrawers.InfoBox(text, type);

        /// <summary>
        /// Draws the Needs Attention section for <paramref name="target"/>: what every setup check reports about it,
        /// one short sentence per issue, with Resolve where the check offers an explanation or a fix.
        /// </summary>
        /// <param name="target">The component the inspector shows. Nothing is drawn for null or for an object that is
        /// not a component.</param>
        /// <remarks>
        /// <para>
        /// Call it in your own inspector, under the header, so a source or bridge of yours lists its problems the way
        /// FaceCue's own inspectors do. The checks are the <see cref="IFaceCueSourceCheck"/> and
        /// <see cref="IFaceCueCharacterCheck"/> implementations in the project, and the problems that need attention
        /// also show on the FaceCue Brain that uses the component.
        /// </para>
        /// <para>
        /// It draws nothing when no check reports anything, and a section holding only notes is titled Notes. With
        /// several objects selected, FaceCue's own inspectors leave it out.
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// FaceCueInspector.WindowHeader("My Look Source", "Tells the character where to look");
        /// if (!serializedObject.isEditingMultipleObjects)
        ///     FaceCueInspector.NeedsAttentionSection(target);
        /// </code>
        /// </example>
        public static void NeedsAttentionSection(UnityEngine.Object target)
        {
            if (target is Component) FaceCueSourceChecks.Draw(target);
        }

        /// <summary>
        /// Draws a serialized property as a themed row, with the editor that suits its type.
        /// </summary>
        /// <param name="prop">The property to draw. Its <c>[Tooltip]</c> becomes the row's hover text.</param>
        /// <param name="label">The row's label.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <remarks>A string field marked <see cref="LineKeyAttribute"/> gets a button beside it that picks a line,
        /// as it does in Unity's own inspector.</remarks>
        public static void Field(SerializedProperty prop, string label, FaceCueInspectorTier tier)
            => FaceCueEditorDrawers.Field(prop, label, ToFieldTier(tier));

        /// <summary>
        /// Draws a serialized property as a themed row inside <paramref name="position"/>.
        /// </summary>
        /// <param name="position">Where to draw. Its height should come from <see cref="FieldHeight"/>.</param>
        /// <param name="prop">The property to draw. Its <c>[Tooltip]</c> becomes the row's hover text.</param>
        /// <param name="label">The row's label.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <returns>The height the row used, or zero while its tier is hidden.</returns>
        /// <remarks>A string field marked <see cref="LineKeyAttribute"/> gets a button beside it that picks a line,
        /// as it does in Unity's own inspector.</remarks>
        public static float Field(Rect position, SerializedProperty prop, string label, FaceCueInspectorTier tier)
            => FaceCueEditorDrawers.Field(position, prop, label, ToFieldTier(tier));

        /// <summary>
        /// Draws a themed row for a value held outside any serialized property, read through
        /// <paramref name="getter"/> and written back through <paramref name="setter"/>.
        /// </summary>
        /// <typeparam name="T"><c>string</c>, <c>int</c>, <c>float</c>, <c>bool</c>, or any
        /// <see cref="UnityEngine.Object"/> type.</typeparam>
        /// <param name="label">The row's label.</param>
        /// <param name="getter">Returns the value to show.</param>
        /// <param name="setter">Called with the new value when the user changes it.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <param name="tooltip">The row's hover text. Null for none.</param>
        /// <param name="rangeMin">With <paramref name="rangeMax"/>, draws a number as a slider between the two.
        /// Null for a plain number field.</param>
        /// <param name="rangeMax">The slider's upper end. Null for a plain number field.</param>
        /// <returns>The height the row used, or zero while its tier is hidden.</returns>
        public static float Field<T>(string label, Func<T> getter, Action<T> setter, FaceCueInspectorTier tier,
            string tooltip = null, float? rangeMin = null, float? rangeMax = null)
            => FaceCueEditorDrawers.Field(label, getter, setter, ToFieldTier(tier), tooltip,
                rangeMin: rangeMin, rangeMax: rangeMax);

        /// <summary>
        /// The height <see cref="Field(Rect, SerializedProperty, string, FaceCueInspectorTier)"/> needs for
        /// <paramref name="prop"/>.
        /// </summary>
        /// <param name="prop">The property the row will draw.</param>
        /// <param name="tier">The row's tier.</param>
        /// <returns>The row's height, or zero while its tier is hidden.</returns>
        public static float FieldHeight(SerializedProperty prop, FaceCueInspectorTier tier)
            => FaceCueEditorDrawers.FieldHeight(prop, ToFieldTier(tier));

        /// <summary>
        /// Draws a <see cref="LayerMask"/> property as a themed dropdown: Nothing, Everything, then each named
        /// layer, toggled in a picker that stays open while layers are toggled.
        /// </summary>
        /// <param name="prop">A <see cref="LayerMask"/> property. Its <c>[Tooltip]</c> becomes the row's hover text.</param>
        /// <param name="label">The row's label, also the picker's heading.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <returns>The height the row used, or zero while its tier is hidden.</returns>
        public static float LayerMaskField(SerializedProperty prop, string label, FaceCueInspectorTier tier)
            => FaceCueEditorDrawers.LayerMaskField(prop, label, ToFieldTier(tier));

        /// <summary>
        /// Draws a read-only row: a label and a value the user cannot edit, for live status.
        /// </summary>
        /// <param name="label">The row's label.</param>
        /// <param name="value">The text to show.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <param name="tooltip">The row's hover text. Null for none.</param>
        public static void ReadOnlyTextRow(string label, string value, FaceCueInspectorTier tier, string tooltip = null)
            => FaceCueEditorDrawers.ReadOnlyTextRow(label, value, ToFieldTier(tier), tooltip: tooltip);

        /// <summary>
        /// Draws a read-only row inside <paramref name="position"/>.
        /// </summary>
        /// <param name="position">Where to draw. Its height should come from <see cref="ReadOnlyTextRowHeight"/>.</param>
        /// <param name="label">The row's label.</param>
        /// <param name="value">The text to show.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <param name="tooltip">The row's hover text. Null for none.</param>
        /// <returns>The height the row used, or zero while its tier is hidden.</returns>
        public static float ReadOnlyTextRow(Rect position, string label, string value, FaceCueInspectorTier tier,
            string tooltip = null)
            => FaceCueEditorDrawers.ReadOnlyTextRow(position, label, value, ToFieldTier(tier), tooltip);

        /// <summary>
        /// The height of one read-only row.
        /// </summary>
        /// <returns>The row's height.</returns>
        public static float ReadOnlyTextRowHeight()
            => FaceCueEditorDrawers.ReadOnlyTextRowHeight();

        /// <summary>
        /// Draws a themed dropdown over a list of text options, for a value held outside any serialized property.
        /// </summary>
        /// <param name="label">The row's label.</param>
        /// <param name="options">The choices, as shown in the dropdown.</param>
        /// <param name="getter">Returns the option currently picked.</param>
        /// <param name="setter">Called with the option the user picks.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <param name="tooltip">The row's hover text. Null for none.</param>
        /// <returns>The height the row used, or zero while its tier is hidden.</returns>
        public static float DropdownField(string label, IReadOnlyList<string> options, Func<string> getter,
            Action<string> setter, FaceCueInspectorTier tier, string tooltip = null)
            => FaceCueEditorDrawers.DropdownField(label, options, getter, setter, ToFieldTier(tier), tooltip);

        /// <summary>
        /// Draws a themed dropdown over a list of text options inside <paramref name="position"/>.
        /// </summary>
        /// <param name="position">Where to draw. Its height should come from <see cref="DropdownFieldHeight"/>.</param>
        /// <param name="label">The row's label.</param>
        /// <param name="options">The choices, as shown in the dropdown.</param>
        /// <param name="getter">Returns the option currently picked.</param>
        /// <param name="setter">Called with the option the user picks.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <param name="tooltip">The row's hover text. Null for none.</param>
        /// <returns>The height the row used, or zero while its tier is hidden.</returns>
        public static float DropdownField(Rect position, string label, IReadOnlyList<string> options,
            Func<string> getter, Action<string> setter, FaceCueInspectorTier tier, string tooltip = null)
            => FaceCueEditorDrawers.DropdownField(position, label, options, getter, setter, ToFieldTier(tier),
                tooltip);

        /// <summary>
        /// The height of one dropdown row.
        /// </summary>
        /// <returns>The row's height.</returns>
        public static float DropdownFieldHeight()
            => FaceCueEditorDrawers.DropdownFieldHeight();

        /// <summary>
        /// Draws a themed dropdown that picks any number of text options, for a value held outside any serialized
        /// property. Its list opens with Nothing and Everything above the options, and stays open while options
        /// are ticked and cleared.
        /// </summary>
        /// <param name="label">The row's label, also the heading of the open list.</param>
        /// <param name="options">The choices, as shown in the list. Each should appear once. An empty list draws the
        /// row disabled.</param>
        /// <param name="getter">Returns the options currently picked. A value that is not among
        /// <paramref name="options"/> is ignored.</param>
        /// <param name="setter">Called with the whole new selection each time the user ticks or clears an option, or
        /// picks Nothing or Everything. The selection holds only values from <paramref name="options"/>, in their
        /// order.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <param name="tooltip">The row's hover text. Null for none.</param>
        /// <returns>The height the row used, or zero while its tier is hidden.</returns>
        /// <remarks>
        /// Where <see cref="DropdownField(string, IReadOnlyList{string}, Func{string}, Action{string}, FaceCueInspectorTier, string)"/>
        /// picks one option and closes, this one keeps the list open so several can be picked in one go. Closed, the
        /// row reads Nothing, Everything, the one option picked, or how many of the options are picked.
        /// <para>
        /// The setter is called from the open list, outside the inspector's own drawing. To write the selection to
        /// serialized properties, call <c>serializedObject.Update()</c> before writing and
        /// <c>serializedObject.ApplyModifiedProperties()</c> after, inside the setter. A long list gets a search field.
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// FaceCueInspector.MultiSelectDropdownField("Groups", allGroups, () => picked,
        ///     selection => picked = new List&lt;string&gt;(selection), FaceCueInspectorTier.Basic);
        /// </code>
        /// </example>
        public static float MultiSelectDropdownField(string label, IReadOnlyList<string> options,
            Func<IEnumerable<string>> getter, Action<IReadOnlyList<string>> setter, FaceCueInspectorTier tier,
            string tooltip = null)
            => FaceCueEditorDrawers.MultiSelectDropdownField(label, options, getter, setter, ToFieldTier(tier),
                tooltip);

        /// <summary>
        /// Draws a themed dropdown whose value is the index of the picked option, for a value held outside any
        /// serialized property.
        /// </summary>
        /// <param name="label">The row's label.</param>
        /// <param name="options">The choices, as shown in the dropdown.</param>
        /// <param name="getter">Returns the index of the option currently picked.</param>
        /// <param name="setter">Called with the index of the option the user picks.</param>
        /// <param name="tier">The row's tier. The row is hidden while that tier's toggle is off.</param>
        /// <param name="tooltip">The row's hover text. Null for none.</param>
        /// <returns>The height the row used, or zero while its tier is hidden.</returns>
        public static float IntDropdownField(string label, IReadOnlyList<string> options, Func<int> getter,
            Action<int> setter, FaceCueInspectorTier tier, string tooltip = null)
            => FaceCueEditorDrawers.IntDropdownField(label, options, getter, setter, ToFieldTier(tier), tooltip);

        /// <summary>
        /// Draws a themed button across the row.
        /// </summary>
        /// <param name="label">The button's text.</param>
        /// <param name="onClick">Called when the button is clicked.</param>
        public static void Button(string label, Action onClick)
            => FaceCueEditorDrawers.Button(label, onClick);

        /// <summary>
        /// Draws a themed button with a label and optional icon and hover text.
        /// </summary>
        /// <param name="content">The button's text, icon and hover text.</param>
        /// <param name="onClick">Called when the button is clicked.</param>
        /// <param name="width">The button's width. Zero fills the row.</param>
        /// <param name="height">The button's height. A negative value uses the theme's row height.</param>
        /// <param name="verticalGutter">The space above and below the button. A negative value uses the theme's.</param>
        public static void Button(GUIContent content, Action onClick, float width = 0f, float height = -1f,
            float verticalGutter = -1f)
            => FaceCueEditorDrawers.Button(content, onClick, width: width, height: height,
                verticalGutter: verticalGutter);

        /// <summary>
        /// Draws a themed button inside <paramref name="position"/>.
        /// </summary>
        /// <param name="position">Where to draw. Its height should come from <see cref="ButtonRowHeight"/>.</param>
        /// <param name="content">The button's text, icon and hover text.</param>
        /// <param name="onClick">Called when the button is clicked.</param>
        /// <returns>The height the button used.</returns>
        public static float Button(Rect position, GUIContent content, Action onClick)
            => FaceCueEditorDrawers.Button(position, content, onClick);

        /// <summary>
        /// The height of one button row.
        /// </summary>
        /// <returns>The row's height.</returns>
        public static float ButtonRowHeight()
            => FaceCueEditorDrawers.ButtonRowHeight();

        /// <summary>
        /// A label column just wide enough for <paramref name="label"/>, with a little spare room.
        /// </summary>
        /// <param name="label">The widest label in the block of rows.</param>
        /// <returns>A width to assign to <c>EditorGUIUtility.labelWidth</c> around that block. Restore the
        /// previous width after it.</returns>
        public static float LabelWidthFor(string label)
            => FaceCueEditorDrawers.LabelWidthFor(label);

        /// <summary>
        /// The width of the tier stripe at the left edge of a themed row, which a rect-based row's content
        /// has to clear.
        /// </summary>
        public static float TierBarWidth => FaceCueEditorDrawers.TierBarWidth;

        /// <summary>
        /// The gap between the tier stripe and the content that follows it.
        /// </summary>
        public static float TierBarGap => FaceCueEditorDrawers.TierBarGap;

        /// <summary>
        /// Builds the key that a foldable section's open or closed state is stored under.
        /// </summary>
        /// <param name="prefix">A prefix unique to the inspector, such as <c>"MyGame.MySourceEditor."</c>.</param>
        /// <param name="owner">The inspected object, usually the editor's <c>target</c>, so each object keeps its
        /// own folds. Must not be null.</param>
        /// <param name="separator">The text placed between the owner and the section's name, such as <c>"."</c>.</param>
        /// <param name="name">The section's own name within the inspector.</param>
        /// <returns>The key to pass to <see cref="GetFold"/> and <see cref="SetFold"/>. Build it once and keep it,
        /// since the same parts always give the same key.</returns>
        public static string FoldKey(string prefix, UnityEngine.Object owner, string separator, string name)
            => FoldKey(prefix, owner.GetInstanceKey(), separator, name);

        /// <summary>
        /// Builds a fold key from a number that identifies the inspected object, instead of the object itself.
        /// Gives the same kind of key as <see cref="FoldKey(string, UnityEngine.Object, string, string)"/>, which
        /// is the usual call.
        /// </summary>
        /// <param name="prefix">A prefix unique to the inspector, such as <c>"MyGame.MySourceEditor."</c>.</param>
        /// <param name="ownerId">A number unique to the inspected object, so each object keeps its own folds.</param>
        /// <param name="separator">The text placed between the owner and the section's name, such as <c>"."</c>.</param>
        /// <param name="name">The section's own name within the inspector.</param>
        /// <returns>The key to pass to <see cref="GetFold"/> and <see cref="SetFold"/>.</returns>
        public static string FoldKey(string prefix, int ownerId, string separator, string name)
            => FaceCueSectionState.Key(prefix, ownerId, separator, name);

        /// <summary>
        /// Reads whether the section stored under <paramref name="key"/> is open.
        /// </summary>
        /// <param name="key">A key from <see cref="FoldKey(string, UnityEngine.Object, string, string)"/>.</param>
        /// <param name="defaultExpanded">The state to use the first time the section draws.</param>
        /// <returns>True when the section is open. A Collapse All or Expand All press on this inspector is
        /// answered here, the next time the section draws.</returns>
        public static bool GetFold(string key, bool defaultExpanded)
            => FaceCueSectionState.GetFold(key, defaultExpanded);

        /// <summary>
        /// Stores whether the section under <paramref name="key"/> is open. Call it after the
        /// <see cref="Section"/> that drew it.
        /// </summary>
        /// <param name="key">A key from <see cref="FoldKey(string, UnityEngine.Object, string, string)"/>.</param>
        /// <param name="expanded">The section's state after the user's click, if any.</param>
        public static void SetFold(string key, bool expanded)
            => FaceCueSectionState.SetFold(key, expanded);

        internal static FieldTier ToFieldTier(FaceCueInspectorTier tier)
        {
            switch (tier)
            {
                case FaceCueInspectorTier.Advanced: return FieldTier.Advanced;
                case FaceCueInspectorTier.Expert: return FieldTier.Expert;
                default: return FieldTier.Basic;
            }
        }

        private static FieldTier? ToFieldTier(FaceCueInspectorTier? tier)
            => tier.HasValue ? ToFieldTier(tier.Value) : (FieldTier?)null;
    }

    /// <summary>
    /// A themed, reorderable list for an array or list property, drawn in FaceCue's style.
    /// </summary>
    /// <remarks>
    /// Create it once, in the editor's <c>OnEnable</c>, and draw it each time with <see cref="DoLayoutList"/>.
    /// </remarks>
    public sealed class FaceCueInspectorList
    {
        private readonly ThemedReorderableList _list;

        /// <summary>
        /// Creates a list over <paramref name="arrayProp"/>.
        /// </summary>
        /// <param name="serializedObject">The editor's <c>serializedObject</c>.</param>
        /// <param name="arrayProp">The array or list property to show.</param>
        /// <param name="title">The list's title.</param>
        /// <param name="tier">The list's tier. The list is hidden while that tier's toggle is off.</param>
        /// <param name="allowAddRemove">True shows the buttons that add and remove elements.</param>
        public FaceCueInspectorList(SerializedObject serializedObject, SerializedProperty arrayProp, string title,
            FaceCueInspectorTier tier, bool allowAddRemove = true)
        {
            _list = new ThemedReorderableList(serializedObject, arrayProp, title, FaceCueInspector.ToFieldTier(tier),
                allowAddRemove);
        }

        /// <summary>
        /// Draws the list with a foldable title inside its rounded box.
        /// </summary>
        /// <param name="title">The title shown on the fold.</param>
        /// <param name="expanded">Whether the list is open. Read and store it the way a <see cref="FaceCueInspector.Section"/>
        /// fold is.</param>
        /// <param name="nestedBox">True when the list sits inside another box, so its own box is drawn to match.</param>
        public void DoLayoutList(string title, ref bool expanded, bool nestedBox = false)
            => _list.DoLayoutList(title, ref expanded, nestedBox);
    }
}
#endif
