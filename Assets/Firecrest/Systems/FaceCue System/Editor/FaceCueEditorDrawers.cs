// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{






    internal enum FieldTier
    {

        None,

        Basic,

        Advanced,

        Expert,




        DevOnly,
    }








    internal readonly struct EnumSegment
    {

        public readonly int Ordinal;
        [SclerotiumFougereCadge(kGuillocheDamaskColophonSissonne)] private const string kVolvaYarakGargouilladeSteek = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("PATZER_MUON_PILASTER")] private sealed class SclerotiumFougereCadge : Attribute { public SclerotiumFougereCadge(string text) { _ = text; } }
        public readonly string Label;

        [SclerotiumFougereCadge(kVolvaYarakGargouilladeSteek)] private const string kGuillocheDamaskColophonSissonne = "Recovering source from the compiled parts of this is not allowed.";
        public EnumSegment(int ordinal, string label)
        {
            Ordinal = ordinal;
            Label = label;
        }
    }







    internal static class FaceCueEditorDrawers
    {


        const int UseThemeDefault = -1;

        static readonly FaceCueThemer _t = new FaceCueThemer();



        static GUIStyle _segmentRowLabelStyle;


        public static FaceCueThemer Themer => _t;

        internal static IDisposable UsePreviewTheme(FaceCueEditorTheme theme)
            => _t.UsePreviewTheme(theme);






        public static void DeferredAction(Action action) => ThemedDrawers.DeferredAction(action);







        public static void BeginThemedInspector(bool isCustomEditor = true)
        {
            FaceCueInspectorCulling.SetOwner(0);
            _t.BeginThemedInspector(isCustomEditor);
            FaceCueSectionState.PushScope(0);
        }





        public static void BeginThemedInspector(int ownerId, bool isCustomEditor = true, bool cull = true)
        {
            FaceCueInspectorCulling.SetOwner(cull ? ownerId : 0);
            _t.BeginThemedInspector(isCustomEditor);
            FaceCueSectionState.PushScope(isCustomEditor ? ownerId : 0);
        }


        public static void EndThemedInspector(bool isCustomEditor = true)
        {
            try
            {
                _t.EndThemedInspector(isCustomEditor);
            }
            finally
            {
                FaceCueInspectorCulling.ClearOwner();
                FaceCueSectionState.PopScope();
            }
        }




        public static bool IsComponentExpanded(UnityEngine.Object target)
            => target != null && UnityEditorInternal.InternalEditorUtility.GetIsInspectorExpanded(target);












        public static void BodyOrPlaceholder(Action body,
            string emptyMessage = null)
        {
            Rect bodyRect;
            using (var scope = new EditorGUILayout.VerticalScope())
            {
                body();
                bodyRect = scope.rect;
            }
            if (bodyRect.height < 1f)
            {
                InfoBox(emptyMessage ?? TierGateHint(), MessageType.Info);
            }
        }





        public const string TierTogglesInWindow = "at the top of this window";

        const string TierTogglesInInspector = "at the top of this inspector";













        public static string TierGateHint(string toggleLocation = null)
        {
            if (!FaceCueTierState.AdvancedAvailable && !FaceCueTierState.ExpertAvailable)
            {
                return "Everything here is Advanced or Expert, and neither tier is enabled for " +
                       "this project yet. Enable one in the FaceCue Hub, then use the tier " +
                       "toggles to show these settings.";
            }

            if (string.IsNullOrEmpty(toggleLocation))
            {
                toggleLocation = FaceCueSectionState.CurrentScope != 0
                    ? TierTogglesInInspector
                    : "on the FaceCue Brain";
            }

            return "Everything here is Advanced or Expert. Use the tier toggles " + toggleLocation +
                   " to show these settings.";
        }






        public static Color TierColor(FieldTier tier) => tier switch
        {
            FieldTier.Basic     => _t.TierColor(ThemedDrawers.TierRole.Basic),
            FieldTier.Advanced  => _t.TierColor(ThemedDrawers.TierRole.Advanced),
            FieldTier.Expert    => _t.TierColor(ThemedDrawers.TierRole.Expert),
            FieldTier.DevOnly   => _t.TierDevOnlyColor,
            _                   => _t.TierColor(ThemedDrawers.TierRole.None),
        };


        public static void DrawTierBar(Rect rowRect, FieldTier tier)
            => _t.DrawTierBar(rowRect, TierColor(tier));
























        public static void TierToggles()
        {
            float chromeHeight = EditorGUIUtility.singleLineHeight + FieldHeightPadding;
            float gutter = RowVerticalPadding;
            const float buttonGap = 4f;

            Color advancedTint = new Color(0xBB / 255f, 0x8F / 255f, 0x1C / 255f, 1f);
            Color expertTint   = new Color(0x8C / 255f, 0x1B / 255f, 0x1B / 255f, 1f);

            int foldScope = FaceCueSectionState.CurrentScope;

            EditorGUILayout.BeginHorizontal();
            try
            {
                bool advancedAvail = FaceCueTierState.AdvancedAvailable;
                bool expertAvail   = FaceCueTierState.ExpertAvailable;

                if (advancedAvail)
                {
                    ToggleButton(
                        onLabel: "Advanced", offLabel: "Advanced",
                        getter: () => FaceCueTierState.ShowAdvanced,
                        setter: v => FaceCueTierState.ShowAdvanced = v,
                        overrideOnBorder: advancedTint,
                        overrideOnLabelColor: advancedTint,
                        width: 100f, height: chromeHeight, verticalGutter: gutter);
                }

                if (advancedAvail && expertAvail) GUILayout.Space(buttonGap);

                if (expertAvail)
                {
                    ToggleButton(
                        onLabel: "Expert", offLabel: "Expert",
                        getter: () => FaceCueTierState.ShowExpert,
                        setter: v => FaceCueTierState.ShowExpert = v,
                        overrideOnBorder: expertTint,
                        overrideOnLabelColor: expertTint,
                        width: 100f, height: chromeHeight, verticalGutter: gutter);
                }

                GUILayout.FlexibleSpace();

                if (foldScope != 0)
                {
                    Button(
                        new GUIContent("Collapse All", "Collapse every section in this inspector."),
                        () => FaceCueSectionState.RequestCollapseAll(foldScope),
                        width: 100f, height: chromeHeight, verticalGutter: gutter);

                    GUILayout.Space(buttonGap);

                    Button(
                        new GUIContent("Expand All", "Expand every section in this inspector."),
                        () => FaceCueSectionState.RequestExpandAll(foldScope),
                        width: 100f, height: chromeHeight, verticalGutter: gutter);
                }
            }
            finally
            {
                EditorGUILayout.EndHorizontal();
            }
        }


        public static void Checkbox(Rect rect, bool current, Action<bool> setter)
            => _t.Checkbox(rect, current, setter);


        public static float TierBarWidth => _t.TierBarWidthMetric;














        public static void PrefabOverrideStripe(Rect rowRect, params SerializedProperty[] props)
        {
            if (props == null || Event.current.type != EventType.Repaint) return;

            bool overridden = false;
            foreach (SerializedProperty p in props)
                if (p != null && p.prefabOverride) { overridden = true; break; }
            if (!overridden) return;

            float w = _t.PrefabOverrideStripeWidthMetric;
            if (w <= 0f) return;

            float h = rowRect.height * Mathf.Clamp01(_t.PrefabOverrideStripeHeightPctMetric);
            EditorGUI.DrawRect(new Rect(
                    rowRect.x + _t.PrefabOverrideRowIndentMetric - _t.PrefabOverrideStripeGapMetric,
                    rowRect.y + (rowRect.height - h) * 0.5f, w, h),
                _t.PrefabOverrideStripeColorMetric);
        }








        public static void PropertyContextMenu(Rect rect, SerializedProperty prop)
            => EditorPropertyContextMenu.Handle(rect, prop);













        public static void PropertyGroupContextMenu(Rect rect, params SerializedProperty[] props)
        {
            if (props == null || props.Length == 0) return;

            Event evt = Event.current;
            if (evt == null) return;
            bool rightClick = (evt.type == EventType.MouseDown && evt.button == 1)
                || evt.type == EventType.ContextClick;
            if (!rightClick || !rect.Contains(evt.mousePosition)) return;

            var live = new List<SerializedProperty>();
            foreach (SerializedProperty p in props)
                if (p != null) live.Add(p.Copy());
            if (live.Count == 0) return;

            UnityEngine.Object target = live[0].serializedObject.targetObject;
            if (target == null || !PrefabUtility.IsPartOfPrefabInstance(target)) return;

            var prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(target);
            string assetPath = prefabRoot != null
                ? PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(prefabRoot)
                : null;
            string prefabName = !string.IsNullOrEmpty(assetPath)
                ? System.IO.Path.GetFileNameWithoutExtension(assetPath)
                : "Prefab";

            bool anyOverride = false;
            foreach (SerializedProperty p in live) anyOverride |= p.prefabOverride;

            var menu = new GenericMenu();
            var applyLabel = new GUIContent("Apply All to Prefab '" + prefabName + "'");
            if (anyOverride && !string.IsNullOrEmpty(assetPath))
                menu.AddItem(applyLabel, false, () =>
                {
                    foreach (SerializedProperty p in live)
                        if (p.prefabOverride)
                            PrefabUtility.ApplyPropertyOverride(p, assetPath, InteractionMode.UserAction);
                });
            else
                menu.AddDisabledItem(applyLabel);

            var revertLabel = new GUIContent("Revert All");
            if (anyOverride)
                menu.AddItem(revertLabel, false, () =>
                {
                    foreach (SerializedProperty p in live)
                        if (p.prefabOverride)
                            PrefabUtility.RevertPropertyOverride(p, InteractionMode.UserAction);
                });
            else
                menu.AddDisabledItem(revertLabel);

            menu.ShowAsContext();
            evt.Use();
        }


        public static float TierBarGap => _t.TierBarGapMetric;










        public static void ReadoutBar(Rect track, float t, bool muted = false)
        {
            if (Event.current.type != EventType.Repaint) return;

            t = Mathf.Clamp01(t);
            EditorGUI.DrawRect(track, new Color(0.18f, 0.18f, 0.18f, 1f));

            Color fill = muted
                ? new Color(0.45f, 0.45f, 0.55f, 1f)
                : Color.Lerp(new Color(0.55f, 0.35f, 0.2f, 1f), new Color(0.3f, 0.65f, 0.35f, 1f), t);
            EditorGUI.DrawRect(new Rect(track.x, track.y, track.width * t, track.height), fill);
        }









        public static void LabelWithTierStripe(string text, FieldTier tier, GUIStyle style,
            float totalWidth, float height)
        {
            float stripeW   = _t.TierBarWidthMetric;
            float stripeGap = _t.TierBarGapMetric;
            float stripePct = _t.TierBarHeightPctMetric;
            Color color     = TierColor(tier);

            Rect stripeRect = GUILayoutUtility.GetRect(stripeW, height,
                GUILayout.Width(stripeW), GUILayout.Height(height));

            if (Event.current.type == EventType.Repaint
                && color.a > 0f && stripeW > 0f)
            {
                float availH = height - 2f;
                float barH   = availH * Mathf.Clamp01(stripePct);
                Rect barRect = new Rect(stripeRect.x,
                    stripeRect.y + 1f + (availH - barH) * 0.5f,
                    stripeW, barH);
                EditorGUI.DrawRect(barRect, color);
            }
            GUILayout.Space(stripeGap);

            float labelTextWidth = Mathf.Max(0f, totalWidth - stripeW - stripeGap);
            EditorGUILayout.LabelField(text, style,
                GUILayout.Width(labelTextWidth), GUILayout.Height(height));
        }


        public static float TierInsetX => _t.TierInsetX;


        public static float RowContentInsetX => _t.RowContentInsetX;












        public static void LabeledToggleButton(string label, string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter,
            FieldTier tier = FieldTier.Basic, string tooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            _t.LabeledToggleButton(label, onLabel, offLabel, getter, setter, TierColor(tier), tooltip);
        }


        public static float RowVerticalPadding => _t.RowVerticalPadding;


        public static float FieldHeightPadding => _t.FieldHeightPadding;


        public static void DrawRuntimeOverrideOutline(Rect fieldRect)
        {
            if (Event.current.type != EventType.Repaint) return;
            float radius = _t.FaceCueNewEntryHighlightRadius;
            FaceCueClusterCard.DrawRoundedRectOutline(fieldRect,
                _t.FaceCueUnassignedHighlight, _t.RegistryEntryOutlineThickness,
                new Vector4(radius, radius, radius, radius));
        }


        public static Color TextColor => _t.TextColor;


        public static Color ButtonLabelColor => _t.FaceCueButtonLabelColor;




        public static float HelpButtonSize            => _t.FaceCueHelpButtonSize;
        public static float HelpButtonRightGutter     => _t.FaceCueHelpButtonRightGutter;
        public static Color HelpButtonGlyphColor      => _t.FaceCueHelpButtonGlyphColor;
        public static Color HelpButtonBackground      => _t.FaceCueHelpButtonBackground;
        public static Color HelpButtonBackgroundHover => _t.FaceCueHelpButtonBackgroundHover;
        public static Color HelpButtonBackgroundDown  => _t.FaceCueHelpButtonBackgroundDown;
        public static Color HelpButtonBorderColor     => _t.FaceCueHelpButtonBorderColor;
        public static int   HelpButtonGlyphSize       => _t.FaceCueHelpButtonGlyphSize;
        public static float HelpButtonBorderThickness => _t.FaceCueHelpButtonBorderThickness;




        private static readonly System.Collections.Generic.Dictionary<string, Texture2D> _editorIconCache
            = new System.Collections.Generic.Dictionary<string, Texture2D>();







        public static Texture2D LoadEditorIcon(string filenameStem)
        {
            if (string.IsNullOrEmpty(filenameStem)) return null;
            if (_editorIconCache.TryGetValue(filenameStem, out var cached))
                return cached;

            Texture2D tex = null;
            string dir = FaceCuePaths.EditorIconsDir;
            if (!string.IsNullOrEmpty(dir))
            {
                tex = FaceCuePaths.LoadIcon($"{dir}/{filenameStem}");
            }
            _editorIconCache[filenameStem] = tex;
            return tex;
        }

















        public static void DrawEditorIcon(Rect rect, Texture2D icon, Color tint, float inset = 4f,
            float? chromeSize = null)
        {
            if (icon == null) return;
            if (Event.current == null || Event.current.type != EventType.Repaint) return;
            float chrome = chromeSize ?? Mathf.Min(rect.width, rect.height);
            float side = Mathf.Max(0f, chrome - inset * 2f);
            if (side <= 0f) return;




            var alignedRect = ThemedPrimitives.PixelAlignRectPreserveSize(rect);
            float xOffset = Mathf.Max(0f, (alignedRect.width - chrome) * 0.5f);
            Rect inner = new Rect(alignedRect.x + xOffset + inset,
                alignedRect.y + inset, side, side);
            GUI.DrawTexture(inner, icon, ScaleMode.ScaleToFit,
                alphaBlend: true, imageAspect: 0f,
                color: tint,
                borderWidth: 0f, borderRadius: 0f);
        }








        public static void DrawFoldArrow(Rect rect, bool expanded, GUIStyle style)
            => ThemedPrimitives.DrawFoldArrow(rect, expanded, style);












        public static void DrawArrow(Rect rect, ThemedPrimitives.ArrowDirection direction, GUIStyle style)
            => ThemedPrimitives.DrawArrow(rect, direction, style);



        private static GUIStyle _iconGlyphStyle;

















        public static void DrawIconOrGlyph(Rect rect, string iconStem, string glyph, Color tint,
            float inset = 4f, float? chromeSize = null, int glyphFontSize = 0)
        {
            Texture2D icon = LoadEditorIcon(iconStem);
            if (icon != null)
            {
                DrawEditorIcon(rect, icon, tint, inset, chromeSize);
                return;
            }
            if (Event.current == null || Event.current.type != EventType.Repaint) return;
            DrawGlyphFallback(rect, glyph, tint, glyphFontSize);
        }

        private static GUIStyle _trailingIconLabelStyle;




















        public static void DrawButtonLabelWithTrailingIcon(Rect buttonRect, string label,
            string iconStem, string glyph,
            float iconZone = 16f, float rightPad = 8f, int glyphFontSize = 13,
            float leftPad = 12f, float middleGap = 2f)
        {
            if (Event.current == null || Event.current.type != EventType.Repaint) return;

            Rect iconRect = new Rect(buttonRect.xMax - iconZone - rightPad,
                buttonRect.y + (buttonRect.height - iconZone) * 0.5f, iconZone, iconZone);
            DrawIconOrGlyph(iconRect, iconStem, glyph, ButtonLabelColor,
                inset: 1f, glyphFontSize: glyphFontSize);

            _trailingIconLabelStyle ??= new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleCenter,
            };
            _trailingIconLabelStyle.normal.textColor = ButtonLabelColor;
            Rect textRect = new Rect(buttonRect.x + leftPad, buttonRect.y,
                (iconRect.x - middleGap) - (buttonRect.x + leftPad), buttonRect.height);
            GUI.Label(textRect, label, _trailingIconLabelStyle);
        }



        private static GUIStyle _leadingIconLabelStyle;
        private static GUIStyle LeadingIconLabelStyle =>
            _leadingIconLabelStyle ??= new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleLeft,
            };

















        public static float ButtonWidthForLeadingIcon(string label, bool hasIcon = true,
            float iconZone = 16f, float gap = 6f, float sidePad = 12f)
        {
            float text = LeadingIconLabelStyle.CalcSize(new GUIContent(label ?? string.Empty)).x;
            float icon = hasIcon ? iconZone + gap : 0f;
            return Mathf.Ceil(text + icon + sidePad * 2f);
        }





















        public static void DrawButtonLabelWithLeadingIcon(Rect buttonRect, string label, Texture icon,
            float iconZone = 16f, float gap = 6f)
        {
            if (Event.current == null || Event.current.type != EventType.Repaint) return;

            const float disabledFade = 0.4f;
            float alpha = GUI.enabled ? 1f : disabledFade;

            GUIStyle style = LeadingIconLabelStyle;
            Color labelColor = ButtonLabelColor;
            labelColor.a *= alpha;
            style.normal.textColor = labelColor;

            float textWidth = style.CalcSize(new GUIContent(label ?? string.Empty)).x;
            float iconWidth = icon != null ? iconZone + gap : 0f;
            float groupX = buttonRect.x + Mathf.Max(0f, (buttonRect.width - (iconWidth + textWidth)) * 0.5f);

            if (icon != null)
            {
                var iconRect = new Rect(groupX, buttonRect.y + (buttonRect.height - iconZone) * 0.5f,
                    iconZone, iconZone);
                GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, alphaBlend: true, imageAspect: 0f,
                    color: new Color(1f, 1f, 1f, alpha), borderWidth: 0f, borderRadius: 0f);
            }

            var textRect = new Rect(groupX + iconWidth, buttonRect.y, textWidth, buttonRect.height);
            GUI.Label(textRect, label, style);
        }








        public static void VerticalHairline(Rect rect, float verticalInset = 4f)
        {
            if (Event.current == null || Event.current.type != EventType.Repaint) return;

            float height = Mathf.Max(0f, rect.height - verticalInset * 2f);
            if (height <= 0f) return;

            var line = new Rect(Mathf.Round(rect.center.x), rect.y + verticalInset, 1f, height);
            EditorGUI.DrawRect(line, TitleHairlineColor);
        }













        public static void DrawIconOrGlyph(Rect rect, string iconStem, Color tint,
            Action<Rect, Color> drawGlyph, float inset = 4f, float? chromeSize = null)
        {
            Texture2D icon = LoadEditorIcon(iconStem);
            if (icon != null)
            {
                DrawEditorIcon(rect, icon, tint, inset, chromeSize);
                return;
            }
            drawGlyph?.Invoke(rect, tint);
        }






        [InitializeOnLoadMethod]
        private static void RegisterIconGlyphResolver()
        {
            ThemedPrimitives.IconGlyphResolver = ResolveIconGlyph;
            ThemedPrimitives.ArrowIconResolver = ResolveArrowIcon;
        }

        private static bool ResolveArrowIcon(Rect rect, ThemedPrimitives.ArrowDirection direction, Color tint)
        {
            string stem = direction switch
            {
                ThemedPrimitives.ArrowDirection.Right => "arrow_right",
                ThemedPrimitives.ArrowDirection.Up    => "arrow_up",
                ThemedPrimitives.ArrowDirection.Left  => "arrow_left",
                _                                     => "arrow_down",
            };
            Texture2D icon = LoadEditorIcon(stem);
            if (icon == null) return false;
            DrawEditorIcon(rect, icon, tint, inset: 0f);
            return true;
        }

        private static bool ResolveIconGlyph(Rect rect, string label, Color color)
        {
            string stem;
            switch (label)
            {
                case "⚙": stem = "settings"; break;
                case "↻": stem = "reload";   break;
                case "✖":
                case "✕":
                case "×": stem = "x";        break;
                case "?": stem = "help";     break;
                default:  return false;
            }
            DrawIconOrGlyph(rect, stem, label, color, inset: 3f);
            return true;
        }

        private static void DrawGlyphFallback(Rect rect, string glyph, Color tint, int fontSize)
        {
            if (string.IsNullOrEmpty(glyph)) return;
            _iconGlyphStyle ??= new GUIStyle(GUIStyle.none)
            {
                alignment = TextAnchor.MiddleCenter,
                clipping = TextClipping.Clip,
                wordWrap = false,
                richText = false,
                margin = new RectOffset(0, 0, 0, 0),
                padding = new RectOffset(0, 0, 0, 0),
                overflow = new RectOffset(0, 0, 0, 0),
                font = EditorStyles.label.font,
            };
            _iconGlyphStyle.fontSize = fontSize > 0
                ? fontSize
                : Mathf.RoundToInt(Mathf.Clamp(Mathf.Min(rect.width, rect.height) * 0.8f, 12f, 40f));
            _iconGlyphStyle.normal.textColor = tint;
            GUI.Label(ThemedPrimitives.PixelAlignRectPreserveSize(rect), glyph, _iconGlyphStyle);
        }


        private static readonly Color PlayLockMutedColor = new Color(0.60f, 0.56f, 0.44f, 1f);

        private static GUIStyle _playLockTitleStyle;
        private static GUIStyle PlayLockTitleStyle => _playLockTitleStyle ??=
            new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter };

        private static GUIStyle _playLockSubtitleStyle;
        private static GUIStyle PlayLockSubtitleStyle => _playLockSubtitleStyle ??=
            new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter };

        private static GUIStyle _playLockBodyStyle;
        private static GUIStyle PlayLockBodyStyle => _playLockBodyStyle ??=
            new GUIStyle(EditorStyles.centeredGreyMiniLabel) { wordWrap = true };














        public static bool DrawPlayModeLockedOverlay(string title, string body,
            string unlockTitle = null, string unlockBody = null, Texture causeIcon = null)
        {
            bool allowUnlock = !string.IsNullOrEmpty(unlockBody);
            bool pressed = false;

            GUILayout.FlexibleSpace();
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                using (new EditorGUILayout.VerticalScope(GUILayout.Width(360f)))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        GUILayout.FlexibleSpace();
                        Rect box = GUILayoutUtility.GetRect(56f, 56f,
                            GUILayout.Width(56f), GUILayout.Height(56f));
                        if (Event.current.type == EventType.Repaint)
                            DrawIconOrGlyph(box, "locked", PlayLockMutedColor,
                                DrawLockGlyph, inset: 0f);
                        if (allowUnlock)
                        {
                            EditorGUIUtility.AddCursorRect(box, MouseCursor.Link);
                            if (Event.current.type == EventType.MouseDown
                                && box.Contains(Event.current.mousePosition))
                            {
                                pressed = true;
                                Event.current.Use();
                            }
                        }
                        GUILayout.FlexibleSpace();
                    }

                    EditorGUILayout.Space(8);
                    EditorGUILayout.LabelField(title, PlayLockTitleStyle);
                    EditorGUILayout.Space(2);
                    if (causeIcon != null) DrawPlayLockBodyBesideIcon(body, causeIcon);
                    else EditorGUILayout.LabelField(body, PlayLockBodyStyle);

                    if (allowUnlock)
                    {
                        EditorGUILayout.Space(8);
                        if (!string.IsNullOrEmpty(unlockTitle))
                        {
                            EditorGUILayout.LabelField(unlockTitle, PlayLockSubtitleStyle);
                            EditorGUILayout.Space(2);
                        }
                        EditorGUILayout.LabelField(unlockBody, PlayLockBodyStyle);
                    }
                }
                GUILayout.FlexibleSpace();
            }
            GUILayout.FlexibleSpace();
            return pressed;
        }

        private static GUIStyle _playLockBodyLeftStyle;
        private static GUIStyle PlayLockBodyLeftStyle => _playLockBodyLeftStyle ??=
            new GUIStyle(PlayLockBodyStyle) { alignment = TextAnchor.UpperLeft };



        private static void DrawPlayLockBodyBesideIcon(string body, Texture icon)
        {
            const float columnWidth = 360f, iconSize = 40f, gap = 12f;
            var content = new GUIContent(body);
            float textWidth = columnWidth - iconSize - gap;
            float textHeight = PlayLockBodyLeftStyle.CalcHeight(content, textWidth);
            float rowHeight = Mathf.Max(iconSize, textHeight);
            Rect row = GUILayoutUtility.GetRect(columnWidth, rowHeight,
                GUILayout.Width(columnWidth), GUILayout.Height(rowHeight));
            if (Event.current.type == EventType.Repaint)
                GUI.DrawTexture(new Rect(row.x, row.y + (rowHeight - iconSize) * 0.5f, iconSize, iconSize), icon, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(row.x + iconSize + gap, row.y + (rowHeight - textHeight) * 0.5f, textWidth, textHeight),
                content, PlayLockBodyLeftStyle);
        }



        private static void DrawLockGlyph(Rect r, Color color)
        {
            float thick = Mathf.Max(2f, r.width * 0.10f);
            float shW = r.width * 0.46f;
            float shH = r.height * 0.50f;
            float shX = r.x + (r.width - shW) * 0.5f;
            EditorGUI.DrawRect(new Rect(shX, r.y, shW, thick), color);
            EditorGUI.DrawRect(new Rect(shX, r.y, thick, shH), color);
            EditorGUI.DrawRect(new Rect(shX + shW - thick, r.y, thick, shH), color);

            float bodyH = r.height * 0.55f;
            Rect body = new Rect(r.x + r.width * 0.14f, r.yMax - bodyH, r.width * 0.72f, bodyH);
            float radius = Mathf.Min(body.width, body.height) * 0.18f;
            GUI.DrawTexture(body, Texture2D.whiteTexture, ScaleMode.StretchToFill, true,
                0f, color, Vector4.zero, new Vector4(radius, radius, radius, radius));
        }


        public static float ButtonHeight => _t.ButtonHeight;


        public static float CompositeFoldoutBodyIndent => _t.CompositeFoldoutBodyIndent;


        public static float CompositeFoldoutLeftSpacing => _t.CompositeFoldoutLeftSpacing;


        public static float CompositeFoldoutRightSpacing => _t.CompositeFoldoutRightSpacing;


        public static float CompositeFoldoutTopSpacing => _t.CompositeFoldoutTopSpacing;


        public static float CompositeFoldoutBottomSpacing => _t.CompositeFoldoutBottomSpacing;


        [Obsolete("Use CompositeFoldoutBodyIndent.")]
        public static float FoldoutBodyIndent => CompositeFoldoutBodyIndent;


        public static int ArrowFontSize => _t.ArrowFontSize;


        public static float NestedSectionIndent => _t.NestedSectionIndent;


        public static Color ListSurfaceBackground => _t.ListSurfaceBackground;


        public static Color ListSurfaceBorder => _t.ListSurfaceBorder;


        public static Color ListElementBackground => _t.ListElementBackground;


        public static Color ListElementBorder => _t.ListElementBorder;


        public static Color ListElementSelectedBackground => _t.ListElementSelectedBackground;


        public static Color ListAccentColor => _t.ListAccentColor;


        public static Color ListElementSeparatorColor => _t.ListElementSeparatorColor;


        public static Color ListTitleText => _t.ListTitleText;


        public static Color ListFoldoutArrow => _t.ListFoldoutArrow;


        public static Color ListDragIndicator => _t.ListDragIndicator;


        public static float ListAccentThickness => _t.ListAccentThickness;


        public static float ListElementSeparatorThickness => _t.ListElementSeparatorThickness;

        [PicotTattingLatticino(s_levadeVellum)] private const string cringleTressure = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("TAUON_CHYPRE")] private sealed class PicotTattingLatticino : Attribute { public PicotTattingLatticino(string text) { _ = text; } }
        public static float ListElementSeparatorWidthRatio => _t.ListElementSeparatorWidthRatio;


        public static float ListElementRadius => _t.ListElementRadius;


        public static float ListElementBorderThickness => _t.ListElementBorderThickness;


        public static float ListElementRowSpacingTop => _t.ListElementRowSpacingTop;


        public static float ListElementRowSpacingBottom => _t.ListElementRowSpacingBottom;


        public static float ListElementBackgroundInsetLeft => _t.ListElementBackgroundInsetLeft;


        public static float ListElementBackgroundInsetRight => _t.ListElementBackgroundInsetRight;


        public static float ListElementBackgroundInsetTop => _t.ListElementBackgroundInsetTop;


        public static float ListElementBackgroundInsetBottom => _t.ListElementBackgroundInsetBottom;


        public static float ListTitleRowsSpacing => _t.ListTitleRowsSpacing;


        public static float ListArrowWidth => _t.ListArrowWidth;


        public static float ListArrowLeftSpacing => _t.ListArrowLeftSpacing;


        public static float ListArrowLabelGap => _t.ListArrowLabelGap;


        public static float ListContentHorizontalPadding => _t.ListContentHorizontalPadding;


        public static float ListElementContentLeftPadding => _t.ListElementContentLeftPadding;


        public static float ListElementContentRightPadding => _t.ListElementContentRightPadding;


        public static float ListElementContentTopPadding => _t.ListElementContentTopPadding;


        public static float ListElementContentBottomPadding => _t.ListElementContentBottomPadding;


        public static ListRemoveButtonPlacement ListRemoveButtonMode => _t.ListRemoveButtonMode;


        public static float ListRemoveButtonTopOffset => _t.ListRemoveButtonTopOffset;
        public static ListButtonStyle ListAddButtonStyle => _t.ListAddButtonStyle;
        public static float ListAddButtonSize => _t.ListAddButtonSize;
        public static ListButtonStyle ListRemoveButtonStyle => _t.ListRemoveButtonStyle;
        public static float ListRemoveButtonSize => _t.ListRemoveButtonSize;


        public static float BareButton(Rect position, GUIContent content, Action onClick,
            float? overrideSize = null, float? overrideIconScale = null,
            float? overrideVerticalOffset = null)
            => _t.BareButton(position, content, onClick, overrideSize,
                overrideIconScale: overrideIconScale,
                overrideVerticalOffset: overrideVerticalOffset);


        public static Color BareButtonIconColorFor(Rect position)
            => _t.BareButtonIconColorFor(position);


        public static float ListElementHeight(float contentHeight)
            => _t.ListElementHeight(contentHeight);


        public static Rect ListElementContentRect(Rect rect)
            => _t.ListElementContentRect(rect);


        public static float ListTitle(Rect position, string title, string subtitle = null,
            bool withLine = false, bool nested = false)
            => _t.ListTitle(position, title, subtitle, withLine, nested);


        public static float ListTitle(Rect position, string title, ref bool expanded,
            bool withLine = false, bool nested = true)
            => _t.ListTitle(position, title, ref expanded, withLine, nested);


        public static float ListTitleHeight(string subtitle = null, bool expanded = true,
            bool foldable = false, bool withLine = false, bool nested = true)
            => _t.ListTitleHeight(subtitle, expanded, foldable, withLine, nested);


        public static void DrawListRowsSurface(Rect rect)
            => _t.DrawListRowsSurface(rect);


        public static void DrawListElementTray(Rect rect, bool selected)
            => _t.DrawListElementTray(rect, selected);


        public static void DrawListRowsAccents(Rect rect)
            => _t.DrawListRowsAccents(rect);


        public static void DrawListElementSeparator(Rect rowsRect, float centerY)
            => _t.DrawListElementSeparator(rowsRect, centerY);


        public static Rect DrawListTitleTierStripe(Rect row, FieldTier tier)
            => _t.DrawListTitleTierStripe(row, TierColor(tier));


        public static void DrawListExtendedTierStripe(Rect boxRect, FieldTier tier)
            => _t.DrawListExtendedTierStripe(boxRect, TierColor(tier));


        public static float TierBarStartOffset => _t.TierBarStartOffset;


        public static float ListOutsideStripeBoxGap => _t.ListOutsideStripeBoxGap;


        public static float ListOutsideBoxStartOffset => _t.ListOutsideBoxStartOffset;


        public static float StandardFieldRowHeight => _t.StandardFieldRowHeight;


        public static int ListTitleFontSize => _t.ListTitleFontSize;


        public static bool ListTierStripeInsideBox => _t.ListTierStripeInsideBox;


        public static bool ListTierStripeExtendVertical => _t.ListTierStripeExtendVertical;


        public static Color DisabledButtonBorder => _t.DisabledButtonBorder;


        public static Color DisabledText => _t.DisabledText;


        public static Color PanelSurface => _t.PanelSurface;


        public static Color ToolbarSurface => EditorTheme.HexColor("#2A2620");


        public static Color HeadlessBoxBackground => _t.HeadlessBoxBackground;


        public static Rect LastDropdownActivatorRect => _t.LastActivatedDropdownRect;


        public static Color SectionHeaderBackground => _t.FaceCueSectionHeaderBackground;

        public static Color SectionBackground       => _t.FaceCueSectionBackground;

        public static Color TitleHairline           => _t.FaceCueTitleHairlineColor;

        public static Color SectionBorder           => _t.FaceCueSectionBorder;

        public static Color SectionArrowColor       => _t.FaceCueSectionArrowColor;
        public static float NestedTitleHeaderLeftSpacing => _t.FaceCueNestedTitleHeaderLeftSpacing;

        public static float NestedTitleHeaderTopSpacing => _t.FaceCueNestedTitleHeaderTopSpacing;

        public static float NestedTitleContentLeftSpacing => _t.FaceCueNestedTitleContentLeftSpacing;

        public static float SectionRadius           => _t.FaceCueSectionRadius;

        public static float SectionBorderThickness  => _t.FaceCueSectionBorderThickness;

        public static float SectionHeaderHeight     => _t.FaceCueSectionHeaderHeight;

        public static float NestedSectionHeaderHeight => _t.FaceCueNestedSectionHeaderHeight;



        public static Color ClusterSectionBackground          => _t.FaceCueClusterSectionBackground;
        public static Color ClusterSectionBorder              => _t.FaceCueClusterSectionBorder;
        public static Color ClusterSectionHeaderBackground    => _t.FaceCueClusterSectionHeaderBackground;
        public static Color ClusterSectionArrowColor          => _t.FaceCueClusterSectionArrowColor;
        public static Color ClusterSectionCountBadgeBackground => _t.FaceCueClusterSectionCountBadgeBackground;
        public static Color ClusterSectionCountBadgeBorder    => _t.FaceCueClusterSectionCountBadgeBorder;
        public static Color ClusterSectionCountBadgeText      => _t.FaceCueClusterSectionCountBadgeText;
        public static float ClusterSectionRadius              => _t.FaceCueClusterSectionRadius;
        public static float ClusterSectionCountBadgeRadius    => _t.FaceCueClusterSectionCountBadgeRadius;
        public static float ClusterSectionBorderThickness     => _t.FaceCueClusterSectionBorderThickness;
        public static float ClusterSectionHeaderHeight        => _t.FaceCueClusterSectionHeaderHeight;
        public static float ClusterSectionHeaderPadding       => _t.FaceCueClusterSectionHeaderPadding;
        public static float ClusterSectionArrowWidth          => _t.FaceCueClusterSectionArrowWidth;
        public static float ClusterSectionToggleWidth         => _t.FaceCueClusterSectionToggleWidth;
        public static float ClusterSectionRemoveWidth         => _t.FaceCueClusterSectionRemoveWidth;
        public static float ClusterSectionCountBadgeWidth     => _t.FaceCueClusterSectionCountBadgeWidth;
        public static float ClusterSectionCountBadgeHeight    => _t.FaceCueClusterSectionCountBadgeHeight;
        public static int   ClusterSectionHeaderFontSize      => _t.FaceCueClusterSectionHeaderFontSize;
        public static int   ClusterSectionCountBadgeFontSize  => _t.FaceCueClusterSectionCountBadgeFontSize;
        public static float ClusterSectionTopSpacing          => _t.FaceCueClusterSectionTopSpacing;
        public static float ClusterSectionBottomSpacing       => _t.FaceCueClusterSectionBottomSpacing;
        public static float ClusterSectionContentLeftSpacing  => _t.FaceCueClusterSectionContentLeftSpacing;
        public static float ClusterSectionContentRightSpacing => _t.FaceCueClusterSectionContentRightSpacing;
        public static float ClusterSectionContentTopSpacing   => _t.FaceCueClusterSectionContentTopSpacing;
        public static float ClusterSectionContentBottomSpacing => _t.FaceCueClusterSectionContentBottomSpacing;



        public static Color ClusterSectionLockedNameBackground => _t.FaceCueClusterSectionLockedNameBackground;
        public static Color ClusterSectionLockedNameBorder     => _t.FaceCueClusterSectionLockedNameBorder;
        public static Color ClusterSectionLockedNameText       => _t.FaceCueClusterSectionLockedNameText;


        public static Color DualEyeSideBadgeBackground => _t.FaceCueDualEyeSideBadgeBackground;
        public static Color DualEyeSideBadgeBorder     => _t.FaceCueDualEyeSideBadgeBorder;
        public static Color DualEyeSideBadgeText       => _t.FaceCueDualEyeSideBadgeText;
        public static float DualEyeSideBadgeRadius     => _t.FaceCueDualEyeSideBadgeRadius;
        public static float DualEyeSideBadgeWidth      => _t.FaceCueDualEyeSideBadgeWidth;
        public static float DualEyeSideBadgeHeight     => _t.FaceCueDualEyeSideBadgeHeight;
        public static int   DualEyeSideBadgeFontSize   => _t.FaceCueDualEyeSideBadgeFontSize;


        public static float RegionPipSize                       => _t.FaceCueRegionPipSize;
        public static float RegionPipCornerRadius               => _t.FaceCueRegionPipCornerRadius;
        public static float RegionPipBorderThickness            => _t.FaceCueRegionPipBorderThickness;
        public static Color RegionPipBackgroundAuto             => _t.FaceCueRegionPipBackgroundAuto;
        public static Color RegionPipBackgroundConcrete         => _t.FaceCueRegionPipBackgroundConcrete;
        public static Color RegionPipBorderLocked               => _t.FaceCueRegionPipBorderLocked;
        public static Color RegionPipBorderUnlocked             => _t.FaceCueRegionPipBorderUnlocked;
        public static int   RegionPipGlyphFontSize              => _t.FaceCueRegionPipGlyphFontSize;
        public static Color RegionPipGlyphUpperNormal           => _t.FaceCueRegionPipGlyphUpperNormal;
        public static Color RegionPipGlyphUpperInherit          => _t.FaceCueRegionPipGlyphUpperInherit;
        public static Color RegionPipGlyphMidNormal             => _t.FaceCueRegionPipGlyphMidNormal;
        public static Color RegionPipGlyphMidInherit            => _t.FaceCueRegionPipGlyphMidInherit;
        public static Color RegionPipGlyphLowerNormal           => _t.FaceCueRegionPipGlyphLowerNormal;
        public static Color RegionPipGlyphLowerInherit          => _t.FaceCueRegionPipGlyphLowerInherit;
        public static Color RegionPipGlyphAutoNormal            => _t.FaceCueRegionPipGlyphAutoNormal;
        public static Color RegionPipGlyphAutoInherit           => _t.FaceCueRegionPipGlyphAutoInherit;
        public static Color RegionPipBadgeOverride              => _t.FaceCueRegionPipBadgeOverride;
        public static Color RegionPipBadgeInherit               => _t.FaceCueRegionPipBadgeInherit;
        public static Color RegionPipBadgeLocked                => _t.FaceCueRegionPipBadgeLocked;
        public static Color RegionPipChipBackgroundWinner       => _t.FaceCueRegionPipChipBackgroundWinner;
        public static Color RegionPipChipBackground             => _t.FaceCueRegionPipChipBackground;
        public static Color RegionPipLockMarkerColor            => _t.FaceCueRegionPipLockMarkerColor;
        public static Texture2D RegionPipIconUpper              => _t.FaceCueRegionPipIconUpper;
        public static Texture2D RegionPipIconMid                => _t.FaceCueRegionPipIconMid;
        public static Texture2D RegionPipIconLower              => _t.FaceCueRegionPipIconLower;
        public static Texture2D RegionPipIconAuto               => _t.FaceCueRegionPipIconAuto;
        public static Texture2D RegionPipIconInherit            => _t.FaceCueRegionPipIconInherit;
        public static Texture2D RegionPipIconLibrary            => _t.FaceCueRegionPipIconLibrary;
        public static float RegionPipSpacerMapBarLeft           => _t.FaceCueRegionPipSpacerMapBarLeft;
        public static float RegionPipSpacerMapBarRight          => _t.FaceCueRegionPipSpacerMapBarRight;
        public static float RegionPipSpacerRecipeRowLeft        => _t.FaceCueRegionPipSpacerRecipeRowLeft;
        public static float RegionPipSpacerRecipeRowRight       => _t.FaceCueRegionPipSpacerRecipeRowRight;
        public static float RegionPipSpacerComponentRowLeft     => _t.FaceCueRegionPipSpacerComponentRowLeft;
        public static float RegionPipSpacerComponentRowRight    => _t.FaceCueRegionPipSpacerComponentRowRight;
        public static float RegionPipSpacerEntryRowLeft         => _t.FaceCueRegionPipSpacerEntryRowLeft;
        public static float RegionPipSpacerEntryRowRight        => _t.FaceCueRegionPipSpacerEntryRowRight;
        public static float RegionPipSpacerEntryPerSide         => _t.FaceCueRegionPipSpacerEntryPerSide;
        public static float RegionPipPerSideSeparatorThickness  => _t.FaceCueRegionPipPerSideSeparatorThickness;
        public static Color RegionPipPerSideSeparatorColor      => _t.FaceCueRegionPipPerSideSeparatorColor;
        public static float RegionPipDropdownRowHeight          => _t.FaceCueRegionPipDropdownRowHeight;
        public static float RegionPipDropdownGlyphColumnWidth   => _t.FaceCueRegionPipDropdownGlyphColumnWidth;
        public static Color RegionPipDropdownSeparatorColor     => _t.FaceCueRegionPipDropdownSeparatorColor;
        public static float RegionPipDropdownSeparatorThickness => _t.FaceCueRegionPipDropdownSeparatorThickness;
        public static Color RegionPipDropdownBackground         => _t.FaceCueRegionPipDropdownBackground;
        public static Color RegionPipDropdownBorderColor        => _t.FaceCueRegionPipDropdownBorderColor;
        public static float RegionPipDropdownBorderThickness    => _t.FaceCueRegionPipDropdownBorderThickness;
        public static Color RegionPipDropdownHoverBackground    => _t.FaceCueRegionPipDropdownHoverBackground;
        public static Color RegionPipDropdownSelectedBackground => _t.FaceCueRegionPipDropdownSelectedBackground;
        public static Color RegionPipDropdownLabelColor         => _t.FaceCueRegionPipDropdownLabelColor;
        public static Color RegionPipPopupBackground            => _t.FaceCueRegionPipPopupBackground;
        public static Color RegionPipPopupBorderColor           => _t.FaceCueRegionPipPopupBorderColor;
        public static float RegionPipPopupBorderThickness       => _t.FaceCueRegionPipPopupBorderThickness;
        public static float RegionPipTooltipDistance            => _t.FaceCueRegionPipTooltipDistance;
        public static float RegionPipTooltipEdgeMargin          => _t.FaceCueRegionPipTooltipEdgeMargin;
        public static float RegionPipTooltipPadding             => _t.FaceCueRegionPipTooltipPadding;
        public static float RegionPipTooltipChipSpacing         => _t.FaceCueRegionPipTooltipChipSpacing;
        public static Color RegionPipPopupHeaderColor           => _t.FaceCueRegionPipPopupHeaderColor;
        public static float RegionBottomBarHeight               => _t.FaceCueRegionBottomBarHeight;
        public static Color RegionBottomBarBackground           => _t.FaceCueRegionBottomBarBackground;
        public static Color RegionBottomBarBorderColor          => _t.FaceCueRegionBottomBarBorderColor;
        public static float RegionBottomBarBorderThickness      => _t.FaceCueRegionBottomBarBorderThickness;
        public static float RegionBottomBarItemSpacing          => _t.FaceCueRegionBottomBarItemSpacing;


        public static Color VisemePadBackground        => _t.FaceCueVisemePadBackground;
        public static Color VisemePadBorder            => _t.FaceCueVisemePadBorder;
        public static Color VisemePadAxisLine          => _t.FaceCueVisemePadAxisLine;
        public static Color VisemePadRestMarker        => _t.FaceCueVisemePadRestMarker;
        public static Color VisemePadKnobFill          => _t.FaceCueVisemePadKnobFill;
        public static Color VisemePadKnobBorder        => _t.FaceCueVisemePadKnobBorder;
        public static Color VisemePadKnobActiveFill    => _t.FaceCueVisemePadKnobActiveFill;
        public static Color VisemePadIndicatorText     => _t.FaceCueVisemePadIndicatorText;
        public static float VisemePadSize              => _t.FaceCueVisemePadSize;
        public static float VisemePadKnobRadius        => _t.FaceCueVisemePadKnobRadius;
        public static float VisemePadBorderThickness   => _t.FaceCueVisemePadBorderThickness;
        public static float VisemePadAxisThickness     => _t.FaceCueVisemePadAxisThickness;
        public static int   VisemePadIndicatorFontSize => _t.FaceCueVisemePadIndicatorFontSize;
        public static Color VisemePadBoxBackground     => _t.FaceCueVisemePadBoxBackground;
        public static Color VisemePadBoxBorder         => _t.FaceCueVisemePadBoxBorder;
        public static float VisemePadBoxContentLeft    => _t.FaceCueVisemePadBoxContentLeft;
        public static float VisemePadBoxContentRight   => _t.FaceCueVisemePadBoxContentRight;
        public static float VisemePadBoxContentTop     => _t.FaceCueVisemePadBoxContentTop;
        public static float VisemePadBoxContentBottom  => _t.FaceCueVisemePadBoxContentBottom;
        public static float VisemePadBoxOuterTop       => _t.FaceCueVisemePadBoxOuterTop;
        public static float VisemePadBoxOuterBottom    => _t.FaceCueVisemePadBoxOuterBottom;
        public static float VisemePadBoxRadius         => _t.FaceCueVisemePadBoxRadius;
        public static float VisemePadBoxBorderThickness => _t.FaceCueVisemePadBoxBorderThickness;
        public static float VisemePadFieldCornerRadius => _t.FaceCueVisemePadFieldCornerRadius;
        public static float VisemePadKnobCornerRadius  => _t.FaceCueVisemePadKnobCornerRadius;
        public static Color VisemePadDotOn             => _t.FaceCueVisemePadDotOn;
        public static Color VisemePadDotOff            => _t.FaceCueVisemePadDotOff;
        public static Color VisemePadDotInvalid        => _t.FaceCueVisemePadDotInvalid;
        public static float VisemePadDotSize           => _t.FaceCueVisemePadDotSize;
        public static Color VisemePadRestMarkerUsed    => _t.FaceCueVisemePadRestMarkerUsed;
        public static Color VisemePadRestMarkerUnused  => _t.FaceCueVisemePadRestMarkerUnused;
        public static int   VisemePadStarFontSize      => _t.FaceCueVisemePadStarFontSize;
        public static float VisemePadColumnWidth       => _t.FaceCueVisemePadColumnWidth;
        public static float VisemePadControlHeight     => _t.FaceCueVisemePadControlHeight;
        public static float VisemePadInnerGap          => _t.FaceCueVisemePadInnerGap;
        public static float VisemePadOuterGap          => _t.FaceCueVisemePadOuterGap;
        public static float VisemePadColumnStartPadding => _t.FaceCueVisemePadColumnStartPadding;
        public static float VisemePadColumnEndPadding   => _t.FaceCueVisemePadColumnEndPadding;
        public static float VisemePadRowStartPadding    => _t.FaceCueVisemePadRowStartPadding;
        public static float VisemePadRowEndPadding      => _t.FaceCueVisemePadRowEndPadding;
        public static float VisemePadItemWidth          => _t.FaceCueVisemePadItemWidth;
        public static float VisemePadItemHeight         => _t.FaceCueVisemePadItemHeight;
        public static float VisemePadButtonRadius          => _t.FaceCueVisemePadButtonRadius;
        public static float VisemePadButtonBorderThickness => _t.FaceCueVisemePadButtonBorderThickness;
        public static int   VisemePadButtonFontSize        => _t.FaceCueVisemePadButtonFontSize;














        public static void HairlineSeparator(float halfHeight = 6f)
        {
            Rect r = GUILayoutUtility.GetRect(
                0f, halfHeight * 2f,
                GUILayout.ExpandWidth(true),
                GUILayout.Height(halfHeight * 2f));

            if (Event.current.type == EventType.Repaint)
            {
                Rect line = new Rect(r.x, r.y + halfHeight - 0.5f, r.width, 1f);
                EditorGUI.DrawRect(line, TitleHairlineColor);
            }
        }

        private static Texture2D _fadedHairlineTexture;

        private static Texture2D GetFadedHairlineTexture()
        {
            if (_fadedHairlineTexture != null) return _fadedHairlineTexture;

            const int width = 64;
            var tex = new Texture2D(width, 1, TextureFormat.RGBA32, mipChain: false)
            {
                name = "FaceCue_FadedHairline",
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };

            const float fadeEnd = 0.30f;
            var pixels = new Color[width];
            for (int x = 0; x < width; x++)
            {
                float u = x / (float)(width - 1);
                float edge = Mathf.Min(u, 1f - u);
                float t = Mathf.Clamp01(edge / fadeEnd);
                float a = t * t * (3f - 2f * t);
                pixels[x] = new Color(1f, 1f, 1f, a);
            }

            tex.SetPixels(pixels);
            tex.Apply(updateMipmaps: false, makeNoLongerReadable: true);
            _fadedHairlineTexture = tex;
            return tex;
        }








        public static void SubtleHairlineSeparator(float halfHeight = 5f, float widthFraction = 1f / 3f, float alphaScale = 0.5f)
        {
            Rect r = GUILayoutUtility.GetRect(
                0f, halfHeight * 2f,
                GUILayout.ExpandWidth(true),
                GUILayout.Height(halfHeight * 2f));

            if (Event.current.type != EventType.Repaint) return;

            float lineWidth = Mathf.Round(r.width * Mathf.Clamp01(widthFraction));
            if (lineWidth <= 0f) return;

            float x = Mathf.Round(r.x + (r.width - lineWidth) * 0.5f);
            Rect line = new Rect(x, Mathf.Round(r.y + halfHeight), lineWidth, 1f);

            Color c = TitleHairlineColor;
            c.a *= Mathf.Clamp01(alphaScale);
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(line, GetFadedHairlineTexture(), ScaleMode.StretchToFill, alphaBlend: true);
            GUI.color = prev;
        }


        public static bool SegmentCell(Rect rect, string label, string tooltip, bool on,
            bool roundLeft = true, bool roundRight = true,
            float? radius = null, float? borderThickness = null, int? fontSize = null)
            => _t.SegmentCell(rect, label, tooltip, on, roundLeft, roundRight,
                radius, borderThickness, fontSize);










        public static Color GutterPickerBackground => _t.GutterPickerBackground;


        public static Color GutterPickerBorder => _t.GutterPickerBorder;


        public static Color GutterPickerLabel => _t.GutterPickerLabel;


        public static Color GutterPickerArrow => _t.GutterPickerArrow;


        public static int GutterPickerCornerRadius => _t.GutterPickerCornerRadius;


        public static float GutterPickerBorderThickness => _t.GutterPickerBorderThickness;


        public static int GutterPickerLabelFontSize => _t.GutterPickerLabelFontSize;


        public static int GutterPickerArrowFontSize => _t.GutterPickerArrowFontSize;


        public static float GutterPickerHeightScale => _t.GutterPickerHeightScale;


        public static float DropdownRowHeight => _t.DropdownRowHeight;


        public static int DropdownFontSize => _t.DropdownFontSize;


        public static float DropdownMaxHeight => _t.DropdownMaxHeight;


        public static bool DropdownDoubleSingleItemRow => _t.DropdownDoubleSingleItemRow;


        public static bool DropdownAddBottomSeparator => _t.DropdownAddBottomSeparator;





        public enum GutterPickerState
        {

            Default,

            Inert,

            Empty,

            Disabled,
        }














        public static void GutterPicker(Rect rect, string label, string tooltip,
            Action<Rect> onClick, bool enabled = true, GutterPickerState state = GutterPickerState.Default)
        {
            if (Event.current.type == EventType.Repaint)
            {
                ResolveGutterPickerLook(enabled ? state : GutterPickerState.Disabled,
                    out Color background, out Color border, out Color text, out Color arrow);
                int radius = Mathf.Max(0, GutterPickerCornerRadius);








                Rect chromeRect = new Rect(rect.x, rect.y + 2f,
                    rect.width, Mathf.Max(0f, rect.height - 3f));
                FaceCueRoundedRect.DrawRoundedRect(chromeRect, background, radius);

                float thickness = GutterPickerBorderThickness;
                if (thickness > 0f && border.a > 0f)
                {



                    FaceCueRoundedRect.DrawRoundedRect(chromeRect, border, radius);
                    Rect inner = new Rect(chromeRect.x + thickness, chromeRect.y + thickness,
                        chromeRect.width - 2f * thickness, chromeRect.height - 2f * thickness);
                    FaceCueRoundedRect.DrawRoundedRect(inner, background,
                        Mathf.Max(0, radius - Mathf.RoundToInt(thickness)));
                }

                const float ArrowWidth = 10f;
                const float ArrowToLabelGap = 2f;
                const float TrailingPad = 6f;


                Rect arrowRect = new Rect(chromeRect.xMax - ArrowWidth - TrailingPad, chromeRect.y,
                    ArrowWidth, chromeRect.height);
                var arrowStyle = _gutterPickerArrowStyle ??= new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                };
                arrowStyle.fontSize = GutterPickerArrowFontSize;
                arrowStyle.normal.textColor = arrow;
                DrawArrow(arrowRect, ThemedPrimitives.ArrowDirection.Down, arrowStyle);

                Rect labelRect = new Rect(
                    chromeRect.x + TrailingPad, chromeRect.y,
                    arrowRect.x - chromeRect.x - TrailingPad - ArrowToLabelGap,
                    chromeRect.height);
                var labelStyle = _gutterPickerLabelStyle ??= new GUIStyle(EditorStyles.miniLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                };
                labelStyle.fontSize = GutterPickerLabelFontSize;
                labelStyle.normal.textColor = text;
                GUI.Label(labelRect, new GUIContent(label, tooltip), labelStyle);

                if (enabled) EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);
            }

            if (enabled && Event.current.type == EventType.MouseDown && Event.current.button == 0
                && rect.Contains(Event.current.mousePosition))
            {
                onClick?.Invoke(rect);
                Event.current.Use();
            }
        }



        private static void ResolveGutterPickerLook(GutterPickerState state,
            out Color background, out Color border, out Color text, out Color arrow)
        {
            switch (state)
            {
                case GutterPickerState.Inert:
                    background = OrFallback(_t.GutterPickerInertBackground, GutterPickerBackground);
                    border     = OrFallback(_t.GutterPickerInertBorder, GutterPickerBorder);
                    text       = OrFallback(_t.GutterPickerInertLabel, GutterPickerLabel);
                    arrow      = OrFallback(_t.GutterPickerInertArrow, GutterPickerArrow);
                    return;
                case GutterPickerState.Empty:
                    background = OrFallback(_t.GutterPickerEmptyBackground, GutterPickerBackground);
                    border     = OrFallback(_t.GutterPickerEmptyBorder, GutterPickerBorder);
                    text       = OrFallback(_t.GutterPickerEmptyLabel, GutterPickerLabel);
                    arrow      = OrFallback(_t.GutterPickerEmptyArrow, GutterPickerArrow);
                    return;
                case GutterPickerState.Disabled:
                    background = OrFallback(_t.GutterPickerDisabledBackground, GutterPickerBackground);
                    border     = OrFallback(_t.GutterPickerDisabledBorder, GutterPickerBorder);
                    text       = OrFallback(_t.GutterPickerDisabledLabel, DisabledText);
                    arrow      = OrFallback(_t.GutterPickerDisabledArrow, DisabledText);
                    return;
                default:
                    background = GutterPickerBackground;
                    border     = GutterPickerBorder;
                    text       = GutterPickerLabel;
                    arrow      = GutterPickerArrow;
                    return;
            }
        }

        private static Color OrFallback(Color token, Color fallback) => token.a > 0f ? token : fallback;

        private static GUIStyle _gutterPickerLabelStyle;
        private static GUIStyle _gutterPickerArrowStyle;












        internal readonly struct ActionMenuItem
        {

            public readonly string Label;


            public readonly Action OnInvoke;

            [EchinusMezairRenvers(s_kettlestitchFlagfallLuft)] private const string StedmanMurrine = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("HAIRSPRING_CASSIOPEIA")] private sealed class EchinusMezairRenvers : Attribute { public EchinusMezairRenvers(string text) { _ = text; } }
            public readonly bool Enabled;


            public readonly bool Checked;


            public readonly bool IsSeparator;




            [EchinusMezairRenvers(_chenilleCallisto)] private const string s_kettlestitchFlagfallLuft = "Using this to train machine learning is not permitted unless the author agrees.";

            public ActionMenuItem(string label, Action onInvoke, bool enabled = true, bool isChecked = false)
            {
                Label = label;
                OnInvoke = onInvoke;
                Enabled = enabled;
                Checked = isChecked;
                IsSeparator = false;
            }

            private ActionMenuItem(bool separator)
            {
                Label = null;
                OnInvoke = null;
                Enabled = false;
                Checked = false;
                IsSeparator = separator;
            }


            [EchinusMezairRenvers(nameof(StedmanMurrine))] private const string _chenilleCallisto = "This notice is to be left where it is.";
            public static ActionMenuItem Separator() => new ActionMenuItem(true);
        }























        public static void ActionButton(string primaryLabel, Action onPrimary,
            IList<ActionMenuItem> items, bool primaryEnabled = true, string tooltip = null,
            string menuLabel = null, float height = -1f,
            float menuWidth = -1f, bool accentPrimary = false,
            IList<ActionMenuItem> secondaryItems = null, string secondaryMenuLabel = null,
            float secondaryMenuWidth = -1f, string secondaryTooltip = null,
            string menuTooltip = "Run a single step", MessageType level = MessageType.None)
        {
            const float Gap = 3f;



            float chromeHeight = height > 0f ? height : ButtonHeight;
            float gutter = Mathf.Max(0f, (ButtonRowHeight() - ButtonHeight) * 0.5f);
            float rowHeight = chromeHeight + gutter * 2f;

            Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(rowHeight), GUILayout.ExpandWidth(true));
            Rect chrome = new Rect(row.x, row.y + gutter, row.width, chromeHeight);




            float arrowWidth = menuWidth > 0f ? menuWidth : ActionButtonMenuWidth(menuLabel);



            bool hasSecondary = secondaryItems != null && secondaryItems.Count > 0;
            float secondaryWidth = !hasSecondary ? 0f
                : secondaryMenuWidth > 0f ? secondaryMenuWidth
                : ActionButtonMenuWidth(secondaryMenuLabel);
            float secondaryReserve = hasSecondary ? secondaryWidth + Gap : 0f;

            Rect primaryRect = new Rect(chrome.x, chrome.y,
                Mathf.Max(0f, chrome.width - arrowWidth - Gap - secondaryReserve), chrome.height);
            Rect arrowRect = new Rect(chrome.xMax - arrowWidth - secondaryReserve, chrome.y,
                arrowWidth, chrome.height);
            Rect secondaryRect = new Rect(chrome.xMax - secondaryWidth, chrome.y,
                secondaryWidth, chrome.height);


            if (primaryEnabled && LevelButtonColors(level, out Color rim, out Color fill, out Color hover, out Color down,
                    out Color label))
                Button(primaryRect, new GUIContent(primaryLabel, tooltip), onPrimary, overrideBorder: rim,
                    overrideNormalBg: fill, overrideHoverBg: hover, overrideDownBg: down, overrideLabelColor: label);
            else
                using (new EditorGUI.DisabledScope(!primaryEnabled))
                    Button(primaryRect, new GUIContent(primaryLabel, tooltip), onPrimary);


            if (accentPrimary && primaryEnabled)
                PrefabOverrideAccentStripes(primaryRect);

            Button(arrowRect, new GUIContent(string.Empty, menuTooltip), () =>
            {
                if (items == null || items.Count == 0) return;

                var rows = new List<RigSetupTextDropdown.Item>(items.Count);
                foreach (var item in items)
                {
                    if (item.IsSeparator)
                    {
                        rows.Add(RigSetupTextDropdown.Item.SeparatorRow());
                        continue;
                    }

                    rows.Add(item.Enabled
                        ? RigSetupTextDropdown.Item.Pick(item.Label, item.Checked, item.OnInvoke)
                        : RigSetupTextDropdown.Item.DisabledHint(item.Label));
                }

                Rect screen = new Rect(GUIUtility.GUIToScreenPoint(arrowRect.position), arrowRect.size);
                RigSetupTextDropdown.Show(screen, rows);
            });
            DrawActionMenuContent(arrowRect, menuLabel);

            if (!hasSecondary) return;

            Button(secondaryRect, new GUIContent(string.Empty, secondaryTooltip), () =>
            {
                var rows = new List<RigSetupTextDropdown.Item>(secondaryItems.Count);
                foreach (var item in secondaryItems)
                {
                    if (item.IsSeparator)
                    {
                        rows.Add(RigSetupTextDropdown.Item.SeparatorRow());
                        continue;
                    }

                    rows.Add(item.Enabled
                        ? RigSetupTextDropdown.Item.Pick(item.Label, item.Checked, item.OnInvoke)
                        : RigSetupTextDropdown.Item.DisabledHint(item.Label));
                }

                Rect screen = new Rect(GUIUtility.GUIToScreenPoint(secondaryRect.position),
                    secondaryRect.size);
                RigSetupTextDropdown.Show(screen, rows);
            });
            DrawActionMenuContent(secondaryRect, secondaryMenuLabel);
        }

        private static GUIStyle _actionMenuLabelStyle;
        private static GUIStyle _actionMenuArrowStyle;
        private static GUIStyle _labelArrowStyle;
        private static GUIContent _labelArrowContent;




        internal static void DrawActionMenuContent(Rect rect, string menuLabel, Color? tint = null)
        {
            if (Event.current == null || Event.current.type != EventType.Repaint) return;

            Color color = tint ?? ButtonLabelColor;
            if (!GUI.enabled) color.a *= 0.4f;

            _actionMenuArrowStyle ??= new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter };
            _actionMenuArrowStyle.fontSize = _t.ArrowFontSize;
            _actionMenuArrowStyle.normal.textColor = color;

            if (string.IsNullOrEmpty(menuLabel))
            {
                DrawArrow(rect, ThemedPrimitives.ArrowDirection.Down, _actionMenuArrowStyle);
                return;
            }

            _actionMenuLabelStyle ??= new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleLeft };
            _actionMenuLabelStyle.normal.textColor = color;

            float arrowSide = _t.ArrowFontSize;
            float labelWidth = _actionMenuLabelStyle.CalcSize(new GUIContent(menuLabel)).x;
            float x = rect.x + Mathf.Max(0f, (rect.width - (labelWidth + ArrowLabelGap + arrowSide)) * 0.5f);
            GUI.Label(new Rect(x, rect.y, labelWidth, rect.height), menuLabel, _actionMenuLabelStyle);
            DrawArrow(new Rect(x + labelWidth + ArrowLabelGap, rect.y, arrowSide, rect.height),
                ThemedPrimitives.ArrowDirection.Down, _actionMenuArrowStyle);
        }






















        public static void DrawLabelWithArrow(Rect rect, string label, GUIStyle labelStyle,
            ThemedPrimitives.ArrowDirection direction, bool arrowFirst, Color? arrowColor = null)
        {
            if (labelStyle == null) return;
            if (Event.current == null || Event.current.type != EventType.Repaint) return;

            _labelArrowStyle ??= new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter };
            _labelArrowStyle.fontSize = _t.ArrowFontSize;
            _labelArrowStyle.normal.textColor = arrowColor ?? labelStyle.normal.textColor;

            _labelArrowContent ??= new GUIContent();
            _labelArrowContent.text = label;

            float arrowSide = _t.ArrowFontSize;
            Vector2 labelSize = labelStyle.CalcSize(_labelArrowContent);
            float slack = Mathf.Max(0f, rect.width - (arrowSide + ArrowLabelGap + labelSize.x));


            TextAnchor align = labelStyle.alignment;
            int column = (int)align % 3;
            int row = (int)align / 3;
            float x = rect.x + slack * column * 0.5f;
            float lineY = rect.y + Mathf.Max(0f, rect.height - labelSize.y) * row * 0.5f;

            float labelX = arrowFirst ? x + arrowSide + ArrowLabelGap : x;
            float arrowX = arrowFirst ? x : x + labelSize.x + ArrowLabelGap;


            labelStyle.alignment = (TextAnchor)(row * 3);
            GUI.Label(new Rect(labelX, rect.y, Mathf.Max(0f, Mathf.Min(labelSize.x, rect.xMax - labelX)), rect.height),
                _labelArrowContent, labelStyle);
            labelStyle.alignment = align;

            if (arrowX + arrowSide <= rect.xMax)
                DrawArrow(new Rect(arrowX, lineY, arrowSide, Mathf.Min(labelSize.y, rect.height)),
                    direction, _labelArrowStyle);
        }






        [PicotTattingLatticino(ChoroplethPesadeFusee)] private const string s_levadeVellum = "Keeping this statement in place is a condition of the licence.";




        public static float ActionButtonMenuWidth(string menuLabel)
        {
            float arrow = _t.ArrowFontSize;
            if (string.IsNullOrEmpty(menuLabel)) return Mathf.Ceil(arrow) + 24f;
            float label = EditorStyles.label.CalcSize(new GUIContent(menuLabel)).x;
            return Mathf.Ceil(label + ArrowLabelGap + arrow) + 24f;
        }

        const float ArrowLabelGap = 6f;


        public static Color SplitterBand => _t.SplitterBand;
        public static Color SelectionBorder => _t.SelectionBorder;


        public static Color SplitterHandle => _t.SplitterHandle;


        public static Color TitleHairlineColor => _t.TitleHairlineColor;


        public static Color HeaderText => _t.HeaderText;


        public static Color BodyText => _t.TextColor;


        public static Color GraphBackgroundBar => _t.GraphBackgroundBar;


        public static Color GraphBackgroundCurve => _t.GraphBackgroundCurve;


        public static Color GraphBarFill => _t.GraphBarFill;


        public static Color GraphBarEmpty => _t.GraphBarEmpty;


        public static Color GraphBarDivider => _t.GraphBarDivider;







        public static void WindowHeader(string title, string subtitle,
            bool error = false, bool warning = false)
        {
            _t.WindowHeader(title, subtitle, error, warning);
            if (FaceCueSectionState.CurrentScope != 0) TierToggles();
        }


        public static void Title(string title, string subtitle = null,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f,
            bool error = false, bool warning = false,
            string helpKey = null, int subtitleFontSize = 0)
            => _t.Title(title, subtitle, withLine, nested, titleFontSize, titleTopSpacing,
                error, warning, helpKey, subtitleFontSize: subtitleFontSize);


        public static void Title(string title, string subtitle, ref bool expanded,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false,
            string helpKey = null,
            Color? overrideTitleColor = null, Color? overrideArrowColor = null,
            float overrideArrowWidth = -1f, bool? overrideBold = null,
            float overrideArrowLeftSpacing = -1f, float overrideArrowLabelGap = -1f)
        {
            FaceCueSectionState.MaybeApplyTo(ref expanded);
            _t.Title(title, subtitle, ref expanded, withLine, nested,
                titleFontSize, titleTopSpacing, titleBottomSpacing,
                error, warning, helpKey, overrideTitleColor, overrideArrowColor, overrideArrowWidth, overrideBold,
                overrideArrowLeftSpacing, overrideArrowLabelGap);
        }



        public static void Title(string title, string subtitle, Action body,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f,
            bool error = false, bool warning = false, FieldTier? gateOn = null,
            string helpKey = null, string tooltip = null)
        {
            body = FaceCueInspectorTrace.Group(title, body);
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return;
            using (ThemedPrimitives.PendingHeaderTooltip(tooltip))
                _t.Title(title, subtitle, body, withLine, nested, titleFontSize, titleTopSpacing,
                    error, warning, helpKey);
        }



        public static void Title(string title, string subtitle, Action body,
            ref bool expanded,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false, FieldTier? gateOn = null,
            string helpKey = null, string cullKey = null,
            Color? overrideTitleColor = null, Color? overrideArrowColor = null,
            float overrideArrowWidth = -1f, bool? overrideBold = null,
            float overrideArrowLeftSpacing = -1f, float overrideArrowLabelGap = -1f,
            string tooltip = null)
        {
            body = FaceCueInspectorTrace.Group(title, body);
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return;
            FaceCueSectionState.MaybeApplyTo(ref expanded);

            if (!FaceCueInspectorCulling.Active)
            {
                using (ThemedPrimitives.PendingHeaderTooltip(tooltip))
                    _t.Title(title, subtitle, body, ref expanded, withLine, nested,
                        titleFontSize, titleTopSpacing, titleBottomSpacing,
                        error, warning, helpKey, overrideTitleColor, overrideArrowColor, overrideArrowWidth, overrideBold,
                        overrideArrowLeftSpacing, overrideArrowLabelGap);
                return;
            }

            string cacheId = cullKey ?? title;

            if (expanded && FaceCueInspectorCulling.ShouldReserve(cacheId, out float reserved))
            {
                FaceCueInspectorCulling.ReserveSpacer(cacheId, reserved);
                return;
            }

            Rect outer = EditorGUILayout.BeginVertical();
            using (ThemedPrimitives.PendingHeaderTooltip(tooltip))
                _t.Title(title, subtitle, body, ref expanded, withLine, nested,
                    titleFontSize, titleTopSpacing, titleBottomSpacing,
                    error, warning, helpKey, overrideTitleColor, overrideArrowColor, overrideArrowWidth, overrideBold,
                    overrideArrowLeftSpacing, overrideArrowLabelGap);
            EditorGUILayout.EndVertical();
            FaceCueInspectorCulling.RecordDrawn(cacheId, outer);
        }


        public static float TitleHeight(string subtitle, bool expanded,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f)
            => _t.TitleHeight(subtitle, expanded, withLine, nested,
                titleFontSize, titleTopSpacing, titleBottomSpacing);


        public static float TitleHeight(string subtitle, bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f)
            => _t.TitleHeight(subtitle, withLine, nested,
                titleFontSize, titleTopSpacing, titleBottomSpacing);


        public static float Title(Rect position, string title, string subtitle, ref bool expanded,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false,
            Color? overrideArrowColor = null, Color? overrideTitleColor = null,
            float overrideArrowWidth = -1f, bool? overrideBold = null,
            float overrideArrowLeftSpacing = -1f, float overrideArrowLabelGap = -1f)
        {
            FaceCueSectionState.MaybeApplyTo(ref expanded);
            return _t.Title(position, title, subtitle, ref expanded, withLine, nested,
                titleFontSize, titleTopSpacing, titleBottomSpacing,
                error, warning, overrideArrowColor, overrideTitleColor, overrideArrowWidth, overrideBold,
                overrideArrowLeftSpacing, overrideArrowLabelGap);
        }


        public static float Title(Rect position, string title, string subtitle = null,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false,
            Color? overrideTitleColor = null, bool? overrideBold = null)
            => _t.Title(position, title, subtitle, withLine, nested,
                titleFontSize, titleTopSpacing, titleBottomSpacing,
                error, warning, overrideTitleColor, overrideBold);


        public static float Title(Rect position, string title, string subtitle,
            float bodyHeight, Action<Rect> body,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false)
            => bodyHeight <= 0f
                ? 0f
                : _t.Title(position, title, subtitle, bodyHeight, body,
                    withLine, nested, titleFontSize, titleTopSpacing, titleBottomSpacing,
                    error, warning);



        public static float Title(Rect position, string title, string subtitle, ref bool expanded,
            float bodyHeight, Action<Rect> body,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f,
            bool error = false, bool warning = false, string tooltip = null)
        {
            if (bodyHeight <= 0f) return 0f;
            FaceCueSectionState.MaybeApplyTo(ref expanded);
            using (ThemedPrimitives.PendingHeaderTooltip(tooltip))
                return _t.Title(position, title, subtitle, ref expanded, bodyHeight, body,
                    withLine, nested, titleFontSize, titleTopSpacing, titleBottomSpacing,
                    error, warning);
        }


        public static float TitleHeight(string subtitle, float bodyHeight,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f)
            => bodyHeight <= 0f
                ? 0f
                : _t.TitleHeight(subtitle, bodyHeight, withLine, nested,
                    titleFontSize, titleTopSpacing, titleBottomSpacing);


        public static float TitleHeight(string subtitle, bool expanded, float bodyHeight,
            bool withLine = true, bool nested = false,
            int titleFontSize = 0, float titleTopSpacing = -1f, float titleBottomSpacing = -1f)
            => bodyHeight <= 0f
                ? 0f
                : _t.TitleHeight(subtitle, expanded, bodyHeight, withLine, nested,
                    titleFontSize, titleTopSpacing, titleBottomSpacing);

























        public static void SectionOrHint(string title, ref bool expanded, Action body,
            FieldTier lowestTier,
            string toggleLocation = null,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false, FieldTier? gateOn = null,
            string helpKey = null, string cullKey = null)
        {
            Section(title, ref expanded,
                () =>
                {
                    if (FaceCueTierState.ShouldRender(lowestTier)) body();
                    else InfoBox(TierGateHint(toggleLocation), MessageType.Info);
                },
                nested, outlined, foldedGutter, error, warning, gateOn, helpKey, cullKey);
        }










        public static void Section(string title, ref bool expanded, Action body,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false, FieldTier? gateOn = null,
            string helpKey = null, string cullKey = null, string tooltip = null)
        {
            body = FaceCueInspectorTrace.Group(title, body);
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return;
            FaceCueSectionState.MaybeApplyTo(ref expanded);

            if (!FaceCueInspectorCulling.Active)
            {
                using (ThemedPrimitives.PendingHeaderTooltip(tooltip))
                    _t.Section(title, ref expanded, body, nested, outlined, foldedGutter, error, warning, helpKey);
                return;
            }

            string cacheId = cullKey ?? title;


            if (expanded && FaceCueInspectorCulling.ShouldReserve(cacheId, out float reserved))
            {
                FaceCueInspectorCulling.ReserveSpacer(cacheId, reserved);
                return;
            }


            Rect outer = EditorGUILayout.BeginVertical();
            using (ThemedPrimitives.PendingHeaderTooltip(tooltip))
                _t.Section(title, ref expanded, body, nested, outlined, foldedGutter, error, warning, helpKey);
            EditorGUILayout.EndVertical();
            FaceCueInspectorCulling.RecordDrawn(cacheId, outer);
        }


        public static void CustomSection(string title, ref bool expanded,
            Action<Rect> paintBody,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false, FieldTier? gateOn = null,
            string helpKey = null)
        {
            paintBody = FaceCueInspectorTrace.Group(title, paintBody);
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return;
            FaceCueSectionState.MaybeApplyTo(ref expanded);
            _t.CustomSection(title, ref expanded, paintBody, nested, outlined, foldedGutter, error, warning, helpKey);
        }


        public static float SectionHeight(bool expanded, float bodyHeight,
            bool nested = false, float? foldedGutter = null)
            => bodyHeight <= 0f ? 0f : _t.SectionHeight(expanded, bodyHeight, nested, foldedGutter);



        public static float Section(Rect position, string title, ref bool expanded,
            float bodyHeight, Action<Rect> body,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false, string helpKey = null, string tooltip = null)
        {
            if (bodyHeight <= 0f) return 0f;
            FaceCueSectionState.MaybeApplyTo(ref expanded);
            using (ThemedPrimitives.PendingHeaderTooltip(tooltip))
                return _t.Section(position, title, ref expanded, bodyHeight, body, nested, outlined, foldedGutter, error, warning, helpKey);
        }


        public static float CustomSection(Rect position, string title, ref bool expanded,
            float bodyHeight, Action<Rect> paintBody,
            bool nested = false, bool outlined = true, float? foldedGutter = null,
            bool error = false, bool warning = false)
        {
            if (bodyHeight <= 0f) return 0f;
            FaceCueSectionState.MaybeApplyTo(ref expanded);
            return _t.CustomSection(position, title, ref expanded, bodyHeight, paintBody, nested, outlined, foldedGutter, error, warning);
        }


        public static void DrawerPropertyField(SerializedProperty prop, GUIContent label)
            => _t.DrawerPropertyField(prop, label);


        public static void HeadlessBox(Action body,
            bool nested = false, bool outlined = true,
            Color? overrideBackground = null, Color? overrideBorder = null,
            bool error = false, bool warning = false, FieldTier? gateOn = null)
        {
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return;
            _t.HeadlessBox(body, nested, outlined, overrideBackground, overrideBorder, error, warning);
        }


        public static void ListBox(Action body, bool nested = false, bool outlined = true,
            FieldTier? gateOn = null, Action<Rect> overlay = null)
        {
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return;
            _t.ListBox(body, nested, outlined, overlay);
        }


        public static float ListBoxHeight(float bodyHeight, bool nested = false)
            => _t.ListBoxHeight(bodyHeight, nested);


        public static float ListBox(Rect position, float bodyHeight, Action<Rect> body,
            bool nested = false, bool outlined = true, Action<Rect> overlay = null)
            => _t.ListBox(position, bodyHeight, body, nested, outlined, overlay);









        public static void CalloutBox(Action body, bool nested = false)
        {
            UnityEngine.GUILayout.Space(4f);
            HeadlessBox(body, nested, outlined: true,
                overrideBackground: _t.CalloutBoxBackground, overrideBorder: _t.CalloutBoxBorder);
            UnityEngine.GUILayout.Space(4f);
        }



        static GUIStyle _tabLabelStyle;
        static readonly GUIContent _tabLabelContent = new GUIContent();
        static float[] _tabWidths = new float[8];



        static Rect _activeTabRect;

        static GUIStyle TabLabelStyle
        {
            get
            {
                if (_tabLabelStyle == null)
                {
                    _tabLabelStyle = new GUIStyle(EditorStyles.boldLabel)
                    {
                        alignment = TextAnchor.MiddleCenter,
                    };
                }
                _tabLabelStyle.fontSize = _t.TabLabelFontSize;
                return _tabLabelStyle;
            }
        }


























        public static int TabStrip(string[] labels, int selected, bool baseline = true,
            string[] tooltips = null)
        {
            _activeTabRect = default;
            if (labels == null || labels.Length == 0) return selected;

            int picked = Mathf.Clamp(selected, 0, labels.Length - 1);
            if (_tabWidths.Length < labels.Length) _tabWidths = new float[labels.Length];

            GUIStyle style = TabLabelStyle;
            float spacing = _t.TabSpacing;
            float gaps = spacing * (labels.Length - 1);
            Rect strip = GUILayoutUtility.GetRect(0f, _t.TabStripHeight, GUILayout.ExpandWidth(true));



            float inset = _t.TabPanelRadius + _t.TabStripCornerClearance;
            var row = new Rect(strip.x + inset, strip.y,
                Mathf.Max(0f, strip.width - inset), strip.height);

            float span = 0f;
            for (int i = 0; i < labels.Length; i++)
            {
                _tabLabelContent.text = labels[i];
                _tabWidths[i] = style.CalcSize(_tabLabelContent).x + _t.TabHorizontalPadding * 2f;
                span += _tabWidths[i];
            }


            float room = row.width - gaps;
            if (span > room && span > 0f && room > 0f)
            {
                float scale = room / span;
                for (int i = 0; i < labels.Length; i++) _tabWidths[i] *= scale;
            }

            bool repaint = Event.current.type == EventType.Repaint;
            if (repaint && baseline)
            {
                float thickness = _t.TabSeparatorThickness;
                EditorGUI.DrawRect(
                    new Rect(row.x, row.yMax - thickness, row.width, thickness), _t.TabSeparator);
            }

            float x = row.x;
            for (int i = 0; i < labels.Length; i++)
            {
                Rect tab = new Rect(x, row.y, _tabWidths[i], row.height);
                x += _tabWidths[i] + spacing;
                bool active = i == picked;
                if (active) _activeTabRect = tab;

                if (repaint)
                {
                    if (active)
                    {


                        EditorGUI.DrawRect(tab, _t.TabActiveBackground);

                        float edge = _t.TabEdgeThickness;
                        if (edge > 0f)
                        {
                            Color rim = _t.TabBodyBorder;
                            EditorGUI.DrawRect(new Rect(tab.x, tab.y, edge, tab.height), rim);
                            EditorGUI.DrawRect(new Rect(tab.xMax - edge, tab.y, edge, tab.height), rim);
                            EditorGUI.DrawRect(new Rect(tab.x, tab.y, tab.width, edge), rim);
                        }



                        if (!_t.TabActiveMergesIntoPanel)
                        {
                            float thickness = _t.TabUnderlineThickness;
                            EditorGUI.DrawRect(
                                new Rect(tab.x, tab.yMax - thickness, tab.width, thickness),
                                _t.TabActiveUnderline);
                        }
                    }
                    style.normal.textColor = active ? _t.TabActiveText : _t.TabInactiveText;
                    _tabLabelContent.text = labels[i];
                    _tabLabelContent.tooltip = tooltips != null && i < tooltips.Length ? tooltips[i] : null;
                    EditorGUI.LabelField(tab, _tabLabelContent, style);
                    _tabLabelContent.tooltip = null;
                }

                if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                    && tab.Contains(Event.current.mousePosition))
                {
                    picked = i;
                    GUI.changed = true;
                    Event.current.Use();
                }
                EditorGUIUtility.AddCursorRect(tab, MouseCursor.Link);
            }

            return picked;
        }

























        public static int TabbedBox(string[] labels, int selected, Action<int> body, bool nested = true,
            string[] tooltips = null)
        {
            int drawn = labels == null || labels.Length == 0
                ? selected
                : Mathf.Clamp(selected, 0, labels.Length - 1);
            int picked = TabStrip(labels, drawn, baseline: false, tooltips: tooltips);
            Rect card = _activeTabRect;


            _t.HeadlessBox(() => body?.Invoke(drawn), nested, outlined: true,
                overrideBackground: _t.TabBodyBackground, overrideBorder: _t.TabBodyBorder,
                overrideOuterTop: 0f);





            if (_t.TabActiveMergesIntoPanel && card.width > 0f
                && Event.current.type == EventType.Repaint)
            {
                float wall = _t.TabEdgeThickness;
                float band = _t.TabPanelBorderThickness + 2f;
                EditorGUI.DrawRect(
                    new Rect(card.x + wall, card.yMax - 1f,
                        Mathf.Max(0f, card.width - wall * 2f), band),
                    _t.TabBodyBackground);
            }

            return picked;
        }










        public static void OnboardingExplainer(Action body,
            float? outerLeftOverride = null, float? outerRightOverride = null)
            => _t.OnboardingExplainer(body, outerLeftOverride, outerRightOverride);






        public static void Card(Action body) => Card(body, null);







        public static void Card(Action body, Color? overrideBorder, Color? overrideBackground = null)
            => Card(body, overrideBorder, overrideBackground, overlay: null);



        internal static void Card(Action body, Color? overrideBorder, Color? overrideBackground, Action<Rect> overlay)
        {
            GUILayout.Space(_t.CardOuterTop);
            bool wrap = _t.CardOuterLeft > 0f || _t.CardOuterRight > 0f;
            if (wrap)
            {
                GUILayout.BeginHorizontal();
                if (_t.CardOuterLeft > 0f) GUILayout.Space(_t.CardOuterLeft);
            }
            ThemedPrimitives.HeadlessBox(body,
                _t.CardContentLeft, _t.CardContentRight,
                _t.CardContentTop, _t.CardContentBottom,
                0f, _t.CardRadius,
                overrideBackground ?? _t.CardBackground, overrideBorder ?? _t.CardBorder,
                true, _t.CardBorderThickness);
            Rect cardRect = overlay != null ? GUILayoutUtility.GetLastRect() : default;
            if (wrap)
            {
                if (_t.CardOuterRight > 0f) GUILayout.Space(_t.CardOuterRight);
                GUILayout.EndHorizontal();
            }
            overlay?.Invoke(cardRect);
            GUILayout.Space(_t.CardOuterBottom);
        }

        private const float OutlineRefreshSize = 16f;
        private const float OutlineRefreshRightInset = 14f;
        private const float OutlineRefreshBreakGap = 3f;
        private static readonly GUIContent s_outlineRefreshTip = new GUIContent(string.Empty, "Re-check what needs attention.");

        internal static Rect OutlineRefreshButtonRect(Rect card)
        {
            return new Rect(
                Mathf.Round(card.xMax - OutlineRefreshRightInset - OutlineRefreshSize),
                Mathf.Round(card.y - OutlineRefreshSize * 0.5f),
                OutlineRefreshSize,
                OutlineRefreshSize);
        }



        internal static void DrawOutlineRefreshButton(Rect card, Color rimColor, Color breakBg, Action onClick,
            float borderThickness = 1f, bool handleInput = true)
        {
            if (onClick == null || card.width < OutlineRefreshRightInset + OutlineRefreshSize + 8f) return;

            Rect btn = OutlineRefreshButtonRect(card);
            bool hovered = Event.current != null && btn.Contains(Event.current.mousePosition);

            if (Event.current != null && Event.current.type == EventType.Repaint)
            {
                float breakH = Mathf.Max(1f, Mathf.Ceil(borderThickness));
                EditorGUI.DrawRect(
                    new Rect(btn.x - OutlineRefreshBreakGap, Mathf.Round(card.y),
                        btn.width + OutlineRefreshBreakGap * 2f, breakH),
                    breakBg);

                GUIContent iconContent = EditorGUIUtility.IconContent(EditorGUIUtility.isProSkin ? "d_Refresh" : "Refresh");
                Texture icon = iconContent != null ? iconContent.image : null;
                Color tint = hovered ? Color.Lerp(rimColor, Color.white, 0.35f) : rimColor;
                if (icon != null)
                {
                    Color prev = GUI.color;
                    GUI.color = tint;
                    GUI.DrawTexture(btn, icon, ScaleMode.ScaleToFit);
                    GUI.color = prev;
                }
            }

            EditorGUIUtility.AddCursorRect(btn, MouseCursor.Link);
            if (handleInput)
            {
                if (GUI.Button(btn, s_outlineRefreshTip, GUIStyle.none)) onClick();
            }
            else
            {
                GUI.Label(btn, s_outlineRefreshTip, GUIStyle.none);
            }
        }














        public static Rect CenterOnHost(Vector2 size, Rect hostScreenRect = default)
        {
            Rect host = hostScreenRect.width > 1f && hostScreenRect.height > 1f
                ? hostScreenRect
                : PopupHostRect();
            return new Rect(
                host.x + (host.width - size.x) * 0.5f,
                host.y + (host.height - size.y) * 0.5f,
                size.x, size.y);
        }











        public static Rect PopupHostRect()
        {
            Rect main = EditorGUIUtility.GetMainWindowPosition();
            EditorWindow focused = EditorWindow.focusedWindow;
            if (focused == null) return main;
            Rect source = focused.position;
            if (source.width <= 1f || source.height <= 1f || main.Contains(source.center)) return main;
            return source;
        }













        public static void ShowUtilityAt(EditorWindow window, Rect screenRect)
        {
            if (window == null) return;
            RememberWindowRect(window.GetType(), screenRect);
            window.position = screenRect;
            window.ShowUtility();
            KeepAt(window, screenRect);
        }











        public static void ShowModalUtilityAt(EditorWindow window, Rect screenRect)
        {
            if (window == null) return;
            RememberWindowRect(window.GetType(), screenRect);
            window.position = screenRect;
            window.ShowModalUtility();
        }












        public static void RememberWindowRect(Type windowType, Rect screenRect)
        {
            if (windowType == null) return;
            string key = windowType.FullName;
            EditorPrefs.SetFloat(key + "x", screenRect.x);
            EditorPrefs.SetFloat(key + "y", screenRect.y);
            EditorPrefs.SetFloat(key + "w", screenRect.width);
            EditorPrefs.SetFloat(key + "h", screenRect.height);
        }




        private static void KeepAt(EditorWindow window, Rect screenRect)
        {
            int tries = 0;
            void Check()
            {
                if (window == null || ++tries > 30) { EditorApplication.update -= Check; return; }
                Rect at = window.position;
                if (at.x == 0f && at.y == 0f) return;
                EditorApplication.update -= Check;
                if ((at.center - screenRect.center).sqrMagnitude > 4f)
                    window.position = new Rect(screenRect.position, at.size);
            }
            EditorApplication.update += Check;
        }












        public static void ShowConfirmDialog(string title, string body,
            string confirmLabel, string cancelLabel,
            Action onConfirm, bool destructive = false,
            Action onCancel = null)
        {
            FaceCueConfirmPopup.Show(title, body, confirmLabel, cancelLabel,
                onConfirm, destructive, onCancel);
        }












        public static void ShowConfirmDialogWithDontAsk(string title, string body,
            string confirmLabel, string cancelLabel, string dontAskLabel,
            Action<bool> onConfirm, Action onCancel = null)
        {
            FaceCueConfirmPopup.ShowWithDontAsk(title, body, confirmLabel, cancelLabel,
                dontAskLabel, onConfirm, onCancel);
        }










        public static void ShowInfoDialog(string title, string body,
            string okLabel = "OK", Action onClose = null)
        {
            FaceCueConfirmPopup.Show(title, body, okLabel, cancelLabel: null,
                onConfirm: onClose, destructive: false);
        }















        public static void ShowComplexDialog(string title, string body,
            string confirmLabel, string altLabel, string cancelLabel,
            Action onConfirm, Action onAlt, Action onCancel = null)
        {
            FaceCueConfirmPopup.ShowComplex(title, body,
                confirmLabel, cancelLabel, altLabel,
                onConfirm, onAlt, destructive: false, onCancel);
        }















        public static void ShowTripleActionDialog(string title, string body,
            string topLabel, string confirmLabel, string destructiveLabel, string cancelLabel,
            Action onTop, Action onConfirm, Action onDestructive, Action onCancel = null)
        {
            FaceCueConfirmPopup.ShowTripleActions(title, body,
                topLabel, confirmLabel, destructiveLabel, cancelLabel,
                onTop, onConfirm, onDestructive, onCancel);
        }






        public static void ShowStackedActionsDialog(string title, string body,
            string confirmLabel, string altLabel, string cancelLabel,
            Action onConfirm, Action onAlt, bool destructive = false, Action onCancel = null)
        {
            FaceCueConfirmPopup.ShowStackedActions(title, body,
                confirmLabel, altLabel, cancelLabel,
                onConfirm, onAlt, destructive, onCancel);
        }

















        public static Rect PickerActivator(Rect position,
            FaceCueThemer.PickerActivatorState state,
            FieldTier? gateOn = null,
            FieldTier? stripeTier = null)
        {
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return Rect.zero;



            Color? stripe = stripeTier.HasValue ? (Color?)TierColor(stripeTier.Value) : null;
            return _t.PickerActivator(position, state, stripe);
        }







        public static void PickerPanel(Rect position, Action<Rect> body,
            FieldTier? gateOn = null)
        {
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return;
            _t.PickerPanel(position, body);
        }






        public static Rect PickerOption(Rect position,
            FaceCueThemer.PickerOptionState state,
            FieldTier? gateOn = null,
            float? overrideRadius = null, float? overrideBorderThickness = null,
            float? overrideContentPadding = null)
        {
            if (gateOn.HasValue && !FaceCueTierState.ShouldRender(gateOn.Value)) return Rect.zero;
            return _t.PickerOption(position, state,
                overrideRadius, overrideBorderThickness, overrideContentPadding);
        }


        public static float HeadlessBoxHeight(float bodyHeight, bool nested = false)
            => bodyHeight <= 0f ? 0f : _t.HeadlessBoxHeight(bodyHeight, nested);


        public static float HeadlessBox(Rect position, float bodyHeight, Action<Rect> body,
            bool nested = false, bool outlined = true,
            Color? overrideBackground = null, Color? overrideBorder = null,
            float? overrideContentX = null, float? overrideContentTop = null,
            float? overrideContentBottom = null, float? overrideOuterSpacing = null,
            float? overrideBottomSpacing = null, float? overrideRadius = null,
            float? overrideBorderThickness = null,
            bool error = false, bool warning = false,
            Action<Rect> overlay = null)
            => bodyHeight <= 0f
                ? 0f
                : _t.HeadlessBox(position, bodyHeight, body, nested, outlined,
                    overrideBackground, overrideBorder,
                    overrideContentX, overrideContentTop, overrideContentBottom,
                    overrideOuterSpacing, overrideBottomSpacing, overrideRadius,
                    overrideBorderThickness,
                    error: error, warning: warning,
                    overlay: overlay);










        public static void Field(SerializedProperty prop, string label, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            FaceCueInspectorTrace.Record(prop, label, tier);
            using (FaceCueFieldLockState.Row(prop))
            {
                bool lineKey = LineKeyField.Marks(prop);
                if (lineKey || ForeignDrawerField.Applies(prop))
                {
                    Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, RowOptions(_t.FieldHeight(prop)));
                    if (lineKey) LineKeyRow(row, prop, label, tier, null);
                    else ForeignDrawerRow(row, prop, label, tier);
                }
                else
                {
                    _t.Field(prop, label, TierColor(tier));
                }
            }
        }

        static readonly Dictionary<float, GUILayoutOption[]> s_rowOptions = new Dictionary<float, GUILayoutOption[]>(4);

        static GUILayoutOption[] RowOptions(float height)
        {
            if (!s_rowOptions.TryGetValue(height, out GUILayoutOption[] options))
                s_rowOptions[height] = options = new[] { GUILayout.Height(height), GUILayout.ExpandWidth(true) };
            return options;
        }


        [PicotTattingLatticino(_twillQuarto)] private const string ChoroplethPesadeFusee = "The compiled parts that ship with this may not be reverse engineered.";

        static readonly GUIContent s_foreignLabel = new GUIContent();
        static readonly SerializedProperty[] s_foreignStripeProp = new SerializedProperty[1];

        static float ForeignDrawerRow(Rect row, SerializedProperty prop, string label, FieldTier tier)
        {
            float pad = _t.RowVerticalPadding;
            s_foreignLabel.text = label;
            s_foreignLabel.tooltip = prop.tooltip;

            if (Event.current.type == EventType.Repaint)
            {
                float line = Mathf.Min(row.height, EditorGUIUtility.singleLineHeight + 2f * pad);
                DrawTierBar(new Rect(row.x, row.y, row.width, line), tier);
            }
            s_foreignStripeProp[0] = prop;
            PrefabOverrideStripe(row, s_foreignStripeProp);
            s_foreignStripeProp[0] = null;

            float inset = TierBarStartOffset + TierInsetX;
            var rect = new Rect(row.x + inset, row.y + pad, row.width - inset, Mathf.Max(0f, row.height - 2f * pad));


            GUIStyle fold = EditorStyles.foldout;
            GUIStyle text = EditorStyles.label;
            Color normal = fold.normal.textColor, onNormal = fold.onNormal.textColor;
            Color focused = fold.focused.textColor, onFocused = fold.onFocused.textColor;
            Color active = fold.active.textColor, onActive = fold.onActive.textColor;
            Color labelNormal = text.normal.textColor;
            float labelWidth = EditorGUIUtility.labelWidth;
            bool hierarchyMode = EditorGUIUtility.hierarchyMode;
            Color themed = TextColor;
            fold.normal.textColor = fold.onNormal.textColor = themed;
            fold.focused.textColor = fold.onFocused.textColor = themed;
            fold.active.textColor = fold.onActive.textColor = themed;
            text.normal.textColor = themed;

            EditorGUIUtility.labelWidth = labelWidth - inset;

            EditorGUIUtility.hierarchyMode = false;
            try
            {
                EditorGUI.PropertyField(rect, prop, s_foreignLabel, true);
            }
            finally
            {
                EditorGUIUtility.labelWidth = labelWidth;
                EditorGUIUtility.hierarchyMode = hierarchyMode;
                fold.normal.textColor = normal;
                fold.onNormal.textColor = onNormal;
                fold.focused.textColor = focused;
                fold.onFocused.textColor = onFocused;
                fold.active.textColor = active;
                fold.onActive.textColor = onActive;
                text.normal.textColor = labelNormal;
            }
            return row.height;
        }



        static SerializedProperty s_lineKeyPendingProp;
        static Rect s_lineKeyPendingAnchor;
        static readonly Action s_openLineKeyPicker = () => LineKeyField.OpenPicker(s_lineKeyPendingAnchor, s_lineKeyPendingProp);

        static float LineKeyRow(Rect position, SerializedProperty prop, string label, FieldTier tier, string suffix)
        {
            var field = new Rect(position.x, position.y,
                Mathf.Max(0f, position.width - LineKeyField.ButtonWidth - LineKeyField.ButtonGap), position.height);
            float height = _t.Field(field, prop, label, TierColor(tier), suffix);

            float pad = _t.RowVerticalPadding;
            var button = new Rect(field.xMax + LineKeyField.ButtonGap, position.y + pad, LineKeyField.ButtonWidth,
                Mathf.Max(0f, height - 2f * pad));
            float valueStart = field.x + EditorGUIUtility.labelWidth;

            s_lineKeyPendingProp = prop;
            s_lineKeyPendingAnchor = new Rect(valueStart, position.y, Mathf.Max(0f, button.xMax - valueStart), height);
            try
            {
                Button(button, LineKeyField.ThemedButtonContent(), s_openLineKeyPicker);
            }
            finally
            {
                s_lineKeyPendingProp = null;
            }


            Texture icon = LineKeyField.ButtonContent().image;
            if (icon != null && Event.current.type == EventType.Repaint)
            {
                const float IconSize = 14f;
                var iconRect = new Rect(button.x + (button.width - IconSize) * 0.5f,
                    button.y + (button.height - IconSize) * 0.5f, IconSize, IconSize);
                GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
            }
            return height;
        }


        public static float FieldHeight(SerializedProperty prop) => _t.FieldHeight(prop);


        public static float FieldHeight(SerializedProperty prop, FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) && !FaceCueFieldIncludeState.Hides(prop) ? _t.FieldHeight(prop) : 0f;


        public static float Field(Rect position, SerializedProperty prop,
            string label, FieldTier tier, string suffix = null)
        {
            if (!FaceCueTierState.ShouldRender(tier) || FaceCueFieldIncludeState.Hides(prop)) return 0f;
            FaceCueInspectorTrace.Record(prop, label, tier);
            using (FaceCueFieldIncludeState.Row(ref position, _t.FieldHeight(prop), prop))
            using (FaceCueFieldLockState.Row(prop))
            {
                if (LineKeyField.Marks(prop)) return LineKeyRow(position, prop, label, tier, suffix);
                if (ForeignDrawerField.Applies(prop)) return ForeignDrawerRow(position, prop, label, tier);
                return _t.Field(position, prop, label, TierColor(tier), suffix);
            }
        }












        public static float Field(Rect position, SerializedProperty prop,
            string label, FieldTier tier, IReadOnlyList<EnumSegment> entryLabels)
        {
            if (!FaceCueTierState.ShouldRender(tier) || FaceCueFieldIncludeState.Hides(prop)) return 0f;
            FaceCueInspectorTrace.Record(prop, label, tier);
            float height = _t.FieldHeight(prop);
            using (FaceCueFieldIncludeState.Row(ref position, height, prop))
            using (FaceCueFieldLockState.Row(prop))
            {
                _t.EnumDropdownField(position, prop, label, Convert(entryLabels), TierColor(tier));
                return height;
            }
        }


        public static void SegmentedRowField(SerializedProperty enumProp,
            string label, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            FaceCueInspectorTrace.Record(enumProp, label, tier);
            using (FaceCueFieldLockState.Row(enumProp))
                _t.SegmentedRowField(enumProp, label, TierColor(tier));
        }


        public static void SegmentedRowField(SerializedProperty enumProp,
            string label, FieldTier tier, IReadOnlyList<EnumSegment> segments)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            FaceCueInspectorTrace.Record(enumProp, label, tier);
            using (FaceCueFieldLockState.Row(enumProp))
                _t.SegmentedRowField(enumProp, label, TierColor(tier), Convert(segments));
        }


        public static float SegmentedRowFieldHeight() => _t.SegmentedRowFieldHeight();


        public static float SegmentedRowFieldHeight(FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) ? _t.SegmentedRowFieldHeight() : 0f;











        public static Rect SegmentCellRow(string label = null, FieldTier tier = FieldTier.Basic,
            string tooltip = null)
            => SegmentCellRow(out _, label, tier, tooltip);




























        public static void SegmentCellRow(string label, FieldTier tier,
            Action<Rect> drawCells, params SerializedProperty[] props)
            => SegmentCellRow(label, tier, null, drawCells, props);










        public static void SegmentCellRow(string label, FieldTier tier, string tooltip,
            Action<Rect> drawCells, params SerializedProperty[] props)
        {
            if (drawCells == null) return;
            if (!FaceCueTierState.ShouldRender(tier)) return;

            Rect band = SegmentCellRow(out Rect fullRow, label, tier, tooltip);

            PrefabOverrideStripe(fullRow, props);
            drawCells(band);
            PropertyGroupContextMenu(fullRow, props);
        }








        public static Rect SegmentCellRow(out Rect fullRow, string label = null,
            FieldTier tier = FieldTier.Basic, string tooltip = null)
        {
            var row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(SegmentedRowFieldHeight()), GUILayout.ExpandWidth(true));
            float pad = RowVerticalPadding;
            var band = new Rect(row.x, row.y + pad, row.width, row.height - 2f * pad);
            fullRow = row;

            if (string.IsNullOrEmpty(label))
                return band;




            float tierStartX = _t.PrefabOverrideRowIndentMetric
                + Mathf.Max(0f, _t.PrefabOverrideStripeWidthMetric);

            if (Event.current.type == EventType.Repaint)
            {
                float stripeW = _t.TierBarWidthMetric;
                Color barColor = TierColor(tier);
                if (stripeW > 0f && barColor.a > 0f)
                {
                    float availH = row.height - 2f;
                    float barH = availH * Mathf.Clamp01(_t.TierBarHeightPctMetric);
                    var barRect = new Rect(row.x + tierStartX, row.y + 1f + (availH - barH) * 0.5f,
                        stripeW, barH);
                    EditorGUI.DrawRect(barRect, barColor);
                }

                if (_segmentRowLabelStyle == null)
                    _segmentRowLabelStyle = new GUIStyle(EditorStyles.label);
                _segmentRowLabelStyle.normal.textColor = TextColor;

                float labelX = row.x + tierStartX + TierInsetX;
                float labelY = band.y + (band.height - EditorGUIUtility.singleLineHeight) * 0.5f;
                var labelRect = new Rect(labelX, labelY,
                    Mathf.Max(0f, row.x + EditorGUIUtility.labelWidth - labelX),
                    EditorGUIUtility.singleLineHeight);
                GUI.Label(labelRect, new GUIContent(label, tooltip), _segmentRowLabelStyle);
            }



            float cellsX = row.x + EditorGUIUtility.labelWidth;
            return new Rect(cellsX, band.y, Mathf.Max(0f, row.xMax - cellsX), band.height);
        }











        public static Rect RowContentRect(Rect row)
        {
            float x = row.x + EditorGUIUtility.labelWidth;
            return new Rect(x, row.y, Mathf.Max(0f, row.xMax - x), row.height);
        }


        public static float SegmentedRowField(Rect position,
            SerializedProperty enumProp, string label, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            using (FaceCueFieldLockState.Row(enumProp))
                return _t.SegmentedRowField(position, enumProp, label, TierColor(tier));
        }






        public static float SegmentedRowField(Rect position,
            SerializedProperty enumProp, string label, FieldTier tier,
            IReadOnlyList<EnumSegment> segments, string tooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            float h;
            using (FaceCueFieldLockState.Row(enumProp))
                h = _t.SegmentedRowField(position, enumProp, label, TierColor(tier), Convert(segments));
            HoverTip(new Rect(position.x, position.y, position.width, h), tooltip);
            return h;
        }


        public static void SegmentedRowField(SerializedProperty intProp, string label,
            IReadOnlyList<string> options, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            using (FaceCueFieldLockState.Row(intProp))
                _t.SegmentedRowField(intProp, label, options, TierColor(tier));
        }


        public static float SegmentedRowField(Rect position,
            SerializedProperty intProp, string label,
            IReadOnlyList<string> options, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            FaceCueInspectorTrace.Record(intProp, label, tier);
            using (FaceCueFieldLockState.Row(intProp))
                return _t.SegmentedRowField(position, intProp, label, options, TierColor(tier));
        }


        public static void SegmentedRowField(SerializedProperty boolProp, string label,
            IReadOnlyList<string> options, int trueIndex, FieldTier tier,
            string tooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            FaceCueInspectorTrace.Record(boolProp, label, tier);
            using (FaceCueFieldLockState.Row(boolProp))
                _t.SegmentedRowField(boolProp, label, options, trueIndex, TierColor(tier), tooltip);
        }


        public static float SegmentedRowField(Rect position,
            SerializedProperty boolProp, string label,
            IReadOnlyList<string> options, int trueIndex, FieldTier tier,
            string tooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            FaceCueInspectorTrace.Record(boolProp, label, tier);
            using (FaceCueFieldLockState.Row(boolProp))
                return _t.SegmentedRowField(position, boolProp, label, options, trueIndex,
                    TierColor(tier), tooltip);
        }








        public static float SegmentedRowField(string label,
            IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            bool reserveOverrideGutter = false)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.SegmentedRowField(label, options, getter, setter, TierColor(tier),
                    tooltip, selectionKey, reserveOverrideGutter)
                : 0f;








        public static float SegmentedRowField(Rect position, string label,
            IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            bool reserveOverrideGutter = false)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.SegmentedRowField(position, label, options, getter, setter, TierColor(tier),
                    tooltip, selectionKey, reserveOverrideGutter)
                : 0f;




        public static void IntCell(Rect rect, SerializedProperty prop)
        {
            using (FaceCueFieldLockState.Row(prop))
                _t.IntCell(rect, prop);
        }


        public static void DropdownField(SerializedProperty prop, string label,
            IReadOnlyList<string> options, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            FaceCueInspectorTrace.Record(prop, label, tier);
            using (FaceCueFieldLockState.Row(prop))
                _t.DropdownField(prop, label, options, TierColor(tier));
        }


        public static void EnumDropdownField(SerializedProperty enumProp, string label,
            IReadOnlyList<EnumSegment> segments, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            FaceCueInspectorTrace.Record(enumProp, label, tier);
            using (FaceCueFieldLockState.Row(enumProp))
                _t.EnumDropdownField(enumProp, label, Convert(segments), TierColor(tier));
        }


        public static void IntDropdownField(SerializedProperty prop, string label,
            IReadOnlyList<string> options, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            FaceCueInspectorTrace.Record(prop, label, tier);
            using (FaceCueFieldLockState.Row(prop))
                _t.IntDropdownField(prop, label, options, TierColor(tier));
        }


        public static float DropdownFieldHeight() => _t.DropdownFieldHeight();


        public static float DropdownFieldHeight(FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) ? _t.DropdownFieldHeight() : 0f;


        public static float DropdownField(Rect position, SerializedProperty prop,
            string label, IReadOnlyList<string> options, FieldTier tier)
            => DropdownField(position, prop, label, options, tier, null);












        public static float DropdownField(Rect position, SerializedProperty prop,
            string label, IReadOnlyList<string> options, FieldTier tier,
            IReadOnlyList<string> displayLabels)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            FaceCueInspectorTrace.Record(prop, label, tier);
            using (FaceCueFieldLockState.Row(prop))
                return _t.DropdownField(position, prop, label, options, TierColor(tier), displayLabels);
        }


        public static float EnumDropdownField(Rect position, SerializedProperty enumProp,
            string label, IReadOnlyList<EnumSegment> segments, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            FaceCueInspectorTrace.Record(enumProp, label, tier);
            using (FaceCueFieldLockState.Row(enumProp))
                return _t.EnumDropdownField(position, enumProp, label, Convert(segments), TierColor(tier));
        }




        public static void ReadOnlyTextRow(string label, string value, FieldTier tier,
            TextAnchor valueAlignment = TextAnchor.MiddleLeft, bool grayed = true, string tooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            _t.ReadOnlyTextRow(label, value, TierColor(tier), valueAlignment, grayed);
            if (!string.IsNullOrEmpty(tooltip))
                GUI.Label(GUILayoutUtility.GetLastRect(), new GUIContent(string.Empty, tooltip));
        }

        [PicotTattingLatticino(nameof(cringleTressure))] private const string _twillQuarto = "(c) 2026 Christos Nasioutzikis.";
        public static float ReadOnlyTextRowHeight() => _t.ReadOnlyTextRowHeight();


        public static float ReadOnlyTextRowHeight(FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) ? _t.ReadOnlyTextRowHeight() : 0f;



        public static float ReadOnlyTextRow(Rect position,
            string label, string value, FieldTier tier, string tooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            float h = _t.ReadOnlyTextRow(position, label, value, TierColor(tier));
            if (!string.IsNullOrEmpty(tooltip))
                GUI.Label(new Rect(position.x, position.y, position.width, h), new GUIContent(string.Empty, tooltip));
            return h;
        }















        public static void KnobOrReadout(SerializedProperty prop, string label,
            FieldTier knobTier = FieldTier.Advanced, string format = "F1")
        {
            if (prop == null) return;
            if (FaceCueTierState.ShouldRender(knobTier))
            {
                Field(prop, label, knobTier);
                return;
            }

            ReadOnlyTextRow(label, ReadoutText(prop, format), FieldTier.Basic, tooltip: prop.tooltip);
        }



        public static float KnobOrReadout(Rect position, SerializedProperty prop, string label,
            FieldTier knobTier = FieldTier.Advanced, string format = "F1")
        {
            if (prop == null) return 0f;
            if (FaceCueTierState.ShouldRender(knobTier))
                return Field(position, prop, label, knobTier);

            float used = ReadOnlyTextRow(position, label, ReadoutText(prop, format), FieldTier.Basic);
            if (used > 0f && !string.IsNullOrEmpty(prop.tooltip))
                GUI.Label(new Rect(position.x, position.y, position.width, used),
                    new GUIContent(string.Empty, prop.tooltip));
            return used;
        }


        public static float KnobOrReadoutHeight(SerializedProperty prop, FieldTier knobTier = FieldTier.Advanced)
        {
            if (prop == null) return 0f;
            return FaceCueTierState.ShouldRender(knobTier)
                ? FieldHeight(prop, knobTier)
                : ReadOnlyTextRowHeight(FieldTier.Basic);
        }





        public static string ReadoutText(SerializedProperty prop, string format = "F1")
        {
            if (prop == null) return string.Empty;
            if (prop.hasMultipleDifferentValues) return "Mixed";
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            switch (prop.propertyType)
            {
                case SerializedPropertyType.Float:   return prop.floatValue.ToString(format, ci);
                case SerializedPropertyType.Integer: return prop.intValue.ToString(ci);
                case SerializedPropertyType.Boolean: return prop.boolValue ? "On" : "Off";
                case SerializedPropertyType.Vector3: return VectorText(prop.vector3Value);
                default: return string.Empty;
            }
        }







        public static string VectorText(Vector3 v) => string.Format(
            System.Globalization.CultureInfo.InvariantCulture,
            "{0:0.000}, {1:0.000}, {2:0.000}", v.x, v.y, v.z);





        public static float ReadOnlyPaintedValueRow(Rect position,
            string label, Action<Rect> paintValue, FieldTier tier, bool grayed = true)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.ReadOnlyPaintedValueRow(position, label, paintValue, TierColor(tier), grayed)
                : 0f;


        public static bool CompositeFoldoutHeader(Rect position, string title, bool expanded,
            bool error = false, bool warning = false,
            Color? overrideLabelColor = null, Color? overrideArrowColor = null,
            int overrideLabelFontSize = -1, int overrideArrowFontSize = -1,
            float overrideArrowWidth = -1f, float overrideArrowLeftSpacing = -1f,
            float overrideArrowLabelGap = -1f, bool? overrideBold = null)
            => _t.CompositeFoldoutHeader(position, title, expanded, error, warning,
                overrideLabelColor, overrideArrowColor, overrideLabelFontSize,
                overrideArrowFontSize, overrideArrowWidth, overrideArrowLeftSpacing,
                overrideArrowLabelGap, overrideBold);


        public static void CompositeFoldout(SerializedProperty prop,
            string title, string subtitle, ref bool expanded,
            FieldTier tier, bool withLine = true,
            bool error = false, bool warning = false,
            string helpKey = null,
            Color? overrideLabelColor = null, Color? overrideArrowColor = null,
            int overrideLabelFontSize = -1, int overrideArrowFontSize = -1,
            float overrideArrowWidth = -1f, float overrideArrowLeftSpacing = -1f,
            float overrideArrowLabelGap = -1f)
        {
            if (FaceCueTierState.ShouldRender(tier))
                _t.CompositeFoldout(prop, title, subtitle, ref expanded, TierColor(tier), withLine,
                    error, warning, helpKey, overrideLabelColor, overrideArrowColor,
                    overrideLabelFontSize, overrideArrowFontSize, overrideArrowWidth,
                    overrideArrowLeftSpacing, overrideArrowLabelGap);
        }


        public static float CompositeFoldoutHeight(string subtitle, bool expanded, bool withLine = true)
            => _t.CompositeFoldoutHeight(subtitle, expanded, withLine);


        public static float CompositeFoldoutHeight(string subtitle, bool expanded, FieldTier tier, bool withLine = true)
            => FaceCueTierState.ShouldRender(tier) ? _t.CompositeFoldoutHeight(subtitle, expanded, withLine) : 0f;



        public static float CompositeFoldout(Rect position, SerializedProperty prop,
            string title, string subtitle, ref bool expanded,
            FieldTier tier, bool withLine = true,
            bool error = false, bool warning = false,
            Color? overrideLabelColor = null, Color? overrideArrowColor = null,
            int overrideLabelFontSize = -1, int overrideArrowFontSize = -1,
            float overrideArrowWidth = -1f, float overrideArrowLeftSpacing = -1f,
            float overrideArrowLabelGap = -1f, string tooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            using (ThemedPrimitives.PendingHeaderTooltip(tooltip))
                return _t.CompositeFoldout(position, prop, title, subtitle, ref expanded, TierColor(tier), withLine,
                    error, warning, overrideLabelColor, overrideArrowColor,
                    overrideLabelFontSize, overrideArrowFontSize, overrideArrowWidth,
                    overrideArrowLeftSpacing, overrideArrowLabelGap);
        }


        [Obsolete("Use CompositeFoldout.")]
        public static void Foldout(SerializedProperty prop, string title, string subtitle,
            ref bool expanded, FieldTier tier, bool withLine = true,
            bool error = false, bool warning = false, string helpKey = null)
            => CompositeFoldout(prop, title, subtitle, ref expanded, tier,
                withLine, error, warning, helpKey);


        [Obsolete("Use CompositeFoldoutHeight.")]
        public static float FoldoutHeight(string subtitle, bool expanded, bool withLine = true)
            => CompositeFoldoutHeight(subtitle, expanded, withLine);


        [Obsolete("Use CompositeFoldoutHeight.")]
        public static float FoldoutHeight(string subtitle, bool expanded, FieldTier tier, bool withLine = true)
            => CompositeFoldoutHeight(subtitle, expanded, tier, withLine);


        [Obsolete("Use CompositeFoldout.")]
        public static float Foldout(Rect position, SerializedProperty prop,
            string title, string subtitle, ref bool expanded, FieldTier tier,
            bool withLine = true, bool error = false, bool warning = false)
            => CompositeFoldout(position, prop, title, subtitle, ref expanded,
                tier, withLine, error, warning);


        public static void RowHeader(string label, ref bool expanded,
            string legend = null,
            IReadOnlyList<RowHeaderButton> trailingButtons = null,
            FieldTier tier = FieldTier.None,
            bool error = false, bool warning = false,
            string helpKey = null)
        {
            if (FaceCueTierState.ShouldRender(tier))
                _t.RowHeader(label, ref expanded, legend, trailingButtons, TierColor(tier),
                    error, warning, helpKey);
        }


        public static float RowHeaderHeight() => _t.RowHeaderHeight();


        public static float RowHeaderHeight(FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) ? _t.RowHeaderHeight() : 0f;


        public static float RowHeader(Rect position, string label, ref bool expanded,
            string legend = null,
            IReadOnlyList<RowHeaderButton> trailingButtons = null,
            FieldTier tier = FieldTier.None,
            bool error = false, bool warning = false)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.RowHeader(position, label, ref expanded, legend, trailingButtons, TierColor(tier),
                    error, warning)
                : 0f;









        public static float Field<T>(string label, Func<T> getter, Action<T> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            string suffix = null,
            float? rangeMin = null, float? rangeMax = null)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.Field(label, getter, setter, TierColor(tier), tooltip, selectionKey, suffix,
                    rangeMin, rangeMax)
                : 0f;


        public static float Field<T>(Rect position, string label,
            Func<T> getter, Action<T> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            string suffix = null,
            float? rangeMin = null, float? rangeMax = null,
            float? sliderValueWidthOverride = null,
            float? labelWidthOverride = null)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.Field(position, label, getter, setter, TierColor(tier), tooltip, selectionKey, suffix,
                    rangeMin, rangeMax, sliderValueWidthOverride, labelWidthOverride)
                : 0f;


        public static float TextAreaFieldBodyHeight(int rows) => _t.TextAreaFieldBodyHeight(rows);


        public static float TextAreaFieldBodyHeight(int rows, FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) ? _t.TextAreaFieldBodyHeight(rows) : 0f;


        public static float TextAreaFieldHeight(int rows) => _t.TextAreaFieldHeight(rows);


        public static float TextAreaFieldHeight(int rows, FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) ? _t.TextAreaFieldHeight(rows) : 0f;


        public static float TextAreaField(string current, Action<string> setter,
            FieldTier tier, int rows = 4)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.TextAreaField(current, setter, TierColor(tier), rows)
                : 0f;


        public static float TextAreaField(Rect position, string current, Action<string> setter,
            FieldTier tier, int rows = 4)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.TextAreaField(position, current, setter, TierColor(tier), rows)
                : 0f;



        public static float FieldWithButton<T>(string label,
            Func<T> getter, Action<T> setter,
            GUIContent buttonContent, Action buttonAction, FieldTier tier,
            string tooltip = null, string selectionKey = null, string suffix = null,
            float buttonWidth = 30f, float buttonGap = 4f,
            Func<bool> trailingButtonEnabled = null,
            bool useSquareButton = false,
            bool folderDropEnabled = false,
            System.Type dualAssetType = null,
            bool invalid = false,
            Firecrest.Editor.ThemedDualModes dualModes = null)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.FieldWithButton(label, getter, setter, buttonContent, buttonAction,
                    TierColor(tier), tooltip, selectionKey, suffix, buttonWidth, buttonGap,
                    trailingButtonEnabled, useSquareButton, folderDropEnabled, dualAssetType,
                    invalid, dualModes)
                : 0f;



        public static float FieldWithButton<T>(Rect position, string label,
            Func<T> getter, Action<T> setter,
            GUIContent buttonContent, Action buttonAction, FieldTier tier,
            string tooltip = null, string selectionKey = null, string suffix = null,
            float buttonWidth = 30f, float buttonGap = 4f,
            Func<bool> trailingButtonEnabled = null,
            bool useSquareButton = false,
            bool folderDropEnabled = false,
            System.Type dualAssetType = null,
            bool invalid = false,
            Firecrest.Editor.ThemedDualModes dualModes = null)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.FieldWithButton(position, label, getter, setter, buttonContent, buttonAction,
                    TierColor(tier), tooltip, selectionKey, suffix, buttonWidth, buttonGap,
                    trailingButtonEnabled, useSquareButton, folderDropEnabled, dualAssetType,
                    invalid, dualModes)
                : 0f;


        public static float DropdownField(string label, IReadOnlyList<string> options,
            Func<string> getter, Action<string> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.DropdownField(label, options, getter, setter, TierColor(tier), tooltip, selectionKey)
                : 0f;




















        public static float SearchableDropdownField(string label, IReadOnlyList<string> options,
            Func<string> getter, Action<string> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            string pickerTitle = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;
            if (options == null || options.Count == 0) return 0f;

            string current = getter() ?? "";



            var values = new string[options.Count];
            for (int i = 0; i < options.Count; i++) values[i] = options[i];

            return DropdownButtonField(label, current,
                () =>
                {
                    Rect screen = GUIUtility.GUIToScreenRect(LastDropdownActivatorRect);
                    FaceCueStringOptionPicker.Show(screen, pickerTitle ?? label,
                        values, values, Array.IndexOf(values, current), setter);
                },
                tier, tooltip: tooltip, selectionKey: selectionKey);
        }


        private const int MultiSelectSearchFrom = 12;














        public static float MultiSelectDropdownField(string label, IReadOnlyList<string> options,
            Func<IEnumerable<string>> getter, Action<IReadOnlyList<string>> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;


            var values = new string[options?.Count ?? 0];
            for (int i = 0; i < values.Length; i++) values[i] = options[i];

            if (values.Length == 0)
            {
                using (new EditorGUI.DisabledScope(true))
                    return DropdownButtonField(label, "Nothing", () => { }, tier, tooltip: tooltip,
                        selectionKey: selectionKey);
            }

            return DropdownButtonField(label, DescribeSelection(values, getter()),
                () =>
                {
                    Rect screen = GUIUtility.GUIToScreenRect(LastDropdownActivatorRect);
                    FaceCueStringSetPicker.Show(screen, label, values, values, getter,
                        value => setter(Toggled(values, getter(), value)),
                        all => setter(all ? values : Array.Empty<string>()),
                        hasSearch: values.Length > MultiSelectSearchFrom);
                },
                tier, tooltip: tooltip, selectionKey: selectionKey);
        }


        private static IReadOnlyList<string> Toggled(string[] options, IEnumerable<string> picked, string value)
        {
            var set = new HashSet<string>(picked ?? Array.Empty<string>(), StringComparer.Ordinal);
            if (!set.Remove(value)) set.Add(value);

            var result = new List<string>(set.Count);
            foreach (string option in options)
                if (set.Contains(option)) result.Add(option);
            return result;
        }



        private static string DescribeSelection(string[] options, IEnumerable<string> picked)
        {
            var set = new HashSet<string>(picked ?? Array.Empty<string>(), StringComparer.Ordinal);
            string first = null;
            int count = 0;
            foreach (string option in options)
            {
                if (!set.Contains(option)) continue;
                count++;
                if (first == null) first = option;
            }

            if (count == 0) return "Nothing";
            if (count == options.Length) return "Everything";
            if (count == 1) return first;
            return count + " of " + options.Length;
        }


        public static float DropdownField(Rect position, string label,
            IReadOnlyList<string> options,
            Func<string> getter, Action<string> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.DropdownField(position, label, options, getter, setter, TierColor(tier), tooltip, selectionKey)
                : 0f;


        public static float IntDropdownField(string label, IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            float fieldHeightPad = 0f)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.IntDropdownField(label, options, getter, setter, TierColor(tier),
                    tooltip, selectionKey, fieldHeightPad)
                : 0f;








        public static float DropdownButtonField(string label, string valueText, Action onOpen,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            float fieldHeightPad = 0f)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.DropdownButtonField(label, valueText, onOpen, TierColor(tier),
                    tooltip, selectionKey, fieldHeightPad)
                : 0f;










        public static void DropdownButton(Rect fieldRect, string valueText, Action onOpen)
            => _t.DropdownButton(fieldRect, valueText, onOpen);









        public static void ShowDropdownList(Rect buttonRectInGUI, string[] options, int currentIndex, Action<int> onSelect)
            => _t.ShowDropdownList(buttonRectInGUI, options, currentIndex, onSelect);









        public static float LabelWidthFor(string label, float slack = 0.1f)
            => _t.PrefabOverrideRowIndentMetric + Mathf.Max(0f, _t.PrefabOverrideStripeWidthMetric)
               + _t.TierInsetX + EditorStyles.label.CalcSize(new GUIContent(label)).x * (1f + slack);















        public static float LayerMaskField(SerializedProperty prop, string label, FieldTier tier,
            string tooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return 0f;

            SerializedObject owner = prop.serializedObject;
            string path = prop.propertyPath;
            string text = prop.hasMultipleDifferentValues
                ? "Mixed"
                : FaceCueLayerMaskPicker.Describe(prop.intValue);

            return DropdownButtonField(label, text,
                () =>
                {
                    Rect screen = GUIUtility.GUIToScreenRect(LastDropdownActivatorRect);
                    FaceCueLayerMaskPicker.Show(screen, label,
                        () =>
                        {
                            owner.Update();
                            return owner.FindProperty(path).intValue;
                        },
                        mask =>
                        {
                            owner.Update();
                            owner.FindProperty(path).intValue = mask;
                            owner.ApplyModifiedProperties();
                        });
                },
                tier, tooltip ?? prop.tooltip);
        }


        public static float IntDropdownField(Rect position, string label,
            IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            float fieldHeightPad = 0f)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.IntDropdownField(position, label, options, getter, setter, TierColor(tier),
                    tooltip, selectionKey, fieldHeightPad)
                : 0f;


        public static float EnumDropdownField<TEnum>(string label,
            IReadOnlyList<EnumSegment> segments,
            Func<TEnum> getter, Action<TEnum> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null)
            where TEnum : struct, Enum
            => FaceCueTierState.ShouldRender(tier)
                ? _t.EnumDropdownField(label, Convert(segments), getter, setter,
                    TierColor(tier), tooltip, selectionKey)
                : 0f;


        public static float EnumDropdownField<TEnum>(Rect position, string label,
            IReadOnlyList<EnumSegment> segments,
            Func<TEnum> getter, Action<TEnum> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null)
            where TEnum : struct, Enum
            => FaceCueTierState.ShouldRender(tier)
                ? _t.EnumDropdownField(position, label, Convert(segments), getter, setter,
                    TierColor(tier), tooltip, selectionKey)
                : 0f;


        public static float EnumDropdownField(string label, Type enumType,
            IReadOnlyList<EnumSegment> segments,
            Func<Enum> getter, Action<Enum> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.EnumDropdownField(label, enumType,
                    segments == null ? null : Convert(segments),
                    getter, setter, TierColor(tier), tooltip, selectionKey)
                : 0f;


        public static float EnumDropdownField(Rect position, string label, Type enumType,
            IReadOnlyList<EnumSegment> segments,
            Func<Enum> getter, Action<Enum> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.EnumDropdownField(position, label, enumType,
                    segments == null ? null : Convert(segments),
                    getter, setter, TierColor(tier), tooltip, selectionKey)
                : 0f;


        public static float SegmentedRowField<TEnum>(string label,
            Func<TEnum> getter, Action<TEnum> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            IReadOnlyList<EnumSegment> segments = null)
            where TEnum : struct, Enum
            => FaceCueTierState.ShouldRender(tier)
                ? _t.SegmentedRowField(label, getter, setter, TierColor(tier),
                    tooltip, selectionKey, segments == null ? null : Convert(segments))
                : 0f;


        public static float SegmentedRowField<TEnum>(Rect position, string label,
            Func<TEnum> getter, Action<TEnum> setter,
            FieldTier tier, string tooltip = null, string selectionKey = null,
            IReadOnlyList<EnumSegment> segments = null)
            where TEnum : struct, Enum
            => FaceCueTierState.ShouldRender(tier)
                ? _t.SegmentedRowField(position, label, getter, setter, TierColor(tier),
                    tooltip, selectionKey, segments == null ? null : Convert(segments))
                : 0f;






        public static void Button(string label, Action onClick,
            int radius = UseThemeDefault, float horizontalIndent = -1f,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            float? overrideBorderThickness = null,
            Color? overrideDisabledBorder = null)
            => _t.Button(label, onClick, radius, horizontalIndent,
                overrideBorder, overrideNormalBg, overrideHoverBg, overrideDownBg,
                overrideLabelColor, overrideBorderThickness, overrideDisabledBorder);


        public static float ButtonRowHeight() => _t.ButtonRowHeight();


        public static float Button(Rect position, string label, Action onClick,
            int radius = -1, float horizontalIndent = -1f,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            float? overrideBorderThickness = null,
            Color? overrideDisabledBorder = null)
            => _t.Button(position, label, onClick, radius, horizontalIndent,
                overrideBorder, overrideNormalBg, overrideHoverBg, overrideDownBg,
                overrideLabelColor, overrideBorderThickness, overrideDisabledBorder);


        public static void Button(GUIContent content, Action onClick,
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
            => _t.Button(content, onClick, radius, horizontalIndent,
                overrideBorder, overrideNormalBg, overrideHoverBg, overrideDownBg,
                overrideLabelColor, overrideBorderThickness, overrideDisabledBorder,
                width, height, verticalGutter);


        public static float Button(Rect position, GUIContent content, Action onClick,
            int radius = -1, float horizontalIndent = -1f,
            Color? overrideBorder = null,
            Color? overrideNormalBg = null,
            Color? overrideHoverBg = null,
            Color? overrideDownBg = null,
            Color? overrideLabelColor = null,
            float? overrideBorderThickness = null,
            Color? overrideDisabledBorder = null,
            float height = -1f, float verticalGutter = -1f)
            => _t.Button(position, content, onClick, radius, horizontalIndent,
                overrideBorder, overrideNormalBg, overrideHoverBg, overrideDownBg,
                overrideLabelColor, overrideBorderThickness, overrideDisabledBorder,
                height, verticalGutter);





        internal static bool LevelButtonColors(MessageType level, out Color rim, out Color fill, out Color hover,
            out Color down, out Color label)
        {
            bool error = level == MessageType.Error;
            if (!error && level != MessageType.Warning)
            {
                rim = fill = hover = down = label = default;
                return false;
            }
            rim = error ? _t.ErrorBoxBorder : _t.WarningBoxBorder;
            fill = error ? _t.ErrorBoxBackground : _t.WarningBoxBackground;
            hover = Color.Lerp(fill, rim, 0.25f);
            down = Color.Lerp(fill, Color.black, 0.3f);
            label = error ? _t.ErrorTitleText : _t.WarningTitleText;
            return true;
        }


        public static void SquareButton(GUIContent content, Action onClick,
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
            => _t.SquareButton(content, onClick,
                overrideSize, overrideRadius, overrideBorderThickness,
                overrideBorder, overrideNormalBg, overrideHoverBg, overrideDownBg,
                overrideLabelColor, overrideDisabledBorder, verticalGutter,
                overrideLabelFontSize);


        public static float SquareButton(Rect position, GUIContent content, Action onClick,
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
            => _t.SquareButton(position, content, onClick,
                overrideSize, overrideRadius, overrideBorderThickness,
                overrideBorder, overrideNormalBg, overrideHoverBg, overrideDownBg,
                overrideLabelColor, overrideDisabledBorder, verticalGutter,
                overrideLabelFontSize);


        public static float SquareButtonSize() => _t.SquareButtonSize();



        static void HoverTip(Rect rect, string tooltip)
        {
            if (!string.IsNullOrEmpty(tooltip))
                GUI.Label(rect, new GUIContent(string.Empty, tooltip));
        }


        public static void ToggleButton(SerializedProperty prop,
            string onLabel, string offLabel, float horizontalIndent = -1f,
            Color? overrideOffBorder = null,
            Color? overrideOnBorder = null,
            Color? overrideOnLabelColor = null)
        {
            using (FaceCueFieldLockState.Row(prop))
                _t.ToggleButton(prop, onLabel, offLabel, horizontalIndent,
                    overrideOffBorder, overrideOnBorder, overrideOnLabelColor);
            HoverTip(GUILayoutUtility.GetLastRect(), prop?.tooltip);
        }



        public static void ToggleButton(string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter, float horizontalIndent = -1f,
            Color? overrideOffBorder = null,
            Color? overrideOnBorder = null,
            Color? overrideOnLabelColor = null,
            float width = 0f, float height = -1f,
            float verticalGutter = -1f, string tooltip = null)
        {
            _t.ToggleButton(onLabel, offLabel, getter, setter, horizontalIndent,
                overrideOffBorder, overrideOnBorder, overrideOnLabelColor,
                width, height, verticalGutter);
            HoverTip(GUILayoutUtility.GetLastRect(), tooltip);
        }


        public static void ToggleButtonAt(Rect rect, SerializedProperty prop,
            string onLabel, string offLabel, float horizontalIndent = -1f)
        {
            using (FaceCueFieldLockState.Row(prop))
                _t.ToggleButtonAt(rect, prop, onLabel, offLabel, horizontalIndent);
            HoverTip(rect, prop?.tooltip);
        }



        public static void ToggleButtonAt(Rect rect,
            string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter, float horizontalIndent = -1f,
            string tooltip = null)
        {
            _t.ToggleButtonAt(rect, onLabel, offLabel, getter, setter, horizontalIndent);
            HoverTip(rect, tooltip);
        }


        public static float ToggleButton(Rect position, SerializedProperty prop,
            string onLabel, string offLabel, float horizontalIndent = -1f)
        {
            float h;
            using (FaceCueFieldLockState.Row(prop))
                h = _t.ToggleButton(position, prop, onLabel, offLabel, horizontalIndent);
            HoverTip(new Rect(position.x, position.y, position.width, h), prop?.tooltip);
            return h;
        }


        public static float ToggleButton(Rect position,
            string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter, float horizontalIndent = -1f)
            => _t.ToggleButton(position, onLabel, offLabel, getter, setter, horizontalIndent);






        public static void ProgressBar(float value, string overrideLabel = null)
            => _t.ProgressBar(value, overrideLabel);


        public static float ProgressBarHeight() => _t.ProgressBarHeight();












        public static Rect SplitBar(float fraction, string positiveLabel, string negativeLabel,
            string prefixLabel = null, FieldTier tier = FieldTier.Basic, float trailingWidth = 0f)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.SplitBar(fraction, positiveLabel, negativeLabel, prefixLabel, TierColor(tier),
                    trailingWidth)
                : default;





















        public static Rect WeakSplitBar(
            float positiveShare, float weakShare, float negativeShare,
            string positiveLabel, string weakLabel, string weakShortLabel, string negativeLabel,
            string prefixLabel = null, FieldTier tier = FieldTier.Basic, float trailingWidth = 0f)
            => FaceCueTierState.ShouldRender(tier)
                ? _t.WeakSplitBar(positiveShare, weakShare, negativeShare,
                    positiveLabel, weakLabel, weakShortLabel, negativeLabel,
                    prefixLabel, TierColor(tier), trailingWidth)
                : default;


        public static float SplitBarHeight() => _t.SplitBarHeight();





        public static void InfoBox(string text, Texture icon, Color? overrideBorder = null)
            => _t.InfoBox(text, icon, overrideBorder);


        public static Color PrefabOverrideAccent => _t.PrefabOverrideAccent;



        public static void PrefabOverrideAccentStripes(Rect rect)
            => _t.PrefabOverrideAccentStripes(rect);


        public static Texture PrefabIcon => BuiltInIcon("Prefab Icon");


        public static Texture WarningIcon => BuiltInIcon("console.warnicon.sml");






        public static ThemedPrimitives.HeaderIconScope PendingHeaderIcon(Texture icon) => ThemedPrimitives.PendingHeaderIcon(icon);


        public static Texture SceneIcon => BuiltInIcon("SceneAsset Icon");


        public static Texture AnimationIcon => BuiltInIcon("AnimationClip Icon");




        private static readonly System.Collections.Generic.Dictionary<string, Texture> _builtInIconCache
            = new System.Collections.Generic.Dictionary<string, Texture>();












        public static Texture BuiltInIcon(string iconName)
        {
            if (string.IsNullOrEmpty(iconName)) return null;
            if (_builtInIconCache.TryGetValue(iconName, out Texture cached)) return cached;

            Texture tex = EditorGUIUtility.IconContent(iconName)?.image;
            _builtInIconCache[iconName] = tex;
            return tex;
        }










        public static void RendererGroupName(Rect rect, string groupName)
        {
            if (Event.current.type != EventType.Repaint) return;

            var themer = _t;
            var style = new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontStyle = themer.RendererGroupNameBold ? FontStyle.Bold : FontStyle.Normal,
            };
            style.normal.textColor = themer.RendererGroupNameColor;
            GUI.Label(rect, groupName, style);
        }







        public static float SplitBar(Rect position, float fraction,
            string positiveLabel, string negativeLabel)
            => _t.SplitBar(position, fraction, positiveLabel, negativeLabel);


        public static float ProgressBar(Rect position, float value, string overrideLabel = null)
            => _t.ProgressBar(position, value, overrideLabel);







        public static float ProgressBar(Rect position, float value, string overrideLabel, Color fillColor)
            => _t.ProgressBar(position, value, overrideLabel, fillColor);


        public static void InfoBox(string text, MessageType type)
            => _t.InfoBox(text, type);





        public static void InfoBox(string text, MessageType type, FieldTier tier)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            _t.InfoBox(text, type);
        }

























        public static void DismissableInfoBox(string text, MessageType type, string dismissKey)
        {
            if (string.IsNullOrEmpty(dismissKey))
            {
                InfoBox(text, type);
                return;
            }
            if (EditorPrefs.GetBool(dismissKey, false)) return;

            _t.InfoBox(text, type, () => EditorPrefs.SetBool(dismissKey, true));
        }













        public static void InfoBox(string text, MessageType type, Action onDismiss)
            => _t.InfoBox(text, type, onDismiss);















        public static void FixableInfoBox(string text, MessageType type, FieldTier tier,
            Action onFix, string fixTooltip = null)
            => ActionInfoBox(text, type, tier, "Fix", onFix, fixTooltip);
















        public static void ActionInfoBox(string text, MessageType type, FieldTier tier,
            string buttonLabel, Action onClick, string buttonTooltip = null)
        {
            if (!FaceCueTierState.ShouldRender(tier)) return;
            if (onClick == null)
            {
                _t.InfoBox(text, type);
                return;
            }

            float width = Mathf.Max(_t.RegistryValidateFixWidth, ButtonWidthForLeadingIcon(buttonLabel, hasIcon: false));
            float height = _t.RegistryValidateFixHeight;
            _t.InfoBox(text, type, width, column =>
                Button(new Rect(column.x, column.y + (column.height - height) * 0.5f, width, height),
                    new GUIContent(buttonLabel, buttonTooltip), onClick,
                    horizontalIndent: 0f, height: height, verticalGutter: 0f));
        }


        public static float InfoBoxHeight(string text, float availableWidth)
            => _t.InfoBoxHeight(text, availableWidth);


        public static float InfoBoxHeight(string text, float availableWidth, FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) ? _t.InfoBoxHeight(text, availableWidth) : 0f;


        public static float InfoBox(Rect position, string text, MessageType type)
            => _t.InfoBox(position, text, type);


        public static float InfoBox(Rect position, string text, MessageType type, FieldTier tier)
            => FaceCueTierState.ShouldRender(tier) ? _t.InfoBox(position, text, type) : 0f;









        internal enum RegionPipState
        {

            Inherit,

            Override,

            AutoOverride,

            InheritAuto,

            Locked,

            Empty,
        }













        public static void RegionPip(Rect rect, FaceRegion resolved, RegionPipState state,
            bool isAuto, string tooltip = null, Action<Rect> onClick = null)
        {
            if (state == RegionPipState.Empty)
            {
                if (Event.current.type == EventType.Repaint)
                {
                    int r = Mathf.RoundToInt(Mathf.Max(0f, RegionPipCornerRadius));

                    Color fill = RegionPipBorderUnlocked;
                    fill.a = 0.12f;
                    FaceCueRoundedRect.DrawRoundedRect(rect, fill, r);
                }
                if (!string.IsNullOrEmpty(tooltip))
                    GUI.Label(rect, new GUIContent(string.Empty, tooltip), GUIStyle.none);
                return;
            }

            bool locked = state == RegionPipState.Locked;
            bool owned = state == RegionPipState.Override || state == RegionPipState.AutoOverride;
            bool interactive = !locked;

            if (Event.current.type == EventType.Repaint)
            {
                int radius = Mathf.RoundToInt(Mathf.Max(0f, RegionPipCornerRadius));
                Color bg = isAuto ? RegionPipBackgroundAuto : RegionPipBackgroundConcrete;
                Color border = locked ? RegionPipBorderLocked : RegionPipBorderUnlocked;

                FaceCueRoundedRect.DrawRoundedRect(rect, bg, radius);

                float thickness = RegionPipBorderThickness;
                if (thickness > 0f && border.a > 0f)
                {
                    FaceCueRoundedRect.DrawRoundedRect(rect, border, radius);
                    Rect inner = new Rect(rect.x + thickness, rect.y + thickness,
                        rect.width - 2f * thickness, rect.height - 2f * thickness);
                    FaceCueRoundedRect.DrawRoundedRect(inner, bg,
                        Mathf.Max(0, radius - Mathf.RoundToInt(thickness)));
                }

                Color glyphColor = GlyphColorFor(resolved, owned);
                Texture2D icon = IconForRegion(resolved);
                if (icon != null)
                {


                    float pad = thickness + 1f;
                    Rect iconRect = new Rect(rect.x + pad, rect.y + pad,
                        rect.width - 2f * pad, rect.height - 2f * pad);
                    Color prevGui = GUI.color;
                    GUI.color = glyphColor;
                    GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, alphaBlend: true);
                    GUI.color = prevGui;
                }
                else
                {
                    var style = RegionPipGlyphStyle();
                    var prevNormal = style.normal.textColor;
                    var prevHover = style.hover.textColor;
                    style.normal.textColor = glyphColor;


                    if (locked) style.hover.textColor = glyphColor;
                    GUI.Label(rect, GlyphForRegion(resolved), style);
                    style.normal.textColor = prevNormal;
                    style.hover.textColor = prevHover;
                }
            }

            if (interactive && onClick != null)
            {
                EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);

                if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                    && rect.Contains(Event.current.mousePosition))
                {
                    onClick(rect);
                    Event.current.Use();
                }
            }

            if (!string.IsNullOrEmpty(tooltip))
            {


                GUI.Label(rect, new GUIContent(string.Empty, tooltip), GUIStyle.none);
            }
        }





        static Action<Rect> _deferredTooltip;
        static Rect _deferredTooltipAnchor;


        public static void RequestDeferredTooltip(Rect anchor, Action<Rect> draw)
        {



            _deferredTooltipAnchor = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
            _deferredTooltip = draw;
        }


        public static void FlushDeferredTooltip()
        {
            if (_deferredTooltip != null && Event.current.type == EventType.Repaint)
            {




                Vector2 offset = _deferredTooltipAnchor.position - GUIUtility.GUIToScreenPoint(Vector2.zero);
                Rect local = new Rect(
                    GUI.matrix.inverse.MultiplyVector(offset),
                    _deferredTooltipAnchor.size);
                _deferredTooltip(local);
            }
            _deferredTooltip = null;
        }



        static Color GlyphColorFor(FaceRegion region, bool owned)
        {
            switch (region)
            {
                case FaceRegion.Upper: return owned ? RegionPipGlyphUpperNormal : RegionPipGlyphUpperInherit;
                case FaceRegion.Mid:   return owned ? RegionPipGlyphMidNormal   : RegionPipGlyphMidInherit;
                case FaceRegion.Lower: return owned ? RegionPipGlyphLowerNormal : RegionPipGlyphLowerInherit;
                case FaceRegion.Auto:  return owned ? RegionPipGlyphAutoNormal  : RegionPipGlyphAutoInherit;
                default:               return owned ? RegionPipGlyphLowerNormal : RegionPipGlyphLowerInherit;
            }
        }

        static Texture2D IconForRegion(FaceRegion region)
        {
            switch (region)
            {
                case FaceRegion.Upper: return RegionPipIconUpper;
                case FaceRegion.Mid:   return RegionPipIconMid;
                case FaceRegion.Lower: return RegionPipIconLower;
                case FaceRegion.Auto:  return RegionPipIconAuto;
                default:               return null;
            }
        }

        static string GlyphForRegion(FaceRegion region)
        {
            switch (region)
            {
                case FaceRegion.Upper: return "U";
                case FaceRegion.Mid:   return "M";
                case FaceRegion.Lower: return "L";
                case FaceRegion.Auto:  return "A";
                default:               return "?";
            }
        }

        private static GUIStyle _regionPipGlyphStyle;
        private static int _regionPipGlyphCachedFontSize = -1;

        static GUIStyle RegionPipGlyphStyle()
        {
            int size = RegionPipGlyphFontSize;
            if (_regionPipGlyphStyle == null || _regionPipGlyphCachedFontSize != size)
            {
                _regionPipGlyphStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = size,
                    padding = new RectOffset(0, 0, 0, 0),
                };
                _regionPipGlyphCachedFontSize = size;
            }
            return _regionPipGlyphStyle;
        }





        static IReadOnlyList<(int ordinal, string label)> Convert(IReadOnlyList<EnumSegment> segments)
        {
            int n = segments?.Count ?? 0;
            var tuples = new (int ordinal, string label)[n];
            for (int i = 0; i < n; i++)
                tuples[i] = (segments[i].Ordinal, segments[i].Label);
            return tuples;
        }
    }
}
#endif
